using System;
using UnityEngine;
using static FantasyClinaryArk.Px;

namespace FantasyClinaryArk
{
    /// <summary>
    /// C20 20화 · 바삭한 저녁 — 어니언링 (심야식당 재현 레시피). Source: 큰 양파 1개를 1cm 두께 링으로 썰어 분리하고 물기를 닦는다;
    /// 밀가루 70g · 전분 30g · 베이킹파우더 1/4작은술 · 소금 1/4작은술 · 후추 약간에 차가운 탄산수 110ml를 넣어 가볍게 섞는다;
    /// 170~175℃에서 2~3분 튀겨 망에서 기름을 뺀다; 케첩 · 마요를 곁들여도 좋다.
    /// Decided here (원문에 없어 정한 값): 껍질 1번, 1cm = 6~8번 썰기, 링 분리 4~6번, 물기 2~3번, 밀가루 70g = ½컵, 전분 30g = 3큰술,
    /// 후추 1~2번, 탄산수 100~120ml면 정량, 섞기 3~5번, 중불, 큰 링 6개를 한 번에, 기름 빼기 30초~1분, 케첩 · 마요 0~2가지.
    /// </summary>
    internal sealed class OrState
    {
        public float Peel = 1, Slice = 7, Separate = 5, Dry = 2;
        public float Flour = 1, Starch = 3, Bp = 1, Salt = 1, Pepper = 1;
        public float Soda = 110, Poured = 1, Mix = 4;
        public readonly FrBatch B = new FrBatch();
        public float Dipped = 6, FryMin = 2.5f, Lifted = 1, DrainMin = .75f, Plated = 1, Sauce = 1;
        public Action Changed;

        /// <summary>The crust: golden at 2분 30초 in 172℃ oil.</summary>
        public float Brown => FryMin / 2.5f * Mathf.Clamp(B.Temp / 172f, .6f, 1.3f);

        /// <summary>How thick the batter coats: thin with too much soda, gloopy with too little.</summary>
        public float Coat => Mathf.Clamp(1.25f - (Soda - 110) / 80f, .7f, 1.6f);

        public void Reset()
        {
            Peel = Slice = Separate = Dry = Flour = Starch = Bp = Salt = Pepper = Soda = Poured = Mix = 0;
            Dipped = FryMin = Lifted = DrainMin = Plated = Sauce = 0;
            B.Reset();
            Changed?.Invoke();
        }

        public string Summary() => $"탄산수 {Soda:0}ml · 기름 {B.Temp:0}℃ · 튀김 {RmState.Mmss(FryMin)}";
    }

    internal static class OnionRing
    {
        public static readonly Color32 SkinC = Hex("#b8743a"), FleshC = Hex("#f4eed8"), SodaC = Hex("#e4f2ee");

        public static PotatoKitchen.CustomCourse Course(Recipe recipe)
        {
            var s = new OrState();
            var course = new PotatoKitchen.CustomCourse
            {
                Dish = "어니언링",
                Stage = recipe.Id,
                FinishLabel = "완성된 어니언링 보기",
                GoodLine = "와삭! 튀김옷은 얇고 바삭한데 안의 양파는 달큰하게 익었어. 케첩에 하나, 마요에 하나… 멈출 수가 없네!",
                BadLine = "음… 튀김옷이 두껍고 눅눅해. 탄산수를 110ml 넣어 가볍게만 섞고, 170도에서 2~3분 튀겨 봐!",
            };
            s.Changed = () => course.Measure = s.Summary();
            course.Reset = s.Reset;
            course.DrawResult = (art, k) =>
            {
                OrGame.Served(art, s, 150, 104);
                k.Parts.Draw(art);
            };
            course.Steps = new[]
            {
                new PotatoKitchen.StepDef
                {
                    Name = "양파 1cm 링으로 썰어 분리", Time = 40, Demo = PotatoKitchen.Demo.Tap,
                    Make = k => new OrCutGame(k, s),
                    Desc = "큰 양파 1개의 껍질을 벗기고 1cm 두께로 6~8번 썰어요. 링을 4~6번 눌러 하나씩 떼어 내고 키친타월로 2~3번 물기를 닦아요.",
                    Hint = "껍질 1 → 썰기 6~8 → 분리 4~6 → 물기 2~3", Clue = "1 · 양파를 1cm 링으로 썰어 분리하고 물기 제거"
                },
                new PotatoKitchen.StepDef
                {
                    Name = "반죽 가루 계량", Time = 40, Demo = PotatoKitchen.Demo.Tap,
                    Make = k => new OrDryGame(k, s),
                    Desc = "볼에 밀가루 70g(½컵), 전분 30g(3큰술), 베이킹파우더 1/4작은술, 소금 1/4작은술, 후추 1~2번을 넣어요.",
                    Hint = "밀가루 1 → 전분 3 → 베이킹파우더 1 → 소금 1 → 후추 1~2", Clue = "2 · 밀가루 · 전분 · 베이킹파우더 · 소금 · 후추"
                },
                new PotatoKitchen.StepDef
                {
                    Name = "차가운 탄산수 110ml 붓기", Time = 25, Demo = PotatoKitchen.Demo.Hold,
                    Make = k => new OrSodaGame(k, s),
                    Desc = "계량컵을 꾹 누르고 있으면 차가운 탄산수가 따라져요. 110ml 눈금에서 손을 떼면 볼에 부어요.",
                    Hint = "누르고 있다가 110ml에서 떼기", Clue = "2 · 차가운 탄산수 110ml"
                },
                new PotatoKitchen.StepDef
                {
                    Name = "반죽 가볍게 섞고 기름 데우기", Time = 40, Stove = true, Demo = PotatoKitchen.Demo.Tap,
                    Make = k => new OrHeatGame(k, s),
                    Desc = "먼저 중불을 켜고, 반죽은 젓가락으로 3~5번만 가볍게 섞어요(덩어리가 조금 남아도 괜찮아요). 기름이 170~175℃가 되면 눌러요.",
                    Hint = "중불 1 → 섞기 3~5 → 170~175℃에 누르기", Clue = "2 · 가볍게 섞는다 / 3 · 170~175℃"
                },
                new PotatoKitchen.StepDef
                {
                    Name = "반죽 입혀 2~3분 튀기기", Time = 45, Stove = true, Demo = PotatoKitchen.Demo.Tap,
                    Make = k => new OrFryGame(k, s),
                    Desc = "큰 링 6개를 하나씩 반죽에 담갔다가 기름에 넣고, 노릇해지는 2~3분에 눌러 망에 건져요.",
                    Hint = "링 6개 넣기 → 2~3분에 누르기 → 건지기", Clue = "3 · 반죽을 입혀 2~3분"
                },
                new PotatoKitchen.StepDef
                {
                    Name = "기름 빼고 담기", Time = 35, Demo = PotatoKitchen.Demo.Tap,
                    Make = k => new OrServeGame(k, s),
                    Desc = "망 위에서 30초~1분 기름을 빼고 접시에 쌓아요. 케첩 · 마요는 원하면 곁들여요(0~2가지).",
                    Hint = "30초~1분에 누르기 → 담기 1 → 소스 0~2", Clue = "4 · 망에서 기름을 빼고, 케첩 · 마요를 곁들여도 좋다"
                }
            };
            course.Measure = s.Summary();
            return course;
        }
    }

