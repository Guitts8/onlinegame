using System;

namespace Game.Core.Damage
{
    /// <summary>
    /// Extra rules a hit can carry. Bit flags, so one hit can combine several.
    /// Flags are added only when a system needs one; none is defined yet.
    /// </summary>
    [Flags]
    public enum DamageFlags
    {
        None = 0,
    }
}
