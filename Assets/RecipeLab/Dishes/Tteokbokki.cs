using UnityEngine;
using static FantasyClinaryArk.Px;

namespace FantasyClinaryArk
{
    /// <summary>
    /// One A20 신전 떡볶이 (하츠 레시피). The source gives 밀떡 300g, 어묵 2장, 대파, 물 500ml and a sauce of 고추장 2큰술,
    /// 고춧가루 1.5큰술, 설탕 2큰술, 진간장 1큰술, 카레가루 1작은술, 후추 약간, 다시다 1작은술, and the order: soak hard 떡 10
    /// minutes in lukewarm water, everything into the water and stirred, 떡 · 어묵 once it boils, 8~10 minutes on 중불 until
    /// the 떡 is soft and the sauce thick, 대파 1~2 minutes, a little more 카레가루 · 후추 for the 신전 taste, and water if it
    /// has boiled down too far. Decided here: 미지근한 물은 250ml 계량컵 2번, 불리기 9~12분, 물 500ml = 250ml 컵 2번,
    /// 고춧가루 1.5큰술 = 반 큰술 3번, 후추 '약간' = 1~2번 톡, 풀기 3~5번, 대파 1대, '조금씩 추가' = 한 꼬집씩,
    /// '물을 조금' = 50ml씩, 걸쭉한 소스 = 남은 국물 215~290ml.
    /// </summary>
    internal sealed class TbState
    {
        public float Tteok = 1, Warm = 2, SoakMin = 10;
        public float Water = 500, Gochu = 2, Powder = 3, Sugar = 2, Soy = 1, Curry = 1, Dashida = 1, Pepper = 1, Stirs = 4, Heat = 1.1f;
        public float InPot = 1, Eomuk = 2, Fire = 2, CookMin = 9, Pa = 1, PaMin = 1.5f, Tasted = 1, CurryMore = 1, PepperMore = 1, WaterMore;
        public System.Action Changed;

        /// <summary>How far the paste and powders are worked in (0-1).</summary>
        public float Dissolve => Mathf.Clamp01(Stirs / 4f);

        private static float BoilOff(float fire) => fire >= 4 ? 34 : fire >= 3 ? 28 : fire >= 2 ? 22 : fire >= 1 ? 12 : 0;

        /// <summary>The sauce left in the pot (ml): boiled down by the minutes on the fire, drunk up by the 떡, topped up with water.</summary>
        public float Left => Mathf.Max(60, Water - CookMin * BoilOff(Fire) - PaMin * BoilOff(Fire) - (InPot > 0 ? (SoakMin >= 9 ? 20 : 45) : 0) + WaterMore * 50);

        /// <summary>0 thin water … 1 thick, clinging sauce (215~290ml left is right).</summary>
        public float Thick => Water <= 0 ? 0 : Mathf.Clamp01((500 - Left) / 300f) * Mathf.Clamp01(CookMin / 6f + .3f);

        /// <summary>How soft the 떡 is: soaked well and simmered 8~10 minutes is 1.</summary>
        public float Soft => InPot > 0 ? Mathf.Clamp01(Mathf.Min(SoakMin, 10) / 10f * .25f + Mathf.Min(CookMin + PaMin * .5f, 10) / 10f * .75f) : Mathf.Clamp01(SoakMin / 10f) * .25f;

        public static string SauceOf(float left) => left > 290 ? "국물이 묽어요" : left >= 215 ? "걸쭉해요" : left >= 150 ? "많이 졸았어요" : "바닥이 눌어요";

        public void Reset()
        {
            Tteok = Warm = SoakMin = Water = Gochu = Powder = Sugar = Soy = Curry = Dashida = Pepper = Stirs = Heat = 0;
            InPot = Eomuk = Fire = CookMin = Pa = PaMin = Tasted = CurryMore = PepperMore = WaterMore = 0;
            Changed?.Invoke();
        }

        /// <summary>The result card's one line: the few amounts that make this dish. It has to fit the card (the sim measures it).</summary>
        public string Summary() =>
            $"불림 {SoakMin:0}분 · 중불 {RmState.Mmss(CookMin)} · 소스 {Left:0}ml {SauceOf(Left)}";
    }

    internal static class Tteokbokki
    {
        public static PotatoKitchen.CustomCourse Course(Recipe recipe)
        {
            var s = new TbState();
            var course = new PotatoKitchen.CustomCourse
            {
                Dish = "신전 떡볶이",
                Stage = recipe.Id,
                FinishLabel = "완성된 떡볶이 보기",
                GoodLine = "쫀득한 밀떡에 걸쭉한 소스가 착 붙었어. 카레 향이 살짝 나는 게 딱 그 맛이야!",
                BadLine = "음… 떡이 딱딱하거나 소스가 묽어. 중불에서 8~10분, 졸면 물 조금!",
            };
            s.Changed = () => course.Measure = s.Summary();
            course.Reset = s.Reset;
            course.DrawResult = (art, k) =>
            {
                TbGame.Served(art, s, 160, 112, k.Time);
                k.Parts.Draw(art);
            };
            course.Steps = new[]
            {
                new PotatoKitchen.StepDef
                {
                    Name = "떡 미지근한 물에 10분 불리기", Time = 50, Demo = PotatoKitchen.Demo.Tap,
                    Make = k => new TbSoakGame(k, s),
                    Desc = "냉장고에서 꺼낸 밀떡 300g은 딱딱해요. 볼에 담고 미지근한 물을 250ml 계량컵으로 두 번 부어 잠기게 해요. 10분(9~12분) 불려 말랑해지면 눌러요.",
                    Hint = "떡 1 → 물 2컵 → 10분에 누르기", Clue = "원문 1 · 떡이 딱딱하면 미지근한 물에 10분"
                },
                new PotatoKitchen.StepDef
                {
                    Name = "냄비에 물 · 장 양념 넣기", Time = 60, Stove = true, Demo = PotatoKitchen.Demo.Tap,
                    Make = k => new TbPasteGame(k, s),
                    Desc = "냄비에 물 500ml(250ml 컵 2번)를 붓고 고추장 2큰술, 고춧가루 1.5큰술(반 큰술 3번), 설탕 2큰술, 진간장 1큰술을 넣어요.",
                    Hint = "물 2 → 고추장 2 → 고춧가루 3 → 설탕 2 → 간장 1", Clue = "원문 2 · 냄비에 물과 양념 재료를 모두 넣고"
                },
                new PotatoKitchen.StepDef
                {
                    Name = "가루 양념 넣고 풀어 끓이기", Time = 55, Stove = true, Demo = PotatoKitchen.Demo.Tap,
                    Make = k => new TbPowderGame(k, s),
                    Desc = "카레가루 1작은술, 다시다 1작은술을 넣고 후추를 1~2번 톡 뿌려요. 덩어리가 없게 3~5번 저어 풀고, 센불에서 소스가 보글보글 끓기 시작하면 눌러요.",
                    Hint = "카레 1 → 다시다 1 → 후추 1~2 → 3~5번 풀기 → 끓으면 누르기", Clue = "원문 2 · 잘 풀어 끓입니다"
                },
                new PotatoKitchen.StepDef
                {
                    Name = "끓으면 떡 · 어묵 넣기", Time = 35, Stove = true, Demo = PotatoKitchen.Demo.Tap,
                    Make = k => new TbAddGame(k, s),
                    Desc = "소스가 끓으면 불린 떡을 물기를 털어 넣고, 한입 크기로 썬 어묵 2장을 한 장씩 넣어요.",
                    Hint = "떡 1 → 어묵 2", Clue = "원문 3 · 소스가 끓기 시작하면 떡과 어묵"
                },
                new PotatoKitchen.StepDef
                {
                    Name = "중불에서 8~10분 끓이기", Time = 45, Stove = true, Demo = PotatoKitchen.Demo.Tap,
                    Make = k => new TbSimmerGame(k, s),
                    Desc = "불을 두 칸 줄여 중불로 맞춰요. 떡이 말랑해지고 소스가 걸쭉해질 때까지 8~10분 끓이고 눌러요.",
                    Hint = "불 2칸 줄이기 → 8~10분에 누르기", Clue = "원문 4 · 중불에서 떡이 말랑해지고 소스가 걸쭉해질 때까지 8~10분"
                },
                new PotatoKitchen.StepDef
                {
                    Name = "대파 넣고 1~2분 더", Time = 40, Stove = true, Demo = PotatoKitchen.Demo.Tap,
                    Make = k => new TbPaGame(k, s),
                    Desc = "어슷 썬 대파 1대를 넣고 1~2분 더 끓여 눌러요.",
                    Hint = "대파 1 → 1~2분에 누르기", Clue = "원문 5 · 대파를 넣고 1~2분 더"
                },
                new PotatoKitchen.StepDef
                {
                    Name = "카레 · 후추 조금, 농도 맞추기", Time = 50, Stove = true, Demo = PotatoKitchen.Demo.Tap,
                    Make = k => new TbFinishGame(k, s),
                    Desc = "소스를 맛보고 신전 느낌이 나게 카레가루와 후추를 한 꼬집씩 더해요. 국물이 너무 졸았으면(215ml 아래) 물을 50ml씩 부어 맞추고, 걸쭉하면 넣지 않아요.",
                    Hint = "맛보기 1 → 카레 1 → 후추 1 → 졸았으면 물", Clue = "원문 6~7 · 카레가루와 후추를 조금씩, 너무 졸면 물"
                }
            };
            course.Measure = s.Summary();
            return course;
        }
    }

