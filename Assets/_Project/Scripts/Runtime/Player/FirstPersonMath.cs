using UnityEngine;

namespace Game.Player
{
    /// <summary>
    /// The movement and look rules with no components involved. <see cref="PlayerMotor"/> and
    /// <see cref="PlayerLook"/> feed them input and time; tests call them directly.
    /// </summary>
    public static class FirstPersonMath
    {
        /// <summary>
        /// Moves the horizontal velocity toward the target at a fixed rate. With input it uses
        /// <paramref name="acceleration"/>; with no input it uses <paramref name="deceleration"/>.
        /// </summary>
        /// <remarks>
        /// A fixed rate (MoveTowards) instead of a lerp: a lerp never quite reaches the target and
        /// its feel changes with frame rate, while a fixed rate reaches it in a predictable time.
        /// </remarks>
        public static Vector3 StepHorizontalVelocity(
            Vector3 current, Vector3 target, float acceleration, float deceleration, float deltaTime)
        {
            float rate = target.sqrMagnitude > 0f ? acceleration : deceleration;
            return Vector3.MoveTowards(current, target, rate * deltaTime);
        }

        /// <summary>
        /// Applies gravity to the vertical speed. While grounded and not moving up, the speed is pinned
        /// to a small downward value instead of growing forever, so walking off a ledge starts a fresh fall.
        /// </summary>
        public static float StepVerticalSpeed(
            float current, bool grounded, float gravity, float maxFallSpeed, float groundedStickSpeed, float deltaTime)
        {
            if (grounded && current <= 0f) return -groundedStickSpeed;
            return Mathf.Max(current - gravity * deltaTime, -maxFallSpeed);
        }

        /// <summary>Upward launch speed that peaks exactly at <paramref name="height"/> under <paramref name="gravity"/>.</summary>
        /// <remarks>From v² = 2gh: the speed lost while rising equals the speed needed to reach that height.</remarks>
        public static float JumpSpeed(float height, float gravity) => Mathf.Sqrt(2f * gravity * height);

        /// <summary>Gravity that makes a jump of <paramref name="height"/> peak after <paramref name="timeToApex"/> seconds.</summary>
        /// <remarks>
        /// From h = g·t² / 2. Designers tune a jump by how high and how fast it feels; gravity is the result, not an input.
        /// </remarks>
        public static float JumpGravity(float height, float timeToApex) => 2f * height / (timeToApex * timeToApex);

        /// <summary>Rising uses the normal gravity; the peak and the fall use the stronger one, so jumps do not float.</summary>
        public static float GravityFor(float verticalSpeed, float riseGravity, float fallGravity)
        {
            return verticalSpeed > 0f ? riseGravity : fallGravity;
        }

        /// <summary>
        /// Converts this frame's look input into degrees (x = yaw, y = pitch).
        /// Mouse delta is already the movement of one frame, so it is not scaled by time;
        /// the stick is a rate, so it is.
        /// </summary>
        public static Vector2 LookDegrees(
            Vector2 mouseDelta, Vector2 stick, float mouseSensitivity, float stickLookSpeed, float deltaTime)
        {
            return mouseDelta * mouseSensitivity + stick * (stickLookSpeed * deltaTime);
        }

        public static float ClampPitch(float pitch, float maxPitch) => Mathf.Clamp(pitch, -maxPitch, maxPitch);
    }
}
