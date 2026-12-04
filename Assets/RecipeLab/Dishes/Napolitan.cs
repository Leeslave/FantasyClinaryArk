using System.Collections.Generic;
using UnityEngine;
using static FantasyClinaryArk.Px;

namespace FantasyClinaryArk
{
    /// <summary>
    /// One C10 나폴리탄 스파게티 (심야식당 10화). The source gives 스파게티 100g, 비엔나 소시지 2개, 양파 1/4개, 피망 1/2개,
    /// 양송이 2개(선택), 케첩 3큰술, 버터 10g, 식용유 1작은술, 면수 2~3큰술, 파르메산(선택), and the order: boil for the time on
    /// the packet keeping some pasta water, oil and half the butter with the fillings 3~4 minutes, the ketchup on one side of
    /// the pan for 30 seconds to a minute, the noodles and pasta water in for 1~2 minutes with the rest of the butter, plated
    /// with parmesan. Decided here: 권장 시간 = 9분(8분 30초~9분 30초), 면수는 큰술로 2~3번 떠 두기, 재료는 소시지 → 양파 →
    /// 피망 → 양송이 차례로, 담을 때 포크로 3~4번 돌돌, 파르메산 2~3번.
    /// </summary>
    internal sealed class NpState
    {
        public float Pasta = 1, BoilMin = 9, Reserved = 3, Drained = 1, Oil = 1, Butter1 = 1, Fill = 4, FryMin = 3.5f;
        public float Pushed = 1, Ketchup = 3, KetchupMin = .75f, InPan = 1, PastaWater = 2, TossMin = 1.5f, Butter2 = 1, Twirls = 3, Cheese = 2;
        public System.Action Changed;

        /// <summary>How soft the noodles are: 1 = al dente at 9 minutes.</summary>
        public float Soft => Pasta > 0 ? Mathf.Clamp01(BoilMin / 9f) + Mathf.Max(0, BoilMin - 9.5f) * .1f : 0;
        /// <summary>How far the ketchup has been fried down: raw bright red → deeper, glossy.</summary>
        public float KetchupCook => Mathf.Clamp01(KetchupMin / .75f);
        /// <summary>How well the sauce coats the noodles.</summary>
        public float Coat => InPan > 0 ? Mathf.Clamp01(TossMin / 1.5f) : 0;

        public void Reset()
        {
            Pasta = BoilMin = Reserved = Drained = Oil = Butter1 = Fill = FryMin = 0;
            Pushed = Ketchup = KetchupMin = InPan = PastaWater = TossMin = Butter2 = Twirls = Cheese = 0;
            Changed?.Invoke();
        }

        /// <summary>The result card's one line: the few amounts that make this dish. It has to fit the card (the sim measures it).</summary>
        public string Summary() =>
            $"삶기 {RmState.Mmss(BoilMin)} · 케첩 {Ketchup:0}큰술 {KetchupMin * 60:0}초 · 파르메산 {Cheese:0}번";
    }

    internal static class Napolitan
    {
        public static PotatoKitchen.CustomCourse Course(Recipe recipe)
        {
            var s = new NpState();
            var course = new PotatoKitchen.CustomCourse
            {
                Dish = "나폴리탄 스파게티",
                Stage = recipe.Id,
                FinishLabel = "완성된 나폴리탄 보기",
                GoodLine = "케첩이 졸아 윤기가 돌고, 버터 향에 소시지가 톡. 옛날 경양식집 그 맛이야!",
                BadLine = "음… 케첩이 시큼하거나 면이 뻑뻑해. 케첩은 따로 볶고, 면수로 풀어 주자!",
            };
            s.Changed = () => course.Measure = s.Summary();
            course.Reset = s.Reset;
            course.DrawResult = (art, k) =>
            {
                NpGame.Served(art, s, 160, 112, true);
                k.Parts.Draw(art);
            };
            course.Steps = new[]
            {
                new PotatoKitchen.StepDef
                {
                    Name = "권장 시간 삶고 면수 남기기", Time = 50, Stove = true, Demo = PotatoKitchen.Demo.Tap,
                    Make = k => new NpBoilGame(k, s),
                    Desc = "끓는 물에 스파게티 100g을 넣어요. 봉지 권장 시간은 9분으로 정했고, 8분 30초~9분 30초에 눌러요. 면수를 큰술로 2~3번 떠 둔 뒤 체에 건져요.",
                    Hint = "면 1 → 9분에 누르기 → 면수 2~3", Clue = "원문 1 · 스파게티를 권장 시간대로 삶고 면수를 남긴다"
                },
                new PotatoKitchen.StepDef
                {
                    Name = "식용유 · 버터 절반에 재료 3~4분", Time = 50, Stove = true, Demo = PotatoKitchen.Demo.Tap,
                    Make = k => new NpFryGame(k, s),
                    Desc = "팬에 식용유 1작은술과 버터 절반(5g)을 녹이고 소시지 → 양파 → 피망 → 양송이를 차례로 넣어(4번) 3~4분 볶아 눌러요.",
                    Hint = "식용유 1 → 버터 1 → 재료 4 → 3~4분에 누르기", Clue = "원문 2 · 식용유와 버터 절반에 재료를 3~4분 볶는다"
                },
                new PotatoKitchen.StepDef
                {
                    Name = "케첩은 팬 한쪽에서 30초~1분", Time = 40, Stove = true, Demo = PotatoKitchen.Demo.Tap,
                    Make = k => new NpKetchupGame(k, s),
                    Desc = "재료를 팬 한쪽으로 밀고, 빈 곳에 케첩 3큰술(3번)을 짜요. 케첩이 보글보글 졸며 진해지면(30초~1분) 눌러요. 신맛이 날아가고 단맛이 진해져요.",
                    Hint = "밀기 1 → 케첩 3 → 30초~1분에 누르기", Clue = "원문 3 · 케첩을 팬 한쪽에서 30초~1분 볶는다 · 촬영 포인트 · 케첩 윤기"
                },
                new PotatoKitchen.StepDef
                {
                    Name = "면 · 면수 넣고 1~2분, 남은 버터", Time = 45, Stove = true, Demo = PotatoKitchen.Demo.Tap,
                    Make = k => new NpTossGame(k, s),
                    Desc = "삶은 면을 넣고 떠 둔 면수 2~3큰술로 소스를 풀어요. 1~2분 버무려 눌러요. 마지막에 남은 버터 5g을 넣어 윤기를 내요.",
                    Hint = "면 1 → 면수 2~3 → 1~2분에 누르기 → 버터 1", Clue = "원문 4 · 면과 면수를 넣고 1~2분, 남은 버터"
                },
                new PotatoKitchen.StepDef
                {
                    Name = "포크로 돌돌 담고 파르메산", Time = 40, Demo = PotatoKitchen.Demo.Tap,
                    Make = k => new NpPlateGame(k, s),
                    Desc = "포크로 3~4번 돌돌 말아 접시 가운데 높이 담아요. 파르메산을 2~3번 흔들어 뿌려요. 돌리는 횟수와 치즈 양은 원문에 없어 정했어요.",
                    Hint = "돌돌 3~4 → 파르메산 2~3", Clue = "원문 5 · 접시에 담고 파르메산 · 촬영 포인트 · 포크로 돌돌"
                }
            };
            course.Measure = s.Summary();
            return course;
        }
    }

