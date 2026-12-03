using Game.Core.Stats;
using UnityEngine;

namespace Game.Player
{
    /// <summary>
    /// Walking, jumping and gravity on a <see cref="CharacterController"/>. Movement is relative to where the body faces,
    /// which <see cref="PlayerLook"/> controls. Other components (the dash, later knockback) can take over the
    /// horizontal motion for a while through <see cref="BeginForcedMove"/>.
    /// </summary>
    // Runs after the components that drive it, so a dash started this frame also moves this frame.
    [DefaultExecutionOrder(100)]
    [RequireComponent(typeof(CharacterController), typeof(PlayerInputReader))]
    [DisallowMultipleComponent]
    public sealed class PlayerMotor : MonoBehaviour
    {
        [SerializeField] private PlayerConfig config;

        private CharacterController _controller;
        private PlayerInputReader _input;
        private JumpRules _jump;
        private Vector3 _horizontalVelocity;
        private float _verticalSpeed;

        private bool _isForced;
        private Vector3 _forcedVelocity;
        private bool _holdHeightWhileForced;

        /// <summary>Top walking speed. A <see cref="Stat"/>, so upgrades change it without touching the config asset.</summary>
        public Stat MoveSpeed { get; private set; }

        private void Awake()
        {
            _controller = GetComponent<CharacterController>();
            _input = GetComponent<PlayerInputReader>();
            MoveSpeed = new Stat(config.MoveSpeed);
            _jump = new JumpRules(config.AirJumps, config.CoyoteTime, config.JumpBufferTime);
        }

        /// <summary>
        /// Moves at a fixed horizontal velocity, ignoring walk and jump input, until <see cref="EndForcedMove"/>.
        /// With <paramref name="holdHeightInAir"/>, gravity is paused while airborne.
        /// </summary>
        public void BeginForcedMove(Vector3 horizontalVelocity, bool holdHeightInAir)
        {
            _isForced = true;
            _forcedVelocity = horizontalVelocity;
            _holdHeightWhileForced = holdHeightInAir;
        }

        public void EndForcedMove()
        {
            _isForced = false;
            // Leaving at dash speed would slide for a long time; capping at walk speed makes the move end crisply.
            _horizontalVelocity = Vector3.ClampMagnitude(_horizontalVelocity, MoveSpeed.Value);
        }

        // A CharacterController is not simulated by the physics step: it only moves when Move is called.
        // Calling it in Update keeps the body in sync with the camera every rendered frame;
        // in FixedUpdate the view would stutter whenever frames and physics ticks do not line up.
        private void Update()
        {
            float deltaTime = Time.deltaTime;
            bool grounded = _controller.isGrounded;
            _jump.Tick(deltaTime, grounded);

            if (_isForced)
            {
                _horizontalVelocity = _forcedVelocity;
                _verticalSpeed = _holdHeightWhileForced && !grounded ? 0f : StepGravity(grounded, deltaTime);
            }
            else
            {
                Walk(deltaTime);
                if (_input.JumpPressed) _jump.Press();
                _verticalSpeed = _jump.TryJump() switch
                {
                    JumpKind.Ground => FirstPersonMath.JumpSpeed(config.JumpHeight, config.RiseGravity),
                    JumpKind.Air => FirstPersonMath.JumpSpeed(config.AirJumpHeight, config.RiseGravity),
                    _ => StepGravity(grounded, deltaTime)
                };
            }

            Vector3 velocity = _horizontalVelocity;
            velocity.y = _verticalSpeed;
            _controller.Move(velocity * deltaTime);
        }

        private void Walk(float deltaTime)
        {
            // A stick pushed diagonally can read above 1; clamping keeps every direction at the same top speed.
            Vector2 input = Vector2.ClampMagnitude(_input.Move, 1f);
            Vector3 wishDirection = transform.right * input.x + transform.forward * input.y;

            _horizontalVelocity = FirstPersonMath.StepHorizontalVelocity(
                _horizontalVelocity, wishDirection * MoveSpeed.Value, config.Acceleration, config.Deceleration, deltaTime);
        }

        private float StepGravity(bool grounded, float deltaTime)
        {
            float gravity = FirstPersonMath.GravityFor(_verticalSpeed, config.RiseGravity, config.FallGravity);
            return FirstPersonMath.StepVerticalSpeed(
                _verticalSpeed, grounded, gravity, config.MaxFallSpeed, config.GroundedStickSpeed, deltaTime);
        }
    }
}
