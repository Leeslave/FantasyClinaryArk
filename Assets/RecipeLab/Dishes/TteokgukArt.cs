using System;
using UnityEngine;
using static FantasyClinaryArk.Px;

namespace FantasyClinaryArk
{
    /// <summary>What is in the 떡국 pot (or bowl) so far; every field is 0 until that ingredient is in.</summary>
    internal struct TgLook
    {
        /// <summary>참기름 (큰술), 소고기 (0/1) and how far its outside has cooked.</summary>
        public float Oil, Beef, BeefCook;
        /// <summary>물 (ml), how long the beef has simmered in it (clouds the broth), 국간장 (큰술), 다진마늘 (큰술).</summary>
        public float Water, Simmer, Ganjang, Garlic;
        /// <summary>떡 (0/1) and how many of the slices have floated up (0-1).</summary>
        public float Tteok, Rise;
        /// <summary>계란 poured (0-1) and how many times it was stirred (more stirs, finer and cloudier).</summary>
        public float Egg, EggStir;
        /// <summary>대파 (0/1), 김가루 (0/1).</summary>
        public float Pa, Gim;
    }

    /// <summary>
    /// A10 떡국 drawn like the rest of the kitchen: oval slices of 떡국떡 washed in cold water, beef browning in 참기름,
    /// the broth clouding and going amber with 국간장, the slices sinking and then floating up, ribbons of egg, 대파
    /// rings, and a brass 놋그릇 with 김가루 on top.
    /// </summary>
    internal static class TteokgukArt
    {
        private static readonly Color32 Out = KitchenArt.Out;
        public static readonly Color32 TteokC = Hex("#f6f2e8"), BeefRaw = Hex("#a8404a"), BeefDone = Hex("#8a6456"), WaterC = Hex("#cfe0e4"),
            BrothC = Hex("#ead6a2"), GanjangC = Hex("#cf9440"), YolkC = Hex("#f4c43a"), WhiteC = Hex("#fbf6e6"), OilC = Hex("#c88a2a"),
            Brass = Hex("#d6a844"), GarlicC = Hex("#f2e6b4");

        public static Color32 Shade(Color32 c, float light, int x, int y) => DongpoArt.Shade(c, light, x, y);
        private static float C01(float v) => Mathf.Clamp01(v);

        /// <summary>The broth: clear water, clouding pale as the beef simmers, amber with 국간장, a little milky from the 떡 and egg.</summary>
        public static Color32 BrothColor(TgLook l)
        {
            Color32 c = Mix(WaterC, BrothC, C01(l.Simmer));
            c = Mix(c, GanjangC, C01(l.Ganjang) * .38f);
            c = Mix(c, Hex("#f0e8d4"), C01(l.Rise) * .15f + C01(l.EggStir / 4f) * .2f * C01(l.Egg));
            return c;
        }

        private static Vector2 Spot(float cx, float cy, float rx, float ry, int n, float spread)
        {
            float ang = Hash(n, 13) * Mathf.PI * 2, d = Mathf.Sqrt(Hash(17, n)) * spread;
            return new Vector2(Mathf.Round(cx + Mathf.Cos(ang) * d * rx), Mathf.Round(cy + Mathf.Sin(ang) * d * ry));
        }

        // ------------------------------------------------------------------ pieces

