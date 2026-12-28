using System;
using NUnit.Framework;
using UnityEngine;
using Aviao.Data;

namespace Aviao.Tests
{
    /// <summary>Confere os 5 arquivos de fase de verdade (Assets/Resources/Fases).</summary>
    public class FaseConfigTests
    {
        static FaseConfig[] Load()
        {
            var all = Resources.LoadAll<FaseConfig>("Fases");
            Array.Sort(all, (a, b) => a.order.CompareTo(b.order));
            return all;
        }

        [Test] public void ThereAreFivePhasesInOrderWithUniqueIds()
        {
            var all = Load();
            Assert.AreEqual(5, all.Length);
            for (int i = 0; i < all.Length; i++)
            {
                Assert.AreEqual(i + 1, all[i].order);
                Assert.AreEqual("fase-" + (i + 1), all[i].id);
            }
        }

        [Test] public void EveryPhaseHasValidValues()
        {
            foreach (var f in Load())
                Assert.IsEmpty(f.Problems(), f.name + ": " + string.Join(", ", f.Problems()));
        }

        [Test] public void FailureComesAfterStartAndSpeedIsAboveStall()
        {
            foreach (var f in Load())
            {
                Assert.Greater(f.failureSeconds, 0f, f.name);
                Assert.Greater(f.startSpeedKmh, AircraftCatalog.Create(f.aircraftModel).StallSpeedKmh, f.name);
            }
        }

        [Test] public void AircraftAndWindFollowThePlan()
        {
            var all = Load();
            int[] planes = { AircraftCatalog.HighWing, AircraftCatalog.HighWing, AircraftCatalog.HighWing, AircraftCatalog.Guarani, AircraftCatalog.Carcara };
            for (int i = 0; i < all.Length; i++) Assert.AreEqual(planes[i], all[i].aircraftModel, all[i].name);
            Assert.AreEqual(0f, all[0].windMs);
            Assert.AreEqual(0f, all[1].windMs);
        }

        [Test] public void PhaseTurnsIntoAMissionWithTheSameRunway()
        {
            var f = Load()[2];
            var m = f.ToMission();
            Assert.AreEqual(f.id, m.missionId);
            Assert.AreEqual(f.runwayLength, m.runway.endZ - m.runway.startZ, 0.01f);
            Assert.IsTrue(m.alternate.Contains(f.alternateCenterX, f.alternateCenterZ));
            Assert.IsFalse(m.runway.Contains(f.alternateCenterX, f.alternateCenterZ));
            UnityEngine.Object.DestroyImmediate(m);
        }
    }
}
