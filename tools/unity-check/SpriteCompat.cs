// Unity 6000.7 renamed Sprite.GetPhysicsShape* to GetPhysicsOutline*; the 6000.4 reference
// assemblies this tool compiles against still have the old names. For compiling only.
namespace UnityEngine
{
    public static class SpriteCompat
    {
        public static int GetPhysicsOutlineCount(this Sprite sprite) => sprite.GetPhysicsShapeCount();
        public static int GetPhysicsOutline(this Sprite sprite, int index, System.Collections.Generic.List<Vector2> outline) => sprite.GetPhysicsShape(index, outline);
    }
}
