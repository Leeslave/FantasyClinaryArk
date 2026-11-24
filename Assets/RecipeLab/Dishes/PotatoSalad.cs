using System.Collections.Generic;
using UnityEngine;
using static FantasyClinaryArk.Px;

namespace FantasyClinaryArk
{
    /// <summary>
    /// One bowl of C11 감자 샐러드 (심야식당 11화). The source gives the amounts (감자 2개 300g, 오이 1/3개, 당근 1/4개, 양파
    /// 1/8개, 마요네즈 3큰술, 식초 1작은술, 소금 1/3작은술, 후추 약간), 12~15분 삶기, 오이 5분 절이기, 당근 2분 데치기, and that
    /// the potato is crushed with a fork leaving small lumps. Decided here: 깍둑썰기 = 감자 하나에 세로 3 · 가로 3번, 으깰 때 소금
    /// '약간' = 2꼬집, 으깨기 6~9번, 오이 14장, 당근 6~8번 · 양파 8~12번 썰기, 후추 '약간' = 2~3번, 섞기 5~8번, 냉장고 '잠깐' =
    /// 10~20분, and the 촬영 포인트's small ice-cream scoop to serve (2스쿱).
    /// </summary>
    internal sealed class PsState
    {
        public int Cuts1 = 6, Cuts2 = 6, Vinegar = 1, Salt = 2, MashTaps = 7, Slices = 14, CukeSalt = 1, Squeeze = 2, CarrotCuts = 7, OnionCuts = 10,
            Mayo = 3, Pepper = 2, Stirs = 6, Scoops = 2;
        public float BoilMin = 13.5f, CukeMin = 5, BlanchMin = 2.1f, Warm = 1.1f, ChillMin = 15;
        public bool InPot = true, Drained = true, VegIn = true;
        public System.Action Changed;

        public float Mash => MashTaps / 7.5f;
        public float Cooked => Mathf.Clamp01(BoilMin / 13.5f);
        public float Over => Mathf.Clamp01((BoilMin - 15) / 5);
        public float Mixed => Mathf.Clamp01(Stirs / 6f);
        public Color32 Lump => PsArt.Potato(Cooked, Over);
        public Color32 Paste => Mix(Hex("#ecd288"), MashArt.MayoC, Mathf.Clamp01(Mayo / 3f) * Mixed * .55f);

        public void Reset()
        {
            Cuts1 = Cuts2 = Vinegar = Salt = MashTaps = Slices = CukeSalt = Squeeze = CarrotCuts = OnionCuts = Mayo = Pepper = Stirs = Scoops = 0;
            BoilMin = CukeMin = BlanchMin = Warm = ChillMin = 0;
            InPot = Drained = VegIn = false;
            Changed?.Invoke();
        }

        /// <summary>The result card's one line: the few amounts that make this dish. It has to fit the card (the sim measures it).</summary>
        public string Summary() =>
            $"삶기 {BoilMin:0.#}분 · 으깨기 {MashTaps}번 · 마요 {Mayo}큰술 · 냉장 {ChillMin:0}분";
    }

    internal static class PotatoSalad
    {
        public static PotatoKitchen.CustomCourse Course(Recipe recipe)
        {
            var s = new PsState();
            var course = new PotatoKitchen.CustomCourse
            {
                Dish = "감자 샐러드",
                Stage = recipe.Id,
                FinishLabel = "완성된 감자 샐러드 보기",
                GoodLine = "포슬포슬한 감자에 작은 덩어리가 씹히고, 오이는 아삭, 마요는 고소하게. 이게 식당 감자 샐러드지.",
                BadLine = "음… 질척하거나 설익었어. 12~15분 삶고, 뜨거울 때 으깨고, 미지근해지면 마요!",
            };
            s.Changed = () => course.Measure = s.Summary();
            course.Reset = s.Reset;
            course.DrawResult = (art, k) =>
            {
                PsGame.Served(art, s, 160, 104, 1);
                k.Parts.Draw(art);
            };
            course.Steps = new[]
            {
                new PotatoKitchen.StepDef
                {
                    Name = "껍질 벗긴 감자 깍둑썰기", Time = 50, Demo = PotatoKitchen.Demo.Tap,
                    Make = k => new PsCutGame(k, s),
                    Desc = "껍질을 벗긴 감자 2개(300g)를 깍둑썰어요. 한 번 누를 때마다 한 번 썰고, 감자 하나에 세로 3번 · 가로 3번이면 고른 깍둑이 돼요. 써는 횟수는 원문에 없어 정했어요.",
                    Hint = "감자마다 세로 3 · 가로 3번", Clue = "원문 1 · 껍질을 벗긴 감자를 깍둑 썰어"
                },
                new PotatoKitchen.StepDef
                {
                    Name = "끓는 물에 12~15분 삶아 건지기", Time = 50, Stove = true, Demo = PotatoKitchen.Demo.Tap,
                    Make = k => new PsBoilGame(k, s),
                    Desc = "끓는 물에 감자를 넣고(누르기) 12~15분 삶아요. 모서리가 둥글어지고 노랗게 익으면 눌러서 체에 건져 물기를 빼요. 덜 삶으면 으깨지지 않고, 오래 삶으면 물을 먹어 질척해져요.",
                    Hint = "넣기 → 12~15분에 건지기", Clue = "원문 1 · 끓는 물에 12~15분 삶아 물기를 뺀다"
                },
                new PotatoKitchen.StepDef
                {
                    Name = "뜨거울 때 식초 · 소금, 으깨기", Time = 50, Demo = PotatoKitchen.Demo.Tap,
                    Make = k => new PsMashGame(k, s),
                    Desc = "김이 나는 감자에 식초 1작은술, 소금 2꼬집을 넣고 포크로 꾹꾹 눌러 으깨요. 곱게 갈지 말고 작은 덩어리가 남을 때(6~9번) 멈춰요. 소금 '약간'과 으깨는 횟수는 원문에 없어 정했어요.",
                    Hint = "식초 1 → 소금 2 → 6~9번 으깨기", Clue = "원문 2 · 뜨거울 때 식초와 소금 약간을 넣어 포크로 으깬다"
                },
                new PotatoKitchen.StepDef
                {
                    Name = "오이 얇게 썰어 5분 절이고 짜기", Time = 55, Demo = PotatoKitchen.Demo.Tap,
                    Make = k => new PsCukeGame(k, s),
                    Desc = "오이 1/3개를 얇게 14장으로 썰고, 소금 한 꼬집을 뿌려 5분 절여요. 물이 배어 나오고 숨이 죽으면 눌러서 물기를 2~3번 꼭 짜요.",
                    Hint = "14장 썰기 → 소금 1꼬집 → 5분에 누르기 → 2~3번 짜기", Clue = "원문 3 · 오이는 얇게 썰어 소금 한 꼬집으로 5분 절여 물기를 짠다"
                },
                new PotatoKitchen.StepDef
                {
                    Name = "당근 2분 데치고 양파 썰기", Time = 55, Stove = true, Demo = PotatoKitchen.Demo.Tap,
                    Make = k => new PsVegGame(k, s),
                    Desc = "당근 1/4개를 작게 썰면(6~8번) 끓는 물에 들어가요. 2분쯤 데쳐 눌러서 건지고, 양파 1/8개를 잘게 다져요(8~12번). 써는 횟수는 원문에 없어 정했어요.",
                    Hint = "당근 6~8번 → 2분에 건지기 → 양파 8~12번", Clue = "원문 3 · 당근은 작게 썰어 2분 데치고 양파는 잘게 썬다"
                },
                new PotatoKitchen.StepDef
                {
                    Name = "식으면 채소 · 마요 · 후추 섞기", Time = 60, Demo = PotatoKitchen.Demo.Tap,
                    Make = k => new PsMixGame(k, s),
                    Desc = "감자가 미지근해질 때까지 기다렸다가 눌러요. 뜨거울 때 마요네즈를 넣으면 기름이 분리돼요. 채소를 넣고 마요네즈 3큰술, 후추 2~3번을 넣어 5~8번 섞어요.",
                    Hint = "미지근하면 누르기 → 채소 → 마요 3 → 후추 2~3 → 5~8번 섞기", Clue = "원문 4 · 감자가 미지근해지면 채소와 마요네즈 · 후추를 넣고 섞어"
                },
                new PotatoKitchen.StepDef
                {
                    Name = "냉장고에서 식혀 스쿱으로 담기", Time = 50, Demo = PotatoKitchen.Demo.Tap,
                    Make = k => new PsChillGame(k, s),
                    Desc = "냉장고에 넣어 잠깐(10~20분) 식히고 눌러서 꺼내요. 작은 아이스크림 스쿱으로 동그랗게 두 번 떠서 접시에 담아요. '잠깐'의 시간은 원문에 없어 정했어요.",
                    Hint = "10~20분에 꺼내기 → 2스쿱", Clue = "원문 4 · 냉장고에서 잠깐 식힌다 · 촬영 포인트 · 작은 아이스크림 스쿱 모양"
                }
            };
            course.Measure = s.Summary();
            return course;
        }
    }

    // ====================================================================== art
    internal static class PsArt
    {
        private static readonly Color32 Out = KitchenArt.Out;

        public static Color32 Potato(float cooked, float over) =>
            Mix(Mix(MashArt.PotatoRaw, MashArt.PotatoCooked, cooked), Hex("#f8ecc0"), over * .5f);

