using System;
using System.Collections.Generic;
using UnityEngine;
using static FantasyClinaryArk.Px;

namespace FantasyClinaryArk
{
    /// <summary>
    /// One plate of A05 계란볶음밥 as it is being made, carried from step to step so each minigame starts from what
    /// the last one left (the oil poured, how far the 대파 fried, how set the egg was when the rice went in …).
    /// Defaults are the recipe's own values, so a skipped step leaves the dish as the recipe intends.
    /// </summary>
    internal sealed class EggFriedRiceState
    {
        public float Scallion = 1;      // share of the 대파 sliced (from the chop step)
        public float Rounds = 3;        // 식용유 바퀴 (원문: 3바퀴)
        public float OilHeat = .85f;    // how hot the oil was when the 대파 went in (.7-1.05 = 아지랑이가 오를 때)
        public float ScallionFry = 1;   // 1 = golden and fragrant
        public int Eggs = 3;            // 원문: 계란 3알
        public float Curds = 1;         // 0 one sheet … 1 broken into small soft curds
        public float EggSet = .7f;      // how set the egg was when the rice went in (.6-1.0 = 살짝 뭉쳤을 때)
        public float Stuck;             // 0-1 rice stuck to the pan from not being stirred
        public float Soy = 15;          // ml; revised 1-serving batch (archived source: 45~60ml)
        public float Burn = 5;          // seconds the 간장 caught before being mixed (원문: 약 5초)
        public float SoyIn = 1;         // 0-1 of the 간장 tossed through the rice
        public float Msg = .01f;         // normalized measure: 0.01 = 0.1g supplement
        public int Tosses = 8;          // 3분 더 볶기, 8 tosses in the game
        public float Spill;             // rice dropped while plating
        public Action Changed;

        public float SoyLook => SoyIn * Mathf.Clamp(Soy / 15f, 0, 1.5f) * .95f;
        public float BurnLook => SoyIn * Mathf.Clamp01((Burn - 6.5f) / 5f);
        public float ScallionLook => Mathf.Clamp01(Scallion);

        public void Reset()
        {
            var fresh = new EggFriedRiceState();
            Scallion = fresh.Scallion;
            Rounds = 0;
            OilHeat = fresh.OilHeat;
            ScallionFry = 0;
            Eggs = 0;
            Curds = 0;
            EggSet = 0;
            Stuck = 0;
            Soy = 0;
            Burn = 0;
            SoyIn = 0;
            Msg = 0;
            Tosses = 0;
            Spill = 0;
            Changed?.Invoke();
        }

        public static string Spoons(float ml)
        {
            float t = ml / 15f;
            return Mathf.Abs(t - Mathf.Round(t)) < .17f ? $"{Mathf.Round(t):0}큰술" : $"{t:0.#}큰술";
        }

        /// <summary>The result card's one line: the few amounts that make this dish. It has to fit the card (the sim measures it).</summary>
        public string Summary() =>
            $"달걀 {Eggs}알 · 간장 {Spoons(Soy)} {Burn:0.#}초 눌림 · 조미료 {Msg * 10:0.##}g";
    }

    /// <summary>
    /// A05 계란볶음밥, played the way the recipe is cooked: 대파 썰기 → 식용유 3바퀴와 파기름 → 계란 3알 스크램블 →
    /// 살짝 뭉칠 때 밥 넣고 볶기 → 가운데 비우고 간장 5초 태우기 → 미원 넣고 3분 더 볶기 → 그릇에 담기.
    /// </summary>
    internal static class EggFriedRice
    {
        public static PotatoKitchen.CustomCourse Course(Recipe recipe)
        {
            var s = new EggFriedRiceState();
            var course = new PotatoKitchen.CustomCourse
            {
                Dish = "계란볶음밥",
                Stage = recipe.Id,
                FinishLabel = "완성된 볶음밥 보기",
                GoodLine = "파기름 향에 간장 눌은 향까지 제대로 났어. 식기 전에 가져가자.",
                BadLine = "음… 불 앞에서 조금만 더 서두르거나 기다렸으면 좋았을 텐데.",
            };
            s.Changed = () => course.Measure = s.Summary();
            course.Reset = s.Reset;
            course.DrawResult = (art, k) =>
            {
                EggFriedRiceArt.FilledBowl(art, 112, 96, true, s, 1 - s.Spill * .5f, k.Time);
                k.Parts.Draw(art);
            };
            course.Steps = new[]
            {
                new PotatoKitchen.StepDef
                {
                    Name = "대파 얇게 썰기", Time = 15, Demo = PotatoKitchen.Demo.Tap,
                    Make = k => new ScallionSliceStep(k, s),
                    Desc = "재료의 '얇게 썬 대파'를 준비해요. 도마를 톡톡 눌러 대파를 얇게 송송 썰어요. (원문에 대파 분량은 없어서 반 대를 썰어요)",
                    Hint = "도마를 톡톡 눌러 썰기", Clue = "원문 재료 · 대파 - 얇게 썬 대파"
                },
                new PotatoKitchen.StepDef
                {
                    Name = "식용유 3바퀴 · 파기름", Time = 32, Stove = true, Demo = PotatoKitchen.Demo.Circle,
                    Make = k => new OilRoundsGame(k, s),
                    Desc = "웍에 식용유를 3바퀴 둘러 강불로 달궈요. 기름 위로 아지랑이가 오르면 대파를 넣고, 향이 피어오르면 팬을 눌러요.",
                    Hint = "기름병을 팬 둘레로 3바퀴 → 달궈지면 대파 → 향이 나면 팬", Clue = "원문 1~2번 · 식용유 3바퀴, 강불, 파기름"
                },
                new PotatoKitchen.StepDef
                {
                    Name = "계란 3알 스크램블", Time = 26, Stove = true, Demo = PotatoKitchen.Demo.Scrub,
                    Make = k => new EggScrambleGame(k, s),
                    Desc = "계란 3알을 차례로 눌러 깨 넣어요. 흰자가 굳기 시작하면 뒤집개로 팬을 휘저어 몽글몽글한 스크램블을 만들어요.",
                    Hint = "계란 톡톡톡 → 팬 안을 휘젓기", Clue = "원문 3번 · 계란 3알을 까서 올리고 스크램블"
                },
                new PotatoKitchen.StepDef
                {
                    Name = "밥 넣고 볶기", Time = 28, Stove = true, Demo = PotatoKitchen.Demo.Circle,
                    Make = k => new RiceInGame(k, s),
                    Desc = "계란이 익어 살짝 뭉쳐질 때 밥 200g을 넣어요. 밥 양은 원문에 없어 정한 값이에요. 계란이 눌어붙지 않게 손을 멈추지 말고 빙글빙글 볶아요.",
                    Hint = "살짝 뭉칠 때 밥 → 쉬지 말고 빙글빙글", Clue = "원문 4~5번 · 살짝 뭉칠 때 밥, 눌어붙지 않게 볶기"
                },
                new PotatoKitchen.StepDef
                {
                    Name = "간장 5초 태우기", Time = 30, Stove = true, Demo = PotatoKitchen.Demo.Tap,
                    Make = k => new SoyCenterGame(k, s),
                    Desc = "밥을 밀어 가운데를 비우고 간장 1큰술(15ml, 원문에 없어 정한 보완 배합)을 부어요. 약 5초 지글지글 태운 뒤, 더 타기 전에 팬을 눌러 얼른 섞어요.",
                    Hint = "가운데 비우기 → 간장 붓기 → 5초 뒤 팬 누르기", Clue = "원문 6~8 + 보완 · 간장 15ml, 검게 태우기 전에 섞기"
                },
                new PotatoKitchen.StepDef
                {
                    Name = "선택 조미료와 3분 볶기", Time = 26, Stove = true, Demo = PotatoKitchen.Demo.Up,
                    Make = k => new MsgTossGame(k, s),
                    Desc = "선택 조미료는 생략하거나 0.1g까지만 넣고, 웍을 위로 휙휙 털어 약 3분 더 볶아요. 게임에서는 여덟 번 털면 3분이에요.",
                    Hint = "조미료 0~2번 또는 기다리기 → 팬 털기", Clue = "원문 9~10 + 보완 · 선택 조미료 0~0.1g, 3분 더 볶기 (시간 압축)"
                },
                new PotatoKitchen.StepDef
                {
                    Name = "그릇에 담기", Time = 20, Demo = PotatoKitchen.Demo.Right,
                    Make = k => new ScoopRiceGame(k, s),
                    Desc = "뒤집개로 볶음밥을 떠서 오른쪽 그릇에 세 번 옮겨 담아요. 그릇 밖에 놓으면 밥이 흘러요.",
                    Hint = "팬의 밥을 그릇으로 끌기", Clue = "원문 10번 · 예쁘게 그릇에 담으면 완성"
                }
            };
            course.Measure = s.Summary();
            return course;
        }
    }

