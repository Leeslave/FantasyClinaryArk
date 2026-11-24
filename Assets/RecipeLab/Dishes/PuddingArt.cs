using System.Collections.Generic;
using UnityEngine;
using static FantasyClinaryArk.Px;

namespace FantasyClinaryArk
{
    /// <summary>
    /// C26 일본식 커스터드 푸딩 drawn like the rest of the kitchen: the small saucepan with the caramel going from
    /// clear syrup to amber, the milk warming with a thermometer in it, glass pudding cups seen from the side with
    /// the caramel and custard layers, the water-bath pan, and the unmoulded pudding with caramel running down.
    /// </summary>
    internal static class PuddingArt
    {
        private static readonly Color32 Out = KitchenArt.Out, Cream = Hex("#fff6e4");
        public static readonly Color32 Custard = Hex("#f6dc8c"), CustardSet = Hex("#efc66a"), MilkC = Hex("#fbf8f0"), Egg = Hex("#f4c43a"),
            WaterC = Hex("#cfe6ee");
        private static readonly Color32 Glass = Hex("#d4e8ee");

        public static Color32 Shade(Color32 c, float light, int x, int y) => DongpoArt.Shade(c, light, x, y);

        /// <summary>Caramel colour: clear syrup (0) → gold → amber (.85) → bitter dark (1.2+).</summary>
        public static Color32 Caramel(float cook)
        {
            if (cook < .4f)
                return Mix(Hex("#f4eedc"), Hex("#ecc464"), cook / .4f);
            if (cook < .85f)
                return Mix(Hex("#ecc464"), Hex("#a8561a"), (cook - .4f) / .45f);
            return Mix(Hex("#a8561a"), Hex("#2e0e04"), Mathf.Clamp01((cook - .85f) / .4f));
        }

        // ------------------------------------------------------------------ stove

        /// <summary>A small burner: dark grate shadow and a ring of blue-tipped flames sized to the pot on it.</summary>
        public static void Burner(PixelCanvas a, float cx, float cy, float rx, float ry, bool on, float time)
        {
            a.Ellipse(cx + 3, cy + 10, rx + 8, ry + 8, Rgba(10, 6, 6, .45f));
            if (!on)
                return;
            a.Ellipse(cx, cy + 6, rx + 26, ry + 20, Rgba(255, 140, 50, .07f));
            const int flames = 16;
            for (int i = 0; i < flames; i++)
            {
                float angle = Mathf.PI * (.08f + .84f * i / (flames - 1));
                float ex = cx + Mathf.Cos(angle) * (rx + 6), ey = cy + 8 + Mathf.Sin(angle) * (ry + 6);
                int h = 2 + (Mathf.Sin(time * 22 + i * 1.7f) > 0 ? 1 : 0) + (int)(Hash(i, Mathf.FloorToInt(time * 12)) * 2);
                for (int k = 0; k < h; k++)
                    a.FillRect(Mathf.Round(ex + Mathf.Cos(angle) * k), Mathf.Round(ey + Mathf.Sin(angle) * k), 2, 1,
                        Hex(k == 0 ? "#6ab8ff" : k < h - 1 ? "#ffd166" : "#ff7b2e"));
            }
        }

