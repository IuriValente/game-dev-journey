using System;
using UnityEngine;

namespace Aviao.Data
{
    /// <summary>Limites da pista (C# puro). A pista segue o eixo Z.</summary>
    [Serializable]
    public class RunwaySpec
    {
        [Tooltip("Metade da largura da pista (m): |x| ate aqui e pista.")]
        public float halfWidth = 15f;
        public float startZ = -600f;
        public float endZ = 600f;
        [Tooltip("Parar com menos metros que isto sobrando = penalidade de 'pouca pista'.")]
        public float littleRunwayThreshold = 150f;

        /// <summary>Verdadeiro se o ponto (x, z) esta sobre a pista.</summary>
        public bool Contains(float x, float z)
        {
            return Mathf.Abs(x) <= halfWidth && z >= startZ && z <= endZ;
        }

        /// <summary>Metros de pista restantes a frente (minimo 0).</summary>
        public float RemainingFrom(float z)
        {
            return Mathf.Max(0f, endZ - z);
        }

        /// <summary>Largura e limiar nao negativos; fim da pista nunca antes do comeco.</summary>
        public void Sanitize()
        {
            halfWidth = Mathf.Max(0f, halfWidth);
            littleRunwayThreshold = Mathf.Max(0f, littleRunwayThreshold);
            if (endZ < startZ) endZ = startZ;
        }
    }

    /// <summary>Faixa de terra onde da para pousar quando a pista nao e alcancada (C# puro).</summary>
    [Serializable]
    public class AlternateArea
    {
        public bool enabled;
        public float centerX = 50f;
        public float halfWidth = 15f;
        public float startZ = -450f;
        public float endZ = 450f;

        /// <summary>Verdadeiro se o ponto (x, z) esta na area (sempre falso se desligada).</summary>
        public bool Contains(float x, float z)
        {
            return enabled && Mathf.Abs(x - centerX) <= halfWidth && z >= startZ && z <= endZ;
        }
    }

    /// <summary>Tolerancias de pouso e de manobra (C# puro).</summary>
    [Serializable]
    public class LandingTolerances
    {
        [Tooltip("Descida (m/s) no toque acima da qual o pouso e 'forte'.")]
        public float hardLandingSink = 3f;
        [Tooltip("Descida (m/s) acima da qual o pouso e 'muito forte'.")]
        public float veryHardLandingSink = 5f;
        [Tooltip("Descida (m/s) acima da qual o aviao e destruido.")]
        public float destroyLandingSink = 8f;
        [Tooltip("Inclinacao (graus) acima da qual conta como manobra brusca.")]
        public float maxBankDeg = 60f;
        [Tooltip("Giro (rad/s, arfagem + guinada) acima do qual conta como manobra brusca.")]
        public float harshTurnRate = 0.9f;
        [Tooltip("Abaixo desta velocidade (m/s) o aviao conta como parado.")]
        public float stoppedSpeed = 0.6f;
        [Tooltip("Tempo (s) parado no chao para a fase terminar.")]
        public float stoppedTime = 2f;

        /// <summary>
        /// Valores nao negativos e na ordem certa (forte &lt;= muito forte &lt;= destruicao):
        /// fora de ordem, um pouso "muito forte" nunca seria detectado.
        /// </summary>
        public void Sanitize()
        {
            hardLandingSink = Mathf.Max(0f, hardLandingSink);
            veryHardLandingSink = Mathf.Max(hardLandingSink, veryHardLandingSink);
            destroyLandingSink = Mathf.Max(veryHardLandingSink, destroyLandingSink);
            maxBankDeg = Mathf.Max(0f, maxBankDeg);
            harshTurnRate = Mathf.Max(0f, harshTurnRate);
            stoppedSpeed = Mathf.Max(0f, stoppedSpeed);
            stoppedTime = Mathf.Max(0f, stoppedTime);
        }
    }
}
