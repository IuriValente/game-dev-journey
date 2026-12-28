using System;
using UnityEngine;
using UnityEngine.InputSystem;

namespace Aviao.Input
{
    /// <summary>
    /// Le teclado e controle (DualShock 4 = Gamepad) usando acoes criadas em codigo.
    /// Convencoes: Pitch +1 = puxar (nariz sobe); Roll +1 = asa direita desce (curva a direita);
    /// Yaw +1 = leme a direita; ThrottleDelta +1 = aumentar potencia.
    /// </summary>
    public class FlightInput : MonoBehaviour
    {
        public const float DeadZone = 0.15f;

        InputAction _pitch, _roll, _yaw, _throttle, _brake, _gear, _camera, _restart, _airbrake, _flapDown, _flapUp;
        InputAction[] _all;

        public event Action GearToggled;
        /// <summary>Freio aereo: cada toque alterna aberto/fechado (F / L1).</summary>
        public event Action AirbrakeToggled;
        /// <summary>Flaps, um estagio por toque: baixar (X / direcional para baixo) e recolher (Z / para cima).</summary>
        public event Action FlapExtendPressed;
        public event Action FlapRetractPressed;
        public event Action RestartPressed;
        public event Action CameraTogglePressed;

        public string ActiveDevice { get; private set; } = "Teclado";

        public float Pitch => Read(_pitch);
        public float Roll => Read(_roll);
        public float Yaw => Read(_yaw);
        public float ThrottleDelta => Read(_throttle);
        public bool BrakeHeld => _brake != null && _brake.IsPressed();

        static float Dead(float v)
        {
            float a = Mathf.Abs(v);
            if (a < DeadZone) return 0f;
            return Mathf.Sign(v) * Mathf.Clamp01((a - DeadZone) / (1f - DeadZone));
        }

        static float Read(InputAction a) => a == null ? 0f : Dead(a.ReadValue<float>());

        static InputAction Axis(string name, string kNeg, string kPos, string gNeg, string gPos)
        {
            var a = new InputAction(name, InputActionType.Value);
            a.AddCompositeBinding("1DAxis").With("Negative", kNeg).With("Positive", kPos);
            a.AddCompositeBinding("1DAxis").With("Negative", gNeg).With("Positive", gPos);
            return a;
        }

        static InputAction Button(string name, string key, string pad)
        {
            var a = new InputAction(name, InputActionType.Button);
            a.AddBinding(key);
            a.AddBinding(pad);
            return a;
        }

