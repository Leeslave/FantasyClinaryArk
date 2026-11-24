using System;
using System.Collections.Generic;
using UnityEngine;
using static FantasyClinaryArk.Px;

namespace FantasyClinaryArk
{
    /// <summary>
    /// One C26 일본식 커스터드 푸딩 batch (푸딩컵 3개) as it is being made. The source gives every amount: 캐러멜 설탕 35g
    /// + 물 1큰술 + 뜨거운 물 1큰술, 우유 250mL, 설탕 45g, 달걀 2개, 바닐라 1/2작은술(선택), 150℃ 25~35분, 3시간 이상 냉장.
    /// </summary>
    internal sealed class PuddingState
    {
        public float CarSugar = 35, CarWater = 1, CarCook = .8f;
        public bool Diluted = true;
        public float[] CupCar = { 1, 1, 1 };
        public float Milk = 250, Sugar = 45, MilkTemp = 55;
        public int Eggs = 2;
        public float Beat = .9f, Foam, Mixed = 250, Lumps, Strained = 1;
        public bool VanillaIn = true;
        public float[] Fill = { .88f, .88f, .88f };
        public float[] Foil = { 1, 1, 1 };
        public float Water = .5f;
        public bool InBath = true;
        public int Oven = 150;
        public float Minutes = 29, Set = 1, Cool = 1, Hours = 4;
        public Action Changed;

        /// <summary>Holes (스) from overbaking, too little water in the bath, too hot an oven or a foamy batter.</summary>
        public float Pores => Mathf.Clamp01(Mathf.Max(0, Set - 1.15f) * 3 + (Water < .3f ? .5f : 0) + (Oven > 165 ? .4f : 0) + Mathf.Max(0, Foam - .3f));

        public void Reset()
        {
            CarSugar = CarWater = CarCook = 0;
            Diluted = false;
            CupCar = new float[3];
            Milk = Sugar = MilkTemp = 0;
            Eggs = 0;
            Beat = Foam = Mixed = Lumps = Strained = 0;
            VanillaIn = false;
            Fill = new float[3];
            Foil = new float[3];
            Water = 0;
            InBath = false;
            Oven = 0;
            Minutes = Set = Cool = Hours = 0;
            Changed?.Invoke();
        }

        /// <summary>The result card's one line: the few amounts that make this dish. It has to fit the card (the sim measures it).</summary>
        public string Summary() =>
            $"우유 {MilkTemp:0}℃ · 달걀 {Eggs}개 · 오븐 {Oven}℃ {Minutes:0}분 · 냉장 {Hours:0.#}시간";
    }

    /// <summary>
    /// C26 일본식 커스터드 푸딩 played the way the recipe is made: 캐러멜(젓지 않고 갈색까지, 뜨거운 물 1큰술, 컵에 나눔) →
    /// 우유와 설탕 50~60℃ → 달걀 거품 적게, 데운 우유 조금씩, 바닐라, 체 → 컵에 붓고 호일, 뜨거운 물 팬 → 150℃ 25~35분 중탕
    /// → 식혀서 3시간 이상 냉장.
    /// </summary>
    internal static class Pudding
    {
        public static PotatoKitchen.CustomCourse Course(Recipe recipe)
        {
            var s = new PuddingState();
            var course = new PotatoKitchen.CustomCourse
            {
                Dish = "커스터드 푸딩",
                Stage = recipe.Id,
                FinishLabel = "푸딩 접시에 뒤집어 보기",
                GoodLine = "탱글하게 흔들리는데 숟가락엔 매끈하게 떠져. 캐러멜이 쌉싸름해.",
                BadLine = "음… 속에 구멍이 숭숭하네. 다음엔 굽는 시간을 지켜 보자.",
            };
            s.Changed = () => course.Measure = s.Summary();
            course.Reset = s.Reset;
            course.DrawResult = (art, k) =>
            {
                PuddingGame.ResultPlate(art, s, k.Time);
                k.Parts.Draw(art);
            };
            course.Steps = new[]
            {
                new PotatoKitchen.StepDef
                {
                    Name = "캐러멜 만들어 컵에 나누기", Time = 44, Stove = true, Demo = PotatoKitchen.Demo.Tap,
                    Make = k => new CaramelGame(k, s),
                    Desc = "작은 냄비에 캐러멜용 설탕 35g과 물 1큰술을 넣고 젓지 않은 채 갈색이 될 때까지 끓여요. 불을 끄고 뜨거운 물 1큰술을 조심히 넣은 뒤 컵 3개 바닥에 나눠 담아요. 물을 넣을 때 튀니 화상 주의!",
                    Hint = "설탕 35g → 물 1큰술 → 갈색에서 불 끄기 → 뜨거운 물 1큰술 → 컵 3개", Clue = "원문 1 · 젓지 않은 채 갈색이 될 때까지 끓인다"
                },
                new PotatoKitchen.StepDef
                {
                    Name = "우유 250mL · 설탕 45g 데우기", Time = 36, Stove = true, Demo = PotatoKitchen.Demo.Tap,
                    Make = k => new WarmMilkGame(k, s),
                    Desc = "우유 250mL와 설탕 45g을 냄비에 넣고 50~60℃ 정도로 데워 설탕을 녹여요. 끓이면 안 돼요.",
                    Hint = "우유 250mL → 설탕 45g → 50~60℃에서 불 끄기", Clue = "원문 2 · 50~60℃ 정도로 데워 설탕을 녹인다. 끓이지 않는다"
                },
                new PotatoKitchen.StepDef
                {
                    Name = "달걀 풀고 우유 섞어 체에 거르기", Time = 48, Demo = PotatoKitchen.Demo.Tap,
                    Make = k => new EggMixGame(k, s),
                    Desc = "달걀 2개를 거품이 적게 살살 풀어요(빨리 연타하면 거품이 생겨요). 데운 우유를 조금씩 넣어 섞고, 바닐라 1/2작은술(선택)을 넣은 뒤 체에 걸러요.",
                    Hint = "달걀 2개 → 살살 풀기 → 우유 조금씩 → 바닐라(선택) → 체", Clue = "원문 3 · 거품 적게 풀고 데운 우유를 조금씩"
                },
                new PotatoKitchen.StepDef
                {
                    Name = "컵에 붓고 호일 · 뜨거운 물 팬", Time = 50, Demo = PotatoKitchen.Demo.Tap,
                    Make = k => new CupsGame(k, s),
                    Desc = "푸딩액을 컵 3개에 고르게 나눠 붓고 호일로 덮어요. 팬에 뜨거운 물을 붓고 컵을 놓아요. 물 높이는 원문에 없어 컵 절반 높이로 정했어요.",
                    Hint = "컵마다 8부 → 호일 × 3 → 뜨거운 물 컵 절반 → 컵 놓기", Clue = "원문 4 · 나누어 붓고 호일로 덮는다. 뜨거운 물을 담은 팬에"
                },
                new PotatoKitchen.StepDef
                {
                    Name = "150℃ 오븐에서 25~35분 중탕", Time = 40, Demo = PotatoKitchen.Demo.Tap,
                    Make = k => new BathBakeGame(k, s),
                    Desc = "오븐을 150℃로 맞추고 팬째 넣어 25~35분 중탕으로 구워요. 창을 누르면 호일을 들춰 볼 수 있어요. 가운데가 부드럽게 흔들리되 흐르지 않으면 꺼내요. 중심온도 71℃ 이상이면 안심이에요. 게임에서는 1초가 2.5분이에요.",
                    Hint = "150℃ → 넣기 → 가운데가 살짝 흔들리면 꺼내기", Clue = "원문 4~5 · 150℃ 25~35분, 가운데가 부드럽게 흔들리되 흐르지 않게"
                },
                new PotatoKitchen.StepDef
                {
                    Name = "식혀서 3시간 이상 냉장", Time = 34, Demo = PotatoKitchen.Demo.Tap,
                    Make = k => new PuddingChillGame(k, s),
                    Desc = "꺼낸 푸딩을 한 김 식힌 다음 냉장고에서 3시간 이상 차갑게 굳혀요. 뜨거울 때 넣으면 물방울이 맺혀요. 게임에서는 1초가 약 0.7시간이에요.",
                    Hint = "한 김 식히기 → 냉장고 → 3시간 넘으면 꺼내기", Clue = "원문 5 · 꺼내 식힌 후 3시간 이상 냉장"
                }
            };
            course.Measure = s.Summary();
            return course;
        }
    }

