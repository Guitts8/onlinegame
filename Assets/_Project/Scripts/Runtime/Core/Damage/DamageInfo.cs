using UnityEngine;

namespace Game.Core.Damage
{
    /// <summary>
    /// Everything a hit carries. Immutable and passed with <c>in</c>, so a hit never allocates
    /// and no receiver can change what the next receiver sees.
    /// </summary>
    public readonly struct DamageInfo
    {
        public readonly float Amount;
        public readonly Vector3 Point;
        /// <summary>Normalized direction the hit travels, from attacker to target. Knockback pushes along it.</summary>
        public readonly Vector3 Direction;
        /// <summary>Strength of the push along <see cref="Direction"/>. Each receiver decides how it turns this into motion.</summary>
        public readonly float Knockback;
        public readonly GameObject Source;
        public readonly DamageFlags Flags;

        public DamageInfo(
            float amount,
            Vector3 point,
            Vector3 direction,
            GameObject source,
            float knockback = 0f,
            DamageFlags flags = DamageFlags.None)
        {
            Amount = amount;
            Point = point;
            Direction = direction;
            Source = source;
            Knockback = knockback;
            Flags = flags;
        }

        public bool HasFlag(DamageFlags flag) => (Flags & flag) == flag;
    }
}
