using UnityEngine;
using static FantasyClinaryArk.Px;

namespace FantasyClinaryArk
{
    /// <summary>
    /// One A08 된장술밥 (하츠 레시피). The source lists 집된장, 고추장, 청양고추, 대파, 양파, 우삼겹, 두부, 애호박, 밥, 계란, 물
    /// without amounts, and the order: 우삼겹 fried in a hot pot until its fat runs, 대파 · 양파 in that fat until fragrant,
    /// 된장 · 고추장 fried briefly on 약불, water stirred in with 애호박 · 두부 · 청양고추, boiled a little thicker than a 된장찌개,
    /// rice in and stirred so it does not catch, an egg poured in and not stirred hard, more 대파 and 청양고추 on top.
    /// Decided here: 냄비 달구기 1분~1분 30초 (중불), 우삼겹 150g = 두 줌, 기름 내기 2~3분, 향 볶기 1~2분, 된장 2큰술 ·
    /// 고추장 1큰술, 장 볶기 30초~1분, 물 500ml = 250ml 컵 2번, 풀기 3~5번, 애호박 1/3개 · 두부 1/2모 · 청양고추 1개,
    /// 진하게 끓이기 7~9분 (중불), 밥 1공기, 저으며 끓이기 = 20초에 한 번씩 6~8번 (2분~2분 40초), 계란 1개 3~5번 풀기,
    /// 붓고 30초~1분 둔 뒤 한 번만 살살 뒤적이기, 마무리 대파 한 줌 · 청양고추 1/2개.
    /// </summary>
    internal sealed class SuState
    {
        public float Fire = 2, Hot = 1.2f, Beef = 2, FryMin = 2.5f, Pa = 1, Onion = 1, AromaMin = 1.5f, Doen = 2, Gochu = 1, PasteMin = .75f;
        public float Water = 500, Stirs = 4, Zuc = 1, Tofu = 1, Chili = 1, BoilMin = 8, Rice = 1, RiceStirs = 7, Egg = 1, Beat = 4, Poured = 1, EggMin = .75f, Fold = 1;
        public float PaTop = 1, ChiliTop = 1;
        public System.Action Changed;

        /// <summary>How much fat the 우삼겹 has given up (0-1).</summary>
        public float Render => Beef > 0 ? Mathf.Clamp01(FryMin / 2.5f) * (Hot >= 1 ? 1 : .6f) : 0;

        public float Dissolve => Mathf.Clamp01(Stirs / 3f);

        /// <summary>How far the broth has boiled down: 1 is 'a little thicker than 된장찌개' (7~9 minutes).</summary>
        public float Reduce => Mathf.Clamp01(BoilMin / 8f) + Mathf.Max(0, BoilMin - 9) * .08f;

        /// <summary>The broth left (ml): boiled down, then drunk up by the rice.</summary>
        public float Broth => Mathf.Max(80, Water - BoilMin * 18 - Rice * RiceStirs * 9);

        /// <summary>How loose the rice is in the broth: 6~8 stirs is right; fewer and it clumps and catches, more and it turns to porridge.</summary>
        public static string RiceOf(float stirs) => stirs < 4 ? "밥알이 뭉쳐 바닥에 붙어요" : stirs < 6 ? "밥알이 아직 덜 풀렸어요" : stirs <= 8 ? "밥알이 풀려 자작해요" : "밥이 퍼져 죽 같아요";

        public void Reset()
        {
            Fire = Hot = Beef = FryMin = Pa = Onion = AromaMin = Doen = Gochu = PasteMin = 0;
            Water = Stirs = Zuc = Tofu = Chili = BoilMin = Rice = RiceStirs = Egg = Beat = Poured = EggMin = Fold = PaTop = ChiliTop = 0;
            Changed?.Invoke();
        }

        /// <summary>The result card's one line: the few amounts that make this dish. It has to fit the card (the sim measures it).</summary>
        public string Summary() =>
            $"우삼겹 {RmState.Mmss(FryMin)} · 된장 {Doen:0}큰술 · {BoilMin:0}분 끓임 · 밥 {RmState.Mmss(RiceStirs / 3f)}";
    }

    internal static class Sulbap
    {
        public static PotatoKitchen.CustomCourse Course(Recipe recipe)
        {
            var s = new SuState();
            var course = new PotatoKitchen.CustomCourse
            {
                Dish = "된장술밥",
                Stage = recipe.Id,
                FinishLabel = "완성된 된장술밥 보기",
                GoodLine = "우삼겹 기름에 볶은 된장이라 고소하고 진해. 몽글한 계란에 밥알이 술술 넘어가!",
                BadLine = "음… 국물이 묽거나 밥이 눌었어. 진하게 끓이고, 밥은 저어 가며!",
            };
            s.Changed = () => course.Measure = s.Summary();
            course.Reset = s.Reset;
            course.DrawResult = (art, k) =>
            {
                SuGame.Served(art, s, 90, 86, k.Time);
                k.Parts.Draw(art);
            };
            course.Steps = new[]
            {
                new PotatoKitchen.StepDef
                {
                    Name = "냄비 달구고 우삼겹 기름 내기", Time = 50, Stove = true, Demo = PotatoKitchen.Demo.Tap,
                    Make = k => new SuBeefGame(k, s),
                    Desc = "중불에 빈 냄비를 1분~1분 30초 달궈 눌러요. 우삼겹 150g을 두 줌에 나눠 넣고, 기름이 충분히 나올 때까지 2~3분 볶아 눌러요.",
                    Hint = "달궈지면 누르기 → 우삼겹 2 → 2~3분에 누르기", Clue = "원문 1 · 냄비를 달군 뒤 우삼겹을 볶아 기름을 낸다"
                },
                new PotatoKitchen.StepDef
                {
                    Name = "우삼겹 기름에 대파 · 양파", Time = 40, Stove = true, Demo = PotatoKitchen.Demo.Tap,
                    Make = k => new SuAromaGame(k, s),
                    Desc = "송송 썬 대파 반 대(한 줌)와 채 썬 양파 1/2개를 넣고, 향이 올라올 때까지 1~2분 볶아 눌러요.",
                    Hint = "대파 1 → 양파 1 → 1~2분에 누르기", Clue = "원문 2 · 우삼겹 기름에 대파와 양파를 볶는다"
                },
                new PotatoKitchen.StepDef
                {
                    Name = "약불에서 된장 · 고추장 짧게", Time = 40, Stove = true, Demo = PotatoKitchen.Demo.Tap,
                    Make = k => new SuPasteGame(k, s),
                    Desc = "불을 한 칸 줄여 약불로 맞춰요. 집된장 2큰술, 고추장 1큰술을 넣고 30초~1분만 짧게 볶아 구수한 향을 올려요. 오래 볶으면 된장이 타요.",
                    Hint = "불 1칸 줄이기 → 된장 2 → 고추장 1 → 30초~1분에 누르기", Clue = "원문 3 · 약불에서 집된장과 고추장을 짧게 볶는다"
                },
                new PotatoKitchen.StepDef
                {
                    Name = "물 붓고 애호박 · 두부 · 고추", Time = 55, Stove = true, Demo = PotatoKitchen.Demo.Tap,
                    Make = k => new SuWaterGame(k, s),
                    Desc = "물 500ml(250ml 컵 2번)를 붓고 3~5번 저어 장을 풀어요. 애호박 1/3개, 두부 1/2모, 청양고추 1개를 넣어요.",
                    Hint = "물 2 → 3~5번 풀기 → 애호박 1 → 두부 1 → 고추 1", Clue = "원문 4 · 물을 붓고 풀어 애호박, 두부, 청양고추"
                },
                new PotatoKitchen.StepDef
                {
                    Name = "된장찌개보다 진하게 끓이기", Time = 45, Stove = true, Demo = PotatoKitchen.Demo.Tap,
                    Make = k => new SuBoilGame(k, s),
                    Desc = "불을 한 칸 올려 중불로 맞춰요. 국물이 일반 된장찌개보다 조금 진해질 때까지 7~9분 끓이고 눌러요.",
                    Hint = "불 1칸 올리기 → 7~9분에 누르기", Clue = "원문 5 · 된장찌개보다 국물이 조금 진하게"
                },
                new PotatoKitchen.StepDef
                {
                    Name = "밥 넣고 저어 가며 끓이기", Time = 45, Stove = true, Demo = PotatoKitchen.Demo.Tap,
                    Make = k => new SuRiceGame(k, s),
                    Desc = "밥 1공기를 넣어요. 바닥에 눌어붙지 않게 20초에 한 번씩 저어요. 6~8번(2분~2분 40초) 저으면 밥알이 풀려 자작해져요.",
                    Hint = "밥 1 → 6~8번 젓기", Clue = "원문 6 · 밥을 넣고 눌어붙지 않게 저어 가며 끓인다"
                },
                new PotatoKitchen.StepDef
                {
                    Name = "계란 풀어 넣고 살살 익히기", Time = 50, Stove = true, Demo = PotatoKitchen.Demo.Tap,
                    Make = k => new SuEggGame(k, s),
                    Desc = "계란 1개를 그릇에 깨서 3~5번 풀어요. 냄비에 둘러 붓고 30초~1분 그대로 둔 뒤 눌러요. 세게 젓지 않고 한 번만 살살 뒤적여요.",
                    Hint = "계란 1 → 3~5번 풀기 → 30초~1분에 누르기 → 1번 뒤적이기", Clue = "원문 7 · 계란을 풀어 넣고 너무 세게 젓지 않은 채 익힌다"
                },
                new PotatoKitchen.StepDef
                {
                    Name = "불 끄고 대파 · 청양고추 올리기", Time = 40, Stove = true, Demo = PotatoKitchen.Demo.Tap,
                    Make = k => new SuTopGame(k, s),
                    Desc = "불을 두 칸 내려 꺼요. 송송 썬 대파 한 줌과 청양고추 1/2개를 조금 더 올려요.",
                    Hint = "불 2칸 끄기 → 대파 1 → 고추 1", Clue = "원문 8 · 대파와 청양고추를 조금 더 올려 마무리"
                }
            };
            course.Measure = s.Summary();
            return course;
        }
    }

