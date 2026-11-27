using UnityEngine;

namespace Game.Core
{
    /// <summary>
    /// Turns a 2D input (stick or WASD) into a flat world direction relative to the camera,
    /// so "up" on the stick always means "away from the camera" on screen.
    /// </summary>
    public static class CameraRelative
    {
        public static Vector3 ToWorld(Vector2 input, Transform camera)
        {
            if (camera == null) return new Vector3(input.x, 0f, input.y);

            Vector3 forward = camera.forward;
            forward.y = 0f;
            // Looking straight down, forward flattens to zero; fall back to the camera's up.
            if (forward.sqrMagnitude < 0.0001f) forward = camera.up;
            forward.y = 0f;
            forward.Normalize();

            Vector3 right = new Vector3(forward.z, 0f, -forward.x);
            return right * input.x + forward * input.y;
        }
    }
}