    // ====================================================================== shared
    internal abstract class PuddingGame : LabGame
    {
        protected readonly PuddingState S;
        protected static readonly Vector2 Pot = new Vector2(130, 98);
        protected const float PotRx = 46, PotRy = 21, PotDepth = 30;

        protected PuddingGame(KitchenContext k, PuddingState s) : base(k) => S = s;

        protected override void Commit() => S.Changed?.Invoke();

        protected void DrawCup(PixelCanvas a, int i, float x, float by, float bake = 0, float jiggle = 0, bool foil = true, float scale = 1.5f) =>
            PuddingArt.Cup(a, x, by, S.CupCar[i], S.CarCook, S.Fill[i], bake, foil ? S.Foil[i] : 0, jiggle, bake > .5f ? S.Pores : 0, K.Time, scale);

        /// <summary>Steam curling off something hot.</summary>
        protected void Steam(PixelCanvas a, float x, float y, int n, float strength)
        {
            for (int i = 0; i < n; i++)
            {
                float t = (K.Time * .5f + i * .37f) % 1;
                for (int k = 0; k < 3; k++)
                    a.Blend(Mathf.RoundToInt(x + (i - n / 2f) * 7 + Mathf.Sin(K.Time * 2 + i + k * .6f + t * 4) * 3),
                        Mathf.RoundToInt(y - t * 22 - k * 2), Color.white, strength * .4f * (1 - t));
            }
        }

        public static void ResultPlate(PixelCanvas a, PuddingState s, float time)
        {
            float set = Mathf.Min(s.Set > 1.15f ? 1 : s.Set, Mathf.Clamp01(s.Hours / 3f) * .4f + .6f);
            PuddingArt.Unmoulded(a, 94, 126, 1.45f, s.CarCook, set, s.Pores, time);
            DongpoArt.Spoon(a, 150, 140, PuddingArt.Custard, 0);
        }
    }

    // ====================================================================== 1. 캐러멜
    internal sealed class CaramelGame : PuddingGame
    {
        private enum Phase { Sugar, Water, Cook, Dilute, Divide }
        private static readonly Vector2 KettleAt = new Vector2(40, 70), MugAt = new Vector2(40, 112), BowlAt = new Vector2(40, 152);
        private static readonly float[] CupX = { 244, 274, 304 };
        private const float CupBy = 174;
        private Phase phase;
        private int scoops, spoons, poured;
        private float cook, act, wait, dilute = -1, smoke;
        private bool heat = true;

        public CaramelGame(KitchenContext k, PuddingState s) : base(k, s)
        {
            S.CarSugar = S.CarWater = S.CarCook = 0;
            S.Diluted = false;
            S.CupCar = new float[3];
        }

        private float Sugar => scoops * 5;

        public override void Update(float dt, bool active)
        {
            idle += dt;
            act = Mathf.Max(0, act - dt);
            wait = Mathf.Max(0, wait - dt);
            smoke -= dt;
            if (dilute >= 0 && dilute < 1)
            {
                dilute = Mathf.Min(1, dilute + dt * 1.4f);
                if (dilute >= 1)
                {
                    phase = Phase.Divide;
                    wait = .3f;
                }
            }

            if (phase == Phase.Cook && heat && active && !Done)
            {
                cook += dt * .075f;
                S.CarCook = cook;
                if (cook > 1.3f)
                    Submit();
                Commit();
            }

            if (phase == Phase.Cook && cook > .92f && smoke <= 0)
            {
                smoke = .25f;
                K.Parts.Emit(Pot.x + (R - .5f) * 50, Pot.y - 6, (R - .5f) * 6, -12 - R * 8,
                    cook > 1.05f ? Rgba(70, 60, 60, .5f) : Rgba(235, 230, 220, .3f), 1.2f, -5, 2, float.NaN, false, true);
            }

            if (!active || Done || wait > 0)
                return;
            if (phase == Phase.Sugar && Settled(Sugar, 33))
                phase = Phase.Water;
            else if (phase == Phase.Water && Settled(spoons, .8f))
                phase = Phase.Cook;
            else if (phase == Phase.Divide && poured >= 3 && act <= 0)
                End();
        }

        public override void Down(Vector2 p) => Submit();

        public override void Submit()
        {
            if (Done || wait > 0)
                return;
            idle = 0;
            switch (phase)
            {
                case Phase.Sugar:
                    scoops++;
                    S.CarSugar = Sugar;
                    act = .35f;
                    K.Play(Sfx.Salt);
                    break;
                case Phase.Water:
                    spoons++;
                    S.CarWater = spoons;
                    act = .35f;
                    K.Play(Sfx.Drip);
                    break;
                case Phase.Cook:
                    // 불 끄기: the caramel keeps the colour it has now.
                    heat = false;
                    phase = Phase.Dilute;
                    wait = .5f;
                    K.Play(Sfx.Tick);
                    break;
                case Phase.Dilute when dilute < 0:
                    dilute = 0;
                    S.Diluted = true;
                    K.Play(Sfx.Sizzle);
                    // It spits: 튀는 화상 주의.
                    for (int i = 0; i < 26; i++)
                        K.Parts.Emit(Pot.x + (R - .5f) * 30, Pot.y - 2, (R - .5f) * 50, -40 - R * 50, PuddingArt.Caramel(cook), .8f, 160, 1, Pot.y + 6, true);
                    for (int i = 0; i < 8; i++)
                        K.Parts.Emit(Pot.x + (R - .5f) * 40, Pot.y - 8, (R - .5f) * 6, -16 - R * 10, Rgba(240, 236, 228, .4f), 1.4f, -5, 2,
                            float.NaN, false, true);
                    break;
                case Phase.Divide when poured < 3 && act <= 0:
                    S.CupCar[poured] = 1;
                    poured++;
                    act = .45f;
                    K.Play(Sfx.Pour);
                    break;
            }

            Commit();
        }

        private void End()
        {
            int c = Band(cook, .7f, .95f, .5f, 1.12f), sg = Band(Sugar, 35, 35, 25, 45), w = Band(spoons, 1, 1, 0, 2);
            int score = (c * 3 + sg + w) / 5;
            string note = score >= 90 ? "젓지 않고 고운 갈색까지 끓여 컵 바닥에 나눴어요"
                : c < 100 ? (cook < .7f ? "색이 연해 캐러멜 맛이 약해요" : "너무 졸여 캐러멜이 써요")
                : sg < 100 ? "캐러멜 설탕이 35g이 아니에요"
                : "물 양이 1큰술이 아니에요";
            Grade(score, note);
        }

        public override (int, string) Timeout()
        {
            Commit();
            return ((int)phase * 15, "설탕과 물을 넣고 갈색이 되면 불을 꺼요");
        }

        public override void Skip()
        {
            S.CarSugar = 35;
            S.CarWater = 1;
            S.CarCook = .8f;
            S.Diluted = true;
            S.CupCar = new float[] { 1, 1, 1 };
        }

        public override string Measure() => $"설탕 {Sugar}g · 물 {spoons}큰술 · 캐러멜 {ColourName}";

        private string ColourName => cook < .35f ? "투명" : cook < .7f ? "노란색" : cook < .95f ? "갈색" : cook < 1.1f ? "진한 갈색" : "탔음";

