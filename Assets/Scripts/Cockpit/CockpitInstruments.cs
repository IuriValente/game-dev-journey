using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Rendering;

namespace Aviao.Cockpit
{
    /// <summary>
    /// Instrumentos da cabine. Cria os relogios (planos "unlit", legiveis a 1920x1080) na frente do painel
    /// e os atualiza todo quadro com os dados do aviao:
    /// velocimetro (0-300 km/h; 0-700 nos avioes rapidos), horizonte artificial, altimetro (0-1000 m), variometro (+-10 m/s),
    /// barra de potencia, 4 luzes (trem, falha de motor, estol, dano), manche e manetes que se mexem.
    /// Convencao de angulos dos ponteiros: graus no sentido horario a partir de "cima" (como visto pelo piloto).
    /// </summary>
    [Unity.Scripting.LifecycleManagement.AutoStaticsCleanup]
    public class CockpitInstruments : MonoBehaviour
    {
        public Transform Yoke;
        public Transform Yoke2; // manche do copiloto (opcional)
        /// <summary>Quanto o manche gira na rolagem (graus). Volante largo gira pouco para as pontas nao sairem da tela nem taparem relogios.</summary>
        public float YokeRollDeg = 8f;
        public Transform ThrottleKnob;
        public Transform GearKnob;

        // camadas (z local do relogio; negativo = mais perto do piloto)
        const float ZBezel = -0.002f, ZFace = -0.004f, ZTick = -0.006f, ZDigit = -0.008f, ZNeedle = -0.010f, ZCap = -0.012f, ZHorizon = -0.0075f;
        const float FaceR = 0.05f, BezelR = 0.054f;
        const float SweepStart = -135f, SweepRange = 270f;
        const float DigitW = 0.011f, DigitH = 0.020f, DigitT = 0.0028f, DigitGap = 0.0045f;

        static readonly Color32 CMetal = new Color32(150, 156, 164, 255);
        static readonly Color32 CFace = new Color32(10, 12, 15, 255);
        static readonly Color32 CWhite = new Color32(238, 240, 242, 255);
        static readonly Color32 CNeedle = new Color32(255, 244, 214, 255);
        static readonly Color32 CGreen = new Color32(70, 220, 100, 255);
        static readonly Color32 CRed = new Color32(235, 50, 50, 255);
        static readonly Color32 CAmber = new Color32(255, 176, 40, 255);
        static readonly Color32 CSky = new Color32(62, 134, 222, 255);
        static readonly Color32 CGround = new Color32(140, 92, 44, 255);
        static readonly Color32 CBarBack = new Color32(26, 28, 32, 255);
        static readonly Color32 CPlane = new Color32(255, 200, 40, 255);

        // referencias de jogo
        Aviao.Flight.AircraftController _ac;
        Aviao.Input.FlightInput _in;
        Aviao.Damage.DamageSystem _dmg;
        Transform _plane;

        // geometria/material compartilhados
        readonly Dictionary<uint, Material> _mats = new Dictionary<uint, Material>();
        Mesh _quadMesh, _discMesh, _groundMesh;

        // ponteiros e leituras
        Transform _asiNeedle, _altNeedle, _vsiNeedle;
        SevenSeg _asiDigits, _altDigits;
        float _asiMax = 300f;
        float _asi, _alt, _vsi, _yokePitch, _yokeRoll, _thrKnob, _gearKnob;

        // horizonte artificial
        Transform _aiRoot;
        GameObject _horizonLine;
        readonly GameObject[] _pitchMarks = new GameObject[4];
        static readonly int[] PitchMarkDeg = { -20, -10, 10, 20 };
        MeshRenderer _groundRenderer;
        float _aiR, _aiScale;
        Vector2 _lastUp = Vector2.up;
        Vector2[] _circle;
        readonly List<Vector2> _clipped = new List<Vector2>(64);
        readonly List<Vector3> _verts = new List<Vector3>(64);
        readonly List<int> _tris = new List<int>(192);

