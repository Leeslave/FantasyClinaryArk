using UnityEngine;
using static FantasyClinaryArk.Px;

namespace FantasyClinaryArk
{
    /// <summary>Everything on one pizza at the moment, from the bare dough to the second bake.</summary>
    internal struct PizzaLook
    {
        public float[] Radii;    // 8 radial stretches (1 = even), so a badly stretched base is lopsided
        public float Mayo;       // 갈릭마요 coverage 0-1 (past ~1 it smears onto the rim)
        public float Torch;      // 토치 그을림 0 … .5 약간 … 1 탐
        public float Bake1;      // 1차 굽기: 0 raw … 1 set and pale gold … 1.5 brown
        public float Tomato;     // coverage
        public float Onion;      // handfuls
        public float MozzLight;  // 모짜렐라 약간 (handfuls)
        public int Pepperoni;
        public float Mozz;       // 모짜렐라 덮기 coverage
        public float Bake2;      // 2차 굽기: 0 … 1 melted with golden spots … 1.4 burnt
    }

    /// <summary>
    /// A29 피자 drawn like the rest of the kitchen: the bowl of 강력분 with its three holes, the dough from shaggy
    /// lumps to a smooth risen ball, the stretched base with its raised rim, the 갈릭마요 and its torched spots,
    /// tomato sauce, onion, mozzarella and pepperoni, all browning with each bake.
    /// </summary>
    internal static class PizzaArt
    {
        private static readonly Color32 Out = KitchenArt.Out, Cream = Hex("#fff6e4");
        private static readonly Color32[] Flour = Ramp("#cfc6b6", "#e2dace", "#efe9df", "#f8f4ec", "#fffdf8");
        private static readonly Color32[] DoughR = Ramp("#b39a74", "#d2bb92", "#e6d3ad", "#f1e3c6", "#faf1de");
        private static readonly Color32 Crust1 = Hex("#e8c88c"), Crust2 = Hex("#cf913f"), Crust3 = Hex("#8d4f1e"), Burnt = Hex("#3a2010");
        private static readonly Color32 MayoC = Hex("#fbe9a4"), TorchC = Hex("#b8783a"), SauceC = Hex("#b5301c"), OnionC = Hex("#ece2c6");
        private static readonly Color32 MozzC = Hex("#fbf8ee"), MeltC = Hex("#f6e4a4"), PepC = Hex("#b4301f"), PepDark = Hex("#6e1810");

        public static Color32 Shade(Color32 c, float light, int x, int y) => DongpoArt.Shade(c, light, x, y);

        // ------------------------------------------------------------------ bowl of flour, dough

        /// <summary>
        /// The 강력분 heaped in the mixing bowl, with up to three finger holes and what has been put in them
        /// (white sugar, tan yeast, a pinch of salt). <paramref name="mixed"/> 0-1 turns it into shaggy dough.
        /// </summary>
        public static void FlourMound(PixelCanvas a, float cx, float cy, int holes, float salt, float sugar, float yeast, float wet, float mixed)
        {
            const float rx = 50, ry = 26;
            for (int y = Mathf.FloorToInt(cy - ry - 8); y <= cy + ry; y++)
            for (int x = Mathf.FloorToInt(cx - rx); x <= cx + rx; x++)
            {
                float nx = (x + .5f - cx) / rx, ny = (y + .5f - cy) / ry;
                float h = 1 - nx * nx - Mathf.Max(0, ny) * ny * 1.1f;  // mound height
                float top = -(h > 0 ? h : 0) * 8;
                float e = nx * nx + Sq((y + .5f - cy - top * .4f) / ry);
                if (e > 1)
                    continue;
                float light = .82f - nx * .28f - ny * .2f - e * .22f + (Hash(x, y) - .5f) * .1f;
                if (e > .9f)
                    light -= .18f;
                Color32 c = Shade(Flour[3], light, x, y);
                if (wet > 0 && Vn(x / 5f, y / 3f) < wet * .9f)
                    c = Shade(DoughR[2], light - .1f, x, y);
                if (mixed > 0 && Vn(x / 4f + 7, y / 3f) < mixed)
                    c = Shade(DoughR[3], light - .05f + (Vn(x / 2f, y / 2f) - .5f) * .3f, x, y);
                a.Blend(x, y, c);
            }

            if (mixed > .5f)
                return;
            Vector2[] spots = HoleSpots(cx, cy);
            for (int i = 0; i < holes && i < 3; i++)
            {
                Vector2 h = spots[i];
                a.Ellipse(h.x, h.y, 8, 4.2f, Hex("#c9bea8"));
                a.Ellipse(h.x, h.y + .5f, 6.5f, 3.2f, Hex("#a89a82"));
                a.Ellipse(h.x + .5f, h.y + 1.2f, 4.5f, 2, Hex("#8e8068"));
                a.FillRect(Mathf.Round(h.x - 6), Mathf.Round(h.y + 3), 12, 1, Flour[4]);
                float amount = i == 0 ? salt : i == 1 ? sugar : yeast;
                int grains = Mathf.RoundToInt(Mathf.Clamp01(amount) * 18);
                for (int g = 0; g < grains; g++)
                {
                    float gx = h.x + (Hash(g, i * 7) - .5f) * 8 * Mathf.Sqrt(Mathf.Clamp01(amount)), gy = h.y + (Hash(g, i * 7 + 3) - .5f) * 3;
                    Color32 col = i == 1 ? (g % 3 == 0 ? Hex("#ffffff") : Hex("#e8e4dc")) : i == 2 ? (g % 2 == 0 ? Hex("#b08a52") : Hex("#8a6838"))
                        : Hex("#f4f4f8");
                    a.FillRect(Mathf.Round(gx), Mathf.Round(gy), 1, 1, col);
                }
            }
        }

