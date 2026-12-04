using System;
using UnityEngine;
using static FantasyClinaryArk.Px;

namespace FantasyClinaryArk
{
    /// <summary>What is in the 강된장 뚝배기 so far; every field is 0 until that ingredient is in.</summary>
    internal struct StewLook
    {
        /// <summary>참기름 (작은술), 고기 (0/1), how cooked the meat is (0 raw → 1 browned).</summary>
        public float Oil, Meat, MeatCook;
        /// <summary>양파, 애호박 (0/1) and how far they have been stir-fried.</summary>
        public float Onion, Zucchini, VegCook;
        /// <summary>된장 (큰술), 고추장 (큰술), and how far they have been fried in (coats everything).</summary>
        public float Doenjang, Gochujang, Fry;
        /// <summary>물 (ml), how well the paste is dissolved, 다진마늘 (큰술).</summary>
        public float Water, Dissolve, Garlic;
        /// <summary>두부 (0/1), how finely it was crushed, how far it has simmered down to 자작.</summary>
        public float Tofu, Crumble, Reduce;
        /// <summary>대파, 청양고추 (0/1), and how thick it has been reduced at the end.</summary>
        public float Pa, Chili, Thick;
    }

    /// <summary>
    /// A03 강된장 drawn like the rest of the kitchen: a dark-glazed 뚝배기 on the burner, minced pork going from pink
    /// to brown in 참기름, diced 양파 and 애호박, dollops of 된장 and 고추장 frying in, the water clouding brown, crushed
    /// 두부, 대파 and 청양고추 rings, and the thick finished stew next to a bowl of rice.
    /// </summary>
    internal static class GangDoenjangArt
    {
        private static readonly Color32 Out = KitchenArt.Out;
        public static readonly Color32 Clay = Hex("#3a2218"), RimC = Hex("#a07a5a"), MeatRaw = Hex("#e8a0a0"), MeatDone = Hex("#9a7060"),
            Paste = Hex("#9a5a26"), Gochu = Hex("#b8341e"), OnionC = Hex("#f4f0e2"), ZucC = Hex("#dce4a4"), ZucSkin = Hex("#3e7428"),
            TofuC = Hex("#f8f4ea"), WaterC = Hex("#c8c4b4"), OilC = Hex("#c88a2a"), GarlicC = Hex("#f2e6b4");

        public static Color32 Shade(Color32 c, float light, int x, int y) => DongpoArt.Shade(c, light, x, y);

        private static float C01(float v) => Mathf.Clamp01(v);

        /// <summary>The colour of the stew: water clouding with 된장 as it dissolves, a red cast from 고추장, darker as it thickens.</summary>
        public static Color32 StewColor(StewLook l)
        {
            float paste = C01(l.Doenjang / 3f) * Mathf.Lerp(.25f, 1, C01(l.Dissolve));
            Color32 c = Mix(WaterC, Paste, paste * .9f);
            c = Mix(c, Gochu, C01(l.Gochujang / .5f) * .18f);
            return Mix(c, Hex("#5a3416"), C01(l.Thick) * .35f + C01(l.Reduce) * .12f);
        }

        // ------------------------------------------------------------------ the 뚝배기

