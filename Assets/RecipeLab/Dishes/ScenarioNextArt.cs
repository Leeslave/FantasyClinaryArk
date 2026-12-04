using UnityEngine;
using static FantasyClinaryArk.Px;

namespace FantasyClinaryArk
{
    /// <summary>Ingredient PNGs only. The existing games still own amounts, positions and cooking state.</summary>
    internal static class ScenarioNextArt
    {
        internal static string Recipe(PixelCanvas a) => a.SpriteFilter?.Target is ScenarioStageSkin skin ? skin.Recipe : null;
        internal static bool Is(PixelCanvas a, string id) => Recipe(a) == id;

        private static Color32 Pixel(string key, float u, float v) => ScenarioCookingSprites.Sample(ScenarioCookingSprites.Trim(key), u, v);

        private static Color32 Transition(string raw, string done, float cook, float u, float v)
        {
            var a = Pixel(raw, u, v); var b = Pixel(done, u, v);
            // A hard alpha silhouette avoids semi-transparent halos during state transitions.
            if (a.a == 0) return b.a > 0 && cook > .5f ? b : a;
            if (b.a == 0) return a;
            return Color32.Lerp(a, b, Mathf.Clamp01(cook));
        }

        internal static void Piece(PixelCanvas a, string raw, string done, float cook, float cx, float cy,
            float width, float height, float alpha = 1, float angle = 0, Color32? tint = null, float tintAmount = 0)
        {
            int w = Mathf.Max(2, Mathf.RoundToInt(width)), h = Mathf.Max(2, Mathf.RoundToInt(height));
            float cs = Mathf.Cos(angle), sn = Mathf.Sin(angle);
            int extent = Mathf.CeilToInt(Mathf.Max(w, h) * .75f + 1);
            for (int dy = -extent; dy <= extent; dy++) for (int dx = -extent; dx <= extent; dx++)
            {
                float u = (dx * cs + dy * sn) / w + .5f, v = (-dx * sn + dy * cs) / h + .5f;
                if (u < 0 || u >= 1 || v < 0 || v >= 1) continue;
                var c = Transition(raw, done ?? raw, cook, u, v);
                if (c.a == 0) continue;
                if (tint.HasValue) c = Mix(c, tint.Value, tintAmount);
                a.Blend(Mathf.RoundToInt(cx) + dx, Mathf.RoundToInt(cy) + dy, c, alpha);
            }
        }

        internal static Color32 Grain(PixelCanvas a, Color32 original, float u, float v, bool crust)
        {
            if (!Is(a, "A06")) return original;
            var c = Pixel(crust ? "A06/08_pancake_texture" : "A06/07_batter_texture", u, v);
            if (c.a == 0) return original;
            float shade = Mathf.Clamp((c.r * .3f + c.g * .59f + c.b * .11f) / (crust ? 132 : 141), .78f, 1.2f);
            return new Color32((byte)Mathf.Min(255, original.r * shade), (byte)Mathf.Min(255, original.g * shade), (byte)Mathf.Min(255, original.b * shade), original.a);
        }

        internal static Color32 Pork(PixelCanvas a, Color32 original, float u, float v, PorkLook l, bool skinUp)
        {
            if (!Is(a, "A07")) return original;
            var c = Transition("A07/01_pork_raw", "A07/02_pork_blanched", l.Blanch, u, v);
            var seared = Pixel(skinUp ? "A07/03_pork_seared_up" : "A07/04_pork_seared_down", u, v);
            var braised = Pixel(skinUp ? "A07/05_pork_braised_up" : "A07/06_pork_braised_down", u, v);
            if (seared.a > 0) c = Color32.Lerp(c, seared, Mathf.Clamp01(Mathf.Max(l.SkinSear, l.SideSear)));
            if (braised.a > 0) c = Color32.Lerp(c, braised, Mathf.Clamp01((l.BraiseSkin + l.BraiseMeat) * .5f));
            if (c.a == 0) return original;
            c = Mix(original, c, .75f);
            c = Mix(c, Hex("#25120c"), Mathf.Clamp01(l.Char) * .8f + Mathf.Clamp01(Mathf.Max(l.SkinSear, l.SideSear) - 1) * .2f);
            return c;
        }

        internal static bool Zucchini(PixelCanvas a, float x, float y, float r, float cook, Color32 broth, int seed)
        {
            string id = Recipe(a); if (id != "A08" && id != "A09") return false;
            string raw = id == "A08" ? "03_zucchini_raw" : "01_zucchini_raw";
            string done = id == "A08" ? "04_zucchini_cooked" : "02_zucchini_cooked";
            Piece(a, id + "/" + raw, id + "/" + done, cook, x, y, r * 2, r * 1.3f, 1,
                (Hash(seed, 3) - .5f) * 2, broth, .08f * Mathf.Clamp01(cook)); return true;
        }

        internal static bool Onion(PixelCanvas a, float x, float y, float cook, Color32 broth, int seed)
        {
            string id = Recipe(a); if (id != "A08" && id != "A09") return false;
            string raw = id == "A08" ? "06_onion" : "03_onion_raw";
            string done = id == "A08" ? raw : "04_onion_cooked";
            Piece(a, id + "/" + raw, id + "/" + done, cook, x + 2, y + 1, 7, 5, .95f - Mathf.Clamp01(cook) * .2f,
                (Hash(seed, 9) - .5f) * .7f, broth, .18f * Mathf.Clamp01(cook)); return true;
        }

        internal static bool Tofu(PixelCanvas a, float x, float y, Color32 broth, int seed)
        {
            string id = Recipe(a); if (id != "A08" && id != "A09") return false;
            Piece(a, id + "/05_tofu", null, 0, x + 3, y + 3, 9, 8, 1, 0, broth, .08f); return true;
        }

        internal static bool Potato(PixelCanvas a, float x, float y, float cook, Color32 broth)
        {
            if (!Is(a, "A09")) return false;
            Piece(a, "A09/06_potato_raw", "A09/07_potato_cooked", cook, x, y, 8, 7, 1, 0, broth, .1f); return true;
        }
    }
}