        /// <summary>
        /// A small stainless saucepan seen from the front and above with its handle to the right. The contents
        /// fill it to <paramref name="level"/> (0-1); <paramref name="boil"/> adds bubbles.
        /// </summary>
        public static void Saucepan(PixelCanvas a, float cx, float cy, float rx, float ry, float depth, Color32 contents, float level, float boil,
            float time, float skin = 0)
        {
            // Handle.
            float hl = rx * .95f;
            a.FillRect(cx + rx - 2, cy - 4, hl + 2, 8, Out);
            a.FillRect(cx + rx - 1, cy - 3, hl, 6, Hex("#2a2a32"));
            a.FillRect(cx + rx - 1, cy - 3, hl, 1, Hex("#5a5b69"));
            a.FillRect(cx + rx - 3, cy - 5, 6, 10, Out);
            a.FillRect(cx + rx - 2, cy - 4, 4, 8, KitchenArt.Steel[3]);
            for (int y = Mathf.FloorToInt(cy - ry - 1); y <= cy + ry + depth + 1; y++)
            for (int x = Mathf.FloorToInt(cx - rx - 1); x <= cx + rx + 1; x++)
            {
                float nx = (x + .5f - cx) / rx, e = nx * nx + Sq((y + .5f - cy) / ry);
                bool body = e <= 1 || y >= cy && Mathf.Abs(nx) <= 1 && (y + .5f <= cy + depth || nx * nx + Sq((y + .5f - cy - depth) / ry) <= 1);
                if (!body)
                {
                    float ox = (x + .5f - cx) / (rx + 1.2f);
                    bool near = ox * ox + Sq((y + .5f - cy) / (ry + 1.2f)) <= 1 ||
                                y >= cy && Mathf.Abs(ox) <= 1 && (y + .5f <= cy + depth || ox * ox + Sq((y + .5f - cy - depth) / (ry + 1.2f)) <= 1);
                    if (near)
                        a.Blend(x, y, Out);
                    continue;
                }

                float ei = Sq((x + .5f - cx) / (rx - 3)) + Sq((y + .5f - cy - 1) / (ry - 2.5f));
                Color32 c;
                if (ei <= 1)
                    c = Sh(KitchenArt.Steel, .32f + (y - cy) / ry * .22f - nx * .1f, x, y);
                else if (e <= 1)
                    c = Sh(KitchenArt.Steel, .9f - nx * .25f, x, y);
                else
                    c = Sh(KitchenArt.Steel, .62f - nx * .35f + (Mathf.Abs(nx + .55f) < .06f ? .3f : 0) - (y - cy) / (ry + depth) * .15f, x, y);
                a.Blend(x, y, c);
            }

            if (level <= 0)
                return;
            float lv = Mathf.Clamp01(level);
            float lr = (rx - 4) * (.6f + .4f * lv), lry = (ry - 3.5f) * (.6f + .4f * lv), ly = cy + 1 + (1 - lv) * depth * .45f;
            for (int y = Mathf.FloorToInt(ly - lry); y <= ly + lry; y++)
            for (int x = Mathf.FloorToInt(cx - lr); x <= cx + lr; x++)
            {
                float e = Sq((x + .5f - cx) / lr) + Sq((y + .5f - ly) / lry);
                if (e > 1)
                    continue;
                float light = .6f - (x - cx) / lr * .08f + (y - ly) / lry * .08f + (e > .82f ? -.12f : 0);
                if (Sq((x - cx + lr * .35f) / (lr * .22f)) + Sq((y - ly + lry * .45f) / (lry * .16f)) < 1)
                    light += .2f;
                Color32 c = contents;
                if (skin > 0 && Vn(x / 5f, y / 3f) > 1 - skin * .6f)
                    c = Mix(c, Hex("#efe0bc"), .7f);
                a.Blend(x, y, Shade(c, light, x, y));
            }

            for (int i = 0; i < 20 * boil; i++)
            {
                float clock = time * 1.4f + i * .29f, ph = clock % 1;
                int cyc = Mathf.FloorToInt(clock);
                float bx = cx + (Hash(i, cyc) - .5f) * lr * 1.5f, by = ly + (Hash(cyc, i + 5) - .5f) * lry * 1.5f;
                if (Sq((bx - cx) / lr) + Sq((by - ly) / lry) > .75f)
                    continue;
                float r = .8f + ph * 1.8f;
                a.Ellipse(bx, by, r + .8f, (r + .8f) * .7f, Shade(contents, .35f, (int)bx, (int)by));
                a.Ellipse(bx, by, r, r * .7f, Shade(contents, .78f, (int)bx, (int)by));
                a.FillRect(Mathf.Round(bx - r * .4f), Mathf.Round(by - r * .4f), 1, 1, Cream);
            }
        }

