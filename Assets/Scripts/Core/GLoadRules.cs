namespace Aviao.Flight
{
    /// <summary>
    /// Limite estrutural por forca G (C# puro). Acima do limite a estrutura vai se machucando;
    /// acima de 1,5 x o limite (a margem de seguranca usada em aviacao) uma asa arranca.
    /// Limite 0 = o aviao nao tem limite no jogo.
    /// </summary>
    public static class GLoadRules
    {
        public const float UltimateFactor = 1.5f;
        public const float BreakTime = 0.15f;          // s acima do limite de ruptura
        public const float DamagePerGPerSecond = 6f;   // % de dano por segundo para cada g acima do limite

        /// <summary>Quantos g passou do limite (0 se esta dentro).</summary>
        public static float Excess(float g, float limitPositive, float limitNegative)
        {
            if (limitPositive > 0f && g > limitPositive) return g - limitPositive;
            if (limitNegative > 0f && g < -limitNegative) return -limitNegative - g;
            return 0f;
        }

        public static float DamagePerSecond(float g, float limitPositive, float limitNegative)
        {
            return Excess(g, limitPositive, limitNegative) * DamagePerGPerSecond;
        }

        public static bool BeyondUltimate(float g, float limitPositive, float limitNegative)
        {
            return (limitPositive > 0f && g > limitPositive * UltimateFactor)
                   || (limitNegative > 0f && g < -limitNegative * UltimateFactor);
        }
    }
}
