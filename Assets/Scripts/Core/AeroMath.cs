using UnityEngine;
using Aviao.Data;

namespace Aviao.Flight
{
    /// <summary>
    /// Matematica de aerodinamica pura (sem MonoBehaviour), testavel sem abrir a cena.
    /// Valores padrao = Guarani G-180 (ficha docs/arte/avioes/aviao-01.md, secao 6):
    /// 1.000 kg, estol limpo ~25,2 m/s (~90 km/h), planeio ~9,6:1 com helice em molinete.
    /// Origem de cada numero: docs/fisica-voo.md.
    /// </summary>
    public static class AeroMath
    {
        /// <summary>Densidade do ar ao nivel do mar, atmosfera padrao ISA (kg/m3).</summary>
        public const float AirDensity = 1.225f;
        public const float Gravity = 9.81f;
        public const float MassKg = 1000f;               // ficha 6: vazio + 2 pessoas + meio tanque
        public const float WingAreaM2 = 15.8f;           // MAN (170 sq ft)
        public const float MaxLiftCoefficient = 1.6f;    // CALC ficha 6.2 (flaps recolhidos)
        public const float StallAngleDeg = 15f;          // EST. ficha
        /// <summary>Arrasto basico com o trem recolhido. Com o trem baixado: 0,027 + 0,007 = 0,034 (ficha, trem fixo).</summary>
        public const float ParasiteDrag = 0.027f;
        public const float GearDragIncrement = 0.007f;
        public const float WindmillDragIncrement = 0.012f; // EST. ficha: helice de passo fixo girando solta
        public const float InducedDragFactor = 0.057f;   // CALC ficha: 1/(pi x 0,75 x 7,4)
        /// <summary>Angulo de ataque com o manche solto. 7,1 graus = CL 0,76 = melhor planeio (36,5 m/s) a 1.000 kg.</summary>
        public const float TrimAngleDeg = 7.1f;
        /// <summary>100 kt: velocidade em que a ficha da a taxa de rolagem (25 a 30 graus/s).</summary>
        public const float ReferenceSpeedMs = 51.4f;
        public const float MaxEnginePowerW = 134000f;    // MAN 180 hp
        public const float MaxStaticThrustN = 2900f;     // EST. ficha

        /// <summary>Velocidade de estol (m/s) com o peso padrao: ~25,2 m/s = ~90 km/h.</summary>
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
            return LiftCoefficient(alphaDeg, MaxLiftCoefficient, StallAngleDeg);
        }

        /// <summary>Igual ao anterior, mas com os dados de um aviao especifico.</summary>
        public static float LiftCoefficient(float alphaDeg, AircraftSpecs s)
        {
            if (s.flapLiftOffset == 0f) return LiftCoefficient(alphaDeg, s.maxLiftCoefficient, s.stallAngleDeg);
            return FlappedLiftCoefficient(alphaDeg, s.maxLiftCoefficient, s.stallAngleDeg, s.flapLiftOffset);
        }

        /// <summary>
        /// Curva com flap: a mesma reta, empurrada para cima por "offset" (CL com angulo zero). Depois do estol cai
        /// para os mesmos valores da asa limpa (a asa solta vira uma placa). Continua em todos os angulos.
        /// </summary>
        static float FlappedLiftCoefficient(float alphaDeg, float maxCl, float stallAngle, float offset)
        {
            float a = Mathf.Abs(alphaDeg);
            if (a <= stallAngle) return offset + (maxCl - offset) / stallAngle * alphaDeg;
            if (a > PostStallAngleDeg) return LiftCoefficient(alphaDeg, maxCl, stallAngle);
            float peak = alphaDeg > 0f ? maxCl : 2f * offset - maxCl;
            float end = alphaDeg > 0f ? PostStallLift : -PostStallLift;
            return Mathf.Lerp(peak, end, (a - stallAngle) / (PostStallAngleDeg - stallAngle));
        }

        /// <summary>Angulo (graus) em que o estol ja esta completo e o CL que sobra ali.</summary>
        const float PostStallAngleDeg = 25f, PostStallLift = 0.7f;

