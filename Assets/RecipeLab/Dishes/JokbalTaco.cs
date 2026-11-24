using System.Collections.Generic;
using UnityEngine;
using static FantasyClinaryArk.Px;

namespace FantasyClinaryArk
{
    /// <summary>
    /// One B04 족발 타코 as it is being made. The source gives the 적양파 피클 (식초 100ml, 물 100ml, 설탕 50g, 소금 5g,
    /// 가장자리에 기포가 올라오면, 뜨거울 때 바로 붓고, 실온에서 식힌 뒤 냉장 2시간 이상), both sauces with their
    /// amounts, the tortilla (앞뒤로 중약불 20초) and 적채 · 루꼴라. The 족발 is ready-made. Decided here: 적양파
    /// 2~3mm, 실온 40~80분, 후추 약간 = 1~1.5바퀴, 청양고추 · 마늘은 다져서, 타코 2개, 적채 2~3mm, 족발 2~3점과
    /// 소스 2~3줄씩. The assembly order follows the source's 보완 예시.
    /// </summary>
    internal sealed class TacoState
    {
        public float Vinegar = 100, Water = 100, Sugar = 50, Salt = 5, Brine = 89;
        public List<float> Onion = new List<float>();
        public float PourTemp = 82, CoolMin = 52, FridgeH = 2.9f;
        public float Mayo = 100, Yuzu = 30, LimeA = 15, Pepper = 1.2f, MixA = 1.1f;
        public float LimeB = 40, Fish = 20, SugarB = 15, Chops = 10, MixB = 2;
        public float[] Toast = { 20, 20, 20, 20 };
        public List<float> Cabbage = new List<float>();
        public TacoLook[] Tacos = new TacoLook[2];
        public System.Action Changed;

        public TacoState()
        {
            for (int i = 0; i < 2; i++)
                Tacos[i] = new TacoLook { Toast = 1, Base = 1, Jokbal = 3, Pickle = 1, Sauce = i, SauceLines = 1 };
        }

        public float ToastOf(int tortilla) => (Toast[tortilla * 2] + Toast[tortilla * 2 + 1]) / 40f;
        public float Pink => Mathf.Clamp01(.3f + Mathf.Min(1, CoolMin / 80f) * .2f + Mathf.Min(1, FridgeH / 2f) * .5f);

        public void Reset()
        {
            Vinegar = Water = Sugar = Salt = Brine = 0;
            Onion = new List<float>();
            PourTemp = CoolMin = FridgeH = 0;
            Mayo = Yuzu = LimeA = Pepper = MixA = 0;
            LimeB = Fish = SugarB = Chops = MixB = 0;
            Toast = new float[4];
            Cabbage = new List<float>();
            Tacos = new TacoLook[2];
            Tacos[1].Sauce = 1;
            Changed?.Invoke();
        }

        /// <summary>The result card's one line: the few amounts that make this dish. It has to fit the card (the sim measures it).</summary>
        public string Summary() =>
            $"피클 {Brine:0}℃ · 냉장 {FridgeH:0.#}시간 · 토르티야 {(Toast[0] + Toast[1] + Toast[2] + Toast[3]) / 4:0}초씩";
    }

    internal static class JokbalTaco
    {
        public static PotatoKitchen.CustomCourse Course(Recipe recipe)
        {
            var s = new TacoState();
            for (int i = 0; i < 20; i++)
                s.Onion.Add(.25f);
            for (int i = 0; i < 16; i++)
                s.Cabbage.Add(.25f);
            var course = new PotatoKitchen.CustomCourse
            {
                Dish = "족발 타코",
                Stage = recipe.Id,
                FinishLabel = "완성된 족발 타코 보기",
                GoodLine = "새콤한 피클에 루꼴라까지, 족발이 하나도 안 느끼해. 소스 두 가지 다 맛있어!",
                BadLine = "음… 피클이 덜 절여졌거나 토르티야가 탔네. 다음엔 시간을 지켜 보자.",
            };
            s.Changed = () => course.Measure = s.Summary();
            course.Reset = s.Reset;
            course.DrawResult = (art, k) =>
            {
                EggplantArt.Plate(art, 96, 98, 86, 42);
                TacoGame.Tacos(art, s, 58, 92, 126, 104, 36, 22);
                k.Parts.Draw(art);
            };
            course.Steps = new[]
            {
                new PotatoKitchen.StepDef
                {
                    Name = "피클물 끓이기", Time = 60, Stove = true, Demo = PotatoKitchen.Demo.Hold,
                    Make = k => new BrineGame(k, s),
                    Desc = "식초 100ml, 물 100ml, 설탕 50g, 소금 5g을 냄비에 붓고, 가장자리에 기포가 올라오기 시작할 때까지 끓여요. 누르고 있는 동안 붓고, 불도 누르고 있는 동안만 켜져요. 팔팔 끓이면 식초가 날아가요.",
                    Hint = "누르고 있다가 양이 맞으면 떼기 × 4 → 가장자리 기포에서 떼기", Clue = "원문 피클 1 · 식초 100ml, 물 100ml, 설탕 50g, 소금 5g 가장자리에 기포 올라오기 시작할 때까지 끓임"
                },
                new PotatoKitchen.StepDef
                {
                    Name = "양파 채썰어 뜨거운 피클물 붓기", Time = 60, Demo = PotatoKitchen.Demo.Tap,
                    Make = k => new OnionPourGame(k, s),
                    Desc = "적양파를 채썰고, 피클물이 뜨거울 때 바로 부어요. 썰기는 원문에 굵기가 없어 2~3mm로 정했어요. 써는 동안에도 피클물이 식으니 서둘러요.",
                    Hint = "칼이 2~3mm에 올 때 자르기 → 바로 붓기", Clue = "원문 피클 2~3 · 적양파를 채썰고, 뜨거운 피클물을 바로 붓는다"
                },
                new PotatoKitchen.StepDef
                {
                    Name = "실온에서 식혀 냉장 2시간", Time = 50, Demo = PotatoKitchen.Demo.Tap,
                    Make = k => new CoolPickleGame(k, s),
                    Desc = "실온에서 식힌 뒤 냉장고에 2시간 이상 넣어 둬요. 뜨거울 때 넣으면 냉장고 속이 데워져요. 실온은 원문에 시간이 없어 실온까지 식는 40~80분으로 정했어요. 실온에서는 1초가 3분, 냉장고에서는 1초가 10분이에요.",
                    Hint = "실온까지 식으면 냉장고로 → 2시간 넘으면 꺼내기", Clue = "원문 피클 4~5 · 실온에서 식히고, 냉장고에서 2시간 이상 넣어둔다"
                },
                new PotatoKitchen.StepDef
                {
                    Name = "유자 라임 마요 만들기", Time = 60, Demo = PotatoKitchen.Demo.Hold,
                    Make = k => new YuzuMayoGame(k, s),
                    Desc = "마요네즈 100g, 유자청 30g, 라임즙 15g, 후추 약간을 넣고 모두 섞어요. 누르고 있는 동안 넣고, 양이 맞으면 떼요. 후추 '약간'은 그라인더 1바퀴쯤으로 정했어요.",
                    Hint = "마요 100g → 유자청 30g → 라임즙 15g → 후추 약간 → 섞기", Clue = "원문 타코 소스 · 마요네즈 100g, 유자청 30g, 라임즙 15g, 후추 약간 넣고 모두 섞기"
                },
                new PotatoKitchen.StepDef
                {
                    Name = "고추 라임 소스 만들기", Time = 60, Demo = PotatoKitchen.Demo.Tap,
                    Make = k => new ChiliLimeGame(k, s),
                    Desc = "라임즙 40ml, 피쉬소스 20ml, 설탕 15g, 청양고추 1개, 마늘 반쪽을 넣고 섞어요. 라임 반 개를 한 번 짜면 10ml, 피쉬소스는 한 번에 5ml, 설탕은 1큰술(15g)이에요. 고추와 마늘은 원문에 써는 법이 없어 잘게 다지기로 정했어요.",
                    Hint = "라임 4번 → 피쉬소스 4번 → 설탕 1 → 다지기 8~12번 → 섞기 2~3번", Clue = "원문 타코 소스 · 라임즙 40ml, 피쉬소스 20ml, 설탕 15g, 청양고추 1개, 마늘반쪽 넣고 섞기"
                },
                new PotatoKitchen.StepDef
                {
                    Name = "토르티야 앞뒤로 20초씩 데우기", Time = 60, Stove = true, Demo = PotatoKitchen.Demo.Tap,
                    Make = k => new TortillaGame(k, s),
                    Desc = "토르티야를 중약불에서 앞뒤로 20초 정도만 데워요. 타코 2개를 만들어요(개수는 원문에 없어 정했어요). 1초가 2초예요.",
                    Hint = "20초에 뒤집기 → 20초에 꺼내기 × 2장", Clue = "원문 그 외 · 타코는 앞뒤로 중약불로 20초 정도만 데운다"
                },
                new PotatoKitchen.StepDef
                {
                    Name = "적채 채썰기", Time = 50, Demo = PotatoKitchen.Demo.Tap,
                    Make = k => new CabbageGame(k, s),
                    Desc = "적채를 채썰어 아삭한 식감을 더해요. 굵기는 원문에 없어 2~3mm로 정했어요.",
                    Hint = "칼이 2~3mm에 올 때 자르기", Clue = "원문 그 외 · 적채를 채썰어서 식감을 담당한다"
                },
                new PotatoKitchen.StepDef
                {
                    Name = "타코 조립하기", Time = 60, Demo = PotatoKitchen.Demo.Tap,
                    Make = k => new AssembleTacoGame(k, s),
                    Desc = "데운 토르티야에 적채와 루꼴라를 깔고, 썬 족발과 적양파 피클을 올린 뒤 소스를 뿌려요. 조립 순서는 원문의 보완 예시예요. 한 개는 유자 라임 마요, 한 개는 고추 라임 소스로 해요. 족발과 소스 양은 원문에 없어 2~3점, 2~3줄로 정했어요.",
                    Hint = "적채 · 루꼴라 → 족발 2~3점 → 피클 → 소스 2~3줄 × 2개", Clue = "원문 조립 순서(보완 예시) · 토르티야에 적채와 루꼴라, 족발과 피클, 소스"
                }
            };
            course.Measure = s.Summary();
            return course;
        }
    }

