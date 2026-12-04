using UnityEngine;
using static FantasyClinaryArk.Px;

namespace FantasyClinaryArk
{
    /// <summary>How one round of 가지 looks at a moment of the A01 course.</summary>
    internal struct RoundLook
    {
        public float Seasoned;   // sugar and salt crystals on the face (0-1)
        public float Sweat;      // water drawn out of the flesh (0-1)
        public float Starch;     // potato starch coat (0-1)
        public float Fry;        // browning of the coat: .85-1.05 golden, above that dark
    }

    /// <summary>
    /// A01 가지튀김 drawn like the rest of the kitchen: the long Korean 가지 lying on the board, the thick rounds
    /// with their purple skin, cream flesh and ring of seeds, the sugar and salt and the beads of water they draw
    /// out, the clumpy potato-starch coat, a wide frying pan of oil, the lace of starch water (튀김꽃) and the plate.
    /// </summary>
    internal static class EggplantArt
    {
        private static readonly Color32 Out = KitchenArt.Out;
        public static readonly Color32 SkinC = Hex("#5b2a63"), SkinDark = Hex("#2e1236"), FleshC = Hex("#ebe5bf"), FleshEdge = Hex("#cbd29a"),
            SeedC = Hex("#8a7442"), StarchC = Hex("#ece7db"), WaterC = Hex("#dcecf0");
        public const float Ppcm = 6;      // board, tray and pan share one scale
        public const float Diameter = 4.5f;

        public static Color32 Shade(Color32 c, float light, int x, int y) => DongpoArt.Shade(c, light, x, y);

        /// <summary>The starch coat as it fries: chalk white → pale gold → golden (.85-1.05) → brown → burnt.</summary>
        public static Color32 FryColor(float fry)
        {
            if (fry < .5f)
                return Mix(StarchC, Hex("#f2dca2"), fry / .5f);
            if (fry < .95f)
                return Mix(Hex("#f2dca2"), Hex("#e2a84c"), (fry - .5f) / .45f);
            if (fry < 1.2f)
                return Mix(Hex("#e2a84c"), Hex("#a8642a"), (fry - .95f) / .25f);
            return Mix(Hex("#a8642a"), Hex("#4a2612"), Mathf.Clamp01((fry - 1.2f) / .3f));
        }

        // ------------------------------------------------------------------ whole 가지