        // potencia
        Transform _powerFill;
        MeshRenderer _powerFillRenderer;
        Material _powerGreen, _powerRed;
        const float BarH = 0.10f, BarW = 0.028f;

        // luzes: 0 trem, 1 falha de motor, 2 estol, 3 dano
        readonly MeshRenderer[] _lampR = new MeshRenderer[4];
        readonly Material[] _lampOn = new Material[4];
        readonly Material[] _lampOff = new Material[4];
        readonly bool[] _lampState = new bool[4];

        Vector3 _yokeBase, _yoke2Base, _thrBase, _gearBase;
        bool _built;

        void OnEnable() { Resolve(); }

        void Resolve()
        {
            if (_ac == null) _ac = GetComponentInParent<Aviao.Flight.AircraftController>();
            if (_in == null) _in = GetComponentInParent<Aviao.Input.FlightInput>();
            if (_dmg == null) _dmg = GetComponentInParent<Aviao.Damage.DamageSystem>();
            if (_plane == null) _plane = _ac != null ? _ac.transform : (transform.parent != null ? transform.parent : transform);
        }

        void OnDestroy()
        {
            foreach (var kv in _mats) if (kv.Value != null) Destroy(kv.Value);
            if (_quadMesh != null) Destroy(_quadMesh);
            if (_discMesh != null) Destroy(_discMesh);
            if (_groundMesh != null) Destroy(_groundMesh);
        }

        // ================================================================ construcao

        /// <summary>Cria todos os relogios e luzes. Chamado uma vez pelo CockpitBuilder.</summary>
        public void Initialize()
        {
            if (_built) return;
            _built = true;
            Resolve();

            _quadMesh = MakeQuadMesh();
            _discMesh = MakeDiscMesh(40);

            if (Yoke != null) _yokeBase = Yoke.localPosition;
            if (Yoke2 != null) _yoke2Base = Yoke2.localPosition;
            if (ThrottleKnob != null) _thrBase = ThrottleKnob.localPosition;
            if (GearKnob != null) _gearBase = GearKnob.localPosition;

            BuildAsi(CockpitBuilder.AsiX, CockpitBuilder.GaugeY);
            BuildAttitude(CockpitBuilder.AiX, CockpitBuilder.GaugeY);
            BuildAltimeter(CockpitBuilder.AltX, CockpitBuilder.GaugeY);
            BuildVsi(CockpitBuilder.VsiX, CockpitBuilder.GaugeY);
            BuildPowerBar(CockpitBuilder.PowerBarX, CockpitBuilder.GaugeY);
            BuildLamps();
        }

        // ---- relogio base ----
        Transform MakeGauge(string gaugeName, float x, float y)
        {
            var g = new GameObject(gaugeName).transform;
            g.SetParent(transform, false);
            g.localPosition = new Vector3(x, y, CockpitBuilder.PanelFaceZ);
            Disc(g, "Bezel", CMetal, 0f, 0f, ZBezel, BezelR);
            Disc(g, "Face", CFace, 0f, 0f, ZFace, FaceR);
            return g;
        }

        static Vector3 Polar(float cwDeg, float radius, float z)
        {
            float a = cwDeg * Mathf.Deg2Rad;
            return new Vector3(Mathf.Sin(a) * radius, Mathf.Cos(a) * radius, z);
        }

        void Tick(Transform g, float cwDeg, float rOuter, float len, float width, Color32 col)
        {
            Quad(g, "Tick", col, Polar(cwDeg, rOuter - len * 0.5f, ZTick), width, len, cwDeg);
        }

        // Ponteiro: pivo no centro do relogio (gira em Z) com um quadrado esticado como haste.
        Transform Needle(Transform g, float length, float tail, float width, Color32 col)
        {
            var piv = new GameObject("Needle").transform;
            piv.SetParent(g, false);
            piv.localPosition = new Vector3(0f, 0f, ZNeedle);
            Quad(piv, "Blade", col, new Vector3(0f, (length - tail) * 0.5f, 0f), width, length + tail, 0f);
            Disc(g, "Cap", CMetal, 0f, 0f, ZCap, 0.0055f);
            return piv;
        }

