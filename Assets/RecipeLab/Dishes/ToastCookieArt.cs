using System;
using UnityEngine;
using static FantasyClinaryArk.Px;

namespace FantasyClinaryArk
{
    /// <summary>How one bite of 식빵 looks: coated or not, how brown each side is, which side is up, cinnamon on it.</summary>
    internal struct CubeLook
    {
        /// <summary>Butter mixture on it (0 dry, 1 evenly coated, above 1.2 soggy).</summary>
        public float Coat;
        /// <summary>How brown the side facing up and the side facing down are (0 raw, .7-.95 golden, above 1.2 dark).</summary>
        public float Up, Down;
        /// <summary>The sugar has set into a crisp crust once cooled (0-1); cinnamon dusted on (0-1).</summary>
        public float Set, Cinnamon;
    }

    /// <summary>
    /// A18 식빵 쿠키 drawn like the rest of the kitchen: two slices of 식빵 stacked on the board, their crusts trimmed
    /// side by side and the crumb diced into bites, butter melting in a small pan, the sugar and milk going in, bites
    /// tossed glossy in a bowl, spread one layer deep in the air fryer basket, browning through the drawer's window,
    /// flipped, set on a rack and dusted with cinnamon.
    /// </summary>
    internal static class ToastCookieArt
    {
        private static readonly Color32 Out = KitchenArt.Out;
        public static readonly Color32 CrumbC = Hex("#f6e8c8"), CrustC = Hex("#b06a30"), ButterC = Hex("#f2d070"), MixC = Hex("#f0d690"),
            MilkC = Hex("#f8f6ee"), SugarC = Hex("#fbf8f0"), CinnamonC = Hex("#8a4a20");

        public static Color32 Shade(Color32 c, float light, int x, int y) => DongpoArt.Shade(c, light, x, y);
        private static float C01(float v) => Mathf.Clamp01(v);

        /// <summary>The crumb browning: pale, golden, deep brown, burnt.</summary>
        public static Color32 Toast(float b)
        {
            if (b < .6f)
                return Mix(CrumbC, Hex("#ecc47a"), C01(b / .6f));
            if (b < 1f)
                return Mix(Hex("#ecc47a"), Hex("#d48c3a"), (b - .6f) / .4f);
            if (b < 1.4f)
                return Mix(Hex("#d48c3a"), Hex("#8a4a1c"), (b - 1) / .4f);
            return Mix(Hex("#8a4a1c"), Hex("#3a2010"), C01((b - 1.4f) / .4f));
        }

        // ------------------------------------------------------------------ the slices on the board

        /// <summary>
        /// Two slices of 식빵 stacked (the lower one's edge showing), the domed top. <paramref name="trimmed"/> is how
        /// many crust sides are cut off (top, right, bottom, left in that order); <paramref name="cutsX"/> and
        /// <paramref name="cutsY"/> are the knife lines through both slices.
        /// </summary>
        public static void Slices(PixelCanvas a, float x0, float y0, float w, float h, int trimmed, int cutsX, int cutsY, float spread = 0)
        {
            const int crust = 3;
            // What is left of the slice after trimming: the crust strip of each trimmed side is gone.
            float l = x0 + (trimmed >= 4 ? crust : 0), r = x0 + w - (trimmed >= 2 ? crust : 0);
            float t = y0 + (trimmed >= 1 ? crust + 4 : 0), b = y0 + h - (trimmed >= 3 ? crust : 0);

            bool In(float x, float y)
            {
                if (x < l || x >= r || y < t || y >= b)
                    return false;
                // The domed top (only while the top crust is on).
                if (trimmed < 1 && y < y0 + 8)
                {
                    float u = (x - (x0 + w / 2)) / (w / 2);
                    return y >= y0 + 8 - Mathf.Sqrt(Mathf.Max(0, 1 - u * u * 1.02f)) * 8 + (Mathf.Abs(u) > .9f ? 3 : 0);
                }

                return true;
            }

            bool Crust(float x, float y)
            {
                if (trimmed < 4 && x < x0 + crust) return true;
                if (trimmed < 2 && x >= x0 + w - crust) return true;
                if (trimmed < 3 && y >= y0 + h - crust) return true;
                if (trimmed < 1 && !In(x, y - crust)) return true;
                return false;
            }

            // The lower slice's edge, then the top slice.
            for (int pass = 0; pass < 2; pass++)
            {
                float ox = pass == 0 ? 2 : 0, oy = pass == 0 ? 3 : 0;
                for (int y = Mathf.FloorToInt(y0 - 1); y <= y0 + h + 4; y++)
                for (int x = Mathf.FloorToInt(x0 - 1); x <= x0 + w + 3; x++)
                {
                    float px = x + .5f - ox, py = y + .5f - oy;
                    // Bites drift apart a little once cut, so the grid shows.
                    float cw = (r - l) / (cutsX + 1), ch = (b - t) / (cutsY + 1);
                    int ix = cutsX > 0 ? Mathf.Clamp((int)((px - l) / cw), 0, cutsX) : 0, iy = cutsY > 0 ? Mathf.Clamp((int)((py - t) / ch), 0, cutsY) : 0;
                    px -= (ix - cutsX / 2f) * spread;
                    py -= (iy - cutsY / 2f) * spread;
                    if (!In(px, py))
                    {
                        if (In(px - 1, py) || In(px + 1, py) || In(px, py - 1) || In(px, py + 1))
                            a.Blend(x, y, Out, .85f);
                        continue;
                    }

                    if (pass == 0)
                    {
                        a.Blend(x, y, Shade(CrumbC, .42f, x, y));
                        continue;
                    }

                    bool crustPx = Crust(px, py);
                    float lx = (px - l) % cw, ly = (py - t) % ch;
                    bool line = cutsX > 0 && (lx < .9f && px - l > 1) || cutsY > 0 && (ly < .9f && py - t > 1);
                    Color32 c = crustPx ? CrustC : CrumbC;
                    float light = crustPx ? .5f + (py < y0 + 6 ? .2f : 0) : .78f - (py - y0) / h * .1f;
                    if (!crustPx && Hash(x * 3, y * 5) < .1f)
                        light -= .12f;
                    if (line && !crustPx)
                        light -= .3f;
                    a.Blend(x, y, Shade(c, light, x, y));
                }
            }
        }

