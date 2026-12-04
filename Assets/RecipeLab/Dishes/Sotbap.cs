using System.Collections.Generic;
using UnityEngine;
using static FantasyClinaryArk.Px;

namespace FantasyClinaryArk
{
    /// <summary>
    /// One A16 소고기 솥밥 as it is being made. The source gives 쌀 1컵, 소고기 150g, 물 180ml, 버터 10g, 진간장 1 · 맛술 1 ·
    /// 설탕 0.5 · 다진마늘 0.5큰술, 20~30분 불리기, 10분 재우기, 센불 → 약불 10분 → 고기 올려 5분 → 10분 뜸. Decided here:
    /// '깨끗하게 씻어' = 물이 맑아지도록 3번 헹굼, '겉면만 가볍게' = 회갈색이 돌 때, 쪽파 한 줌, 참기름 '조금' = 1작은술,
    /// '잘 섞어' = 4~6번 뒤적이기.
    /// </summary>
    internal sealed class SbState
    {
        public SbLook L = Full();
        public float SoakMin = 25, RestMin = 10, CookMin = 10, BeefMin = 5, SteamMin = 10;
        public System.Action Changed;

        public static SbLook Full() => new SbLook
        {
            Rice = 1, Clean = 1, Soak = 1, Water = 180, Cook = 1, Glaze = 1, Sear = .55f, BeefOn = 1, Butter = 10, Melt = 1, Pa = 1, Sesame = 1, Mix = 1
        };

        public void Reset()
        {
            L = new SbLook();
            SoakMin = RestMin = CookMin = BeefMin = SteamMin = 0;
            Changed?.Invoke();
        }

        /// <summary>The result card's one line: the few amounts that make this dish. It has to fit the card (the sim measures it).</summary>
        public string Summary() =>
            $"불림 {SoakMin:0}분 · 물 {L.Water:0}ml · 약불 {CookMin:0}분 · 뜸 {SteamMin:0}분";
    }

    internal static class Sotbap
    {
        public static PotatoKitchen.CustomCourse Course(Recipe recipe)
        {
            var s = new SbState();
            var course = new PotatoKitchen.CustomCourse
            {
                Dish = "소고기 솥밥",
                Stage = recipe.Id,
                FinishLabel = "완성된 솥밥 보기",
                GoodLine = "밥알이 하나하나 살아 있고 바닥 누룽지가 고소해. 고기는 양념이 배서 부드럽고!",
                BadLine = "음… 밥이 질거나 설익었어. 물은 180ml, 약불 10분에 고기 올려 5분, 뜸 10분!",
            };
            s.Changed = () => course.Measure = s.Summary();
            course.Reset = s.Reset;
            course.DrawResult = (art, k) =>
            {
                SbGame.Served(art, s.L, 92, 78, 42, 16, 28);
                k.Parts.Draw(art);
            };
            course.Steps = new[]
            {
                new PotatoKitchen.StepDef
                {
                    Name = "쌀 씻어 20~30분 불려 물기 빼기", Time = 60, Demo = PotatoKitchen.Demo.Tap,
                    Make = k => new SbRiceGame(k, s),
                    Desc = "마른 쌀 180ml컵 한 컵(약150g)을 볼에 담고 물을 부어 헹궈요. '깨끗하게'는 물이 맑아질 때까지 3번 헹구는 것으로 정했어요. 20~30분 불린 뒤 물을 따라 버려요.",
                    Hint = "쌀 1컵 → 3번 헹구기 → 20~30분에 누르기 → 물 빼기", Clue = "원문 1 · 쌀을 깨끗하게 씻어 20~30분 정도 불린 뒤 물기를 뺍니다"
                },
                new PotatoKitchen.StepDef
                {
                    Name = "소고기 양념해 10분 재우기", Time = 60, Demo = PotatoKitchen.Demo.Tap,
                    Make = k => new SbMarinadeGame(k, s),
                    Desc = "소고기 150g에 진간장 1큰술, 맛술 1큰술, 설탕 0.5큰술, 다진마늘 0.5큰술을 넣고 10분쯤 재워요.",
                    Hint = "진간장 1 → 맛술 1 → 설탕 0.5 → 마늘 0.5 → 10분에 누르기", Clue = "원문 2 · 소고기에 진간장, 맛술, 설탕, 다진마늘을 넣어 10분 정도 재웁니다"
                },
                new PotatoKitchen.StepDef
                {
                    Name = "버터에 고기 겉면만 볶아 빼두기", Time = 50, Stove = true, Demo = PotatoKitchen.Demo.Tap,
                    Make = k => new SbSearGame(k, s),
                    Desc = "솥에 버터 10g을 녹이고 소고기를 넣어 겉면만 가볍게 볶은 뒤 눌러서 접시에 빼 둬요. 속까지 익히면 나중에 질겨져요.",
                    Hint = "버터 10g → 녹으면 소고기 → 겉면만 익으면 누르기", Clue = "원문 3 · 솥에 버터를 녹이고 소고기를 겉면만 가볍게 볶은 뒤 따로 빼둡니다"
                },
                new PotatoKitchen.StepDef
                {
                    Name = "쌀과 물 180ml 넣고 센불", Time = 40, Stove = true, Demo = PotatoKitchen.Demo.Hold,
                    Make = k => new SbWaterGame(k, s),
                    Desc = "같은 솥에 불린 쌀을 넣고, 누르고 있는 동안 물을 부어 180ml에서 떼요. 불은 센불이에요.",
                    Hint = "누르고 있기(쌀 넣고 물 붓기) → 180ml에서 떼기", Clue = "원문 4 · 같은 솥에 쌀과 물 180ml를 넣고 센불로 끓입니다"
                },
                new PotatoKitchen.StepDef
                {
                    Name = "끓으면 약불 · 뚜껑 닫고 10분", Time = 60, Stove = true, Demo = PotatoKitchen.Demo.Tap,
                    Make = k => new SbCookGame(k, s),
                    Desc = "끓기 시작하면 눌러서 약불로 줄이고 뚜껑을 닫아요. 10분쯤 지나면 다시 눌러요.",
                    Hint = "끓기 시작하면 누르기 → 10분에 누르기", Clue = "원문 5 · 끓기 시작하면 약불로 줄여 뚜껑을 닫고 10분 정도 익힙니다"
                },
                new PotatoKitchen.StepDef
                {
                    Name = "고기 올리고 다시 5분", Time = 50, Stove = true, Demo = PotatoKitchen.Demo.Tap,
                    Make = k => new SbBeefOnGame(k, s),
                    Desc = "뚜껑을 열고 빼 둔 소고기를 밥 위에 올린 뒤 다시 뚜껑을 닫아요. 5분쯤 지나면 눌러요.",
                    Hint = "고기 올리기 → 5분에 누르기", Clue = "원문 6 · 소고기를 밥 위에 올리고 다시 뚜껑을 닫아 5분 정도 더 익힙니다"
                },
                new PotatoKitchen.StepDef
                {
                    Name = "불 끄고 10분 뜸", Time = 50, Stove = true, Demo = PotatoKitchen.Demo.Tap,
                    Make = k => new SbRestGame(k, s),
                    Desc = "불을 끄고 뚜껑을 덮은 채 10분 뜸을 들여요. 중간에 열지 말고, 10분이 되면 눌러요.",
                    Hint = "불 끄기 → 10분에 누르기", Clue = "원문 7 · 불을 끄고 10분 뜸을 들입니다"
                },
                new PotatoKitchen.StepDef
                {
                    Name = "쪽파 · 참기름 올려 섞기", Time = 40, Demo = PotatoKitchen.Demo.Tap,
                    Make = k => new SbMixGame(k, s),
                    Desc = "뚜껑을 열고 송송 썬 쪽파와 참기름을 조금 올려 잘 섞어요. 쪽파는 한 줌, 참기름 '조금'은 1작은술, 섞기는 바닥 누룽지까지 4~6번으로 정했어요.",
                    Hint = "쪽파 1줌 → 참기름 1작은술 → 4~6번 섞기", Clue = "원문 8 · 쪽파와 참기름을 조금 올린 뒤 잘 섞어 먹습니다"
                }
            };
            course.Measure = s.Summary();
            return course;
        }
    }

