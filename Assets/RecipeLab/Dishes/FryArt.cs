using System;
using UnityEngine;
using static FantasyClinaryArk.Px;

namespace FantasyClinaryArk
{
    /// <summary>
    /// What the four 심야식당 deep-fries (C04 전갱이 튀김, C09 카츠돈, C20 어니언링, C22 굴튀김) share: the breading line
    /// (밀가루 → 달걀 → 빵가루, then pressing it on) and the oil heated to 170~175℃. Each dish keeps one of these in its state.
    /// </summary>
    internal sealed class FrBatch
    {
        public float Fire = 1, Flour = 1, Egg = 1, Panko = 1, Press = 3, Heat = 6;

        /// <summary>The oil temperature reached after <see cref="Heat"/> (the timer's units) on a medium flame.</summary>
        public float Temp => FrArt.Temp(Heat);

        public void Reset() => Fire = Flour = Egg = Panko = Press = Heat = 0;

        public void Fill(int n)
        {
            Fire = 1;
            Flour = Egg = Panko = n;
            Press = 3;
            Heat = 6;
        }
    }

    /// <summary>Draws one piece of what is being fried at (x, y): stage 0 raw · 1 floured · 2 egged · 3 crumbed, browned by <c>brown</c>.</summary>
    internal delegate void FrPiece(PixelCanvas a, float x, float y, int stage, float brown, int index, float scale);

    internal static class FrArt
    {
        private static readonly Color32 Out = KitchenArt.Out;
        public static readonly Color32 OilC = Hex("#e8a838"), FlourC = Hex("#f4f0e6"), EggC = Hex("#f2c040"), PankoC = Hex("#ecd9a8"),
            FriedC = Hex("#d8902a"), BurntC = Hex("#7a4214"), CabbageC = Hex("#d8eca0"), SoyC = Hex("#3a1a0c"), SauceC = Hex("#5a2412"),
            BatterC = Hex("#f2e6c4");

        private static Color32 Shade(Color32 c, float l, int x, int y) => DongpoArt.Shade(c, l, x, y);
        private static float C01(float v) => Mathf.Clamp01(v);

        // ------------------------------------------------------------------ the oil

        /// <summary>Oil on a medium flame: it climbs fast from room temperature and slows as it nears ~200℃.</summary>
        public static float Temp(float heat) => 20 + 180 * (1 - Mathf.Exp(-Mathf.Max(0, heat) / 3.2f));

        /// <summary>The timer units at which the oil reaches 170℃ and 175℃ (the source's 170~175℃).</summary>
        public static readonly float HeatLo = 3.2f * Mathf.Log(6f), HeatHi = 3.2f * Mathf.Log(7.2f);

        public static string TempOf(float t) =>
            t < 120 ? "아직 미지근해요" : t < 160 ? "잔거품이 조금 올라요" : t < 170 ? "거의 다 됐어요" : t <= 175.5f ? "빵가루가 바로 떠올라요" : t < 186 ? "너무 뜨거워요" : "연기가 나요";

        /// <summary>The oil's surface inside a <see cref="PuddingArt.Saucepan"/> drawn with the same numbers.</summary>
        public static void Surface(float cx, float cy, float rx, float ry, float depth, float level, out float ly, out float lr, out float lry)
        {
            float lv = C01(level);
            lr = (rx - 4) * (.6f + .4f * lv);
            lry = (ry - 3.5f) * (.6f + .4f * lv);
            ly = cy + 1 + (1 - lv) * depth * .45f;
        }