        /// <summary>
        /// A 뚝배기: a dark-brown glazed earthenware pot, thick rough rim, little lugs at the sides and a band of bare
        /// clay at the foot. <paramref name="inside"/> draws the contents; the front of the rim is drawn again over them.
        /// </summary>
        public static void Ttukbaegi(PixelCanvas a, float cx, float cy, float rx, float ry, float depth, Action<PixelCanvas> inside = null)
        {
            float irx = rx - 6, iry = ry - 4;
            bool Body(int x, int y)
            {
                float nx = (x + .5f - cx) / rx, ny = (y + .5f - cy) / ry;
                if (nx * nx + ny * ny <= 1)
                    return true;
                if (y + .5f < cy)
                    return false;
                float down = (y + .5f - cy) / depth;
                // Straight-ish sides that tuck in a little to the rounded foot.
                float half = 1 - .1f * down * down;
                if (down <= 1 && Mathf.Abs(nx) <= half)
                    return true;
                float fy = (y + .5f - cy - depth) / (ry * .8f), fx = (x + .5f - cx) / (rx * .9f);
                return fx * fx + fy * fy <= 1;
            }

            a.Ellipse(cx + 4, cy + depth + ry * .55f, rx * .9f, ry * .45f, Rgba(0, 0, 0, .34f));
            // The lugs at the sides.
            for (int side = -1; side <= 1; side += 2)
            {
                a.Ellipse(cx + side * (rx + 2), cy + 7, 6, 4, Out);
                a.Ellipse(cx + side * (rx + 2), cy + 6.5f, 5, 3, Shade(Clay, side < 0 ? .7f : .45f, 0, 0));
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
                float er = nx * nx + Sq((y + .5f - cy) / ry), ei = Sq((x + .5f - cx) / irx) + Sq((y + .5f - cy - 1) / iry);
                Color32 c;
                if (ei <= 1)
                    // The glazed inside: dark at the back wall, a warm brown floor the food shows against.
                    c = Shade(Hex("#5a3a26"), .42f + (y - cy) / iry * .22f, x, y);
                else if (er <= 1)
                {
                    // The thick rim: rough bare clay, lighter on top, speckled.
                    c = Shade(RimC, .78f - nx * .18f - (y > cy ? .1f : 0), x, y);
                    if (Hash(x * 5, y * 3) < .14f)
                        c = Mix(c, Hex("#5a3a28"), .5f);
                }
                else
                {
                    float down = (y - cy) / (depth + ry * .5f);
                    // Only a narrow band of bare clay at the very foot; the rest is the dark glossy glaze.
                    bool foot = y > cy + depth + ry * .8f - 6;
                    float hi = Mathf.Abs(nx + .55f) < .05f ? .18f : Mathf.Abs(nx + .55f) < .1f ? .08f : 0;
                    c = foot ? Shade(Hex("#8a5e40"), .5f - nx * .25f, x, y)
                        : Shade(Clay, .5f - nx * .26f - down * .1f + hi + (y < cy + 4 ? .06f : 0), x, y);
                    c = GangZucchiniArt.PotSurface(a, c, (x - cx + rx) / (rx * 2), (y - cy + ry) / (ry * 2 + depth));
                    if (!foot && Hash(x * 7, y * 11) < .025f)
                        c = Mix(c, Hex("#a88a6a"), .45f);
                }

                a.Blend(x, y, c);
            }

            if (inside == null)
                return;
            inside(a);
            // The front of the rim over the contents.
            for (int y = Mathf.FloorToInt(cy); y <= cy + ry + 1; y++)
            for (int x = Mathf.FloorToInt(cx - rx); x <= cx + rx; x++)
            {
                float nx = (x + .5f - cx) / rx;
                float er = nx * nx + Sq((y + .5f - cy) / ry), ei = Sq((x + .5f - cx) / irx) + Sq((y + .5f - cy - 1) / iry);
                if (er <= 1 && ei > 1)
                {
                    Color32 c = Shade(RimC, .68f - nx * .18f, x, y);
                    if (Hash(x * 5, y * 3) < .14f)
                        c = Mix(c, Hex("#5a3a28"), .5f);
                    a.Blend(x, y, c);
                }
            }
        }

        // ------------------------------------------------------------------ what is in it

