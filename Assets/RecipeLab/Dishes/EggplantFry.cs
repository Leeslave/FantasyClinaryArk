using System;
using System.Collections.Generic;
using UnityEngine;
using static FantasyClinaryArk.Px;

namespace FantasyClinaryArk
{
    /// <summary>
    /// One A01 가지튀김 as it is being made. The source gives 가지 2개, 설탕 1큰술, 소금 0.5큰술, 감자전분 3~4큰술, 4분,
    /// 전분물 물 0.5컵 + 감자전분 1큰술. It does not give the thickness ("도톰한"), the resting time ("잠시") or the oil
    /// ("넉넉히"), so those are decided values: 1.5~2cm, 8~15분, 1cm.
    /// </summary>
    internal sealed class EggplantState
    {
        public List<float> Thick = new List<float>();   // cm, one entry per round
        public float Sugar = 1, Salt = .5f, Minutes = 10;
        public float[] Even = { 1, 1, 1, 1 };            // seasoning per quarter of the tray
        public float Starch = 3.5f, Coat = 1;
        public float Oil = 1, FryMinutes = 4;
        public float Water = .5f, LaceStarch = 1;
        public float[] Cover = { 1, 1, 1, 1, 1 };
        public float Brown = .95f, Drained = 1;
        public bool Lifted, Plated;
        public Action Changed;

        public EggplantState()
        {
            for (int i = 0; i < 18; i++)
                Thick.Add(1.75f);
        }

        public int Count => Thick.Count;
        public float Sweat => Mathf.Clamp01(Minutes / 10f);

        public RoundLook Look(int i, float brown) => new RoundLook
        {
            Seasoned = Mathf.Clamp01((Sugar + Salt) / 1.5f) * Mathf.Clamp01(Even[Mathf.Clamp(i * 4 / Mathf.Max(1, Count), 0, 3)] + .3f),
            Sweat = Sweat,
            Starch = Mathf.Clamp01(Coat),
            Fry = brown
        };

        public void Reset()
        {
            Thick.Clear();
            Sugar = Salt = Minutes = 0;
            Even = new float[4];
            Starch = Coat = 0;
            Oil = FryMinutes = 0;
            Water = LaceStarch = 0;
            Cover = new float[5];
            Brown = Drained = 0;
            Lifted = Plated = false;
            Changed?.Invoke();
        }

        /// <summary>The result card's one line: the few amounts that make this dish. It has to fit the card (the sim measures it).</summary>
        public string Summary() =>
            $"{Count}조각 · 절임 {Minutes:0}분 · 기름 {Oil:0.#}cm · 튀김 {FryMinutes:0.#}분";
    }

    /// <summary>
    /// A01 가지튀김 played the way the recipe is made: 도톰한 원형으로 썰기 → 설탕 1큰술 · 소금 0.5큰술 뿌리고 두기 →
    /// 닦지 말고 감자전분 3~4큰술 → 기름 넉넉히, 4분 튀기기 → 전분물 부어 튀김꽃 → 건져 기름 빼고 그대로 접시에.
    /// </summary>
    internal static class EggplantFry
    {
        public static PotatoKitchen.CustomCourse Course(Recipe recipe)
        {
            var s = new EggplantState();
            var course = new PotatoKitchen.CustomCourse
            {
                Dish = "가지튀김",
                Stage = recipe.Id,
                FinishLabel = "완성된 가지튀김 보기",
                GoodLine = "겉은 바삭, 속은 촉촉해. 튀김꽃이 과자처럼 부서져.",
                BadLine = "음… 눅눅하네. 다음엔 튀김꽃이 노릇해질 때까지 기다려 보자.",
            };
            s.Changed = () => course.Measure = s.Summary();
            course.Reset = s.Reset;
            course.DrawResult = (art, k) =>
            {
                EggplantGame.ResultPlate(art, s, k.Time);
                k.Parts.Draw(art);
            };
            course.Steps = new[]
            {
                new PotatoKitchen.StepDef
                {
                    Name = "가지 2개 도톰한 원형으로 썰기", Time = 50, Demo = PotatoKitchen.Demo.Tap,
                    Make = k => new SliceEggplantGame(k, s),
                    Desc = "가지 2개를 너무 얇지 않게 도톰한 원형으로 썰어요. 원문에 두께가 없어 1.5~2cm로 정했어요. 칼이 알맞은 두께에 왔을 때 눌러요. 꼭지 쪽 끝은 버려요.",
                    Hint = "칼이 1.5~2cm에 오면 썰기 · 가지 2개", Clue = "원문 1 · 너무 얇지 않게 도톰한 원형으로"
                },
                new PotatoKitchen.StepDef
                {
                    Name = "설탕 · 소금 뿌리고 두기", Time = 50, Demo = PotatoKitchen.Demo.Tap,
                    Make = k => new SeasonEggplantGame(k, s),
                    Desc = "가지에 설탕 1큰술, 소금 0.5큰술을 골고루 뿌려요. 간간해야 맛있어요. 그대로 두면 가지에서 물이 배어 나와요. 원문엔 '잠시'라고만 있어 물방울이 송골송골 맺히는 8~15분으로 정했어요. 게임에서는 1초가 1분이에요.",
                    Hint = "설탕 1큰술 → 소금 0.5큰술 → 물방울이 맺히면 다음", Clue = "원문 2~3 · 설탕 1큰술, 소금 0.5큰술. 잠시 두어 수분이 배어 나오게"
                },
                new PotatoKitchen.StepDef
                {
                    Name = "닦지 말고 감자전분 묻히기", Time = 36, Demo = PotatoKitchen.Demo.Tap,
                    Make = k => new StarchEggplantGame(k, s),
                    Desc = "배어 나온 물은 닦지 말고 감자전분 3~4큰술을 뿌린 뒤 손으로 굴려 골고루 묻혀요. 물기가 풀 역할을 해요. 엉기설기 뭉친 덩어리가 있어도 괜찮아요.",
                    Hint = "전분 3~4큰술 → 손으로 골고루", Clue = "원문 4 · 수분은 닦지 말고 감자전분 3~4큰술"
                },
                new PotatoKitchen.StepDef
                {
                    Name = "기름 넉넉히 두르고 4분 튀기기", Time = 50, Stove = true, Demo = PotatoKitchen.Demo.Tap,
                    Make = k => new FryEggplantGame(k, s),
                    Desc = "팬에 식용유를 넉넉히 둘러요. 원문에 양이 없어 가지가 반쯤 잠기는 1cm 정도로 정했어요. 기름이 달궈지면 가지를 넣고 4분 정도 튀겨요. 게임에서는 1초가 15초예요.",
                    Hint = "기름 1cm → 가지 넣기 → 4분이 되면 누르기", Clue = "원문 5 · 식용유를 넉넉히, 4분 정도 튀긴다"
                },
                new PotatoKitchen.StepDef
                {
                    Name = "전분물 부어 튀김꽃 만들기", Time = 56, Stove = true, Demo = PotatoKitchen.Demo.Tap,
                    Make = k => new LaceGame(k, s),
                    Desc = "물 0.5컵에 감자전분 1큰술을 풀어요. 전부 붓지 않고 숟가락으로 조금씩 흩뿌려요. 원문에 없어 정한 값: 컵 200mL, 쓸 양은 2~3큰술이에요. 기름이 튀면 멈추고 거리를 둬요. 노릇하고 바삭해지면 건져요.",
                    Hint = "전분물 젓기 → 2~3큰술만 조금씩 → 노릇하면 건지기", Clue = "원문 6~7 · 전분물을 기름 위에 골고루. 노릇하고 바삭해지면"
                },
                new PotatoKitchen.StepDef
                {
                    Name = "건져 기름 빼고 접시에 그대로", Time = 30, Demo = PotatoKitchen.Demo.Tap,
                    Make = k => new PlateEggplantGame(k, s),
                    Desc = "튀김꽃째 한 판으로 건져 기름이 뚝뚝 떨어지지 않을 때까지 빼고, 부수지 말고 접시에 그대로 담아요.",
                    Hint = "건지기 → 기름이 멎으면 접시로", Clue = "원문 7 · 건져 기름을 빼고 접시에 그대로 담아 낸다"
                }
            };
            course.Measure = s.Summary();
            return course;
        }
    }

