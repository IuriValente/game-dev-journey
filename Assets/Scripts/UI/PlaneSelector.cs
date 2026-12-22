using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;
using Aviao.Flight;
using Aviao.Voxels;

namespace Aviao.UI
{
    /// <summary>
    /// Menu de escolha do aviao. Abre ao iniciar o jogo e com a tecla M (ou Share no controle).
    /// Troca o MODELO em voxel e a FICHA DE VOO (cada aviao com a sua fisica, ver AircraftCatalog).
    /// Roda antes dos outros scripts para o modelo escolhido ja estar montado quando eles comecam.
    /// </summary>
    [DefaultExecutionOrder(-100)]
    public class PlaneSelector : MonoBehaviour
    {
        const string PrefKey = "aviao.modelo";

        static readonly string[] Names = Aviao.Data.AircraftCatalog.DisplayNames;
        static readonly string[] Details = { "Asa baixa, trem fixo, 4 lugares", "Asa alta, trem fixo, manso e estável", "Turboélice de treinamento, trem retrátil, rápido e ágil" };
        static string[] _numbers;

        /// <summary>Linha com os numeros da ficha (estol e planeio no peso do jogo), para o jogador saber o que esperar.</summary>
        static string Numbers(int i)
        {
            if (_numbers == null)
            {
                _numbers = new string[Names.Length];
                for (int k = 0; k < Names.Length; k++)
                {
                    var s = Aviao.Data.AircraftCatalog.Create(k);
                    _numbers[k] = "Estol " + Mathf.RoundToInt(s.StallSpeedKmh) + " km/h · Planeio " + Mathf.RoundToInt(s.bestGlideSpeedKmh) + " km/h";
                }
            }
            return _numbers[i];
        }

        static bool _askedThisSession;

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        static void ResetSession() { _askedThisSession = false; }

        public bool IsOpen { get; private set; }
        public int Current { get; private set; }
        int _cursor;
        bool _stickHeld;
        GUIStyle _title, _name, _detail;
        CabinShop _shop;
        PauseMenu _pause;

        void Awake()
        {
            _shop = gameObject.AddComponent<CabinShop>();
            _pause = gameObject.AddComponent<PauseMenu>();
            gameObject.AddComponent<Aviao.Gameplay.SceneryExtras>(); // antes do ProximityColliders.Start
            var aircraft = FindAnyObjectByType<AircraftController>();
            Current = Mathf.Clamp(PlayerPrefs.GetInt(PrefKey, 0), 0, Names.Length - 1);
            if (aircraft == null) return;
            Mount(aircraft.transform, Current);
            // Fisica propria de cada aviao: aplicada DEPOIS de montar as pecas (a inercia e fixada aqui)
            // e ANTES dos Awake/Start dos outros scripts (este roda primeiro: DefaultExecutionOrder -100).
            aircraft.ApplySpecs(Aviao.Data.AircraftCatalog.Create(Current), Names[Current]);
            if (aircraft.GetComponent<Aviao.Gameplay.ProximityColliders>() == null)
                aircraft.gameObject.AddComponent<Aviao.Gameplay.ProximityColliders>();
            if (aircraft.GetComponent<Aviao.Audio.AircraftAudio>() == null)
                aircraft.gameObject.AddComponent<Aviao.Audio.AircraftAudio>();
        }

        void Start()
        {
            if (!_askedThisSession) Open();
        }

        /// <summary>Troca as pecas do aviao pelo modelo escolhido (0 = Guarani, 1 = asa alta, 2 = Carcara).</summary>
        public static void Mount(Transform aircraft, int model)
        {
            for (int i = aircraft.childCount - 1; i >= 0; i--)
            {
                Transform child = aircraft.GetChild(i);
                if (System.Array.IndexOf(PlaneParts.AllNames, child.name) >= 0 || child.name == "Cockpit")
                    DestroyImmediate(child.gameObject);
            }

            if (model == 0) { GuaraniModelFactory.Build(aircraft); return; }
            if (model == 2) { GuaraniModelFactory.BuildCarcara(aircraft); return; }

            PlaneParts parts = PlaneModelFactory.Build(aircraft);
            var info = aircraft.GetComponent<VoxelPlaneInfo>();
            if (info == null) info = aircraft.gameObject.AddComponent<VoxelPlaneInfo>();
            info.DisplayName = parts.DisplayName;
            info.VoxelSizeM = parts.VoxelSizeM;
            info.GroundOffsetM = parts.GroundOffsetM;
        }

        /// <summary>Recomeca a fase e mostra o menu principal (escolha do aviao).</summary>
        public static void ReturnToMenu()
        {
            _askedThisSession = false;
            Time.timeScale = 1f;
            SceneManager.LoadScene(SceneManager.GetActiveScene().name);
        }

