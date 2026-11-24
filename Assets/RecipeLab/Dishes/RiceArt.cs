using System;
using UnityEngine;
using static FantasyClinaryArk.Px;

namespace FantasyClinaryArk
{
    /// <summary>
    /// What the 심야식당 rice dishes (C03 고양이 맘마, C06 낫토밥, C07 구운 김과 흰쌀밥, C19 오차즈케) share: the rice cooker's
    /// inner pot with its steaming rice, the paddle that scoops it, and a 밥공기 in one of four glazes with the rice
    /// heaped inside (and, for 오차즈케, the tea poured round it).
    /// </summary>
    internal static class RbArt
    {
        public enum Glaze { Ruri, White, Celadon, Kohiki }

        public static readonly Color32 RiceC = Hex("#f8f4ea");
        public static readonly Vector2 PotAt = new Vector2(262, 96);

        /// <summary>How much one scoop of the paddle holds (원문에 없어 정한 값).</summary>
        public const float ScoopG = 60;

        /// <summary>The scooping phase: each tap lifts one paddle of rice (약 60g) from the pot into the bowl.</summary>
        public static Phase Scoop(Action<float> set, int lo, int hi, string zone) => new Phase
        {
            Key = "rice", Label = "주걱으로 밥 푸기", Max = hi + 3, Lo = lo, Hi = hi, Zone = zone, Sound = Sfx.Plop, Act = .55f,
            Set = set, Text = v => $"{v:0}번 · 약 {v * ScoopG:0}g" + (v < lo ? " · 모자라요" : v > hi ? " · 너무 많아요" : ""),
            Note = v => v < lo ? "밥이 모자라 한 공기가 안 돼요" : "밥을 너무 많이 담아 위에 올릴 자리가 없어요"
        };

        private static Color32 Outside(Glaze g) => g switch
        {
            Glaze.Ruri => Hex("#283c70"),
            Glaze.White => Hex("#eeeae2"),
            Glaze.Celadon => Hex("#7ea48a"),
            _ => Hex("#e0d4bc")
        };

        private static Color32 InsideC(Glaze g) => g switch
        {
            Glaze.Ruri => Hex("#dcd8d0"),
            Glaze.White => Hex("#f0ece4"),
            Glaze.Celadon => Hex("#bcd2b8"),
            _ => Hex("#e8dcc6")
        };