        /// <summary>One potato cut into dice, still in its rough oval, back row first.</summary>
        public static void Cluster(PixelCanvas a, float cx, float cy, int cuts, int seed, Color32 c, float soft, float spread = 1)
        {
            int cols = 1 + Mathf.Min(cuts, 3) + Mathf.Max(0, cuts - 5) / 2, rows = 1 + Mathf.Clamp(cuts - 3, 0, 3) + Mathf.Max(0, cuts - 6) / 2;
            float s = Mathf.Clamp(36f / cols, 4, 12);
            for (int r = 0; r < rows; r++)
            for (int q = 0; q < cols; q++)
            {
                float u = (q + .5f) / cols - .5f, v = (r + .5f) / rows - .5f;
                if (cols > 2 && rows > 2 && (u * u + v * v) / .25f > 1.2f)
                    continue;
                float x = cx + (q - (cols - 1) / 2f) * s * 1.05f * spread + (Hash(q + seed, r) - .5f) * 2;
                float y = cy + (r - (rows - 1) / 2f) * s * .7f * spread + (Hash(r, q + seed) - .5f) * 1.5f;
                MashArt.Dice(a, x, y, s, c, q * 7 + r + seed, soft);
            }
        }

        /// <summary>A loose heap of dice (in a pot, a colander), back to front.</summary>
        public static void DiceHeap(PixelCanvas a, float cx, float cy, float rx, float ry, int n, float s, Color32 c, float soft, int seed, float bob = 0, float time = 0)
        {
            var order = new List<int>();
            for (int i = 0; i < n; i++)
                order.Add(i);
            Vector2 Spot(int i)
            {
                float ang = i * 2.39996f + seed, d = Mathf.Sqrt((i + .5f) / n);
                return new Vector2(cx + Mathf.Cos(ang) * d * rx, cy + Mathf.Sin(ang) * d * ry - (1 - d) * ry * .6f);
            }

            order.Sort((p, q) => Spot(p).y.CompareTo(Spot(q).y));
            foreach (int i in order)
            {
                Vector2 p = Spot(i);
                if (bob > 0)
                    p.y += Mathf.Sin(time * 3 + i * 1.3f) * bob;
                MashArt.Dice(a, p.x, p.y, s * (.9f + Hash(i, seed) * .2f), c, i + seed, soft);
            }
        }

        private static Vector2 Sunflower(int i, int n, float cx, float cy, float rx, float ry, int seed)
        {
            float ang = i * 2.39996f + seed * 1.7f, d = Mathf.Sqrt((i + .5f) / n) * (.9f + Hash(i, seed) * .15f);
            return new Vector2(cx + Mathf.Cos(ang) * d * rx, cy + Mathf.Sin(ang) * d * ry);
        }

        /// <summary>A crescent of cucumber round, as it shows mixed into the salad.</summary>
        private static void CukeBit(PixelCanvas a, int x, int y, int seed)
        {
            a.FillRect(x - 1, y, 4, 2, Out, .5f);
            a.FillRect(x, y, 3, 1, MashArt.CukeSkin);
            a.FillRect(x, y + 1, 3, 1, Hex("#b8dc98"));
            if (Hash(seed, 3) < .5f)
                a.FillRect(x + 1, y + 1, 1, 1, Hex("#e8f4d4"));
        }

        private static void CarrotBit(PixelCanvas a, int x, int y)
        {
            a.FillRect(x, y + 1, 2, 1, Shade(MashArt.CarrotC, .45f));
            a.FillRect(x, y, 2, 1, Shade(MashArt.CarrotC, .8f));
        }

        private static void OnionBit(PixelCanvas a, int x, int y)
        {
            a.FillRect(x, y, 2, 1, Hex("#fbf8ec"));
            a.FillRect(x, y + 1, 1, 1, Hex("#d8d0b8"));
        }

        private static Color32 Shade(Color32 c, float l) => DongpoArt.Shade(c, l, 0, 0);

        /// <summary>
        /// The salad in its bowl: the crushed potato, then the vegetables, mayonnaise and pepper, which sit in their
        /// own piles until stirred through (<paramref name="mixed"/> 0-1).
        /// </summary>
        public static void Salad(PixelCanvas a, float cx, float cy, float rx, float ry, PsState s, float mixed, bool veg, int mayo, int pepper)
        {
            MashArt.Mash(a, cx, cy, rx, ry, s.Paste, s.Lump, s.Mash + mixed * .25f * Mathf.Clamp01(mayo / 3f), 30, 4, null, mayo > 0 ? .6f : 0);
            if (veg)
            {
                // Piles: cucumber to the left, carrot to the right, onion in the middle.
                for (int i = 0; i < 22; i++)
                {
                    Vector2 pile = Sunflower(i, 22, cx - rx * .45f, cy - ry * .25f, 9, 4, 1), to = Sunflower(i, 22, cx, cy, rx * .82f, ry * .72f, 11);
                    Vector2 p = Vector2.Lerp(pile, to, mixed);
                    if (mixed > .3f && Hash(i, 5) < mixed * .35f)
                        continue;
                    CukeBit(a, Mathf.RoundToInt(p.x), Mathf.RoundToInt(p.y), i);
                }

                for (int i = 0; i < 20; i++)
                {
                    Vector2 pile = Sunflower(i, 20, cx + rx * .42f, cy - ry * .2f, 7, 3, 2), to = Sunflower(i, 20, cx, cy, rx * .82f, ry * .72f, 23);
                    Vector2 p = Vector2.Lerp(pile, to, mixed);
                    if (mixed > .3f && Hash(i, 7) < mixed * .3f)
                        continue;
                    CarrotBit(a, Mathf.RoundToInt(p.x), Mathf.RoundToInt(p.y));
                }

                for (int i = 0; i < 18; i++)
                {
                    Vector2 pile = Sunflower(i, 18, cx + rx * .02f, cy + ry * .25f, 7, 3, 3), to = Sunflower(i, 18, cx, cy, rx * .82f, ry * .72f, 37);
                    Vector2 p = Vector2.Lerp(pile, to, mixed);
                    if (mixed > .3f && Hash(i, 9) < mixed * .5f)
                        continue;
                    OnionBit(a, Mathf.RoundToInt(p.x), Mathf.RoundToInt(p.y));
                }
            }

            // Dollops of mayonnaise that melt in as it is stirred.
            for (int i = 0; i < mayo; i++)
            {
                float k = 1 - mixed;
                if (k <= .05f)
                    break;
                MashArt.Mayo(a, cx - 10 + i * 10 + (i % 2) * 2, cy - 3 + (i % 2) * 3, 1.3f * k);
            }

            for (int i = 0; i < pepper * 9; i++)
            {
                Vector2 from = new Vector2(cx - 4 + (Hash(i, 41) - .5f) * 14, cy - 2 + (Hash(43, i) - .5f) * 6);
                Vector2 p = Vector2.Lerp(from, Sunflower(i, pepper * 9, cx, cy, rx * .8f, ry * .7f, 51), mixed);
                a.FillRect(Mathf.Round(p.x), Mathf.Round(p.y), 1, 1, MashArt.PepperC);
            }
        }

        /// <summary>One scoop of salad standing on the plate: a round dome with the scoop's lip at its foot.</summary>
        public static void Scoop(PixelCanvas a, float cx, float cy, float r, PsState s, int seed)
        {
            float ry = r * 1.02f, baseY = cy + r * .66f;
            a.Ellipse(cx + 3, baseY + 1, r * 1.1f, r * .32f, Rgba(60, 40, 20, .3f));
            Color32 paste = Mix(s.Paste, MashArt.MayoC, .15f);
            for (int y = Mathf.FloorToInt(cy - ry - 2); y <= baseY + 1; y++)
            for (int x = Mathf.FloorToInt(cx - r - 2); x <= cx + r + 2; x++)
            {
                float u = (x + .5f - cx) / r, v = (y + .5f - cy) / ry;
                float rough = (Vn(x / 2.6f + seed, y / 2.2f) - .5f) * .3f;
                float e = u * u + v * v;
                bool inside = e <= 1 + rough && y + .5f <= baseY;
                if (!inside)
                {
                    float e2 = Sq((x + .5f - cx) / (r + 1)) + Sq((y + .5f - cy) / (ry + 1));
                    if (e2 <= 1 + rough && y + .5f <= baseY + 1)
                        a.Blend(x, y, Out, .85f);
                    continue;
                }

                // Lit from the upper left; little lumps of potato catch the light.
                // A ball lit from the upper left, crumbly lumps of potato catching the light, crevices between them.
                float lump = Vn(x / 2f + seed * 3, y / 1.7f), fine = Vn(x / 1.1f + seed, y);
                float light = .9f - v * .38f - u * .2f + (lump - .5f) * .4f + (fine - .5f) * .12f - e * .1f - (v > .35f ? .1f : 0);
                if (lump < .28f)
                    light -= .12f;
                if (Sq(u + .38f) + Sq(v + .48f) < .06f)
                    light += .12f;
                // The scoop leaves a little ridge round the foot.
                if (y + .5f > baseY - 2)
                    light -= .16f;
                a.Blend(x, y, DongpoArt.Shade(lump > .7f ? s.Lump : paste, light, x, y));
            }

            // Vegetables and pepper showing on the surface.
            for (int i = 0; i < 34; i++)
            {
                Vector2 p = Sunflower(i, 34, cx, cy - ry * .05f, r * .8f, ry * .82f, seed);
                if (p.y > baseY - 2)
                    continue;
                int x = Mathf.RoundToInt(p.x), y = Mathf.RoundToInt(p.y);
                if (i % 3 == 0)
                    CukeBit(a, x, y, i + seed);
                else if (i % 3 == 1)
                    CarrotBit(a, x, y);
                else if (Hash(i, seed) < .6f)
                    OnionBit(a, x, y);
            }

            for (int i = 0; i < s.Pepper * 5; i++)
            {
                Vector2 p = Sunflower(i, s.Pepper * 5, cx, cy - ry * .2f, r * .85f, ry * .8f, seed + 9);
                if (p.y < baseY - 1)
                    a.FillRect(Mathf.Round(p.x), Mathf.Round(p.y), 1, 1, MashArt.PepperC);
            }
        }