        /// <summary>A kitchen thermometer standing in the pot, the red line showing the temperature (green marks at 50 and 60℃).</summary>
        public static void Thermometer(PixelCanvas a, float x, float y, float temp)
        {
            a.FillRect(x - 1, y - 54, 7, 52, Out);
            a.FillRect(x, y - 53, 5, 50, Hex("#f4f4f0"));
            a.FillRect(x, y - 53, 1, 50, Color.white);
            for (int i = 0; i <= 10; i++)
                a.FillRect(x + 3, y - 8 - i * 4, 2, 1, i == 5 || i == 6 ? Hex("#2e9a4a") : Hex("#8a8c96"));
            float h = Mathf.Clamp01(temp / 100f) * 40;
            a.FillRect(x + 1, y - 8 - h, 2, h + 4, Hex("#d83a2a"));
            a.Ellipse(x + 2, y - 4, 3.4f, 3.4f, Out);
            a.Ellipse(x + 2, y - 4, 2.4f, 2.4f, Hex("#d83a2a"));
        }

        // ------------------------------------------------------------------ cups and the water bath

        public const int CupH = 30;

        /// <summary>
        /// One glass pudding cup from the side: caramel in the bottom, custard above it filling to <paramref name="fill"/>,
        /// going set and matt with <paramref name="bake"/>, small holes (스) with <paramref name="pores"/>, a foil cap when
        /// <paramref name="foil"/> is above 0.
        /// </summary>
        public static void Cup(PixelCanvas a, float cx, float by, float caramel, float caramelCook, float fill, float bake, float foil,
            float jiggle = 0, float pores = 0, float time = 0, float scale = 1)
        {
            int h = Mathf.RoundToInt(CupH * scale);
            float topW = 13 * scale, botW = 10 * scale;
            float custardTop = fill * .84f;
            for (int y = 0; y < h; y++)
            {
                float t = y / (float)(h - 1), hw = Mathf.Lerp(topW, botW, t);
                int py = Mathf.RoundToInt(by - h + y);
                for (int x = Mathf.FloorToInt(cx - hw - 1); x <= cx + hw + 1; x++)
                {
                    float dx = x + .5f - cx;
                    if (Mathf.Abs(dx) > hw + 1)
                        continue;
                    if (Mathf.Abs(dx) > hw || y == h - 1)
                    {
                        a.Blend(x, py, Out);
                        continue;
                    }

                    bool wall = Mathf.Abs(dx) > hw - 1.5f * scale || y >= h - 3;
                    float fromBottom = (h - 3 - y) / (float)(h - 3);
                    float wob = jiggle * Mathf.Sin(dx * .45f + time * 14) * .025f;
                    Color32 c;
                    float alpha = 1;
                    if (!wall && fromBottom < caramel * .17f)
                        c = Shade(Caramel(caramelCook), .48f - dx / hw * .1f + (fromBottom > caramel * .17f - .03f ? .14f : 0), x, py);
                    else if (!wall && fromBottom < custardTop + wob)
                    {
                        bool top = fromBottom > custardTop + wob - .05f;
                        c = Shade(Mix(Custard, CustardSet, Mathf.Clamp01(bake)), .66f - dx / hw * .12f + (top ? .14f : 0), x, py);
                        if (bake > .5f && top && Hash(x * 7, py) < .3f * bake)
                            c = Shade(Hex("#e2b058"), .6f, x, py);
                        if (pores > 0 && !top && Hash(x * 3, py * 5) < pores * .12f)
                            c = Shade(Hex("#d8a850"), .38f, x, py);
                    }
                    else
                    {
                        c = Mix(Glass, Hex("#3a4a50"), .45f);
                        alpha = wall ? .8f : .32f;
                    }

                    a.Blend(x, py, c, alpha);
                    if (Mathf.Abs(dx + hw * .55f) < .6f && y > 2 && y < h - 4)
                        a.Blend(x, py, Color.white, .45f);
                }
            }

            a.FillRect(cx - topW, by - h, topW * 2 + 1, 1, Mix(Glass, Color.white, .5f));
            if (foil > 0)
            {
                float lift = (1 - Mathf.Clamp01(foil)) * 14;
                int fh = Mathf.RoundToInt(5 * scale);
                float fy = by - h - 3 - lift;
                a.FillRect(cx - topW - 2, fy, topW * 2 + 5, fh + 2, Out);
                for (int x = Mathf.FloorToInt(cx - topW - 1); x <= cx + topW + 2; x++)
                for (int y = 0; y < fh; y++)
                    a.Blend(x, Mathf.RoundToInt(fy + 1 + y),
                        Sh(KitchenArt.Steel, .92f - y * .7f / fh + (Hash(x, y + 9) - .5f) * .3f + (Hash(x / 3, 4) > .7f ? -.15f : 0), x, y));
            }
        }

