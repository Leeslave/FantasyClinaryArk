using UnityEngine;
using static FantasyClinaryArk.Px;

namespace FantasyClinaryArk
{
    /// <summary>
    /// Procedural props for the recipe minigames, painted like the story kitchens: ramps lit from the top left,
    /// a little noise for grain and the shared dark outline. Every food is tinted from its ingredient's colour.
    /// </summary>
    internal static class RecipeArt
    {
        private static readonly Color32 White = Hex("#fffaf0");
        private static readonly Color32 Golden = Hex("#c48a3a");
        private static readonly Color32 Burnt = Hex("#3a2010");

        public static Color32[] RampOf(Color32 c) => new[]
        {
            Scale(c, .38f), Scale(c, .58f), Scale(c, .78f), c, Mix(c, White, .28f), Mix(c, White, .55f)
        };

        /// <summary>Raw colour browning to golden at 1 and burning past it.</summary>
        public static Color32 Cooked(Color32 raw, float done)
        {
            if (done <= 1)
                return Mix(raw, Golden, Mathf.Clamp01(done) * .72f);
            return Mix(Mix(raw, Golden, .72f), Burnt, Mathf.Clamp01((done - 1) / .6f));
        }

        /// <summary>A lumpy, shaded piece of food with the dark outline.</summary>
        public static void Blob(PixelCanvas a, float cx, float cy, float rx, float ry, Color32[] ramp, int seed, bool outline = true)
        {
            if (rx < .5f || ry < .5f)
                return;
            if (outline)
                a.Ellipse(cx, cy, rx + 1, ry + 1, KitchenArt.Out);
            for (int y = Mathf.FloorToInt(cy - ry); y <= Mathf.CeilToInt(cy + ry); y++)
            for (int x = Mathf.FloorToInt(cx - rx); x <= Mathf.CeilToInt(cx + rx); x++)
            {
                float u = (x + .5f - cx) / rx, v = (y + .5f - cy) / ry, e = u * u + v * v;
                if (e > 1)
                    continue;
                float light = .7f - u * .22f - v * .3f - e * .25f + (Hash(x + seed * 13, y + seed * 7) - .5f) * .16f;
                if (u > -.65f && u < -.15f && v > -.7f && v < -.25f)
                    light += .14f;
                a.Blend(x, y, Sh(ramp, light, x, y));
            }
        }

        /// <summary>A scatter of small pieces inside an ellipse (chopped vegetables, meat in a pan …).</summary>
        public static void Pieces(PixelCanvas a, float cx, float cy, float rx, float ry, int count, Food[] foods, int seed,
            float done = 0, float size = 4)
        {
            if (foods.Length == 0)
                return;
            for (int i = 0; i < count; i++)
            {
                float angle = Hash(i, seed) * Mathf.PI * 2, r = Mathf.Sqrt(Hash(seed, i + 3)) * .85f;
                float x = Mathf.Round(cx + Mathf.Cos(angle) * rx * r), y = Mathf.Round(cy + Mathf.Sin(angle) * ry * r);
                Food food = foods[i % foods.Length];
                Color32[] ramp = done > 0 ? RampOf(Cooked(food.Color, done)) : food.Ramp;
                float s = size * (.75f + Hash(i, seed + 5) * .5f);
                Blob(a, x, y, s, s * .72f, ramp, i + seed);
            }
        }

