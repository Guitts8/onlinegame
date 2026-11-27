using UnityEngine;

namespace Game.Core
{
    /// <summary>Everything a hit carries: how much, where it landed, which way it pushes, who caused it.</summary>
    public readonly struct DamageInfo
    {
        public readonly float Amount;
        public readonly Vector3 Point;
        public readonly Vector3 Direction;
        public readonly GameObject Source;

        public DamageInfo(float amount, Vector3 point, Vector3 direction, GameObject source)
        {
            Amount = amount;
            Point = point;
            Direction = direction;
            Source = source;
        }
    }

    /// <summary>
    /// Anything that can be hit. Weapons talk to this interface, not to concrete classes,
    /// so the same sword works on enemies, the player and breakable props.
    /// </summary>
    public interface IDamageable
    {
        void TakeDamage(in DamageInfo info);
    }
}
