using System;
using System.Collections.Generic;
using UnityEngine;
using static FantasyClinaryArk.Px;

namespace FantasyClinaryArk
{
    /// <summary>
    /// One A06 김치전 as it is being made. The source gives 김치 1컵, 부침가루 1컵, 물 3/4컵, 김치국물 3큰술, 설탕 0.5큰술
    /// and 중강불. It does not give the 대파, the oil ("넉넉하게") or the thickness ("얇게"), so those are decided values:
    /// 대파 한 줌, 식용유 3큰술, 4~6mm.
    /// </summary>
    internal sealed class JeonState
    {
        public float Fine = 1, Kimchi = 1;
        public float Flour = 1, Water = .75f, Juice = 3, Mix = 1;
        public float Scallion = 1, Sugar = .5f, Mix2 = 1;
        public bool Chili, KimchiIn = true;
        public float Oil = 3, Temp = 180;
        public int Heat = 3;
        public float Radius = 48, Side1 = .85f, Side2 = .85f, Crisp1, Crisp2;
        public bool Flipped, Plated;
        public Action Changed;

        public float Thickness => 14 * Sq(28 / Mathf.Max(28, Radius));

        public JeonLook Look(bool batterOnly = false) => new JeonLook
        {
            Kimchi = KimchiIn ? Kimchi : 0, Fine = Fine, Scallion = Scallion, Chili = Chili, Thin = Mathf.InverseLerp(28, 50, Radius)
        };

        public void Reset()
        {
            Fine = Kimchi = 0;
            Flour = Water = Juice = Mix = 0;
            Scallion = Sugar = Mix2 = 0;
            Chili = KimchiIn = false;
            Oil = Temp = 0;
            Heat = 0;
            Radius = 28;
            Side1 = Side2 = Crisp1 = Crisp2 = 0;
            Flipped = Plated = false;
            Changed?.Invoke();
        }

        /// <summary>The result card's one line: the few amounts that make this dish. It has to fit the card (the sim measures it).</summary>
        public string Summary() =>
            $"김치 {Kimchi:0.##}컵 · 부침가루 {Flour:0.##}컵 · 물 {Water:0.##}컵 · {Temp:0}℃ · {Thickness:0.0}mm";
    }

    /// <summary>
    /// A06 김치전 played the way the recipe is made: 김치 잘게 썰기 → 부침가루 · 물 · 김치국물 가볍게 섞기 → 김치 · 대파 ·
    /// 설탕 → 식용유 넉넉히, 중강불로 충분히 예열 → 얇게 펴서 가장자리가 바삭해질 때까지 → 뒤집어 반대쪽도 노릇하게 →
    /// 불을 조금 올려 앞뒤로 짧게.
    /// </summary>
    internal static class KimchiJeon
    {
        public static PotatoKitchen.CustomCourse Course(Recipe recipe)
        {
            var s = new JeonState();
            var course = new PotatoKitchen.CustomCourse
            {
                Dish = "김치전",
                Stage = recipe.Id,
                FinishLabel = "완성된 김치전 보기",
                GoodLine = "가장자리가 과자처럼 바삭하고 속은 쫄깃해. 김치가 새콤해.",
                BadLine = "음… 눅눅하고 두꺼워. 다음엔 얇게 펴서 더 바삭하게 굽자.",
            };
            s.Changed = () => course.Measure = s.Summary();
            course.Reset = s.Reset;
            course.DrawResult = (art, k) =>
            {
                JeonGame.ResultPlate(art, s, k.Time);
                k.Parts.Draw(art);
            };
            course.Steps = new[]
            {
                new PotatoKitchen.StepDef
                {
                    Name = "김치 잘게 썰어 1컵", Time = 34, Demo = PotatoKitchen.Demo.Tap,
                    Make = k => new ChopKimchiGame(k, s),
                    Desc = "잘 익은 김치를 칼로 잘게 썰어요. 너무 다지면 물이 흘러 곤죽이 돼요. 썬 김치를 계량컵에 1컵 담아요.",
                    Hint = "잘게 썰기 → 1컵 담기", Clue = "원문 1 · 김치를 가위나 칼로 잘게 썬다 · 재료 잘 익은 김치 1컵"
                },
                new PotatoKitchen.StepDef
                {
                    Name = "부침가루 · 물 · 김치국물 섞기", Time = 40, Demo = PotatoKitchen.Demo.Tap,
                    Make = k => new JeonBatterGame(k, s),
                    Desc = "볼에 부침가루 1컵, 물 3/4컵, 김치국물 3큰술을 넣고 가볍게 섞어요. 너무 오래 섞으면 반죽이 질겨져요.",
                    Hint = "부침가루 1컵 → 물 3/4컵 → 김치국물 3큰술 → 가볍게 섞기", Clue = "원문 2 · 부침가루, 물, 김치국물을 넣고 가볍게 섞는다"
                },
                new PotatoKitchen.StepDef
                {
                    Name = "김치 · 대파 · 설탕 넣기", Time = 36, Demo = PotatoKitchen.Demo.Tap,
                    Make = k => new JeonAddGame(k, s),
                    Desc = "썬 김치와 송송 썬 대파, 설탕 0.5큰술을 넣고 섞어요. 대파는 원문에 분량이 없어 한 줌으로 정했어요. 청양고추는 넣어도 되고 안 넣어도 돼요(선택).",
                    Hint = "김치 → 대파 한 줌 → 설탕 0.5큰술 → 청양고추(선택) → 섞기", Clue = "원문 3 · 김치와 대파, 설탕을 넣는다 · 재료 청양고추(선택)"
                },
                new PotatoKitchen.StepDef
                {
                    Name = "식용유 넉넉히, 중강불 예열", Time = 40, Stove = true, Demo = PotatoKitchen.Demo.Tap,
                    Make = k => new JeonPreheatGame(k, s),
                    Desc = "팬에 식용유를 넉넉하게 둘러요. 원문에 양이 없어 3큰술로 정했어요. 불을 중강불에 맞추고 기름이 충분히 달궈질 때까지 기다려요(170~190℃). 덜 달구면 반죽이 기름을 먹어요.",
                    Hint = "식용유 3큰술 → 불을 중강불로 → 170~190℃에서 다음", Clue = "원문 4 · 식용유를 넉넉하게, 중강불로 충분히 예열"
                },
                new PotatoKitchen.StepDef
                {
                    Name = "얇게 펴서 가장자리 바삭하게", Time = 44, Stove = true, Demo = PotatoKitchen.Demo.Tap,
                    Make = k => new JeonSpreadGame(k, s),
                    Desc = "반죽을 팬에 붓고 국자 등으로 얇게 펴요. 원문에 두께가 없어 4~6mm로 정했어요. 가장자리가 바삭해지고 윗면에 구멍이 송송 나면 다음으로 넘어가요.",
                    Hint = "반죽 붓기 → 4~6mm로 펴기 → 가장자리가 바삭하면 누르기", Clue = "원문 5 · 반죽을 얇게 펴 올리고 가장자리가 바삭해질 때까지"
                },
                new PotatoKitchen.StepDef
                {
                    Name = "뒤집어 반대쪽도 노릇하게", Time = 30, Stove = true, Demo = PotatoKitchen.Demo.Tap,
                    Make = k => new JeonFlipGame(k, s),
                    Desc = "뒤집개로 휙 뒤집고 반대쪽도 노릇하게 익혀요.",
                    Hint = "뒤집기 → 노릇하면 누르기", Clue = "원문 6 · 뒤집어 반대쪽도 노릇하게"
                },
                new PotatoKitchen.StepDef
                {
                    Name = "불 올려 앞뒤로 짧게 더 굽기", Time = 34, Stove = true, Demo = PotatoKitchen.Demo.Tap,
                    Make = k => new JeonCrispGame(k, s),
                    Desc = "마지막에 불을 조금 올려 앞뒤로 짧게 더 구우면 더 바삭해요. 한 면에 20~40초씩이에요. 게임에서는 1초가 4초예요.",
                    Hint = "불 올리기 → 20~40초 → 뒤집기 → 20~40초 → 담기", Clue = "원문 7 · 불을 조금 올려 앞뒤로 짧게 더 구우면 더욱 바삭"
                }
            };
            course.Measure = s.Summary();
            return course;
        }
    }

