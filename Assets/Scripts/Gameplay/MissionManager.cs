using System;
using System.IO;
using UnityEngine;
using UnityEngine.SceneManagement;
using Aviao.Damage;
using Aviao.Data;
using Aviao.Flow;
using Aviao.Save;
using Aviao.Flight;
using Aviao.Input;
using Aviao.Phases;
using Aviao.Scoring;

namespace Aviao.Gameplay
{
    public enum MissionState { Flying, Landed, Failed }

    /// <summary>
    /// Regras da fase: falha, deteccao de pouso, pista, manobras bruscas e nota.
    /// Tudo vem de arquivos de dados (MissionDefinition e ScoringConfig). Se nada for ligado
    /// no Inspector, usa os valores padrao do protótipo (pista |x| &lt;= 15 e -600 &lt;= z &lt;= 600).
    /// </summary>
    public class MissionManager : MonoBehaviour
    {
        // Valores padrao da pista (a fase pode mudar pelo MissionDefinition).
        public const float RunwayHalfWidth = 15f;
        public const float RunwayStartZ = -600f;
        public const float RunwayEndZ = 600f;
        public const float LittleRunwayThreshold = 150f;

        [SerializeField] AircraftController aircraft;
        [SerializeField] DamageSystem damage;
        [Tooltip("Dados da fase. Vazio = valores padrao (falha de motor).")]
        [SerializeField] MissionDefinition mission;
        [Tooltip("Dados da pontuacao. Vazio = valores padrao.")]
        [SerializeField] ScoringConfig scoring;

        MissionDefinition _ownedMission; // criada em memoria quando nenhuma foi ligada
        RunwaySpec _runway;
        LandingTolerances _landing;
        FailureScheduler _failures;
        SaveService _save;
        Rigidbody _body;
        FlightInput _input;
        float _stoppedFor;
        bool _touched, _landingJudged, _sidePenalized, _overrunPenalized;

        public MissionState State { get; private set; } = MissionState.Flying;
        public ScoreSystem Score { get; private set; } = new ScoreSystem();
        /// <summary>Estado do jogo (Voando / Resultado nesta cena).</summary>
        public GameFlow Flow { get; private set; } = new GameFlow(GameState.Flying);
        /// <summary>Dados da fase em uso.</summary>
        public MissionDefinition Mission { get { return mission; } }
        /// <summary>Verdadeiro se a ultima nota foi um novo recorde salvo.</summary>
        public bool NewRecord { get; private set; }
        /// <summary>Melhor nota ja salva para esta fase (0 se nunca jogou).</summary>
        public int SavedBestScore { get; private set; }
        public float ElapsedTime { get; private set; }
        public string FailReason { get; private set; } = "";
        /// <summary>Desfecho do voo (vale depois que a fase termina).</summary>
        public LandingOutcome Outcome { get; private set; } = LandingOutcome.Failed;
        /// <summary>Verdadeiro se existe uma proxima fase ja liberada depois deste pouso.</summary>
        public bool CanAdvance { get { return _save != null && FaseDirector.Current != null && State == MissionState.Landed
            && ProgressRules.CanAdvance(_save.Data, FaseDirector.Index, FaseDirector.All.Length, Outcome); } }
        public float LastTouchdownSinkRate { get; private set; }
        /// <summary>Pista desta fase (comeco, fim e meia largura), para a tela.</summary>
        public float RunwayStartZM { get { return _runway == null ? RunwayStartZ : _runway.startZ; } }
        public float RunwayEndZM { get { return _runway == null ? RunwayEndZ : _runway.endZ; } }
        /// <summary>O ponto esta sobre o campo alternativo da fase? Devolve tambem quanto dele resta.</summary>
        public bool OnAlternate(Vector3 position, out float remainingM)
        {
            remainingM = 0f;
            if (mission == null || mission.alternate == null || !mission.alternate.Contains(position.x, position.z)) return false;
            remainingM = mission.alternate.endZ - position.z;
            return true;
        }

        public float RunwayHalfWidthM { get { return _runway == null ? RunwayHalfWidth : _runway.halfWidth; } }

