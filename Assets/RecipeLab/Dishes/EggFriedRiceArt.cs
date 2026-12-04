using UnityEngine;
using static FantasyClinaryArk.Px;

namespace FantasyClinaryArk
{
    /// <summary>
    /// How one plate of A05 계란볶음밥 looks from the first drop of oil to the bowl. Every step draws the same food
    /// from <see cref="EggFriedRiceState"/>, so what the player did earlier stays on screen: the oil film and its
    /// shimmer, 대파 rings browning in it, three raw eggs turning into scrambled curds, rice grains tossed through,
    /// the empty middle where the 간장 sizzles, and the dome in the serving bowl.
    /// Painted like the rest of the kitchen (ramps lit from the top left, two-pixel rice grains, the shared outline);
    /// ramps come from the story 계란볶음밥 stage so both read as the same food.
    /// </summary>
    internal static class EggFriedRiceArt
    {
        public static readonly Vector2 Pc = Stove.Center;
        private static readonly Color32[] Rice = FriedRiceArt.Rice, Yolk = FriedRiceArt.Yolk, White = FriedRiceArt.White, Soy = FriedRiceArt.Soy;
        private static readonly Color32[] Crust = Ramp("#2a1408", "#4a250e", "#6e3a16", "#94551f", "#b9772e");
        private static readonly Color32[] Golden = Ramp("#5c3a12", "#8a5a1c", "#b88a34", "#d9b25a");
        private static readonly Color32[] Msg = Ramp("#cfd6dc", "#e8eef2", "#ffffff");
        // Rice tossed with 간장: warm tan grains, a little darker where the sauce caught.
        private static readonly Color32[] SoyRice = Ramp("#5e3418", "#80501f", "#a46d33", "#c48d4f", "#dcb07a", "#eccb9c");

        // ------------------------------------------------------------------ oil

        /// <summary>
        /// The oil film: each 바퀴 poured round the pan leaves a ring that spreads into one sheet. Hot oil shimmers
        /// with moving bright lines (아지랑이); past the smoke point it browns.
        /// </summary>
        public static void Oil(PixelCanvas a, float time, float rounds, float heat)
        {
            if (rounds <= 0)
                return;
            float film = Mathf.Clamp01(rounds / 3f);
            a.Ellipse(Pc.x, Pc.y + 1, 30 + 34 * film, 20 + 23 * film, Rgba(150, 96, 30, .1f + .06f * film));
            // Light catching the oil: a few short bright glints, more with more oil.
            for (int i = 0; i < Mathf.RoundToInt(10 * film); i++)
            {
                float gx = Pc.x - 44 + Hash(i, 91) * 70, gy = Pc.y - 28 + Hash(i, 93) * 40;
                if (Sq((gx - Pc.x) / 60) + Sq((gy - Pc.y) / 40) < 1)
                    a.FillRect(Mathf.Round(gx), Mathf.Round(gy), 2 + Mathf.Round(Hash(i, 95) * 4), 1, Rgba(255, 226, 150, .35f));
            }
            // The poured rings, still visible until the oil heats and runs together.
            float rings = Mathf.Clamp01(1.2f - heat);
            for (int r = 0; r < Mathf.CeilToInt(rounds) && r < 5; r++)
            {
                float rr = 58 - r * 9, part = Mathf.Clamp01(rounds - r);
                int dots = Mathf.RoundToInt(64 * part);
                for (int i = 0; i < dots; i++)
                {
                    float ang = i / 64f * Mathf.PI * 2 - Mathf.PI / 2;
                    a.FillRect(Mathf.Round(Pc.x + Mathf.Cos(ang) * rr), Mathf.Round(Pc.y + Mathf.Sin(ang) * rr * .68f), 2, 1,
                        Rgba(240, 205, 110, .5f * rings));
                }
            }

            // 아지랑이: bright wavy streaks that move faster as the oil gets hotter.
            if (heat > .25f)
            {
                float s = Mathf.Clamp01((heat - .25f) / .75f);
                for (int i = 0; i < 7; i++)
                {
                    float y = Pc.y - 26 + i * 8 + Mathf.Sin(time * (3 + 5 * s) + i) * 2;
                    float x0 = Pc.x - 40 + Hash(i, 3) * 20, len = 14 + Hash(i, 7) * 18;
                    for (int x = 0; x < len; x++)
                        a.Blend(Mathf.RoundToInt(x0 + x), Mathf.RoundToInt(y + Mathf.Sin((x + time * 30 * s) / 4f)), Rgba(255, 244, 200, .22f * s));
                }
            }

            if (heat > 1.15f)
                a.Ellipse(Pc.x, Pc.y + 1, 60, 41, Rgba(120, 70, 20, Mathf.Clamp01(heat - 1.15f) * .35f));
        }

