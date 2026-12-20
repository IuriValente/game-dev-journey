using System.Collections.Generic;
using UnityEngine;

namespace Aviao.Voxels
{
    /// <summary>
    /// Cubinhos de destruicao com pool. No maximo MaxActive ativos; ao passar disso o mais antigo e reaproveitado.
    /// Cada cubo some apos ~Lifetime segundos. Os objetos se chamam "Debris".
    /// </summary>
    public static class DebrisSpawner
    {
        public const int MaxActive = 400;
        public const float Lifetime = 8f;

        class Runner : MonoBehaviour
        {
            void Update() { DebrisSpawner.Tick(); }
        }

        struct Item { public GameObject Go; public Rigidbody Rb; public Renderer Rend; public float Expire; }

        static GameObject _host;
        static Material _mat;
        static MaterialPropertyBlock _mpb;
        static readonly List<Item> _active = new List<Item>();
        static readonly Stack<Item> _free = new Stack<Item>();
        static int _baseId, _colorId;

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        static void ResetStatics()
        {
            _host = null; _mat = null; _active.Clear(); _free.Clear();
        }

        static void Ensure()
        {
            if (_host != null) return;
            _active.Clear(); _free.Clear(); // cena recarregada: cubos antigos ja foram destruidos
            _host = new GameObject("DebrisPool");
            _host.AddComponent<Runner>();
            _mpb = new MaterialPropertyBlock();
            _baseId = Shader.PropertyToID("_BaseColor");
            _colorId = Shader.PropertyToID("_Color");
            if (_mat == null)
            {
                Shader sh = Shader.Find("Universal Render Pipeline/Lit");
                if (sh == null) sh = Shader.Find("Standard");
                _mat = new Material(sh) { name = "DebrisMaterial" };
                if (_mat.HasProperty("_Smoothness")) _mat.SetFloat("_Smoothness", 0.1f);
                if (_mat.HasProperty("_Glossiness")) _mat.SetFloat("_Glossiness", 0.1f);
            }
        }

        static Item Create()
        {
            var go = GameObject.CreatePrimitive(PrimitiveType.Cube);
            go.name = "Debris";
            go.transform.SetParent(_host.transform, false);
            var rend = go.GetComponent<Renderer>();
            rend.sharedMaterial = _mat;
            var rb = go.AddComponent<Rigidbody>();
            rb.linearDamping = 0.05f;
            return new Item { Go = go, Rb = rb, Rend = rend };
        }

        public static void Spawn(Vector3 pos, Vector3 velocity, Color color, int count)
        {
            if (count <= 0) return;
            Ensure();
            count = Mathf.Min(count, MaxActive);
            for (int i = 0; i < count; i++)
            {
                Item it;
                if (_free.Count > 0) it = _free.Pop();
                else if (_active.Count < MaxActive) it = Create();
                else { it = _active[0]; _active.RemoveAt(0); } // limite: reaproveita o mais antigo

                float size = Random.Range(0.12f, 0.2f);
                var tr = it.Go.transform;
                tr.SetPositionAndRotation(pos + Random.insideUnitSphere * 0.4f, Random.rotation);
                tr.localScale = Vector3.one * size;
                it.Go.SetActive(true);
                it.Rb.mass = Mathf.Max(0.02f, size * size * size * 400f);
                it.Rb.linearVelocity = velocity + Random.insideUnitSphere * 4f;
                it.Rb.angularVelocity = Random.insideUnitSphere * 10f;

                float k = Random.Range(0.85f, 1.1f);
                Color c = new Color(Mathf.Clamp01(color.r * k), Mathf.Clamp01(color.g * k), Mathf.Clamp01(color.b * k), 1f);
                _mpb.Clear();
                _mpb.SetColor(_baseId, c);
                _mpb.SetColor(_colorId, c);
                it.Rend.SetPropertyBlock(_mpb);

                it.Expire = Time.time + Lifetime + Random.Range(-0.5f, 0.5f);
                _active.Add(it);
            }
        }

        static void Tick()
        {
            float now = Time.time;
            for (int i = _active.Count - 1; i >= 0; i--)
            {
                Item it = _active[i];
                if (it.Go == null) { _active.RemoveAt(i); continue; }
                if (now >= it.Expire)
                {
                    it.Go.SetActive(false);
                    _active.RemoveAt(i);
                    _free.Push(it);
                }
            }
        }

        public static int ActiveCount => _active.Count;
    }
}