    internal abstract class OrGame : PhaseGame
    {
        protected readonly OrState S;
        protected static readonly Vector2 PotC = FrHeatGame.PotC, ClockAt = new Vector2(36, 82), KnobAt = FrHeatGame.KnobAt;
        private static PixelSprite board;

        protected OrGame(KitchenContext k, OrState s) : base(k) => S = s;
        protected override void Commit() => S.Changed?.Invoke();
        protected static PixelSprite Board => board ??= KitchenArt.CuttingBoard(284, 82);
        protected static Color32 Shade(Color32 c, float l, int x, int y) => DongpoArt.Shade(c, l, x, y);

        public static void Before(OrState s, int step)
        {
            if (step > 1 && s.Dry <= 0)
            {
                s.Peel = 1;
                s.Slice = 7;
                s.Separate = 5;
                s.Dry = 2;
            }

            if (step > 2 && s.Pepper <= 0)
            {
                s.Flour = s.Bp = s.Salt = s.Pepper = 1;
                s.Starch = 3;
            }

            if (step > 3 && s.Poured <= 0)
            {
                s.Soda = 110;
                s.Poured = 1;
            }

            if (step > 4 && s.B.Heat <= 0)
            {
                s.Mix = 4;
                s.B.Fire = 1;
                s.B.Heat = 6;
            }

            if (step > 5 && s.Lifted <= 0)
            {
                s.Dipped = 6;
                s.FryMin = 2.5f;
                s.Lifted = 1;
            }
        }

        /// <summary>Where fried ring <c>i</c> of 6 sits, lying in a loose heap (back to front).</summary>
        protected static Vector2 HeapAt(int i, float cx, float cy, float k) =>
            new Vector2(cx + ((i % 3) - 1) * 22 * k + (i / 3) * 8 * k, cy - 6 * k + (i / 3) * 10 * k - (i % 2) * 3 * k);

        public static void FriedRing(PixelCanvas a, OrState s, float x, float y, int i, float k, float brown) =>
            FrArt.Ring(a, x, y, (9 + (i % 3) * 1.2f) * k, 3.2f * k * s.Coat, true, brown, i + 1, .55f);

        /// <summary>The plate on the result screen: a heap of rings, the dips beside.</summary>
        public static void Served(PixelCanvas a, OrState s, float cx, float cy)
        {
            EggplantArt.Plate(a, cx, cy, 64, 24);
            if (s.Plated > 0)
            {
                // Paper under the rings soaks up the last of the oil.
                FrArt.Towel(a, cx - 4, cy - 2, 70, 26, Mathf.Clamp01(1 - s.DrainMin) * .8f + .15f);
                for (int i = 0; i < 6; i++)
                {
                    Vector2 p = HeapAt(i, cx - 4, cy, 1.25f);
                    FriedRing(a, s, p.x, p.y, i, 1.25f, s.Brown);
                }
            }

            if (s.Sauce >= 1)
                FrArt.Dip(a, cx + 80, cy + 2, 3, 1);
            if (s.Sauce >= 2)
                FrArt.Dip(a, cx + 84, cy + 26, 4, 1);
        }

        /// <summary>A whole onion lying on its side: papery brown skin, or peeled white with its layer lines, cut across by <paramref name="cuts"/>.</summary>
        public static void Onion(PixelCanvas a, float cx, float cy, float rx, float ry, bool peeled, int cuts, bool trimmed = false, bool keepRoot = false)
        {
            for (int y = Mathf.FloorToInt(cy - ry - 4); y <= cy + ry + 1; y++)
            for (int x = Mathf.FloorToInt(cx - rx - 6); x <= cx + rx + 6; x++)
            {
                float u = (x + .5f - cx) / rx, v = (y + .5f - cy) / ry;
                float e = u * u + v * v;
                // The pointed top (right) and the root (left) stick out a little when it has its skin on.
                bool tip = !peeled && !trimmed && u > .9f && Mathf.Abs(v) < (1.25f - u) * .9f;
                bool root = (!peeled || keepRoot) && u < -.95f && u > -1.12f && Mathf.Abs(v) < .25f;
                if (e > 1.12f && !tip && !root)
                    continue;
                if (e > 1 && !tip && !root || tip && Mathf.Abs(v) > (1.25f - u) * .9f - .12f)
                {
                    a.Blend(x, y, KitchenArt.Out);
                    continue;
                }

                Color32 c;
                float light = .88f - v * .12f - u * .04f;
                if (root)
                    c = Hex("#8a6a4a");
                else if (!peeled)
                {
                    c = SkinBand(u, v) ? Hex("#8a4e22") : OnionRing.SkinC;
                    light += Hash(x, y * 3) < .1f ? .1f : 0;
                }
                else
                {
                    c = OnionRing.FleshC;
                    // The layers show as faint curved lines running end to end.
                    if (Mathf.Abs(Mathf.Repeat(v * Mathf.Sqrt(Mathf.Max(.05f, 1 - u * u)) * 5 + 50, 1) - .5f) < .07f)
                        c = Hex("#e2dcc0");
                    if (u > .8f)
                        c = Mix(c, Hex("#d8e0a0"), .4f);
                }

                a.Blend(x, y, Shade(c, light, x, y));
            }

            for (int j = 0; j < cuts; j++)
            {
                float u = .78f - j * (1.5f / 8);
                int x = Mathf.RoundToInt(cx + u * rx);
                float h = Mathf.Sqrt(Mathf.Max(0, 1 - u * u)) * ry;
                for (int y = Mathf.RoundToInt(cy - h + 1); y < cy + h; y++)
                {
                    a.Blend(x, y, KitchenArt.Out, .85f);
                    a.Blend(x + 1, y, Hex("#fbf8ec"));
                }
            }
        }

        private static bool SkinBand(float u, float v) => Mathf.Abs(Mathf.Repeat(v * Mathf.Sqrt(Mathf.Max(.05f, 1 - u * u)) * 4 + 40, 1) - .5f) < .06f;
    }

    // ====================================================================== 1. 양파 손질
    internal sealed class OrCutGame : OrGame
    {
        private static readonly Vector2 OnionAt = new Vector2(96, 116), RingsAt = new Vector2(212, 116), TowelAt = new Vector2(282, 100);