        public static Vector2[] HoleSpots(float cx, float cy) =>
            new[] { new Vector2(cx - 24, cy - 6), new Vector2(cx, cy - 10), new Vector2(cx + 24, cy - 6) };

        /// <summary>
        /// A ball of dough: lumpy and floury at <paramref name="smooth"/> 0, satin-smooth at 1, swollen by
        /// <paramref name="rise"/> (1 = as kneaded, 2 = doubled). <paramref name="squash"/> flattens it while kneading.
        /// </summary>
        public static void DoughBall(PixelCanvas a, float cx, float cy, float size, float smooth, float rise, float squash, int seed,
            float clipLo = -1e6f, float clipHi = 1e6f)
        {
            float s = size * Mathf.Pow(Mathf.Max(.5f, rise), .45f);
            float rx = s * (1 + squash * .35f), ry = s * .62f * (1 - squash * .3f);
            if (clipLo < -1e5f && clipHi > 1e5f)
                a.Ellipse(cx + 2, cy + ry * .7f, rx * .95f, ry * .4f, Rgba(0, 0, 0, .22f));
            for (int y = Mathf.FloorToInt(cy - ry - 3); y <= cy + ry + 2; y++)
            for (int x = Mathf.FloorToInt(cx - rx - 3); x <= cx + rx + 3; x++)
            {
                // A cut piece: only the part between the cut lines, with an outline and the paler inside showing.
                if (x < clipLo - 1 || x > clipHi + 1)
                    continue;
                float nx = (x + .5f - cx) / rx, ny = (y + .5f - cy) / ry;
                float ang = Mathf.Atan2(ny, nx);
                float lump = (1 - smooth) * (.16f * Vn(ang * 2.2f + seed, seed) + .1f * Hash((int)(ang * 6) + seed, 3)) - (1 - smooth) * .1f;
                float e = nx * nx + ny * ny;
                float edge = 1 + lump;
                if (e > edge * edge)
                {
                    if (e < Sq(edge + .08f))
                        a.Blend(x, y, Out);
                    continue;
                }

                if (x < clipLo || x > clipHi)
                {
                    a.Blend(x, y, Out);
                    continue;
                }

                float light = .74f - nx * .2f - ny * .26f - e * .12f;
                if (x < clipLo + 2 || x > clipHi - 2)
                    light += .1f;
                if (e < .18f && nx < 0 && ny < 0)
                    light += .12f * smooth;
                light += (1 - smooth) * (Vn(x / 2.5f + seed, y / 2.5f) - .5f) * .4f;
                Color32 c = Shade(DoughR[3], light, x, y);
                // Flour dust left on a shaggy dough.
                if ((1 - smooth) > .2f && Hash(x * 3 + seed, y * 5) < (1 - smooth) * .12f)
                    c = Flour[4];
                a.Blend(x, y, c);
            }
        }