        /// <summary>One slice of 떡국떡: a long oval cut on the bias, white, a soft sheen, slightly translucent at the rim.</summary>
        public static void Slice(PixelCanvas a, float cx, float cy, int seed, float alpha = 1, float wet = 0, float scale = 1)
        {
            if (ScenarioNextArt.Is(a, "A10"))
            {
                ScenarioNextArt.Piece(a, "A10/01_tteok_dry", "A10/02_tteok_wet", wet, cx, cy, (12 + Hash(seed, 3) * 3) * scale, 6 * scale, alpha, (Hash(seed, 7) - .5f) * .8f);
                return;
            }
            float rx = (6 + Hash(seed, 3) * 1.6f) * scale, ry = (2.5f + Hash(seed, 5) * .5f) * scale;
            float tilt = (Hash(seed, 7) - .5f) * .8f;
            float cs = Mathf.Cos(tilt), sn = Mathf.Sin(tilt);
            for (int y = Mathf.FloorToInt(cy - rx - 1); y <= cy + rx + 1; y++)
            for (int x = Mathf.FloorToInt(cx - rx - 1); x <= cx + rx + 1; x++)
            {
                float dx = x + .5f - cx, dy = y + .5f - cy;
                float u = (dx * cs + dy * sn) / rx, v = (-dx * sn + dy * cs) / ry;
                float e = u * u + v * v;
                if (e > 1.3f)
                    continue;
                if (e > 1)
                {
                    a.Blend(x, y, Out, .42f * alpha);
                    continue;
                }

                // The cut face is flat and bright; a thin translucent band runs round the rim.
                float light = .9f - v * .1f - u * .04f;
                Color32 c = Mix(TteokC, Hex("#ddd6c4"), e > .62f ? .55f + wet * .3f : wet * .15f);
                if (v < -.2f && u < -.1f && u > -.6f)
                    light += .1f;
                a.Blend(x, y, Shade(c, light, x, y), alpha);
            }
        }

        /// <summary>A bite of 국거리 beef: a thin irregular piece, red when raw, grey-brown once its outside has cooked.</summary>
        public static void BeefBit(PixelCanvas a, float px, float py, float cook, int seed, float alpha = 1)
        {
            if (ScenarioThirdArt.Is(a, "A12"))
            {
                ScenarioNextArt.Piece(a, "A12/05_beef_raw", "A12/06_beef_cooked", cook, px + 2, py + 1, 7, 5, alpha, (Hash(seed, 2) - .5f) * .6f);
                return;
            }
            if (ScenarioNextArt.Is(a, "A10"))
            {
                ScenarioNextArt.Piece(a, "A10/03_beef_raw", "A10/04_beef_cooked", cook, px + 2, py + 1, 7, 5, alpha, (Hash(seed, 2) - .5f) * .6f);
                return;
            }
            int x = Mathf.RoundToInt(px), y = Mathf.RoundToInt(py);
            Color32 c = Mix(BeefRaw, BeefDone, C01(cook));
            int w = 4 + (int)(Hash(seed, 1) * 2), h = 3;
            a.FillRect(x - 1, y - 1, w + 2, h + 2, Out, .4f * alpha);
            for (int j = 0; j < h; j++)
            for (int i = 0; i < w; i++)
            {
                if ((i == 0 || i == w - 1) && j == h - 1 && Hash(seed + i, 4) < .5f)
                    continue;
                Color32 col = c;
                // A streak of fat, and browned edges once cooked.
                if (i == (seed % w) && j < 2)
                    col = Mix(c, Hex("#f4e0d8"), .6f * (1 - C01(cook) * .5f));
                if (cook > .4f && (i == 0 || j == 0) && Hash(i, seed + j) < .5f)
                    col = Mix(col, Hex("#6a4030"), .4f);
                a.Blend(x + i, y + j, Shade(col, j == 0 ? .8f : j == h - 1 ? .5f : .65f, x + i, y + j), alpha);
            }
        }

        /// <summary>A loose ribbon of egg: yellow streaked with white, in large soft folds (or small shreds if stirred too much).</summary>
        public static void EggRibbon(PixelCanvas a, float cx, float cy, float len, int seed, float fine, float alpha = 1)
        {
            if (ScenarioNextArt.Is(a, "A10"))
            {
                ScenarioNextArt.Piece(a, "A10/05_egg_fold", "A10/06_egg_shreds", fine, cx, cy, len * 1.6f, Mathf.Max(3, len * .65f), alpha, Hash(seed, 21) * Mathf.PI * 2);
                return;
            }
            float ang = Hash(seed, 21) * Mathf.PI * 2;
            int pieces = fine > .5f ? 3 : 1;
            for (int p = 0; p < pieces; p++)
            {
                float seg = len / pieces;
                float ox = cx + Mathf.Cos(ang + p * 2.1f) * seg * .6f * p, oy = cy + Mathf.Sin(ang + p * 2.1f) * seg * .3f * p;
                for (float t = 0; t < seg; t += .5f)
                {
                    float x = ox + Mathf.Cos(ang + t * .25f) * t * .8f, y = oy + Mathf.Sin(ang + t * .25f) * t * .35f + Mathf.Sin(t * .9f + seed) * 1.2f;
                    int ix = Mathf.RoundToInt(x), iy = Mathf.RoundToInt(y);
                    Color32 c = Hash(ix, iy + seed) < .3f ? WhiteC : YolkC;
                    a.Blend(ix, iy + 1, Shade(c, .55f, ix, iy + 1), alpha);
                    a.Blend(ix, iy, Shade(c, .85f, ix, iy), alpha);
                    if (fine < .5f)
                        a.Blend(ix + 1, iy, Shade(c, .72f, ix + 1, iy), alpha);
                }
            }
        }