    // ====================================================================== art
    /// <summary>
    /// C10 나폴리탄: pale straight spaghetti fanned out of the pot then softening under the water, round Vienna sausage
    /// slices, onion half-rings, green pepper strips, mushroom slices, ketchup squeezed from a plain red bottle and fried
    /// down to a deep glossy red, and the noodles coated orange-red, twirled high on the plate.
    /// </summary>
    internal static class NpArt
    {
        private static readonly Color32 Out = KitchenArt.Out;
        public static readonly Color32 DryC = Hex("#ecd08a"), CookedC = Hex("#f2dc9c"), KetchupC = Hex("#d8261a"), KetchupDone = Hex("#a81c14"),
            SauceC = Hex("#d8562a"), SausageC = Hex("#c85a44"), SausageCut = Hex("#ecb8a0"), PepperC = Hex("#3e8a2a"), MushC = Hex("#eadcc0"),
            WaterC = Hex("#d4e0e0"), PastaWaterC = Hex("#e8e4d4"), CheeseC = Hex("#f8f0d0");

        private static Color32 Shade(Color32 c, float l, int x, int y) => DongpoArt.Shade(c, l, x, y);
        private static float C01(float v) => Mathf.Clamp01(v);

        public static Color32 NoodleColor(float coat, float ketchupCook) =>
            Mix(CookedC, Mix(SauceC, KetchupDone, C01(ketchupCook) * .3f), C01(coat) * .85f);

        /// <summary>One smooth strand: a 2px line along a gentle curve, bright on top, darker beneath.</summary>
        private static void Strand(PixelCanvas a, List<Vector2> pts, Color32 col, float alpha)
        {
            foreach (Vector2 p in pts)
                a.Blend(Mathf.RoundToInt(p.x), Mathf.RoundToInt(p.y) + 1, ScenarioThirdArt.Grain(a, Shade(col, .45f, (int)p.x, (int)p.y), "A14", "08_pasta_texture", Mathf.Repeat(p.x, 16) / 16, Mathf.Repeat(p.y, 8) / 8), alpha);
            foreach (Vector2 p in pts)
                a.Blend(Mathf.RoundToInt(p.x), Mathf.RoundToInt(p.y), ScenarioThirdArt.Grain(a, Shade(col, .86f, (int)p.x, (int)p.y), "A14", "08_pasta_texture", Mathf.Repeat(p.x, 16) / 16, Mathf.Repeat(p.y, 8) / 8), alpha);
        }

        /// <summary>
        /// Spaghetti in the pot: stiff sticks fanned up out of the water at first (<paramref name="soft"/> 0), sinking and
        /// bending as they soften, then limp curves under the surface.
        /// </summary>
        public static void InPot(PixelCanvas a, float cx, float ly, float lr, float lry, float soft, Color32 water, float time)
        {
            float s = C01(soft);
            var pts = new List<Vector2>();
            if (s < .45f)
            {
                float sink = s / .45f;
                for (int i = 0; i < 22; i++)
                {
                    float ang = Mathf.Lerp(-.95f, .95f, (i + Hash(i, 3) * .6f) / 22f);
                    float len = Mathf.Lerp(58, 20, sink) + Hash(i, 5) * 6;
                    float bx = cx + (Hash(i, 7) - .5f) * 14, by = ly + 2;
                    pts.Clear();
                    for (float t = 0; t < len; t += .5f)
                    {
                        // They lean out over the rim, sagging as they soften.
                        float lean = ang * (1 + sink * .6f);
                        float x = bx + Mathf.Sin(lean) * t, y = by - Mathf.Cos(lean) * t * .55f + sink * t * t * .006f;
                        pts.Add(new Vector2(x, y));
                    }

                    Strand(a, pts, DryC, 1);
                }
            }

            // Softened strands curling under the water.
            int n = Mathf.RoundToInt(26 * C01((s - .2f) / .5f));
            for (int i = 0; i < n; i++)
            {
                pts.Clear();
                float ox = cx + (Hash(i, 11) - .5f) * lr * 1.2f, oy = ly + (Hash(13, i) - .5f) * lry * 1.1f;
                float r = 6 + Hash(i, 15) * 10, a0 = Hash(i, 17) * 6.28f, sweep = 2 + Hash(19, i) * 2.5f;
                for (float t = 0; t < sweep; t += .08f)
                {
                    float x = ox + Mathf.Cos(a0 + t) * r, y = oy + Mathf.Sin(a0 + t) * r * .45f;
                    if (Sq((x - cx) / (lr - 2)) + Sq((y - ly) / (lry - 1)) < 1)
                        pts.Add(new Vector2(x, y));
                }

                Strand(a, pts, Mix(CookedC, water, .35f), .85f);
            }
        }

        /// <summary>
        /// A tangle of cooked spaghetti (<paramref name="col"/>): smooth loops in every direction, packed into the ellipse,
        /// a few glossy highlights when sauced.
        /// </summary>
        public static void Tangle(PixelCanvas a, float cx, float cy, float rx, float ry, Color32 col, int n, int seed, float gloss = 0, float dome = 0)
        {
            var pts = new List<Vector2>();
            for (int i = 0; i < n; i++)
            {
                pts.Clear();
                float ox = cx + (Hash(i, 21 + seed) - .5f) * rx * 1.1f, oy = cy + (Hash(23 + seed, i) - .5f) * ry * 1.1f;
                float r = rx * (.25f + Hash(i, 25 + seed) * .45f), a0 = Hash(i, 27 + seed) * 6.28f, sweep = 2.2f + Hash(29 + seed, i) * 2.6f;
                for (float t = 0; t < sweep; t += .04f)
                {
                    float x = ox + Mathf.Cos(a0 + t) * r, y = oy + Mathf.Sin(a0 + t) * r * (ry / rx);
                    float e = Sq((x - cx) / rx) + Sq((y - cy) / ry);
                    if (e < 1)
                        pts.Add(new Vector2(x, y - dome * (1 - e)));
                }

                Strand(a, pts, col, 1);
            }

            if (gloss > 0)
                for (int i = 0; i < 14 * gloss; i++)
                {
                    float ang = Hash(i, 31 + seed) * 6.28f, d = Mathf.Sqrt(Hash(33 + seed, i)) * .8f;
                    float e = d * d;
                    int x = Mathf.RoundToInt(cx + Mathf.Cos(ang) * d * rx), y = Mathf.RoundToInt(cy + Mathf.Sin(ang) * d * ry - dome * (1 - e));
                    a.Blend(x, y, Hex("#fff0d8"), .85f);
                }
        }

