using System.Collections.Generic;
using UnityEngine;
using static FantasyClinaryArk.Px;

namespace FantasyClinaryArk
{
    /// <summary>How one 돼지 목심 looks at the moment.</summary>
    internal struct RoastLook
    {
        public float Wet;      // surface water still on it, 1 = straight from the pack
        public float Rub;      // rub coverage 0-1
        public float Marinate; // 0-1: the rub has drawn out moisture and turned dark and tacky
        public float Bark;     // 0 raw … 1 deep mahogany crust … 1.4 dried out
        public float Sauce;    // pulled meat coated in barbecue sauce, 0-1 (wetter past 1)
    }

    /// <summary>
    /// A28 풀드포크 drawn like the rest of the kitchen: the marbled 목심 with its rub, the roasting dish with
    /// apple juice and foil, the fridge, the two forks, the pulled strands, the buns and the cheese.
    /// </summary>
    internal static class PulledPorkArt
    {
        private static readonly Color32 Out = KitchenArt.Out, Cream = Hex("#fff6e4");
        private static readonly Color32 MeatRaw = Hex("#cc6e6a"), FatRaw = Hex("#f2ddd4"), RubC = Hex("#a8482c"), RubDark = Hex("#6a2a18");
        private static readonly Color32 BarkC = Hex("#6e2e14"), BarkDeep = Hex("#3a160a"), Inner = Hex("#dcaa82"), InnerDark = Hex("#b07850");
        public static readonly Color32 Bbq = Hex("#7a2412"), Juice = Hex("#c8862a");
        private static readonly Color32[] Enamel = Ramp("#a8a49c", "#cfcac0", "#e8e4dc", "#f8f6f0", "#ffffff");

        public static Color32 Shade(Color32 c, float light, int x, int y) => DongpoArt.Shade(c, light, x, y);

        // ------------------------------------------------------------------ the shoulder

        private static Color32 Surface(RoastLook l, int x, int y, int seed, bool top, out float lift)
        {
            lift = 0;
            // Raw: deep pink meat with a few thin seams of fat along the grain.
            float marb = Vn(x / 9f + seed, y / 2.6f + seed * .3f);
            Color32 c = Mathf.Abs(marb - .5f) < .025f ? FatRaw : MeatRaw;
            if (Mathf.Abs(marb - .5f) < .05f && c.Equals(MeatRaw))
                c = Mix(MeatRaw, FatRaw, .35f);
            // Rub: an uneven brick-red coat with a few pepper specks.
            if (l.Rub > 0 && Vn(x / 2.5f + 31 + seed, y / 2f) < l.Rub * 1.05f)
            {
                c = Mix(Mix(RubC, RubDark, Vn(x / 4f + seed, y / 3f) * .5f), RubDark, l.Marinate * .5f);
                float h = Hash(x * 7 + seed, y * 11);
                if (h < .04f)
                    c = Hex("#24140e");
                else if (h > .97f && l.Marinate < .5f)
                    c = Hex("#e8d2b0");
                if (l.Marinate > .3f && Vn(x / 3f + 7, y / 2f) > .78f)
                    lift = .1f * l.Marinate;  // tacky, moist rub catching the light
            }

            if (l.Bark > 0)
            {
                // Bark: a craggy near-black mahogany crust, lighter on the bumps, with glistening rendered fat.
                float crag = Vn(x / 2.5f + seed, y / 1.8f) * .6f + Vn(x / 6f + 9, y / 4f) * .4f;
                Color32 bark = Mix(Mix(BarkDeep, BarkC, crag), Hex("#a4502a"), Mathf.Clamp01(crag - .6f) * 1.6f);
                bark = Mix(bark, BarkDeep, Mathf.Clamp01(l.Bark - 1) * 1.5f);
                c = Mix(c, bark, Mathf.Clamp01(l.Bark * 1.15f));
                lift += (crag - .5f) * .25f * l.Bark;
                if (top && l.Bark > .5f && Hash(x * 3 + seed, y * 7) < .025f)
                {
                    c = Hex("#d8885a");
                    lift += .15f;
                }
            }

            return c;
        }

