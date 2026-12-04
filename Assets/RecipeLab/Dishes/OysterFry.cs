using System;
using UnityEngine;
using static FantasyClinaryArk.Px;

namespace FantasyClinaryArk
{
    /// <summary>
    /// C22 23화 · 굴튀김(카키후라이) (심야식당 재현 레시피). Source: 생굴 200g을 흐르는 물에 가볍게 씻고 키친타월로 물기를 충분히 제거;
    /// 소금 · 후추를 가볍게, 밀가루 → 달걀 → 빵가루; 170~175℃에서 3~5분 노릇하게 튀겨 속까지 익었는지 확인; 양배추채 80g, 레몬 1/2개와
    /// 담고 타르타르소스 2큰술(선택). Decided here (원문에 없어 정한 값): 굴 10개를 5개씩 2번에 나눠 입히고 튀기기, 헹구기 2~3번,
    /// 물기 3~5번 두드리기, 소금 1꼬집, 후추 1~2번, 누르기 2~4번, 중불, 하나 갈라 익었는지 보기, 레몬 1/2개 = 웨지 1개, 타르타르 0~2큰술.
    /// </summary>
    internal sealed class OkState
    {
        public float Rinse = 2, Pat = 4, Salt = 1, Pepper = 1;
        public readonly FrBatch B = new FrBatch();
        public float In = 2, FryMin = 4, Lifted = 1;
        public float Cut = 1, Cabbage = 1, Placed = 1, Lemon = 1, Tartar = 2;
        public Action Changed;

        public OkState() => B.Fill(2);

        /// <summary>The crust: 노릇 at 4 minutes in 172℃ oil.</summary>
        public float Brown => FryMin / 4f * Mathf.Clamp(B.Temp / 172f, .6f, 1.3f);

        /// <summary>Cooked right through (the source insists 굴은 속까지 완전히 익힌다).</summary>
        public bool Cooked => FryMin >= 3;

        public void Reset()
        {
            Rinse = Pat = Salt = Pepper = In = FryMin = Lifted = Cut = Cabbage = Placed = Lemon = Tartar = 0;
            B.Reset();
            Changed?.Invoke();
        }

        public string Summary() => $"기름 {B.Temp:0}℃ · 튀김 {RmState.Mmss(FryMin)} · " + (Tartar >= 1 ? "레몬 · 타르타르" : "레몬");
    }

    internal static class OysterFry
    {
        public static readonly Color32 RawC = Hex("#dcd4c4"), InsideDone = Hex("#ece4cc"), InsideRaw = Hex("#c8c0b0");

        /// <summary>Where oyster <c>j</c> of a batch of five sits, relative to the batch centre.</summary>
        public static Vector2 Spot(int j, float k) => new Vector2(((j % 3) - 1) * 15 * k + (j / 3) * 7 * k, (j / 3) * 9 * k - 4 * k);

        public static void One(PixelCanvas a, float x, float y, int stage, float brown, int seed, float k) =>
            FrArt.Coated(a, x, y, 8 * k, 6 * k, 2, RawC, stage, brown, seed, (Hash(seed, 3) - .5f) * .8f);

        /// <summary>A batch of five oysters at one coat stage (what the breading line moves as one piece).</summary>
        public static void Batch(PixelCanvas a, float x, float y, int stage, float brown, int i, float k)
        {
            for (int j = 0; j < 5; j++)
            {
                Vector2 p = Spot(j, k);
                One(a, x + p.x, y + p.y, stage, brown, i * 5 + j + 1, k);
            }
        }

