using System.Collections.Generic;
using UnityEngine;

namespace Bloom {

// A block of dots with depth, and the skin that shows it. One dot is one
// unit; whoever places the mesh decides how big that is.
sealed class Voxels
{
    public readonly int Width, Height, Depth;

    readonly byte[] _dots;
    readonly Vector3 _pivot;

    public Voxels(int width, int height, int depth, Vector3 pivot)
    {
        (Width, Height, Depth, _pivot) = (width, height, depth, pivot);
        _dots = new byte[width * height * depth];
    }

    public char this[int x, int y, int z]
    {
        get => (uint)x < Width && (uint)y < Height && (uint)z < Depth ? (char)_dots[(z * Height + y) * Width + x] : '\0';
        set
        {
            if ((uint)x < Width && (uint)y < Height && (uint)z < Depth) _dots[(z * Height + y) * Width + x] = (byte)value;
        }
    }

    public Voxels Box(int x, int y, int z, int w, int h, int d, char c)
    {
        for (var k = z; k < z + d; k++)
            for (var j = y; j < y + h; j++)
                for (var i = x; i < x + w; i++) this[i, j, k] = c;
        return this;
    }

    public Voxels Ball(Vector3 center, float radius, char c)
    {
        for (var k = 0; k < Depth; k++)
            for (var j = 0; j < Height; j++)
                for (var i = 0; i < Width; i++)
                    if ((new Vector3(i + .5f, j + .5f, k + .5f) - center).sqrMagnitude < radius * radius) this[i, j, k] = c;
        return this;
    }

    // One square for each exposed side of a dot. The alpha of the color says
    // how deep in a corner the vertex sits.
    public Mesh Skin(Artwork art, Costume dye = null)
    {
        var points = new List<Vector3>();
        var normals = new List<Vector3>();
        var colors = new List<Color32>();
        var faces = new List<int>();
        var shades = new int[4];
        for (var z = 0; z < Depth; z++)
            for (var y = 0; y < Height; y++)
                for (var x = 0; x < Width; x++)
                {
                    var dot = this[x, y, z];
                    if (dot == 0) continue;
                    var ink = art.Colors[dye?[(byte)dot] ?? (byte)dot];
                    for (var side = 0; side < 6; side++)
                    {
                        var axis = side / 2;
                        var n = new Vector3Int { [axis] = side % 2 * 2 - 1 };
                        var o = new Vector3Int(x, y, z) + n;
                        if (this[o.x, o.y, o.z] != 0) continue;

                        var u = new Vector3Int { [(axis + 1) % 3] = 1 };
                        var v = new Vector3Int { [(axis + 2) % 3] = 1 };
                        var corner = new Vector3(x, y, z) - _pivot;
                        if (side % 2 == 1) corner[axis] += 1;
                        for (var i = 0; i < 4; i++)
                        {
                            var (a, b) = (i is 1 or 2 ? 1 : 0, i / 2);
                            var (p, q) = (o + u * (a * 2 - 1), o + v * (b * 2 - 1));
                            var r = p + v * (b * 2 - 1);
                            var (s, t) = (this[p.x, p.y, p.z] != 0, this[q.x, q.y, q.z] != 0);
                            shades[i] = s && t ? 3 : (s ? 1 : 0) + (t ? 1 : 0) + (this[r.x, r.y, r.z] != 0 ? 1 : 0);
                            points.Add(corner + u * a + v * b);
                            normals.Add(n);
                            colors.Add(new Color32(ink.r, ink.g, ink.b, (byte)(255 - shades[i] * 45)));
                        }

                        // Split along the diagonal that keeps the corner shading even.
                        var k = points.Count - 4;
                        var turn = shades[0] + shades[2] > shades[1] + shades[3] ? 1 : 0;
                        for (var i = 0; i < 6; i++)
                        {
                            var step = new[] { 0, 1, 2, 0, 2, 3 }[side % 2 == 1 ? i : 5 - i];
                            faces.Add(k + (step + turn) % 4);
                        }
                    }
                }

        var mesh = new Mesh { hideFlags = HideFlags.HideAndDontSave, indexFormat = UnityEngine.Rendering.IndexFormat.UInt32 };
        mesh.SetVertices(points);
        mesh.SetNormals(normals);
        mesh.SetColors(colors);
        mesh.SetTriangles(faces, 0);
        return mesh;
    }
}

} // namespace Bloom