        /// <summary>A small ice-cream scoop, its bowl at (<paramref name="x"/>, <paramref name="y"/>), the handle to the right.</summary>
        public static void ScoopTool(PixelCanvas a, float x, float y, PsState s, bool full)
        {
            for (int i = 0; i < 22; i++)
            {
                int hx = Mathf.RoundToInt(x + 6 + i), hy = Mathf.RoundToInt(y - 3 - i * .45f);
                a.FillRect(hx, hy - 2, 1, 5, Out);
                a.FillRect(hx, hy - 1, 1, 3, i < 4 ? KitchenArt.Steel[4] : Hex(i % 5 == 0 ? "#3a3a44" : "#4a4a56"));
            }

            a.Ellipse(x, y, 8, 6, Out);
            a.Ellipse(x, y, 7, 5, KitchenArt.Steel[3]);
            a.Ellipse(x - 1, y - 1, 5, 3, KitchenArt.Steel[5]);
            if (full)
                Scoop(a, x, y - 3, 6, s, 5);
        }

        /// <summary>The three prepared vegetables waiting on a small plate.</summary>
        public static void VegPlate(PixelCanvas a, float cx, float cy, PsState s)
        {
            EggplantArt.Plate(a, cx, cy, 26, 11);
            for (int i = 0; i < 8; i++)
                MashArt.CukeSlice(a, cx - 10 + (i % 4) * 3, cy - 2 + (i / 4) * 2, 5, i, 1);
            for (int i = 0; i < 14; i++)
            {
                Vector2 p = Sunflower(i, 14, cx + 10, cy - 1, 6, 3, 4);
                CarrotBit(a, Mathf.RoundToInt(p.x), Mathf.RoundToInt(p.y));
            }

            for (int i = 0; i < 12; i++)
            {
                Vector2 p = Sunflower(i, 12, cx + 2, cy + 4, 6, 2, 6);
                OnionBit(a, Mathf.RoundToInt(p.x), Mathf.RoundToInt(p.y));
            }
        }
    }

    // ====================================================================== shared
    internal abstract class PsGame : LabGame
    {
        protected readonly PsState S;
        private static PixelSprite board, smallBoard;

        protected PsGame(KitchenContext k, PsState s) : base(k) => S = s;

        protected override void Commit() => S.Changed?.Invoke();

        protected static void Board(PixelCanvas a)
        {
            board ??= KitchenArt.CuttingBoard(200, 96);
            a.Blit(board, 50, 62);
        }

        protected static void SmallBoard(PixelCanvas a, float x, float y)
        {
            smallBoard ??= KitchenArt.CuttingBoard(148, 84);
            a.Blit(smallBoard, x, y);
        }

        protected static void Drops(KitchenContext k, float x, float y, float floor, int n)
        {
            for (int i = 0; i < n; i++)
                k.Parts.Emit(x + (R - .5f) * 16, y, (R - .5f) * 10, 10 + R * 20, Hex("#d8eef4"), .7f, 300, 1, floor + R * 4, true);
        }

        public static void Served(PixelCanvas a, PsState s, float cx, float cy, float scale)
        {
            EggplantArt.Plate(a, cx, cy, 70 * scale, 28 * scale);
            if (s.Scoops <= 0)
                return;
            if (s.Scoops == 1)
                PsArt.Scoop(a, cx, cy - 8 * scale, 20 * scale, s, 3);
            else
            {
                PsArt.Scoop(a, cx - 17 * scale, cy - 12 * scale, 20 * scale, s, 3);
                PsArt.Scoop(a, cx + 16 * scale, cy - 6 * scale, 20 * scale, s, 8);
                for (int i = 2; i < s.Scoops; i++)
                    PsArt.Scoop(a, cx + (i % 2 == 0 ? -4 : 6) * scale, cy - 2 * scale + i * 2, 14 * scale, s, 11 + i);
            }
        }
    }

    // ====================================================================== 1. 깍둑썰기
    internal sealed class PsCutGame : PsGame
    {
        private static readonly Vector2 At = new Vector2(120, 108), DoneAt = new Vector2(208, 100);
        private static readonly PixelSprite[] Potatoes = new PixelSprite[2];
        private readonly int[] cuts = new int[2];
        private int p;
        private float act, wait, slide = 1;

        public PsCutGame(KitchenContext k, PsState s) : base(k, s)
        {
            S.Reset();
        }

        private static PixelSprite Spr(int i) => Potatoes[i] ??= KitchenArt.PeeledPotato(i == 0 ? 62 : 58, i == 0 ? 42 : 40, i == 0 ? 3.1f : 7.7f);

        public override void Update(float dt, bool active)
        {
            idle += dt;
            act = Mathf.Max(0, act - dt);
            wait = Mathf.Max(0, wait - dt);
            slide = Mathf.Min(1, slide + dt * 2.4f);
            if (Done || !active || wait > 0)
                return;
            if (!Settled(cuts[p], 5.9f))
                return;
            if (p == 0)
            {
                p = 1;
                wait = .45f;
                slide = 0;
                K.Play(Sfx.Plop);
            }
            else
                End();
        }

        public override void Down(Vector2 pt) => Submit();

        public override void Submit()
        {
            if (Done || wait > 0 || act > .1f || cuts[p] >= 10)
                return;
            idle = 0;
            act = .3f;
            cuts[p]++;
            S.Cuts1 = cuts[0];
            S.Cuts2 = cuts[1];
            K.Play(Sfx.Stamp);
            Commit();
        }

        private void End()
        {
            int a = Band(cuts[0], 5.9f, 6.1f, 4.9f, 8.1f, 70, 40), b = Band(cuts[1], 5.9f, 6.1f, 4.9f, 8.1f, 70, 40);
            int score = (a + b) / 2;
            int lo = Mathf.Min(cuts[0], cuts[1]);
            string note = score >= 90 ? "감자 2개를 세로 3번 · 가로 3번씩, 고른 깍둑으로 썰었어요"
                : lo < 6 ? "조각이 커서 가운데까지 익는 데 오래 걸려요" : "너무 잘게 썰어 삶으면 부서져요";
            Grade(score, note);
        }

        public override (int, string) Timeout()
        {
            Commit();
            return ((cuts[0] + cuts[1]) * 4, "감자마다 세로 3 · 가로 3번");
        }

        public override void Skip()
        {
            S.Cuts1 = S.Cuts2 = 6;
        }

        public override string Measure() => $"감자 {p + 1}/2 · {cuts[p]}번 썰기";

        public override void Gauges(List<Gauge> list) =>
            list.Add(Zone($"감자 {p + 1} 깍둑썰기", cuts[p], 10, 5.9f, 6.1f, $"{cuts[p]}번", "세로 3 · 가로 3"));

        /// <summary>A peeled potato with the cuts made so far scored across it.</summary>
        private static void CutPotato(PixelCanvas a, PixelSprite spr, float cx, float cy, int n)
        {
            int x0 = Mathf.RoundToInt(cx - spr.W / 2f), y0 = Mathf.RoundToInt(cy - spr.H / 2f);
            a.Blit(spr, x0, y0);
            for (int c = 0; c < Mathf.Min(n, 6); c++)
            {
                bool vert = c < 3;
                int k = c % 3 + 1;
                if (vert)
                {
                    int x = spr.W * k / 4;
                    for (int y = 1; y < spr.H - 1; y++)
                        if (spr.Px[y * spr.W + x].a > 0 && spr.Px[y * spr.W + x - 1].a > 0 && spr.Px[y * spr.W + x + 1].a > 0)
                        {
                            a.Blend(x0 + x, y0 + y, Hex("#a8925a"), .8f);
                            a.Blend(x0 + x + 1, y0 + y, Hex("#fff8dc"), .4f);
                        }
                }
                else
                {
                    int y = spr.H * k / 4;
                    for (int x = 1; x < spr.W - 1; x++)
                        if (spr.Px[y * spr.W + x].a > 0 && spr.Px[(y - 1) * spr.W + x].a > 0 && spr.Px[(y + 1) * spr.W + x].a > 0)
                        {
                            a.Blend(x0 + x, y0 + y, Hex("#a8925a"), .8f);
                            a.Blend(x0 + x, y0 + y + 1, Hex("#fff8dc"), .4f);
                        }
                }
            }
        }

        public override void Art(PixelCanvas a)
        {
            Board(a);
            Color32 raw = MashArt.PotatoRaw;
            if (p == 1)
                PsArt.Cluster(a, Mathf.Lerp(At.x, DoneAt.x, slide), Mathf.Lerp(At.y, DoneAt.y, slide), cuts[0], 1, raw, 0, 1 + slide * .08f);
            int i = p;
            float drop = p == 1 ? (1 - slide) * -40 : 0;
            if (cuts[i] >= 6)
                PsArt.Cluster(a, At.x, At.y + drop, cuts[i], i * 5 + 1, raw, 0, 1.06f);
            else
                CutPotato(a, Spr(i), At.x, At.y + drop, cuts[i]);
        }

        public override void ArtTop(PixelCanvas a)
        {
            if (Done || wait > 0 || cuts[p] >= 10)
                return;
            PixelSprite spr = Spr(p);
            float t = act > 0 ? 1 - act / .3f : 0, dip = Mathf.Sin(t * Mathf.PI) * 6;
            int c = Mathf.Max(0, cuts[p] - (act > 0 ? 1 : 0));
            float x0 = At.x - spr.W / 2f, y0 = At.y - spr.H / 2f;
            if (c < 3)
                Knife(a, x0 + spr.W * (c + 1) / 4f, At.y + 8 + dip);
            else if (c < 6)
                Knife(a, At.x + 6, y0 + spr.H * (c - 2) / 4f + dip);
            else
                Knife(a, At.x + (c % 2 == 0 ? -8 : 8), At.y + 6 + dip);
        }
    }

    // ====================================================================== 2. 끓는 물에 12~15분
    internal sealed class PsBoilGame : PsGame
    {
        private enum Phase { Drop, Boil, Drain }
        private static readonly Vector2 PotC = new Vector2(128, 92), PlateAt = new Vector2(266, 140), ColAt = new Vector2(266, 98), ClockAt = new Vector2(40, 78);
        private const float Rx = 46, Ry = 16, Depth = 26;
        private Phase phase;
        private float fly, minutes, lift, after;

