using System;
using UnityEngine;
using static FantasyClinaryArk.Px;

namespace FantasyClinaryArk
{
    /// <summary>What is in the 솥 so far, and how far the rice has come.</summary>
    internal struct SbLook
    {
        /// <summary>쌀 (0/1 in the pot), how clean the washing water has got (0 milky - 1 clear), how swollen and white from soaking (0-1).</summary>
        public float Rice, Clean, Soak;
        /// <summary>물 in the pot (ml) and how far the rice has cooked (0 raw - 1 done; past it the bottom crusts).</summary>
        public float Water, Cook;
        /// <summary>양념 on the beef (0-1), how far its outside is seared (0-1), beef on the rice (0/1).</summary>
        public float Glaze, Sear, BeefOn;
        /// <summary>버터 in the pot (g) and how melted (0-1).</summary>
        public float Butter, Melt;
        /// <summary>쪽파 (줌), 참기름 (0/1), how far it has been mixed (0-1).</summary>
        public float Pa, Sesame, Mix;
    }

    /// <summary>
    /// A16 소고기 솥밥 drawn like the rest of the kitchen: rice washed until the water runs clear and soaked white, beef
    /// strips glossy with 양념, a black cast-iron 솥 with a wide rim and a wooden lid, the water boiling down into
    /// steam holes, the beef laid on top, then 쪽파, 참기름 and the crust mixed through.
    /// </summary>
    internal static class SotbapArt
    {
        private static readonly Color32 Out = KitchenArt.Out;
        public static readonly Color32 RawRice = Hex("#e8e4d6"), SoakRice = Hex("#f6f3ea"), Cooked = Hex("#fdfbf4"), Milky = Hex("#e4e2d8"),
            WaterC = Hex("#cfe0e4"), BeefRaw = Hex("#c0485a"), BeefFat = Hex("#f4d8d8"), GlazeC = Hex("#6a2a14"), SearC = Hex("#7a4428"),
            ButterC = Hex("#f4d870"), CrustC = Hex("#c8883a"), Soy = Hex("#2a160c");

        public static Color32 Shade(Color32 c, float light, int x, int y) => DongpoArt.Shade(c, light, x, y);
        private static float C01(float v) => Mathf.Clamp01(v);

        // ------------------------------------------------------------------ pieces

        /// <summary>
        /// A thin strip of 소고기: red with a streak of fat raw, glossy dark red-brown once marinated, browned at the
        /// edges once seared. Drawn along <paramref name="ang"/> from (<paramref name="x"/>, <paramref name="y"/>).
        /// </summary>
        public static void Strip(PixelCanvas a, float x, float y, float len, float ang, float glaze, float sear, int seed, float alpha = 1)
        {
            // A flat ribbon 3 px wide with a gentle bend: lit top edge, body, shadowed lower edge, a fat streak across it.
            float cs = Mathf.Cos(ang), sn = Mathf.Sin(ang) * .5f, bend = (Hash(seed, 9) - .5f) * .08f;
            Color32 c = Mix(BeefRaw, GlazeC, C01(glaze) * .55f);
            c = Mix(c, SearC, C01(sear) * .7f);
            int fat = 2 + seed % Mathf.Max(1, (int)len - 4);
            for (int pass = 0; pass < 2; pass++)
                for (int t = 0; t < len; t++)
                {
                    float off = bend * (t - len / 2) * (t - len / 2) * .3f;
                    int px = Mathf.RoundToInt(x + cs * t), py = Mathf.RoundToInt(y + sn * t + off);
                    if (pass == 0)
                    {
                        a.FillRect(px, py - 1, 1, 5, Out, .5f * alpha);
                        continue;
                    }

                    Color32 body = t == fat || t == fat + 1 ? Mix(c, BeefFat, .55f * (1 - C01(sear) * .5f)) : c;
                    bool end = t == 0 || t >= len - 1;
                    a.Blend(px, py, Shade(body, end ? .7f : .86f + C01(glaze) * .06f, px, py), alpha);
                    a.Blend(px, py + 1, Shade(body, .68f, px, py + 1), alpha);
                    a.Blend(px, py + 2, Shade(body, .48f, px, py + 2), alpha);
                    // Browned edges once seared, a glint of glaze on top.
                    if (sear > .3f && (t % 3 == seed % 3))
                        a.Blend(px, py + 2, Shade(Hex("#4a2414"), .6f, px, py + 2), alpha);
                    if (glaze > .5f && Hash(px, seed) < .18f)
                        a.Blend(px, py, Hex("#f0c8a0"), .6f * alpha);
                }
        }