        /// <summary>
        /// The contents inside the 뚝배기's mouth (<paramref name="rx"/>, <paramref name="ry"/> are the inner rim):
        /// the meat and vegetables, the paste, the liquid at its level, the scallion and chili on top, and bubbles as it
        /// simmers (<paramref name="boil"/> 0-1).
        /// </summary>
        public static void Stew(PixelCanvas a, float cx, float cy, float rx, float ry, StewLook l, float boil, float time)
        {
            bool wet = l.Water > 0;
            float level = wet ? C01(l.Water / 200f) * (1 - C01(l.Reduce) * .45f - C01(l.Thick) * .35f) : 0;
            Color32 stew = StewColor(l);
            // As it boils down the surface sinks and the glazed wall shows above it.
            if (wet)
            {
                float sink = 1 - level;
                rx *= 1 - sink * .14f;
                ry *= 1 - sink * .14f;
                cy += sink * 2.5f;
            }

            float coat = C01(l.Fry) * C01(l.Doenjang);

            // A thin pool of oil before anything else.
            if (l.Oil > 0 && !wet)
                TangsuyukArt.Soft(a, cx - 4, cy + 3, rx * .45f * C01(l.Oil), ry * .4f * C01(l.Oil), OilC, .4f);

            // The solids, each at a fixed spot in the pot; "depth" decides which still show once the liquid covers them.
            void Solids(bool above)
            {
                int n = 0;
                if (l.Meat > 0)
                    for (int i = 0; i < 64; i++, n++)
                        if (Show(n, above))
                            Meat(a, Spot(cx, cy, rx, ry, n, wet ? .86f : .58f), Mix(Mix(Mix(MeatRaw, MeatDone, C01(l.MeatCook)), Paste, coat * .55f), stew, wet ? .25f : 0), C01(l.MeatCook), n);
                if (l.Onion > 0)
                    for (int i = 0; i < GangZucchiniArt.OnionPieces; i++, n++)
                        if (Show(n, above))
                            Dice(a, Spot(cx, cy, rx, ry, n, .8f), Mix(Mix(OnionC, Hex("#e8d496"), C01(l.VegCook) * .55f), Paste, coat * .4f), OnionC, n);
                if (l.Zucchini > 0)
                    for (int i = 0; i < GangZucchiniArt.ZucchiniPieces; i++, n++)
                        if (Show(n, above))
                            Dice(a, Spot(cx, cy, rx, ry, n, .8f), Mix(Mix(ZucC, Hex("#c8d070"), C01(l.VegCook) * .4f), Paste, coat * .35f), ZucSkin, n);
                if (l.Garlic > 0)
                    for (int i = 0; i < 10; i++, n++)
                        if (Show(n, above))
                        {
                            Vector2 p = Spot(cx, cy, rx, ry, n, .6f);
                            a.Blend((int)p.x, (int)p.y, Mix(GarlicC, stew, .2f));
                        }
                if (l.Tofu > 0)
                    for (int i = 0; i < GangCutArt.TofuCubes; i++, n++)
                        if (Show(n, above))
                            GangCutArt.TofuCube(a, Spot(cx, cy, rx, ry, n, .78f), Mix(TofuC, stew, .12f + C01(l.Thick) * .3f));
            }

            bool Show(int n, bool above)
            {
                if (!wet)
                    return !above;
                // Below: everything (the liquid goes over it). Above: the pieces sitting higher than the liquid.
                bool high = Hash(n, 77) > level * .85f;
                return above ? high : true;
            }

            Solids(false);

            // Dollops of paste before they are fried in.
            if (l.Doenjang > 0 && !wet && l.Fry < .6f)
            {
                float fade = 1 - C01(l.Fry / .6f);
                for (int i = 0; i < Mathf.CeilToInt(l.Doenjang); i++)
                    Dollop(a, cx - 14 + i * 11, cy - 2 + (i % 2) * 5, Paste, fade);
                if (l.Gochujang > 0)
                    Dollop(a, cx + 20, cy + 4, Gochu, fade, .8f);
            }

            if (wet)
            {
                float thick = C01(l.Thick);
                for (int y = Mathf.FloorToInt(cy - ry); y <= cy + ry; y++)
                for (int x = Mathf.FloorToInt(cx - rx); x <= cx + rx; x++)
                {
                    float e = Sq((x + .5f - cx) / rx) + Sq((y + .5f - cy) / ry);
                    if (e > 1)
                        continue;
                    // Thin and see-through at first; thick, matte and mottled once it is 되직.
                    float n = Vn(x / 4f + time * .2f * (1 - thick), y / 2.5f);
                    // Once it thickens the surface turns lumpy: light it from the upper left off the bumps.
                    float bump = (Vn(x / 2.6f, y / 1.8f) - Vn((x + 1) / 2.6f, (y + 1) / 1.8f)) * 2.2f * thick;
                    Color32 c = Shade(Mix(stew, Hex("#4a2a12"), (n - .5f) * .35f * (.4f + thick)), .62f - (y - cy) / ry * .06f - (e > .85f ? .07f : 0) + bump, x, y);
                    if (thick < .6f && y < cy && Mathf.Abs(e - .55f) < .05f && x < cx)
                        c = Mix(c, Hex("#fff0d0"), .35f * (1 - thick));
                    a.Blend(x, y, c, Mathf.Lerp(.45f + level * .45f, .96f, thick * .8f + C01(l.Reduce) * .2f));
                }

                // Lumps of 된장 not yet worked in.
                int lumps = Mathf.RoundToInt((1 - C01(l.Dissolve)) * 7 * C01(l.Doenjang / 3));
                for (int i = 0; i < lumps; i++)
                    Dollop(a, cx + (Hash(i, 61) - .5f) * rx * 1.3f, cy + (Hash(63, i) - .5f) * ry, Paste, 1, .45f);

                Solids(true);
            }

            // Scallion and chili rings on top.
            Color32 coatTop = Mix(stew, Hex("#000000"), .1f);
            if (l.Pa > 0)
                for (int i = 0; i < 30; i++)
                {
                    Vector2 p = Spot(cx, cy, rx, ry, 200 + i, .82f);
                    if (Hash(i, 5) < .55f)
                        OchazukeArt.Ring(a, p.x, p.y, i);
                    else
                        PaleRing(a, p.x, p.y, Mix(OchazukeArt.BulbC, coatTop, thick01(l) * .3f));
                }

            if (l.Chili > 0)
                for (int i = 0; i < GangCutArt.ChiliRings; i++)
                {
                    Vector2 p = Spot(cx, cy, rx, ry, 260 + i, .75f);
                    ChiliRing(a, p.x, p.y);
                }

            if (boil > 0)
                Bubbles(a, cx, cy, rx, ry, boil, C01(l.Thick), stew, time);
        }

