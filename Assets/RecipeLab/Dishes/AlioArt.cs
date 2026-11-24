using UnityEngine;
using static FantasyClinaryArk.Px;

namespace FantasyClinaryArk
{
    /// <summary>What is in the pan (and the pot) so far for A19 라면 알리오올리오.</summary>
    internal struct AlLook
    {
        /// <summary>올리브유 (큰술), 마늘 (알, sliced) and how brown it has gone (0-1+), 페페론치노 (0/1) and how far it has fried.</summary>
        public float Oil, Garlic, GarlicCook, Chili, ChiliFry;
        /// <summary>면수 in the pan (ml), 분말스프 (봉), how well it has come together (0-1).</summary>
        public float PastaWater, Powder, Emulsion;
        /// <summary>면 in the pan (0/1) and how much sauce it has taken up (0-1+).</summary>
        public float Noodles, Toss;
        /// <summary>후추 (turns of the mill), 파슬리 (꼬집).</summary>
        public float Pepper, Parsley;
    }

    /// <summary>
    /// A19 라면 알리오올리오 drawn like the rest of the kitchen: a plain red noodle packet (no brand) and its soup
    /// sachet, a wavy block loosening in boiling water, olive oil with garlic slices going golden, dried peperoncino,
    /// cloudy pasta water and the orange soup powder coming together into a sauce, and curly noodles taking it up.
    /// </summary>
    internal static class AlioArt
    {
        private static readonly Color32 Out = KitchenArt.Out;
        public static readonly Color32 NoodleC = Hex("#f2d88a"), DryC = Hex("#e8c870"), OliveC = Hex("#e8d470"), GarlicC = Hex("#f4ecd0"),
            Golden = Hex("#dca448"), Burnt = Hex("#7a4418"), ChiliC = Hex("#b8201a"), PowderC = Hex("#d8642a"), SauceC = Hex("#e89a48"),
            PastaWaterC = Hex("#e8e4d4"), ParsleyC = Hex("#4a8a2a"), PacketC = Hex("#d42a1c");

        public static Color32 Shade(Color32 c, float light, int x, int y) => DongpoArt.Shade(c, light, x, y);
        private static float C01(float v) => Mathf.Clamp01(v);

        /// <summary>The sauce: olive oil, clouded by 면수, orange from the soup powder.</summary>
        public static Color32 SauceColor(AlLook l)
        {
            Color32 c = Mix(OliveC, PastaWaterC, C01(l.PastaWater / 100f) * .5f);
            c = Mix(c, PowderC, C01(l.Powder / .34f) * .55f + C01(l.Powder - .34f) * .5f);
            return Mix(c, SauceC, C01(l.Emulsion) * .4f);
        }

        /// <summary>The colour a noodle has taken from the sauce.</summary>
        public static Color32 NoodleColor(AlLook l, float coat) => Mix(NoodleC, Mix(SauceC, PowderC, C01(l.Powder / .5f) * .4f), C01(coat) * .6f);

        // ------------------------------------------------------------------ pieces

        /// <summary>One curly ramen noodle: a tight wave along <paramref name="ang"/>, lit on top, shadowed under.</summary>
        public static void Strand(PixelCanvas a, float x, float y, float len, float ang, Color32 col, int seed, float alpha = 1)
        {
            float cs = Mathf.Cos(ang), sn = Mathf.Sin(ang) * .55f;
            for (float t = 0; t < len; t += .5f)
            {
                float w = Mathf.Sin(t * 1.3f + seed) * 1.6f;
                int px = Mathf.RoundToInt(x + cs * t - sn * w), py = Mathf.RoundToInt(y + sn * t + cs * w * .6f);
                a.Blend(px, py + 1, Shade(col, .5f, px, py + 1), alpha);
                a.Blend(px, py, Shade(col, .86f, px, py), alpha);
            }
        }