        /// <summary>
        /// The deep pot of oil on its burner, with shimmer lines once it is hot and the dial thermometer clipped to the
        /// rim. <paramref name="inside"/> draws whatever is frying on the surface.
        /// </summary>
        public static void Pot(PixelCanvas a, float cx, float cy, float rx, float ry, float depth, float temp, bool fire, float time, Action<PixelCanvas, float, float, float> inside = null)
        {
            PuddingArt.Burner(a, cx, cy + depth - 8, rx - 10, ry - 5, fire, time);
            float heat = C01((temp - 20) / 160f);
            PuddingArt.Saucepan(a, cx, cy, rx, ry, depth, Mix(Hex("#e2a838"), Hex("#b8701a"), heat * .55f), .72f, 0, time);
            Surface(cx, cy, rx, ry, depth, .72f, out float ly, out float lr, out float lry);
            // Heat shimmer: wavy bright lines that move faster as it heats.
            for (int i = 0; i < 6 * heat; i++)
            {
                float yy = ly - lry * .6f + i * lry * .25f;
                for (float t = -.7f; t <= .7f; t += .02f)
                {
                    float x = cx + t * lr, y = yy + Mathf.Sin(t * 9 + time * (2 + heat * 5) + i) * 1.2f;
                    if (Sq((x - cx) / lr) + Sq((y - ly) / lry) < .8f)
                        a.Blend(Mathf.RoundToInt(x), Mathf.RoundToInt(y), Hex("#fff0b0"), .25f + heat * .2f);
                }
            }

            inside?.Invoke(a, ly, lr, lry);
            Dial(a, cx + rx - 14, cy - ry - 14, temp);
        }

        /// <summary>A deep-fry thermometer: a round dial (0~250℃, the 170~175℃ band in green) on a probe dipping into the oil.</summary>
        public static void Dial(PixelCanvas a, float x, float y, float temp)
        {
            a.FillRect(x - 1, y + 6, 3, 30, Out);
            a.FillRect(x, y + 6, 1, 30, KitchenArt.Steel[4]);
            a.Ellipse(x, y, 11, 11, Out);
            a.Ellipse(x, y, 10, 10, KitchenArt.Steel[3]);
            a.Ellipse(x, y, 8.5f, 8.5f, Hex("#f8f6ee"));
            // The scale: 0℃ at the lower left round to 250℃ at the lower right.
            for (int i = 0; i <= 25; i++)
            {
                float ang = Mathf.PI * .75f + i / 25f * Mathf.PI * 1.5f;
                float r0 = i % 5 == 0 ? 6 : 7;
                for (float r = r0; r <= 8; r += .5f)
                    a.Blend(Mathf.RoundToInt(x + Mathf.Cos(ang) * r), Mathf.RoundToInt(y + Mathf.Sin(ang) * r), Hex("#6a6c76"));
            }

            for (float t = 168; t <= 177; t += .5f)
            {
                float ang = Mathf.PI * .75f + t / 250f * Mathf.PI * 1.5f;
                for (float r = 6; r <= 8.4f; r += .5f)
                    a.Blend(Mathf.RoundToInt(x + Mathf.Cos(ang) * r), Mathf.RoundToInt(y + Mathf.Sin(ang) * r), Hex("#2e9a4a"));
            }

            float na = Mathf.PI * .75f + Mathf.Clamp(temp, 0, 250) / 250f * Mathf.PI * 1.5f;
            for (float r = 0; r <= 7.5f; r += .5f)
                a.Blend(Mathf.RoundToInt(x + Mathf.Cos(na) * r), Mathf.RoundToInt(y + Mathf.Sin(na) * r), Hex("#d83a2a"));
            a.FillRect(x - 1, y - 1, 2, 2, Out);
        }

        // ------------------------------------------------------------------ breaded pieces

