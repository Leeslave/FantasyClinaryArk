using System;
using UnityEngine;
using static FantasyClinaryArk.Px;

namespace FantasyClinaryArk
{
    /// <summary>
    /// One B03 화이트라구 (하츠 레시피). The source gives four ingredients (간 소고기, 살시치아, 샐러리, 버섯) and a
    /// supplemented order (보완 예시): celery and mushrooms chopped fine and the 살시치아 taken out of its casing; the
    /// sausage and beef fried in the pan, broken up, the celery and mushrooms added and fried until their water has gone;
    /// stock added a little at a time and reduced on a low flame, a little milk or cream to the thickness wanted; the boiled
    /// pasta tossed through, 면수 to loosen it if needed. Decided here: 셀러리 1대 = 6~9번, 양송이 4개 = 5~8번, 살시치아 2개
    /// 껍질 벗겨 3~5번 풀기, 식용유 1큰술, 간 소고기 150g, 덩어리 풀기 6~10번, 볶기 3~4분, 채소 볶기 4~6번 섞어 4~6분, 불 2칸
    /// 내려 약불, 육수 '조금씩' = 50ml씩 3~4번, 졸이기 6~8분, 우유 0~2큰술(선택), 파스타 100g 9분 포장보다 1분 짧게 8~9분,
    /// 면수 3~5큰술, 버무리기 5~8번, 면수는 소스가 되직한 만큼 한 큰술씩.
    /// </summary>
    internal sealed class WrState
    {
        public float Celery = 7, Mush = 6, Peel = 1, Crumble = 4;
        public float Oil = 1, Sausage = 1, Beef = 1, Break = 8, BrownMin = 3.5f;
        public float Veg = 1, Stir = 5, SweatMin = 5;
        public float Lower = 2, Stock = 4, SimmerMin = 7, Milk = 1;
        public float Pasta = 1, Loosen = 2, BoilMin = 8.5f, Reserve = 4, Drained = 1;
        public float InPan = 1, Toss = 6, AddWater, Plated = 1;
        public Action Changed;

        private static float C01(float v) => Mathf.Clamp01(v);

        /// <summary>The meat's browning: 0 raw pink, 1 grey-brown and caught golden at the edges (3~4 minutes), past it dry and dark.</summary>
        public float Brown => C01(BrownMin / 3.4f) + C01((BrownMin - 4.6f) / 2) * .6f;

        /// <summary>The water the celery and mushrooms give off, still in the pan (ml): it comes out, then boils away.</summary>
        public float VegWater => Veg <= 0 ? 0 : 40 * C01(SweatMin / 1.5f) * (1 - C01((SweatMin - 1.5f) / 3.5f));

        /// <summary>The sauce liquid in the pan (ml): the stock and milk, reduced on the low flame, then loosened with 면수.</summary>
        public float Liquid => Mathf.Max(0, Stock * 50 * (1 - C01(SimmerMin / 14f)) + Milk * 10 - InPan * 30 + AddWater * 15 + VegWater);

        /// <summary>How creamy-pale the sauce is: stock alone is a light amber, the milk turns it ivory.</summary>
        public float Cream => C01(Milk / 2f);

        public void Reset()
        {
            Celery = Mush = Peel = Crumble = Oil = Sausage = Beef = Break = BrownMin = 0;
            Veg = Stir = SweatMin = Lower = Stock = SimmerMin = Milk = 0;
            Pasta = Loosen = BoilMin = Reserve = Drained = InPan = Toss = AddWater = Plated = 0;
            Changed?.Invoke();
        }

        public static string LiquidOf(float ml) => ml > 140 ? "국물이 흥건해요" : ml >= 55 ? "자작하게 졸았어요" : ml >= 30 ? "되직해요" : "바닥이 말라요";

        public static string SweatOf(float min) =>
            min <= 0 ? "아직" : min < 1.5f ? "채소에서 물이 나와요" : min < 4 ? "물이 졸고 있어요" : min <= 6 ? "수분이 날아가 고소해요" : "바닥이 눌어요";

        /// <summary>The result card's one line: the few amounts that make this dish. It has to fit the card (the sim measures it).</summary>
        public string Summary() => $"고기 {RmState.Mmss(BrownMin)} · 졸임 {RmState.Mmss(SimmerMin)} · 면 {RmState.Mmss(BoilMin)}";
    }

    internal static class WhiteRagu
    {
        public static PotatoKitchen.CustomCourse Course(Recipe recipe)
        {
            var s = new WrState();
            var course = new PotatoKitchen.CustomCourse
            {
                Dish = "화이트라구",
                Stage = recipe.Id,
                FinishLabel = "완성된 화이트라구 보기",
                GoodLine = "토마토 없이도 고기 맛이 진해! 살시치아 향에 버섯이 고소하고, 소스가 면에 촉촉하게 감겨.",
                BadLine = "음… 소스가 흥건하거나 말라붙었어. 육수는 조금씩, 약불에서 자작하게 졸여 봐!",
            };
            s.Changed = () => course.Measure = s.Summary();
            course.Reset = s.Reset;
            course.DrawResult = (art, k) =>
            {
                WrGame.Served(art, s, 160, 110, k.Time);
                k.Parts.Draw(art);
            };
            course.Steps = new[]
            {
                new PotatoKitchen.StepDef
                {
                    Name = "채소 잘게 썰고 살시치아 풀기", Time = 50, Demo = PotatoKitchen.Demo.Tap,
                    Make = k => new WrPrepGame(k, s),
                    Desc = "셀러리 50g을 6~9번, 양송이 100g을 5~8번 잘게 썰어요. 살시치아 150g은 껍질을 벗기고 속을 3~5번 풀어 둬요.",
                    Hint = "셀러리 6~9 → 버섯 5~8 → 껍질 1 → 풀기 3~5", Clue = "보완 1 · 셀러리와 버섯을 잘게, 살시치아는 껍질 벗겨 속을 풀어"
                },
                new PotatoKitchen.StepDef
                {
                    Name = "살시치아 · 소고기 풀어 볶기", Time = 50, Stove = true, Demo = PotatoKitchen.Demo.Tap,
                    Make = k => new WrMeatGame(k, s),
                    Desc = "팬에 식용유 1큰술, 살시치아와 간 소고기 150g을 넣어요. 주걱으로 6~10번 덩어리를 풀고, 고기가 노릇해지는 3~4분에 눌러요.",
                    Hint = "기름 1 → 살시치아 1 → 소고기 1 → 풀기 6~10 → 3~4분에 누르기", Clue = "보완 2 · 살시치아와 간 소고기를 덩어리를 풀어가며 볶는다"
                },
                new PotatoKitchen.StepDef
                {
                    Name = "셀러리 · 버섯 넣어 수분 날리기", Time = 45, Stove = true, Demo = PotatoKitchen.Demo.Tap,
                    Make = k => new WrVegGame(k, s),
                    Desc = "썰어 둔 셀러리와 버섯을 넣고 4~6번 섞어요. 채소에서 나온 물이 다 졸아 고소해지는 4~6분에 눌러요.",
                    Hint = "채소 1 → 섞기 4~6 → 4~6분에 누르기", Clue = "보완 2 · 셀러리와 버섯을 넣어 수분이 줄어들 때까지"
                },
                new PotatoKitchen.StepDef
                {
                    Name = "육수 조금씩, 약불에 졸이기", Time = 55, Stove = true, Demo = PotatoKitchen.Demo.Tap,
                    Make = k => new WrSimmerGame(k, s),
                    Desc = "불을 2칸 내려 약불로 줄여요. 육수를 50ml씩 3~4번 나눠 붓고, 자작해지는 6~8분에 눌러요. 우유는 선택이라 0~2큰술만 넣어요.",
                    Hint = "불 2칸 내리기 → 육수 3~4 → 6~8분에 누르기 → 우유 0~2", Clue = "보완 3 · 육수를 조금씩, 약불에서 졸이고 우유로 농도"
                },
                new PotatoKitchen.StepDef
                {
                    Name = "파스타 면 삶기", Time = 50, Stove = true, Demo = PotatoKitchen.Demo.Tap,
                    Make = k => new WrBoilGame(k, s),
                    Desc = "끓는 물에 파스타 100g을 넣고 2~3번 저어요. 포장 시간보다 1분 짧게(8~9분) 삶아 누르고, 면수 3~5큰술을 떠 둬요.",
                    Hint = "면 1 → 젓기 2~3 → 8~9분에 누르기 → 면수 3~5", Clue = "보완 4 · 삶은 파스타 면 (보완 재료)"
                },
                new PotatoKitchen.StepDef
                {
                    Name = "소스에 버무려 면수로 농도", Time = 45, Stove = true, Demo = PotatoKitchen.Demo.Tap,
                    Make = k => new WrTossGame(k, s),
                    Desc = "면을 집게로 팬에 옮겨 5~8번 버무려요. 보완 배합은 2인분 소스예요. 면 100g에는 소스 절반을 덜어 쓰고, 되직하면 면수를 한 큰술씩 넣어 '자작하게'에 맞추고 접시에 담아요.",
                    Hint = "면 1 → 버무리기 5~8 → 면수 맞추기 → 담기", Clue = "보완 4 · 파스타를 소스에 버무리고 면수로 농도"
                }
            };
            course.Measure = s.Summary();
            return course;
        }
    }