        /// <summary>
        /// The twirled nest: strands wound in a rising spiral that narrows to the crown, the far side of each turn in
        /// shadow, the near side lit.
        /// </summary>
        public static void Nest(PixelCanvas a, float cx, float cy, float rx, float ry, float h, Color32 col)
        {
            var back = new List<Vector2>();
            var front = new List<Vector2>();
            var strands = new List<(List<Vector2>, List<Vector2>)>();
            for (int k = 0; k < 5; k++)
            {
                back = new List<Vector2>();
                front = new List<Vector2>();
                float phase = k * 1.26f;
                for (float t = 0; t <= 1; t += .003f)
                {
                    float th = t * 4.5f * 6.283f + phase, r = 1 - t * .72f;
                    float x = cx + Mathf.Cos(th) * rx * r, y = cy - h * t + Mathf.Sin(th) * ry * r;
                    (Mathf.Sin(th) < 0 ? back : front).Add(new Vector2(x, y));
                }

                strands.Add((back, front));
            }

            foreach (var (b, _) in strands)
                Strand(a, b, Mix(col, Hex("#3a1008"), .3f), 1);
            foreach (var (_, f) in strands)
                Strand(a, f, col, 1);
        }

        /// <summary>A slice of Vienna sausage cut on the slant: pink cut face, red skin round it, browning as it fries.</summary>
        public static void Sausage(PixelCanvas a, float x, float y, float fry, Color32 sauce, float coat, int seed)
        {
            float rx = 3.2f, ry = 2.4f;
            a.Ellipse(x, y + .5f, rx + 1, ry + 1, Out);
            a.Ellipse(x, y, rx + .3f, ry + .3f, Mix(Mix(SausageC, Hex("#7a2a18"), C01(fry) * .45f), sauce, coat * .3f));
            a.Ellipse(x - .4f, y - .3f, rx - 1, ry - .9f, Mix(Mix(SausageCut, Hex("#c07050"), C01(fry) * .5f), sauce, coat * .35f));
            a.Blend(Mathf.RoundToInt(x - 1), Mathf.RoundToInt(y - 1), Hex("#fff0e0"), .6f);
        }

        /// <summary>A thin half-ring of onion, going translucent and golden as it fries.</summary>
        public static void Onion(PixelCanvas a, float x, float y, float fry, Color32 sauce, float coat, int seed)
        {
            float a0 = Hash(seed, 3) * 6.28f;
            Color32 c = Mix(Mix(Hex("#f4eedc"), Hex("#e8c880"), C01(fry) * .6f), sauce, coat * .5f);
            for (float t = 0; t < 3.1f; t += .15f)
            {
                int px = Mathf.RoundToInt(x + Mathf.Cos(a0 + t) * 4), py = Mathf.RoundToInt(y + Mathf.Sin(a0 + t) * 2.4f);
                a.Blend(px, py + 1, Shade(c, .45f, px, py), .8f);
                a.Blend(px, py, Shade(c, .85f, px, py), .9f - C01(fry) * .15f);
            }
        }

        /// <summary>A strip of green pepper: dark glossy skin, a paler edge where it was cut.</summary>
        public static void Pepper(PixelCanvas a, float x, float y, float fry, Color32 sauce, float coat, int seed)
        {
            float ang = Hash(seed, 5) * 3.14f;
            Color32 c = Mix(Mix(PepperC, Hex("#4a6a20"), C01(fry) * .4f), sauce, coat * .3f);
            for (float t = -3.5f; t <= 3.5f; t += .5f)
            {
                int px = Mathf.RoundToInt(x + Mathf.Cos(ang) * t), py = Mathf.RoundToInt(y + Mathf.Sin(ang) * t * .6f);
                a.Blend(px, py + 1, Out, .5f);
                a.Blend(px, py, Shade(c, .78f, px, py));
                a.Blend(px, py - 1, Shade(Mix(c, Hex("#c8e0a0"), .3f), .9f, px, py), .7f);
            }
        }

        /// <summary>A slice of button mushroom in profile: rounded cap, short stem, browning at the edges.</summary>
        public static void Mushroom(PixelCanvas a, float x, float y, float fry, Color32 sauce, float coat, int seed)
        {
            int px = Mathf.RoundToInt(x), py = Mathf.RoundToInt(y);
            Color32 c = Mix(Mix(MushC, Hex("#b8946a"), C01(fry) * .5f), sauce, coat * .3f);
            a.Ellipse(px, py, 4.5f, 3, Out);
            a.Ellipse(px, py, 3.6f, 2.2f, Shade(c, .8f, px, py));
            a.FillRect(px - 2, py, 5, 4, Out);
            a.FillRect(px - 1, py, 3, 3, Shade(c, .72f, px, py));
            a.FillRect(px - 3, py, 7, 1, Shade(Mix(c, Hex("#6a4a2a"), .5f), .6f, px, py));
        }

        /// <summary>Everything in the frying pan (inside the rim <paramref name="rx"/> × <paramref name="ry"/>).</summary>
        public static void PanFill(PixelCanvas a, float cx, float cy, float rx, float ry, NpState s, float time, float sizzle, float stir = 0)
        {
            // Oil and the first butter melting into it.
            if (s.Oil > 0 || s.Butter1 > 0)
                TangsuyukArt.Soft(a, cx - 4, cy + 2, rx * .6f, ry * .55f, Hex("#f4d878"), .26f + Mathf.Min(1, s.Butter1) * .12f);
            float push = C01(s.Pushed);
            float fry = C01(s.FryMin / 3.5f);
            float coat = s.InPan > 0 ? s.Coat : 0;
            Color32 sauce = Mix(KetchupC, KetchupDone, s.KetchupCook);

            // The ketchup pool on the cleared side, frying down.
            if (s.Ketchup > 0)
            {
                float kx = cx + rx * .38f, size = Mathf.Min(1.3f, s.Ketchup / 3f);
                float spread = s.InPan > 0 ? 1 - coat : 1;
                if (spread > .05f)
                {
                    for (int y = Mathf.FloorToInt(cy - ry * .5f * size); y <= cy + ry * .5f * size; y++)
                    for (int x = Mathf.FloorToInt(kx - rx * .28f * size); x <= kx + rx * .28f * size; x++)
                    {
                        float e = Sq((x + .5f - kx) / (rx * .28f * size)) + Sq((y + .5f - cy) / (ry * .5f * size)) + (Vn(x / 3f, y / 2f) - .5f) * .3f;
                        if (e > 1)
                            continue;
                        float light = .6f - (y - cy) / ry * .2f + (e < .35f && Vn(x / 2f + time, y / 1.5f) > .7f ? .25f * s.KetchupCook : 0);
                        a.Blend(x, y, Shade(sauce, light, x, y), spread);
                    }

                    if (s.KetchupMin > 0 && s.InPan <= 0)
                        GangDoenjangArt.Bubbles(a, kx, cy, rx * .2f * size, ry * .35f * size, .8f, .6f, sauce, time);
                }
            }

            // The fillings, spread over the pan or pushed to the left side.
            if (s.Fill > 0)
                for (int i = 0; i < 36; i++)
                {
                    int kind = i % 4;
                    if (kind >= s.Fill)
                        continue;
                    float ang = Hash(i, 41) * 6.28f + stir * (1 + Hash(i, 2)), d = Mathf.Sqrt(Hash(43, i)) * .78f;
                    float x = cx + Mathf.Cos(ang) * d * rx, y = cy + Mathf.Sin(ang) * d * ry;
                    x = Mathf.Lerp(x, cx - rx * .35f + Mathf.Cos(ang) * d * rx * .45f, push * (s.InPan > 0 ? 1 - coat : 1));
                    if (s.InPan > 0 && Hash(i, 47) < .45f)
                        continue;
                    switch (kind)
                    {
                        case 0:
                            Sausage(a, x, y, fry, sauce, coat, i);
                            break;
                        case 1:
                            Onion(a, x, y, fry, sauce, coat, i);
                            break;
                        case 2:
                            Pepper(a, x, y, fry, sauce, coat, i);
                            break;
                        default:
                            Mushroom(a, x, y, fry, sauce, coat, i);
                            break;
                    }
                }

            if (s.InPan > 0)
            {
                Tangle(a, cx, cy + 1, rx * .82f, ry * .78f, NoodleColor(coat, s.KetchupCook), 34, (int)(stir * 3), coat * (s.Butter2 > 0 ? 1 : .5f));
                // A few pieces of the filling caught on top of the noodles.
                for (int i = 0; i < 12; i++)
                {
                    float ang = Hash(i, 51) * 6.28f + stir, d = Mathf.Sqrt(Hash(53, i)) * .7f;
                    float x = cx + Mathf.Cos(ang) * d * rx * .8f, y = cy + Mathf.Sin(ang) * d * ry * .8f;
                    if (i % 3 == 0)
                        Sausage(a, x, y, fry, sauce, coat, i);
                    else if (i % 3 == 1)
                        Pepper(a, x, y, fry, sauce, coat, i);
                    else
                        Onion(a, x, y, fry, sauce, coat, i);
                }
            }

            if (sizzle > 0)
                EggplantArt.Fizz(a, cx, cy, rx * .6f, ry * .6f, sizzle, time, 5);
        }