    // ====================================================================== art
    /// <summary>
    /// A20 신전 떡볶이: pale wheat 밀떡 sticks that go from dry and cracked to plump and glossy red, folded squares of
    /// 어묵, a sauce that starts as orange-tinged water with lumps of 고추장 and floating chili powder and boils down to a
    /// thick shiny red, 어슷 썬 대파, all served on a green melamine 분식 plate.
    /// </summary>
    internal static class TbArt
    {
        private static readonly Color32 Out = KitchenArt.Out;
        public static readonly Color32 TteokC = Hex("#efe4c8"), SauceC = Hex("#c8341a"), WaterC = Hex("#d0dcdc"), EomukC = Hex("#e4ae68"),
            PaGreen = Hex("#4e9a3a"), PaWhite = Hex("#eef0d8"), CurryC = Hex("#e0a828"), DashidaC = Hex("#d8b07a"), PepperC = Hex("#4a4038"),
            PowderC = Hex("#b8281a"), PlateC = Hex("#2f8a52"), SugarC = Hex("#f6f2ea");

        private static Color32 Shade(Color32 c, float l, int x, int y) => DongpoArt.Shade(c, l, x, y);
        private static float C01(float v) => Mathf.Clamp01(v);

        /// <summary>The sauce: grey-clear water reddening with the paste and powder, deeper and glossier as it boils down.</summary>
        public static Color32 SauceColor(TbState s, float mix = 1)
        {
            float red = C01((s.Gochu / 2 * .55f + s.Powder / 3 * .35f) * Mathf.Lerp(.45f, 1, s.Dissolve * mix));
            // Water warms to orange as the paste goes in, then deepens to the sauce's red.
            Color32 c = Mix(Mix(WaterC, Hex("#e89a6a"), C01(red * 1.6f)), SauceC, C01(red * 1.25f - .2f));
            c = Mix(c, Hex("#d8381a"), s.Thick * red * .5f);
            c = Mix(c, Hex("#7a2412"), C01(s.Soy) * .06f + s.Thick * .08f);
            return Mix(c, CurryC, C01(s.Curry + s.CurryMore * .5f) * .06f);
        }

        private static Vector2 Spot(float cx, float cy, float rx, float ry, int n, float spread)
        {
            float ang = Hash(n, 13) * Mathf.PI * 2, d = Mathf.Sqrt(Hash(17, n)) * spread;
            return new Vector2(Mathf.Round(cx + Mathf.Cos(ang) * d * rx), Mathf.Round(cy + Mathf.Sin(ang) * d * ry));
        }

        /// <summary>
        /// One stick of 밀떡 lying at <paramref name="ang"/>: a rounded cylinder lit along its top. Dry it shows hairline
        /// cracks; <paramref name="soft"/> plumps it; <paramref name="coat"/> glazes it red with a shine line.
        /// </summary>
        public static void Tteok(PixelCanvas a, float cx, float cy, float ang, float soft, float coat, Color32 sauce, int seed, float len = 12)
        {
            float r = 1.8f + C01(soft) * .4f, half = len / 2 + C01(soft) * .4f;
            float ca = Mathf.Cos(ang), sa = Mathf.Sin(ang) * .62f;
            float n = Mathf.Sqrt(ca * ca + sa * sa);
            ca /= n;
            sa /= n;
            Color32 body = Mix(TteokC, Hex("#f8f2e2"), C01(soft) * .4f);
            Color32 coated = Mix(body, Mix(sauce, Hex("#e8502a"), .5f), C01(coat) * .92f);
            for (int y = Mathf.FloorToInt(cy - half - r - 2); y <= cy + half + r + 2; y++)
            for (int x = Mathf.FloorToInt(cx - half - r - 2); x <= cx + half + r + 2; x++)
            {
                float dx = x + .5f - cx, dy = y + .5f - cy;
                float u = dx * ca + dy * sa, v = -dx * sa + dy * ca;
                float uc = Mathf.Clamp(u, -half, half);
                float d = Mathf.Sqrt(Sq(u - uc) + v * v);
                if (d > r + 1)
                    continue;
                if (d > r)
                {
                    a.Blend(x, y, Out, .8f);
                    continue;
                }

                // Lit from above: the side towards the top of the screen is the bright one.
                float side = v * (ca >= 0 ? 1 : -1) / r;
                float light = .84f - side * .2f - (d > r - .8f ? .12f : 0);
                Color32 c = coated;
                if (coat < .3f && soft < .5f && Mathf.Abs(Mathf.Sin(u * 1.7f + seed)) < .12f && Hash(x + seed, y) < .6f)
                    c = Mix(c, Hex("#b8a888"), .5f);
                if (coat > .4f && Mathf.Abs(side + .5f) < .25f && Mathf.Abs(u) < half - 1.5f && Hash(x, y + seed) < .8f)
                {
                    c = Mix(c, Hex("#fff4e8"), .6f * coat);
                    light += .12f;
                }

                a.Blend(x, y, Shade(c, light, x, y));
            }
        }

        /// <summary>A square of 어묵 folded in the sauce or flat on a plate: tan, a little bumpy, reddening with the sauce.</summary>
        public static void Eomuk(PixelCanvas a, float cx, float cy, float w, float h, float coat, Color32 sauce, int seed, float fold = 0)
        {
            int x0 = Mathf.RoundToInt(cx - w / 2), y0 = Mathf.RoundToInt(cy - h / 2), iw = Mathf.RoundToInt(w), ih = Mathf.RoundToInt(h);
            float skew = (Hash(seed, 5) - .5f) * .5f;
            Color32 baseC = Mix(EomukC, Mix(sauce, Hex("#e8502a"), .4f), C01(coat) * .45f);
            for (int j = -1; j <= ih; j++)
            for (int i = -1; i <= iw; i++)
            {
                int x = x0 + i + Mathf.RoundToInt(j * skew), y = y0 + j + Mathf.RoundToInt(Mathf.Sin(i / (float)iw * Mathf.PI) * fold * -2);
                bool edge = i < 0 || j < 0 || i >= iw || j >= ih;
                if (edge)
                {
                    a.Blend(x, y, Out, .85f);
                    continue;
                }

                float n = Vn(i / 1.6f + seed * 3, j / 1.6f);
                float light = .8f - j / (float)ih * .12f + (n - .5f) * .16f + (j == 0 ? .1f : 0);
                if (fold > 0 && Mathf.Abs(i - iw / 2f) < 1)
                    light -= .14f;
                a.Blend(x, y, Shade(baseC, light, x, y));
            }
        }