        /// <summary>A 26 × 26 ingredient picture, top-left at (x, y).</summary>
        public static void Icon(PixelCanvas a, float x, float y, Food food, int seed)
        {
            float cx = x + 13, cy = y + 14;
            switch (food.Form)
            {
                case FoodForm.Liquid:
                    a.FillRect(cx - 5, cy - 7, 11, 18, KitchenArt.Out);
                    a.FillRect(cx - 4, cy - 6, 9, 16, food.Ramp[2]);
                    a.FillRect(cx - 4, cy - 6, 3, 16, food.Ramp[4]);
                    a.FillRect(cx - 4, cy, 9, 4, Sh(KitchenArt.Ceram, .8f, 0, 0));
                    a.FillRect(cx - 2, cy - 12, 5, 6, KitchenArt.Out);
                    a.FillRect(cx - 1, cy - 11, 3, 5, Sh(KitchenArt.GlassR, .6f, 0, 0));
                    a.FillRect(cx - 2, cy - 13, 5, 2, Hex("#7A2A30"));
                    break;
                case FoodForm.Powder:
                    a.Ellipse(cx, cy + 4, 10, 8, KitchenArt.Out);
                    a.Ellipse(cx, cy + 4, 9, 7, Sh(KitchenArt.Ceram, .62f, 0, 0));
                    a.Ellipse(cx, cy - 1, 9, 3.5f, KitchenArt.Out);
                    Blob(a, cx, cy - 2, 7.5f, 3.5f, food.Ramp, seed, false);
                    a.FillRect(cx - 8, cy + 5, 16, 1, Sh(KitchenArt.Blue, .6f, 0, 0));
                    break;
                case FoodForm.Leaf:
                    for (int i = 0; i < 3; i++)
                    {
                        float sx = cx - 7 + i * 6;
                        a.FillRect(sx - 1, cy - 10, 5, 22, KitchenArt.Out);
                        a.FillRect(sx, cy - 9, 3, 12, food.Ramp[3 + (i & 1)]);
                        a.FillRect(sx, cy + 3, 3, 8, Mix(food.Color, White, .65f));
                    }
                    break;
                case FoodForm.Noodle:
                    a.Ellipse(cx, cy + 2, 11, 8, KitchenArt.Out);
                    a.Ellipse(cx, cy + 2, 10, 7, food.Ramp[2]);
                    for (int i = 0; i < 5; i++)
                    for (int k = -9; k <= 9; k++)
                        a.FillRect(cx + k, cy - 3 + i * 2.2f + Mathf.Sin(k * .7f + i) * 1.2f, 1, 1, food.Ramp[4 + (i & 1) / 2]);
                    break;
                case FoodForm.Grain:
                    a.Ellipse(cx, cy + 5, 11, 6, KitchenArt.Out);
                    a.Ellipse(cx, cy + 5, 10, 5, Sh(KitchenArt.Ceram, .55f, 0, 0));
                    Blob(a, cx, cy - 1, 9, 6, food.Ramp, seed);
                    break;
                case FoodForm.Egg:
                    a.Blit(FriedRiceArt.Egg, cx - 9, cy - 12);
                    break;
                default:
                    Blob(a, cx, cy, 10, 8, food.Ramp, seed);
                    break;
            }
        }

        /// <summary>A mixing bowl seen from the front-top, centre at (cx, cy) on its rim; returns the contents ellipse.</summary>
        public static void MixingBowl(PixelCanvas a, float cx, float cy, out float rx, out float ry)
        {
            a.Ellipse(cx + 3, cy + 30, 62, 12, Rgba(0, 0, 0, .3f));
            a.Ellipse(cx, cy + 6, 69, 36, KitchenArt.Out);
            for (int y = Mathf.FloorToInt(cy - 30); y <= cy + 42; y++)
            for (int x = Mathf.FloorToInt(cx - 68); x <= cx + 68; x++)
            {
                float u = (x + .5f - cx) / 68, v = (y + .5f - cy - 6) / 35;
                if (u * u + v * v > 1 || y < cy)
                    continue;
                a.Blend(x, y, Sh(KitchenArt.Ceram, .72f - u * .3f - v * .2f, x, y));
            }

            a.Ellipse(cx, cy, 69, 23, KitchenArt.Out);
            a.Ellipse(cx, cy, 68, 22, Sh(KitchenArt.Ceram, .9f, 0, 0));
            a.Ellipse(cx, cy + 1, 62, 18, Sh(KitchenArt.Ceram, .38f, 0, 0));
            a.FillRect(cx - 60, cy + 16, 120, 1, Sh(KitchenArt.Blue, .55f, 0, 0));
            rx = 56;
            ry = 15;
        }

