using UnityEngine;
using static FantasyClinaryArk.Px;

namespace FantasyClinaryArk
{
    /// <summary>How one block of 통삼겹살 looks at the moment: what has been done to it so far.</summary>
    internal struct PorkLook
    {
        public float Blanch;      // 0 raw … 1 blanched (grey-white, firm)
        public float Scum;        // grey 불순물 still stuck to it
        public float SkinSear;    // 껍질 굽기: 0 pale … 1 golden … 1.5 too dark
        public float SideSear;    // 겉면 굽기
        public float BraiseSkin;  // how deep the 간장 colour has gone into the skin side
        public float BraiseMeat;  // … and into the meat (bottom) side
        public float Gloss;       // 소스 윤기 from basting
        public float Char;        // burnt sugar
    }

    /// <summary>
    /// A07 동파육 drawn like the rest of the kitchen (pixel blocks lit from the top left, the shared outline): the
    /// 통삼겹살 block with its skin, fat and meat layers going from raw pink to blanched grey, golden skin and finally
    /// glossy mahogany; the braising liquid in the stock pot, the glass lid, the burner turned high or low, the
    /// 향채 and bottles that go in, and the plate.
    /// </summary>
    internal static class DongpoArt
    {
        public static readonly Vector2 Pot = new Vector2(UdonArt.PotX, UdonArt.PotY);
        private const float InnerRx = 58.5f, InnerRy = 35.5f;

        private static readonly Color32 SkinRaw = Hex("#f0d2b2"), SkinBlanch = Hex("#ebe0cf"), SkinGold = Hex("#dca65a"),
            SkinDeep = Hex("#a1602a"), Mahogany = Hex("#8c2e14"), CharC = Hex("#2b130b");
        private static readonly Color32 FatRaw = Hex("#fbf5ee"), FatBlanch = Hex("#f1ebe1"), FatSear = Hex("#ebcb93"), FatBraise = Hex("#f2bc68");
        private static readonly Color32 MeatRaw = Hex("#cf6668"), MeatBlanch = Hex("#c5ab9d"), MeatSear = Hex("#b27b4f"), MeatBraise = Hex("#54200f");
        private static readonly Color32 ScumC = Hex("#8d877c"), Cream = Hex("#fff6e4");
        private static readonly float[] Bayer =
            { 0, 8, 2, 10, 12, 4, 14, 6, 3, 11, 1, 9, 15, 7, 13, 5 };

        // ------------------------------------------------------------------ shading

        /// <summary>Five steps from shadow to highlight around one colour, picked with the kitchen's ordered dither.</summary>
        public static Color32 Shade(Color32 c, float light, int x, int y)
        {
            float v = Mathf.Clamp(light, 0, .999f) * 4;
            int b = (int)v;
            if (v - b > (Bayer[((y & 3) << 2) | (x & 3)] + .5f) / 16f)
                b++;
            switch (b)
            {
                case 0: return Mix(Scale(c, .5f), KitchenArt.Out, .2f);
                case 1: return Scale(c, .7f);
                case 2: return Scale(c, .86f);
                case 3: return c;
                default: return Mix(c, Cream, .32f);
            }
        }

        private static Color32 Cooked(Color32 raw, Color32 blanched, Color32 seared, Color32 braised, PorkLook l, float sear, float braise,
            float searMix)
        {
            Color32 c = Mix(raw, blanched, Mathf.Clamp01(l.Blanch));
            c = Mix(c, seared, Mathf.Clamp01(sear) * searMix);
            c = Mix(c, braised, Mathf.Clamp01(braise) * .92f);
            return Mix(c, CharC, Mathf.Clamp01(l.Char) * .7f);
        }

        private static Color32 Skin(PorkLook l, float sear, float braise)
        {
            Color32 c = Cooked(SkinRaw, SkinBlanch, SkinGold, Mahogany, l, sear, braise, .95f);
            if (sear > 1)
                c = Mix(c, SkinDeep, Mathf.Clamp01((sear - 1) * 2) * (1 - Mathf.Clamp01(braise)));
            return c;
        }

