using System;
using System.Collections.Generic;
using UnityEngine;

namespace Bloom {

// A sheet of color keys drawn on the CPU. At 240 x 135 redrawing everything
// is cheap, no dot can fall between the grid lines, and a change of palette
// is a table lookup. Coordinates grow to the right and down.
sealed class Canvas
{
    public const int FrameWidth = 240;
    public const int FrameHeight = 135;

    public readonly int Width, Height;
    public readonly byte[] Dots;

    readonly Artwork _art;
    readonly List<Canvas> _layers = new();
    Canvas _twice;

    // Bayer matrix for the gradients.
    static ReadOnlySpan<byte> Grain => new byte[] { 0, 8, 2, 10, 12, 4, 14, 6, 3, 11, 1, 9, 15, 7, 13, 5 };

    public Canvas(Artwork art, int width = FrameWidth, int height = FrameHeight)
    {
        (_art, Width, Height) = (art, width, height);
        Dots = new byte[width * height];
    }

    // A clear sheet for a group that is turned, scaled or cut out as one.
    public Canvas Layer(int index = 0)
    {
        while (_layers.Count <= index) _layers.Add(new Canvas(_art, Width, Height));
        var layer = _layers[index];
        Array.Clear(layer.Dots, 0, layer.Dots.Length);
        return layer;
    }

    // Double size, with the staircase on slopes rounded off the way emulators
    // do it (EPX). Close-ups then keep to the dots of the frame.
    public Canvas Twice()
    {
        _twice ??= new Canvas(_art, Width * 2, Height * 2);
        var to = _twice.Dots;
        for (var y = 0; y < Height; y++)
            for (var x = 0; x < Width; x++)
            {
                var i = y * Width + x;
                var p = Dots[i];
                var a = y > 0 ? Dots[i - Width] : p;
                var b = x < Width - 1 ? Dots[i + 1] : p;
                var c = x > 0 ? Dots[i - 1] : p;
                var d = y < Height - 1 ? Dots[i + Width] : p;
                var o = (y * Width * 2 + x) * 2;
                to[o] = c == a && c != d && a != b ? a : p;
                to[o + 1] = a == b && a != c && b != d ? b : p;
                to[o + Width * 2] = d == c && d != b && c != a ? c : p;
                to[o + Width * 2 + 1] = b == d && b != a && d != c ? d : p;
            }
        return _twice;
    }

    public Costume Dress(string name) => _art.Dress(name);

    public static int Snap(float x) => Mathf.FloorToInt(x + .5f);

    public byte this[int x, int y] => (uint)x < Width && (uint)y < Height ? Dots[y * Width + x] : (byte)0;

    // Flat shapes

    public void Dot(int x, int y, char c)
    {
        if ((uint)x < Width && (uint)y < Height) Dots[y * Width + x] = (byte)c;
    }

    void Row(int x0, int x1, int y, char c)
    {
        if ((uint)y >= Height) return;
        x0 = Math.Max(x0, 0);
        x1 = Math.Min(x1, Width);
        if (x0 < x1) Dots.AsSpan(y * Width + x0, x1 - x0).Fill((byte)c);
    }

    public void Fill(char c) => Dots.AsSpan().Fill((byte)c);

    public void Rect(float x, float y, float w, float h, char c)
    {
        int x0 = Snap(x), x1 = Snap(x + w), y1 = Snap(y + h);
        for (var i = Snap(y); i < y1; i++) Row(x0, x1, i, c);
    }

    // A panel with its corners nibbled off.
    public void Box(float x, float y, float w, float h, char c, char rim = 'k')
    {
        Rect(x + 1, y, w - 2, h, rim);
        Rect(x, y + 1, w, h - 2, rim);
        Rect(x + 1, y + 1, w - 2, h - 2, c);
    }

    public void Oval(float x, float y, float rx, float ry, char c)
    {
        if (rx <= 0 || ry <= 0) return;
        // Centered on a dot and a little overfull. Otherwise each side of a
        // circle ends in a single dot.
        var (cx, cy, n) = (Snap(x), Snap(y), Snap(ry));
        for (var i = -n; i <= n; i++)
        {
            var v = i / (ry + .3f);
            if (v * v >= 1) continue;
            var half = Snap(rx * Mathf.Sqrt(1 - v * v));
            Row(cx - half, cx + half + 1, cy + i, c);
        }
    }