        // ------------------------------------------------------------------ 대파

        public static void Scallions(PixelCanvas a, float amount, float fry, float spread = 1, float cx = float.NaN, float cy = float.NaN)
        {
            if (float.IsNaN(cx))
            {
                cx = Pc.x;
                cy = Pc.y;
            }

            int count = Mathf.RoundToInt(34 * Mathf.Clamp01(amount));
            for (int i = 0; i < count; i++)
            {
                float ang = Hash(i, 7) * Mathf.PI * 2, r = Mathf.Sqrt(Hash(i, 11)) * spread;
                Ring(a, Mathf.Round(cx + Mathf.Cos(ang) * 50 * r), Mathf.Round(cy + Mathf.Sin(ang) * 32 * r), Hash(i, 3) > .45f, fry);
            }
        }

        /// <summary>
        /// One 송송 slice of 대파 seen from above: a ring (green leaf or white stalk) with a pale, hollow middle,
        /// browning at the rim as it fries.
        /// </summary>
        public static void Ring(PixelCanvas a, float x, float y, bool green, float fry)
        {
            Color32[] ramp = green ? UdonArt.Leaf : UdonArt.Pale;
            float f = Mathf.Clamp01(fry);
            Color32 Col(float light) => Mix(Sh(ramp, light, 0, 0), Sh(Golden, light + .1f - Mathf.Max(0, fry - 1.1f), 0, 0),
                Mathf.Clamp01(f * .5f + Mathf.Max(0, fry - 1) * .8f));
            // A 4 x 4 ring, lit from the top left, with a see-through middle.
            a.FillRect(x + 1, y, 2, 1, Col(.75f));
            a.FillRect(x, y + 1, 1, 2, Col(.55f));
            a.FillRect(x + 3, y + 1, 1, 2, Col(.4f));
            a.FillRect(x + 1, y + 3, 2, 1, Col(.3f));
            a.FillRect(x + 1, y + 1, 2, 2, Mix(Sh(UdonArt.Pale, .9f, 0, 0), Sh(Golden, .8f, 0, 0), f * .4f), .7f);
        }

        // ------------------------------------------------------------------ eggs

        private static readonly Vector2[] EggSpots = { new Vector2(-18, -6), new Vector2(14, -10), new Vector2(-2, 12) };

        /// <summary>A just-cracked egg in the oil: a clear, ragged white that turns opaque as it sets, and a domed yolk.</summary>
        public static void RawEgg(PixelCanvas a, int index, float set, float spread = 1)
        {
            Vector2 at = Pc + EggSpots[index % EggSpots.Length] * spread;
            float s = Mathf.Clamp01(set);
            int rx = 14, ry = 9;
            for (int y = -ry - 2; y <= ry + 2; y++)
            for (int x = -rx - 3; x <= rx + 3; x++)
            {
                float ang = Mathf.Atan2(y, x);
                float edge = 1 + .14f * Mathf.Sin(ang * 3 + index * 2) + .08f * Mathf.Sin(ang * 7 + index);
                float e = Sq(x / (float)rx) + Sq(y / (float)ry);
                if (e > edge * edge)
                    continue;
                float light = .7f - y / (float)ry * .2f - x / (float)rx * .1f;
                Color32 c = Sh(White, light + (Hash(x + index * 40, y) - .5f) * .1f, x, y);
                // Raw white is see-through; it clouds over as it cooks and frills gold at the very edge.
                float alpha = .28f + .66f * s;
                if (s > .55f && e > edge * edge * .78f)
                    c = Mix(c, Golden[3], (s - .55f) * 1.4f);
                a.Blend(Mathf.RoundToInt(at.x + x), Mathf.RoundToInt(at.y + y), c, alpha);
            }

            a.Ellipse(at.x + 1, at.y, 5, 3.5f, Yolk[1]);
            a.Ellipse(at.x + 1, at.y - .5f, 4.5f, 3, Yolk[2]);
            a.Ellipse(at.x, at.y - 1, 3, 2, Yolk[4]);
            a.FillRect(at.x - 2, at.y - 2, 1, 1, Rgba(255, 255, 240, .9f));
        }

