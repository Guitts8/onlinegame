using UnityEngine;

namespace Game.Core.Timing
{
    /// <summary>
    /// A reusable timer for "can I do this again yet?" questions (dodge, attacks, abilities).
    /// Plain C# with the current time passed in, so it can be unit tested without a scene.
    /// </summary>
    public sealed class Cooldown
    {
        private float _readyAt;

        public Cooldown(float duration)
        {
            Duration = Mathf.Max(0f, duration);
        }

        /// <summary>Seconds between uses. Can change at runtime (e.g. an upgrade).</summary>
        public float Duration { get; set; }

        public bool IsReady(float now) => now >= _readyAt;

        /// <summary>Starts the cooldown if it is ready. Returns false (and does nothing) if not.</summary>
        public bool TryConsume(float now)
        {
            if (!IsReady(now)) return false;
            _readyAt = now + Duration;
            return true;
        }

        public float Remaining(float now) => Mathf.Max(0f, _readyAt - now);

        /// <summary>0 right after use, 1 when ready again. Handy for UI fill bars.</summary>
        public float Progress(float now)
        {
            if (Duration <= 0f) return 1f;
            return 1f - Remaining(now) / Duration;
        }

        public void Reset() => _readyAt = 0f;
    }
}
