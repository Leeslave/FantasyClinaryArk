using System.Collections.Generic;
using UnityEngine;
using static FantasyClinaryArk.Px;

namespace FantasyClinaryArk
{
    /// <summary>
    /// One A03 강된장 as it is being made. The source gives the amounts (된장 3큰술, 고추장 0.5큰술, 다진 돼지고기
    /// 100g, 두부 1/2모, 양파 1/2개, 애호박 1/3개, 청양고추 1개, 다진마늘 1큰술, 물 200ml) and the order and heat
    /// (약불 1분, 중약불 자작, 2분 더). It leaves a few open, decided here: 참기름 '조금' = 1작은술, 대파 = 송송 썬
    /// 한 줌, 고기가 '익기 시작' = 겉의 분홍빛이 반쯤 가실 때, 볶기는 5~7번 뒤적이기. The 양파 · 애호박 · 대파 ·
    /// 청양고추 come ready cut, as the source has no cutting step.
    /// </summary>
    internal sealed class GdState
    {
        public StewLook L = Full();
        public int Heat = 2;
        public float Boil;
        public System.Action Changed;

        public static StewLook Full() => new StewLook
        {
            Oil = 1, Meat = 1, MeatCook = 1, Onion = 1, Zucchini = 1, VegCook = 1, Doenjang = 3, Gochujang = .5f, Fry = 1, Water = 200, Dissolve = 1,
            Garlic = 1, Tofu = 1, Crumble = 1, Reduce = 1, Pa = 1, Chili = 1, Thick = 1
        };

        public void Reset()
        {
            L = new StewLook();
            Heat = 3;
            Boil = 0;
            Changed?.Invoke();
        }

        /// <summary>The result card's one line: the few amounts that make this dish. It has to fit the card (the sim measures it).</summary>
        public string Summary() =>
            $"고기 {L.Meat * 100:0}g · 된장 {L.Doenjang:0.#}큰술 · 물 {L.Water:0}ml · 두부 {(L.Tofu > 0 ? "1/2모" : "0")}";
    }

    internal static class GangDoenjang
    {
        public static PotatoKitchen.CustomCourse Course(Recipe recipe)
        {
            var s = new GdState();
            var course = new PotatoKitchen.CustomCourse
            {
                Dish = "강된장",
                Stage = recipe.Id,
                FinishLabel = "완성된 강된장 보기",
                GoodLine = "되직하고 구수하다! 밥에 쓱쓱 비벼 먹기 딱 좋아. 청양고추가 살짝 칼칼하네.",
                BadLine = "음… 너무 묽거나 된장이 탔어. 불 세기와 시간을 다시 지켜 보자.",
            };
            s.Changed = () => course.Measure = s.Summary();
            course.Reset = s.Reset;
            course.DrawResult = (art, k) =>
            {
                GdGame.Pot(art, s.L, 78, 84, 48, 19, 28, .5f, k.Time);
                SpamMayoArt.Bowl(art, 152, 110, 26, 10, 16);
                SpamMayoArt.Rice(art, 152, 110, 26, 10, 1);
                k.Parts.Draw(art);
            };
            course.Steps = new[]
            {
                new PotatoKitchen.StepDef
                {
                    Name = "참기름에 고기 먼저 볶기", Time = 50, Stove = true, Demo = PotatoKitchen.Demo.Tap,
                    Make = k => new GdMeatGame(k, s),
                    Desc = "뚝배기에 참기름을 조금 두르고 다진 돼지고기 100g을 먼저 볶아요. '조금'은 1작은술로 정했어요. 고기가 익기 시작하면(분홍빛이 반쯤 가시면) 눌러서 다음으로 가요.",
                    Hint = "참기름 1작은술 → 고기 100g → 익기 시작할 때 누르기", Clue = "원문 1 · 냄비에 참기름을 조금 두르고 고기를 먼저 볶습니다"
                },
                new PotatoKitchen.StepDef
                {
                    Name = "양파 · 애호박 넣어 함께 볶기", Time = 40, Stove = true, Demo = PotatoKitchen.Demo.Tap,
                    Make = k => new GdVegGame(k, s),
                    Desc = "썰어 둔 양파 1/2개와 애호박 1/3개를 넣고 함께 볶아요. 한 번 누를 때마다 크게 한 번 뒤적여요. 양파가 투명해질 때까지 5~7번으로 정했어요.",
                    Hint = "양파 → 애호박 → 5~7번 뒤적이기", Clue = "원문 2 · 고기가 익기 시작하면 양파와 애호박을 넣어 함께 볶습니다"
                },
                new PotatoKitchen.StepDef
                {
                    Name = "된장 · 고추장 넣고 약불에서 1분", Time = 50, Stove = true, Demo = PotatoKitchen.Demo.Tap,
                    Make = k => new GdPasteGame(k, s),
                    Desc = "불을 약불로 줄이고 된장 3큰술, 고추장 0.5큰술을 넣어요. 1분 정도 볶아 향을 내요. 1초가 5초예요. 너무 오래 볶으면 된장이 타요.",
                    Hint = "불 2칸 줄이기 → 된장 3큰술 → 고추장 0.5큰술 → 1분에 누르기", Clue = "원문 3 · 된장과 고추장을 넣고 약불에서 1분 정도 볶아 향을 냅니다"
                },
                new PotatoKitchen.StepDef
                {
                    Name = "물 200ml 붓고 풀어 다진마늘", Time = 50, Stove = true, Demo = PotatoKitchen.Demo.Tap,
                    Make = k => new GdWaterGame(k, s),
                    Desc = "물 200ml를 부어요(한 번에 50ml). 된장 덩어리가 없도록 잘 풀어 준 뒤 다진마늘 1큰술을 넣어요.",
                    Hint = "물 4번 → 4~6번 저어 풀기 → 다진마늘 1큰술", Clue = "원문 4 · 물 200ml를 넣고 잘 풀어준 뒤 다진마늘을 넣습니다"
                },
                new PotatoKitchen.StepDef
                {
                    Name = "두부 으깨 넣고 중약불 자작하게", Time = 60, Stove = true, Demo = PotatoKitchen.Demo.Tap,
                    Make = k => new GdTofuGame(k, s),
                    Desc = "두부 1/2모를 손으로 잘게 으깨 넣어요. 불을 중약불로 한 칸 올리고, 국물이 자작해질 때까지 끓여요.",
                    Hint = "5~7번 으깨기 → 불 한 칸 올리기 → 자작할 때 누르기", Clue = "원문 5 · 두부를 잘게 으깨 넣고 중약불에서 자작해질 때까지 끓입니다"
                },
                new PotatoKitchen.StepDef
                {
                    Name = "대파 · 청양고추 넣고 2분 더", Time = 50, Stove = true, Demo = PotatoKitchen.Demo.Tap,
                    Make = k => new GdPaGame(k, s),
                    Desc = "송송 썬 대파 한 줌과 청양고추 1개를 넣고 2분 정도 더 끓여요. 대파 양은 원문에 없어 한 줌으로 정했어요. 1초가 10초예요.",
                    Hint = "대파 1줌 → 청양고추 1개 → 2분에 누르기", Clue = "원문 6 · 대파와 청양고추를 넣고 2분 정도 더 끓입니다"
                },
                new PotatoKitchen.StepDef
                {
                    Name = "되직하게 졸이기", Time = 40, Stove = true, Demo = PotatoKitchen.Demo.Hold,
                    Make = k => new GdThickenGame(k, s),
                    Desc = "밥이나 쌈채소에 곁들일 수 있을 만큼 되직하게 졸여요. 누르고 있는 동안 바닥까지 저으며 졸이고, 주걱 자국이 천천히 메워질 만큼 되직해지면 떼요.",
                    Hint = "누르고 저으며 졸이기 → 되직할 때 떼기", Clue = "원문 7 · 밥이나 쌈채소에 곁들일 수 있을 정도로 되직하게 졸이면 완성"
                }
            };
            course.Measure = s.Summary();
            return course;
        }
    }

