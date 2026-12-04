using UnityEngine;
using static FantasyClinaryArk.Px;

namespace FantasyClinaryArk
{
    /// <summary>
    /// One A13 보쌈 (하츠 레시피). The source gives 삼겹살 또는 앞다리살 600g, 대파 1대, 양파 1/2개, 마늘 한 줌, 된장 1큰술,
    /// 맛술 3큰술, 통후추 1작은술, 물, and the order: 된장 dissolved in water enough to cover the meat, the aromatics and 맛술
    /// in and boiled, the pork in once it boils, 중약불 40~50 minutes once it boils again, off when chopsticks go in
    /// softly, 5~10 minutes' rest so the juices stay in, sliced and eaten with 김치, 새우젓, 쌈장.
    /// Decided here: 고기가 잠길 물 = 500ml 계량컵 3번(1.5L), 풀기 3~5번, 마늘 한 줌 = 1번, 통삼겹 한 덩이, 젓가락이
    /// 부드럽게 들어가는 때 = 모두 합쳐 40~50분, 썰기 = 1cm 두께로 10~12번, 김치 · 새우젓 · 쌈장은 한 번씩.
    /// </summary>
    internal sealed class BsState
    {
        public float Water = 1500, Doen = 1, Stirs = 4, Pa = 1, Onion = 1, Garlic = 1, Pepper = 1, Mirin = 3, Heat = 1.1f;
        public float Meat = 1, Reboil = 1.1f, Fire = 2, BoilMin = 45, Poked = 1, Extra, Off = 1, Lifted = 1, RestMin = 7, Slices = 11, Kimchi = 1, Shrimp = 1, Ssam = 1;
        public System.Action Changed;

        public float Dissolve => Mathf.Clamp01(Stirs / 3f);
        public float Cooked => Meat > 0 ? BoilMin + Extra : 0;

        public static string TenderOf(float minutes) => minutes < 30 ? "젓가락이 안 들어가요" : minutes < 40 ? "가운데가 뻑뻑해요" : minutes <= 50 ? "젓가락이 쑥 들어가요" : "결이 부서질 만큼 물러요";

        public PorkLook Look => new PorkLook { Blanch = Mathf.Clamp01(Cooked / 12f), BraiseSkin = Mathf.Clamp01(Cooked / 45f) * .3f * Mathf.Clamp01(Doen), BraiseMeat = Mathf.Clamp01(Cooked / 45f) * .18f * Mathf.Clamp01(Doen) };

        public void Reset()
        {
            Water = Doen = Stirs = Pa = Onion = Garlic = Pepper = Mirin = Heat = 0;
            Meat = Reboil = Fire = BoilMin = Poked = Extra = Off = Lifted = RestMin = Slices = Kimchi = Shrimp = Ssam = 0;
            Changed?.Invoke();
        }

        /// <summary>The result card's one line: the few amounts that make this dish. It has to fit the card (the sim measures it).</summary>
        public string Summary() =>
            $"삶기 {Cooked:0}분 · 식히기 {RestMin:0}분 · {Slices:0}점 · 된장 {Doen:0}큰술";
    }

    internal static class Bossam
    {
        public static PotatoKitchen.CustomCourse Course(Recipe recipe)
        {
            var s = new BsState();
            var course = new PotatoKitchen.CustomCourse
            {
                Dish = "보쌈",
                Stage = recipe.Id,
                FinishLabel = "완성된 보쌈 보기",
                GoodLine = "젓가락이 쑥 들어가게 삶아서 비계는 쫀득, 살은 촉촉해. 새우젓 콕 찍어 김치에 싸면 끝!",
                BadLine = "음… 고기가 뻑뻑하거나 썰 때 육즙이 다 빠졌어. 40~50분, 썰기 전엔 5~10분 쉬게!",
            };
            s.Changed = () => course.Measure = s.Summary();
            course.Reset = s.Reset;
            course.DrawResult = (art, k) =>
            {
                BsGame.Result(art, s, k.Time);
                k.Parts.Draw(art);
            };
            course.Steps = new[]
            {
                new PotatoKitchen.StepDef
                {
                    Name = "물 붓고 된장 풀기", Time = 50, Stove = true, Demo = PotatoKitchen.Demo.Tap,
                    Make = k => new BsBrothGame(k, s),
                    Desc = "고기가 잠길 만큼 물을 부어요. 500ml 계량컵으로 3번(1.5L)이에요. 된장 1큰술을 넣고 3~5번 저어 풀어요.",
                    Hint = "물 3 → 된장 1 → 3~5번 풀기", Clue = "원문 1 · 고기가 잠길 정도의 물에 된장을 푼다"
                },
                new PotatoKitchen.StepDef
                {
                    Name = "향채 · 맛술 넣고 끓이기", Time = 60, Stove = true, Demo = PotatoKitchen.Demo.Tap,
                    Make = k => new BsAromaGame(k, s),
                    Desc = "대파 1대, 양파 1/2개, 마늘 한 줌, 통후추 1작은술, 맛술 3큰술을 넣고 센불로 끓여요. 물이 보글보글 끓기 시작하면 눌러요.",
                    Hint = "대파 1 → 양파 1 → 마늘 1 → 후추 1 → 맛술 3 → 끓으면 누르기", Clue = "원문 2 · 대파, 양파, 마늘, 통후추, 맛술을 넣고 끓인다"
                },
                new PotatoKitchen.StepDef
                {
                    Name = "끓으면 고기 넣고 다시 끓이기", Time = 40, Stove = true, Demo = PotatoKitchen.Demo.Tap,
                    Make = k => new BsMeatGame(k, s),
                    Desc = "끓는 물에 통삼겹 600g 한 덩이를 넣어요. 찬 고기가 들어가 잠잠해진 물이 다시 끓기 시작하면 눌러요.",
                    Hint = "고기 1 → 다시 끓으면 누르기", Clue = "원문 3 · 물이 끓으면 돼지고기를 넣는다"
                },
                new PotatoKitchen.StepDef
                {
                    Name = "중약불로 줄여 40~50분", Time = 45, Stove = true, Demo = PotatoKitchen.Demo.Tap,
                    Make = k => new BsSimmerGame(k, s),
                    Desc = "불을 두 칸 줄여 중약불로 맞춰요. 40~50분 은근하게 삶고 눌러요. 센불로 삶으면 겉이 질겨져요.",
                    Hint = "불 2칸 줄이기 → 40~50분에 누르기", Clue = "원문 4 · 다시 끓으면 중약불로 40~50분"
                },
                new PotatoKitchen.StepDef
                {
                    Name = "젓가락으로 찔러 보고 불 끄기", Time = 45, Stove = true, Demo = PotatoKitchen.Demo.Tap,
                    Make = k => new BsPokeGame(k, s),
                    Desc = "젓가락으로 고기 가운데를 찔러 봐요. 쑥 들어가면 바로, 뻑뻑하면 모두 합쳐 40~50분이 될 때까지 더 삶고 눌러요. 그다음 불을 두 칸 내려 꺼요.",
                    Hint = "찔러 보기 1 → 필요한 만큼 더 삶기 → 불 2칸 끄기", Clue = "원문 5 · 찔렀을 때 부드럽게 들어가면 불을 끈다"
                },
                new PotatoKitchen.StepDef
                {
                    Name = "건져서 5~10분 식히기", Time = 40, Demo = PotatoKitchen.Demo.Tap,
                    Make = k => new BsRestGame(k, s),
                    Desc = "고기를 건져 도마에 올려요. 바로 자르면 육즙이 빠지니 5~10분 그대로 두었다 눌러요.",
                    Hint = "5~10분에 누르기", Clue = "원문 6 · 바로 자르면 육즙이 빠지니 5~10분 식힌다"
                },
                new PotatoKitchen.StepDef
                {
                    Name = "썰어 김치 · 새우젓 · 쌈장과", Time = 55, Demo = PotatoKitchen.Demo.Tap,
                    Make = k => new BsSliceGame(k, s),
                    Desc = "1cm 두께로 10~12번 썰어 접시에 펼쳐 담아요. 김치, 새우젓, 쌈장을 한 번씩 곁들여요.",
                    Hint = "10~12번 썰기 → 김치 1 → 새우젓 1 → 쌈장 1", Clue = "원문 7 · 먹기 좋은 두께로 썰어 김치, 새우젓, 쌈장과"
                }
            };
            course.Measure = s.Summary();
            return course;
        }
    }