        /// <summary>
        /// Scrambled egg: <paramref name="curds"/> 0 is the eggs just broken up into one soft, marbled sheet;
        /// stirring tears it into more and smaller curds, yellow and white streaked together. Wet curds are glossy
        /// and pale; set ones are opaque, and overcooked ones brown at the edges.
        /// </summary>
        public static void Curds(PixelCanvas a, float cx, float cy, float rx, float ry, float curds, float set, int seed = 0,
            float scale = 1, float brown = -1)
        {
            curds = Mathf.Clamp01(curds);
            int count = 3 + Mathf.RoundToInt(curds * 15);
            float size = Lerp(13, 4.2f, Mathf.Sqrt(curds)) * scale;
            if (brown < 0)
                brown = Mathf.Clamp01((set - 1) * 1.6f);
            for (int i = 0; i < count; i++)
            {
                float ang = Hash(i + seed, 31) * Mathf.PI * 2, r = Mathf.Sqrt(Hash(i + seed, 37)) * .82f;
                float x = cx + Mathf.Cos(ang) * rx * r, y = cy + Mathf.Sin(ang) * ry * r;
                float w = size * (.75f + Hash(i + seed, 41) * .5f), h = w * (.6f + Hash(i + seed, 43) * .2f);
                Curd(a, x, y, w, h, set, brown, i + seed * 17);
            }
        }

        /// <summary>One curd: a ragged, folded lump of egg, yolk and white marbled through it.</summary>
        public static void Curd(PixelCanvas a, float cx, float cy, float w, float h, float set, float brown, int seed)
        {
            float s = Mathf.Clamp01(set);
            int x0 = Mathf.FloorToInt(cx - w - 1), x1 = Mathf.CeilToInt(cx + w + 1);
            int y0 = Mathf.FloorToInt(cy - h - 1), y1 = Mathf.CeilToInt(cy + h + 1);
            for (int y = y0; y <= y1; y++)
            for (int x = x0; x <= x1; x++)
            {
                float u = (x + .5f - cx) / w, v = (y + .5f - cy) / h;
                float ang = Mathf.Atan2(v, u);
                float edge = 1 + .22f * Vn(ang * 1.6f + seed, seed * .7f) - .11f;
                float e = u * u + v * v;
                if (e > edge * edge)
                    continue;
                float light = .75f - v * .3f - u * .18f - e * .25f;
                // Folds: a darker crease line through the curd.
                float fold = Mathf.Abs(Mathf.Sin(u * 2.4f + v * 1.3f + seed));
                if (fold < .12f && e < .6f)
                    light -= .18f;
                float marble = Vn((x + seed * 13) / 2.6f, y / 1.8f);
                Color32 c = Mix(Sh(Yolk, light + .18f, x, y), Sh(White, light + .05f, x, y), Mathf.Clamp01(marble * 1.1f - .45f));
                // Wet egg is paler and glossy; the edge goes golden and then brown when overdone.
                c = Mix(c, Sh(White, light + .2f, x, y), (1 - s) * .25f);
                if (e > edge * edge * .62f)
                    c = Mix(c, Sh(Golden, light, x, y), .25f + brown * .55f);
                c = Mix(c, Sh(Crust, light + .2f, x, y), brown * .45f * Mathf.Clamp01(e * 1.4f));
                if (e < .08f && u < 0 && v < 0 && s < .8f)
                    c = Mix(c, new Color32(255, 252, 236, 255), .55f);
                a.Blend(x, y, c, .55f + .45f * s);
            }
        }

