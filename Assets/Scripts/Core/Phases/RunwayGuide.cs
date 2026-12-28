using System;

namespace Aviao.Phases
{
    /// <summary>Distancia e direcao do aviao ate a pista, para a tela (C# puro). A pista fica em x = 0.</summary>
    public static class RunwayGuide
    {
        /// <summary>Menos que isto ja conta como "sobre a pista" (senao a tela mostrava "Pista a 0 m").</summary>
        public const float OverRunwayM = 5f;

        /// <summary>Texto da tela: campo alternativo, em cima da pista (com o que resta) ou a distancia ate ela.</summary>
        public static string Label(float distanceM, float remainingM, bool onAlternate, float alternateRemainingM)
        {
            if (onAlternate) return "Campo alternativo: restam " + Round(Math.Max(0f, alternateRemainingM)) + " m";
            if (distanceM < OverRunwayM) return "Sobre a pista: restam " + Round(remainingM) + " m";
            if (distanceM < 1000f) return "Pista a " + Round(distanceM / 10f) * 10 + " m";
            return "Pista a " + (distanceM / 1000f).ToString("0.0") + " km";
        }

        static int Round(float v) { return (int)Math.Round(v); }

        /// <summary>Distancia no chao (m) ate o ponto mais proximo da pista (0 = em cima dela).</summary>
        public static float DistanceM(float x, float z, float startZ, float endZ, float halfWidth)
        {
            float dx = Math.Max(0f, Math.Abs(x) - halfWidth);
            float dz = Math.Max(0f, Math.Max(startZ - z, z - endZ));
            return (float)Math.Sqrt(dx * dx + dz * dz);
        }

        /// <summary>
        /// Para onde virar, em graus em relacao ao nariz (0 = em frente, + = direita, -180..180).
        /// Antes da pista aponta para a cabeceira; ao lado ou depois, para o ponto mais proximo do eixo.
        /// </summary>
        public static float RelativeBearingDeg(float x, float z, float headingDeg, float startZ, float endZ)
        {
            float targetZ = Math.Min(Math.Max(z, startZ), endZ);
            double bearing = Math.Atan2(-x, targetZ - z) * 180.0 / Math.PI;
            double relative = (bearing - headingDeg) % 360.0;
            if (relative > 180.0) relative -= 360.0;
            if (relative < -180.0) relative += 360.0;
            return (float)relative;
        }
    }
}
