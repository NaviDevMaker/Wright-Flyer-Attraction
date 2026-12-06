using UnityEngine;

namespace WrightFliyer.InGame.LastFlight
{
    public class LastFlightMotion : ControllerMotion
    {
        public static void FaceYaw(Transform self, Vector3 worldPosition)
        {
            if (self == null)
            {
                return;
            }

            Vector3 direction = worldPosition - self.position;
            direction.y = 0f;
            if (direction.sqrMagnitude <= 0.0001f)
            {
                return;
            }

            self.rotation = Quaternion.LookRotation(direction, Vector3.up);
        }
    }
}
