using System;
using UnityEngine;
using static FantasyClinaryArk.Px;

namespace FantasyClinaryArk
{
    /// <summary>What is in the 마파두부 pan so far; every field is 0 until that ingredient is in.</summary>
    internal struct MpLook
    {
        /// <summary>식용유 (큰술), 고추기름 (큰술).</summary>
        public float Oil, ChiliOil;
        /// <summary>대파 (줌), 생강 (큰술), 마늘 (알), 다진 돼지고기 (0/1) and how far it has all been fried (0-1+).</summary>
        public float Pa, Ginger, Garlic, Pork, Fry;
        /// <summary>두반장 (큰술), 치킨스톡 (국자).</summary>
        public float Doban, Stock;
        /// <summary>두부 (0/1), how far the sauce has soaked in (0-1+), 전분물 (큰술), how thick the sauce has gone (0-1+).</summary>
        public float Tofu, Soak, Starch, Thick;
        /// <summary>참기름 and 후추, each in turns round the pan (0-1+).</summary>
        public float Sesame, Pepper;
    }

    /// <summary>
    /// A11 마파두부 drawn like the rest of the kitchen: a generous pool of oil going red with 고추기름, 대파 · 생강 · 마늘
    /// and minced pork frying, 두반장 turning it all brick red, chicken stock loosening it into a sauce, cubes of 두부
    /// soaking up the colour as the pan is swirled, 전분물 making it glossy and thick, then 참기름 and 후추.
    /// </summary>
    internal static class MapoArt
    {
        private static readonly Color32 Out = KitchenArt.Out;
        public static readonly Color32 OilC = Hex("#e8c048"), ChiliC = Hex("#d8441a"), DobanC = Hex("#7a2414"), SauceC = Hex("#b0321a"),
            StockC = Hex("#e0b86a"), TofuC = Hex("#f8f2e2"), SoakC = Hex("#e8925a"), GingerC = Hex("#e8d28a"), GarlicC = Hex("#f4ecd2"),
            StarchC = Hex("#eeeee6"), PepperC = Hex("#2a2420");

        public static Color32 Shade(Color32 c, float light, int x, int y) => DongpoArt.Shade(c, light, x, y);
        private static float C01(float v) => Mathf.Clamp01(v);

        private static Vector2 Spot(float cx, float cy, float rx, float ry, int n, float spread)
        {
            float ang = Hash(n, 13) * Mathf.PI * 2, d = Mathf.Sqrt(Hash(17, n)) * spread;
            return new Vector2(Mathf.Round(cx + Mathf.Cos(ang) * d * rx), Mathf.Round(cy + Mathf.Sin(ang) * d * ry));
        }

        /// <summary>The oil in the pan: pale gold, turning red-orange with 고추기름.</summary>
        public static Color32 OilColor(MpLook l) => Mix(OilC, Hex("#f43a14"), C01(l.ChiliOil / Mathf.Max(.01f, l.Oil * .5f + l.ChiliOil)) * .95f);

        /// <summary>The sauce: 두반장 fried in red oil, loosened (lighter, thinner) by stock, darker and glossier when thickened.</summary>
        public static Color32 SauceColor(MpLook l)
        {
            Color32 c = Mix(OilColor(l), DobanC, C01(l.Doban / 1.5f) * .8f);
            c = Mix(c, SauceC, C01(l.Stock / .5f) * .55f);
            c = Mix(c, Hex("#8a2412"), C01(l.Thick) * .3f);
            return c;
        }

        // ------------------------------------------------------------------ pieces

