using UnityEngine;
using static FantasyClinaryArk.Px;

namespace FantasyClinaryArk
{
    /// <summary>
    /// B06 연어 오차즈케 drawn like the rest of the kitchen: water coming to the boil, green-tea bags, curls of
    /// 가쓰오부시 and a sheet of 다시마 steeping into a pale gold-green broth, the salted salmon block and its four
    /// seared faces, 쪽파 with only the green part cut into rings, the deep bowl of rice with the broth poured round
    /// the edge, and 파김치 on the side.
    /// </summary>
    internal static class OchazukeArt
    {
        private static readonly Color32 Out = KitchenArt.Out;
        public static readonly Color32 Water = Hex("#cfe2e6"), Broth = Hex("#c8b460"), SalmonC = Hex("#f2844e"), FatC = Hex("#ffd8c0"), ScallionC = Hex("#4f9a32"),
            BulbC = Hex("#eef2dc"), KombuC = Hex("#2e3822"), BonitoC = Hex("#d8a088"), RiceC = Hex("#f6f2e6"), Glaze = Hex("#2c3a52");

        public static Color32 Shade(Color32 c, float light, int x, int y) => DongpoArt.Shade(c, light, x, y);

        /// <summary>The broth's colour as it steeps (0 water → 1 thirty minutes) and darkens a little with 혼다시.</summary>
        public static Color32 BrothColor(float steep, float dashi = 0) =>
            Mix(Mix(Water, Broth, Mathf.Clamp01(steep)), Hex("#b89040"), Mathf.Clamp01(dashi) * .3f);

        // ------------------------------------------------------------------ in the pot

        /// <summary>
        /// A green-tea bag: a pale mesh pouch with a crimped seam along the top and tea leaves showing through, the
        /// string running off to a paper tag. It goes tan as it steeps.
        /// </summary>
        public static void TeaBag(PixelCanvas a, float x, float y, int seed, float soak)
        {
            x = Mathf.Round(x);
            y = Mathf.Round(y);
            const int w = 13, h = 14;
            int x0 = (int)x - w / 2, y0 = (int)y - h / 2;
            a.FillRect(x0 + 2, y0 + h, w - 1, 2, Rgba(0, 0, 0, .2f));
            a.FillRect(x0 - 1, y0 - 1, w + 2, h + 2, Out);
            Color32 mesh = Mix(Hex("#f4eedc"), Hex("#c8b070"), soak * .7f), leaf = Mix(Hex("#5a7030"), Hex("#4a4a22"), soak * .5f);
            for (int j = 0; j < h; j++)
            for (int i = 0; i < w; i++)
            {
                Color32 c = mesh;
                float light = .78f - j / (float)h * .14f - (i == w - 1 ? .12f : 0) + (i == 0 ? .1f : 0);
                if (j < 3)
                {
                    // The crimped top seam.
                    c = Mix(mesh, Hex("#ffffff"), .3f);
                    light = j == 1 && i % 2 == 0 ? .6f : .86f;
                }
                else if (Vn(i / 2.2f + seed * 3, j / 2.2f) < .5f - j / (float)h * .12f || Hash(i + seed * 7, j) < .12f)
                {
                    // The leaves inside show through the mesh, heavier towards the bottom of the bag.
                    c = Mix(mesh, leaf, .62f);
                }

                a.Blend(x0 + i, y0 + j, Shade(c, light, x0 + i, y0 + j));
            }

            // The string running off to the tag.
            for (int k = 0; k < 16; k++)
                a.Blend((int)x + k, Mathf.RoundToInt(y0 - k * .55f), Hex("#f4f0e4"));
            int tx = (int)x + 15, ty = y0 - 16;
            a.FillRect(tx - 1, ty - 1, 9, 11, Out);
            a.FillRect(tx, ty, 7, 9, Hex("#f4f0e4"));
            a.FillRect(tx, ty + 3, 7, 3, Hex(seed % 2 == 0 ? "#5a9a38" : "#7ab048"));
            a.FillRect(tx, ty, 7, 1, Hex("#ffffff"));
        }

