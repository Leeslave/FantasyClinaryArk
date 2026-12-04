using System.Collections.Generic;
using UnityEngine;
using static FantasyClinaryArk.Px;

namespace FantasyClinaryArk
{
    /// <summary>
    /// One A10 떡국 as it is being made. The source gives the amounts (떡국떡 200g, 소고기 국거리 100g, 계란 1개, 국간장
    /// 1큰술, 다진마늘 0.5큰술, 참기름 0.5큰술, 물 600ml) and the order. Decided here: '한 번 씻어' = 찬물 한 번에 3~5번
    /// 주물러, '겉면이 익으면' = 회색빛이 돌 때, 계란은 1~2번만 젓기, 대파 송송 한 줌, 소금 최종 간 2꼬집, 한 그릇 =
    /// 국자 3번, 김가루 한 꼬집.
    /// </summary>
    internal sealed class TgState
    {
        public TgLook L = Full();
        public float Grams = 200;
        public System.Action Changed;

        public static TgLook Full() => new TgLook
        {
            Oil = .5f, Beef = 1, BeefCook = .6f, Water = 600, Simmer = 1, Ganjang = 1, Garlic = .5f, Tteok = 1, Rise = 1, Egg = 1, EggStir = 1, Pa = 1, Gim = 1
        };

        public void Reset()
        {
            L = new TgLook();
            Grams = 0;
            Changed?.Invoke();
        }

        /// <summary>The result card's one line: the few amounts that make this dish. It has to fit the card (the sim measures it).</summary>
        public string Summary() =>
            $"떡 {Grams:0}g · 소고기 {L.Beef * 100:0}g · 물 {L.Water:0}ml · 국간장 {L.Ganjang:0.#}큰술";
    }

    internal static class Tteokguk
    {
        public static PotatoKitchen.CustomCourse Course(Recipe recipe)
        {
            var s = new TgState();
            var course = new PotatoKitchen.CustomCourse
            {
                Dish = "떡국",
                Stage = recipe.Id,
                FinishLabel = "완성된 떡국 보기",
                GoodLine = "떡이 말랑하고 국물이 맑고 구수해. 계란 결도 살아 있고. 한 살 더 먹는 맛이야!",
                BadLine = "음… 떡이 퍼졌거나 국물이 탁해. 떠오를 때 바로, 계란은 한두 번만!",
            };
            s.Changed = () => course.Measure = s.Summary();
            course.Reset = s.Reset;
            course.DrawResult = (art, k) =>
            {
                TgGame.Served(art, s.L, 96, 86, 60, 22, 28, 1, k.Time);
                k.Parts.Draw(art);
            };
            course.Steps = new[]
            {
                new PotatoKitchen.StepDef
                {
                    Name = "떡국떡 200g 찬물에 한 번 씻기", Time = 50, Demo = PotatoKitchen.Demo.Tap,
                    Make = k => new TgWashGame(k, s),
                    Desc = "떡국떡 200g을 저울에 달아요(한 줌에 50g). 볼에 찬물을 한 번 붓고 서로 붙지 않게 주물러 씻은 뒤 물을 따라 버려요. 주무르기는 3~5번으로 정했어요.",
                    Hint = "4줌(200g) → 찬물 1번 → 3~5번 주무르기 → 물 버리기", Clue = "원문 1 · 떡국떡을 찬물에 한 번 씻어 준비합니다"
                },
                new PotatoKitchen.StepDef
                {
                    Name = "참기름에 소고기 볶기", Time = 50, Stove = true, Demo = PotatoKitchen.Demo.Tap,
                    Make = k => new TgBeefGame(k, s),
                    Desc = "냄비에 참기름 0.5큰술을 두르고 소고기 국거리 100g을 볶아요. 겉면이 회색빛으로 익으면 눌러서 다음으로 가요.",
                    Hint = "참기름 0.5큰술 → 소고기 100g → 겉면이 익으면 누르기", Clue = "원문 2 · 냄비에 참기름을 두르고 소고기를 볶습니다"
                },
                new PotatoKitchen.StepDef
                {
                    Name = "물 600ml 붓기", Time = 40, Stove = true, Demo = PotatoKitchen.Demo.Hold,
                    Make = k => new TgWaterGame(k, s),
                    Desc = "고기 겉면이 익었으니 물 600ml를 부어요. 누르고 있는 동안 계량컵으로 붓고, 600ml에서 떼요.",
                    Hint = "누르고 있다가 600ml에서 떼기", Clue = "원문 3 · 고기 겉면이 익으면 물 600ml를 붓고 끓입니다"
                },
                new PotatoKitchen.StepDef
                {
                    Name = "국간장 · 다진마늘 넣기", Time = 40, Stove = true, Demo = PotatoKitchen.Demo.Tap,
                    Make = k => new TgSeasonGame(k, s),
                    Desc = "국간장 1큰술과 다진마늘 0.5큰술을 넣고 끓여요. 1cm 안팎의 고기를 더 익히는 10~15분은 원문에 없어 정한 보완값이에요. 떡을 넣기 전에 고기가 충분히 익었는지 봐요.",
                    Hint = "국간장 1 → 마늘 ½ → 고기 육수 10~15분", Clue = "원문 4 + 보완 · 양념 후 고기를 더 끓여 익힘"
                },
                new PotatoKitchen.StepDef
                {
                    Name = "끓으면 떡 넣고 떠오를 때까지", Time = 60, Stove = true, Demo = PotatoKitchen.Demo.Tap,
                    Make = k => new TgTteokGame(k, s),
                    Desc = "국물이 끓으면 눌러서 떡을 넣어요. 가라앉았던 떡이 떠오르면 다시 눌러요. 너무 오래 끓이면 떡이 퍼져요.",
                    Hint = "끓을 때 누르기 → 떡이 떠오르면 누르기", Clue = "원문 5 · 국물이 끓으면 떡국떡을 넣고 떠오를 때까지 끓입니다"
                },
                new PotatoKitchen.StepDef
                {
                    Name = "계란 둘러 넣고 한두 번만 젓기", Time = 40, Stove = true, Demo = PotatoKitchen.Demo.Hold,
                    Make = k => new TgEggGame(k, s),
                    Desc = "풀어 둔 계란 1개를 누르고 있는 동안 냄비 가장자리를 돌며 천천히 둘러 부어요. 거의 다 부으면 떼요(남은 계란은 저절로 흘러 들어가요). 그다음 한 번 누를 때마다 크게 한 번 저어요. 한두 번만 저어야 계란 결이 살아요.",
                    Hint = "누르고 있다가 거의 다 부으면 떼기 → 1~2번 젓기", Clue = "원문 6 · 풀어둔 계란을 천천히 둘러 넣고 크게 한두 번만 저어줍니다"
                },
                new PotatoKitchen.StepDef
                {
                    Name = "대파 넣고 소금으로 간 맞추기", Time = 40, Stove = true, Demo = PotatoKitchen.Demo.Tap,
                    Make = k => new TgPaGame(k, s),
                    Desc = "송송 썬 대파 한 줌을 넣고 소금으로 마지막 간을 맞춰요. 대파 양과 소금은 원문에 없어 한 줌, 2꼬집으로 정했어요.",
                    Hint = "대파 1줌 → 소금 2꼬집", Clue = "원문 7 · 대파를 넣고 소금으로 최종 간을 맞춥니다"
                },
                new PotatoKitchen.StepDef
                {
                    Name = "그릇에 담고 김가루 올리기", Time = 40, Demo = PotatoKitchen.Demo.Tap,
                    Make = k => new TgServeGame(k, s),
                    Desc = "놋그릇에 국자로 떡국을 담고 김가루를 올려요. 한 그릇은 국자 3번, 김가루는 한 꼬집으로 정했어요.",
                    Hint = "국자 3번 → 김가루 1꼬집", Clue = "원문 8 · 그릇에 담고 김가루를 올려 마무리합니다"
                }
            };
            course.Measure = s.Summary();
            return course;
        }
    }