        /// <summary>A trimmed crust strip lying on the board.</summary>
        public static void Strip(PixelCanvas a, float x, float y, float len, bool vertical)
        {
            float w = vertical ? 3 : len, h = vertical ? len : 3;
            a.FillRect(x - 1, y - 1, w + 2, h + 2, Out, .8f);
            for (int j = 0; j < h; j++)
            for (int i = 0; i < w; i++)
            {
                bool outer = vertical ? i == 0 : j == 0;
                a.Blend((int)x + i, (int)y + j, Shade(outer ? CrustC : Mix(CrustC, CrumbC, .5f), outer ? .5f : .72f, i, j));
            }
        }

        // ------------------------------------------------------------------ one bite

        /// <summary>
        /// One bite-sized cube seen from the front and above: the top face (the side facing up), the front face, a
        /// sliver of the side. Glossy with butter, browning per side, frosty once the sugar has set, cinnamon dust.
        /// </summary>
        public static void Cube(PixelCanvas a, float cx, float cy, float s, CubeLook l, int seed)
        {
            int x0 = Mathf.RoundToInt(cx - s / 2), y0 = Mathf.RoundToInt(cy - s / 2);
            int w = Mathf.RoundToInt(s), top = Mathf.Max(2, Mathf.RoundToInt(s * .42f)), front = Mathf.Max(2, Mathf.RoundToInt(s * .58f));
            // A bite seen a little from the side: the top face slides right of the front face by a pixel or two.
            int skew = s >= 11 ? 1 : 0, h = top + front;
            bool Inside(int i, int j) => j < top ? i >= skew - Mathf.RoundToInt(j * skew / (float)top) && i < w + skew - Mathf.RoundToInt(j * skew / (float)top) : i >= 0 && i < w;
            for (int j = -1; j <= h; j++)
            for (int i = -1; i <= w + skew; i++)
                if (!Inside(i, j) && (Inside(i - 1, j) || Inside(i + 1, j) || Inside(i, j - 1) || Inside(i, j + 1)))
                    a.Blend(x0 + i, y0 + j, Out, .9f);

            float coat = C01(l.Coat);
            Color32 up = Toast(l.Up), side = Toast((l.Up + l.Down) * .5f + .05f);
            // Butter mixture tints the crumb yellow and wet-looking until it bakes.
            if (l.Up < .3f)
                up = Mix(up, MixC, coat * .55f * (1 - l.Up / .3f));
            if (l.Up < .3f)
                side = Mix(side, MixC, coat * .45f * (1 - l.Up / .3f));
            float gloss = coat * (1 - C01(l.Set)) * (l.Up > .3f ? .45f : 1);
            for (int j = 0; j < h; j++)
            for (int i = 0; i <= w + skew; i++)
            {
                if (!Inside(i, j))
                    continue;
                bool isTop = j < top;
                int fi = isTop ? i - (skew - Mathf.RoundToInt(j * skew / (float)top)) : i;
                bool edge = isTop ? j == 0 || fi == 0 || fi == w - 1 : fi == 0 || fi == w - 1 || j == h - 1;
                Color32 c = isTop ? up : side;
                // Toasted edges go browner than the middle of each face.
                if (edge && l.Up > .2f)
                    c = isTop ? Toast(l.Up + .3f) : Toast((l.Up + l.Down) * .5f + .35f);
                float light = isTop ? .86f - j * .03f : .44f - (j - top) * .02f;
                if (isTop && j == top - 1)
                    light += .08f;
                if (fi == w - 1)
                    light -= .1f;
                if (Hash(x0 + i + seed, y0 + j) < .1f)
                    light -= .08f;
                if (l.Coat > 1.2f)
                    c = Mix(c, Hex("#c8a050"), .25f);
                int px = x0 + i, py = y0 + j;
                Color32 col = Shade(c, light, px, py);
                if (isTop && gloss > 0 && j == 1 && fi > 0 && fi < w - 2)
                    col = Mix(col, Hex("#fff6d8"), .5f * gloss);
                if (isTop && l.Coat > 0 && Hash(px * 7, py + seed) < .03f + l.Set * .07f)
                    col = Mix(col, SugarC, .85f);
                if (l.Cinnamon > 0 && Hash(px + 31, py * 3 + seed) < (isTop ? .38f : .18f) * l.Cinnamon)
                    col = Mix(col, CinnamonC, .8f);
                a.Blend(px, py, col);
            }
        }