        /// <summary>
        /// The 목심 seen from the front and a little above: an irregular rounded top and the side under it.
        /// <paramref name="shrink"/> 0-1 eats into it from the right as it is pulled apart, showing the soft
        /// fibrous inside along the torn edge.
        /// </summary>
        public static void Shoulder(PixelCanvas a, float cx, float cy, float w, float h, RoastLook l, int seed, float shrink = 0)
        {
            float rx = w / 2, ry = w * .3f;
            float cut = cx + rx - shrink * w * 1.02f;

            float Edge(float ang) => 1 + .09f * Mathf.Sin(ang * 3 + seed) + .06f * Mathf.Sin(ang * 5 + seed * 2);

            bool InTop(float x, float y, float yc)
            {
                float dx = (x + .5f - cx) / rx, dy = (y + .5f - yc) / ry;
                return dx * dx + dy * dy <= Sq(Edge(Mathf.Atan2(dy, dx)));
            }

            bool Inside(int x, int y)
            {
                if (x > cut)
                    return false;
                if (InTop(x, y, cy))
                    return true;
                if (y < cy)
                    return false;
                float dxb = (x + .5f - cx) / (rx * .9f), dyb = (y + .5f - cy - h) / (ry * .85f);
                if (dxb * dxb + dyb * dyb <= Sq(Edge(Mathf.Atan2(dyb, dxb) + 1)))
                    return true;
                if (y > cy + h)
                    return false;
                float t = (y - cy) / Mathf.Max(1, h), dx = (x + .5f - cx) / (rx * Mathf.Lerp(1, .9f, t));
                return Mathf.Abs(dx) <= Edge(dx >= 0 ? 0 : Mathf.PI) * .98f;
            }

            a.Ellipse(cx + 3, cy + h + ry * .6f, rx * .98f, ry * .6f, Rgba(0, 0, 0, .3f));
            for (int y = Mathf.FloorToInt(cy - ry * 1.2f - 2); y <= cy + h + ry * 1.2f + 2; y++)
            for (int x = Mathf.FloorToInt(cx - rx * 1.2f - 2); x <= cx + rx * 1.2f + 2; x++)
            {
                if (!Inside(x, y))
                {
                    if (Inside(x - 1, y) || Inside(x + 1, y) || Inside(x, y - 1) || Inside(x, y + 1))
                        a.Blend(x, y, Out);
                    continue;
                }

                bool top = InTop(x, y, cy);
                float u = (x + .5f - cx) / rx;
                float dyTop = (y + .5f - cy) / ry;
                float light = top ? .7f - u * .16f - dyTop * .14f - (u * u + dyTop * dyTop) * .1f : .42f - u * .18f - (y - cy) / (h + ry) * .16f;
                if (top && !InTop(x, y - 2, cy))
                    light += .12f;
                if (!top && InTop(x, y - 1, cy))
                    light -= .08f;
                Color32 c = Surface(l, x, y, seed, top, out float lift);
                light += lift;
                // Torn edge: soft pale fibres.
                if (shrink > 0 && x > cut - 4)
                {
                    c = (y + x / 3) % 3 == 0 ? InnerDark : Inner;
                    light = .55f + (x > cut - 1 ? -.1f : .05f);
                }

                a.Blend(x, y, Shade(c, light, x, y));
            }
        }

        // ------------------------------------------------------------------ pulled meat

