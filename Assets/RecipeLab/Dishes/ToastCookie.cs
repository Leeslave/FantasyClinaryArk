using System.Collections.Generic;
using UnityEngine;
using static FantasyClinaryArk.Px;

namespace FantasyClinaryArk
{
    /// <summary>
    /// One batch of A18 식빵 쿠키. The source gives the amounts (식빵 2장, 버터 20g, 설탕 2큰술, 우유 1큰술, 시나몬가루
    /// 약간), the order, 160℃ for 7~10분 and one flip halfway. Decided here: '한입 크기' = 가로세로 세 번씩 썰어 한 장에 16조각
    /// (2장 32조각, 약 2.5cm), 버터는 약불에서 다 녹으면 불을 끄고, 설탕이 녹도록 4~6번 젓기, '중간에' = 3~5분, '충분히 식히기'
    /// = 10분쯤, 마지막은 시나몬가루로 2~3번 톡톡.
    /// </summary>
    internal sealed class TkState
    {
        public int Trim = 4, CutsX = 3, CutsY = 3, Rows = 4;
        public float Melt = 1, Sugar = 2, Milk = 1, Stir = 5, Coat = 1, Temp = 160, FlipMin = 4, BakeMin = 8.5f, SideA = .8f, SideB = .82f, Cool = 1, Cinnamon = 1;
        public bool Flipped = true, OnRack = true;
        public System.Action Changed;

        public int Pieces => (CutsX + 1) * (CutsY + 1) * 2;

        public void Reset()
        {
            Trim = CutsX = CutsY = Rows = 0;
            Melt = Sugar = Milk = Stir = Coat = FlipMin = BakeMin = SideA = SideB = Cool = Cinnamon = 0;
            Temp = 100;
            Flipped = OnRack = false;
            Changed?.Invoke();
        }

        /// <summary>How one bite looks now (seed picks which side ended up on top once tipped onto the rack).</summary>
        public CubeLook Look(int seed)
        {
            bool bUp = OnRack ? Hash(seed, 77) < .5f : Flipped;
            return new CubeLook
            {
                Coat = Coat, Up = bUp ? SideB : SideA, Down = bUp ? SideA : SideB, Set = Cool, Cinnamon = Mathf.Clamp01(Cinnamon)
            };
        }

        /// <summary>The result card's one line: the few amounts that make this dish. It has to fit the card (the sim measures it).</summary>
        public string Summary() =>
            $"{Pieces}조각 · 설탕 {Sugar:0}큰술 · {Temp:0}℃ {BakeMin:0.#}분 · 시나몬 {Cinnamon * 2.5f:0}번";
    }

    internal static class ToastCookie
    {
        public static PotatoKitchen.CustomCourse Course(Recipe recipe)
        {
            var s = new TkState();
            var course = new PotatoKitchen.CustomCourse
            {
                Dish = "식빵 쿠키",
                Stage = recipe.Id,
                FinishLabel = "완성된 식빵 쿠키 보기",
                GoodLine = "겉은 바삭, 설탕은 반짝, 속은 가볍고. 시나몬 향까지 딱 좋아. 계속 집어 먹게 되네!",
                BadLine = "음… 눅눅하거나 한쪽만 탔어. 얇게 묻히고, 중간에 뒤집고, 충분히 식히기!",
            };
            s.Changed = () => course.Measure = s.Summary();
            course.Reset = s.Reset;
            course.DrawResult = (art, k) =>
            {
                TkGame.Served(art, s, 160, 100, 1);
                k.Parts.Draw(art);
            };
            course.Steps = new[]
            {
                new PotatoKitchen.StepDef
                {
                    Name = "가장자리 잘라내고 깍둑썰기", Time = 50, Demo = PotatoKitchen.Demo.Tap,
                    Make = k => new TkCutGame(k, s),
                    Desc = "식빵 2장을 겹쳐 놓고 네 변의 가장자리를 한 번씩 잘라내요. 그다음 가로세로 세 번씩 썰어 한입 크기(한 장에 16조각)로 깍둑썰어요. 조각 크기는 원문에 없어 2.5cm쯤으로 정했어요.",
                    Hint = "가장자리 4번 → 세로 3번 · 가로 3번", Clue = "원문 1 · 식빵의 가장자리를 잘라내고 한입 크기로 깍둑썰기합니다"
                },
                new PotatoKitchen.StepDef
                {
                    Name = "버터 녹여 설탕 · 우유 섞기", Time = 60, Stove = true, Demo = PotatoKitchen.Demo.Tap,
                    Make = k => new TkButterGame(k, s),
                    Desc = "작은 팬에 버터 20g을 넣고 약불에서 녹여요. 다 녹으면 눌러서 불을 끄고, 설탕 2큰술과 우유 1큰술을 넣어 설탕이 녹도록 저어요. 젓는 횟수는 원문에 없어 4~6번으로 정했어요.",
                    Hint = "버터 → 다 녹으면 누르기 → 설탕 2 → 우유 1 → 4~6번 젓기", Clue = "원문 2 · 버터를 녹인 뒤 설탕과 우유를 섞습니다"
                },
                new PotatoKitchen.StepDef
                {
                    Name = "식빵에 버터 혼합물 얇게 골고루", Time = 40, Demo = PotatoKitchen.Demo.Hold,
                    Make = k => new TkCoatGame(k, s),
                    Desc = "볼에 담은 식빵 조각에 버터 혼합물을 붓고, 누르고 있는 동안 볼을 흔들어 버무려요. 하얀 곳 없이 골고루 묻으면 떼요. 오래 흔들면 빵이 혼합물을 다 빨아들여 눅눅해져요.",
                    Hint = "누르고 흔들기 → 골고루 묻으면 떼기", Clue = "원문 3 · 식빵에 버터 혼합물을 얇게 골고루 묻힙니다"
                },
                new PotatoKitchen.StepDef
                {
                    Name = "에어프라이어에 펼치기", Time = 40, Demo = PotatoKitchen.Demo.Tap,
                    Make = k => new TkSpreadGame(k, s),
                    Desc = "한 번 누를 때마다 식빵 조각 한 줌(8조각)을 바스켓에 한 줄로 펼쳐 넣어요. 32조각이 한 겹으로 다 들어가면 끝이에요.",
                    Hint = "4번 눌러 32조각 한 겹", Clue = "원문 4 · 에어프라이어에 겹치지 않게 펼쳐 넣습니다"
                },
                new PotatoKitchen.StepDef
                {
                    Name = "160도 7~10분, 중간에 뒤집기", Time = 60, Demo = PotatoKitchen.Demo.Tap,
                    Make = k => new TkBakeGame(k, s),
                    Desc = "온도를 160℃로 맞춰요(한 번에 20℃). 굽는 중간(3~5분)에 눌러 바스켓을 꺼내 뒤집고, 7~10분이 되면 눌러서 꺼요. 위를 향한 면이 더 빨리 구워져요.",
                    Hint = "온도 3번(160℃) → 3~5분에 뒤집기 → 7~10분에 끄기", Clue = "원문 5 · 160도에서 7~10분 정도 굽고 중간에 한 번 뒤집어줍니다"
                },
                new PotatoKitchen.StepDef
                {
                    Name = "꺼내서 충분히 식히기", Time = 45, Demo = PotatoKitchen.Demo.Tap,
                    Make = k => new TkCoolGame(k, s),
                    Desc = "바스켓을 꺼내 식힘망에 쏟아요. 뜨거울 때는 말랑하고, 식으면서 설탕이 굳어 바삭해져요. 김이 다 빠지고 설탕이 하얗게 굳으면(10분쯤) 눌러요. 식히는 시간은 원문에 없어 정했어요.",
                    Hint = "쏟기 → 설탕이 굳으면 누르기", Clue = "원문 6 · 바삭해지면 꺼내 충분히 식힙니다"
                },
                new PotatoKitchen.StepDef
                {
                    Name = "시나몬가루 조금 더 뿌리기", Time = 35, Demo = PotatoKitchen.Demo.Tap,
                    Make = k => new TkCinnamonGame(k, s),
                    Desc = "원문은 시나몬가루나 설탕 중 취향대로예요. 이번엔 시나몬가루로 정했어요. 한 번 누를 때마다 통을 톡 쳐서 뿌리고, 2~3번이면 충분해요.",
                    Hint = "시나몬 2~3번", Clue = "원문 7 · 취향에 따라 시나몬가루나 설탕을 조금 더 뿌려 먹습니다"
                }
            };
            course.Measure = s.Summary();
            return course;
        }
    }