        /// <summary>
        /// A long 가지 lying on its side from <paramref name="x0"/> (the cut end, flesh showing) to <paramref name="x1"/>
        /// (the trimmed stem end).
        /// </summary>
        public static void Whole(PixelCanvas a, float x0, float x1, float cy, float r, int seed, bool cut = true)
        {
            if (x1 - x0 < 1)
                return;
            const float stemLen = 13;
            float full = x1 - x0;
            a.Ellipse((x0 + x1) / 2 + 4, cy + r * .9f, full / 2 + 8, r * .32f, Rgba(0, 0, 0, .28f));
            float face = r * .3f;

            // Radius along the body: a little fuller toward the blossom end, rounded there unless it has been cut,
            // narrowing into the green cap at the stem end.
            float Radius(float x)
            {
                float u = Mathf.Clamp01((x - x0) / Mathf.Max(1, full));
                float rr = r * (1.04f - .16f * u);
                float tip = x1 - x;
                if (tip < r * .7f)
                    rr *= Mathf.Lerp(.72f, 1, Mathf.Clamp01(tip / (r * .7f)));
                if (!cut)
                {
                    float d = x - x0;
                    if (d < r * .8f)
                        rr *= Mathf.Sqrt(Mathf.Max(0, 1 - Sq(1 - d / (r * .8f))));
                }

                return rr;
            }

            bool Inside(int x, int y)
            {
                float px = x + .5f;
                if (px < x0 - (cut ? face : 0) || px > x1)
                    return false;
                float rr = Radius(Mathf.Max(px, x0));
                if (cut && px < x0)
                    return Sq((px - x0) / face) + Sq((y + .5f - cy) / Radius(x0)) <= 1;
                return Mathf.Abs(y + .5f - cy) <= rr;
            }

            for (int y = Mathf.FloorToInt(cy - r - 2); y <= cy + r + 2; y++)
            for (int x = Mathf.FloorToInt(x0 - face - 2); x <= x1 + 2; x++)
            {
                if (!Inside(x, y))
                {
                    if (Inside(x - 1, y) || Inside(x + 1, y) || Inside(x, y - 1) || Inside(x, y + 1))
                        a.Blend(x, y, Out);
                    continue;
                }

                float px = x + .5f, rr = Radius(Mathf.Max(px, x0)), v = (y + .5f - cy) / rr;
                if (cut && px < x0 + face * Mathf.Sqrt(Mathf.Max(0, 1 - v * v)))
                {
                    // The cut face: flesh with a ring of seeds inside the purple rim.
                    float e = Sq((px - x0) / face) + v * v;
                    Color32 c = e > .8f ? SkinC : Mix(FleshC, FleshEdge, e);
                    if (e > .28f && e < .5f && Hash(x * 5 + seed, y * 3) < .45f)
                        c = SeedC;
                    a.Blend(x, y, Shade(c, e > .8f ? .5f : .76f - v * .1f, x, y));
                    continue;
                }

                // Glossy purple-black skin: a bright streak along the upper third, dark underneath.
                float light = .58f - v * .34f;
                if (v > -.66f && v < -.4f)
                    light += .3f;
                if (v > -.56f && v < -.48f && Hash(x / 4, seed) < .5f)
                    light += .15f;
                if (Vn(x / 11f + seed, y / 4f) > .74f)
                    light -= .06f;
                a.Blend(x, y, Shade(SkinC, light, x, y));
            }

            if (!cut)
            {
                // A small brown scar where the blossom was.
                a.FillRect(Mathf.Round(x0 + 1), Mathf.Round(cy - 1), 2, 2, Hex("#6a4a2a"));
            }

            // The green cap (calyx) folded back over the stem end, and the woody stem.
            float cx = x1 - r * .55f;
            for (int y = Mathf.FloorToInt(cy - r - 2); y <= cy + r + 2; y++)
            for (int x = Mathf.FloorToInt(cx - r * .9f); x <= x1 + 1; x++)
            {
                float v = (y + .5f - cy) / Radius(Mathf.Min(x, x1 - 1));
                if (Mathf.Abs(v) > 1.05f)
                    continue;
                // Pointed sepals reaching back along the body.
                float reach = r * (.55f + .35f * Mathf.Abs(Mathf.Sin(v * 3.2f + seed)));
                if (x + .5f < x1 - reach - r * .3f)
                    continue;
                float light = .6f - v * .3f + ((x + y) % 5 == 0 ? .1f : 0);
                a.Blend(x, y, Shade(Hex("#5f7a3a"), light, x, y));
            }

            a.FillRect(x1 - 1, cy - 4, stemLen + 2, 7, Out);
            a.FillRect(x1, cy - 3, stemLen, 5, Hex("#6f8a46"));
            a.FillRect(x1, cy - 3, stemLen, 1, Hex("#9cb468"));
            a.FillRect(x1 + stemLen - 2, cy - 3, 2, 5, Hex("#a8a070"));
        }

        // ------------------------------------------------------------------ one round

