using System;
using UnityEngine;
using static FantasyClinaryArk.Px;

namespace FantasyClinaryArk
{
    /// <summary>
    /// One A25 차돌짬뽕 feat 사리곰탕 (하츠 레시피). The source gives 사리곰탕면 1봉, 차돌박이 100g, 양파 1/4개, 대파, 청양고추
    /// 1개, 다진마늘 1큰술, 고춧가루 1.5큰술, 식용유 1큰술, 물 500ml, 후추, and the order: 차돌 fried in the oil to render its
    /// fat, 대파 · 양파 · 마늘 fried well, the flame turned low and the 고춧가루 fried 20~30 seconds without burning for
    /// 고추기름, 500ml of water and the 분말스프, the noodles once it boils, 청양고추 and pepper until the noodles are cooked,
    /// then soup or water to taste. Decided here: 차돌 100g = 5장, 기름 내기 1~2분, 대파 · 양파 · 마늘은 한 번씩, 충분히 볶기 =
    /// 5~8번, 센불 4칸에서 3칸 내려 약불, 고춧가루 1.5큰술 = 반 큰술 3번, 물 480~520ml, 끓어오르기 1분 30초~2분, 후추 2~3번,
    /// 면 익히기 3분 30초~4분 30초, 간은 짠맛 0.92~1.1에 맞추기(물 50ml씩, 스프 한 꼬집씩).
    /// </summary>
    internal sealed class CdState
    {
        public float Oil = 1, Chadol = 5, RenderMin = 1.5f;
        public float Pa = 1, Onion = 1, Garlic = 1, Stir = 6;
        public float Lower = 3, Powder = 3, ChiliSec = 25;
        public float Water = 500, Fire = 1;
        public float Soup = 1, BoilMin = 1.75f, Noodle = 1;
        public float Chili = 1, Pepper = 2, CookMin = 4;
        public float Taste = 1, AddWater = 1, AddSoup, Bowl = 1;
        public Action Changed;

        private static float C01(float v) => Mathf.Clamp01(v);

        /// <summary>The broth left in the pot (ml): boiled down while it comes up and while the noodles cook, topped up with water.</summary>
        public float Broth => Water <= 0 ? 0 : Mathf.Max(100, Water - BoilMin * 15 - CookMin * 12 + AddWater * 50);

        /// <summary>How salty the broth is: 1 is one packet of soup in 500ml.</summary>
        public float Salt => Water <= 0 ? 0 : (Soup + AddSoup * .06f) * 500 / Broth;

        public float Render => C01(RenderMin / 1.5f) + C01((RenderMin - 2.4f) / 2) * .6f;
        public float Fried => C01(Stir / 6f);
        /// <summary>How the 고추기름 came out: 1 = red and fragrant (20~30 seconds), past 1.3 it has burnt dark.</summary>
        public float ChiliOil => C01(ChiliSec / 22f) + C01((ChiliSec - 32) / 15f) * .6f;

        public static string ShortSalt(float salt) => salt <= 0 ? "-" : salt < .92f ? "싱거움" : salt <= 1.1f ? "간 맞음" : "짜요";

        public static string SaltOf(float salt) => salt <= 0 ? "아직" : salt < .92f ? "싱거워요" : salt <= 1.1f ? "간이 딱 맞아요" : salt <= 1.25f ? "조금 짜요" : "짜요";

        public void Reset()
        {
            Oil = Chadol = RenderMin = Pa = Onion = Garlic = Stir = Lower = Powder = ChiliSec = Water = Fire = 0;
            Soup = BoilMin = Noodle = Chili = Pepper = CookMin = Taste = AddWater = AddSoup = Bowl = 0;
            Changed?.Invoke();
        }

        /// <summary>The result card's one line: the few amounts that make this dish. It has to fit the card (the sim measures it).</summary>
        public string Summary() =>
            $"고추기름 {ChiliSec:0}초 · 면 {RmState.Mmss(CookMin)} · 국물 {Broth:0}ml · {ShortSalt(Salt)}";
    }

    internal static class ChadolJjamppong
    {
        public static PotatoKitchen.CustomCourse Course(Recipe recipe)
        {
            var s = new CdState();
            var course = new PotatoKitchen.CustomCourse
            {
                Dish = "차돌짬뽕",
                Stage = recipe.Id,
                FinishLabel = "완성된 차돌짬뽕 보기",
                GoodLine = "뽀얀 곰탕 국물에 고추기름이 붉게 돌아. 고소한 차돌에 청양이 칼칼하게 받쳐 줘!",
                BadLine = "음… 고추기름이 탔거나 간이 안 맞아. 고춧가루는 약불 20~30초, 간은 맛보고 맞춰!",
            };
            s.Changed = () => course.Measure = s.Summary();
            course.Reset = s.Reset;
            course.DrawResult = (art, k) =>
            {
                CdGame.Served(art, s, 160, 104, k.Time);
                k.Parts.Draw(art);
            };
            course.Steps = new[]
            {
                new PotatoKitchen.StepDef
                {
                    Name = "차돌박이 볶아 기름 내기", Time = 45, Stove = true, Demo = PotatoKitchen.Demo.Tap,
                    Make = k => new CdRenderGame(k, s),
                    Desc = "냄비에 식용유 1큰술을 두르고 차돌박이 100g(5장)을 넣어요. 하얀 기름이 녹아 나오고 가장자리가 노릇해지면(1~2분) 눌러요.",
                    Hint = "기름 1 → 차돌 5 → 1~2분에 누르기", Clue = "원문 1 · 차돌박이를 볶아 기름을 낸다"
                },
                new PotatoKitchen.StepDef
                {
                    Name = "대파 · 양파 · 마늘 볶기", Time = 45, Stove = true, Demo = PotatoKitchen.Demo.Tap,
                    Make = k => new CdAromaGame(k, s),
                    Desc = "송송 썬 대파 한 줌, 채 썬 양파 1/4개, 다진마늘 1큰술을 넣어요. 양파가 숨이 죽게 5~8번 충분히 볶아요.",
                    Hint = "대파 1 → 양파 1 → 마늘 1 → 5~8번 볶기", Clue = "원문 2 · 대파, 양파, 다진마늘을 넣고 충분히"
                },
                new PotatoKitchen.StepDef
                {
                    Name = "약불로 고춧가루 20~30초", Time = 45, Stove = true, Demo = PotatoKitchen.Demo.Tap,
                    Make = k => new CdChiliGame(k, s),
                    Desc = "불을 3칸 내려 약불로 줄여요. 고춧가루 1.5큰술(반 큰술 3번)을 넣고 타지 않게 20~30초 볶아 고추기름을 만든 뒤 눌러요.",
                    Hint = "불 3칸 내리기 → 고춧가루 3 → 20~30초에 누르기", Clue = "원문 3 · 불을 약하게, 고춧가루를 타지 않게 20~30초"
                },
                new PotatoKitchen.StepDef
                {
                    Name = "물 500ml 붓기", Time = 30, Stove = true, Demo = PotatoKitchen.Demo.Hold,
                    Make = k => new CdWaterGame(k, s),
                    Desc = "누르고 있는 동안 계량컵으로 물을 부어요. 500ml(480~520ml)에서 떼면 다시 센불로 올라가요.",
                    Hint = "누르고 붓기 → 500ml에서 떼기", Clue = "원문 4 · 물 500ml를 붓고"
                },
                new PotatoKitchen.StepDef
                {
                    Name = "분말스프 넣고 끓으면 면", Time = 45, Stove = true, Demo = PotatoKitchen.Demo.Tap,
                    Make = k => new CdBoilGame(k, s),
                    Desc = "사리곰탕 분말스프 1봉을 넣어요. 국물이 팔팔 끓어오르면(1분 30초~2분) 눌러 면을 넣어요.",
                    Hint = "스프 1 → 끓으면 누르기 → 면 1", Clue = "원문 4~5 · 분말스프를 넣어 끓이고, 끓으면 면"
                },
                new PotatoKitchen.StepDef
                {
                    Name = "청양 · 후추 넣고 면 익히기", Time = 45, Stove = true, Demo = PotatoKitchen.Demo.Tap,
                    Make = k => new CdCookGame(k, s),
                    Desc = "어슷 썬 청양고추 1개를 넣고 후추를 2~3번 톡톡 뿌려요. 면이 익을 때까지(3분 30초~4분 30초) 끓이고 눌러요.",
                    Hint = "청양 1 → 후추 2~3 → 3분 30초~4분 30초에 누르기", Clue = "원문 6 · 청양고추와 후추, 면이 익을 때까지"
                },
                new PotatoKitchen.StepDef
                {
                    Name = "간 보고 맞춰 담기", Time = 40, Demo = PotatoKitchen.Demo.Tap,
                    Make = k => new CdTasteGame(k, s),
                    Desc = "국물을 맛봐요. 끓이는 동안 졸아 짜졌으면 물을 50ml씩, 싱거우면 스프를 한 꼬집씩 넣어 '간이 딱 맞아요'에 맞춰요. 맞으면 그릇에 담아요.",
                    Hint = "맛보기 1 → 짜면 물, 싱거우면 스프 → 담기", Clue = "원문 7 · 간이 약하면 스프를 더, 짜면 물을 추가"
                }
            };
            course.Measure = s.Summary();
            return course;
        }
    }