    // ====================================================================== shared
    internal abstract class TkGame : LabGame
    {
        protected readonly TkState S;
        protected const int N = 32;

        protected TkGame(KitchenContext k, TkState s) : base(k) => S = s;

        protected override void Commit() => S.Changed?.Invoke();

        /// <summary>Where bite <paramref name="i"/> sits when the 32 are spread one layer deep, 8 to a row.</summary>
        protected static Vector2 GridSpot(int i, float cx, float cy, float w, float h, float loose = 1)
        {
            int row = i / 8, col = i % 8;
            float jx = (Hash(i, 5) - .5f) * 2 * loose, jy = (Hash(7, i) - .5f) * 2 * loose;
            return new Vector2(cx - w / 2 + (col + .5f) * w / 8 + jx, cy - h / 2 + (row + .5f) * h / 4 + jy);
        }

        /// <summary>Where bite <paramref name="i"/> sits in a heap (in a bowl or on the plate).</summary>
        protected static Vector2 HeapSpot(int i, float cx, float cy, float rx, float ry)
        {
            // Spread evenly like the seeds of a sunflower, with a little wobble.
            float ang = i * 2.39996f + Hash(i, 61) * .4f, d = Mathf.Sqrt((i + .5f) / N) * (.92f + Hash(63, i) * .12f);
            return new Vector2(cx + Mathf.Cos(ang) * d * rx, cy + Mathf.Sin(ang) * d * ry);
        }

        /// <summary>How far bite <paramref name="i"/> is lifted by the ones under it, highest in the middle of the heap.</summary>
        protected static float Lift(int i, float height) => (1 - Mathf.Sqrt((i + .5f) / N)) * height;

        /// <summary>A heap of bites, drawn back to front.</summary>
        protected static void Heap(PixelCanvas a, TkState s, int n, float cx, float cy, float rx, float ry, float size, float jiggle = 0, float time = 0)
        {
            var order = new List<int>();
            for (int i = 0; i < n; i++)
                order.Add(i);
            order.Sort((p, q) => HeapSpot(p, cx, cy, rx, ry).y.CompareTo(HeapSpot(q, cx, cy, rx, ry).y));
            foreach (int i in order)
            {
                Vector2 p = HeapSpot(i, cx, cy, rx, ry);
                p.y -= Lift(i, ry * 1.1f);
                if (jiggle > 0)
                    p.y -= Mathf.Abs(Mathf.Sin(time * 14 + i * 1.7f)) * jiggle;
                ToastCookieArt.Cube(a, p.x, p.y, size, s.Look(i), i);
            }
        }

        public static void Served(PixelCanvas a, TkState s, float cx, float cy, float scale)
        {
            EggplantArt.Plate(a, cx, cy, 84 * scale, 36 * scale);
            Heap(a, s, Mathf.Min(N, s.Pieces), cx, cy + 4 * scale, 44 * scale, 14 * scale, 12 * scale);
            // A last dusting of cinnamon on the plate round the heap.
            for (int i = 0; i < 60 * Mathf.Clamp01(s.Cinnamon); i++)
            {
                float x = cx + (Hash(i, 91) - .5f) * 130 * scale, y = cy + (Hash(93, i) - .5f) * 44 * scale;
                if (Sq((x - cx) / (78 * scale)) + Sq((y - cy) / (32 * scale)) < 1)
                    a.Blend((int)x, (int)y, ToastCookieArt.CinnamonC, .55f);
            }
        }
    }

    // ====================================================================== 1. 가장자리 · 깍둑썰기
    internal sealed class TkCutGame : TkGame
    {
        private static readonly Vector2 SliceAt = new Vector2(84, 74);
        private const float W = 66, H = 64;
        private bool dicePhase;
        private int trims, cuts;
        private float act, wait, spread;

