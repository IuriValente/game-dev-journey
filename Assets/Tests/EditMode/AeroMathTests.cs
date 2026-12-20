using NUnit.Framework;
using Aviao.Flight;

namespace Aviao.Tests
{
    public class AeroMathTests
    {
        [Test] public void LiftGrowsWithSquareOfSpeed()
        {
            float l20 = AeroMath.LiftForce(20f, 1f);
            float l40 = AeroMath.LiftForce(40f, 1f);
            Assert.AreEqual(4f, l40 / l20, 0.001f);
        }

        [Test] public void StallSpeedIsAroundNinetyKmh()
        {
            float kmh = AeroMath.MsToKmh(AeroMath.StallSpeedMs);
            Assert.That(kmh, Is.InRange(85f, 95f));
        }

        [Test] public void BelowStallSpeedWingsCannotHoldWeight()
        {
            float weight = AeroMath.MassKg * AeroMath.Gravity;
            float below = AeroMath.StallSpeedMs * 0.9f;
            float above = AeroMath.StallSpeedMs * 1.1f;
            Assert.IsTrue(AeroMath.IsStalled(below));
            Assert.IsFalse(AeroMath.IsStalled(above));
            Assert.Less(AeroMath.MaxLift(below), weight);
            Assert.Greater(AeroMath.MaxLift(above), weight);
        }

        [Test] public void LiftCoefficientDropsAfterStallAngle()
        {
            Assert.Greater(AeroMath.LiftCoefficient(15f), AeroMath.LiftCoefficient(25f));
            Assert.AreEqual(0f, AeroMath.LiftCoefficient(0f), 1e-5f);
        }

        [Test] public void GlideRatioAroundNineToOne()
        {
            float best = 0f;
            for (float a = 1f; a <= 14f; a += 0.25f)
                best = System.Math.Max(best, AeroMath.LiftToDrag(a,
                    AeroMath.ParasiteDrag + AeroMath.GearDragIncrement + AeroMath.WindmillDragIncrement));
            Assert.That(best, Is.InRange(8f, 11f));
        }

        [Test] public void ControlsAreWeakerAtLowSpeed()
        {
            Assert.Less(AeroMath.ControlAuthority(15f), AeroMath.ControlAuthority(40f));
        }
    }
}
