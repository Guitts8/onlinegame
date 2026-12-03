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

        [Header("Gravity")]
        [Tooltip("Downward acceleration in m/s². Stronger than real gravity (9.81) so falls feel heavy.")]
        [SerializeField, Min(0f)] private float gravity = 25f;

        [Tooltip("Maximum falling speed in m/s.")]
        [SerializeField, Min(0f)] private float maxFallSpeed = 50f;

        [Tooltip("Small downward speed kept while grounded, so the controller stays snapped to slopes and steps.")]
        [SerializeField, Min(0f)] private float groundedStickSpeed = 2f;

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
        public float Gravity => gravity;
        public float MaxFallSpeed => maxFallSpeed;
        public float GroundedStickSpeed => groundedStickSpeed;
        public float MouseSensitivity => mouseSensitivity;
        public float StickLookSpeed => stickLookSpeed;
        public float MaxPitch => maxPitch;
    }
}