        static void SetNeedle(Transform n, float cwDeg)
        {
            if (n != null) n.localRotation = Quaternion.Euler(0f, 0f, -cwDeg);
        }

        // ---- velocimetro 0-300 km/h ----
        void BuildAsi(float x, float y)
        {
            Transform g = MakeGauge("Velocimetro", x, y);
            // aviao rapido (VNE acima de 300 km/h) ganha um relogio ate 700 km/h
            float vne = _ac != null ? _ac.Specs.vneKmh : 0f;
            bool fast = vne > 300f;
            _asiMax = fast ? 700f : 300f;
            int step = fast ? 20 : 10, majorEvery = fast ? 100 : 50;
            float greenFrom = fast ? _ac.Specs.vs1Kmh : 80f, greenTo = fast ? vne * 0.85f : 200f, redFrom = fast ? vne - 20f : 260f;
            for (int v = 0; v <= (int)_asiMax; v += step)
            {
                bool major = v % majorEvery == 0;
                float a = SweepStart + v / _asiMax * SweepRange;
                Color32 col = v >= redFrom ? CRed : (v >= greenFrom && v <= greenTo ? CGreen : CWhite);
                Tick(g, a, FaceR - 0.003f, major ? 0.011f : 0.006f, major ? 0.0035f : 0.0022f, col);
            }
            _asiNeedle = Needle(g, 0.040f, 0.008f, 0.0035f, CNeedle);
            _asiDigits = MakeDigits(g, 3, 0f, -0.018f);
            SetNeedle(_asiNeedle, SweepStart);
        }

        // ---- altimetro 0-1000 m ----
        void BuildAltimeter(float x, float y)
        {
            Transform g = MakeGauge("Altimetro", x, y);
            for (int v = 0; v <= 1000; v += 50)
            {
                bool major = v % 100 == 0;
                float a = SweepStart + v / 1000f * SweepRange;
                Tick(g, a, FaceR - 0.003f, major ? 0.011f : 0.005f, major ? 0.0035f : 0.002f, CWhite);
            }
            _altNeedle = Needle(g, 0.040f, 0.008f, 0.0035f, CNeedle);
            _altDigits = MakeDigits(g, 4, 0f, -0.018f);
            SetNeedle(_altNeedle, SweepStart);
        }

        // ---- variometro +-10 m/s (zero as 9 horas) ----
        static float VsiAngle(float v) { return -90f + Mathf.Clamp(v, -10f, 10f) * 14f; }

        void BuildVsi(float x, float y)
        {
            Transform g = MakeGauge("Variometro", x, y);
            for (int v = -10; v <= 10; v++)
            {
                bool major = v % 5 == 0;
                Color32 col = v < 0 ? new Color32(255, 150, 120, 255) : (v > 0 ? new Color32(150, 230, 170, 255) : CWhite);
                Tick(g, VsiAngle(v), FaceR - 0.003f, major ? 0.011f : 0.005f, major ? 0.0035f : 0.002f, col);
            }
            // marca de "zero" bem visivel e setas simples (sobe = verde em cima, desce = vermelho embaixo)
            Quad(g, "Up", CGreen, new Vector3(0.014f, 0.022f, ZTick), 0.012f, 0.0035f, 0f);
            Quad(g, "Down", CRed, new Vector3(0.014f, -0.022f, ZTick), 0.012f, 0.0035f, 0f);
            _vsiNeedle = Needle(g, 0.040f, 0.008f, 0.0035f, CNeedle);
            SetNeedle(_vsiNeedle, VsiAngle(0f));
        }