        /// <summary>
        /// A heap of pulled pork: short curling strands of pale cooked meat with bits of dark bark, glossy and
        /// darker once the barbecue sauce is mixed in. <paramref name="amount"/> 0-1 scales the heap.
        /// </summary>
        public static void Pulled(PixelCanvas a, float cx, float cy, float rx, float ry, float amount, float sauce, float bark, int seed, float mixed = 1)
        {
            if (amount <= 0)
                return;
            int n = Mathf.RoundToInt(amount * rx * ry * .9f);
            var strands = new List<Vector3>(n);
            for (int i = 0; i < n; i++)
            {
                float ang = Hash(i, seed) * Mathf.PI * 2, rad = Mathf.Sqrt(Hash(i + 7, seed)) * Mathf.Sqrt(amount);
                float sx = cx + Mathf.Cos(ang) * rad * rx, sy = cy + Mathf.Sin(ang) * rad * ry;
                // Heap: strands near the middle sit higher.
                sy -= (1 - rad * rad) * ry * .55f;
                strands.Add(new Vector3(sx, sy, i));
            }

            strands.Sort((p, q) => p.y.CompareTo(q.y));
            a.Ellipse(cx + 2, cy + 2, rx * Mathf.Sqrt(amount) + 1, ry * Mathf.Sqrt(amount) * .7f + 1, Rgba(0, 0, 0, .25f));
            float wet = Mathf.Clamp01(sauce) * mixed;
            Color32 light1 = Hex("#e6b892"), mid = Inner, dark = InnerDark;
            foreach (Vector3 s in strands)
            {
                int i = (int)s.z;
                int len = 6 + (int)(Hash(i, seed + 3) * 6);
                // Strands mostly follow the grain (near horizontal), curling a little.
                float dir = (Hash(i, seed + 5) - .5f) * 1.4f + (Hash(i, seed + 6) < .5f ? 0 : Mathf.PI), curl = (Hash(i, seed + 9) - .5f) * .3f;
                bool barkBit = Hash(i, seed + 11) < .14f * Mathf.Clamp01(bark);
                bool sauced = Hash(i, seed + 13) < wet;
                float tone = Hash(i, seed + 15);
                Color32 col = barkBit ? Mix(BarkDeep, BarkC, Hash(i, 2)) : tone < .3f ? dark : tone < .75f ? mid : light1;
                if (sauced)
                    col = Mix(col, Bbq, barkBit ? .25f : .55f);
                float x = s.x, y = s.y;
                for (int j = 0; j < len; j++)
                {
                    float d = dir + curl * j;
                    x += Mathf.Cos(d);
                    y += Mathf.Sin(d) * .45f;
                    int px = Mathf.RoundToInt(x), py = Mathf.RoundToInt(y);
                    a.Blend(px, py + 2, Rgba(40, 16, 8, .4f));
                    float lit = .66f - j * .015f;
                    Color32 top = Shade(col, lit + .08f, px, py), under = Shade(col, lit - .14f, px, py + 1);
                    if (sauced && (j + i) % 5 == 0)
                        top = Mix(top, Hex("#f0a080"), .6f);  // a glint of sauce
                    a.Blend(px, py, top);
                    a.Blend(px, py + 1, under);
                }
            }
        }

        // ------------------------------------------------------------------ dish, foil, juice