        /// <summary>The deep tray behind the cups: its back wall and floor.</summary>
        public static void BathBack(PixelCanvas a, float cx, float by, float w, float scale = 1)
        {
            float x0 = cx - w / 2, wh = Mathf.Round(26 * scale);
            a.Ellipse(cx + 3, by + 4, w * .55f, 5, Rgba(0, 0, 0, .3f));
            a.FillRect(x0 - 1, by - wh - 1, w + 2, wh + 2, Out);
            for (int y = Mathf.RoundToInt(by - wh); y <= by; y++)
                a.FillRect(x0, y, w, 1, Sh(KitchenArt.Steel, .28f + (y - by + wh) / wh * .2f, 0, y));
        }

        /// <summary>The water in the tray (up to <paramref name="water"/> of a cup's height) and the tray's low front wall.</summary>
        public static void BathFront(PixelCanvas a, float cx, float by, float w, float water, float time, float scale = 1)
        {
            float x0 = cx - w / 2, wh = Mathf.Round(26 * scale);
            if (water > 0)
            {
                float top = by - 3 - water * (CupH * scale - 3);
                for (int y = Mathf.RoundToInt(top); y < by - 1; y++)
                for (int x = Mathf.RoundToInt(x0 + 1); x < x0 + w - 1; x++)
                {
                    bool surf = y == Mathf.RoundToInt(top + Mathf.Sin(x * .3f + time * 3) * .6f);
                    a.Blend(x, y, surf ? Hex("#eef8fb") : Hex("#8cbcd0"), surf ? .85f : .38f);
                }
            }

            // Low front lip so the cups stay visible, and the side walls.
            float lip = by - Mathf.Round(11 * scale);
            a.FillRect(x0 - 1, lip - 1, w + 2, by - lip + 2, Out);
            for (int y = Mathf.RoundToInt(lip); y <= by; y++)
                a.FillRect(x0, y, w, 1, Sh(KitchenArt.Steel, .82f - (y - lip) / (by - lip) * .4f, 0, y));
            a.FillRect(x0, lip, w, 1, KitchenArt.Steel[5]);
            a.FillRect(x0 + 6, lip + 3, w * .3f, 1, Color.white, .4f);
            a.FillRect(x0 - 1, by - wh - 1, 3, wh + 1, Out);
            a.FillRect(x0 + w - 2, by - wh - 1, 3, wh + 1, Out);
            a.FillRect(x0, by - wh, 1, wh - (by - lip), KitchenArt.Steel[4]);
            a.FillRect(x0 + w - 1, by - wh, 1, wh - (by - lip), KitchenArt.Steel[2]);
        }

        // ------------------------------------------------------------------ props