        // ------------------------------------------------------------------ butter pan

        /// <summary>Melted butter mixture in a little pan: yellow fat clearing as it melts, sugar crystals until stirred in, a milky swirl.</summary>
        public static void PanContents(PixelCanvas a, float cx, float cy, float rx, float ry, float melt, float sugar, float milk, float stir, float time)
        {
            Color32 c = Mix(Hex("#f0c440"), Hex("#c88a3a"), C01((melt - 1.2f) / .4f));
            c = Mix(c, MilkC, C01(milk) * .25f);
            c = Mix(c, Hex("#f2e2b0"), C01(sugar / 2f) * C01(stir / 4f) * .3f);
            float k = .35f + .65f * C01(melt);
            for (int y = Mathf.FloorToInt(cy - ry); y <= cy + ry; y++)
            for (int x = Mathf.FloorToInt(cx - rx); x <= cx + rx; x++)
            {
                float e = Sq((x + .5f - cx) / (rx * k)) + Sq((y + .5f - cy) / (ry * k));
                if (e > 1)
                    continue;
                float light = .66f - (y - cy) / ry * .08f + (Mathf.Abs(e - .5f) < .06f && x < cx ? .2f : 0);
                Color32 px = Shade(c, light, x, y);
                // Sugar crystals sit undissolved until it has been stirred a few times.
                if (sugar > 0 && Hash(x * 3, y * 7) < .18f * C01(sugar / 2f) * (1 - C01(stir / 4f)))
                    px = Mix(px, SugarC, .85f);
                // A milky swirl right after the milk goes in.
                if (milk > 0 && stir < 2 && Mathf.Abs(Mathf.Sin(Mathf.Atan2(y - cy, x - cx) * 2 + e * 6 + time)) < .2f)
                    px = Mix(px, MilkC, .5f);
                a.Blend(x, y, px);
            }

            // The pat of butter still unmelted.
            if (melt < 1)
            {
                float s = 1 - C01(melt);
                float bw = 14 * s + 2, bh = 9 * s + 1;
                a.FillRect(cx - bw / 2 - 1, cy - bh / 2 - 1, bw + 2, bh + 2, Out, .9f);
                a.FillRect(cx - bw / 2, cy - bh / 2, bw, bh, Hex("#fbeeb4"));
                a.FillRect(cx - bw / 2, cy - bh / 2, bw, 1, Hex("#fffbe8"));
                a.FillRect(cx - bw / 2, cy + bh / 2 - 2, bw, 2, Hex("#e8c870"));
                a.FillRect(cx + bw / 2 - 1, cy - bh / 2, 1, bh, Hex("#e8c870"));
            }

            if (melt > .4f && melt < 1.2f)
                for (int i = 0; i < 6; i++)
                {
                    float ph = (time * 1.6f + i * .17f) % 1;
                    a.FillRect(Mathf.Round(cx - rx * .5f + Hash(i, 3) * rx), Mathf.Round(cy - ry * .2f + Hash(5, i) * ry * .6f), 1, 1, Hex("#fff4c0"), 1 - ph);
                }
        }

