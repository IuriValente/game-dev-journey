using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Rendering;

namespace Aviao.Camera
{
    /// <summary>
    /// Camera do aviao com dois modos, trocados com C (teclado) ou R3 (controle):
    /// - Externa: atras e acima do alvo, suave, sem atravessar o chao.
    /// - Cabine: visao do piloto dentro da cabine em voxel (Aviao.Cockpit): painel, relogios, manche.
    /// Quando o aviao e destruido, volta sozinha para a externa para mostrar a explosao.
    /// </summary>
    public class ChaseCamera : MonoBehaviour
    {
        public enum CameraMode { Externa, Cabine }

        public Transform Target;
        public float Distance = 14f;
        public float Height = 4.5f;
        public float PositionSmooth = 6f;
        public float RotationSmooth = 5f;
        public float MinGroundClearance = 1.5f;
        public float LookAhead = 8f;

        [Header("Cabine")]
        // O olho do piloto e o filho "Cockpit/Eye" do aviao (criado por CockpitBuilder).
        public float CockpitNearClip = 0.05f;
        public float CockpitFov = 70f;

        public CameraMode Mode { get; private set; } = CameraMode.Externa;

        Vector3 _lastFlatForward = Vector3.forward;
        readonly RaycastHit[] _hits = new RaycastHit[16];
        bool _initialized;
        readonly CameraFeel _feel = new CameraFeel();
        Vector3 _shakeOffset;
        Quaternion _shakeRotation = Quaternion.identity;
        UnityEngine.Camera _cam;
        Transform _cockpit, _eye;
        List<GameObject> _nose = new List<GameObject>();
        // Partes do aviao escondidas por dentro (continuam fazendo sombra) e como estavam antes.
        readonly List<Renderer> _hiddenParts = new List<Renderer>();
        readonly List<ShadowCastingMode> _hiddenModes = new List<ShadowCastingMode>();
        readonly string[] _hiddenPartNames = { "Fuselage", "Engine" };
        float _externalNearClip, _externalFov;
        Aviao.Input.FlightInput _input;
        Aviao.Damage.DamageSystem _damage;

        void Awake()
        {
            _cam = GetComponent<UnityEngine.Camera>();
            if (_cam != null) { _externalNearClip = _cam.nearClipPlane; _externalFov = _cam.fieldOfView; }
        }

        void OnEnable() => Hook();

        void OnDisable()
        {
            if (_input != null) _input.CameraTogglePressed -= Toggle;
            _input = null;
        }

        void Hook()
        {
            if (_input != null || Target == null) return;
            _input = Target.GetComponentInParent<Aviao.Input.FlightInput>();
            if (_input == null) _input = FindAnyObjectByType<Aviao.Input.FlightInput>();
            if (_input != null) _input.CameraTogglePressed += Toggle;
            _damage = Target.GetComponentInParent<Aviao.Damage.DamageSystem>();
        }

        public void Toggle()
        {
            if (_damage != null && _damage.IsDestroyed) return; // sem cabine depois da explosao
            SetMode(Mode == CameraMode.Externa ? CameraMode.Cabine : CameraMode.Externa);
        }

        public void SetMode(CameraMode m)
        {
            Mode = m;
            if (m == CameraMode.Cabine) EnterCockpit(); else ExitCockpit();
            if (_cam != null)
            {
                _cam.nearClipPlane = m == CameraMode.Cabine ? CockpitNearClip : _externalNearClip;
                _cam.fieldOfView = m == CameraMode.Cabine ? CockpitFov : _externalFov;
            }
            if (m == CameraMode.Externa) _initialized = false; // reposiciona sem "voar" de dentro da cabine
        }

        public void SetTarget(Transform t)
        {
            Target = t;
            _cockpit = null; _eye = null; RestoreParts();
            if (t != null) _lastFlatForward = FlatForward(t);
            Hook();
        }

        Vector3 FlatForward(Transform t)
        {
            Vector3 f = t.forward; f.y = 0f;
            if (f.sqrMagnitude > 0.01f) _lastFlatForward = f.normalized;
            return _lastFlatForward;
        }

        void LateUpdate()
        {
            if (Target == null) return;
            Hook();
            // tira o tremor do quadro anterior antes de posicionar
            transform.position -= _shakeOffset;
            transform.rotation = transform.rotation * Quaternion.Inverse(_shakeRotation);
            _shakeOffset = Vector3.zero;
            _shakeRotation = Quaternion.identity;
            Place();
            Shake();
        }

        void Shake()
        {
            bool cockpit = Mode == CameraMode.Cabine;
            _feel.Step(Target, Time.deltaTime, cockpit, out Vector3 offset, out Vector3 euler, out float fov);
            _shakeOffset = offset;
            _shakeRotation = Quaternion.Euler(euler);
            transform.position += _shakeOffset;
            transform.rotation = transform.rotation * _shakeRotation;
            if (_cam != null) _cam.fieldOfView = (cockpit ? CockpitFov : _externalFov) + fov;
        }

