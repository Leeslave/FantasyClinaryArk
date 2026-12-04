using System;
using UnityEngine;
using static FantasyClinaryArk.Px;

namespace FantasyClinaryArk
{
    /// <summary>What has happened to the A22 족발 so far; every field is 0 until it has.</summary>
    internal struct JbLook
    {
        /// <summary>미박사태 in the pot (0/1), how far its outside has blanched (0-1), the blanching water (ml) and salt (작은술).</summary>
        public float Meat, Blanch, Water, Salt;
        /// <summary>How many of the eight prepared sauces are in the pressure cooker (노추 is not one of them).</summary>
        public int Sauces;
        /// <summary>물 added round the meat in step 3 (ml), 노추 (큰술).</summary>
        public float Extra, Nochu;
        /// <summary>How far it has cooked under pressure (0-1), how far the sauce has reduced to a glaze (0-1), how far it has cooled (0-1).</summary>
        public float Braise, Glaze, Cool;
    }

    /// <summary>
    /// A22 족발 drawn like the rest of the kitchen: a skin-on 미박사태 going from raw pink to blanched grey-white and
    /// then to glossy mahogany, the eight prepared sauces in their own cups (노추 kept apart), a stainless pressure
    /// cooker with a rocking weight, the sauce darkening and reducing, and slices showing skin, jelly and meat.
    /// No bottle carries a brand.
    /// </summary>
    internal static class JokbalArt
    {
        private static readonly Color32 Out = KitchenArt.Out;
        public static readonly Color32 SkinRaw = Hex("#f2d8c6"), MeatRaw = Hex("#c65660"), SkinBlanch = Hex("#e8e0d2"), MeatBlanch = Hex("#ae8676"),
            WaterC = Hex("#cfe0e4"), SoyC = Hex("#3a1a08"), NochuC = Hex("#1c0a04"), GarlicC = Hex("#f2e6c4"), Jelly = Hex("#dcae6e"), Fat = Hex("#f4e8da");

        /// <summary>The prepared sauces in the order they go in (노추 is the ninth, for step 4).</summary>
        public static readonly string[] Names = { "쌍화탕 150ml", "물 500ml", "진간장 70ml", "흑설탕 2.5큰술", "물엿 2큰술", "맛술 110ml", "굴소스 1큰술", "마늘 한 줌", "노추 3큰술" };
        public static readonly float[] Ml = { 150, 500, 70, 37, 30, 110, 15, 0, 45 };
        private static readonly Color32[] Tint =
            { Hex("#5a2e14"), WaterC, SoyC, Hex("#4a2410"), Hex("#d89a40"), Hex("#e8d8a0"), Hex("#3a2010"), Hex("#000000"), NochuC };
        private static readonly float[] Weight = { 1, .45f, .5f, .22f, .08f, .1f, .14f, 0, 0 };

        public static Color32 Shade(Color32 c, float light, int x, int y) => DongpoArt.Shade(c, light, x, y);
        private static float C01(float v) => Mathf.Clamp01(v);

        // ------------------------------------------------------------------ colours

        /// <summary>The braising liquid: each sauce stirred in, 물 thinning it, 노추 turning it near black, reduction darkening it.</summary>
        public static Color32 SauceColor(JbLook l)
        {
            Color32 c = WaterC;
            for (int i = 0; i < Mathf.Min(8, l.Sauces); i++)
                c = Mix(c, Tint[i], Weight[i]);
            c = Mix(c, WaterC, C01(l.Extra / 1000f) * .35f);
            c = Mix(c, NochuC, C01(l.Nochu / 3f) * .42f);
            c = Mix(c, Hex("#3a1408"), C01(l.Braise) * .18f);
            c = Mix(c, Hex("#2a0e04"), C01(l.Glaze) * .3f);
            return c;
        }

        /// <summary>The liquid in the cooker (ml): the sauces, the 물 added and 노추, boiled down by the reduction.</summary>
        public static float Volume(JbLook l)
        {
            float ml = 0;
            for (int i = 0; i < Mathf.Min(9, l.Sauces); i++)
                ml += Ml[i];
            ml += l.Extra + l.Nochu * 15;
            return ml * (1 - C01(l.Glaze) * .55f);
        }