    // ====================================================================== shared
    internal abstract class JeonGame : LabGame
    {
        protected readonly JeonState S;
        protected static readonly Vector2 PanC = new Vector2(150, 100), Bowl = new Vector2(150, 93);
        protected const float PanRx = 90, PanRy = 56;
        protected static readonly Vector2 KnobAt = new Vector2(34, 150);

        protected JeonGame(KitchenContext k, JeonState s) : base(k) => S = s;

        protected override void Commit() => S.Changed?.Invoke();

        protected static string HeatName(int level) => level switch { 0 => "꺼짐", 1 => "약불", 2 => "중불", 3 => "중강불", _ => "강불" };

        protected void DrawPan(PixelCanvas a, int heat, float oilHeat)
        {
            PuddingArt.Burner(a, PanC.x, PanC.y + 4, PanRx - 10, PanRy - 8, heat > 0, K.Time);
            EggplantArt.Pan(a, PanC.x, PanC.y, PanRx, PanRy);
            EggplantArt.Oil(a, PanC.x, PanC.y, PanRx, PanRy, Mathf.Clamp01(S.Oil / 3f) * .85f, oilHeat, K.Time);
            KimchiJeonArt.Knob(a, KnobAt.x, KnobAt.y, heat);
        }

        /// <summary>The pancake as it sits in the pan; <paramref name="squash"/> and <paramref name="lift"/> animate a flip.</summary>
        protected void DrawJeon(PixelCanvas a, JeonLook look, float lift = 0, float squash = 1, float cx = 150, float cy = 100)
        {
            float rx = S.Radius, ry = S.Radius * .64f;
            if (lift > 2)
                a.Ellipse(cx, cy + 3, rx * (1 - lift / 200), ry * (1 - lift / 200), Rgba(0, 0, 0, .3f));
            KimchiJeonArt.Jeon(a, cx, cy - lift, rx, Mathf.Max(2, ry * squash), look, 7, K.Time);
        }

        /// <summary>Hot oil spits around the pancake.</summary>
        protected void Spit(float dt, float amount)
        {
            if (R < dt * 8 * amount)
                K.Parts.Emit(PanC.x + (R - .5f) * S.Radius * 2.2f, PanC.y + (R - .5f) * S.Radius, (R - .5f) * 50, -30 - R * 30, Hex("#ffe9a8"), .35f, 220);
        }

        public static void ResultPlate(PixelCanvas a, JeonState s, float time)
        {
            EggplantArt.Plate(a, 98, 104, 82, 52);
            if (s.Radius <= 28 && s.Side1 <= 0)
                return;
            JeonLook l = s.Look();
            l.Wet = 0;
            l.Brown = s.Side2 + s.Crisp2;
            l.Edge = Mathf.Clamp01(s.Side1 + s.Crisp1 + s.Crisp2);
            float scale = 66 / Mathf.Max(40, s.Radius);
            KimchiJeonArt.Jeon(a, 98, 100, s.Radius * scale, s.Radius * scale * .64f, l, 7, time);
            for (int i = 0; i < 3; i++)
            {
                float drift = (time * 4 + i * 5) % 6;
                for (int j = 0; j < 16; j++)
                {
                    float rise = j + drift;
                    float sx = 82 + i * 16 + Mathf.Sin(rise * .28f - time * 1.6f + i * 2.1f) * (1 + rise * .1f);
                    a.Blend(Mathf.RoundToInt(sx), Mathf.RoundToInt(66 - rise), new Color32(255, 250, 240, 255), .16f * Mathf.Clamp01(j / 3f) * (1 - rise / 22f));
                }
            }
        }
    }

    // ====================================================================== 1. 김치 썰기 · 1컵
    internal sealed class ChopKimchiGame : JeonGame
    {
        private enum Phase { Chop, Cup }
        private static readonly Vector2 Pile = new Vector2(124, 98), CupAt = new Vector2(250, 102);
        private static PixelSprite board;
        private Phase phase;
        private int chops, scoops;
        private float act, wait;

        public ChopKimchiGame(KitchenContext k, JeonState s) : base(k, s)
        {
            S.Fine = 0;
            S.Kimchi = 0;
        }

        private float Fine => chops * .12f;
        private float Cups => scoops * .25f;

        public override void Update(float dt, bool active)
        {
            idle += dt;
            act = Mathf.Max(0, act - dt);
            wait = Mathf.Max(0, wait - dt);
            if (!active || Done || wait > 0)
                return;
            if (phase == Phase.Chop && Settled(Fine, .9f))
            {
                phase = Phase.Cup;
                wait = .3f;
            }
            else if (phase == Phase.Cup && Settled(Cups, .9f))
                End();
        }

        public override void Down(Vector2 p) => Submit();

