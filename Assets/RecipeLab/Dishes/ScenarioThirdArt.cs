using UnityEngine;
using static FantasyClinaryArk.Px;

namespace FantasyClinaryArk
{
    /// <summary>A11-A15 ingredient images; existing courses own every amount and state transition.</summary>
    internal static class ScenarioThirdArt
    {
        internal static bool Is(PixelCanvas a, string id) => ScenarioNextArt.Is(a, id);
        private static Color32 Pixel(string key, float u, float v) => ScenarioCookingSprites.Sample(ScenarioCookingSprites.Trim(key), u, v);

        // Texture does not fill a hole, alter a cut boundary, change the sauce ratio, or repair burning.
        internal static Color32 Grain(PixelCanvas a, Color32 original, string id, string key, float u, float v)
        {
            if (!Is(a, id)) return original;
            var c = Pixel(id + "/" + key, u, v); if (c.a == 0) return original;
            float shade = Mathf.Clamp((c.r * .3f + c.g * .59f + c.b * .11f) / 150, .82f, 1.16f);
            return new Color32((byte)Mathf.Min(255, original.r * shade), (byte)Mathf.Min(255, original.g * shade), (byte)Mathf.Min(255, original.b * shade), original.a);
        }

        internal static bool Tofu(PixelCanvas a, float x, float y, float soak, float broken, int seed, float alpha)
        {
            if (!Is(a, "A11")) return false;
            bool chipped = Hash(seed, 31) < broken;
            string raw = chipped ? "A11/03_tofu_broken" : "A11/01_tofu_plain";
            string done = chipped ? raw : "A11/02_tofu_soaked";
            ScenarioNextArt.Piece(a, raw, done, soak, x + 3, y + 3, 9, 8, alpha); return true;
        }

        internal static bool Mince(PixelCanvas a, Vector2 p, Color32 color, float cook, int seed)
        {
            if (!Is(a, "A11")) return false;
            // Each sprite stays one tiny crumb at its original position, never an extra meatball.
            ScenarioNextArt.Piece(a, "A11/04_pork_raw", "A11/05_pork_cooked", cook, p.x + 1, p.y + 1,
                3 + (Hash(seed, 3) > .5f ? 1 : 0), 3, 1, (Hash(seed, 7) - .5f), color, .35f); return true;
        }

        internal static bool Wakame(PixelCanvas a, float x, float y, float len, float ang, float w, float open, float cook, float alpha)
        {
            if (!Is(a, "A12")) return false;
            string raw = open < .05f ? "A12/01_wakame_dry" : "A12/02_wakame_soaked";
            string done = open < .05f ? raw : "A12/03_wakame_cooked";
            ScenarioNextArt.Piece(a, raw, done, cook, x + Mathf.Cos(ang) * len * .5f, y + Mathf.Sin(ang) * len * .3f,
                len, Mathf.Max(2, w * 2.2f), alpha, Mathf.Atan2(Mathf.Sin(ang) * .6f, Mathf.Cos(ang))); return true;
        }

        internal static bool Clump(PixelCanvas a, float x, float y, float r)
        {
            if (!Is(a, "A12")) return false;
            ScenarioNextArt.Piece(a, "A12/04_wakame_squeezed", null, 0, x, y, r * 2, r * 1.6f); return true;
        }

        internal static Color32 Pork(PixelCanvas a, Color32 original, float u, float v, PorkLook look)
        {
            if (!Is(a, "A13")) return original;
            var raw = Pixel("A13/01_pork_raw", u, v); var done = Pixel("A13/02_pork_cooked", u, v);
            var c = raw.a > 0 && done.a > 0 ? Color32.Lerp(raw, done, Mathf.Clamp01(look.Blanch)) : raw.a > 0 ? raw : done;
            return c.a > 0 ? Color32.Lerp(original, c, .7f) : original;
        }

        internal static bool Slice(PixelCanvas a, float x, float y, PorkLook look, int seed, float scale)
        {
            if (!Is(a, "A13")) return false;
            ScenarioNextArt.Piece(a, "A13/03_slice_raw", "A13/04_slice_cooked", look.Blanch, x, y, 18 * scale, 11 * scale); return true;
        }

        internal static bool Onion(PixelCanvas a, float x, float y, float r, float cook)
        {
            if (!Is(a, "A13")) return false;
            ScenarioNextArt.Piece(a, "A13/05_onion_raw", "A13/06_onion_cooked", cook, x, y, r * 2, r * 1.5f); return true;
        }

        internal static bool Garlic(PixelCanvas a, float x, float y)
        {
            string id = ScenarioNextArt.Recipe(a); if (id != "A11" && id != "A13") return false;
            ScenarioNextArt.Piece(a, id + (id == "A11" ? "/06_garlic" : "/07_garlic"), null, 0, x + 2, y + 1, 7, 5); return true;
        }

        internal static bool Broccoli(PixelCanvas a, float x, float y, float scale, float sauce, Color32 tint)
        {
            if (!Is(a, "A14")) return false;
            ScenarioNextArt.Piece(a, "A14/01_broccoli", null, 0, x, y - scale, 12 * scale, 10 * scale, 1, 0, tint, sauce * .3f); return true;
        }

        internal static bool Olive(PixelCanvas a, float x, float y, float scale)
        {
            if (!Is(a, "A14")) return false;
            ScenarioNextArt.Piece(a, "A14/02_olive", null, 0, x, y, 6 * scale, 5 * scale); return true;
        }

        internal static bool Cheese(PixelCanvas a, float x, float y, float melt, float toast, int seed)
        {
            if (!Is(a, "A14")) return false;
            string key = melt < .5f ? "04_cheese_flake" : Hash(seed, 89) < Mathf.Clamp01(toast) ? "06_cheese_toasted" : "05_cheese_melted";
            float size = melt < .5f ? 3 : (1.6f + melt * 1.4f) * 2;
            ScenarioNextArt.Piece(a, "A14/" + key, null, 0, x, y, size, Mathf.Max(2, size * .55f)); return true;
        }

        internal static bool Cucumber(PixelCanvas a, float x0, float x1, float cy, float r, float cut)
        {
            if (!Is(a, "A15")) return false;
            float end = x1 - (x1 - x0) * Mathf.Clamp01(cut);
            // Sample on the complete cucumber's coordinate system, then clip the consumed end.
            // Never squeeze a shorter cucumber into the remaining length.
            for (int y = Mathf.FloorToInt(cy - r); y <= cy + r; y++)
            for (int x = Mathf.CeilToInt(x0); x < end; x++)
            {
                float u = (x + .5f - x0) / Mathf.Max(1, x1 - x0), v = (y + .5f - cy + r) / (r * 2);
                if (v < 0 || v >= 1) continue;
                var c = Pixel("A15/01_cucumber_whole", u, v);
                if (c.a == 0) continue;
                if (cut > 0 && x + 2 > end)
                {
                    var flesh = Pixel("A15/02_cucumber_half", .5f, v);
                    if (flesh.a > 0) c = flesh;
                }
                a.Blend(x, y, c);
            }
            return true;
        }
    }
}