        private static float thick01(StewLook l) => C01(l.Thick);

        private static Vector2 Spot(float cx, float cy, float rx, float ry, int n, float spread)
        {
            float ang = Hash(n, 13) * Mathf.PI * 2, d = Mathf.Sqrt(Hash(17, n)) * spread;
            return new Vector2(Mathf.Round(cx + Mathf.Cos(ang) * d * rx - 1), Mathf.Round(cy + Mathf.Sin(ang) * d * ry - 1));
        }

        /// <summary>A crumb of minced meat: an uneven clump, a fleck of fat when raw, browner at its edges as it cooks.</summary>
        public static void Meat(PixelCanvas a, Vector2 p, Color32 c, float cook, int seed)
        {
            if (ScenarioThirdArt.Mince(a, p, c, cook, seed)) return;
            int x = (int)p.x, y = (int)p.y;
            a.Blend(x, y + 2, Out, .35f);
            a.Blend(x + 1, y + 2, Out, .35f);
            a.Blend(x, y, Shade(c, .82f, x, y));
            a.Blend(x + 1, y, Shade(c, .72f, x + 1, y));
            a.Blend(x, y + 1, Shade(c, .55f, x, y + 1));
            a.Blend(x + 1, y + 1, Shade(c, .48f, x + 1, y + 1));
            a.Blend(x + 2, y, Shade(c, .66f, x + 2, y));
            if (Hash(seed, 3) < .5f)
                a.Blend(x + 2, y + 1, Shade(c, .52f, x + 2, y + 1));
            if (Hash(seed, 4) < .4f)
                a.Blend(x - 1, y, Shade(c, .66f, x - 1, y));
            if (cook < .3f && Hash(seed, 5) < .45f)
                a.Blend(x + 1, y, Hex("#fbe8e0"));
            if (cook > .7f && Hash(seed, 6) < .4f)
                a.Blend(x, y + 1, Hex("#6a4028"));
        }