    // ====================================================================== shared
    internal abstract class EggplantGame : LabGame
    {
        protected readonly EggplantState S;
        protected static readonly Vector2 PanC = new Vector2(150, 100);
        protected const float PanRx = 90, PanRy = 56;
        protected const float RoundD = EggplantArt.Diameter * EggplantArt.Ppcm;

        protected EggplantGame(KitchenContext k, EggplantState s) : base(k) => S = s;

        protected override void Commit() => S.Changed?.Invoke();

        protected static float SidePx(float cm) => Mathf.Clamp(cm * EggplantArt.Ppcm * .45f, 1, 9);

        /// <summary>Where each round sits on the tray, in rows of up to 7.</summary>
        protected static Vector2 TraySpot(int i, int n, Vector2 c)
        {
            int cols = Mathf.Max(1, Mathf.CeilToInt(n / 3f));
            int row = i / cols, col = i % cols;
            return new Vector2(c.x + (col - (cols - 1) / 2f) * 30 + (row % 2) * 3, c.y - 22 + row * 23);
        }

        protected static float TrayW(int n) => Mathf.Max(3, Mathf.CeilToInt(n / 3f)) * 30 + 16;

        protected static Vector2[] PanSpots(int n) => EggplantArt.Spots(n, 64, 30, 28, 18);

        /// <summary>The rounds in the pan, back rows first.</summary>
        protected void PanRounds(PixelCanvas a, int n, float brown, float cx, float cy, float scale, bool fizz, float lift = 0)
        {
            Vector2[] spots = PanSpots(S.Count);
            for (int i = 0; i < n && i < spots.Length; i++)
            {
                Vector2 p = spots[i] * scale;
                float t = S.Thick[i];
                RoundLook l = S.Look(i, brown);
                EggplantArt.Round(a, cx + p.x, cy + p.y - lift, RoundD * scale, SidePx(t) * scale, l, i * 7 + 3);
                if (fizz)
                    EggplantArt.Fizz(a, cx + p.x, cy + p.y + 2, RoundD * scale / 2, RoundD * scale / 3, 1, K.Time, i);
            }
        }

        /// <summary>The whole fried sheet: lace with the rounds set in it, as it comes out of the pan.</summary>
        protected static void Sheet(PixelCanvas a, EggplantState s, float cx, float cy, float scale, float time)
        {
            float lace = Mathf.Max(.2f, s.Brown + .05f);
            EggplantArt.Lace(a, cx, cy + 2 * scale, 84 * scale, 50 * scale, s.Cover, lace, time, false);
            Vector2[] spots = PanSpots(s.Count);
            for (int i = 0; i < s.Count && i < spots.Length; i++)
            {
                Vector2 p = spots[i] * scale;
                EggplantArt.Round(a, cx + p.x, cy + p.y, RoundD * scale, SidePx(s.Thick[i]) * scale, s.Look(i, s.Brown), i * 7 + 3);
            }

            // A few strands lie over the rounds too.
            EggplantArt.Lace(a, cx, cy, 80 * scale, 44 * scale, s.Cover, lace, time, false, .35f, 7);
        }

        public static void ResultPlate(PixelCanvas a, EggplantState s, float time)
        {
            EggplantArt.Plate(a, 98, 104, 82, 52);
            if (s.Count == 0)
                return;
            // Oil the sheet still holds shows as a shiny pool on the plate.
            float grease = Mathf.Clamp01(1 - s.Drained);
            if (grease > .2f)
                a.Ellipse(98, 108, 60 * grease + 20, 30 * grease + 10, Rgba(212, 166, 50, .35f));
            Sheet(a, s, 98, 100, .82f, time);
            for (int i = 0; i < 3; i++)
            {
                float drift = (time * 4 + i * 5) % 6;
                for (int j = 0; j < 16; j++)
                {
                    float rise = j + drift;
                    float sx = 80 + i * 18 + Mathf.Sin(rise * .28f - time * 1.6f + i * 2.1f) * (1 + rise * .1f);
                    a.Blend(Mathf.RoundToInt(sx), Mathf.RoundToInt(70 - rise), new Color32(255, 250, 240, 255), .16f * Mathf.Clamp01(j / 3f) * (1 - rise / 22f));
                }
            }
        }
    }

    // ====================================================================== 1. 썰기
    internal sealed class SliceEggplantGame : EggplantGame
    {
        private const float Length = 16, Speed = 1.4f, Low = 1.5f, High = 2f, StemX = 268, Cy = 116, MaxW = 3.2f;
        private static PixelSprite board;
        private readonly List<float> cuts = new List<float>();   // every round, both 가지
        private int which;
        private float done, knife, chop, slideIn = 1, fly;       // done: cm already cut off this 가지

        public SliceEggplantGame(KitchenContext k, EggplantState s) : base(k, s) => S.Thick.Clear();

        private float Left => Length - done;
        private float Width => Mathf.Min(knife, Left);

        public override void Update(float dt, bool active)
        {
            chop = Mathf.Max(0, chop - dt);
            fly = Mathf.Min(1, fly + dt * 3);
            slideIn = Mathf.Min(1, slideIn + dt * 2);
            if (!active || Done || slideIn < 1)
                return;
            knife = Mathf.Min(MaxW, knife + dt * Speed);
        }

        public override void Down(Vector2 p) => Submit();

