using System.Collections.Generic;
using System.Text;
using UnityEngine;
using Aviao.Damage;
using Aviao.Flight;
using Aviao.Gameplay;
using Aviao.Input;
using Aviao.Phases;

namespace Aviao.UI
{
    /// <summary>HUD simples em OnGUI (protótipo). Escala com Screen.height (base 1080).</summary>
    public class Hud : MonoBehaviour
    {
        AircraftController _aircraft;
        MissionManager _mission;
        DamageSystem _damage;
        PlaneSelector _menus;
        FlightInput _input;

        readonly Queue<float> _dts = new Queue<float>();
        float _dtSum;
        float _avgFps, _minFps;

        GUIStyle _label, _big, _title, _small, _stars, _hudBig, _info, _warn, _arrow;
        Aviao.Camera.ChaseCamera _view;
        Texture2D _bg;

        void Start() { Find(); }

        void Find()
        {
            if (_aircraft == null) _aircraft = FindAnyObjectByType<AircraftController>();
            if (_mission == null) _mission = FindAnyObjectByType<MissionManager>();
            if (_damage == null) _damage = FindAnyObjectByType<DamageSystem>();
            if (_input == null) _input = FindAnyObjectByType<FlightInput>();
            if (_menus == null) _menus = FindAnyObjectByType<PlaneSelector>();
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
            if (_hudBig == null)
            {
                _hudBig = new GUIStyle(_small) { fontStyle = FontStyle.Bold, wordWrap = false };
                _info = new GUIStyle(_small) { fontStyle = FontStyle.Bold, wordWrap = false };
                _warn = new GUIStyle(_stars) { alignment = TextAnchor.MiddleRight, wordWrap = false };
                _arrow = new GUIStyle(_stars);
            }
            _hudBig.fontSize = Mathf.RoundToInt(40 * s);
            _info.fontSize = Mathf.RoundToInt(28 * s);
            _warn.fontSize = Mathf.RoundToInt(34 * s);
            _arrow.fontSize = Mathf.RoundToInt(46 * s);
            _label.fontSize = Mathf.RoundToInt(26 * s);
            _small.fontSize = Mathf.RoundToInt(28 * s);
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
                case "AlternateArea": return "Pousou na área alternativa";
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
            // Menu de fases ou de aviao aberto: a tela fica limpa, sem o HUD de voo.
            if (_menus != null && _menus.AnyMenuOpen) return;
            EnsureStyles(s);
            float m = 24 * s, lh = 34 * s;

            string state = _mission != null ? _mission.State.ToString() : "Flying";
            bool ended = state == "Landed" || state == "Failed";

            DrawFlightData(s, ended);

            // Pontos (topo central)
            if (_mission != null)
            {
                var sc = _mission.Score;
                if (sc != null)
                {
                    var r = new Rect(Screen.width / 2f - 250 * s, m, 500 * s, 60 * s);
                    DrawShadowed(r, "PONTOS: " + sc.Score.ToString("N0"), _big, Color.white);
                    var fase = FaseDirector.Current;
                    if (fase != null && !ended)
                        DrawShadowed(new Rect(0, m + 55 * s, Screen.width, 40 * s),
                            "Fase " + fase.order + " · " + fase.displayName + "  (meta " + fase.passScore.ToString("N0") + ")", _big, new Color(1f, 0.85f, 0.45f));
                }
            }

            if (!ended)
            {
                DrawStatus(s);
                DrawRunwayGuide(s);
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

            // FPS e dispositivo: pequeno, no canto de baixo
            string dev = _input != null ? _input.ActiveDevice : "-";
            string info = "FPS: " + Mathf.RoundToInt(_avgFps) + " (min " + Mathf.RoundToInt(_minFps) + ") · " + dev;
            _info.alignment = TextAnchor.LowerRight;
            DrawShadowed(new Rect(Screen.width - 700 * s - m, Screen.height - 34 * s - 6 * s, 700 * s, 34 * s), info, _info, new Color(1f, 1f, 1f, 0.75f));

            if (ended) DrawEnd(s, state == "Landed");
        }

        void DrawEnd(float s, bool landed)
        {
            var panel = new Rect(Screen.width / 2f - 480 * s, Screen.height / 2f - 400 * s, 960 * s, 800 * s);
            GUI.DrawTexture(panel, _bg);
            float y = panel.y + 20 * s;
            DrawShadowed(new Rect(panel.x, y, panel.width, 90 * s),
                OutcomeRules.Title(_mission.Outcome), _title,
                !landed ? new Color(1f, 0.3f, 0.25f) : _mission.Outcome == LandingOutcome.Safe ? new Color(0.4f, 1f, 0.5f) : new Color(1f, 0.8f, 0.2f));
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
                int lines = landed ? 6 : 5; // falha tem a linha do motivo
                foreach (var p in sc.History)
                {
                    if (count++ >= lines) { DrawShadowed(new Rect(panel.x + 60 * s, y, panel.width, 36 * s), "...", _small, Color.white); y += 36 * s; break; }
                    string line = PenaltyName(p.Type.ToString()) + "  " + Mathf.RoundToInt(-Mathf.Abs((float)p.Points)) +
                                  " pts  (t=" + ((float)p.Time).ToString("0.0") + " s)";
                    DrawShadowed(new Rect(panel.x + 60 * s, y, panel.width - 80 * s, 36 * s), line, _small, new Color(1f, 0.8f, 0.8f));
                    y += 36 * s;
                }
                if (!landed)
                {
                    string motivo = string.IsNullOrEmpty(_mission.FailReason) ? "O avião foi destruído." : _mission.FailReason;
                    DrawShadowed(new Rect(panel.x + 60 * s, y, panel.width - 80 * s, 36 * s), "Motivo: " + motivo, _small, new Color(1f, 0.8f, 0.8f));
                }
                else if (count == 0) DrawShadowed(new Rect(panel.x + 60 * s, y, panel.width, 36 * s), "Nenhuma. Voo perfeito!", _small, Color.white);
            }
            DrawPhaseResult(s, panel, landed);
            DrawShadowed(new Rect(panel.x, panel.yMax - 62 * s, panel.width, 50 * s),
                "R / Options repete · M / Share fases", _big, Color.white);
        }