        /// <summary>A cube of 두부 seen from above and in front: white, going orange where the sauce has soaked in.</summary>
        public static void TofuCube(PixelCanvas a, float x, float y, float soak, float broken, int seed, float alpha = 1)
        {
            if (ScenarioThirdArt.Tofu(a, x, y, soak, broken, seed, alpha)) return;
            int px = Mathf.RoundToInt(x), py = Mathf.RoundToInt(y);
            const int w = 7, top = 3, front = 4;
            bool chipped = Hash(seed, 31) < broken;
            a.FillRect(px - 1, py - 1, w + 2, top + front + 2, Out, .5f * alpha);
            Color32 c = Mix(TofuC, SoakC, C01(soak) * .16f);
            Color32 sauce = Mix(SauceC, Hex("#c84a24"), .3f);
            for (int j = 0; j < top + front; j++)
            for (int i = 0; i < w; i++)
            {
                if (chipped && i >= w - 2 && j < 2)
                    continue;
                bool topFace = j < top;
                float light = topFace ? .97f - j * .02f - i * .008f : i == w - 1 ? .6f : .8f - (j - top) * .05f;
                Color32 col = c;
                // Sauce clinging: speckles on top, a coat creeping up the front.
                if (topFace && Hash(px + i, py + j + seed) < C01(soak) * .14f)
                    col = Mix(col, sauce, .55f);
                if (!topFace && j - top >= front - (soak > .9f ? 2 : soak > .4f ? 1 : 0))
                    col = Mix(col, sauce, .5f);
                a.Blend(px + i, py + j, Shade(col, light, px + i, py + j), alpha);
            }

            if (!chipped)
                a.Blend(px + 1, py, Hex("#ffffff"), .7f * alpha);
        }

        /// <summary>A clove of garlic: a plump cream teardrop.</summary>
        public static void Clove(PixelCanvas a, float x, float y)
        {
            if (ScenarioThirdArt.Garlic(a, x, y)) return;
            int px = Mathf.RoundToInt(x), py = Mathf.RoundToInt(y);
            a.FillRect(px - 1, py, 7, 4, Out, .7f);
            a.FillRect(px, py - 1, 4, 1, Out, .7f);
            a.FillRect(px, py, 5, 3, Shade(GarlicC, .78f, px, py));
            a.FillRect(px, py, 4, 1, Shade(GarlicC, .95f, px, py));
            a.FillRect(px + 1, py - 1, 2, 1, Shade(Hex("#e0c89a"), .8f, px, py));
            a.FillRect(px + 4, py + 1, 1, 2, Shade(GarlicC, .55f, px, py));
        }

        // ------------------------------------------------------------------ the pan

