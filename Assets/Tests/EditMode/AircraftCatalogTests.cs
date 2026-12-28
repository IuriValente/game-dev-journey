using NUnit.Framework;
using UnityEngine;
using Aviao.Data;
using Aviao.Flight;
using Aviao.Scoring;

namespace Aviao.Tests
{
    /// <summary>
    /// "Manual x jogo" para CADA aviao do catalogo (AircraftCatalog), com o mesmo simulador de passo fixo
    /// dos testes do Guarani (FlightSim2D = mesmas contas do jogo). Fontes e confianca: docs/fisica-voo.md, secao 6.
    /// FAB = fabricante (site/POH); ENSAIO = ensaio em voo publicado; CALC = conta; EST. = estimativa.
    /// </summary>
    public class AircraftCatalogTests
    {
        const float Dt = 0.02f;
        const float Kt = 0.5144f; // 1 no em m/s

        static AircraftSpecs Spec(int model, float massKg = 0f)
        {
            var s = AircraftCatalog.Create(model);
            if (massKg > 0f) s.massKg = massKg;
            return s;
        }

        static void AssertWithin(float expected, float actual, float fraction, string what)
        {
            float err = Mathf.Abs(actual - expected) / Mathf.Abs(expected);
            Assert.LessOrEqual(err, fraction,
                what + ": jogo " + actual.ToString("0.00") + " x esperado " + expected.ToString("0.00") +
                " (erro " + (err * 100f).ToString("0.0") + "%, tolerancia " + (fraction * 100f).ToString("0") + "%)");
        }

        // ---------------- Simulacoes auxiliares ----------------

        // A oscilacao lenta de velocidade/altura (fugoide) de um aviao limpo e rapido como o Carcara tem
        // periodo de ~30 s e quase nao amortece: por isso espera 150 s e mede a media de 100 s (~3 periodos).
        const float SettleS = 150f, MeasureS = 100f;

        /// <summary>Planeio de manche solto, motor parado. Devolve (velocidade media do ar, razao de planeio).</summary>
        static Vector2 Glide(AircraftSpecs s, bool gearDown)
        {
            var sim = new FlightSim2D(s, s.TrimSpeedMs, 4000f) { EngineFailed = true, GearDown = gearDown };
            sim.Run(SettleS, Dt, 0f);
            float x0 = sim.X, h0 = sim.H, sum = 0f;
            int n = Mathf.RoundToInt(MeasureS / Dt);
            for (int i = 0; i < n; i++) { sim.Step(Dt, 0f); sum += sim.Airspeed; }
            return new Vector2(sum / n, (sim.X - x0) / (h0 - sim.H));
        }

        /// <summary>Razao de subida (m/s) com potencia total e manche solto.</summary>
        static float Climb(AircraftSpecs s, bool gearDown)
        {
            var sim = new FlightSim2D(s, s.TrimSpeedMs, 300f) { Throttle = 1f, GearDown = gearDown };
            sim.Run(SettleS, Dt, 0f);
            float h0 = sim.H;
            sim.Run(MeasureS, Dt, 0f);
            return (sim.H - h0) / MeasureS;
        }

        /// <summary>Maior velocidade (m/s) em que o empuxo maximo ainda vence o arrasto em voo nivelado.</summary>
        static float MaxLevelSpeed(AircraftSpecs s, bool gearDown)
        {
            float w = s.massKg * AeroMath.Gravity, best = 0f;
            float cd0 = s.parasiteDrag + (gearDown ? s.gearDragIncrement : 0f);
            for (float v = 20f; v < 250f; v += 0.1f)
            {
                float q = AeroMath.DynamicPressure(v);
                float cl = w / (q * s.wingAreaM2);
                float cd = cd0 + s.inducedDragFactor * cl * cl;
                if (AeroMath.PropThrustN(1f, v, s) >= q * s.wingAreaM2 * cd) best = v;
            }
            return best;
        }

