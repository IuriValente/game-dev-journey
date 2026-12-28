using NUnit.Framework;
using UnityEngine;
using Aviao.Data;
using Aviao.Flight;

namespace Aviao.Tests
{
    /// <summary>
    /// Estol, queda de asa e parafuso nos tres avioes (simulador 3D com as mesmas contas do jogo).
    /// Entrada padrao de escola: motor em marcha lenta, manche todo atras ate estolar e entao leme todo
    /// para a esquerda por 5 s (parafuso incipiente, ~1 a 2 voltas). Depois, uma de tres acoes:
    ///  - Soltar: solta tudo (manche, leme) e espera.
    ///  - Procedimento: leme todo CONTRA o giro e manche a frente ate o giro parar; leme neutro; puxar com suavidade.
    ///  - Puxar cedo: igual, mas puxa o manche todo assim que o giro para (antes de ganhar velocidade).
    /// Protecao de estol (ajuda, ver StallLimiterTests): por padrao a ENTRADA e feita com ela desligada, para medir
    /// sempre o mesmo parafuso de referencia, e a SAIDA com ela ligada, como no jogo. entryAid = true = tudo como no jogo.
    /// Ordem de dificuldade pedida pelo dono: asa alta (mais perdoador) &lt; Guarani &lt; Carcara (mais traicoeiro).
    /// </summary>
    public class StallSpinTests
    {
        const float Dt = 0.02f;
        const float EntrySeconds = 5f;
        const float StartHeightM = 3000f;
        /// <summary>Giro (rad/s em torno da vertical) abaixo do qual o parafuso acabou (~14 graus/s).</summary>
        const float StoppedRateRad = 0.25f;

        enum Action { Release, Procedure, EarlyPull, HoldProSpin }

        struct Result
        {
            public bool stopped;          // o giro parou?
            public float stopSeconds;     // segundos da acao ate o giro parar
            public float turnsAfterAction;// voltas dadas depois da acao, ate parar
            public bool leveled;          // voltou a voar nivelado (sem descer) depois de parar?
            public float heightLossM;     // altura perdida da acao ate o ponto mais baixo
            public float secondaryStall;  // maior profundidade de estol depois que o giro parou
            public float maxSpinFraction; // maior "fracao de parafuso" durante a entrada
            public bool finite;
        }

        static AircraftSpecs Spec(int model) { return AircraftCatalog.Create(model); }

        static Result Episode(AircraftSpecs s, Action action, float seconds = 60f, bool entryAid = false, bool exitAid = true, bool fullFlaps = false, bool retract = true)
        {
            s.stallLimiterStrength = entryAid ? 1f : 0f;
            FlapSystem flaps = null;
            if (fullFlaps)
            {
                flaps = new FlapSystem(s);
                while (flaps.Extend()) { }
                flaps.Step(100f, 0f); // ja comeca todo baixado
            }
            var sim = new FlightSim3D(s, fullFlaps ? flaps.Specs.TrimSpeedMs : s.TrimSpeedMs, StartHeightM) { Throttle = 0f };
            var r = new Result { finite = true };
            float tStall = -1f, tAction = -1f, tStop = -1f, hAction = 0f, minH = float.MaxValue;
            while (sim.Time < seconds)
            {
                float p, y = 0f;
                if (tStall < 0f && sim.StallDepth > 0.05f) tStall = sim.Time;
                if (tStall < 0f || sim.Time < tStall + 0.5f) p = 1f;                         // manche todo atras
                else if (sim.Time < tStall + 0.5f + EntrySeconds) { p = 1f; y = -1f; }        // + leme esquerdo
                else
                {
                    if (tAction < 0f) { tAction = sim.Time; hAction = sim.Pos.y; s.stallLimiterStrength = exitAid ? 1f : 0f; if (fullFlaps && retract) while (flaps.Retract()) { } }
                    if (tStop < 0f && Mathf.Abs(sim.YawRateWorld) < StoppedRateRad) tStop = sim.Time;
                    switch (action)
                    {
                        case Action.Release: p = 0f; break;
                        case Action.HoldProSpin: p = 1f; y = -1f; break;
                        case Action.EarlyPull:
                            if (tStop < 0f) { p = -0.7f; y = 1f; } else p = 1f;
                            break;
                        default: // procedimento
                            if (tStop < 0f) { p = -0.7f; y = 1f; }                            // leme contra + manche a frente
                            else if (sim.Vel.y < -3f && sim.AlphaDeg < s.stallAngleDeg - 4f)
                                p = Mathf.Min(0.4f, (sim.Time - tStop) * 0.4f);                 // puxa aos poucos
                            else p = 0.2f;
                            break;
                    }
                }
                if (fullFlaps) { flaps.Step(Dt, sim.Airspeed); sim.S = flaps.Specs; }
                sim.Step(Dt, p, 0f, y);
                if (float.IsNaN(sim.Pos.y) || float.IsNaN(sim.Vel.x) || float.IsInfinity(sim.AngVel.x)) { r.finite = false; break; }
                if (tAction < 0f) { r.maxSpinFraction = Mathf.Max(r.maxSpinFraction, sim.SpinFraction); continue; }
                minH = Mathf.Min(minH, sim.Pos.y);
                if (tStop < 0f) r.turnsAfterAction += Mathf.Abs(sim.YawRateWorld) * Dt / (2f * Mathf.PI);
                else
                {
                    if (!r.leveled) r.secondaryStall = Mathf.Max(r.secondaryStall, sim.StallDepth);
                    if (sim.Vel.y > -1f) r.leveled = true;
                }
            }
            r.stopped = tStop >= 0f;
            r.stopSeconds = r.stopped ? tStop - tAction : float.MaxValue;
            r.heightLossM = tAction >= 0f ? hAction - minH : 0f;
            return r;
        }

