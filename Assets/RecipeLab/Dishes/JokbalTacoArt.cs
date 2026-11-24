using System.Collections.Generic;
using UnityEngine;
using static FantasyClinaryArk.Px;

namespace FantasyClinaryArk
{
    /// <summary>What has gone into one taco so far, for <see cref="JokbalTacoArt.Taco"/>.</summary>
    internal struct TacoLook
    {
        public float Toast, Base, Pickle, SauceLines;
        public int Jokbal, Sauce; // Sauce 0 = 유자 라임 마요, 1 = 고추 라임 소스
    }

    /// <summary>
    /// B04 족발 타코 drawn like the rest of the kitchen: the pickling liquid coming up to a simmer, the red onion and
    /// its thin purple half-rings turning pink in the jar, the two sauces (유자 라임 마요, 고추 라임 소스), flour
    /// tortillas toasting with brown spots, shredded 적채, 루꼴라, glossy 족발 slices and the finished open tacos.
    /// No bottle or jar carries a brand.
    /// </summary>
    internal static class JokbalTacoArt
    {
        private static readonly Color32 Out = KitchenArt.Out;
        public static readonly Color32 Brine = Hex("#dfe8e4"), PinkBrine = Hex("#e07aa8"), OnionSkin = Hex("#7a1e52"), OnionFlesh = Hex("#f2e2ec"),
            TortillaC = Hex("#ecd6a4"), CabbageC = Hex("#7a2e78"), RocketC = Hex("#4f7f2c"), SkinC = Hex("#8a3e16"), PorkC = Hex("#c89478"),
            YuzuMayoC = Hex("#f2d88a"), ChiliLimeC = Hex("#c8963e"), LimeC = Hex("#62a83a"), YuzuC = Hex("#e8a030");

        public static Color32 Shade(Color32 c, float light, int x, int y) => DongpoArt.Shade(c, light, x, y);

        // ------------------------------------------------------------------ brine

        /// <summary>
        /// Small bubbles strung round the inside edge of the liquid in a <see cref="PuddingArt.Saucepan"/> drawn
        /// with the same size: a few at first (<paramref name="amount"/> about .3), a full ring at 1, bubbles all over
        /// once it boils hard (above 1.2).
        /// </summary>
        public static void EdgeBubbles(PixelCanvas a, float cx, float cy, float rx, float ry, float depth, float level, float amount, Color32 col, float time)
        {
            if (amount <= 0)
                return;
            float lv = Mathf.Clamp01(level);
            float lr = (rx - 4) * (.6f + .4f * lv), lry = (ry - 3.5f) * (.6f + .4f * lv), ly = cy + 1 + (1 - lv) * depth * .45f;
            int n = Mathf.RoundToInt(36 * Mathf.Min(1, amount));
            for (int i = 0; i < n; i++)
            {
                float ang = i / 36f * Mathf.PI * 2 + Hash(i, 3) * .2f;
                float clock = time * 2.2f + Hash(i, 9) * 3, ph = clock % 1;
                if (ph > .8f)
                    continue;
                float bx = cx + Mathf.Cos(ang) * (lr - 2.5f), by = ly + Mathf.Sin(ang) * (lry - 1.8f);
                float r = 1 + ph * 1.3f;
                a.Ellipse(bx, by, r + 1, (r + 1) * .75f, Hex("#5a6a70"));
                a.Ellipse(bx, by, r, r * .75f, Mix(col, Hex("#ffffff"), .6f));
                a.FillRect(Mathf.Round(bx - r * .4f), Mathf.Round(by - r * .4f), 1, 1, Hex("#ffffff"));
            }

            if (amount > 1.2f)
                for (int i = 0; i < 18; i++)
                {
                    float clock = time * 3 + i * .41f;
                    int cyc = Mathf.FloorToInt(clock);
                    float bx = cx + (Hash(i, cyc) - .5f) * lr * 1.4f, by = ly + (Hash(cyc, i) - .5f) * lry * 1.4f;
                    float r = 1 + (clock % 1) * 2;
                    a.Ellipse(bx, by, r + .7f, (r + .7f) * .7f, Shade(col, .4f, (int)bx, (int)by));
                    a.Ellipse(bx, by, r, r * .7f, Mix(col, Hex("#ffffff"), .45f));
                }
        }

        /// <summary>Wisps of steam rising from (<paramref name="cx"/>, <paramref name="cy"/>), stronger with <paramref name="heat"/>.</summary>
        public static void Steam(PixelCanvas a, float cx, float cy, float w, float heat, float time)
        {
            if (heat <= 0)
                return;
            for (int i = 0; i < 4; i++)
            {
                float ph = (time * .5f + i * .25f) % 1;
                float x = cx + (i - 1.5f) * w / 4 + Mathf.Sin(time * 2 + i) * 3, y = cy - ph * 28;
                a.Ellipse(x, y, 3 + ph * 4, 2 + ph * 2, Rgba(255, 255, 255, (1 - ph) * .22f * Mathf.Clamp01(heat)));
            }
        }

        // ------------------------------------------------------------------ red onion

