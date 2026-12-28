using UnityEngine;
using UnityEngine.InputSystem;
using Aviao.Data;
using Aviao.Gameplay;
using Aviao.Phases;
using Aviao.Save;

namespace Aviao.UI
{
    /// <summary>
    /// Tela de selecao de fases (menu inicial). Quem chama o Tick() e o PlaneSelector, para as duas telas
    /// nunca reagirem ao mesmo aperto de botao.
    /// </summary>
    public class PhaseSelect : MonoBehaviour
    {
        public bool IsOpen { get; private set; }

        SaveService _save;
        PlaneSelector _planes;
        int _cursor;
        bool _stickHeld, _confirmReset, _canClose;
        GUIStyle _title, _name, _text, _meta, _button, _danger;

        /// <param name="canClose">Aberta no meio de um voo: da para fechar e continuar.</param>
        public void Open(bool canClose = false)
        {
            _canClose = canClose;
            _planes = GetComponent<PlaneSelector>();
            _save = FaseDirector.OpenSave();
            _cursor = FaseDirector.Current != null ? FaseDirector.Index
                : Mathf.Clamp(_save.Data.unlockedPhases - 1, 0, Mathf.Max(0, FaseDirector.All.Length - 1));
            _confirmReset = false;
            IsOpen = true;
            Time.timeScale = 0f;
        }

        void OnDisable()
        {
            if (IsOpen) Time.timeScale = 1f;
        }

        public void Tick()
        {
            var kb = Keyboard.current;
            var pad = Gamepad.current;
            if (_confirmReset)
            {
                // Pergunta de reset aberta: nenhum atalho voa nem apaga; voltar ou mexer a selecao cancela.
                if ((kb != null && (kb.backspaceKey.wasPressedThisFrame || kb.escapeKey.wasPressedThisFrame
                        || kb.leftArrowKey.wasPressedThisFrame || kb.rightArrowKey.wasPressedThisFrame))
                    || (pad != null && (pad.buttonEast.wasPressedThisFrame
                        || pad.dpad.left.wasPressedThisFrame || pad.dpad.right.wasPressedThisFrame)))
                    _confirmReset = false;
                return;
            }
            if (_canClose && ((kb != null && kb.mKey.wasPressedThisFrame) || (pad != null && pad.selectButton.wasPressedThisFrame)))
            {
                IsOpen = false;
                Time.timeScale = 1f;
                return;
            }
            int move = 0;
            if (kb != null)
            {
                if (kb.leftArrowKey.wasPressedThisFrame || kb.aKey.wasPressedThisFrame) move = -1;
                if (kb.rightArrowKey.wasPressedThisFrame || kb.dKey.wasPressedThisFrame) move = 1;
            }
            if (pad != null)
            {
                if (pad.dpad.left.wasPressedThisFrame) move = -1;
                if (pad.dpad.right.wasPressedThisFrame) move = 1;
                float x = pad.leftStick.x.ReadValue();
                if (Mathf.Abs(x) < 0.3f) _stickHeld = false;
                else if (!_stickHeld && Mathf.Abs(x) > 0.6f) { _stickHeld = true; move = x > 0f ? 1 : -1; }
            }
            if (move != 0) _cursor = Mathf.Clamp(_cursor + move, 0, FaseDirector.All.Length - 1);

            if ((kb != null && (kb.enterKey.wasPressedThisFrame || kb.spaceKey.wasPressedThisFrame))
                || (pad != null && pad.buttonSouth.wasPressedThisFrame)) Choose(_cursor);
            else if ((kb != null && kb.vKey.wasPressedThisFrame) || (pad != null && pad.buttonNorth.wasPressedThisFrame)) FreeFlight();
        }

        void Choose(int index)
        {
            if (!ProgressRules.IsUnlocked(_save.Data, index)) return;
            IsOpen = false;
            _planes.MarkChosen();
            FaseDirector.Play(index);
        }

        void FreeFlight()
        {
            IsOpen = false;
            _planes.Open();
        }

        void ResetProgress()
        {
            _confirmReset = false;
            ProgressRules.Reset(_save.Data, FaseDirector.Ids);
            if (!_save.Save()) Debug.LogWarning("[Aviao] Nao foi possivel apagar o progresso (" + _save.LastSaveError + ").");
            _cursor = 0;
        }