    // ====================================================================== art
    /// <summary>
    /// A13 보쌈: a tall steel stockpot of water clouding brown with 된장, a whole 대파, half an onion, garlic and black
    /// peppercorns bobbing in it, the slab of 통삼겹 going from raw pink to boiled grey-white with a 된장 tint, then the
    /// slab resting on the board, cut into thick slices that show skin, fat and meat, with 김치, 새우젓 and 쌈장.
    /// </summary>
    internal static class BsArt
    {
        private static readonly Color32 Out = KitchenArt.Out;
        public static readonly Color32 WaterC = Hex("#c8d4d4"), BrothC = Hex("#b89060"), PaGreen = Hex("#4e9a3a"), PaWhite = Hex("#eef0d8"),
            PepperC = Hex("#2a2420"), ShrimpC = Hex("#f0b4a0"), SsamC = Hex("#8a4a26"), MirinC = Hex("#f0e2b0");

        private static Color32 Shade(Color32 c, float l, int x, int y) => DongpoArt.Shade(c, l, x, y);
        private static float C01(float v) => Mathf.Clamp01(v);

        public static Color32 BrothColor(BsState s, float time = 0)
        {
            float paste = C01(s.Doen) * Mathf.Lerp(.35f, 1, s.Dissolve);
            Color32 c = Mix(WaterC, BrothC, paste * .7f);
            // Fat from the meat clouds it as it simmers.
            return Mix(c, Hex("#d8c8a8"), C01(s.Cooked / 45f) * .25f);
        }

        /// <summary>A whole 대파 lying in the pot: green leaf to the left, white stalk to the right, softening as it boils.</summary>
        public static void WholePa(PixelCanvas a, float x0, float x1, float cy, float cook)
        {
            float len = x1 - x0;
            for (int x = Mathf.FloorToInt(x0) - 1; x <= x1 + 1; x++)
            {
                float f = (x - x0) / len;
                bool green = f < .55f;
                Color32 c = Mix(green ? PaGreen : PaWhite, Hex("#a8a060"), C01(cook) * .35f);
                float wav = Mathf.Sin(x * .3f) * .6f;
                for (int dy = -2; dy <= 2; dy++)
                {
                    int y = Mathf.RoundToInt(cy + dy + wav);
                    bool edge = dy == -2 || dy == 2 || x < x0 || x > x1;
                    if (edge)
                        a.Blend(x, y, Out, .85f);
                    else
                        a.Blend(x, y, Shade(c, dy < 0 ? .9f : dy == 0 ? .76f : .6f, x, y));
                }
            }
        }

        /// <summary>Half an onion cut side up: pale rings round the middle, the brown skin peeled off.</summary>
        public static void OnionHalf(PixelCanvas a, float cx, float cy, float r, float cook)
        {
            if (ScenarioThirdArt.Onion(a, cx, cy, r, cook)) return;
            Color32 c = Mix(GangDoenjangArt.OnionC, Hex("#d8b878"), C01(cook) * .4f);
            for (int y = Mathf.FloorToInt(cy - r - 1); y <= cy + r + 1; y++)
            for (int x = Mathf.FloorToInt(cx - r - 1); x <= cx + r + 1; x++)
            {
                float d = Mathf.Sqrt(Sq(x + .5f - cx) + Sq((y + .5f - cy) / .75f));
                if (d > r + 1)
                    continue;
                if (d > r)
                {
                    a.Blend(x, y, Out, .8f);
                    continue;
                }

                float ring = Mathf.Repeat(d, 2.2f);
                a.Blend(x, y, Shade(c, ring < .7f ? .62f : .86f - (y - cy) / r * .08f, x, y));
            }
        }

        /// <summary>A whole black peppercorn.</summary>
        public static void Peppercorn(PixelCanvas a, float x, float y)
        {
            int px = Mathf.RoundToInt(x), py = Mathf.RoundToInt(y);
            a.FillRect(px, py, 2, 2, PepperC);
            a.FillRect(px, py, 1, 1, Hex("#6a5a4a"));
        }

        /// <summary>
        /// The stockpot's contents at the water line: the broth, the floating aromatics, peppercorns, the slab sitting
        /// in it (<paramref name="meat"/>), bubbles. The slab is drawn by the caller so it can rise out of the water.
        /// </summary>
        public static void Water(PixelCanvas a, float cx, float cy, float rx, float ry, BsState s, float boil, float time)
        {
            if (s.Water <= 0)
                return;
            Color32 col = BrothColor(s, time);
            float level = C01(s.Water / 1500f);
            float lrx = rx * (.8f + .2f * level), lry = ry * (.8f + .2f * level), ly = cy + (1 - level) * 6;
            for (int y = Mathf.FloorToInt(ly - lry); y <= ly + lry; y++)
            for (int x = Mathf.FloorToInt(cx - lrx); x <= cx + lrx; x++)
            {
                float e = Sq((x + .5f - cx) / lrx) + Sq((y + .5f - ly) / lry);
                if (e > 1)
                    continue;
                float n = Vn(x / 4f + time * .2f, y / 2.5f);
                float light = .64f - (y - ly) / lry * .06f - (e > .85f ? .08f : 0) + (n - .5f) * .1f * s.Dissolve;
                if (Sq((x - cx + lrx * .35f) / (lrx * .2f)) + Sq((y - ly + lry * .45f) / (lry * .16f)) < 1)
                    light += .14f;
                a.Blend(x, y, Shade(col, light, x, y));
            }

            if (s.Doen > 0 && s.Dissolve < 1)
                GangDoenjangArt.Dollop(a, cx - 6, ly + 1, GangDoenjangArt.Paste, 1 - s.Dissolve, 1.1f);

            float cook = C01(s.Heat) * .3f + C01(s.Cooked / 30f) * .7f;
            if (s.Pa > 0)
                WholePa(a, cx - lrx * .7f, cx + lrx * .3f, ly - lry * .45f, cook);
            if (s.Onion > 0)
                OnionHalf(a, cx + lrx * .55f, ly - lry * .2f, 6, cook);
            if (s.Garlic > 0)
                for (int i = 0; i < 6; i++)
                    JokbalArt.Clove(a, cx - lrx * .55f + i * 7 + (i % 2) * 2, ly + lry * .35f - (i % 3) * 2, cook * .3f, i);
            if (s.Pepper > 0)
                for (int i = 0; i < 12; i++)
                    Peppercorn(a, cx + (Hash(i, 51) - .5f) * lrx * 1.5f, ly + (Hash(53, i) - .5f) * lry * 1.4f);
            if (boil > 0)
                GangDoenjangArt.Bubbles(a, cx, ly, lrx, lry, boil, 0, col, time);
        }

