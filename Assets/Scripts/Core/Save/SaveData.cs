using System;
using System.Collections.Generic;

namespace Aviao.Save
{
    /// <summary>Melhor resultado em uma fase.</summary>
    [Serializable]
    public class MissionRecord
    {
        public string missionId = "";
        public int bestScore;
        public int bestStars;
        /// <summary>Melhor desfecho na fase (0 = nenhum pouso, 1 = brusco, 2 = seguro). Ver LandingOutcome.</summary>
        public int bestOutcome;
    }

    /// <summary>Configuracoes do jogador. Nenhum dado pessoal e guardado.</summary>
    [Serializable]
    public class SettingsData
    {
        /// <summary>Volume geral, de 0 a 1.</summary>
        public float masterVolume = 1f;
        /// <summary>Nivel de qualidade grafica: 0 = Baixo, 1 = Medio, 2 = Alto.</summary>
        public int qualityLevel = 2;
        public bool fullscreen = true;
        /// <summary>Zona morta do controle (0 a 0,5). Padrao igual ao do FlightInput.</summary>
        public float gamepadDeadZone = 0.15f;
        /// <summary>Multiplicador de sensibilidade dos comandos (0,25 a 3).</summary>
        public float sensitivity = 1f;
    }

    /// <summary>Tudo o que e salvo no disco (C# puro, serializado em JSON).</summary>
    [Serializable]
    public class SaveData
    {
        /// <summary>Versao atual do formato. Aumente ao mudar o formato e escreva a migracao em SaveMigrator.</summary>
        public const int CurrentVersion = 2;

        public int version = CurrentVersion;
        public List<MissionRecord> missions = new List<MissionRecord>();
        /// <summary>Quantas fases estao liberadas (a partir da primeira).</summary>
        public int unlockedPhases = 1;
        public SettingsData settings = new SettingsData();

        /// <summary>Procura o registro de uma fase (null se ainda nao jogou).</summary>
        public MissionRecord Find(string missionId)
        {
            if (missions == null) return null;
            for (int i = 0; i < missions.Count; i++)
                if (missions[i] != null && missions[i].missionId == missionId) return missions[i];
            return null;
        }

        /// <summary>
        /// Guarda o resultado de uma fase, mas so se for melhor que o anterior (nota ou estrelas).
        /// Devolve true se algo mudou.
        /// </summary>
        public bool RecordResult(string missionId, int score, int stars)
        {
            if (string.IsNullOrEmpty(missionId)) return false;
            score = Math.Max(0, score);
            stars = Math.Max(0, Math.Min(3, stars));
            MissionRecord r = Find(missionId);
            if (r == null)
            {
                if (missions == null) missions = new List<MissionRecord>();
                missions.Add(new MissionRecord { missionId = missionId, bestScore = score, bestStars = stars });
                return true;
            }
            bool changed = false;
            if (score > r.bestScore) { r.bestScore = score; changed = true; }
            if (stars > r.bestStars) { r.bestStars = stars; changed = true; }
            return changed;
        }

        /// <summary>Corrige valores fora do limite e campos vazios (arquivo editado a mao ou antigo).</summary>
        public void Sanitize()
        {
            if (missions == null) missions = new List<MissionRecord>();
            missions.RemoveAll(m => m == null || string.IsNullOrEmpty(m.missionId));
            unlockedPhases = Math.Max(1, unlockedPhases);
            foreach (var m in missions)
            {
                m.bestScore = Math.Max(0, m.bestScore);
                m.bestStars = Math.Max(0, Math.Min(3, m.bestStars));
                m.bestOutcome = Math.Max(0, Math.Min(2, m.bestOutcome));
            }
            if (settings == null) settings = new SettingsData();
            settings.masterVolume = Clamp(settings.masterVolume, 0f, 1f);
            settings.qualityLevel = Math.Max(0, Math.Min(2, settings.qualityLevel));
            settings.gamepadDeadZone = Clamp(settings.gamepadDeadZone, 0f, 0.5f);
            settings.sensitivity = Clamp(settings.sensitivity, 0.25f, 3f);
        }

        static float Clamp(float v, float min, float max)
        {
            if (float.IsNaN(v)) return min;
            return v < min ? min : (v > max ? max : v);
        }
    }

    /// <summary>Atualiza saves antigos para o formato atual (um degrau por vez).</summary>
    public static class SaveMigrator
    {
        /// <summary>Leva o SaveData ate a versao atual. Devolve true se algo foi migrado.</summary>
        public static bool Migrate(SaveData data)
        {
            bool changed = false;
            if (data.version < 1) { data.version = 1; changed = true; } // 0 = arquivo sem versao
            // 1 -> 2: entraram as fases. Quem ja jogava comeca com a fase 1 liberada; notas antigas ficam.
            if (data.version == 1) { data.unlockedPhases = 1; data.version = 2; changed = true; }
            return changed;
        }
    }
}