        /// <summary>A diced cube of onion or 애호박 with its skin side.</summary>
        public static void Dice(PixelCanvas a, Vector2 p, Color32 c, Color32 edge, int seed)
        {
            if (ScenarioNextArt.Is(a, "A03") && edge.Equals(ZucSkin))
            {
                GangZucchiniArt.Cube(a, p.x - 1, p.y - 1, seed, 1, c); return;
            }
            int x = (int)p.x, y = (int)p.y;
            a.FillRect(x - 1, y - 1, 5, 5, Out, .45f);
            for (int j = 0; j < 3; j++)
            for (int i = 0; i < 3; i++)
            {
                Color32 col = j == 0 && Hash(seed, 9) < .6f ? edge : c;
                a.Blend(x + i, y + j, Shade(col, j == 0 ? .85f : j == 2 ? .5f : .68f, x + i, y + j));
            }
        }

        /// <summary>A crumb of tofu: larger chunks when it was only roughly crushed.</summary>
        public static void TofuBit(PixelCanvas a, Vector2 p, float crumble, Color32 c, int seed)
        {
            int x = (int)p.x, y = (int)p.y;
            int s = crumble < .5f ? 4 : Hash(seed, 2) < .5f ? 3 : 2;
            a.FillRect(x - 1, y + s - 1, s + 1, 1, Rgba(0, 0, 0, .25f));
            for (int j = 0; j < s; j++)
            for (int i = 0; i < s; i++)
            {
                if ((i == 0 || i == s - 1) && (j == 0 || j == s - 1) && Hash(seed + i, j) < .6f)
                    continue;
                a.Blend(x + i, y + j, Shade(c, j == 0 ? .9f : .72f - j * .06f, x + i, y + j));
            }
        }

        /// <summary>A spoonful of paste sitting in the pot, glossy on top; it fades as it is fried in.</summary>
        public static void Dollop(PixelCanvas a, float cx, float cy, Color32 c, float alpha, float size = 1)
        {
            if (alpha <= 0)
                return;
            float rx = 6 * size, ry = 3.6f * size;
            for (int y = Mathf.FloorToInt(cy - ry - 1); y <= cy + ry + 1; y++)
            for (int x = Mathf.FloorToInt(cx - rx - 1); x <= cx + rx + 1; x++)
            {
                float e = Sq((x + .5f - cx) / rx) + Sq((y + .5f - cy) / ry);
                if (e > 1.25f)
                    continue;
                if (e > 1)
                {
                    a.Blend(x, y, Out, .6f * alpha);
                    continue;
                }

                float light = .7f - (y - cy) / ry * .18f + (Vn(x / 2f, y / 2f) - .5f) * .2f;
                Color32 col = Shade(c, light, x, y);
                if (y < cy - ry * .3f && x < cx && Hash(x, y) < .4f)
                    col = Mix(col, Hex("#ffe8c8"), .35f);
                a.Blend(x, y, col, alpha);
            }
        }

        private static void PaleRing(PixelCanvas a, float x, float y, Color32 c)
        {
            int px = Mathf.RoundToInt(x), py = Mathf.RoundToInt(y);
            a.Blend(px + 1, py + 2, Out, .35f);
            a.Blend(px + 1, py - 1, Shade(c, .9f, px, py));
            a.Blend(px, py, Shade(c, .78f, px, py));
            a.Blend(px + 2, py, Shade(c, .6f, px, py));
            a.Blend(px + 1, py + 1, Shade(c, .55f, px, py));
            a.Blend(px + 1, py, Hex("#fbfbf0"));
        }

        /// <summary>A ring of 청양고추: dark green skin round pale seeds.</summary>
        public static void ChiliRing(PixelCanvas a, float x, float y)
        {
            if (ScenarioNextArt.Is(a, "A03")) { GangCutArt.ChiliRing(a, x, y); return; }
            int px = Mathf.RoundToInt(x), py = Mathf.RoundToInt(y);
            a.FillRect(px - 1, py - 1, 5, 5, Out, .5f);
            Color32 g = Hex("#2e6a1e");
            for (int j = 0; j < 3; j++) for (int i = 0; i < 3; i++)
                a.Blend(px + i, py + j, Shade(g, j == 0 ? .85f : .55f, px + i, py + j));
            a.Blend(px + 1, py + 1, Hex("#e8e0a0"));
        }

