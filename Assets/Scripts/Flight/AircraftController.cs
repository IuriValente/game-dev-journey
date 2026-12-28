using System;
using UnityEngine;
using Aviao.Data;
using Aviao.Input;

namespace Aviao.Flight
{
    /// <summary>
    /// Fisica do aviao: sustentacao, arrasto, empuxo, comandos, vento, efeito solo e atrito das rodas.
    /// Os numeros vem da ficha do aviao escolhido (AircraftCatalog, aplicada pelo PlaneSelector);
    /// sem ficha, valem os padroes de AircraftSpecs (Guarani G-180).
    /// As forcas usam a velocidade em relacao ao AR (velocidade do chao menos o vento).
    /// Convencao dos comandos: Pitch +1 = nariz sobe; Roll +1 = asa direita desce; Yaw +1 = leme a direita.
    /// Numeros ajustaveis: AircraftSpecs (aviao e comandos) e WindSettings (vento, no Inspector deste componente).
    /// </summary>
    [RequireComponent(typeof(Rigidbody))]
    public class AircraftController : MonoBehaviour
    {
        [Tooltip("Arquivo de dados do aviao (Assets/Data/Aviao). Vazio = valores padrao do protótipo.")]
        [SerializeField] AircraftDefinition definition;

        [Header("Vento")]
        [Tooltip("Vento medio + turbulencia (modelo Dryden). Mesma semente = mesmas rajadas.")]
        [SerializeField] WindSettings wind = new WindSettings();
        [Tooltip("Nome do objeto da cena cujos filhos sao os predios (turbulencia extra perto deles).")]
        [SerializeField] string buildingsRootName = "Predios";

        AircraftSpecs _s;
        FlapSystem _flaps;

        Rigidbody _rb;
        FlightInput _input;
        WindModel _wind;
        Vector3 _windNow;
        float _airspeedMs;
        float _leftWing = 1f, _rightWing = 1f, _tail = 1f, _engine = 1f;
        float _groundTimer, _wheelTimer, _airborneTime;
        Vector3 _lastVelocity;
        bool _physicsSetup;

        string _displayName;
        float _inducedScale = 1f;
        static readonly RaycastHit[] GroundHits = new RaycastHit[8];

        /// <summary>Dados do aviao em uso (velocidades de referencia, nome etc.).</summary>
        public AircraftSpecs Specs { get { if (_s == null) ApplyDefinition(definition); return _s; } }
        /// <summary>Nome do aviao para HUD/briefing.</summary>
        public string DisplayName
        {
            get
            {
                if (!string.IsNullOrEmpty(_displayName)) return _displayName;
                return definition != null ? definition.displayName : "Monomotor Leve";
            }
        }
        /// <summary>Multiplicador do arrasto induzido agora (1 = longe do chao; menor = efeito solo).</summary>
        public float GroundEffectInducedScale { get { return _inducedScale; } }

        public float Throttle { get; private set; }
        public bool EngineFailed { get; private set; }
        public bool GearDown { get; private set; } = true;
        public bool IsGrounded { get { return _groundTimer > 0f; } }
        /// <summary>Velocidade em relacao ao AR (o que o velocimetro mostra), ja descontado o vento.</summary>
        public float AirspeedKmh { get { return AeroMath.MsToKmh(_airspeedMs); } }
        /// <summary>Velocidade em relacao ao chao (km/h).</summary>
        public float GroundSpeedKmh { get { return _rb != null ? AeroMath.MsToKmh(_rb.linearVelocity.magnitude) : 0f; } }
        /// <summary>Vento no aviao agora (m/s, mundo, para onde sopra), com rajadas.</summary>
        public Vector3 WindVector { get { return _windNow; } }
        /// <summary>Ajustes do vento em uso (para o HUD).</summary>
        public WindSettings WindSettings { get { return wind; } }
        /// <summary>Freio aereo comandado (botao F / L1 alterna).</summary>
        public bool AirbrakeDeployed { get; private set; }
        /// <summary>Posicao real do freio aereo: 0 = fechado, 1 = todo aberto (abre/fecha em airbrakeDeployTime).</summary>
        public float AirbrakePosition { get; private set; }