        /// <summary>The slab of 통삼겹 (600 g), skin up, at its look.</summary>
        public static void Slab(PixelCanvas a, float cx, float cy, PorkLook l, float sink = 0, Color32? liquid = null, float w = 46, float d = 18) =>
            DongpoArt.Block(a, cx, cy, w, d, 16, l, true, 3, sink, liquid);

        /// <summary>
        /// A 1cm slice lying flat, cut face up: a band of amber skin along the top, then white fat and grey-pink meat in
        /// layers, a darker cut edge below. <paramref name="juice"/> leaves a wet patch where it was cut hot.
        /// </summary>
        public static void Slice(PixelCanvas a, float cx, float cy, PorkLook l, int seed, float juice = 0, float scale = 1)
        {
            int w = Mathf.RoundToInt(18 * scale), h = Mathf.RoundToInt(11 * scale);
            int x0 = Mathf.RoundToInt(cx - w / 2f), y0 = Mathf.RoundToInt(cy - h / 2f);
            float doneness = C01(l.Blanch);
            Color32 skin = Mix(Mix(Hex("#f0d2b2"), Hex("#e8d8bc"), doneness), Hex("#c8904a"), l.BraiseSkin);
            Color32 fat = Mix(Mix(Hex("#fbf5ee"), Hex("#f4ecdc"), doneness), Hex("#e8c890"), l.BraiseSkin * .5f);
            Color32 meat = Mix(Mix(Hex("#cf6668"), Hex("#b88470"), doneness), Hex("#8a5a3c"), l.BraiseMeat);
            if (juice > 0)
                a.Ellipse(cx + 3, cy + h / 2f + 1, w * .6f * C01(juice) + 2, 2.5f, Rgba(196, 150, 100, .55f * C01(juice)));
            a.FillRect(x0 + 2, y0 + 2, w, h, Rgba(0, 0, 0, .28f));
            if (ScenarioThirdArt.Slice(a, cx, cy, l, seed, scale)) return;
            a.FillRect(x0 - 1, y0 - 1, w + 2, h + 2, Out);
            // The layers run along the slice, wavy like real 삼겹살.
            for (int j = 0; j < h; j++)
            for (int i = 0; i < w; i++)
            {
                float f = (j + Mathf.Sin((i + seed * 3) * .45f) * .8f) / h;
                bool isMeat = f >= .3f && f < .58f || f >= .68f;
                Color32 c = f < .13f ? skin : f < .3f ? fat : f < .58f ? meat : f < .68f ? fat : meat;
                float light = .84f - (float)j / h * .14f + (i == 0 ? .08f : 0) - (i == w - 1 ? .12f : 0);
                if (isMeat && Hash(i + seed * 5, j) < .12f)
                    light -= .08f;
                a.Blend(x0 + i, y0 + j, Shade(c, light, x0 + i, y0 + j));
            }
        }

        /// <summary>A little white dish of 새우젓: tiny pink shrimp in their brine.</summary>
        public static void ShrimpDish(PixelCanvas a, float cx, float cy, bool full, float k = 1)
        {
            EggplantArt.Plate(a, cx, cy, 12 * k, 6 * k);
            if (!full)
                return;
            a.Ellipse(cx, cy, 8 * k, 3.5f * k, Hex("#e8dcc8"));
            for (int i = 0; i < 18 * k * k; i++)
            {
                float x = cx - 7 * k + Hash(i, 3) * 14 * k, y = cy - 2.5f * k + Hash(5, i) * 5 * k;
                if (Sq((x - cx) / (8 * k)) + Sq((y - cy) / (3.5f * k)) > 1)
                    continue;
                if (ScenarioThirdArt.Is(a, "A13")) { ScenarioNextArt.Piece(a, "A13/08_shrimp", null, 0, x, y, 3 * k, 2 * k); continue; }
                a.Blend(Mathf.RoundToInt(x), Mathf.RoundToInt(y), Shade(ShrimpC, .82f, (int)x, (int)y));
                a.Blend(Mathf.RoundToInt(x) + 1, Mathf.RoundToInt(y), Shade(ShrimpC, .6f, (int)x, (int)y));
                if (Hash(i, 9) < .4f)
                    a.Blend(Mathf.RoundToInt(x) - 1, Mathf.RoundToInt(y), Hex("#2a1a1a"));
            }
        }

        /// <summary>A little dish of 쌈장: a dark brown mound, sesame on top.</summary>
        public static void SsamDish(PixelCanvas a, float cx, float cy, bool full, float k = 1)
        {
            EggplantArt.Plate(a, cx, cy, 12 * k, 6 * k);
            if (!full)
                return;
            GangDoenjangArt.Dollop(a, cx, cy - 1, SsamC, 1, 1.6f * k);
            for (int i = 0; i < 6; i++)
                a.Blend(Mathf.RoundToInt(cx - 3 + Hash(i, 7) * 6), Mathf.RoundToInt(cy - 3 + Hash(9, i) * 3), Hex("#f4e8c8"));
        }

        /// <summary>A small glass bottle of 맛술: pale gold, a plain cap, no label art.</summary>
        public static PixelSprite Mirin => mirin ??= Make(10, 30, (x, y) =>
        {
            float half = y < 4 ? 2 : y < 10 ? Mathf.Lerp(2, 4.5f, (y - 4) / 6f) : 4.5f;
            if (Mathf.Abs(x - 4.5f) > half)
                return None;
            if (y < 3)
                return Sh(KitchenArt.Steel, .6f, x, y);
            Color32 c = y < 9 ? Mix(Hex("#dfeef4"), MirinC, .3f) : MirinC;
            float light = .82f - (x - 4.5f) / 9 * .3f + (x == 2 ? .15f : 0);
            return Shade(c, light, x, y);
        }, Out);

        private static PixelSprite mirin;
    }

    // ====================================================================== games
    internal abstract class BsGame : PhaseGame
    {
        protected readonly BsState S;
        protected static readonly Vector2 PotC = new Vector2(140, 92), ClockAt = new Vector2(36, 82), KnobAt = new Vector2(36, 150);
        protected const float Rx = 54, Ry = 20, Depth = 40;
        protected static readonly string[] FireName = { "꺼짐", "약불", "중약불", "중불", "센불" };
        private static PixelSprite board, bigBoard;