        static float LiftCoefficient(float alphaDeg, float maxCl, float stallAngle)
        {
            float a = Mathf.Abs(alphaDeg);
            float sign = alphaDeg < 0f ? -1f : 1f;
            float cl;
            if (a <= stallAngle) cl = maxCl / stallAngle * a;
            else if (a <= PostStallAngleDeg) cl = Mathf.Lerp(maxCl, PostStallLift, (a - stallAngle) / (PostStallAngleDeg - stallAngle));
            else cl = 0.9f * Mathf.Abs(Mathf.Sin(2f * a * Mathf.Deg2Rad));
            return sign * cl;
        }

        /// <summary>
        /// Arrasto de "placa plana" depois do estol: CD extra = 1,8 x sen^2(alfa). A 90 graus da CD ~1,8,
        /// tipico de asa atravessada no vento (antes: 1,0, o que deixava o parafuso descer rapido demais).
        /// </summary>
        public const float PostStallDragFactor = 1.8f;

        /// <summary>Coeficiente de arrasto: parasita + induzido + placa plana depois do estol.</summary>
        public static float DragCoefficient(float alphaDeg, float parasite)
        {
            return DragCoefficientFor(LiftCoefficient(alphaDeg), alphaDeg, parasite, InducedDragFactor);
        }

        /// <summary>Igual ao anterior, mas com os dados de um aviao especifico.</summary>
        public static float DragCoefficient(float alphaDeg, float parasite, AircraftSpecs spec)
        {
            return DragCoefficientFor(LiftCoefficient(alphaDeg, spec), alphaDeg, parasite, spec.inducedDragFactor);
        }

        static float DragCoefficientFor(float cl, float alphaDeg, float parasite, float inducedFactor)
        {
            float a = Mathf.Abs(alphaDeg);
            float s = Mathf.Sin(a * Mathf.Deg2Rad);
            float post = PostStallDragFactor * s * s * Mathf.Clamp01((a - 12f) / 10f);
            return parasite + inducedFactor * cl * cl + post;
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
            return StallSpeedFor(weightN, area, MaxLiftCoefficient);
        }

        /// <summary>Velocidade de estol (m/s) para um peso (N), area de asa (m2) e CL maximo.</summary>
        public static float StallSpeedFor(float weightN, float area, float maxCl)
        {
            return Mathf.Sqrt(2f * weightN / (AirDensity * area * maxCl));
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
            return ControlAuthority(speedMs, ReferenceSpeedMs);
        }

        /// <summary>Igual ao anterior, com a velocidade de referencia do aviao.</summary>
        public static float ControlAuthority(float speedMs, float referenceSpeedMs)
        {
            float r = speedMs / referenceSpeedMs;
            return Mathf.Clamp(r * r, 0.08f, 1.3f);
        }

        /// <summary>Empuxo (N) com potencia constante limitada pelo empuxo estatico.</summary>
        public static float ThrustN(float throttle, float speedMs)
        {
            return ThrustN(throttle, speedMs, MaxEnginePowerW, MaxStaticThrustN);
        }

        /// <summary>Igual ao anterior, com a potencia e o empuxo estatico do aviao.</summary>
        public static float ThrustN(float throttle, float speedMs, float maxPowerW, float maxStaticThrustN)
        {
            throttle = Mathf.Clamp01(throttle);
            float byPower = maxPowerW * throttle / Mathf.Max(speedMs, 10f);
            return Mathf.Min(byPower, maxStaticThrustN * throttle);
        }

        /// <summary>
        /// Eficiencia de helice de passo fixo (0 a 1): baixa em baixa velocidade, melhor em cruzeiro.
        /// Reta entre (lowSpeed, effLow) e (highSpeed, effHigh), constante fora desse trecho.
        /// </summary>
        public static float PropEfficiency(float speedMs, float effLow, float lowSpeedMs, float effHigh, float highSpeedMs)
        {
            if (highSpeedMs <= lowSpeedMs) return effLow;
            float t = Mathf.Clamp01((speedMs - lowSpeedMs) / (highSpeedMs - lowSpeedMs));
            return Mathf.Lerp(effLow, effHigh, t);
        }