        public void Open()
        {
            IsOpen = true;
            _cursor = Current;
            Time.timeScale = 0f;
        }

        /// <summary>Confirma a escolha. Se mudou de aviao, a fase recomeca com o novo.</summary>
        public void Choose(int model)
        {
            _askedThisSession = true;
            IsOpen = false;
            Time.timeScale = 1f;
            if (model == Current) return;
            PlayerPrefs.SetInt(PrefKey, model);
            PlayerPrefs.Save();
            SceneManager.LoadScene(SceneManager.GetActiveScene().name);
        }

        void OnDisable()
        {
            if (IsOpen) Time.timeScale = 1f;
        }

        void Update()
        {
            var kb = Keyboard.current;
            var pad = Gamepad.current;

            if (_pause.IsOpen) return;
            if (!IsOpen)
            {
                if ((kb != null && kb.mKey.wasPressedThisFrame) || (pad != null && pad.selectButton.wasPressedThisFrame))
                    Open();
                return;
            }

            if (_shop.IsOpen) return;
            if ((kb != null && kb.iKey.wasPressedThisFrame) || (pad != null && pad.buttonEast.wasPressedThisFrame))
            {
                _shop.Open();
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
            _cursor = Mathf.Clamp(_cursor + move, 0, Names.Length - 1);

            bool confirm = (kb != null && (kb.enterKey.wasPressedThisFrame || kb.spaceKey.wasPressedThisFrame))
                           || (pad != null && pad.buttonSouth.wasPressedThisFrame);
            if (confirm) Choose(_cursor);
        }

        void OnGUI()
        {
            if (!IsOpen || _shop.IsOpen || _pause.IsOpen) return;
            GUI.depth = -10; // por cima do HUD
            float s = Screen.height / 1080f;
            if (_title == null)
            {
                _title = new GUIStyle(GUI.skin.label) { alignment = TextAnchor.MiddleCenter, fontStyle = FontStyle.Bold };
                _name = new GUIStyle(_title);
                _detail = new GUIStyle(GUI.skin.label) { alignment = TextAnchor.MiddleCenter, wordWrap = true };
            }
            _title.fontSize = Mathf.RoundToInt(60 * s);
            _name.fontSize = Mathf.RoundToInt(38 * s);
            _detail.fontSize = Mathf.RoundToInt(26 * s);

            Fill(new Rect(0, 0, Screen.width, Screen.height), new Color(0.03f, 0.04f, 0.08f, 0.72f));
            GUI.Label(new Rect(0, 190 * s, Screen.width, 90 * s), "ESCOLHA O AVIÃO", _title);

            float w = 520 * s, h = 300 * s, gap = 40 * s;
            float x0 = (Screen.width - (Names.Length * w + (Names.Length - 1) * gap)) / 2f;
            for (int i = 0; i < Names.Length; i++)
            {
                var card = new Rect(x0 + i * (w + gap), 370 * s, w, h);
                if (card.Contains(Event.current.mousePosition) && Event.current.type == EventType.MouseMove) _cursor = i;
                bool selected = i == _cursor;
                if (selected) Fill(new Rect(card.x - 6 * s, card.y - 6 * s, card.width + 12 * s, card.height + 12 * s), new Color(1f, 0.72f, 0.25f));
                Fill(card, new Color(0.10f, 0.13f, 0.20f, 1f));
                GUI.Label(new Rect(card.x, card.y + 60 * s, card.width, 60 * s), Names[i], _name);
                GUI.Label(new Rect(card.x + 30 * s, card.y + 125 * s, card.width - 60 * s, 80 * s), Details[i], _detail);
                GUI.Label(new Rect(card.x + 20 * s, card.y + 195 * s, card.width - 40 * s, 40 * s), Numbers(i), _detail);
                if (i == Current) GUI.Label(new Rect(card.x, card.yMax - 60 * s, card.width, 40 * s), "em uso", _detail);
                if (GUI.Button(card, GUIContent.none, GUIStyle.none)) Choose(i);
            }

            GUI.Label(new Rect(0, 730 * s, Screen.width, 50 * s), "Setas ou direcional para escolher · Enter ou X para confirmar · clique também vale", _detail);
            GUI.Label(new Rect(0, 780 * s, Screen.width, 50 * s), "Durante o jogo, M ou Share abre este menu", _detail);
            if (GUI.Button(new Rect(Screen.width / 2f - 260 * s, 860 * s, 520 * s, 70 * s), "Enfeites da cabine (I ou bolinha)")) _shop.Open();
            if (GUI.Button(new Rect(Screen.width / 2f - 260 * s, 945 * s, 520 * s, 70 * s), "Como jogar (controles)")) _pause.ShowControls();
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
