using System;
using UnityEngine;
using static FantasyClinaryArk.Px;

namespace FantasyClinaryArk
{
    /// <summary>
    /// One A14 볼로네제 파스타 (하츠 레시피). The source gives a jarred 볼로네제 소스, pasta boiled ahead (미리 삶아둬야함),
    /// 데친 브로콜리, 올리브, 그라나 빠다노, 후추, 파슬리, and the order: sauce 5큰술 into the frying pan, 면수 3큰술 with the
    /// broccoli and olives, the pasta (약 160g) once the sauce comes up to the boil, 1~2 minutes stirred, onto the plate
    /// once the liquid has reduced, the cheese grated over and melted with a torch, parsley and pepper to finish.
    /// Decided here: 삶은 면 160g = 마른 스파게티 70g, 포장 9분보다 2분 짧게 7분(6분 30초~7분 30초) 삶기, 붙지 않게 2~3번
    /// 젓기, 면수 3~5큰술 떠 두기, 브로콜리 4송이, 블랙올리브 5알(슬라이스), 중불 = 4칸 중 2칸, 끓어오르기 1분~1분 20초,
    /// 집게로 2번(80g씩), 섞기 6~10번, 치즈 6~10번 갈기, 토치 3~5초, 파슬리 2~3꼬집, 후추 2~4번.
    /// </summary>
    internal sealed class BlState
    {
        public float Pasta = 1, Loosen = 2, BoilMin = 7, Reserve = 4, Drained = 1;
        public float Sauce = 5, Water = 3, Broc = 4, Olive = 5;
        public float Fire = 2, HeatMin = 1.1f, InPan = 2;
        public float Mix = 8, CookMin = 1.5f;
        public float Plated = 1, Grate = 8;
        public float Torch = 4, Parsley = 2, Pepper = 3;
        public Action Changed;

        private static float C01(float v) => Mathf.Clamp01(v);

        /// <summary>How far the dry spaghetti has cooked: 1 at the 7 minutes decided for it.</summary>
        public float Soft => C01(BoilMin / 7f);

        /// <summary>The liquid in the pan (ml): 15ml a spoon, boiled off on the fire, drunk up by the pasta.</summary>
        public float Liquid
        {
            get
            {
                float fireK = Fire >= 3 ? 1.5f : Fire >= 2 ? 1 : Fire >= 1 ? .55f : 0;
                return Mathf.Max(0, Sauce * 15 + Water * 15 - HeatMin * 8 * fireK - CookMin * 22 * fireK - (InPan > 0 ? 8 * InPan / 2 : 0));
            }
        }

        /// <summary>0 loose and wet … 1 reduced to a sauce that clings (and past it, catching on the pan).</summary>
        public float Reduce => Sauce + Water <= 0 ? 0 : C01((Sauce * 15 + Water * 15 - Liquid) / 70f);

        /// <summary>How well the pasta has taken the sauce.</summary>
        public float Coat => InPan > 0 ? C01(Mix / 6f) * .7f + C01(CookMin / 1.2f) * .3f : 0;

        public float Melt => C01(Torch / 3.5f);
        public float Char => C01((Torch - 5) / 3f);

        public static string LiquidOf(float ml) => ml > 85 ? "국물이 흥건해요" : ml >= 45 ? "자작하게 졸았어요" : ml >= 25 ? "바닥이 보이기 시작해요" : "팬에 눌어붙어요";

        public void Reset()
        {
            Pasta = Loosen = BoilMin = Reserve = Drained = Sauce = Water = Broc = Olive = 0;
            Fire = HeatMin = InPan = Mix = CookMin = Plated = Grate = Torch = Parsley = Pepper = 0;
            Changed?.Invoke();
        }

        /// <summary>The result card's one line: the few amounts that make this dish. It has to fit the card (the sim measures it).</summary>
        public string Summary() =>
            $"삶기 {RmState.Mmss(BoilMin)} · 졸임 {RmState.Mmss(CookMin)} · 치즈 {Grate:0}번 · 토치 {Torch:0}초";
    }

    internal static class Bolognese
    {
        public static PotatoKitchen.CustomCourse Course(Recipe recipe)
        {
            var s = new BlState();
            var course = new PotatoKitchen.CustomCourse
            {
                Dish = "볼로네제 파스타",
                Stage = recipe.Id,
                FinishLabel = "완성된 볼로네제 보기",
                GoodLine = "고기 소스가 면에 착 감겼어. 토치로 녹인 치즈가 고소하고 브로콜리가 산뜻해!",
                BadLine = "음… 면이 퍼졌거나 소스가 흥건해. 끓어오르면 면, 1~2분 섞어 자작하게!",
            };
            s.Changed = () => course.Measure = s.Summary();
            course.Reset = s.Reset;
            course.DrawResult = (art, k) =>
            {
                BlGame.Served(art, s, 96, 90, k.Time);
                k.Parts.Draw(art);
            };
            course.Steps = new[]
            {
                new PotatoKitchen.StepDef
                {
                    Name = "파스타 면 미리 삶기", Time = 55, Stove = true, Demo = PotatoKitchen.Demo.Tap,
                    Make = k => new BlBoilGame(k, s),
                    Desc = "끓는 물에 마른 스파게티 70g(삶으면 약 160g)을 넣고 붙지 않게 2~3번 저어요. 팬에서 1~2분 더 익히니까 포장의 9분보다 짧은 7분(6분 30초~7분 30초)에 누르고, 면수를 3~5큰술 떠 둔 뒤 건져요.",
                    Hint = "면 1 → 2~3번 젓기 → 7분에 누르기 → 면수 3~5", Clue = "원문 재료 · 파스타 면(미리 삶아둬야함)"
                },
                new PotatoKitchen.StepDef
                {
                    Name = "팬에 소스 · 면수 · 채소 담기", Time = 55, Demo = PotatoKitchen.Demo.Tap,
                    Make = k => new BlSauceGame(k, s),
                    Desc = "후라이팬에 볼로네제 소스 5큰술, 면수 3큰술을 넣어요. 데친 브로콜리 4송이와 슬라이스한 블랙올리브 5알도 함께 넣어요.",
                    Hint = "소스 5 → 면수 3 → 브로콜리 4 → 올리브 5", Clue = "원문 1~2 · 소스 5큰술, 면수 3큰술과 브로콜리 · 올리브"
                },
                new PotatoKitchen.StepDef
                {
                    Name = "끓어오르면 면 넣기", Time = 45, Stove = true, Demo = PotatoKitchen.Demo.Tap,
                    Make = k => new BlHeatGame(k, s),
                    Desc = "불을 중불(2칸)로 켜요. 소스가 가장자리부터 보글보글 끓어오르면(1분~1분 20초) 눌러요. 건져 둔 면을 집게로 2번(80g씩, 약 160g) 넣어요.",
                    Hint = "불 2칸 → 끓어오르면 누르기 → 면 2번", Clue = "원문 3 · 소스가 끓어오르면 파스타면 약 160g"
                },
                new PotatoKitchen.StepDef
                {
                    Name = "1~2분 섞으며 졸이기", Time = 45, Stove = true, Demo = PotatoKitchen.Demo.Tap,
                    Make = k => new BlTossGame(k, s),
                    Desc = "집게로 면과 소스를 6~10번 뒤적여 섞어요. 계속 익히다가 국물이 자작하게 졸면(1~2분) 눌러요.",
                    Hint = "6~10번 섞기 → 1~2분에 누르기", Clue = "원문 4~5 · 1~2분 섞어가며 익히고, 국물이 쫄아들면"
                },
                new PotatoKitchen.StepDef
                {
                    Name = "접시에 담고 치즈 갈기", Time = 45, Demo = PotatoKitchen.Demo.Tap,
                    Make = k => new BlPlateGame(k, s),
                    Desc = "집게로 면을 돌돌 말아 접시에 높이 담아요. 그라나 빠다노 치즈를 강판에 6~10번 갈아 면 위에 소복이 올려요.",
                    Hint = "담기 → 치즈 6~10번 갈기", Clue = "원문 5~6 · 플레이팅하고 치즈를 갈아 토핑"
                },
                new PotatoKitchen.StepDef
                {
                    Name = "토치로 치즈 녹이기", Time = 30, Demo = PotatoKitchen.Demo.Hold,
                    Make = k => new BlFinishGame(k, s),
                    Desc = "누르고 있는 동안 토치 불꽃이 치즈 위를 오가요. 3~5초면 치즈가 녹아 윤기가 나고 군데군데 노릇해져요. 그때 떼요. 오래 대면 타요.",
                    Hint = "누르고 3~5초 → 떼기", Clue = "원문 6 · 토치를 이용해서 녹여준다"
                },
                new PotatoKitchen.StepDef
                {
                    Name = "파슬리 · 후추 뿌리기", Time = 35, Demo = PotatoKitchen.Demo.Tap,
                    Make = k => new BlSeasonGame(k, s),
                    Desc = "파슬리를 2~3꼬집 뿌리고, 후추를 2~4번 갈아 마무리해요.",
                    Hint = "파슬리 2~3 → 후추 2~4", Clue = "원문 7 · 파슬리와 후추를 취향껏"
                }
            };
            course.Measure = s.Summary();
            return course;
        }
    }

