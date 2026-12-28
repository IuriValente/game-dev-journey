using System;

namespace Aviao.Data
{
    /// <summary>
    /// Regras de pontuacao (C# puro). Os valores iniciais sao os do protótipo:
    /// nota de 10.000, penalidades e faixas de estrelas (3 &gt;= 9.000, 2 &gt;= 7.000, 1 &gt;= 5.000).
    /// </summary>
    [Serializable]
    public class ScoringRules
    {
        public int startScore = 10000;
        [UnityEngine.Tooltip("Maximo de pontos que o dano pode tirar (dano de 100% tira isto).")]
        public int maxDamagePenalty = 5000;
        public int harshManeuverPoints = 100;
        [UnityEngine.Tooltip("Intervalo minimo (s) entre duas penalidades de manobra brusca.")]
        public float harshManeuverInterval = 2f;
        public int hardLandingPoints = 500;
        public int veryHardLandingPoints = 1500;
        public int littleRunwayLeftPoints = 500;
        public int runwayOverrunPoints = 2000;
        public int leftRunwaySidePoints = 1000;
        public int offRunwayPoints = 2500;
        [UnityEngine.Tooltip("Pousar na area alternativa da fase (no lugar de 'fora da pista').")]
        public int alternateAreaPoints = 1000;
        public int threeStars = 9000;
        public int twoStars = 7000;
        public int oneStar = 5000;

        /// <summary>
        /// Penalidades nao negativas (negativa daria nota acima do maximo) e faixas de estrelas
        /// em ordem (1 &lt;= 2 &lt;= 3). Valores validos, como os padroes, nao mudam.
        /// </summary>
        public void Sanitize()
        {
            startScore = Math.Max(0, startScore);
            maxDamagePenalty = Math.Max(0, maxDamagePenalty);
            harshManeuverPoints = Math.Max(0, harshManeuverPoints);
            if (float.IsNaN(harshManeuverInterval) || harshManeuverInterval < 0f) harshManeuverInterval = 0f;
            hardLandingPoints = Math.Max(0, hardLandingPoints);
            veryHardLandingPoints = Math.Max(0, veryHardLandingPoints);
            littleRunwayLeftPoints = Math.Max(0, littleRunwayLeftPoints);
            runwayOverrunPoints = Math.Max(0, runwayOverrunPoints);
            leftRunwaySidePoints = Math.Max(0, leftRunwaySidePoints);
            alternateAreaPoints = Math.Max(0, alternateAreaPoints);
            oneStar = Math.Max(0, oneStar);
            twoStars = Math.Max(oneStar, twoStars);
            threeStars = Math.Max(twoStars, threeStars);
        }
    }
}
