using Aviao.Phases;
using NUnit.Framework;

namespace Aviao.Tests
{
    public class RunwayGuideTests
    {
        [Test]
        public void Distance_BeforeTheRunway_IsMeasuredToTheThreshold()
        {
            Assert.AreEqual(800f, RunwayGuide.DistanceM(0f, -1400f, -600f, 600f, 15f), 0.01f);
        }

        [Test]
        public void Distance_OnTheRunway_IsZero()
        {
            Assert.AreEqual(0f, RunwayGuide.DistanceM(10f, 0f, -600f, 600f, 15f), 0.01f);
        }

        [Test]
        public void Label_OnTheAlternateField_SaysSoInsteadOfPointingToTheRunway()
        {
            Assert.AreEqual("Campo alternativo: restam 300 m", RunwayGuide.Label(35f, 0f, true, 300f));
            Assert.AreEqual("Sobre a pista: restam 500 m", RunwayGuide.Label(0f, 500f, false, 0f));
            Assert.AreEqual("Sobre a pista: restam 500 m", RunwayGuide.Label(3f, 500f, false, 0f));
            Assert.AreEqual("Pista a 40 m", RunwayGuide.Label(35.2f, 0f, false, 0f));
        }

        [Test]
        public void Bearing_StraightAhead_IsZero()
        {
            Assert.AreEqual(0f, RunwayGuide.RelativeBearingDeg(0f, -1400f, 0f, -600f, 600f), 0.01f);
        }

        [Test]
        public void Bearing_PointsLeftWhenPlaneIsToTheRight_AndBackWhenFlyingAway()
        {
            Assert.Less(RunwayGuide.RelativeBearingDeg(500f, -1400f, 0f, -600f, 600f), 0f);
            Assert.AreEqual(180f, System.Math.Abs(RunwayGuide.RelativeBearingDeg(0f, -1400f, 180f, -600f, 600f)), 0.01f);
        }
    }
}
