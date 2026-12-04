using System;
using System.Collections.Generic;
using UnityEngine;
using static FantasyClinaryArk.Px;

namespace FantasyClinaryArk
{
    /// <summary>A03 ingredient sprites, shared between preparation, transfer and the pot.</summary>
    internal static class GangZucchiniArt
    {
        internal const int OnionPieces = 26, ZucchiniPieces = 24;
        private static readonly Dictionary<string, PixelSprite> Cache = new Dictionary<string, PixelSprite>();
        internal static PixelSprite Shape(string name, int w, int h)
        {
            string id = name + ":" + w + ":" + h;
            if (Cache.TryGetValue(id, out var result)) return result;
            // Thin food boundaries use flesh/skin, not two heavy outer outline rows.
            // This crop is the interior of the dedicated generated stick, never another food's texture.
            var s = name == "06_zucchini_stick"
                ? ScenarioCookingSprites.Crop("A03Fix/06_zucchini_stick", 12, 30, 39, 4)
                : ScenarioCookingSprites.Trim("A03Fix/" + name);
            result = new PixelSprite(w, h);
            for (int y = 0; y < h; y++) for (int x = 0; x < w; x++)
                result.Px[y * w + x] = ScenarioCookingSprites.Sample(s, (x + .5f) / w, (y + .5f) / h);
            Cache[id] = result; return result;
        }

        internal static PixelSprite HalfRemainder(int h)
        {
            string id = "half-remainder:" + h;
            if (Cache.TryGetValue(id, out var result)) return result;
            var full = Shape("04_zucchini_half_down", 53, 28);
            result = new PixelSprite(53, h);
            for (int y = 0; y < Math.Min(h, full.H); y++) Array.Copy(full.Px, y * full.W, result.Px, y * result.W, full.W);
            Cache[id] = result; return result;
        }

        internal static void Cube(PixelCanvas a, float x, float y, int seed, float scale = 1, Color32? tint = null)
        {
            var s = Shape("07_zucchini_dice", 5, 4);
            if (tint.HasValue)
            {
                // The PNG provides flesh/skin; the live cooking state still supplies its cooked/coated colour.
                for (int j = 0; j < s.H; j++) for (int i = 0; i < s.W; i++)
                {
                    var c = s.Px[j * s.W + i]; if (c.a == 0) continue;
                    a.FillRect(Mathf.Round(x + i * scale), Mathf.Round(y + j * scale), Mathf.Max(1, scale), Mathf.Max(1, scale), Mix(c, tint.Value, .3f));
                }
            }
            else a.BlitScaled(s, Mathf.Round(x), Mathf.Round(y), 5 * scale, 4 * scale);
        }

        internal static void Heap(PixelCanvas a, float cx, float cy, int count, float scale = 1, int start = 0)
        {
            for (int i = 0; i < count; i++)
            {
                int j = i + start;
                Cube(a, cx + ((j % 6 - 2.5f) * 4 + j / 6 % 2) * scale,
                    cy - (j / 6 * 3 + j % 2) * scale, j, scale);
            }
        }

        internal static Color32 PotSurface(PixelCanvas a, Color32 original, float u, float v)
        {
            if (!ScenarioNextArt.Is(a, "A03")) return original;
            var s = ScenarioCookingSprites.Trim("A03Fix/08_pot_empty");
            var c = ScenarioCookingSprites.Sample(s, u, v);
            return c.a > 0 ? Mix(original, c, .65f) : original;
        }
    }
}
