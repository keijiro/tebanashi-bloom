using System;
using System.Collections.Generic;
using System.Globalization;
using UnityEngine;

namespace Bloom {

// One drawing on the dot grid. A dot holds the color key typed in the text
// file, or zero where it is clear. Digits and H are left to a Costume.
sealed class Cel
{
    public readonly int Width, Height, PivotX, PivotY;
    public readonly byte[] Dots;

    public Cel(List<string> rows, int pivotX, int pivotY)
    {
        Height = rows.Count;
        foreach (var row in rows) Width = Math.Max(Width, row.Length);
        (PivotX, PivotY) = (pivotX, pivotY);
        Dots = new byte[Width * Height];
        for (var y = 0; y < Height; y++)
            for (var x = 0; x < rows[y].Length; x++)
                if (rows[y][x] != '.') Dots[y * Width + x] = (byte)rows[y][x];
    }
}

// Replaces some color keys with others: the slots of a character's clothes,
// a room after dark, or a plain silhouette.
sealed class Costume
{
    readonly byte[] _dye = new byte[128];

    public byte this[byte key] => _dye[key];

    public Costume(string keys, string inks)
    {
        for (var i = 0; i < _dye.Length; i++) _dye[i] = (byte)i;
        for (var i = 0; i < keys.Length; i++) _dye[keys[i]] = (byte)inks[i];
    }

    public Costume(char flat)
    {
        for (var i = 1; i < _dye.Length; i++) _dye[i] = (byte)flat;
    }
}

readonly struct Glyph
{
    public readonly int Advance;
    readonly ushort[] _rows;

    public Glyph(int advance, string bits)
    {
        Advance = advance;
        _rows = new ushort[12];
        for (var i = 0; i < 12; i++)
            _rows[i] = ushort.Parse(bits.AsSpan(i * 3, 3), NumberStyles.HexNumber);
    }

    public bool this[int x, int y] => (_rows[y] >> 11 - x & 1) != 0;
}

// Everything that was drawn by hand: colors, cels and type.
sealed class Artwork
{
    public readonly Color32[] Colors = new Color32[128];

    readonly Dictionary<string, Cel> _cels = new();
    readonly Dictionary<string, Costume> _costumes = new();
    readonly Dictionary<(bool, char), Glyph> _glyphs = new();

    public Cel this[string name]
      => _cels.TryGetValue(name, out var cel) ? cel : throw new KeyNotFoundException($"No cel named {name}");

    public Costume Dress(string name) => _costumes[name];

    public Glyph Type(char c, bool bold)
      => _glyphs.TryGetValue((bold, c), out var glyph) ? glyph
         : throw new KeyNotFoundException($"No glyph for {c}. Run Tools/typeset.py");

    public Artwork(string palette, string costumes, IEnumerable<string> cels, string glyphs)
    {
        foreach (var line in Lines(palette))
        {
            var rgb = int.Parse(line.AsSpan(2, 6), NumberStyles.HexNumber);
            Colors[line[0]] = new Color32((byte)(rgb >> 16), (byte)(rgb >> 8), (byte)rgb, 255);
        }

        foreach (var line in Lines(costumes))
        {
            var f = line.Split(' ');
            _costumes[f[0]] = new Costume(f[1], f[2]);
        }

        foreach (var sheet in cels) Cut(sheet);

        foreach (var line in Lines(glyphs))
        {
            var f = line.Split(' ');
            _glyphs[(f[0] == "bold", f[1][0])] = new Glyph(int.Parse(f[2]), f[3]);
        }
    }

    void Cut(string sheet)
    {
        string[] title = null;
        var rows = new List<string>();

        void Keep()
        {
            if (title != null) _cels[title[0]] = new Cel(rows, int.Parse(title[1]), int.Parse(title[2]));
            rows.Clear();
        }

        foreach (var line in Lines(sheet))
        {
            if (line[0] != '[') rows.Add(line);
            else
            {
                Keep();
                title = line.Trim('[', ']').Split(' ');
            }
        }
        Keep();
    }

    static IEnumerable<string> Lines(string text)
    {
        foreach (var line in text.Split('\n'))
        {
            var trimmed = line.TrimEnd();
            if (trimmed.Length > 0 && trimmed[0] != '#') yield return trimmed;
        }
    }
}

} // namespace Bloom
