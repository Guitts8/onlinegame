using Game.Core.Damage;

namespace Game.Core.Events
{
    /// <summary>Payload of <see cref="GameEvents.PlayerDamaged"/>: the hit and the player's health after it.</summary>
    public readonly struct PlayerDamagedArgs
    {
        public readonly DamageInfo Hit;
        public readonly float CurrentHealth;
        public readonly float MaxHealth;

        public PlayerDamagedArgs(in DamageInfo hit, float currentHealth, float maxHealth)
        {
            Hit = hit;
            CurrentHealth = currentHealth;
            MaxHealth = maxHealth;
        }
    }
}