    // ====================================================================== art
    /// <summary>
    /// A14 볼로네제: a deep red-brown meat sauce full of mince granules with an orange oil sheen, cloudy 면수 that pales it
    /// until it is stirred in and boils down, bright blanched broccoli florets, black olive rings, spaghetti that goes from
    /// pale to coated red-brown, a wedge of 그라나 빠다노 grated on a rasp into snowy flakes, a kitchen torch melting them
    /// glossy with a few toasted spots, green parsley and black pepper.
    /// </summary>
    internal static class BlArt
    {
        private static readonly Color32 Out = KitchenArt.Out;
        public static readonly Color32 SauceC = Hex("#8e2c18"), MeatC = Hex("#4e2214"), TomatoC = Hex("#c8482a"), OilC = Hex("#e8882a"),
            WaterTint = Hex("#d8c8a8"), BrocC = Hex("#2f7a32"), StemC = Hex("#b8d88a"), OliveC = Hex("#2a2024"), CheeseC = Hex("#f4e6b4"),
            RindC = Hex("#c89a4a"), ParsleyC = Hex("#3e8a2a"), PepperC = Hex("#2e2622"), MeltC = Hex("#f2d27a");

        private static Color32 Shade(Color32 c, float l, int x, int y) => DongpoArt.Shade(c, l, x, y);
        private static float C01(float v) => Mathf.Clamp01(v);

        /// <summary>The sauce: loosened and paled by the 면수, darkening as it boils down.</summary>
        public static Color32 SauceColor(BlState s)
        {
            float share = s.Water / Mathf.Max(.1f, s.Sauce + s.Water);
            Color32 c = Mix(SauceC, Hex("#b8583a"), share * .5f * (1 - s.Reduce));
            return Mix(c, Hex("#5a1a0e"), s.Reduce * .25f);
        }

        public static Color32 NoodleColor(float coat, BlState s) => Mix(NpArt.CookedC, Mix(SauceColor(s), Hex("#c0603a"), .35f), C01(coat) * .85f);

        /// <summary>
        /// A pool of meat sauce: wobbly edge, mince granules (dark) and tomato bits (bright), an orange sheen of fat;
        /// <paramref name="seed"/> shifts the granules as it is stirred.
        /// </summary>
        public static void Pool(PixelCanvas a, float cx, float cy, float rx, float ry, Color32 sauce, float reduce, float time, int seed, float alpha = 1)
        {
            for (int y = Mathf.FloorToInt(cy - ry - 1); y <= cy + ry + 1; y++)
            for (int x = Mathf.FloorToInt(cx - rx - 1); x <= cx + rx + 1; x++)
            {
                float e = Sq((x + .5f - cx) / rx) + Sq((y + .5f - cy) / ry) + (Vn(x / 3f + seed, y / 2f) - .5f) * .25f;
                if (e > 1)
                    continue;
                Color32 c = sauce;
                float g = Hash(x * 7 + seed * 3, y * 3);
                if (g < .2f)
                    c = Mix(c, MeatC, .75f);
                else if (g > .9f)
                    c = Mix(c, TomatoC, .55f);
                float light = .64f - (y - cy) / ry * .14f + (e > .8f ? -.12f : 0);
                if (Vn(x / 2.5f + 11, y / 1.8f + time * .2f) > .8f - reduce * .08f)
                {
                    c = Mix(c, OilC, .45f);
                    light += .12f;
                }

                a.Blend(x, y, ScenarioThirdArt.Grain(a, Shade(c, light, x, y), "A14", "07_sauce_texture", (x - cx + rx) / (rx * 2), (y - cy + ry) / (ry * 2)), alpha);
            }
        }

        /// <summary>One blanched broccoli floret: a pale stalk under a bumpy bright-green crown, tinted by the sauce.</summary>
        public static void Broc(PixelCanvas a, float x, float y, float k, float sauce, int seed, Color32 sauceCol)
        {
            if (ScenarioThirdArt.Broccoli(a, x, y, k, sauce, sauceCol)) return;
            int sx = Mathf.RoundToInt(x), sy = Mathf.RoundToInt(y);
            int sl = Mathf.RoundToInt(4 * k);
            a.FillRect(sx - 2, sy - 1, 4, sl + 2, Out);
            a.FillRect(sx - 1, sy - 1, 2, sl + 1, Shade(Mix(StemC, sauceCol, sauce * .3f), .85f, sx, sy));
            float r = 2.4f * k;
            Vector2 c0 = new Vector2(x - 2.8f * k, y - 1.2f * k), c1 = new Vector2(x, y - 2.8f * k), c2 = new Vector2(x + 2.8f * k, y - 1.2f * k),
                c3 = new Vector2(x - 1.3f * k, y + .2f * k), c4 = new Vector2(x + 1.3f * k, y + .2f * k);
            Color32 green = Mix(BrocC, sauceCol, sauce * .35f);
            for (int py = Mathf.FloorToInt(y - 6 * k - 2); py <= y + 3 * k + 2; py++)
            for (int px = Mathf.FloorToInt(x - 6 * k - 2); px <= x + 6 * k + 2; px++)
            {
                Vector2 p = new Vector2(px + .5f, py + .5f);
                float d = Mathf.Min(Mathf.Min(Vector2.Distance(p, c0), Vector2.Distance(p, c1)), Mathf.Min(Mathf.Min(Vector2.Distance(p, c2), Vector2.Distance(p, c3)), Vector2.Distance(p, c4)));
                if (d > r + 1)
                    continue;
                if (d > r)
                {
                    a.Blend(px, py, Out, .9f);
                    continue;
                }

                float n = Hash(px * 3 + seed, py * 5);
                float light = .8f - (py - (y - 5 * k)) / (8 * k) * .22f + (n > .72f ? .14f : n < .2f ? -.16f : 0);
                a.Blend(px, py, Shade(green, light, px, py));
            }
        }

        /// <summary>A slice of black olive: a near-black ring round its hole, a soft shine on the top edge.</summary>
        public static void Olive(PixelCanvas a, float x, float y, int seed, float k = 1)
        {
            if (ScenarioThirdArt.Olive(a, x, y, k)) return;
            float r = 2.6f * k, hole = 1.05f * k;
            for (int py = Mathf.FloorToInt(y - r - 1); py <= y + r + 1; py++)
            for (int px = Mathf.FloorToInt(x - r - 1); px <= x + r + 1; px++)
            {
                float d = Mathf.Sqrt(Sq(px + .5f - x) + Sq((py + .5f - y) / .8f));
                if (d > r + .9f || d < hole)
                    continue;
                if (d > r)
                {
                    a.Blend(px, py, Out, .85f);
                    continue;
                }

                float light = .55f + (py < y - r * .3f && px < x + r * .4f ? .3f : 0) + (d < hole + .9f ? -.12f : 0);
                a.Blend(px, py, Shade(OliveC, light, px, py));
            }
        }

