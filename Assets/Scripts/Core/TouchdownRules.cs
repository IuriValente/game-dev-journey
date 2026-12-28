using UnityEngine;

namespace Aviao.Scoring
{
    /// <summary>
    /// O que quebra no toque. C# puro. Na pista, so um toque muito torto quebra roda;
    /// no mato (terreno irregular), tambem quebra a roda da frente se chegar rapido ou com forca.
    /// "Rapido" depende do aviao: acima de RoughSpeedStallRatio x a velocidade de estol dele.
    /// </summary>
    public static class TouchdownRules
    {
        public const float MaxBankDeg = 12f;      // asa inclinada demais no toque
        public const float MaxDriftMs = 6f;       // escorregando de lado (vento nao corrigido)
        public const float RoughSpeedMs = 31f;    // ~112 km/h: rapido demais para o mato (Guarani)
        public const float RoughSinkMs = 3f;
        /// <summary>No mato, tocar acima de 1,23 x o estol quebra a roda da frente (Guarani: 1,23 x 25,2 = 31 m/s).</summary>
        public const float RoughSpeedStallRatio = 1.23f;

        /// <summary>Nome da peca que quebra ("GearLeft", "GearRight", "GearFront") ou null. Limite do Guarani.</summary>
        /// <param name="bankDeg">Positivo = asa direita no alto.</param>
        /// <param name="driftMs">Velocidade de lado; positivo = escorregando para a direita.</param>
        public static string BrokenGear(float sinkMs, float speedMs, float bankDeg, float driftMs, bool onRunway)
        {
            return Check(sinkMs, speedMs, bankDeg, driftMs, onRunway, RoughSpeedMs);
        }

        /// <summary>Igual, mas o limite de velocidade no mato vem do estol do aviao (cada aviao o seu).</summary>
        public static string BrokenGear(float sinkMs, float speedMs, float bankDeg, float driftMs, bool onRunway, float stallSpeedMs)
        {
            float limit = float.IsNaN(stallSpeedMs) || stallSpeedMs <= 0f ? RoughSpeedMs : RoughSpeedStallRatio * stallSpeedMs;
            return Check(sinkMs, speedMs, bankDeg, driftMs, onRunway, limit);
        }

        static string Check(float sinkMs, float speedMs, float bankDeg, float driftMs, bool onRunway, float roughSpeedMs)
        {
            if (Mathf.Abs(bankDeg) > MaxBankDeg) return bankDeg > 0f ? "GearLeft" : "GearRight";
            if (Mathf.Abs(driftMs) > MaxDriftMs) return driftMs > 0f ? "GearRight" : "GearLeft";
            if (!onRunway && (speedMs > roughSpeedMs || sinkMs > RoughSinkMs)) return "GearFront";
            return null;
        }
    }
}
