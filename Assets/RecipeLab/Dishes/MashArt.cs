using UnityEngine;
using static FantasyClinaryArk.Px;

namespace FantasyClinaryArk
{
    /// <summary>
    /// What the two 심야식당 dishes that are crushed with a fork share (C11 감자 샐러드, C17 달걀 샌드위치): small diced
    /// pieces, a fork pressing down, a bowl of mash that goes from separate pieces to a coarse mash with small lumps left
    /// to a smooth paste, the vegetables of the potato salad and the eggs of the sandwich.
    /// </summary>
    internal static class MashArt
    {
        private static readonly Color32 Out = KitchenArt.Out;
        public static readonly Color32 PotatoRaw = Hex("#efe0a8"), PotatoCooked = Hex("#f4d880"), CukeSkin = Hex("#2f6a24"), CukeFlesh = Hex("#d2eab4"),
            CarrotC = Hex("#ec7a2a"), OnionC = Hex("#f2ecd8"), MayoC = Hex("#fbf4dc"), PepperC = Hex("#2a2622"), YolkC = Hex("#f6c234"),
            WhiteC = Hex("#fbfaf2"), ShellC = Hex("#e2b48a"), VinegarC = Hex("#f2ecd0");

        public static Color32 Shade(Color32 c, float light, int x, int y) => DongpoArt.Shade(c, light, x, y);
        private static float C01(float v) => Mathf.Clamp01(v);

        /// <summary>A small diced piece seen from the front and above: a bright top, a darker front, soft corners once cooked.</summary>
        public static void Dice(PixelCanvas a, float cx, float cy, float s, Color32 c, int seed, float soft = 0, float alpha = 1)
        {
            int w = Mathf.Max(2, Mathf.RoundToInt(s * (.85f + Hash(seed, 3) * .3f))), top = Mathf.Max(1, Mathf.RoundToInt(s * .45f)), front = Mathf.Max(1, Mathf.RoundToInt(s * .5f));
            int x0 = Mathf.RoundToInt(cx - w / 2f), y0 = Mathf.RoundToInt(cy - (top + front) / 2f);
            bool round = soft > .5f;
            for (int j = -1; j <= top + front; j++)
            for (int i = -1; i <= w; i++)
            {
                bool corner = round && (i == 0 || i == w - 1) && (j == 0 || j == top + front - 1);
                bool inside = i >= 0 && i < w && j >= 0 && j < top + front && !corner;
                if (!inside)
                {
                    if (i >= -1 && i <= w && j >= -1 && j <= top + front && !(round && (i == -1 || i == w) && (j == -1 || j == top + front)))
                        a.Blend(x0 + i, y0 + j, Out, .8f * alpha);
                    continue;
                }

                bool isTop = j < top;
                float light = isTop ? .82f - j * .04f : .5f - (j - top) * .03f;
                if (i == w - 1)
                    light -= .08f;
                if (Hash(x0 + i + seed, y0 + j) < .08f)
                    light -= .06f;
                a.Blend(x0 + i, y0 + j, Shade(c, light, x0 + i, y0 + j), alpha);
            }
        }

        /// <summary>A table fork seen from above at a slant, tines down at (<paramref name="x"/>, <paramref name="y"/>).</summary>
        public static void Fork(PixelCanvas a, float x, float y, float press = 0)
        {
            int px = Mathf.RoundToInt(x), py = Mathf.RoundToInt(y - press * 3);
            // Handle up and to the right.
            for (int i = 0; i < 30; i++)
            {
                int hx = px + 5 + i, hy = py - 8 - i / 2;
                a.FillRect(hx, hy - 1, 1, 4, Out);
                a.FillRect(hx, hy, 1, 2, Sh(KitchenArt.Steel, .85f - i * .01f, i, 0));
            }

            // Head and four tines.
            a.FillRect(px - 5, py - 9, 12, 5, Out);
            a.FillRect(px - 4, py - 8, 10, 3, KitchenArt.Steel[4]);
            for (int t = 0; t < 4; t++)
            {
                a.FillRect(px - 5 + t * 3, py - 5, 3, 7, Out);
                a.FillRect(px - 4 + t * 3, py - 5, 1, 6, KitchenArt.Steel[t == 0 ? 5 : 3]);
            }
        }