        public PsBoilGame(KitchenContext k, PsState s) : base(k, s)
        {
            S.BoilMin = 0;
            S.InPot = S.Drained = false;
        }

        private float SurfaceY => PotC.y + 1 + .2f * Depth * .45f;

        public override void Update(float dt, bool active)
        {
            idle += dt;
            if (fly > 0)
            {
                fly = Mathf.Min(1, fly + dt * 2);
                if (fly >= 1)
                {
                    fly = 0;
                    phase = Phase.Boil;
                    S.InPot = true;
                    K.Play(Sfx.Plop);
                    Drops(K, PotC.x, SurfaceY - 6, SurfaceY, 14);
                    Commit();
                }

                return;
            }

            if (lift > 0)
            {
                lift = Mathf.Min(1, lift + dt * .9f);
                if (lift >= 1 && !S.Drained)
                {
                    S.Drained = true;
                    K.Play(Sfx.Pour);
                    Commit();
                }

                if (lift >= 1)
                {
                    after += dt;
                    if (after > .7f)
                        End();
                }

                return;
            }

            if (Done || !active || phase != Phase.Boil)
                return;
            minutes = Mathf.Min(22, minutes + dt * 1.5f);
            S.BoilMin = minutes;
            Commit();
            if (minutes >= 22)
                Submit();
        }

        public override void Down(Vector2 p) => Submit();

        public override void Submit()
        {
            if (Done || fly > 0 || lift > 0)
                return;
            idle = 0;
            if (phase == Phase.Drop)
            {
                fly = .01f;
                K.Play(Sfx.Tap);
            }
            else if (phase == Phase.Boil)
            {
                phase = Phase.Drain;
                lift = .01f;
                K.Play(Sfx.Tick);
            }
        }

        private void End()
        {
            int score = Band(minutes, 12, 15, 10.5f, 16.5f, 65, 35);
            string note = score >= 90 ? $"{minutes:0.#}분 삶아 가운데까지 포슬하게 익혔어요"
                : minutes < 12 ? "가운데가 설익어 포크가 잘 안 들어가요" : "너무 삶아 감자가 물을 먹고 부서졌어요";
            Grade(score, note);
        }

        public override (int, string) Timeout()
        {
            S.InPot = S.Drained = true;
            S.BoilMin = Mathf.Max(minutes, 8);
            Commit();
            return (phase == Phase.Boil ? 30 : 5, "넣기 → 12~15분에 건지기");
        }

        public override void Skip()
        {
            S.InPot = S.Drained = true;
            S.BoilMin = 13.5f;
        }

        public override string Measure() => phase == Phase.Drop ? "끓는 물 준비됨" : $"{minutes:0.#}분 삶는 중";

        public override void Gauges(List<Gauge> list)
        {
            switch (phase)
            {
                case Phase.Drop:
                    list.Add(Plain("감자 넣기", fly, fly > 0 ? "넣는 중" : "끓는 물에 넣기"));
                    break;
                case Phase.Boil:
                    list.Add(Zone("끓는 물에 삶기", minutes, 22, 12, 15,
                        $"{minutes:0.#}분 · " + (minutes > 15 ? "부서져요" : minutes >= 12 ? "포슬포슬!" : minutes > 7 ? "겉만 익었어요" : "단단해요"), "12~15분"));
                    break;
                default:
                    list.Add(Plain("체에 밭쳐 물기 빼기", lift, lift >= 1 ? "물기 빠지는 중" : "건지는 중"));
                    break;
            }
        }

        public override Callout? Shout => phase == Phase.Boil && minutes >= 12 && minutes <= 15 ? new Callout("건지기!", "#a8dcb0") : (Callout?)null;

        private Color32 Dice => PsArt.Potato(Mathf.Clamp01(minutes / 13.5f), Mathf.Clamp01((minutes - 15) / 5));

        public override void Art(PixelCanvas a)
        {
            PuddingArt.Burner(a, PotC.x, PotC.y + 12, Rx - 8, Ry - 4, true, K.Time);
            float cloud = Mathf.Clamp01(minutes / 14) * .3f + Mathf.Clamp01((minutes - 15) / 5) * .45f;
            Color32 water = Mix(Hex("#cfe0e4"), Hex("#ece4c4"), cloud);
            PuddingArt.Saucepan(a, PotC.x, PotC.y, Rx, Ry, Depth, water, .8f, .85f, K.Time);
            if (S.InPot && lift <= 0)
            {
                float soft = minutes > 8 ? 1 : 0, size = 8 - Mathf.Clamp01((minutes - 15) / 5) * 2.5f;
                PsArt.DiceHeap(a, PotC.x - 2, SurfaceY + 3, 30, 7, 22, size, Dice, soft, 3, 1, K.Time);
                // A film of water over the lower half of the pieces.
                a.Ellipse(PotC.x - 2, SurfaceY + 7, 32, 4, WithAlpha(water, .45f));
            }

            JokbalTacoArt.Steam(a, PotC.x - 16, PotC.y - 20, 50, .85f, K.Time);
            MashArt.Colander(a, ColAt.x, ColAt.y, 28, 10, 16, c =>
            {
                if (lift >= 1)
                {
                    PsArt.DiceHeap(c, ColAt.x, ColAt.y + 3, 18, 5, 22, 7, Dice, 1, 3);
                    JokbalTacoArt.Steam(c, ColAt.x - 16, ColAt.y - 18, 34, .9f, K.Time);
                }
            });
            if (phase == Phase.Drop)
                EggplantArt.Plate(a, PlateAt.x, PlateAt.y, 34, 13);
            if (phase == Phase.Drop && fly <= 0)
            {
                PsArt.Cluster(a, PlateAt.x - 10, PlateAt.y - 2, S.Cuts1, 1, MashArt.PotatoRaw, 0, .7f);
                PsArt.Cluster(a, PlateAt.x + 12, PlateAt.y, S.Cuts2, 6, MashArt.PotatoRaw, 0, .7f);
            }

            if (phase != Phase.Drop)
                TacoGame.Clock(a, ClockAt.x, ClockAt.y, minutes);
        }

        public override void ArtTop(PixelCanvas a)
        {
            if (Done)
                return;
            if (fly > 0)
            {
                Vector2 p = Vector2.Lerp(PlateAt, new Vector2(PotC.x, SurfaceY), fly) + new Vector2(0, -Mathf.Sin(fly * Mathf.PI) * 34);
                PsArt.Cluster(a, p.x - 8, p.y, S.Cuts1, 1, MashArt.PotatoRaw, 0, .7f + fly * .3f);
                PsArt.Cluster(a, p.x + 10, p.y + 2, S.Cuts2, 6, MashArt.PotatoRaw, 0, .7f + fly * .3f);
                return;
            }

            if (lift > 0 && lift < 1)
            {
                // Lifted out with a big strainer ladle and tipped into the colander.
                Vector2 p = Vector2.Lerp(new Vector2(PotC.x, SurfaceY - 4), ColAt + new Vector2(0, -6), lift) + new Vector2(0, -Mathf.Sin(lift * Mathf.PI) * 30);
                PsArt.DiceHeap(a, p.x, p.y, 16, 5, 22, 7, Dice, 1, 3);
                if (R < .5f)
                    Drops(K, p.x, p.y + 6, p.y + 40, 2);
                return;
            }

            if (phase == Phase.Drop)
                Arrow(a, PlateAt.x, PlateAt.y - 18);
            else if (phase == Phase.Boil && minutes >= 12)
                Arrow(a, PotC.x, PotC.y - 26);
        }
    }

    // ====================================================================== 3. 식초 · 소금, 포크로 으깨기
    internal sealed class PsMashGame : PsGame
    {
        private enum Phase { Vinegar, Salt, Mash }
        private static readonly Vector2 BowlC = new Vector2(136, 104), CupAt = new Vector2(262, 84), SaltAt = new Vector2(266, 136);
        private Phase phase;
        private int vinegar, salt, taps;
        private float act, wait;

        public PsMashGame(KitchenContext k, PsState s) : base(k, s)
        {
            S.Vinegar = S.Salt = S.MashTaps = 0;
        }

        public override void Update(float dt, bool active)
        {
            idle += dt;
            act = Mathf.Max(0, act - dt);
            wait = Mathf.Max(0, wait - dt);
            if (Done || !active || wait > 0)
                return;
            switch (phase)
            {
                case Phase.Vinegar:
                    if (Settled(vinegar, .9f))
                    {
                        phase = Phase.Salt;
                        wait = .45f;
                    }

                    break;
                case Phase.Salt:
                    if (Settled(salt, 1.9f))
                    {
                        phase = Phase.Mash;
                        wait = .45f;
                    }

                    break;
                default:
                    if (Settled(taps, 5.9f))
                        End();
                    break;
            }
        }

        public override void Down(Vector2 p) => Submit();

        public override void Submit()
        {
            if (Done || wait > 0 || act > .1f)
                return;
            idle = 0;
            switch (phase)
            {
                case Phase.Vinegar:
                    if (vinegar >= 3)
                        return;
                    vinegar++;
                    S.Vinegar = vinegar;
                    act = .45f;
                    K.Play(Sfx.Drip);
                    break;
                case Phase.Salt:
                    if (salt >= 5)
                        return;
                    salt++;
                    S.Salt = salt;
                    act = .35f;
                    K.Play(Sfx.Salt);
                    Toss(new Vector2(BowlC.x + 12, BowlC.y - 30), BowlC + new Vector2(0, 2), Hex("#ffffff"), 10, 36);
                    break;
                default:
                    if (taps >= 14)
                        return;
                    taps++;
                    S.MashTaps = taps;
                    act = .32f;
                    K.Play(Sfx.Stamp);
                    break;
            }

            Commit();
        }