        protected BsGame(KitchenContext k, BsState s) : base(k) => S = s;

        protected override void Commit() => S.Changed?.Invoke();

        protected static float SurfaceY => PotC.y + 2;

        /// <summary>Fills in what the steps before <paramref name="step"/> would have put in, when they were skipped.</summary>
        protected static void Before(BsState s, int step)
        {
            if (step > 1 && s.Water <= 0)
            {
                s.Water = 1500;
                s.Doen = 1;
                s.Stirs = 4;
            }

            if (step > 2 && s.Heat <= 0)
            {
                s.Pa = s.Onion = s.Garlic = s.Pepper = 1;
                s.Mirin = 3;
                s.Heat = 1.1f;
            }

            if (step > 3 && s.Meat <= 0)
            {
                s.Meat = 1;
                s.Reboil = 1.1f;
            }

            if (step > 4 && s.BoilMin <= 0)
            {
                s.Fire = 2;
                s.BoilMin = 45;
            }

            if (step > 5 && s.Poked <= 0)
            {
                s.Poked = 1;
                s.Off = 1;
                s.Fire = 0;
            }

            if (step > 6 && s.RestMin <= 0)
            {
                s.Lifted = 1;
                s.RestMin = 7;
            }
        }

        protected int Level => Mathf.Clamp(Mathf.RoundToInt(S.Fire), 0, 4);

        /// <summary>The stockpot on the burner: water, aromatics, the slab sitting in it (unless lifted out).</summary>
        protected void Pot(PixelCanvas a, int fire, float boil, bool meat = true)
        {
            PuddingArt.Burner(a, PotC.x, PotC.y + Depth - 10, Rx - 8, Ry - 4, fire > 0, K.Time);
            SuArt.Pot(a, PotC.x, PotC.y, Rx, Ry, Depth, c =>
            {
                BsArt.Water(c, PotC.x, PotC.y + 1, Rx - 5, Ry - 4, S, boil, K.Time);
                // The slab lies under the water: its skin shows just at the surface, the sides lost in the broth.
                if (meat && S.Meat > 0)
                {
                    BsArt.Slab(c, PotC.x + 2, PotC.y - 2, S.Look, 13, null, 40, 10);
                    // The waterline along the front of the slab.
                    for (int x = -19; x <= 19; x++)
                        c.Blend(Mathf.RoundToInt(PotC.x + 2 + x), Mathf.RoundToInt(PotC.y + 5), BsArt.BrothColor(S), .85f);
                }
            });
            if (boil > .3f)
                JokbalTacoArt.Steam(a, PotC.x - 10, PotC.y - 24, 56, boil, K.Time);
            KimchiJeonArt.Knob(a, KnobAt.x, KnobAt.y, fire);
        }

        protected static void Board(PixelCanvas a, float x, float y)
        {
            board ??= KitchenArt.CuttingBoard(150, 70);
            a.Blit(board, x, y);
        }

        /// <summary>The slices laid overlapping in a gentle arc; <paramref name="n"/> of them, cut while <paramref name="juice"/> was running.</summary>
        public static void Fan(PixelCanvas a, BsState s, float cx, float cy, int n, float juice, float scale = 1)
        {
            for (int i = 0; i < n; i++)
            {
                float f = i / Mathf.Max(1f, n - 1);
                float x = cx + (f - .5f) * (n - 1) * 8 * scale, y = cy + Mathf.Sin(f * Mathf.PI) * -6 * scale + (i % 2) * scale;
                BsArt.Slice(a, x, y, s.Look, i, juice, scale);
            }
        }

        public static void Result(PixelCanvas a, BsState s, float time)
        {
            // The score card starts at x185; keep the entire board and all actual sides on its left.
            a.Ellipse(96, 135, 85, 7, Rgba(0, 0, 0, .3f));
            resultBoard ??= KitchenArt.CuttingBoard(172, 76);
            a.Blit(resultBoard, 7, 59);
            int n = Mathf.Clamp(Mathf.RoundToInt(s.Slices), 0, 16);
            float juice = s.RestMin < 5 ? 1 - s.RestMin / 5f : 0;
            Fan(a, s, 79, 81, n, juice, 1);
            if (s.Kimchi > 0) KimchiJeonArt.Pile(a, 143, 103, 22, 12, .55f, 3);
            BsArt.ShrimpDish(a, 33, 116, s.Shrimp > 0, 1.4f);
            BsArt.SsamDish(a, 80, 116, s.Ssam > 0, 1.4f);
            if (juice > 0 && n > 0) JokbalTacoArt.Steam(a, 50, 57, 70, .5f * juice, time);
        }

        private static PixelSprite resultBoard;

        public static void Served(PixelCanvas a, BsState s, float cx, float cy, float time)
        {
            // A long wooden board: the slices fanned along it, the sides at the front.
            a.Ellipse(cx + 4, cy + 44, 116, 10, Rgba(0, 0, 0, .3f));
            bigBoard ??= KitchenArt.CuttingBoard(240, 86);
            a.Blit(bigBoard, cx - 120, cy - 36);
            int n = Mathf.Clamp(Mathf.RoundToInt(s.Slices), 0, 16);
            float juice = s.RestMin < 5 ? 1 - s.RestMin / 5f : 0;
            Fan(a, s, cx - 22, cy - 8, n, juice, 1.35f);
            if (s.Kimchi > 0)
                KimchiJeonArt.Pile(a, cx + 78, cy - 8, 22, 12, .55f, 3);
            BsArt.ShrimpDish(a, cx - 40, cy + 30, s.Shrimp > 0, 1.4f);
            BsArt.SsamDish(a, cx + 6, cy + 30, s.Ssam > 0, 1.4f);
            // Only a slab cut before it rested still steams; on the dark result backdrop it reads as faint wisps.
            if (juice > 0)
                JokbalTacoArt.Steam(a, cx - 60, cy - 34, 70, .5f * juice, time);
        }
    }

    // ====================================================================== 1. 물 · 된장 풀기
    internal sealed class BsBrothGame : BsGame
    {
        private static readonly Vector2 JugAt = new Vector2(262, 104), DoenAt = new Vector2(268, 150);

        public BsBrothGame(KitchenContext k, BsState s) : base(k, s)
        {
            S.Reset();
            Add(new Phase
            {
                Key = "water", Label = "물 붓기 (500ml 컵)", Max = 5, Lo = 3, Hi = 3, Zone = "1.5L", Sound = Sfx.Pour, Act = .7f,
                Set = v => S.Water = v * 500, Text = v => $"{v * .5f:0.#}L" + (v >= 3 ? " · 고기가 잠겨요" : ""),
                Note = v => v < 3 ? "물이 적어 고기 윗면이 물 밖으로 나와요" : "물이 많아 된장 맛이 다 묽어져요"
            });
            Add(new Phase
            {
                Key = "doen", Label = "된장 넣기", Max = 3, Lo = 1, Hi = 1, Zone = "1큰술", Sound = Sfx.Plop, Act = .55f,
                Set = v => S.Doen = v, Text = v => $"{v:0}큰술",
                Note = v => v < 1 ? "된장을 빠뜨려 돼지 냄새가 나요" : "된장이 많아 고기가 짜요"
            });
            Add(new Phase
            {
                Key = "stir", Label = "풀기", Max = 8, Lo = 3, Hi = 5, Zone = "3~5번", Sound = Sfx.Stir, Act = .4f,
                Set = v => S.Stirs = v, Text = v => v >= 3 ? $"{v:0}번 · 된장이 다 풀렸어요" : $"{v:0}번 · 된장 덩어리가 남았어요",
                Note = v => v < 3 ? "된장 덩어리가 그대로 남았어요" : "너무 오래 저어 손만 아파요"
            });
        }