        public override void Gauges(List<Gauge> list)
        {
            switch (phase)
            {
                case Phase.Sugar:
                    list.Add(Zone("캐러멜용 설탕", Sugar, 60, 33, 37, $"{Sugar}g", "35g"));
                    break;
                case Phase.Water:
                    list.Add(Zone("물", spoons, 3, .8f, 1.2f, $"{spoons}큰술", "1큰술"));
                    break;
                case Phase.Cook:
                    list.Add(Zone("캐러멜 색 · 젓지 않기", cook, 1.4f, .7f, .95f, ColourName, "갈색"));
                    break;
                case Phase.Dilute:
                    list.Add(Plain("불 끄고 뜨거운 물 1큰술", Mathf.Max(0, dilute), "튀어요!"));
                    break;
                default:
                    list.Add(Plain("컵 바닥에 나눠 담기", poured / 3f, $"{poured}/3"));
                    break;
            }
        }

        public override Callout? Shout =>
            phase == Phase.Cook && cook > 1 ? new Callout("타요!", "#ffb08a")
            : phase == Phase.Cook && cook >= .7f && cook <= .95f ? new Callout("갈색!", "#a8dcb0")
            : phase == Phase.Dilute && dilute >= 0 && dilute < .6f ? new Callout("치익!", "#ffd08a") : (Callout?)null;

        public override void Art(PixelCanvas a)
        {
            PuddingArt.Burner(a, Pot.x, Pot.y + PotDepth - 8, PotRx, PotRy, heat && phase == Phase.Cook, K.Time);
            Color32 contents;
            float level, boil = 0;
            if (phase == Phase.Sugar)
            {
                contents = Hex("#f4f2ee");
                level = 0;
            }
            else if (phase == Phase.Water)
            {
                contents = Mix(Hex("#f4f2ee"), Hex("#e8e2d0"), spoons);
                level = .3f + spoons * .05f;
            }
            else
            {
                contents = PuddingArt.Caramel(cook);
                level = (.35f - Mathf.Min(.08f, cook * .07f)) * (1 - poured / 3f) + (dilute > 0 ? .04f : 0);
                boil = heat ? Mathf.Clamp01(cook * 4) : dilute >= 0 && dilute < 1 ? 1.4f * (1 - dilute) : 0;
            }

            if (poured >= 3)
                level = .06f;
            PuddingArt.Saucepan(a, Pot.x, Pot.y, PotRx, PotRy, PotDepth, contents, level, boil, K.Time);
            // The sugar sits as a dry white heap in the bottom until the water wets it.
            if (phase == Phase.Sugar && scoops > 0)
            {
                float mr = 8 + Mathf.Sqrt(scoops) * 6, my = Pot.y + 8;
                for (int y = Mathf.FloorToInt(my - mr * .6f); y <= my + mr * .4f; y++)
                for (int x = Mathf.FloorToInt(Pot.x - mr); x <= Pot.x + mr; x++)
                {
                    float nx = (x + .5f - Pot.x) / mr, ny = (y + .5f - my) / (mr * .35f);
                    float top = -(1 - nx * nx) * 1.6f;
                    if (Mathf.Abs(nx) > 1 || ny < top || ny > Mathf.Sqrt(Mathf.Max(0, 1 - nx * nx)))
                        continue;
                    float light = .75f - nx * .25f - (ny - top) * .05f;
                    a.Blend(x, y, Hash(x * 3, y * 7) < .2f ? Color.white : Sh(Ramp("#b8b4ac", "#dcd8d0", "#f2f0ec", "#ffffff"), light, x, y));
                }
            }

            a.Blit(PuddingArt.Kettle, KettleAt.x - 20, KettleAt.y - 16);
            a.Blit(TiramisuArt.Mug, MugAt.x - 12, MugAt.y - 11);
            a.Blit(PuddingArt.SugarBowl, BowlAt.x - 15, BowlAt.y - 9);
            Steam(a, KettleAt.x - 16, KettleAt.y - 6, 2, .8f);
            for (int i = 0; i < 3; i++)
                PuddingArt.Cup(a, CupX[i], CupBy, S.CupCar[i], cook, 0, 0, 0, 0, 0, 0, 1.15f);
        }

        public override void ArtTop(PixelCanvas a)
        {
            if (Done)
                return;
            float t = 1 - act / .35f;
            switch (phase)
            {
                case Phase.Sugar:
                    if (act > 0)
                        DongpoArt.Spoon(a, Pot.x - 10 + (scoops % 3) * 10, Pot.y - 14, Color.white, Mathf.Clamp01(t), true);
                    else
                        Arrow(a, BowlAt.x, BowlAt.y - 14);
                    break;
                case Phase.Water:
                    if (act > 0)
                        DongpoArt.Spoon(a, Pot.x + 6, Pot.y - 12, PuddingArt.WaterC, Mathf.Clamp01(t));
                    else
                        Arrow(a, MugAt.x, MugAt.y - 16);
                    break;
                case Phase.Dilute:
                    if (dilute < 0)
                    {
                        if (wait <= 0)
                            Arrow(a, KettleAt.x, KettleAt.y - 22);
                    }
                    else if (dilute < .5f)
                        DongpoArt.Spoon(a, Pot.x - 4, Pot.y - 14, PuddingArt.WaterC, dilute * 2);
                    break;
                case Phase.Divide:
                    if (act > 0 && poured > 0)
                    {
                        float p = 1 - act / .45f;
                        Vector2 at = Vector2.Lerp(Pot + new Vector2(0, -12), new Vector2(CupX[poured - 1] - 2, CupBy - PuddingArt.CupH * 1.15f - 6), Mathf.Min(1, p * 1.6f));
                        DongpoArt.Spoon(a, at.x, at.y, PuddingArt.Caramel(cook), p > .7f ? (p - .7f) / .3f : 0);
                    }
                    else if (poured < 3)
                        Arrow(a, CupX[poured], CupBy - PuddingArt.CupH * 1.15f - 12);
                    break;
            }
        }
    }

    // ====================================================================== 2. 우유 데우기
    internal sealed class WarmMilkGame : PuddingGame
    {
        private enum Phase { Milk, Sugar, Heat }
        private static readonly Vector2 JugAt = new Vector2(40, 100), BowlAt = new Vector2(40, 152);
        private Phase phase;
        private int pours, scoops;
        private float temp = 20, act, wait;
        private bool heat;

        public WarmMilkGame(KitchenContext k, PuddingState s) : base(k, s)
        {
            S.Milk = S.Sugar = 0;
            S.MilkTemp = 20;
        }

        private float Milk => pours * 50;
        private float Sugar => scoops * 5;

        public override void Update(float dt, bool active)
        {
            idle += dt;
            act = Mathf.Max(0, act - dt);
            wait = Mathf.Max(0, wait - dt);
            if (heat)
            {
                temp = Mathf.Min(100, temp + dt * 3.6f);
                S.MilkTemp = temp;
                if (temp >= 99)
                    Submit();
                Commit();
            }

            if (!active || Done || wait > 0)
                return;
            if (phase == Phase.Milk && Settled(Milk, 240))
                phase = Phase.Sugar;
            else if (phase == Phase.Sugar && Settled(Sugar, 43))
            {
                phase = Phase.Heat;
                heat = true;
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
                case Phase.Milk:
                    pours++;
                    S.Milk = Milk;
                    act = .4f;
                    K.Play(Sfx.Pour);
                    break;
                case Phase.Sugar:
                    scoops++;
                    S.Sugar = Sugar;
                    act = .35f;
                    K.Play(Sfx.Salt);
                    break;
                default:
                    if (!heat)
                        return;
                    heat = false;
                    K.Play(Sfx.Tick);
                    End();
                    break;
            }

            Commit();
        }

