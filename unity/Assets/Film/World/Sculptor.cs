using UnityEngine;
using static Bloom.Motion;

namespace Bloom {

// Gives the drawings a body.
static class Sculptor
{
    // Spins a drawing around its upright axis. Every run of dots in a row
    // becomes a round slice of its own width, and the front keeps the picture.
    // A lying drawing spins around the level axis instead.
    public static Voxels Turn(Cel cel, float depth = 1, float corner = 2, char back = '\0', bool paint = true, bool lying = false)
    {
        var (rows, columns) = lying ? (cel.Width, cel.Height) : (cel.Height, cel.Width);
        var half = Mathf.CeilToInt(columns * .5f * depth) + 1;
        var body = new Voxels(cel.Width, cel.Height, half * 2, Pivot(cel, half));

        char At(int row, int column) => (char)(lying ? cel.Dots[column * cel.Width + row] : cel.Dots[row * cel.Width + column]);
        for (var row = 0; row < rows; row++)
            for (var start = 0; start < columns; start++)
            {
                if (At(row, start) == 0) continue;
                var end = start;
                while (end < columns && At(row, end) != 0) end++;

                // Outlines belong to paper. Light does their work here.
                var (a, b) = (start, end);
                start = end;
                if (back != 'k')
                {
                    while (a < b && At(row, a) == 'k') a++;
                    while (b > a && At(row, b - 1) == 'k') b--;
                }
                if (a == b) continue;

                var fill = back != 0 ? back : Common(At, row, a, b);
                var (middle, radius) = ((a + b) * .5f, (b - a) * .5f);
                for (var i = a; i < b; i++)
                {
                    var u = Mathf.Abs(i + .5f - middle) / radius;
                    var reach = radius * depth * Mathf.Pow(1 - Mathf.Pow(u, corner), 1 / corner);
                    var n = Mathf.Max(1, Mathf.RoundToInt(reach));
                    for (var z = -n; z < n; z++)
                    {
                        var c = paint && z == -n ? At(row, i) : fill;
                        if (lying) body[row, cel.Height - 1 - i, half + z] = c;
                        else body[i, cel.Height - 1 - row, half + z] = c;
                    }
                }
            }
        return body;
    }

    static Vector3 Pivot(Cel cel, float z) => new(cel.PivotX, cel.Height - cel.PivotY, z);

    static char Common(System.Func<int, int, char> at, int row, int a, int b)
    {
        var (best, most) = (at(row, a), 0);
        for (var i = a; i < b; i++)
        {
            var n = 0;
            for (var j = a; j < b; j++) if (at(row, j) == at(row, i)) n++;
            if (n > most) (best, most) = (at(row, i), n);
        }
        return best;
    }

    // Cuts a drawing out of a board.
    public static Voxels Plate(Canvas sheet, int x, int y, int w, int h, int depth, bool centered = true)
    {
        var board = new Voxels(w, h, depth, new Vector3(centered ? w * .5f : 0, centered ? h * .5f : 0, depth * .5f));
        for (var j = 0; j < h; j++)
            for (var i = 0; i < w; i++)
            {
                var c = (char)sheet[x + i, y + j];
                if (c != 0) board.Box(i, h - 1 - j, 0, 1, 1, depth, c);
            }
        return board;
    }

    public static Voxels Plate(Cel cel, int depth = 1)
    {
        var plate = new Voxels(cel.Width, cel.Height, depth, Pivot(cel, depth * .5f));
        for (var y = 0; y < cel.Height; y++)
            for (var x = 0; x < cel.Width; x++)
                if (cel.Dots[y * cel.Width + x] != 0) plate.Box(x, cel.Height - 1 - y, 0, 1, 1, depth, (char)cel.Dots[y * cel.Width + x]);
        return plate;
    }

