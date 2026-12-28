using NUnit.Framework;
using Aviao.Flight;

namespace Aviao.Tests
{
    public class PropellerModelTests
    {
        [Test]
        public void MotorFuncionando_GiraPelaPotencia_EViraDisco()
        {
            Assert.AreEqual(PropellerModel.IdleDegPerSec, PropellerModel.TargetDegPerSec(true, false, 0f));
            Assert.AreEqual(PropellerModel.MaxDegPerSec, PropellerModel.TargetDegPerSec(true, false, 1f));
            Assert.IsTrue(PropellerModel.ShowsAsDisc(PropellerModel.TargetDegPerSec(true, false, 0.4f)));
        }

        [Test]
        public void MotorFalhouOuHeliceArrancada_ParaEMostraAsPas()
        {
            Assert.AreEqual(0f, PropellerModel.TargetDegPerSec(true, true, 1f));
            Assert.AreEqual(0f, PropellerModel.TargetDegPerSec(false, false, 1f));
            Assert.IsFalse(PropellerModel.ShowsAsDisc(0f));
        }
    }
}