        private void End()
        {
            int m = Band(Milk, 240, 260, 150, 350), sg = Band(Sugar, 43, 47, 30, 60), t = Band(temp, 50, 60, 40, 75);
            int score = (m + sg + t * 3) / 5;
            string note = score >= 90 ? $"{temp:0}℃, 끓이지 않고 설탕이 다 녹았어요"
                : t < 100 ? (temp < 50 ? "덜 데워 설탕이 덜 녹았어요" : temp > 80 ? "끓어서 우유에 막이 생겼어요" : "조금 뜨거워요. 달걀이 익을 수 있어요")
                : m < 100 ? "우유가 250mL가 아니에요"
                : "설탕이 45g이 아니에요";
            Grade(score, note);
        }

        public override (int, string) Timeout()
        {
            Commit();
            return ((int)phase * 20, "우유와 설탕을 넣고 50~60℃에서 불을 꺼요");
        }

        public override void Skip()
        {
            S.Milk = 250;
            S.Sugar = 45;
            S.MilkTemp = 55;
        }

        public override string Measure() => $"우유 {Milk}mL · 설탕 {Sugar}g · {temp:0}℃";

        public override void Gauges(List<Gauge> list)
        {
            switch (phase)
            {
                case Phase.Milk:
                    list.Add(Zone("우유", Milk, 400, 240, 260, $"{Milk}mL", "250mL"));
                    break;
                case Phase.Sugar:
                    list.Add(Zone("설탕", Sugar, 70, 43, 47, $"{Sugar}g", "45g"));
                    break;
                default:
                    list.Add(Zone("우유 온도 · 끓이지 않기", temp, 100, 50, 60, $"{temp:0}℃", "50~60℃"));
                    break;
            }
        }

        public override Callout? Shout =>
            phase == Phase.Heat && temp > 75 ? new Callout("끓어요!", "#ffb08a")
            : phase == Phase.Heat && temp >= 50 && temp <= 60 ? new Callout("불 끄기!", "#a8dcb0") : (Callout?)null;

        public override void Art(PixelCanvas a)
        {
            PuddingArt.Burner(a, Pot.x, Pot.y + PotDepth - 8, PotRx, PotRy, heat, K.Time);
            float level = Milk / 250f * .85f;
            float boil = temp > 80 ? (temp - 80) / 20f : 0, skin = temp > 70 ? (temp - 70) / 30f : 0;
            PuddingArt.Saucepan(a, Pot.x, Pot.y, PotRx, PotRy, PotDepth, PuddingArt.MilkC, level, boil, K.Time, skin);
            // Sugar crystals sink and vanish as the milk warms.
            float undissolved = phase == Phase.Heat ? Mathf.Clamp01((48 - temp) / 20f) : 1;
            for (int i = 0; i < scoops * 8 * undissolved; i++)
                a.FillRect(Mathf.Round(Pot.x + (Hash(i, 13) - .5f) * 56), Mathf.Round(Pot.y + 4 + (Hash(i, 15) - .5f) * 20), 1, 1, Hex("#e8e4dc"));
            if (phase == Phase.Heat || temp > 20)
            {
                PuddingArt.Thermometer(a, Pot.x + 22, Pot.y + 10, temp);
                Steam(a, Pot.x - 8, Pot.y - 10, 3, Mathf.Clamp01((temp - 40) / 30f));
            }

            if (act <= 0 || phase != Phase.Milk)
                a.Blit(PuddingArt.Jug(1 - Milk / 250f, PuddingArt.MilkC), JugAt.x - 17, JugAt.y - 17);
            a.Blit(PuddingArt.SugarBowl, BowlAt.x - 15, BowlAt.y - 9);
        }

        public override void ArtTop(PixelCanvas a)
        {
            if (Done)
                return;
            float t = 1 - act / .35f;
            switch (phase)
            {
                case Phase.Milk:
                    if (act > 0)
                    {
                        // The jug tipped over the pot with a stream of milk.
                        a.BlitRotated(PuddingArt.Jug(1 - Milk / 250f, PuddingArt.MilkC), Pot.x - 30, Pot.y - 46, -.9f, -17, -17);
                        for (int y = (int)Pot.y - 44; y < Pot.y; y++)
                            a.FillRect(Pot.x - 40 + (y - Pot.y + 44) * .15f, y, 3, 1, PuddingArt.Shade(PuddingArt.MilkC, .7f, 0, y));
                    }
                    else
                        Arrow(a, JugAt.x, JugAt.y - 22);
                    break;
                case Phase.Sugar:
                    if (act > 0)
                        DongpoArt.Spoon(a, Pot.x - 12 + (scoops % 3) * 12, Pot.y - 14, Color.white, Mathf.Clamp01(t), true);
                    else
                        Arrow(a, BowlAt.x, BowlAt.y - 14);
                    break;
            }
        }
    }

    // ====================================================================== 3. 달걀 · 우유 · 바닐라 · 체
    internal sealed class EggMixGame : PuddingGame
    {
        private enum Phase { Crack, Beat, Milk, Vanilla, Strain }
        private static readonly Vector2 Bowl = new Vector2(150, 93), EggAt = new Vector2(266, 80), MilkPot = new Vector2(272, 128),
            VanillaAt = new Vector2(40, 96), JugAt = new Vector2(172, 150), SmallBowl = new Vector2(84, 74);
        private Phase phase;
        private int eggs, strokes, pours, strains;
        private float act, wait, foam, lumps, last = -9, vanillaClock, crack;
        private bool vanilla;

        public EggMixGame(KitchenContext k, PuddingState s) : base(k, s)
        {
            S.Eggs = 0;
            S.Beat = S.Foam = S.Mixed = S.Lumps = S.Strained = 0;
            S.VanillaIn = false;
        }

        private float Beat => strokes * .12f;
        private float Mixed => pours * 50;
        private float Strain => strains / 4f;

