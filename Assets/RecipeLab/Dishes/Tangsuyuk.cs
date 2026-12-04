using System.Collections.Generic;
using UnityEngine;
using static FantasyClinaryArk.Px;

namespace FantasyClinaryArk
{
    /// <summary>
    /// One A27 탕수육 as it is being made. The source gives 등심 300g, 감자전분 1컵, 물 1컵, 30분 이상, 170도, 2~3분 쉬기,
    /// and for the sauce 물 200ml, 설탕 4, 식초 3, 진간장 1, 케첩 1(선택), 전분물 2큰술. It does not give the size of a
    /// bite, the salt and pepper, how long each fry takes, how much hotter the second fry is or how much 채소, so those
    /// are decided: 2~3cm, 한꼬집씩, 1차 3~4분, 2차 180~190℃ 1~1.5분, 채소 한 줌씩.
    /// </summary>
    internal sealed class TangsuyukState
    {
        public float Starch = 1, Water = 1, Mixed = 1, Settled = 40, Poured = 1;
        public List<float> Pieces = new List<float> { 2.5f, 2.5f, 2.5f, 2.5f, 2 };
        public float Salt = 1, Pepper = 1, Coat = 1;
        public float Temp1 = 170, Fry1 = 3.5f, Rest = 2.5f, Temp2 = 185, Fry2 = 1.25f;
        public float SauceWater = 200, Sugar = 4, Vinegar = 3, Soy = 1, Boil = 1;
        public bool Ketchup = true;
        public int Veg = 3;
        public float Slurry = 2, Pour = 1;
        public System.Action Changed;

        public int Count => Mathf.Clamp(Pieces.Count * 2, 6, 14);
        public float Tone => Mathf.Min(.55f, Fry1 / 3.5f * .5f) + (Fry2 > 0 ? Fry2 / 1.25f * .45f : 0);
        public float Thick => Mathf.Clamp01(Slurry / 2);

        public StarchLook Bowl => new StarchLook { Starch = Starch, Water = Water, Mixed = Mixed, Settle = Mathf.Clamp01(Settled / 30), Poured = Poured };

        public PorkBite Bite(float fry) => new PorkBite
            { Season = Mathf.Clamp01((Salt + Pepper) / 2), Coat = Mathf.Clamp01(Coat), Fry = fry, Ketchup = Ketchup ? 1 : 0 };

        public void Reset()
        {
            Starch = Water = Mixed = Settled = Poured = 0;
            Pieces = new List<float>();
            Salt = Pepper = Coat = 0;
            Temp1 = Fry1 = Rest = Temp2 = Fry2 = 0;
            SauceWater = Sugar = Vinegar = Soy = Boil = 0;
            Ketchup = false;
            Veg = 0;
            Slurry = Pour = 0;
            Changed?.Invoke();
        }

        /// <summary>The result card's one line: the few amounts that make this dish. It has to fit the card (the sim measures it).</summary>
        public string Summary() =>
            $"{Temp1:0}℃ {Fry1:0.#}분 · 쉬기 {Rest:0.#}분 · {Temp2:0}℃ {Fry2:0.##}분 · {Pieces.Count * 2}조각";
    }

    internal static class Tangsuyuk
    {
        public static PotatoKitchen.CustomCourse Course(Recipe recipe)
        {
            var s = new TangsuyukState();
            var course = new PotatoKitchen.CustomCourse
            {
                Dish = "탕수육",
                Stage = recipe.Id,
                FinishLabel = "완성된 탕수육 보기",
                GoodLine = "겉은 바삭, 속은 촉촉! 새콤달콤한 소스가 딱 좋아.",
                BadLine = "음… 튀김옷이 눅눅하거나 소스가 묽네. 다음엔 두 번 튀기는 걸 지켜 보자.",
            };
            s.Changed = () => course.Measure = s.Summary();
            course.Reset = s.Reset;
            course.DrawResult = (art, k) =>
            {
                TangsuyukArt.Plated(art, 98, 104, 82, 52, s.Count, s.Bite(s.Tone), Mathf.Clamp01(s.Pour), s.Thick, k.Time);
                k.Parts.Draw(art);
            };
            course.Steps = new[]
            {
                new PotatoKitchen.StepDef
                {
                    Name = "전분물 30분 이상 가라앉히기", Time = 40, Demo = PotatoKitchen.Demo.Tap,
                    Make = k => new SettleStarchGame(k, s),
                    Desc = "감자전분 1컵과 물 1컵을 섞어 30분 이상 둬요. 전분이 바닥에 가라앉고 윗물이 맑아지면 다음으로 넘어가요. 1초가 3분이에요.",
                    Hint = "전분 1컵 → 물 1컵 → 섞기 → 30분 넘게 기다리기", Clue = "원문 1 · 감자전분과 물을 섞어 30분 이상 두고 전분을 가라앉힌다"
                },
                new PotatoKitchen.StepDef
                {
                    Name = "고기 썰어 소금 · 후추 밑간", Time = 40, Demo = PotatoKitchen.Demo.Tap,
                    Make = k => new CutPorkGame(k, s),
                    Desc = "등심 300g을 한입 크기로 썰고 소금과 후추로 밑간해요. 원문에 크기와 양이 없어 길이 2~3cm·두께 1cm 안팎, 소금 · 후추는 한꼬집씩으로 정했어요.",
                    Hint = "길이 2~3cm로 자르기 → 소금 한꼬집 → 후추 한꼬집", Clue = "원문 2 · 한입 크기로 썰어 소금과 후추로 밑간"
                },
                new PotatoKitchen.StepDef
                {
                    Name = "윗물 버리고 전분 반죽 묻히기", Time = 36, Demo = PotatoKitchen.Demo.Tap,
                    Make = k => new CoatPorkGame(k, s),
                    Desc = "가라앉은 전분의 맑은 윗물만 따라 버려요. 너무 기울이면 전분까지 쏟아져요. 남은 전분 반죽을 고기에 골고루 묻혀요.",
                    Hint = "윗물만 따라 버리기 → 고기에 골고루 묻히기", Clue = "원문 3 · 윗물은 버리고 남은 전분 반죽을 고기에 골고루"
                },
                new PotatoKitchen.StepDef
                {
                    Name = "170도 한 번 튀기고 2~3분 쉬기", Time = 54, Stove = true, Demo = PotatoKitchen.Demo.Tap,
                    Make = k => new FirstFryGame(k, s),
                    Desc = "기름을 170도 정도로 달궈 고기를 한 번 튀기고 건져서 2~3분 쉬게 해요. 원문에 1차 튀김 시간이 없어 3~4분, 옅은 색이 날 때까지로 정했어요. 튀길 때는 1초가 15초예요.",
                    Hint = "170도에서 넣기 → 3~4분 튀겨 건지기 → 2~3분 쉬기", Clue = "원문 4 · 170도 정도의 기름에서 한 번 튀긴 뒤 2~3분 쉬게"
                },
                new PotatoKitchen.StepDef
                {
                    Name = "기름 온도 올려 한 번 더 바삭하게", Time = 40, Stove = true, Demo = PotatoKitchen.Demo.Tap,
                    Make = k => new SecondFryGame(k, s),
                    Desc = "기름 온도를 조금 올려 한 번 더 튀겨 바삭하게 만들어요. 원문에 온도와 시간이 없어 180~190℃, 노릇해지는 1~1.5분으로 정했어요.",
                    Hint = "180~190℃에서 넣기 → 노릇하게 1~1.5분 → 건지기", Clue = "원문 5 · 기름 온도를 조금 올려 한 번 더 튀겨 바삭하게"
                },
                new PotatoKitchen.StepDef
                {
                    Name = "소스 재료 · 채소 넣고 끓이기", Time = 54, Stove = true, Demo = PotatoKitchen.Demo.Tap,
                    Make = k => new SweetSourGame(k, s),
                    Desc = "냄비에 물 200ml, 설탕 4큰술, 식초 3큰술, 진간장 1큰술을 넣어요. 케첩 1큰술은 넣어도 되고 안 넣어도 돼요. 양파, 당근, 오이를 넣고 끓여요. 채소 양은 원문에 없어 한 줌씩으로 정했어요.",
                    Hint = "물 200 → 설탕 4 → 식초 3 → 간장 1 → 케첩(선택) → 채소 → 끓이기", Clue = "원문 6 · 물, 설탕, 식초, 진간장과 채소를 넣고 끓인다"
                },
                new PotatoKitchen.StepDef
                {
                    Name = "전분물로 농도 맞춰 고기에 붓기", Time = 40, Stove = true, Demo = PotatoKitchen.Demo.Tap,
                    Make = k => new ThickenGame(k, s),
                    Desc = "소스용 전분물은 전분 1큰술과 찬물 1큰술을 섞어 준비해요. 다시 저어 조금씩 넣고 끓이며 농도를 봐요. 2큰술을 모두 쓰지 않아도 돼요. 튀긴 고기에 소스를 부어요. 원문은 찍어 먹어도 된다고 해요.",
                    Hint = "전분물 ½큰술씩 → 1.5~2큰술 → 소스 붓기", Clue = "원문 7~8 · 전분물을 조금씩 넣어 농도를 맞추고 고기에 붓거나 찍어 먹는다"
                }
            };
            course.Measure = s.Summary();
            return course;
        }
    }

