using System;
using System.Collections.Generic;
using UnityEngine;
using static FantasyClinaryArk.Px;

namespace FantasyClinaryArk
{
    /// <summary>
    /// One A21 육전 with 참나물 무침 as it is being made. The source gives 계란 3~4개, 설탕 · 소금 · 후추 한꼬집 and every
    /// 무침 seasoning (식초 3, 매실청 2, 고추가루 1, 고추장 0.5, 올리고당 1, 다진마늘 0.5, 액젓 1큰술) and 6~8cm. It does
    /// not give how much meat, flour, oil or 참나물, or how hot the oil is ("어느정도"), so those are decided: 8장,
    /// 트레이 바닥을 덮을 만큼, 1~1.5cm, 160~175℃, 한 줌.
    /// </summary>
    internal sealed class YukjeonState
    {
        public const int Slices = 8;
        public float TrayFlour = 1, Beat = 1;
        public int Eggs = 3;
        public float Sugar = 1, Salt = 1, Pepper = 1;
        public float[] Flour = Fill(.8f), Egg = Fill(.8f);
        public float Oil = 1.25f, Temp = 168;
        public float SideA = .9f, SideB = .9f, Again = .2f;
        public int Placed = Slices;
        public float[] Sauce = { 3, 2, 1, .5f, 1, .5f, 1 };
        public float SauceMix = 1, Washed = 1, Toss = 1;
        public List<float> Pieces = new List<float> { 7, 7, 8 };
        public Action Changed;

        public static readonly string[] SauceNames = { "식초", "매실청", "고추가루", "고추장", "올리고당", "다진마늘", "액젓" };
        public static readonly float[] SauceTarget = { 3, 2, 1, .5f, 1, .5f, 1 };

        private static float[] Fill(float v)
        {
            var a = new float[Slices];
            for (int i = 0; i < Slices; i++)
                a[i] = v;
            return a;
        }

        public float Seasoned => Mathf.Clamp01((Sugar + Salt + Pepper) / 3f);
        public float Red => Mathf.Clamp01((Sauce[2] + Sauce[3] * 2) / 2f);

        public BeefLook Look(int i, float fry) => new BeefLook { Season = Seasoned, Flour = Flour[i], Egg = Egg[i], Fry = fry };

        public void Reset()
        {
            TrayFlour = Beat = 0;
            Eggs = 0;
            Sugar = Salt = Pepper = 0;
            Flour = Fill(0);
            Egg = Fill(0);
            Oil = Temp = 0;
            SideA = SideB = Again = 0;
            Placed = 0;
            Sauce = new float[7];
            SauceMix = Washed = Toss = 0;
            Pieces = new List<float>();
            Changed?.Invoke();
        }

        /// <summary>The result card's one line: the few amounts that make this dish. It has to fit the card (the sim measures it).</summary>
        public string Summary() =>
            $"계란 {Eggs}개 · 기름 {Oil:0.##}cm {Temp:0}℃ · 무침 양념 {Array.FindAll(Sauce, v => v > 0).Length}가지";
    }

    /// <summary>
    /// A21 육전 played the way the recipe is made: 밀가루 · 계란 트레이 → 한 면에 설탕 · 소금 · 후추 한꼬집 → 밀가루 →
    /// 계란물 → 기름 많이, 어느 정도 달구기 → 노릇하면 뒤집고, 다시 노릇하면 한 번 더 뒤집어 굽다가 꺼내기 → 참나물 무침
    /// 양념 섞기 → 참나물 씻어 6~8cm로 잘라 버무리기.
    /// </summary>
    internal static class Yukjeon
    {
        public static PotatoKitchen.CustomCourse Course(Recipe recipe)
        {
            var s = new YukjeonState();
            var course = new PotatoKitchen.CustomCourse
            {
                Dish = "육전",
                Stage = recipe.Id,
                FinishLabel = "완성된 육전 보기",
                GoodLine = "계란옷이 노릇하고 고기는 촉촉해. 새콤한 참나물이랑 딱이야.",
                BadLine = "음… 계란옷이 벗겨지고 좀 탔네. 다음엔 뒤집는 때를 지켜 보자.",
            };
            s.Changed = () => course.Measure = s.Summary();
            course.Reset = s.Reset;
            course.DrawResult = (art, k) =>
            {
                YukjeonGame.ResultPlate(art, s, k.Time);
                k.Parts.Draw(art);
            };
            course.Steps = new[]
            {
                new PotatoKitchen.StepDef
                {
                    Name = "밀가루 · 계란 트레이 세팅", Time = 36, Demo = PotatoKitchen.Demo.Tap,
                    Make = k => new TraySetGame(k, s),
                    Desc = "밀가루와 계란을 각각 트레이에 준비해요. 밀가루는 원문에 양이 없어 트레이 바닥을 덮을 만큼으로 정했어요. 계란은 3~4개를 깨서 잘 풀어요.",
                    Hint = "밀가루 바닥 덮기 → 계란 3~4개 → 풀기", Clue = "원문 육전 1 · 밀가루와 계란을 각각의 트레이에. 계란은 3~4개"
                },
                new PotatoKitchen.StepDef
                {
                    Name = "한 면에 설탕 · 소금 · 후추", Time = 30, Demo = PotatoKitchen.Demo.Tap,
                    Make = k => new SeasonBeefGame(k, s),
                    Desc = "넓은 도마에 육전용 소고기를 깔고 한 면에 설탕, 소금, 후추를 한꼬집씩 뿌려요. 고기 양은 원문에 없어 8장으로 정했어요.",
                    Hint = "설탕 한꼬집 → 소금 한꼬집 → 후추 한꼬집", Clue = "원문 육전 2 · 한 면에 설탕, 소금, 후추를 한꼬집"
                },
                new PotatoKitchen.StepDef
                {
                    Name = "밀가루 → 계란물 순으로 묻히기", Time = 50, Demo = PotatoKitchen.Demo.Hold,
                    Make = k => new CoatBeefGame(k, s),
                    Desc = "누르고 있는 동안 고기에 밀가루를 묻히고, 떼면 계란물로 옮겨요. 다시 누르고 있으면 계란물이 묻어요. 밀가루가 너무 적으면 계란옷이 벗겨지고, 너무 두꺼우면 텁텁해요.",
                    Hint = "누르고 있기: 밀가루 → 떼기 → 누르고 있기: 계란물 × 8장", Clue = "원문 육전 3 · 밀가루 → 계란물 순으로"
                },
                new PotatoKitchen.StepDef
                {
                    Name = "기름 많이 채우고 달구기", Time = 34, Stove = true, Demo = PotatoKitchen.Demo.Tap,
                    Make = k => new BeefOilGame(k, s),
                    Desc = "팬(웍이 좋아요)에 식용유를 많이 채워요. 원문에 양이 없어 1~1.5cm로 정했어요. 기름이 어느 정도 달궈질 때까지 기다려요. 원문에 온도가 없어 160~175℃로 정했어요.",
                    Hint = "기름 1~1.5cm → 160~175℃에서 다음", Clue = "원문 육전 4~5 · 식용유를 많이 채우고, 기름이 어느 정도 달궈지면"
                },
                new PotatoKitchen.StepDef
                {
                    Name = "노릇하게 두 번 뒤집어 꺼내기", Time = 50, Stove = true, Demo = PotatoKitchen.Demo.Tap,
                    Make = k => new FryBeefGame(k, s),
                    Desc = "고기를 넣고 겉이 노릇하게 익으면 뒤집어요. 다시 노릇해지면 한 번 더 뒤집고, 조금 더 굽다가 꺼내요.",
                    Hint = "넣기 → 노릇 → 뒤집기 → 노릇 → 뒤집기 → 조금 더 → 꺼내기", Clue = "원문 육전 5~6 · 노릇하면 뒤집고, 다시 노릇해지면 한 번 더 뒤집고 굽다가 꺼낸다"
                },
                new PotatoKitchen.StepDef
                {
                    Name = "참나물 무침 양념 섞기", Time = 50, Demo = PotatoKitchen.Demo.Tap,
                    Make = k => new HerbSauceGame(k, s),
                    Desc = "식초 3큰술, 매실청 2큰술, 고추가루 1큰술, 고추장 0.5큰술, 올리고당 1큰술, 다진마늘 0.5큰술, 액젓 1큰술을 넣고 섞어요.",
                    Hint = "식초 3 → 매실청 2 → 고추가루 1 → 고추장 0.5 → 올리고당 1 → 마늘 0.5 → 액젓 1 → 섞기", Clue = "원문 참나물 무침 1 · 각 조미료를 넣고 섞는다"
                },
                new PotatoKitchen.StepDef
                {
                    Name = "참나물과 소스 버무리기", Time = 44, Demo = PotatoKitchen.Demo.Tap,
                    Make = k => new HerbGame(k, s),
                    Desc = "참나물을 깨끗하게 씻고 6~8cm 길이로 잘라요. 원문에 없어 정한 값: 참나물 100g, 만든 양념 중 1큰술부터 넣어 버무리고 간을 봐서 더해요. 전량 붓지 않고 육전과 담아요.",
                    Hint = "씻기 → 6~8cm로 자르기 → 버무리기", Clue = "원문 참나물 무침 2~3 · 깨끗하게 씻고 6~8cm로. 소스와 섞어 육전과 함께"
                }
            };
            course.Measure = s.Summary();
            return course;
        }
    }