        // ------------------------------------------------------------------ mash

        /// <summary>
        /// A bowl's worth of something crushed with a fork: <paramref name="mash"/> 0 is separate pieces, about 1 a
        /// coarse mash with small lumps left, 1.6 and over a smooth paste. <paramref name="lumpColor"/> is the
        /// pieces, <paramref name="paste"/> what they crush into; <paramref name="flecks"/> adds a second colour (egg
        /// white in the yolk).
        /// </summary>
        public static void Mash(PixelCanvas a, float cx, float cy, float rx, float ry, Color32 paste, Color32 lumpColor, float mash, int pieces, int seed,
            Color32? flecks = null, float wet = 0)
        {
            float m = C01(mash / 1.6f);
            if (mash > 0)
            {
                // The crushed part: a low crumbly mound, rough and full of crevices while coarse, smoother as it turns to paste.
                float k = .55f + .45f * C01(mash), mrx = rx * k, mry = ry * k;
                for (int y = Mathf.FloorToInt(cy - mry - 3); y <= cy + mry + 1; y++)
                for (int x = Mathf.FloorToInt(cx - mrx - 1); x <= cx + mrx + 1; x++)
                {
                    float u = (x + .5f - cx) / mrx, v = (y + .5f - cy) / mry;
                    float e = u * u + v * v;
                    float rough = (Vn(x / 2.5f + seed, y / 1.8f) - .5f) * (1 - m * .7f) * .45f;
                    if (e > 1 + rough)
                        continue;
                    float coarse = Vn(x / 2.2f + seed * 3, y / 1.6f), fine = Vn(x / 1.1f, y / .9f + seed);
                    float light = .76f - v * .14f - u * .08f + (coarse - .5f) * .5f * (1 - m * .55f) + (fine - .5f) * .16f;
                    // Crevices between the crumbs, and the darker rim where the mound meets the bowl.
                    if (coarse < .3f && m < .8f)
                        light -= .18f * (1 - m);
                    if (e > .78f)
                        light -= (e - .78f) * .9f;
                    Color32 c = paste;
                    if (flecks.HasValue && Vn(x / 1.5f + seed * 7, y / 1.2f) > .64f + m * .12f)
                        c = flecks.Value;
                    if (wet > 0 && fine > .82f)
                        light += .2f * wet;
                    a.Blend(x, y, Shade(c, light, x, y));
                }
            }

            // Pieces not yet crushed: whole dice at first, then broken chunks, fewer and smaller the more it is mashed.
            int left = Mathf.RoundToInt(pieces * Mathf.Clamp01(1 - mash * .5f));
            var order = new System.Collections.Generic.List<int>();
            for (int i = 0; i < left; i++)
                order.Add(i);
            Vector2 Spot(int i)
            {
                float ang = i * 2.39996f + seed, d = Mathf.Sqrt((i + .5f) / Mathf.Max(1, pieces));
                return new Vector2(cx + Mathf.Cos(ang) * d * rx * .82f, cy + Mathf.Sin(ang) * d * ry * .7f - (1 - d) * 3);
            }

            order.Sort((p, q) => Spot(p).y.CompareTo(Spot(q).y));
            foreach (int i in order)
            {
                Vector2 p = Spot(i);
                float s = Mathf.Lerp(7, 3.2f, C01(mash)) + Hash(i, seed) * 1.6f;
                if (mash <= .05f)
                    Dice(a, p.x, p.y, s, lumpColor, i + seed);
                else
                    Chunk(a, p.x, p.y, s, lumpColor, i + seed);
            }
        }

