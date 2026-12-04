using System;
using System.Collections.Generic;
using UnityEngine;
using static FantasyClinaryArk.Px;

namespace FantasyClinaryArk
{
    /// <summary>
    /// One A29 피자 as it is being made. Every step starts from what the last one left: what went into the
    /// holes in the flour, how much water and how long it was kneaded, how far it rose and where it was cut, how
    /// round and wide the base was stretched, the 갈릭마요 and how much it was torched, the oven, the toppings and
    /// both bakes. Defaults are the recipe's own values, so a skipped step leaves the pizza as the recipe intends.
    /// </summary>
    internal sealed class PizzaState
    {
        public int Holes = 3;
        public float Salt = 8, Sugar = 20, Yeast = 5;       // 소금 작은술(원문에 분량 없음), 설탕 g, 이스트 g
        public float Spill;                                // flour lost by mixing too fast
        public float Water = 300, Smooth = 1;              // ml, 0 shaggy … 1 smooth
        public float Butter = 30, Oil = 10;                // sourced supplement: g, ml
        public float Rise = 2, RiseMin = 60, Cut = 50;     // 배, 분, % (반갈죽)
        public float[] Radii = Even(1);                    // 1 = 15cm radius (30cm across)
        public float Garlic = 2, MayoSp = 2, MilkSp = 2, MSalt = 1, MPepper = 1, Mixed = 1;
        public float Cover = .95f, Torch = .48f;
        public float Temp = 230;
        public bool Upper = true;
        public float Bake1Min = 5.5f;
        public float Tomato = .8f, Onion = 2, MozzLight = 1, Mozz = 1;
        public int Pepperoni = 12;
        public float Bake2Min = 9;
        public Action Changed;

        public static float[] Even(float r) => new[] { r, r, r, r, r, r, r, r };

        public float MeanR
        {
            get
            {
                float m = 0;
                foreach (float r in Radii)
                    m += r;
                return m / Radii.Length;
            }
        }

        public float Diameter => MeanR * 30;

        public float Roundness
        {
            get
            {
                float lo = Mathf.Min(Radii), hi = Mathf.Max(Radii);
                return hi <= 0 ? 0 : lo / hi;
            }
        }

        public float Bake1Look => Bake1Min / 5.5f * (Temp / 230f) * (Upper ? 1 : .8f);
        public float Bake2Look => Bake2Min / 9f * (Temp / 230f);

        public PizzaLook Look => new PizzaLook
        {
            Radii = Radii, Mayo = Cover, Torch = Torch, Bake1 = Bake1Look, Tomato = Tomato, Onion = Onion, MozzLight = MozzLight,
            Pepperoni = Pepperoni, Mozz = Mozz, Bake2 = Bake2Look
        };

        public void Reset()
        {
            Holes = 0;
            Salt = Sugar = Yeast = 0;
            Butter = Oil = 0;
            Spill = 0;
            Water = 0;
            Smooth = 0;
            Rise = 1;
            RiseMin = 0;
            Cut = 50;
            Radii = Even(.42f);
            Garlic = MayoSp = MilkSp = MSalt = MPepper = Mixed = 0;
            Cover = Torch = 0;
            Temp = 150;
            Upper = true;
            Bake1Min = 0;
            Tomato = Onion = MozzLight = Mozz = 0;
            Pepperoni = 0;
            Bake2Min = 0;
            Changed?.Invoke();
        }

        /// <summary>The result card's one line: the few amounts that make this dish. It has to fit the card (the sim measures it).</summary>
        public string Summary() =>
            $"휴지 {RiseMin:0}분 {Rise:0.0}배 · 지름 {Diameter:0}cm · {Temp:0}도 {Bake1Min:0.#}+{Bake2Min:0.#}분";
    }

    /// <summary>
    /// A29 피자 played the way the recipe is made: 강력분에 구멍 3개 → 소금·설탕·이스트 → 천천히 섞고 물 넣어 치대기 →
    /// 랩 씌워 따뜻한 곳에서 1시간 → 반으로 자르기 → 고르게 펴기 → 갈릭마요 만들어 바르기 → 토치로 약간 태우기 →
    /// 오븐 위층 230도 5~6분 → 토마토 소스·양파·모짜렐라 약간·페퍼로니·모짜렐라 덮기 → 230도 8~10분.
    /// </summary>
    internal static class Pizza
    {
        public static PotatoKitchen.CustomCourse Course(Recipe recipe)
        {
            var s = new PizzaState();
            var course = new PotatoKitchen.CustomCourse
            {
                Dish = "피자",
                Stage = recipe.Id,
                FinishLabel = "완성된 피자 보기",
                GoodLine = "도우가 토핑을 받치고도 바삭해. 치즈가 노릇하게 부풀었어.",
                BadLine = "음… 반죽부터 굽기까지 길었는데 어딘가 아쉬워. 다음엔 시간을 더 지켜 보자.",
            };
            s.Changed = () => course.Measure = s.Summary();
            course.Reset = s.Reset;
            course.DrawResult = (art, k) =>
            {
                PizzaGame.ResultPeel(art, s, k.Time);
                k.Parts.Draw(art);
            };
            course.Steps = new[]
            {
                new PotatoKitchen.StepDef
                {
                    Name = "구멍 셋에 소금 · 설탕 · 이스트", Time = 30, Demo = PotatoKitchen.Demo.Tap,
                    Make = k => new FlourHolesGame(k, s),
                    Desc = "큰 볼의 강력분 500g에 구멍 세 개를 파고, 구멍마다 소금·설탕 20g·드라이이스트 5g을 따로 넣어요. 소금은 원문에 없어 정한 보완값 8g이에요.",
                    Hint = "구멍 × 3 → 소금 8g → 설탕 20g → 이스트 5g", Clue = "원문 1번 · 강력분에 구멍 3개, 각 구멍에 소금 설탕 이스트"
                },
                new PotatoKitchen.StepDef
                {
                    Name = "천천히 섞고 물 300ml · 치대기", Time = 36, Demo = PotatoKitchen.Demo.Tap,
                    Make = k => new MixKneadGame(k, s),
                    Desc = "가루를 천천히 섞고 부드러운 가염버터 30g과 올리브유 10ml를 넣어요. 물 300ml를 붓고 매끈하게 치대요. 버터 투입 순서와 오일 양은 원문에 없어 정한 보완값이에요.",
                    Hint = "섞기 → 버터 1 → 오일 1 → 물 300ml → 치대기", Clue = "원문 2번 + 보완 · 빠진 버터와 오일을 넣은 뒤 물과 치대기"
                },
                new PotatoKitchen.StepDef
                {
                    Name = "랩 씌워 1시간 휴지 · 반 자르기", Time = 32, Demo = PotatoKitchen.Demo.Tap,
                    Make = k => new ProofCutGame(k, s),
                    Desc = "랩을 씌운 반죽을 전등만 켠 오븐 안에 두고 1시간쯤, 두 배로 부풀면 꺼내요. 게임에서는 1초가 6분이에요. 꺼낸 반죽은 칼이 가운데 왔을 때 반으로 잘라요. 하루 더 숙성은 선택이라 건너뛰어요.",
                    Hint = "두 배로 부풀면 꺼내기 → 가운데서 자르기", Clue = "원문 3~5번 · 따뜻한 곳에서 1시간, 반갈죽"
                },
                new PotatoKitchen.StepDef
                {
                    Name = "반죽 고르게 펴기", Time = 30, Demo = PotatoKitchen.Demo.Tap,
                    Make = k => new StretchGame(k, s),
                    Desc = "밀대로 반죽을 돌아가며 밀어 지름 30cm쯤 둥글게 펴요. 한쪽만 밀면 찌그러져요. 화면을 누르면 누른 쪽을, 키를 누르면 차례대로 밀어요.",
                    Hint = "돌아가며 밀어 30cm 원", Clue = "원문 6번 · 반죽을 고르게 펴서 모양을 잡아 준 뒤"
                },
                new PotatoKitchen.StepDef
                {
                    Name = "갈릭마요 만들기", Time = 36, Demo = PotatoKitchen.Demo.Tap,
                    Make = k => new GarlicMayoGame(k, s),
                    Desc = "마늘 두 개를 갈아 넣고 마요네즈 2큰술, 연유 2큰술, 소금 한꼬집, 후추 한꼬집을 넣어 고루 섞어요.",
                    Hint = "마늘 2개 → 마요 2 → 연유 2 → 소금·후추 한꼬집 → 섞기", Clue = "재료 · 갈릭마요 소스"
                },
                new PotatoKitchen.StepDef
                {
                    Name = "갈릭마요 발라 토치로 그을리기", Time = 34, Demo = PotatoKitchen.Demo.Hold,
                    Make = k => new SpreadTorchGame(k, s),
                    Desc = "누르고 있는 동안 갈릭마요를 넓게 펴 발라요. 가장자리는 남겨요. 다음엔 누르고 있는 동안 토치로 겉을 약간만 그을려요. 오래 대면 타요.",
                    Hint = "누르고 있기: 넓게 바르기 → 약간 그을리기", Clue = "원문 6~7번 · 갈릭마요를 넓게, 토치로 약간 태우면"
                },
                new PotatoKitchen.StepDef
                {
                    Name = "오븐 위층 230도 5~6분", Time = 30, Demo = PotatoKitchen.Demo.Tap,
                    Make = k => new FirstBakeGame(k, s),
                    Desc = "다이얼을 230도에 맞추고 위층에 넣어 5~6분 구워요. 빵이 먼저 익어야 토핑 무게를 버텨요. 게임에서는 1분이 1초예요.",
                    Hint = "230도 → 위층 → 5~6분에 꺼내기", Clue = "원문 8번 · 오븐 위층 230도 5~6분"
                },
                new PotatoKitchen.StepDef
                {
                    Name = "토마토·양파·치즈·페퍼로니", Time = 44, Demo = PotatoKitchen.Demo.Tap,
                    Make = k => new ToppingGame(k, s),
                    Desc = "마요 위에 토마토 소스를 넓게, 수분을 날린 다진 양파, 모짜렐라 약간, 페퍼로니, 마지막으로 모짜렐라를 덮어요. 순서대로 하나씩 올려요.",
                    Hint = "소스 → 양파 → 치즈 약간 → 페퍼로니 → 치즈 덮기", Clue = "원문 9번 · 토마토 소스, 양파, 모짜렐라 약간, 페퍼로니, 모짜렐라"
                },
                new PotatoKitchen.StepDef
                {
                    Name = "230도 8~10분 굽기", Time = 26, Demo = PotatoKitchen.Demo.Tap,
                    Make = k => new SecondBakeGame(k, s),
                    Desc = "다시 230도 오븐에 8~10분 구워요. 치즈가 녹아 노릇한 점이 생기면 꺼내요. 게임에서는 1분이 약 0.9초예요.",
                    Hint = "치즈가 노릇해지는 8~10분에 꺼내기", Clue = "원문 10번 · 230도에 8~10분"
                }
            };
            course.Measure = s.Summary();
            return course;
        }
    }