        /// <summary>
        /// Corrida no chao com freio total desde o toque, nariz no chao (angulo 0), motor em marcha lenta (sem empuxo).
        /// Mesmas contas do jogo: arrasto do aviao + atrito x (peso - sustentacao).
        /// </summary>
        static float LandingRoll(AircraftSpecs s, float touchdownMs)
        {
            float v = touchdownMs, x = 0f;
            float mu = s.rollingFrictionCoefficient + s.brakeFrictionCoefficient;
            while (v > 0.3f && x < 5000f)
            {
                float cl, cd;
                AeroMath.Coefficients(s, 0f, true, false, 0f, out cl, out cd);
                float q = AeroMath.DynamicPressure(v);
                float a = q * s.wingAreaM2 * cd / s.massKg + AeroMath.WheelFrictionDecel(mu, q * s.wingAreaM2 * cl, s.massKg);
                v -= a * Dt;
                x += Mathf.Max(v, 0f) * Dt;
            }
            return x;
        }

        [Test] public void GameBrakeBoost_ShortensLandingRoll_OnAllPlanes()
        {
            for (int i = 0; i < AircraftCatalog.Count; i++)
            {
                var s = Spec(i);
                float manual = LandingRoll(s, s.StallSpeedMs);
                s.brakeFrictionCoefficient *= s.brakeGameBoost; // a mesma conta que o AircraftController faz
                Assert.Less(LandingRoll(s, s.StallSpeedMs), manual * 0.8f, "aviao " + i);
            }
        }

        static float SteadyRoll(AircraftSpecs s, float v)
        {
            float wz = 0f;
            for (int i = 0; i < 500; i++)
            {
                var st = new HandlingState { airspeedMs = v, alphaDeg = 3f, rollIn = 1f, tail = 1f, angularVelocityLocal = new Vector3(0f, 0f, wz) };
                wz += HandlingModel.AngularAcceleration(st, s).z * Dt;
            }
            return Mathf.Abs(wz) * Mathf.Rad2Deg;
        }

        /// <summary>Nao confere nada: imprime a tabela "manual x jogo" (aparece no resultado do teste) para a documentacao.</summary>
        [Test] public void Report_PrintsMeasuredValues()
        {
            for (int i = 0; i < AircraftCatalog.Count; i++)
            {
                var s = Spec(i);
                bool fixedGear = !s.retractableGear;
                var heavy = Spec(i, i == AircraftCatalog.Carcara ? s.massKg : 1157f);
                Vector2 g = Glide(heavy, fixedGear);
                TestContext.Out.WriteLine(AircraftCatalog.DisplayName(i) +
                    ": estol(jogo) " + s.StallSpeedMs.ToString("0.0") + " m/s; estol(pesado) " + heavy.StallSpeedMs.ToString("0.0") +
                    "; planeio(pesado) " + g.x.ToString("0.0") + " m/s " + g.y.ToString("0.0") + ":1" +
                    "; subida(pesado) " + Climb(heavy, fixedGear).ToString("0.00") + " m/s" +
                    "; subida(jogo) " + Climb(s, fixedGear).ToString("0.00") +
                    "; vmax " + MaxLevelSpeed(s, fixedGear).ToString("0.0") + " m/s" +
                    "; rolagem a 70 m/s " + SteadyRoll(s, 70f).ToString("0") + " graus/s" +
                    "; trim " + s.TrimSpeedMs.ToString("0.0") + " m/s");
            }
            TestContext.Out.WriteLine("corridas: Guarani " + LandingRoll(Spec(0, 1157f), 45f * Kt).ToString("0") +
                " m; asa alta " + LandingRoll(Spec(1, 1157f), 48f * Kt).ToString("0") +
                " m; Carcara " + LandingRoll(Spec(2, 3915f), 100f * Kt).ToString("0") + " m");
            Assert.Pass();
        }

        // ---------------- Catalogo ----------------