    // ====================================================================== shared
    internal abstract class TacoGame : LabGame
    {
        protected readonly TacoState S;
        private static PixelSprite board;

        protected TacoGame(KitchenContext k, TacoState s) : base(k) => S = s;

        protected override void Commit() => S.Changed?.Invoke();

        protected static void Board(PixelCanvas a)
        {
            board ??= KitchenArt.CuttingBoard(236, 104);
            a.Blit(board, 34, 44);
        }

        public static void Tacos(PixelCanvas a, TacoState s, float x1, float y1, float x2, float y2, float rx, float ry)
        {
            TacoLook l1 = s.Tacos[0], l2 = s.Tacos[1];
            l1.Toast = s.ToastOf(0);
            l2.Toast = s.ToastOf(1);
            JokbalTacoArt.Taco(a, x1, y1, rx, ry, l1, 3);
            JokbalTacoArt.Taco(a, x2, y2, rx, ry, l2, 9);
        }

        /// <summary>A pour stream falling from (<paramref name="x"/>, <paramref name="y0"/>) to <paramref name="y1"/>.</summary>
        protected void Stream(PixelCanvas a, float x, float y0, float y1, Color32 c, float w = 2)
        {
            for (float y = y0; y < y1; y++)
            {
                float wob = Mathf.Sin(y * .4f + K.Time * 20) * .5f;
                a.FillRect(Mathf.Round(x + wob - w / 2) - 1, y, w + 2, 1, KitchenArt.Out, .4f);
                a.FillRect(Mathf.Round(x + wob - w / 2), y, w, 1, c);
            }
        }

        /// <summary>A simple round wall clock, its minute hand at <paramref name="minutes"/>.</summary>
        internal static void Clock(PixelCanvas a, float cx, float cy, float minutes)
        {
            a.Ellipse(cx, cy, 13, 13, KitchenArt.Out);
            a.Ellipse(cx, cy, 12, 12, Hex("#f4efe2"));
            for (int i = 0; i < 12; i++)
            {
                float ang = i / 12f * Mathf.PI * 2;
                a.FillRect(Mathf.Round(cx + Mathf.Sin(ang) * 10), Mathf.Round(cy - Mathf.Cos(ang) * 10), 1, 1, KitchenArt.Out);
            }

            float m = minutes / 60f * Mathf.PI * 2, h = minutes / 720f * Mathf.PI * 2 + 1.2f;
            for (int k = 0; k < 9; k++)
                a.FillRect(Mathf.Round(cx + Mathf.Sin(m) * k), Mathf.Round(cy - Mathf.Cos(m) * k), 1, 1, Hex("#c83a2a"));
            for (int k = 0; k < 6; k++)
                a.FillRect(Mathf.Round(cx + Mathf.Sin(h) * k), Mathf.Round(cy - Mathf.Cos(h) * k), 2, 1, KitchenArt.Out);
        }
    }

    /// <summary>A step where holding down pours (or heats) and letting go stops: one zone after another.</summary>
    internal abstract class HoldPourGame : TacoGame
    {
        protected bool holding;
        protected int phase;
        protected float wait;

        protected HoldPourGame(KitchenContext k, TacoState s) : base(k, s) { }

        protected abstract int Phases { get; }
        protected abstract float Value { get; }
        protected abstract float Low { get; }
        protected abstract void Pour(float dt);
        protected virtual void Rest(float dt) { }
        protected abstract void End();
        protected virtual Sfx Sound => Sfx.Pour;
        private float sound;

        public override void Update(float dt, bool active)
        {
            wait = Mathf.Max(0, wait - dt);
            sound -= dt;
            if (Done)
                return;
            if (holding && active && wait <= 0)
            {
                idle = 0;
                Pour(dt);
                if (sound <= 0)
                {
                    K.Play(Sound);
                    sound = .5f;
                }

                Commit();
            }
            else
            {
                idle += dt;
                Rest(dt);
            }

            if (!holding && wait <= 0 && Settled(Value, Low))
            {
                if (phase + 1 >= Phases)
                    End();
                else
                {
                    phase++;
                    wait = .4f;
                }
            }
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
    }

    // ====================================================================== 1. 피클물
    internal sealed class BrineGame : HoldPourGame
    {
        private static readonly Vector2 Pot = new Vector2(150, 100), VinegarAt = new Vector2(40, 150), JugAt = new Vector2(276, 150), SugarAt = new Vector2(44, 84),
            SaltAt = new Vector2(276, 84);
        private const float Rx = 56, Ry = 26, Depth = 22;
        private readonly float[] amt = new float[4];
        private float temp = 20;

        public BrineGame(KitchenContext k, TacoState s) : base(k, s)
        {
            S.Vinegar = S.Water = S.Sugar = S.Salt = 0;
            S.Brine = 20;
        }

        private static readonly float[] Rate = { 40, 40, 20, 2.5f }, Lo = { 95, 95, 47, 4.5f }, Hi = { 105, 105, 53, 5.5f }, Max = { 160, 160, 80, 10 };
        private static readonly string[] Names = { "식초", "물", "설탕", "소금" }, Units = { "ml", "ml", "g", "g" };
        protected override int Phases => 5;
        protected override float Value => phase < 4 ? amt[phase] : temp;
        protected override float Low => phase < 4 ? Lo[phase] : 84;
        protected override Sfx Sound => phase == 4 ? Sfx.Sizzle : phase >= 2 ? Sfx.Salt : Sfx.Pour;

        protected override void Pour(float dt)
        {
            if (phase < 4)
                amt[phase] = Mathf.Min(Max[phase], amt[phase] + Rate[phase] * dt);
            else
                temp = Mathf.Min(100, temp + 7 * dt);
            Sync();
        }

        // Off the flame the brine just sits at its temperature for the few seconds that matter here.
        protected override void Rest(float dt) => S.Brine = temp;

        private void Sync()
        {
            S.Vinegar = amt[0];
            S.Water = amt[1];
            S.Sugar = amt[2];
            S.Salt = amt[3];
            S.Brine = temp;
        }

