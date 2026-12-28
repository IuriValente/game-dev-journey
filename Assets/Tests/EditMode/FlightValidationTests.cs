using NUnit.Framework;
using UnityEngine;
using Aviao.Data;
using Aviao.Flight;

namespace Aviao.Tests
{
    /// <summary>
    /// "Manual x jogo": simula o Guarani G-180 com passo fixo e compara com a ficha
    /// (docs/arte/avioes/aviao-01.md). Tolerancias declaradas em cada teste e em docs/fisica-voo.md.
    /// MAN = numero do manual; CALC = conta da ficha; EST. = estimativa.
    /// </summary>
    public class FlightValidationTests
    {
        const float Dt = 0.02f; // passo fixo da fisica da Unity (50 Hz)

        static AircraftSpecs Guarani() { var s = new AircraftSpecs(); s.Sanitize(); return s; }

        static void AssertWithin(float expected, float actual, float fraction, string what)
        {
            float err = Mathf.Abs(actual - expected) / Mathf.Abs(expected);
            Assert.LessOrEqual(err, fraction,
                what + ": jogo " + actual.ToString("0.00") + " x esperado " + expected.ToString("0.00") +
                " (erro " + (err * 100f).ToString("0.0") + "%, tolerancia " + (fraction * 100f).ToString("0") + "%)");
        }

        // ---------------- Estol ----------------

        [Test] public void StallSpeedClean_MatchesSheet_Within5Percent()
        {
            // Ficha 6.1: Vs1 = 25,1 m/s a 1.000 kg (CALC a partir de 50 KIAS do manual a 1.157 kg).
            AssertWithin(25.1f, Guarani().StallSpeedMs, 0.05f, "Vs1 (m/s)");
        }

        [Test] public void StallSpeedAtMaxWeight_MatchesManual_Within10Percent()
        {
            // MAN: 50 KIAS = 25,7 m/s a 1.157 kg. A ficha explica por que o CLmax ficou um pouco abaixo (IAS).
            var s = Guarani(); s.massKg = 1157f;
            AssertWithin(25.7f, s.StallSpeedMs, 0.10f, "Vs1 no peso maximo (m/s)");
        }

        // ---------------- Planeio (motor parado) ----------------

        [Test] public void GlideHandsOff_SettlesAtBestGlideSpeed_Within5Percent()
        {
            var sim = new FlightSim2D(Guarani(), 40f, 1500f) { EngineFailed = true };
            sim.Run(90f, Dt, 0f);
            // MAN: melhor planeio 76 KIAS no peso maximo -> 36,5 m/s a 1.000 kg (ficha).
            AssertWithin(36.5f, sim.Airspeed, 0.05f, "velocidade com o manche solto (m/s)");
        }

        [Test] public void GlideRatio_MatchesSheet_Within10Percent()
        {
            var sim = new FlightSim2D(Guarani(), 40f, 1500f) { EngineFailed = true };
            sim.Run(60f, Dt, 0f);
            float x0 = sim.X, h0 = sim.H;
            sim.Run(30f, Dt, 0f);
            float ratio = (sim.X - x0) / (h0 - sim.H);
            // Ficha 6.3: 9,6:1 com helice em molinete (CALC; fontes dao ~9 a 10:1).
            AssertWithin(9.6f, ratio, 0.10f, "razao de planeio");
            AssertWithin(3.8f, (h0 - sim.H) / 30f, 0.10f, "razao de descida no planeio (m/s)");
        }

        // ---------------- Subida ----------------

        [Test] public void ClimbRateAtMaxWeight_MatchesManual_Within15Percent()
        {
            var s = Guarani(); s.massKg = 1157f;
            var sim = new FlightSim2D(s, 39f, 300f) { Throttle = 1f };
            sim.Run(40f, Dt, 0f);
            float h0 = sim.H;
            sim.Run(20f, Dt, 0f);
            // MAN: 667 ft/min = 3,4 m/s ao nivel do mar no peso maximo, em Vy.
            AssertWithin(3.4f, (sim.H - h0) / 20f, 0.15f, "razao de subida (m/s)");
        }

        // ---------------- Velocidade maxima ----------------

        [Test] public void MaxLevelSpeed_MatchesSheet_Within10Percent()
        {
            var s = Guarani();
            float w = s.massKg * AeroMath.Gravity, best = 0f;
            for (float v = 30f; v < 90f; v += 0.1f)
            {
                float q = AeroMath.DynamicPressure(v);
                float cl = w / (q * s.wingAreaM2);
                float cd = s.parasiteDrag + s.gearDragIncrement + s.inducedDragFactor * cl * cl;
                if (AeroMath.PropThrustN(1f, v, s) >= q * s.wingAreaM2 * cd) best = v;
            }
            // Ficha 6.4: ~67 m/s (~130 kt) ao nivel do mar (CALC).
            AssertWithin(67f, best, 0.10f, "velocidade maxima nivelada (m/s)");
        }

        // ---------------- Freio aereo ----------------