    // ====================================================================== art
    /// <summary>
    /// B03 화이트라구: a pale ribbed celery stalk chopped to little green dice, white button mushrooms chopped to beige
    /// bits, plump raw 살시치아 in their shiny casings pressed out into pink crumbled meat flecked with fennel and pepper;
    /// in the pan pink mince broken up and browning to grey-brown with golden edges, the vegetables sweating their water
    /// out and drying, stock poured in as a light amber pool and milk turning it ivory, reducing to a glossy pale sauce
    /// that clings to the pasta.
    /// </summary>
    internal static class WrArt
    {
        private static readonly Color32 Out = KitchenArt.Out;
        public static readonly Color32 CeleryC = Hex("#9cc860"), CeleryPale = Hex("#d8ecb0"), MushC = Hex("#eadcc4"), MushGill = Hex("#8a6a50"),
            SausageC = Hex("#d88470"), CasingC = Hex("#e8a08a"), RawC = Hex("#e09a90"), BrownC = Hex("#9a6848"), StockC = Hex("#e0b870"),
            MilkC = Hex("#f4ecd8"), SauceC = Hex("#e6d2aa");

        private static Color32 Shade(Color32 c, float l, int x, int y) => DongpoArt.Shade(c, l, x, y);
        private static float C01(float v) => Mathf.Clamp01(v);

        /// <summary>The meat colour for <paramref name="brown"/> (0 raw … 1 browned … past 1.3 dry and dark).</summary>
        public static Color32 Meat(float brown) =>
            brown <= 1 ? Mix(RawC, BrownC, C01(brown)) : Mix(BrownC, Hex("#4a2a18"), C01((brown - 1) / .6f));

        /// <summary>The sauce: light amber stock, ivory with milk, paler and more opaque as it reduces.</summary>
        public static Color32 Sauce(WrState s) => Mix(Mix(StockC, SauceC, .4f), MilkC, s.Cream * .6f);

        /// <summary>A stalk of celery lying on the board: pale green ribs, the leafy end gone, cut back from the left.</summary>
        public static void Stalk(PixelCanvas a, float x0, float x1, float cy, float left)
        {
            float xs = Mathf.Lerp(x1, x0, C01(left));
            if (left <= .02f)
                return;
            for (int y = Mathf.FloorToInt(cy - 8); y <= cy + 7; y++)
            for (int x = Mathf.FloorToInt(xs - 1); x <= x1 + 1; x++)
            {
                float v = (y + .5f - cy) / 7f;
                bool inside = Mathf.Abs(v) <= 1 && x >= xs && x <= x1;
                if (!inside)
                {
                    if (Mathf.Abs(v) <= 1.25f && x >= xs - 1 && x <= x1 + 1)
                        a.Blend(x, y, Out);
                    continue;
                }

                bool rib = Mathf.Abs(Mathf.Sin(v * 7.5f)) < .25f;
                Color32 c = x < xs + 2 && left < .98f ? CeleryPale : rib ? Mix(CeleryC, CeleryPale, .45f) : CeleryC;
                a.Blend(x, y, Shade(c, .9f - v * .22f, x, y));
            }
        }

        /// <summary>A heap of celery diced small: little green squares, pale where they were cut.</summary>
        public static void CeleryDice(PixelCanvas a, float cx, float cy, int n, int seed, float fry = 0, Color32? coat = null)
        {
            for (int i = 0; i < n; i++)
            {
                float ang = Hash(i, 3 + seed) * 6.28f, d = Mathf.Sqrt(Hash(seed + 5, i));
                int x = Mathf.RoundToInt(cx + Mathf.Cos(ang) * d * 14), y = Mathf.RoundToInt(cy + Mathf.Sin(ang) * d * 6 - (1 - d) * 3);
                Color32 c = Mix(Hash(i, 7) < .5f ? CeleryC : CeleryPale, Hex("#b8a050"), C01(fry) * .35f);
                if (coat.HasValue)
                    c = Mix(c, coat.Value, .25f);
                a.FillRect(x - 1, y - 1, 5, 5, Out, .6f);
                a.FillRect(x, y, 3, 3, Shade(c, .88f, x, y));
                a.FillRect(x, y, 3, 1, Shade(Mix(c, CeleryPale, .5f), 1, x, y));
                a.FillRect(x, y + 2, 3, 1, Shade(c, .62f, x, y));
            }
        }

        /// <summary>A whole button mushroom on its side: a white dome cap over a short stem.</summary>
        public static void Mushroom(PixelCanvas a, float cx, float cy, float k = 1)
        {
            a.Ellipse(cx + 1, cy + 4 * k, 6 * k, 2, Rgba(0, 0, 0, .25f));
            a.FillRect(cx - 2 * k, cy, 4 * k + 1, 4 * k, Out);
            a.FillRect(cx - 2 * k + 1, cy, 4 * k - 1, 4 * k - 1, Shade(MushC, .78f, 0, 0));
            for (int y = Mathf.FloorToInt(cy - 6 * k); y <= cy + 1; y++)
            for (int x = Mathf.FloorToInt(cx - 7 * k); x <= cx + 7 * k; x++)
            {
                float u = (x + .5f - cx) / (6.5f * k), v = (y + .5f - cy) / (6 * k);
                float e = u * u + v * v;
                if (y > cy || e > 1.2f)
                    continue;
                a.Blend(x, y, e > 1 ? Out : Shade(MushC, .95f - v * -.15f - u * .1f - (y == Mathf.FloorToInt(cy) ? .2f : 0), x, y));
            }
        }