        public override void Submit()
        {
            if (Done || slideIn < 1 || knife < .6f)
                return;
            float w = Width;
            cuts.Add(w);
            S.Thick.Add(w);
            done += w;
            knife = 0;
            chop = .18f;
            fly = 0;
            K.Play(Sfx.Stamp);
            K.Shake = .1f;
            for (int i = 0; i < 5; i++)
                K.Parts.Emit(StemX - Left * EggplantArt.Ppcm, Cy, (R - .5f) * 30, -20 - R * 20, EggplantArt.FleshC, .4f, 120, 1, Cy + 16, true);
            // What is left by the stem: a thick enough end is one more round, a sliver is thrown away.
            if (Left < 1.2f || Left < Low && Left > 0)
            {
                if (Left >= 1.2f)
                {
                    cuts.Add(Left);
                    S.Thick.Add(Left);
                }

                done = Length;
                NextEggplant();
            }

            Commit();
        }

        private void NextEggplant()
        {
            which++;
            if (which >= 2)
            {
                End();
                return;
            }

            done = 0;
            knife = 0;
            slideIn = 0;
        }

        private void End()
        {
            int score = 0, n = 0;
            float thin = 9, thick = 0;
            foreach (float w in cuts)
            {
                score += Band(w, Low, High, 1, 2.6f, 70, 35);
                n++;
                thin = Mathf.Min(thin, w);
                thick = Mathf.Max(thick, w);
            }

            score = n == 0 ? 0 : score / n;
            string note = score >= 90 ? $"도톰한 원형 {n}조각, 두께가 고르게 1.5~2cm예요"
                : thin < 1 ? "너무 얇은 조각이 있어요. 튀기면 흐물흐물해져요"
                : thick > 2.6f ? "너무 두꺼운 조각이 있어요. 속이 덜 익어요"
                : "두께가 조금 들쭉날쭉해요";
            Grade(score, note);
        }

        public override (int, string) Timeout()
        {
            // Whatever is left is cut for the next steps.
            while (which < 2)
            {
                while (Left >= 1.75f + 1.2f)
                {
                    S.Thick.Add(1.75f);
                    done += 1.75f;
                }

                S.Thick.Add(Left);
                which++;
                done = 0;
            }

            Commit();
            return (Mathf.Min(60, cuts.Count * 4), "칼이 1.5~2cm에 왔을 때 눌러 썰어요");
        }

        public override void Skip()
        {
            S.Thick.Clear();
            for (int i = 0; i < 18; i++)
                S.Thick.Add(1.75f);
        }

        public override string Measure() => $"가지 2개 · {cuts.Count}조각 · 평균 {(cuts.Count == 0 ? 0 : Average()):0.0}cm";

        private float Average()
        {
            float t = 0;
            foreach (float w in cuts)
                t += w;
            return t / cuts.Count;
        }

        public override void Gauges(List<Gauge> list)
        {
            if (!Done && which < 2)
                list.Add(Zone($"가지 {which + 1}/2 · 두께", Width, 3.5f, Low, High, $"{Width:0.0}cm", "1.5~2cm"));
        }

        public override Callout? Shout =>
            Done || slideIn < 1 ? (Callout?)null
            : Width >= Low && Width <= High ? new Callout("지금 썰기!", "#a8dcb0")
            : Width > 2.6f ? new Callout("너무 두꺼워요", "#ffb08a") : (Callout?)null;

        public override void Art(PixelCanvas a)
        {
            board ??= KitchenArt.CuttingBoard(236, 104);
            a.Blit(board, 42, 44);
            const float r = EggplantArt.Diameter / 2 * EggplantArt.Ppcm;
            // Cut rounds pile up at the left of the board; the newest flies there from the knife.
            for (int i = 0; i < cuts.Count; i++)
            {
                Vector2 to = PileSpot(i);
                if (i == cuts.Count - 1 && fly < 1 && which < 2)
                {
                    Vector2 from = new Vector2(StemX - Left * EggplantArt.Ppcm - 4, Cy);
                    to = Vector2.Lerp(from, to, fly) + new Vector2(0, -Mathf.Sin(fly * Mathf.PI) * 18);
                }

                EggplantArt.Round(a, to.x, to.y, RoundD, SidePx(cuts[i]), default, i * 7 + 3);
            }

            if (which >= 2)
                return;
            float x0 = StemX - Left * EggplantArt.Ppcm + (1 - slideIn) * 70;
            EggplantArt.Whole(a, x0, StemX + (1 - slideIn) * 70, Cy, r, which * 5 + 1, done > 0);
            // The second 가지 waits at the top of the board.
            if (which == 0)
                EggplantArt.Whole(a, 172, StemX - 4, 64, r * .92f, 6, false);
        }

        private static Vector2 PileSpot(int i) => new Vector2(64 + (i % 5) * 20 + (i / 5 % 2) * 6, 66 + (i / 5) * 19);

        public override void ArtTop(PixelCanvas a)
        {
            if (Done || which >= 2 || slideIn < 1)
                return;
            float x = StemX - Left * EggplantArt.Ppcm + Width * EggplantArt.Ppcm;
            const float r = EggplantArt.Diameter / 2 * EggplantArt.Ppcm;
            Knife(a, x, chop > 0 ? Cy + r - 1 : Cy - r + 4);
        }
    }

    // ====================================================================== 2. 설탕 · 소금 · 두기
    internal sealed class SeasonEggplantGame : EggplantGame
    {
        private enum Phase { Sugar, Salt, Rest }
        private static readonly Vector2 Tray = new Vector2(146, 98), SugarAt = new Vector2(286, 72), SaltAt = new Vector2(286, 128);
        private Phase phase;
        private int sugar, salt;
        private float act, minutes, wait;

        public SeasonEggplantGame(KitchenContext k, EggplantState s) : base(k, s)
        {
            S.Sugar = S.Salt = S.Minutes = 0;
            S.Even = new float[4];
        }

        private float Sugar => sugar * .25f;
        private float Salt => salt * .25f;

        public override void Update(float dt, bool active)
        {
            idle += dt;
            act = Mathf.Max(0, act - dt);
            wait = Mathf.Max(0, wait - dt);
            if (!active || Done || wait > 0)
                return;
            if (phase == Phase.Sugar && Settled(Sugar, .9f))
            {
                phase = Phase.Salt;
                wait = .3f;
            }
            else if (phase == Phase.Salt && Settled(Salt, .45f))
            {
                phase = Phase.Rest;
                wait = .3f;
            }
            else if (phase == Phase.Rest)
            {
                minutes += dt;
                S.Minutes = minutes;
                if (minutes > 30)
                    Submit();
                Commit();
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
                case Phase.Sugar:
                    S.Even[sugar % 4] += .25f;
                    Sprinkle(sugar % 4, 4);
                    sugar++;
                    S.Sugar = Sugar;
                    K.Play(Sfx.Salt);
                    break;
                case Phase.Salt:
                    S.Even[salt % 2 * 2] += .25f;
                    S.Even[salt % 2 * 2 + 1] += .25f;
                    Sprinkle(salt % 2, 2);
                    salt++;
                    S.Salt = Salt;
                    K.Play(Sfx.Salt);
                    break;
                default:
                    End();
                    return;
            }

            act = .35f;
            Commit();
        }

        private float SpanX(int part, int parts)
        {
            float w = TrayW(S.Count) - 20;
            return Tray.x - w / 2 + (part + .5f) * w / parts;
        }

