using UnityEngine;
using static FantasyClinaryArk.Px;

namespace FantasyClinaryArk
{
    /// <summary>What is in the glass bowl of 감자전분 and water in the A27 course.</summary>
    internal struct StarchLook
    {
        public float Starch;    // cups of potato starch (1 = the recipe's 1컵)
        public float Water;     // cups of water
        public float Mixed;     // 0 powder under clear water … 1 one milky liquid
        public float Settle;    // 0 cloudy … 1 the starch packed at the bottom under clear water
        public float Poured;    // share of the clear top water poured away (above 1 the starch starts to go)
    }

    /// <summary>How one piece of 돼지고기 looks at a moment of the A27 course.</summary>
    internal struct PorkBite
    {
        public float Season;    // salt and pepper specks (0-1)
        public float Coat;      // the thick starch batter (0-1)
        public float Fry;       // EggplantArt.FryColor scale: .5 pale after the first fry, .9-1.05 golden after the second
        public float Glaze;     // sauce poured over (0-1)
        public float Ketchup;   // reddens the glaze (0-1)
    }

    /// <summary>
    /// A27 탕수육 drawn like the rest of the kitchen: the glass bowl in which the starch settles under clear water,
    /// the two strips of 등심 on the board, the bumpy starch-coated pieces going pale then golden in the oil, the wire
    /// skimmer, the bottle of ketchup, the onion, carrot and cucumber in the glossy sweet-and-sour sauce.
    /// </summary>
    internal static class TangsuyukArt
    {
        private static readonly Color32 Out = KitchenArt.Out;
        public static readonly Color32 PorkC = Hex("#e49a94"), PorkDeep = Hex("#c9706e"), PorkFat = Hex("#f6e8de"), StarchC = Hex("#f2efe6"),
            Milky = Hex("#ecebe4"), ClearW = Hex("#cfe6ee"), SauceC = Hex("#eaa040"), KetchupC = Hex("#d8402a");

        public static Color32 Shade(Color32 c, float light, int x, int y) => DongpoArt.Shade(c, light, x, y);

        // ------------------------------------------------------------------ the glass bowl, from the side

        /// <summary>
        /// A clear glass bowl seen from the side, its base at <paramref name="by"/>: what is in it shows through the
        /// wall, so the starch can be seen settling into a white layer under clear water.
        /// </summary>
        public static void GlassBowl(PixelCanvas a, float cx, float by, float w, float h, StarchLook s, float time, float tilt = 0)
        {
            float top = by - h;
            float Half(float y) => w / 2 * (1 - .32f * Sq(Mathf.Clamp01((y - top) / h)));
            a.Ellipse(cx + 6, by + 2, w / 2 + 4, 4, Rgba(0, 0, 0, .28f));

            // Heights (px above the base) of the packed starch, the cloudy middle and the water top.
            float cap = h - 6;
            float starchH = s.Starch * 15 * (s.Mixed > 0 ? Mathf.Lerp(1.6f, 1, s.Settle) : .8f);
            float liquidH = Mathf.Min(cap, s.Starch * 9 + s.Water * 34);
            float waterGone = Mathf.Clamp01(s.Poured) * Mathf.Max(0, liquidH - s.Starch * 15);
            float lost = Mathf.Max(0, s.Poured - 1) * 2.5f * s.Starch * 15;
            float surface = by - Mathf.Max(0, liquidH - waterGone - lost);
            float packTop = by - Mathf.Max(0, s.Starch * 15 - lost);
            if (s.Mixed > 0 && s.Settle < 1)
                packTop = by - Mathf.Max(0, starchH - lost);

            for (int y = Mathf.FloorToInt(top); y <= by; y++)
            {
                float half = Half(y);
                float slant = tilt * (y - by) * .25f;
                for (int x = Mathf.FloorToInt(cx - half - 1); x <= cx + half + 1; x++)
                {
                    float dx = x + .5f - cx - slant;
                    if (Mathf.Abs(dx) > half + 1)
                        continue;
                    if (Mathf.Abs(dx) > half || y == by)
                    {
                        a.Blend(x, y, Out, .8f);
                        continue;
                    }

                    bool wall = Mathf.Abs(dx) > half - 2 || y >= by - 1;
                    // Contents.
                    if (y >= surface && s.Water + s.Starch > 0)
                    {
                        Color32 c;
                        float alpha;
                        if (s.Mixed <= 0)
                        {
                            // Dry powder heaped under clear water.
                            bool powder = y >= by - s.Starch * 12 * (1 - Sq(dx / half) * .5f);
                            c = powder ? StarchC : ClearW;
                            alpha = powder ? .95f : .4f;
                        }
                        else if (y >= packTop)
                        {
                            c = Mix(Milky, StarchC, s.Settle);
                            alpha = .95f;
                        }
                        else
                        {
                            // Cloud thins from the top down as it settles.
                            float depth = (y - surface) / Mathf.Max(1, packTop - surface);
                            float cloud = s.Mixed * Mathf.Clamp01(1 - s.Settle * 1.25f + depth * .5f * (1 - s.Settle));
                            c = Mix(ClearW, Milky, cloud);
                            alpha = .4f + cloud * .55f;
                        }

                        a.Blend(x, y, Shade(c, .7f - dx / half * .08f, x, y), alpha);
                        if (Mathf.Abs(y - surface) < .6f)
                            a.Blend(x, y, Color.white, .5f);
                    }

                    // The glass: faint tint, bright rim, a vertical shine on the left.
                    if (wall)
                        a.Blend(x, y, Hex("#e4f2f6"), .55f);
                    else
                        a.Blend(x, y, Hex("#dceef4"), .1f);
                    if (y <= top + 1)
                        a.Blend(x, y, Color.white, .6f);
                    if (Mathf.Abs(dx + half * .62f) < 1.2f && y > top + 4 && y < by - 6)
                        a.Blend(x, y, Color.white, .45f);
                }
            }
        }