        [Test] public void Catalog_HasThreeDistinctAircraft_AndSanitizeKeepsThem()
        {
            Assert.AreEqual(3, AircraftCatalog.Count);
            Assert.AreEqual(AircraftCatalog.Count, AircraftCatalog.DisplayNames.Length);
            for (int i = 0; i < AircraftCatalog.Count; i++)
            {
                var a = AircraftCatalog.Create(i);
                var b = AircraftCatalog.Create(i);
                b.Sanitize();
                Assert.AreEqual(a.massKg, b.massKg, "Sanitize nao pode mudar uma ficha valida");
                Assert.AreEqual(a.maxLiftCoefficient, b.maxLiftCoefficient);
                Assert.AreNotSame(a, b, "cada chamada devolve uma copia propria");
            }
            Assert.AreNotEqual(Spec(0).massKg, Spec(2).massKg);
            Assert.AreNotEqual(Spec(0).wingAreaM2, Spec(1).wingAreaM2);
            // Fora da faixa: vira o mais proximo (nunca quebra).
            Assert.AreEqual(Spec(0).massKg, AircraftCatalog.Create(-5).massKg);
            Assert.AreEqual(Spec(2).massKg, AircraftCatalog.Create(99).massKg);
        }

        [Test] public void Guarani_InCatalog_IsTheCalibratedDefault()
        {
            var d = new AircraftSpecs();
            var g = Spec(AircraftCatalog.Guarani);
            Assert.AreEqual(d.massKg, g.massKg);
            Assert.AreEqual(d.parasiteDrag, g.parasiteDrag);
            Assert.AreEqual(d.trimAngleDeg, g.trimAngleDeg);
        }

        [Test] public void OnlyTheCarcara_HasRetractableGear()
        {
            Assert.IsFalse(Spec(AircraftCatalog.Guarani).retractableGear, "Guarani/Archer: trem fixo");
            Assert.IsFalse(Spec(AircraftCatalog.HighWing).retractableGear, "172S: trem fixo (FAB)");
            Assert.IsTrue(Spec(AircraftCatalog.Carcara).retractableGear, "Super Tucano: trem retratil (FAB)");
        }

        // ---------------- Estol (+-5%) ----------------

        [Test] public void Stall_HighWing_MatchesPOH()
        {
            // POH 172S: estol flaps em cima, 53 KCAS a 2.550 lb (1.157 kg).
            AssertWithin(53f * Kt, Spec(AircraftCatalog.HighWing, 1157f).StallSpeedMs, 0.05f, "Vs1 asa alta (m/s)");
        }

        [Test] public void Stall_Carcara_MatchesFlightTest()
        {
            // ENSAIO: estol limpo, manche todo atras, 94 kt a 4.065 kg -> 4.000 kg pela raiz da massa.
            AssertWithin(94f * Kt * Mathf.Sqrt(4000f / 4065f), Spec(AircraftCatalog.Carcara).StallSpeedMs, 0.05f, "Vs1 Carcara (m/s)");
        }

        [Test] public void Stall_FullAftStick_StallsEveryAircraft()
        {
            for (int i = 0; i < AircraftCatalog.Count; i++)
            {
                var s = Spec(i);
                var sim = new FlightSim2D(s, s.TrimSpeedMs, 2000f) { EngineFailed = true, GearDown = !s.retractableGear };
                float peak = sim.H, low = float.MaxValue;
                for (int k = 0; k < 900; k++)
                {
                    sim.Step(Dt, 1f);
                    if (sim.H > peak) { peak = sim.H; low = sim.H; }
                    low = Mathf.Min(low, sim.H);
                }
                Assert.Greater(sim.MaxStallDepth, 0.2f, AircraftCatalog.DisplayName(i) + ": puxar tudo e segurar tem que estolar");
                Assert.Greater(peak - low, 20f, AircraftCatalog.DisplayName(i) + ": o estol perde altura");
                Assert.IsFalse(float.IsNaN(sim.H) || float.IsNaN(sim.Vx));
            }
        }

        // ---------------- Planeio (+-5% velocidade, +-10% razao) ----------------

        [Test] public void Glide_HighWing_MatchesPOH()
        {
            // POH 172S: melhor planeio 68 KIAS a 1.157 kg; 1,5 NM por 1.000 ft = 9,1:1 (helice em molinete, flaps em cima).
            Vector2 g = Glide(Spec(AircraftCatalog.HighWing, 1157f), true);
            AssertWithin(68f * Kt, g.x, 0.05f, "velocidade de planeio asa alta (m/s)");
            AssertWithin(9.1f, g.y, 0.10f, "razao de planeio asa alta");
        }

