using System;
using UnityEngine;
using static FantasyClinaryArk.Px;

namespace FantasyClinaryArk
{
    /// <summary>
    /// C04 04화 · 간장과 소스 — 전갱이 튀김 (심야식당 재현 레시피). Source: 전갱이 살 2장의 뼈를 제거하고 물기를 닦아 소금 · 후추를 살짝;
    /// 밀가루 → 달걀 → 빵가루; 170~175℃ 기름에 3~5분 노릇하게; 채 썬 양배추를 곁들여 담고 간장과 소스를 각각 종지에; 절반씩 찍어 먹으며
    /// 비교. Decided here (원문에 없어 정한 값): 잔가시 장당 3개 = 6번 뽑기, 물기 2~3번 닦기, 소금 1꼬집, 후추 1~2번, 누르기 2~4번, 중불,
    /// 양배추 80g = 한 줌, 간장 · 소스 1큰술씩, 반으로 가르기 1번.
    /// </summary>
    internal sealed class AjState
    {
        public float Bones = 6, Dry = 2, Salt = 1, Pepper = 1;
        public readonly FrBatch B = new FrBatch();
        public float In = 2, FryMin = 4, Lifted = 1;
        public float Cabbage = 1, Placed = 2, Soy = 1, Sauce = 1;
        public float Cut = 1, DipSoy = 1, DipSauce = 1;
        public Action Changed;

        public AjState() => B.Fill(2);

        /// <summary>The crust: hotter oil browns it faster; 노릇 at about 4 minutes at 172℃.</summary>
        public float Brown => FryMin / 4f * Mathf.Clamp(B.Temp / 172f, .6f, 1.3f);

        public bool Cooked => FryMin >= 3;

        public void Reset()
        {
            Bones = Dry = Salt = Pepper = In = FryMin = Lifted = Cabbage = Placed = Soy = Sauce = Cut = DipSoy = DipSauce = 0;
            B.Reset();
            Changed?.Invoke();
        }

        public string Summary() => $"기름 {B.Temp:0}℃ · 튀김 {RmState.Mmss(FryMin)} · 반씩 간장 · 소스";
    }

    internal static class AjiFry
    {
        public static readonly Color32 RawC = Hex("#e8b4a6"), FleshDone = Hex("#f6f0e6"), FleshRaw = Hex("#e0b8b0");

        public static void Piece(PixelCanvas a, float x, float y, int stage, float brown, int i, float k)
        {
            float ang = -.08f + .16f * i;
            FrArt.Tail(a, x, y, 26 * k, 9 * k, stage, brown, ang);
            FrArt.Coated(a, x, y, 26 * k, 9 * k, 1, RawC, stage, brown, i * 5 + 1, ang);
        }