        public OrCutGame(KitchenContext k, OrState s) : base(k, s)
        {
            S.Reset();
            Add(new Phase
            {
                Key = "peel", Label = "껍질 벗기기", Max = 3, Lo = 1, Hi = 1, Zone = "1번", Sound = Sfx.Peel, Act = .5f,
                Set = v => S.Peel = v, Text = v => v >= 1 ? "벗겼어요" : "아직", Note = v => v < 1 ? "껍질째 썰었어요" : "속살까지 벗겨 링이 작아졌어요"
            });
            Add(new Phase
            {
                Key = "slice", Label = "1cm 두께로 썰기", Max = 11, Lo = 6, Hi = 8, Zone = "6~8번", Sound = Sfx.Tap, Act = .3f,
                Set = v => S.Slice = v, Text = v => $"{v:0}번 · " + (v < 6 ? "링이 너무 두꺼워요" : v <= 8 ? "1cm 링이에요" : "너무 얇아 부서져요"),
                Note = v => v < 6 ? "두껍게 썰어 속이 덜 익고 아삭해요" : "얇게 썰어 링이 끊어지고 타요"
            });
            Add(new Phase
            {
                Key = "sep", Label = "링 하나씩 떼어 내기", Max = 8, Lo = 4, Hi = 6, Zone = "4~6번", Sound = Sfx.Peel, Act = .35f,
                Set = v => S.Separate = v, Text = v => $"{v:0}번 · 링 {Mathf.Min(6, v) * 4:0}개",
                Note = v => v < 4 ? "덜 떼어 링이 붙은 채 튀겨져요" : "막 떼다가 링이 끊어졌어요"
            });
            Add(new Phase
            {
                Key = "dry", Label = "키친타월로 물기 닦기", Max = 6, Lo = 2, Hi = 3, Zone = "2~3번", Sound = Sfx.Tap, Act = .35f,
                Set = v => S.Dry = v, Text = v => $"{v:0}번", Note = v => v < 2 ? "물기가 남아 반죽이 미끄러져요" : "너무 문질러 링이 끊어졌어요"
            });
        }

        protected override string Hint => "껍질 1 → 썰기 6~8 → 분리 4~6 → 물기 2~3";
        protected override string GoodNote() => $"양파를 {S.Slice:0}번 썰어 링으로 떼어 내고 물기를 닦았어요";

        public override void Skip()
        {
            S.Peel = 1;
            S.Slice = 7;
            S.Separate = 5;
            S.Dry = 2;
        }

        /// <summary>Ring <c>j</c> of those taken apart: biggest first, scattered over the right of the board.</summary>
        private static Vector2 RingAt(int j) => RingsAt + new Vector2(((j % 4) - 1.5f) * 22 + (j / 4 % 2) * 9, (j / 4) * 9 - 14);

        public override void Art(PixelCanvas a)
        {
            a.Blit(Board, 18, 78);
            int cuts = Mathf.Min(8, Mathf.FloorToInt(S.Slice)), sep = Mathf.FloorToInt(Mathf.Min(6, S.Separate));
            // Slices still stacked as an onion until they are taken apart; then the sliced ends stand as discs.
            if (sep < 1)
                Onion(a, OnionAt.x, OnionAt.y, 40, 26, S.Peel >= 1, cuts);
            else
                for (int j = sep; j < 6; j++)
                    FrArt.Ring(a, OnionAt.x - 20 + j * 7, OnionAt.y + 4 - j * 2, 18 - j, 3, false, 0, j, .62f);
            if (S.Peel >= 1 && sep < 1)
                for (int j = 0; j < 7; j++)
                    a.FillRect(40 + j * 5, 150 + (j % 2), 4, 2, OnionRing.SkinC);
            for (int j = 0; j < sep * 4; j++)
            {
                Vector2 p = RingAt(j);
                FrArt.Ring(a, p.x, p.y, 13 - (j % 4) * 2.4f, 2.4f, false, 0, j, .55f);
                if (S.Dry < 2 && j % 3 == 0)
                    a.FillRect(p.x - 3, p.y - 2, 1, 1, Hex("#ffffff"));            // wet beads
            }

            FrArt.Towel(a, TowelAt.x, TowelAt.y, 30, 22, Mathf.Clamp01(S.Dry / 3f));
        }

        public override void ArtTop(PixelCanvas a)
        {
            if (Is("peel") && Acting)
                for (int i = 0; i < 2; i++)
                    a.Blit(HandDown, Mathf.Round(OnionAt.x - 30 + i * 40 + Mathf.Sin(T * Mathf.PI) * 6 * (i == 0 ? -1 : 1)), Mathf.Round(OnionAt.y - 30));
            if (Is("slice") && !Done)
            {
                int n = Mathf.Min(7, Mathf.FloorToInt(S.Slice));
                float u = .78f - n * (1.5f / 8), lift = Acting ? Mathf.Sin(T * Mathf.PI) * 10 : 12;
                Knife(a, OnionAt.x + u * 40 + 4, OnionAt.y - 20 - lift);
            }

            if (Is("sep") && Acting)
                a.Blit(HandDown, Mathf.Round(OnionAt.x - 8 + T * 30), Mathf.Round(OnionAt.y - 26 - Mathf.Sin(T * Mathf.PI) * 6));
            if (Is("dry") && Acting)
            {
                float x = RingsAt.x + Mathf.Sin(T * Mathf.PI * 2) * 14;
                FrArt.Towel(a, x, RingsAt.y - 6, 36, 22, .3f);
                a.Blit(HandDown, Mathf.Round(x - 8), Mathf.Round(RingsAt.y - 30 + Mathf.Sin(T * Mathf.PI) * 4));
            }

            if (Done || Acting)
                return;
            if (Is("peel") && S.Peel < 1)
                Arrow(a, OnionAt.x, OnionAt.y - 34);
            else if (Is("sep") && S.Separate < 1)
                Arrow(a, OnionAt.x, OnionAt.y - 34);
            else if (Is("dry") && S.Dry < 1)
                Arrow(a, TowelAt.x, TowelAt.y - 16);
        }
    }

    // ====================================================================== 2. 가루 계량
    internal sealed class OrDryGame : OrGame
    {
        private static readonly Vector2 BowlAt = new Vector2(150, 118), FlourAt = new Vector2(48, 148), StarchAt = new Vector2(214, 150), BpAt = new Vector2(244, 150),
            SaltAt = new Vector2(270, 150), PepperAt = new Vector2(296, 150);
        private static readonly Color32 StarchC = Hex("#fbfbf8");

        public OrDryGame(KitchenContext k, OrState s) : base(k, s)
        {
            Before(S, 2);
            S.Flour = S.Starch = S.Bp = S.Salt = S.Pepper = 0;
            One("flour", "밀가루 ½컵 (70g)", v => S.Flour = v, "½컵", Sfx.Pour, "밀가루를 넣지 않았어요", "밀가루가 많아 반죽이 되직해요");
            Add(new Phase
            {
                Key = "starch", Label = "전분 (큰술)", Max = 6, Lo = 3, Hi = 3, Zone = "3큰술 = 30g", Sound = Sfx.Grate, Act = .45f,
                Set = v => S.Starch = v, Text = v => $"{v:0}큰술 · {v * 10:0}g", Note = v => v < 3 ? "전분이 적어 덜 바삭해요" : "전분이 많아 딱딱해요"
            });
            One("bp", "베이킹파우더 ¼작은술", v => S.Bp = v, "¼작은술", Sfx.Salt, "베이킹파우더를 빠뜨려 튀김옷이 납작해요", "베이킹파우더가 많아 쓴맛이 나요");
            One("salt", "소금 ¼작은술", v => S.Salt = v, "¼작은술", Sfx.Salt, "소금을 빠뜨려 싱거워요", "소금이 많아 짜요");
            Add(new Phase
            {
                Key = "pepper", Label = "후추 (번)", Max = 5, Lo = 1, Hi = 2, Zone = "1~2번", Sound = Sfx.Salt, Act = .35f,
                Set = v => S.Pepper = v, Text = v => $"{v:0}번", Note = v => v < 1 ? "후추를 빠뜨렸어요" : "후추가 많아 매워요"
            });
        }