        [Test] public void Glide_Carcara_MatchesCalculation()
        {
            // Sem dado oficial: CALC (CD0 limpo 0,020 + helice embandeirada 0,002; k = 0,0622) = 13,5:1 a ~74,5 m/s (145 kt).
            Vector2 g = Glide(Spec(AircraftCatalog.Carcara), false);
            AssertWithin(74.5f, g.x, 0.05f, "velocidade de planeio Carcara (m/s)");
            AssertWithin(13.5f, g.y, 0.10f, "razao de planeio Carcara (trem recolhido)");
            // Com o trem baixado o planeio piora bastante (~10:1): baixar o trem cedo encurta o alcance.
            Vector2 down = Glide(Spec(AircraftCatalog.Carcara), true);
            Assert.Less(down.y, g.y * 0.85f, "trem baixado tem que encurtar o planeio");
        }

        // ---------------- Subida (+-15%) ----------------

        [Test] public void Climb_HighWing_MatchesManufacturer()
        {
            // FAB: 730 ft/min = 3,71 m/s ao nivel do mar, peso maximo.
            AssertWithin(3.71f, Climb(Spec(AircraftCatalog.HighWing, 1157f), true), 0.15f, "subida asa alta (m/s)");
        }

        [Test] public void Climb_Carcara_MatchesManufacturer()
        {
            // FAB (Jane's): 16,4 m/s (3.230 ft/min). Peso da medicao nao publicado: comparado no peso do jogo.
            AssertWithin(16.4f, Climb(Spec(AircraftCatalog.Carcara), false), 0.15f, "subida Carcara (m/s)");
        }

        // ---------------- Velocidade maxima (+-10%) ----------------

        [Test] public void MaxSpeed_HighWing_MatchesManufacturer()
        {
            // FAB: cruzeiro maximo 124 KTAS (o jogo nao muda a densidade com a altitude: comparado ao nivel do mar).
            AssertWithin(124f * Kt, MaxLevelSpeed(Spec(AircraftCatalog.HighWing), true), 0.10f, "velocidade maxima asa alta (m/s)");
        }

        [Test] public void MaxSpeed_Carcara_MatchesManufacturer()
        {
            // FAB: 590 km/h (320 kt), trem recolhido.
            AssertWithin(590f / 3.6f, MaxLevelSpeed(Spec(AircraftCatalog.Carcara), false), 0.10f, "velocidade maxima Carcara (m/s)");
        }

        // ---------------- Corrida de pouso (+-20%) ----------------

        [Test] public void LandingRoll_Guarani_MatchesManual()
        {
            // MAN Archer: 920 ft = 280 m a 1.157 kg, freio maximo; toque na velocidade de estol de pouso (45 KIAS).
            AssertWithin(280f, LandingRoll(Spec(AircraftCatalog.Guarani, 1157f), 45f * Kt), 0.20f, "corrida de pouso Guarani (m)");
        }

        [Test] public void LandingRoll_HighWing_MatchesManufacturer()
        {
            // FAB: 575 ft = 175 m a 1.157 kg; toque no estol de pouso (48 KCAS).
            AssertWithin(175f, LandingRoll(Spec(AircraftCatalog.HighWing, 1157f), 48f * Kt), 0.20f, "corrida de pouso asa alta (m)");
        }

        [Test] public void LandingRoll_Carcara_IsPlausible()
        {
            // Sem dado oficial. ENSAIO: 100 kt na cabeceira; fonte secundaria: ~860 m de pouso (com a parte no ar).
            float roll = LandingRoll(Spec(AircraftCatalog.Carcara, 3915f), 100f * Kt);
            Assert.That(roll, Is.InRange(400f, 700f), "corrida de pouso Carcara (m), EST.");
        }

        // ---------------- Comparacoes entre avioes ----------------