        public override void Update(float dt, bool active)
        {
            idle += dt;
            act = Mathf.Max(0, act - dt);
            wait = Mathf.Max(0, wait - dt);
            crack = Mathf.Max(0, crack - dt);
            foam = Mathf.Max(0, foam - dt * .01f);
            if (!active || Done || wait > 0)
                return;
            switch (phase)
            {
                case Phase.Crack when eggs >= 2 && crack <= 0:
                    phase = Phase.Beat;
                    break;
                case Phase.Beat when Settled(Beat, .8f):
                    phase = Phase.Milk;
                    break;
                case Phase.Milk when Settled(Mixed, 240):
                    phase = Phase.Vanilla;
                    vanillaClock = 0;
                    break;
                case Phase.Vanilla:
                    // 선택: add it, or leave it out and the batter moves on after a moment.
                    vanillaClock += dt;
                    if (vanilla && act <= 0 || vanillaClock > 4)
                        phase = Phase.Strain;
                    break;
                case Phase.Strain when strains >= 4 && act <= 0:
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
            float now = K.Time, gap = now - last;
            last = now;
            switch (phase)
            {
                case Phase.Crack when eggs < 2 && crack <= 0:
                    eggs++;
                    crack = .5f;
                    S.Eggs = eggs;
                    K.Play(Sfx.Peel);
                    break;
                case Phase.Beat:
                    strokes++;
                    act = .3f;
                    // 거품 적게: fast whisking beats air in.
                    if (gap < .25f)
                        foam += .12f;
                    S.Beat = Beat;
                    S.Foam = foam;
                    K.Play(Sfx.Stir);
                    break;
                case Phase.Milk:
                    pours++;
                    act = .4f;
                    // 조금씩: pouring the warm milk in too fast sets bits of egg.
                    if (gap < .3f)
                        lumps += .15f;
                    S.Mixed = Mixed;
                    S.Lumps = lumps;
                    K.Play(Sfx.Pour);
                    break;
                case Phase.Vanilla when !vanilla:
                    vanilla = true;
                    act = .5f;
                    S.VanillaIn = true;
                    K.Play(Sfx.Drip);
                    break;
                case Phase.Strain when strains < 4 && act <= 0:
                    strains++;
                    act = .45f;
                    S.Strained = Strain;
                    K.Play(Sfx.Pour);
                    break;
            }

            Commit();
        }

        private void End()
        {
            int b = Band(Beat, .8f, 1.1f, .5f, 1.5f), f = Band(-foam, -.25f, 0, -.7f, 0), m = Band(Mixed, 240, 260, 150, 350), l = Band(-lumps, -.2f, 0, -.8f, 0);
            int score = (b + f * 2 + m * 2 + l) / 6;
            string note = score >= 90 ? (vanilla ? "거품 없이 매끈하게 섞어 바닐라 향까지 넣고 체에 걸렀어요" : "거품 없이 매끈하게 섞어 체에 걸렀어요")
                : f < 100 ? "너무 세게 풀어 거품이 많아요. 구우면 구멍이 생겨요"
                : l < 100 ? "우유를 한꺼번에 부어 달걀이 조금 익었어요"
                : b < 100 ? (Beat < .8f ? "달걀이 덜 풀려 흰자가 뭉쳐요" : "너무 오래 풀었어요")
                : "우유 양이 250mL가 아니에요";
            Grade(score, note);
        }

        public override (int, string) Timeout()
        {
            Commit();
            return ((int)phase * 15, "달걀을 살살 풀고 우유를 조금씩, 체에 걸러요");
        }

        public override void Skip()
        {
            S.Eggs = 2;
            S.Beat = .9f;
            S.Foam = 0;
            S.Mixed = 250;
            S.Lumps = 0;
            S.VanillaIn = true;
            S.Strained = 1;
        }

        public override string Measure() => $"달걀 {eggs}개 · 풀기 {Beat * 100:0}% · 거품 {foam * 100:0}% · 우유 {Mixed}mL{(vanilla ? " · 바닐라" : "")}";

        public override void Gauges(List<Gauge> list)
        {
            switch (phase)
            {
                case Phase.Crack:
                    list.Add(Plain("달걀 깨 넣기", eggs / 2f, $"{eggs}/2개"));
                    break;
                case Phase.Beat:
                    list.Add(Zone("거품 적게 살살 풀기", Beat, 1.5f, .8f, 1.1f, $"{Beat * 100:0}%", "고르게"));
                    break;
                case Phase.Milk:
                    list.Add(Zone("데운 우유 조금씩", Mixed, 400, 240, 260, $"{Mixed}mL", "250mL"));
                    break;
                case Phase.Vanilla:
                    list.Add(Plain("바닐라 1/2작은술 (선택)", vanilla ? 1 : Mathf.Clamp01(vanillaClock / 4), vanilla ? "넣음" : "넣거나 기다리기"));
                    break;
                default:
                    list.Add(Plain("체에 거르기", Strain, $"{strains}/4"));
                    break;
            }
        }

        public override Callout? Shout =>
            phase == Phase.Beat && foam > .2f ? new Callout("거품이 생겨요!", "#ffb08a")
            : phase == Phase.Milk && act > 0 && lumps > 0 ? new Callout("조금씩!", "#ffb08a") : (Callout?)null;

        private Color32 Batter => Mix(Mix(PuddingArt.Egg, Hex("#f8e8a8"), Mathf.Clamp01(Beat)), PuddingArt.Custard, Mathf.Clamp01(Mixed / 250f));

        public override void Art(PixelCanvas a)
        {
            if (phase == Phase.Strain)
            {
                ArtStrain(a);
                return;
            }

            a.Blit(KitchenArt.MixBowl, 68, 41);
            float amount = (eggs * 50 + Mixed) / 350f;
            if (amount > 0)
            {
                float rx = 18 + 38 * Mathf.Sqrt(Mathf.Min(1.1f, amount)), ry = rx * .42f;
                float beat = Mathf.Clamp01(Beat), swirl = K.Time * (act > 0 ? 6 : 1);
                for (int y = Mathf.FloorToInt(Bowl.y - ry); y <= Bowl.y + ry; y++)
                for (int x = Mathf.FloorToInt(Bowl.x - rx); x <= Bowl.x + rx; x++)
                {
                    float nx = (x + .5f - Bowl.x) / rx, ny = (y + .5f - Bowl.y) / ry;
                    if (nx * nx + ny * ny > 1)
                        continue;
                    float light = .62f - nx * .1f - ny * .12f;
                    Color32 c = Batter;
                    // Whole yolks sitting in the clear white until beaten.
                    if (beat < .5f && eggs > 0)
                    {
                        for (int e = 0; e < eggs; e++)
                        {
                            float yx = Bowl.x - 10 + e * 18, yy = Bowl.y - 2 + e * 3;
                            float d = Sq((x + .5f - yx) / (9 * (1 - beat))) + Sq((y + .5f - yy) / (6 * (1 - beat)));
                            if (d < 1)
                            {
                                c = PuddingArt.Egg;
                                light = .7f - d * .25f + (d < .2f ? .15f : 0);
                            }
                        }

                        if (c.r != PuddingArt.Egg.r || c.g != PuddingArt.Egg.g)
                            c = Mix(Hex("#f0e6c0"), Batter, beat);
                    }
                    else if (beat < 1 && Vn(x / 6f + swirl, y / 3f) > .5f + beat * .45f)
                        c = Mix(c, Hex("#f4ecd0"), .5f);   // streaks of white left

                    if (Mathf.Abs(Vn(x / 9f + swirl * .3f, y / 4f) - .5f) < .025f)
                        light += .1f;
                    a.Blend(x, y, PuddingArt.Shade(c, light, x, y));
                }

                // Foam on top when it was beaten too hard.
                for (int i = 0; i < foam * 120; i++)
                {
                    float fx = Bowl.x + (Hash(i, 21) - .5f) * rx * 1.4f, fy = Bowl.y + (Hash(i, 23) - .5f) * ry * 1.2f;
                    a.Ellipse(fx, fy, 1.6f, 1.2f, Hex("#fffaf0"));
                    a.FillRect(Mathf.Round(fx), Mathf.Round(fy), 1, 1, Hex("#e8dcb8"));
                }

                // Bits of set egg from milk poured in too fast.
                for (int i = 0; i < lumps * 40; i++)
                    a.FillRect(Mathf.Round(Bowl.x + (Hash(i, 31) - .5f) * rx * 1.3f), Mathf.Round(Bowl.y + (Hash(i, 33) - .5f) * ry), 2, 1, Hex("#f8f0d0"));
            }

            for (int i = eggs; i < 2; i++)
                a.Blit(PuddingArt.EggSprite, EggAt.x - 7 + i * 16, EggAt.y - 9 + i * 3);
            if (phase >= Phase.Milk && (act <= 0 || phase != Phase.Milk))
            {
                a.Blit(PuddingArt.Jug(1 - Mixed / 250f, PuddingArt.MilkC), MilkPot.x - 17, MilkPot.y - 17);
                Steam(a, MilkPot.x - 4, MilkPot.y - 18, 2, .6f);
            }
            if (!vanilla || act <= 0)
                a.Blit(PuddingArt.Vanilla, VanillaAt.x - 5, VanillaAt.y - 12);
        }

        private void ArtStrain(PixelCanvas a)
        {
            float left = 1 - Strain;
            // The jug below, the sieve over it, the bowl tipped from the left.
            a.BlitScaled(PuddingArt.Jug(Strain * .85f, Batter), JugAt.x - 34, JugAt.y - 66, 68, 68);
            float sx = JugAt.x - 20, sy = JugAt.y - 74;
            a.Blit(TiramisuArt.Sieve, sx - 28, sy - 4);
            // What the sieve catches: the chalazae and any bubbles or set bits.
            for (int i = 0; i < strains * 3 + (foam + lumps) * 20 * Strain; i++)
                a.FillRect(Mathf.Round(sx + (Hash(i, 41) - .5f) * 30), Mathf.Round(sy + 4 + Hash(i, 43) * 4), 2, 1, i % 3 == 0 ? Hex("#f2e6b8") : Hex("#fbf4dc"));
            SteelBowl(a, SmallBowl.x, SmallBowl.y, 34, 11, 16, c =>
            {
                if (left > 0)
                    c.Ellipse(SmallBowl.x, SmallBowl.y + 1 + (1 - left) * 4, 30 * (.4f + .6f * left), 8 * (.4f + .6f * left), PuddingArt.Shade(Batter, .6f, 0, 0));
            });
            if (act > 0)
                for (int y = (int)SmallBowl.y - 4; y < sy + 2; y++)
                {
                    float t = (y - SmallBowl.y + 4) / (sy + 6 - SmallBowl.y);
                    a.FillRect(Mathf.Round(Mathf.Lerp(SmallBowl.x + 32, sx - 4, t * t)), y, 3, 1, PuddingArt.Shade(Batter, .66f, 0, y));
                }
        }

        public override void ArtTop(PixelCanvas a)
        {
            if (Done)
                return;
            switch (phase)
            {
                case Phase.Crack:
                    if (crack > 0)
                    {
                        // Shell halves opening over the bowl.
                        float o = (1 - crack / .5f) * 6;
                        a.BlitRotated(PuddingArt.EggSprite, Bowl.x - 6 - o, Bowl.y - 30, -.6f, -7, -9);
                        a.BlitRotated(PuddingArt.EggSprite, Bowl.x + 6 + o, Bowl.y - 30, .6f, -7, -9);
                        a.FillRect(Bowl.x - 1, Bowl.y - 24, 3, 14 * (1 - crack / .5f), PuddingArt.Egg);
                    }
                    else if (eggs < 2)
                        Arrow(a, EggAt.x + eggs * 16, EggAt.y - 16);
                    break;
                case Phase.Beat:
                {
                    float ang = K.Time * (act > 0 ? 14 : 3);
                    PuddingArt.Whisk(a, Bowl.x - 14 + Mathf.Cos(ang) * 18, Bowl.y - 4 + Mathf.Sin(ang) * 7, -.6f);
                    break;
                }
                case Phase.Milk:
                    PuddingArt.Whisk(a, Bowl.x - 30, Bowl.y - 2, -.6f);
                    if (act > 0)
                    {
                        // The jug of warm milk tipped over the rim, a thin stream: little by little.
                        a.BlitRotated(PuddingArt.Jug(1 - Mixed / 250f, PuddingArt.MilkC), Bowl.x + 44, Bowl.y - 40, -.9f, -17, -17);
                        for (int y = (int)Bowl.y - 40; y < Bowl.y - 2; y++)
                            a.FillRect(Bowl.x + 30, y, 2, 1, PuddingArt.Shade(PuddingArt.MilkC, .72f, 0, y));
                    }
                    else
                        Arrow(a, MilkPot.x, MilkPot.y - 24);
                    break;
                case Phase.Vanilla:
                    if (act > 0)
                    {
                        a.BlitRotated(PuddingArt.Vanilla, Bowl.x + 18, Bowl.y - 30, -2.2f, -5, -12);
                        a.FillRect(Bowl.x + 10, Bowl.y - 20 + (1 - act / .5f) * 14, 1, 2, Hex("#5a2a10"));
                    }
                    else if (!vanilla)
                        Arrow(a, VanillaAt.x, VanillaAt.y - 20);
                    break;
                case Phase.Strain when act <= 0 && strains < 4:
                    Arrow(a, SmallBowl.x, SmallBowl.y - 20);
                    break;
            }
        }
    }

