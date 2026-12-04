using UnityEngine;
using static FantasyClinaryArk.Px;

namespace FantasyClinaryArk
{
    /// <summary>How the 김치전 looks at a moment of the A06 course.</summary>
    internal struct JeonLook
    {
        public float Kimchi;     // chopped 김치 in the batter (cups, 1 = the recipe)
        public float Fine;       // how finely it was chopped (1 = 잘게)
        public float Scallion;   // handfuls of 대파
        public bool Chili;       // 청양고추 (선택)
        public float Wet;        // raw, glossy top (1) → set, matte top (0)
        public float Brown;      // browning of the face we see
        public float Edge;       // crisp lacy edge
        public float Thin;       // 1 = spread thin, 0 = a thick heap
    }

    /// <summary>
    /// A06 김치전 drawn like the rest of the kitchen: a quarter of napa-cabbage 김치 on the board chopped down to small
    /// red pieces, the batter in the mixing bowl turning orange-red as 김치국물 goes in, and the pancake itself, glossy
    /// and raw, then set with a crisp lacy edge, flipped golden-brown.
    /// </summary>
    internal static class KimchiJeonArt
    {
        private static readonly Color32 Out = KitchenArt.Out;
        public static readonly Color32 Rib = Hex("#f6ead0"), Leaf = Hex("#e8b04a"), Pepper = Hex("#dc3c1e"), Juice = Hex("#c8452c"),
            BatterRaw = Hex("#efd9a8"), BatterRed = Hex("#e07a46");

        public static Color32 Shade(Color32 c, float light, int x, int y) => DongpoArt.Shade(c, light, x, y);

        /// <summary>A piece of 김치: pale rib or yellow-green leaf, coated in red pepper paste.</summary>
        private static Color32 PieceColor(float h, float n)
        {
            // Ribs stay pale with red smeared over them; leaves soak up the paste.
            return h < .55f ? Mix(Rib, Pepper, .18f + n * .4f) : Mix(Leaf, Pepper, .5f + n * .35f);
        }

        // ------------------------------------------------------------------ on the board

        /// <summary>
        /// 김치 on the board: a whole folded quarter at <paramref name="fine"/> 0, smaller and smaller pieces in a
        /// heap as it is chopped, wet red juice seeping out when it is chopped to mush.
        /// </summary>
        public static void Pile(PixelCanvas a, float cx, float cy, float rx, float ry, float fine, int seed)
        {
            if (fine > 1.15f)
                a.Ellipse(cx + 2, cy + ry * .5f, rx * (.8f + (fine - 1.15f)), ry * .55f, Rgba(196, 60, 36, Mathf.Clamp01((fine - 1.15f) * 2) * .6f));
            a.Ellipse(cx + 3, cy + ry * .7f, rx + 2, ry * .45f, Rgba(0, 0, 0, .22f));
            if (fine <= .05f)
            {
                if ((ScenarioNextArt.Is(a, "A06") || ScenarioThirdArt.Is(a, "A13"))) ScenarioNextArt.Piece(a, "A06/01_kimchi_whole", null, 0, cx, cy, rx * 2, ry * 2);
                else Wedge(a, cx, cy, rx, ry, seed);
                return;
            }

            // Scenario leaves/ribs keep visible gaps; a solid red base would look like puree.
            if (!(ScenarioNextArt.Is(a, "A06") || ScenarioThirdArt.Is(a, "A13")))
            {
            // A red mound underneath so the heap has no gaps, then the pieces on it, back to front.
            for (int y = Mathf.FloorToInt(cy - ry * 1.2f); y <= cy + ry; y++)
            for (int x = Mathf.FloorToInt(cx - rx); x <= cx + rx; x++)
            {
                float u = (x + .5f - cx) / rx, v = (y + .5f - cy) / ry;
                // The top of the heap bulges up.
                float lift = Mathf.Max(0, 1 - u * u) * .35f;
                if (u * u + Sq(v + lift) > 1)
                    continue;
                a.Blend(x, y, Shade(Mix(Pepper, Hex("#8a2412"), .3f), .45f + (1 - v) * .1f, x, y));
            }

            }
            float size = Mathf.Lerp(15, 3.5f, Mathf.Clamp01(fine));
            int n = Mathf.Min(520, Mathf.RoundToInt(rx * ry * 3.4f / (size * size * .5f)));
            var order = new System.Collections.Generic.List<Vector3>();
            for (int i = 0; i < n; i++)
            {
                float u = Hash(i, seed) * 2 - 1, v = Hash(seed + 3, i) * 2 - 1;
                if (u * u + v * v > 1)
                    continue;
                float lift = Mathf.Max(0, 1 - u * u - v * v) * ry * .45f;
                order.Add(new Vector3(cx + u * (rx - size / 2), cy + v * ry * .85f - lift, i));
            }

            order.Sort((p, q) => (p.y + Hash((int)p.z, 1) * 4).CompareTo(q.y + Hash((int)q.z, 1) * 4));
            foreach (Vector3 p in order)
            {
                int i = (int)p.z;
                float h = Hash(i + 7, seed * 3);
                DrawPiece(a, p.x, p.y, size * (.6f + h * .8f), size * (.35f + Hash(i, 11) * .3f), h, i);
            }
        }