    // ====================================================================== art
    /// <summary>
    /// A25 차돌짬뽕: wide paper-thin 차돌박이 slices, red run through with white fat, curling grey-brown with crisp golden
    /// fat as it renders into a clear pool of beef fat; 대파 rings, onion strips and garlic frying in it; the 고춧가루
    /// blooming into bright red oil (and blackening if it burns); a milky 사리곰탕 broth that the chili oil turns
    /// orange-red with slicks on top; wavy noodles, slanted green 청양 slices and black pepper; all in a cream bowl.
    /// </summary>
    internal static class CdArt
    {
        private static readonly Color32 Out = KitchenArt.Out;
        public static readonly Color32 BeefC = Hex("#c23a46"), FatC = Hex("#f8ecea"), BeefDone = Hex("#8a5038"), FatDone = Hex("#f2d090"),
            MilkC = Hex("#f0e6d4"), ChiliC = Hex("#d8402a"), ChiliOilC = Hex("#e8401a"), GarlicC = Hex("#f0e6c4"), OnionC = Hex("#f4eedc"),
            PaGreen = Hex("#4e9a3a"), CheongC = Hex("#3a8a2a"), PepperC = Hex("#2e2622"), WaterC = Hex("#cfe0e6"), BeefFat = Hex("#f4dc9a");

        private static Color32 Shade(Color32 c, float l, int x, int y) => DongpoArt.Shade(c, l, x, y);
        private static float C01(float v) => Mathf.Clamp01(v);

        /// <summary>The broth: milky 사리곰탕, turned orange-red by the chili oil, browner if the chili burnt.</summary>
        public static Color32 BrothColor(CdState s)
        {
            Color32 c = Mix(WaterC, MilkC, C01(s.Soup) * .9f);
            c = Mix(c, Hex("#d8502a"), C01(s.Powder / 3f) * .72f * Mathf.Min(1, s.ChiliOil));
            if (s.ChiliOil > 1)
                c = Mix(c, Hex("#7a3418"), C01((s.ChiliOil - 1) / .6f) * .5f);
            return c;
        }

        /// <summary>
        /// A paper-thin slice of 차돌박이: wide and ruffled, white fat marbled through red. As it cooks it shrinks and curls,
        /// the meat greying to brown and the fat turning golden and crisp at the edges.
        /// </summary>
        public static void Slice(PixelCanvas a, float cx, float cy, float cook, int seed, float k = 1, Color32? soak = null, float soakAmt = 0)
        {
            float c01 = C01(cook);
            float rx = 12 * k * (1 - c01 * .15f), ry = 4.4f * k * (1 - c01 * .1f), ang = (Hash(seed, 3) - .5f) * 1.1f, curl = (.25f + c01 * .5f) * (Hash(seed, 9) < .5f ? 1 : -1);
            float ca = Mathf.Cos(ang), sa = Mathf.Sin(ang);
            Color32 meat = Mix(BeefC, BeefDone, c01), fat = Mix(FatC, FatDone, c01);
            if (soak.HasValue)
            {
                meat = Mix(meat, soak.Value, soakAmt * .3f);
                fat = Mix(fat, soak.Value, soakAmt * .45f);
            }

            int ext = Mathf.CeilToInt(rx + 2);
            for (int y = Mathf.FloorToInt(cy - ext); y <= cy + ext; y++)
            for (int x = Mathf.FloorToInt(cx - ext); x <= cx + ext; x++)
            {
                float dx = x + .5f - cx, dy = y + .5f - cy;
                float u = dx * ca + dy * sa, v = -dx * sa + dy * ca;
                // The slice bends into a shallow curl as it shrinks in the heat.
                v -= Sq(u / rx) * ry * curl;
                float edge = 1 + Mathf.Sin(u * 1.1f + seed) * .08f + Mathf.Sin(u * 2.3f + seed * 2) * (.05f + c01 * .07f);
                float e = Sq(u / rx) + Sq(v / ry);
                if (e > edge * 1.28f)
                    continue;
                if (e > edge)
                {
                    a.Blend(x, y, Out, .85f);
                    continue;
                }

                // 차돌 is as much fat as meat: long white streaks running the length of the slice, branching and flecked.
                float streak = Mathf.Abs(Mathf.Sin(v / ry * 3.1f + Mathf.Sin(u * .45f + seed) * 1.3f));
                bool isFat = streak < .42f || Hash(x * 3 + seed, y * 5) < .07f;
                Color32 c = isFat ? fat : meat;
                float light = .84f - v / ry * .12f + (Vn(x / 2f + seed, y / 2f) - .5f) * .1f;
                // Cooked: the frilly rim crisps golden.
                if (c01 > .5f && e > edge * .7f)
                    c = Mix(c, Hex("#c8862a"), (c01 - .5f) * 1.2f);
                a.Blend(x, y, Shade(c, light, x, y));
            }
        }