        /// <summary>A plain red squeeze bottle of ketchup (no label art): white cap and nozzle.</summary>
        public static PixelSprite Bottle => bottle ??= Make(16, 40, (x, y) =>
        {
            float half = y < 4 ? 1.5f : y < 9 ? Mathf.Lerp(3, 5, (y - 4) / 5f) : 7;
            if (Mathf.Abs(x - 7.5f) > half)
                return None;
            if (y < 9)
                return Shade(Hex("#f4f0e6"), y < 4 ? .8f : .65f - (x - 7.5f) / 10, x, y);
            Color32 c = Shade(KetchupC, .66f - (x - 7.5f) / 8 * .3f, x, y);
            if (x == 3 && y > 11 && y < 34)
                c = Mix(c, Hex("#ffffff"), .45f);
            if (y > 18 && y < 27 && x > 2 && x < 13)
                c = Shade(Hex("#f4ecd8"), .8f, x, y);
            return c;
        }, Out);

        private static PixelSprite bottle;

        /// <summary>The 100g bundle of dry spaghetti lying on the counter, tied loosely.</summary>
        public static void Bundle(PixelCanvas a, float cx, float cy)
        {
            var pts = new List<Vector2>();
            for (int i = 0; i < 12; i++)
            {
                pts.Clear();
                float off = (i - 5.5f) * 1.1f;
                for (float t = -26; t <= 26; t += .5f)
                    pts.Add(new Vector2(cx + t, cy + off + t * .28f + (Mathf.Abs(t) < 3 ? 0 : 0)));
                foreach (Vector2 p in pts)
                    a.Blend(Mathf.RoundToInt(p.x), Mathf.RoundToInt(p.y) + 1, Out, .5f);
                foreach (Vector2 p in pts)
                    a.Blend(Mathf.RoundToInt(p.x), Mathf.RoundToInt(p.y), Shade(DryC, i % 3 == 0 ? .9f : .72f, (int)p.x, (int)p.y));
            }
        }
    }

    // ====================================================================== games
    internal abstract class NpGame : PhaseGame
    {
        protected readonly NpState S;
        protected static readonly Vector2 PanC = new Vector2(132, 102), PotC = new Vector2(138, 98), ClockAt = new Vector2(36, 82), KnobAt = new Vector2(30, 156);
        protected const float PanRx = 60, PanRy = 23;

        protected NpGame(KitchenContext k, NpState s) : base(k) => S = s;

        protected override void Commit() => S.Changed?.Invoke();

        protected static void Before(NpState s, int step)
        {
            if (step > 1 && s.Pasta <= 0)
            {
                s.Pasta = s.Drained = 1;
                s.BoilMin = 9;
                s.Reserved = 3;
            }

            if (step > 2 && s.Fill <= 0)
            {
                s.Oil = s.Butter1 = 1;
                s.Fill = 4;
                s.FryMin = 3.5f;
            }

            if (step > 3 && s.Ketchup <= 0)
            {
                s.Pushed = 1;
                s.Ketchup = 3;
                s.KetchupMin = .75f;
            }

            if (step > 4 && s.InPan <= 0)
            {
                s.InPan = s.Butter2 = 1;
                s.PastaWater = 2;
                s.TossMin = 1.5f;
            }
        }

        /// <summary>The frying pan on the burner with what is in it.</summary>
        protected void Pan(PixelCanvas a, int fire, float sizzle, float stir = 0)
        {
            PuddingArt.Burner(a, PanC.x, PanC.y + 12, PanRx - 14, PanRy - 6, fire > 0, K.Time);
            EggplantArt.Pan(a, PanC.x, PanC.y, PanRx, PanRy);
            NpArt.PanFill(a, PanC.x, PanC.y + 1, PanRx - 6, PanRy - 4, S, K.Time, sizzle, stir);
            KimchiJeonArt.Knob(a, KnobAt.x, KnobAt.y, fire);
        }