    // ====================================================================== shared
    internal abstract class SbGame : LabGame
    {
        protected readonly SbState S;
        protected static readonly Vector2 PotC = new Vector2(146, 82), KnobAt = new Vector2(30, 150), ClockAt = new Vector2(40, 82);
        protected const float Rx = 44, Ry = 17, Depth = 30;

        protected SbGame(KitchenContext k, SbState s) : base(k) => S = s;

        protected override void Commit() => S.Changed?.Invoke();

        protected static Vector2 Mid => PotC + new Vector2(0, 1);

        /// <summary>The 솥 on the burner, with or without its lid.</summary>
        protected void Pot(PixelCanvas a, bool fire, float boil, float lid = 0, float lidLift = 0, bool searOnly = false)
        {
            PuddingArt.Burner(a, PotC.x, PotC.y + 30, Rx - 4, Ry - 3, fire, K.Time);
            SotbapArt.Pot(a, PotC.x, PotC.y, Rx, Ry, Depth, c => SotbapArt.Inside(c, PotC.x, PotC.y + 1, Rx - 3, Ry - 2.5f, S.L, boil, K.Time, searOnly));
            if (lid > 0)
                SotbapArt.Lid(a, PotC.x, PotC.y - 1, Rx + 2, Ry + 1, lidLift + (1 - lid) * 30);
        }

        /// <summary>The finished 솥 on a wooden trivet, lid off.</summary>
        public static void Served(PixelCanvas a, SbLook l, float cx, float cy, float rx, float ry, float depth)
        {
            a.Ellipse(cx + 4, cy + depth + 6, rx + 14, ry + 6, Rgba(0, 0, 0, .3f));
            a.Ellipse(cx, cy + depth + 3, rx + 13, ry + 5, KitchenArt.Out);
            a.Ellipse(cx, cy + depth + 2, rx + 12, ry + 4, Sh(KitchenArt.Wood, .55f, 0, 0));
            a.Ellipse(cx, cy + depth + 1, rx + 9, ry + 2, Sh(KitchenArt.Wood, .68f, 0, 0));
            SotbapArt.Pot(a, cx, cy, rx, ry, depth, c => SotbapArt.Inside(c, cx, cy + 1, rx - 3, ry - 2.5f, l, 0, 0));
        }

        protected static void Stream(PixelCanvas a, float x, float y0, float y1, Color32 c, float w = 2)
        {
            for (float y = y0; y < y1; y++)
            {
                a.FillRect(Mathf.Round(x) - 1, y, w + 2, 1, KitchenArt.Out, .35f);
                a.FillRect(Mathf.Round(x), y, w, 1, c);
            }
        }

        /// <summary>Wisps of steam from round the lid while it cooks.</summary>
        protected void LidSteam(PixelCanvas a, float heat)
        {
            JokbalTacoArt.Steam(a, PotC.x - 30, PotC.y - 10, 18, heat, K.Time);
            JokbalTacoArt.Steam(a, PotC.x + 30, PotC.y - 8, 18, heat * .8f, K.Time + 1.3f);
        }
    }

    /// <summary>A minute counter that runs by itself; pressing inside the window moves on.</summary>
    internal abstract class SbTimedGame : SbGame
    {
        protected float minutes;

        protected SbTimedGame(KitchenContext k, SbState s) : base(k, s) { }

        protected Gauge Clock(string label, float max, float lo, float hi, string zoneText) =>
            Zone(label, minutes, max, lo, hi, $"{minutes:0}분", zoneText);
    }

    // ====================================================================== 1. 쌀 씻어 불리기
    internal sealed class SbRiceGame : SbGame
    {
        private enum Phase { Cup, Rinse, Soak, Drain }
        private static readonly Vector2 CupAt = new Vector2(60, 112), BowlC = new Vector2(166, 102), JugAt = new Vector2(280, 140), ClockHere = new Vector2(278, 78);
        private Phase phase;
        private int cups, rinses;
        private float act, wait, minutes, drain, swish;

        public SbRiceGame(KitchenContext k, SbState s) : base(k, s)
        {
            S.L = new SbLook();
            S.SoakMin = 0;
        }

        public override void Update(float dt, bool active)
        {
            idle += dt;
            act = Mathf.Max(0, act - dt);
            wait = Mathf.Max(0, wait - dt);
            swish = Mathf.Max(0, swish - dt);
            if (drain > 0)
            {
                drain = Mathf.Min(1, drain + dt * 1.5f);
                if (drain >= 1)
                    End();
                return;
            }

            if (Done || !active || wait > 0)
                return;
            switch (phase)
            {
                case Phase.Cup when Settled(cups, .9f):
                    phase = Phase.Rinse;
                    wait = .45f;
                    break;
                case Phase.Rinse when Settled(rinses, 2.9f):
                    phase = Phase.Soak;
                    wait = .45f;
                    break;
                case Phase.Soak:
                    minutes = Mathf.Min(45, minutes + dt * 2.5f);
                    S.SoakMin = minutes;
                    S.L.Soak = Mathf.Clamp01(minutes / 25f);
                    Commit();
                    if (minutes >= 45)
                        Submit();
                    break;
            }
        }