        /// <summary>
        /// One round lying flat with its cut face up: cream flesh with a ring of seeds inside a thin purple rim, and
        /// the skin showing as a band around the side.
        /// </summary>
        public static void Round(PixelCanvas a, float cx, float cy, float d, float thick, RoundLook l, int seed)
        {
            if (ScenarioCookingSprites.Round(a, cx, cy, d, thick, l)) return;
            float rx = d / 2, ry = rx * .66f;
            thick = Mathf.Max(1, thick);
            for (int y = Mathf.FloorToInt(cy - ry - 1); y <= cy + ry + thick + 1; y++)
            for (int x = Mathf.FloorToInt(cx - rx - 1); x <= cx + rx + 1; x++)
            {
                float nx = (x + .5f - cx) / rx, ny = (y + .5f - cy) / ry;
                float e = nx * nx + ny * ny;
                // Starch clumps stick out of the outline a little.
                float clump = l.Starch > .2f ? (Vn(x / 2.2f + seed, y / 2.2f) > .74f ? .22f * l.Starch : 0) : 0;
                bool top = e <= 1 + clump;
                bool side = Mathf.Abs(nx) <= 1 && y + .5f > cy && (y + .5f <= cy + thick || nx * nx + Sq((y + .5f - cy - thick) / ry) <= 1);
                if (!top && !side)
                {
                    float ox = (x + .5f - cx) / (rx + 1.1f);
                    if (ox * ox + Sq((y + .5f - cy) / (ry + 1.1f)) <= 1.1f + clump ||
                        Mathf.Abs(ox) <= 1 && y + .5f > cy && y + .5f <= cy + thick + ry + 1.2f &&
                        ox * ox + Sq((y + .5f - cy - thick) / (ry + 1.1f)) <= 1)
                        a.Blend(x, y, Out);
                    continue;
                }

                Color32 c;
                float light;
                if (top && e <= .8f)
                {
                    // The cut face.
                    float r = Mathf.Sqrt(e);
                    c = Mix(FleshC, FleshEdge, Mathf.Clamp01(r * 1.1f));
                    if (r > .48f && r < .66f && Hash(x * 7 + seed, y * 11) < .4f)
                        c = Mix(SeedC, FleshC, .2f);
                    if (r < .14f && Hash(x * 3, y * 5 + seed) < .5f)
                        c = Mix(SeedC, FleshC, .45f);
                    // Salt and sugar draw the water out: the flesh turns translucent and greener.
                    if (l.Sweat > 0)
                        c = Mix(c, Hex("#c9c486"), l.Sweat * .55f);
                    light = .78f - ny * .1f - nx * .06f;
                }
                else if (top)
                {
                    // The thin purple rim of skin.
                    c = SkinC;
                    light = .5f - ny * .1f;
                }
                else
                {
                    // The side of the round is all skin.
                    c = SkinC;
                    light = .44f - nx * .16f + (Mathf.Abs(nx + .45f) < .14f ? .22f : 0);
                }

                // Potato starch coats everything, thicker in lumps.
                bool flesh = top && e <= .8f;
                if (l.Starch > 0)
                {
                    float n = Vn(x / 2.6f + seed * 1.7f, y / 2.1f);
                    // The wet flesh takes a thick coat; the slick purple skin only a patchy dusting.
                    float grip = flesh ? 1.15f : .5f;
                    float cover = Mathf.Clamp01(l.Starch * grip - (1 - n) * .6f + (clump > 0 ? .45f : 0));
                    if (cover > 0)
                    {
                        Color32 coat = l.Fry > 0 ? FryColor(l.Fry + (n - .5f) * .25f + (clump > 0 ? .12f : 0) + (flesh ? 0 : .1f)) : StarchC;
                        // Wet spots soak the starch: a little greyer where the water came out.
                        if (l.Fry <= 0 && l.Sweat > .3f && n < .45f)
                            coat = Mix(coat, Hex("#d6d2c2"), .5f);
                        c = Mix(c, coat, cover * (flesh ? .92f : .8f));
                        light = Mathf.Lerp(light, .6f + (n - .5f) * .34f + (clump > 0 ? .14f : 0) - (top ? 0 : .14f), cover);
                    }
                }
                else if (l.Fry > 0)
                    c = Mix(c, FryColor(l.Fry), .5f);

                // Fried skin goes a deep purple-brown.
                if (l.Fry > .4f && !flesh)
                    c = Mix(c, SkinDark, Mathf.Clamp01((l.Fry - .4f) * .8f));
                a.Blend(x, y, Shade(c, light, x, y));
            }

            // Crystals of sugar and salt, dissolving as the water comes out.
            float crystals = l.Seasoned * (1 - l.Sweat * .85f) * (1 - l.Starch);
            for (int i = 0; i < 14 * crystals; i++)
            {
                float px = cx + (Hash(i, seed) - .5f) * rx * 1.3f, py = cy + (Hash(seed, i + 7) - .5f) * ry * 1.3f;
                a.FillRect(Mathf.Round(px), Mathf.Round(py), 1, 1, i % 3 == 0 ? Hex("#fffdf4") : Hex("#f4f1e8"));
            }

            // Beads of water.
            float beads = l.Sweat * (1 - l.Starch);
            for (int i = 0; i < 8 * beads; i++)
            {
                float ang = Hash(i + 31, seed) * Mathf.PI * 2, rr = Mathf.Sqrt(Hash(seed, i + 41)) * .72f;
                float px = Mathf.Round(cx + Mathf.Cos(ang) * rr * rx - 1), py = Mathf.Round(cy + Mathf.Sin(ang) * rr * ry - 1);
                // A round drop: shadow under, clear body, a bright glint.
                a.FillRect(px, py + 2, 3, 1, Hex("#8f9258"), .8f);
                a.FillRect(px, py, 3, 2, Hex("#e6f1ee"), .85f);
                a.FillRect(px, py, 1, 1, Color.white);
            }
        }