        /// <summary>Rice as a surface of grains inside an ellipse: <paramref name="col"/> grains with darker seams.</summary>
        public static void Grains(PixelCanvas a, float cx, float cy, float rx, float ry, Color32 col, float dome, float alpha = 1, float wet = 0)
        {
            for (int y = Mathf.FloorToInt(cy - ry - dome); y <= cy + ry; y++)
            for (int x = Mathf.FloorToInt(cx - rx); x <= cx + rx; x++)
            {
                float u = (x + .5f - cx) / rx, v = (y + .5f - cy) / ry;
                float lift = v < 0 ? dome / ry * Mathf.Max(0, 1 - u * u) : 0;
                if (u * u + Sq(v + lift) > 1 + lift * 1.5f)
                    continue;
                float g = Hash((x + (y & 1)) >> 1, y);
                float light = .88f - (v + 1) * .08f - u * .08f + (g < .3f ? -.24f : g > .8f ? .08f : 0) - wet * .08f;
                a.Blend(x, y, Shade(col, light, x, y), alpha);
            }
        }

        // ------------------------------------------------------------------ the 솥

        /// <summary>
        /// A black cast-iron 솥: a round belly, a wide flat 솥전 rim, two lugs. <paramref name="inside"/> draws into the
        /// mouth (inner ellipse <c>rx - 3</c>, <c>ry - 2.5</c>, centre <c>cy + 1</c>).
        /// </summary>
        public static void Pot(PixelCanvas a, float cx, float cy, float rx, float ry, float depth, Action<PixelCanvas> inside = null)
        {
            a.Ellipse(cx + 4, cy + depth + 3, rx * .9f, ry * .5f, Rgba(0, 0, 0, .4f));
            float irx = rx - 3, iry = ry - 2.5f, belly = ry + depth;
            // The belly below the 솥전.
            for (int y = Mathf.FloorToInt(cy); y <= cy + belly + 1; y++)
            for (int x = Mathf.FloorToInt(cx - rx - 1); x <= cx + rx + 1; x++)
            {
                float nx = (x + .5f - cx) / (rx - 2);
                float e = nx * nx + Sq((y + .5f - cy) / belly);
                if (e > 1)
                {
                    float o = Sq((x + .5f - cx) / (rx - 1)) + Sq((y + .5f - cy) / (belly + 1));
                    if (o <= 1)
                        a.Blend(x, y, Out);
                    continue;
                }

                float down = (y - cy) / belly;
                a.Blend(x, y, Sh(KitchenArt.Iron, .42f - nx * .2f - down * .15f + (Mathf.Abs(nx + .5f) < .06f ? .18f : 0), x, y));
            }

            // The 솥전: a wide flat ring a little below the mouth.
            float fy = cy + depth * .3f, frx = rx + 9, fry = ry + 4;
            a.Ellipse(cx, fy + 2, frx + 1, fry + 1, Out);
            for (int y = Mathf.FloorToInt(fy - fry); y <= fy + fry + 2; y++)
            for (int x = Mathf.FloorToInt(cx - frx); x <= cx + frx; x++)
            {
                float nx = (x + .5f - cx) / frx;
                float e = nx * nx + Sq((y + .5f - fy) / fry);
                float e2 = nx * nx + Sq((y + .5f - fy - 2) / fry);
                if (e > 1 && e2 > 1)
                    continue;
                float light = e <= 1 ? .55f - nx * .12f - (y - fy) / fry * .08f : .3f - nx * .1f;
                a.Blend(x, y, Sh(KitchenArt.Iron, light, x, y));
            }

            // The upper wall from the 솥전 to the mouth, and the mouth itself.
            for (int y = Mathf.FloorToInt(cy - ry - 1); y <= fy + 1; y++)
            for (int x = Mathf.FloorToInt(cx - rx - 1); x <= cx + rx + 1; x++)
            {
                float nx = (x + .5f - cx) / rx;
                float er = nx * nx + Sq((y + .5f - cy) / ry);
                bool wall = Mathf.Abs(nx) <= 1 && y + .5f >= cy && nx * nx + Sq((y + .5f - fy) / ry) <= 1 && nx * nx + Sq((y + .5f - fy) / fry) <= 1;
                if (er > 1 && !wall)
                {
                    float o = Sq((x + .5f - cx) / (rx + 1)) + Sq((y + .5f - cy) / (ry + 1));
                    if (o <= 1 && y < cy + 1)
                        a.Blend(x, y, Out);
                    continue;
                }

                float ei = Sq((x + .5f - cx) / irx) + Sq((y + .5f - cy - 1) / iry);
                float light = ei <= 1 ? .2f + (y - cy) / iry * .1f : er <= 1 ? .62f - nx * .14f : .4f - nx * .2f;
                a.Blend(x, y, Sh(KitchenArt.Iron, light, x, y));
            }

            // Two small lugs on the rim.
            for (int s = -1; s <= 1; s += 2)
            {
                float lx = cx + s * (rx + 2);
                a.FillRect(Mathf.Round(lx) - 3, cy - 2, 7, 5, Out);
                a.FillRect(Mathf.Round(lx) - 2, cy - 1, 5, 3, Sh(KitchenArt.Iron, .5f, 0, 0));
            }

            inside?.Invoke(a);
        }