        private static PixelSprite egg, sugarBowl, kettle, vanilla, foilRoll;
        private static readonly Dictionary<int, PixelSprite> jugs = new Dictionary<int, PixelSprite>();

        public static PixelSprite EggSprite => egg ??= Make(14, 18, (x, y) =>
        {
            float X = (x + .5f - 7) / 6.5f, Y = (y + .5f - 10) / 8.5f;
            if (Y < 0)
                X *= 1 - Y * .25f;
            if (X * X + Y * Y > 1)
                return None;
            return Sh(Ramp("#c8a070", "#e2c090", "#f2dab0", "#fbf0d8"), .82f - X * .3f - Y * .2f, x, y);
        }, Out);

        /// <summary>A small white bowl of granulated sugar.</summary>
        public static PixelSprite SugarBowl => sugarBowl ??= Make(30, 18, (x, y) =>
        {
            float X = (x + .5f - 15) / 14;
            if (y < 7)
            {
                // The sugar mound above the rim.
                float m = 1 - X * X * 1.6f;
                if (m <= 0 || (7 - y) / 6f > m)
                    return None;
                return Hash(x * 3, y * 7) < .25f ? Color.white : Sh(Ramp("#d8d4cc", "#ece8e0", "#faf8f4"), .7f - X * .3f, x, y);
            }

            float hw = 1 - Sq((y - 7) / 11f) * .6f;
            if (Mathf.Abs(X) > hw)
                return None;
            if (y == 7)
                return Hex("#f6f2ea");
            return Sh(Ramp("#9ab0c8", "#c8d6e4", "#eef2f6", "#ffffff"), .8f - X * .35f - (y - 7) / 11f * .2f, x, y);
        }, Out);

        /// <summary>A small steel kettle with the spout to the left.</summary>
        public static PixelSprite Kettle => kettle ??= Make(40, 32, (x, y) =>
        {
            // Spout.
            if (x < 12 && y > 12 && y < 24)
            {
                float sx = 12 - x, line = 24 - sx * .9f;
                if (y > line - 4 && y < line)
                    return Sh(KitchenArt.Steel, .7f - (y - line + 4) / 4f * .3f, x, y);
                return None;
            }

            // Arched handle.
            float hx = (x + .5f - 26) / 11, hy = (y + .5f - 10) / 8;
            float hr = hx * hx + hy * hy;
            if (y < 10 && hr > .7f && hr < 1)
                return Hex("#2a2a32");
            float X = (x + .5f - 26) / 14, Y = (y + .5f - 22) / 10;
            if (y >= 12 && y < 31 && X * X + Mathf.Max(0, Y) * Mathf.Max(0, Y) <= 1 && Mathf.Abs(X) <= 1)
                return Sh(KitchenArt.Steel, .82f - X * .38f + (Mathf.Abs(X + .5f) < .07f ? .2f : 0), x, y);
            if (y >= 9 && y < 12 && Mathf.Abs(x + .5f - 26) < 4)
                return Hex("#2a2a32");
            return None;
        }, Out);

        /// <summary>A small brown bottle of vanilla extract.</summary>
        public static PixelSprite Vanilla => vanilla ??= Make(10, 24, (x, y) =>
        {
            if (y < 6)
                return Mathf.Abs(x + .5f - 5) < 2.5f ? Hex("#202024") : None;
            if (y < 8)
                return Mathf.Abs(x + .5f - 5) < 2 ? Hex("#6a4a2a") : None;
            float X = (x + .5f - 5) / 4.5f;
            if (Mathf.Abs(X) > 1)
                return None;
            if (y > 12 && y < 19)
                return Sh(Ramp("#d8c8a0", "#f2e8cc"), .7f - X * .3f, x, y);
            return Sh(Ramp("#2e1408", "#5a2a10", "#8a4a1a"), .7f - X * .4f, x, y);
        }, Out);

