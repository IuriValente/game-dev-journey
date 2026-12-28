using UnityEngine;
using UnityEngine.Rendering;
using Aviao.Flight;

namespace Aviao.Gameplay
{
    /// <summary>
    /// Fumaca em blocos e faiscas quando o motor falha (so visual). Os blocos saem atras da cabine, para
    /// nao piscarem na visao de dentro, e somem quando chegam perto demais da camera.
    /// </summary>
    public class EngineSmoke : MonoBehaviour
    {
        const int PuffCount = 700, SparkCount = 30, MaxPuffsPerFrame = 24;
        const float PuffLife = 2f, SparkLife = 0.45f, PuffEvery = 0.003f, HideNearCamera = 9f;

        struct Bit { public Transform t; public Renderer r; public Vector3 velocity; public float age, size; public bool alive; }

        readonly Bit[] _puffs = new Bit[PuffCount], _sparks = new Bit[SparkCount];
        AircraftController _aircraft;
        Rigidbody _body;
        Transform _pool;
        Material _dark, _light, _glow;
        float _nextPuff, _nextSpark;
        int _puff, _spark;

        void Start()
        {
            _aircraft = GetComponent<AircraftController>();
            _body = GetComponent<Rigidbody>();
            _pool = new GameObject("Fumaca do motor").transform;
            _dark = Smoke(new Color(0.20f, 0.18f, 0.17f, 0.55f));
            _light = Smoke(new Color(0.55f, 0.53f, 0.52f, 0.45f));
            _glow = new Material(Shader.Find("Sprites/Default")) { color = new Color(2.4f, 1.5f, 0.35f, 1f) }; // brilha
            for (int i = 0; i < PuffCount; i++) _puffs[i] = Make(i % 2 == 0 ? _light : _dark);
            for (int i = 0; i < SparkCount; i++) _sparks[i] = Make(_glow);
        }

        // Meio transparente. O shader "Sprites/Default" ja vai na build e nao depende de variantes do URP/Lit.
        static Material Smoke(Color color)
        {
            return new Material(Shader.Find("Sprites/Default")) { color = color, enableInstancing = true };
        }

        Bit Make(Material material)
        {
            var go = GameObject.CreatePrimitive(PrimitiveType.Cube);
            DestroyImmediate(go.GetComponent<Collider>());
            go.transform.SetParent(_pool, false);
            var r = go.GetComponent<Renderer>();
            r.sharedMaterial = material;
            r.shadowCastingMode = ShadowCastingMode.Off;
            go.SetActive(false);
            return new Bit { t = go.transform, r = r };
        }

        void LateUpdate()
        {
            float dt = Time.deltaTime;
            if (_aircraft == null || dt <= 0f) return;
            Vector3 velocity = _body != null ? _body.linearVelocity : Vector3.zero;

            if (_aircraft.EngineFailed)
            {
                Vector3 source = transform.TransformPoint(new Vector3(0.75f, -0.2f, -1.2f));
                _nextPuff -= dt;
                // a conta e por tempo, nao por quadro: a nuvem fica igual com qualquer FPS
                for (int n = 0; _nextPuff <= 0f && n < MaxPuffsPerFrame; n++)
                {
                    // nasce no ponto do caminho por onde o motor acabou de passar, para nao abrir buracos em alta velocidade
                    float late = Mathf.Min(-_nextPuff, dt);
                    _nextPuff += PuffEvery;
                    Spawn(ref _puffs[_puff], source - velocity * (0.45f * late) + Random.insideUnitSphere * 0.55f,
                          velocity * 0.55f + transform.right * 4f + Vector3.up * Random.Range(2f, 3.5f) + Random.insideUnitSphere * 1.4f,
                          Random.Range(0.28f, 0.52f));
                    _puff = (_puff + 1) % PuffCount;
                }
                if (_nextPuff < 0f) _nextPuff = 0f;
                _nextSpark -= dt;
                if (_nextSpark <= 0f)
                {
                    _nextSpark = Random.Range(0.25f, 0.9f);
                    for (int i = 0; i < 7; i++)
                    {
                        Spawn(ref _sparks[_spark], source, velocity * 0.92f + Random.insideUnitSphere * 5f, Random.Range(0.05f, 0.11f));
                        _spark = (_spark + 1) % SparkCount;
                    }
                }
            }

            Vector3 eye = UnityEngine.Camera.main != null ? UnityEngine.Camera.main.transform.position : Vector3.positiveInfinity;
            for (int i = 0; i < PuffCount; i++)
            {
                ref Bit p = ref _puffs[i];
                if (!Step(ref p, PuffLife, dt)) continue;
                p.velocity *= Mathf.Exp(-1.8f * dt); // o ar freia a fumaca
                p.velocity += Vector3.up * (1.5f * dt);
                float k = p.age / PuffLife;
                p.t.localScale = Vector3.one * (p.size * Mathf.Lerp(0.5f, 1.8f, k) * Mathf.Clamp01((1f - k) * 3f));
                p.r.enabled = (p.t.position - eye).sqrMagnitude > HideNearCamera * HideNearCamera;
            }
            for (int i = 0; i < SparkCount; i++)
            {
                ref Bit s = ref _sparks[i];
                if (!Step(ref s, SparkLife, dt)) continue;
                s.velocity += Physics.gravity * dt;
                s.t.localScale = Vector3.one * (s.size * (1f - s.age / SparkLife));
            }
        }

        static void Spawn(ref Bit bit, Vector3 position, Vector3 velocity, float size)
        {
            bit.alive = true;
            bit.age = 0f;
            bit.velocity = velocity;
            bit.size = size;
            bit.t.position = position;
            bit.t.rotation = Random.rotation;
            bit.t.localScale = Vector3.zero;
            bit.t.gameObject.SetActive(true);
        }

        static bool Step(ref Bit bit, float life, float dt)
        {
            if (!bit.alive) return false;
            bit.age += dt;
            if (bit.age >= life) { bit.alive = false; bit.t.gameObject.SetActive(false); return false; }
            bit.t.position += bit.velocity * dt;
            return true;
        }

        void OnDestroy()
        {
            if (_pool != null) Destroy(_pool.gameObject);
            Destroy(_dark); Destroy(_light); Destroy(_glow);
        }
    }
}