        public TkCutGame(KitchenContext k, TkState s) : base(k, s)
        {
            S.Reset();
        }

        private int Cx => Mathf.Min(cuts, 3) + Mathf.Max(0, cuts - 6 + 1) / 2;
        private int Cy => Mathf.Clamp(cuts - 3, 0, 3) + Mathf.Max(0, cuts - 6) / 2;

        public override void Update(float dt, bool active)
        {
            idle += dt;
            act = Mathf.Max(0, act - dt);
            wait = Mathf.Max(0, wait - dt);
            if (dicePhase && cuts >= 6)
                spread = Mathf.Min(1, spread + dt * .8f);
            if (Done || !active || wait > 0)
                return;
            if (!dicePhase && Settled(trims, 3.9f))
            {
                dicePhase = true;
                wait = .45f;
            }
            else if (dicePhase && Settled(cuts, 5.9f))
                End();
        }

        public override void Down(Vector2 p) => Submit();

        public override void Submit()
        {
            if (Done || wait > 0 || act > .1f)
                return;
            idle = 0;
            act = .35f;
            if (!dicePhase)
            {
                if (trims >= 4)
                    return;
                trims++;
                S.Trim = trims;
            }
            else
            {
                if (cuts >= 10)
                    return;
                cuts++;
                S.CutsX = Cx;
                S.CutsY = Cy;
            }

            K.Play(Sfx.Stamp);
            Commit();
        }

        private void End()
        {
            int t = Band(trims, 3.9f, 4.1f, 2.9f, 4.1f, 60, 30), c = Band(cuts, 5.9f, 6.1f, 4.9f, 7.1f, 70, 40);
            int score = (t + c * 2) / 3;
            string note = score >= 90 ? $"가장자리를 네 변 다 잘라내고 {S.Pieces}조각, 한입 크기로 썰었어요"
                : t < 100 ? "가장자리가 남아 있어요" : cuts < 6 ? "조각이 커서 속까지 바삭해지지 않아요" : "너무 잘게 썰어 금방 타요";
            Grade(score, note);
        }

        public override (int, string) Timeout()
        {
            Commit();
            return (dicePhase ? 30 + cuts * 5 : trims * 5, "가장자리 4번 → 세로 3번 · 가로 3번");
        }

        public override void Skip()
        {
            S.Trim = 4;
            S.CutsX = S.CutsY = 3;
        }

        public override string Measure() => dicePhase ? $"{S.Pieces}조각" : $"가장자리 {trims}/4변";

        public override void Gauges(List<Gauge> list)
        {
            if (!dicePhase)
                list.Add(Zone("가장자리 잘라내기", trims, 5, 3.9f, 4.1f, $"{trims}/4변", "네 변"));
            else
                list.Add(Zone("깍둑썰기", cuts, 10, 5.9f, 6.1f, $"{S.Pieces}조각", "세로 3 · 가로 3"));
        }

        public override void Art(PixelCanvas a)
        {
            Board(a);
            ToastCookieArt.Slices(a, SliceAt.x, SliceAt.y, W, H, trims, S.CutsX, S.CutsY, spread * 1.4f);
            // The trimmed crusts lie to the right.
            for (int i = 0; i < trims; i++)
                ToastCookieArt.Strip(a, 176 + i * 7, 76 + (i % 2) * 4, i % 2 == 0 ? 60 : 56, true);
        }

        public override void ArtTop(PixelCanvas a)
        {
            if (Done || wait > 0)
                return;
            float t = act > 0 ? 1 - act / .35f : 0, dip = Mathf.Sin(t * Mathf.PI) * 6;
            if (!dicePhase)
            {
                int side = Mathf.Min(3, trims - (act > 0 ? 1 : 0));
                if (side < 0)
                    side = 0;
                Vector2 at = side switch
                {
                    0 => new Vector2(SliceAt.x + W / 2, SliceAt.y + 4),
                    1 => new Vector2(SliceAt.x + W - 2, SliceAt.y + H / 2),
                    2 => new Vector2(SliceAt.x + W / 2, SliceAt.y + H - 2),
                    _ => new Vector2(SliceAt.x + 2, SliceAt.y + H / 2)
                };
                Knife(a, at.x, at.y + dip);
            }
            else
            {
                int c = Mathf.Max(0, cuts - (act > 0 ? 1 : 0));
                bool vertical = c < 3 || c >= 6 && c % 2 == 0;
                float l = SliceAt.x + 3, r = SliceAt.x + W - 3, top = SliceAt.y + 7, bot = SliceAt.y + H - 3;
                float x = vertical ? l + (r - l) * ((c % 3) + 1) / 4f : (l + r) / 2, y = vertical ? (top + bot) / 2 : top + (bot - top) * ((c % 3) + 1) / 4f;
                if (cuts < 10)
                    Knife(a, x, y + dip);
            }
        }

        private static PixelSprite board;

        private static void Board(PixelCanvas a)
        {
            board ??= KitchenArt.CuttingBoard(200, 96);
            a.Blit(board, 50, 62);
        }
    }

    // ====================================================================== 2. 버터 녹여 설탕 · 우유
    internal sealed class TkButterGame : TkGame
    {
        private enum Phase { Butter, Melt, Sugar, Milk, Stir }
        private static readonly Vector2 PanC = new Vector2(140, 98), ButterAt = new Vector2(268, 140), SugarAt = new Vector2(238, 78), MilkAt = new Vector2(286, 80),
            KnobAt = new Vector2(34, 150);
        private Phase phase;
        private int butter, sugar, milk, stirs;
        private float melt, act, wait, fly, stirAng;

        public TkButterGame(KitchenContext k, TkState s) : base(k, s)
        {
            S.Melt = S.Sugar = S.Milk = S.Stir = 0;
        }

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
                    K.Play(Sfx.Plop);
                    Commit();
                }