        /// <summary>A piece of 대파 cut on the slant: a long oval, green leaf or white stalk, its rings showing at the cut.</summary>
        public static void PaPiece(PixelCanvas a, float cx, float cy, bool green, float cook, Color32 sauce, int seed)
        {
            float ang = Hash(seed, 9) * Mathf.PI;
            float ca = Mathf.Cos(ang), sa = Mathf.Sin(ang);
            Color32 c = Mix(green ? PaGreen : PaWhite, sauce, C01(cook) * .3f);
            if (green)
                c = Mix(c, Hex("#7a8a2a"), C01(cook) * .3f);
            for (int y = Mathf.FloorToInt(cy - 5); y <= cy + 5; y++)
            for (int x = Mathf.FloorToInt(cx - 5); x <= cx + 5; x++)
            {
                float dx = x + .5f - cx, dy = (y + .5f - cy) / .7f;
                float u = dx * ca + dy * sa, v = -dx * sa + dy * ca;
                float e = Sq(u / 4.2f) + Sq(v / 1.8f);
                if (e > 1.35f)
                    continue;
                if (e > 1)
                {
                    a.Blend(x, y, Out, .6f);
                    continue;
                }

                Color32 px = e < .3f ? Mix(c, Hex("#f8f8e8"), .45f) : c;
                a.Blend(x, y, Shade(px, .8f - v * .06f, x, y));
            }
        }

        /// <summary>
        /// The sauce in the pot (<paramref name="rx"/>, <paramref name="ry"/> its full surface) with everything in it:
        /// lumps and powder before it is stirred, the 떡 and 어묵, the 대파, bubbles that grow fat and slow as it thickens.
        /// </summary>
        public static void Sauce(PixelCanvas a, float cx, float cy, float rx, float ry, TbState s, float boil, float time, float mix = 1, float portion = 1)
        {
            if (s.Water <= 0)
                return;
            Color32 sauce = SauceColor(s, mix);
            float level = C01(s.Left / 500f) * portion;
            float lrx = rx * (.84f + .16f * level), lry = ry * (.84f + .16f * level), ly = cy + (1 - level) * 3;
            for (int y = Mathf.FloorToInt(ly - lry); y <= ly + lry; y++)
            for (int x = Mathf.FloorToInt(cx - lrx); x <= cx + lrx; x++)
            {
                float e = Sq((x + .5f - cx) / lrx) + Sq((y + .5f - ly) / lry);
                if (e > 1)
                    continue;
                float n = Vn(x / 4f + time * .2f, y / 2.5f);
                float light = .68f - (y - ly) / lry * .07f - (e > .85f ? .1f : 0) + (n - .5f) * .08f;
                Color32 c = sauce;
                // A thick sauce shines: little glossy glints where it catches the light.
                if (s.Thick > .25f && Vn(x / 2.4f + 7, y / 1.4f + time * .15f) > .8f - s.Thick * .08f)
                {
                    c = Mix(c, Hex("#ffb090"), .45f);
                    light += .1f;
                }
                a.Blend(x, y, Shade(c, light, x, y));
            }

            // Chili powder floating before it is stirred in, red specks.
            float loose = 1 - s.Dissolve * mix;
            if (s.Powder > 0 && loose > 0)
                for (int i = 0; i < Mathf.RoundToInt(40 * C01(s.Powder / 3) * loose); i++)
                {
                    Vector2 p = Spot(cx, ly, lrx, lry, 500 + i, .7f);
                    a.Blend((int)p.x, (int)p.y, Hash(i, 3) < .5f ? PowderC : Hex("#8a1a10"));
                }

            if (s.Curry > 0 && loose > 0)
                for (int i = 0; i < Mathf.RoundToInt(14 * loose); i++)
                {
                    Vector2 p = Spot(cx + 8, ly - 2, lrx, lry, 560 + i, .35f);
                    a.Blend((int)p.x, (int)p.y, CurryC);
                }

            if (s.Dashida > 0 && loose > 0)
                for (int i = 0; i < Mathf.RoundToInt(12 * loose); i++)
                {
                    Vector2 p = Spot(cx - 12, ly + 1, lrx, lry, 600 + i, .3f);
                    a.Blend((int)p.x, (int)p.y, DashidaC);
                }

            int lumps = Mathf.RoundToInt(loose * 2.5f * C01(s.Gochu / 2));
            for (int i = 0; i < lumps; i++)
                GangDoenjangArt.Dollop(a, cx + (Hash(i, 61) - .5f) * lrx * 1.1f, ly + (Hash(63, i) - .5f) * lry * .8f, GangDoenjangArt.Gochu, 1, 1.1f);

            // The solids, back to front.
            var pieces = new System.Collections.Generic.List<(Vector2 p, int kind, int seed)>();
            if (s.InPot > 0)
                for (int i = 0; i < 15; i++)
                    pieces.Add((Spot(cx, ly, lrx, lry, i, .78f * Mathf.Sqrt(portion)), 0, i));
            for (int i = 0; i < Mathf.RoundToInt(Mathf.Min(3, s.Eomuk) * 3); i++)
                pieces.Add((Spot(cx, ly, lrx, lry, 100 + i, .78f * Mathf.Sqrt(portion)), 1, i));
            pieces.Sort((p, q) => p.p.y.CompareTo(q.p.y));
            float coat = C01(s.CookMin / 6f) * .75f + s.Thick * .25f;
            foreach (var (p, kind, seed) in pieces)
                if (kind == 0)
                    Tteok(a, p.x, p.y, Hash(seed, 41) * Mathf.PI, s.Soft, coat, sauce, seed);
                else
                    Eomuk(a, p.x, p.y, 10, 6, coat, sauce, seed, .6f);

            if (s.Pa > 0)
                for (int i = 0; i < Mathf.RoundToInt(10 * Mathf.Min(2, s.Pa)); i++)
                {
                    Vector2 p = Spot(cx, ly, lrx, lry, 300 + i, .75f);
                    PaPiece(a, p.x, p.y, i % 3 != 0, C01(s.PaMin / 2), sauce, i);
                }

            if (boil > 0)
                GangDoenjangArt.Bubbles(a, cx, ly, lrx, lry, boil, s.Thick, sauce, time);
        }

        /// <summary>A heap of 밀떡 on a plate (dry, or wet and plump once soaked); <paramref name="gone"/> leaves it bare.</summary>
        public static void TteokPlate(PixelCanvas a, float cx, float cy, float soft, bool gone)
        {
            EggplantArt.Plate(a, cx, cy, 26, 10);
            if (gone)
                return;
            for (int i = 0; i < 12; i++)
                Tteok(a, cx - 13 + (i % 4) * 8 + (i / 4) % 2 * 3, cy - 5 + (i / 4) * 4, .1f + Hash(i, 7) * .4f, soft, 0, WaterC, i, 11);
        }

        /// <summary>Two sheets of 어묵 cut into squares on a plate, <paramref name="left"/> sheets still there.</summary>
        public static void EomukPlate(PixelCanvas a, float cx, float cy, int left)
        {
            EggplantArt.Plate(a, cx, cy, 24, 10);
            for (int i = 0; i < left * 4; i++)
                Eomuk(a, cx - 12 + (i % 4) * 8, cy - 5 + (i / 4) * 5, 8, 5, 0, WaterC, i);
        }

        /// <summary>One 대파 on the board cut on the slant, the pieces piled at the end; <paramref name="gone"/> empties the plate.</summary>
        public static void PaPlate(PixelCanvas a, float cx, float cy, bool gone)
        {
            EggplantArt.Plate(a, cx, cy, 22, 9);
            if (gone)
                return;
            for (int i = 0; i < 12; i++)
                PaPiece(a, cx - 11 + (i % 4) * 7 + (i / 4) % 2 * 2, cy - 4 + (i / 4) * 3, i % 3 != 0, 0, WaterC, i);
        }

