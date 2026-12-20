using System;
using UnityEngine;
using UnityEngine.SceneManagement;
using Aviao.Damage;
using Aviao.Flight;
using Aviao.Input;
using Aviao.Scoring;

namespace Aviao.Gameplay
{
    public enum MissionState { Flying, Landed, Failed }

    /// <summary>
    /// Regras da fase de teste: falha de motor, deteccao de pouso, pista, manobras bruscas e nota.
    /// Pista: |x| &lt;= 15 e -600 &lt;= z &lt;= 600.
    /// </summary>
    public class MissionManager : MonoBehaviour
    {
        public const float RunwayHalfWidth = 15f;
        public const float RunwayStartZ = -600f;
        public const float RunwayEndZ = 600f;
        public const float LittleRunwayThreshold = 150f;

        [SerializeField] AircraftController aircraft;
        [SerializeField] DamageSystem damage;
        [SerializeField] float engineFailTime = 10f;
        [SerializeField] float hardLandingSink = 3f;
        [SerializeField] float veryHardLandingSink = 5f;
        [SerializeField] float destroyLandingSink = 8f;
        [SerializeField] float maxBankDeg = 60f;
        [SerializeField] float harshTurnRate = 0.9f; // rad/s (arfagem+guinada)
        [SerializeField] float stoppedSpeed = 0.6f;
        [SerializeField] float stoppedTime = 2f;

        FlightInput _input;
        float _stoppedFor;
        bool _touched, _landingJudged, _sidePenalized, _overrunPenalized;

        public MissionState State { get; private set; } = MissionState.Flying;
        public ScoreSystem Score { get; private set; } = new ScoreSystem();
        public float ElapsedTime { get; private set; }
        public string FailReason { get; private set; } = "";
        public float LastTouchdownSinkRate { get; private set; }
        /// <summary>Metros de pista restantes a frente do aviao (600 - z, minimo 0).</summary>
        public float RunwayRemainingM { get { return aircraft == null ? 0f : Mathf.Max(0f, RunwayEndZ - aircraft.transform.position.z); } }

        public event Action<MissionState> OnMissionEnded;

        void Awake()
        {
            if (aircraft == null) aircraft = GetComponent<AircraftController>();
            if (aircraft == null) aircraft = FindAnyObjectByType<AircraftController>();
            if (damage == null && aircraft != null) damage = aircraft.GetComponent<DamageSystem>();
            if (aircraft != null) _input = aircraft.GetComponent<FlightInput>();
        }

        void OnEnable()
        {
            if (_input == null && aircraft != null) _input = aircraft.GetComponent<FlightInput>();
            if (_input != null) _input.RestartPressed += Restart;
            if (aircraft != null) aircraft.Touchdown += OnTouchdown;
            if (damage != null) damage.Destroyed += OnDestroyed;
        }

        void OnDisable()
        {
            if (_input != null) _input.RestartPressed -= Restart;
            if (aircraft != null) aircraft.Touchdown -= OnTouchdown;
            if (damage != null) damage.Destroyed -= OnDestroyed;
        }

        void Start()
        {
            if (aircraft != null)
                aircraft.SetInitialState(new Vector3(0f, 250f, -2600f), Quaternion.identity, 140f, 0.4f);
        }

        public void Restart()
        {
            Scene s = SceneManager.GetActiveScene();
            SceneManager.LoadScene(s.name);
        }

        void FixedUpdate()
        {
            if (State != MissionState.Flying || aircraft == null) return;
            float dt = Time.fixedDeltaTime;
            ElapsedTime += dt;
            Score.Advance(dt);

            if (!aircraft.EngineFailed && ElapsedTime >= engineFailTime) aircraft.FailEngine();

            if (damage != null) Score.ApplyPenalty(PenaltyType.Damage, damage.DamagePercent);

            Vector3 pos = aircraft.transform.position;
            if (pos.y < -30f) { Fail("Caiu fora do mapa"); return; }

            bool grounded = aircraft.IsGrounded;
            if (grounded) _touched = true;

            // Manobra brusca (so no ar)
            if (!grounded && ElapsedTime > 2f && aircraft.AirspeedKmh > 54f)
            {
                var rb = aircraft.GetComponent<Rigidbody>();
                float bank = Vector3.Angle(aircraft.transform.up, Vector3.up);
                Vector3 wLocal = aircraft.transform.InverseTransformDirection(rb.angularVelocity);
                float turn = new Vector2(wLocal.x, wLocal.y).magnitude;
                if (bank > maxBankDeg || turn > harshTurnRate)
                    Score.ApplyPenalty(PenaltyType.HarshManeuver);
            }

            if (grounded)
            {
                if (!_sidePenalized && Mathf.Abs(pos.x) > RunwayHalfWidth)
                {
                    _sidePenalized = true;
                    Score.ApplyPenalty(PenaltyType.LeftRunwaySide);
                }
                if (!_overrunPenalized && pos.z > RunwayEndZ)
                {
                    _overrunPenalized = true;
                    Score.ApplyPenalty(PenaltyType.RunwayOverrun);
                }
            }

            // Parou?
            var body = aircraft.GetComponent<Rigidbody>();
            if (_touched && grounded && body.linearVelocity.magnitude < stoppedSpeed)
            {
                _stoppedFor += dt;
                if (_stoppedFor >= stoppedTime) FinishLanded(pos);
            }
            else _stoppedFor = 0f;
        }

        void OnTouchdown(float sinkRate)
        {
            if (State != MissionState.Flying) return;
            _touched = true;
            if (_landingJudged) return;
            _landingJudged = true;
            LastTouchdownSinkRate = sinkRate;

            if (sinkRate > destroyLandingSink)
            {
                if (damage != null) damage.DestroyAircraft();
                else Fail("Impacto destruiu a aeronave");
            }
            else if (sinkRate > veryHardLandingSink) Score.ApplyPenalty(PenaltyType.VeryHardLanding);
            else if (sinkRate > hardLandingSink) Score.ApplyPenalty(PenaltyType.HardLanding);
        }

        void OnDestroyed()
        {
            Fail("Aeronave destruida");
        }

        void FinishLanded(Vector3 pos)
        {
            bool onRunway = Mathf.Abs(pos.x) <= RunwayHalfWidth && pos.z >= RunwayStartZ && pos.z <= RunwayEndZ;
            if (onRunway && RunwayEndZ - pos.z < LittleRunwayThreshold)
                Score.ApplyPenalty(PenaltyType.LittleRunwayLeft);
            if (damage != null) Score.ApplyPenalty(PenaltyType.Damage, damage.DamagePercent);
            State = MissionState.Landed;
            var h = OnMissionEnded;
            if (h != null) h(State);
        }

        void Fail(string reason)
        {
            if (State != MissionState.Flying) return;
            FailReason = reason;
            Score.FailMission();
            State = MissionState.Failed;
            var h = OnMissionEnded;
            if (h != null) h(State);
        }
    }
}
