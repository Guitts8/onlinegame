using Game.Core.Damage;
using Game.Core.Events;
using Game.GameFlow;
using UnityEngine;

namespace Game.Player
{
    /// <summary>
    /// The player's side of <see cref="Health"/>: sets it up from <see cref="PlayerConfig"/>, grants a grace period
    /// after each hit, and on death stops the player and tells the match. <see cref="Health"/> itself stays generic,
    /// so enemies use the same component.
    /// </summary>
    [RequireComponent(typeof(Health), typeof(PlayerStateMachine), typeof(PlayerInputReader))]
    [DisallowMultipleComponent]
    public sealed class PlayerHealth : MonoBehaviour
    {
        [SerializeField] private PlayerConfig config;

        [Tooltip("The match this player belongs to. Player hits and death are raised on its events.")]
        [SerializeField] private MatchContext match;

        private Health _health;
        private PlayerStateMachine _state;
        private PlayerInputReader _input;

        private void Awake()
        {
            _health = GetComponent<Health>();
            _state = GetComponent<PlayerStateMachine>();
            _input = GetComponent<PlayerInputReader>();
            _health.SetMax(config.MaxHealth);
        }

        private void OnEnable()
        {
            _health.Damaged += OnDamaged;
            _health.Died += OnDied;
        }

        private void OnDisable()
        {
            _health.Damaged -= OnDamaged;
            _health.Died -= OnDied;
        }

        private void OnDamaged(DamageInfo hit)
        {
            _health.GrantInvulnerability(config.HitInvulnerabilitySeconds);
            match.Events.RaisePlayerDamaged(new PlayerDamagedArgs(hit, _health.Current, _health.Max));
        }

        private void OnDied()
        {
            _state.TryEnter(PlayerState.Dead);
            // Disabling the reader disables the Gameplay action map, so movement, look, jump and dash all read
            // as idle at once, without each component checking for death.
            _input.enabled = false;
            match.Events.RaisePlayerDied();
        }
    }
}