    // ====================================================================== shared
    internal abstract class GdGame : LabGame
    {
        protected readonly GdState S;
        protected static readonly Vector2 PotC = new Vector2(150, 88), KnobAt = new Vector2(34, 150);
        protected const float Rx = 50, Ry = 20, Depth = 30;
        protected static readonly string[] HeatName = { "꺼짐", "약불", "중약불", "중불", "강불" };
        protected float stir;

        protected GdGame(KitchenContext k, GdState s) : base(k) => S = s;

        protected override void Commit() => S.Changed?.Invoke();

        /// <summary>The 뚝배기 with the stew in it, from anywhere (the result screen too).</summary>
        public static void Pot(PixelCanvas a, StewLook l, float cx, float cy, float rx, float ry, float depth, float boil, float time) =>
            GangDoenjangArt.Ttukbaegi(a, cx, cy, rx, ry, depth, c => GangDoenjangArt.Stew(c, cx, cy + 1.5f, rx - 7, ry - 5, l, boil, time));

        /// <summary>The burner, the 뚝배기 and the heat knob.</summary>
        protected void Stove(PixelCanvas a, float boil)
        {
            PuddingArt.Burner(a, PotC.x, PotC.y + Depth + 6, Rx - 8, Ry - 6, S.Heat > 0, K.Time);
            Pot(a, S.L, PotC.x, PotC.y, Rx, Ry, Depth, boil, K.Time);
            KimchiJeonArt.Knob(a, KnobAt.x, KnobAt.y, S.Heat);
        }

        /// <summary>The wooden spoon going round the pot while <paramref name="stir"/> moves on.</summary>
        protected static void Stirring(PixelCanvas a, float t)
        {
            float x = PotC.x + Mathf.Cos(t) * 22, y = PotC.y + 2 + Mathf.Sin(t) * 7;
            GangDoenjangArt.WoodSpoon(a, x, y, Mathf.Cos(t));
        }

        protected static void Stream(PixelCanvas a, float x, float y0, float y1, Color32 c, float w = 2)
        {
            for (float y = y0; y < y1; y++)
            {
                a.FillRect(Mathf.Round(x) - 1, y, w + 2, 1, KitchenArt.Out, .35f);
                a.FillRect(Mathf.Round(x), y, w, 1, c);
            }
        }

        protected static string HeatLabel(int level) => HeatName[Mathf.Clamp(level, 0, 4)];
    }

    // ====================================================================== 1. 참기름 · 고기
    internal sealed class GdMeatGame : GdGame
    {
        private enum Phase { Oil, Meat, Cook }
        private static readonly Vector2 OilAt = new Vector2(272, 64), PlateAt = new Vector2(268, 138);
        private Phase phase;
        private int oil, meat;
        private float cook, act, wait, drop;

        public GdMeatGame(KitchenContext k, GdState s) : base(k, s)
        {
            S.L = new StewLook();
            S.Heat = 3;
        }

        private float Count => phase == Phase.Oil ? oil : meat;

        public override void Update(float dt, bool active)
        {
            idle += dt;
            act = Mathf.Max(0, act - dt);
            wait = Mathf.Max(0, wait - dt);
            if (drop > 0)
            {
                drop = Mathf.Min(1, drop + dt * 2.4f);
                if (drop >= 1)
                {
                    drop = 0;
                    S.L.Meat = meat;
                    K.Play(Sfx.Sizzle);
                    Commit();
                }
            }

            if (Done || !active || wait > 0 || drop > 0)
                return;
            if (phase == Phase.Cook)
            {
                cook = Mathf.Min(1.4f, cook + dt * .09f);
                S.L.MeatCook = cook;
                stir += dt * 3;
                if (cook >= 1.4f)
                    Submit();
                return;
            }

            if (Settled(Count, .9f))
            {
                phase++;
                wait = .45f;
            }
        }

        public override void Down(Vector2 p) => Submit();