        public static PotatoKitchen.CustomCourse Course(Recipe recipe)
        {
            var s = new OkState();
            var course = new PotatoKitchen.CustomCourse
            {
                Dish = "굴튀김",
                Stage = recipe.Id,
                FinishLabel = "완성된 굴튀김 보기",
                GoodLine = "바삭한 튀김옷을 깨물면 뜨거운 굴즙이 확! 레몬 한 방울에 타르타르까지… 바다가 입안에 있어!",
                BadLine = "음… 굴 속이 덜 익었거나 튀김옷이 탔어. 170도에서 3~5분, 속까지 충분히 익혀 줘!",
            };
            s.Changed = () => course.Measure = s.Summary();
            course.Reset = s.Reset;
            course.DrawResult = (art, k) =>
            {
                OkGame.Served(art, s, 150, 106);
                k.Parts.Draw(art);
            };
            course.Steps = new[]
            {
                new PotatoKitchen.StepDef
                {
                    Name = "굴 헹구고 물기 닦아 밑간", Time = 40, Demo = PotatoKitchen.Demo.Tap,
                    Make = k => new OkPrepGame(k, s),
                    Desc = "생굴 200g(10개)을 체에 담아 흐르는 물에 2~3번 가볍게 헹구고, 키친타월로 3~5번 꾹꾹 눌러 물기를 충분히 없앤 뒤 소금 1꼬집, 후추 1~2번.",
                    Hint = "헹구기 2~3 → 물기 3~5 → 소금 1 → 후추 1~2", Clue = "1 · 가볍게 씻고 물기를 충분히 / 2 · 소금 · 후추를 가볍게"
                },
                new PotatoKitchen.StepDef
                {
                    Name = "밀가루 · 달걀 · 빵가루 입히기", Time = 40, Demo = PotatoKitchen.Demo.Tap,
                    Make = k => new FrBreadGame(k, s.B, 2, "굴 10개(5개씩 2번)", "번", Batch, () => OkGame.Before(s, 2), () => s.Changed?.Invoke()),
                    Desc = "굴을 5개씩 2번에 나눠 밀가루 3큰술 → 풀어 둔 달걀 → 빵가루 70g 순서로 묻히고, 2~4번 꾹 눌러 붙여요.",
                    Hint = "밀가루 2 → 달걀 2 → 빵가루 2 → 누르기 2~4", Clue = "2 · 밀가루 → 풀어 놓은 달걀 → 빵가루"
                },
                new PotatoKitchen.StepDef
                {
                    Name = "기름 170~175℃로 데우기", Time = 35, Stove = true, Demo = PotatoKitchen.Demo.Tap,
                    Make = k => new FrHeatGame(k, s.B, () => OkGame.Before(s, 3), () => s.Changed?.Invoke(), a =>
                    {
                        FrArt.Tray(a, 268, 150, 64, 30, 2, 0);
                        Batch(a, 262, 146, 3, 0, 0, .85f);
                        Batch(a, 276, 154, 3, 0, 1, .85f);
                    }),
                    Desc = "중불을 켜고, 기름 온도계 바늘이 초록 칸(170~175℃)에 들어올 때 눌러요. 너무 뜨거우면 겉만 타요.",
                    Hint = "중불 → 170~175℃에 누르기", Clue = "3 · 170~175℃에서, 과도한 고온은 피한다"
                },
                new PotatoKitchen.StepDef
                {
                    Name = "3~5분 속까지 튀기기", Time = 40, Stove = true, Demo = PotatoKitchen.Demo.Tap,
                    Make = k => new OkFryGame(k, s),
                    Desc = "굴을 5개씩 2번 기름에 넣고, 3~5분은 참고로 삼고 속까지 충분히 익혀 건져요. 실제 조리는 굴 중심 85℃에서 1분 이상을 확인하며, 크면 더 익혀요.",
                    Hint = "넣기 2 → 3~5분에 누르기 → 건지기", Clue = "3 · 3~5분 이상 노릇하게, 속까지 완전히"
                },
                new PotatoKitchen.StepDef
                {
                    Name = "익었나 갈라 보고 담기", Time = 45, Demo = PotatoKitchen.Demo.Tap,
                    Make = k => new OkServeGame(k, s),
                    Desc = "중심 가열을 확인하고 하나를 갈라 상태를 본 뒤, 접시에 양배추채 80g · 굴튀김 · 레몬 웨지를 담아요. 타르타르소스는 원하면 2큰술까지.",
                    Hint = "갈라 보기 1 → 양배추 1 → 굴 1 → 레몬 1 → 타르타르 0~2", Clue = "3 · 속까지 익었는지 확인 / 4 · 양배추채 · 레몬 · 타르타르"
                }
            };
            course.Measure = s.Summary();
            return course;
        }
    }

    internal abstract class OkGame : PhaseGame
    {
        protected readonly OkState S;
        protected static readonly Vector2 PotC = FrHeatGame.PotC, ClockAt = new Vector2(36, 82), KnobAt = FrHeatGame.KnobAt;

        protected OkGame(KitchenContext k, OkState s) : base(k) => S = s;
        protected override void Commit() => S.Changed?.Invoke();