    public void Disc(float x, float y, float r, char c) => Oval(x, y, r, r, c);

    public void Ball(float x, float y, float r, char c, char rim = 'k')
    {
        Disc(x, y, r + 1, rim);
        Disc(x, y, r, c);
    }

    public void Poly(char c, params Vector2[] p)
    {
        float top = Height, bottom = 0;
        foreach (var v in p) (top, bottom) = (Mathf.Min(top, v.y), Mathf.Max(bottom, v.y));
        var cuts = new float[p.Length];
        for (var y = Math.Max(0, Mathf.FloorToInt(top)); y <= Math.Min(Height - 1, bottom); y++)
        {
            var n = 0;
            for (var i = 0; i < p.Length; i++)
            {
                Vector2 a = p[i], b = p[(i + 1) % p.Length];
                if (a.y <= y == b.y <= y) continue;
                cuts[n++] = a.x + (b.x - a.x) * (y - a.y) / (b.y - a.y);
            }
            Array.Sort(cuts, 0, n);
            for (var i = 0; i + 1 < n; i += 2) Row(Snap(cuts[i]), Snap(cuts[i + 1]), y, c);
        }
    }

    public void Star(float x, float y, float outer, float inner, int points, float angle, char c)
    {
        var p = new Vector2[points * 2];
        for (var i = 0; i < p.Length; i++)
        {
            var a = angle + Mathf.PI * i / points;
            p[i] = new Vector2(x + Mathf.Sin(a) * (i % 2 == 0 ? outer : inner),
                               y - Mathf.Cos(a) * (i % 2 == 0 ? outer : inner));
        }
        Poly(c, p);
    }

    public void Line(Vector2 a, Vector2 b, char c, int width = 1)
    {
        var n = Mathf.CeilToInt(Mathf.Max(Mathf.Abs(b.x - a.x), Mathf.Abs(b.y - a.y))) + 1;
        for (var i = 0; i <= n; i++)
        {
            var p = Vector2.Lerp(a, b, (float)i / n);
            var (x, y) = (Snap(p.x) - width / 2, Snap(p.y) - width / 2);
            for (var j = 0; j < width; j++) Row(x, x + width, y + j, c);
        }
    }

    // Limbs, broomsticks and ribbons: a curve with a rim, in the rubber hose
    // manner. A second ink makes stripes that follow the length.
    public void Hose(Vector2 a, Vector2 bend, Vector2 b, float r, char ink, char stripe = '\0',
                     float pitch = 2, char rim = 'k')
    {
        var n = Mathf.CeilToInt((Vector2.Distance(a, bend) + Vector2.Distance(bend, b)) * 1.5f) + 1;
        Vector2 At(int i)
        {
            var t = (float)i / n;
            return Vector2.Lerp(Vector2.Lerp(a, bend, t), Vector2.Lerp(bend, b, t), t);
        }

        if (rim != '\0') for (var i = 0; i <= n; i++) Bead(At(i), r + 1, rim, true);

        var length = 0f;
        for (var i = 0; i <= n; i++)
        {
            if (i > 0) length += Vector2.Distance(At(i - 1), At(i));
            var odd = stripe != '\0' && Mathf.FloorToInt(length / pitch) % 2 == 1;
            Bead(At(i), r, odd ? stripe : ink, false);
        }
    }

    // Two dots of wood, lit from above.
    public void Stick(Vector2 a, Vector2 bend, Vector2 b, char ink = 'C', char shade = 'c', char rim = 'k')
    {
        var n = Mathf.CeilToInt((Vector2.Distance(a, bend) + Vector2.Distance(bend, b)) * 1.5f) + 1;
        for (var pass = 0; pass < 2; pass++)
            for (var i = 0; i <= n; i++)
            {
                var t = (float)i / n;
                var p = Vector2.Lerp(Vector2.Lerp(a, bend, t), Vector2.Lerp(bend, b, t), t);
                var (x, y) = (Snap(p.x), Snap(p.y));
                if (pass == 0) Rect(x - 1, y - 1, 4, 4, rim);
                else
                {
                    Row(x, x + 2, y, ink);
                    Row(x, x + 2, y + 1, shade);
                }
            }
    }