        /// <summary>A strip of onion: a thin cream arc going clear and gold.</summary>
        public static void OnionStrip(PixelCanvas a, float x, float y, float fry, int seed, Color32? soak = null)
        {
            float a0 = Hash(seed, 3) * 6.28f;
            Color32 c = Mix(OnionC, Hex("#e8c070"), C01(fry) * .6f);
            if (soak.HasValue)
                c = Mix(c, soak.Value, .35f);
            for (float t = 0; t < 2.4f; t += .15f)
            {
                int px = Mathf.RoundToInt(x + Mathf.Cos(a0 + t) * 5), py = Mathf.RoundToInt(y + Mathf.Sin(a0 + t) * 2.2f);
                a.Blend(px, py + 1, Shade(c, .45f, px, py), .8f);
                a.Blend(px, py, Shade(c, .88f, px, py), .92f - C01(fry) * .15f);
            }
        }

        /// <summary>A slanted slice of 청양고추: a green oval ring with pale seeds inside.</summary>
        public static void Cheong(PixelCanvas a, float x, float y, int seed)
        {
            float ang = Hash(seed, 5) * 3.14f, ca = Mathf.Cos(ang), sa = Mathf.Sin(ang);
            for (int py = Mathf.FloorToInt(y - 4); py <= y + 4; py++)
            for (int px = Mathf.FloorToInt(x - 4); px <= x + 4; px++)
            {
                float dx = px + .5f - x, dy = (py + .5f - y) / .75f;
                float u = dx * ca + dy * sa, v = -dx * sa + dy * ca;
                float e = Sq(u / 3.4f) + Sq(v / 1.8f);
                if (e > 1.3f)
                    continue;
                if (e > 1)
                {
                    a.Blend(px, py, Out, .7f);
                    continue;
                }

                Color32 c = e > .5f ? CheongC : Hash(px, py + seed) < .45f ? Hex("#f4ecc0") : Hex("#9ac870");
                a.Blend(px, py, Shade(c, .84f - v * .08f, px, py));
            }
        }

        /// <summary>
        /// The pot's contents seen from above: rendered fat, the 차돌, 대파 · 양파 · 마늘, the chili blooming red (or burnt),
        /// then the broth with slicks of chili oil, the noodles, 청양 and pepper.
        /// </summary>
        public static void Fill(PixelCanvas a, float cx, float cy, float rx, float ry, CdState s, float boil, float time, float stir, float portion = 1)
        {
            bool wet = s.Water > 0;
            Color32 broth = BrothColor(s);
            float lvl = wet ? C01(s.Broth / 520f) * portion : 0;
            float lrx = rx * (wet ? .78f + .22f * lvl : .7f), lry = ry * (wet ? .78f + .22f * lvl : .7f), ly = cy + (wet ? (1 - lvl) * 5 : 5);
            if (!wet)
            {
                // The oil, and the fat rendered out of the 차돌, pooling clear gold.
                float pool = C01(s.Oil) * .5f + C01(s.Render) * .5f;
                if (pool > 0)
                    a.Ellipse(cx, ly, lrx * (.55f + .4f * pool), lry * (.55f + .4f * pool), Rgba(232, 196, 110, .3f + .2f * pool));
                // The chili powder blooming into red oil.
                if (s.Powder > 0)
                {
                    float bloom = Mathf.Min(1, s.ChiliOil);
                    Color32 oil = Mix(Mix(ChiliC, ChiliOilC, bloom), Hex("#3a1408"), C01((s.ChiliOil - 1) / .6f) * .7f);
                    for (int y = Mathf.FloorToInt(ly - lry * .7f); y <= ly + lry * .7f; y++)
                    for (int x = Mathf.FloorToInt(cx - lrx * .8f); x <= cx + lrx * .8f; x++)
                    {
                        float e = Sq((x + .5f - cx) / (lrx * .8f)) + Sq((y + .5f - ly) / (lry * .7f)) + (Vn(x / 3f, y / 2f) - .5f) * .5f;
                        if (e > C01(s.Powder / 3f) * .9f + .1f)
                            continue;
                        float grain = Hash(x * 7, y * 3);
                        Color32 c = bloom < .5f && grain < .4f ? Mix(oil, Hex("#a02818"), .6f) : oil;
                        a.Blend(x, y, Shade(c, .7f + (grain > .9f ? .2f : 0), x, y), .55f + bloom * .35f);
                    }
                }
            }
            else
                RamenArt.Liquid(a, cx, ly, lrx, lry, broth, boil, time, C01(s.Powder / 3f) * Mathf.Min(1, s.ChiliOil));

            Color32? soak = wet ? broth : (Color32?)null;
            float soakAmt = wet ? .6f : 0;
            if (s.Noodle > 0 && wet)
            {
                float loose = C01(s.CookMin / 2.2f);
                RamenArt.PotNoodles(a, cx - 4, ly, loose, s.CookMin, broth, boil * time * .5f, Mathf.Min(1.2f, rx / 40f));
            }

            // The 차돌 spread round the pot (round the noodles once there is broth).
            for (int j = 0; j < Mathf.Min(6, s.Chadol); j++)
            {
                float ang = j / Mathf.Max(1, s.Chadol) * 6.28f + Hash(j, 21) * .7f + stir * .25f, d = wet && s.Noodle > 0 ? .7f + Hash(j, 23) * .15f : .38f + Hash(j, 23) * .25f;
                Slice(a, cx + Mathf.Cos(ang) * d * lrx, ly + Mathf.Sin(ang) * d * lry, s.Render, j, wet ? 1f : 1.05f, soak, soakAmt);
            }

            // Aromatics: in the oil, then floating on the broth round the noodles.
            float fry = s.Fried;
            for (int i = 0; i < 26; i++)
            {
                float ang = Hash(i, 31) * 6.28f + stir * (.6f + Hash(i, 33)), d = Mathf.Sqrt(Hash(35, i)) * (wet && s.Noodle > 0 ? .5f + Hash(i, 37) * .4f : .78f);
                float x = cx + Mathf.Cos(ang) * d * lrx, y = ly + Mathf.Sin(ang) * d * lry;
                int kind = i % 5;
                if (kind == 0 && s.Onion > 0)
                    OnionStrip(a, x + 3, y - 2, fry, i + 50, soak);
                else if (kind == 1 && s.Onion > 0)
                    OnionStrip(a, x, y, fry, i, soak);
                else if (kind == 2 && s.Pa > 0)
                    OchazukeArt.Ring(a, x, y, i);
                else if (kind == 3 && s.Garlic > 0 && !wet)
                {
                    a.FillRect(Mathf.Round(x), Mathf.Round(y), 2, 2, Mix(GarlicC, Hex("#d8a040"), fry * .6f));
                    a.FillRect(Mathf.Round(x) + 3, Mathf.Round(y) + 1, 1, 1, Mix(GarlicC, Hex("#d8a040"), fry * .6f));
                }
                else if (kind == 4 && s.Chili > 0 && wet)
                    Cheong(a, x, y, i);
            }

            for (int i = 0; i < s.Pepper * 8; i++)
                a.Blend(Mathf.RoundToInt(cx + (Hash(i, 71) - .5f) * lrx * 1.4f), Mathf.RoundToInt(ly + (Hash(73, i) - .5f) * lry * 1.3f), PepperC, .9f);
        }

