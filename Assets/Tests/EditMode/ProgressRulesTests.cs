using NUnit.Framework;
using Aviao.Phases;
using Aviao.Save;
using Aviao.Scoring;

namespace Aviao.Tests
{
    public class ProgressRulesTests
    {
        const int Count = 5;

        static bool Fly(SaveData d, int index, LandingOutcome outcome, int score, int meta = 5000)
        {
            return ProgressRules.Register(d, "fase-" + (index + 1), index, Count, outcome, score, 2, meta);
        }

        [Test] public void OnlyFirstPhaseStartsUnlocked()
        {
            var d = new SaveData();
            Assert.IsTrue(ProgressRules.IsUnlocked(d, 0));
            for (int i = 1; i < Count; i++) Assert.IsFalse(ProgressRules.IsUnlocked(d, i), "fase " + (i + 1));
        }

        [Test] public void PassingUnlocksOnlyTheNextOne()
        {
            var d = new SaveData();
            Fly(d, 0, LandingOutcome.Rough, 5000);
            Assert.IsTrue(ProgressRules.IsUnlocked(d, 1));
            Assert.IsFalse(ProgressRules.IsUnlocked(d, 2));
        }

        [Test] public void LockedPhaseCannotBeSkippedInto()
        {
            var d = new SaveData();
            Assert.IsFalse(Fly(d, 3, LandingOutcome.Safe, 10000));
            Assert.AreEqual(1, d.unlockedPhases);
            Assert.AreEqual(0, d.missions.Count);
        }

        [Test] public void BelowGoalOrCrashDoesNotUnlock()
        {
            var d = new SaveData();
            Fly(d, 0, LandingOutcome.Safe, 4999);
            Fly(d, 0, LandingOutcome.Failed, 10000);
            Assert.IsFalse(ProgressRules.IsUnlocked(d, 1));
        }

        [Test] public void LastPhaseDoesNotUnlockBeyondTheList()
        {
            var d = new SaveData { unlockedPhases = Count };
            Fly(d, Count - 1, LandingOutcome.Safe, 10000);
            Assert.AreEqual(Count, d.unlockedPhases);
            Assert.IsFalse(ProgressRules.CanAdvance(d, Count - 1, Count, LandingOutcome.Safe));
        }

        [Test] public void KeepsTheBestOutcomeAndScore()
        {
            var d = new SaveData();
            Fly(d, 0, LandingOutcome.Safe, 9000);
            Assert.IsFalse(Fly(d, 0, LandingOutcome.Rough, 6000), "pior nao muda nada");
            Assert.AreEqual(LandingOutcome.Safe, ProgressRules.BestOutcome(d, "fase-1"));
            Assert.AreEqual(9000, d.Find("fase-1").bestScore);
        }

        [Test] public void ProgressSurvivesSaveAndLoad()
        {
            var disk = new MemoryFileStore();
            var a = new SaveService(disk, "save.json");
            a.Load();
            Fly(a.Data, 0, LandingOutcome.Rough, 7000);
            Assert.IsTrue(a.Save());

            var b = new SaveService(disk, "save.json");
            b.Load();
            Assert.AreEqual(2, b.Data.unlockedPhases);
            Assert.AreEqual(LandingOutcome.Rough, ProgressRules.BestOutcome(b.Data, "fase-1"));
            Assert.AreEqual(7000, b.Data.Find("fase-1").bestScore);
        }

        [Test] public void OldSaveStartsAtPhaseOneAndKeepsScores()
        {
            var d = new SaveData { version = 1, unlockedPhases = 0 };
            d.RecordResult("fase01_falha_motor", 8000, 2);
            Assert.IsTrue(SaveMigrator.Migrate(d));
            Assert.AreEqual(1, d.unlockedPhases);
            Assert.AreEqual(8000, d.Find("fase01_falha_motor").bestScore);
        }

        [Test] public void ResetClearsOnlyPhaseProgress()
        {
            var d = new SaveData();
            d.settings.masterVolume = 0.3f;
            d.RecordResult("fase01_falha_motor", 8000, 2);
            Fly(d, 0, LandingOutcome.Safe, 9000);
            ProgressRules.Reset(d, new[] { "fase-1", "fase-2" });
            Assert.AreEqual(1, d.unlockedPhases);
            Assert.IsNull(d.Find("fase-1"));
            Assert.IsNotNull(d.Find("fase01_falha_motor"));
            Assert.AreEqual(0.3f, d.settings.masterVolume);
        }

        [Test] public void OutcomeDependsOnTouchdownAndDamage()
        {
            var clean = new ScoreSystem();
            var hard = new ScoreSystem();
            hard.ApplyPenalty(PenaltyType.HardLanding);
            Assert.AreEqual(LandingOutcome.Safe, OutcomeRules.Classify(true, 0f, clean.History));
            Assert.AreEqual(LandingOutcome.Rough, OutcomeRules.Classify(true, 0f, hard.History));
            Assert.AreEqual(LandingOutcome.Rough, OutcomeRules.Classify(true, 10f, clean.History));
            Assert.AreEqual(LandingOutcome.Failed, OutcomeRules.Classify(false, 0f, clean.History));
        }

        [Test] public void AlternateAreaCostsLessThanOffRunway()
        {
            var alternate = new ScoreSystem();
            var off = new ScoreSystem();
            alternate.ApplyPenalty(PenaltyType.AlternateArea);
            off.ApplyPenalty(PenaltyType.OffRunway);
            Assert.AreEqual(9000, alternate.Score);
            Assert.Less(off.Score, alternate.Score);
        }
    }
}