    // ====================================================================== shared
    internal abstract class YukjeonGame : LabGame
    {
        protected readonly YukjeonState S;
        protected static readonly Vector2 PanC = new Vector2(150, 100);
        protected const float PanRx = 90, PanRy = 56, SliceW = 40, SliceH = 26;

        protected YukjeonGame(KitchenContext k, YukjeonState s) : base(k) => S = s;

        protected override void Commit() => S.Changed?.Invoke();

        protected static Vector2[] PanSpots => EggplantArt.Spots(YukjeonState.Slices, 58, 30, 42, 24);

        public static void ResultPlate(PixelCanvas a, YukjeonState s, float time)
        {
            EggplantArt.Plate(a, 98, 104, 82, 52);
            // The slices fanned in two overlapping rows, the 참나물 무침 heaped beside them.
            for (int i = 0; i < YukjeonState.Slices && i < s.Placed; i++)
            {
                int row = i / 4, col = i % 4;
                float x = 42 + col * 18 + row * 8, y = 92 + row * 18 - col * 2;
                YukjeonArt.Slice(a, x, y, 34, 22, s.Look(i, s.SideA + s.Again * .3f), i * 5 + 1);
            }

            if (s.Toss > 0 || s.Pieces.Count > 0)
                YukjeonArt.Heap(a, 148, 106, 25, 16, Mathf.Clamp01(s.Toss) * Mathf.Clamp01(s.SauceMix), 4);
        }
    }

    // ====================================================================== 1. 밀가루 · 계란 트레이
    internal sealed class TraySetGame : YukjeonGame
    {
        private enum Phase { Flour, Crack, Beat }
        private static readonly Vector2 FlourT = new Vector2(104, 104), EggT = new Vector2(214, 104), BagAt = new Vector2(36, 80), EggsAt = new Vector2(292, 76);
        private Phase phase;
        private int scoops, eggs, strokes;
        private float act, wait;

        public TraySetGame(KitchenContext k, YukjeonState s) : base(k, s)
        {
            S.TrayFlour = S.Beat = 0;
            S.Eggs = 0;
        }

        private float Flour => scoops * .25f;
        private float Beat => strokes * .2f;

        public override void Update(float dt, bool active)
        {
            idle += dt;
            act = Mathf.Max(0, act - dt);
            wait = Mathf.Max(0, wait - dt);
            if (!active || Done || wait > 0)
                return;
            if (phase == Phase.Flour && Settled(Flour, .9f))
                phase = Phase.Crack;
            else if (phase == Phase.Crack && Settled(eggs, 2.9f))
                phase = Phase.Beat;
            else if (phase == Phase.Beat && Settled(Beat, .9f))
                End();
        }

        public override void Down(Vector2 p) => Submit();

        public override void Submit()
        {
            if (Done || wait > 0)
                return;
            idle = 0;
            act = .35f;
            switch (phase)
            {
                case Phase.Flour:
                    scoops++;
                    K.Play(Sfx.Salt);
                    for (int i = 0; i < 16; i++)
                        K.Parts.Emit(FlourT.x + (R - .5f) * 60, FlourT.y - 30, (R - .5f) * 10, 30 + R * 20, YukjeonArt.FlourC, .6f, 140, 1, FlourT.y - 10 + R * 30, true);
                    break;
                case Phase.Crack:
                    eggs++;
                    K.Play(Sfx.Drip);
                    break;
                default:
                    strokes++;
                    K.Play(Sfx.Stir);
                    break;
            }

            S.TrayFlour = Flour;
            S.Eggs = eggs;
            S.Beat = Beat;
            Commit();
        }

        private void End()
        {
            int f = Band(Flour, .9f, 1.25f, .5f, 1.75f), e = Band(eggs, 3, 4, 2, 5, 70, 40), b = Band(Beat, .9f, 1.4f, .5f, 2);
            int score = (f * 2 + e * 2 + b * 2) / 6;
            string note = score >= 90 ? $"밀가루를 깔고 계란 {eggs}개를 곱게 풀었어요"
                : e < 100 ? eggs < 3 ? "계란이 모자라요. 3~4개가 충분해요" : "계란이 너무 많아요"
                : f < 100 ? Flour < .9f ? "밀가루가 바닥을 다 덮지 않아요" : "밀가루가 너무 많아요"
                : "계란이 덜 풀렸어요";
            Grade(score, note);
        }

        public override (int, string) Timeout()
        {
            Commit();
            return ((int)phase * 20, "밀가루를 깔고 계란 3~4개를 풀어요");
        }

        public override void Skip()
        {
            S.TrayFlour = 1;
            S.Eggs = 3;
            S.Beat = 1;
        }

        public override string Measure() => $"밀가루 {Mathf.Min(1, Flour) * 100:0}% · 계란 {eggs}개";