        /// <summary>Chopped mushroom: beige bits with a dark gill edge, browning as they fry.</summary>
        public static void MushBits(PixelCanvas a, float cx, float cy, int n, int seed, float fry = 0, Color32? coat = null)
        {
            for (int i = 0; i < n; i++)
            {
                float ang = Hash(i, 13 + seed) * 6.28f, d = Mathf.Sqrt(Hash(seed + 15, i));
                int x = Mathf.RoundToInt(cx + Mathf.Cos(ang) * d * 14), y = Mathf.RoundToInt(cy + Mathf.Sin(ang) * d * 6 - (1 - d) * 3);
                Color32 c = Mix(MushC, Hex("#9a7048"), C01(fry) * .6f);
                if (coat.HasValue)
                    c = Mix(c, coat.Value, .25f);
                a.FillRect(x - 1, y - 1, 6, 5, Out, .6f);
                a.FillRect(x, y, 4, 3, Shade(c, .9f, x, y));
                a.FillRect(x, y + 2, 4, 1, Shade(Mix(c, MushGill, .6f), .6f, x, y));
            }
        }

        /// <summary>A raw 살시치아 link: a plump pink sausage in its shiny casing, flecked with fennel and pepper.</summary>
        public static void Link(PixelCanvas a, float cx, float cy, float len, float ang, bool peeled)
        {
            float ca = Mathf.Cos(ang), sa = Mathf.Sin(ang), r = 6.5f;
            int ext = Mathf.CeilToInt(len / 2 + r + 2);
            for (int y = Mathf.FloorToInt(cy - ext); y <= cy + ext; y++)
            for (int x = Mathf.FloorToInt(cx - ext); x <= cx + ext; x++)
            {
                float dx = x + .5f - cx, dy = y + .5f - cy;
                float u = dx * ca + dy * sa, v = -dx * sa + dy * ca;
                float du = Mathf.Max(0, Mathf.Abs(u) - len / 2);
                float e = (du * du + v * v) / (r * r);
                if (e > 1.3f)
                    continue;
                if (e > 1)
                {
                    a.Blend(x, y, Out);
                    continue;
                }

                Color32 c = peeled ? RawC : SausageC;
                if (Hash(x * 3, y * 5) < .1f)
                    c = Hash(x, y) < .5f ? Hex("#5a4a30") : Hex("#f4e4d0");
                float light = .82f - v / r * .2f;
                if (!peeled && v < -r * .35f && v > -r * .7f)
                    light += .18f;
                a.Blend(x, y, Shade(c, light, x, y));
            }
        }

        /// <summary>Crumbled meat: rough little clumps, pink raw or browned; <paramref name="size"/> shrinks as it is broken up.</summary>
        public static void Crumbs(PixelCanvas a, float cx, float cy, float rx, float ry, int n, float size, float brown, int seed, Color32? coat = null, float coatAmt = 0)
        {
            Color32 meat = Meat(brown);
            if (coat.HasValue)
                meat = Mix(meat, coat.Value, coatAmt);
            for (int i = 0; i < n; i++)
            {
                float ang = Hash(i, 41 + seed) * 6.28f, d = Mathf.Sqrt(Hash(43 + seed, i));
                float x = cx + Mathf.Cos(ang) * d * rx, y = cy + Mathf.Sin(ang) * d * ry;
                float r = size * (.7f + Hash(i, 47) * .6f);
                for (int py = Mathf.FloorToInt(y - r - 1); py <= y + r + 1; py++)
                for (int px = Mathf.FloorToInt(x - r - 1); px <= x + r + 1; px++)
                {
                    float e = Sq((px + .5f - x) / r) + Sq((py + .5f - y) / (r * .8f)) + (Vn(px / 1.1f + i * 3, py / 1.1f + i) - .5f) * 1.1f;
                    if (e > 1.25f)
                        continue;
                    if (e > 1)
                    {
                        a.Blend(px, py, Out, .55f);
                        continue;
                    }

                    Color32 c = meat;
                    // Browned edges catch golden.
                    if (brown > .6f && e > .55f && Hash(px, py + i) < .5f)
                        c = Mix(c, Hex("#c88a3a"), .5f);
                    if (Hash(px * 5 + i, py * 3) < .08f)
                        c = Hex("#4a3a26");
                    a.Blend(px, py, Shade(c, .86f - (py - y) / r * .2f, px, py));
                }
            }
        }

        /// <summary>
        /// Everything in the frying pan: the oil, the meat (whole crumbled lumps broken smaller), the vegetables, then the
        /// stock and milk pooling as a sauce that reduces round the meat.
        /// </summary>
        public static void PanFill(PixelCanvas a, float cx, float cy, float rx, float ry, WrState s, float bubble, float time, float stir)
        {
            if (s.Oil > 0 && s.Stock <= 0)
                a.Ellipse(cx, cy + 1, rx * .7f, ry * .6f, Rgba(232, 196, 110, .25f));
            Color32 sauce = Sauce(s);
            float liquid = s.Liquid;
            bool meat = s.Sausage > 0 || s.Beef > 0;
            // The sauce pool round the meat.
            if (s.Stock > 0 || s.VegWater > 4)
            {
                float spread = C01(liquid / 160f);
                float prx = rx * (.55f + .4f * spread), pry = ry * (.55f + .4f * spread);
                Color32 pool = s.Stock > 0 ? sauce : Mix(Hex("#c8b890"), Hex("#d8d0b8"), .5f);
                for (int y = Mathf.FloorToInt(cy - pry); y <= cy + pry; y++)
                for (int x = Mathf.FloorToInt(cx - prx); x <= cx + prx; x++)
                {
                    float e = Sq((x + .5f - cx) / prx) + Sq((y + .5f - cy) / pry) + (Vn(x / 3f, y / 2f) - .5f) * .3f;
                    if (e > 1)
                        continue;
                    float light = .78f - (y - cy) / pry * .08f;
                    if (Mathf.Abs(Mathf.Sin(x * .3f + y * .7f + time * 2)) < .06f)
                        light += .12f;
                    a.Blend(x, y, Shade(pool, light + .08f, x, y), .82f + .15f * spread);
                }

                if (bubble > 0)
                    GangDoenjangArt.Bubbles(a, cx, cy, prx * .7f, pry * .65f, bubble, 1 - spread, pool, time);
            }

            // The vegetables, under and over the meat.
            if (s.Veg > 0)
            {
                Color32? coat = s.Stock > 0 ? sauce : (Color32?)null;
                float fry = C01(s.SweatMin / 5f);
                for (int i = 0; i < 7; i++)
                {
                    float ang = i * .9f + stir * .5f, d = .3f + Hash(i, 5) * .45f;
                    float x = cx + Mathf.Cos(ang) * rx * d, y = cy + Mathf.Sin(ang) * ry * d;
                    CeleryDice(a, x, y, 5, i, fry, coat);
                    MushBits(a, x + 7, y + 2, 4, i, fry, coat);
                }
            }

            if (meat)
            {
                // Broken up: big pink lumps first, then smaller crumbs spreading over the pan.
                float broken = C01(s.Break / 8f);
                int n = Mathf.RoundToInt(Mathf.Lerp(4, 46, broken) * (s.Beef > 0 ? 1 : .45f));
                float size = Mathf.Lerp(7, 2.2f, broken);
                Crumbs(a, cx, cy, rx * (.3f + .5f * broken), ry * (.3f + .5f * broken), n, size, s.Brown, Mathf.RoundToInt(stir * 3), s.Stock > 0 ? sauce : (Color32?)null, C01(s.SimmerMin / 7f) * .2f);
            }

            // The pasta, once in, tangled through the sauce.
            if (s.InPan > 0)
            {
                Color32 col = Mix(NpArt.CookedC, sauce, C01(s.Toss / 6f) * .55f);
                NpArt.Tangle(a, cx - 2, cy, rx * .72f, ry * .72f, col, Mathf.RoundToInt(22 * s.InPan), 3 + Mathf.RoundToInt(stir * 2), C01(s.Toss / 6f) * .6f, 3);
                Crumbs(a, cx, cy - 2, rx * .6f, ry * .55f, Mathf.RoundToInt(20 * C01(s.Toss / 5f)), 2, s.Brown, 9, sauce, .35f);
            }
        }
    }

