using System;
using Game.Core;
using UnityEngine;

namespace Game.Player
{
    /// <summary>
    /// Moves the player: camera-relative walking with acceleration, facing the aim,
    /// and a dodge roll with a short invulnerability window.
    ///
    /// Uses a CharacterController instead of a Rigidbody: an action game wants movement
    /// that responds instantly and never gets pushed around by physics.
    /// </summary>
    [RequireComponent(typeof(CharacterController))]
    public sealed class PlayerMotor : MonoBehaviour
    {
        [Header("Movement")]
        [SerializeField, Min(0f)] private float moveSpeed = 6f;
        [Tooltip("How fast the player reaches full speed (units/s²). Higher = snappier.")]
        [SerializeField, Min(0f)] private float acceleration = 45f;
        [Tooltip("How fast the player stops when input is released. Higher than acceleration feels tight.")]
        [SerializeField, Min(0f)] private float deceleration = 60f;
        [Tooltip("Degrees per second when turning to face the aim.")]
        [SerializeField, Min(0f)] private float turnSpeed = 900f;
        [SerializeField] private float gravity = -25f;

        [Header("Dodge")]
        [SerializeField, Min(0f)] private float dodgeDistance = 4.5f;
        [SerializeField, Min(0.01f)] private float dodgeDuration = 0.28f;
        [SerializeField, Min(0f)] private float dodgeCooldown = 0.6f;
        [Tooltip("Part of the dodge (from its start) during which hits are ignored.")]
        [SerializeField, Range(0f, 1f)] private float invulnerableFraction = 0.75f;
        [Tooltip("Speed over the dodge, 0..1 in both axes. Starts fast and eases out by default.")]
        [SerializeField] private AnimationCurve dodgeSpeedCurve = new AnimationCurve(
            new Keyframe(0f, 1f, 0f, 0f), new Keyframe(1f, 0f, -2f, 0f));

        [Header("References")]
        [Tooltip("Camera the movement is relative to. Empty = Camera.main.")]
        [SerializeField] private Transform cameraTransform;

        private CharacterController _controller;
        private PlayerAim _aim;
        private Health _health;
        private Cooldown _dodgeCooldown;

        private Vector3 _planarVelocity;
        private float _verticalVelocity;

        private bool _dodging;
        private float _dodgeTime;
        private Vector3 _dodgeDirection;
        private float _dodgePeakSpeed;

        public event Action DodgeStarted;
        public event Action DodgeEnded;

        public bool IsDodging => _dodging;
        public Vector3 Velocity => _planarVelocity;
        public float DodgeCooldownProgress => _dodgeCooldown.Progress(Time.time);

        /// <summary>Other systems (attacks, stun, menus) can stop the player from moving.</summary>
        public bool MovementLocked { get; set; }

        private void Awake()
        {
            _controller = GetComponent<CharacterController>();
            _aim = GetComponent<PlayerAim>();
            _health = GetComponent<Health>();
            _dodgeCooldown = new Cooldown(dodgeCooldown);
            if (cameraTransform == null && Camera.main != null) cameraTransform = Camera.main.transform;

            _dodgePeakSpeed = PeakSpeedFor(dodgeDistance, dodgeDuration, dodgeSpeedCurve);
        }

        private void OnEnable() => GameInput.Instance.Enable();

        private void OnValidate()
        {
            // Keep the dodge distance exact when values are tweaked in the Inspector during Play Mode.
            if (_dodgeCooldown != null) _dodgeCooldown.Duration = dodgeCooldown;
            _dodgePeakSpeed = PeakSpeedFor(dodgeDistance, dodgeDuration, dodgeSpeedCurve);
        }

        private void Update()
        {
            float dt = Time.deltaTime;
            Vector2 input = GameInput.Instance.Move.ReadValue<Vector2>();
            Vector3 moveDirection = CameraRelative.ToWorld(Vector2.ClampMagnitude(input, 1f), cameraTransform);

            if (!_dodging && !MovementLocked && GameInput.Instance.Dodge.WasPressedThisFrame())
                TryStartDodge(moveDirection);

            if (_dodging) UpdateDodge(dt);
            else UpdateWalk(moveDirection, dt);

            UpdateGravity(dt);
            _controller.Move((_planarVelocity + Vector3.up * _verticalVelocity) * dt);
            UpdateFacing(moveDirection, dt);
        }

        private void UpdateWalk(Vector3 moveDirection, float dt)
        {
            Vector3 target = MovementLocked ? Vector3.zero : moveDirection * moveSpeed;
            float rate = target.sqrMagnitude > 0.0001f ? acceleration : deceleration;
            _planarVelocity = Vector3.MoveTowards(_planarVelocity, target, rate * dt);
        }

        private void TryStartDodge(Vector3 moveDirection)
        {
            if (!_dodgeCooldown.TryConsume(Time.time)) return;

            // Dodge where the player is pushing; standing still, dodge where they are facing.
            _dodgeDirection = moveDirection.sqrMagnitude > 0.01f ? moveDirection.normalized : transform.forward;
            _dodging = true;
            _dodgeTime = 0f;
            if (_health != null) _health.Invulnerable = true;
            DodgeStarted?.Invoke();
        }

        private void UpdateDodge(float dt)
        {
            _dodgeTime += dt;
            float t = Mathf.Clamp01(_dodgeTime / dodgeDuration);

            _planarVelocity = _dodgeDirection * (_dodgePeakSpeed * dodgeSpeedCurve.Evaluate(t));

            if (_health != null && t >= invulnerableFraction) _health.Invulnerable = false;

            if (t >= 1f)
            {
                _dodging = false;
                if (_health != null) _health.Invulnerable = false;
                // Leave the roll with walking speed so the next step is smooth, not a jolt.
                _planarVelocity = Vector3.ClampMagnitude(_planarVelocity, moveSpeed);
                DodgeEnded?.Invoke();
            }
        }

        private void UpdateGravity(float dt)
        {
            if (_controller.isGrounded && _verticalVelocity < 0f)
                _verticalVelocity = -2f; // small push down keeps isGrounded stable on slopes
            else
                _verticalVelocity += gravity * dt;
        }

        private void UpdateFacing(Vector3 moveDirection, float dt)
        {
            Vector3 look;
            if (_dodging) look = _dodgeDirection;
            else if (_aim != null && _aim.HasAim) look = _aim.Direction;
            else look = moveDirection;

            if (look.sqrMagnitude < 0.0001f) return;

            Quaternion target = Quaternion.LookRotation(look, Vector3.up);
            transform.rotation = Quaternion.RotateTowards(transform.rotation, target, turnSpeed * dt);
        }

        /// <summary>
        /// The peak speed that makes the dodge cover exactly <paramref name="distance"/>:
        /// distance = peak × duration × (area under the curve).
        /// </summary>
        public static float PeakSpeedFor(float distance, float duration, AnimationCurve curve)
        {
            const int samples = 32;
            float area = 0f;
            for (int i = 0; i < samples; i++)
            {
                float t = (i + 0.5f) / samples;
                area += curve.Evaluate(t) / samples;
            }
            if (area <= 0.0001f || duration <= 0f) return 0f;
            return distance / (duration * area);
        }
    }
}
