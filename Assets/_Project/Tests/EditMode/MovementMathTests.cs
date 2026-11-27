using Game.Core;
using Game.Player;
using NUnit.Framework;
using UnityEngine;

namespace Game.Tests
{
    public class MovementMathTests
    {
        [Test]
        public void PeakSpeed_CoversTheExactDistance_WithAFlatCurve()
        {
            var flat = AnimationCurve.Constant(0f, 1f, 1f);
            // Constant speed: distance = speed × time, so 4 units in 0.5 s needs 8 units/s.
            Assert.AreEqual(8f, PlayerMotor.PeakSpeedFor(4f, 0.5f, flat), 1e-3f);
        }

        [Test]
        public void PeakSpeed_IsHigher_WhenTheCurveEasesOut()
        {
            var flat = AnimationCurve.Constant(0f, 1f, 1f);
            var easeOut = AnimationCurve.Linear(0f, 1f, 1f, 0f); // average speed is half the peak

            float flatPeak = PlayerMotor.PeakSpeedFor(4f, 0.5f, flat);
            float easePeak = PlayerMotor.PeakSpeedFor(4f, 0.5f, easeOut);

            Assert.AreEqual(flatPeak * 2f, easePeak, 0.05f);
        }

        [Test]
        public void CameraRelative_UpMeansAwayFromTheCamera()
        {
            var cameraObject = new GameObject("TestCamera");
            try
            {
                // Camera behind the origin, looking forward and down, like the game camera.
                cameraObject.transform.SetPositionAndRotation(
                    new Vector3(0f, 10f, -10f), Quaternion.Euler(45f, 0f, 0f));

                Vector3 up = CameraRelative.ToWorld(Vector2.up, cameraObject.transform);
                Vector3 right = CameraRelative.ToWorld(Vector2.right, cameraObject.transform);

                Assert.AreEqual(0f, up.y, 1e-5f);
                Assert.Greater(up.z, 0.99f);
                Assert.Greater(right.x, 0.99f);
            }
            finally
            {
                Object.DestroyImmediate(cameraObject);
            }
        }

        [Test]
        public void CameraRelative_WithoutCamera_UsesWorldAxes()
        {
            Assert.AreEqual(new Vector3(1f, 0f, 0f), CameraRelative.ToWorld(Vector2.right, null));
            Assert.AreEqual(new Vector3(0f, 0f, 1f), CameraRelative.ToWorld(Vector2.up, null));
        }
    }
}