    // ====================================================================== games
    internal abstract class WrGame : PhaseGame
    {
        protected readonly WrState S;
        protected static readonly Vector2 PanC = new Vector2(132, 104), ClockAt = new Vector2(36, 82), KnobAt = new Vector2(30, 156);
        protected const float PanRx = 62, PanRy = 24;
        private static PixelSprite board;

        protected WrGame(KitchenContext k, WrState s) : base(k) => S = s;

        protected override void Commit() => S.Changed?.Invoke();

        protected static Color32 Shade(Color32 c, float l, int x, int y) => DongpoArt.Shade(c, l, x, y);

        protected static PixelSprite Board => board ??= KitchenArt.CuttingBoard(284, 82);

        protected static void Before(WrState s, int step)
        {
            if (step > 1 && s.Crumble <= 0)
            {
                s.Celery = 7;
                s.Mush = 6;
                s.Peel = 1;
                s.Crumble = 4;
            }

            if (step > 2 && s.BrownMin <= 0)
            {
                s.Oil = s.Sausage = s.Beef = 1;
                s.Break = 8;
                s.BrownMin = 3.5f;
            }

            if (step > 3 && s.SweatMin <= 0)
            {
                s.Veg = 1;
                s.Stir = 5;
                s.SweatMin = 5;
            }

            if (step > 4 && s.SimmerMin <= 0)
            {
                s.Lower = 2;
                s.Stock = 4;
                s.SimmerMin = 7;
                s.Milk = 1;
            }

            if (step > 5 && s.Drained <= 0)
            {
                s.Pasta = s.Drained = 1;
                s.Loosen = 2;
                s.BoilMin = 8.5f;
                s.Reserve = 4;
            }
        }

        /// <summary>The frying pan on its burner with what is in it.</summary>
        protected void Pan(PixelCanvas a, int fire, float bubble, float stir = 0)
        {
            PuddingArt.Burner(a, PanC.x, PanC.y + 12, PanRx - 14, PanRy - 6, fire > 0, K.Time);
            EggplantArt.Pan(a, PanC.x, PanC.y, PanRx, PanRy);
            WrArt.PanFill(a, PanC.x, PanC.y + 1, PanRx - 6, PanRy - 4, S, bubble, K.Time, stir);
            KimchiJeonArt.Knob(a, KnobAt.x, KnobAt.y, fire);
        }

        public static void Served(PixelCanvas a, WrState s, float cx, float cy, float time)
        {
            EggplantArt.Plate(a, cx, cy, 66, 25);
            Color32 sauce = WrArt.Sauce(s);
            Color32 col = Mix(Mix(NpArt.CookedC, Hex("#e8c070"), .25f), sauce, .35f);
            float wet = Mathf.Clamp01(s.Liquid / 140f);
            // The sauce left on the plate: a thin ivory pool round the foot of the nest, more if it was wet.
            a.Ellipse(cx + 2, cy + 4, 34 + wet * 10, 11 + wet * 3, Mix(sauce, Hex("#ffffff"), .1f));
            a.Ellipse(cx + 2, cy + 3, 32 + wet * 10, 9 + wet * 3, Shade(sauce, .82f, 0, 0));
            NpArt.Tangle(a, cx, cy, 34, 12, col, 26, 5, .6f, 2);
            NpArt.Nest(a, cx, cy, 28, 10, 17, col);
            // The ragu spooned over the whole nest: meat crumbs with celery and mushroom through it, heaped in the middle.
            WrArt.Crumbs(a, cx, cy - 6, 28, 10, 58, 2.5f, s.Brown, 3, sauce, .25f);
            WrArt.Crumbs(a, cx, cy - 11, 15, 5, 18, 2.7f, s.Brown, 7, sauce, .2f);
            WrArt.CeleryDice(a, cx - 10, cy - 8, 9, 4, 1, sauce);
            WrArt.CeleryDice(a, cx + 12, cy - 4, 6, 6, 1, sauce);
            WrArt.MushBits(a, cx + 6, cy - 10, 7, 5, 1, sauce);
            WrArt.MushBits(a, cx - 16, cy - 2, 5, 8, 1, sauce);
            for (int i = 0; i < 16; i++)
                a.Blend(Mathf.RoundToInt(cx - 22 + Hash(i, 91) * 44), Mathf.RoundToInt(cy - 16 + Hash(93, i) * 16), Hex("#fff8e8"), .75f);
        }
    }

    // ====================================================================== 1. 손질
    internal sealed class WrPrepGame : WrGame
    {
        private static readonly Vector2 CeleryAt = new Vector2(70, 112), MushAt = new Vector2(158, 112), LinkAt = new Vector2(238, 112);

        public WrPrepGame(KitchenContext k, WrState s) : base(k, s)
        {
            S.Reset();
            Add(new Phase
            {
                Key = "celery", Label = "셀러리 1대 썰기", Max = 13, Lo = 6, Hi = 9, Zone = "6~9번", Sound = Sfx.Tap, Act = .26f,
                Set = v => S.Celery = v, Text = v => $"{v:0}번 · " + (v < 6 ? "토막이 커요" : v <= 9 ? "잘게 썰렸어요" : "너무 잘아 즙이 나요"),
                Note = v => v < 6 ? "셀러리가 커서 씹히고 따로 놀아요" : "너무 잘게 썰어 물러졌어요"
            });
            Add(new Phase
            {
                Key = "mush", Label = "양송이 4개 썰기", Max = 12, Lo = 5, Hi = 8, Zone = "5~8번", Sound = Sfx.Tap, Act = .26f,
                Set = v => S.Mush = v, Text = v => $"{v:0}번 · " + (v < 5 ? "조각이 커요" : v <= 8 ? "잘게 썰렸어요" : "너무 잘아요"),
                Note = v => v < 5 ? "버섯이 커서 소스와 따로 놀아요" : "버섯을 너무 잘게 썰어 식감이 없어요"
            });
            Add(new Phase
            {
                Key = "peel", Label = "살시치아 껍질 벗기기", Max = 2, Lo = 1, Hi = 1, Zone = "1번", Sound = Sfx.Peel, Act = .55f,
                Set = v => S.Peel = v, Text = v => v >= 1 ? "벗겼어요" : "아직", Note = v => "껍질째 볶으면 고기가 안 풀려요"
            });
            Add(new Phase
            {
                Key = "crumble", Label = "속 풀어 두기", Max = 8, Lo = 3, Hi = 5, Zone = "3~5번", Sound = Sfx.Stir, Act = .35f,
                Set = v => S.Crumble = v, Text = v => $"{v:0}번 · " + (v < 3 ? "덩어리예요" : v <= 5 ? "잘 풀렸어요" : "너무 주물러 끈적해요"),
                Note = v => v < 3 ? "덜 풀어 큰 덩어리로 익어요" : "너무 주물러 고기가 떡졌어요"
            });
        }