        // ------------------------------------------------------------------ 등심

        /// <summary>
        /// A strip of pork 등심 lying on the board from <paramref name="x0"/> to <paramref name="x1"/>, seen from above:
        /// pink meat with a creamy band of fat along the far edge. <paramref name="cuts"/> (px from x0) open gaps.
        /// </summary>
        public static void Loin(PixelCanvas a, float x0, float x1, float cy, float h, int seed, float season, float[] cuts = null)
        {
            float half = h / 2;
            for (int y = Mathf.FloorToInt(cy - half - 1); y <= cy + half + 3; y++)
            for (int x = Mathf.FloorToInt(x0 - 1); x <= x1 + 1; x++)
            {
                float t = (y + .5f - cy) / half;
                float round = Mathf.Min(x + .5f - x0, x1 - x - .5f);
                float edge = 1 - (round < 3 ? Sq((3 - round) / 3) * .4f : 0);
                bool top = Mathf.Abs(t) <= edge && x >= x0 && x <= x1;
                bool side = !top && t > 0 && Mathf.Abs((y - 2.5f + .5f - cy) / half) <= edge && x >= x0 && x <= x1;
                bool gap = false;
                if (cuts != null)
                    foreach (float cut in cuts)
                        if (Mathf.Abs(x + .5f - x0 - cut) < 1.1f)
                            gap = true;
                if (gap)
                    continue;
                if (!top && !side)
                {
                    if (Mathf.Abs(t) <= edge + 2 / half && x >= x0 - 1 && x <= x1 + 1 || t > 0 && Mathf.Abs((y - 2.5f - cy) / half) <= edge + 2 / half)
                        a.Blend(x, y, Out, .85f);
                    continue;
                }

                Color32 c = PorkC;
                float light = .66f - t * .08f;
                if (t < -.55f)
                    c = Mix(PorkFat, PorkC, Vn(x / 6f + seed, y / 2f) * .4f);   // the fat cap
                else if (Mathf.Abs(Mathf.Sin(x * .5f + Vn(x / 7f + seed, y / 5f) * 5)) < .14f)
                    c = Mix(PorkC, PorkFat, .5f);                                  // fine marbling
                if (side)
                {
                    c = PorkDeep;
                    light = .45f;
                }

                if (season > 0 && top)
                {
                    float hh = Hash(x * 11 + seed, y * 7);
                    if (hh < .035f * season)
                        c = Hex("#241818");
                    else if (hh < .08f * season)
                        c = Hex("#fbf6ee");
                }

                a.Blend(x, y, Shade(c, light, x, y));
            }
        }

        // ------------------------------------------------------------------ one piece

