using System.Collections.Generic;
using UnityEngine;
using static FantasyClinaryArk.Px;

namespace FantasyClinaryArk
{
    /// <summary>
    /// B02 육회 drawn like the rest of the kitchen: julienned raw beef with its fine fat streaks, the yellow-green
    /// 궁채 and its small dice, the chive bundle and its rings, the dark sauce pooled on a white plate, the 육회
    /// pressed into a steel ring, the cured yolk grated over it like snow, and the 김부각 crisps on the side.
    /// </summary>
    internal static class YukhoeArt
    {
        private static readonly Color32 Out = KitchenArt.Out;
        public static readonly Color32 BeefC = Hex("#a81e2a"), BeefDeep = Hex("#560a14"), FatC = Hex("#f0cfc4"), GungC = Hex("#c6d27a"),
            ChiveC = Hex("#3f7f2c"), SauceC = Hex("#3c1c10"), YolkC = Hex("#ee8c12"), SnowC = Hex("#fbbf3c"), SeaweedC = Hex("#1b2a20"),
            CoatC = Hex("#efe4c6"), PlateC = Hex("#f6f2ea");

        public static Color32 Shade(Color32 c, float light, int x, int y) => DongpoArt.Shade(c, light, x, y);

        // ------------------------------------------------------------------ beef

        /// <summary>
        /// The julienned beef: strips about two pixels wide running in slowly turning directions, dark gaps between
        /// them and pale streaks of fat along a few. Returns the light for one pixel and whether it is a gap.
        /// </summary>
        public static float Strips(int x, int y, int seed, out bool gap, out bool fat)
        {
            float ang = (Vn(x / 26f + seed * 3.1f, y / 18f + seed) - .5f) * 2.6f + .5f;
            float u = (-x * Mathf.Sin(ang) + y * 1.8f * Mathf.Cos(ang)) / 3.6f + Vn(x / 11f, y / 8f + seed) * .9f;
            float f = u - Mathf.Floor(u);
            int strip = Mathf.FloorToInt(u);
            // Strips are cut short here and there along their length.
            float along = (x * Mathf.Cos(ang) + y * 1.8f * Mathf.Sin(ang)) / 9f + Hash(strip, seed) * 7;
            float g = along - Mathf.Floor(along);
            gap = f < .2f || g < .06f && Hash(strip * 3, Mathf.FloorToInt(along)) < .5f;
            fat = !gap && Hash(strip * 7 + seed, Mathf.FloorToInt(along)) < .12f && f > .62f && f < .8f;
            return f < .45f ? .78f : f < .75f ? .6f : .44f;
        }

        public static Color32 BeefAt(int x, int y, int seed, float light, float sauce, float smear = 0)
        {
            float l = Strips(x, y, seed, out bool gap, out bool fat);
            if (smear > 0)
            {
                l = Mathf.Lerp(l, .5f, smear);
                gap &= Hash(x, y * 3) > smear;
            }

            Color32 c = fat ? Mix(BeefC, FatC, .75f) : BeefC;
            if (sauce > 0)
                c = Mix(c, Hex("#5a1410"), sauce * .35f);
            if (gap)
                return Shade(BeefDeep, light - .15f, x, y);
            Color32 s = Shade(c, light + (l - .6f) * 1.1f, x, y);
            // Wet sheen along the lit edge of the odd strip.
            if (!fat && l > .7f && Hash(x * 13 + seed, y * 5) < .06f + sauce * .06f)
                s = Mix(s, Hex("#ffd0c8"), .6f);
            return s;
        }

