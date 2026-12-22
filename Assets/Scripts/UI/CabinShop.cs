using UnityEngine;
using UnityEngine.InputSystem;
using Aviao.Cockpit;
using Aviao.Gameplay;
using Aviao.Toys;

namespace Aviao.UI
{
    /// <summary>
    /// Lojinha da cabine: abre pelo menu de aviao (tecla I ou bolinha). Pontos vem de pousos bem-sucedidos.
    /// Nao existe compra com dinheiro de verdade.
    /// </summary>
    public class CabinShop : MonoBehaviour
    {
        public bool IsOpen { get; private set; }
        CabinWallet _wallet;
        MissionManager _mission;
        int _cursor;
        bool _stickHeld;
        GUIStyle _title, _text;

        void Start()
        {
            _wallet = CabinDecor.LoadWallet();
            _mission = FindAnyObjectByType<MissionManager>();
            if (_mission != null) _mission.OnMissionEnded += OnMissionEnded;
        }

        void OnDestroy()
        {
            if (_mission != null) _mission.OnMissionEnded -= OnMissionEnded;
        }

        void OnMissionEnded(MissionState state)
        {
            if (state != MissionState.Landed) return;
            _wallet.Earn(_mission.Score.Score);
            CabinDecor.SaveWallet(_wallet);
        }

        public void Open()
        {
            if (_wallet == null) _wallet = CabinDecor.LoadWallet();
            IsOpen = true;
            _cursor = 0;
        }

        void Close()
        {
            IsOpen = false;
            foreach (var ins in FindObjectsByType<CockpitInstruments>(FindObjectsInactive.Include))
                CabinDecor.Attach(ins.transform, CockpitBuilder.TopFrameY(ins.transform.parent));
        }

        void Choose(int i)
        {
            if (_wallet.Select(CabinWallet.Catalog[i])) CabinDecor.SaveWallet(_wallet);
        }

        void Update()
        {
            if (!IsOpen) return;
            var kb = Keyboard.current;
            var pad = Gamepad.current;
            int move = 0;
            bool confirm = false, back = false;
            if (kb != null)
            {
                if (kb.leftArrowKey.wasPressedThisFrame || kb.aKey.wasPressedThisFrame) move = -1;
                if (kb.rightArrowKey.wasPressedThisFrame || kb.dKey.wasPressedThisFrame) move = 1;
                confirm = kb.enterKey.wasPressedThisFrame || kb.spaceKey.wasPressedThisFrame;
                back = kb.backspaceKey.wasPressedThisFrame;
            }
            if (pad != null)
            {
                if (pad.dpad.left.wasPressedThisFrame) move = -1;
                if (pad.dpad.right.wasPressedThisFrame) move = 1;
                float x = pad.leftStick.x.ReadValue();
                if (Mathf.Abs(x) < 0.3f) _stickHeld = false;
                else if (!_stickHeld && Mathf.Abs(x) > 0.6f) { _stickHeld = true; move = x > 0f ? 1 : -1; }
                confirm |= pad.buttonSouth.wasPressedThisFrame;
                back |= pad.buttonEast.wasPressedThisFrame;
            }
            _cursor = Mathf.Clamp(_cursor + move, 0, CabinWallet.Catalog.Length - 1);
            if (confirm) Choose(_cursor);
            if (back) Close();
        }

        void OnGUI()
        {
            if (!IsOpen) return;
            GUI.depth = -20;
            float s = Screen.height / 1080f;
            if (_title == null)
            {
                _title = new GUIStyle(GUI.skin.label) { alignment = TextAnchor.MiddleCenter, fontStyle = FontStyle.Bold };
                _text = new GUIStyle(GUI.skin.label) { alignment = TextAnchor.MiddleCenter, wordWrap = true };
            }
            _title.fontSize = Mathf.RoundToInt(48 * s);
            _text.fontSize = Mathf.RoundToInt(26 * s);

            Fill(new Rect(0, 0, Screen.width, Screen.height), new Color(0.03f, 0.04f, 0.08f, 0.96f));
            GUI.Label(new Rect(0, 150 * s, Screen.width, 80 * s), "ENFEITES DA CABINE", _title);
            GUI.Label(new Rect(0, 240 * s, Screen.width, 50 * s), "Seus pontos: " + _wallet.Points.ToString("N0"), _text);

            var items = CabinWallet.Catalog;
            float w = Mathf.Min(320 * s, Screen.width / (items.Length + 0.6f)), gap = 16 * s;
            float x0 = (Screen.width - (items.Length * w + (items.Length - 1) * gap)) / 2f;
            for (int i = 0; i < items.Length; i++)
            {
                var card = new Rect(x0 + i * (w + gap), 340 * s, w, 330 * s);
                if (i == _cursor) Fill(new Rect(card.x - 5 * s, card.y - 5 * s, card.width + 10 * s, card.height + 10 * s), new Color(1f, 0.72f, 0.25f));
                Fill(card, new Color(0.10f, 0.13f, 0.20f, 1f));
                GUI.Label(new Rect(card.x + 8 * s, card.y + 20 * s, card.width - 16 * s, 90 * s), items[i].Name, _text);
                GUI.Label(new Rect(card.x + 8 * s, card.y + 120 * s, card.width - 16 * s, 90 * s), items[i].Detail, _text);
                string status = _wallet.IsEquipped(items[i].Id) ? "EM USO" : _wallet.Owns(items[i].Id) ? "Guardado" : items[i].Price.ToString("N0") + " pontos";
                GUI.Label(new Rect(card.x, card.yMax - 70 * s, card.width, 50 * s), status, _text);
                if (GUI.Button(card, GUIContent.none, GUIStyle.none)) { _cursor = i; Choose(i); }
            }
            GUI.Label(new Rect(0, 710 * s, Screen.width, 50 * s), "Enter ou X: comprar / colocar / tirar  ·  Backspace ou bolinha: voltar", _text);
            if (GUI.Button(new Rect(Screen.width / 2f - 150 * s, 780 * s, 300 * s, 70 * s), "Voltar")) Close();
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