        /// <summary>A glass jar of 볼로네제 sauce: gold screw lid, a plain cream paper band (no printing), the sauce to <paramref name="level"/>.</summary>
        public static void Jar(PixelCanvas a, float cx, float by, float level)
        {
            int w = 22, h = 28, x0 = Mathf.RoundToInt(cx - w / 2f), y0 = Mathf.RoundToInt(by - h);
            a.FillRect(x0 - 1, y0 - 1, w + 2, h + 2, Out);
            int fillTop = y0 + 7 + Mathf.RoundToInt((h - 8) * (1 - C01(level)));
            for (int j = 0; j < h; j++)
            for (int i = 0; i < w; i++)
            {
                int x = x0 + i, y = y0 + j;
                float side = (i - w / 2f) / (w / 2f);
                Color32 c;
                float light;
                if (j < 5)
                {
                    if (i < 1 || i > w - 2)
                        continue;
                    c = Hex("#d8a838");
                    light = .85f - side * .2f + (j % 2 == 0 ? .06f : -.06f);
                }
                else if (j < 7)
                {
                    c = Hex("#c8d4d4");
                    light = .5f;
                }
                else if (j >= 13 && j < 21)
                {
                    c = j == 13 || j == 20 ? Hex("#b8442a") : Hex("#f2e8d0");
                    light = .88f - side * .18f;
                }
                else if (y >= fillTop)
                {
                    c = Hash(x * 5, y * 3) < .25f ? MeatC : SauceC;
                    light = .62f - side * .2f + (i == 2 ? .22f : 0);
                }
                else
                {
                    c = Hex("#c8dcdc");
                    light = .7f - side * .2f + (i == 2 ? .2f : 0);
                }

                a.Blend(x, y, Shade(c, light, x, y));
            }
        }

        /// <summary>Stainless tongs from the hinge at (hx, hy) to the tips at (tx, ty), the arms <paramref name="open"/> pixels apart at the tips.</summary>
        public static void Tongs(PixelCanvas a, float hx, float hy, float tx, float ty, float open)
        {
            for (int arm = -1; arm <= 1; arm += 2)
            {
                float len = Vector2.Distance(new Vector2(hx, hy), new Vector2(tx, ty));
                Vector2 dir = new Vector2(tx - hx, ty - hy) / Mathf.Max(1, len), n = new Vector2(-dir.y, dir.x);
                for (int pass = 0; pass < 2; pass++)
                for (float t = 0; t <= len; t += .5f)
                {
                    float f = t / len;
                    Vector2 p = new Vector2(hx, hy) + dir * t + n * arm * (1 + open * .5f * f * f);
                    int px = Mathf.RoundToInt(p.x), py = Mathf.RoundToInt(p.y);
                    if (pass == 0)
                        a.FillRect(px - 1, py - 1, 3, 3, Out);
                    else
                        a.FillRect(px, py, 1, 1, Sh(KitchenArt.Steel, .85f - f * .2f + arm * .06f, px, py));
                }
            }
        }

        /// <summary>A wedge of 그라나 빠다노: granular pale-gold paste, the hard rind along its back; <paramref name="size"/> shrinks as it is grated.</summary>
        public static void Wedge(PixelCanvas a, float cx, float cy, float size)
        {
            float w = 34 * (.4f + .6f * C01(size)), h = 20;
            float x0 = cx - 17, x1 = x0 + w;
            for (int y = Mathf.FloorToInt(cy - h / 2 - 1); y <= cy + h / 2 + 1; y++)
            for (int x = Mathf.FloorToInt(x0 - 1); x <= x1 + 1; x++)
            {
                float f = (x + .5f - x0) / (34f);
                float top = cy - h / 2 + (1 - C01(f * 34 / w)) * h * .55f;
                bool inside = x + .5f >= x0 && x + .5f <= x1 && y + .5f >= top && y + .5f <= cy + h / 2;
                bool near = x + 1.5f >= x0 && x - .5f <= x1 && y + 1.5f >= top && y - .5f <= cy + h / 2;
                if (!inside)
                {
                    if (near)
                        a.Blend(x, y, Out);
                    continue;
                }

                bool rind = x > x1 - 3 || y > cy + h / 2 - 2;
                bool face = y < top + 4;
                Color32 c = rind ? RindC : Hash(x * 3, y * 7) < .18f ? Hex("#e2c886") : CheeseC;
                float light = rind ? .7f : face ? .95f : .78f - (y - cy) / h * .1f;
                a.Blend(x, y, ScenarioThirdArt.Grain(a, Shade(c, light, x, y), "A14", "03_cheese_wedge", (x - x0) / 34f, (y - cy + h / 2) / h));
            }
        }

        /// <summary>A long rasp grater with a black handle, lying at <paramref name="ang"/> from (x, y).</summary>
        public static void Rasp(PixelCanvas a, float x, float y, float ang)
        {
            Vector2 dir = new Vector2(Mathf.Cos(ang), Mathf.Sin(ang)), n = new Vector2(-dir.y, dir.x);
            for (int pass = 0; pass < 2; pass++)
            for (float t = 0; t < 44; t += .5f)
            for (float w = -2.5f; w <= 2.5f; w += .5f)
            {
                bool handle = t > 30;
                if (handle && Mathf.Abs(w) > 2)
                    continue;
                Vector2 p = new Vector2(x, y) + dir * t + n * w;
                int px = Mathf.RoundToInt(p.x), py = Mathf.RoundToInt(p.y);
                if (pass == 0)
                {
                    a.FillRect(px - 1, py - 1, 3, 3, Out);
                    continue;
                }

                Color32 c = handle ? Hex("#26262c") : (Mathf.RoundToInt(t) % 3 == 0 && Mathf.Abs(w) < 1.6f ? KitchenArt.Steel[1] : KitchenArt.Steel[4]);
                a.FillRect(px, py, 1, 1, c);
            }
        }

        /// <summary>A small blowtorch: orange gas can, black head, a nozzle angled down-left; <paramref name="flame"/> lights a blue cone.</summary>
        public static void Torch(PixelCanvas a, float x, float y, bool flame, float time)
        {
            int bx = Mathf.RoundToInt(x), by = Mathf.RoundToInt(y);
            a.FillRect(bx - 1, by + 7, 12, 22, Out);
            for (int j = 0; j < 20; j++)
            for (int i = 0; i < 10; i++)
                a.Blend(bx + i, by + 8 + j, Shade(Hex("#d85a24"), .85f - i * .04f + (i == 1 ? .15f : 0) - (j > 12 && j < 15 ? .15f : 0), bx + i, by + 8 + j));
            a.FillRect(bx - 1, by - 1, 12, 9, Out);
            a.FillRect(bx, by, 10, 7, Hex("#2a2a30"));
            a.FillRect(bx + 1, by + 1, 8, 1, Hex("#4a4a54"));
            // The nozzle.
            for (int i = 0; i < 9; i++)
            {
                a.FillRect(bx - 1 - i, by + 1 + i / 2, 3, 4, Out);
                a.FillRect(bx - i, by + 2 + i / 2, 2, 2, KitchenArt.Steel[3]);
            }

            if (!flame)
                return;
            float fx = bx - 10, fy = by + 7;
            for (int i = 0; i < 14; i++)
            {
                float f = i / 14f, wob = Mathf.Sin(time * 40 + i) * .5f;
                float half = 2.6f * (1 - f) + .5f;
                for (float w = -half; w <= half; w += .5f)
                {
                    int px = Mathf.RoundToInt(fx - i * .9f + w * .5f + wob), py = Mathf.RoundToInt(fy + i * .55f + w);
                    bool core = Mathf.Abs(w) < half * .45f && f < .6f;
                    a.Blend(px, py, core ? Hex("#e8f4ff") : Hex("#4a7ae8"), core ? .95f : .75f - f * .4f);
                }
            }
        }

        /// <summary>
        /// Grated cheese on top of the pasta: snowy flakes that melt (<paramref name="melt"/>) into glossy gold patches and
        /// brown in spots under the torch (<paramref name="toast"/>).
        /// </summary>
        public static void Cheese(PixelCanvas a, float cx, float cy, float rx, float ry, float grate, float melt, float toast, int seed)
        {
            int n = Mathf.RoundToInt(grate * 9);
            for (int i = 0; i < n; i++)
            {
                float ang = Hash(i, 81 + seed) * 6.28f, d = Mathf.Sqrt(Hash(83 + seed, i)) * (.5f + .5f * C01(grate / 8f));
                float x = cx + Mathf.Cos(ang) * d * rx, y = cy + Mathf.Sin(ang) * d * ry - (1 - d) * 3;
                if (ScenarioThirdArt.Cheese(a, x, y, melt, toast, i)) continue;
                if (melt < .5f)
                {
                    Color32 c = Hash(i, 85) < .3f ? Hex("#fffaf0") : CheeseC;
                    a.FillRect(Mathf.Round(x), Mathf.Round(y) + 1, 2, 1, Rgba(120, 60, 20, .35f));
                    a.FillRect(Mathf.Round(x), Mathf.Round(y), 2, 1, c);
                    if (Hash(87, i) < .4f)
                        a.FillRect(Mathf.Round(x) + 1, Mathf.Round(y) - 1, 1, 1, c);
                }
                else
                {
                    float r = 1.6f + melt * 1.4f;
                    Color32 c = Mix(Mix(CheeseC, MeltC, melt * .7f), Hex("#a8642a"), Hash(i, 89) < .35f ? toast * .8f + melt * .15f : toast * .3f);
                    a.Ellipse(x, y + .5f, r + .4f, r * .55f + .4f, Rgba(140, 70, 20, .3f));
                    a.Ellipse(x, y, r, r * .55f, c);
                    if (Hash(91, i) < .45f)
                        a.FillRect(Mathf.Round(x - r * .4f), Mathf.Round(y - r * .2f), 1, 1, Hex("#fff8e0"));
                }
            }
        }