        /// <summary>A ring of 대파: green or white.</summary>
        public static void PaRing(PixelCanvas a, float x, float y, bool green)
        {
            if (green)
            {
                OchazukeArt.Ring(a, x, y, (int)(x * 3 + y));
                return;
            }

            int px = Mathf.RoundToInt(x), py = Mathf.RoundToInt(y);
            Color32 c = OchazukeArt.BulbC;
            a.Blend(px + 1, py + 2, Out, .35f);
            a.Blend(px + 1, py - 1, Shade(c, .9f, px, py));
            a.Blend(px, py, Shade(c, .78f, px, py));
            a.Blend(px + 2, py, Shade(c, .6f, px, py));
            a.Blend(px + 1, py + 1, Shade(c, .55f, px, py));
            a.Blend(px + 1, py, Hex("#fbfbf0"));
        }

        // ------------------------------------------------------------------ the soup

        /// <summary>
        /// The 떡국 inside a pot or bowl (<paramref name="rx"/>, <paramref name="ry"/> are the liquid's surface): the
        /// beef and slices under the broth or floating, the egg, 대파, 김가루, and bubbles while it boils.
        /// </summary>
        public static void Soup(PixelCanvas a, float cx, float cy, float rx, float ry, TgLook l, float boil, float time, float portion = 1)
        {
            bool wet = l.Water > 0;
            Color32 broth = BrothColor(l);
            if (!wet && l.Oil > 0)
                TangsuyukArt.Soft(a, cx - 4, cy + 2, rx * .45f, ry * .45f, OilC, .4f);

            int beef = Mathf.RoundToInt(16 * portion), slices = Mathf.RoundToInt(26 * portion);
            // Under the broth: beef always sits low; slices sink until they float up.
            if (l.Beef > 0)
                for (int i = 0; i < beef; i++)
                {
                    Vector2 p = Spot(cx, cy, rx, ry, i, wet ? .8f : .45f);
                    BeefBit(a, p.x - 2, p.y - 1, l.BeefCook, i, 1);
                }

            int floating = Mathf.RoundToInt(slices * C01(l.Rise));
            if (l.Tteok > 0)
                for (int i = floating; i < slices; i++)
                {
                    Vector2 p = Spot(cx, cy, rx, ry, 100 + i, .78f);
                    Slice(a, p.x, p.y + 1, i, 1, 1);
                }

            if (wet)
            {
                float lv = C01(l.Water / 600f);
                for (int y = Mathf.FloorToInt(cy - ry); y <= cy + ry; y++)
                for (int x = Mathf.FloorToInt(cx - rx); x <= cx + rx; x++)
                {
                    float e = Sq((x + .5f - cx) / rx) + Sq((y + .5f - cy) / ry);
                    if (e > 1)
                        continue;
                    Color32 c = Shade(broth, .74f - (y - cy) / ry * .05f - (e > .84f ? .1f : 0), x, y);
                    // A sheen on the far side, and the odd bead of sesame oil.
                    if (y < cy && Mathf.Abs(e - .6f) < .05f && x < cx)
                        c = Mix(c, Hex("#fff8e8"), .35f);
                    if (l.Oil > 0 && Hash(x / 2 + 7, y) < .012f)
                        c = Mix(c, Hex("#f0c860"), .65f);
                    a.Blend(x, y, c, Mathf.Lerp(.5f, .74f, lv) + C01(l.Simmer) * .14f);
                }

                // Garlic specks drifting in the broth.
                if (l.Garlic > 0)
                    for (int i = 0; i < 14; i++)
                    {
                        Vector2 p = Spot(cx, cy, rx, ry, 300 + i, .85f);
                        a.Blend((int)p.x, (int)p.y, Mix(GarlicC, broth, .25f));
                    }
            }

            // The slices that have floated up, on the surface.
            if (l.Tteok > 0)
                for (int i = 0; i < floating; i++)
                {
                    Vector2 p = Spot(cx, cy, rx, ry, 100 + i, .78f);
                    Slice(a, p.x, p.y - 1, i, 1, .3f);
                }

            if (l.Egg > 0)
            {
                float fine = C01((l.EggStir - 2) / 2f);
                int ribbons = Mathf.RoundToInt(7 * C01(l.Egg) * portion + (fine > 0 ? 6 : 0));
                for (int i = 0; i < ribbons; i++)
                {
                    // Before stirring the egg lies in a ring where it was poured round.
                    Vector2 p;
                    if (l.EggStir < .5f)
                    {
                        float ang = i / (float)Mathf.Max(1, ribbons) * Mathf.PI * 2;
                        p = new Vector2(cx + Mathf.Cos(ang) * rx * .62f, cy + Mathf.Sin(ang) * ry * .62f);
                    }
                    else
                        p = Spot(cx, cy, rx, ry, 400 + i, .72f);
                    EggRibbon(a, p.x - 4, p.y, fine > .5f ? 6 : 11, i, fine);
                }
            }

            if (l.Pa > 0)
                for (int i = 0; i < Mathf.RoundToInt(22 * portion); i++)
                {
                    Vector2 p = Spot(cx, cy, rx, ry, 500 + i, .7f);
                    PaRing(a, p.x, p.y, Hash(i, 5) < .55f);
                }

            if (l.Gim > 0)
                SpamMayoArt.Gim(a, cx + 2, cy - 2, rx * .32f, ry * .32f, C01(l.Gim));

            if (boil > 0 && wet)
            {
                for (int i = 0; i < 16 * boil; i++)
                {
                    float clock = time * 1.5f + i * .31f, ph = clock % 1;
                    int cyc = Mathf.FloorToInt(clock);
                    float bx = cx + (Hash(i, cyc) - .5f) * rx * 1.5f, by = cy + (Hash(cyc, i + 5) - .5f) * ry * 1.5f;
                    if (Sq((bx - cx) / rx) + Sq((by - cy) / ry) > .75f)
                        continue;
                    float r = .8f + ph * 1.6f;
                    a.Ellipse(bx, by, r + .8f, (r + .8f) * .7f, Shade(broth, .4f, (int)bx, (int)by));
                    a.Ellipse(bx, by, r, r * .7f, Shade(broth, .82f, (int)bx, (int)by));
                }
            }
        }

