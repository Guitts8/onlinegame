using System;
using UnityEngine;

namespace Game.Core.Damage
{
    /// <summary>
    /// The rules of health with no Unity objects involved: take damage, heal, die once.
    /// <see cref="Health"/> wraps this for GameObjects; tests use it directly.
    /// </summary>
    public sealed class HealthPool
    {
        public HealthPool(float max)
        {
            if (max <= 0f) throw new ArgumentOutOfRangeException(nameof(max), "Max health must be positive.");
            Max = max;
            Current = max;
        }

        public float Max { get; private set; }
        public float Current { get; private set; }
        public bool IsDead { get; private set; }

        /// <summary>Current / Max, from 0 to 1.</summary>
        public float Normalized => Current / Max;

        /// <summary>Applies damage and returns how much was actually removed.</summary>
        public float Damage(float amount)
        {
            if (IsDead || amount <= 0f) return 0f;

            float applied = Mathf.Min(amount, Current);
            Current -= applied;
            if (Current <= 0f)
            {
                Current = 0f;
                IsDead = true;
            }
            return applied;
        }

        /// <summary>Restores health up to Max and returns how much was actually healed. The dead stay dead.</summary>
        public float Heal(float amount)
        {
            if (IsDead || amount <= 0f) return 0f;

            float applied = Mathf.Min(amount, Max - Current);
            Current += applied;
            return applied;
        }

        /// <summary>Changes Max (e.g. an upgrade) and keeps the same percentage of health.</summary>
        public void SetMax(float newMax)
        {
            if (newMax <= 0f) throw new ArgumentOutOfRangeException(nameof(newMax), "Max health must be positive.");
            float ratio = Normalized;
            Max = newMax;
            if (!IsDead) Current = Max * ratio;
        }

        public void Revive()
        {
            IsDead = false;
            Current = Max;
        }
    }
}