        public override void Submit()
        {
            if (Done || wait > 0)
                return;
            idle = 0;
            if (phase == Phase.Chop)
            {
                chops++;
                act = .14f;
                K.Play(Sfx.Stamp);
                K.Shake = .08f;
                for (int i = 0; i < 5; i++)
                    K.Parts.Emit(Pile.x + (R - .5f) * 60, Pile.y, (R - .5f) * 40, -20 - R * 20, Hex(R < .5f ? "#c23a22" : "#f1e4c4"), .4f, 160, 1, Pile.y + 22, true);
                if (Fine > 1.15f)
                    for (int i = 0; i < 4; i++)
                        K.Parts.Emit(Pile.x + (R - .5f) * 60, Pile.y + 10, (R - .5f) * 20, -5, Hex("#c8452c"), .6f, 60, 1, Pile.y + 26, true);
                S.Fine = Fine;
            }
            else
            {
                scoops++;
                act = .35f;
                K.Play(Sfx.Plop);
                S.Kimchi = Cups;
            }

            Commit();
        }

        private void End()
        {
            int f = Band(Fine, .9f, 1.2f, .6f, 1.45f), c = Band(Cups, .9f, 1.1f, .6f, 1.4f);
            int score = (f * 3 + c * 2) / 5;
            string note = score >= 90 ? "잘게 썬 김치 1컵, 반죽에 고루 퍼지겠어요"
                : f < 100 ? Fine < .9f ? "김치가 너무 커요. 전이 잘 안 붙어요" : "너무 다져서 물이 흘렀어요"
                : Cups < .9f ? "김치가 1컵보다 적어요" : "김치가 1컵보다 많아요";
            Grade(score, note);
        }

        public override (int, string) Timeout()
        {
            Commit();
            return (phase == Phase.Cup ? 40 : 10, "김치를 잘게 썰고 1컵 담아요");
        }

        public override void Skip()
        {
            S.Fine = 1;
            S.Kimchi = 1;
        }

        public override string Measure() => $"김치 {Cups:0.##}컵 · {(Fine > 1.2f ? "곤죽" : Fine >= .9f ? "잘게" : "큼직")}";

        public override void Gauges(List<Gauge> list)
        {
            if (phase == Phase.Chop)
                list.Add(Zone("김치 잘게 썰기", Fine, 1.6f, .9f, 1.2f, Fine > 1.2f ? "곤죽" : Fine >= .9f ? "잘게!" : "큼직", "잘게"));
            else
                list.Add(Zone("계량컵에 담기", Cups, 1.6f, .9f, 1.1f, $"{Cups:0.##}컵", "1컵"));
        }

        public override Callout? Shout => phase == Phase.Chop && Fine > 1.2f ? new Callout("물이 나와요!", "#ffb08a") : (Callout?)null;

        public override void Art(PixelCanvas a)
        {
            board ??= KitchenArt.CuttingBoard(236, 104);
            a.Blit(board, 42, 44);
            float left = 1 - Mathf.Clamp01(Cups / 1.3f) * .85f;
            if (left > .05f)
                KimchiJeonArt.Pile(a, Pile.x, Pile.y, 58 * Mathf.Sqrt(left), 26 * Mathf.Sqrt(left), Fine, 3);
            KimchiJeonArt.KimchiCup(a, CupAt.x, CupAt.y, Cups);
        }

        public override void ArtTop(PixelCanvas a)
        {
            if (Done)
                return;
            if (phase == Phase.Chop)
            {
                float x = Pile.x - 40 + (chops * 17) % 80;
                Knife(a, x, act > 0 ? Pile.y + 12 : Pile.y - 6);
            }
            else if (act > 0)
                DongpoArt.Spoon(a, Mathf.Lerp(Pile.x, CupAt.x - 4, 1 - act / .35f), Pile.y - 18 - Mathf.Sin((1 - act / .35f) * Mathf.PI) * 14,
                    KimchiJeonArt.Pepper, 0);
            else
                Arrow(a, Pile.x, Pile.y - 30);
        }
    }

    // ====================================================================== 2. 부침가루 · 물 · 김치국물
    internal sealed class JeonBatterGame : JeonGame
    {
        private enum Phase { Flour, Water, Juice, Mix }
        private static readonly Vector2 BagAt = new Vector2(276, 70), CupAt = new Vector2(278, 128), JuiceAt = new Vector2(40, 132);
        private Phase phase;
        private int flour, water, juice, strokes;
        private float act, wait;

        public JeonBatterGame(KitchenContext k, JeonState s) : base(k, s)
        {
            S.Flour = S.Water = S.Juice = S.Mix = 0;
        }

        private float Flour => flour * .25f;
        private float Water => water * .25f;
        private float Juice => juice;
        private float Mix => strokes * .2f;

        public override void Update(float dt, bool active)
        {
            idle += dt;
            act = Mathf.Max(0, act - dt);
            wait = Mathf.Max(0, wait - dt);
            if (!active || Done || wait > 0)
                return;
            if (phase == Phase.Flour && Settled(Flour, .9f))
                phase = Phase.Water;
            else if (phase == Phase.Water && Settled(Water, .7f))
                phase = Phase.Juice;
            else if (phase == Phase.Juice && Settled(Juice, 2.9f))
                phase = Phase.Mix;
            else if (phase == Phase.Mix && Settled(Mix, .8f))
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
                    flour++;
                    K.Play(Sfx.Salt);
                    for (int i = 0; i < 10; i++)
                        K.Parts.Emit(Bowl.x + (R - .5f) * 30, Bowl.y - 10, (R - .5f) * 30, -20 - R * 10, Hex("#f4efe2"), .5f, 40, 1, float.NaN, false, true);
                    break;
                case Phase.Water:
                    water++;
                    K.Play(Sfx.Pour);
                    break;
                case Phase.Juice:
                    juice++;
                    K.Play(Sfx.Drip);
                    break;
                default:
                    strokes++;
                    K.Play(Sfx.Stir);
                    break;
            }

            S.Flour = Flour;
            S.Water = Water;
            S.Juice = Juice;
            S.Mix = Mix;
            Commit();
        }

        private void End()
        {
            int f = Band(Flour, .9f, 1.1f, .6f, 1.5f), w = Band(Water, .7f, .8f, .45f, 1.1f), j = Band(Juice, 2.9f, 3.1f, 1.9f, 4.1f), m = Band(Mix, .8f, 1.2f, .5f, 1.6f);
            int score = (f * 2 + w * 2 + j + m * 2) / 7;
            string note = score >= 90 ? "부침가루 1컵, 물 3/4컵, 김치국물 3큰술을 가볍게 섞었어요"
                : m < 100 ? Mix < .8f ? "가루가 덜 풀렸어요" : "너무 오래 섞어 반죽이 질겨졌어요"
                : f < 100 ? "부침가루가 1컵이 아니에요"
                : w < 100 ? "물이 3/4컵이 아니에요" : "김치국물이 3큰술이 아니에요";
            Grade(score, note);
        }

        public override (int, string) Timeout()
        {
            Commit();
            return ((int)phase * 15, "부침가루, 물, 김치국물을 넣고 가볍게 섞어요");
        }