        /// <summary>The colour the skin has reached: raw pink, blanched grey-white, then mahogany as it braises (darker with 노추).</summary>
        private static Color32 SkinColor(JbLook l)
        {
            Color32 c = Mix(SkinRaw, SkinBlanch, C01(l.Blanch));
            Color32 braised = Mix(Hex("#a2522a"), Hex("#5a1e0a"), C01(l.Nochu / 3f) * .8f + C01(l.Glaze) * .2f);
            return Mix(c, braised, C01(l.Braise * 1.4f) * (.55f + .45f * C01(l.Braise)));
        }

        private static Color32 MeatColor(JbLook l)
        {
            Color32 c = Mix(MeatRaw, MeatBlanch, C01(l.Blanch));
            return Mix(c, Mix(Hex("#8a4a30"), Hex("#5e2a16"), C01(l.Nochu / 3f)), C01(l.Braise * 1.3f));
        }

        // ------------------------------------------------------------------ the meat

        /// <summary>Inside the meat: grey-pink when blanched, a soft pinkish tan once braised (the colour stays on the outside).</summary>
        private static Color32 InnerColor(JbLook l)
        {
            Color32 c = Mix(MeatRaw, MeatBlanch, C01(l.Blanch));
            return Mix(c, Mix(Hex("#c08a6c"), Hex("#a8684a"), C01(l.Nochu / 3f) * .6f), C01(l.Braise * 1.3f));
        }

        /// <summary>
        /// The whole 미박사태 lying in the pot or on the board, seen from the front and above: a fat rounded log with
        /// the skin wrapped over the top and a band of meat along the bottom. <paramref name="sub"/> (0-1) is how much
        /// of it is under <paramref name="liquid"/>; <paramref name="cut"/> (0-1) is how much is left after slicing
        /// from the right, its cut end showing skin, jelly and meat.
        /// </summary>
        public static void Shank(PixelCanvas a, float cx, float cy, float w, float h, JbLook l, int seed, float sub = 0, Color32 liquid = default,
            float cut = 1, float crumble = 0)
        {
            float rx = w / 2, ry = h / 2;
            float xCut = cx - rx + w * C01(cut);
            Color32 skin = SkinColor(l), meat = MeatColor(l);
            float gloss = C01(l.Braise) * (.5f + .5f * C01(l.Glaze));
            for (int y = Mathf.FloorToInt(cy - ry - 2); y <= cy + ry + 2; y++)
            for (int x = Mathf.FloorToInt(cx - rx - 2); x <= cx + rx + 2; x++)
            {
                float u = (x + .5f - cx) / rx, v = (y + .5f - cy) / ry;
                // A lumpy log, thicker at the knuckle end (left).
                float bump = (Vn(x / 7f + seed, y / 6f) - .5f) * .14f + u * .1f;
                float e = Mathf.Pow(Mathf.Abs(u), 2.4f) + v * v * (1 + bump);
                bool inside = e <= 1 && x + .5f <= xCut;
                if (!inside)
                {
                    float uo = (x + .5f - cx) / (rx + 1.2f), vo = (y + .5f - cy) / (ry + 1.2f);
                    if (Mathf.Pow(Mathf.Abs(uo), 2.4f) + vo * vo * (1 + bump) <= 1 && x - .7f <= xCut)
                        a.Blend(x, y, Out, .9f);
                    continue;
                }

                // Rounded like a dome: lit from the top left, darker underneath.
                float nz = Mathf.Sqrt(Mathf.Max(0, 1 - e));
                // The skin wraps the top; meat shows along the bottom and at both cut ends.
                float skinLine = .12f + Mathf.Sin(u * 2.6f + seed) * .1f - Mathf.Max(0, Mathf.Abs(u) - .7f) * 2.2f;
                Color32 c;
                float light = .3f + nz * .42f - u * .1f - v * .16f;
                if (v < skinLine)
                {
                    c = skin;
                    // A curved sheen along the top, brighter once glazed.
                    float streak = Mathf.Abs(v - (-.6f + u * u * .45f));
                    if (Mathf.Abs(u) < .62f && streak < .07f)
                        light += .2f + gloss * .12f;
                    else if (Mathf.Abs(u) < .7f && streak < .16f)
                        light += .07f;
                    // Folds in the skin.
                    if (Mathf.Abs(Mathf.Sin(u * 7 + v * 2.2f + seed)) < .06f && v > -.5f && Mathf.Abs(u) < .8f)
                        light -= .12f;
                    if (gloss > 0 && Hash(x + seed, y * 3) < .04f * gloss && v < .1f)
                        c = Mix(c, Hex("#ffd8a0"), .75f);
                }
                else
                {
                    c = meat;
                    light += (Vn(x / 1.4f, y / 5f + seed) - .5f) * .2f - .02f;
                    // Fat just under the skin and a seam or two through the meat.
                    if (v - skinLine < .1f || Mathf.Abs(Mathf.Sin(u * 5 + seed) * .25f + skinLine + .45f - v) < .05f)
                        c = Mix(c, Fat, .55f * (1 - C01(l.Braise) * .6f));
                }

                Color32 px = Shade(c, light, x, y);
                // Below the surface of the liquid the meat shows through it.
                if (sub > 0 && (v + 1) / 2 > 1 - sub)
                {
                    px = Mix(px, liquid, .66f);
                    if (Mathf.Abs((v + 1) / 2 - (1 - sub)) < .05f)
                        px = Mix(px, Hex("#fff4e0"), .3f);
                }

                a.Blend(x, y, px);
            }

            if (cut >= 1)
                return;
            // The cut end: an upright oval showing the skin round it, the jelly under the skin and the meat.
            float erx = Mathf.Max(3, rx * .13f), ery = ry * .86f, ecx = xCut - erx * .3f, ecy = cy + ry * .05f;
            for (int y = Mathf.FloorToInt(ecy - ery - 1); y <= ecy + ery + 1; y++)
            for (int x = Mathf.FloorToInt(ecx - erx - 1); x <= ecx + erx + 1; x++)
            {
                float u = (x + .5f - ecx) / erx, v = (y + .5f - ecy) / ery, r = Mathf.Sqrt(u * u + v * v);
                if (r > 1.15f)
                    continue;
                if (r > 1)
                {
                    a.Blend(x, y, Out, .9f);
                    continue;
                }

                if (crumble > 0 && Hash(x * 3 + seed, y * 5) < crumble * .45f)
                {
                    a.Blend(x, y, Shade(InnerColor(l), .3f, x, y));
                    continue;
                }

                bool rim = r > .8f && v < .5f, jelly = !rim && r > .64f && v < .55f;
                Color32 c = rim ? skin : jelly ? Jelly : InnerColor(l);
                a.Blend(x, y, Shade(c, .62f + (jelly ? .1f : 0) - v * .08f + (Vn(x, y / 2f + seed) - .5f) * .12f, x, y));
            }
        }