    // ====================================================================== art
    /// <summary>
    /// A08 된장술밥 in a stainless two-handled 냄비: curled slices of 우삼겹 frying out their fat, 대파 rings and onion,
    /// 된장 and 고추장 fried in the fat, a brown broth that boils down, rice grains loosening into it, soft folds of egg.
    /// </summary>
    internal static class SuArt
    {
        private static readonly Color32 Out = KitchenArt.Out;
        public static readonly Color32 BeefRed = Hex("#c03a44"), FatC = Hex("#f6e8e0"), BeefDone = Hex("#7a4632"), FatDone = Hex("#f0d49a"),
            WaterC = Hex("#c8d4d4"), BrothC = Hex("#9a5a26"), RiceC = Hex("#f4f0e6"), OilC = Hex("#f0b030");

        private static Color32 Shade(Color32 c, float l, int x, int y) => DongpoArt.Shade(c, l, x, y);
        private static float C01(float v) => Mathf.Clamp01(v);

        public static Color32 BrothColor(SuState s)
        {
            float paste = C01((s.Doen / 2) * Mathf.Lerp(.4f, 1, s.Dissolve));
            Color32 c = Mix(WaterC, BrothC, paste * .85f);
            c = Mix(c, GangDoenjangArt.Gochu, C01(s.Gochu) * .18f);
            c = Mix(c, Hex("#6a3a14"), C01(s.Reduce) * .25f);
            // Rice clouds the broth with starch.
            return Mix(c, Hex("#d8b890"), C01(s.Rice * s.RiceStirs / 8f) * .2f);
        }

        private static Vector2 Spot(float cx, float cy, float rx, float ry, int n, float spread)
        {
            float ang = Hash(n, 13) * Mathf.PI * 2, d = Mathf.Sqrt(Hash(17, n)) * spread;
            return new Vector2(Mathf.Round(cx + Mathf.Cos(ang) * d * rx), Mathf.Round(cy + Mathf.Sin(ang) * d * ry));
        }

        /// <summary>
        /// A curled slice of 우삼겹: red meat run through with white fat in wavy streaks, going grey-brown with golden,
        /// crisp-edged fat as it fries.
        /// </summary>
        public static void Beef(PixelCanvas a, float cx, float cy, float cook, int seed, float scale = 1)
        {
            if (ScenarioNextArt.Is(a, "A08"))
            {
                ScenarioNextArt.Piece(a, "A08/01_beef_raw", "A08/02_beef_cooked", cook, cx, cy, 14 * scale, 7 * scale, 1, (Hash(seed, 3) - .5f) * 1.2f);
                return;
            }
            float c01 = C01(cook);
            float rx = 7 * scale, ry = 3 * scale, ang = (Hash(seed, 3) - .5f) * 1.2f;
            float ca = Mathf.Cos(ang), sa = Mathf.Sin(ang);
            Color32 meat = Mix(BeefRed, BeefDone, c01), fat = Mix(FatC, FatDone, c01);
            for (int y = Mathf.FloorToInt(cy - rx - 1); y <= cy + rx + 1; y++)
            for (int x = Mathf.FloorToInt(cx - rx - 2); x <= cx + rx + 2; x++)
            {
                float dx = x + .5f - cx, dy = y + .5f - cy;
                float u = dx * ca + dy * sa, v = -dx * sa + dy * ca;
                // A ruffled edge, as a thin slice curls in the pan.
                float edge = 1 + Mathf.Sin(u * 1.4f + seed) * .12f;
                float e = Sq(u / rx) + Sq(v / ry);
                if (e > edge * 1.3f)
                    continue;
                if (e > edge)
                {
                    a.Blend(x, y, Out, .8f);
                    continue;
                }

                bool streak = Mathf.Abs(Mathf.Sin(v * 1.6f + Mathf.Sin(u * .8f + seed) * 1.6f)) < .4f;
                Color32 c = streak ? fat : meat;
                float light = .78f - v / ry * .12f + (Vn(x / 2f + seed, y / 2f) - .5f) * .14f;
                if (c01 > .6f && e > edge * .75f)
                    c = Mix(c, Hex("#5a3020"), (c01 - .6f) * 1.2f);
                a.Blend(x, y, Shade(c, light, x, y));
            }
        }

        /// <summary>
        /// A stainless two-handled 냄비 from the front and above: a rolled rim, straight brushed sides, black loop
        /// handles. <paramref name="inside"/> draws into the mouth (centre cy, <c>rx - 3</c>, <c>ry - 2.5</c>).
        /// </summary>
        public static void Pot(PixelCanvas a, float cx, float cy, float rx, float ry, float depth, System.Action<PixelCanvas> inside = null)
        {
            for (int sd = -1; sd <= 1; sd += 2)
            {
                float hx = cx + sd * (rx + 4);
                a.FillRect(hx - 6, cy + 2, 12, 8, Out);
                a.FillRect(hx - 5, cy + 3, 10, 6, Hex("#2a2622"));
                a.FillRect(hx - 5, cy + 3, 10, 1, Hex("#4a4440"));
                a.FillRect(hx - 2, cy + 5, 4, 2, Out);
            }

            for (int y = Mathf.FloorToInt(cy - ry - 1); y <= cy + ry + depth + 1; y++)
            for (int x = Mathf.FloorToInt(cx - rx - 1); x <= cx + rx + 1; x++)
            {
                float nx = (x + .5f - cx) / rx, e = nx * nx + Sq((y + .5f - cy) / ry);
                bool body = e <= 1 || y >= cy && Mathf.Abs(nx) <= 1 && (y + .5f <= cy + depth || nx * nx + Sq((y + .5f - cy - depth) / ry) <= 1);
                if (!body)
                {
                    float ox = (x + .5f - cx) / (rx + 1.2f);
                    bool near = ox * ox + Sq((y + .5f - cy) / (ry + 1.2f)) <= 1 ||
                                y >= cy && Mathf.Abs(ox) <= 1 && (y + .5f <= cy + depth || ox * ox + Sq((y + .5f - cy - depth) / (ry + 1.2f)) <= 1);
                    if (near)
                        a.Blend(x, y, Out);
                    continue;
                }

                float ei = Sq((x + .5f - cx) / (rx - 3)) + Sq((y + .5f - cy - 1) / (ry - 2.5f));
                float light;
                if (ei <= 1)
                    light = .2f + (y - cy) / ry * .14f - nx * .08f;
                else if (e <= 1)
                    light = .9f - nx * .25f;
                else
                {
                    light = .54f - nx * .34f + (Mathf.Abs(nx + .5f) < .06f ? .26f : 0) - (y - cy) / (ry + depth) * .14f;
                    if (Mathf.Abs(y - (cy + ry * .5f + 2)) < .6f)
                        light -= .16f;
                    // Brushed steel: faint vertical streaks.
                    if (Hash(x, 3) < .2f)
                        light += .05f;
                }

                a.Blend(x, y, Sh(KitchenArt.Steel, light, x, y));
            }

            inside?.Invoke(a);
        }