        /// <summary>Desenha a tela (chamado pelo OnGUI do PlaneSelector).</summary>
        public void Draw()
        {
            // Base 1920x1080; em janela mais estreita que 16:9 tudo encolhe para os cartoes nao sairem.
            float s = Mathf.Min(Screen.height / 1080f, Screen.width / 1920f);
            EnsureStyles(s);

            Fill(new Rect(0, 0, Screen.width, Screen.height), new Color(0.03f, 0.04f, 0.08f, 0.92f));
            if (_confirmReset) { DrawResetQuestion(s); return; }
            GUI.Label(new Rect(0, 130 * s, Screen.width, 90 * s), "ESCOLHA A FASE", _title);

            FaseConfig[] all = FaseDirector.All;
            float w = 352 * s, h = 500 * s, gap = 20 * s;
            float x0 = (Screen.width - (all.Length * w + (all.Length - 1) * gap)) / 2f;
            for (int i = 0; i < all.Length; i++)
            {
                var card = new Rect(x0 + i * (w + gap), 255 * s, w, h);
                bool open = ProgressRules.IsUnlocked(_save.Data, i);
                if (i == _cursor) Fill(new Rect(card.x - 6 * s, card.y - 6 * s, card.width + 12 * s, card.height + 12 * s), new Color(1f, 0.72f, 0.25f));
                Fill(card, open ? new Color(0.11f, 0.15f, 0.23f, 1f) : new Color(0.08f, 0.08f, 0.10f, 1f));
                GUI.Label(new Rect(card.x + 10 * s, card.y + 18 * s, w - 20 * s, 95 * s), (i + 1) + ". " + all[i].displayName, _name);
                GUI.Label(new Rect(card.x + 16 * s, card.y + 118 * s, w - 32 * s, 40 * s), AircraftCatalog.DisplayName(all[i].aircraftModel), _text);
                GUI.Label(new Rect(card.x + 16 * s, card.y + 170 * s, w - 32 * s, 185 * s), all[i].description, _text);
                GUI.Label(new Rect(card.x + 16 * s, card.y + 365 * s, w - 32 * s, 45 * s), "Meta: " + all[i].passScore.ToString("N0"), _meta);

                string status = "Travada";
                if (open)
                {
                    var record = _save.Data.Find(all[i].id);
                    var best = ProgressRules.BestOutcome(_save.Data, all[i].id);
                    status = record == null || best == LandingOutcome.Failed ? "Ainda sem pouso"
                        : (best == LandingOutcome.Safe ? "Seguro" : "Brusco") + " · " + record.bestScore.ToString("N0");
                }
                GUI.Label(new Rect(card.x + 10 * s, card.y + 430 * s, w - 20 * s, 45 * s), status, _meta);
                if (GUI.Button(card, GUIContent.none, GUIStyle.none)) { _cursor = i; Choose(i); }
            }

            Fill(new Rect(0, 785 * s, Screen.width, 56 * s), new Color(0f, 0f, 0f, 0.6f));
            GUI.Label(new Rect(0, 794 * s, Screen.width, 45 * s), "Setas ou direcional para escolher · Enter ou X para voar · " + (_canClose ? "M ou Share fecha" : "M ou Share volta aqui"), _text);
            if (GUI.Button(new Rect(Screen.width / 2f - 260 * s, 875 * s, 520 * s, 70 * s), "Voo livre (V ou triângulo)", _button)) FreeFlight();
            // Acao destrutiva: longe das outras, pequena e discreta; o clique so abre a pergunta.
            if (GUI.Button(new Rect(Screen.width - 420 * s, Screen.height - 80 * s, 390 * s, 50 * s), "Resetar progresso das fases", _danger))
                _confirmReset = true;
        }

        void DrawResetQuestion(float s)
        {
            GUI.Label(new Rect(0, 340 * s, Screen.width, 90 * s), "Apagar todo o progresso?", _title);
            GUI.Label(new Rect(0, 450 * s, Screen.width, 45 * s), "As fases voltam a ficar travadas e as melhores notas somem. Não dá para desfazer.", _text);
            if (GUI.Button(new Rect(Screen.width / 2f - 420 * s, 560 * s, 400 * s, 70 * s), "Cancelar (Backspace)", _button))
                _confirmReset = false;
            if (GUI.Button(new Rect(Screen.width / 2f + 20 * s, 560 * s, 400 * s, 70 * s), "Sim, apagar", _danger))
                ResetProgress();
        }

        void EnsureStyles(float s)
        {
            if (_title == null)
            {
                _title = new GUIStyle(GUI.skin.label) { alignment = TextAnchor.MiddleCenter, fontStyle = FontStyle.Bold };
                _title.normal.textColor = _title.hover.textColor = Color.white;
                _name = new GUIStyle(_title) { wordWrap = true };
                _text = new GUIStyle(GUI.skin.label) { alignment = TextAnchor.UpperCenter, wordWrap = true };
                _text.normal.textColor = _text.hover.textColor = Color.white;
                _meta = new GUIStyle(_text) { fontStyle = FontStyle.Bold };
                _meta.normal.textColor = _meta.hover.textColor = new Color(1f, 0.85f, 0.45f);
                _button = new GUIStyle(GUI.skin.button);
                _danger = new GUIStyle(GUI.skin.button);
                _danger.normal.textColor = _danger.hover.textColor = new Color(0.95f, 0.55f, 0.5f);
            }
            _title.fontSize = Mathf.RoundToInt(60 * s);
            _name.fontSize = Mathf.RoundToInt(34 * s);
            _text.fontSize = Mathf.RoundToInt(28 * s);
            _meta.fontSize = Mathf.RoundToInt(29 * s);
            _button.fontSize = Mathf.RoundToInt(28 * s);
            _danger.fontSize = Mathf.RoundToInt(22 * s);
        }

        static void Fill(Rect r, Color c)
        {
            var old = GUI.color;
            GUI.color = c;
            GUI.DrawTexture(r, Texture2D.whiteTexture);
            GUI.color = old;
        }
    }
}