        /// <summary>A plate (or a deep bowl for soups) with room for food; the food sits at (cx, cy).</summary>
        public static void Dishware(PixelCanvas a, float cx, float cy, float scale, DishStyle style, Color32 broth, float fill)
        {
            float rx = 50 * scale, ry = 30 * scale;
            a.Ellipse(cx + 3 * scale, cy + 8 * scale, rx + 6, ry + 4, Rgba(0, 0, 0, .3f));
            if (style == DishStyle.Plate)
            {
                a.Ellipse(cx, cy, rx + 1, ry + 1, KitchenArt.Out);
                a.Ellipse(cx, cy, rx, ry, Sh(KitchenArt.Ceram, .85f, 0, 0));
                a.Ellipse(cx, cy + 1, rx * .74f, ry * .7f, Sh(KitchenArt.Ceram, .62f, 0, 0));
                a.Ellipse(cx - rx * .3f, cy - ry * .55f, rx * .22f, 1.5f, Rgba(255, 255, 255, .6f));
                return;
            }

            float br = rx * .82f, bh = ry * 1.4f;
            a.Ellipse(cx, cy + bh * .3f, br + 1, bh * .75f + 1, KitchenArt.Out);
            for (int y = Mathf.FloorToInt(cy); y <= cy + bh; y++)
            for (int x = Mathf.FloorToInt(cx - br); x <= cx + br; x++)
            {
                float u = (x + .5f - cx) / br, v = (y + .5f - cy - bh * .3f) / (bh * .75f);
                if (u * u + v * v > 1)
                    continue;
                bool band = Mathf.Abs(y - (cy + bh * .32f)) < 1;
                a.Blend(x, y, band ? Sh(KitchenArt.Blue, .6f - u * .2f, x, y) : Sh(KitchenArt.Ceram, .72f - u * .3f - v * .2f, x, y));
            }

            a.Ellipse(cx, cy, br + 1, ry * .62f + 1, KitchenArt.Out);
            a.Ellipse(cx, cy, br, ry * .62f, Sh(KitchenArt.Ceram, .92f, 0, 0));
            a.Ellipse(cx, cy + 1, br - 4, ry * .62f - 3, Sh(KitchenArt.Ceram, .35f, 0, 0));
            if (style == DishStyle.Soup && fill > 0)
            {
                Color32[] ramp = RampOf(broth);
                float sr = (br - 5) * Mathf.Sqrt(fill), sry = (ry * .62f - 4) * Mathf.Sqrt(fill);
                for (int y = Mathf.FloorToInt(cy + 1 - sry); y <= cy + 1 + sry; y++)
                for (int x = Mathf.FloorToInt(cx - sr); x <= cx + sr; x++)
                {
                    float u = (x + .5f - cx) / sr, v = (y + .5f - cy - 1) / sry, e = u * u + v * v;
                    if (e > 1)
                        continue;
                    float light = .6f - u * .1f - v * .15f + (Vn(x / 5f, y / 3f) - .5f) * .15f + (e > .5f && e < .66f && u < -.2f ? .2f : 0);
                    a.Blend(x, y, Sh(ramp, light, x, y));
                }
            }
        }

        /// <summary>The finished dish for the result screen and the plating step.</summary>
        public static void Dish(PixelCanvas a, float cx, float cy, float scale, RecipePlay play, int pieces)
        {
            Dishware(a, cx, cy, scale, play.Style, play.Broth, 1);
            Food[] foods = play.Main.ToArray();
            float rx = (play.Style == DishStyle.Plate ? 30 : 26) * scale, ry = (play.Style == DishStyle.Plate ? 16 : 10) * scale;
            if (play.Style == DishStyle.Plate)
            {
                PlateFood(a, cx, cy, scale, play, foods, pieces);
                return;
            }

            if (play.Style == DishStyle.Bowl)
                Blob(a, cx, cy - 1, rx, ry * .9f, foods[0].Form == FoodForm.Grain || foods[0].Form == FoodForm.Noodle
                    ? foods[0].Ramp : RampOf(Mix(foods[0].Color, play.Broth, .4f)), 3, false);
            Pieces(a, cx, cy - 2, rx * .9f, ry * .8f, pieces, foods, 11, 0, 3.4f * scale);
        }

