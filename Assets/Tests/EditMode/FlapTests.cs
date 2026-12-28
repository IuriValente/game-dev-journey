using NUnit.Framework;
using UnityEngine;
using Aviao.Data;
using Aviao.Flight;

namespace Aviao.Tests
{
    /// <summary>
    /// Flaps nos tres avioes: estol mais lento, planeio mais ingreme, pouso mais curto, limite de velocidade e, com o
    /// flap recolhido, voo identico ao de antes. Origem dos numeros: docs/fisica-voo.md, secao 8.
    /// </summary>
    public class FlapTests
    {
        const float Dt = 0.02f;
        const float Kt = 0.5144f;
        const float ObstacleHeightM = 15.24f; // 50 pes, como nas tabelas de pouso dos manuais

        static string Name(int i) { return AircraftCatalog.DisplayName(i); }

        static AircraftSpecs Clean(int i, float massKg = 0f)
        {
            var s = AircraftCatalog.Create(i);
            if (massKg > 0f) s.massKg = massKg;
            return s;
        }

        static AircraftSpecs Full(AircraftSpecs clean) { return FlapModel.WithFlaps(clean, FlapModel.MaxAngleDeg(clean)); }

        static void AssertWithin(float expected, float actual, float fraction, string what)
        {
            Assert.LessOrEqual(Mathf.Abs(actual / expected - 1f), fraction, what + ": jogo " + actual.ToString("0.00") + " x esperado " + expected.ToString("0.00"));
        }

        /// <summary>Planeio de manche solto, motor parado, trem baixado: (velocidade media, razao de planeio).</summary>
        static Vector2 Glide(AircraftSpecs s)
        {
            var sim = new FlightSim2D(s, s.TrimSpeedMs, 6000f) { EngineFailed = true };
            sim.Run(150f, Dt, 0f);
            float x0 = sim.X, h0 = sim.H, sum = 0f;
            for (int i = 0; i < 5000; i++) { sim.Step(Dt, 0f); sum += sim.Airspeed; }
            return new Vector2(sum / 5000f, (sim.X - x0) / (h0 - sim.H));
        }

        /// <summary>Corrida no chao com freio total, nariz no chao (mesmas contas do jogo). brakeBoost 1 = freio do manual.</summary>
        static float LandingRoll(AircraftSpecs s, float touchdownMs, float brakeBoost = 1f, float headwindMs = 0f)
        {
            float v = touchdownMs - headwindMs, x = 0f, mu = s.rollingFrictionCoefficient + s.brakeFrictionCoefficient * brakeBoost;
            while (v > 0.3f && x < 5000f)
            {
                float cl, cd, q = AeroMath.DynamicPressure(v + headwindMs);
                AeroMath.Coefficients(s, 0f, true, true, 0f, out cl, out cd);
                v -= (q * s.wingAreaM2 * cd / s.massKg + AeroMath.WheelFrictionDecel(mu, q * s.wingAreaM2 * cl, s.massKg)) * Dt;
                x += Mathf.Max(v, 0f) * Dt;
            }
            return x;
        }

        /// <summary>Pouso desde 15 m de altura: descida no planeio + corrida a partir do estol (sem contar o arredondamento).</summary>
        static float LandingDistance(AircraftSpecs s) { return ObstacleHeightM * Glide(s).y + LandingRoll(s, s.StallSpeedMs); }

        /// <summary>Tabela para a documentacao (aparece no resultado do teste).</summary>
        [Test] public void Report_PrintsFlapNumbers()
        {
            for (int i = 0; i < AircraftCatalog.Count; i++)
                for (int stage = 0; stage <= Clean(i).flaps.Length; stage++)
                {
                    var s = FlapModel.WithFlaps(Clean(i), FlapModel.StageAngleDeg(Clean(i), stage));
                    Vector2 g = Glide(s);
                    TestContext.Out.WriteLine(Name(i) + " " + FlapModel.StageAngleDeg(Clean(i), stage) + " graus: estol " + s.StallSpeedKmh.ToString("0.0") +
                        " km/h; manche solto " + (g.x * 3.6f).ToString("0") + " km/h (" + (g.x / s.StallSpeedMs).ToString("0.00") + " x estol); planeio " + g.y.ToString("0.0") +
                        ":1; descida " + (g.x / Mathf.Sqrt(1f + g.y * g.y)).ToString("0.0") + " m/s; corrida " + LandingRoll(s, s.StallSpeedMs).ToString("0") + " m (jogo " +
                        LandingRoll(s, s.StallSpeedMs, s.brakeGameBoost).ToString("0") + "); de 15 m " + LandingDistance(s).ToString("0") + " m");
                }
        }

