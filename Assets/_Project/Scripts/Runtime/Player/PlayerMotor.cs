using Game.Core.Stats;
using UnityEngine;

namespace Game.Player
{
    /// <summary>
    /// Walking and gravity on a <see cref="CharacterController"/>. Movement is relative to where the body faces,
    /// which <see cref="PlayerLook"/> controls.
    /// </summary>
    [RequireComponent(typeof(CharacterController), typeof(PlayerInputReader))]
    [DisallowMultipleComponent]
    public sealed class PlayerMotor : MonoBehaviour
    {
        [SerializeField] private PlayerConfig config;

        private CharacterController _controller;
        private PlayerInputReader _input;
        private Vector3 _horizontalVelocity;
        private float _verticalSpeed;

        /// <summary>Top walking speed. A <see cref="Stat"/>, so upgrades change it without touching the config asset.</summary>
        public Stat MoveSpeed { get; private set; }

        private void Awake()
        {
            _controller = GetComponent<CharacterController>();
            _input = GetComponent<PlayerInputReader>();
            MoveSpeed = new Stat(config.MoveSpeed);
        }

        // A CharacterController is not simulated by the physics step: it only moves when Move is called.
        // Calling it in Update keeps the body in sync with the camera every rendered frame;
        // in FixedUpdate the view would stutter whenever frames and physics ticks do not line up.
        private void Update()
        {
            float deltaTime = Time.deltaTime;

            // A stick pushed diagonally can read above 1; clamping keeps every direction at the same top speed.
            Vector2 input = Vector2.ClampMagnitude(_input.Move, 1f);
            Vector3 wishDirection = transform.right * input.x + transform.forward * input.y;

            _horizontalVelocity = FirstPersonMath.StepHorizontalVelocity(
                _horizontalVelocity, wishDirection * MoveSpeed.Value, config.Acceleration, config.Deceleration, deltaTime);
            _verticalSpeed = FirstPersonMath.StepVerticalSpeed(
                _verticalSpeed, _controller.isGrounded, config.Gravity, config.MaxFallSpeed, config.GroundedStickSpeed, deltaTime);

            Vector3 velocity = _horizontalVelocity;
            velocity.y = _verticalSpeed;
            _controller.Move(velocity * deltaTime);
        }
    }
}