        private void End()
        {
            int v = Band(vinegar, .9f, 1.1f, .9f, 2.1f, 60, 30), s = Band(salt, 1.9f, 2.1f, .9f, 3.1f, 70, 40), m = Band(taps, 6, 9, 4, 11, 65, 35);
            int score = (v + s + m * 2) / 4;
            string note = score >= 90 ? $"뜨거울 때 식초 · 소금을 넣고 {taps}번, 작은 덩어리가 남게 으깼어요"
                : m < 100 ? taps < 6 ? "깍둑 모양이 그대로 남았어요" : "너무 으깨서 풀처럼 됐어요"
                : v < 100 ? vinegar < 1 ? "식초가 빠져 맛이 밋밋해요" : "식초가 많아 시큼해요" : salt < 2 ? "간이 약해요" : "소금이 많아 짜요";
            Grade(score, note);
        }

        public override (int, string) Timeout()
        {
            Commit();
            return (phase == Phase.Mash ? 20 + taps * 5 : 10, "식초 1 → 소금 2 → 6~9번 으깨기");
        }

        public override void Skip()
        {
            S.Vinegar = 1;
            S.Salt = 2;
            S.MashTaps = 7;
        }

        public override string Measure() => $"식초 {vinegar}작은술 · 소금 {salt}꼬집 · {taps}번 으깸";

        public override void Gauges(List<Gauge> list)
        {
            switch (phase)
            {
                case Phase.Vinegar:
                    list.Add(Zone("식초", vinegar, 3, .9f, 1.1f, $"{vinegar}작은술", "1작은술"));
                    break;
                case Phase.Salt:
                    list.Add(Zone("소금 약간", salt, 5, 1.9f, 2.1f, $"{salt}꼬집", "2꼬집"));
                    break;
                default:
                    list.Add(Zone("포크로 으깨기", taps, 14, 6, 9,
                        taps > 9 ? "곱게 풀처럼" : taps >= 6 ? "작은 덩어리!" : taps > 2 ? "덩어리가 커요" : "깍둑 그대로", "작은 덩어리 남게"));
                    break;
            }
        }

        public override Callout? Shout => phase == Phase.Mash && taps >= 6 && taps <= 9 && idle < 1 ? new Callout("그만!", "#a8dcb0") : (Callout?)null;

        public override void Art(PixelCanvas a)
        {
            SteelBowl(a, BowlC.x, BowlC.y, 58, 19, 24, c =>
            {
                MashArt.Mash(c, BowlC.x, BowlC.y + 3, 46, 12, Hex("#ecd288"), S.Lump, taps / 7.5f, 30, 4, null, vinegar > 0 ? .8f : 0);
                // The vinegar wets the hot pieces: a few bright glints.
                if (vinegar > 0)
                    for (int i = 0; i < 14; i++)
                        c.FillRect(Mathf.Round(BowlC.x - 34 + Hash(i, 3) * 68), Mathf.Round(BowlC.y - 4 + Hash(5, i) * 12), 1, 1, Hex("#fffbe8"), .8f);
            });
            JokbalTacoArt.Steam(a, BowlC.x - 34, BowlC.y - 26, 68, .9f, K.Time);
            a.Blit(EggplantArt.Cup(vinegar > 0 ? .25f : .6f, false), CupAt.x - 8, CupAt.y - 10);
            JokbalArt.SaltDish(a, SaltAt.x, SaltAt.y, salt < 4);
        }

        public override void ArtTop(PixelCanvas a)
        {
            if (Done || wait > 0)
                return;
            float t = phase == Phase.Vinegar ? (act > 0 ? 1 - act / .45f : 0) : phase == Phase.Salt ? (act > 0 ? 1 - act / .35f : 0) : act > 0 ? 1 - act / .32f : 0;
            switch (phase)
            {
                case Phase.Vinegar:
                    if (act > 0)
                    {
                        Vector2 p = Vector2.Lerp(CupAt, BowlC + new Vector2(4, -16), t) + new Vector2(0, -Mathf.Sin(t * Mathf.PI) * 16);
                        DongpoArt.Spoon(a, p.x, p.y, MashArt.VinegarC, t > .8f ? 1 : 0);
                    }
                    else
                        Arrow(a, CupAt.x, CupAt.y - 14);

                    break;
                case Phase.Salt:
                    if (act > 0)
                        a.Blit(HandDown, BowlC.x + 6, BowlC.y - 46 + t * 4);
                    else
                        Arrow(a, SaltAt.x, SaltAt.y - 12);
                    break;
                default:
                    if (taps >= 14)
                        return;
                    float ang = taps * 2.3f + 1;
                    float x = BowlC.x + Mathf.Cos(ang) * 26, y = BowlC.y + 2 + Mathf.Sin(ang) * 6;
                    MashArt.Fork(a, x, y - 8 + Mathf.Sin(t * Mathf.PI) * 7);
                    break;
            }
        }
    }

    // ====================================================================== 4. 오이 썰어 절이고 짜기
    internal sealed class PsCukeGame : PsGame
    {
        private enum Phase { Slice, Salt, Wait, Squeeze }
        private const int Total = 14;
        private static readonly Vector2 SaltAt = new Vector2(284, 132), PileAt = new Vector2(190, 104), ClockAt = new Vector2(284, 76);
        private Phase phase;
        private int slices, salt, squeeze;
        private float act, wait, minutes, gather;

        public PsCukeGame(KitchenContext k, PsState s) : base(k, s)
        {
            S.Slices = S.CukeSalt = S.Squeeze = 0;
            S.CukeMin = 0;
        }

        public override void Update(float dt, bool active)
        {
            idle += dt;
            act = Mathf.Max(0, act - dt);
            wait = Mathf.Max(0, wait - dt);
            if (phase == Phase.Squeeze)
                gather = Mathf.Min(1, gather + dt * 2.2f);
            if (Done || !active || wait > 0)
                return;
            switch (phase)
            {
                case Phase.Slice:
                    if (Settled(slices, Total - .1f))
                    {
                        phase = Phase.Salt;
                        wait = .45f;
                    }

                    break;
                case Phase.Salt:
                    if (Settled(salt, .9f))
                        phase = Phase.Wait;
                    break;
                case Phase.Wait:
                    minutes = Mathf.Min(9, minutes + dt * .6f);
                    S.CukeMin = minutes;
                    Commit();
                    if (minutes >= 9)
                        Submit();
                    break;
                default:
                    if (Settled(squeeze, 1.9f))
                        End();
                    break;
            }
        }

        public override void Down(Vector2 p) => Submit();

        public override void Submit()
        {
            if (Done || wait > 0 || act > .1f)
                return;
            idle = 0;
            switch (phase)
            {
                case Phase.Slice:
                    if (slices >= Total)
                        return;
                    slices++;
                    S.Slices = slices;
                    act = .26f;
                    K.Play(Sfx.Stamp);
                    break;
                case Phase.Salt:
                    if (salt >= 3)
                        return;
                    salt++;
                    S.CukeSalt = salt;
                    act = .35f;
                    K.Play(Sfx.Salt);
                    Toss(new Vector2(196, 64), new Vector2(196, 98), Hex("#ffffff"), 9, 50);
                    break;
                case Phase.Wait:
                    phase = Phase.Squeeze;
                    wait = .5f;
                    K.Play(Sfx.Tick);
                    break;
                default:
                    if (squeeze >= 6)
                        return;
                    squeeze++;
                    S.Squeeze = squeeze;
                    act = .45f;
                    K.Play(Sfx.Drip);
                    Drops(K, PileAt.x, PileAt.y + 4, PileAt.y + 16, Mathf.Max(2, 12 - squeeze * 3));
                    break;
            }

            Commit();
        }

        private void End()
        {
            int sl = Band(slices, Total - .1f, Total + .1f, 11, Total, 70, 40), sa = Band(salt, .9f, 1.1f, .9f, 2.1f, 60, 30),
                w = Band(minutes, 4.5f, 6, 3.5f, 7.5f, 65, 35), q = Band(squeeze, 2, 3, 1, 4, 65, 35);
            int score = (sl + sa + w * 2 + q * 2) / 6;
            string note = score >= 90 ? $"얇게 썬 오이를 소금 한 꼬집으로 {minutes:0.#}분 절여 물기를 꼭 짰어요"
                : w < 100 ? minutes < 4.5f ? "덜 절여 물이 덜 빠졌어요. 샐러드가 질척해져요" : "오래 절여 짜고 흐물해요"
                : q < 100 ? squeeze < 2 ? "물기가 남아 샐러드가 묽어져요" : "너무 세게 짜서 오이가 뭉개졌어요"
                : sa < 100 ? salt < 1 ? "소금이 없어 물이 안 나와요" : "소금이 많아 짜요" : "오이가 남았어요";
            Grade(score, note);
        }

        public override (int, string) Timeout()
        {
            S.CukeMin = Mathf.Max(minutes, 2);
            Commit();
            return ((int)phase * 15, "14장 → 소금 1꼬집 → 5분 → 2~3번 짜기");
        }

        public override void Skip()
        {
            S.Slices = Total;
            S.CukeSalt = 1;
            S.CukeMin = 5;
            S.Squeeze = 2;
        }

        public override string Measure() => phase == Phase.Wait || phase == Phase.Squeeze ? $"절이기 {minutes:0.#}분 · 짜기 {squeeze}번" : $"오이 {slices}/{Total}장";

        public override void Gauges(List<Gauge> list)
        {
            switch (phase)
            {
                case Phase.Slice:
                    list.Add(Zone("오이 얇게 썰기", slices, Total + 2, Total - .1f, Total + .1f, $"{slices}장", $"{Total}장"));
                    break;
                case Phase.Salt:
                    list.Add(Zone("소금", salt, 3, .9f, 1.1f, $"{salt}꼬집", "1꼬집"));
                    break;
                case Phase.Wait:
                    list.Add(Zone("소금에 절이기", minutes, 9, 4.5f, 6,
                        $"{minutes:0.#}분 · " + (minutes > 6 ? "흐물흐물" : minutes >= 4.5f ? "물이 나왔어요!" : minutes > 2 ? "땀이 맺혀요" : "빳빳해요"), "5분"));
                    break;
                default:
                    list.Add(Zone("물기 꼭 짜기", squeeze, 6, 2, 3, $"{squeeze}번", "2~3번"));
                    break;
            }
        }