        /// <summary>Metros de pista restantes a frente do aviao (fim da pista - z, minimo 0).</summary>
        public float RunwayRemainingM { get { return aircraft == null || _runway == null ? 0f : _runway.RemainingFrom(aircraft.transform.position.z); } }

        public event Action<MissionState> OnMissionEnded;

        void Awake()
        {
            if (aircraft == null) aircraft = GetComponent<AircraftController>();
            if (aircraft == null) aircraft = FindAnyObjectByType<AircraftController>();
            if (damage == null && aircraft != null) damage = aircraft.GetComponent<DamageSystem>();
            if (aircraft != null) _input = aircraft.GetComponent<FlightInput>();
            if (aircraft != null) _body = aircraft.GetComponent<Rigidbody>();

            FaseConfig fase = FaseDirector.Current;
            if (fase != null) { _ownedMission = fase.ToMission(); mission = _ownedMission; FaseDirector.ApplyScene(fase); }
            if (mission == null) { _ownedMission = MissionDefinition.CreateDefault(); mission = _ownedMission; }
            mission.Sanitize(); // garante pista/tolerancias/falha validas (padroes nao mudam)
            _runway = mission.runway;
            _landing = mission.landing;
            _failures = new FailureScheduler(mission.failure);
            Score = scoring != null ? new ScoreSystem(scoring) : new ScoreSystem();
            if (aircraft != null && mission.aircraft != null) aircraft.ApplyDefinition(mission.aircraft);

            _save = new SaveService(new DiskFileStore(), Path.Combine(Application.persistentDataPath, "save.json"));
            _save.Load();
            if (_save.LastLoadSource == LoadSource.Backup)
                Debug.LogWarning("[Aviao] Save principal estava corrompido; progresso recuperado da copia de seguranca.");
            var rec = _save.Data.Find(mission.missionId);
            SavedBestScore = rec != null ? rec.bestScore : 0;
        }