        /// <summary>The wooden lid: a thick round board with plank seams and a bar handle, lifted by <paramref name="lift"/> px.</summary>
        public static void Lid(PixelCanvas a, float cx, float cy, float rx, float ry, float lift = 0, float tilt = 0)
        {
            cy -= lift;
            float th = 4;
            for (int y = Mathf.FloorToInt(cy - ry - 2); y <= cy + ry + th + 2; y++)
            for (int x = Mathf.FloorToInt(cx - rx - 2); x <= cx + rx + 2; x++)
            {
                float nx = (x + .5f - cx) / rx;
                float yy = y + .5f - cy - nx * tilt;
                float et = nx * nx + Sq(yy / ry), eb = nx * nx + Sq((yy - th) / ry);
                bool top = et <= 1, side = !top && Mathf.Abs(nx) <= 1 && yy > 0 && eb <= 1;
                if (!top && !side)
                {
                    float o = Sq((x + .5f - cx) / (rx + 1)) + Sq(yy / (ry + 1));
                    float ob = Sq((x + .5f - cx) / (rx + 1)) + Sq((yy - th) / (ry + 1));
                    if (o <= 1 || ob <= 1 && yy > 0)
                        a.Blend(x, y, Out);
                    continue;
                }

                float light;
                if (top)
                {
                    // Planks running across, with a darker seam every 9 px.
                    bool seam = Mathf.Abs(((x - cx + 200) % 9) - 0) < .6f;
                    light = .66f - nx * .12f - yy / ry * .06f + (seam ? -.2f : 0) + (Hash(x / 3, y) < .1f ? -.06f : 0);
                }
                else
                    light = .4f - nx * .14f;
                a.Blend(x, y, Sh(KitchenArt.Wood, light, x, y));
            }

            // The bar handle.
            a.FillRect(cx - 11, cy - 5, 22, 6, Out);
            a.FillRect(cx - 10, cy - 4, 20, 2, Sh(KitchenArt.Wood, .8f, 0, 0));
            a.FillRect(cx - 10, cy - 2, 20, 2, Sh(KitchenArt.Wood, .45f, 0, 0));
        }

