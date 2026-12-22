using System.Collections.Generic;
using System.Text;
using UnityEngine;
using Aviao.Damage;
using Aviao.Flight;
using Aviao.Gameplay;
using Aviao.Input;

namespace Aviao.UI
{
    /// <summary>HUD simples em OnGUI (protótipo). Escala com Screen.height (base 1080).</summary>
    public class Hud : MonoBehaviour
    {
        AircraftController _aircraft;
        MissionManager _mission;
        DamageSystem _damage;
        FlightInput _input;

        readonly Queue<float> _dts = new Queue<float>();
        float _dtSum;
        float _avgFps, _minFps;

        GUIStyle _label, _big, _title, _small, _stars;
        Texture2D _bg;

        void Start() { Find(); }

        void Find()
        {
            if (_aircraft == null) _aircraft = FindAnyObjectByType<AircraftController>();
            if (_mission == null) _mission = FindAnyObjectByType<MissionManager>();
            if (_damage == null) _damage = FindAnyObjectByType<DamageSystem>();
            if (_input == null) _input = FindAnyObjectByType<FlightInput>();
        }

        void Update()
        {
            if (_aircraft == null || _mission == null) Find();

            float dt = Time.unscaledDeltaTime;
            if (dt <= 0f) return;
            _dts.Enqueue(dt); _dtSum += dt;
            while (_dtSum > 1f && _dts.Count > 1) _dtSum -= _dts.Dequeue();
            float max = 0f;
            foreach (var d in _dts) if (d > max) max = d;
            _avgFps = _dts.Count / Mathf.Max(_dtSum, 0.0001f);
            _minFps = 1f / Mathf.Max(max, 0.0001f);
        }

        void EnsureStyles(float s)
        {
            if (_bg == null)
            {
                _bg = new Texture2D(1, 1);
                _bg.SetPixel(0, 0, new Color(0f, 0f, 0f, 0.6f));
                _bg.Apply();
            }
            if (_label == null)
            {
                _label = new GUIStyle(GUI.skin.label) { alignment = TextAnchor.UpperLeft };
                _big = new GUIStyle(GUI.skin.label) { alignment = TextAnchor.MiddleCenter, fontStyle = FontStyle.Bold };
                _title = new GUIStyle(_big);
                _small = new GUIStyle(GUI.skin.label) { alignment = TextAnchor.UpperLeft };
                _stars = new GUIStyle(_big);
                var f = Font.CreateDynamicFontFromOSFont(new[] { "Segoe UI Symbol", "Arial Unicode MS", "Arial" }, 64);
                if (f != null) { f.hideFlags = HideFlags.HideAndDontSave; _stars.font = f; }
            }
            _label.fontSize = Mathf.RoundToInt(26 * s);
            _small.fontSize = Mathf.RoundToInt(22 * s);
            _big.fontSize = Mathf.RoundToInt(40 * s);
            _title.fontSize = Mathf.RoundToInt(72 * s);
            _stars.fontSize = Mathf.RoundToInt(90 * s);
        }

        static string PenaltyName(string type)
        {
            switch (type)
            {
                case "Damage": return "Danos na aeronave";
                case "HarshManeuver": return "Manobra brusca";
                case "HardLanding": return "Pouso forte";
                case "VeryHardLanding": return "Pouso muito forte";
                case "LittleRunwayLeft": return "Pouca pista restante";
                case "RunwayOverrun": return "Passou do fim da pista";
                case "LeftRunwaySide": return "Saiu pela lateral da pista";
                case "OffRunway": return "Pousou fora da pista";
                default: return type;
            }
        }

        static string AirbrakeText(AircraftController a)
        {
            float p = a.AirbrakePosition;
            if (a.AirbrakeDeployed) return p >= 0.999f ? "ABERTO" : "ABRINDO " + Mathf.RoundToInt(p * 100f) + "%";
            return p <= 0.001f ? "FECHADO" : "FECHANDO " + Mathf.RoundToInt(p * 100f) + "%";
        }