        /// <summary>Where the rounds lie: <paramref name="n"/> spots in rows across an ellipse.</summary>
        public static Vector2[] Spots(int n, float rx, float ry, float pitchX, float pitchY)
        {
            var list = new System.Collections.Generic.List<Vector2>();
            int rows = Mathf.Max(1, Mathf.RoundToInt(ry * 2 / pitchY));
            for (int pass = 0; list.Count < n && pass < 3; pass++)
            {
                list.Clear();
                for (int r = 0; r < rows && list.Count < n; r++)
                {
                    float dy = (r - (rows - 1) / 2f) * pitchY;
                    float half = rx * Mathf.Sqrt(Mathf.Max(0, 1 - Sq(dy / (ry + pitchY * .3f))));
                    int cols = Mathf.Max(1, Mathf.FloorToInt(half * 2 / pitchX) + 1);
                    for (int c = 0; c < cols && list.Count < n; c++)
                        list.Add(new Vector2((c - (cols - 1) / 2f) * pitchX + (r % 2) * 2, dy));
                }

                pitchX *= .9f;
                pitchY *= .9f;
                rows = Mathf.Max(1, Mathf.RoundToInt(ry * 2 / pitchY));
            }

            return list.ToArray();
        }

        // ------------------------------------------------------------------ tray

        /// <summary>A rectangular stainless tray seen from above and in front.</summary>
        public static void Tray(PixelCanvas a, float cx, float cy, float w, float h)
        {
            float x0 = Mathf.Round(cx - w / 2), y0 = Mathf.Round(cy - h / 2);
            a.FillRect(x0 + 4, y0 + h + 1, w, 5, Rgba(0, 0, 0, .25f));
            a.FillRect(x0 - 1, y0 - 1, w + 2, h + 6, Out);
            for (int y = 0; y < h + 4; y++)
            for (int x = 0; x < w; x++)
            {
                bool lip = x < 3 || x >= w - 3 || y < 3 || y >= h - 2;
                float light = y >= h ? .48f - (y - h) * .05f : lip ? .86f - x / w * .2f : .46f + (1 - y / h) * .12f - x / w * .08f;
                if (!lip && y < h && Mathf.Abs(x - y * 1.6f - w * .2f) < 3)
                    light += .14f;
                a.Blend((int)x0 + x, (int)y0 + y, Sh(KitchenArt.Steel, light, x, y));
            }
        }

        // ------------------------------------------------------------------ pan, oil, lace

