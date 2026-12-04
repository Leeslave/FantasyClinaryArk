using System;
using System.Collections.Generic;
using UnityEngine;
using static FantasyClinaryArk.Px;

namespace FantasyClinaryArk
{
    /// <summary>
    /// One B08 티라미수 as it is being made. The source gives the cream (마스카포네 500g, 연유 150g) and the coffee
    /// (카누 하나, 따뜻한 물 12큰술) exactly; the number of ladyfingers and the cocoa are not given, so the dish is
    /// lined with 6 fingers and the cocoa is judged by how evenly it covers.
    /// </summary>
    internal sealed class TiraState
    {
        public float Mascarpone = 500, Milk = 150, Smooth = 1;
        public int Sticks = 1;
        public float Water = 12;                 // 큰술
        public int Fingers = 6;
        public float[] Soak = { .55f, .55f, .55f, .55f, .55f, .55f };
        public float Cream = 1, Hours = 6, Cocoa = 1;
        public Action Changed;

        public float Strength => Sticks <= 0 ? 0 : Mathf.Clamp(12f / Mathf.Max(1, Water), .4f, 1.6f);

        public TiraLook Look => new TiraLook
        {
            Fingers = Fingers, Soak = Soak, Cream = Cream, Smooth = Smooth, Set = Mathf.Clamp01(Hours / 6f), Cocoa = Cocoa
        };

        public void Reset()
        {
            Mascarpone = Milk = Smooth = 0;
            Sticks = 0;
            Water = 0;
            Fingers = 0;
            Soak = new float[6];
            Cream = Hours = Cocoa = 0;
            Changed?.Invoke();
        }

        /// <summary>The result card's one line: the few amounts that make this dish. It has to fit the card (the sim measures it).</summary>
        public string Summary() =>
            $"연유 {Milk:0}g · 레이디핑거 {Fingers * 2}개 · 냉장 {Hours:0}시간";
    }

