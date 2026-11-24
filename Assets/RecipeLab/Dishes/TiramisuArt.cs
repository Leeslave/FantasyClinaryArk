using UnityEngine;
using static FantasyClinaryArk.Px;

namespace FantasyClinaryArk
{
    /// <summary>What is in the tiramisu dish at the moment.</summary>
    internal struct TiraLook
    {
        public int Fingers;       // ladyfingers laid (0-6)
        public float[] Soak;      // coffee each one took up, 0 dry … .55 just right … 1 falling apart
        public float Cream;       // cream fill, 1 = full to the rim
        public float Smooth;      // how well the cream was mixed: < .7 lumpy, > 1.25 split and grainy
        public float Wave;        // fresh spoonfuls not yet settled
        public float Set;         // firmness after the fridge
        public float Cocoa;       // cocoa coverage
    }

    /// <summary>
    /// B08 티라미수 drawn as a glass dish seen from the side so the layers show — coffee-soaked ladyfingers,
    /// the mascarpone cream and the cocoa on top — plus the ladyfinger, the mascarpone tub, the coffee stick
    /// (plain, no brand), the coffee dish and the sieve.
    /// </summary>
    internal static class TiramisuArt
    {
        private static readonly Color32 Out = KitchenArt.Out;
        public static readonly Color32 CreamC = Hex("#f8efd6"), CoffeeC = Hex("#3a2010"), CocoaC = Hex("#4e2c18");
        private static readonly Color32 Dry = Hex("#f0d49a"), DryCrust = Hex("#e2b268"), Soaked = Hex("#5e3418");
        private static readonly Color32 Glass = Hex("#cfe6ee");

        public static Color32 Shade(Color32 c, float light, int x, int y) => DongpoArt.Shade(c, light, x, y);

        private static Color32 Finger(float soak, float t, int x, int y)
        {
            // t: 0 bottom … 1 top of the finger; coffee climbs from the bottom as it soaks.
            float wet = Mathf.Clamp01((soak * 1.7f - t * .9f) * 1.6f);
            Color32 c = Mix(t > .85f ? DryCrust : Dry, Soaked, wet * .85f);
            if (Hash(x * 5, y * 3) < .14f)
                c = Mix(c, Hex("#000000"), .12f);  // the sponge's open crumb
            return c;
        }