        protected override string Hint => "셀러리 6~9 → 버섯 5~8 → 껍질 1 → 풀기 3~5";
        protected override string GoodNote() => "셀러리와 양송이를 잘게 썰고 살시치아 속을 풀어 뒀어요";

        public override void Skip()
        {
            S.Celery = 7;
            S.Mush = 6;
            S.Peel = 1;
            S.Crumble = 4;
        }

        public override void Art(PixelCanvas a)
        {
            a.Blit(Board, 18, 78);
            // 셀러리: the stalk shortening as the dice pile up below it.
            WrArt.Stalk(a, CeleryAt.x - 44, CeleryAt.x + 24, CeleryAt.y - 8, 1 - Mathf.Clamp01(S.Celery / 9f));
            WrArt.CeleryDice(a, CeleryAt.x - 8, CeleryAt.y + 14, Mathf.RoundToInt(S.Celery * 5), 0);
            // 양송이: four whole, one by one turning into bits.
            int whole = 4 - Mathf.Min(4, Mathf.FloorToInt(S.Mush / 2f));
            for (int i = 0; i < whole; i++)
                WrArt.Mushroom(a, MushAt.x - 27 + i * 18, MushAt.y - 4, 1.5f);
            WrArt.MushBits(a, MushAt.x, MushAt.y + 14, Mathf.RoundToInt(S.Mush * 4), 1);
            // 살시치아: two links, the casing stripped, the meat pressed out into a crumbly heap.
            if (S.Peel <= 0 && !(Is("peel") && Acting))
            {
                WrArt.Link(a, LinkAt.x + 2, LinkAt.y - 8, 36, .12f, false);
                WrArt.Link(a, LinkAt.x + 6, LinkAt.y + 8, 36, -.08f, false);
            }
            else if (S.Crumble <= 0 && !(Is("crumble") && Acting))
            {
                WrArt.Link(a, LinkAt.x + 2, LinkAt.y - 8, 34, .12f, true);
                WrArt.Link(a, LinkAt.x + 6, LinkAt.y + 8, 34, -.08f, true);
            }
            else
            {
                float f = Mathf.Clamp01((S.Crumble + (Is("crumble") && Acting ? T : 0)) / 5f);
                WrArt.Crumbs(a, LinkAt.x + 4, LinkAt.y + 2, 12 + f * 12, 6 + f * 4, Mathf.RoundToInt(Mathf.Lerp(3, 26, f)), Mathf.Lerp(10, 3.6f, f), 0, 1);
            }

            // The stripped casings set aside.
            if (S.Peel > 0)
                for (int i = 0; i < 2; i++)
                    for (int k = 0; k < 14; k++)
                        a.FillRect(Mathf.RoundToInt(LinkAt.x + 26 + k * .9f), Mathf.RoundToInt(LinkAt.y + 20 + i * 5 + Mathf.Sin(k * .8f + i) * 1.5f), 1, 2, WrArt.CasingC, .85f);
        }

        public override void ArtTop(PixelCanvas a)
        {
            if (Done)
                return;
            if (Is("celery"))
            {
                float lift = Acting ? Mathf.Sin(T * Mathf.PI) * 9 : 12;
                float x = Mathf.Lerp(CeleryAt.x - 44, CeleryAt.x + 24, Mathf.Clamp01(S.Celery / 9f)) + 2;
                Knife(a, x, CeleryAt.y - 18 - lift);
            }
            else if (Is("mush"))
            {
                float lift = Acting ? Mathf.Sin(T * Mathf.PI) * 9 : 12;
                Knife(a, MushAt.x - 27 + Mathf.Min(3, Mathf.FloorToInt(S.Mush / 2f)) * 18, MushAt.y - 16 - lift);
            }
            else if (Is("peel") && Acting)
            {
                // Pinching the casing off: a strip peeling back.
                float t = T;
                a.Blit(HandDown, Mathf.Round(LinkAt.x + 10 + t * 16), Mathf.Round(LinkAt.y - 26));
                for (int k = 0; k < 10 * t; k++)
                    a.Blend(Mathf.RoundToInt(LinkAt.x + 18 + k), Mathf.RoundToInt(LinkAt.y - 10 - k * .3f), WrArt.CasingC);
            }
            else if (Is("crumble"))
                a.Blit(HandDown, Mathf.Round(LinkAt.x - 6), Mathf.Round(LinkAt.y - 22 + (Acting ? Mathf.Sin(T * Mathf.PI) * 4 : 0)));

            if (Acting)
                return;
            if (Is("peel") && S.Peel < 1)
                Arrow(a, LinkAt.x + 4, LinkAt.y - 18);
        }
    }

    // ====================================================================== 2. 고기 볶기
    internal sealed class WrMeatGame : WrGame
    {
        private static readonly Vector2 BottleAt = new Vector2(278, 96), BowlAt = new Vector2(266, 148);

        public WrMeatGame(KitchenContext k, WrState s) : base(k, s)
        {
            Before(S, 2);
            S.Oil = S.Sausage = S.Beef = S.Break = S.BrownMin = 0;
            One("oil", "식용유 (큰술)", v => S.Oil = v, "1큰술", Sfx.Pour, "기름 없이 볶아 고기가 눌어붙었어요", "기름이 많아 느끼해요");
            One("sausage", "살시치아 넣기", v => S.Sausage = v, "2개 분량", Sfx.Sizzle, "살시치아를 넣지 않았어요", "두 번 넣었어요");
            One("beef", "간 소고기 150g", v => S.Beef = v, "150g", Sfx.Sizzle, "소고기를 넣지 않았어요", "고기가 많아 소스가 모자라요");
            Add(new Phase
            {
                Key = "break", Label = "덩어리 풀기", Max = 14, Lo = 6, Hi = 10, Zone = "6~10번", Sound = Sfx.Stir, Act = .35f,
                Set = v => S.Break = v, Text = v => $"{v:0}번 · " + (v < 6 ? "큰 덩어리가 남았어요" : v <= 10 ? "잘게 풀렸어요" : "가루처럼 부서져요"),
                Note = v => v < 6 ? "덩어리가 남아 속이 덜 익어요" : "너무 풀어 고기가 가루가 됐어요"
            });
            Add(new Phase
            {
                Key = "brown", Label = "노릇하게 볶기", Kind = PhaseKind.Timed, Max = 6, Lo = 3, Hi = 4, Rate = .5f, Zone = "3~4분", Sound = Sfx.Tick,
                Weight = 2, Shout = "노릇해요!", Set = v => S.BrownMin = v,
                Text = v => RmState.Mmss(v) + " · " + (v < 1.5f ? "아직 분홍빛이에요" : v < 3 ? "회색으로 익어요" : v <= 4 ? "가장자리가 노릇해요" : "바싹 말라 질겨요"),
                Note = v => v < 3 ? "덜 볶아 고기 비린내가 남아요" : "너무 볶아 고기가 바싹 말랐어요"
            });
        }

