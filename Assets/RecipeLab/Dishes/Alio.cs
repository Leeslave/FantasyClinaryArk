using System.Collections.Generic;
using UnityEngine;
using static FantasyClinaryArk.Px;

namespace FantasyClinaryArk
{
    /// <summary>
    /// One A19 라면 알리오올리오 as it is being made. The source gives 라면 1봉, 마늘 4~5알 편, 올리브유 4큰술, 면수 100ml,
    /// 분말스프 1/3봉 then more to taste (1/3~1/2봉), 1분 덜 삶기, 약불 · 중불. Decided here: 봉지 조리시간 4분 30초 기준으로
    /// 3분 30초, 페페론치노 5개, '살짝' = 마늘이 타기 전 짧게, '잘 섞기' = 3~5번 젓기, '조금 더' = 1/6봉(합계 1/2봉),
    /// 후추 2~3번 갈기, 파슬리 한 꼬집.
    /// </summary>
    internal sealed class AlState
    {
        public AlLook L = Full();
        public float BoilMin = 3.5f;
        public System.Action Changed;

        public static AlLook Full() => new AlLook
        {
            Oil = 4, Garlic = 5, GarlicCook = .75f, Chili = 1, ChiliFry = .5f, PastaWater = 100, Powder = .5f, Emulsion = 1, Noodles = 1, Toss = 1,
            Pepper = 2, Parsley = 1
        };

        public void Reset()
        {
            L = new AlLook();
            BoilMin = 0;
            Changed?.Invoke();
        }

        /// <summary>The result card's one line: the few amounts that make this dish. It has to fit the card (the sim measures it).</summary>
        public string Summary() =>
            $"면 {BoilMin:0.0}분 · 마늘 {L.Garlic:0}알 · 면수 {L.PastaWater:0}ml · 스프 {SoupText(L.Powder)}";

        public static string SoupText(float p) => p <= 0 ? "0" : p < .25f ? "1/6봉" : p < .42f ? "1/3봉" : p < .58f ? "1/2봉" : p < .75f ? "2/3봉" : "1봉 가까이";
    }

    internal static class Alio
    {
        public static PotatoKitchen.CustomCourse Course(Recipe recipe)
        {
            var s = new AlState();
            var course = new PotatoKitchen.CustomCourse
            {
                Dish = "라면 알리오올리오",
                Stage = recipe.Id,
                FinishLabel = "완성된 알리오올리오 보기",
                GoodLine = "마늘 향에 매콤한 라면 맛이 쫙 붙었어! 면이 꼬들하고 소스가 촉촉해.",
                BadLine = "음… 면이 퍼졌거나 마늘이 탔어. 면은 1분 덜, 마늘은 약불에 천천히!",
            };
            s.Changed = () => course.Measure = s.Summary();
            course.Reset = s.Reset;
            course.DrawResult = (art, k) =>
            {
                AlGame.Served(art, s.L, 92, 90, k.Time);
                k.Parts.Draw(art);
            };
            course.Steps = new[]
            {
                new PotatoKitchen.StepDef
                {
                    Name = "면 1분 덜 삶고 면수 남기기", Time = 60, Stove = true, Demo = PotatoKitchen.Demo.Tap,
                    Make = k => new AlBoilGame(k, s),
                    Desc = "끓는 물에 면을 넣고 평소보다 1분 덜 삶아요. 봉지의 4분 30초를 기준으로 3분 30초에 누르고, 국자로 면수 100ml를 떠 둔 뒤 면을 건져요.",
                    Hint = "면 넣기 → 3분 30초에 누르기 → 면수 2국자(100ml) → 건지기", Clue = "원문 1 · 면을 평소보다 1분 정도 덜 삶고 면수 100ml를 남겨둡니다"
                },
                new PotatoKitchen.StepDef
                {
                    Name = "올리브유에 마늘 약불로 천천히", Time = 50, Stove = true, Demo = PotatoKitchen.Demo.Tap,
                    Make = k => new AlGarlicGame(k, s),
                    Desc = "팬에 올리브유 4큰술과 편 썬 마늘 4~5알을 넣고 약불에서 천천히 익혀요. 마늘이 연한 금빛이 되면 눌러요. 갈색이 되면 써져요.",
                    Hint = "올리브유 4큰술 → 마늘 4~5알 → 금빛이 되면 누르기", Clue = "원문 2 · 팬에 올리브유와 편 썬 마늘을 넣고 약불에서 천천히 익혀 향을 냅니다"
                },
                new PotatoKitchen.StepDef
                {
                    Name = "페페론치노 살짝 볶기", Time = 30, Stove = true, Demo = PotatoKitchen.Demo.Hold,
                    Make = k => new AlChiliGame(k, s),
                    Desc = "페페론치노 5개를 넣고 누르고 있는 동안 볶아요. '살짝'이니 기름에 붉은 기가 돌면 바로 떼요. 오래 볶으면 고추와 마늘이 타요.",
                    Hint = "누르고 있기(넣고 볶기) → 살짝 볶이면 떼기", Clue = "원문 3 · 페페론치노 또는 청양고추를 넣어 살짝 볶습니다"
                },
                new PotatoKitchen.StepDef
                {
                    Name = "면수 · 분말스프 1/3봉 넣고 섞기", Time = 40, Stove = true, Demo = PotatoKitchen.Demo.Tap,
                    Make = k => new AlSauceGame(k, s),
                    Desc = "남겨 둔 면수 100ml와 분말스프 1/3봉을 넣고 잘 저어 기름과 물이 한데 어우러지게 해요. '잘 섞기'는 3~5번 젓기로 정했어요.",
                    Hint = "면수 2번(100ml) → 스프 2번(1/3봉) → 3~5번 젓기", Clue = "원문 4 · 면수와 라면 분말스프 1/3봉을 먼저 넣고 잘 섞습니다"
                },
                new PotatoKitchen.StepDef
                {
                    Name = "면 넣고 중불에서 빠르게 섞기", Time = 40, Stove = true, Demo = PotatoKitchen.Demo.Hold,
                    Make = k => new AlTossGame(k, s),
                    Desc = "삶은 면을 넣고 중불에서 누르고 있는 동안 빠르게 섞어요. 소스가 면에 거의 다 스며들면 떼요. 너무 오래 섞으면 면이 뻑뻑해져요.",
                    Hint = "누르고 있기(면 넣고 섞기) → 소스가 스며들면 떼기", Clue = "원문 5 · 삶은 면을 넣고 중불에서 빠르게 섞어가며 소스를 면에 흡수시킵니다"
                },
                new PotatoKitchen.StepDef
                {
                    Name = "간 보고 스프 조금 더", Time = 40, Stove = true, Demo = PotatoKitchen.Demo.Tap,
                    Make = k => new AlTasteGame(k, s),
                    Desc = "면 한 가닥을 맛보고, 싱거우면 분말스프를 조금 더 넣어요. 1/3봉으로 간이 맞으면 더 넣지 않아도 돼요. 추가는 1/6봉까지 선택이에요.",
                    Hint = "맛보기 1번 → 싱거우면 스프 1번(1/6봉)", Clue = "원문 6 · 간을 보고 부족하면 라면스프를 조금 더 추가합니다"
                },
                new PotatoKitchen.StepDef
                {
                    Name = "후추 · 파슬리 뿌려 마무리", Time = 40, Stove = true, Demo = PotatoKitchen.Demo.Tap,
                    Make = k => new AlFinishGame(k, s),
                    Desc = "후추를 갈아 뿌리고 다진 파슬리를 올려요. 후추는 2~3번 갈기, 파슬리(선택)는 한 꼬집으로 정했어요.",
                    Hint = "후추 2~3번 → 파슬리 1꼬집", Clue = "원문 7 · 후추와 파슬리를 뿌려 마무리합니다"
                }
            };
            course.Measure = s.Summary();
            return course;
        }
    }