        public override void Down(Vector2 p) => Submit();

        public override void Submit()
        {
            if (Done || wait > 0 || drain > 0)
                return;
            idle = 0;
            act = .45f;
            switch (phase)
            {
                case Phase.Cup:
                    if (cups >= 3)
                        return;
                    cups++;
                    S.L.Rice = 1;
                    K.Play(Sfx.Pour);
                    break;
                case Phase.Rinse:
                    if (rinses >= 6)
                        return;
                    rinses++;
                    swish = .8f;
                    S.L.Clean = Mathf.Clamp01(rinses / 3f);
                    K.Play(Sfx.Pour);
                    break;
                case Phase.Soak:
                    phase = Phase.Drain;
                    wait = .45f;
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
            int c = Band(cups, .9f, 1.1f, .9f, 2.1f, 60, 30), r = Band(rinses, 2.9f, 3.1f, 1.9f, 4.1f, 70, 40), m = Band(minutes, 20, 30, 14, 38, 65, 35);
            int score = (c + r + m * 2) / 4;
            string note = score >= 90 ? $"쌀 1컵을 물이 맑아지도록 3번 헹구고 {minutes:0}분 불렸어요"
                : c < 100 ? "쌀은 1컵이에요" : r < 100 ? rinses < 3 ? "뿌연 물이 남았어요" : "너무 씻어 쌀이 부서졌어요" : minutes < 20 ? "덜 불어 쌀 속이 딱딱해요" : "너무 불어 밥이 질어져요";
            Grade(score, note);
        }

        public override (int, string) Timeout()
        {
            S.L.Rice = 1;
            Commit();
            return ((int)phase * 15, "쌀 1컵 → 3번 헹구기 → 20~30분 → 물 빼기");
        }

        public override void Skip()
        {
            S.L.Rice = 1;
            S.L.Clean = 1;
            S.L.Soak = 1;
            S.SoakMin = 25;
        }

        public override string Measure() => phase >= Phase.Soak ? $"불린 지 {minutes:0}분" : $"쌀 {cups}컵 · {rinses}번 헹굼";

        public override void Gauges(List<Gauge> list)
        {
            switch (phase)
            {
                case Phase.Cup:
                    list.Add(Zone("쌀", cups, 3, .9f, 1.1f, $"{cups}컵", "1컵"));
                    break;
                case Phase.Rinse:
                    list.Add(Zone("헹구기", rinses, 6, 2.9f, 3.1f, rinses >= 3 ? $"{rinses}번 · 맑아요" : $"{rinses}번 · 뿌예요", "맑아질 때까지 3번"));
                    break;
                case Phase.Soak:
                    list.Add(Zone("불리기", minutes, 45, 20, 30, $"{minutes:0}분", "20~30분"));
                    break;
                default:
                    list.Add(Plain("물기 빼기", drain, drain > 0 ? "따라 버리는 중" : "따라 버리기"));
                    break;
            }
        }

        public override Callout? Shout => phase == Phase.Soak && minutes >= 20 && minutes <= 30 ? new Callout("다 불었어요!", "#a8dcb0") : (Callout?)null;

        public override void Art(PixelCanvas a)
        {
            SotbapArt.RiceCup(a, CupAt.x, CupAt.y, cups > 0 ? 0 : 1);
            float milky = phase == Phase.Rinse ? Mathf.Clamp01(1 - rinses / 3f) * (swish > 0 ? 1 : .6f) : 0;
            float water = phase == Phase.Cup ? 0 : phase == Phase.Rinse ? (swish > .2f ? 1 : 0) : 1 - drain;
            SteelBowl(a, BowlC.x, BowlC.y, 44, 17, 20, c =>
            {
                if (cups > 0)
                {
                    Color32 rice = Mix(SotbapArt.RawRice, SotbapArt.SoakRice, S.L.Soak);
                    SotbapArt.Grains(c, BowlC.x + (swish > 0 ? Mathf.Sin(K.Time * 20) : 0), BowlC.y + 3, 28, 9, rice, 2);
                }

                if (water > 0)
                    TangsuyukArt.Soft(c, BowlC.x, BowlC.y + 1, 36, 12, Mix(SotbapArt.WaterC, SotbapArt.Milky, milky), (.3f + milky * .5f) * water);
            });
            a.Blit(PuddingArt.Jug(phase >= Phase.Soak ? .2f : .9f - rinses * .1f, SotbapArt.WaterC), JugAt.x - 17, JugAt.y - 20);
            if (phase >= Phase.Soak)
                TacoGame.Clock(a, ClockHere.x, ClockHere.y, minutes);
        }

        public override void ArtTop(PixelCanvas a)
        {
            if (Done)
                return;
            if (drain > 0)
            {
                Stream(a, BowlC.x - 46, BowlC.y + 2, BowlC.y + 40, SotbapArt.WaterC, 3);
                return;
            }

            if (wait > 0)
                return;
            float t = act > 0 ? 1 - act / .45f : 0;
            switch (phase)
            {
                case Phase.Cup:
                    if (act > 0)
                    {
                        Vector2 p = Vector2.Lerp(CupAt, BowlC + new Vector2(-6, -24), t);
                        SotbapArt.RiceCup(a, p.x, p.y, 1 - t);
                    }
                    else
                        Arrow(a, CupAt.x, CupAt.y - 18);
                    break;
                case Phase.Rinse:
                    if (swish > 0)
                        a.BlitScaled(HandDown, BowlC.x - 12 + Mathf.Sin(swish * 14) * 10, BowlC.y - 24, 24, 26);
                    else
                        Arrow(a, JugAt.x, JugAt.y - 26);
                    break;
                case Phase.Soak:
                    break;
                default:
                    Arrow(a, BowlC.x - 36, BowlC.y - 22);
                    break;
            }
        }
    }

    // ====================================================================== 2. 양념해 10분 재우기
    internal sealed class SbMarinadeGame : SbGame
    {
        private enum Phase { Soy, Mirin, Sugar, Garlic, Rest }
        private static readonly Vector2 BowlC = new Vector2(146, 104), SoyAt = new Vector2(262, 74), MirinAt = new Vector2(292, 74),
            SugarAt = new Vector2(256, 142), GarlicAt = new Vector2(296, 142), ClockHere = new Vector2(46, 80);
        private Phase phase;
        private int soy, mirin, sugar, garlic;
        private float act, wait, minutes;

        public SbMarinadeGame(KitchenContext k, SbState s) : base(k, s)
        {
            S.L.Glaze = 0;
            S.RestMin = 0;
        }