        /// <summary>A broken, crumbly piece: irregular, lit from the upper left, a soft shadow under it.</summary>
        public static void Chunk(PixelCanvas a, float cx, float cy, float s, Color32 c, int seed)
        {
            float r = Mathf.Max(1.2f, s / 2);
            for (int y = Mathf.FloorToInt(cy - r - 1); y <= cy + r + 1; y++)
            for (int x = Mathf.FloorToInt(cx - r - 1); x <= cx + r + 1; x++)
            {
                float dx = (x + .5f - cx) / r, dy = (y + .5f - cy) / (r * .85f);
                float edge = 1 + (Hash(x * 5 + seed, y * 3) - .5f) * .5f, d = dx * dx + dy * dy;
                if (d > edge)
                {
                    // A dark seam all round so the piece stands out from the mash it sits in, heavier underneath.
                    if (d < edge + .9f)
                        a.Blend(x, y, Out, dy > .2f ? .6f : .3f);
                    continue;
                }

                float light = .95f - dy * .3f - dx * .14f + (Hash(x, y + seed) - .5f) * .1f;
                if (dy > .45f)
                    light -= .2f;
                a.Blend(x, y, Shade(c, light, x, y));
            }
        }

        // ------------------------------------------------------------------ vegetables

        /// <summary>A length of cucumber lying on the board, sliced from the right end (<paramref name="cut"/> 0-1 gone).</summary>
        public static void Cucumber(PixelCanvas a, float x0, float x1, float cy, float r, float cut)
        {
            if (ScenarioThirdArt.Cucumber(a, x0, x1, cy, r, cut)) return;
            float xe = x1 - (x1 - x0) * C01(cut);
            for (int y = Mathf.FloorToInt(cy - r - 1); y <= cy + r + 1; y++)
            for (int x = Mathf.FloorToInt(x0 - 2); x <= xe + 1; x++)
            {
                float v = (y + .5f - cy) / r;
                float endL = x < x0 + r * .6f ? Sq((x + .5f - x0 - r * .6f) / (r * .6f)) : 0;
                bool inside = v * v + endL <= 1 && x + .5f <= xe;
                if (!inside)
                {
                    if ((v * v + endL <= 1.3f) && x + .5f <= xe + 1)
                        a.Blend(x, y, Out, .85f);
                    continue;
                }

                if (x + 1.5f > xe && cut > 0)
                {
                    // The cut face: green rim, pale flesh, the seeds.
                    float rr = Mathf.Abs(v);
                    a.Blend(x, y, rr > .8f ? CukeSkin : rr < .35f ? Hex("#e8f4d4") : CukeFlesh);
                    continue;
                }

                float light = .62f - v * .28f + (Mathf.Abs(v + .45f) < .12f ? .18f : 0);
                Color32 c = CukeSkin;
                // Pale stripes and the bumps along the skin.
                if (Mathf.Sin(x * .5f + v * 3) > .75f)
                    c = Mix(c, Hex("#6a9a40"), .5f);
                if (Hash(x * 3, y * 5) < .06f)
                    light += .2f;
                a.Blend(x, y, ScenarioThirdArt.Grain(a, Shade(c, light, x, y), "A15", "01_cucumber_whole", (x - x0) / Mathf.Max(1, x1 - x0), (v + 1) / 2));
            }
        }