    /// <summary>Shared bits of the 계란볶음밥 steps: the state, the pan picture and timing.</summary>
    internal abstract class EggFriedRiceGame : RiceGame
    {
        protected readonly EggFriedRiceState S;
        protected float Clock;

        protected EggFriedRiceGame(KitchenContext k, EggFriedRiceState s) : base(k)
        {
            S = s;
            S.Scallion = K.Rice.Scallion;
        }

        protected void Commit() => S.Changed?.Invoke();

        protected bool ScenarioEnd(PixelCanvas a, string key)
        {
            if (a.SpriteFilter == null || !Done || Score != 100 || S.ScallionLook < .95f || S.ScallionFry < .8f || S.ScallionFry > 1.2f || S.Stuck > .05f || S.BurnLook > .05f || S.Rounds < 2.6f || S.Rounds > 3.4f || S.OilHeat < .7f || S.OilHeat > 1.05f) return false;
            if (!(this is OilRoundsGame) && S.Eggs != 3) return false;
            ScenarioCookingSprites.Draw(a, "A05/" + key, Pc.x, Pc.y, 3); return true;
        }

        protected void Grade(int score, string note, Sfx sound)
        {
            if (Done)
                return;
            Commit();
            Finish(score, note, sound);
        }

        protected static int Band(float value, float low, float high, float wideLow, float wideHigh, int mid = 75, int far = 45) =>
            value >= low && value <= high ? 100 : value >= wideLow && value <= wideHigh ? mid : far;

        protected static Gauge Zone(string label, float value, float max, float low, float high, string valueText, string zone)
        {
            Gauge g = Gauge.Meter(label, value / max, valueText);
            g.Segmented = false;
            g.ZoneMin = low / max;
            g.ZoneMax = high / max;
            g.ZoneLabel = zone;
            g.ZoneColor = Hex("#79b28c", .35f);
            return g;
        }

        /// <summary>The wok with the oil and fried 대파 the earlier steps left in it.</summary>
        protected void PanBase(PixelCanvas a, float scallionSpread = 1)
        {
            Stove.Draw(a, K.Time);
            EggFriedRiceArt.Oil(a, K.Time, S.Rounds, 1.1f);
            if (scallionSpread > 0)
                EggFriedRiceArt.Scallions(a, S.ScallionLook, S.ScallionFry, scallionSpread);
        }

        protected void Grains(float x, float y, int count, float spread = 30)
        {
            for (int i = 0; i < count; i++)
                K.Parts.Emit(x + (R - .5f) * spread, y, (R - .5f) * 50, -40 - R * 40, FriedRiceArt.Rice[3 + (int)(R * 1.99f)], .6f, 260, 1,
                    Pc.y + R * 14, true);
        }
    }

    // ====================================================================== 1. 대파 얇게 썰기 (본편 썰기 게임 재사용)
    internal sealed class ScallionSliceStep : CookingGame
    {
        private readonly ChopScallionGame chop;
        private readonly EggFriedRiceState s;

        public ScallionSliceStep(KitchenContext k, EggFriedRiceState s) : base(k)
        {
            chop = new ChopScallionGame(k);
            this.s = s;
        }

        private void Sync()
        {
            s.Scallion = K.Rice.Scallion;
            Done = chop.Done;
            Score = chop.Score;
            Note = chop.Note;
            s.Changed?.Invoke();
        }

        public override void Update(float dt, bool active)
        {
            chop.Update(dt, active);
            if (chop.Done && !Done)
                Sync();
        }

        public override void Down(Vector2 p)
        {
            chop.Down(p);
            if (chop.Done && !Done)
                Sync();
        }

        public override void Submit()
        {
            chop.Submit();
            if (chop.Done && !Done)
                Sync();
        }

        public override (int score, string note) Timeout()
        {
            (int score, string note) result = chop.Timeout();
            s.Scallion = K.Rice.Scallion;
            return result;
        }

        public override void Skip()
        {
            chop.Skip();
            s.Scallion = 1;
        }

        public override void Art(PixelCanvas a) => chop.Art(a);
        public override void ArtTop(PixelCanvas a) => chop.ArtTop(a);
        public override void Gauges(List<Gauge> list) => chop.Gauges(list);
        public override Callout? Shout => chop.Shout;
        public override string Measure() => chop.Measure().Replace("대파 1/2대", "대파 반 대");
    }

    // ====================================================================== 2. 식용유 3바퀴 → 강불 → 파기름
    internal sealed class OilRoundsGame : EggFriedRiceGame
    {
        private enum Phase { Pour, Heat, Fry }
        private const float MaxRounds = 5, HeatLow = .7f, HeatHigh = 1.05f, FryLow = .78f, FryHigh = 1.18f, RimRx = 56, RimRy = 38;
        private static readonly Vector2 Rest = new Vector2(40, 66), Dish = new Vector2(42, 134);
        private Phase phase = Phase.Pour;
        private bool pouring;
        private float rounds, heat, fry, lastAngle, idle, sound, keyRound, keyFrom, dropAnim;
        private Vector2 spout;
        private int roundsScore = 100, heatScore = 100;

        public OilRoundsGame(KitchenContext k, EggFriedRiceState s) : base(k, s)
        {
            S.Rounds = 0;
            S.ScallionFry = 0;
        }

        private float BottleAngle => Mathf.Atan2(spout.y - Pc.y, spout.x - Pc.x);

        public override void Update(float dt, bool active)
        {
            sound -= dt;
            dropAnim = Mathf.Max(0, dropAnim - dt);
            if (!active)
                return;

            switch (phase)
            {
                case Phase.Pour:
                    if (keyRound > 0)
                    {
                        // Keyboard: the round is counted at once; the bottle then travels the rim to show it.
                        keyRound = Mathf.Max(0, keyRound - dt / .42f);
                        float ang = keyFrom + (1 - keyRound) * Mathf.PI * 2;
                        spout = Pc + new Vector2(Mathf.Cos(ang) * RimRx, Mathf.Sin(ang) * RimRy);
                        Drip();
                    }
                    else if (pouring)
                        Drip();

                    S.Rounds = rounds;
                    idle = pouring || keyRound > 0 ? 0 : idle + dt;
                    if (rounds >= 2.9f && !pouring && keyRound <= 0)
                        StartHeat();
                    break;
                case Phase.Heat:
                    heat += dt / 3.2f;
                    Smoke(dt, Mathf.Max(0, heat - 1.1f) * 2, heat > 1.3f);
                    break;
                case Phase.Fry:
                    heat += dt / 9f;
                    fry += dt / 3.4f;
                    S.ScallionFry = fry;
                    Smoke(dt, Mathf.Min(1.4f, fry), fry > FryHigh);
                    if (sound <= 0)
                    {
                        K.Play(Sfx.Sizzle);
                        sound = 1.1f;
                    }
                    break;
            }
        }

        private void Drip()
        {
            if (R < .9f)
                K.Parts.Emit(spout.x + (R - .5f), spout.y, 0, 24, Hex(R < .5f ? "#ecc95a" : "#d4a632"), .25f, 200, 1, spout.y + 6, true);
            if (sound <= 0)
            {
                K.Play(Sfx.Pour);
                sound = .14f;
            }
        }

        public override void Down(Vector2 p)
        {
            if (Done)
                return;
            switch (phase)
            {
                case Phase.Pour:
                    if (Near(p, Rest.x, Rest.y, 24, 30) || InPan(p))
                    {
                        pouring = true;
                        Follow(p, true);
                    }
                    break;
                case Phase.Heat:
                    if (Near(p, Dish.x, Dish.y, 30, 22) || p.x < 70)
                        Submit();
                    break;
                case Phase.Fry:
                    if (InPan(p))
                        Submit();
                    break;
            }
        }

        public override void Move(Vector2 p)
        {
            if (phase == Phase.Pour && pouring)
                Follow(p, false);
        }