        /// <summary>
        /// What is in the pot: rendered fat on the bottom, the 우삼겹, onion and 대파, the paste; once there is water a
        /// brown broth at its level with the vegetables, tofu and chili, rice grains loosening into it, and the egg.
        /// </summary>
        public static void Contents(PixelCanvas a, float cx, float cy, float rx, float ry, SuState s, float boil, float time, float pasteFry = 0, float portion = 1)
        {
            bool wet = s.Water > 0;
            Color32 broth = BrothColor(s);
            float level = wet ? C01(s.Broth / 500f) * portion : 0;
            float lrx = rx * (wet ? .8f + .2f * level : .72f), lry = ry * (wet ? .8f + .2f * level : .72f), ly = cy + (wet ? (1 - level) * 4 : 5);
            if (!wet)
            {
                // The bare bottom: dull steel, glossed gold where the fat has run.
                for (int y = Mathf.FloorToInt(ly - lry); y <= ly + lry; y++)
                for (int x = Mathf.FloorToInt(cx - lrx); x <= cx + lrx; x++)
                {
                    float e = Sq((x + .5f - cx) / lrx) + Sq((y + .5f - ly) / lry);
                    if (e > 1)
                        continue;
                    if (s.Render > 0 && e < .3f + s.Render * .7f)
                    {
                        bool glint = Vn(x / 2.2f + time * .8f, y / 1.5f) > .8f;
                        a.Blend(x, y, glint ? Hex("#fff6c8") : Mix(OilC, Hex("#c07818"), e), glint ? .75f : .5f * s.Render);
                    }
                }
            }
            else
            {
                for (int y = Mathf.FloorToInt(ly - lry); y <= ly + lry; y++)
                for (int x = Mathf.FloorToInt(cx - lrx); x <= cx + lrx; x++)
                {
                    float e = Sq((x + .5f - cx) / lrx) + Sq((y + .5f - ly) / lry);
                    if (e > 1)
                        continue;
                    float n = Vn(x / 4f + time * .25f, y / 2.5f);
                    Color32 c = Shade(Mix(broth, Hex("#5a3416"), (n - .5f) * .3f), .62f - (y - ly) / lry * .06f - (e > .85f ? .08f : 0), x, y);
                    // Beads of the 우삼겹 fat floating on top.
                    if (s.Render > 0 && Hash(x * 5, y * 3) < .025f * s.Render)
                        c = Mix(c, OilC, .7f);
                    a.Blend(x, y, c);
                }
            }

            float cook = C01(s.FryMin / 2.5f);
            var pieces = new System.Collections.Generic.List<(Vector2 p, int kind, int seed)>();
            for (int i = 0; i < Mathf.RoundToInt(Mathf.Min(3, s.Beef) * 5); i++)
                pieces.Add((Spot(cx, ly, lrx, lry, i, .75f), 0, i));
            if (s.Onion > 0)
                for (int i = 0; i < 9; i++)
                    pieces.Add((Spot(cx, ly, lrx, lry, 40 + i, .78f), 1, i));
            if (s.Zuc > 0)
                for (int i = 0; i < 7; i++)
                    pieces.Add((Spot(cx, ly, lrx, lry, 80 + i, .76f), 2, i));
            if (s.Tofu > 0)
                for (int i = 0; i < 7; i++)
                    pieces.Add((Spot(cx, ly, lrx, lry, 120 + i, .7f), 3, i));
            pieces.Sort((p, q) => p.p.y.CompareTo(q.p.y));
            float under = wet ? .25f : 0;
            Color32 tint = wet ? broth : OilC;
            foreach (var (p, kind, seed) in pieces)
                switch (kind)
                {
                    case 0:
                        Beef(a, p.x, p.y, cook + s.AromaMin * .1f, seed);
                        if (wet)
                            a.Blend((int)p.x, (int)p.y + 2, broth, under);
                        break;
                    case 1:
                        DjArt.OnionBit(a, p.x, p.y, C01(s.AromaMin / 1.5f) + (wet ? .5f : 0), tint, seed);
                        break;
                    case 2:
                        DjArt.HalfMoon(a, p.x, p.y, 4, C01(s.BoilMin / 6f), broth, seed);
                        break;
                    default:
                        DjArt.TofuCube(a, p.x - 3, p.y - 3, broth, seed);
                        break;
                }

            // The paste fried in the fat: lumps going darker and glossy, still visible until the water goes in.
            if (s.Doen > 0 && !wet)
                for (int i = 0; i < Mathf.RoundToInt(Mathf.Min(4, s.Doen) * 1.5f); i++)
                    GangDoenjangArt.Dollop(a, cx - 10 + (Hash(i, 71) - .5f) * lrx, ly + (Hash(73, i) - .5f) * lry * .8f,
                        Mix(GangDoenjangArt.Paste, Hex("#5a3010"), C01(pasteFry) * .35f), 1, 1.1f);
            if (s.Gochu > 0 && !wet)
                GangDoenjangArt.Dollop(a, cx + 12, ly + 1, Mix(GangDoenjangArt.Gochu, Hex("#5a1a10"), C01(pasteFry) * .3f), 1, .9f);
            if (wet && s.Dissolve < 1)
                for (int i = 0; i < Mathf.RoundToInt((1 - s.Dissolve) * 3); i++)
                    GangDoenjangArt.Dollop(a, cx - 10 + i * 9, ly + (Hash(73, i) - .5f) * lry * .6f, GangDoenjangArt.Paste, 1 - s.Dissolve, .9f);

            // Rice: grains spreading through the broth the more it is stirred.
            if (s.Rice > 0 && wet)
            {
                float loose = C01(s.RiceStirs / 7f);
                int n = Mathf.RoundToInt(220 * Mathf.Min(1.5f, s.Rice));
                for (int i = 0; i < n; i++)
                {
                    float spread = Mathf.Lerp(.32f, .82f, loose);
                    Vector2 p = Spot(cx - 4, ly, lrx, lry, 700 + i, spread);
                    Color32 g = Mix(RiceC, broth, .15f + loose * .25f);
                    a.Blend((int)p.x, (int)p.y, Shade(g, Hash(i, 9) < .3f ? .62f : .86f, (int)p.x, (int)p.y));
                    if (Hash(i, 11) < .5f)
                        a.Blend((int)p.x + 1, (int)p.y, Shade(g, .74f, (int)p.x, (int)p.y));
                }
            }

            if (s.Chili > 0 && wet)
                for (int i = 0; i < Mathf.RoundToInt(6 * Mathf.Min(3, s.Chili)); i++)
                {
                    Vector2 p = Spot(cx, ly, lrx, lry, 260 + i, .72f);
                    GangDoenjangArt.ChiliRing(a, p.x - 1, p.y - 1);
                }

            // The egg in soft folds (broken into shreds if it was stirred hard).
            if (s.Poured > 0)
            {
                float set = C01(s.EggMin / .5f), fine = C01((s.Fold - 1) / 2f);
                int n = fine > .3f ? 14 : 6;
                for (int i = 0; i < n; i++)
                {
                    Vector2 p = Spot(cx + 2, ly - 1, lrx, lry, 820 + i, .58f);
                    EggFold(a, p.x, p.y, fine > .3f ? 2.5f : 5.5f, set, broth, i);
                }
            }

            if (s.Pa > 0)
                for (int i = 0; i < Mathf.RoundToInt(14 * Mathf.Min(2, s.Pa)); i++)
                {
                    Vector2 p = Spot(cx, ly, lrx, lry, 200 + i, .8f);
                    OchazukeArt.Ring(a, p.x - 1, p.y - 1, i);
                }

            if (s.PaTop > 0)
                for (int i = 0; i < Mathf.RoundToInt(16 * Mathf.Min(2, s.PaTop)); i++)
                {
                    Vector2 p = Spot(cx, ly - 1, lrx, lry, 900 + i, .5f);
                    OchazukeArt.Ring(a, p.x - 1, p.y - 1, i + 40);
                }

            if (s.ChiliTop > 0)
                for (int i = 0; i < Mathf.RoundToInt(5 * Mathf.Min(3, s.ChiliTop)); i++)
                {
                    Vector2 p = Spot(cx + 3, ly - 1, lrx, lry, 950 + i, .45f);
                    GangDoenjangArt.ChiliRing(a, p.x - 1, p.y - 1);
                }

            if (boil > 0 && wet)
                GangDoenjangArt.Bubbles(a, cx, ly, lrx, lry, boil, s.Rice > 0 ? .8f : C01(s.Reduce - .5f), broth, time);
            else if (boil > 0 && s.Render > 0)
                for (int i = 0; i < 10 * boil; i++)
                {
                    // Fat spitting round the meat.
                    Vector2 p = Spot(cx, ly, lrx, lry, Mathf.FloorToInt(time * 7) * 13 + i, .7f);
                    a.Blend((int)p.x, (int)p.y, Hex("#fff4c8"), .8f);
                }
        }