        /// <summary>
        /// A coated piece lying flat, at <paramref name="ang"/>. <paramref name="shape"/> 0 = a cutlet (rounded slab), 1 = a
        /// fish fillet (broad at the head, tapering to the tail), 2 = an oyster (frilly blob). Raw it shows
        /// <paramref name="raw"/>; floured it goes matt white, egged glossy yellow, crumbed pale and craggy; fried it turns
        /// gold with <paramref name="brown"/> (1 = 노릇, past 1.3 dark).
        /// </summary>
        public static void Coated(PixelCanvas a, float cx, float cy, float rx, float ry, int shape, Color32 raw, int stage, float brown, int seed, float ang = 0)
        {
            float ca = Mathf.Cos(ang), sa = Mathf.Sin(ang);
            float rough = stage >= 3 ? .22f : shape == 2 ? .25f : .07f;
            int ext = Mathf.CeilToInt(Mathf.Max(rx, ry) * 1.3f + 2);
            Color32 fried = brown <= 1 ? Mix(PankoC, FriedC, C01(brown)) : Mix(FriedC, BurntC, C01((brown - 1) / .6f));
            for (int y = Mathf.FloorToInt(cy - ext); y <= cy + ext; y++)
            for (int x = Mathf.FloorToInt(cx - ext); x <= cx + ext; x++)
            {
                float dx = x + .5f - cx, dy = y + .5f - cy;
                float u = (dx * ca + dy * sa) / rx, v = (-dx * sa + dy * ca) / ry;
                float e = shape == 0 ? Mathf.Pow(Mathf.Abs(u), 2.6f) + Mathf.Pow(Mathf.Abs(v), 2.6f)
                    : shape == 1 ? u * u + Sq(v / Mathf.Max(.15f, u > 0 ? 1 - u * .6f : 1 - u * u * .2f))
                    : u * u + v * v;
                e += (Vn(x / 2f + seed * 7, y / 2f) - .5f) * rough * 2;
                if (e > 1.2f)
                    continue;
                if (e > 1)
                {
                    a.Blend(x, y, Out, .9f);
                    continue;
                }

                Color32 c;
                float light = .86f - v * .14f;
                switch (stage)
                {
                    case 0:
                        c = raw;
                        if (shape == 1 && v < -.3f)
                            c = v < -.42f ? Mix(raw, Hex("#9aaab8"), .7f) : Hex("#5a6a7a");   // the silver skin and its dark line along the back
                        else if (shape == 1 && Mathf.Abs(Mathf.Sin(u * 13 + v * 3)) < .12f)
                            c = Mix(raw, Hex("#f8e0d4"), .6f);                  // the muscle flakes
                        if (shape == 0 && v < -.66f)
                            c = Hex("#f8f0e6");                                 // the fat along the edge of 등심
                        if (shape == 2 && e > .55f)
                            c = Mix(raw, Hex("#5a5a52"), .5f);                 // the dark frilly mantle of a 굴
                        if (Vn(x / 1.4f + seed, y / 1.4f) > .7f)
                            light += .1f;                                       // wet sheen
                        break;
                    case 1:
                        c = Mix(raw, FlourC, .78f);
                        light += (Hash(x * 3 + seed, y * 5) - .5f) * .1f;
                        break;
                    case 2:
                        c = Mix(raw, EggC, .5f);
                        if (Vn(x / 2f + seed, y / 1.5f) > .68f)
                            light += .22f;                                      // glossy egg
                        break;
                    default:
                        c = brown > 0 ? fried : PankoC;
                        float crumb = Hash(x * 7 + seed, y * 3);
                        if (crumb < .2f)
                            c = Mix(c, Hex("#fff4d0"), .45f);
                        else if (crumb > .82f)
                            c = Mix(c, brown > 0 ? Mix(FriedC, BurntC, .5f) : Hex("#c8b07a"), .5f);
                        light += (Vn(x / 1.1f + seed, y / 1.1f) - .5f) * .3f;
                        if (e > .75f && brown > 0)
                            c = Mix(c, Mix(fried, BurntC, .4f), .35f);
                        break;
                }

                a.Blend(x, y, Shade(c, light, x, y));
            }
        }

        /// <summary>The tail fin left on a fish fillet (at the narrow end of a shape-1 piece), raw silver or fried crisp.</summary>
        public static void Tail(PixelCanvas a, float cx, float cy, float rx, float ry, int stage, float brown, float ang)
        {
            float ca = Mathf.Cos(ang), sa = Mathf.Sin(ang);
            float bx = cx + ca * rx * .92f, by = cy + sa * rx * .92f;
            Color32 c = stage == 0 ? Hex("#8a9aa8") : brown > 0 ? Mix(FriedC, BurntC, Mathf.Clamp01(brown * .6f)) : Hex("#d8c8a0");
            for (float t = 0; t < ry * 1.2f; t += .5f)
            for (float w = -t * .7f; w <= t * .7f; w += .5f)
            {
                bool fork = t > ry * .7f && Mathf.Abs(w) < (t - ry * .7f) * .9f;
                if (fork)
                    continue;
                int px = Mathf.RoundToInt(bx + ca * t - sa * w), py = Mathf.RoundToInt(by + sa * t + ca * w);
                bool edge = Mathf.Abs(w) > t * .7f - .6f || t > ry * 1.2f - .6f;
                a.Blend(px, py, edge ? Out : Shade(c, .8f + w / (ry + 1) * .1f, px, py));
            }
        }

