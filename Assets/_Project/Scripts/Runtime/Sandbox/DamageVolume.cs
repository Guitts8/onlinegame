using Game.Core.Damage;
using UnityEngine;

namespace Game.Sandbox
{
    /// <summary>
    /// Test tool for the sandbox: hurts whatever <see cref="IDamageable"/> stands inside it, at a fixed interval.
    /// Used to check the grace period after a hit, dashing through damage, and death, before enemies exist.
    /// </summary>
    [RequireComponent(typeof(Collider))]
    [DisallowMultipleComponent]
    public sealed class DamageVolume : MonoBehaviour
    {
        [Tooltip("Damage of each hit.")]
        [SerializeField, Min(0f)] private float damage = 10f;

        [Tooltip("Seconds between hits while inside. Shorter than the player's grace period, so the grace period is visible.")]
        [SerializeField, Min(0.01f)] private float interval = 0.25f;

        private IDamageable _target;
        private Transform _targetTransform;
        private float _nextHitTime;

        // The occupant is tracked with Enter/Exit and hit from Update, so the hit rate depends only on the interval,
        // not on how often the physics step reports the overlap.
        private void OnTriggerEnter(Collider other)
        {
            if (!other.TryGetComponent(out IDamageable target)) return;
            _target = target;
            _targetTransform = other.transform;
            _nextHitTime = Time.time;
        }

        private void OnTriggerExit(Collider other)
        {
            if (other.transform == _targetTransform) _target = null;
        }

        private void Update()
        {
            if (_target == null || Time.time < _nextHitTime) return;
            _nextHitTime = Time.time + interval;

            Vector3 point = _targetTransform.position;
            Vector3 direction = (point - transform.position).normalized;
            _target.TakeDamage(new DamageInfo(damage, point, direction, gameObject));
        }
    }
}