        protected override string Hint => "물 3 → 된장 1 → 3~5번 풀기";
        protected override string GoodNote() => "물 1.5L에 된장 1큰술을 풀었어요";

        public override void Skip()
        {
            S.Water = 1500;
            S.Doen = 1;
            S.Stirs = 4;
        }

        public override void Art(PixelCanvas a)
        {
            Pot(a, 0, 0);
            if (!(Is("water") && Acting))
                a.Blit(PuddingArt.Jug(V("water") < 5 ? .85f : 0, BsArt.WaterC), JugAt.x - 17, JugAt.y - 20);
            GangDoenjangArt.Tub(a, DoenAt.x, DoenAt.y, GangDoenjangArt.Paste, 1 - S.Doen * .15f);
        }

        public override void ArtTop(PixelCanvas a)
        {
            if (Is("water") && Acting)
            {
                float t = T, tip = Mathf.Min(1, t * 3);
                a.BlitRotated(PuddingArt.Jug((1 - t) * .85f, BsArt.WaterC), PotC.x + 12, PotC.y - 50, -.9f * tip, -2, -2);
                if (t > .25f && t < .9f)
                    for (float y = PotC.y - 44; y < SurfaceY; y++)
                    {
                        float x = PotC.x + 8 + Mathf.Sin(y * .4f + K.Time * 20) * .5f;
                        a.FillRect(Mathf.Round(x) - 1, y, 5, 1, KitchenArt.Out, .35f);
                        a.FillRect(Mathf.Round(x), y, 3, 1, Mix(BsArt.WaterC, Hex("#ffffff"), .3f));
                    }
            }

            if (Is("doen") && Acting)
            {
                float t = T, x = Mathf.Lerp(DoenAt.x, PotC.x - 6, t), y = Mathf.Lerp(DoenAt.y - 4, SurfaceY, t) - Mathf.Sin(t * Mathf.PI) * 28;
                GangDoenjangArt.WoodSpoon(a, x, y);
                GangDoenjangArt.Dollop(a, x, y - 1, GangDoenjangArt.Paste, 1, .6f);
            }

            if (Is("stir") && !Done)
            {
                float ang = K.Time * 9 * (Acting ? 1 : 0) + V("stir") * 2.1f;
                GangDoenjangArt.WoodSpoon(a, PotC.x + Mathf.Cos(ang) * 24, SurfaceY + Mathf.Sin(ang) * 7, .3f);
            }

            if (Done || Acting)
                return;
            if (Is("water") && V("water") < 3)
                Arrow(a, JugAt.x, JugAt.y - 26);
            else if (Is("doen") && S.Doen < 1)
                Arrow(a, DoenAt.x, DoenAt.y - 14);
        }
    }

    // ====================================================================== 2. 향채 · 맛술 · 끓이기
    internal sealed class BsAromaGame : BsGame
    {
        private static readonly Vector2 PaAt = new Vector2(262, 96), OnionAt = new Vector2(240, 140), GarlicAt = new Vector2(276, 140),
            PepperAt = new Vector2(304, 100), MirinAt = new Vector2(300, 150);

        public BsAromaGame(KitchenContext k, BsState s) : base(k, s)
        {
            Before(S, 2);
            S.Pa = S.Onion = S.Garlic = S.Pepper = S.Mirin = S.Heat = 0;
            Add(new Phase
            {
                Key = "pa", Label = "대파 넣기", Max = 3, Lo = 1, Hi = 1, Zone = "1대", Sound = Sfx.Plop, Act = .5f,
                Set = v => S.Pa = v, Text = v => v <= 0 ? "아직" : $"{v:0}대",
                Note = v => v < 1 ? "대파를 빠뜨려 잡내가 남아요" : "대파가 많아 국물이 달아요"
            });
            Add(new Phase
            {
                Key = "onion", Label = "양파 넣기", Max = 3, Lo = 1, Hi = 1, Zone = "1/2개", Sound = Sfx.Plop, Act = .5f,
                Set = v => S.Onion = v, Text = v => v <= 0 ? "아직" : $"{v * .5f:0.#}개",
                Note = v => v < 1 ? "양파를 빠뜨렸어요" : "양파가 많아 국물이 달아요"
            });
            Add(new Phase
            {
                Key = "garlic", Label = "마늘 넣기", Max = 3, Lo = 1, Hi = 1, Zone = "한 줌", Sound = Sfx.Plop, Act = .45f,
                Set = v => S.Garlic = v, Text = v => v <= 0 ? "아직" : $"{v:0}줌",
                Note = v => v < 1 ? "마늘을 빠뜨려 잡내가 남아요" : "마늘이 많아 고기에 마늘 맛만 나요"
            });
            Add(new Phase
            {
                Key = "pepper", Label = "통후추 넣기", Max = 3, Lo = 1, Hi = 1, Zone = "1작은술", Sound = Sfx.Salt, Act = .4f,
                Set = v => S.Pepper = v, Text = v => $"{v:0}작은술",
                OnTap = () => Toss(PepperAt + new Vector2(0, -8), new Vector2(PotC.x + 4, SurfaceY), BsArt.PepperC, 10, 30),
                Note = v => v < 1 ? "통후추를 빠뜨려 잡내가 남아요" : "통후추가 많아 매워요"
            });
            Add(new Phase
            {
                Key = "mirin", Label = "맛술 넣기", Max = 5, Lo = 3, Hi = 3, Zone = "3큰술", Sound = Sfx.Drip, Act = .45f,
                Set = v => S.Mirin = v, Text = v => $"{v:0}큰술",
                Note = v => v < 3 ? "맛술이 모자라 잡내가 남아요" : "맛술이 많아 달큰해요"
            });
            Add(new Phase
            {
                Key = "heat", Label = "센불로 끓이기", Kind = PhaseKind.Timed, Max = 1.5f, Lo = 1, Hi = 1.25f, Rate = .12f, Zone = "끓기 시작", Sound = Sfx.Tick,
                Weight = 2, Set = v => S.Heat = v, Shout = "끓어요!",
                Text = v => v >= 1 ? "보글보글 끓어요!" : v > .7f ? "바닥에서 기포가 올라와요" : "데워지는 중",
                Note = v => v < 1 ? "끓기 전에 고기를 넣으면 겉이 익지 않아 육즙이 빠져요" : "한참 끓여 물이 줄었어요"
            });
        }