        /// <summary>
        /// A heap of curly ramen noodles: a domed mass filled with wavy, tightly packed strands (bright crests, dark gaps),
        /// with a few loose strands curling off the edge. <paramref name="shake"/> shifts the waves as the pan is tossed.
        /// </summary>
        public static void Noodles(PixelCanvas a, float cx, float cy, float rx, float ry, Color32 col, int n, float shake = 0, int seed = 0)
        {
            float mrx = rx * .74f, mry = ry * .7f, dome = ry * .35f, ph = shake * .7f + seed * 1.7f;
            for (int y = Mathf.FloorToInt(cy - mry - dome - 1); y <= cy + mry + 1; y++)
            for (int x = Mathf.FloorToInt(cx - mrx - 1); x <= cx + mrx + 1; x++)
            {
                float u = (x + .5f - cx) / mrx, v = (y + .5f - cy) / mry;
                float lift = v < 0 ? dome / mry * Mathf.Max(0, 1 - u * u) : 0;
                float e = u * u + Sq(v + lift) - lift * 1.4f + (Hash(x, y + seed) - .5f) * .1f;
                if (e > 1.12f)
                    continue;
                if (e > 1)
                {
                    a.Blend(x, y, Out, .55f);
                    continue;
                }

                // Curly strands: waves that bend as they go, packed in rows (flat colours, no dither, so they read as strands).
                float knot = Hash(Mathf.FloorToInt((x + seed * 3) / 7f), Mathf.FloorToInt(y / 5f)) * 2.4f;
                float w = Mathf.Sin(x * .95f + 2.2f * Mathf.Sin(y * .62f + x * .1f + ph + knot) + y * .55f + knot);
                float top = (v + 1) * .5f;
                Color32 c = w > .35f ? Mix(col, Hex("#fff6d8"), .35f - top * .2f) : w > -.3f ? Mix(col, Hex("#000000"), top * .08f) : Mix(col, Hex("#3a2010"), .45f);
                a.Blend(x, y, c);
            }

            // Loose strands curling off the heap.
            for (int i = 0; i < Mathf.Max(4, n / 4); i++)
            {
                float ang = Hash(i, 51 + seed) * Mathf.PI * 2;
                float x = cx + Mathf.Cos(ang) * mrx * .9f, y = cy + Mathf.Sin(ang) * mry * .9f;
                Strand(a, x - 3, y, 8 + Hash(i, 55) * 6, ang + (Hash(57, i) - .5f) + shake * .05f, col, i);
            }
        }

        /// <summary>The dry noodle block: a pale wavy cake that loosens into strands as it boils (<paramref name="loose"/> 0-1).</summary>
        public static void Block(PixelCanvas a, float cx, float cy, float loose, float alpha = 1)
        {
            float w = 34, h = 20 * (1 - loose * .4f);
            if (loose < 1)
            {
                a.FillRect(cx - w / 2 - 1, cy - h / 2 - 1, w + 2, h + 2, Out, (1 - loose) * alpha);
                for (int y = 0; y < h; y++)
                for (int x = 0; x < w; x++)
                {
                    float wave = Mathf.Sin(x * 1.3f + y * 2.1f);
                    Color32 c = Shade(DryC, .74f + wave * .12f - y / h * .12f, x, y);
                    a.Blend(Mathf.RoundToInt(cx - w / 2 + x), Mathf.RoundToInt(cy - h / 2 + y), c, (1 - loose) * alpha);
                }
            }

            if (loose > .35f)
                Noodles(a, cx, cy, w * (.7f + loose * .4f), h * (1 + loose * .4f), NoodleC, 16, 0, 3);
        }

        /// <summary>A slice of garlic: a cream oval going golden, then brown.</summary>
        public static void GarlicSlice(PixelCanvas a, float x, float y, float cook, int seed)
        {
            int px = Mathf.RoundToInt(x), py = Mathf.RoundToInt(y);
            Color32 c = cook < .85f ? Mix(GarlicC, Golden, C01(cook / .85f) * .55f) : Mix(Mix(GarlicC, Golden, .55f), Burnt, C01((cook - .85f) / .4f));
            a.FillRect(px - 1, py - 1, 6, 4, Out, .3f);
            a.FillRect(px, py - 1, 4, 1, Out, .3f);
            // A pale centre with a golden rim, the way a fried garlic chip looks.
            Color32 rim = Mix(c, Golden, .6f);
            a.FillRect(px, py, 4, 2, rim);
            a.FillRect(px + 1, py - 1, 2, 1, rim);
            a.FillRect(px + 1, py, 2, 1, Mix(c, Hex("#fffaf0"), .35f));
            if (Hash(seed, 3) < .5f)
                a.Blend(px + 3, py + 1, Mix(rim, Burnt, .4f));
        }