        /// <summary>One thin round of cucumber lying flat: dark rim, pale green flesh, a ring of seeds.</summary>
        public static void CukeSlice(PixelCanvas a, float cx, float cy, float r, int seed, float wilt = 0)
        {
            float ry = r * .62f;
            for (int y = Mathf.FloorToInt(cy - ry - 1); y <= cy + ry + 1; y++)
            for (int x = Mathf.FloorToInt(cx - r - 1); x <= cx + r + 1; x++)
            {
                float e = Sq((x + .5f - cx) / r) + Sq((y + .5f - cy) / ry);
                if (e > 1.25f)
                    continue;
                if (e > 1)
                {
                    a.Blend(x, y, Out, .6f);
                    continue;
                }

                float q = Mathf.Sqrt(e);
                Color32 c = q > .82f ? CukeSkin : q > .45f ? CukeFlesh : Hex("#e6f2cc");
                if (q < .45f && q > .2f && Hash(x * 7 + seed, y) < .3f)
                    c = Hex("#f8fbe8");
                c = Mix(c, Hex("#a8c890"), wilt * .35f);
                a.Blend(x, y, Shade(c, .72f - (y - cy) / ry * .08f + (wilt > .5f ? .06f : 0), x, y));
            }
        }

        /// <summary>A carrot (a quarter of one) lying on the board, cut from the right.</summary>
        public static void Carrot(PixelCanvas a, float x0, float x1, float cy, float r, float cut)
        {
            float xe = x1 - (x1 - x0) * C01(cut);
            for (int y = Mathf.FloorToInt(cy - r - 1); y <= cy + r + 1; y++)
            for (int x = Mathf.FloorToInt(x0 - 1); x <= xe + 1; x++)
            {
                float t = (x - x0) / (x1 - x0), rr = r * (.55f + .45f * t);
                float v = (y + .5f - cy) / rr;
                bool inside = Mathf.Abs(v) <= 1 && x >= x0 && x + .5f <= xe;
                if (!inside)
                {
                    if (Mathf.Abs(v) <= 1.25f && x >= x0 - 1 && x + .5f <= xe + 1)
                        a.Blend(x, y, Out, .85f);
                    continue;
                }

                float light = .66f - v * .25f + (Mathf.Abs(v + .4f) < .15f ? .15f : 0) - (Mathf.Sin(x * 1.3f) > .85f ? .12f : 0);
                a.Blend(x, y, Shade(x + 1.5f > xe && cut > 0 ? Hex("#f4a050") : CarrotC, light, x, y));
            }
        }

        /// <summary>An onion wedge (1/8) on the board: papery layers in pale cream arcs, minced from the tip.</summary>
        public static void OnionWedge(PixelCanvas a, float cx, float cy, float r, float cut)
        {
            float left = 1 - C01(cut);
            if (left <= .02f)
                return;
            // A wedge cut through the root lying on its side: the layers fan up from the point as curved bands. It is
            // minced away from the right, the cut face showing as a pale edge.
            float a0 = Mathf.PI * .26f, a1 = Mathf.PI * .74f, aCut = Mathf.Lerp(a1, a0, left);
            for (int y = Mathf.FloorToInt(cy - r - 2); y <= cy + 1; y++)
            for (int x = Mathf.FloorToInt(cx - r - 2); x <= cx + r + 2; x++)
            {
                float dx = x + .5f - cx, dy = cy - (y + .5f);
                float d = Mathf.Sqrt(dx * dx + dy * dy), ang = Mathf.Atan2(dy, dx);
                bool inside = d <= r && d > .8f && ang >= aCut && ang <= a1;
                if (!inside)
                {
                    if (d <= r + 1.2f && ang >= aCut - .1f && ang <= a1 + .1f && dy > -1.2f)
                        a.Blend(x, y, Out, .9f);
                    continue;
                }

                float band = d / r * 6, frac = band - Mathf.Floor(band);
                Color32 c = frac < .24f ? Hex("#bfae86") : OnionC;
                if (d > r - 1.6f)
                    c = Hex("#e6d29a");
                float light = .84f - (ang - a0) / (a1 - a0) * .16f + (frac > .5f ? .05f : 0);
                if (cut > 0 && ang < aCut + .07f)
                    light += .1f;
                a.Blend(x, y, Shade(c, light, x, y));
            }
        }