        /// <summary>A plain white powder sachet (no printing), crimped at the ends.</summary>
        public static void Sachet(PixelCanvas a, float cx, float cy) => JwArt.Packet(a, cx, cy, 18, 22, Hex("#f2ece0"), Hex("#c8b48a"));
    }

    // ====================================================================== games
    internal abstract class CdGame : PhaseGame
    {
        protected readonly CdState S;
        protected static readonly Vector2 PotC = new Vector2(140, 98), ClockAt = new Vector2(36, 82), KnobAt = new Vector2(30, 156);
        protected const float Rx = 56, Ry = 20, Depth = 32;

        protected CdGame(KitchenContext k, CdState s) : base(k) => S = s;

        protected override void Commit() => S.Changed?.Invoke();

        protected static void Before(CdState s, int step)
        {
            if (step > 1 && s.RenderMin <= 0)
            {
                s.Oil = 1;
                s.Chadol = 5;
                s.RenderMin = 1.5f;
            }

            if (step > 2 && s.Stir <= 0)
            {
                s.Pa = s.Onion = s.Garlic = 1;
                s.Stir = 6;
            }

            if (step > 3 && s.ChiliSec <= 0)
            {
                s.Lower = s.Powder = 3;
                s.ChiliSec = 25;
            }

            if (step > 4 && s.Water <= 0)
            {
                s.Water = 500;
                s.Fire = 1;
            }

            if (step > 5 && s.Noodle <= 0)
            {
                s.Soup = s.Noodle = 1;
                s.BoilMin = 1.75f;
            }

            if (step > 6 && s.CookMin <= 0)
            {
                s.Chili = 1;
                s.Pepper = 2;
                s.CookMin = 4;
            }
        }

        /// <summary>The 냄비 on its burner with what is in it; the knob shows <paramref name="fire"/> of 4.</summary>
        protected void Pot(PixelCanvas a, int fire, float boil, float stir = 0)
        {
            PuddingArt.Burner(a, PotC.x, PotC.y + Depth - 10, Rx - 8, Ry - 4, fire > 0, K.Time);
            SuArt.Pot(a, PotC.x, PotC.y, Rx, Ry, Depth, c => CdArt.Fill(c, PotC.x, PotC.y + 1, Rx - 4, Ry - 3.5f, S, boil, K.Time, stir));
            if (boil > .3f)
                JokbalTacoArt.Steam(a, PotC.x - 10, PotC.y - 22, 60, boil, K.Time);
            KimchiJeonArt.Knob(a, KnobAt.x, KnobAt.y, fire);
        }

        public static void Served(PixelCanvas a, CdState s, float cx, float cy, float time, float portion = 1)
        {
            RamenArt.Bowl(a, cx, cy, 64, 23, 34, c =>
            {
                if (portion <= 0)
                    return;
                CdArt.Fill(c, cx, cy + 1, 61, 20.5f, s, 0, time, 2.3f, portion);
                // The 차돌 laid on top in a fan, the green 청양 and 대파 scattered over.
                for (int i = 0; i < Mathf.Min(6, s.Chadol); i++)
                    CdArt.Slice(c, cx + 2 + i * 6, cy - 9 + i * 2.2f, s.Render, i + 40, 1.45f, CdArt.BrothColor(s), .3f);
                for (int i = 0; i < 6 * s.Chili; i++)
                    CdArt.Cheong(c, cx - 36 + Hash(i, 81) * 30, cy - 2 + Hash(83, i) * 12, i + 9);
                OchazukeArt.RingPile(c, cx - 18, cy - 8, 10, 4, Mathf.RoundToInt(14 * s.Pa), 3);
            });
            JokbalTacoArt.Steam(a, cx - 30, cy - 34, 60, .6f, time);
        }
    }

    // ====================================================================== 1. 차돌 기름 내기
    internal sealed class CdRenderGame : CdGame
    {
        private static readonly Vector2 BottleAt = new Vector2(276, 98), PlateAt = new Vector2(262, 148);

        public CdRenderGame(KitchenContext k, CdState s) : base(k, s)
        {
            S.Reset();
            Add(new Phase
            {
                Key = "oil", Label = "식용유 (큰술)", Max = 3, Lo = 1, Hi = 1, Zone = "1큰술", Sound = Sfx.Pour, Act = .5f,
                Set = v => S.Oil = v, Text = v => $"{v:0}큰술",
                Note = v => v < 1 ? "기름 없이 볶아 차돌이 바닥에 붙었어요" : "기름이 많아 국물이 느끼해요"
            });
            Add(new Phase
            {
                Key = "chadol", Label = "차돌박이 (장)", Max = 8, Lo = 5, Hi = 5, Zone = "5장 · 100g", Sound = Sfx.Sizzle, Act = .4f,
                Set = v => S.Chadol = v, Text = v => $"{v:0}장 · {v * 20:0}g",
                Note = v => v < 5 ? "차돌이 모자라 국물이 덜 고소해요" : "차돌이 많아 국물이 느끼해요"
            });
            Add(new Phase
            {
                Key = "render", Label = "기름 내기", Kind = PhaseKind.Timed, Max = 4, Lo = 1, Hi = 2, Rate = .35f, Zone = "1~2분", Sound = Sfx.Tick,
                Weight = 2, Shout = "고소한 기름!", Set = v => S.RenderMin = v,
                Text = v => RmState.Mmss(v) + " · " + (v < .5f ? "아직 빨개요" : v < 1 ? "기름이 녹아 나와요" : v <= 2 ? "노릇하고 기름이 흥건해요" : "차돌이 바싹 타요"),
                Note = v => v < 1 ? "덜 볶아 기름이 덜 나왔어요" : "너무 볶아 차돌이 딱딱하게 탔어요"
            });
        }

        protected override string Hint => "기름 1 → 차돌 5 → 1~2분에 누르기";
        protected override string GoodNote() => $"차돌박이를 {RmState.Mmss(S.RenderMin)} 볶아 기름을 냈어요";

        public override void Skip()
        {
            S.Oil = 1;
            S.Chadol = 5;
            S.RenderMin = 1.5f;
        }

        public override void Art(PixelCanvas a)
        {
            Pot(a, 4, 0, S.RenderMin * .8f);
            if (S.Chadol > 0)
                EggplantArt.Fizz(a, PotC.x, PotC.y + 2, 36, 12, .8f, K.Time, 4);
            if (Reached("render"))
                TacoGame.Clock(a, ClockAt.x, ClockAt.y, S.RenderMin);
            if (!(Is("oil") && Acting))
                a.BlitRotated(KitchenArt.Bottle, BottleAt.x, BottleAt.y, 0, -9, -22);
            EggplantArt.Plate(a, PlateAt.x, PlateAt.y, 30, 11);
            for (int i = Mathf.RoundToInt(S.Chadol); i < 5; i++)
                CdArt.Slice(a, PlateAt.x - 16 + i * 8, PlateAt.y - 2 + (i % 2) * 2, 0, i, 1.15f);
        }