        [Test] public void Airbrake_StronglyIncreasesGlideSinkRate()
        {
            var clean = new FlightSim2D(Aviao.Data.AircraftCatalog.Create(Aviao.Data.AircraftCatalog.Guarani), 40f, 1500f) { EngineFailed = true };
            var brake = new FlightSim2D(Aviao.Data.AircraftCatalog.Create(Aviao.Data.AircraftCatalog.Guarani), 40f, 1500f) { EngineFailed = true, Airbrake = 1f };
            clean.Run(60f, Dt, 0f); brake.Run(60f, Dt, 0f);
            float h0c = clean.H, h0b = brake.H;
            clean.Run(20f, Dt, 0f); brake.Run(20f, Dt, 0f);
            float ratio = (h0b - brake.H) / (h0c - clean.H);
            // Catalogo de freio aereo real: "dobra a razao de descida". O dono pediu um efeito maior (escolha de jogo).
            Assert.That(ratio, Is.InRange(2.7f, 3.7f), "descida com freio / sem freio");
        }

        [Test] public void Airbrake_RaisesStallSpeedOnlySlightly()
        {
            var s = Guarani();
            float clean = s.StallSpeedMs;
            float withBrake = clean / Mathf.Sqrt(s.airbrakeLiftFactor);
            Assert.Greater(withBrake, clean);
            Assert.Less(withBrake / clean, 1.03f);
        }

        // ---------------- Estol por abuso e recuperacao ----------------

        [Test] public void HoldingFullAftStick_StallsAndLosesHeight()
        {
            var sim = new FlightSim2D(Guarani(), 36.5f, 1000f) { Throttle = 0f, EngineFailed = true };
            float peak = sim.H, minSpeed = sim.Airspeed, lowAfterPeak = float.MaxValue;
            for (int i = 0; i < 700; i++)
            {
                sim.Step(Dt, 1f);
                if (sim.H > peak) { peak = sim.H; lowAfterPeak = sim.H; }
                lowAfterPeak = Mathf.Min(lowAfterPeak, sim.H);
                minSpeed = Mathf.Min(minSpeed, sim.Airspeed);
            }
            Assert.Greater(sim.MaxStallDepth, 0.2f, "puxar tudo e segurar tem que estolar");
            Assert.Less(minSpeed, Guarani().StallSpeedMs, "a velocidade cai abaixo da de estol");
            // Ficha (EST., relato de escola): estol perde 30 a 60 m. Aceito 30 a 90 m.
            Assert.That(peak - lowAfterPeak, Is.InRange(30f, 90f), "altura perdida do pico ate o fundo");
        }

        [Test] public void StallRecovery_ReleaseAndPower_Recovers()
        {
            var sim = new FlightSim2D(Guarani(), 36.5f, 1000f) { Throttle = 0f };
            sim.Run(8f, Dt, 1f);                    // estola e o nariz cai
            Assert.Greater(sim.MaxStallDepth, 0.2f);
            float hRelease = sim.H, minH = sim.H, t = 0f;
            bool unstalled = false;
            sim.Throttle = 1f;
            // Tecnica de escola: alivia o manche ate sair do estol; depois puxa com suavidade ate voltar a subir.
            while (t < 15f && (!unstalled || sim.Vh < 0f))
            {
                if (sim.AlphaDeg < sim.S.stallAngleDeg - 2f) unstalled = true;
                sim.Step(Dt, unstalled ? 0.35f : 0f);
                t += Dt; minH = Mathf.Min(minH, sim.H);
            }
            Assert.Less(t, 15f, "tem que sair do estol e voltar a subir");
            // Ficha (EST.): 30 a 60 m no total. Aqui conta so a parte depois de soltar; aceito 10 a 70 m.
            Assert.That(hRelease - minH, Is.InRange(10f, 70f), "altura perdida depois de soltar");
        }

        // ---------------- Comandos ----------------

        [Test] public void RollRate_AtReferenceSpeed_MatchesSheet()
        {
            var s = Guarani();
            float p = SteadyRoll(s, 51.4f);
            // Ficha: 25 a 30 graus/s com aileron todo a ~100 kt (EST.).
            Assert.That(p, Is.InRange(25f, 30f));
        }

        [Test] public void RollRate_NearStall_IsAboutHalf()
        {
            var s = Guarani();
            float p = SteadyRoll(s, 26f);
            // Ficha: ~15 graus/s perto do estol (EST.). Tolerancia 20%.
            AssertWithin(15f, p, 0.20f, "taxa de rolagem perto do estol (graus/s)");
        }

        static float SteadyRoll(AircraftSpecs s, float v)
        {
            float wz = 0f;
            for (int i = 0; i < 500; i++)
            {
                var st = new HandlingState { airspeedMs = v, alphaDeg = 5f, rollIn = 1f, tail = 1f, angularVelocityLocal = new Vector3(0f, 0f, wz) };
                wz += HandlingModel.AngularAcceleration(st, s).z * Dt;
            }
            return Mathf.Abs(wz) * Mathf.Rad2Deg;
        }

