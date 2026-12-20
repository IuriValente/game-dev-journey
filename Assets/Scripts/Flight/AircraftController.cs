using System;
using UnityEngine;
using Aviao.Input;

namespace Aviao.Flight
{
    /// <summary>
    /// Fisica do aviao leve (~1.100 kg): sustentacao, arrasto, empuxo, estabilidade e comandos.
    /// Convencao dos comandos: Pitch +1 = nariz sobe; Roll +1 = asa direita desce; Yaw +1 = leme a direita.
    /// </summary>
    [RequireComponent(typeof(Rigidbody))]
    public class AircraftController : MonoBehaviour
    {
        [Header("Massa e geometria")]
        [SerializeField] float massKg = AeroMath.MassKg;
        [SerializeField] Vector3 centerOfMass = Vector3.zero;
        [SerializeField] Vector3 inertia = new Vector3(1800f, 2600f, 1500f); // x=arfagem, y=guinada, z=rolagem
        [SerializeField] float wingCenterOffset = 2.7f;
        [SerializeField] float sideForceArea = 3f;

        [Header("Comandos (graus/s no maximo)")]
        [SerializeField] float maxPitchRate = 40f;
        [SerializeField] float maxRollRate = 90f;
        [SerializeField] float maxYawRate = 25f;
        [SerializeField] float rateResponse = 3.5f;
        [SerializeField] float throttleRate = 0.5f;

        [Header("Estabilidade")]
        [SerializeField] float pitchStability = 2f;
        [SerializeField] float yawStability = 2.5f;
        [SerializeField] float autoLevel = 0.6f;

        [Header("Solo")]
        [SerializeField] float lateralGrip = 4f;
        [SerializeField] float maxLateralAccel = 10f;
        [SerializeField] float rollingResistance = 0.5f;
        [SerializeField] float brakeDecel = 5f;

        Rigidbody _rb;
        FlightInput _input;
        float _leftWing = 1f, _rightWing = 1f, _tail = 1f, _engine = 1f;
        float _groundTimer, _wheelTimer, _airborneTime;
        Vector3 _lastVelocity;
        bool _physicsSetup;

        public float Throttle { get; private set; }
        public bool EngineFailed { get; private set; }
        public bool GearDown { get; private set; } = true;
        public bool IsGrounded { get { return _groundTimer > 0f; } }
        public float AirspeedKmh { get { return _rb != null ? AeroMath.MsToKmh(_rb.linearVelocity.magnitude) : 0f; } }
        public float AltitudeM { get { return transform.position.y; } }
        public float VerticalSpeedMs { get { return _rb != null ? _rb.linearVelocity.y : 0f; } }
        public bool IsStalled { get; private set; }
        public float LastTouchdownSinkRate { get; private set; }

        /// <summary>Disparado no primeiro contato com o chao depois de voar; parametro = velocidade de descida (m/s).</summary>
        public event Action<float> Touchdown;

        void Awake()
        {
            _rb = GetComponent<Rigidbody>();
            _input = GetComponent<FlightInput>();
            _rb.mass = massKg;
            _rb.linearDamping = 0f;
            _rb.angularDamping = 0f;
            _rb.useGravity = true;
            _rb.interpolation = RigidbodyInterpolation.Interpolate;
            _rb.collisionDetectionMode = CollisionDetectionMode.ContinuousDynamic;
            _rb.sleepThreshold = 0f;
            _rb.centerOfMass = centerOfMass;
            _rb.inertiaTensor = inertia;
            _rb.inertiaTensorRotation = Quaternion.identity;
        }

        void OnEnable()
        {
            if (_input == null) _input = GetComponent<FlightInput>();
            if (_input != null) _input.GearToggled += ToggleGear;
        }

        void OnDisable()
        {
            if (_input != null) _input.GearToggled -= ToggleGear;
        }

        void Start()
        {
            SetupPhysicsMaterials();
            ApplyGearVisual();
        }

        void SetupPhysicsMaterials()
        {
            if (_physicsSetup) return;
            _physicsSetup = true;
            // Rodas deslizam quase sem atrito (o atrito de rolagem/freio e feito em codigo).
            var wheel = new PhysicsMaterial("AviaoRoda")
            {
                dynamicFriction = 0.02f, staticFriction = 0.02f, bounciness = 0f,
                frictionCombine = PhysicsMaterialCombine.Minimum, bounceCombine = PhysicsMaterialCombine.Minimum
            };
            var body = new PhysicsMaterial("AviaoCorpo")
            {
                dynamicFriction = 0.5f, staticFriction = 0.6f, bounciness = 0f,
                bounceCombine = PhysicsMaterialCombine.Minimum
            };
            foreach (var c in GetComponentsInChildren<Collider>())
            {
                c.sharedMaterial = IsWheelName(PartNameOf(c.transform)) ? wheel : body;
            }
        }