        private void Sprinkle(int part, int parts)
        {
            float x = SpanX(part, parts), w = (TrayW(S.Count) - 20) / parts;
            for (int i = 0; i < 26; i++)
                K.Parts.Emit(x + (R - .5f) * w, Tray.y - 50, (R - .5f) * 6, 30 + R * 20, Hex(R < .5f ? "#ffffff" : "#efece2"), .8f, 140, 1,
                    Tray.y - 30 + R * 60, true);
        }

        private void End()
        {
            int sg = Band(Sugar, .9f, 1.1f, .5f, 1.5f), sl = Band(Salt, .45f, .55f, .25f, .8f);
            float min = Mathf.Min(Mathf.Min(S.Even[0], S.Even[1]), Mathf.Min(S.Even[2], S.Even[3]));
            float max = Mathf.Max(Mathf.Max(S.Even[0], S.Even[1]), Mathf.Max(S.Even[2], S.Even[3]));
            int even = max <= 0 ? 0 : min / max > .7f ? 100 : min / max > .4f ? 70 : 40;
            int rest = Band(minutes, 8, 15, 4, 22, 70, 35);
            int score = (sg * 2 + sl * 2 + even + rest * 3) / 8;
            string note = score >= 90 ? $"간간하게 뿌리고 {minutes:0}분, 물방울이 송골송골 맺혔어요"
                : rest < 100 ? minutes < 8 ? "물이 덜 나왔어요. 전분이 잘 안 붙어요" : "너무 오래 둬서 물이 쟁반에 고였어요"
                : sg < 100 ? "설탕이 1큰술이 아니에요"
                : sl < 100 ? "소금이 0.5큰술이 아니에요"
                : "한쪽에만 뿌렸어요. 골고루 뿌려요";
            Grade(score, note);
        }

        public override (int, string) Timeout()
        {
            Commit();
            return ((int)phase * 20, "설탕 1큰술, 소금 0.5큰술을 뿌리고 물이 맺히면 다음으로");
        }

        public override void Skip()
        {
            S.Sugar = 1;
            S.Salt = .5f;
            S.Minutes = 10;
            S.Even = new float[] { .5f, .5f, .5f, .5f };
        }

        public override string Measure() => $"설탕 {Sugar:0.##}큰술 · 소금 {Salt:0.##}큰술 · {minutes:0}분";

        public override void Gauges(List<Gauge> list)
        {
            switch (phase)
            {
                case Phase.Sugar:
                    list.Add(Zone("설탕", Sugar, 2, .9f, 1.1f, $"{Sugar:0.##}큰술", "1큰술"));
                    break;
                case Phase.Salt:
                    list.Add(Zone("소금", Salt, 1, .45f, .55f, $"{Salt:0.##}큰술", "0.5큰술"));
                    break;
                default:
                    list.Add(Zone("그대로 두기 · 물 배어 나오기", minutes, 25, 8, 15, $"{minutes:0}분", "송골송골"));
                    break;
            }
        }

        public override Callout? Shout =>
            phase == Phase.Rest && minutes >= 8 && minutes <= 15 ? new Callout("물방울이 맺혔어요!", "#a8dcb0")
            : phase == Phase.Rest && minutes > 18 ? new Callout("물이 고여요", "#ffb08a") : (Callout?)null;

        public override void Art(PixelCanvas a)
        {
            int n = S.Count;
            EggplantArt.Tray(a, Tray.x, Tray.y + 6, TrayW(n), 92);
            // The water that comes out pools on the tray if it is left too long.
            if (minutes > 12)
                a.Ellipse(Tray.x, Tray.y + 40, Mathf.Min(1, (minutes - 12) / 12) * TrayW(n) * .45f, 5, Rgba(200, 220, 228, .45f));
            for (int i = 0; i < n; i++)
            {
                Vector2 p = TraySpot(i, n, Tray);
                RoundLook l = S.Look(i, 0);
                l.Seasoned = Mathf.Clamp01(S.Even[Mathf.Clamp((int)((p.x - (Tray.x - (TrayW(n) - 20) / 2)) / ((TrayW(n) - 20) / 4)), 0, 3)] * 1.6f);
                l.Sweat = Mathf.Clamp01(minutes / 10f);
                EggplantArt.Round(a, p.x, p.y, RoundD, SidePx(S.Thick[i]), l, i * 7 + 3);
            }

            a.Blit(PuddingArt.SugarBowl, SugarAt.x - 15, SugarAt.y - 9);
            a.Blit(KitchenArt.Shaker, SaltAt.x - 10, SaltAt.y - 15);
        }

        public override void ArtTop(PixelCanvas a)
        {
            if (Done)
                return;
            switch (phase)
            {
                case Phase.Sugar:
                    if (act > 0)
                        DongpoArt.Spoon(a, SpanX((sugar - 1) % 4, 4), Tray.y - 46, Color.white, 1 - act / .35f, true);
                    else
                        Arrow(a, SugarAt.x, SugarAt.y - 14);
                    break;
                case Phase.Salt:
                    if (act > 0)
                        DongpoArt.Spoon(a, SpanX((salt - 1) % 2, 2), Tray.y - 46, Color.white, 1 - act / .35f, true);
                    else
                        Arrow(a, SaltAt.x, SaltAt.y - 20);
                    break;
            }
        }
    }

    // ====================================================================== 3. 감자전분
    internal sealed class StarchEggplantGame : EggplantGame
    {
        private enum Phase { Starch, Coat }
        private static readonly Vector2 Tray = new Vector2(146, 98), BagAt = new Vector2(288, 96);
        private Phase phase;
        private int spoons, rubs;
        private float act, wait;

        public StarchEggplantGame(KitchenContext k, EggplantState s) : base(k, s)
        {
            S.Starch = 0;
            S.Coat = 0;
        }

        private float Starch => spoons * .5f;
        // The water drawn out is the glue: less water, less starch sticks per pass.
        private float Coat => Mathf.Min(1.2f, rubs * .2f * (.45f + .55f * S.Sweat)) * Mathf.Clamp01(Starch / 3f);

        public override void Update(float dt, bool active)
        {
            idle += dt;
            act = Mathf.Max(0, act - dt);
            wait = Mathf.Max(0, wait - dt);
            if (!active || Done || wait > 0)
                return;
            if (phase == Phase.Starch && Settled(Starch, 3))
            {
                phase = Phase.Coat;
                wait = .3f;
            }
            else if (phase == Phase.Coat && Settled(Coat, .9f))
                End();
        }

        public override void Down(Vector2 p) => Submit();