        /// <summary>The same piece cut open: the crumb crust round a cross-section of <paramref name="inner"/> (white when cooked).</summary>
        public static void CutFace(PixelCanvas a, float cx, float cy, float w, float h, Color32 inner, float brown, int seed)
        {
            Color32 fried = brown <= 1 ? Mix(PankoC, FriedC, C01(brown)) : Mix(FriedC, BurntC, C01((brown - 1) / .6f));
            for (int y = Mathf.FloorToInt(cy - h - 1); y <= cy + h + 1; y++)
            for (int x = Mathf.FloorToInt(cx - w - 1); x <= cx + w + 1; x++)
            {
                float u = (x + .5f - cx) / w, v = (y + .5f - cy) / h;
                float e = u * u + v * v + (Vn(x / 1.5f + seed, y / 1.5f) - .5f) * .3f;
                if (e > 1.2f)
                    continue;
                if (e > 1)
                {
                    a.Blend(x, y, Out);
                    continue;
                }

                bool crust = e > .55f;
                Color32 c = crust ? fried : inner;
                float light = crust ? .8f + (Hash(x * 3, y * 7 + seed) - .5f) * .25f : .9f - v * .1f + (Vn(x / 2f, y / 1.2f + seed) - .5f) * .12f;
                a.Blend(x, y, Shade(c, light, x, y));
            }
        }

        /// <summary>
        /// An onion ring lying flat (an ellipse ring, <paramref name="r"/> across): raw it is translucent white with its layer
        /// line; battered it is a puffy pale coat with bumps; fried it goes golden.
        /// </summary>
        public static void Ring(PixelCanvas a, float cx, float cy, float r, float th, bool battered, float brown, int seed, float squash = .55f)
        {
            Color32 fried = brown <= 1 ? Mix(BatterC, Hex("#d88a28"), C01(brown)) : Mix(Hex("#d88a28"), BurntC, C01((brown - 1) / .6f));
            float t = battered ? th * 1.6f : th;
            for (int y = Mathf.FloorToInt(cy - r * squash - t - 2); y <= cy + r * squash + t + 2; y++)
            for (int x = Mathf.FloorToInt(cx - r - t - 2); x <= cx + r + t + 2; x++)
            {
                float dx = x + .5f - cx, dy = (y + .5f - cy) / squash;
                float d = Mathf.Sqrt(dx * dx + dy * dy) - r;
                if (battered)
                    d += (Vn(x / 1.6f + seed * 3, y / 1.6f) - .5f) * 1.4f;
                float ad = Mathf.Abs(d);
                if (ad > t / 2 + 1)
                    continue;
                if (ad > t / 2)
                {
                    a.Blend(x, y, Out, .9f);
                    continue;
                }

                Color32 c;
                float light = .86f - d / t * .3f - (y - cy) / (r * squash + 1) * .08f;
                if (!battered)
                {
                    c = Mathf.Abs(d) < .5f ? Hex("#e8e0c8") : Hex("#f6f2e4");
                    light += .04f;
                }
                else
                {
                    c = brown > 0 ? fried : BatterC;
                    if (Hash(x * 5 + seed, y * 3) < .15f)
                        c = Mix(c, Hex("#fff6dc"), .5f);
                    light += (Vn(x / 1.2f, y / 1.2f + seed) - .5f) * .25f;
                }

                a.Blend(x, y, Shade(c, light, x, y));
            }
        }

        // ------------------------------------------------------------------ the breading line and the table