        /// <summary>The bottle pours wherever it is held; going round the rim counts the 바퀴.</summary>
        private void Follow(Vector2 p, bool first)
        {
            Vector2 d = p - Pc;
            float ang = Mathf.Atan2(d.y / RimRy, d.x / RimRx);
            float onRim = Mathf.Sqrt(Sq(d.x / RimRx) + Sq(d.y / RimRy));
            spout = Pc + new Vector2(Mathf.Cos(ang) * RimRx, Mathf.Sin(ang) * RimRy) * Mathf.Clamp(onRim, .55f, 1.05f);
            if (!first && onRim > .5f)
                rounds = Mathf.Min(MaxRounds, rounds + Mathf.Abs(Mathf.DeltaAngle(lastAngle * Mathf.Rad2Deg, ang * Mathf.Rad2Deg)) / 360f);
            lastAngle = ang;
        }

        public override void Up(Vector2 p) => pouring = false;

        public override void Submit()
        {
            if (Done)
                return;
            switch (phase)
            {
                case Phase.Pour:
                    if (keyRound <= 0)
                    {
                        keyRound = 1;
                        keyFrom = -Mathf.PI / 2;
                        rounds = Mathf.Min(MaxRounds, rounds + 1);
                        idle = 0;
                    }
                    break;
                case Phase.Heat:
                    AddScallion();
                    break;
                case Phase.Fry:
                    End();
                    break;
            }
        }

        private void StartHeat()
        {
            phase = Phase.Heat;
            pouring = false;
            rounds = Mathf.Round(rounds * 2) / 2;
            S.Rounds = rounds;
            roundsScore = Band(rounds, 2.5f, 3.5f, 1.8f, 4.2f);
            K.Play(Sfx.Tick);
        }

        private void AddScallion()
        {
            phase = Phase.Fry;
            S.OilHeat = heat;
            heatScore = Band(heat, HeatLow, HeatHigh, .45f, 1.3f, 72, 45);
            dropAnim = .35f;
            K.Play(Sfx.Sizzle);
            sound = 1.1f;
            for (int i = 0; i < 22; i++)
                K.Parts.Emit(Pc.x + (R - .5f) * 40, Pc.y - 36, (R - .5f) * 40, 20 + R * 30, R < .5f ? UdonArt.Leaf[4] : UdonArt.Pale[3],
                    .6f, 220, 1, Pc.y - 10 + R * 30, true);
            // Hot oil spits when the wet 대파 goes in; cold oil just swallows it.
            if (heat > HeatLow * .9f)
                for (int i = 0; i < 8; i++)
                    K.Parts.Emit(Pc.x + (R - .5f) * 50, Pc.y - 4, (R - .5f) * 60, -30 - R * 30, Hex("#ffe9a8"), .3f, 200);
        }

        private void End()
        {
            S.ScallionFry = fry;
            int fryScore = Band(fry, FryLow, FryHigh, .5f, 1.45f, 70, 40);
            int score = (roundsScore * 2 + heatScore * 3 + fryScore * 3) / 8;
            string note = roundsScore < 100 ? $"식용유는 3바퀴예요. 이번엔 {rounds:0.#}바퀴 둘렀어요"
                : heatScore < 100 ? heat < HeatLow ? "기름이 덜 달궈졌을 때 대파를 넣었어요. 아지랑이가 오를 때 넣어요" : "기름에서 연기가 난 뒤에 대파를 넣었어요"
                : fryScore < 100 ? fry < FryLow ? "조금 더 두면 파 향이 진하게 올라와요" : "대파가 살짝 탔어요. 노릇할 때 다음으로!"
                : "3바퀴 두른 기름에 파 향이 고소하게 뱄어요";
            Grade(score, note, score >= 90 ? Sfx.Perfect : Sfx.Ok);
        }

        public override (int, string) Timeout()
        {
            S.Rounds = Mathf.Max(rounds, .5f);
            S.ScallionFry = fry;
            Commit();
            return (phase == Phase.Fry ? 50 : phase == Phase.Heat ? 30 : 10, "기름 3바퀴 → 달궈지면 대파 → 향이 나면 팬 누르기");
        }

        public override void Skip()
        {
            S.Rounds = 3;
            S.OilHeat = .85f;
            S.ScallionFry = 1;
        }

        public override string Measure() =>
            $"식용유 {rounds:0.#}바퀴 · 대파 넣을 때 {(S.OilHeat > HeatHigh ? "연기" : S.OilHeat >= HeatLow ? "아지랑이" : "미지근")} · " +
            $"파기름 {(fry > FryHigh ? "진하게" : fry >= FryLow ? "노릇하게" : "살짝")}";

        public override void Gauges(List<Gauge> list)
        {
            switch (phase)
            {
                case Phase.Pour:
                    list.Add(Zone("식용유", rounds, MaxRounds, 2.5f, 3.5f, $"{rounds:0.0}바퀴", "3바퀴"));
                    break;
                case Phase.Heat:
                    list.Add(Zone("기름 온도 · 강불", heat, 1.6f, HeatLow, HeatHigh,
                        heat > HeatHigh ? "연기 나요" : heat >= HeatLow ? "아지랑이!" : "달구는 중", "대파 넣기"));
                    break;
                default:
                    list.Add(Zone("파 향", fry, 1.6f, FryLow, FryHigh, fry > FryHigh ? "타기 직전" : fry >= FryLow ? "고소한 향!" : "볶는 중", "노릇한 구간"));
                    break;
            }
        }

        public override Callout? Shout =>
            Done ? (Callout?)null
            : phase == Phase.Pour ? pouring && rounds >= 2.6f && rounds <= 3.4f ? new Callout("3바퀴!", "#a8dcb0") : (Callout?)null
            : phase == Phase.Heat ? heat > HeatHigh ? new Callout("연기가 나요!", "#ff9a7a") : heat >= HeatLow ? new Callout("대파 넣을 때!", "#a8dcb0") : (Callout?)null
            : fry > FryHigh ? new Callout("타기 직전!", "#ff9a7a")
            : fry >= FryLow ? new Callout("파 향이 올라와요!", "#a8dcb0")
            : (Callout?)null;

        public override void Art(PixelCanvas a)
        {
            if (ScenarioEnd(a, "10_wok_scallion")) return;
            Stove.Draw(a, K.Time);
            EggFriedRiceArt.Oil(a, K.Time, rounds, phase == Phase.Pour ? 0 : heat);
            if (phase == Phase.Fry)
                EggFriedRiceArt.Scallions(a, S.ScallionLook, fry, 1 - dropAnim);
            else
            {
                // The sliced 대파 waiting in a small bowl.
                a.Blit(FriedRiceArt.EmptyBowl, Dish.x - 23, Dish.y - 20);
                EggFriedRiceArt.Scallions(a, S.ScallionLook * .6f, 0, .26f, Dish.x, Dish.y - 7);
            }
        }

        public override void ArtTop(PixelCanvas a)
        {
            if (phase == Phase.Pour)
            {
                bool tipping = pouring || keyRound > 0;
                if (tipping)
                {
                    // Held over the pan, tipped towards the middle so the spout is just above the rim.
                    float r = BottleAngle - Mathf.PI * .5f;
                    a.BlitRotated(KitchenArt.Bottle, Mathf.Round(spout.x - Mathf.Sin(r) * 20), Mathf.Round(spout.y + Mathf.Cos(r) * 20), r, -9, -22);
                }
                else
                    a.BlitRotated(KitchenArt.Bottle, Rest.x, Rest.y, 0, -9, -22);
                if (!Done && !tipping && rounds < .1f)
                    a.Blit(KitchenArt.ArrowDown, Rest.x - 3, Rest.y - 46 + Bob(6, 2));
                return;
            }

            if (Done)
                return;
            if (phase == Phase.Heat && heat >= HeatLow * .85f)
                a.Blit(KitchenArt.ArrowDown, Dish.x - 3, Dish.y - 40 + Bob(6, 2));
            else if (phase == Phase.Fry && fry >= FryLow * .8f)
                a.Blit(KitchenArt.ArrowDown, Pc.x - 3, Pc.y - 64 + Bob(6, 2));
        }
    }

    // ====================================================================== 3. 계란 3알 → 스크램블
    internal sealed class EggScrambleGame : EggFriedRiceGame
    {
        private enum Phase { Crack, Scramble }
        private const int EggCount = 3;
        private static readonly Vector2[] Spots = { new Vector2(258, 56), new Vector2(286, 64), new Vector2(272, 136) };
        private Phase phase = Phase.Crack;
        private int eggs;
        private float set, curds, stroke, sound, crackAnim, sheetAt = -1;
        private bool stirring;
        private Vector2 last, tool;

        public EggScrambleGame(KitchenContext k, EggFriedRiceState s) : base(k, s)
        {
            S.Eggs = 0;
            S.Curds = 0;
            S.EggSet = 0;
            tool = Pc;
        }