        /// <summary>
        /// The inside of the 솥 (<paramref name="rx"/>, <paramref name="ry"/> the inner ellipse): butter, seared beef,
        /// rice under water boiling down to steam holes, the beef laid on top, then 쪽파, 참기름 and the mix.
        /// </summary>
        public static void Inside(PixelCanvas a, float cx, float cy, float rx, float ry, SbLook l, float boil, float time, bool searOnly = false)
        {
            float cook = C01(l.Cook);
            // Butter melting into a pale gold puddle.
            if (l.Butter > 0 && l.Rice <= 0)
            {
                float m = C01(l.Melt);
                TangsuyukArt.Soft(a, cx, cy + 2, rx * (.2f + m * .4f), ry * (.2f + m * .4f), ButterC, .35f + m * .25f);
                if (m < 1)
                {
                    float s = 6 * (1 - m) + 1;
                    a.FillRect(cx - s, cy - s * .6f, s * 2, s * 1.2f, Out);
                    a.FillRect(cx - s + 1, cy - s * .6f + 1, s * 2 - 2, s * 1.2f - 2, Shade(ButterC, .85f, 0, 0));
                }
            }

            // Beef searing in the butter (before the rice goes in).
            if (searOnly)
            {
                for (int i = 0; i < 12; i++)
                    Strip(a, cx - 18 + (i % 4) * 9 + (Hash(i, 2) - .5f) * 4, cy - 5 + (i / 4) * 4, 9, (Hash(i, 5) - .5f) * 1.2f, l.Glaze, l.Sear, i);
                return;
            }

            if (l.Rice <= 0)
                return;

            // The rice: swollen and white, then cooked and glossy, with a golden crust showing at the edge once done.
            float rrx = rx - 1, rry = ry - 1;
            Color32 rice = Mix(Mix(RawRice, SoakRice, C01(l.Soak)), Cooked, cook);
            float dome = cook * 2.5f;
            if (cook > .85f)
                a.Ellipse(cx, cy + .5f, rrx, rry, Shade(CrustC, .7f, 0, 0));
            Grains(a, cx, cy, cook > .85f ? rrx - 1.5f : rrx, cook > .85f ? rry - 1 : rry, rice, dome, 1, 1 - cook);

            // Water over the rice, boiling down and soaking in.
            float water = C01(l.Water / 180f) * C01(1 - cook * 1.4f);
            if (water > 0)
            {
                Color32 w = Mix(WaterC, Milky, .25f);
                for (int y = Mathf.FloorToInt(cy - rry); y <= cy + rry; y++)
                for (int x = Mathf.FloorToInt(cx - rrx); x <= cx + rrx; x++)
                {
                    float e = Sq((x + .5f - cx) / rrx) + Sq((y + .5f - cy) / rry);
                    if (e > 1)
                        continue;
                    Color32 c = Shade(w, .78f - (e > .8f ? .08f : 0), x, y);
                    if (y < cy && Mathf.Abs(e - .55f) < .05f && x < cx)
                        c = Mix(c, Hex("#ffffff"), .5f);
                    a.Blend(x, y, c, .18f + water * .26f);
                }
            }

            // Steam holes once the water has gone in.
            if (cook > .55f && l.Mix <= 0)
                for (int i = 0; i < 14; i++)
                {
                    float ang = Hash(i, 61) * Mathf.PI * 2, d = Mathf.Sqrt(Hash(63, i)) * .75f;
                    int x = Mathf.RoundToInt(cx + Mathf.Cos(ang) * d * rrx), y = Mathf.RoundToInt(cy + Mathf.Sin(ang) * d * rry);
                    a.FillRect(x, y, 2, 1, Shade(rice, .35f, x, y), C01((cook - .55f) * 3));
                }

            if (boil > 0 && water > .05f)
                GangDoenjangArt.Bubbles(a, cx, cy, rrx * .85f, rry * .85f, boil, 0, Mix(WaterC, Milky, .5f), time);

            float mix = C01(l.Mix);
            // The beef: laid in a fan across the middle, then broken up through the rice as it is mixed.
            if (l.BeefOn > 0)
                for (int i = 0; i < 12; i++)
                {
                    float x, y, ang;
                    if (mix <= 0)
                    {
                        x = cx - 22 + (i % 6) * 7 + (Hash(i, 2) - .5f) * 2;
                        y = cy - 5 + (i / 6) * 5;
                        ang = .5f + (Hash(i, 5) - .5f) * .5f;
                    }
                    else
                    {
                        float a0 = Hash(i, 71) * Mathf.PI * 2, d = Mathf.Sqrt(Hash(73, i)) * .78f * mix + (1 - mix) * .3f;
                        x = cx + Mathf.Cos(a0) * d * rrx - 4;
                        y = cy + Mathf.Sin(a0) * d * rry - 2;
                        ang = Hash(i, 75) * 3;
                    }

                    Strip(a, x, y, 10 - mix * 4, ang, 1, l.Sear + cook * .2f, i);
                }

            // The crust and soy-brown rice turned up through the mix.
            if (mix > 0)
                for (int i = 0; i < Mathf.RoundToInt(60 * mix); i++)
                {
                    float a0 = Hash(i, 81) * Mathf.PI * 2, d = Mathf.Sqrt(Hash(83, i)) * .85f;
                    int x = Mathf.RoundToInt(cx + Mathf.Cos(a0) * d * rrx), y = Mathf.RoundToInt(cy + Mathf.Sin(a0) * d * rry);
                    a.FillRect(x, y, 2, 1, Shade(Hash(i, 85) < .4f ? CrustC : Mix(Cooked, GlazeC, .3f), .8f, x, y));
                }

            if (l.Pa > 0)
                for (int i = 0; i < Mathf.RoundToInt(24 * Mathf.Min(l.Pa, 2)); i++)
                {
                    float a0 = Hash(i, 91) * Mathf.PI * 2, d = Mathf.Sqrt(Hash(93, i)) * (mix > 0 ? .8f : .45f);
                    OchazukeArt.Ring(a, cx + Mathf.Cos(a0) * d * rrx, cy + Mathf.Sin(a0) * d * rry - 2, i);
                }

            if (l.Sesame > 0)
                for (int i = 0; i < 10; i++)
                {
                    float a0 = Hash(i, 95) * Mathf.PI * 2, d = Mathf.Sqrt(Hash(97, i)) * .7f;
                    a.FillRect(Mathf.Round(cx + Mathf.Cos(a0) * d * rrx), Mathf.Round(cy + Mathf.Sin(a0) * d * rry), 2, 1, Hex("#f4c860"));
                }
        }