    // Type cast in blocks. Each rim is a wider sheet one step farther back.
    // The letter stands on the middle of its foot.
    public static Voxels Letter(Glyph glyph, char ink, string rims, int depth)
    {
        var r = rims.Length;
        var letter = new Voxels(12 + r * 2, 12 + r * 2, depth + r, new Vector3(r + glyph.Advance * .5f, r, (depth + r) * .5f));
        for (var n = r; n >= 0; n--)
            for (var y = 0; y < 12; y++)
                for (var x = 0; x < 12; x++)
                    if (glyph[x, y]) letter.Box(r + x - n, r + 11 - y - n, n, n * 2 + 1, n * 2 + 1, n == 0 ? depth : depth + r - n, n == 0 ? ink : rims[n - 1]);
        return letter;
    }

    // A great witch from the chin up, with the curtain of her hair in front.
    public static Voxels Crone(Artwork art, char who)
    {
        var (hair, face) = (art["elder." + who + ".hair"], art["elder.face"]);
        const int Middle = 16;
        // Short hair ends above the jaw, and the face goes on without it.
        var height = Mathf.Max(hair.Height, hair.PivotY - face.PivotY + face.Height);
        var head = new Voxels(hair.Width, height, Middle * 2, new Vector3(hair.PivotX, height - hair.PivotY, Middle));
        for (var row = 1; row < height; row++)
        {
            var up = hair.PivotY - row;
            var (a, b) = Span(hair, up);
            var jaw = a == b && up > 0;
            if (jaw) (a, b) = Span(face, up);
            if (a == b) continue;

            var deep = jaw ? 13 : Mathf.Min(13, (b - a) * .42f);
            for (var i = a; i < b; i++)
            {
                var u = Mathf.Abs(i + .5f) / ((b - a) * .5f + .5f);
                var n = Mathf.Max(2, Mathf.RoundToInt(deep * Mathf.Pow(1 - Mathf.Pow(Mathf.Min(u, 1), 3), 1 / 3f)));
                var (x, y) = (i + hair.PivotX, height - 1 - row);
                for (var z = up > 0 ? -n : 2; z < n; z++) head[x, y, Middle + z] = jaw ? 'f' : '1';

                var lock_ = Dot(hair, i, up);
                if (lock_ is not ('\0' or 'k')) head[x, y, Middle - n] = lock_;
                else if (up > 0)
                {
                    head[x, y, Middle - n] = '\0';
                    if (Dot(face, i, up) is 'f' or 'F') head[x, y, Middle - n + 1] = Dot(face, i, up);
                }
            }
        }
        return head;

        // Both drawings are measured from the chin.
        static char Dot(Cel cel, int x, int up)
        {
            var (u, v) = (x + cel.PivotX, cel.PivotY - up);
            return (uint)u < cel.Width && (uint)v < cel.Height ? (char)cel.Dots[v * cel.Width + u] : '\0';
        }

        // What a row holds between its outlines
        static (int, int) Span(Cel cel, int up)
        {
            var (a, b) = (-cel.PivotX, cel.Width - cel.PivotX);
            while (a < b && Dot(cel, a, up) is '\0' or 'k') a++;
            while (b > a && Dot(cel, b - 1, up) is '\0' or 'k') b--;
            return (a, b);
        }
    }

    // Narrow shoulders, wide hem
    public static Voxels Robe(int height, float top, float hem)
    {
        var r = Mathf.CeilToInt(Mathf.Max(top, hem)) + 1;
        var robe = new Voxels(r * 2, height, r * 2, new Vector3(r, height, r));
        for (var y = 0; y < height; y++)
        {
            var t = 1 - (y + .5f) / height;
            var radius = Mathf.Lerp(top, hem, t * t * (3 - 2 * t)) - Mathf.Max(0, .1f - t) * 60 - Mathf.Max(0, t - .93f) * 30;
            for (var z = 0; z < r * 2; z++)
                for (var x = 0; x < r * 2; x++)
                {
                    var p = At(x + .5f - r, (z + .5f - r) * 1.25f);
                    if (p.magnitude < radius) robe[x, y, z] = t > .82f ? '7' : '6';
                }
            if (y % 6 == 3) robe.Box(r - 1, y - 1, Mathf.Max(0, r - 1 - Mathf.RoundToInt(radius / 1.25f)), 2, 2, 2, 'y');
        }
        return robe;
    }

