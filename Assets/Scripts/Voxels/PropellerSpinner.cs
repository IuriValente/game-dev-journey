using UnityEngine;
using Aviao.Flight;
using Aviao.Camera;

namespace Aviao.Voxels
{
    /// <summary>
    /// Faz a helice girar. So le o aviao (nao muda a fisica). A regra de quanto girar fica em
    /// Core/PropellerModel.cs; a camera externa e a de cabine veem este mesmo objeto.
    /// A velocidade visual e limitada (uma helice real em 2700 rpm vira um borrao e parece parada na tela).
    /// </summary>
    public class PropellerSpinner : MonoBehaviour
    {
        public float SpeedUpRate = 1400f;   // graus/s por segundo ao acelerar
        public float SlowDownRate = 350f;   // graus/s por segundo ao perder rotacao (devagar, como a inercia real)

        /// <summary>Angulo das pas paradas; RestStepDeg &gt; 0 faz a helice assentar nele ao parar.</summary>
        public float RestAngleDeg;
        public float RestStepDeg;

        AircraftController _aircraft;
        ChaseCamera _view;
        bool _started;
        float _speed;   // graus por segundo
        float _angle;
        Renderer _blades;
        MeshRenderer _disc;

        // Girando: as pas viram um disco quase transparente. Parada: aparecem as pas. Igual por fora e na cabine.
        void Blur()
        {
            if (_blades == null) _blades = GetComponent<Renderer>();
            if (_view == null) _view = FindAnyObjectByType<ChaseCamera>();
            bool inside = _view != null && _view.Mode == ChaseCamera.CameraMode.Cabine;
            bool blur = PropellerModel.ShowsAsDisc(_speed);
            if (blur && _disc == null) _disc = MakeDisc();
            if (_blades != null) _blades.enabled = !blur;
            if (_disc != null) _disc.enabled = blur;
            // na cabine o disco fica mais discreto para nao atrapalhar
            if (_disc != null) _disc.sharedMaterial.color = new Color(1f, 1f, 1f, inside ? 0.5f : 1f);
        }

        MeshRenderer MakeDisc()
        {
            Mesh blades = GetComponent<MeshFilter>().sharedMesh;
            float radius = Mathf.Max(blades.bounds.extents.x, blades.bounds.extents.y);
            const int n = 40;
            // centro, meio e dois circulos de aro: o aro claro da a ideia de movimento, como na imagem conceito
            float[] rings = { radius * 0.86f, radius * 0.92f, radius };
            Color[] tints = { new Color(0.15f, 0.14f, 0.14f, 0.18f), new Color(0.95f, 0.95f, 0.95f, 0.5f), new Color(0.2f, 0.18f, 0.16f, 0.2f) };
            var v = new Vector3[1 + n * rings.Length];
            var colors = new Color[v.Length];
            var tris = new System.Collections.Generic.List<int>();
            colors[0] = new Color(0.1f, 0.1f, 0.12f, 0.04f);
            for (int r = 0; r < rings.Length; r++)
                for (int i = 0; i < n; i++)
                {
                    float a = 2f * Mathf.PI * i / n;
                    int k = 1 + r * n + i, next = 1 + r * n + (i + 1) % n;
                    v[k] = new Vector3(Mathf.Sin(a), Mathf.Cos(a), 0f) * rings[r];
                    colors[k] = tints[r];
                    if (r == 0) tris.AddRange(new[] { 0, k, next });
                    else tris.AddRange(new[] { k - n, k, next, k - n, next, next - n });
                }
            var go = new GameObject("DiscoHelice");
            go.transform.SetParent(transform, false);
            go.AddComponent<MeshFilter>().sharedMesh = new Mesh { vertices = v, colors = colors, triangles = tris.ToArray() };
            var mr = go.AddComponent<MeshRenderer>();
            mr.sharedMaterial = new Material(Shader.Find("Sprites/Default"));
            mr.shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off;
            return mr;
        }

        void Awake()
        {
            _aircraft = GetComponentInParent<AircraftController>();
        }

        void Update()
        {
            // Se o motor foi arrancado, o aviao deixou de ser "pai" deste objeto.
            bool attached = _aircraft != null && transform.IsChildOf(_aircraft.transform);
            float target = attached
                ? PropellerModel.TargetDegPerSec(true, _aircraft.EngineFailed, _aircraft.Throttle)
                : 0f;

            // No primeiro quadro a fase ja comeca em voo: a helice entra girando (mesmo com o menu aberto).
            if (!_started) { _speed = target; _started = true; }
            float rate = target > _speed ? SpeedUpRate : SlowDownRate;
            _speed = Mathf.MoveTowards(_speed, target, rate * Time.deltaTime);
            _angle = Mathf.Repeat(_angle + _speed * Time.deltaTime, 360f);
            // sinal negativo: visto da cabine, a helice gira no sentido horario
            // quase parada: encaixa devagar na posicao de descanso mais proxima
            if (RestStepDeg > 0f && target <= 0f && _speed < 90f)
            {
                _speed = 0f;
                float rest = Mathf.Round(_angle / RestStepDeg) * RestStepDeg;
                _angle = Mathf.MoveTowards(_angle, rest, 90f * Time.deltaTime);
            }
            transform.localRotation = Quaternion.Euler(0f, 0f, -(_angle + RestAngleDeg));
            Blur();
        }
    }
}