        public static PotatoKitchen.CustomCourse Course(Recipe recipe)
        {
            var s = new AjState();
            var course = new PotatoKitchen.CustomCourse
            {
                Dish = "전갱이 튀김",
                Stage = recipe.Id,
                FinishLabel = "완성된 전갱이 튀김 보기",
                GoodLine = "겉은 바삭, 속은 촉촉! 간장에 찍으면 담백하고, 소스에 찍으면 고소해. 나는… 오늘은 소스파!",
                BadLine = "음… 튀김옷이 눅눅하거나 속이 덜 익었어. 기름을 170도로 맞추고 3~5분 튀겨 봐!",
            };
            s.Changed = () => course.Measure = s.Summary();
            course.Reset = s.Reset;
            course.DrawResult = (art, k) =>
            {
                AjGame.Served(art, s, 150, 108);
                k.Parts.Draw(art);
            };
            course.Steps = new[]
            {
                new PotatoKitchen.StepDef
                {
                    Name = "가시 빼고 물기 닦아 밑간", Time = 40, Demo = PotatoKitchen.Demo.Tap,
                    Make = k => new AjPrepGame(k, s),
                    Desc = "전갱이 살 2장에서 잔가시를 6개 뽑고, 키친타월로 2~3번 물기를 닦은 뒤 소금 1꼬집, 후추 1~2번을 살짝 뿌려요.",
                    Hint = "가시 6 → 물기 2~3 → 소금 1 → 후추 1~2", Clue = "1 · 뼈를 제거하고 물기를 닦아 소금과 후추를 살짝"
                },
                new PotatoKitchen.StepDef
                {
                    Name = "밀가루 · 달걀 · 빵가루 입히기", Time = 45, Demo = PotatoKitchen.Demo.Tap,
                    Make = k => new FrBreadGame(k, s.B, 2, "전갱이 2장", "장", Piece, () => AjGame.Before(s, 2), () => s.Changed?.Invoke()),
                    Desc = "한 장씩 밀가루 → 풀어 둔 달걀 → 빵가루 순서로 묻히고, 빵가루가 떨어지지 않게 2~4번 꾹 눌러요.",
                    Hint = "밀가루 2 → 달걀 2 → 빵가루 2 → 누르기 2~4", Clue = "2 · 밀가루 → 풀어 놓은 달걀 → 빵가루 순서로"
                },
                new PotatoKitchen.StepDef
                {
                    Name = "기름 170~175℃로 데우기", Time = 35, Stove = true, Demo = PotatoKitchen.Demo.Tap,
                    Make = k => new FrHeatGame(k, s.B, () => AjGame.Before(s, 3), () => s.Changed?.Invoke(), a =>
                    {
                        FrArt.Tray(a, 268, 150, 64, 26, 2, 0);
                        Piece(a, 260, 146, 3, 0, 0, .8f);
                        Piece(a, 274, 152, 3, 0, 1, .8f);
                    }),
                    Desc = "중불을 켜고, 기름 온도계 바늘이 초록 칸(170~175℃)에 들어올 때 눌러요.",
                    Hint = "중불 → 170~175℃에 누르기", Clue = "3 · 170~175℃ 기름에"
                },
                new PotatoKitchen.StepDef
                {
                    Name = "3~5분 노릇하게 튀기기", Time = 40, Stove = true, Demo = PotatoKitchen.Demo.Tap,
                    Make = k => new AjFryGame(k, s),
                    Desc = "전갱이 2장을 기름에 살며시 넣고, 노릇하게 속까지 익는 3~5분에 눌러 망에 건져요.",
                    Hint = "넣기 2 → 3~5분에 누르기 → 건지기", Clue = "3 · 3~5분 정도 노릇하게 튀겨 속까지 익힌다"
                },
                new PotatoKitchen.StepDef
                {
                    Name = "양배추 곁들이고 간장 · 소스", Time = 40, Demo = PotatoKitchen.Demo.Tap,
                    Make = k => new AjPlateGame(k, s),
                    Desc = "채 썬 양배추 한 줌(80g)을 접시에 깔고 튀김 2장을 올려요. 간장과 소스를 1큰술씩 각각 종지에 담아요.",
                    Hint = "양배추 1 → 튀김 2 → 간장 1 → 소스 1", Clue = "4 · 양배추를 곁들여 담고, 간장과 소스를 각각 종지에"
                },
                new PotatoKitchen.StepDef
                {
                    Name = "반씩 간장 · 소스 찍어 보기", Time = 30, Demo = PotatoKitchen.Demo.Tap,
                    Make = k => new AjCompareGame(k, s),
                    Desc = "한 장을 반으로 갈라 속이 하얗게 익었는지 보고, 한쪽은 간장, 한쪽은 소스에 찍어 비교해요.",
                    Hint = "가르기 1 → 간장 1 → 소스 1", Clue = "5 · 절반씩 찍어 먹으며 어떤 양념이 더 어울리는지 비교"
                }
            };
            course.Measure = s.Summary();
            return course;
        }
    }

    internal abstract class AjGame : PhaseGame
    {
        protected readonly AjState S;
        protected static readonly Vector2 PotC = FrHeatGame.PotC, ClockAt = new Vector2(36, 82), KnobAt = FrHeatGame.KnobAt;
        private static PixelSprite board;

        protected AjGame(KitchenContext k, AjState s) : base(k) => S = s;
        protected override void Commit() => S.Changed?.Invoke();
        protected static PixelSprite Board => board ??= KitchenArt.CuttingBoard(284, 82);