        public override void Skip()
        {
            S.Flour = 1;
            S.Water = .75f;
            S.Juice = 3;
            S.Mix = 1;
        }

        public override string Measure() => $"부침가루 {Flour:0.##}컵 · 물 {Water:0.##}컵 · 김치국물 {Juice:0}큰술";

        public override void Gauges(List<Gauge> list)
        {
            switch (phase)
            {
                case Phase.Flour:
                    list.Add(Zone("부침가루", Flour, 2, .9f, 1.1f, $"{Flour:0.##}컵", "1컵"));
                    break;
                case Phase.Water:
                    list.Add(Zone("물", Water, 1.5f, .7f, .8f, $"{Water:0.##}컵", "3/4컵"));
                    break;
                case Phase.Juice:
                    list.Add(Zone("김치국물", Juice, 6, 2.9f, 3.1f, $"{Juice:0}큰술", "3큰술"));
                    break;
                default:
                    list.Add(Zone("가볍게 섞기", Mix, 1.8f, .8f, 1.2f, Mix > 1.2f ? "질겨요" : Mix >= .8f ? "다 풀렸어요" : "가루가 보여요", "가볍게"));
                    break;
            }
        }

        public override Callout? Shout => phase == Phase.Mix && Mix > 1.2f ? new Callout("그만 섞어요", "#ffb08a") : (Callout?)null;