        // ------------------------------------------------------------------ props

        /// <summary>A plastic measuring cup (1컵) with <paramref name="fill"/> of rice in it.</summary>
        public static void RiceCup(PixelCanvas a, float cx, float cy, float fill)
        {
            a.Ellipse(cx + 3, cy + 14, 12, 3, Rgba(0, 0, 0, .3f));
            a.FillRect(cx - 11, cy - 10, 22, 25, Out);
            a.FillRect(cx - 10, cy - 9, 20, 23, Hex("#e8eef0"));
            float top = cy + 13 - 20 * C01(fill);
            if (fill > 0)
                for (int y = Mathf.CeilToInt(top); y < cy + 14; y++)
                for (int x = Mathf.RoundToInt(cx - 10); x < cx + 10; x++)
                {
                    float g = Hash((x + (y & 1)) >> 1, y);
                    a.Blend(x, y, Shade(RawRice, .86f + (g < .25f ? -.16f : 0) - (x - cx) / 10 * .1f, x, y));
                }

            for (int i = 0; i < 4; i++)
                a.FillRect(cx + 5, cy - 6 + i * 5, 4, 1, Hex("#6a8aa8"));
            a.FillRect(cx - 9, cy - 9, 1, 22, Hex("#ffffff"), .7f);
            // The handle.
            a.FillRect(cx + 11, cy - 6, 5, 3, Out);
            a.FillRect(cx + 14, cy - 6, 3, 14, Out);
            a.FillRect(cx + 15, cy - 5, 1, 12, Hex("#e8eef0"));
        }

        /// <summary>A 10 g pat of butter on a small dish (<paramref name="amount"/> 0 leaves the dish bare).</summary>
        public static void Butter(PixelCanvas a, float cx, float cy, float amount)
        {
            EggplantArt.Plate(a, cx, cy, 18, 8);
            if (amount <= 0)
                return;
            a.FillRect(cx - 7, cy - 7, 14, 9, Out);
            a.FillRect(cx - 6, cy - 6, 12, 3, Shade(ButterC, .95f, 0, 0));
            a.FillRect(cx - 6, cy - 3, 12, 4, Shade(ButterC, .7f, 0, 0));
            a.FillRect(cx - 5, cy - 6, 3, 1, Hex("#fff8d8"));
        }

        /// <summary>A pile of beef strips (in a bowl or on a plate), raw or glossy with 양념, with the marinade pooled under them.</summary>
        public static void Strips(PixelCanvas a, float cx, float cy, float glaze, float sear, int n)
        {
            if (glaze > 0 && sear <= 0)
                TangsuyukArt.Soft(a, cx, cy + 3, 20, 5, GlazeC, .4f * C01(glaze));
            for (int i = 0; i < n; i++)
                Strip(a, cx - 18 + (i % 4) * 9 + (Hash(i, 2) - .5f) * 3, cy - 5 + (i / 4) * 3, 10, (Hash(i, 5) - .5f) * 1.4f, glaze, sear, i);
        }
    }
}