        void OnDestroy()
        {
            if (_ownedMission != null) Destroy(_ownedMission);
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
            {
                // Nunca comeca abaixo da velocidade de trimagem do aviao escolhido (o Carcara estolaria a 140 km/h).
                float startKmh = Mathf.Max(mission.startSpeedKmh, AeroMath.MsToKmh(aircraft.Specs.TrimSpeedMs));
                if (FaseDirector.Current != null) FaseDirector.ApplyWind(aircraft.WindSettings); // antes de somar o vento a velocidade
                aircraft.SetInitialState(mission.startPosition, mission.StartRotation, startKmh, mission.startThrottle);
            }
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

            FailureType failure;
            if (_failures.TryTrigger(ElapsedTime, out failure)) ApplyFailure(failure);

            if (damage != null) Score.ApplyPenalty(PenaltyType.Damage, damage.DamagePercent);

            Vector3 pos = aircraft.transform.position;
            if (pos.y < -30f) { Fail("Caiu fora do mapa"); return; }

            bool grounded = aircraft.IsGrounded;
            if (grounded) _touched = true;

            // Manobra brusca (so no ar)
            if (!grounded && ElapsedTime > 2f && aircraft.AirspeedKmh > 54f)
            {
                var rb = _body;
                float bank = Vector3.Angle(aircraft.transform.up, Vector3.up);
                Vector3 wLocal = aircraft.transform.InverseTransformDirection(rb.angularVelocity);
                float turn = new Vector2(wLocal.x, wLocal.y).magnitude;
                if (bank > _landing.maxBankDeg || turn > _landing.harshTurnRate)
                    Score.ApplyPenalty(PenaltyType.HarshManeuver);
            }

            if (grounded && !mission.alternate.Contains(pos.x, pos.z))
            {
                if (!_sidePenalized && Mathf.Abs(pos.x) > _runway.halfWidth)
                {
                    _sidePenalized = true;
                    Score.ApplyPenalty(PenaltyType.LeftRunwaySide);
                }
                if (!_overrunPenalized && pos.z > _runway.endZ)
                {
                    _overrunPenalized = true;
                    Score.ApplyPenalty(PenaltyType.RunwayOverrun);
                }
            }

            // Parou?
            var body = _body;
            if (_touched && grounded && body.linearVelocity.magnitude < _landing.stoppedSpeed)
            {
                _stoppedFor += dt;
                if (_stoppedFor >= _landing.stoppedTime) FinishLanded(pos);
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

            if (sinkRate > _landing.destroyLandingSink)
            {
                if (damage != null) damage.DestroyAircraft();
                else Fail("Impacto destruiu a aeronave");
            }
            else if (sinkRate > _landing.veryHardLandingSink) Score.ApplyPenalty(PenaltyType.VeryHardLanding);
            else if (sinkRate > _landing.hardLandingSink) Score.ApplyPenalty(PenaltyType.HardLanding);
            CheckGear(sinkRate);
        }

        /// <summary>Toque torto, ou rapido no mato, quebra uma roda (TouchdownRules).</summary>
        void CheckGear(float sinkRate)
        {
            if (damage == null || damage.IsDestroyed || _body == null) return;
            Transform t = aircraft.transform;
            Vector3 v = _body.linearVelocity;
            Vector3 flat = new Vector3(v.x, 0f, v.z);
            float drift = Vector3.Dot(flat, t.right);
            float bank = Mathf.Asin(Mathf.Clamp(t.right.y, -1f, 1f)) * Mathf.Rad2Deg; // + = asa direita no alto
            string part = TouchdownRules.BrokenGear(sinkRate, flat.magnitude, bank, drift, _runway.Contains(t.position.x, t.position.z),
                                                    aircraft.Specs.StallSpeedMs);
            if (part != null) damage.DetachPart(part);
        }

        void OnDestroyed()
        {
            Fail("Aeronave destruida");
        }

        void FinishLanded(Vector3 pos)
        {
            bool onRunway = _runway.Contains(pos.x, pos.z);
            if (onRunway && _runway.endZ - pos.z < _runway.littleRunwayThreshold)
                Score.ApplyPenalty(PenaltyType.LittleRunwayLeft);
            if (!onRunway) Score.ApplyPenalty(mission.alternate.Contains(pos.x, pos.z) ? PenaltyType.AlternateArea : PenaltyType.OffRunway);
            if (damage != null) Score.ApplyPenalty(PenaltyType.Damage, damage.DamagePercent);
            State = MissionState.Landed;
            EndMission();
            var h = OnMissionEnded;
            if (h != null) h(State);
        }

        void Fail(string reason)
        {
            if (State != MissionState.Flying) return;
            FailReason = reason;
            Score.FailMission();
            State = MissionState.Failed;
            EndMission();
            var h = OnMissionEnded;
            if (h != null) h(State);
        }

        /// <summary>Aplica a falha da fase ao aviao.</summary>
        void ApplyFailure(FailureType type)
        {
            switch (type)
            {
                case FailureType.EngineFailure:
                    if (!aircraft.EngineFailed) aircraft.FailEngine();
                    break;
                // BirdStrike: sera implementado na fase 2 (Sprint 3).
            }
        }

        /// <summary>
        /// Fim da fase: vai para Resultado e salva a melhor nota (so se for melhor).
        /// So pouso conta: queda tem nota 0 e nao pode virar "novo recorde" na primeira tentativa.
        /// </summary>
        void EndMission()
        {
            Flow.Finish();
            NewRecord = false;
            Outcome = OutcomeRules.Classify(State == MissionState.Landed, damage != null ? damage.DamagePercent : 0f, Score.History);
            if (_save == null || State != MissionState.Landed) return;
            _save.Load(); // o progresso pode ter sido apagado no menu durante este voo
            FaseConfig fase = FaseDirector.Current;
            if (fase == null) NewRecord = _save.RecordResult(mission.missionId, Score.Score, Score.Stars);
            else
            {
                NewRecord = Score.Score > SavedBestScore;
                if (ProgressRules.Register(_save.Data, fase.id, FaseDirector.Index, FaseDirector.All.Length,
                                           Outcome, Score.Score, Score.Stars, fase.passScore))
                    _save.Save();
            }
            if (!string.IsNullOrEmpty(_save.LastSaveError))
                Debug.LogWarning("[Aviao] Nao foi possivel gravar o recorde no disco (" + _save.LastSaveError + ").");
        }
    }
}