        // ---------------- Flap recolhido = voo de antes ----------------

        // Posicao, velocidade e angulo do voo de teste abaixo, gravados com o codigo ANTERIOR aos flaps (2026-12-22):
        // aviao, passo, x, y, z (m), velocidade do ar (m/s), angulo de ataque (graus).
        static readonly float[][] BeforeFlaps =
        {
            new[] { 0f, 300f, 0.156358123f, 2045.95215f, 236.225891f, 32.59442f, 11.3450384f },
            new[] { 0f, 600f, 35.107605f, 2082.79858f, 334.230469f, 19.16078f, 12.9268255f },
            new[] { 0f, 900f, 84.06865f, 1883.52551f, 269.1556f, 57.18315f, 9.69941f },
            new[] { 0f, 1200f, 98.25943f, 1923.545f, -22.17026f, 37.9802933f, 6.69437456f },
            new[] { 0f, 1500f, 67.4657745f, 1958.26807f, -168.901367f, 22.6224728f, 11.0076036f },
            new[] { 1f, 300f, 0.0892731249f, 2039.65247f, 213.627914f, 29.4329987f, 14.017374f },
            new[] { 1f, 600f, 22.6175861f, 2060.60156f, 330.560974f, 21.764183f, 12.3079281f },
            new[] { 1f, 900f, 75.78638f, 1977.04517f, 503.8969f, 39.41217f, 11.8314714f },
            new[] { 1f, 1200f, 151.027374f, 1990.72522f, 691.8557f, 28.6611366f, 10.9230909f },
            new[] { 1f, 1500f, 225.722275f, 1962.06348f, 846.6177f, 32.5309944f, 9.739862f },
            new[] { 2f, 300f, 1.88557541f, 2079.64429f, 515.868042f, 81.0968f, 10.49714f },
            new[] { 2f, 600f, 202.196411f, 2063.2478f, 913.692566f, 83.95449f, 4.2711606f },
            new[] { 2f, 900f, 568.7496f, 1977.03235f, 1261.27954f, 83.16259f, 12.5294666f },
            new[] { 2f, 1200f, 947.9003f, 2102.306f, 1418.73975f, 61.7405472f, 7.118757f },
            new[] { 2f, 1500f, 1282.98364f, 2117.36035f, 1466.08972f, 56.23164f, 7.523169f },
        };

        [Test] public void Retracted_FliesExactlyAsBefore()
        {
            // Voo variado: solto, puxando, empurrando, estol com leme, pane do motor.
            for (int i = 0; i < AircraftCatalog.Count; i++)
            {
                var flaps = new FlapSystem(Clean(i));
                var sim = new FlightSim3D(flaps.Specs, flaps.Specs.TrimSpeedMs * 1.2f, 2000f) { Throttle = 0.6f };
                for (int k = 0; k < 1500; k++)
                {
                    float t = k * 0.02f;
                    if (k == 500) sim.EngineFailed = true;
                    flaps.Step(Dt, sim.Airspeed);
                    sim.S = flaps.Specs;
                    sim.Step(Dt, t < 4f ? 0f : t < 8f ? 0.5f : t < 14f ? -0.2f : t < 18f ? 1f : 0f,
                             t > 5f && t < 7f ? 0.6f : t > 9f && t < 11f ? -0.6f : 0f, t > 14f && t < 15f ? 0.3f : 0f);
                    foreach (float[] g in BeforeFlaps)
                    {
                        if ((int)g[0] != i || (int)g[1] != k + 1) continue;
                        string what = Name(i) + " passo " + (k + 1);
                        Assert.AreEqual(g[2], sim.Pos.x, 0.01f, what);
                        Assert.AreEqual(g[3], sim.Pos.y, 0.01f, what);
                        Assert.AreEqual(g[4], sim.Pos.z, 0.01f, what);
                        Assert.AreEqual(g[5], sim.Airspeed, 0.001f, what);
                        Assert.AreEqual(g[6], sim.AlphaDeg, 0.001f, what);
                    }
                }
            }
        }