        /// <summary>
        /// A 밥공기 seen from above and in front: the glazed body swelling under the rim down to a foot ring, a
        /// lighter inside. ruri (cobalt) thins to a paler blue at the rim, white an indigo band, celadon a crackle, kohiki brown
        /// specks. <paramref name="rice"/> (1 = 한 공기) heaps the rice in it, <paramref name="tea"/> (0-1) brings tea
        /// up round the rice, and <paramref name="top"/> draws what sits on top.
        /// </summary>
        public static void Chawan(PixelCanvas a, float cx, float cy, float rx, float ry, float depth, Glaze g, float rice, float tea = 0,
            Color32 teaCol = default, Action<PixelCanvas> top = null)
        {
            Color32 outC = Outside(g), inC = InsideC(g);
            a.Ellipse(cx + 4, cy + depth + 2, rx * .7f, ry * .4f, Rgba(0, 0, 0, .34f));
            a.FillRect(cx - rx * .36f - 1, cy + depth - 3, rx * .72f + 2, 6, KitchenArt.Out);
            for (int x = Mathf.RoundToInt(cx - rx * .36f); x < cx + rx * .36f; x++)
                a.FillRect(x, cy + depth - 2, 1, 4, DongpoArt.Shade(Hex("#c8b8a0"), .55f - (x - cx) / rx * .3f, x, 0));
            float irx = rx - 3, iry = ry - 2.5f, belly = ry + depth;
            for (int y = Mathf.FloorToInt(cy - ry - 1); y <= cy + belly + 1; y++)
            for (int x = Mathf.FloorToInt(cx - rx - 1); x <= cx + rx + 1; x++)
            {
                float nx = (x + .5f - cx) / rx;
                float er = nx * nx + Sq((y + .5f - cy) / ry);
                bool body = er <= 1 || y + .5f >= cy && nx * nx + Sq((y + .5f - cy) / belly) <= 1;
                if (!body)
                {
                    float ox = (x + .5f - cx) / (rx + 1);
                    if (ox * ox + Sq((y + .5f - cy) / (ry + 1)) <= 1 || y + .5f >= cy && ox * ox + Sq((y + .5f - cy) / (belly + 1)) <= 1)
                        a.Blend(x, y, KitchenArt.Out);
                    continue;
                }

                float ei = Sq((x + .5f - cx) / irx) + Sq((y + .5f - cy - .5f) / iry);
                Color32 c;
                if (ei <= 1)
                    c = DongpoArt.Shade(inC, .5f + (y - cy) / iry * .2f, x, y);
                else if (er <= 1)
                    c = DongpoArt.Shade(Mix(inC, Hex("#ffffff"), .2f), .9f - nx * .16f, x, y);
                else
                {
                    float down = (y - cy) / belly;
                    float light = .62f - nx * .28f - down * .12f + (Mathf.Abs(nx + .55f) < .05f && down > .08f && down < .5f ? .3f : 0);
                    c = outC;
                    switch (g)
                    {
                        case Glaze.Ruri:
                            // The cobalt glaze thins to a paler blue just under the rim, unevenly.
                            if (y > cy && y < cy + Hash(Mathf.FloorToInt(x / 3f), 7) * 3 + 2)
                                c = Hex("#5a78b0");
                            break;
                        case Glaze.White:
                            if (Mathf.Abs(down - .2f) < .035f || Mathf.Abs(down - .27f) < .018f)
                                c = Hex("#2c4a7a");
                            break;
                        case Glaze.Celadon:
                            if (Mathf.Abs(Mathf.Sin(x * .7f + y * 1.3f) * Mathf.Sin(x * .23f - y * .9f)) < .03f)
                                c = Mix(outC, Hex("#3a5a44"), .6f);
                            break;
                        default:
                            if (Hash(x * 3, y * 5) < .06f)
                                c = Hex("#8a6a4a");
                            break;
                    }

                    c = DongpoArt.Shade(c, light, x, y);
                }

                a.Blend(x, y, c);
            }

            float lv = Mathf.Clamp01(tea), rv = Mathf.Max(0, rice);
            if (lv > 0)
            {
                float br = irx * (.8f + .2f * lv), bry = iry * (.8f + .2f * lv), bcy = cy + 1 + (1 - lv) * 3;
                for (int y = Mathf.FloorToInt(bcy - bry); y <= bcy + bry; y++)
                for (int x = Mathf.FloorToInt(cx - br); x <= cx + br; x++)
                {
                    float e = Sq((x + .5f - cx) / br) + Sq((y + .5f - bcy) / bry);
                    if (e > 1)
                        continue;
                    Color32 c = DongpoArt.Shade(teaCol, .7f - (y - bcy) / bry * .06f - (e > .82f ? .08f : 0), x, y);
                    if (y < bcy && Mathf.Abs(e - .7f) < .05f && x < cx)
                        c = Mix(c, Hex("#fffbe8"), .45f);
                    a.Blend(x, y, c, .88f);
                }
            }

            if (rv > 0)
                Rice(a, cx, cy + 2 + lv * 2, irx * Sink(lv), iry * Sink(lv), rv * Settle(lv), lv, teaCol);
            top?.Invoke(a);
        }

        /// <summary>How much narrower the heap of rice shows once tea (0-1) has risen round it.</summary>
        public static float Sink(float tea) => 1 - .24f * Mathf.Clamp01(tea);

        /// <summary>How much lower the heap sits once tea (0-1) has soaked into it.</summary>
        public static float Settle(float tea) => 1 - .3f * Mathf.Clamp01(tea);