    public static Voxels Couch()
    {
        var couch = new Voxels(132, 44, 44, new Vector3(66, 14, 22));
        void Pad(int x, int y, int z, int w, int h, int d, char ink, char edge)
        {
            // Upholstery: a box with its edges rounded off.
            couch.Box(x + 1, y, z + 1, w - 2, h, d - 2, edge).Box(x, y + 1, z + 1, w, h - 2, d - 2, ink).Box(x + 1, y + 1, z, w - 2, h - 2, d, ink).Box(x + 1, y, z + 1, w - 2, h, d - 2, ink);
        }
        Pad(8, 4, 26, 116, 38, 14, 'r', 'u');
        for (var i = 0; i < 9; i++)
            for (var j = 0; j < 2; j++) couch.Box(18 + i * 12, 24 + j * 9, 25, 2, 2, 2, 'u');
        for (var i = 0; i < 3; i++) Pad(14 + i * 35, 6, 4, 34, 9, 24, 'p', 'P');
        Pad(2, 3, 4, 13, 23, 34, 'r', 'u');
        Pad(117, 3, 4, 13, 23, 34, 'r', 'u');
        for (var i = 0; i < 4; i++) couch.Box(i % 2 == 0 ? 8 : 120, 0, i < 2 ? 8 : 32, 4, 4, 4, 'c');
        return couch;
    }

    // Seen from the front, three dots deep
    public static Voxels Daisy(int radius, int petals, char ink, char heart)
    {
        var n = radius + 1;
        var daisy = new Voxels(n * 2, n * 2, 4, new Vector3(n, n, 2));
        for (var y = 0; y < n * 2; y++)
            for (var x = 0; x < n * 2; x++)
            {
                var p = At(x + .5f - n, y + .5f - n);
                for (var i = 0; i < petals; i++)
                {
                    var a = 2 * Mathf.PI * i / petals;
                    if ((p - At(Mathf.Sin(a), Mathf.Cos(a)) * radius * .62f).magnitude < radius * .4f) daisy.Box(x, y, 1, 1, 1, 2, ink);
                }
                if (p.magnitude < radius * .36f) daisy.Box(x, y, 0, 1, 1, 4, heart);
            }
        return daisy;
    }

    // An open hand, palm toward the audience
    public static Voxels Palm()
    {
        var palm = new Voxels(14, 15, 4, new Vector3(6, 5, 2)).Box(2, 1, 1, 9, 8, 3, 'f').Box(3, 0, 1, 7, 1, 3, 'f').Box(3, 2, 0, 7, 5, 1, 'f');
        for (var i = 0; i < 4; i++) palm.Box(1 + i * 3 - i / 2, 9, 1, 2, i is 1 or 2 ? 6 : 4, 2, 'f');
        palm.Box(11, 3, 1, 2, 2, 2, 'f').Box(12, 4, 1, 2, 4, 2, 'f');
        return palm.Box(4, 3, 0, 5, 1, 1, 'F').Box(5, 5, 0, 4, 1, 1, 'F');
    }

    // A round dance floor with spots
    public static Voxels Floor(int radius, char ink, char spots)
    {
        var floor = new Voxels(radius * 2, 4, radius * 2, new Vector3(radius, 4, radius));
        for (var z = 0; z < radius * 2; z++)
            for (var x = 0; x < radius * 2; x++)
            {
                var p = At(x + .5f - radius, z + .5f - radius);
                if (p.magnitude > radius) continue;
                var spot = At(Mathf.Repeat(x + z / 6 % 2 * 3, 6), z % 6);
                floor.Box(x, p.magnitude > radius - 1.5f ? 1 : 0, z, 1, p.magnitude > radius - 1.5f ? 2 : 4, 1, (spot - At(2.5f, 2.5f)).magnitude < 1.6f ? spots : ink);
            }
        return floor;
    }