        static string Name(int i) { return AircraftCatalog.DisplayName(i); }

        static string Describe(Result r)
        {
            return "parou=" + r.stopped + " em " + (r.stopped ? r.stopSeconds.ToString("0.0") + " s" : "-") +
                   ", voltas=" + r.turnsAfterAction.ToString("0.00") + ", nivelou=" + r.leveled +
                   ", perdeu " + r.heightLossM.ToString("0") + " m, estol secundario=" + r.secondaryStall.ToString("0.00");
        }

        // ---------------- Entrada ----------------

        [Test] public void ProSpinInputs_EnterASpin_InEveryAircraft()
        {
            for (int i = 0; i < AircraftCatalog.Count; i++)
            {
                Result r = Episode(Spec(i), Action.HoldProSpin, 30f, true); // como no jogo
                Assert.IsTrue(r.finite, Name(i) + ": nada de NaN");
                Assert.Greater(r.maxSpinFraction, 0.5f, Name(i) + ": manche atras + leme todo = parafuso");
                Assert.Greater(r.heightLossM, 300f, Name(i) + ": girando, o aviao despenca");
            }
        }

        [Test] public void SpinWithFullFlaps_RecoversWithTheProcedure_AfterRaisingThem()
        {
            // Como nos manuais: parafuso com flap e proibido; se acontecer, o procedimento comeca recolhendo os flaps.
            for (int i = 0; i < AircraftCatalog.Count; i++)
            {
                Result r = Episode(Spec(i), Action.Procedure, 60f, false, true, true);
                TestContext.Out.WriteLine(Name(i) + " recolhendo os flaps: " + Describe(r));
                TestContext.Out.WriteLine(Name(i) + " sem recolher: " + Describe(Episode(Spec(i), Action.Procedure, 60f, false, true, true, false)));
                Assert.IsTrue(r.finite && r.stopped && r.leveled, Name(i) + ": " + Describe(r));
            }
        }

        [Test] public void HoldingFullAftStick_DropsAWing_WithoutRudder()
        {
            for (int i = 0; i < AircraftCatalog.Count; i++)
            {
                var s = Spec(i);
                var sim = new FlightSim3D(s, s.TrimSpeedMs, StartHeightM);
                float maxBank = 0f;
                for (int k = 0; k < 600; k++) { sim.Step(Dt, 1f, 0f, 0f); maxBank = Mathf.Max(maxBank, Mathf.Abs(sim.BankDeg)); }
                // Sem leme, a asa cai sozinha (torque da helice); quem segura e o leme, nao o aileron.
                Assert.Greater(maxBank, 15f, Name(i) + ": a asa tem que cair no estol");
            }
        }

        // ---------------- Soltar o manche NAO resolve na hora ----------------

        [Test] public void Releasing_DoesNotRecoverImmediately()
        {
            for (int i = 0; i < AircraftCatalog.Count; i++)
            {
                Result r = Episode(Spec(i), Action.Release);
                // Mesmo no mais manso: ainda gira por um tempo e perde muita altura antes de voltar a voar.
                Assert.Greater(r.stopSeconds, 0.6f, Name(i) + ": " + Describe(r));
                Assert.Greater(r.heightLossM, 200f, Name(i) + ": " + Describe(r));
            }
        }

