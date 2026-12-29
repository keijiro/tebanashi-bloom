using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Rendering;
using static Bloom.Motion;
using static Bloom.Place;

namespace Bloom {

// What lies beyond the wall: an island with a toy town, laid out in tiles
// that rise when the wave of the break passes under them.
sealed class Land
{
    const int Count = 160;
    const float Tile = 2.4f;

    // The town stands on level ground around its square.
    public static Vector3 Square => new(0, 2 * Tile, 95);

    readonly World _world;

    public Land(World world)
    {
        _world = world;
        world.Fix(world.Model("ground", Ground), Matrix4x4.Scale(Vector3.one * Tile), Coat.Rise);
        Town();
        Woods();
        Hills();
        Weather();
        Meadow('p', 0);
        Meadow('w', 1);
        Meadow('y', 2);
        Meadow('r', 3);
    }

    static Vector3 Spot(int i, int j) => new((i - Count / 2) * Tile, 0, (j - Count / 2) * Tile + 110);

    static float Noise(float x, float z, int salt)
    {
        var (i, j) = (Mathf.Floor(x), Mathf.Floor(z));
        var (u, v) = (Mathf.SmoothStep(0, 1, x - i), Mathf.SmoothStep(0, 1, z - j));
        float C(float a, float b) => Chance(a + b * 57, salt);
        return Mathf.Lerp(Mathf.Lerp(C(i, j), C(i + 1, j), u), Mathf.Lerp(C(i, j + 1), C(i + 1, j + 1), u), v);
    }

    static bool InTown(float x, float z, float margin = 0) => Mathf.Abs(x) < 46 + margin && Mathf.Abs(z - Square.z) < 37 + margin;

    // Steps above the sea
    static int Level(float x, float z)
    {
        var d = V(x / 150, 0, (z - 105) / 135).magnitude;
        var h = 1.25f - d * 1.35f + (Noise(x * .022f + 9, z * .022f, 1) - .5f) * 1.5f + (Noise(x * .06f, z * .06f, 2) - .5f) * .35f;
        var level = Mathf.FloorToInt(h * 3.2f);
        if (InTown(x, z)) return 2;
        return InTown(x, z, 12) ? Mathf.Clamp(level, 1, 3) : Mathf.Clamp(level, 0, 5);
    }

    static bool Street(float x, float z) => InTown(x, z) && (Mathf.Repeat(x + 1.2f, 16.8f) < Tile || Mathf.Repeat(z - Square.z + 1.2f, 16.8f) < Tile);

    static Vector3 Foot(float x, float z) => new(x, Level(x, z) * Tile, z);