        // ---- horizonte artificial ----
        void BuildAttitude(float x, float y)
        {
            Transform g = MakeGauge("Horizonte", x, y);
            _aiRoot = g;
            _aiR = FaceR - 0.003f;
            _aiScale = _aiR / 32f; // 32 graus de arfagem chegam na borda

            Disc(g, "Sky", CSky, 0f, 0f, ZFace - 0.0005f, _aiR);

            // terra = poligono (circulo cortado por uma reta), recalculado todo quadro
            _circle = new Vector2[40];
            for (int i = 0; i < _circle.Length; i++)
            {
                float a = 2f * Mathf.PI * i / _circle.Length;
                _circle[i] = new Vector2(Mathf.Sin(a), Mathf.Cos(a)) * _aiR; // sentido horario
            }
            _groundMesh = new Mesh { name = "CockpitGround" };
            _groundMesh.MarkDynamic();
            var gg = new GameObject("Ground");
            gg.transform.SetParent(g, false);
            gg.transform.localPosition = new Vector3(0f, 0f, ZFace - 0.001f);
            gg.AddComponent<MeshFilter>().sharedMesh = _groundMesh;
            _groundRenderer = gg.AddComponent<MeshRenderer>();
            _groundRenderer.sharedMaterial = Mat(CGround);
            SetupRenderer(_groundRenderer);

            _horizonLine = Quad(g, "Horizon", CWhite, new Vector3(0f, 0f, ZHorizon), 0.05f, 0.0025f, 0f);
            for (int i = 0; i < _pitchMarks.Length; i++)
                _pitchMarks[i] = Quad(g, "Pitch" + PitchMarkDeg[i], CWhite, new Vector3(0f, 0f, ZHorizon), 0.02f, 0.002f, 0f);

            // simbolo fixo do aviao (amarelo)
            Quad(g, "AcL", CPlane, new Vector3(-0.0215f, 0f, ZNeedle), 0.021f, 0.0045f, 0f);
            Quad(g, "AcR", CPlane, new Vector3(0.0215f, 0f, ZNeedle), 0.021f, 0.0045f, 0f);
            Quad(g, "AcLd", CPlane, new Vector3(-0.0305f, -0.004f, ZNeedle), 0.0045f, 0.012f, 0f);
            Quad(g, "AcRd", CPlane, new Vector3(0.0305f, -0.004f, ZNeedle), 0.0045f, 0.012f, 0f);
            Disc(g, "AcDot", CPlane, 0f, 0f, ZCap, 0.0045f);
        }

        // ---- barra de potencia ----
        void BuildPowerBar(float x, float y)
        {
            var g = new GameObject("Potencia").transform;
            g.SetParent(transform, false);
            g.localPosition = new Vector3(x, y, CockpitBuilder.PanelFaceZ);
            Quad(g, "Border", CMetal, new Vector3(0f, 0f, ZBezel), BarW + 0.008f, BarH + 0.008f, 0f);
            Quad(g, "Back", CBarBack, new Vector3(0f, 0f, ZFace), BarW, BarH, 0f);
            // marcas de 0, 25, 50, 75 e 100 %
            for (int i = 0; i <= 4; i++)
            {
                float ty = -BarH * 0.5f + BarH * i / 4f;
                Quad(g, "T" + i, CWhite, new Vector3(-BarW * 0.5f - 0.0035f, ty, ZTick), 0.007f, 0.002f, 0f);
            }
            _powerGreen = Mat(CGreen);
            _powerRed = Mat(CRed);
            GameObject fill = Quad(g, "Fill", CGreen, new Vector3(0f, -BarH * 0.5f, ZTick), BarW - 0.006f, 0.001f, 0f);
            _powerFill = fill.transform;
            _powerFillRenderer = fill.GetComponent<MeshRenderer>();
        }