        /// <summary>
        /// One slice of 족발 lying flat, seen at a slant: a ring of glossy dark skin round most of it, a band of
        /// pale amber jelly under the skin, pinkish-tan meat in the middle with a seam or two, and the slab's cut side
        /// below. <paramref name="crumble"/> breaks it apart (cut while too hot).
        /// </summary>
        public static void Slice(PixelCanvas a, float cx, float cy, float w, float h, JbLook l, int seed, float crumble = 0)
        {
            float rx = w / 2, ry = h / 2;
            Color32 skin = SkinColor(l), inner = InnerColor(l);
            float tilt = (Hash(seed, 9) - .5f) * .5f, cs = Mathf.Cos(tilt), sn = Mathf.Sin(tilt);
            float gloss = C01(l.Glaze);

            float Shape(float px, float py)
            {
                float dx = px - cx, dy = py - cy;
                float u = (dx * cs + dy * sn) / rx, v = (-dx * sn + dy * cs) / ry;
                float wob = (Vn(Mathf.Atan2(v, u) * 2 + seed, seed * .3f) - .5f) * .22f;
                return (u * u + v * v) / (1 + wob);
            }

            for (int y = Mathf.FloorToInt(cy - ry - 3); y <= cy + ry + 4; y++)
            for (int x = Mathf.FloorToInt(cx - rx - 3); x <= cx + rx + 3; x++)
            {
                float px = x + .5f, py = y + .5f;
                float e = Shape(px, py), side = Shape(px, py - 2);
                float rough = crumble > 0 ? (Vn(x / 2f + seed, y / 2f) - .5f) * crumble * .8f : 0;
                if (e > 1 + rough)
                {
                    // The slab's thickness shows as a dark band below the face.
                    if (side <= 1 + rough)
                        a.Blend(x, y, Shade(Mix(skin, inner, .4f), .22f, x, y));
                    else if (Mathf.Min(e, side) < 1.28f + rough)
                        a.Blend(x, y, Out, .85f);
                    continue;
                }

                if (crumble > 0 && Vn(x / 1.6f + seed, y / 1.6f) < crumble * .5f)
                {
                    a.Blend(x, y, Shade(inner, .28f, x, y));
                    continue;
                }

                float dx = px - cx, dy = py - cy;
                float u = (dx * cs + dy * sn) / rx, v = (-dx * sn + dy * cs) / ry;
                float r = Mathf.Sqrt(e);
                bool front = v > .45f && Mathf.Abs(u) < .55f;
                Color32 c;
                float light;
                if (r > .78f && !front)
                {
                    c = skin;
                    light = .56f - v * .12f + (v < -.4f && u < .1f ? .2f : 0);
                    if (gloss > 0 && Hash(x * 7 + seed, y) < .12f * gloss && v < 0)
                        c = Mix(c, Hex("#ffe0b0"), .7f);
                }
                else if (r > .6f && !front)
                {
                    c = Jelly;
                    light = .74f + (Hash(x, y + seed) < .2f ? .1f : 0);
                }
                else
                {
                    c = inner;
                    light = .62f + (Vn(x / 1.3f + seed, y / 2.5f) - .5f) * .22f;
                    // A seam of connective tissue curving through the meat.
                    if (Mathf.Abs(Mathf.Sin(u * 3.2f + seed) * .35f + .05f - v) < .07f)
                    {
                        c = Mix(inner, Hex("#f0d8b8"), .55f);
                        light += .06f;
                    }
                }

                a.Blend(x, y, Shade(c, light, x, y));
            }
        }