    Mesh Ground()
    {
        var points = new List<Vector3>();
        var normals = new List<Vector3>();
        var colors = new List<Color32>();
        var roots = new List<Vector4>();
        var faces = new List<int>();
        var art = _world.Art;
        for (var j = 0; j < Count; j++)
            for (var i = 0; i < Count; i++)
            {
                var p = Spot(i, j);
                var level = Level(p.x, p.z);
                var shore = level == 0 && (Level(p.x - Tile, p.z) > 0 || Level(p.x + Tile, p.z) > 0 || Level(p.x, p.z - Tile) > 0 || Level(p.x, p.z + Tile) > 0);
                var patch = Noise(p.x * .045f, p.z * .045f, 5);
                var ink = level == 0 ? shore ? 'S' : patch > .6f ? 'b' : 's'
                        : Street(p.x, p.z) ? 'W' : level == 1 ? 'Y' : level >= 5 ? 'w' : patch > .62f ? 'm' : patch < .3f ? 'g' : 'G';
                var c = (Color)art.Colors[ink];
                if ((i / 2 + j / 2) % 2 == 0) c = Color.Lerp(c, Color.white, level == 0 ? .06f : .14f);
                var kind = level == 0 ? -1 : level >= 2 && ink is 'G' or 'm' or 'g' ? 3 : 2;
                Column(p + V(0, level * Tile - (level == 0 ? .9f : 0), 0), c, kind);
            }

        void Column(Vector3 top, Color32 ink, int kind)
        {
            for (var side = 0; side < 5; side++)
            {
                var n = side switch { 0 => Vector3.up, 1 => Vector3.back, 2 => Vector3.forward, 3 => Vector3.left, _ => Vector3.right };
                var u = side == 0 ? Vector3.right : Vector3.Cross(Vector3.up, n);
                var v = side == 0 ? Vector3.forward : Vector3.up;
                var center = top + (side == 0 ? Vector3.zero : n * Tile * .5f + Vector3.down * Tile);
                var k = points.Count;
                for (var q = 0; q < 4; q++)
                {
                    var (a, b) = (q is 1 or 2 ? 1 : -1, q >= 2 ? 1 : -1);
                    points.Add((center + u * (a * Tile * .5f) + v * (b * Tile * (side == 0 ? .5f : 1))) / Tile);
                    normals.Add(n);
                    // Sides are earth, and darker toward the foot.
                    var c = side == 0 || kind < 0 ? ink : Color32.Lerp(ink, art.Colors['C'], .55f);
                    c.a = (byte)(side == 0 ? 255 : b > 0 ? 235 : 150);
                    colors.Add(c);
                    roots.Add(new Vector4(top.x / Tile, 0, top.z / Tile, kind));
                }
                foreach (var f in new[] { 0, 2, 1, 0, 3, 2 }) faces.Add(k + f);
            }
        }

        var mesh = new Mesh { name = "ground", hideFlags = HideFlags.HideAndDontSave, indexFormat = IndexFormat.UInt32 };
        mesh.SetVertices(points);
        mesh.SetNormals(normals);
        mesh.SetColors(colors);
        mesh.SetUVs(1, roots);
        mesh.SetTriangles(faces, 0);
        mesh.bounds = new Bounds(Vector3.zero, Vector3.one * 2000);
        return mesh;
    }

    void Town()
    {
        var n = 0;
        for (var j = -2; j < 2; j++)
            for (var i = -3; i < 3; i++)
                for (var k = 0; k < 2; k++)
                {
                    // Two houses to a lot, back to back. The square stays open.
                    var x = i * 16.8f + 8.4f + (k == 0 ? -3.6f : 3.6f);
                    var z = Square.z + j * 16.8f + 8.4f + (Chance(n, 3) - .5f) * 4;
                    n++;
                    if (Mathf.Abs(x) < 15 && z - Square.z is > -33 and < 15) continue;
                    var seed = n % 14;
                    _world.Fix(_world.Model("house." + seed, () => Sculptor.House(seed)), To(Foot(x, z)).Yaw(k == 0 ? 90 : -90).Size(.38f), Coat.Rise);
                }
    }

    void Woods()
    {
        for (var i = 0; i < 520; i++)
        {
            var (x, z) = ((Chance(i, 21) - .5f) * 330, 110 + (Chance(i, 22) - .5f) * 330);
            if (InTown(x, z, 4) || Level(x, z) is < 2 or > 4 || Noise(x * .045f, z * .045f, 5) > .62f && i % 3 > 0 || Mathf.Abs(x) < 14 && z < Square.z) continue;
            var seed = i % 9;
            _world.Fix(_world.Model("tree." + seed, () => Sculptor.Tree(seed)), To(Foot(x, z)).Yaw(90 * (i % 4)).Size(.34f + .2f * Chance(i, 23)), Coat.Rise);
        }
    }