        private void One(string key, string label, Action<float> set, string zone, Sfx sound, string under, string over) =>
            Add(new Phase
            {
                Key = key, Label = label, Max = 3, Lo = 1, Hi = 1, Zone = zone, Sound = sound, Act = .55f,
                Set = set, Text = v => v >= 1 ? "넣었어요" : "아직", Note = v => v < 1 ? under : over
            });

        protected override string Hint => "밀가루 1 → 전분 3 → 베이킹파우더 1 → 소금 1 → 후추 1~2";
        protected override string GoodNote() => "밀가루 70g · 전분 30g · 베이킹파우더 · 소금 · 후추를 볼에 계량했어요";

        public override void Skip()
        {
            S.Flour = S.Bp = S.Salt = S.Pepper = 1;
            S.Starch = 3;
        }

        public override void Art(PixelCanvas a)
        {
            SteelBowl(a, BowlAt.x, BowlAt.y, 46, 16, 18, c => DryHeap(c, S, BowlAt.x, BowlAt.y + 2));
            if (!(Is("flour") && Acting))
                a.Blit(PuddingArt.Jug(S.Flour >= 1 ? 0 : .5f, FrArt.FlourC), FlourAt.x - 13, FlourAt.y - 30);
            a.Blit(PulledPorkArt.Jar(StarchC, Hex("#a8c0d8")), StarchAt.x - 7, StarchAt.y - 10);
            a.Blit(PulledPorkArt.Jar(Hex("#f0ece4"), Hex("#c84030")), BpAt.x - 7, BpAt.y - 10);
            if (!(Is("salt") && Acting))
                a.Blit(PulledPorkArt.Jar(Hex("#f4f4f0"), Hex("#c8c8c8")), SaltAt.x - 7, SaltAt.y - 10);
            if (!(Is("pepper") && Acting))
                a.Blit(PulledPorkArt.Jar(Hex("#2e2622"), Hex("#2a2a2a")), PepperAt.x - 7, PepperAt.y - 10);
        }

        /// <summary>The dry mix in the bowl: a heap of flour, a whiter mound of starch beside it, specks of salt and pepper.</summary>
        public static void DryHeap(PixelCanvas c, OrState s, float cx, float cy)
        {
            if (s.Flour > 0)
                BnArt.Heap(c, cx - 6, cy, 22, 7, FrArt.FlourC, Hex("#d8d0c0"), 1, 3);
            if (s.Starch > 0)
                BnArt.Heap(c, cx + 14, cy - 1, 6 + Mathf.Min(6, s.Starch) * 2, 3 + Mathf.Min(6, s.Starch), StarchC, Hex("#dcdcd8"), 1, 5);
            if (s.Bp > 0)
                c.Ellipse(cx - 12, cy - 3, 3, 1.5f, Hex("#ffffff"));
            for (int j = 0; j < s.Salt * 8; j++)
                c.FillRect(Mathf.Round(cx - 4 + Hash(j, 3) * 10), Mathf.Round(cy - 4 + Hash(3, j) * 4), 1, 1, Hex("#ffffff"));
            for (int j = 0; j < s.Pepper * 8; j++)
                c.FillRect(Mathf.Round(cx - 16 + Hash(j, 7) * 30), Mathf.Round(cy - 5 + Hash(7, j) * 6), 1, 1, Hex("#2e2622"));
        }

        public override void ArtTop(PixelCanvas a)
        {
            Vector2 into = new Vector2(BowlAt.x, BowlAt.y - 6);
            if (Is("flour") && Acting)
            {
                float r = -1.8f * Mathf.Sin(Mathf.Min(1, T * 1.5f) * Mathf.PI * .5f);
                a.BlitRotated(PuddingArt.Jug(.5f - .5f * T, FrArt.FlourC), into.x - 26, into.y - 30, r, -13, -17);
                if (T > .3f)
                    for (int i = 0; i < 14; i++)
                        a.FillRect(Mathf.Round(into.x - 14 + Hash(i, 5) * 6), Mathf.Round(into.y - 18 + Mathf.Repeat(K.Time * 50 + i * 3, 18)), 2, 1, FrArt.FlourC);
            }

            if ((Is("starch") || Is("bp")) && Acting)
            {
                bool starch = Is("starch");
                Vector2 from = starch ? StarchAt : BpAt;
                float t = T, k = Mathf.Min(1, t * 1.6f);
                float x = Mathf.Lerp(from.x, into.x + 14, k), y = Mathf.Lerp(from.y - 14, into.y - 8, k) - Mathf.Sin(k * Mathf.PI) * 20;
                DongpoArt.Spoon(a, x, y, starch ? StarchC : Hex("#f0ece4"), t > .65f ? 1 : 0, true);
            }

            if ((Is("salt") || Is("pepper")) && Acting)
            {
                bool salt = Is("salt");
                a.BlitRotated(PulledPorkArt.Jar(salt ? Hex("#f4f4f0") : Hex("#2e2622"), salt ? Hex("#c8c8c8") : Hex("#2a2a2a")), into.x + 4, 70 + Mathf.Sin(T * Mathf.PI * 2) * 3, 2.6f, -7, -10);
            }

            if (Done || Acting)
                return;
            if (Is("flour") && S.Flour < 1)
                Arrow(a, FlourAt.x, FlourAt.y - 36);
            else if (Is("starch") && S.Starch < 1)
                Arrow(a, StarchAt.x, StarchAt.y - 16);
            else if (Is("bp") && S.Bp < 1)
                Arrow(a, BpAt.x, BpAt.y - 16);
            else if (Is("salt") && S.Salt < 1)
                Arrow(a, SaltAt.x, SaltAt.y - 16);
            else if (Is("pepper") && S.Pepper < 1)
                Arrow(a, PepperAt.x, PepperAt.y - 16);
        }
    }

    // ====================================================================== 3. 탄산수
    internal sealed class OrSodaGame : OrGame
    {
        private static readonly Vector2 CupAt = new Vector2(126, 128), BowlAt = new Vector2(250, 132);
        private const float CupW = 34, CupH = 56, CupMax = 200;

        public OrSodaGame(KitchenContext k, OrState s) : base(k, s)
        {
            Before(S, 3);
            S.Soda = S.Poured = 0;
            Add(new Phase
            {
                Key = "soda", Label = "차가운 탄산수 (ml)", Kind = PhaseKind.Hold, Max = 170, Lo = 100, Hi = 120, Rate = 30, Zone = "110ml", Sound = Sfx.Pour,
                Weight = 2, Mid = 80, Far = 50, Set = v => S.Soda = v,
                Text = v => $"{v:0}ml · " + (v < 100 ? "반죽이 되직해요" : v <= 120 ? "딱 좋아요" : "반죽이 묽어요"),
                Note = v => v < 100 ? "탄산수가 적어 반죽이 두껍고 무거워요" : "탄산수가 많아 반죽이 묽어 링에 안 붙어요"
            });
            Add(new Phase
            {
                Key = "pour", Label = "볼에 붓기", Kind = PhaseKind.Anim, Dur = 1.2f, Graded = false,
                Set = v => S.Poured = v, Text = v => v < 1 ? "붓는 중" : "부었어요"
            });
        }