        public static void Before(AjState s, int step)
        {
            if (step > 1 && s.Pepper <= 0)
            {
                s.Bones = 6;
                s.Dry = 2;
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

            if (step > 5 && s.Sauce <= 0)
            {
                s.Cabbage = s.Soy = s.Sauce = 1;
                s.Placed = 2;
            }
        }

        /// <summary>The plate: shredded cabbage heaped at the back, the fries leaning on it, the two dishes beside.</summary>
        public static void Served(PixelCanvas a, AjState s, float cx, float cy)
        {
            EggplantArt.Plate(a, cx, cy, 64, 24);
            if (s.Cabbage > 0)
                FrArt.Cabbage(a, cx + 22, cy - 6, 26, 9, 60, 3);
            if (s.Cut > 0)
            {
                // One fry cut in two, the white inside showing; the other whole.
                AjiFry.Piece(a, cx - 14, cy + 6, 3, s.Brown, 1, 1);
                Halves(a, s, cx - 6, cy - 6);
            }
            else
                for (int i = 0; i < s.Placed; i++)
                    AjiFry.Piece(a, cx - 20 + i * 10, cy - 4 + i * 10, 3, s.Brown, i, 1.15f);
            FrArt.Dip(a, cx + 82, cy + 4, 0, s.Soy);
            FrArt.Dip(a, cx + 86, cy + 26, 1, s.Sauce);
        }

        /// <summary>A fry cut across: two halves pulled apart showing the white flesh, one dipped in soy, one in sauce.</summary>
        public static void Halves(PixelCanvas a, AjState s, float cx, float cy)
        {
            Color32 inner = s.Cooked ? AjiFry.FleshDone : AjiFry.FleshRaw;
            // The head half (left) and the tail half (right), pulled a little apart, each showing its cut end.
            FrArt.Coated(a, cx - 15, cy, 15, 8, 1, AjiFry.RawC, 3, s.Brown, 3, 0);
            FrArt.Tail(a, cx + 15, cy + 2, 14, 7, 3, s.Brown, 0);
            FrArt.Coated(a, cx + 15, cy + 2, 14, 7, 1, AjiFry.RawC, 3, s.Brown, 4, 0);
            Section(a, cx - 1, cy, 6, inner, s.Brown);
            Section(a, cx + 2, cy + 2, 5.5f, inner, s.Brown);
            // The dipped ends: soy soaked in dark, sauce sitting on as a glossy brown coat.
            for (int y = -8; y <= 8; y++)
            for (int x = 0; x <= 9; x++)
            {
                if (s.DipSoy > 0 && Hash(x * 3, y * 5) < .75f && Sq(x / 9f) + Sq(y / 8f) < 1)
                    a.Blend(Mathf.RoundToInt(cx - 30 + x), Mathf.RoundToInt(cy + y), FrArt.SoyC, .5f);
                if (s.DipSauce > 0 && Sq(x / 9f) + Sq(y / 7f) < 1 && Vn(x / 2f, y / 2f) < .75f)
                    a.Blend(Mathf.RoundToInt(cx + 30 - x), Mathf.RoundToInt(cy + 2 + y), x < 2 && y < -2 ? Hex("#c88a6a") : FrArt.SauceC, .85f);
            }
        }

        /// <summary>The cut end of a fry: a thin oval of flesh ringed by crust.</summary>
        private static void Section(PixelCanvas a, float x, float y, float h, Color32 inner, float brown)
        {
            Color32 crust = Mix(FrArt.PankoC, FrArt.FriedC, Mathf.Clamp01(brown));
            a.Ellipse(x, y, 3.2f, h + 1, KitchenArt.Out);
            a.Ellipse(x, y, 2.4f, h, crust);
            a.Ellipse(x, y, 1.4f, h - 1.6f, inner);
        }
    }

    // ====================================================================== 1. 손질
    internal sealed class AjPrepGame : AjGame
    {
        private static readonly Vector2[] FilletAt = { new Vector2(92, 112), new Vector2(178, 116) };
        private static readonly Vector2 TowelAt = new Vector2(262, 104), SaltAt = new Vector2(248, 150), PepperAt = new Vector2(280, 150);

        public AjPrepGame(KitchenContext k, AjState s) : base(k, s)
        {
            S.Reset();
            Add(new Phase
            {
                Key = "bones", Label = "잔가시 뽑기", Max = 9, Lo = 6, Hi = 6, Zone = "6개", Sound = Sfx.Peel, Act = .35f,
                Set = v => S.Bones = v, Text = v => $"{Mathf.Min(6, v):0} / 6개" + (v > 6 ? " · 살이 찢어져요" : ""),
                Note = v => v < 6 ? "잔가시가 남아 먹을 때 걸려요" : "가시가 없는 살까지 뜯어 모양이 망가졌어요"
            });
            Add(new Phase
            {
                Key = "dry", Label = "키친타월로 물기 닦기", Max = 6, Lo = 2, Hi = 3, Zone = "2~3번", Sound = Sfx.Tap, Act = .35f,
                Set = v => S.Dry = v, Text = v => $"{v:0}번",
                Note = v => v < 2 ? "물기가 남아 튀길 때 기름이 튀어요" : "너무 문질러 살이 부서졌어요"
            });
            Add(new Phase
            {
                Key = "salt", Label = "소금 (꼬집)", Max = 4, Lo = 1, Hi = 1, Zone = "살짝 1꼬집", Sound = Sfx.Salt, Act = .4f,
                Set = v => S.Salt = v, Text = v => $"{v:0}꼬집", Note = v => v < 1 ? "간을 안 해 비린 맛이 나요" : "소금이 많아 짜요"
            });
            Add(new Phase
            {
                Key = "pepper", Label = "후추 (번)", Max = 5, Lo = 1, Hi = 2, Zone = "1~2번", Sound = Sfx.Salt, Act = .35f,
                Set = v => S.Pepper = v, Text = v => $"{v:0}번", Note = v => v < 1 ? "후추를 빠뜨렸어요" : "후추가 많아 생선 맛을 덮어요"
            });
        }