        protected override string Hint => "대파 1 → 양파 1 → 마늘 1 → 후추 1 → 맛술 3 → 끓으면 누르기";
        protected override string GoodNote() => "향채와 맛술을 넣고 센불에 끓였어요";

        public override void Skip()
        {
            S.Pa = S.Onion = S.Garlic = S.Pepper = 1;
            S.Mirin = 3;
            S.Heat = 1.1f;
        }

        public override void Art(PixelCanvas a)
        {
            bool on = Reached("heat");
            float pa = S.Pa, onion = S.Onion, garlic = S.Garlic;
            if (Is("pa") && Acting)
                S.Pa = 0;
            if (Is("onion") && Acting)
                S.Onion = 0;
            if (Is("garlic") && Acting)
                S.Garlic = 0;
            Pot(a, on ? 4 : 0, on ? Mathf.Clamp01((S.Heat - .55f) / .45f) : 0);
            S.Pa = pa;
            S.Onion = onion;
            S.Garlic = garlic;
            if (S.Pa <= 0)
                BsArt.WholePa(a, PaAt.x - 26, PaAt.x + 26, PaAt.y, 0);
            if (S.Onion <= 0)
                BsArt.OnionHalf(a, OnionAt.x, OnionAt.y, 7, 0);
            if (S.Garlic <= 0)
                GangDoenjangArt.GarlicDish(a, GarlicAt.x, GarlicAt.y, 1);
            else
                GangDoenjangArt.GarlicDish(a, GarlicAt.x, GarlicAt.y, 0);
            a.Blit(PulledPorkArt.Jar(BsArt.PepperC, Hex("#2a2a2a")), PepperAt.x - 7, PepperAt.y - 10);
            if (!(Is("mirin") && Acting))
                a.Blit(BsArt.Mirin, MirinAt.x - 5, MirinAt.y - 28);
        }

        public override void ArtTop(PixelCanvas a)
        {
            float t = T;
            if (Is("pa") && Acting)
            {
                float x = Mathf.Lerp(PaAt.x, PotC.x - 8, t), y = Mathf.Lerp(PaAt.y, SurfaceY - 4, t) - Mathf.Sin(t * Mathf.PI) * 22;
                BsArt.WholePa(a, x - 26, x + 26, y, 0);
            }

            if (Is("onion") && Acting)
                BsArt.OnionHalf(a, Mathf.Lerp(OnionAt.x, PotC.x + 26, t), Mathf.Lerp(OnionAt.y, SurfaceY - 2, t) - Mathf.Sin(t * Mathf.PI) * 24, 7, 0);
            if (Is("garlic") && Acting)
                for (int i = 0; i < 6; i++)
                    JokbalArt.Clove(a, Mathf.Lerp(GarlicAt.x - 6 + i * 3, PotC.x - 24 + i * 8, t), Mathf.Lerp(GarlicAt.y - 3, SurfaceY + 4, t) - Mathf.Sin(t * Mathf.PI) * 22, 0, i);
            if (Is("mirin") && Acting)
            {
                float tip = Mathf.Min(1, t * 2.5f);
                a.BlitRotated(BsArt.Mirin, PotC.x + 24, PotC.y - 46, -1.6f * tip, -2, -2);
                if (t > .3f && t < .85f)
                    for (float y = PotC.y - 34; y < SurfaceY; y += 1)
                        a.FillRect(PotC.x + 10, y, 1, 1, BsArt.MirinC);
            }

            if (Done || Acting)
                return;
            if (Is("pa") && S.Pa < 1)
                Arrow(a, PaAt.x, PaAt.y - 10);
            else if (Is("onion") && S.Onion < 1)
                Arrow(a, OnionAt.x, OnionAt.y - 12);
            else if (Is("garlic") && S.Garlic < 1)
                Arrow(a, GarlicAt.x, GarlicAt.y - 12);
            else if (Is("pepper") && S.Pepper < 1)
                Arrow(a, PepperAt.x, PepperAt.y - 14);
            else if (Is("mirin") && S.Mirin < 3)
                Arrow(a, MirinAt.x, MirinAt.y - 32);
        }
    }

    // ====================================================================== 3. 고기 넣고 다시 끓이기
    internal sealed class BsMeatGame : BsGame
    {
        private static readonly Vector2 TrayAt = new Vector2(262, 140);

        public BsMeatGame(KitchenContext k, BsState s) : base(k, s)
        {
            Before(S, 3);
            S.Meat = S.Reboil = 0;
            Add(new Phase
            {
                Key = "meat", Label = "고기 넣기", Max = 2, Lo = 1, Hi = 1, Zone = "600g 한 덩이", Sound = Sfx.Plop, Act = .7f,
                Set = v => S.Meat = v, Text = v => v <= 0 ? "아직" : $"{v * 600:0}g",
                Note = v => v < 1 ? "고기를 넣지 않았어요" : "고기가 많아 물 밖으로 나와요"
            });
            Add(new Phase
            {
                Key = "reboil", Label = "다시 끓이기", Kind = PhaseKind.Timed, Max = 1.5f, Lo = 1, Hi = 1.25f, Rate = .16f, Zone = "다시 끓기 시작", Sound = Sfx.Tick,
                Weight = 2, Set = v => S.Reboil = v, Shout = "다시 끓어요!",
                Text = v => v >= 1 ? "다시 보글보글 끓어요!" : v > .6f ? "기포가 다시 올라와요" : "찬 고기에 물이 잠잠해요",
                Note = v => v < 1 ? "다시 끓기 전에 불을 줄여 고기 겉이 덜 익었어요" : "센불로 오래 끓여 겉이 질겨졌어요"
            });
        }

        protected override string Hint => "고기 1 → 다시 끓으면 누르기";
        protected override string GoodNote() => "끓는 물에 고기를 넣고 다시 끓였어요";

        public override void Skip()
        {
            S.Meat = 1;
            S.Reboil = 1.1f;
        }

        public override void Art(PixelCanvas a)
        {
            float boil = Is("meat") ? (S.Meat > 0 && !Acting ? .2f : 1) : Mathf.Clamp01((S.Reboil - .4f) / .6f);
            bool inPot = S.Meat > 0 && !(Is("meat") && Acting);
            Pot(a, 4, boil, inPot);
            if (S.Meat <= 0)
            {
                EggplantArt.Plate(a, TrayAt.x, TrayAt.y, 30, 12);
                BsArt.Slab(a, TrayAt.x, TrayAt.y - 10, S.Look);
            }
            else
                EggplantArt.Plate(a, TrayAt.x, TrayAt.y, 30, 12);
        }

        public override void ArtTop(PixelCanvas a)
        {
            if (Is("meat") && Acting)
            {
                float t = T, x = Mathf.Lerp(TrayAt.x, PotC.x, t), y = Mathf.Lerp(TrayAt.y - 10, PotC.y - 1, t) - Mathf.Sin(t * Mathf.PI) * 30;
                BsArt.Slab(a, x, y, S.Look);
                if (t > .85f)
                    for (int i = 0; i < 6; i++)
                        a.Blend(Mathf.RoundToInt(PotC.x - 26 + i * 10), Mathf.RoundToInt(SurfaceY - 4 - (t - .85f) * 40 - (i % 2) * 3), Hex("#e8f4f4"), .8f);
            }
            else if (!Done && Is("meat") && S.Meat < 1)
                Arrow(a, TrayAt.x, TrayAt.y - 22);
        }
    }