        public override void Gauges(List<Gauge> list)
        {
            switch (phase)
            {
                case Phase.Flour:
                    list.Add(Zone("밀가루 · 트레이 바닥", Flour, 2, .9f, 1.25f, $"{Mathf.Min(1, Flour) * 100:0}%", "바닥을 덮게"));
                    break;
                case Phase.Crack:
                    list.Add(Zone("계란", eggs, 6, 2.9f, 4.1f, $"{eggs}개", "3~4개"));
                    break;
                default:
                    list.Add(Zone("계란 풀기", Beat, 2, .9f, 1.4f, Beat >= .9f ? "곱게 풀렸어요" : "노른자가 보여요", "곱게"));
                    break;
            }
        }

        public override void Art(PixelCanvas a)
        {
            YukjeonArt.Tray(a, FlourT.x, FlourT.y, 96, 64, Flour, 0, 0, 0, K.Time);
            YukjeonArt.Tray(a, EggT.x, EggT.y, 96, 64, 0, eggs / 3.5f, Beat, eggs, K.Time);
            a.Blit(EggplantArt.StarchBag, BagAt.x - 14, BagAt.y - 17);
            for (int i = eggs; i < 5; i++)
                a.Blit(PuddingArt.EggSprite, EggsAt.x - 7 + (i % 2) * 10 - 5, EggsAt.y - 9 + (i / 2) * 16);
        }

        public override void ArtTop(PixelCanvas a)
        {
            if (Done)
                return;
            float t = 1 - act / .35f;
            switch (phase)
            {
                case Phase.Flour:
                    if (act > 0)
                        DongpoArt.Spoon(a, FlourT.x - 20 + (scoops % 3) * 20, FlourT.y - 34, YukjeonArt.FlourC, t, true);
                    else
                        Arrow(a, BagAt.x, BagAt.y - 22);
                    break;
                case Phase.Crack:
                    if (act > 0)
                        a.Blit(FriedRiceArt.CrackedShell, EggT.x - 8, EggT.y - 44 + t * 8);
                    else
                        Arrow(a, EggsAt.x, EggsAt.y - 16);
                    break;
                default:
                {
                    float ang = K.Time * (act > 0 ? 10 : 3);
                    DongpoArt.Spoon(a, EggT.x + Mathf.Cos(ang) * 26, EggT.y + Mathf.Sin(ang) * 12, YukjeonArt.EggC, 0);
                    break;
                }
            }
        }
    }

    // ====================================================================== 2. 설탕 · 소금 · 후추 한꼬집
    internal sealed class SeasonBeefGame : YukjeonGame
    {
        private enum Phase { Sugar, Salt, Pepper }
        private static readonly Vector2 SugarAt = new Vector2(292, 60), SaltAt = new Vector2(292, 100), PepperAt = new Vector2(292, 142);
        private static PixelSprite board;
        private Phase phase;
        private readonly int[] pinches = new int[3];
        private float act, wait;

        public SeasonBeefGame(KitchenContext k, YukjeonState s) : base(k, s)
        {
            S.Sugar = S.Salt = S.Pepper = 0;
        }

        private static Vector2 Spot(int i) => new Vector2(78 + (i % 4) * 50 + (i / 4) * 6, 78 + (i / 4) * 36);

        public override void Update(float dt, bool active)
        {
            idle += dt;
            act = Mathf.Max(0, act - dt);
            wait = Mathf.Max(0, wait - dt);
            if (!active || Done || wait > 0)
                return;
            if (Settled(pinches[(int)phase], .9f))
            {
                if (phase == Phase.Pepper)
                    End();
                else
                {
                    phase++;
                    wait = .3f;
                }
            }
        }

        public override void Down(Vector2 p) => Submit();

        public override void Submit()
        {
            if (Done || wait > 0)
                return;
            idle = 0;
            act = .4f;
            pinches[(int)phase]++;
            K.Play(Sfx.Salt);
            Color32 c = phase == Phase.Pepper ? Hex("#1e1414") : Hex("#fbf6ec");
            for (int i = 0; i < 30; i++)
            {
                Vector2 p = Spot((int)(R * 8) % 8);
                K.Parts.Emit(p.x + (R - .5f) * 30, 40, (R - .5f) * 6, 40 + R * 20, c, .9f, 120, 1, p.y + (R - .5f) * 18, true);
            }

            S.Sugar = pinches[0];
            S.Salt = pinches[1];
            S.Pepper = pinches[2];
            Commit();
        }

        private void End()
        {
            int score = 0;
            string bad = null;
            string[] names = { "설탕", "소금", "후추" };
            for (int i = 0; i < 3; i++)
            {
                int b = Band(pinches[i], .9f, 1.1f, .9f, 2.1f, 65, 35);
                score += b;
                if (b < 100 && bad == null)
                    bad = pinches[i] == 0 ? $"{names[i]}을 안 뿌렸어요" : $"{names[i]}을 너무 많이 뿌렸어요. 한꼬집이면 돼요";
            }

            score /= 3;
            Grade(score, bad ?? "한 면에 설탕, 소금, 후추를 한꼬집씩 뿌렸어요");
        }

        public override (int, string) Timeout()
        {
            Commit();
            return ((int)phase * 25, "설탕, 소금, 후추를 한꼬집씩 뿌려요");
        }

        public override void Skip()
        {
            S.Sugar = S.Salt = S.Pepper = 1;
        }

        public override string Measure() => $"설탕 {pinches[0]} · 소금 {pinches[1]} · 후추 {pinches[2]}꼬집";

        public override void Gauges(List<Gauge> list)
        {
            string[] names = { "설탕", "소금", "후추" };
            int i = (int)phase;
            list.Add(Zone(names[i], pinches[i], 3, .9f, 1.1f, $"{pinches[i]}꼬집", "한꼬집"));
        }

        public override void Art(PixelCanvas a)
        {
            board ??= KitchenArt.CuttingBoard(236, 104);
            a.Blit(board, 34, 44);
            for (int i = 0; i < YukjeonState.Slices; i++)
            {
                Vector2 p = Spot(i);
                YukjeonArt.Slice(a, p.x, p.y, SliceW, SliceH, new BeefLook { Season = Mathf.Clamp01((S.Sugar + S.Salt + S.Pepper * 1.5f) / 3.5f) }, i * 5 + 1);
            }

            a.Blit(PuddingArt.SugarBowl, SugarAt.x - 15, SugarAt.y - 9);
            a.Blit(KitchenArt.Shaker, SaltAt.x - 10, SaltAt.y - 15);
            // A pepper grinder: dark wood with a steel top.
            a.FillRect(PepperAt.x - 6, PepperAt.y - 16, 12, 28, KitchenArt.Out);
            a.FillRect(PepperAt.x - 5, PepperAt.y - 10, 10, 21, Sh(KitchenArt.Wood, .35f, 0, 0));
            a.FillRect(PepperAt.x - 5, PepperAt.y - 10, 2, 21, Sh(KitchenArt.Wood, .6f, 0, 0));
            a.FillRect(PepperAt.x - 4, PepperAt.y - 15, 8, 5, KitchenArt.Steel[3]);
        }