    // ====================================================================== shared
    internal abstract class PizzaGame : LabGame
    {
        protected readonly PizzaState S;
        protected static readonly Vector2 Board = new Vector2(150, 100);
        protected const float BaseRx = 72, Flat = .62f;
        private static PixelSprite pin, packet, peel;

        protected PizzaGame(KitchenContext k, PizzaState s) : base(k) => S = s;

        protected override void Commit() => S.Changed?.Invoke();

        /// <summary>A wooden rolling pin with thin handles.</summary>
        protected static PixelSprite Pin => pin ??= Make(78, 9, (x, y) =>
        {
            bool handle = x < 9 || x > 68;
            if (handle && (y < 2 || y > 6))
                return None;
            float l = .82f - y / 9f * .6f + (handle ? -.1f : 0) + (Vn(x / 9f, 1) - .5f) * .1f;
            return Sh(KitchenArt.Board, l, x, y);
        }, KitchenArt.Out);

        /// <summary>A small foil packet of 드라이이스트, torn open at the top.</summary>
        protected static PixelSprite Packet => packet ??= Make(26, 32, (x, y) =>
        {
            if (y < 3 && (x + y) % 3 == 0)
                return None;
            float u = x / 26f;
            if (y > 11 && y < 21)
                return Sh(Ramp("#8a5a1a", "#c08a3a", "#e2b462"), .9f - u * .6f, x, y);
            return Sh(Ramp("#8a8c96", "#b4b6c0", "#d6d8e0", "#f2f2f6"), .95f - u * .7f + (y < 3 ? .1f : 0), x, y);
        }, KitchenArt.Out);

        /// <summary>The pizza on its tray on one of the oven racks, seen through the glass.</summary>
        protected void OvenPizza(PixelCanvas a, bool upper, PizzaLook look, float meanR, float slide)
        {
            float y = OvenArt.RackY(upper) + slide * 26, rx = 64 * Mathf.Max(.5f, meanR) * (1 + slide * .12f), ry = rx * .22f;
            float cx = OvenArt.Cx;
            a.Ellipse(cx, y + 3, rx + 6, ry + 3, KitchenArt.Out);
            a.Ellipse(cx, y + 2, rx + 5, ry + 2, Sh(KitchenArt.Steel, .32f, 0, 0));
            a.FillRect(cx - rx - 5, y + 2, rx * 2 + 10, 1, KitchenArt.Steel[3]);
            PizzaArt.Pizza(a, cx, y - 1, rx, ry, look, K.Time);
        }

        // ------------------------------------------------------------------ result

        public static void ResultPeel(PixelCanvas a, PizzaState s, float time)
        {
            const float cx = 100, cy = 96;
            peel ??= PizzaArt.Peel;
            a.Ellipse(cx + 6, cy + 30, 92, 18, Rgba(0, 0, 0, .3f));
            a.Blit(peel, cx - 86, cy - 60);
            PizzaArt.Pizza(a, cx, cy, 72, 72 * .6f, s.Look, time);
            for (int i = 0; i < 4; i++)
            {
                float drift = (time * 4 + i * 5) % 6;
                for (int j = 0; j < 18; j++)
                {
                    float rise = j + drift;
                    float sx = cx - 30 + i * 20 + Mathf.Sin(rise * .28f - time * 1.6f + i * 2.1f) * (1 + rise * .1f);
                    float alpha = .16f * Mathf.Clamp01(j / 3f) * (1 - rise / 24f);
                    a.Blend(Mathf.RoundToInt(sx), Mathf.RoundToInt(cy - 34 - rise), new Color32(255, 250, 240, 255), alpha);
                }
            }
        }
    }

    // ====================================================================== 1. 강력분에 구멍 셋 · 소금 설탕 이스트
    internal sealed class FlourHolesGame : PizzaGame
    {
        private enum Phase { Holes, Salt, Sugar, Yeast }
        private static readonly Vector2 Mound = new Vector2(150, 90);
        private static readonly Vector2 ShakerAt = new Vector2(270, 86), SugarAt = new Vector2(250, 120), YeastAt = new Vector2(20, 104);
        private Phase phase;
        private int holes, salt, sugar, yeast;
        private float poke, pour, wait;

        public FlourHolesGame(KitchenContext k, PizzaState s) : base(k, s)
        {
            S.Holes = 0;
            S.Salt = S.Sugar = S.Yeast = 0;
        }

        private Vector2 Hole(int i) => PizzaArt.HoleSpots(Mound.x, Mound.y)[i];

        public override void Update(float dt, bool active)
        {
            idle += dt;
            poke = Mathf.Max(0, poke - dt);
            pour = Mathf.Max(0, pour - dt);
            wait = Mathf.Max(0, wait - dt);
            if (!active || Done || wait > 0)
                return;
            switch (phase)
            {
                case Phase.Holes when holes >= 3:
                    phase = Phase.Salt;
                    break;
                case Phase.Salt when Settled(salt, 8):
                    phase = Phase.Sugar;
                    break;
                case Phase.Sugar when Settled(sugar, 18):
                    phase = Phase.Yeast;
                    break;
                case Phase.Yeast when Settled(yeast, 4.5f):
                    End();
                    break;
            }
        }

        public override void Down(Vector2 p)
        {
            if (Near(p, Mound.x, Mound.y, 80, 50) || p.x > 230 || p.x < 60)
                Submit();
        }

        public override void Submit()
        {
            if (Done || wait > 0)
                return;
            idle = 0;
            switch (phase)
            {
                case Phase.Holes:
                    Vector2 h = Hole(holes);
                    holes++;
                    S.Holes = holes;
                    poke = .3f;
                    if (holes >= 3)
                        wait = .45f;
                    K.Play(Sfx.Tap);
                    for (int i = 0; i < 6; i++)
                        K.Parts.Emit(h.x + (R - .5f) * 8, h.y, (R - .5f) * 30, -10 - R * 20, Hex("#fbf7ee"), .45f, 80, 1, h.y + 4, true);
                    break;
                case Phase.Salt:
                    salt++;
                    S.Salt = salt;
                    Sprinkle(Hole(0), Hex("#f6f6fa"));
                    break;
                case Phase.Sugar:
                    sugar += 5;
                    S.Sugar = sugar;
                    Sprinkle(Hole(1), Hex("#ffffff"));
                    break;
                case Phase.Yeast:
                    yeast++;
                    S.Yeast = yeast;
                    Sprinkle(Hole(2), Hex("#a07a44"));
                    break;
            }

            Commit();
        }

        private void Sprinkle(Vector2 at, Color32 col)
        {
            pour = .35f;
            K.Play(Sfx.Salt);
            for (int i = 0; i < 8; i++)
                K.Parts.Emit(at.x + (R - .5f) * 4, at.y - 16, (R - .5f) * 8, 20 + R * 20, col, .5f, 200, 1, at.y + (R - .5f) * 2, true);
        }

        private void End()
        {
            int a = Band(salt, 8, 8, 5, 11), b = Band(sugar, 18, 22, 13, 28), c = Band(yeast, 4.5f, 5.5f, 3, 7);
            int score = (a + b * 2 + c * 2) / 5;
            string note = score >= 90 ? "구멍마다 따로 넣어 이스트가 소금에 바로 닿지 않았어요"
                : c < 100 ? (yeast < 4.5f ? "이스트가 모자라 잘 안 부풀 거예요" : "이스트가 많아 시큼한 냄새가 나요")
                : b < 100 ? "설탕 양이 20g에서 벗어났어요"
                : "소금 양이 맞지 않아요";
            Grade(score, note);
        }

