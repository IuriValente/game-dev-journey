using NUnit.Framework;
using Aviao.Data;
using Aviao.Flight;

namespace Aviao.Tests
{
    public class GLoadRulesTests
    {
        [Test]
        public void DentroDoLimite_NaoDanifica()
        {
            Assert.AreEqual(0f, GLoadRules.DamagePerSecond(6.9f, 7f, 3.5f));
            Assert.AreEqual(0f, GLoadRules.DamagePerSecond(-3.4f, 7f, 3.5f));
        }

        [Test]
        public void AcimaDoLimite_Danifica_EMuitoAcimaQuebra()
        {
            Assert.Greater(GLoadRules.DamagePerSecond(8f, 7f, 3.5f), 0f);
            Assert.Greater(GLoadRules.DamagePerSecond(-4f, 7f, 3.5f), 0f);
            Assert.IsFalse(GLoadRules.BeyondUltimate(10f, 7f, 3.5f));
            Assert.IsTrue(GLoadRules.BeyondUltimate(11f, 7f, 3.5f));
        }

        [Test]
        public void SemLimite_NuncaDanifica()
        {
            Assert.AreEqual(0f, GLoadRules.DamagePerSecond(20f, 0f, 0f));
            Assert.IsFalse(GLoadRules.BeyondUltimate(20f, 0f, 0f));
        }

        [Test]
        public void SoOCarcaraTemTurbinaELimite()
        {
            var c = AircraftCatalog.Create(AircraftCatalog.Carcara);
            Assert.IsTrue(c.turbine);
            Assert.AreEqual(7f, c.gLimitPositive);
            Assert.IsFalse(AircraftCatalog.Create(AircraftCatalog.Guarani).turbine);
        }
    }
}