    /// <summary>
    /// B08 티라미수 played the way the recipe is made: 마스카포네 500g과 연유 150g을 부드럽게 섞기 → 커피 하나에
    /// 따뜻한 물 12큰술 → 레이디핑거 적셔 깔기 → 크림 가득 → 냉장고 6시간 이상 → 코코아 파우더.
    /// </summary>
    internal static class Tiramisu
    {
        public static PotatoKitchen.CustomCourse Course(Recipe recipe)
        {
            var s = new TiraState();
            var course = new PotatoKitchen.CustomCourse
            {
                Dish = "티라미수",
                Stage = recipe.Id,
                FinishLabel = "완성된 티라미수 보기",
                GoodLine = "숟가락이 쏙 들어가. 커피 층과 크림 층이 또렷해.",
                BadLine = "음… 층이 좀 무너졌어. 다음엔 적시는 시간을 더 지켜 보자.",
            };
            s.Changed = () => course.Measure = s.Summary();
            course.Reset = s.Reset;
            course.DrawResult = (art, k) =>
            {
                TiraGame.ResultDish(art, s, k.Time);
                k.Parts.Draw(art);
            };
            course.Steps = new[]
            {
                new PotatoKitchen.StepDef
                {
                    Name = "마스카포네 500g · 연유 섞기", Time = 34, Demo = PotatoKitchen.Demo.Tap,
                    Make = k => new TiraCreamGame(k, s),
                    Desc = "마스카포네 500g을 볼에 덜고 연유 150g을 넣어요. 마스카포네가 되직하니 잘 섞어 부드럽게 만들어요. 너무 오래 섞으면 크림이 분리돼요.",
                    Hint = "마스카포네 500g → 연유 150g → 부드러워질 때까지 섞기", Clue = "원문 크림 1~3 · 마스카포네 500g, 연유 150g, 잘 섞어 부드럽게"
                },
                new PotatoKitchen.StepDef
                {
                    Name = "커피 하나에 따뜻한 물 12큰술", Time = 26, Demo = PotatoKitchen.Demo.Tap,
                    Make = k => new TiraCoffeeGame(k, s),
                    Desc = "무가당 인스턴트 커피 2g 한 포를 넣고 따뜻한 물을 12큰술 넣어요. 물이 적으면 쓰고 많으면 싱거워요.",
                    Hint = "커피 하나 → 물 12큰술", Clue = "원문 레이디 핑거 · 카누를 하나 다 넣고 따뜻한 물 12큰술"
                },
                new PotatoKitchen.StepDef
                {
                    Name = "레이디핑거 적셔서 깔기", Time = 40, Demo = PotatoKitchen.Demo.Hold,
                    Make = k => new DipLayGame(k, s),
                    Desc = "누르고 있는 동안 레이디핑거를 커피에 담가요. 반쯤 배어들면 떼서 용기 바닥에 깔아요. 원문에 없어 정한 비스킷 120g(약 12개)을 2개씩 6줄로 깔아요. 너무 오래 담그면 부서져요.",
                    Hint = "누르고 있기: 적시기 → 떼면 두 개씩 깔기 × 6", Clue = "원문 레이디 핑거 · 플레이팅 1 · 커피에 적신 레이디핑거를 아래에"
                },
                new PotatoKitchen.StepDef
                {
                    Name = "크림 가득 담기", Time = 28, Demo = PotatoKitchen.Demo.Tap,
                    Make = k => new FillCreamGame(k, s),
                    Desc = "만들어 둔 크림을 레이디핑거 위에 가득 담아요. 넘치지 않게 용기 끝까지 채워요.",
                    Hint = "크림을 끝까지 가득", Clue = "원문 플레이팅 2 · 만들어둔 크림을 가득 담는다"
                },
                new PotatoKitchen.StepDef
                {
                    Name = "냉장고에서 6시간 이상 굳히기", Time = 26, Demo = PotatoKitchen.Demo.Tap,
                    Make = k => new TiraChillGame(k, s),
                    Desc = "냉장고에 넣고 6시간 이상 굳혀요. 크림이 단단해지고 커피가 고루 배어요. 게임에서는 1초가 1시간이에요.",
                    Hint = "6시간 넘게 굳히고 꺼내기", Clue = "원문 플레이팅 3 · 냉장고에서 6시간 이상"
                },
                new PotatoKitchen.StepDef
                {
                    Name = "코코아 파우더 뿌리기", Time = 24, Demo = PotatoKitchen.Demo.Tap,
                    Make = k => new CocoaGame(k, s),
                    Desc = "체에 코코아 파우더를 담아 톡톡 쳐서 위를 고르게 덮어요. 원문에 양이 없어 크림이 안 보이게 덮이면 충분해요.",
                    Hint = "체를 톡톡, 크림이 안 보이게", Clue = "원문 플레이팅 4 · 위에 코코아 파우더를 뿌려 마무리"
                }
            };
            course.Measure = s.Summary();
            return course;
        }
    }

    // ====================================================================== shared
    internal abstract class TiraGame : LabGame
    {
        protected readonly TiraState S;
        protected const float DishX = 150, DishY = 86, DishW = 132, DishH = 62;

        protected TiraGame(KitchenContext k, TiraState s) : base(k) => S = s;

        protected override void Commit() => S.Changed?.Invoke();

        protected void DrawDish(PixelCanvas a, TiraLook look, float x = DishX, float y = DishY) =>
            TiramisuArt.Dish(a, x - DishW / 2, y - DishH / 2, DishW, DishH, look, K.Time);

        public static void ResultDish(PixelCanvas a, TiraState s, float time)
        {
            const float cx = 96, cy = 100, w = 152, h = 70;
            TiramisuArt.Dish(a, cx - w / 2, cy - h / 2, w, h, s.Look, time);
            DongpoArt.Spoon(a, cx + 66, cy + 44, TiramisuArt.CreamC, 0);
        }
    }

    // ====================================================================== 1. 크림
    internal sealed class TiraCreamGame : TiraGame
    {
        private enum Phase { Mascarpone, Milk, Mix }
        private static readonly Vector2 Bowl = new Vector2(150, 93), TubAt = new Vector2(268, 76), TinAt = new Vector2(270, 130);
        private Phase phase;
        private int scoops, pours, strokes;
        private float act, wait;