        [Test] public void Carcara_IsFasterAndMoreAgile_ThanTheLightPlanes()
        {
            var car = Spec(AircraftCatalog.Carcara);
            for (int i = 0; i < AircraftCatalog.Count; i++)
            {
                if (i == AircraftCatalog.Carcara) continue;
                var light = Spec(i);
                string n = AircraftCatalog.DisplayName(i);
                Assert.Greater(MaxLevelSpeed(car, false), 2f * MaxLevelSpeed(light, true), "Carcara mais de 2x mais rapido que " + n);
                Assert.Greater(SteadyRoll(car, 70f), 2f * SteadyRoll(light, 70f), "Carcara rola mais de 2x mais rapido que " + n + " na mesma velocidade");
                Assert.Greater(Climb(car, false), 3f * Climb(light, true), "Carcara sobe mais de 3x mais rapido que " + n);
                Assert.Greater(car.StallSpeedMs, 1.5f * light.StallSpeedMs, "em troca, o Carcara estola bem mais rapido que " + n);
            }
        }

        [Test] public void HighWing_IsMoreStableInRoll_ThanTheGuarani()
        {
            // Asa alta: mais efeito diedro (derrapando, a asa baixa volta mais forte) e rolagem um pouco mais lenta.
            Assert.Greater(Spec(AircraftCatalog.HighWing).dihedralEffect, Spec(AircraftCatalog.Guarani).dihedralEffect);
            Assert.Less(SteadyRoll(Spec(AircraftCatalog.HighWing), 51.4f), SteadyRoll(Spec(AircraftCatalog.Guarani), 51.4f));
        }

        [Test] public void Roll_Carcara_MatchesFlightTest()
        {
            // ENSAIO: giro completo (360 graus) com aileron todo a 200 kt em menos de 3 s.
            var s = Spec(AircraftCatalog.Carcara);
            float wz = 0f, angle = 0f, t = 0f, v = 200f * Kt;
            while (angle < 360f && t < 10f)
            {
                var st = new HandlingState { airspeedMs = v, alphaDeg = 2f, rollIn = 1f, tail = 1f, angularVelocityLocal = new Vector3(0f, 0f, wz) };
                wz += HandlingModel.AngularAcceleration(st, s).z * Dt;
                angle += Mathf.Abs(wz) * Mathf.Rad2Deg * Dt;
                t += Dt;
            }
            Assert.That(t, Is.InRange(2f, 3f), "tempo para um giro completo a 200 kt (s)");
        }

        // ---------------- Estabilidade numerica ----------------

        [Test] public void EveryAircraft_IsStableWithVariableTimeStep()
        {
            for (int i = 0; i < AircraftCatalog.Count; i++)
            {
                var s = Spec(i);
                var sim = new FlightSim2D(s, s.TrimSpeedMs * 1.1f, 3000f) { EngineFailed = true, GearDown = !s.retractableGear };
                var rng = new System.Random(11 + i);
                for (int k = 0; k < 6000; k++) sim.Step(0.005f + 0.035f * (float)rng.NextDouble(), 0f);
                Assert.IsFalse(float.IsNaN(sim.H) || float.IsNaN(sim.Vx), AircraftCatalog.DisplayName(i));
                AssertWithin(s.TrimSpeedMs, sim.Airspeed, 0.08f, AircraftCatalog.DisplayName(i) + ": velocidade com dt variavel");
            }
        }

        [Test] public void EveryAircraft_HandlingIsFinite_AtExtremes()
        {
            for (int i = 0; i < AircraftCatalog.Count; i++)
            {
                var s = Spec(i);
                foreach (float v in new[] { 0f, 0.3f, float.NaN, 400f })
                    foreach (float a in new[] { -180f, -45f, 0f, 30f, 90f })
                    {
                        var st = new HandlingState { airspeedMs = v, alphaDeg = a, betaRad = 1.2f, tail = 1f, pitchIn = 1f, rollIn = 1f, yawIn = -1f,
                            angularVelocityLocal = new Vector3(15f, 15f, -15f), gustRollRate = 3f };
                        Vector3 acc = HandlingModel.AngularAcceleration(st, s);
                        Assert.IsFalse(float.IsNaN(acc.x + acc.y + acc.z) || float.IsInfinity(acc.x + acc.y + acc.z));
                    }
                Assert.IsFalse(float.IsNaN(AeroMath.PropThrustN(1f, 0f, s)));
            }
        }

        // ---------------- Efeito solo e atrito das rodas ----------------

