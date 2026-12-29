using System;
using UnityEngine;
using UnityEngine.Rendering;

namespace Bloom {

// Looks up the inks of a sheet and holds the result as a texture. Clear dots
// stay clear.
sealed class Slide : IDisposable
{
    public Texture2D Texture { get; }

    readonly Artwork _art;
    readonly Color32[] _pixels;

    public Slide(Artwork art, int width = Canvas.FrameWidth, int height = Canvas.FrameHeight)
    {
        _art = art;
        _pixels = new Color32[width * height];
        Texture = new Texture2D(width, height, TextureFormat.RGBA32, false)
        {
            hideFlags = HideFlags.HideAndDontSave,
            filterMode = FilterMode.Point,
            wrapMode = TextureWrapMode.Clamp
        };
    }

    public void Dispose() => CoreUtils.Destroy(Texture);

    // Textures count their rows from the bottom.
    public Texture2D Develop(Canvas sheet)
    {
        var (w, h) = (sheet.Width, sheet.Height);
        for (var y = 0; y < h; y++)
            for (var x = 0; x < w; x++)
                _pixels[(h - 1 - y) * w + x] = _art.Colors[sheet.Dots[y * w + x]];
        Texture.SetPixels32(_pixels);
        Texture.Apply(false);
        return Texture;
    }
}

} // namespace Bloom