    // ====================================================================== shared
    internal abstract class TgGame : LabGame
    {
        protected readonly TgState S;
        protected static readonly Vector2 PotC = new Vector2(150, 88);
        protected const float Rx = 52, Ry = 21, Depth = 30;

        protected TgGame(KitchenContext k, TgState s) : base(k) => S = s;

        protected override void Commit() => S.Changed?.Invoke();

        /// <summary>The pot on the burner with the soup at its level.</summary>
        protected void Pot(float boil, bool fire, PixelCanvas a)
        {
            PuddingArt.Burner(a, PotC.x, PotC.y + 12, Rx - 8, Ry - 4, fire, K.Time);
            PuddingArt.Saucepan(a, PotC.x, PotC.y, Rx, Ry, Depth, Hex("#000000"), 0, 0, K.Time);
            float lv = Mathf.Max(.35f, Mathf.Clamp01(S.L.Water / 600f) * .85f);
            float lr = (Rx - 4) * (.6f + .4f * lv), lry = (Ry - 3.5f) * (.6f + .4f * lv), ly = PotC.y + 1 + (1 - lv) * Depth * .45f;
            TteokgukArt.Soup(a, PotC.x, ly, lr, lry, S.L, boil, K.Time);
            if (boil > .3f && S.L.Water > 0)
                JokbalTacoArt.Steam(a, PotC.x - 10, PotC.y - 18, 50, boil, K.Time);
        }

        protected static Vector2 Surface(float water)
        {
            float lv = Mathf.Max(.35f, Mathf.Clamp01(water / 600f) * .85f);
            return new Vector2(PotC.x, PotC.y + 1 + (1 - lv) * Depth * .45f);
        }

        /// <summary>The 놋그릇 with <paramref name="portion"/> (0-1) of the soup in it.</summary>
        public static void Served(PixelCanvas a, TgLook l, float cx, float cy, float rx, float ry, float depth, float portion, float time)
        {
            TteokgukArt.Bowl(a, cx, cy, rx, ry, depth, c =>
            {
                if (portion <= 0)
                    return;
                float f = .7f + .3f * Mathf.Clamp01(portion);
                float sy = cy + 1 + (1 - Mathf.Clamp01(portion)) * 4;
                TgLook bowl = l;
                bowl.Water = 600 * Mathf.Clamp01(portion);
                TteokgukArt.Soup(c, cx, sy, (rx - 6) * f, (ry - 5) * f, bowl, 0, time, Mathf.Clamp01(portion) * .8f);
            });
        }

        protected static void Stream(PixelCanvas a, float x, float y0, float y1, Color32 c, float w = 2)
        {
            for (float y = y0; y < y1; y++)
            {
                a.FillRect(Mathf.Round(x) - 1, y, w + 2, 1, KitchenArt.Out, .35f);
                a.FillRect(Mathf.Round(x), y, w, 1, c);
            }
        }
    }

    // ====================================================================== 1. 떡 200g · 찬물에 씻기
    internal sealed class TgWashGame : TgGame
    {
        private enum Phase { Weigh, Water, Rub, Drain }
        private static readonly Vector2 BagAt = new Vector2(272, 70), ScaleAt = new Vector2(56, 116), BowlC = new Vector2(166, 100), JugAt = new Vector2(276, 140);
        private Phase phase;
        private int handfuls, pours, rubs;
        private float act, wait, move, drain;

        public TgWashGame(KitchenContext k, TgState s) : base(k, s)
        {
            S.L = new TgLook();
            S.Grams = 0;
        }

        private float Count => phase switch { Phase.Weigh => handfuls * 50, Phase.Water => pours, _ => rubs };
        private float Lo => phase switch { Phase.Weigh => 195, Phase.Water => .9f, _ => 3 };

