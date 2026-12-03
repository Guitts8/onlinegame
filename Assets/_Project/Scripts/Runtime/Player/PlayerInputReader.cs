using UnityEngine;
using UnityEngine.InputSystem;

namespace Game.Player
{
    /// <summary>
    /// The only player component that talks to the Input System. Movement and look read plain values from here,
    /// so changing bindings or devices never touches gameplay code.
    /// </summary>
    [DisallowMultipleComponent]
    public sealed class PlayerInputReader : MonoBehaviour
    {
        private const string MapName = "Gameplay";
        private const string MoveAction = "Move";
        private const string LookAction = "Look";
        private const string LookStickAction = "LookStick";
        private const string JumpAction = "Jump";
        private const string DashAction = "Dash";

        [Tooltip("The GameControls asset. Its Gameplay map must have Move, Look, LookStick, Jump and Dash actions.")]
        [SerializeField] private InputActionAsset actions;

        private InputActionMap _map;
        private InputAction _move;
        private InputAction _look;
        private InputAction _lookStick;
        private InputAction _jump;
        private InputAction _dash;

        /// <summary>Movement input, each axis from -1 to 1.</summary>
        public Vector2 Move => _move.ReadValue<Vector2>();

        /// <summary>Mouse movement this frame, in pixels.</summary>
        public Vector2 LookDelta => _look.ReadValue<Vector2>();

        /// <summary>Right stick position, each axis from -1 to 1.</summary>
        public Vector2 LookStick => _lookStick.ReadValue<Vector2>();

        /// <summary>True only on the frame the jump button went down.</summary>
        public bool JumpPressed => _jump.WasPressedThisFrame();

        /// <summary>True only on the frame the dash button went down.</summary>
        public bool DashPressed => _dash.WasPressedThisFrame();

        private void Awake()
        {
            // Looked up once by name, so the hot path only reads cached references.
            _map = actions.FindActionMap(MapName, throwIfNotFound: true);
            _move = _map.FindAction(MoveAction, throwIfNotFound: true);
            _look = _map.FindAction(LookAction, throwIfNotFound: true);
            _lookStick = _map.FindAction(LookStickAction, throwIfNotFound: true);
            _jump = _map.FindAction(JumpAction, throwIfNotFound: true);
            _dash = _map.FindAction(DashAction, throwIfNotFound: true);
        }

        private void OnEnable() => _map.Enable();

        private void OnDisable() => _map.Disable();
    }
}