                return;
            }

            if (Done || !active || wait > 0)
                return;
            switch (phase)
            {
                case Phase.Butter:
                    if (Settled(butter, .9f))
                        Next();
                    break;
                case Phase.Melt:
                    melt = Mathf.Min(1.6f, melt + dt * .1f);
                    S.Melt = melt;
                    if (R < dt * 3)
                        K.Play(Sfx.Sizzle);
                    Commit();
                    if (melt >= 1.6f)
                        Submit();
                    break;
                case Phase.Sugar:
                    if (Settled(sugar, 1.9f))
                        Next();
                    break;
                case Phase.Milk:
                    if (Settled(milk, .9f))
                        Next();
                    break;
                default:
                    if (Settled(stirs, 4))
                        End();
                    break;
            }
        }

        private void Next()
        {
            phase++;
            wait = phase == Phase.Melt ? 0 : .45f;
        }

        public override void Down(Vector2 p) => Submit();

        public override void Submit()
        {
            if (Done || wait > 0 || fly > 0 || act > .1f)
                return;
            idle = 0;
            act = .4f;
            switch (phase)
            {
                case Phase.Butter:
                    if (butter >= 1)
                        return;
                    butter++;
                    fly = .01f;
                    return;
                case Phase.Melt:
                    phase = Phase.Sugar;
                    wait = .45f;
                    K.Play(Sfx.Tick);
                    return;
                case Phase.Sugar:
                    if (sugar >= 4)
                        return;
                    sugar++;
                    S.Sugar = sugar;
                    K.Play(Sfx.Salt);
                    break;
                case Phase.Milk:
                    if (milk >= 3)
                        return;
                    milk++;
                    S.Milk = milk;
                    K.Play(Sfx.Drip);
                    break;
                default:
                    if (stirs >= 12)
                        return;
                    stirs++;
                    S.Stir = stirs;
                    K.Play(Sfx.Stir);
                    break;
            }

            Commit();
        }

        private void End()
        {
            int m = Band(melt, .9f, 1.15f, .7f, 1.35f, 65, 35), su = Band(sugar, 1.9f, 2.1f, .9f, 3.1f, 65, 35), mi = Band(milk, .9f, 1.1f, .9f, 2.1f, 65, 35),
                st = Band(stirs, 4, 6, 3, 8, 75, 45);
            int score = (m * 2 + su + mi + st) / 5;
            string note = score >= 90 ? $"버터를 다 녹이고 불을 끈 뒤 설탕 2큰술, 우유 1큰술을 {stirs}번 저어 녹였어요"
                : m < 100 ? melt < .9f ? "버터 덩어리가 남았어요" : "버터가 갈색으로 타기 시작했어요"
                : su < 100 ? "설탕은 2큰술이에요" : mi < 100 ? "우유는 1큰술이에요" : stirs < 4 ? "설탕이 덜 녹았어요" : "너무 저어 식어 굳기 시작했어요";
            Grade(score, note);
        }

        public override (int, string) Timeout()
        {
            S.Melt = Mathf.Max(melt, 1);
            Commit();
            return ((int)phase * 12, "버터 → 다 녹으면 누르기 → 설탕 2 → 우유 1 → 젓기");
        }

        public override void Skip()
        {
            S.Melt = 1;
            S.Sugar = 2;
            S.Milk = 1;
            S.Stir = 5;
        }

        public override string Measure() => phase == Phase.Melt ? $"버터 {Mathf.Min(1, melt) * 100:0}% 녹음" : $"설탕 {sugar}큰술 · 우유 {milk}큰술 · {stirs}번 저음";

        public override void Gauges(List<Gauge> list)
        {
            switch (phase)
            {
                case Phase.Butter:
                    list.Add(Zone("버터", butter * 20, 40, 18, 22, $"{butter * 20}g", "20g"));
                    break;
                case Phase.Melt:
                    list.Add(Zone("약불에 녹이기", melt, 1.6f, .9f, 1.15f,
                        melt > 1.3f ? "갈색으로 타요" : melt >= .9f ? "다 녹았어요!" : melt > .5f ? "반쯤 녹았어요" : "녹는 중", "다 녹으면 불 끄기"));
                    break;
                case Phase.Sugar:
                    list.Add(Zone("설탕", sugar, 4, 1.9f, 2.1f, $"{sugar}큰술", "2큰술"));
                    break;
                case Phase.Milk:
                    list.Add(Zone("우유", milk, 3, .9f, 1.1f, $"{milk}큰술", "1큰술"));
                    break;
                default:
                    list.Add(Zone("설탕 녹이며 젓기", stirs, 12, 4, 6, $"{stirs}번", "4~6번"));
                    break;
            }
        }

        public override Callout? Shout => phase == Phase.Melt && melt >= .9f && melt <= 1.15f ? new Callout("불 끄기!", "#a8dcb0") : (Callout?)null;

        public override void Art(PixelCanvas a)
        {
            bool fire = phase == Phase.Melt;
            PuddingArt.Burner(a, PanC.x, PanC.y + 10, 26, 10, fire, K.Time);
            PuddingArt.Saucepan(a, PanC.x, PanC.y, 36, 14, 16, Hex("#000000"), 0, 0, K.Time);
            if (butter > 0 && fly <= 0)
                ToastCookieArt.PanContents(a, PanC.x, PanC.y + 1, 30, 10, melt, sugar, milk, stirs, K.Time);
            SotbapArt.Butter(a, ButterAt.x, ButterAt.y, butter > 0 ? 0 : 1);
            ToastCookieArt.SugarDish(a, SugarAt.x, SugarAt.y, 2 - Mathf.Min(2, sugar));
            a.Blit(EggplantArt.Cup(milk > 0 ? .1f : .7f, true), MilkAt.x - 8, MilkAt.y - 10);
            KimchiJeonArt.Knob(a, KnobAt.x, KnobAt.y, fire ? 1 : 0);
        }

        public override void ArtTop(PixelCanvas a)
        {
            if (Done)
                return;
            if (fly > 0)
            {
                Vector2 p = Vector2.Lerp(ButterAt, PanC, fly) + new Vector2(0, -Mathf.Sin(fly * Mathf.PI) * 24);
                a.FillRect(p.x - 8, p.y - 6, 16, 11, KitchenArt.Out);
                a.FillRect(p.x - 7, p.y - 5, 14, 9, Hex("#f6dc84"));
                a.FillRect(p.x - 7, p.y + 2, 14, 2, DongpoArt.Shade(Hex("#f6dc84"), .55f, 0, 0));
                return;
            }

            if (wait > 0)
                return;
            float t = act > 0 ? 1 - act / .4f : 0;
            switch (phase)
            {
                case Phase.Butter:
                    Arrow(a, ButterAt.x, ButterAt.y - 14);
                    break;
                case Phase.Sugar:
                case Phase.Milk:
                    Vector2 from = phase == Phase.Sugar ? SugarAt : MilkAt;
                    if (act > 0)
                    {
                        Vector2 p = Vector2.Lerp(from, PanC + new Vector2(-6, -12), t) + new Vector2(0, -Mathf.Sin(t * Mathf.PI) * 16);
                        DongpoArt.Spoon(a, p.x, p.y, phase == Phase.Sugar ? ToastCookieArt.SugarC : ToastCookieArt.MilkC, t > .8f ? 1 : 0, phase == Phase.Sugar);
                    }
                    else
                        Arrow(a, from.x, from.y - 16);
                    break;
                case Phase.Stir:
                    stirAng += act > 0 ? .5f : 0;
                    float ang = stirs * 2.1f + t * Mathf.PI * 2;
                    GangDoenjangArt.WoodSpoon(a, PanC.x + Mathf.Cos(ang) * 14, PanC.y + Mathf.Sin(ang) * 4, Mathf.Cos(ang));
                    break;
            }
        }
    }

    // ====================================================================== 3. 얇게 골고루 묻히기 (Hold)
    internal sealed class TkCoatGame : TkGame
    {
        private static readonly Vector2 BowlC = new Vector2(148, 102), PanAt = new Vector2(262, 92);
        private bool holding;
        private float coat, pour;

        public TkCoatGame(KitchenContext k, TkState s) : base(k, s)
        {
            S.Coat = 0;
        }

        public override void Update(float dt, bool active)
        {
            if (pour > 0 && pour < 1)
                pour = Mathf.Min(1, pour + dt * 1.8f);
            if (Done || !active)
                return;
            if (holding)
            {
                idle = 0;
                if (pour >= 1)
                {
                    coat = Mathf.Min(1.6f, coat + dt * .16f);
                    S.Coat = coat;
                    if (R < dt * 4)
                        K.Play(Sfx.Stir);
                    Commit();
                }
            }
            else
                idle += dt;

            if (!holding && coat > .3f && idle > 1.1f)
                End();
        }

        public override void Down(Vector2 p)
        {
            if (Done)
                return;
            holding = true;
            if (pour <= 0)
            {
                pour = .01f;
                K.Play(Sfx.Pour);
            }
        }

        public override void Up(Vector2 p) => holding = false;

        public override void Submit()
        {
            if (holding)
                Up(Ptr);
            else
                Down(Ptr);
        }

        private void End()
        {
            int score = Band(coat, .9f, 1.1f, .7f, 1.3f, 65, 35);
            Grade(score, score >= 90 ? "하얀 곳 없이 얇게 골고루 묻었어요" : coat < .9f ? "군데군데 마른 곳이 남았어요" : "너무 오래 버무려 빵이 눅눅해졌어요");
        }

        public override (int, string) Timeout()
        {
            S.Coat = Mathf.Max(coat, .5f);
            Commit();
            return (coat > .5f ? 40 : 10, "누르고 흔들기 → 골고루 묻으면 떼기");
        }

        public override void Skip() => S.Coat = 1;

        public override string Measure() => $"묻힘 {Mathf.Min(1, coat) * 100:0}%";

        public override void Gauges(List<Gauge> list) =>
            list.Add(Zone("골고루 묻히기", coat, 1.6f, .9f, 1.1f,
                coat > 1.1f ? "눅눅해져요" : coat >= .9f ? "골고루!" : coat > .5f ? "거의 다 묻었어요" : "군데군데 하얘요", "얇게 골고루"));

        public override Callout? Shout => coat >= .9f && coat <= 1.1f && holding ? new Callout("떼기!", "#a8dcb0") : (Callout?)null;

        public override void Art(PixelCanvas a)
        {
            float shake = holding && pour >= 1 ? Mathf.Sin(K.Time * 18) * 2 : 0;
            SteelBowl(a, BowlC.x + shake, BowlC.y, 58, 20, 24, c =>
            {
                // Only the bites the mixture has reached look glossy: the patchy coat evens out as it is tossed.
                var order = new List<int>();
                for (int i = 0; i < N; i++)
                    order.Add(i);
                order.Sort((p, q) => HeapSpot(p, BowlC.x, BowlC.y + 2, 44, 12).y.CompareTo(HeapSpot(q, BowlC.x, BowlC.y + 2, 44, 12).y));
                foreach (int i in order)
                {
                    Vector2 p = HeapSpot(i, BowlC.x + shake, BowlC.y + 4, 44, 12);
                    p.y -= Lift(i, 8);
                    if (holding && pour >= 1)
                        p.y -= Mathf.Abs(Mathf.Sin(K.Time * 14 + i * 1.7f)) * 3;
                    CubeLook l = S.Look(i);
                    l.Coat = Hash(i, 19) < Mathf.Min(1, coat * 1.15f) || pour >= 1 && coat > 0 && Hash(i, 19) < .25f ? coat : 0;
                    ToastCookieArt.Cube(c, p.x, p.y, 10, l, i);
                }
            });
            if (pour <= 0)
            {
                PuddingArt.Saucepan(a, PanAt.x, PanAt.y, 30, 12, 13, Hex("#000000"), 0, 0, K.Time);
                ToastCookieArt.PanContents(a, PanAt.x, PanAt.y + 1, 25, 8, 1, 2, 1, 5, K.Time);
            }
        }

        public override void ArtTop(PixelCanvas a)
        {
            if (Done)
                return;
            if (pour > 0 && pour < 1)
            {
                a.BlitRotated(EggplantArt.Cup(.5f, true), BowlC.x + 30, BowlC.y - 46, -1.2f, -2, -2);
                for (float y = BowlC.y - 38; y < BowlC.y - 4; y++)
                    a.FillRect(BowlC.x + 18 + Mathf.Sin(y * .3f) * 1, y, 3, 1, ToastCookieArt.MixC);
                return;
            }

            if (!holding && coat <= 0)
                Arrow(a, PanAt.x, PanAt.y - 22);
        }
    }

    // ====================================================================== 4. 겹치지 않게 펼치기
    internal sealed class TkSpreadGame : TkGame
    {
        private static readonly Vector2 BowlC = new Vector2(72, 112), BasketC = new Vector2(212, 96);
        private const float BW = 108, BH = 66;
        private int rows;
        private float fly, wait;

        public TkSpreadGame(KitchenContext k, TkState s) : base(k, s)
        {
            S.Rows = 0;
            S.SideA = S.SideB = 0;
            S.Flipped = S.OnRack = false;
        }

        public override void Update(float dt, bool active)
        {
            idle += dt;
            wait = Mathf.Max(0, wait - dt);
            if (fly > 0)
            {
                fly = Mathf.Min(1, fly + dt * 2.4f);
                if (fly >= 1)
                {
                    fly = 0;
                    S.Rows = rows;
                    K.Play(Sfx.Plop);
                    Commit();
                }

                return;
            }

            if (Done || !active)
                return;
            if (Settled(rows, 3.9f))
                End();
        }

        public override void Down(Vector2 p) => Submit();

        public override void Submit()
        {
            if (Done || fly > 0 || rows >= 4)
                return;
            idle = 0;
            rows++;
            fly = .01f;
        }

        private void End()
        {
            int score = rows == 4 ? 100 : rows == 3 ? 60 : 30;
            Grade(score, score >= 90 ? "32조각을 겹치지 않게 한 겹으로 펼쳤어요" : "볼에 남은 조각이 있어요");
        }

        public override (int, string) Timeout()
        {
            S.Rows = rows;
            Commit();
            return (rows * 20, "4번 눌러 한 겹으로");
        }

        public override void Skip() => S.Rows = 4;

        public override string Measure() => $"{rows * 8}/32조각";

        public override void Gauges(List<Gauge> list) => list.Add(Zone("한 겹으로 펼치기", rows, 5, 3.9f, 4.1f, $"{rows * 8}/32조각", "32조각 한 겹"));

        public override void Art(PixelCanvas a)
        {
            int inBowl = N - rows * 8;
            SteelBowl(a, BowlC.x, BowlC.y, 50, 17, 20, c =>
            {
                if (inBowl > 0)
                    Heap(c, S, inBowl, BowlC.x, BowlC.y + 2, 34, 9, 9);
            });
            ToastCookieArt.Basket(a, BasketC.x, BasketC.y, BW, BH, c =>
            {
                int placed = (fly > 0 ? rows - 1 : rows) * 8;
                for (int i = 0; i < placed; i++)
                {
                    Vector2 p = GridSpot(i, BasketC.x, BasketC.y, BW - 10, BH - 10);
                    ToastCookieArt.Cube(c, p.x, p.y, 9, S.Look(i), i);
                }
            });
        }

        public override void ArtTop(PixelCanvas a)
        {
            if (Done)
                return;
            if (fly > 0)
            {
                int row = rows - 1;
                for (int k = 0; k < 8; k++)
                {
                    int i = row * 8 + k;
                    Vector2 to = GridSpot(i, BasketC.x, BasketC.y, BW - 10, BH - 10);
                    Vector2 p = Vector2.Lerp(BowlC + new Vector2((k - 3.5f) * 3, -4), to, fly) + new Vector2(0, -Mathf.Sin(fly * Mathf.PI) * 26);
                    ToastCookieArt.Cube(a, p.x, p.y, 9, S.Look(i), i);
                }

                return;
            }

            if (rows < 4)
                Arrow(a, BowlC.x, BowlC.y - 26);
        }
    }

    // ====================================================================== 5. 160℃ 7~10분, 중간에 뒤집기
    internal sealed class TkBakeGame : TkGame
    {
        private enum Phase { Temp, First, Flip, Second }
        private const float UpRate = .13f, DownRate = .06f, Speed = .8f;
        private Phase phase;
        private int temp = 100;
        private float minutes, flipAt = -1, flipAnim, wait, beep;

        public TkBakeGame(KitchenContext k, TkState s) : base(k, s)
        {
            S.Temp = 100;
            S.SideA = S.SideB = 0;
            S.Flipped = false;
            S.FlipMin = S.BakeMin = 0;
        }

        public override void Update(float dt, bool active)
        {
            idle += dt;
            wait = Mathf.Max(0, wait - dt);
            beep = Mathf.Max(0, beep - dt);
            if (phase == Phase.Flip)
            {
                flipAnim = Mathf.Min(1, flipAnim + dt * .9f);
                if (flipAnim >= .5f && !S.Flipped)
                {
                    S.Flipped = true;
                    K.Play(Sfx.Flip);
                }

                if (flipAnim >= 1)
                    phase = Phase.Second;

                return;
            }

            if (Done || !active || wait > 0)
                return;
            if (phase == Phase.Temp)
            {
                if (Settled(temp, 155))
                {
                    phase = Phase.First;
                    K.Play(Sfx.Tick);
                }

                return;
            }

            float d = dt * Speed;
            minutes = Mathf.Min(14, minutes + d);
            float heat = temp / 160f;
            // The side facing up (towards the heater) browns faster.
            if (!S.Flipped)
            {
                S.SideA += d * UpRate * heat;
                S.SideB += d * DownRate * heat;
            }
            else
            {
                S.SideB += d * UpRate * heat;
                S.SideA += d * DownRate * heat;
            }

            S.BakeMin = minutes;
            Commit();
            if (minutes >= 14)
                Submit();
        }

        public override void Down(Vector2 p) => Submit();

        public override void Submit()
        {
            if (Done || wait > 0 || phase == Phase.Flip)
                return;
            idle = 0;
            switch (phase)
            {
                case Phase.Temp:
                    if (temp >= 200)
                        return;
                    temp += 20;
                    S.Temp = temp;
                    K.Play(Sfx.Tick);
                    Commit();
                    break;
                case Phase.First:
                    flipAt = minutes;
                    S.FlipMin = minutes;
                    phase = Phase.Flip;
                    flipAnim = 0;
                    break;
                default:
                    beep = 1;
                    End();
                    break;
            }
        }

        private void End()
        {
            int t = Band(temp, 155, 165, 135, 185, 65, 35), f = Band(flipAt, 3, 5, 2, 6.5f, 70, 40), m = Band(minutes, 7, 10, 6, 11.5f, 65, 35);
            int score = (t + f + m * 2) / 4;
            string note = score >= 90 ? $"160℃에서 {flipAt:0.#}분에 뒤집고 {minutes:0.#}분, 양면이 노릇해요"
                : t < 100 ? temp < 160 ? "온도가 낮아 바삭해지지 않아요" : "온도가 높아 겉만 타요"
                : f < 100 ? flipAt < 3 ? "너무 일찍 뒤집어 처음 면이 덜 구워졌어요" : "늦게 뒤집어 한쪽만 진하게 구워졌어요"
                : minutes < 7 ? "덜 구워 속이 눅눅해요" : "너무 오래 구워 탔어요";
            Grade(score, note);
        }

        public override (int, string) Timeout()
        {
            Commit();
            return (phase == Phase.Second ? 40 : phase == Phase.First ? 20 : 5, "온도 3번 → 3~5분에 뒤집기 → 7~10분에 끄기");
        }

        public override void Skip()
        {
            S.Temp = 160;
            S.SideA = .8f;
            S.SideB = .82f;
            S.Flipped = true;
            S.FlipMin = 4;
            S.BakeMin = 8.5f;
        }

        public override string Measure() => phase == Phase.Temp ? $"{temp}℃" : $"{temp}℃ · {minutes:0.#}분{(S.Flipped ? $" (뒤집기 {flipAt:0.#}분)" : "")}";

        public override void Gauges(List<Gauge> list)
        {
            switch (phase)
            {
                case Phase.Temp:
                    list.Add(Zone("온도 맞추기", temp, 200, 155, 165, $"{temp}℃", "160℃"));
                    break;
                case Phase.First:
                    list.Add(Zone("중간에 뒤집기", minutes, 14, 3, 5, $"{minutes:0.#}분", "3~5분"));
                    break;
                case Phase.Flip:
                    list.Add(Plain("뒤집기", flipAnim, "뒤집는 중"));
                    break;
                default:
                    list.Add(Zone("굽기", minutes, 14, 7, 10, $"{minutes:0.#}분", "7~10분"));
                    break;
            }
        }

        public override Callout? Shout =>
            phase == Phase.First && minutes >= 3 && minutes <= 5 ? new Callout("뒤집기!", "#a8dcb0")
            : phase == Phase.Second && minutes >= 7 && minutes <= 10 ? new Callout("꺼내기!", "#a8dcb0") : (Callout?)null;

        public override void Art(PixelCanvas a)
        {
            bool on = phase == Phase.First || phase == Phase.Second;
            if (phase == Phase.Flip)
            {
                // The basket pulled out onto the counter: the bites tossed over in mid-air.
                ToastCookieArt.Fryer(a, temp, false, 0, K.Time);
                a.FillRect(0, 0, 320, 180, Hex("#000000"), .35f);
                float lift = Mathf.Sin(flipAnim * Mathf.PI);
                ToastCookieArt.Basket(a, 160, 112, 120, 62, c =>
                {
                    for (int i = 0; i < N; i++)
                    {
                        Vector2 p = GridSpot(i, 160, 112, 110, 52);
                        p.y -= lift * (14 + Hash(i, 3) * 10);
                        CubeLook l = S.Look(i);
                        if (lift > .6f)
                            l.Up = (l.Up + l.Down) / 2;
                        ToastCookieArt.Cube(c, p.x, p.y, 10, l, i);
                    }
                });
                return;
            }

            ToastCookieArt.Fryer(a, temp, on || phase == Phase.Temp, on ? .8f + Mathf.Sin(K.Time * 3) * .1f : 0, K.Time, (c, wx, wy) =>
            {
                // Through the glass: three rows of bites, the near row lower and bigger.
                for (int row = 0; row < 3; row++)
                for (int k = 0; k < 7; k++)
                {
                    int i = row * 8 + k;
                    float x = wx - 30 + k * 10 + (row % 2) * 3, y = wy - 8 + row * 9;
                    ToastCookieArt.Cube(c, x, y, 7 + row, S.Look(i), i);
                }
            });
            if (beep > 0)
                a.FillRect(ToastCookieArt.FryX + 38, ToastCookieArt.FryY - 42, 3, 3, Hex("#9af0a0"));
        }

        public override void ArtTop(PixelCanvas a)
        {
            if (Done || wait > 0)
                return;
            if (phase == Phase.Temp)
                Arrow(a, ToastCookieArt.FryX + 24, ToastCookieArt.FryY - 56);
            else if (phase == Phase.First && minutes >= 3)
                Arrow(a, ToastCookieArt.FryX, ToastCookieArt.FryY + 40);
        }
    }

    // ====================================================================== 6. 꺼내서 충분히 식히기
    internal sealed class TkCoolGame : TkGame
    {
        private static readonly Vector2 RackC = new Vector2(132, 108), BasketAt = new Vector2(262, 96);
        private bool coolPhase;
        private float pour, cool, wait;

        public TkCoolGame(KitchenContext k, TkState s) : base(k, s)
        {
            S.Cool = 0;
            S.OnRack = false;
        }

        public override void Update(float dt, bool active)
        {
            wait = Mathf.Max(0, wait - dt);
            if (pour > 0 && pour < 1)
            {
                pour = Mathf.Min(1, pour + dt * 1.5f);
                if (pour >= .6f && !S.OnRack)
                {
                    S.OnRack = true;
                    K.Play(Sfx.Plop);
                }

                if (pour >= 1)
                    coolPhase = true;

                return;
            }

            if (Done || !active || !coolPhase || wait > 0)
                return;
            cool = Mathf.Min(1.6f, cool + dt * .1f);
            S.Cool = Mathf.Clamp01(cool);
            Commit();
            if (cool >= 1.6f)
                Submit();
        }

        public override void Down(Vector2 p) => Submit();

        public override void Submit()
        {
            if (Done || wait > 0)
                return;
            if (!coolPhase)
            {
                if (pour <= 0)
                {
                    pour = .01f;
                    K.Play(Sfx.Pour);
                }

                return;
            }

            End();
        }

        private void End()
        {
            int score = Band(cool, .9f, 1.4f, .7f, 1.55f, 60, 30);
            Grade(score, score >= 90 ? "김이 다 빠지고 설탕이 하얗게 굳어 바삭해요" : "아직 따뜻해서 말랑해요. 충분히 식혀야 바삭해져요");
        }

        public override (int, string) Timeout()
        {
            S.OnRack = true;
            S.Cool = Mathf.Max(S.Cool, .5f);
            Commit();
            return (coolPhase ? 40 : 10, "쏟기 → 설탕이 굳으면 누르기");
        }

        public override void Skip()
        {
            S.OnRack = true;
            S.Cool = 1;
        }

        public override string Measure() => coolPhase ? $"식히기 {cool * 10:0}분" : "바스켓 꺼내기";

        public override void Gauges(List<Gauge> list)
        {
            if (!coolPhase)
                list.Add(Plain("식힘망에 쏟기", pour, pour > 0 ? "쏟는 중" : "쏟기"));
            else
                list.Add(Zone("충분히 식히기", cool, 1.6f, .9f, 1.4f,
                    cool >= .9f ? "바삭하게 굳었어요" : cool > .5f ? "아직 따뜻해요" : "말랑하고 김이 나요", "10분쯤"));
        }

        public override Callout? Shout => coolPhase && cool >= .9f && cool <= 1.4f ? new Callout("바삭!", "#a8dcb0") : (Callout?)null;

        public override void Art(PixelCanvas a)
        {
            ToastCookieArt.Rack(a, RackC.x, RackC.y, 170, 62);
            if (S.OnRack)
                for (int i = 0; i < N; i++)
                {
                    Vector2 p = GridSpot(i, RackC.x, RackC.y, 160, 52, 3.5f);
                    ToastCookieArt.Cube(a, p.x, p.y, 10, S.Look(i), i);
                }

            if (pour <= 0 || pour < .6f)
            {
                Vector2 c = Vector2.Lerp(BasketAt, RackC + new Vector2(20, -30), pour / .6f);
                ToastCookieArt.Basket(a, c.x, c.y, 70, 44, cc =>
                {
                    for (int i = 0; i < N; i++)
                    {
                        Vector2 p = GridSpot(i, c.x, c.y, 64, 38);
                        ToastCookieArt.Cube(cc, p.x, p.y, 6, S.Look(i), i);
                    }
                });
            }

            // Steam rising off the hot bites, fading as they cool.
            if (S.OnRack)
                JokbalTacoArt.Steam(a, RackC.x - 40, RackC.y - 30, 90, Mathf.Clamp01(1 - cool * 1.1f), K.Time);
        }

        public override void ArtTop(PixelCanvas a)
        {
            if (Done)
                return;
            if (!coolPhase && pour <= 0)
                Arrow(a, BasketAt.x, BasketAt.y - 30);
        }
    }

    // ====================================================================== 7. 시나몬가루
    internal sealed class TkCinnamonGame : TkGame
    {
        private static readonly Vector2 RackC = new Vector2(132, 108), JarAt = new Vector2(270, 120);
        private int shakes;
        private float act;

        public TkCinnamonGame(KitchenContext k, TkState s) : base(k, s)
        {
            S.Cinnamon = 0;
        }

        public override void Update(float dt, bool active)
        {
            idle += dt;
            act = Mathf.Max(0, act - dt);
            if (Done || !active)
                return;
            if (Settled(shakes, 2))
                End();
        }

        public override void Down(Vector2 p) => Submit();

        public override void Submit()
        {
            if (Done || act > .1f || shakes >= 8)
                return;
            idle = 0;
            act = .4f;
            shakes++;
            S.Cinnamon = shakes / 2.5f;
            K.Play(Sfx.Salt);
            Toss(new Vector2(RackC.x + 20, RackC.y - 40), RackC, ToastCookieArt.CinnamonC, 26, 120);
            Commit();
        }

        private void End()
        {
            int score = Band(shakes, 2, 3, 1, 4, 70, 40);
            Grade(score, score >= 90 ? $"시나몬가루를 {shakes}번 톡톡, 향만 살짝 입혔어요" : shakes < 2 ? "시나몬 향이 거의 안 나요" : "시나몬이 많아 쓴맛이 나요");
        }

        public override (int, string) Timeout()
        {
            Commit();
            return (shakes * 30, "시나몬 2~3번");
        }

        public override void Skip() => S.Cinnamon = 1;

        public override string Measure() => $"시나몬 {shakes}번";

        public override void Gauges(List<Gauge> list) => list.Add(Zone("시나몬가루", shakes, 8, 2, 3, $"{shakes}번", "2~3번 톡톡"));

        public override void Art(PixelCanvas a)
        {
            ToastCookieArt.Rack(a, RackC.x, RackC.y, 170, 62);
            for (int i = 0; i < N; i++)
            {
                Vector2 p = GridSpot(i, RackC.x, RackC.y, 160, 52, 3.5f);
                ToastCookieArt.Cube(a, p.x, p.y, 10, S.Look(i), i);
            }

            if (act <= 0)
                a.Blit(PulledPorkArt.Jar(ToastCookieArt.CinnamonC, Hex("#c83a2a")), JarAt.x - 7, JarAt.y - 10);
        }

        public override void ArtTop(PixelCanvas a)
        {
            if (Done)
                return;
            if (act > 0)
            {
                float t = 1 - act / .4f;
                float x = RackC.x + 20, y = RackC.y - 52 + Mathf.Sin(t * Mathf.PI * 2) * 4;
                a.BlitRotated(PulledPorkArt.Jar(ToastCookieArt.CinnamonC, Hex("#c83a2a")), x, y, 2.6f, 7, 10);
            }
            else
                Arrow(a, JarAt.x, JarAt.y - 16);
        }
    }
}