        /// <summary>A dried peperoncino: a short dark-red pod with a stem; it darkens as it fries.</summary>
        public static void Chili(PixelCanvas a, float x, float y, float ang, float fry, int seed)
        {
            float cs = Mathf.Cos(ang), sn = Mathf.Sin(ang) * .6f;
            Color32 c = Mix(ChiliC, Hex("#4a1008"), C01((fry - .4f) * 1.4f));
            for (int t = 0; t < 7; t++)
            {
                int px = Mathf.RoundToInt(x + cs * t), py = Mathf.RoundToInt(y + sn * t);
                a.FillRect(px - 1, py - 1, 3, 4, Out, .5f);
            }

            for (int t = 0; t < 7; t++)
            {
                int px = Mathf.RoundToInt(x + cs * t), py = Mathf.RoundToInt(y + sn * t);
                a.Blend(px, py, Shade(c, t == 6 ? .6f : .88f, px, py));
                a.Blend(px, py + 1, Shade(c, .55f, px, py + 1));
            }

            a.Blend(Mathf.RoundToInt(x - cs), Mathf.RoundToInt(y - sn), Hex("#6a7a2a"));
        }

        // ------------------------------------------------------------------ the pan

        /// <summary>
        /// Everything in the frying pan (its inner ellipse): olive oil and garlic, peperoncino, the sauce, the noodles,
        /// pepper and parsley. <paramref name="sizzle"/> 0-1 bubbles the oil.
        /// </summary>
        public static void Fill(PixelCanvas a, float cx, float cy, float rx, float ry, AlLook l, float sizzle, float time, float shake = 0, float portion = 1)
        {
            bool saucy = l.PastaWater > 0;
            float sauceLeft = saucy ? Mathf.Clamp01(1 - l.Toss * .85f) : 1;
            if (l.Oil > 0)
            {
                Color32 sc = SauceColor(l);
                float spread = saucy ? Mathf.Lerp(.5f, .78f, sauceLeft) : Mathf.Lerp(.3f, .6f, C01(l.Oil / 4f));
                float alpha = saucy ? Mathf.Lerp(.55f, .85f, C01(l.Emulsion) * sauceLeft) : .42f;
                float orx = rx * spread * portion, ory = ry * spread * portion;
                for (int y = Mathf.FloorToInt(cy - ory); y <= cy + ory; y++)
                for (int x = Mathf.FloorToInt(cx - orx); x <= cx + orx; x++)
                {
                    float e = Sq((x + .5f - cx) / orx) + Sq((y + .5f - cy) / ory) + (Hash(x / 3, y / 2) - .5f) * .12f;
                    if (e > 1)
                        continue;
                    Color32 c = Shade(sc, .8f - (y - cy) / ory * .06f, x, y);
                    if (!saucy && e > .82f && y > cy)
                        c = Mix(sc, Hex("#fff4c8"), .5f);
                    if (y < cy && Mathf.Abs(e - .55f) < .05f && x < cx)
                        c = Mix(c, Hex("#fff8e0"), .45f);
                    // Unmixed: oil beads sit apart from the cloudy water.
                    if (saucy && l.Emulsion < .5f && Hash(x / 2 + 9, y + 3) < .06f * (1 - l.Emulsion * 2))
                        c = Mix(OliveC, Hex("#fff0a0"), .3f);
                    a.Blend(x, y, c, alpha);
                }
            }

            if (l.Noodles > 0)
                Noodles(a, cx, cy, rx * portion, ry * portion, NoodleColor(l, l.Toss), Mathf.RoundToInt(34 * portion), shake);

            // Garlic and peperoncino sit on top (they are tossed through the noodles).
            if (l.Garlic > 0)
                for (int i = 0; i < Mathf.RoundToInt(Mathf.Min(l.Garlic, 8) * 4 * portion); i++)
                {
                    float ang = Hash(i, 61) * Mathf.PI * 2, d = Mathf.Sqrt(Hash(63, i)) * .62f;
                    GarlicSlice(a, cx + Mathf.Cos(ang + shake * .2f) * d * rx, cy + Mathf.Sin(ang + shake * .2f) * d * ry, l.GarlicCook + Hash(i, 65) * .08f, i);
                }

            if (l.Chili > 0)
                for (int i = 0; i < Mathf.RoundToInt(5 * portion); i++)
                {
                    float ang = Hash(i, 71) * Mathf.PI * 2 + 1, d = Mathf.Sqrt(Hash(73, i)) * .55f;
                    Chili(a, cx + Mathf.Cos(ang) * d * rx, cy + Mathf.Sin(ang) * d * ry, Hash(i, 75) * 3, l.ChiliFry, i);
                }

            // Soup powder not yet mixed in: orange drifts on the surface.
            if (l.Powder > 0 && l.Emulsion < 1)
                for (int i = 0; i < Mathf.RoundToInt(40 * (1 - l.Emulsion)); i++)
                {
                    float ang = Hash(i, 81) * Mathf.PI * 2, d = Mathf.Sqrt(Hash(83, i)) * .3f;
                    a.Blend(Mathf.RoundToInt(cx + 6 + Mathf.Cos(ang) * d * rx), Mathf.RoundToInt(cy - 2 + Mathf.Sin(ang) * d * ry), PowderC, .9f);
                }

            if (l.Pepper > 0)
                for (int i = 0; i < Mathf.RoundToInt(10 * Mathf.Min(l.Pepper, 5) * portion); i++)
                {
                    float ang = Hash(i, 91) * Mathf.PI * 2, d = Mathf.Sqrt(Hash(93, i)) * .7f;
                    a.Blend(Mathf.RoundToInt(cx + Mathf.Cos(ang) * d * rx), Mathf.RoundToInt(cy + Mathf.Sin(ang) * d * ry), Hex("#2a2420"), .8f);
                }

            if (l.Parsley > 0)
                for (int i = 0; i < Mathf.RoundToInt(24 * Mathf.Min(l.Parsley, 3) * portion); i++)
                {
                    float ang = Hash(i, 95) * Mathf.PI * 2, d = Mathf.Sqrt(Hash(97, i)) * .66f;
                    int x = Mathf.RoundToInt(cx + Mathf.Cos(ang) * d * rx), y = Mathf.RoundToInt(cy + Mathf.Sin(ang) * d * ry);
                    a.Blend(x, y, Shade(ParsleyC, Hash(i, 99) < .5f ? .95f : .7f, x, y));
                }

            if (sizzle > 0 && l.Oil > 0)
                EggplantArt.Fizz(a, cx, cy, rx * .5f, ry * .5f, sizzle, time, 11);
        }