        public override Callout? Shout => phase == Phase.Wait && minutes >= 4.5f && minutes <= 6 ? new Callout("짜기!", "#a8dcb0") : (Callout?)null;

        private Vector2 SliceSpot(int i)
        {
            Vector2 fan = new Vector2(160 + (i % 7) * 11 + (i / 7) * 5, 90 + (i / 7) * 16 + (Hash(i, 3) - .5f) * 2);
            float ang = i * 2.39996f, d = Mathf.Sqrt((i + .5f) / Total);
            Vector2 pile = PileAt + new Vector2(Mathf.Cos(ang) * d * 13, Mathf.Sin(ang) * d * 6 - (1 - d) * 4);
            return Vector2.Lerp(fan, pile, gather);
        }

        public override void Art(PixelCanvas a)
        {
            Board(a);
            float wilt = Mathf.Clamp01(minutes / 5);
            if (slices < Total)
                MashArt.Cucumber(a, 66, 140, 100, 8, slices / (float)Total);
            if (phase == Phase.Squeeze)
            {
                // Squeezed in a fist: the pile pressed flatter each time, water on the board under it.
                float squash = Mathf.Min(1, squeeze / 3f);
                a.Ellipse(PileAt.x, PileAt.y + 10, 20 + squeeze * 2, 4, Hex("#b8d0d4", .5f));
                for (int i = 0; i < slices; i++)
                {
                    Vector2 p = SliceSpot(i);
                    p.y = PileAt.y + (p.y - PileAt.y) * (1 - squash * .35f);
                    MashArt.CukeSlice(a, p.x, p.y, 7, i, wilt + squash * .5f);
                }
            }
            else
                for (int i = 0; i < slices; i++)
                {
                    Vector2 p = SliceSpot(i);
                    if (act > 0 && i == slices - 1 && phase == Phase.Slice)
                        p.x -= (act / .26f) * 10;
                    MashArt.CukeSlice(a, p.x, p.y, 7, i, wilt);
                    // Beads of water drawn out by the salt.
                    if (salt > 0)
                        for (int b = 0; b < Mathf.RoundToInt(wilt * 3); b++)
                            a.FillRect(Mathf.Round(p.x - 4 + Hash(i, b) * 8), Mathf.Round(p.y - 2 + Hash(b + 5, i) * 4), 1, 1, Hex("#ffffff"));
                }

            JokbalArt.SaltDish(a, SaltAt.x, SaltAt.y, salt < 3);
            if (phase == Phase.Wait || phase == Phase.Squeeze)
                TacoGame.Clock(a, ClockAt.x, ClockAt.y, minutes);
        }

        public override void ArtTop(PixelCanvas a)
        {
            if (Done || wait > 0)
                return;
            switch (phase)
            {
                case Phase.Slice:
                    if (slices < Total)
                    {
                        float t = act > 0 ? 1 - act / .26f : 0;
                        float xe = 140 - 74 * Mathf.Max(0, slices - (act > 0 ? 1 : 0)) / (float)Total;
                        Knife(a, xe - 4, 100 + 8 + Mathf.Sin(t * Mathf.PI) * 5);
                    }

                    break;
                case Phase.Salt:
                    if (act > 0)
                        a.Blit(HandDown, 190, 50 + (1 - act / .35f) * 4);
                    else
                        Arrow(a, SaltAt.x, SaltAt.y - 12);
                    break;
                case Phase.Squeeze:
                    if (squeeze < 6)
                    {
                        float t = act > 0 ? 1 - act / .45f : 0;
                        a.Blit(HandDown, PileAt.x - HandDown.W / 2f, PileAt.y - HandDown.H - 2 + Mathf.Sin(t * Mathf.PI) * 6);
                    }

                    break;
            }
        }
    }

    // ====================================================================== 5. 당근 데치고 양파 다지기
    internal sealed class PsVegGame : PsGame
    {
        private enum Phase { Carrot, Drop, Blanch, Lift, Onion }
        private static readonly Vector2 PotC = new Vector2(236, 96), BitsAt = new Vector2(122, 142), PlateAt = new Vector2(276, 150), OnionAt = new Vector2(70, 122),
            ClockAt = new Vector2(292, 74);
        private Phase phase;
        private int cuts, onion;
        private float act, wait, fly, minutes, lift;

        public PsVegGame(KitchenContext k, PsState s) : base(k, s)
        {
            S.CarrotCuts = S.OnionCuts = 0;
            S.BlanchMin = 0;
        }

        private float SurfaceY => PotC.y + 1 + .2f * 16 * .45f;

        public override void Update(float dt, bool active)
        {
            idle += dt;
            act = Mathf.Max(0, act - dt);
            wait = Mathf.Max(0, wait - dt);
            if (phase == Phase.Drop)
            {
                fly = Mathf.Min(1, fly + dt * 2);
                if (fly >= 1)
                {
                    phase = Phase.Blanch;
                    K.Play(Sfx.Plop);
                    Drops(K, PotC.x, SurfaceY - 4, SurfaceY, 8);
                }

                return;
            }

            if (phase == Phase.Lift)
            {
                lift = Mathf.Min(1, lift + dt * 1.6f);
                if (lift >= 1)
                {
                    phase = Phase.Onion;
                    wait = .3f;
                }

                return;
            }

            if (Done || !active || wait > 0)
                return;
            switch (phase)
            {
                case Phase.Carrot:
                    if (Settled(cuts, 5.9f))
                    {
                        phase = Phase.Drop;
                        fly = 0;
                    }

                    break;
                case Phase.Blanch:
                    minutes = Mathf.Min(5, minutes + dt * .5f);
                    S.BlanchMin = minutes;
                    Commit();
                    if (minutes >= 5)
                        Submit();
                    break;
                case Phase.Onion:
                    if (Settled(onion, 7.9f))
                        End();
                    break;
            }
        }

        public override void Down(Vector2 p) => Submit();

        public override void Submit()
        {
            if (Done || wait > 0 || act > .1f || phase == Phase.Drop || phase == Phase.Lift)
                return;
            idle = 0;
            switch (phase)
            {
                case Phase.Carrot:
                    if (cuts >= 12)
                        return;
                    cuts++;
                    S.CarrotCuts = cuts;
                    act = .26f;
                    K.Play(Sfx.Stamp);
                    break;
                case Phase.Blanch:
                    phase = Phase.Lift;
                    lift = 0;
                    K.Play(Sfx.Tick);
                    break;
                default:
                    if (onion >= 18)
                        return;
                    onion++;
                    S.OnionCuts = onion;
                    act = .22f;
                    K.Play(Sfx.Stamp);
                    break;
            }

            Commit();
        }

        private void End()
        {
            int c = Band(cuts, 6, 8, 4, 10, 70, 40), b = Band(minutes, 1.8f, 2.5f, 1.3f, 3.2f, 65, 35), o = Band(onion, 8, 12, 5, 15, 70, 40);
            int score = (c + b * 2 + o) / 4;
            string note = score >= 90 ? $"당근을 작게 썰어 {minutes:0.#}분 데치고, 양파를 잘게 다졌어요"
                : b < 100 ? minutes < 1.8f ? "당근이 덜 데쳐져 딱딱해요" : "오래 데쳐 당근이 물러졌어요"
                : c < 100 ? cuts < 6 ? "당근이 커서 샐러드에서 겉돌아요" : "당근을 너무 잘게 썰어 뭉개졌어요"
                : onion < 8 ? "양파가 커서 매운맛이 튀어요" : "양파를 너무 다져 물이 나와요";
            Grade(score, note);
        }

        public override (int, string) Timeout()
        {
            S.BlanchMin = Mathf.Max(minutes, 1);
            Commit();
            return ((int)phase * 12, "당근 6~8번 → 2분에 건지기 → 양파 8~12번");
        }

        public override void Skip()
        {
            S.CarrotCuts = 7;
            S.BlanchMin = 2.1f;
            S.OnionCuts = 10;
        }

        public override string Measure() => $"당근 {cuts}번 · 데치기 {minutes:0.#}분 · 양파 {onion}번";

        public override void Gauges(List<Gauge> list)
        {
            switch (phase)
            {
                case Phase.Carrot:
                    list.Add(Zone("당근 작게 썰기", cuts, 12, 6, 8, $"{cuts}번", "6~8번"));
                    break;
                case Phase.Drop:
                    list.Add(Plain("당근 넣기", fly, "끓는 물에 넣는 중"));
                    break;
                case Phase.Blanch:
                    list.Add(Zone("당근 데치기", minutes, 5, 1.8f, 2.5f,
                        $"{minutes:0.#}분 · " + (minutes > 2.5f ? "물러져요" : minutes >= 1.8f ? "선명해요!" : "아직 딱딱"), "2분"));
                    break;
                case Phase.Lift:
                    list.Add(Plain("당근 건지기", lift, "건지는 중"));
                    break;
                default:
                    list.Add(Zone("양파 잘게 썰기", onion, 18, 8, 12, $"{onion}번", "8~12번"));
                    break;
            }
        }

        public override Callout? Shout => phase == Phase.Blanch && minutes >= 1.8f && minutes <= 2.5f ? new Callout("건지기!", "#a8dcb0") : (Callout?)null;

        /// <summary>Blanching turns the carrot a brighter orange; too long and it goes pale and soft.</summary>
        private Color32 CarrotNow
        {
            get
            {
                Color32 c = Mix(MashArt.CarrotC, Hex("#ff8a2a"), Mathf.Clamp01(minutes / 2));
                return minutes > 2.6f ? Mix(c, Hex("#e8a060"), Mathf.Clamp01((minutes - 2.6f) / 2) * .5f) : c;
            }
        }