        // ------------------------------------------------------------------ rice

        /// <summary>
        /// The rice in the pan or bowl: two-pixel grains lit from the top left, glossed by oil, coloured by 간장,
        /// flecked with 대파. <paramref name="hole"/> opens an empty middle (0-0.7 of the radius) for the 간장;
        /// <paramref name="stuck"/> leaves dark crusty grains along the bottom where the rice sat still.
        /// </summary>
        public static void Heap(PixelCanvas a, float cx, float cy, float rx, float ry, float hole, float soy, float burnt, float scallion,
            float fry, float stuck, float oil = .4f, int seed = 0)
        {
            if (rx < 1 || ry < 1)
                return;
            if (hole < .05f)
                a.Ellipse(cx + 2, cy + ry * .5f, rx, ry * .55f, Rgba(30, 16, 8, .25f));
            for (int y = Mathf.FloorToInt(cy - ry); y <= Mathf.CeilToInt(cy + ry); y++)
            for (int x = Mathf.FloorToInt(cx - rx); x <= Mathf.CeilToInt(cx + rx); x++)
            {
                float u = (x + .5f - cx) / rx, v = (y + .5f - cy) / ry;
                float e = u * u + v * v * (v < 0 ? 1.15f : .95f);
                float ragged = (Hash(x + seed, y * 3) - .5f) * .18f;
                if (e > 1 + ragged)
                    continue;
                if (hole > 0 && e < hole * hole + ragged * .6f)
                    continue;
                int gx = (x + (y & 1)) >> 1;
                float grain = Hash(gx + y * 7 + seed, y);
                // A ring is lit on its outer slope; a dome on its top.
                float slope = hole > .05f ? Mathf.Abs(Mathf.Sqrt(e) - (1 + hole) / 2) * 2 : e;
                float light = .8f - v * .24f - u * .14f - slope * .22f + (grain - .5f) * .32f;
                if (((x + y * 3) & 3) == 0)
                    light -= .12f;
                Color32 c = Sh(Rice, light, x, y);
                c = Mix(c, Sh(Yolk, light + .15f, x, y), .1f * oil);
                c = Mix(c, Sh(SoyRice, light + .05f, x, y), .82f * Mathf.Clamp01(soy));
                c = Mix(c, Sh(Crust, light + .1f, x, y), .5f * Mathf.Clamp01(burnt) * Hash(gx, y + 3));
                if (stuck > 0 && v > .35f && Hash(gx + 5, y * 2 + 1) < stuck * (v - .2f) * 1.6f)
                    c = Sh(Crust, light - .1f, x, y);
                if (oil > .2f && Hash(gx + 3, y + 9) > .965f)
                    c = Mix(c, new Color32(255, 250, 230, 255), .6f);
                else if (scallion > 0 && Hash(x / 2 + 41 + seed, y / 2 + 17) > 1 - .055f * scallion)
                    c = Mix(Sh(Hash(x / 2, y / 2 + 1) > .5f ? UdonArt.Leaf : UdonArt.Pale, light, x, y), Sh(Golden, light + .1f, x, y),
                        Mathf.Clamp01(fry * .55f));
                a.Blend(x, y, c);
            }
        }

        /// <summary>Curds dotted through and on top of a heap of rice.</summary>
        public static void CurdsInRice(PixelCanvas a, float cx, float cy, float rx, float ry, float hole, float curds, float set, float soy,
            float scale = 1, int seed = 0)
        {
            int count = Mathf.RoundToInt(Lerp(8, 18, curds) * scale);
            float size = Lerp(7, 3.4f, Mathf.Sqrt(Mathf.Clamp01(curds))) * scale;
            float brown = Mathf.Clamp01((set - 1) * 1.6f) + Mathf.Clamp01(soy) * .25f;
            for (int i = 0; i < count; i++)
            {
                float ang = Hash(i + seed, 51) * Mathf.PI * 2;
                float r = Lerp(hole + .12f, .86f, Hash(i + seed, 53));
                float x = cx + Mathf.Cos(ang) * rx * r, y = cy + Mathf.Sin(ang) * ry * r;
                float w = size * (.7f + Hash(i + seed, 55) * .6f);
                Curd(a, x, y, w, w * .66f, Mathf.Max(.85f, set), brown, i * 7 + seed);
            }
        }

