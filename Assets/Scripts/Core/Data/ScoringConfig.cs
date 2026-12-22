using UnityEngine;

namespace Aviao.Data
{
    /// <summary>Arquivo de dados da pontuacao (ScriptableObject): penalidades e faixas de estrelas.</summary>
    [CreateAssetMenu(fileName = "Pontuacao", menuName = "Aviao/Configuracao de Pontuacao")]
    public class ScoringConfig : ScriptableObject
    {
        public ScoringRules rules = new ScoringRules();

        void OnValidate()
        {
            if (rules == null) rules = new ScoringRules();
            rules.Sanitize();
        }

        /// <summary>Cria uma configuracao em memoria com os valores padrao.</summary>
        public static ScoringConfig CreateDefault()
        {
            var c = CreateInstance<ScoringConfig>();
            c.hideFlags = HideFlags.DontSave;
            return c;
        }
    }
}