        public override void Art(PixelCanvas a)
        {
            SmallBoard(a, 8, 76);
            // Carrot first, then the onion takes its place on the board.
            if (phase == Phase.Carrot || phase == Phase.Drop)
                MashArt.Carrot(a, 30, 104, 104, 7, cuts / 8f * .92f);
            if (phase == Phase.Carrot)
                MashArt.Bits(a, BitsAt.x, BitsAt.y, 14, 5, cuts * 4, MashArt.CarrotC, 3, 3);
            if (phase == Phase.Lift || phase == Phase.Onion)
            {
                MashArt.OnionWedge(a, OnionAt.x, OnionAt.y, 34, onion / 12f * .9f);
                MashArt.Bits(a, BitsAt.x, BitsAt.y, 14, 5, onion * 3, MashArt.OnionC, 5, 3);
            }

            PuddingArt.Burner(a, PotC.x, PotC.y + 8, 22, 8, phase != Phase.Onion, K.Time);
            PuddingArt.Saucepan(a, PotC.x, PotC.y, 30, 12, 16, Hex("#cfe0e4"), .8f, phase == Phase.Onion ? .1f : .85f, K.Time);
            if (phase == Phase.Blanch)
                MashArt.Bits(a, PotC.x - 2, SurfaceY + 1, 16, 4, cuts * 4, CarrotNow, 7, 3);
            if (phase != Phase.Onion)
                JokbalTacoArt.Steam(a, PotC.x - 12, PotC.y - 16, 30, .8f, K.Time);
            EggplantArt.Plate(a, PlateAt.x, PlateAt.y, 22, 9);
            if (phase == Phase.Onion)
                MashArt.Bits(a, PlateAt.x, PlateAt.y - 1, 12, 4, cuts * 4, CarrotNow, 7, 3);
            if (phase == Phase.Blanch || phase == Phase.Lift)
                TacoGame.Clock(a, ClockAt.x, ClockAt.y, minutes);
        }

        public override void ArtTop(PixelCanvas a)
        {
            if (Done)
                return;
            if (phase == Phase.Drop)
            {
                Vector2 p = Vector2.Lerp(BitsAt, new Vector2(PotC.x, SurfaceY), fly) + new Vector2(0, -Mathf.Sin(fly * Mathf.PI) * 30);
                MashArt.Bits(a, p.x, p.y, 10, 4, cuts * 4, MashArt.CarrotC, 3, 3);
                return;
            }

            if (phase == Phase.Lift)
            {
                Vector2 p = Vector2.Lerp(new Vector2(PotC.x, SurfaceY - 4), PlateAt + new Vector2(0, -2), lift) + new Vector2(0, -Mathf.Sin(lift * Mathf.PI) * 26);
                MashArt.Bits(a, p.x, p.y, 10, 4, cuts * 4, CarrotNow, 7, 3);
                return;
            }

            if (wait > 0)
                return;
            float t;
            switch (phase)
            {
                case Phase.Carrot:
                    if (cuts >= 12)
                        return;
                    t = act > 0 ? 1 - act / .26f : 0;
                    float xe = 104 - 74 * Mathf.Max(0, cuts - (act > 0 ? 1 : 0)) / 8f * .92f;
                    Knife(a, xe - 3, 104 + 7 + Mathf.Sin(t * Mathf.PI) * 5);
                    break;
                case Phase.Blanch:
                    if (minutes >= 1.8f)
                        Arrow(a, PotC.x, PotC.y - 22);
                    break;
                case Phase.Onion:
                    if (onion >= 18)
                        return;
                    t = act > 0 ? 1 - act / .22f : 0;
                    // At the right edge of what is left of the wedge.
                    float aCut = Mathf.Lerp(Mathf.PI * .74f, Mathf.PI * .26f, 1 - Mathf.Max(0, onion - (act > 0 ? 1 : 0)) / 12f * .9f);
                    Knife(a, OnionAt.x + Mathf.Cos(aCut) * 22 + 4, OnionAt.y + 1 + Mathf.Sin(t * Mathf.PI) * 5);
                    break;
            }
        }
    }

    // ====================================================================== 6. 미지근해지면 섞기
    internal sealed class PsMixGame : PsGame
    {
        private enum Phase { Cool, Veg, Mayo, Pepper, Stir }
        private static readonly Vector2 BowlC = new Vector2(132, 104), VegAt = new Vector2(266, 140), MayoAt = new Vector2(266, 86), PepperAt = new Vector2(290, 120);
        private Phase phase;
        private int mayo, pepper, stirs;
        private float act, wait, warm, fly;
        private bool vegIn;

        public PsMixGame(KitchenContext k, PsState s) : base(k, s)
        {
            S.Mayo = S.Pepper = S.Stirs = 0;
            S.Warm = 0;
            S.VegIn = false;
        }

        private float Temp => 72 - warm * 38;

        public override void Update(float dt, bool active)
        {
            idle += dt;
            act = Mathf.Max(0, act - dt);
            wait = Mathf.Max(0, wait - dt);
            if (fly > 0)
            {
                fly = Mathf.Min(1, fly + dt * 2.2f);
                if (fly >= 1)
                {
                    fly = 0;
                    vegIn = S.VegIn = true;
                    phase = Phase.Mayo;
                    wait = .45f;
                    K.Play(Sfx.Plop);
                    Commit();
                }

                return;
            }

            if (Done || !active || wait > 0)
                return;
            switch (phase)
            {
                case Phase.Cool:
                    warm = Mathf.Min(1.6f, warm + dt * .12f);
                    S.Warm = warm;
                    Commit();
                    if (warm >= 1.6f)
                        Submit();
                    break;
                case Phase.Mayo:
                    if (Settled(mayo, 2.9f))
                    {
                        phase = Phase.Pepper;
                        wait = .45f;
                    }

                    break;
                case Phase.Pepper:
                    if (Settled(pepper, 1.9f))
                    {
                        phase = Phase.Stir;
                        wait = .45f;
                    }

                    break;
                default:
                    if (Settled(stirs, 4.9f))
                        End();
                    break;
            }
        }

        public override void Down(Vector2 p) => Submit();

        public override void Submit()
        {
            if (Done || wait > 0 || fly > 0 || act > .1f)
                return;
            idle = 0;
            switch (phase)
            {
                case Phase.Cool:
                    phase = Phase.Veg;
                    wait = .45f;
                    K.Play(Sfx.Tick);
                    return;
                case Phase.Veg:
                    if (vegIn)
                        return;
                    fly = .01f;
                    return;
                case Phase.Mayo:
                    if (mayo >= 6)
                        return;
                    mayo++;
                    S.Mayo = mayo;
                    act = .45f;
                    K.Play(Sfx.Plop);
                    break;
                case Phase.Pepper:
                    if (pepper >= 6)
                        return;
                    pepper++;
                    S.Pepper = pepper;
                    act = .35f;
                    K.Play(Sfx.Salt);
                    Toss(new Vector2(BowlC.x + 6, BowlC.y - 34), BowlC + new Vector2(-4, 0), MashArt.PepperC, 8, 18);
                    break;
                default:
                    if (stirs >= 14)
                        return;
                    stirs++;
                    S.Stirs = stirs;
                    act = .4f;
                    K.Play(Sfx.Stir);
                    break;
            }

            Commit();
        }

        private void End()
        {
            int w = Band(warm, .9f, 1.3f, .7f, 1.5f, 60, 30), m = Band(mayo, 2.9f, 3.1f, 1.9f, 4.1f, 70, 40), p = Band(pepper, 2, 3, 1, 4, 75, 45),
                st = Band(stirs, 5, 8, 3, 10, 65, 35);
            int score = (w * 2 + m + p + st * 2) / 6;
            string note = score >= 90 ? $"{Temp:0}℃쯤 미지근할 때 채소와 마요 3큰술, 후추를 넣어 {stirs}번 섞었어요"
                : w < 100 ? warm < .9f ? "뜨거울 때 마요를 넣어 기름이 분리됐어요" : "너무 식어 마요가 겉돌아요"
                : m < 100 ? mayo < 3 ? "마요가 적어 퍽퍽해요" : "마요가 많아 느끼해요"
                : st < 100 ? stirs < 5 ? "덜 섞여 마요가 뭉쳐 있어요" : "너무 섞어 감자가 풀처럼 됐어요" : pepper < 2 ? "후추 향이 거의 안 나요" : "후추가 많아 매워요";
            Grade(score, note);
        }

        public override (int, string) Timeout()
        {
            S.VegIn = true;
            S.Warm = Mathf.Max(warm, .5f);
            Commit();
            return ((int)phase * 12, "미지근하면 누르기 → 채소 → 마요 3 → 후추 2~3 → 섞기");
        }

        public override void Skip()
        {
            S.Warm = 1.1f;
            S.VegIn = true;
            S.Mayo = 3;
            S.Pepper = 2;
            S.Stirs = 6;
        }

        public override string Measure() => phase == Phase.Cool ? $"감자 {Temp:0}℃" : $"마요 {mayo}큰술 · 후추 {pepper}번 · {stirs}번 섞음";

        public override void Gauges(List<Gauge> list)
        {
            switch (phase)
            {
                case Phase.Cool:
                    list.Add(Zone("미지근해질 때까지", warm, 1.6f, .9f, 1.3f,
                        $"{Temp:0}℃ · " + (warm > 1.3f ? "차가워요" : warm >= .9f ? "미지근!" : warm > .45f ? "따뜻해요" : "뜨거워요"), "미지근"));
                    break;
                case Phase.Veg:
                    list.Add(Plain("채소 넣기", vegIn ? 1 : fly, vegIn ? "다 넣었어요" : "오이 · 당근 · 양파"));
                    break;
                case Phase.Mayo:
                    list.Add(Zone("마요네즈", mayo, 6, 2.9f, 3.1f, $"{mayo}큰술", "3큰술"));
                    break;
                case Phase.Pepper:
                    list.Add(Zone("후추 약간", pepper, 6, 2, 3, $"{pepper}번", "2~3번"));
                    break;
                default:
                    list.Add(Zone("골고루 섞기", stirs, 14, 5, 8, $"{stirs}번", "5~8번"));
                    break;
            }
        }