        /// <summary>
        /// The 분식 plate: a shallow green melamine oval with a lighter lip, seen from above and in front.
        /// <paramref name="inside"/> draws into its well.
        /// </summary>
        public static void GreenPlate(PixelCanvas a, float cx, float cy, float rx, float ry, System.Action<PixelCanvas> inside = null)
        {
            a.Ellipse(cx + 4, cy + 7, rx * .9f, ry * .8f, Rgba(0, 0, 0, .3f));
            a.Ellipse(cx, cy + 3, rx + 1, ry + 1, Out);
            a.Ellipse(cx, cy + 3, rx, ry, Shade(PlateC, .45f, 0, 0));
            a.Ellipse(cx, cy, rx + 1, ry + 1, Out);
            for (int y = Mathf.FloorToInt(cy - ry); y <= cy + ry; y++)
            for (int x = Mathf.FloorToInt(cx - rx); x <= cx + rx; x++)
            {
                float u = (x + .5f - cx) / rx, e = u * u + Sq((y + .5f - cy) / ry);
                if (e > 1)
                    continue;
                float ei = Sq((x + .5f - cx) / (rx - 6)) + Sq((y + .5f - cy - 1) / (ry - 3.5f));
                float light = ei <= 1 ? .58f + (y - cy) / ry * .08f : .82f - u * .18f - (y > cy ? .1f : 0);
                if (ei > 1 && ei < 1.25f && y < cy)
                    light -= .14f;
                a.Blend(x, y, Shade(PlateC, light, x, y));
            }

            inside?.Invoke(a);
        }
    }

    // ====================================================================== games
    internal abstract class TbGame : PhaseGame
    {
        protected readonly TbState S;
        protected static readonly Vector2 PotC = new Vector2(144, 100), ClockAt = new Vector2(36, 82), KnobAt = new Vector2(36, 150);
        protected const float Rx = 56, Ry = 20, Depth = 24;
        protected static readonly string[] FireName = { "꺼짐", "약불", "중불", "중강불", "센불" };

        protected TbGame(KitchenContext k, TbState s) : base(k) => S = s;

        protected override void Commit() => S.Changed?.Invoke();

        protected static float SurfaceY => PotC.y + 3;

        /// <summary>Fills in what the steps before <paramref name="step"/> would have put in, when they were skipped.</summary>
        protected static void Before(TbState s, int step)
        {
            if (step > 1 && s.Tteok <= 0)
            {
                s.Tteok = 1;
                s.Warm = 2;
                s.SoakMin = 10;
            }

            if (step > 2 && s.Water <= 0)
            {
                s.Water = 500;
                s.Gochu = 2;
                s.Powder = 3;
                s.Sugar = 2;
                s.Soy = 1;
            }

            if (step > 3 && s.Heat <= 0)
            {
                s.Curry = s.Dashida = s.Pepper = 1;
                s.Stirs = 4;
                s.Heat = 1.1f;
            }

            if (step > 4 && s.InPot <= 0)
            {
                s.InPot = 1;
                s.Eomuk = 2;
            }

            if (step > 5 && s.CookMin <= 0)
            {
                s.Fire = 2;
                s.CookMin = 9;
            }

            if (step > 6 && s.Pa <= 0)
            {
                s.Pa = 1;
                s.PaMin = 1.5f;
            }
        }

        /// <summary>The 양은냄비 on the burner with the sauce in it.</summary>
        protected void Pot(PixelCanvas a, int fire, float boil, float mix = 1)
        {
            PuddingArt.Burner(a, PotC.x, PotC.y + Depth - 10, Rx - 10, Ry - 4, fire > 0, K.Time);
            RamenArt.Naembi(a, PotC.x, PotC.y, Rx, Ry, Depth);
            TbArt.Sauce(a, PotC.x, PotC.y + 2, Rx - 5, Ry - 4, S, boil, K.Time, mix);
            if (boil > .3f)
                JokbalTacoArt.Steam(a, PotC.x - 10, PotC.y - 20, 56, boil * (1 - S.Thick * .4f), K.Time);
            KimchiJeonArt.Knob(a, KnobAt.x, KnobAt.y, fire);
        }

        public static void Served(PixelCanvas a, TbState s, float cx, float cy, float time)
        {
            TbArt.GreenPlate(a, cx, cy, 78, 30, c => TbArt.Sauce(c, cx, cy + 1, 64, 22, s, 0, time, 1, .85f));
            JokbalTacoArt.Steam(a, cx - 14, cy - 22, 60, .8f, time);
        }
    }

    // ====================================================================== 1. 떡 불리기
    internal sealed class TbSoakGame : TbGame
    {
        private static readonly Vector2 BowlC = new Vector2(144, 104), PlateAt = new Vector2(266, 146), JugAt = new Vector2(268, 102);

        public TbSoakGame(KitchenContext k, TbState s) : base(k, s)
        {
            S.Reset();
            Add(new Phase
            {
                Key = "tteok", Label = "떡 넣기", Max = 2, Lo = 1, Hi = 1, Zone = "300g", Sound = Sfx.Plop, Act = .55f,
                Set = v => S.Tteok = v, Text = v => v <= 0 ? "아직" : $"{v * 300:0}g",
                Note = v => v < 1 ? "떡을 넣지 않았어요" : "떡이 너무 많아 소스가 모자라요"
            });
            Add(new Phase
            {
                Key = "warm", Label = "미지근한 물 붓기", Max = 4, Lo = 2, Hi = 2, Zone = "떡이 잠기게", Sound = Sfx.Pour, Act = .7f,
                Set = v => S.Warm = v, Text = v => v <= 0 ? "아직" : v < 2 ? "떡이 반만 잠겼어요" : v < 3 ? "떡이 잠겼어요" : "물이 넘칠 것 같아요",
                Note = v => v < 2 ? "물이 모자라 위쪽 떡이 그대로 딱딱해요" : "물을 너무 많이 부어 넘칠 뻔했어요"
            });
            Add(new Phase
            {
                Key = "soak", Label = "불리기", Kind = PhaseKind.Timed, Max = 16, Lo = 9, Hi = 12, Rate = 1.2f, Zone = "10분", Sound = Sfx.Tick,
                Weight = 2, Shout = "말랑해졌어요!", Set = v => S.SoakMin = v,
                Text = v => $"{v:0}분 · " + (v > 12 ? "겉이 퍼지기 시작해요" : v >= 9 ? "손으로 휘면 말랑해요" : v > 4 ? "겉만 부드러워요" : "아직 딱딱해요"),
                Note = v => v < 9 ? "덜 불려 떡 속이 딱딱해요" : "너무 오래 불려 겉이 퍼졌어요"
            });
        }

        protected override string Hint => "떡 1 → 물 2컵 → 10분에 누르기";
        protected override string GoodNote() => $"미지근한 물에 {S.SoakMin:0}분 불려 말랑해졌어요";

        public override void Skip()
        {
            S.Tteok = 1;
            S.Warm = 2;
            S.SoakMin = 10;
        }

        public override void Art(PixelCanvas a)
        {
            float soft = Mathf.Clamp01(S.SoakMin / 10f) * .5f + (S.SoakMin > 12 ? .3f : 0);
            bool inBowl = S.Tteok > 0 && !(Is("tteok") && Acting);
            SteelBowl(a, BowlC.x, BowlC.y, 52, 18, 24, c =>
            {
                if (inBowl)
                    for (int i = 0; i < 16; i++)
                    {
                        float x = BowlC.x - 28 + (i % 6) * 11 + (i / 6) % 2 * 4, y = BowlC.y - 3 + (i / 6) * 5 + (Hash(i, 3) - .5f) * 2;
                        TbArt.Tteok(c, x, y, .15f + Hash(i, 7) * .5f, soft, 0, TbArt.WaterC, i);
                    }

                float w = Is("warm") && Acting ? Mathf.Max(0, S.Warm - 1 + T) : S.Warm;
                if (w > 0)
                {
                    // Lukewarm water: clear, a faint haze of starch the longer the 떡 sits in it.
                    float f = Mathf.Min(1, w / 2);
                    Color32 col = Mix(Hex("#cfe0e6"), Hex("#f0ece0"), Mathf.Clamp01(S.SoakMin / 12f) * .5f);
                    float lrx = 42 * (.75f + .25f * f), lry = 13 * (.75f + .25f * f), ly = BowlC.y + 3 - f * 2;
                    for (int y = Mathf.FloorToInt(ly - lry); y <= ly + lry; y++)
                    for (int x = Mathf.FloorToInt(BowlC.x - lrx); x <= BowlC.x + lrx; x++)
                    {
                        float e = Sq((x + .5f - BowlC.x) / lrx) + Sq((y + .5f - ly) / lry);
                        if (e > 1)
                            continue;
                        float shine = Sq((x - BowlC.x + lrx * .35f) / (lrx * .2f)) + Sq((y - ly + lry * .5f) / (lry * .15f)) < 1 ? .35f : 0;
                        c.Blend(x, y, Mix(col, Hex("#ffffff"), shine), .35f + f * .15f + shine);
                    }
                }
            });
            if (S.Warm > 0 && S.SoakMin < 6)
                JokbalTacoArt.Steam(a, BowlC.x - 8, BowlC.y - 14, 40, .25f, K.Time);
            if (Reached("soak"))
                TacoGame.Clock(a, ClockAt.x, ClockAt.y, S.SoakMin);
            TbArt.TteokPlate(a, PlateAt.x, PlateAt.y, 0, S.Tteok > 0);
            if (!(Is("warm") && Acting))
                a.Blit(PuddingArt.Jug(S.Warm >= 2 ? .1f : S.Warm >= 1 ? .5f : .9f, Hex("#cfe0e6")), JugAt.x - 17, JugAt.y - 20);
        }