        public override void ArtTop(PixelCanvas a)
        {
            if (Done)
                return;
            Vector2 at = phase == Phase.Sugar ? SugarAt : phase == Phase.Salt ? SaltAt : PepperAt;
            if (act > 0)
            {
                // Fingers pinching over the board.
                float x = 100 + ((pinches[(int)phase] * 53) % 140);
                a.Blit(HandDown, Mathf.Round(x - 6), 36);
            }
            else
                Arrow(a, at.x, at.y - 20);
        }
    }

    // ====================================================================== 3. 밀가루 → 계란물 (누르고 있기)
    internal sealed class CoatBeefGame : YukjeonGame
    {
        private static readonly Vector2 Stack = new Vector2(44, 104), FlourT = new Vector2(118, 104), EggT = new Vector2(202, 104), Done2 = new Vector2(282, 108);
        private int slice, stage;       // stage 0 = flour, 1 = egg
        private bool holding;
        private float place, sound;

        public CoatBeefGame(KitchenContext k, YukjeonState s) : base(k, s)
        {
            for (int i = 0; i < YukjeonState.Slices; i++)
                S.Flour[i] = S.Egg[i] = 0;
        }

        private float Current => slice >= YukjeonState.Slices ? 0 : stage == 0 ? S.Flour[slice] : S.Egg[slice];

        public override void Update(float dt, bool active)
        {
            sound -= dt;
            if (place > 0)
            {
                place = Mathf.Max(0, place - dt);
                if (place <= 0)
                {
                    if (stage == 0)
                        stage = 1;
                    else
                    {
                        stage = 0;
                        slice++;
                        if (slice >= YukjeonState.Slices)
                            End();
                    }

                    Commit();
                }

                return;
            }

            if (!active || Done || slice >= YukjeonState.Slices || !holding)
                return;
            if (stage == 0)
                S.Flour[slice] = Mathf.Min(1.4f, S.Flour[slice] + dt * .9f);
            else
                S.Egg[slice] = Mathf.Min(1.4f, S.Egg[slice] + dt * .9f);
            if (sound <= 0)
            {
                K.Play(stage == 0 ? Sfx.Salt : Sfx.Drip);
                sound = .4f;
            }
        }

        public override void Down(Vector2 p) => holding = !Done && place <= 0 && slice < YukjeonState.Slices;

        public override void Up(Vector2 p)
        {
            if (!holding)
                return;
            holding = false;
            if (Current > .05f && place <= 0)
            {
                place = .35f;
                K.Play(Sfx.Plop);
            }
        }

        public override void Submit()
        {
            if (holding)
                Up(Ptr);
            else
                Down(Ptr);
        }

        private void End()
        {
            int total = 0;
            float thin = 9, thick = 0;
            for (int i = 0; i < YukjeonState.Slices; i++)
            {
                total += (Band(S.Flour[i], .6f, 1, .35f, 1.25f, 70, 35) + Band(S.Egg[i], .6f, 1, .35f, 1.25f, 70, 35)) / 2;
                thin = Mathf.Min(thin, Mathf.Min(S.Flour[i], S.Egg[i]));
                thick = Mathf.Max(thick, Mathf.Max(S.Flour[i], S.Egg[i]));
            }

            int score = total / YukjeonState.Slices;
            string note = score >= 90 ? "밀가루, 계란물 순으로 고르게 옷을 입혔어요"
                : thin < .6f ? "덜 묻은 곳이 있어요. 굽다가 계란옷이 벗겨져요" : "옷이 너무 두꺼워 텁텁해요";
            Grade(score, note);
        }

        public override (int, string) Timeout()
        {
            for (int i = slice; i < YukjeonState.Slices; i++)
            {
                S.Flour[i] = Mathf.Max(S.Flour[i], .3f);
                S.Egg[i] = Mathf.Max(S.Egg[i], .3f);
            }

            Commit();
            return (slice * 8, "누르고 있다가 떼서 밀가루 → 계란물 순으로 묻혀요");
        }

        public override void Skip()
        {
            for (int i = 0; i < YukjeonState.Slices; i++)
                S.Flour[i] = S.Egg[i] = .8f;
        }

        public override string Measure() => $"{Mathf.Min(slice, YukjeonState.Slices)}/8장";

        public override void Gauges(List<Gauge> list)
        {
            if (slice < YukjeonState.Slices)
                list.Add(Zone($"{slice + 1}/8장 · {(stage == 0 ? "밀가루" : "계란물")}", Current, 1.4f, .6f, 1, Current > 1 ? "두꺼워요" : Current >= .6f ? "고르게!" : "묻히는 중",
                    "고르게"));
        }

        public override Callout? Shout => holding && Current >= .6f && Current <= 1 ? new Callout("떼기!", "#a8dcb0") : (Callout?)null;

        public override void Art(PixelCanvas a)
        {
            YukjeonArt.Tray(a, FlourT.x, FlourT.y, 76, 56, Mathf.Max(.3f, S.TrayFlour), 0, 0, 0, K.Time);
            YukjeonArt.Tray(a, EggT.x, EggT.y, 76, 56, 0, Mathf.Max(.6f, S.Eggs / 3.5f), 1, 0, K.Time);
            EggplantArt.Plate(a, Done2.x, Done2.y, 30, 20);
            // Raw slices still to coat, stacked.
            for (int i = YukjeonState.Slices - 1; i > slice; i--)
                YukjeonArt.Slice(a, Stack.x, Stack.y - (i - slice) * 3 + 10, 32, 20, S.Look(i, 0), i * 5 + 1);
            // Coated slices piled on the plate.
            for (int i = 0; i < Mathf.Min(slice, YukjeonState.Slices); i++)
                YukjeonArt.Slice(a, Done2.x, Done2.y - i * 2, 30, 19, S.Look(i, 0), i * 5 + 1);
            if (slice >= YukjeonState.Slices)
                return;
            // The slice being coated, moving from one tray to the next.
            float t = place > 0 ? 1 - place / .35f : 0;
            Vector2 from = stage == 0 ? FlourT : EggT, to = stage == 0 ? EggT : Done2;
            Vector2 at = Vector2.Lerp(from, to, t) + new Vector2(0, -Mathf.Sin(t * Mathf.PI) * 20 - (holding ? 0 : 4));
            YukjeonArt.Slice(a, at.x, at.y, 34, 22, S.Look(slice, 0), slice * 5 + 1);
        }

        public override void ArtTop(PixelCanvas a)
        {
            if (Done || slice >= YukjeonState.Slices || place > 0)
                return;
            Vector2 at = stage == 0 ? FlourT : EggT;
            if (holding)
                a.Blit(HandDown, at.x - 6, at.y - 18 + Mathf.Round(Mathf.Sin(K.Time * 20)));
            else
                Arrow(a, at.x, at.y - 28);
        }
    }

    // ====================================================================== 4. 기름 많이 · 달구기
    internal sealed class BeefOilGame : YukjeonGame
    {
        private enum Phase { Oil, Heat }
        private static readonly Vector2 BottleAt = new Vector2(34, 92);
        private Phase phase;
        private int pours;
        private float act, temp = 20, wait;