        private static Color32 Fat(PorkLook l, float sear, float braise) => Cooked(FatRaw, FatBlanch, FatSear, FatBraise, l, sear, braise * .9f, .6f);
        private static Color32 Meat(PorkLook l, float sear, float braise) => Cooked(MeatRaw, MeatBlanch, MeatSear, MeatBraise, l, sear, braise, .7f);

        // ------------------------------------------------------------------ the pork block

        /// <summary>
        /// One block of 통삼겹살 seen from the front and a little above: the rounded top face (the skin, or the meat
        /// side when it lies skin-down) and the front cut face showing the 껍질 · 비계 · 살코기 layers.
        /// <paramref name="sink"/> rows at the bottom of the front face are under the liquid and take its colour.
        /// </summary>
        public static void Block(PixelCanvas a, float cx, float cy, float w, float d, float h, PorkLook l, bool skinUp, int seed,
            float sink = 0, Color32? liquid = null)
        {
            int x0 = Mathf.RoundToInt(cx - w / 2), x1 = Mathf.RoundToInt(cx + w / 2) - 1;
            int y0 = Mathf.RoundToInt(cy - d / 2), yf = y0 + Mathf.Max(2, Mathf.RoundToInt(d));
            int hRows = Mathf.Max(2, Mathf.RoundToInt(h)), y1 = yf + hRows - 1;
            int sinkRows = Mathf.Clamp(Mathf.RoundToInt(sink), 0, hRows);
            bool hidden = sinkRows > 0 && !liquid.HasValue;
            if (hidden)
                y1 -= sinkRows;
            float half = Mathf.Max(1, (x1 - x0 + 1) / 2f);
            int r = Mathf.Clamp(Mathf.RoundToInt(w * .17f), 1, 6), rb = Mathf.Max(1, r / 2);
            int bulge = w > 18 ? 1 : 0;

            int TopY(int x)
            {
                float u = (x + .5f - cx) / half;
                return y0 - Mathf.RoundToInt(bulge * (1 - u * u));
            }

            bool Inside(int x, int y)
            {
                if (x < x0 || x > x1 || y > y1 || y < TopY(x))
                    return false;
                int left = x - x0, right = x1 - x, edge = Mathf.Min(left, right);
                int fromTop = y - y0, fromBottom = y1 - y;
                if (edge < r && fromTop < r && Sq(r - edge - .5f) + Sq(r - fromTop - .5f) > r * r)
                    return false;
                if (!hidden && edge < rb && fromBottom < rb && Sq(rb - edge - .5f) + Sq(rb - fromBottom - .5f) > rb * rb)
                    return false;
                return true;
            }

            for (int y = y0 - 2; y <= y1 + 1; y++)
            for (int x = x0 - 1; x <= x1 + 1; x++)
                if (!Inside(x, y) && (Inside(x - 1, y) || Inside(x + 1, y) || Inside(x, y - 1) || Inside(x, y + 1)) && !(hidden && y > y1))
                    a.Blend(x, y, KitchenArt.Out);

            float braiseFront = (l.BraiseSkin + l.BraiseMeat) / 2;
            float braiseTop = skinUp ? l.BraiseSkin : l.BraiseMeat;
            Color32 skinTop = Skin(l, l.SkinSear, l.BraiseSkin), meatTop = Meat(l, 0, l.BraiseMeat);
            Color32 skinF = Skin(l, Mathf.Max(l.SkinSear * .8f, l.SideSear * .6f), braiseFront);
            Color32 fatF = Fat(l, l.SideSear, braiseFront), meatF = Meat(l, l.SideSear, braiseFront);
            Color32 meatF2 = Mix(meatF, Fat(l, l.SideSear, braiseFront), .18f);

            for (int y = y0 - 1; y <= y1; y++)
            for (int x = x0; x <= x1; x++)
            {
                if (!Inside(x, y))
                    continue;
                float u = (x + .5f - cx) / half;
                Color32 c;
                float light;
                if (y < yf)
                {
                    // Top face: lit from the top left, rounding off at the edges.
                    int ty = TopY(x);
                    float v = (y - ty + .5f) / Mathf.Max(1, yf - ty);
                    light = .64f - u * .16f - v * .1f;
                    if (y == ty)
                        light += .14f;
                    if (x == x0)
                        light += .06f;
                    if (x == x1)
                        light -= .14f;
                    if (skinUp)
                    {
                        c = skinTop;
                        // Raw or seared skin shows pores and blisters; braised skin turns smooth and glassy.
                        float n = Hash(x + seed * 11, y * 13 + 5), rough = 1 - Mathf.Clamp01(braiseTop * 1.4f);
                        if (n < .07f * rough)
                            light -= .14f;
                        else if (l.SkinSear > .6f && n > 1 - .08f * rough)
                            light += .12f;
                    }
                    else
                    {
                        c = meatTop;
                        light += (Vn((x + seed) / 3f, y / 2f) - .5f) * .14f;
                    }

                    // Glaze: the top lifts a little, a thin bright line runs along the back edge, and one glint
                    // sits near the top-left corner.
                    if (l.Gloss > 0)
                    {
                        light += .08f * l.Gloss * (1 - v);
                        int row = y - ty;
                        if (row == 1 && u > -.75f && u < .35f)
                            c = Mix(c, Cream, .5f * l.Gloss);
                        if (row == 2 && u > -.7f && u < -.45f)
                            c = Mix(c, Cream, .75f * l.Gloss);
                    }
                }
                else
                {
                    // Front cut face: the layers, from the skin down (or up, when it lies skin-down).
                    float t = (y - yf + .5f) / hRows;
                    float wave = Mathf.Sin(x * .4f + seed) * .03f + (Vn(x / 5f + seed, 2) - .5f) * .06f;
                    float s = skinUp ? t + wave : 1 - t + wave;
                    bool meat = false;
                    if (s < .1f)
                        c = skinF;
                    else if (s < .29f)
                        c = fatF;
                    else if (s < .52f)
                    {
                        c = meatF;
                        meat = true;
                    }
                    else if (s < .62f)
                        c = fatF;
                    else
                    {
                        c = meatF2;
                        meat = true;
                    }

                    light = .5f - u * .15f - t * .16f + (meat ? -.04f : c.r == fatF.r && c.g == fatF.g ? .16f : .06f);
                    if (y == yf)
                        light += .2f;
                    else if (y == yf + 1)
                        light += .07f;
                    if (x == x0)
                        light += .06f;
                    if (x == x1)
                        light -= .12f;
                    if (meat && Hash(x * 5 + seed, y / 2) < .16f)
                        light -= .1f;
                    if (l.Gloss > 0 && u > -.85f && u < -.6f)
                        light += .14f * l.Gloss;
                    // Glaze running down from the top edge in a few drips.
                    if (l.Gloss > .3f)
                    {
                        int col = x - x0;
                        float drip = Hash(col / 2 + seed * 3, 41);
                        if (drip > .62f && t < .12f + (drip - .62f) * 1.6f)
                        {
                            c = Mix(c, Mahogany, .55f * l.Gloss);
                            light += (col & 1) == 0 ? .12f : 0;
                        }
                    }
                    if (y == y1 && !hidden)
                        light -= .12f;
                    if (liquid.HasValue && y > y1 - sinkRows)
                    {
                        // Under the liquid: the colour of the liquid over the meat, a bright line at the surface.
                        c = Mix(c, liquid.Value, .62f);
                        if (y == y1 - sinkRows + 1)
                        {
                            c = Mix(liquid.Value, Cream, .4f);
                            light = .6f;
                        }
                    }
                }

                c = ScenarioNextArt.Pork(a, c, (x - x0 + .5f) / Mathf.Max(1, x1 - x0 + 1), (y - y0 + .5f) / Mathf.Max(1, d + hRows), l, skinUp);
                c = ScenarioThirdArt.Pork(a, c, (x - x0 + .5f) / Mathf.Max(1, x1 - x0 + 1), (y - y0 + .5f) / Mathf.Max(1, d + hRows), l);
                if ((ScenarioNextArt.Is(a, "A07") || ScenarioThirdArt.Is(a, "A13")) && liquid.HasValue && y > y1 - sinkRows) c = Mix(c, liquid.Value, .62f);
                if (l.Scum > 0 && Hash(x * 3 + seed * 5, y * 5 + 1) < l.Scum * .22f)
                    c = Mix(c, ScumC, .7f);
                // Cel-shaded: each surface sits on clean bands of its ramp, no dither noise on the layers.
                a.Blend(x, y, Shade(c, Mathf.Floor(Mathf.Clamp(light, 0, .999f) * 4) / 4f + .001f, x, y));
            }
        }

