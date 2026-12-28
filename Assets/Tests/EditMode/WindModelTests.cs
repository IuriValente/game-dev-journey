using NUnit.Framework;
using UnityEngine;
using Aviao.Flight;

namespace Aviao.Tests
{
    public class WindModelTests
    {
        const float Span = 10.8f;
        const float Dt = 0.02f;

        static WindModel Make(int seed, float speed = 7f, float turb = 1f)
        {
            return new WindModel(new WindSettings { seed = seed, speedAt6mMs = speed, turbulenceScale = turb, fromDirectionDeg = 330f }, Span);
        }

        [Test] public void SameSeed_GivesSameGusts()
        {
            var a = Make(42); var b = Make(42);
            for (int i = 0; i < 2000; i++)
            {
                Vector3 p = new Vector3(0f, 100f + i * 0.05f, i * 0.8f);
                Vector3 wa = a.Step(Dt, p, 40f), wb = b.Step(Dt, p, 40f);
                Assert.AreEqual(wa.x, wb.x, 0f); Assert.AreEqual(wa.y, wb.y, 0f); Assert.AreEqual(wa.z, wb.z, 0f);
                Assert.AreEqual(a.RollGustRate, b.RollGustRate, 0f);
            }
        }

        [Test] public void ResetRepeatsTheSameSequence()
        {
            var a = Make(5);
            var first = new Vector3[300];
            for (int i = 0; i < 300; i++) first[i] = a.Step(Dt, new Vector3(0f, 80f, 0f), 40f);
            a.Reset();
            for (int i = 0; i < 300; i++) Assert.AreEqual(first[i], a.Step(Dt, new Vector3(0f, 80f, 0f), 40f));
        }

        [Test] public void DifferentSeeds_GiveDifferentGusts()
        {
            var a = Make(1); var b = Make(2);
            float diff = 0f;
            for (int i = 0; i < 500; i++) diff += (a.Step(Dt, new Vector3(0f, 100f, 0f), 40f) - b.Step(Dt, new Vector3(0f, 100f, 0f), 40f)).magnitude;
            Assert.Greater(diff, 1f);
        }

        [Test] public void Gusts_AreSmooth_NoFrameToFrameJitter()
        {
            var m = Make(3, 7f, 2f); // turbulencia em dobro, pior caso
            Vector3 prev = m.Step(Dt, new Vector3(0f, 30f, 0f), 60f);
            float maxJump = 0f;
            for (int i = 0; i < 20000; i++)
            {
                Vector3 w = m.Step(Dt, new Vector3(0f, 30f, 0f), 60f);
                maxJump = Mathf.Max(maxJump, (w - prev).magnitude);
                prev = w;
            }
            // Em 20 ms a rajada muda pouco (sem "tremor"): menos de 0,35 m/s mesmo a 60 m/s e turbulencia dobrada.
            Assert.Less(maxJump, 0.35f);
        }

        [Test] public void GustIntensity_MatchesDrydenWithinTolerance()
        {
            var m = Make(11);
            Vector3 mean = m.MeanWindAt(150f);
            double sw = 0, sw2 = 0; int n = 0;
            for (int i = 0; i < 150000; i++)
            {
                Vector3 g = m.Step(Dt, new Vector3(0f, 150f, 0f), 40f) - mean;
                sw += g.y; sw2 += g.y * g.y; n++;
            }
            double var = sw2 / n - (sw / n) * (sw / n);
            float sigma = (float)System.Math.Sqrt(var);
            // Dryden: sigma_w = 0,1 x W20 = 0,7 m/s. O corte da envergadura tira um pouco: aceito 60% a 105%.
            Assert.That(sigma, Is.InRange(0.6f * 0.7f, 1.05f * 0.7f));
        }

        [Test] public void HorizontalTurbulence_IsStrongerNearTheGround()
        {
            Assert.Greater(WindModel.HorizontalOverVertical(10f), WindModel.HorizontalOverVertical(250f));
            Assert.AreEqual(1f, WindModel.HorizontalOverVertical(WindModel.MaxModelHeightM), 0.01f);
        }

        [Test] public void MeanWind_FollowsBoundaryLayerProfile()
        {
            var m = Make(1);
            Assert.AreEqual(7f, m.MeanWindAt(WindModel.ReferenceHeightM).magnitude, 0.01f);
            Assert.Less(m.MeanWindAt(2f).magnitude, 7f);
            Assert.Greater(m.MeanWindAt(100f).magnitude, 7f);
            Assert.Less(m.MeanWindAt(5000f).magnitude, 14f, "acima do modelo o vento para de crescer");
        }

        [Test] public void WindFrom330_IsHeadwindFromTheLeftForRunwayHeadingNorth()
        {
            Vector3 w = Make(1).MeanWindAt(10f);
            Assert.Less(w.z, 0f, "sopra contra quem voa para +Z (vento de frente)");
            Assert.Greater(w.x, 0f, "sopra da esquerda para a direita");
            Assert.AreEqual(0f, w.y, 1e-6f);
        }

        [Test] public void Buildings_IncreaseTurbulenceOnlyNearby()
        {
            var m = Make(1);
            m.AddObstacle(new Bounds(new Vector3(0f, 10f, 0f), new Vector3(20f, 20f, 20f)));
            Assert.Greater(m.ObstacleFactor(new Vector3(15f, 5f, 0f)), 1.5f);
            Assert.AreEqual(1f, m.ObstacleFactor(new Vector3(500f, 5f, 0f)), 1e-6f);
            Assert.AreEqual(1f, m.ObstacleFactor(new Vector3(0f, 200f, 0f)), 1e-6f);
        }

        [Test] public void Disabled_GivesCalmAir()
        {
            var m = new WindModel(new WindSettings { enabled = false }, Span);
            Assert.AreEqual(Vector3.zero, m.Step(Dt, new Vector3(0f, 50f, 0f), 40f));
            Assert.AreEqual(0f, m.RollGustRate);
        }

        [Test] public void IsFinite_WithBadInputs()
        {
            var m = Make(9);
            foreach (float dt in new[] { 0f, -1f, 5f, float.NaN, 1e-6f })
                foreach (float h in new[] { -50f, 0f, 0.01f, 3f, 1e5f })
                    foreach (float v in new[] { 0f, float.NaN, 300f })
                    {
                        Vector3 w = m.Step(dt, new Vector3(1f, h, 2f), v);
                        Assert.IsFalse(float.IsNaN(w.x) || float.IsNaN(w.y) || float.IsNaN(w.z) || float.IsNaN(m.RollGustRate));
                        Assert.Less(w.magnitude, 60f);
                    }
            Assert.DoesNotThrow(() => new WindModel(null, float.NaN).Step(Dt, Vector3.zero, 0f));
        }

        [Test] public void ModerateDefault_CrosswindIsBelowDemonstratedLimit()
        {
            // Manual: vento de traves demonstrado 17 kt = 8,7 m/s. O padrao tem que deixar o pouso possivel.
            var s = new WindSettings();
            float cross = s.speedAt6mMs * Mathf.Abs(Mathf.Sin(s.fromDirectionDeg * Mathf.Deg2Rad));
            Assert.Less(cross, 8.7f * 0.6f);
        }
    }
}