        private void One(string key, string label, Action<float> set, string zone, Sfx sound, string under, string over) =>
            Add(new Phase
            {
                Key = key, Label = label, Max = 3, Lo = 1, Hi = 1, Zone = zone, Sound = sound, Act = .5f,
                Set = set, Text = v => v >= 1 ? "넣었어요" : "아직", Note = v => v < 1 ? under : over
            });

        protected override string Hint => "기름 1 → 살시치아 1 → 소고기 1 → 풀기 6~10 → 3~4분에 누르기";
        protected override string GoodNote() => $"고기를 {S.Break:0}번 풀어 {RmState.Mmss(S.BrownMin)} 노릇하게 볶았어요";

        public override void Skip()
        {
            S.Oil = S.Sausage = S.Beef = 1;
            S.Break = 8;
            S.BrownMin = 3.5f;
        }

        public override void Art(PixelCanvas a)
        {
            Pan(a, 3, 0, S.Break * .6f + S.BrownMin * .5f);
            if (S.Sausage > 0 || S.Beef > 0)
                EggplantArt.Fizz(a, PanC.x, PanC.y + 2, 40, 13, .7f, K.Time, 4);
            if (Reached("brown"))
                TacoGame.Clock(a, ClockAt.x, ClockAt.y, S.BrownMin);
            if (!(Is("oil") && Acting))
                a.BlitRotated(KitchenArt.Bottle, BottleAt.x, BottleAt.y, 0, -9, -22);
            SteelBowl(a, BowlAt.x, BowlAt.y, 30, 10, 10, c =>
            {
                if (S.Sausage <= 0 && !(Is("sausage") && Acting))
                    WrArt.Crumbs(c, BowlAt.x - 8, BowlAt.y, 9, 4, 14, 3, 0, 1);
                if (S.Beef <= 0 && !(Is("beef") && Acting))
                    WrArt.Crumbs(c, BowlAt.x + 9, BowlAt.y + 1, 10, 4, 18, 2.4f, 0, 2);
            });
        }

        public override void ArtTop(PixelCanvas a)
        {
            if (Is("oil") && Acting)
            {
                float r = -1.9f * Mathf.Sin(T * Mathf.PI);
                Vector2 spout = new Vector2(PanC.x + 24, PanC.y - 34);
                a.BlitRotated(KitchenArt.Bottle, Mathf.Round(spout.x - Mathf.Sin(r) * 20), Mathf.Round(spout.y + Mathf.Cos(r) * 20), r, -9, -22);
            }

            if ((Is("sausage") || Is("beef")) && Acting)
            {
                float t = T, x = Mathf.Lerp(BowlAt.x, PanC.x, t), y = Mathf.Lerp(BowlAt.y - 4, PanC.y, t) - Mathf.Sin(t * Mathf.PI) * 28;
                WrArt.Crumbs(a, x, y, 9, 4, 14, 3, 0, Is("beef") ? 2 : 1);
            }

            if (Is("break") || Is("brown"))
                if (!Done)
                {
                    float sw = Acting && Is("break") ? Mathf.Sin(T * Mathf.PI * 2) * 12 : Mathf.Sin(K.Time * 3) * 4;
                    a.BlitRotated(KitchenArt.Turner, PanC.x + 10 + sw, PanC.y - 6, -.5f, -4, -30);
                }

            if (Done || Acting)
                return;
            if (Is("oil") && S.Oil < 1)
                Arrow(a, BottleAt.x, BottleAt.y - 30);
            else if ((Is("sausage") && S.Sausage < 1) || (Is("beef") && S.Beef < 1))
                Arrow(a, BowlAt.x + (Is("beef") ? 9 : -8), BowlAt.y - 14);
        }
    }

    // ====================================================================== 3. 채소 · 수분 날리기
    internal sealed class WrVegGame : WrGame
    {
        private static readonly Vector2 BoardAt = new Vector2(264, 148);

        public WrVegGame(KitchenContext k, WrState s) : base(k, s)
        {
            Before(S, 3);
            S.Veg = S.Stir = S.SweatMin = 0;
            Add(new Phase
            {
                Key = "veg", Label = "셀러리 · 버섯 넣기", Max = 2, Lo = 1, Hi = 1, Zone = "1번", Sound = Sfx.Sizzle, Act = .55f,
                Set = v => S.Veg = v, Text = v => v >= 1 ? "넣었어요" : "아직", Note = v => "채소를 넣지 않았어요"
            });
            Add(new Phase
            {
                Key = "stir", Label = "섞기", Max = 10, Lo = 4, Hi = 6, Zone = "4~6번", Sound = Sfx.Stir, Act = .38f,
                Set = v => S.Stir = v, Text = v => $"{v:0}번",
                Note = v => v < 4 ? "덜 섞어 채소가 한쪽에 뭉쳤어요" : "너무 저어 고기가 부서졌어요"
            });
            Add(new Phase
            {
                Key = "sweat", Label = "수분 날리기", Kind = PhaseKind.Timed, Max = 9, Lo = 4, Hi = 6, Rate = .7f, Zone = "4~6분", Sound = Sfx.Tick,
                Weight = 2, Shout = "수분이 날아갔어요!", Set = v => S.SweatMin = v, Text = v => RmState.Mmss(v) + " · " + WrState.SweatOf(v),
                Note = v => v < 4 ? "채소 물이 남아 소스가 묽고 비려요" : "너무 볶아 바닥이 눌었어요"
            });
        }

        protected override string Hint => "채소 1 → 섞기 4~6 → 4~6분에 누르기";
        protected override string GoodNote() => $"셀러리와 버섯을 넣고 {RmState.Mmss(S.SweatMin)} 수분을 날렸어요";

        public override void Skip()
        {
            S.Veg = 1;
            S.Stir = 5;
            S.SweatMin = 5;
        }

        public override void Art(PixelCanvas a)
        {
            Pan(a, 3, 0, 4 + S.Stir * .7f + (Is("stir") && Acting ? T * .7f : 0) + S.SweatMin * .2f);
            EggplantArt.Fizz(a, PanC.x, PanC.y + 2, 40, 13, .6f, K.Time, 4);
            // Steam rising off the vegetables while their water boils away.
            if (S.VegWater > 4)
                JokbalTacoArt.Steam(a, PanC.x - 20, PanC.y - 24, 50, Mathf.Clamp01(S.VegWater / 30f), K.Time);
            if (Reached("sweat"))
                TacoGame.Clock(a, ClockAt.x, ClockAt.y, S.SweatMin);
            EggplantArt.Plate(a, BoardAt.x, BoardAt.y, 30, 11);
            if (S.Veg <= 0 && !(Is("veg") && Acting))
            {
                WrArt.CeleryDice(a, BoardAt.x - 10, BoardAt.y - 2, 22, 0);
                WrArt.MushBits(a, BoardAt.x + 10, BoardAt.y - 1, 18, 1);
            }
        }

        public override void ArtTop(PixelCanvas a)
        {
            if (Is("veg") && Acting)
            {
                float t = T, x = Mathf.Lerp(BoardAt.x, PanC.x, t), y = Mathf.Lerp(BoardAt.y - 4, PanC.y, t) - Mathf.Sin(t * Mathf.PI) * 26;
                WrArt.CeleryDice(a, x - 8, y, 18, 0);
                WrArt.MushBits(a, x + 8, y + 1, 14, 1);
            }

            if ((Is("stir") || Is("sweat")) && !Done)
            {
                float ang = Is("stir") && Acting ? T * Mathf.PI * 2 : K.Time;
                GangDoenjangArt.WoodSpoon(a, PanC.x + Mathf.Cos(ang) * 26, PanC.y - 2 + Mathf.Sin(ang) * 7, .3f);
            }

            if (Done || Acting)
                return;
            if (Is("veg") && S.Veg < 1)
                Arrow(a, BoardAt.x, BoardAt.y - 14);
        }
    }