        /// <summary>A garlic clove: a small cream teardrop, turning amber as it braises.</summary>
        public static void Clove(PixelCanvas a, float x, float y, float braise, int seed = 0)
        {
            if (ScenarioThirdArt.Garlic(a, x, y)) return;
            int px = Mathf.RoundToInt(x), py = Mathf.RoundToInt(y);
            bool flip = (seed & 1) == 1;
            Color32 c = Mix(GarlicC, Hex("#c07a34"), C01(braise) * .75f);
            string[] rows = { ".##..", "####.", "#####", "#####", ".###." };
            for (int j = 0; j < rows.Length; j++)
            for (int i = 0; i < 5; i++)
            {
                if (rows[j][flip ? 4 - i : i] != '#')
                    continue;
                float light = j == 0 ? .5f : .72f - j * .07f + (i == (flip ? 3 : 1) && j < 3 ? .2f : 0) - (i == (flip ? 0 : 4) ? .15f : 0);
                a.Blend(px + i - 2, py + j - 2, Shade(c, light, px + i, py + j));
            }

            a.Blend(px - 3, py + 1, Out, .5f);
            a.Blend(px + 3, py + 1, Out, .5f);
            a.FillRect(px - 2, py + 3, 5, 1, Out, .5f);
        }

        // ------------------------------------------------------------------ the cooker