        /// <summary>Bubbles breaking on the surface: lots of small ones in thin stew, fewer, fatter, slower ones once thick.</summary>
        public static void Bubbles(PixelCanvas a, float cx, float cy, float rx, float ry, float boil, float thick, Color32 col, float time)
        {
            int n = Mathf.RoundToInt(boil * (thick > .5f ? 6 : 14));
            float speed = thick > .5f ? .5f : 1.4f;
            for (int i = 0; i < n; i++)
            {
                float t = (time * speed + Hash(i, 91)) % 1;
                Vector2 p = Spot(cx, cy, rx, ry, 300 + i + Mathf.FloorToInt(time * speed + Hash(i, 91)) * 7, .8f);
                float r = (thick > .5f ? 2.5f : 1.2f) * Mathf.Sin(t * Mathf.PI);
                if (r < .6f)
                    continue;
                a.Ellipse(p.x, p.y, r + .8f, r * .7f + .6f, Mix(col, Hex("#3a2010"), .45f));
                a.Ellipse(p.x, p.y, r, r * .7f, Mix(col, Hex("#fff0d8"), .3f));
                a.FillRect(Mathf.Round(p.x - r * .4f), Mathf.Round(p.y - r * .4f), 1, 1, Hex("#fff8e8"));
            }
        }

        // ------------------------------------------------------------------ props

        private static PixelSprite sesame;

        /// <summary>A small bottle of 참기름: dark amber oil, red cap, a plain cream label.</summary>
        public static PixelSprite SesameOil => sesame ??= Make(14, 38, (x, y) =>
        {
            float half = y < 5 ? 2.5f : y < 12 ? Mathf.Lerp(2.5f, 6, (y - 5) / 7f) : 6;
            if (Mathf.Abs(x - 6.5f) > half)
                return None;
            if (y < 4)
                return Sh(Ramp("#8a2a1a", "#b83a24", "#d85a3a"), y < 2 ? .8f : .5f, x, y);
            Color32 c = Shade(Hex("#8a4a14"), .62f - (x - 6.5f) / 7 * .25f, x, y);
            if (y > 18 && y < 30)
                c = Hex(y == 19 || y == 29 ? "#8a5a2a" : "#f0e6cc");
            if (x == 3)
                c = Mix(c, Hex("#ffffff"), .45f);
            return c;
        }, Out);

        /// <summary>A plate with a mound of minced pork (100 g); <paramref name="amount"/> 0 leaves the plate bare.</summary>
        public static void MeatPlate(PixelCanvas a, float cx, float cy, float amount)
        {
            EggplantArt.Plate(a, cx, cy, 26, 12);
            if (amount <= 0)
                return;
            float rx = 15, ry = 6;
            for (int y = Mathf.FloorToInt(cy - ry * 2); y <= cy + ry; y++)
            for (int x = Mathf.FloorToInt(cx - rx); x <= cx + rx; x++)
            {
                float dx = (x + .5f - cx) / rx, dy = (y + .5f - cy) / (y < cy ? ry * 1.8f : ry);
                float e = dx * dx + dy * dy;
                if (e > 1 + (Hash(x, y) - .5f) * .3f)
                    continue;
                // Strands of mince: pink with pale fat worked through.
                float n = Vn(x / 1.6f + y * .7f, y / 1.2f);
                Color32 c = n > .7f ? Hex("#fbe4dc") : MeatRaw;
                a.Blend(x, y, Shade(c, .82f - dy * .14f - dx * .06f + (n < .3f ? -.14f : 0), x, y));
            }
        }