        public TiraCreamGame(KitchenContext k, TiraState s) : base(k, s)
        {
            S.Mascarpone = S.Milk = S.Smooth = 0;
        }

        private float Smooth => strokes * .15f;

        public override void Update(float dt, bool active)
        {
            idle += dt;
            act = Mathf.Max(0, act - dt);
            wait = Mathf.Max(0, wait - dt);
            if (!active || Done || wait > 0)
                return;
            if (phase == Phase.Mascarpone && Settled(scoops * 100, 480))
                phase = Phase.Milk;
            else if (phase == Phase.Milk && Settled(pours * 25, 140))
                phase = Phase.Mix;
            else if (phase == Phase.Mix && Settled(Smooth, .9f))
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
                case Phase.Mascarpone:
                    scoops++;
                    K.Play(Sfx.Plop);
                    break;
                case Phase.Milk:
                    pours++;
                    K.Play(Sfx.Drip);
                    break;
                default:
                    strokes++;
                    K.Play(Sfx.Stir);
                    break;
            }

            S.Mascarpone = scoops * 100;
            S.Milk = pours * 25;
            S.Smooth = Smooth;
            Commit();
        }

        private void End()
        {
            int m = Band(S.Mascarpone, 480, 520, 300, 700), c = Band(S.Milk, 140, 160, 100, 200), x = Band(Smooth, .9f, 1.2f, .6f, 1.35f);
            int score = (m * 2 + c * 2 + x) / 5;
            string note = score >= 90 ? "되직한 마스카포네가 연유와 섞여 부드러워졌어요"
                : x < 100 ? (Smooth < .9f ? "덜 섞여 덩어리가 남았어요" : "너무 섞어 크림이 분리됐어요")
                : m < 100 ? "마스카포네 양이 500g이 아니에요"
                : "연유 양이 150g이 아니에요";
            Grade(score, note);
        }

        public override (int, string) Timeout()
        {
            Commit();
            return ((int)phase * 25, "마스카포네, 연유를 넣고 부드러워질 때까지 섞어요");
        }

        public override void Skip()
        {
            S.Mascarpone = 500;
            S.Milk = 150;
            S.Smooth = 1;
        }

        public override string Measure() => $"마스카포네 {scoops * 100}g · 연유 {pours * 25}g · 부드러움 {Smooth * 100:0}%";

        public override void Gauges(List<Gauge> list)
        {
            switch (phase)
            {
                case Phase.Mascarpone:
                    list.Add(Zone("마스카포네", scoops * 100, 800, 480, 520, $"{scoops * 100}g", "500g"));
                    break;
                case Phase.Milk:
                    list.Add(Zone("연유", pours * 25, 250, 140, 160, $"{pours * 25}g", "150g"));
                    break;
                default:
                    list.Add(Zone("섞기 · 부드러움", Smooth, 1.5f, .9f, 1.2f, $"{Smooth * 100:0}%", "부드럽게"));
                    break;
            }
        }

        public override Callout? Shout => phase == Phase.Mix && Smooth > 1.2f ? new Callout("분리돼요!", "#ffb08a") : (Callout?)null;