        public static void Before(OkState s, int step)
        {
            if (step > 1 && s.Pepper <= 0)
            {
                s.Rinse = 2;
                s.Pat = 4;
                s.Salt = s.Pepper = 1;
            }

            if (step > 2 && s.B.Press <= 0)
                s.B.Fill(2);
            if (step > 3 && s.B.Heat <= 0)
            {
                s.B.Fire = 1;
                s.B.Heat = 6;
            }

            if (step > 4 && s.Lifted <= 0)
            {
                s.In = 2;
                s.FryMin = 4;
                s.Lifted = 1;
            }
        }

        /// <summary>Where fried oyster <c>j</c> of ten lies in a heap.</summary>
        protected static Vector2 HeapAt(int j, float cx, float cy, float k) =>
            new Vector2(cx + ((j % 4) - 1.5f) * 15 * k + (j / 4 % 2) * 7 * k, cy + (j / 4) * 8 * k - 8 * k);

        /// <summary>An oyster cut open: the crust round the creamy cooked flesh with its dark frill (grey and wet if underdone).</summary>
        public static void Opened(PixelCanvas a, OkState s, float cx, float cy)
        {
            Color32 inner = s.Cooked ? OysterFry.InsideDone : OysterFry.InsideRaw;
            FrArt.CutFace(a, cx - 6, cy, 6, 5, inner, s.Brown, 3);
            FrArt.CutFace(a, cx + 7, cy + 1, 6, 5, inner, s.Brown, 4);
            for (int i = 0; i < 2; i++)
            {
                float x = cx - 6 + i * 13, y = cy + i;
                for (float t = -3; t <= 3; t += .5f)
                    a.Blend(Mathf.RoundToInt(x + t), Mathf.RoundToInt(y + Mathf.Sin(t * 1.6f) * .8f + 1.5f), Hex("#4a4a40"), .7f);
                if (s.Cooked)
                    JokbalTacoArt.Steam(a, x - 4, y - 14, 8, .4f, 0);
            }
        }

        /// <summary>The plate: cabbage at the back, the fried oysters heaped in front, the lemon wedge and the tartar.</summary>
        public static void Served(PixelCanvas a, OkState s, float cx, float cy)
        {
            EggplantArt.Plate(a, cx, cy, 64, 24);
            if (s.Cabbage > 0)
                FrArt.Cabbage(a, cx + 20, cy - 6, 28, 9, 64, 3);
            if (s.Placed > 0)
            {
                int n = s.Cut > 0 ? 9 : 10;
                for (int j = n - 1; j >= 0; j--)
                {
                    Vector2 p = HeapAt(j, cx - 14, cy + 4, 1);
                    OysterFry.One(a, p.x, p.y, 3, s.Brown, j + 1, 1.05f);
                }

                if (s.Cut > 0)
                    Opened(a, s, cx + 18, cy + 12);
            }

            if (s.Lemon > 0)
                FrArt.Lemon(a, cx + 44, cy + 8);
            if (s.Tartar > 0)
                FrArt.Dip(a, cx + 82, cy + 10, 2, Mathf.Min(1, s.Tartar / 2f));
        }
    }

    // ====================================================================== 1. 씻고 닦고 밑간
    internal sealed class OkPrepGame : OkGame
    {
        private static readonly Vector2 ColanderAt = new Vector2(78, 112), TowelAt = new Vector2(190, 118), SaltAt = new Vector2(266, 152), PepperAt = new Vector2(294, 152);