        private static void DrawPiece(PixelCanvas a, float px, float py, float w, float d, float h, int i)
        {
            if ((ScenarioNextArt.Is(a, "A06") || ScenarioThirdArt.Is(a, "A13")))
            {
                ScenarioNextArt.Piece(a, w < 7 ? "A06/04_kimchi_fine_piece" : "A06/03_kimchi_coarse_piece", null, 0, px, py, w, d + 1);
                return;
            }
            int x0 = Mathf.RoundToInt(px - w / 2), y0 = Mathf.RoundToInt(py - d / 2), iw = Mathf.Max(2, Mathf.RoundToInt(w)), id = Mathf.Max(2, Mathf.RoundToInt(d));
            a.FillRect(x0 - 1, y0 - 1, iw + 2, id + 2, Mix(Out, Pepper, .4f), w < 7 ? .25f : .6f);
            for (int y = 0; y < id; y++)
            for (int x = 0; x < iw; x++)
            {
                float n = Vn((x0 + x) / 2.5f + i, (y0 + y) / 2f);
                Color32 c = PieceColor(h, n);
                float light = .74f - y / (float)id * .2f + (y == 0 ? .14f : 0);
                // Ribs show the white grain along their length.
                if (h < .6f && (x + i) % 4 == 0)
                    light += .08f;
                a.Blend(x0 + x, y0 + y, Shade(c, light, x0 + x, y0 + y));
            }
        }

        /// <summary>A folded quarter of napa cabbage 김치: thick white ribs at the base, frilly leaves, red all over.</summary>
        private static void Wedge(PixelCanvas a, float cx, float cy, float rx, float ry, int seed)
        {
            for (int y = Mathf.FloorToInt(cy - ry); y <= cy + ry; y++)
            for (int x = Mathf.FloorToInt(cx - rx - 1); x <= cx + rx + 1; x++)
            {
                float u = (x + .5f - cx) / rx, v = (y + .5f - cy) / ry;
                // A long shape, thicker at the rib end (left), frilled at the leaf end (right).
                float half = .75f - u * .2f + (u > .3f ? Mathf.Sin(x * .9f + seed) * .08f : 0);
                bool inside = Mathf.Abs(u) <= 1 && Mathf.Abs(v) <= half;
                if (!inside)
                {
                    float uo = (x + .5f - cx) / (rx + 1);
                    if (Mathf.Abs(uo) <= 1 && Mathf.Abs(v) <= half + 1.4f / ry)
                        a.Blend(x, y, Out);
                    continue;
                }

                float leafy = Mathf.Clamp01((u + .1f) * 1.4f);
                // Layers of leaves run along the length.
                float layer = Mathf.Abs(Mathf.Sin(v * 9 + u * 1.5f));
                Color32 c = Mix(Rib, Leaf, leafy);
                c = Mix(c, Pepper, .45f + Vn(x / 3f, y / 2f) * .4f);
                float light = .66f - v * .2f + (layer < .2f ? -.18f : 0);
                a.Blend(x, y, Shade(c, light, x, y));
            }

            // Pepper flakes.
            for (int i = 0; i < 30; i++)
                a.FillRect(Mathf.Round(cx + (Hash(i, seed) - .5f) * rx * 1.8f), Mathf.Round(cy + (Hash(seed, i) - .5f) * ry), 1, 1, Hex("#8a1a10"));
        }