        protected override void End()
        {
            int sum = 0;
            for (int i = 0; i < 4; i++)
                sum += Band(amt[i], Lo[i], Hi[i], Lo[i] * .8f, Hi[i] * 1.2f, 70, 40);
            int amounts = sum / 4, heat = Band(temp, 84, 94, 75, 99, 65, 35);
            int score = (amounts * 2 + heat) / 3;
            Sync();
            string note = score >= 90 ? "식초 · 물 · 설탕 · 소금을 정확히 넣고, 기포가 올라올 때 불을 껐어요"
                : amounts < 100 ? $"{WorstName()} 양이 맞지 않아요" : temp < 84 ? "아직 기포가 안 올라왔어요" : "팔팔 끓여 식초가 날아갔어요";
            Grade(score, note);
        }

        private string WorstName()
        {
            for (int i = 0; i < 4; i++)
                if (amt[i] < Lo[i] || amt[i] > Hi[i])
                    return Names[i];
            return "재료";
        }

        public override (int, string) Timeout()
        {
            Sync();
            return (phase * 15, "양이 맞으면 떼고, 가장자리에 기포가 올라오면 불을 꺼요");
        }

        public override void Skip()
        {
            S.Vinegar = S.Water = 100;
            S.Sugar = 50;
            S.Salt = 5;
            S.Brine = 89;
        }

        public override string Measure() => phase < 4 ? $"{Names[phase]} {amt[phase]:0.#}{Units[phase]}" : $"피클물 {temp:0}℃";

        public override void Gauges(List<Gauge> list)
        {
            if (phase < 4)
                list.Add(Zone(Names[phase], amt[phase], Max[phase], Lo[phase], Hi[phase], $"{amt[phase]:0.#}{Units[phase]}", $"{(Lo[phase] + Hi[phase]) / 2:0.#}{Units[phase]}"));
            else
                list.Add(Zone("가장자리 기포까지 끓이기", temp, 100, 84, 94,
                    temp >= 97 ? "팔팔 끓어요" : temp >= 84 ? "가장자리 기포!" : $"{temp:0}℃", "가장자리 기포"));
        }

        public override Callout? Shout =>
            phase == 4 && temp >= 84 && temp <= 94 ? new Callout("불 끄기!", "#a8dcb0") : phase == 4 && temp > 96 ? new Callout("끓어 넘쳐요!", "#ff9a7a") : (Callout?)null;

        public override void Art(PixelCanvas a)
        {
            bool fire = phase == 4 && holding;
            PuddingArt.Burner(a, Pot.x, Pot.y + 12, Rx - 8, Ry - 4, fire, K.Time);
            float level = Mathf.Clamp01((amt[0] + amt[1]) / 200f) * .9f + (amt[2] > 0 ? .05f : 0);
            PuddingArt.Saucepan(a, Pot.x, Pot.y, Rx, Ry, Depth, Mix(JokbalTacoArt.Brine, Hex("#f4f0e0"), Mathf.Clamp01(amt[2] / 50f) * (temp < 50 ? .6f : .1f)),
                level, 0, K.Time);
            JokbalTacoArt.EdgeBubbles(a, Pot.x, Pot.y, Rx, Ry, Depth, level, Mathf.Clamp((temp - 78) / 12f, 0, 1.6f), JokbalTacoArt.Brine, K.Time);
            JokbalTacoArt.Steam(a, Pot.x - 10, Pot.y - 20, 50, (temp - 60) / 30f, K.Time);
            // Sugar not yet dissolved lies on the bottom while it is cold.
            if (amt[2] > 0 && temp < 60)
                for (int i = 0; i < amt[2] * (1 - (temp - 20) / 40f); i++)
                    a.FillRect(Mathf.Round(Pot.x + (Hash(i, 3) - .5f) * 40), Mathf.Round(Pot.y + 4 + (Hash(5, i) - .5f) * 12), 1, 1, Hex("#ffffff"));

            if (!(holding && phase == 0))
                a.Blit(JokbalTacoArt.Vinegar, VinegarAt.x - 8, VinegarAt.y - 44);
            if (!(holding && phase == 1))
                a.Blit(PuddingArt.Jug(1 - amt[1] / 120f, Hex("#cfe6ee")), JugAt.x - 17, JugAt.y - 34);
            if (!(holding && phase == 2))
                a.Blit(PuddingArt.SugarBowl, SugarAt.x - 15, SugarAt.y - 9);
            if (!(holding && phase == 3))
                a.Blit(JokbalTacoArt.Salt, SaltAt.x - 13, SaltAt.y - 8);
        }

        public override void ArtTop(PixelCanvas a)
        {
            if (Done)
                return;
            if (!holding || wait > 0)
            {
                if (phase < 4)
                {
                    Vector2 at = phase == 0 ? VinegarAt - new Vector2(0, 48) : phase == 1 ? JugAt - new Vector2(0, 38) : phase == 2 ? SugarAt - new Vector2(0, 12) : SaltAt - new Vector2(0, 12);
                    Arrow(a, at.x, at.y);
                }

                return;
            }

            // The thing being poured, tipped over the pot.
            float sx = Pot.x - 10, sy = Pot.y - 52;
            switch (phase)
            {
                case 0:
                    a.BlitRotated(JokbalTacoArt.Vinegar, sx, sy, 2.2f, -8, -4);
                    Stream(a, sx - 6, sy + 6, Pot.y - 2, Hex("#eef2e4"));
                    break;
                case 1:
                    a.BlitRotated(PuddingArt.Jug(.6f, Hex("#cfe6ee")), sx + 6, sy + 8, -.9f, -2, -2);
                    Stream(a, sx + 2, sy + 12, Pot.y - 2, Hex("#cfe6ee"), 3);
                    break;
                case 2:
                case 3:
                    DongpoArt.Spoon(a, sx + 6, sy + 22, Hex("#fbf6ec"), (K.Time * 2) % 1, true);
                    for (int i = 0; i < 3; i++)
                        a.FillRect(Mathf.Round(sx + 2 + Hash(i, Mathf.FloorToInt(K.Time * 10)) * 4), sy + 30 + ((K.Time * 40 + i * 7) % 26), 1, 1, Hex("#ffffff"));
                    break;
            }
        }
    }

    // ====================================================================== 2. 적양파 채썰어 붓기
    internal sealed class OnionPourGame : TacoGame
    {
        private const float L = 5, Ppcm = 20, X0 = 110, Cy = 100, Speed = .3f;
        private static readonly Vector2 Pile = new Vector2(78, 116), PotAt = new Vector2(282, 64), JarAt = new Vector2(150, 150);
        private readonly List<float> cuts = new List<float>();
        private bool pouring;
        private float knife, act, temp, pour, wait;

        public OnionPourGame(KitchenContext k, TacoState s) : base(k, s)
        {
            S.Onion = new List<float>();
            temp = S.Brine > 30 ? S.Brine : 89;
            S.PourTemp = 0;
        }

        private float Last => cuts.Count == 0 ? 0 : cuts[cuts.Count - 1];
        private float Piece => knife - Last;

        public override void Update(float dt, bool active)
        {
            idle += dt;
            act = Mathf.Max(0, act - dt);
            wait = Mathf.Max(0, wait - dt);
            if (Done)
                return;
            if (active)
                temp = Mathf.Max(25, temp - .45f * dt);
            if (pour > 0)
            {
                pour = Mathf.Min(1, pour + dt * .9f);
                if (pour >= 1)
                    End();
                return;
            }

            if (!active || pouring || wait > 0)
                return;
            knife = Mathf.Min(Mathf.Min(L, Last + .8f), knife + dt * Speed);
        }

        public override void Down(Vector2 p) => Submit();

        public override void Submit()
        {
            if (Done || wait > 0 || pour > 0)
                return;
            if (pouring)
            {
                pour = .01f;
                S.PourTemp = temp;
                K.Play(Sfx.Pour);
                Commit();
                return;
            }

            if (Piece < .1f)
                return;
            idle = 0;
            act = .25f;
            S.Onion.Add(Piece);
            cuts.Add(knife);
            K.Play(Sfx.Stamp);
            K.Shake = .04f;
            if (L - knife < .25f)
            {
                pouring = true;
                wait = .5f;
            }

            Commit();
        }