        public OkPrepGame(KitchenContext k, OkState s) : base(k, s)
        {
            S.Reset();
            Add(new Phase
            {
                Key = "rinse", Label = "흐르는 물에 헹구기", Max = 6, Lo = 2, Hi = 3, Zone = "2~3번", Sound = Sfx.Pour, Act = .5f,
                Set = v => S.Rinse = v, Text = v => $"{v:0}번 · " + (v < 2 ? "부스러기가 남았어요" : v <= 3 ? "깨끗해요" : "굴 맛이 씻겨 나가요"),
                Note = v => v < 2 ? "덜 헹궈 껍질 부스러기가 씹혀요" : "너무 씻어 굴의 맛이 빠졌어요"
            });
            Add(new Phase
            {
                Key = "pat", Label = "키친타월로 물기 빼기", Max = 8, Lo = 3, Hi = 5, Zone = "3~5번", Sound = Sfx.Tap, Act = .35f,
                Set = v => S.Pat = v, Text = v => $"{v:0}번 · " + (v < 3 ? "물기가 남았어요" : v <= 5 ? "보송해요" : "굴이 터지려 해요"),
                Note = v => v < 3 ? "물기가 남아 기름이 튀고 튀김옷이 들떠요" : "너무 눌러 굴이 터졌어요"
            });
            Add(new Phase
            {
                Key = "salt", Label = "소금 (꼬집)", Max = 4, Lo = 1, Hi = 1, Zone = "가볍게 1꼬집", Sound = Sfx.Salt, Act = .4f,
                Set = v => S.Salt = v, Text = v => $"{v:0}꼬집", Note = v => v < 1 ? "간을 안 해 밍밍해요" : "굴은 원래 짭짤해서 짜졌어요"
            });
            Add(new Phase
            {
                Key = "pepper", Label = "후추 (번)", Max = 5, Lo = 1, Hi = 2, Zone = "1~2번", Sound = Sfx.Salt, Act = .35f,
                Set = v => S.Pepper = v, Text = v => $"{v:0}번", Note = v => v < 1 ? "후추를 빠뜨렸어요" : "후추가 많아 굴 향을 덮어요"
            });
        }

        protected override string Hint => "헹구기 2~3 → 물기 3~5 → 소금 1 → 후추 1~2";
        protected override string GoodNote() => $"굴을 {S.Rinse:0}번 헹궈 물기를 빼고 소금 · 후추를 가볍게 뿌렸어요";

        public override void Skip()
        {
            S.Rinse = 2;
            S.Pat = 4;
            S.Salt = S.Pepper = 1;
        }

        private static Vector2 OnTowel(int j) => TowelAt + new Vector2(((j % 5) - 2) * 15, (j / 5) * 14 - 7);

        public override void Art(PixelCanvas a)
        {
            bool onTowel = Past("rinse");
            float wet = 1 - Mathf.Clamp01(S.Pat / 4f);
            FrArt.Towel(a, TowelAt.x, TowelAt.y, 84, 38, onTowel ? Mathf.Clamp01(S.Pat / 3f) * .9f : 0);
            MashArt.Colander(a, ColanderAt.x, ColanderAt.y, 34, 12, 16, c =>
            {
                if (onTowel)
                    return;
                for (int j = 9; j >= 0; j--)
                {
                    float x = ColanderAt.x + ((j % 4) - 1.5f) * 12 + (j / 4) * 4, y = ColanderAt.y + 2 + (j / 4) * 4 - 4;
                    OysterFry.One(c, x, y, 0, 0, j + 1, .9f);
                    Sheen(c, x, y, 1);
                }

                if (Is("rinse") && Acting)
                    for (int i = 0; i < 8; i++)
                        c.FillRect(Mathf.Round(ColanderAt.x - 20 + Hash(i, 4) * 40), Mathf.Round(ColanderAt.y - 2 + Hash(4, i) * 8), 1, 1, Hex("#ffffff"));
            });
            if (onTowel)
                for (int j = 0; j < 10; j++)
                {
                    Vector2 p = OnTowel(j);
                    OysterFry.One(a, p.x, p.y, 0, 0, j + 1, 1);
                    Sheen(a, p.x, p.y, wet);
                    for (int d = 0; d < S.Salt * 2; d++)
                        a.FillRect(Mathf.Round(p.x - 4 + Hash(j, d + 3) * 8), Mathf.Round(p.y - 3 + Hash(d + 3, j) * 5), 1, 1, Hex("#ffffff"));
                    for (int d = 0; d < S.Pepper * 2; d++)
                        a.FillRect(Mathf.Round(p.x - 4 + Hash(j + 9, d) * 8), Mathf.Round(p.y - 3 + Hash(d, j + 9) * 5), 1, 1, Hex("#2e2622"));
                }

            if (!(Is("salt") && Acting))
                a.Blit(PulledPorkArt.Jar(Hex("#f4f4f0"), Hex("#c8c8c8")), SaltAt.x - 7, SaltAt.y - 10);
            if (!(Is("pepper") && Acting))
                a.Blit(PulledPorkArt.Jar(Hex("#2e2622"), Hex("#2a2a2a")), PepperAt.x - 7, PepperAt.y - 10);
        }