        /// <summary>A roll of kitchen foil.</summary>
        public static PixelSprite FoilRoll => foilRoll ??= Make(46, 12, (x, y) =>
        {
            float Y = (y + .5f - 6) / 5.5f;
            if (Mathf.Abs(Y) > 1)
                return None;
            if (x < 4)
                return Sh(Ramp("#6a4a2a", "#a07040"), .5f - Y * .3f, x, y);
            return Sh(KitchenArt.Steel, .84f - Y * .35f + (Hash(x, y) - .5f) * .12f, x, y);
        }, Out);

        /// <summary>A glass measuring jug (handle right, spout top-left) holding <paramref name="level"/> (0-1) of the colour.</summary>
        public static PixelSprite Jug(float level, Color32 col)
        {
            int steps = Mathf.RoundToInt(Mathf.Clamp01(level) * 12);
            int key = steps * 100000 + col.r * 300 + col.g * 7 + col.b;
            if (jugs.TryGetValue(key, out PixelSprite s))
                return s;
            float lv = steps / 12f;
            s = Make(34, 34, (x, y) =>
            {
                // Handle loop.
                if (x >= 26)
                {
                    float hx = (x + .5f - 26) / 7, hy = (y + .5f - 16) / 10;
                    float r = hx * hx + hy * hy;
                    return r > .45f && r < 1 && hx > 0 ? Mix(Glass, Hex("#5a6a70"), .3f) : None;
                }

                if (y < 2 || x < 2)
                    return x < 5 && y < 5 && x + y >= 3 ? Mix(Glass, Color.white, .3f) : None;
                float fromBottom = (33 - y) / 31f;
                bool wall = x < 4 || x > 23 || y > 31;
                if (!wall && fromBottom < lv * .9f)
                    return Shade(col, .62f - (x - 13) / 12f * .14f + (fromBottom > lv * .9f - .05f ? .14f : 0), x, y);
                if (x == 22 && y > 6 && y < 30 && y % 4 == 0)
                    return Hex("#7a8a90");
                return wall ? Mix(Glass, Hex("#3a4a50"), .35f) : Rgba(212, 232, 238, .35f);
            }, Out);
            jugs[key] = s;
            return s;
        }

        /// <summary>A balloon whisk: wire loops at (x, y) and the wooden handle going off at angle <paramref name="ang"/>.</summary>
        public static void Whisk(PixelCanvas a, float x, float y, float ang, float scale = 1.6f)
        {
            float c = Mathf.Cos(ang), s = Mathf.Sin(ang);
            int loop = Mathf.RoundToInt(22 * scale), grip = Mathf.RoundToInt(22 * scale);
            for (int i = 0; i < grip; i++)
            {
                float px = x + c * (loop + i), py = y + s * (loop + i);
                a.FillRect(Mathf.Round(px) - 1, Mathf.Round(py) - 1, 5, 5, Out);
            }

            for (int i = 0; i < grip; i++)
            {
                float px = x + c * (loop + i), py = y + s * (loop + i);
                a.FillRect(Mathf.Round(px), Mathf.Round(py), 3, 3, Sh(KitchenArt.Wood, .75f - i * .3f / grip, 0, 0));
                a.FillRect(Mathf.Round(px), Mathf.Round(py), 1, 1, Sh(KitchenArt.Wood, .95f, 0, 0));
            }

            for (int k = -3; k <= 3; k++)
            for (int i = 0; i < loop; i++)
            {
                float t = i / (loop - 1f), bulge = Mathf.Sin(t * Mathf.PI) * k * 2.2f * scale * (1 - t * .35f);
                float px = x + c * i - s * bulge, py = y + s * i + c * bulge;
                a.FillRect(Mathf.Round(px), Mathf.Round(py), 1, 1, k <= 0 ? KitchenArt.Steel[5] : KitchenArt.Steel[3]);
            }
        }

        // ------------------------------------------------------------------ the unmoulded pudding