        public override void Art(PixelCanvas a)
        {
            a.Blit(KitchenArt.MixBowl, 68, 41);
            KimchiJeonArt.Batter(a, Bowl.x, Bowl.y, 54, 23, Flour, Water, Juice, Mix, default, K.Time);
            a.Blit(KimchiJeonArt.FlourBag, BagAt.x - 14, BagAt.y - 18);
            if (phase != Phase.Water || act <= 0)
                a.Blit(EggplantArt.Cup(1, false), CupAt.x - 11, CupAt.y - 13);
            a.Blit(KimchiJeonArt.JuiceBowl, JuiceAt.x - 15, JuiceAt.y - 9);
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
                        DongpoArt.Spoon(a, Bowl.x + 6, Bowl.y - 22, Hex("#f4efe2"), t, true);
                    else
                        Arrow(a, BagAt.x, BagAt.y - 24);
                    break;
                case Phase.Water:
                    if (act > 0)
                    {
                        a.BlitRotated(EggplantArt.Cup(1, false), Bowl.x + 30, Bowl.y - 36, -1.3f, -11, -13);
                        for (int y = (int)Bowl.y - 30; y < Bowl.y - 6; y++)
                            a.FillRect(Bowl.x + 16, y, 2, 1, Hex("#bfdde6"));
                    }
                    else
                        Arrow(a, CupAt.x, CupAt.y - 18);
                    break;
                case Phase.Juice:
                    if (act > 0)
                        DongpoArt.Spoon(a, Bowl.x - 10, Bowl.y - 16, KimchiJeonArt.Juice, t);
                    else
                        Arrow(a, JuiceAt.x, JuiceAt.y - 14);
                    break;
                default:
                {
                    float ang = K.Time * (act > 0 ? 9 : 3);
                    DongpoArt.Spoon(a, Bowl.x + Mathf.Cos(ang) * 28, Bowl.y + Mathf.Sin(ang) * 9, KimchiJeonArt.BatterRed, 0);
                    break;
                }
            }
        }
    }

    // ====================================================================== 3. 김치 · 대파 · 설탕 (· 청양고추)
    internal sealed class JeonAddGame : JeonGame
    {
        private enum Phase { Kimchi, Scallion, Sugar, Chili, Mix }
        private static readonly Vector2 CupAt = new Vector2(276, 62), ScallionAt = new Vector2(278, 108), SugarAt = new Vector2(276, 150),
            ChiliAt = new Vector2(40, 110);
        private Phase phase;
        private int handfuls, sugar, strokes;
        private float act, wait, pour, chiliClock;

        public JeonAddGame(KitchenContext k, JeonState s) : base(k, s)
        {
            S.KimchiIn = false;
            S.Scallion = S.Sugar = S.Mix2 = 0;
            S.Chili = false;
        }

        private float Sugar => sugar * .25f;
        private float Mix => strokes * .25f;

        public override void Update(float dt, bool active)
        {
            idle += dt;
            act = Mathf.Max(0, act - dt);
            wait = Mathf.Max(0, wait - dt);
            if (pour > 0)
            {
                pour = Mathf.Min(1, pour + dt * 2.5f);
                if (pour >= 1 && phase == Phase.Kimchi)
                {
                    S.KimchiIn = true;
                    phase = Phase.Scallion;
                    wait = .3f;
                    Commit();
                }
            }

            if (!active || Done || wait > 0)
                return;
            if (phase == Phase.Scallion && Settled(handfuls, .9f))
                phase = Phase.Sugar;
            else if (phase == Phase.Sugar && Settled(Sugar, .45f))
            {
                phase = Phase.Chili;
                chiliClock = 0;
            }
            else if (phase == Phase.Chili)
            {
                // 선택: add it, or leave it out and move on after a moment.
                chiliClock += dt;
                if (S.Chili && act <= 0 || chiliClock > 4)
                {
                    phase = Phase.Mix;
                    wait = .3f;
                }
            }
            else if (phase == Phase.Mix && Settled(Mix, .9f))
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
                case Phase.Kimchi:
                    if (pour > 0)
                        return;
                    pour = .01f;
                    K.Play(Sfx.Plop);
                    break;
                case Phase.Scallion:
                    handfuls++;
                    S.Scallion = handfuls;
                    act = .35f;
                    K.Play(Sfx.Plop);
                    break;
                case Phase.Sugar:
                    sugar++;
                    S.Sugar = Sugar;
                    act = .35f;
                    K.Play(Sfx.Salt);
                    break;
                case Phase.Chili:
                    if (S.Chili)
                        return;
                    S.Chili = true;
                    act = .35f;
                    K.Play(Sfx.Plop);
                    break;
                default:
                    strokes++;
                    S.Mix2 = Mix;
                    act = .35f;
                    K.Play(Sfx.Stir);
                    break;
            }

            Commit();
        }

        private void End()
        {
            int sc = Band(handfuls, .9f, 1.1f, .9f, 2.1f, 80, 50), sg = Band(Sugar, .45f, .55f, .25f, .8f), m = Band(Mix, .9f, 1.3f, .5f, 1.8f);
            int score = (sc + sg * 2 + m * 2) / 5;
            string note = score >= 90 ? $"김치, 대파{(S.Chili ? ", 청양고추" : "")}가 고루 섞였어요"
                : sg < 100 ? "설탕이 0.5큰술이 아니에요"
                : m < 100 ? Mix < .9f ? "덜 섞여 한쪽에 몰렸어요" : "너무 섞어 김치가 뭉개졌어요"
                : "대파가 너무 많아요";
            Grade(score, note);
        }

        public override (int, string) Timeout()
        {
            S.KimchiIn = true;
            Commit();
            return ((int)phase * 15, "김치, 대파, 설탕을 넣고 섞어요");
        }

        public override void Skip()
        {
            S.KimchiIn = true;
            S.Scallion = 1;
            S.Sugar = .5f;
            S.Mix2 = 1;
        }

        public override string Measure() => $"대파 {handfuls}줌 · 설탕 {Sugar:0.##}큰술{(S.Chili ? " · 청양고추" : "")}";

        public override void Gauges(List<Gauge> list)
        {
            switch (phase)
            {
                case Phase.Kimchi:
                    list.Add(Plain("썬 김치 넣기", pour, pour > 0 ? "넣는 중" : "누르기"));
                    break;
                case Phase.Scallion:
                    list.Add(Zone("대파", handfuls, 3, .9f, 1.1f, $"{handfuls}줌", "한 줌"));
                    break;
                case Phase.Sugar:
                    list.Add(Zone("설탕", Sugar, 1, .45f, .55f, $"{Sugar:0.##}큰술", "0.5큰술"));
                    break;
                case Phase.Chili:
                    list.Add(Plain("청양고추 (선택)", S.Chili ? 1 : Mathf.Clamp01(chiliClock / 4), S.Chili ? "넣음" : "넣거나 기다리기"));
                    break;
                default:
                    list.Add(Zone("골고루 섞기", Mix, 2, .9f, 1.3f, Mix >= .9f ? "고루 섞였어요" : "섞는 중", "골고루"));
                    break;
            }
        }

        public override void Art(PixelCanvas a)
        {
            a.Blit(KitchenArt.MixBowl, 68, 41);
            JeonLook l = S.Look();
            l.Kimchi = S.KimchiIn ? S.Kimchi : 0;
            KimchiJeonArt.Batter(a, Bowl.x, Bowl.y, 54, 23, S.Flour, S.Water, S.Juice, 1 + Mix, l, K.Time);
            if (!S.KimchiIn && pour <= 0)
                KimchiJeonArt.KimchiCup(a, CupAt.x, CupAt.y, S.Kimchi);
            // A small dish of sliced 대파 and the sugar bowl.
            a.Blit(FriedRiceArt.EmptyBowl, ScallionAt.x - 23, ScallionAt.y - 20);
            for (int i = 0; i < 14 - handfuls * 5; i++)
                FriedRiceArt.ScallionRing(a, Mathf.Round(ScallionAt.x - 10 + Hash(i, 3) * 20), Mathf.Round(ScallionAt.y - 10 + Hash(5, i) * 5), i % 3 != 0, 0);
            a.Blit(PuddingArt.SugarBowl, SugarAt.x - 15, SugarAt.y - 9);
            if (!S.Chili)
                for (int i = 0; i < 4; i++)
                    KimchiJeonArt.Chili(a, ChiliAt.x - 6 + i * 4, ChiliAt.y + (i % 2));
        }

        public override void ArtTop(PixelCanvas a)
        {
            if (Done)
                return;
            float t = 1 - act / .35f;
            switch (phase)
            {
                case Phase.Kimchi:
                    if (pour > 0 && pour < 1)
                    {
                        Vector2 at = Vector2.Lerp(CupAt, Bowl + new Vector2(22, -30), Mathf.Min(1, pour * 2));
                        a.BlitRotated(EggplantArt.Cup(0, false), at.x, at.y, -pour * 2, -11, -13);
                    }
                    else if (pour <= 0)
                        Arrow(a, CupAt.x, CupAt.y - 18);
                    break;
                case Phase.Scallion:
                    if (act > 0)
                        a.Blit(HandDown, Bowl.x - 6 + (handfuls % 3) * 10, Bowl.y - 30 + t * 8);
                    else
                        Arrow(a, ScallionAt.x, ScallionAt.y - 22);
                    break;
                case Phase.Sugar:
                    if (act > 0)
                        DongpoArt.Spoon(a, Bowl.x + 4, Bowl.y - 18, Color.white, t, true);
                    else
                        Arrow(a, SugarAt.x, SugarAt.y - 14);
                    break;
                case Phase.Chili:
                    if (!S.Chili)
                        Arrow(a, ChiliAt.x, ChiliAt.y - 12);
                    break;
                case Phase.Mix:
                {
                    float ang = K.Time * (act > 0 ? 9 : 3);
                    DongpoArt.Spoon(a, Bowl.x + Mathf.Cos(ang) * 28, Bowl.y + Mathf.Sin(ang) * 9, KimchiJeonArt.BatterRed, 0);
                    break;
                }
            }
        }
    }

    // ====================================================================== 4. 식용유 · 중강불 · 예열
    internal sealed class JeonPreheatGame : JeonGame
    {
        private enum Phase { Oil, Knob, Heat }
        private static readonly Vector2 BottleAt = new Vector2(286, 92);
        private Phase phase;
        private int spoons, level;
        private float act, temp = 20, wait;

        public JeonPreheatGame(KitchenContext k, JeonState s) : base(k, s)
        {
            S.Oil = 0;
            S.Heat = 0;
            S.Temp = 20;
        }

        private float Oil => spoons;

        public override void Update(float dt, bool active)
        {
            idle += dt;
            act = Mathf.Max(0, act - dt);
            wait = Mathf.Max(0, wait - dt);
            if (phase == Phase.Heat && !Done)
            {
                temp = Mathf.Min(260, temp + dt * level * 3.2f * (1 + Mathf.Max(0, 6 - Oil) * .08f));
                S.Temp = temp;
                if (temp > 200 && R < dt * 4)
                    K.Parts.Emit(PanC.x + (R - .5f) * 100, PanC.y - 6, (R - .5f) * 6, -14 - R * 8, Rgba(200, 196, 190, .4f), 1.2f, -5, 2, float.NaN, false, true);
                if (temp >= 255)
                    Submit();
                Commit();
            }

            if (!active || Done || wait > 0)
                return;
            if (phase == Phase.Oil && Settled(Oil, 2.9f))
                phase = Phase.Knob;
            else if (phase == Phase.Knob && Settled(level, 2.9f))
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
            act = .4f;
            switch (phase)
            {
                case Phase.Oil:
                    spoons++;
                    S.Oil = Oil;
                    K.Play(Sfx.Pour);
                    break;
                case Phase.Knob:
                    level = Mathf.Min(4, level + 1);
                    S.Heat = level;
                    K.Play(Sfx.Tick);
                    break;
                default:
                    K.Play(Sfx.Tick);
                    End();
                    return;
            }

            Commit();
        }

        private void End()
        {
            int o = Band(Oil, 2.9f, 3.1f, 1.9f, 4.1f), h = Band(level, 2.9f, 3.1f, 1.9f, 4.1f, 70, 40), t = Band(temp, 170, 190, 150, 210, 65, 30);
            int score = (o * 2 + h * 2 + t * 4) / 8;
            string note = score >= 90 ? $"중강불로 {temp:0}℃까지 충분히 달궜어요"
                : t < 100 ? temp < 170 ? "덜 달궈서 반죽이 기름을 먹어요" : "너무 달궈서 연기가 나요"
                : h < 100 ? "중강불이 아니에요"
                : "기름이 3큰술이 아니에요";
            Grade(score, note);
        }

        public override (int, string) Timeout()
        {
            Commit();
            return (phase == Phase.Heat ? 40 : (int)phase * 15, "기름을 두르고 중강불로 충분히 예열해요");
        }

        public override void Skip()
        {
            S.Oil = 3;
            S.Heat = 3;
            S.Temp = 180;
        }

        public override string Measure() => $"식용유 {Oil:0}큰술 · {HeatName(level)} · {temp:0}℃";

        public override void Gauges(List<Gauge> list)
        {
            switch (phase)
            {
                case Phase.Oil:
                    list.Add(Zone("식용유 넉넉히", Oil, 6, 2.9f, 3.1f, $"{Oil:0}큰술", "3큰술"));
                    break;
                case Phase.Knob:
                    list.Add(Zone("불 세기", level, 4, 2.9f, 3.1f, HeatName(level), "중강불"));
                    break;
                default:
                    list.Add(Zone("기름 예열", temp, 240, 170, 190, $"{temp:0}℃", "170~190℃"));
                    break;
            }
        }

        public override Callout? Shout =>
            phase == Phase.Heat && temp >= 170 && temp <= 190 ? new Callout("충분히 달궈졌어요!", "#a8dcb0")
            : phase == Phase.Heat && temp > 200 ? new Callout("연기가 나요", "#ffb08a") : (Callout?)null;

        public override void Art(PixelCanvas a)
        {
            DrawPan(a, level, Mathf.Clamp01((temp - 60) / 120f));
            if (phase == Phase.Oil && act <= 0 || phase != Phase.Oil)
                a.BlitRotated(KitchenArt.Bottle, BottleAt.x, BottleAt.y, 0, -9, -22);
        }

        public override void ArtTop(PixelCanvas a)
        {
            if (Done)
                return;
            if (phase == Phase.Oil)
            {
                if (act > 0)
                {
                    float r = -1.9f;
                    Vector2 spout = new Vector2(PanC.x + 30, PanC.y - 46);
                    a.BlitRotated(KitchenArt.Bottle, Mathf.Round(spout.x - Mathf.Sin(r) * 20), Mathf.Round(spout.y + Mathf.Cos(r) * 20), r, -9, -22);
                    for (int y = (int)spout.y; y < PanC.y; y++)
                        a.FillRect(spout.x - 1, y, 2, 1, Hex("#ecc95a"));
                }
                else
                    Arrow(a, BottleAt.x, BottleAt.y - 28);
            }
            else if (phase == Phase.Knob)
                Arrow(a, KnobAt.x, KnobAt.y - 22);
        }
    }

    // ====================================================================== 5. 얇게 펴서 가장자리 바삭하게
    internal sealed class JeonSpreadGame : JeonGame
    {
        private enum Phase { Pour, Spread, Fry }
        private static readonly Vector2 BowlAt = new Vector2(38, 100);
        private Phase phase;
        private int ladles, spreads;
        private float act, wait, fry, sound;

        public JeonSpreadGame(KitchenContext k, JeonState s) : base(k, s)
        {
            S.Radius = 0;
            S.Side1 = 0;
        }

        public override void Update(float dt, bool active)
        {
            idle += dt;
            act = Mathf.Max(0, act - dt);
            wait = Mathf.Max(0, wait - dt);
            sound -= dt;
            if (ladles > 0 && !Done)
            {
                // A cold pan soaks; a smoking one browns too fast.
                float speed = Mathf.Lerp(.6f, 1.3f, Mathf.InverseLerp(140, 220, S.Temp));
                fry += dt * .07f * speed * (phase == Phase.Fry ? 1 : .5f);
                S.Side1 = fry;
                Spit(dt, .5f);
                if (sound <= 0)
                {
                    K.Play(Sfx.Sizzle);
                    sound = 1;
                }

                if (phase == Phase.Fry && fry > 1.5f)
                    Submit();
                Commit();
            }

            if (!active || Done || wait > 0)
                return;
            if (phase == Phase.Pour && ladles >= 4 && act <= 0)
            {
                phase = Phase.Spread;
                wait = .3f;
            }
            else if (phase == Phase.Spread && Settled(S.Radius, 45))
            {
                phase = Phase.Fry;
                wait = .3f;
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
                case Phase.Pour:
                    if (ladles >= 4)
                        return;
                    ladles++;
                    S.Radius = 16 + ladles * 3;
                    K.Play(Sfx.Sizzle);
                    break;
                case Phase.Spread:
                    spreads++;
                    S.Radius = Mathf.Min(78, 28 + spreads * 4.5f);
                    K.Play(Sfx.Stir);
                    break;
                default:
                    K.Play(Sfx.Tick);
                    End();
                    return;
            }

            Commit();
        }

        private void End()
        {
            float mm = S.Thickness;
            int th = Band(mm, 4, 6, 3, 8, 70, 40), e = Band(fry, .75f, 1, .6f, 1.2f, 65, 30);
            int score = (th * 2 + e * 3) / 5;
            string note = score >= 90 ? $"{mm:0.0}mm로 얇게 펴서 가장자리가 바삭해졌어요"
                : e < 100 ? fry < .75f ? "가장자리가 아직 말랑해요" : "아랫면이 탔어요"
                : mm > 6 ? "너무 두꺼워 속이 덜 익어요" : "너무 얇아 구멍이 났어요";
            Grade(score, note);
        }

        public override (int, string) Timeout()
        {
            if (S.Radius < 28)
                S.Radius = 46;
            Commit();
            return (phase == Phase.Fry ? 40 : 15, "반죽을 얇게 펴고 가장자리가 바삭해질 때까지 구워요");
        }

        public override void Skip()
        {
            S.Radius = 48;
            S.Side1 = .85f;
        }

        public override string Measure() => $"두께 {S.Thickness:0.0}mm · 아랫면 {(fry > 1 ? "진함" : fry >= .75f ? "바삭" : "덜 익음")}";

        public override void Gauges(List<Gauge> list)
        {
            switch (phase)
            {
                case Phase.Pour:
                    list.Add(Plain("반죽 붓기", ladles / 4f, $"{ladles}/4국자"));
                    break;
                case Phase.Spread:
                    list.Add(Zone("얇게 펴기", S.Radius, 70, 45, 52, $"{S.Thickness:0.0}mm", "4~6mm"));
                    break;
                default:
                    list.Add(Zone("가장자리 바삭하게", fry, 1.5f, .75f, 1, fry > 1 ? "타요" : fry >= .75f ? "바삭!" : "굽는 중", "바삭"));
                    break;
            }
        }

        public override Callout? Shout =>
            phase == Phase.Fry && fry >= .75f && fry <= 1 ? new Callout("가장자리 바삭!", "#a8dcb0")
            : phase == Phase.Fry && fry > 1.1f ? new Callout("타요!", "#ff9a7a") : (Callout?)null;

        public override void Art(PixelCanvas a)
        {
            DrawPan(a, 3, 1);
            if (ladles > 0)
            {
                JeonLook l = S.Look();
                l.Wet = Mathf.Clamp01(1 - fry * .9f);
                l.Edge = Mathf.Clamp01(fry);
                l.Brown = 0;
                DrawJeon(a, l);
            }

            JeonLook b = S.Look();
            float left = 1 - ladles / 4f;
            SteelBowl(a, BowlAt.x, BowlAt.y, 30, 12, 12, c =>
            {
                if (left > 0)
                    KimchiJeonArt.Batter(c, BowlAt.x, BowlAt.y + 1, 26, 10, S.Flour * left, S.Water * left, S.Juice, 2, b, K.Time);
            });
        }

        public override void ArtTop(PixelCanvas a)
        {
            if (Done)
                return;
            if (phase == Phase.Pour && ladles < 4)
            {
                if (act > 0)
                    DongpoArt.Spoon(a, PanC.x, PanC.y - 16, KimchiJeonArt.BatterRed, 1 - act / .35f);
                else
                    Arrow(a, BowlAt.x, BowlAt.y - 20);
            }
            else if (phase == Phase.Spread)
            {
                float ang = spreads * 1.7f + (act > 0 ? (1 - act / .35f) * 2 : 0);
                float r = S.Radius * .7f;
                DongpoArt.Spoon(a, PanC.x + Mathf.Cos(ang) * r, PanC.y + Mathf.Sin(ang) * r * .6f, KimchiJeonArt.BatterRed, .3f);
            }
        }
    }

    // ====================================================================== 6. 뒤집어 반대쪽도 노릇하게
    internal sealed class JeonFlipGame : JeonGame
    {
        private enum Phase { Flip, Side }
        private Phase phase;
        private float flip, side, sound;

        public JeonFlipGame(KitchenContext k, JeonState s) : base(k, s)
        {
            S.Side2 = 0;
            S.Flipped = false;
        }

        public override void Update(float dt, bool active)
        {
            idle += dt;
            sound -= dt;
            if (flip > 0 && flip < 1)
            {
                flip = Mathf.Min(1, flip + dt / .7f);
                if (flip >= 1)
                {
                    phase = Phase.Side;
                    S.Flipped = true;
                    K.Shake = .4f;
                    K.Play(Sfx.Sizzle);
                    Commit();
                }
            }

            if (Done)
                return;
            if (phase == Phase.Side)
            {
                side += dt * .08f;
                S.Side2 = side;
                Spit(dt, .4f);
                if (sound <= 0)
                {
                    K.Play(Sfx.Sizzle);
                    sound = 1;
                }

                if (side > 1.5f)
                    Submit();
                Commit();
            }
        }

        public override void Down(Vector2 p) => Submit();

        public override void Submit()
        {
            if (Done)
                return;
            idle = 0;
            if (phase == Phase.Flip && flip <= 0)
            {
                flip = .01f;
                K.Play(Sfx.Flip);
            }
            else if (phase == Phase.Side)
            {
                K.Play(Sfx.Tick);
                End();
            }
        }

        private void End()
        {
            int s2 = Band(side, .75f, 1, .6f, 1.2f, 65, 30);
            string note = s2 >= 100 ? "뒤집은 면도 노릇노릇해요" : side < .75f ? "반대쪽이 덜 익었어요" : "반대쪽이 탔어요";
            Grade(s2, note);
        }

        public override (int, string) Timeout()
        {
            S.Flipped = true;
            Commit();
            return (phase == Phase.Side ? 40 : 10, "뒤집고 반대쪽도 노릇하게 익혀요");
        }

        public override void Skip()
        {
            S.Flipped = true;
            S.Side2 = .85f;
        }

        public override string Measure() => $"반대쪽 {(side > 1 ? "진함" : side >= .75f ? "노릇" : "덜 익음")}";

        public override void Gauges(List<Gauge> list)
        {
            if (phase == Phase.Flip)
                list.Add(Plain("뒤집기", flip, flip > 0 ? "휙!" : "누르기"));
            else
                list.Add(Zone("반대쪽 노릇하게", side, 1.5f, .75f, 1, side > 1 ? "타요" : side >= .75f ? "노릇!" : "굽는 중", "노릇"));
        }

        public override Callout? Shout =>
            phase == Phase.Side && side >= .75f && side <= 1 ? new Callout("노릇노릇!", "#a8dcb0")
            : phase == Phase.Side && side > 1.1f ? new Callout("타요!", "#ff9a7a") : (Callout?)null;

        public override void Art(PixelCanvas a)
        {
            DrawPan(a, 3, 1);
            JeonLook l = S.Look();
            bool shown = flip >= .5f;
            l.Wet = shown ? 0 : Mathf.Clamp01(1 - S.Side1 * .9f);
            l.Brown = shown ? S.Side1 : 0;
            l.Edge = Mathf.Clamp01(S.Side1 + side * .5f);
            float lift = flip > 0 && flip < 1 ? Mathf.Sin(Mathf.PI * flip) * 40 : 0;
            float squash = flip > 0 && flip < 1 ? Mathf.Max(.08f, Mathf.Abs(Mathf.Cos(Mathf.PI * flip))) : 1;
            DrawJeon(a, l, lift, squash);
        }

        public override void ArtTop(PixelCanvas a)
        {
            if (Done)
                return;
            if (phase == Phase.Flip && flip <= 0)
            {
                a.Blit(KitchenArt.Turner, PanC.x + S.Radius - 10, PanC.y - 20);
                Arrow(a, PanC.x, PanC.y - S.Radius * .64f - 16);
            }
        }
    }

    // ====================================================================== 7. 불 올려 앞뒤로 짧게
    internal sealed class JeonCrispGame : JeonGame
    {
        private enum Phase { Knob, SideA, Flip, SideB, Plate }
        private Phase phase;
        private float secs, a1, b1, flip, plate, sound;
        private int heat = 3;

        public JeonCrispGame(KitchenContext k, JeonState s) : base(k, s)
        {
            S.Crisp1 = S.Crisp2 = 0;
            S.Plated = false;
        }

        public override void Update(float dt, bool active)
        {
            idle += dt;
            sound -= dt;
            if (phase == Phase.Flip)
            {
                flip = Mathf.Min(1, flip + dt / .6f);
                if (flip >= 1)
                {
                    phase = Phase.SideB;
                    secs = 0;
                    K.Shake = .3f;
                    K.Play(Sfx.Sizzle);
                }
            }

            if (phase == Phase.Plate)
            {
                plate = Mathf.Min(1, plate + dt * 1.6f);
                if (plate >= 1 && !Done)
                {
                    S.Plated = true;
                    End();
                }
                return;
            }

            if (Done || phase == Phase.Knob)
                return;
            if (phase == Phase.SideA || phase == Phase.SideB)
            {
                secs += dt * 4;
                // What is down now crisps: side 2 first (it is face down after the flip), then side 1.
                if (phase == Phase.SideA)
                    S.Crisp2 = secs / 30 * .15f;
                else
                    S.Crisp1 = secs / 30 * .15f;
                Spit(dt, .8f);
                if (sound <= 0)
                {
                    K.Play(Sfx.Sizzle);
                    sound = .7f;
                }

                if (secs > 90)
                    Submit();
                Commit();
            }
        }

        public override void Down(Vector2 p) => Submit();

        public override void Submit()
        {
            if (Done)
                return;
            idle = 0;
            switch (phase)
            {
                case Phase.Knob:
                    heat = 4;
                    phase = Phase.SideA;
                    secs = 0;
                    K.Play(Sfx.Tick);
                    break;
                case Phase.SideA:
                    a1 = secs;
                    phase = Phase.Flip;
                    flip = 0;
                    K.Play(Sfx.Flip);
                    break;
                case Phase.SideB:
                    b1 = secs;
                    phase = Phase.Plate;
                    plate = 0;
                    K.Play(Sfx.Flip);
                    break;
            }
        }

        private void End()
        {
            int sa = Band(a1, 20, 40, 10, 55, 70, 40), sb = Band(b1, 20, 40, 10, 55, 70, 40);
            int score = (sa + sb) / 2;
            string note = score >= 90 ? "센 불에 앞뒤로 짧게, 가장자리가 과자처럼 바삭해요"
                : Mathf.Min(a1, b1) < 20 ? "너무 짧아 바삭함이 덜해요" : "너무 오래 구워 색이 진해요";
            Grade(score, note);
        }

        public override (int, string) Timeout()
        {
            S.Plated = true;
            Commit();
            return (phase >= Phase.SideB ? 40 : 15, "불을 올리고 앞뒤로 20~40초씩 구워요");
        }

        public override void Skip()
        {
            S.Crisp1 = S.Crisp2 = .15f;
            S.Plated = true;
        }

        public override string Measure() => $"센 불 앞면 {a1:0}초 · 뒷면 {b1:0}초";

        public override void Gauges(List<Gauge> list)
        {
            switch (phase)
            {
                case Phase.Knob:
                    list.Add(Plain("불 조금 올리기", 0, "중강불 → 강불"));
                    break;
                case Phase.SideA:
                case Phase.Flip:
                    list.Add(Zone("센 불 · 한 면 짧게", phase == Phase.Flip ? a1 : secs, 60, 20, 40, $"{(phase == Phase.Flip ? a1 : secs):0}초", "20~40초"));
                    break;
                case Phase.SideB:
                    list.Add(Zone("센 불 · 다른 면 짧게", secs, 60, 20, 40, $"{secs:0}초", "20~40초"));
                    break;
                default:
                    list.Add(Plain("접시에 담기", plate, "담는 중"));
                    break;
            }
        }

        public override Callout? Shout =>
            (phase == Phase.SideA || phase == Phase.SideB) && secs >= 20 && secs <= 40 ? new Callout("뒤집기!", "#a8dcb0")
            : (phase == Phase.SideA || phase == Phase.SideB) && secs > 45 ? new Callout("타요!", "#ff9a7a") : (Callout?)null;

        public override void Art(PixelCanvas a)
        {
            float slide = phase == Phase.Plate ? plate : 0;
            if (slide < 1)
            {
                // The pan slides away as the plate comes in.
                PixelCanvasShift(a, -slide * 260);
            }

            if (slide > 0)
            {
                EggplantArt.Plate(a, PanC.x + (1 - slide) * 260, 106, 96, 60);
                JeonLook l = S.Look();
                l.Brown = S.Side2 + S.Crisp2;
                l.Edge = Mathf.Clamp01(S.Side1 + S.Crisp1 + S.Crisp2);
                DrawJeon(a, l, 0, 1, PanC.x + (1 - slide) * 260, 102);
            }
        }

        private void PixelCanvasShift(PixelCanvas a, float off)
        {
            PuddingArt.Burner(a, PanC.x, PanC.y + 4, PanRx - 10, PanRy - 8, heat > 0 && phase != Phase.Plate, K.Time);
            EggplantArt.Pan(a, PanC.x + off, PanC.y, PanRx, PanRy);
            EggplantArt.Oil(a, PanC.x + off, PanC.y, PanRx, PanRy, Mathf.Clamp01(S.Oil / 3f) * .85f, 1, K.Time);
            KimchiJeonArt.Knob(a, KnobAt.x, KnobAt.y, phase == Phase.Plate ? 0 : heat);
            if (phase == Phase.Plate)
                return;
            JeonLook l = S.Look();
            // After step 6 side 1 is up; after the flip here side 2 is up again.
            bool sideTwoUp = phase == Phase.SideB || phase == Phase.Flip && flip >= .5f;
            l.Brown = sideTwoUp ? S.Side2 + S.Crisp2 : S.Side1 + S.Crisp1;
            l.Edge = Mathf.Clamp01(S.Side1 + S.Crisp1 + S.Crisp2);
            float lift = phase == Phase.Flip ? Mathf.Sin(Mathf.PI * flip) * 36 : 0;
            float squash = phase == Phase.Flip ? Mathf.Max(.08f, Mathf.Abs(Mathf.Cos(Mathf.PI * flip))) : 1;
            DrawJeon(a, l, lift, squash, PanC.x + off);
        }

        public override void ArtTop(PixelCanvas a)
        {
            if (!Done && phase == Phase.Knob)
                Arrow(a, KnobAt.x, KnobAt.y - 22);
        }
    }
}