        // ------------------------------------------------------------------ props

        /// <summary>A plain red noodle packet (no brand): a crimped pillow with a blank white band.</summary>
        public static PixelSprite Packet => packet ??= Make(44, 30, (x, y) =>
        {
            bool crimp = y < 3 || y > 26;
            if (crimp && (x + (y < 3 ? 0 : 1)) % 3 == 0 && (y == 0 || y == 29))
                return None;
            float bulge = Mathf.Sin((y - 1) / 28f * Mathf.PI);
            Color32 c = Shade(PacketC, crimp ? .55f : .62f + bulge * .25f - (x - 22) / 44f * .2f, x, y);
            if (!crimp && y > 10 && y < 19)
                c = Shade(Hex("#f4f0e6"), .86f, x, y);
            if (!crimp && y > 12 && y < 17 && x > 14 && x < 30)
                c = Shade(Hex("#2a2a2a"), .7f, x, y);
            if (x == 3 && !crimp)
                c = Mix(c, Hex("#ffffff"), .35f);
            return c;
        }, Out);

        /// <summary>The soup sachet, cut open, with <paramref name="left"/> of its powder still in it (1 = a whole 봉).</summary>
        public static void Sachet(PixelCanvas a, float cx, float cy, float left)
        {
            a.FillRect(cx - 8, cy - 11, 16, 22, Out);
            a.FillRect(cx - 7, cy - 10, 14, 20, Shade(Hex("#e86a2a"), .8f, 0, 0));
            a.FillRect(cx - 7, cy - 10, 14, 2, Shade(Hex("#e86a2a"), .55f, 0, 0));
            a.FillRect(cx - 5, cy - 4, 10, 6, Hex("#f4f0e6"));
            // The bulge of powder left at the bottom.
            float h = 14 * C01(left);
            a.FillRect(cx - 7, cy + 10 - h, 1, h, Shade(PowderC, .5f, 0, 0));
            a.FillRect(cx + 6, cy + 10 - h, 1, h, Shade(PowderC, .5f, 0, 0));
        }