    // One of thousands
    public static Voxels Sprout(char ink)
    {
        var sprout = new Voxels(5, 7, 5, new Vector3(2.5f, 0, 2.5f)).Box(2, 0, 2, 1, 5, 1, 'g').Box(3, 2, 2, 1, 1, 1, 'G');
        return sprout.Box(1, 5, 1, 3, 1, 3, ink).Box(2, 5, 0, 1, 1, 5, ink).Box(0, 5, 2, 5, 1, 1, ink).Box(2, 6, 2, 1, 1, 1, ink == 'y' ? 'o' : 'y');
    }

    // Hair on a block with round corners. Where the fringe leaves the face
    // open, the skin lies a dot deeper.
    public static Voxels Head(Artwork art, char who)
    {
        var (front, rear, face) = (art[who + ".bangs"], art[who + ".rear"], art["face"]);
        const int Middle = 12;
        var head = new Voxels(rear.Width, rear.Height, Middle * 2, new Vector3(rear.PivotX, rear.Height - rear.PivotY, Middle));
        for (var row = 1; row < rear.Height; row++)
        {
            var (a, b) = (0, rear.Width);
            while (a < b && rear.Dots[row * rear.Width + a] is 0 or (byte)'k') a++;
            while (b > a && rear.Dots[row * rear.Width + b - 1] is 0 or (byte)'k') b--;
            if (a == b) continue;

            var up = rear.PivotY - row;
            // The crown is rounded in depth as well as in width.
            var deep = Mathf.Min(9, (b - a) * .5f * .84f);
            var radius = Mathf.Min(12, (b - a) * .5f);
            for (var i = a; i < b; i++)
            {
                var u = Mathf.Abs(i + .5f - rear.Width / 2) / radius;
                var reach = u >= 1 ? 2 : Mathf.Max(2, deep * Mathf.Pow(1 - Mathf.Pow(u, 3.4f), 1 / 3.4f));
                var n = Mathf.RoundToInt(reach);
                var y = rear.Height - 1 - row;
                var c = Dot(rear, i, up);
                for (var z = -n; z < n; z++)
                {
                    // Below the chin hair hangs behind the shoulders.
                    if (up <= 0 && z < (u < .7f ? 3 : -2)) continue;
                    head[i, y, Middle + z] = c is '2' or 'H' && z != n - 1 ? '1' : c == 'k' ? '2' : c;
                }
                if (up <= 0) continue;

                var fringe = Dot(front, i, up);
                var skin = Dot(face, i, up);
                if (fringe is not ('\0' or 'k')) head[i, y, Middle - n] = fringe;
                else if (skin is 'f' or 'F')
                {
                    head[i, y, Middle - n] = '\0';
                    head[i, y, Middle - n + 1] = '\0';
                    head[i, y, Middle - n + 2] = 'f';
                }
            }
        }
        return head;

        static char Dot(Cel cel, int x, int up)
        {
            var row = cel.PivotY - up;
            return (uint)row < cel.Height ? (char)cel.Dots[row * cel.Width + x] : '\0';
        }
    }