        // ------------------------------------------------------------------ 간장 and 미원

        /// <summary>간장 in the emptied middle of the pan: a dark puddle that bubbles, then catches and smokes.</summary>
        public static void Puddle(PixelCanvas a, float time, float cx, float cy, float ml, float burn)
        {
            if (ml <= 0)
                return;
            float s = Mathf.Sqrt(Mathf.Min(1.4f, ml / 50f));
            float rx = 15 * s + 1, ry = 9 * s + 1;
            float dark = Mathf.Clamp01(burn / 8f);
            a.Ellipse(cx, cy, rx, ry, Mix(Soy[1], Crust[0], dark));
            a.Ellipse(cx - 2, cy - 1, rx * .7f, ry * .6f, Mix(Soy[2], Crust[1], dark));
            a.FillRect(cx - rx * .5f, cy - ry * .6f, Mathf.Max(1, rx * .3f), 1, Rgba(255, 220, 170, .35f * (1 - dark)));
            int frame = Mathf.FloorToInt(time * 12);
            int bubbles = 4 + Mathf.RoundToInt(burn * 2);
            for (int i = 0; i < bubbles; i++)
                if (Hash(i, frame) > .45f)
                {
                    float bx = Mathf.Round(cx + (Hash(i, 3) - .5f) * rx * 1.6f), by = Mathf.Round(cy + (Hash(i, 9) - .5f) * ry * 1.4f);
                    a.FillRect(bx, by, 1, 1, Soy[3]);
                    a.FillRect(bx + 1, by, 1, 1, Rgba(255, 230, 190, .4f));
                }
        }

        /// <summary>The small dish of 미원 with its measuring spoon; <paramref name="left"/> is how much is still in it (0-1).</summary>
        public static void MsgDish(PixelCanvas a, float x, float y, float left)
        {
            a.Blit(FriedRiceArt.EmptyBowl, x - 23, y - 20);
            int crystals = Mathf.RoundToInt(70 * Mathf.Clamp01(left));
            for (int i = 0; i < crystals; i++)
            {
                float u = (Hash(i, 61) - .5f) * 34, v = (Hash(i, 67) - .5f) * 6 - 6 + Mathf.Abs(u) * .08f;
                a.FillRect(Mathf.Round(x + u), Mathf.Round(y + v), 1, 1, Msg[(int)(Hash(i, 71) * 2.99f)]);
            }
        }

        public static Color32 MsgColor(int i) => Msg[i % Msg.Length];

        private static PixelSprite soyBottle;

        /// <summary>
        /// A 간장 bottle: dark brown glass with a red cap and a plain cream label banded in soy brown, the same
        /// size and lighting as the kitchen's other bottles.
        /// </summary>
        public static PixelSprite SoyBottle => soyBottle ??= Make(22, 54, (x, y) =>
        {
            const float cx = 11;
            float ax = Mathf.Abs(x + .5f - cx);
            float hw = y <= 6 ? 3.5f : y <= 12 ? 2.6f : y <= 19 ? 2.6f + (y - 12) * 1.05f : 9.5f;
            if (y < 1 || y > 52 || ax > hw || (y >= 51 && ax > hw - 1))
                return None;
            float u = (x + .5f - (cx - hw)) / (2 * hw);
            if (y <= 6)
                return Sh(Cap, .85f - u * .6f + (y == 1 ? .1f : 0), x, y);
            if (y >= 27 && y <= 42 && u > .06f && u < .94f)
                return y <= 28 || y >= 41 || (y >= 33 && y <= 35 && u > .25f && u < .75f)
                    ? Sh(Crust, .55f + (1 - u) * .3f, x, y)
                    : Sh(KitchenArt.Ceram, .95f - u * .45f, x, y);
            if (u > .16f && u < .27f && y > 8)
                return Hex("#e9d8c8");
            return Sh(Soy, .95f - u * .8f, x, y);
        }, KitchenArt.Out);