        public BeefOilGame(KitchenContext k, YukjeonState s) : base(k, s)
        {
            S.Oil = 0;
            S.Temp = 20;
        }

        private float Oil => pours * .25f;

        public override void Update(float dt, bool active)
        {
            idle += dt;
            act = Mathf.Max(0, act - dt);
            wait = Mathf.Max(0, wait - dt);
            if (phase == Phase.Heat && !Done)
            {
                temp = Mathf.Min(240, temp + dt * 11);
                S.Temp = temp;
                if (temp > 190 && R < dt * 4)
                    K.Parts.Emit(PanC.x + (R - .5f) * 100, PanC.y - 6, (R - .5f) * 6, -14 - R * 8, Rgba(200, 196, 190, .4f), 1.2f, -5, 2, float.NaN, false, true);
                if (temp >= 235)
                    Submit();
                Commit();
            }

            if (!active || Done || wait > 0)
                return;
            if (phase == Phase.Oil && Settled(Oil, 1))
            {
                phase = Phase.Heat;
                wait = .3f;
            }
        }

        public override void Down(Vector2 p) => Submit();

        public override void Submit()
        {
            if (Done || wait > 0)
                return;
            idle = 0;
            if (phase == Phase.Oil)
            {
                pours++;
                S.Oil = Oil;
                act = .4f;
                K.Play(Sfx.Pour);
                Commit();
            }
            else
            {
                K.Play(Sfx.Tick);
                End();
            }
        }

        private void End()
        {
            int o = Band(Oil, 1, 1.5f, .5f, 2.25f), t = Band(temp, 160, 175, 140, 195, 65, 30);
            int score = (o * 2 + t * 3) / 5;
            string note = score >= 90 ? $"기름 {Oil:0.##}cm, {temp:0}℃로 알맞게 달궜어요"
                : t < 100 ? temp < 160 ? "덜 달궈져서 계란옷이 기름을 먹어요" : "너무 달궈서 계란옷이 금방 타요"
                : Oil < 1 ? "기름이 적어요. 많이 채워요" : "기름이 너무 많아요";
            Grade(score, note);
        }

        public override (int, string) Timeout()
        {
            Commit();
            return (phase == Phase.Heat ? 40 : 15, "기름을 많이 채우고 어느 정도 달궈요");
        }

        public override void Skip()
        {
            S.Oil = 1.25f;
            S.Temp = 168;
        }

        public override string Measure() => $"식용유 {Oil:0.##}cm · {temp:0}℃";

        public override void Gauges(List<Gauge> list)
        {
            if (phase == Phase.Oil)
                list.Add(Zone("식용유 많이", Oil, 3, 1, 1.5f, $"{Oil:0.##}cm", "1~1.5cm"));
            else
                list.Add(Zone("기름 달구기", temp, 220, 160, 175, $"{temp:0}℃", "160~175℃"));
        }

        public override Callout? Shout =>
            phase == Phase.Heat && temp >= 160 && temp <= 175 ? new Callout("고기 넣을 때!", "#a8dcb0")
            : phase == Phase.Heat && temp > 185 ? new Callout("너무 뜨거워요", "#ffb08a") : (Callout?)null;

        public override void Art(PixelCanvas a)
        {
            PuddingArt.Burner(a, PanC.x, PanC.y + 4, PanRx - 10, PanRy - 8, true, K.Time);
            EggplantArt.Pan(a, PanC.x, PanC.y, PanRx, PanRy);
            EggplantArt.Oil(a, PanC.x, PanC.y, PanRx, PanRy, Mathf.Clamp01(Oil / 1.25f), Mathf.Clamp01((temp - 60) / 110), K.Time);
            // Tiny bubbles rising off the bottom once it is hot enough.
            if (temp > 140)
                EggplantArt.Fizz(a, PanC.x, PanC.y, 50, 28, Mathf.Clamp01((temp - 140) / 40) * 2, K.Time, 3);
            if (phase == Phase.Oil && act <= 0 || phase == Phase.Heat)
                a.BlitRotated(KitchenArt.Bottle, BottleAt.x, BottleAt.y, 0, -9, -22);
        }

        public override void ArtTop(PixelCanvas a)
        {
            if (Done || phase != Phase.Oil)
                return;
            if (act > 0)
            {
                float r = -1.9f;
                Vector2 spout = new Vector2(PanC.x - 30, PanC.y - 46);
                a.BlitRotated(KitchenArt.Bottle, Mathf.Round(spout.x - Mathf.Sin(r) * 20), Mathf.Round(spout.y + Mathf.Cos(r) * 20), r, -9, -22);
                for (int y = (int)spout.y; y < PanC.y; y++)
                    a.FillRect(spout.x - 1, y, 2, 1, Hex("#ecc95a"));
            }
            else
                Arrow(a, BottleAt.x, BottleAt.y - 28);
        }
    }

    // ====================================================================== 5. 굽고 뒤집고 한 번 더 뒤집어 꺼내기
    internal sealed class FryBeefGame : YukjeonGame
    {
        private enum Phase { Place, A, Flip1, B, Flip2, Again, Out }
        private static readonly Vector2 PlateAt = new Vector2(290, 140);
        private Phase phase;
        private int placed;
        private float a1, b1, again, flip, outT, sound;
        private int sa, sb, sg;

        public FryBeefGame(KitchenContext k, YukjeonState s) : base(k, s)
        {
            S.SideA = S.SideB = S.Again = 0;
            S.Placed = 0;
        }

        private float Speed => Mathf.Lerp(.6f, 1.4f, Mathf.InverseLerp(130, 210, S.Temp));

        public override void Update(float dt, bool active)
        {
            idle += dt;
            sound -= dt;
            if (phase == Phase.Flip1 || phase == Phase.Flip2)
            {
                flip = Mathf.Min(1, flip + dt / .5f);
                if (flip >= 1)
                {
                    phase = phase == Phase.Flip1 ? Phase.B : Phase.Again;
                    K.Play(Sfx.Sizzle);
                }
            }

            if (phase == Phase.Out)
            {
                outT = Mathf.Min(1, outT + dt * 1.6f);
                if (outT >= 1 && !Done)
                    End();
                return;
            }

            if (Done || placed == 0)
                return;
            float rate = dt * .1f * Speed;
            switch (phase)
            {
                case Phase.Place:
                case Phase.A:
                    a1 += rate;
                    break;
                case Phase.B:
                    b1 += rate;
                    break;
                case Phase.Again:
                    again += rate;
                    break;
            }

            S.SideA = a1;
            S.SideB = b1;
            S.Again = again;
            if (R < dt * 8)
                K.Parts.Emit(PanC.x + (R - .5f) * 120, PanC.y - 4, (R - .5f) * 50, -30 - R * 30, Hex("#ffe9a8"), .35f, 220);
            if (sound <= 0)
            {
                K.Play(Sfx.Sizzle);
                sound = .9f;
            }

            if (phase == Phase.A && a1 > 1.5f || phase == Phase.B && b1 > 1.5f || phase == Phase.Again && again > .8f)
                Submit();
            if (active && phase == Phase.Place && placed >= YukjeonState.Slices)
                phase = Phase.A;
            Commit();
        }

