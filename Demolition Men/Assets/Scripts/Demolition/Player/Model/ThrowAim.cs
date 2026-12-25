using UnityEngine;

namespace Demolition
{
    /// <summary>Which way a stick of dynamite leaves the hand. Always as hard; the aim only turns it.</summary>
    public static class ThrowAim
    {
        /// <summary>Every throw goes a little higher than it was aimed, as the straight one always did.</summary>
        private const float Lift = 1f / 3f;

        /// <param name="aim">Where to, any length; zero: straight ahead.</param>
        /// <param name="facing">1 right, -1 left.</param>
        public static Vector2 Direction(Vector2 aim, int facing)
        {
            Vector2 to = aim == Vector2.zero ? new Vector2(facing, 0f) : aim.normalized;
            return new Vector2(to.x, to.y + Lift).normalized;
        }

        /// <summary>The side of the player the stick leaves from: 1 right, -1 left.</summary>
        public static int Side(Vector2 aim, int facing) => aim.x > 0f ? 1 : aim.x < 0f ? -1 : facing;
    }
}
