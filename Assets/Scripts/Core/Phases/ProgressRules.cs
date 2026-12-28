using System;
using System.Collections.Generic;
using Aviao.Save;

namespace Aviao.Phases
{
    /// <summary>
    /// Progressao linear das fases (C# puro, sem cena). A fase 1 (indice 0) nasce liberada;
    /// cada fase libera so a seguinte, quando o voo termina em pouso com a nota da meta.
    /// </summary>
    public static class ProgressRules
    {
        public static bool IsUnlocked(SaveData data, int index)
        {
            return data != null && index >= 0 && index < Math.Max(1, data.unlockedPhases);
        }

        /// <summary>
        /// Guarda o resultado de um voo na fase <paramref name="index"/>. Fase travada ou voo com queda
        /// nao muda nada. Devolve true se algo mudou (precisa salvar).
        /// </summary>
        public static bool Register(SaveData data, string phaseId, int index, int phaseCount,
                                    LandingOutcome outcome, int score, int stars, int passScore)
        {
            if (!IsUnlocked(data, index) || index >= phaseCount || string.IsNullOrEmpty(phaseId)) return false;
            if (outcome == LandingOutcome.Failed) return false;

            bool changed = data.RecordResult(phaseId, score, stars);
            MissionRecord record = data.Find(phaseId);
            if ((int)outcome > record.bestOutcome) { record.bestOutcome = (int)outcome; changed = true; }

            if (score >= passScore)
            {
                int unlocked = Math.Min(phaseCount, index + 2);
                if (unlocked > data.unlockedPhases) { data.unlockedPhases = unlocked; changed = true; }
            }
            return changed;
        }

        /// <summary>Melhor desfecho ja conseguido na fase (Failed = nunca pousou).</summary>
        public static LandingOutcome BestOutcome(SaveData data, string phaseId)
        {
            MissionRecord record = data != null ? data.Find(phaseId) : null;
            return record == null ? LandingOutcome.Failed : (LandingOutcome)record.bestOutcome;
        }

        /// <summary>Mostrar o botao "Proxima fase"? So depois de pousar e com a proxima ja liberada.</summary>
        public static bool CanAdvance(SaveData data, int index, int phaseCount, LandingOutcome outcome)
        {
            return outcome != LandingOutcome.Failed && index >= 0 && index + 1 < phaseCount && IsUnlocked(data, index + 1);
        }

        /// <summary>Apaga o progresso das fases. Configuracoes e outros registros ficam.</summary>
        public static void Reset(SaveData data, ICollection<string> phaseIds)
        {
            if (data == null) return;
            data.unlockedPhases = 1;
            if (data.missions != null && phaseIds != null)
                data.missions.RemoveAll(m => m != null && phaseIds.Contains(m.missionId));
        }
    }
}