        // Canto de cima, a esquerda: os tres numeros grandes da imagem conceito e, embaixo, o resto menor.
        void DrawFlightData(float s, bool ended)
        {
            float x = 36 * s, y = 24 * s;
            if (_aircraft != null)
            {
                Big(x, ref y, s, _aircraft.IsGrounded ? "VEL. NO CHÃO:" : "VEL:", Mathf.RoundToInt(_aircraft.DisplaySpeedKmh) + " km/h");
                Big(x, ref y, s, "ALT:", Mathf.RoundToInt(_aircraft.AltitudeM) + " m");
                if (_aircraft.FlapStageCount > 0)
                    Big(x, ref y, s, "FLAPS:", _aircraft.FlapStage.ToString() + (_aircraft.FlapOverspeed ? "  RÁPIDO DEMAIS!" : ""));
                y += 6 * s;
                Line(x, ref y, s, "Vel. vertical: " + _aircraft.VerticalSpeedMs.ToString("+0.0;-0.0;0.0") + " m/s");
                Line(x, ref y, s, "Potência: " + Mathf.RoundToInt(_aircraft.Throttle * 100f) + "%");
                if (_aircraft.HasRetractableGear) Line(x, ref y, s, "Trem: " + (_aircraft.GearDown ? "BAIXADO" : "RECOLHIDO"));
                Line(x, ref y, s, "Freio aéreo: " + AirbrakeText(_aircraft));
                Line(x, ref y, s, WindText(_aircraft));
                if (_aircraft.Specs.gLimitPositive > 0f)
                    Line(x, ref y, s, "Força G: " + _aircraft.LoadFactor.ToString("0.0") + " (limite " + _aircraft.Specs.gLimitPositive.ToString("0") + ")");
            }
            if (_damage != null) Line(x, ref y, s, "Avarias: " + Mathf.RoundToInt(_damage.DamagePercent) + "%");
        }

        // Contorno escuro em volta das letras pequenas, para ler por cima do ceu claro.
        void DrawOutline(Rect r, string text, GUIStyle st)
        {
            var old = st.normal.textColor;
            var oldHover = st.hover.textColor;
            st.normal.textColor = st.hover.textColor = new Color(0f, 0f, 0f, 0.85f);
            float o = Mathf.Max(1f, Mathf.Round(st.fontSize * 0.07f));
            for (int i = 0; i < 4; i++)
                GUI.Label(new Rect(r.x + (i < 2 ? -o : o), r.y + (i % 2 == 0 ? -o : o), r.width, r.height), text, st);
            st.normal.textColor = old;
            st.hover.textColor = oldHover;
        }

        void Big(float x, ref float y, float s, string name, string value)
        {
            float w = _hudBig.CalcSize(new GUIContent(name + " ")).x;
            DrawShadowed(new Rect(x, y, w + 4f, 50 * s), name, _hudBig, Color.white);
            DrawShadowed(new Rect(x + w, y, 600 * s, 50 * s), value, _hudBig, new Color(1f, 0.82f, 0.2f));
            y += 46 * s;
        }

        void Line(float x, ref float y, float s, string text)
        {
            _info.alignment = TextAnchor.UpperLeft; // o mesmo estilo e usado a direita, no FPS
            var r = new Rect(x, y, 760 * s, 40 * s);
            DrawOutline(r, text, _info);
            DrawShadowed(r, text, _info, Color.white);
            y += 35 * s;
        }