        // ---- Flaps (ligar aqui os botoes, a tela e a animacao) ----
        /// <summary>Quantos estagios de flap este aviao tem, sem contar "recolhido" (Carcara 1, os outros 3; 0 = sem flaps).</summary>
        public int FlapStageCount { get { return Flaps.StageCount; } }
        /// <summary>Estagio pedido na alavanca: 0 = recolhido, FlapStageCount = todo baixado.</summary>
        public int FlapStage { get { return Flaps.Stage; } }
        /// <summary>Posicao real do flap: 0 = recolhido, 1 = todo baixado (move aos poucos; use na animacao).</summary>
        public float FlapPosition { get { return Flaps.Position; } }
        /// <summary>Angulo real do flap agora (graus).</summary>
        public float FlapAngleDeg { get { return Flaps.AngleDeg; } }
        /// <summary>Rapido demais para o estagio pedido: o vento empurra o flap de volta (avisar na tela).</summary>
        public bool FlapOverspeed { get { return Flaps.Overspeed; } }
        /// <summary>Velocidade maxima (km/h) do estagio pedido. 0 = recolhido.</summary>
        public float FlapLimitKmh { get { return Flaps.LimitKmh; } }
        /// <summary>Velocidade de estol (km/h) agora, em voo reto, ja com o flap (sem o freio aereo).</summary>
        public float CurrentStallSpeedKmh { get { return Flaps.Specs.StallSpeedKmh; } }
        /// <summary>Baixa um estagio de flap. Devolve false se ja estava todo baixado.</summary>
        void OnFlapExtend() { ExtendFlaps(); }
        void OnFlapRetract() { RetractFlaps(); }
        public bool ExtendFlaps() { return Flaps.Extend(); }
        /// <summary>Recolhe um estagio de flap. Devolve false se ja estava recolhido.</summary>
        public bool RetractFlaps() { return Flaps.Retract(); }
        FlapSystem Flaps { get { if (_flaps == null) ApplyDefinition(definition); return _flaps; } }

        public float AltitudeM { get { return transform.position.y; } }
        public float VerticalSpeedMs { get { return _rb != null ? _rb.linearVelocity.y : 0f; } }
        public bool IsStalled { get; private set; }
        /// <summary>Aviso de estol (buzina e luz): perto do angulo de estol, ANTES de estolar. So no ar.</summary>
        public bool StallWarning { get; private set; }
        /// <summary>0 = sem parafuso; 1 = parafuso desenvolvido.</summary>
        public float SpinFraction { get; private set; }
        /// <summary>Em parafuso (para o aviso "PARAFUSO" do HUD).</summary>
        public bool IsSpinning { get { return SpinFraction > HandlingModel.SpinWarningFraction && !IsGrounded; } }
        /// <summary>O que o painel mostra: no ar, a velocidade do ar; no chao, a do chao (parado = 0, mesmo com vento).</summary>
        public float DisplaySpeedKmh { get { return IsGrounded ? GroundSpeedKmh : AirspeedKmh; } }
        /// <summary>Fator de carga atual (g): sustentacao / peso. 1 = voo reto.</summary>
        public float LoadFactor { get; private set; } = 1f;
        float _overUltimate;
        public float LastTouchdownSinkRate { get; private set; }

        /// <summary>Disparado no primeiro contato com o chao depois de voar; parametro = velocidade de descida (m/s).</summary>
        public event Action<float> Touchdown;

        void Awake()
        {
            _rb = GetComponent<Rigidbody>();
            _input = GetComponent<FlightInput>();
            if (_s == null) ApplyDefinition(definition);
        }

        /// <summary>
        /// Aplica os dados de um aviao (massa, inercia, curvas). null = valores padrao.
        /// Pode ser chamado antes ou depois do Awake (ex.: pelo MissionManager).
        /// </summary>
        public void ApplyDefinition(AircraftDefinition def)
        {
            if (def != null) { definition = def; _displayName = null; }
            _s = def != null ? def.specs : (definition != null ? definition.specs : null);
            if (_s == null) _s = new AircraftSpecs();
            ApplyToBody();
        }