        private float Count => phase switch { Phase.Soy => soy, Phase.Mirin => mirin, Phase.Sugar => sugar * .5f, _ => garlic * .5f };
        private float Lo => phase <= Phase.Mirin ? .9f : .45f;

        public override void Update(float dt, bool active)
        {
            idle += dt;
            act = Mathf.Max(0, act - dt);
            wait = Mathf.Max(0, wait - dt);
            if (Done || !active || wait > 0)
                return;
            if (phase == Phase.Rest)
            {
                minutes = Mathf.Min(18, minutes + dt * 1.1f);
                S.RestMin = minutes;
                S.L.Glaze = .5f + Mathf.Clamp01(minutes / 10f) * .5f;
                Commit();
                if (minutes >= 18)
                    Submit();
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
                case Phase.Soy:
                    if (soy >= 3)
                        return;
                    soy++;
                    K.Play(Sfx.Drip);
                    break;
                case Phase.Mirin:
                    if (mirin >= 3)
                        return;
                    mirin++;
                    K.Play(Sfx.Drip);
                    break;
                case Phase.Sugar:
                    if (sugar >= 3)
                        return;
                    sugar++;
                    K.Play(Sfx.Salt);
                    break;
                case Phase.Garlic:
                    if (garlic >= 3)
                        return;
                    garlic++;
                    K.Play(Sfx.Plop);
                    break;
                default:
                    End();
                    return;
            }

            S.L.Glaze = Mathf.Min(.5f, (soy + mirin + sugar * .5f + garlic * .5f) / 3f * .5f);
            Commit();
        }

        private void End()
        {
            int s = Band(soy, .9f, 1.1f, .9f, 2.1f, 65, 35), m = Band(mirin, .9f, 1.1f, .9f, 2.1f, 70, 40), u = Band(sugar * .5f, .45f, .55f, .45f, 1.05f, 70, 40),
                g = Band(garlic * .5f, .45f, .55f, .45f, 1.05f, 70, 40), r = Band(minutes, 9, 12, 6, 15, 65, 35);
            int score = (s + m + u + g + r * 2) / 6;
            string note = score >= 90 ? $"간장 · 맛술 1큰술, 설탕 · 마늘 0.5큰술로 {minutes:0}분 재웠어요"
                : s < 100 ? "진간장은 1큰술이에요" : m < 100 ? "맛술은 1큰술이에요" : u < 100 ? "설탕은 0.5큰술이에요" : g < 100 ? "다진마늘은 0.5큰술이에요" : minutes < 9 ? "양념이 덜 뱄어요" : "너무 오래 재워 고기가 짜요";
            Grade(score, note);
        }

        public override (int, string) Timeout()
        {
            S.L.Glaze = Mathf.Max(S.L.Glaze, .3f);
            Commit();
            return ((int)phase * 12, "진간장 → 맛술 → 설탕 → 마늘 → 10분");
        }

        public override void Skip()
        {
            S.L.Glaze = 1;
            S.RestMin = 10;
        }

        public override string Measure() => phase == Phase.Rest ? $"재운 지 {minutes:0}분" : $"간장 {soy} · 맛술 {mirin} · 설탕 {sugar * .5f:0.#} · 마늘 {garlic * .5f:0.#}큰술";

        public override void Gauges(List<Gauge> list)
        {
            switch (phase)
            {
                case Phase.Soy:
                    list.Add(Zone("진간장", soy, 3, .9f, 1.1f, $"{soy}큰술", "1큰술"));
                    break;
                case Phase.Mirin:
                    list.Add(Zone("맛술", mirin, 3, .9f, 1.1f, $"{mirin}큰술", "1큰술"));
                    break;
                case Phase.Sugar:
                    list.Add(Zone("설탕", sugar * .5f, 1.5f, .45f, .55f, $"{sugar * .5f:0.#}큰술", "0.5큰술"));
                    break;
                case Phase.Garlic:
                    list.Add(Zone("다진마늘", garlic * .5f, 1.5f, .45f, .55f, $"{garlic * .5f:0.#}큰술", "0.5큰술"));
                    break;
                default:
                    list.Add(Zone("재우기", minutes, 18, 9, 12, $"{minutes:0}분", "10분쯤"));
                    break;
            }
        }

        public override Callout? Shout => phase == Phase.Rest && minutes >= 9 && minutes <= 12 ? new Callout("양념이 뱄어요!", "#a8dcb0") : (Callout?)null;

        public override void Art(PixelCanvas a)
        {
            SteelBowl(a, BowlC.x, BowlC.y, 40, 15, 16, c => SotbapArt.Strips(c, BowlC.x, BowlC.y + 2, S.L.Glaze, 0, 12));
            a.Blit(DongpoArt.DarkSoy, SoyAt.x - 10, SoyAt.y - 25);
            a.Blit(DongpoArt.Mirin, MirinAt.x - 10, MirinAt.y - 25);
            a.Blit(PuddingArt.SugarBowl, SugarAt.x - 15, SugarAt.y - 9);
            GangDoenjangArt.GarlicDish(a, GarlicAt.x, GarlicAt.y, garlic > 0 ? 0 : 1);
            if (phase == Phase.Rest)
                TacoGame.Clock(a, ClockHere.x, ClockHere.y, minutes);
        }

        public override void ArtTop(PixelCanvas a)
        {
            if (Done || wait > 0 || phase == Phase.Rest)
                return;
            Vector2 from = phase switch { Phase.Soy => SoyAt, Phase.Mirin => MirinAt, Phase.Sugar => SugarAt, _ => GarlicAt };
            float t = act > 0 ? 1 - act / .4f : 0;
            if (act > 0)
            {
                Vector2 p = Vector2.Lerp(from + new Vector2(-6, -8), BowlC + new Vector2(-4, -10), t) + new Vector2(0, -Mathf.Sin(t * Mathf.PI) * 20);
                Color32 c = phase switch
                {
                    Phase.Soy => SotbapArt.Soy, Phase.Mirin => Hex("#e8d8a0"), Phase.Sugar => Hex("#ffffff"), _ => Hex("#f2e6b4")
                };
                DongpoArt.Spoon(a, p.x, p.y, c, t > .8f ? 1 : 0);
            }
            else
                Arrow(a, from.x, from.y - (phase <= Phase.Mirin ? 32 : 16));
        }
    }

    // ====================================================================== 3. 버터 · 겉면만 볶아 빼두기
    internal sealed class SbSearGame : SbGame
    {
        private enum Phase { Butter, Melt, Beef, Sear, Out }
        private static readonly Vector2 ButterAt = new Vector2(278, 72), BowlAt = new Vector2(272, 140);
        private Phase phase;
        private int pats, beef;
        private float act, wait, sear, fly, stir;