        private void End()
        {
            int cut = 0;
            foreach (float p in S.Onion)
                cut += Band(p, .2f, .3f, .12f, .5f, 70, 35);
            cut = S.Onion.Count == 0 ? 0 : cut / S.Onion.Count;
            int hot = Band(S.PourTemp, 75, 100, 60, 100, 70, 40);
            int score = (cut * 3 + hot * 2) / 5;
            string note = score >= 90 ? $"적양파 {S.Onion.Count}가닥에 {S.PourTemp:0}℃ 피클물을 바로 부었어요"
                : cut < 100 ? "적양파 굵기가 들쭉날쭉해요. 2~3mm로" : "피클물이 식은 뒤에 부었어요. 뜨거울 때 바로";
            Grade(score, note);
        }

        public override (int, string) Timeout()
        {
            if (S.Onion.Count == 0)
                S.Onion.AddRange(new[] { .8f, .8f, .8f });
            S.PourTemp = S.PourTemp > 0 ? S.PourTemp : temp;
            Commit();
            return (pouring ? 30 : 10, "2~3mm로 썰고, 뜨거울 때 바로 부어요");
        }

        public override void Skip()
        {
            S.Onion = new List<float>();
            for (int i = 0; i < 20; i++)
                S.Onion.Add(.25f);
            S.PourTemp = 82;
        }

        public override string Measure() => $"적양파 {S.Onion.Count}가닥 · 피클물 {temp:0}℃";

        public override void Gauges(List<Gauge> list)
        {
            if (!pouring)
                list.Add(Zone($"적양파 {cuts.Count + 1}번째", Piece * 10, 8, 2, 3, $"{Piece * 10:0.#}mm", "2~3mm"));
            else
                list.Add(Plain("뜨거울 때 바로 붓기", pour, pour > 0 ? "붓는 중" : "붓기"));
            list.Add(Plain("피클물 온도", temp / 100, $"{temp:0}℃"));
        }

        public override Callout? Shout => !pouring && Piece >= .2f && Piece <= .3f ? new Callout("지금 자르기!", "#a8dcb0") : (Callout?)null;

        public override void Art(PixelCanvas a)
        {
            if (!pouring)
            {
                Board(a);
                JokbalTacoArt.OnionPile(a, Pile.x, Pile.y, S.Onion.Count, 0);
                JokbalTacoArt.OnionHalf(a, X0, X0 + L * Ppcm, Cy, 15, Last * Ppcm);
                PuddingArt.Saucepan(a, PotAt.x, PotAt.y, 26, 12, 12, JokbalTacoArt.Brine, .8f, 0, K.Time);
                JokbalTacoArt.Steam(a, PotAt.x, PotAt.y - 10, 24, (temp - 55) / 30f, K.Time);
                return;
            }

            // The jar of sliced onion waiting for the hot liquid.
            JokbalTacoArt.Jar(a, JarAt.x, JarAt.y, 50, 66, S.Onion.Count, pour * .9f, JokbalTacoArt.Brine, pour * .15f, false);
            JokbalTacoArt.Steam(a, JarAt.x, JarAt.y - 70, 40, pour * (temp - 50) / 30f, K.Time);
        }

        public override void ArtTop(PixelCanvas a)
        {
            if (Done)
                return;
            if (!pouring)
            {
                if (wait <= 0)
                    Knife(a, X0 + knife * Ppcm, act > 0 ? Cy + 10 : Cy - 18);
                return;
            }

            if (pour <= 0)
            {
                PuddingArt.Saucepan(a, PotAt.x, PotAt.y, 26, 12, 12, JokbalTacoArt.Brine, .8f, 0, K.Time);
                JokbalTacoArt.Steam(a, PotAt.x, PotAt.y - 10, 24, (temp - 55) / 30f, K.Time);
                Arrow(a, PotAt.x, PotAt.y - 18);
                return;
            }

            // The saucepan tipped over the jar.
            float t = Mathf.Min(1, pour * 4);
            Vector2 p = Vector2.Lerp(PotAt, JarAt + new Vector2(30, -96), t);
            PuddingArt.Saucepan(a, p.x, p.y, 26, 12, 12, JokbalTacoArt.Brine, .8f * (1 - pour), 0, K.Time);
            if (t >= 1 && pour < .95f)
                Stream(a, p.x - 22, p.y + 2, JarAt.y - 6 - pour * 50, JokbalTacoArt.Brine, 3);
        }
    }

    // ====================================================================== 3. 식히고 냉장
    internal sealed class CoolPickleGame : TacoGame
    {
        private static readonly Vector2 JarAt = new Vector2(160, 150), ClockAt = new Vector2(40, 40);
        private bool fridge;
        private float minutes, hours, wait, act, t0;

        public CoolPickleGame(KitchenContext k, TacoState s) : base(k, s)
        {
            t0 = (S.PourTemp > 30 ? S.PourTemp : 82) - 8;
            S.CoolMin = S.FridgeH = 0;
        }

        private float Temp => 25 + (t0 - 25) * Mathf.Exp(-minutes / 22f);

        public override void Update(float dt, bool active)
        {
            idle += dt;
            act = Mathf.Max(0, act - dt);
            wait = Mathf.Max(0, wait - dt);
            if (Done || !active || wait > 0)
                return;
            if (!fridge)
            {
                minutes = Mathf.Min(150, minutes + dt * 3);
                S.CoolMin = minutes;
                if (minutes >= 150)
                    Submit();
            }
            else
            {
                hours = Mathf.Min(6, hours + dt / 6);
                S.FridgeH = hours;
                if (hours >= 6)
                    End();
            }

            Commit();
        }

        public override void Down(Vector2 p) => Submit();

        public override void Submit()
        {
            if (Done || wait > 0)
                return;
            idle = 0;
            act = .4f;
            K.Play(Sfx.Tap);
            if (!fridge)
            {
                fridge = true;
                wait = .6f;
            }
            else
                End();
            Commit();
        }

        private void End()
        {
            int cool = Band(minutes, 40, 80, 25, 130, 70, 40);
            int cold = hours >= 2 ? 100 : hours >= 1.5f ? 70 : 35;
            int score = (cool + cold * 2) / 3;
            string note = score >= 90 ? $"실온에서 {minutes:0}분 식히고 냉장고에서 {hours:0.#}시간 절였어요"
                : cool < 100 ? minutes < 40 ? "아직 뜨거울 때 냉장고에 넣었어요" : "실온에 너무 오래 두었어요" : "냉장 2시간이 안 돼 덜 절여졌어요";
            Grade(score, note);
        }

        public override (int, string) Timeout()
        {
            Commit();
            return (fridge ? 40 : 10, "실온까지 식으면 냉장고에 2시간 이상");
        }

        public override void Skip()
        {
            S.CoolMin = 52;
            S.FridgeH = 2.9f;
        }

        public override string Measure() => fridge ? $"냉장 {hours:0.#}시간" : $"실온 {minutes:0}분 · {Temp:0}℃";

        public override void Gauges(List<Gauge> list)
        {
            if (!fridge)
                list.Add(Zone("실온에서 식히기", minutes, 150, 40, 80, $"{Temp:0}℃ · {minutes:0}분", "실온까지"));
            else
                list.Add(Zone("냉장 2시간 이상", hours, 6, 2, 5, $"{hours:0.#}시간", "2시간 이상"));
        }

        public override Callout? Shout =>
            !fridge && minutes >= 40 && minutes <= 80 ? new Callout("냉장고로!", "#a8dcb0") : fridge && hours >= 2 ? new Callout("다 절여졌어요!", "#a8dcb0") : (Callout?)null;

        public override void Art(PixelCanvas a)
        {
            float pink = Mathf.Clamp01(.3f + Mathf.Min(1, minutes / 80f) * .2f + Mathf.Min(1, hours / 2f) * .5f);
            Color32 liquid = Mix(JokbalTacoArt.Brine, JokbalTacoArt.PinkBrine, pink);
            if (!fridge || wait > 0)
            {
                Clock(a, ClockAt.x, ClockAt.y, minutes + 600);
                float fade = fridge ? wait / .6f : 1;
                JokbalTacoArt.Jar(a, JarAt.x, JarAt.y + (1 - fade) * 20, 54, 74, S.Onion.Count, .9f, liquid, pink, true);
                JokbalTacoArt.Steam(a, JarAt.x, JarAt.y - 84, 40, (Temp - 40) / 30f, K.Time);
                return;
            }

            PulledPorkArt.Fridge(a, K.Time);
            JokbalTacoArt.Jar(a, 140, PulledPorkArt.FridgeShelf, 44, 60, S.Onion.Count, .9f, liquid, pink, true, Mathf.Clamp01(hours / 2));
        }
    }