        /// <summary>
        /// Everything in the pan, inside its inner ellipse (<paramref name="rx"/>, <paramref name="ry"/>). <paramref
        /// name="sizzle"/> 0-1 makes the oil spit or the sauce bubble; <paramref name="swirl"/> shifts the 두부 as the pan is turned.
        /// </summary>
        public static void Fill(PixelCanvas a, float cx, float cy, float rx, float ry, MpLook l, float sizzle, float time, float swirl = 0, float portion = 1)
        {
            Color32 oil = OilColor(l), sauce = SauceColor(l);
            bool saucy = l.Stock > 0;
            float oilAmt = l.Oil + l.ChiliOil;

            // The oil (or the sauce once the stock is in), pooled in the middle and spreading out as there is more.
            if (oilAmt > 0 || saucy)
            {
                float spread = saucy ? .74f : Mathf.Lerp(.3f, .66f, C01(oilAmt / 6f));
                float alpha = saucy ? Mathf.Lerp(.86f, .97f, C01(l.Thick)) : Mathf.Lerp(.16f, .26f, C01(oilAmt / 6f)) + C01(l.ChiliOil / 2) * .36f + (l.Doban > 0 ? .3f : 0);
                Color32 baseC = saucy ? sauce : l.Doban > 0 ? Mix(oil, DobanC, C01(l.Doban / 1.5f) * .55f) : oil;
                float orx = rx * spread * portion, ory = ry * spread * portion;
                for (int y = Mathf.FloorToInt(cy - ory); y <= cy + ory; y++)
                for (int x = Mathf.FloorToInt(cx - orx); x <= cx + orx; x++)
                {
                    float wob = (Hash(x / 3, y / 2) - .5f) * (saucy ? .16f : .12f);
                    float e = Sq((x + .5f - cx) / orx) + Sq((y + .5f - cy) / ory) + wob;
                    if (e > 1)
                        continue;
                    float light = (saucy ? .66f : .8f) - (y - cy) / ory * .06f - (e > .8f && !saucy ? .08f : 0);
                    Color32 c = Shade(baseC, light, x, y);
                    // Plain oil: a bright meniscus on the near edge and glints, the dark pan showing through.
                    if (!saucy && l.Doban <= 0 && e > .82f && y > cy)
                    {
                        a.Blend(x, y, Mix(baseC, Hex("#fff4c8"), .5f), .7f);
                        continue;
                    }
                    // Grains of 두반장 through the sauce, and the red oil that rises round its edge.
                    if ((saucy || l.Doban > 0) && Hash(x + 5, y * 3 + 1) < .07f)
                        c = Shade(DobanC, .6f, x, y);
                    if (saucy && e > .78f)
                        c = Shade(Mix(ChiliC, Hex("#e86a2a"), .3f), .78f, x, y);
                    // A glossy streak; more when thickened.
                    if (y < cy && Mathf.Abs(e - .55f) < (saucy ? .04f + l.Thick * .04f : .05f) && x < cx)
                        c = Mix(c, Hex("#fff0d0"), saucy ? .25f + l.Thick * .25f : .5f);
                    // Red oil beading on the sauce.
                    if (saucy && l.ChiliOil > 0 && Hash(x / 2 + 3, y + 11) < .03f)
                        c = Mix(c, ChiliC, .7f);
                    a.Blend(x, y, c, alpha * (e > .9f ? .8f : 1));
                }
            }

            // Lumps of 두반장 not yet fried in.
            if (l.Doban > 0 && !saucy)
                for (int i = 0; i < Mathf.CeilToInt(l.Doban * 2); i++)
                    if (ScenarioThirdArt.Is(a, "A11")) ScenarioNextArt.Piece(a, "A11/08_bean_paste", null, 0, cx - 14 + i * 9, cy - 3 + (i % 2) * 5, 10, 6, .9f);
                    else GangDoenjangArt.Dollop(a, cx - 14 + i * 9, cy - 3 + (i % 2) * 5, DobanC, Mathf.Clamp01(1 - l.Fry * 0) * .9f, .8f);

            float fry = C01(l.Fry);
            // The aromatics.
            if (l.Pa > 0)
                for (int i = 0; i < Mathf.RoundToInt(18 * Mathf.Min(l.Pa, 2) * portion); i++)
                {
                    Vector2 p = Spot(cx, cy, rx, ry, 200 + i, .62f);
                    TteokgukArt.PaRing(a, p.x, p.y, Hash(i, 5) < .5f);
                }

            if (l.Ginger > 0)
                for (int i = 0; i < Mathf.RoundToInt(16 * Mathf.Min(l.Ginger, 2) * portion); i++)
                {
                    Vector2 p = Spot(cx, cy, rx, ry, 260 + i, .6f);
                    if (ScenarioThirdArt.Is(a, "A11")) ScenarioNextArt.Piece(a, "A11/07_ginger", null, 0, p.x, p.y, 3, 2, 1, 0, Hex("#c8902a"), fry * .3f);
                    else a.Blend((int)p.x, (int)p.y, Shade(Mix(GingerC, Hex("#c8902a"), fry * .5f), .8f, (int)p.x, (int)p.y));
                }

            if (l.Garlic > 0)
                for (int i = 0; i < Mathf.RoundToInt(6 * Mathf.Min(l.Garlic, 6) * portion); i++)
                {
                    Vector2 p = Spot(cx, cy, rx, ry, 300 + i, .6f);
                    Color32 g = Mix(GarlicC, Hex("#d8a850"), fry * .6f);
                    a.Blend((int)p.x, (int)p.y, Shade(g, .9f, (int)p.x, (int)p.y));
                    a.Blend((int)p.x + 1, (int)p.y, Shade(g, .7f, (int)p.x + 1, (int)p.y));
                }

            // Minced pork: pink, then grey-brown, then red from the 두반장.
            if (l.Pork > 0)
            {
                Color32 meat = Mix(GangDoenjangArt.MeatRaw, GangDoenjangArt.MeatDone, fry);
                meat = Mix(meat, Hex("#6a2a16"), C01(l.Doban / 1.5f) * .5f);
                for (int i = 0; i < Mathf.RoundToInt(80 * portion); i++)
                {
                    Vector2 p = Spot(cx, cy, rx, ry, 400 + i, l.Fry > .15f || saucy ? .66f : .3f);
                    GangDoenjangArt.Meat(a, p, meat, fry, i);
                }
            }

            // The 두부, in a loose grid that drifts as the pan is turned.
            if (l.Tofu > 0)
            {
                float broken = C01((l.Soak - 1.2f) * 2);
                int rows = 4, cols = 6, drawn = 0, n = Mathf.RoundToInt(19 * portion);
                float sx = rx * .74f / 3.4f, sy = ry * .74f / 2.3f;
                for (int gy = 0; gy < rows && drawn < n; gy++)
                for (int gx = 0; gx < cols && drawn < n; gx++)
                {
                    int i = gy * cols + gx;
                    float u = gx - (cols - 1) / 2f + (gy % 2) * .5f - .25f, v = gy - (rows - 1) / 2f;
                    // Keep inside the oval of sauce, leave a few gaps.
                    if (Sq(u / 3.2f) + Sq(v / 2.1f) > 1 || Hash(i, 47) < .12f)
                        continue;
                    drawn++;
                    float ang = swirl + i * .7f;
                    float x = cx + u * sx + (Hash(i, 41) - .5f) * 4 + Mathf.Cos(ang) * swirl * 1.5f - 3;
                    float y = cy + v * sy + (Hash(43, i) - .5f) * 3 + Mathf.Sin(ang) * swirl * .8f - 4;
                    TofuCube(a, x, y, l.Soak, broken, i);
                    // The sauce lapping round the bottom of each cube.
                    if (saucy)
                        a.FillRect(Mathf.Round(x) - 1, Mathf.Round(y) + 6, 9, 1, Shade(sauce, .55f, (int)x, (int)y), .8f);
                }
            }

            // 참기름 drops and 후추.
            if (l.Sesame > 0)
                for (int i = 0; i < Mathf.RoundToInt(22 * C01(l.Sesame)); i++)
                {
                    float ang = i / 22f * Mathf.PI * 2;
                    float x = cx + Mathf.Cos(ang) * rx * .7f, y = cy + Mathf.Sin(ang) * ry * .7f;
                    a.FillRect(Mathf.Round(x), Mathf.Round(y), 2, 1, Hex("#f4c860"));
                }

            if (l.Pepper > 0)
                for (int i = 0; i < Mathf.RoundToInt(24 * C01(l.Pepper) * portion); i++)
                {
                    Vector2 p = Spot(cx, cy, rx, ry, 600 + i, .7f);
                    a.Blend((int)p.x, (int)p.y, PepperC, .75f);
                }

            if (sizzle > 0)
            {
                if (saucy)
                    GangDoenjangArt.Bubbles(a, cx, cy, rx * .8f, ry * .8f, sizzle, C01(l.Thick), sauce, time);
                else if (oilAmt > 0)
                    EggplantArt.Fizz(a, cx, cy, rx * .6f, ry * .6f, sizzle, time, 7);
            }
        }