        /// <summary>The wide frying pan's back half (handle, rim, inside) drawn before the oil and food.</summary>
        public static void Pan(PixelCanvas a, float cx, float cy, float rx, float ry)
        {
            // Long wooden handle off to the right.
            float hx = cx + rx - 4;
            a.FillRect(hx, cy - 6, 22, 10, Out);
            a.FillRect(hx + 1, cy - 5, 20, 8, Sh(KitchenArt.Iron, .5f, 0, 0));
            a.FillRect(hx + 20, cy - 7, 56, 13, Out);
            for (int x = 0; x < 54; x++)
            for (int y = 0; y < 11; y++)
                a.Blend((int)(hx + 21 + x), (int)(cy - 6 + y), Sh(KitchenArt.Wood, .62f - y * .05f + (y == 2 ? .2f : 0), x, y));
            a.Ellipse(hx + 70, cy, 2, 2, Out);

            a.Ellipse(cx + 4, cy + 10, rx + 4, ry + 4, Rgba(0, 0, 0, .35f));
            for (int y = Mathf.FloorToInt(cy - ry - 2); y <= cy + ry + 8; y++)
            for (int x = Mathf.FloorToInt(cx - rx - 2); x <= cx + rx + 2; x++)
            {
                float nx = (x + .5f - cx) / rx, ny = (y + .5f - cy) / ry;
                float e = nx * nx + ny * ny;
                bool body = e <= 1 || Mathf.Abs(nx) <= 1 && y + .5f > cy && nx * nx + Sq((y + .5f - cy - 6) / ry) <= 1;
                if (!body)
                {
                    float ox = (x + .5f - cx) / (rx + 1.2f);
                    if (ox * ox + Sq((y + .5f - cy) / (ry + 1.2f)) <= 1 ||
                        Mathf.Abs(ox) <= 1 && y > cy && ox * ox + Sq((y + .5f - cy - 6) / (ry + 1.2f)) <= 1)
                        a.Blend(x, y, Out);
                    continue;
                }

                float ei = Sq((x + .5f - cx) / (rx - 4)) + Sq((y + .5f - cy - 1) / (ry - 3));
                float light;
                if (ei <= 1)
                    light = .3f + (ny + 1) * .12f - nx * .05f + (Mathf.Abs(Mathf.Sqrt(ei) - .7f) < .03f ? .08f : 0);
                else if (e <= 1)
                    light = ny < 0 ? .5f - nx * .15f : .7f - nx * .2f;
                else
                    light = .36f - nx * .18f;
                a.Blend(x, y, Sh(KitchenArt.Iron, light, x, y));
            }
        }

        /// <summary>Oil filling the pan: <paramref name="level"/> 0-1 spreads it from a puddle to the walls.</summary>
        public static void Oil(PixelCanvas a, float cx, float cy, float rx, float ry, float level, float heat, float time)
        {
            if (level <= 0)
                return;
            float k = Mathf.Lerp(.35f, 1, Mathf.Clamp01(level));
            float orx = (rx - 5) * k, ory = (ry - 4) * k;
            for (int y = Mathf.FloorToInt(cy - ory); y <= cy + ory + 1; y++)
            for (int x = Mathf.FloorToInt(cx - orx); x <= cx + orx; x++)
            {
                float e = Sq((x + .5f - cx) / orx) + Sq((y + .5f - cy - 1) / ory);
                if (e > 1)
                    continue;
                // Clear amber oil over the dark pan: warm tint, brighter toward the front where it is deepest.
                a.Blend(x, y, Hex("#f2a626"), .28f + .14f * Mathf.Clamp01(level) + (1 - e) * .08f);
                if (e > .9f)
                    a.Blend(x, y, Hex("#f0c860"), .35f);   // the bright meniscus at the edge
                // A few long reflections of the light, wobbling once the oil is hot.
                float wob = Mathf.Sin(x * .09f + time * (.6f + heat * 3)) * 1.5f * heat;
                float band = Mathf.Abs(y + .5f - (cy - ory * .45f) - wob - (x - cx) * .12f);
                if (band < .8f && Hash(x / 6, 3) < .6f)
                    a.Blend(x, y, Hex("#fff0c0"), .35f + heat * .15f);
            }
        }