        /// <summary>
        /// Half a red onion lying on its cut face, seen from above: a long dome from <paramref name="x0"/> to
        /// <paramref name="x1"/> with purple skin ribs; the end being cut at <paramref name="from"/> px shows its
        /// purple-and-white rings.
        /// </summary>
        public static void OnionHalf(PixelCanvas a, float x0, float x1, float cy, float r, float from)
        {
            float start = x0 + from;
            if (x1 - start < 1)
                return;
            float mid = (x0 + x1) / 2, half = (x1 - x0) / 2;
            for (int y = Mathf.FloorToInt(cy - r - 1); y <= cy + r + 1; y++)
            for (int x = Mathf.FloorToInt(start) - 1; x <= x1 + 1; x++)
            {
                float u = (x + .5f - mid) / half;
                float w = r * Mathf.Sqrt(Mathf.Max(0, 1 - u * u * u * u));
                float v = (y + .5f - cy) / Mathf.Max(1, w);
                bool inside = x >= start && Mathf.Abs(v) <= 1 && Mathf.Abs(u) <= 1;
                if (!inside)
                {
                    float u2 = (x + .5f - mid) / (half + 1);
                    float w2 = (r + 1) * Mathf.Sqrt(Mathf.Max(0, 1 - u2 * u2 * u2 * u2));
                    if (x >= start - 1 && Mathf.Abs(y + .5f - cy) <= w2 && Mathf.Abs(u2) <= 1)
                        a.Blend(x, y, Out);
                    continue;
                }

                Color32 c;
                if (x < start + 2)
                {
                    // The cut face: rings of purple skin between white flesh.
                    float ring = Mathf.Abs(v) * 5;
                    bool skin = ring - Mathf.Floor(ring) < .3f;
                    c = skin ? Shade(OnionSkin, .7f, x, y) : Shade(OnionFlesh, .85f, x, y);
                }
                else
                {
                    float light = .7f - v * .22f - Mathf.Abs(u) * .1f;
                    if ((int)(v * 6 + 6) % 2 == 0)
                        light -= .08f;
                    if (v < -.4f && v > -.7f)
                        light += .14f;
                    c = Shade(OnionSkin, light, x, y);
                }

                a.Blend(x, y, c);
            }
        }

        /// <summary>A thin half-ring of red onion; pickled ones (<paramref name="pink"/> 1) go magenta-pink all through.</summary>
        public static void OnionArc(PixelCanvas a, float x, float y, float r, int seed, float pink)
        {
            float start = Hash(seed, 2) * Mathf.PI, span = Mathf.PI * (.6f + Hash(seed, 4) * .6f);
            Color32 edge = Mix(OnionSkin, Hex("#c83a7a"), pink), flesh = Mix(OnionFlesh, Hex("#f0a0c8"), pink);
            for (int i = 0; i <= r * 4; i++)
            {
                float ang = start + span * i / (r * 4);
                float px = x + Mathf.Cos(ang) * r, py = y + Mathf.Sin(ang) * r * .6f;
                a.Blend(Mathf.RoundToInt(px), Mathf.RoundToInt(py) + 1, Out, .7f);
                a.Blend(Mathf.RoundToInt(px), Mathf.RoundToInt(py) - 1, Out, .35f);
                a.Blend(Mathf.RoundToInt(px), Mathf.RoundToInt(py), Shade(edge, .72f, (int)px, (int)py));
                float ix = x + Mathf.Cos(ang) * (r - 1), iy = y + Mathf.Sin(ang) * (r - 1) * .6f;
                a.Blend(Mathf.RoundToInt(ix), Mathf.RoundToInt(iy), Shade(flesh, .88f, (int)ix, (int)iy));
                float jx = x + Mathf.Cos(ang) * (r - 2), jy = y + Mathf.Sin(ang) * (r - 2) * .6f;
                a.Blend(Mathf.RoundToInt(jx), Mathf.RoundToInt(jy), Shade(edge, .55f, (int)jx, (int)jy), .6f);
            }
        }

        public static void OnionPile(PixelCanvas a, float cx, float cy, int n, float pink)
        {
            for (int i = 0; i < n; i++)
                OnionArc(a, cx + (Hash(i, 21) - .5f) * (16 + n * 1.2f), cy + (Hash(23, i) - .5f) * (7 + n * .4f), 5 + Hash(i, 25) * 3, i, pink);
        }