        public override void Submit()
        {
            if (Done || wait > 0)
                return;
            idle = 0;
            act = .35f;
            if (phase == Phase.Starch)
            {
                float x = SpanX(spoons % 3);
                for (int i = 0; i < 30; i++)
                    K.Parts.Emit(x + (R - .5f) * 40, Tray.y - 50, (R - .5f) * 8, 30 + R * 20, EggplantArt.StarchC, .8f, 140, 1, Tray.y - 30 + R * 60, true);
                spoons++;
                S.Starch = Starch;
                K.Play(Sfx.Salt);
            }
            else
            {
                rubs++;
                K.Play(Sfx.Stir);
                for (int i = 0; i < 8; i++)
                    K.Parts.Emit(HandX() + (R - .5f) * 30, Tray.y + (R - .5f) * 30, (R - .5f) * 20, -10 - R * 10, EggplantArt.StarchC, .5f, 30, 1,
                        float.NaN, false, true);
            }

            S.Coat = Coat;
            Commit();
        }

        private float SpanX(int part)
        {
            float w = TrayW(S.Count) - 20;
            return Tray.x - w / 2 + (part + .5f) * w / 3;
        }

        private float HandX() => Tray.x - (TrayW(S.Count) - 40) / 2 + (rubs % 5) / 4f * (TrayW(S.Count) - 40);

        private void End()
        {
            int st = Band(Starch, 3, 4, 2, 5), ct = Band(Coat, .9f, 1.21f, .6f, 1.21f, 70, 35);
            int score = (st * 2 + ct * 3) / 5;
            string note = score >= 90 ? "물기에 전분이 붙어 하얗게 옷을 입었어요. 뭉친 곳도 괜찮아요"
                : ct < 100 ? S.Sweat < .7f ? "물이 덜 나와 전분이 잘 안 붙어요" : "전분이 덜 묻은 곳이 있어요"
                : Starch < 3 ? "전분이 3큰술보다 적어요" : "전분이 4큰술보다 많아요. 텁텁해져요";
            Grade(score, note);
        }

        public override (int, string) Timeout()
        {
            Commit();
            return (phase == Phase.Coat ? 40 : 15, "전분 3~4큰술을 뿌리고 손으로 골고루 묻혀요");
        }

        public override void Skip()
        {
            S.Starch = 3.5f;
            S.Coat = 1;
        }

        public override string Measure() => $"감자전분 {Starch:0.#}큰술 · 묻힘 {Mathf.Min(1, Coat) * 100:0}%";

        public override void Gauges(List<Gauge> list)
        {
            if (phase == Phase.Starch)
                list.Add(Zone("감자전분", Starch, 6, 3, 4, $"{Starch:0.#}큰술", "3~4큰술"));
            else
                list.Add(Zone("골고루 묻히기", Coat, 1.2f, .9f, 1.2f, $"{Mathf.Min(1, Coat) * 100:0}%", "골고루"));
        }

        public override void Art(PixelCanvas a)
        {
            int n = S.Count;
            EggplantArt.Tray(a, Tray.x, Tray.y + 6, TrayW(n), 92);
            // Loose starch lies on the tray until it is rubbed on.
            float loose = Mathf.Clamp01(Starch / 4f) * (1 - Mathf.Clamp01(Coat));
            for (int i = 0; i < 200 * loose; i++)
                a.FillRect(Mathf.Round(Tray.x + (Hash(i, 3) - .5f) * (TrayW(n) - 14)), Mathf.Round(Tray.y + 6 + (Hash(5, i) - .5f) * 84), 1, 1,
                    EggplantArt.StarchC, .8f);
            for (int i = 0; i < n; i++)
            {
                Vector2 p = TraySpot(i, n, Tray);
                RoundLook l = S.Look(i, 0);
                // The rounds nearest where the hand has worked are coated first.
                float order = (p.x - (Tray.x - TrayW(n) / 2)) / TrayW(n);
                l.Starch = Mathf.Clamp01(Coat * 1.25f - order * .25f);
                if (Coat <= 0)
                    l.Starch = Mathf.Clamp01(Starch / 4f) * .25f * Hash(i, 9);
                EggplantArt.Round(a, p.x, p.y, RoundD, SidePx(S.Thick[i]), l, i * 7 + 3);
            }

            a.Blit(EggplantArt.StarchBag, BagAt.x - 14, BagAt.y - 17);
        }

        public override void ArtTop(PixelCanvas a)
        {
            if (Done)
                return;
            if (phase == Phase.Starch)
            {
                if (act > 0)
                    DongpoArt.Spoon(a, SpanX((spoons - 1) % 3), Tray.y - 46, EggplantArt.StarchC, 1 - act / .35f, true);
                else
                    Arrow(a, BagAt.x, BagAt.y - 22);
            }
            else
            {
                float press = act > 0 ? 4 : 0;
                a.Blit(HandDown, Mathf.Round(HandX() - 6), Mathf.Round(Tray.y - 14 + press));
            }
        }
    }

    // ====================================================================== 4. 기름 · 4분 튀기기
    internal sealed class FryEggplantGame : EggplantGame
    {
        private enum Phase { Oil, Heat, Place, Fry }
        private static readonly Vector2 BottleAt = new Vector2(34, 92), TrayAt = new Vector2(34, 150);
        private Phase phase;
        private int pours, placed;
        private float act, heat, minutes, wait, sound;

        public FryEggplantGame(KitchenContext k, EggplantState s) : base(k, s)
        {
            S.Oil = 0;
            S.FryMinutes = 0;
            S.Brown = 0;
        }

        private float Oil => pours * .2f;

        public override void Update(float dt, bool active)
        {
            idle += dt;
            act = Mathf.Max(0, act - dt);
            wait = Mathf.Max(0, wait - dt);
            sound -= dt;
            if (pours > 0)
                heat = Mathf.Min(1, heat + dt * .45f);
            if (phase == Phase.Fry && !Done)
            {
                minutes += dt * .25f;
                S.FryMinutes = minutes;
                S.Brown = minutes / 4f * .6f * Mathf.Lerp(.7f, 1, Mathf.Clamp01(Oil));
                if (sound <= 0)
                {
                    K.Play(Sfx.Sizzle);
                    sound = .9f;
                }

                if (R < dt * 6)
                    K.Parts.Emit(PanC.x + (R - .5f) * 140, PanC.y - 8, (R - .5f) * 50, -30 - R * 30, Hex("#ffe9a8"), .35f, 220);
                if (minutes > 8)
                    Submit();
                Commit();
            }

            if (!active || Done || wait > 0)
                return;
            if (phase == Phase.Oil && Settled(Oil, .8f))
                phase = Phase.Heat;
            else if (phase == Phase.Heat && heat >= 1)
            {
                phase = Phase.Place;
                wait = .3f;
            }
            else if (phase == Phase.Place && placed >= S.Count)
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
            switch (phase)
            {
                case Phase.Oil:
                    pours++;
                    S.Oil = Oil;
                    act = .4f;
                    K.Play(Sfx.Pour);
                    break;
                case Phase.Heat:
                    return;
                case Phase.Place:
                {
                    int to = Mathf.Min(S.Count, placed + 3);
                    Vector2[] spots = PanSpots(S.Count);
                    for (int i = placed; i < to && i < spots.Length; i++)
                        for (int j = 0; j < 4; j++)
                            K.Parts.Emit(PanC.x + spots[i].x + (R - .5f) * 16, PanC.y + spots[i].y - 4, (R - .5f) * 50, -40 - R * 30, Hex("#ffe9a8"), .35f, 240);
                    placed = to;
                    act = .3f;
                    K.Play(Sfx.Sizzle);
                    break;
                }
                default:
                    K.Play(Sfx.Tick);
                    End();
                    return;
            }

            Commit();
        }