        /// <summary>
        /// The glass dish from the side with its layers. <paramref name="x0"/>,<paramref name="y0"/> is the top
        /// left of the glass, <paramref name="w"/> × <paramref name="h"/> its outside.
        /// </summary>
        public static void Dish(PixelCanvas a, float x0, float y0, float w, float h, TiraLook l, float time)
        {
            int ix0 = Mathf.RoundToInt(x0 + 3), ix1 = Mathf.RoundToInt(x0 + w - 4), bottom = Mathf.RoundToInt(y0 + h - 5), top = Mathf.RoundToInt(y0 + 2);
            float iw = ix1 - ix0 + 1, fh = Mathf.Round((bottom - top) * .4f), each = iw / 6f;
            a.Ellipse(x0 + w / 2 + 3, y0 + h + 1, w * .52f, 4, Rgba(0, 0, 0, .3f));
            // Back wall of the glass.
            a.FillRect(ix0, top, iw, bottom - top + 1, Mix(Glass, Hex("#3a4a50"), .55f), .55f);

            // Ladyfingers side by side, seen end on: rounded slabs.
            for (int i = 0; i < l.Fingers && i < 6; i++)
            {
                float soak = l.Soak != null && i < l.Soak.Length ? l.Soak[i] : .55f;
                float fx0 = ix0 + i * each + .5f, fx1 = fx0 + each - 1.5f;
                float sag = Mathf.Clamp01(soak - .8f) * 6;  // over-soaked fingers slump
                for (int y = Mathf.RoundToInt(bottom - fh + sag); y <= bottom; y++)
                for (int x = Mathf.RoundToInt(fx0); x <= fx1; x++)
                {
                    float u = (x - fx0) / (fx1 - fx0) * 2 - 1, t = (bottom - y) / (fh - sag);
                    if (t > 1 - Mathf.Max(0, Mathf.Abs(u) - .55f) * .9f)
                        continue;
                    float light = .62f - u * .1f + t * .1f;
                    a.Blend(x, y, Shade(Finger(soak, t, x, y), light, x, y));
                }
            }

            // Cream: fills the dish from the bottom, seeping between the fingers, a soft wavy top.
            if (l.Cream > 0)
            {
                float creamTop = bottom - (l.Fingers > 0 ? fh - 2 : 0) - (bottom - top - fh) * Mathf.Min(1.04f, l.Cream);
                bool spill = l.Cream > 1.04f;
                for (int x = ix0; x <= ix1; x++)
                {
                    float wave = Mathf.Sin(x * .35f + l.Wave * 3) * 2.2f * l.Wave + Mathf.Sin(x * .13f) * .8f * l.Wave;
                    int surf = Mathf.RoundToInt(creamTop + wave);
                    for (int y = Mathf.Max(top - (spill ? 2 : 0), surf); y <= bottom; y++)
                    {
                        // Cream fills every gap around the fingers: between them and over their rounded shoulders.
                        int fi = Mathf.FloorToInt((x - ix0) / each);
                        bool underFinger = false;
                        if (fi < l.Fingers && fi < 6)
                        {
                            float fsoak = l.Soak != null && fi < l.Soak.Length ? l.Soak[fi] : .55f;
                            float fx0 = ix0 + fi * each + .5f, fx1 = fx0 + each - 1.5f, fsag = Mathf.Clamp01(fsoak - .8f) * 6;
                            if (x >= Mathf.RoundToInt(fx0) && x <= fx1)
                            {
                                float u = (x - fx0) / (fx1 - fx0) * 2 - 1;
                                underFinger = y >= bottom - (fh - fsag) * (1 - Mathf.Max(0, Mathf.Abs(u) - .55f) * .9f);
                            }
                        }
                        if (underFinger)
                            continue;
                        float light = .8f - (y - surf) * .004f + (y == surf ? .1f : 0) - (x - ix0) / iw * .08f;
                        Color32 c = CreamC;
                        if (l.Smooth < .7f && Vn(x / 2f, y / 2f) > .65f)
                            light -= .1f;  // lumps of mascarpone
                        if (l.Smooth > 1.25f && Hash(x * 3, y * 7) < .2f)
                            c = Mix(c, Hex("#e8d8a8"), .6f);  // split, grainy
                        if (l.Set > .5f && y == surf)
                            light -= .06f * l.Set;  // a matt, set surface
                        a.Blend(x, y, Shade(c, light, x, y));
                    }

                    // Cocoa on top: a dark band with a few loose specks above.
                    if (l.Cocoa > 0)
                    {
                        int band = Mathf.RoundToInt(Mathf.Clamp(l.Cocoa * 4, 1, 6));
                        bool gap = l.Cocoa < .85f && Vn(x / 2.5f, 3) > .35f + l.Cocoa * .6f;
                        if (!gap)
                            for (int y = surf - 1; y < surf + band; y++)
                                a.Blend(x, y, Shade(Mix(CocoaC, Hex("#8a5a38"), Hash(x * 3, y * 5) * .5f), .56f + (y == surf - 1 ? .1f : 0), x, y));
                        if (Hash(x, 77) < .4f * Mathf.Min(1, l.Cocoa))
                            a.Blend(x, surf - 2, CocoaC);
                    }
                }
            }

            // Front glass: tint, highlights, rim and the thick base.
            for (int y = top; y <= bottom; y++)
            {
                a.FillRect(ix0 + 3, y, 2, 1, Color.white, .35f);
                a.FillRect(ix0 + 7, y, 1, 1, Color.white, .18f);
                a.FillRect(ix1 - 4, y, 1, 1, Color.white, .2f);
            }

            for (int y = Mathf.RoundToInt(y0); y < y0 + h; y++)
            for (int x = Mathf.RoundToInt(x0); x < x0 + w; x++)
            {
                bool wall = x < ix0 || x > ix1 || y > bottom || y < top;
                if (!wall)
                    continue;
                bool edge = x == Mathf.RoundToInt(x0) || x >= x0 + w - 1 || y >= y0 + h - 1;
                if (edge)
                {
                    a.Blend(x, y, Out);
                    continue;
                }

                float light = .7f - (x - x0) / w * .3f + (y < top + 1 ? .2f : 0);
                a.Blend(x, y, Mix(Glass, Color.white, light - .4f), .75f);
            }
        }

        // ------------------------------------------------------------------ props

        private static PixelSprite ladyfinger, tub, stick, sieve, mug;

        /// <summary>One ladyfinger seen from above, 30 × 10, its end darkening with coffee as it soaks.</summary>
        public static void Ladyfinger(PixelCanvas a, float cx, float cy, float soak, float dip)
        {
            ladyfinger ??= Make(30, 10, (x, y) =>
            {
                float X = x + .5f - 15, Y = y + .5f - 5;
                float w = 4.4f - Mathf.Max(0, Mathf.Abs(X) - 10) * .7f + (Mathf.Abs(X) < 3 ? -.4f : 0);
                if (Mathf.Abs(Y) > w)
                    return None;
                float l = .75f - Y / 5f * .25f;
                Color32 c = Sh(Ramp("#c48a40", "#e2b268", "#f0d49a", "#fbecc8"), l, x, y);
                if (Hash(x * 3, y * 5) < .12f)
                    c = Hex("#fffaf0");  // sugar crust
                return c;
            }, Out);
            a.Blit(ladyfinger, Mathf.Round(cx - 15), Mathf.Round(cy - 5));
            // The dipped end takes on coffee.
            if (soak > 0)
                for (int y = 1; y < 9; y++)
                for (int x = 1; x < 29; x++)
                {
                    float reach = soak * 30;
                    if (x < reach && ladyfinger.Px[y * 30 + x].a > 0 && !ladyfinger.Px[y * 30 + x].Equals(Out))
                        a.Blend(Mathf.RoundToInt(cx - 15 + x), Mathf.RoundToInt(cy - 5 + y), Soaked, Mathf.Clamp01((reach - x) / 8f) * .75f);
                }
        }

