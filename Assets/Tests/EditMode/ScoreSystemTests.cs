using NUnit.Framework;
using Aviao.Scoring;

namespace Aviao.Tests
{
    public class ScoreSystemTests
    {
        [Test] public void StartsAtTenThousandWithThreeStars()
        {
            var s = new ScoreSystem();
            Assert.AreEqual(10000, s.Score);
            Assert.AreEqual(3, s.Stars);
            Assert.IsFalse(s.MissionFailed);
            Assert.AreEqual(0, s.History.Count);
        }

        [TestCase(PenaltyType.HardLanding, 500)]
        [TestCase(PenaltyType.VeryHardLanding, 1500)]
        [TestCase(PenaltyType.LittleRunwayLeft, 500)]
        [TestCase(PenaltyType.RunwayOverrun, 2000)]
        [TestCase(PenaltyType.LeftRunwaySide, 1000)]
        [TestCase(PenaltyType.HarshManeuver, 100)]
        public void EachPenaltySubtractsItsValue(PenaltyType type, int points)
        {
            var s = new ScoreSystem();
            Assert.IsTrue(s.ApplyPenalty(type));
            Assert.AreEqual(10000 - points, s.Score);
            Assert.AreEqual(1, s.History.Count);
            Assert.AreEqual(type, s.History[0].Type);
            Assert.AreEqual(points, s.History[0].Points);
        }

        [Test] public void StarsThresholds()
        {
            var s = new ScoreSystem();
            s.ApplyPenalty(PenaltyType.LeftRunwaySide);           // 9000
            Assert.AreEqual(9000, s.Score); Assert.AreEqual(3, s.Stars);
            s.ApplyPenalty(PenaltyType.HardLanding);              // 8500
            Assert.AreEqual(2, s.Stars);
            s.ApplyPenalty(PenaltyType.RunwayOverrun);            // 6500
            Assert.AreEqual(6500, s.Score); Assert.AreEqual(1, s.Stars);
            s.ApplyPenalty(PenaltyType.VeryHardLanding);          // 5000
            Assert.AreEqual(5000, s.Score); Assert.AreEqual(1, s.Stars);
            s.ApplyPenalty(PenaltyType.HarshManeuver);            // 4900
            Assert.AreEqual(0, s.Stars);
        }

        [Test] public void StarBoundaryExactly7000IsTwoStars()
        {
            var s = new ScoreSystem();
            s.ApplyPenalty(PenaltyType.RunwayOverrun);
            s.ApplyPenalty(PenaltyType.LeftRunwaySide);           // 7000
            Assert.AreEqual(7000, s.Score);
            Assert.AreEqual(2, s.Stars);
        }

        [Test] public void DamageIsProportionalAndCappedAtFiveThousand()
        {
            var s = new ScoreSystem();
            s.ApplyPenalty(PenaltyType.Damage, 50f);
            Assert.AreEqual(7500, s.Score);
            s.ApplyPenalty(PenaltyType.Damage, 100f);
            Assert.AreEqual(5000, s.Score);
            s.ApplyPenalty(PenaltyType.Damage, 300f);
            Assert.AreEqual(5000, s.Score);
        }

        [Test] public void DamageOnlyChargesTheIncrease()
        {
            var s = new ScoreSystem();
            s.ApplyPenalty(PenaltyType.Damage, 40f);              // -2000
            Assert.IsFalse(s.ApplyPenalty(PenaltyType.Damage, 40f));
            Assert.IsFalse(s.ApplyPenalty(PenaltyType.Damage, 10f));
            s.ApplyPenalty(PenaltyType.Damage, 60f);              // +1000
            Assert.AreEqual(7000, s.Score);
            Assert.AreEqual(2, s.History.Count);
        }

        [Test] public void HarshManeuverHasTwoSecondInterval()
        {
            var s = new ScoreSystem();
            Assert.IsTrue(s.ApplyPenalty(PenaltyType.HarshManeuver));
            s.Advance(1f);
            Assert.IsFalse(s.ApplyPenalty(PenaltyType.HarshManeuver));
            s.Advance(0.9f);
            Assert.IsFalse(s.ApplyPenalty(PenaltyType.HarshManeuver));
            s.Advance(0.2f);
            Assert.IsTrue(s.ApplyPenalty(PenaltyType.HarshManeuver));
            Assert.AreEqual(9800, s.Score);
        }

        [Test] public void MissionFailedZeroesScoreAndStars()
        {
            var s = new ScoreSystem();
            s.FailMission();
            Assert.IsTrue(s.MissionFailed);
            Assert.AreEqual(0, s.Score);
            Assert.AreEqual(0, s.Stars);
            Assert.IsFalse(s.ApplyPenalty(PenaltyType.HardLanding));
        }

        [Test] public void ScoreNeverGoesBelowZero()
        {
            var s = new ScoreSystem();
            for (int i = 0; i < 10; i++) s.ApplyPenalty(PenaltyType.RunwayOverrun);
            Assert.AreEqual(0, s.Score);
        }
    }
}