        public SbSearGame(KitchenContext k, SbState s) : base(k, s)
        {
            S.L.Butter = S.L.Melt = S.L.Sear = 0;
            S.L.Rice = 0;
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
                    if (phase == Phase.Beef)
                    {
                        phase = Phase.Sear;
                        K.Play(Sfx.Sizzle);
                    }
                    else
                        End();
                }

                return;
            }

            if (Done || !active || wait > 0)
                return;
            switch (phase)
            {
                case Phase.Butter when Settled(pats * 10, 9):
                    phase = Phase.Melt;
                    break;
                case Phase.Melt:
                    S.L.Melt = Mathf.Min(1, S.L.Melt + dt * .7f);
                    Commit();
                    if (S.L.Melt >= 1)
                    {
                        phase = Phase.Beef;
                        wait = .45f;
                    }

                    break;
                case Phase.Sear:
                    sear = Mathf.Min(1.2f, sear + dt * .1f);
                    S.L.Sear = sear;
                    stir += dt * 3.5f;
                    if (R < dt * 3)
                        K.Play(Sfx.Sizzle);
                    Commit();
                    if (sear >= 1.2f)
                        Submit();
                    break;
            }
        }

        public override void Down(Vector2 p) => Submit();

        public override void Submit()
        {
            if (Done || wait > 0 || fly > 0)
                return;
            switch (phase)
            {
                case Phase.Butter:
                    if (pats >= 3)
                        return;
                    idle = 0;
                    act = .4f;
                    pats++;
                    S.L.Butter = pats * 10;
                    K.Play(Sfx.Plop);
                    Commit();
                    break;
                case Phase.Beef:
                    idle = 0;
                    beef = 1;
                    fly = .01f;
                    K.Play(Sfx.Plop);
                    break;
                case Phase.Sear:
                    phase = Phase.Out;
                    fly = .01f;
                    K.Play(Sfx.Tick);
                    break;
            }
        }

        private void End()
        {
            int b = Band(pats * 10, 9, 11, 9, 21, 70, 40), s = Band(sear, .45f, .7f, .3f, .9f, 65, 35);
            int score = (b + s * 2) / 3;
            Grade(score, score >= 90 ? "버터 10g에 소고기 겉면만 가볍게 볶아 빼 뒀어요" : b < 100 ? "버터는 10g이에요" : sear < .45f ? "고기가 아직 빨개요" : "속까지 익어 나중에 질겨져요");
        }

        public override (int, string) Timeout()
        {
            S.L.Butter = Mathf.Max(S.L.Butter, 10);
            S.L.Sear = Mathf.Max(sear, .3f);
            Commit();
            return ((int)phase * 15, "버터 → 소고기 → 겉면만 익으면 누르기");
        }

        public override void Skip()
        {
            S.L.Butter = 10;
            S.L.Melt = 1;
            S.L.Sear = .55f;
        }

        public override string Measure() => phase >= Phase.Sear ? $"겉면 {sear * 100:0}%" : $"버터 {pats * 10}g";

        public override void Gauges(List<Gauge> list)
        {
            switch (phase)
            {
                case Phase.Butter:
                    list.Add(Zone("버터", pats * 10, 30, 9, 11, $"{pats * 10}g", "10g"));
                    break;
                case Phase.Melt:
                    list.Add(Plain("버터 녹이기", S.L.Melt, "녹는 중"));
                    break;
                case Phase.Beef:
                    list.Add(Zone("소고기 넣기", beef, 2, .9f, 1.1f, beef > 0 ? "넣었어요" : "150g", "전부"));
                    break;
                default:
                    list.Add(Zone("겉면만 볶기", sear, 1.2f, .45f, .7f, sear > .9f ? "속까지 익어요" : sear > .7f ? "많이 익었어요" : sear >= .45f ? "겉면만 익음!" : "빨개요", "겉면만"));
                    break;
            }
        }

        public override Callout? Shout => phase == Phase.Sear && sear >= .45f && sear <= .7f ? new Callout("빼기!", "#a8dcb0") : (Callout?)null;

        public override void Art(PixelCanvas a)
        {
            bool inPot = phase == Phase.Sear || phase == Phase.Out && fly < .05f;
            Pot(a, true, 0, 0, 0, inPot);
            SotbapArt.Butter(a, ButterAt.x, ButterAt.y, pats > 0 ? 0 : 1);
            EggplantArt.Plate(a, BowlAt.x, BowlAt.y, 30, 12);
            if (beef == 0 && fly <= 0 || phase == Phase.Out && fly >= 1)
                SotbapArt.Strips(a, BowlAt.x, BowlAt.y - 2, S.L.Glaze, phase == Phase.Out ? sear : 0, 12);
        }