        /// <summary>Cling film stretched over the bowl, domed up by the rising dough.</summary>
        public static void Wrap(PixelCanvas a, float cx, float cy, float rx, float ry, float dome)
        {
            for (int y = Mathf.FloorToInt(cy - ry - dome); y <= cy + ry; y++)
            for (int x = Mathf.FloorToInt(cx - rx); x <= cx + rx; x++)
            {
                float nx = (x + .5f - cx) / rx;
                float lift = dome * Mathf.Max(0, 1 - nx * nx);
                float ny = (y + .5f - cy + lift * (1 - Mathf.Clamp01((y - cy) / ry))) / ry;
                float e = nx * nx + ny * ny;
                if (e > 1)
                    continue;
                a.Blend(x, y, Hex("#e8f2f6"), .12f);
                if (e > .55f && e < .62f && nx < -.1f && ny < 0 || e > .2f && e < .23f && nx > .2f && ny < 0)
                    a.Blend(x, y, Color.white, .5f);
            }
        }

        // ------------------------------------------------------------------ the pizza

        private static float Radius(float[] radii, float ang)
        {
            if (radii == null || radii.Length == 0)
                return 1;
            float t = (ang / (Mathf.PI * 2) + 1) % 1 * radii.Length;
            int i = (int)t;
            float f = t - i;
            f = f * f * (3 - 2 * f);
            return Mathf.Lerp(radii[i % radii.Length], radii[(i + 1) % radii.Length], f);
        }

        private static Color32 Bake(Color32 c, float bake)
        {
            if (bake <= 0)
                return c;
            if (bake < 1)
                return Mix(c, Crust1, bake * .7f);
            if (bake < 1.6f)
                return Mix(Mix(c, Crust1, .7f), Crust2, (bake - 1) / .6f);
            return Mix(Crust2, Burnt, Mathf.Clamp01((bake - 1.6f) / .6f));
        }