        private void End()
        {
            int o = Band(Oil, .8f, 1.2f, .4f, 1.8f), f = Band(minutes, 3.5f, 4.5f, 2.5f, 5.5f, 70, 35);
            int score = (o * 2 + f * 3) / 5;
            string note = score >= 90 ? $"기름 {Oil:0.#}cm에서 {minutes:0.#}분, 전분 옷이 굳어 노르스름해졌어요"
                : f < 100 ? minutes < 3.5f ? "덜 튀겨 가지 속이 단단해요" : "너무 오래 튀겨 색이 진해요"
                : Oil < .8f ? "기름이 적어 가지가 잠기지 않아요" : "기름이 너무 많아요";
            Grade(score, note);
        }

        public override (int, string) Timeout()
        {
            S.Oil = Oil;
            S.FryMinutes = minutes;
            Commit();
            return (phase == Phase.Fry ? 40 : 15, "기름을 두르고 가지를 넣어 4분 튀겨요");
        }

        public override void Skip()
        {
            S.Oil = 1;
            S.FryMinutes = 4;
            S.Brown = .6f;
        }

        public override string Measure() => $"식용유 {Oil:0.#}cm · {minutes:0.#}분";

        public override void Gauges(List<Gauge> list)
        {
            switch (phase)
            {
                case Phase.Oil:
                    list.Add(Zone("식용유 넉넉히", Oil, 2, .8f, 1.2f, $"{Oil:0.#}cm", "1cm"));
                    break;
                case Phase.Heat:
                    list.Add(Plain("기름 달구는 중", heat, heat >= 1 ? "달궈졌어요" : "달구는 중"));
                    break;
                case Phase.Place:
                    list.Add(Plain("가지 넣기", placed / (float)Mathf.Max(1, S.Count), $"{placed}/{S.Count}"));
                    break;
                default:
                    list.Add(Zone("튀기기", minutes, 6, 3.5f, 4.5f, $"{minutes:0.0}분", "4분"));
                    break;
            }
        }

        public override Callout? Shout =>
            phase == Phase.Fry && minutes >= 3.5f && minutes <= 4.5f ? new Callout("4분!", "#a8dcb0")
            : phase == Phase.Fry && minutes > 5 ? new Callout("색이 진해져요", "#ffb08a") : (Callout?)null;