        public override void ArtTop(PixelCanvas a)
        {
            if (Is("tteok") && Acting)
            {
                float t = T;
                for (int i = 0; i < 12; i++)
                {
                    float x = Mathf.Lerp(PlateAt.x - 13 + (i % 4) * 8, BowlC.x - 24 + (i % 4) * 14, t);
                    float y = Mathf.Lerp(PlateAt.y - 5 + (i / 4) * 4, BowlC.y - 2 + (i / 4) * 4, t) - Mathf.Sin(t * Mathf.PI) * 28;
                    TbArt.Tteok(a, x, y, .1f + Hash(i, 7) * .4f, 0, 0, TbArt.WaterC, i, 11);
                }
            }

            if (Is("warm") && Acting)
            {
                float t = T;
                a.BlitRotated(PuddingArt.Jug(1 - t * .5f, Hex("#cfe0e6")), BowlC.x + 14, BowlC.y - 46, -.9f * Mathf.Min(1, t * 3), -2, -2);
                if (t > .2f && t < .9f)
                    for (float y = BowlC.y - 40; y < BowlC.y; y++)
                    {
                        float x = BowlC.x + 10 + Mathf.Sin(y * .4f + K.Time * 20) * .5f;
                        a.FillRect(Mathf.Round(x) - 1, y, 5, 1, KitchenArt.Out, .35f);
                        a.FillRect(Mathf.Round(x), y, 3, 1, Hex("#e4f0f4"));
                    }
            }

            if (Done || Acting)
                return;
            if (Is("tteok") && S.Tteok < 1)
                Arrow(a, PlateAt.x, PlateAt.y - 14);
            else if (Is("warm") && S.Warm < 2)
                Arrow(a, JugAt.x, JugAt.y - 26);
        }
    }

    // ====================================================================== 2. 물 · 장 양념
    internal sealed class TbPasteGame : TbGame
    {
        private static readonly Vector2 JugAt = new Vector2(52, 112), GochuAt = new Vector2(232, 150), PowderAt = new Vector2(272, 150),
            SugarAt = new Vector2(250, 112), SoyAt = new Vector2(292, 108);

        public TbPasteGame(KitchenContext k, TbState s) : base(k, s)
        {
            Before(S, 2);
            S.Water = S.Gochu = S.Powder = S.Sugar = S.Soy = 0;
            Add(new Phase
            {
                Key = "water", Label = "물 붓기 (250ml 컵)", Max = 4, Lo = 2, Hi = 2, Zone = "500ml", Sound = Sfx.Pour, Act = .7f,
                Set = v => S.Water = v * 250, Text = v => $"{v * 250:0}ml",
                Note = v => v < 2 ? "물이 적어 금방 졸고 짜요" : "물이 많아 소스가 한강이에요"
            });
            Add(new Phase
            {
                Key = "gochu", Label = "고추장 넣기", Max = 4, Lo = 2, Hi = 2, Zone = "2큰술", Sound = Sfx.Plop, Act = .55f,
                Set = v => S.Gochu = v, Text = v => $"{v:0}큰술",
                Note = v => v < 2 ? "고추장이 모자라 소스가 연해요" : "고추장이 많아 텁텁하고 짜요"
            });
            Add(new Phase
            {
                Key = "powder", Label = "고춧가루 넣기", Max = 6, Lo = 3, Hi = 3, Zone = "1.5큰술", Sound = Sfx.Salt, Act = .45f,
                Set = v => S.Powder = v, Text = v => $"{v * .5f:0.#}큰술",
                OnTap = () => Toss(new Vector2(PotC.x + 6, PotC.y - 30), new Vector2(PotC.x, SurfaceY), TbArt.PowderC, 18, 26),
                Note = v => v < 3 ? "고춧가루가 모자라 색이 흐려요" : "고춧가루가 많아 맵고 텁텁해요"
            });
            Add(new Phase
            {
                Key = "sugar", Label = "설탕 넣기", Max = 4, Lo = 2, Hi = 2, Zone = "2큰술", Sound = Sfx.Salt, Act = .45f,
                Set = v => S.Sugar = v, Text = v => $"{v:0}큰술",
                OnTap = () => Toss(new Vector2(PotC.x - 4, PotC.y - 30), new Vector2(PotC.x, SurfaceY), TbArt.SugarC, 14, 20),
                Note = v => v < 2 ? "설탕이 모자라 맵기만 해요" : "설탕이 많아 너무 달아요"
            });
            Add(new Phase
            {
                Key = "soy", Label = "진간장 넣기", Max = 3, Lo = 1, Hi = 1, Zone = "1큰술", Sound = Sfx.Drip, Act = .5f,
                Set = v => S.Soy = v, Text = v => $"{v:0}큰술",
                Note = v => v < 1 ? "간장을 빠뜨려 감칠맛이 비어요" : "간장이 많아 짜고 색이 탁해요"
            });
        }

        protected override string Hint => "물 2 → 고추장 2 → 고춧가루 3 → 설탕 2 → 간장 1";
        protected override string GoodNote() => "물 500ml에 장 양념을 정량대로 넣었어요";

        public override void Skip()
        {
            S.Water = 500;
            S.Gochu = 2;
            S.Powder = 3;
            S.Sugar = 2;
            S.Soy = 1;
        }

        public override void Art(PixelCanvas a)
        {
            Pot(a, 0, 0, 0);
            float cups = V("water");
            if (!(Is("water") && Acting))
                a.Blit(PuddingArt.Jug(cups < 4 ? 250f / 330 : 0, TbArt.WaterC), JugAt.x - 17, JugAt.y - 20);
            GangDoenjangArt.Tub(a, GochuAt.x, GochuAt.y, GangDoenjangArt.Gochu, 1 - S.Gochu * .15f);
            a.Blit(YukjeonArt.Bottle(2), PowderAt.x - 10, PowderAt.y - 14);
            ToastCookieArt.SugarDish(a, SugarAt.x, SugarAt.y, 3 - Mathf.Min(3, S.Sugar));
            a.Blit(YukjeonArt.Bottle(7), SoyAt.x - 6, SoyAt.y - 26);
        }