        /// <summary>Wet highlights on a raw oyster, fading as it is patted dry.</summary>
        private static void Sheen(PixelCanvas a, float x, float y, float wet)
        {
            if (wet <= .05f)
                return;
            a.FillRect(Mathf.Round(x - 3), Mathf.Round(y - 3), 3, 1, Hex("#ffffff"), .8f * wet);
            a.FillRect(Mathf.Round(x + 2), Mathf.Round(y + 1), 1, 1, Hex("#ffffff"), .7f * wet);
        }

        public override void ArtTop(PixelCanvas a)
        {
            if (Is("rinse") && Acting)
            {
                // A stream of tap water from above, splashing.
                for (float y = 60; y < ColanderAt.y - 4; y++)
                    a.FillRect(ColanderAt.x - 2 + Mathf.Sin(y * .5f + K.Time * 20) * .6f, y, 3, 1, Hex("#b8dcec"), .75f);
                for (int i = 0; i < 6; i++)
                    a.FillRect(Mathf.Round(ColanderAt.x - 12 + Hash(i, (int)(K.Time * 10)) * 24), Mathf.Round(ColanderAt.y - 8 - Hash((int)(K.Time * 10), i) * 6), 1, 1, Hex("#dcf0f8"));
                a.Blit(HandDown, Mathf.Round(ColanderAt.x + 10 + Mathf.Sin(T * Mathf.PI * 2) * 4), Mathf.Round(ColanderAt.y - 24));
            }

            if (Is("pat") && Acting)
            {
                int j = Mathf.FloorToInt(S.Pat) % 5;
                float x = TowelAt.x + (j - 2) * 15;
                FrArt.Towel(a, x, TowelAt.y, 30, 34, .5f);
                a.Blit(HandDown, Mathf.Round(x - 8), Mathf.Round(TowelAt.y - 26 + Mathf.Sin(T * Mathf.PI) * 5));
            }

            if ((Is("salt") || Is("pepper")) && Acting)
            {
                bool salt = Is("salt");
                a.BlitRotated(PulledPorkArt.Jar(salt ? Hex("#f4f4f0") : Hex("#2e2622"), salt ? Hex("#c8c8c8") : Hex("#2a2a2a")), TowelAt.x + 4, 72 + Mathf.Sin(T * Mathf.PI * 2) * 3, 2.6f, -7, -10);
            }

            if (Done || Acting)
                return;
            if (Is("rinse") && S.Rinse < 1)
                Arrow(a, ColanderAt.x, ColanderAt.y - 22);
            else if (Is("pat") && S.Pat < 1)
                Arrow(a, TowelAt.x, TowelAt.y - 26);
            else if (Is("salt") && S.Salt < 1)
                Arrow(a, SaltAt.x, SaltAt.y - 16);
            else if (Is("pepper") && S.Pepper < 1)
                Arrow(a, PepperAt.x, PepperAt.y - 16);
        }
    }

    // ====================================================================== 4. 튀기기
    internal sealed class OkFryGame : OkGame
    {
        private static readonly Vector2 TrayAt = new Vector2(268, 150);

        public OkFryGame(KitchenContext k, OkState s) : base(k, s)
        {
            Before(S, 4);
            S.In = S.FryMin = S.Lifted = 0;
            Add(new Phase
            {
                Key = "in", Label = "5개씩 넣기", Max = 4, Lo = 2, Hi = 2, Zone = "2번", Sound = Sfx.Sizzle, Act = .5f,
                Set = v => S.In = v, Text = v => $"{Mathf.Min(10, v * 5):0} / 10개", Note = v => v < 2 ? "절반만 튀겼어요" : "한 번에 너무 많이 넣어 기름 온도가 떨어졌어요"
            });
            Add(new Phase
            {
                Key = "fry", Label = "튀기기", Kind = PhaseKind.Timed, Max = 8, Lo = 3, Hi = 5, Rate = .55f, Zone = "3~5분", Sound = Sfx.Tick,
                Weight = 2, Shout = "노릇해요!", Set = v => S.FryMin = v,
                Text = v => RmState.Mmss(v) + " · " + (v < 1.5f ? "하얀 빵가루예요" : v < 3 ? "겉만 색이 나요" : v <= 5 ? "속까지 익었어요" : "갈색으로 타요"),
                Note = v => v < 3 ? "덜 튀겨 굴 속이 차갑고 덜 익었어요" : "너무 오래 튀겨 굴이 쪼그라들고 탔어요"
            });
            Add(new Phase
            {
                Key = "lift", Label = "망에 건지기", Kind = PhaseKind.Anim, Dur = 1.2f, Graded = false,
                Set = v => S.Lifted = v, Text = v => v < 1 ? "건지는 중" : "건졌어요"
            });
        }

