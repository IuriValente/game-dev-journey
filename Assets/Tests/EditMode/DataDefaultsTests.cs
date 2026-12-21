using NUnit.Framework;
using UnityEngine;
using Aviao.Data;
using Aviao.Flight;
using Aviao.Scoring;

namespace Aviao.Tests
{
    /// <summary>
    /// Garante que os valores padrao dos arquivos de dados sao os esperados. Desde a calibracao do
    /// Guarani G-180 (ficha docs/arte/avioes/aviao-01.md) o aviao padrao NAO e mais o do protótipo:
    /// massa, asa, arrasto, motor e comandos mudaram de proposito (ver docs/fisica-voo.md).
    /// </summary>
    public class DataDefaultsTests
    {
        [Test] public void AircraftDefaultsAreTheCalibratedGuarani()
        {
            var s = new AircraftSpecs();
            Assert.AreEqual(AeroMath.MassKg, s.massKg);
            Assert.AreEqual(AeroMath.WingAreaM2, s.wingAreaM2);
            Assert.AreEqual(AeroMath.MaxLiftCoefficient, s.maxLiftCoefficient);
            Assert.AreEqual(AeroMath.StallAngleDeg, s.stallAngleDeg);
            Assert.AreEqual(AeroMath.ParasiteDrag, s.parasiteDrag);
            Assert.AreEqual(AeroMath.GearDragIncrement, s.gearDragIncrement);
            Assert.AreEqual(AeroMath.WindmillDragIncrement, s.windmillDragIncrement);
            Assert.AreEqual(AeroMath.InducedDragFactor, s.inducedDragFactor);
            Assert.AreEqual(AeroMath.TrimAngleDeg, s.trimAngleDeg);
            Assert.AreEqual(AeroMath.ReferenceSpeedMs, s.referenceSpeedMs);
            Assert.AreEqual(AeroMath.MaxEnginePowerW, s.maxEnginePowerW);
            Assert.AreEqual(AeroMath.MaxStaticThrustN, s.maxStaticThrustN);
            Assert.AreEqual(new Vector3(1800f, 2700f, 1300f), s.inertia);
            Assert.AreEqual(2.7f, s.wingCenterOffset);
            Assert.AreEqual(3f, s.sideForceArea);
            // Solo: igual ao protótipo.
            Assert.AreEqual(40f, s.maxPitchRate);
            Assert.AreEqual(25f, s.maxYawRate);
            Assert.AreEqual(3.5f, s.rateResponse);
            Assert.AreEqual(40f, s.groundControlReferenceSpeedMs);
            Assert.AreEqual(0.5f, s.throttleRate);
            // Comandos em voo: calibrados (protótipo: rolagem 90, estabilidade 2 / 2,5, nivelamento 0,6).
            Assert.AreEqual(28f, s.maxRollRate);
            Assert.AreEqual(25f, s.pitchStability);
            Assert.AreEqual(6f, s.yawStability);
            Assert.AreEqual(0f, s.autoLevel);
            Assert.AreEqual(1000f, s.massKg);
            Assert.AreEqual(4f, s.lateralGrip);
            Assert.AreEqual(10f, s.maxLateralAccel);
            // Rodas: atrito proporcional ao peso nas rodas (antes: 0,5 e 5 m/s2 fixos).
            Assert.AreEqual(0.02f, s.rollingFrictionCoefficient);
            Assert.AreEqual(0.07f, s.brakeFrictionCoefficient);
            Assert.IsFalse(s.retractableGear, "o Guarani real tem trem fixo");
        }

        [Test] public void DefaultStallSpeedMatchesAeroMath()
        {
            Assert.AreEqual(AeroMath.StallSpeedMs, new AircraftSpecs().StallSpeedMs, 1e-4f);
        }