        /// <summary>
        /// A loose mound of beef strips filling an ellipse, highest in the middle. <paramref name="gung"/> dice are
        /// scattered over it: piled on one side while <paramref name="mixed"/> is 0, spread all through it at 1.
        /// </summary>
        public static void Mound(PixelCanvas a, float cx, float cy, float rx, float ry, int seed, int gung, float mixed, float sauce = 0)
        {
            for (int y = Mathf.FloorToInt(cy - ry - 2); y <= cy + ry; y++)
            for (int x = Mathf.FloorToInt(cx - rx); x <= cx + rx; x++)
            {
                float nx = (x + .5f - cx) / rx, ny = (y + .5f - cy) / ry;
                float e = nx * nx + ny * ny;
                float edge = 1 + (Vn(x / 3f + seed, y / 3f) - .5f) * .25f;
                if (e > edge)
                    continue;
                float light = .62f - nx * .12f - ny * .1f + (1 - e) * .1f;
                a.Blend(x, y, BeefAt(x, y, seed, light, sauce));
            }

            for (int i = 0; i < gung; i++)
            {
                // Each piece starts in the heap at the back left and moves out to its own place as it is folded in.
                float hx = cx - rx * .35f + (Hash(i, 3 + seed) - .5f) * rx * .5f, hy = cy - ry * .25f + (Hash(5 + seed, i) - .5f) * ry * .4f;
                float tx = cx + (Hash(i, 7) - .5f) * rx * 1.6f, ty = cy + (Hash(9, i) - .5f) * ry * 1.5f;
                if (Sq((tx - cx) / rx) + Sq((ty - cy) / ry) > .8f)
                    continue;
                float t = Mathf.Clamp01(mixed * 1.15f - Hash(i, 11) * .15f);
                float px = Mathf.Lerp(hx, tx, t), py = Mathf.Lerp(hy, ty, t);
                // Some pieces end up under the beef once it is folded.
                if (t > .6f && Hash(i, 13) < .35f * t)
                    continue;
                GungBit(a, px, py, i);
            }
        }

        // ------------------------------------------------------------------ 궁채

        /// <summary>One small die of 궁채: crunchy yellow-green with a darker ridge and a bright cut face.</summary>
        public static void GungBit(PixelCanvas a, float x, float y, int seed)
        {
            int px = Mathf.RoundToInt(x), py = Mathf.RoundToInt(y);
            bool wide = Hash(seed, 31) < .5f;
            int w = wide ? 3 : 2, h = wide ? 2 : 3;
            a.FillRect(px - 1, py - 1, w + 2, h + 2, Out, .55f);
            for (int j = 0; j < h; j++)
            for (int i = 0; i < w; i++)
                a.Blend(px + i, py + j, Shade(GungC, j == 0 ? .82f : i == 0 ? .5f : .66f, px + i, py + j));
        }

        /// <summary>
        /// Three 궁채 stems lying across the board from <paramref name="x0"/> to <paramref name="x1"/>, everything left
        /// of <paramref name="from"/> already cut away.
        /// </summary>
        public static void Stems(PixelCanvas a, float x0, float x1, float cy, float from)
        {
            for (int s = 0; s < 4; s++)
            {
                float yBase = cy - 7 + s * 4.5f;
                float start = x0 + from, end = x1 + (s == 1 ? 6 : s == 3 ? -8 : s * 2);
                if (end - start < 1)
                    continue;
                for (int x = Mathf.FloorToInt(start) - 1; x <= end + 1; x++)
                {
                    float t = (x - x0) / Mathf.Max(1, x1 - x0);
                    int y0 = Mathf.RoundToInt(yBase + Mathf.Sin(t * 2.6f + s) * 1.3f);
                    // The stem narrows toward its tip.
                    int th = t > .85f ? 2 : 3;
                    if (x < start || x > end)
                    {
                        a.FillRect(x, y0 - 1, 1, th + 2, Out, .8f);
                        continue;
                    }

                    a.Blend(x, y0 - 1, Out, .85f);
                    a.Blend(x, y0 + th, Out, .85f);
                    for (int j = 0; j < th; j++)
                    {
                        float light = j == 0 ? .9f : j == th - 1 ? .48f : .66f;
                        if (x < start + 1.5f)
                            light = .95f;
                        else if (j == 1 && (x * 3 + s * 7) % 23 < 2)
                            light -= .16f;
                        a.Blend(x, y0 + j, Shade(GungC, light, x, y0 + j));
                    }
                }
            }
        }