        // ---- luzes de alerta, na frente da borda do painel ----
        void BuildLamps()
        {
            float[] xs = { CockpitBuilder.AsiX, CockpitBuilder.AiX, CockpitBuilder.AltX, CockpitBuilder.VsiX };
            Color32[] on = { new Color32(70, 255, 100, 255), new Color32(255, 40, 40, 255), new Color32(255, 190, 30, 255), new Color32(255, 110, 20, 255) };
            Color32[] off = { new Color32(18, 46, 24, 255), new Color32(56, 14, 14, 255), new Color32(62, 46, 10, 255), new Color32(60, 28, 10, 255) };
            string[] names = { "LuzTrem", "LuzFalhaMotor", "LuzEstol", "LuzDano" };
            for (int i = 0; i < 4; i++)
            {
                _lampOn[i] = Mat(on[i]);
                _lampOff[i] = Mat(off[i]);
                var go = Quad(transform, names[i], off[i], new Vector3(xs[i], CockpitBuilder.LampY, CockpitBuilder.LipFaceZ - 0.004f), 0.05f, 0.024f, 0f);
                _lampR[i] = go.GetComponent<MeshRenderer>();
            }
        }

        // ================================================================ digitos de 7 segmentos

        class SevenSeg
        {
            public MeshRenderer[][] Seg; // [digito][7]
            public int Last = int.MinValue;
            static readonly int[] Mask = { 0x3F, 0x06, 0x5B, 0x4F, 0x66, 0x6D, 0x7D, 0x07, 0x7F, 0x6F };

            public void Set(int value)
            {
                if (value == Last) return;
                Last = value;
                int n = Seg.Length;
                int max = 1;
                for (int i = 0; i < n; i++) max *= 10;
                value = Mathf.Clamp(value, 0, max - 1);
                string s = value.ToString().PadLeft(n);
                for (int d = 0; d < n; d++)
                {
                    char ch = s[d];
                    int m = ch == ' ' ? 0 : Mask[ch - '0'];
                    for (int k = 0; k < 7; k++) Seg[d][k].enabled = (m & (1 << k)) != 0;
                }
            }
        }

        SevenSeg MakeDigits(Transform g, int count, float cx, float cy)
        {
            var sd = new SevenSeg { Seg = new MeshRenderer[count][] };
            float step = DigitW + DigitGap;
            float x0 = cx - (count - 1) * step * 0.5f;
            float w = DigitW, h = DigitH, t = DigitT;
            for (int d = 0; d < count; d++)
            {
                float dx = x0 + d * step;
                sd.Seg[d] = new MeshRenderer[7];
                // A B C D E F G
                Vector2[] pos =
                {
                    new Vector2(0f, h * 0.5f - t * 0.5f), new Vector2(w * 0.5f - t * 0.5f, h * 0.25f), new Vector2(w * 0.5f - t * 0.5f, -h * 0.25f),
                    new Vector2(0f, -h * 0.5f + t * 0.5f), new Vector2(-w * 0.5f + t * 0.5f, -h * 0.25f), new Vector2(-w * 0.5f + t * 0.5f, h * 0.25f),
                    new Vector2(0f, 0f)
                };
                for (int k = 0; k < 7; k++)
                {
                    bool horiz = k == 0 || k == 3 || k == 6;
                    float sw = horiz ? w - t : t;
                    float sh = horiz ? t : h * 0.5f - t;
                    GameObject s = Quad(g, "Seg", CAmber, new Vector3(dx + pos[k].x, cy + pos[k].y, ZDigit), sw, sh, 0f);
                    var mr = s.GetComponent<MeshRenderer>();
                    mr.enabled = false;
                    sd.Seg[d][k] = mr;
                }
            }
            return sd;
        }

        // ================================================================ atualizacao