        /// <summary>A shallow steel tray of flour (0), beaten egg (1), panko (2) or batter (3), <paramref name="amount"/> 0-1 left.</summary>
        public static void Tray(PixelCanvas a, float cx, float cy, float w, float h, int kind, float amount)
        {
            float x0 = Mathf.Round(cx - w / 2), y0 = Mathf.Round(cy - h / 2);
            a.FillRect(x0 + 3, y0 + h + 1, w, 3, Rgba(0, 0, 0, .3f));
            a.FillRect(x0 - 1, y0 - 1, w + 2, h + 2, Out);
            a.FillRect(x0, y0, w, h, Sh(KitchenArt.Steel, .82f, 0, 0));
            a.FillRect(x0 + 2, y0 + 2, w - 4, h - 4, Sh(KitchenArt.Steel, .45f, 0, 0));
            a.FillRect(x0, y0, w, 1, KitchenArt.Steel[5]);
            if (amount <= 0)
                return;
            int ix = (int)x0 + 3, iy = (int)y0 + 3, iw = (int)w - 6, ih = (int)h - 6;
            for (int y = iy; y < iy + ih; y++)
            for (int x = ix; x < ix + iw; x++)
            {
                float u = (x - ix) / (float)iw, v = (y - iy) / (float)ih;
                if (Vn(x / 3f + kind * 9, y / 3f) > .35f + amount * .65f + (u < .06f || u > .94f || v < .08f || v > .92f ? -.2f : 0))
                    continue;
                Color32 c;
                float light;
                switch (kind)
                {
                    case 0:
                        c = FlourC;
                        light = .9f + (Hash(x * 3, y * 5) - .5f) * .08f;
                        break;
                    case 1:
                        c = EggC;
                        light = .82f + (Mathf.Abs(Mathf.Sin(x * .3f + y * .5f)) < .1f ? .15f : 0) + (Hash(x, y * 7) < .03f ? .2f : 0);
                        break;
                    case 2:
                        c = Hash(x * 7, y * 3) < .25f ? Hex("#fff4d0") : Hash(x * 3, y * 11) > .8f ? Hex("#c8b07a") : PankoC;
                        light = .85f + (Vn(x / 1.2f, y / 1.2f) - .5f) * .25f;
                        break;
                    default:
                        c = BatterC;
                        light = .86f + (Hash(x * 5, y) < .05f ? .15f : 0);
                        break;
                }

                a.Blend(x, y, Shade(c, light, x, y));
            }
        }

        /// <summary>A sheet of kitchen paper: white with a quilted dot pattern, damp grey where it has blotted.</summary>
        public static void Towel(PixelCanvas a, float cx, float cy, float w, float h, float damp)
        {
            float x0 = Mathf.Round(cx - w / 2), y0 = Mathf.Round(cy - h / 2);
            a.FillRect(x0 - 1, y0 - 1, w + 2, h + 2, Out, .6f);
            for (int y = (int)y0; y < y0 + h; y++)
            for (int x = (int)x0; x < x0 + w; x++)
            {
                float light = .95f - ((x + y) % 4 == 0 ? .06f : 0);
                Color32 c = Hex("#fafaf6");
                if (Vn(x / 4f, y / 4f) < damp * .7f)
                    c = Hex("#d8dce0");
                a.Blend(x, y, Shade(c, light, x, y));
            }
        }

        /// <summary>A pile of finely shredded cabbage: thin pale green-white curls heaped up.</summary>
        public static void Cabbage(PixelCanvas a, float cx, float cy, float rx, float ry, int n, int seed)
        {
            for (int i = 0; i < n; i++)
            {
                float t = (i + .5f) / n;
                float y = cy + (t - .5f) * 1.6f * ry;
                float w = Mathf.Sqrt(Mathf.Max(.1f, 1 - Sq((y - cy) / ry)));
                float x = cx + (Hash(i, seed + 3) - .5f) * 1.8f * rx * w;
                float len = 6 + Hash(seed, i) * 7, ang = (Hash(i * 3, seed) - .5f) * 2.4f, bend = (Hash(i, seed * 5 + 1) - .5f) * .3f;
                Color32 c = Hash(i, seed + 9) < .4f ? Hex("#f2f8dc") : CabbageC;
                for (float s = 0; s < len; s += .6f)
                {
                    float aa = ang + bend * s;
                    int px = Mathf.RoundToInt(x + Mathf.Cos(aa) * (s - len / 2)), py = Mathf.RoundToInt(y + Mathf.Sin(aa) * (s - len / 2) * .5f - (1 - t) * 0);
                    a.Blend(px, py + 1, Rgba(60, 90, 30, .35f));
                    a.Blend(px, py, Shade(c, .9f - (s / len) * .1f, px, py));
                }
            }
        }