        public override void Submit()
        {
            if (Done || wait > 0 || drop > 0)
                return;
            idle = 0;
            act = .4f;
            switch (phase)
            {
                case Phase.Oil:
                    if (oil >= 4)
                        return;
                    oil++;
                    S.L.Oil = oil;
                    K.Play(Sfx.Drip);
                    break;
                case Phase.Meat:
                    if (meat >= 2)
                        return;
                    meat++;
                    drop = .01f;
                    K.Play(Sfx.Plop);
                    break;
                default:
                    End();
                    return;
            }

            Commit();
        }

        private void End()
        {
            int o = Band(oil, .9f, 1.1f, .9f, 2.1f, 70, 40), m = Band(meat, .9f, 1.1f, .9f, 2.1f, 60, 30), c = Band(cook, .35f, .6f, .2f, .85f, 65, 35);
            int score = (o + m + c * 2) / 4;
            string note = score >= 90 ? "참기름 1작은술에 고기 100g을 볶다가, 익기 시작할 때 다음으로 넘어갔어요"
                : o < 100 ? "참기름은 조금(1작은술)만" : m < 100 ? "고기는 100g이에요" : cook < .35f ? "고기가 아직 빨개요" : "고기를 너무 오래 볶아 퍽퍽해요";
            Grade(score, note);
        }

        public override (int, string) Timeout()
        {
            Commit();
            return ((int)phase * 20, "참기름 → 고기 → 익기 시작할 때 누르기");
        }

        public override void Skip()
        {
            S.L = new StewLook { Oil = 1, Meat = 1, MeatCook = .5f };
            S.Heat = 3;
        }

        public override string Measure() => phase == Phase.Cook ? $"고기 익힘 {cook * 100:0}%" : $"참기름 {oil}작은술 · 고기 {meat * 100}g";

        public override void Gauges(List<Gauge> list)
        {
            switch (phase)
            {
                case Phase.Oil:
                    list.Add(Zone("참기름 조금", oil, 4, .9f, 1.1f, $"{oil}작은술", "1작은술"));
                    break;
                case Phase.Meat:
                    list.Add(Zone("다진 돼지고기", meat, 3, .9f, 1.1f, $"{meat * 100}g", "100g"));
                    break;
                default:
                    list.Add(Zone("고기 볶기", cook, 1.4f, .35f, .6f, cook > .85f ? "퍽퍽해요" : cook > .6f ? "다 익었어요" : cook >= .35f ? "익기 시작!" : "빨개요", "익기 시작"));
                    break;
            }
        }

        public override Callout? Shout => phase == Phase.Cook && cook >= .35f && cook <= .6f ? new Callout("채소 넣을 때!", "#a8dcb0") : (Callout?)null;

        public override void Art(PixelCanvas a)
        {
            Stove(a, 0);
            if (phase == Phase.Cook)
                EggplantArt.Fizz(a, PotC.x, PotC.y + 3, 36, 10, .6f, K.Time, 4);
            a.Blit(GangDoenjangArt.SesameOil, OilAt.x - 7, OilAt.y - 19);
            GangDoenjangArt.MeatPlate(a, PlateAt.x, PlateAt.y, meat >= 1 && drop <= 0 ? 0 : 1);
        }

        public override void ArtTop(PixelCanvas a)
        {
            if (Done)
                return;
            if (drop > 0)
            {
                Vector2 p = Vector2.Lerp(PlateAt, PotC, drop) + new Vector2(0, -Mathf.Sin(drop * Mathf.PI) * 26);
                for (int i = 0; i < 18; i++)
                    GangDoenjangArt.Meat(a, p + new Vector2((Hash(i, 3) - .5f) * 16, (Hash(5, i) - .5f) * 6), GangDoenjangArt.MeatRaw, 0, i);
                return;
            }

            if (phase == Phase.Cook)
            {
                Stirring(a, stir);
                return;
            }

            if (wait > 0)
                return;
            if (phase == Phase.Oil && act > 0)
            {
                a.BlitRotated(GangDoenjangArt.SesameOil, PotC.x + 16, PotC.y - 40, -2.1f, -2, -2);
                Stream(a, PotC.x + 4, PotC.y - 32, PotC.y + 2, GangDoenjangArt.OilC, 1);
                return;
            }

            Arrow(a, phase == Phase.Oil ? OilAt.x : PlateAt.x, (phase == Phase.Oil ? OilAt.y - 24 : PlateAt.y - 16));
        }
    }

    // ====================================================================== 2. 양파 · 애호박
    internal sealed class GdVegGame : GdGame
    {
        private static readonly Vector2 OnionAt = new Vector2(272, 66), ZucAt = new Vector2(272, 136);
        private bool stirPhase;
        private int added, stirs;
        private float act, wait, fly;

        public GdVegGame(KitchenContext k, GdState s) : base(k, s)
        {
            S.L.Onion = S.L.Zucchini = S.L.VegCook = 0;
        }

        public override void Update(float dt, bool active)
        {
            idle += dt;
            act = Mathf.Max(0, act - dt);
            wait = Mathf.Max(0, wait - dt);
            if (act > 0)
                stir += dt * 9;
            if (fly > 0)
            {
                fly = Mathf.Min(1, fly + dt * 2.6f);
                if (fly >= 1)
                {
                    fly = 0;
                    if (added == 1)
                        S.L.Onion = 1;
                    else
                        S.L.Zucchini = 1;
                    K.Play(Sfx.Sizzle);
                    Commit();
                }
            }

            if (Done || !active || wait > 0 || fly > 0)
                return;
            if (!stirPhase && Settled(added, 1.9f))
            {
                stirPhase = true;
                wait = .45f;
            }
            else if (stirPhase && Settled(stirs, 5))
                End();
        }

        public override void Down(Vector2 p) => Submit();