        protected override string Hint => "넣기 2 → 3~5분에 누르기 → 건지기";
        protected override string GoodNote() => $"{S.B.Temp:0}℃ 기름에 {RmState.Mmss(S.FryMin)} 속까지 튀겼어요";

        public override void Skip()
        {
            S.In = 2;
            S.FryMin = 4;
            S.Lifted = 1;
        }

        private static Vector2 InPot(int j, float ly) => new Vector2(PotC.x - 36 + (j % 5) * 18 + (j / 5) * 6, ly - 5 + (j / 5) * 10);

        private float ShownTemp => S.B.Temp - 7 * Mathf.Min(2, S.In) + Mathf.Min(7 * Mathf.Min(2, S.In), S.FryMin * 9);

        public override void Art(PixelCanvas a)
        {
            bool lifting = Reached("lift");
            FrArt.Pot(a, PotC.x, PotC.y, FrHeatGame.Rx, FrHeatGame.Ry, FrHeatGame.Depth, ShownTemp, true, K.Time, (c, ly, lr, lry) =>
            {
                if (lifting)
                    return;
                for (int j = 0; j < Mathf.Min(10, Mathf.FloorToInt(S.In) * 5); j++)
                {
                    Vector2 p = InPot(j, ly);
                    c.Ellipse(p.x + 1, p.y + 2, 9, 4, Rgba(110, 50, 0, .3f));
                    OysterFry.One(c, p.x, p.y, 3, S.Brown, j + 1, 1);
                    EggplantArt.Fizz(c, p.x, p.y, 9, 6, 1.2f - Mathf.Clamp01(S.FryMin / 5f) * .5f, K.Time, j + 2);
                }
            });
            KimchiJeonArt.Knob(a, KnobAt.x, KnobAt.y, 2);
            if (Reached("fry"))
                TacoGame.Clock(a, ClockAt.x, ClockAt.y, S.FryMin);
            if (!lifting)
            {
                FrArt.Tray(a, TrayAt.x, TrayAt.y, 64, 30, 2, 0);
                for (int i = Mathf.FloorToInt(S.In) + (Is("in") && Acting ? 1 : 0); i < 2; i++)
                    OysterFry.Batch(a, TrayAt.x - 6 + i * 12, TrayAt.y - 4 + i * 8, 3, 0, i, .85f);
            }
            else
            {
                ToastCookieArt.Rack(a, TrayAt.x, TrayAt.y, 70, 26);
                if (S.Lifted >= 1 || !Is("lift"))
                    for (int j = 9; j >= 0; j--)
                    {
                        Vector2 p = HeapAt(j, TrayAt.x, TrayAt.y, .85f);
                        OysterFry.One(a, p.x, p.y, 3, S.Brown, j + 1, .9f);
                    }
            }
        }

        public override void ArtTop(PixelCanvas a)
        {
            FrArt.Surface(PotC.x, PotC.y, FrHeatGame.Rx, FrHeatGame.Ry, FrHeatGame.Depth, .72f, out float ly, out _, out _);
            if (Is("in") && Acting)
            {
                int i = Mathf.FloorToInt(S.In);
                float t = T;
                Vector2 from = new Vector2(TrayAt.x - 6 + i * 12, TrayAt.y - 4 + i * 8), to = InPot(i * 5 + 2, ly);
                float x = Mathf.Lerp(from.x, to.x, t), y = Mathf.Lerp(from.y, to.y, t) - Mathf.Sin(t * Mathf.PI) * 24;
                OysterFry.Batch(a, x, y, 3, 0, i, .9f);
                a.Blit(HandDown, Mathf.Round(x - 8), Mathf.Round(y - 26));
            }

            if (Is("lift") && !Done)
            {
                float t = Mathf.Clamp01(V("lift"));
                for (int j = 9; j >= 0; j--)
                {
                    Vector2 from = InPot(j, ly), to = HeapAt(j, TrayAt.x, TrayAt.y, .85f);
                    float x = Mathf.Lerp(from.x, to.x, t), y = Mathf.Lerp(from.y, to.y, t) - Mathf.Sin(t * Mathf.PI) * 26;
                    OysterFry.One(a, x, y, 3, S.Brown, j + 1, .95f);
                }
            }

            if (Done || Acting)
                return;
            if (Is("in") && S.In < 2)
                Arrow(a, TrayAt.x, TrayAt.y - 20);
        }
    }