    // ====================================================================== shared
    internal abstract class AlGame : LabGame
    {
        protected readonly AlState S;
        protected static readonly Vector2 PanC = new Vector2(120, 90), KnobAt = new Vector2(30, 150);
        protected const float Rx = 64, Ry = 28;

        protected AlGame(KitchenContext k, AlState s) : base(k) => S = s;

        protected override void Commit() => S.Changed?.Invoke();

        protected static Vector2 Mid => PanC + new Vector2(0, 1);

        protected void Pan(PixelCanvas a, float sizzle, float shake = 0, float shift = 0, bool fire = true)
        {
            PuddingArt.Burner(a, PanC.x, PanC.y + 12, Rx - 10, Ry - 6, fire, K.Time);
            EggplantArt.Pan(a, PanC.x + shift, PanC.y, Rx, Ry);
            AlioArt.Fill(a, PanC.x + shift, PanC.y + 1, Rx - 4, Ry - 3, S.L, sizzle, K.Time, shake);
        }

        /// <summary>Twirled onto a white plate.</summary>
        public static void Served(PixelCanvas a, AlLook l, float cx, float cy, float time)
        {
            EggplantArt.Plate(a, cx, cy, 70, 28);
            a.Ellipse(cx, cy, 52, 19, Hex("#f8f6f0"));
            AlLook plate = l;
            plate.Oil = 0;
            // A mound: a lower ring of noodles, then a higher, smaller one on top.
            AlioArt.Noodles(a, cx, cy + 2, 54, 20, AlioArt.NoodleColor(l, l.Toss), 30, 0, 1);
            AlioArt.Noodles(a, cx, cy - 3, 38, 13, AlioArt.NoodleColor(l, l.Toss), 26, 0, 2);
            plate.Noodles = 0;
            AlioArt.Fill(a, cx, cy - 4, 40, 14, plate, 0, time);
        }

        protected static void Stream(PixelCanvas a, float x, float y0, float y1, Color32 c, float w = 2)
        {
            for (float y = y0; y < y1; y++)
            {
                a.FillRect(Mathf.Round(x) - 1, y, w + 2, 1, KitchenArt.Out, .35f);
                a.FillRect(Mathf.Round(x), y, w, 1, c);
            }
        }

        protected static void Ladle(PixelCanvas a, Vector2 p, Color32? full)
        {
            a.Ellipse(p.x, p.y, 8, 4, KitchenArt.Out);
            a.Ellipse(p.x, p.y - .5f, 7, 3, KitchenArt.Steel[3]);
            if (full.HasValue)
                a.Ellipse(p.x, p.y - .5f, 5, 2, full.Value);
            for (int k = 0; k < 24; k++)
                a.FillRect(Mathf.Round(p.x + 6 + k * .6f), Mathf.Round(p.y - 2 - k * .9f), 2, 1, k == 0 ? KitchenArt.Out : KitchenArt.Steel[4]);
        }
    }

    // ====================================================================== 1. 면 1분 덜 · 면수 100ml
    internal sealed class AlBoilGame : AlGame
    {
        private enum Phase { Block, Boil, Reserve, Drain }
        private static readonly Vector2 PotC = new Vector2(140, 86), PacketAt = new Vector2(274, 70), JugAt = new Vector2(280, 140),
            ColAt = new Vector2(46, 128), ClockAt = new Vector2(40, 72);
        private const float PRx = 50, PRy = 20, PDepth = 30;
        private Phase phase;
        private int blocks, ladles;
        private float act, wait, minutes, fly, lift;

        public AlBoilGame(KitchenContext k, AlState s) : base(k, s)
        {
            S.L = new AlLook();
            S.BoilMin = 0;
        }

        private float Loose => Mathf.Clamp01(minutes / 3f);
        private Vector2 Surface => new Vector2(PotC.x, PotC.y + 1 + (1 - .8f) * PDepth * .45f);