        /// <summary>Block sizes in pixels for a piece <paramref name="cm"/> wide at <paramref name="ppcm"/> pixels per cm.</summary>
        public static void Size(float cm, float ppcm, out float w, out float d, out float h)
        {
            w = cm * ppcm;
            d = 4.6f * ppcm * .42f;
            h = 4.2f * ppcm * .78f;
        }

        // ------------------------------------------------------------------ pot, liquid, lid, flame

        /// <summary>The braising liquid: water browned by 간장 and darkened by 노추, thicker and glossier as it reduces.</summary>
        public static Color32 SauceColor(float soyMl, float darkMl, float thick)
        {
            Color32 water = UdonArt.WaterR[3];
            float t = Mathf.Pow(Mathf.Clamp01((soyMl + darkMl * 2.5f) / 115f), .6f);
            Color32 c = Mix(water, Hex("#8a4d1d"), t);
            c = Mix(c, Hex("#3a1a0c"), Mathf.Clamp01(darkMl / 15f) * .5f * t);
            return Mix(c, Hex("#3b170a"), Mathf.Clamp01(thick) * .45f);
        }

        public static float LiquidTop(float ml) => Pot.y + 1 + (1 - Mathf.Clamp01(ml / 650f)) * 14;

        /// <summary>The liquid in the pot; <paramref name="boil"/> 0 still … 1 a rolling boil.</summary>
        public static void Liquid(PixelCanvas a, float ml, Color32 color, float thick, float boil, float time)
        {
            if (ml < 5)
                return;
            float level = Mathf.Clamp01(ml / 650f);
            float cy = LiquidTop(ml), rx = 58 * (.84f + .16f * level), ry = 35 * (.84f + .16f * level);
            for (int y = Mathf.FloorToInt(cy - ry); y <= cy + ry; y++)
            for (int x = Mathf.FloorToInt(Pot.x - rx); x <= Pot.x + rx; x++)
            {
                float nx = (x + .5f - Pot.x) / rx, ny = (y + .5f - cy) / ry, e = nx * nx + ny * ny;
                if (e > 1 || Sq((x + .5f - Pot.x) / InnerRx) + Sq((y + .5f - Pot.y - 1) / InnerRy) > 1)
                    continue;
                float ripple = (Vn(x / 6f + time * (.5f + boil), y / 3f) - .5f) * (.2f - thick * .1f);
                float l = .5f - nx * .1f - ny * .14f + ripple;
                if (e > .5f && e < .5f + .14f + thick * .12f && nx < -.1f && ny < 0)
                    l += .22f + thick * .1f;
                if (e > .86f)
                    l -= .14f;
                a.Blend(x, y, Shade(color, l, x, y));
            }

            // Bubbles: small and quick in a boil, big and lazy in a thick glaze.
            int count = Mathf.RoundToInt(10 * boil);
            for (int i = 0; i < count; i++)
            {
                float speed = Lerp(1.3f, .5f, thick), clock = time * speed + i * .37f, phase = clock % 1;
                int cycle = Mathf.FloorToInt(clock);
                float bx = Mathf.Round(Pot.x + (Hash(i, cycle) - .5f) * rx * 1.5f), by = Mathf.Round(cy + (Hash(cycle, i + 9) - .5f) * ry * 1.3f);
                if (Sq((bx - Pot.x) / rx) + Sq((by - cy) / ry) > .8f)
                    continue;
                Color32 rim = Mix(color, Cream, .45f);
                int r = thick > .5f ? 2 : 1;
                if (phase < .55f)
                    a.FillRect(bx, by, r, 1, rim, .7f);
                else if (phase < .8f)
                {
                    a.FillRect(bx - r, by, 1, 1, rim, .8f);
                    a.FillRect(bx + r, by, 1, 1, rim, .8f);
                    a.FillRect(bx - r + 1, by - 1, 2 * r - 1, 1, rim, .8f);
                    a.FillRect(bx - r + 1, by + 1, 2 * r - 1, 1, Scale(color, .7f), .6f);
                }
            }
        }