        // ------------------------------------------------------------------ the 놋그릇

        /// <summary>
        /// A brass 놋그릇: a wide bowl with a low foot, warm gold with a bright band where the light catches. <paramref
        /// name="inside"/> draws the soup into the mouth (inner ellipse <c>rx - 4</c>, <c>ry - 3</c>).
        /// </summary>
        /// <summary>Polished brass in hard steps, so it reads as metal rather than grainy wood.</summary>
        public static Color32 BrassAt(float light)
        {
            if (light < .28f) return Hex("#5e3e12");
            if (light < .44f) return Hex("#9a6c22");
            if (light < .6f) return Hex("#c49038");
            if (light < .76f) return Brass;
            if (light < .9f) return Hex("#ecc66a");
            return Hex("#fff0b8");
        }

        public static void Bowl(PixelCanvas a, float cx, float cy, float rx, float ry, float depth, Action<PixelCanvas> inside = null)
        {
            a.Ellipse(cx + 4, cy + depth + 2, rx * .72f, ry * .4f, Rgba(0, 0, 0, .34f));
            a.FillRect(cx - rx * .38f - 1, cy + depth - 3, rx * .76f + 2, 6, Out);
            for (int x = Mathf.RoundToInt(cx - rx * .38f); x < cx + rx * .38f; x++)
                a.FillRect(x, cy + depth - 2, 1, 4, BrassAt(.5f - (x - cx) / rx * .3f));
            float irx = rx - 4, iry = ry - 3;
            for (int y = Mathf.FloorToInt(cy - ry - 1); y <= cy + ry + depth + 1; y++)
            for (int x = Mathf.FloorToInt(cx - rx - 1); x <= cx + rx + 1; x++)
            {
                float nx = (x + .5f - cx) / rx;
                float er = nx * nx + Sq((y + .5f - cy) / ry);
                float belly = ry + depth;
                bool body = er <= 1 || y + .5f >= cy && nx * nx + Sq((y + .5f - cy) / belly) <= 1;
                if (!body)
                {
                    float ox = (x + .5f - cx) / (rx + 1);
                    if (ox * ox + Sq((y + .5f - cy) / (ry + 1)) <= 1 || y + .5f >= cy && ox * ox + Sq((y + .5f - cy) / (belly + 1)) <= 1)
                        a.Blend(x, y, Out);
                    continue;
                }

                float ei = Sq((x + .5f - cx) / irx) + Sq((y + .5f - cy - .5f) / iry);
                Color32 c;
                if (ei <= 1)
                    c = BrassAt(.42f + (y - cy) / iry * .22f + nx * .1f);
                else if (er <= 1)
                    // The rolled lip: bright on top, a glint on the near left.
                    c = BrassAt(.84f - nx * .14f + ((y + .5f - cy) > 0 && nx < -.3f && nx > -.6f ? .12f : 0));
                else
                {
                    float down = (y - cy) / (depth + ry);
                    // Polished brass: a hot streak down the left, the far right in shadow, darker underneath.
                    float band = Mathf.Abs(nx + .52f) < .05f ? .4f : Mathf.Abs(nx + .52f) < .13f ? .18f : Mathf.Abs(nx - .5f) < .04f ? .14f : 0;
                    c = BrassAt(.66f - nx * .26f - down * .22f + band);
                }

                a.Blend(x, y, c);
            }

            inside?.Invoke(a);
        }