        public override void Down(Vector2 p) => Submit();

        public override void Submit()
        {
            if (Done)
                return;
            idle = 0;
            switch (phase)
            {
                case Phase.Place:
                    if (placed >= YukjeonState.Slices)
                        return;
                    placed = Mathf.Min(YukjeonState.Slices, placed + 2);
                    S.Placed = placed;
                    K.Play(Sfx.Sizzle);
                    for (int i = 0; i < 8; i++)
                        K.Parts.Emit(PanC.x + (R - .5f) * 100, PanC.y + (R - .5f) * 40, (R - .5f) * 50, -40 - R * 30, Hex("#ffe9a8"), .35f, 240);
                    break;
                case Phase.A:
                    sa = Band(a1, .75f, 1, .6f, 1.2f, 65, 30);
                    phase = Phase.Flip1;
                    flip = 0;
                    K.Play(Sfx.Flip);
                    break;
                case Phase.B:
                    sb = Band(b1, .75f, 1, .6f, 1.2f, 65, 30);
                    phase = Phase.Flip2;
                    flip = 0;
                    K.Play(Sfx.Flip);
                    break;
                case Phase.Again:
                    sg = Band(again, .1f, .3f, .03f, .45f, 70, 40);
                    phase = Phase.Out;
                    outT = 0;
                    K.Play(Sfx.Tick);
                    break;
            }

            Commit();
        }

        private void End()
        {
            int score = (sa * 2 + sb * 2 + sg) / 5;
            string note = score >= 90 ? "앞뒤로 노릇하게, 한 번 더 뒤집어 속까지 익혔어요"
                : sa < 100 ? a1 < .75f ? "처음 면이 덜 익어 뒤집을 때 계란옷이 밀렸어요" : "처음 면이 탔어요"
                : sb < 100 ? b1 < .75f ? "뒤집은 면이 덜 익었어요" : "뒤집은 면이 탔어요"
                : again < .1f ? "한 번 더 뒤집고 조금 더 구워요" : "마지막에 너무 오래 구웠어요";
            Grade(score, note);
        }

        public override (int, string) Timeout()
        {
            S.Placed = YukjeonState.Slices;
            Commit();
            return (phase >= Phase.Again ? 50 : phase >= Phase.B ? 30 : 10, "노릇하면 뒤집고, 다시 노릇하면 한 번 더 뒤집어 꺼내요");
        }

        public override void Skip()
        {
            S.Placed = YukjeonState.Slices;
            S.SideA = S.SideB = .9f;
            S.Again = .2f;
        }

        public override string Measure() => $"첫 면 {(a1 > 1 ? "진함" : a1 >= .75f ? "노릇" : "덜 익음")} · 둘째 면 {(b1 > 1 ? "진함" : b1 >= .75f ? "노릇" : "덜 익음")}";

        public override void Gauges(List<Gauge> list)
        {
            switch (phase)
            {
                case Phase.Place:
                    list.Add(Plain("고기 넣기", placed / 8f, $"{placed}/8장"));
                    break;
                case Phase.A:
                case Phase.Flip1:
                    list.Add(Zone("겉이 노릇하게", a1, 1.5f, .75f, 1, a1 > 1 ? "타요" : a1 >= .75f ? "노릇!" : "굽는 중", "노릇"));
                    break;
                case Phase.B:
                case Phase.Flip2:
                    list.Add(Zone("뒤집은 면 노릇하게", b1, 1.5f, .75f, 1, b1 > 1 ? "타요" : b1 >= .75f ? "노릇!" : "굽는 중", "노릇"));
                    break;
                case Phase.Again:
                    list.Add(Zone("한 번 더 뒤집어 굽다가", again, .8f, .1f, .3f, again > .3f ? "진해져요" : again >= .1f ? "꺼낼 때!" : "굽는 중", "조금 더"));
                    break;
                default:
                    list.Add(Plain("꺼내기", outT, "꺼내는 중"));
                    break;
            }
        }

        public override Callout? Shout =>
            phase == Phase.A && a1 >= .75f && a1 <= 1 || phase == Phase.B && b1 >= .75f && b1 <= 1 ? new Callout("뒤집기!", "#a8dcb0")
            : phase == Phase.Again && again >= .1f && again <= .3f ? new Callout("꺼내기!", "#a8dcb0")
            : phase == Phase.A && a1 > 1.1f || phase == Phase.B && b1 > 1.1f ? new Callout("타요!", "#ff9a7a") : (Callout?)null;

        public override void Art(PixelCanvas a)
        {
            PuddingArt.Burner(a, PanC.x, PanC.y + 4, PanRx - 10, PanRy - 8, phase != Phase.Out, K.Time);
            EggplantArt.Pan(a, PanC.x, PanC.y, PanRx, PanRy);
            EggplantArt.Oil(a, PanC.x, PanC.y, PanRx, PanRy, Mathf.Clamp01(S.Oil / 1.25f), 1, K.Time);
            EggplantArt.Plate(a, PlateAt.x, PlateAt.y, 30, 18);
            Vector2[] spots = PanSpots;
            bool bUp = phase == Phase.B || phase == Phase.Flip2 && flip < .5f || phase == Phase.Flip1 && flip >= .5f;
            float face = bUp ? a1 : phase == Phase.Again || phase == Phase.Flip2 || phase == Phase.Out ? b1 : 0;
            float lift = (phase == Phase.Flip1 || phase == Phase.Flip2) ? Mathf.Sin(flip * Mathf.PI) * 16 : 0;
            float squash = (phase == Phase.Flip1 || phase == Phase.Flip2) ? Mathf.Max(.1f, Mathf.Abs(Mathf.Cos(flip * Mathf.PI))) : 1;
            for (int i = 0; i < placed; i++)
            {
                Vector2 p = PanC + spots[i];
                if (phase == Phase.Out)
                    p = Vector2.Lerp(p, PlateAt + new Vector2(0, -i * 2), outT) + new Vector2(0, -Mathf.Sin(outT * Mathf.PI) * 24);
                float s = phase == Phase.Out ? Mathf.Lerp(1, .7f, outT) : 1;
                YukjeonArt.Slice(a, p.x, p.y - lift, SliceW * s, SliceH * s * squash, S.Look(i, face), i * 5 + 1);
                if (phase != Phase.Out && lift <= 0)
                    EggplantArt.Fizz(a, p.x, p.y + 2, SliceW / 2, SliceH / 2, 1, K.Time, i);
            }
        }

        public override void ArtTop(PixelCanvas a)
        {
            if (Done)
                return;
            if (phase == Phase.Place && placed < YukjeonState.Slices)
                Arrow(a, PanC.x, PanC.y - 40);
            else if (phase == Phase.A || phase == Phase.B || phase == Phase.Again)
                a.Blit(KitchenArt.Turner, PanC.x + 60, PanC.y - 40);
        }
    }