        /// <summary>
        /// A soft fold of egg set in the broth: a lumpy patch of yellow streaked with white, see-through and runny at
        /// first, opaque and puffed once set.
        /// </summary>
        public static void EggFold(PixelCanvas a, float cx, float cy, float r, float set, Color32 broth, int seed)
        {
            if (ScenarioNextArt.Is(a, "A08"))
            {
                ScenarioNextArt.Piece(a, "A08/07_egg_raw", "A08/08_egg_cooked", set, cx, cy, r * 3, r * 1.5f, .6f + set * .4f, (Hash(seed, 7) - .5f) * 1.3f, broth, (1 - set) * .35f);
                return;
            }
            for (int y = Mathf.FloorToInt(cy - r); y <= cy + r; y++)
            for (int x = Mathf.FloorToInt(cx - r * 1.6f); x <= cx + r * 1.6f; x++)
            {
                float e = Sq((x + .5f - cx) / (r * 1.5f)) + Sq((y + .5f - cy) / (r * .75f));
                float edge = .75f + Vn(x / 2f + seed * 7, y / 1.6f) * .5f;
                if (e > edge)
                    continue;
                bool white = Vn(x / 2.5f + seed * 3, y / 1.2f + 9) > .62f;
                Color32 c = white ? TteokgukArt.WhiteC : TteokgukArt.YolkC;
                float light = .86f - (y - cy) / r * .12f - (e > edge * .7f ? .14f : 0);
                a.Blend(x, y, Shade(Mix(c, broth, (1 - set) * .35f), light, x, y), .6f + set * .4f);
            }
        }

        /// <summary>A plate of thin 우삼겹 slices curled up as they come from the shop.</summary>
        public static void BeefPlate(PixelCanvas a, float cx, float cy, int left)
        {
            EggplantArt.Plate(a, cx, cy, 26, 11);
            for (int i = 0; i < left * 5; i++)
                Beef(a, cx - 12 + (i % 4) * 8 + (i / 4) % 2 * 3, cy - 5 + (i / 4) * 4, 0, i + 2);
        }

        /// <summary>A rice bowl (공기) heaped with white rice; <paramref name="gone"/> leaves it empty.</summary>
        public static void RiceBowl(PixelCanvas a, float cx, float cy, bool gone)
        {
            RamenArt.Bowl(a, cx, cy, 18, 7, 11, c =>
            {
                if (!gone)
                    SotbapArt.Grains(c, cx, cy + 1, 15, 5, RiceC, 5);
            });
        }
    }

    // ====================================================================== games
    internal abstract class SuGame : PhaseGame
    {
        protected readonly SuState S;
        protected static readonly Vector2 PotC = new Vector2(144, 98), ClockAt = new Vector2(36, 82), KnobAt = new Vector2(36, 150);
        protected const float Rx = 50, Ry = 19, Depth = 30;
        protected static readonly string[] FireName = { "꺼짐", "약불", "중불", "중강불", "센불" };

        protected SuGame(KitchenContext k, SuState s) : base(k) => S = s;

        protected override void Commit() => S.Changed?.Invoke();

        protected static float SurfaceY => PotC.y + 3;

        /// <summary>Fills in what the steps before <paramref name="step"/> would have put in, when they were skipped.</summary>
        protected static void Before(SuState s, int step)
        {
            if (step > 1 && s.Beef <= 0)
            {
                s.Fire = 2;
                s.Hot = 1.2f;
                s.Beef = 2;
                s.FryMin = 2.5f;
            }

            if (step > 2 && s.Pa <= 0)
            {
                s.Pa = s.Onion = 1;
                s.AromaMin = 1.5f;
            }

            if (step > 3 && s.Doen <= 0)
            {
                s.Fire = 1;
                s.Doen = 2;
                s.Gochu = 1;
                s.PasteMin = .75f;
            }

            if (step > 4 && s.Water <= 0)
            {
                s.Water = 500;
                s.Stirs = 4;
                s.Zuc = s.Tofu = s.Chili = 1;
            }

            if (step > 5 && s.BoilMin <= 0)
            {
                s.Fire = 2;
                s.BoilMin = 8;
            }

            if (step > 6 && s.Rice <= 0)
            {
                s.Rice = 1;
                s.RiceStirs = 7;
            }

            if (step > 7 && s.Poured <= 0)
            {
                s.Egg = 1;
                s.Beat = 4;
                s.Poured = 1;
                s.EggMin = .75f;
                s.Fold = 1;
            }
        }

        protected int Level => Mathf.Clamp(Mathf.RoundToInt(S.Fire), 0, 4);

        /// <summary>The 냄비 on the burner with what is in it.</summary>
        protected void Pot(PixelCanvas a, int fire, float boil, float pasteFry = 0)
        {
            PuddingArt.Burner(a, PotC.x, PotC.y + Depth - 10, Rx - 8, Ry - 4, fire > 0, K.Time);
            SuArt.Pot(a, PotC.x, PotC.y, Rx, Ry, Depth, c => SuArt.Contents(c, PotC.x, PotC.y + 1, Rx - 5, Ry - 4, S, boil, K.Time, pasteFry));
            if (boil > .3f && S.Water > 0)
                JokbalTacoArt.Steam(a, PotC.x - 10, PotC.y - 22, 52, boil, K.Time);
            KimchiJeonArt.Knob(a, KnobAt.x, KnobAt.y, fire);
        }

        public static void Served(PixelCanvas a, SuState s, float cx, float cy, float time)
        {
            // Straight to the table in the pot, on a wooden trivet.
            a.FillRect(cx - 84, cy + 42, 168, 9, KitchenArt.Out);
            a.FillRect(cx - 83, cy + 43, 166, 7, Hex("#8a5a34"));
            a.FillRect(cx - 83, cy + 43, 166, 1, Hex("#b07a4a"));
            SuArt.Pot(a, cx, cy, 72, 26, 34, c => SuArt.Contents(c, cx, cy + 1, 67, 22, s, .3f, time));
            JokbalTacoArt.Steam(a, cx - 12, cy - 26, 64, 1, time);
        }
    }

    // ====================================================================== 1. 달구고 우삼겹 기름 내기
    internal sealed class SuBeefGame : SuGame
    {
        private static readonly Vector2 PlateAt = new Vector2(266, 142);

        public SuBeefGame(KitchenContext k, SuState s) : base(k, s)
        {
            S.Reset();
            S.Fire = 2;
            Add(new Phase
            {
                Key = "hot", Label = "냄비 달구기", Kind = PhaseKind.Timed, Max = 3, Lo = 1, Hi = 1.5f, Rate = .3f, Zone = "1분~1분 30초", Sound = Sfx.Tick,
                Set = v => S.Hot = v, Shout = "달궈졌어요!",
                Text = v => RmState.Mmss(v) + " · " + (v > 1.5f ? "바닥이 너무 달궈져 연기가 나요" : v >= 1 ? "손을 대면 열기가 훅 올라와요" : "냄비가 아직 미지근해요"),
                Note = v => v < 1 ? "덜 달궈진 냄비라 고기가 붙고 기름이 덜 나요" : "냄비가 너무 달궈져 고기 겉이 타요"
            });
            Add(new Phase
            {
                Key = "beef", Label = "우삼겹 넣기", Max = 4, Lo = 2, Hi = 2, Zone = "150g", Sound = Sfx.Sizzle, Act = .5f,
                Set = v => S.Beef = v, Text = v => $"{v * 75:0}g",
                Note = v => v < 2 ? "우삼겹이 모자라 기름이 덜 나요" : "우삼겹이 많아 국물이 느끼해요"
            });
            Add(new Phase
            {
                Key = "fry", Label = "기름 내기", Kind = PhaseKind.Timed, Max = 5, Lo = 2, Hi = 3, Rate = .45f, Zone = "2~3분", Sound = Sfx.Tick,
                Weight = 2, Shout = "기름이 충분해요!", Set = v => S.FryMin = v,
                Text = v => RmState.Mmss(v) + " · " + (v > 3 ? "고기가 바싹 말라요" : v >= 2 ? "기름이 자작하게 나왔어요" : v > .8f ? "기름이 조금씩 나와요" : "고기가 아직 빨개요"),
                Note = v => v < 2 ? "기름이 덜 나 된장 볶을 기름이 모자라요" : "너무 오래 볶아 고기가 질겨졌어요"
            });
        }

