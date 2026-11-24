using UnityEngine;
using static FantasyClinaryArk.Px;

namespace FantasyClinaryArk
{
    /// <summary>How one slice of 육전 looks at a moment of the A21 course.</summary>
    internal struct BeefLook
    {
        public float Season;   // sugar · salt · pepper on the face
        public float Flour;    // flour dusting (1 = an even coat)
        public float Egg;      // egg wash over the flour
        public float Fry;      // browning of the face we see: .75-1 golden
    }

    /// <summary>
    /// A21 육전 drawn like the rest of the kitchen: thin slices of 홍두깨살, deep red with fine white grain, seasoned,
    /// floured, dipped in beaten egg and fried golden with lacy egg at the edges; the trays of flour and egg; the
    /// 참나물 with its three-part leaves; the red 무침 sauce and the bottles it is made from.
    /// </summary>
    internal static class YukjeonArt
    {
        private static readonly Color32 Out = KitchenArt.Out;
        public static readonly Color32 BeefC = Hex("#b43a3e"), Fat = Hex("#f0cfc4"), FlourC = Hex("#f1ece0"), EggC = Hex("#f2c43c"),
            Herb = Hex("#4f9a3a"), Stem = Hex("#8cc05a"), SauceC = Hex("#c83a22");

        public static Color32 Shade(Color32 c, float light, int x, int y) => DongpoArt.Shade(c, light, x, y);

        /// <summary>Egg-coated face as it fries: bright yellow → golden (.75-1) → brown → dark.</summary>
        public static Color32 FryColor(float f)
        {
            if (f < .45f)
                return Mix(EggC, Hex("#f2bc36"), f / .45f);
            if (f < 1)
                return Mix(Hex("#f2bc36"), Hex("#e6a232"), (f - .45f) / .55f);
            return Mix(Hex("#e6a232"), Hex("#6a3414"), Mathf.Clamp01((f - 1) / .7f));
        }

        // ------------------------------------------------------------------ one slice

        /// <summary>A thin slice of beef seen from above, a rough oval of <paramref name="w"/> × <paramref name="h"/>.</summary>
        public static void Slice(PixelCanvas a, float cx, float cy, float w, float h, BeefLook l, int seed)
        {
            float rx = w / 2, ry = h / 2;
            const float thick = 2;
            float frill = l.Egg > .3f && l.Fry > .1f ? .12f : 0;   // egg spreads into a lacy rim as it fries
            bool In(int x, int y, float grow)
            {
                float nx = (x + .5f - cx) / (rx + grow), ny = (y + .5f - cy) / (ry + grow);
                float wob = (Vn(x / 5f + seed, y / 4f) - .5f) * .22f + (frill > 0 ? (Hash(x + seed, y) - .5f) * frill : 0);
                return nx * nx + ny * ny <= 1 + wob;
            }

            for (int y = Mathf.FloorToInt(cy - ry - 3); y <= cy + ry + thick + 3; y++)
            for (int x = Mathf.FloorToInt(cx - rx - 3); x <= cx + rx + 3; x++)
            {
                bool top = In(x, y, 0);
                bool side = !top && In(x, y - (int)thick, 0) && y > cy;
                if (!top && !side)
                {
                    if (In(x, y, 1) || In(x, y - (int)thick, 1) && y > cy)
                        a.Blend(x, y, Out, l.Egg > .3f ? .55f : .85f);
                    continue;
                }

                float nx = (x + .5f - cx) / rx, ny = (y + .5f - cy) / ry;
                // Raw beef: deep red, a fine white grain running across, a darker edge.
                Color32 c = BeefC;
                float light = .62f - ny * .1f - nx * .05f;
                float grain = Mathf.Abs(Mathf.Sin((x * .35f + y * 1.1f + Vn(x / 6f + seed, y / 6f) * 6)));
                if (grain < .12f)
                    c = Mix(BeefC, Fat, .55f);
                if (side)
                    light = .4f;

                // Seasoning specks.
                if (l.Season > 0 && top)
                {
                    float hh = Hash(x * 13 + seed, y * 7);
                    if (hh < .03f * l.Season)
                        c = Hex("#1e1414");
                    else if (hh < .07f * l.Season)
                        c = Hex("#fbf6ec");
                }

                // Flour: a dry, pale dusting that hides the red.
                if (l.Flour > 0)
                {
                    float n = Vn(x / 2.5f + seed, y / 2f);
                    float cover = Mathf.Clamp01(l.Flour * 1.2f - (1 - n) * .5f);
                    c = Mix(c, Mix(FlourC, BeefC, .12f), cover * .9f);
                    light = Mathf.Lerp(light, .66f + (n - .5f) * .2f, cover);
                }

                // Egg: a glossy yellow coat, then golden as it fries.
                if (l.Egg > 0)
                {
                    float n = Vn(x / 4f + seed * 2, y / 3f);
                    float cover = Mathf.Clamp01(l.Egg * 1.3f - (1 - n) * .45f);
                    Color32 egg = l.Fry > 0 ? FryColor(l.Fry + (n - .5f) * .3f + (side ? .2f : 0)) : EggC;
                    c = Mix(c, egg, cover);
                    light = Mathf.Lerp(light, .74f + (n - .5f) * .16f - (side ? .16f : 0), cover);
                    if (l.Fry <= .3f && top && Mathf.Abs(Vn(x / 6f + 4, y / 2.5f) - .5f) < .03f)
                        light += .2f;   // wet shine
                    // 노릇한 patches where the egg touched the pan, and the paler lace at the rim.
                    if (l.Fry > .45f && top)
                    {
                        float spot = Vn(x / 2.6f + seed * 3, y / 2.2f);
                        if (spot > 1.05f - .35f * Mathf.Min(1.2f, l.Fry))
                            c = Mix(c, Hex("#b8661c"), Mathf.Clamp01((spot - .55f) * 2.2f) * .8f);
                    }
                }

                a.Blend(x, y, Shade(c, light, x, y));
            }
        }

