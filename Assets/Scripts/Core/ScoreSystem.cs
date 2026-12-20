using System.Collections.Generic;
using UnityEngine;

namespace Aviao.Scoring
{
    /// <summary>Nota da missao: comeca em 10.000 e so diminui. C# puro, sem cena.</summary>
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

        readonly List<PenaltyRecord> _history = new List<PenaltyRecord>();
        int _score = MaxScore;
        int _damagePenaltyApplied;
        float _lastHarshTime = float.NegativeInfinity;

        public List<PenaltyRecord> History { get { return _history; } }
        public bool MissionFailed { get; private set; }
        /// <summary>Relogio interno (s), avancado por Advance().</summary>
        public float Clock { get; private set; }

        public int Score { get { return MissionFailed ? 0 : _score; } }

        public int Stars
        {
            get
            {
                int s = Score;
                if (MissionFailed) return 0;
                if (s >= ThreeStars) return 3;
                if (s >= TwoStars) return 2;
                if (s >= OneStar) return 1;
                return 0;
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
                    int target = Mathf.RoundToInt(Mathf.Clamp(valor, 0f, 100f) / 100f * MaxDamagePenalty);
                    points = target - _damagePenaltyApplied;
                    if (points <= 0) return false;
                    _damagePenaltyApplied = target;
                    break;
                case PenaltyType.HarshManeuver:
                    if (Clock - _lastHarshTime < HarshManeuverInterval) return false;
                    _lastHarshTime = Clock;
                    points = HarshManeuverPoints;
                    break;
                case PenaltyType.HardLanding: points = HardLandingPoints; break;
                case PenaltyType.VeryHardLanding: points = VeryHardLandingPoints; break;
                case PenaltyType.LittleRunwayLeft: points = LittleRunwayLeftPoints; break;
                case PenaltyType.RunwayOverrun: points = RunwayOverrunPoints; break;
                case PenaltyType.LeftRunwaySide: points = LeftRunwaySidePoints; break;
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
                default: return tipo.ToString();
            }
        }
    }
}