    // ====================================================================== 4. 중약불 40~50분
    internal sealed class BsSimmerGame : BsGame
    {
        public BsSimmerGame(KitchenContext k, BsState s) : base(k, s)
        {
            Before(S, 4);
            S.BoilMin = 0;
            S.Fire = 4;
            Add(new Phase
            {
                Key = "fire", Label = "불 줄이기", Max = 4, Lo = 2, Hi = 2, Zone = "중약불", Sound = Sfx.Tick, Act = .3f,
                Set = v => S.Fire = 4 - v, Text = v => FireName[Mathf.Clamp(4 - Mathf.RoundToInt(v), 0, 4)],
                Note = v => v < 2 ? "불이 세서 겉은 질기고 물이 졸아요" : "불이 너무 약해 속까지 안 익어요"
            });
            Add(new Phase
            {
                Key = "boil", Label = "삶기", Kind = PhaseKind.Timed, Max = 70, Lo = 40, Hi = 50, Rate = 4, Zone = "40~50분", Sound = Sfx.Tick,
                Weight = 3, Shout = "40~50분!", Set = v => S.BoilMin = v,
                Text = v => $"{v:0}분 · " + (v > 50 ? "고기가 너무 물러져요" : v >= 40 ? "속까지 다 익었어요" : v > 20 ? "겉은 익고 속은 아직이에요" : "겉면이 하얘졌어요"),
                Note = v => v < 40 ? "덜 삶아 가운데가 뻑뻑해요" : "너무 오래 삶아 살이 부서져요"
            });
        }

        protected override string Hint => "불 2칸 줄이기 → 40~50분에 누르기";
        protected override string GoodNote() => $"중약불에서 {S.BoilMin:0}분 은근히 삶았어요";

        public override void Skip()
        {
            S.Fire = 2;
            S.BoilMin = 45;
        }

        public override void Art(PixelCanvas a)
        {
            Pot(a, Level, Level <= 0 ? 0 : Level >= 3 ? 1 : Level == 2 ? .45f : .2f);
            if (Reached("boil"))
                TacoGame.Clock(a, ClockAt.x, ClockAt.y, S.BoilMin);
        }

        public override void ArtTop(PixelCanvas a)
        {
            if (!Done && !Acting && Is("fire") && V("fire") < 2)
                Arrow(a, KnobAt.x, KnobAt.y - 18);
        }
    }

    // ====================================================================== 5. 찔러 보고 불 끄기
    internal sealed class BsPokeGame : BsGame
    {
        private readonly float before;

        public BsPokeGame(KitchenContext k, BsState s) : base(k, s)
        {
            Before(S, 5);
            S.Poked = S.Extra = S.Off = 0;
            S.Fire = 2;
            before = S.BoilMin;
            // More minutes until the whole is 40~50: none when it is done already (a short window to stop straight away).
            float lo = Mathf.Max(0, 40 - before), hi = Mathf.Max(lo + 2, 50 - before);
            Add(new Phase
            {
                Key = "poke", Label = "젓가락 찔러 보기", Max = 3, Lo = 1, Hi = 2, Zone = "가운데", Sound = Sfx.Tap, Act = .8f,
                Set = v => S.Poked = v, Text = v => v <= 0 ? "아직" : BsState.TenderOf(S.Cooked),
                Note = v => "찔러 보지 않고 불을 껐어요"
            });
            Add(new Phase
            {
                Key = "extra", Label = "더 삶기", Kind = PhaseKind.Timed, Max = 30, Lo = lo, Hi = hi, Rate = lo > 0 ? 2.5f : .9f,
                Zone = lo <= 0 ? "바로 멈추기" : $"{lo:0}~{hi:0}분 더", Sound = Sfx.Tick, Weight = 2, Set = v => S.Extra = v,
                Text = v => $"+{v:0}분 · 모두 {S.Cooked:0}분 · {BsState.TenderOf(S.Cooked)}",
                Note = v => S.Cooked < 40 ? "가운데가 덜 익었는데 불을 껐어요" : "다 익었는데 더 삶아 살이 부서져요"
            });
            Add(new Phase
            {
                Key = "off", Label = "불 끄기", Max = 4, Lo = 2, Hi = 2, Zone = "꺼짐", Sound = Sfx.Tick, Act = .3f,
                Set = v => S.Fire = Mathf.Max(0, 2 - v), Text = v => FireName[Mathf.Clamp(2 - Mathf.RoundToInt(v), 0, 4)],
                Note = v => "불을 끄지 않아 계속 삶아져요"
            });
        }

        protected override string Hint => "찔러 보기 1 → 필요한 만큼 더 삶기 → 불 2칸 끄기";
        protected override string GoodNote() => $"모두 {S.Cooked:0}분, 젓가락이 쑥 들어가 불을 껐어요";

        public override void Skip()
        {
            S.Poked = 1;
            S.Extra = Mathf.Max(0, 45 - before);
            S.Fire = 0;
            S.Off = 1;
        }

        public override void Art(PixelCanvas a)
        {
            Pot(a, Level, Level >= 2 ? .45f : Level == 1 ? .2f : 0);
            if (Reached("extra"))
                TacoGame.Clock(a, ClockAt.x, ClockAt.y, S.Cooked);
        }

        public override void ArtTop(PixelCanvas a)
        {
            if (Is("poke") && Acting || Is("extra") && !Done)
            {
                // Chopsticks pushed into the middle of the slab: deep when it is tender, stopped short when it is not.
                float t = Is("poke") ? T : 1, depth = S.Cooked >= 40 ? 12 : S.Cooked >= 30 ? 6 : 3;
                float dip = t < .5f ? t * 2 : 1;
                RamenArt.Chopsticks(a, PotC.x + 30, PotC.y - 56, PotC.x + 4, PotC.y - 12 + dip * depth);
            }

            if (!Done && !Acting && Is("poke") && S.Poked < 1)
                Arrow(a, PotC.x + 6, PotC.y - 26);
            else if (!Done && !Acting && Is("off") && V("off") < 2)
                Arrow(a, KnobAt.x, KnobAt.y - 18);
        }
    }

    // ====================================================================== 6. 건져서 5~10분
    internal sealed class BsRestGame : BsGame
    {
        private static readonly Vector2 BoardAt = new Vector2(84, 96), SlabAt = new Vector2(160, 112);