        /// <summary>
        /// One bite of pork seen from above: raw pink with grain, then thickly coated in starch batter (lumpy white),
        /// then fried pale, then golden and crisp, finally glossy with the sauce.
        /// </summary>
        public static void Piece(PixelCanvas a, float cx, float cy, float w, float h, PorkBite l, int seed)
        {
            float rx = w / 2, ry = h / 2;
            float bump = l.Coat * .22f;
            bool In(int x, int y, float grow)
            {
                float nx = (x + .5f - cx) / (rx + grow), ny = (y + .5f - cy) / (ry + grow);
                float sq = Mathf.Pow(Mathf.Abs(nx), 2.6f) + Mathf.Pow(Mathf.Abs(ny), 2.6f);
                return sq <= 1 + (Vn(x / 2.2f + seed, y / 2f) - .5f) * (.25f + bump);
            }

            for (int y = Mathf.FloorToInt(cy - ry - 3); y <= cy + ry + 4; y++)
            for (int x = Mathf.FloorToInt(cx - rx - 3); x <= cx + rx + 3; x++)
            {
                bool top = In(x, y, 0);
                bool side = !top && y > cy && In(x, y - 2, 0);
                if (!top && !side)
                {
                    if (In(x, y, 1) || y > cy && In(x, y - 2, 1))
                        a.Blend(x, y, Out, .8f);
                    continue;
                }

                float nx = (x + .5f - cx) / rx, ny = (y + .5f - cy) / ry;
                float n = Vn(x / 1.8f + seed * 3, y / 1.6f);
                Color32 c = PorkC;
                float light = .66f - ny * .1f - nx * .05f;
                if (Mathf.Abs(Mathf.Sin(x * .7f + y * .3f + seed)) < .15f)
                    c = Mix(PorkC, PorkFat, .45f);
                if (l.Season > 0 && Hash(x * 13 + seed, y * 5) < .05f * l.Season)
                    c = Hash(x, y * 3 + seed) < .5f ? Hex("#241818") : Hex("#fbf6ee");

                if (l.Coat > 0)
                {
                    float cover = Mathf.Clamp01(l.Coat * 1.4f - (1 - n) * .5f);
                    Color32 coat = l.Fry > 0 ? EggplantArt.FryColor(l.Fry + (n - .5f) * .22f + (side ? .12f : 0)) : StarchC;
                    c = Mix(c, coat, cover);
                    // The lumpy batter catches the light on its bumps.
                    light = Mathf.Lerp(light, .62f + (n - .5f) * .5f - ny * .06f, cover);
                    if (l.Fry > .7f && n > .78f)
                        light += .1f;   // crisp ridges
                }

                if (side)
                    light -= .18f;

                if (l.Glaze > 0)
                {
                    Color32 g = Mix(SauceC, KetchupC, l.Ketchup * .7f);
                    c = Mix(c, g, .45f * l.Glaze);
                    if (Mathf.Abs(Vn(x / 4f + seed, y / 2.5f) - .5f) < .05f)
                        light += .22f * l.Glaze;
                }

                a.Blend(x, y, Shade(c, light, x, y));
            }
        }

        /// <summary>
        /// Where <paramref name="n"/> pieces lie in a mound, in drawing order: a lower layer in two rows (back row first),
        /// then a smaller upper layer raised on top of it.
        /// </summary>
        public static Vector2[] Heap(int n, float rx, float ry)
        {
            var list = new System.Collections.Generic.List<Vector2>();
            void Row(int count, float y, float half, int seed)
            {
                for (int i = 0; i < count; i++)
                {
                    float t = count == 1 ? 0 : i / (count - 1f) * 2 - 1;
                    list.Add(new Vector2(t * half + (Hash(i, seed) - .5f) * 3, y + (Hash(seed, i) - .5f) * 2));
                }
            }

            int lower = Mathf.CeilToInt(n * .62f), upper = n - lower;
            int back = lower / 2;
            Row(back, -ry * .45f, rx * .8f, 1);
            Row(lower - back, ry * .45f, rx, 2);
            if (upper > 5)
            {
                Row(upper / 2, -ry * .3f - 6, rx * .5f, 3);
                Row(upper - upper / 2, ry * .25f - 6, rx * .6f, 4);
            }
            else
                Row(upper, -6, rx * .55f, 5);
            return list.ToArray();
        }