        protected override string Hint => "달궈지면 누르기 → 우삼겹 2 → 2~3분에 누르기";
        protected override string GoodNote() => $"달군 냄비에 우삼겹을 {RmState.Mmss(S.FryMin)} 볶아 기름을 냈어요";

        protected override void Tick(float dt)
        {
            if (Is("fry") && R < dt * 3)
                K.Play(Sfx.Sizzle);
        }

        public override void Skip()
        {
            S.Fire = 2;
            S.Hot = 1.2f;
            S.Beef = 2;
            S.FryMin = 2.5f;
        }

        public override void Art(PixelCanvas a)
        {
            float beef = S.Beef;
            if (Is("beef") && Acting)
                S.Beef = Mathf.Max(0, S.Beef - 1);
            Pot(a, 2, S.Beef > 0 ? .6f + S.Render * .4f : 0);
            S.Beef = beef;
            // Heat shimmer over the empty pot as it gets hot.
            if (S.Beef <= 0 && S.Hot > .5f)
                for (int i = 0; i < 6; i++)
                {
                    float x = PotC.x - 24 + i * 10, y = PotC.y - 6 - (K.Time * 14 + i * 7) % 18;
                    a.Blend(Mathf.RoundToInt(x + Mathf.Sin(K.Time * 4 + i) * 2), Mathf.RoundToInt(y), Hex("#ffffff"), .25f * Mathf.Min(1, S.Hot));
                }

            if (Reached("hot"))
                TacoGame.Clock(a, ClockAt.x, ClockAt.y, Is("hot") ? S.Hot : S.FryMin);
            SuArt.BeefPlate(a, PlateAt.x, PlateAt.y, Mathf.Max(0, 2 - Mathf.RoundToInt(S.Beef)));
        }

        public override void ArtTop(PixelCanvas a)
        {
            if (Is("beef") && Acting)
            {
                float t = T;
                for (int i = 0; i < 5; i++)
                {
                    float x = Mathf.Lerp(PlateAt.x - 12 + (i % 4) * 8, PotC.x - 20 + i * 10, t);
                    float y = Mathf.Lerp(PlateAt.y - 5, SurfaceY + 2, t) - Mathf.Sin(t * Mathf.PI) * 24;
                    SuArt.Beef(a, x, y, 0, i + 2);
                }
            }

            if (Done || Acting)
                return;
            if (Is("beef") && S.Beef < 2)
                Arrow(a, PlateAt.x, PlateAt.y - 14);
        }
    }

    // ====================================================================== 2. 대파 · 양파 향 내기
    internal sealed class SuAromaGame : SuGame
    {
        private static readonly Vector2 PaAt = new Vector2(266, 104), OnionAt = new Vector2(266, 146);

        public SuAromaGame(KitchenContext k, SuState s) : base(k, s)
        {
            Before(S, 2);
            S.Pa = S.Onion = S.AromaMin = 0;
            Add(new Phase
            {
                Key = "pa", Label = "대파 넣기", Max = 3, Lo = 1, Hi = 1, Zone = "반 대", Sound = Sfx.Sizzle, Act = .45f,
                Set = v => S.Pa = v, Text = v => v <= 0 ? "아직" : $"{v * .5f:0.#}대",
                OnTap = () => Toss(PaAt + new Vector2(0, -4), new Vector2(PotC.x - 6, SurfaceY + 2), OchazukeArt.ScallionC, 16, 40),
                Note = v => v < 1 ? "대파를 빠뜨려 파기름 향이 없어요" : "대파가 많아 매운 향이 세요"
            });
            Add(new Phase
            {
                Key = "onion", Label = "양파 넣기", Max = 3, Lo = 1, Hi = 1, Zone = "1/2개", Sound = Sfx.Sizzle, Act = .5f,
                Set = v => S.Onion = v, Text = v => v <= 0 ? "아직" : $"{v * .5f:0.#}개",
                Note = v => v < 1 ? "양파를 빠뜨려 단맛이 없어요" : "양파가 많아 국물이 달아요"
            });
            Add(new Phase
            {
                Key = "fry", Label = "향 내기", Kind = PhaseKind.Timed, Max = 4, Lo = 1, Hi = 2, Rate = .35f, Zone = "1~2분", Sound = Sfx.Tick,
                Weight = 2, Shout = "향이 올라와요!", Set = v => S.AromaMin = v,
                Text = v => RmState.Mmss(v) + " · " + (v > 2 ? "대파가 타기 시작해요" : v >= 1 ? "고소한 향이 올라와요" : "아직 생 냄새가 나요"),
                Note = v => v < 1 ? "향이 오르기 전에 멈췄어요" : "너무 볶아 대파가 탔어요"
            });
        }

        protected override string Hint => "대파 1 → 양파 1 → 1~2분에 누르기";
        protected override string GoodNote() => $"우삼겹 기름에 대파 · 양파를 {RmState.Mmss(S.AromaMin)} 볶았어요";

        protected override void Tick(float dt)
        {
            if (Is("fry") && R < dt * 2.5f)
                K.Play(Sfx.Sizzle);
        }

        public override void Skip()
        {
            S.Pa = S.Onion = 1;
            S.AromaMin = 1.5f;
        }

        public override void Art(PixelCanvas a)
        {
            float onion = S.Onion;
            if (Is("onion") && Acting)
                S.Onion = 0;
            Pot(a, 2, .8f);
            S.Onion = onion;
            if (Reached("fry"))
                TacoGame.Clock(a, ClockAt.x, ClockAt.y, S.AromaMin);
            GangDoenjangArt.PaDish(a, PaAt.x, PaAt.y, S.Pa <= 0, false);
            DjArt.OnionPlate(a, OnionAt.x, OnionAt.y, S.Onion > 0);
        }

        public override void ArtTop(PixelCanvas a)
        {
            if (Is("onion") && Acting)
            {
                float t = T;
                for (int i = 0; i < 9; i++)
                {
                    float x = Mathf.Lerp(OnionAt.x - 10 + (i % 3) * 8, PotC.x - 14 + (i % 3) * 12, t), y = Mathf.Lerp(OnionAt.y - 4 + (i / 3) * 3, SurfaceY + (i / 3) * 3, t) - Mathf.Sin(t * Mathf.PI) * 24;
                    DjArt.OnionBit(a, x, y, 0, GangDoenjangArt.OnionC, i);
                }
            }

            if (Done || Acting)
                return;
            if (Is("pa") && S.Pa < 1)
                Arrow(a, PaAt.x, PaAt.y - 16);
            else if (Is("onion") && S.Onion < 1)
                Arrow(a, OnionAt.x, OnionAt.y - 14);
        }
    }

    // ====================================================================== 3. 약불 된장 · 고추장
    internal sealed class SuPasteGame : SuGame
    {
        private static readonly Vector2 DoenAt = new Vector2(256, 146), GochuAt = new Vector2(294, 122);

        public SuPasteGame(KitchenContext k, SuState s) : base(k, s)
        {
            Before(S, 3);
            S.Doen = S.Gochu = S.PasteMin = 0;
            S.Fire = 2;
            Add(new Phase
            {
                Key = "fire", Label = "불 줄이기", Max = 2, Lo = 1, Hi = 1, Zone = "약불", Sound = Sfx.Tick, Act = .3f,
                Set = v => S.Fire = 2 - v, Text = v => FireName[Mathf.Clamp(2 - Mathf.RoundToInt(v), 0, 4)],
                Note = v => v < 1 ? "중불 그대로라 된장이 금방 타요" : "불을 꺼 버려 장이 볶이지 않아요"
            });
            Add(new Phase
            {
                Key = "doen", Label = "집된장 넣기", Max = 4, Lo = 2, Hi = 2, Zone = "2큰술", Sound = Sfx.Plop, Act = .55f,
                Set = v => S.Doen = v, Text = v => $"{v:0}큰술",
                Note = v => v < 2 ? "된장이 모자라 국물이 밍밍해요" : "된장이 많아 짜고 텁텁해요"
            });
            Add(new Phase
            {
                Key = "gochu", Label = "고추장 넣기", Max = 3, Lo = 1, Hi = 1, Zone = "1큰술", Sound = Sfx.Plop, Act = .55f,
                Set = v => S.Gochu = v, Text = v => $"{v:0}큰술",
                Note = v => v < 1 ? "고추장을 빠뜨렸어요" : "고추장이 많아 된장 맛을 덮어요"
            });
            Add(new Phase
            {
                Key = "fry", Label = "짧게 볶기", Kind = PhaseKind.Timed, Max = 2, Lo = .5f, Hi = 1, Rate = .16f, Zone = "30초~1분", Sound = Sfx.Tick,
                Weight = 2, Shout = "구수해요!", Set = v => S.PasteMin = v,
                Text = v => $"{v * 60:0}초 · " + (v > 1 ? "된장이 눌어 탄내가 나요" : v >= .5f ? "구수한 향이 올라와요" : "장이 아직 날것이에요"),
                Note = v => v < .5f ? "된장을 볶지 않아 구수한 향이 덜해요" : "된장을 오래 볶아 쓴맛이 나요"
            });
        }