        /// <summary>A sheet of dried 다시마: dark olive with a brownish cast, soft wavy edges, a white bloom in patches.</summary>
        public static void Kombu(PixelCanvas a, float cx, float cy, float w, float h, float soak)
        {
            for (int y = Mathf.FloorToInt(cy - h); y <= cy + h; y++)
            for (int x = Mathf.FloorToInt(cx - w / 2 - 1); x <= cx + w / 2 + 1; x++)
            {
                float u = (x + .5f - cx) / (w / 2);
                float half = h / 2 * (1 + .14f * Mathf.Sin(x * .45f + cx)) * Mathf.Sqrt(Mathf.Clamp01(1 - Mathf.Pow(Mathf.Abs(u), 6)));
                float v = (y + .5f - cy - Mathf.Sin(x * .18f) * 1.2f) / Mathf.Max(.5f, half);
                if (Mathf.Abs(u) > 1 || Mathf.Abs(v) > 1)
                {
                    if (Mathf.Abs(u) <= 1.06f && Mathf.Abs(v) <= 1 + 1.2f / Mathf.Max(1, half))
                        a.Blend(x, y, Out, .8f);
                    continue;
                }

                Color32 c = Mix(KombuC, Hex("#3e3826"), Vn(x / 6f, y / 3f));
                c = Mix(c, Hex("#4e6a34"), soak * .45f);
                float light = .5f - v * .12f;
                // Long ridges down the sheet, and a light lip along the top edge.
                if (Mathf.Sin(y * 1.1f + x * .08f) > .85f)
                    light += .1f;
                if (v < -.75f)
                    light += .14f;
                // The white bloom of the dried sheet; it washes off as it soaks.
                float bloom = Vn(x / 4f + 11, y / 2.5f);
                if (bloom > .64f - (1 - soak) * .0f && soak < .9f)
                    c = Mix(c, Hex("#d8d8c4"), (bloom - .6f) * 2.2f * (1 - soak));
                a.Blend(x, y, Shade(c, light, x, y));
            }
        }

        /// <summary>A loose handful of 가쓰오부시: thin rosy-tan curls, lighter on their rims. They go limp and darker as they steep.</summary>
        public static void Bonito(PixelCanvas a, float cx, float cy, float rx, float ry, int n, float soak, int seed)
        {
            for (int i = 0; i < n; i++)
            {
                float ang = Hash(i, seed) * Mathf.PI * 2, d = Mathf.Sqrt(Hash(seed, i));
                int px = Mathf.RoundToInt(cx + Mathf.Cos(ang) * d * rx), py = Mathf.RoundToInt(cy + Mathf.Sin(ang) * d * ry);
                Color32 c = Mix(Mix(BonitoC, Hex("#f4d0b8"), Hash(i, 3)), Hex("#8a5a3a"), soak * .5f);
                bool flip = Hash(i, 9) < .5f;
                int len = 3 + (int)(Hash(5, i) * 2);
                // A curl: a light rim on top, a darker underside showing where it rolls.
                for (int k = 0; k < len; k++)
                {
                    int qx = px + (flip ? -k : k), qy = py + (k == len - 1 ? 1 : 0) - (k == 1 && soak < .5f ? 1 : 0);
                    a.Blend(qx, qy + 1, Shade(c, .45f, qx, qy + 1), .9f);
                    a.Blend(qx, qy, Shade(c, k == 0 ? .92f : .76f, qx, qy));
                }

                a.Blend(px + (flip ? 1 : -1), py + 1, Out, .35f);
            }
        }

        // ------------------------------------------------------------------ salmon