    // ====================================================================== 4. 유자 라임 마요
    internal sealed class YuzuMayoGame : HoldPourGame
    {
        private static readonly Vector2 Bowl = new Vector2(150, 102), MayoAt = new Vector2(40, 152), JarAt = new Vector2(44, 84), LimeAt = new Vector2(276, 80),
            MillAt = new Vector2(284, 152);
        private static readonly float[] Rate = { 25, 10, 5, 1.2f, .35f }, Lo = { 95, 28, 14, 1, .9f }, Hi = { 105, 32, 16, 1.6f, 1.3f }, Max = { 160, 50, 30, 4, 1.8f };
        private static readonly string[] Names = { "마요네즈", "유자청", "라임즙", "후추 약간", "모두 섞기" };
        private readonly float[] v = new float[5];

        public YuzuMayoGame(KitchenContext k, TacoState s) : base(k, s)
        {
            S.Mayo = S.Yuzu = S.LimeA = S.Pepper = S.MixA = 0;
        }

        protected override int Phases => 5;
        protected override float Value => v[phase];
        protected override float Low => Lo[phase];
        protected override Sfx Sound => phase == 3 ? Sfx.Grate : phase == 4 ? Sfx.Stir : phase == 2 ? Sfx.Drip : Sfx.Pour;

        protected override void Pour(float dt)
        {
            v[phase] = Mathf.Min(Max[phase], v[phase] + Rate[phase] * dt);
            if (phase == 2 && R < dt * 8)
                K.Parts.Emit(LimeTop.x + (R - .5f) * 6, LimeTop.y + 6, 0, 40, Hex("#e8f0b0"), .5f, 200, 1, Bowl.y, true);
            if (phase == 3 && R < dt * 20)
                K.Parts.Emit(Bowl.x + (R - .5f) * 10, Bowl.y - 40, (R - .5f) * 20, 30, Hex("#2a2420"), .5f, 200, 1, Bowl.y + (R - .5f) * 10, true);
            Sync();
        }

        private Vector2 LimeTop => Bowl + new Vector2(10, -46);

        private void Sync()
        {
            S.Mayo = v[0];
            S.Yuzu = v[1];
            S.LimeA = v[2];
            S.Pepper = v[3];
            S.MixA = v[4];
        }

        protected override void End()
        {
            int sum = 0, worst = -1;
            for (int i = 0; i < 5; i++)
            {
                int b = Band(v[i], Lo[i], Hi[i], Lo[i] * .7f, Hi[i] * 1.4f, 70, 40);
                if (b < 100 && worst < 0)
                    worst = i;
                sum += b;
            }

            int score = sum / 5;
            Sync();
            Grade(score, score >= 90 ? "마요 100g, 유자청 30g, 라임즙 15g, 후추 약간을 고루 섞었어요"
                : worst == 4 ? v[4] < .9f ? "덜 섞여 유자청이 뭉쳐 있어요" : "너무 오래 저었어요" : $"{Names[worst]} 양이 맞지 않아요");
        }

        public override (int, string) Timeout()
        {
            Sync();
            return (phase * 15, "누르고 있다가 양이 맞으면 떼요");
        }

        public override void Skip()
        {
            S.Mayo = 100;
            S.Yuzu = 30;
            S.LimeA = 15;
            S.Pepper = 1.2f;
            S.MixA = 1.1f;
        }

        public override string Measure() => $"마요 {v[0]:0}g · 유자청 {v[1]:0}g · 라임즙 {v[2]:0}g";

        public override void Gauges(List<Gauge> list)
        {
            string val = phase < 3 ? $"{v[phase]:0}g" : phase == 3 ? $"{v[3]:0.#}바퀴" : v[4] >= .9f ? "고루 섞였어요" : "섞는 중";
            string zone = phase < 3 ? $"{(Lo[phase] + Hi[phase]) / 2:0}g" : phase == 3 ? "약간" : "고루";
            list.Add(Zone(Names[phase], v[phase], Max[phase], Lo[phase], Hi[phase], val, zone));
        }

        public override void Art(PixelCanvas a)
        {
            SteelBowl(a, Bowl.x, Bowl.y, 62, 26, 16, c => JokbalTacoArt.YuzuMayo(c, Bowl.x, Bowl.y + 2, 48, 18, v[0], v[1], v[2], v[3], v[4] / 1.1f));
            if (!(holding && phase == 0))
                a.Blit(SpamMayoArt.MayoBottle, MayoAt.x - 9, MayoAt.y - 44);
            a.Blit(JokbalTacoArt.YuzuJar, JarAt.x - 12, JarAt.y - 13);
            if (!(holding && phase == 2))
            {
                JokbalTacoArt.Lime(a, LimeAt.x - 10, LimeAt.y, v[2] > 7 ? 1 : 0);
                JokbalTacoArt.Lime(a, LimeAt.x + 10, LimeAt.y + 6, 0);
            }

            if (!(holding && phase == 3))
                a.Blit(JokbalTacoArt.Mill, MillAt.x - 6, MillAt.y - 34);
        }

        public override void ArtTop(PixelCanvas a)
        {
            if (Done)
                return;
            if (!holding || wait > 0)
            {
                Vector2 at = phase == 0 ? MayoAt - new Vector2(0, 48) : phase == 1 ? JarAt - new Vector2(0, 16) : phase == 2 ? LimeAt - new Vector2(0, 10) :
                    phase == 3 ? MillAt - new Vector2(0, 38) : Bowl - new Vector2(0, 30);
                Arrow(a, at.x, at.y);
                return;
            }

            switch (phase)
            {
                case 0:
                    a.BlitRotated(SpamMayoArt.MayoBottle, Bowl.x - 10, Bowl.y - 34, Mathf.PI, -9, -44);
                    Stream(a, Bowl.x - 10, Bowl.y - 30, Bowl.y, SpamMayoArt.MayoC, 3);
                    break;
                case 1:
                    DongpoArt.Spoon(a, Bowl.x + 16, Bowl.y - 18, JokbalTacoArt.YuzuC, (K.Time * 1.5f) % 1);
                    break;
                case 2:
                    JokbalTacoArt.Lime(a, LimeTop.x, LimeTop.y, Mathf.PingPong(K.Time * 2, 1));
                    a.Blit(HandDown, LimeTop.x - 10, LimeTop.y - 24);
                    break;
                case 3:
                    a.BlitRotated(JokbalTacoArt.Mill, Bowl.x, Bowl.y - 44, Mathf.PI + Mathf.Sin(K.Time * 10) * .15f, -6, -34);
                    break;
                default:
                    PuddingArt.Whisk(a, Bowl.x + Mathf.Cos(K.Time * 9) * 20, Bowl.y + 2 + Mathf.Sin(K.Time * 9) * 7, -1.1f);
                    break;
            }
        }
    }

    // ====================================================================== 5. 고추 라임 소스
    internal sealed class ChiliLimeGame : TacoGame
    {
        private enum Phase { Lime, Fish, Sugar, Mince, Mix }
        private static readonly Vector2 Bowl = new Vector2(196, 104), LimeAt = new Vector2(282, 66), FishAt = new Vector2(292, 160), SugarAt = new Vector2(196, 56),
            MinceAt = new Vector2(72, 122);
        private static PixelSprite smallBoard;
        private Phase phase;
        private int limes, dashes, spoons, chops, stirs;
        private float act, wait, added;

        public ChiliLimeGame(KitchenContext k, TacoState s) : base(k, s)
        {
            S.LimeB = S.Fish = S.SugarB = S.Chops = S.MixB = 0;
        }

        private int Count => phase switch { Phase.Lime => limes, Phase.Fish => dashes, Phase.Sugar => spoons, Phase.Mince => chops, _ => stirs };
        private float Lo => phase switch { Phase.Lime => 3.9f, Phase.Fish => 3.9f, Phase.Sugar => .9f, Phase.Mince => 7.9f, _ => 1.9f };

