using UnityEngine;
using Aviao.Flight;
using Aviao.Toys;

namespace Aviao.Cockpit
{
    /// <summary>Faz uma peca balancar conforme as aceleracoes do aviao (curvas, rajadas, toque) e a vibracao do motor.</summary>
    public class CabinToy : MonoBehaviour
    {
        public float Hz = 2.2f, Damping = 0.12f, Gain = 1.4f, MaxDeg = 35f;
        public bool Hanging;

        BobSpring _spring;
        AircraftController _ac;
        Rigidbody _body;
        Vector3 _lastVelocity, _accel;
        Quaternion _rest;

        void Start()
        {
            _ac = GetComponentInParent<AircraftController>();
            _body = GetComponentInParent<Rigidbody>();
            if (_body != null) _lastVelocity = _body.linearVelocity;
            _rest = transform.localRotation;
        }

        void FixedUpdate()
        {
            if (_body == null) return;
            Vector3 v = _body.linearVelocity;
            Vector3 a = Vector3.ClampMagnitude((v - _lastVelocity) / Time.fixedDeltaTime, 40f);
            _lastVelocity = v;
            _accel = Vector3.Lerp(_accel, a, 0.35f);
        }

        void Update()
        {
            float dt = Time.deltaTime;
            if (dt <= 0f || _ac == null) return;
            Vector3 felt = _ac.transform.InverseTransformDirection(Physics.gravity - _accel);
            if (!_ac.EngineFailed) // tremor do motor
                _spring.Velocity += Random.insideUnitCircle * ((6f + 18f * _ac.Throttle) * Mathf.Sqrt(dt * 60f));
            _spring.Step(BobSpring.Lean(felt) * Gain, Hz, Damping, MaxDeg, dt);
            float sign = Hanging ? -1f : 1f;
            transform.localRotation = _rest * Quaternion.Euler(sign * _spring.Angle.y, 0f, -sign * _spring.Angle.x);
        }
    }
}