        /// <summary>
        /// A dome of steamed rice in a bowl whose inside is <paramref name="irx"/> × <paramref name="iry"/>: grains in
        /// staggered rows, lit from the upper left. <paramref name="fill"/> 1 = 한 공기 (it heaps higher past that);
        /// where tea laps the rice it goes wet and tinted.
        /// </summary>
        public static void Rice(PixelCanvas a, float cx, float cy, float irx, float iry, float fill, float tea = 0, Color32 teaCol = default)
        {
            float f = Mathf.Min(1.5f, fill);
            float rr = irx * (.42f + .42f * Mathf.Min(1, f)), rry = iry * (.42f + .45f * Mathf.Min(1, f)), up = 1 + .9f * f;
            for (int y = Mathf.FloorToInt(cy - rry * up) - 1; y <= cy + rry + 1; y++)
            for (int x = Mathf.FloorToInt(cx - rr) - 1; x <= cx + rr + 1; x++)
            {
                float dx = (x + .5f - cx) / rr, dy = (y + .5f - cy) / (y < cy ? rry * up : rry);
                float e = dx * dx + dy * dy, edge = 1 + (Hash(x, y) - .5f) * .14f;
                if (e > edge)
                {
                    // A soft shadow where the heap meets the bowl, just below its lower rim.
                    if (y > cy && e < edge + .3f)
                        a.Blend(x, y, KitchenArt.Out, .22f);
                    continue;
                }

                // Grains: three pixels by two in staggered rows, each lit on its upper left, seams between them.
                int row = y >> 1, off = (row & 1) * 2 + (int)(Hash(row, 17) * 2), gx = x + off, col = Mathf.FloorToInt(gx / 3f), ix = gx - col * 3, iy = y & 1;
                float g = ix == 2 && Hash(col, row) < .7f ? -.3f : iy == 0 && ix == 0 ? .18f : iy == 1 ? -.08f : 0;
                // The dome: lit from the upper left, falling off to the lower right and round the edge.
                float nz = Mathf.Sqrt(Mathf.Max(0, 1 - e));
                float light = .79f + g + nz * .1f - dx * .1f - Mathf.Max(0, dy) * .16f - (e > .78f ? .1f : 0);
                Color32 c = RiceC;
                if (tea > 0 && e > .6f && y > cy - rry * .3f)
                    c = Mix(c, teaCol, .4f);
                a.Blend(x, y, DongpoArt.Shade(c, light, x, y));
            }
        }