        /// <summary>
        /// A glass jar seen from the side, base at <paramref name="by"/>: onion slices showing through the glass,
        /// the liquid to <paramref name="liquid"/> (0-1) in <paramref name="col"/>, and a lid when <paramref name="lid"/>.
        /// </summary>
        public static void Jar(PixelCanvas a, float cx, float by, float w, float h, int onion, float liquid, Color32 col, float pink, bool lid, float frost = 0)
        {
            float x0 = Mathf.Round(cx - w / 2), top = by - h;
            a.Ellipse(cx + 4, by + 1, w / 2 + 3, 3, Rgba(0, 0, 0, .28f));
            bool In(int x, int y)
            {
                if (x < x0 || x >= x0 + w || y < top || y >= by)
                    return false;
                // Rounded shoulders and base corners.
                float dx = Mathf.Min(x - x0, x0 + w - 1 - x), dy = Mathf.Min(y - top, by - 1 - y);
                return !(dx < 3 && dy < 3 && Sq(3 - dx) + Sq(3 - dy) > 9);
            }

            for (int y = (int)top - 1; y <= by; y++)
            for (int x = (int)x0 - 1; x <= x0 + w; x++)
                if (!In(x, y) && (In(x - 1, y) || In(x + 1, y) || In(x, y - 1) || In(x, y + 1)))
                    a.Blend(x, y, Out);
            for (int y = (int)top; y < by; y++)
            for (int x = (int)x0; x < x0 + w; x++)
                if (In(x, y))
                    a.Blend(x, y, Hex("#dceaee"), .16f);
            // The onion packed in, most of the way up; the liquid over and between it.
            float onionTop = by - 3 - Mathf.Min(h - 12, (h - 12) * Mathf.Clamp01(onion / 18f));
            float fillTop = by - 2 - (h - 8) * Mathf.Clamp01(liquid);
            if (onion > 0)
                for (int i = 0; i < 26 + onion * 2; i++)
                {
                    float px = x0 + 6 + Hash(i, 31) * (w - 12), py = onionTop + 3 + Hash(33, i) * (by - 6 - onionTop);
                    OnionArc(a, px, py, 4 + Hash(i, 35) * 3, i, pink);
                }

            if (liquid > 0)
                for (int y = Mathf.CeilToInt(fillTop); y < by - 1; y++)
                for (int x = (int)x0 + 1; x < x0 + w - 1; x++)
                    if (In(x, y))
                        a.Blend(x, y, col, y == Mathf.CeilToInt(fillTop) ? .8f : .3f);
            // Glass: a bright stripe down the left, a dimmer one right, the rim at the top.
            a.FillRect(x0 + 3, top + 5, 2, h - 10, Rgba(255, 255, 255, .5f));
            a.FillRect(x0 + 6, top + 8, 1, h / 3, Rgba(255, 255, 255, .3f));
            a.FillRect(x0 + w - 4, top + 5, 1, h - 10, Rgba(255, 255, 255, .25f));
            a.FillRect(x0 + 2, top, w - 4, 2, Rgba(230, 240, 244, .55f));
            if (frost > 0)
                for (int y = (int)top + 2; y < by - 1; y++)
                for (int x = (int)x0; x < x0 + w; x++)
                    if (Hash(x * 3, y * 5) < frost * .25f)
                        a.Blend(x, y, Hex("#ffffff"), .5f);
            if (!lid)
                return;
            a.FillRect(x0 - 2, top - 6, w + 4, 7, Out);
            a.FillRect(x0 - 1, top - 5, w + 2, 5, Sh(KitchenArt.Steel, .78f, 0, 0));
            a.FillRect(x0 - 1, top - 5, w + 2, 1, KitchenArt.Steel[4]);
            for (int x = (int)x0; x < x0 + w; x += 3)
                a.FillRect(x, top - 3, 1, 2, Sh(KitchenArt.Steel, .5f, 0, 0));
        }

        // ------------------------------------------------------------------ sauces

        /// <summary>
        /// The 유자 라임 마요 in its bowl: a mound of mayonnaise, an amber puddle of 유자청 with peel shreds, drops of lime
        /// juice and pepper specks, all becoming one pale yellow cream with peel flecks as it is <paramref name="mixed"/>.
        /// </summary>
        public static void YuzuMayo(PixelCanvas a, float cx, float cy, float rx, float ry, float mayo, float yuzu, float lime, float pepper, float mixed)
        {
            if (mayo <= 0 && yuzu <= 0)
                return;
            float m = Mathf.Clamp01(mixed);
            float mr = rx * Mathf.Sqrt(Mathf.Clamp01(mayo / 100f)) * .75f, mry = ry * Mathf.Sqrt(Mathf.Clamp01(mayo / 100f)) * .75f;
            Color32 mixedC = Mix(Hex("#f6ecc8"), YuzuMayoC, Mathf.Clamp01(yuzu / 30f));
            float total = Mathf.Max(mr, rx * .3f * Mathf.Clamp01(yuzu / 30f));
            for (int y = Mathf.FloorToInt(cy - ry); y <= cy + ry; y++)
            for (int x = Mathf.FloorToInt(cx - rx); x <= cx + rx; x++)
            {
                float nx = (x + .5f - cx) / Mathf.Max(1, mr), ny = (y + .5f - cy) / Mathf.Max(1, mry);
                float e = nx * nx + ny * ny;
                // The 유자청 sits as a puddle to the front right until it is folded in.
                float yx = (x + .5f - cx - rx * .3f * (1 - m)) / (rx * .34f), yy = (y + .5f - cy - ry * .2f * (1 - m)) / (ry * .34f);
                bool jam = yuzu > 0 && yx * yx + yy * yy <= Mathf.Clamp01(yuzu / 30f) && m < .95f;
                if (e > 1 && !jam)
                    continue;
                Color32 c;
                float light = .7f - nx * .1f - ny * .12f + (e < .2f ? .08f : 0);
                if (jam && (e > 1 || Vn(x / 4f, y / 3f) > m * 1.2f))
                {
                    c = Shade(YuzuC, .62f - yy * .1f, x, y);
                    if ((x * 3 + y * 7) % 11 == 0)
                        c = Hex("#f8d070");
                }
                else
                {
                    Color32 raw = Hex("#f8f0d4");
                    c = Shade(Mix(raw, mixedC, m), light, x, y);
                    // Swirls of the not-yet-mixed parts while it is folded.
                    if (m > 0 && m < .9f && Mathf.Abs(Vn(x / 5f + m * 3, y / 3f) - .5f) < .06f)
                        c = Shade(YuzuC, .7f, x, y);
                }

                if (m > .5f && Hash(x * 7, y * 3) < .025f * Mathf.Clamp01(yuzu / 30f))
                    c = Hex("#e88a1a");
                if (pepper > 0 && Hash(x * 11, y * 13) < .012f * pepper)
                    c = Hex("#2a2420");
                a.Blend(x, y, c);
            }

            // Lime juice beads not yet stirred in.
            for (int i = 0; i < lime * (1 - m); i++)
            {
                float px = cx + (Hash(i, 51) - .5f) * mr * 1.2f, py = cy + (Hash(53, i) - .5f) * mry * 1.1f;
                a.FillRect(Mathf.Round(px), Mathf.Round(py), 2, 1, Hex("#e8f0b0"));
            }
        }