        /// <summary>Tiny bits of minced onion or carrot in a small pile.</summary>
        public static void Bits(PixelCanvas a, float cx, float cy, float rx, float ry, int n, Color32 c, int seed, float s = 2)
        {
            for (int i = 0; i < n; i++)
            {
                float ang = i * 2.39996f + seed, d = Mathf.Sqrt((i + .5f) / n);
                float x = cx + Mathf.Cos(ang) * d * rx, y = cy + Mathf.Sin(ang) * d * ry - (1 - d) * 2;
                if (s <= 2)
                {
                    a.FillRect(Mathf.Round(x), Mathf.Round(y) + 1, 2, 1, Out, .5f);
                    a.FillRect(Mathf.Round(x), Mathf.Round(y), 2, 1, Shade(c, .8f, (int)x, (int)y));
                }
                else
                    Dice(a, x, y, s, c, i + seed);
            }
        }

        /// <summary>A dollop (or several) of mayonnaise: glossy cream peaks.</summary>
        public static void Mayo(PixelCanvas a, float cx, float cy, float s)
        {
            a.Ellipse(cx, cy + 1, 4 * s + 1, 2.4f * s + 1, Out);
            a.Ellipse(cx, cy + 1, 4 * s, 2.4f * s, Shade(MayoC, .62f, 0, 0));
            a.Ellipse(cx - .5f, cy, 3 * s, 1.8f * s, Shade(MayoC, .86f, 0, 0));
            a.FillRect(Mathf.Round(cx - s), Mathf.Round(cy - 1.4f * s), 2, 1, Hex("#ffffff"));
        }

        // ------------------------------------------------------------------ eggs

        /// <summary>A whole egg in its shell lying on its side, cracked (0-1) and with <paramref name="peel"/> of the shell off.</summary>
        public static void Egg(PixelCanvas a, float cx, float cy, float rx, float ry, float crack, float peel, int seed, float wet = 0)
        {
            for (int y = Mathf.FloorToInt(cy - ry - 1); y <= cy + ry + 1; y++)
            for (int x = Mathf.FloorToInt(cx - rx - 1); x <= cx + rx + 1; x++)
            {
                float u = (x + .5f - cx) / rx, v = (y + .5f - cy) / ry;
                float e = u * u * (u > 0 ? 1.15f : .9f) + v * v;
                if (e > 1.22f)
                    continue;
                if (e > 1)
                {
                    a.Blend(x, y, Out, .9f);
                    continue;
                }

                float light = .78f - v * .3f - u * .08f + (Sq(u + .35f) + Sq(v + .45f) < .06f ? .2f : 0);
                // The shell comes off from the right: the white shows through, smooth and glossy.
                bool peeled = u > 1 - peel * 2.1f && Vn(x / 2f + seed, y / 2f) > .22f || peel >= 1;
                Color32 c = peeled ? WhiteC : ShellC;
                if (!peeled && crack > 0 && Mathf.Abs(Mathf.Sin(u * 9 + seed) * .35f - v) < .07f && Mathf.Abs(u) < crack)
                    c = Hex("#8a7a6a");
                if (wet > 0 && peeled && Hash(x, y * 3) < .05f)
                    light += .15f;
                a.Blend(x, y, Shade(c, light, x, y));
            }
        }