    // ====================================================================== 4. 컵에 붓고 호일 · 뜨거운 물 팬
    internal sealed class CupsGame : PuddingGame
    {
        private enum Phase { Pour, Foil, Water, Place }
        private static readonly float[] CupX = { 104, 160, 216 };
        private const float RowBy = 114, BathBy = 172, BathW = 216, BathCx = 160, Sc = 1.5f;
        private static readonly Vector2 FoilAt = new Vector2(282, 82), KettleAt = new Vector2(292, 116);
        private Phase phase;
        private int cup, foils, kettle, placed;
        private float act, wait;
        private readonly float[] drop = new float[3], move = new float[3];

        public CupsGame(KitchenContext k, PuddingState s) : base(k, s)
        {
            S.Fill = new float[3];
            S.Foil = new float[3];
            S.Water = 0;
            S.InBath = false;
        }

        private float Water => kettle * .1f;

        public override void Update(float dt, bool active)
        {
            idle += dt;
            act = Mathf.Max(0, act - dt);
            wait = Mathf.Max(0, wait - dt);
            for (int i = 0; i < 3; i++)
            {
                if (drop[i] > 0 && drop[i] < 1)
                {
                    drop[i] = Mathf.Min(1, drop[i] + dt * 3);
                    S.Foil[i] = drop[i];
                }

                if (move[i] > 0 && move[i] < 1)
                    move[i] = Mathf.Min(1, move[i] + dt * 2.5f);
            }

            if (!active || Done || wait > 0)
                return;
            switch (phase)
            {
                case Phase.Pour when Settled(S.Fill[cup], .8f):
                    cup++;
                    if (cup >= 3)
                    {
                        phase = Phase.Foil;
                        cup = 2;
                    }

                    break;
                case Phase.Foil when foils >= 3 && drop[2] >= 1:
                    phase = Phase.Water;
                    break;
                case Phase.Water when Settled(Water, .45f):
                    phase = Phase.Place;
                    break;
                case Phase.Place when placed >= 3 && move[2] >= 1:
                    S.InBath = true;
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
                case Phase.Pour:
                    S.Fill[cup] = Mathf.Min(1.25f, S.Fill[cup] + .15f);
                    act = .35f;
                    K.Play(Sfx.Pour);
                    break;
                case Phase.Foil when foils < 3:
                    drop[foils] = .01f;
                    foils++;
                    K.Play(Sfx.Peel);
                    break;
                case Phase.Water:
                    kettle++;
                    S.Water = Water;
                    act = .4f;
                    K.Play(Sfx.Pour);
                    break;
                case Phase.Place when placed < 3 && (placed == 0 || move[placed - 1] >= 1):
                    move[placed] = .01f;
                    placed++;
                    K.Play(Sfx.Tap);
                    break;
            }

            Commit();
        }

        private void End()
        {
            int fill = 0;
            float lo = 9, hi = 0;
            foreach (float f in S.Fill)
            {
                fill += Band(f, .8f, .95f, .6f, 1.1f);
                lo = Mathf.Min(lo, f);
                hi = Mathf.Max(hi, f);
            }

            fill /= 3;
            int even = Band(lo - hi, -.15f, 0, -.45f, 0), w = Band(Water, .4f, .6f, .2f, .8f);
            int score = (fill * 2 + even + w * 2) / 5;
            string note = score >= 90 ? "세 컵에 고르게 붓고 호일을 덮어 뜨거운 물 팬에 놓았어요"
                : fill < 100 ? (lo < .8f ? "컵이 덜 찼어요" : "컵에 너무 가득 부어 넘쳐요")
                : even < 100 ? "컵마다 양이 달라요"
                : Water < .4f ? "물이 적어 컵 아래가 세게 익어요" : "물이 많아 컵이 떠요";
            Grade(score, note);
        }

        public override (int, string) Timeout()
        {
            Commit();
            return ((int)phase * 15, "컵에 붓고 호일을 덮은 뒤 뜨거운 물 팬에 놓아요");
        }