        public override void ArtTop(PixelCanvas a)
        {
            if (Is("oil") && Acting)
            {
                float r = -1.9f * Mathf.Sin(T * Mathf.PI);
                Vector2 spout = new Vector2(PotC.x + 22, PotC.y - 34);
                a.BlitRotated(KitchenArt.Bottle, Mathf.Round(spout.x - Mathf.Sin(r) * 20), Mathf.Round(spout.y + Mathf.Cos(r) * 20), r, -9, -22);
            }

            if (Is("chadol") && Acting)
            {
                float t = T, x = Mathf.Lerp(PlateAt.x, PotC.x, t), y = Mathf.Lerp(PlateAt.y - 4, PotC.y + 2, t) - Mathf.Sin(t * Mathf.PI) * 28;
                RamenArt.Chopsticks(a, x + 30, y - 40, x + 2, y - 2);
                CdArt.Slice(a, x, y, 0, 9, 1.15f);
            }

            if (Done || Acting)
                return;
            if (Is("oil") && S.Oil < 1)
                Arrow(a, BottleAt.x, BottleAt.y - 30);
            else if (Is("chadol") && S.Chadol < 5)
                Arrow(a, PlateAt.x, PlateAt.y - 14);
        }
    }

    // ====================================================================== 2. 대파 · 양파 · 마늘
    internal sealed class CdAromaGame : CdGame
    {
        private static readonly Vector2 PaAt = new Vector2(236, 150), OnionAt = new Vector2(274, 150), GarlicAt = new Vector2(272, 106);

        public CdAromaGame(KitchenContext k, CdState s) : base(k, s)
        {
            Before(S, 2);
            S.Pa = S.Onion = S.Garlic = S.Stir = 0;
            One("pa", "대파 (줌)", v => S.Pa = v, "줌", "대파를 빠뜨려 향이 약해요");
            One("onion", "양파 1/4개", v => S.Onion = v, "개", "양파를 빠뜨려 단맛이 없어요");
            One("garlic", "다진마늘 (큰술)", v => S.Garlic = v, "큰술", "마늘을 빠뜨려 국물이 밋밋해요");
            Add(new Phase
            {
                Key = "stir", Label = "충분히 볶기", Max = 12, Lo = 5, Hi = 8, Zone = "5~8번", Sound = Sfx.Stir, Act = .4f,
                Set = v => S.Stir = v, Text = v => $"{v:0}번 · " + (v < 5 ? "양파가 아직 하얘요" : v <= 8 ? "숨이 죽고 향이 나요" : "마늘이 타요"),
                Note = v => v < 5 ? "덜 볶아 양파가 아삭하고 매워요" : "너무 볶아 마늘이 탔어요"
            });
        }

        private void One(string key, string label, Action<float> set, string unit, string under) =>
            Add(new Phase
            {
                Key = key, Label = label, Max = 3, Lo = 1, Hi = 1, Zone = $"1{unit}", Sound = Sfx.Sizzle, Act = .45f,
                Set = set, Text = v => $"{v:0}{unit}", Note = v => v < 1 ? under : "너무 많이 넣었어요"
            });

        protected override string Hint => "대파 1 → 양파 1 → 마늘 1 → 5~8번 볶기";
        protected override string GoodNote() => $"대파 · 양파 · 마늘을 {S.Stir:0}번 충분히 볶았어요";

        public override void Skip()
        {
            S.Pa = S.Onion = S.Garlic = 1;
            S.Stir = 6;
        }

        public override void Art(PixelCanvas a)
        {
            Pot(a, 4, 0, 1.5f + S.Stir * .7f + (Is("stir") && Acting ? T * .7f : 0));
            EggplantArt.Fizz(a, PotC.x, PotC.y + 2, 36, 12, .7f, K.Time, 4);
            EggplantArt.Plate(a, PaAt.x, PaAt.y, 18, 8);
            EggplantArt.Plate(a, OnionAt.x, OnionAt.y, 18, 8);
            if (S.Pa <= 0 && !(Is("pa") && Acting))
                OchazukeArt.RingPile(a, PaAt.x, PaAt.y - 2, 10, 4, 14, 1);
            if (S.Onion <= 0 && !(Is("onion") && Acting))
                for (int i = 0; i < 8; i++)
                    CdArt.OnionStrip(a, OnionAt.x - 6 + (i % 4) * 4, OnionAt.y - 3 + (i / 4) * 3, 0, i);
            a.Blit(YukjeonArt.Bottle(5), GarlicAt.x - 10, GarlicAt.y - 14);
        }

        public override void ArtTop(PixelCanvas a)
        {
            if ((Is("pa") || Is("onion")) && Acting)
            {
                Vector2 from = Is("pa") ? PaAt : OnionAt;
                float t = T, x = Mathf.Lerp(from.x, PotC.x, t), y = Mathf.Lerp(from.y - 4, PotC.y, t) - Mathf.Sin(t * Mathf.PI) * 26;
                if (Is("pa"))
                    OchazukeArt.RingPile(a, x, y, 8, 3, 12, 1);
                else
                    for (int i = 0; i < 6; i++)
                        CdArt.OnionStrip(a, x - 6 + (i % 3) * 5, y + (i / 3) * 3, 0, i);
            }

            if (Is("garlic") && Acting)
            {
                float t = T, k = Mathf.Min(1, t * 1.6f);
                DongpoArt.Spoon(a, Mathf.Lerp(GarlicAt.x, PotC.x + 4, k), Mathf.Lerp(GarlicAt.y - 8, PotC.y - 24, k), CdArt.GarlicC, t > .6f ? (t - .6f) * 2.5f : 0);
            }

            if (Is("stir") && !Done)
            {
                float ang = Acting ? T * Mathf.PI * 2 : 0;
                GangDoenjangArt.WoodSpoon(a, PotC.x + Mathf.Cos(ang) * 24, PotC.y - 2 + Mathf.Sin(ang) * 6, .3f);
            }

            if (Done || Acting)
                return;
            if (Is("pa") && S.Pa < 1)
                Arrow(a, PaAt.x, PaAt.y - 14);
            else if (Is("onion") && S.Onion < 1)
                Arrow(a, OnionAt.x, OnionAt.y - 14);
            else if (Is("garlic") && S.Garlic < 1)
                Arrow(a, GarlicAt.x, GarlicAt.y - 18);
        }
    }

    // ====================================================================== 3. 약불 · 고추기름
    internal sealed class CdChiliGame : CdGame
    {
        private static readonly Vector2 PowderAt = new Vector2(268, 112);