        // ------------------------------------------------------------------ trays

        /// <summary>A small steel tray with flour or egg in it.</summary>
        public static void Tray(PixelCanvas a, float cx, float cy, float w, float h, float flour, float egg, float beaten, int yolks, float time)
        {
            EggplantArt.Tray(a, cx, cy, w, h);
            float iw = w - 10, ih = h - 8;
            if (flour > 0)
            {
                for (int y = 0; y < ih; y++)
                for (int x = 0; x < iw; x++)
                {
                    float n = Vn(x / 3f, y / 2f);
                    if (n > flour * 1.2f)
                        continue;
                    int px = Mathf.RoundToInt(cx - iw / 2 + x), py = Mathf.RoundToInt(cy - ih / 2 + y);
                    a.Blend(px, py, Shade(FlourC, .7f + (n - .5f) * .3f, px, py));
                }
            }

            if (egg > 0)
            {
                // Beaten egg is an even yellow; before that, clear whites with round yolks.
                float level = Mathf.Clamp01(egg);
                for (int y = 0; y < ih; y++)
                for (int x = 0; x < iw; x++)
                {
                    float u = (x - iw / 2) / (iw / 2), v = (y - ih / 2) / (ih / 2);
                    if (u * u * .6f + v * v > level * 1.2f + .2f)
                        continue;
                    int px = Mathf.RoundToInt(cx - iw / 2 + x), py = Mathf.RoundToInt(cy - ih / 2 + y);
                    Color32 c = Mix(Hex("#f2ecd0"), EggC, Mathf.Clamp01(beaten));
                    float light = .7f + (Mathf.Abs(Vn(px / 6f + time * .3f, py / 2f) - .5f) < .04f ? .18f : 0);
                    a.Blend(px, py, Shade(c, light, px, py), .85f + .15f * beaten);
                }

                if (beaten < .9f)
                    for (int i = 0; i < yolks; i++)
                    {
                        float yx = cx - iw / 3 + i * (iw / 1.5f) / Mathf.Max(1, yolks - 1) * (yolks > 1 ? 1 : 0), yy = cy + (i % 2 == 0 ? -3 : 3);
                        float r = 5 * (1 - beaten);
                        if (r > 1)
                        {
                            a.Ellipse(yx, yy, r, r * .8f, Hex("#e8a020"));
                            a.Ellipse(yx - 1, yy - 1, r * .4f, r * .3f, Hex("#ffd870"));
                        }
                    }
            }
        }

        // ------------------------------------------------------------------ 참나물