        // ---------- API publica ----------

        public void FailEngine()
        {
            EngineFailed = true;
            Throttle = 0f;
        }

        public void SetInitialState(Vector3 pos, Quaternion rot, float speedKmh, float throttle)
        {
            if (_rb == null) _rb = GetComponent<Rigidbody>();
            transform.SetPositionAndRotation(pos, rot);
            _rb.position = pos;
            _rb.rotation = rot;
            _rb.linearVelocity = rot * Vector3.forward * AeroMath.KmhToMs(speedKmh);
            _rb.angularVelocity = Vector3.zero;
            Throttle = Mathf.Clamp01(throttle);
            EngineFailed = false;
            GearDown = true;
            _groundTimer = 0f; _wheelTimer = 0f; _airborneTime = 0f;
            _lastVelocity = _rb.linearVelocity;
            ApplyGearVisual();
        }

        /// <summary>O DamageSystem avisa quando uma parte se solta.</summary>
        public void OnPartDetached(string partName)
        {
            switch (partName)
            {
                case "WingLeft": _leftWing = 0f; break;
                case "WingRight": _rightWing = 0f; break;
                case "Tail": _tail = 0.2f; break;
                case "Engine": _engine = 0f; break;
            }
        }

        public void ToggleGear()
        {
            if (GearDown && IsGrounded) return; // nao recolhe no chao
            GearDown = !GearDown;
            ApplyGearVisual();
        }

        // ---------- Simulacao ----------