        void Update()
        {
            if (!_built) return;
            if (_ac == null) { Resolve(); if (_ac == null) return; }
            float dt = Time.deltaTime;
            float k = 1f - Mathf.Exp(-14f * dt);

            // velocimetro
            float spd = _ac.DisplaySpeedKmh;
            _asi = Mathf.Lerp(_asi, Mathf.Clamp(spd, 0f, _asiMax), k);
            SetNeedle(_asiNeedle, SweepStart + _asi / _asiMax * SweepRange);
            if (_asiDigits != null) _asiDigits.Set(Mathf.RoundToInt(spd));

            // altimetro
            float alt = _ac.AltitudeM;
            _alt = Mathf.Lerp(_alt, Mathf.Clamp(alt, 0f, 1000f), k);
            SetNeedle(_altNeedle, SweepStart + _alt / 1000f * SweepRange);
            if (_altDigits != null) _altDigits.Set(Mathf.RoundToInt(alt));

            // variometro
            _vsi = Mathf.Lerp(_vsi, _ac.VerticalSpeedMs, 1f - Mathf.Exp(-8f * dt));
            SetNeedle(_vsiNeedle, VsiAngle(_vsi));

            UpdateAttitude();
            UpdatePower();
            UpdateLamps();
            UpdateControls(dt, k);
        }

        void UpdateAttitude()
        {
            if (_aiRoot == null || _plane == null) return;

            // Para onde aponta o "ceu de verdade" no plano da tela (x = direita do aviao, y = cima do aviao).
            Vector2 u = new Vector2(Vector3.Dot(Vector3.up, _plane.right), Vector3.Dot(Vector3.up, _plane.up));
            if (u.sqrMagnitude > 0.0004f) _lastUp = u.normalized;
            Vector2 un = _lastUp;
            float pitch = Mathf.Asin(Mathf.Clamp(_plane.forward.y, -1f, 1f)) * Mathf.Rad2Deg; // nariz acima do horizonte = positivo
            float c = Mathf.Clamp(-pitch * _aiScale, -_aiR * 1.5f, _aiR * 1.5f);              // posicao do horizonte ao longo de "un"

            // terra = parte do circulo com dot(p, un) <= c
            _clipped.Clear();
            int n = _circle.Length;
            for (int i = 0; i < n; i++)
            {
                Vector2 cur = _circle[i], nxt = _circle[(i + 1) % n];
                float dc = Vector2.Dot(cur, un) - c, dn = Vector2.Dot(nxt, un) - c;
                if (dc <= 0f) _clipped.Add(cur);
                if ((dc < 0f && dn > 0f) || (dc > 0f && dn < 0f))
                    _clipped.Add(cur + (nxt - cur) * (dc / (dc - dn)));
            }
            if (_clipped.Count >= 3)
            {
                _verts.Clear(); _tris.Clear();
                for (int i = 0; i < _clipped.Count; i++) _verts.Add(new Vector3(_clipped[i].x, _clipped[i].y, 0f));
                for (int i = 1; i < _clipped.Count - 1; i++) { _tris.Add(0); _tris.Add(i); _tris.Add(i + 1); }
                _groundMesh.Clear();
                _groundMesh.SetVertices(_verts);
                _groundMesh.SetTriangles(_tris, 0);
                _groundMesh.RecalculateBounds();
                _groundRenderer.enabled = true;
            }
            else _groundRenderer.enabled = false;

            float rot = Mathf.Atan2(-un.x, un.y) * Mathf.Rad2Deg; // gira o eixo Y local para apontar em "un"
            bool showLine = Mathf.Abs(c) < _aiR * 0.97f;
            _horizonLine.SetActive(showLine);
            if (showLine)
            {
                float len = 2f * Mathf.Sqrt(Mathf.Max(0.0001f, _aiR * _aiR - c * c));
                var tr = _horizonLine.transform;
                tr.localPosition = new Vector3(un.x * c, un.y * c, ZHorizon);
                tr.localRotation = Quaternion.Euler(0f, 0f, rot);
                tr.localScale = new Vector3(len, 0.0025f, 1f);
            }
            for (int i = 0; i < _pitchMarks.Length; i++)
            {
                float s = c + PitchMarkDeg[i] * _aiScale;
                bool show = Mathf.Abs(s) < _aiR * 0.78f;
                _pitchMarks[i].SetActive(show);
                if (!show) continue;
                float len = Mathf.Abs(PitchMarkDeg[i]) == 20 ? _aiR * 0.6f : _aiR * 0.4f;
                var tr = _pitchMarks[i].transform;
                tr.localPosition = new Vector3(un.x * s, un.y * s, ZHorizon);
                tr.localRotation = Quaternion.Euler(0f, 0f, rot);
                tr.localScale = new Vector3(len, 0.002f, 1f);
            }
        }