        // ------------------------------------------------------------------ batter in the bowl

        /// <summary>
        /// What is in the mixing bowl: a heap of 부침가루, water, red 김치국물 streaks, mixed to a smooth orange batter,
        /// then studded with 김치, 대파 and (optionally) 청양고추.
        /// </summary>
        public static void Batter(PixelCanvas a, float cx, float cy, float rx, float ry, float flour, float water, float juice, float mixed,
            JeonLook look, float time)
        {
            float amount = flour + water + look.Kimchi * .8f;
            if (amount <= 0)
                return;
            float k = Mathf.Sqrt(Mathf.Min(1.4f, amount / 2.5f));
            float brx = rx * (.4f + .6f * k), bry = ry * (.4f + .6f * k);
            float wetness = flour > 0 ? Mathf.Clamp01(water / Mathf.Max(.1f, flour)) : 1;
            Color32 smooth = Mix(BatterRaw, BatterRed, Mathf.Clamp01(juice / 3f) * .8f + Mathf.Clamp01(look.Kimchi) * .25f);
            for (int y = Mathf.FloorToInt(cy - bry - 4); y <= cy + bry; y++)
            for (int x = Mathf.FloorToInt(cx - brx); x <= cx + brx; x++)
            {
                float nx = (x + .5f - cx) / brx, ny = (y + .5f - cy) / bry;
                float heap = water <= 0 ? Mathf.Max(0, 1 - nx * nx * 2.5f) * .6f : 0;   // dry flour sits in a heap
                if (nx * nx + Sq(ny + heap) > 1)
                    continue;
                Color32 c;
                float light = .7f - ny * .12f - nx * .08f;
                if (mixed < .2f)
                {
                    // Separate: flour powder, clear water around it, red juice in streaks.
                    float n = Vn(x / 4f, y / 3f);
                    c = water > 0 && n > .7f - wetness * .3f ? Hex("#d6e6ea") : Hex("#f4efe2");
                    if (juice > 0 && Mathf.Abs(Vn(x / 6f + 9, y / 2.5f) - .5f) < .05f * juice)
                        c = Juice;
                }
                else
                {
                    float lumps = 1 - Mathf.Clamp01(mixed);
                    c = smooth;
                    if (Vn(x / 3f, y / 2.5f) > .75f - lumps * .2f && lumps > 0)
                        c = Hex("#f4efe2");
                    // A glossy surface swirl.
                    if (Mathf.Abs(Vn(x / 9f + time * .2f, y / 3f) - .5f) < .03f)
                        light += .16f;
                }

                a.Blend(x, y, ScenarioNextArt.Grain(a, Shade(c, light, x, y), (nx + 1) / 2, (ny + 1) / 2, false));
            }

            // Bits stirred through: 김치 pieces, 대파 rings, 청양고추 rings.
            int kim = Mathf.RoundToInt(Mathf.Clamp01(look.Kimchi) * 70);
            float size = Mathf.Lerp(9, 3.5f, Mathf.Clamp01(look.Fine));
            for (int i = 0; i < kim; i++)
            {
                float ang = Hash(i, 41) * Mathf.PI * 2, r = Mathf.Sqrt(Hash(43, i)) * .82f;
                float px = cx + Mathf.Cos(ang + mixed * 2) * r * brx, py = cy + Mathf.Sin(ang + mixed * 2) * r * bry;
                DrawPiece(a, px, py, size * (.7f + Hash(i, 3) * .6f), size * .55f, Hash(i, 5), i);
            }

            for (int i = 0; i < 26 * Mathf.Clamp01(look.Scallion); i++)
            {
                float ang = Hash(i, 51) * Mathf.PI * 2, r = Mathf.Sqrt(Hash(53, i)) * .8f;
                FriedRiceArt.ScallionRing(a, Mathf.Round(cx + Mathf.Cos(ang) * r * brx), Mathf.Round(cy + Mathf.Sin(ang) * r * bry), i % 3 != 0, 0);
            }

            if (look.Chili)
                for (int i = 0; i < 9; i++)
                {
                    float ang = Hash(i, 61) * Mathf.PI * 2, r = Mathf.Sqrt(Hash(63, i)) * .75f;
                    Chili(a, cx + Mathf.Cos(ang) * r * brx, cy + Mathf.Sin(ang) * r * bry);
                }
        }

