using System;
using UnityEngine;

namespace Game.Player
{
    /// <summary>
    /// Stamina charges for the dash: one is spent per dash and they recharge one at a time.
    /// Plain C# with elapsed time passed in, so tests control the clock.
    /// </summary>
    public sealed class DashCharges
    {
        private float _rechargeElapsed;

        public DashCharges(int max, float rechargeSeconds)
        {
            if (max < 1) throw new ArgumentOutOfRangeException(nameof(max), "At least one charge is needed.");
            Max = max;
            Current = max;
            RechargeSeconds = Mathf.Max(0f, rechargeSeconds);
        }

        public int Max { get; }
        public int Current { get; private set; }
        public float RechargeSeconds { get; }
        public bool IsFull => Current >= Max;

        /// <summary>How far the charge being recharged has come, from 0 to 1. Always 0 when full.</summary>
        public float RechargeProgress => IsFull || RechargeSeconds <= 0f ? 0f : _rechargeElapsed / RechargeSeconds;

        /// <summary>
        /// Spends one charge. Returns false (and spends nothing) when empty.
        /// Progress on the charge being recharged is kept, so spending never wastes recharge time.
        /// </summary>
        public bool TryConsume()
        {
            if (Current <= 0) return false;
            Current--;
            return true;
        }

        public void Tick(float deltaTime)
        {
            if (IsFull) return;
            if (RechargeSeconds <= 0f)
            {
                Current = Max;
                return;
            }

            _rechargeElapsed += deltaTime;
            // A loop, not an if: one long frame can complete more than one charge.
            while (_rechargeElapsed >= RechargeSeconds && !IsFull)
            {
                _rechargeElapsed -= RechargeSeconds;
                Current++;
            }
            // Leftover time is dropped once full, so a full bar never banks progress for the next charge.
            if (IsFull) _rechargeElapsed = 0f;
        }
    }
}