        /// <summary>
        /// A stainless pressure cooker body seen from the front and above, a long black handle to the right and a
        /// short one to the left. <paramref name="inside"/> draws the contents into the mouth.
        /// </summary>
        public static void Cooker(PixelCanvas a, float cx, float cy, float rx, float ry, float depth, Action<PixelCanvas> inside = null)
        {
            a.Ellipse(cx + 4, cy + depth + ry * .5f, rx * .95f, ry * .6f, Rgba(0, 0, 0, .3f));
            // Handles.
            a.FillRect(cx + rx - 2, cy + 1, 34, 8, Out);
            a.FillRect(cx + rx - 1, cy + 2, 32, 6, Hex("#24242a"));
            a.FillRect(cx + rx - 1, cy + 2, 32, 1, Hex("#56566a"));
            a.FillRect(cx - rx - 11, cy + 1, 12, 7, Out);
            a.FillRect(cx - rx - 10, cy + 2, 10, 5, Hex("#24242a"));
            a.FillRect(cx - rx - 10, cy + 2, 10, 1, Hex("#56566a"));
            for (int y = Mathf.FloorToInt(cy - ry - 1); y <= cy + ry + depth + 1; y++)
            for (int x = Mathf.FloorToInt(cx - rx - 1); x <= cx + rx + 1; x++)
            {
                float nx = (x + .5f - cx) / rx, e = nx * nx + Sq((y + .5f - cy) / ry);
                bool body = e <= 1 || y >= cy && Mathf.Abs(nx) <= 1 && (y + .5f <= cy + depth || nx * nx + Sq((y + .5f - cy - depth) / ry) <= 1);
                if (!body)
                {
                    float ox = (x + .5f - cx) / (rx + 1.2f);
                    if (ox * ox + Sq((y + .5f - cy) / (ry + 1.2f)) <= 1 ||
                        y >= cy && Mathf.Abs(ox) <= 1 && (y + .5f <= cy + depth || ox * ox + Sq((y + .5f - cy - depth) / (ry + 1.2f)) <= 1))
                        a.Blend(x, y, Out);
                    continue;
                }

                float ei = Sq((x + .5f - cx) / (rx - 4)) + Sq((y + .5f - cy - 1) / (ry - 3));
                Color32 c;
                if (ei <= 1)
                    c = Sh(KitchenArt.Steel, .3f + (y - cy) / ry * .22f - nx * .1f, x, y);
                else if (e <= 1)
                    c = Sh(KitchenArt.Steel, .92f - nx * .25f, x, y);
                else
                {
                    // A rolled band under the rim where the lid locks, a bright streak down the left.
                    float down = y - cy;
                    float band = down > 2 && down < 6 ? -.12f : down >= 6 && down < 7 ? .14f : 0;
                    c = Sh(KitchenArt.Steel, .6f - nx * .36f + (Mathf.Abs(nx + .55f) < .06f ? .3f : 0) - down / (ry + depth) * .15f + band, x, y);
                }

                a.Blend(x, y, c);
            }

            // The bayonet lugs on the rim the lid turns under.
            foreach (float side in new[] { -1f, 1f })
            {
                float lx = Mathf.Round(cx + side * (rx - 1) - (side > 0 ? 4 : 0)), lyy = Mathf.Round(cy - 2);
                a.FillRect(lx - 1, lyy - 1, 7, 5, Out);
                a.FillRect(lx, lyy, 5, 3, KitchenArt.Steel[1]);
                a.FillRect(lx, lyy, 5, 1, KitchenArt.Steel[3]);
            }

            if (inside == null)
                return;
            inside(a);
            // The front of the rim over the contents.
            for (int y = Mathf.FloorToInt(cy); y <= cy + ry + 1; y++)
            for (int x = Mathf.FloorToInt(cx - rx); x <= cx + rx; x++)
            {
                float nx = (x + .5f - cx) / rx, e = nx * nx + Sq((y + .5f - cy) / ry);
                float ei = Sq((x + .5f - cx) / (rx - 4)) + Sq((y + .5f - cy - 1) / (ry - 3));
                if (e <= 1 && ei > 1)
                    a.Blend(x, y, Sh(KitchenArt.Steel, .9f - nx * .25f, x, y));
            }
        }

        /// <summary>
        /// The pressure cooker lid: a steel dome, its long black handle (turned away by <paramref name="twist"/> until it
        /// locks over the body's handle), the 추 in the middle rocking with <paramref name="rock"/>, and the little
        /// pressure pin, up while there is pressure.
        /// </summary>
        public static void Lid(PixelCanvas a, float cx, float cy, float rx, float ry, float lift, float twist, float rock, bool pin, float time)
        {
            cy -= lift;
            float hx = cx + rx - 4 - twist * 18, hy = cy - 4 - twist * 8;
            a.FillRect(hx - 2, hy - 1, 36 - twist * 6, 8, Out);
            a.FillRect(hx - 1, hy, 34 - twist * 6, 6, Hex("#24242a"));
            a.FillRect(hx - 1, hy, 34 - twist * 6, 1, Hex("#56566a"));
            float lrx = rx + 2, lry = ry + 1.5f;
            for (int y = Mathf.FloorToInt(cy - lry - 6); y <= cy + lry + 3; y++)
            for (int x = Mathf.FloorToInt(cx - lrx - 1); x <= cx + lrx + 1; x++)
            {
                float nx = (x + .5f - cx) / lrx, ny = (y + .5f - cy) / lry;
                float dome = (1 - Mathf.Min(1, nx * nx)) * 5 / lry;
                float e = nx * nx + Sq(ny + dome);
                bool skirt = Mathf.Abs(nx) <= 1 && y + .5f >= cy && y + .5f <= cy + 3 && nx * nx + Sq((y + .5f - cy - 3) / lry) <= 1;
                bool body = e <= 1 || skirt;
                if (!body)
                {
                    float ox = (x + .5f - cx) / (lrx + 1.2f);
                    if (ox * ox + Sq((y + .5f - cy) / (lry + 1.2f) + dome) <= 1 ||
                        Mathf.Abs(ox) <= 1 && y + .5f >= cy && y + .5f <= cy + 4.2f && ox * ox + Sq((y + .5f - cy - 3) / (lry + 1.2f)) <= 1)
                        a.Blend(x, y, Out);
                    continue;
                }

                float light = skirt && e > 1 ? .5f - nx * .3f : .78f - ny * .12f - nx * .22f;
                if (!skirt && Mathf.Abs(e - .55f) < .05f && nx < 0)
                    light += .2f;
                a.Blend(x, y, Sh(KitchenArt.Steel, light, x, y));
            }

            // The 추: a black weight on a short stem, rocking side to side while the steam escapes.
            float ox2 = Mathf.Round(Mathf.Sin(time * 26) * 1.4f * C01(rock));
            float wx = Mathf.Round(cx + ox2), wy = Mathf.Round(cy - 8);
            a.FillRect(wx - 5, wy - 5, 10, 8, Out);
            a.FillRect(wx - 4, wy - 4, 8, 6, Hex("#2c2c34"));
            a.FillRect(wx - 4, wy - 4, 8, 1, Hex("#6a6a7a"));
            a.FillRect(wx - 2, wy - 8, 4, 4, Out);
            a.FillRect(wx - 1, wy - 7, 2, 3, Hex("#3a3a44"));
            // The pressure pin, left of the weight.
            float px = Mathf.Round(cx - rx * .45f), py = Mathf.Round(cy - 5);
            a.FillRect(px - 2, py - 1, 5, 3, Out);
            a.FillRect(px - 1, py, 3, 1, KitchenArt.Steel[2]);
            if (pin)
            {
                a.FillRect(px - 1, py - 4, 3, 4, Out);
                a.FillRect(px, py - 3, 1, 3, Hex("#e8c040"));
            }
        }