        /// <summary>Dried parsley and cracked pepper scattered over the top.</summary>
        public static void Finish(PixelCanvas a, float cx, float cy, float rx, float ry, float parsley, float pepper, int seed)
        {
            for (int i = 0; i < parsley * 9; i++)
            {
                float ang = Hash(i, 93 + seed) * 6.28f, d = Mathf.Sqrt(Hash(95, i + seed)) * .95f;
                int x = Mathf.RoundToInt(cx + Mathf.Cos(ang) * d * rx), y = Mathf.RoundToInt(cy + Mathf.Sin(ang) * d * ry);
                a.Blend(x, y, Hash(i, 97) < .5f ? ParsleyC : Hex("#5aa83a"));
            }

            for (int i = 0; i < pepper * 6; i++)
            {
                float ang = Hash(i, 99 + seed) * 6.28f, d = Mathf.Sqrt(Hash(101, i)) * .95f;
                a.Blend(Mathf.RoundToInt(cx + Mathf.Cos(ang) * d * rx), Mathf.RoundToInt(cy + Mathf.Sin(ang) * d * ry), PepperC);
            }
        }

        /// <summary>Everything in the frying pan (inside the rim <paramref name="rx"/> × <paramref name="ry"/>).</summary>
        public static void PanFill(PixelCanvas a, float cx, float cy, float rx, float ry, BlState s, float bubble, float time, float stir)
        {
            float vol = s.Sauce * 15 + s.Water * 15;
            if (vol <= 0 && s.Broc <= 0 && s.Olive <= 0)
                return;
            Color32 sauce = SauceColor(s);
            int seed = Mathf.RoundToInt(stir * 2);
            float liquid = s.Liquid;
            float spread = C01(liquid / 110f);
            float prx = rx * (.3f + .55f * Mathf.Sqrt(spread)), pry = ry * (.3f + .55f * Mathf.Sqrt(spread));
            if (vol > 0)
            {
                // A dark ring where the sauce has boiled down and caught on the pan.
                if (s.Reduce > .45f)
                    a.Ellipse(cx, cy, prx + 3, pry + 2, Rgba(70, 20, 10, .5f * C01((s.Reduce - .45f) * 2)));
                Pool(a, cx, cy, prx, pry, sauce, s.Reduce, time, seed);
                // The 면수 sits as a paler cloudy pool until it boils and is stirred in.
                float mixIn = C01(s.HeatMin / .8f + s.Mix / 3f);
                if (s.Water > 0 && mixIn < 1)
                {
                    float wr = Mathf.Sqrt(s.Water / 3f);
                    for (int y = Mathf.FloorToInt(cy - pry * .5f * wr); y <= cy + pry * .5f * wr; y++)
                    for (int x = Mathf.FloorToInt(cx + rx * .12f - prx * .4f * wr); x <= cx + rx * .12f + prx * .4f * wr; x++)
                    {
                        float e = Sq((x + .5f - cx - rx * .12f) / (prx * .4f * wr)) + Sq((y + .5f - cy) / (pry * .5f * wr)) + (Vn(x / 2f, y / 2f) - .5f) * .4f;
                        if (e < 1)
                            a.Blend(x, y, Mix(sauce, WaterTint, .65f), (1 - mixIn) * .75f);
                    }
                }

                if (bubble > 0)
                    GangDoenjangArt.Bubbles(a, cx, cy, prx * .72f, pry * .68f, bubble, s.Reduce, sauce, time);
            }

            float coat = s.Coat;
            // Broccoli and olives: in the sauce, then caught among the pasta once it is in.
            void Veg(bool top)
            {
                for (int i = 0; i < Mathf.Min(6, s.Broc); i++)
                {
                    if (s.InPan > 0 && (i % 2 == 0) != top)
                        continue;
                    float ang = i * 1.57f + .6f + stir * .4f, d = .45f + Hash(i, 7) * .3f;
                    Broc(a, cx + Mathf.Cos(ang) * rx * d, cy + Mathf.Sin(ang) * ry * d, 1.15f, s.InPan > 0 ? coat : s.HeatMin > 0 ? .3f : 0, i, sauce);
                }

                for (int i = 0; i < Mathf.Min(8, s.Olive) * 2; i++)
                {
                    if (s.InPan > 0 && (i % 2 == 0) != top)
                        continue;
                    float ang = i * 1.1f + 2.1f + stir * .5f, d = .25f + Hash(11, i) * .55f;
                    Olive(a, cx + Mathf.Cos(ang) * rx * d, cy + Mathf.Sin(ang) * ry * d, i);
                }
            }

            Veg(false);
            if (s.InPan > 0)
            {
                float f = C01(s.InPan / 2f);
                NpArt.Tangle(a, cx - 2, cy, rx * (.5f + .3f * f), ry * (.5f + .3f * f), NoodleColor(coat, s), Mathf.RoundToInt(18 * s.InPan), 3 + seed, coat * .7f, 3);
                // Sauce clinging between the strands once it is tossed through.
                for (int i = 0; i < 40 * coat; i++)
                {
                    float ang = Hash(i, 61 + seed) * 6.28f, d = Mathf.Sqrt(Hash(63, i + seed)) * .8f;
                    int x = Mathf.RoundToInt(cx - 2 + Mathf.Cos(ang) * d * rx * .75f), y = Mathf.RoundToInt(cy + Mathf.Sin(ang) * d * ry * .75f - 2);
                    a.Blend(x, y, Hash(i, 65) < .5f ? MeatC : sauce);
                }

                Veg(true);
            }
        }
    }

    // ====================================================================== games
    internal abstract class BlGame : PhaseGame
    {
        protected readonly BlState S;
        protected static readonly Vector2 PanC = new Vector2(132, 104), ClockAt = new Vector2(36, 82), KnobAt = new Vector2(30, 156), PlateC = new Vector2(142, 110);
        protected const float PanRx = 62, PanRy = 24;

        protected BlGame(KitchenContext k, BlState s) : base(k) => S = s;

        protected override void Commit() => S.Changed?.Invoke();

        protected static void Before(BlState s, int step)
        {
            if (step > 1 && s.Drained <= 0)
            {
                s.Pasta = s.Drained = 1;
                s.Loosen = 2;
                s.BoilMin = 7;
                s.Reserve = 4;
            }

            if (step > 2 && s.Sauce <= 0)
            {
                s.Sauce = 5;
                s.Water = 3;
                s.Broc = 4;
                s.Olive = 5;
            }

            if (step > 3 && s.InPan <= 0)
            {
                s.Fire = s.InPan = 2;
                s.HeatMin = 1.1f;
            }

            if (step > 4 && s.CookMin <= 0)
            {
                s.Mix = 8;
                s.CookMin = 1.5f;
            }

            if (step > 5 && s.Plated <= 0)
            {
                s.Plated = 1;
                s.Grate = 8;
            }

            if (step > 6 && s.Torch <= 0)
                s.Torch = 4;
        }

        /// <summary>The frying pan on its burner with what is in it.</summary>
        protected void Pan(PixelCanvas a, int fire, float bubble, float stir = 0)
        {
            PuddingArt.Burner(a, PanC.x, PanC.y + 12, PanRx - 14, PanRy - 6, fire > 0, K.Time);
            EggplantArt.Pan(a, PanC.x, PanC.y, PanRx, PanRy);
            BlArt.PanFill(a, PanC.x, PanC.y + 1, PanRx - 6, PanRy - 4, S, bubble, K.Time, stir);
            KimchiJeonArt.Knob(a, KnobAt.x, KnobAt.y, fire);
        }