        public override void Update(float dt, bool active)
        {
            sound -= dt;
            stroke = Mathf.Max(0, stroke - dt);
            crackAnim = Mathf.Max(0, crackAnim - dt);
            if (!active)
                return;
            if (eggs > 0)
                set = Mathf.Min(1.5f, set + dt / 7f);
            // Left alone, the egg sets into one sheet: an omelette, not a scramble.
            if (set > 1 && curds < .6f && sheetAt < 0)
                sheetAt = set;
            Smoke(dt, .3f + set * .3f, false);
            if (sound <= 0 && eggs > 0)
            {
                K.Play(Sfx.Sizzle);
                sound = 1.3f;
            }

            if (stroke > 0 && !stirring)
                tool = Pc + new Vector2(Mathf.Cos(K.Time * 9) * 30, Mathf.Sin(K.Time * 9) * 16);
            S.Eggs = eggs;
            S.Curds = curds;
            S.EggSet = set;
            if (phase == Phase.Scramble && curds >= 1 && set >= .35f)
                End();
        }

        public override void Down(Vector2 p)
        {
            if (Done)
                return;
            if (phase == Phase.Crack)
            {
                if (Near(p, Spots[eggs].x, Spots[eggs].y, 16, 18) || p.x > 236)
                    Submit();
                return;
            }

            stirring = InPan(p);
            last = p;
        }

        public override void Move(Vector2 p)
        {
            if (phase != Phase.Scramble || !stirring || Done)
                return;
            tool = p;
            float d = (p - last).magnitude;
            last = p;
            if (InPan(p))
                Break(d / 260f);
        }

        public override void Up(Vector2 p) => stirring = false;

        public override void Submit()
        {
            if (Done)
                return;
            if (phase == Phase.Crack)
            {
                Crack();
                return;
            }

            stroke = .4f;
            Break(.16f);
        }

        private void Crack()
        {
            Vector2 at = Spots[eggs];
            eggs++;
            crackAnim = .3f;
            K.Play(Sfx.Tap);
            K.Play(Sfx.Plop);
            for (int i = 0; i < 5; i++)
                K.Parts.Emit(at.x + (R - .5f) * 8, at.y - 4, (R - .5f) * 40, -20 - R * 20, KitchenArt.Ceram[3 + (int)(R * 1.99f)], .5f, 240, 1,
                    at.y + 10, true);
            for (int i = 0; i < 6; i++)
                K.Parts.Emit(Pc.x + (R - .5f) * 30, Pc.y - 8, (R - .5f) * 30, -16 - R * 16, Hex("#fff6dc"), .35f, 160);
            if (eggs == EggCount)
                phase = Phase.Scramble;
        }

        private void Break(float amount)
        {
            float before = curds;
            // Raw egg only smears around; curds form as it sets.
            curds = Mathf.Min(1, curds + amount * Mathf.Lerp(.35f, 1, Mathf.Clamp01(set * 2.5f)));
            if (Mathf.FloorToInt(curds * 10) != Mathf.FloorToInt(before * 10))
            {
                K.Play(Sfx.Stir);
                for (int i = 0; i < 3; i++)
                    K.Parts.Emit(tool.x + (R - .5f) * 10, tool.y, (R - .5f) * 30, -18 - R * 14, FriedRiceArt.Yolk[3], .35f, 200, 1, tool.y + 6, true);
            }
        }

        private void End()
        {
            S.Curds = curds;
            S.EggSet = set;
            int score = sheetAt >= 0 ? 60 : set <= .8f ? 100 : set <= 1.05f ? 80 : 62;
            string note = sheetAt >= 0 ? "젓기 전에 계란이 한 장으로 굳었어요. 흰자가 굳기 시작하면 바로 휘저어요"
                : set <= .8f ? "몽글몽글 부드러운 스크램블이 됐어요" : "스크램블이 조금 단단해졌어요. 더 빨리 휘저어 보세요";
            Grade(score, note, score >= 90 ? Sfx.Perfect : Sfx.Ok);
        }

        public override (int, string) Timeout()
        {
            S.Curds = curds;
            S.EggSet = set;
            S.Eggs = Mathf.Max(eggs, 1);
            Commit();
            return (phase == Phase.Scramble ? 30 + Mathf.RoundToInt(curds * 30) : eggs * 8, "계란 3알을 깨 넣고, 팬 안을 휘저어 스크램블해요");
        }

        public override void Skip()
        {
            S.Eggs = 3;
            S.Curds = 1;
            S.EggSet = .7f;
        }

        public override string Measure() => $"계란 {eggs}알 · {(set <= .8f ? "촉촉한" : "단단한")} 스크램블";

        public override void Gauges(List<Gauge> list)
        {
            if (phase == Phase.Crack)
            {
                list.Add(Gauge.Meter("계란", eggs / (float)EggCount, $"{eggs} / {EggCount}알"));
                return;
            }

            list.Add(Gauge.Meter("스크램블", curds, curds < .3f ? "한 덩어리" : curds < .8f ? "뭉치는 중" : "몽글몽글"));
            list.Add(Gauge.Meter("익힘", set / 1.5f, set < .35f ? "날계란" : set <= .8f ? "촉촉" : set <= 1.05f ? "단단" : "질겨짐",
                set > 1.05f ? Hex("#d0674a") : Hex("#E0A43A")));
        }

        public override Callout? Shout =>
            Done || phase != Phase.Scramble ? (Callout?)null
            : set > .75f && curds < .7f ? new Callout("굳기 전에 저어요!", "#ff9a7a")
            : set > .3f && curds < .1f ? new Callout("휘저어요!", "#a8dcb0")
            : (Callout?)null;

        public override void Art(PixelCanvas a)
        {
            if (ScenarioEnd(a, "12_wok_scramble")) return;
            PanBase(a);
            if (curds < .04f)
                for (int i = 0; i < eggs; i++)
                    EggFriedRiceArt.RawEgg(a, i, set);
            else
                EggFriedRiceArt.Curds(a, Pc.x, Pc.y + 2, 42 - curds * 4, 26, curds, set);

            for (int i = eggs; i < EggCount; i++)
                a.Blit(FriedRiceArt.Egg, Spots[i].x - 9, Spots[i].y - 11);
            for (int i = 0; i < eggs; i++)
                a.Blit(FriedRiceArt.CrackedShell, Spots[i].x - 9 + (i == eggs - 1 && crackAnim > 0 ? Bob(60, 1) : 0), Spots[i].y - 8);
        }

        public override void ArtTop(PixelCanvas a)
        {
            if (Done)
                return;
            if (phase == Phase.Crack)
                a.Blit(KitchenArt.ArrowDown, Spots[eggs].x - 3, Spots[eggs].y - 32 + Bob(6, 2));
            else
            {
                Vector2 tip = K.ShowTool && stirring ? Ptr : stroke > 0 ? tool : Pc + new Vector2(Mathf.Cos(K.Time * 3) * 26, Mathf.Sin(K.Time * 3) * 14);
                a.Blit(KitchenArt.Turner, Mathf.Round(tip.x - 6), Mathf.Round(tip.y - 26));
            }
        }
    }

    // ====================================================================== 4. 살짝 뭉칠 때 밥 → 볶기
    internal sealed class RiceInGame : EggFriedRiceGame
    {
        private enum Phase { Wait, Stir }
        private const float Low = .6f, High = 1f, Turns = 4;
        private static readonly Vector2 Bowl = new Vector2(270, 128);
        private Phase phase = Phase.Wait;
        private float set, turned, lastAngle, idle, stuck, dump, sound, keyStir;
        private int eggScore = 100;
        private bool stirring;

        public RiceInGame(KitchenContext k, EggFriedRiceState s) : base(k, s)
        {
            set = Mathf.Max(S.EggSet, .35f);
            S.Stuck = 0;
        }

        public override void Update(float dt, bool active)
        {
            dump = Mathf.Max(0, dump - dt);
            keyStir = Mathf.Max(0, keyStir - dt);
            sound -= dt;
            if (!active)
                return;
            if (phase == Phase.Wait)
            {
                set = Mathf.Min(1.5f, set + dt / 7f);
                Smoke(dt, .4f, false);
                return;
            }

            // Rice left sitting on the hot pan sticks and scorches.
            idle = stirring || keyStir > 0 ? 0 : idle + dt;
            if (idle > 1.1f)
                stuck = Mathf.Min(1, stuck + dt * .22f);
            S.Stuck = stuck;
            Smoke(dt, .7f + stuck, stuck > .4f);
            if (sound <= 0)
            {
                K.Play(Sfx.Sizzle);
                sound = 1.2f;
            }
        }

