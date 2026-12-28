using UnityEngine;
using UnityEngine.InputSystem;
using Aviao.Flight;
using Aviao.Gameplay;

namespace Aviao.UI
{
    /// <summary>
    /// Menu de pausa (Esc / P, ou Options no controle), opcoes e tela que ensina os controles.
    /// A tela de controles aparece sozinha na primeira vez que o jogo e aberto.
    /// </summary>
    public class PauseMenu : MonoBehaviour
    {
        public enum Page { Closed, Pause, Options, Controls }

        const string PrefSeen = "aviao.viuControles", PrefVolume = "aviao.opc.volume",
            PrefWind = FaseDirector.PrefWind, PrefTurbulence = FaseDirector.PrefTurbulence;

        static readonly string[] PauseItems = { "Continuar", "Controles", "Opções", "Reiniciar voo", "Menu principal", "Sair do jogo" };

        static readonly string[,] Controls =
        {
            { "Ação", "Teclado", "Controle PS4" },
            { "Baixar / levantar o nariz", "W / S", "Analógico esquerdo: cima / baixo" },
            { "Inclinar as asas (fazer curva)", "A / D", "Analógico esquerdo: lados" },
            { "Leme", "Q / E", "L2 / R2" },
            { "Potência do motor: menos / mais", "Ctrl / Shift", "Analógico direito: baixo / cima" },
            { "Freio das rodas (segurar)", "B", "Quadrado" },
            { "Freio aéreo (abre / fecha)", "F", "L1" },
            { "Flaps: baixar / recolher", "X / Z", "Direcional: baixo / cima" },
            { "Trem de pouso", "G", "Triângulo" },
            { "Câmera: fora / cabine", "C", "R3" },
            { "Pausa", "Esc ou P", "Options" },
            { "Fases, aviões e enfeites", "M", "Share" },
            { "Reiniciar o voo", "R", "Options na tela de resultado" },
        };

        public Page Current { get; private set; } = Page.Closed;
        public bool IsOpen { get { return Current != Page.Closed; } }

        PlaneSelector _selector;
        AircraftController _aircraft;
        MissionManager _mission;
        Page _controlsBack = Page.Closed;
        int _cursor, _volume = 8, _turbulence = 1, _windLevel = 1;
        bool _stickHeld;
        GUIStyle _title, _text, _cell, _button;

        void Start()
        {
            _selector = GetComponent<PlaneSelector>();
            _aircraft = FindAnyObjectByType<AircraftController>();
            _mission = FindAnyObjectByType<MissionManager>();
            _volume = PlayerPrefs.GetInt(PrefVolume, 8);
            _windLevel = Mathf.Clamp(PlayerPrefs.GetInt(PrefWind, 1), 0, 2);
            _turbulence = PlayerPrefs.GetInt(PrefTurbulence, 1);
            Apply();
            if (PlayerPrefs.GetInt(PrefSeen, 0) == 0) ShowControls();
        }

        void Apply()
        {
            AudioListener.volume = _volume / 10f;
            if (_aircraft != null) FaseDirector.ApplyWind(_aircraft.WindSettings); // le o que Save() gravou
        }

        void Save()
        {
            PlayerPrefs.SetInt(PrefVolume, _volume);
            PlayerPrefs.SetInt(PrefWind, _windLevel);
            PlayerPrefs.SetInt(PrefTurbulence, _turbulence);
            PlayerPrefs.Save();
        }

        void Go(Page page)
        {
            // ao fechar: o jogo so fica parado se o menu principal estiver aberto por baixo
            bool stopped = page != Page.Closed || (_selector != null && _selector.AnyMenuOpen);
            Time.timeScale = stopped ? 0f : 1f;
            Current = page;
            _cursor = 0;
        }

        public void ShowControls()
        {
            _controlsBack = Current;
            Go(Page.Controls);
        }

        void Back()
        {
            if (Current == Page.Controls)
            {
                PlayerPrefs.SetInt(PrefSeen, 1);
                PlayerPrefs.Save();
                Go(_controlsBack);
            }
            else if (Current == Page.Options) Go(Page.Pause);
            else Go(Page.Closed);
        }

        void OnDisable()
        {
            if (IsOpen) Time.timeScale = 1f;
        }

        bool MissionEnded { get { return _mission != null && _mission.State != MissionState.Flying; } }