    public static Voxels Ball(float radius, char ink, Cel face = null, char spots = '\0')
    {
        var n = Mathf.CeilToInt(radius);
        var ball = new Voxels(n * 2, n * 2, n * 2, Vector3.one * n).Ball(Vector3.one * n, radius, ink);
        for (var i = 0; i < 7 && spots != 0; i++)
        {
            var d = new Vector3(Chance(i) - .5f, Chance(i, 1) - .5f, Chance(i, 2) - .3f).normalized * (radius + 1);
            for (var z = 0; z < n * 2; z++)
                for (var y = 0; y < n * 2; y++)
                    for (var x = 0; x < n * 2; x++)
                        if (ball[x, y, z] != 0 && (new Vector3(x, y, z) - Vector3.one * n - d).magnitude < radius * (.16f + .16f * Chance(i, 3)))
                            ball[x, y, z] = spots;
        }
        if (face == null) return ball;
        for (var v = 0; v < face.Height; v++)
            for (var u = 0; u < face.Width; u++)
            {
                var c = (char)face.Dots[v * face.Width + u];
                if (c == 0) continue;
                var (x, y) = (n + u - face.PivotX, n - 1 - v + face.PivotY);
                for (var z = 0; z < n * 2; z++)
                    if (ball[x, y, z] != 0)
                    {
                        ball[x, y, z] = c;
                        break;
                    }
            }
        return ball;
    }

    // Hills from a toy box: stripes, dots and checks
    public static Voxels Hill(int radius, int pattern, char ink, char other)
    {
        var hill = new Voxels(radius * 2, radius, radius * 2, new Vector3(radius, 0, radius));
        for (var z = 0; z < radius * 2; z++)
            for (var y = 0; y < radius; y++)
                for (var x = 0; x < radius * 2; x++)
                {
                    var p = new Vector3(x + .5f - radius, (y + .5f) * 1.25f, z + .5f - radius);
                    if (p.magnitude > radius || p.magnitude < radius - 3) continue;
                    var a = Mathf.Atan2(p.x, p.z) / (2 * Mathf.PI) + .5f;
                    var on = pattern switch
                    {
                        0 => y / 3 % 2 == 0,
                        1 => Vector2.Distance(At(Mathf.Repeat(a * 14 + y / 6 % 2 * .5f, 1) * 6, y % 6), At(3, 3)) < 2.1f,
                        2 => (Mathf.FloorToInt(a * 20) + y / 4) % 2 == 0,
                        _ => Mathf.FloorToInt(a * 24) % 2 == 0
                    };
                    hill[x, y, z] = on ? ink : other;
                }
        return hill;
    }

    public static Voxels House(int seed)
    {
        var w = 13 + (int)(Chance(seed) * 4) * 2;
        var d = 12 + (int)(Chance(seed, 1) * 4) * 2;
        var h = 10 + (int)(Chance(seed, 2) * 15);
        var wall = "WYPM"[seed % 4];
        var roof = "rvtop"[seed % 5];
        var house = new Voxels(w + 4, h + w / 2 + 12, d + 4, new Vector3(w * .5f + 2, 0, d * .5f + 2));
        house.Box(2, 0, 2, w, h, d, wall);
        house.Box(2, 0, 2, w, 1, d, 'E');
        for (var j = 0; j <= w / 2 + 1; j++)
        {
            house.Box(1 + j, h + j, 1, w + 2 - j * 2, 1, d + 2, roof);
            if (w - j * 2 > 0) house.Box(2 + j, h + j, 2, w - j * 2, 1, d, wall);
            house.Box(1 + j, h + j, 1, 1, 1, d + 2, roof);
            house.Box(w + 2 - j, h + j, 1, 1, 1, d + 2, roof);
        }
        house.Box(w - 2, h, d - 3, 3, w / 2 + 5, 3, wall);
        house.Box(w - 2, h + w / 2 + 4, d - 3, 3, 1, 3, 'k');

        var glass = Chance(seed, 3) > .5f ? 's' : 'y';
        for (var floor = 3; floor + 5 < h; floor += 8)
        {
            for (var x = 4; x + 3 < w + 1; x += 6)
                for (var side = 0; side < 2; side++)
                {
                    if (floor == 3 && side == 0 && x == 4) continue;
                    Window(house, x, floor + 1, side == 0 ? 2 : d + 1, false, glass);
                }
            for (var z = 4; z + 3 < d + 1; z += 6)
                for (var side = 0; side < 2; side++) Window(house, side == 0 ? 2 : w + 1, floor + 1, z, true, glass);
        }
        house.Box(4, 1, 2, 4, 7, 1, 'c');
        house.Box(7, 4, 1, 1, 1, 1, 'y');
        return house;
    }