        [Test] public void GroundEffect_FollowsMcCormick()
        {
            // Ficha do Guarani: asa a 0,9 m do chao, envergadura 10,8 m -> phi = 0,64.
            Assert.AreEqual(0.64f, AeroMath.GroundEffectInducedScale(0.9f, 10.8f), 0.01f);
            Assert.Greater(AeroMath.GroundEffectInducedScale(10.8f, 10.8f), 0.99f, "a uma envergadura ja quase nao ha efeito");
            Assert.AreEqual(1f, AeroMath.GroundEffectInducedScale(0.9f, 10.8f, 0f), 1e-6f, "forca 0 desliga");
            Assert.AreEqual(0f, AeroMath.GroundEffectInducedScale(-1f, 10.8f), 1e-6f, "altura negativa nao gera NaN");
            Assert.AreEqual(1f, AeroMath.GroundEffectInducedScale(float.NaN, 10.8f), 1e-6f);
            Assert.AreEqual(1f, AeroMath.GroundEffectInducedScale(1f, 0f), 1e-6f);
            // Menos arrasto induzido perto do chao = o aviao "flutua" na arredondada.
            var s = Spec(AircraftCatalog.Guarani);
            float clA, cdFar, cdNear;
            AeroMath.Coefficients(s, 10f, true, false, 0f, out clA, out cdFar);
            AeroMath.Coefficients(s, 10f, true, false, 0f, out clA, out cdNear, 0.64f);
            Assert.Less(cdNear, cdFar);
        }

        [Test] public void WheelFriction_DependsOnWeightOnWheels()
        {
            // Parado: todo o peso nas rodas. Com a asa sustentando tudo: freio nao "pega".
            Assert.AreEqual(0.5f * AeroMath.Gravity, AeroMath.WheelFrictionDecel(0.5f, 0f, 1000f), 1e-4f);
            Assert.AreEqual(0f, AeroMath.WheelFrictionDecel(0.5f, 1000f * AeroMath.Gravity * 1.2f, 1000f), 1e-6f);
            Assert.AreEqual(0.25f * AeroMath.Gravity, AeroMath.WheelFrictionDecel(0.5f, 500f * AeroMath.Gravity, 1000f), 1e-3f);
            Assert.IsFalse(float.IsNaN(AeroMath.WheelFrictionDecel(0.5f, float.NaN, 0f)));
        }

        // ---------------- Regras do toque por aviao ----------------

        [Test] public void RoughTouchdownLimit_DependsOnStallSpeed()
        {
            float gs = Spec(AircraftCatalog.Guarani).StallSpeedMs, cs = Spec(AircraftCatalog.Carcara).StallSpeedMs;
            // Guarani: o limite fica como antes (~31 m/s).
            Assert.AreEqual(TouchdownRules.RoughSpeedMs, TouchdownRules.RoughSpeedStallRatio * gs, 0.5f);
            // 50 m/s no mato: normal para o Carcara (estol ~48), destruidor para o Guarani.
            Assert.IsNull(TouchdownRules.BrokenGear(1.5f, 50f, 0f, 0f, false, cs));
            Assert.AreEqual("GearFront", TouchdownRules.BrokenGear(1.5f, 50f, 0f, 0f, false, gs));
            // Sem estol valido: usa o limite antigo.
            Assert.AreEqual("GearFront", TouchdownRules.BrokenGear(1.5f, 34f, 0f, 0f, false, float.NaN));
        }

        [Test] public void TrimSpeed_IsTheBestGlideOfEachSheet()
        {
            AssertWithin(36.5f, Spec(AircraftCatalog.Guarani).TrimSpeedMs, 0.03f, "Guarani");
            AssertWithin(68f * Kt, Spec(AircraftCatalog.HighWing, 1157f).TrimSpeedMs, 0.03f, "asa alta no peso maximo");
            AssertWithin(74.5f, Spec(AircraftCatalog.Carcara).TrimSpeedMs, 0.03f, "Carcara");
            for (int i = 0; i < AircraftCatalog.Count; i++)
                AssertWithin(Spec(i).bestGlideSpeedKmh / 3.6f, Spec(i).TrimSpeedMs, 0.03f, "bestGlideSpeedKmh coerente: " + AircraftCatalog.DisplayName(i));
        }
    }
}