        protected override string Hint => "누르고 있다가 110ml에서 떼기";
        protected override string GoodNote() => $"차가운 탄산수 {S.Soda:0}ml를 가루에 부었어요";

        public override void Skip()
        {
            S.Soda = 110;
            S.Poured = 1;
        }

        public override void Art(PixelCanvas a)
        {
            SteelBowl(a, BowlAt.x, BowlAt.y, 42, 15, 16, c =>
            {
                OrDryGame.DryHeap(c, S, BowlAt.x, BowlAt.y + 2);
                if (S.Poured > 0)
                    Batter(c, S, BowlAt.x, BowlAt.y + 2, 30, 9, Mathf.Clamp01(S.Poured), 0, K.Time);
            });
            if (!Is("pour"))
                Cup(a, CupAt.x, CupAt.y, Past("pour") ? 0 : S.Soda, K.Time, 0);
        }

        /// <summary>A tall clear measuring cup with ticks every 10ml (longer every 50ml), filled with fizzing soda water.</summary>
        public static void Cup(PixelCanvas a, float cx, float bottom, float ml, float time, float tilt)
        {
            float x0 = Mathf.Round(cx - CupW / 2), y0 = Mathf.Round(bottom - CupH);
            float level = Mathf.Clamp01(ml / CupMax) * (CupH - 4);
            a.FillRect(x0 + 3, bottom + 1, CupW, 3, Rgba(0, 0, 0, .3f));
            a.FillRect(x0 - 1, y0 - 1, CupW + 2, 1, KitchenArt.Out);
            a.FillRect(x0 - 1, y0 + CupH, CupW + 2, 1, KitchenArt.Out);
            a.FillRect(x0 - 1, y0, 1, CupH, KitchenArt.Out);
            a.FillRect(x0 + CupW, y0, 1, CupH, KitchenArt.Out);
            a.FillRect(x0, y0, CupW, CupH, Rgba(236, 246, 250, .35f));
            a.FillRect(x0, y0, 1, CupH, Hex("#ffffff"), .5f);
            for (int y = 0; y < level; y++)
            for (int x = 1; x < CupW - 1; x++)
            {
                int px = (int)x0 + x, py = Mathf.RoundToInt(bottom - 2 - y);
                float light = .8f - x / CupW * .12f + (y > level - 1.5f ? .15f : 0);
                a.Blend(px, py, Shade(OnionRing.SodaC, light, px, py), .75f);
            }

            // Bubbles rising.
            for (int i = 0; i < 10 && level > 3; i++)
            {
                float t = Mathf.Repeat(time * (.6f + Hash(i, 3) * .6f) + Hash(3, i), 1);
                a.FillRect(Mathf.Round(x0 + 4 + Hash(i, 9) * (CupW - 8)), Mathf.Round(bottom - 3 - t * (level - 2)), 1, 1, Hex("#ffffff"));
            }

            for (int m = 10; m <= 190; m += 10)
            {
                float y = Mathf.Round(bottom - 2 - m / CupMax * (CupH - 4));
                a.FillRect(x0 + 1, y, m % 50 == 0 ? 9 : 4, 1, m % 50 == 0 ? Hex("#3a4a50") : Hex("#6a7a80"));
                if (m == 110)
                    a.FillRect(x0 + 1, y, 12, 1, Hex("#d83a2a"));
            }

            a.FillRect(x0 + CupW - 4, y0 + 3, 1, CupH - 8, Hex("#ffffff"), .6f);
            // Handle on the right.
            a.FillRect(x0 + CupW + 1, y0 + 10, 7, 3, KitchenArt.Out);
            a.FillRect(x0 + CupW + 6, y0 + 10, 3, 26, KitchenArt.Out);
            a.FillRect(x0 + CupW + 1, y0 + 33, 7, 3, KitchenArt.Out);
        }

        /// <summary>The batter in a bowl: soda pooled over the flour at first, lumpy once stirred a little, smooth and flat when overmixed.</summary>
        public static void Batter(PixelCanvas c, OrState s, float cx, float cy, float rx, float ry, float amount, float mix, float time)
        {
            if (amount <= 0)
                return;
            float m = Mathf.Clamp01(mix / 4f), over = Mathf.Clamp01((mix - 5) / 3f);
            for (int y = Mathf.FloorToInt(cy - ry); y <= cy + ry; y++)
            for (int x = Mathf.FloorToInt(cx - rx); x <= cx + rx; x++)
            {
                float u = (x + .5f - cx) / rx, v = (y + .5f - cy) / ry;
                if (u * u + v * v > amount)
                    continue;
                Color32 col;
                float light;
                if (m <= 0)
                {
                    // Clear soda over a dry heap, fizzing.
                    bool dry = Vn(x / 3f, y / 2f) > .55f;
                    col = dry ? FrArt.FlourC : Mix(FrArt.FlourC, OnionRing.SodaC, .6f);
                    light = dry ? .9f : .78f;
                }
                else
                {
                    bool lump = over <= 0 && Vn(x / 2.2f + 5, y / 1.6f) > .62f + m * .1f;
                    col = lump ? Hex("#fbf8ee") : FrArt.BatterC;
                    light = .82f + (lump ? .1f : 0) + (Vn(x / 3f + time * .4f, y / 2f) > .75f ? .1f * (1 - over) : 0) + over * .04f;
                }

                c.Blend(x, y, Shade(col, light - v * .06f, x, y));
            }

            for (int i = 0; i < 6 * (1 - over); i++)
            {
                float t = Mathf.Repeat(time * .8f + Hash(i, 13), 1);
                if (t < .5f)
                    c.FillRect(Mathf.Round(cx - rx * .6f + Hash(i, 2) * rx * 1.2f), Mathf.Round(cy - ry * .5f + Hash(2, i) * ry), 1, 1, Hex("#ffffff"));
            }
        }

        public override void ArtTop(PixelCanvas a)
        {
            if (Is("soda") && !Done)
            {
                // The soda bottle tipped over the cup while held, upright beside it otherwise.
                bool pour = Holding;
                float r = pour ? -2.1f : 0;
                a.BlitRotated(SodaBottle, pour ? CupAt.x + 30 : CupAt.x + 44, pour ? CupAt.y - CupH - 14 : CupAt.y - 2, r, -6, -36);
                if (pour)
                    for (float y = CupAt.y - CupH - 6; y < CupAt.y - 2 - S.Soda / CupMax * (CupH - 4); y++)
                        a.FillRect(Mathf.Round(CupAt.x + 4), y, 2, 1, Mix(OnionRing.SodaC, Hex("#ffffff"), .3f), .8f);
            }

            if (Is("pour") && !Done)
            {
                float t = Mathf.Clamp01(V("pour"));
                float x = Mathf.Lerp(CupAt.x, BowlAt.x - 30, Mathf.Min(1, t * 2)), y = Mathf.Lerp(CupAt.y, BowlAt.y - 14, Mathf.Min(1, t * 2));
                Cup(a, x, y, S.Soda * (1 - Mathf.Clamp01((t - .45f) / .55f)), K.Time, 0);
                if (t > .45f && t < .98f)
                    for (float yy = y - 30; yy < BowlAt.y; yy++)
                        a.FillRect(Mathf.Round(x + 20), yy, 2, 1, OnionRing.SodaC, .8f);
            }
        }

