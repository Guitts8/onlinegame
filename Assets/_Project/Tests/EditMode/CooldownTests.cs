using Game.Core.Timing;
using NUnit.Framework;

namespace Game.Tests
{
    public class CooldownTests
    {
        [Test]
        public void IsReady_AtStart()
        {
            var cooldown = new Cooldown(1f);
            Assert.IsTrue(cooldown.IsReady(0f));
        }

        [Test]
        public void TryConsume_BlocksUntilDurationPasses()
        {
            var cooldown = new Cooldown(1f);

            Assert.IsTrue(cooldown.TryConsume(10f));
            Assert.IsFalse(cooldown.TryConsume(10.5f));
            Assert.IsTrue(cooldown.TryConsume(11f));
        }

        [Test]
        public void Remaining_And_Progress_TrackTime()
        {
            var cooldown = new Cooldown(2f);
            cooldown.TryConsume(0f);

            Assert.AreEqual(1.5f, cooldown.Remaining(0.5f), 1e-5f);
            Assert.AreEqual(0.25f, cooldown.Progress(0.5f), 1e-5f);
            Assert.AreEqual(0f, cooldown.Remaining(5f), 1e-5f);
            Assert.AreEqual(1f, cooldown.Progress(5f), 1e-5f);
        }

        [Test]
        public void ZeroDuration_IsAlwaysReady()
        {
            var cooldown = new Cooldown(0f);
            Assert.IsTrue(cooldown.TryConsume(1f));
            Assert.IsTrue(cooldown.TryConsume(1f));
            Assert.AreEqual(1f, cooldown.Progress(1f));
        }

        [Test]
        public void Reset_MakesItReadyImmediately()
        {
            var cooldown = new Cooldown(5f);
            cooldown.TryConsume(1f);
            cooldown.Reset();
            Assert.IsTrue(cooldown.IsReady(1f));
        }
    }
}