    // ====================================================================== shared
    internal abstract class TangsuyukGame : LabGame
    {
        protected readonly TangsuyukState S;
        protected static readonly Vector2 Wok = new Vector2(124, 100), RackAt = new Vector2(280, 140);
        protected const float WokRx = 72, WokRy = 46;

        protected TangsuyukGame(KitchenContext k, TangsuyukState s) : base(k) => S = s;

        protected override void Commit() => S.Changed?.Invoke();

        protected void DrawWok(PixelCanvas a, float heat, bool burner = true)
        {
            PuddingArt.Burner(a, Wok.x, Wok.y + 4, WokRx - 8, WokRy - 6, burner, K.Time);
            EggplantArt.Pan(a, Wok.x, Wok.y, WokRx, WokRy);
            EggplantArt.Oil(a, Wok.x, Wok.y, WokRx, WokRy, 1, heat, K.Time);
        }

        protected Vector2[] WokSpots => EggplantArt.Spots(S.Count, 48, S.Count > 10 ? 24 : 15, 22, 14);

        protected static void Thermo(PixelCanvas a, float temp)
        {
            // A clip-on fry thermometer at the back of the wok.
            float x = Wok.x - 40, y = Wok.y - 52;
            a.FillRect(x - 1, y - 1, 7, 36, KitchenArt.Out);
            a.FillRect(x, y, 5, 34, Hex("#f4f0e4"));
            float fill = Mathf.Clamp01((temp - 20) / 200) * 28;
            a.FillRect(x + 2, y + 30 - fill, 1, fill + 2, Hex("#d8402a"));
            a.Ellipse(x + 2.5f, y + 32, 2.5f, 2.5f, Hex("#d8402a"));
            for (int t = 160; t <= 190; t += 10)
                a.FillRect(x + 3, y + 30 - (t - 20) / 200f * 28, 2, 1, t >= 170 && t <= 180 ? Hex("#3a8a3a") : Hex("#5a5a5a"));
        }
    }

    // ====================================================================== 1. 전분 가라앉히기
    internal sealed class SettleStarchGame : TangsuyukGame
    {
        private enum Phase { Starch, Water, Mix, Settle }
        private static readonly Vector2 BagAt = new Vector2(46, 92), CupAt = new Vector2(270, 100);
        private const float BowlX = 160, BowlBy = 150, BowlW = 120, BowlH = 78;
        private Phase phase;
        private int starch, water, strokes;
        private float act, wait, minutes;

        public SettleStarchGame(KitchenContext k, TangsuyukState s) : base(k, s)
        {
            S.Starch = S.Water = S.Mixed = S.Settled = 0;
            S.Poured = 0;
        }

        private float Mix => strokes * .25f;

        public override void Update(float dt, bool active)
        {
            idle += dt;
            act = Mathf.Max(0, act - dt);
            wait = Mathf.Max(0, wait - dt);
            if (phase == Phase.Settle && !Done)
            {
                minutes = Mathf.Min(90, minutes + dt * 3);
                S.Settled = minutes;
                if (minutes >= 90)
                    End();
                Commit();
            }

            if (!active || Done || wait > 0)
                return;
            if (phase == Phase.Starch && Settled(starch * .25f, .9f))
                Next(Phase.Water);
            else if (phase == Phase.Water && Settled(water * .25f, .9f))
                Next(Phase.Mix);
            else if (phase == Phase.Mix && Settled(Mix, 1))
                Next(Phase.Settle);
        }

        private void Next(Phase p)
        {
            phase = p;
            wait = .3f;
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
                case Phase.Starch:
                    starch++;
                    S.Starch = starch * .25f;
                    K.Play(Sfx.Salt);
                    for (int i = 0; i < 12; i++)
                        K.Parts.Emit(BowlX + (R - .5f) * 30, BowlBy - BowlH - 6, (R - .5f) * 10, 30 + R * 20, TangsuyukArt.StarchC, .5f, 160, 1, BowlBy - 8, true);
                    break;
                case Phase.Water:
                    water++;
                    S.Water = water * .25f;
                    K.Play(Sfx.Pour);
                    break;
                case Phase.Mix:
                    strokes++;
                    S.Mixed = Mathf.Clamp01(Mix);
                    K.Play(Sfx.Stir);
                    break;
                default:
                    K.Play(Sfx.Tick);
                    End();
                    break;
            }

            Commit();
        }

        private void End()
        {
            int st = Band(starch * .25f, .9f, 1.1f, .5f, 1.6f), w = Band(water * .25f, .9f, 1.1f, .5f, 1.6f), m = Band(Mix, 1, 1.75f, .5f, 2.5f);
            int t = Band(minutes, 30, 60, 15, 90, 70, 30);
            int score = (st * 2 + w * 2 + m + t * 3) / 8;
            string note = score >= 90 ? $"{minutes:0}분 동안 전분이 바닥에 단단히 가라앉았어요"
                : t < 100 ? minutes < 30 ? "아직 덜 가라앉았어요. 30분 이상 둬요" : "너무 오래 뒀어요"
                : st < 100 ? "전분이 1컵이 아니에요" : w < 100 ? "물이 1컵이 아니에요" : "덜 섞였어요";
            Grade(score, note);
        }

        public override (int, string) Timeout()
        {
            Commit();
            return ((int)phase * 15, "전분과 물을 1컵씩 섞어 30분 이상 둬요");
        }

        public override void Skip()
        {
            S.Starch = S.Water = S.Mixed = 1;
            S.Settled = 40;
        }

        public override string Measure() => $"전분 {starch * .25f:0.##}컵 · 물 {water * .25f:0.##}컵 · {minutes:0}분";

        public override void Gauges(List<Gauge> list)
        {
            switch (phase)
            {
                case Phase.Starch:
                    list.Add(Zone("감자전분", starch * .25f, 2, .9f, 1.1f, $"{starch * .25f:0.##}컵", "1컵"));
                    break;
                case Phase.Water:
                    list.Add(Zone("물", water * .25f, 2, .9f, 1.1f, $"{water * .25f:0.##}컵", "1컵"));
                    break;
                case Phase.Mix:
                    list.Add(Zone("섞기", Mix, 2.5f, 1, 1.75f, Mix >= 1 ? "뽀얗게 섞였어요" : "가루가 남았어요", "고루"));
                    break;
                default:
                    list.Add(Zone("가라앉히기", minutes, 90, 30, 60, $"{minutes:0}분", "30분 이상"));
                    break;
            }
        }

        public override Callout? Shout => phase == Phase.Settle && minutes >= 30 && minutes <= 60 ? new Callout("윗물이 맑아요!", "#a8dcb0") : (Callout?)null;

        public override void Art(PixelCanvas a)
        {
            a.Blit(EggplantArt.StarchBag, BagAt.x - 14, BagAt.y - 17);
            TangsuyukArt.GlassBowl(a, BowlX, BowlBy, BowlW, BowlH, S.Bowl, K.Time);
            if (phase <= Phase.Water && !(phase == Phase.Water && act > 0))
                a.Blit(EggplantArt.Cup(1, false), CupAt.x - 11, CupAt.y - 13);
        }