        protected override string Hint => "가시 6 → 물기 2~3 → 소금 1 → 후추 1~2";
        protected override string GoodNote() => $"잔가시 6개를 뽑고 물기를 닦아 소금 · 후추를 살짝 뿌렸어요";

        public override void Skip()
        {
            S.Bones = 6;
            S.Dry = 2;
            S.Salt = S.Pepper = 1;
        }

        public override void Art(PixelCanvas a)
        {
            a.Blit(Board, 18, 78);
            for (int i = 0; i < 2; i++)
            {
                Vector2 f = FilletAt[i];
                FrArt.Tail(a, f.x, f.y, 36, 13, 0, 0, -.06f + .12f * i);
                FrArt.Coated(a, f.x, f.y, 36, 13, 1, AjiFry.RawC, 0, 0, i * 5 + 1, -.06f + .12f * i);
                // The pin bones still in: little white lines along the middle.
                int left = 3 - Mathf.Clamp(Mathf.FloorToInt(S.Bones) - i * 3, 0, 3);
                for (int j = 0; j < left; j++)
                {
                    float bx = f.x - 14 + j * 8, by = f.y - 1 + j * .6f;
                    a.FillRect(bx, by - 2, 1, 4, Hex("#fffaf0"));
                    a.FillRect(bx + 1, by - 2, 1, 1, Hex("#c8b8a8"));
                }

                // Salt and pepper on the flesh.
                for (int j = 0; j < S.Salt * 10; j++)
                    a.FillRect(Mathf.Round(f.x - 26 + Hash(j, 3 + i) * 50), Mathf.Round(f.y - 6 + Hash(5 + i, j) * 12), 1, 1, Hex("#ffffff"), .9f);
                for (int j = 0; j < S.Pepper * 8; j++)
                    a.FillRect(Mathf.Round(f.x - 26 + Hash(j, 13 + i) * 50), Mathf.Round(f.y - 6 + Hash(15 + i, j) * 12), 1, 1, Hex("#2e2622"));
            }

            // The pulled bones laid by the board edge.
            for (int j = 0; j < Mathf.Min(6, S.Bones); j++)
                a.FillRect(40 + j * 4, 146, 1, 5, Hex("#fffaf0"));
            FrArt.Towel(a, TowelAt.x, TowelAt.y, 30, 22, Mathf.Clamp01(S.Dry / 3f));
            if (!(Is("salt") && Acting))
                a.Blit(PulledPorkArt.Jar(Hex("#f4f4f0"), Hex("#c8c8c8")), SaltAt.x - 7, SaltAt.y - 10);
            if (!(Is("pepper") && Acting))
                a.Blit(PulledPorkArt.Jar(Hex("#2e2622"), Hex("#2a2a2a")), PepperAt.x - 7, PepperAt.y - 10);
        }

