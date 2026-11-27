using System;
using UnityEngine;
using UnityEngine.InputSystem;

namespace Game.Core
{
    /// <summary>
    /// Every input action of the game in one place, built in code with the Input System.
    /// Keyboard + mouse and gamepad work at the same time. Defining actions in code keeps
    /// the bindings readable in a diff, and the rebinding menu (a later milestone) will save
    /// player overrides as JSON with <see cref="InputActionRebindingExtensions"/>.
    ///
    /// Use <see cref="Instance"/>; there is one input setup for the whole game.
    /// </summary>
    public sealed class GameInput : IDisposable
    {
        private static GameInput _instance;

        public static GameInput Instance => _instance ??= new GameInput();

        public InputActionMap Player { get; }
        public InputAction Move { get; }
        public InputAction AimStick { get; }
        public InputAction Attack { get; }
        public InputAction Dodge { get; }
        public InputAction Ability { get; }
        public InputAction Pause { get; }

        private GameInput()
        {
            Player = new InputActionMap("Player");

            Move = Player.AddAction("Move", InputActionType.Value, expectedControlLayout: "Vector2");
            Move.AddCompositeBinding("2DVector")
                .With("Up", "<Keyboard>/w")
                .With("Down", "<Keyboard>/s")
                .With("Left", "<Keyboard>/a")
                .With("Right", "<Keyboard>/d");
            Move.AddCompositeBinding("2DVector")
                .With("Up", "<Keyboard>/upArrow")
                .With("Down", "<Keyboard>/downArrow")
                .With("Left", "<Keyboard>/leftArrow")
                .With("Right", "<Keyboard>/rightArrow");
            Move.AddBinding("<Gamepad>/leftStick");

            // Mouse aim is read from the pointer position (see PlayerAim); only the stick needs an action.
            AimStick = Player.AddAction("AimStick", InputActionType.Value, "<Gamepad>/rightStick",
                expectedControlLayout: "Vector2");

            Attack = Player.AddAction("Attack", InputActionType.Button, "<Mouse>/leftButton");
            Attack.AddBinding("<Gamepad>/rightTrigger");

            Dodge = Player.AddAction("Dodge", InputActionType.Button, "<Keyboard>/space");
            Dodge.AddBinding("<Gamepad>/buttonSouth");

            Ability = Player.AddAction("Ability", InputActionType.Button, "<Mouse>/rightButton");
            Ability.AddBinding("<Gamepad>/rightShoulder");

            Pause = Player.AddAction("Pause", InputActionType.Button, "<Keyboard>/escape");
            Pause.AddBinding("<Gamepad>/start");
        }

        public void Enable() => Player.Enable();
        public void Disable() => Player.Disable();

        public void Dispose()
        {
            Player.Disable();
            Player.Dispose();
        }

        // With "Enter Play Mode Options" turning domain reload off, static fields survive
        // between play sessions. This clears the instance before each run so actions start fresh.
        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        private static void ResetStatics()
        {
            _instance?.Dispose();
            _instance = null;
        }
    }
}