        /// <summary>
        /// The rectangular enamel roasting dish seen from the front and above, with the apple juice in the
        /// bottom (<paramref name="juice"/> ml), and the foil laid over it with <paramref name="crimps"/> corners
        /// pressed down (0-4). Call <see cref="DishFront"/> after drawing what is inside.
        /// </summary>
        public static void DishBack(PixelCanvas a, float cx, float cy, float w, float d, float juice, float time)
        {
            float x0 = cx - w / 2, x1 = cx + w / 2, y0 = cy - d / 2, y1 = cy + d / 2;
            a.Ellipse(cx + 3, y1 + 16, w * .55f, 8, Rgba(0, 0, 0, .3f));
            // Rim and inside.
            for (int y = Mathf.FloorToInt(y0 - 3); y <= y1 + 3; y++)
            for (int x = Mathf.FloorToInt(x0 - 3); x <= x1 + 3; x++)
            {
                if (!RoundRect(x, y, x0 - 3, y0 - 3, x1 + 3, y1 + 3, 6))
                    continue;
                bool inner = RoundRect(x, y, x0 + 2, y0 + 2, x1 - 2, y1 - 2, 4);
                float u = (x - cx) / w, v = (y - cy) / d;
                Color32 c = inner ? Sh(Enamel, .5f - v * .2f - u * .1f, x, y) : Sh(Enamel, .85f - u * .2f - (v > 0 ? .1f : 0), x, y);
                if (!inner && (x < x0 - 2 || x > x1 + 2 || y < y0 - 2))
                    c = Sh(Enamel, .6f, x, y);
                a.Blend(x, y, c);
            }

            if (juice > 0)
            {
                // A shallow amber pool along the bottom, catching the light.
                float level = Mathf.Clamp01(juice / 200f);
                for (int y = Mathf.FloorToInt(y1 - 2 - level * d * .5f); y <= y1 - 2; y++)
                for (int x = Mathf.FloorToInt(x0 + 3); x <= x1 - 3; x++)
                {
                    if (!RoundRect(x, y, x0 + 2, y0 + 2, x1 - 2, y1 - 2, 4))
                        continue;
                    a.Blend(x, y, Juice, .55f);
                    if (Mathf.Sin(x * .4f + time * 2) > .93f)
                        a.Blend(x, y, Cream, .4f);
                }
            }
        }

        /// <summary>The dish's front wall and blue band, drawn over the meat.</summary>
        public static void DishFront(PixelCanvas a, float cx, float cy, float w, float d, float wall = 16)
        {
            float x0 = cx - w / 2, x1 = cx + w / 2, y1 = cy + d / 2;
            for (int y = Mathf.FloorToInt(y1 + 1); y <= y1 + wall; y++)
            for (int x = Mathf.FloorToInt(x0 - 3); x <= x1 + 3; x++)
            {
                float t = (y - y1) / wall;
                float inset = t * 4;
                if (x < x0 - 3 + inset || x > x1 + 3 - inset)
                    continue;
                if (x < x0 - 2 + inset || x > x1 + 2 - inset || y >= y1 + wall)
                {
                    a.Blend(x, y, Out);
                    continue;
                }

                float u = (x - cx) / w;
                Color32 c = Sh(Enamel, .72f - u * .3f - t * .25f + (Mathf.Abs(u + .3f) < .03f ? .2f : 0), x, y);
                if (t > .3f && t < .45f)
                    c = Sh(Ramp("#2c3f73", "#3f5aa0", "#6f8bd0"), .8f - u * .5f, x, y);
                a.Blend(x, y, c);
            }

            a.FillRect(x0 - 3, y1 + 1, w + 6, 1, Sh(Enamel, .95f, 0, 0));
        }