        public override void Update(float dt, bool active)
        {
            idle += dt;
            act = Mathf.Max(0, act - dt);
            wait = Mathf.Max(0, wait - dt);
            if (fly > 0)
            {
                fly = Mathf.Min(1, fly + dt * 2.4f);
                if (fly >= 1)
                {
                    fly = 0;
                    K.Play(Sfx.Plop);
                }

                return;
            }

            if (lift > 0)
            {
                lift = Mathf.Min(1, lift + dt * 1.8f);
                if (lift >= 1)
                    End();
                return;
            }

            if (Done || !active || wait > 0)
                return;
            switch (phase)
            {
                case Phase.Block when Settled(blocks, .9f):
                    phase = Phase.Boil;
                    break;
                case Phase.Boil:
                    minutes = Mathf.Min(6, minutes + dt * .32f);
                    S.BoilMin = minutes;
                    Commit();
                    if (minutes >= 6)
                        Submit();
                    break;
                case Phase.Reserve when Settled(ladles * 50, 95):
                    phase = Phase.Drain;
                    wait = .45f;
                    break;
            }
        }

        public override void Down(Vector2 p) => Submit();

        public override void Submit()
        {
            if (Done || wait > 0 || fly > 0 || lift > 0)
                return;
            idle = 0;
            act = .45f;
            switch (phase)
            {
                case Phase.Block:
                    if (blocks >= 2)
                        return;
                    blocks++;
                    fly = .01f;
                    break;
                case Phase.Boil:
                    phase = Phase.Reserve;
                    wait = .45f;
                    K.Play(Sfx.Tick);
                    break;
                case Phase.Reserve:
                    if (ladles >= 4)
                        return;
                    ladles++;
                    S.L.PastaWater = 0;
                    K.Play(Sfx.Pour);
                    break;
                default:
                    lift = .01f;
                    K.Play(Sfx.Pour);
                    break;
            }

            Commit();
        }

        private void End()
        {
            int b = Band(blocks, .9f, 1.1f, .9f, 2.1f, 50, 25), m = Band(minutes, 3.25f, 3.75f, 2.75f, 4.25f, 65, 35), w = Band(ladles * 50, 95, 105, 45, 155, 70, 40);
            int score = (b + m * 2 + w) / 4;
            string note = score >= 90 ? $"면을 {minutes:0.0}분, 1분 덜 삶고 면수 100ml를 남겼어요"
                : b < 100 ? "면은 1봉이에요" : minutes < 3.25f ? "면이 너무 딱딱해요" : minutes > 3.75f ? "다 삶아 버려서 팬에서 퍼져요" : "면수는 100ml예요";
            Grade(score, note);
        }

        public override (int, string) Timeout()
        {
            S.BoilMin = Mathf.Max(minutes, 3);
            Commit();
            return ((int)phase * 15, "면 넣기 → 3분 30초 → 면수 2국자 → 건지기");
        }

        public override void Skip() => S.BoilMin = 3.5f;

        public override string Measure() => phase == Phase.Block ? "면 넣기 전" : phase == Phase.Boil ? $"{minutes:0.0}분째" : $"면수 {ladles * 50}ml";

        public override void Gauges(List<Gauge> list)
        {
            switch (phase)
            {
                case Phase.Block:
                    list.Add(Zone("면 넣기", blocks, 3, .9f, 1.1f, $"{blocks}봉", "1봉"));
                    break;
                case Phase.Boil:
                    int sec = Mathf.FloorToInt(minutes * 60);
                    list.Add(Zone("1분 덜 삶기", minutes, 6, 3.25f, 3.75f, $"{sec / 60}분 {sec % 60:00}초", "3분 30초"));
                    break;
                case Phase.Reserve:
                    list.Add(Zone("면수 남기기", ladles * 50, 200, 95, 105, $"{ladles * 50}ml", "100ml"));
                    break;
                default:
                    list.Add(Plain("면 건지기", lift, lift > 0 ? "건지는 중" : "건지기"));
                    break;
            }
        }

        public override Callout? Shout => phase == Phase.Boil && minutes >= 3.25f && minutes <= 3.75f ? new Callout("1분 덜!", "#a8dcb0") : (Callout?)null;

        public override void Art(PixelCanvas a)
        {
            PuddingArt.Burner(a, PotC.x, PotC.y + 12, PRx - 8, PRy - 4, true, K.Time);
            Color32 water = Mix(AlioArt.PastaWaterC, Hex("#cfe0e4"), 1 - Mathf.Clamp01(minutes / 3.5f) * .6f);
            PuddingArt.Saucepan(a, PotC.x, PotC.y, PRx, PRy, PDepth, water, .8f, phase == Phase.Drain && lift > 0 ? .3f : .85f, K.Time);
            if (blocks > 0 && fly <= 0 && lift <= 0)
                AlioArt.Block(a, Surface.x, Surface.y, Loose, .9f);
            JokbalTacoArt.Steam(a, PotC.x - 10, PotC.y - 18, 40, .8f, K.Time);
            a.Blit(AlioArt.Packet, PacketAt.x - 22, PacketAt.y - 15);
            AlioArt.Sachet(a, PacketAt.x + 24, PacketAt.y + 4, 1);
            a.Blit(PuddingArt.Jug(ladles / 4f, AlioArt.PastaWaterC), JugAt.x - 17, JugAt.y - 20);
            AlioArt.Colander(a, ColAt.x, ColAt.y, lift >= 1, Loose);
            if (phase != Phase.Block)
                TacoGame.Clock(a, ClockAt.x, ClockAt.y, minutes);
        }