        /// <summary>The dice already cut, heaped to one side.</summary>
        public static void GungPile(PixelCanvas a, float cx, float cy, int n)
        {
            for (int i = 0; i < n * 3; i++)
            {
                float r = Mathf.Sqrt(Hash(i, 41)) * (6 + n * .6f), ang = Hash(43, i) * Mathf.PI * 2;
                GungBit(a, cx + Mathf.Cos(ang) * r, cy + Mathf.Sin(ang) * r * .5f, i);
            }
        }

        // ------------------------------------------------------------------ chives

        /// <summary>A bundle of chives lying across the board, cut back to <paramref name="from"/> px from the left.</summary>
        public static void Chives(PixelCanvas a, float x0, float x1, float cy, float from)
        {
            for (int s = 0; s < 6; s++)
            {
                float y = cy - 6 + s * 2;
                float start = x0 + from, end = x1 + (Hash(s, 51) - .5f) * 14;
                if (end - start < 1)
                    continue;
                a.FillRect(Mathf.Round(start) - 1, y - 1, end - start + 2, 4, Out, .8f);
                for (int x = Mathf.FloorToInt(start); x < end; x++)
                {
                    a.Blend(x, (int)y, Shade(ChiveC, .82f - (x - start < 1.5f ? -.15f : 0), x, (int)y));
                    a.Blend(x, (int)y + 1, Shade(ChiveC, .5f, x, (int)y + 1));
                }

                // The tip of each chive tapers to a point.
                a.Blend(Mathf.RoundToInt(end), (int)y, Shade(ChiveC, .6f, 0, 0));
            }

            // A rubber band holding the bundle.
            float bx = x1 - 26;
            if (bx > x0 + from + 2)
            {
                a.FillRect(bx - 1, cy - 8, 4, 15, Out);
                a.FillRect(bx, cy - 7, 2, 13, Hex("#c8504a"));
            }
        }

        /// <summary>One little ring of chopped chive.</summary>
        public static void ChiveRing(PixelCanvas a, float x, float y, int seed, float alpha = 1)
        {
            int px = Mathf.RoundToInt(x), py = Mathf.RoundToInt(y);
            a.Blend(px, py, Shade(ChiveC, Hash(seed, 3) < .5f ? .9f : .7f, px, py), alpha);
            a.Blend(px + 1, py, Shade(ChiveC, .5f, px + 1, py), alpha);
            if (Hash(seed, 5) < .4f)
                a.Blend(px, py + 1, Shade(ChiveC, .45f, px, py + 1), alpha);
        }

        public static void ChivePile(PixelCanvas a, float cx, float cy, int n)
        {
            for (int i = 0; i < n * 4; i++)
            {
                float r = Mathf.Sqrt(Hash(i, 61)) * (4 + n * .35f), ang = Hash(63, i) * Mathf.PI * 2;
                ChiveRing(a, cx + Mathf.Cos(ang) * r, cy + Mathf.Sin(ang) * r * .45f, i);
            }
        }

        // ------------------------------------------------------------------ plate, sauce, ring and puck

        /// <summary>A wide plain white plate: a soft rim shadow and the flat well.</summary>
        public static void Plate(PixelCanvas a, float cx, float cy, float rx, float ry)
        {
            a.Ellipse(cx + 5, cy + 8, rx + 2, ry + 2, Rgba(0, 0, 0, .3f));
            a.Ellipse(cx, cy, rx + 1, ry + 1, Out);
            for (int y = Mathf.FloorToInt(cy - ry); y <= cy + ry; y++)
            for (int x = Mathf.FloorToInt(cx - rx); x <= cx + rx; x++)
            {
                float e = Sq((x + .5f - cx) / rx) + Sq((y + .5f - cy) / ry);
                if (e > 1)
                    continue;
                float r = Mathf.Sqrt(e);
                float light = r > .74f ? .9f - (y - cy) / ry * .14f - (r > .96f ? .12f : 0) : .76f + (cy - y) / ry * .06f;
                if (Mathf.Abs(r - .74f) < .025f && y < cy)
                    light -= .12f;
                if (Mathf.Abs(r - .74f) < .025f && y >= cy)
                    light += .08f;
                a.Blend(x, y, Shade(PlateC, light, x, y));
            }
        }