        /// <summary>A ring of 청양고추: green skin, pale seeds in the middle.</summary>
        public static void Chili(PixelCanvas a, float x, float y)
        {
            x = Mathf.Round(x);
            y = Mathf.Round(y);
            a.FillRect(x - 1, y - 1, 4, 4, Out, .6f);
            a.FillRect(x, y - 1, 2, 1, Hex("#3f7a2a"));
            a.FillRect(x - 1, y, 1, 2, Hex("#3f7a2a"));
            a.FillRect(x + 2, y, 1, 2, Hex("#2f6020"));
            a.FillRect(x, y + 2, 2, 1, Hex("#2f6020"));
            a.FillRect(x, y, 2, 2, Hex("#e8e0b0"));
        }

        // ------------------------------------------------------------------ the pancake

        /// <summary>The colour of the cooked face: raw orange → set → golden-brown spots (Brown .7-1) → dark.</summary>
        private static Color32 Face(Color32 raw, float brown, float n)
        {
            float b = brown + (n - .5f) * .35f;
            if (b < .35f)
                return Mix(raw, Hex("#e8945a"), b / .35f);
            if (b < .9f)
                return Mix(Hex("#e8945a"), Hex("#c8642a"), (b - .35f) / .55f);
            if (b < 1.2f)
                return Mix(Hex("#c8642a"), Hex("#7a3414"), (b - .9f) / .3f);
            return Mix(Hex("#7a3414"), Hex("#3e1a0c"), Mathf.Clamp01((b - 1.2f) / .4f));
        }