        public override void Submit()
        {
            if (Done || wait > 0 || fly > 0)
                return;
            idle = 0;
            act = .4f;
            if (!stirPhase)
            {
                if (added >= 3)
                    return;
                added++;
                if (added <= 2)
                    fly = .01f;
                K.Play(Sfx.Plop);
            }
            else
            {
                stirs++;
                S.L.VegCook = Mathf.Min(1.4f, stirs / 6f);
                S.L.MeatCook = Mathf.Min(1.2f, S.L.MeatCook + .06f);
                K.Play(Sfx.Stir);
            }

            Commit();
        }

        private void End()
        {
            int ad = Band(added, 1.9f, 2.1f, .9f, 3.1f, 60, 30), st = Band(stirs, 5, 7, 3, 10, 70, 40);
            int score = (ad + st * 2) / 3;
            string note = score >= 90 ? $"양파와 애호박을 넣고 {stirs}번 뒤적여 양파가 투명해졌어요"
                : ad < 100 ? "양파와 애호박 두 가지를 넣어요" : stirs < 5 ? "아직 덜 볶였어요" : "너무 오래 볶아 애호박이 물러졌어요";
            Grade(score, note);
        }

        public override (int, string) Timeout()
        {
            Commit();
            return (stirPhase ? 40 : 10, "양파 → 애호박 → 5~7번 뒤적이기");
        }

        public override void Skip()
        {
            S.L.Onion = S.L.Zucchini = 1;
            S.L.VegCook = 1;
        }

        public override string Measure() => stirPhase ? $"{stirs}번 뒤적임" : added == 0 ? "양파 대기" : added == 1 ? "양파 넣음" : "양파 · 애호박 넣음";

        public override void Gauges(List<Gauge> list)
        {
            if (!stirPhase)
                list.Add(Zone("양파 · 애호박 넣기", added, 4, 1.9f, 2.1f, added == 0 ? "-" : added == 1 ? "양파" : added == 2 ? "양파 · 애호박" : "너무 많아요", "두 가지"));
            else
                list.Add(Zone("함께 볶기", stirs, 10, 5, 7, $"{stirs}번", "5~7번"));
        }

        public override void Art(PixelCanvas a)
        {
            Stove(a, 0);
            EggplantArt.Fizz(a, PotC.x, PotC.y + 3, 36, 10, .5f, K.Time, 5);
            SteelBowl(a, OnionAt.x, OnionAt.y, 24, 10, 9, added >= 1 ? null : (System.Action<PixelCanvas>)(c => GangDoenjangArt.DicePile(c, OnionAt.x, OnionAt.y, 14, 5, 0, 26)));
            SteelBowl(a, ZucAt.x, ZucAt.y, 24, 10, 9, added >= 2 ? null : (System.Action<PixelCanvas>)(c => GangDoenjangArt.DicePile(c, ZucAt.x, ZucAt.y, 14, 5, 1, 24)));
        }

        public override void ArtTop(PixelCanvas a)
        {
            if (Done)
                return;
            if (fly > 0)
            {
                Vector2 from = added == 1 ? OnionAt : ZucAt;
                Vector2 p = Vector2.Lerp(from, PotC, fly) + new Vector2(0, -Mathf.Sin(fly * Mathf.PI) * 24);
                GangDoenjangArt.DicePile(a, p.x, p.y, 12, 4, added == 1 ? 0 : 1, 18);
                return;
            }

            if (stirPhase)
            {
                Stirring(a, stir);
                if (act <= 0 && wait <= 0 && stirs == 0)
                    Arrow(a, PotC.x, PotC.y - 30);
                return;
            }

            if (wait <= 0 && added < 2)
                Arrow(a, added == 0 ? OnionAt.x : ZucAt.x, (added == 0 ? OnionAt.y : ZucAt.y) - 14);
        }
    }

    // ====================================================================== 3. 약불 · 된장 · 고추장 · 1분
    internal sealed class GdPasteGame : GdGame
    {
        private enum Phase { Knob, Doenjang, Gochujang, Fry }
        private static readonly Vector2 DoenAt = new Vector2(272, 66), GochuAt = new Vector2(272, 132);
        private Phase phase;
        private int clicks, doen, gochu;
        private float seconds, act, wait, scent;

        public GdPasteGame(KitchenContext k, GdState s) : base(k, s)
        {
            S.Heat = 3;
            S.L.Doenjang = S.L.Gochujang = S.L.Fry = 0;
        }

        private float Count => phase switch { Phase.Knob => clicks, Phase.Doenjang => doen, _ => gochu * .5f };
        private float Lo => phase switch { Phase.Knob => 1.9f, Phase.Doenjang => 2.9f, _ => .45f };

        public override void Update(float dt, bool active)
        {
            idle += dt;
            act = Mathf.Max(0, act - dt);
            wait = Mathf.Max(0, wait - dt);
            if (Done || !active || wait > 0)
                return;
            if (phase == Phase.Fry)
            {
                seconds = Mathf.Min(120, seconds + dt * 5);
                S.L.Fry = seconds / 60f;
                stir += dt * 3;
                scent += dt;
                if (seconds >= 120)
                    Submit();
                Commit();
                return;
            }

            if (Settled(Count, Lo))
            {
                phase++;
                wait = .45f;
            }
        }

        public override void Down(Vector2 p) => Submit();

        public override void Submit()
        {
            if (Done || wait > 0)
                return;
            idle = 0;
            act = .4f;
            switch (phase)
            {
                case Phase.Knob:
                    if (S.Heat <= 0)
                        return;
                    clicks++;
                    S.Heat--;
                    K.Play(Sfx.Tick);
                    break;
                case Phase.Doenjang:
                    if (doen >= 6)
                        return;
                    doen++;
                    S.L.Doenjang = doen;
                    K.Play(Sfx.Plop);
                    break;
                case Phase.Gochujang:
                    if (gochu >= 3)
                        return;
                    gochu++;
                    S.L.Gochujang = gochu * .5f;
                    K.Play(Sfx.Plop);
                    break;
                default:
                    End();
                    return;
            }

            Commit();
        }