        [Test] public void Retracted_UsesTheVerySameSheet_AlsoAfterLoweringAndRaising()
        {
            for (int i = 0; i < AircraftCatalog.Count; i++)
            {
                AircraftSpecs clean = Clean(i);
                float cl = clean.maxLiftCoefficient, cd = clean.parasiteDrag, trim = clean.trimAngleDeg, stall = clean.stallAngleDeg;
                var flaps = new FlapSystem(clean);
                flaps.Step(Dt, 40f);
                Assert.AreSame(clean, flaps.Specs, Name(i));
                while (flaps.Extend()) { }
                for (int k = 0; k < 1000; k++) flaps.Step(Dt, 30f);
                Assert.AreNotSame(clean, flaps.Specs, Name(i));
                while (flaps.Retract()) { }
                for (int k = 0; k < 1000; k++) flaps.Step(Dt, 30f);
                Assert.AreSame(clean, flaps.Specs, Name(i) + ": recolheu tudo = a ficha limpa de volta");
                Assert.AreEqual(new Vector4(cl, cd, trim, stall), new Vector4(clean.maxLiftCoefficient, clean.parasiteDrag, clean.trimAngleDeg, clean.stallAngleDeg), Name(i) + ": a ficha limpa nunca e alterada");
                Assert.AreEqual(0f, clean.flapLiftOffset);
            }
        }

        // ---------------- Estol ----------------

        [Test] public void EveryStage_LowersTheStallSpeed()
        {
            for (int i = 0; i < AircraftCatalog.Count; i++)
            {
                AircraftSpecs clean = Clean(i);
                float last = clean.StallSpeedMs;
                foreach (FlapStage f in clean.flaps)
                {
                    AircraftSpecs s = FlapModel.WithFlaps(clean, f.angleDeg);
                    Assert.Less(s.StallSpeedMs, last, Name(i) + " " + f.angleDeg);
                    last = s.StallSpeedMs;
                    // Logo abaixo do estol limpo a asa com flap ainda segura o peso.
                    float best = 0f, cl, cd;
                    for (float a = 0f; a < s.stallAngleDeg; a += 0.1f)
                    {
                        AeroMath.Coefficients(s, a, true, true, 0f, out cl, out cd);
                        best = Mathf.Max(best, cl);
                    }
                    Assert.Greater(AeroMath.LiftForce(1.01f * s.StallSpeedMs, best, s.wingAreaM2), s.massKg * AeroMath.Gravity, Name(i));
                }
                Assert.Less(last, 0.92f * clean.StallSpeedMs, Name(i) + ": todo baixado, estol pelo menos 8% mais lento");
            }
        }

        [Test] public void StallSpeeds_MatchTheManuals()
        {
            // POH 172S a 1.157 kg: 10 graus = 50 KCAS, 30 graus = 48 KCAS. Tolerancia 5%.
            AircraftSpecs high = Clean(AircraftCatalog.HighWing, 1157f);
            AssertWithin(50f * Kt, FlapModel.WithFlaps(high, 10f).StallSpeedMs, 0.05f, "Alvorada, 10 graus");
            AssertWithin(48f * Kt, Full(high).StallSpeedMs, 0.05f, "Alvorada, 30 graus");
            // MAN Archer: 45 KIAS a 1.157 kg. Tolerancia 10% (velocimetro impreciso perto do estol, como no estol limpo).
            AssertWithin(45f * Kt, Full(Clean(AircraftCatalog.Guarani, 1157f)).StallSpeedMs, 0.10f, "Guarani, 40 graus");
            // ENSAIO: 84 kt (buffet a 90, estol 6 kt depois), trem e flaps baixados; mesma massa do ensaio limpo. Tolerancia 5%.
            AssertWithin(84f * Kt, Full(Clean(AircraftCatalog.Carcara, 4065f)).StallSpeedMs, 0.05f, "Carcara, baixado");
        }