        private static PixelSprite packet;

        /// <summary>A colander: a steel bowl with rows of holes, the drained noodles in it.</summary>
        public static void Colander(PixelCanvas a, float cx, float cy, bool noodles, float loose)
        {
            a.Ellipse(cx + 3, cy + 16, 24, 5, Rgba(0, 0, 0, .3f));
            for (int y = Mathf.FloorToInt(cy - 9); y <= cy + 16; y++)
            for (int x = Mathf.FloorToInt(cx - 27); x <= cx + 27; x++)
            {
                float nx = (x + .5f - cx) / 26;
                float er = nx * nx + Sq((y + .5f - cy) / 9);
                bool body = er <= 1 || y + .5f >= cy && nx * nx + Sq((y + .5f - cy) / 16) <= 1;
                if (!body)
                {
                    float ox = (x + .5f - cx) / 27;
                    if (ox * ox + Sq((y + .5f - cy) / 10) <= 1 || y >= cy && ox * ox + Sq((y + .5f - cy) / 17) <= 1)
                        a.Blend(x, y, Out);
                    continue;
                }

                float ei = Sq((x + .5f - cx) / 23) + Sq((y + .5f - cy - .5f) / 6.5f);
                float light = ei <= 1 ? .4f + (y - cy) / 6.5f * .1f : er <= 1 ? .85f - nx * .15f : .62f - nx * .2f;
                Color32 c = Sh(KitchenArt.Steel, light, x, y);
                if (er > 1 && (x % 3 == 0) && (y % 3 == 0))
                    c = Out;
                a.Blend(x, y, c);
            }

            if (noodles)
                Block(a, cx, cy + 1, loose);
        }

        /// <summary>A board of peeled garlic cloves still to slice in (<paramref name="left"/>), or of peperoncino.</summary>
        public static void GarlicBoard(PixelCanvas a, float cx, float cy, int left)
        {
            EggplantArt.Plate(a, cx, cy, 26, 11);
            for (int i = 0; i < left; i++)
            {
                float x = cx - 14 + (i % 4) * 7, y = cy - 6 + (i / 4) * 4;
                for (int k = 0; k < 3; k++)
                    GarlicSlice(a, x + k * 1.5f, y + k * .5f, 0, i * 3 + k);
            }
        }

        /// <summary>A little dish of dried peperoncino (5) or a dish of chopped parsley.</summary>
        public static void ChiliDish(PixelCanvas a, float cx, float cy, bool full)
        {
            EggplantArt.Plate(a, cx, cy, 20, 9);
            if (full)
                for (int i = 0; i < 5; i++)
                    Chili(a, cx - 10 + i * 4, cy - 4 + (i % 2) * 3, -.4f + i * .2f, 0, i);
        }

        public static void ParsleyDish(PixelCanvas a, float cx, float cy, float left)
        {
            EggplantArt.Plate(a, cx, cy, 20, 9);
            for (int i = 0; i < Mathf.RoundToInt(40 * C01(left)); i++)
            {
                int x = Mathf.RoundToInt(cx - 8 + Hash(i, 3) * 16), y = Mathf.RoundToInt(cy - 5 + Hash(5, i) * 6);
                a.Blend(x, y, Shade(ParsleyC, Hash(i, 7) < .5f ? .95f : .68f, x, y));
            }
        }
    }
}
