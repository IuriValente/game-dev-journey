using System.Collections.Generic;
using UnityEngine;
using Aviao.Data;

namespace Aviao.Scoring
{
    /// <summary>
    /// Nota da missao: comeca em 10.000 e so diminui. C# puro, sem cena.
    /// Os valores vem de um <see cref="ScoringRules"/> (ou do <see cref="ScoringConfig"/> ligado no Inspector);
    /// sem argumento usa os valores padrao do protótipo.
    /// </summary>
    public class ScoreSystem
    {
        public const int MaxScore = 10000;
        public const int MaxDamagePenalty = 5000;
        public const int HarshManeuverPoints = 100;
        public const int HardLandingPoints = 500;
        public const int VeryHardLandingPoints = 1500;
        public const int LittleRunwayLeftPoints = 500;
        public const int RunwayOverrunPoints = 2000;
        public const int LeftRunwaySidePoints = 1000;
        public const float HarshManeuverInterval = 2f;
        public const int ThreeStars = 9000, TwoStars = 7000, OneStar = 5000;

        readonly ScoringRules _rules;
        readonly List<PenaltyRecord> _history = new List<PenaltyRecord>();
        int _score;
        int _damagePenaltyApplied;
        float _lastHarshTime = float.NegativeInfinity;

        /// <summary>Usa os valores padrao (os mesmos das constantes acima).</summary>
        public ScoreSystem() : this(new ScoringRules()) { }

        /// <summary>Usa as regras de um arquivo de dados (null = padrao).</summary>
        public ScoreSystem(ScoringConfig config) : this(config != null ? config.rules : null) { }

        /// <summary>Usa regras customizadas (null = padrao).</summary>
        public ScoreSystem(ScoringRules rules)
        {
            _rules = rules ?? new ScoringRules();
            _rules.Sanitize(); // valores validos (como os padroes) nao mudam
            _score = _rules.startScore;
        }

        /// <summary>Regras em uso.</summary>
        public ScoringRules Rules { get { return _rules; } }

        /// <summary>Estrelas para uma nota (usa as faixas das regras). Falha = 0 deve ser tratado por quem chama.</summary>
        public static int StarsFor(int score, ScoringRules rules)
        {
            if (rules == null) rules = new ScoringRules();
            if (score >= rules.threeStars) return 3;
            if (score >= rules.twoStars) return 2;
            if (score >= rules.oneStar) return 1;
            return 0;
        }

        public List<PenaltyRecord> History { get { return _history; } }
        public bool MissionFailed { get; private set; }
        /// <summary>Relogio interno (s), avancado por Advance().</summary>
        public float Clock { get; private set; }

        public int Score { get { return MissionFailed ? 0 : _score; } }

        public int Stars
        {
            get
            {
                if (MissionFailed) return 0;
                return StarsFor(Score, _rules);
            }
        }

        public void Advance(float deltaTime)
        {
            if (deltaTime > 0f) Clock += deltaTime;
        }

        /// <summary>
        /// Aplica uma penalidade. Damage: valor = dano em % (0..100), proporcional ate -5.000 no total
        /// (so desconta o que passou do ja descontado). Retorna true se algo foi descontado.
        /// </summary>
        public bool ApplyPenalty(PenaltyType tipo, float valor = 0f)
        {
            if (MissionFailed) return false;
            int points;
            switch (tipo)
            {
                case PenaltyType.Damage:
                    int target = Mathf.RoundToInt(Mathf.Clamp(valor, 0f, 100f) / 100f * _rules.maxDamagePenalty);
                    points = target - _damagePenaltyApplied;
                    if (points <= 0) return false;
                    _damagePenaltyApplied = target;
                    break;
                case PenaltyType.HarshManeuver:
                    if (Clock - _lastHarshTime < _rules.harshManeuverInterval) return false;
                    _lastHarshTime = Clock;
                    points = _rules.harshManeuverPoints;
                    break;
                case PenaltyType.HardLanding: points = _rules.hardLandingPoints; break;
                case PenaltyType.VeryHardLanding: points = _rules.veryHardLandingPoints; break;
                case PenaltyType.LittleRunwayLeft: points = _rules.littleRunwayLeftPoints; break;
                case PenaltyType.RunwayOverrun: points = _rules.runwayOverrunPoints; break;
                case PenaltyType.LeftRunwaySide: points = _rules.leftRunwaySidePoints; break;
                case PenaltyType.OffRunway: points = _rules.offRunwayPoints; break;
                case PenaltyType.AlternateArea: points = _rules.alternateAreaPoints; break;
                default: return false;
            }
            int before = _score;
            _score = Mathf.Max(0, _score - points);
            _history.Add(new PenaltyRecord(tipo, before - _score, Clock, valor, Describe(tipo, valor)));
            return true;
        }

        /// <summary>Missao falhou: a nota zera.</summary>
        public void FailMission()
        {
            MissionFailed = true;
        }

        public static string Describe(PenaltyType tipo, float valor = 0f)
        {
            switch (tipo)
            {
                case PenaltyType.Damage: return "Danos na aeronave (" + Mathf.RoundToInt(valor) + "%)";
                case PenaltyType.HarshManeuver: return "Manobra brusca";
                case PenaltyType.HardLanding: return "Pouso forte";
                case PenaltyType.VeryHardLanding: return "Pouso muito forte";
                case PenaltyType.LittleRunwayLeft: return "Pouca pista restante";
                case PenaltyType.RunwayOverrun: return "Passou do fim da pista";
                case PenaltyType.LeftRunwaySide: return "Saiu pela lateral da pista";
                case PenaltyType.OffRunway: return "Pousou fora da pista";
                case PenaltyType.AlternateArea: return "Pousou na área alternativa";
                default: return tipo.ToString();
            }
        }
    }
}