        /// <summary>A nest of sauced spaghetti twirled high on the plate, the fillings on top, parmesan over it.</summary>
        public static void Served(PixelCanvas a, NpState s, float cx, float cy, bool fork, float portion = 1, float twirl = 1)
        {
            EggplantArt.Plate(a, cx, cy, 62, 24);
            if (portion <= 0)
                return;
            float p = Mathf.Clamp01(portion);
            float tw = Mathf.Clamp01(twirl);
            Color32 col = NpArt.NoodleColor(Mathf.Max(.8f, s.Coat), s.KetchupCook);
            Color32 sauce = Mix(NpArt.KetchupC, NpArt.KetchupDone, s.KetchupCook);
            float rx = 34 * (.5f + .5f * p) * (1.15f - tw * .15f), ry = 12 * (.5f + .5f * p), dome = 4 + tw * 16;
            a.Ellipse(cx + 2, cy + 3, rx + 2, ry + 2, Rgba(120, 30, 10, .25f));
            // A loose layer on the plate, then the nest wound up out of it by the fork.
            NpArt.Tangle(a, cx, cy, rx, ry, col, tw > 0 ? 22 : 40, 3, 1, tw > 0 ? 2 : dome);
            if (tw > 0)
                NpArt.Nest(a, cx, cy, rx * .82f, ry * .82f, dome, col);

            for (int i = 0; i < 10; i++)
            {
                float ang = Hash(i, 61) * 6.28f, d = Mathf.Sqrt(Hash(63, i)) * .8f;
                float x = cx + Mathf.Cos(ang) * d * rx, y = cy + Mathf.Sin(ang) * d * ry - dome * (1 - d * d) * .9f;
                switch (i % 4)
                {
                    case 0:
                        NpArt.Sausage(a, x, y, 1, sauce, 1, i);
                        break;
                    case 1:
                        NpArt.Pepper(a, x, y, 1, sauce, .6f, i);
                        break;
                    case 2:
                        NpArt.Onion(a, x, y, 1, sauce, 1, i);
                        break;
                    default:
                        NpArt.Mushroom(a, x, y, 1, sauce, .8f, i);
                        break;
                }
            }

            for (int i = 0; i < Mathf.RoundToInt(30 * Mathf.Min(2, s.Cheese)); i++)
            {
                float ang = Hash(i, 71) * 6.28f, d = Mathf.Sqrt(Hash(73, i)) * .75f;
                int x = Mathf.RoundToInt(cx + Mathf.Cos(ang) * d * rx), y = Mathf.RoundToInt(cy + Mathf.Sin(ang) * d * ry - dome * (1 - d * d));
                a.Blend(x, y, NpArt.CheeseC);
            }

            if (fork)
                a.BlitRotated(PulledPorkArt.Fork, cx + 8, cy - dome + 2, .45f, -4.5f, -44);
        }
    }

    // ====================================================================== 1. 삶고 면수 남기기
    internal sealed class NpBoilGame : NpGame
    {
        private static readonly Vector2 BundleAt = new Vector2(266, 116), CupAt = new Vector2(266, 150), ColanderAt = new Vector2(270, 112);
        private const float Rx = 50, Ry = 19, Depth = 28;

        public NpBoilGame(KitchenContext k, NpState s) : base(k, s)
        {
            S.Reset();
            Add(new Phase
            {
                Key = "pasta", Label = "스파게티 넣기", Max = 2, Lo = 1, Hi = 1, Zone = "100g", Sound = Sfx.Plop, Act = .5f,
                Set = v => S.Pasta = v, Text = v => $"{v * 100:0}g",
                Note = v => v < 1 ? "면을 넣지 않았어요" : "면이 두 배라 소스가 모자라요"
            });
            Add(new Phase
            {
                Key = "boil", Label = "면 삶기", Kind = PhaseKind.Timed, Max = 13, Lo = 8.5f, Hi = 9.5f, Rate = .9f, Zone = "9분", Sound = Sfx.Tick,
                Weight = 2, Shout = "9분!", Set = v => S.BoilMin = v,
                Text = v => RmState.Mmss(v) + " · " + (v > 9.5f ? "면이 퍼져요" : v >= 8.5f ? "심이 살짝, 알덴테" : v > 3 ? "아직 심이 단단해요" : "뻣뻣해요"),
                Note = v => v < 8.5f ? "덜 삶아 면에 딱딱한 심이 남아요" : "너무 삶아 면이 퍼졌어요"
            });
            Add(new Phase
            {
                Key = "reserve", Label = "면수 덜기", Max = 6, Lo = 2, Hi = 3, Zone = "2~3큰술", Sound = Sfx.Pour, Act = .45f,
                Set = v => S.Reserved = v, Text = v => $"{v:0}큰술",
                Note = v => v < 2 ? "면수가 모자라 소스를 풀 수 없어요" : "면수를 너무 많이 떴어요"
            });
            Add(new Phase
            {
                Key = "drain", Label = "체에 건지기", Kind = PhaseKind.Anim, Dur = 1.2f, Graded = false,
                Set = v => S.Drained = v, Text = v => v < 1 ? "물 빼는 중" : "다 건졌어요"
            });
        }

        protected override string Hint => "면 1 → 9분에 누르기 → 면수 2~3";
        protected override string GoodNote() => $"{RmState.Mmss(S.BoilMin)} 삶아 알덴테, 면수 {S.Reserved:0}큰술";

        public override void Skip()
        {
            S.Pasta = S.Drained = 1;
            S.BoilMin = 9;
            S.Reserved = 3;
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
            PuddingArt.Saucepan(a, PotC.x, PotC.y, Rx, Ry, Depth, NpArt.WaterC, lv, draining ? 0 : .8f, K.Time);
            float lr = (Rx - 4) * (.6f + .4f * lv), lry = (Ry - 3.5f) * (.6f + .4f * lv), ly = PotC.y + 1 + (1 - lv) * Depth * .45f;
            bool flying = Is("pasta") && Acting;
            if (S.Pasta > 0 && !flying && left > .3f)
                NpArt.InPot(a, PotC.x, ly, lr, lry, S.Soft, NpArt.WaterC, K.Time);
            if (!draining)
                JokbalTacoArt.Steam(a, PotC.x - 10, PotC.y - 22, 56, 1, K.Time);
            KimchiJeonArt.Knob(a, KnobAt.x, KnobAt.y, draining ? 0 : 4);
            if (Reached("boil"))
                TacoGame.Clock(a, ClockAt.x, ClockAt.y, S.BoilMin);
            if (S.Pasta <= 0)
                NpArt.Bundle(a, BundleAt.x, BundleAt.y);
            if (draining)
                MashArt.Colander(a, ColanderAt.x, ColanderAt.y, 26, 10, 14, c =>
                {
                    if (S.Drained > .3f)
                        NpArt.Tangle(c, ColanderAt.x, ColanderAt.y + 1, 20 * S.Drained, 7 * S.Drained, NpArt.CookedC, 18, 1);
                });
            float cup = Mathf.Min(1, S.Reserved / 3f);
            a.Blit(EggplantArt.Cup(cup, true), CupAt.x - 11, CupAt.y - 13);
        }

        public override void ArtTop(PixelCanvas a)
        {
            if (Is("pasta") && Acting)
            {
                float t = T;
                NpArt.Bundle(a, Mathf.Lerp(BundleAt.x, PotC.x, t), Mathf.Lerp(BundleAt.y, PotC.y - 10, t) - Mathf.Sin(t * Mathf.PI) * 24);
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
            {
                // Tipped out: the water streams into the colander.
                for (float y = PotC.y - 4; y < ColanderAt.y; y++)
                {
                    float f = (y - PotC.y + 4) / (ColanderAt.y - PotC.y + 4);
                    float x = Mathf.Lerp(PotC.x + Rx, ColanderAt.x - 6, Mathf.Sqrt(Mathf.Max(0, f))) + Mathf.Sin(y * .5f + K.Time * 18) * .5f;
                    a.FillRect(Mathf.Round(x) - 1, y, 6, 1, KitchenArt.Out, .3f);
                    a.FillRect(Mathf.Round(x), y, 4, 1, Mix(NpArt.WaterC, Hex("#ffffff"), .2f));
                }
            }

            if (Done || Acting)
                return;
            if (Is("pasta") && S.Pasta < 1)
                Arrow(a, BundleAt.x, BundleAt.y - 18);
            else if (Is("reserve") && S.Reserved < 2)
                Arrow(a, CupAt.x, CupAt.y - 20);
        }
    }

