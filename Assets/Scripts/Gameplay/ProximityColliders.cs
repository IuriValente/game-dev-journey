using UnityEngine;

namespace Aviao.Gameplay
{
    /// <summary>
    /// Predios e arvores so tem colisao perto do aviao (200 m). Longe, ficam apenas visuais.
    /// O desenho nao muda: so os colisores sao ligados e desligados.
    /// </summary>
    public class ProximityColliders : MonoBehaviour
    {
        public const float Radius = 200f;
        const float Interval = 0.2f;
        static readonly string[] Roots = { "Predios", "Arvores (colisao)" };

        Collider[] _colliders;
        Bounds[] _bounds; // guardadas antes: colisor desligado nao informa o tamanho
        float _wait;

        void Start()
        {
            var list = new System.Collections.Generic.List<Collider>();
            foreach (var t in FindObjectsByType<Transform>())
                if (System.Array.IndexOf(Roots, t.name) >= 0)
                    list.AddRange(t.GetComponentsInChildren<Collider>());
            _colliders = list.ToArray();
            Physics.SyncTransforms();
            _bounds = new Bounds[_colliders.Length];
            for (int i = 0; i < _colliders.Length; i++) _bounds[i] = _colliders[i].bounds;
            // so desliga no primeiro FixedUpdate: os outros Start (ex.: vento) leem os predios ainda ligados
        }

        void FixedUpdate()
        {
            _wait -= Time.fixedDeltaTime;
            if (_wait <= 0f) Refresh();
        }

        void Refresh()
        {
            _wait = Interval;
            if (_colliders == null) return;
            Vector3 p = transform.position;
            for (int i = 0; i < _colliders.Length; i++)
            {
                if (_colliders[i] == null) continue;
                bool near = _bounds[i].SqrDistance(p) <= Radius * Radius;
                if (_colliders[i].enabled != near) _colliders[i].enabled = near;
            }
        }
    }
}