        /// <summary>
        /// The 김치전 in the pan or on the plate, seen from above: orange-red batter with the 김치 and 대파 set in it,
        /// glossy and bubbling while raw, golden-brown once that face has cooked, with a darker crisp lacy rim.
        /// </summary>
        public static void Jeon(PixelCanvas a, float cx, float cy, float rx, float ry, JeonLook l, int seed, float time)
        {
            Color32 raw = Mix(BatterRaw, BatterRed, .55f + Mathf.Clamp01(l.Kimchi) * .25f);
            float thick = Mathf.Lerp(5, 2, Mathf.Clamp01(l.Thin));
            // Side of the pancake, thicker if it was not spread.
            for (int y = Mathf.FloorToInt(cy - ry - 2); y <= cy + ry + thick + 2; y++)
            for (int x = Mathf.FloorToInt(cx - rx - 2); x <= cx + rx + 2; x++)
            {
                float nx = (x + .5f - cx) / rx, ny = (y + .5f - cy) / ry;
                // A slightly wobbly outline, lacy where the edge has crisped.
                float wob = Vn(x / 4f + seed, y / 4f) * .12f + (l.Edge > .3f ? (Hash(x, y + seed) - .5f) * .12f * l.Edge : 0);
                float e = nx * nx + ny * ny - wob;
                bool top = e <= 1;
                bool side = !top && Mathf.Abs(nx) <= 1 && y + .5f > cy && nx * nx + Sq((y + .5f - cy - thick) / ry) - wob <= 1;
                if (!top && !side)
                {
                    float ox = (x + .5f - cx) / (rx + 1.2f);
                    if (ox * ox + Sq((y + .5f - cy) / (ry + 1.2f)) - wob <= 1 ||
                        Mathf.Abs(ox) <= 1 && y > cy && ox * ox + Sq((y + .5f - cy - thick) / (ry + 1.2f)) - wob <= 1)
                        a.Blend(x, y, Out, .8f);
                    continue;
                }

                float n = Vn(x / 3.2f + seed, y / 2.6f);
                if (side)
                {
                    a.Blend(x, y, Shade(Face(raw, Mathf.Max(l.Brown, l.Edge) + .2f, n), .45f, x, y));
                    continue;
                }

                float r = Mathf.Sqrt(Mathf.Max(0, e + wob));
                // The rim crisps first and darkest.
                float rim = Mathf.Clamp01((r - .78f) / .22f);
                float b = l.Brown + rim * l.Edge * .28f;
                Color32 c = Face(raw, b, n);
                float light = .68f - ny * .1f - nx * .06f;
                if (l.Wet > 0)
                {
                    // Raw batter shines; bubbles open as it sets.
                    if (Mathf.Abs(Vn(x / 7f + 3, y / 3f) - .5f) < .04f * l.Wet)
                        light += .2f * l.Wet;
                    if (l.Wet < .7f && Hash(x * 7 + seed, y * 13) < .025f * (1 - l.Wet))
                        c = Scale(c, .7f);
                }

                // Lace holes in the crisp rim: the pan or plate shows through.
                if (rim > .6f && l.Edge > .5f && Vn(x / 1.6f + seed, y / 1.4f) < .22f * l.Edge)
                    continue;

                a.Blend(x, y, ScenarioNextArt.Grain(a, Shade(c, light, x, y), (nx + 1) / 2, (ny + 1) / 2, l.Brown > .3f));
            }

            // 김치, 대파 and 청양고추 set in the batter; they brown a little with the face we see.
            int kim = Mathf.RoundToInt(Mathf.Clamp01(l.Kimchi) * 40 * Mathf.Sqrt(rx * ry / 2600f));
            float size = Mathf.Lerp(9, 5, Mathf.Clamp01(l.Fine));
            float cook = Mathf.Clamp01(l.Brown);
            for (int i = 0; i < kim; i++)
            {
                float ang = Hash(i, seed + 41) * Mathf.PI * 2, rr = Mathf.Sqrt(Hash(seed + 43, i)) * .8f;
                float px = cx + Mathf.Cos(ang) * rr * rx, py = cy + Mathf.Sin(ang) * rr * ry;
                float w = size * (.7f + Hash(i, 3) * .6f), d = size * .5f;
                int x0 = Mathf.RoundToInt(px - w / 2), y0 = Mathf.RoundToInt(py - d / 2);
                for (int y = 0; y < Mathf.Max(2, d); y++)
                for (int x = 0; x < Mathf.Max(2, w); x++)
                {
                    Color32 c = Mix(PieceColor(Hash(i, 5), Vn((x0 + x) / 2f, (y0 + y) / 2f)), Hex("#8a2a14"), cook * .2f);
                    a.Blend(x0 + x, y0 + y, Shade(c, .72f - y * .05f + (y == 0 ? .12f : 0), x0 + x, y0 + y));
                }
            }

            for (int i = 0; i < 22 * Mathf.Clamp01(l.Scallion); i++)
            {
                float ang = Hash(i, seed + 51) * Mathf.PI * 2, rr = Mathf.Sqrt(Hash(seed + 53, i)) * .8f;
                FriedRiceArt.ScallionRing(a, Mathf.Round(cx + Mathf.Cos(ang) * rr * rx), Mathf.Round(cy + Mathf.Sin(ang) * rr * ry), i % 3 != 0, cook * .9f);
            }

            if (l.Chili)
                for (int i = 0; i < 8; i++)
                {
                    float ang = Hash(i, seed + 61) * Mathf.PI * 2, rr = Mathf.Sqrt(Hash(seed + 63, i)) * .75f;
                    Chili(a, cx + Mathf.Cos(ang) * rr * rx, cy + Mathf.Sin(ang) * rr * ry);
                }

            // Raw batter still pooled over the bits.
            if (l.Wet > .6f)
                for (int y = Mathf.FloorToInt(cy - ry); y <= cy + ry; y++)
                for (int x = Mathf.FloorToInt(cx - rx); x <= cx + rx; x++)
                    if (Sq((x + .5f - cx) / rx) + Sq((y + .5f - cy) / ry) < .8f && Vn(x / 5f + 21, y / 4f) > 1.3f - l.Wet * .6f)
                        a.Blend(x, y, raw, .55f);
        }