        public override void Update(float dt, bool active)
        {
            idle += dt;
            act = Mathf.Max(0, act - dt);
            wait = Mathf.Max(0, wait - dt);
            if (added > 0 && added < 1)
                added = Mathf.Min(1, added + dt * 2);
            if (!active || Done || wait > 0)
                return;
            if (Settled(Count, Lo))
            {
                if (phase == Phase.Mix)
                    End();
                else
                {
                    if (phase == Phase.Mince)
                        added = .01f;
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
                case Phase.Lime:
                    limes++;
                    K.Play(Sfx.Drip);
                    for (int i = 0; i < 6; i++)
                        K.Parts.Emit(Bowl.x + 10 + (R - .5f) * 6, Bowl.y - 30, (R - .5f) * 10, 40, Hex("#e8f0b0"), .4f, 200, 1, Bowl.y, true);
                    break;
                case Phase.Fish:
                    dashes++;
                    K.Play(Sfx.Drip);
                    break;
                case Phase.Sugar:
                    spoons++;
                    K.Play(Sfx.Salt);
                    break;
                case Phase.Mince:
                    chops++;
                    K.Play(Sfx.Stamp);
                    K.Shake = .03f;
                    break;
                default:
                    stirs++;
                    K.Play(Sfx.Stir);
                    break;
            }

            S.LimeB = limes * 10;
            S.Fish = dashes * 5;
            S.SugarB = spoons * 15;
            S.Chops = chops;
            S.MixB = stirs;
            Commit();
        }

        private void End()
        {
            int l = Band(limes, 3.9f, 4.1f, 2.9f, 5.1f, 70, 40), f = Band(dashes, 3.9f, 4.1f, 2.9f, 5.1f, 70, 40), s = Band(spoons, .9f, 1.1f, .9f, 2.1f, 60, 40);
            int c = Band(chops, 7.9f, 12.1f, 4.9f, 16.1f, 70, 40), m = Band(stirs, 1.9f, 3.1f, .9f, 5.1f, 70, 40);
            int score = (l + f + s + c + m) / 5;
            string note = score >= 90 ? "라임즙 40ml, 피쉬소스 20ml, 설탕 15g에 청양고추와 마늘을 섞었어요"
                : l < 100 ? "라임즙이 40ml가 아니에요" : f < 100 ? "피쉬소스가 20ml가 아니에요" : s < 100 ? "설탕이 15g이 아니에요"
                : c < 100 ? chops < 8 ? "고추와 마늘이 덜 다져졌어요" : "너무 다져 물러졌어요" : "덜 섞여 설탕이 가라앉아 있어요";
            Grade(score, note);
        }

        public override (int, string) Timeout()
        {
            Commit();
            return ((int)phase * 15, "라임 4번, 피쉬소스 4번, 설탕 1번, 다지고 섞어요");
        }

        public override void Skip()
        {
            S.LimeB = 40;
            S.Fish = 20;
            S.SugarB = 15;
            S.Chops = 10;
            S.MixB = 2;
        }

        public override string Measure() => $"라임즙 {limes * 10}ml · 피쉬소스 {dashes * 5}ml · 설탕 {spoons * 15}g";

        public override void Gauges(List<Gauge> list)
        {
            switch (phase)
            {
                case Phase.Lime:
                    list.Add(Zone("라임즙 짜기", limes * 10, 70, 39, 41, $"{limes * 10}ml", "40ml"));
                    break;
                case Phase.Fish:
                    list.Add(Zone("피쉬소스", dashes * 5, 40, 19, 21, $"{dashes * 5}ml", "20ml"));
                    break;
                case Phase.Sugar:
                    list.Add(Zone("설탕", spoons * 15, 45, 14, 16, $"{spoons * 15}g", "15g"));
                    break;
                case Phase.Mince:
                    list.Add(Zone("청양고추 1개 · 마늘 반쪽 다지기", chops, 18, 7.9f, 12.1f, chops > 12 ? "물러져요" : $"{chops}번", "잘게"));
                    break;
                default:
                    list.Add(Zone("섞기", stirs, 6, 1.9f, 3.1f, stirs >= 2 ? "설탕이 녹았어요" : $"{stirs}번", "고루"));
                    break;
            }
        }

        public override void Art(PixelCanvas a)
        {
            smallBoard ??= KitchenArt.CuttingBoard(104, 64);
            a.Blit(smallBoard, 20, 92);
            if (phase <= Phase.Mince || added < 1)
                JokbalTacoArt.Minced(a, MinceAt.x - (added > 0 ? added * 40 : 0), MinceAt.y, chops / 10f);
            SteelBowl(a, Bowl.x, Bowl.y, 52, 22, 14, c =>
                JokbalTacoArt.ChiliLime(c, Bowl.x, Bowl.y + 2, 40, 15, limes * 10, dashes * 5, spoons * 15, added > 0 ? 1 : 0, stirs / 2f, K.Time));
            for (int i = 0; i < 4; i++)
                if (i >= limes)
                    JokbalTacoArt.Lime(a, LimeAt.x - 14 + (i % 2) * 22, LimeAt.y + (i / 2) * 12, 0);
                else if (i == limes - 1 && phase == Phase.Lime)
                    JokbalTacoArt.Lime(a, LimeAt.x - 14 + (i % 2) * 22, LimeAt.y + (i / 2) * 12, 1);
            a.Blit(JokbalTacoArt.FishSauce, FishAt.x - 7, FishAt.y - 38);
            a.Blit(PuddingArt.SugarBowl, SugarAt.x - 15, SugarAt.y - 9);
        }

        public override void ArtTop(PixelCanvas a)
        {
            if (Done)
                return;
            float t = act > 0 ? 1 - act / .4f : 0;
            if (act > 0)
            {
                switch (phase)
                {
                    case Phase.Lime:
                        JokbalTacoArt.Lime(a, Bowl.x + 10, Bowl.y - 40, t);
                        a.Blit(HandDown, Bowl.x, Bowl.y - 62 + t * 4);
                        return;
                    case Phase.Fish:
                        a.BlitRotated(JokbalTacoArt.FishSauce, Bowl.x + 4, Bowl.y - 40, 2.4f, -7, -4);
                        Stream(a, Bowl.x - 2, Bowl.y - 34, Bowl.y - 2, JokbalTacoArt.ChiliLimeC);
                        return;
                    case Phase.Sugar:
                        DongpoArt.Spoon(a, Bowl.x, Bowl.y - 16, Hex("#fbf6ec"), t, true);
                        return;
                    case Phase.Mince:
                        Knife(a, MinceAt.x + (chops % 3 - 1) * 8, MinceAt.y + 4 - (1 - t) * 6);
                        return;
                    default:
                        DongpoArt.Spoon(a, Bowl.x + Mathf.Cos(t * 6.3f) * 18, Bowl.y - 10 + Mathf.Sin(t * 6.3f) * 6, JokbalTacoArt.ChiliLimeC, 0);
                        return;
                }
            }

            if (wait > 0)
                return;
            Vector2 at = phase == Phase.Lime ? LimeAt - new Vector2(0, 10) : phase == Phase.Fish ? FishAt - new Vector2(0, 42) : phase == Phase.Sugar ? SugarAt - new Vector2(0, 12) :
                phase == Phase.Mince ? MinceAt - new Vector2(0, 18) : Bowl - new Vector2(0, 26);
            if (phase == Phase.Mince)
                Knife(a, MinceAt.x, MinceAt.y - 10);
            else
                Arrow(a, at.x, at.y);
        }
    }

    // ====================================================================== 6. 토르티야
    internal sealed class TortillaGame : TacoGame
    {
        private static readonly Vector2 Pan = new Vector2(146, 100), StackAt = new Vector2(282, 132);
        private int side;
        private float sec, act, flip, slide = 1;

        public TortillaGame(KitchenContext k, TacoState s) : base(k, s)
        {
            S.Toast = new float[4];
        }