        private static PixelSprite sodaBottle;

        /// <summary>A plain clear-green glass bottle of soda water (no label), bubbles inside.</summary>
        private static PixelSprite SodaBottle => sodaBottle ??= Make(14, 40, (x, y) =>
        {
            float cx = 6.5f;
            float half = y < 6 ? 2.5f : y < 14 ? 2.5f + (y - 6) * .5f : 6.5f;
            if (Mathf.Abs(x + .5f - cx - .5f) > half)
                return None;
            if (y < 3)
                return Hex("#4a8ab8");                                          // the cap
            bool edge = Mathf.Abs(x + .5f - cx - .5f) > half - 1.2f || y > 38;
            if (edge)
                return Hex("#4a7a62");
            if (Hash(x * 5, y * 3) < .06f)
                return Hex("#ffffff");
            return x < 5 ? Hex("#c8ecd8") : Hex("#a8d8c0");
        }, KitchenArt.Out);
    }

    // ====================================================================== 4. 섞고 데우기
    internal sealed class OrHeatGame : OrGame
    {
        private static readonly Vector2 BowlAt = new Vector2(266, 148);

        public OrHeatGame(KitchenContext k, OrState s) : base(k, s)
        {
            Before(S, 4);
            S.Mix = S.B.Fire = S.B.Heat = 0;
            Add(new Phase
            {
                Key = "fire", Label = "중불 켜기", Max = 3, Lo = 1, Hi = 1, Zone = "중불", Sound = Sfx.Tick, Act = .3f,
                Set = v => S.B.Fire = v, Text = v => v <= 0 ? "꺼짐" : v < 2 ? "중불" : "센불",
                Note = v => v < 1 ? "불을 켜지 않았어요" : "센불로 올려 기름이 금세 너무 뜨거워져요"
            });
            Add(new Phase
            {
                Key = "mix", Label = "가볍게 섞기", Max = 9, Lo = 3, Hi = 5, Zone = "3~5번", Sound = Sfx.Stir, Act = .35f,
                Set = v => S.Mix = v, Text = v => $"{v:0}번 · " + (v < 3 ? "가루가 남았어요" : v <= 5 ? "덩어리가 조금 남게" : "너무 섞어 끈기가 생겨요"),
                Note = v => v < 3 ? "덜 섞어 가루가 그대로 묻어나요" : "너무 섞어 글루텐이 생겨 튀김옷이 질겨요"
            });
            Add(new Phase
            {
                Key = "heat", Label = "기름 온도 (℃)", Kind = PhaseKind.Timed, Max = 12, Lo = FrArt.HeatLo, Hi = FrArt.HeatHi, Rate = .8f, Zone = "170~175℃",
                Sound = Sfx.Tick, Weight = 2, Shout = "170℃!", Set = v => S.B.Heat = v,
                Text = v => $"{FrArt.Temp(v):0}℃ · " + FrArt.TempOf(FrArt.Temp(v)),
                Note = v => v < FrArt.HeatLo ? "기름이 덜 데워져 튀김이 기름을 먹어요" : "기름이 너무 뜨거워 겉만 타요"
            });
        }

        protected override string Hint => "중불 1 → 섞기 3~5 → 170~175℃에 누르기";
        protected override string GoodNote() => $"반죽을 {S.Mix:0}번만 가볍게 섞고 기름을 {S.B.Temp:0}℃로 맞췄어요";

        public override void Skip()
        {
            S.Mix = 4;
            S.B.Fire = 1;
            S.B.Heat = 6;
        }

        public override void Art(PixelCanvas a)
        {
            // While the batter is mixed the oil is already warming on the flame.
            float warm = S.B.Fire > 0 ? (Reached("heat") ? S.B.Temp : FrArt.Temp(Mathf.Min(2.5f, S.Mix * .4f))) : 20;
            FrArt.Pot(a, PotC.x, PotC.y, FrHeatGame.Rx, FrHeatGame.Ry, FrHeatGame.Depth, warm, S.B.Fire > 0, K.Time, (c, ly, lr, lry) =>
            {
                if (warm > 120)
                    EggplantArt.Fizz(c, PotC.x, ly, lr * .5f, lry * .5f, Mathf.Clamp01((warm - 120) / 60), K.Time, 3);
                if (warm > 186)
                    JokbalTacoArt.Steam(c, PotC.x - 24, ly - 26, 50, Mathf.Clamp01((warm - 186) / 10), K.Time);
            });
            KimchiJeonArt.Knob(a, KnobAt.x, KnobAt.y, S.B.Fire > 0 ? Mathf.RoundToInt(1 + S.B.Fire) : 0);
            SteelBowl(a, BowlAt.x, BowlAt.y, 34, 12, 13, c => OrSodaGame.Batter(c, S, BowlAt.x, BowlAt.y + 1, 26, 8, 1, S.Mix, K.Time));
        }

        public override void ArtTop(PixelCanvas a)
        {
            if (Is("mix") && !Done)
            {
                float sw = Acting ? Mathf.Sin(T * Mathf.PI * 2) * 9 : 0;
                RamenArt.Chopsticks(a, BowlAt.x + 24 + sw, BowlAt.y - 36, BowlAt.x + sw * .6f, BowlAt.y);
            }

            if (Done || Acting)
                return;
            if (Is("fire") && S.B.Fire < 1)
                Arrow(a, KnobAt.x, KnobAt.y - 14);
        }
    }

    // ====================================================================== 5. 튀기기
    internal sealed class OrFryGame : OrGame
    {
        private static readonly Vector2 RawAt = new Vector2(278, 92), BowlAt = new Vector2(266, 148), RackAt = new Vector2(266, 148);

        public OrFryGame(KitchenContext k, OrState s) : base(k, s)
        {
            Before(S, 5);
            S.Dipped = S.FryMin = S.Lifted = 0;
            Add(new Phase
            {
                Key = "dip", Label = "반죽 입혀 넣기", Max = 8, Lo = 6, Hi = 6, Zone = "6개", Sound = Sfx.Sizzle, Act = .45f,
                Set = v => S.Dipped = v, Text = v => $"{Mathf.Min(6, v):0} / 6개" + (v > 6 ? " · 너무 많이 넣어 온도가 떨어져요" : ""),
                Note = v => v < 6 ? "링을 다 넣지 않았어요" : "한 번에 너무 많이 넣어 기름 온도가 떨어졌어요"
            });
            Add(new Phase
            {
                Key = "fry", Label = "튀기기", Kind = PhaseKind.Timed, Max = 5, Lo = 2, Hi = 3, Rate = .35f, Zone = "2~3분", Sound = Sfx.Tick,
                Weight = 2, Shout = "노릇해요!", Set = v => S.FryMin = v,
                Text = v => RmState.Mmss(v) + " · " + (v < 1.2f ? "하얀 반죽이에요" : v < 2 ? "색이 나기 시작해요" : v <= 3 ? "노릇하고 바삭해요" : "갈색으로 타요"),
                Note = v => v < 2 ? "덜 튀겨 반죽이 눅눅해요" : "너무 오래 튀겨 탔어요"
            });
            Add(new Phase
            {
                Key = "lift", Label = "망에 건지기", Kind = PhaseKind.Anim, Dur = 1.2f, Graded = false,
                Set = v => S.Lifted = v, Text = v => v < 1 ? "건지는 중" : "건졌어요"
            });
        }