        public override void ArtTop(PixelCanvas a)
        {
            if (Is("bones") && !Done)
            {
                int n = Mathf.Min(5, Mathf.FloorToInt(S.Bones));
                Vector2 f = FilletAt[n / 3];
                float bx = f.x - 14 + (n % 3) * 8, lift = Acting ? Mathf.Sin(T * Mathf.PI) * 10 : 0;
                // Fish-bone tweezers: two steel arms meeting at the tip.
                for (int t = 0; t < 22; t++)
                {
                    a.FillRect(bx + t * .7f - 1, f.y - 4 - lift - t, 2, 1, KitchenArt.Out);
                    a.FillRect(bx + t * .7f + 2, f.y - 4 - lift - t, 2, 1, KitchenArt.Out);
                    a.FillRect(bx + t * .7f, f.y - 4 - lift - t, 1, 1, KitchenArt.Steel[4]);
                    a.FillRect(bx + t * .7f + 3, f.y - 4 - lift - t, 1, 1, KitchenArt.Steel[4]);
                }
            }

            if (Is("dry") && Acting)
            {
                Vector2 f = FilletAt[Mathf.FloorToInt(S.Dry) % 2];
                FrArt.Towel(a, f.x + Mathf.Sin(T * Mathf.PI * 2) * 6, f.y - 2, 30, 18, .3f);
                a.Blit(HandDown, Mathf.Round(f.x - 8), Mathf.Round(f.y - 28 + Mathf.Sin(T * Mathf.PI) * 4));
            }

            if (Is("salt") && Acting)
            {
                a.BlitRotated(PulledPorkArt.Jar(Hex("#f4f4f0"), Hex("#c8c8c8")), 136, 70 + Mathf.Sin(T * Mathf.PI * 2) * 3, 2.6f, -7, -10);
                Dusting(a, 136, 100, 40, 12);
            }

            if (Is("pepper") && Acting)
                a.BlitRotated(PulledPorkArt.Jar(Hex("#2e2622"), Hex("#2a2a2a")), 136, 70 + Mathf.Sin(T * Mathf.PI * 2) * 3, 2.6f, -7, -10);
            if (Done || Acting)
                return;
            if (Is("dry") && S.Dry < 2)
                Arrow(a, TowelAt.x, TowelAt.y - 16);
            else if (Is("salt") && S.Salt < 1)
                Arrow(a, SaltAt.x, SaltAt.y - 16);
            else if (Is("pepper") && S.Pepper < 1)
                Arrow(a, PepperAt.x, PepperAt.y - 16);
        }
    }

    // ====================================================================== 4. 튀기기
    internal sealed class AjFryGame : AjGame
    {
        private static readonly Vector2 TrayAt = new Vector2(268, 150), RackAt = new Vector2(268, 150);

        public AjFryGame(KitchenContext k, AjState s) : base(k, s)
        {
            Before(S, 4);
            S.In = S.FryMin = S.Lifted = 0;
            Add(new Phase
            {
                Key = "in", Label = "살며시 넣기", Max = 4, Lo = 2, Hi = 2, Zone = "2장", Sound = Sfx.Sizzle, Act = .5f,
                Set = v => S.In = v, Text = v => $"{v:0} / 2장", Note = v => v < 2 ? "한 장을 빼먹었어요" : "같은 걸 또 넣었어요"
            });
            Add(new Phase
            {
                Key = "fry", Label = "튀기기", Kind = PhaseKind.Timed, Max = 8, Lo = 3, Hi = 5, Rate = .55f, Zone = "3~5분", Sound = Sfx.Tick,
                Weight = 2, Shout = "노릇해요!", Set = v => S.FryMin = v,
                Text = v => RmState.Mmss(v) + " · " + (v < 1.5f ? "하얀 빵가루예요" : v < 3 ? "색이 나기 시작해요" : v <= 5 ? "노릇하고 속까지 익었어요" : "갈색으로 타요"),
                Note = v => v < 3 ? "덜 튀겨 속이 덜 익었어요" : "너무 오래 튀겨 튀김옷이 탔어요"
            });
            Add(new Phase
            {
                Key = "lift", Label = "망에 건지기", Kind = PhaseKind.Anim, Dur = 1.2f, Graded = false,
                Set = v => S.Lifted = v, Text = v => v < 1 ? "건지는 중" : "건졌어요"
            });
        }

        protected override string Hint => "넣기 2 → 3~5분에 누르기 → 건지기";
        protected override string GoodNote() => $"{S.B.Temp:0}℃ 기름에 {RmState.Mmss(S.FryMin)} 노릇하게 튀겼어요";

        public override void Skip()
        {
            S.In = 2;
            S.FryMin = 4;
            S.Lifted = 1;
        }

        private float ShownTemp => S.B.Temp - 14 * Mathf.Min(1, S.In) + Mathf.Min(14 * Mathf.Min(1, S.In), S.FryMin * 9);