        /// <summary>A jet of steam out of the 추 (or the valve) that wavers as it rises.</summary>
        public static void Jet(PixelCanvas a, float x, float y, float amount, float time)
        {
            if (amount <= 0)
                return;
            for (int i = 0; i < 26 * amount; i++)
            {
                float ph = (time * 2.2f + i * .137f) % 1;
                float px = x + Mathf.Sin(time * 3 + i) * ph * 8 + (Hash(i, 3) - .5f) * ph * 10, py = y - ph * 40 * (.6f + .4f * amount);
                float r = 1 + ph * 3;
                a.Ellipse(px, py, r, r * .8f, Rgba(250, 250, 255, (1 - ph) * .45f * C01(amount)));
            }
        }

        /// <summary>
        /// The liquid in the pot or cooker and the meat in it: the surface ellipse in <see cref="SauceColor"/>, the
        /// meat sitting low with how much of it is under, garlic cloves, bubbles and the glossy reduction.
        /// </summary>
        public static void Contents(PixelCanvas a, float cx, float cy, float rx, float ry, JbLook l, Color32 col, float level, float cover, float boil,
            float time, bool meat, float scum = 0)
        {
            float lr = rx * (.75f + .25f * C01(level)), lry = ry * (.75f + .25f * C01(level)), ly = cy + (1 - C01(level)) * 6;
            if (level > 0)
                for (int y = Mathf.FloorToInt(ly - lry); y <= ly + lry; y++)
                for (int x = Mathf.FloorToInt(cx - lr); x <= cx + lr; x++)
                {
                    float e = Sq((x + .5f - cx) / lr) + Sq((y + .5f - ly) / lry);
                    if (e > 1)
                        continue;
                    float light = .58f - (x - cx) / lr * .06f + (y - ly) / lry * .06f - (e > .84f ? .12f : 0);
                    if (y < ly && Mathf.Abs(e - .55f) < .05f && x < cx)
                        light += .22f + C01(l.Glaze) * .1f;
                    a.Blend(x, y, Shade(col, light, x, y), .72f + C01(l.Sauces / 8f) * .2f);
                }

            if (meat)
                Shank(a, cx + 2, ly - 7, rx * 1.55f, ry * 1.9f, l, 3, C01(cover), col);

            if (l.Sauces >= 8)
                for (int i = 0; i < 9; i++)
                {
                    float ang = Hash(i, 41) * Mathf.PI * 2, d = .72f + Hash(43, i) * .2f;
                    float gx = cx + Mathf.Cos(ang) * lr * d, gy = ly + Mathf.Sin(ang) * lry * d;
                    if (Mathf.Abs(gx - cx - 2) < rx * .8f && gy < ly + 8 && meat)
                        continue;
                    Clove(a, gx, gy, l.Braise, i);
                }

            if (scum > 0)
                for (int i = 0; i < 18 * scum; i++)
                {
                    float ang = Hash(i, 51) * Mathf.PI * 2, d = .55f + Hash(53, i) * .4f;
                    float fx = cx + Mathf.Cos(ang) * lr * d, fy = ly + Mathf.Sin(ang) * lry * d;
                    a.Ellipse(fx, fy, 2.4f, 1.4f, Hex("#cfc6b8"));
                    a.Ellipse(fx - .5f, fy - .5f, 1.4f, .8f, Hex("#efe8dc"));
                }

            if (boil > 0 && level > 0)
                for (int i = 0; i < 18 * boil; i++)
                {
                    float clock = time * (1.3f + C01(l.Glaze) * -.5f) + i * .31f, ph = clock % 1;
                    int cyc = Mathf.FloorToInt(clock);
                    float bx = cx + (Hash(i, cyc) - .5f) * lr * 1.7f, by = ly + (Hash(cyc, i + 5) - .5f) * lry * 1.6f;
                    if (Sq((bx - cx) / lr) + Sq((by - ly) / lry) > .8f || meat && Mathf.Abs(bx - cx) < rx * .45f && by < ly + 3)
                        continue;
                    float r = .8f + ph * (1.4f + C01(l.Glaze) * 1.2f);
                    a.Ellipse(bx, by, r + .8f, (r + .8f) * .7f, Shade(col, .32f, (int)bx, (int)by));
                    a.Ellipse(bx, by, r, r * .7f, Shade(col, .8f, (int)bx, (int)by));
                }
        }