        /// <summary>
        /// The pizza seen from the counter (ry ≈ .62 rx) or through the oven glass (ry ≈ .25 rx): the base with
        /// its raised rim, then every layer in the order the recipe puts them on.
        /// </summary>
        public static void Pizza(PixelCanvas a, float cx, float cy, float rx, float ry, PizzaLook l, float time = 0)
        {
            // Crust goes pale gold in the first bake and golden brown by the end of the second.
            float bakeRim = l.Bake1 * .55f + l.Bake2 * .8f, bakeIn = l.Bake1 * .35f + l.Bake2 * .35f;
            float flat = ry / rx;
            float thick = Mathf.Max(1, rx * .045f) * (flat < .4f ? .6f : 1);
            float mean = 0;
            if (l.Radii != null && l.Radii.Length > 0)
            {
                foreach (float r0 in l.Radii)
                    mean += r0;
                mean /= l.Radii.Length;
            }
            else
                mean = 1;

            float melt = Mathf.Clamp01(l.Bake2 * 1.4f), pool = Mathf.SmoothStep(0, 1, Mathf.InverseLerp(.3f, .7f, melt));
            float cheese = l.MozzLight * .15f + l.Mozz;
            a.Ellipse(cx + 2, cy + thick + 2, rx * mean * 1.02f, ry * mean * 1.02f, Rgba(0, 0, 0, .25f));
            for (int y = Mathf.FloorToInt(cy - ry * 1.3f - 2); y <= cy + ry * 1.3f + thick + 2; y++)
            for (int x = Mathf.FloorToInt(cx - rx * 1.3f - 2); x <= cx + rx * 1.3f + 2; x++)
            {
                float dx = (x + .5f - cx) / rx, dy = (y + .5f - cy) / ry;
                float ang = Mathf.Atan2(dy, dx), r = Mathf.Sqrt(dx * dx + dy * dy);
                float R = Radius(l.Radii, ang) * (1 + .03f * Mathf.Sin(ang * 5 + 1.3f));
                // The side of the base under the top surface.
                float dyS = (y + .5f - cy - thick) / ry, rS = Mathf.Sqrt(dx * dx + dyS * dyS);
                if (r > R)
                {
                    if (rS <= R && dy > 0)
                        a.Blend(x, y, Shade(Bake(DoughR[2], bakeRim * 1.1f), .38f - dx * .1f, x, y));
                    else if (rS <= R + .03f || r <= R + .03f)
                        a.Blend(x, y, Out);
                    continue;
                }

                float rr = r / R;  // 0 centre … 1 edge of this base
                float light = .62f - dx * .12f - dy * .14f;
                Color32 c;
                if (rr > .86f)
                {
                    // Raised crust: lit on its outer top-left slope, a shadow line on the inside.
                    float slope = (rr - .86f) / .14f;
                    light += (slope > .5f ? .12f : -.04f) * (-dx * .6f - dy * .8f + .3f) + (slope < .2f ? -.12f : 0);
                    c = Bake(DoughR[3], bakeRim * (.85f + .3f * Vn(x / 4f + 17, y / 3f)));
                    if (bakeRim > 1.1f && Vn(x / 3f, y / 2f) > .74f)
                        c = Mix(c, Crust3, .45f);
                    if (l.Mayo > 1.05f && Vn(x / 4f + 3, y / 3f) < (l.Mayo - 1.05f) * 4)
                        c = Mix(MayoC, TorchC, l.Torch * .4f);
                    a.Blend(x, y, Shade(c, light, x, y));
                    continue;
                }

                c = Bake(DoughR[3], bakeIn);
                if (Hash(x * 7, y * 3) < .02f)
                    light += .1f;
                float n1 = Vn(x / 4.5f + 11, y / 3f), n2 = Vn(x / 5f + 31, y / 3.5f + 7), n3 = Vn(x / 2.2f + 51, y / 1.6f);
                if (l.Mayo > 0 && n1 < l.Mayo * 1.15f)
                {
                    // 갈릭마요: a creamy yellow-white with glossy streaks and specks of garlic.
                    c = Mix(MayoC, Crust1, Mathf.Clamp01(l.Bake1 * .45f + l.Bake2 * .3f));
                    light += .04f;
                    if (Vn(x / 3f + 5, y / 1.4f) > .8f)
                        light += .14f;
                    if (Hash(x * 11, y * 13) < .035f)
                        c = Mix(c, Hex("#cdb57a"), .7f);
                    // Torched freckles: small browned spots that grow and darken with more flame.
                    if (l.Torch > 0 && n3 > 1 - l.Torch * .42f)
                        c = Mix(c, n3 > 1 - l.Torch * .12f ? Hex("#5a3214") : TorchC, .85f);
                }

                if (l.Tomato > 0 && n2 < l.Tomato * 1.1f && rr < .85f)
                {
                    c = Mix(SauceC, Hex("#7a1c10"), Mathf.Clamp01(l.Bake2 * .35f) + (Vn(x / 2f, y / 2f) - .5f) * .2f);
                    light -= .04f;
                    if (Hash(x * 3 + 1, y * 5) < .04f)
                        c = Mix(c, Hex("#e0603a"), .6f);
                }

                // Onion bits, translucent once baked.
                if (l.Onion > 0 && rr < .82f && Hash(x / 2 + 5, y / 2 + 9) > 1 - l.Onion * .03f)
                {
                    c = Mix(OnionC, Crust1, l.Bake2 * .4f);
                    if ((x & 1) == 1)
                        light -= .1f;
                }

                // Melted mozzarella: pools with sauce showing in the gaps, glossy, with golden blisters.
                if (cheese > 0 && pool > 0 && rr < .86f)
                {
                    float n4 = Vn(x / 5f + 71, y / 3.2f + 3);
                    if (n4 < Mathf.Min(.86f, cheese * .82f) * pool)
                    {
                        c = Mix(MozzC, MeltC, .75f);
                        if (n4 < .12f)
                            light += .1f;
                        float blister = Vn(x / 3.5f + 91, y / 2.2f);
                        if (blister > 1.08f - l.Bake2 * .4f)
                        {
                            c = Mix(Hex("#e09a38"), Hex("#b0621e"), Mathf.Clamp01((blister - (1.08f - l.Bake2 * .4f)) * 5));
                            light -= .1f;
                        }
                        else if (blister > .97f - l.Bake2 * .4f)
                        {
                            c = Mix(c, Hex("#eab45a"), .55f);
                            light -= .05f;
                        }
                        if (l.Bake2 > 1.25f && Vn(x / 2f + 13, y / 2f) > .72f)
                            c = Mix(c, Burnt, .6f);
                    }
                }

                a.Blend(x, y, Shade(c, light, x, y));
            }

            // Pepperoni on top of the light cheese, under the covering cheese once it melts.
            for (int i = 0; i < l.Pepperoni; i++)
            {
                float ang = i * 2.39996f, rad = Mathf.Sqrt((i + .5f) / Mathf.Max(12, l.Pepperoni)) * .7f * mean;
                float px = cx + Mathf.Cos(ang) * rad * rx, py = cy + Mathf.Sin(ang) * rad * ry;
                Pepperoni(a, px, py, rx * .085f, ry * .085f, l.Bake2);
                // Melted cheese creeping over the edge of a slice.
                if (l.Mozz > .3f && pool > .5f)
                    a.Ellipse(px + rx * .055f, py + ry * .045f, rx * .028f, ry * .028f, Mix(MozzC, MeltC, .5f));
            }

            // Shredded mozzarella before it melts: short strands, each with a shadow pixel.
            int strands = Mathf.RoundToInt((l.MozzLight * 30 + l.Mozz * 230) * (1 - pool));
            for (int i = 0; i < strands; i++)
            {
                float ang = i * 2.39996f + Hash(i, 3) * .4f, rad = Mathf.Sqrt(Hash(i, 7)) * .8f * Radius(l.Radii, i * 2.39996f);
                float sx = cx + Mathf.Cos(ang) * rad * rx, sy = cy + Mathf.Sin(ang) * rad * ry;
                int len = 2 + (int)(Hash(i, 11) * 3), dir = Hash(i, 13) < .5f ? 1 : -1;
                bool tilt = Hash(i, 17) < .5f;
                Color32 col = Hash(i, 19) < .25f ? Hex("#efe6c8") : MozzC;
                for (int j = 0; j < len; j++)
                {
                    int px = Mathf.RoundToInt(sx) + j * dir, py = Mathf.RoundToInt(sy) + (tilt ? j / 2 : 0);
                    a.Blend(px, py + 1, Rgba(60, 30, 10, .35f));
                    a.Blend(px, py, col);
                }
            }

            if (pool > .6f)
                for (int i = 0; i < 8; i++)
                {
                    // Bubbling cheese.
                    float clock = time * .8f + i * .37f, ph = clock % 1;
                    int cyc = Mathf.FloorToInt(clock);
                    float bx = cx + (Hash(i, cyc) - .5f) * rx * 1.2f * mean, by = cy + (Hash(cyc, i + 9) - .5f) * ry * 1.2f * mean;
                    if (ph < .4f && Sq((bx - cx) / rx) + Sq((by - cy) / ry) < .45f * mean * mean)
                        a.FillRect(Mathf.Round(bx), Mathf.Round(by), 1, 1, Cream, .8f);
                }
        }