        /// <summary>
        /// The rice cooker's inner pot set on the counter: a black non-stick pot with a bright rim and its handles, the
        /// cooked rice inside sinking as it is scooped out (<paramref name="left"/> 1 → 0), steam rising off it.
        /// </summary>
        public static void Pot(PixelCanvas a, float cx, float cy, float left, float time)
        {
            const float rx = 34, ry = 11, depth = 22;
            a.Ellipse(cx + 4, cy + depth + 3, rx * .9f, ry * .45f, Rgba(0, 0, 0, .32f));
            // The little handles either side.
            for (int s = -1; s <= 1; s += 2)
            {
                a.FillRect(cx + s * (rx + 2) - 3, cy + 1, 7, 4, KitchenArt.Out);
                a.FillRect(cx + s * (rx + 2) - 2, cy + 2, 5, 2, KitchenArt.Steel[3]);
            }

            for (int y = Mathf.FloorToInt(cy - ry - 1); y <= cy + depth + ry * .6f + 1; y++)
            for (int x = Mathf.FloorToInt(cx - rx - 1); x <= cx + rx + 1; x++)
            {
                float nx = (x + .5f - cx) / rx;
                float er = nx * nx + Sq((y + .5f - cy) / ry);
                bool wall = Mathf.Abs(nx) <= 1 && y + .5f >= cy && (y + .5f <= cy + depth || nx * nx + Sq((y + .5f - cy - depth) / (ry * .6f)) <= 1);
                if (er > 1 && !wall)
                {
                    float ox = (x + .5f - cx) / (rx + 1);
                    if (ox * ox + Sq((y + .5f - cy) / (ry + 1)) <= 1 || Mathf.Abs(ox) <= 1 && y + .5f >= cy &&
                        (y + .5f <= cy + depth + 1 || ox * ox + Sq((y + .5f - cy - depth) / (ry * .6f + 1)) <= 1))
                        a.Blend(x, y, KitchenArt.Out);
                    continue;
                }

                float ei = Sq((x + .5f - cx) / (rx - 2.5f)) + Sq((y + .5f - cy - .3f) / (ry - 2));
                Color32 c;
                if (er <= 1 && ei > 1)
                    c = Sh(KitchenArt.Steel, .92f - nx * .2f, x, y);
                else if (er <= 1)
                    c = DongpoArt.Shade(Hex("#2a2a30"), .45f + (y - cy) / ry * .2f, x, y);
                else
                    c = DongpoArt.Shade(Hex("#303036"), .6f - nx * .3f - (y - cy) / depth * .1f + (Mathf.Abs(nx + .6f) < .05f ? .3f : 0), x, y);
                a.Blend(x, y, c);
            }

            if (left > 0)
            {
                // The rice inside, lower as it is scooped; a dent where the paddle went in.
                float drop = (1 - Mathf.Clamp01(left)) * 4;
                float rr = (rx - 4) * (1 - drop * .03f), rry = (ry - 3.5f) * (1 - drop * .03f), rcy = cy + 1 + drop;
                for (int y = Mathf.FloorToInt(rcy - rry); y <= rcy + rry; y++)
                for (int x = Mathf.FloorToInt(cx - rr); x <= cx + rr; x++)
                {
                    float dx = (x + .5f - cx) / rr, dy = (y + .5f - rcy) / rry;
                    if (dx * dx + dy * dy > 1)
                        continue;
                    int row = y >> 1, col = (x + (row & 1) * 2) / 3;
                    bool gap = (x + (row & 1) * 2) % 3 == 2;
                    float dent = left < 1 && Sq((x + .5f - cx - 8) / 9f) + Sq((y + .5f - rcy) / 4f) < 1 ? -.14f : 0;
                    a.Blend(x, y, DongpoArt.Shade(RiceC, .88f - dy * .08f - (gap ? .12f : 0) + dent + Hash(col, row) * .05f, x, y));
                }
            }

            JokbalTacoArt.Steam(a, cx, cy - 6, rx * 1.2f, .9f, time);
        }

        /// <summary>A lump of rice the size of one scoop.</summary>
        public static void Lump(PixelCanvas a, float cx, float cy, float r)
        {
            for (int y = Mathf.FloorToInt(cy - r * .8f) - 1; y <= cy + r * .6f + 1; y++)
            for (int x = Mathf.FloorToInt(cx - r) - 1; x <= cx + r + 1; x++)
            {
                float u = (x + .5f - cx) / r, v = (y + .5f - cy) / (y < cy ? r * .8f : r * .6f);
                float e = u * u + v * v;
                if (e > 1.25f)
                    continue;
                if (e > 1)
                {
                    a.Blend(x, y, Hex("#b8b2a4"), .7f);
                    continue;
                }

                bool gap = (x + ((y >> 1) & 1) * 2) % 3 == 2;
                a.Blend(x, y, DongpoArt.Shade(RiceC, .9f - u * .08f - v * .1f - (gap ? .14f : 0), x, y));
            }
        }

        /// <summary>The paddle carrying a scoop from the pot (t 0) to the bowl (t 1), the rice dropping off at the end.</summary>
        public static void ScoopAnim(PixelCanvas a, float t, Vector2 to)
        {
            float x = Mathf.Lerp(PotAt.x, to.x, t), y = Mathf.Lerp(PotAt.y - 4, to.y - 10, t) - Mathf.Sin(t * Mathf.PI) * 26;
            Mentaiko.Paddle(a, x, y);
            if (t < .8f)
                Lump(a, x + 1, y - 4, 6);
        }
    }
}