        /// <summary>
        /// Aplica uma ficha de voo pronta (ex.: AircraftCatalog, escolhida no menu de avioes).
        /// Chamar depois de montar as pecas do aviao: a inercia e fixada aqui e nao muda com os colliders.
        /// </summary>
        public void ApplySpecs(AircraftSpecs specs, string displayName)
        {
            _s = specs ?? new AircraftSpecs();
            _displayName = displayName;
            _wind = null; // o filtro de rajadas depende da envergadura: recria com a ficha nova
            ApplyToBody();
            if (!_s.retractableGear) GearDown = true;
        }

        void ApplyToBody()
        {
            _s.Sanitize(); // evita NaN na fisica se algum numero foi zerado no Inspector
            _flaps = new FlapSystem(_s); // ficha nova = flaps recolhidos
            if (_rb == null) _rb = GetComponent<Rigidbody>();
            _rb.mass = _s.massKg;
            _rb.linearDamping = 0f;
            _rb.angularDamping = 0f;
            _rb.useGravity = true;
            _rb.interpolation = RigidbodyInterpolation.Interpolate;
            _rb.collisionDetectionMode = CollisionDetectionMode.ContinuousDynamic;
            _rb.sleepThreshold = 0f;
            _rb.centerOfMass = _s.centerOfMass;
            _rb.inertiaTensor = _s.inertia;
            _rb.inertiaTensorRotation = Quaternion.identity;
        }

        void OnEnable()
        {
            if (_input == null) _input = GetComponent<FlightInput>();
            if (_input != null)
            {
                _input.GearToggled += ToggleGear;
                _input.AirbrakeToggled += ToggleAirbrake;
                _input.FlapExtendPressed += OnFlapExtend;
                _input.FlapRetractPressed += OnFlapRetract;
            }
        }

        void OnDisable()
        {
            if (_input != null)
            {
                _input.GearToggled -= ToggleGear;
                _input.AirbrakeToggled -= ToggleAirbrake;
                _input.FlapExtendPressed -= OnFlapExtend;
                _input.FlapRetractPressed -= OnFlapRetract;
            }
        }

        void Start()
        {
            SetupPhysicsMaterials();
            ApplyGearVisual();
            EnsureWind();
        }

        void EnsureWind()
        {
            if (_wind != null) return;
            if (wind == null) wind = new WindSettings();
            _wind = new WindModel(wind, Specs.WingSpanM);
            // Predios: so as caixas (Bounds) entram no modelo puro, uma vez.
            var root = string.IsNullOrEmpty(buildingsRootName) ? null : GameObject.Find(buildingsRootName);
            if (root != null)
                foreach (var c in root.GetComponentsInChildren<Collider>())
                    _wind.AddObstacle(c.bounds);
        }