        private static readonly Color32[] Cap = Ramp("#5a1e23", "#7A2A30", "#9a3a3e", "#b85a50");

        // ------------------------------------------------------------------ bowls

        private static PixelSprite smallBowl, bigBowl, smallFront, bigFront;

        /// <summary>The serving bowl (a wide, shallow 볶음밥 그릇) at the plating step's size and at the result screen's.</summary>
        public static PixelSprite ServingBowl(bool big) => big ? bigBowl ??= BowlSprite(136, 62, false) : smallBowl ??= BowlSprite(76, 36, false);

        /// <summary>Just the front lip of the rim, drawn over the food so the rice sits inside the bowl.</summary>
        private static PixelSprite BowlFront(bool big) => big ? bigFront ??= BowlSprite(136, 62, true) : smallFront ??= BowlSprite(76, 36, true);

        private static PixelSprite BowlSprite(int w, int h, bool front) => Make(w, h, (x, y) =>
        {
            float X = x + .5f - w / 2f, Y = y + .5f;
            float rimY = h * .28f, rimRx = w / 2f - 1.5f, rimRy = h * .2f;
            float rim = Sq(X / rimRx) + Sq((Y - rimY) / rimRy);
            if (front)
            {
                // The front of the rim only: the lip the food is tucked behind.
                float lip = Sq(X / (rimRx - 2.5f)) + Sq((Y - rimY - .5f) / (rimRy - 1.5f));
                return rim <= 1 && lip > 1 && Y > rimY ? Sh(KitchenArt.Ceram, .95f, x, y) : None;
            }

            if (rim <= 1)
            {
                // Inside of the bowl: shaded darker towards the back wall, a thin lip highlight at the front.
                float inner = Sq(X / (rimRx - 2.5f)) + Sq((Y - rimY - .5f) / (rimRy - 1.5f));
                if (inner > 1)
                    return Sh(KitchenArt.Ceram, Y > rimY ? .95f : .7f, x, y);
                return Sh(KitchenArt.Ceram, .38f + (Y - rimY) / rimRy * .25f - X / rimRx * .08f, x, y);
            }

            if (Y > rimY && Y < h - 3)
            {
                float t = (Y - rimY) / (h - 3 - rimY), half = Lerp(rimRx, rimRx * .58f, t * t);
                if (Mathf.Abs(X) <= half)
                {
                    float light = .78f - X / half * .32f - t * .22f;
                    bool band = Mathf.Abs(t - .3f) < .06f;
                    bool dot = Mathf.Abs(t - .55f) < .07f && ((x / 6) & 1) == 0 && Mathf.Abs(X) < half - 3;
                    return band || dot ? Sh(KitchenArt.Blue, light, x, y) : Sh(KitchenArt.Ceram, light, x, y);
                }
            }

            return Y >= h - 3 && Y < h - 1 && Mathf.Abs(X) <= rimRx * .4f ? Sh(KitchenArt.Ceram, .42f, x, y) : None;
        }, front ? (Color32?)null : KitchenArt.Out);

