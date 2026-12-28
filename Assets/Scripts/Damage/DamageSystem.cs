using System;
using System.Collections.Generic;
using UnityEngine;
using Aviao.Flight;
using Aviao.Voxels;

namespace Aviao.Damage
{
    /// <summary>Marca partes soltas para nao colidirem de novo com o aviao.</summary>
    public class DetachedPartMarker : MonoBehaviour { }

    /// <summary>Dano por parte: acima de um limite de impacto a parte se solta; fuselagem forte = destruicao.</summary>
    [RequireComponent(typeof(Rigidbody))]
    [Unity.Scripting.LifecycleManagement.AutoStaticsCleanup]
    public class DamageSystem : MonoBehaviour
    {
        static readonly string[] AllParts =
            { "Fuselage", "WingLeft", "WingRight", "Tail", "Engine", "GearFront", "GearLeft", "GearRight" };

        [Header("Limites de impacto (m/s na normal do contato)")]
        [SerializeField] float ignoreBelow = 2f;
        [SerializeField] float gearLimit = 6.5f;
        [SerializeField] float wingLimit = 10f;
        [SerializeField] float tailLimit = 10f;
        [SerializeField] float engineLimit = 9f;
        [SerializeField] float fuselageLimit = 14f;
        [SerializeField] float damagePerMs = 3f;

        Rigidbody _rb;
        AircraftController _aircraft;
        float _damage;
        readonly HashSet<string> _detached = new HashSet<string>();
        Transform _wreck;

        public float DamagePercent { get { return Mathf.Clamp(_damage, 0f, 100f); } }
        public bool IsDestroyed { get; private set; }
        /// <summary>Foco para a camera depois da destruicao (fuselagem solta, ou o proprio aviao).</summary>
        public Transform WreckCenter { get { return _wreck != null ? _wreck : transform; } }

        public event Action<string> PartDetached;
        public event Action Destroyed;

        void Awake()
        {
            _rb = GetComponent<Rigidbody>();
            _aircraft = GetComponent<AircraftController>();
        }

        void OnCollisionEnter(Collision c)
        {
            if (IsDestroyed || c.gameObject.name == "Debris" || c.collider.GetComponentInParent<DetachedPartMarker>() != null) return;

            var perPart = new Dictionary<string, float>();
            float maxImpact = 0f;
            for (int i = 0; i < c.contactCount; i++)
            {
                ContactPoint cp = c.GetContact(i);
                string part = PartNameOf(cp.thisCollider.transform);
                float impact = Mathf.Abs(Vector3.Dot(c.relativeVelocity, cp.normal));
                float prev;
                perPart.TryGetValue(part, out prev);
                if (impact > prev) perPart[part] = impact;
                if (impact > maxImpact) maxImpact = impact;
            }

            if (maxImpact > ignoreBelow) _damage += (maxImpact - ignoreBelow) * damagePerMs;

            foreach (var kv in perPart)
            {
                if (kv.Key == "Fuselage")
                {
                    if (kv.Value >= fuselageLimit) { DestroyAircraft(); return; }
                }
                else if (kv.Value >= LimitFor(kv.Key)) DetachPart(kv.Key);
            }
            if (_damage >= 100f) { _damage = 100f; DestroyAircraft(); }
        }

        float LimitFor(string part)
        {
            switch (part)
            {
                case "WingLeft": case "WingRight": return wingLimit;
                case "Tail": return tailLimit;
                case "Engine": return engineLimit;
                case "GearFront": case "GearLeft": case "GearRight": return gearLimit;
                default: return float.PositiveInfinity;
            }
        }

        float DamageOf(string part)
        {
            switch (part)
            {
                case "WingLeft": case "WingRight": case "Tail": return 15f;
                case "Engine": return 12f;
                default: return 6f;
            }
        }

        /// <summary>Dano estrutural por excesso de G (em pontos percentuais).</summary>
        public void ApplyStress(float percent)
        {
            if (IsDestroyed || percent <= 0f) return;
            _damage += percent;
            if (_damage >= 100f) { _damage = 100f; DestroyAircraft(); }
        }