        public override void Update(float dt, bool active)
        {
            idle += dt;
            act = Mathf.Max(0, act - dt);
            wait = Mathf.Max(0, wait - dt);
            if (move > 0)
            {
                move = Mathf.Min(1, move + dt * 2.2f);
                if (move >= 1)
                {
                    move = 0;
                    phase = Phase.Water;
                    wait = .3f;
                    K.Play(Sfx.Plop);
                }

                return;
            }

            if (drain > 0)
            {
                drain = Mathf.Min(1, drain + dt * 1.6f);
                if (drain >= 1)
                    End();
                return;
            }

            if (Done || !active || wait > 0 || phase == Phase.Drain)
                return;
            if (Settled(Count, Lo))
            {
                if (phase == Phase.Weigh)
                    move = .01f;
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
            if (Done || wait > 0 || move > 0 || drain > 0)
                return;
            idle = 0;
            act = .4f;
            switch (phase)
            {
                case Phase.Weigh:
                    if (handfuls >= 8)
                        return;
                    handfuls++;
                    S.Grams = handfuls * 50;
                    K.Play(Sfx.Plop);
                    break;
                case Phase.Water:
                    if (pours >= 3)
                        return;
                    pours++;
                    K.Play(Sfx.Pour);
                    break;
                case Phase.Rub:
                    rubs++;
                    K.Play(Sfx.Stir);
                    for (int i = 0; i < 4; i++)
                        K.Parts.Emit(BowlC.x + (R - .5f) * 50, BowlC.y - 4, (R - .5f) * 40, -40 - R * 30, TteokgukArt.WaterC, .4f, 260, 1, BowlC.y + 4, false);
                    break;
                default:
                    drain = .01f;
                    K.Play(Sfx.Pour);
                    break;
            }

            Commit();
        }

        private void End()
        {
            int w = Band(handfuls * 50, 195, 205, 145, 255, 65, 35), p = Band(pours, .9f, 1.1f, .9f, 2.1f, 75, 45), r = Band(rubs, 3, 5, 2, 7, 70, 40);
            int score = (w * 2 + p + r) / 4;
            string note = score >= 90 ? "떡국떡 200g을 찬물에 한 번, 서로 떨어지게 주물러 씻었어요"
                : w < 100 ? "떡은 200g이에요" : p < 100 ? "찬물에 한 번만 씻어요" : rubs < 3 ? "덜 씻겨 떡끼리 붙어 있어요" : "너무 주물러 떡이 부서졌어요";
            Grade(score, note);
        }

        public override (int, string) Timeout()
        {
            Commit();
            return ((int)phase * 15, "4줌 → 찬물 → 주무르기 → 물 버리기");
        }

        public override void Skip() => S.Grams = 200;

        public override string Measure() => $"떡 {handfuls * 50}g · 찬물 {pours}번 · {rubs}번 주무름";

        public override void Gauges(List<Gauge> list)
        {
            switch (phase)
            {
                case Phase.Weigh:
                    list.Add(Zone("떡국떡 달기", handfuls * 50, 400, 195, 205, $"{handfuls * 50}g", "200g"));
                    break;
                case Phase.Water:
                    list.Add(Zone("찬물 붓기", pours, 3, .9f, 1.1f, $"{pours}번", "한 번"));
                    break;
                case Phase.Rub:
                    list.Add(Zone("주물러 씻기", rubs, 9, 3, 5, $"{rubs}번", "3~5번"));
                    break;
                default:
                    list.Add(Plain("물 따라 버리기", drain, drain > 0 ? "버리는 중" : "버리기"));
                    break;
            }
        }

        public override void Art(PixelCanvas a)
        {
            TteokgukArt.Bag(a, BagAt.x, BagAt.y, 1 - handfuls / 6f);
            bool onScale = phase == Phase.Weigh && move <= 0;
            TteokgukArt.Scale(a, ScaleAt.x, ScaleAt.y, onScale || move > 0 ? handfuls * 50 * (1 - move) : 0,
                onScale && handfuls > 0 ? (System.Action<PixelCanvas>)(c => TteokgukArt.SliceHeap(c, ScaleAt.x, ScaleAt.y - 5, 14, 3, handfuls * 6)) : null);
            float water = phase >= Phase.Water && pours > 0 ? 1 - drain : 0;
            SteelBowl(a, BowlC.x, BowlC.y, 50, 19, 20, c =>
            {
                if (phase >= Phase.Water)
                    TteokgukArt.SliceHeap(c, BowlC.x + (rubs % 2) * 2 - 1, BowlC.y + 2, 30, 9, handfuls * 6, rubs);
                if (water > 0)
                    TangsuyukArt.Soft(c, BowlC.x, BowlC.y + 1, 40 * (.6f + .4f * water), 13 * (.6f + .4f * water), Hex("#cfe6ee"), .45f * water);
            });
            a.Blit(PuddingArt.Jug(pours > 0 ? .2f : .9f, Hex("#cfe6ee")), JugAt.x - 17, JugAt.y - 20);
        }

        public override void ArtTop(PixelCanvas a)
        {
            if (Done)
                return;
            if (move > 0)
            {
                Vector2 p = Vector2.Lerp(ScaleAt + new Vector2(0, -6), BowlC, move) + new Vector2(0, -Mathf.Sin(move * Mathf.PI) * 24);
                TteokgukArt.SliceHeap(a, p.x, p.y, 14, 4, handfuls * 6);
                return;
            }

            if (drain > 0)
            {
                Stream(a, BowlC.x - 52, BowlC.y + 2, BowlC.y + 40, Hex("#cfe6ee"), 3);
                return;
            }

            if (wait > 0)
                return;
            float t = act > 0 ? 1 - act / .4f : 0;
            switch (phase)
            {
                case Phase.Weigh:
                    if (act > 0)
                    {
                        Vector2 p = Vector2.Lerp(BagAt, ScaleAt + new Vector2(0, -10), t) + new Vector2(0, -Mathf.Sin(t * Mathf.PI) * 20);
                        a.Blit(HandDown, p.x - 10, p.y - 20);
                    }
                    else
                        Arrow(a, BagAt.x, BagAt.y - 20);
                    break;
                case Phase.Water:
                    if (act > 0)
                    {
                        a.BlitRotated(PuddingArt.Jug(.6f, Hex("#cfe6ee")), BowlC.x + 10, BowlC.y - 40, -.9f, -2, -2);
                        Stream(a, BowlC.x + 6, BowlC.y - 34, BowlC.y, Hex("#cfe6ee"), 3);
                    }
                    else
                        Arrow(a, JugAt.x, JugAt.y - 26);
                    break;
                case Phase.Rub:
                    a.BlitScaled(HandDown, BowlC.x - 12 + (rubs % 2 == 0 ? -10 : 10) * (act > 0 ? t : 0), BowlC.y - 26, 24, 26);
                    break;
                default:
                    Arrow(a, BowlC.x - 40, BowlC.y - 22);
                    break;
            }
        }
    }