    // ====================================================================== 2. 식용유 · 버터 절반 · 재료 3~4분
    internal sealed class NpFryGame : NpGame
    {
        private static readonly Vector2 OilAt = new Vector2(244, 70), ButterAt = new Vector2(282, 78), PlateAt = new Vector2(264, 140);
        private static readonly string[] FillName = { "아직", "소시지", "소시지 · 양파", "소시지 · 양파 · 피망", "소시지 · 양파 · 피망 · 양송이" };

        public NpFryGame(KitchenContext k, NpState s) : base(k, s)
        {
            Before(S, 2);
            S.Oil = S.Butter1 = S.Fill = S.FryMin = 0;
            Add(new Phase
            {
                Key = "oil", Label = "식용유 두르기", Max = 3, Lo = 1, Hi = 1, Zone = "1작은술", Sound = Sfx.Pour, Act = .55f,
                Set = v => S.Oil = v, Text = v => $"{v:0}작은술",
                Note = v => v < 1 ? "기름 없이 볶아 재료가 눌어붙었어요" : "기름이 많아 느끼해요"
            });
            Add(new Phase
            {
                Key = "butter", Label = "버터 절반", Max = 2, Lo = 1, Hi = 1, Zone = "5g", Sound = Sfx.Sizzle, Act = .5f,
                Set = v => S.Butter1 = v, Text = v => $"{v * 5:0}g",
                Note = v => v < 1 ? "버터를 빠뜨려 향이 밋밋해요" : "버터를 다 넣어 마지막에 넣을 게 없어요"
            });
            Add(new Phase
            {
                Key = "fill", Label = "재료 넣기", Max = 4, Lo = 4, Hi = 4, Zone = "4가지", Sound = Sfx.Sizzle, Act = .45f,
                Set = v => S.Fill = v, Text = v => FillName[Mathf.Clamp(Mathf.RoundToInt(v), 0, 4)],
                Note = v => "재료를 다 넣지 않았어요"
            });
            Add(new Phase
            {
                Key = "fry", Label = "재료 볶기", Kind = PhaseKind.Timed, Max = 6, Lo = 3, Hi = 4, Rate = .5f, Zone = "3~4분", Sound = Sfx.Tick,
                Weight = 2, Shout = "양파가 투명!", Set = v => S.FryMin = v,
                Text = v => RmState.Mmss(v) + " · " + (v > 4 ? "양파가 타기 시작해요" : v >= 3 ? "양파가 투명, 소시지가 노릇" : "아직 날것"),
                Note = v => v < 3 ? "재료가 덜 볶아져 양파가 아삭하고 매워요" : "너무 볶아 양파가 탔어요"
            });
        }

        protected override string Hint => "식용유 1 → 버터 1 → 재료 4 → 3~4분에 누르기";
        protected override string GoodNote() => $"버터 향에 재료를 {RmState.Mmss(S.FryMin)} 볶았어요";

        public override void Skip()
        {
            S.Oil = S.Butter1 = 1;
            S.Fill = 4;
            S.FryMin = 3.5f;
        }

        protected override void Tick(float dt)
        {
            if (Is("fry") && R < dt * 3)
                K.Play(Sfx.Sizzle);
        }

        public override void Art(PixelCanvas a)
        {
            float f = S.Fill;
            if (Is("fill") && Acting)
                S.Fill = f - 1;
            Pan(a, 3, S.Fill > 0 ? .7f : S.Butter1 > 0 ? .4f : 0, Is("fry") ? K.Time * .8f : 0);
            S.Fill = f;
            if (Reached("fry"))
                TacoGame.Clock(a, ClockAt.x, ClockAt.y, S.FryMin);
            if (!(Is("oil") && Acting))
                a.Blit(MapoArt.OilBottle, OilAt.x - 8, OilAt.y - 23);
            SotbapArt.Butter(a, ButterAt.x, ButterAt.y, S.Butter1 > 0 ? 0 : 1);
            // The board of cut fillings: one group goes each tap.
            EggplantArt.Plate(a, PlateAt.x, PlateAt.y, 30, 12);
            Color32 none = NpArt.KetchupC;
            for (int i = 0; i < 16; i++)
            {
                int kind = i / 4;
                if (kind < S.Fill)
                    continue;
                float x = PlateAt.x - 18 + kind * 12 + (i % 2) * 4, y = PlateAt.y - 5 + (i % 4 / 2) * 4;
                switch (kind)
                {
                    case 0:
                        NpArt.Sausage(a, x, y, 0, none, 0, i);
                        break;
                    case 1:
                        NpArt.Onion(a, x, y, 0, none, 0, i);
                        break;
                    case 2:
                        NpArt.Pepper(a, x, y, 0, none, 0, i);
                        break;
                    default:
                        NpArt.Mushroom(a, x, y, 0, none, 0, i);
                        break;
                }
            }
        }

        public override void ArtTop(PixelCanvas a)
        {
            if (Is("oil") && Acting)
            {
                a.BlitRotated(MapoArt.OilBottle, PanC.x + 16, PanC.y - 42, -2.1f, -2, -2);
                for (float y = PanC.y - 32; y < PanC.y; y++)
                    a.FillRect(PanC.x + 4, y, 1, 1, Hex("#e8c048"));
            }

            if (Is("butter") && Acting)
            {
                float t = T, x = Mathf.Lerp(ButterAt.x, PanC.x - 4, t), y = Mathf.Lerp(ButterAt.y - 4, PanC.y, t) - Mathf.Sin(t * Mathf.PI) * 16;
                a.FillRect(x - 4, y - 3, 8, 6, KitchenArt.Out);
                a.FillRect(x - 3, y - 2, 6, 4, Hex("#f6dc84"));
            }

            if (Is("fill") && Acting)
            {
                int kind = Mathf.RoundToInt(S.Fill) - 1;
                float t = T;
                for (int i = 0; i < 6; i++)
                {
                    float x = Mathf.Lerp(PlateAt.x - 18 + kind * 12 + (i % 2) * 4, PanC.x - 20 + i * 8, t), y = Mathf.Lerp(PlateAt.y - 5, PanC.y + (i % 3) * 3, t) - Mathf.Sin(t * Mathf.PI) * 22;
                    switch (kind)
                    {
                        case 0:
                            NpArt.Sausage(a, x, y, 0, NpArt.KetchupC, 0, i);
                            break;
                        case 1:
                            NpArt.Onion(a, x, y, 0, NpArt.KetchupC, 0, i);
                            break;
                        case 2:
                            NpArt.Pepper(a, x, y, 0, NpArt.KetchupC, 0, i);
                            break;
                        default:
                            NpArt.Mushroom(a, x, y, 0, NpArt.KetchupC, 0, i);
                            break;
                    }
                }
            }

            if (Done || Acting)
                return;
            if (Is("oil") && S.Oil < 1)
                Arrow(a, OilAt.x, OilAt.y - 30);
            else if (Is("butter") && S.Butter1 < 1)
                Arrow(a, ButterAt.x, ButterAt.y - 14);
            else if (Is("fill") && S.Fill < 4)
                Arrow(a, PlateAt.x - 18 + S.Fill * 12 + 2, PlateAt.y - 14);
        }
    }