        /// <summary>Tiny bubbles fizzing around something frying.</summary>
        public static void Fizz(PixelCanvas a, float cx, float cy, float rx, float ry, float amount, float time, int seed)
        {
            int n = Mathf.RoundToInt(10 * amount);
            for (int i = 0; i < n; i++)
            {
                float ang = Hash(i, seed) * Mathf.PI * 2 + time * (1.5f + Hash(seed, i) * 2);
                float rr = 1.05f + Hash(i + 3, seed) * .3f;
                float x = cx + Mathf.Cos(ang) * rx * rr, y = cy + Mathf.Sin(ang) * ry * rr + 2;
                bool pop = (time * 6 + Hash(i, seed + 9) * 6) % 6 < 1;
                a.FillRect(Mathf.Round(x), Mathf.Round(y), pop ? 2 : 1, 1, Hex("#fff7d6"), pop ? .9f : .7f);
            }
        }

        /// <summary>Distance to the nearest jittered cell point and that cell's random value.</summary>
        private static float Hole(float x, float y, float cell, int seed, out float h)
        {
            int ci = Mathf.FloorToInt(x / cell), cj = Mathf.FloorToInt(y / cell);
            float d1 = 99;
            h = 0;
            for (int j = cj - 1; j <= cj + 1; j++)
            for (int i = ci - 1; i <= ci + 1; i++)
            {
                float px = (i + .2f + Hash(i * 7 + seed, j * 13) * .6f) * cell, py = (j + .2f + Hash(i * 11, j * 5 + seed) * .6f) * cell;
                float d = Mathf.Sqrt(Sq(x - px) + Sq((y - py) * 1.5f));
                if (d < d1)
                {
                    d1 = d;
                    h = Hash(i * 3 + seed, j * 17);
                }
            }

            return d1;
        }

        /// <summary>
        /// The lace of starch water (튀김꽃) spreading over the oil and joining the rounds: a thin crisp sheet full of
        /// holes, ragged at the edge. <paramref name="cover"/> is how much was poured over each fifth of the pan, left to
        /// right; <paramref name="density"/> leaves only scraps (the bits that lie over the rounds).
        /// </summary>
        public static void Lace(PixelCanvas a, float cx, float cy, float rx, float ry, float[] cover, float fry, float time, bool bubbling,
            float density = 1, int seed = 1)
        {
            bool Strand(int x, int y, out float c)
            {
                float nx = (x + .5f - cx) / rx, ny = (y + .5f - cy) / ry;
                float e = nx * nx + ny * ny;
                c = 0;
                // A ragged outline rather than a clean ellipse.
                if (e > .82f + Vn(x / 5f + seed, y / 4f) * .25f)
                    return false;
                int band = Mathf.Clamp(Mathf.FloorToInt((nx + 1) / 2 * cover.Length), 0, cover.Length - 1);
                c = Mathf.Clamp01(cover[band]) * density;
                if (c <= .05f)
                    return false;
                // Patches the starch water did not reach.
                if (Vn(x / 9f + seed * 3, y / 6f) > .3f + c * .8f)
                    return false;
                // Holes of every size, bigger where less was poured.
                float d = Hole(x, y, 5.5f, seed, out float h);
                return d > .6f + h * 1.9f + (1 - c) * 1.6f;
            }

            for (int y = Mathf.FloorToInt(cy - ry); y <= cy + ry + 1; y++)
            for (int x = Mathf.FloorToInt(cx - rx); x <= cx + rx; x++)
            {
                if (!Strand(x, y, out float c))
                {
                    // A dark line under each strand gives it some thickness.
                    if (Strand(x, y - 1, out _))
                        a.Blend(x, y, Hex("#5a3410"), .45f);
                    continue;
                }

                float f = fry + (Hash(x / 3, y / 3 + seed) - .5f) * .2f;
                Color32 col = FryColor(Mathf.Max(.12f, f));
                bool lit = !Strand(x, y - 1, out _);
                a.Blend(x, y, Shade(col, lit ? .86f : .62f, x, y), Mathf.Clamp01(.65f + c));
            }

            if (!bubbling)
                return;
            for (int i = 0; i < 36; i++)
            {
                float x = cx + (Hash(i, 71) - .5f) * rx * 1.7f, y = cy + (Hash(73, i) - .5f) * ry * 1.6f;
                if ((time * 4 + Hash(i, 75) * 4) % 4 < 1.4f)
                    a.FillRect(Mathf.Round(x), Mathf.Round(y), 1, 1, Hex("#fff7d6"), .8f);
            }
        }