        public override void ArtTop(PixelCanvas a)
        {
            if (Is("water") && Acting)
            {
                float t = T, tip = Mathf.Min(1, t * 3);
                a.BlitRotated(PuddingArt.Jug((1 - t) * 250f / 330, TbArt.WaterC), PotC.x + 12, PotC.y - 46, -.9f * tip, -2, -2);
                if (t > .25f && t < .9f)
                    for (float y = PotC.y - 40; y < SurfaceY; y++)
                    {
                        float x = PotC.x + 8 + Mathf.Sin(y * .4f + K.Time * 20) * .5f;
                        a.FillRect(Mathf.Round(x) - 1, y, 5, 1, KitchenArt.Out, .35f);
                        a.FillRect(Mathf.Round(x), y, 3, 1, Mix(TbArt.WaterC, Hex("#ffffff"), .3f));
                    }
            }

            if (Is("gochu") && Acting)
            {
                float t = T, x = Mathf.Lerp(GochuAt.x, PotC.x - 8, t), y = Mathf.Lerp(GochuAt.y - 4, SurfaceY, t) - Mathf.Sin(t * Mathf.PI) * 26;
                GangDoenjangArt.WoodSpoon(a, x, y);
                GangDoenjangArt.Dollop(a, x, y - 1, GangDoenjangArt.Gochu, 1, .7f);
            }

            if ((Is("powder") || Is("sugar")) && Acting)
            {
                bool powder = Is("powder");
                Vector2 from = powder ? PowderAt : SugarAt;
                float t = T, x = Mathf.Lerp(from.x, PotC.x + (powder ? 6 : -4), Mathf.Min(1, t * 1.6f)), y = Mathf.Lerp(from.y - 6, PotC.y - 30, Mathf.Min(1, t * 1.6f));
                DongpoArt.Spoon(a, x, y, powder ? TbArt.PowderC : TbArt.SugarC, t > .6f ? (t - .6f) * 2.5f : 0, !powder);
            }

            if (Is("soy") && Acting)
            {
                float t = T, tip = Mathf.Min(1, t * 2.5f);
                a.BlitRotated(YukjeonArt.Bottle(7), PotC.x + 20, PotC.y - 44, -1.6f * tip, -2, -2);
                if (t > .3f && t < .85f)
                    for (float y = PotC.y - 30; y < SurfaceY; y += 1)
                        a.FillRect(PotC.x + 6, y, 1, 1, Hex("#3a2010"));
            }

            if (Done || Acting)
                return;
            if (Is("water") && V("water") < 2)
                Arrow(a, JugAt.x, JugAt.y - 26);
            else if (Is("gochu") && S.Gochu < 2)
                Arrow(a, GochuAt.x, GochuAt.y - 14);
            else if (Is("powder") && S.Powder < 3)
                Arrow(a, PowderAt.x, PowderAt.y - 18);
            else if (Is("sugar") && S.Sugar < 2)
                Arrow(a, SugarAt.x, SugarAt.y - 12);
            else if (Is("soy") && S.Soy < 1)
                Arrow(a, SoyAt.x, SoyAt.y - 30);
        }
    }

    // ====================================================================== 3. 가루 양념 · 풀어 끓이기
    internal sealed class TbPowderGame : TbGame
    {
        private static readonly Vector2 CurryAt = new Vector2(236, 148), DashidaAt = new Vector2(266, 148), PepperAt = new Vector2(296, 148);

        public TbPowderGame(KitchenContext k, TbState s) : base(k, s)
        {
            Before(S, 3);
            S.Curry = S.Dashida = S.Pepper = S.Stirs = S.Heat = 0;
            Add(new Phase
            {
                Key = "curry", Label = "카레가루 넣기", Max = 3, Lo = 1, Hi = 1, Zone = "1작은술", Sound = Sfx.Salt, Act = .45f,
                Set = v => S.Curry = v, Text = v => $"{v:0}작은술",
                OnTap = () => Toss(new Vector2(PotC.x + 10, PotC.y - 30), new Vector2(PotC.x + 8, SurfaceY), TbArt.CurryC, 16, 14),
                Note = v => v < 1 ? "카레가루를 빠뜨려 신전 맛이 안 나요" : "카레가루가 많아 카레 떡볶이가 됐어요"
            });
            Add(new Phase
            {
                Key = "dashida", Label = "다시다 넣기", Max = 3, Lo = 1, Hi = 1, Zone = "1작은술", Sound = Sfx.Salt, Act = .45f,
                Set = v => S.Dashida = v, Text = v => $"{v:0}작은술",
                OnTap = () => Toss(new Vector2(PotC.x - 10, PotC.y - 30), new Vector2(PotC.x - 12, SurfaceY), TbArt.DashidaC, 14, 14),
                Note = v => v < 1 ? "다시다를 빠뜨려 맛이 밍밍해요" : "다시다가 많아 짜고 조미료 맛이 세요"
            });
            Add(new Phase
            {
                Key = "pepper", Label = "후추 톡톡", Max = 5, Lo = 1, Hi = 2, Zone = "약간", Sound = Sfx.Salt, Act = .35f,
                Set = v => S.Pepper = v, Text = v => $"{v:0}번",
                OnTap = () => Toss(new Vector2(PotC.x + 20, PotC.y - 34), new Vector2(PotC.x + 6, SurfaceY), TbArt.PepperC, 10, 26),
                Note = v => v < 1 ? "후추를 빠뜨렸어요" : "후추가 많아 맵싸해요"
            });
            Add(new Phase
            {
                Key = "stir", Label = "풀기", Max = 8, Lo = 3, Hi = 5, Zone = "3~5번", Sound = Sfx.Stir, Act = .4f,
                Set = v => S.Stirs = v, Text = v => v >= 3 ? $"{v:0}번 · 덩어리 없이 풀렸어요" : $"{v:0}번 · 고추장 덩어리가 남았어요",
                Note = v => v < 3 ? "고추장 덩어리가 그대로 남았어요" : "너무 오래 저어 손만 아파요"
            });
            Add(new Phase
            {
                Key = "heat", Label = "센불로 끓이기", Kind = PhaseKind.Timed, Max = 1.5f, Lo = 1, Hi = 1.25f, Rate = .14f, Zone = "끓기 시작", Sound = Sfx.Tick,
                Weight = 2, Set = v => S.Heat = v, Shout = "끓어요!",
                Text = v => v >= 1 ? "보글보글 끓어요!" : v > .7f ? "가장자리에 기포가 올라와요" : "데워지는 중",
                Note = v => v < 1 ? "끓기 전에 멈춰 떡을 넣으면 퍼져요" : "한참 끓여 소스가 졸기 시작했어요"
            });
        }

        protected override string Hint => "카레 1 → 다시다 1 → 후추 1~2 → 3~5번 풀기 → 끓으면 누르기";
        protected override string GoodNote() => "가루 양념까지 풀어 센불에 끓였어요";

        public override void Skip()
        {
            S.Curry = S.Dashida = S.Pepper = 1;
            S.Stirs = 4;
            S.Heat = 1.1f;
        }

        public override void Art(PixelCanvas a)
        {
            bool on = Reached("heat");
            float boil = on ? Mathf.Clamp01((S.Heat - .55f) / .45f) : 0;
            Pot(a, on ? 4 : 0, boil);
            a.Blit(PulledPorkArt.Jar(TbArt.CurryC, Hex("#c83a2a")), CurryAt.x - 7, CurryAt.y - 10);
            a.Blit(PulledPorkArt.Jar(TbArt.DashidaC, Hex("#3a6ab0")), DashidaAt.x - 7, DashidaAt.y - 10);
            a.Blit(PulledPorkArt.Jar(TbArt.PepperC, Hex("#2a2a2a")), PepperAt.x - 7, PepperAt.y - 10);
        }

        public override void ArtTop(PixelCanvas a)
        {
            if ((Is("curry") || Is("dashida")) && Acting)
            {
                bool curry = Is("curry");
                Vector2 from = curry ? CurryAt : DashidaAt;
                float t = T, f = Mathf.Min(1, t * 1.6f);
                DongpoArt.Spoon(a, Mathf.Lerp(from.x, PotC.x + (curry ? 10 : -10), f), Mathf.Lerp(from.y - 8, PotC.y - 30, f),
                    curry ? TbArt.CurryC : TbArt.DashidaC, t > .6f ? (t - .6f) * 2.5f : 0);
            }

            if (Is("pepper") && Acting)
            {
                float t = T;
                a.BlitRotated(PulledPorkArt.Jar(TbArt.PepperC, Hex("#2a2a2a")), PotC.x + 22, PotC.y - 44, 2.6f + Mathf.Sin(t * Mathf.PI * 2) * .3f, -7, -10);
            }

            if (Is("stir") && !Done)
            {
                float ang = K.Time * 9 * (Acting ? 1 : 0) + V("stir") * 2.1f;
                GangDoenjangArt.WoodSpoon(a, PotC.x + Mathf.Cos(ang) * 24, SurfaceY + Mathf.Sin(ang) * 7, .3f);
            }

            if (Done || Acting)
                return;
            if (Is("curry") && S.Curry < 1)
                Arrow(a, CurryAt.x, CurryAt.y - 14);
            else if (Is("dashida") && S.Dashida < 1)
                Arrow(a, DashidaAt.x, DashidaAt.y - 14);
            else if (Is("pepper") && S.Pepper < 1)
                Arrow(a, PepperAt.x, PepperAt.y - 14);
        }
    }

