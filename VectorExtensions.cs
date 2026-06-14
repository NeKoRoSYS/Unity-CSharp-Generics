using UnityEngine;

public static class VectorExtensions
{
    public static Vector2 With(this Vector2 vector, float? x = null, float? y = null) => new(x ?? vector.x, y ?? vector.y);
    public static Vector2 Add(this Vector2 vector, float? x = null, float? y = null) => new(vector.x + (x ?? 0), vector.y + (y ?? 0));
    public static Vector3 ToVector3(this Vector2 v2) => new(v2.x, 0, v2.y);
    public static Vector3 With(this Vector3 vector, float? x = null, float? y = null, float? z = null) => new(x ?? vector.x, y ?? vector.y, z ?? vector.z);
    public static Vector3 Add(this Vector3 vector, float? x = null, float? y = null, float? z = null) => new(vector.x + (x ?? 0), vector.y + (y ?? 0), vector.z + (z ?? 0));
    public static Vector3 XZVector(Vector3 v) => new(v.x, 0f, v.z);
}