        public override Callout? Shout => phase == Phase.Cool && warm >= .9f && warm <= 1.3f ? new Callout("미지근!", "#a8dcb0") : (Callout?)null;

        public override void Art(PixelCanvas a)
        {
            SteelBowl(a, BowlC.x, BowlC.y, 58, 19, 24,
                c => PsArt.Salad(c, BowlC.x, BowlC.y + 3, 46, 12, S, Mathf.Clamp01(stirs / 6f), vegIn, mayo, pepper));
            JokbalTacoArt.Steam(a, BowlC.x - 34, BowlC.y - 26, 68, Mathf.Clamp01(1 - warm * 1.05f), K.Time);
            if (!vegIn && fly <= 0)
                PsArt.VegPlate(a, VegAt.x, VegAt.y, S);
            else
                EggplantArt.Plate(a, VegAt.x, VegAt.y, 26, 11);
            // A small dish of mayonnaise and the pepper.
            SteelBowl(a, MayoAt.x, MayoAt.y, 17, 7, 9, c =>
            {
                if (mayo < 5)
                    MashArt.Mayo(c, MayoAt.x, MayoAt.y, 2.2f - mayo * .3f);
            });
            if (!(phase == Phase.Pepper && act > 0))
                a.Blit(PulledPorkArt.Jar(MashArt.PepperC, Hex("#3a3a44")), PepperAt.x - 7, PepperAt.y - 10);
        }

        public override void ArtTop(PixelCanvas a)
        {
            if (Done)
                return;
            if (fly > 0)
            {
                Vector2 p = Vector2.Lerp(VegAt, BowlC, fly) + new Vector2(0, -Mathf.Sin(fly * Mathf.PI) * 30);
                PsArt.VegPlate(a, p.x, p.y, S);
                return;
            }

            if (wait > 0)
                return;
            float t = act > 0 ? 1 - act / (phase == Phase.Mayo ? .45f : phase == Phase.Pepper ? .35f : .4f) : 0;
            switch (phase)
            {
                case Phase.Veg:
                    if (!vegIn)
                        Arrow(a, VegAt.x, VegAt.y - 16);
                    break;
                case Phase.Mayo:
                    if (act > 0)
                    {
                        Vector2 p = Vector2.Lerp(MayoAt, BowlC + new Vector2(-8 + mayo * 6, -14), t) + new Vector2(0, -Mathf.Sin(t * Mathf.PI) * 16);
                        DongpoArt.Spoon(a, p.x, p.y, MashArt.MayoC, t > .8f ? 1 : 0);
                    }
                    else if (mayo < 3)
                        Arrow(a, MayoAt.x, MayoAt.y - 14);

                    break;
                case Phase.Pepper:
                    if (act > 0)
                        a.BlitRotated(PulledPorkArt.Jar(MashArt.PepperC, Hex("#3a3a44")), BowlC.x + 6, BowlC.y - 46 + Mathf.Sin(t * Mathf.PI * 2) * 4, 2.6f, 7, 10);
                    else if (pepper < 2)
                        Arrow(a, PepperAt.x, PepperAt.y - 16);
                    break;
                case Phase.Stir:
                    if (stirs >= 14)
                        return;
                    float ang = stirs * 2.1f + t * Mathf.PI * 2;
                    GangDoenjangArt.WoodSpoon(a, BowlC.x + Mathf.Cos(ang) * 22, BowlC.y + Mathf.Sin(ang) * 5, Mathf.Cos(ang));
                    break;
            }
        }
    }

    // ====================================================================== 7. 냉장고에서 식혀 스쿱으로 담기
    internal sealed class PsChillGame : PsGame
    {
        private static readonly Vector2 FridgeBowl = new Vector2(136, 118), BowlC = new Vector2(70, 112), PlateC = new Vector2(196, 110);
        private bool scoopPhase;
        private int scoops;
        private float minutes, act, wait;

        public PsChillGame(KitchenContext k, PsState s) : base(k, s)
        {
            S.ChillMin = 0;
            S.Scoops = 0;
        }

        public override void Update(float dt, bool active)
        {
            idle += dt;
            act = Mathf.Max(0, act - dt);
            wait = Mathf.Max(0, wait - dt);
            if (Done || !active || wait > 0)
                return;
            if (!scoopPhase)
            {
                minutes = Mathf.Min(40, minutes + dt * 2.2f);
                S.ChillMin = minutes;
                Commit();
                if (minutes >= 40)
                    Submit();
            }
            else if (Settled(scoops, 1.9f))
                End();
        }

        public override void Down(Vector2 p) => Submit();

        public override void Submit()
        {
            if (Done || wait > 0 || act > .1f)
                return;
            idle = 0;
            if (!scoopPhase)
            {
                scoopPhase = true;
                wait = .5f;
                K.Play(Sfx.Tick);
                return;
            }

            if (scoops >= 4)
                return;
            scoops++;
            S.Scoops = scoops;
            act = .5f;
            K.Play(Sfx.Plop);
            Commit();
        }

        private void End()
        {
            int c = Band(minutes, 10, 20, 6, 28, 65, 35), s = Band(scoops, 1.9f, 2.1f, .9f, 3.1f, 70, 40);
            int score = (c * 2 + s) / 3;
            string note = score >= 90 ? $"{minutes:0}분 식혀 맛이 어우러지고, 동그란 스쿱 두 개로 담았어요"
                : c < 100 ? minutes < 10 ? "덜 식어 맛이 겉돌아요" : "너무 오래 둬서 감자가 굳고 물이 생겼어요"
                : scoops < 2 ? "한 스쿱은 2인분에 모자라요" : "너무 많이 담아 모양이 무너졌어요";
            Grade(score, note);
        }

        public override (int, string) Timeout()
        {
            S.ChillMin = Mathf.Max(minutes, 5);
            S.Scoops = Mathf.Max(1, scoops);
            Commit();
            return (scoopPhase ? 40 + scoops * 10 : 15, "10~20분에 꺼내기 → 2스쿱");
        }

        public override void Skip()
        {
            S.ChillMin = 15;
            S.Scoops = 2;
        }

        public override string Measure() => scoopPhase ? $"{scoops}스쿱" : $"냉장 {minutes:0}분";

        public override void Gauges(List<Gauge> list)
        {
            if (!scoopPhase)
                list.Add(Zone("냉장고에서 잠깐 식히기", minutes, 40, 10, 20,
                    $"{minutes:0}분 · " + (minutes > 20 ? "굳어요" : minutes >= 10 ? "시원해요!" : "아직 미지근"), "10~20분"));
            else
                list.Add(Zone("스쿱으로 담기", scoops, 4, 1.9f, 2.1f, $"{scoops}스쿱", "2스쿱"));
        }

        public override Callout? Shout => !scoopPhase && minutes >= 10 && minutes <= 20 ? new Callout("꺼내기!", "#a8dcb0") : (Callout?)null;

        public override void Art(PixelCanvas a)
        {
            if (!scoopPhase)
            {
                PulledPorkArt.Fridge(a, K.Time);
                float cold = Mathf.Clamp01(minutes / 15);
                SteelBowl(a, FridgeBowl.x, FridgeBowl.y, 50, 16, 18, c => PsArt.Salad(c, FridgeBowl.x, FridgeBowl.y + 2, 40, 10, S, 1, true, 0, S.Pepper));
                // Cold: the steel mists over with fine drops as the salad chills.
                for (int i = 0; i < 60 * cold; i++)
                {
                    float x = FridgeBowl.x - 46 + Hash(i, 13) * 92, y = FridgeBowl.y + 4 + Hash(17, i) * 16;
                    if (Sq((x - FridgeBowl.x) / 48) + Sq((y - FridgeBowl.y - 6) / 18) < 1)
                        a.FillRect(Mathf.Round(x), Mathf.Round(y), 1, 1, Hex("#f4fbff"), .8f);
                }

                return;
            }

            SteelBowl(a, BowlC.x, BowlC.y, 46, 15, 18, c =>
            {
                PsArt.Salad(c, BowlC.x, BowlC.y + 2, 36, 9, S, 1, true, 0, S.Pepper);
                // Round hollows where scoops have been taken.
                for (int i = 0; i < scoops; i++)
                    c.Ellipse(BowlC.x - 12 + i * 12, BowlC.y + 1, 5, 2.5f, DongpoArt.Shade(S.Paste, .45f, 0, 0));
            });
            PsGame.Served(a, ScoopsNow(), PlateC.x, PlateC.y, 1);
        }

        private PsState shown;

        /// <summary>The plate shows the scoops already landed (the one in the air arrives at the end of the throw).</summary>
        private PsState ScoopsNow()
        {
            shown ??= new PsState();
            shown.Vinegar = S.Vinegar;
            shown.MashTaps = S.MashTaps;
            shown.Mayo = S.Mayo;
            shown.Pepper = S.Pepper;
            shown.Stirs = S.Stirs;
            shown.BoilMin = S.BoilMin;
            shown.Scoops = act > .15f ? scoops - 1 : scoops;
            return shown;
        }

        public override void ArtTop(PixelCanvas a)
        {
            if (Done)
                return;
            if (!scoopPhase)
                return;
            if (wait > 0)
                return;
            if (act > .15f)
            {
                float t = 1 - (act - .15f) / .35f;
                Vector2 target = scoops == 1 ? PlateC + new Vector2(-15, -14) : PlateC + new Vector2(15, -10);
                Vector2 p = Vector2.Lerp(BowlC + new Vector2(0, -6), target, t) + new Vector2(0, -Mathf.Sin(t * Mathf.PI) * 26);
                PsArt.ScoopTool(a, p.x, p.y, S, true);
                return;
            }

            if (scoops < 4)
            {
                PsArt.ScoopTool(a, BowlC.x + 10, BowlC.y - 10, S, false);
                if (scoops < 2)
                    Arrow(a, BowlC.x, BowlC.y - 24);
            }
        }
    }
}