    // ====================================================================== 6. 참나물 무침 양념
    internal sealed class HerbSauceGame : YukjeonGame
    {
        private static readonly Vector2 Bowl = new Vector2(160, 128);
        private int item, presses;
        private int strokes;
        private float act, wait;
        private bool mixing;

        public HerbSauceGame(KitchenContext k, YukjeonState s) : base(k, s)
        {
            S.Sauce = new float[7];
            S.SauceMix = 0;
        }

        private static float Per(int i) => YukjeonState.SauceTarget[i] < 1 ? .5f : 1;
        private float Amount => item < 7 ? presses * Per(item) : 0;
        private float Mix => strokes * .25f;

        // Where each bottle stands: the x of its middle and the y of its base, along the back of the counter.
        private static Vector2 BottleAt(int i) => new Vector2(40 + i * 40, 92);

        public override void Update(float dt, bool active)
        {
            idle += dt;
            act = Mathf.Max(0, act - dt);
            wait = Mathf.Max(0, wait - dt);
            if (!active || Done || wait > 0)
                return;
            if (!mixing && Settled(Amount, YukjeonState.SauceTarget[item] - .05f))
            {
                item++;
                presses = 0;
                wait = .3f;
                if (item >= 7)
                    mixing = true;
            }
            else if (mixing && Settled(Mix, .9f))
                End();
        }

        public override void Down(Vector2 p) => Submit();

        public override void Submit()
        {
            if (Done || wait > 0)
                return;
            idle = 0;
            act = .35f;
            if (mixing)
            {
                strokes++;
                S.SauceMix = Mix;
                K.Play(Sfx.Stir);
            }
            else
            {
                presses++;
                S.Sauce[item] = Amount;
                K.Play(item == 2 || item == 5 ? Sfx.Salt : Sfx.Drip);
            }

            Commit();
        }

        private void End()
        {
            int total = 0;
            string bad = null;
            for (int i = 0; i < 7; i++)
            {
                float t = YukjeonState.SauceTarget[i];
                int b = Band(S.Sauce[i], t - .05f, t + .05f, t * .5f, t * 1.6f, 70, 40);
                total += b;
                if (b < 100 && bad == null)
                    bad = $"{YukjeonState.SauceNames[i]}이 {t:0.#}큰술이 아니에요";
            }

            int m = Band(Mix, .9f, 1.6f, .5f, 2.2f);
            int score = (total / 7 * 4 + m) / 5;
            Grade(score, bad ?? (m < 100 ? "덜 섞였어요" : "새콤달콤 매콤한 무침 양념이 됐어요"));
        }

        public override (int, string) Timeout()
        {
            Commit();
            return (item * 8, "조미료를 원문 양대로 넣고 섞어요");
        }

        public override void Skip()
        {
            Array.Copy(YukjeonState.SauceTarget, S.Sauce, 7);
            S.SauceMix = 1;
        }

        public override string Measure() => $"양념 {Mathf.Min(item, 7)}/7 · 섞기 {Mathf.Min(1, Mix) * 100:0}%";

        public override void Gauges(List<Gauge> list)
        {
            if (mixing)
                list.Add(Zone("양념 섞기", Mix, 2, .9f, 1.6f, Mix >= .9f ? "고루 섞였어요" : "섞는 중", "고루"));
            else
            {
                float t = YukjeonState.SauceTarget[item];
                list.Add(Zone(YukjeonState.SauceNames[item], Amount, t * 2 + 1, t - .05f, t + .05f, $"{Amount:0.#}큰술", $"{t:0.#}큰술"));
            }
        }

        public override void Art(PixelCanvas a)
        {
            float total = 0;
            foreach (float v in S.Sauce)
                total += v;
            float red = Mathf.Clamp01((S.Sauce[2] + S.Sauce[3] * 2) / 2f);
            for (int i = 0; i < 7; i++)
            {
                PixelSprite b = YukjeonArt.Bottle(i);
                float lift = i == item && act > 0 && !mixing ? 3 : 0;
                a.Ellipse(BottleAt(i).x, BottleAt(i).y, b.W / 2f + 1, 2, Rgba(40, 20, 10, .3f));
                a.Blit(b, Mathf.Round(BottleAt(i).x - b.W / 2f), BottleAt(i).y - b.H - lift);
            }

            SteelBowl(a, Bowl.x, Bowl.y, 54, 19, 13, c => YukjeonArt.SauceFill(c, Bowl.x, Bowl.y + 4, 46, 14, total / 9f, red, Mix, S.Sauce[5] * 2, K.Time));
        }

        public override void ArtTop(PixelCanvas a)
        {
            if (Done)
                return;
            float t = 1 - act / .35f;
            if (mixing)
            {
                float ang = K.Time * (act > 0 ? 10 : 3);
                DongpoArt.Spoon(a, Bowl.x + Mathf.Cos(ang) * 26, Bowl.y + Mathf.Sin(ang) * 7, YukjeonArt.SauceC, 0);
            }
            else if (act > 0)
            {
                Color32 c = item switch { 0 => Hex("#e8e4c8"), 1 => Hex("#a8641e"), 2 => Hex("#c8301c"), 3 => Hex("#a82018"), 4 => Hex("#e8b848"), 5 => Hex("#f4ecd0"), _ => Hex("#5a3416") };
                DongpoArt.Spoon(a, Bowl.x + 4, Bowl.y - 14, c, t, item == 2 || item == 5);
            }
            else
                Arrow(a, BottleAt(item).x, BottleAt(item).y - YukjeonArt.Bottle(item).H - 6);
        }
    }

    // ====================================================================== 7. 참나물 씻기 · 6~8cm · 버무리기
    internal sealed class HerbGame : YukjeonGame
    {
        private enum Phase { Wash, Cut, Toss, Plate }
        private const float Length = 21, Ppcm = 7.4f, X0 = 62, Cy = 98, Speed = 2.2f;
        private static PixelSprite board;
        private Phase phase;
        private int scrubs, strokes;
        private float act, knife, wait, plate;
        private readonly List<float> cuts = new List<float>();

        public HerbGame(KitchenContext k, YukjeonState s) : base(k, s)
        {
            S.Washed = S.Toss = 0;
            S.Pieces = new List<float>();
        }

        private float Washed => scrubs * .2f;
        private float LastCut => cuts.Count == 0 ? 0 : cuts[cuts.Count - 1];
        private float Piece => knife - LastCut;
        private float Toss => strokes * .25f;

        public override void Update(float dt, bool active)
        {
            idle += dt;
            act = Mathf.Max(0, act - dt);
            wait = Mathf.Max(0, wait - dt);
            if (phase == Phase.Plate)
            {
                plate = Mathf.Min(1, plate + dt * 1.5f);
                if (plate >= 1 && !Done)
                    End();
                return;
            }

            if (!active || Done || wait > 0)
                return;
            if (phase == Phase.Wash && Settled(Washed, 1))
            {
                phase = Phase.Cut;
                knife = 0;
                wait = .3f;
            }
            else if (phase == Phase.Cut)
                knife = Mathf.Min(Mathf.Min(Length, LastCut + 11), knife + dt * Speed);
            else if (phase == Phase.Toss && Settled(Toss, .9f))
            {
                phase = Phase.Plate;
                plate = 0;
            }
        }

