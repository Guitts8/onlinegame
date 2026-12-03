using System;
using Game.Core.Damage;
using NUnit.Framework;

namespace Game.Tests
{
    public class HealthPoolTests
    {
        [Test]
        public void StartsFull()
        {
            var pool = new HealthPool(100f);
            Assert.AreEqual(100f, pool.Current);
            Assert.AreEqual(1f, pool.Normalized);
            Assert.IsFalse(pool.IsDead);
        }

        [Test]
        public void Damage_ReturnsAmountActuallyRemoved()
        {
            var pool = new HealthPool(50f);
            Assert.AreEqual(20f, pool.Damage(20f));
            Assert.AreEqual(30f, pool.Damage(999f)); // only 30 left to remove
            Assert.AreEqual(0f, pool.Current);
        }

        [Test]
        public void ReachingZero_Kills_AndFurtherDamageIsIgnored()
        {
            var pool = new HealthPool(10f);
            pool.Damage(10f);
            Assert.IsTrue(pool.IsDead);
            Assert.AreEqual(0f, pool.Damage(5f));
        }

        [Test]
        public void NegativeOrZeroDamage_DoesNothing()
        {
            var pool = new HealthPool(10f);
            Assert.AreEqual(0f, pool.Damage(0f));
            Assert.AreEqual(0f, pool.Damage(-3f));
            Assert.AreEqual(10f, pool.Current);
        }

        [Test]
        public void Heal_CapsAtMax_AndDoesNotReviveTheDead()
        {
            var pool = new HealthPool(100f);
            pool.Damage(30f);
            Assert.AreEqual(30f, pool.Heal(50f));
            Assert.AreEqual(100f, pool.Current);

            pool.Damage(100f);
            Assert.AreEqual(0f, pool.Heal(50f));
            Assert.IsTrue(pool.IsDead);
        }

        [Test]
        public void SetMax_KeepsThePercentage()
        {
            var pool = new HealthPool(100f);
            pool.Damage(50f);
            pool.SetMax(200f);
            Assert.AreEqual(100f, pool.Current, 1e-4f);
            Assert.AreEqual(0.5f, pool.Normalized, 1e-4f);
        }

        [Test]
        public void Revive_RestoresFullHealth()
        {
            var pool = new HealthPool(40f);
            pool.Damage(40f);
            pool.Revive();
            Assert.IsFalse(pool.IsDead);
            Assert.AreEqual(40f, pool.Current);
        }

        [Test]
        public void NonPositiveMax_Throws()
        {
            Assert.Throws<ArgumentOutOfRangeException>(() => new HealthPool(0f));
            Assert.Throws<ArgumentOutOfRangeException>(() => new HealthPool(10f).SetMax(-1f));
        }
    }
}