        /// <summary>Grey foam (불순물) gathered on boiling water, more the longer the meat is in.</summary>
        public static void Foam(PixelCanvas a, float ml, float amount, float time)
        {
            if (amount <= 0)
                return;
            float cy = LiquidTop(ml);
            int count = Mathf.RoundToInt(70 * Mathf.Clamp01(amount));
            for (int i = 0; i < count; i++)
            {
                float ang = Hash(i, 13) * Mathf.PI * 2 + time * .1f, r = .35f + Hash(i, 17) * .55f;
                float x = Pot.x + Mathf.Cos(ang) * 50 * r, y = cy + Mathf.Sin(ang) * 30 * r;
                a.Ellipse(x, y, 1.5f + Hash(i, 19) * 2, 1 + Hash(i, 23), Hash(i, 29) < .5f ? Hex("#b9b2a4") : Hex("#9a9284"));
            }
        }

        /// <summary>A glass lid with a steel rim and black knob; fogged inside while it simmers.</summary>
        public static void Lid(PixelCanvas a, float lift, float tilt, float fog, float time)
        {
            float cx = Pot.x + tilt * 8, cy = Pot.y - 2 - lift;
            const float rx = 63, ry = 38;
            for (int y = Mathf.FloorToInt(cy - ry - 8); y <= cy + ry; y++)
            for (int x = Mathf.FloorToInt(cx - rx); x <= cx + rx; x++)
            {
                float nx = (x + .5f - cx) / rx, ny = (y + .5f - cy) / ry, e = nx * nx + ny * ny;
                // The dome bulges up: shift the ellipse test upward towards the middle.
                float dome = (1 - Mathf.Min(1, nx * nx)) * 6 / ry;
                float e2 = nx * nx + Sq(ny + dome * (1 - Mathf.Abs(ny)));
                if (e > 1)
                    continue;
                if (e > .9f)
                {
                    a.Blend(x, y, Sh(KitchenArt.Steel, .78f - nx * .35f - ny * .2f, x, y));
                    continue;
                }

                if (e > .86f)
                {
                    a.Blend(x, y, KitchenArt.Out, .6f);
                    continue;
                }

                a.Blend(x, y, new Color32(222, 238, 242, 255), .1f + fog * .2f);
                // Highlight arc top left.
                if (e2 > .45f && e2 < .58f && nx < -.2f && ny < -.1f)
                    a.Blend(x, y, Color.white, .45f);
                // Condensation.
                if (fog > 0 && Hash(x * 3, y * 7) < .05f * fog)
                    a.Blend(x, y, Color.white, .5f);
            }

            // Knob.
            a.FillRect(cx - 2, cy - 7, 4, 4, KitchenArt.Steel[2]);
            a.Ellipse(cx, cy - 9, 6, 3, KitchenArt.Out);
            a.Ellipse(cx, cy - 9.5f, 5, 2.2f, Hex("#2b2b33"));
            a.FillRect(cx - 3, cy - 11, 3, 1, Hex("#5a5a66"));
        }