        public override void Art(PixelCanvas a)
        {
            PuddingArt.Burner(a, PanC.x, PanC.y + 4, PanRx - 10, PanRy - 8, true, K.Time);
            EggplantArt.Pan(a, PanC.x, PanC.y, PanRx, PanRy);
            EggplantArt.Oil(a, PanC.x, PanC.y, PanRx, PanRy, Oil / 1f, heat, K.Time);
            PanRounds(a, placed, S.Brown, PanC.x, PanC.y, 1, phase == Phase.Fry || phase == Phase.Place && placed > 0);
            // A thin layer of oil over the bottom of each round.
            if (placed > 0 && Oil > .3f)
            {
                Vector2[] spots = PanSpots(S.Count);
                for (int i = 0; i < placed; i++)
                    a.FillRect(Mathf.Round(PanC.x + spots[i].x - RoundD * .4f), Mathf.Round(PanC.y + spots[i].y + SidePx(S.Thick[i]) + 2), RoundD * .8f, 1,
                        Hex("#ecc95a"), .5f);
            }

            if (phase == Phase.Oil && act <= 0 || phase == Phase.Heat)
                a.BlitRotated(KitchenArt.Bottle, BottleAt.x, BottleAt.y, 0, -9, -22);
            int left = S.Count - placed;
            if (left > 0)
            {
                EggplantArt.Tray(a, TrayAt.x, TrayAt.y, 54, 26);
                for (int i = 0; i < Mathf.Min(left, 4); i++)
                    EggplantArt.Round(a, TrayAt.x - 14 + (i % 2) * 26, TrayAt.y - 6 + (i / 2) * 10, RoundD * .8f, 3, S.Look(i, 0), i * 7 + 3);
            }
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
                    Vector2 spout = new Vector2(PanC.x - 30, PanC.y - 46);
                    a.BlitRotated(KitchenArt.Bottle, Mathf.Round(spout.x - Mathf.Sin(r) * 20), Mathf.Round(spout.y + Mathf.Cos(r) * 20), r, -9, -22);
                    for (int y = (int)spout.y; y < PanC.y; y++)
                        a.FillRect(spout.x - 1, y, 2, 1, Hex("#ecc95a"));
                }
                else
                    Arrow(a, BottleAt.x, BottleAt.y - 28);
            }
            else if (phase == Phase.Place && placed < S.Count)
                Arrow(a, TrayAt.x, TrayAt.y - 20);
        }
    }

    // ====================================================================== 5. 전분물 · 튀김꽃
    internal sealed class LaceGame : EggplantGame
    {
        private enum Phase { Water, Starch, Stir, Pour, Crisp }
        private static readonly Vector2 BowlAt = new Vector2(38, 140), CupAt = new Vector2(30, 84), BagAt = new Vector2(290, 150);
        private Phase phase;
        private int water, starch, stirs, pours;
        private float act, wait, brown, sound;

        public LaceGame(KitchenContext k, EggplantState s) : base(k, s)
        {
            S.Water = S.LaceStarch = 0;
            S.Cover = new float[5];
            brown = S.Brown;
        }

        private float Water => water * .25f;
        private float Starch => starch * .5f;
        private float Poured => pours * .0375f; // 7.5mL per small spoon; five pours use 2.5 tbsp, leaving slurry in the bowl.

        public override void Update(float dt, bool active)
        {
            idle += dt;
            act = Mathf.Max(0, act - dt);
            wait = Mathf.Max(0, wait - dt);
            sound -= dt;
            if (!Done)
            {
                // Everything keeps frying while the starch water is made.
                brown += dt * (phase == Phase.Crisp ? .028f : .006f);
                S.Brown = brown;
                if (sound <= 0)
                {
                    K.Play(Sfx.Sizzle);
                    sound = 1;
                }

                if (phase == Phase.Crisp && brown > 1.5f)
                    Submit();
            }

            if (!active || Done || wait > 0)
                return;
            if (phase == Phase.Water && Settled(Water, .45f))
                phase = Phase.Starch;
            else if (phase == Phase.Starch && Settled(Starch, .9f))
                phase = Phase.Stir;
            else if (phase == Phase.Stir && stirs >= 3)
            {
                phase = Phase.Pour;
                wait = .4f;
            }
            else if (phase == Phase.Pour && (Poured >= Water - 1e-3f || Settled(Poured, .18f)))
            {
                phase = Phase.Crisp;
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
                case Phase.Water:
                    water++;
                    S.Water = Water;
                    K.Play(Sfx.Pour);
                    break;
                case Phase.Starch:
                    starch++;
                    S.LaceStarch = Starch;
                    K.Play(Sfx.Salt);
                    break;
                case Phase.Stir:
                    stirs++;
                    K.Play(Sfx.Stir);
                    break;
                case Phase.Pour:
                {
                    if (Poured >= Water - 1e-3f)
                        return;
                    int band = pours % 5;
                    pours++;
                    S.Cover[band] += 1;
                    float x = BandX(band);
                    K.Play(Sfx.Sizzle);
                    K.Shake = .08f;
                    for (int i = 0; i < 18; i++)
                        K.Parts.Emit(x + (R - .5f) * 30, PanC.y + (R - .5f) * 50, (R - .5f) * 70, -40 - R * 40, Hex(R < .5f ? "#fff4d0" : "#ffe9a8"), .4f, 240);
                    break;
                }
                default:
                    K.Play(Sfx.Tick);
                    End();
                    return;
            }

            Commit();
        }

        private static float BandX(int band) => PanC.x - PanRx * .8f + (band + .5f) * PanRx * 1.6f / 5;

        private void End()
        {
            S.Brown = brown;
            int w = Band(Water, .45f, .55f, .25f, .8f), st = Band(Starch, .9f, 1.1f, .5f, 1.6f);
            float min = Mathf.Min(S.Cover), max = Mathf.Max(S.Cover);
            int even = max <= 0 ? 0 : min >= .9f ? 100 : min > 0 ? 70 : 40;
            int crisp = Band(brown, .85f, 1.05f, .7f, 1.2f, 65, 30);
            int amount = Band(Poured, .15f, .225f, .075f, .3f);
            int score = (w + st + amount + even * 2 + crisp * 4) / 9;
            string note = score >= 90 ? "튀김꽃이 팬 가득 퍼져 노릇하고 바삭해요"
                : crisp < 100 ? brown < .85f ? "덜 튀겨 튀김꽃이 하얗고 눅눅해요" : "너무 튀겨 색이 진하고 쓴맛이 나요"
                : amount < 100 ? "전분물은 2~3큰술만 조금씩 써요"
                : even < 100 ? "전분물이 한쪽에만 부어졌어요. 골고루 부어요"
                : w < 100 ? "전분물의 물이 0.5컵이 아니에요" : "전분물의 전분이 1큰술이 아니에요";
            Grade(score, note);
        }

        public override (int, string) Timeout()
        {
            S.Brown = brown;
            Commit();
            return (phase == Phase.Crisp ? 40 : (int)phase * 8, "전분물을 골고루 붓고 노릇해지면 건져요");
        }

        public override void Skip()
        {
            S.Water = .5f;
            S.LaceStarch = 1;
            S.Cover = new float[] { 1, 1, 1, 1, 1 };
            S.Brown = .95f;
        }

        public override string Measure() => $"물 {Water:0.##}컵 · 전분 {Starch:0.#}큰술 · 쓴 양 {Poured * 200 / 15:0.#}큰술";

        public override void Gauges(List<Gauge> list)
        {
            switch (phase)
            {
                case Phase.Water:
                    list.Add(Zone("전분물 · 물", Water, 1, .45f, .55f, $"{Water:0.##}컵", "0.5컵"));
                    break;
                case Phase.Starch:
                    list.Add(Zone("전분물 · 감자전분", Starch, 2, .9f, 1.1f, $"{Starch:0.#}큰술", "1큰술"));
                    break;
                case Phase.Stir:
                    list.Add(Plain("가라앉은 전분 풀기", stirs / 3f, stirs >= 3 ? "다 풀렸어요" : "젓는 중"));
                    break;
                case Phase.Pour:
                    list.Add(Zone("숟가락으로 조금씩 흩뿌리기", Poured, .3f, .18f, .20f, $"{Poured * 200 / 15:0.#}큰술", "2~3큰술만"));
                    break;
                default:
                    list.Add(Zone("튀김꽃 · 바삭하게", brown, 1.5f, .85f, 1.05f, brown > 1.05f ? "진해요" : brown >= .85f ? "노릇!" : "튀기는 중", "노릇·바삭"));
                    break;
            }
        }

        public override Callout? Shout =>
            phase == Phase.Crisp && brown >= .85f && brown <= 1.05f ? new Callout("노릇노릇!", "#a8dcb0")
            : phase == Phase.Crisp && brown > 1.1f ? new Callout("타요!", "#ff9a7a") : (Callout?)null;

        public override void Art(PixelCanvas a)
        {
            PuddingArt.Burner(a, PanC.x, PanC.y + 4, PanRx - 10, PanRy - 8, true, K.Time);
            EggplantArt.Pan(a, PanC.x, PanC.y, PanRx, PanRy);
            EggplantArt.Oil(a, PanC.x, PanC.y, PanRx, PanRy, Mathf.Clamp01(S.Oil), 1, K.Time);
            if (pours > 0)
            {
                // The lace is pale while it sets and browns with everything else.
                float lace = Mathf.Max(.15f, phase == Phase.Crisp ? brown + .05f : .2f);
                EggplantArt.Lace(a, PanC.x, PanC.y + 2, PanRx - 6, PanRy - 5, S.Cover, lace, K.Time, true);
            }

            PanRounds(a, S.Count, brown, PanC.x, PanC.y, 1, true);
            if (pours > 0)
                EggplantArt.Lace(a, PanC.x, PanC.y, PanRx - 12, PanRy - 10, S.Cover, Mathf.Max(.15f, phase == Phase.Crisp ? brown + .05f : .2f), K.Time,
                    false, .35f, 7);

            // The small bowl the starch water is mixed in.
            a.Blit(FriedRiceArt.EmptyBowl, BowlAt.x - 23, BowlAt.y - 20);
            float mixed = Mathf.Max(0, Water - Poured);
            if (mixed > 0)
            {
                bool settled = phase == Phase.Starch || phase == Phase.Stir && stirs < 3;
                a.Ellipse(BowlAt.x, BowlAt.y - 8, 15 * Mathf.Sqrt(mixed / .5f), 4 * Mathf.Sqrt(mixed / .5f),
                    starch > 0 && !settled ? Hex("#eeeee6") : Hex("#cfe6ee"));
                if (settled && starch > 0)
                    a.Ellipse(BowlAt.x, BowlAt.y - 7, 8, 2, Hex("#fbf9f3"));
            }

            if (phase == Phase.Water && act <= 0)
                a.Blit(EggplantArt.Cup(1, false), CupAt.x - 11, CupAt.y - 13);
            a.Blit(EggplantArt.StarchBag, BagAt.x - 14, BagAt.y - 17);
        }

        public override void ArtTop(PixelCanvas a)
        {
            if (Done)
                return;
            switch (phase)
            {
                case Phase.Water:
                    if (act > 0)
                        a.BlitRotated(EggplantArt.Cup(1, false), BowlAt.x + 18, BowlAt.y - 34, -1.2f, -11, -13);
                    else
                        Arrow(a, CupAt.x, CupAt.y - 18);
                    break;
                case Phase.Starch:
                    if (act > 0)
                        DongpoArt.Spoon(a, BowlAt.x + 4, BowlAt.y - 18, EggplantArt.StarchC, 1 - act / .35f, true);
                    else
                        Arrow(a, BagAt.x, BagAt.y - 22);
                    break;
                case Phase.Stir:
                {
                    float ang = K.Time * (act > 0 ? 10 : 3);
                    DongpoArt.Spoon(a, BowlAt.x + Mathf.Cos(ang) * 9, BowlAt.y - 9 + Mathf.Sin(ang) * 2, Hex("#eeeee6"), 0);
                    break;
                }
                case Phase.Pour:
                {
                    // The bowl tipped over the next fifth of the pan, left to right.
                    float x = BandX(pours % 5);
                    if (act > 0)
                    {
                        a.BlitRotated(FriedRiceArt.EmptyBowl, x + 14, PanC.y - 50, -.8f, -23, -20);
                        for (int y = (int)PanC.y - 40; y < PanC.y - 4; y++)
                            a.FillRect(x + Mathf.Sin(y * .5f) * 2, y, 2, 1, Hex("#eeeee6"), .9f);
                    }
                    else
                        Arrow(a, x, PanC.y - 36);
                    break;
                }
            }
        }
    }

    // ====================================================================== 6. 건져 기름 빼고 접시에
    internal sealed class PlateEggplantGame : EggplantGame
    {
        private enum Phase { Lift, Drain, Move, Plated }
        private static readonly Vector2 Pan2 = new Vector2(150, 118), Over = new Vector2(150, 70), PlateC = new Vector2(150, 106);
        private Phase phase;
        private float lift, drip, move, dropT;

        public PlateEggplantGame(KitchenContext k, EggplantState s) : base(k, s)
        {
            S.Drained = 0;
            S.Lifted = S.Plated = false;
        }

        public override void Update(float dt, bool active)
        {
            idle += dt;
            if (phase == Phase.Lift && lift > 0)
            {
                lift = Mathf.Min(1, lift + dt * 2.5f);
                if (lift >= 1)
                    phase = Phase.Drain;
            }
            else if (phase == Phase.Drain)
            {
                drip += dt * .14f;
                S.Drained = drip;
                dropT -= dt;
                float rate = Mathf.Clamp01(1.1f - drip);
                if (dropT <= 0 && rate > .05f)
                {
                    dropT = .5f - rate * .4f;
                    K.Parts.Emit(Over.x + (R - .5f) * 120, Over.y + 30, 0, 20, Hex("#ecc95a"), .6f, 300, 1, Pan2.y, true);
                }

                if (drip > 2.2f)
                    Submit();
                Commit();
            }
            else if (phase == Phase.Move)
            {
                move = Mathf.Min(1, move + dt * 1.6f);
                if (move >= 1)
                {
                    phase = Phase.Plated;
                    S.Plated = true;
                    K.Play(Sfx.Plop);
                    End();
                }
            }
        }

        public override void Down(Vector2 p) => Submit();

        public override void Submit()
        {
            if (Done)
                return;
            idle = 0;
            if (phase == Phase.Lift && lift <= 0)
            {
                lift = .01f;
                S.Lifted = true;
                K.Play(Sfx.Flip);
            }
            else if (phase == Phase.Drain)
            {
                phase = Phase.Move;
                K.Play(Sfx.Tick);
            }
        }

        private void End()
        {
            int d = Band(drip, .8f, 1.6f, .5f, 2.2f, 65, 30);
            string note = d >= 100 ? "기름을 잘 빼고 한 판 그대로 담았어요"
                : drip < .8f ? "기름이 덜 빠져 접시에 기름이 고였어요" : "너무 오래 들고 있어 식었어요";
            Grade(d, note);
        }

        public override (int, string) Timeout()
        {
            S.Drained = drip;
            S.Plated = true;
            Commit();
            return (phase >= Phase.Drain ? 40 : 10, "건져서 기름이 멎으면 접시에 담아요");
        }

        public override void Skip()
        {
            S.Drained = 1;
            S.Lifted = S.Plated = true;
        }

        public override string Measure() => $"기름 빼기 {Mathf.Min(1, drip) * 100:0}%";

        public override void Gauges(List<Gauge> list)
        {
            if (phase == Phase.Lift)
                list.Add(Plain("튀김꽃째 건지기", lift, lift > 0 ? "건지는 중" : "누르기"));
            else if (phase == Phase.Drain)
                list.Add(Zone("기름 빼기", drip, 2, .8f, 1.6f, drip >= .8f ? "거의 멎었어요" : "뚝뚝", "기름이 멎으면"));
            else
                list.Add(Plain("접시에 그대로", move, "담는 중"));
        }

        public override Callout? Shout => phase == Phase.Drain && drip >= .8f && drip <= 1.6f ? new Callout("접시로!", "#a8dcb0") : (Callout?)null;

        public override void Art(PixelCanvas a)
        {
            float slide = phase == Phase.Move || phase == Phase.Plated ? move : 0;
            if (slide < 1)
            {
                // The pan, off the heat, slides away as the plate comes in.
                float off = -slide * 240;
                EggplantArt.Pan(a, Pan2.x + off, Pan2.y, 84, 48);
                EggplantArt.Oil(a, Pan2.x + off, Pan2.y, 84, 48, Mathf.Clamp01(S.Oil) * .8f, .3f, K.Time);
            }

            if (slide > 0)
                EggplantArt.Plate(a, PlateC.x + (1 - slide) * 240, PlateC.y, 96, 60);
            Vector2 at = phase == Phase.Lift ? Vector2.Lerp(Pan2 + new Vector2(0, -4), Over, lift)
                : phase == Phase.Drain ? Over
                : Vector2.Lerp(Over, PlateC + new Vector2(0, -6), slide);
            float scale = phase == Phase.Lift ? .92f : .92f;
            // A wide turner under the sheet while it is held up.
            if (phase != Phase.Plated && (phase != Phase.Lift || lift > 0))
            {
                a.FillRect(at.x - 50, at.y + 30, 100, 4, KitchenArt.Out);
                a.FillRect(at.x - 49, at.y + 31, 98, 2, KitchenArt.Steel[3]);
            }

            Sheet(a, S, at.x, at.y, scale, K.Time);
            if (phase == Phase.Drain)
                for (int i = 0; i < 5; i++)
                {
                    float rate = Mathf.Clamp01(1.1f - drip);
                    if (Hash(i, Mathf.FloorToInt(K.Time * 3)) < rate)
                        a.FillRect(Mathf.Round(at.x - 50 + i * 25), at.y + 34, 1, 2, Hex("#ecc95a"));
                }
        }

        public override void ArtTop(PixelCanvas a)
        {
            if (!Done && phase == Phase.Lift && lift <= 0)
                Arrow(a, Pan2.x, Pan2.y - 64);
        }
    }
}