        /// <summary>
        /// A bunch of 참나물 lying across the board: thin pale-green stems, the three-part toothed leaves at the top
        /// end. <paramref name="cuts"/> splits it into lengths (cm from the stem end); <paramref name="sauce"/> reddens it.
        /// </summary>
        public static void Bunch(PixelCanvas a, float x0, float cy, float lengthPx, float ppcm, float wet, float sauce, int seed, float[] cuts = null)
        {
            int stems = 9;
            for (int s = 0; s < stems; s++)
            {
                float sy = cy - 6 + s * 1.5f + Hash(s, seed) * 2;
                float bend = (Hash(seed, s) - .5f) * 6;
                float len = lengthPx * (.85f + Hash(s, seed + 3) * .15f);
                for (int i = 0; i < len; i++)
                {
                    float x = x0 + i, y = sy + bend * (i / len) * (i / len);
                    if (Gap(x - x0, ppcm, cuts))
                        continue;
                    Color32 c = Mix(Stem, SauceC, sauce * .5f * Hash(i / 3, s));
                    a.FillRect(Mathf.Round(x), Mathf.Round(y), 1, 1, Shade(c, .6f + (s % 2) * .12f, (int)x, (int)y));
                }

                // Three-part leaves on short stalks along the top third, the biggest at the tip.
                if (s % 2 == 0)
                    for (int j = 0; j < 3; j++)
                    {
                        float at = len * (.62f + j * .17f) + Hash(s, j + seed) * 6 - 3;
                        if (j == 2)
                            at = len - 4;
                        float t = at / len, ly = sy + bend * t * t + (j % 2 == 0 ? -3 : 3) * (s % 4 == 0 ? 1 : -1);
                        if (!Gap(at, ppcm, cuts))
                            Leaf(a, x0 + at, ly, s * 3 + j, sauce, seed);
                    }
            }

            // Drops of water after washing.
            for (int i = 0; i < 14 * wet; i++)
                a.FillRect(Mathf.Round(x0 + Hash(i, seed + 9) * lengthPx), Mathf.Round(cy - 6 + Hash(seed + 11, i) * 14), 1, 1, Color.white, .9f);
        }

        private static bool Gap(float dx, float ppcm, float[] cuts)
        {
            if (cuts == null)
                return false;
            foreach (float c in cuts)
                if (Mathf.Abs(dx - c * ppcm) < 1.2f)
                    return true;
            return false;
        }

        /// <summary>One three-part toothed 참나물 leaf.</summary>
        public static void Leaf(PixelCanvas a, float x, float y, int seed, float sauce, int salt = 0)
        {
            for (int k = 0; k < 3; k++)
            {
                float ang = (k - 1) * .9f + (Hash(seed, k + salt) - .5f) * .3f;
                float lx = x + Mathf.Cos(ang) * 5, ly = y + Mathf.Sin(ang) * 4;
                for (int py = -3; py <= 3; py++)
                for (int px = -4; px <= 4; px++)
                {
                    float e = Sq(px / 4.2f) + Sq(py / 3f);
                    if (e > 1 || e > .7f && (px + py + seed) % 2 == 0)   // toothed edge
                        continue;
                    Color32 c = Mix(Herb, SauceC, sauce * .45f * Hash(px + seed, py + k));
                    a.Blend(Mathf.RoundToInt(lx + px), Mathf.RoundToInt(ly + py), Shade(c, .62f - py * .05f + (Mathf.Abs(py) < 1 ? .12f : 0), px, py));
                }
            }
        }

        /// <summary>A heap of cut, dressed 참나물: short stems and leaves glossy with red sauce.</summary>
        public static void Heap(PixelCanvas a, float cx, float cy, float rx, float ry, float sauce, int seed)
        {
            int n = Mathf.Clamp(Mathf.RoundToInt(46 * rx * ry / 286f), 30, 120);
            for (int i = 0; i < n; i++)
            {
                float u = Hash(i, seed) * 2 - 1, v = Hash(seed + 1, i) * 2 - 1;
                if (u * u + v * v > 1)
                    continue;
                float x = cx + u * rx, y = cy + v * ry - (1 - u * u - v * v) * ry * .6f;
                float ang = Hash(i, seed + 5) * Mathf.PI;
                for (int k = -6; k <= 6; k++)
                {
                    float px = x + Mathf.Cos(ang) * k, py = y + Mathf.Sin(ang) * k * .5f;
                    a.FillRect(Mathf.Round(px), Mathf.Round(py), 1, 1, Shade(Mix(Stem, SauceC, sauce * .55f), .6f, (int)px, (int)py));
                }

                if (i % 2 == 0)
                    Leaf(a, x + Mathf.Cos(ang) * 6, y + Mathf.Sin(ang) * 3, i, sauce, seed);
            }

            // Gochugaru flecks and a gloss.
            for (int i = 0; i < n * sauce; i++)
                a.FillRect(Mathf.Round(cx + (Hash(i, seed + 7) - .5f) * rx * 1.8f), Mathf.Round(cy + (Hash(seed + 8, i) - .5f) * ry * 1.6f - ry * .3f), 1, 1,
                    Hex(i % 3 == 0 ? "#ffe0c8" : "#9a1a10"));
        }