        [Test] public void SpecAwareAeroMathEqualsOldAeroMathWithDefaults()
        {
            var s = new AircraftSpecs();
            for (float a = -30f; a <= 40f; a += 2.5f)
            {
                Assert.AreEqual(AeroMath.LiftCoefficient(a), AeroMath.LiftCoefficient(a, s), 1e-6f);
                Assert.AreEqual(AeroMath.DragCoefficient(a, 0.03f), AeroMath.DragCoefficient(a, 0.03f, s), 1e-6f);
            }
            Assert.AreEqual(AeroMath.ThrustN(0.7f, 30f), AeroMath.ThrustN(0.7f, 30f, s.maxEnginePowerW, s.maxStaticThrustN), 1e-3f);
            Assert.AreEqual(AeroMath.ControlAuthority(25f), AeroMath.ControlAuthority(25f, s.referenceSpeedMs), 1e-6f);
        }

        [Test] public void PreparedRealDataFieldsAreNeutralByDefault()
        {
            var s = new AircraftSpecs();
            // Efeito solo agora e usado no voo: 1 = formula de McCormick completa.
            Assert.AreEqual(1f, s.groundEffectStrength);
            Assert.AreEqual(1f, s.windmillDragMultiplier);
            Assert.AreEqual(0, s.flapMaxLiftCoefficients.Length);
            Assert.AreEqual(0f, s.oswaldEfficiency);
        }

        [Test] public void ScoringDefaultsMatchTheOldConstants()
        {
            var r = new ScoringRules();
            Assert.AreEqual(ScoreSystem.MaxScore, r.startScore);
            Assert.AreEqual(ScoreSystem.MaxDamagePenalty, r.maxDamagePenalty);
            Assert.AreEqual(ScoreSystem.HarshManeuverPoints, r.harshManeuverPoints);
            Assert.AreEqual(ScoreSystem.HardLandingPoints, r.hardLandingPoints);
            Assert.AreEqual(ScoreSystem.VeryHardLandingPoints, r.veryHardLandingPoints);
            Assert.AreEqual(ScoreSystem.LittleRunwayLeftPoints, r.littleRunwayLeftPoints);
            Assert.AreEqual(ScoreSystem.RunwayOverrunPoints, r.runwayOverrunPoints);
            Assert.AreEqual(ScoreSystem.LeftRunwaySidePoints, r.leftRunwaySidePoints);
            Assert.AreEqual(ScoreSystem.HarshManeuverInterval, r.harshManeuverInterval);
            Assert.AreEqual(ScoreSystem.ThreeStars, r.threeStars);
            Assert.AreEqual(ScoreSystem.TwoStars, r.twoStars);
            Assert.AreEqual(ScoreSystem.OneStar, r.oneStar);
        }

        [Test] public void MissionDefaultsMatchThePrototype()
        {
            var m = MissionDefinition.CreateDefault();
            try
            {
                Assert.AreEqual(new Vector3(0f, 250f, -2600f), m.startPosition);
                Assert.AreEqual(Quaternion.identity, m.StartRotation);
                Assert.AreEqual(140f, m.startSpeedKmh);
                Assert.AreEqual(0.4f, m.startThrottle);
                Assert.AreEqual(15f, m.runway.halfWidth);
                Assert.AreEqual(-600f, m.runway.startZ);
                Assert.AreEqual(600f, m.runway.endZ);
                Assert.AreEqual(150f, m.runway.littleRunwayThreshold);
                Assert.AreEqual(3f, m.landing.hardLandingSink);
                Assert.AreEqual(5f, m.landing.veryHardLandingSink);
                Assert.AreEqual(8f, m.landing.destroyLandingSink);
                Assert.AreEqual(60f, m.landing.maxBankDeg);
                Assert.AreEqual(0.9f, m.landing.harshTurnRate);
                Assert.AreEqual(0.6f, m.landing.stoppedSpeed);
                Assert.AreEqual(2f, m.landing.stoppedTime);
                Assert.IsFalse(string.IsNullOrEmpty(m.missionId));
            }
            finally { Object.DestroyImmediate(m); }
        }

        [Test] public void RunwayContainsAndRemaining()
        {
            var r = new RunwaySpec();
            Assert.IsTrue(r.Contains(0f, 0f));
            Assert.IsTrue(r.Contains(15f, 600f));
            Assert.IsFalse(r.Contains(15.1f, 0f));
            Assert.IsFalse(r.Contains(0f, 601f));
            Assert.AreEqual(400f, r.RemainingFrom(200f));
            Assert.AreEqual(0f, r.RemainingFrom(700f));
        }

