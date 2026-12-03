using Game.Core.Damage;
using UnityEngine;

namespace Game.Player
{
    /// <summary>
    /// A short, fast burst in the input direction (forward when there is no input) that spends one stamina charge
    /// and grants brief invulnerability. Works on the ground and in the air.
    /// </summary>
    [RequireComponent(typeof(PlayerInputReader), typeof(PlayerMotor), typeof(PlayerStateMachine))]
    [RequireComponent(typeof(Health))]
    [DisallowMultipleComponent]
    public sealed class PlayerDash : MonoBehaviour
    {
        [SerializeField] private DashConfig config;

        private PlayerInputReader _input;
        private PlayerMotor _motor;
        private PlayerStateMachine _state;
        private Health _health;
        private float _dashTimeLeft;
        private float _invulnerabilityTimeLeft;

        public DashCharges Charges { get; private set; }

        private void Awake()
        {
            _input = GetComponent<PlayerInputReader>();
            _motor = GetComponent<PlayerMotor>();
            _state = GetComponent<PlayerStateMachine>();
            _health = GetComponent<Health>();
            Charges = new DashCharges(config.MaxCharges, config.RechargeSeconds);
        }

        // Scaled time on purpose: during hitstop the dash and the recharge freeze together with the rest of the world,
        // so no timer runs ahead of what the player sees.
        private void Update()
        {
            float deltaTime = Time.deltaTime;
            Charges.Tick(deltaTime);
            TickInvulnerability(deltaTime);

            if (_state.Current == PlayerState.Dashing)
            {
                _dashTimeLeft -= deltaTime;
                if (_dashTimeLeft <= 0f) EndDash();
            }
            else if (_input.DashPressed && _state.CanEnter(PlayerState.Dashing) && Charges.TryConsume())
            {
                StartDash();
            }
        }

        private void StartDash()
        {
            _state.TryEnter(PlayerState.Dashing);
            _dashTimeLeft = config.Duration;
            _invulnerabilityTimeLeft = config.InvulnerabilitySeconds;
            if (_invulnerabilityTimeLeft > 0f) _health.Invulnerable = true;
            _motor.BeginForcedMove(DashDirection() * config.Speed, config.HoldHeightInAir);
        }

        private void EndDash()
        {
            _motor.EndForcedMove();
            _state.TryEnter(PlayerState.Normal);
        }

        private void TickInvulnerability(float deltaTime)
        {
            if (_invulnerabilityTimeLeft <= 0f) return;
            _invulnerabilityTimeLeft -= deltaTime;
            if (_invulnerabilityTimeLeft <= 0f) _health.Invulnerable = false;
        }

        // Any stick tilt gives a full-length dash: the direction comes from input, the distance from the config.
        private Vector3 DashDirection()
        {
            Vector2 input = _input.Move;
            if (input.sqrMagnitude <= 0f) return transform.forward;
            return (transform.right * input.x + transform.forward * input.y).normalized;
        }
    }
}