    // ====================================================================== 2. 참기름 · 소고기
    internal sealed class TgBeefGame : TgGame
    {
        private enum Phase { Oil, Beef, Sear }
        private static readonly Vector2 OilAt = new Vector2(274, 86), PlateAt = new Vector2(268, 138);
        private Phase phase;
        private int halves, beef;
        private float cook, act, wait, drop, stir;

        public TgBeefGame(KitchenContext k, TgState s) : base(k, s)
        {
            S.L.Oil = S.L.Beef = S.L.BeefCook = 0;
            S.L.Water = 0;
        }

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
                    S.L.Beef = 1;
                    K.Play(Sfx.Sizzle);
                    Commit();
                }
            }

            if (Done || !active || wait > 0 || drop > 0)
                return;
            if (phase == Phase.Sear)
            {
                cook = Mathf.Min(1.4f, cook + dt * .1f);
                S.L.BeefCook = cook;
                stir += dt * 3;
                if (cook >= 1.4f)
                    Submit();
                return;
            }

            if (Settled(phase == Phase.Oil ? halves * .5f : beef, phase == Phase.Oil ? .45f : .9f))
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
                    if (halves >= 3)
                        return;
                    halves++;
                    S.L.Oil = halves * .5f;
                    K.Play(Sfx.Drip);
                    break;
                case Phase.Beef:
                    if (beef >= 2)
                        return;
                    beef++;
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
            int o = Band(halves * .5f, .45f, .55f, .45f, 1.05f, 70, 40), b = Band(beef, .9f, 1.1f, .9f, 2.1f, 60, 30), c = Band(cook, .5f, .75f, .3f, 1, 65, 35);
            int score = (o + b + c * 2) / 4;
            string note = score >= 90 ? "참기름 0.5큰술에 소고기 100g을 겉면이 익을 때까지 볶았어요"
                : o < 100 ? "참기름은 0.5큰술이에요" : b < 100 ? "소고기는 100g이에요" : cook < .5f ? "고기 겉면이 아직 빨개요" : "너무 오래 볶아 고기가 질겨졌어요";
            Grade(score, note);
        }

        public override (int, string) Timeout()
        {
            Commit();
            return ((int)phase * 20, "참기름 → 소고기 → 겉면이 익으면 누르기");
        }

        public override void Skip()
        {
            S.L.Oil = .5f;
            S.L.Beef = 1;
            S.L.BeefCook = .6f;
        }

        public override string Measure() => phase == Phase.Sear ? $"겉면 익힘 {cook * 100:0}%" : $"참기름 {halves * .5f:0.#}큰술 · 소고기 {beef * 100}g";

        public override void Gauges(List<Gauge> list)
        {
            switch (phase)
            {
                case Phase.Oil:
                    list.Add(Zone("참기름", halves * .5f, 1.5f, .45f, .55f, $"{halves * .5f:0.#}큰술", "0.5큰술"));
                    break;
                case Phase.Beef:
                    list.Add(Zone("소고기 국거리", beef, 3, .9f, 1.1f, $"{beef * 100}g", "100g"));
                    break;
                default:
                    list.Add(Zone("겉면 익히기", cook, 1.4f, .5f, .75f, cook > 1 ? "질겨요" : cook > .75f ? "속까지 익었어요" : cook >= .5f ? "겉면 익음!" : "빨개요", "겉면만"));
                    break;
            }
        }

        public override Callout? Shout => phase == Phase.Sear && cook >= .5f && cook <= .75f ? new Callout("물 부을 때!", "#a8dcb0") : (Callout?)null;

        public override void Art(PixelCanvas a)
        {
            Pot(0, true, a);
            if (phase == Phase.Sear)
                EggplantArt.Fizz(a, PotC.x, Surface(0).y + 2, 30, 8, .6f, K.Time, 4);
            a.Blit(GangDoenjangArt.SesameOil, OilAt.x - 7, OilAt.y - 19);
            EggplantArt.Plate(a, PlateAt.x, PlateAt.y, 26, 12);
            if (beef == 0 || drop > 0 && false)
                for (int i = 0; i < 16; i++)
                    TteokgukArt.BeefBit(a, PlateAt.x - 14 + Hash(i, 3) * 24, PlateAt.y - 6 + Hash(5, i) * 7, 0, i);
        }

        public override void ArtTop(PixelCanvas a)
        {
            if (Done)
                return;
            if (drop > 0)
            {
                Vector2 p = Vector2.Lerp(PlateAt, PotC, drop) + new Vector2(0, -Mathf.Sin(drop * Mathf.PI) * 26);
                for (int i = 0; i < 16; i++)
                    TteokgukArt.BeefBit(a, p.x - 14 + Hash(i, 3) * 24, p.y - 6 + Hash(5, i) * 7, 0, i);
                return;
            }

            if (phase == Phase.Sear)
            {
                float x = PotC.x + Mathf.Cos(stir) * 20, y = Surface(0).y + Mathf.Sin(stir) * 6;
                GangDoenjangArt.WoodSpoon(a, x, y, Mathf.Cos(stir));
                return;
            }

            if (wait > 0)
                return;
            if (phase == Phase.Oil && act > 0)
            {
                a.BlitRotated(GangDoenjangArt.SesameOil, PotC.x + 16, PotC.y - 40, -2.1f, -2, -2);
                Stream(a, PotC.x + 4, PotC.y - 32, Surface(0).y, TteokgukArt.OilC, 1);
                return;
            }

            Arrow(a, phase == Phase.Oil ? OilAt.x : PlateAt.x, phase == Phase.Oil ? OilAt.y - 24 : PlateAt.y - 16);
        }
    }

    // ====================================================================== 3. 물 600ml
    internal sealed class TgWaterGame : TgGame
    {
        private static readonly Vector2 JugAt = new Vector2(272, 120);
        private bool holding;
        private float ml;

        public TgWaterGame(KitchenContext k, TgState s) : base(k, s)
        {
            S.L.Water = 0;
            S.L.Simmer = 0;
        }

        public override void Update(float dt, bool active)
        {
            if (Done || !active)
                return;
            if (holding)
            {
                idle = 0;
                ml = Mathf.Min(1000, ml + dt * 80);
                S.L.Water = ml;
                if (R < dt * 4)
                    K.Play(Sfx.Pour);
                Commit();
            }
            else
                idle += dt;

            if (!holding && Settled(ml, 400))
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
            int score = Band(ml, 580, 620, 520, 680, 70, 40);
            Grade(score, score >= 90 ? $"물 {ml:0}ml를 부었어요" : ml < 580 ? "물이 모자라 국물이 짜져요" : "물이 많아 국물이 싱거워요");
        }

        public override (int, string) Timeout()
        {
            S.L.Water = Mathf.Max(ml, 300);
            Commit();
            return (ml > 300 ? 40 : 10, "누르고 있다가 600ml에서 떼요");
        }

        public override void Skip() => S.L.Water = 600;

        public override string Measure() => $"물 {ml:0}ml";

        public override void Gauges(List<Gauge> list) => list.Add(Zone("물 붓기", ml, 1000, 580, 620, $"{ml:0}ml", "600ml"));

        public override Callout? Shout => ml >= 580 && ml <= 620 ? new Callout("떼기!", "#a8dcb0") : (Callout?)null;

        public override void Art(PixelCanvas a)
        {
            Pot(0, true, a);
            if (!holding)
                a.Blit(PuddingArt.Jug(1 - Mathf.Min(1, ml / 1000f), TteokgukArt.WaterC), JugAt.x - 17, JugAt.y - 20);
        }

        public override void ArtTop(PixelCanvas a)
        {
            if (Done)
                return;
            if (holding)
            {
                a.BlitRotated(PuddingArt.Jug(1 - Mathf.Min(1, ml / 1000f), TteokgukArt.WaterC), PotC.x + 10, PotC.y - 44, -.9f, -2, -2);
                Stream(a, PotC.x + 6, PotC.y - 38, Surface(ml).y, TteokgukArt.WaterC, 3);
            }
            else if (ml < 400)
                Arrow(a, JugAt.x, JugAt.y - 26);
        }
    }

    // ====================================================================== 4. 국간장 · 다진마늘
    internal sealed class TgSeasonGame : TgGame
    {
        private static readonly Vector2 SauceAt = new Vector2(274, 86), GarlicAt = new Vector2(272, 138);
        private bool garlicPhase;
        private int spoons, halves;
        private float act, wait;
        private bool simmerPhase;
        private float simmerMinutes;

        public TgSeasonGame(KitchenContext k, TgState s) : base(k, s)
        {
            S.L.Ganjang = S.L.Garlic = 0;
        }

        public override void Update(float dt, bool active)
        {
            idle += dt;
            act = Mathf.Max(0, act - dt);
            wait = Mathf.Max(0, wait - dt);
            if (!Done && active)
            {
                S.L.Simmer = Mathf.Min(.6f, S.L.Simmer + dt * .03f);
            }

            if (Done || !active || wait > 0)
                return;
            if (simmerPhase)
            {
                simmerMinutes = Mathf.Min(25, simmerMinutes + dt * 1.2f);
                S.L.BeefCook = Mathf.Clamp01(simmerMinutes / 10);
                S.L.Simmer = Mathf.Clamp01(simmerMinutes / 10);
                Commit();
                if (simmerMinutes >= 25) End();
                return;
            }
            if (!garlicPhase && Settled(spoons, .9f))
            {
                garlicPhase = true;
                wait = .45f;
            }
            else if (garlicPhase && Settled(halves * .5f, .45f))
            {
                simmerPhase = true;
                wait = .4f;
            }
        }

        public override void Down(Vector2 p) => Submit();

        public override void Submit()
        {
            if (Done || wait > 0)
                return;
            idle = 0;
            act = .4f;
            if (simmerPhase)
            {
                End();
                return;
            }
            if (!garlicPhase)
            {
                if (spoons >= 3)
                    return;
                spoons++;
                S.L.Ganjang = spoons;
                K.Play(Sfx.Drip);
            }
            else
            {
                if (halves >= 3)
                    return;
                halves++;
                S.L.Garlic = halves * .5f;
                K.Play(Sfx.Plop);
            }

            Commit();
        }

        private void End()
        {
            int g = Band(spoons, .9f, 1.1f, .9f, 2.1f, 65, 35), m = Band(halves * .5f, .45f, .55f, .45f, 1.05f, 70, 40);
            int timeScore = Band(simmerMinutes, 10, 15, 5, 22, 65, 35);
            int score = (g * 2 + m + timeScore * 2) / 5;
            Grade(score, score >= 90 ? "양념한 고기 육수를 더 끓여 익혔어요" : timeScore < 100 ? "고기 육수를 끓이는 시간과 익힘을 확인해요" : "양념 양을 확인해요");
        }

        public override (int, string) Timeout()
        {
            Commit();
            return (garlicPhase ? 40 : 10, "국간장 1큰술 → 다진마늘 0.5큰술");
        }

        public override void Skip()
        {
            S.L.Ganjang = 1;
            S.L.Garlic = .5f;
            S.L.Simmer = .6f;
            S.L.BeefCook = 1;
        }

        public override string Measure() => $"국간장 {spoons}큰술 · 마늘 {halves * .5f:0.#}큰술 · 끓임 {simmerMinutes:0.#}분";

        public override void Gauges(List<Gauge> list)
        {
            if (simmerPhase)
                list.Add(Zone("고기 육수 더 끓이기", simmerMinutes, 25, 10, 15, $"{simmerMinutes:0.#}분", "10~15분"));
            else if (!garlicPhase)
                list.Add(Zone("국간장", spoons, 3, .9f, 1.1f, $"{spoons}큰술", "1큰술"));
            else
                list.Add(Zone("다진마늘", halves * .5f, 1.5f, .45f, .55f, $"{halves * .5f:0.#}큰술", "0.5큰술"));
        }

        public override void Art(PixelCanvas a)
        {
            Pot(.15f, true, a);
            a.Blit(TteokgukArt.Ganjang, SauceAt.x - 7, SauceAt.y - 20);
            GangDoenjangArt.GarlicDish(a, GarlicAt.x, GarlicAt.y, halves > 0 ? 0 : 1);
        }

        public override void ArtTop(PixelCanvas a)
        {
            if (Done || wait > 0)
                return;
            if (simmerPhase)
            {
                TacoGame.Clock(a, 38, 78, simmerMinutes);
                return;
            }
            float t = act > 0 ? 1 - act / .4f : 0;
            Vector2 from = garlicPhase ? GarlicAt : SauceAt;
            if (act > 0)
            {
                Vector2 p = Vector2.Lerp(from + new Vector2(-6, -4), Surface(S.L.Water) + new Vector2(-6, -10), t) + new Vector2(0, -Mathf.Sin(t * Mathf.PI) * 18);
                DongpoArt.Spoon(a, p.x, p.y, garlicPhase ? TteokgukArt.GarlicC : Hex("#4a2810"), t > .8f ? 1 : 0);
            }
            else
                Arrow(a, from.x, from.y - (garlicPhase ? 14 : 26));
        }
    }

    // ====================================================================== 5. 끓으면 떡 · 떠오를 때까지
    internal sealed class TgTteokGame : TgGame
    {
        private enum Phase { Boil, Rise }
        private static readonly Vector2 BowlAt = new Vector2(270, 136);
        private Phase phase;
        private float heat, rise, fly, act;

        public TgTteokGame(KitchenContext k, TgState s) : base(k, s)
        {
            S.L.Tteok = S.L.Rise = 0;
        }

        public override void Update(float dt, bool active)
        {
            act = Mathf.Max(0, act - dt);
            if (fly > 0)
            {
                fly = Mathf.Min(1, fly + dt * 2.4f);
                if (fly >= 1)
                {
                    fly = 0;
                    S.L.Tteok = 1;
                    phase = Phase.Rise;
                    K.Play(Sfx.Plop);
                }

                return;
            }

            if (Done || !active)
                return;
            S.L.Simmer = Mathf.Min(1, S.L.Simmer + dt * .03f);
            if (phase == Phase.Boil)
            {
                heat = Mathf.Min(1.6f, heat + dt * .1f);
                if (heat >= 1.6f)
                    Submit();
            }
            else
            {
                rise = Mathf.Min(1.5f, rise + dt * .09f);
                S.L.Rise = Mathf.Clamp01((rise - .3f) / .65f);
                if (rise >= 1.5f)
                    Submit();
            }

            Commit();
        }

        public override void Down(Vector2 p) => Submit();

        public override void Submit()
        {
            if (Done || fly > 0)
                return;
            act = .4f;
            if (phase == Phase.Boil)
            {
                fly = .01f;
                K.Play(Sfx.Tick);
            }
            else
                End();
        }

        private void End()
        {
            int h = Band(heat, 1, 1.25f, .8f, 1.45f, 65, 35), r = Band(rise, .9f, 1.1f, .7f, 1.3f, 65, 35);
            int score = (h + r * 2) / 3;
            string note = score >= 90 ? "국물이 끓을 때 떡을 넣고, 떡이 떠오르자 바로 다음으로 넘어갔어요"
                : h < 100 ? heat < 1 ? "끓기 전에 떡을 넣어 떡이 풀어졌어요" : "너무 오래 끓여 국물이 졸았어요" : rise < .9f ? "떡이 아직 딱딱해요" : "떡이 퍼졌어요";
            Grade(score, note);
        }

        public override (int, string) Timeout()
        {
            S.L.Tteok = 1;
            Commit();
            return (phase == Phase.Rise ? 40 : 10, "끓으면 떡 넣기 → 떠오르면 누르기");
        }

        public override void Skip()
        {
            S.L.Tteok = 1;
            S.L.Rise = 1;
            S.L.Simmer = 1;
        }

        public override string Measure() => phase == Phase.Boil ? "국물 데우는 중" : $"떡 {S.L.Rise * 100:0}% 떠오름";

        public override void Gauges(List<Gauge> list)
        {
            if (phase == Phase.Boil)
                list.Add(Zone("국물 끓이기", heat, 1.6f, 1, 1.25f, heat >= 1.25f ? "졸아요" : heat >= 1 ? "끓어요!" : heat > .7f ? "김이 나요" : "데우는 중", "끓을 때"));
            else
                list.Add(Zone("떡이 떠오를 때까지", rise, 1.5f, .9f, 1.1f, rise > 1.1f ? "퍼져요" : rise >= .9f ? "떠올랐어요!" : rise > .5f ? "떠오르는 중" : "가라앉아 있어요", "떠오르면"));
        }

        public override Callout? Shout =>
            phase == Phase.Boil && heat >= 1 && heat <= 1.25f ? new Callout("떡 넣기!", "#a8dcb0")
            : phase == Phase.Rise && rise >= .9f && rise <= 1.1f ? new Callout("떠올랐어요!", "#a8dcb0") : (Callout?)null;

        public override void Art(PixelCanvas a)
        {
            float boil = phase == Phase.Boil ? Mathf.Clamp01((heat - .6f) * 2.5f) : .8f;
            Pot(boil, true, a);
            SteelBowl(a, BowlAt.x, BowlAt.y, 26, 10, 9, S.L.Tteok > 0 || fly > 0 ? null : (System.Action<PixelCanvas>)(c => TteokgukArt.SliceHeap(c, BowlAt.x, BowlAt.y, 15, 4, 18)));
        }

        public override void ArtTop(PixelCanvas a)
        {
            if (Done)
                return;
            if (fly > 0)
            {
                Vector2 p = Vector2.Lerp(BowlAt, Surface(S.L.Water), fly) + new Vector2(0, -Mathf.Sin(fly * Mathf.PI) * 26);
                TteokgukArt.SliceHeap(a, p.x, p.y, 14, 4, 18);
            }
        }
    }

    // ====================================================================== 6. 계란 둘러 넣고 한두 번
    internal sealed class TgEggGame : TgGame
    {
        private static readonly Vector2 DishAt = new Vector2(272, 136);
        private bool holding, stirPhase;
        private int stirs;
        private float egg, angle, swirl;

        public TgEggGame(KitchenContext k, TgState s) : base(k, s)
        {
            S.L.Egg = S.L.EggStir = 0;
        }

        public override void Update(float dt, bool active)
        {
            swirl = Mathf.Max(0, swirl - dt);
            if (Done || !active)
                return;
            if (!stirPhase)
            {
                if (holding && egg < 1)
                {
                    idle = 0;
                    egg = Mathf.Min(1, egg + dt * .4f);
                    angle += dt * 2.5f;
                    S.L.Egg = egg;
                    if (R < dt * 3)
                        K.Play(Sfx.Pour);
                    Commit();
                }
                else
                {
                    idle += dt;
                    // Let go near the end and the last of the egg runs off the dish by itself.
                    if (!holding && egg >= .9f && egg < 1)
                    {
                        egg = Mathf.Min(1, egg + dt * .4f);
                        angle += dt * 2.5f;
                        S.L.Egg = egg;
                        Commit();
                    }
                }

                if (egg >= 1 && !holding)
                    stirPhase = true;
                return;
            }

            idle += dt;
            if (Settled(stirs, .9f))
                End();
        }

        public override void Down(Vector2 p)
        {
            if (Done)
                return;
            if (!stirPhase)
            {
                holding = true;
                return;
            }

            // Every press while stirring is one big stir (taken at once, so a press is never lost).
            idle = 0;
            stirs++;
            swirl = .5f;
            S.L.EggStir = stirs;
            K.Play(Sfx.Stir);
            Commit();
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
            int score = stirs >= 1 && stirs <= 2 ? 100 : stirs == 3 ? 70 : 40;
            Grade(score, score >= 90 ? $"계란을 둘러 넣고 {stirs}번만 크게 저어 결이 살았어요" : stirs > 2 ? "너무 저어 국물이 탁해졌어요" : "한 번은 크게 저어요");
        }

        public override (int, string) Timeout()
        {
            S.L.Egg = 1;
            Commit();
            return (stirPhase ? 50 : 10, "누르고 있다가 다 부으면 떼고, 1~2번 젓기");
        }

        public override void Skip()
        {
            S.L.Egg = 1;
            S.L.EggStir = 1;
        }

        public override string Measure() => stirPhase ? $"{stirs}번 저음" : $"계란 {egg * 100:0}% 부음";

        public override void Gauges(List<Gauge> list)
        {
            if (!stirPhase)
                list.Add(Zone("계란 둘러 붓기", egg * 100, 110, 90, 100, egg >= 1 ? "다 부었어요" : $"{egg * 100:0}%", "거의 다 부으면 떼기"));
            else
                list.Add(Zone("크게 젓기", stirs, 4, .9f, 2.1f, $"{stirs}번", "한두 번"));
        }

        public override void Art(PixelCanvas a)
        {
            Pot(.6f, true, a);
            TteokgukArt.EggDish(a, DishAt.x, DishAt.y, 1 - egg, K.Time);
        }

        public override void ArtTop(PixelCanvas a)
        {
            if (Done)
                return;
            Vector2 sf = Surface(S.L.Water);
            if (stirPhase)
            {
                float t = K.Time * 3 + (swirl > 0 ? swirl * 6 : 0);
                if (swirl > 0)
                    GangDoenjangArt.WoodSpoon(a, sf.x + Mathf.Cos(t) * 26, sf.y + Mathf.Sin(t) * 8, Mathf.Cos(t));
                else if (stirs == 0)
                    Arrow(a, sf.x, sf.y - 24);
                return;
            }

            if (egg > 0 && egg < 1 && (holding || egg >= .9f))
            {
                // The egg dish going round the pot, pouring a thin stream.
                float x = sf.x + Mathf.Cos(angle) * 30, y = sf.y + Mathf.Sin(angle) * 10;
                Stream(a, x, y - 26, y, TteokgukArt.YolkC, 1);
                a.Ellipse(x + 4, y - 28, 10, 4, KitchenArt.Out);
                a.Ellipse(x + 4, y - 28.5f, 9, 3, Hex("#f8f4ec"));
                a.Ellipse(x + 3, y - 28, 6, 2, TteokgukArt.YolkC);
            }
            else if (egg < 1)
                Arrow(a, DishAt.x, DishAt.y - 14);
        }
    }

    // ====================================================================== 7. 대파 · 소금
    internal sealed class TgPaGame : TgGame
    {
        private static readonly Vector2 DishAt = new Vector2(270, 136), SaltAt = new Vector2(274, 88);
        private bool saltPhase;
        private int pa, pinches;
        private float act, wait;

        public TgPaGame(KitchenContext k, TgState s) : base(k, s)
        {
            S.L.Pa = 0;
        }

        public override void Update(float dt, bool active)
        {
            idle += dt;
            act = Mathf.Max(0, act - dt);
            wait = Mathf.Max(0, wait - dt);
            if (Done || !active || wait > 0)
                return;
            if (!saltPhase && Settled(pa, .9f))
            {
                saltPhase = true;
                wait = .45f;
            }
            else if (saltPhase && Settled(pinches, 1.9f))
                End();
        }

        public override void Down(Vector2 p) => Submit();

        public override void Submit()
        {
            if (Done || wait > 0)
                return;
            idle = 0;
            act = .4f;
            Vector2 sf = Surface(S.L.Water);
            if (!saltPhase)
            {
                if (pa >= 3)
                    return;
                pa++;
                S.L.Pa = pa;
                K.Play(Sfx.Salt);
                Toss(DishAt + new Vector2(0, -8), sf, OchazukeArt.ScallionC, 12, 40);
            }
            else
            {
                if (pinches >= 5)
                    return;
                pinches++;
                K.Play(Sfx.Salt);
                Toss(SaltAt + new Vector2(0, -6), sf, Hex("#ffffff"), 8, 20);
            }

            Commit();
        }

        private void End()
        {
            int p = Band(pa, .9f, 1.1f, .9f, 2.1f, 70, 40), s = Band(pinches, 1.9f, 2.1f, .9f, 3.1f, 65, 35);
            int score = (p + s * 2) / 3;
            Grade(score, score >= 90 ? "대파 한 줌을 넣고 소금 2꼬집으로 간을 맞췄어요" : p < 100 ? "대파는 한 줌이에요" : pinches < 2 ? "간이 싱거워요" : "간이 짜요");
        }

        public override (int, string) Timeout()
        {
            Commit();
            return (saltPhase ? 40 : 10, "대파 한 줌 → 소금 2꼬집");
        }

        public override void Skip() => S.L.Pa = 1;

        public override string Measure() => $"대파 {pa}줌 · 소금 {pinches}꼬집";

        public override void Gauges(List<Gauge> list)
        {
            if (!saltPhase)
                list.Add(Zone("대파", pa, 3, .9f, 1.1f, $"{pa}줌", "한 줌"));
            else
                list.Add(Zone("소금으로 간", pinches, 5, 1.9f, 2.1f, pinches < 2 ? "싱거워요" : pinches == 2 ? "딱 좋아요" : "짜요", "2꼬집"));
        }

        public override void Art(PixelCanvas a)
        {
            Pot(.5f, true, a);
            GangDoenjangArt.PaDish(a, DishAt.x, DishAt.y, pa == 0, false);
            a.Blit(JokbalTacoArt.Salt, SaltAt.x - 13, SaltAt.y - 8);
        }

        public override void ArtTop(PixelCanvas a)
        {
            if (Done || wait > 0)
                return;
            float t = act > 0 ? 1 - act / .4f : 0;
            Vector2 sf = Surface(S.L.Water);
            if (act > 0)
                a.Blit(HandDown, sf.x - 10, sf.y - 44 + t * 6);
            else
                Arrow(a, saltPhase ? SaltAt.x : DishAt.x, (saltPhase ? SaltAt.y : DishAt.y) - 14);
        }
    }

    // ====================================================================== 8. 그릇 · 김가루
    internal sealed class TgServeGame : TgGame
    {
        private static readonly Vector2 PanAt = new Vector2(54, 100), BowlC = new Vector2(188, 88), GimAt = new Vector2(278, 140);
        private bool gimPhase;
        private int scoops, gim;
        private float act, wait;

        public TgServeGame(KitchenContext k, TgState s) : base(k, s)
        {
            S.L.Gim = 0;
        }

        public override void Update(float dt, bool active)
        {
            idle += dt;
            act = Mathf.Max(0, act - dt);
            wait = Mathf.Max(0, wait - dt);
            if (Done || !active || wait > 0)
                return;
            if (!gimPhase && Settled(scoops, 2.9f))
            {
                gimPhase = true;
                wait = .45f;
            }
            else if (gimPhase && Settled(gim, .9f))
                End();
        }

        public override void Down(Vector2 p) => Submit();

        public override void Submit()
        {
            if (Done || wait > 0)
                return;
            idle = 0;
            act = .45f;
            if (!gimPhase)
            {
                if (scoops >= 5)
                    return;
                scoops++;
                K.Play(Sfx.Pour);
            }
            else
            {
                if (gim >= 3)
                    return;
                gim++;
                S.L.Gim = gim;
                K.Play(Sfx.Salt);
                Toss(GimAt + new Vector2(0, -8), BowlC + new Vector2(0, -2), Hex("#1e2a1a"), 14, 20);
            }

            Commit();
        }

        private void End()
        {
            int sc = Band(scoops, 2.9f, 3.1f, 1.9f, 4.1f, 70, 40), g = Band(gim, .9f, 1.1f, .9f, 2.1f, 70, 40);
            int score = (sc * 2 + g) / 3;
            Grade(score, score >= 90 ? "놋그릇에 국자로 세 번 담고 김가루를 올렸어요" : sc < 100 ? scoops < 3 ? "한 그릇이 덜 찼어요" : "그릇에 넘치게 담았어요" : "김가루는 한 꼬집이에요");
        }

        public override (int, string) Timeout()
        {
            Commit();
            return (gimPhase ? 50 : 10, "국자 3번 → 김가루");
        }

        public override void Skip() => S.L.Gim = 1;

        public override string Measure() => $"국자 {scoops}번 · 김가루 {gim}꼬집";

        public override void Gauges(List<Gauge> list)
        {
            if (!gimPhase)
                list.Add(Zone("국자로 담기", scoops, 5, 2.9f, 3.1f, $"{scoops}국자", "3국자"));
            else
                list.Add(Zone("김가루", gim, 3, .9f, 1.1f, $"{gim}꼬집", "한 꼬집"));
        }

        public override void Art(PixelCanvas a)
        {
            PuddingArt.Saucepan(a, PanAt.x, PanAt.y, 38, 16, 22, Hex("#000000"), 0, 0, K.Time);
            TgLook pan = S.L;
            pan.Water = 600 * (1 - scoops * .2f);
            pan.Gim = 0;
            TteokgukArt.Soup(a, PanAt.x, PanAt.y + 3 + scoops, 30 - scoops * 2, 11 - scoops * .6f, pan, 0, K.Time, Mathf.Max(.2f, .6f - scoops * .12f));
            Served(a, S.L, BowlC.x, BowlC.y, 56, 21, 26, scoops / 3f, K.Time);
            SpamMayoArt.Gim(a, GimAt.x, GimAt.y - 2, 10, 4, gim > 0 ? .3f : 1);
            EggplantArt.Plate(a, GimAt.x, GimAt.y + 2, 18, 8);
            SpamMayoArt.Gim(a, GimAt.x, GimAt.y, 12, 4, gim > 0 ? .3f : 1);
        }

        public override void ArtTop(PixelCanvas a)
        {
            if (Done || wait > 0)
                return;
            float t = act > 0 ? 1 - act / .45f : 0;
            if (!gimPhase)
            {
                // The ladle carrying soup from the pot to the bowl.
                Vector2 p = Vector2.Lerp(PanAt, BowlC, t) + new Vector2(0, -Mathf.Sin(t * Mathf.PI) * 24 - 6);
                a.Ellipse(p.x, p.y, 8, 4, KitchenArt.Out);
                a.Ellipse(p.x, p.y - .5f, 7, 3, KitchenArt.Steel[3]);
                if (act > 0 && t < .9f)
                    a.Ellipse(p.x, p.y - .5f, 5, 2, TteokgukArt.BrothColor(S.L));
                for (int k = 0; k < 24; k++)
                    a.FillRect(Mathf.Round(p.x + 6 + k * .6f), Mathf.Round(p.y - 2 - k * .9f), 2, 1, k == 0 ? KitchenArt.Out : KitchenArt.Steel[4]);
                if (act <= 0 && scoops == 0)
                    Arrow(a, PanAt.x, PanAt.y - 22);
            }
            else if (act > 0)
                a.Blit(HandDown, BowlC.x - 10, BowlC.y - 40 + t * 6);
            else
                Arrow(a, GimAt.x, GimAt.y - 14);
        }
    }
}