        /// <summary>The sauce spooned onto the plate: a dark glossy pool with a soft uneven edge and a highlight.</summary>
        public static void SaucePool(PixelCanvas a, float cx, float cy, float amount, float time)
        {
            if (amount <= 0)
                return;
            float rx = 10 + 24 * Mathf.Sqrt(Mathf.Clamp(amount, 0, 2.5f) / 2.5f) * 1.2f, ry = rx * .46f;
            for (int y = Mathf.FloorToInt(cy - ry - 2); y <= cy + ry + 2; y++)
            for (int x = Mathf.FloorToInt(cx - rx - 2); x <= cx + rx + 2; x++)
            {
                float nx = (x + .5f - cx) / rx, ny = (y + .5f - cy) / ry;
                float e = nx * nx + ny * ny;
                float edge = 1 + (Vn(x / 6f + 9, y / 4f) - .5f) * .35f;
                if (e > edge)
                    continue;
                float light = .52f + (e > edge - .16f ? .12f : 0) - ny * .05f;
                Color32 c = Shade(SauceC, light, x, y);
                if (Sq(nx + .3f) / .05f + Sq(ny + .35f) / .03f < 1)
                    c = Mix(c, Hex("#d8a070"), .6f);
                a.Blend(x, y, c, .95f);
            }
        }

        /// <summary>
        /// The 육회 pressed into a round: a short cylinder of strips. <paramref name="press"/> 0 is a loose heap,
        /// 1 a neat firm round, above 1.2 squashed flat and smeared.
        /// </summary>
        public static void Puck(PixelCanvas a, float cx, float cy, float r, float press, int seed, float sauce = .2f, float fill = 1)
        {
            float loose = Mathf.Clamp01(1 - press), squash = Mathf.Clamp01((press - 1.15f) / .6f);
            float h = (11 + loose * 4 - squash * 5) * fill;
            float rr = r * (1 + squash * .18f), ry = rr * .44f;
            float top = cy - h;
            a.Ellipse(cx + 3, cy + 2, rr + 1, ry * .9f, Rgba(30, 6, 4, .3f));
            for (int y = Mathf.FloorToInt(top - ry - 3); y <= cy + ry + 1; y++)
            for (int x = Mathf.FloorToInt(cx - rr - 3); x <= cx + rr + 3; x++)
            {
                float nx = (x + .5f - cx) / rr;
                float wob = (Vn(x / 3f + seed, y / 2.5f) - .5f) * (.35f * loose + .06f);
                float et = nx * nx + Sq((y + .5f - top) / ry);
                bool inTop = et <= 1 + wob;
                bool inSide = Mathf.Abs(nx) <= 1 + wob * .6f && y + .5f >= top && (y + .5f <= cy || nx * nx + Sq((y + .5f - cy) / ry) <= 1);
                if (!inTop && !inSide)
                    continue;
                Color32 c;
                if (inTop)
                    c = BeefAt(x, y, seed, .74f - nx * .1f - (y - top) / ry * .06f, sauce, squash * .6f);
                else
                {
                    // The side: strips run more upright, darker toward the bottom and the right.
                    float l = .5f - nx * .16f - (y - top) / Mathf.Max(1, cy + ry - top) * .14f;
                    c = BeefAt(x * 2, y / 2, seed + 3, l, sauce, squash * .6f);
                }

                a.Blend(x, y, c);
            }

            // A dark line round the outside so the round reads on the sauce.
            for (int y = Mathf.FloorToInt(top - ry - 3); y <= cy + ry + 2; y++)
            for (int x = Mathf.FloorToInt(cx - rr - 4); x <= cx + rr + 4; x++)
            {
                bool In(int px, int py)
                {
                    float nx = (px + .5f - cx) / rr;
                    float wob = (Vn(px / 3f + seed, py / 2.5f) - .5f) * (.35f * loose + .06f);
                    return nx * nx + Sq((py + .5f - top) / ry) <= 1 + wob ||
                           Mathf.Abs(nx) <= 1 + wob * .6f && py + .5f >= top && (py + .5f <= cy || nx * nx + Sq((py + .5f - cy) / ry) <= 1);
                }

                if (!In(x, y) && (In(x - 1, y) || In(x + 1, y) || In(x, y - 1) || In(x, y + 1)))
                    a.Blend(x, y, Out, .8f);
            }
        }