        // ------------------------------------------------------------------ props

        /// <summary>A kitchen scale with a round dial, the needle at <paramref name="grams"/> (a full turn is 500 g), and a flat pan on top.</summary>
        public static void Scale(PixelCanvas a, float cx, float cy, float grams, Action<PixelCanvas> onPan = null)
        {
            a.Ellipse(cx + 3, cy + 22, 26, 5, Rgba(0, 0, 0, .3f));
            // Body.
            a.FillRect(cx - 22, cy - 2, 44, 24, Out);
            a.FillRect(cx - 21, cy - 1, 42, 22, Hex("#e8e4dc"));
            a.FillRect(cx - 21, cy - 1, 42, 2, Hex("#ffffff"));
            a.FillRect(cx - 21, cy + 18, 42, 3, Hex("#b8b2a8"));
            // Dial.
            a.Ellipse(cx, cy + 10, 9, 8, Out);
            a.Ellipse(cx, cy + 10, 8, 7, Hex("#fbfaf6"));
            for (int i = 0; i < 10; i++)
            {
                float ang = -Mathf.PI / 2 + i / 10f * Mathf.PI * 2;
                a.FillRect(Mathf.Round(cx + Mathf.Cos(ang) * 6.5f), Mathf.Round(cy + 10 + Mathf.Sin(ang) * 5.5f), 1, 1, i == 4 ? Hex("#d83a2a") : Hex("#8a8c96"));
            }

            float na = -Mathf.PI / 2 + C01(grams / 500f) * Mathf.PI * 2;
            for (int k = 0; k < 6; k++)
                a.FillRect(Mathf.Round(cx + Mathf.Cos(na) * k), Mathf.Round(cy + 10 + Mathf.Sin(na) * k * .85f), 1, 1, Hex("#d83a2a"));
            a.FillRect(cx, cy + 10, 1, 1, Out);
            // The pan.
            a.Ellipse(cx, cy - 3, 26, 7, Out);
            a.Ellipse(cx, cy - 3.5f, 25, 6, KitchenArt.Steel[4]);
            a.Ellipse(cx, cy - 3, 22, 4.5f, KitchenArt.Steel[3]);
            onPan?.Invoke(a);
        }

