namespace Game.Core.Damage
{
    /// <summary>
    /// Anything that can be hit. Weapons talk to this interface, not to concrete classes,
    /// so the same attack works on enemies, the player and breakable props.
    /// </summary>
    public interface IDamageable
    {
        void TakeDamage(in DamageInfo info);
    }
}