        // ------------------------------------------------------------------ the dish

        /// <summary>
        /// A deep white porcelain dish with a wide rim and a thin blue line; <paramref name="inside"/> draws into the well
        /// (centre <c>cy + 1</c>, <c>rx * .74</c>, <c>ry * .7</c>).
        /// </summary>
        public static void Dish(PixelCanvas a, float cx, float cy, float rx, float ry, float depth, Action<PixelCanvas> inside = null)
        {
            Color32 white = Hex("#f4f2ec"), blue = Hex("#3a5a9a");
            a.Ellipse(cx + 5, cy + depth + 3, rx * .8f, ry * .45f, Rgba(0, 0, 0, .34f));
            float irx = rx * .74f, iry = ry * .7f;
            for (int y = Mathf.FloorToInt(cy - ry - 1); y <= cy + ry + depth + 1; y++)
            for (int x = Mathf.FloorToInt(cx - rx - 1); x <= cx + rx + 1; x++)
            {
                float nx = (x + .5f - cx) / rx;
                float er = nx * nx + Sq((y + .5f - cy) / ry);
                float eb = nx * nx + Sq((y + .5f - cy - depth) / (ry * .7f));
                bool body = er <= 1 || Mathf.Abs(nx) <= 1 && y + .5f >= cy && (y + .5f <= cy + depth * .6f || eb <= 1);
                if (!body)
                {
                    float ox = (x + .5f - cx) / (rx + 1);
                    if (ox * ox + Sq((y + .5f - cy) / (ry + 1)) <= 1 || Mathf.Abs(ox) <= 1 && y >= cy && (y <= cy + depth * .6f || ox * ox + Sq((y + .5f - cy - depth) / (ry * .7f + 1)) <= 1))
                        a.Blend(x, y, Out);
                    continue;
                }

                float ei = Sq((x + .5f - cx) / irx) + Sq((y + .5f - cy - 1) / iry);
                Color32 c;
                if (ei <= 1)
                    c = Shade(white, .8f + (y - cy) / iry * .08f, x, y);
                else if (er <= 1)
                {
                    float ring = Mathf.Sqrt(Sq((x + .5f - cx) / (rx * .9f)) + Sq((y + .5f - cy) / (ry * .9f)));
                    c = Mathf.Abs(ring - 1) < .03f ? blue : Shade(white, .9f - nx * .08f - (ei < 1.12f ? .2f : 0), x, y);
                }
                else
                    c = Shade(white, .74f - nx * .2f - (y - cy - ry) / depth * .2f, x, y);
                a.Blend(x, y, c);
            }

            inside?.Invoke(a);
        }