        void OnEnable()
        {
            // O DualShock 4 via Bluetooth manda muitos eventos por segundo; o limite padrão
            // do Input System descarta eventos e mostra erro no Console. Aumentamos o limite.
            if (InputSystem.settings.maxEventBytesPerUpdate > 0 && InputSystem.settings.maxEventBytesPerUpdate < 20 * 1024 * 1024)
                InputSystem.settings.maxEventBytesPerUpdate = 20 * 1024 * 1024;

            // Controle continua funcionando quando outra janela tem o foco (ex.: gravador de tela
            // do Windows). Sem isso, o Input System ignora o gamepad quando a Unity perde o foco.
            Application.runInBackground = true;
            InputSystem.settings.backgroundBehavior = InputSettings.BackgroundBehavior.IgnoreFocus;
#if UNITY_EDITOR
            InputSystem.settings.editorInputBehaviorInPlayMode =
                InputSettings.EditorInputBehaviorInPlayMode.AllDeviceInputAlwaysGoesToGameView;
#endif

            // W = nariz para baixo (empurra), S = puxa. Analogico: cima empurra, baixo puxa.
            _pitch = Axis("Pitch", "<Keyboard>/w", "<Keyboard>/s", "<Gamepad>/leftStick/up", "<Gamepad>/leftStick/down");
            _roll = Axis("Roll", "<Keyboard>/a", "<Keyboard>/d", "<Gamepad>/leftStick/left", "<Gamepad>/leftStick/right");
            _yaw = Axis("Yaw", "<Keyboard>/q", "<Keyboard>/e", "<Gamepad>/leftTrigger", "<Gamepad>/rightTrigger");
            _throttle = Axis("Throttle", "<Keyboard>/ctrl", "<Keyboard>/shift", "<Gamepad>/rightStick/down", "<Gamepad>/rightStick/up");
            _brake = Button("Brake", "<Keyboard>/b", "<Gamepad>/buttonWest");
            _gear = Button("Gear", "<Keyboard>/g", "<Gamepad>/buttonNorth");
            _camera = Button("Camera", "<Keyboard>/c", "<Gamepad>/rightStickPress");
            // Options (start) no controle abre a pausa; na tela de resultado o PauseMenu reinicia.
            _restart = new InputAction("Restart", InputActionType.Button, "<Keyboard>/r");
            // Freio aereo: alterna (nao precisa segurar), porque no controle os dois polegares
            // e os gatilhos ja estao ocupados na aproximacao. F e L1 estavam livres.
            _airbrake = Button("Airbrake", "<Keyboard>/f", "<Gamepad>/leftShoulder");

            _flapDown = Button("FlapDown", "<Keyboard>/x", "<Gamepad>/dpad/down");
            _flapUp = Button("FlapUp", "<Keyboard>/z", "<Gamepad>/dpad/up");

            _gear.performed += OnGear;
            _flapDown.performed += OnFlapDown;
            _flapUp.performed += OnFlapUp;
            _camera.performed += OnCamera;
            _restart.performed += OnRestart;
            _airbrake.performed += OnAirbrake;

            _all = new[] { _pitch, _roll, _yaw, _throttle, _brake, _gear, _camera, _restart, _airbrake, _flapDown, _flapUp };
            foreach (var a in _all) a.Enable();

            InputSystem.onActionChange += OnActionChange;
        }

        void OnDisable()
        {
            InputSystem.onActionChange -= OnActionChange;
            if (_all == null) return;
            _gear.performed -= OnGear;
            _flapDown.performed -= OnFlapDown;
            _flapUp.performed -= OnFlapUp;
            _camera.performed -= OnCamera;
            _restart.performed -= OnRestart;
            _airbrake.performed -= OnAirbrake;
            foreach (var a in _all) { a.Disable(); a.Dispose(); }
            _all = null;
            _pitch = _roll = _yaw = _throttle = _brake = _gear = _camera = _restart = _airbrake = _flapDown = _flapUp = null;
        }

        void OnGear(InputAction.CallbackContext c) { if (Time.timeScale > 0f) GearToggled?.Invoke(); } // parado em menus
        void OnCamera(InputAction.CallbackContext c) { if (Time.timeScale > 0f) CameraTogglePressed?.Invoke(); } // parado em menus
        void OnRestart(InputAction.CallbackContext c) { if (Time.timeScale > 0f) RestartPressed?.Invoke(); } // parado em menus
        void OnAirbrake(InputAction.CallbackContext c) { if (Time.timeScale > 0f) AirbrakeToggled?.Invoke(); } // parado em menus

        void OnFlapDown(InputAction.CallbackContext c) { if (Time.timeScale > 0f) FlapExtendPressed?.Invoke(); }
        void OnFlapUp(InputAction.CallbackContext c) { if (Time.timeScale > 0f) FlapRetractPressed?.Invoke(); }

        void OnActionChange(object obj, InputActionChange change)
        {
            if (change != InputActionChange.ActionPerformed && change != InputActionChange.ActionStarted) return;
            if (!(obj is InputAction act) || _all == null || Array.IndexOf(_all, act) < 0) return;
            var dev = act.activeControl?.device;
            if (dev == null) return;
            if (dev is Gamepad) ActiveDevice = string.IsNullOrEmpty(dev.displayName) ? "Controle" : dev.displayName;
            else if (dev is Keyboard || dev is Mouse) ActiveDevice = "Teclado";
        }
    }
}