        /// <summary>A heap of 떡국떡 slices (a bag's worth, or what is on the scale).</summary>
        public static void SliceHeap(PixelCanvas a, float cx, float cy, float rx, float ry, int n, int seed = 0)
        {
            for (int i = 0; i < n; i++)
            {
                float ang = Hash(i, 61 + seed) * Mathf.PI * 2, d = Mathf.Sqrt(Hash(63 + seed, i));
                float lift = (1 - d) * ry * .9f;
                Slice(a, cx + Mathf.Cos(ang) * d * rx, cy + Mathf.Sin(ang) * d * ry - lift, i + seed);
            }
        }

        /// <summary>A clear bag of 떡국떡, slices showing through, the top folded over. No label art.</summary>
        public static void Bag(PixelCanvas a, float cx, float cy, float fill)
        {
            const int w = 40, h = 30;
            int x0 = Mathf.RoundToInt(cx - w / 2f), y0 = Mathf.RoundToInt(cy - h / 2f);
            a.Ellipse(cx + 3, y0 + h + 1, w * .5f, 3, Rgba(0, 0, 0, .28f));
            a.FillRect(x0 - 1, y0 - 1, w + 2, h + 2, Out, .7f);
            a.FillRect(x0, y0, w, h, Hex("#e8eef0"), .35f);
            float top = y0 + 6 + (1 - C01(fill)) * (h - 10);
            for (int i = 0; i < 26 * C01(fill) + 2; i++)
                Slice(a, x0 + 6 + Hash(i, 3) * (w - 12), top + Hash(5, i) * (y0 + h - 4 - top), i, .95f);
            a.FillRect(x0, y0, w, 4, Hex("#f4f8fa"), .7f);
            a.FillRect(x0 + 3, y0 + 6, 2, h - 9, Hex("#ffffff"), .5f);
        }

        /// <summary>A little dish of beaten egg (<paramref name="level"/> 0-1).</summary>
        public static void EggDish(PixelCanvas a, float cx, float cy, float level, float time)
        {
            EggplantArt.Plate(a, cx, cy, 18, 9);
            if (level <= 0)
                return;
            for (int y = Mathf.FloorToInt(cy - 6); y <= cy + 6; y++)
            for (int x = Mathf.FloorToInt(cx - 13); x <= cx + 13; x++)
            {
                float e = Sq((x + .5f - cx) / (12 * (.5f + .5f * level))) + Sq((y + .5f - cy + 1) / (5 * (.5f + .5f * level)));
                if (e > 1)
                    continue;
                Color32 c = Vn(x / 2f + time, y / 1.5f) > .65f ? Mix(YolkC, WhiteC, .5f) : YolkC;
                a.Blend(x, y, Shade(c, .78f - (y - cy) * .03f, x, y));
            }
        }

        private static PixelSprite ganjang;

        /// <summary>A bottle of 국간장: dark brown, black cap, a plain label. No brand art.</summary>
        public static PixelSprite Ganjang => ganjang ??= Make(14, 40, (x, y) =>
        {
            float half = y < 6 ? 2.5f : y < 13 ? Mathf.Lerp(2.5f, 6, (y - 6) / 7f) : 6;
            if (Mathf.Abs(x - 6.5f) > half)
                return None;
            if (y < 4)
                return Hex("#2a2a30");
            Color32 c = Shade(Hex("#4a2810"), .6f - (x - 6.5f) / 7 * .25f, x, y);
            if (y > 19 && y < 31)
                c = Hex(y == 20 || y == 30 ? "#6a4a2a" : "#f0e8d8");
            if (x == 3)
                c = Mix(c, Hex("#ffffff"), .4f);
            return c;
        }, Out);
    }
}