        protected override string Hint => "링 6개 넣기 → 2~3분에 누르기 → 건지기";
        protected override string GoodNote() => $"{S.B.Temp:0}℃ 기름에 링 6개를 {RmState.Mmss(S.FryMin)} 튀겼어요";

        public override void Skip()
        {
            S.Dipped = 6;
            S.FryMin = 2.5f;
            S.Lifted = 1;
        }

        private static Vector2 InPot(int i, float ly) => new Vector2(PotC.x - 32 + (i % 3) * 32 + (i / 3) * 6, ly - 5 + (i / 3) * 10);

        private float ShownTemp => S.B.Temp - 12 * Mathf.Min(1, S.Dipped / 6f) + Mathf.Min(12 * Mathf.Min(1, S.Dipped / 6f), S.FryMin * 10);

        public override void Art(PixelCanvas a)
        {
            bool lifting = Reached("lift");
            FrArt.Pot(a, PotC.x, PotC.y, FrHeatGame.Rx, FrHeatGame.Ry, FrHeatGame.Depth, ShownTemp, true, K.Time, (c, ly, lr, lry) =>
            {
                if (lifting)
                    return;
                for (int i = 0; i < Mathf.Min(6, Mathf.FloorToInt(S.Dipped)); i++)
                {
                    Vector2 p = InPot(i, ly);
                    c.Ellipse(p.x + 1, p.y + 2, 13, 5, Rgba(110, 50, 0, .3f));
                    FriedRing(c, S, p.x, p.y, i, 1, S.Brown);
                    EggplantArt.Fizz(c, p.x, p.y, 13, 6, 1.2f - Mathf.Clamp01(S.FryMin / 3f) * .5f, K.Time, i + 2);
                }
            });
            KimchiJeonArt.Knob(a, KnobAt.x, KnobAt.y, 2);
            if (Reached("fry"))
                TacoGame.Clock(a, ClockAt.x, ClockAt.y, S.FryMin);
            if (!lifting)
            {
                EggplantArt.Plate(a, RawAt.x, RawAt.y + 2, 28, 11);
                int left = 6 - Mathf.FloorToInt(S.Dipped) - (Is("dip") && Acting ? 1 : 0);
                for (int j = 0; j < left; j++)
                    FrArt.Ring(a, RawAt.x - 8 + (j % 3) * 8, RawAt.y + 2 - (j / 3) * 4 - (j % 3), 9 + (j % 3) * 1.2f, 2.4f, false, 0, j, .55f);
                SteelBowl(a, BowlAt.x, BowlAt.y, 34, 12, 13, c => OrSodaGame.Batter(c, S, BowlAt.x, BowlAt.y + 1, 26, 8, 1 - Mathf.Min(6, S.Dipped) * .08f, S.Mix, K.Time));
            }
            else
            {
                ToastCookieArt.Rack(a, RackAt.x, RackAt.y, 70, 26);
                if (S.Lifted >= 1 || !Is("lift"))
                    for (int i = 0; i < 6; i++)
                    {
                        Vector2 p = HeapAt(i, RackAt.x, RackAt.y - 2, .85f);
                        FriedRing(a, S, p.x, p.y, i, .85f, S.Brown);
                    }
            }
        }

        public override void ArtTop(PixelCanvas a)
        {
            if (Is("dip") && Acting)
            {
                int i = Mathf.Min(5, Mathf.FloorToInt(S.Dipped));
                Surfaces(out float ly);
                Vector2 to = InPot(i, ly), mid = BowlAt + new Vector2(0, -6);
                float t = T;
                // Raw ring into the batter, then dripping into the oil.
                Vector2 p = t < .45f ? Vector2.Lerp(RawAt, mid, t / .45f) : Vector2.Lerp(mid, to, (t - .45f) / .55f);
                p.y -= Mathf.Sin(t < .45f ? t / .45f * Mathf.PI : (t - .45f) / .55f * Mathf.PI) * 16;
                FrArt.Ring(a, p.x, p.y, 9 + (i % 3) * 1.2f, t < .4f ? 2.4f : 3.2f * S.Coat, t >= .4f, 0, i, .55f);
                if (t > .45f)
                    a.FillRect(Mathf.Round(p.x), Mathf.Round(p.y + 6 + Mathf.Repeat(K.Time * 30, 6)), 1, 2, FrArt.BatterC);
                RamenArt.Chopsticks(a, p.x + 24, p.y - 28, p.x + 4, p.y - 4);
            }

            if (Is("lift") && !Done)
            {
                float t = Mathf.Clamp01(V("lift"));
                Surfaces(out float ly);
                for (int i = 0; i < 6; i++)
                {
                    Vector2 from = InPot(i, ly), to = HeapAt(i, RackAt.x, RackAt.y - 2, .85f);
                    float x = Mathf.Lerp(from.x, to.x, t), y = Mathf.Lerp(from.y, to.y, t) - Mathf.Sin(t * Mathf.PI) * 26;
                    FriedRing(a, S, x, y, i, .9f, S.Brown);
                }
            }

            if (Done || Acting)
                return;
            if (Is("dip") && S.Dipped < 6)
                Arrow(a, RawAt.x, RawAt.y - 16);
        }

        private static void Surfaces(out float ly) =>
            FrArt.Surface(PotC.x, PotC.y, FrHeatGame.Rx, FrHeatGame.Ry, FrHeatGame.Depth, .72f, out ly, out _, out _);
    }

    // ====================================================================== 6. 기름 빼고 담기
    internal sealed class OrServeGame : OrGame
    {
        private static readonly Vector2 RackAt = new Vector2(78, 108), PlateAt = new Vector2(180, 112), KetchupAt = new Vector2(270, 150),
            MayoAt = new Vector2(294, 150), DipAt = new Vector2(250, 106), Dip2At = new Vector2(270, 126);