        /// <summary>
        /// Empuxo (N) de helice de passo fixo: eficiencia(V) x potencia / V, limitado pelo empuxo estatico.
        /// Cai com a velocidade (potencia ~constante). Seguro com V = 0 (vale o empuxo estatico).
        /// </summary>
        public static float PropThrustN(float throttle, float speedMs, AircraftSpecs s)
        {
            throttle = Mathf.Clamp01(throttle);
            float eff = PropEfficiency(speedMs, s.propEfficiencyLow, s.propEfficiencyLowSpeedMs,
                                       s.propEfficiencyHigh, s.propEfficiencyHighSpeedMs);
            float byPower = eff * s.maxEnginePowerW * throttle / Mathf.Max(speedMs, MinThrustSpeedMs);
            return Mathf.Min(byPower, s.maxStaticThrustN * throttle);
        }

        /// <summary>Abaixo disso a conta "potencia / velocidade" explode; o empuxo estatico manda.</summary>
        public const float MinThrustSpeedMs = 10f;

        /// <summary>
        /// Coeficientes de sustentacao e arrasto do aviao inteiro, ja com trem, helice em molinete
        /// e freio aereo (0 = fechado, 1 = aberto). Mesma conta usada no jogo e nos testes.
        /// </summary>
        /// <param name="inducedScale">Multiplicador do arrasto induzido (1 = longe do chao; menor = efeito solo).</param>
        public static void Coefficients(AircraftSpecs s, float alphaDeg, bool gearDown, bool windmilling,
                                        float airbrake, out float cl, out float cd, float inducedScale = 1f)
        {
            airbrake = Mathf.Clamp01(airbrake);
            inducedScale = float.IsNaN(inducedScale) ? 1f : Mathf.Clamp01(inducedScale);
            float liftFactor = Mathf.Lerp(1f, s.airbrakeLiftFactor, airbrake);
            cl = LiftCoefficient(alphaDeg, s) * liftFactor;
            float cd0 = s.parasiteDrag
                + (gearDown ? s.gearDragIncrement : 0f)
                + (windmilling ? s.windmillDragIncrement * s.windmillDragMultiplier : 0f)
                + s.airbrakeDragIncrement * airbrake;
            cd = DragCoefficientFor(cl, alphaDeg, cd0, s.inducedDragFactor * inducedScale);
        }

        /// <summary>Numero da formula de McCormick: 16 x altura / envergadura.</summary>
        public const float McCormickHeightFactor = 16f;

        /// <summary>
        /// Efeito solo (McCormick, aerodinamica classica): o arrasto induzido e multiplicado por
        /// phi = (16h/b)^2 / (1 + (16h/b)^2), h = altura da asa acima do chao, b = envergadura.
        /// Ex.: asa a 0,9 m do chao e 10,8 m de envergadura: phi = 0,64 (-36%). A 1 envergadura: phi = 0,996.
        /// strength = 1 usa a formula toda; 0 desliga. Sempre entre 0 e 1, sem NaN.
        /// </summary>
        public static float GroundEffectInducedScale(float wingHeightM, float spanM, float strength = 1f)
        {
            if (float.IsNaN(wingHeightM) || float.IsNaN(spanM) || spanM <= 0f) return 1f;
            float r = McCormickHeightFactor * Mathf.Max(wingHeightM, 0f) / spanM;
            float phi = r * r / (1f + r * r);
            return Mathf.Lerp(1f, phi, Mathf.Clamp01(float.IsNaN(strength) ? 0f : strength));
        }

        /// <summary>
        /// Desaceleracao (m/s2) do atrito das rodas: atrito x (peso que esta nas rodas) / massa = mu x (g - L/m).
        /// Logo apos o toque a asa ainda sustenta e o freio "pega" pouco; nunca negativo.
        /// </summary>
        public static float WheelFrictionDecel(float frictionCoefficient, float liftN, float massKg)
        {
            if (float.IsNaN(liftN)) liftN = 0f;
            float m = Mathf.Max(massKg, 1f);
            float load = Mathf.Max(0f, Gravity - Mathf.Max(liftN, 0f) / m);
            return Mathf.Max(frictionCoefficient, 0f) * load;
        }

        public static float LiftToDrag(float alphaDeg, float parasite)
        {
            float cd = DragCoefficient(alphaDeg, parasite);
            return cd > 0f ? LiftCoefficient(alphaDeg) / cd : 0f;
        }
    }
}
