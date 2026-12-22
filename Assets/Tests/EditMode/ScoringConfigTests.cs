using NUnit.Framework;
using UnityEngine;
using Aviao.Data;
using Aviao.Scoring;

namespace Aviao.Tests
{
    public class ScoringConfigTests
    {
        [Test] public void CustomRulesChangePenaltiesAndStart()
        {
            var rules = new ScoringRules { startScore = 5000, hardLandingPoints = 123 };
            var s = new ScoreSystem(rules);
            Assert.AreEqual(5000, s.Score);
            s.ApplyPenalty(PenaltyType.HardLanding);
            Assert.AreEqual(4877, s.Score);
        }

        [Test] public void CustomStarThresholds()
        {
            var rules = new ScoringRules { threeStars = 9500, twoStars = 8000, oneStar = 1000 };
            Assert.AreEqual(3, ScoreSystem.StarsFor(9500, rules));
            Assert.AreEqual(2, ScoreSystem.StarsFor(9499, rules));
            Assert.AreEqual(2, ScoreSystem.StarsFor(8000, rules));
            Assert.AreEqual(1, ScoreSystem.StarsFor(7999, rules));
            Assert.AreEqual(1, ScoreSystem.StarsFor(1000, rules));
            Assert.AreEqual(0, ScoreSystem.StarsFor(999, rules));
        }

        [TestCase(4999, 0)] [TestCase(5000, 1)] [TestCase(6999, 1)] [TestCase(7000, 2)]
        [TestCase(8999, 2)] [TestCase(9000, 3)] [TestCase(10000, 3)]
        public void DefaultStarBoundaries(int score, int stars)
        {
            Assert.AreEqual(stars, ScoreSystem.StarsFor(score, null));
        }

        [Test] public void ConfigAssetIsUsedByScoreSystem()
        {
            var cfg = ScoringConfig.CreateDefault();
            try
            {
                cfg.rules.runwayOverrunPoints = 10;
                cfg.rules.harshManeuverInterval = 0.5f;
                var s = new ScoreSystem(cfg);
                s.ApplyPenalty(PenaltyType.RunwayOverrun);
                Assert.AreEqual(9990, s.Score);
                Assert.IsTrue(s.ApplyPenalty(PenaltyType.HarshManeuver));
                s.Advance(0.6f);
                Assert.IsTrue(s.ApplyPenalty(PenaltyType.HarshManeuver));
            }
            finally { Object.DestroyImmediate(cfg); }
        }

        [Test] public void CustomDamageCap()
        {
            var s = new ScoreSystem(new ScoringRules { maxDamagePenalty = 2000 });
            s.ApplyPenalty(PenaltyType.Damage, 100f);
            Assert.AreEqual(8000, s.Score);
        }

        [Test] public void NullConfigFallsBackToDefaults()
        {
            var s = new ScoreSystem((ScoringConfig)null);
            Assert.AreEqual(10000, s.Score);
        }
    }
}