        /// <summary>
        /// The salmon block seen from above at a slant, with softly rounded corners: an orange top crossed by the pale
        /// chevrons of fat, the deeper front face below it. <paramref name="searTop"/> and <paramref name="searFront"/>
        /// hold how browned each face is (golden → deep brown, charring past 1.25), and the fat lines still show as
        /// caramel streaks through the crust. <paramref name="salt"/> scatters salt crystals on the top face.
        /// </summary>
        public static void Salmon(PixelCanvas a, float cx, float cy, float w, float d, float h, float searTop, float searFront, float salt, int seed)
        {
            int W = Mathf.RoundToInt(w), D = Mathf.Max(2, Mathf.RoundToInt(d)), H = Mathf.Max(2, Mathf.RoundToInt(h)), T = D + H;
            int x0 = Mathf.RoundToInt(cx - w / 2), y0 = Mathf.RoundToInt(cy - (d + h) / 2);
            float r = Mathf.Min(4, Mathf.Min(W, T) / 4f);
            a.Ellipse(cx + 3, y0 + T, w * .5f, 3, Rgba(0, 0, 0, .28f));
            for (int y = -1; y <= T; y++)
            for (int x = -1; x <= W; x++)
            {
                if (!Inside(x, y, W, T, r))
                {
                    if (Inside(x - 1, y, W, T, r) || Inside(x + 1, y, W, T, r) || Inside(x, y - 1, W, T, r) || Inside(x, y + 1, W, T, r))
                        a.Blend(x0 + x, y0 + y, Out, .9f);
                    continue;
                }

                bool top = y < D;
                float sear = top ? searTop : searFront;
                // The fat runs in chevrons across the top and in near-upright streaks down the front.
                float stripe = top ? (x * .9f + Mathf.Abs(y - D * .5f) * 1.7f) / 7f + seed * .37f : (x + (y - D) * .35f) / 7f + seed * .37f;
                bool fat = stripe - Mathf.Floor(stripe) < .15f;
                Color32 c = top ? Mix(SalmonC, Hex("#ff9e6a"), Mathf.Clamp01(1 - Mathf.Abs(x - W / 2f) / (W / 2f)) * .4f) : Mix(SalmonC, Hex("#d0603a"), .35f);
                if (fat)
                    c = Mix(c, FatC, .75f);
                float light = top ? .74f - y / (float)D * .08f : .5f - (y - D) / (float)H * .12f;
                if (sear > 0)
                {
                    // A crust that goes golden, then deep brown, patchy and darker at the edges.
                    float edge = top ? Mathf.Clamp01(Mathf.Min(Mathf.Min(x, W - 1 - x), Mathf.Min(y, D - 1 - y)) / 5f) : .6f;
                    float s = Mathf.Clamp01(sear * .82f + (1 - edge) * .12f * Mathf.Min(1, sear * 2) + (Vn(x / 3f + seed * 5, y / 2f) - .5f) * .3f * Mathf.Min(1, sear * 2) + Mathf.Max(0, sear - 1.1f) * .8f);
                    // Golden, then a rich orange-brown at 바짝; only past it does it go dark.
                    Color32 crust = s < .5f ? Mix(c, Hex("#e08a48"), s / .5f) : s < .9f ? Mix(Hex("#e08a48"), Hex("#b8602a"), (s - .5f) / .4f)
                        : Mix(Hex("#b8602a"), Hex("#6a3414"), (s - .9f) / .1f);
                    if (fat)
                        crust = Mix(crust, Hex("#f8d8a8"), .55f * (1 - Mathf.Clamp01(sear - 1.1f)));
                    c = crust;
                    if (sear > 1.25f && Vn(x / 2f + seed, y / 2f + 3) < (sear - 1.25f) * 1.6f)
                        c = Hex("#2a1a10");
                    // The oil glistens on the crust.
                    if (top && Hash(x * 5 + seed, y * 3) < .025f * Mathf.Min(1, sear))
                        c = Mix(c, Hex("#fff0c8"), .7f);
                }

                if (top && y == 0)
                    light += .12f;
                if (y == D)
                    light -= .14f;
                a.Blend(x0 + x, y0 + y, Shade(c, light, x0 + x, y0 + y));
                if (top && salt > 0)
                {
                    // Salt crystals: single bright grains, some catching the light as a pair.
                    float g = Hash(x * 7 + seed, y * 11);
                    if (g < salt * .05f)
                    {
                        a.Blend(x0 + x, y0 + y, Hex("#ffffff"));
                        if (g < salt * .015f)
                            a.Blend(x0 + x + 1, y0 + y, Hex("#e8eef4"));
                    }
                }
            }
        }

        private static bool Inside(int x, int y, int w, int t, float r)
        {
            if (x < 0 || y < 0 || x >= w || y >= t)
                return false;
            float dx = Mathf.Max(0, Mathf.Max(r - (x + .5f), x + .5f - (w - r))), dy = Mathf.Max(0, Mathf.Max(r - (y + .5f), y + .5f - (t - r)));
            return dx * dx + dy * dy <= r * r;
        }