        /// <summary>
        /// The 고추 라임 소스 in a small bowl: lime juice, darker as the fish sauce goes in, sugar settling until it is
        /// stirred, green and red chili and garlic bits floating.
        /// </summary>
        public static void ChiliLime(PixelCanvas a, float cx, float cy, float rx, float ry, float lime, float fish, float sugar, float bits, float mixed, float time)
        {
            float vol = lime + fish;
            if (vol <= 0)
                return;
            float k = Mathf.Sqrt(Mathf.Clamp01(vol / 60f));
            float lr = rx * (.45f + .55f * k), lry = ry * (.45f + .55f * k);
            Color32 c0 = Mix(Hex("#e4ecb4"), ChiliLimeC, Mathf.Clamp01(fish / 20f));
            for (int y = Mathf.FloorToInt(cy - lry); y <= cy + lry; y++)
            for (int x = Mathf.FloorToInt(cx - lr); x <= cx + lr; x++)
            {
                float e = Sq((x + .5f - cx) / lr) + Sq((y + .5f - cy) / lry);
                if (e > 1)
                    continue;
                Color32 c = Shade(c0, .6f + (e > .8f ? -.1f : 0) - (y - cy) / lry * .06f, x, y);
                if (sugar > 0 && e < .35f && mixed < .7f && Hash(x * 5, y * 7) < .5f * (1 - mixed))
                    c = Mix(c, Hex("#fffaf0"), .6f);
                if (Mathf.Abs(Vn(x / 6f + time * .4f, y / 2f) - .5f) < .02f)
                    c = Mix(c, Hex("#ffffff"), .4f);
                a.Blend(x, y, c, .92f);
            }

            for (int i = 0; i < bits * 18; i++)
            {
                float ang = Hash(i, 61) * Mathf.PI * 2, d = Mathf.Sqrt(Hash(63, i)) * (mixed > .5f ? .85f : .35f);
                float px = cx + Mathf.Cos(ang) * d * lr + (mixed > .5f ? 0 : lr * .2f), py = cy + Mathf.Sin(ang) * d * lry;
                Color32 bc = i % 5 == 0 ? Hex("#f4ead0") : i % 3 == 0 ? Hex("#c83a2a") : Hex("#3f7a2a");
                a.FillRect(Mathf.Round(px), Mathf.Round(py), 1, 1, bc);
                a.Blend(Mathf.RoundToInt(px) + 1, Mathf.RoundToInt(py), Shade(bc, .5f, 0, 0));
            }
        }

        /// <summary>The chili and the half garlic clove on the board, finer and spread wider as they are minced.</summary>
        public static void Minced(PixelCanvas a, float cx, float cy, float fine)
        {
            if (fine <= .05f)
            {
                // Whole: a green 청양고추 lying across and a half clove.
                for (int x = 0; x < 46; x++)
                {
                    float t = x / 46f;
                    int th = t > .9f ? 2 : 4;
                    int y0 = Mathf.RoundToInt(cy - 8 + Mathf.Sin(t * 2.2f) * 2);
                    a.FillRect(cx - 30 + x, y0 - 1, 1, th + 2, Out);
                    for (int j = 0; j < th; j++)
                        a.Blend((int)(cx - 30 + x), y0 + j, Shade(Hex("#3f8a2a"), j == 0 ? .9f : j == th - 1 ? .45f : .66f, x, j));
                }

                a.FillRect(cx - 33, cy - 9, 4, 4, Out);
                a.FillRect(cx - 32, cy - 8, 2, 2, Hex("#5a7a3a"));
                a.Blit(PizzaArt.Garlic, cx + 18, cy - 4);
                return;
            }

            int n = (int)(12 + fine * 60);
            float spread = 10 + fine * 14;
            for (int i = 0; i < n; i++)
            {
                float px = cx + (Hash(i, 71) - .5f) * spread * 2, py = cy + (Hash(73, i) - .5f) * spread * .7f;
                int s = fine > .7f ? 1 : Hash(i, 75) < .5f ? 2 : 1;
                bool garlic = i % 6 == 0, seed = i % 4 == 1;
                Color32 c = garlic ? Hex("#f4ead0") : seed ? Hex("#e8e0b0") : Hex("#3f8a2a");
                a.FillRect(Mathf.Round(px) - 1, Mathf.Round(py) - 1, s + 2, s + 2, Out, .5f);
                a.FillRect(Mathf.Round(px), Mathf.Round(py), s, s, c);
            }
        }