        /// <summary>A heap of diced onion or 애호박 (<paramref name="kind"/> 0 / 1) to sit inside a bowl.</summary>
        public static void DicePile(PixelCanvas a, float cx, float cy, float rx, float ry, int kind, int n)
        {
            if (ScenarioNextArt.Is(a, "A03") && kind == 1)
            {
                GangZucchiniArt.Heap(a, cx, cy - 2, GangZucchiniArt.ZucchiniPieces); return;
            }
            for (int i = 0; i < n; i++)
            {
                Vector2 p = Spot(cx, cy, rx, ry, i * 3 + kind * 101, 1);
                p.y -= (1 - Mathf.Abs(p.x - cx) / rx) * 3;
                Dice(a, p, kind == 0 ? OnionC : ZucC, kind == 0 ? OnionC : ZucSkin, i + kind * 50);
            }
        }

        /// <summary>
        /// An open tub of paste (된장 or 고추장): a plain cream plastic tub, the paste inside scooped at by the spoon.
        /// No label art.
        /// </summary>
        public static void Tub(PixelCanvas a, float cx, float cy, Color32 paste, float level)
        {
            const float rx = 17, ry = 7, depth = 13;
            a.Ellipse(cx + 3, cy + depth + 3, rx * .9f, ry * .5f, Rgba(0, 0, 0, .3f));
            for (int y = Mathf.FloorToInt(cy - ry - 1); y <= cy + depth + ry + 1; y++)
            for (int x = Mathf.FloorToInt(cx - rx - 1); x <= cx + rx + 1; x++)
            {
                float nx = (x + .5f - cx) / rx;
                float er = nx * nx + Sq((y + .5f - cy) / ry);
                float eb = nx * nx + Sq((y + .5f - cy - depth) / ry);
                bool body = er <= 1 || Mathf.Abs(nx) <= 1 && y + .5f >= cy && (y + .5f <= cy + depth || eb <= 1);
                if (!body)
                {
                    float ox = (x + .5f - cx) / (rx + 1);
                    if (ox * ox + Sq((y + .5f - cy) / (ry + 1)) <= 1 || Mathf.Abs(ox) <= 1 && y >= cy && (y <= cy + depth || ox * ox + Sq((y + .5f - cy - depth) / (ry + 1)) <= 1))
                        a.Blend(x, y, Out);
                    continue;
                }

                float ei = Sq((x + .5f - cx) / (rx - 2)) + Sq((y + .5f - cy - .5f) / (ry - 1.5f));
                Color32 c;
                if (ei <= 1)
                {
                    // The paste, scooped down on one side.
                    float scoop = Sq((x + .5f - cx - 5) / 6) + Sq((y + .5f - cy) / 3);
                    float light = .68f - (y - cy) / ry * .12f + (scoop < 1 ? -.18f : 0) + (Vn(x / 2f, y / 1.5f) - .5f) * .18f;
                    c = Shade(paste, light * Mathf.Lerp(.7f, 1, C01(level)), x, y);
                }
                else if (er <= 1)
                    c = Shade(Hex("#efe6d4"), .9f - nx * .2f, x, y);
                else
                    c = Shade(Hex("#e6dcc6"), .72f - nx * .3f + (Mathf.Abs(nx + .55f) < .08f ? .2f : 0), x, y);
                a.Blend(x, y, c);
            }
        }

        /// <summary>A little dish of 다진마늘.</summary>
        public static void GarlicDish(PixelCanvas a, float cx, float cy, float amount)
        {
            EggplantArt.Plate(a, cx, cy, 16, 8);
            if (amount <= 0)
                return;
            for (int i = 0; i < 40; i++)
            {
                float ang = Hash(i, 71) * Mathf.PI * 2, d = Mathf.Sqrt(Hash(73, i));
                int x = Mathf.RoundToInt(cx + Mathf.Cos(ang) * d * 8), y = Mathf.RoundToInt(cy - 1 + Mathf.Sin(ang) * d * 3 - (1 - d) * 2);
                a.Blend(x, y + 1, Hex("#c8b47a"));
                a.Blend(x, y, Shade(GarlicC, .8f + Hash(i, 2) * .15f, x, y));
            }
        }