    void Bead(Vector2 p, float r, char c, bool round)
    {
        var (x, y) = (Snap(p.x), Snap(p.y));
        if (r > 2.5f)
        {
            Disc(x, y, r, c);
            return;
        }
        var k = (int)r;
        for (var i = -k; i <= k; i++)
        {
            var cut = round && k > 0 && Math.Abs(i) == k ? 1 : 0;
            Row(x - k + cut, x + k + 1 - cut, y + i, c);
        }
    }

    // Cels

    public void Cel(string name, float x, float y, Costume dye = null, bool flip = false)
    {
        var cel = _art[name];
        var left = Snap(x) - (flip ? cel.Width - 1 - cel.PivotX : cel.PivotX);
        var top = Snap(y) - cel.PivotY;
        for (var v = 0; v < cel.Height; v++)
        {
            if ((uint)(top + v) >= Height) continue;
            for (var u = 0; u < cel.Width; u++)
            {
                var c = cel.Dots[v * cel.Width + (flip ? cel.Width - 1 - u : u)];
                if (c != 0 && (uint)(left + u) < Width)
                    Dots[(top + v) * Width + left + u] = dye?[c] ?? c;
            }
        }
    }

    // The same with its size and angle changed. Sampling the nearest dot
    // keeps the blocky look of old scaling hardware.
    public void Cel(string name, float x, float y, float sx, float sy, float angle = 0,
                    Costume dye = null)
    {
        var cel = _art[name];
        Warp(cel.Dots, cel.Width, cel.Height, cel.PivotX + .5f, cel.PivotY + .5f, x, y, sx, sy, angle, dye);
    }

    // Puts a layer down so that its point (px, py) lands on (x, y).
    public void Paste(Canvas layer, float px, float py, float x, float y, float sx = 1, float sy = 1,
                      float angle = 0, Costume dye = null)
      => Warp(layer.Dots, layer.Width, layer.Height, px + .5f, py + .5f, x, y, sx, sy, angle, dye);

    public void Paste(Canvas layer, float x = 0, float y = 0)
    {
        var (dx, dy) = (Snap(x), Snap(y));
        for (var v = Math.Max(0, -dy); v < Math.Min(layer.Height, Height - dy); v++)
            for (var u = Math.Max(0, -dx); u < Math.Min(layer.Width, Width - dx); u++)
            {
                var c = layer.Dots[v * layer.Width + u];
                if (c != 0) Dots[(v + dy) * Width + u + dx] = c;
            }
    }

    // Cuts a rectangle out of a layer.
    public void Panel(Canvas layer, int u, int v, float x, float y, int w, int h)
    {
        var (left, top) = (Snap(x), Snap(y));
        for (var j = Math.Max(0, -top); j < Math.Min(h, Height - top); j++)
            for (var i = Math.Max(0, -left); i < Math.Min(w, Width - left); i++)
            {
                var c = layer[u + i, v + j];
                if (c != 0) Dots[(top + j) * Width + left + i] = c;
            }
    }

    // Folds a layer into a rosette around the middle of the frame.
    public void Fold(Canvas layer, int folds, float angle, float zoom)
    {
        var wedge = Mathf.PI / folds;
        for (var y = 0; y < Height; y++)
            for (var x = 0; x < Width; x++)
            {
                var (dx, dy) = (x - Width / 2, y - Height / 2);
                var r = Mathf.Sqrt(dx * dx + dy * dy) * zoom;
                var a = Mathf.PingPong(Mathf.Atan2(dy, dx) + angle + 7, wedge);
                // The corners are farther from the middle than the layer reaches.
                var c = layer[Math.Min((int)(Mathf.Cos(a) * r) + Width / 2, Width - 1), (int)(Mathf.Sin(a) * r) + Height / 2];
                if (c != 0) Dots[y * Width + x] = c;
            }
    }

    // Lets another sheet show wherever the test holds.
    public void Reveal(Canvas other, Func<int, int, bool> where)
    {
        for (var y = 0; y < Height; y++)
            for (var x = 0; x < Width; x++)
                if (where(x, y)) Dots[y * Width + x] = other.Dots[y * Width + x];
    }