        // ------------------------------------------------------------------ the sauces, ready in their own cups

        /// <summary>
        /// One of the prepared sauces at its place on the counter (<paramref name="kind"/> as in <see cref="Names"/>):
        /// a little brown bottle of 쌍화탕, measuring cups of 물, 진간장 and 맛술, small dishes of 흑설탕, 물엿,
        /// 굴소스 and 노추, a saucer of garlic. <paramref name="full"/> false draws it emptied.
        /// </summary>
        public static void Prep(PixelCanvas a, float cx, float cy, int kind, bool full)
        {
            switch (kind)
            {
                case 0:
                    Bottle(a, cx, cy, full);
                    break;
                case 1:
                    GlassCup(a, cx, cy, 20, 24, WaterC, full ? .85f : 0, true);
                    break;
                case 2:
                    GlassCup(a, cx, cy, 14, 16, SoyC, full ? .75f : 0, false);
                    break;
                case 5:
                    GlassCup(a, cx, cy, 16, 19, Hex("#e8c870"), full ? .8f : 0, false);
                    break;
                default:
                    Saucer(a, cx, cy, kind, full);
                    break;
            }
        }

        private static void Bottle(PixelCanvas a, float cx, float cy, bool full)
        {
            float x0 = Mathf.Round(cx - 5), y0 = Mathf.Round(cy - 16);
            a.Ellipse(cx + 2, cy + 6, 8, 2.5f, Rgba(0, 0, 0, .28f));
            a.FillRect(x0 - 1, y0 + 5, 12, 18, Out);
            a.FillRect(x0 + 2, y0 - 1, 6, 7, Out);
            a.FillRect(x0 + 3, y0, 4, 3, Hex("#c8a040"));
            a.FillRect(x0 + 3, y0 + 3, 4, 3, Hex("#6a3a18"));
            for (int y = 0; y < 16; y++)
            for (int x = 0; x < 10; x++)
            {
                Color32 c = full || y < 6 ? Hex("#7a3e18") : Hex("#c89a6a");
                float light = .55f - (x - 4.5f) / 10 * .3f + (x == 2 ? .3f : 0);
                if (y > 5 && y < 11)
                    c = Hex("#f0e6d0");
                a.Blend((int)x0 + x, (int)y0 + 6 + y, Shade(c, light, (int)x0 + x, y), y > 5 && y < 11 ? 1 : .95f);
            }
        }