        /// <summary>A flat see-through ellipse (a puddle, a film of batter).</summary>
        public static void Soft(PixelCanvas a, float cx, float cy, float rx, float ry, Color32 col, float alpha)
        {
            for (int y = Mathf.FloorToInt(cy - ry); y <= cy + ry; y++)
            for (int x = Mathf.FloorToInt(cx - rx); x <= cx + rx; x++)
                if (Sq((x + .5f - cx) / rx) + Sq((y + .5f - cy) / ry) <= 1)
                    a.Blend(x, y, col, alpha);
        }

        // ------------------------------------------------------------------ tools and bottles

        /// <summary>A wire skimmer (뜰채) with a bamboo handle, its basket centred on (<paramref name="x"/>, <paramref name="y"/>).</summary>
        public static void Skimmer(PixelCanvas a, float x, float y, float rx = 16, float ry = 7)
        {
            for (int i = 0; i < 46; i++)
            {
                float t = i / 46f;
                a.FillRect(Mathf.Round(x + rx + t * 48), Mathf.Round(y - t * 24), 2, 2, i % 9 == 0 ? Out : Hex("#d8b878"));
            }

            for (int yy = Mathf.FloorToInt(y - ry); yy <= y + ry; yy++)
            for (int xx = Mathf.FloorToInt(x - rx); xx <= x + rx; xx++)
            {
                float e = Sq((xx + .5f - x) / rx) + Sq((yy + .5f - y) / ry);
                if (e > 1)
                    continue;
                if (e > .8f)
                    a.Blend(xx, yy, KitchenArt.Steel[2]);
                else if ((xx + yy) % 3 == 0 || (xx - yy) % 3 == 0)
                    a.Blend(xx, yy, KitchenArt.Steel[3], .7f);
            }
        }

        private static PixelSprite ketchup;

        /// <summary>A plain red squeeze bottle of ketchup with a white cap (no label marks).</summary>
        public static PixelSprite Ketchup => ketchup ??= Make(16, 40, (x, y) =>
        {
            if (y < 8)
                return x >= 5 && x <= 10 && (y > 2 || x >= 7 && x <= 8) ? Shade(Hex("#f2efe6"), .8f - x / 16f * .3f, x, y) : None;
            if (x < 1 || x > 14)
                return None;
            float r = y < 12 ? (y - 7) / 5f : 1;
            if (Mathf.Abs(x - 7.5f) > 6.5f * r + .5f)
                return None;
            float light = .66f - (x - 7.5f) / 8 * .2f + (x == 4 && y > 12 && y < 34 ? .25f : 0);
            return Shade(KetchupC, light, x, y);
        }, Out);

        // ------------------------------------------------------------------ vegetables and sauce

        /// <summary>One piece of vegetable from the sauce: 0 onion petal, 1 carrot slice, 2 cucumber half-moon.</summary>
        public static void Veg(PixelCanvas a, float x, float y, int kind, int seed, float glaze = 0)
        {
            x = Mathf.Round(x);
            y = Mathf.Round(y);
            switch (kind)
            {
                case 0:
                {
                    // A curved strip of onion: pale, translucent once cooked.
                    for (int i = -4; i <= 4; i++)
                    {
                        float yy = y + Sq(i / 4f) * 2 * (seed % 2 == 0 ? 1 : -1);
                        a.FillRect(x + i, Mathf.Round(yy), 1, 2, Out, .35f);
                        a.FillRect(x + i, Mathf.Round(yy), 1, 1, Mix(Hex("#f4eedc"), SauceC, glaze * .35f));
                    }

                    break;
                }
                case 1:
                    a.FillRect(x - 3, y - 1, 6, 3, Out, .6f);
                    a.FillRect(x - 2, y - 1, 4, 2, Hex("#ec7a22"));
                    a.FillRect(x - 2, y - 1, 2, 1, Hex("#f8a050"));
                    break;
                default:
                    a.FillRect(x - 3, y - 1, 7, 3, Out, .6f);
                    a.FillRect(x - 2, y - 1, 5, 2, Hex("#d8e8a8"));
                    a.FillRect(x - 3, y + 1, 7, 1, Hex("#3f7a2a"));
                    a.FillRect(x - 1, y - 1, 1, 1, Hex("#f0f4d4"));
                    break;
            }
        }

        /// <summary>The sauce colour: amber from sugar, vinegar and soy, redder with ketchup, deeper as it thickens.</summary>
        public static Color32 SauceColor(float ketchup, float thick) =>
            Mix(Mix(Hex("#e8b060"), KetchupC, ketchup * .45f), Hex("#c86a20"), Mathf.Clamp01(thick) * .25f);