        /// <summary>Foil over the dish: a silver sheet with a soft sheen and a few creases, domed over the meat, corners crimped down.</summary>
        public static void Foil(PixelCanvas a, float cx, float cy, float w, float d, float cover, int crimps, float puff)
        {
            if (cover <= 0)
                return;
            float x0 = cx - w / 2 - 4, x1 = x0 + (w + 8) * cover, y0 = cy - d / 2 - 4, y1 = cy + d / 2 + 2;
            for (int y = Mathf.FloorToInt(y0 - puff - 1); y <= y1 + 5; y++)
            for (int x = Mathf.FloorToInt(x0); x <= x1; x++)
            {
                float u = (x + .5f - cx) / (w / 2 + 4), v = (y + .5f - cy) / (d / 2 + 4);
                // The dome only lifts the top edge (the silhouette over the meat); the sheet still reaches the front rim.
                float rise = Mathf.Max(0, 1 - u * u), top = y0 - puff * .45f * rise;
                float face = Mathf.Clamp01((y + .5f - top) / Mathf.Max(1, y1 - top));
                float bump = rise * Mathf.Max(0, 1 - Sq((face - .3f) / .7f));
                float yy = y;
                bool sheet = y + .5f >= top && yy <= y1;
                // Crimped corners: the foil folded down over the rim.
                int corner = (u < 0 ? 0 : 1) + (v < 0 ? 0 : 2);
                bool folded = !sheet && corner < crimps && Mathf.Abs(u) > .8f && y > y1 && y <= y1 + 5;
                if (!sheet && !folded)
                {
                    bool edge = y + .5f >= top - 1 && yy <= y1 + 1 || corner < crimps && Mathf.Abs(u) > .78f && y > y1 && y <= y1 + 6;
                    if (edge)
                        a.Blend(x, y, Out);
                    continue;
                }

                float light = .62f - u * .12f - face * .14f + bump * (.12f - u * .3f - (face - .3f) * .3f);
                light += (Vn(x / 5f + 5, y / 3f) - .5f) * .14f + (Vn(x / 2f + 9, y / 1.5f) - .5f) * .12f;
                if (Mathf.Abs(Vn(x / 9f + 21, y / 4f) - .5f) < .018f)
                    light -= .22f;  // creases
                else if (Mathf.Abs(Vn(x / 9f + 21, y / 4f) - .53f) < .012f)
                    light += .18f;
                if (folded)
                    light = .42f - u * .1f;
                a.Blend(x, y, Sh(KitchenArt.Steel, light + .15f, x, y));
            }

            if (cover < 1)
                for (int y = Mathf.FloorToInt(y0); y <= y1; y++)
                    a.FillRect(Mathf.Round(x1), y, 1, 1, Out);
        }

        private static bool RoundRect(float x, float y, float x0, float y0, float x1, float y1, float r)
        {
            if (x < x0 || x > x1 || y < y0 || y > y1)
                return false;
            float dx = Mathf.Max(0, Mathf.Max(x0 + r - x, x - (x1 - r))), dy = Mathf.Max(0, Mathf.Max(y0 + r - y, y - (y1 - r)));
            return dx * dx + dy * dy <= r * r;
        }

        // ------------------------------------------------------------------ fridge

        private static PixelSprite fridge;
        public const float FridgeShelf = 134;

        /// <summary>The open fridge filling the screen: white walls, two glass shelves, the open door with its rack, the lamp.</summary>
        public static void Fridge(PixelCanvas a, float time)
        {
            fridge ??= Make(320, 180, (x, y) =>
            {
                float u = x / 320f, v = y / 180f;
                if (x >= 270)
                {
                    // The open door to the right with its racks.
                    if (y > 44 && y < 50 || y > 112 && y < 118)
                        return Sh(Ramp("#9fb6c4", "#c8dce6", "#e6f2f8"), .6f, x, y);
                    return Sh(Enamel, .78f - (x - 270) / 50f * .3f, x, y);
                }

                if (x >= 262)
                    return Sh(Enamel, .5f, x, y);
                if (x < 14 || y < 8)
                    return Sh(Enamel, .9f - u * .2f, x, y);
                // Back wall: cold blue-white, brighter near the lamp.
                float l = .55f + Mathf.Max(0, .3f - Mathf.Abs(u - .45f)) - v * .2f;
                Color32 c = Sh(Ramp("#8ea4b2", "#b2c6d2", "#d4e4ec", "#eef6fa"), l, x, y);
                if (y == 70 || y == (int)FridgeShelf)
                    return Hex("#f4fbff");
                if (y > 70 && y < 74 || y > FridgeShelf && y < FridgeShelf + 4)
                    return Mix(c, Hex("#a8c8d8"), .6f);
                return c;
            }, Out);
            a.Blit(fridge, 0, 0);
            a.Ellipse(140, 14, 12, 3, Hex("#fff8d8"));
            a.Ellipse(140, 14, 22, 7, Rgba(255, 248, 216, .15f));
            // Things already on the upper shelf.
            a.FillRect(52, 46, 26, 24, Out);
            a.FillRect(53, 47, 24, 23, Hex("#e8e0c8"));
            a.FillRect(53, 47, 24, 5, Hex("#c84a3a"));
            a.FillRect(200, 40, 16, 30, Out);
            a.FillRect(201, 41, 14, 29, Hex("#8ab070"));
            a.FillRect(201, 41, 4, 29, Hex("#a8cc8c"));
            for (int i = 0; i < 4; i++)
            {
                a.FillRect(276 + i * 10, 22, 8, 22, Out);
                a.FillRect(277 + i * 10, 23, 6, 21, i == 1 ? Hex("#f4f0e4") : i == 3 ? Hex("#c84a3a") : Hex("#d8a040"));
            }
        }