        // ------------------------------------------------------------------ props

        /// <summary>A clear bottle of 식용유 with a green cap and a plain label (no brand).</summary>
        public static PixelSprite OilBottle => oilBottle ??= Make(16, 46, (x, y) =>
        {
            float half = y < 4 ? 2.5f : y < 9 ? 2.5f : y < 15 ? Mathf.Lerp(2.5f, 7, (y - 9) / 6f) : 7;
            if (Mathf.Abs(x - 7.5f) > half)
                return None;
            if (y < 4)
                return Sh(Ramp("#2a6a2a", "#3a8a3a", "#5aaa4a"), y < 2 ? .8f : .5f, x, y);
            Color32 c = y < 11 ? Mix(Hex("#e8ecd8"), OilC, .3f) : Shade(OilC, .74f - (x - 7.5f) / 8 * .3f, x, y);
            if (y > 22 && y < 34)
                c = y == 23 || y == 33 ? Hex("#c8a030") : Shade(Hex("#f4f0e0"), .86f, x, y);
            if (y > 26 && y < 30 && x > 3 && x < 12)
                c = Hex("#e8b830");
            if (x == 3 && y > 12)
                c = Mix(c, Hex("#ffffff"), .5f);
            return c;
        }, Out);

        /// <summary>A glass jar of 고추기름: red oil on top, dark chili sediment below, a red lid (no brand).</summary>
        public static PixelSprite ChiliJar => chiliJar ??= Make(20, 26, (x, y) =>
        {
            if (y < 5)
                return x < 1 || x > 18 ? None : Sh(Ramp("#8a1a10", "#b8301a", "#d8503a"), y < 2 ? .85f : .55f, x, y);
            if (x < 1 || x > 18)
                return None;
            if (x == 1 || x == 18 || y == 25)
                return Hex("#c8d0d4");
            Color32 c = y < 15 ? Shade(ChiliC, .72f - (x - 9.5f) / 10 * .2f, x, y) : Shade(Hex("#6a1a10"), .6f + (Hash(x, y) < .25f ? .3f : 0), x, y);
            if (y == 5 || y == 6)
                c = Mix(Hex("#e8ecec"), ChiliC, .3f);
            if (x == 3)
                c = Mix(c, Hex("#ffffff"), .45f);
            return c;
        }, Out);