        void UpdatePower()
        {
            if (_powerFill == null) return;
            float t = Mathf.Clamp01(_ac.Throttle);
            float h = Mathf.Max(0.001f, BarH * t);
            _powerFill.localPosition = new Vector3(0f, -BarH * 0.5f + h * 0.5f, ZTick);
            _powerFill.localScale = new Vector3(BarW - 0.006f, h, 1f);
            _powerFillRenderer.sharedMaterial = _ac.EngineFailed ? _powerRed : _powerGreen;
        }

        void UpdateLamps()
        {
            bool destroyed = _dmg != null && _dmg.IsDestroyed;
            float pct = _dmg != null ? _dmg.DamagePercent : 0f;
            bool blink = (Time.time * 3f) % 1f < 0.55f;
            SetLamp(0, !destroyed && _ac.GearDown);
            SetLamp(1, !destroyed && _ac.EngineFailed && blink);
            SetLamp(2, !destroyed && _ac.StallWarning); // luz de aviso de estol: acende antes do estol
            SetLamp(3, !destroyed && pct >= 25f && (pct < 60f || blink));
        }

        void SetLamp(int i, bool on)
        {
            if (_lampR[i] == null || _lampState[i] == on) return;
            _lampState[i] = on;
            _lampR[i].sharedMaterial = on ? _lampOn[i] : _lampOff[i];
        }

        void UpdateControls(float dt, float k)
        {
            float pitchIn = _in != null ? Mathf.Clamp(_in.Pitch, -1f, 1f) : 0f;
            float rollIn = _in != null ? Mathf.Clamp(_in.Roll, -1f, 1f) : 0f;
            _yokePitch = Mathf.Lerp(_yokePitch, pitchIn, 1f - Mathf.Exp(-10f * dt));
            _yokeRoll = Mathf.Lerp(_yokeRoll, rollIn, 1f - Mathf.Exp(-10f * dt));
            if (Yoke != null)
            {
                // puxar (pitch +1) = manche vem em direcao ao piloto (-Z); roll +1 (asa direita desce) = gira no sentido horario
                Yoke.localPosition = _yokeBase + new Vector3(0f, 0f, -0.03f * _yokePitch);
                Yoke.localRotation = Quaternion.Euler(0f, 0f, -YokeRollDeg * _yokeRoll);
            }
            if (Yoke2 != null && Yoke != null)
            {
                Yoke2.localPosition = _yoke2Base + (Yoke.localPosition - _yokeBase);
                Yoke2.localRotation = Yoke.localRotation;
            }
            _thrKnob = Mathf.Lerp(_thrKnob, Mathf.Clamp01(_ac.Throttle), k);
            if (ThrottleKnob != null)
                ThrottleKnob.localPosition = _thrBase + new Vector3(0f, CockpitBuilder.KnobTravel * _thrKnob, 0f);
            _gearKnob = Mathf.Lerp(_gearKnob, _ac.GearDown ? 0f : 1f, 1f - Mathf.Exp(-8f * dt)); // trem baixado = alavanca embaixo
            if (GearKnob != null)
                GearKnob.localPosition = _gearBase + new Vector3(0f, CockpitBuilder.KnobTravel * _gearKnob, 0f);
        }

        // ================================================================ malhas e materiais

        Material Mat(Color32 c)
        {
            uint key = ((uint)c.r << 24) | ((uint)c.g << 16) | ((uint)c.b << 8) | c.a;
            if (_mats.TryGetValue(key, out Material m) && m != null) return m;
            Shader sh = Shader.Find("Universal Render Pipeline/Unlit");
            if (sh == null) sh = Shader.Find("Unlit/Color");
            if (sh == null) sh = Shader.Find("Sprites/Default");
            m = new Material(sh) { name = "CockpitUnlit" };
            Color col = c;
            if (m.HasProperty("_BaseColor")) m.SetColor("_BaseColor", col);
            if (m.HasProperty("_Color")) m.SetColor("_Color", col);
            _mats[key] = m;
            return m;
        }