        public BsRestGame(KitchenContext k, BsState s) : base(k, s)
        {
            Before(S, 6);
            S.Lifted = S.RestMin = 0;
            Add(new Phase
            {
                Key = "lift", Label = "건지기", Kind = PhaseKind.Anim, Dur = 1, Graded = false,
                Set = v => S.Lifted = v, Text = v => v < 1 ? "도마로 옮기는 중" : "도마에 올렸어요"
            });
            Add(new Phase
            {
                Key = "rest", Label = "식히기", Kind = PhaseKind.Timed, Max = 15, Lo = 5, Hi = 10, Rate = 1.1f, Zone = "5~10분", Sound = Sfx.Tick,
                Weight = 2, Shout = "썰 때예요!", Set = v => S.RestMin = v,
                Text = v => $"{v:0}분 · " + (v > 10 ? "식어서 비계가 굳어요" : v >= 5 ? "육즙이 자리 잡았어요" : "김이 펄펄, 자르면 육즙이 흘러요"),
                Note = v => v < 5 ? "너무 빨리 썰어 육즙이 다 빠졌어요" : "너무 오래 둬 고기가 식고 비계가 굳었어요"
            });
        }

        protected override string Hint => "5~10분에 누르기";
        protected override string GoodNote() => $"건져서 {S.RestMin:0}분 쉬게 했어요";

        public override void Skip()
        {
            S.Lifted = 1;
            S.RestMin = 7;
        }

        public override void Art(PixelCanvas a)
        {
            Board(a, BoardAt.x, BoardAt.y);
            if (Reached("rest"))
                TacoGame.Clock(a, ClockAt.x, ClockAt.y, S.RestMin);
            float t = Is("lift") ? V("lift") : 1;
            float x = Mathf.Lerp(250, SlabAt.x, t), y = Mathf.Lerp(40, SlabAt.y, t) - Mathf.Sin(t * Mathf.PI) * 16;
            BsArt.Slab(a, x, y, S.Look);
            // Steam pours off it at first and thins as it rests.
            float heat = Mathf.Clamp01(1 - S.RestMin / 11f);
            if (heat > 0)
                JokbalTacoArt.Steam(a, x - 14, y - 14, 40, heat, K.Time);
            if (S.RestMin < 5 && Past("lift"))
                a.Ellipse(x + 4, y + 18, 14 * (1 - S.RestMin / 5f) + 2, 2, Rgba(200, 160, 110, .5f));
        }

        public override void ArtTop(PixelCanvas a) { }
    }

    // ====================================================================== 7. 썰어 곁들이기
    internal sealed class BsSliceGame : BsGame
    {
        private static readonly Vector2 BoardAt = new Vector2(30, 92), SlabAt = new Vector2(74, 116), KimchiAt = new Vector2(262, 102),
            ShrimpAt = new Vector2(246, 146), SsamAt = new Vector2(286, 146);

        public BsSliceGame(KitchenContext k, BsState s) : base(k, s)
        {
            Before(S, 7);
            S.Slices = S.Kimchi = S.Shrimp = S.Ssam = 0;
            Add(new Phase
            {
                Key = "slice", Label = "썰기 (1cm)", Max = 16, Lo = 10, Hi = 12, Zone = "10~12번", Sound = Sfx.Tap, Act = .3f,
                Set = v => S.Slices = v, Text = v => $"{v:0}점" + (v > 12 ? " · 너무 얇아 부서져요" : v >= 10 ? " · 도톰하게 썰렸어요" : ""),
                Note = v => v < 10 ? "너무 두껍게 썰어 씹기 힘들어요" : "너무 얇게 썰어 살이 부서져요"
            });
            Add(new Phase
            {
                Key = "kimchi", Label = "김치 곁들이기", Max = 3, Lo = 1, Hi = 1, Zone = "한 접시", Sound = Sfx.Plop, Act = .45f,
                Set = v => S.Kimchi = v, Text = v => v <= 0 ? "아직" : "곁들였어요",
                Note = v => v < 1 ? "김치를 빠뜨렸어요" : "김치를 너무 많이 올렸어요"
            });
            Add(new Phase
            {
                Key = "shrimp", Label = "새우젓 곁들이기", Max = 3, Lo = 1, Hi = 1, Zone = "한 종지", Sound = Sfx.Plop, Act = .45f,
                Set = v => S.Shrimp = v, Text = v => v <= 0 ? "아직" : "곁들였어요",
                Note = v => v < 1 ? "새우젓을 빠뜨렸어요" : "새우젓이 너무 많아요"
            });
            Add(new Phase
            {
                Key = "ssam", Label = "쌈장 곁들이기", Max = 3, Lo = 1, Hi = 1, Zone = "한 종지", Sound = Sfx.Plop, Act = .45f,
                Set = v => S.Ssam = v, Text = v => v <= 0 ? "아직" : "곁들였어요",
                Note = v => v < 1 ? "쌈장을 빠뜨렸어요" : "쌈장이 너무 많아요"
            });
        }

        protected override string Hint => "10~12번 썰기 → 김치 1 → 새우젓 1 → 쌈장 1";
        protected override string GoodNote() => $"1cm 두께로 {S.Slices:0}점 썰어 김치 · 새우젓 · 쌈장과 담았어요";

        public override void Skip()
        {
            S.Slices = 11;
            S.Kimchi = S.Shrimp = S.Ssam = 1;
        }

        public override void Art(PixelCanvas a)
        {
            Board(a, BoardAt.x, BoardAt.y);
            int n = Mathf.Clamp(Mathf.RoundToInt(S.Slices), 0, 16);
            // What is left of the slab shrinks from the right as slices come off it and are laid out overlapping.
            // 600 g gives about eleven slices; the last one takes the end piece with it.
            float left = 1 - n / 11f;
            if (left > .15f)
                DongpoArt.Block(a, SlabAt.x - 23 + 23 * left, SlabAt.y - 8, 46 * left, 18, 16, S.Look, true, 3);
            float juice = S.RestMin < 5 ? 1 - S.RestMin / 5f : 0;
            for (int i = 0; i < n; i++)
                BsArt.Slice(a, SlabAt.x + 30 + i * 5.5f, SlabAt.y + (i % 2), S.Look, i, juice);
            if (S.Kimchi <= 0)
                KimchiJeonArt.Pile(a, KimchiAt.x, KimchiAt.y, 14, 8, .55f, 3);
            else
                KimchiJeonArt.Pile(a, SlabAt.x + 70, SlabAt.y + 28, 14, 7, .55f, 3);
            BsArt.ShrimpDish(a, ShrimpAt.x, ShrimpAt.y, true);
            BsArt.SsamDish(a, SsamAt.x, SsamAt.y, true);
        }

        public override void ArtTop(PixelCanvas a)
        {
            if (Is("slice") && !Done)
            {
                int n = Mathf.Clamp(Mathf.RoundToInt(S.Slices), 0, 16);
                float x = SlabAt.x - 23 + 46 * Mathf.Max(0, 1 - n / 11f), lift = Acting ? Mathf.Sin(T * Mathf.PI) * 8 : 10;
                Knife(a, x + 6, SlabAt.y + 6 - lift);
            }

            if (Done || Acting)
                return;
            if (Is("kimchi") && S.Kimchi < 1)
                Arrow(a, KimchiAt.x, KimchiAt.y - 14);
            else if (Is("shrimp") && S.Shrimp < 1)
                Arrow(a, ShrimpAt.x, ShrimpAt.y - 12);
            else if (Is("ssam") && S.Ssam < 1)
                Arrow(a, SsamAt.x, SsamAt.y - 12);
        }
    }
}