        /// <summary>"Vento: 330° 25 km/h (frente-esq.)": de onde vem, forca atual (com rajada) e lado em relacao ao nariz.</summary>
        static string WindText(AircraftController a)
        {
            var ws = a.WindSettings;
            if (ws == null || !ws.enabled) return "Vento: calmo";
            Vector3 w = a.WindVector;
            w.y = 0f;
            float kmh = Flight.AeroMath.MsToKmh(w.magnitude);
            if (kmh < 2f) return "Vento: calmo";
            // De onde vem: oposto do vetor (0 = norte = +Z, 90 = leste = +X).
            float from = Mathf.Repeat(Mathf.Atan2(-w.x, -w.z) * Mathf.Rad2Deg, 360f);
            Vector3 f = a.transform.forward;
            float heading = Mathf.Atan2(f.x, f.z) * Mathf.Rad2Deg;
            float rel = Mathf.DeltaAngle(heading, from); // 0 = de frente, + = pela direita
            string side;
            float ar = Mathf.Abs(rel);
            string lr = rel >= 0f ? "dir." : "esq.";
            if (ar < 20f) side = "de frente";
            else if (ar < 70f) side = "frente-" + lr;
            else if (ar < 110f) side = "lateral " + lr;
            else if (ar < 160f) side = "trás-" + lr;
            else side = "de cauda";
            int fromRounded = Mathf.RoundToInt(from / 10f) * 10 % 360;
            return "Vento: " + fromRounded.ToString("000") + "° " + Mathf.RoundToInt(kmh) + " km/h (" + side + ")";
        }

        void DrawShadowed(Rect r, string text, GUIStyle st, Color c)
        {
            var old = st.normal.textColor;
            var oldHover = st.hover.textColor;
            // Sombra proporcional ao tamanho da letra: com deslocamento fixo de 2 px,
            // em telas pequenas o texto parecia "duplicado".
            float off = Mathf.Max(1f, Mathf.Round(st.fontSize * 0.06f));
            // "hover" tambem: senao, com o mouse em cima, a sombra sai branca e o texto parece duplicado.
            st.normal.textColor = st.hover.textColor = new Color(0f, 0f, 0f, 0.75f);
            GUI.Label(new Rect(r.x + off, r.y + off, r.width, r.height), text, st);
            st.normal.textColor = st.hover.textColor = c;
            GUI.Label(r, text, st);
            st.normal.textColor = old;
            st.hover.textColor = oldHover;
        }

        void OnGUI()
        {
            float s = Screen.height / 1080f;
            EnsureStyles(s);
            float m = 24 * s, lh = 34 * s;

            string state = _mission != null ? _mission.State.ToString() : "Flying";
            bool ended = state == "Landed" || state == "Failed";

            // Painel esquerdo
            var sb = new StringBuilder();
            if (_aircraft != null)
            {
                sb.AppendLine((_aircraft.IsGrounded ? "Velocidade no chão: " : "Velocidade: ") + Mathf.RoundToInt(_aircraft.DisplaySpeedKmh) + " km/h");
                sb.AppendLine("Altitude: " + Mathf.RoundToInt(_aircraft.AltitudeM) + " m");
                sb.AppendLine("Vel. vertical: " + _aircraft.VerticalSpeedMs.ToString("+0.0;-0.0;0.0") + " m/s");
                sb.AppendLine("Potência: " + Mathf.RoundToInt(_aircraft.Throttle * 100f) + "%");
                sb.AppendLine("Trem: " + (!_aircraft.HasRetractableGear ? "FIXO" : _aircraft.GearDown ? "BAIXADO" : "RECOLHIDO"));
                sb.AppendLine("Freio aéreo: " + AirbrakeText(_aircraft));
                sb.AppendLine(WindText(_aircraft));
                if (_aircraft.Specs.gLimitPositive > 0f) sb.AppendLine("Força G: " + _aircraft.LoadFactor.ToString("0.0") + " (limite " + _aircraft.Specs.gLimitPositive.ToString("0") + ")");
            }
            if (_damage != null) sb.AppendLine("Avarias: " + Mathf.RoundToInt(_damage.DamagePercent) + "%");
            var rect = new Rect(m, m, 560 * s, lh * 9.4f);
            GUI.DrawTexture(rect, _bg);
            GUI.Label(new Rect(rect.x + 12 * s, rect.y + 8 * s, rect.width, rect.height), sb.ToString(), _label);

            // Pontos (topo central)
            if (_mission != null)
            {
                var sc = _mission.Score;
                if (sc != null)
                {
                    var r = new Rect(Screen.width / 2f - 250 * s, m, 500 * s, 60 * s);
                    DrawShadowed(r, "PONTOS: " + sc.Score.ToString("N0"), _big, Color.white);
                }
            }

            // Alerta de motor
            if (_aircraft != null && _aircraft.EngineFailed && !ended && Mathf.Repeat(Time.unscaledTime, 0.8f) < 0.5f)
            {
                var r = new Rect(0, Screen.height * 0.18f, Screen.width, 90 * s);
                DrawShadowed(r, "FALHA DE MOTOR", _title, new Color(1f, 0.2f, 0.15f));
            }

            // Parafuso (vermelho, piscando) ou estol (amarelo): o aviso de estol em si e a buzina e a luz do painel.
            if (_aircraft != null && !ended && (_aircraft.IsSpinning || (_aircraft.IsStalled && !_aircraft.IsGrounded)))
            {
                bool spin = _aircraft.IsSpinning;
                if (!spin || Mathf.Repeat(Time.unscaledTime, 0.6f) < 0.4f)
                {
                    var r = new Rect(0, Screen.height * 0.36f, Screen.width, 90 * s);
                    DrawShadowed(r, spin ? "PARAFUSO" : "ESTOL", _title, spin ? new Color(1f, 0.2f, 0.15f) : new Color(1f, 0.8f, 0.2f));
                }
            }

            // Aviso de G: perto do limite (amarelo) ou passando dele (vermelho)
            if (_aircraft != null && !ended && _aircraft.Specs.gLimitPositive > 0f)
            {
                float g = _aircraft.LoadFactor, pos = _aircraft.Specs.gLimitPositive, neg = _aircraft.Specs.gLimitNegative;
                if (g > pos * 0.8f || g < -neg * 0.8f)
                {
                    bool over = g > pos || g < -neg;
                    var r = new Rect(0, Screen.height * 0.27f, Screen.width, 90 * s);
                    DrawShadowed(r, over ? "EXCESSO DE G!" : "CUIDADO: FORÇA G", _title, over ? new Color(1f, 0.2f, 0.15f) : new Color(1f, 0.8f, 0.2f));
                }
            }

            // Direita: FPS e dispositivo
            string dev = _input != null ? _input.ActiveDevice : "-";
            string info = "FPS: " + Mathf.RoundToInt(_avgFps) + " (min " + Mathf.RoundToInt(_minFps) + ")\nControle: " + dev;
            var ir = new Rect(Screen.width - 440 * s, m, 416 * s, lh * 2.4f);
            GUI.DrawTexture(ir, _bg);
            GUI.Label(new Rect(ir.x + 12 * s, ir.y + 8 * s, ir.width, ir.height), info, _label);

            if (ended) DrawEnd(s, state == "Landed");
        }