        void Update()
        {
            var kb = Keyboard.current;
            var pad = Gamepad.current;
            bool start = pad != null && pad.startButton.wasPressedThisFrame;
            bool pauseKey = (kb != null && (kb.escapeKey.wasPressedThisFrame || kb.pKey.wasPressedThisFrame)) || start;

            if (!IsOpen)
            {
                if (_selector != null && _selector.AnyMenuOpen) return;
                if (NextPhasePressed(kb, pad)) FaseDirector.Play(FaseDirector.Index + 1);
                else if (start && MissionEnded) _mission.Restart();
                else if (pauseKey) Go(Page.Pause);
                return;
            }

            bool confirm = (kb != null && (kb.enterKey.wasPressedThisFrame || kb.spaceKey.wasPressedThisFrame))
                           || (pad != null && pad.buttonSouth.wasPressedThisFrame);
            bool back = pauseKey || (kb != null && kb.backspaceKey.wasPressedThisFrame)
                        || (pad != null && pad.buttonEast.wasPressedThisFrame);
            if (back) { Back(); return; }
            if (Current == Page.Controls) { if (confirm) Back(); return; }

            int move = 0, side = 0;
            if (kb != null)
            {
                if (kb.upArrowKey.wasPressedThisFrame || kb.wKey.wasPressedThisFrame) move = -1;
                if (kb.downArrowKey.wasPressedThisFrame || kb.sKey.wasPressedThisFrame) move = 1;
                if (kb.leftArrowKey.wasPressedThisFrame || kb.aKey.wasPressedThisFrame) side = -1;
                if (kb.rightArrowKey.wasPressedThisFrame || kb.dKey.wasPressedThisFrame) side = 1;
            }
            if (pad != null)
            {
                if (pad.dpad.up.wasPressedThisFrame) move = -1;
                if (pad.dpad.down.wasPressedThisFrame) move = 1;
                if (pad.dpad.left.wasPressedThisFrame) side = -1;
                if (pad.dpad.right.wasPressedThisFrame) side = 1;
                Vector2 stick = pad.leftStick.ReadValue();
                if (stick.magnitude < 0.3f) _stickHeld = false;
                else if (!_stickHeld && stick.magnitude > 0.6f)
                {
                    _stickHeld = true;
                    if (Mathf.Abs(stick.y) > Mathf.Abs(stick.x)) move = stick.y > 0f ? -1 : 1;
                    else side = stick.x > 0f ? 1 : -1;
                }
            }

            int count = Current == Page.Pause ? PauseItems.Length : 4;
            _cursor = (_cursor + move + count) % count;
            if (Current == Page.Pause) { if (confirm) Activate(_cursor); }
            else
            {
                if (side != 0) Adjust(_cursor, side);
                else if (confirm) { if (_cursor == 3) Back(); else Adjust(_cursor, 1); }
            }
        }

        float _endedAt = -1f;

        /// <summary>N / Enter / X na tela de resultado (com uma pausa para nao pular sem querer).</summary>
        bool NextPhasePressed(Keyboard kb, Gamepad pad)
        {
            if (!MissionEnded || !_mission.CanAdvance) { _endedAt = -1f; return false; }
            if (_endedAt < 0f) _endedAt = Time.unscaledTime;
            if (Time.unscaledTime - _endedAt < 0.8f) return false;
            return (kb != null && (kb.nKey.wasPressedThisFrame || kb.enterKey.wasPressedThisFrame))
                   || (pad != null && pad.buttonSouth.wasPressedThisFrame);
        }

        void Activate(int item)
        {
            switch (item)
            {
                case 0: Go(Page.Closed); break;
                case 1: ShowControls(); break;
                case 2: Go(Page.Options); break;
                case 3: Go(Page.Closed); Time.timeScale = 1f; if (_mission != null) _mission.Restart(); break;
                case 4: Go(Page.Closed); PlaneSelector.ReturnToMenu(); break;
                case 5:
#if UNITY_EDITOR
                    UnityEditor.EditorApplication.isPlaying = false;
#else
                    Application.Quit();
#endif
                    break;
            }
        }

        void Adjust(int item, int side)
        {
            if (item == 0) _volume = (_volume + side + 11) % 11;
            else if (item == 1) _windLevel = (_windLevel + side + 3) % 3;
            else if (item == 2) _turbulence = (_turbulence + side + 3) % 3;
            else return;
            Save();
            Apply();
        }

        // ---------------------------------------------------------------- desenho