        [Test] public void LiftCurve_WithFlaps_HasNoJumps()
        {
            for (int i = 0; i < AircraftCatalog.Count; i++)
                for (float deg = 1f; deg <= FlapModel.MaxAngleDeg(Clean(i)); deg += 1f)
                {
                    AircraftSpecs s = FlapModel.WithFlaps(Clean(i), deg);
                    float last = AeroMath.LiftCoefficient(-40f, s);
                    for (float a = -40f; a <= 40f; a += 0.05f)
                    {
                        float cl = AeroMath.LiftCoefficient(a, s);
                        Assert.Less(Mathf.Abs(cl - last), 0.03f, Name(i) + " flap " + deg + ", angulo " + a);
                        last = cl;
                    }
                }
        }

        [Test] public void StallAid_WorksWithFlaps_FastProtects_SlowStalls()
        {
            for (int i = 0; i < AircraftCatalog.Count; i++)
                foreach (FlapStage f in Clean(i).flaps)
                {
                    AircraftSpecs s = FlapModel.WithFlaps(Clean(i), f.angleDeg);
                    float vs = s.StallSpeedMs, limit = HandlingModel.LimitedTargetAlphaDeg(1f, 1.3f * vs, s);
                    string what = Name(i) + " flap " + f.angleDeg;
                    Assert.Less(limit, s.stallAngleDeg, what);
                    Assert.IsTrue(HandlingModel.StallWarning(limit, s), what + ": a buzina toca antes");
                    Assert.IsFalse(HandlingModel.StallWarning(s.trimAngleDeg, s), what + ": de manche solto a buzina nao toca");

                    foreach (float ratio in new[] { 1.4f, 1.7f })
                        foreach (float roll in new[] { 0f, 1f })
                        {
                            var fast = new FlightSim3D(s, vs * ratio, 3000f) { Throttle = 1f, GearDown = true };
                            for (int k = 0; k < 500 && fast.Airspeed >= s.stallLimiterFullSpeedRatio * vs; k++)
                            {
                                fast.Step(Dt, 1f, roll, 0f);
                                Assert.LessOrEqual(fast.AlphaDeg, s.stallAngleDeg, what + ": rapido nao estola, " + ratio);
                            }
                        }
                    var slow = new FlightSim3D(s, vs * 1.3f, 3000f) { GearDown = true };
                    float depth = 0f;
                    for (int k = 0; k < 500; k++) { slow.Step(Dt, 1f, 0f, 0f); depth = Mathf.Max(depth, slow.StallDepth); }
                    Assert.Greater(depth, 0.2f, what + ": devagar, puxar tudo ainda estola");
                }
        }

        // ---------------- Planeio e aproximacao ----------------

        [Test] public void EveryStage_GlidesSteeperAndSlower()
        {
            for (int i = 0; i < AircraftCatalog.Count; i++)
            {
                AircraftSpecs clean = Clean(i);
                Vector2 last = Glide(clean);
                float cleanRatio = last.y;
                foreach (FlapStage f in clean.flaps)
                {
                    AircraftSpecs s = FlapModel.WithFlaps(clean, f.angleDeg);
                    Vector2 g = Glide(s);
                    string what = Name(i) + " flap " + f.angleDeg;
                    Assert.Less(g.y, last.y, what + ": desce mais ingreme");
                    Assert.Less(g.x, last.x, what + ": e mais devagar, de manche solto");
                    Assert.That(g.x / s.StallSpeedMs, Is.InRange(1.2f, 1.42f), what + ": manche solto = velocidade segura de aproximacao");
                    last = g;
                }
                Assert.Less(last.y, 0.75f * cleanRatio, Name(i) + ": todo baixado, planeio pelo menos 25% mais curto");
            }
        }

        [Test] public void Guarani_FullFlapGlide_MatchesSheet()
        {
            // Ficha (CALC): 33 m/s com 40 graus = 6,2:1. Tolerancia 10%.
            AircraftSpecs s = Full(Clean(AircraftCatalog.Guarani));
            const float v = 33f;
            float need = s.massKg * AeroMath.Gravity / (AeroMath.DynamicPressure(v) * s.wingAreaM2), cl = 0f, cd = 1f;
            for (float a = -5f; a < s.stallAngleDeg && cl < need; a += 0.02f) AeroMath.Coefficients(s, a, true, true, 0f, out cl, out cd);
            AssertWithin(6.2f, cl / cd, 0.10f, "L/D com flaps 40 a 33 m/s");
        }