        public override void Art(PixelCanvas a)
        {
            bool lifting = Reached("lift");
            FrArt.Pot(a, PotC.x, PotC.y, FrHeatGame.Rx, FrHeatGame.Ry, FrHeatGame.Depth, ShownTemp, true, K.Time, (c, ly, lr, lry) =>
            {
                if (lifting)
                    return;
                int n = Mathf.FloorToInt(S.In) - (Is("in") && Acting ? 0 : 0);
                for (int i = 0; i < Mathf.Min(2, n); i++)
                {
                    float x = PotC.x - 22 + i * 40, y = ly - 3 + i * 6;
                    c.Ellipse(x + 2, y + 3, 24, 7, Rgba(110, 50, 0, .35f));
                    AjiFry.Piece(c, x, y, 3, S.Brown, i, .85f);
                    EggplantArt.Fizz(c, x, y, 26, 9, 1.2f - Mathf.Clamp01(S.FryMin / 5f) * .5f, K.Time, i + 2);
                }
            });
            KimchiJeonArt.Knob(a, KnobAt.x, KnobAt.y, 2);
            if (Reached("fry"))
                TacoGame.Clock(a, ClockAt.x, ClockAt.y, S.FryMin);
            if (!lifting)
            {
                FrArt.Tray(a, TrayAt.x, TrayAt.y, 64, 26, 2, 0);
                for (int i = Mathf.FloorToInt(S.In) + (Is("in") && Acting ? 1 : 0); i < 2; i++)
                    AjiFry.Piece(a, TrayAt.x - 8 + i * 14, TrayAt.y - 4 + i * 6, 3, 0, i, .8f);
            }
            else
            {
                ToastCookieArt.Rack(a, RackAt.x, RackAt.y, 66, 24);
                if (S.Lifted >= 1 || !Is("lift"))
                    for (int i = 0; i < 2; i++)
                        AjiFry.Piece(a, RackAt.x - 10 + i * 18, RackAt.y - 4 + i * 6, 3, S.Brown, i, .8f);
            }
        }

        public override void ArtTop(PixelCanvas a)
        {
            if (Is("in") && Acting)
            {
                int i = Mathf.FloorToInt(S.In);
                float t = T, x = Mathf.Lerp(TrayAt.x - 8 + i * 14, PotC.x - 22 + i * 40, t), y = Mathf.Lerp(TrayAt.y - 4, PotC.y - 3 + i * 6, t) - Mathf.Sin(t * Mathf.PI) * 24;
                AjiFry.Piece(a, x, y, 3, 0, i, .9f);
                RamenArt.Chopsticks(a, x + 30, y - 30, x + 6, y - 2);
            }

            if (Is("lift") && !Done)
            {
                float t = Mathf.Clamp01(V("lift"));
                for (int i = 0; i < 2; i++)
                {
                    float x = Mathf.Lerp(PotC.x - 22 + i * 40, RackAt.x - 10 + i * 18, t), y = Mathf.Lerp(PotC.y - 3 + i * 6, RackAt.y - 4 + i * 6, t) - Mathf.Sin(t * Mathf.PI) * 26;
                    AjiFry.Piece(a, x, y, 3, S.Brown, i, .85f);
                    for (int d = 0; d < 3; d++)
                        a.FillRect(Mathf.Round(x - 6 + d * 6), Mathf.Round(y + 8 + Mathf.Repeat(K.Time * 30 + d * 5, 10)), 1, 2, FrArt.OilC);
                }
            }

            if (Done || Acting)
                return;
            if (Is("in") && S.In < 2)
                Arrow(a, TrayAt.x, TrayAt.y - 18);
        }
    }

    // ====================================================================== 5. 담기
    internal sealed class AjPlateGame : AjGame
    {
        private static readonly Vector2 PlateAt = new Vector2(140, 106), RackAt = new Vector2(270, 92), CabbageAt = new Vector2(272, 146),
            SoyAt = new Vector2(98, 160), SauceAt = new Vector2(134, 164), SoyBottle = new Vector2(30, 150), SauceBottle = new Vector2(52, 150);

        public AjPlateGame(KitchenContext k, AjState s) : base(k, s)
        {
            Before(S, 5);
            S.Cabbage = S.Placed = S.Soy = S.Sauce = 0;
            One("cabbage", "양배추채 깔기", v => S.Cabbage = v, "한 줌(80g)", Sfx.Plop, "양배추를 깔지 않았어요");
            Add(new Phase
            {
                Key = "place", Label = "튀김 올리기", Max = 4, Lo = 2, Hi = 2, Zone = "2장", Sound = Sfx.Plop, Act = .45f,
                Set = v => S.Placed = v, Text = v => $"{v:0} / 2장", Note = v => "튀김을 다 올리지 않았어요"
            });
            One("soy", "간장 종지 (1큰술)", v => S.Soy = v, "1큰술", Sfx.Pour, "간장을 담지 않았어요");
            One("sauce", "소스 종지 (1큰술)", v => S.Sauce = v, "1큰술", Sfx.Pour, "소스를 담지 않았어요");
        }