        // ------------------------------------------------------------------ tortilla, cabbage, rocket, 족발

        /// <summary>
        /// A flour tortilla seen from above: pale and soft raw, brown freckles spreading as that face toasts
        /// (<paramref name="toast"/> 1 = about 20초), dark scorch spots past 1.5.
        /// </summary>
        public static void Tortilla(PixelCanvas a, float cx, float cy, float rx, float ry, float toast, int seed)
        {
            a.Ellipse(cx + 2, cy + 3, rx, ry, Rgba(0, 0, 0, .22f));
            for (int y = Mathf.FloorToInt(cy - ry - 1); y <= cy + ry + 1; y++)
            for (int x = Mathf.FloorToInt(cx - rx - 1); x <= cx + rx + 1; x++)
            {
                float nx = (x + .5f - cx) / rx, ny = (y + .5f - cy) / ry;
                float e = nx * nx + ny * ny, edge = 1 + (Vn(x / 4f + seed, y / 3f) - .5f) * .06f;
                if (e > edge)
                {
                    if (e < edge + .09f)
                        a.Blend(x, y, Out, .85f);
                    continue;
                }

                float light = .74f - ny * .08f - nx * .05f + (e > .85f ? -.06f : 0);
                Color32 c = Shade(TortillaC, light, x, y);
                // Freckles: little bubbles that brown first, then wider patches.
                float spot = Vn(x / 2.2f + seed * 3, y / 1.8f);
                float big = Vn(x / 6f + seed, y / 4f + 7);
                float t = Mathf.Clamp(toast, 0, 2);
                if (spot > 1 - t * .22f)
                    c = Shade(Mix(Hex("#c89048"), Hex("#6a3a18"), Mathf.Clamp01((spot - (1 - t * .22f)) * 6 + (t - 1) * .5f)), light, x, y);
                else if (big > 1.1f - t * .3f)
                    c = Shade(Mix(TortillaC, Hex("#d8a860"), .5f), light, x, y);
                if (t > 1.5f && spot > 1 - (t - 1.5f) * .3f)
                    c = Shade(Hex("#2e1a10"), .5f, x, y);
                a.Blend(x, y, c);
            }
        }

        /// <summary>A wedge of red cabbage on the board, cut back to <paramref name="from"/> px: dark purple leaves, white veins.</summary>
        public static void Cabbage(PixelCanvas a, float x0, float x1, float cy, float r, float from)
        {
            float start = x0 + from;
            if (x1 - start < 1)
                return;
            // Half a head cut through the core, lying cut face up: an oval face whose white leaf layers wave
            // round the core at the right; a band of the outer leaf shows along the front.
            float mx = (x0 + x1) / 2, hx = (x1 - x0) / 2, core = x1 - hx * .25f;
            for (int y = Mathf.FloorToInt(cy - r - 1); y <= cy + r + 5; y++)
            for (int x = Mathf.FloorToInt(start) - 1; x <= x1 + 1; x++)
            {
                float u = (x + .5f - mx) / hx, v = (y + .5f - cy) / r;
                bool face = x >= start && u * u + v * v <= 1;
                bool side = x >= start && !face && Mathf.Abs(u) <= 1 && y + .5f > cy && u * u + Sq((y + .5f - cy - 4) / r) <= 1;
                if (!face && !side)
                {
                    float u2 = (x + .5f - mx) / (hx + 1), v2 = (y + .5f - cy) / (r + 1);
                    if (x >= start - 1 && (u2 * u2 + v2 * v2 <= 1 || y + .5f > cy && Mathf.Abs(u2) <= 1 && u2 * u2 + Sq((y + .5f - cy - 4) / (r + 1)) <= 1))
                        a.Blend(x, y, Out);
                    continue;
                }

                Color32 c;
                if (side)
                    c = Shade(CabbageC, .42f - u * .1f, x, y);
                else
                {
                    float dx = (x + .5f - core) / hx, dy = (y + .5f - cy) / r;
                    float d = Mathf.Sqrt(dx * dx * .7f + dy * dy * 1.3f);
                    float layer = d * 9 + Mathf.Sin(Mathf.Atan2(dy, dx) * 5 + d * 4) * .6f;
                    float f = layer - Mathf.Floor(layer);
                    bool white = f < .28f || d < .12f;
                    float light = .7f - v * .14f - u * .06f;
                    c = white ? Shade(Hex("#f2e6f2"), light + .12f, x, y) : Shade(CabbageC, light, x, y);
                    if (x < start + 1.5f)
                        c = Mix(c, Hex("#ffffff"), .25f);
                }

                a.Blend(x, y, c);
            }
        }