    void Warp(byte[] dots, int w, int h, float px, float py, float x, float y, float sx, float sy,
              float angle, Costume dye)
    {
        if (Mathf.Abs(sx) < .01f || Mathf.Abs(sy) < .01f) return;
        var (sin, cos) = (Mathf.Sin(angle), Mathf.Cos(angle));
        Vector2 lo = new(1e9f, 1e9f), hi = -lo;
        for (var i = 0; i < 4; i++)
        {
            var u = ((i & 1) * w - px) * sx;
            var v = ((i >> 1) * h - py) * sy;
            var p = new Vector2(x + u * cos - v * sin, y + u * sin + v * cos);
            (lo, hi) = (Vector2.Min(lo, p), Vector2.Max(hi, p));
        }
        for (var j = Math.Max(0, (int)lo.y - 1); j <= Math.Min(Height - 1, (int)hi.y + 1); j++)
            for (var i = Math.Max(0, (int)lo.x - 1); i <= Math.Min(Width - 1, (int)hi.x + 1); i++)
            {
                var (dx, dy) = (i + .5f - x, j + .5f - y);
                var u = Mathf.FloorToInt((dx * cos + dy * sin) / sx + px);
                var v = Mathf.FloorToInt((dy * cos - dx * sin) / sy + py);
                if ((uint)u >= w || (uint)v >= h) continue;
                var c = dots[v * w + u];
                if (c != 0) Dots[j * Width + i] = dye?[c] ?? c;
            }
    }

    // Outlines whatever has been drawn on this layer, like a paper cutout.
    public Canvas Rim(char c, int width = 1)
    {
        for (var n = 0; n < width; n++)
        {
            for (var y = 0; y < Height; y++)
                for (var x = 0; x < Width; x++)
                {
                    if (Dots[y * Width + x] != 0) continue;
                    if (Solid(x - 1, y) || Solid(x + 1, y) || Solid(x, y - 1) || Solid(x, y + 1))
                        Dots[y * Width + x] = 1;
                }
            for (var i = 0; i < Dots.Length; i++) if (Dots[i] == 1) Dots[i] = (byte)c;
        }
        return this;

        bool Solid(int x, int y) => this[x, y] > 1;
    }

    // Printed backgrounds

    public void Rays(float x, float y, float angle, int count, char a, char b)
    {
        for (var j = 0; j < Height; j++)
            for (var i = 0; i < Width; i++)
            {
                var turn = (Mathf.Atan2(j - y, i - x) + angle) / (2 * Mathf.PI) + 4;
                Dots[j * Width + i] = (byte)(Mathf.FloorToInt(turn * count * 2) % 2 == 0 ? a : b);
            }
    }

    public void Polka(float dx, float dy, int pitch, float r, char c)
    {
        var (ox, oy) = (Mathf.Repeat(dx, pitch), Mathf.Repeat(dy, pitch * 2));
        for (var j = -2; j <= Height / pitch + 2; j++)
            for (var i = -1; i <= Width / pitch + 1; i++)
                Disc(Snap(ox + (i + (j & 1) * .5f) * pitch), Snap(oy + j * pitch), r, c);
    }

    // Diagonal by default; a slope of zero gives vertical bars.
    public void Stripes(float shift, float width, char a, char b, float slope = 1)
    {
        for (var j = 0; j < Height; j++)
            for (var i = 0; i < Width; i++)
            {
                var k = Mathf.FloorToInt((i + j * slope + shift) / width);
                Dots[j * Width + i] = (byte)((k & 1) == 0 ? a : b);
            }
    }

    public void Checks(float dx, float dy, int size, char a, char b, int top = 0)
    {
        for (var j = top; j < Height; j++)
            for (var i = 0; i < Width; i++)
            {
                var k = Mathf.FloorToInt((i + dx) / size) + Mathf.FloorToInt((j + dy) / size);
                Dots[j * Width + i] = (byte)((k & 1) == 0 ? a : b);
            }
    }

    // A dithered gradient from the first ink down to the last.
    public void Ramp(float y0, float y1, string inks)
    {
        for (var y = Math.Max(0, Snap(y0)); y < Math.Min(Height, Snap(y1)); y++)
        {
            var t = (y - y0) / (y1 - y0) * (inks.Length - 1);
            var i = Mathf.Clamp((int)t, 0, inks.Length - 2);
            for (var x = 0; x < Width; x++)
            {
                var grain = (Grain[(y & 3) * 4 + (x & 3)] + .5f) / 16;
                Dots[y * Width + x] = (byte)(t - i > grain ? inks[i + 1] : inks[i]);
            }
        }
    }