        public override void Update(float dt, bool active)
        {
            idle += dt;
            act = Mathf.Max(0, act - dt);
            if (Done)
                return;
            if (flip > 0)
            {
                flip = Mathf.Min(1, flip + dt * 2.6f);
                if (flip >= 1)
                    flip = 0;
                return;
            }

            if (slide < 1)
            {
                slide = Mathf.Min(1, slide + dt * 2.2f);
                return;
            }

            if (!active)
                return;
            sec = Mathf.Min(45, sec + dt * 2);
            S.Toast[side] = sec;
            if (R < dt * 3)
                K.Parts.Emit(Pan.x + (R - .5f) * 80, Pan.y - 6, (R - .5f) * 10, -20, Hex("#ffffff", .5f), .6f, -10);
            if (sec >= 45)
                Submit();
            Commit();
        }

        public override void Down(Vector2 p) => Submit();

        public override void Submit()
        {
            if (Done || flip > 0 || slide < 1)
                return;
            idle = 0;
            act = .4f;
            S.Toast[side] = sec;
            K.Play(Sfx.Flip);
            side++;
            sec = 0;
            if (side >= 4)
            {
                End();
                return;
            }

            if (side % 2 == 1)
                flip = .01f;
            else
                slide = 0;
            Commit();
        }

        private void End()
        {
            int sum = 0;
            for (int i = 0; i < 4; i++)
                sum += Band(S.Toast[i], 15, 25, 10, 32, 70, 35);
            int score = sum / 4;
            float avg = (S.Toast[0] + S.Toast[1] + S.Toast[2] + S.Toast[3]) / 4;
            Grade(score, score >= 90 ? $"토르티야 2장을 앞뒤로 {avg:0}초씩 데웠어요" : avg < 20 ? "덜 데워 뻣뻣해요" : "너무 오래 데워 딱딱하고 탔어요");
        }

        public override (int, string) Timeout()
        {
            Commit();
            return (side * 15, "20초쯤에 뒤집고 꺼내요");
        }

        public override void Skip()
        {
            for (int i = 0; i < 4; i++)
                S.Toast[i] = 20;
        }

        public override string Measure() => $"토르티야 {Mathf.Min(2, side / 2 + 1)}/2 · {sec:0}초";

        public override void Gauges(List<Gauge> list) =>
            list.Add(Zone($"토르티야 {Mathf.Min(2, side / 2 + 1)}/2 · {(side % 2 == 0 ? "앞면" : "뒷면")}", sec, 45, 15, 25, sec > 30 ? "타요" : $"{sec:0}초", "20초"));

        public override Callout? Shout =>
            sec >= 15 && sec <= 25 ? new Callout(side % 2 == 0 ? "뒤집기!" : "꺼내기!", "#a8dcb0") : sec > 30 ? new Callout("타요!", "#ff9a7a") : (Callout?)null;

        public override void Art(PixelCanvas a)
        {
            PuddingArt.Burner(a, Pan.x, Pan.y + 4, 40, 22, true, K.Time);
            EggplantArt.Pan(a, Pan.x, Pan.y, 76, 42);
            // Finished tortillas stacking up on a plate at the side.
            EggplantArt.Plate(a, StackAt.x, StackAt.y, 32, 18);
            for (int i = 0; i < Mathf.Min(2, side / 2); i++)
                JokbalTacoArt.Tortilla(a, StackAt.x, StackAt.y - 2 - i * 3, 26, 14, S.ToastOf(i), 3 + i * 6);
            if (side >= 4)
                return;
            int tortilla = side / 2;
            // Face up: the raw top while the first side cooks, the toasted first side after the flip.
            float faceUp = side % 2 == 0 ? sec * .12f / 20 : S.Toast[side - 1] / 20f;
            float squash = flip > 0 ? Mathf.Abs(Mathf.Cos(flip * Mathf.PI)) : 1;
            float lift = flip > 0 ? Mathf.Sin(flip * Mathf.PI) * 18 : 0;
            float sx = slide < 1 ? Mathf.Lerp(-60, Pan.x, slide) : Pan.x;
            if (flip > 0 && flip < .5f)
                faceUp = sec * .12f / 20;
            JokbalTacoArt.Tortilla(a, sx, Pan.y - 2 - lift, 54, 30 * Mathf.Max(.15f, squash), faceUp, 3 + tortilla * 6);
            // Steam and a darkening rim show the underside toasting.
            if (side % 2 == 1 || sec > 10)
                JokbalTacoArt.Steam(a, sx, Pan.y - 14, 50, Mathf.Clamp01(sec / 25), K.Time);
        }

        public override void ArtTop(PixelCanvas a)
        {
            if (!Done && flip <= 0 && slide >= 1)
                a.Blit(KitchenArt.Turner, Pan.x + 44 + (act > 0 ? -10 : 0), Pan.y - 46);
        }
    }

    // ====================================================================== 7. 적채 채썰기
    internal sealed class CabbageGame : TacoGame
    {
        private const float L = 4, Ppcm = 22, X0 = 116, Cy = 98, Speed = .3f;
        private static readonly Vector2 Pile = new Vector2(82, 116), RocketAt = new Vector2(266, 66);
        private readonly List<float> cuts = new List<float>();
        private float knife, act;

        public CabbageGame(KitchenContext k, TacoState s) : base(k, s)
        {
            S.Cabbage = new List<float>();
        }

        private float Last => cuts.Count == 0 ? 0 : cuts[cuts.Count - 1];
        private float Piece => knife - Last;

        public override void Update(float dt, bool active)
        {
            idle += dt;
            act = Mathf.Max(0, act - dt);
            if (!active || Done)
                return;
            knife = Mathf.Min(Mathf.Min(L, Last + .8f), knife + dt * Speed);
        }

        public override void Down(Vector2 p) => Submit();

        public override void Submit()
        {
            if (Done || Piece < .1f)
                return;
            idle = 0;
            act = .25f;
            S.Cabbage.Add(Piece);
            cuts.Add(knife);
            K.Play(Sfx.Stamp);
            K.Shake = .04f;
            if (L - knife < .25f)
                End();
            Commit();
        }

        private void End()
        {
            int sum = 0;
            foreach (float p in S.Cabbage)
                sum += Band(p, .2f, .3f, .12f, .5f, 70, 35);
            int score = S.Cabbage.Count == 0 ? 0 : sum / S.Cabbage.Count;
            Grade(score, score >= 90 ? $"적채를 {S.Cabbage.Count}가닥으로 가늘게 채썰었어요" : "굵게 썬 곳이 있어요. 2~3mm로");
        }

        public override (int, string) Timeout()
        {
            if (S.Cabbage.Count == 0)
                S.Cabbage.AddRange(new[] { .8f, .8f, .8f });
            Commit();
            return (Mathf.Min(40, S.Cabbage.Count * 3), "칼이 2~3mm에 올 때 잘라요");
        }

        public override void Skip()
        {
            S.Cabbage = new List<float>();
            for (int i = 0; i < 16; i++)
                S.Cabbage.Add(.25f);
        }

        public override string Measure() => $"적채 {S.Cabbage.Count}가닥";

        public override void Gauges(List<Gauge> list) =>
            list.Add(Zone($"적채 {cuts.Count + 1}번째", Piece * 10, 8, 2, 3, $"{Piece * 10:0.#}mm", "2~3mm"));

        public override Callout? Shout => Piece >= .2f && Piece <= .3f ? new Callout("지금 자르기!", "#a8dcb0") : (Callout?)null;

        public override void Art(PixelCanvas a)
        {
            Board(a);
            JokbalTacoArt.ShredPile(a, Pile.x, Pile.y, S.Cabbage.Count);
            JokbalTacoArt.Cabbage(a, X0, X0 + L * Ppcm, Cy - 2, 28, Last * Ppcm);
            // 루꼴라 waiting in a bowl for the assembly.
            SteelBowl(a, RocketAt.x, RocketAt.y, 30, 12, 9, c =>
            {
                for (int i = 0; i < 14; i++)
                    JokbalTacoArt.Rocket(c, RocketAt.x - 20 + Hash(i, 5) * 34, RocketAt.y - 4 + Hash(7, i) * 7, 9, i);
            });
        }

        public override void ArtTop(PixelCanvas a)
        {
            if (!Done)
                Knife(a, X0 + knife * Ppcm, act > 0 ? Cy + 12 : Cy - 20);
        }
    }