        public override void Down(Vector2 p)
        {
            if (Done)
                return;
            if (phase == Phase.Wait)
            {
                if (Near(p, Bowl.x, Bowl.y - 6, 30, 24) || p.x > 226)
                    Submit();
                return;
            }

            stirring = InPan(p);
            lastAngle = Mathf.Atan2(p.y - Pc.y, p.x - Pc.x);
        }

        public override void Move(Vector2 p)
        {
            if (phase != Phase.Stir || !stirring || Done || (p - Pc).magnitude < 10)
                return;
            float angle = Mathf.Atan2(p.y - Pc.y, p.x - Pc.x);
            float delta = Mathf.DeltaAngle(lastAngle * Mathf.Rad2Deg, angle * Mathf.Rad2Deg) * Mathf.Deg2Rad;
            lastAngle = angle;
            Stir(Mathf.Abs(delta) / (Mathf.PI * 2));
        }

        public override void Up(Vector2 p) => stirring = false;

        public override void Submit()
        {
            if (Done)
                return;
            if (phase == Phase.Wait)
            {
                eggScore = Band(set, Low, High, .4f, 1.2f, 75, 55);
                S.EggSet = set;
                phase = Phase.Stir;
                dump = .4f;
                K.Play(Sfx.Plop);
                Grains(Pc.x, Pc.y - 16, 22);
                return;
            }

            keyStir = .45f;
            Stir(.5f);
        }

        private void Stir(float amount)
        {
            float before = turned;
            turned = Mathf.Min(Turns, turned + amount);
            if (Mathf.FloorToInt(turned * 4) != Mathf.FloorToInt(before * 4))
            {
                K.Play(Sfx.Stir);
                Grains(Pc.x, Pc.y - 4, 4, 50);
            }

            if (turned < Turns)
                return;
            int stickScore = Mathf.RoundToInt(100 - stuck * 70);
            int score = (eggScore * 3 + stickScore * 2) / 5;
            string note = eggScore < 100 ? set < Low ? "계란이 덜 뭉쳤을 때 밥을 넣어서 밥알이 질척해요" : "계란이 다 익은 뒤에 밥을 넣었어요. 살짝 뭉칠 때가 좋아요"
                : stickScore < 90 ? "손을 쉬는 동안 밥이 팬에 눌어붙었어요" : "계란과 밥이 고슬고슬하게 섞였어요";
            Grade(score, note, score >= 90 ? Sfx.Perfect : Sfx.Ok);
        }

        public override (int, string) Timeout()
        {
            S.EggSet = set;
            S.Stuck = Mathf.Max(stuck, phase == Phase.Wait ? 0 : .5f);
            Commit();
            return (phase == Phase.Stir ? 35 + Mathf.RoundToInt(turned / Turns * 30) : 15, "계란이 살짝 뭉칠 때 밥을 넣고 쉬지 말고 볶아요");
        }

        public override void Skip()
        {
            S.EggSet = .7f;
            S.Stuck = 0;
        }

        public override string Measure() => $"밥 한 공기 · 계란 {(S.EggSet < Low ? "덜 뭉침" : S.EggSet <= High ? "살짝 뭉침" : "다 익음")} · 눌음 {stuck * 100:0}%";

        public override void Gauges(List<Gauge> list)
        {
            if (phase == Phase.Wait)
            {
                list.Add(Zone("계란 뭉침", set, 1.5f, Low, High, set < Low ? "촉촉" : set <= High ? "살짝 뭉침!" : "다 익음", "밥 넣기"));
                return;
            }

            list.Add(Gauge.Meter("볶기", turned / Turns, $"{Mathf.FloorToInt(turned)} / {Turns:0}바퀴"));
            list.Add(Gauge.Meter("눌어붙음", stuck, stuck < .05f ? "없음" : stuck < .4f ? "조금" : "많이", Hex("#d0674a")));
        }

        public override Callout? Shout =>
            Done ? (Callout?)null
            : phase == Phase.Wait ? set >= Low && set <= High ? new Callout("지금 밥을 넣어요!", "#a8dcb0") : set > High ? new Callout("계란이 다 익어요!", "#ff9a7a") : (Callout?)null
            : idle > 1.1f ? new Callout("눌어붙어요!", "#ff9a7a")
            : (Callout?)null;

        public override void Art(PixelCanvas a)
        {
            if (ScenarioEnd(a, "13_wok_rice")) return;
            float mix = Mathf.Clamp01(turned / Turns);
            PanBase(a, phase == Phase.Wait ? 1 : 1 - mix);
            if (phase == Phase.Wait)
            {
                EggFriedRiceArt.Curds(a, Pc.x, Pc.y + 2, 38, 25, S.Curds, set);
                a.Blit(FriedRiceArt.RiceBowl, Bowl.x - 23, Bowl.y - 20);
                return;
            }

            // The rice drops in as one lump on top of the egg, then spreads as it is tossed.
            float rice = 1 - dump / .4f;
            if (mix < .35f)
                EggFriedRiceArt.Curds(a, Pc.x, Pc.y + 2, 40, 26, S.Curds, set, 0, 1, Mathf.Clamp01((set - 1) * 1.6f));
            float rx = Lerp(24, 48, mix) * Mathf.Sqrt(rice), ry = Lerp(16, 30, mix) * Mathf.Sqrt(rice);
            EggFriedRiceArt.Heap(a, Pc.x + (1 - mix) * 6, Pc.y + 2, rx, ry, 0, 0, 0, S.ScallionLook * mix, S.ScallionFry, stuck, .3f + mix * .3f);
            if (mix >= .15f)
                EggFriedRiceArt.CurdsInRice(a, Pc.x + (1 - mix) * 6, Pc.y + 2, rx, ry, 0, S.Curds, set, 0, Lerp(.6f, 1, mix));
        }

        public override void ArtTop(PixelCanvas a)
        {
            if (Done)
                return;
            if (phase == Phase.Wait && set >= Low * .8f)
                a.Blit(KitchenArt.ArrowDown, Bowl.x - 3, Bowl.y - 44 + Bob(6, 2));
            else if (phase == Phase.Stir)
            {
                Vector2 tip = K.ShowTool && stirring ? Ptr : Pc + new Vector2(Mathf.Cos(K.Time * (keyStir > 0 ? 9 : 3)) * 30, Mathf.Sin(K.Time * (keyStir > 0 ? 9 : 3)) * 18);
                a.Blit(KitchenArt.Turner, Mathf.Round(tip.x - 6), Mathf.Round(tip.y - 26));
            }
        }
    }

    // ====================================================================== 5. 가운데 비우기 → 간장 1큰술 → 5초 태우기 → 얼른 섞기
    internal sealed class SoyCenterGame : EggFriedRiceGame
    {
        private enum Phase { Clear, Pour, Burn, Mix }
        private const float Hole = .55f, MaxSoy = 30, SoyLow = 12, SoyHigh = 18, BurnLow = 4, BurnHigh = 6, MixTime = 1.1f;
        private const float BottleX = 266, BottleY = 112;
        private Phase phase = Phase.Clear;
        private float hole, soy, burn, tilt, keyPour, idle, sound, mix, pushFrom = -1, keyClear;
        private bool pouring;

        public SoyCenterGame(KitchenContext k, EggFriedRiceState s) : base(k, s)
        {
            S.Soy = 0;
            S.Burn = 0;
            S.SoyIn = 0;
        }

        private bool Flowing => (pouring || keyPour > 0) && tilt > .8f;

        private void Mouth(out float x, out float y, out float bx, out float by, out float r)
        {
            float e = tilt * tilt * (3 - 2 * tilt);
            bx = Lerp(BottleX, Pc.x + 40, e);
            by = Lerp(BottleY, Pc.y - 52, e);
            r = Lerp(0, -1.95f, e);
            x = bx + Mathf.Sin(r) * 27;
            y = by - Mathf.Cos(r) * 27;
        }