        /// <summary>A little white dish of sugar (<paramref name="left"/> spoonfuls).</summary>
        public static void SugarDish(PixelCanvas a, float cx, float cy, float left)
        {
            a.Ellipse(cx + 2, cy + 3, 13, 5.5f, Rgba(0, 0, 0, .28f));
            a.Ellipse(cx, cy, 14, 6.5f, Out);
            a.Ellipse(cx, cy, 13, 5.5f, Hex("#9aa8b8"));
            a.Ellipse(cx, cy + .5f, 10.5f, 4, Hex("#7a8898"));
            if (left <= 0)
                return;
            float s = .5f + .5f * C01(left / 2f);
            for (int y = -3; y <= 2; y++)
            for (int x = -8; x <= 8; x++)
                if (x * x / (64f * s * s) + y * y / (9f * s * s) <= 1)
                    a.Blend((int)cx + x, (int)cy + y, Hash(x + 20, y + 20) < .3f ? Hex("#ffffff") : y > 0 ? Hex("#d8d4cc") : Hex("#f2eee6"));
        }

        // ------------------------------------------------------------------ air fryer

        private static readonly string[] Digits =
        {
            "111101101101111", "010110010010111", "111001111100111", "111001111001111", "101101111001001",
            "111100111001111", "111100111101111", "111001001001001", "111101111101111", "111101111001111"
        };

        /// <summary>A number in a tiny 3×5 seven-segment style.</summary>
        public static void Number(PixelCanvas a, float x, float y, int n, Color32 c)
        {
            string s = n.ToString();
            for (int k = 0; k < s.Length; k++)
            {
                string d = Digits[s[k] - '0'];
                for (int j = 0; j < 5; j++)
                for (int i = 0; i < 3; i++)
                    if (d[j * 3 + i] == '1')
                        a.FillRect(Mathf.Round(x) + k * 4 + i, Mathf.Round(y) + j, 1, 1, c);
            }
        }

        public const float FryX = 160, FryY = 100;

        /// <summary>
        /// The air fryer from the front: a black body, the panel with the temperature read-out and a dial on top,
        /// the drawer with its handle and a window. <paramref name="window"/> draws what is inside (the basket seen
        /// through the glass, origin at the window centre); <paramref name="heat"/> 0-1 lights the inside orange.
        /// </summary>
        public static void Fryer(PixelCanvas a, int temp, bool on, float heat, float time, Action<PixelCanvas, float, float> window = null)
        {
            const float w = 112, h = 128;
            float x0 = FryX - w / 2, y0 = FryY - h / 2 + 4;
            a.Ellipse(FryX + 6, y0 + h + 2, w * .55f, 6, Rgba(0, 0, 0, .35f));
            for (int y = (int)y0; y < y0 + h; y++)
            for (int x = (int)x0; x < x0 + w; x++)
            {
                // Rounded corners.
                float dx = Mathf.Max(0, Mathf.Max(x0 + 10 - x, x - (x0 + w - 11))), dy = Mathf.Max(0, Mathf.Max(y0 + 10 - y, y - (y0 + h - 11)));
                float d = dx * dx + dy * dy;
                if (d > 100)
                    continue;
                if (d > 72)
                {
                    a.Blend(x, y, Out);
                    continue;
                }

                float u = (x - x0) / w, v = (y - y0) / h;
                float light = .52f - u * .3f + (u < .1f ? .12f : 0);
                // The drawer is a separate panel below a seam.
                bool seam = Mathf.Abs(y - (y0 + 44)) < 1;
                if (seam)
                    light = .1f;
                a.Blend(x, y, Sh(KitchenArt.Iron, light + (v > .35f ? .06f : 0), x, y));
            }

            // Panel: a dark display with the temperature, a dial to its right.
            a.FillRect(FryX - 34, y0 + 12, 36, 15, Out);
            a.FillRect(FryX - 33, y0 + 13, 34, 13, Hex("#121418"));
            Number(a, FryX - 28, y0 + 17, temp, on ? Hex("#ff8a3a") : Hex("#6a4a3a"));
            a.FillRect(FryX - 14 + temp.ToString().Length * 4, y0 + 17, 1, 1, on ? Hex("#ff8a3a") : Hex("#6a4a3a"));
            a.Ellipse(FryX + 24, y0 + 20, 9, 9, Out);
            a.Ellipse(FryX + 24, y0 + 20, 8, 8, KitchenArt.Steel[2]);
            a.Ellipse(FryX + 23, y0 + 19, 6, 6, KitchenArt.Steel[3]);
            float ang = Mathf.PI * (.75f + C01((temp - 80) / 120f) * 1.5f);
            for (int k = 0; k < 6; k++)
                a.FillRect(Mathf.Round(FryX + 24 + Mathf.Cos(ang) * k), Mathf.Round(y0 + 20 + Mathf.Sin(ang) * k), 1, 1, Out);
            if (on)
                a.FillRect(FryX + 38, y0 + 18, 3, 3, Hex("#ff6a2a"));

            // The drawer window.
            float wx = FryX - 36, wy = y0 + 54, ww = 72, wh = 40;
            a.FillRect(wx - 2, wy - 2, ww + 4, wh + 4, Out);
            for (int y = (int)wy; y < wy + wh; y++)
            for (int x = (int)wx; x < wx + ww; x++)
            {
                float u = (x - wx) / ww, v = (y - wy) / wh;
                Color32 c = Mix(Hex("#141012"), Hex("#ff8a3a"), C01(heat) * (.32f - Mathf.Abs(u - .5f) * .3f - v * .1f));
                a.Blend(x, y, c);
            }

            window?.Invoke(a, wx + ww / 2, wy + wh / 2);
            // Glass reflections over the contents.
            for (int i = 0; i < 14; i++)
                a.FillRect(wx + 6 + i, wy + 3 + i, 1, 1, Hex("#ffffff"), .22f);
            a.FillRect(wx, wy, ww, 1, Hex("#ffffff"), .1f);
            // Handle.
            a.FillRect(FryX - 22, y0 + h - 22, 44, 9, Out);
            a.FillRect(FryX - 21, y0 + h - 21, 42, 7, Sh(KitchenArt.Iron, .7f, 0, 0));
            a.FillRect(FryX - 21, y0 + h - 21, 42, 1, Sh(KitchenArt.Iron, .95f, 0, 0));
        }