        /// <summary>Plastic wrap stretched over the tray: a faint sheen and a couple of bright creases.</summary>
        public static void Wrap(PixelCanvas a, float x0, float y0, float w, float h)
        {
            for (int y = (int)y0; y < y0 + h; y++)
            for (int x = (int)x0; x < x0 + w; x++)
            {
                a.Blend(x, y, Hex("#e8f4fa"), .1f);
                float d = (x - x0) - (y - y0) * 1.4f;
                if (d > 10 && d < 12 || d > 50 && d < 51)
                    a.Blend(x, y, Color.white, .4f);
            }
        }

        // ------------------------------------------------------------------ tools and ingredients

        private static PixelSprite fork, towel, bbq;
        private static readonly Dictionary<int, PixelSprite> jars = new Dictionary<int, PixelSprite>();

        /// <summary>A dinner fork, tines down.</summary>
        public static PixelSprite Fork => fork ??= Make(9, 44, (x, y) =>
        {
            if (y < 24)
            {
                // Handle tapering towards the neck.
                float hw = y < 18 ? 2.5f : 2.5f - (y - 18) * .25f;
                if (Mathf.Abs(x + .5f - 4.5f) > hw)
                    return None;
                return Sh(KitchenArt.Steel, .9f - (x - 2) / 5f * .6f, x, y);
            }

            if (y < 30)
                return Sh(KitchenArt.Steel, .8f - x / 9f * .5f, x, y);
            // Four tines.
            if (x % 2 == 1 || x == 0 || x == 8)
                return None;
            return Sh(KitchenArt.Steel, .75f - x / 9f * .4f, x, y);
        }, Out);

        /// <summary>A folded kitchen paper towel with its embossed dots.</summary>
        public static PixelSprite Towel => towel ??= Make(30, 22, (x, y) =>
        {
            float l = .85f - x / 30f * .2f - y / 22f * .15f;
            if ((x + y * 2) % 5 == 0 && y % 3 == 1)
                l -= .12f;
            if (y == 10)
                l -= .2f;
            return Sh(Ramp("#c8c4bc", "#e2ded6", "#f4f2ec", "#ffffff"), l, x, y);
        }, Out);

        /// <summary>A plain glass bottle of dark barbecue sauce with a black cap and a kraft label.</summary>
        public static PixelSprite BbqBottle => bbq ??= Make(18, 46, (x, y) =>
        {
            float X = Mathf.Abs(x + .5f - 9);
            float hw = y < 6 ? 3.5f : y < 14 ? 3.5f + (y - 6) * .5f : 8;
            if (X > hw)
                return None;
            float u = x / 18f;
            if (y < 6)
                return Sh(Ramp("#121216", "#25252d", "#40404c", "#5a5b69"), .8f - u * .6f, x, y);
            if (y > 20 && y < 34)
                return Sh(Ramp("#9a7a4a", "#c4a26a", "#e2c690"), .85f - u * .6f, x, y);
            Color32 c = Sh(Ramp("#2a0a04", "#4a1408", "#6a2010", "#8a3018"), .7f - u * .6f, x, y);
            if (x == 5 && y > 8)
                c = Hex("#c86a50");
            return c;
        }, Out);

