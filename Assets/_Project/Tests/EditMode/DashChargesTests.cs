using System;
using Game.Player;
using NUnit.Framework;

namespace Game.Tests
{
    public class DashChargesTests
    {
        private const float Tolerance = 0.0001f;

        [Test]
        public void StartsFull()
        {
            var charges = new DashCharges(3, 1.5f);

            Assert.AreEqual(3, charges.Current);
            Assert.IsTrue(charges.IsFull);
            Assert.AreEqual(0f, charges.RechargeProgress, Tolerance);
        }

        [Test]
        public void TryConsume_SpendsOneCharge()
        {
            var charges = new DashCharges(3, 1.5f);

            Assert.IsTrue(charges.TryConsume());
            Assert.AreEqual(2, charges.Current);
        }

        [Test]
        public void TryConsume_WhenEmpty_FailsAndSpendsNothing()
        {
            var charges = new DashCharges(1, 1.5f);
            charges.TryConsume();

            Assert.IsFalse(charges.TryConsume());
            Assert.AreEqual(0, charges.Current);
        }

        [Test]
        public void Tick_RechargesOneChargeAtATime()
        {
            var charges = new DashCharges(3, 1.5f);
            charges.TryConsume();
            charges.TryConsume();

            charges.Tick(1.5f);
            Assert.AreEqual(2, charges.Current);

            charges.Tick(1.5f);
            Assert.AreEqual(3, charges.Current);
        }

        [Test]
        public void Tick_ReportsProgressOfTheRechargingCharge()
        {
            var charges = new DashCharges(3, 2f);
            charges.TryConsume();

            charges.Tick(0.5f);

            Assert.AreEqual(0.25f, charges.RechargeProgress, Tolerance);
        }

        [Test]
        public void TryConsume_WhileRecharging_KeepsProgress()
        {
            var charges = new DashCharges(3, 2f);
            charges.TryConsume();
            charges.Tick(1f);

            charges.TryConsume();

            Assert.AreEqual(1, charges.Current);
            Assert.AreEqual(0.5f, charges.RechargeProgress, Tolerance);
            charges.Tick(1f);
            Assert.AreEqual(2, charges.Current);
        }

        [Test]
        public void Tick_LongFrame_RechargesSeveralButNeverAboveMax()
        {
            var charges = new DashCharges(3, 1.5f);
            charges.TryConsume();
            charges.TryConsume();
            charges.TryConsume();

            charges.Tick(100f);

            Assert.AreEqual(3, charges.Current);
            Assert.AreEqual(0f, charges.RechargeProgress, Tolerance);
        }

        [Test]
        public void Tick_LeftoverTimeIsDroppedOnceFull()
        {
            var charges = new DashCharges(2, 1f);
            charges.TryConsume();
            charges.Tick(1.9f);

            charges.TryConsume();

            Assert.AreEqual(0f, charges.RechargeProgress, Tolerance);
        }

        [Test]
        public void ZeroRechargeTime_RefillsOnNextTick()
        {
            var charges = new DashCharges(2, 0f);
            charges.TryConsume();
            charges.TryConsume();

            charges.Tick(0f);

            Assert.AreEqual(2, charges.Current);
        }

        [Test]
        public void LessThanOneCharge_Throws()
        {
            Assert.Throws<ArgumentOutOfRangeException>(() => new DashCharges(0, 1f));
        }
    }
}