        public override (int, string) Timeout()
        {
            S.Holes = holes;
            S.Salt = salt;
            S.Sugar = sugar;
            S.Yeast = yeast;
            Commit();
            return ((int)phase * 15, "구멍 셋을 파고 소금, 설탕, 이스트를 차례로 넣어요");
        }

        public override void Skip()
        {
            S.Holes = 3;
            S.Salt = 8;
            S.Sugar = 20;
            S.Yeast = 5;
        }

        public override string Measure() => $"강력분 500g · 구멍 {holes}/3 · 소금 {salt}g · 설탕 {sugar}g · 이스트 {yeast}g";

        public override void Gauges(List<Gauge> list)
        {
            switch (phase)
            {
                case Phase.Holes:
                    list.Add(Plain($"구멍 파기 {holes}/3", holes / 3f, $"{holes}/3"));
                    break;
                case Phase.Salt:
                    list.Add(Zone("소금 (첫 번째 구멍)", salt, 16, 7.9f, 8.1f, $"{salt}g", "8g"));
                    break;
                case Phase.Sugar:
                    list.Add(Zone("설탕 (두 번째 구멍)", sugar, 40, 18, 22, $"{sugar}g", "20g"));
                    break;
                default:
                    list.Add(Zone("드라이이스트 (세 번째 구멍)", yeast, 10, 4.5f, 5.5f, $"{yeast}g", "5g"));
                    break;
            }
        }

        public override void Art(PixelCanvas a)
        {
            a.Blit(KitchenArt.MixBowl, 68, 41);
            PizzaArt.FlourMound(a, Mound.x, Mound.y, holes, salt / 8f, sugar / 20f, yeast / 5f, 0, 0);
            a.Blit(KitchenArt.Shaker, ShakerAt.x - 10, ShakerAt.y - 15);
            a.Blit(DongpoArt.SugarBowl, SugarAt.x - 23, SugarAt.y - 16);
            a.Blit(Packet, YeastAt.x - 13, YeastAt.y - 16);
        }

        public override void ArtTop(PixelCanvas a)
        {
            if (Done)
                return;
            if (phase == Phase.Holes && holes < 3)
            {
                Vector2 h = Hole(holes);
                float drop = poke > 0 ? 6 : 0;
                a.BlitScaled(HandDown, h.x - 12, h.y - 30 + drop, 24, 26);
                return;
            }

            if (phase == Phase.Holes)
                return;
            int i = phase == Phase.Salt ? 0 : phase == Phase.Sugar ? 1 : 2;
            Vector2 hole = Hole(i);
            Vector2 prop = i == 0 ? ShakerAt : i == 1 ? SugarAt : YeastAt;
            if (pour > 0)
            {
                // The ingredient held over its own hole.
                if (i == 0)
                    a.BlitRotated(KitchenArt.Shaker, hole.x + 4, hole.y - 26 + Bob(40, 1), 2.6f, -10, -15);
                else
                    DongpoArt.Spoon(a, hole.x + 2, hole.y - 14, i == 1 ? Hex("#f4f0ea") : Hex("#a07a44"), 1 - pour / .35f, i == 1);
            }
            else
            {
                Arrow(a, prop.x, prop.y - 20);
                Arrow(a, hole.x, hole.y - 6);
            }
        }
    }

    // ====================================================================== 2. 천천히 섞고 물 · 치대기
    internal sealed class MixKneadGame : PizzaGame
    {
        private enum Phase { Mix, Butter, Oil, Water, Knead }
        private static readonly Vector2 Mound = new Vector2(150, 90);
        private Phase phase;
        private int strokes, water;
        private int butter, oil;
        private float last = -9, spill, squash, pour, wait, rushed;

        public MixKneadGame(KitchenContext k, PizzaState s) : base(k, s)
        {
            S.Water = 0;
            S.Butter = S.Oil = 0;
            S.Smooth = 0;
            S.Spill = 0;
        }

        private float WetFactor => water >= 260 && water <= 340 ? 1 : Mathf.Lerp(.45f, 1, 1 - Mathf.Clamp01(Mathf.Abs(water - 300) / 120f - 1 / 3f));

        public override void Update(float dt, bool active)
        {
            idle += dt;
            squash = Mathf.Max(0, squash - dt * 3);
            pour = Mathf.Max(0, pour - dt);
            wait = Mathf.Max(0, wait - dt);
            rushed = Mathf.Max(0, rushed - dt);
            if (!active || Done || wait > 0)
                return;
            switch (phase)
            {
                case Phase.Mix when strokes >= 5:
                    phase = Phase.Butter;
                    break;
                case Phase.Butter when Settled(butter, 1):
                    phase = Phase.Oil;
                    break;
                case Phase.Oil when Settled(oil, 1):
                    phase = Phase.Water;
                    break;
                case Phase.Water when Settled(water, 280):
                    phase = Phase.Knead;
                    break;
                case Phase.Knead when S.Smooth >= .999f || Settled(S.Smooth, .9f):
                    End();
                    break;
            }
        }

        public override void Down(Vector2 p) => Submit();

        public override void Submit()
        {
            if (Done || wait > 0)
                return;
            idle = 0;
            switch (phase)
            {
                case Phase.Mix:
                    if (K.Time - last < .28f)
                    {
                        // Stirred too fast: the flour flies out of the bowl.
                        spill += .1f;
                        rushed = .8f;
                        K.Play(Sfx.Bad);
                        for (int i = 0; i < 14; i++)
                            K.Parts.Emit(Mound.x + (R - .5f) * 90, Mound.y - 10, (R - .5f) * 90, -30 - R * 40, Hex("#fbf7ee"), .7f, 120, 1, 150, true);
                    }
                    else
                        K.Play(Sfx.Stir);
                    last = K.Time;
                    strokes++;
                    if (strokes >= 5)
                        wait = .4f;
                    break;
                case Phase.Butter:
                    butter++;
                    S.Butter = butter * 30;
                    pour = .45f;
                    K.Play(Sfx.Plop);
                    break;
                case Phase.Oil:
                    oil++;
                    S.Oil = oil * 10;
                    pour = .45f;
                    K.Play(Sfx.Pour);
                    break;
                case Phase.Water:
                    water += 50;
                    S.Water = water;
                    pour = .45f;
                    K.Play(Sfx.Pour);
                    break;
                case Phase.Knead:
                    S.Smooth = Mathf.Min(1, S.Smooth + .085f * WetFactor);
                    squash = 1;
                    K.Play(Sfx.Plop);
                    K.Shake = .06f;
                    break;
            }

            Commit();
        }

        private void End()
        {
            S.Spill = spill;
            int mix = spill <= 0 ? 100 : spill < .25f ? 75 : 45;
            int wet = Band(water, 280, 320, 230, 370);
            int knead = Band(S.Smooth, .88f, 1, .6f, 1);
            int fat = (Band(butter, 1, 1, 0, 2) + Band(oil, 1, 1, 0, 2)) / 2;
            int score = (mix + wet * 2 + knead * 2 + fat * 2) / 7;
            string note = score >= 90 ? "가루를 날리지 않고 섞어 물 300ml로 매끈하게 치댔어요"
                : wet < 100 ? (water < 280 ? "물이 모자라 반죽이 뻑뻑해요" : "물이 많아 반죽이 질척해요")
                : mix < 100 ? "너무 빨리 섞어 가루가 날렸어요"
                : "덜 치대서 반죽이 거칠어요";
            Grade(score, note);
        }

        public override (int, string) Timeout()
        {
            S.Water = water;
            S.Spill = spill;
            Commit();
            return ((int)phase * 20, "천천히 섞고, 물 300ml를 붓고, 매끈해질 때까지 치대요");
        }

        public override void Skip()
        {
            S.Water = 300;
            S.Butter = 30;
            S.Oil = 10;
            S.Smooth = 1;
            S.Spill = 0;
        }

        public override string Measure() => $"버터 {S.Butter:0}g · 오일 {S.Oil:0}ml · 물 {water}ml";

        public override void Gauges(List<Gauge> list)
        {
            switch (phase)
            {
                case Phase.Mix:
                    list.Add(Zone("천천히 섞기", strokes, 5, 4.6f, 5, $"{strokes}/5", "천천히"));
                    break;
                case Phase.Butter:
                    list.Add(Zone("부드러운 가염버터", butter, 3, .9f, 1.1f, $"{butter * 30}g", "30g 1번"));
                    break;
                case Phase.Oil:
                    list.Add(Zone("올리브유", oil, 3, .9f, 1.1f, $"{oil * 10}ml", "10ml 1번"));
                    break;
                case Phase.Water:
                    list.Add(Zone("물", water, 450, 280, 320, $"{water}ml", "300ml"));
                    break;
                default:
                    list.Add(Zone("치대기 · 반죽 매끈함", S.Smooth, 1, .9f, 1, $"{S.Smooth * 100:0}%", "매끈"));
                    break;
            }
        }

        public override Callout? Shout => rushed > 0 ? new Callout("천천히!", "#ffb08a") : (Callout?)null;

