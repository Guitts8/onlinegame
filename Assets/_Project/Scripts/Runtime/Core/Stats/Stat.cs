using System.Collections.Generic;

namespace Game.Core.Stats
{
    /// <summary>
    /// A number that upgrades can change without overwriting it: speed, damage, dash charges.
    /// Final value = (base + sum of Add modifiers) × product of Multiply modifiers.
    /// </summary>
    /// <remarks>
    /// Adds go first so that a flat bonus is also boosted by percentage bonuses, which is the
    /// order players usually expect. The result is cached and only recomputed after a change,
    /// because gameplay code reads stats every frame and changes them rarely.
    /// </remarks>
    public sealed class Stat
    {
        private readonly List<StatModifier> _modifiers = new List<StatModifier>();
        private float _baseValue;
        private float _cachedValue;
        private bool _isDirty = true;

        public Stat(float baseValue)
        {
            _baseValue = baseValue;
        }

        public float BaseValue
        {
            get => _baseValue;
            set
            {
                _baseValue = value;
                _isDirty = true;
            }
        }

        public float Value
        {
            get
            {
                if (_isDirty)
                {
                    _cachedValue = Calculate();
                    _isDirty = false;
                }
                return _cachedValue;
            }
        }

        public int ModifierCount => _modifiers.Count;

        public void AddModifier(StatModifier modifier)
        {
            _modifiers.Add(modifier);
            _isDirty = true;
        }

        public bool RemoveModifier(StatModifier modifier)
        {
            bool removed = _modifiers.Remove(modifier);
            if (removed) _isDirty = true;
            return removed;
        }

        /// <summary>Removes every modifier granted by <paramref name="source"/> and returns how many were removed.</summary>
        public int RemoveAllFromSource(object source)
        {
            int removed = 0;
            // Backwards, so removing an item does not shift the ones still to be checked.
            for (int i = _modifiers.Count - 1; i >= 0; i--)
            {
                if (_modifiers[i].Source != source) continue;
                _modifiers.RemoveAt(i);
                removed++;
            }
            if (removed > 0) _isDirty = true;
            return removed;
        }

        private float Calculate()
        {
            float sum = _baseValue;
            float multiplier = 1f;
            for (int i = 0; i < _modifiers.Count; i++)
            {
                StatModifier modifier = _modifiers[i];
                if (modifier.Type == StatModifierType.Add) sum += modifier.Value;
                else multiplier *= modifier.Value;
            }
            return sum * multiplier;
        }
    }
}