        /// <summary>A small round dish of 간장 (0), 돈가스 소스 (1), tartar (2) or ketchup (3), filled to <paramref name="fill"/>.</summary>
        public static void Dip(PixelCanvas a, float cx, float cy, int kind, float fill)
        {
            a.Ellipse(cx + 2, cy + 4, 12, 4, Rgba(0, 0, 0, .3f));
            a.Ellipse(cx, cy + 1, 12, 6, Out);
            a.Ellipse(cx, cy + 1, 11, 5, Sh(KitchenArt.Ceram, .7f, 0, 0));
            a.Ellipse(cx, cy, 11, 5, Out);
            a.Ellipse(cx, cy, 10, 4.2f, Sh(KitchenArt.Ceram, .95f, 0, 0));
            if (fill <= 0)
                return;
            float f = .5f + .5f * C01(fill);
            Color32 c = kind switch { 0 => SoyC, 1 => SauceC, 2 => Hex("#f4f0dc"), 4 => Hex("#f6f0d0"), _ => Hex("#c8281a") };
            a.Ellipse(cx, cy + .5f, 8 * f, 3.2f * f, c);
            a.FillRect(Mathf.Round(cx - 4 * f), Mathf.Round(cy - 1), 3, 1, kind >= 2 && kind != 3 ? Hex("#ffffff") : Hex("#c88a6a"), .7f);
            if (kind == 2)
                for (int i = 0; i < 8; i++)
                    a.Blend(Mathf.RoundToInt(cx - 6 + Hash(i, 3) * 12), Mathf.RoundToInt(cy - 1 + Hash(5, i) * 3), i % 2 == 0 ? Hex("#5a9a3a") : Hex("#e8d050"));
        }

        /// <summary>A lemon wedge: yellow rind, pale segments.</summary>
        public static void Lemon(PixelCanvas a, float cx, float cy)
        {
            for (int y = Mathf.FloorToInt(cy - 6); y <= cy + 2; y++)
            for (int x = Mathf.FloorToInt(cx - 11); x <= cx + 11; x++)
            {
                float u = (x + .5f - cx) / 10, v = (y + .5f - cy) / 6;
                float e = u * u + v * v;
                if (v > .25f || e > 1.25f)
                    continue;
                if (e > 1 || v > .1f)
                {
                    a.Blend(x, y, Out);
                    continue;
                }

                Color32 c = e > .72f ? Hex("#f4d020") : e > .6f ? Hex("#fff8d8") : Mathf.Abs(Mathf.Sin(Mathf.Atan2(v, u) * 4)) < .15f ? Hex("#fff8d8") : Hex("#f8e878");
                a.Blend(x, y, Shade(c, .9f, x, y));
            }
        }
    }

    // ====================================================================== shared steps

    /// <summary>
    /// 밀가루 → 풀어 둔 달걀 → 빵가루, then pressed on: <c>n</c> pieces (or batches) go one by one from the plate through the
    /// three trays to the waiting tray.
    /// </summary>
    internal sealed class FrBreadGame : PhaseGame
    {
        private static readonly Vector2 RawAt = new Vector2(46, 92), DoneAt = new Vector2(276, 92);
        private static readonly float[] TrayX = { 84, 160, 236 };
        private const float TrayY = 140;
        private readonly FrBatch b;
        private readonly Action changed, fill;
        private readonly int n;
        private readonly FrPiece piece;
        private readonly string what;

        public FrBreadGame(KitchenContext k, FrBatch b, int n, string what, string unit, FrPiece piece, Action before, Action changed) : base(k)
        {
            this.b = b;
            this.n = n;
            this.piece = piece;
            this.what = what;
            this.changed = changed;
            fill = () => b.Fill(n);
            before?.Invoke();
            b.Flour = b.Egg = b.Panko = b.Press = 0;
            string zone = $"{n}{unit}";
            Add(Coat("flour", "밀가루 묻히기", v => b.Flour = v, zone, Sfx.Grate, "밀가루를 덜 묻혀 튀김옷이 벗겨져요"));
            Add(Coat("egg", "달걀물 묻히기", v => b.Egg = v, zone, Sfx.Plop, "달걀물을 덜 묻혀 빵가루가 안 붙어요"));
            Add(Coat("panko", "빵가루 입히기", v => b.Panko = v, zone, Sfx.Grate, "빵가루를 덜 입혀 맨살이 보여요"));
            Add(new Phase
            {
                Key = "press", Label = "꾹 눌러 붙이기", Max = 7, Lo = 2, Hi = 4, Zone = "2~4번", Sound = Sfx.Tap, Act = .35f,
                Set = v => b.Press = v, Text = v => $"{v:0}번 · " + (v < 2 ? "빵가루가 들떠요" : v <= 4 ? "잘 붙었어요" : "눌려서 납작해요"),
                Note = v => v < 2 ? "덜 눌러 튀길 때 빵가루가 떨어져요" : "너무 눌러 튀김옷이 납작하고 딱딱해요"
            });
            Phase Coat(string key, string label, Action<float> set, string z, Sfx sfx, string under) => new Phase
            {
                Key = key, Label = label, Max = n + 2, Lo = n, Hi = n, Zone = z, Sound = sfx, Act = .45f,
                Set = set, Text = v => $"{v:0} / {n}", Note = v => v < n ? under : "같은 것을 두 번 묻혀 튀김옷이 두꺼워요"
            };
        }