        void Place()
        {

            if (Mode == CameraMode.Cabine)
            {
                if (_damage != null && _damage.IsDestroyed) { SetMode(CameraMode.Externa); }
                else
                {
                    // Presa ao aviao: inclina junto com ele, como um piloto de verdade.
                    if (_eye != null) transform.SetPositionAndRotation(_eye.position, _eye.rotation);
                    else transform.SetPositionAndRotation(Target.TransformPoint(new Vector3(-0.14f, 0.3f, 0.76f)), Target.rotation);
                    return;
                }
            }

            Vector3 flat = FlatForward(Target);
            Vector3 desired = Target.position - flat * Distance + Vector3.up * Height;
            desired = KeepAboveGround(desired);

            if (!_initialized) { transform.position = desired; _initialized = true; }
            float dt = Time.unscaledDeltaTime;
            transform.position = Vector3.Lerp(transform.position, desired, 1f - Mathf.Exp(-PositionSmooth * dt));
            transform.position = KeepAboveGround(transform.position);

            Vector3 look = Target.position + flat * LookAhead - transform.position;
            if (look.sqrMagnitude > 0.001f)
            {
                var rot = Quaternion.LookRotation(look.normalized, Vector3.up);
                transform.rotation = Quaternion.Slerp(transform.rotation, rot, 1f - Mathf.Exp(-RotationSmooth * dt));
            }
        }

        // Cria a cabine (uma vez), liga e esconde as partes que atrapalham a visao por dentro.
        void EnterCockpit()
        {
            if (Target == null) return;
            if (_cockpit == null)
            {
                Transform existing = Target.Find(Aviao.Cockpit.CockpitBuilder.RootName);
                if (existing == null)
                {
                    GameObject built = Aviao.Cockpit.CockpitBuilder.Build(Target);
                    existing = built != null ? built.transform : null;
                }
                _cockpit = existing;
                _eye = _cockpit != null ? _cockpit.Find(Aviao.Cockpit.CockpitBuilder.EyeName) : null;
            }
            if (_cockpit != null) _cockpit.gameObject.SetActive(true);

            // Fuselagem e motor ficam invisiveis (so fazem sombra): senao o piloto veria paredes de voxel
            // solido por dentro e o bloco do motor no meio da tela. A asa continua visivel la fora.
            RestoreParts();
            foreach (string n in _hiddenPartNames)
            {
                Transform part = Target.Find(n);
                Renderer r = part != null ? part.GetComponent<Renderer>() : null;
                if (r == null) continue;
                _hiddenParts.Add(r);
                _hiddenModes.Add(r.shadowCastingMode);
                r.shadowCastingMode = ShadowCastingMode.ShadowsOnly;
            }
            // detalhes pintados por cima da fuselagem (piloto visto de fora) tambem somem na cabine
            Transform body = Target.Find("Fuselage");
            if (body != null)
                foreach (Renderer r in body.GetComponentsInChildren<Renderer>())
                {
                    if (r.name != Aviao.Voxels.PlaneDecals.OutsideOnly) continue;
                    _hiddenParts.Add(r);
                    _hiddenModes.Add(r.shadowCastingMode);
                    r.shadowCastingMode = ShadowCastingMode.ShadowsOnly;
                }
            // o nariz (a frente do painel) continua visivel, para a helice nao ficar solta no ar
            _nose = Aviao.Cockpit.CockpitNose.Build(Target, _eye);
        }

        void ExitCockpit()
        {
            if (_cockpit != null) _cockpit.gameObject.SetActive(false);
            RestoreParts();
        }

        void RestoreParts()
        {
            foreach (var n in _nose) if (n != null) Destroy(n);
            _nose.Clear();
            for (int i = 0; i < _hiddenParts.Count; i++)
                if (_hiddenParts[i] != null) _hiddenParts[i].shadowCastingMode = _hiddenModes[i];
            _hiddenParts.Clear();
            _hiddenModes.Clear();
        }

        // Raio de cima para baixo; so conta colisores sem Rigidbody (cenario), para ignorar o proprio aviao.
        Vector3 KeepAboveGround(Vector3 p)
        {
            int n = Physics.RaycastNonAlloc(p + Vector3.up * 200f, Vector3.down, _hits, 400f, ~0, QueryTriggerInteraction.Ignore);
            float groundY = float.NegativeInfinity;
            for (int i = 0; i < n; i++)
            {
                if (_hits[i].collider.attachedRigidbody != null) continue;
                if (_hits[i].point.y > groundY) groundY = _hits[i].point.y;
            }
            float minY = groundY + MinGroundClearance;
            if (groundY > float.NegativeInfinity && p.y < minY) p.y = minY;
            return p;
        }
    }
}