        /// <summary>
        /// The pudding turned out onto a plate: a firm custard with the caramel on top running down the sides and
        /// pooling. <paramref name="set"/> below 1 slumps it; <paramref name="pores"/> shows the holes of an overcooked one.
        /// </summary>
        public static void Unmoulded(PixelCanvas a, float cx, float by, float scale, float caramelCook, float set, float pores, float time)
        {
            float h = 34 * scale, topW = 15 * scale, botW = 21 * scale;
            Color32 car = Caramel(Mathf.Max(.55f, caramelCook));
            // Plate.
            a.Ellipse(cx + 4, by + 6, 58 * scale, 13 * scale, Rgba(0, 0, 0, .3f));
            a.Ellipse(cx, by + 2, 58 * scale + 1, 13 * scale + 1, Out);
            a.Ellipse(cx, by + 2, 58 * scale, 13 * scale, Hex("#d8dce6"));
            a.Ellipse(cx, by + 1, 57 * scale, 12 * scale, Hex("#f6f4ee"));
            a.Ellipse(cx, by + 1.5f, 44 * scale, 8.5f * scale, Hex("#e6e2da"));
            a.Ellipse(cx, by + 1, 43 * scale, 8 * scale, Hex("#f2efe8"));
            // Pool of caramel around the base.
            a.Ellipse(cx + 3, by + 1, botW + 11 * scale + 1, 5 * scale + 1, Out);
            a.Ellipse(cx + 3, by + 1, botW + 11 * scale, 5 * scale, Shade(car, .45f, 0, 0));
            a.Ellipse(cx + 3, by, botW + 9 * scale, 3.6f * scale, car);
            a.Ellipse(cx - 10 * scale, by - .5f, 7 * scale, 1.1f * scale, Mix(car, Cream, .45f));
            float slump = 1 - Mathf.Clamp01(set);
            for (int y = 0; y < h; y++)
            {
                float t = y / h, hw = Mathf.Lerp(topW, botW, t) * (1 + slump * .2f * t);
                int py = Mathf.RoundToInt(by - h + y + slump * 6 * (1 - t));
                for (int x = Mathf.FloorToInt(cx - hw - 2); x <= cx + hw + 2; x++)
                {
                    float dx = (x + .5f - cx) / hw;
                    if (Mathf.Abs(dx) > 1)
                    {
                        if (Mathf.Abs(dx) < 1 + 1.4f / hw)
                            a.Blend(x, py, Out);
                        continue;
                    }

                    float light = .74f - dx * .26f - t * .06f;
                    Color32 c = Mix(Custard, CustardSet, .55f);
                    if (pores > 0 && Hash(x * 3, py * 5) < pores * .1f)
                        light -= .3f;
                    else if (Hash(x * 3, py * 5) < .02f)
                        light -= .08f;
                    // The caramel cap and its drips: a few longer runs, uneven like the real thing.
                    int col = Mathf.FloorToInt((dx + 1) * 6 * scale);
                    float drip = .1f + Hash(col, 3) * Hash(col, 11) * .7f + Mathf.Sin(time * .6f + col) * .02f;
                    bool caramel = t < .1f || t < drip && Mathf.Abs(dx) < .96f;
                    if (caramel)
                    {
                        c = car;
                        light = .6f - dx * .25f + (t < .035f ? .16f : 0) + (t > drip - .03f && t >= .1f ? -.12f : 0);
                    }

                    a.Blend(x, py, Shade(c, light, x, py));
                    if (Mathf.Abs(dx + .5f) < .07f && t > .14f && t < .85f)
                        a.Blend(x, py, Color.white, caramel ? .5f : .3f);
                }
            }

            float topY = by - h + slump * 6;
            a.FillRect(cx - topW, topY - 1, topW * 2, 1, Out);
            a.FillRect(cx - topW * .7f, topY, topW * .6f, 1, Mix(car, Cream, .55f));
        }
    }
}