        public OrServeGame(KitchenContext k, OrState s) : base(k, s)
        {
            Before(S, 6);
            S.DrainMin = S.Plated = S.Sauce = 0;
            Add(new Phase
            {
                Key = "drain", Label = "기름 빼기", Kind = PhaseKind.Timed, Max = 2, Lo = .5f, Hi = 1, Rate = .2f, Zone = "30초~1분", Sound = Sfx.Tick,
                Shout = "바삭해요!", Set = v => S.DrainMin = v,
                Text = v => RmState.Mmss(v) + " · " + (v < .5f ? "기름이 뚝뚝 떨어져요" : v <= 1 ? "기름이 빠져 바삭해요" : "식어서 눅눅해져요"),
                Note = v => v < .5f ? "기름을 덜 빼 접시가 번들번들해요" : "너무 오래 두어 식고 눅눅해졌어요"
            });
            Add(new Phase
            {
                Key = "plate", Label = "접시에 쌓기", Max = 3, Lo = 1, Hi = 1, Zone = "1번", Sound = Sfx.Plop, Act = .7f,
                Set = v => S.Plated = v, Text = v => v >= 1 ? "쌓았어요" : "아직", Note = v => v < 1 ? "망에 그대로 두었어요" : "다시 옮겨 담다 튀김옷이 부서졌어요"
            });
            Add(new Phase
            {
                Key = "sauce", Label = "케첩 · 마요 (선택)", Max = 4, Lo = 0, Hi = 2, Zone = "0~2가지", Sound = Sfx.Pour, Act = .55f,
                Set = v => S.Sauce = v, Text = v => v < 1 ? "없이 담백하게" : v < 2 ? "케첩" : v < 3 ? "케첩 · 마요" : "소스가 넘쳐요",
                Note = v => "소스를 너무 많이 짜 링이 눅눅해요"
            });
        }

        protected override string Hint => "30초~1분에 누르기 → 담기 1 → 소스 0~2";
        protected override string GoodNote() => $"{RmState.Mmss(S.DrainMin)} 기름을 빼고 접시에 쌓았어요" + (S.Sauce >= 1 ? " · 소스 곁들임" : "");

        public override void Skip()
        {
            S.DrainMin = .75f;
            S.Plated = 1;
        }

        public override void Art(PixelCanvas a)
        {
            ToastCookieArt.Rack(a, RackAt.x, RackAt.y, 84, 34);
            // A tray under the rack catches the drips.
            if (S.Plated < 1 && !(Is("plate") && Acting))
            {
                for (int i = 0; i < 6; i++)
                {
                    Vector2 p = HeapAt(i, RackAt.x, RackAt.y - 2, 1.05f);
                    FriedRing(a, S, p.x, p.y, i, 1.05f, S.Brown);
                }

                float drip = 1 - Mathf.Clamp01(S.DrainMin / .6f);
                for (int d = 0; d < 6 * drip; d++)
                    a.FillRect(Mathf.Round(RackAt.x - 30 + d * 12), Mathf.Round(RackAt.y + 12 + Mathf.Repeat(K.Time * 24 + d * 3, 8)), 1, 2, FrArt.OilC);
                if (Reached("drain"))
                    JokbalTacoArt.Steam(a, RackAt.x - 20, RackAt.y - 30, 40, .3f + drip * .4f, K.Time);
            }

            if (Reached("drain"))
                TacoGame.Clock(a, ClockAt.x, ClockAt.y, S.DrainMin);
            EggplantArt.Plate(a, PlateAt.x, PlateAt.y, 50, 19);
            if (S.Plated >= 1)
            {
                FrArt.Towel(a, PlateAt.x - 2, PlateAt.y - 2, 56, 20, Mathf.Clamp01(1 - S.DrainMin) * .8f + .15f);
                for (int i = 0; i < 6; i++)
                {
                    Vector2 p = HeapAt(i, PlateAt.x - 2, PlateAt.y, 1);
                    FriedRing(a, S, p.x, p.y, i, 1, S.Brown);
                }
            }

            FrArt.Dip(a, DipAt.x, DipAt.y, 3, S.Sauce >= 1 ? 1 : 0);
            FrArt.Dip(a, Dip2At.x, Dip2At.y, 4, S.Sauce >= 2 ? 1 : 0);
            if (!(Is("sauce") && Acting && S.Sauce < 1))
                a.Blit(Squeeze(true), KetchupAt.x - 6, KetchupAt.y - 26);
            if (!(Is("sauce") && Acting && S.Sauce >= 1 && S.Sauce < 2))
                a.Blit(Squeeze(false), MayoAt.x - 6, MayoAt.y - 26);
        }

        public override void ArtTop(PixelCanvas a)
        {
            if (Is("plate") && Acting)
            {
                float t = T;
                for (int i = 0; i < 6; i++)
                {
                    Vector2 from = HeapAt(i, RackAt.x, RackAt.y - 2, 1.05f), to = HeapAt(i, PlateAt.x - 2, PlateAt.y, 1);
                    float x = Mathf.Lerp(from.x, to.x, t), y = Mathf.Lerp(from.y, to.y, t) - Mathf.Sin(t * Mathf.PI) * 22;
                    FriedRing(a, S, x, y, i, 1, S.Brown);
                }

                { float tx = Mathf.Lerp(RackAt.x, PlateAt.x, t), ty = Mathf.Lerp(RackAt.y, PlateAt.y, t) - Mathf.Sin(t * Mathf.PI) * 22 - 4; BlArt.Tongs(a, tx + 30, ty - 26, tx + 4, ty, .3f); }
            }

            if (Is("sauce") && Acting && S.Sauce < 2)
            {
                bool ketchup = S.Sauce < 1;
                Vector2 to = ketchup ? DipAt : Dip2At;
                float r = -2.6f * Mathf.Sin(Mathf.Min(1, T * 1.5f) * Mathf.PI * .5f);
                a.BlitRotated(Squeeze(ketchup), to.x + 4, to.y - 22, r, -6, -24);
                if (T > .35f)
                    for (float y = to.y - 14; y < to.y; y++)
                        a.FillRect(Mathf.Round(to.x + 1), y, 2, 1, ketchup ? Hex("#c8281a") : Hex("#f6f0d0"));
            }

            if (Done || Acting)
                return;
            if (Is("plate") && S.Plated < 1)
                Arrow(a, RackAt.x, RackAt.y - 22);
        }

        private static PixelSprite ketchupB, mayoB;

        /// <summary>A plain squeeze bottle: red for ketchup, cream for mayo, with a pointed cap and no label.</summary>
        public static PixelSprite Squeeze(bool ketchup)
        {
            if (ketchup ? ketchupB != null : mayoB != null)
                return ketchup ? ketchupB : mayoB;
            Color32 body = ketchup ? Hex("#c8281a") : Hex("#f6f0d0"), dark = ketchup ? Hex("#8a1a10") : Hex("#d8cca0"), cap = ketchup ? Hex("#f4f4ee") : Hex("#d84a2a");
            PixelSprite s = Make(14, 30, (x, y) =>
            {
                float cx = 6.5f, d = Mathf.Abs(x + .5f - cx - .5f);
                if (y < 3)
                    return d < 1 ? cap : None;
                if (y < 8)
                    return d < 1 + (y - 3) * .8f ? cap : None;
                if (d > 5.5f)
                    return None;
                return d > 4.3f || y > 28 ? dark : x < 5 ? Mix(body, Hex("#ffffff"), .25f) : body;
            }, KitchenArt.Out);
            if (ketchup)
                ketchupB = s;
            else
                mayoB = s;
            return s;
        }
    }
}