    static void Window(Voxels house, int x, int y, int z, bool turned, char glass)
    {
        for (var j = 0; j < 5; j++)
            for (var i = 0; i < 4; i++)
            {
                var c = j is 0 or 4 || i is 0 or 3 ? 'w' : glass;
                if (turned) house[x, y + j, z + i] = c;
                else house[x + i, y + j, z] = c;
            }
    }

    public static Voxels Tree(int seed)
    {
        var tree = new Voxels(16, 22, 16, new Vector3(8, 0, 8));
        var (ink, light) = (seed % 4) switch { 0 => ('p', 'P'), 1 => ('g', 'G'), 2 => ('t', 'm'), _ => ('G', 'y') };
        tree.Box(7, 0, 7, 2, 8, 2, 'c');
        for (var i = 0; i < 4; i++)
            tree.Ball(new Vector3(8 + 3 * (Chance(seed, i) - .5f), 9 + i * 2.4f, 8 + 3 * (Chance(seed, i + 9) - .5f)), 6.4f - i * .9f, ink);
        for (var z = 0; z < 16; z++)
            for (var y = 8; y < 22; y++)
                for (var x = 0; x < 16; x++)
                    if (tree[x, y, z] == ink && Chance(x + z * 16, y + seed) > .82f) tree[x, y, z] = light;
        return tree;
    }

    public static Voxels Cloud(int seed)
    {
        var cloud = new Voxels(34, 13, 18, new Vector3(17, 0, 9));
        for (var i = 0; i < 5; i++)
        {
            var r = new[] { 4.2f, 6.2f, 7.4f, 5.6f, 3.6f }[(i + seed) % 5];
            cloud.Ball(new Vector3(5 + i * 6, r * .55f, 9 + 4 * (Chance(seed, i) - .5f)), r, 'w');
        }
        for (var z = 0; z < 18; z++)
            for (var x = 0; x < 34; x++)
                for (var y = 0; y < 2; y++) if (cloud[x, y, z] != 0) cloud[x, y, z] = 'e';
        return cloud;
    }

    public static Voxels Rainbow()
    {
        var bow = new Voxels(150, 76, 3, new Vector3(75, 0, 1.5f));
        for (var y = 0; y < 76; y++)
            for (var x = 0; x < 150; x++)
            {
                var band = Mathf.FloorToInt((Vector2.Distance(At(x + .5f, y), At(75, 0)) - 54) / 3);
                if (band is >= 0 and < 7) bow.Box(x, y, 0, 1, 1, 3, "vbsGyor"[band]);
            }
        return bow;
    }

    // Cupped, thick at the root, two dots deep
    public static Voxels Petal(int length, int width, char ink, char vein)
    {
        var petal = new Voxels(width, length, 12, new Vector3(width * .5f, 0, 3));
        for (var y = 0; y < length; y++)
        {
            var t = (y + .5f) / length;
            var half = width * .5f * Mathf.Pow(Mathf.Sin(Mathf.PI * Mathf.Pow(t * .94f + .03f, .72f)), .62f);
            for (var x = 0; x < width; x++)
            {
                var u = x + .5f - width * .5f;
                if (Mathf.Abs(u) > half) continue;
                var cup = 3 + 5 * (u * u) / (width * width * .25f) + 3 * (1 - t) * (1 - t) - 2 * t * t;
                petal.Box(x, y, Mathf.RoundToInt(cup), 1, 1, 2, Mathf.Abs(u) < 1 && t < .7f || t < .12f ? vein : ink);
            }
        }
        return petal;
    }
}

} // namespace Bloom