        [Test] public void Carcara_FlapApproachSpeed_MatchesFlightTest()
        {
            // ENSAIO: final a 110 kt com flaps, 100 kt na cabeceira. Manche solto do jogo entre os dois, +-5%.
            float v = Glide(Full(Clean(AircraftCatalog.Carcara))).x / Kt;
            Assert.That(v, Is.InRange(95f, 115.5f), "kt");
        }

        [Test] public void LoweringFlaps_Balloons_ButStaysSafe()
        {
            // Baixar tudo de uma vez no planeio: o aviao sobe um pouco (como no real), sem estolar, sem passar de 2,5 g
            // e sem contar como manobra brusca (0,9 rad/s).
            var gain = new float[AircraftCatalog.Count];
            for (int i = 0; i < AircraftCatalog.Count; i++)
            {
                var flaps = new FlapSystem(Clean(i));
                AircraftSpecs clean = flaps.Specs;
                var with = new FlightSim2D(clean, clean.TrimSpeedMs, 1500f) { EngineFailed = true };
                with.Run(60f, Dt, 0f);
                var without = new FlightSim2D(clean, clean.TrimSpeedMs, 1500f) { EngineFailed = true };
                without.Run(60f, Dt, 0f);
                while (flaps.Extend()) { }
                for (int k = 0; k < 1500; k++)
                {
                    flaps.Step(Dt, with.Airspeed);
                    with.S = flaps.Specs;
                    float cl, cd;
                    AeroMath.Coefficients(with.S, with.AlphaDeg, true, true, 0f, out cl, out cd);
                    Assert.Less(AeroMath.LiftForce(with.Airspeed, cl, clean.wingAreaM2), 2.5f * clean.massKg * AeroMath.Gravity, Name(i));
                    with.Step(Dt, 0f); without.Step(Dt, 0f);
                    gain[i] = Mathf.Max(gain[i], with.H - without.H);
                    Assert.Less(Mathf.Abs(with.Q), 0.9f, Name(i));
                    Assert.Less(with.AlphaDeg, with.S.stallAngleDeg, Name(i) + ": nao estola sozinho");
                }
                TestContext.Out.WriteLine(Name(i) + ": sobe " + gain[i].ToString("0.0") + " m acima do planeio limpo");
                Assert.Greater(gain[i], 0.5f, Name(i));
            }
        }

        // ---------------- Pouso ----------------

        [Test] public void EveryAircraft_LandsShorterWithFlaps()
        {
            for (int i = 0; i < AircraftCatalog.Count; i++)
            {
                AircraftSpecs clean = Clean(i), full = Full(clean);
                foreach (float boost in new[] { 1f, clean.brakeGameBoost })
                    Assert.Less(LandingRoll(full, full.StallSpeedMs, boost), 0.95f * LandingRoll(clean, clean.StallSpeedMs, boost), Name(i) + ": corrida no chao");
                Assert.Less(LandingDistance(full), 0.85f * LandingDistance(clean), Name(i) + ": distancia desde 15 m");
            }
        }

        [Test] public void Alvorada_NoFlapPenalty_MatchesPOH()
        {
            // POH 172S (tabela de pouso): sem flaps, contar 35% a mais de distancia. Tolerancia 20%.
            AircraftSpecs clean = Clean(AircraftCatalog.HighWing, 1157f);
            AssertWithin(1.35f, LandingDistance(clean) / LandingDistance(Full(clean)), 0.20f, "pouso sem flap / com flap");
        }

        [Test] public void GroundEffect_StillWorksWithFlaps()
        {
            for (int i = 0; i < AircraftCatalog.Count; i++)
            {
                AircraftSpecs s = Full(Clean(i));
                float phi = AeroMath.GroundEffectInducedScale(1.2f, s.WingSpanM), clFar, cdFar, clNear, cdNear;
                AeroMath.Coefficients(s, s.trimAngleDeg, true, true, 0f, out clFar, out cdFar);
                AeroMath.Coefficients(s, s.trimAngleDeg, true, true, 0f, out clNear, out cdNear, phi);
                Assert.AreEqual(clFar, clNear, 1e-6f);
                Assert.AreEqual((1f - phi) * s.inducedDragFactor * clFar * clFar, cdFar - cdNear, 1e-4f, Name(i));
            }
        }

        // ---------------- Alavanca, tempo e limite de velocidade ----------------