        /// <summary>The colander of drained spaghetti waiting by the stove; <paramref name="left"/> of the 160g still in it.</summary>
        protected static void Colander(PixelCanvas a, float x, float y, float left)
        {
            MashArt.Colander(a, x, y, 26, 10, 14, c =>
            {
                if (left > .05f)
                    NpArt.Tangle(c, x, y + 1, 20 * (.5f + .5f * left), 7 * (.5f + .5f * left), NpArt.CookedC, Mathf.RoundToInt(22 * left), 1, .3f);
            });
        }

        /// <summary>The plated pasta: <paramref name="portion"/> of it twirled high on a white plate, with the toppings.</summary>
        public static void Served(PixelCanvas a, BlState s, float cx, float cy, float time, float portion = 1)
        {
            EggplantArt.Plate(a, cx, cy, 68, 26);
            if (portion <= 0)
                return;
            float p = Mathf.Clamp01(portion);
            Color32 sauce = BlArt.SauceColor(s);
            Color32 col = BlArt.NoodleColor(Mathf.Max(.75f, s.Coat), s);
            float rx = 36 * (.5f + .5f * p), ry = 13 * (.5f + .5f * p), dome = 3 + 15 * p;
            // What was left of the sauce pools round the foot of the nest: more and thinner when it was not reduced.
            float wet = Mathf.Clamp01(s.Liquid / 90f);
            BlArt.Pool(a, cx + 2, cy + 3, rx + 6 + wet * 10, ry + 3 + wet * 4, sauce, s.Reduce, time, 7, .9f);
            NpArt.Tangle(a, cx, cy, rx, ry, col, 26, 5, .7f, 2);
            NpArt.Nest(a, cx, cy, rx * .8f, ry * .8f, dome, col);
            // Mince caught all over the nest.
            for (int i = 0; i < 70 * p; i++)
            {
                float ang = Hash(i, 71) * 6.28f, d = Mathf.Sqrt(Hash(73, i)) * .85f;
                int x = Mathf.RoundToInt(cx + Mathf.Cos(ang) * d * rx * .85f), y = Mathf.RoundToInt(cy + Mathf.Sin(ang) * d * ry * .85f - dome * (1 - d * d) * .85f);
                a.Blend(x, y, Hash(i, 75) < .55f ? BlArt.MeatC : sauce);
                if (i % 3 == 0)
                    a.Blend(x + 1, y, BlArt.MeatC, .8f);
            }

            // The broccoli and olives laid round the nest, the far ones half hidden.
            int broc = Mathf.Min(6, Mathf.RoundToInt(s.Broc));
            for (int i = 0; i < broc; i++)
            {
                float ang = Mathf.PI * 2 * i / Mathf.Max(1, broc) + .5f;
                BlArt.Broc(a, cx + Mathf.Cos(ang) * (rx + 6), cy + Mathf.Sin(ang) * (ry + 3) - 2, 1.45f, .25f, i, sauce);
            }

            for (int i = 0; i < Mathf.Min(8, s.Olive) * 2; i++)
            {
                float ang = Hash(i, 77) * 6.28f, d = .3f + Hash(79, i) * .55f;
                BlArt.Olive(a, cx + Mathf.Cos(ang) * d * rx, cy + Mathf.Sin(ang) * d * ry - dome * (1 - d * d) * .8f, i, 1.1f);
            }

            float topY = cy - dome * .82f;
            BlArt.Cheese(a, cx, topY, rx * .5f, ry * .45f, s.Grate, s.Melt, s.Char, 0);
            BlArt.Finish(a, cx, topY + 2, rx * .7f, ry * .7f, s.Parsley, s.Pepper, 0);
        }
    }

    // ====================================================================== 1. 면 미리 삶기
    internal sealed class BlBoilGame : BlGame
    {
        private static readonly Vector2 PotC = new Vector2(138, 98), BundleAt = new Vector2(266, 116), CupAt = new Vector2(268, 150), ColanderAt = new Vector2(270, 112);
        private const float Rx = 50, Ry = 19, Depth = 28;

        public BlBoilGame(KitchenContext k, BlState s) : base(k, s)
        {
            S.Reset();
            Add(new Phase
            {
                Key = "pasta", Label = "스파게티 넣기", Max = 2, Lo = 1, Hi = 1, Zone = "70g", Sound = Sfx.Plop, Act = .5f,
                Set = v => S.Pasta = v, Text = v => $"{v * 70:0}g",
                Note = v => v < 1 ? "면을 넣지 않았어요" : "면을 두 배로 넣어 소스가 모자라요"
            });
            Add(new Phase
            {
                Key = "loosen", Label = "붙지 않게 젓기", Max = 6, Lo = 2, Hi = 3, Zone = "2~3번", Sound = Sfx.Stir, Act = .4f,
                Set = v => S.Loosen = v, Text = v => $"{v:0}번 · " + (v < 2 ? "면이 한데 붙어 있어요" : v <= 3 ? "한 가닥씩 풀렸어요" : "너무 저어 면이 끊겨요"),
                Note = v => v < 2 ? "덜 저어 면끼리 붙었어요" : "너무 저어 면이 끊겼어요"
            });
            Add(new Phase
            {
                Key = "boil", Label = "면 삶기", Kind = PhaseKind.Timed, Max = 11, Lo = 6.5f, Hi = 7.5f, Rate = .6f, Zone = "7분", Sound = Sfx.Tick,
                Weight = 2, Shout = "7분!", Set = v => S.BoilMin = v,
                Text = v => RmState.Mmss(v) + " · " + (v > 7.5f ? "팬에서 퍼지겠어요" : v >= 6.5f ? "심이 살짝 남았어요" : v > 3 ? "아직 단단해요" : "뻣뻣해요"),
                Note = v => v < 6.5f ? "덜 삶아 팬에서 1~2분으로는 심이 남아요" : "다 익혀 버려 팬에서 면이 퍼졌어요"
            });
            Add(new Phase
            {
                Key = "reserve", Label = "면수 떠 두기", Max = 8, Lo = 3, Hi = 5, Zone = "3~5큰술", Sound = Sfx.Pour, Act = .45f,
                Set = v => S.Reserve = v, Text = v => $"{v:0}큰술",
                Note = v => v < 3 ? "면수가 모자라 소스에 넣을 3큰술이 없어요" : "면수를 너무 많이 떴어요"
            });
            Add(new Phase
            {
                Key = "drain", Label = "체에 건지기", Kind = PhaseKind.Anim, Dur = 1.2f, Graded = false,
                Set = v => S.Drained = v, Text = v => v < 1 ? "물 빼는 중" : "다 건졌어요"
            });
        }

        protected override string Hint => "면 1 → 2~3번 젓기 → 7분에 누르기 → 면수 3~5";
        protected override string GoodNote() => $"스파게티 70g을 {RmState.Mmss(S.BoilMin)} 삶고 면수 {S.Reserve:0}큰술을 떠 뒀어요";

        public override void Skip()
        {
            S.Pasta = S.Drained = 1;
            S.Loosen = 2;
            S.BoilMin = 7;
            S.Reserve = 4;
        }

        protected override void OnPhase(Phase p)
        {
            if (p.Key == "drain")
                K.Play(Sfx.Pour);
        }

        public override void Art(PixelCanvas a)
        {
            bool draining = Reached("drain");
            PuddingArt.Burner(a, PotC.x, PotC.y + Depth - 10, Rx - 10, Ry - 5, !draining, K.Time);
            float left = draining ? 1 - S.Drained : 1;
            float lv = .35f + .45f * left;
            Color32 water = Mix(NpArt.WaterC, NpArt.PastaWaterC, Mathf.Clamp01(S.BoilMin / 7f) * .7f);
            PuddingArt.Saucepan(a, PotC.x, PotC.y, Rx, Ry, Depth, water, lv, draining ? 0 : .8f, K.Time);
            float lr = (Rx - 4) * (.6f + .4f * lv), lry = (Ry - 3.5f) * (.6f + .4f * lv), ly = PotC.y + 1 + (1 - lv) * Depth * .45f;
            bool flying = Is("pasta") && Acting;
            float soft = Mathf.Max(S.Soft, S.Loosen * .06f);
            if (S.Pasta > 0 && !flying && left > .3f)
                NpArt.InPot(a, PotC.x, ly, lr, lry, soft, water, K.Time);
            if (!draining)
                JokbalTacoArt.Steam(a, PotC.x - 10, PotC.y - 22, 56, 1, K.Time);
            KimchiJeonArt.Knob(a, KnobAt.x, KnobAt.y, draining ? 0 : 4);
            if (Reached("boil"))
                TacoGame.Clock(a, ClockAt.x, ClockAt.y, S.BoilMin);
            if (S.Pasta <= 0)
                NpArt.Bundle(a, BundleAt.x, BundleAt.y);
            if (draining)
                Colander(a, ColanderAt.x, ColanderAt.y, S.Drained > .3f ? S.Drained : 0);
            a.Blit(EggplantArt.Cup(Mathf.Min(1, S.Reserve / 5f), true), CupAt.x - 11, CupAt.y - 13);
        }