        /// <summary>A wooden pepper mill.</summary>
        public static PixelSprite PepperMill => pepperMill ??= Make(12, 34, (x, y) =>
        {
            float half = y < 3 ? 1.5f : y < 6 ? 3 : y < 14 ? 4.5f : y < 17 ? 3.5f : 5;
            if (Mathf.Abs(x - 5.5f) > half)
                return None;
            Color32 wood = y < 6 ? Hex("#5a3418") : Hex("#8a5a30");
            if (y == 15 || y == 16)
                wood = KitchenArt.Steel[3];
            return Shade(wood, .78f - (x - 5.5f) / 6 * .3f, x, y);
        }, Out);

        private static PixelSprite oilBottle, chiliJar, pepperMill;

        /// <summary>A small glass of 전분물: cloudy white, settling at the bottom, with a spoon in it.</summary>
        public static void StarchCup(PixelCanvas a, float cx, float cy, float level)
        {
            a.Ellipse(cx + 3, cy + 15, 10, 3, Rgba(0, 0, 0, .3f));
            a.FillRect(cx - 9, cy - 8, 18, 23, Out);
            a.FillRect(cx - 8, cy - 7, 16, 21, Hex("#d8e2e6"));
            float top = cy + 13 - 18 * C01(level);
            for (int y = Mathf.CeilToInt(top); y < cy + 14; y++)
            for (int x = Mathf.RoundToInt(cx - 8); x < cx + 8; x++)
                a.Blend(x, y, Shade(y > cy + 10 ? Hex("#f8f8f4") : StarchC, .8f - (x - cx) / 8 * .2f, x, y));
            a.FillRect(cx - 7, cy - 7, 1, 20, Hex("#ffffff"), .6f);
            // The spoon.
            for (int i = 0; i < 18; i++)
                a.FillRect(Mathf.Round(cx + 2 + i * .35f), Mathf.Round(cy + 6 - i), 2, 1, i < 2 ? Out : KitchenArt.Steel[4]);
        }

        /// <summary>A plate with 대파 rings, a heap of grated 생강 and the garlic cloves still left (<paramref name="garlic"/> of 3).</summary>
        public static void AromaPlate(PixelCanvas a, float cx, float cy, bool pa, bool ginger, int garlic)
        {
            EggplantArt.Plate(a, cx, cy, 28, 12);
            if (pa)
                for (int i = 0; i < 18; i++)
                    TteokgukArt.PaRing(a, cx - 14 + (Hash(i, 3) - .5f) * 10, cy - 3 + (Hash(5, i) - .5f) * 7, Hash(i, 5) < .5f);
            if (ginger)
                for (int i = 0; i < 26; i++)
                {
                    int x = Mathf.RoundToInt(cx + 2 + (Hash(i, 8) - .5f) * 8), y = Mathf.RoundToInt(cy - 3 + (Hash(9, i) - .5f) * 5);
                    a.Blend(x, y, Shade(GingerC, Hash(i, 2) < .4f ? .95f : .7f, x, y));
                }

            for (int i = 0; i < garlic; i++)
                Clove(a, cx + 10 + (i % 2) * 6, cy - 5 + i * 3);
        }
    }
}