        /// <summary>
        /// Half a block of tofu on a plate, breaking up as it is crushed: <paramref name="crush"/> 0 is the clean
        /// block, 1 a heap of fine crumbs.
        /// </summary>
        public static void TofuPlate(PixelCanvas a, float cx, float cy, float crush, bool gone)
        {
            EggplantArt.Plate(a, cx, cy, 30, 13);
            if (gone)
                return;
            float c = C01(crush);
            if (c < .2f)
            {
                // The clean half block: a top face and the front face, with the soft grain of tofu.
                int w = 30, d = 12, h = 12;
                int x0 = Mathf.RoundToInt(cx - w / 2f), y0 = Mathf.RoundToInt(cy - d - h / 2f + 2);
                a.FillRect(x0 - 1, y0 - 1, w + 2, d + h + 2, Out);
                for (int y = 0; y < d + h; y++)
                for (int x = 0; x < w; x++)
                {
                    bool top = y < d;
                    float light = top ? .9f - y * .01f : .66f - (y - d) * .015f;
                    if (Hash(x0 + x, y0 + y) < .08f)
                        light -= .06f;
                    a.Blend(x0 + x, y0 + y, Shade(TofuC, light, x0 + x, y0 + y));
                }

                // The first cracks from the hand.
                for (int k = 0; k < c * 60; k++)
                    a.Blend(x0 + 6 + k % 18, y0 + 3 + (k * 7) % 9, Hex("#d8d0c0"));
                return;
            }

            int n = Mathf.RoundToInt(30 + c * 40);
            for (int i = 0; i < n; i++)
            {
                float ang = Hash(i, 81) * Mathf.PI * 2, dd = Mathf.Sqrt(Hash(83, i));
                Vector2 p = new Vector2(Mathf.Round(cx + Mathf.Cos(ang) * dd * 18 - 1), Mathf.Round(cy - 3 + Mathf.Sin(ang) * dd * 6 - (1 - dd) * 5));
                TofuBit(a, p, c, TofuC, i);
            }
        }

        /// <summary>A dish of sliced 대파 and 청양고추, each taken in turn.</summary>
        public static void PaDish(PixelCanvas a, float cx, float cy, bool pa, bool chili)
        {
            EggplantArt.Plate(a, cx, cy, 26, 12);
            if (pa)
                for (int i = 0; i < 26; i++)
                {
                    Vector2 p = new Vector2(cx - 9 + (Hash(i, 3) - .5f) * 16, cy - 2 + (Hash(5, i) - .5f) * 8);
                    if (Hash(i, 5) < .55f)
                        OchazukeArt.Ring(a, p.x, p.y, i);
                    else
                        PaleRing(a, p.x, p.y, OchazukeArt.BulbC);
                }

            if (chili)
                for (int i = 0; i < (ScenarioNextArt.Is(a, "A03") ? GangCutArt.ChiliRings : 9); i++)
                    ChiliRing(a, cx + 10 + (Hash(i, 7) - .5f) * 10, cy - 2 + (Hash(9, i) - .5f) * 6);
        }

        /// <summary>A wooden spoon stirring: the bowl at (<paramref name="x"/>, <paramref name="y"/>), the handle up and to the right.</summary>
        public static void WoodSpoon(PixelCanvas a, float x, float y, float lean = 0)
        {
            Color32 wood = Hex("#c8945a");
            for (int i = 0; i < 40; i++)
            {
                float hx = x + 4 + i * (.7f + lean * .2f), hy = y - 2 - i * .9f;
                a.FillRect(Mathf.Round(hx) - 1, Mathf.Round(hy), 4, 1, Out);
                a.FillRect(Mathf.Round(hx), Mathf.Round(hy), 2, 1, Shade(wood, .78f - i * .004f, i, 0));
            }

            a.Ellipse(x, y, 6, 4, Out);
            a.Ellipse(x, y, 5, 3, Shade(wood, .7f, 0, 0));
            a.FillRect(Mathf.Round(x - 3), Mathf.Round(y - 2), 3, 1, Shade(wood, .9f, 0, 0));
        }
    }
}