        public override void Art(PixelCanvas a)
        {
            a.Blit(KitchenArt.MixBowl, 68, 41);
            if (phase == Phase.Butter)
                SotbapArt.Butter(a, 265, 130, butter > 0 ? 0 : 1);
            if (phase == Phase.Oil)
                a.Blit(MapoArt.OilBottle, 258, 92);
            if (phase != Phase.Knead)
            {
                float mixed = phase == Phase.Mix ? strokes / 5f * .45f : .45f;
                PizzaArt.FlourMound(a, Mound.x, Mound.y, strokes < 2 ? S.Holes : 0, S.Salt, S.Sugar / 20f, S.Yeast / 5f, water / 300f, 0);
                if (butter > 0)
                    SotbapArt.Butter(a, Mound.x - 10, Mound.y - 7, .6f);
                if (mixed > 0)
                    for (int i = 0; i < 14 * mixed; i++)
                        a.FillRect(Mathf.Round(Mound.x + (Hash(i, 3) - .5f) * 80), Mathf.Round(Mound.y + (Hash(i, 7) - .5f) * 34), 1, 1,
                            i % 3 == 0 ? Hex("#a07a44") : Hex("#ffffff"));
                return;
            }

            // Shaggy lumps and loose flour around the dough until it comes together.
            float sm = S.Smooth;
            for (int i = 0; i < 26 * (1 - sm); i++)
            {
                float x = Mound.x + (Hash(i, 11) - .5f) * 110, y = Mound.y + 4 + (Hash(i, 13) - .5f) * 52;
                if (Sq((x - Mound.x) / 62) + Sq((y - Mound.y - 4) / 30) < 1)
                    a.Ellipse(x, y, 2 + Hash(i, 5) * 2, 1.5f + Hash(i, 9), Hex("#e6d7b8"));
            }

            PizzaArt.DoughBall(a, Mound.x, Mound.y + 4, 30, sm, 1, squash, 7);
        }

        public override void ArtTop(PixelCanvas a)
        {
            if (Done)
                return;
            switch (phase)
            {
                case Phase.Mix:
                {
                    float ang = K.Time * 2.4f;
                    DongpoArt.Spoon(a, Mound.x + Mathf.Cos(ang) * 34, Mound.y + Mathf.Sin(ang) * 14, Hex("#efe6d4"), 0);
                    break;
                }
                case Phase.Butter:
                    Arrow(a, 265, 109);
                    break;
                case Phase.Oil:
                    if (pour > 0)
                    {
                        a.BlitRotated(MapoArt.OilBottle, Mound.x + 24, Mound.y - 29, -2, -8, -24);
                        a.FillRect(Mound.x + 2, Mound.y - 20, 2, 16, Hex("#dcb346"));
                    }
                    else Arrow(a, 265, 83);
                    break;
                case Phase.Water:
                {
                    float tilt = pour > 0 ? -1.9f : -1.1f;
                    a.BlitRotated(UdonArt.WaterBottle, 214, 40, tilt, -11, -27);
                    if (pour > 0)
                        for (int y = 46; y < Mound.y - 4; y++)
                            a.FillRect(196 - (y - 46) * .55f, y, 2, 1, Hex("#a8d8ec"), .85f);
                    else
                        Arrow(a, 214, 14);
                    break;
                }
                default:
                {
                    float press = squash * 8;
                    a.BlitScaled(HandDown, Mound.x - 30, Mound.y - 34 + press, 26, 28);
                    a.BlitScaled(HandDown, Mound.x + 4, Mound.y - 34 + press, 26, 28);
                    break;
                }
            }
        }
    }

    // ====================================================================== 3. 1시간 휴지 · 반 자르기
    internal sealed class ProofCutGame : PizzaGame
    {
        private enum Phase { Proof, Cut, Split }
        private const float BowlX = 142, BowlY = 128, CutY = 98, CutX = 160;
        private static PixelSprite board;
        private Phase phase;
        private float minutes, rise = 1, knife = .2f, dir = 1, split, wait;

        public ProofCutGame(KitchenContext k, PizzaState s) : base(k, s)
        {
            S.Rise = 1;
            S.RiseMin = 0;
        }

        private float Rate => Mathf.Clamp(S.Yeast / 5f, .3f, 1.5f) * Mathf.Lerp(.85f, 1, Mathf.Clamp01(S.Sugar / 20f)) * (S.Smooth > .7f ? 1 : .85f);
        private float Pct => knife * 100;

        public override void Update(float dt, bool active)
        {
            wait = Mathf.Max(0, wait - dt);
            if (phase == Phase.Split)
            {
                split = Mathf.Min(1, split + dt * 2.5f);
                if (split >= 1 && wait <= 0)
                    End();
                return;
            }

            if (!active || Done || wait > 0)
                return;
            if (phase == Phase.Proof)
            {
                minutes += dt * 6;
                rise = 1 + minutes / 60f * Rate;
                S.Rise = rise;
                S.RiseMin = minutes;
                if (rise > 2.9f)
                    Submit();
            }
            else
            {
                knife += dir * dt * .3f;
                if (knife > .85f || knife < .15f)
                {
                    dir = -dir;
                    knife = Mathf.Clamp(knife, .15f, .85f);
                }
            }
        }

        public override void Down(Vector2 p) => Submit();

        public override void Submit()
        {
            if (Done || wait > 0)
                return;
            if (phase == Phase.Proof)
            {
                phase = Phase.Cut;
                wait = .5f;
                K.Play(Sfx.Tap);
                Commit();
            }
            else if (phase == Phase.Cut)
            {
                S.Cut = Pct;
                phase = Phase.Split;
                wait = .5f;
                K.Play(Sfx.Stamp);
                K.Shake = .1f;
                Commit();
            }
        }

        private void End()
        {
            int proof = Band(rise, 1.8f, 2.2f, 1.5f, 2.6f);
            int cut = Band(S.Cut, 47, 53, 40, 60);
            int score = (proof * 3 + cut * 2) / 5;
            string note = score >= 90 ? "두 배로 부푼 반죽을 딱 반으로 갈랐어요"
                : proof < 100 ? (rise < 1.8f ? "덜 부풀어 도우가 딱딱해요" : "너무 부풀어 반죽이 꺼지고 시큼해요")
                : "반으로 고르게 자르지 못했어요";
            Grade(score, note);
        }

        public override (int, string) Timeout()
        {
            if (phase != Phase.Proof)
                S.Cut = Pct;
            Commit();
            return (phase == Phase.Proof ? 0 : 40, "두 배로 부풀면 꺼내고, 칼이 가운데 오면 잘라요");
        }

        public override void Skip()
        {
            S.Rise = 2;
            S.RiseMin = 60;
            S.Cut = 50;
        }

        public override string Measure() => phase == Phase.Proof ? $"휴지 {minutes:0}분 · {rise:0.0}배" : $"{S.RiseMin:0}분 · {S.Rise:0.0}배 · 자르기 {Pct:0}%";

        public override void Gauges(List<Gauge> list)
        {
            if (phase == Phase.Proof)
                list.Add(Zone("부풀기", rise, 3, 1.8f, 2.2f, $"{rise:0.0}배 · {minutes:0}분", "약 2배 · 1시간"));
            else
                list.Add(Zone("자르는 자리", phase == Phase.Cut ? Pct : S.Cut, 100, 47, 53, $"{(phase == Phase.Cut ? Pct : S.Cut):0}%", "반으로"));
        }

        public override Callout? Shout =>
            phase == Phase.Proof && rise >= 1.8f && rise <= 2.2f ? new Callout("두 배!", "#a8dcb0") : (Callout?)null;

        public override void Art(PixelCanvas a)
        {
            if (phase == Phase.Proof)
            {
                // Oven with only the lamp on: a warm place for the dough to rise.
                OvenArt.Back(a, 0, true, K.Time);
                SteelBowl(a, BowlX, BowlY, 40, 10, 16, c =>
                {
                    PizzaArt.DoughBall(c, BowlX, BowlY + 2 - (rise - 1) * 7, 24, 1, rise, .3f, 3);
                    PizzaArt.Wrap(c, BowlX, BowlY, 41, 10, (rise - 1) * 12);
                });
                OvenArt.Front(a, 50, false, K.Time);
                return;
            }

            board ??= KitchenArt.CuttingBoard(236, 104);
            a.Blit(board, 42, 44);
            Dusting(a, CutX, CutY + 4, 90, 38);
            float rx = 24 * Mathf.Pow(Mathf.Max(.5f, S.Rise), .45f) * (1 + .6f * .35f);
            if (phase == Phase.Cut)
            {
                PizzaArt.DoughBall(a, CutX, CutY, 24, 1, S.Rise, .6f, 5);
                return;
            }

            float at = CutX - rx + S.Cut / 100f * rx * 2, gap = split * 5;
            PizzaArt.DoughBall(a, CutX - gap, CutY, 24, 1, S.Rise, .6f, 5, -1e6f, at - gap - 1);
            PizzaArt.DoughBall(a, CutX + gap, CutY, 24, 1, S.Rise, .6f, 5, at + gap, 1e6f);
        }

        public override void ArtTop(PixelCanvas a)
        {
            if (Done || phase != Phase.Cut)
                return;
            float rx = 24 * Mathf.Pow(Mathf.Max(.5f, S.Rise), .45f) * (1 + .6f * .35f);
            Knife(a, CutX - rx + knife * rx * 2, CutY - 6);
        }
    }

    // ====================================================================== 4. 반죽 고르게 펴기
    internal sealed class StretchGame : PizzaGame
    {
        private static readonly int[] Order = { 0, 4, 2, 6, 1, 5, 3, 7 };
        private readonly float[] r;
        private int next, sector;
        private float rolling;

        public StretchGame(KitchenContext k, PizzaState s) : base(k, s)
        {
            float size = .42f * Mathf.Sqrt(Mathf.Clamp(S.Cut / 50f, .6f, 1.4f));
            r = PizzaState.Even(size);
            S.Radii = (float[])r.Clone();
        }