        // Canto de cima, a direita: nome do aviao, pane e situacao.
        void DrawStatus(float s)
        {
            if (_aircraft == null) return;
            var plane = _aircraft.GetComponent<Aviao.Voxels.VoxelPlaneInfo>();
            string name = plane != null ? plane.DisplayName.ToUpperInvariant() : "";
            bool failed = _aircraft.EngineFailed;
            var r = new Rect(Screen.width - 1000 * s - 36 * s, 130 * s, 1000 * s, 50 * s);

            if (failed)
            {
                bool lit = Mathf.Repeat(Time.unscaledTime, 1f) < 0.7f;
                DrawShadowed(r, "⚠ PANE NO MOTOR!  |  " + name + " ⚠", _warn, lit ? new Color(1f, 0.35f, 0.28f) : new Color(1f, 0.75f, 0.2f));
            }
            else DrawShadowed(r, name, _warn, Color.white);

            string status = _aircraft.IsGrounded ? "NO SOLO" : _aircraft.IsSpinning ? "PARAFUSO" : _aircraft.IsStalled ? "ESTOL"
                : failed ? "PLANEIO LIVRE (BUSQUE A PISTA)" : "VOO NORMAL";
            r.y += 46 * s;
            DrawShadowed(r, "STATUS: " + status, _warn, new Color(1f, 0.82f, 0.2f));
        }

        // Distancia ate a pista com uma seta que mostra para onde virar.
        void DrawRunwayGuide(float s)
        {
            if (_aircraft == null || _mission == null) return;
            Vector3 p = _aircraft.transform.position, f = _aircraft.transform.forward;
            float start = _mission.RunwayStartZM, end = _mission.RunwayEndZM;
            float distance = RunwayGuide.DistanceM(p.x, p.z, start, end, _mission.RunwayHalfWidthM);
            // o campo de terra so assume o aviso perto do chao; la em cima a seta continua util
            float altRemaining = 0f;
            bool alternate = _aircraft.AltitudeM < 30f && _mission.OnAlternate(p, out altRemaining);
            bool over = alternate || distance < RunwayGuide.OverRunwayM;
            string text = RunwayGuide.Label(distance, _mission.RunwayRemainingM, alternate, altRemaining);

            // fora: embaixo, no meio; na cabine embaixo ficam os relogios, entao vai para cima
            if (_view == null) _view = FindAnyObjectByType<Aviao.Camera.ChaseCamera>();
            bool inside = _view != null && _view.Mode == Aviao.Camera.ChaseCamera.CameraMode.Cabine;
            float y = inside ? 175 * s : Screen.height - 110 * s;
            float w = _big.CalcSize(new GUIContent(text)).x;
            float left = Screen.width / 2f - (w + (over ? 0f : 66 * s)) / 2f;
            DrawShadowed(new Rect(left, y, w, 60 * s), text, _big, Color.white);
            if (over) return;

            var arrow = new Rect(left + w + 14 * s, y, 56 * s, 60 * s);
            Matrix4x4 old = GUI.matrix;
            float turn = RunwayGuide.RelativeBearingDeg(p.x, p.z, Mathf.Atan2(f.x, f.z) * Mathf.Rad2Deg, start, end);
            GUIUtility.RotateAroundPivot(turn, arrow.center);
            DrawShadowed(arrow, "▲", _arrow, Color.white);
            GUI.matrix = old;
        }

        // Meta da fase e botao "Proxima fase".
        void DrawPhaseResult(float s, Rect panel, bool landed)
        {
            var fase = FaseDirector.Current;
            if (fase == null) return;
            bool passed = landed && _mission.Score.Score >= fase.passScore;
            bool last = FaseDirector.Index + 1 >= FaseDirector.All.Length;
            string text = passed ? (last ? "Última fase concluída!" : "Meta atingida: próxima fase liberada")
                : "Meta para avançar: pousar com " + fase.passScore.ToString("N0") + " pontos";
            DrawShadowed(new Rect(panel.x, panel.yMax - 185 * s, panel.width, 50 * s), text, _big,
                passed ? new Color(0.4f, 1f, 0.5f) : new Color(1f, 0.85f, 0.45f));
            if (!_mission.CanAdvance) return;
            var button = new Rect(panel.center.x - 240 * s, panel.yMax - 128 * s, 480 * s, 60 * s);
            var big = new GUIStyle(GUI.skin.button) { fontSize = Mathf.RoundToInt(28 * s) };
            if (GUI.Button(button, "Próxima fase (N, Enter ou X)", big)) FaseDirector.Play(FaseDirector.Index + 1);
        }
    }
}
