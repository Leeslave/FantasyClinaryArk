using System;
using System.Collections.Generic;
using UnityEngine;

namespace FantasyClinaryArk
{
    /// <summary>Scenario ingredient PNGs, sampled on the same 320x180 pixel grid as the cooking tools.</summary>
    internal static class VegetableSprites
    {
        private static readonly Dictionary<string, PixelSprite> Cache = new Dictionary<string, PixelSprite>();

        internal static PixelSprite Get(string name)
        {
            if (Cache.TryGetValue(name, out var sprite)) return sprite;
            var texture = Resources.Load<Texture2D>("Vegetables/" + name);
            if (texture == null) throw new InvalidOperationException("Missing cooking sprite: Vegetables/" + name);
            var pixels = texture.GetPixels32();
            sprite = new PixelSprite(texture.width, texture.height);
            for (int y = 0; y < sprite.H; y++)
                Array.Copy(pixels, (sprite.H - y - 1) * sprite.W, sprite.Px, y * sprite.W, sprite.W);
            Cache[name] = sprite;
            return sprite;
        }

        internal static void Draw(PixelCanvas a, string name, float cx, float cy, float scale = 1)
        {
            var s = Get(name);
            a.BlitScaled(s, cx - s.W * scale / 2, cy - s.H * scale / 2, s.W * scale, s.H * scale);
        }

        // Cutting removes the right edge; the remaining ingredient never compresses or changes pixel size.
        internal static void Clipped(PixelCanvas a, string name, float x, float cy, float right, int skipLeft = 0)
        {
            var s = Get(name);
            int x0 = Mathf.RoundToInt(x), y0 = Mathf.RoundToInt(cy - s.H / 2f);
            int end = Mathf.Clamp(Mathf.RoundToInt(right - x), 0, s.W);
            for (int y = 0; y < s.H; y++)
                for (int col = skipLeft; col < end; col++)
                    a.Blend(x0 + col, y0 + y, s.Px[y * s.W + col]);
        }
    }
}
