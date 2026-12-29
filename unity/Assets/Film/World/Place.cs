using UnityEngine;

namespace Bloom {

// Where a model goes, read from left to right like stage directions.
// Angles are in degrees. A yaw of zero faces the audience.
static class Place
{
    public static Matrix4x4 To(float x, float y, float z) => Matrix4x4.Translate(new Vector3(x, y, z));
    public static Matrix4x4 To(Vector3 p) => Matrix4x4.Translate(p);

    public static Matrix4x4 Move(this Matrix4x4 m, float x, float y, float z) => m * Matrix4x4.Translate(new Vector3(x, y, z));
    public static Matrix4x4 Move(this Matrix4x4 m, Vector3 p) => m * Matrix4x4.Translate(p);
    public static Matrix4x4 Yaw(this Matrix4x4 m, float a) => m * Matrix4x4.Rotate(Quaternion.Euler(0, a, 0));
    public static Matrix4x4 Pitch(this Matrix4x4 m, float a) => m * Matrix4x4.Rotate(Quaternion.Euler(a, 0, 0));
    public static Matrix4x4 Roll(this Matrix4x4 m, float a) => m * Matrix4x4.Rotate(Quaternion.Euler(0, 0, a));
    public static Matrix4x4 Turn(this Matrix4x4 m, Quaternion q) => m * Matrix4x4.Rotate(q);
    public static Matrix4x4 Size(this Matrix4x4 m, float s) => m * Matrix4x4.Scale(Vector3.one * s);
    public static Matrix4x4 Size(this Matrix4x4 m, float x, float y, float z) => m * Matrix4x4.Scale(new Vector3(x, y, z));

    public static Vector3 V(float x, float y, float z) => new(x, y, z);
}

} // namespace Bloom