        [Test] public void Releasing_RecoversOnlyTheHighWing()
        {
            Result h = Episode(Spec(AircraftCatalog.HighWing), Action.Release);
            Result g = Episode(Spec(AircraftCatalog.Guarani), Action.Release);
            Result c = Episode(Spec(AircraftCatalog.Carcara), Action.Release);
            Assert.IsTrue(h.stopped, "asa alta (mais perdoador) sai sozinho do parafuso incipiente: " + Describe(h));
            Assert.IsFalse(g.stopped, "Guarani: soltar nao basta, precisa do leme contrario: " + Describe(g));
            Assert.IsFalse(c.stopped, "Carcara: soltar nao basta: " + Describe(c));
        }

        // ---------------- O procedimento correto recupera ----------------

        [Test] public void CorrectProcedure_RecoversEveryAircraft()
        {
            foreach (bool entryAid in new[] { false, true })
            for (int i = 0; i < AircraftCatalog.Count; i++)
            {
                Result r = Episode(Spec(i), Action.Procedure, 60f, entryAid);
                Assert.IsTrue(r.finite);
                Assert.IsTrue(r.stopped, Name(i) + ": leme contra + manche a frente para o giro: " + Describe(r));
                Assert.IsTrue(r.leveled, Name(i) + ": depois, puxando com suavidade, volta a voar: " + Describe(r));
                Assert.Less(r.stopSeconds, 8f, Name(i) + ": " + Describe(r));
            }
        }

        [Test] public void Difficulty_HighWing_Then_Guarani_Then_Carcara()
        {
            Result h = Episode(Spec(AircraftCatalog.HighWing), Action.Procedure);
            Result g = Episode(Spec(AircraftCatalog.Guarani), Action.Procedure);
            Result c = Episode(Spec(AircraftCatalog.Carcara), Action.Procedure);
            // Com o procedimento, o giro demora mais para parar: asa alta < Guarani < Carcara.
            Assert.Less(h.turnsAfterAction, g.turnsAfterAction, "asa alta x Guarani: " + Describe(h) + " | " + Describe(g));
            Assert.Less(g.turnsAfterAction, c.turnsAfterAction, "Guarani x Carcara: " + Describe(g) + " | " + Describe(c));
            Assert.Greater(c.turnsAfterAction, 0.25f, "Carcara: ainda da mais de um quarto de volta com o leme contrario");
            // E o Carcara e o que mais perde altura.
            Assert.Greater(c.heightLossM, g.heightLossM);
            Assert.Greater(c.heightLossM, h.heightLossM);
            // Aviso de estol: o mais manso avisa mais cedo, o Carcara quase em cima do estol.
            Assert.Greater(Spec(AircraftCatalog.HighWing).stallWarningMarginDeg, Spec(AircraftCatalog.Guarani).stallWarningMarginDeg);
            Assert.Greater(Spec(AircraftCatalog.Guarani).stallWarningMarginDeg, Spec(AircraftCatalog.Carcara).stallWarningMarginDeg);
        }

        // ---------------- Puxar cedo = estol secundario ----------------

        [Test] public void PullingTooEarly_CausesASecondaryStall()
        {
            foreach (int i in new[] { AircraftCatalog.Guarani, AircraftCatalog.Carcara })
            {
                // A fisica (sem a ajuda) continua castigando nos dois avioes.
                Result early = Episode(Spec(i), Action.EarlyPull, 60f, false, false);
                Result proc = Episode(Spec(i), Action.Procedure, 60f, false, false);
                Assert.Greater(early.secondaryStall, 0.5f, Name(i) + ": puxar tudo sem velocidade estola de novo: " + Describe(early));
                Assert.Greater(early.heightLossM, proc.heightLossM, Name(i) + ": e perde mais altura que o procedimento certo");
            }
            // No jogo (com a ajuda) depende da velocidade ao sair do giro: o Carcara sai a ~1,0 x Vs e estola de novo;
            // o Guarani sai a ~1,5 x Vs, rapido, e puxar tudo ja nao estola (pedido do dono em 2026-12-22).
            Result slow = Episode(Spec(AircraftCatalog.Carcara), Action.EarlyPull, 60f, true);
            Result fast = Episode(Spec(AircraftCatalog.Guarani), Action.EarlyPull, 60f, true);
            Assert.Greater(slow.secondaryStall, 0.5f, "Carcara, devagar: " + Describe(slow));
            Assert.AreEqual(0f, fast.secondaryStall, 1e-6f, "Guarani, rapido: " + Describe(fast));
        }

