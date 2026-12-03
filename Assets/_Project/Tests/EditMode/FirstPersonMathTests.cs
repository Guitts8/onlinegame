using Game.Player;
using NUnit.Framework;
using UnityEngine;

namespace Game.Tests
{
    public class FirstPersonMathTests
    {
        private const float Tolerance = 0.0001f;

        [Test]
        public void HorizontalVelocity_WithInput_GainsAccelerationTimesDeltaTime()
        {
            Vector3 result = FirstPersonMath.StepHorizontalVelocity(
                Vector3.zero, new Vector3(10f, 0f, 0f), acceleration: 20f, deceleration: 50f, deltaTime: 0.1f);

            Assert.AreEqual(2f, result.x, Tolerance);
        }

        [Test]
        public void HorizontalVelocity_NeverOvershootsTarget()
        {
            Vector3 result = FirstPersonMath.StepHorizontalVelocity(
                new Vector3(9.5f, 0f, 0f), new Vector3(10f, 0f, 0f), acceleration: 20f, deceleration: 50f, deltaTime: 0.1f);

            Assert.AreEqual(10f, result.x, Tolerance);
        }

        [Test]
        public void HorizontalVelocity_WithoutInput_UsesDeceleration()
        {
            Vector3 result = FirstPersonMath.StepHorizontalVelocity(
                new Vector3(10f, 0f, 0f), Vector3.zero, acceleration: 20f, deceleration: 50f, deltaTime: 0.1f);

            Assert.AreEqual(5f, result.x, Tolerance);
        }

        [Test]
        public void VerticalSpeed_Grounded_IsPinnedToStickSpeed()
        {
            float result = FirstPersonMath.StepVerticalSpeed(
                -30f, grounded: true, gravity: 25f, maxFallSpeed: 50f, groundedStickSpeed: 2f, deltaTime: 0.1f);

            Assert.AreEqual(-2f, result, Tolerance);
        }

        [Test]
        public void VerticalSpeed_Airborne_AppliesGravity()
        {
            float result = FirstPersonMath.StepVerticalSpeed(
                0f, grounded: false, gravity: 25f, maxFallSpeed: 50f, groundedStickSpeed: 2f, deltaTime: 0.1f);

            Assert.AreEqual(-2.5f, result, Tolerance);
        }

        [Test]
        public void VerticalSpeed_Airborne_IsCappedAtMaxFallSpeed()
        {
            float result = FirstPersonMath.StepVerticalSpeed(
                -49f, grounded: false, gravity: 25f, maxFallSpeed: 50f, groundedStickSpeed: 2f, deltaTime: 0.1f);

            Assert.AreEqual(-50f, result, Tolerance);
        }

        [Test]
        public void VerticalSpeed_GroundedButMovingUp_StillAppliesGravity()
        {
            float result = FirstPersonMath.StepVerticalSpeed(
                5f, grounded: true, gravity: 25f, maxFallSpeed: 50f, groundedStickSpeed: 2f, deltaTime: 0.1f);

            Assert.AreEqual(2.5f, result, Tolerance);
        }

        [Test]
        public void LookDegrees_MouseIgnoresDeltaTime_StickScalesWithIt()
        {
            Vector2 mouseOnly = FirstPersonMath.LookDegrees(
                new Vector2(100f, 0f), Vector2.zero, mouseSensitivity: 0.1f, stickLookSpeed: 180f, deltaTime: 0.5f);
            Vector2 stickOnly = FirstPersonMath.LookDegrees(
                Vector2.zero, new Vector2(1f, 0f), mouseSensitivity: 0.1f, stickLookSpeed: 180f, deltaTime: 0.5f);

            Assert.AreEqual(10f, mouseOnly.x, Tolerance);
            Assert.AreEqual(90f, stickOnly.x, Tolerance);
        }

        [Test]
        public void ClampPitch_LimitsBothDirections()
        {
            Assert.AreEqual(85f, FirstPersonMath.ClampPitch(120f, 85f), Tolerance);
            Assert.AreEqual(-85f, FirstPersonMath.ClampPitch(-120f, 85f), Tolerance);
            Assert.AreEqual(30f, FirstPersonMath.ClampPitch(30f, 85f), Tolerance);
        }
    }
}