        /// <summary>One curl of shredded red cabbage: a short purple line with a white edge.</summary>
        public static void Shred(PixelCanvas a, float x, float y, int seed)
        {
            float ang = Hash(seed, 81) * Mathf.PI;
            int len = 3 + (int)(Hash(83, seed) * 3);
            for (int i = 0; i < len; i++)
            {
                int px = Mathf.RoundToInt(x + Mathf.Cos(ang) * i), py = Mathf.RoundToInt(y + Mathf.Sin(ang) * i * .6f);
                a.Blend(px, py + 1, Out, .5f);
                a.Blend(px, py, Shade(i == 0 ? Hex("#e8d0ec") : CabbageC, .75f, px, py));
            }
        }

        public static void ShredPile(PixelCanvas a, float cx, float cy, int n)
        {
            for (int i = 0; i < n * 3; i++)
                Shred(a, cx + (Hash(i, 85) - .5f) * (14 + n * 1.6f), cy + (Hash(87, i) - .5f) * (6 + n * .6f), i);
        }

        /// <summary>A 루꼴라 leaf: a dark green stem-and-lobes shape about <paramref name="s"/> px long.</summary>
        public static void Rocket(PixelCanvas a, float x, float y, float s, int seed)
        {
            float ang = (Hash(seed, 91) - .5f) * 2.4f;
            float ca = Mathf.Cos(ang), sa = Mathf.Sin(ang);
            for (int i = 0; i < s; i++)
            {
                float t = i / s;
                float px = x + ca * i, py = y + sa * i * .6f;
                // Lobes stick out on alternate sides; the leaf widens to its rounded tip.
                float width = t > .7f ? 2.2f : (i % 4 < 2 ? 1.8f : .6f);
                for (int j = -2; j <= 2; j++)
                {
                    if (Mathf.Abs(j) > width)
                        continue;
                    int qx = Mathf.RoundToInt(px - sa * j * .8f), qy = Mathf.RoundToInt(py + ca * j * .6f);
                    a.Blend(qx, qy, Shade(RocketC, j == 0 ? .5f : j < 0 ? .82f : .62f, qx, qy));
                }
            }
        }

        /// <summary>
        /// A slice of 족발 seen from above at a slant: a band of glossy dark amber skin along the top, a thin white
        /// layer of fat, then pinkish-brown meat.
        /// </summary>
        public static void Jokbal(PixelCanvas a, float cx, float cy, float w, float h, int seed)
        {
            float x0 = Mathf.Round(cx - w / 2), y0 = Mathf.Round(cy - h / 2);
            for (int y = -1; y <= h; y++)
            for (int x = -1; x <= w; x++)
            {
                float u = (x + .5f) / w, v = (y + .5f) / h;
                // A gently rounded oblong, a little thicker on the skin side.
                float shape = Sq(u * 2 - 1) + Sq((v * 2 - 1) * (v < .5f ? .9f : 1.1f));
                if (shape > 1 + (Hash(x + seed, y) - .5f) * .1f)
                {
                    if (shape < 1.35f)
                        a.Blend((int)x0 + x, (int)y0 + y, Out, .85f);
                    continue;
                }

                Color32 c;
                float light;
                if (v < .38f)
                {
                    c = SkinC;
                    light = .58f + (v < .16f ? .24f : 0) + (Hash(x * 3 + seed, y) < .1f ? .14f : 0) - Mathf.Abs(u - .5f) * .15f;
                    if (v < .1f && u > .2f && u < .55f)
                        c = Mix(c, Hex("#f8d8a0"), .5f);
                }
                else if (v < .48f)
                {
                    c = Hex("#efe0c4");
                    light = .7f;
                }
                else
                {
                    c = PorkC;
                    light = .62f - (v - .42f) * .3f + (Vn(x / 2f + seed, y / 2f) - .5f) * .2f;
                    if (Hash(x * 5, y * 7 + seed) < .06f)
                        c = Hex("#a86a50");
                }

                a.Blend((int)x0 + x, (int)y0 + y, Shade(c, light, (int)x0 + x, (int)y0 + y));
            }
        }

        // ------------------------------------------------------------------ the taco