        static void SetupRenderer(MeshRenderer mr)
        {
            mr.shadowCastingMode = ShadowCastingMode.Off;
            mr.receiveShadows = false;
        }

        // Retangulo (plano virado para o piloto), centrado em "localPos"; rotCwDeg gira no sentido horario.
        GameObject Quad(Transform parent, string objName, Color32 col, Vector3 localPos, float w, float h, float rotCwDeg)
        {
            var go = new GameObject(objName);
            go.transform.SetParent(parent, false);
            go.transform.localPosition = localPos;
            go.transform.localRotation = Quaternion.Euler(0f, 0f, -rotCwDeg);
            go.transform.localScale = new Vector3(w, h, 1f);
            go.AddComponent<MeshFilter>().sharedMesh = _quadMesh;
            var mr = go.AddComponent<MeshRenderer>();
            mr.sharedMaterial = Mat(col);
            SetupRenderer(mr);
            return go;
        }

        GameObject Disc(Transform parent, string objName, Color32 col, float x, float y, float z, float radius)
        {
            var go = new GameObject(objName);
            go.transform.SetParent(parent, false);
            go.transform.localPosition = new Vector3(x, y, z);
            go.transform.localScale = new Vector3(radius, radius, 1f);
            go.AddComponent<MeshFilter>().sharedMesh = _discMesh;
            var mr = go.AddComponent<MeshRenderer>();
            mr.sharedMaterial = Mat(col);
            SetupRenderer(mr);
            return go;
        }

        // Quadrado unitario centrado na origem, normal -Z (o piloto olha para +Z). Sentido horario visto de -Z.
        static Mesh MakeQuadMesh()
        {
            var m = new Mesh { name = "CockpitQuad" };
            m.vertices = new[] { new Vector3(-0.5f, -0.5f, 0f), new Vector3(-0.5f, 0.5f, 0f), new Vector3(0.5f, 0.5f, 0f), new Vector3(0.5f, -0.5f, 0f) };
            m.normals = new[] { Vector3.back, Vector3.back, Vector3.back, Vector3.back };
            m.uv = new[] { new Vector2(0f, 0f), new Vector2(0f, 1f), new Vector2(1f, 1f), new Vector2(1f, 0f) };
            m.triangles = new[] { 0, 1, 2, 0, 2, 3 };
            m.RecalculateBounds();
            return m;
        }

        // Disco de raio 1, normal -Z.
        static Mesh MakeDiscMesh(int segments)
        {
            var m = new Mesh { name = "CockpitDisc" };
            var v = new Vector3[segments + 1];
            var nrm = new Vector3[segments + 1];
            var uv = new Vector2[segments + 1];
            v[0] = Vector3.zero; uv[0] = new Vector2(0.5f, 0.5f);
            for (int i = 0; i < segments; i++)
            {
                float a = 2f * Mathf.PI * i / segments;
                v[i + 1] = new Vector3(Mathf.Sin(a), Mathf.Cos(a), 0f); // sentido horario
                uv[i + 1] = new Vector2(v[i + 1].x * 0.5f + 0.5f, v[i + 1].y * 0.5f + 0.5f);
            }
            for (int i = 0; i < nrm.Length; i++) nrm[i] = Vector3.back;
            var tri = new int[segments * 3];
            for (int i = 0; i < segments; i++) { tri[i * 3] = 0; tri[i * 3 + 1] = i + 1; tri[i * 3 + 2] = (i + 1) % segments + 1; }
            m.vertices = v; m.normals = nrm; m.uv = uv; m.triangles = tri;
            m.RecalculateBounds();
            return m;
        }
    }
}