        [Test] public void Controls_AreSofterAtLowSpeed()
        {
            var s = Guarani();
            Assert.Less(TimeToHalfRoll(s, 26f), 10f);
            Assert.Greater(TimeToHalfRoll(s, 26f), TimeToHalfRoll(s, 51.4f), "em baixa velocidade o comando responde mais devagar");
        }

        static float TimeToHalfRoll(AircraftSpecs s, float v)
        {
            float target = HandlingModel.SteadyRollRateRad(1f, v, s) * 0.5f, wz = 0f, t = 0f;
            while (Mathf.Abs(wz) < target && t < 10f)
            {
                var st = new HandlingState { airspeedMs = v, alphaDeg = 5f, rollIn = 1f, tail = 1f, angularVelocityLocal = new Vector3(0f, 0f, wz) };
                wz += HandlingModel.AngularAcceleration(st, s).z * Dt;
                t += Dt;
            }
            return t;
        }

        [Test] public void NoArtificialWingLeveling_ByDefault()
        {
            var s = Guarani();
            var st = new HandlingState { airspeedMs = 40f, alphaDeg = 5f, tail = 1f, rightWingUp = 0.5f };
            Assert.AreEqual(0f, HandlingModel.AngularAcceleration(st, s).z, 1e-6f, "sem derrapagem a asa nao volta sozinha");
        }

        [Test] public void ReleasedStick_ReturnsToTrimAngle()
        {
            var sim = new FlightSim2D(Guarani(), 36.5f, 1000f) { EngineFailed = true };
            sim.Run(2f, Dt, 0.6f);
            // Depois de soltar ha a oscilacao lenta de velocidade/altura (fugoide); na media o angulo volta ao de trimagem.
            float sum = 0f; int n = 0;
            for (int i = 0; i < 1500; i++) { sim.Step(Dt, 0f); sum += sim.AlphaDeg; n++; }
            Assert.AreEqual(sim.S.trimAngleDeg, sum / n, 1f);
        }

        // ---------------- Estabilidade numerica ----------------

        [Test] public void Handling_IsFinite_AtZeroSpeedNaNAndExtremeAngles()
        {
            var s = Guarani();
            foreach (float v in new[] { 0f, 0.3f, 1f, float.NaN, 500f })
                foreach (float a in new[] { -180f, -90f, 0f, 45f, 90f, 179f })
                {
                    var st = new HandlingState { airspeedMs = v, alphaDeg = a, betaRad = 1.5f, tail = 1f, pitchIn = 1f, rollIn = -1f, yawIn = 1f,
                        angularVelocityLocal = new Vector3(20f, -20f, 20f), gustRollRate = 5f };
                    Vector3 acc = HandlingModel.AngularAcceleration(st, s);
                    Assert.IsFalse(float.IsNaN(acc.x) || float.IsNaN(acc.y) || float.IsNaN(acc.z), "NaN em v=" + v + " a=" + a);
                    Assert.IsFalse(float.IsInfinity(acc.x) || float.IsInfinity(acc.y) || float.IsInfinity(acc.z));
                }
        }

        [Test] public void Glide_IsStableWithVariableTimeStep()
        {
            var sim = new FlightSim2D(Guarani(), 40f, 1500f) { EngineFailed = true };
            var rng = new System.Random(7);
            for (int i = 0; i < 6000; i++) sim.Step(0.005f + 0.035f * (float)rng.NextDouble(), 0f);
            Assert.IsFalse(float.IsNaN(sim.H) || float.IsNaN(sim.Vx));
            AssertWithin(36.5f, sim.Airspeed, 0.06f, "velocidade com dt variavel");
        }

        [Test] public void Thrust_IsFiniteAtZeroSpeed_AndFallsWithSpeed()
        {
            var s = Guarani();
            Assert.AreEqual(s.maxStaticThrustN, AeroMath.PropThrustN(1f, 0f, s), 1e-3f);
            Assert.Greater(AeroMath.PropThrustN(1f, 30f, s), AeroMath.PropThrustN(1f, 60f, s));
        }

        // ---------------- Vento na velocidade do ar ----------------

        [Test] public void Headwind_KeepsAirspeedButShortensGlideOverGround()
        {
            var calm = new FlightSim2D(Guarani(), 40f, 1500f) { EngineFailed = true };
            var head = new FlightSim2D(Guarani(), 40f - 7f, 1500f) { EngineFailed = true, WindX = -7f };
            calm.Run(90f, Dt, 0f); head.Run(90f, Dt, 0f);
            // A asa so "sente" o ar: mesma velocidade do ar (velocimetro) com ou sem vento.
            Assert.AreEqual(calm.Airspeed, head.Airspeed, 0.5f);
            // Mas sobre o chao o aviao anda menos: planeio "encurta" com vento de frente.
            Assert.Less(head.X, calm.X * 0.85f);
        }
    }
}
