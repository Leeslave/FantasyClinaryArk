using UnityEngine;
using static FantasyClinaryArk.Px;

namespace FantasyClinaryArk
{
    /// <summary>
    /// A17 스팸데리마요 drawn like the rest of the kitchen: the slab of canned ham and its cubes going from pink to a
    /// browned crust and a dark glossy 데리야끼 glaze, the quarter onion and its thin slices, a sunny 반숙 egg, the
    /// deep rice bowl, the mayonnaise zigzag and the 김가루. The can and the bottles carry no brand marks.
    /// </summary>
    internal static class SpamMayoArt
    {
        private static readonly Color32 Out = KitchenArt.Out;
        public static readonly Color32 HamC = Hex("#e79a92"), HamSide = Hex("#d27e78"), Teri = Hex("#5a2a12"), OnionC = Hex("#f4f0e2"),
            MayoC = Hex("#f8eab4"), GimC = Hex("#1c2a1e"), YolkC = Hex("#f4a42a"), WhiteC = Hex("#fbf8ee");

        public static Color32 Shade(Color32 c, float light, int x, int y) => DongpoArt.Shade(c, light, x, y);

        /// <summary>The ham's surface as it fries: pink → golden crust (.75-1) → dark brown → burnt.</summary>
        public static Color32 Crust(float b)
        {
            if (b < .4f)
                return Mix(HamC, Hex("#e8a070"), b / .4f);
            if (b < 1)
                return Mix(Hex("#e8a070"), Hex("#c06a30"), (b - .4f) / .6f);
            return Mix(Hex("#c06a30"), Hex("#4a2210"), Mathf.Clamp01((b - 1) / .5f));
        }

        // ------------------------------------------------------------------ the slab and its cubes

        /// <summary>
        /// The half-can slab of ham on the board seen from above and in front: a rounded pink block
        /// <paramref name="w"/> × <paramref name="d"/> px on top, <paramref name="h"/> px thick. Cuts (px from the left
        /// and from the back) open thin gaps through it.
        /// </summary>
        public static void Slab(PixelCanvas a, float cx, float cy, float w, float d, float h, float[] cutsX, float[] cutsY, int seed)
        {
            float x0 = Mathf.Round(cx - w / 2), y0 = Mathf.Round(cy - d / 2);
            bool Gap(float u, float[] cuts)
            {
                if (cuts == null)
                    return false;
                foreach (float c in cuts)
                    if (Mathf.Abs(u - c) < 1)
                        return true;
                return false;
            }

            a.FillRect(x0 + 3, y0 + d + h - 1, w, 4, Rgba(0, 0, 0, .25f));
            for (int y = -1; y <= d + h; y++)
            for (int x = -1; x <= w; x++)
            {
                bool inTop = x >= 0 && x < w && y >= 0 && y < d;
                bool inFront = x >= 0 && x < w && y >= d && y < d + h;
                bool corner = (x < 1 || x >= w - 1) && (y < 1 || y >= d + h - 1);
                if (!inTop && !inFront || corner)
                {
                    if (x >= -1 && x <= w && y >= -1 && y <= d + h)
                        a.Blend((int)x0 + x, (int)y0 + y, Out, .85f);
                    continue;
                }

                if (Gap(x, cutsX) || inTop && Gap(y, cutsY))
                {
                    a.Blend((int)x0 + x, (int)y0 + y, Out, .7f);
                    continue;
                }

                // Pink ham with fine pale flecks of fat and a faint jelly sheen on top.
                float n = Hash(x * 7 + seed, y * 13);
                Color32 c = inTop ? HamC : HamSide;
                if (n < .06f)
                    c = Mix(c, Hex("#fbe6dc"), .6f);
                float light = inTop ? .7f - y / d * .08f - x / w * .05f : .5f - (y - d) / h * .1f;
                if (inTop && y == 0)
                    light += .1f;
                if (inTop && Mathf.Abs(x - y * 1.4f - w * .25f) < 2)
                    light += .08f;
                a.Blend((int)x0 + x, (int)y0 + y, Shade(c, light, (int)x0 + x, (int)y0 + y));
            }
        }

