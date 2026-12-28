using NUnit.Framework;
using UnityEngine;
using Aviao.Data;
using Aviao.Flight;

namespace Aviao.Tests
{
    /// <summary>
    /// Protecao de estol em alta velocidade (ajuda ao jogador, pedido do dono em 2026-12-22): rapido, o manche todo
    /// atras para um pouco antes do estol; devagar, estol e parafuso continuam possiveis.
    /// </summary>
    public class StallLimiterTests
    {
        const float Dt = 0.02f;
        const float StartHeightM = 3000f;
        const float WindHeightM = 80f;
        static readonly float[] FastRatios = { 1.4f, 1.7f, 2.2f, 3f }; // x velocidade de estol

        static string Name(int i) { return AircraftCatalog.DisplayName(i); }

        /// <summary>Puxa tudo por 10 s. Devolve true se o estol COMECOU acima da velocidade de protecao inteira.</summary>
        static bool StallsWhileFast(AircraftSpecs s, float ratio, float roll, float yaw, WindModel wind, float tail, out float maxSpin)
        {
            var sim = new FlightSim3D(s, s.StallSpeedMs * ratio, StartHeightM) { Throttle = 1f, Tail = tail };
            bool stalled = false;
            maxSpin = 0f;
            if (wind != null) { sim.Wind = wind.Step(0f, Vector3.up * WindHeightM, sim.Airspeed); sim.Vel += sim.Wind; }
            for (int k = 0; k < 500; k++)
            {
                if (wind != null)
                {
                    sim.Wind = wind.Step(Dt, new Vector3(sim.Pos.x, WindHeightM, sim.Pos.z), sim.Airspeed);
                    sim.GustRollRate = wind.RollGustRate;
                }
                sim.Step(Dt, 1f, roll, yaw);
                if (sim.Airspeed < s.stallLimiterFullSpeedRatio * s.StallSpeedMs)
                {
                    // Estolou ja devagar: e um estol legitimo. O parafuso que vem dele pode acelerar na queda
                    // (e a ajuda nao tira dele), entao daqui em diante nao conta como "estol em alta velocidade".
                    if (sim.AlphaDeg > s.stallAngleDeg) break;
                    continue;
                }
                if (sim.AlphaDeg > s.stallAngleDeg) stalled = true;
                maxSpin = Mathf.Max(maxSpin, sim.SpinFraction);
            }
            return stalled;
        }

        static readonly Vector2[] RollYaw = { Vector2.zero, new Vector2(1f, 0f), new Vector2(0f, 1f), new Vector2(0f, -1f), new Vector2(1f, 1f), new Vector2(1f, -1f) };

        [Test] public void Fast_FullAftStick_NeverStallsNorSpins()
        {
            for (int i = 0; i < AircraftCatalog.Count; i++)
                foreach (float ratio in FastRatios)
                    foreach (Vector2 ry in RollYaw)
                        foreach (float tail in new[] { 1f, 0.2f })
                        {
                            float spin;
                            bool stalled = StallsWhileFast(AircraftCatalog.Create(i), ratio, ry.x, ry.y, null, tail, out spin);
                            string what = Name(i) + " a " + ratio + " x Vs, aileron " + ry.x + ", leme " + ry.y + ", cauda " + tail;
                            Assert.IsFalse(stalled, what);
                            Assert.Less(spin, HandlingModel.SpinWarningFraction, what + ": nao pode aparecer PARAFUSO");
                        }
        }

        [Test] public void Fast_FullAftStick_DoesNotStall_InTurbulence()
        {
            for (int i = 0; i < AircraftCatalog.Count; i++)
                foreach (float ratio in FastRatios)
                    for (int seed = 1; seed <= 5; seed++)
                        foreach (Vector2 ry in RollYaw)
                        {
                            var s = AircraftCatalog.Create(i);
                            var wind = new WindModel(new WindSettings { seed = seed }, s.WingSpanM);
                            float spin;
                            Assert.IsFalse(StallsWhileFast(s, ratio, ry.x, ry.y, wind, 1f, out spin), Name(i) + " a " + ratio + " x Vs, semente " + seed);
                            Assert.Less(spin, HandlingModel.SpinWarningFraction, Name(i));
                        }
        }

        [Test] public void AidOff_FullAftStick_StallsWhileFast()
        {
            // Prova que a ajuda e o que muda: desligada, o aviao volta a estolar rapido (como no real).
            for (int i = 0; i < AircraftCatalog.Count; i++)
            {
                var s = AircraftCatalog.Create(i);
                s.stallLimiterStrength = 0f;
                float spin;
                Assert.IsTrue(StallsWhileFast(s, 1.7f, 0f, 0f, null, 1f, out spin), Name(i));
            }
        }