        public static void Pepperoni(PixelCanvas a, float x, float y, float rx, float ry, float bake)
        {
            float cup = Mathf.Clamp01(bake * .9f);
            a.Ellipse(x, y + .5f, rx + 1, ry + 1, Out);
            a.Ellipse(x, y, rx, ry, Mix(PepC, PepDark, cup * .7f));
            a.Ellipse(x - rx * .1f, y - ry * .1f, rx * (.82f - cup * .15f), ry * (.82f - cup * .15f), Mix(PepC, Hex("#c8442a"), .5f));
            if (cup > .3f)
                a.Ellipse(x + rx * .1f, y + ry * .15f, rx * .45f, ry * .4f, Hex("#e07a2a"));
            for (int i = 0; i < 4; i++)
                a.FillRect(Mathf.Round(x - rx * .5f + Hash(i, (int)(x * 3)) * rx), Mathf.Round(y - ry * .4f + Hash(i + 4, (int)y) * ry * .8f), 1, 1,
                    Hex("#e6b8a0"));
            a.FillRect(Mathf.Round(x - rx * .5f), Mathf.Round(y - ry * .6f), Mathf.Max(1, Mathf.Round(rx * .4f)), 1, Hex("#f08a70"));
        }

        // ------------------------------------------------------------------ tools and ingredients

        private static PixelSprite torch, garlic, mayo, milk, peel;

        /// <summary>A kitchen blowtorch: an orange gas can with a black burner head pointing left.</summary>
        public static PixelSprite Torch => torch ??= Make(30, 34, (x, y) =>
        {
            // Can.
            if (x >= 14 && x <= 26 && y >= 10 && y <= 33)
            {
                float u = (x - 14) / 12f;
                if (y >= 20 && y <= 26)
                    return Sh(Ramp("#d8d0c0", "#f0e8d8", "#fffaf0"), .9f - u * .7f, x, y);
                return Sh(Ramp("#8a2a14", "#c4441c", "#e8682a", "#ff9a4a"), .9f - u * .8f, x, y);
            }

            // Burner head and nozzle.
            if (x >= 12 && x <= 25 && y >= 2 && y <= 9)
                return Sh(Ramp("#121216", "#25252d", "#40404c", "#5a5b69"), .8f - (y - 2) / 7f * .5f, x, y);
            if (x >= 2 && x < 12 && y >= 4 && y <= 7)
                return Sh(KitchenArt.Steel, .85f - (y - 4) / 3f * .5f, x, y);
            if (x >= 20 && x <= 23 && y >= 0 && y < 2)
                return Hex("#c4441c");
            return None;
        }, KitchenArt.Out);