        public override void ArtTop(PixelCanvas a)
        {
            if (Done)
                return;
            if (fly > 0)
            {
                Vector2 from = phase == Phase.Beef ? BowlAt : Mid, to = phase == Phase.Beef ? Mid : BowlAt;
                Vector2 p = Vector2.Lerp(from, to, fly) + new Vector2(0, -Mathf.Sin(fly * Mathf.PI) * 26);
                SotbapArt.Strips(a, p.x, p.y, S.L.Glaze, phase == Phase.Out ? sear : 0, 12);
                return;
            }

            if (phase == Phase.Sear)
            {
                GangDoenjangArt.WoodSpoon(a, Mid.x + Mathf.Cos(stir) * 18, Mid.y + Mathf.Sin(stir) * 6, Mathf.Cos(stir));
                return;
            }

            if (wait > 0 || phase == Phase.Melt)
                return;
            float t = act > 0 ? 1 - act / .4f : 0;
            if (phase == Phase.Butter && act > 0)
            {
                Vector2 p = Vector2.Lerp(ButterAt, Mid, t) + new Vector2(0, -Mathf.Sin(t * Mathf.PI) * 20);
                a.FillRect(p.x - 6, p.y - 4, 12, 8, KitchenArt.Out);
                a.FillRect(p.x - 5, p.y - 3, 10, 6, SotbapArt.ButterC);
                return;
            }

            Vector2 at = phase == Phase.Butter ? ButterAt : BowlAt;
            Arrow(a, at.x, at.y - 16);
        }
    }

    // ====================================================================== 4. 쌀 · 물 180ml · 센불
    internal sealed class SbWaterGame : SbGame
    {
        private static readonly Vector2 BowlAt = new Vector2(272, 138), JugAt = new Vector2(280, 76);
        private bool holding;
        private float fly, ml;

        public SbWaterGame(KitchenContext k, SbState s) : base(k, s)
        {
            S.L.Rice = 0;
            S.L.Water = 0;
            S.L.Cook = 0;
        }

        public override void Update(float dt, bool active)
        {
            if (fly > 0)
            {
                fly = Mathf.Min(1, fly + dt * 2.4f);
                if (fly >= 1)
                {
                    fly = 0;
                    S.L.Rice = 1;
                    K.Play(Sfx.Plop);
                    Commit();
                }
            }

            if (Done || !active)
                return;
            if (holding && S.L.Rice > 0)
            {
                idle = 0;
                ml = Mathf.Min(300, ml + dt * 40);
                S.L.Water = ml;
                if (R < dt * 4)
                    K.Play(Sfx.Pour);
                Commit();
            }
            else
                idle += dt;

            if (!holding && S.L.Rice > 0 && Settled(ml, 100))
                End();
        }

        public override void Down(Vector2 p)
        {
            if (Done)
                return;
            holding = true;
            if (S.L.Rice <= 0 && fly <= 0)
            {
                fly = .01f;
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
            int score = Band(ml, 175, 185, 160, 200, 65, 35);
            Grade(score, score >= 90 ? $"불린 쌀에 물 {ml:0}ml, 센불에 올렸어요" : ml < 175 ? "물이 모자라 밥이 설익어요" : "물이 많아 밥이 질어요");
        }

        public override (int, string) Timeout()
        {
            S.L.Rice = 1;
            S.L.Water = Mathf.Max(ml, 120);
            Commit();
            return (ml > 100 ? 40 : 10, "누르고 있기 → 180ml에서 떼기");
        }

        public override void Skip()
        {
            S.L.Rice = 1;
            S.L.Water = 180;
        }

        public override string Measure() => S.L.Rice > 0 ? $"물 {ml:0}ml" : "쌀 넣기 전";

        public override void Gauges(List<Gauge> list)
        {
            if (S.L.Rice <= 0)
                list.Add(Plain("쌀 넣기", fly, fly > 0 ? "넣는 중" : "누르기"));
            else
                list.Add(Zone("물 붓기", ml, 300, 175, 185, $"{ml:0}ml", "180ml"));
        }

        public override Callout? Shout => ml >= 175 && ml <= 185 ? new Callout("떼기!", "#a8dcb0") : S.L.Rice <= 0 ? new Callout("센불", "#ffd27a") : (Callout?)null;

        public override void Art(PixelCanvas a)
        {
            Pot(a, true, 0);
            KimchiJeonArt.Knob(a, KnobAt.x, KnobAt.y, 4);
            SteelBowl(a, BowlAt.x, BowlAt.y, 28, 10, 11, S.L.Rice > 0 || fly > 0 ? null : (System.Action<PixelCanvas>)(c => SotbapArt.Grains(c, BowlAt.x, BowlAt.y + 2, 18, 5, SotbapArt.SoakRice, 2)));
            if (!holding || S.L.Rice <= 0)
                a.Blit(PuddingArt.Jug(1 - ml / 300f, SotbapArt.WaterC), JugAt.x - 17, JugAt.y - 20);
        }

        public override void ArtTop(PixelCanvas a)
        {
            if (Done)
                return;
            if (fly > 0)
            {
                Vector2 p = Vector2.Lerp(BowlAt, Mid, fly) + new Vector2(0, -Mathf.Sin(fly * Mathf.PI) * 26);
                SotbapArt.Grains(a, p.x, p.y, 18, 5, SotbapArt.SoakRice, 2);
                return;
            }

            if (holding && S.L.Rice > 0)
            {
                a.BlitRotated(PuddingArt.Jug(1 - ml / 300f, SotbapArt.WaterC), Mid.x + 10, Mid.y - 46, -.9f, -2, -2);
                Stream(a, Mid.x + 6, Mid.y - 40, Mid.y, SotbapArt.WaterC, 3);
            }
            else if (S.L.Rice <= 0)
                Arrow(a, BowlAt.x, BowlAt.y - 16);
        }
    }

    // ====================================================================== 5. 끓으면 약불 · 뚜껑 10분
    internal sealed class SbCookGame : SbTimedGame
    {
        private bool lidPhase;
        private float heat, lid;

        public SbCookGame(KitchenContext k, SbState s) : base(k, s)
        {
            S.L.Cook = 0;
            S.CookMin = 0;
        }

        public override void Update(float dt, bool active)
        {
            if (lidPhase)
                lid = Mathf.Min(1, lid + dt * 2.5f);
            if (Done || !active)
                return;
            if (!lidPhase)
            {
                heat = Mathf.Min(1.6f, heat + dt * .12f);
                if (heat >= 1.6f)
                    Submit();
                return;
            }

            minutes = Mathf.Min(16, minutes + dt * 1.2f);
            S.CookMin = minutes;
            S.L.Cook = Mathf.Min(.75f, minutes / 10f * .75f);
            Commit();
            if (minutes >= 16)
                Submit();
        }

        public override void Down(Vector2 p) => Submit();

        public override void Submit()
        {
            if (Done)
                return;
            if (!lidPhase)
            {
                lidPhase = true;
                K.Play(Sfx.Tick);
                return;
            }

            if (lid < 1)
                return;
            End();
        }

        private void End()
        {
            int h = Band(heat, 1, 1.25f, .8f, 1.45f, 65, 35), m = Band(minutes, 9.5f, 11, 8, 13, 65, 35);
            int score = (h + m * 2) / 3;
            string note = score >= 90 ? $"끓기 시작할 때 약불로 줄이고 뚜껑 닫아 {minutes:0}분 익혔어요"
                : h < 100 ? heat < 1 ? "끓기 전에 불을 줄여 밥이 설익어요" : "센불에 너무 오래 둬서 넘쳤어요" : minutes < 9.5f ? "덜 익었어요" : "바닥이 탈 것 같아요";
            Grade(score, note);
        }

        public override (int, string) Timeout()
        {
            S.L.Cook = Mathf.Max(S.L.Cook, .5f);
            Commit();
            return (lidPhase ? 40 : 10, "끓으면 누르기 → 10분에 누르기");
        }

        public override void Skip()
        {
            S.L.Cook = .75f;
            S.CookMin = 10;
        }

        public override string Measure() => lidPhase ? $"약불 {minutes:0}분" : "센불로 끓이는 중";

        public override void Gauges(List<Gauge> list)
        {
            if (!lidPhase)
                list.Add(Zone("센불로 끓이기", heat, 1.6f, 1, 1.25f, heat >= 1.25f ? "넘쳐요" : heat >= 1 ? "끓기 시작!" : heat > .7f ? "기포가 올라와요" : "데우는 중", "끓기 시작"));
            else
                list.Add(Clock("약불 · 뚜껑", 16, 9.5f, 11, "10분"));
        }

        public override Callout? Shout =>
            !lidPhase && heat >= 1 && heat <= 1.25f ? new Callout("약불로!", "#a8dcb0")
            : lidPhase && minutes >= 9.5f && minutes <= 11 ? new Callout("10분!", "#a8dcb0") : (Callout?)null;

        public override void Art(PixelCanvas a)
        {
            float boil = lidPhase ? .4f : Mathf.Clamp01((heat - .6f) * 2.5f);
            Pot(a, true, boil, lid);
            if (lid > .9f)
                LidSteam(a, .5f);
            KimchiJeonArt.Knob(a, KnobAt.x, KnobAt.y, lidPhase ? 1 : 4);
            if (lidPhase)
                TacoGame.Clock(a, ClockAt.x, ClockAt.y, minutes);
        }
    }

    // ====================================================================== 6. 고기 올리고 5분
    internal sealed class SbBeefOnGame : SbTimedGame
    {
        private static readonly Vector2 PlateAt = new Vector2(272, 138);
        private bool timePhase;
        private int beef;
        private float lid = 1, fly, act;

        public SbBeefOnGame(KitchenContext k, SbState s) : base(k, s)
        {
            S.L.BeefOn = 0;
            S.BeefMin = 0;
        }

        public override void Update(float dt, bool active)
        {
            idle += dt;
            act = Mathf.Max(0, act - dt);
            lid = timePhase ? Mathf.Min(1, lid + dt * 2.5f) : Mathf.Max(0, lid - dt * 2.5f);
            if (fly > 0)
            {
                fly = Mathf.Min(1, fly + dt * 2.2f);
                if (fly >= 1)
                {
                    fly = 0;
                    S.L.BeefOn = 1;
                    K.Play(Sfx.Plop);
                    Commit();
                }

                return;
            }

            if (Done || !active)
                return;
            if (!timePhase)
            {
                if (Settled(beef, .9f))
                    timePhase = true;
                return;
            }

            minutes = Mathf.Min(9, minutes + dt * .8f);
            S.BeefMin = minutes;
            S.L.Cook = .75f + Mathf.Min(.15f, minutes / 5f * .15f);
            Commit();
            if (minutes >= 9)
                Submit();
        }

        public override void Down(Vector2 p) => Submit();

        public override void Submit()
        {
            if (Done || fly > 0)
                return;
            if (timePhase)
            {
                if (lid >= 1)
                    End();
                return;
            }

            if (lid > 0 || beef >= 2)
                return;
            idle = 0;
            act = .4f;
            beef++;
            fly = .01f;
            Commit();
        }

        private void End()
        {
            int b = Band(beef, .9f, 1.1f, .9f, 2.1f, 60, 30), m = Band(minutes, 4.5f, 6, 3.5f, 7.5f, 65, 35);
            int score = (b + m * 2) / 3;
            Grade(score, score >= 90 ? $"고기를 밥 위에 올리고 {minutes:0}분 더 익혔어요" : minutes < 4.5f ? "고기 아래 밥이 덜 익었어요" : "고기가 질겨졌어요");
        }

        public override (int, string) Timeout()
        {
            S.L.BeefOn = 1;
            Commit();
            return (timePhase ? 40 : 10, "고기 올리기 → 5분에 누르기");
        }

        public override void Skip()
        {
            S.L.BeefOn = 1;
            S.L.Cook = .9f;
            S.BeefMin = 5;
        }

        public override string Measure() => timePhase ? $"{minutes:0}분 더" : "고기 올리기";

        public override void Gauges(List<Gauge> list)
        {
            if (!timePhase)
                list.Add(Zone("고기 올리기", beef, 2, .9f, 1.1f, beef > 0 ? "올렸어요" : "빼 둔 고기", "전부"));
            else
                list.Add(Clock("뚜껑 닫고", 9, 4.5f, 6, "5분"));
        }

        public override Callout? Shout => timePhase && minutes >= 4.5f && minutes <= 6 ? new Callout("5분!", "#a8dcb0") : (Callout?)null;

        public override void Art(PixelCanvas a)
        {
            Pot(a, true, 0, lid);
            if (lid > .9f)
                LidSteam(a, .45f);
            KimchiJeonArt.Knob(a, KnobAt.x, KnobAt.y, 1);
            EggplantArt.Plate(a, PlateAt.x, PlateAt.y, 30, 12);
            if (beef == 0)
                SotbapArt.Strips(a, PlateAt.x, PlateAt.y - 2, 1, S.L.Sear, 12);
            if (timePhase)
                TacoGame.Clock(a, ClockAt.x, ClockAt.y, minutes);
        }

        public override void ArtTop(PixelCanvas a)
        {
            if (Done)
                return;
            if (fly > 0)
            {
                Vector2 p = Vector2.Lerp(PlateAt, Mid, fly) + new Vector2(0, -Mathf.Sin(fly * Mathf.PI) * 26);
                SotbapArt.Strips(a, p.x, p.y, 1, S.L.Sear, 12);
            }
            else if (!timePhase && beef == 0 && lid <= 0)
                Arrow(a, PlateAt.x, PlateAt.y - 18);
        }
    }

    // ====================================================================== 7. 불 끄고 10분 뜸
    internal sealed class SbRestGame : SbTimedGame
    {
        private bool off;
        private int turns;
        private float act;

        public SbRestGame(KitchenContext k, SbState s) : base(k, s) => S.SteamMin = 0;

        public override void Update(float dt, bool active)
        {
            idle += dt;
            act = Mathf.Max(0, act - dt);
            if (Done || !active)
                return;
            if (!off)
            {
                if (Settled(turns, .9f))
                    off = true;
                return;
            }

            minutes = Mathf.Min(16, minutes + dt * 1.2f);
            S.SteamMin = minutes;
            S.L.Cook = .9f + Mathf.Min(.1f, minutes / 10f * .1f);
            Commit();
            if (minutes >= 16)
                Submit();
        }

        public override void Down(Vector2 p) => Submit();

        public override void Submit()
        {
            if (Done)
                return;
            if (off)
            {
                End();
                return;
            }

            if (turns >= 2)
                return;
            idle = 0;
            act = .4f;
            turns++;
            K.Play(Sfx.Tick);
            Commit();
        }

        private void End()
        {
            int m = Band(minutes, 9.5f, 11, 7, 14, 65, 35);
            Grade(m, m >= 90 ? $"불을 끄고 {minutes:0}분 뜸을 들였어요" : minutes < 9.5f ? "뜸이 덜 들어 밥이 설컹해요" : "뜸을 너무 오래 들여 식었어요");
        }

        public override (int, string) Timeout()
        {
            S.L.Cook = Mathf.Max(S.L.Cook, .9f);
            Commit();
            return (off ? 40 : 10, "불 끄기 → 10분에 누르기");
        }

        public override void Skip()
        {
            S.L.Cook = 1;
            S.SteamMin = 10;
        }

        public override string Measure() => off ? $"뜸 {minutes:0}분" : "불 끄기 전";

        public override void Gauges(List<Gauge> list)
        {
            if (!off)
                list.Add(Zone("불 끄기", turns, 2, .9f, 1.1f, turns > 0 ? "껐어요" : "약불", "끄기"));
            else
                list.Add(Clock("뜸 들이기", 16, 9.5f, 11, "10분"));
        }

        public override Callout? Shout => off && minutes >= 9.5f && minutes <= 11 ? new Callout("10분!", "#a8dcb0") : (Callout?)null;

        public override void Art(PixelCanvas a)
        {
            Pot(a, turns == 0, 0, 1);
            LidSteam(a, off ? Mathf.Clamp01(.45f - minutes * .03f) : .45f);
            KimchiJeonArt.Knob(a, KnobAt.x, KnobAt.y, turns > 0 ? 0 : 1);
            if (off)
                TacoGame.Clock(a, ClockAt.x, ClockAt.y, minutes);
        }

        public override void ArtTop(PixelCanvas a)
        {
            if (Done || off)
                return;
            if (act > 0)
                a.Blit(HandDown, KnobAt.x - 10, KnobAt.y - 26);
            else
                Arrow(a, KnobAt.x, KnobAt.y - 20);
        }
    }

    // ====================================================================== 8. 쪽파 · 참기름 · 섞기
    internal sealed class SbMixGame : SbGame
    {
        private enum Phase { Pa, Sesame, Mix }
        private static readonly Vector2 PotHere = new Vector2(140, 84), PaAt = new Vector2(270, 140), OilAt = new Vector2(280, 76), LidAt = new Vector2(46, 128);
        private Phase phase;
        private int pa, oil, mixes;
        private float act, wait;

        public SbMixGame(KitchenContext k, SbState s) : base(k, s)
        {
            S.L.Pa = S.L.Sesame = S.L.Mix = 0;
        }

        private float Count => phase switch { Phase.Pa => pa, Phase.Sesame => oil, _ => mixes };
        private float Lo => phase == Phase.Mix ? 4 : .9f;

        public override void Update(float dt, bool active)
        {
            idle += dt;
            act = Mathf.Max(0, act - dt);
            wait = Mathf.Max(0, wait - dt);
            if (Done || !active || wait > 0)
                return;
            if (!Settled(Count, Lo))
                return;
            if (phase == Phase.Mix)
                End();
            else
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
            Vector2 to = PotHere + new Vector2(0, -2);
            switch (phase)
            {
                case Phase.Pa:
                    if (pa >= 3)
                        return;
                    pa++;
                    S.L.Pa = pa;
                    K.Play(Sfx.Salt);
                    Toss(PaAt + new Vector2(-6, -6), to, OchazukeArt.ScallionC, 12, 26);
                    break;
                case Phase.Sesame:
                    if (oil >= 3)
                        return;
                    oil++;
                    S.L.Sesame = oil;
                    K.Play(Sfx.Drip);
                    break;
                default:
                    if (mixes >= 9)
                        return;
                    mixes++;
                    S.L.Mix = Mathf.Clamp01(mixes / 5f);
                    K.Play(Sfx.Stir);
                    break;
            }

            Commit();
        }

        private void End()
        {
            int p = Band(pa, .9f, 1.1f, .9f, 2.1f, 75, 45), o = Band(oil, .9f, 1.1f, .9f, 2.1f, 70, 40), m = Band(mixes, 4, 6, 2, 8, 65, 35);
            int score = (p + o + m * 2) / 4;
            Grade(score, score >= 90 ? $"쪽파와 참기름을 올리고 누룽지까지 {mixes}번 섞었어요" : o < 100 ? "참기름은 조금(1작은술)이에요" : mixes < 4 ? "덜 섞였어요" : "너무 섞어 밥알이 뭉개졌어요");
        }

        public override (int, string) Timeout()
        {
            Commit();
            return ((int)phase * 20, "쪽파 → 참기름 → 4~6번 섞기");
        }

        public override void Skip()
        {
            S.L.Pa = 1;
            S.L.Sesame = 1;
            S.L.Mix = 1;
        }

        public override string Measure() => $"쪽파 {pa}줌 · 참기름 {oil}작은술 · {mixes}번 섞음";

        public override void Gauges(List<Gauge> list)
        {
            switch (phase)
            {
                case Phase.Pa:
                    list.Add(Zone("쪽파", pa, 3, .9f, 1.1f, $"{pa}줌", "한 줌"));
                    break;
                case Phase.Sesame:
                    list.Add(Zone("참기름", oil, 3, .9f, 1.1f, $"{oil}작은술", "조금(1작은술)"));
                    break;
                default:
                    list.Add(Zone("섞기", mixes, 9, 4, 6, $"{mixes}번", "4~6번"));
                    break;
            }
        }

        public override void Art(PixelCanvas a)
        {
            Served(a, S.L, PotHere.x, PotHere.y, Rx, Ry, Depth);
            SotbapArt.Lid(a, LidAt.x, LidAt.y, 30, 11, 0, 0);
            GangDoenjangArt.PaDish(a, PaAt.x, PaAt.y, pa == 0, false);
            a.Blit(GangDoenjangArt.SesameOil, OilAt.x - 7, OilAt.y - 19);
        }

        public override void ArtTop(PixelCanvas a)
        {
            if (Done || wait > 0)
                return;
            float t = act > 0 ? 1 - act / .4f : 0;
            switch (phase)
            {
                case Phase.Pa:
                    if (act <= 0)
                        Arrow(a, PaAt.x, PaAt.y - 16);
                    break;
                case Phase.Sesame:
                    if (act > 0)
                    {
                        a.BlitRotated(GangDoenjangArt.SesameOil, PotHere.x + 16, PotHere.y - 40, -2.1f, -2, -2);
                        Stream(a, PotHere.x + 4, PotHere.y - 32, PotHere.y - 2, Hex("#e8b840"), 1);
                    }
                    else
                        Arrow(a, OilAt.x, OilAt.y - 24);
                    break;
                default:
                    float ang = K.Time * 2 + t * 6;
                    GangDoenjangArt.WoodSpoon(a, PotHere.x + Mathf.Cos(ang) * 20, PotHere.y + Mathf.Sin(ang) * 6, Mathf.Cos(ang));
                    if (mixes == 0 && act <= 0)
                        Arrow(a, PotHere.x, PotHere.y - 22);
                    break;
            }
        }
    }
}