        public static PixelSprite OliveOil => oil ??= Make(16, 46, (x, y) =>
        {
            float half = y < 6 ? 2.5f : y < 14 ? Mathf.Lerp(2.5f, 7, (y - 6) / 8f) : 7;
            if (Mathf.Abs(x - 7.5f) > half)
                return None;
            if (y < 4)
                return Hex("#2a2a30");
            Color32 c = Shade(Hex("#a8a030"), .6f - (x - 7.5f) / 8 * .2f, x, y);
            if (y > 22 && y < 34)
                c = Hex(y == 23 || y == 33 ? "#4a5a2a" : "#e8e0c0");
            if (y > 26 && y < 30 && x > 4 && x < 11)
                c = Hex("#6a8a3a");
            if (x == 4)
                c = Mix(c, Hex("#ffffff"), .45f);
            return c;
        }, Out);

        private static PixelSprite oil, dashi;

        /// <summary>A small jar of 혼다시 granules.</summary>
        public static PixelSprite Dashi => dashi ??= Make(18, 22, (x, y) =>
        {
            if (y < 5)
                return x > 0 && x < 17 ? Sh(Ramp("#8a2a1a", "#b83a24", "#d85a3a"), y < 2 ? .8f : .5f, x, y) : None;
            if (x < 1 || x > 16)
                return None;
            Color32 c = Shade(Hex("#e8c890"), .7f - (x - 8) / 9f * .2f, x, y);
            if (Hash(x, y) < .25f)
                c = Hex("#c89a58");
            if (x == 3)
                c = Mix(c, Hex("#ffffff"), .45f);
            return c;
        }, Out);

        // ------------------------------------------------------------------ scallion

        /// <summary>
        /// Three 쪽파 lying across the board, green tops to the left and white bulbs to the right from
        /// <paramref name="split"/>; everything left of <paramref name="from"/> px is cut away.
        /// </summary>
        public static void Scallions(PixelCanvas a, float x0, float x1, float cy, float split, float from)
        {
            for (int s = 0; s < 3; s++)
            {
                float y0 = cy - 8 + s * 7;
                float start = x0 + from + (s == 1 ? 0 : s * 1.5f), end = x1 + (s - 1) * 6;
                if (end - start < 1)
                    continue;
                for (int x = Mathf.FloorToInt(start) - 1; x <= end + 1; x++)
                {
                    bool white = x >= x0 + split + (s - 1) * 3;
                    int th = white ? 5 : 4;
                    int yy = Mathf.RoundToInt(y0 - (white ? .5f : 0));
                    if (x < start || x > end)
                    {
                        a.FillRect(x, yy - 1, 1, th + 2, Out, .8f);
                        continue;
                    }

                    a.Blend(x, yy - 1, Out, .85f);
                    a.Blend(x, yy + th, Out, .85f);
                    a.Blend(x + 2, yy + th + 1, Rgba(0, 0, 0, .2f));
                    for (int j = 0; j < th; j++)
                    {
                        float light = j == 0 ? .9f : j == 1 ? .74f : j == th - 1 ? .42f : .6f;
                        // The fresh cut end shows pale and hollow.
                        if (x < start + 1.5f)
                            light = j == 0 || j == th - 1 ? .7f : .98f;
                        Color32 c = white ? BulbC : ScallionC;
                        // A pale green band where the green runs into the white.
                        if (!white && x > x0 + split + (s - 1) * 3 - 8)
                            c = Mix(ScallionC, BulbC, Mathf.Clamp01((x - (x0 + split + (s - 1) * 3 - 8)) / 8f) * .7f);
                        a.Blend(x, yy + j, Shade(c, light, x, yy + j));
                    }
                }

                // Roots at the end.
                for (int k = 0; k < 5; k++)
                {
                    a.FillRect(end + 2 + k, y0 + k - 1, 1, 1, Hex("#d8d0b0"));
                    a.FillRect(end + 2 + k, y0 + 3 - k * .5f, 1, 1, Hex("#c8c0a0"));
                }
            }
        }