        /// <summary>A small spice jar with its powder showing through the glass.</summary>
        public static PixelSprite Jar(Color32 powder, Color32 lid)
        {
            int key = powder.r << 16 | powder.g << 8 | powder.b;
            if (jars.TryGetValue(key, out PixelSprite s))
                return s;
            s = Make(14, 20, (x, y) =>
            {
                float u = x / 14f;
                if (y < 5)
                    return Sh(new[] { Scale(lid, .55f), Scale(lid, .8f), lid, Mix(lid, Color.white, .3f) }, .85f - u * .6f, x, y);
                if (y < 7)
                    return Sh(KitchenArt.Steel, .7f, x, y);
                if (y < 9)
                    return Mix(Hex("#dfeef4"), powder, .2f);
                Color32 c = Mix(powder, Hex("#000000"), u * .25f);
                if (x == 2)
                    c = Mix(c, Color.white, .5f);
                return c;
            }, Out);
            jars[key] = s;
            return s;
        }

        // ------------------------------------------------------------------ bun, cheese, burger

        private static readonly Color32[] BunCrust = Ramp("#7a3a12", "#a85a20", "#c97a32", "#e09a4a", "#f2be78");
        private static readonly Color32 Crumb = Hex("#f4e2bc"), CrumbToast = Hex("#d89a4c"), CheeseC = Hex("#f2b84a");

        /// <summary>One bun half seen from above, cut side up: soft crumb browning with <paramref name="toast"/>.</summary>
        public static void BunFace(PixelCanvas a, float cx, float cy, float rx, float ry, float toast, int seed)
        {
            a.Ellipse(cx + 1, cy + 3, rx + 1, ry + 1, Rgba(0, 0, 0, .25f));
            a.Ellipse(cx, cy + 2, rx + 1, ry + 1, Out);
            a.Ellipse(cx, cy + 1.5f, rx, ry, Sh(BunCrust, .5f, 0, 0));
            for (int y = Mathf.FloorToInt(cy - ry); y <= cy + ry; y++)
            for (int x = Mathf.FloorToInt(cx - rx); x <= cx + rx; x++)
            {
                float e = Sq((x + .5f - cx) / (rx - 1.5f)) + Sq((y + .5f - cy) / (ry - 1));
                if (e > 1)
                    continue;
                float t = Mathf.Clamp01(toast * (1.1f - e * .35f) + (Vn(x / 3f + seed, y / 2f) - .5f) * .25f);
                Color32 c = t < 1 ? Mix(Crumb, CrumbToast, t) : Mix(CrumbToast, BunCrust[0], Mathf.Clamp01(toast - 1));
                float light = .62f - (x - cx) / rx * .1f - (y - cy) / ry * .1f;
                if (Hash(x * 3 + seed, y * 5) < .12f)
                    light -= .12f;  // air holes in the crumb
                a.Blend(x, y, Shade(c, light, x, y));
            }
        }