        /// <summary>
        /// One open taco seen from above: the toasted tortilla, a bed of shredded 적채 and 루꼴라 across the middle,
        /// 족발 slices, pink pickled onion and the sauce drizzled over (유자 라임 마요 in pale yellow zigzags, 고추
        /// 라임 소스 in glossy drops with chili bits).
        /// </summary>
        public static void Taco(PixelCanvas a, float cx, float cy, float rx, float ry, TacoLook l, int seed)
        {
            Tortilla(a, cx, cy, rx, ry, l.Toast, seed);
            float k = rx / 36;
            if (l.Base > 0)
            {
                // A shadow under the heap of filling, then the 적채 and 루꼴라 bed across the middle.
                TangsuyukArt.Soft(a, cx + 1, cy + 3, rx * .72f, ry * .42f, Hex("#5a3a1a"), .3f * l.Base);
                int n = (int)(110 * l.Base * k);
                for (int i = 0; i < n; i++)
                {
                    float ang = Hash(i, seed) * Mathf.PI * 2, d = Mathf.Sqrt(Hash(seed, i));
                    Shred(a, cx + Mathf.Cos(ang) * d * rx * .8f, cy + Mathf.Sin(ang) * d * ry * .5f, i + seed);
                }

                for (int i = 0; i < 9 * l.Base; i++)
                    Rocket(a, cx + (Hash(i, seed + 3) - .5f) * rx * 1.25f, cy - ry * .12f + (Hash(seed + 5, i) - .5f) * ry * .55f, 11 * k, i + seed);
            }

            for (int i = 0; i < l.Jokbal; i++)
            {
                float jx = l.Jokbal == 1 ? cx : cx - rx * .36f + i * rx * .72f / Mathf.Max(1, l.Jokbal - 1);
                Jokbal(a, jx, cy - 2 + (i % 2) * 4, 21 * k, 13 * k, i + seed);
            }

            // A few 루꼴라 leaves tucked in between the slices.
            if (l.Base > 0 && l.Jokbal > 0)
                for (int i = 0; i < 4; i++)
                    Rocket(a, cx - rx * .5f + i * rx * .33f, cy + ry * .14f - (i % 2) * ry * .3f, 10 * k, i + seed + 20);
            for (int i = 0; i < 12 * l.Pickle; i++)
                OnionArc(a, cx + (Hash(i, seed + 7) - .5f) * rx * 1.15f, cy + (Hash(seed + 9, i) - .5f) * ry * .5f - 3, (4 + Hash(i, seed) * 2) * k, i + seed, 1);

            if (l.SauceLines <= 0)
                return;
            if (l.Sauce == 0)
            {
                // A zigzag of pale yellow mayo across the filling.
                int lines = Mathf.CeilToInt(l.SauceLines * 3);
                for (int j = 0; j < lines; j++)
                {
                    float frac = Mathf.Clamp01(l.SauceLines * 3 - j);
                    for (float t = 0; t < frac; t += .02f)
                    {
                        float px = cx - rx * .7f + t * rx * 1.4f, py = cy - ry * .32f + j * ry * .3f + Mathf.Sin(t * Mathf.PI * 5 + j) * ry * .12f;
                        a.FillRect(Mathf.Round(px) - 1, Mathf.Round(py), 3, 2, Out, .2f);
                        a.FillRect(Mathf.Round(px), Mathf.Round(py), 2, 1, Shade(YuzuMayoC, .9f, (int)px, (int)py));
                        if (Hash((int)(t * 50), j) < .08f)
                            a.FillRect(Mathf.Round(px), Mathf.Round(py), 1, 1, Hex("#e88a1a"));
                    }
                }
            }
            else
            {
                // Drops of the thin chili-lime sauce pooling between the slices, chili bits in them.
                int drops = (int)(14 * l.SauceLines);
                for (int i = 0; i < drops; i++)
                {
                    float px = cx + (Hash(i, seed + 11) - .5f) * rx * 1.2f, py = cy + (Hash(seed + 13, i) - .5f) * ry * .55f;
                    TangsuyukArt.Soft(a, px, py, 2.6f, 1.6f, ChiliLimeC, .75f);
                    a.FillRect(Mathf.Round(px - 1), Mathf.Round(py - 1), 1, 1, Hex("#fff4d0"));
                    a.FillRect(Mathf.Round(px + 1), Mathf.Round(py), 1, 1, i % 2 == 0 ? Hex("#c83a2a") : Hex("#3f7a2a"));
                }
            }
        }

        // ------------------------------------------------------------------ props

        private static PixelSprite vinegar, fishSauce, yuzuJar, mill, salt;

        private static PixelSprite BottleOf(int w, int h, Color32 liquid, Color32 cap, float fill) => Make(w, h, (x, y) =>
        {
            float cx = w / 2f - .5f;
            float neckW = w * .22f, bodyW = w / 2f - 1;
            float t = (float)y / h;
            float half = t < .12f ? neckW : t < .3f ? Mathf.Lerp(neckW, bodyW, (t - .12f) / .18f) : bodyW;
            if (Mathf.Abs(x - cx) > half)
                return None;
            if (t < .1f)
                return Sh(Ramp("#1a1a20", "#3a3a44", "#5a5a68"), x < cx ? .7f : .4f, x, y);
            float u = (x - cx) / half;
            Color32 glass = Rgba(200, 220, 225, 1);
            bool full = t > 1 - fill;
            Color32 c = full ? Shade(liquid, .62f - u * .2f, x, y) : Mix(glass, Hex("#8aa0a8"), .3f);
            if (Mathf.Abs(u + .5f) < .14f)
                c = Mix(c, Hex("#ffffff"), .5f);
            return c;
        }, Out);

        public static PixelSprite Vinegar => vinegar ??= BottleOf(16, 44, Hex("#e8ecd8"), Hex("#2a2a30"), .8f);
        public static PixelSprite FishSauce => fishSauce ??= BottleOf(14, 38, Hex("#a8641c"), Hex("#2a2a30"), .75f);