        /// <summary>One ring of green scallion: a little hollow circle, pale in the middle.</summary>
        public static void Ring(PixelCanvas a, float x, float y, int seed)
        {
            int px = Mathf.RoundToInt(x), py = Mathf.RoundToInt(y);
            bool paler = Hash(seed, 9) < .3f;
            Color32 g = paler ? Mix(ScallionC, BulbC, .35f) : ScallionC;
            a.Blend(px + 1, py + 2, Out, .35f);
            a.Blend(px, py + 2, Out, .2f);
            a.Blend(px + 1, py - 1, Shade(g, .85f, px + 1, py - 1));
            a.Blend(px, py, Shade(g, .75f, px, py));
            a.Blend(px + 2, py, Shade(g, .55f, px + 2, py));
            a.Blend(px + 1, py + 1, Shade(g, .45f, px + 1, py + 1));
            a.Blend(px + 1, py, Hex("#dcefb8"));
        }

        /// <summary>A heap of rings, denser and higher in the middle.</summary>
        public static void RingPile(PixelCanvas a, float cx, float cy, float rx, float ry, int n, int seed = 0)
        {
            for (int i = 0; i < n; i++)
            {
                float ang = Hash(i, 41 + seed) * Mathf.PI * 2, d = Hash(43 + seed, i);
                float lift = (1 - d) * ry * .6f;
                Ring(a, cx + Mathf.Cos(ang) * d * rx - 1, cy + Mathf.Sin(ang) * d * ry - lift, i + seed);
            }
        }

        // ------------------------------------------------------------------ the bowl

        /// <summary>
        /// The deep 오차즈케 bowl (dark indigo glaze, pale glazed inside, a foot ring) with rice (<paramref name="rice"/> 0-1)
        /// heaped in the middle, the broth to <paramref name="broth"/> (0-1) coming up round it, and an action for what
        /// sits on top.
        /// </summary>
        public static void Bowl(PixelCanvas a, float cx, float cy, float rx, float ry, float depth, float rice, float broth, Color32 brothCol, float time,
            System.Action<PixelCanvas> top = null)
        {
            a.Ellipse(cx + 4, cy + depth + 2, rx * .7f, ry * .4f, Rgba(0, 0, 0, .34f));
            // The foot ring.
            a.FillRect(cx - rx * .36f - 1, cy + depth - 3, rx * .72f + 2, 6, Out);
            for (int x = Mathf.RoundToInt(cx - rx * .36f); x < cx + rx * .36f; x++)
                a.FillRect(x, cy + depth - 2, 1, 4, Shade(Hex("#c8b8a0"), .55f - (x - cx) / rx * .3f, x, 0));
            float irx = rx - 3, iry = ry - 2.5f;
            for (int y = Mathf.FloorToInt(cy - ry - 1); y <= cy + ry + depth + 1; y++)
            for (int x = Mathf.FloorToInt(cx - rx - 1); x <= cx + rx + 1; x++)
            {
                float nx = (x + .5f - cx) / rx;
                float er = nx * nx + Sq((y + .5f - cy) / ry);
                // The body swells a little below the rim before rounding in to the foot.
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
                    // The pale glazed inside, in shadow at the back wall.
                    c = Shade(Hex("#ece6d8"), .5f + (y - cy) / iry * .2f, x, y);
                else if (er <= 1)
                    c = Shade(Hex("#f2ecdc"), .9f - nx * .16f, x, y);
                else
                {
                    // Outside: the indigo glaze, a pale run under the rim, a highlight down the left.
                    float drip = Hash(Mathf.FloorToInt(x / 3f), 7) * 5 + 2;
                    bool pale = y < cy + drip && y > cy;
                    float down = (y - cy) / (depth + ry);
                    c = pale ? Shade(Hex("#a8b4c8"), .62f - nx * .2f, x, y)
                        : Shade(Glaze, .58f - nx * .28f - down * .1f + (Mathf.Abs(nx + .55f) < .05f ? .3f : 0), x, y);
                }

                a.Blend(x, y, c);
            }

            float lv = Mathf.Clamp01(broth), rv = Mathf.Clamp01(rice);
            float rr = irx * (.4f + .18f * rv), rry = iry * (.42f + .2f * rv);
            float rcy = cy + 2;
            // The broth first, so the rice rises out of it.
            if (lv > 0)
            {
                float br = irx * (.8f + .2f * lv), bry = iry * (.8f + .2f * lv);
                float bcy = cy + 1 + (1 - lv) * 2;
                for (int y = Mathf.FloorToInt(bcy - bry); y <= bcy + bry; y++)
                for (int x = Mathf.FloorToInt(cx - br); x <= cx + br; x++)
                {
                    float e = Sq((x + .5f - cx) / br) + Sq((y + .5f - bcy) / bry);
                    if (e > 1)
                        continue;
                    Color32 c = Shade(brothCol, .64f - (y - bcy) / bry * .06f - (e > .82f ? .08f : 0), x, y);
                    // The light catches the far side of the surface, and a few drops of oil float on it.
                    if (y < bcy && Mathf.Abs(e - .7f) < .05f && x < cx)
                        c = Mix(c, Hex("#fff8e0"), .45f);
                    if (Hash(x / 2 + 31, y) < .012f)
                        c = Mix(c, Hex("#f8e8a0"), .6f);
                    a.Blend(x, y, c, .9f);
                }
            }

            if (rv > 0)
            {
                // A dome of rice: grains in staggered rows, lit from the upper left, wet and darker where the broth laps.
                for (int y = Mathf.FloorToInt(rcy - rry * 1.7f); y <= rcy + rry; y++)
                for (int x = Mathf.FloorToInt(cx - rr); x <= cx + rr; x++)
                {
                    float dx = (x + .5f - cx) / rr, dy = (y + .5f - rcy) / (y < rcy ? rry * 1.7f : rry);
                    float e = dx * dx + dy * dy;
                    if (e > 1 + (Hash(x, y) - .5f) * .12f)
                        continue;
                    int row = y >> 1, col = (x + (row & 1) * 2) / 3;
                    bool gap = (x + (row & 1) * 2) % 3 == 2 || (y & 1) == 1 && Hash(col, row) < .5f;
                    float light = .84f - dx * .08f - dy * .1f - (gap ? .14f : 0) + Hash(col, row * 3) * .06f;
                    Color32 c = RiceC;
                    if (lv > 0 && e > .72f && y > rcy)
                        c = Mix(c, brothCol, .35f);
                    a.Blend(x, y, Shade(c, light, x, y));
                }
            }

            top?.Invoke(a);
        }