        // ---------------- Voo normal nao muda ----------------

        [Test] public void NormalFlight_HasNoSpinEffects()
        {
            for (int i = 0; i < AircraftCatalog.Count; i++)
            {
                var s = Spec(i);
                // Rolagem completa com aileron todo na velocidade de referencia: gira rapido, mas nao e parafuso.
                var sim = new FlightSim3D(s, s.referenceSpeedMs, StartHeightM) { Throttle = 0.6f };
                float maxSpin = 0f, maxDepth = 0f;
                for (int k = 0; k < 250; k++)
                {
                    sim.Step(Dt, 0.1f, 1f, 0f);
                    maxSpin = Mathf.Max(maxSpin, sim.SpinFraction);
                    maxDepth = Mathf.Max(maxDepth, sim.StallDepth);
                }
                Assert.Less(maxSpin, 0.05f, Name(i) + ": rolagem rapida longe do estol nao pode virar parafuso");
                Assert.AreEqual(0f, maxDepth, 1e-6f, Name(i));
            }
            // Longe do estol, o modelo de parafuso nao mexe em nada: mesma aceleracao com e sem os parametros de parafuso.
            var a = Spec(AircraftCatalog.Guarani);
            var b = Spec(AircraftCatalog.Guarani);
            b.spinAutorotation = 0f; b.spinElevatorBlanking = 0f; b.spinRudderPower = 0f; b.spinAxisLock = 0f; b.wingDropAccel = 0f;
            var st = new HandlingState { airspeedMs = 45f, alphaDeg = 5f, betaRad = 0.05f, tail = 1f, pitchIn = 0.3f, rollIn = 0.5f, yawIn = 0.4f,
                angularVelocityLocal = new Vector3(0.1f, 0.2f, 0.8f) };
            Vector3 da = HandlingModel.AngularAcceleration(st, a), db = HandlingModel.AngularAcceleration(st, b);
            Assert.AreEqual(db.x, da.x, 1e-5f); Assert.AreEqual(db.y, da.y, 1e-5f); Assert.AreEqual(db.z, da.z, 1e-5f);
        }

        // ---------------- Aviso de estol ----------------

        [Test] public void StallWarning_ComesBeforeTheStall()
        {
            for (int i = 0; i < AircraftCatalog.Count; i++)
            {
                var s = Spec(i);
                Assert.IsTrue(HandlingModel.StallWarning(s.stallAngleDeg - s.stallWarningMarginDeg + 0.2f, s), Name(i) + ": avisa antes de estolar");
                Assert.IsFalse(HandlingModel.StallWarning(s.trimAngleDeg, s), Name(i) + ": no planeio normal nao toca");
                Assert.AreEqual(0f, HandlingModel.StallDepth(s.stallAngleDeg - s.stallWarningMarginDeg + 0.2f, s), Name(i) + ": no aviso ainda nao estolou");
            }
        }

        [Test] public void SpinModel_IsFiniteAtExtremes()
        {
            for (int i = 0; i < AircraftCatalog.Count; i++)
            {
                var s = Spec(i);
                foreach (float a in new[] { -170f, -60f, -16f, 0f, 16f, 45f, 90f, 179f, float.NaN })
                {
                    var st = new HandlingState { airspeedMs = 30f, alphaDeg = a, betaRad = 0.5f, tail = 0.2f, pitchIn = -1f, rollIn = 1f, yawIn = 1f,
                        angularVelocityLocal = new Vector3(-6f, 6f, 6f), gustRollRate = 1f };
                    Vector3 acc = HandlingModel.AngularAcceleration(st, s);
                    Assert.IsFalse(float.IsNaN(acc.x + acc.y + acc.z) || float.IsInfinity(acc.x + acc.y + acc.z), Name(i) + " a=" + a);
                    float f = HandlingModel.SpinFraction(a, st.angularVelocityLocal, s);
                    Assert.IsFalse(float.IsNaN(f));
                    Assert.That(f, Is.InRange(0f, 1f));
                }
            }
        }

        /// <summary>Nao confere nada: imprime os numeros para a documentacao.</summary>
        [Test] public void Report_PrintsSpinNumbers()
        {
            for (int i = 0; i < AircraftCatalog.Count; i++)
                foreach (Action a in new[] { Action.Release, Action.Procedure, Action.EarlyPull })
                    TestContext.Out.WriteLine(Name(i) + " / " + a + ": " + Describe(Episode(Spec(i), a)));
            Assert.Pass();
        }
    }
}