        public override void ArtTop(PixelCanvas a)
        {
            if (Is("pasta") && Acting)
            {
                float t = T;
                NpArt.Bundle(a, Mathf.Lerp(BundleAt.x, PotC.x, t), Mathf.Lerp(BundleAt.y, PotC.y - 10, t) - Mathf.Sin(t * Mathf.PI) * 24);
            }

            if (Is("loosen") && !Done)
            {
                float dip = Acting ? Mathf.Sin(T * Mathf.PI) : 0, sway = Acting ? Mathf.Sin(T * Mathf.PI * 2) * 10 : 0;
                RamenArt.Chopsticks(a, PotC.x + 34 + sway, PotC.y - 54, PotC.x + 6 + sway, PotC.y - 8 + dip * 8);
            }

            if (Is("reserve") && Acting)
            {
                // A ladle of cloudy pasta water carried to the cup.
                float t = T, x = Mathf.Lerp(PotC.x + 10, CupAt.x, t), y = Mathf.Lerp(PotC.y - 2, CupAt.y - 18, t) - Mathf.Sin(t * Mathf.PI) * 18;
                a.Ellipse(x, y, 6, 3.5f, KitchenArt.Out);
                a.Ellipse(x, y, 5, 2.6f, Sh(KitchenArt.Steel, .75f, 0, 0));
                a.Ellipse(x, y + .5f, 3.6f, 1.6f, NpArt.PastaWaterC);
                for (int i = 0; i < 18; i++)
                    a.FillRect(Mathf.Round(x + 5 + i * .8f), Mathf.Round(y - 1 - i * .7f), 1, 1, Sh(KitchenArt.Steel, .85f, 0, 0));
            }

            if (Is("drain"))
                for (float y = PotC.y - 4; y < ColanderAt.y; y++)
                {
                    float f = (y - PotC.y + 4) / (ColanderAt.y - PotC.y + 4);
                    float x = Mathf.Lerp(PotC.x + Rx, ColanderAt.x - 6, Mathf.Sqrt(Mathf.Max(0, f))) + Mathf.Sin(y * .5f + K.Time * 18) * .5f;
                    a.FillRect(Mathf.Round(x) - 1, y, 6, 1, KitchenArt.Out, .3f);
                    a.FillRect(Mathf.Round(x), y, 4, 1, Mix(NpArt.WaterC, Hex("#ffffff"), .2f));
                }

            if (Done || Acting)
                return;
            if (Is("pasta") && S.Pasta < 1)
                Arrow(a, BundleAt.x, BundleAt.y - 18);
            else if (Is("loosen") && S.Loosen < 2)
                Arrow(a, PotC.x + 8, PotC.y - 30);
            else if (Is("reserve") && S.Reserve < 3)
                Arrow(a, CupAt.x, CupAt.y - 20);
        }
    }

    // ====================================================================== 2. 소스 · 면수 · 브로콜리 · 올리브
    internal sealed class BlSauceGame : BlGame
    {
        private static readonly Vector2 JarAt = new Vector2(238, 102), CupAt = new Vector2(286, 96), BrocAt = new Vector2(240, 148), OliveAt = new Vector2(290, 150);

        public BlSauceGame(KitchenContext k, BlState s) : base(k, s)
        {
            Before(S, 2);
            S.Sauce = S.Water = S.Broc = S.Olive = 0;
            Add(new Phase
            {
                Key = "sauce", Label = "볼로네제 소스 (큰술)", Max = 8, Lo = 5, Hi = 5, Zone = "5큰술", Sound = Sfx.Plop, Act = .5f,
                Set = v => S.Sauce = v, Text = v => $"{v:0}큰술",
                Note = v => v < 5 ? "소스가 모자라 면에 다 묻지 않아요" : "소스가 많아 짜고 흥건해요"
            });
            Add(new Phase
            {
                Key = "water", Label = "면수 (큰술)", Max = 6, Lo = 3, Hi = 3, Zone = "3큰술", Sound = Sfx.Drip, Act = .45f,
                Set = v => S.Water = v, Text = v => $"{v:0}큰술",
                Note = v => v < 3 ? "면수가 모자라 소스가 뻑뻑하게 졸아요" : "면수가 많아 소스가 묽어요"
            });
            Add(new Phase
            {
                Key = "broc", Label = "데친 브로콜리", Max = 6, Lo = 4, Hi = 4, Zone = "4송이", Sound = Sfx.Plop, Act = .4f,
                Set = v => S.Broc = v, Text = v => $"{v:0}송이",
                Note = v => v < 4 ? "브로콜리가 모자라요" : "브로콜리가 많아 면이 묻혀요"
            });
            Add(new Phase
            {
                Key = "olive", Label = "올리브 슬라이스", Max = 8, Lo = 5, Hi = 5, Zone = "5알", Sound = Sfx.Plop, Act = .35f,
                Set = v => S.Olive = v, Text = v => $"{v:0}알",
                Note = v => v < 5 ? "올리브가 모자라 짭짤한 맛이 덜해요" : "올리브가 많아 짜요"
            });
        }

        protected override string Hint => "소스 5 → 면수 3 → 브로콜리 4 → 올리브 5";
        protected override string GoodNote() => "소스 5큰술, 면수 3큰술에 브로콜리와 올리브를 담았어요";

        public override void Skip()
        {
            S.Sauce = 5;
            S.Water = 3;
            S.Broc = 4;
            S.Olive = 5;
        }

        public override void Art(PixelCanvas a)
        {
            Pan(a, 0, 0);
            BlArt.Jar(a, JarAt.x, JarAt.y, 1 - S.Sauce / 12f);
            a.Blit(EggplantArt.Cup(Mathf.Clamp01((S.Reserve - S.Water) / 5f), true), CupAt.x - 11, CupAt.y - 13);
            EggplantArt.Plate(a, BrocAt.x, BrocAt.y, 22, 9);
            for (int i = Mathf.RoundToInt(S.Broc); i < 4; i++)
                BlArt.Broc(a, BrocAt.x - 10 + (i % 2) * 12 + (i / 2) * 6, BrocAt.y - 1 - (i / 2) * 4, 1.2f, 0, i, BlArt.SauceC);
            SpamMayoArt.Bowl(a, OliveAt.x, OliveAt.y, 15, 6, 7);
            for (int i = Mathf.RoundToInt(S.Olive) * 2; i < 10; i++)
                BlArt.Olive(a, OliveAt.x - 7 + (i % 4) * 4.5f, OliveAt.y - 2 + (i / 4) * 2, i);
        }

        public override void ArtTop(PixelCanvas a)
        {
            if ((Is("sauce") || Is("water")) && Acting)
            {
                bool sauce = Is("sauce");
                Vector2 from = sauce ? JarAt + new Vector2(0, -28) : CupAt + new Vector2(0, -14);
                float t = T, k = Mathf.Min(1, t * 1.6f);
                float x = Mathf.Lerp(from.x, PanC.x + (sauce ? -6 : 10), k), y = Mathf.Lerp(from.y, PanC.y - 24, k) - Mathf.Sin(k * Mathf.PI) * 12;
                DongpoArt.Spoon(a, x, y, sauce ? BlArt.SauceC : NpArt.PastaWaterC, t > .6f ? (t - .6f) * 2.5f : 0);
            }

            if (Is("broc") && Acting)
            {
                float t = T, x = Mathf.Lerp(BrocAt.x, PanC.x - 10, t), y = Mathf.Lerp(BrocAt.y - 6, PanC.y - 6, t) - Mathf.Sin(t * Mathf.PI) * 26;
                BlArt.Broc(a, x, y, 1.2f, 0, 9, BlArt.SauceC);
            }

            if (Is("olive") && Acting)
            {
                float t = T, x = Mathf.Lerp(OliveAt.x, PanC.x + 8, t), y = Mathf.Lerp(OliveAt.y - 4, PanC.y - 4, t) - Mathf.Sin(t * Mathf.PI) * 24;
                BlArt.Olive(a, x - 2, y, 1);
                BlArt.Olive(a, x + 3, y + 1, 2);
            }

            if (Done || Acting)
                return;
            if (Is("sauce") && S.Sauce < 5)
                Arrow(a, JarAt.x, JarAt.y - 34);
            else if (Is("water") && S.Water < 3)
                Arrow(a, CupAt.x, CupAt.y - 20);
            else if (Is("broc") && S.Broc < 4)
                Arrow(a, BrocAt.x, BrocAt.y - 16);
            else if (Is("olive") && S.Olive < 5)
                Arrow(a, OliveAt.x, OliveAt.y - 14);
        }
    }