        public override void Down(Vector2 p) => Submit();

        public override void Submit()
        {
            if (Done || wait > 0)
                return;
            idle = 0;
            act = .3f;
            switch (phase)
            {
                case Phase.Wash:
                    scrubs++;
                    S.Washed = Washed;
                    K.Play(Sfx.Pour);
                    for (int i = 0; i < 6; i++)
                        K.Parts.Emit(150 + (R - .5f) * 100, 96, (R - .5f) * 40, -40 - R * 30, Hex("#d4ecf2"), .5f, 200);
                    break;
                case Phase.Cut:
                {
                    if (Piece < 1.5f)
                        return;
                    S.Pieces.Add(Piece);
                    cuts.Add(knife);
                    K.Play(Sfx.Stamp);
                    K.Shake = .08f;
                    // Two cuts leave three lengths; the leafy top end is the last.
                    if (cuts.Count == 2 || Length - knife < 3)
                    {
                        S.Pieces.Add(Length - knife);
                        phase = Phase.Toss;
                        wait = .4f;
                    }

                    break;
                }
                case Phase.Toss:
                    strokes++;
                    S.Toss = Toss;
                    K.Play(Sfx.Stir);
                    break;
            }

            Commit();
        }

        private void End()
        {
            int w = Band(Washed, 1, 1.6f, .6f, 2.4f, 75, 45);
            int cut = 0;
            foreach (float p in S.Pieces)
                cut += Band(p, 6, 8, 4.5f, 10, 70, 35);
            cut = S.Pieces.Count == 0 ? 0 : cut / S.Pieces.Count;
            int t = Band(Toss, .9f, 1.5f, .5f, 2.2f);
            int score = (w + cut * 3 + t) / 5;
            string note = score >= 90 ? "깨끗하게 씻어 6~8cm로 잘라 양념에 버무렸어요"
                : cut < 100 ? "길이가 6~8cm에서 벗어났어요"
                : w < 100 ? "덜 씻었어요" : t < 100 && Toss < .9f ? "양념이 덜 묻었어요" : "너무 주물러 숨이 죽었어요";
            Grade(score, note);
        }

        public override (int, string) Timeout()
        {
            if (S.Pieces.Count == 0)
                S.Pieces.AddRange(new float[] { 7, 7, 8 });
            S.Toss = Mathf.Max(S.Toss, .5f);
            Commit();
            return ((int)phase * 15, "씻고 6~8cm로 잘라 양념과 버무려요");
        }

        public override void Skip()
        {
            S.Washed = 1;
            S.Pieces = new List<float> { 7, 7, 8 };
            S.Toss = 1;
        }

        public override string Measure() => S.Pieces.Count == 0 ? "참나물 한 줌" : $"참나물 {string.Join(" / ", S.Pieces.ConvertAll(p => p.ToString("0.#")))}cm";

        public override void Gauges(List<Gauge> list)
        {
            switch (phase)
            {
                case Phase.Wash:
                    list.Add(Zone("참나물 씻기", Washed, 2, 1, 1.6f, Washed >= 1 ? "깨끗해요" : "흙이 남았어요", "깨끗하게"));
                    break;
                case Phase.Cut:
                    list.Add(Zone($"{cuts.Count + 1}번째 길이", Piece, 11, 6, 8, $"{Piece:0.0}cm", "6~8cm"));
                    break;
                case Phase.Toss:
                    list.Add(Zone("양념과 버무리기", Toss, 2, .9f, 1.5f, Toss >= .9f ? "고루 묻었어요" : "버무리는 중", "고루"));
                    break;
                default:
                    list.Add(Plain("육전과 함께 담기", plate, "담는 중"));
                    break;
            }
        }

        public override Callout? Shout => phase == Phase.Cut && Piece >= 6 && Piece <= 8 ? new Callout("지금 자르기!", "#a8dcb0") : (Callout?)null;

        public override void Art(PixelCanvas a)
        {
            if (phase == Phase.Wash)
            {
                // A basin of water with the bunch in it.
                SteelBowl(a, 150, 100, 92, 34, 14, c =>
                {
                    for (int y = 70; y <= 132; y++)
                    for (int x = 62; x <= 238; x++)
                    {
                        float e = Sq((x + .5f - 150) / 88) + Sq((y + .5f - 101) / 31);
                        if (e > 1)
                            continue;
                        c.Blend(x, y, Hex("#9cc6d2"), .5f);
                        if (Mathf.Abs(Vn(x / 7f + K.Time * .5f, y / 2f) - .5f) < .03f)
                            c.Blend(x, y, Color.white, .5f);
                    }

                    YukjeonArt.Bunch(c, X0 + Mathf.Sin(K.Time * (act > 0 ? 18 : 2)) * 2, Cy, Length * Ppcm, Ppcm, Mathf.Min(1, Washed), 0, 3);
                    // Grit washing off.
                    for (int i = 0; i < 20 * (1 - Mathf.Clamp01(Washed)); i++)
                        c.FillRect(Mathf.Round(80 + Hash(i, 3) * 140), Mathf.Round(92 + Hash(5, i) * 14), 1, 1, Hex("#5a4632"));
                });
                return;
            }

            board ??= KitchenArt.CuttingBoard(236, 104);
            a.Blit(board, 42, 44);
            if (phase == Phase.Cut)
            {
                YukjeonArt.Bunch(a, X0, Cy, Length * Ppcm, Ppcm, 1, 0, 3, cuts.ToArray());
                YukjeonArt.SauceBowl(a, 286, 150, 1, S.Red, S.SauceMix, 0, K.Time);
                return;
            }

            // Tossed in a big bowl with the sauce, then onto the plate beside the 육전.
            float p = phase == Phase.Plate ? plate : 0;
            if (p < 1)
                SteelBowl(a, 150 - p * 260, 102, 70, 26, 14, c => YukjeonArt.Heap(c, 150 - p * 260, 98, 46, 14, Mathf.Clamp01(Toss), 4));
            if (p > 0)
            {
                float off = (1 - p) * 260;
                EggplantArt.Plate(a, 150 + off, 106, 96, 60);
                for (int i = 0; i < YukjeonState.Slices; i++)
                {
                    int row = i / 4, col = i % 4;
                    YukjeonArt.Slice(a, 94 + off + col * 24 + row * 10, 90 + row * 22 - col * 2, 38, 25, S.Look(i, S.SideA + S.Again * .3f), i * 5 + 1);
                }

                YukjeonArt.Heap(a, 206 + off, 108, 26, 15, Mathf.Clamp01(Toss), 4);
            }
        }

        public override void ArtTop(PixelCanvas a)
        {
            if (Done)
                return;
            if (phase == Phase.Cut)
                Knife(a, X0 + knife * Ppcm, act > 0 ? Cy + 6 : Cy - 10);
            else if (phase == Phase.Toss)
                a.Blit(HandDown, 150 - 6 + Mathf.Round(Mathf.Sin(K.Time * (act > 0 ? 14 : 3)) * 18), 84);
        }
    }
}