        public static float PuckTop(float cy, float press, float fill = 1)
        {
            float loose = Mathf.Clamp01(1 - press), squash = Mathf.Clamp01((press - 1.15f) / .6f);
            return cy - (11 + loose * 4 - squash * 5) * fill;
        }

        /// <summary>The steel ring mould: back half before the contents, front half after (<paramref name="front"/>).</summary>
        public static void Ring(PixelCanvas a, float cx, float cy, float r, float h, bool front)
        {
            float ry = r * .44f, top = cy - h;
            for (int y = Mathf.FloorToInt(top - ry - 2); y <= cy + ry + 2; y++)
            for (int x = Mathf.FloorToInt(cx - r - 2); x <= cx + r + 2; x++)
            {
                float nx = (x + .5f - cx) / r;
                float eo = nx * nx + Sq((y + .5f - top) / ry), ei = Sq((x + .5f - cx) / (r - 1.5f)) + Sq((y + .5f - top) / (ry - 1));
                bool lipBack = eo <= 1 && ei > 1 && y + .5f < top;
                bool lipFront = eo <= 1 && ei > 1 && y + .5f >= top;
                bool wall = Mathf.Abs(nx) <= 1 && y + .5f >= top && nx * nx + Sq((y + .5f - cy) / ry) <= 1 && nx * nx + Sq((y + .5f - top) / ry) > 1 && y + .5f > top;
                if (!front && lipBack)
                    a.Blend(x, y, Sh(KitchenArt.Steel, .55f, x, y));
                else if (front && lipFront)
                    a.Blend(x, y, Sh(KitchenArt.Steel, .95f - nx * .2f, x, y));
                else if (front && wall)
                    a.Blend(x, y, Sh(KitchenArt.Steel, .66f - nx * .38f + (Mathf.Abs(nx + .5f) < .08f ? .3f : 0), x, y), .92f);
            }

            if (!front)
                return;
            for (int y = Mathf.FloorToInt(top - ry - 2); y <= cy + ry + 2; y++)
            for (int x = Mathf.FloorToInt(cx - r - 2); x <= cx + r + 2; x++)
            {
                bool In(int px, int py)
                {
                    float nx = (px + .5f - cx) / r;
                    return nx * nx + Sq((py + .5f - top) / ry) <= 1 ||
                           Mathf.Abs(nx) <= 1 && py + .5f >= top && nx * nx + Sq((py + .5f - cy) / ry) <= 1;
                }

                if (!In(x, y) && (In(x - 1, y) || In(x + 1, y) || In(x, y - 1) || In(x, y + 1)))
                    a.Blend(x, y, Out);
            }
        }

        // ------------------------------------------------------------------ cured yolk

        /// <summary>
        /// Grated yolk settled on the round like fine orange snow: the cover grows with <paramref name="amount"/>
        /// (0-1), thickest in the middle.
        /// </summary>
        public static void Snow(PixelCanvas a, float cx, float top, float r, float amount, int seed)
        {
            if (amount <= 0)
                return;
            float ry = r * .44f;
            for (int y = Mathf.FloorToInt(top - ry - 3); y <= top + ry; y++)
            for (int x = Mathf.FloorToInt(cx - r); x <= cx + r; x++)
            {
                float e = Sq((x + .5f - cx) / (r * .92f)) + Sq((y + .5f - top + 1) / (ry * .92f));
                if (e > 1)
                    continue;
                float cover = amount * (1.25f - e * .9f);
                float n = Hash(x * 3 + seed, y * 7);
                if (n > cover)
                    continue;
                // Little heaps: a lighter pixel with a deeper one under it.
                int lift = (int)(amount * (1 - e) * 2.2f);
                float l = Vn(x / 2f + seed, y / 2f) > .5f ? .92f : .7f;
                a.Blend(x, y - lift, Shade(SnowC, l, x, y));
                if (Hash(x, y * 11 + seed) < .3f)
                    a.Blend(x, y - lift + 1, Shade(YolkC, .55f, x, y));
            }
        }