        // ------------------------------------------------------------------ props

        private static PixelSprite bag, juiceBowl;

        /// <summary>A bag of 부침가루: orange paper with a white band, flour at the open top.</summary>
        public static PixelSprite FlourBag => bag ??= Make(28, 36, (x, y) =>
        {
            if (y < 6)
                return x > 3 && x < 24 && y > 1 ? Shade(Hex("#f4efe2"), .7f + (Hash(x, y) - .5f) * .3f, x, y) : None;
            if (x < 1 || x > 26)
                return None;
            float light = .7f - x / 28f * .25f + (y == 6 ? .2f : 0);
            Color32 c = Hex("#e8a03a");
            if (y > 13 && y < 23)
                c = y > 16 && y < 20 && x > 6 && x < 21 ? Hex("#7a3a1a") : Hex("#fbf4e2");
            return Shade(c, light, x, y);
        }, Out);

        /// <summary>A small bowl of red 김치국물.</summary>
        public static PixelSprite JuiceBowl => juiceBowl ??= Make(30, 18, (x, y) =>
        {
            float u = (x + .5f - 15) / 14, v = (y + .5f - 6) / 5;
            if (u * u + v * v <= 1)
                return u * u + v * v < .7f ? Shade(Juice, .62f + (Hash(x, y) - .5f) * .2f - v * .1f, x, y) : Shade(Hex("#f4ecdc"), .9f, x, y);
            if (y >= 6 && Mathf.Abs(u) <= 1 - (y - 6) / 14f && y < 17)
                return Shade(Hex("#f4ecdc"), .72f - u * .2f, x, y);
            return None;
        }, Out);

        /// <summary>A 1컵 measuring cup filled to <paramref name="level"/> with chopped 김치.</summary>
        public static void KimchiCup(PixelCanvas a, float x, float y, float level)
        {
            a.Blit(EggplantArt.Cup(0, false), x - 11, y - 13);
            float top = y + 12 - Mathf.Clamp01(level) * 22;
            for (int py = Mathf.CeilToInt(top); py <= y + 11; py++)
            for (int px = (int)x - 9; px <= x + 4; px++)
                a.Blend(px, py, Shade(PieceColor(Hash(px / 3, py / 2), Vn(px / 2f, py / 2f)), .6f + (py == Mathf.CeilToInt(top) ? .15f : 0), px, py), .92f);
        }

        /// <summary>The burner knob: 0 off … 4 강불, pointer turned to the setting.</summary>
        public static void Knob(PixelCanvas a, float cx, float cy, int level)
        {
            a.Ellipse(cx, cy, 13, 13, Out);
            a.Ellipse(cx, cy, 12, 12, Hex("#2a2a32"));
            for (int i = 0; i <= 4; i++)
            {
                float ang = Mathf.PI * (.75f + i * .375f);
                Color32 tick = i == 0 ? Hex("#8a8a96") : Mix(Hex("#6ab8ff"), Hex("#ff7b2e"), i / 4f);
                a.FillRect(Mathf.Round(cx + Mathf.Cos(ang) * 15), Mathf.Round(cy + Mathf.Sin(ang) * 15), 2, 2, tick);
            }

            a.Ellipse(cx, cy, 8, 8, KitchenArt.Steel[3]);
            a.Ellipse(cx - 1, cy - 1, 6, 6, KitchenArt.Steel[4]);
            float pa = Mathf.PI * (.75f + level * .375f);
            for (int k = 0; k < 8; k++)
                a.FillRect(Mathf.Round(cx + Mathf.Cos(pa) * k), Mathf.Round(cy + Mathf.Sin(pa) * k), 2, 2, Out);
        }
    }
}