        void FixedUpdate()
        {
            float dt = Time.fixedDeltaTime;
            Vector3 v = _rb.linearVelocity;
            float speed = v.magnitude;
            _lastVelocity = v;

            _groundTimer = Mathf.Max(0f, _groundTimer - dt);
            _wheelTimer = Mathf.Max(0f, _wheelTimer - dt);
            if (IsGrounded) _airborneTime = 0f; else _airborneTime += dt;

            float pitchIn = 0f, rollIn = 0f, yawIn = 0f, thrDelta = 0f;
            bool brake = false;
            if (_input != null)
            {
                pitchIn = Mathf.Clamp(_input.Pitch, -1f, 1f);
                rollIn = Mathf.Clamp(_input.Roll, -1f, 1f);
                yawIn = Mathf.Clamp(_input.Yaw, -1f, 1f);
                thrDelta = Mathf.Clamp(_input.ThrottleDelta, -1f, 1f);
                brake = _input.BrakeHeld;
            }
            if (!EngineFailed) Throttle = Mathf.Clamp01(Throttle + thrDelta * throttleRate * dt);

            bool wheels = _wheelTimer > 0f;
            Vector3 vLocal = transform.InverseTransformDirection(v);
            float alphaDeg = speed > 1f ? Mathf.Atan2(-vLocal.y, vLocal.z) * Mathf.Rad2Deg : 0f;
            float betaRad = speed > 1f ? Mathf.Atan2(vLocal.x, vLocal.z) : 0f;
            IsStalled = speed < AeroMath.StallSpeedMs || Mathf.Abs(alphaDeg) > AeroMath.StallAngleDeg;

            // Forcas aerodinamicas
            if (speed > 0.5f)
            {
                Vector3 vDir = v / speed;
                float q = AeroMath.DynamicPressure(speed);
                float cl = AeroMath.LiftCoefficient(alphaDeg);
                float cd0 = AeroMath.ParasiteDrag
                    + (GearDown ? AeroMath.GearDragIncrement : 0f)
                    + (EngineFailed || _engine <= 0f ? AeroMath.WindmillDragIncrement : 0f);
                float cd = AeroMath.DragCoefficient(alphaDeg, cd0);

                Vector3 liftDir = Vector3.Cross(vDir, transform.right);
                if (liftDir.sqrMagnitude > 1e-4f)
                {
                    liftDir.Normalize();
                    float half = AeroMath.WingAreaM2 * 0.5f;
                    Vector3 com = _rb.worldCenterOfMass;
                    _rb.AddForceAtPosition(liftDir * (q * half * _leftWing * cl), com - transform.right * wingCenterOffset);
                    _rb.AddForceAtPosition(liftDir * (q * half * _rightWing * cl), com + transform.right * wingCenterOffset);
                }
                _rb.AddForce(-vDir * (q * AeroMath.WingAreaM2 * cd));
                // Deriva: forca lateral contra o derrapar
                _rb.AddForce(-transform.right * (q * sideForceArea * betaRad * 3f * _tail));
            }

            // Empuxo
            if (!EngineFailed && _engine > 0f)
                _rb.AddForce(transform.forward * AeroMath.ThrustN(Throttle, speed));

            // Torques (aceleracao angular, em eixos locais)
            Vector3 w = transform.InverseTransformDirection(_rb.angularVelocity);
            float auth = AeroMath.ControlAuthority(speed);
            float stab = Mathf.Clamp01((speed / AeroMath.ReferenceSpeedMs) * (speed / AeroMath.ReferenceSpeedMs)) * _tail;
            float tailAuth = Mathf.Lerp(0.25f, 1f, _tail);
            float yawAuth = wheels ? Mathf.Max(auth, Mathf.Clamp01(speed / 5f)) : auth;

            Vector3 target = new Vector3(
                -pitchIn * maxPitchRate * Mathf.Deg2Rad * auth * tailAuth,
                yawIn * maxYawRate * Mathf.Deg2Rad * yawAuth * tailAuth,
                -rollIn * maxRollRate * Mathf.Deg2Rad * auth);
            Vector3 accel = (target - w) * rateResponse;

            if (speed > 1f)
            {
                if (!wheels)
                {
                    float err = Mathf.Clamp((alphaDeg - AeroMath.TrimAngleDeg) * Mathf.Deg2Rad, -0.6f, 0.6f);
                    accel.x += err * pitchStability * stab;
                }
                accel.y += Mathf.Clamp(betaRad, -0.6f, 0.6f) * yawStability * stab;
            }
            if (!IsGrounded)
                accel.z += -transform.right.y * autoLevel * (1f - Mathf.Abs(rollIn));
            _rb.AddRelativeTorque(accel, ForceMode.Acceleration);

            // Solo: atrito lateral das rodas, resistencia de rolagem e freio
            if (wheels)
            {
                Vector3 fwd = Vector3.ProjectOnPlane(transform.forward, Vector3.up);
                if (fwd.sqrMagnitude > 1e-4f)
                {
                    fwd.Normalize();
                    Vector3 right = Vector3.Cross(Vector3.up, fwd);
                    float lat = Vector3.Dot(v, right);
                    float longi = Vector3.Dot(v, fwd);
                    float latAcc = Mathf.Clamp(-lat * lateralGrip, -maxLateralAccel, maxLateralAccel);
                    float decel = rollingResistance + (brake ? brakeDecel : 0f);
                    decel = Mathf.Min(decel, Mathf.Abs(longi) / Mathf.Max(dt, 1e-4f));
                    float longAcc = -Mathf.Sign(longi) * decel;
                    _rb.AddForce(right * latAcc + fwd * longAcc, ForceMode.Acceleration);
                }
            }
        }

        // ---------- Contatos ----------

        void OnCollisionEnter(Collision c) { HandleContacts(c, true); }
        void OnCollisionStay(Collision c) { HandleContacts(c, false); }

        void HandleContacts(Collision c, bool entering)
        {
            if (c.gameObject.name == "Debris") return;
            bool ground = false, wheel = false;
            for (int i = 0; i < c.contactCount; i++)
            {
                ContactPoint cp = c.GetContact(i);
                if (cp.normal.y < 0.5f) continue;
                ground = true;
                if (IsWheelName(PartNameOf(cp.thisCollider.transform))) wheel = true;
            }
            if (!ground) return;
            bool wasAirborne = !IsGrounded && _airborneTime > 0.3f;
            _groundTimer = 0.12f;
            if (wheel) _wheelTimer = 0.12f;
            if (entering && wasAirborne)
            {
                LastTouchdownSinkRate = Mathf.Max(0f, -_lastVelocity.y);
                _airborneTime = 0f;
                var h = Touchdown;
                if (h != null) h(LastTouchdownSinkRate);
            }
        }

        // ---------- Utilidades ----------

        string PartNameOf(Transform t)
        {
            while (t != null && t.parent != transform && t != transform) t = t.parent;
            return t != null ? t.name : "";
        }

        static bool IsWheelName(string n) { return n == "GearFront" || n == "GearLeft" || n == "GearRight"; }

        void ApplyGearVisual()
        {
            foreach (var n in new[] { "GearFront", "GearLeft", "GearRight" })
            {
                Transform t = transform.Find(n);
                if (t != null) t.gameObject.SetActive(GearDown);
            }
        }
    }
}