        public override void Update(float dt, bool active)
        {
            sound -= dt;
            keyPour = Mathf.Max(0, keyPour - dt);
            tilt = Clamp(tilt + (pouring || keyPour > 0 ? dt * 4.5f : -dt * 3.5f), 0, 1);
            if (!active)
                return;
            switch (phase)
            {
                case Phase.Clear:
                    if (keyClear > 0)
                    {
                        keyClear = Mathf.Max(0, keyClear - dt);
                        hole = Mathf.Min(Hole, hole + dt * 1.6f);
                        if (hole >= Hole)
                            StartPour();
                    }
                    break;
                case Phase.Pour:
                    if (Flowing)
                    {
                        if (pouring)
                            soy = Mathf.Min(MaxSoy, soy + dt * 5);
                        Mouth(out float mx, out float my, out _, out _, out _);
                        if (R < .85f)
                            K.Parts.Emit(mx + (R - .5f), my, (Pc.x - mx) * 1.2f, 40, FriedRiceArt.Soy[3], .5f, 240, 1, Pc.y + R * 4, true);
                        if (sound <= 0)
                        {
                            K.Play(Sfx.Sizzle);
                            sound = .45f;
                        }
                    }

                    idle = pouring || keyPour > 0 ? 0 : idle + dt;
                    S.Soy = soy;
                    if (soy >= 5 && !pouring && keyPour <= 0)
                    {
                        phase = Phase.Burn;
                        K.Play(Sfx.Tick);
                    }
                    break;
                case Phase.Burn:
                    burn += dt;
                    S.Burn = burn;
                    Smoke(dt, .8f + burn * .25f, burn > BurnHigh + .5f);
                    if (sound <= 0)
                    {
                        K.Play(Sfx.Sizzle);
                        sound = .6f;
                    }
                    break;
                case Phase.Mix:
                    mix += dt / MixTime;
                    hole = Mathf.Max(0, Hole * (1 - mix * 1.4f));
                    S.SoyIn = Mathf.Clamp01(mix);
                    if (R < dt * 30)
                        Grains(Pc.x, Pc.y - 6, 1, 60);
                    if (mix >= 1)
                        End();
                    break;
            }
        }

        public override void Down(Vector2 p)
        {
            if (Done)
                return;
            switch (phase)
            {
                case Phase.Clear:
                    if (InPan(p))
                        pushFrom = 0;
                    Push(p);
                    break;
                case Phase.Pour:
                    if (Near(p, BottleX, BottleY, 30, 36) || p.x > 226)
                        pouring = true;
                    break;
                case Phase.Burn:
                    if (InPan(p))
                        Submit();
                    break;
            }
        }

        public override void Move(Vector2 p)
        {
            if (phase == Phase.Clear && pushFrom >= 0)
                Push(p);
        }

        /// <summary>Dragging the turner out from the middle pushes the rice to the sides.</summary>
        private void Push(Vector2 p)
        {
            if (pushFrom < 0)
                return;
            float d = Mathf.Sqrt(Sq((p.x - Pc.x) / 60) + Sq((p.y - Pc.y) / 40));
            hole = Mathf.Max(hole, Mathf.Clamp(d * Hole * 1.15f, 0, Hole));
            if (hole >= Hole)
                StartPour();
        }

        public override void Up(Vector2 p)
        {
            pushFrom = -1;
            pouring = false;
        }

        public override void Submit()
        {
            if (Done)
                return;
            switch (phase)
            {
                case Phase.Clear:
                    keyClear = 1;
                    break;
                case Phase.Pour:
                    keyPour = .45f;
                    soy = Mathf.Min(MaxSoy, soy + 15);
                    idle = 0;
                    break;
                case Phase.Burn:
                    phase = Phase.Mix;
                    K.Play(Sfx.Flip);
                    break;
            }
        }

        private void StartPour()
        {
            phase = Phase.Pour;
            hole = Hole;
            pushFrom = -1;
            K.Play(Sfx.Stir);
        }

        private void End()
        {
            S.Soy = soy;
            S.Burn = burn;
            S.SoyIn = 1;
            int soyScore = Band(soy, SoyLow, SoyHigh, 6, 25), burnScore = Band(burn, BurnLow, BurnHigh, 2.5f, 7.5f, 72, 45);
            int score = (soyScore * 2 + burnScore * 3) / 5;
            string note = soyScore < 100 ? soy < SoyLow ? $"간장 {EggFriedRiceState.Spoons(soy)}로는 싱거워요. 1큰술을 넣어요" : $"간장 {EggFriedRiceState.Spoons(soy)}는 짜요. 1큰술이면 돼요"
                : burnScore < 100 ? burn < BurnLow ? "간장을 너무 빨리 섞었어요. 5초쯤 태워야 눌은 향이 나요" : "간장이 타서 쓴맛이 났어요. 5초쯤에 섞어요"
                : "치익! 눌은 간장 향이 밥에 고루 뱄어요";
            Grade(score, note, score >= 90 ? Sfx.Perfect : Sfx.Ok);
        }

        public override (int, string) Timeout()
        {
            S.Soy = Mathf.Max(soy, 15);
            S.Burn = phase == Phase.Burn ? burn : Mathf.Max(burn, 9);
            S.SoyIn = 1;
            Commit();
            return (phase >= Phase.Burn ? 40 : 15, "가운데를 비우고 간장 1큰술, 5초 뒤에 섞어요");
        }

        public override void Skip()
        {
            S.Soy = 15;
            S.Burn = 5;
            S.SoyIn = 1;
        }

        public override string Measure() => $"간장 {soy:0}ml({EggFriedRiceState.Spoons(soy)}) · {burn:0.#}초 태움";

        public override void Gauges(List<Gauge> list)
        {
            switch (phase)
            {
                case Phase.Clear:
                    list.Add(Gauge.Meter("가운데 비우기", hole / Hole, hole >= Hole ? "자리 완성" : "밥을 바깥으로"));
                    break;
                case Phase.Pour:
                    list.Add(Zone("간장", soy, MaxSoy, SoyLow, SoyHigh, $"{soy:0}ml · {EggFriedRiceState.Spoons(soy)}", "1큰술"));
                    break;
                default:
                    list.Add(Zone("간장 태우기", burn, 9, BurnLow, BurnHigh, $"{burn:0.0}초", "약 5초"));
                    break;
            }
        }

        public override Callout? Shout =>
            Done ? (Callout?)null
            : phase == Phase.Pour && pouring ? soy >= SoyLow && soy <= SoyHigh ? new Callout("지금 떼요!", "#a8dcb0") : soy > SoyHigh ? new Callout("짜져요!", "#ff9a7a") : (Callout?)null
            : phase == Phase.Burn ? burn > BurnHigh ? new Callout("타요! 섞어요!", "#ff9a7a") : burn >= BurnLow ? new Callout("지금 섞어요!", "#a8dcb0") : (Callout?)null
            : (Callout?)null;

        public override void Art(PixelCanvas a)
        {
            if (ScenarioEnd(a, "15_wok_finished")) return;
            PanBase(a, 0);
            float bump = phase == Phase.Mix ? Mathf.Abs(Mathf.Sin(mix * Mathf.PI * 3)) * 3 : 0;
            float soyIn = phase == Phase.Mix ? Mathf.Clamp01(mix) * Mathf.Clamp(soy / 15f, 0, 1.5f) * .95f : 0;
            float burnt = phase == Phase.Mix ? Mathf.Clamp01(mix) * Mathf.Clamp01((burn - 6.5f) / 5f) : 0;
            if (hole > .05f && phase != Phase.Mix || mix < .5f)
                EggFriedRiceArt.Puddle(a, K.Time, Pc.x, Pc.y + 2, soy * (phase == Phase.Mix ? 1 - mix * 2 : 1), burn);
            EggFriedRiceArt.Heap(a, Pc.x, Pc.y + 2 - bump, 50, 31, hole, soyIn, burnt, S.ScallionLook, S.ScallionFry, S.Stuck, .55f);
            EggFriedRiceArt.CurdsInRice(a, Pc.x, Pc.y + 2 - bump, 50, 31, hole, S.Curds, S.EggSet, soyIn);
        }

        public override void ArtTop(PixelCanvas a)
        {
            if (phase == Phase.Pour || tilt > 0)
            {
                Mouth(out _, out _, out float bx, out float by, out float r);
                a.BlitRotated(EggFriedRiceArt.SoyBottle, Mathf.Round(bx), Mathf.Round(by), r, -11, -27);
            }
            else if (phase == Phase.Clear)
                a.BlitRotated(EggFriedRiceArt.SoyBottle, BottleX, BottleY, 0, -11, -27);

            if (Done)
                return;
            switch (phase)
            {
                case Phase.Clear:
                {
                    float t = K.Time * 2 % 1;
                    Vector2 tip = K.ShowTool && pushFrom >= 0 ? Ptr : keyClear > 0 ? Pc + new Vector2(28 * (1 - keyClear), 0) : Pc + new Vector2(8 + t * 22, -2);
                    a.Blit(KitchenArt.Turner, Mathf.Round(tip.x - 6), Mathf.Round(tip.y - 26));
                    break;
                }
                case Phase.Pour when !pouring && tilt <= 0 && soy <= 0:
                    a.Blit(KitchenArt.ArrowDown, BottleX - 3, BottleY - 52 + Bob(6, 2));
                    break;
                case Phase.Burn when burn >= BurnLow * .8f:
                    a.Blit(KitchenArt.ArrowDown, Pc.x - 3, Pc.y - 64 + Bob(6, 2));
                    break;
            }
        }
    }