        /// <summary>One cube of ham, top and front faces, browned and glazed as it cooks.</summary>
        public static void Cube(PixelCanvas a, float cx, float cy, float s, float brownTop, float brownSide, float glaze, int seed)
        {
            float w = s, d = Mathf.Round(s * .62f), h = Mathf.Round(s * .55f);
            float x0 = Mathf.Round(cx - w / 2), y0 = Mathf.Round(cy - (d + h) / 2);
            for (int y = -1; y <= d + h; y++)
            for (int x = -1; x <= w; x++)
            {
                bool inside = x >= 0 && x < w && y >= 0 && y < d + h;
                bool corner = (x == 0 || x == (int)w - 1) && (y == 0 || y == (int)(d + h) - 1);
                if (!inside || corner)
                {
                    a.Blend((int)x0 + x, (int)y0 + y, Out, .8f);
                    continue;
                }

                bool top = y < d;
                float n = Hash(x * 5 + seed, y * 11);
                float b = (top ? brownTop : brownSide) + (n - .5f) * .2f;
                Color32 c = b > .05f ? Crust(b) : top ? HamC : HamSide;
                if (n < .05f && b < .5f)
                    c = Mix(c, Hex("#fbe6dc"), .5f);
                float light = top ? .7f - y / d * .06f : .48f;
                if (glaze > 0)
                {
                    c = Mix(c, Teri, glaze * .38f);
                    if (top && (x + y + seed) % 7 == 0 || top && y == 1 && x > 1 && x < w * .5f)
                        light += .25f * glaze;
                }

                a.Blend((int)x0 + x, (int)y0 + y, Shade(c, light, (int)x0 + x, (int)y0 + y));
            }
        }

        // ------------------------------------------------------------------ onion

        /// <summary>
        /// A peeled quarter onion lying on one cut face, seen from above: a long half-lens from root (<paramref name="x0"/>)
        /// to tip (<paramref name="x1"/>), the other cut face up showing its layers as curved bands around the core at the
        /// bottom edge. Everything left of <paramref name="from"/> (px from x0) has been sliced off.
        /// </summary>
        public static void Quarter(PixelCanvas a, float x0, float x1, float cy, float r, float from)
        {
            float xm = (x0 + x1) / 2, half = (x1 - x0) / 2;
            float H(float x) => r * Mathf.Sqrt(Mathf.Max(0, 1 - Sq((x - xm) / half)));
            for (int x = Mathf.FloorToInt(x0 + from); x <= x1 + 1; x++)
            {
                float h = H(x + .5f);
                bool cutEdge = x <= x0 + from + .5f && from > 0;
                for (int y = Mathf.FloorToInt(cy - h - 1); y <= cy + 4; y++)
                {
                    float up = cy - (y + .5f);   // height above the flat bottom edge
                    bool face = up >= 0 && up <= h;
                    bool side = up < 0 && up >= -3 && h > 0;   // the curved outer skin seen at the front
                    if (!face && !side)
                    {
                        if (h > 0 && (up > h && up <= h + 1.2f || up < -3 && up >= -4.2f))
                            a.Blend(x, y, Out, .8f);
                        continue;
                    }

                    if (cutEdge)
                    {
                        a.Blend(x, y, Out, .6f);
                        continue;
                    }

                    if (side)
                    {
                        a.Blend(x, y, Shade(Hex("#e8dfc0"), .5f - up * .03f, x, y));
                        continue;
                    }

                    // The layers: bands of the same height ratio, a faint green line between each.
                    float ratio = h <= 0 ? 0 : up / h;
                    float band = ratio * 5;
                    bool line = Mathf.Abs(band - Mathf.Round(band)) < .12f && ratio > .1f;
                    Color32 c = line ? Hex("#d8e0b0") : Mix(OnionC, Hex("#f0f2d8"), 1 - ratio);
                    a.Blend(x, y, Shade(c, .72f + ratio * .08f, x, y));
                }
            }
        }