        private void End()
        {
            int h = S.Heat == 1 ? 100 : S.Heat == 2 ? 60 : 30;
            int d = Band(doen, 2.9f, 3.1f, 1.9f, 4.1f, 65, 35), g = Band(gochu * .5f, .45f, .55f, .45f, 1.05f, 65, 35), f = Band(seconds, 50, 70, 35, 90, 65, 30);
            int score = (h + d + g + f * 2) / 5;
            string note = score >= 90 ? $"약불에서 된장 3큰술, 고추장 0.5큰술을 {seconds:0}초 볶아 구수한 향이 났어요"
                : h < 100 ? "된장은 약불에서 볶아요" : d < 100 ? "된장은 3큰술이에요" : g < 100 ? "고추장은 0.5큰술이에요"
                : seconds < 50 ? "덜 볶아 날된장 냄새가 나요" : "너무 오래 볶아 된장이 탔어요";
            Grade(score, note);
        }

        public override (int, string) Timeout()
        {
            Commit();
            return ((int)phase * 15, "약불 → 된장 3 → 고추장 0.5 → 1분");
        }

        public override void Skip()
        {
            S.Heat = 1;
            S.L.Doenjang = 3;
            S.L.Gochujang = .5f;
            S.L.Fry = 1;
        }

        public override string Measure() => $"{HeatLabel(S.Heat)} · 된장 {doen}큰술 · 고추장 {gochu * .5f:0.#}큰술 · {seconds:0}초";

        public override void Gauges(List<Gauge> list)
        {
            switch (phase)
            {
                case Phase.Knob:
                    list.Add(Zone("약불로 줄이기", clicks, 3, 1.9f, 2.1f, HeatLabel(S.Heat), "약불"));
                    break;
                case Phase.Doenjang:
                    list.Add(Zone("된장", doen, 6, 2.9f, 3.1f, $"{doen}큰술", "3큰술"));
                    break;
                case Phase.Gochujang:
                    list.Add(Zone("고추장", gochu * .5f, 1.5f, .45f, .55f, $"{gochu * .5f:0.#}큰술", "0.5큰술"));
                    break;
                default:
                    list.Add(Zone("약불에서 볶아 향 내기", seconds, 120, 50, 70, $"{seconds:0}초", "1분 정도"));
                    break;
            }
        }

        public override Callout? Shout =>
            phase == Phase.Fry && seconds >= 50 && seconds <= 70 ? new Callout("구수한 향!", "#a8dcb0") : phase == Phase.Fry && seconds > 80 ? new Callout("타요!", "#ff9a7a") : (Callout?)null;

        public override void Art(PixelCanvas a)
        {
            Stove(a, 0);
            if (phase == Phase.Fry)
            {
                EggplantArt.Fizz(a, PotC.x, PotC.y + 3, 34, 10, .4f, K.Time, 6);
                // The roasted scent rising, going grey if it catches.
                JokbalTacoArt.Steam(a, PotC.x - 10, PotC.y - 16, 46, Mathf.Clamp01(seconds / 40f) * .7f, K.Time);
            }

            GangDoenjangArt.Tub(a, DoenAt.x, DoenAt.y, GangDoenjangArt.Paste, 1 - doen * .1f);
            GangDoenjangArt.Tub(a, GochuAt.x, GochuAt.y, GangDoenjangArt.Gochu, 1 - gochu * .1f);
        }

        public override void ArtTop(PixelCanvas a)
        {
            if (Done)
                return;
            if (phase == Phase.Fry)
            {
                Stirring(a, stir);
                return;
            }

            if (wait > 0)
                return;
            float t = act > 0 ? 1 - act / .4f : 0;
            switch (phase)
            {
                case Phase.Knob:
                    if (act > 0)
                        a.Blit(HandDown, KnobAt.x - 10, KnobAt.y - 30 + t * 4);
                    else
                        Arrow(a, KnobAt.x, KnobAt.y - 18);
                    break;
                case Phase.Doenjang:
                case Phase.Gochujang:
                {
                    Vector2 from = phase == Phase.Doenjang ? DoenAt : GochuAt;
                    Color32 col = phase == Phase.Doenjang ? GangDoenjangArt.Paste : GangDoenjangArt.Gochu;
                    if (act > 0)
                    {
                        Vector2 p = Vector2.Lerp(from + new Vector2(-6, -6), PotC + new Vector2(-6, -12), t) + new Vector2(0, -Mathf.Sin(t * Mathf.PI) * 18);
                        DongpoArt.Spoon(a, p.x, p.y, col, t > .8f ? 1 : 0);
                    }
                    else
                        Arrow(a, from.x, from.y - 14);
                    break;
                }
            }
        }
    }

    // ====================================================================== 4. 물 200ml · 풀기 · 다진마늘
    internal sealed class GdWaterGame : GdGame
    {
        private enum Phase { Water, Dissolve, Garlic }
        private static readonly Vector2 JugAt = new Vector2(272, 66), GarlicAt = new Vector2(272, 138);
        private Phase phase;
        private int cups, stirs, garlic;
        private float act, wait;

        public GdWaterGame(KitchenContext k, GdState s) : base(k, s)
        {
            S.L.Water = S.L.Dissolve = S.L.Garlic = 0;
        }

        private float Count => phase switch { Phase.Water => cups * 50, Phase.Dissolve => stirs, _ => garlic };
        private float Lo => phase switch { Phase.Water => 195, Phase.Dissolve => 4, _ => .9f };

