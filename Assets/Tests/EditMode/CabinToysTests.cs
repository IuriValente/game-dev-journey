using NUnit.Framework;
using UnityEngine;
using Aviao.Toys;

namespace Aviao.Tests
{
    public class CabinToysTests
    {
        [Test]
        public void Mola_SegueOAlvo_E_Para()
        {
            var s = new BobSpring();
            for (int i = 0; i < 600; i++) s.Step(new Vector2(10f, 0f), 2f, 0.15f, 40f, 1f / 60f);
            Assert.AreEqual(10f, s.Angle.x, 0.2f);
            Assert.Less(s.Velocity.magnitude, 1f);
        }

        [Test]
        public void Mola_NaoExplode_ComQuadroLento()
        {
            var s = new BobSpring();
            for (int i = 0; i < 50; i++) s.Step(new Vector2(90f, 90f), 5f, 0.05f, 30f, 0.5f);
            Assert.LessOrEqual(s.Angle.magnitude, 30.01f);
        }

        [Test]
        public void Gravidade_Reta_NaoInclina()
        {
            Assert.AreEqual(0f, BobSpring.Lean(new Vector3(0f, -9.81f, 0f)).magnitude, 0.001f);
            Assert.Greater(BobSpring.Lean(new Vector3(3f, -9.81f, 0f)).x, 10f);
        }

        [Test]
        public void Loja_SoVendeComPontos()
        {
            var w = new CabinWallet(5000);
            CabinItem hula = CabinWallet.Catalog[1], foto = CabinWallet.Catalog[4];
            Assert.IsFalse(w.Select(hula));
            Assert.IsTrue(w.Select(foto));
            Assert.AreEqual(3000, w.Points);
            Assert.IsTrue(w.IsEquipped("foto"));
            w.Select(foto);
            Assert.IsFalse(w.IsEquipped("foto"));
            Assert.AreEqual(3000, w.Points);
            var again = new CabinWallet(w.Points, w.OwnedText, w.EquippedText);
            Assert.IsTrue(again.Owns("foto"));
        }
    }
}