        public override void Art(PixelCanvas a)
        {
            a.Blit(KitchenArt.MixBowl, 68, 41);
            float m = Mathf.Clamp01(Smooth);
            float amount = (scoops * 100 + pours * 25) / 650f;
            if (amount > 0)
            {
                float rx = 22 + 34 * Mathf.Sqrt(Mathf.Min(1.2f, amount)), ry = rx * .42f;
                // Thick white mascarpone in spoonful lumps, the glossy ivory milk pooling around, mixing into one smooth cream.
                for (int y = Mathf.FloorToInt(Bowl.y - ry - 6); y <= Bowl.y + ry; y++)
                for (int x = Mathf.FloorToInt(Bowl.x - rx); x <= Bowl.x + rx; x++)
                {
                    float nx = (x + .5f - Bowl.x) / rx, ny = (y + .5f - Bowl.y) / ry;
                    float lump = (1 - m) * Vn(x / 6f, y / 4f) * .5f;
                    float e = nx * nx + ny * ny - lump;
                    if (e > 1)
                        continue;
                    float light = .7f - nx * .12f - ny * .16f;
                    Color32 c = TiramisuArt.CreamC;
                    if (pours > 0 && m < 1 && Vn(x / 7f + 13, y / 4f) < pours * .1f * (1 - m))
                    {
                        c = Hex("#f2e0b0");
                        light += .08f;
                    }

                    if (m < .7f && Vn(x / 3f, y / 2.5f) > .62f)
                        light -= .12f * (1 - m);
                    if (Smooth > 1.25f && Hash(x * 3, y * 7) < .2f)
                        c = Hex("#e6d4a0");
                    if (m > .8f && Mathf.Abs(Vn(x / 8f + K.Time * 0, y / 3f) - .5f) < .03f)
                        light += .14f;  // a smooth swirl
                    a.Blend(x, y, TiramisuArt.Shade(c, light, x, y));
                }
            }

            a.Blit(TiramisuArt.Tub, TubAt.x - 20, TubAt.y - 15);
            a.Blit(PizzaArt.Milk, TinAt.x - 9, TinAt.y - 10);
        }

