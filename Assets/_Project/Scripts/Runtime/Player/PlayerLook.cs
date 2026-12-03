using UnityEngine;

namespace Game.Player
{
    /// <summary>
    /// Mouse and stick look. Yaw turns the whole body, so "forward" for movement is always where the player faces;
    /// pitch only tilts the head, so the body and its collider never lean.
    /// </summary>
    [RequireComponent(typeof(PlayerInputReader))]
    [DisallowMultipleComponent]
    public sealed class PlayerLook : MonoBehaviour
    {
        [SerializeField] private PlayerConfig config;

        [Tooltip("Child at eye height that holds the camera. Pitch rotates this transform only.")]
        [SerializeField] private Transform head;

        private PlayerInputReader _input;
        private float _pitch;

        private void Awake()
        {
            _input = GetComponent<PlayerInputReader>();
        }

        // The cursor stays locked while the player can look around. The pause and menu flow will take this over later.
        private void OnEnable()
        {
            Cursor.lockState = CursorLockMode.Locked;
            Cursor.visible = false;
        }

        private void OnDisable()
        {
            Cursor.lockState = CursorLockMode.None;
            Cursor.visible = true;
        }

        private void Update()
        {
            // Unscaled time: hitstop slows time almost to a stop, but the camera must keep answering the player's hand.
            Vector2 degrees = FirstPersonMath.LookDegrees(
                _input.LookDelta, _input.LookStick, config.MouseSensitivity, config.StickLookSpeed, Time.unscaledDeltaTime);

            // Moving the mouse up gives a positive y, but looking up is a negative rotation around the x axis.
            _pitch = FirstPersonMath.ClampPitch(_pitch - degrees.y, config.MaxPitch);

            transform.Rotate(0f, degrees.x, 0f, Space.Self);
            head.localRotation = Quaternion.Euler(_pitch, 0f, 0f);
        }
    }
}