        /// <summary>
        /// The basket seen from above: a dark non-stick square with a mesh floor and a handle to the front.
        /// <paramref name="inside"/> draws what is in it.
        /// </summary>
        public static void Basket(PixelCanvas a, float cx, float cy, float w, float h, Action<PixelCanvas> inside = null)
        {
            float x0 = Mathf.Round(cx - w / 2), y0 = Mathf.Round(cy - h / 2);
            a.Ellipse(cx + 4, cy + h / 2 + 4, w * .5f, 5, Rgba(0, 0, 0, .3f));
            // Handle.
            a.FillRect(cx - 7, y0 + h, 14, 16, Out);
            a.FillRect(cx - 6, y0 + h, 12, 15, Sh(KitchenArt.Iron, .6f, 0, 0));
            a.FillRect(x0 - 1, y0 - 1, w + 2, h + 2, Out);
            for (int y = 0; y < h; y++)
            for (int x = 0; x < w; x++)
            {
                bool rim = x < 3 || y < 3 || x >= w - 3 || y >= h - 3;
                float light = rim ? (y < 3 ? .7f : .45f) : .22f;
                if (!rim && (x % 4 == 0 && y % 4 == 0))
                    light = .5f;
                a.Blend((int)x0 + x, (int)y0 + y, Sh(KitchenArt.Iron, light, x, y));
            }

            inside?.Invoke(a);
        }

        /// <summary>A wire cooling rack over a tray.</summary>
        public static void Rack(PixelCanvas a, float cx, float cy, float w, float h)
        {
            float x0 = Mathf.Round(cx - w / 2), y0 = Mathf.Round(cy - h / 2);
            a.Ellipse(cx + 4, cy + h / 2 + 4, w * .52f, 5, Rgba(0, 0, 0, .3f));
            a.FillRect(x0 - 3, y0 - 3, w + 6, h + 6, Out);
            a.FillRect(x0 - 2, y0 - 2, w + 4, h + 4, Sh(KitchenArt.Steel, .55f, 0, 0));
            a.FillRect(x0, y0, w, h, Sh(KitchenArt.Steel, .35f, 0, 0));
            for (int x = (int)x0 + 3; x < x0 + w; x += 6)
                a.FillRect(x, y0, 1, h, KitchenArt.Steel[4]);
            for (int y = (int)y0 + 4; y < y0 + h; y += 10)
                a.FillRect(x0, y, w, 1, KitchenArt.Steel[3]);
        }
    }
}