        public void DetachPart(string partName)
        {
            if (_detached.Contains(partName)) return;
            Transform part = transform.Find(partName);
            if (part == null) return;
            _detached.Add(partName);
            _damage += DamageOf(partName);
            Vector3 vel = _rb.linearVelocity;
            Vector3 ang = _rb.angularVelocity;
            Detach(part, vel, ang, 12);
            if (_aircraft != null) _aircraft.OnPartDetached(partName);
            var h = PartDetached;
            if (h != null) h(partName);
            if (_damage >= 100f) { _damage = 100f; DestroyAircraft(); }
        }

        void Detach(Transform part, Vector3 vel, Vector3 ang, int debris)
        {
            Collider[] mine = GetComponentsInChildren<Collider>();
            float mass = part.name.StartsWith("Wing") ? 90f : part.name == "Engine" ? 150f : part.name == "Fuselage" ? 300f : 40f;
            part.SetParent(null, true);
            part.gameObject.SetActive(true);
            part.gameObject.AddComponent<DetachedPartMarker>();
            var prb = part.gameObject.GetComponent<Rigidbody>();
            if (prb == null) prb = part.gameObject.AddComponent<Rigidbody>();
            prb.mass = mass;
            prb.linearVelocity = vel;
            prb.angularVelocity = ang;
            _rb.mass = Mathf.Max(200f, _rb.mass - mass);
            foreach (var pc in part.GetComponentsInChildren<Collider>())
                foreach (var m in mine)
                    if (m != null && pc != m) Physics.IgnoreCollision(pc, m);
            DebrisSpawner.Spawn(part.position, vel, new Color(0.85f, 0.85f, 0.9f), debris);
            Destroy(part.gameObject, 30f);
            if (part.name == "Fuselage") _wreck = part;
        }

        public void DestroyAircraft()
        {
            if (IsDestroyed) return;
            IsDestroyed = true;
            _damage = 100f;
            Vector3 vel = _rb.linearVelocity;
            Vector3 ang = _rb.angularVelocity;
            Vector3 pos = transform.position;

            if (_aircraft != null) _aircraft.enabled = false;
            foreach (var n in AllParts)
            {
                if (_detached.Contains(n)) continue;
                Transform p = transform.Find(n);
                if (p == null) continue;
                _detached.Add(n);
                Vector3 kick = UnityEngine.Random.insideUnitSphere * 6f;
                Detach(p, vel + kick, ang + UnityEngine.Random.insideUnitSphere * 3f, 8);
            }
            DebrisSpawner.Spawn(pos, vel * 0.5f, new Color(1f, 0.55f, 0.1f), 30);
            DebrisSpawner.Spawn(pos, vel * 0.5f, new Color(0.15f, 0.15f, 0.15f), 20);
            SpawnExplosion(pos);

            _rb.linearVelocity = Vector3.zero;
            _rb.angularVelocity = Vector3.zero;
            _rb.isKinematic = true;

            var h = Destroyed;
            if (h != null) h();
        }

        // Textura redonda e suave, compartilhada pelas partículas (sem ela, cada partícula vira um quadrado opaco).
        static Texture2D softDot;
        static Material fireMat, smokeMat;

        static Texture2D SoftDot()
        {
            if (softDot != null) return softDot;
            const int n = 64;
            softDot = new Texture2D(n, n, TextureFormat.RGBA32, false) { wrapMode = TextureWrapMode.Clamp };
            var px = new Color32[n * n];
            for (int y = 0; y < n; y++)
                for (int x = 0; x < n; x++)
                {
                    float dx = (x + 0.5f) / n * 2f - 1f, dy = (y + 0.5f) / n * 2f - 1f;
                    float a = Mathf.Clamp01(1f - Mathf.Sqrt(dx * dx + dy * dy));
                    px[y * n + x] = new Color32(255, 255, 255, (byte)(a * a * 255f));
                }
            softDot.SetPixels32(px);
            softDot.Apply();
            return softDot;
        }

