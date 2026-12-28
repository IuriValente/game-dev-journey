using NUnit.Framework;
using Aviao.Data;
using Aviao.Flow;

namespace Aviao.Tests
{
    public class FailureSchedulerTests
    {
        [Test] public void AfterSecondsFiresOnceAtTheRightTime()
        {
            var s = new FailureScheduler(new FailureSpec
                { type = FailureType.EngineFailure, timing = FailureTiming.AfterSeconds, seconds = 10f });
            FailureType t;
            Assert.IsFalse(s.TryTrigger(0f, out t));
            Assert.IsFalse(s.TryTrigger(9.99f, out t));
            Assert.IsTrue(s.TryTrigger(10f, out t));
            Assert.AreEqual(FailureType.EngineFailure, t);
            Assert.IsTrue(s.Triggered);
            Assert.IsFalse(s.TryTrigger(11f, out t));   // so uma vez
        }

        [Test] public void AtStartFiresImmediately()
        {
            var s = new FailureScheduler(new FailureSpec { type = FailureType.BirdStrike, timing = FailureTiming.AtStart });
            FailureType t;
            Assert.IsTrue(s.TryTrigger(0f, out t));
            Assert.AreEqual(FailureType.BirdStrike, t);
        }

        [Test] public void NoFailureNeverFires()
        {
            var s = new FailureScheduler(new FailureSpec { type = FailureType.None });
            FailureType t;
            Assert.IsFalse(s.TryTrigger(0f, out t));
            Assert.IsFalse(s.TryTrigger(1000f, out t));
            Assert.AreEqual(-1f, s.TriggerTime);
        }

        [Test] public void NullSpecMeansNoFailure()
        {
            var s = new FailureScheduler(null);
            FailureType t;
            Assert.IsFalse(s.TryTrigger(50f, out t));
        }

        [Test] public void ResetAllowsFiringAgain()
        {
            var s = new FailureScheduler(new FailureSpec { seconds = 5f });
            FailureType t;
            Assert.IsTrue(s.TryTrigger(6f, out t));
            s.Reset();
            Assert.IsFalse(s.Triggered);
            Assert.IsFalse(s.TryTrigger(1f, out t));
            Assert.IsTrue(s.TryTrigger(5f, out t));
        }

        [Test] public void DefaultMissionFailsEngineAtTenSeconds()
        {
            var m = MissionDefinition.CreateDefault();
            try
            {
                var s = new FailureScheduler(m.failure);
                Assert.AreEqual(FailureType.EngineFailure, s.Type);
                Assert.AreEqual(10f, s.TriggerTime);
            }
            finally { UnityEngine.Object.DestroyImmediate(m); }
        }
    }
}