    // ====================================================================== 4. 육수 · 약불 졸이기
    internal sealed class WrSimmerGame : WrGame
    {
        private static readonly Vector2 JugAt = new Vector2(276, 102), MilkAt = new Vector2(282, 150);

        public WrSimmerGame(KitchenContext k, WrState s) : base(k, s)
        {
            Before(S, 4);
            S.Lower = S.Stock = S.SimmerMin = S.Milk = 0;
            Add(new Phase
            {
                Key = "lower", Label = "불 줄이기 (칸)", Max = 3, Lo = 2, Hi = 2, Zone = "약불까지 2칸", Sound = Sfx.Tick, Act = .3f,
                Set = v => S.Lower = v, Text = v => (3 - v) switch { 3 => "중강불", 2 => "중불", 1 => "약불", _ => "꺼짐" },
                Note = v => v < 2 ? "불이 세서 육수가 금세 졸아 눌었어요" : "불을 꺼 버려 졸지 않아요"
            });
            Add(new Phase
            {
                Key = "stock", Label = "육수 (50ml씩)", Max = 7, Lo = 3, Hi = 4, Zone = "3~4번", Sound = Sfx.Pour, Act = .55f,
                Set = v => S.Stock = v, Text = v => $"{v * 50:0}ml",
                Note = v => v < 3 ? "육수가 모자라 고기가 퍽퍽해요" : "육수를 한꺼번에 많이 부어 맹탕이에요"
            });
            Add(new Phase
            {
                Key = "simmer", Label = "약불에 졸이기", Kind = PhaseKind.Timed, Max = 12, Lo = 6, Hi = 8, Rate = .9f, Zone = "6~8분", Sound = Sfx.Tick,
                Weight = 2, Shout = "자작해요!", Set = v => S.SimmerMin = v, Text = v => RmState.Mmss(v) + " · " + WrState.LiquidOf(S.Liquid),
                Note = v => v < 6 ? "덜 졸여 소스가 흥건해요" : "너무 졸여 소스가 말라붙었어요"
            });
            Add(new Phase
            {
                Key = "milk", Label = "우유 (선택, 큰술)", Max = 5, Lo = 0, Hi = 2, Zone = "0~2큰술", Sound = Sfx.Pour, Act = .45f,
                Set = v => S.Milk = v, Text = v => v <= 0 ? "넣지 않기" : $"{v:0}큰술",
                Note = v => "우유가 많아 크림 파스타가 됐어요"
            });
        }

        protected override string Hint => "불 2칸 내리기 → 육수 3~4 → 6~8분에 누르기 → 우유 0~2";
        protected override string GoodNote() => $"육수 {S.Stock * 50:0}ml를 조금씩 넣고 약불에 {RmState.Mmss(S.SimmerMin)} 졸였어요";

        public override void Skip()
        {
            S.Lower = 2;
            S.Stock = 4;
            S.SimmerMin = 7;
            S.Milk = 1;
        }

        public override void Art(PixelCanvas a)
        {
            int fire = 3 - Mathf.RoundToInt(S.Lower);
            Pan(a, fire, S.Stock > 0 ? .5f : 0, 7 + S.SimmerMin * .4f);
            if (Reached("simmer"))
                TacoGame.Clock(a, ClockAt.x, ClockAt.y, S.SimmerMin);
            if (!(Is("stock") && Acting))
                a.Blit(PuddingArt.Jug(1 - S.Stock / 5f, WrArt.StockC), JugAt.x - 12, JugAt.y - 14);
            if (!(Is("milk") && Acting))
                a.Blit(EggplantArt.Cup(.9f - S.Milk * .15f, true), MilkAt.x - 11, MilkAt.y - 13);
        }

        public override void ArtTop(PixelCanvas a)
        {
            if (Is("stock") && Acting)
            {
                float t = T, r = -1.6f * Mathf.Sin(Mathf.Min(1, t * 1.4f) * Mathf.PI * .5f);
                a.BlitRotated(PuddingArt.Jug(1 - S.Stock / 5f, WrArt.StockC), PanC.x + 36, PanC.y - 36, r, -12, -14);
                if (t > .3f)
                    for (float y = PanC.y - 34; y < PanC.y; y++)
                        a.FillRect(Mathf.Round(PanC.x + 22 + Mathf.Sin(y * .5f + K.Time * 20) * .4f), y, 2, 1, WrArt.StockC, .9f);
            }

            if (Is("milk") && Acting)
            {
                float t = T;
                a.BlitRotated(EggplantArt.Cup(.9f - S.Milk * .15f, true), PanC.x + 30, PanC.y - 34, -1.1f * Mathf.Sin(Mathf.Min(1, t * 1.4f) * Mathf.PI * .5f), -11, -13);
                if (t > .3f)
                    for (float y = PanC.y - 26; y < PanC.y; y++)
                        a.FillRect(Mathf.Round(PanC.x + 22), y, 2, 1, WrArt.MilkC, .9f);
            }

            if (Done || Acting)
                return;
            if (Is("lower") && S.Lower < 2)
                Arrow(a, KnobAt.x, KnobAt.y - 14);
            else if (Is("stock") && S.Stock < 3)
                Arrow(a, JugAt.x, JugAt.y - 22);
        }
    }

    // ====================================================================== 5. 파스타 삶기
    internal sealed class WrBoilGame : WrGame
    {
        private static readonly Vector2 PotC = new Vector2(138, 98), BundleAt = new Vector2(266, 116), CupAt = new Vector2(268, 150), ColanderAt = new Vector2(270, 112);
        private const float Rx = 50, Ry = 19, Depth = 28;

        public WrBoilGame(KitchenContext k, WrState s) : base(k, s)
        {
            Before(S, 5);
            S.Pasta = S.Loosen = S.BoilMin = S.Reserve = S.Drained = 0;
            Add(new Phase
            {
                Key = "pasta", Label = "파스타 넣기", Max = 2, Lo = 1, Hi = 1, Zone = "100g", Sound = Sfx.Plop, Act = .5f,
                Set = v => S.Pasta = v, Text = v => $"{v * 100:0}g",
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
                Key = "boil", Label = "면 삶기", Kind = PhaseKind.Timed, Max = 12, Lo = 8, Hi = 9, Rate = .7f, Zone = "8~9분", Sound = Sfx.Tick,
                Weight = 2, Shout = "알 덴테!", Set = v => S.BoilMin = v,
                Text = v => RmState.Mmss(v) + " · " + (v > 9 ? "소스에서 퍼지겠어요" : v >= 8 ? "심이 살짝 남았어요" : v > 4 ? "아직 단단해요" : "뻣뻣해요"),
                Note = v => v < 8 ? "덜 삶아 면 심이 딱딱해요" : "다 익혀 버려 버무리면 면이 퍼져요"
            });
            Add(new Phase
            {
                Key = "reserve", Label = "면수 떠 두기", Max = 8, Lo = 3, Hi = 5, Zone = "3~5큰술", Sound = Sfx.Pour, Act = .45f,
                Set = v => S.Reserve = v, Text = v => $"{v:0}큰술",
                Note = v => v < 3 ? "면수가 모자라 농도를 못 맞춰요" : "면수를 너무 많이 떴어요"
            });
            Add(new Phase
            {
                Key = "drain", Label = "체에 건지기", Kind = PhaseKind.Anim, Dur = 1.2f, Graded = false,
                Set = v => S.Drained = v, Text = v => v < 1 ? "물 빼는 중" : "다 건졌어요"
            });
        }