    // Veils the sheet with one ink, from nothing (0) to solid (1).
    public void Veil(char c, float amount, Func<int, int, float> shape = null)
    {
        for (var y = 0; y < Height; y++)
            for (var x = 0; x < Width; x++)
            {
                var a = shape == null ? amount : amount * shape(x, y);
                if (a > (Grain[(y & 3) * 4 + (x & 3)] + .5f) / 16) Dots[y * Width + x] = (byte)c;
            }
    }

    // Moves dots up the scale of a costume, by as many steps as there is light.
    public void Shine(Costume lighter, Func<int, int, float> light)
    {
        for (var y = 0; y < Height; y++)
            for (var x = 0; x < Width; x++)
            {
                var steps = (int)(light(x, y) + (Grain[(y & 3) * 4 + (x & 3)] + .5f) / 16);
                for (ref var dot = ref Dots[y * Width + x]; steps > 0; steps--) dot = lighter[dot];
            }
    }

    // Tricks on the finished sheet

    public void Dye(Costume dye)
    {
        for (var i = 0; i < Dots.Length; i++) Dots[i] = dye[Dots[i]];
    }

    public void Copy(Canvas from) => Array.Copy(from.Dots, Dots, Dots.Length);

    // Closes everything outside a circle.
    public void Iris(float x, float y, float r, char c)
    {
        for (var j = 0; j < Height; j++)
        {
            var v = j - y;
            var half = r > Mathf.Abs(v) ? Mathf.Sqrt(r * r - v * v) : 0;
            Row(0, half > 0 ? Snap(x - half) : Width, j, c);
            if (half > 0) Row(Snap(x + half) + 1, Width, j, c);
        }
    }

    // Slides each row sideways: heat, water, an earthquake.
    public void Sway(Func<int, float> shift)
    {
        var row = new byte[Width];
        for (var y = 0; y < Height; y++)
        {
            var d = Snap(shift(y));
            if (d == 0) continue;
            Array.Copy(Dots, y * Width, row, 0, Width);
            for (var x = 0; x < Width; x++) Dots[y * Width + x] = row[Math.Clamp(x - d, 0, Width - 1)];
        }
    }

    public void Shake(float dx, float dy)
    {
        var layer = Layer();
        layer.Copy(this);
        var (x, y) = (Snap(dx), Snap(dy));
        for (var j = 0; j < Height; j++)
            for (var i = 0; i < Width; i++)
                Dots[j * Width + i] = layer.Dots[Math.Clamp(j - y, 0, Height - 1) * Width
                                                 + Math.Clamp(i - x, 0, Width - 1)];
    }

    // Type

    public float Measure(string text, bool bold = false, int scale = 1)
    {
        var width = 0;
        foreach (var c in text) width += c == ' ' ? 5 : _art.Type(c, bold).Advance;
        return width * scale;
    }

    // Prints a line centered on x with its top at y. Rims go down for the
    // whole line first, or each letter would bite into the one before it.
    public void Print(string text, float x, float y, char ink = 'w', string rims = "k", bool bold = false,
                      int scale = 1, Func<int, Vector2> move = null, float align = .5f)
    {
        var left = x - Measure(text, bold, scale) * align;
        for (var n = rims.Length; n >= 0; n--)
        {
            var pen = left;
            for (var i = 0; i < text.Length; i++)
            {
                if (text[i] == ' ')
                {
                    pen += 5 * scale;
                    continue;
                }
                var glyph = _art.Type(text[i], bold);
                var shift = move?.Invoke(i) ?? Vector2.zero;
                if (!float.IsNaN(shift.x)) Letter(glyph, pen + shift.x, y + shift.y, scale, n, n == 0 ? ink : rims[n - 1]);
                pen += glyph.Advance * scale;
            }
        }
    }

    void Letter(Glyph glyph, float x, float y, int scale, int grow, char c)
    {
        var (left, top) = (Snap(x), Snap(y));
        for (var v = 0; v < 12; v++)
            for (var u = 0; u < 12; u++)
                if (glyph[u, v])
                    for (var j = -grow; j < scale + grow; j++)
                        Row(left + u * scale - grow, left + (u + 1) * scale + grow, top + v * scale + j, c);
    }
}

} // namespace Bloom