    // ====================================================================== 3. 끓어오르면 면
    internal sealed class BlHeatGame : BlGame
    {
        private static readonly Vector2 ColanderAt = new Vector2(268, 120);

        public BlHeatGame(KitchenContext k, BlState s) : base(k, s)
        {
            Before(S, 3);
            S.Fire = S.HeatMin = S.InPan = 0;
            Add(new Phase
            {
                Key = "fire", Label = "불 켜기 (칸)", Max = 4, Lo = 2, Hi = 2, Zone = "중불 2칸", Sound = Sfx.Tick, Act = .3f,
                Set = v => S.Fire = v, Text = v => v <= 0 ? "꺼짐" : v < 2 ? "약불" : v < 3 ? "중불" : "센불",
                Note = v => v < 2 ? "불이 약해 한참을 기다려야 해요" : "센불이라 소스가 튀고 금세 졸아요"
            });
            Add(new Phase
            {
                Key = "heat", Label = "끓어오를 때까지", Kind = PhaseKind.Timed, Max = 2.5f, Lo = 1, Hi = 1.33f, Rate = .15f, Zone = "보글보글", Sound = Sfx.Tick,
                Weight = 2, Shout = "끓어올라요!", Set = v => S.HeatMin = v,
                Text = v => RmState.Mmss(v) + " · " + (v > 1.33f ? "튀면서 졸아붙어요" : v >= 1 ? "보글보글 끓어올라요" : v > .55f ? "가장자리에 기포가 올라와요" : "아직 잠잠해요"),
                Note = v => v < 1 ? "끓기 전에 면을 넣어 소스가 겉돌아요" : "너무 오래 끓여 면을 넣기 전에 소스가 졸았어요"
            });
            Add(new Phase
            {
                Key = "pasta", Label = "면 넣기 (집게)", Max = 4, Lo = 2, Hi = 2, Zone = "160g", Sound = Sfx.Plop, Act = .5f,
                Set = v => S.InPan = v, Text = v => $"{v * 80:0}g",
                Note = v => v < 2 ? "면이 모자라 소스가 남아요" : "면이 많아 소스가 모자라요"
            });
        }

        protected override string Hint => "불 2칸 → 끓어오르면 누르기 → 면 2번";
        protected override string GoodNote() => $"중불에 {RmState.Mmss(S.HeatMin)} 끓어오를 때 면 160g을 넣었어요";

        public override void Skip()
        {
            S.Fire = S.InPan = 2;
            S.HeatMin = 1.1f;
        }

        public override void Art(PixelCanvas a)
        {
            float bubble = S.Fire > 0 ? Mathf.Clamp01((S.HeatMin - .35f) / .65f) : 0;
            Pan(a, Mathf.RoundToInt(S.Fire), bubble);
            if (bubble > .6f)
                JokbalTacoArt.Steam(a, PanC.x - 10, PanC.y - 18, 56, bubble * .7f, K.Time);
            if (Reached("heat"))
                TacoGame.Clock(a, ClockAt.x, ClockAt.y, S.HeatMin);
            float flying = Is("pasta") && Acting ? 1 : 0;
            Colander(a, ColanderAt.x, ColanderAt.y, 1 - (S.InPan - flying * (1 - T)) / 2f);
        }

        public override void ArtTop(PixelCanvas a)
        {
            if (Is("pasta") && Acting)
            {
                float t = T, x = Mathf.Lerp(ColanderAt.x, PanC.x, t), y = Mathf.Lerp(ColanderAt.y - 4, PanC.y - 6, t) - Mathf.Sin(t * Mathf.PI) * 22;
                NpArt.Tangle(a, x - 6, y + 4, 9, 4, NpArt.CookedC, 10, 4);
                BlArt.Tongs(a, x + 22, y - 22, x - 4, y + 2, 2);
            }

            if (Done || Acting)
                return;
            if (Is("fire") && S.Fire < 2)
                Arrow(a, KnobAt.x, KnobAt.y - 14);
            else if (Is("pasta") && S.InPan < 2)
                Arrow(a, ColanderAt.x, ColanderAt.y - 18);
        }
    }

    // ====================================================================== 4. 섞으며 졸이기
    internal sealed class BlTossGame : BlGame
    {
        private float stir;

        public BlTossGame(KitchenContext k, BlState s) : base(k, s)
        {
            Before(S, 4);
            S.Mix = S.CookMin = 0;
            Add(new Phase
            {
                Key = "mix", Label = "집게로 섞기", Max = 14, Lo = 6, Hi = 10, Zone = "6~10번", Sound = Sfx.Stir, Act = .4f,
                Set = v => S.Mix = v, Text = v => $"{v:0}번 · " + (v < 6 ? "흰 면이 보여요" : v <= 10 ? "소스가 고루 묻었어요" : "면이 끊어져요"),
                OnTap = () => stir += 1,
                Note = v => v < 6 ? "덜 섞여 소스가 면에 고루 안 묻었어요" : "너무 뒤적여 면이 끊겼어요"
            });
            Add(new Phase
            {
                Key = "cook", Label = "졸이기", Kind = PhaseKind.Timed, Max = 3.5f, Lo = 1, Hi = 2, Rate = .25f, Zone = "1~2분", Sound = Sfx.Tick,
                Weight = 2, Shout = "자작해요!", Set = v => S.CookMin = v,
                Text = v => RmState.Mmss(v) + " · " + BlState.LiquidOf(S.Liquid),
                Note = v => v < 1 ? "덜 졸여 접시에 국물이 흥건해요" : "너무 졸여 소스가 눌어붙고 면이 퍼졌어요"
            });
        }

        protected override string Hint => "6~10번 섞기 → 1~2분에 누르기";
        protected override string GoodNote() => $"{S.Mix:0}번 섞고 {RmState.Mmss(S.CookMin)} 졸여 국물이 자작해요";

        public override void Skip()
        {
            S.Mix = 8;
            S.CookMin = 1.5f;
        }

        protected override void Tick(float dt)
        {
            // While it reduces the tongs keep turning the pasta over.
            if (Is("cook"))
                stir += dt * 1.2f;
        }

        public override void Art(PixelCanvas a)
        {
            float bubble = .75f - S.Reduce * .35f;
            Pan(a, Mathf.Max(1, Mathf.RoundToInt(S.Fire)), bubble, stir + (Is("mix") && Acting ? T : 0));
            JokbalTacoArt.Steam(a, PanC.x - 10, PanC.y - 18, 56, .6f, K.Time);
            if (Reached("cook"))
                TacoGame.Clock(a, ClockAt.x, ClockAt.y, S.CookMin);
        }

        public override void ArtTop(PixelCanvas a)
        {
            if (Done)
                return;
            float ph = Is("mix") ? (Acting ? T : 0) : stir % 1;
            float lift = Mathf.Sin(ph * Mathf.PI) * 10, sway = Mathf.Sin(ph * Mathf.PI * 2) * 12;
            BlArt.Tongs(a, PanC.x + 40 + sway, PanC.y - 44 - lift, PanC.x + 4 + sway, PanC.y - 6 - lift, 3 + lift * .3f);
            if (lift > 4)
                NpArt.Tangle(a, PanC.x + 2 + sway, PanC.y - 2 - lift * .6f, 8, 3 + lift * .2f, BlArt.NoodleColor(S.Coat, S), 8, 6);
        }
    }

    // ====================================================================== 5. 담고 치즈 갈기
    internal sealed class BlPlateGame : BlGame
    {
        private static readonly Vector2 WedgeAt = new Vector2(266, 118), RaspAt = new Vector2(244, 150);