        /// <summary>The burner flames: <paramref name="level"/> 0 off, ~.35 약불 (small blue tips), 1 강불.</summary>
        public static void Flames(PixelCanvas a, float time, float level)
        {
            if (level <= 0)
                return;
            Vector2 c = Stove.Center;
            a.Ellipse(c.x, c.y + 6, 112, 76, Rgba(255, 140, 50, .07f * level));
            a.Ellipse(c.x + 4, c.y + 16, 84, 54, Rgba(10, 6, 6, .45f));
            const int flames = 18;
            for (int i = 0; i < flames; i++)
            {
                float angle = Mathf.PI * (.08f + .84f * i / (flames - 1));
                float ex = c.x + Mathf.Cos(angle) * 82, ey = c.y + 2 + Mathf.Sin(angle) * 57;
                int h = level < .5f ? 1 + (Hash(i, Mathf.FloorToInt(time * 10)) > .6f ? 1 : 0)
                    : 2 + (Mathf.Sin(time * 22 + i * 1.7f) > 0 ? 1 : 0) + (int)(Hash(i, Mathf.FloorToInt(time * 12)) * 2);
                for (int k = 0; k < h; k++)
                    a.FillRect(Mathf.Round(ex + Mathf.Cos(angle) * k), Mathf.Round(ey + Mathf.Sin(angle) * k), 2, 1,
                        Hex(k == 0 ? "#6ab8ff" : level < .5f ? "#9fd0ff" : k < h - 1 ? "#ffd166" : "#ff7b2e"));
            }
        }