    // ====================================================================== 5. 확인하고 담기
    internal sealed class OkServeGame : OkGame
    {
        private static readonly Vector2 PlateAt = new Vector2(126, 108), RackAt = new Vector2(268, 92), CutAt = new Vector2(250, 92), CabbageAt = new Vector2(232, 152),
            LemonAt = new Vector2(276, 152), TartarAt = new Vector2(220, 118), JarAt = new Vector2(298, 146);

        public OkServeGame(KitchenContext k, OkState s) : base(k, s)
        {
            Before(S, 5);
            S.Cut = S.Cabbage = S.Placed = S.Lemon = S.Tartar = 0;
            Add(new Phase
            {
                Key = "cut", Label = "하나 갈라 속 보기", Max = 3, Lo = 1, Hi = 1, Zone = "1개", Sound = Sfx.Tap, Act = .55f,
                Set = v => S.Cut = v, Text = v => v >= 1 ? (S.Cooked ? "속까지 뽀얗게 익었어요" : "속이 아직 회색이에요") : "아직",
                Note = v => v < 1 ? "익었는지 확인하지 않았어요" : "여러 개를 갈라 굴즙이 다 빠졌어요"
            });
            One("cabbage", "양배추채 깔기", v => S.Cabbage = v, "80g", Sfx.Plop, "양배추를 깔지 않았어요");
            One("place", "굴튀김 담기", v => S.Placed = v, "1번", Sfx.Plop, "굴튀김을 담지 않았어요");
            One("lemon", "레몬 1/2개 곁들이기", v => S.Lemon = v, "웨지 1개", Sfx.Plop, "레몬을 빠뜨렸어요");
            Add(new Phase
            {
                Key = "tartar", Label = "타르타르소스 (선택, 큰술)", Max = 5, Lo = 0, Hi = 2, Zone = "0~2큰술", Sound = Sfx.Plop, Act = .5f,
                Set = v => S.Tartar = v, Text = v => v < 1 ? "레몬만으로 담백하게" : $"{v:0}큰술", Note = v => "타르타르가 많아 튀김옷이 눅눅해요"
            });
        }

        private void One(string key, string label, Action<float> set, string zone, Sfx sound, string under) =>
            Add(new Phase
            {
                Key = key, Label = label, Max = 3, Lo = 1, Hi = 1, Zone = zone, Sound = sound, Act = .55f,
                Set = set, Text = v => v >= 1 ? "담았어요" : "아직", Note = v => v < 1 ? under : "두 번 담아 넘쳐요"
            });

        protected override string Hint => "갈라 보기 1 → 양배추 1 → 굴 1 → 레몬 1 → 타르타르 0~2";
        protected override string GoodNote() => S.Cooked ? "속까지 익은 걸 확인하고 양배추 · 레몬과 담았어요" : "담았지만 굴 속이 덜 익었어요";

        public override void Skip() => S.Cut = S.Cabbage = S.Placed = S.Lemon = 1;

