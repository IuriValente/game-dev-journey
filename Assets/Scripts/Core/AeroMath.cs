using UnityEngine;

namespace Aviao.Flight
{
    /// <summary>
    /// Matematica de aerodinamica pura (sem MonoBehaviour), testavel sem abrir a cena.
    /// Aviao leve de ~1.100 kg: estol em ~91 km/h, razao de planeio ~9:1.
    /// </summary>
    public static class AeroMath
    {
        public const float AirDensity = 1.225f;
        public const float Gravity = 9.81f;
        public const float MassKg = 1100f;
        public const float WingAreaM2 = 16f;
        public const float MaxLiftCoefficient = 1.7f;
        public const float StallAngleDeg = 15f;
        public const float ParasiteDrag = 0.024f;
        public const float GearDragIncrement = 0.007f;
        public const float WindmillDragIncrement = 0.004f;
        public const float InducedDragFactor = 0.085f;
        public const float TrimAngleDeg = 5.5f;
        public const float ReferenceSpeedMs = 40f;
        public const float MaxEnginePowerW = 100000f;
        public const float MaxStaticThrustN = 3500f;

        /// <summary>Velocidade de estol (m/s) com o peso padrao: ~25,4 m/s = ~91 km/h.</summary>
        public static readonly float StallSpeedMs = StallSpeedFor(MassKg * Gravity);

        public static float KmhToMs(float kmh) { return kmh / 3.6f; }
        public static float MsToKmh(float ms) { return ms * 3.6f; }

        public static float DynamicPressure(float speedMs)
        {
            return 0.5f * AirDensity * speedMs * speedMs;
        }

        /// <summary>Coeficiente de sustentacao em funcao do angulo de ataque (graus). Cai depois do estol.</summary>
        public static float LiftCoefficient(float alphaDeg)
        {
            float a = Mathf.Abs(alphaDeg);
            float sign = alphaDeg < 0f ? -1f : 1f;
            float cl;
            if (a <= StallAngleDeg) cl = MaxLiftCoefficient / StallAngleDeg * a;
            else if (a <= 25f) cl = Mathf.Lerp(MaxLiftCoefficient, 0.7f, (a - StallAngleDeg) / (25f - StallAngleDeg));
            else cl = 0.9f * Mathf.Abs(Mathf.Sin(2f * a * Mathf.Deg2Rad));
            return sign * cl;
        }

        /// <summary>Coeficiente de arrasto: parasita + induzido + placa plana depois do estol.</summary>
        public static float DragCoefficient(float alphaDeg, float parasite)
        {
            float cl = LiftCoefficient(alphaDeg);
            float a = Mathf.Abs(alphaDeg);
            float s = Mathf.Sin(a * Mathf.Deg2Rad);
            float post = s * s * Mathf.Clamp01((a - 12f) / 10f);
            return parasite + InducedDragFactor * cl * cl + post;
        }

        /// <summary>Sustentacao (N) = q * area * CL. Cresce com o quadrado da velocidade.</summary>
        public static float LiftForce(float speedMs, float cl, float area = WingAreaM2)
        {
            return DynamicPressure(speedMs) * area * cl;
        }

        public static float DragForce(float speedMs, float cd, float area = WingAreaM2)
        {
            return DynamicPressure(speedMs) * area * cd;
        }

        /// <summary>Maior sustentacao possivel (CL maximo) nessa velocidade.</summary>
        public static float MaxLift(float speedMs, float area = WingAreaM2)
        {
            return LiftForce(speedMs, MaxLiftCoefficient, area);
        }

        public static float StallSpeedFor(float weightN, float area = WingAreaM2)
        {
            return Mathf.Sqrt(2f * weightN / (AirDensity * area * MaxLiftCoefficient));
        }

        /// <summary>Abaixo da velocidade minima a asa nao sustenta o peso: estol.</summary>
        public static bool IsStalled(float speedMs)
        {
            return speedMs < StallSpeedMs;
        }

        public static bool IsAngleStalled(float alphaDeg)
        {
            return Mathf.Abs(alphaDeg) > StallAngleDeg;
        }

        /// <summary>Quanto as superficies de comando respondem (0,08 a 1,3): fraco em baixa velocidade.</summary>
        public static float ControlAuthority(float speedMs)
        {
            float r = speedMs / ReferenceSpeedMs;
            return Mathf.Clamp(r * r, 0.08f, 1.3f);
        }

        /// <summary>Empuxo (N) com potencia constante limitada pelo empuxo estatico.</summary>
        public static float ThrustN(float throttle, float speedMs)
        {
            throttle = Mathf.Clamp01(throttle);
            float byPower = MaxEnginePowerW * throttle / Mathf.Max(speedMs, 10f);
            return Mathf.Min(byPower, MaxStaticThrustN * throttle);
        }

        public static float LiftToDrag(float alphaDeg, float parasite)
        {
            float cd = DragCoefficient(alphaDeg, parasite);
            return cd > 0f ? LiftCoefficient(alphaDeg) / cd : 0f;
        }
    }
}
