namespace Aviao.Flight
{
    /// <summary>
    /// Regra unica de como a helice aparece (C# puro), igual por fora e na cabine. E visual: nao muda a fisica.
    ///  - motor funcionando: gira mais rapido quanto maior a potencia (disco);
    ///  - motor falhou ou helice arrancada: perde rotacao e para. O arrasto da helice solta continua
    ///    valendo na fisica; na tela ela fica parada para a pane ficar clara.
    /// Os valores sao em graus por segundo e menores que os reais (2700 rpm viraria um borrao na tela).
    /// </summary>
    public static class PropellerModel
    {
        public const float IdleDegPerSec = 360f;
        public const float MaxDegPerSec = 1500f;
        public const float DiscAboveDegPerSec = 120f;

        /// <summary>Rotacao que a helice esta buscando agora (graus/s).</summary>
        public static float TargetDegPerSec(bool attached, bool engineFailed, float throttle)
        {
            if (!attached || engineFailed) return 0f;
            return IdleDegPerSec + (MaxDegPerSec - IdleDegPerSec) * Clamp01(throttle);
        }

        /// <summary>Gira tao rapido que vira um disco quase transparente?</summary>
        public static bool ShowsAsDisc(float degPerSec) { return degPerSec > DiscAboveDegPerSec; }

        // NaN vira 0 (a comparacao com NaN e sempre falsa).
        static float Clamp01(float v) { return v > 1f ? 1f : v > 0f ? v : 0f; }
    }
}