        private float Diameter
        {
            get
            {
                float m = 0;
                foreach (float x in r)
                    m += x;
                return m / r.Length * 30;
            }
        }

        private float Roundness => Mathf.Min(r) / Mathf.Max(r);

        public override void Update(float dt, bool active)
        {
            idle += dt;
            rolling = Mathf.Max(0, rolling - dt);
            // The dough springs back a little towards an even round.
            float mean = Diameter / 30;
            for (int i = 0; i < r.Length; i++)
                r[i] += (mean - r[i]) * Mathf.Min(1, dt * .35f);
            S.Radii = (float[])r.Clone();
            if (active && !Done && Settled(Diameter, 28))
                End();
        }

        public override void Down(Vector2 p)
        {
            if (Done)
                return;
            float ang = Mathf.Atan2((p.y - Board.y) / (BaseRx * Flat), (p.x - Board.x) / BaseRx);
            Roll(((Mathf.RoundToInt(ang / (Mathf.PI / 4)) % 8) + 8) % 8);
        }

        public override void Submit()
        {
            if (!Done)
                Roll(Order[next++ % Order.Length]);
        }

        private void Roll(int i)
        {
            idle = 0;
            r[i] += .16f;
            r[(i + 1) % 8] += .08f;
            r[(i + 7) % 8] += .08f;
            r[(i + 2) % 8] += .04f;
            r[(i + 6) % 8] += .04f;
            sector = i;
            rolling = .35f;
            S.Radii = (float[])r.Clone();
            K.Play(Sfx.Peel);
            Commit();
        }

        private void End()
        {
            S.Radii = (float[])r.Clone();
            float d = Diameter, round = Roundness;
            int size = Band(d, 28, 32, 24, 36), shape = Band(round, .86f, 1, .72f, 1);
            int score = (size * 3 + shape * 2) / 5;
            string note = score >= 90 ? "지름 30cm로 고르게 둥글게 폈어요"
                : size < 100 ? (d < 28 ? "도우가 작고 두꺼워요" : "너무 얇게 펴서 찢어질 것 같아요")
                : "한쪽만 밀어 모양이 찌그러졌어요";
            Grade(score, note);
        }

        public override (int, string) Timeout()
        {
            S.Radii = (float[])r.Clone();
            Commit();
            return (Mathf.RoundToInt(Mathf.Clamp01(Diameter / 30) * 50), "돌아가며 밀어 지름 30cm로 펴요");
        }

        public override void Skip() => S.Radii = PizzaState.Even(1);

        public override string Measure() => $"지름 {Diameter:0}cm · 둥글기 {Roundness * 100:0}%";

        public override void Gauges(List<Gauge> list) =>
            list.Add(Zone("지름", Diameter, 40, 28, 32, $"{Diameter:0}cm · 둥글기 {Roundness * 100:0}%", "30cm"));

        public override void Art(PixelCanvas a)
        {
            Dusting(a, Board.x, Board.y + 2, 120, 70);
            PizzaArt.Pizza(a, Board.x, Board.y, BaseRx, BaseRx * Flat, new PizzaLook { Radii = r });
        }

        public override void ArtTop(PixelCanvas a)
        {
            if (Done)
                return;
            if (rolling <= 0)
            {
                a.BlitRotated(Pin, 262, 156, .25f, -Pin.W / 2f, -Pin.H / 2f);
                return;
            }

            // The pin rolls out from the middle towards the side being stretched.
            float ang = sector * Mathf.PI / 4, t = 1 - rolling / .35f;
            float dist = r[sector] * (.25f + .6f * t);
            float x = Board.x + Mathf.Cos(ang) * dist * BaseRx, y = Board.y + Mathf.Sin(ang) * dist * BaseRx * Flat;
            float screen = Mathf.Atan2(Mathf.Sin(ang) * Flat, Mathf.Cos(ang));
            a.BlitRotated(Pin, Mathf.Round(x), Mathf.Round(y), screen + Mathf.PI / 2, -Pin.W / 2f, -Pin.H / 2f);
        }
    }

    // ====================================================================== 5. 갈릭마요 만들기
    internal sealed class GarlicMayoGame : PizzaGame
    {
        private enum Phase { Garlic, Mayo, Milk, Salt, Pepper, Mix }
        private static readonly Vector2 Bowl = new Vector2(150, 116);
        private static readonly Vector2 MayoAt = new Vector2(228, 64), MilkAt = new Vector2(268, 70), SaltAt = new Vector2(232, 130),
            PepperAt = new Vector2(266, 130);
        private static readonly Color32 MayoC = Hex("#f6eccb"), MilkC = Hex("#f4e2b4"), GarlicC = Hex("#efe2b0");
        private Phase phase;
        private int grates, mayo, milk, salt, pepper, mix;
        private float act, wait;

        public GarlicMayoGame(KitchenContext k, PizzaState s) : base(k, s)
        {
            S.Garlic = S.MayoSp = S.MilkSp = S.MSalt = S.MPepper = S.Mixed = 0;
        }

        private float GarlicN => grates / 3f;

        public override void Update(float dt, bool active)
        {
            idle += dt;
            act = Mathf.Max(0, act - dt);
            wait = Mathf.Max(0, wait - dt);
            if (!active || Done || wait > 0)
                return;
            switch (phase)
            {
                case Phase.Garlic when Settled(GarlicN, 1.8f):
                case Phase.Mayo when Settled(mayo, 1.8f):
                case Phase.Milk when Settled(milk, 1.8f):
                case Phase.Salt when Settled(salt, .8f):
                    phase++;
                    break;
                case Phase.Pepper when Settled(pepper, .8f):
                    phase = Phase.Mix;
                    break;
                case Phase.Mix when mix >= 6:
                    End();
                    break;
            }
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
                case Phase.Garlic:
                    grates++;
                    K.Play(Sfx.Grate);
                    for (int i = 0; i < 5; i++)
                        K.Parts.Emit(Bowl.x - 4 + (R - .5f) * 10, Bowl.y - 20, (R - .5f) * 10, 10 + R * 10, GarlicC, .4f, 200, 1, Bowl.y + (R - .5f) * 6, true);
                    break;
                case Phase.Mayo:
                    mayo++;
                    K.Play(Sfx.Plop);
                    break;
                case Phase.Milk:
                    milk++;
                    K.Play(Sfx.Drip);
                    break;
                case Phase.Salt:
                    salt++;
                    Shake(Hex("#f6f6fa"));
                    break;
                case Phase.Pepper:
                    pepper++;
                    Shake(Hex("#2a2420"));
                    break;
                case Phase.Mix:
                    mix++;
                    K.Play(Sfx.Stir);
                    if (mix >= 6)
                        wait = .4f;
                    break;
            }

            S.Garlic = GarlicN;
            S.MayoSp = mayo;
            S.MilkSp = milk;
            S.MSalt = salt;
            S.MPepper = pepper;
            S.Mixed = mix / 6f;
            Commit();
        }

        private void Shake(Color32 col)
        {
            K.Play(Sfx.Salt);
            for (int i = 0; i < 6; i++)
                K.Parts.Emit(Bowl.x + (R - .5f) * 10, Bowl.y - 24, (R - .5f) * 14, 20 + R * 16, col, .45f, 200, 1, Bowl.y + (R - .5f) * 6, true);
        }

        private void End()
        {
            int g = Band(GarlicN, 1.8f, 2.2f, 1, 3), m = Band(mayo, 2, 2, 1, 3), c = Band(milk, 2, 2, 1, 3);
            int sp = (Band(salt, 1, 1, 1, 2) + Band(pepper, 1, 1, 1, 2)) / 2, x = Band(mix, 6, 99, 4, 99);
            int score = (g * 2 + m * 2 + c * 2 + sp + x) / 8;
            string note = score >= 90 ? "마늘 두 개, 마요 2, 연유 2큰술에 소금 후추 한꼬집. 고소하고 달큰해요"
                : g < 100 ? "마늘 양이 두 개에서 벗어났어요"
                : m < 100 || c < 100 ? "마요와 연유가 2큰술씩이 아니에요"
                : "소금이나 후추가 한꼬집이 아니에요";
            Grade(score, note);
        }

        public override (int, string) Timeout()
        {
            Commit();
            return ((int)phase * 12, "마늘, 마요, 연유, 소금, 후추를 차례로 넣고 섞어요");
        }

        public override void Skip()
        {
            S.Garlic = S.MayoSp = S.MilkSp = 2;
            S.MSalt = S.MPepper = 1;
            S.Mixed = 1;
        }

        public override string Measure() => $"마늘 {GarlicN:0.#}개 · 마요 {mayo}큰술 · 연유 {milk}큰술 · 소금 {salt}꼬집 · 후추 {pepper}꼬집";