        public CdChiliGame(KitchenContext k, CdState s) : base(k, s)
        {
            Before(S, 3);
            S.Lower = S.Powder = S.ChiliSec = 0;
            Add(new Phase
            {
                Key = "lower", Label = "불 줄이기 (칸)", Max = 4, Lo = 3, Hi = 3, Zone = "약불까지 3칸", Sound = Sfx.Tick, Act = .3f,
                Set = v => S.Lower = v, Text = v => (4 - v) switch { 4 => "센불", 3 => "중강불", 2 => "중불", 1 => "약불", _ => "꺼짐" },
                Note = v => v < 3 ? "불이 세서 고춧가루가 금세 타요" : "불을 꺼 버려 고추기름이 안 나와요"
            });
            Add(new Phase
            {
                Key = "powder", Label = "고춧가루 (반 큰술)", Max = 5, Lo = 3, Hi = 3, Zone = "1.5큰술", Sound = Sfx.Salt, Act = .45f,
                Set = v => S.Powder = v, Text = v => $"{v * .5f:0.#}큰술",
                OnTap = () => Toss(PotC + new Vector2(0, -26), PotC + new Vector2(0, 2), CdArt.ChiliC, 14, 26),
                Note = v => v < 3 ? "고춧가루가 모자라 국물이 허여멀개요" : "고춧가루가 많아 텁텁하고 매워요"
            });
            Add(new Phase
            {
                Key = "fry", Label = "고추기름 볶기", Kind = PhaseKind.Timed, Max = 50, Lo = 20, Hi = 30, Rate = 4, Zone = "20~30초", Sound = Sfx.Tick,
                Weight = 2, Shout = "빨간 기름!", Set = v => S.ChiliSec = v,
                Text = v => $"{v:0}초 · " + (v < 10 ? "가루가 겉돌아요" : v < 20 ? "기름이 물들기 시작해요" : v <= 30 ? "빨간 고추기름이에요" : v <= 36 ? "검게 변해요" : "타서 쓴 냄새가 나요"),
                Note = v => v < 20 ? "덜 볶아 고추기름이 안 나와 가루가 떠요" : "고춧가루가 타서 국물이 써요"
            });
        }

        protected override string Hint => "불 3칸 내리기 → 고춧가루 3 → 20~30초에 누르기";
        protected override string GoodNote() => $"약불에 고춧가루를 {S.ChiliSec:0}초 볶아 고추기름을 냈어요";

        public override void Skip()
        {
            S.Lower = S.Powder = 3;
            S.ChiliSec = 25;
        }

        public override void Art(PixelCanvas a)
        {
            Pot(a, 4 - Mathf.RoundToInt(S.Lower), 0, 6);
            if (S.Powder > 0)
                EggplantArt.Fizz(a, PotC.x, PotC.y + 2, 30, 10, .4f, K.Time, 6);
            if (Reached("fry"))
            {
                // A seconds dial: the hand sweeps once per minute.
                float ang = S.ChiliSec / 60f * Mathf.PI * 2 - Mathf.PI / 2;
                a.Ellipse(ClockAt.x, ClockAt.y, 15, 15, KitchenArt.Out);
                a.Ellipse(ClockAt.x, ClockAt.y, 13.5f, 13.5f, Hex("#f6f0e2"));
                for (int i = 0; i < 12; i++)
                {
                    float t = i / 12f * Mathf.PI * 2;
                    a.FillRect(Mathf.Round(ClockAt.x + Mathf.Cos(t) * 11), Mathf.Round(ClockAt.y + Mathf.Sin(t) * 11), 1, 1, KitchenArt.Out);
                }

                // The 20~30 second band in green.
                for (float t = 20; t <= 30; t += .5f)
                {
                    float g = t / 60f * Mathf.PI * 2 - Mathf.PI / 2;
                    a.FillRect(Mathf.Round(ClockAt.x + Mathf.Cos(g) * 9), Mathf.Round(ClockAt.y + Mathf.Sin(g) * 9), 2, 2, Hex("#5aa84a"));
                }

                for (float r = 0; r < 11; r += .5f)
                    a.FillRect(Mathf.Round(ClockAt.x + Mathf.Cos(ang) * r), Mathf.Round(ClockAt.y + Mathf.Sin(ang) * r), 1, 1, Hex("#c8301c"));
            }

            a.Blit(YukjeonArt.Bottle(2), PowderAt.x - 10, PowderAt.y - 14);
        }

        public override void ArtTop(PixelCanvas a)
        {
            if (Is("powder") && Acting)
            {
                float t = T, k = Mathf.Min(1, t * 1.6f);
                DongpoArt.Spoon(a, Mathf.Lerp(PowderAt.x, PotC.x + 4, k), Mathf.Lerp(PowderAt.y - 8, PotC.y - 26, k), CdArt.ChiliC, t > .6f ? (t - .6f) * 2.5f : 0);
            }

            if (Is("fry") && !Done)
            {
                float ang = K.Time * 4;
                GangDoenjangArt.WoodSpoon(a, PotC.x + Mathf.Cos(ang) * 22, PotC.y - 2 + Mathf.Sin(ang) * 6, .3f);
            }

            if (Done || Acting)
                return;
            if (Is("lower") && S.Lower < 3)
                Arrow(a, KnobAt.x, KnobAt.y - 14);
            else if (Is("powder") && S.Powder < 3)
                Arrow(a, PowderAt.x, PowderAt.y - 18);
        }
    }

    // ====================================================================== 4. 물 500ml
    internal sealed class CdWaterGame : CdGame
    {
        private static readonly Vector2 JugAt = new Vector2(276, 104);
        private float pour;

        public CdWaterGame(KitchenContext k, CdState s) : base(k, s)
        {
            Before(S, 4);
            S.Water = S.Fire = 0;
            Add(new Phase
            {
                Key = "water", Label = "물 붓기", Kind = PhaseKind.Hold, Max = 800, Lo = 480, Hi = 520, Rate = 90, Zone = "500ml", Mid = 70, Far = 40,
                Sound = Sfx.Pour, Shout = "떼기!", Set = v => S.Water = v, Text = v => $"{v:0}ml",
                Note = v => v < 480 ? "물이 적어 국물이 짜고 금세 졸아요" : "물이 많아 국물이 싱거워요"
            });
            Add(new Phase
            {
                Key = "fire", Label = "센불로 올리기", Kind = PhaseKind.Anim, Dur = 1, Graded = false,
                Text = v => v < .5f ? "손잡이 돌리는 중" : "센불", Set = v => S.Fire = v
            });
        }

        protected override string Hint => "누르고 붓기 → 500ml에서 떼기";
        protected override string GoodNote() => $"물 {S.Water:0}ml를 부었어요";

        public override void Skip()
        {
            S.Water = 500;
            S.Fire = 1;
        }

        protected override void Tick(float dt)
        {
            pour = Holding && Is("water") ? Mathf.Min(1, pour + dt * 6) : Mathf.Max(0, pour - dt * 6);
            if (Holding && R < dt * 4)
                K.Play(Sfx.Pour);
        }

        public override void Art(PixelCanvas a)
        {
            Pot(a, S.Fire >= .5f ? 4 : 1, S.Water > 0 ? .2f : 0, 6);
            if (pour <= 0)
                a.Blit(EggplantArt.Cup(Reached("fire") ? 0 : 1, false), JugAt.x - 11, JugAt.y - 13);
        }

        public override void ArtTop(PixelCanvas a)
        {
            if (pour <= 0)
                return;
            float r = -1.6f * pour;
            a.BlitRotated(EggplantArt.Cup(1, false), PotC.x + 30, PotC.y - 36, r, -11, -13);
            if (Holding)
                for (float y = PotC.y - 32; y < PotC.y + 2; y++)
                    a.FillRect(Mathf.Round(PotC.x + 18 + Mathf.Sin(y * .5f + K.Time * 20) * .5f), y, 3, 1, Mix(CdArt.WaterC, Hex("#ffffff"), .3f), .9f);
        }
    }

    // ====================================================================== 5. 스프 · 끓으면 면
    internal sealed class CdBoilGame : CdGame
    {
        private static readonly Vector2 SoupAt = new Vector2(268, 150), NoodleAt = new Vector2(262, 106);

