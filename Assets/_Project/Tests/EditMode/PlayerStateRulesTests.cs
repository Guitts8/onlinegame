using Game.Player;
using NUnit.Framework;

namespace Game.Tests
{
    public class PlayerStateRulesTests
    {
        [Test]
        public void Normal_CanStartDashing()
        {
            Assert.IsTrue(PlayerStateRules.CanTransition(PlayerState.Normal, PlayerState.Dashing));
        }

        [Test]
        public void Dashing_ReturnsToNormal()
        {
            Assert.IsTrue(PlayerStateRules.CanTransition(PlayerState.Dashing, PlayerState.Normal));
        }

        [Test]
        public void Dashing_CannotDashAgainMidDash()
        {
            Assert.IsFalse(PlayerStateRules.CanTransition(PlayerState.Dashing, PlayerState.Dashing));
        }

        [Test]
        public void Normal_ToNormal_IsNotATransition()
        {
            Assert.IsFalse(PlayerStateRules.CanTransition(PlayerState.Normal, PlayerState.Normal));
        }

        [Test]
        public void Normal_And_Dashing_CanDie()
        {
            Assert.IsTrue(PlayerStateRules.CanTransition(PlayerState.Normal, PlayerState.Dead));
            Assert.IsTrue(PlayerStateRules.CanTransition(PlayerState.Dashing, PlayerState.Dead));
        }

        [Test]
        public void Dead_IsFinal()
        {
            Assert.IsFalse(PlayerStateRules.CanTransition(PlayerState.Dead, PlayerState.Normal));
            Assert.IsFalse(PlayerStateRules.CanTransition(PlayerState.Dead, PlayerState.Dashing));
            Assert.IsFalse(PlayerStateRules.CanTransition(PlayerState.Dead, PlayerState.Dead));
        }
    }
}