        /// <summary>One thin slice of onion: a pale half-ring, going translucent gold as it cooks.</summary>
        public static void Slice(PixelCanvas a, float x, float y, float len, int seed, float cook, float glaze = 0)
        {
            float ang = (Hash(seed, 3) - .5f) * 2.4f;
            float bow = 3 + Hash(3, seed) * 3;
            Color32 c = Mix(Mix(OnionC, Hex("#ecd08a"), Mathf.Clamp01(cook)), Hex("#8a4a1e"), glaze * .55f);
            int n = Mathf.RoundToInt(len * 1.2f);
            float ca = Mathf.Cos(ang), sa = Mathf.Sin(ang);
            for (int pass = 0; pass < 2; pass++)
            for (int i = 0; i <= n; i++)
            {
                float t = i / (float)n - .5f;
                float u = t * len, v = -bow * (1 - 4 * t * t);
                float px = x + ca * u - sa * v * .7f, py = y + (sa * u + ca * v) * .6f;
                int ix = Mathf.RoundToInt(px), iy = Mathf.RoundToInt(py);
                if (pass == 0)
                {
                    a.FillRect(ix - 1, iy - 1, 3, 4, Out, .5f);
                    continue;
                }

                a.FillRect(ix, iy, 1, 2, Shade(c, .6f, ix, iy));
                a.FillRect(ix, iy, 1, 1, Shade(c, .8f, ix, iy));
            }
        }

        // ------------------------------------------------------------------ egg

        /// <summary>
        /// A fried egg from above: the white spreads and sets (clear → opaque, lacy brown edge if overdone), the yolk a
        /// glossy dome that dulls as it firms. <paramref name="cook"/> 0 raw … 1 반숙 … 1.6 well done.
        /// </summary>
        public static void FriedEgg(PixelCanvas a, float cx, float cy, float rx, float ry, float cook, int seed)
        {
            float set = Mathf.Clamp01(cook);
            for (int y = Mathf.FloorToInt(cy - ry - 3); y <= cy + ry + 3; y++)
            for (int x = Mathf.FloorToInt(cx - rx - 3); x <= cx + rx + 3; x++)
            {
                float nx = (x + .5f - cx) / rx, ny = (y + .5f - cy) / ry;
                float e = nx * nx + ny * ny - (Vn(x / 5f + seed, y / 4f) - .5f) * .45f;
                if (e > 1)
                {
                    if (e < 1.12f && set > .4f)
                        a.Blend(x, y, Out, .35f);
                    continue;
                }

                Color32 c = Mix(Hex("#e8ecd8"), WhiteC, set);
                float alpha = Mathf.Lerp(.55f, 1, set);
                float light = .76f - ny * .06f;
                // The edge crisps brown when it goes on too long.
                if (cook > 1.1f && e > .7f)
                    c = Mix(c, Hex("#c08040"), Mathf.Clamp01((cook - 1.1f) * 2) * Mathf.Clamp01((e - .7f) * 3));
                a.Blend(x, y, Shade(c, light, x, y), alpha);
            }

            // The yolk, a little off centre.
            float yx = cx - rx * .12f, yy = cy - ry * .15f, yr = Mathf.Min(rx, ry * 1.4f) * .36f;
            Color32 yolk = Mix(YolkC, Hex("#f2c060"), Mathf.Clamp01((cook - 1) * 1.5f));
            a.Ellipse(yx, yy + 1, yr + 1, yr * .85f + 1, Out);
            for (int y = Mathf.FloorToInt(yy - yr); y <= yy + yr; y++)
            for (int x = Mathf.FloorToInt(yx - yr); x <= yx + yr; x++)
            {
                float e = Sq((x + .5f - yx) / yr) + Sq((y + .5f - yy) / (yr * .85f));
                if (e > 1)
                    continue;
                a.Blend(x, y, Shade(yolk, .7f - (y - yy) / yr * .1f, x, y));
            }

            if (cook < 1.2f)
                a.FillRect(Mathf.Round(yx - yr * .45f), Mathf.Round(yy - yr * .45f), 2, 1, Color.white, .9f);
        }

        // ------------------------------------------------------------------ bowl, rice, toppings