        private void One(string key, string label, Action<float> set, string zone, Sfx sound, string under) =>
            Add(new Phase
            {
                Key = key, Label = label, Max = 3, Lo = 1, Hi = 1, Zone = zone, Sound = sound, Act = .5f,
                Set = set, Text = v => v >= 1 ? "담았어요" : "아직", Note = v => v < 1 ? under : "두 번 담아 넘쳐요"
            });

        protected override string Hint => "양배추 1 → 튀김 2 → 간장 1 → 소스 1";
        protected override string GoodNote() => "양배추채를 깔고 튀김 2장, 간장과 소스 종지를 놓았어요";

        public override void Skip()
        {
            S.Cabbage = S.Soy = S.Sauce = 1;
            S.Placed = 2;
        }

        public override void Art(PixelCanvas a)
        {
            EggplantArt.Plate(a, PlateAt.x, PlateAt.y, 64, 24);
            if (S.Cabbage > 0)
                FrArt.Cabbage(a, PlateAt.x + 22, PlateAt.y - 6, 26, 9, 60, 3);
            for (int i = 0; i < S.Placed; i++)
                AjiFry.Piece(a, PlateAt.x - 18 + i * 10, PlateAt.y - 2 + i * 8, 3, S.Brown, i, 1);
            ToastCookieArt.Rack(a, RackAt.x, RackAt.y, 66, 24);
            for (int i = Mathf.FloorToInt(S.Placed) + (Is("place") && Acting ? 1 : 0); i < 2; i++)
                AjiFry.Piece(a, RackAt.x - 10 + i * 18, RackAt.y - 4 + i * 6, 3, S.Brown, i, .8f);
            SteelBowl(a, CabbageAt.x, CabbageAt.y, 28, 10, 10, c =>
            {
                if (S.Cabbage <= 0 && !(Is("cabbage") && Acting))
                    FrArt.Cabbage(c, CabbageAt.x, CabbageAt.y - 2, 20, 6, 40, 5);
            });
            FrArt.Dip(a, SoyAt.x, SoyAt.y, 0, S.Soy);
            FrArt.Dip(a, SauceAt.x, SauceAt.y, 1, S.Sauce);
            if (!(Is("soy") && Acting))
                a.Blit(YukjeonArt.Bottle(6), SoyBottle.x - 6, SoyBottle.y - 20);
            if (!(Is("sauce") && Acting))
                a.Blit(YukjeonArt.Bottle(1), SauceBottle.x - 6, SauceBottle.y - 20);
        }

        public override void ArtTop(PixelCanvas a)
        {
            if (Is("cabbage") && Acting)
            {
                float t = T, x = Mathf.Lerp(CabbageAt.x, PlateAt.x + 22, t), y = Mathf.Lerp(CabbageAt.y - 4, PlateAt.y - 6, t) - Mathf.Sin(t * Mathf.PI) * 22;
                FrArt.Cabbage(a, x, y, 16, 5, 30, 5);
                a.Blit(HandDown, Mathf.Round(x - 8), Mathf.Round(y - 24));
            }

            if (Is("place") && Acting)
            {
                int i = Mathf.FloorToInt(S.Placed);
                float t = T, x = Mathf.Lerp(RackAt.x - 10 + i * 18, PlateAt.x - 18 + i * 10, t), y = Mathf.Lerp(RackAt.y - 4, PlateAt.y - 2 + i * 8, t) - Mathf.Sin(t * Mathf.PI) * 22;
                AjiFry.Piece(a, x, y, 3, S.Brown, i, .9f);
                RamenArt.Chopsticks(a, x + 30, y - 30, x + 6, y - 2);
            }

            if ((Is("soy") || Is("sauce")) && Acting)
            {
                bool soy = Is("soy");
                Vector2 to = soy ? SoyAt : SauceAt;
                float r = -2f * Mathf.Sin(Mathf.Min(1, T * 1.4f) * Mathf.PI * .5f);
                a.BlitRotated(YukjeonArt.Bottle(soy ? 6 : 1), to.x + 14, to.y - 26, r, -6, -17);
                if (T > .35f)
                    for (float y = to.y - 18; y < to.y - 1; y++)
                        a.FillRect(Mathf.Round(to.x + 1), y, 1, 1, soy ? FrArt.SoyC : FrArt.SauceC);
            }

            if (Done || Acting)
                return;
            if (Is("cabbage") && S.Cabbage < 1)
                Arrow(a, CabbageAt.x, CabbageAt.y - 16);
            else if (Is("place") && S.Placed < 2)
                Arrow(a, RackAt.x, RackAt.y - 16);
            else if (Is("soy") && S.Soy < 1)
                Arrow(a, SoyBottle.x, SoyBottle.y - 26);
            else if (Is("sauce") && S.Sauce < 1)
                Arrow(a, SauceBottle.x, SauceBottle.y - 26);
        }
    }