        [Test] public void Lever_MovesOneStageAtATime_AndTakesTime()
        {
            int[] stages = { 3, 3, 1 };
            for (int i = 0; i < AircraftCatalog.Count; i++)
            {
                var flaps = new FlapSystem(Clean(i));
                Assert.AreEqual(stages[i], flaps.StageCount, Name(i));
                Assert.IsFalse(flaps.Retract(), "ja recolhido");
                for (int k = 1; k <= stages[i]; k++) { Assert.IsTrue(flaps.Extend()); Assert.AreEqual(k, flaps.Stage); }
                Assert.IsFalse(flaps.Extend(), "ja no ultimo");
                Assert.AreEqual(0f, flaps.Position, "a alavanca mexe na hora, o flap nao");
                float t = 0f, last = 0f;
                while (flaps.Position < 1f && t < 30f)
                {
                    flaps.Step(Dt, 30f);
                    t += Dt;
                    Assert.GreaterOrEqual(flaps.Position, last);
                    last = flaps.Position;
                }
                AssertWithin(Clean(i).flapTravelSeconds, t, 0.05f, Name(i) + ": tempo ate o fim (s)");
                flaps.Reset();
                Assert.AreEqual(0, flaps.Stage);
                Assert.AreEqual(0f, flaps.Position);
                flaps.Step(Dt, 30f);
                Assert.AreEqual(0f, flaps.Position, "depois de recomecar fica recolhido");
            }
            Assert.Less(Clean(AircraftCatalog.Guarani).flapTravelSeconds, Clean(AircraftCatalog.HighWing).flapTravelSeconds, "alavanca manual e mais rapida que motor eletrico");
        }

        [Test] public void AboveTheLimit_TheWindPushesTheFlapBack()
        {
            for (int i = 0; i < AircraftCatalog.Count; i++)
            {
                var flaps = new FlapSystem(Clean(i));
                while (flaps.Extend()) { }
                float vfe = flaps.LimitKmh / 3.6f;
                for (int k = 0; k < 1000; k++) flaps.Step(Dt, 0.99f * vfe);
                Assert.IsFalse(flaps.Overspeed, Name(i));
                Assert.AreEqual(1f, flaps.Position, 1e-4f, Name(i) + ": ate o limite desce tudo");
                for (int k = 0; k < 1000; k++) flaps.Step(Dt, 1.3f * vfe);
                Assert.IsTrue(flaps.Overspeed, Name(i));
                Assert.Less(flaps.Position, 0.7f, Name(i) + ": rapido demais, o flap recua");
                // Nao vira um freio aereo de alta velocidade: a forca do flap nao cresce mais acima do limite.
                AircraftSpecs clean = Clean(i);
                float atLimit = AeroMath.DynamicPressure(vfe) * (Full(clean).parasiteDrag - clean.parasiteDrag);
                float above = AeroMath.DynamicPressure(1.3f * vfe) * (flaps.Specs.parasiteDrag - clean.parasiteDrag);
                Assert.LessOrEqual(above, atLimit * 1.05f, Name(i));
                for (int k = 0; k < 1000; k++) flaps.Step(Dt, 0.9f * vfe);
                Assert.AreEqual(1f, flaps.Position, 1e-4f, Name(i) + ": desacelerou, volta ao estagio pedido");
                flaps.Reset();
                Assert.AreEqual(0f, flaps.LimitKmh);
            }
            // Alvorada: o primeiro estagio pode ser usado mais rapido que os outros (POH: 110 e 85 KIAS).
            AircraftSpecs h = Clean(AircraftCatalog.HighWing);
            Assert.AreEqual(10f, FlapModel.AllowedAngleDeg(h, 1, 190f / 3.6f), 1e-4f);
            Assert.Less(FlapModel.AllowedAngleDeg(h, 3, 190f / 3.6f), 30f);
        }