        /// <summary>
        /// The sauce poured over the heap: a translucent glossy sheet with the vegetables in it, covering
        /// <paramref name="amount"/> of the heap from the middle out.
        /// </summary>
        public static void Glaze(PixelCanvas a, float cx, float cy, float rx, float ry, float amount, float ketchup, float thick, float time)
        {
            if (amount <= 0)
                return;
            Color32 col = SauceColor(ketchup, thick);
            float k = Mathf.Sqrt(Mathf.Clamp01(amount));
            float grx = rx * k, gry = ry * k;
            for (int y = Mathf.FloorToInt(cy - gry); y <= cy + gry; y++)
            for (int x = Mathf.FloorToInt(cx - grx); x <= cx + grx; x++)
            {
                float e = Sq((x + .5f - cx) / grx) + Sq((y + .5f - cy) / gry);
                if (e > 1 - (Vn(x / 4f, y / 3f) - .5f) * .4f)
                    continue;
                a.Blend(x, y, col, .4f + Mathf.Clamp01(thick) * .2f);
                if (Mathf.Abs(Vn(x / 5f + time * .1f, y / 2f) - .5f) < .035f)
                    a.Blend(x, y, Color.white, .5f);
            }

            for (int i = 0; i < 26 * k; i++)
            {
                float ang = Hash(i, 91) * Mathf.PI * 2, r = Mathf.Sqrt(Hash(93, i)) * .85f;
                Veg(a, cx + Mathf.Cos(ang) * r * grx, cy + Mathf.Sin(ang) * r * gry, i % 3, i, 1);
            }
        }

        /// <summary>A heaped plate of 탕수육 with the sauce poured over.</summary>
        public static void Plated(PixelCanvas a, float cx, float cy, float rx, float ry, int pieces, PorkBite l, float pour, float thick, float time)
        {
            EggplantArt.Plate(a, cx, cy, rx, ry);
            float k = Mathf.Sqrt(Mathf.Clamp01(pour));
            Color32 col = SauceColor(l.Ketchup, thick);
            // Sauce runs down and pools around the mound first.
            if (k > 0)
            {
                float prx = rx * .7f * k, pry = ry * .6f * k;
                for (int y = Mathf.FloorToInt(cy + 2 - pry); y <= cy + 2 + pry; y++)
                for (int x = Mathf.FloorToInt(cx - prx); x <= cx + prx; x++)
                {
                    float e = Sq((x + .5f - cx) / prx) + Sq((y + .5f - cy - 2) / pry);
                    if (e > 1 - (Vn(x / 5f, y / 3f) - .5f) * .35f)
                        continue;
                    a.Blend(x, y, Shade(col, .62f, x, y), .55f + Mathf.Clamp01(thick) * .3f);
                    if (e > .8f)
                        a.Blend(x, y, Scale(col, .7f), .4f);
                    else if (Mathf.Abs(Vn(x / 6f + time * .1f, y / 2f) - .5f) < .03f)
                        a.Blend(x, y, Color.white, .45f);
                }
            }

            float pw = rx * .3f, ph = pw * .62f;
            Vector2[] spots = Heap(pieces, rx * .5f, ry * .42f);
            for (int i = 0; i < pieces; i++)
            {
                Vector2 p = new Vector2(cx, cy - 3) + spots[i];
                PorkBite b = l;
                b.Glaze = Mathf.Clamp01(pour * 1.5f - spots[i].magnitude / (rx * .9f));
                Piece(a, p.x, p.y, pw, ph, b, i * 7 + 3);
            }

            // The vegetables sit on top, glossy with the sauce.
            for (int i = 0; i < 22 * k; i++)
            {
                float ang = Hash(i, 91) * Mathf.PI * 2, r = Mathf.Sqrt(Hash(93, i)) * .9f;
                Veg(a, cx + Mathf.Cos(ang) * r * rx * .55f, cy - 6 + Mathf.Sin(ang) * r * ry * .45f, i % 3, i, 1);
            }

            for (int i = 0; i < 30 * k; i++)
                a.FillRect(Mathf.Round(cx + (Hash(i, 95) - .5f) * rx * 1.1f), Mathf.Round(cy - 6 + (Hash(97, i) - .5f) * ry * .9f), 2, 1, Color.white, .35f);
        }
    }
}