        public CdBoilGame(KitchenContext k, CdState s) : base(k, s)
        {
            Before(S, 5);
            S.Soup = S.BoilMin = S.Noodle = 0;
            Add(new Phase
            {
                Key = "soup", Label = "분말스프", Max = 2, Lo = 1, Hi = 1, Zone = "1봉", Sound = Sfx.Salt, Act = .5f,
                Set = v => S.Soup = v, Text = v => $"{v:0}봉",
                OnTap = () => Toss(PotC + new Vector2(0, -28), PotC + new Vector2(0, 2), Hex("#f0e0c0"), 14, 30),
                Note = v => v < 1 ? "스프를 빠뜨려 국물이 맹탕이에요" : "스프를 두 봉 넣어 짜요"
            });
            Add(new Phase
            {
                Key = "boil", Label = "끓어오를 때까지", Kind = PhaseKind.Timed, Max = 3.5f, Lo = 1.5f, Hi = 2, Rate = .25f, Zone = "팔팔", Sound = Sfx.Tick,
                Weight = 2, Shout = "팔팔 끓어요!", Set = v => S.BoilMin = v,
                Text = v => RmState.Mmss(v) + " · " + (v < .8f ? "잠잠해요" : v < 1.5f ? "작은 기포가 올라와요" : v <= 2 ? "팔팔 끓어요" : "국물이 졸아요"),
                Note = v => v < 1.5f ? "끓기 전에 면을 넣어 면이 퍼졌어요" : "너무 끓여 국물이 졸았어요"
            });
            Add(new Phase
            {
                Key = "noodle", Label = "사리곰탕 면", Max = 2, Lo = 1, Hi = 1, Zone = "1개", Sound = Sfx.Plop, Act = .55f,
                Set = v => S.Noodle = v, Text = v => $"{v:0}개", Note = v => v < 1 ? "면을 넣지 않았어요" : "면은 1개예요"
            });
        }

        protected override string Hint => "스프 1 → 끓으면 누르기 → 면 1";
        protected override string GoodNote() => $"스프를 풀고 {RmState.Mmss(S.BoilMin)} 끓어오를 때 면을 넣었어요";

        public override void Skip()
        {
            S.Soup = S.Noodle = 1;
            S.BoilMin = 1.75f;
        }

        public override void Art(PixelCanvas a)
        {
            float boil = Mathf.Clamp01((S.BoilMin - .4f) / 1.1f);
            Pot(a, 4, boil, 6 + S.BoilMin);
            if (Reached("boil"))
                TacoGame.Clock(a, ClockAt.x, ClockAt.y, S.BoilMin);
            if (S.Soup <= 0 && !(Is("soup") && Acting))
                CdArt.Sachet(a, SoupAt.x, SoupAt.y - 6);
            EggplantArt.Plate(a, NoodleAt.x, NoodleAt.y + 6, 26, 10);
            if (S.Noodle <= 0 && !(Is("noodle") && Acting))
                RamenArt.DryBlock(a, NoodleAt.x, NoodleAt.y, 34, 16);
        }

        public override void ArtTop(PixelCanvas a)
        {
            if (Is("soup") && Acting)
                CdArt.Sachet(a, Mathf.Lerp(SoupAt.x, PotC.x + 6, T), Mathf.Lerp(SoupAt.y - 6, PotC.y - 34, T));
            if (Is("noodle") && Acting)
            {
                float t = T, x = Mathf.Lerp(NoodleAt.x, PotC.x, t), y = Mathf.Lerp(NoodleAt.y, PotC.y - 4, t) - Mathf.Sin(t * Mathf.PI) * 26;
                RamenArt.DryBlock(a, x, y, 34, 16);
            }

            if (Done || Acting)
                return;
            if (Is("soup") && S.Soup < 1)
                Arrow(a, SoupAt.x, SoupAt.y - 22);
            else if (Is("noodle") && S.Noodle < 1)
                Arrow(a, NoodleAt.x, NoodleAt.y - 16);
        }
    }

    // ====================================================================== 6. 청양 · 후추 · 면 익히기
    internal sealed class CdCookGame : CdGame
    {
        private static readonly Vector2 ChiliAt = new Vector2(250, 150), PepperAt = new Vector2(292, 150);

        public CdCookGame(KitchenContext k, CdState s) : base(k, s)
        {
            Before(S, 6);
            S.Chili = S.Pepper = S.CookMin = 0;
            Add(new Phase
            {
                Key = "chili", Label = "청양고추", Max = 3, Lo = 1, Hi = 1, Zone = "1개", Sound = Sfx.Plop, Act = .5f,
                Set = v => S.Chili = v, Text = v => $"{v:0}개",
                Note = v => v < 1 ? "청양을 빠뜨려 칼칼하지 않아요" : "청양이 많아 너무 매워요"
            });
            Add(new Phase
            {
                Key = "pepper", Label = "후추 톡톡", Max = 5, Lo = 2, Hi = 3, Zone = "2~3번", Sound = Sfx.Salt, Act = .35f,
                Set = v => S.Pepper = v, Text = v => $"{v:0}번",
                OnTap = () => Toss(PotC + new Vector2(0, -30), PotC + new Vector2(0, 0), CdArt.PepperC, 8, 26),
                Note = v => v < 2 ? "후추가 모자라 차돌 누린내가 나요" : "후추가 많아 매캐해요"
            });
            Add(new Phase
            {
                Key = "cook", Label = "면 익히기", Kind = PhaseKind.Timed, Max = 6.5f, Lo = 3.5f, Hi = 4.5f, Rate = .6f, Zone = "3분 30초~4분 30초", Sound = Sfx.Tick,
                Weight = 2, Shout = "면이 익었어요!", Set = v => S.CookMin = v,
                Text = v => RmState.Mmss(v) + " · " + (v < 2 ? "면이 아직 덩어리예요" : v < 3.5f ? "면이 풀리고 있어요" : v <= 4.5f ? "면이 꼬들하게 익었어요" : "면이 퍼져요"),
                Note = v => v < 3.5f ? "면이 덜 익어 딱딱해요" : "너무 끓여 면이 퍼졌어요"
            });
        }

        protected override string Hint => "청양 1 → 후추 2~3 → 3분 30초~4분 30초에 누르기";
        protected override string GoodNote() => $"청양과 후추를 넣고 면을 {RmState.Mmss(S.CookMin)} 익혔어요";

        public override void Skip()
        {
            S.Chili = 1;
            S.Pepper = 2;
            S.CookMin = 4;
        }

        public override void Art(PixelCanvas a)
        {
            Pot(a, 4, .9f, 8 + S.CookMin);
            if (Reached("cook"))
                TacoGame.Clock(a, ClockAt.x, ClockAt.y, S.CookMin);
            EggplantArt.Plate(a, ChiliAt.x, ChiliAt.y, 18, 8);
            if (S.Chili <= 0 && !(Is("chili") && Acting))
                for (int i = 0; i < 6; i++)
                    CdArt.Cheong(a, ChiliAt.x - 8 + (i % 3) * 7, ChiliAt.y - 2 + (i / 3) * 4, i);
            if (!(Is("pepper") && Acting))
                a.Blit(PulledPorkArt.Jar(CdArt.PepperC, Hex("#2a2a2a")), PepperAt.x - 7, PepperAt.y - 10);
        }