    // ====================================================================== 6. 비교
    internal sealed class AjCompareGame : AjGame
    {
        private static readonly Vector2 PlateAt = new Vector2(132, 108), SoyAt = new Vector2(236, 140), SauceAt = new Vector2(272, 156);

        public AjCompareGame(KitchenContext k, AjState s) : base(k, s)
        {
            Before(S, 6);
            S.Cut = S.DipSoy = S.DipSauce = 0;
            One("cut", "반으로 가르기", v => S.Cut = v, Sfx.Tap, "가르지 않아 속을 못 봤어요");
            One("soy", "한쪽은 간장에 찍기", v => S.DipSoy = v, Sfx.Plop, "간장에 찍어 보지 않았어요");
            One("sauce", "한쪽은 소스에 찍기", v => S.DipSauce = v, Sfx.Plop, "소스에 찍어 보지 않았어요");
        }

        private void One(string key, string label, Action<float> set, Sfx sound, string under) =>
            Add(new Phase
            {
                Key = key, Label = label, Max = 3, Lo = 1, Hi = 1, Zone = "1번", Sound = sound, Act = .55f,
                Set = set, Text = v => v >= 1 ? (key == "cut" ? (S.Cooked ? "속이 하얗게 익었어요" : "속이 아직 분홍빛이에요") : "찍었어요") : "아직",
                Note = v => v < 1 ? under : "두 번 찍어 튀김옷이 눅눅해요"
            });

        protected override string Hint => "가르기 1 → 간장 1 → 소스 1";
        protected override string GoodNote() => S.Cooked ? "반으로 갈라 하얗게 익은 속을 보고, 간장과 소스에 반씩 찍었어요" : "반씩 찍었지만 속이 덜 익었어요";

        public override void Skip() => S.Cut = S.DipSoy = S.DipSauce = 1;

        public override void Art(PixelCanvas a)
        {
            EggplantArt.Plate(a, PlateAt.x, PlateAt.y, 64, 24);
            FrArt.Cabbage(a, PlateAt.x + 24, PlateAt.y - 6, 24, 9, 54, 3);
            AjiFry.Piece(a, PlateAt.x - 18, PlateAt.y + 8, 3, S.Brown, 1, 1);
            if (S.Cut > 0)
                Halves(a, S, PlateAt.x - 6, PlateAt.y - 6);
            else
                AjiFry.Piece(a, PlateAt.x - 6, PlateAt.y - 6, 3, S.Brown, 0, 1.1f);
            FrArt.Dip(a, SoyAt.x, SoyAt.y, 0, 1);
            FrArt.Dip(a, SauceAt.x, SauceAt.y, 1, 1);
        }

        public override void ArtTop(PixelCanvas a)
        {
            if (Is("cut") && !Done)
            {
                float lift = Acting ? Mathf.Sin(T * Mathf.PI) * 10 : 12;
                Knife(a, PlateAt.x - 4, PlateAt.y - 20 - lift);
            }

            if ((Is("soy") || Is("sauce")) && Acting)
            {
                bool soy = Is("soy");
                Vector2 from = new Vector2(PlateAt.x + (soy ? -24 : 16), PlateAt.y - 6), to = soy ? SoyAt : SauceAt;
                float t = T, k = t < .5f ? t * 2 : (1 - t) * 2;
                float x = Mathf.Lerp(from.x, to.x, k), y = Mathf.Lerp(from.y, to.y - 4, k) - Mathf.Sin(k * Mathf.PI) * 16;
                FrArt.Coated(a, x, y, 11, 7, 1, AjiFry.RawC, 3, S.Brown, soy ? 3 : 4, 0);
                RamenArt.Chopsticks(a, x + 26, y - 30, x + 4, y - 2);
            }

            if (Done || Acting)
                return;
            if (Is("soy") && S.DipSoy < 1)
                Arrow(a, SoyAt.x, SoyAt.y - 14);
            else if (Is("sauce") && S.DipSauce < 1)
                Arrow(a, SauceAt.x, SauceAt.y - 14);
        }
    }
}
