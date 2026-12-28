using NUnit.Framework;
using Aviao.Flow;

namespace Aviao.Tests
{
    public class GameFlowTests
    {
        static readonly GameState[] All =
            { GameState.Menu, GameState.Briefing, GameState.Flying, GameState.Paused, GameState.Result };

        [Test] public void StartsInMenuByDefault()
        {
            Assert.AreEqual(GameState.Menu, new GameFlow().State);
            Assert.AreEqual(GameState.Flying, new GameFlow(GameState.Flying).State);
        }

        [Test] public void HappyPathMenuToResult()
        {
            var f = new GameFlow();
            Assert.IsTrue(f.OpenBriefing());
            Assert.IsTrue(f.StartFlying());
            Assert.IsTrue(f.Pause());
            Assert.AreEqual(GameState.Paused, f.State);
            Assert.IsTrue(f.Resume());
            Assert.IsTrue(f.Finish());
            Assert.AreEqual(GameState.Result, f.State);
            Assert.IsTrue(f.BackToMenu());
        }

        [Test] public void EveryTransitionMatchesTheTable()
        {
            // pares validos (de, para)
            var valid = new[]
            {
                (GameState.Menu, GameState.Briefing),
                (GameState.Briefing, GameState.Flying), (GameState.Briefing, GameState.Menu),
                (GameState.Flying, GameState.Paused), (GameState.Flying, GameState.Result),
                (GameState.Paused, GameState.Flying), (GameState.Paused, GameState.Menu),
                (GameState.Result, GameState.Menu), (GameState.Result, GameState.Briefing),
            };
            foreach (var from in All)
                foreach (var to in All)
                {
                    bool expected = System.Array.IndexOf(valid, (from, to)) >= 0;
                    Assert.AreEqual(expected, GameFlow.CanTransition(from, to), from + " -> " + to);
                    var f = new GameFlow(from);
                    Assert.AreEqual(expected, f.TryTransitionTo(to), from + " -> " + to);
                    Assert.AreEqual(expected ? to : from, f.State);
                }
        }

        [Test] public void InvalidTransitionDoesNotRaiseEvent()
        {
            var f = new GameFlow();
            int calls = 0;
            f.StateChanged += (a, b) => calls++;
            Assert.IsFalse(f.StartFlying());
            Assert.IsFalse(f.Finish());
            Assert.AreEqual(0, calls);
            Assert.AreEqual(GameState.Menu, f.State);
        }

        [Test] public void StateChangedReportsFromAndTo()
        {
            var f = new GameFlow();
            GameState from = GameState.Result, to = GameState.Result;
            f.StateChanged += (a, b) => { from = a; to = b; };
            f.OpenBriefing();
            Assert.AreEqual(GameState.Menu, from);
            Assert.AreEqual(GameState.Briefing, to);
        }

        [Test] public void ResumeOnlyWorksWhenPaused()
        {
            var f = new GameFlow(GameState.Flying);
            Assert.IsFalse(f.Resume());
        }

        [TestCase(GameState.Flying)]
        [TestCase(GameState.Paused)]
        [TestCase(GameState.Result)]
        public void RestartGoesToFlyingAndRaisesEvent(GameState start)
        {
            var f = new GameFlow(start);
            int restarted = 0;
            f.Restarted += () => restarted++;
            Assert.IsTrue(f.Restart());
            Assert.AreEqual(GameState.Flying, f.State);
            Assert.AreEqual(1, restarted);
        }

        [TestCase(GameState.Menu)]
        [TestCase(GameState.Briefing)]
        public void RestartIsInvalidOutsideTheMission(GameState start)
        {
            var f = new GameFlow(start);
            Assert.IsFalse(f.Restart());
            Assert.AreEqual(start, f.State);
        }
    }
}