        // additive = fogo (soma luz); senão fumaça (transparência normal).
        static Material ParticleMaterial(bool additive)
        {
            if (additive && fireMat != null) return fireMat;
            if (!additive && smokeMat != null) return smokeMat;
            Shader sh = Shader.Find("Universal Render Pipeline/Particles/Unlit");
            if (sh == null) sh = Shader.Find("Sprites/Default");
            var m = new Material(sh);
            m.SetTexture("_BaseMap", SoftDot());
            m.mainTexture = SoftDot();
            m.SetFloat("_Surface", 1f); // transparente
            m.SetFloat("_Blend", additive ? 2f : 0f); // 2 = aditivo, 0 = alfa
            m.SetFloat("_ZWrite", 0f);
            m.SetInt("_SrcBlend", (int)UnityEngine.Rendering.BlendMode.SrcAlpha);
            m.SetInt("_DstBlend", (int)(additive ? UnityEngine.Rendering.BlendMode.One : UnityEngine.Rendering.BlendMode.OneMinusSrcAlpha));
            m.EnableKeyword("_SURFACE_TYPE_TRANSPARENT");
            if (additive) m.EnableKeyword("_ALPHAMODULATE_ON");
            m.renderQueue = (int)UnityEngine.Rendering.RenderQueue.Transparent;
            if (additive) fireMat = m; else smokeMat = m;
            return m;
        }

        void SpawnExplosion(Vector3 pos)
        {
            var go = new GameObject("Explosion");
            go.transform.position = pos;
            // Fogo: rápido, brilhante, sobe um pouco.
            AddBurst(go, additive: true, count: 50, life: new Vector2(0.4f, 1.0f), speed: new Vector2(3f, 10f),
                size: new Vector2(1.0f, 2.5f), c0: new Color(1f, 0.75f, 0.3f), c1: new Color(1f, 0.35f, 0.05f), gravity: -0.2f);
            // Fumaça preta: mais lenta, maior, dura mais.
            AddBurst(go, additive: false, count: 35, life: new Vector2(2.5f, 4.5f), speed: new Vector2(1f, 4f),
                size: new Vector2(2f, 5f), c0: new Color(0.12f, 0.11f, 0.1f, 0.8f), c1: new Color(0.3f, 0.28f, 0.26f, 0.6f), gravity: -0.15f);
            Destroy(go, 6f);
        }

        static void AddBurst(GameObject parent, bool additive, int count, Vector2 life, Vector2 speed, Vector2 size,
            Color c0, Color c1, float gravity)
        {
            var go = new GameObject(additive ? "Fogo" : "Fumaca");
            go.transform.SetParent(parent.transform, false);
            var ps = go.AddComponent<ParticleSystem>();
            ps.Stop(true, ParticleSystemStopBehavior.StopEmittingAndClear);
            var main = ps.main;
            main.duration = 1f;
            main.loop = false;
            main.startLifetime = new ParticleSystem.MinMaxCurve(life.x, life.y);
            main.startSpeed = new ParticleSystem.MinMaxCurve(speed.x, speed.y);
            main.startSize = new ParticleSystem.MinMaxCurve(size.x, size.y);
            main.startColor = new ParticleSystem.MinMaxGradient(c0, c1);
            main.gravityModifier = gravity;
            main.simulationSpace = ParticleSystemSimulationSpace.World;
            var emission = ps.emission;
            emission.rateOverTime = 0f;
            emission.SetBursts(new[] { new ParticleSystem.Burst(0f, (short)count) });
            var shape = ps.shape;
            shape.shapeType = ParticleSystemShapeType.Sphere;
            shape.radius = 1.2f;
            var col = ps.colorOverLifetime;
            col.enabled = true;
            var grad = new Gradient();
            grad.SetKeys(
                new[] { new GradientColorKey(Color.white, 0f), new GradientColorKey(Color.white, 1f) },
                new[] { new GradientAlphaKey(1f, 0f), new GradientAlphaKey(0f, 1f) });
            col.color = grad;
            var sol = ps.sizeOverLifetime;
            sol.enabled = true;
            sol.size = new ParticleSystem.MinMaxCurve(1f, AnimationCurve.Linear(0f, 0.6f, 1f, additive ? 1.2f : 2f));
            var r = go.GetComponent<ParticleSystemRenderer>();
            r.material = ParticleMaterial(additive);
            r.maxParticleSize = 0.25f; // limita o tamanho na tela quando a câmera está perto
            ps.Play();
        }

        string PartNameOf(Transform t)
        {
            while (t != null && t.parent != transform && t != transform) t = t.parent;
            return t != null ? t.name : "";
        }
    }
}