        /// <summary>A jar of 유자청: amber jam with peel shreds behind the glass, a plain lid.</summary>
        public static PixelSprite YuzuJar => yuzuJar ??= Make(24, 26, (x, y) =>
        {
            if (y < 5)
                return x > 1 && x < 22 ? Sh(Ramp("#c8a040", "#e8c060", "#f8e090"), y < 2 ? .8f : .5f, x, y) : None;
            if (x < 1 || x > 22)
                return None;
            Color32 c = Shade(YuzuC, .6f - (x - 12) / 12f * .2f, x, y);
            if ((x * 5 + y * 3) % 9 == 0)
                c = Hex("#f8d070");
            if (x == 3 || x == 4)
                c = Mix(c, Hex("#ffffff"), .45f);
            return c;
        }, Out);

        /// <summary>A wooden pepper mill.</summary>
        public static PixelSprite Mill => mill ??= Make(12, 34, (x, y) =>
        {
            float half = y < 6 ? 3 : y < 10 ? 5 : y < 28 ? 4 + (y > 18 ? 1 : 0) : 5;
            if (Mathf.Abs(x - 5.5f) > half)
                return None;
            if (y < 3)
                return Sh(KitchenArt.Steel, .8f, x, y);
            return Sh(KitchenArt.Wood, .7f - (x - 5.5f) / 6 * .3f - (y > 27 ? .15f : 0), x, y);
        }, Out);

        public static PixelSprite Salt => salt ??= Make(26, 16, (x, y) =>
        {
            float e = Sq((x + .5f - 13) / 13) + Sq((y + .5f - 6) / 6);
            if (y < 6 && e > 1 || y >= 6 && Mathf.Abs(x + .5f - 13) > 12 - (y - 6) * .4f)
                return None;
            if (y < 6 && Sq((x + .5f - 13) / 11) + Sq((y + .5f - 6) / 4.5f) < 1)
                return Shade(Hex("#fbfaf4"), .9f - (Hash(x, y) < .3f ? .15f : 0), x, y);
            return Shade(Hex("#d8dcd8"), .7f - (x - 13) / 13f * .2f, x, y);
        }, Out);

        /// <summary>Half a lime, cut face up: green rind, pale segmented flesh; squeezed ones are flattened and duller.</summary>
        public static void Lime(PixelCanvas a, float cx, float cy, float squeezed)
        {
            float rx = 8, ry = 5.5f * (1 - squeezed * .3f);
            a.Ellipse(cx + 1, cy + 3, rx, ry, Rgba(0, 0, 0, .25f));
            a.Ellipse(cx, cy + 2, rx + 1, ry + 1, Out);
            a.Ellipse(cx, cy + 2, rx, ry, Shade(LimeC, .45f, 0, 0));
            a.Ellipse(cx, cy, rx + 1, ry + 1, Out);
            a.Ellipse(cx, cy, rx, ry, Shade(LimeC, .7f, 0, 0));
            Color32 flesh = Mix(Hex("#dcecaa"), Hex("#b8c88a"), squeezed);
            a.Ellipse(cx, cy, rx - 1.5f, ry - 1.2f, flesh);
            for (int i = 0; i < 8; i++)
            {
                float ang = i / 8f * Mathf.PI * 2;
                a.FillRect(Mathf.Round(cx + Mathf.Cos(ang) * (rx - 3)), Mathf.Round(cy + Mathf.Sin(ang) * (ry - 2.5f)), 1, 1, Hex("#f4f8e0"));
            }

            a.FillRect(cx, cy, 1, 1, Hex("#f4f8e0"));
        }

        /// <summary>The bowl the 족발 slices wait on.</summary>
        public static void JokbalPlate(PixelCanvas a, float cx, float cy, int n)
        {
            EggplantArt.Plate(a, cx, cy, 30, 16);
            for (int i = 0; i < n; i++)
                Jokbal(a, cx - 12 + (i % 3) * 12, cy - 5 + (i / 3) * 7, 16, 10, i);
        }

        /// <summary>A small white sauce bowl with the 유자 라임 마요 or the 고추 라임 소스 in it.</summary>
        public static void SauceCup(PixelCanvas a, float cx, float cy, int kind, float level)
        {
            a.Ellipse(cx + 2, cy + 6, 18, 6, Rgba(0, 0, 0, .3f));
            a.Ellipse(cx, cy + 4, 18, 8, Out);
            a.Ellipse(cx, cy + 4, 17, 7, Shade(YukhoeArt.PlateC, .6f, 0, 0));
            a.Ellipse(cx, cy, 18, 8, Out);
            a.Ellipse(cx, cy, 17, 7, Shade(YukhoeArt.PlateC, .9f, 0, 0));
            if (level <= 0)
                return;
            float s = .5f + .5f * Mathf.Clamp01(level);
            if (kind == 0)
                YuzuMayo(a, cx, cy + .5f, 18 * s, 8 * s, 100, 30, 0, 1, 1);
            else
                ChiliLime(a, cx, cy + .5f, 14 * s, 5.5f * s, 40, 20, 15, 1, 1, 0);
        }
    }
}
