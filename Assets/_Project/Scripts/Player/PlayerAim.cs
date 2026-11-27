using Game.Core;
using UnityEngine;
using UnityEngine.InputSystem;

namespace Game.Player
{
    /// <summary>
    /// Works out where the player is aiming, on the ground plane.
    /// Mouse: the point under the cursor at the player's height. Gamepad: the right stick,
    /// relative to the camera. Whichever device was touched last wins, so players can switch freely.
    /// </summary>
    public sealed class PlayerAim : MonoBehaviour
    {
        [Tooltip("Camera used to project the mouse. Empty = Camera.main.")]
        [SerializeField] private Camera aimCamera;

        [Tooltip("Stick input below this is ignored (stick drift).")]
        [SerializeField, Range(0f, 0.9f)] private float stickDeadzone = 0.25f;

        private enum Device { Mouse, Gamepad }

        private Device _lastDevice = Device.Mouse;
        private Vector2 _lastMousePosition;

        /// <summary>Flat (y = 0), normalized aim direction. Zero when there is no aim yet.</summary>
        public Vector3 Direction { get; private set; }

        /// <summary>World point the mouse is over, at the player's height. Only meaningful with the mouse.</summary>
        public Vector3 MouseWorldPoint { get; private set; }

        public bool HasAim => Direction.sqrMagnitude > 0f;
        public bool UsingGamepad => _lastDevice == Device.Gamepad;

        private void Awake()
        {
            if (aimCamera == null) aimCamera = Camera.main;
        }

        private void OnEnable() => GameInput.Instance.Enable();

        private void Update()
        {
            DetectDevice();
            Direction = _lastDevice == Device.Gamepad ? StickDirection() : MouseDirection();
        }

        private void DetectDevice()
        {
            Vector2 stick = GameInput.Instance.AimStick.ReadValue<Vector2>();
            if (stick.magnitude > stickDeadzone)
            {
                _lastDevice = Device.Gamepad;
                return;
            }

            Mouse mouse = Mouse.current;
            if (mouse == null) return;

            Vector2 position = mouse.position.ReadValue();
            bool moved = (position - _lastMousePosition).sqrMagnitude > 4f;
            if (moved || mouse.leftButton.wasPressedThisFrame) _lastDevice = Device.Mouse;
            _lastMousePosition = position;
        }

        private Vector3 MouseDirection()
        {
            Mouse mouse = Mouse.current;
            if (mouse == null || aimCamera == null) return Vector3.zero;

            // Intersect the cursor ray with a horizontal plane at the player's feet,
            // instead of raycasting colliders: aim stays stable over walls and enemies.
            var ground = new Plane(Vector3.up, transform.position);
            Ray ray = aimCamera.ScreenPointToRay(mouse.position.ReadValue());
            if (!ground.Raycast(ray, out float distance)) return Direction;

            MouseWorldPoint = ray.GetPoint(distance);
            Vector3 toPoint = MouseWorldPoint - transform.position;
            toPoint.y = 0f;
            return toPoint.sqrMagnitude > 0.0001f ? toPoint.normalized : Direction;
        }

        private Vector3 StickDirection()
        {
            Vector2 stick = GameInput.Instance.AimStick.ReadValue<Vector2>();
            if (stick.magnitude <= stickDeadzone) return Direction; // keep the last aim when released

            return CameraRelative.ToWorld(stick, aimCamera ? aimCamera.transform : null).normalized;
        }
    }
}