        /// <summary>
        /// 파김치 on a little dish: a folded bundle of whole 쪽파 coated in red chili paste, the green showing through,
        /// the pale bulbs at one end, sesame on top.
        /// </summary>
        public static void Pakimchi(PixelCanvas a, float cx, float cy)
        {
            EggplantArt.Plate(a, cx, cy, 26, 12);
            const int stalks = 4;
            for (int s = 0; s < stalks; s++)
            {
                // Each stalk lies across the dish with a gentle bow: the pale bulb at the left, the leaf tapering off right.
                float ya = cy - 5 + s * 3.2f, yb = cy - 8 + s * 3.4f;
                for (float t = 0; t <= 1; t += .01f)
                {
                    float px = cx - 19 + t * 37, py = Mathf.Lerp(ya, yb, t) - Mathf.Sin(t * Mathf.PI) * 2 + (s % 2) * Mathf.Sin(t * 9) * .4f;
                    int ix = Mathf.RoundToInt(px), iy = Mathf.RoundToInt(py);
                    bool bulb = t < .13f, tip = t > .86f;
                    int th = bulb ? 3 : tip ? 1 : 2;
                    float n = Vn(t * 9 + s * 4, s * 2.3f);
                    Color32 c = bulb ? Mix(Hex("#f0d4c0"), Hex("#c83a22"), .35f + n * .4f)
                        : n < .36f || tip ? Hex("#3e7026") : Mix(Hex("#c0321a"), Hex("#8a2412"), Hash(ix, s) * .5f);
                    a.Blend(ix, iy - 1, Out, .8f);
                    a.Blend(ix, iy + th, Out, .8f);
                    a.Blend(ix + 1, iy + th + 1, Rgba(0, 0, 0, .25f));
                    for (int k = 0; k < th; k++)
                        a.Blend(ix, iy + k, Shade(c, k == 0 ? .82f : k == th - 1 ? .45f : .62f, ix, iy + k));
                    // Flecks of chili and a wet shine on the paste.
                    if (!bulb && !tip && Hash(ix * 3 + s, iy) < .07f)
                        a.Blend(ix, iy, Hex("#ff9070"));
                }
            }

            for (int i = 0; i < 9; i++)
                a.FillRect(Mathf.Round(cx - 12 + Hash(i, 3) * 22), Mathf.Round(cy - 5 + Hash(5, i) * 9), 1, 1, Hex("#f4ecd0"));
        }
    }
}