        public override void Art(PixelCanvas a)
        {
            EggplantArt.Plate(a, PlateAt.x, PlateAt.y, 64, 24);
            if (S.Cabbage > 0)
                FrArt.Cabbage(a, PlateAt.x + 20, PlateAt.y - 6, 28, 9, 64, 3);
            if (S.Placed > 0)
            {
                for (int j = 8; j >= 0; j--)
                {
                    Vector2 p = HeapAt(j, PlateAt.x - 14, PlateAt.y + 4, 1);
                    OysterFry.One(a, p.x, p.y, 3, S.Brown, j + 1, 1.05f);
                }

                Opened(a, S, PlateAt.x + 18, PlateAt.y + 12);
            }

            if (S.Lemon > 0)
                FrArt.Lemon(a, PlateAt.x + 44, PlateAt.y + 8);
            FrArt.Dip(a, TartarAt.x, TartarAt.y, 2, Mathf.Min(1, S.Tartar / 2f));
            ToastCookieArt.Rack(a, RackAt.x, RackAt.y, 66, 26);
            if (S.Placed <= 0 && !(Is("place") && Acting))
            {
                for (int j = 9; j >= 1; j--)
                {
                    Vector2 p = HeapAt(j, RackAt.x + 6, RackAt.y + 2, .8f);
                    OysterFry.One(a, p.x, p.y, 3, S.Brown, j + 1, .85f);
                }

                if (S.Cut > 0)
                    Opened(a, S, CutAt.x, CutAt.y + 4);
                else
                    OysterFry.One(a, CutAt.x, CutAt.y + 4, 3, S.Brown, 1, 1.1f);
            }

            SteelBowl(a, CabbageAt.x, CabbageAt.y, 26, 9, 10, c =>
            {
                if (S.Cabbage <= 0 && !(Is("cabbage") && Acting))
                    FrArt.Cabbage(c, CabbageAt.x, CabbageAt.y - 2, 18, 5, 40, 5);
            });
            if (S.Lemon <= 0 && !(Is("lemon") && Acting))
                FrArt.Lemon(a, LemonAt.x, LemonAt.y);
            a.Blit(PulledPorkArt.Jar(Hex("#f4f0dc"), Hex("#7a9a5a")), JarAt.x - 7, JarAt.y - 10);
        }

        public override void ArtTop(PixelCanvas a)
        {
            if (Is("cut") && !Done)
            {
                float lift = Acting ? Mathf.Sin(T * Mathf.PI) * 9 : 10;
                Knife(a, CutAt.x + 3, CutAt.y - 4 - lift);
            }

            if (Is("cabbage") && Acting)
            {
                float t = T, x = Mathf.Lerp(CabbageAt.x, PlateAt.x + 20, t), y = Mathf.Lerp(CabbageAt.y - 4, PlateAt.y - 6, t) - Mathf.Sin(t * Mathf.PI) * 22;
                FrArt.Cabbage(a, x, y, 16, 5, 30, 5);
                a.Blit(HandDown, Mathf.Round(x - 8), Mathf.Round(y - 24));
            }

            if (Is("place") && Acting)
            {
                float t = T;
                for (int j = 8; j >= 0; j--)
                {
                    Vector2 from = HeapAt(j + 1, RackAt.x + 6, RackAt.y + 2, .8f), to = HeapAt(j, PlateAt.x - 14, PlateAt.y + 4, 1);
                    float x = Mathf.Lerp(from.x, to.x, t), y = Mathf.Lerp(from.y, to.y, t) - Mathf.Sin(t * Mathf.PI) * 22;
                    OysterFry.One(a, x, y, 3, S.Brown, j + 1, 1);
                }

                Opened(a, S, Mathf.Lerp(CutAt.x, PlateAt.x + 18, t), Mathf.Lerp(CutAt.y + 4, PlateAt.y + 12, t) - Mathf.Sin(t * Mathf.PI) * 22);
            }

            if (Is("lemon") && Acting)
            {
                float t = T, x = Mathf.Lerp(LemonAt.x, PlateAt.x + 44, t), y = Mathf.Lerp(LemonAt.y, PlateAt.y + 8, t) - Mathf.Sin(t * Mathf.PI) * 20;
                FrArt.Lemon(a, x, y);
                a.Blit(HandDown, Mathf.Round(x - 8), Mathf.Round(y - 24));
            }

            if (Is("tartar") && Acting)
            {
                float t = T, k = Mathf.Min(1, t * 1.6f);
                float x = Mathf.Lerp(JarAt.x, TartarAt.x, k), y = Mathf.Lerp(JarAt.y - 14, TartarAt.y - 6, k) - Mathf.Sin(k * Mathf.PI) * 16;
                DongpoArt.Spoon(a, x, y, Hex("#f4f0dc"), t > .65f ? 1 : 0);
            }

            if (Done || Acting)
                return;
            if (Is("cabbage") && S.Cabbage < 1)
                Arrow(a, CabbageAt.x, CabbageAt.y - 16);
            else if (Is("place") && S.Placed < 1)
                Arrow(a, RackAt.x, RackAt.y - 18);
            else if (Is("lemon") && S.Lemon < 1)
                Arrow(a, LemonAt.x, LemonAt.y - 14);
            else if (Is("tartar") && S.Tartar < 1)
                Arrow(a, JarAt.x, JarAt.y - 16);
        }
    }
}
