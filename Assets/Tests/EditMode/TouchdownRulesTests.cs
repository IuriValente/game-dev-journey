using NUnit.Framework;
using Aviao.Scoring;

namespace Aviao.Tests
{
    public class TouchdownRulesTests
    {
        [Test]
        public void PousoBomNaPista_NaoQuebraNada()
        {
            Assert.IsNull(TouchdownRules.BrokenGear(1.5f, 33f, 3f, 1f, true));
        }

        [Test]
        public void RapidoNoMato_QuebraRodaDaFrente()
        {
            Assert.AreEqual("GearFront", TouchdownRules.BrokenGear(1.5f, 34f, 0f, 0f, false));
            Assert.IsNull(TouchdownRules.BrokenGear(1.5f, 27f, 0f, 0f, false));
        }

        [Test]
        public void Torto_QuebraARodaDoLadoBaixo()
        {
            Assert.AreEqual("GearLeft", TouchdownRules.BrokenGear(1f, 28f, 20f, 0f, true));
            Assert.AreEqual("GearRight", TouchdownRules.BrokenGear(1f, 28f, -20f, 0f, true));
        }

        [Test]
        public void PousarForaDaPista_TiraPontos()
        {
            var s = new ScoreSystem();
            Assert.IsTrue(s.ApplyPenalty(PenaltyType.OffRunway));
            Assert.AreEqual(7500, s.Score);
            Assert.AreEqual(2, s.Stars);
        }
    }
}