        public override void ArtTop(PixelCanvas a)
        {
            if (Done)
                return;
            if (fly > 0)
            {
                Vector2 p = Vector2.Lerp(PacketAt, Surface, fly) + new Vector2(0, -Mathf.Sin(fly * Mathf.PI) * 26);
                AlioArt.Block(a, p.x, p.y, 0);
                return;
            }

            if (lift > 0)
            {
                Vector2 p = Vector2.Lerp(Surface, ColAt, lift) + new Vector2(0, -Mathf.Sin(lift * Mathf.PI) * 30);
                AlioArt.Block(a, p.x, p.y, Loose);
                return;
            }

            if (wait > 0)
                return;
            float t = act > 0 ? 1 - act / .45f : 0;
            switch (phase)
            {
                case Phase.Block:
                    Arrow(a, PacketAt.x, PacketAt.y - 22);
                    break;
                case Phase.Reserve:
                    Vector2 lp = Vector2.Lerp(Surface, JugAt + new Vector2(0, -20), act > 0 ? t : 0) + new Vector2(0, -Mathf.Sin(t * Mathf.PI) * 20 - 6);
                    Ladle(a, lp, act > 0 && t < .9f ? AlioArt.PastaWaterC : (Color32?)null);
                    break;
                case Phase.Drain:
                    Arrow(a, PotC.x, PotC.y - 26);
                    break;
            }
        }
    }

    // ====================================================================== 2. 올리브유 · 편마늘 · 약불
    internal sealed class AlGarlicGame : AlGame
    {
        private enum Phase { Oil, Garlic, Cook }
        private static readonly Vector2 OilAt = new Vector2(286, 70), BoardAt = new Vector2(276, 140);
        private Phase phase;
        private int spoons, cloves;
        private float cook, act, wait, stir;

        public AlGarlicGame(KitchenContext k, AlState s) : base(k, s)
        {
            S.L.Oil = S.L.Garlic = S.L.GarlicCook = 0;
        }

        public override void Update(float dt, bool active)
        {
            idle += dt;
            act = Mathf.Max(0, act - dt);
            wait = Mathf.Max(0, wait - dt);
            if (Done || !active || wait > 0)
                return;
            if (phase == Phase.Cook)
            {
                cook = Mathf.Min(1.3f, cook + dt * .07f);
                S.L.GarlicCook = cook;
                stir += dt * 2.5f;
                if (R < dt * 2)
                    K.Play(Sfx.Sizzle);
                Commit();
                if (cook >= 1.3f)
                    Submit();
                return;
            }

            if (phase == Phase.Oil ? Settled(spoons, 3.9f) : Settled(cloves, 4))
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
                case Phase.Oil:
                    if (spoons >= 6)
                        return;
                    spoons++;
                    S.L.Oil = spoons;
                    K.Play(Sfx.Drip);
                    break;
                case Phase.Garlic:
                    if (cloves >= 7)
                        return;
                    cloves++;
                    S.L.Garlic = cloves;
                    K.Play(Sfx.Plop);
                    Toss(BoardAt + new Vector2(-6, -6), Mid + new Vector2(0, -2), AlioArt.GarlicC, 6, 24);
                    break;
                default:
                    End();
                    return;
            }

            Commit();
        }

        private void End()
        {
            int o = Band(spoons, 3.9f, 4.1f, 2.9f, 5.1f, 70, 40), g = Band(cloves, 4, 5, 3, 6, 70, 40), c = Band(cook, .6f, .85f, .45f, 1, 65, 35);
            int score = (o + g + c * 2) / 4;
            string note = score >= 90 ? $"올리브유 4큰술에 편마늘 {cloves}알을 약불로 금빛까지 익혔어요"
                : o < 100 ? "올리브유는 4큰술이에요" : g < 100 ? "마늘은 4~5알이에요" : cook < .6f ? "마늘이 아직 하얘요, 향이 덜 났어요" : "마늘이 갈색이 돼 써요";
            Grade(score, note);
        }

        public override (int, string) Timeout()
        {
            Commit();
            return ((int)phase * 20, "올리브유 4큰술 → 마늘 4~5알 → 금빛이면 누르기");
        }

        public override void Skip()
        {
            S.L.Oil = 4;
            S.L.Garlic = 5;
            S.L.GarlicCook = .72f;
        }

        public override string Measure() => phase == Phase.Cook ? $"마늘 익힘 {cook * 100:0}%" : $"올리브유 {spoons}큰술 · 마늘 {cloves}알";

        public override void Gauges(List<Gauge> list)
        {
            switch (phase)
            {
                case Phase.Oil:
                    list.Add(Zone("올리브유", spoons, 6, 3.9f, 4.1f, $"{spoons}큰술", "4큰술"));
                    break;
                case Phase.Garlic:
                    list.Add(Zone("편마늘", cloves, 7, 4, 5, $"{cloves}알", "4~5알"));
                    break;
                default:
                    list.Add(Zone("약불로 천천히", cook, 1.3f, .6f, .85f, cook > 1 ? "갈색 · 써요" : cook > .85f ? "진한 금빛" : cook >= .6f ? "연한 금빛!" : cook > .3f ? "향이 올라와요" : "하얘요", "연한 금빛"));
                    break;
            }
        }

        public override Callout? Shout => phase == Phase.Cook && cook >= .6f && cook <= .85f ? new Callout("금빛!", "#a8dcb0") : (Callout?)null;

        public override void Art(PixelCanvas a)
        {
            Pan(a, phase == Phase.Cook ? .4f : spoons > 0 ? .15f : 0);
            KimchiJeonArt.Knob(a, KnobAt.x, KnobAt.y, 1);
            a.Blit(OchazukeArt.OliveOil, OilAt.x - 8, OilAt.y - 23);
            AlioArt.GarlicBoard(a, BoardAt.x, BoardAt.y, Mathf.Max(0, 5 - cloves));
        }