        public override void ArtTop(PixelCanvas a)
        {
            if (Done)
                return;
            switch (phase)
            {
                case Phase.Mascarpone:
                    if (act > 0)
                        DongpoArt.Spoon(a, Bowl.x + 8, Bowl.y - 14, TiramisuArt.CreamC, 1 - act / .35f);
                    else
                        Arrow(a, TubAt.x, TubAt.y - 18);
                    break;
                case Phase.Milk:
                    if (act > 0)
                    {
                        a.BlitRotated(PizzaArt.Milk, Bowl.x + 30, Bowl.y - 30, -2, -9, -10);
                        for (int y = (int)Bowl.y - 24; y < Bowl.y - 4; y++)
                            a.FillRect(Bowl.x + 22, y, 2, 1, Hex("#f2e0b0"));
                    }
                    else
                        Arrow(a, TinAt.x, TinAt.y - 14);
                    break;
                default:
                {
                    float ang = K.Time * (act > 0 ? 9 : 3);
                    DongpoArt.Spoon(a, Bowl.x + Mathf.Cos(ang) * 30, Bowl.y + Mathf.Sin(ang) * 10, TiramisuArt.CreamC, 0);
                    break;
                }
            }
        }
    }

    // ====================================================================== 2. 커피
    internal sealed class TiraCoffeeGame : TiraGame
    {
        private enum Phase { Stick, Water }
        private static readonly Vector2 Coffee = new Vector2(140, 110), MugAt = new Vector2(262, 112), StickAt = new Vector2(60, 100);
        private Phase phase;
        private float tear, act, wait;
        private int spoons;

        public TiraCoffeeGame(KitchenContext k, TiraState s) : base(k, s)
        {
            S.Sticks = 0;
            S.Water = 0;
        }

        public override void Update(float dt, bool active)
        {
            idle += dt;
            act = Mathf.Max(0, act - dt);
            wait = Mathf.Max(0, wait - dt);
            if (tear > 0 && tear < 1)
            {
                tear = Mathf.Min(1, tear + dt * 2);
                if (tear >= 1)
                    phase = Phase.Water;
            }

            if (!active || Done || wait > 0)
                return;
            if (phase == Phase.Water && Settled(spoons, 11.5f))
                End();
        }

        public override void Down(Vector2 p) => Submit();

        public override void Submit()
        {
            if (Done || wait > 0)
                return;
            idle = 0;
            if (phase == Phase.Stick && tear <= 0)
            {
                tear = .01f;
                S.Sticks = 1;
                K.Play(Sfx.Peel);
                for (int i = 0; i < 10; i++)
                    K.Parts.Emit(Coffee.x + (R - .5f) * 6, Coffee.y - 30, (R - .5f) * 10, 10 + R * 20, Hex("#2e1a10"), .5f, 200, 1, Coffee.y, true);
            }
            else if (phase == Phase.Water)
            {
                spoons++;
                S.Water = spoons;
                act = .35f;
                K.Play(Sfx.Drip);
            }

            Commit();
        }

        private void End()
        {
            int score = Band(spoons, 12, 12, 10, 14);
            string note = score >= 90 ? "커피 하나에 물 12큰술, 진하고 향이 좋아요"
                : spoons < 12 ? "물이 적어 커피가 너무 써요" : "물이 많아 커피 맛이 싱거워요";
            Grade(score, note);
        }

        public override (int, string) Timeout()
        {
            Commit();
            return (phase == Phase.Stick ? 0 : 40, "커피를 넣고 따뜻한 물 12큰술을 넣어요");
        }

        public override void Skip()
        {
            S.Sticks = 1;
            S.Water = 12;
        }

        public override string Measure() => $"커피 {S.Sticks}개 · 물 {spoons}큰술";

        public override void Gauges(List<Gauge> list)
        {
            if (phase == Phase.Stick)
                list.Add(Plain("커피 하나 다 넣기", tear, ""));
            else
                list.Add(Zone("따뜻한 물", spoons, 18, 11.5f, 12.5f, $"{spoons}큰술", "12큰술"));
        }

        public override void Art(PixelCanvas a)
        {
            TiramisuArt.CoffeeDish(a, Coffee.x, Coffee.y, spoons / 12f + (tear > 0 ? .05f : 0), S.Strength, K.Time);
            // Undissolved granules until there is water to take them.
            if (tear > 0 && spoons < 3)
                for (int i = 0; i < 20; i++)
                    a.FillRect(Mathf.Round(Coffee.x + (Hash(i, 3) - .5f) * 14), Mathf.Round(Coffee.y + (Hash(i, 5) - .5f) * 4), 1, 1, Hex("#2e1a10"));
            a.Blit(TiramisuArt.Mug, MugAt.x - 12, MugAt.y - 11);
            if (tear <= 0)
                a.BlitRotated(TiramisuArt.Stick, StickAt.x, StickAt.y, 1.2f, -3.5f, -17);
            // Steam off the warm water.
            for (int i = 0; i < 2; i++)
            {
                float t = (K.Time * .6f + i * .5f) % 1;
                a.Blend(Mathf.RoundToInt(MugAt.x - 3 + i * 5 + Mathf.Sin(K.Time * 3 + i) * 2), Mathf.RoundToInt(MugAt.y - 14 - t * 14), Color.white, .3f * (1 - t));
            }
        }

        public override void ArtTop(PixelCanvas a)
        {
            if (Done)
                return;
            if (phase == Phase.Stick)
            {
                if (tear > 0)
                    a.BlitRotated(TiramisuArt.Stick, Coffee.x, Coffee.y - 34, 2.6f, -3.5f, -17);
                else
                    Arrow(a, StickAt.x, StickAt.y - 22);
            }
            else if (act > 0)
                DongpoArt.Spoon(a, Coffee.x + 6, Coffee.y - 10, Hex("#cfe6ee"), 1 - act / .35f);
            else
                Arrow(a, MugAt.x, MugAt.y - 18);
        }
    }

    // ====================================================================== 3. 레이디핑거 적셔서 깔기
    internal sealed class DipLayGame : TiraGame
    {
        private static readonly Vector2 Coffee = new Vector2(64, 132), Pack = new Vector2(276, 140);
        private const float DishCx = 182, DishCy = 82;
        private readonly float[] soak = new float[6];
        private int laid;
        private bool holding;
        private float place, sound;

        public DipLayGame(KitchenContext k, TiraState s) : base(k, s)
        {
            S.Fingers = 0;
            S.Soak = new float[6];
        }

        private float Current => laid < 6 ? soak[laid] : 0;

        public override void Update(float dt, bool active)
        {
            sound -= dt;
            if (place > 0)
            {
                place = Mathf.Max(0, place - dt);
                if (place <= 0)
                {
                    laid++;
                    S.Fingers = laid;
                    Commit();
                    if (laid >= 6)
                        End();
                }

                return;
            }

            if (!active || Done || laid >= 6)
                return;
            if (holding)
            {
                soak[laid] = Mathf.Min(1.2f, soak[laid] + dt * .5f);
                S.Soak[laid] = soak[laid];
                if (sound <= 0)
                {
                    K.Play(Sfx.Drip);
                    sound = .5f;
                }
            }
        }

        public override void Down(Vector2 p) => holding = !Done && place <= 0;

        public override void Up(Vector2 p)
        {
            if (!holding)
                return;
            holding = false;
            if (laid < 6 && soak[laid] > .05f && place <= 0)
            {
                place = .45f;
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
            foreach (float s in soak)
                total += Band(s, .4f, .7f, .2f, .9f, 72, 40);
            int score = total / 6;
            float avg = 0;
            foreach (float s in soak)
                avg += s / 6;
            string note = score >= 90 ? "열두 개를 두 개씩 반쯤 적셔 6줄로 깔았어요"
                : avg < .4f ? "덜 적셔 레이디핑거가 퍽퍽해요" : "너무 오래 담가 레이디핑거가 흐물흐물해요";
            Grade(score, note);
        }

        public override (int, string) Timeout()
        {
            S.Fingers = laid;
            Commit();
            return (laid * 12, "누르고 있으면 적시고, 떼면 깔아요");
        }

        public override void Skip()
        {
            S.Fingers = 6;
            S.Soak = new[] { .55f, .55f, .55f, .55f, .55f, .55f };
        }

        public override string Measure() => $"레이디핑거 {laid * 2}/12 · 적심 {Current * 100:0}%";

        public override void Gauges(List<Gauge> list)
        {
            if (laid < 6)
                list.Add(Zone($"{laid + 1}번째 두 개씩 적시기", Current, 1.2f, .4f, .7f, $"{Current * 100:0}%", "반쯤"));
        }

        public override Callout? Shout => holding && Current > .8f ? new Callout("부서져요!", "#ffb08a") : (Callout?)null;

        public override void Art(PixelCanvas a)
        {
            TiramisuArt.CoffeeDish(a, Coffee.x, Coffee.y, 1, S.Strength, K.Time);
            TiraLook look = S.Look;
            look.Fingers = laid;
            look.Soak = soak;
            look.Cream = 0;
            look.Cocoa = 0;
            DrawDish(a, look, DishCx, DishCy);
            // The open packet of fingers still to dip.
            for (int i = laid + 1; i < 6; i++)
                TiramisuArt.Ladyfinger(a, Pack.x - (i % 2) * 6, Pack.y - (i - laid) * 7, 0, 0);
        }

        public override void ArtTop(PixelCanvas a)
        {
            if (Done || laid >= 6)
                return;
            // The finger in hand: lowered into the coffee while held, carried to the dish after.
            Vector2 at = place > 0
                ? Vector2.Lerp(new Vector2(DishCx - 50 + laid * 20, DishCy + 16), Coffee + new Vector2(0, -16), place / .45f)
                : Coffee + new Vector2(-4, holding ? -2 : -18);
            TiramisuArt.Ladyfinger(a, at.x - 9, at.y - 4, Current, 0);
            TiramisuArt.Ladyfinger(a, at.x + 9, at.y + 4, Current, 0);
            a.BlitScaled(HandDown, at.x + 4, at.y - 22, 22, 24);
        }
    }

    // ====================================================================== 4. 크림 가득
    internal sealed class FillCreamGame : TiraGame
    {
        private static readonly Vector2 Bowl = new Vector2(270, 136);
        private int spoons;
        private float act, wave;

        public FillCreamGame(KitchenContext k, TiraState s) : base(k, s) => S.Cream = 0;

        private float Fill => spoons * .125f;

        public override void Update(float dt, bool active)
        {
            idle += dt;
            act = Mathf.Max(0, act - dt);
            wave = Mathf.Max(0, wave - dt * .35f);
            if (active && !Done && Settled(Fill, .9f))
                End();
        }

        public override void Down(Vector2 p) => Submit();

        public override void Submit()
        {
            if (Done)
                return;
            idle = 0;
            spoons++;
            S.Cream = Fill;
            act = .35f;
            wave = 1;
            K.Play(Sfx.Plop);
            Commit();
        }

        private void End()
        {
            int score = Band(Fill, .9f, 1.05f, .7f, 1.2f);
            string note = score >= 90 ? "크림을 용기 끝까지 가득 담았어요"
                : Fill < .9f ? "크림이 모자라 가득 차지 않았어요" : "크림이 넘쳤어요";
            if (S.Smooth < .7f || S.Smooth > 1.25f)
                note += S.Smooth < .7f ? " · 크림에 덩어리가 보여요" : " · 크림이 분리돼 거칠어요";
            Grade(score, note);
        }

        public override (int, string) Timeout()
        {
            Commit();
            return (Mathf.RoundToInt(Mathf.Clamp01(Fill) * 60), "크림을 용기 끝까지 담아요");
        }

        public override void Skip() => S.Cream = 1;

        public override string Measure() => $"크림 {Fill * 100:0}%";

        public override void Gauges(List<Gauge> list) => list.Add(Zone("크림 담기", Fill, 1.4f, .9f, 1.05f, $"{Fill * 100:0}%", "가득"));

        public override void Art(PixelCanvas a)
        {
            TiraLook look = S.Look;
            look.Cream = Fill;
            look.Wave = wave;
            look.Cocoa = 0;
            look.Set = 0;
            DrawDish(a, look);
            float left = 1 - Mathf.Clamp01(Fill);
            SteelBowl(a, Bowl.x, Bowl.y, 34, 11, 16, c =>
            {
                if (left > 0)
                    c.Ellipse(Bowl.x, Bowl.y + 1 + (1 - left) * 4, 30 * (.4f + .6f * left), 8 * (.4f + .6f * left), TiramisuArt.CreamC);
            });
        }

        public override void ArtTop(PixelCanvas a)
        {
            if (Done)
                return;
            if (act > 0)
                DongpoArt.Spoon(a, DishX - 30 + (spoons % 4) * 20, DishY - DishH / 2 - 4, TiramisuArt.CreamC, 1 - act / .35f);
            else
                DongpoArt.Spoon(a, Bowl.x - 6, Bowl.y - 2, TiramisuArt.CreamC, 0);
        }
    }

    // ====================================================================== 5. 냉장고 6시간
    internal sealed class TiraChillGame : TiraGame
    {
        private enum Phase { In, Chill, Out }
        private Phase phase;
        private float slide, hours, take;

        public TiraChillGame(KitchenContext k, TiraState s) : base(k, s) => S.Hours = 0;

        public override void Update(float dt, bool active)
        {
            if (phase == Phase.In && slide > 0)
            {
                slide = Mathf.Min(1, slide + dt * 2);
                if (slide >= 1)
                    phase = Phase.Chill;
                return;
            }

            if (phase == Phase.Out)
            {
                take += dt * 2;
                if (take >= 1)
                    End();
                return;
            }

            if (!active || Done || phase != Phase.Chill)
                return;
            hours += dt;
            S.Hours = hours;
            if (hours > 22)
                Submit();
            Commit();
        }

        public override void Down(Vector2 p) => Submit();

        public override void Submit()
        {
            if (Done)
                return;
            if (phase == Phase.In && slide <= 0)
            {
                slide = .01f;
                K.Play(Sfx.Tap);
            }
            else if (phase == Phase.Chill)
            {
                phase = Phase.Out;
                K.Play(Sfx.Tap);
            }
        }

        private void End()
        {
            int score = Band(hours, 6, 14, 4, 22, 70, 45);
            string note = score >= 90 ? $"{hours:0}시간 굳혀 숟가락에 층이 또렷하게 떠져요"
                : hours < 6 ? "덜 굳어 크림이 흘러내려요" : "너무 오래 두어 레이디핑거가 질척해졌어요";
            Grade(score, note);
        }

        public override (int, string) Timeout()
        {
            Commit();
            return (phase == Phase.In ? 0 : 40, "냉장고에 넣고 6시간 넘게 굳혀요");
        }

        public override void Skip() => S.Hours = 6;

        public override string Measure() => $"냉장 {hours:0.0}시간";

        public override void Gauges(List<Gauge> list)
        {
            if (phase == Phase.In)
                list.Add(Plain("냉장고에 넣기", slide, ""));
            else
                list.Add(Zone("굳히는 시간", hours, 24, 6, 14, $"{hours:0.0}시간", "6시간 이상"));
        }

        public override Callout? Shout => phase == Phase.Chill && hours >= 6 && hours < 7 ? new Callout("6시간!", "#a8dcb0") : (Callout?)null;

        public override void Art(PixelCanvas a)
        {
            PulledPorkArt.Fridge(a, K.Time);
            float shelf = PulledPorkArt.FridgeShelf, rise = phase == Phase.In ? (1 - slide) * 30 : phase == Phase.Out ? take * 30 : 0;
            TiraLook look = S.Look;
            look.Cocoa = 0;
            float w = 110, h = 52;
            TiramisuArt.Dish(a, 140 - w / 2, shelf - h - rise, w, h, look, K.Time);
            PulledPorkArt.Wrap(a, 140 - w / 2 - 2, shelf - h - 4 - rise, w + 4, 8);
            // Cold condensation beading on the glass as it chills.
            for (int i = 0; i < Mathf.Min(14, hours * 2); i++)
                a.FillRect(Mathf.Round(140 - w / 2 + 4 + Hash(i, 3) * (w - 8)), Mathf.Round(shelf - h + 6 + Hash(i, 5) * (h - 12) - rise), 1, 1, Color.white, .6f);
        }
    }

    // ====================================================================== 6. 코코아
    internal sealed class CocoaGame : TiraGame
    {
        private int taps;
        private float act;

        public CocoaGame(KitchenContext k, TiraState s) : base(k, s) => S.Cocoa = 0;

        private float Cover => taps * .2f;

        public override void Update(float dt, bool active)
        {
            idle += dt;
            act = Mathf.Max(0, act - dt);
            if (active && !Done && Settled(Cover, .85f))
                End();
        }

        public override void Down(Vector2 p) => Submit();

        public override void Submit()
        {
            if (Done)
                return;
            idle = 0;
            taps++;
            S.Cocoa = Cover;
            act = .3f;
            K.Play(Sfx.Salt);
            float sx = DishX - 40 + (taps % 5) * 20;
            for (int i = 0; i < 24; i++)
                K.Parts.Emit(sx + (R - .5f) * 30, DishY - DishH / 2 - 14, (R - .5f) * 8, 20 + R * 20, TiramisuArt.CocoaC, .7f, 120, 1,
                    DishY - DishH / 2 + 2, true);
            Commit();
        }

        private void End()
        {
            int score = Band(Cover, .85f, 1.05f, .6f, 1.3f);
            string note = score >= 90 ? "코코아가 고르게 덮였어요"
                : Cover < .85f ? "크림이 군데군데 보여요" : "코코아가 두꺼워 텁텁해요";
            Grade(score, note);
        }

        public override (int, string) Timeout()
        {
            Commit();
            return (Mathf.RoundToInt(Mathf.Clamp01(Cover) * 60), "체를 톡톡 쳐서 위를 고르게 덮어요");
        }

        public override void Skip() => S.Cocoa = 1;

        public override string Measure() => $"코코아 {Cover * 100:0}%";

        public override void Gauges(List<Gauge> list) => list.Add(Zone("코코아 덮기", Cover, 1.5f, .85f, 1.05f, $"{Cover * 100:0}%", "고르게"));

        public override void Art(PixelCanvas a) => DrawDish(a, S.Look);

        public override void ArtTop(PixelCanvas a)
        {
            if (Done)
                return;
            float sx = DishX - 40 + ((taps + 1) % 5) * 20 + (act > 0 ? Mathf.Sin(K.Time * 60) * 2 : 0);
            a.Blit(TiramisuArt.Sieve, Mathf.Round(sx - 19), DishY - DishH / 2 - 28);
        }
    }
}