        public BlPlateGame(KitchenContext k, BlState s) : base(k, s)
        {
            Before(S, 5);
            S.Plated = S.Grate = 0;
            Add(new Phase
            {
                Key = "plate", Label = "돌돌 말아 담기", Kind = PhaseKind.Anim, Dur = 1.5f, Graded = false,
                Set = v => S.Plated = v, Text = v => v < 1 ? "담는 중" : "높이 담았어요"
            });
            Add(new Phase
            {
                Key = "grate", Label = "치즈 갈기", Max = 14, Lo = 6, Hi = 10, Zone = "6~10번", Sound = Sfx.Grate, Act = .3f,
                Set = v => S.Grate = v, Text = v => $"{v:0}번 · " + (v < 6 ? "치즈가 듬성듬성해요" : v <= 10 ? "소복이 덮였어요" : "치즈가 소스를 덮어요"),
                OnTap = () => Toss(PlateC + new Vector2(0, -36), PlateC + new Vector2(0, -16), BlArt.CheeseC, 8, 18),
                Note = v => v < 6 ? "치즈가 적어 녹일 게 없어요" : "치즈가 많아 짜고 소스 맛을 덮어요"
            });
        }

        protected override string Hint => "담기 → 치즈 6~10번 갈기";
        protected override string GoodNote() => $"면을 높이 담고 치즈를 {S.Grate:0}번 갈아 올렸어요";

        public override void Skip()
        {
            S.Plated = 1;
            S.Grate = 8;
        }

        public override void Art(PixelCanvas a)
        {
            Served(a, S, PlateC.x, PlateC.y, K.Time, S.Plated);
            EggplantArt.Plate(a, WedgeAt.x, WedgeAt.y + 6, 24, 9);
            BlArt.Wedge(a, WedgeAt.x, WedgeAt.y, 1 - S.Grate / 20f);
            if (!(Is("grate") && Acting) && !Is("grate"))
                BlArt.Rasp(a, RaspAt.x - 20, RaspAt.y, 0);
        }

        public override void ArtTop(PixelCanvas a)
        {
            if (Is("plate"))
            {
                // The tongs twist a nest of pasta down onto the plate.
                float t = S.Plated, y = Mathf.Lerp(PlateC.y - 56, PlateC.y - 20, Mathf.Min(1, t * 1.3f));
                float spin = t * 14;
                BlArt.Tongs(a, PlateC.x + 30 + Mathf.Cos(spin) * 3, y - 30, PlateC.x + Mathf.Cos(spin) * 2, y + 2, 4);
            }

            if (Is("grate") && !Done)
            {
                // The rasp held over the plate, the wedge rubbed down it.
                float rub = Acting ? Mathf.Sin(T * Mathf.PI * 2) * 6 : 0;
                BlArt.Rasp(a, PlateC.x - 26, PlateC.y - 44, .3f);
                BlArt.Wedge(a, PlateC.x - 6 + rub, PlateC.y - 50 + rub * .3f, .45f);
            }

            if (Done || Acting)
                return;
            if (Is("grate") && S.Grate < 6)
                Arrow(a, WedgeAt.x, WedgeAt.y - 16);
        }
    }

    // ====================================================================== 6. 토치
    internal sealed class BlFinishGame : BlGame
    {
        private static readonly Vector2 TorchAt = new Vector2(268, 82);

        public BlFinishGame(KitchenContext k, BlState s) : base(k, s)
        {
            Before(S, 6);
            S.Torch = S.Parsley = S.Pepper = 0;
            Add(new Phase
            {
                Key = "torch", Label = "토치로 녹이기", Kind = PhaseKind.Hold, Max = 9, Lo = 3, Hi = 5, Rate = 1, Zone = "3~5초", Mid = 70, Far = 40,
                Sound = Sfx.Sizzle, Weight = 2, Shout = "녹았어요!", Set = v => S.Torch = v,
                Text = v => $"{v:0.0}초 · " + (v < 1.5f ? "치즈가 그대로예요" : v < 3 ? "가장자리부터 녹아요" : v <= 5 ? "녹아서 윤기가 나요" : "치즈가 타요"),
                Note = v => v < 3 ? "덜 녹여 치즈가 가루처럼 얹혀 있어요" : "너무 오래 대서 치즈가 탔어요"
            });
        }

        protected override string Hint => "누르고 3~5초 → 떼기";
        protected override string GoodNote() => $"토치로 {S.Torch:0.0}초 대어 치즈를 녹였어요";

        public override void Skip() => S.Torch = 4;

        private bool Firing => Is("torch") && Holding;

        protected override void Tick(float dt)
        {
            if (Firing && R < dt * 5)
                K.Play(Sfx.Sizzle);
        }

        public override void Art(PixelCanvas a)
        {
            Served(a, S, PlateC.x, PlateC.y, K.Time);
            if (!Is("torch") || Done)
                BlArt.Torch(a, TorchAt.x, TorchAt.y, false, K.Time);
        }

        public override void ArtTop(PixelCanvas a)
        {
            if (Is("torch") && !Done)
            {
                // The torch held over the cheese, the flame playing across it while held.
                float sway = Firing ? Mathf.Sin(K.Time * 5) * 8 : 0;
                BlArt.Torch(a, PlateC.x + 14 + sway, PlateC.y - 52, Firing, K.Time);
                if (Firing)
                    JokbalTacoArt.Steam(a, PlateC.x - 6, PlateC.y - 30, 30, .5f, K.Time);
            }
        }
    }

    // ====================================================================== 7. 파슬리 · 후추
    internal sealed class BlSeasonGame : BlGame
    {
        private static readonly Vector2 ParsleyAt = new Vector2(250, 150), PepperAt = new Vector2(292, 150);

        public BlSeasonGame(KitchenContext k, BlState s) : base(k, s)
        {
            Before(S, 7);
            S.Parsley = S.Pepper = 0;
            Add(new Phase
            {
                Key = "parsley", Label = "파슬리 (꼬집)", Max = 5, Lo = 2, Hi = 3, Zone = "2~3꼬집", Sound = Sfx.Salt, Act = .4f,
                Set = v => S.Parsley = v, Text = v => $"{v:0}꼬집",
                OnTap = () => Toss(PlateC + new Vector2(0, -40), PlateC + new Vector2(0, -16), BlArt.ParsleyC, 10, 22),
                Note = v => v < 2 ? "파슬리가 적어 색이 심심해요" : "파슬리가 많아 풀 맛이 나요"
            });
            Add(new Phase
            {
                Key = "pepper", Label = "후추 갈기", Max = 6, Lo = 2, Hi = 4, Zone = "2~4번", Sound = Sfx.Grate, Act = .35f,
                Set = v => S.Pepper = v, Text = v => $"{v:0}번",
                OnTap = () => Toss(PlateC + new Vector2(4, -40), PlateC + new Vector2(4, -16), BlArt.PepperC, 8, 22),
                Note = v => v < 2 ? "후추를 빠뜨렸어요" : "후추가 많아 매워요"
            });
        }

        protected override string Hint => "파슬리 2~3 → 후추 2~4";
        protected override string GoodNote() => "파슬리와 후추로 마무리했어요";

        public override void Skip()
        {
            S.Parsley = 2;
            S.Pepper = 3;
        }

        public override void Art(PixelCanvas a)
        {
            Served(a, S, PlateC.x, PlateC.y, K.Time);
            a.Blit(PulledPorkArt.Jar(BlArt.ParsleyC, Hex("#2a6a2a")), ParsleyAt.x - 7, ParsleyAt.y - 10);
            if (!(Is("pepper") && Acting))
                a.Blit(PulledPorkArt.Jar(BlArt.PepperC, Hex("#2a2a2a")), PepperAt.x - 7, PepperAt.y - 10);
        }

        public override void ArtTop(PixelCanvas a)
        {
            if (Is("pepper") && Acting)
                a.BlitRotated(PulledPorkArt.Jar(BlArt.PepperC, Hex("#2a2a2a")), PlateC.x + 6, PlateC.y - 46 + Mathf.Sin(T * Mathf.PI * 2) * 3, 2.6f, -7, -10);

            if (Done || Acting)
                return;
            if (Is("parsley") && S.Parsley < 2)
                Arrow(a, ParsleyAt.x, ParsleyAt.y - 14);
            else if (Is("pepper") && S.Pepper < 2)
                Arrow(a, PepperAt.x, PepperAt.y - 14);
        }
    }
}
