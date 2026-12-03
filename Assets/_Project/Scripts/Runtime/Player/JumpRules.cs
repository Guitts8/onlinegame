using System;

namespace Game.Player
{
    /// <summary>
    /// Decides when a jump happens and which kind: ground jumps (with coyote time), a limited number of air jumps
    /// refilled on landing, and a short input buffer. Holds no physics; <see cref="PlayerMotor"/> applies the result.
    /// </summary>
    /// <remarks>
    /// One frame is <see cref="Tick"/>, then <see cref="Press"/> if the button went down, then <see cref="TryJump"/>.
    /// A press is spent on a ground jump if possible, otherwise on an air jump. It only stays buffered when neither is
    /// available, and since air jumps only refill on the ground, where a ground jump wins, a buffered press can never
    /// waste an air jump right before landing.
    /// </remarks>
    public sealed class JumpRules
    {
        private readonly int _airJumps;
        private readonly float _coyoteTime;
        private readonly float _bufferTime;

        // Counting up from an event instead of down to zero keeps a zero-length window working:
        // a press on this frame is 0 seconds old, which is still within a 0-second buffer.
        private float _timeSinceGrounded = float.PositiveInfinity;
        private float _timeSincePress = float.PositiveInfinity;

        public JumpRules(int airJumps, float coyoteTime, float bufferTime)
        {
            if (airJumps < 0) throw new ArgumentOutOfRangeException(nameof(airJumps), "Air jumps cannot be negative.");
            _airJumps = airJumps;
            _coyoteTime = coyoteTime;
            _bufferTime = bufferTime;
            AirJumpsLeft = airJumps;
        }

        public int AirJumpsLeft { get; private set; }

        public void Tick(float deltaTime, bool grounded)
        {
            _timeSincePress += deltaTime;
            if (grounded)
            {
                _timeSinceGrounded = 0f;
                AirJumpsLeft = _airJumps;
            }
            else
            {
                _timeSinceGrounded += deltaTime;
            }
        }

        public void Press() => _timeSincePress = 0f;

        public JumpKind TryJump()
        {
            if (_timeSincePress > _bufferTime) return JumpKind.None;

            if (_timeSinceGrounded <= _coyoteTime)
            {
                // Spends the ground window, so coyote time cannot give a second ground jump on the way up.
                _timeSinceGrounded = float.PositiveInfinity;
                _timeSincePress = float.PositiveInfinity;
                return JumpKind.Ground;
            }

            if (AirJumpsLeft > 0)
            {
                AirJumpsLeft--;
                _timeSincePress = float.PositiveInfinity;
                return JumpKind.Air;
            }

            return JumpKind.None;
        }
    }
}