        protected override string Hint => "불 1칸 줄이기 → 된장 2 → 고추장 1 → 30초~1분에 누르기";
        protected override string GoodNote() => $"약불에서 장을 {S.PasteMin * 60:0}초 볶아 구수한 향을 올렸어요";

        public override void Skip()
        {
            S.Fire = 1;
            S.Doen = 2;
            S.Gochu = 1;
            S.PasteMin = .75f;
        }

        public override void Art(PixelCanvas a)
        {
            float d = S.Doen, g = S.Gochu;
            if (Is("doen") && Acting)
                S.Doen = Mathf.Max(0, S.Doen - 1);
            if (Is("gochu") && Acting)
                S.Gochu = 0;
            Pot(a, Level, Level >= 2 ? .7f : .4f, S.PasteMin / .75f);
            S.Doen = d;
            S.Gochu = g;
            if (Reached("fry"))
                TacoGame.Clock(a, ClockAt.x, ClockAt.y, S.PasteMin);
            GangDoenjangArt.Tub(a, DoenAt.x, DoenAt.y, GangDoenjangArt.Paste, 1 - S.Doen * .15f);
            GangDoenjangArt.Tub(a, GochuAt.x, GochuAt.y, GangDoenjangArt.Gochu, 1 - S.Gochu * .15f);
        }

        public override void ArtTop(PixelCanvas a)
        {
            if ((Is("doen") || Is("gochu")) && Acting)
            {
                bool doen = Is("doen");
                Vector2 from = doen ? DoenAt : GochuAt, to = new Vector2(PotC.x + (doen ? -8 : 12), SurfaceY + 3);
                float t = T, x = Mathf.Lerp(from.x, to.x, t), y = Mathf.Lerp(from.y - 4, to.y, t) - Mathf.Sin(t * Mathf.PI) * 26;
                GangDoenjangArt.WoodSpoon(a, x, y);
                GangDoenjangArt.Dollop(a, x, y - 1, doen ? GangDoenjangArt.Paste : GangDoenjangArt.Gochu, 1, doen ? .7f : .45f);
            }

            if (Is("fry") && !Done)
            {
                float ang = K.Time * 6 + S.PasteMin * 9;
                GangDoenjangArt.WoodSpoon(a, PotC.x + Mathf.Cos(ang) * 18, SurfaceY + 3 + Mathf.Sin(ang) * 6, .3f);
            }

            if (Done || Acting)
                return;
            if (Is("fire") && V("fire") < 1)
                Arrow(a, KnobAt.x, KnobAt.y - 18);
            else if (Is("doen") && S.Doen < 2)
                Arrow(a, DoenAt.x, DoenAt.y - 14);
            else if (Is("gochu") && S.Gochu < 1)
                Arrow(a, GochuAt.x, GochuAt.y - 14);
        }
    }

    // ====================================================================== 4. 물 · 풀기 · 애호박 · 두부 · 고추
    internal sealed class SuWaterGame : SuGame
    {
        private static readonly Vector2 JugAt = new Vector2(52, 112), ZucAt = new Vector2(252, 108), TofuAt = new Vector2(256, 150), ChiliAt = new Vector2(298, 128);

        public SuWaterGame(KitchenContext k, SuState s) : base(k, s)
        {
            Before(S, 4);
            S.Water = S.Stirs = S.Zuc = S.Tofu = S.Chili = 0;
            Add(new Phase
            {
                Key = "water", Label = "물 붓기 (250ml 컵)", Max = 4, Lo = 2, Hi = 2, Zone = "500ml", Sound = Sfx.Pour, Act = .7f,
                Set = v => S.Water = v * 250, Text = v => $"{v * 250:0}ml",
                Note = v => v < 2 ? "물이 적어 밥 넣을 국물이 모자라요" : "물이 많아 국물이 싱거워요"
            });
            Add(new Phase
            {
                Key = "stir", Label = "풀기", Max = 8, Lo = 3, Hi = 5, Zone = "3~5번", Sound = Sfx.Stir, Act = .4f,
                Set = v => S.Stirs = v, Text = v => v >= 3 ? $"{v:0}번 · 장이 다 풀렸어요" : $"{v:0}번 · 장 덩어리가 남았어요",
                Note = v => v < 3 ? "장 덩어리가 그대로 남았어요" : "너무 오래 저어 손만 아파요"
            });
            Add(new Phase
            {
                Key = "zuc", Label = "애호박 넣기", Max = 2, Lo = 1, Hi = 1, Zone = "1/3개", Sound = Sfx.Plop, Act = .5f,
                Set = v => S.Zuc = v, Text = v => v <= 0 ? "아직" : v < 2 ? "1/3개" : "2/3개",
                Note = v => v < 1 ? "애호박을 빠뜨렸어요" : "애호박이 많아 국물이 묽어요"
            });
            Add(new Phase
            {
                Key = "tofu", Label = "두부 넣기", Max = 2, Lo = 1, Hi = 1, Zone = "1/2모", Sound = Sfx.Plop, Act = .55f,
                Set = v => S.Tofu = v, Text = v => v <= 0 ? "아직" : $"{v * .5f:0.#}모",
                Note = v => v < 1 ? "두부를 빠뜨렸어요" : "두부가 많아 밥 들어갈 자리가 없어요"
            });
            Add(new Phase
            {
                Key = "chili", Label = "청양고추 넣기", Max = 3, Lo = 1, Hi = 1, Zone = "1개", Sound = Sfx.Salt, Act = .45f,
                Set = v => S.Chili = v, Text = v => v <= 0 ? "아직" : $"{v:0}개",
                OnTap = () => Toss(ChiliAt + new Vector2(0, -4), new Vector2(PotC.x + 6, SurfaceY), Hex("#2e6a1e"), 9, 36),
                Note = v => v < 1 ? "청양고추를 빠뜨려 칼칼한 맛이 없어요" : "청양고추가 많아 너무 매워요"
            });
        }

        protected override string Hint => "물 2 → 3~5번 풀기 → 애호박 1 → 두부 1 → 고추 1";
        protected override string GoodNote() => "물에 장을 풀고 애호박 · 두부 · 청양고추를 넣었어요";

        public override void Skip()
        {
            S.Water = 500;
            S.Stirs = 4;
            S.Zuc = S.Tofu = S.Chili = 1;
        }

        public override void Art(PixelCanvas a)
        {
            float z = S.Zuc, t0 = S.Tofu;
            if (Is("zuc") && Acting)
                S.Zuc = 0;
            if (Is("tofu") && Acting)
                S.Tofu = 0;
            Pot(a, Level, S.Water > 0 ? .3f : .4f, 1);
            S.Zuc = z;
            S.Tofu = t0;
            if (!(Is("water") && Acting))
                a.Blit(PuddingArt.Jug(V("water") < 4 ? 250f / 330 : 0, SuArt.WaterC), JugAt.x - 17, JugAt.y - 20);
            DjArt.ZucPlate(a, ZucAt.x, ZucAt.y, S.Zuc > 0);
            DjArt.TofuPlate(a, TofuAt.x, TofuAt.y, S.Tofu > 0);
            GangDoenjangArt.PaDish(a, ChiliAt.x, ChiliAt.y, false, S.Chili <= 0);
        }