        public override void Skip()
        {
            S.Fill = new[] { .9f, .9f, .9f };
            S.Foil = new float[] { 1, 1, 1 };
            S.Water = .5f;
            S.InBath = true;
        }

        public override string Measure() => $"컵 {Pct(0)} · {Pct(1)} · {Pct(2)} · 호일 {foils}/3 · 물 {Water * 100:0}%";

        private string Pct(int i) => $"{S.Fill[i] * 100:0}%";

        public override void Gauges(List<Gauge> list)
        {
            switch (phase)
            {
                case Phase.Pour:
                    list.Add(Zone($"{cup + 1}번째 컵에 붓기", S.Fill[cup], 1.3f, .8f, .95f, $"{S.Fill[cup] * 100:0}%", "8~9부"));
                    break;
                case Phase.Foil:
                    list.Add(Plain("호일로 덮기", foils / 3f, $"{foils}/3"));
                    break;
                case Phase.Water:
                    list.Add(Zone("팬에 뜨거운 물", Water, 1, .45f, .55f, $"컵 높이 {Water * 100:0}%", "절반"));
                    break;
                default:
                    list.Add(Plain("팬에 컵 놓기", placed / 3f, $"{placed}/3"));
                    break;
            }
        }

        public override Callout? Shout => phase == Phase.Pour && S.Fill[cup] > 1 ? new Callout("넘쳐요!", "#ffb08a") : (Callout?)null;

        private Vector2 CupPos(int i)
        {
            float t = move[i];
            float x = Mathf.Lerp(CupX[i], BathCx - 60 + i * 60, t), y = Mathf.Lerp(RowBy, BathBy - 2, t) - Mathf.Sin(t * Mathf.PI) * 16;
            return new Vector2(x, y);
        }

        public override void Art(PixelCanvas a)
        {
            PuddingArt.BathBack(a, BathCx, BathBy, BathW, Sc);
            // Cups already in the tray are drawn inside it, before its front wall and the water.
            for (int i = 0; i < 3; i++)
                if (move[i] >= .7f)
                    DrawCup(a, i, CupPos(i).x, CupPos(i).y);
            PuddingArt.BathFront(a, BathCx, BathBy, BathW, Water, K.Time, Sc);
            Steam(a, BathCx, BathBy - 20, Water > 0 ? 4 : 0, .7f);
            for (int i = 0; i < 3; i++)
                if (move[i] < .7f)
                    DrawCup(a, i, CupPos(i).x, CupPos(i).y);
            a.Blit(PuddingArt.FoilRoll, FoilAt.x - 23, FoilAt.y - 6);
            if (phase != Phase.Water || act <= 0)
                a.Blit(PuddingArt.Kettle, KettleAt.x - 20, KettleAt.y - 16);
            if (phase == Phase.Pour || phase == Phase.Foil && foils == 0)
                a.Blit(PuddingArt.Jug(1 - (S.Fill[0] + S.Fill[1] + S.Fill[2]) / 2.7f, PuddingArt.Custard), 34 - 17, 98 - 17);
        }

        public override void ArtTop(PixelCanvas a)
        {
            if (Done)
                return;
            switch (phase)
            {
                case Phase.Pour when act > 0:
                {
                    float x = CupX[cup];
                    float left = 1 - (S.Fill[0] + S.Fill[1] + S.Fill[2]) / 2.7f;
                    a.BlitRotated(PuddingArt.Jug(left, PuddingArt.Custard), x - 18, RowBy - 70, -1f, -17, -17);
                    for (int y = (int)(RowBy - 64); y < RowBy - PuddingArt.CupH * Sc * S.Fill[cup] * .84f; y++)
                        a.FillRect(x - 3, y, 3, 1, PuddingArt.Shade(PuddingArt.Custard, .68f, 0, y));
                    break;
                }
                case Phase.Pour:
                    Arrow(a, CupX[cup], RowBy - PuddingArt.CupH * Sc - 10);
                    break;
                case Phase.Foil when foils < 3:
                    Arrow(a, FoilAt.x, FoilAt.y - 12);
                    break;
                case Phase.Water when act > 0:
                {
                    a.BlitRotated(PuddingArt.Kettle, BathCx + 108, BathBy - 64, -.6f, -20, -16);
                    for (int y = (int)(BathBy - 58); y < BathBy - 6; y++)
                        a.FillRect(BathCx + 90 - (y - BathBy + 58) * .1f, y, 2, 1, Hex("#cfeaf2"), .85f);
                    break;
                }
                case Phase.Water:
                    Arrow(a, KettleAt.x, KettleAt.y - 22);
                    break;
                case Phase.Place when placed < 3:
                    Arrow(a, CupX[placed], RowBy - PuddingArt.CupH * Sc - 12);
                    break;
            }
        }
    }

    // ====================================================================== 5. 150℃ 중탕 굽기
    internal sealed class BathBakeGame : PuddingGame
    {
        private enum Phase { Dial, Load, Bake, Out }
        private Phase phase;
        private int temp = 100;
        private float slide, minutes, door, peek, steam;

        public BathBakeGame(KitchenContext k, PuddingState s) : base(k, s)
        {
            S.Oven = temp;
            S.Minutes = 0;
            S.Set = 0;
        }

        private float Set => minutes / 30f * (temp / 150f) * (S.Water < .3f ? 1.1f : 1);
        private float Centre => Mathf.Min(96, 20 + 60 * Set);