        [Test] public void SanitizeDoesNotChangeValidDefaults()
        {
            var s = new AircraftSpecs(); s.Sanitize();
            var d = new AircraftSpecs();
            Assert.AreEqual(d.massKg, s.massKg);
            Assert.AreEqual(d.wingAreaM2, s.wingAreaM2);
            Assert.AreEqual(d.maxLiftCoefficient, s.maxLiftCoefficient);
            Assert.AreEqual(d.stallAngleDeg, s.stallAngleDeg);
            Assert.AreEqual(d.referenceSpeedMs, s.referenceSpeedMs);
            Assert.AreEqual(d.inertia, s.inertia);

            var r = new ScoringRules(); r.Sanitize();
            Assert.AreEqual(9000, r.threeStars); Assert.AreEqual(7000, r.twoStars); Assert.AreEqual(5000, r.oneStar);
            Assert.AreEqual(10000, r.startScore); Assert.AreEqual(2000, r.runwayOverrunPoints);

            var l = new LandingTolerances(); l.Sanitize();
            Assert.AreEqual(3f, l.hardLandingSink); Assert.AreEqual(5f, l.veryHardLandingSink); Assert.AreEqual(8f, l.destroyLandingSink);

            var w = new RunwaySpec(); w.Sanitize();
            Assert.AreEqual(15f, w.halfWidth); Assert.AreEqual(-600f, w.startZ); Assert.AreEqual(600f, w.endZ);
        }

        [Test] public void SanitizePreventsNaNInFlightMath()
        {
            var s = new AircraftSpecs { stallAngleDeg = 0f, referenceSpeedMs = 0f, massKg = 0f, wingAreaM2 = 0f, maxLiftCoefficient = float.NaN };
            s.Sanitize();
            Assert.IsFalse(float.IsNaN(AeroMath.LiftCoefficient(0f, s)));
            Assert.IsFalse(float.IsNaN(AeroMath.LiftCoefficient(20f, s)));
            Assert.IsFalse(float.IsNaN(AeroMath.DragCoefficient(0f, s.parasiteDrag, s)));
            Assert.IsFalse(float.IsNaN(AeroMath.ControlAuthority(0f, s.referenceSpeedMs)));
            Assert.IsFalse(float.IsNaN(s.StallSpeedMs) || float.IsInfinity(s.StallSpeedMs));

            var big = new AircraftSpecs { stallAngleDeg = 25f }; // 25 - stall = 0 dividiria por zero
            big.Sanitize();
            Assert.Less(big.stallAngleDeg, 25f);
            Assert.IsFalse(float.IsNaN(AeroMath.LiftCoefficient(24.5f, big)));
        }

        [Test] public void SanitizeKeepsThresholdsInOrder()
        {
            var r = new ScoringRules { oneStar = 8000, twoStars = 6000, threeStars = 5000, hardLandingPoints = -100 };
            r.Sanitize();
            Assert.LessOrEqual(r.oneStar, r.twoStars);
            Assert.LessOrEqual(r.twoStars, r.threeStars);
            Assert.AreEqual(0, r.hardLandingPoints);

            var l = new LandingTolerances { hardLandingSink = 6f, veryHardLandingSink = 4f, destroyLandingSink = 2f };
            l.Sanitize();
            Assert.LessOrEqual(l.hardLandingSink, l.veryHardLandingSink);
            Assert.LessOrEqual(l.veryHardLandingSink, l.destroyLandingSink);

            var f = new FailureSpec { seconds = -3f };
            f.Sanitize();
            Assert.AreEqual(0f, f.seconds);
        }

        [Test] public void FactoryDefaultsAreCreatable()
        {
            var a = AircraftDefinition.CreateDefault();
            var c = ScoringConfig.CreateDefault();
            try
            {
                Assert.AreEqual(10000, c.rules.startScore);
                Assert.AreEqual(1000f, a.specs.massKg);
            }
            finally { Object.DestroyImmediate(a); Object.DestroyImmediate(c); }
        }
    }
}
