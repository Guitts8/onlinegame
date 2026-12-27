using UnityEngine;

namespace Game.Player
{
    /// <summary>
    /// Tuning values for first-person movement and look. One asset shared by the player prefab,
    /// so values can be tweaked in Play Mode and kept without touching code.
    /// </summary>
    [CreateAssetMenu(fileName = "PlayerConfig", menuName = "Game/Player Config")]
    public sealed class PlayerConfig : ScriptableObject
    {
        [Header("Movement")]
        [Tooltip("Top walking speed in meters per second. Base value of the MoveSpeed stat, which upgrades modify.")]
        [SerializeField, Min(0f)] private float moveSpeed = 7f;

        [Tooltip("Meters per second gained each second while there is input. Higher feels snappier.")]
        [SerializeField, Min(0f)] private float acceleration = 60f;

        [Tooltip("Meters per second lost each second after input is released. Higher than acceleration makes stops feel firm.")]
        [SerializeField, Min(0f)] private float deceleration = 80f;

        [Header("Jump")]
        [Tooltip("Height of a ground jump in meters.")]
        [SerializeField, Min(0f)] private float jumpHeight = 1.6f;

        [Tooltip("Seconds a ground jump takes to reach its peak. Together with Jump Height this sets the rising gravity: lower is snappier.")]
        [SerializeField, Min(0.01f)] private float timeToApex = 0.28f;

        [Tooltip("Jumps allowed while airborne, refilled on landing. 1 gives a double jump.")]
        [SerializeField, Min(0)] private int airJumps = 1;

        [Tooltip("Height gained by an air jump, in meters, measured from where it starts.")]
        [SerializeField, Min(0f)] private float airJumpHeight = 1.2f;

        [Tooltip("Seconds after walking off a ledge during which a ground jump still works.")]
        [SerializeField, Min(0f)] private float coyoteTime = 0.1f;

        [Tooltip("Seconds a jump press is remembered before landing, so pressing slightly early still jumps.")]
        [SerializeField, Min(0f)] private float jumpBufferTime = 0.1f;

        [Header("Gravity")]
        [Tooltip("Falling gravity as a multiple of the rising gravity. Above 1 makes the player drop fast instead of floating at the peak.")]
        [SerializeField, Min(1f)] private float fallGravityMultiplier = 1.6f;

        [Tooltip("Maximum falling speed in m/s.")]
        [SerializeField, Min(0f)] private float maxFallSpeed = 50f;

        [Tooltip("Small downward speed kept while grounded, so the controller stays snapped to slopes and steps.")]
        [SerializeField, Min(0f)] private float groundedStickSpeed = 2f;

        [Header("Health")]
        [Tooltip("Player health at the start of a match.")]
        [SerializeField, Min(1f)] private float maxHealth = 100f;

        [Tooltip("Seconds of invulnerability after taking a hit, so one crowd attack does not land several hits at once.")]
        [SerializeField, Min(0f)] private float hitInvulnerabilitySeconds = 0.6f;

        [Header("Look")]
        [Tooltip("Degrees turned per pixel of mouse movement.")]
        [SerializeField, Min(0f)] private float mouseSensitivity = 0.1f;

        [Tooltip("Degrees turned per second with the right stick fully pushed.")]
        [SerializeField, Min(0f)] private float stickLookSpeed = 180f;

        [Tooltip("How far up or down the player can look, in degrees from the horizon.")]
        [SerializeField, Range(0f, 89f)] private float maxPitch = 85f;

        public float MoveSpeed => moveSpeed;
        public float Acceleration => acceleration;
        public float Deceleration => deceleration;
        public float JumpHeight => jumpHeight;
        public int AirJumps => airJumps;
        public float AirJumpHeight => airJumpHeight;
        public float CoyoteTime => coyoteTime;
        public float JumpBufferTime => jumpBufferTime;
        public float RiseGravity => FirstPersonMath.JumpGravity(jumpHeight, timeToApex);
        public float FallGravity => RiseGravity * fallGravityMultiplier;
        public float MaxFallSpeed => maxFallSpeed;
        public float GroundedStickSpeed => groundedStickSpeed;
        public float MaxHealth => maxHealth;
        public float HitInvulnerabilitySeconds => hitInvulnerabilitySeconds;
        public float MouseSensitivity => mouseSensitivity;
        public float StickLookSpeed => stickLookSpeed;
        public float MaxPitch => maxPitch;
    }
}