        private static readonly Color32[] Glaze = Ramp("#15151c", "#25252f", "#363645", "#4c4c60", "#6c6c84", "#9a9ab0");

        /// <summary>
        /// A deep 덮밥 bowl in a dark slate glaze (so the white rice stands out), seen from above and in front, with a
        /// thin cream line under the lip.
        /// </summary>
        public static void Bowl(PixelCanvas a, float cx, float cy, float rx, float ry, float depth)
        {
            a.Ellipse(cx + 5, cy + depth + ry * .7f, rx * .8f, ry * .35f, Rgba(0, 0, 0, .3f));
            for (int y = Mathf.FloorToInt(cy - ry - 1); y <= cy + ry + depth + 1; y++)
            for (int x = Mathf.FloorToInt(cx - rx - 1); x <= cx + rx + 1; x++)
            {
                float nx = (x + .5f - cx) / rx;
                float e = nx * nx + Sq((y + .5f - cy) / ry);
                float t = Mathf.Clamp01((y + .5f - cy) / (ry + depth));
                float half = Mathf.Lerp(1, .72f, t * t);
                bool wall = y > cy && Mathf.Abs(nx) <= half && (y + .5f <= cy + depth || Sq(nx / half) + Sq((y + .5f - cy - depth) / (ry * half)) <= 1);
                if (e > 1 && !wall)
                {
                    float ox = (x + .5f - cx) / (rx + 1.2f);
                    if (ox * ox + Sq((y + .5f - cy) / (ry + 1.2f)) <= 1 || y > cy && Mathf.Abs(nx) <= half + 1.5f / rx &&
                        (y + .5f <= cy + depth + 1 || Sq(nx / half) + Sq((y + .5f - cy - depth) / (ry * half + 1.2f)) <= 1))
                        a.Blend(x, y, Out);
                    continue;
                }

                float ei = Sq((x + .5f - cx) / (rx - 3)) + Sq((y + .5f - cy - 1) / (ry - 2.5f));
                Color32 c;
                if (e <= 1 && ei <= 1)
                    c = Sh(Glaze, .25f + (y - cy) / ry * .25f - nx * .05f, x, y);           // inside, darker at the back
                else if (e <= 1)
                    c = Sh(Glaze, .8f - nx * .25f + (y < cy ? -.1f : .1f), x, y);          // the lip
                else
                {
                    float light = .55f - nx * .35f - t * .15f + (Mathf.Abs(nx + .5f) < .05f ? .25f : 0);
                    c = Mathf.Abs(t - .12f) < .03f ? Sh(KitchenArt.Ceram, .8f - nx * .3f, x, y) : Sh(Glaze, light, x, y);
                }

                a.Blend(x, y, c);
            }
        }

        /// <summary>
        /// Plain steamed rice in the bowl, <paramref name="fill"/> 1 = 1공기: a low white dome sitting just under the lip,
        /// so a band of the dark inside shows round the back.
        /// </summary>
        public static void Rice(PixelCanvas a, float cx, float cy, float rx, float ry, float fill)
        {
            if (fill <= 0)
                return;
            float k = Mathf.Lerp(.5f, 1, Mathf.Clamp01(fill));
            float grx = (rx - 7) * k, gry = (ry - 6) * k, ry0 = cy + 3 + (1 - k) * 6, dome = 5 * Mathf.Clamp01(fill);
            for (int y = Mathf.FloorToInt(ry0 - gry - dome); y <= ry0 + gry; y++)
            for (int x = Mathf.FloorToInt(cx - grx); x <= cx + grx; x++)
            {
                float u = (x + .5f - cx) / grx;
                float v = (y + .5f - ry0) / gry;
                // The back edge rises in the middle (the dome), the front edge stays on the ellipse.
                float lift = v < 0 ? dome / gry * Mathf.Max(0, 1 - u * u) : 0;
                if (u * u + Sq(v + lift * (v < 0 ? 1 : 0)) > 1 + lift * 1.5f)
                    continue;
                // Two-pixel grains packed at random, each with a darker seam under it.
                float g = Hash((x + (y & 1)) >> 1, y);
                float light = .9f - (v + 1) * .1f - u * .1f + (g < .25f ? -.16f : g > .8f ? .06f : 0);
                a.Blend(x, y, Sh(FriedRiceArt.Rice, light, x, y));
            }
        }

