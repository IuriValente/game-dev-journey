using UnityEngine;
using Aviao.Flight;

namespace Aviao.Voxels
{
    /// <summary>
    /// Faz a helice girar. So le o aviao (nao muda a fisica):
    ///  - motor funcionando: gira mais rapido quanto maior a potencia (Throttle);
    ///  - motor falhou: a rotacao cai devagar e a helice vira "molinete" (gira so com o vento, mais rapido
    ///    quanto maior a velocidade) ou para se o aviao estiver lento;
    ///  - motor solto do aviao (peca destruida): para.
    /// A velocidade visual e limitada (uma helice real em 2700 rpm vira um borrao e parece parada na tela).
    /// </summary>
    public class PropellerSpinner : MonoBehaviour
    {
        [Tooltip("Graus por segundo em marcha lenta (potencia 0)")]
        public float IdleDegPerSec = 360f;
        [Tooltip("Graus por segundo com potencia maxima")]
        public float MaxDegPerSec = 1500f;
        [Tooltip("Graus por segundo do molinete na velocidade de planeio rapido")]
        public float WindmillDegPerSec = 420f;
        [Tooltip("Abaixo desta velocidade (m/s) o vento nao consegue girar a helice")]
        public float WindmillMinSpeed = 14f;
        [Tooltip("Velocidade (m/s) em que o molinete chega ao maximo")]
        public float WindmillFullSpeed = 45f;
        public float SpeedUpRate = 1400f;   // graus/s por segundo ao acelerar
        public float SlowDownRate = 350f;   // graus/s por segundo ao perder rotacao (devagar, como a inercia real)

        AircraftController _aircraft;
        Rigidbody _rb;
        float _speed;   // graus por segundo
        float _angle;
        Renderer _blades;
        MeshRenderer _disc;

        // Motor girando: as pas viram um disco quase transparente (como na vida real), por dentro e por fora.
        // Motor parado ou em molinete: aparecem as pas girando devagar, para a falha ficar visivel.
        void Blur()
        {
            if (_blades == null) _blades = GetComponent<Renderer>();
            bool failed = _aircraft == null || _aircraft.EngineFailed;
            bool blur = _speed > (failed ? 600f : 120f);
            if (blur && _disc == null) _disc = MakeDisc();
            if (_blades != null) _blades.enabled = !blur;
            if (_disc != null) _disc.enabled = blur;
        }

        MeshRenderer MakeDisc()
        {
            Mesh blades = GetComponent<MeshFilter>().sharedMesh;
            float radius = Mathf.Max(blades.bounds.extents.x, blades.bounds.extents.y);
            const int n = 40;
            var v = new Vector3[n + 1];
            var colors = new Color[n + 1];
            var tris = new int[n * 3];
            colors[0] = new Color(0.1f, 0.1f, 0.12f, 0.02f);
            for (int i = 0; i < n; i++)
            {
                float a = 2f * Mathf.PI * i / n;
                v[i + 1] = new Vector3(Mathf.Sin(a), Mathf.Cos(a), 0f) * radius;
                colors[i + 1] = new Color(0.15f, 0.12f, 0.1f, 0.13f);
                tris[i * 3 + 1] = i + 1;
                tris[i * 3 + 2] = (i + 1) % n + 1;
            }
            var go = new GameObject("DiscoHelice");
            go.transform.SetParent(transform, false);
            go.AddComponent<MeshFilter>().sharedMesh = new Mesh { vertices = v, colors = colors, triangles = tris };
            var mr = go.AddComponent<MeshRenderer>();
            mr.sharedMaterial = new Material(Shader.Find("Sprites/Default"));
            mr.shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off;
            return mr;
        }

        void Awake()
        {
            _aircraft = GetComponentInParent<AircraftController>();
            if (_aircraft != null) _rb = _aircraft.GetComponent<Rigidbody>();
        }

        void Update()
        {
            // Se o motor foi arrancado, o aviao deixou de ser "pai" deste objeto.
            bool attached = _aircraft != null && transform.IsChildOf(_aircraft.transform);
            float target = 0f;
            if (attached)
            {
                if (!_aircraft.EngineFailed)
                    target = Mathf.Lerp(IdleDegPerSec, MaxDegPerSec, Mathf.Clamp01(_aircraft.Throttle));
                else if (_rb != null)
                {
                    float v = _rb.linearVelocity.magnitude;
                    target = WindmillDegPerSec * Mathf.Clamp01((v - WindmillMinSpeed) / Mathf.Max(1f, WindmillFullSpeed - WindmillMinSpeed));
                }
            }

            float rate = target > _speed ? SpeedUpRate : SlowDownRate;
            _speed = Mathf.MoveTowards(_speed, target, rate * Time.deltaTime);
            _angle = Mathf.Repeat(_angle + _speed * Time.deltaTime, 360f);
            // sinal negativo: visto da cabine, a helice gira no sentido horario
            transform.localRotation = Quaternion.Euler(0f, 0f, -_angle);
            Blur();
        }
    }
}