        protected override void Commit() => changed?.Invoke();
        protected override string Hint => $"밀가루 {n} → 달걀 {n} → 빵가루 {n} → 누르기 2~4";
        protected override string GoodNote() => $"{what}에 밀가루 · 달걀 · 빵가루를 차례로 입혀 {b.Press:0}번 눌렀어요";
        public override void Skip() => fill();

        /// <summary>Where piece <c>i</c> is: on the raw plate, in a tray, or on the done tray, and what coat it has.</summary>
        private (Vector2 at, int stage) Place(int i)
        {
            int done = Mathf.FloorToInt(b.Panko);
            if (i < done)
                return (DoneAt + new Vector2(0, -i * 3 + (n > 1 ? (i - (n - 1) / 2f) * 6 : 0)), 3);
            if (i < Mathf.FloorToInt(b.Egg))
                return (new Vector2(TrayX[2], TrayY - 2), 2);
            if (i < Mathf.FloorToInt(b.Flour))
                return (new Vector2(TrayX[1], TrayY - 2), 1);
            return (RawAt + new Vector2(0, -i * 3 + (n > 1 ? (i - (n - 1) / 2f) * 6 : 0)), 0);
        }

        public override void Art(PixelCanvas a)
        {
            EggplantArt.Plate(a, RawAt.x, RawAt.y + 4, 34, 13);
            for (int k = 0; k < 3; k++)
                FrArt.Tray(a, TrayX[k], TrayY, 66, 34, k, 1 - (k == 0 ? b.Flour : k == 1 ? b.Egg : b.Panko) / (n * 5f));
            FrArt.Tray(a, DoneAt.x, DoneAt.y + 4, 64, 28, 2, 0);
            for (int i = n - 1; i >= 0; i--)
            {
                if (Acting && Moving(i))
                    continue;
                (Vector2 at, int stage) = Place(i);
                piece(a, at.x, at.y, stage, 0, i, 1);
            }
        }

        /// <summary>The piece the current action moves.</summary>
        private bool Moving(int i) =>
            Is("flour") && i == Mathf.FloorToInt(b.Flour) || Is("egg") && i == Mathf.FloorToInt(b.Egg) || Is("panko") && i == Mathf.FloorToInt(b.Panko);

        public override void ArtTop(PixelCanvas a)
        {
            if (Acting && !Is("press"))
            {
                int i = Is("flour") ? Mathf.FloorToInt(b.Flour) : Is("egg") ? Mathf.FloorToInt(b.Egg) : Mathf.FloorToInt(b.Panko);
                if (i < n)
                {
                    (Vector2 from, int stage) = Place(i);
                    Vector2 to = Is("flour") ? new Vector2(TrayX[0], TrayY - 2) : Is("egg") ? new Vector2(TrayX[1], TrayY - 2) : new Vector2(TrayX[2], TrayY - 2);
                    Vector2 end = Is("panko") ? DoneAt : to;
                    float t = T;
                    // Into the tray and turned over in it, then (for the crumbs) on to the waiting tray.
                    Vector2 p = t < .6f ? Vector2.Lerp(from, to, t / .6f) : Vector2.Lerp(to, end, (t - .6f) / .4f);
                    p.y -= Mathf.Sin(Mathf.Min(1, t / .6f) * Mathf.PI) * 18;
                    int shown = t > .35f ? stage + 1 : stage;
                    piece(a, p.x, p.y, shown, 0, i, 1);
                    a.Blit(HandDown, Mathf.Round(p.x - 8), Mathf.Round(p.y - 26));
                }
            }

            if (Is("press") && !Done)
                a.Blit(HandDown, Mathf.Round(DoneAt.x - 10), Mathf.Round(DoneAt.y - 26 + (Acting ? Mathf.Sin(T * Mathf.PI) * 5 : 0)));
            if (Done || Acting)
                return;
            if (Is("flour") && b.Flour < n)
                Arrow(a, RawAt.x, RawAt.y - 16);
            else if (Is("egg") && b.Egg < n)
                Arrow(a, TrayX[0], TrayY - 26);
            else if (Is("panko") && b.Panko < n)
                Arrow(a, TrayX[1], TrayY - 26);
        }
    }