    // ====================================================================== 4. 떡 · 어묵 넣기
    internal sealed class TbAddGame : TbGame
    {
        private static readonly Vector2 TteokAt = new Vector2(266, 108), EomukAt = new Vector2(266, 148);

        public TbAddGame(KitchenContext k, TbState s) : base(k, s)
        {
            Before(S, 4);
            S.InPot = S.Eomuk = 0;
            Add(new Phase
            {
                Key = "tteok", Label = "떡 넣기", Max = 2, Lo = 1, Hi = 1, Zone = "불린 떡 전부", Sound = Sfx.Plop, Act = .55f,
                Set = v => S.InPot = v, Text = v => v <= 0 ? "아직" : "다 넣었어요",
                Note = v => "떡을 넣지 않았어요"
            });
            Add(new Phase
            {
                Key = "eomuk", Label = "어묵 넣기", Max = 4, Lo = 2, Hi = 2, Zone = "2장", Sound = Sfx.Plop, Act = .5f,
                Set = v => S.Eomuk = v, Text = v => $"{v:0}장",
                Note = v => v < 2 ? "어묵이 모자라요" : "어묵이 많아 떡볶이인지 어묵탕인지 몰라요"
            });
        }

        protected override string Hint => "떡 1 → 어묵 2";
        protected override string GoodNote() => "끓는 소스에 떡과 어묵 2장을 넣었어요";

        public override void Skip()
        {
            S.InPot = 1;
            S.Eomuk = 2;
        }

        public override void Art(PixelCanvas a)
        {
            float inPot = S.InPot, eomuk = S.Eomuk;
            if (Is("tteok") && Acting)
                S.InPot = 0;
            if (Is("eomuk") && Acting)
                S.Eomuk = Mathf.Max(0, S.Eomuk - 1);
            Pot(a, 4, 1);
            S.InPot = inPot;
            S.Eomuk = eomuk;
            TbArt.TteokPlate(a, TteokAt.x, TteokAt.y, .55f, S.InPot > 0);
            TbArt.EomukPlate(a, EomukAt.x, EomukAt.y, Mathf.Max(0, 2 - Mathf.RoundToInt(S.Eomuk)));
        }

        public override void ArtTop(PixelCanvas a)
        {
            if (Is("tteok") && Acting)
            {
                float t = T;
                for (int i = 0; i < 12; i++)
                {
                    float x = Mathf.Lerp(TteokAt.x - 13 + (i % 4) * 8, PotC.x - 26 + (i % 4) * 16, t);
                    float y = Mathf.Lerp(TteokAt.y - 5 + (i / 4) * 4, SurfaceY - 4 + (i / 4) * 5, t) - Mathf.Sin(t * Mathf.PI) * 24;
                    TbArt.Tteok(a, x, y, .1f + Hash(i, 7) * .4f, .55f, 0, TbArt.WaterC, i, 11);
                }
            }

            if (Is("eomuk") && Acting)
            {
                float t = T;
                for (int i = 0; i < 4; i++)
                {
                    float x = Mathf.Lerp(EomukAt.x - 12 + i * 8, PotC.x - 16 + i * 11, t);
                    float y = Mathf.Lerp(EomukAt.y - 5, SurfaceY, t) - Mathf.Sin(t * Mathf.PI) * 24;
                    TbArt.Eomuk(a, x, y, 8, 5, 0, TbArt.WaterC, i);
                }
            }

            if (Done || Acting)
                return;
            if (Is("tteok") && S.InPot < 1)
                Arrow(a, TteokAt.x, TteokAt.y - 14);
            else if (Is("eomuk") && S.Eomuk < 2)
                Arrow(a, EomukAt.x, EomukAt.y - 14);
        }
    }

    // ====================================================================== 5. 중불 8~10분
    internal sealed class TbSimmerGame : TbGame
    {
        public TbSimmerGame(KitchenContext k, TbState s) : base(k, s)
        {
            Before(S, 5);
            S.CookMin = 0;
            S.Fire = 4;
            Add(new Phase
            {
                Key = "fire", Label = "불 줄이기", Max = 4, Lo = 2, Hi = 2, Zone = "중불", Sound = Sfx.Tick, Act = .3f,
                Set = v => S.Fire = 4 - v, Text = v => FireName[Mathf.Clamp(4 - Mathf.RoundToInt(v), 0, 4)],
                Note = v => v < 2 ? "센불 그대로라 소스가 금방 졸고 떡이 덜 익어요" : "불이 너무 약해 소스가 걸쭉해지지 않아요"
            });
            Add(new Phase
            {
                Key = "cook", Label = "끓이기", Kind = PhaseKind.Timed, Max = 14, Lo = 8, Hi = 10, Rate = .8f, Zone = "8~10분", Sound = Sfx.Tick,
                Weight = 3, Shout = "말랑 · 걸쭉!", Set = v => S.CookMin = v,
                Text = v => RmState.Mmss(v) + " · " + (v > 10 ? "소스가 졸아 바닥에 눌어요" : v >= 8 ? "떡이 말랑, 소스가 걸쭉해요" : v > 4 ? "떡이 아직 단단해요" : "소스가 묽어요"),
                Note = v => v < 8 ? "떡 속이 덜 익고 소스가 묽어요" : "너무 오래 끓여 떡이 퍼지고 소스가 눌었어요"
            });
        }

        protected override string Hint => "불 2칸 줄이기 → 8~10분에 누르기";
        protected override string GoodNote() => $"중불에서 {RmState.Mmss(S.CookMin)}, 떡이 말랑하고 소스가 걸쭉해요";

        public override void Skip()
        {
            S.Fire = 2;
            S.CookMin = 9;
        }

        private int Level => Mathf.Clamp(Mathf.RoundToInt(S.Fire), 0, 4);

        public override void Art(PixelCanvas a)
        {
            Pot(a, Level, Level <= 0 ? 0 : Level >= 3 ? 1 : Level == 2 ? .7f : .35f);
            if (Reached("cook"))
                TacoGame.Clock(a, ClockAt.x, ClockAt.y, S.CookMin);
        }

        public override void ArtTop(PixelCanvas a)
        {
            if (Done || Acting)
                return;
            if (Is("fire") && V("fire") < 2)
                Arrow(a, KnobAt.x, KnobAt.y - 18);
        }
    }

    // ====================================================================== 6. 대파 1~2분
    internal sealed class TbPaGame : TbGame
    {
        private static readonly Vector2 PaAt = new Vector2(266, 140);

        public TbPaGame(KitchenContext k, TbState s) : base(k, s)
        {
            Before(S, 6);
            S.Pa = S.PaMin = 0;
            Add(new Phase
            {
                Key = "pa", Label = "대파 넣기", Max = 3, Lo = 1, Hi = 1, Zone = "1대", Sound = Sfx.Plop, Act = .5f,
                Set = v => S.Pa = v, Text = v => v <= 0 ? "아직" : $"{v:0}대",
                Note = v => v < 1 ? "대파를 빠뜨렸어요" : "대파가 많아 소스가 묽어져요"
            });
            Add(new Phase
            {
                Key = "last", Label = "더 끓이기", Kind = PhaseKind.Timed, Max = 4, Lo = 1, Hi = 2, Rate = .35f, Zone = "1~2분", Sound = Sfx.Tick,
                Weight = 2, Shout = "1~2분!", Set = v => S.PaMin = v,
                Text = v => RmState.Mmss(v) + " · " + (v > 2 ? "대파가 흐물해져요" : v >= 1 ? "대파 숨이 살짝 죽었어요" : "대파가 생생해요"),
                Note = v => v < 1 ? "대파가 아직 생으로 매워요" : "대파가 흐물해지고 소스가 졸았어요"
            });
        }