        public override void ArtTop(PixelCanvas a)
        {
            if (Done)
                return;
            float t = 1 - act / .4f;
            switch (phase)
            {
                case Phase.Starch:
                    if (act > 0)
                        a.Blit(EggplantArt.Cup(1 - t, true), BowlX - 11 + t * 6, BowlBy - BowlH - 26);
                    else
                        Arrow(a, BagAt.x, BagAt.y - 22);
                    break;
                case Phase.Water:
                    if (act > 0)
                    {
                        a.Blit(EggplantArt.Cup(1 - t, false), BowlX + 10, BowlBy - BowlH - 26);
                        a.FillRect(BowlX + 12, BowlBy - BowlH - 4, 2, 30, Hex("#cfe6ee"), .8f);
                    }
                    else
                        Arrow(a, CupAt.x, CupAt.y - 18);
                    break;
                case Phase.Mix:
                {
                    // A spoon stirring from above the rim.
                    float sw = Mathf.Sin(K.Time * (act > 0 ? 14 : 3)) * 30;
                    for (int i = 0; i < 40; i++)
                        a.FillRect(Mathf.Round(BowlX + sw * (1 - i / 60f) + i * .5f), BowlBy - 14 - i * 1.6f, 2, 2, KitchenArt.Steel[2]);
                    break;
                }
            }
        }
    }

    // ====================================================================== 2. 썰기 · 밑간
    internal sealed class CutPorkGame : TangsuyukGame
    {
        private enum Phase { Cut, Salt, Pepper }
        private const float Length = 12, Ppcm = 13, X0 = 74, Speed = 1.2f;
        private static readonly float[] Rows = { 88, 116 };
        private static readonly Vector2 SaltAt = new Vector2(296, 72), PepperAt = new Vector2(296, 130);
        private static PixelSprite board;
        private Phase phase;
        private readonly List<float> cuts = new List<float>();
        private int salt, pepper;
        private float knife, act, wait;

        public CutPorkGame(KitchenContext k, TangsuyukState s) : base(k, s)
        {
            S.Pieces = new List<float>();
            S.Salt = S.Pepper = 0;
        }

        private float LastCut => cuts.Count == 0 ? 0 : cuts[cuts.Count - 1];
        private float Piece => knife - LastCut;

        public override void Update(float dt, bool active)
        {
            idle += dt;
            act = Mathf.Max(0, act - dt);
            wait = Mathf.Max(0, wait - dt);
            if (!active || Done || wait > 0)
                return;
            if (phase == Phase.Cut)
                knife = Mathf.Min(Mathf.Min(Length, LastCut + 5), knife + dt * Speed);
            else if (phase == Phase.Salt && Settled(salt, .9f))
            {
                phase = Phase.Pepper;
                wait = .3f;
            }
            else if (phase == Phase.Pepper && Settled(pepper, .9f))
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
                case Phase.Cut:
                    if (Piece < .8f)
                        return;
                    S.Pieces.Add(Piece);
                    cuts.Add(knife);
                    K.Play(Sfx.Stamp);
                    K.Shake = .08f;
                    // The last bit left over is a piece too.
                    if (Length - knife < 3.2f)
                    {
                        if (Length - knife > .3f)
                            S.Pieces.Add(Length - knife);
                        phase = Phase.Salt;
                        wait = .4f;
                    }

                    break;
                case Phase.Salt:
                case Phase.Pepper:
                {
                    if (phase == Phase.Salt)
                        salt++;
                    else
                        pepper++;
                    K.Play(Sfx.Salt);
                    Color32 c = phase == Phase.Pepper ? Hex("#241818") : Hex("#fbf6ee");
                    for (int i = 0; i < 26; i++)
                        K.Parts.Emit(X0 + R * Length * Ppcm, 40, (R - .5f) * 6, 40 + R * 20, c, .9f, 120, 1, Rows[i % 2] + (R - .5f) * 14, true);
                    break;
                }
            }

            S.Salt = salt;
            S.Pepper = pepper;
            Commit();
        }

        private void End()
        {
            int cut = 0;
            foreach (float p in S.Pieces)
                cut += Band(p, 2, 3, 1.2f, 4.2f, 70, 35);
            cut = S.Pieces.Count == 0 ? 0 : cut / S.Pieces.Count;
            int sa = Band(salt, .9f, 1.1f, .9f, 2.1f, 65, 35), pe = Band(pepper, .9f, 1.1f, .9f, 2.1f, 65, 35);
            int score = (cut * 3 + sa + pe) / 5;
            string note = score >= 90 ? $"{S.Pieces.Count * 2}조각을 한입 크기로 썰어 밑간했어요"
                : cut < 100 ? "크기가 들쭉날쭉해요. 2~3cm로 썰어요"
                : sa < 100 ? salt == 0 ? "소금을 안 뿌렸어요" : "소금이 많아요. 한꼬집이면 돼요"
                : pepper == 0 ? "후추를 안 뿌렸어요" : "후추가 많아요. 한꼬집이면 돼요";
            Grade(score, note);
        }

        public override (int, string) Timeout()
        {
            if (S.Pieces.Count == 0)
                S.Pieces.AddRange(new[] { 4f, 4f, 4f });
            Commit();
            return ((int)phase * 25, "2~3cm로 썰어 소금 · 후추 한꼬집씩");
        }

        public override void Skip()
        {
            S.Pieces = new List<float> { 2.5f, 2.5f, 2.5f, 2.5f, 2 };
            S.Salt = S.Pepper = 1;
        }

        public override string Measure() => S.Pieces.Count == 0 ? "등심 300g" : $"{S.Pieces.Count * 2}조각 · 소금 {salt} · 후추 {pepper}꼬집";

        public override void Gauges(List<Gauge> list)
        {
            switch (phase)
            {
                case Phase.Cut:
                    list.Add(Zone($"{cuts.Count + 1}번째 크기", Piece, 5, 2, 3, $"{Piece:0.0}cm", "2~3cm"));
                    break;
                case Phase.Salt:
                    list.Add(Zone("소금", salt, 3, .9f, 1.1f, $"{salt}꼬집", "한꼬집"));
                    break;
                default:
                    list.Add(Zone("후추", pepper, 3, .9f, 1.1f, $"{pepper}꼬집", "한꼬집"));
                    break;
            }
        }

        public override Callout? Shout => phase == Phase.Cut && Piece >= 2 && Piece <= 3 ? new Callout("지금 자르기!", "#a8dcb0") : (Callout?)null;

        public override void Art(PixelCanvas a)
        {
            board ??= KitchenArt.CuttingBoard(236, 104);
            a.Blit(board, 34, 44);
            float season = Mathf.Clamp01((salt + pepper * 1.4f) / 2.4f);
            // Cut pieces slide a little apart so the cuts read.
            float[] px = new float[cuts.Count];
            for (int i = 0; i < cuts.Count; i++)
                px[i] = cuts[i] * Ppcm;
            for (int r = 0; r < 2; r++)
            {
                float start = X0;
                for (int i = 0; i <= cuts.Count; i++)
                {
                    float end = i < cuts.Count ? X0 + px[i] : X0 + Length * Ppcm;
                    float shift = (i - cuts.Count) * 2.5f;
                    TangsuyukArt.Loin(a, start + shift + 1, end + shift - 1, Rows[r], 22, r * 7 + i, season);
                    start = end;
                }
            }

            a.Blit(KitchenArt.Shaker, SaltAt.x - 10, SaltAt.y - 15);
            a.FillRect(PepperAt.x - 6, PepperAt.y - 16, 12, 28, KitchenArt.Out);
            a.FillRect(PepperAt.x - 5, PepperAt.y - 10, 10, 21, Sh(KitchenArt.Wood, .35f, 0, 0));
            a.FillRect(PepperAt.x - 5, PepperAt.y - 10, 2, 21, Sh(KitchenArt.Wood, .6f, 0, 0));
            a.FillRect(PepperAt.x - 4, PepperAt.y - 15, 8, 5, KitchenArt.Steel[3]);
        }

        public override void ArtTop(PixelCanvas a)
        {
            if (Done)
                return;
            if (phase == Phase.Cut)
                Knife(a, X0 + knife * Ppcm, act > 0 ? 126 : 112);
            else if (act > 0)
                a.Blit(HandDown, Mathf.Round(X0 + 30 + ((salt + pepper) * 47) % 100), 40);
            else
                Arrow(a, phase == Phase.Salt ? SaltAt.x : PepperAt.x, (phase == Phase.Salt ? SaltAt.y : PepperAt.y) - 20);
        }
    }

    // ====================================================================== 3. 윗물 버리고 묻히기
    internal sealed class CoatPorkGame : TangsuyukGame
    {
        private enum Phase { Pour, Coat }
        private const float BowlX = 130, BowlBy = 148, BowlW = 120, BowlH = 78;
        private static readonly Vector2 Discard = new Vector2(262, 132);
        private Phase phase;
        private int pours, strokes;
        private float act, wait;

        public CoatPorkGame(KitchenContext k, TangsuyukState s) : base(k, s)
        {
            S.Poured = 0;
            S.Coat = 0;
        }

        private float Poured => pours * .25f;
        private float Coat => strokes * .2f;

        public override void Update(float dt, bool active)
        {
            idle += dt;
            act = Mathf.Max(0, act - dt);
            wait = Mathf.Max(0, wait - dt);
            if (!active || Done || wait > 0)
                return;
            if (phase == Phase.Pour && Settled(Poured, .9f))
            {
                phase = Phase.Coat;
                wait = .4f;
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
            act = .45f;
            if (phase == Phase.Pour)
            {
                pours++;
                S.Poured = Poured;
                K.Play(Sfx.Pour);
            }
            else
            {
                strokes++;
                S.Coat = Mathf.Min(1.4f, Coat);
                K.Play(Sfx.Stir);
            }

            Commit();
        }

        private void End()
        {
            int p = Band(Poured, .9f, 1.05f, .5f, 1.5f, 65, 25), c = Band(Coat, .9f, 1.4f, .5f, 2, 70, 40);
            int score = (p * 2 + c * 2) / 4;
            string note = score >= 90 ? "맑은 윗물만 버리고 끈끈한 전분 반죽을 고루 묻혔어요"
                : p < 100 ? Poured < .9f ? "윗물이 남아 반죽이 묽어요" : "전분까지 쏟아 버렸어요"
                : Coat < .9f ? "반죽이 덜 묻은 조각이 있어요" : "너무 오래 주물렀어요";
            Grade(score, note);
        }

        public override (int, string) Timeout()
        {
            S.Coat = Mathf.Max(S.Coat, .4f);
            Commit();
            return (phase == Phase.Coat ? 40 : 10, "윗물만 버리고 반죽을 고루 묻혀요");
        }

        public override void Skip()
        {
            S.Poured = 1;
            S.Coat = 1;
        }

        public override string Measure() => $"윗물 {Mathf.Min(1, Poured) * 100:0}% 버림 · 묻히기 {Mathf.Min(1, Coat) * 100:0}%";

        public override void Gauges(List<Gauge> list)
        {
            if (phase == Phase.Pour)
                list.Add(Zone("윗물 따라 버리기", Poured, 1.6f, .9f, 1.05f, Poured > 1.05f ? "전분이 쏟아져요" : $"{Mathf.Min(1, Poured) * 100:0}%", "윗물만"));
            else
                list.Add(Zone("전분 반죽 묻히기", Coat, 2, .9f, 1.4f, Coat >= .9f ? "고루 묻었어요" : "묻히는 중", "고루"));
        }

        public override Callout? Shout => phase == Phase.Pour && Poured >= .9f && Poured <= 1.05f ? new Callout("그만!", "#a8dcb0") : (Callout?)null;

        public override void Art(PixelCanvas a)
        {
            if (phase == Phase.Pour)
            {
                float tilt = act > 0 ? Mathf.Sin((1 - act / .45f) * Mathf.PI) : 0;
                TangsuyukArt.GlassBowl(a, BowlX + tilt * 8, BowlBy - tilt * 10, BowlW, BowlH, S.Bowl, K.Time, tilt);
                // A steel bowl to pour the water off into.
                SteelBowl(a, Discard.x, Discard.y, 40, 14, 12, c =>
                {
                    if (Poured > 0)
                        TangsuyukArt.Soft(c, Discard.x, Discard.y + 2, 30 * Mathf.Min(1, Poured), 9 * Mathf.Min(1, Poured),
                            Mix(TangsuyukArt.ClearW, TangsuyukArt.Milky, Mathf.Clamp01((Poured - 1) * 4)), .7f);
                });
                if (act > 0)
                {
                    // The stream off the lip: clear, or milky once the starch goes too.
                    Color32 col = Poured > 1.05f ? TangsuyukArt.Milky : TangsuyukArt.ClearW;
                    float lipX = BowlX + BowlW / 2 + tilt * 8, lipY = BowlBy - BowlH - tilt * 10;
                    for (int i = 0; i < 28; i++)
                    {
                        float t = i / 28f;
                        a.FillRect(Mathf.Round(Mathf.Lerp(lipX, Discard.x - 10, t)), Mathf.Round(lipY + t * t * (Discard.y - lipY)), 3, 2, col, .85f * tilt);
                    }
                }

                return;
            }

            // Coating: the pieces go into the glass bowl's starch, seen from above in a steel bowl.
            SteelBowl(a, 150, 104, 84, 32, 16, c =>
            {
                TangsuyukArt.Soft(c, 150, 108, 66, 22, Mix(TangsuyukArt.StarchC, TangsuyukArt.Milky, .3f), .9f * (1 - Mathf.Min(1, Coat) * .6f));
                Vector2[] spots = EggplantArt.Spots(S.Count, 58, S.Count > 10 ? 18 : 12, 25, 15);
                float swirl = K.Time * (act > 0 ? 3 : .3f);
                for (int i = 0; i < S.Count; i++)
                {
                    Vector2 p = new Vector2(150, 106) + spots[i] + new Vector2(Mathf.Sin(swirl + i) * 2, Mathf.Cos(swirl + i * 1.3f));
                    PorkBite b = S.Bite(0);
                    b.Coat = Mathf.Clamp01(Coat * (1.1f - (i % 3) * .1f));
                    TangsuyukArt.Piece(c, p.x, p.y, 22, 14, b, i * 7 + 3);
                }
            });
        }

        public override void ArtTop(PixelCanvas a)
        {
            if (Done)
                return;
            if (phase == Phase.Coat)
                a.Blit(HandDown, 150 - 6 + Mathf.Round(Mathf.Sin(K.Time * (act > 0 ? 14 : 3)) * 26), 84);
            else if (act <= 0)
                Arrow(a, BowlX + BowlW / 2, BowlBy - BowlH - 12);
        }
    }

    // ====================================================================== 4. 1차 튀김 · 쉬기
    internal sealed class FirstFryGame : TangsuyukGame
    {
        private enum Phase { Heat, Drop, Fry, Lift, Rest }
        private Phase phase;
        private float temp = 25, fry, rest, lift, sound;
        private int dropped;
        private int sHeat, sFry;

        public FirstFryGame(KitchenContext k, TangsuyukState s) : base(k, s)
        {
            S.Temp1 = S.Fry1 = S.Rest = 0;
        }

        public override void Update(float dt, bool active)
        {
            idle += dt;
            sound -= dt;
            if (Done)
                return;
            switch (phase)
            {
                case Phase.Heat:
                    temp = Mathf.Min(230, temp + dt * 13);
                    if (temp >= 225)
                        Submit();
                    break;
                case Phase.Drop:
                case Phase.Fry:
                    if (dropped > 0)
                    {
                        fry = Mathf.Min(8, fry + dt * .25f * Mathf.Lerp(.6f, 1.4f, Mathf.InverseLerp(150, 200, temp)));
                        if (R < dt * 10)
                            K.Parts.Emit(Wok.x + (R - .5f) * 90, Wok.y - 4, (R - .5f) * 40, -30 - R * 30, Hex("#fff3c8"), .3f, 220);
                        if (sound <= 0)
                        {
                            K.Play(Sfx.Sizzle);
                            sound = .9f;
                        }
                    }

                    if (phase == Phase.Fry && fry >= 7)
                        Submit();
                    break;
                case Phase.Lift:
                    lift = Mathf.Min(1, lift + dt * 1.8f);
                    if (lift >= 1)
                        phase = Phase.Rest;
                    break;
                case Phase.Rest:
                    rest = Mathf.Min(6, rest + dt * .25f);
                    if (rest >= 6)
                        Submit();
                    break;
            }

            if (active && phase == Phase.Drop && dropped >= 2)
                phase = Phase.Fry;
            S.Temp1 = temp;
            S.Fry1 = fry;
            S.Rest = rest;
            Commit();
        }

        public override void Down(Vector2 p) => Submit();

        public override void Submit()
        {
            if (Done)
                return;
            idle = 0;
            switch (phase)
            {
                case Phase.Heat:
                    sHeat = Band(temp, 165, 178, 145, 200, 65, 30);
                    phase = Phase.Drop;
                    K.Play(Sfx.Tick);
                    break;
                case Phase.Drop:
                    if (dropped >= 2)
                        return;
                    dropped++;
                    K.Play(Sfx.Sizzle);
                    for (int i = 0; i < 10; i++)
                        K.Parts.Emit(Wok.x + (R - .5f) * 80, Wok.y + (R - .5f) * 30, (R - .5f) * 60, -40 - R * 40, Hex("#fff3c8"), .35f, 240);
                    break;
                case Phase.Fry:
                    sFry = Band(fry, 3, 4, 2, 5.5f, 65, 30);
                    phase = Phase.Lift;
                    lift = 0;
                    K.Play(Sfx.Plop);
                    break;
                case Phase.Rest:
                    End();
                    break;
            }

            Commit();
        }

        private void End()
        {
            int r = Band(rest, 2, 3, 1, 4.5f, 65, 35);
            int score = (sHeat * 2 + sFry * 2 + r * 2) / 6;
            string note = score >= 90 ? $"{S.Temp1:0}℃에서 {fry:0.#}분 튀기고 {rest:0.#}분 쉬었어요"
                : sHeat < 100 ? S.Temp1 < 165 ? "기름이 덜 달궈져 튀김옷이 기름을 먹어요" : "기름이 너무 뜨거워 겉만 빨리 익어요"
                : sFry < 100 ? fry < 3 ? "속이 덜 익었어요" : "1차에서 너무 오래 튀겼어요"
                : rest < 2 ? "덜 쉬었어요. 2~3분 두면 속까지 익어요" : "너무 오래 쉬어 식었어요";
            Grade(score, note);
        }

        public override (int, string) Timeout()
        {
            Commit();
            return ((int)phase * 12, "170도에서 튀기고 2~3분 쉬어요");
        }

        public override void Skip()
        {
            S.Temp1 = 170;
            S.Fry1 = 3.5f;
            S.Rest = 2.5f;
        }

        public override string Measure() => $"{temp:0}℃ · 1차 {fry:0.#}분 · 쉬기 {rest:0.#}분";

        public override void Gauges(List<Gauge> list)
        {
            switch (phase)
            {
                case Phase.Heat:
                    list.Add(Zone("기름 온도", temp, 220, 165, 178, $"{temp:0}℃", "170도 정도"));
                    break;
                case Phase.Drop:
                    list.Add(Plain("고기 넣기", dropped / 2f, $"{dropped}/2번"));
                    break;
                case Phase.Fry:
                    list.Add(Zone("1차 튀김", fry, 8, 3, 4, $"{fry:0.#}분", "3~4분"));
                    break;
                case Phase.Lift:
                    list.Add(Plain("건지기", lift, "건지는 중"));
                    break;
                default:
                    list.Add(Zone("쉬게 하기", rest, 6, 2, 3, $"{rest:0.#}분", "2~3분"));
                    break;
            }
        }

        public override Callout? Shout =>
            phase == Phase.Heat && temp >= 165 && temp <= 178 ? new Callout("넣을 때!", "#a8dcb0")
            : phase == Phase.Fry && fry >= 3 && fry <= 4 ? new Callout("건지기!", "#a8dcb0")
            : phase == Phase.Rest && rest >= 2 && rest <= 3 ? new Callout("다음 튀김으로!", "#a8dcb0") : (Callout?)null;

        public override void Art(PixelCanvas a)
        {
            DrawWok(a, Mathf.Clamp01((temp - 60) / 110), phase != Phase.Rest);
            Thermo(a, temp);
            EggplantArt.Tray(a, RackAt.x, RackAt.y, 62, 36);
            for (int y = 0; y < 5; y++)
                a.FillRect(RackAt.x - 28, RackAt.y - 14 + y * 7, 56, 1, KitchenArt.Steel[3]);   // the rack wires
            if (phase == Phase.Heat && temp > 140)
                EggplantArt.Fizz(a, Wok.x, Wok.y, 40, 20, Mathf.Clamp01((temp - 140) / 40) * 2, K.Time, 3);
            Vector2[] spots = WokSpots;
            int inPan = phase >= Phase.Lift ? 0 : Mathf.Min(S.Count, dropped * Mathf.CeilToInt(S.Count / 2f));
            float color = Mathf.Min(.6f, fry / 3.5f * .5f);
            for (int i = 0; i < S.Count; i++)
            {
                Vector2 p = Wok + spots[i] + new Vector2(0, Mathf.Sin(K.Time * 4 + i) * .6f);
                if (i < inPan)
                {
                    TangsuyukArt.Piece(a, p.x, p.y, 20, 12, S.Bite(color), i * 7 + 3);
                    EggplantArt.Fizz(a, p.x, p.y + 1, 10, 6, 1, K.Time, i);
                }
                else if (phase >= Phase.Lift)
                {
                    Vector2 r = RackAt + new Vector2((i % 5 - 2) * 11, (i / 5 - 1) * 9 - 2);
                    Vector2 at = phase == Phase.Lift ? Vector2.Lerp(p, r, lift) + new Vector2(0, -Mathf.Sin(lift * Mathf.PI) * 20) : r;
                    TangsuyukArt.Piece(a, at.x, at.y, phase == Phase.Lift ? Mathf.Lerp(20, 13, lift) : 13, phase == Phase.Lift ? Mathf.Lerp(12, 8, lift) : 8,
                        S.Bite(color), i * 7 + 3);
                }
            }

            // Steam off the resting pieces.
            if (phase == Phase.Rest && R < .3f)
                K.Parts.Emit(RackAt.x + (R - .5f) * 50, RackAt.y - 10, (R - .5f) * 6, -12 - R * 8, Rgba(240, 240, 236, .5f), 1.2f, -5, 2, float.NaN, false, true);
        }

        public override void ArtTop(PixelCanvas a)
        {
            if (Done)
                return;
            if (phase == Phase.Drop)
                Arrow(a, Wok.x, Wok.y - 34);
            else if (phase == Phase.Fry)
                TangsuyukArt.Skimmer(a, Wok.x + 30, Wok.y - 30);
            else if (phase == Phase.Lift)
                TangsuyukArt.Skimmer(a, Mathf.Lerp(Wok.x, RackAt.x, lift), Mathf.Lerp(Wok.y, RackAt.y, lift) - 4 - Mathf.Sin(lift * Mathf.PI) * 20);
        }
    }

    // ====================================================================== 5. 2차 튀김
    internal sealed class SecondFryGame : TangsuyukGame
    {
        private enum Phase { Heat, Drop, Fry, Lift }
        private Phase phase;
        private float temp, fry, drop, lift, sound;
        private int sHeat, sFry;

        public SecondFryGame(KitchenContext k, TangsuyukState s) : base(k, s)
        {
            temp = Mathf.Max(160, S.Temp1 > 0 ? S.Temp1 : 170);
            S.Temp2 = S.Fry2 = 0;
        }

        private float Tone => Mathf.Min(.55f, S.Fry1 / 3.5f * .5f) + fry / 1.25f * .45f;

        public override void Update(float dt, bool active)
        {
            idle += dt;
            sound -= dt;
            if (Done)
                return;
            switch (phase)
            {
                case Phase.Heat:
                    temp = Mathf.Min(220, temp + dt * 3.5f);
                    if (temp >= 218)
                        Submit();
                    break;
                case Phase.Drop:
                    drop = Mathf.Min(1, drop + dt * 2.5f);
                    if (drop >= 1)
                        phase = Phase.Fry;
                    break;
                case Phase.Fry:
                    fry = Mathf.Min(3, fry + dt / 6 * Mathf.Lerp(.6f, 1.3f, Mathf.InverseLerp(165, 205, temp)));
                    if (R < dt * 14)
                        K.Parts.Emit(Wok.x + (R - .5f) * 90, Wok.y - 4, (R - .5f) * 40, -30 - R * 30, Hex("#fff3c8"), .3f, 220);
                    if (sound <= 0)
                    {
                        K.Play(Sfx.Sizzle);
                        sound = .7f;
                    }

                    if (fry >= 2.8f)
                        Submit();
                    break;
                case Phase.Lift:
                    lift = Mathf.Min(1, lift + dt * 1.6f);
                    if (lift >= 1)
                        End();
                    break;
            }

            S.Temp2 = temp;
            S.Fry2 = fry;
            Commit();
        }

        public override void Down(Vector2 p) => Submit();

        public override void Submit()
        {
            if (Done)
                return;
            idle = 0;
            switch (phase)
            {
                case Phase.Heat:
                    sHeat = Band(temp, 180, 190, 172, 205, 65, 30);
                    phase = Phase.Drop;
                    drop = 0;
                    K.Play(Sfx.Sizzle);
                    break;
                case Phase.Fry:
                    sFry = Band(fry, 1, 1.5f, .5f, 2.2f, 65, 30);
                    phase = Phase.Lift;
                    lift = 0;
                    K.Play(Sfx.Plop);
                    break;
            }

            Commit();
        }

        private void End()
        {
            int score = (sHeat + sFry * 2) / 3;
            string note = score >= 90 ? $"{S.Temp2:0}℃에서 한 번 더 튀겨 겉이 바삭해졌어요"
                : sHeat < 100 ? S.Temp2 < 180 ? "온도를 덜 올려 덜 바삭해요" : "너무 뜨거워 금방 타요"
                : fry < 1 ? "덜 튀겨 색이 옅고 눅눅해요" : "너무 오래 튀겨 진하게 탔어요";
            Grade(score, note);
        }

        public override (int, string) Timeout()
        {
            Commit();
            return ((int)phase * 20, "온도를 올려 한 번 더 바삭하게 튀겨요");
        }

        public override void Skip()
        {
            S.Temp2 = 185;
            S.Fry2 = 1.25f;
        }

        public override string Measure() => $"{temp:0}℃ · 2차 {fry:0.##}분";

        public override void Gauges(List<Gauge> list)
        {
            switch (phase)
            {
                case Phase.Heat:
                    list.Add(Zone("온도 조금 올리기", temp, 220, 180, 190, $"{temp:0}℃", "180~190℃"));
                    break;
                case Phase.Drop:
                    list.Add(Plain("고기 다시 넣기", drop, "넣는 중"));
                    break;
                case Phase.Fry:
                    list.Add(Zone("2차 튀김", fry, 3, 1, 1.5f, $"{fry:0.##}분", "1~1.5분"));
                    break;
                default:
                    list.Add(Plain("건지기", lift, "건지는 중"));
                    break;
            }
        }

        public override Callout? Shout =>
            phase == Phase.Heat && temp >= 180 && temp <= 190 ? new Callout("다시 넣을 때!", "#a8dcb0")
            : phase == Phase.Fry && fry >= 1 && fry <= 1.5f ? new Callout("바삭! 건지기", "#a8dcb0")
            : phase == Phase.Fry && fry > 1.8f ? new Callout("타요!", "#ff9a7a") : (Callout?)null;

        public override void Art(PixelCanvas a)
        {
            DrawWok(a, Mathf.Clamp01((temp - 60) / 110), phase != Phase.Lift);
            Thermo(a, temp);
            EggplantArt.Plate(a, RackAt.x, RackAt.y, 34, 20);
            Vector2[] spots = WokSpots;
            for (int i = 0; i < S.Count; i++)
            {
                Vector2 rack = RackAt + new Vector2((i % 5 - 2) * 11, (i / 5 - 1) * 9 - 2);
                Vector2 pan = Wok + spots[i];
                Vector2 p;
                float w, h;
                switch (phase)
                {
                    case Phase.Heat:
                        p = rack;
                        w = 13;
                        h = 8;
                        break;
                    case Phase.Drop:
                        p = Vector2.Lerp(rack, pan, drop) + new Vector2(0, -Mathf.Sin(drop * Mathf.PI) * 18);
                        w = Mathf.Lerp(13, 20, drop);
                        h = Mathf.Lerp(8, 12, drop);
                        break;
                    case Phase.Fry:
                        p = pan + new Vector2(0, Mathf.Sin(K.Time * 5 + i) * .6f);
                        w = 20;
                        h = 12;
                        break;
                    default:
                        p = Vector2.Lerp(pan, RackAt + new Vector2((i % 4 - 1.5f) * 10, (i / 4 - 1.5f) * 6 - 4), lift) + new Vector2(0, -Mathf.Sin(lift * Mathf.PI) * 20);
                        w = Mathf.Lerp(20, 13, lift);
                        h = Mathf.Lerp(12, 8, lift);
                        break;
                }

                TangsuyukArt.Piece(a, p.x, p.y, w, h, S.Bite(phase == Phase.Heat || phase == Phase.Drop ? Mathf.Min(.55f, S.Fry1 / 3.5f * .5f) : Tone), i * 7 + 3);
                if (phase == Phase.Fry)
                    EggplantArt.Fizz(a, p.x, p.y + 1, 10, 6, 1.6f, K.Time, i);
            }
        }

        public override void ArtTop(PixelCanvas a)
        {
            if (Done)
                return;
            if (phase == Phase.Fry)
                TangsuyukArt.Skimmer(a, Wok.x + 30, Wok.y - 30);
            else if (phase == Phase.Lift)
                TangsuyukArt.Skimmer(a, Mathf.Lerp(Wok.x, RackAt.x, lift), Mathf.Lerp(Wok.y, RackAt.y, lift) - 4 - Mathf.Sin(lift * Mathf.PI) * 20);
        }
    }

    // ====================================================================== 6. 소스 끓이기
    internal sealed class SweetSourGame : TangsuyukGame
    {
        private enum Phase { Water, Sugar, Vinegar, Soy, Ketchup, Veg, Boil }
        private static readonly Vector2 Pot = new Vector2(140, 104);
        private const float PotRx = 62, PotRy = 26, PotDepth = 30;
        // Bottles stand along the front right; these are the middles of their bases.
        private static readonly Vector2 JugAt = new Vector2(32, 96), SugarAt = new Vector2(32, 140), VinegarAt = new Vector2(236, 172),
            SoyAt = new Vector2(264, 172), KetchupAt = new Vector2(294, 172);
        private Phase phase;
        private int water, sugar, vinegar, soy, veg;
        private float act, wait, offer, boil;
        private bool ketchup;

        public SweetSourGame(KitchenContext k, TangsuyukState s) : base(k, s)
        {
            S.SauceWater = S.Sugar = S.Vinegar = S.Soy = S.Boil = 0;
            S.Ketchup = false;
            S.Veg = 0;
        }

        private float Amount => phase switch { Phase.Water => water * 50, Phase.Sugar => sugar, Phase.Vinegar => vinegar, Phase.Soy => soy, _ => 0 };

        public override void Update(float dt, bool active)
        {
            idle += dt;
            act = Mathf.Max(0, act - dt);
            wait = Mathf.Max(0, wait - dt);
            if (phase == Phase.Boil && !Done)
            {
                boil = Mathf.Min(2, boil + dt * .2f);
                S.Boil = boil;
                if (boil > .6f && sound(dt))
                    K.Play(Sfx.Drip);
                if (boil >= 2)
                    End();
                Commit();
            }

            if (!active || Done || wait > 0)
                return;
            switch (phase)
            {
                case Phase.Water when Settled(water * 50, 190):
                case Phase.Sugar when Settled(sugar, 3.9f):
                case Phase.Vinegar when Settled(vinegar, 2.9f):
                case Phase.Soy when Settled(soy, .9f):
                    phase++;
                    wait = .3f;
                    offer = 0;
                    break;
                case Phase.Ketchup:
                    offer += dt;
                    if (ketchup && act <= 0 || offer > 4)
                    {
                        phase = Phase.Veg;
                        wait = .3f;
                    }

                    break;
                case Phase.Veg when veg >= 3 && act <= 0:
                    phase = Phase.Boil;
                    wait = .3f;
                    break;
            }
        }

        private float bubbleClock;

        private bool sound(float dt)
        {
            bubbleClock -= dt;
            if (bubbleClock > 0)
                return false;
            bubbleClock = 1.1f;
            return true;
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
                    water++;
                    K.Play(Sfx.Pour);
                    break;
                case Phase.Sugar:
                    sugar++;
                    K.Play(Sfx.Salt);
                    break;
                case Phase.Vinegar:
                    vinegar++;
                    K.Play(Sfx.Drip);
                    break;
                case Phase.Soy:
                    soy++;
                    K.Play(Sfx.Drip);
                    break;
                case Phase.Ketchup:
                    if (ketchup)
                        return;
                    ketchup = true;
                    K.Play(Sfx.Drip);
                    break;
                case Phase.Veg:
                    if (veg >= 3)
                        return;
                    veg++;
                    K.Play(Sfx.Plop);
                    break;
                case Phase.Boil:
                    K.Play(Sfx.Tick);
                    End();
                    break;
            }

            S.SauceWater = water * 50;
            S.Sugar = sugar;
            S.Vinegar = vinegar;
            S.Soy = soy;
            S.Ketchup = ketchup;
            S.Veg = veg;
            Commit();
        }

        private void End()
        {
            int w = Band(water * 50, 190, 210, 100, 300), su = Band(sugar, 3.9f, 4.1f, 2, 6, 70, 40), vi = Band(vinegar, 2.9f, 3.1f, 1.5f, 4.5f, 70, 40),
                so = Band(soy, .9f, 1.1f, .5f, 2.1f, 70, 40), b = Band(boil, .9f, 1.4f, .4f, 2, 70, 30);
            int score = (w + su + vi + so + b) / 5;
            string note = score >= 90 ? $"물 200ml에 설탕 4, 식초 3, 간장 1{(ketchup ? ", 케첩 1" : "")}큰술과 채소를 넣고 끓였어요"
                : w < 100 ? "물이 200ml가 아니에요" : su < 100 ? "설탕이 4큰술이 아니에요" : vi < 100 ? "식초가 3큰술이 아니에요"
                : so < 100 ? "간장이 1큰술이 아니에요" : boil < .9f ? "아직 안 끓었어요" : "너무 오래 끓여 졸았어요";
            Grade(score, note);
        }

        public override (int, string) Timeout()
        {
            S.Veg = 3;
            Commit();
            return ((int)phase * 10, "소스 재료를 원문 양대로 넣고 끓여요");
        }

        public override void Skip()
        {
            S.SauceWater = 200;
            S.Sugar = 4;
            S.Vinegar = 3;
            S.Soy = 1;
            S.Ketchup = true;
            S.Veg = 3;
            S.Boil = 1;
        }

        public override string Measure() => $"물 {water * 50}ml · 설탕 {sugar} · 식초 {vinegar} · 간장 {soy}큰술{(ketchup ? " · 케첩 1" : "")} · 채소 {veg}/3";

        public override void Gauges(List<Gauge> list)
        {
            switch (phase)
            {
                case Phase.Water:
                    list.Add(Zone("물", water * 50, 400, 190, 210, $"{water * 50}ml", "200ml"));
                    break;
                case Phase.Sugar:
                    list.Add(Zone("설탕", sugar, 8, 3.9f, 4.1f, $"{sugar}큰술", "4큰술"));
                    break;
                case Phase.Vinegar:
                    list.Add(Zone("식초", vinegar, 6, 2.9f, 3.1f, $"{vinegar}큰술", "3큰술"));
                    break;
                case Phase.Soy:
                    list.Add(Zone("진간장", soy, 3, .9f, 1.1f, $"{soy}큰술", "1큰술"));
                    break;
                case Phase.Ketchup:
                    list.Add(Plain("케첩 1큰술 (선택)", ketchup ? 1 : Mathf.Clamp01(offer / 4), ketchup ? "넣음" : "넣거나 기다리기"));
                    break;
                case Phase.Veg:
                    list.Add(Plain("양파 · 당근 · 오이", veg / 3f, $"{veg}/3"));
                    break;
                default:
                    list.Add(Zone("끓이기", boil, 2, .9f, 1.4f, boil >= .9f ? "보글보글" : "데우는 중", "끓기 시작"));
                    break;
            }
        }

        public override Callout? Shout => phase == Phase.Boil && boil >= .9f && boil <= 1.4f ? new Callout("끓어요!", "#a8dcb0") : (Callout?)null;

        public override void Art(PixelCanvas a)
        {
            float liquid = water * 50 + sugar * 8 + vinegar * 15 + soy * 15 + (ketchup ? 15 : 0);
            float level = Mathf.Clamp01(liquid / 280);
            Color32 col = Mix(Hex("#dceef4"), TangsuyukArt.SauceColor(ketchup ? 1 : 0, 0), Mathf.Clamp01((sugar * .1f + vinegar * .05f + soy * .35f + (ketchup ? .4f : 0))));
            PuddingArt.Burner(a, Pot.x, Pot.y + 10, PotRx - 6, PotRy - 4, phase == Phase.Boil, K.Time);
            PuddingArt.Saucepan(a, Pot.x, Pot.y, PotRx, PotRy, PotDepth, col, level, phase == Phase.Boil ? Mathf.Clamp01(boil) : 0, K.Time);
            // The vegetables floating, bobbing once it boils.
            float lv = level, lr = (PotRx - 4) * (.6f + .4f * lv), lry = (PotRy - 3.5f) * (.6f + .4f * lv), ly = Pot.y + 1 + (1 - lv) * PotDepth * .45f;
            for (int i = 0; i < veg * 8; i++)
            {
                int kind = i / 8;
                float ang = Hash(i, 31) * Mathf.PI * 2, r = Mathf.Sqrt(Hash(33, i)) * .8f;
                float bob = phase == Phase.Boil ? Mathf.Sin(K.Time * 5 + i) * boil : 0;
                TangsuyukArt.Veg(a, Pot.x + Mathf.Cos(ang + bob * .05f) * r * lr, ly + Mathf.Sin(ang) * r * lry + bob, kind, i, .3f);
            }

            a.Blit(PuddingArt.Jug(1 - water / 4f * .9f, Hex("#cfe6ee")), JugAt.x - 12, JugAt.y - 14);
            a.Blit(DongpoArt.SugarBowl, SugarAt.x - 23, SugarAt.y - 16);
            PixelSprite vin = YukjeonArt.Bottle(0);
            a.Blit(vin, Mathf.Round(VinegarAt.x - vin.W / 2f), VinegarAt.y - vin.H);
            a.Blit(EggFriedRiceArt.SoyBottle, SoyAt.x - 11, SoyAt.y - 54);
            if (!ketchup || phase != Phase.Ketchup || act <= 0)
                a.Blit(TangsuyukArt.Ketchup, KetchupAt.x - 8, KetchupAt.y - 40);
            if (phase == Phase.Veg)
                for (int k = veg; k < 3; k++)
                    for (int i = 0; i < 6; i++)
                        TangsuyukArt.Veg(a, 60 + k * 22 + (i % 2) * 6, 156 + (i / 2) * 4, k, i);
        }

        public override void ArtTop(PixelCanvas a)
        {
            if (Done)
                return;
            float t = 1 - act / .4f;
            Vector2 at = phase switch
            {
                Phase.Water => JugAt, Phase.Sugar => SugarAt, Phase.Vinegar => VinegarAt, Phase.Soy => SoyAt, Phase.Ketchup => KetchupAt, Phase.Veg => new Vector2(82, 160),
                _ => Pot
            };
            if (phase == Phase.Boil)
                return;
            if (act > 0)
            {
                Color32 c = phase switch
                {
                    Phase.Water => Hex("#cfe6ee"), Phase.Sugar => Hex("#fbf6ec"), Phase.Vinegar => Hex("#e8e4c8"), Phase.Soy => Hex("#3a1c0c"),
                    Phase.Ketchup => TangsuyukArt.KetchupC, _ => Hex("#f4eedc")
                };
                if (phase == Phase.Water)
                {
                    a.Blit(PuddingArt.Jug(.6f, Hex("#cfe6ee")), Pot.x - 40, Pot.y - 46);
                    a.FillRect(Pot.x - 30, Pot.y - 26, 2, 24, c, .8f);
                }
                else if (phase == Phase.Veg)
                    a.Blit(HandDown, Pot.x - 6, Pot.y - 34 + t * 8);
                else
                    DongpoArt.Spoon(a, Pot.x, Pot.y - 24, c, t, phase == Phase.Sugar);
            }
            else if (!(phase == Phase.Ketchup && ketchup))
            {
                float top = phase switch { Phase.Vinegar => YukjeonArt.Bottle(0).H, Phase.Soy => 54, Phase.Ketchup => 40, _ => 20 };
                Arrow(a, at.x, at.y - top - 6);
            }
        }
    }

    // ====================================================================== 7. 전분물 · 붓기
    internal sealed class ThickenGame : TangsuyukGame
    {
        private enum Phase { Slurry, Pour, Done2 }
        private static readonly Vector2 Pot = new Vector2(86, 100), PlateAt = new Vector2(226, 118);
        private const float PotRx = 50, PotRy = 21, PotDepth = 26;
        private Phase phase;
        private int halves;
        private float thick, act, wait, pour, finish;

        public ThickenGame(KitchenContext k, TangsuyukState s) : base(k, s)
        {
            S.Slurry = S.Pour = 0;
        }

        private float Slurry => halves * .5f;

        public override void Update(float dt, bool active)
        {
            idle += dt;
            act = Mathf.Max(0, act - dt);
            wait = Mathf.Max(0, wait - dt);
            // The sauce takes a moment to thicken after each spoon.
            thick = Mathf.MoveTowards(thick, Slurry / 2, dt * .8f);
            if (phase == Phase.Done2)
            {
                finish += dt;
                if (finish > .8f && !Done)
                    End();
                return;
            }

            if (!active || Done || wait > 0)
                return;
            if (phase == Phase.Slurry && Settled(Slurry, 1.5f))
            {
                phase = Phase.Pour;
                wait = .4f;
            }
            else if (phase == Phase.Pour && Settled(pour, .75f))
                phase = Phase.Done2;
        }

        public override void Down(Vector2 p) => Submit();

        public override void Submit()
        {
            if (Done || wait > 0 || phase == Phase.Done2)
                return;
            idle = 0;
            act = .4f;
            if (phase == Phase.Slurry)
            {
                halves++;
                S.Slurry = Slurry;
                K.Play(Sfx.Drip);
            }
            else
            {
                pour += .25f;
                S.Pour = Mathf.Min(1.2f, pour);
                K.Play(Sfx.Pour);
            }

            Commit();
        }

        private void End()
        {
            int sl = Band(Slurry, 1.5f, 2, 1, 3, 70, 35), p = Band(pour, .75f, 1.1f, .4f, 1.6f, 70, 40);
            int score = (sl * 3 + p) / 4;
            string note = score >= 90 ? $"전분물 {Slurry:0.#}큰술로 윤기 나게 농도를 맞춰 부었어요"
                : sl < 100 ? Slurry < 1.5f ? "소스가 묽어 흘러내려요" : "소스가 너무 걸쭉해 뭉쳐요"
                : pour < .75f ? "소스가 모자라요" : "소스가 넘쳐 튀김이 눅눅해져요";
            Grade(score, note);
        }

        public override (int, string) Timeout()
        {
            S.Pour = Mathf.Max(S.Pour, .5f);
            Commit();
            return (phase == Phase.Pour ? 40 : 10, "전분물로 농도를 맞춰 고기에 부어요");
        }

        public override void Skip()
        {
            S.Slurry = 2;
            S.Pour = 1;
        }

        public override string Measure() => $"전분물 {Slurry:0.#}큰술 · 소스 {Mathf.Min(1, pour) * 100:0}%";

        public override void Gauges(List<Gauge> list)
        {
            if (phase == Phase.Slurry)
                list.Add(Zone("전분물 조금씩", Slurry, 4, 1.5f, 2, $"{Slurry:0.#}큰술", "2큰술 정도"));
            else
                list.Add(Zone("소스 붓기", pour, 1.6f, .75f, 1.1f, pour >= .75f ? "고루 덮였어요" : "붓는 중", "고루"));
        }

        public override Callout? Shout => phase == Phase.Slurry && Slurry >= 1.5f && Slurry <= 2 ? new Callout("걸쭉해요!", "#a8dcb0") : (Callout?)null;

        public override void Art(PixelCanvas a)
        {
            Color32 col = TangsuyukArt.SauceColor(S.Ketchup ? 1 : 0, thick);
            PuddingArt.Burner(a, Pot.x, Pot.y + 10, PotRx - 6, PotRy - 4, phase == Phase.Slurry, K.Time);
            float level = Mathf.Clamp01(.85f - pour * .5f);
            PuddingArt.Saucepan(a, Pot.x, Pot.y, PotRx, PotRy, PotDepth, col, level, phase == Phase.Slurry ? .5f + thick * .3f : 0, K.Time);
            float lr = (PotRx - 4) * (.6f + .4f * level), lry = (PotRy - 3.5f) * (.6f + .4f * level), ly = Pot.y + 1 + (1 - level) * PotDepth * .45f;
            for (int i = 0; i < 18; i++)
            {
                float ang = Hash(i, 31) * Mathf.PI * 2, r = Mathf.Sqrt(Hash(33, i)) * .8f;
                TangsuyukArt.Veg(a, Pot.x + Mathf.Cos(ang) * r * lr, ly + Mathf.Sin(ang) * r * lry, i % 3, i, .6f);
            }

            // Thick sauce shows as a glossy sheen; thin sauce stays clear.
            if (thick > .5f)
                for (int i = 0; i < 6; i++)
                    a.FillRect(Mathf.Round(Pot.x - lr * .5f + i * 6), Mathf.Round(ly - lry * .4f + (i % 2)), 3, 1, Color.white, .3f + thick * .3f);
            TangsuyukArt.Plated(a, PlateAt.x, PlateAt.y, 72, 44, S.Count, S.Bite(S.Tone), Mathf.Min(1, pour), thick, K.Time);
        }

        public override void ArtTop(PixelCanvas a)
        {
            if (Done || phase == Phase.Done2)
                return;
            float t = 1 - act / .4f;
            if (phase == Phase.Slurry)
            {
                if (act > 0)
                    DongpoArt.Spoon(a, Pot.x, Pot.y - 20, TangsuyukArt.Milky, t);
                else
                    Arrow(a, Pot.x, Pot.y - 30);
            }
            else if (act > 0)
            {
                // A ladle of sauce over the plate.
                Color32 col = TangsuyukArt.SauceColor(S.Ketchup ? 1 : 0, thick);
                a.Ellipse(PlateAt.x - 6, PlateAt.y - 34, 9, 5, KitchenArt.Out);
                a.Ellipse(PlateAt.x - 6, PlateAt.y - 34, 8, 4, KitchenArt.Steel[2]);
                a.Ellipse(PlateAt.x - 6, PlateAt.y - 35, 6, 2, col);
                for (int i = 0; i < 26; i++)
                    a.FillRect(PlateAt.x - 3, PlateAt.y - 30 + i, 3, 1, col, .9f);
                for (int i = 0; i < 30; i++)
                    a.FillRect(PlateAt.x + 2 + i, PlateAt.y - 36 - i * .7f, 2, 2, KitchenArt.Steel[2]);
            }
            else
                Arrow(a, PlateAt.x, PlateAt.y - 30);
        }
    }
}