    /// <summary>Heating the oil: turn the flame on, then stop when the dial shows 170~175℃.</summary>
    internal sealed class FrHeatGame : PhaseGame
    {
        public static readonly Vector2 PotC = new Vector2(128, 96), KnobAt = new Vector2(30, 156);
        public const float Rx = 60, Ry = 21, Depth = 32;
        private readonly FrBatch b;
        private readonly Action changed;
        private readonly Action<PixelCanvas> side;

        public FrHeatGame(KitchenContext k, FrBatch b, Action before, Action changed, Action<PixelCanvas> side = null) : base(k)
        {
            this.b = b;
            this.changed = changed;
            this.side = side;
            before?.Invoke();
            b.Fire = b.Heat = 0;
            Add(new Phase
            {
                Key = "fire", Label = "중불 켜기", Max = 3, Lo = 1, Hi = 1, Zone = "중불", Sound = Sfx.Tick, Act = .3f,
                Set = v => b.Fire = v, Text = v => v <= 0 ? "꺼짐" : v < 2 ? "중불" : "센불",
                Note = v => v < 1 ? "불을 켜지 않았어요" : "센불로 올려 기름이 금세 너무 뜨거워져요"
            });
            Add(new Phase
            {
                Key = "heat", Label = "기름 온도 (℃)", Kind = PhaseKind.Timed, Max = 12, Lo = FrArt.HeatLo, Hi = FrArt.HeatHi, Rate = .8f, Zone = "170~175℃",
                Sound = Sfx.Tick, Weight = 2, Shout = "170℃!", Set = v => b.Heat = v,
                Text = v => $"{FrArt.Temp(v):0}℃ · " + FrArt.TempOf(FrArt.Temp(v)),
                Note = v => v < FrArt.HeatLo ? "기름이 덜 데워져 튀김이 기름을 먹어요" : "기름이 너무 뜨거워 겉만 타고 속은 덜 익어요"
            });
        }

        protected override void Commit() => changed?.Invoke();
        protected override string Hint => "중불 켜기 → 온도계가 170~175℃일 때 누르기";
        protected override string GoodNote() => $"기름을 {b.Temp:0}℃로 맞췄어요";

        public override void Skip()
        {
            b.Fire = 1;
            b.Heat = 6;
        }

        public override void Art(PixelCanvas a)
        {
            float temp = b.Fire > 0 ? b.Temp : 20;
            FrArt.Pot(a, PotC.x, PotC.y, Rx, Ry, Depth, temp, b.Fire > 0, K.Time, (c, ly, lr, lry) =>
            {
                // Little bubbles rising off the bottom as it gets hot.
                if (temp > 120)
                    EggplantArt.Fizz(c, PotC.x, ly, lr * .5f, lry * .5f, Mathf.Clamp01((temp - 120) / 60), K.Time, 3);
                if (temp > 186)
                    JokbalTacoArt.Steam(c, PotC.x - 24, ly - 26, 50, Mathf.Clamp01((temp - 186) / 10), K.Time);
            });
            KimchiJeonArt.Knob(a, KnobAt.x, KnobAt.y, b.Fire > 0 ? Mathf.RoundToInt(1 + b.Fire) : 0);
            side?.Invoke(a);
        }

        public override void ArtTop(PixelCanvas a)
        {
            if (Done || Acting)
                return;
            if (Is("fire") && b.Fire < 1)
                Arrow(a, KnobAt.x, KnobAt.y - 14);
        }
    }
}