        void OnGUI()
        {
            if (!IsOpen) return;
            GUI.depth = -30; // por cima de tudo
            float s = Screen.height / 1080f;
            if (_title == null)
            {
                _title = new GUIStyle(GUI.skin.label) { alignment = TextAnchor.MiddleCenter, fontStyle = FontStyle.Bold };
                _text = new GUIStyle(GUI.skin.label) { alignment = TextAnchor.MiddleCenter, wordWrap = true };
                _cell = new GUIStyle(GUI.skin.label) { alignment = TextAnchor.MiddleLeft };
                _button = new GUIStyle(GUI.skin.button) { alignment = TextAnchor.MiddleCenter };
            }
            _title.fontSize = Mathf.RoundToInt(56 * s);
            _text.fontSize = Mathf.RoundToInt(28 * s);
            _cell.fontSize = Mathf.RoundToInt(27 * s);
            _button.fontSize = Mathf.RoundToInt(32 * s);

            var old = GUI.color;
            GUI.color = new Color(0.03f, 0.04f, 0.08f, Current == Page.Controls ? 0.97f : 0.85f);
            GUI.DrawTexture(new Rect(0, 0, Screen.width, Screen.height), Texture2D.whiteTexture);
            GUI.color = old;

            if (Current == Page.Controls) DrawControls(s);
            else if (Current == Page.Options) DrawOptions(s);
            else DrawPause(s);
        }

        bool Item(float s, int index, float y, string label)
        {
            var r = new Rect(Screen.width / 2f - 300 * s, y, 600 * s, 72 * s);
            var old = GUI.backgroundColor;
            if (index == _cursor) GUI.backgroundColor = new Color(1f, 0.72f, 0.25f);
            bool clicked = GUI.Button(r, (index == _cursor ? "▶  " : "") + label, _button);
            GUI.backgroundColor = old;
            return clicked;
        }

        void DrawPause(float s)
        {
            GUI.Label(new Rect(0, 160 * s, Screen.width, 90 * s), "PAUSA", _title);
            for (int i = 0; i < PauseItems.Length; i++)
                if (Item(s, i, (300 + i * 90) * s, PauseItems[i])) { Activate(i); return; }
            GUI.Label(new Rect(0, 870 * s, Screen.width, 50 * s), "Cima/baixo para escolher · Enter ou X confirma · Esc, bolinha ou Options volta", _text);
        }

        void DrawOptions(float s)
        {
            GUI.Label(new Rect(0, 160 * s, Screen.width, 90 * s), "OPÇÕES", _title);
            string[] labels =
            {
                "Volume:  " + (_volume * 10) + "%",
                "Vento:  " + (_windLevel == 0 ? "sem" : _windLevel == 1 ? "moderado" : "forte"),
                "Turbulência:  " + (_turbulence == 0 ? "sem" : _turbulence == 1 ? "normal" : "forte"),
                "Voltar",
            };
            for (int i = 0; i < labels.Length; i++)
                if (Item(s, i, (320 + i * 90) * s, labels[i])) { _cursor = i; if (i == 3) Back(); else Adjust(i, 1); return; }
            GUI.Label(new Rect(0, 720 * s, Screen.width, 50 * s), "Lados para mudar o valor", _text);
        }

        void DrawControls(float s)
        {
            GUI.Label(new Rect(0, 60 * s, Screen.width, 80 * s), "CONTROLES", _title);
            float x = Screen.width / 2f - 640 * s;
            for (int row = 0; row < Controls.GetLength(0); row++)
            {
                float y = (165 + row * 54) * s;
                _cell.fontStyle = row == 0 ? FontStyle.Bold : FontStyle.Normal;
                GUI.Label(new Rect(x, y, 520 * s, 50 * s), Controls[row, 0], _cell);
                GUI.Label(new Rect(x + 540 * s, y, 230 * s, 50 * s), Controls[row, 1], _cell);
                GUI.Label(new Rect(x + 790 * s, y, 490 * s, 50 * s), Controls[row, 2], _cell);
            }
            GUI.Label(new Rect(x, 830 * s, 1280 * s, 90 * s),
                "Objetivo: quando o motor falhar, plane até a pista, pouse suave e pare sem bater. Puxar demais faz o avião estolar.", _text);
            if (GUI.Button(new Rect(Screen.width / 2f - 200 * s, 940 * s, 400 * s, 72 * s), "Entendi  (Enter ou X)", _button)) Back();
        }
    }
}