        // Where the four blocks sit in the pot (relative to the liquid's centre), back to front.
        public static readonly Vector2[] PotSpots = { new Vector2(-19, -10), new Vector2(15, -12), new Vector2(-14, 8), new Vector2(19, 6) };

        // ------------------------------------------------------------------ 향채, bottles, spoons

        private static PixelSprite anise, gingerKnob, darkSoy, mirin, sugarBowl;

        /// <summary>팔각: an eight-pointed brown star pod with a seed in each point.</summary>
        public static PixelSprite Anise => anise ??= Make(15, 13, (x, y) =>
        {
            float X = x + .5f - 7.5f, Y = (y + .5f - 6.5f) * 1.15f;
            float r = Mathf.Sqrt(X * X + Y * Y), ang = Mathf.Atan2(Y, X);
            float spike = 2.6f + 4.4f * Mathf.Pow(Mathf.Abs(Mathf.Cos(ang * 4)), 2.2f);
            if (r > spike)
                return None;
            float light = .6f - X * .04f - Y * .05f;
            if (r < 2)
                return Sh(UdonArt.Char, .25f, x, y);
            bool seed = Mathf.Abs(Mathf.Cos(ang * 4)) > .9f && r > 3 && r < 5;
            return seed ? Hex("#c48a4a") : Sh(Ramp("#3a1a0e", "#5c2c16", "#7e4122", "#a05a32"), light, x, y);
        }, KitchenArt.Out);

        /// <summary>A knob of 생강: knobbly tan skin.</summary>
        public static PixelSprite GingerKnob => gingerKnob ??= Make(26, 16, (x, y) =>
        {
            float X = x + .5f - 13, Y = y + .5f - 9;
            float lobes = Sq(X / 12) + Sq(Y / 6) - .18f * Mathf.Sin(X * .7f) - (X > 3 && Y < -1 ? .4f * Mathf.Exp(-Sq((X - 7) / 3)) : 0);
            if (lobes > 1)
                return None;
            float light = .65f - X * .02f - Y * .07f + (Hash(x, y) - .5f) * .1f;
            return Sh(Ramp("#7a5228", "#a0723c", "#c49a5c", "#dcbc82"), light, x, y);
        }, KitchenArt.Out);

        /// <summary>A slice of 생강: pale yellow middle, tan rim.</summary>
        public static void GingerSlice(PixelCanvas a, float x, float y, float braise = 0)
        {
            Color32 rim = Mix(Hex("#b98a4c"), Hex("#6a3a1c"), braise), mid = Mix(Hex("#f0dc9a"), Hex("#b98142"), braise);
            a.Ellipse(x, y, 4, 2.6f, KitchenArt.Out);
            a.Ellipse(x, y, 3.3f, 2, rim);
            a.Ellipse(x - .3f, y - .2f, 2.4f, 1.4f, mid);
            a.FillRect(Mathf.Round(x - 1), Mathf.Round(y - 1), 1, 1, Mix(mid, Cream, .5f));
        }