        /// <summary>Recomeca o vento do zero (mesmas rajadas de antes, mesma semente).</summary>
        public void ResetWind()
        {
            EnsureWind();
            _wind.Reset();
            _windNow = _wind.Step(0f, transform.position, 0f);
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
            AirbrakeDeployed = false;
            AirbrakePosition = 0f;
            Flaps.Reset();
            _groundTimer = 0f; _wheelTimer = 0f; _airborneTime = 0f;
            _lastVelocity = _rb.linearVelocity;
            ResetWind();
            // A velocidade inicial da missao e velocidade do AR (como o piloto leria no velocimetro).
            _rb.linearVelocity = _rb.linearVelocity + _windNow;
            _airspeedMs = (_rb.linearVelocity - _windNow).magnitude;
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

        /// <summary>Abre/fecha o freio aereo (alternar, como a alavanca de um aviao real: fica onde foi posta).</summary>
        public void ToggleAirbrake()
        {
            AirbrakeDeployed = !AirbrakeDeployed;
        }

        /// <summary>Trem recolhivel neste aviao? (Guarani e asa alta: trem fixo, como os reais.)</summary>
        public bool HasRetractableGear { get { return Specs.retractableGear; } }

        public void ToggleGear()
        {
            if (!Specs.retractableGear) return; // trem fixo: a alavanca nao existe no aviao real
            if (GearDown && IsGrounded) return; // nao recolhe no chao
            GearDown = !GearDown;
            ApplyGearVisual();
        }

        // Passar do limite de G machuca a estrutura; passar muito arranca uma asa (GLoadRules).
        void CheckStructure(float load, float dt)
        {
            if (_specsDamage == null) _specsDamage = GetComponent<Aviao.Damage.DamageSystem>();
            if (_specsDamage == null || _specsDamage.IsDestroyed) return;
            float pos = _s.gLimitPositive, neg = _s.gLimitNegative;
            float rate = GLoadRules.DamagePerSecond(load, pos, neg);
            if (rate > 0f) _specsDamage.ApplyStress(rate * dt);
            _overUltimate = GLoadRules.BeyondUltimate(load, pos, neg) ? _overUltimate + dt : 0f;
            if (_overUltimate >= GLoadRules.BreakTime)
            {
                _overUltimate = 0f;
                if (_leftWing > 0f && _rightWing > 0f) _specsDamage.DetachPart(UnityEngine.Random.value < 0.5f ? "WingLeft" : "WingRight");
            }
        }
        Aviao.Damage.DamageSystem _specsDamage;

        // ---------- Simulacao ----------

        void FixedUpdate()
        {
            float dt = Time.fixedDeltaTime;
            Vector3 v = _rb.linearVelocity; // velocidade em relacao ao CHAO (rodas, toque, descida)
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
            if (!EngineFailed) Throttle = Mathf.Clamp01(Throttle + thrDelta * _s.throttleRate * dt);

            // Freio aereo: abre/fecha aos poucos (sem degrau de forca).
            float abTarget = AirbrakeDeployed ? 1f : 0f;
            AirbrakePosition = Mathf.MoveTowards(AirbrakePosition, abTarget, dt / _s.airbrakeDeployTime);

            // Vento: tudo o que e aerodinamico usa a velocidade em relacao ao AR.
            EnsureWind();
            _windNow = _wind.Step(dt, _rb.worldCenterOfMass, _airspeedMs);
            Vector3 vAir = v - _windNow;
            float air = vAir.magnitude;
            _airspeedMs = air;

            // Flaps: dai em diante a aerodinamica usa a ficha "com flap" (recolhido = a propria _s).
            Flaps.Step(dt, air);
            AircraftSpecs aero = Flaps.Specs;

            bool wheels = _wheelTimer > 0f;
            Vector3 vLocal = transform.InverseTransformDirection(vAir);
            float alphaDeg = air > HandlingModel.MinAeroSpeedMs ? Mathf.Atan2(-vLocal.y, vLocal.z) * Mathf.Rad2Deg : 0f;
            float betaRad = air > HandlingModel.MinAeroSpeedMs ? Mathf.Atan2(vLocal.x, vLocal.z) : 0f;
            // Calculado a cada passo (1 raiz quadrada): ajustes ao vivo no Inspector valem na hora.
            float liftFactor = Mathf.Lerp(1f, _s.airbrakeLiftFactor, AirbrakePosition);
            float stallSpeed = aero.StallSpeedMs / Mathf.Sqrt(Mathf.Max(liftFactor, 0.1f));
            IsStalled = air < stallSpeed || Mathf.Abs(alphaDeg) > aero.stallAngleDeg;
            bool flying = !IsGrounded && air > HandlingModel.MinAeroSpeedMs;
            StallWarning = flying && (IsStalled || HandlingModel.StallWarning(alphaDeg, aero));

            // Forcas aerodinamicas
            bool windmilling = EngineFailed || _engine <= 0f;
            float liftN = 0f;
            _inducedScale = GroundEffectScale();
            float load = 0f;
            if (air > 0.5f)
            {
                Vector3 vDir = vAir / air;
                float q = AeroMath.DynamicPressure(air);
                float cl, cd;
                AeroMath.Coefficients(aero, alphaDeg, GearDown, windmilling, AirbrakePosition, out cl, out cd, _inducedScale);

                Vector3 liftDir = Vector3.Cross(vDir, transform.right);
                if (liftDir.sqrMagnitude > 1e-4f)
                {
                    liftDir.Normalize();
                    float half = _s.wingAreaM2 * 0.5f;
                    Vector3 com = _rb.worldCenterOfMass;
                    _rb.AddForceAtPosition(liftDir * (q * half * _leftWing * cl), com - transform.right * _s.wingCenterOffset);
                    _rb.AddForceAtPosition(liftDir * (q * half * _rightWing * cl), com + transform.right * _s.wingCenterOffset);
                    load = q * half * (_leftWing + _rightWing) * cl / (_rb.mass * 9.81f);
                    // Parte da sustentacao que alivia as rodas (para o atrito e o freio).
                    liftN = q * half * (_leftWing + _rightWing) * cl * Mathf.Max(0f, liftDir.y);
                }
                _rb.AddForce(-vDir * (q * _s.wingAreaM2 * cd));
                // Deriva: forca lateral contra o derrapar
                _rb.AddForce(-transform.right * (q * _s.sideForceArea * betaRad * 3f * _tail));
            }

            LoadFactor = load;
            CheckStructure(load, dt);

            // Empuxo (helice de passo fixo: cai com a velocidade do ar)
            if (!EngineFailed && _engine > 0f)
                _rb.AddForce(transform.forward * AeroMath.PropThrustN(Throttle, air, _s));

            // Torques (aceleracao angular, em eixos locais): modelo puro em Core/HandlingModel.cs
            var st = new HandlingState
            {
                airspeedMs = air,
                alphaDeg = alphaDeg,
                betaRad = betaRad,
                angularVelocityLocal = transform.InverseTransformDirection(_rb.angularVelocity),
                pitchIn = pitchIn, rollIn = rollIn, yawIn = yawIn,
                onWheels = wheels,
                grounded = IsGrounded,
                tail = _tail,
                gustRollRate = _wind.RollGustRate,
                rightWingUp = transform.right.y,
            };
            _rb.AddRelativeTorque(HandlingModel.AngularAcceleration(st, aero), ForceMode.Acceleration);
            SpinFraction = flying && !wheels ? HandlingModel.SpinFraction(alphaDeg, st.angularVelocityLocal, aero, air) : 0f;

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
                    float latAcc = Mathf.Clamp(-lat * _s.lateralGrip, -_s.maxLateralAccel, _s.maxLateralAccel);
                    // Atrito proporcional ao peso que esta nas rodas (peso - sustentacao), como no aviao real.
                    float mu = _s.rollingFrictionCoefficient + (brake ? _s.brakeFrictionCoefficient * _s.brakeGameBoost : 0f);
                    float decel = AeroMath.WheelFrictionDecel(mu, liftN, _rb.mass);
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

        /// <summary>
        /// Efeito solo: mede a altura do chao (ou telhado) logo abaixo com um raio e aplica a formula de
        /// McCormick. Ignora pecas com Rigidbody (o proprio aviao e os destrocos). Longe do chao = 1.
        /// </summary>
        float GroundEffectScale()
        {
            if (_s.groundEffectStrength <= 0f) return 1f;
            float span = _s.WingSpanM;
            float maxDist = span * _s.groundEffectHeightSpans + Mathf.Max(0f, -_s.wingHeightAboveCgM);
            int n = Physics.RaycastNonAlloc(_rb.worldCenterOfMass, Vector3.down, GroundHits, maxDist,
                                            Physics.DefaultRaycastLayers, QueryTriggerInteraction.Ignore);
            float best = float.MaxValue;
            for (int i = 0; i < n; i++)
            {
                Collider c = GroundHits[i].collider;
                if (c == null || c.attachedRigidbody != null) continue;
                if (GroundHits[i].distance < best) best = GroundHits[i].distance;
            }
            if (best == float.MaxValue) return 1f;
            return AeroMath.GroundEffectInducedScale(best + _s.wingHeightAboveCgM, span, _s.groundEffectStrength);
        }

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