    // ====================================================================== 6. 선택 조미료 0~0.1g → 3분 더 볶기
    internal sealed class MsgTossGame : EggFriedRiceGame, IFlowConfirm
    {
        private enum Phase { Msg, Toss }
        private const float Spoon = .005f, Low = 0, High = .01f;
        private const int Target = 8;
        private static readonly Vector2 Dish = new Vector2(272, 132);
        private Phase phase = Phase.Msg;
        private float msg, idle, toss, spoon, since, sound, swipeFrom = float.NaN;
        private int tosses;

        public MsgTossGame(KitchenContext k, EggFriedRiceState s) : base(k, s)
        {
            S.Msg = 0;
            S.Tosses = 0;
        }

        public override void Update(float dt, bool active)
        {
            toss = Mathf.Max(0, toss - dt);
            spoon = Mathf.Max(0, spoon - dt);
            sound -= dt;
            if (!active)
                return;
            if (phase == Phase.Msg)
            {
                idle = spoon > 0 ? 0 : idle + dt;

                return;
            }

            // A wok left still between tosses starts to catch.
            since += dt;
            if (since > 2.6f)
                S.Stuck = Mathf.Min(1, S.Stuck + dt * .12f);
            Smoke(dt, .9f, S.Stuck > .5f);
            if (sound <= 0)
            {
                K.Play(Sfx.Sizzle);
                sound = 1.2f;
            }
        }

        public override void Down(Vector2 p)
        {
            if (Done)
                return;
            if (phase == Phase.Msg)
            {
                if (Near(p, Dish.x, Dish.y, 30, 22) || p.x > 230)
                    AddOrToss();
                return;
            }

            if (InPan(p))
                swipeFrom = p.y;
        }

        public override void Move(Vector2 p)
        {
            if (phase == Phase.Toss && !float.IsNaN(swipeFrom) && swipeFrom - p.y > 18)
            {
                swipeFrom = float.NaN;
                Toss();
            }
        }

        public override void Up(Vector2 p) => swipeFrom = float.NaN;

        public bool CanConfirm => !Done && phase == Phase.Msg;
        public string ConfirmLabel => "조미료 선택 완료 · 볶기";
        public void ConfirmFlow() { if(CanConfirm) { phase=Phase.Toss; K.Play(Sfx.Tick); } }
        public override void Submit() { if(CanConfirm) ConfirmFlow(); else AddOrToss(); }
        private void AddOrToss()
        {
            if (Done)
                return;
            if (phase == Phase.Msg)
            {
                if (spoon > 0)
                    return;
                msg = Mathf.Min(.1f, msg + Spoon);
                spoon = .4f;
                idle = 0;
                K.Play(Sfx.Salt);
                for (int i = 0; i < 14; i++)
                    K.Parts.Emit(Pc.x + 10 + (R - .5f) * 24, Pc.y - 30, (R - .5f) * 20, 20 + R * 30, EggFriedRiceArt.MsgColor(i), .55f, 200, 1,
                        Pc.y - 4 + R * 16, true);
                return;
            }

            Toss();
        }

        private void Toss()
        {
            if (toss > .15f)
                return;
            tosses++;
            S.Tosses = tosses;
            since = 0;
            toss = .38f;
            K.Play(Sfx.Flip);
            Grains(Pc.x, Pc.y - 18, 14, 70);
            if (tosses >= Target)
                End();
        }

        private void End()
        {
            S.Msg = msg;
            int msgScore = Band(msg, Low, High, 0, .025f, 75, 50);
            int stickScore = Mathf.RoundToInt(100 - S.Stuck * 60);
            int score = (msgScore * 2 + stickScore) / 3;
            string note = msgScore < 100 ? msg < Low ? "미원이 조금 적어요. 조미료는 생략하거나 0.1g까지만 넣어요" : "미원이 많아요. 0.1g이면 충분해요"
                : stickScore < 90 ? "중간에 웍을 쉬어서 밥이 조금 눌었어요" : "3분 동안 고루 볶여 밥알이 고슬고슬해요";
            Grade(score, note, score >= 90 ? Sfx.Perfect : Sfx.Ok);
        }

        public override (int, string) Timeout()
        {
            S.Msg = msg;
            S.Tosses = tosses;
            Commit();
            return (phase == Phase.Toss ? 35 + tosses * 4 : 15, "선택 조미료 0~0.1g → 웍을 위로 털어 3분 볶기");
        }

        public override void Skip()
        {
            S.Msg = .01f;
            S.Tosses = Target;
        }

        private string Minutes => $"{tosses * 180 / Target / 60}:{tosses * 180 / Target % 60:00}";
        public override string Measure() => $"조미료 {msg * 10:0.##}g · {Minutes} 볶음 (실제 3분)";

        public override void Gauges(List<Gauge> list)
        {
            if (phase == Phase.Msg)
            {
                list.Add(Gauge.Meter("선택 조미료", msg / .05f, $"{msg * 10:0.##}g · 완료로 확정"));
                return;
            }

            list.Add(Gauge.Meter("볶기 · 실제 3분", tosses / (float)Target, $"{Minutes} / 3:00"));
        }

        public override Callout? Shout =>
            Done || phase != Phase.Toss ? (Callout?)null
            : since > 2.6f ? new Callout("팬을 털어요!", "#ff9a7a")
            : (Callout?)null;

        public override void Art(PixelCanvas a)
        {
            if (ScenarioEnd(a, "15_wok_finished")) return;
            PanBase(a, 0);
            float jump = toss > 0 ? Mathf.Sin(toss / .38f * Mathf.PI) * 10 : 0;
            float spread = toss > 0 ? 1 + Mathf.Sin(toss / .38f * Mathf.PI) * .08f : 1;
            EggFriedRiceArt.Heap(a, Pc.x, Pc.y + 2 - jump, 50 * spread, 31, 0, S.SoyLook, S.BurnLook, S.ScallionLook, S.ScallionFry, S.Stuck,
                .55f, tosses * 13);
            EggFriedRiceArt.CurdsInRice(a, Pc.x, Pc.y + 2 - jump, 50, 31, 0, S.Curds, S.EggSet, S.SoyLook, 1, tosses * 5);
            // 미원 crystals sit on top until tossed through.
            if (phase == Phase.Msg || tosses < 2)
                for (int i = 0; i < Mathf.RoundToInt(msg * 60); i++)
                    a.FillRect(Mathf.Round(Pc.x + 10 + (Hash(i, 81) - .5f) * 30), Mathf.Round(Pc.y - 8 + (Hash(i, 83) - .5f) * 14 - jump), 1, 1,
                        EggFriedRiceArt.MsgColor(i));
            if (phase == Phase.Msg)
                EggFriedRiceArt.MsgDish(a, Dish.x, Dish.y, 1 - msg * .5f);
        }

        public override void ArtTop(PixelCanvas a)
        {
            if (phase == Phase.Msg)
            {
                // The measuring spoon dips into the dish and tips over the pan.
                float t = spoon > 0 ? 1 - spoon / .4f : 0;
                Vector2 at = spoon > 0 ? Vector2.Lerp(Dish + new Vector2(-6, -18), Pc + new Vector2(16, -40), Mathf.Sin(t * Mathf.PI)) : Dish + new Vector2(-6, -20);
                a.BlitRotated(KitchenArt.Spoon, Mathf.Round(at.x), Mathf.Round(at.y), spoon > 0 ? -.8f * Mathf.Sin(t * Mathf.PI) : .3f, -16, -16);
                if (!Done && msg <= 0)
                    a.Blit(KitchenArt.ArrowDown, Dish.x - 3, Dish.y - 52 + Bob(6, 2));
                return;
            }

            if (!Done && toss <= 0)
                a.Blit(KitchenArt.ArrowUp, Pc.x - 3, Pc.y - 66 + Bob(6, 2));
        }
    }

    // ====================================================================== 7. 그릇에 담기
    internal sealed class ScoopRiceGame : EggFriedRiceGame
    {
        private const int Scoops = 3;
        private static readonly Vector2 Bowl = new Vector2(266, 124);
        private int scoops;
        private float spill, carry = -1, anim;
        private bool holding;