        /// <summary>Yolk that missed the round: a scatter of crumbs on the plate or the sauce around <paramref name="x"/>.</summary>
        public static void Crumbs(PixelCanvas a, float x, float y, int seed)
        {
            for (int i = 0; i < 16; i++)
            {
                float px = x + (Hash(i, seed) - .5f) * 16, py = y + (Hash(seed, i) - .5f) * 7;
                a.Blend(Mathf.RoundToInt(px), Mathf.RoundToInt(py), Shade(SnowC, Hash(i, seed + 1) < .5f ? .9f : .65f, i, seed));
            }
        }

        /// <summary>The cured yolk: a firm translucent orange disc, smaller as it is grated away (<paramref name="left"/> 0-1).</summary>
        public static void CuredYolk(PixelCanvas a, float cx, float cy, float left)
        {
            if (left <= 0)
                return;
            float rx = 3 + 5 * Mathf.Sqrt(left), ry = rx * .8f;
            a.Ellipse(cx, cy, rx + 1, ry + 1, Out);
            for (int y = Mathf.FloorToInt(cy - ry); y <= cy + ry; y++)
            for (int x = Mathf.FloorToInt(cx - rx); x <= cx + rx; x++)
            {
                float nx = (x + .5f - cx) / rx, ny = (y + .5f - cy) / ry;
                float e = nx * nx + ny * ny;
                if (e > 1)
                    continue;
                float light = .7f - nx * .15f - ny * .15f + (e < .3f ? .05f : 0);
                Color32 c = Shade(YolkC, light, x, y);
                if (Sq(nx + .35f) + Sq(ny + .4f) < .05f)
                    c = Mix(c, Hex("#fff0c0"), .8f);
                a.Blend(x, y, c);
            }
        }

        /// <summary>A long fine rasp lying left to right, its handle on the right.</summary>
        public static void Grater(PixelCanvas a, float x, float y)
        {
            x = Mathf.Round(x);
            y = Mathf.Round(y);
            a.FillRect(x - 31, y - 4, 64, 9, Out);
            for (int i = 0; i < 44; i++)
            for (int j = 0; j < 7; j++)
            {
                bool hole = (i + (j & 1) * 2) % 4 == 0 && j > 0 && j < 6;
                a.Blend((int)x - 30 + i, (int)y - 3 + j, hole ? Hex("#2e2e36") : Sh(KitchenArt.Steel, j == 0 ? .95f : .7f - j * .03f, i, j));
            }

            a.FillRect(x + 14, y - 3, 18, 7, Hex("#22232a"));
            a.FillRect(x + 14, y - 3, 18, 1, Hex("#4a4b58"));
            a.FillRect(x + 29, y - 1, 2, 2, Hex("#6a6b78"));
        }

        // ------------------------------------------------------------------ 김부각