        /// <summary>
        /// A deep steel colander (체망 소쿠리) with two side handles and a perforated wall; <paramref name="inside"/> draws
        /// what sits in it before the front lip goes over.
        /// </summary>
        public static void Colander(PixelCanvas a, float cx, float cy, float rx, float ry, float depth, System.Action<PixelCanvas> inside = null)
        {
            a.Ellipse(cx + 3, cy + depth + 3, rx * .8f, ry * .5f, Rgba(0, 0, 0, .3f));
            // Handles.
            for (int s = -1; s <= 1; s += 2)
            {
                float hx = cx + s * (rx + 3);
                a.FillRect(hx - 4, cy - 2, 8, 5, Out);
                a.FillRect(hx - 3, cy - 1, 6, 3, KitchenArt.Steel[4]);
                a.FillRect(hx - 3, cy - 1, 6, 1, KitchenArt.Steel[5]);
            }

            bool Body(int x, int y)
            {
                float nx = (x + .5f - cx) / rx;
                if (nx * nx + Sq((y + .5f - cy) / ry) <= 1)
                    return true;
                float k = 1 - C01((y + .5f - cy) / depth) * .3f;
                return y + .5f >= cy && y + .5f <= cy + depth && Mathf.Abs(nx) <= k ||
                       y + .5f > cy + depth && Sq(nx / .7f) + Sq((y + .5f - cy - depth) / (ry * .7f)) <= 1;
            }

            for (int y = Mathf.FloorToInt(cy - ry - 1); y <= cy + depth + ry + 1; y++)
            for (int x = Mathf.FloorToInt(cx - rx - 1); x <= cx + rx + 1; x++)
            {
                if (!Body(x, y))
                {
                    if (Body(x - 1, y) || Body(x + 1, y) || Body(x, y - 1) || Body(x, y + 1))
                        a.Blend(x, y, Out);
                    continue;
                }

                float nx = (x + .5f - cx) / rx;
                float er = nx * nx + Sq((y + .5f - cy) / ry), ei = Sq((x + .5f - cx) / (rx - 3)) + Sq((y + .5f - cy - 1) / (ry - 2));
                Color32 c;
                if (ei <= 1)
                {
                    // The inside: the far wall, its holes catching light.
                    c = Sh(KitchenArt.Steel, .34f + (y - cy) / ry * .2f - nx * .1f, x, y);
                    if ((x + (y / 3) % 2 * 2) % 4 == 0 && y % 3 == 0 && y < cy)
                        c = Sh(KitchenArt.Steel, .7f, x, y);
                }
                else if (er <= 1)
                    c = Sh(KitchenArt.Steel, .92f - nx * .25f, x, y);
                else
                {
                    c = Sh(KitchenArt.Steel, .64f - nx * .35f + (Mathf.Abs(nx + .5f) < .07f ? .25f : 0) - (y - cy) / (depth + ry) * .2f, x, y);
                    // Rows of punched holes on the outside wall.
                    if (y > cy + 2 && y < cy + depth + ry * .4f && (x + (y / 3) % 2 * 2) % 4 == 0 && y % 3 == 0)
                        c = Out;
                }

                a.Blend(x, y, c);
            }

            if (inside == null)
                return;
            inside(a);
            for (int y = Mathf.FloorToInt(cy); y <= cy + ry + 1; y++)
            for (int x = Mathf.FloorToInt(cx - rx); x <= cx + rx; x++)
            {
                float nx = (x + .5f - cx) / rx;
                float er = nx * nx + Sq((y + .5f - cy) / ry), ei = Sq((x + .5f - cx) / (rx - 3)) + Sq((y + .5f - cy - 1) / (ry - 2));
                if (er <= 1 && ei > 1)
                    a.Blend(x, y, Sh(KitchenArt.Steel, .86f - nx * .3f, x, y));
                else if (er > 1 && er < 1.15f && y > cy)
                    a.Blend(x, y, Out);
            }
        }

        /// <summary>A bit of broken shell.</summary>
        public static void Shell(PixelCanvas a, float x, float y, int seed)
        {
            int px = Mathf.RoundToInt(x), py = Mathf.RoundToInt(y);
            int w = 3 + (int)(Hash(seed, 1) * 2);
            a.FillRect(px - 1, py - 1, w + 2, 4, Out, .6f);
            a.FillRect(px, py, w, 2, Shade(ShellC, .75f, px, py));
            a.FillRect(px, py + 1, w, 1, Shade(ShellC, .5f, px, py));
        }
    }
}