        public override void ArtTop(PixelCanvas a)
        {
            if (Is("chili") && Acting)
            {
                float t = T, x = Mathf.Lerp(ChiliAt.x, PotC.x, t), y = Mathf.Lerp(ChiliAt.y - 4, PotC.y, t) - Mathf.Sin(t * Mathf.PI) * 26;
                for (int i = 0; i < 5; i++)
                    CdArt.Cheong(a, x - 8 + i * 4, y + (i % 2) * 2, i);
            }

            if (Is("pepper") && Acting)
                a.BlitRotated(PulledPorkArt.Jar(CdArt.PepperC, Hex("#2a2a2a")), PotC.x + 2, PotC.y - 44 + Mathf.Sin(T * Mathf.PI * 2) * 3, 2.6f, -7, -10);

            if (Done || Acting)
                return;
            if (Is("chili") && S.Chili < 1)
                Arrow(a, ChiliAt.x, ChiliAt.y - 12);
            else if (Is("pepper") && S.Pepper < 2)
                Arrow(a, PepperAt.x, PepperAt.y - 14);
        }
    }

    // ====================================================================== 7. 간 맞춰 담기
    internal sealed class CdTasteGame : CdGame
    {
        private static readonly Vector2 SpoonAt = new Vector2(250, 96), JugAt = new Vector2(286, 104), SoupAt = new Vector2(268, 152), BowlAt = new Vector2(168, 116);
        private readonly int needWater, needSoup;

        public CdTasteGame(KitchenContext k, CdState s) : base(k, s)
        {
            Before(S, 7);
            S.Taste = S.AddWater = S.AddSoup = S.Bowl = 0;
            // How much it needs, from how far it boiled down: water 50ml at a time while salty, soup a pinch at a time while flat.
            float salt = S.Salt;
            while (needWater < 6 && salt > 1.1f)
            {
                needWater++;
                S.AddWater = needWater;
                salt = S.Salt;
            }

            while (needSoup < 6 && salt < .92f)
            {
                needSoup++;
                S.AddSoup = needSoup;
                salt = S.Salt;
            }

            S.AddWater = S.AddSoup = 0;
            Add(new Phase
            {
                Key = "taste", Label = "국물 맛보기", Max = 2, Lo = 1, Hi = 1, Zone = "1번", Sound = Sfx.Tap, Act = .7f,
                Set = v => S.Taste = v, Text = v => v <= 0 ? "아직" : CdState.SaltOf(S.Salt),
                Note = v => v < 1 ? "맛을 보지 않고 담았어요" : "맛은 한 번이면 돼요"
            });
            Add(new Phase
            {
                Key = "water", Label = "짜면 물 (50ml)", Max = 6, Lo = needWater, Hi = needWater, Zone = needWater == 0 ? "넣지 않기" : $"{needWater * 50}ml", Sound = Sfx.Pour, Act = .45f,
                Set = v => S.AddWater = v, Text = v => $"{v * 50:0}ml · " + CdState.SaltOf(S.Salt),
                Note = v => v < needWater ? "물을 덜 넣어 국물이 짜요" : "물을 너무 넣어 국물이 싱거워요"
            });
            Add(new Phase
            {
                Key = "soup", Label = "싱거우면 스프 (꼬집)", Max = 6, Lo = needSoup, Hi = needSoup, Zone = needSoup == 0 ? "넣지 않기" : $"{needSoup}꼬집", Sound = Sfx.Salt, Act = .4f,
                Set = v => S.AddSoup = v, Text = v => $"{v:0}꼬집 · " + CdState.SaltOf(S.Salt),
                Note = v => v < needSoup ? "스프를 덜 넣어 싱거워요" : "스프를 더 넣어 짜졌어요"
            });
            Add(new Phase
            {
                Key = "bowl", Label = "그릇에 담기", Kind = PhaseKind.Anim, Dur = 1.4f, Graded = false,
                Set = v => S.Bowl = v, Text = v => v < 1 ? "담는 중" : "담았어요"
            });
        }

        protected override string Hint => needWater > 0 ? $"맛보기 1 → 물 {needWater}번 → 스프 넣지 않기 → 담기" : needSoup > 0 ? $"맛보기 1 → 물 넣지 않기 → 스프 {needSoup}번 → 담기" : "맛보기 1 → 넣지 않기 → 담기";
        protected override string GoodNote() => $"맛보고 간을 맞춰 국물 {S.Broth:0}ml로 담았어요";

        public override void Skip()
        {
            S.Taste = S.Bowl = 1;
            S.AddWater = needWater;
            S.AddSoup = needSoup;
        }

        public override void Art(PixelCanvas a)
        {
            bool serving = Reached("bowl");
            if (!serving)
            {
                Pot(a, 4, .9f, 12);
                EggplantArt.Plate(a, SpoonAt.x, SpoonAt.y + 4, 14, 6);
                a.Blit(EggplantArt.Cup(1 - S.AddWater / 6f, false), JugAt.x - 11, JugAt.y - 13);
                CdArt.Sachet(a, SoupAt.x, SoupAt.y - 6);
            }
            else
            {
                // The pot is poured out into the bowl.
                float t = S.Bowl;
                Served(a, S, BowlAt.x, BowlAt.y, K.Time, t);
                if (t < 1)
                {
                    float tilt = Mathf.Sin(t * Mathf.PI);
                    SuArt.Pot(a, BowlAt.x - 60 + tilt * 6, BowlAt.y - 58 + tilt * 6, 36, 13, 20);
                    for (float y = BowlAt.y - 46; y < BowlAt.y - 4; y++)
                        a.FillRect(Mathf.Round(BowlAt.x - 28 + Mathf.Sin(y * .4f) * .6f), y, 4, 1, CdArt.BrothColor(S), .9f * tilt);
                }
            }
        }

        public override void ArtTop(PixelCanvas a)
        {
            if (Is("taste") && Acting)
            {
                float t = T;
                DongpoArt.Spoon(a, Mathf.Lerp(PotC.x, SpoonAt.x, t), Mathf.Lerp(PotC.y - 4, SpoonAt.y - 20, t) - Mathf.Sin(t * Mathf.PI) * 10, CdArt.BrothColor(S), 0);
            }

            if (Is("water") && Acting)
            {
                float r = -1.6f * Mathf.Sin(T * Mathf.PI);
                a.BlitRotated(EggplantArt.Cup(1, false), PotC.x + 30, PotC.y - 36, r, -11, -13);
            }

            if (Is("soup") && Acting)
                CdArt.Sachet(a, PotC.x + 8, PotC.y - 34 + Mathf.Sin(T * Mathf.PI * 2) * 3);

            if (Done || Acting)
                return;
            if (Is("taste") && S.Taste < 1)
                Arrow(a, PotC.x, PotC.y - 30);
            else if (Is("water") && S.AddWater < needWater)
                Arrow(a, JugAt.x, JugAt.y - 20);
            else if (Is("soup") && S.AddSoup < needSoup)
                Arrow(a, SoupAt.x, SoupAt.y - 22);
        }
    }
}