        /// <summary>
        /// One crisp 김부각: a torn sheet of laver under a puffed, cracked rice-paste coating with sesame. Leaning
        /// pieces are drawn sheared by <paramref name="lean"/>.
        /// </summary>
        public static void Bugak(PixelCanvas a, float cx, float cy, float w, float h, int seed, float lean = 0)
        {
            for (int y = Mathf.FloorToInt(cy - h / 2 - 1); y <= cy + h / 2 + 1; y++)
            for (int x = Mathf.FloorToInt(cx - w / 2 - 4); x <= cx + w / 2 + 4; x++)
            {
                bool In(int px, int py)
                {
                    float v = (py + .5f - cy) / (h / 2);
                    float u = (px + .5f - cx - v * lean) / (w / 2);
                    float edge = 1 - (Vn(px / 2.5f + seed, py / 2.5f) - .5f) * .35f;
                    return Mathf.Abs(u) <= edge && Mathf.Abs(v) <= edge * 1.05f;
                }

                if (!In(x, y))
                {
                    if (In(x - 1, y) || In(x + 1, y) || In(x, y - 1) || In(x, y + 1))
                        a.Blend(x, y, Out);
                    continue;
                }

                // The fried rice paste covers most of the sheet in small puffed bubbles; the laver shows through
                // in cracks between them and along the torn edge.
                float n = Vn(x / 3f + seed * 2, y / 2.4f);
                bool edgeBand = !In(x - 2, y) || !In(x + 2, y) || !In(x, y - 2) || !In(x, y + 2);
                Color32 c;
                if (n > .34f && !(edgeBand && n < .5f))
                {
                    float bub = Vn(x / 1.6f + seed, y / 1.4f + 5);
                    float up = Vn(x / 1.6f + seed, (y - 1) / 1.4f + 5);
                    float l = .66f + (bub - .5f) * .4f + (bub > up ? .14f : -.06f);
                    c = Shade(Mix(CoatC, Hex("#e6c27a"), .3f + (1 - n) * .3f), l, x, y);
                    if (Hash(x * 7, y * 9 + seed) < .025f)
                        c = Hex("#fff6dc");
                    else if (Hash(x * 5 + seed, y * 3) < .02f)
                        c = Hex("#6e4e26");
                }
                else
                    c = Shade(SeaweedC, .55f + (Hash(x + seed, y) - .5f) * .25f + ((x * 2 + y) % 7 == 0 ? .2f : 0), x, y);
                a.Blend(x, y, c);
            }
        }

        // ------------------------------------------------------------------ props

        /// <summary>A small white dish of the dark sauce, <paramref name="level"/> 0-1.</summary>
        public static void SauceDish(PixelCanvas a, float cx, float cy, float level)
        {
            a.Ellipse(cx + 2, cy + 5, 15, 6, Rgba(0, 0, 0, .3f));
            a.Ellipse(cx, cy + 3, 15, 7, Out);
            a.Ellipse(cx, cy + 3, 14, 6, Shade(PlateC, .6f, 0, 0));
            a.Ellipse(cx, cy, 15, 7, Out);
            a.Ellipse(cx, cy, 14, 6, Shade(PlateC, .9f, 0, 0));
            a.Ellipse(cx, cy + .5f, 11, 4.5f, Shade(PlateC, .66f, 0, 0));
            if (level > 0)
            {
                a.Ellipse(cx, cy + .5f, 10.5f * (.5f + .5f * level), 4 * (.5f + .5f * level), SauceC);
                a.FillRect(cx - 4, cy - 1, 3, 1, Hex("#a87050"));
            }
        }

        /// <summary>A pair of chopsticks held at an angle, tips at (<paramref name="x"/>, <paramref name="y"/>).</summary>
        public static void Chopsticks(PixelCanvas a, float x, float y, float spread)
        {
            for (int s = 0; s < 2; s++)
            {
                float ox = s * (3 + spread);
                for (int i = 0; i < 44; i++)
                {
                    float px = x + ox + i * .55f, py = y - i;
                    a.FillRect(Mathf.Round(px) - 1, Mathf.Round(py), 4, 1, Out);
                }

                for (int i = 0; i < 44; i++)
                {
                    float px = x + ox + i * .55f, py = y - i;
                    a.FillRect(Mathf.Round(px), Mathf.Round(py), 2, 1, Sh(KitchenArt.Wood, i > 30 ? .45f : .75f, 0, i));
                }
            }
        }

        /// <summary>The 김부각 waiting on a small plate, <paramref name="n"/> pieces stacked.</summary>
        public static void BugakStack(PixelCanvas a, float cx, float cy, int n)
        {
            EggplantArt.Plate(a, cx, cy, 30, 15);
            for (int i = 0; i < n; i++)
                Bugak(a, cx - 2 + (i % 2) * 4, cy - 2 - i * 3, 34, 14, 7 + i * 5, (i % 2 - .5f) * 4);
        }
    }
}