    void Hills()
    {
        // Pattern, two inks, place and size
        var hills = new[]
        {
            ("0rw", -74, 150, 1.1f), ("1pw", 70, 168, 1.25f), ("2vV", -40, 196, 1.4f), ("1yo", 92, 96, .8f), ("3sw", 26, 206, 1.05f),
            ("0mw", -100, 92, .9f), ("2pP", 118, 134, .9f), ("3yw", -112, 176, 1), ("1Vw", -74, 48, .55f), ("0oY", 76, 44, .6f)
        };
        foreach (var (look, x, z, size) in hills)
            _world.Fix(_world.Model("hill." + look, () => Sculptor.Hill(24, look[0] - '0', look[1], look[2])), To(Foot(x, z) + Vector3.down).Size(size), Coat.Rise);
        _world.Fix(_world.Model("rainbow", Sculptor.Rainbow), To(-64, -6, 214).Yaw(-14).Size(1.15f), Coat.Rise);
    }

    void Weather()
    {
        for (var i = 0; i < 34; i++)
        {
            var (x, z) = ((Chance(i, 31) - .5f) * 380, 20 + Chance(i, 32) * 250);
            var y = 26 + 40 * Chance(i, 33);
            // Keep the flight path clear.
            if (Mathf.Abs(x) < 78 && z < 200) x += x < 0 ? -80 : 80;
            var seed = i % 6;
            _world.Fix(_world.Model("cloud." + seed, () => Sculptor.Cloud(seed)), To(x, y, z).Size(.5f + .5f * Chance(i, 34)), Coat.Rise);
        }
    }

    // Everything that comes up when the flower opens, in one mesh per color.
    // The flowers of the square leave room to stand among them.
    void Meadow(char ink, int salt)
    {
        _world.Fix(_world.Model("meadow." + ink, () =>
        {
            var places = new List<Matrix4x4>();
            for (var i = 0; i < 1700; i++)
            {
                var square = i < 200;
                var (x, z) = square ? ((Chance(i, 41 + salt) - .5f) * 36, 85 + (Chance(i, 51 + salt) - .5f) * 46)
                                    : ((Chance(i, 41 + salt) - .5f) * 300, 105 + (Chance(i, 51 + salt) - .5f) * 260);
                if (Street(x, z) || Level(x, z) < 2 || !square && Mathf.Abs(x) < 18 && z is > 60 and < 110) continue;
                places.Add(To(Foot(x, z)).Yaw(Chance(i, 61) * 90).Size((square ? .13f : .36f) + (square ? .1f : .34f) * Chance(i, 62 + salt)));
            }
            return Weld(Sculptor.Sprout(ink).Skin(_world.Art), places);
        }), Matrix4x4.identity, Coat.Blossom, false);
    }

    // Copies of a model as one mesh. Each vertex knows the foot of its own
    // copy, which is where the wave picks it up.
    static Mesh Weld(Mesh model, List<Matrix4x4> places)
    {
        var (points, normals, colors, faces) = (model.vertices, model.normals, model.colors32, model.triangles);
        var n = points.Length;
        var p = new Vector3[n * places.Count];
        var q = new Vector3[p.Length];
        var c = new Color32[p.Length];
        var r = new Vector4[p.Length];
        var f = new int[faces.Length * places.Count];
        for (var i = 0; i < places.Count; i++)
        {
            Vector4 root = places[i].GetPosition();
            for (var j = 0; j < n; j++)
            {
                p[i * n + j] = places[i].MultiplyPoint3x4(points[j]);
                q[i * n + j] = places[i].MultiplyVector(normals[j]).normalized;
                c[i * n + j] = colors[j];
                r[i * n + j] = root;
            }
            for (var j = 0; j < faces.Length; j++) f[i * faces.Length + j] = i * n + faces[j];
        }
        CoreUtils.Destroy(model);
        var mesh = new Mesh { name = "meadow", hideFlags = HideFlags.HideAndDontSave, indexFormat = IndexFormat.UInt32 };
        mesh.SetVertices(p);
        mesh.SetNormals(q);
        mesh.SetColors(c);
        mesh.SetUVs(1, r);
        mesh.SetTriangles(f, 0);
        mesh.bounds = new Bounds(Vector3.zero, Vector3.one * 2000);
        return mesh;
    }
}

} // namespace Bloom