        private static PixelSprite BottleOf(Color32[] glass, Color32[] cap, Color32 label, bool clear) => Make(20, 50, (x, y) =>
        {
            const float cx = 10;
            float ax = Mathf.Abs(x + .5f - cx);
            float hw = y <= 6 ? 3.5f : y <= 14 ? 2.5f : y <= 20 ? 2.5f + (y - 14) * 1.05f : 8.6f;
            if (y < 1 || y > 48 || ax > hw || (y >= 47 && ax > hw - 1))
                return None;
            float u = (x + .5f - (cx - hw)) / (2 * hw);
            if (y <= 6)
                return Sh(cap, .85f - u * .6f + (y == 1 ? .1f : 0), x, y);
            if (y >= 26 && y <= 38 && u > .08f && u < .92f)
                return y == 26 || y == 38 ? Scale(label, .7f) : Mix(label, Cream, .3f - u * .3f);
            if (u > .16f && u < .27f && y > 8)
                return Hex("#e9e2d8");
            Color32 c = Sh(glass, .95f - u * .8f, x, y);
            return clear && y < 22 ? Mix(c, Cream, .35f) : c;
        }, KitchenArt.Out);

        /// <summary>노추: nearly black, thick soy in a squat bottle with a black cap.</summary>
        public static PixelSprite DarkSoy => darkSoy ??= BottleOf(Ramp("#0b0605", "#1a0d08", "#2c160d", "#44241a"), Ramp("#121216", "#25252d", "#40404c"),
            Hex("#c9a46a"), false);

        /// <summary>맛술: pale gold in clear glass with a gold cap.</summary>
        public static PixelSprite Mirin => mirin ??= BottleOf(Ramp("#8a6a2a", "#b48f3e", "#d4b25a", "#ecd48a"), Ramp("#7a5a1a", "#a8842c", "#d4b04a"),
            Hex("#e8e0d0"), true);

        /// <summary>A small bowl of 설탕.</summary>
        public static PixelSprite SugarBowl => sugarBowl ??= Make(46, 32, (x, y) =>
        {
            Color32 c = FriedRiceArt.EmptyBowl.Px[y * 46 + x];
            if (c.a == 0)
                return None;
            float X = x + .5f - 23, Y = y + .5f - 9;
            if (Sq(X / 17) + Sq(Y / 5) < 1 && Y > -4)
                return Hash(x, y) > .7f ? Color.white : Hash(x, y) > .3f ? Hex("#f1ece4") : Hex("#d9d2c6");
            return c;
        });

        /// <summary>A tablespoon (큰술) held over the pot, its bowl full of <paramref name="fill"/>.</summary>
        public static void Spoon(PixelCanvas a, float x, float y, Color32 fill, float tip, bool crystals = false)
        {
            float r = -tip * .9f;
            // Handle.
            for (int i = 0; i < 30; i++)
            {
                float hx = x + 8 + i * Mathf.Cos(r), hy = y - 1 + i * Mathf.Sin(r) - i * .45f;
                a.FillRect(Mathf.Round(hx), Mathf.Round(hy) - 1, 2, 1, KitchenArt.Out);
                a.FillRect(Mathf.Round(hx), Mathf.Round(hy), 2, 2, Sh(KitchenArt.Steel, .82f - i * .012f, i, 0));
                a.FillRect(Mathf.Round(hx), Mathf.Round(hy) + 2, 2, 1, KitchenArt.Out);
            }

            a.Ellipse(x, y, 10, 6, KitchenArt.Out);
            a.Ellipse(x, y, 9, 5.2f, KitchenArt.Steel[2]);
            a.Ellipse(x, y - .6f, 8, 4.2f, KitchenArt.Steel[4]);
            if (tip < .6f)
            {
                a.Ellipse(x, y + .2f, 6.6f, 3.3f, crystals ? Hex("#f4f0ea") : fill);
                a.FillRect(Mathf.Round(x - 4), Mathf.Round(y - 2), 3, 1, crystals ? Color.white : Mix(fill, Cream, .45f));
            }
            a.FillRect(Mathf.Round(x - 6), Mathf.Round(y - 4), 4, 1, KitchenArt.Steel[5]);
        }