        // ------------------------------------------------------------------ sauce and its bottles

        /// <summary>
        /// The 무침 sauce in a small bowl: clear vinegar, amber 매실청, red pepper flakes, a blob of 고추장, garlic, all
        /// stirred into one glossy red.
        /// </summary>
        public static void SauceBowl(PixelCanvas a, float cx, float cy, float amount, float red, float mixed, float garlic, float time)
        {
            a.Blit(FriedRiceArt.EmptyBowl, cx - 23, cy - 20);
            SauceFill(a, cx, cy - 8, 17, 5, amount, red, mixed, garlic, time);
        }

        /// <summary>The sauce surface centred on (<paramref name="cx"/>, <paramref name="cy"/>), growing with <paramref name="amount"/>.</summary>
        public static void SauceFill(PixelCanvas a, float cx, float cy, float maxRx, float maxRy, float amount, float red, float mixed, float garlic, float time)
        {
            if (amount <= 0)
                return;
            float k = Mathf.Sqrt(Mathf.Clamp01(amount));
            float rx = (maxRx - 2) * k + 2, ry = (maxRy - 1) * k + 1;
            cy += 8;
            for (int y = Mathf.FloorToInt(cy - 8 - ry); y <= cy - 8 + ry; y++)
            for (int x = Mathf.FloorToInt(cx - rx); x <= cx + rx; x++)
            {
                float e = Sq((x + .5f - cx) / rx) + Sq((y + .5f - cy + 8) / ry);
                if (e > 1)
                    continue;
                Color32 c = Mix(Hex("#e8d8a0"), SauceC, Mathf.Clamp01(red) * (mixed > .5f ? 1 : .4f + .6f * Vn(x / 3f, y / 2f)));
                if (mixed < .5f && red > 0 && Hash(x * 3, y * 7) < .2f)
                    c = Hex("#8a1a10");
                float light = .66f + (Mathf.Abs(Vn(x / 5f + time * .2f, y / 2f) - .5f) < .05f ? .18f : 0);
                a.Blend(x, y, Shade(c, light, x, y));
            }

            for (int i = 0; i < 10 * garlic * (rx / 17) * (1 - mixed * .7f); i++)
                a.FillRect(Mathf.Round(cx + (Hash(i, 3) - .5f) * rx * 1.6f), Mathf.Round(cy - 8 + (Hash(5, i) - .5f) * ry * 1.4f), 1, 1, Hex("#fbf4dc"));
        }

        private static readonly System.Collections.Generic.Dictionary<int, PixelSprite> bottles = new System.Collections.Generic.Dictionary<int, PixelSprite>();

        /// <summary>A plain unlabelled bottle or jar in the colour of what is inside (no brand marks).</summary>
        public static PixelSprite Bottle(int kind)
        {
            if (bottles.TryGetValue(kind, out PixelSprite s))
                return s;
            // 0 식초 1 매실청 2 고추가루 3 고추장 4 올리고당 5 다진마늘 6 액젓
            Color32 fill = kind switch
            {
                0 => Hex("#e8e4c8"), 1 => Hex("#a8641e"), 2 => Hex("#c8301c"), 3 => Hex("#a82018"), 4 => Hex("#e8b848"), 5 => Hex("#f4ecd0"),
                _ => Hex("#5a3416")
            };
            bool jar = kind == 2 || kind == 3 || kind == 5;
            s = jar
                ? Make(20, 18, (x, y) =>
                {
                    if (y < 3)
                        return x > 1 && x < 18 ? Shade(kind == 3 ? Hex("#2a6a3a") : Hex("#c8c8c0"), .6f, x, y) : None;
                    if (x < 1 || x > 18)
                        return None;
                    return Shade(y < 6 ? Mix(fill, Color.white, .1f) : fill, .7f - x / 20f * .25f + (x == 3 ? .2f : 0), x, y);
                }, Out)
                : Make(12, 34, (x, y) =>
                {
                    if (y < 4)
                        return x > 3 && x < 8 ? Shade(Hex("#c8c8c0"), .6f, x, y) : None;
                    if (y < 10)
                        return x > 2 && x < 9 ? Shade(Hex("#d4e8ee"), .8f, x, y) : None;
                    if (x < 1 || x > 10)
                        return None;
                    Color32 c = y < 13 ? Hex("#d4e8ee") : fill;
                    return Shade(c, .72f - x / 12f * .25f + (x == 2 ? .2f : 0), x, y);
                }, Out);
            bottles[kind] = s;
            return s;
        }
    }
}