    // ====================================================================== 8. 조립
    internal sealed class AssembleTacoGame : TacoGame
    {
        private enum Phase { Base, Jokbal, Pickle, Sauce }
        private static readonly Vector2[] At = { new Vector2(94, 110), new Vector2(214, 110) };
        private static readonly Vector2 VegAt = new Vector2(44, 56), PorkAt = new Vector2(150, 56), JarAt = new Vector2(292, 74), CupA = new Vector2(30, 160),
            CupB = new Vector2(290, 160);
        private Phase phase;
        private int taco, slices, lines;
        private float act, wait, place;

        public AssembleTacoGame(KitchenContext k, TacoState s) : base(k, s)
        {
            S.Tacos = new TacoLook[2];
            S.Tacos[1].Sauce = 1;
        }

        public override void Update(float dt, bool active)
        {
            idle += dt;
            act = Mathf.Max(0, act - dt);
            wait = Mathf.Max(0, wait - dt);
            if (place > 0)
            {
                place = Mathf.Min(1, place + dt * 2.8f);
                if (place >= 1)
                {
                    place = 0;
                    if (phase == Phase.Base)
                        S.Tacos[taco].Base = 1;
                    else
                        S.Tacos[taco].Pickle = 1;
                    phase++;
                    wait = .3f;
                    Commit();
                }

                return;
            }

            if (!active || Done || wait > 0)
                return;
            if (phase == Phase.Jokbal && Settled(slices, 1.9f))
            {
                phase = Phase.Pickle;
                wait = .3f;
            }
            else if (phase == Phase.Sauce && Settled(lines, 1.9f))
            {
                if (taco == 1)
                    End();
                else
                {
                    taco = 1;
                    phase = Phase.Base;
                    slices = lines = 0;
                    wait = .5f;
                }
            }
        }

        public override void Down(Vector2 p) => Submit();

        public override void Submit()
        {
            if (Done || wait > 0 || place > 0)
                return;
            idle = 0;
            act = .4f;
            switch (phase)
            {
                case Phase.Base:
                case Phase.Pickle:
                    place = .01f;
                    K.Play(Sfx.Plop);
                    break;
                case Phase.Jokbal:
                    if (slices >= 5)
                        return;
                    slices++;
                    S.Tacos[taco].Jokbal = slices;
                    K.Play(Sfx.Plop);
                    break;
                default:
                    if (lines >= 6)
                        return;
                    lines++;
                    S.Tacos[taco].SauceLines = lines / 3f;
                    K.Play(taco == 0 ? Sfx.Pour : Sfx.Drip);
                    break;
            }

            Commit();
        }

        private void End()
        {
            int sum = 0;
            for (int i = 0; i < 2; i++)
            {
                TacoLook l = S.Tacos[i];
                sum += Band(l.Jokbal, 1.9f, 3.1f, .9f, 4.1f, 70, 40) + Band(l.SauceLines * 3, 1.9f, 3.1f, .9f, 4.1f, 70, 40);
            }

            int score = sum / 4;
            Grade(score, score >= 90 ? "적채 · 루꼴라 위에 족발과 피클, 소스 두 가지로 타코 2개를 완성했어요"
                : "족발이나 소스 양이 맞지 않아요. 2~3점, 2~3줄");
        }

        public override (int, string) Timeout()
        {
            Commit();
            return (taco * 40 + (int)phase * 8, "적채 · 루꼴라 → 족발 → 피클 → 소스 순서로");
        }

        public override void Skip()
        {
            for (int i = 0; i < 2; i++)
                S.Tacos[i] = new TacoLook { Toast = 1, Base = 1, Jokbal = 3, Pickle = 1, Sauce = i, SauceLines = 1 };
        }

        public override string Measure() => $"타코 {taco + 1}/2 · 족발 {slices}점 · 소스 {lines}줄";

        public override void Gauges(List<Gauge> list)
        {
            string head = $"타코 {taco + 1}/2 · ";
            switch (phase)
            {
                case Phase.Base:
                    list.Add(Plain(head + "적채 · 루꼴라 깔기", place, "깔기"));
                    break;
                case Phase.Jokbal:
                    list.Add(Zone(head + "족발 올리기", slices, 5, 1.9f, 3.1f, $"{slices}점", "2~3점"));
                    break;
                case Phase.Pickle:
                    list.Add(Plain(head + "적양파 피클", place, "올리기"));
                    break;
                default:
                    list.Add(Zone(head + (taco == 0 ? "유자 라임 마요" : "고추 라임 소스"), lines, 6, 1.9f, 3.1f, $"{lines}줄", "2~3줄"));
                    break;
            }
        }

        public override void Art(PixelCanvas a)
        {
            for (int i = 0; i < 2; i++)
            {
                TacoLook l = S.Tacos[i];
                l.Toast = S.ToastOf(i);
                JokbalTacoArt.Taco(a, At[i].x, At[i].y, 50, 30, l, i == 0 ? 3 : 9);
            }

            // The fillings lined up at the back.
            SteelBowl(a, VegAt.x, VegAt.y, 28, 11, 8, c =>
            {
                for (int i = 0; i < 18; i++)
                    JokbalTacoArt.Shred(c, VegAt.x - 18 + Hash(i, 3) * 30, VegAt.y - 3 + Hash(5, i) * 6, i);
                for (int i = 0; i < 5; i++)
                    JokbalTacoArt.Rocket(c, VegAt.x - 16 + Hash(i, 9) * 26, VegAt.y - 4 + Hash(11, i) * 5, 8, i);
            });
            JokbalTacoArt.JokbalPlate(a, PorkAt.x, PorkAt.y, Mathf.Max(0, 6 - S.Tacos[0].Jokbal - S.Tacos[1].Jokbal));
            JokbalTacoArt.Jar(a, JarAt.x, JarAt.y, 30, 40, 10, .85f, Mix(JokbalTacoArt.Brine, JokbalTacoArt.PinkBrine, S.Pink), 1, false);
            JokbalTacoArt.SauceCup(a, CupA.x, CupA.y, 0, 1);
            JokbalTacoArt.SauceCup(a, CupB.x, CupB.y, 1, 1);
            if (place > 0)
            {
                Vector2 from = phase == Phase.Base ? VegAt : JarAt + new Vector2(0, -20);
                Vector2 to = At[taco] + new Vector2(0, -4);
                Vector2 p = Vector2.Lerp(from, to, place) + new Vector2(0, -Mathf.Sin(place * Mathf.PI) * 20);
                for (int i = 0; i < 8; i++)
                    if (phase == Phase.Base)
                        JokbalTacoArt.Shred(a, p.x + (Hash(i, 13) - .5f) * 14, p.y + (Hash(15, i) - .5f) * 6, i);
                    else
                        JokbalTacoArt.OnionArc(a, p.x + (Hash(i, 13) - .5f) * 14, p.y + (Hash(15, i) - .5f) * 6, 3.5f, i, 1);
            }
        }

        public override void ArtTop(PixelCanvas a)
        {
            if (Done || wait > 0 || place > 0)
                return;
            float t = act > 0 ? 1 - act / .4f : 0;
            Vector2 target = At[taco];
            switch (phase)
            {
                case Phase.Base:
                    Arrow(a, VegAt.x, VegAt.y - 14);
                    break;
                case Phase.Jokbal:
                    if (act > 0)
                    {
                        Vector2 p = Vector2.Lerp(PorkAt, target + new Vector2(-20 + slices * 15, -2), t) + new Vector2(0, -Mathf.Sin(t * Mathf.PI) * 18);
                        YukhoeArt.Chopsticks(a, p.x - 2, p.y, 0);
                    }
                    else
                        Arrow(a, PorkAt.x, PorkAt.y - 16);
                    break;
                case Phase.Pickle:
                    Arrow(a, JarAt.x, JarAt.y - 46);
                    break;
                default:
                    if (act > 0)
                    {
                        if (taco == 0)
                            a.BlitRotated(SpamMayoArt.MayoBottle, Mathf.Round(target.x - 30 + t * 60), target.y - 14, Mathf.PI, -9, -44);
                        else
                            DongpoArt.Spoon(a, target.x - 20 + t * 40, target.y - 14, JokbalTacoArt.ChiliLimeC, t);
                    }
                    else
                        Arrow(a, taco == 0 ? CupA.x : CupB.x, CupA.y - 14);
                    break;
            }
        }
    }
}