        // ------------------------------------------------------------------ plate, egg

        private static PixelSprite smallDish, bigDish;

        /// <summary>The serving dish: a shallow cream-glazed oval with a blue band, at the counter's size and the result screen's.</summary>
        public static PixelSprite Dish(bool big) => big ? bigDish ??= DishSprite(176, 74) : smallDish ??= DishSprite(110, 48);

        private static PixelSprite DishSprite(int w, int h) => Make(w, h, (x, y) =>
        {
            float X = x + .5f - w / 2f, Y = y + .5f - h * .45f;
            float rx = w / 2f - 1, ry = h * .42f;
            float e = Sq(X / rx) + Sq(Y / ry);
            if (e > 1)
            {
                // Foot / side under the rim.
                float side = Sq(X / (rx * .92f)) + Sq((Y - h * .1f) / ry);
                return side <= 1 && Y > 0 ? Sh(KitchenArt.Ceram, .42f - X / rx * .1f, x, y) : None;
            }
            float well = Sq(X / (rx - 9)) + Sq((Y + 1) / (ry - 6));
            if (well <= 1)
                return Sh(KitchenArt.Ceram, .66f - X / rx * .08f + Y / ry * .14f, x, y);
            float band = Sq(X / (rx - 3)) + Sq(Y / (ry - 2));
            if (band <= 1 && band > .86f)
                return Sh(KitchenArt.Blue, .6f - X / rx * .2f, x, y);
            return Sh(KitchenArt.Ceram, (Y < 0 ? .95f : .78f) - X / rx * .12f, x, y);
        }, KitchenArt.Out);

        /// <summary>Half a 삶은계란, cut face up, the white stained by the sauce.</summary>
        public static void EggHalf(PixelCanvas a, float x, float y, float scale, float soy, int seed)
        {
            float rx = 7 * scale, ry = 4.6f * scale;
            Color32 white = Mix(Hex("#f6efe2"), Hex("#b5763c"), soy * .55f);
            a.Ellipse(x, y + 1, rx + 1, ry + 1, KitchenArt.Out);
            a.Ellipse(x, y + 1, rx, ry, Mix(white, Hex("#8a4a20"), soy * .6f));
            a.Ellipse(x, y, rx, ry - .5f, white);
            a.Ellipse(x - .5f, y, rx * .52f, ry * .55f, Hex("#e8a52a"));
            a.Ellipse(x - .8f, y - .4f, rx * .38f, ry * .36f, Hex("#f6c64a"));
            a.FillRect(Mathf.Round(x - rx * .6f), Mathf.Round(y - ry * .5f), Mathf.Max(1, Mathf.Round(rx * .3f)), 1, Cream);
        }

        /// <summary>A pool of glaze on the plate.</summary>
        public static void Pool(PixelCanvas a, float x, float y, float rx, float ry, Color32 sauce, float gloss)
        {
            for (int py = Mathf.FloorToInt(y - ry); py <= y + ry; py++)
            for (int px = Mathf.FloorToInt(x - rx); px <= x + rx; px++)
            {
                float nx = (px + .5f - x) / rx, ny = (py + .5f - y) / ry;
                float wob = 1 + .08f * Mathf.Sin(Mathf.Atan2(ny, nx) * 3 + x);
                float e = nx * nx + ny * ny;
                if (e > wob * wob)
                    continue;
                float l = .42f - nx * .08f - ny * .1f;
                if (e > .3f && e < .42f && nx < 0 && ny < 0)
                    l += .35f * gloss;
                a.Blend(px, py, Shade(sauce, l, px, py), .95f);
            }
        }
    }
}