    // ====================================================================== 3. 케첩은 팬 한쪽에서
    internal sealed class NpKetchupGame : NpGame
    {
        private static readonly Vector2 BottleAt = new Vector2(268, 118);

        public NpKetchupGame(KitchenContext k, NpState s) : base(k, s)
        {
            Before(S, 3);
            S.Pushed = S.Ketchup = S.KetchupMin = 0;
            Add(new Phase
            {
                Key = "push", Label = "재료 한쪽으로 밀기", Max = 2, Lo = 1, Hi = 2, Zone = "한쪽 비우기", Sound = Sfx.Stir, Act = .6f,
                Set = v => S.Pushed = Mathf.Min(1, v), Text = v => v <= 0 ? "아직" : "한쪽이 비었어요",
                Note = v => "재료를 밀지 않아 케첩이 재료에 묻었어요"
            });
            Add(new Phase
            {
                Key = "ketchup", Label = "케첩 짜기", Max = 6, Lo = 3, Hi = 3, Zone = "3큰술", Sound = Sfx.Drip, Act = .5f,
                Set = v => S.Ketchup = v, Text = v => $"{v:0}큰술",
                Note = v => v < 3 ? "케첩이 모자라 면이 하얗게 남아요" : "케첩이 많아 시큼하고 질척해요"
            });
            Add(new Phase
            {
                Key = "cook", Label = "케첩 볶기", Kind = PhaseKind.Timed, Max = 2, Lo = .5f, Hi = 1, Rate = .18f, Zone = "30초~1분", Sound = Sfx.Tick,
                Weight = 2, Shout = "윤기!", Set = v => S.KetchupMin = v,
                Text = v => $"{v * 60:0}초 · " + (v > 1 ? "케첩이 눌어붙어요" : v >= .5f ? "진하고 윤기가 돌아요" : "아직 새콤한 냄새"),
                Note = v => v < .5f ? "케첩 신맛이 덜 날아가 시큼해요" : "케첩이 눌어 쓴맛이 나요"
            });
        }

        protected override string Hint => "밀기 1 → 케첩 3 → 30초~1분에 누르기";
        protected override string GoodNote() => $"케첩을 {S.KetchupMin * 60:0}초 볶아 진하고 윤기가 돌아요";

        public override void Skip()
        {
            S.Pushed = 1;
            S.Ketchup = 3;
            S.KetchupMin = .75f;
        }

        protected override void Tick(float dt)
        {
            if (Is("cook") && R < dt * 3)
                K.Play(Sfx.Sizzle);
        }

        public override void Art(PixelCanvas a)
        {
            float push = S.Pushed, kc = S.Ketchup;
            if (Is("push") && Acting)
                S.Pushed = T;
            if (Is("ketchup") && Acting)
                S.Ketchup = kc - 1 + T;
            Pan(a, 3, .4f);
            S.Pushed = push;
            S.Ketchup = kc;
            if (!(Is("ketchup") && Acting))
                a.Blit(NpArt.Bottle, BottleAt.x - 8, BottleAt.y - 20);
        }

        public override void ArtTop(PixelCanvas a)
        {
            if (Is("push") && Acting)
                GangDoenjangArt.WoodSpoon(a, PanC.x + 20 - T * 30, PanC.y + 2, .3f);
            if (Is("ketchup") && Acting)
            {
                // Upside down, squeezed: a thick red ribbon.
                float kx = PanC.x + (PanRx - 6) * .38f;
                a.BlitRotated(NpArt.Bottle, kx - 2, PanC.y - 44, 3.14f, -8, -20);
                for (float y = PanC.y - 26; y < PanC.y; y++)
                {
                    a.FillRect(Mathf.Round(kx) - 2, y, 4, 1, KitchenArt.Out, .4f);
                    a.FillRect(Mathf.Round(kx) - 1, y, 2, 1, NpArt.KetchupC);
                }
            }

            if (Done || Acting)
                return;
            if (Is("push") && S.Pushed < 1)
                Arrow(a, PanC.x + 20, PanC.y - 14);
            else if (Is("ketchup") && S.Ketchup < 3)
                Arrow(a, BottleAt.x, BottleAt.y - 26);
        }
    }

    // ====================================================================== 4. 면 · 면수 1~2분 · 남은 버터
    internal sealed class NpTossGame : NpGame
    {
        private static readonly Vector2 ColanderAt = new Vector2(270, 114), CupAt = new Vector2(250, 152), ButterAt = new Vector2(286, 150);

        public NpTossGame(KitchenContext k, NpState s) : base(k, s)
        {
            Before(S, 4);
            S.InPan = S.PastaWater = S.TossMin = S.Butter2 = 0;
            float keep = Mathf.Max(1, S.Reserved);
            Add(new Phase
            {
                Key = "pasta", Label = "면 넣기", Max = 2, Lo = 1, Hi = 1, Zone = "전부", Sound = Sfx.Plop, Act = .55f,
                Set = v => S.InPan = Mathf.Min(1, v), Text = v => v <= 0 ? "아직" : "넣었어요",
                Note = v => "면을 넣지 않았어요"
            });
            Add(new Phase
            {
                Key = "water", Label = "면수 넣기", Max = keep, Lo = Mathf.Min(2, keep), Hi = Mathf.Min(3, keep), Zone = "2~3큰술", Sound = Sfx.Pour, Act = .45f,
                Set = v => S.PastaWater = v, Text = v => $"{v:0}큰술",
                Note = v => v < 2 ? "면수가 모자라 소스가 뻑뻑해요" : "면수가 많아 소스가 묽어요"
            });
            Add(new Phase
            {
                Key = "toss", Label = "버무리기", Kind = PhaseKind.Timed, Max = 3.5f, Lo = 1, Hi = 2, Rate = .3f, Zone = "1~2분", Sound = Sfx.Tick,
                Weight = 2, Shout = "골고루 붉게!", Set = v => S.TossMin = v,
                Text = v => RmState.Mmss(v) + " · " + (v > 2 ? "소스가 졸아 뻑뻑해요" : v >= 1 ? "면이 고루 붉어요" : "아직 하얀 면이 보여요"),
                Note = v => v < 1 ? "덜 버무려 하얀 면이 남았어요" : "너무 볶아 소스가 졸고 면이 뻑뻑해요"
            });
            Add(new Phase
            {
                Key = "butter", Label = "남은 버터", Max = 2, Lo = 1, Hi = 1, Zone = "5g", Sound = Sfx.Sizzle, Act = .5f,
                Set = v => S.Butter2 = v, Text = v => $"{v * 5:0}g",
                Note = v => v < 1 ? "마지막 버터를 빠뜨려 윤기가 없어요" : "버터가 많아 느끼해요"
            });
        }