        public override void ArtTop(PixelCanvas a)
        {
            if (Is("water") && Acting)
            {
                float t = T, tip = Mathf.Min(1, t * 3);
                a.BlitRotated(PuddingArt.Jug((1 - t) * 250f / 330, SuArt.WaterC), PotC.x + 12, PotC.y - 46, -.9f * tip, -2, -2);
                if (t > .25f && t < .9f)
                    for (float y = PotC.y - 40; y < SurfaceY; y++)
                    {
                        float x = PotC.x + 8 + Mathf.Sin(y * .4f + K.Time * 20) * .5f;
                        a.FillRect(Mathf.Round(x) - 1, y, 5, 1, KitchenArt.Out, .35f);
                        a.FillRect(Mathf.Round(x), y, 3, 1, Mix(SuArt.WaterC, Hex("#ffffff"), .3f));
                    }
            }

            if (Is("stir") && !Done)
            {
                float ang = K.Time * 9 * (Acting ? 1 : 0) + V("stir") * 2.1f;
                GangDoenjangArt.WoodSpoon(a, PotC.x + Mathf.Cos(ang) * 22, SurfaceY + Mathf.Sin(ang) * 7, .3f);
            }

            if ((Is("zuc") || Is("tofu")) && Acting)
            {
                bool zuc = Is("zuc");
                Vector2 from = zuc ? ZucAt : TofuAt;
                float t = T;
                for (int i = 0; i < 8; i++)
                {
                    float x = Mathf.Lerp(from.x - 12 + (i % 4) * 8, PotC.x - 16 + (i % 4) * 11, t), y = Mathf.Lerp(from.y - 6 + (i / 4) * 4, SurfaceY - 3 + (i / 4) * 5, t) - Mathf.Sin(t * Mathf.PI) * 24;
                    if (zuc)
                        DjArt.HalfMoon(a, x, y, 4, 0, GangDoenjangArt.ZucC, i);
                    else
                        DjArt.TofuCube(a, x - 3, y - 3, GangDoenjangArt.TofuC, i);
                }
            }

            if (Done || Acting)
                return;
            if (Is("water") && V("water") < 2)
                Arrow(a, JugAt.x, JugAt.y - 26);
            else if (Is("zuc") && S.Zuc < 1)
                Arrow(a, ZucAt.x, ZucAt.y - 14);
            else if (Is("tofu") && S.Tofu < 1)
                Arrow(a, TofuAt.x, TofuAt.y - 16);
            else if (Is("chili") && S.Chili < 1)
                Arrow(a, ChiliAt.x + 10, ChiliAt.y - 14);
        }
    }

    // ====================================================================== 5. 진하게 끓이기
    internal sealed class SuBoilGame : SuGame
    {
        public SuBoilGame(KitchenContext k, SuState s) : base(k, s)
        {
            Before(S, 5);
            S.BoilMin = 0;
            S.Fire = 1;
            Add(new Phase
            {
                Key = "fire", Label = "불 올리기", Max = 3, Lo = 1, Hi = 1, Zone = "중불", Sound = Sfx.Tick, Act = .3f,
                Set = v => S.Fire = 1 + v, Text = v => FireName[Mathf.Clamp(1 + Mathf.RoundToInt(v), 0, 4)],
                Note = v => v < 1 ? "약불 그대로라 국물이 진해지지 않아요" : "불이 세서 국물이 확 졸고 넘쳐요"
            });
            Add(new Phase
            {
                Key = "boil", Label = "진하게 끓이기", Kind = PhaseKind.Timed, Max = 13, Lo = 7, Hi = 9, Rate = .75f, Zone = "7~9분", Sound = Sfx.Tick,
                Weight = 3, Shout = "찌개보다 진해요!", Set = v => S.BoilMin = v,
                Text = v => RmState.Mmss(v) + " · " + (v > 9 ? "국물이 너무 졸아 짜요" : v >= 7 ? "찌개보다 조금 진해요" : v > 3 ? "찌개 정도로 묽어요" : "국물이 맑아요"),
                Note = v => v < 7 ? "국물이 묽어 밥이 둥둥 떠요" : "너무 졸아 짜고 밥 넣을 국물이 모자라요"
            });
        }

        protected override string Hint => "불 1칸 올리기 → 7~9분에 누르기";
        protected override string GoodNote() => $"중불에서 {RmState.Mmss(S.BoilMin)}, 찌개보다 조금 진하게 끓였어요";

        public override void Skip()
        {
            S.Fire = 2;
            S.BoilMin = 8;
        }

        public override void Art(PixelCanvas a)
        {
            Pot(a, Level, Level <= 0 ? 0 : Level >= 3 ? 1 : Level == 2 ? .7f : .3f);
            if (Reached("boil"))
                TacoGame.Clock(a, ClockAt.x, ClockAt.y, S.BoilMin);
        }

        public override void ArtTop(PixelCanvas a)
        {
            if (!Done && !Acting && Is("fire") && V("fire") < 1)
                Arrow(a, KnobAt.x, KnobAt.y - 18);
        }
    }

    // ====================================================================== 6. 밥 넣고 저어 가며
    internal sealed class SuRiceGame : SuGame
    {
        private static readonly Vector2 BowlAt = new Vector2(266, 130);

        public SuRiceGame(KitchenContext k, SuState s) : base(k, s)
        {
            Before(S, 6);
            S.Rice = S.RiceStirs = 0;
            Add(new Phase
            {
                Key = "rice", Label = "밥 넣기", Max = 2, Lo = 1, Hi = 1, Zone = "1공기", Sound = Sfx.Plop, Act = .6f,
                Set = v => S.Rice = v, Text = v => v <= 0 ? "아직" : $"{v:0}공기",
                Note = v => v < 1 ? "밥을 넣지 않았어요" : "밥이 많아 국물이 다 졸아요"
            });
            Add(new Phase
            {
                Key = "stir", Label = "저어 가며 끓이기", Max = 13, Lo = 6, Hi = 8, Zone = "6~8번", Sound = Sfx.Stir, Act = .45f, Weight = 2,
                Set = v => S.RiceStirs = v, Text = v => $"{RmState.Mmss(v / 3f)} · {SuState.RiceOf(v)}",
                Note = v => v < 6 ? "덜 저어 밥이 바닥에 눌어붙었어요" : "너무 오래 끓여 밥이 퍼졌어요"
            });
        }

        protected override string Hint => "밥 1 → 6~8번 젓기";
        protected override string GoodNote() => $"밥을 넣고 {RmState.Mmss(S.RiceStirs / 3f)} 저어 가며 끓였어요";

        public override void Skip()
        {
            S.Rice = 1;
            S.RiceStirs = 7;
        }

        public override void Art(PixelCanvas a)
        {
            float rice = S.Rice;
            if (Is("rice") && Acting)
                S.Rice = 0;
            Pot(a, Level, .6f);
            S.Rice = rice;
            if (Reached("stir"))
                TacoGame.Clock(a, ClockAt.x, ClockAt.y, S.RiceStirs / 3f);
            SuArt.RiceBowl(a, BowlAt.x, BowlAt.y, S.Rice > 0);
        }

        public override void ArtTop(PixelCanvas a)
        {
            if (Is("rice") && Acting)
            {
                float t = T, x = Mathf.Lerp(BowlAt.x, PotC.x - 4, t), y = Mathf.Lerp(BowlAt.y - 4, SurfaceY, t) - Mathf.Sin(t * Mathf.PI) * 26;
                SotbapArt.Grains(a, x, y, 13 - t * 3, 5 - t, SuArt.RiceC, 6 * (1 - t));
            }

            if (Is("stir") && !Done)
            {
                float ang = K.Time * 9 * (Acting ? 1 : 0) + V("stir") * 2.1f;
                GangDoenjangArt.WoodSpoon(a, PotC.x + Mathf.Cos(ang) * 22, SurfaceY + Mathf.Sin(ang) * 7, .3f);
            }

            if (!Done && !Acting && Is("rice") && S.Rice < 1)
                Arrow(a, BowlAt.x, BowlAt.y - 16);
        }
    }

    // ====================================================================== 7. 계란 풀어 넣고 살살
    internal sealed class SuEggGame : SuGame
    {
        private static readonly Vector2 EggAt = new Vector2(290, 108), DishAt = new Vector2(262, 140);