        /// <summary>A loose heap of ham cubes, back ones drawn first.</summary>
        public static void CubeHeap(PixelCanvas a, float cx, float cy, float rx, float ry, int n, float size, float brown, float glaze, int seed)
        {
            var pts = new System.Collections.Generic.List<Vector3>();
            for (int i = 0; i < n; i++)
            {
                float ang = Hash(i, seed) * Mathf.PI * 2, r = Mathf.Sqrt(Hash(seed + 1, i));
                float lift = i >= n * .6f ? -size * .45f : 0;   // the last few sit on top
                pts.Add(new Vector3(cx + Mathf.Cos(ang) * r * rx, cy + Mathf.Sin(ang) * r * ry + lift, i >= n * .6f ? 1 : 0));
            }

            pts.Sort((p, q) => p.z != q.z ? p.z.CompareTo(q.z) : p.y.CompareTo(q.y));
            for (int i = 0; i < pts.Count; i++)
                Cube(a, pts[i].x, pts[i].y, size * (.9f + Hash(i, seed + 3) * .2f), brown, brown * .9f, glaze, i + seed);
        }

        /// <summary>Glossy ribbons of 데리야끼 sauce over the toppings.</summary>
        public static void Drizzle(PixelCanvas a, float cx, float cy, float rx, float ry, float amount, int seed)
        {
            int n = Mathf.RoundToInt(9 * Mathf.Clamp(amount, 0, 1.5f));
            for (int i = 0; i < n; i++)
            {
                float x0 = cx + (Hash(i, seed) - .5f) * rx * 1.6f, y0 = cy + (Hash(seed, i) - .5f) * ry * 1.4f;
                float len = 10 + Hash(i, seed + 2) * 14, amp = 2 + Hash(seed + 3, i) * 2;
                for (int s = 0; s <= len; s++)
                {
                    float x = x0 + s, y = y0 + Mathf.Sin(s * .4f + i) * amp + s * .25f;
                    if (Sq((x - cx) / rx) + Sq((y - cy) / ry) > 1)
                        continue;
                    a.FillRect(Mathf.Round(x), Mathf.Round(y), 1, 2, Teri, .9f);
                    if (s % 5 == 2)
                        a.FillRect(Mathf.Round(x), Mathf.Round(y), 1, 1, Hex("#b07a4a"));
                }
            }
        }

        /// <summary>
        /// A zigzag of mayonnaise from a squeeze bottle: <paramref name="lines"/> diagonal strokes going left to right,
        /// each from the back to the front or the front to the back (the last one partly drawn).
        /// </summary>
        public static void Mayo(PixelCanvas a, float cx, float cy, float rx, float ry, float lines, int seed)
        {
            const int Planned = 6;
            float step = rx * 1.6f / Planned, top = cy - ry * .55f, bottom = cy + ry * .55f;
            float x0 = cx - rx * .8f;
            for (int i = 0; i < 9 && i < lines; i++)
            {
                float amount = Mathf.Clamp01(lines - i);
                float ax = x0 + i * step, bx = ax + step;
                float ay = i % 2 == 0 ? top : bottom, by = i % 2 == 0 ? bottom : top;
                int steps = Mathf.CeilToInt(Mathf.Max(Mathf.Abs(by - ay), step) * amount);
                for (int s = 0; s <= steps; s++)
                {
                    float t = s / Mathf.Max(1f, Mathf.Max(Mathf.Abs(by - ay), step));
                    float x = Mathf.Lerp(ax, bx, t) + Mathf.Sin(t * 9 + i + seed) * .6f, y = Mathf.Lerp(ay, by, t);
                    if (Sq((x - cx) / rx) + Sq((y - cy) / ry) > 1)
                        continue;
                    // A round bead of mayonnaise: an edge all round so it reads on the white rice too.
                    float rx0 = Mathf.Round(x), ry0 = Mathf.Round(y);
                    a.FillRect(rx0 - 2, ry0 - 1, 4, 4, Out, .22f);
                    a.FillRect(rx0 - 1, ry0, 2, 2, Shade(MayoC, .62f, (int)x, (int)y));
                    a.FillRect(rx0 - 1, ry0, 1, 1, Shade(MayoC, .92f, (int)x, (int)y));
                }
            }
        }