        /// <summary>A plain tub of 마스카포네: white with a pale blue band, lid off.</summary>
        public static PixelSprite Tub => tub ??= Make(40, 30, (x, y) =>
        {
            float X = x + .5f - 20, u = x / 40f;
            if (y < 8)
            {
                float e = Sq(X / 19.5f) + Sq((y + .5f - 4) / 4);
                if (e > 1)
                    return None;
                return e < .6f ? Sh(Ramp("#e8e0cc", "#f6f0e2", "#fffaf0"), .8f - Y(y) * .2f, x, y) : Sh(Ramp("#c8c8d0", "#e8e8f0", "#ffffff"), .9f - u * .3f, x, y);
            }

            float hw = 19.5f - (y - 8) * .12f;
            if (Mathf.Abs(X) > hw)
                return None;
            if (y > 14 && y < 22)
                return Sh(Ramp("#5a7ab0", "#8aa6d8", "#b8ceee"), .9f - u * .6f, x, y);
            return Sh(Ramp("#c8c8d0", "#e8e8f0", "#ffffff"), .95f - u * .5f, x, y);
        }, Out);

        private static float Y(int y) => y / 8f;

        /// <summary>A plain stick of instant coffee: dark brown foil, torn at the top.</summary>
        public static PixelSprite Stick => stick ??= Make(7, 34, (x, y) =>
        {
            if (y < 2 && x % 2 == 0)
                return None;
            float u = x / 7f;
            return y > 12 && y < 16 ? Sh(Ramp("#b88a4a", "#d8aa6a"), .8f - u * .5f, x, y) : Sh(Ramp("#1a0e08", "#2e1a10", "#4a2c1a", "#6a4430"), .85f - u * .7f, x, y);
        }, Out);

        /// <summary>A fine mesh sieve seen from the side, handle to the right.</summary>
        public static PixelSprite Sieve => sieve ??= Make(56, 20, (x, y) =>
        {
            if (x > 38)
                return y >= 3 && y <= 5 ? Sh(KitchenArt.Steel, .8f - (y - 3) * .2f, x, y) : None;
            float X = x + .5f - 19, Y = y + .5f - 3;
            if (y < 2)
                return Mathf.Abs(X) <= 18.5f ? Sh(KitchenArt.Steel, .9f, x, y) : None;
            if (Sq(X / 18) + Sq(Y / 16) > 1 || Y < 0)
                return None;
            bool rim = Sq(X / 18) + Sq(Y / 16) > .86f;
            if (rim)
                return Sh(KitchenArt.Steel, .55f, x, y);
            return (x + y) % 2 == 0 ? Hex("#8a8c96") : Hex("#c8cad2");
        }, Out);

        /// <summary>A plain white mug of warm water.</summary>
        public static PixelSprite Mug => mug ??= Make(24, 22, (x, y) =>
        {
            if (x > 18)
                return y > 6 && y < 16 && (x == 19 || x == 22 || y == 7 || y == 15) ? Sh(Ramp("#c8c4bc", "#f0ece4"), .7f, x, y) : None;
            float u = x / 19f;
            if (y < 3)
                return Sh(Ramp("#5a8aa0", "#8abcd0", "#bce0ee"), .8f, x, y);
            return Sh(Ramp("#c8c4bc", "#e2ded6", "#f4f2ec", "#ffffff"), .95f - u * .5f, x, y);
        }, Out);

        /// <summary>The shallow dish of coffee the fingers are dipped in, seen from the front and above.</summary>
        public static void CoffeeDish(PixelCanvas a, float cx, float cy, float level, float strength, float time)
        {
            a.Ellipse(cx + 2, cy + 8, 40, 9, Rgba(0, 0, 0, .3f));
            a.Ellipse(cx, cy + 5, 40, 12, Out);
            a.Ellipse(cx, cy + 4, 39, 11, Sh(KitchenArt.Steel, .9f, 0, 0));
            a.Ellipse(cx, cy + 4, 39, 7, Sh(Ramp("#d8d4cc", "#f2f0ea"), .6f, 0, 0));
            a.Ellipse(cx, cy, 38, 10, Out);
            a.Ellipse(cx, cy, 37, 9.4f, Hex("#f6f4ee"));
            a.Ellipse(cx, cy + .5f, 34, 8, Hex("#d8d4cc"));
            if (level > 0)
            {
                Color32 coffee = Mix(Hex("#8a6040"), CoffeeC, Mathf.Clamp01(strength));
                float r = 18 + 15 * Mathf.Clamp01(level);
                a.Ellipse(cx, cy + 1, r, r * .23f, coffee);
                a.Ellipse(cx - 6, cy - .5f, r * .4f, 1.4f, Mix(coffee, Hex("#c89a68"), .4f));
                if (Mathf.Sin(time * 2) > .6f)
                    a.FillRect(cx + 8, cy, 3, 1, Hex("#c89a68"));
            }
        }
    }
}
