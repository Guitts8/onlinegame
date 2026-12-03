using System;
using UnityEngine;

namespace Game.Core.Damage
{
    /// <summary>
    /// Health for any GameObject. Other systems listen to its events instead of polling it:
    /// the UI listens to <see cref="Changed"/>, effects to <see cref="Damaged"/>, the game loop to <see cref="Died"/>.
    /// </summary>
    [DisallowMultipleComponent]
    public sealed class Health : MonoBehaviour, IDamageable
    {
        [SerializeField, Min(1f)] private float maxHealth = 100f;

        private HealthPool _pool;

        /// <summary>(current, max) after any change.</summary>
        public event Action<float, float> Changed;
        public event Action<DamageInfo> Damaged;
        public event Action Died;

        public float Current => Pool.Current;
        public float Max => Pool.Max;
        public float Normalized => Pool.Normalized;
        public bool IsDead => Pool.IsDead;

        /// <summary>While true, hits are ignored. The dash and the post-hit grace period turn this on.</summary>
        public bool Invulnerable { get; set; }

        // Created on first use so other components can read health in their own Awake.
        private HealthPool Pool => _pool ??= new HealthPool(maxHealth);

        public void TakeDamage(in DamageInfo info)
        {
            if (Invulnerable) return;

            float applied = Pool.Damage(info.Amount);
            if (applied <= 0f) return;

            Changed?.Invoke(Pool.Current, Pool.Max);
            Damaged?.Invoke(info);
            if (Pool.IsDead) Died?.Invoke();
        }

        public void Heal(float amount)
        {
            if (Pool.Heal(amount) > 0f) Changed?.Invoke(Pool.Current, Pool.Max);
        }

        public void SetMax(float newMax)
        {
            Pool.SetMax(newMax);
            Changed?.Invoke(Pool.Current, Pool.Max);
        }
    }
}
