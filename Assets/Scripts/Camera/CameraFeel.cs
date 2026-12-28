using UnityEngine;
using Aviao.Damage;
using Aviao.Flight;

namespace Aviao.Camera
{
    /// <summary>
    /// "Peso" do voo na camera: tremor do motor, rajadas e solavancos, aviso do estol, rolagem na pista/mato,
    /// pancada no toque e o campo de visao que abre com a velocidade. So mexe na camera, nunca na fisica.
    /// </summary>
    public class CameraFeel
    {
        /// <summary>Forca geral do tremor e do balanco de cabeca. Baixa de proposito: forte demais enjoa.</summary>
        public const float Comfort = 0.3f;

        Rigidbody _body;
        AircraftController _ac;
        DamageSystem _damage;
        Vector3 _lastVelocity, _accel, _smoothAccel;
        float _jolt, _sampleTime;
        bool _wasFailed, _wasGrounded;

        /// <summary>Calcula o deslocamento, o giro e o acrescimo de FOV deste quadro.</summary>
        public void Step(Transform target, float dt, bool cockpit, out Vector3 offset, out Vector3 euler, out float fov)
        {
            offset = euler = Vector3.zero;
            fov = 0f;
            if (_ac == null)
            {
                _ac = target.GetComponentInParent<AircraftController>();
                _body = target.GetComponentInParent<Rigidbody>();
                _damage = target.GetComponentInParent<DamageSystem>();
                if (_ac == null || _body == null) return;
                _lastVelocity = _body.linearVelocity;
                _sampleTime = Time.fixedTime;
            }
            if (dt <= 0f || (_damage != null && _damage.IsDestroyed)) return;

            float elapsed = Time.fixedTime - _sampleTime;
            if (elapsed > 0f) // a fisica andou: mede a aceleracao
            {
                Vector3 v = _body.linearVelocity;
                _accel = Vector3.ClampMagnitude((v - _lastVelocity) / elapsed, 40f);
                _lastVelocity = v;
                _sampleTime = Time.fixedTime;
            }
            _smoothAccel = Vector3.Lerp(_smoothAccel, _accel, 1f - Mathf.Exp(-3f * dt));
            float bumps = (_accel - _smoothAccel).magnitude; // so o que e brusco: rajada, solavanco

            float speed = _ac.AirspeedKmh;
            bool grounded = _ac.IsGrounded;
            if (_ac.EngineFailed && !_wasFailed) _jolt = 1f;           // o motor "trava"
            if (grounded && !_wasGrounded) _jolt = Mathf.Max(_jolt, Mathf.Clamp01(_ac.LastTouchdownSinkRate / 3f));
            _wasFailed = _ac.EngineFailed;
            _wasGrounded = grounded;
            _jolt = Mathf.MoveTowards(_jolt, 0f, dt * 1.6f);

            float engine = _ac.EngineFailed ? 0f : 0.05f + 0.10f * _ac.Throttle;
            float air = Mathf.Clamp01((speed - 150f) / 150f) * 0.25f;
            float stall = _ac.IsStalled && !grounded ? 0.8f : 0f;
            float roll = grounded ? Mathf.Clamp01(speed / 110f) * 0.7f : 0f;
            float shake = engine + air + stall + roll + Mathf.Clamp01(bumps / 6f) * 0.8f + _jolt * 1.5f;
            shake *= Comfort;

            float t = Time.time * 23f;
            var noise = new Vector3(Noise(t, 1.7f), Noise(t, 9.3f), Noise(t, 4.1f));
            offset = noise * shake * (cockpit ? 0.006f : 0.12f);
            euler = new Vector3(noise.y, noise.z, noise.x) * shake * (cockpit ? 0.55f : 0.35f);

            // corpo do piloto: a cabeca vai para onde a aceleracao empurra
            if (cockpit)
            {
                Vector3 local = target.InverseTransformDirection(_smoothAccel);
                offset += target.TransformDirection(Vector3.ClampMagnitude(-local * 0.0035f, 0.035f)) * Comfort;
                euler.x += (Mathf.Clamp(local.z * 0.25f, -2f, 2f) + _jolt * 3f) * Comfort;
            }

            fov = Mathf.Clamp01((speed - 90f) / 210f) * (cockpit ? 5f : 8f);
        }

        static float Noise(float t, float seed) { return Mathf.PerlinNoise(t, seed) * 2f - 1f; }
    }
}