        /// <summary>The food on a plate, by the dish's look; <paramref name="pieces"/> grows as the plating step adds portions.</summary>
        private static void PlateFood(PixelCanvas a, float cx, float cy, float s, RecipePlay play, Food[] foods, int pieces)
        {
            float rx = 30 * s, ry = 16 * s;
            Food[] toppings = System.Array.FindAll(foods, f => f.Form != FoodForm.Noodle);
            if (toppings.Length == 0)
                toppings = foods;
            switch (play.Look)
            {
                case DishLook.Pancake:
                {
                    Color32 crust = Cooked(foods[0].Color, .8f);
                    Blob(a, cx, cy, rx * 1.05f, ry * .95f, RampOf(crust), 5);
                    for (int i = 0; i < 40; i++)
                    {
                        float t = i / 40f * Mathf.PI * 2, r = .82f + Hash(i, 3) * .14f;
                        a.FillRect(Mathf.Round(cx + Mathf.Cos(t) * rx * 1.05f * r), Mathf.Round(cy + Mathf.Sin(t) * ry * .95f * r), 2, 1,
                            Cooked(foods[0].Color, 1.25f));
                    }

                    Food[] dots = foods.Length > 1 ? toppings : foods;
                    Pieces(a, cx, cy - 1, rx * .75f, ry * .6f, pieces, dots, 11, .6f, 2.4f * s);
                    break;
                }
                case DishLook.Noodles:
                {
                    Color32[] ramp = RampOf(play.NoodleColor);
                    float nx = rx * .95f, ny = ry * .95f;
                    Blob(a, cx, cy, nx, ny, ramp, 5);
                    for (int i = 0; i < 12; i++)
                    for (float k = -nx; k <= nx; k += .5f)
                    {
                        float y = cy - ny * .8f + i * ny * .14f + Mathf.Sin(k * .22f + i * 1.7f) * 1.6f;
                        float u = k / nx, v = (y - cy) / ny;
                        if (u * u + v * v < .82f)
                            a.FillRect(Mathf.Round(cx + k), Mathf.Round(y), 1, 1, ramp[(i & 1) == 0 ? 4 : 2]);
                    }

                    if (play.Sauced)
                        Blob(a, cx + 2, cy - 2, nx * .55f, ny * .5f, RampOf(play.Broth), 7);
                    Pieces(a, cx + 1, cy - 3, nx * .45f, ny * .38f, Mathf.Max(3, pieces / 2), toppings, 11, .45f, 3.2f * s);
                    break;
                }
                case DishLook.Pudding:
                    Pudding(a, cx, cy, s);
                    break;
                case DishLook.Tiramisu:
                    Tiramisu(a, cx, cy, s);
                    break;
                case DishLook.Scoop:
                {
                    Color32[] ramp = RampOf(Mix(foods[0].Color, White, .35f));
                    Blob(a, cx - 9 * s, cy - 2 * s, 12 * s, 9 * s, ramp, 5);
                    Blob(a, cx + 9 * s, cy - 1 * s, 12 * s, 9 * s, ramp, 6);
                    Blob(a, cx, cy - 10 * s, 12 * s, 9 * s, ramp, 7);
                    Blob(a, cx + 4 * s, cy - 19 * s, 3 * s, 1.6f * s, RampOf(Hex("#5f9a4e")), 8);
                    break;
                }
                default:
                {
                    // A heap: a low bed, then smaller layers piled towards the middle and the back.
                    bool fried = play.Look == DishLook.Fried;
                    float done = fried ? 1 : .45f, size = (fried ? 4.6f : 3.6f) * s;
                    if (!fried)
                        Blob(a, cx, cy + 1, rx * .82f, ry * .7f, RampOf(Cooked(foods[0].Color, .3f)), 5);
                    Pieces(a, cx, cy + 1, rx * .85f, ry * .7f, pieces, foods, 11, done, size);
                    Pieces(a, cx, cy - ry * .35f, rx * .55f, ry * .42f, Mathf.Max(2, pieces * 2 / 3), foods, 23, done, size * 1.05f);
                    Pieces(a, cx, cy - ry * .7f, rx * .25f, ry * .22f, Mathf.Max(2, pieces / 4), foods, 37, done, size * 1.05f);
                    break;
                }
            }
        }