        public override void Gauges(List<Gauge> list)
        {
            switch (phase)
            {
                case Phase.Garlic:
                    list.Add(Zone("마늘 갈기", GarlicN, 4, 1.8f, 2.2f, $"{GarlicN:0.#}개", "2개"));
                    break;
                case Phase.Mayo:
                    list.Add(Zone("마요네즈", mayo, 4, 1.8f, 2.2f, $"{mayo}큰술", "2큰술"));
                    break;
                case Phase.Milk:
                    list.Add(Zone("연유", milk, 4, 1.8f, 2.2f, $"{milk}큰술", "2큰술"));
                    break;
                case Phase.Salt:
                    list.Add(Zone("소금", salt, 3, .8f, 1.2f, $"{salt}꼬집", "한꼬집"));
                    break;
                case Phase.Pepper:
                    list.Add(Zone("후추", pepper, 3, .8f, 1.2f, $"{pepper}꼬집", "한꼬집"));
                    break;
                default:
                    list.Add(Zone("고루 섞기", mix, 6, 5.4f, 6, $"{mix}/6", "고루"));
                    break;
            }
        }

        public override void Art(PixelCanvas a)
        {
            // What is left on the counter: the cloves still to grate, the mayo bottle, the tin, salt and pepper.
            for (int i = 0; i < 2 - Mathf.FloorToInt(GarlicN); i++)
                a.Blit(PizzaArt.Garlic, 30 + i * 12, 132);
            a.Blit(PizzaArt.Mayo, MayoAt.x - 8, MayoAt.y - 18);
            a.Blit(PizzaArt.Milk, MilkAt.x - 9, MilkAt.y - 10);
            a.Blit(KitchenArt.Shaker, SaltAt.x - 10, SaltAt.y - 15);
            a.Blit(UdonArt.PepperShaker, PepperAt.x - UdonArt.PepperShaker.W / 2f, PepperAt.y - UdonArt.PepperShaker.H / 2f);
            if (phase != Phase.Garlic)
                a.Blit(KitchenArt.Grater, 10, 30);
            SteelBowl(a, Bowl.x, Bowl.y, 46, 15, 22, Contents);
        }

        private void Contents(PixelCanvas a)
        {
            float amount = mayo + milk + GarlicN * .5f;
            if (amount <= 0)
                return;
            float level = Mathf.Clamp01(amount / 5f), m = mix / 6f;
            float rx = 22 + 18 * level, ry = 6 + 5 * level, cy = Bowl.y + 4 - level * 3;
            Color32 baseC = milk > 0 ? MilkC : mayo > 0 ? MayoC : GarlicC;
            Color32 blend = Mix(Mix(MayoC, MilkC, milk / Mathf.Max(1f, mayo + milk)), GarlicC, .15f);
            for (int y = Mathf.FloorToInt(cy - ry); y <= cy + ry; y++)
            for (int x = Mathf.FloorToInt(Bowl.x - rx); x <= Bowl.x + rx; x++)
            {
                float e = Sq((x + .5f - Bowl.x) / rx) + Sq((y + .5f - cy) / ry);
                if (e > 1)
                    continue;
                Color32 c = Mix(baseC, blend, m);
                // Before mixing: a heap of mayo on the left, a glossy pool of 연유 on the right.
                if (m < 1)
                {
                    float mx = (x - (Bowl.x - 12)) / 12f, my = (y - (cy - 1)) / 5f;
                    if (mayo > 0 && mx * mx + my * my < Mathf.Min(1.4f, mayo * .6f))
                        c = Mix(Shade(MayoC, .78f - my * .2f - mx * .1f, x, y), c, m);
                }

                float light = .66f - (x - Bowl.x) / rx * .1f - (y - cy) / ry * .1f;
                if (e > .8f)
                    light -= .12f;
                if (Sq((x - Bowl.x + rx * .3f) / (rx * .25f)) + Sq((y - cy + ry * .4f) / (ry * .2f)) < 1)
                    light += .14f;
                a.Blend(x, y, Shade(c, light, x, y));
                // Grated garlic, salt and pepper specks.
                float h = Hash(x * 5, y * 3);
                if (h < GarlicN * .03f)
                    a.Blend(x, y, Hex("#d8c890"));
                else if (h > 1 - pepper * .025f)
                    a.Blend(x, y, Hex("#2a2420"));
            }
        }

        private static Color32 Shade(Color32 c, float light, int x, int y) => PizzaArt.Shade(c, light, x, y);