        public override void Update(float dt, bool active)
        {
            idle += dt;
            peek = Mathf.Max(0, peek - dt);
            if (phase == Phase.Load && slide > 0)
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
            if (phase == Phase.Dial && Settled(temp, 145))
                phase = Phase.Load;
            else if (phase == Phase.Bake)
            {
                minutes += dt * 2.5f;
                S.Minutes = minutes;
                S.Set = Set;
                steam -= dt;
                if (steam <= 0)
                {
                    steam = .35f;
                    K.Parts.Emit(OvenArt.Cx + (R - .5f) * 120, OvenArt.RackY(false) - 18, (R - .5f) * 6, -10 - R * 8, Rgba(235, 230, 220, .25f), 1.2f, -5, 2,
                        float.NaN, false, true);
                }

                if (Set > 1.6f)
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

            // Looking in lifts the foil off one cup to see how it wobbles.
            if (phase == Phase.Bake && p.x > OvenArt.WinX0 && p.x < OvenArt.WinX1 && p.y > OvenArt.WinY0 && p.y < OvenArt.WinY1)
            {
                peek = 1.4f;
                K.Play(Sfx.Tap);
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
                case Phase.Load when slide <= 0:
                    slide = .01f;
                    K.Play(Sfx.Tap);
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
            temp = Mathf.Clamp(temp + by, 100, 230);
            S.Oven = temp;
            K.Play(Sfx.Tick);
            Commit();
        }

        private void End()
        {
            S.Minutes = minutes;
            S.Set = Set;
            int t = Band(temp, 150, 150, 130, 170), done = Band(Set, .85f, 1.15f, .65f, 1.35f);
            int score = (t + done * 3) / 4;
            if (S.Water < .3f)
                score -= 10;
            string note = score >= 90 ? $"{temp}℃에서 {minutes:0}분, 가운데가 탱글하게 흔들려요 (중심 {Centre:0}℃)"
                : done < 100 ? (Set < .85f ? "덜 익어 가운데가 흘러요" : "너무 익혀 속에 구멍(스)이 생겼어요")
                : t < 100 ? (temp < 150 ? "온도가 낮아 오래 걸려요" : "온도가 높아 표면에 구멍이 생겨요")
                : "중탕 물이 적어 아래가 세게 익었어요";
            Grade(score, note);
        }

        public override (int, string) Timeout()
        {
            Commit();
            return (phase >= Phase.Bake ? 40 : 10, "150℃에 넣고, 가운데가 살짝 흔들리면 꺼내요");
        }

        public override void Skip()
        {
            S.Oven = 150;
            S.Minutes = 29;
            S.Set = 1;
        }

        public override string Measure() => $"오븐 {temp}℃ · {minutes:0}분 · 중심 {Centre:0}℃";

        public override void Gauges(List<Gauge> list)
        {
            switch (phase)
            {
                case Phase.Dial:
                    list.Add(Zone("오븐 온도", temp, 230, 145, 155, $"{temp}℃", "150℃"));
                    break;
                case Phase.Load:
                    list.Add(Plain("팬째 오븐에 넣기", slide, $"{temp}℃"));
                    break;
                default:
                    list.Add(Zone("익힘 · 가운데 흔들림", Set, 1.6f, .85f, 1.15f, $"{minutes:0}분 · 중심 {Centre:0}℃", "25~35분"));
                    break;
            }
        }

        public override Callout? Shout =>
            phase == Phase.Bake && Set > 1.15f ? new Callout("구멍이 생겨요!", "#ffb08a")
            : phase == Phase.Bake && Set >= .85f ? new Callout("살짝 흔들!", "#a8dcb0") : (Callout?)null;

        public override void Art(PixelCanvas a)
        {
            float heat = Mathf.Clamp01((temp - 90) / 160f);
            OvenArt.Back(a, heat, true, K.Time);
            if (phase >= Phase.Load && slide > 0 || phase > Phase.Load)
            {
                float sl = phase == Phase.Load ? 1 - slide : 0;
                float cx = OvenArt.Cx, by = OvenArt.RackY(false) + 6 + sl * 20;
                const float w = 168, sc = 1.3f;
                PuddingArt.BathBack(a, cx, by, w, sc);
                float jiggle = Mathf.Clamp01(1.3f - Set) * (peek > 0 ? 1 : 0);
                for (int i = 0; i < 3; i++)
                {
                    float x = cx - 52 + i * 52;
                    bool open = peek > 0 && i == 1;
                    PuddingArt.Cup(a, x, by - 2, S.CupCar[i], S.CarCook, S.Fill[i], Mathf.Clamp01(Set), open ? .35f : S.Foil[i], open ? jiggle : 0,
                        Set > 1.15f ? S.Pores : 0, K.Time, sc);
                }

                PuddingArt.BathFront(a, cx, by, w, S.Water, K.Time, sc);
            }

            OvenArt.Glow(a, phase == Phase.Bake ? heat : 0, K.Time);
            float open2 = phase == Phase.Load && slide > 0 ? (slide < .75f ? 1 : (1 - slide) / .25f) : phase == Phase.Out ? door : peek > 0 ? .4f : 0;
            OvenArt.Front(a, temp, temp > 100, K.Time, open2);
        }

        public override void ArtTop(PixelCanvas a)
        {
            if (!Done && phase == Phase.Dial)
                Arrow(a, OvenArt.Dial.x, OvenArt.Dial.y - 14);
        }
    }

    // ====================================================================== 6. 식혀서 냉장
    internal sealed class PuddingChillGame : PuddingGame
    {
        private enum Phase { Cool, In, Chill, Out }
        private static readonly float[] CupX = { 104, 160, 216 };
        private const float CupBy = 136;
        private Phase phase;
        private float cool, slide, hours, take;

        public PuddingChillGame(KitchenContext k, PuddingState s) : base(k, s)
        {
            S.Cool = 0;
            S.Hours = 0;
            for (int i = 0; i < 3; i++)
                S.Foil[i] = 0;   // the foil comes off as it comes out of the oven
        }

        private float Temp => Mathf.Lerp(80, 25, Mathf.Clamp01(cool / 1.2f));

        public override void Update(float dt, bool active)
        {
            if (phase == Phase.In)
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

            if (!active || Done)
                return;
            if (phase == Phase.Cool)
            {
                cool = Mathf.Min(1.6f, cool + dt * .12f);
                S.Cool = cool;
            }
            else
            {
                hours += dt * .7f;
                S.Hours = hours;
                if (hours > 11)
                    Submit();
            }

            Commit();
        }

        public override void Down(Vector2 p) => Submit();

        public override void Submit()
        {
            if (Done)
                return;
            if (phase == Phase.Cool)
            {
                phase = Phase.In;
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
            int c = Band(cool, .8f, 1.5f, .4f, 1.5f), h = Band(hours, 3, 8, 2, 12, 70, 45);
            int score = (c + h * 2) / 3;
            string note = score >= 90 ? $"한 김 식혀 {hours:0.#}시간 차갑게 굳혔어요"
                : h < 100 ? (hours < 3 ? "덜 굳어 뒤집으면 무너져요" : "너무 오래 두어 캐러멜이 다 스며들었어요")
                : "뜨거울 때 넣어 물방울이 맺혔어요";
            Grade(score, note);
        }

        public override (int, string) Timeout()
        {
            Commit();
            return (phase == Phase.Cool ? 10 : 40, "한 김 식혀 냉장고에서 3시간 넘게 굳혀요");
        }

        public override void Skip()
        {
            S.Cool = 1;
            S.Hours = 4;
        }

        public override string Measure() => phase == Phase.Cool ? $"식히기 {Temp:0}℃" : $"냉장 {hours:0.0}시간";

        public override void Gauges(List<Gauge> list)
        {
            if (phase == Phase.Cool)
                list.Add(Zone("한 김 식히기", cool, 1.6f, .8f, 1.5f, $"{Temp:0}℃", "미지근"));
            else if (phase == Phase.In)
                list.Add(Plain("냉장고에 넣기", slide, ""));
            else
                list.Add(Zone("냉장 굳히기", hours, 12, 3, 8, $"{hours:0.0}시간", "3시간 이상"));
        }

        public override Callout? Shout =>
            phase == Phase.Chill && hours >= 3 && hours < 4 ? new Callout("3시간!", "#a8dcb0")
            : phase == Phase.Cool && cool >= .8f && cool < 1 ? new Callout("식었어요", "#a8dcb0") : (Callout?)null;

        public override void Art(PixelCanvas a)
        {
            if (phase == Phase.Cool)
            {
                // On a towel on the counter, steam thinning as they cool.
                a.FillRect(64, CupBy - 6, 192, 16, KitchenArt.Out);
                for (int y = (int)CupBy - 5; y < CupBy + 9; y++)
                    a.FillRect(65, y, 190, 1, Sh(Ramp("#b8c8d8", "#d8e4ee", "#f2f6fa"), .7f - (y - CupBy) / 20f + ((y / 3) % 2 == 0 ? .1f : 0), 0, y));
                for (int i = 0; i < 3; i++)
                {
                    DrawCup(a, i, CupX[i], CupBy, Mathf.Clamp01(S.Set), 0, false);
                    Steam(a, CupX[i], CupBy - PuddingArt.CupH * 1.5f - 2, 2, Mathf.Clamp01(1 - cool));
                }

                return;
            }

            PulledPorkArt.Fridge(a, K.Time);
            float shelf = PulledPorkArt.FridgeShelf, rise = phase == Phase.In ? (1 - slide) * 30 : phase == Phase.Out ? take * 30 : 0;
            for (int i = 0; i < 3; i++)
            {
                float x = 92 + i * 46;
                DrawCup(a, i, x, shelf - rise, Mathf.Clamp01(S.Set), 0, false, 1.4f);
                // Condensation beads up if they went in hot.
                if (cool < .8f)
                    for (int k = 0; k < (.8f - cool) * 20; k++)
                        a.FillRect(Mathf.Round(x - 14 + Hash(i * 9 + k, 3) * 28), Mathf.Round(shelf - rise - 38 + Hash(i * 9 + k, 5) * 30), 1, 1, Color.white, .7f);
            }
        }
    }
}