        /// <summary>A side view of the finished burger: toasted bun, pulled pork spilling out, melting cheese, the top dome.</summary>
        public static void Burger(PixelCanvas a, float cx, float by, float w, float pork, float sauce, float bark, float cheese, float toast,
            bool top, int seed)
        {
            float rx = w / 2;
            // Bottom bun: a flat slab with a rounded underside.
            for (int y = Mathf.FloorToInt(by - 9); y <= by + 1; y++)
            for (int x = Mathf.FloorToInt(cx - rx - 1); x <= cx + rx + 1; x++)
            {
                float t = (y - (by - 9)) / 10f;
                float half = rx * (t < .7f ? 1 : Mathf.Sqrt(Mathf.Max(0, 1 - Sq((t - .7f) / .32f))));
                float dx = Mathf.Abs(x + .5f - cx);
                if (dx > half + 1)
                    continue;
                if (dx > half || y == by + 1)
                {
                    a.Blend(x, y, Out);
                    continue;
                }

                Color32 c = y < by - 6 ? Mix(Crumb, CrumbToast, Mathf.Clamp01(toast)) : Sh(BunCrust, .7f - t * .4f - (x - cx) / rx * .15f, x, y);
                a.Blend(x, y, y < by - 6 ? Shade(c, .6f, x, y) : c);
            }

            // Pulled pork heaped on, spilling over the edges.
            if (pork > 0)
                Pulled(a, cx, by - 12, rx * 1.06f, 7, Mathf.Clamp01(pork), sauce, bark, seed);
            float porkTop = by - 12 - 7 * Mathf.Clamp01(pork) * .9f;
            // Cheese slice draped over the pork, corners drooping and melting down.
            if (cheese > 0)
            {
                float droop = Mathf.Clamp01(cheese);
                float ty = porkTop - 1;
                for (int x = Mathf.FloorToInt(cx - rx * .9f); x <= cx + rx * .9f; x++)
                {
                    float u = (x + .5f - cx) / (rx * .9f);
                    int drop = Mathf.RoundToInt((Mathf.Abs(u) > .7f ? (Mathf.Abs(u) - .7f) * 22 * droop : 0) + Hash(x, seed) * 3 * droop);
                    a.FillRect(x, ty - 1, 1, 1, Out);
                    for (int y = 0; y <= 2 + drop; y++)
                        a.Blend(x, Mathf.RoundToInt(ty) + y, Shade(CheeseC, y == 0 ? .78f : .6f - y * .03f, x, Mathf.RoundToInt(ty) + y));
                    a.FillRect(x, ty + 3 + drop, 1, 1, Out);
                }
            }

            if (!top)
                return;
            // Top bun: a golden dome with a soft highlight.
            float topY = porkTop - 3;
            for (int y = Mathf.FloorToInt(topY - 20); y <= topY + 1; y++)
            for (int x = Mathf.FloorToInt(cx - rx - 2); x <= cx + rx + 2; x++)
            {
                float dx = (x + .5f - cx) / (rx + 1), dy = (y + .5f - topY) / 20f;
                float e = dx * dx + dy * dy;
                if (dy > 0)
                    e = dx * dx * (1 + dy * 4);
                if (e > 1)
                {
                    if (e < 1.1f && y <= topY)
                        a.Blend(x, y, Out);
                    continue;
                }

                if (y > topY - 2)
                {
                    a.Blend(x, y, Shade(Mix(Crumb, CrumbToast, Mathf.Clamp01(toast)), .55f, x, y));
                    continue;
                }

                float light = .7f - dx * .25f + dy * .25f;
                if (Sq((dx + .35f) / .22f) + Sq((dy + .62f) / .12f) < 1)
                    light += .22f;
                a.Blend(x, y, Sh(BunCrust, light, x, y));
            }

            a.FillRect(cx - rx, topY + 1, rx * 2, 1, Out);
        }

        /// <summary>A square slice of cheese seen from above, on a flat surface.</summary>
        public static void CheeseSlice(PixelCanvas a, float cx, float cy, float s, float melt)
        {
            for (int y = Mathf.FloorToInt(cy - s * .35f - 1); y <= cy + s * .35f + 1; y++)
            for (int x = Mathf.FloorToInt(cx - s / 2 - 1); x <= cx + s / 2 + 1; x++)
            {
                float u = (x + .5f - cx) / (s / 2), v = (y + .5f - cy) / (s * .35f);
                float wob = melt * .12f * Mathf.Sin(x * .7f + y);
                bool inside = Mathf.Abs(u) <= 1 + wob && Mathf.Abs(v) <= 1 + wob;
                bool edge = Mathf.Abs(u) <= 1.12f + wob && Mathf.Abs(v) <= 1.16f + wob;
                if (!inside)
                {
                    if (edge)
                        a.Blend(x, y, Out);
                    continue;
                }

                a.Blend(x, y, Shade(CheeseC, .66f - u * .08f - v * .1f + (melt > .3f && Vn(x / 3f, y / 2f) > .7f ? .12f : 0), x, y));
            }
        }
    }
}