        public SuEggGame(KitchenContext k, SuState s) : base(k, s)
        {
            Before(S, 7);
            S.Egg = S.Beat = S.Poured = S.EggMin = S.Fold = 0;
            Add(new Phase
            {
                Key = "egg", Label = "계란 깨기", Max = 3, Lo = 1, Hi = 1, Zone = "1개", Sound = Sfx.Tap, Act = .55f,
                Set = v => S.Egg = v, Text = v => v <= 0 ? "아직" : $"{v:0}개",
                Note = v => v < 1 ? "계란을 넣지 않았어요" : "계란이 많아 계란국이 됐어요"
            });
            Add(new Phase
            {
                Key = "beat", Label = "계란 풀기", Max = 8, Lo = 3, Hi = 5, Zone = "3~5번", Sound = Sfx.Stir, Act = .3f,
                Set = v => S.Beat = v, Text = v => v >= 3 ? $"{v:0}번 · 노른자가 풀렸어요" : $"{v:0}번 · 흰자가 덩어리져요",
                Note = v => v < 3 ? "덜 풀어 흰자가 덩어리로 익었어요" : "너무 풀어 거품이 났어요"
            });
            Add(new Phase
            {
                Key = "pour", Label = "둘러 붓기", Kind = PhaseKind.Anim, Dur = 1.2f, Graded = false,
                Set = v => S.Poured = v >= .5f ? 1 : 0, Text = v => v < 1 ? "빙 둘러 붓는 중" : "부었어요"
            });
            Add(new Phase
            {
                Key = "set", Label = "그대로 익히기", Kind = PhaseKind.Timed, Max = 2, Lo = .5f, Hi = 1, Rate = .14f, Zone = "30초~1분", Sound = Sfx.Tick,
                Weight = 2, Shout = "몽글해요!", Set = v => S.EggMin = v,
                Text = v => $"{v * 60:0}초 · " + (v > 1 ? "계란이 단단해져요" : v >= .5f ? "가장자리가 몽글하게 익었어요" : "아직 흘러요"),
                Note = v => v < .5f ? "계란이 덜 익어 국물이 탁해져요" : "계란을 오래 둬 퍽퍽해졌어요"
            });
            Add(new Phase
            {
                Key = "fold", Label = "살살 뒤적이기", Max = 4, Lo = 1, Hi = 1, Zone = "한 번", Sound = Sfx.Stir, Act = .5f,
                Set = v => S.Fold = v, Text = v => v <= 0 ? "아직" : v <= 1 ? "몽글한 덩어리 그대로" : "계란이 잘게 부서져요",
                Note = v => v < 1 ? "뒤적이지 않아 밑에 계란이 눌었어요" : "세게 저어 계란이 부서지고 국물이 탁해요"
            });
        }

        protected override string Hint => "계란 1 → 3~5번 풀기 → 30초~1분에 누르기 → 1번 뒤적이기";
        protected override string GoodNote() => $"계란을 붓고 {S.EggMin * 60:0}초 두었다 살살 뒤적였어요";

        public override void Skip()
        {
            S.Egg = 1;
            S.Beat = 4;
            S.Poured = 1;
            S.EggMin = .75f;
            S.Fold = 1;
        }

        public override void Art(PixelCanvas a)
        {
            Pot(a, Level, .5f);
            if (Reached("set"))
                TacoGame.Clock(a, ClockAt.x, ClockAt.y, S.EggMin);
            if (S.Egg <= 0)
                MashArt.Egg(a, EggAt.x, EggAt.y, 6, 4.5f, 0, 0, 3);
            float level = S.Egg > 0 && !Past("pour") ? 1 - (Is("pour") ? V("pour") : 0) : 0;
            TteokgukArt.EggDish(a, DishAt.x, DishAt.y, level * Mathf.Lerp(.6f, 1, Mathf.Clamp01(S.Beat / 3f)), K.Time * (Is("beat") && Acting ? 6 : 0));
        }

        public override void ArtTop(PixelCanvas a)
        {
            if (Is("egg") && Acting)
            {
                float t = T, x = Mathf.Lerp(EggAt.x, DishAt.x + 2, t), y = Mathf.Lerp(EggAt.y, DishAt.y - 12, t);
                MashArt.Egg(a, x, y, 6, 4.5f, t, 0, 3);
            }

            if (Is("beat") && Acting)
            {
                // A pair of chopsticks whisking in the dish.
                float w = Mathf.Sin(T * Mathf.PI * 4) * 5;
                RamenArt.Chopsticks(a, DishAt.x + 22, DishAt.y - 30, DishAt.x + w, DishAt.y - 1);
            }

            if (Is("pour"))
            {
                // The dish tipped over the pot, a thin yellow stream circling round.
                float t = V("pour"), ang = t * Mathf.PI * 2;
                float x = PotC.x + Mathf.Cos(ang) * 20, y = SurfaceY + Mathf.Sin(ang) * 6;
                TteokgukArt.EggDish(a, x + 10, y - 22, 1 - t, 0);
                for (float yy = y - 16; yy < y; yy++)
                    a.FillRect(Mathf.Round(x + 4), yy, 2, 1, TteokgukArt.YolkC);
            }

            if (Is("fold") && Acting)
            {
                float ang = T * Mathf.PI;
                GangDoenjangArt.WoodSpoon(a, PotC.x + Mathf.Cos(ang) * 16, SurfaceY + Mathf.Sin(ang) * 5, .3f);
            }

            if (Done || Acting)
                return;
            if (Is("egg") && S.Egg < 1)
                Arrow(a, EggAt.x, EggAt.y - 12);
            else if (Is("beat") && S.Beat < 3)
                Arrow(a, DishAt.x, DishAt.y - 14);
            else if (Is("fold") && S.Fold < 1)
                Arrow(a, PotC.x, PotC.y - 20);
        }
    }

    // ====================================================================== 8. 불 끄고 대파 · 청양고추
    internal sealed class SuTopGame : SuGame
    {
        private static readonly Vector2 DishAt = new Vector2(266, 140);

        public SuTopGame(KitchenContext k, SuState s) : base(k, s)
        {
            Before(S, 8);
            S.PaTop = S.ChiliTop = 0;
            Add(new Phase
            {
                Key = "off", Label = "불 끄기", Max = 4, Lo = 2, Hi = 2, Zone = "꺼짐", Sound = Sfx.Tick, Act = .3f,
                Set = v => S.Fire = Mathf.Max(0, 2 - v), Text = v => FireName[Mathf.Clamp(2 - Mathf.RoundToInt(v), 0, 4)],
                Note = v => "불을 끄지 않아 밥이 계속 졸아요"
            });
            Add(new Phase
            {
                Key = "pa", Label = "대파 올리기", Max = 3, Lo = 1, Hi = 1, Zone = "한 줌", Sound = Sfx.Salt, Act = .45f,
                Set = v => S.PaTop = v, Text = v => v <= 0 ? "아직" : $"{v:0}줌",
                OnTap = () => Toss(DishAt + new Vector2(-9, -4), new Vector2(PotC.x, SurfaceY), OchazukeArt.ScallionC, 16, 30),
                Note = v => v < 1 ? "대파를 빠뜨렸어요" : "대파가 너무 많아요"
            });
            Add(new Phase
            {
                Key = "chili", Label = "청양고추 올리기", Max = 3, Lo = 1, Hi = 1, Zone = "1/2개", Sound = Sfx.Salt, Act = .45f,
                Set = v => S.ChiliTop = v, Text = v => v <= 0 ? "아직" : $"{v * .5f:0.#}개",
                OnTap = () => Toss(DishAt + new Vector2(10, -4), new Vector2(PotC.x + 4, SurfaceY), Hex("#2e6a1e"), 8, 26),
                Note = v => v < 1 ? "청양고추를 빠뜨렸어요" : "청양고추가 많아 너무 매워요"
            });
        }

        protected override string Hint => "불 2칸 끄기 → 대파 1 → 고추 1";
        protected override string GoodNote() => "불을 끄고 대파 · 청양고추를 올려 마무리했어요";

        public override void Skip()
        {
            S.Fire = 0;
            S.PaTop = S.ChiliTop = 1;
        }

        public override void Art(PixelCanvas a)
        {
            Pot(a, Level, Level > 0 ? .5f : .15f);
            GangDoenjangArt.PaDish(a, DishAt.x, DishAt.y, S.PaTop <= 0, S.ChiliTop <= 0);
        }

        public override void ArtTop(PixelCanvas a)
        {
            if (Done || Acting)
                return;
            if (Is("off") && V("off") < 2)
                Arrow(a, KnobAt.x, KnobAt.y - 18);
            else if (Is("pa") && S.PaTop < 1)
                Arrow(a, DishAt.x - 9, DishAt.y - 14);
            else if (Is("chili") && S.ChiliTop < 1)
                Arrow(a, DishAt.x + 10, DishAt.y - 14);
        }
    }
}