        /// <summary>A small glass measuring cup with a spout, filled to <paramref name="level"/>.</summary>
        public static void GlassCup(PixelCanvas a, float cx, float cy, float w, float h, Color32 col, float level, bool marks)
        {
            float x0 = Mathf.Round(cx - w / 2), y0 = Mathf.Round(cy - h / 2);
            a.Ellipse(cx + 2, y0 + h + 1, w * .55f, 2.5f, Rgba(0, 0, 0, .28f));
            a.FillRect(x0 - 1, y0 - 1, w + 2, h + 2, Out, .8f);
            a.FillRect(x0 - 2, y0 - 1, 2, 2, Out, .8f);
            a.FillRect(x0, y0, w, h, Hex("#eef6f8"), .62f);
            if (level > 0)
            {
                float top = y0 + h * (1 - level);
                for (int y = Mathf.FloorToInt(top); y < y0 + h; y++)
                for (int x = (int)x0; x < x0 + w; x++)
                    a.Blend(x, y, Shade(col, y == Mathf.FloorToInt(top) ? .85f : .6f - (x - x0) / w * .18f, x, y));
            }

            if (marks)
                for (int i = 1; i < 4; i++)
                    a.FillRect(x0 + w - 4, y0 + i * h / 4, 3, 1, Hex("#c83a2a"), .8f);
            a.FillRect(x0 + 1, y0 + 1, 1, h - 2, Hex("#ffffff"), .6f);
        }

        private static void Saucer(PixelCanvas a, float cx, float cy, int kind, bool full)
        {
            float rx = kind == 7 ? 16 : 13, ry = kind == 7 ? 8 : 6.5f;
            a.Ellipse(cx + 2, cy + 3, rx, ry, Rgba(0, 0, 0, .28f));
            a.Ellipse(cx, cy + 1.5f, rx + 1, ry + 1, Out);
            a.Ellipse(cx, cy + 1.5f, rx, ry, Shade(Hex("#f4ecdc"), .55f, 0, 0));
            a.Ellipse(cx, cy, rx + 1, ry + 1, Out);
            a.Ellipse(cx, cy, rx, ry, Shade(Hex("#f4ecdc"), .88f, 0, 0));
            a.Ellipse(cx, cy + .5f, rx - 2.5f, ry - 1.8f, Shade(Hex("#e8dcc8"), .75f, 0, 0));
            if (!full)
                return;
            switch (kind)
            {
                case 3: // 흑설탕: a heap of dark moist crystals.
                    for (int y = -3; y <= 2; y++)
                    for (int x = -6; x <= 6; x++)
                        if (x * x / 36f + y * y / 9f <= 1)
                            a.Blend((int)cx + x, (int)cy + y, Shade(Hex("#5a2e14"), .5f - y * .08f + (Hash(x + 9, y + 9) < .25f ? .25f : 0), x, y));
                    break;
                case 4: // 물엿: a clear, glossy amber pool.
                    a.Ellipse(cx, cy + .5f, 7, 3, Hex("#c8822a"));
                    a.Ellipse(cx - 1, cy, 5, 2, Hex("#e8a848"));
                    a.FillRect(cx - 4, cy - 1, 2, 1, Hex("#fff0c8"));
                    break;
                case 6: // 굴소스: a thick dark dollop.
                    a.Ellipse(cx, cy, 5, 2.6f, Hex("#2a160a"));
                    a.Ellipse(cx - 1, cy - .5f, 3.5f, 1.6f, Hex("#4a2a14"));
                    a.FillRect(cx - 2, cy - 1, 1, 1, Hex("#a87850"));
                    break;
                case 7: // 마늘 한 줌.
                    for (int i = 0; i < 9; i++)
                        Clove(a, cx - 10 + (i % 5) * 5 + (i / 5) * 2.5f, cy - 3 + (i / 5) * 4, 0, i);
                    break;
                default: // 노추: near black, glossy.
                    a.Ellipse(cx, cy + .5f, 7, 3, NochuC);
                    a.Ellipse(cx - 2, cy, 3, 1.2f, Hex("#4a2414"));
                    a.FillRect(cx - 3, cy - 1, 1, 1, Hex("#c89068"));
                    break;
            }
        }

        /// <summary>A little dish of salt and the measuring spoon (1 작은술) beside it.</summary>
        public static void SaltDish(PixelCanvas a, float cx, float cy, bool full)
        {
            a.Ellipse(cx + 2, cy + 3, 11, 5, Rgba(0, 0, 0, .28f));
            a.Ellipse(cx, cy, 12, 6, Out);
            a.Ellipse(cx, cy, 11, 5, Shade(Hex("#f4ecdc"), .85f, 0, 0));
            if (!full)
                return;
            for (int y = -2; y <= 1; y++)
            for (int x = -6; x <= 6; x++)
                if (x * x / 36f + y * y / 4f <= 1)
                    a.Blend((int)cx + x, (int)cy + y, Hash(x + 20, y + 20) < .3f ? Hex("#ffffff") : Hex("#e6e2da"));
        }
    }
}