        [Test] public void BadNumbers_StayFinite()
        {
            var s = new AircraftSpecs { flapTravelSeconds = float.NaN, flaps = new[] {
                new FlapStage(float.NaN, float.NaN, float.NaN, 90f, float.NaN, float.NaN), new FlapStage(-5f, 0f, -1f, -3f, 0f, -10f) } };
            s.Sanitize();
            var flaps = new FlapSystem(s);
            while (flaps.Extend()) { }
            foreach (float v in new[] { 0f, float.NaN, 500f, 30f })
                for (int k = 0; k < 10; k++)
                {
                    flaps.Step(k * 0.05f, v);
                    float cl, cd;
                    AeroMath.Coefficients(flaps.Specs, 8f, true, true, 1f, out cl, out cd);
                    Assert.IsFalse(float.IsNaN(cl + cd + flaps.Position + flaps.Specs.StallSpeedMs + flaps.Specs.TrimSpeedMs), "v=" + v);
                }
            // Aviao sem flaps: a alavanca nao faz nada.
            var none = new FlapSystem(new AircraftSpecs());
            Assert.AreEqual(0, none.StageCount);
            Assert.IsFalse(none.Extend());
            none.Step(Dt, 40f);
            Assert.AreEqual(0f, none.Position);
        }

        // ---------------- Fases ----------------

        /// <summary>Voa a fase em linha reta, manche solto; baixa flap e trem (e freio aereo, se pedido) ao passar de flapHeightM. Devolve onde chega ao chao (z).</summary>
        static float FlyPhase(FaseConfig f, float flapHeightM, bool airbrake, out AircraftSpecs atEnd)
        {
            var flaps = new FlapSystem(Clean(f.aircraftModel));
            AircraftSpecs clean = flaps.Specs;
            float air = Mathf.Max(f.startSpeedKmh / 3.6f, clean.TrimSpeedMs);
            // O vento sopra de 330 graus: de frente na pista. Mais forte no alto: usa 1,4 x o vento a 6 m.
            float wind = f.windMs * 1.4f;
            var sim = new FlightSim2D(clean, air - wind, f.startAltitude) { X = f.startZ, WindX = -wind, Throttle = f.startThrottle, GearDown = !clean.retractableGear };
            while (sim.H > 1.2f && sim.Time < 400f)
            {
                sim.EngineFailed = sim.Time >= f.failureSeconds;
                if (sim.H < flapHeightM && sim.EngineFailed) 
                {
                    while (flaps.Extend()) { }
                    sim.GearDown = true;
                    if (airbrake) sim.Airbrake = Mathf.MoveTowards(sim.Airbrake, 1f, Dt / clean.airbrakeDeployTime);
                }
                if (sim.H < 100f) sim.GearDown = true;
                flaps.Step(Dt, sim.Airspeed);
                sim.S = flaps.Specs;
                sim.Step(Dt, 0f);
            }
            atEnd = flaps.Specs;
            return sim.X;
        }

        [Test] public void EveryPhase_IsPossible_WithAndWithoutFlaps()
        {
            FaseConfig[] all = Resources.LoadAll<FaseConfig>("Fases");
            Assert.Greater(all.Length, 0);
            foreach (FaseConfig f in all)
            {
                float start = f.runwayCenterZ - f.runwayLength / 2f, end = start + f.runwayLength;
                AircraftSpecs s;
                float noFlap = FlyPhase(f, -1f, false, out s);
                Assert.Greater(noFlap, start, f.name + ": sem flap o planeio alcanca a pista (como antes)");
                // Existe um momento de baixar tudo que toca na primeira metade da pista e para antes do fim?
                float bestHeight = -1f, bestTouch = 0f, bestStop = 0f;
                bool brakeUsed = false;
                foreach (bool airbrake in new[] { false, true })
                for (float h = 1.2f * f.startAltitude; h > 5f && bestHeight < 0f; h -= 5f)
                {
                    float touch = FlyPhase(f, h, airbrake, out s);
                    float stop = touch + LandingRoll(s, 1.2f * s.StallSpeedMs, s.brakeGameBoost, f.windMs * 0.8f);
                    if (touch < start || touch > start + f.runwayLength / 2f || stop > end) continue;
                    bestHeight = h; bestTouch = touch; bestStop = stop; brakeUsed = airbrake;
                }
                TestContext.Out.WriteLine(f.name + ": sem flap chega " + (noFlap - start).ToString("0") + " m depois do inicio da pista de " + f.runwayLength + " m; flap todo a " +
                    bestHeight.ToString("0") + " m de altura" + (brakeUsed ? " + freio aereo" : "") + ": toca a " + (bestTouch - start).ToString("0") + " m e para a " + (bestStop - start).ToString("0") + " m");
                Assert.Greater(bestHeight, 0f, f.name + ": tem que existir um pouso com flap");
            }
        }
    }
}