        void DrawEnd(float s, bool landed)
        {
            var panel = new Rect(Screen.width / 2f - 480 * s, Screen.height / 2f - 400 * s, 960 * s, 800 * s);
            GUI.DrawTexture(panel, _bg);
            float y = panel.y + 20 * s;
            DrawShadowed(new Rect(panel.x, y, panel.width, 90 * s),
                landed ? "POUSO CONCLUÍDO" : "MISSÃO FALHOU", _title,
                landed ? new Color(0.4f, 1f, 0.5f) : new Color(1f, 0.3f, 0.25f));
            y += 100 * s;

            var sc = _mission != null ? _mission.Score : null;
            if (sc != null)
            {
                DrawShadowed(new Rect(panel.x, y, panel.width, 60 * s), "Pontos: " + sc.Score.ToString("N0"), _big, Color.white);
                y += 70 * s;
                int stars = sc.Stars;
                // uma estrela por espaco, para nunca encostarem umas nas outras
                for (int i = 0; i < 3; i++)
                    DrawShadowed(new Rect(panel.center.x + (i - 1) * 130 * s - 60 * s, y, 120 * s, 110 * s),
                        i < stars ? "★" : "☆", _stars, new Color(1f, 0.85f, 0.2f));
                y += 120 * s;

                DrawShadowed(new Rect(panel.x + 40 * s, y, panel.width, 36 * s), "Penalidades:", _label, Color.white);
                y += 40 * s;
                int count = 0;
                foreach (var p in sc.History)
                {
                    if (count++ >= 9) { DrawShadowed(new Rect(panel.x + 60 * s, y, panel.width, 30 * s), "...", _small, Color.white); y += 30 * s; break; }
                    string line = PenaltyName(p.Type.ToString()) + "  " + Mathf.RoundToInt(-Mathf.Abs((float)p.Points)) +
                                  " pts  (t=" + ((float)p.Time).ToString("0.0") + " s)";
                    DrawShadowed(new Rect(panel.x + 60 * s, y, panel.width - 80 * s, 30 * s), line, _small, new Color(1f, 0.8f, 0.8f));
                    y += 30 * s;
                }
                if (!landed)
                {
                    string motivo = string.IsNullOrEmpty(_mission.FailReason) ? "O avião foi destruído." : _mission.FailReason;
                    DrawShadowed(new Rect(panel.x + 60 * s, y, panel.width - 80 * s, 30 * s), "Motivo: " + motivo, _small, new Color(1f, 0.8f, 0.8f));
                }
                else if (count == 0) DrawShadowed(new Rect(panel.x + 60 * s, y, panel.width, 30 * s), "Nenhuma. Voo perfeito!", _small, Color.white);
            }
            DrawShadowed(new Rect(panel.x, panel.yMax - 70 * s, panel.width, 50 * s),
                "R / Options para reiniciar", _big, Color.white);
        }
    }
}