        private static void Pudding(PixelCanvas a, float cx, float cy, float s)
        {
            Color32[] custard = RampOf(Hex("#efc35a")), caramel = RampOf(Hex("#8a4416"));
            float bottom = cy + 6 * s, top = cy - 20 * s, wb = 22 * s, wt = 15 * s;
            a.Ellipse(cx, cy + 6 * s, 30 * s, 9 * s, caramel[2]);
            for (int y = Mathf.FloorToInt(top); y <= bottom; y++)
            {
                float t = (y - top) / (bottom - top), w = Lerp(wt, wb, t);
                for (int x = Mathf.FloorToInt(cx - w - 1); x <= cx + w + 1; x++)
                {
                    float u = (x + .5f - cx) / w;
                    a.Blend(x, y, Mathf.Abs(u) > 1 ? KitchenArt.Out : Sh(t < .2f ? caramel : custard, .78f - u * .3f - t * .1f, x, y));
                }
            }

            a.Ellipse(cx, bottom, wb + 1, 3 * s + 1, KitchenArt.Out);
            a.Ellipse(cx, bottom - 1, wb, 3 * s, custard[2]);
            a.Ellipse(cx, top, wt + 1, 3.5f * s + 1, KitchenArt.Out);
            a.Ellipse(cx, top, wt, 3.5f * s, caramel[3]);
            a.Ellipse(cx - wt * .4f, top - 1, wt * .3f, 1, caramel[5]);
        }

        private static void Tiramisu(PixelCanvas a, float cx, float cy, float s)
        {
            Color32[] cream = RampOf(Hex("#f3e6c8")), sponge = RampOf(Hex("#a87440")), cocoa = RampOf(Hex("#5a3520"));
            float w = 24 * s, front = cy + 8 * s, top = cy - 10 * s, depth = 7 * s;
            a.FillRect(cx - w - 1, top - depth - 1, w * 2 + 2, front - top + depth + 2, KitchenArt.Out);
            for (int y = Mathf.FloorToInt(top); y < front; y++)
            {
                float t = (y - top) / (front - top);
                Color32[] layer = t < .12f ? cocoa : (int)(t * 4) % 2 == 0 ? cream : sponge;
                for (int x = Mathf.FloorToInt(cx - w); x < cx + w; x++)
                    a.Blend(x, y, Sh(layer, .72f - (x - cx) / w * .15f, x, y));
            }

            for (int y = Mathf.FloorToInt(top - depth); y < top; y++)
            for (int x = Mathf.FloorToInt(cx - w); x < cx + w; x++)
                a.Blend(x, y, Sh(cocoa, .62f + (Hash(x, y) - .5f) * .35f, x, y));
        }

        /// <summary>A wall clock: the long hand goes round once per real hour of the wait being skipped.</summary>
        public static void Clock(PixelCanvas a, float cx, float cy, float r, float minutes, bool cold)
        {
            a.Ellipse(cx, cy, r + 2, r + 2, KitchenArt.Out);
            a.Ellipse(cx, cy, r + 1, r + 1, cold ? Hex("#6f8bd0") : Hex("#a3623a"));
            a.Ellipse(cx, cy, r - 1, r - 1, Hex("#fbf5ec"));
            for (int i = 0; i < 12; i++)
            {
                float t = i / 12f * Mathf.PI * 2;
                a.FillRect(Mathf.Round(cx + Mathf.Sin(t) * (r - 3)), Mathf.Round(cy - Mathf.Cos(t) * (r - 3)), 1, 1, KitchenArt.Out);
            }

            Hand(a, cx, cy, minutes / 60f * Mathf.PI * 2, r - 4, KitchenArt.Out);
            Hand(a, cx, cy, minutes / 720f * Mathf.PI * 2, r * .55f, Hex("#7A2A30"));
            a.FillRect(cx - 1, cy - 1, 2, 2, KitchenArt.Out);
        }

        private static void Hand(PixelCanvas a, float cx, float cy, float angle, float length, Color32 color)
        {
            for (float i = 0; i < length; i += .5f)
                a.FillRect(Mathf.Round(cx + Mathf.Sin(angle) * i), Mathf.Round(cy - Mathf.Cos(angle) * i), 1, 1, color);
        }

        /// <summary>Dotted ring where something should be dropped.</summary>
        public static void Target(PixelCanvas a, float cx, float cy, float rx, float ry, float time, bool lit)
        {
            for (int i = 0; i < 24; i++)
            {
                if (((i + Mathf.FloorToInt(time * 6)) & 1) == 0)
                    continue;
                float t = i / 24f * Mathf.PI * 2;
                a.FillRect(Mathf.Round(cx + Mathf.Cos(t) * rx), Mathf.Round(cy + Mathf.Sin(t) * ry), 2, 1,
                    lit ? Hex("#a8dcb0") : Hex("#FFC05A"));
            }
        }
    }
}
