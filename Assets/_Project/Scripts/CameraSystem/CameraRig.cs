using Game.Player;
using UnityEngine;

namespace Game.CameraSystem
{
    /// <summary>
    /// Top-down follow camera with a fixed angle, a slight lead toward the aim,
    /// and screen shake. Put it on the Main Camera.
    ///
    /// Shake uses the "trauma" model: hits add trauma (0..1), shake strength is trauma²
    /// so small hits stay subtle and big ones punch, and trauma fades over time.
    /// Perlin noise instead of random values keeps the motion smooth, not jittery.
    /// </summary>
    public sealed class CameraRig : MonoBehaviour
    {
        [SerializeField] private Transform target;

        [Header("Framing")]
        [Tooltip("Camera position relative to the target.")]
        [SerializeField] private Vector3 offset = new Vector3(0f, 13f, -9f);
        [Tooltip("Seconds to catch up with the target. Lower = tighter.")]
        [SerializeField, Min(0f)] private float followSmoothTime = 0.12f;
        [Tooltip("How far the view leans toward where the player aims.")]
        [SerializeField, Min(0f)] private float aimLead = 1.5f;

        [Header("Shake")]
        [SerializeField, Min(0f)] private float maxShakeOffset = 0.35f;
        [SerializeField, Min(0f)] private float maxShakeAngle = 2.5f;
        [SerializeField, Min(0f)] private float shakeFrequency = 22f;
        [Tooltip("Trauma lost per second.")]
        [SerializeField, Min(0f)] private float traumaDecay = 1.6f;

        private PlayerAim _aim;
        private Vector3 _focus;
        private Vector3 _focusVelocity;
        private float _trauma;
        private float _seed;

        public Transform Target
        {
            get => target;
            set
            {
                target = value;
                _aim = target ? target.GetComponent<PlayerAim>() : null;
                if (target) SnapToTarget();
            }
        }

        private void Awake()
        {
            _seed = Random.value * 100f;
            Target = target;
        }

        /// <summary>Adds screen shake. 0.2 = light hit, 0.5 = heavy hit, 1 = maximum.</summary>
        public void AddTrauma(float amount) => _trauma = Mathf.Clamp01(_trauma + amount);

        public void SnapToTarget()
        {
            if (!target) return;
            _focus = target.position;
            _focusVelocity = Vector3.zero;
            transform.position = _focus + offset;
            transform.rotation = Quaternion.LookRotation(-offset, Vector3.up);
        }

        // LateUpdate runs after every Update, so the player has already moved this frame:
        // following here avoids the camera lagging one frame behind (visible as jitter).
        private void LateUpdate()
        {
            if (!target) return;

            Vector3 desiredFocus = target.position;
            if (_aim != null && _aim.HasAim) desiredFocus += _aim.Direction * aimLead;

            _focus = Vector3.SmoothDamp(_focus, desiredFocus, ref _focusVelocity, followSmoothTime);

            Quaternion baseRotation = Quaternion.LookRotation(-offset, Vector3.up);
            transform.SetPositionAndRotation(_focus + offset, baseRotation);
            ApplyShake();
        }

        private void ApplyShake()
        {
            if (_trauma <= 0f) return;

            float shake = _trauma * _trauma;
            float time = Time.time * shakeFrequency;

            Vector3 positionNoise = new Vector3(Noise(_seed, time), Noise(_seed + 1f, time), Noise(_seed + 2f, time));
            float angleNoise = Noise(_seed + 3f, time);

            transform.position += transform.rotation * positionNoise * (maxShakeOffset * shake);
            transform.rotation *= Quaternion.Euler(0f, 0f, angleNoise * maxShakeAngle * shake);

            _trauma = Mathf.Max(0f, _trauma - traumaDecay * Time.deltaTime);
        }

        /// <summary>Perlin noise remapped from 0..1 to -1..1.</summary>
        private static float Noise(float seed, float time) => Mathf.PerlinNoise(seed, time) * 2f - 1f;
    }
}