        /// <summary>
        /// The bowl with the fried rice in it: the rice fills the bowl's mouth wall to wall and is heaped into a
        /// low dome above the rim, its foot tucked behind the front lip (never spilling over the bowl's side).
        /// Rice is drawn grain by grain (3 x 2 px grains lit from the top left, one ramp step per grain) with
        /// the same 간장 colour, 눌음, egg curds and 대파 as in the pan. <paramref name="fill"/> 0-1 is how much has
        /// been scooped in.
        /// </summary>
        public static void FilledBowl(PixelCanvas a, float cx, float cy, bool big, EggFriedRiceState s, float fill, float time = 0)
        {
            if (a.SpriteFilter != null && fill >= .999f && s.Eggs == 3 && s.ScallionLook > .95f && s.ScallionFry >= .8f && s.ScallionFry <= 1.2f && s.EggSet >= .6f && s.EggSet <= 1.1f && s.OilHeat >= .7f && s.OilHeat <= 1.05f && s.SoyIn > .95f && s.BurnLook < .05f && s.Stuck < .05f && s.Spill < .01f && s.Rounds >= 2.6f && s.Rounds <= 3.4f)
            {
                ScenarioCookingSprites.Draw(a, "A05/16_served", cx, cy, big ? 2 : 1);
                return;
            }
            PixelSprite bowl = ServingBowl(big);
            float bx = Mathf.Round(cx - bowl.W / 2f), by = Mathf.Round(cy - bowl.H * .28f);
            a.Ellipse(cx + 3, by + bowl.H - 2, bowl.W * .42f, bowl.H * .16f, Rgba(0, 0, 0, .3f));
            a.Blit(bowl, bx, by);
            if (fill <= 0)
                return;

            float k = big ? 1 : .55f;
            float f = Mathf.Sqrt(Mathf.Clamp01(fill));
            // The bowl's mouth exactly as BowlSprite paints its inside (pixel-centre coordinates).
            float mx = bx + bowl.W / 2f, my = by + bowl.H * .28f + .5f;
            float mrx = (bowl.W / 2f - 4) * Lerp(.62f, 1, f), mry = (bowl.H * .2f - 1.5f) * Lerp(.62f, 1, f);
            float domeW = mrx - .5f, domeH = 32 * k * f;
            const int seed = 7;

            float soy = Mathf.Clamp01(s.SoyLook), burnt = s.BurnLook, stuck = s.Stuck * .5f;
            float scallion = s.ScallionLook;

            // Dome top (relative to the mouth's centre line) at a column: rounded, with a few clumps and loose grains.
            float Top(int x)
            {
                float u = (x + .5f - mx) / domeW;
                float prof = 1 - u * u;
                if (prof <= 0)
                    return float.MaxValue;
                float clumps = (Vn(x / 3.4f, 5.3f) - .5f) * 3.2f * k + (Hash(x >> 1, 77) > .78f ? -1 : 0);
                return -domeH * Mathf.Pow(prof, .78f) + clumps * Mathf.Sqrt(prof);
            }

            // Front edge of the rice: the inner side of the bowl's front lip.
            float Front(float X) => mry * Mathf.Sqrt(Mathf.Max(0, 1 - Sq(X / mrx)));

            int y0 = Mathf.FloorToInt(my - domeH - 4), y1 = Mathf.CeilToInt(my + mry);
            int x0 = Mathf.FloorToInt(mx - mrx - 1), x1 = Mathf.CeilToInt(mx + mrx + 1);
            for (int x = x0; x <= x1; x++)
            {
                float X = x + .5f - mx;
                float top = Top(x), front = Front(X);
                float back = -front;
                float surface = Mathf.Min(top, back);
                for (int y = y0; y <= y1; y++)
                {
                    float Y = y + .5f - my;
                    bool inMouth = Sq(X / mrx) + Sq(Y / mry) <= 1;
                    bool inDome = top < float.MaxValue && Y >= top && Y <= 0;
                    if (!inMouth && !inDome)
                        continue;

                    // Where the pixel sits on the visible surface: 0 at the top silhouette, 1 at the front lip.
                    float t = Mathf.Clamp01((Y - surface) / Mathf.Max(1, front - surface));
                    float u = Mathf.Clamp(X / (domeW + 2), -1, 1);
                    float face = 1 - Sq((t - .3f) / .75f);
                    float light = .5f + .3f * face - .2f * u - .1f * u * u;

                    // Grains: 3 x 2 px, staggered row to row, a bright corner top left and a dark gap bottom right.
                    int row = y >> 1, sx = x + (row & 1) * 2;
                    int lx = sx % 3, ly = y & 1, grain = sx / 3;
                    float g = Hash(grain + row * 31 + seed, row);
                    light += (g - .5f) * .16f;
                    if (lx == 0 && ly == 0)
                        light += .09f;
                    else if (lx == 2 && ly == 1)
                        light -= .17f;

                    // A crisp darker edge along the top silhouette, and shade where the rice tucks under the lip.
                    if (Y - surface < 1)
                        light -= .2f;
                    if (front - Y < 1.6f)
                        light -= .2f;

                    Color32 c = Sh(Rice, light, grain, row);
                    c = Mix(c, Sh(Yolk, light + .15f, grain, row), .08f);
                    c = Mix(c, Sh(SoyRice, light + .05f, grain, row), .82f * soy);
                    if (burnt > 0)
                        c = Mix(c, Sh(Crust, light + .1f, grain, row), .5f * Mathf.Clamp01(burnt) * Hash(grain, row + 3));
                    if (stuck > 0 && t > .6f && Hash(grain + 5, row * 2 + 1) < stuck * (t - .45f) * 1.6f)
                        c = Sh(Crust, light, grain, row);
                    else if (scallion > 0 && Hash(grain + 41, row + 17) > 1 - .05f * scallion)
                        c = Mix(Sh(Hash(grain, row + 1) > .5f ? UdonArt.Leaf : UdonArt.Pale, light + .05f, grain, row),
                            Sh(Golden, light + .1f, grain, row), Mathf.Clamp01(s.ScallionFry * .45f));
                    else if (lx == 0 && ly == 0 && light > .62f && Hash(grain + 3, row + 9) > .9f)
                        c = Mix(c, new Color32(255, 250, 232, 255), .55f); // oil gloss on a grain
                    a.Blend(x, y, c);
                }
            }

            // Egg curds sitting in the rice, placed on the visible surface.
            float curds = Mathf.Clamp01(s.Curds);
            int count = Mathf.RoundToInt(Lerp(9, 15, curds) * (big ? 1 : .55f) * f);
            float size = Lerp(6.5f, 3.6f, Mathf.Sqrt(curds)) * (big ? 1 : .6f);
            float brown = Mathf.Clamp01((s.EggSet + .2f - 1) * 1.6f) + soy * .25f;
            for (int i = 0; i < count; i++)
            {
                float u = Lerp(-.8f, .8f, Hash(i * 17 + 7, 51));
                int x = Mathf.RoundToInt(mx + u * domeW);
                float top = Top(x), front = Front(x + .5f - mx);
                if (top == float.MaxValue)
                    continue;
                float y = my + Mathf.Lerp(top + 3, front - 3, Lerp(.1f, .8f, Hash(i * 23 + 3, 53)));
                float w = size * (.7f + Hash(i * 31 + 1, 55) * .6f);
                Curd(a, x, y, w, w * .64f, Mathf.Max(.85f, s.EggSet + .2f), brown, i * 7 + 3);
            }

            // A few fresh 대파 rings on top.
            int rings = Mathf.RoundToInt((big ? 7 : 3) * f * scallion);
            for (int i = 0; i < rings; i++)
            {
                float u = Lerp(-.62f, .62f, Hash(i * 13 + 5, 97));
                int x = Mathf.RoundToInt(mx + u * domeW);
                float top = Top(x);
                if (top == float.MaxValue)
                    continue;
                float y = my + Mathf.Lerp(top + 2, Front(x + .5f - mx) - 4, Lerp(.05f, .75f, Hash(i * 29 + 11, 61)));
                Ring(a, x, Mathf.Round(y), i % 3 != 0, .25f);
            }

            a.Blit(BowlFront(big), bx, by);

            if (big)
            {
                // Thin wisps of steam curling up off the top of the dome, fading as they rise.
                float top0 = my - domeH;
                for (int i = 0; i < 3; i++)
                {
                    float drift = (time * 4 + i * 5) % 6;
                    for (int j = 0; j < 22; j++)
                    {
                        float rise = j + drift;
                        float sx = mx - 20 + i * 19 + Mathf.Sin(rise * .28f - time * 1.6f + i * 2.1f) * (1 + rise * .1f);
                        float alpha = .2f * Mathf.Clamp01(j / 3f) * (1 - rise / 28f);
                        int px = Mathf.RoundToInt(sx), py = Mathf.RoundToInt(top0 - 2 - rise);
                        a.Blend(px, py, new Color32(255, 250, 240, 255), alpha);
                        a.Blend(px + 1, py, new Color32(255, 250, 240, 255), alpha * .45f);
                    }
                }
            }
        }
    }
}