        public override void Update(float dt, bool active)
        {
            idle += dt;
            act = Mathf.Max(0, act - dt);
            wait = Mathf.Max(0, wait - dt);
            if (act > 0 && phase == Phase.Dissolve)
                stir += dt * 9;
            if (Done || !active || wait > 0)
                return;
            if (Settled(Count, Lo))
            {
                if (phase == Phase.Garlic)
                    End();
                else
                {
                    phase++;
                    wait = .45f;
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
            switch (phase)
            {
                case Phase.Water:
                    if (cups >= 6)
                        return;
                    cups++;
                    S.L.Water = cups * 50;
                    K.Play(Sfx.Pour);
                    break;
                case Phase.Dissolve:
                    stirs++;
                    S.L.Dissolve = Mathf.Min(1, stirs / 4f);
                    K.Play(Sfx.Stir);
                    break;
                default:
                    if (garlic >= 3)
                        return;
                    garlic++;
                    S.L.Garlic = garlic;
                    K.Play(Sfx.Plop);
                    break;
            }

            Commit();
        }

        private void End()
        {
            int w = Band(cups * 50, 195, 205, 145, 255, 65, 35), d = Band(stirs, 4, 6, 2, 9, 65, 35), g = Band(garlic, .9f, 1.1f, .9f, 2.1f, 70, 40);
            int score = (w * 2 + d + g) / 4;
            string note = score >= 90 ? "물 200ml에 된장을 덩어리 없이 풀고 다진마늘 1큰술을 넣었어요"
                : w < 100 ? "물은 200ml예요" : d < 100 ? stirs < 4 ? "된장 덩어리가 남았어요" : "너무 오래 저었어요" : "다진마늘은 1큰술이에요";
            Grade(score, note);
        }

        public override (int, string) Timeout()
        {
            Commit();
            return ((int)phase * 20, "물 200ml → 풀기 → 다진마늘");
        }

        public override void Skip()
        {
            S.L.Water = 200;
            S.L.Dissolve = 1;
            S.L.Garlic = 1;
        }

        public override string Measure() => $"물 {cups * 50}ml · {stirs}번 풀기 · 마늘 {garlic}큰술";

        public override void Gauges(List<Gauge> list)
        {
            switch (phase)
            {
                case Phase.Water:
                    list.Add(Zone("물", cups * 50, 300, 195, 205, $"{cups * 50}ml", "200ml"));
                    break;
                case Phase.Dissolve:
                    list.Add(Zone("잘 풀어 주기", stirs, 10, 4, 6, stirs >= 4 ? "덩어리 없음" : $"{stirs}번", "4~6번"));
                    break;
                default:
                    list.Add(Zone("다진마늘", garlic, 3, .9f, 1.1f, $"{garlic}큰술", "1큰술"));
                    break;
            }
        }

        public override void Art(PixelCanvas a)
        {
            Stove(a, cups > 0 ? .25f : 0);
            a.Blit(PuddingArt.Jug(1 - Mathf.Min(1, cups / 4f) * .85f, OchazukeArt.Water), JugAt.x - 17, JugAt.y - 20);
            GangDoenjangArt.GarlicDish(a, GarlicAt.x, GarlicAt.y, garlic > 0 ? 0 : 1);
        }

        public override void ArtTop(PixelCanvas a)
        {
            if (Done)
                return;
            if (phase == Phase.Dissolve)
            {
                Stirring(a, stir);
                if (act <= 0 && wait <= 0 && stirs == 0)
                    Arrow(a, PotC.x, PotC.y - 30);
                return;
            }

            if (wait > 0)
                return;
            float t = act > 0 ? 1 - act / .4f : 0;
            if (phase == Phase.Water)
            {
                if (act > 0)
                {
                    a.BlitRotated(PuddingArt.Jug(.6f, OchazukeArt.Water), PotC.x + 8, PotC.y - 42, -.9f, -2, -2);
                    Stream(a, PotC.x + 4, PotC.y - 36, PotC.y, OchazukeArt.Water, 3);
                }
                else
                    Arrow(a, JugAt.x, JugAt.y - 26);
                return;
            }

            if (act > 0)
            {
                Vector2 p = Vector2.Lerp(GarlicAt + new Vector2(-6, -6), PotC + new Vector2(-6, -12), t) + new Vector2(0, -Mathf.Sin(t * Mathf.PI) * 18);
                DongpoArt.Spoon(a, p.x, p.y, GangDoenjangArt.GarlicC, t > .8f ? 1 : 0);
            }
            else
                Arrow(a, GarlicAt.x, GarlicAt.y - 14);
        }
    }

    // ====================================================================== 5. 두부 · 중약불 · 자작
    internal sealed class GdTofuGame : GdGame
    {
        private enum Phase { Crush, Knob, Simmer }
        private static readonly Vector2 TofuAt = new Vector2(266, 132);
        private Phase phase;
        private int crushes, clicks;
        private float reduce, act, wait, slide;

        public GdTofuGame(KitchenContext k, GdState s) : base(k, s)
        {
            S.Heat = 1;
            S.L.Tofu = S.L.Crumble = S.L.Reduce = 0;
        }

        public override void Update(float dt, bool active)
        {
            idle += dt;
            act = Mathf.Max(0, act - dt);
            wait = Mathf.Max(0, wait - dt);
            if (slide > 0)
            {
                slide = Mathf.Min(1, slide + dt * 2.2f);
                if (slide >= 1)
                {
                    slide = 0;
                    S.L.Tofu = 1;
                    phase = Phase.Knob;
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
                case Phase.Crush:
                    if (Settled(crushes, 5))
                        slide = .01f;
                    break;
                case Phase.Knob:
                    if (Settled(clicks, .9f))
                    {
                        phase = Phase.Simmer;
                        wait = .45f;
                    }

                    break;
                default:
                    reduce = Mathf.Min(1.5f, reduce + dt * (S.Heat >= 2 ? .085f : .045f));
                    S.L.Reduce = reduce;
                    S.Boil = Mathf.Clamp01(.4f + S.Heat * .2f);
                    if (reduce >= 1.5f)
                        Submit();
                    Commit();
                    break;
            }
        }

        public override void Down(Vector2 p) => Submit();

        public override void Submit()
        {
            if (Done || wait > 0 || slide > 0)
                return;
            idle = 0;
            act = .4f;
            switch (phase)
            {
                case Phase.Crush:
                    crushes++;
                    S.L.Crumble = Mathf.Min(1, crushes / 6f);
                    K.Play(Sfx.Stamp);
                    for (int i = 0; i < 6; i++)
                        K.Parts.Emit(TofuAt.x + (R - .5f) * 30, TofuAt.y - 8, (R - .5f) * 50, -30 - R * 30, GangDoenjangArt.TofuC, .5f, 260, 1, TofuAt.y + R * 4, true);
                    break;
                case Phase.Knob:
                    if (S.Heat >= 4)
                        return;
                    clicks++;
                    S.Heat++;
                    K.Play(Sfx.Tick);
                    break;
                default:
                    End();
                    return;
            }

            Commit();
        }

        private void End()
        {
            int c = Band(crushes, 5, 7, 3, 10, 65, 35), h = S.Heat == 2 ? 100 : S.Heat == 3 ? 65 : 35, r = Band(reduce, .85f, 1.05f, .65f, 1.25f, 65, 35);
            int score = (c + h + r * 2) / 4;
            string note = score >= 90 ? "두부를 잘게 으깨 넣고 중약불에서 자작하게 끓였어요"
                : c < 100 ? crushes < 5 ? "두부가 덩어리져 있어요. 잘게 으깨요" : "두부를 너무 짓이겼어요"
                : h < 100 ? "중약불로 끓여요" : reduce < .85f ? "아직 국물이 많아요" : "너무 졸아 바닥이 눌었어요";
            Grade(score, note);
        }

        public override (int, string) Timeout()
        {
            S.L.Tofu = 1;
            Commit();
            return ((int)phase * 20, "으깨기 → 불 한 칸 → 자작할 때 누르기");
        }

        public override void Skip()
        {
            S.Heat = 2;
            S.L.Tofu = 1;
            S.L.Crumble = 1;
            S.L.Reduce = 1;
        }

        public override string Measure() => $"{crushes}번 으깸 · {HeatLabel(S.Heat)}";

        public override void Gauges(List<Gauge> list)
        {
            switch (phase)
            {
                case Phase.Crush:
                    list.Add(Zone("두부 잘게 으깨기", crushes, 10, 5, 7, crushes >= 5 ? "잘게!" : $"{crushes}번", "5~7번"));
                    break;
                case Phase.Knob:
                    list.Add(Zone("중약불로 올리기", clicks, 3, .9f, 1.1f, HeatLabel(S.Heat), "중약불"));
                    break;
                default:
                    list.Add(Zone("자작해질 때까지", reduce, 1.5f, .85f, 1.05f, reduce > 1.05f ? "바닥이 눌어요" : reduce >= .85f ? "자작!" : "국물이 많아요", "자작"));
                    break;
            }
        }

        public override Callout? Shout => phase == Phase.Simmer && reduce >= .85f && reduce <= 1.05f ? new Callout("자작해요!", "#a8dcb0") : (Callout?)null;

        public override void Art(PixelCanvas a)
        {
            Stove(a, phase == Phase.Simmer ? .4f + S.Heat * .2f : .3f);
            if (phase == Phase.Simmer)
                JokbalTacoArt.Steam(a, PotC.x - 10, PotC.y - 16, 46, .6f, K.Time);
            GangDoenjangArt.TofuPlate(a, TofuAt.x, TofuAt.y, crushes / 6f, S.L.Tofu > 0 || slide > 0);
        }

        public override void ArtTop(PixelCanvas a)
        {
            if (Done)
                return;
            if (slide > 0)
            {
                Vector2 c = Vector2.Lerp(TofuAt, PotC, slide) + new Vector2(0, -Mathf.Sin(slide * Mathf.PI) * 26);
                for (int i = 0; i < 40; i++)
                    GangDoenjangArt.TofuBit(a, c + new Vector2((Hash(i, 3) - .5f) * 22, (Hash(5, i) - .5f) * 8), 1, GangDoenjangArt.TofuC, i);
                return;
            }

            if (wait > 0 || phase == Phase.Simmer)
                return;
            float t = act > 0 ? 1 - act / .4f : 0;
            if (phase == Phase.Crush)
            {
                if (act > 0)
                    a.BlitScaled(HandDown, TofuAt.x - 12 + (crushes % 3 - 1) * 8, TofuAt.y - 34 + t * 10, 24, 26);
                else
                    Arrow(a, TofuAt.x, TofuAt.y - 24);
            }
            else if (act > 0)
                a.Blit(HandDown, KnobAt.x - 10, KnobAt.y - 30 + t * 4);
            else
                Arrow(a, KnobAt.x, KnobAt.y - 18);
        }
    }

    // ====================================================================== 6. 대파 · 청양고추 · 2분
    internal sealed class GdPaGame : GdGame
    {
        private enum Phase { Pa, Chili, Boil }
        private static readonly Vector2 DishAt = new Vector2(268, 132);
        private Phase phase;
        private int pa, chili;
        private float seconds, act, wait;

        public GdPaGame(KitchenContext k, GdState s) : base(k, s)
        {
            S.Heat = 2;
            S.L.Pa = S.L.Chili = 0;
        }

        public override void Update(float dt, bool active)
        {
            idle += dt;
            act = Mathf.Max(0, act - dt);
            wait = Mathf.Max(0, wait - dt);
            if (Done || !active || wait > 0)
                return;
            if (phase == Phase.Boil)
            {
                seconds = Mathf.Min(200, seconds + dt * 10);
                S.L.Reduce = 1 + seconds / 600f;
                if (seconds >= 200)
                    Submit();
                Commit();
                return;
            }

            if (Settled(phase == Phase.Pa ? pa : chili, .9f))
            {
                phase++;
                wait = .45f;
            }
        }

        public override void Down(Vector2 p) => Submit();

        public override void Submit()
        {
            if (Done || wait > 0)
                return;
            idle = 0;
            act = .4f;
            switch (phase)
            {
                case Phase.Pa:
                    if (pa >= 3)
                        return;
                    pa++;
                    S.L.Pa = pa;
                    K.Play(Sfx.Salt);
                    Toss(DishAt + new Vector2(-8, -8), PotC + new Vector2(-6, 0), OchazukeArt.ScallionC, 10, 40);
                    break;
                case Phase.Chili:
                    if (chili >= 3)
                        return;
                    chili++;
                    S.L.Chili = chili;
                    K.Play(Sfx.Salt);
                    Toss(DishAt + new Vector2(10, -8), PotC + new Vector2(8, 0), Hex("#2e6a1e"), 6, 30);
                    break;
                default:
                    End();
                    return;
            }

            Commit();
        }

        private void End()
        {
            int p = Band(pa, .9f, 1.1f, .9f, 2.1f, 70, 40), c = Band(chili, .9f, 1.1f, .9f, 2.1f, 60, 30), b = Band(seconds, 110, 130, 80, 160, 65, 35);
            int score = (p + c + b * 2) / 4;
            string note = score >= 90 ? $"대파 한 줌과 청양고추 1개를 넣고 {seconds / 60:0.#}분 더 끓였어요"
                : p < 100 ? "대파는 한 줌이에요" : c < 100 ? "청양고추는 1개예요" : seconds < 110 ? "조금 더 끓여요" : "너무 오래 끓여 파가 물렀어요";
            Grade(score, note);
        }

        public override (int, string) Timeout()
        {
            Commit();
            return ((int)phase * 20, "대파 → 청양고추 → 2분");
        }

        public override void Skip()
        {
            S.L.Pa = S.L.Chili = 1;
        }

        public override string Measure() => $"대파 {pa}줌 · 청양 {chili}개 · {seconds:0}초";

        public override void Gauges(List<Gauge> list)
        {
            switch (phase)
            {
                case Phase.Pa:
                    list.Add(Zone("대파", pa, 3, .9f, 1.1f, $"{pa}줌", "한 줌"));
                    break;
                case Phase.Chili:
                    list.Add(Zone("청양고추", chili, 3, .9f, 1.1f, $"{chili}개", "1개"));
                    break;
                default:
                    list.Add(Zone("2분 더 끓이기", seconds, 200, 110, 130, $"{seconds / 60:0.0}분", "2분"));
                    break;
            }
        }

        public override Callout? Shout => phase == Phase.Boil && seconds >= 110 && seconds <= 130 ? new Callout("2분!", "#a8dcb0") : (Callout?)null;

        public override void Art(PixelCanvas a)
        {
            Stove(a, .7f);
            JokbalTacoArt.Steam(a, PotC.x - 10, PotC.y - 16, 46, .7f, K.Time);
            GangDoenjangArt.PaDish(a, DishAt.x, DishAt.y, pa == 0, chili == 0);
        }

        public override void ArtTop(PixelCanvas a)
        {
            if (Done || wait > 0 || phase == Phase.Boil)
                return;
            float t = act > 0 ? 1 - act / .4f : 0;
            if (act > 0)
                a.Blit(HandDown, PotC.x - 10 + (phase == Phase.Chili ? 12 : -6), PotC.y - 48 + t * 6);
            else
                Arrow(a, DishAt.x + (phase == Phase.Pa ? -8 : 10), DishAt.y - 14);
        }
    }

    // ====================================================================== 7. 되직하게
    internal sealed class GdThickenGame : GdGame
    {
        private bool holding;
        private float thick, trail;

        public GdThickenGame(KitchenContext k, GdState s) : base(k, s)
        {
            S.Heat = 2;
            S.L.Thick = 0;
        }

        public override void Update(float dt, bool active)
        {
            trail = Mathf.Max(0, trail - dt * Mathf.Lerp(2.5f, .35f, Mathf.Clamp01(thick)));
            if (Done || !active)
                return;
            if (holding)
            {
                idle = 0;
                thick = Mathf.Min(1.6f, thick + dt * .1f);
                S.L.Thick = thick;
                stir += dt * 4;
                trail = 1;
                if (R < dt * 3)
                    K.Play(Sfx.Stir);
                Commit();
            }
            else
                idle += dt;

            if (!holding && Settled(thick, .85f))
                End();
        }

        public override void Down(Vector2 p)
        {
            if (!Done)
                holding = true;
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
            S.Heat = 0;
            int score = Band(thick, .85f, 1.05f, .65f, 1.3f, 65, 35);
            Grade(score, score >= 90 ? "밥에 얹어 비벼 먹기 좋게 되직하게 졸였어요" : thick < .85f ? "아직 묽어요" : "너무 졸여 짜고 뻑뻑해요");
        }

        public override (int, string) Timeout()
        {
            Commit();
            return (thick >= .5f ? 40 : 10, "누르고 저으며 졸이다 되직할 때 떼요");
        }

        public override void Skip() => S.L.Thick = 1;

        public override string Measure() => $"농도 {thick * 100:0}%";

        public override void Gauges(List<Gauge> list) =>
            list.Add(Zone("되직하게 졸이기", thick, 1.6f, .85f, 1.05f, thick > 1.05f ? "뻑뻑해요" : thick >= .85f ? "되직!" : thick > .5f ? "걸쭉해져요" : "묽어요", "되직"));

        public override Callout? Shout => thick >= .85f && thick <= 1.05f ? new Callout("불 끄기!", "#a8dcb0") : (Callout?)null;

        public override void Art(PixelCanvas a)
        {
            Stove(a, .4f + Mathf.Clamp01(thick) * .4f);
            JokbalTacoArt.Steam(a, PotC.x - 10, PotC.y - 16, 46, .6f, K.Time);
            // The spoon's track across the stew closes slowly once it is thick.
            if (trail > 0)
            {
                float x0 = PotC.x - 28, x1 = PotC.x + 28;
                for (float x = x0; x <= x1; x++)
                {
                    float y = PotC.y + 2 + Mathf.Sin((x - x0) / (x1 - x0) * Mathf.PI) * -3;
                    a.FillRect(Mathf.Round(x), Mathf.Round(y), 1, 1, Hex("#2a1810"), trail * .55f);
                }
            }
        }

        public override void ArtTop(PixelCanvas a)
        {
            if (Done)
                return;
            if (holding)
                Stirring(a, stir);
            else
                Arrow(a, PotC.x, PotC.y - 30);
        }
    }
}
