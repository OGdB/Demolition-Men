using UnityEngine;

namespace Demolition
{
    /// <summary>How a phone is held, from its accelerometer. The game's screen is always sideways.</summary>
    public static class PhonePose
    {
        private const float Tilted = 0.35f; // g along the screen: less and the phone lies about flat

        /// <summary>Degrees to turn a text on the sideways screen so that it reads upright to someone
        /// holding the phone upright: 90 or -90. 0 when the phone is sideways, lies flat or gives no reading.</summary>
        /// <param name="gravity">Where down is, in g on the screen's axes (x right, y up).</param>
        public static float Turn(Vector3 gravity)
        {
            float x = Mathf.Abs(gravity.x);
            if (x < Tilted || x <= Mathf.Abs(gravity.y))
                return 0f;
            return gravity.x > 0f ? 90f : -90f;
        }
    }
}
