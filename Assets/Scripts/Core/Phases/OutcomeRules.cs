using System.Collections.Generic;
using Aviao.Scoring;

namespace Aviao.Phases
{
    /// <summary>Como o voo terminou. A ordem importa: numero maior = desfecho melhor.</summary>
    public enum LandingOutcome
    {
        /// <summary>Queda ou aviao destruido.</summary>
        Failed = 0,
        /// <summary>Pousou, mas com toque forte ou alguma avaria.</summary>
        Rough = 1,
        /// <summary>Pousou sem toque forte e sem avarias.</summary>
        Safe = 2
    }

    /// <summary>Classifica o fim de um voo (C# puro).</summary>
    public static class OutcomeRules
    {
        /// <summary>Avaria (%) ate aqui ainda conta como zero.</summary>
        public const float DamageTolerancePercent = 0.5f;

        public static LandingOutcome Classify(bool landed, float damagePercent, IEnumerable<PenaltyRecord> penalties)
        {
            if (!landed) return LandingOutcome.Failed;
            if (damagePercent > DamageTolerancePercent) return LandingOutcome.Rough;
            if (penalties != null)
                foreach (var p in penalties)
                    if (p.Type == PenaltyType.HardLanding || p.Type == PenaltyType.VeryHardLanding)
                        return LandingOutcome.Rough;
            return LandingOutcome.Safe;
        }

        public static string Title(LandingOutcome outcome)
        {
            switch (outcome)
            {
                case LandingOutcome.Safe: return "POUSO SEGURO";
                case LandingOutcome.Rough: return "POUSO BRUSCO";
                default: return "MISSÃO FALHOU";
            }
        }
    }
}