        /// <summary>김가루 flakes scattered over the middle of the bowl.</summary>
        public static void Gim(PixelCanvas a, float cx, float cy, float rx, float ry, float amount)
        {
            int n = Mathf.RoundToInt(170 * Mathf.Clamp(amount, 0, 1.6f));
            for (int i = 0; i < n; i++)
            {
                float ang = Hash(i, 51) * Mathf.PI * 2, r = Mathf.Sqrt(Hash(53, i));
                float x = Mathf.Round(cx + Mathf.Cos(ang) * r * rx), y = Mathf.Round(cy + Mathf.Sin(ang) * r * ry);
                int w = 1 + (int)(Hash(i, 55) * 3), h = 1 + (int)(Hash(57, i) * 2);
                a.FillRect(x, y, w, h, Hash(i, 59) < .2f ? Hex("#3a4a36") : GimC);
            }
        }

        // ------------------------------------------------------------------ props

        private static PixelSprite can, mayoBottle, gimBowl;

        /// <summary>An opened, unbranded tin with the other half of the ham still inside.</summary>
        public static PixelSprite Can => can ??= Make(40, 30, (x, y) =>
        {
            float X = x + .5f - 20;
            if (Mathf.Abs(X) > 18.5f || y < 1 || y > 28)
                return None;
            if (y < 9)
            {
                // The open top: the rim and the pink ham inside.
                bool rim = Mathf.Abs(X) > 16.5f || y < 2 || y > 7;
                return rim ? Sh(KitchenArt.Steel, .85f - X / 40, x, y) : Shade(HamC, .66f - y * .02f, x, y);
            }

            // Plain painted side: a grey-green band, no text or logo.
            bool band = y > 12 && y < 24;
            return band ? Shade(Hex("#7a8e86"), .6f - X / 40 * .4f, x, y) : Sh(KitchenArt.Steel, .7f - X / 40 * .5f, x, y);
        }, Out);

        /// <summary>A plain white squeeze bottle of mayonnaise with a yellow cap (no label marks).</summary>
        public static PixelSprite MayoBottle => mayoBottle ??= Make(18, 44, (x, y) =>
        {
            float X = x + .5f - 9;
            if (y < 9)
                return Mathf.Abs(X) <= (y < 3 ? 1.5f : 4.5f) && y > 0 ? Shade(Hex("#f2c43c"), .75f - X / 18, x, y) : None;
            float half = y < 13 ? 4.5f + (y - 9) * 1.1f : 8;
            if (Mathf.Abs(X) > half || y > 42)
                return None;
            return Shade(Hex("#fbf6e6"), .82f - X / 16 * .3f + (Mathf.Abs(X + 4) < 1 && y > 14 && y < 38 ? .1f : 0), x, y);
        }, Out);

        /// <summary>A small dish of 김가루.</summary>
        public static PixelSprite GimDish => gimBowl ??= Make(34, 18, (x, y) =>
        {
            float X = x + .5f - 17, Y = y + .5f;
            float rim = Sq(X / 16) + Sq((Y - 6) / 5.5f);
            if (rim <= 1)
            {
                float inner = Sq(X / 13.5f) + Sq((Y - 6.5f) / 4);
                if (inner <= 1)
                    return Hash(x, y * 3) < .7f ? (Hash(y, x) < .2f ? Hex("#3a4a36") : GimC) : Sh(KitchenArt.Ceram, .6f, x, y);
                return Sh(KitchenArt.Ceram, .9f, x, y);
            }

            if (Y > 6 && Y < 16 && Mathf.Abs(X) < 16 - (Y - 6) * .5f)
                return Sh(KitchenArt.Ceram, .78f - X / 16 * .3f, x, y);
            return None;
        }, Out);
    }
}