        protected override string Hint => "면 1 → 젓기 2~3 → 8~9분에 누르기 → 면수 3~5";
        protected override string GoodNote() => $"파스타 100g을 {RmState.Mmss(S.BoilMin)} 삶고 면수 {S.Reserve:0}큰술을 떠 뒀어요";

        public override void Skip()
        {
            S.Pasta = S.Drained = 1;
            S.Loosen = 2;
            S.BoilMin = 8.5f;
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
            Color32 water = Mix(NpArt.WaterC, NpArt.PastaWaterC, Mathf.Clamp01(S.BoilMin / 8.5f) * .7f);
            PuddingArt.Saucepan(a, PotC.x, PotC.y, Rx, Ry, Depth, water, lv, draining ? 0 : .8f, K.Time);
            float lr = (Rx - 4) * (.6f + .4f * lv), lry = (Ry - 3.5f) * (.6f + .4f * lv), ly = PotC.y + 1 + (1 - lv) * Depth * .45f;
            bool flying = Is("pasta") && Acting;
            float soft = Mathf.Max(Mathf.Clamp01(S.BoilMin / 8.5f), S.Loosen * .06f);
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
                MashArt.Colander(a, ColanderAt.x, ColanderAt.y, 26, 10, 14, c =>
                {
                    if (S.Drained > .3f)
                        NpArt.Tangle(c, ColanderAt.x, ColanderAt.y + 1, 20, 7, NpArt.CookedC, 22, 1, .3f);
                });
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

    // ====================================================================== 6. 버무리기 · 면수 · 담기
    internal sealed class WrTossGame : WrGame
    {
        private static readonly Vector2 ColanderAt = new Vector2(270, 108), CupAt = new Vector2(282, 152), PlateAt = new Vector2(160, 112);
        private readonly int need;

        public WrTossGame(KitchenContext k, WrState s) : base(k, s)
        {
            Before(S, 6);
            S.InPan = S.Toss = S.AddWater = S.Plated = 0;
            // How much 면수 it will need: one spoon at a time, from what was set aside, until the sauce is back to
            // 자작하게 (55ml) once the pasta has drunk some of it.
            S.InPan = 1;
            while (need < Mathf.Min(5, S.Reserve) && S.Liquid < 55)
            {
                need++;
                S.AddWater = need;
            }

            S.InPan = S.AddWater = 0;
            Add(new Phase
            {
                Key = "pasta", Label = "면 옮기기 (집게)", Max = 2, Lo = 1, Hi = 1, Zone = "100g", Sound = Sfx.Plop, Act = .6f,
                Set = v => S.InPan = v, Text = v => v >= 1 ? "옮겼어요" : "아직", Note = v => v < 1 ? "면을 옮기지 않았어요" : "두 번 옮겼어요"
            });
            Add(new Phase
            {
                Key = "toss", Label = "버무리기", Max = 12, Lo = 5, Hi = 8, Zone = "5~8번", Sound = Sfx.Stir, Act = .38f,
                Set = v => S.Toss = v, Text = v => $"{v:0}번 · " + WrState.LiquidOf(S.Liquid),
                Note = v => v < 5 ? "덜 버무려 면에 소스가 안 묻었어요" : "너무 버무려 면이 끊기고 식었어요"
            });
            Add(new Phase
            {
                Key = "water", Label = "면수 (큰술)", Max = 6, Lo = need, Hi = need, Zone = need == 0 ? "넣지 않기" : $"{need}큰술", Sound = Sfx.Pour, Act = .45f,
                Set = v => S.AddWater = v, Text = v => $"{v:0}큰술 · " + WrState.LiquidOf(S.Liquid),
                Note = v => v < need ? "면수가 모자라 소스가 뻑뻑해요" : "면수를 너무 넣어 흥건해요"
            });
            Add(new Phase
            {
                Key = "plate", Label = "접시에 담기", Kind = PhaseKind.Anim, Dur = 1.4f, Graded = false,
                Set = v => S.Plated = v, Text = v => v < 1 ? "담는 중" : "담았어요"
            });
        }

        protected override string Hint => need > 0 ? $"면 1 → 버무리기 5~8 → 면수 {need} → 담기" : "면 1 → 버무리기 5~8 → 면수 넣지 않기 → 담기";
        protected override string GoodNote() => $"면을 {S.Toss:0}번 버무려 면수 {S.AddWater:0}큰술로 농도를 맞췄어요";

        public override void Skip()
        {
            S.InPan = S.Plated = 1;
            S.Toss = 6;
            S.AddWater = need;
        }

        public override void Art(PixelCanvas a)
        {
            if (Reached("plate"))
            {
                Served(a, S, PlateAt.x, PlateAt.y, K.Time);
                return;
            }

            Pan(a, 1, .4f, 10 + S.Toss * .8f + (Is("toss") && Acting ? T : 0));
            if (S.InPan <= 0 && !(Is("pasta") && Acting))
                MashArt.Colander(a, ColanderAt.x, ColanderAt.y, 26, 10, 14, c => NpArt.Tangle(c, ColanderAt.x, ColanderAt.y + 1, 20, 7, NpArt.CookedC, 22, 1, .3f));
            a.Blit(EggplantArt.Cup(Mathf.Clamp01((S.Reserve - S.AddWater) / 5f), true), CupAt.x - 11, CupAt.y - 13);
        }

        public override void ArtTop(PixelCanvas a)
        {
            if (Is("pasta") && Acting)
            {
                float t = T, x = Mathf.Lerp(ColanderAt.x, PanC.x, t), y = Mathf.Lerp(ColanderAt.y - 6, PanC.y - 4, t) - Mathf.Sin(t * Mathf.PI) * 30;
                NpArt.Tangle(a, x, y + 4, 12, 5, NpArt.CookedC, 12, 2, .3f);
                BlArt.Tongs(a, x + 26, y - 30, x + 2, y + 2, .2f);
            }

            if (Is("toss") && !Done)
            {
                float sw = Acting ? Mathf.Sin(T * Mathf.PI * 2) * 12 : 0;
                BlArt.Tongs(a, PanC.x + 40 + sw, PanC.y - 40, PanC.x + 6 + sw, PanC.y - 4, Acting ? .5f : .2f);
            }

            if (Is("water") && Acting)
            {
                float t = T, x = Mathf.Lerp(CupAt.x, PanC.x + 10, t), y = Mathf.Lerp(CupAt.y - 18, PanC.y - 18, t) - Mathf.Sin(t * Mathf.PI) * 14;
                DongpoArt.Spoon(a, x, y, NpArt.PastaWaterC, t > .6f ? (t - .6f) * 2.5f : 0);
            }

            if (Done || Acting)
                return;
            if (Is("pasta") && S.InPan < 1)
                Arrow(a, ColanderAt.x, ColanderAt.y - 18);
            else if (Is("water") && S.AddWater < need)
                Arrow(a, CupAt.x, CupAt.y - 20);
        }
    }
}
