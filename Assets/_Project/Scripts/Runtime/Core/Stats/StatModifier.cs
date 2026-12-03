namespace Game.Core.Stats
{
    public enum StatModifierType
    {
        /// <summary>Added to the base value before any multiplication.</summary>
        Add,
        /// <summary>Multiplies the summed value. 1.2 means +20%.</summary>
        Multiply,
    }

    /// <summary>
    /// One change applied to a <see cref="Stat"/>. A class, not a struct, so it has an identity:
    /// the exact modifier that was added is the one that gets removed.
    /// </summary>
    public sealed class StatModifier
    {
        public StatModifier(float value, StatModifierType type, object source)
        {
            Value = value;
            Type = type;
            Source = source;
        }

        public float Value { get; }
        public StatModifierType Type { get; }

        /// <summary>What granted this modifier (for example, an upgrade), so all of its modifiers can be removed together.</summary>
        public object Source { get; }
    }
}