        [Test] public void Slow_FullAftStick_StillStalls()
        {
            for (int i = 0; i < AircraftCatalog.Count; i++)
                foreach (float ratio in new[] { 1.05f, 1.3f, 1.5f })
                {
                    // Motor em marcha lenta, segurando tudo atras: a velocidade cai e o aviao estola, ja devagar.
                    var s = AircraftCatalog.Create(i);
                    var sim = new FlightSim3D(s, s.StallSpeedMs * ratio, StartHeightM);
                    float stallRatio = 0f;
                    while (sim.Time < 10f && stallRatio == 0f)
                    {
                        sim.Step(Dt, 1f, 0f, 0f);
                        if (sim.StallDepth > 0.2f) stallRatio = sim.Airspeed / s.StallSpeedMs;
                    }
                    Assert.Greater(stallRatio, 0f, Name(i) + " a partir de " + ratio + " x Vs: devagar tem que estolar");
                    Assert.Less(stallRatio, s.stallLimiterFullSpeedRatio, Name(i));
                }
        }

        [Test] public void Limit_IsSmooth_AndOnlyCutsTheTopOfTheStick()
        {
            for (int i = 0; i < AircraftCatalog.Count; i++)
            {
                var s = AircraftCatalog.Create(i);
                float vs = s.StallSpeedMs, step = 0.001f;
                Assert.AreEqual(s.stickMaxAlphaDeg, HandlingModel.LimitedTargetAlphaDeg(1f, 1.1f * vs, s), 1e-3f, Name(i) + ": devagar, como antes");
                float limit = HandlingModel.LimitedTargetAlphaDeg(1f, 1.3f * vs, s);
                Assert.Less(limit, s.stallAngleDeg, Name(i));
                Assert.IsTrue(HandlingModel.StallWarning(limit, s), Name(i) + ": no limite a buzina ainda toca");
                float last = s.stickMaxAlphaDeg;
                for (float r = 1f; r < 1.5f; r += step)
                {
                    float a = HandlingModel.LimitedTargetAlphaDeg(1f, r * vs, s);
                    Assert.LessOrEqual(a, last + 1e-4f, Name(i) + ": so diminui com a velocidade");
                    Assert.Less(last - a, 0.15f, Name(i) + ": sem degrau");
                    last = a;
                }
                // Ate chegar ao limite o manche responde igual; o lado negativo nao muda e fica longe do estol.
                foreach (float p in new[] { -1f, -0.5f, 0f, 0.2f, 0.4f })
                    Assert.AreEqual(HandlingModel.TargetAlphaDeg(p, s), HandlingModel.LimitedTargetAlphaDeg(p, 3f * vs, s), 1e-5f, Name(i) + " manche " + p);
                Assert.Less(Mathf.Abs(HandlingModel.TargetAlphaDeg(-1f, s)), s.stallAngleDeg - s.stallWarningMarginDeg, Name(i));
            }
        }

        [Test] public void AlreadySpinning_TheAidLetsGo()
        {
            // A ajuda evita entrar, mas nao tira do parafuso: girando com a asa estolada, tudo igual a sem ajuda.
            for (int i = 0; i < AircraftCatalog.Count; i++)
            {
                AircraftSpecs on = AircraftCatalog.Create(i), off = AircraftCatalog.Create(i);
                off.stallLimiterStrength = 0f;
                float a = on.spinAlphaDeg * Mathf.Deg2Rad, w = on.spinRateDegS * Mathf.Deg2Rad;
                foreach (float pitch in new[] { 1f, 0f, -0.7f })
                {
                    var st = new HandlingState { airspeedMs = 1.6f * on.StallSpeedMs, alphaDeg = on.spinAlphaDeg, tail = 1f, pitchIn = pitch,
                        yawIn = 1f, angularVelocityLocal = new Vector3(0f, -w * Mathf.Sin(a), w * Mathf.Cos(a)) };
                    Vector3 d = HandlingModel.AngularAcceleration(st, on) - HandlingModel.AngularAcceleration(st, off);
                    Assert.Less(d.magnitude, 1e-4f, Name(i) + " manche " + pitch);
                }
            }
        }

        [Test] public void InvalidNumbers_StayFinite()
        {
            var s = new AircraftSpecs { stallLimiterStrength = float.NaN, stallLimiterMarginDeg = float.NaN, stallLimiterOffSpeedRatio = float.NaN, stallLimiterFullSpeedRatio = 0f };
            s.Sanitize();
            foreach (float v in new[] { 0f, 25f, 500f, float.NaN })
                Assert.IsFalse(float.IsNaN(HandlingModel.LimitedTargetAlphaDeg(1f, v, s)), "v=" + v);
        }
    }
}