        public override void ArtTop(PixelCanvas a)
        {
            if (Done || wait > 0)
                return;
            if (phase == Phase.Cook)
            {
                GangDoenjangArt.WoodSpoon(a, Mid.x + Mathf.Cos(stir) * 24, Mid.y + Mathf.Sin(stir) * 8, Mathf.Cos(stir));
                return;
            }

            float t = act > 0 ? 1 - act / .4f : 0;
            if (phase == Phase.Oil && act > 0)
            {
                Vector2 p = Vector2.Lerp(OilAt + new Vector2(-6, -16), Mid + new Vector2(-4, -8), t) + new Vector2(0, -Mathf.Sin(t * Mathf.PI) * 18);
                DongpoArt.Spoon(a, p.x, p.y, AlioArt.OliveC, t > .8f ? 1 : 0);
                return;
            }

            if (act <= 0)
                Arrow(a, phase == Phase.Oil ? OilAt.x : BoardAt.x, phase == Phase.Oil ? OilAt.y - 30 : BoardAt.y - 16);
        }
    }

    // ====================================================================== 3. 페페론치노 살짝
    internal sealed class AlChiliGame : AlGame
    {
        private static readonly Vector2 DishAt = new Vector2(278, 140);
        private bool holding;
        private float fly, fry, stir;

        public AlChiliGame(KitchenContext k, AlState s) : base(k, s)
        {
            S.L.Chili = S.L.ChiliFry = 0;
        }

        public override void Update(float dt, bool active)
        {
            if (fly > 0)
            {
                fly = Mathf.Min(1, fly + dt * 2.6f);
                if (fly >= 1)
                {
                    fly = 0;
                    S.L.Chili = 1;
                    K.Play(Sfx.Sizzle);
                    Commit();
                }
            }

            if (Done || !active)
                return;
            if (holding && S.L.Chili > 0)
            {
                idle = 0;
                fry = Mathf.Min(1.2f, fry + dt * .22f);
                S.L.ChiliFry = fry;
                S.L.GarlicCook = Mathf.Min(1.3f, S.L.GarlicCook + dt * .04f);
                stir += dt * 4;
                if (R < dt * 3)
                    K.Play(Sfx.Sizzle);
                Commit();
            }
            else
                idle += dt;

            if (!holding && S.L.Chili > 0 && Settled(fry, .15f))
                End();
        }

        public override void Down(Vector2 p)
        {
            if (Done)
                return;
            holding = true;
            if (S.L.Chili <= 0 && fly <= 0)
            {
                fly = .01f;
                K.Play(Sfx.Plop);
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
            int c = Band(fry, .4f, .6f, .25f, .8f, 65, 35), g = S.L.GarlicCook > 1 ? 60 : 100;
            int score = Mathf.Min(c, g);
            Grade(score, score >= 90 ? "페페론치노를 살짝 볶아 기름에 매운 향이 뱄어요" : fry < .4f ? "고추 향이 아직 덜 났어요" : g < 100 ? "마늘이 타기 시작했어요" : "고추가 까맣게 탔어요");
        }

        public override (int, string) Timeout()
        {
            S.L.Chili = 1;
            Commit();
            return (fry > .2f ? 40 : 10, "누르고 있다가 살짝 볶이면 떼요");
        }

        public override void Skip()
        {
            S.L.Chili = 1;
            S.L.ChiliFry = .5f;
        }

        public override string Measure() => S.L.Chili > 0 ? $"볶음 {fry * 100:0}%" : "넣기 전";

        public override void Gauges(List<Gauge> list)
        {
            if (S.L.Chili <= 0)
                list.Add(Plain("페페론치노 넣기", fly, fly > 0 ? "넣는 중" : "누르기"));
            else
                list.Add(Zone("살짝 볶기", fry, 1.2f, .4f, .6f, fry > .8f ? "타요" : fry > .6f ? "많이 볶였어요" : fry >= .4f ? "살짝!" : "넣었어요", "살짝"));
        }

        public override Callout? Shout => fry >= .4f && fry <= .6f ? new Callout("떼기!", "#a8dcb0") : (Callout?)null;

        public override void Art(PixelCanvas a)
        {
            Pan(a, .5f, holding ? stir * .2f : 0);
            KimchiJeonArt.Knob(a, KnobAt.x, KnobAt.y, 1);
            AlioArt.ChiliDish(a, DishAt.x, DishAt.y, S.L.Chili <= 0 && fly <= 0);
        }

        public override void ArtTop(PixelCanvas a)
        {
            if (Done)
                return;
            if (fly > 0)
            {
                Vector2 p = Vector2.Lerp(DishAt, Mid, fly) + new Vector2(0, -Mathf.Sin(fly * Mathf.PI) * 24);
                for (int i = 0; i < 5; i++)
                    AlioArt.Chili(a, p.x - 10 + i * 4, p.y - 4 + (i % 2) * 3, -.4f + i * .2f, 0, i);
                return;
            }

            if (holding && S.L.Chili > 0)
                GangDoenjangArt.WoodSpoon(a, Mid.x + Mathf.Cos(stir) * 24, Mid.y + Mathf.Sin(stir) * 8, Mathf.Cos(stir));
            else if (S.L.Chili <= 0)
                Arrow(a, DishAt.x, DishAt.y - 16);
        }
    }

    // ====================================================================== 4. 면수 · 스프 1/3봉 · 섞기
    internal sealed class AlSauceGame : AlGame
    {
        private enum Phase { Water, Powder, Mix }
        private static readonly Vector2 JugAt = new Vector2(282, 76), SachetAt = new Vector2(282, 140);
        private Phase phase;
        private int pours, shakes, mixes;
        private float act, wait;

        public AlSauceGame(KitchenContext k, AlState s) : base(k, s)
        {
            S.L.PastaWater = S.L.Powder = S.L.Emulsion = 0;
        }

        public override void Update(float dt, bool active)
        {
            idle += dt;
            act = Mathf.Max(0, act - dt);
            wait = Mathf.Max(0, wait - dt);
            if (Done || !active || wait > 0)
                return;
            switch (phase)
            {
                case Phase.Water when Settled(pours * 50, 95):
                case Phase.Powder when Settled(shakes / 6f, .3f):
                    phase++;
                    wait = .45f;
                    break;
                case Phase.Mix when Settled(mixes, 3):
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
            act = .4f;
            switch (phase)
            {
                case Phase.Water:
                    if (pours >= 4)
                        return;
                    pours++;
                    S.L.PastaWater = pours * 50;
                    K.Play(Sfx.Sizzle);
                    break;
                case Phase.Powder:
                    if (shakes >= 6)
                        return;
                    shakes++;
                    S.L.Powder = shakes / 6f;
                    K.Play(Sfx.Salt);
                    Toss(SachetAt + new Vector2(0, -12), Mid + new Vector2(6, -2), AlioArt.PowderC, 10, 16);
                    break;
                default:
                    if (mixes >= 8)
                        return;
                    mixes++;
                    S.L.Emulsion = Mathf.Clamp01(mixes / 4f);
                    K.Play(Sfx.Stir);
                    break;
            }

            Commit();
        }

        private void End()
        {
            int w = Band(pours * 50, 95, 105, 45, 155, 70, 40), p = Band(shakes / 6f, .3f, .37f, .15f, .55f, 65, 35), m = Band(mixes, 3, 5, 2, 7, 70, 40);
            int score = (w + p + m) / 3;
            Grade(score, score >= 90 ? "면수 100ml와 스프 1/3봉이 기름과 잘 어우러졌어요" : w < 100 ? "면수는 100ml예요" : p < 100 ? "스프는 먼저 1/3봉만 넣어요" : mixes < 3 ? "기름이 따로 놀아요" : "너무 저어 졸아들었어요");
        }

        public override (int, string) Timeout()
        {
            Commit();
            return ((int)phase * 20, "면수 2번 → 스프 2번 → 3~5번 젓기");
        }

        public override void Skip()
        {
            S.L.PastaWater = 100;
            S.L.Powder = 1 / 3f;
            S.L.Emulsion = 1;
        }

        public override string Measure() => $"면수 {pours * 50}ml · 스프 {AlState.SoupText(shakes / 6f)} · {mixes}번 저음";

        public override void Gauges(List<Gauge> list)
        {
            switch (phase)
            {
                case Phase.Water:
                    list.Add(Zone("면수", pours * 50, 200, 95, 105, $"{pours * 50}ml", "100ml"));
                    break;
                case Phase.Powder:
                    list.Add(Zone("분말스프", shakes / 6f, 1, .3f, .37f, AlState.SoupText(shakes / 6f), "1/3봉"));
                    break;
                default:
                    list.Add(Zone("섞기", mixes, 8, 3, 5, mixes >= 3 ? $"{mixes}번 · 어우러졌어요" : $"{mixes}번 · 기름이 떠요", "3~5번"));
                    break;
            }
        }

        public override void Art(PixelCanvas a)
        {
            Pan(a, .45f);
            KimchiJeonArt.Knob(a, KnobAt.x, KnobAt.y, 1);
            a.Blit(PuddingArt.Jug(1 - pours / 2f, AlioArt.PastaWaterC), JugAt.x - 17, JugAt.y - 20);
            AlioArt.Sachet(a, SachetAt.x, SachetAt.y, 1 - shakes / 6f);
        }

        public override void ArtTop(PixelCanvas a)
        {
            if (Done || wait > 0)
                return;
            float t = act > 0 ? 1 - act / .4f : 0;
            switch (phase)
            {
                case Phase.Water:
                    if (act > 0)
                    {
                        a.BlitRotated(PuddingArt.Jug(.5f, AlioArt.PastaWaterC), Mid.x + 10, Mid.y - 44, -.9f, -2, -2);
                        Stream(a, Mid.x + 6, Mid.y - 38, Mid.y - 2, AlioArt.PastaWaterC, 3);
                    }
                    else
                        Arrow(a, JugAt.x, JugAt.y - 26);
                    break;
                case Phase.Powder:
                    if (act <= 0)
                        Arrow(a, SachetAt.x, SachetAt.y - 16);
                    break;
                default:
                    float ang = K.Time * 2 + t * 6;
                    GangDoenjangArt.WoodSpoon(a, Mid.x + Mathf.Cos(ang) * 22, Mid.y + Mathf.Sin(ang) * 7, Mathf.Cos(ang));
                    break;
            }
        }
    }

    // ====================================================================== 5. 면 · 중불 · 빠르게 섞기
    internal sealed class AlTossGame : AlGame
    {
        private static readonly Vector2 ColAt = new Vector2(276, 138);
        private bool holding;
        private float fly, toss, shake;

        public AlTossGame(KitchenContext k, AlState s) : base(k, s)
        {
            S.L.Noodles = S.L.Toss = 0;
        }

        public override void Update(float dt, bool active)
        {
            if (fly > 0)
            {
                fly = Mathf.Min(1, fly + dt * 2.4f);
                if (fly >= 1)
                {
                    fly = 0;
                    S.L.Noodles = 1;
                    K.Play(Sfx.Sizzle);
                    Commit();
                }
            }

            if (Done || !active)
                return;
            if (holding && S.L.Noodles > 0)
            {
                idle = 0;
                toss = Mathf.Min(1.6f, toss + dt * .3f);
                shake += dt * 8;
                S.L.Toss = toss;
                if (R < dt * 3)
                    K.Play(Sfx.Stir);
                Commit();
            }
            else
                idle += dt;

            if (!holding && S.L.Noodles > 0 && Settled(toss, .3f))
                End();
        }

        public override void Down(Vector2 p)
        {
            if (Done)
                return;
            holding = true;
            if (S.L.Noodles <= 0 && fly <= 0)
            {
                fly = .01f;
                K.Play(Sfx.Plop);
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
            int score = Band(toss, .9f, 1.1f, .65f, 1.35f, 65, 35);
            Grade(score, score >= 90 ? "중불에서 빠르게 섞어 소스가 면에 쏙 스며들었어요" : toss < .9f ? "소스가 흥건하게 남았어요" : "너무 오래 볶아 면이 뻑뻑해요");
        }

        public override (int, string) Timeout()
        {
            S.L.Noodles = 1;
            S.L.Toss = Mathf.Max(toss, .4f);
            Commit();
            return (toss > .3f ? 40 : 10, "누르고 있다가 소스가 스며들면 떼요");
        }

        public override void Skip()
        {
            S.L.Noodles = 1;
            S.L.Toss = 1;
        }

        public override string Measure() => S.L.Noodles > 0 ? $"흡수 {toss * 100:0}%" : "면 넣기 전";

        public override void Gauges(List<Gauge> list)
        {
            if (S.L.Noodles <= 0)
                list.Add(Plain("면 넣기", fly, fly > 0 ? "넣는 중" : "누르기"));
            else
                list.Add(Zone("빠르게 섞기", toss, 1.6f, .9f, 1.1f, toss > 1.25f ? "뻑뻑해요" : toss >= .9f ? "촉촉하게 스며듦!" : toss > .4f ? "흡수 중" : "흥건해요", "스며들면"));
        }

        public override Callout? Shout => S.L.Noodles <= 0 ? new Callout("중불", "#ffd27a") : toss >= .9f && toss <= 1.1f ? new Callout("떼기!", "#a8dcb0") : (Callout?)null;

        public override void Art(PixelCanvas a)
        {
            float shift = holding && S.L.Noodles > 0 ? Mathf.Sin(shake) * 3 : 0;
            Pan(a, .55f, holding ? shake : 0, shift);
            KimchiJeonArt.Knob(a, KnobAt.x, KnobAt.y, 2);
            AlioArt.Colander(a, ColAt.x, ColAt.y, S.L.Noodles <= 0 && fly <= 0, 1);
        }

        public override void ArtTop(PixelCanvas a)
        {
            if (Done)
                return;
            if (fly > 0)
            {
                Vector2 p = Vector2.Lerp(ColAt, Mid, fly) + new Vector2(0, -Mathf.Sin(fly * Mathf.PI) * 26);
                AlioArt.Block(a, p.x, p.y, 1);
                return;
            }

            if (S.L.Noodles <= 0)
                Arrow(a, ColAt.x, ColAt.y - 20);
            else if (holding)
            {
                // Tongs turning the noodles over.
                float ang = shake * .6f;
                Vector2 p = Mid + new Vector2(Mathf.Cos(ang) * 18, Mathf.Sin(ang) * 6 - 4);
                for (int k = 0; k < 30; k++)
                {
                    a.FillRect(Mathf.Round(p.x + k * .7f) - 1, Mathf.Round(p.y - k * .9f), 4, 1, KitchenArt.Out);
                    a.FillRect(Mathf.Round(p.x + k * .7f), Mathf.Round(p.y - k * .9f), 2, 1, KitchenArt.Steel[4]);
                }
            }
        }
    }

    // ====================================================================== 6. 간 보고 스프 조금 더
    internal sealed class AlTasteGame : AlGame, IFlowConfirm
    {
        private static readonly Vector2 SachetAt = new Vector2(282, 140), ForkAt = new Vector2(282, 76);
        private bool addPhase;
        private int tastes, adds;
        private float act, wait;

        public AlTasteGame(KitchenContext k, AlState s) : base(k, s) { }

        public override void Update(float dt, bool active)
        {
            idle += dt;
            act = Mathf.Max(0, act - dt);
            wait = Mathf.Max(0, wait - dt);
            if (Done || !active || wait > 0)
                return;
            if (!addPhase && Settled(tastes, .9f))
            {
                addPhase = true;
                wait = .45f;
            }

        }

        public override void Down(Vector2 p) => AddOnce();
        public bool CanConfirm => !Done && addPhase;
        public string ConfirmLabel => "간 맞추기 완료 · 다음";
        public void ConfirmFlow() { if(CanConfirm) End(); }
        public override void Submit() { if(CanConfirm) ConfirmFlow(); else AddOnce(); }

        private void AddOnce()
        {
            if (Done || wait > 0)
                return;
            idle = 0;
            act = .5f;
            if (!addPhase)
            {
                if (tastes >= 2)
                    return;
                tastes++;
                K.Play(Sfx.Tick);
            }
            else
            {
                if (adds >= 4)
                    return;
                adds++;
                S.L.Powder = 1 / 3f + adds / 6f;
                K.Play(Sfx.Salt);
                Toss(SachetAt + new Vector2(0, -12), Mid + new Vector2(0, -4), AlioArt.PowderC, 10, 24);
            }

            Commit();
        }

        private void End()
        {
            int score = tastes == 1 && adds <= 1 ? 100 : adds == 2 ? 70 : 40;
            Grade(score, score >= 90 ? (adds == 0 ? "맛을 보고 1/3봉으로 마무리했어요" : "맛을 보고 1/6봉만 더했어요") : adds > 1 ? "스프를 너무 넣어 짜요" : "아직 싱거워요");
        }

        public override (int, string) Timeout()
        {
            Commit();
            return (addPhase ? 40 : 10, "맛보기 → 스프 1/6봉");
        }

        public override void Skip() => S.L.Powder = .5f;

        public override string Measure() => addPhase ? $"스프 합계 {AlState.SoupText(S.L.Powder)}" : "맛보기 전";

        private string Taste => S.L.Powder < .42f ? "기본 간 · 추가는 선택" : S.L.Powder < .58f ? "딱 좋아요" : "짜요";

        public override void Gauges(List<Gauge> list)
        {
            if (!addPhase)
                list.Add(Zone("맛보기", tastes, 2, .9f, 1.1f, tastes > 0 ? Taste : "아직", "한 번"));
            else
                list.Add(Plain("스프 조금 더 (선택)", adds / 4f, $"+{adds}/6봉 · 완료로 확정"));
        }

        public override Callout? Shout => tastes > 0 && act > 0 ? new Callout(Taste, S.L.Powder < .42f ? "#ffd27a" : S.L.Powder < .58f ? "#a8dcb0" : "#ff9a8a") : (Callout?)null;

        public override void Art(PixelCanvas a)
        {
            Pan(a, .3f);
            KimchiJeonArt.Knob(a, KnobAt.x, KnobAt.y, 2);
            AlioArt.Sachet(a, SachetAt.x, SachetAt.y, Mathf.Max(0, 1 - S.L.Powder));
            if (act <= 0 || addPhase)
                Fork(a, ForkAt.x, ForkAt.y, false);
        }

        private void Fork(PixelCanvas a, float x, float y, bool noodle)
        {
            for (int k = 0; k < 26; k++)
            {
                a.FillRect(Mathf.Round(x - 8 + k * .6f) - 1, Mathf.Round(y + 10 - k * .8f), 4, 1, KitchenArt.Out);
                a.FillRect(Mathf.Round(x - 8 + k * .6f), Mathf.Round(y + 10 - k * .8f), 2, 1, KitchenArt.Steel[4]);
            }

            // The tines at the low end.
            for (int t = 0; t < 3; t++)
            {
                a.FillRect(Mathf.Round(x - 10 + t * 2) - 1, Mathf.Round(y + 11), 3, 6, KitchenArt.Out);
                a.FillRect(Mathf.Round(x - 10 + t * 2), Mathf.Round(y + 12), 1, 5, KitchenArt.Steel[4]);
            }

            if (noodle)
                AlioArt.Strand(a, x - 12, y + 16, 12, 1.6f, AlioArt.NoodleColor(S.L, S.L.Toss), 3);
        }

        public override void ArtTop(PixelCanvas a)
        {
            if (Done || wait > 0)
                return;
            float t = act > 0 ? 1 - act / .5f : 0;
            if (!addPhase)
            {
                if (act > 0)
                {
                    // The fork dips in and comes up with a noodle.
                    Vector2 p = Vector2.Lerp(ForkAt, Mid + new Vector2(-4, -14), Mathf.Sin(t * Mathf.PI));
                    Fork(a, p.x, p.y, t > .5f);
                }
                else
                    Arrow(a, ForkAt.x, ForkAt.y - 16);
            }
            else if (act <= 0)
                Arrow(a, SachetAt.x, SachetAt.y - 16);
        }
    }

    // ====================================================================== 7. 후추 · 파슬리
    internal sealed class AlFinishGame : AlGame
    {
        private static readonly Vector2 MillAt = new Vector2(286, 70), ParsleyAt = new Vector2(278, 140);
        private bool parsleyPhase;
        private int grinds, pinches;
        private float act, wait;

        public AlFinishGame(KitchenContext k, AlState s) : base(k, s)
        {
            S.L.Pepper = S.L.Parsley = 0;
        }

        public override void Update(float dt, bool active)
        {
            idle += dt;
            act = Mathf.Max(0, act - dt);
            wait = Mathf.Max(0, wait - dt);
            if (Done || !active || wait > 0)
                return;
            if (!parsleyPhase && Settled(grinds, 2))
            {
                parsleyPhase = true;
                wait = .45f;
            }
            else if (parsleyPhase && Settled(pinches, .9f))
                End();
        }

        public override void Down(Vector2 p) => Submit();

        public override void Submit()
        {
            if (Done || wait > 0)
                return;
            idle = 0;
            act = .4f;
            if (!parsleyPhase)
            {
                if (grinds >= 6)
                    return;
                grinds++;
                S.L.Pepper = grinds;
                K.Play(Sfx.Salt);
            }
            else
            {
                if (pinches >= 3)
                    return;
                pinches++;
                S.L.Parsley = pinches;
                K.Play(Sfx.Salt);
                Toss(ParsleyAt + new Vector2(0, -6), Mid + new Vector2(0, -2), AlioArt.ParsleyC, 12, 30);
            }

            Commit();
        }

        private void End()
        {
            int p = Band(grinds, 2, 3, 1, 4, 70, 40), q = Band(pinches, .9f, 1.1f, .9f, 2.1f, 75, 45);
            int score = (p * 2 + q) / 3;
            Grade(score, score >= 90 ? "후추를 갈고 파슬리를 올려 마무리했어요" : p < 100 ? grinds < 2 ? "후추가 모자라요" : "후추가 너무 많아요" : "파슬리는 한 꼬집이에요");
        }

        public override (int, string) Timeout()
        {
            Commit();
            return (parsleyPhase ? 50 : 10, "후추 2~3번 → 파슬리 1꼬집");
        }

        public override void Skip()
        {
            S.L.Pepper = 2;
            S.L.Parsley = 1;
        }

        public override string Measure() => $"후추 {grinds}번 · 파슬리 {pinches}꼬집";

        public override void Gauges(List<Gauge> list)
        {
            if (!parsleyPhase)
                list.Add(Zone("후추 갈기", grinds, 6, 2, 3, $"{grinds}번", "2~3번"));
            else
                list.Add(Zone("파슬리", pinches, 3, .9f, 1.1f, $"{pinches}꼬집", "한 꼬집"));
        }

        public override void Art(PixelCanvas a)
        {
            Pan(a, 0, 0, 0, false);
            KimchiJeonArt.Knob(a, KnobAt.x, KnobAt.y, 0);
            if (parsleyPhase || act <= 0)
                a.Blit(MapoArt.PepperMill, MillAt.x - 6, MillAt.y - 17);
            AlioArt.ParsleyDish(a, ParsleyAt.x, ParsleyAt.y, 1 - pinches / 2f);
        }

        public override void ArtTop(PixelCanvas a)
        {
            if (Done || wait > 0)
                return;
            if (!parsleyPhase)
            {
                if (act > 0)
                {
                    a.Blit(MapoArt.PepperMill, Mid.x - 6 + 8, Mid.y - 50);
                    for (int i = 0; i < 8; i++)
                        a.Blend((int)(Mid.x + 8 + (Hash(i, (int)(K.Time * 20)) - .5f) * 10), (int)(Mid.y - 16 + Hash((int)(K.Time * 20), i) * 14), Hex("#2a2420"));
                }
                else
                    Arrow(a, MillAt.x, MillAt.y - 24);
            }
            else if (act <= 0)
                Arrow(a, ParsleyAt.x, ParsleyAt.y - 16);
        }
    }
}