        // ------------------------------------------------------------------ bowls, bags, plate

        private static PixelSprite starchBag, waterCup;

        /// <summary>A paper bag of potato starch with the white powder showing at the top.</summary>
        public static PixelSprite StarchBag => starchBag ??= Make(28, 34, (x, y) =>
        {
            if (y < 6)
                return x > 3 && x < 24 && y > 1 ? Shade(StarchC, .7f + (Hash(x, y) - .5f) * .3f, x, y) : None;
            if (x < 1 || x > 26)
                return None;
            float light = .72f - x / 28f * .25f + (y == 6 ? .2f : 0);
            Color32 c = Hex("#d9c7a0");
            if (y > 12 && y < 24 && x > 5 && x < 22)
                c = y > 16 && y < 20 ? Hex("#c84a3a") : Hex("#f4eedc");
            return Shade(c, light, x, y);
        }, Out);

        /// <summary>A measuring cup that holds 1 컵 (200ml), filled to <paramref name="level"/>.</summary>
        public static PixelSprite Cup(float level, bool milky)
        {
            if (waterCup != null && level >= 1 && !milky)
                return waterCup;
            PixelSprite s = Make(22, 26, (x, y) =>
            {
                if (x < 1 || x > 20 || y < 1)
                    return None;
                if (x > 17 && y > 6 && y < 16)
                    return x == 18 || x == 20 || y == 7 || y == 15 ? Shade(Hex("#d4e8ee"), .7f, x, y) : None;
                if (x > 16)
                    return None;
                float fill = 25 - level * 22;
                Color32 glass = Hex("#d4e8ee");
                if (y >= fill)
                    return Shade(milky ? Hex("#efeee6") : Hex("#bfdde6"), .62f - x / 20f * .2f, x, y);
                if (y % 6 == 0 && x > 10 && x < 15)
                    return Shade(Hex("#5a7a86"), .5f, x, y);
                return x == 1 || x == 16 ? Shade(glass, .8f, x, y) : Shade(glass, .9f, x, y);
            }, Out);
            if (level >= 1 && !milky)
                waterCup = s;
            return s;
        }

        /// <summary>A round serving plate: cream glaze, a thin dark band, the well in the middle.</summary>
        public static void Plate(PixelCanvas a, float cx, float cy, float rx, float ry)
        {
            a.Ellipse(cx + 5, cy + 8, rx + 2, ry + 2, Rgba(0, 0, 0, .3f));
            a.Ellipse(cx, cy, rx + 1, ry + 1, Out);
            for (int y = Mathf.FloorToInt(cy - ry); y <= cy + ry; y++)
            for (int x = Mathf.FloorToInt(cx - rx); x <= cx + rx; x++)
            {
                float e = Sq((x + .5f - cx) / rx) + Sq((y + .5f - cy) / ry);
                if (e > 1)
                    continue;
                float r = Mathf.Sqrt(e);
                float light = r > .72f ? .86f - (y - cy) / ry * .12f : .7f + (cy - y) / ry * .08f;
                Color32 c = r > .9f && r < .95f ? Hex("#3a4a6a") : Hex("#f4ecdc");
                if (Mathf.Abs(r - .72f) < .03f)
                    light -= .14f;
                a.Blend(x, y, Shade(c, light, x, y));
            }
        }
    }
}