        /// <summary>The torch flame: a blue cone with a pale core, flickering.</summary>
        public static void Flame(PixelCanvas a, float x, float y, float dirX, float dirY, float time)
        {
            for (int i = 0; i < 16; i++)
            {
                float t = i / 15f, wob = Mathf.Sin(time * 40 + i) * .6f;
                float px = x + dirX * i + -dirY * wob, py = y + dirY * i + dirX * wob;
                float w = 1.6f + t * 1.8f;
                a.Ellipse(px, py, w, w * .7f, i < 4 ? Hex("#eaf6ff") : i < 11 ? Hex("#6ab8ff") : Hex("#3a6ad0"));
            }
        }

        /// <summary>One clove of 마늘, peeled.</summary>
        public static PixelSprite Garlic => garlic ??= Make(11, 14, (x, y) =>
        {
            float X = x + .5f - 5.5f, t = (y + .5f) / 14f;
            // A clove: pointed tip leaning over, a fat belly, a flat brown root end.
            float w = t < .65f ? 4.8f * Mathf.Pow(t / .65f, .8f) : 4.8f * Mathf.Sqrt(Mathf.Max(0, 1 - Sq((t - .65f) / .38f)));
            float xx = X - Sq(1 - t) * 2.4f;
            if (Mathf.Abs(xx) > w)
                return None;
            float l = .8f - xx / 5f * .35f - (t > .85f ? .15f : 0);
            Color32 c = Sh(Ramp("#b8a882", "#d8ccaa", "#efe6cc", "#fbf6e8"), l, x, y);
            if (Mathf.Abs(xx - w * .3f) < .5f && t > .25f && t < .88f)
                c = Hex("#c9bb94");
            if (t > .9f)
                c = Hex("#a88a5a");
            return c;
        }, KitchenArt.Out);

        /// <summary>A plain squeeze bottle of mayonnaise (no brand): cream body, red cap.</summary>
        public static PixelSprite Mayo => mayo ??= Make(16, 36, (x, y) =>
        {
            float ax = Mathf.Abs(x + .5f - 8);
            float hw = y < 4 ? 1.5f : y < 9 ? 3.5f : 6.5f;
            if (ax > hw || y > 35)
                return None;
            if (y < 9)
                return Sh(Ramp("#7a1a1a", "#b02a2a", "#d84a40"), .85f - (x / 16f) * .6f, x, y);
            if (y > 16 && y < 26)
                return Sh(Ramp("#d8c8a0", "#f2e6c4", "#fffaea"), .9f - x / 16f * .5f, x, y);
            return Sh(Ramp("#d8cca0", "#efe4c0", "#faf3dc"), .9f - x / 16f * .6f, x, y);
        }, KitchenArt.Out);

        /// <summary>A tin of 연유 (condensed milk), plain label.</summary>
        public static PixelSprite Milk => milk ??= Make(18, 20, (x, y) =>
        {
            float u = x / 18f;
            if (y < 2)
                return Sh(KitchenArt.Steel, .9f - u * .6f, x, y);
            if (y > 17)
                return Sh(KitchenArt.Steel, .6f - u * .4f, x, y);
            return y > 6 && y < 14 ? Sh(Ramp("#2c3f73", "#3f5aa0", "#6f8bd0"), .9f - u * .7f, x, y) : Sh(Ramp("#d8d0c0", "#f0e8d8", "#fffaf0"), .9f - u * .6f, x, y);
        }, KitchenArt.Out);

        /// <summary>A wooden pizza peel: a round board with a handle to the right.</summary>
        public static PixelSprite Peel => peel ??= Make(214, 120, (x, y) =>
        {
            float X = x + .5f - 86, Y = y + .5f - 60;
            float e = Sq(X / 84) + Sq(Y / 56);
            bool handle = x > 164 && x < 212 && Mathf.Abs(Y) < 7;
            if (e > 1 && !handle)
                return None;
            float grain = (Vn(x / 18f, y / 2.2f) - .5f) * .2f;
            float l = handle ? .6f - Y / 7f * .25f : .66f - X / 84 * .14f - Y / 56 * .16f + grain;
            if (handle && x > 200)
                l -= .2f;
            return Sh(KitchenArt.Board, l, x, y);
        }, KitchenArt.Out);
    }
}