        public ScoopRiceGame(KitchenContext k, EggFriedRiceState s) : base(k, s) => S.Spill = 0;

        private Vector2 Scoop => holding ? Ptr : anim > 0 ? Vector2.Lerp(Pc, Bowl + new Vector2(0, -14), 1 - anim / .5f) - new Vector2(0, Mathf.Sin((1 - anim / .5f) * Mathf.PI) * 18) : Pc;

        public override void Update(float dt, bool active)
        {
            if (anim > 0)
            {
                anim -= dt;
                if (anim <= 0)
                    Land(true);
            }
        }

        public override void Down(Vector2 p)
        {
            if (Done || anim > 0)
                return;
            if (InPan(p))
            {
                holding = true;
                carry = 1;
                K.Play(Sfx.Stir);
            }
        }

        public override void Up(Vector2 p)
        {
            if (!holding)
                return;
            holding = false;
            Land(Near(p, Bowl.x, Bowl.y - 6, 40, 24));
        }

        public override void Submit()
        {
            if (Done || anim > 0 || holding)
                return;
            anim = .5f;
            carry = 1;
            K.Play(Sfx.Stir);
        }

        private void Land(bool inBowl)
        {
            Vector2 at = holding ? Ptr : Scoop;
            carry = -1;
            if (!inBowl)
            {
                // Dropped beside the bowl: the rice scatters on the counter.
                spill += .12f;
                for (int i = 0; i < 16; i++)
                    K.Parts.Emit(at.x + (R - .5f) * 14, at.y, (R - .5f) * 50, -10 - R * 20, FriedRiceArt.Rice[3], .9f, 240, 1, at.y + 12 + R * 6, false);
                K.Play(Sfx.Bad);
                return;
            }

            scoops++;
            K.Play(Sfx.Plop);
            if (scoops >= Scoops)
                End();
        }

        private void End()
        {
            S.Spill = spill;
            int score = Mathf.RoundToInt(Clamp(100 - spill * 150, 40, 100));
            Grade(score, spill <= 0 ? "그릇에 소복하게 담았어요. 계란볶음밥 완성!" : "밥을 조금 흘렸어요. 그릇 위에서 놓아요", score >= 90 ? Sfx.Perfect : Sfx.Ok);
        }

        public override (int, string) Timeout()
        {
            S.Spill = spill + (Scoops - scoops) * .2f;
            Commit();
            return (scoops * 25, "팬의 밥을 뒤집개로 떠서 그릇 위에 놓아요");
        }

        public override void Skip() => S.Spill = 0;
        public override string Measure() => $"그릇에 {scoops}번 담음" + (spill > 0 ? " · 조금 흘림" : "");
        public override void Gauges(List<Gauge> list) => list.Add(Gauge.Meter("담기", scoops / (float)Scoops, $"{scoops} / {Scoops}번"));

        public override void Art(PixelCanvas a)
        {
            // Off the heat for plating: the pan without the burner's flames.
            a.Blit(KitchenArt.Handle, Pc.x + 72, Pc.y - 12);
            a.Blit(KitchenArt.Pan, Pc.x - 86, Pc.y - 62);
            EggFriedRiceArt.Oil(a, K.Time, S.Rounds * .5f, 0);
            float left = 1 - (scoops + (carry > 0 ? .5f : 0)) / Scoops;
            if (left > 0)
            {
                float f = Mathf.Sqrt(left);
                EggFriedRiceArt.Heap(a, Pc.x, Pc.y + 4, 50 * f, 31 * f, 0, S.SoyLook, S.BurnLook, S.ScallionLook, S.ScallionFry, S.Stuck, .55f);
                EggFriedRiceArt.CurdsInRice(a, Pc.x, Pc.y + 4, 50 * f, 31 * f, 0, S.Curds, S.EggSet, S.SoyLook, f);
            }

            EggFriedRiceArt.FilledBowl(a, Bowl.x, Bowl.y, false, S, scoops / (float)Scoops);
        }

        public override void ArtTop(PixelCanvas a)
        {
            if (carry > 0)
            {
                Vector2 at = Scoop;
                EggFriedRiceArt.Heap(a, at.x, at.y - 4, 10, 6, 0, S.SoyLook, S.BurnLook, S.ScallionLook, S.ScallionFry, 0, .55f, 3);
                a.Blit(KitchenArt.Turner, Mathf.Round(at.x - 6), Mathf.Round(at.y - 22));
            }
            else if (!Done)
            {
                a.Blit(KitchenArt.ArrowRight, Pc.x + 46 + Bob(6, 3), Pc.y - 30);
                if (K.ShowTool)
                    a.Blit(KitchenArt.Turner, Mathf.Round(Ptr.x - 6), Mathf.Round(Ptr.y - 26));
            }
        }
    }

    /// <summary>Recipes with their own hand-made course in the lab (instead of the automatic one).</summary>
    internal static class RecipeDishes
    {
        public static PotatoKitchen.CustomCourse Course(Recipe recipe)
        {
            PotatoKitchen.CustomCourse course = recipe.Id switch
            {
            "A01" => EggplantFry.Course(recipe),
            "A06" => KimchiJeon.Course(recipe),
            "A21" => Yukjeon.Course(recipe),
            "A27" => Tangsuyuk.Course(recipe),
            "A17" => SpamMayo.Course(recipe),
            "B02" => Yukhoe.Course(recipe),
            "B04" => JokbalTaco.Course(recipe),
            "B06" => Ochazuke.Course(recipe),
            "A03" => GangDoenjang.Course(recipe),
            "A10" => Tteokguk.Course(recipe),
            "A11" => MapoTofu.Course(recipe),
            "A16" => Sotbap.Course(recipe),
            "A19" => Alio.Course(recipe),
            "A22" => Jokbal.Course(recipe),
            "A18" => ToastCookie.Course(recipe),
            "C11" => PotatoSalad.Course(recipe),
            "C17" => EggSandwich.Course(recipe),
            "C14" => Ramen.Course(recipe),
            "A09" => DoenjangJjigae.Course(recipe),
            "A12" => Miyeokguk.Course(recipe),
            "C10" => Napolitan.Course(recipe),
            "A20" => Tteokbokki.Course(recipe),
            "A08" => Sulbap.Course(recipe),
            "A13" => Bossam.Course(recipe),
            "A15" => Bibimguksu.Course(recipe),
            "A14" => HouseBolognese.Course(recipe),
            "A23" => Jipkoba.Course(recipe),
            "A24" => Jjajang.Course(recipe),
            "A25" => ChadolJjamppong.Course(recipe),
            "B05" => YuzuSherbet.Course(recipe),
            "A26" => Canape.Course(recipe),
            "B03" => WhiteRagu.Course(recipe),
            "B01" => CaesarSalad.Course(recipe),
            "C04" => AjiFry.Course(recipe),
            "C09" => Katsudon.Course(recipe),
            "C20" => OnionRing.Course(recipe),
            "C22" => OysterFry.Course(recipe),
            "C01" => Sausage.Course(recipe),
            "C08" => Mentaiko.Course(recipe),
            "C18" => Sanma.Course(recipe),
            "C21" => Bacon.Course(recipe),
            "C03" => NekoMamma.Course(recipe),
            "C06" => Natto.Course(recipe),
            "C07" => GrilledNori.Course(recipe),
            "C19" => GreenTeaChazuke.Course(recipe),
            "C02" => YesterdayCurry.Course(recipe),
            "C05" => Oden.Course(recipe),
            "C23" => Nikujaga.Course(recipe),
            "C27" => KatsuCurry.Course(recipe),
            "C12" => Nukazuke.Course(recipe),
            "C13" => ChilledWatermelon.Course(recipe),
            "C15" => DaikonTsuma.Course(recipe),
            "C16" => Hiyajiru.Course(recipe),
            "B07" => Melon.Course(recipe),
            "C24" => Yakisoba.Course(recipe),
            "C25" => CrabPonzu.Course(recipe),
            "A05" => EggFriedRice.Course(recipe),
            "A07" => DongpoPork.Course(recipe),
            "A29" => Pizza.Course(recipe),
            "A28" => PulledPork.Course(recipe),
            "B08" => Tiramisu.Course(recipe),
            "C26" => Pudding.Course(recipe),
            _ => null
            };
            return VegetablePreparation.Include(recipe, course);
        }

        public static PotatoKitchen.StepDef[] Steps(Recipe recipe) => Course(recipe)?.Steps;
    }
}