        public override void ArtTop(PixelCanvas a)
        {
            if (Done)
                return;
            switch (phase)
            {
                case Phase.Garlic:
                {
                    // The grater stands in the bowl; the clove slides down it with each stroke.
                    a.Blit(KitchenArt.Grater, Bowl.x - 31, Bowl.y - 100);
                    float slide = act > 0 ? (1 - act / .35f) * 24 : 0;
                    a.Blit(PizzaArt.Garlic, Bowl.x - 5, Bowl.y - 80 + slide);
                    break;
                }
                case Phase.Mayo:
                    if (act > 0)
                    {
                        a.BlitRotated(PizzaArt.Mayo, Bowl.x - 10, Bowl.y - 36, Mathf.PI, -8, -18);
                        for (int y = (int)Bowl.y - 18; y < Bowl.y - 2; y++)
                            a.FillRect(Bowl.x - 11, y, 3, 1, MayoC);
                    }
                    else
                        Arrow(a, MayoAt.x, MayoAt.y - 22);
                    break;
                case Phase.Milk:
                    if (act > 0)
                        DongpoArt.Spoon(a, Bowl.x + 10, Bowl.y - 10, MilkC, 1 - act / .35f);
                    else
                        Arrow(a, MilkAt.x, MilkAt.y - 14);
                    break;
                case Phase.Salt:
                case Phase.Pepper:
                {
                    PixelSprite sh = phase == Phase.Salt ? KitchenArt.Shaker : UdonArt.PepperShaker;
                    Vector2 at = phase == Phase.Salt ? SaltAt : PepperAt;
                    if (act > 0)
                        a.BlitRotated(sh, Bowl.x, Bowl.y - 34 + Bob(40, 1), 2.6f, -sh.W / 2f, -sh.H / 2f);
                    else
                        Arrow(a, at.x, at.y - 18);
                    break;
                }
                default:
                {
                    float ang = K.Time * (act > 0 ? 9 : 3);
                    DongpoArt.Spoon(a, Bowl.x + Mathf.Cos(ang) * 18, Bowl.y + 2 + Mathf.Sin(ang) * 5, MayoC, 0);
                    break;
                }
            }
        }
    }

    // ====================================================================== 6. 갈릭마요 바르고 토치
    internal sealed class SpreadTorchGame : PizzaGame
    {
        private enum Phase { Spread, Torch }
        private Phase phase;
        private bool holding;
        private float cover, torch, sound;

        public SpreadTorchGame(KitchenContext k, PizzaState s) : base(k, s)
        {
            S.Cover = 0;
            S.Torch = 0;
        }

        private float Amount => Mathf.Clamp((S.MayoSp + S.MilkSp) / 4f, .4f, 1.3f);
        private float Cap => Mathf.Min(1.25f, .7f + .35f * Amount);

        public override void Update(float dt, bool active)
        {
            sound -= dt;
            if (holding)
                idle = 0;
            else
                idle += dt;
            if (!active || Done)
                return;
            if (phase == Phase.Spread)
            {
                if (holding)
                {
                    cover = Mathf.Min(Cap, cover + dt * .3f * Mathf.Sqrt(Amount));
                    S.Cover = cover;
                    if (sound <= 0)
                    {
                        K.Play(Sfx.Stir);
                        sound = .5f;
                    }
                }

                if (Settled(cover, .85f) && !holding)
                {
                    phase = Phase.Torch;
                    idle = 0;
                }
            }
            else
            {
                if (holding)
                {
                    torch += dt * .25f;
                    S.Torch = torch;
                    if (sound <= 0)
                    {
                        K.Play(Sfx.Sizzle);
                        sound = .4f;
                    }

                    if (R < dt * 20)
                        K.Parts.Emit(Tip.x + (R - .5f) * 6, Tip.y, (R - .5f) * 8, -16 - R * 10, Rgba(220, 220, 210, .35f), .8f, -5, 2, float.NaN, false, true);
                }

                if (torch > 1.1f || Settled(torch, .35f) && !holding)
                    End();
            }

            Commit();
        }

        public override void Down(Vector2 p) => holding = !Done;
        public override void Up(Vector2 p) => holding = false;
        public override void Submit() => holding = !holding && !Done;

        private void End()
        {
            holding = false;
            int spread = Band(cover, .85f, 1, .6f, 1.12f), burn = Band(torch, .35f, .6f, .15f, .85f);
            int score = (spread + burn) / 2;
            string note = score >= 90 ? "갈릭마요를 넓게 펴 바르고 겉만 살짝 그을렸어요"
                : burn < 100 ? (torch < .35f ? "덜 그을려 불맛이 약해요" : "너무 태워 쓴맛이 나요")
                : cover < .85f ? "갈릭마요가 덜 발렸어요"
                : "가장자리까지 발라 테두리가 눅눅해요";
            Grade(score, note);
        }

        public override (int, string) Timeout()
        {
            holding = false;
            Commit();
            return (phase == Phase.Spread ? 20 : 50, "누르고 있으면 바르고, 다음엔 누르고 있으면 그을려요");
        }

        public override void Skip()
        {
            S.Cover = .95f;
            S.Torch = .48f;
        }

        public override string Measure() => $"갈릭마요 {cover * 100:0}% · 그을림 {torch * 100:0}%";

        public override void Gauges(List<Gauge> list)
        {
            if (phase == Phase.Spread)
                list.Add(Zone("갈릭마요 바르기", cover, 1.25f, .85f, 1, $"{cover * 100:0}%", "가장자리 남기고"));
            else
                list.Add(Zone("토치로 그을리기", torch, 1.2f, .35f, .6f, $"{torch * 100:0}%", "약간"));
        }

        public override Callout? Shout =>
            phase == Phase.Torch && torch > .7f ? new Callout("타요!", "#ffb08a") : (Callout?)null;

        private Vector2 TorchAt => new Vector2(Board.x + Mathf.Sin(K.Time * 1.7f) * 46, Board.y - 34 + Mathf.Cos(K.Time * 2.3f) * 12);
        private Vector2 Tip => TorchAt + new Vector2(-12, 22);

        public override void Art(PixelCanvas a)
        {
            Dusting(a, Board.x, Board.y + 2, 120, 70);
            PizzaArt.Pizza(a, Board.x, Board.y, BaseRx, BaseRx * Flat, S.Look, K.Time);
            SteelBowl(a, 280, 150, 22, 7, 10, c => c.Ellipse(280, 151, 16 * (1 - cover * .7f) + 2, 4 * (1 - cover * .6f) + 1, Hex("#f2e4bc")));
        }

        public override void ArtTop(PixelCanvas a)
        {
            if (Done)
                return;
            if (phase == Phase.Spread)
            {
                float mean = S.MeanR, ang = K.Time * 7, rad = Mathf.Clamp(cover, .1f, 1) * .78f * mean;
                Vector2 at = holding ? new Vector2(Board.x + Mathf.Cos(ang) * rad * BaseRx, Board.y + Mathf.Sin(ang) * rad * BaseRx * Flat) : new Vector2(266, 138);
                DongpoArt.Spoon(a, at.x, at.y, Hex("#f2e4bc"), 0);
                return;
            }

            Vector2 t = holding ? TorchAt : new Vector2(276, 120);
            a.Blit(PizzaArt.Torch, Mathf.Round(t.x - 2), Mathf.Round(t.y - 4));
            if (holding)
                PizzaArt.Flame(a, t.x, t.y + 2, -.5f, .86f, K.Time);
        }
    }

    // ====================================================================== 7. 오븐 위층 230도 5~6분
    internal sealed class FirstBakeGame : PizzaGame
    {
        private enum Phase { Dial, Rack, Slide, Bake, Out }
        private Phase phase;
        private int temp = 150;
        private bool upper = true;
        private float slide, minutes, door, wait;

        public FirstBakeGame(KitchenContext k, PizzaState s) : base(k, s)
        {
            S.Bake1Min = 0;
            S.Temp = temp;
        }

        public override void Update(float dt, bool active)
        {
            idle += dt;
            wait = Mathf.Max(0, wait - dt);
            if (phase == Phase.Slide)
            {
                slide = Mathf.Min(1, slide + dt * 1.6f);
                if (slide >= 1)
                    phase = Phase.Bake;
                return;
            }

            if (phase == Phase.Out)
            {
                door = Mathf.Min(1, door + dt * 2);
                if (door >= 1)
                    End();
                return;
            }

            if (!active || Done)
                return;
            if (phase == Phase.Dial && Settled(temp, 225))
                phase = Phase.Rack;
            else if (phase == Phase.Bake)
            {
                minutes += dt;
                S.Bake1Min = minutes;
                if (minutes > 9)
                    Submit();
                Commit();
            }
        }

        public override void Down(Vector2 p)
        {
            if (Done)
                return;
            if (phase == Phase.Dial && Near(p, OvenArt.Dial.x, OvenArt.Dial.y, 18, 18))
            {
                Turn(p.x < OvenArt.Dial.x ? -10 : 10);
                return;
            }

            if (phase == Phase.Rack && p.x > OvenArt.WinX0 && p.x < OvenArt.WinX1 && p.y > OvenArt.WinY0 && p.y < OvenArt.WinY1)
            {
                Load(p.y < (OvenArt.RackY(true) + OvenArt.RackY(false)) / 2);
                return;
            }

            Submit();
        }

        public override void Submit()
        {
            if (Done)
                return;
            switch (phase)
            {
                case Phase.Dial:
                    Turn(10);
                    break;
                case Phase.Rack:
                    Load(true);
                    break;
                case Phase.Bake:
                    phase = Phase.Out;
                    K.Play(Sfx.Tap);
                    break;
            }
        }

        private void Turn(int by)
        {
            idle = 0;
            temp = Mathf.Clamp(temp + by, 100, 250);
            S.Temp = temp;
            K.Play(Sfx.Tick);
            Commit();
        }

        private void Load(bool top)
        {
            upper = top;
            S.Upper = top;
            phase = Phase.Slide;
            K.Play(Sfx.Tap);
            Commit();
        }

        private void End()
        {
            S.Bake1Min = minutes;
            int t = Band(temp, 225, 235, 200, 250), rack = upper ? 100 : 60, time = Band(minutes, 5, 6, 4, 7.5f);
            int score = (t * 2 + rack + time * 3) / 6;
            string note = score >= 90 ? "230도 위층에서 5~6분, 도우가 노릇하게 받쳐 줄 거예요"
                : time < 100 ? (minutes < 5 ? "덜 구워 도우가 토핑 무게를 못 버텨요" : "너무 구워 도우 가장자리가 딱딱해요")
                : !upper ? "아래층에 넣어 윗면이 덜 구워졌어요"
                : "오븐 온도가 230도가 아니에요";
            Grade(score, note);
        }

        public override (int, string) Timeout()
        {
            S.Bake1Min = minutes;
            Commit();
            return (phase >= Phase.Bake ? 40 : 10, "230도로 맞추고 위층에 넣어 5~6분 구워요");
        }

        public override void Skip()
        {
            S.Temp = 230;
            S.Upper = true;
            S.Bake1Min = 5.5f;
        }

        public override string Measure() => $"오븐 {temp}도 · {(upper ? "위층" : "아래층")} · {minutes:0.0}분";

        public override void Gauges(List<Gauge> list)
        {
            switch (phase)
            {
                case Phase.Dial:
                    list.Add(Zone("오븐 온도", temp, 260, 225, 235, $"{temp}도", "230도"));
                    break;
                case Phase.Rack:
                    list.Add(Plain("위층에 넣기", 0, "위층 / 아래층"));
                    break;
                case Phase.Slide:
                    list.Add(Plain("넣는 중", slide, upper ? "위층" : "아래층"));
                    break;
                default:
                    list.Add(Zone("굽는 시간", minutes, 10, 5, 6, $"{minutes:0.0}분", "5~6분"));
                    break;
            }
        }

        public override Callout? Shout =>
            phase == Phase.Bake && minutes >= 5 && minutes <= 6 ? new Callout("꺼내기!", "#a8dcb0") : (Callout?)null;

        public override void Art(PixelCanvas a)
        {
            float heat = Mathf.Clamp01((temp - 120) / 120f) * (phase == Phase.Dial ? .6f : 1);
            OvenArt.Back(a, heat, true, K.Time);
            if (phase >= Phase.Slide)
            {
                PizzaLook look = S.Look;
                OvenPizza(a, upper, look, S.MeanR, phase == Phase.Slide ? 1 - slide : 0);
            }

            OvenArt.Glow(a, phase == Phase.Bake ? heat : 0, K.Time);
            float open = phase == Phase.Slide ? (slide < .75f ? 1 : (1 - slide) / .25f) : phase == Phase.Out ? door : 0;
            OvenArt.Front(a, temp, temp > 120, K.Time, open);
        }

        public override void ArtTop(PixelCanvas a)
        {
            if (Done)
                return;
            if (phase == Phase.Dial)
                Arrow(a, OvenArt.Dial.x, OvenArt.Dial.y - 14);
            else if (phase == Phase.Rack)
            {
                a.Blit(KitchenArt.ArrowRight, OvenArt.WinX0 + 4 + Bob(6, 2), OvenArt.RackY(true) - 4);
                a.Blit(KitchenArt.ArrowRight, OvenArt.WinX0 + 4, OvenArt.RackY(false) - 4, .35f);
            }
        }
    }

    // ====================================================================== 8. 토핑
    internal sealed class ToppingGame : PizzaGame
    {
        private enum Phase { Tomato, Onion, MozzLight, Pepperoni, Mozz }
        private static readonly Vector2 TomatoAt = new Vector2(38, 80), OnionAt = new Vector2(38, 142), MozzAt = new Vector2(282, 80),
            PepAt = new Vector2(282, 142);
        private static readonly Color32 SauceC = Hex("#b5301c"), OnionC = Hex("#ece2c6"), MozzC = Hex("#fbf8ee"), PepC = Hex("#b4301f");
        private Phase phase;
        private int tomato, onion, light, pep, mozz;
        private float wait;

        public ToppingGame(KitchenContext k, PizzaState s) : base(k, s)
        {
            S.Tomato = S.Onion = S.MozzLight = S.Mozz = 0;
            S.Pepperoni = 0;
            S.Bake2Min = 0;
        }

        private float TomatoCover => tomato * .2f;
        private float MozzCover => mozz * .25f;

        public override void Update(float dt, bool active)
        {
            idle += dt;
            wait = Mathf.Max(0, wait - dt);
            if (!active || Done || wait > 0)
                return;
            switch (phase)
            {
                case Phase.Tomato when Settled(TomatoCover, .75f):
                case Phase.Onion when Settled(onion, 2):
                case Phase.MozzLight when Settled(light, .8f):
                case Phase.Pepperoni when Settled(pep, 10):
                    phase++;
                    break;
                case Phase.Mozz when Settled(MozzCover, .9f):
                    End();
                    break;
            }
        }

        public override void Down(Vector2 p) => Submit();

        public override void Submit()
        {
            if (Done || wait > 0)
                return;
            idle = 0;
            Vector2 to = Board + new Vector2((R - .5f) * 80 * S.MeanR, (R - .5f) * 50 * S.MeanR);
            switch (phase)
            {
                case Phase.Tomato:
                    tomato++;
                    Toss(TomatoAt, to, SauceC, 8, 16);
                    K.Play(Sfx.Plop);
                    break;
                case Phase.Onion:
                    onion++;
                    Toss(OnionAt, to, OnionC, 10, 40);
                    K.Play(Sfx.Salt);
                    break;
                case Phase.MozzLight:
                    light++;
                    Toss(MozzAt, to, MozzC, 10, 40);
                    K.Play(Sfx.Salt);
                    break;
                case Phase.Pepperoni:
                    pep++;
                    Toss(PepAt, to, PepC, 2, 4);
                    K.Play(Sfx.Tap);
                    break;
                case Phase.Mozz:
                    mozz++;
                    Toss(MozzAt, to, MozzC, 16, 60);
                    K.Play(Sfx.Salt);
                    break;
            }

            S.Tomato = TomatoCover;
            S.Onion = onion;
            S.MozzLight = light;
            S.Pepperoni = pep;
            S.Mozz = MozzCover;
            Commit();
        }

        private void End()
        {
            int t = Band(TomatoCover, .75f, 1, .4f, 1.2f), o = Band(onion, 2, 3, 1, 4), l = Band(light, 1, 1, 1, 2);
            int p = Band(pep, 10, 16, 6, 22), m = Band(MozzCover, .9f, 1.15f, .5f, 1.4f);
            int score = (t * 2 + o + l + p + m * 2) / 7;
            string note = score >= 90 ? "소스, 양파, 치즈, 페퍼로니, 치즈 순서대로 고루 올렸어요"
                : t < 100 ? "토마토 소스 양이 맞지 않아요"
                : m < 100 ? "덮는 모짜렐라 양이 맞지 않아요"
                : p < 100 ? "페퍼로니가 너무 적거나 많아요"
                : "양파나 치즈 약간의 양이 맞지 않아요";
            Grade(score, note);
        }

        public override (int, string) Timeout()
        {
            Commit();
            return ((int)phase * 12, "소스, 양파, 치즈 약간, 페퍼로니, 치즈 덮기 순서로 올려요");
        }

        public override void Skip()
        {
            S.Tomato = .8f;
            S.Onion = 2;
            S.MozzLight = 1;
            S.Pepperoni = 12;
            S.Mozz = 1;
        }

        public override string Measure() => $"소스 {TomatoCover * 100:0}% · 양파 {onion}줌 · 치즈 약간 {light}줌 · 페퍼로니 {pep}장 · 치즈 {MozzCover * 100:0}%";

        public override void Gauges(List<Gauge> list)
        {
            switch (phase)
            {
                case Phase.Tomato:
                    list.Add(Zone("토마토 소스", TomatoCover, 1.4f, .75f, 1, $"{TomatoCover * 100:0}%", "넓게"));
                    break;
                case Phase.Onion:
                    list.Add(Zone("다진 양파", onion, 5, 2, 3, $"{onion}줌", "2~3줌"));
                    break;
                case Phase.MozzLight:
                    list.Add(Zone("모짜렐라 약간", light, 3, .8f, 1.2f, $"{light}줌", "한 줌"));
                    break;
                case Phase.Pepperoni:
                    list.Add(Zone("페퍼로니", pep, 24, 10, 16, $"{pep}장", "10~16장"));
                    break;
                default:
                    list.Add(Zone("모짜렐라 덮기", MozzCover, 1.5f, .9f, 1.15f, $"{MozzCover * 100:0}%", "덮기"));
                    break;
            }
        }

        public override void Art(PixelCanvas a)
        {
            PizzaArt.Pizza(a, Board.x, Board.y, BaseRx, BaseRx * Flat, S.Look, K.Time);
            SteelBowl(a, TomatoAt.x, TomatoAt.y, 24, 8, 12, c => c.Ellipse(TomatoAt.x, TomatoAt.y + 1, 19 - tomato * 2, 5 - tomato * .5f, SauceC));
            SteelBowl(a, OnionAt.x, OnionAt.y, 24, 8, 12, c =>
            {
                for (int i = 0; i < 30 - onion * 6; i++)
                    c.FillRect(Mathf.Round(OnionAt.x + (Hash(i, 2) - .5f) * 34), Mathf.Round(OnionAt.y + (Hash(i, 4) - .5f) * 8), 2, 1, OnionC);
            });
            SteelBowl(a, MozzAt.x, MozzAt.y, 24, 8, 12, c =>
            {
                int left = 60 - light * 8 - mozz * 12;
                for (int i = 0; i < left; i++)
                    c.FillRect(Mathf.Round(MozzAt.x + (Hash(i, 6) - .5f) * 34), Mathf.Round(MozzAt.y - 1 + (Hash(i, 8) - .5f) * 9), 3, 1,
                        i % 4 == 0 ? Hex("#e8e0c8") : MozzC);
            });
            // Pepperoni stacked on a small plate.
            a.Ellipse(PepAt.x, PepAt.y + 2, 22, 8, KitchenArt.Out);
            a.Ellipse(PepAt.x, PepAt.y + 1, 21, 7, Hex("#f2efe6"));
            for (int i = 0; i < Mathf.Max(0, 20 - pep); i += 2)
                PizzaArt.Pepperoni(a, PepAt.x - 8 + (i % 6) * 3, PepAt.y - i * .4f, 5, 3, 0);
        }

        public override void ArtTop(PixelCanvas a)
        {
            if (Done)
                return;
            Vector2 at = phase == Phase.Tomato ? TomatoAt : phase == Phase.Onion ? OnionAt : phase == Phase.Pepperoni ? PepAt : MozzAt;
            Arrow(a, at.x, at.y - 12);
        }
    }

    // ====================================================================== 9. 230도 8~10분
    internal sealed class SecondBakeGame : PizzaGame
    {
        private enum Phase { Slide, Bake, Out }
        private Phase phase;
        private float slide, minutes, door, sound;

        public SecondBakeGame(KitchenContext k, PizzaState s) : base(k, s) => S.Bake2Min = 0;

        public override void Update(float dt, bool active)
        {
            sound -= dt;
            if (phase == Phase.Slide)
            {
                slide = Mathf.Min(1, slide + dt * 1.6f);
                if (slide >= 1)
                    phase = Phase.Bake;
                return;
            }

            if (phase == Phase.Out)
            {
                door = Mathf.Min(1, door + dt * 2);
                if (door >= 1)
                    End();
                return;
            }

            if (!active || Done)
                return;
            minutes += dt * 1.1f;
            S.Bake2Min = minutes;
            if (minutes > 6 && sound <= 0)
            {
                K.Play(Sfx.Sizzle);
                sound = 1.2f;
            }

            if (minutes > 14)
                Submit();
            Commit();
        }

        public override void Down(Vector2 p) => Submit();

        public override void Submit()
        {
            if (Done || phase != Phase.Bake)
                return;
            phase = Phase.Out;
            K.Play(Sfx.Tap);
        }

        private void End()
        {
            S.Bake2Min = minutes;
            int score = Band(minutes, 8, 10, 6.5f, 11.5f);
            string note = score >= 90 ? "치즈가 녹아 노릇한 점이 생겼어요. 딱 좋은 8~10분이에요"
                : minutes < 8 ? "치즈가 덜 녹았어요"
                : "치즈와 가장자리가 너무 탔어요";
            if (S.Bake1Min < 4.5f)
            {
                score -= 15;
                note = "1차로 덜 구운 도우가 토핑 무게에 가운데가 처졌어요";
            }

            Grade(score, note);
        }

        public override (int, string) Timeout()
        {
            Commit();
            return (30, "치즈가 노릇해지는 8~10분에 꺼내요");
        }

        public override void Skip() => S.Bake2Min = 9;

        public override string Measure() => $"오븐 {S.Temp:0}도 · {minutes:0.0}분";

        public override void Gauges(List<Gauge> list)
        {
            if (phase == Phase.Slide)
                list.Add(Plain("오븐에 넣기", slide, $"{S.Temp:0}도"));
            else
                list.Add(Zone("굽는 시간", minutes, 14, 8, 10, $"{minutes:0.0}분", "8~10분"));
        }

        public override Callout? Shout =>
            phase == Phase.Bake && minutes >= 8 && minutes <= 10 ? new Callout("꺼내기!", "#a8dcb0") : (Callout?)null;

        public override void Art(PixelCanvas a)
        {
            float heat = Mathf.Clamp01((S.Temp - 120) / 120f);
            OvenArt.Back(a, heat, true, K.Time);
            OvenPizza(a, S.Upper, S.Look, S.MeanR, phase == Phase.Slide ? 1 - slide : 0);
            OvenArt.Glow(a, phase == Phase.Bake ? heat : 0, K.Time);
            float open = phase == Phase.Slide ? (slide < .75f ? 1 : (1 - slide) / .25f) : phase == Phase.Out ? door : 0;
            OvenArt.Front(a, S.Temp, true, K.Time, open);
        }
    }
}