        protected override string Hint => "대파 1 → 1~2분에 누르기";
        protected override string GoodNote() => $"대파를 넣고 {RmState.Mmss(S.PaMin)} 더 끓였어요";

        public override void Skip()
        {
            S.Pa = 1;
            S.PaMin = 1.5f;
        }

        public override void Art(PixelCanvas a)
        {
            float pa = S.Pa;
            if (Is("pa") && Acting)
                S.Pa = 0;
            Pot(a, Mathf.RoundToInt(S.Fire), .7f);
            S.Pa = pa;
            if (Reached("last"))
                TacoGame.Clock(a, ClockAt.x, ClockAt.y, S.PaMin);
            TbArt.PaPlate(a, PaAt.x, PaAt.y, S.Pa > 0);
        }

        public override void ArtTop(PixelCanvas a)
        {
            if (Is("pa") && Acting)
            {
                float t = T;
                for (int i = 0; i < 12; i++)
                {
                    float x = Mathf.Lerp(PaAt.x - 11 + (i % 4) * 7, PotC.x - 24 + (i % 4) * 15, t);
                    float y = Mathf.Lerp(PaAt.y - 4 + (i / 4) * 3, SurfaceY - 4 + (i / 4) * 4, t) - Mathf.Sin(t * Mathf.PI) * 24;
                    TbArt.PaPiece(a, x, y, i % 3 != 0, 0, TbArt.WaterC, i);
                }
            }
            else if (!Done && Is("pa") && S.Pa < 1)
                Arrow(a, PaAt.x, PaAt.y - 14);
        }
    }

    // ====================================================================== 7. 카레 · 후추 조금, 농도
    internal sealed class TbFinishGame : TbGame
    {
        private static readonly Vector2 CurryAt = new Vector2(246, 148), PepperAt = new Vector2(278, 148), CupAt = new Vector2(276, 104);
        private readonly int need, most;

        public TbFinishGame(KitchenContext k, TbState s) : base(k, s)
        {
            Before(S, 7);
            S.Tasted = S.CurryMore = S.PepperMore = S.WaterMore = 0;
            float left = S.Left;
            // The fewest 50ml pours that bring the sauce back to 215ml, and the most before it runs thin past 290ml.
            need = Mathf.Max(0, Mathf.CeilToInt((215 - left) / 50f - .001f));
            most = Mathf.Max(need, Mathf.FloorToInt((290 - left) / 50f + .001f));
            Add(new Phase
            {
                Key = "taste", Label = "맛보기", Max = 2, Lo = 1, Hi = 2, Zone = "한 입", Sound = Sfx.Tap, Act = .9f,
                Set = v => S.Tasted = v, Text = v => v <= 0 ? "아직" : TbState.SauceOf(S.Left),
                Note = v => "맛을 보지 않았어요"
            });
            Add(new Phase
            {
                Key = "curry", Label = "카레가루 조금 더", Max = 3, Lo = 1, Hi = 1, Zone = "한 꼬집", Sound = Sfx.Salt, Act = .4f, Mid = 85,
                Set = v => S.CurryMore = v, Text = v => $"{v:0}꼬집",
                OnTap = () => Toss(CurryAt + new Vector2(0, -12), new Vector2(PotC.x + 6, SurfaceY), TbArt.CurryC, 8, 20),
                Note = v => v < 1 ? "신전 느낌이 조금 아쉬워요" : "카레가루가 많아 카레 맛이 앞서요"
            });
            Add(new Phase
            {
                Key = "pepper", Label = "후추 조금 더", Max = 3, Lo = 1, Hi = 1, Zone = "한 꼬집", Sound = Sfx.Salt, Act = .4f, Mid = 85,
                Set = v => S.PepperMore = v, Text = v => $"{v:0}꼬집",
                OnTap = () => Toss(PepperAt + new Vector2(0, -12), new Vector2(PotC.x - 6, SurfaceY), TbArt.PepperC, 8, 20),
                Note = v => v < 1 ? "후추 향이 조금 아쉬워요" : "후추가 많아 맵싸해요"
            });
            Add(new Phase
            {
                Key = "water", Label = "물로 농도 맞추기", Max = 5, Lo = need, Hi = most,
                Zone = need <= 0 && most <= 0 ? "넣지 않기" : need == most ? $"50ml {need}번" : $"50ml {need}~{most}번",
                Sound = Sfx.Pour, Act = .5f, Weight = 2,
                Set = v => S.WaterMore = v, Text = v => $"{v * 50:0}ml · {TbState.SauceOf(S.Left)}",
                Note = v => S.Left < 215 ? "소스가 너무 졸아 떡이 눌어붙어요" : "물을 너무 부어 소스가 묽어졌어요"
            });
        }

        protected override string Hint => "맛보기 1 → 카레 1 → 후추 1 → 졸았으면 물";
        protected override string GoodNote() => $"신전 맛을 더하고 농도를 맞췄어요 · 소스 {S.Left:0}ml";

        protected override void OnPhase(Phase p)
        {
            // Leaving water out is a choice too: give the player a moment before the step moves on.
            if (p.Key == "water")
                idle = -1;
        }

        public override void Skip()
        {
            S.Tasted = 1;
            S.CurryMore = S.PepperMore = 1;
            S.WaterMore = need;
        }

        public override Callout? Shout =>
            Is("water") && !Done ? new Callout(TbState.SauceOf(S.Left), S.Left >= 215 && S.Left <= 290 ? "#a8dcb0" : "#f0c890") : base.Shout;

        public override void Art(PixelCanvas a)
        {
            Pot(a, 1, .35f);
            a.Blit(PulledPorkArt.Jar(TbArt.CurryC, Hex("#c83a2a")), CurryAt.x - 7, CurryAt.y - 10);
            a.Blit(PulledPorkArt.Jar(TbArt.PepperC, Hex("#2a2a2a")), PepperAt.x - 7, PepperAt.y - 10);
            if (!(Is("water") && Acting))
                a.Blit(PuddingArt.Jug(.55f, TbArt.WaterC), CupAt.x - 17, CupAt.y - 20);
        }

        public override void ArtTop(PixelCanvas a)
        {
            Color32 sauce = TbArt.SauceColor(S);
            if (Is("taste") && Acting)
            {
                float t = T, dip = t < .4f ? t / .4f : 1 - (t - .4f) / .6f;
                DjArt.Spoon(a, PotC.x + 20, Mathf.Lerp(PotC.y - 40, SurfaceY, dip), sauce, t > .3f);
            }
            else if (Past("taste") && !Done)
                DjArt.Spoon(a, 222, 122, sauce, false);

            if (Is("water") && Acting)
            {
                float t = T;
                a.BlitRotated(PuddingArt.Jug(.55f - t * .1f, TbArt.WaterC), PotC.x + 12, PotC.y - 46, -.9f * Mathf.Min(1, t * 3), -2, -2);
                if (t > .25f && t < .8f)
                    for (float y = PotC.y - 40; y < SurfaceY; y++)
                        a.FillRect(Mathf.Round(PotC.x + 8 + Mathf.Sin(y * .4f + K.Time * 20) * .5f), y, 2, 1, Mix(TbArt.WaterC, Hex("#ffffff"), .3f));
            }

            if (Done || Acting)
                return;
            if (Is("taste") && S.Tasted < 1)
                Arrow(a, PotC.x + 20, PotC.y - 50);
            else if (Is("curry") && S.CurryMore < 1)
                Arrow(a, CurryAt.x, CurryAt.y - 14);
            else if (Is("pepper") && S.PepperMore < 1)
                Arrow(a, PepperAt.x, PepperAt.y - 14);
            else if (Is("water") && S.WaterMore < need)
                Arrow(a, CupAt.x, CupAt.y - 26);
        }
    }
}