        protected override string Hint => "면 1 → 면수 2~3 → 1~2분에 누르기 → 버터 1";
        protected override string GoodNote() => $"면수로 풀어 {RmState.Mmss(S.TossMin)} 버무리고 버터로 윤기를 냈어요";

        public override void Skip()
        {
            S.InPan = S.Butter2 = 1;
            S.PastaWater = 2;
            S.TossMin = 1.5f;
        }

        protected override void Tick(float dt)
        {
            if (Is("toss") && R < dt * 3)
                K.Play(Sfx.Sizzle);
        }

        public override void Art(PixelCanvas a)
        {
            float inPan = S.InPan;
            if (Is("pasta") && Acting)
                S.InPan = 0;
            Pan(a, 3, .4f, Is("toss") ? K.Time * 1.2f : S.TossMin);
            S.InPan = inPan;
            if (Reached("toss"))
                TacoGame.Clock(a, ClockAt.x, ClockAt.y, S.TossMin);
            MashArt.Colander(a, ColanderAt.x, ColanderAt.y, 26, 10, 14, c =>
            {
                if (S.InPan <= 0 && !(Is("pasta") && Acting))
                    NpArt.Tangle(c, ColanderAt.x, ColanderAt.y + 1, 20, 7, NpArt.CookedC, 18, 1);
            });
            float left = Mathf.Max(0, S.Reserved - S.PastaWater) / Mathf.Max(1, S.Reserved);
            a.Blit(EggplantArt.Cup(left, true), CupAt.x - 11, CupAt.y - 13);
            SotbapArt.Butter(a, ButterAt.x, ButterAt.y, S.Butter2 > 0 ? 0 : 1);
        }

        public override void ArtTop(PixelCanvas a)
        {
            if (Is("pasta") && Acting)
            {
                float t = T;
                NpArt.Tangle(a, Mathf.Lerp(ColanderAt.x, PanC.x, t), Mathf.Lerp(ColanderAt.y, PanC.y, t) - Mathf.Sin(t * Mathf.PI) * 24, 20, 7, NpArt.CookedC, 18, 1);
            }

            if (Is("toss") && !Done)
                GangDoenjangArt.WoodSpoon(a, PanC.x + Mathf.Cos(K.Time * 4) * 24, PanC.y + Mathf.Sin(K.Time * 4) * 8, .3f);
            if (Is("butter") && Acting)
            {
                float t = T, x = Mathf.Lerp(ButterAt.x, PanC.x, t), y = Mathf.Lerp(ButterAt.y - 4, PanC.y, t) - Mathf.Sin(t * Mathf.PI) * 18;
                a.FillRect(x - 4, y - 3, 8, 6, KitchenArt.Out);
                a.FillRect(x - 3, y - 2, 6, 4, Hex("#f6dc84"));
            }

            if (Done || Acting)
                return;
            if (Is("pasta") && S.InPan < 1)
                Arrow(a, ColanderAt.x, ColanderAt.y - 16);
            else if (Is("water") && S.PastaWater < 2)
                Arrow(a, CupAt.x, CupAt.y - 20);
            else if (Is("butter") && S.Butter2 < 1)
                Arrow(a, ButterAt.x, ButterAt.y - 14);
        }
    }

    // ====================================================================== 5. 포크로 돌돌 담고 파르메산
    internal sealed class NpPlateGame : NpGame
    {
        private static readonly Vector2 PlateC = new Vector2(168, 116), SmallPan = new Vector2(56, 100), ShakerAt = new Vector2(280, 100);

        public NpPlateGame(KitchenContext k, NpState s) : base(k, s)
        {
            Before(S, 5);
            S.Twirls = S.Cheese = 0;
            Add(new Phase
            {
                Key = "twirl", Label = "포크로 돌돌", Max = 7, Lo = 3, Hi = 4, Zone = "3~4번", Sound = Sfx.Stir, Act = .5f,
                Set = v => S.Twirls = v, Text = v => v < 3 ? $"{v:0}번 · 아직 낮아요" : v <= 4 ? $"{v:0}번 · 높고 동그랗게" : $"{v:0}번 · 너무 꽉 감겼어요",
                Note = v => v < 3 ? "덜 말아 접시에 납작하게 퍼졌어요" : "너무 감아 면이 뭉쳤어요"
            });
            Add(new Phase
            {
                Key = "cheese", Label = "파르메산 뿌리기", Max = 6, Lo = 2, Hi = 3, Zone = "2~3번", Sound = Sfx.Salt, Act = .4f,
                Set = v => S.Cheese = v, Text = v => $"{v:0}번",
                OnTap = () => Toss(ShakerAt + new Vector2(-6, 8), PlateC + new Vector2(0, -12), NpArt.CheeseC, 14, 34),
                Note = v => v < 2 ? "파르메산이 거의 안 보여요" : "치즈가 많아 짜요"
            });
        }

        protected override string Hint => "돌돌 3~4 → 파르메산 2~3";
        protected override string GoodNote() => "포크로 돌돌 말아 높게 담고 파르메산을 솔솔";

        public override void Skip()
        {
            S.Twirls = 3;
            S.Cheese = 2;
        }

        public override void Art(PixelCanvas a)
        {
            // The pan set aside, emptied as the noodles move to the plate.
            float moved = Mathf.Clamp01(S.Twirls / 3f);
            EggplantArt.Pan(a, SmallPan.x, SmallPan.y, 40, 15);
            if (moved < 1)
                NpArt.Tangle(a, SmallPan.x, SmallPan.y + 1, 30 * (1 - moved * .7f), 10 * (1 - moved * .7f), NpArt.NoodleColor(S.Coat, S.KetchupCook), 20, 2, 1);
            float twirl = Mathf.Clamp01(S.Twirls / 3.5f), cheese = S.Cheese;
            if (Is("cheese") && Acting)
                S.Cheese = Mathf.Max(0, cheese - 1);
            Served(a, S, PlateC.x, PlateC.y, false, Mathf.Max(.15f, moved), twirl);
            S.Cheese = cheese;
            if (!(Is("cheese") && Acting))
                a.Blit(PulledPorkArt.Jar(NpArt.CheeseC, Hex("#2a6a3a")), ShakerAt.x - 7, ShakerAt.y - 10);
        }

        public override void ArtTop(PixelCanvas a)
        {
            if (Is("twirl") && !Done)
            {
                // The fork standing in the nest, turning.
                float spin = Acting ? T * 6.28f : 0;
                a.BlitRotated(PulledPorkArt.Fork, PlateC.x + Mathf.Sin(spin) * 2, PlateC.y - 8, Mathf.Sin(spin) * .15f, -4.5f, -44);
            }

            if (Is("cheese") && Acting)
                a.BlitRotated(PulledPorkArt.Jar(NpArt.CheeseC, Hex("#2a6a3a")), PlateC.x + 30, PlateC.y - 40, 2.4f + Mathf.Sin(T * 18) * .2f, -7, -10);
            if (Done || Acting)
                return;
            if (Is("cheese") && S.Cheese < 2)
                Arrow(a, ShakerAt.x, ShakerAt.y - 14);
        }
    }
}
