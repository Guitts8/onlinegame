using System;
using Game.Player;
using NUnit.Framework;

namespace Game.Tests
{
    public class JumpRulesTests
    {
        private const float Frame = 0.016f;

        private static JumpKind PressThisFrame(JumpRules rules, bool grounded)
        {
            rules.Tick(Frame, grounded);
            rules.Press();
            return rules.TryJump();
        }

        [Test]
        public void NoPress_NoJump()
        {
            var rules = new JumpRules(airJumps: 1, coyoteTime: 0.1f, bufferTime: 0.1f);
            rules.Tick(Frame, grounded: true);

            Assert.AreEqual(JumpKind.None, rules.TryJump());
        }

        [Test]
        public void Grounded_Press_GivesGroundJump()
        {
            var rules = new JumpRules(airJumps: 1, coyoteTime: 0.1f, bufferTime: 0.1f);

            Assert.AreEqual(JumpKind.Ground, PressThisFrame(rules, grounded: true));
        }

        [Test]
        public void AfterGroundJump_NextPressIsAnAirJump_ThenNothing()
        {
            var rules = new JumpRules(airJumps: 1, coyoteTime: 0.1f, bufferTime: 0.1f);
            PressThisFrame(rules, grounded: true);

            Assert.AreEqual(JumpKind.Air, PressThisFrame(rules, grounded: false));
            Assert.AreEqual(JumpKind.None, PressThisFrame(rules, grounded: false));
        }

        [Test]
        public void AirJumps_RefillOnLanding()
        {
            var rules = new JumpRules(airJumps: 1, coyoteTime: 0.1f, bufferTime: 0.1f);
            rules.Tick(1f, grounded: false);
            PressThisFrame(rules, grounded: false);
            Assert.AreEqual(0, rules.AirJumpsLeft);

            rules.Tick(Frame, grounded: true);

            Assert.AreEqual(1, rules.AirJumpsLeft);
        }

        [Test]
        public void CoyoteTime_GroundJumpShortlyAfterLeavingTheGround()
        {
            var rules = new JumpRules(airJumps: 0, coyoteTime: 0.1f, bufferTime: 0.1f);
            rules.Tick(Frame, grounded: true);
            rules.Tick(0.05f, grounded: false);

            Assert.AreEqual(JumpKind.Ground, PressThisFrame(rules, grounded: false));
        }

        [Test]
        public void CoyoteTime_Expired_FallsBackToAirJump()
        {
            var rules = new JumpRules(airJumps: 1, coyoteTime: 0.1f, bufferTime: 0.1f);
            rules.Tick(Frame, grounded: true);
            rules.Tick(0.2f, grounded: false);

            Assert.AreEqual(JumpKind.Air, PressThisFrame(rules, grounded: false));
        }

        [Test]
        public void Buffer_PressJustBeforeLanding_JumpsOnLanding()
        {
            var rules = new JumpRules(airJumps: 0, coyoteTime: 0.1f, bufferTime: 0.1f);
            rules.Tick(1f, grounded: false);
            Assert.AreEqual(JumpKind.None, PressThisFrame(rules, grounded: false));

            rules.Tick(0.05f, grounded: true);

            Assert.AreEqual(JumpKind.Ground, rules.TryJump());
        }

        [Test]
        public void Buffer_Expired_DoesNotJumpOnLanding()
        {
            var rules = new JumpRules(airJumps: 0, coyoteTime: 0.1f, bufferTime: 0.1f);
            rules.Tick(1f, grounded: false);
            PressThisFrame(rules, grounded: false);

            rules.Tick(0.2f, grounded: true);

            Assert.AreEqual(JumpKind.None, rules.TryJump());
        }

        [Test]
        public void ZeroWindows_PressOnTheGroundStillJumps()
        {
            var rules = new JumpRules(airJumps: 0, coyoteTime: 0f, bufferTime: 0f);

            Assert.AreEqual(JumpKind.Ground, PressThisFrame(rules, grounded: true));
        }

        [Test]
        public void NegativeAirJumps_Throws()
        {
            Assert.Throws<ArgumentOutOfRangeException>(() => new JumpRules(-1, 0.1f, 0.1f));
        }
    }
}
