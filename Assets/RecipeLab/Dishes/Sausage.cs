using System;
using UnityEngine;
using static FantasyClinaryArk.Px;

namespace FantasyClinaryArk
{
    /// <summary>
    /// C01 01화 · 빨간 비엔나 소시지 (심야식당 재현 레시피). Source: 소시지 6개 한쪽 끝에 십자 또는 6갈래로 약 2cm 칼집, 반대쪽은 남긴다;
    /// 식용유 1작은술, 중약불에서 굴리며 3~4분; 칼집이 문어 다리처럼 벌어지면 담고 양배추 40g · 케첩 1큰술(선택).
    /// Decided here (원문에 없어 정한 값): 십자 = 소시지마다 2번(12번), 6갈래 = 3번(18번)까지 정답, 기름 1작은술 = 숟가락 1번,
    /// 중약불 = 4칸 중 2칸, 굴리기 3~6번, 한 번에 젓가락으로 옮겨 담기, 양배추 · 케첩은 0~1번.
    /// </summary>
    internal sealed class VsState
    {
        public float Cuts = 12, Oil = 1, Fire = 2, In = 1, Rolls = 4, GrillMin = 3.5f, Plated = 1, Cabbage = 1, Ketchup = 1;
        public Action Changed;

        /// <summary>The crust: 1 = 3분 30초 at 중약불; 센불 browns the skin long before the inside heats.</summary>
        public float Brown => GrillMin / 3.5f * GrArt.HeatOf(Fire);

        /// <summary>How far the cut end has opened into legs.</summary>
        public float Open => Mathf.Clamp01((GrillMin - 1.2f) / 2f);

        /// <summary>How evenly it browned all round (rolled enough).</summary>
        public float Even => Mathf.Clamp01(Rolls / 3f);

        /// <summary>The cuts in sausage <c>i</c> of 6: two each for 십자 first, a third each for 6갈래, a fourth when overdone.</summary>
        public int CutsOf(int i)
        {
            int n = Mathf.FloorToInt(Cuts);
            if (n <= 12)
                return Mathf.Clamp(n - 2 * i, 0, 2);
            return 2 + (n - 12 > i ? 1 : 0) + (n - 18 > i ? 1 : 0);
        }

        public void Reset()
        {
            Cuts = Oil = Fire = In = Rolls = GrillMin = Plated = Cabbage = Ketchup = 0;
            Changed?.Invoke();
        }

        public string Summary() => $"칼집 {Cuts:0}번 · {GrArt.FireOf(Fire)} · {Rolls:0}번 굴려 {RmState.Mmss(GrillMin)}";
    }

    internal static class Sausage
    {
        public static readonly Color32 RedC = Hex("#d8342a"), SearC = Hex("#8a2416"), BurntC = Hex("#3e140c"), MeatC = Hex("#f4c0b0");

        public static PotatoKitchen.CustomCourse Course(Recipe recipe)
        {
            var s = new VsState();
            var course = new PotatoKitchen.CustomCourse
            {
                Dish = "빨간 비엔나 소시지",
                Stage = recipe.Id,
                FinishLabel = "완성된 문어 소시지 보기",
                GoodLine = "다리가 쫙 벌어진 빨간 문어! 겉은 톡 터지고 속은 촉촉해… 도시락 반찬 딱 그 맛이야.",
                BadLine = "음… 다리가 안 벌어졌거나 한쪽만 탔어. 중약불에서 굴려 가며 3~4분 구워 봐!",
            };
            s.Changed = () => course.Measure = s.Summary();
            course.Reset = s.Reset;
            course.DrawResult = (art, k) =>
            {
                VsGame.Served(art, s, 150, 104);
                k.Parts.Draw(art);
            };
            course.Steps = new[]
            {
                new PotatoKitchen.StepDef
                {
                    Name = "한쪽 끝에 칼집 내기", Time = 35, Demo = PotatoKitchen.Demo.Tap,
                    Make = k => new VsCutGame(k, s),
                    Desc = "소시지 6개의 한쪽 끝에 약 2cm 깊이로 칼집을 내요. 십자면 하나에 2번(모두 12번), 6갈래면 3번(18번). 반대쪽은 남겨요.",
                    Hint = "칼집 12번(십자) ~ 18번(6갈래)", Clue = "1 · 한쪽 끝에 십자 또는 6갈래로 약 2cm 칼집"
                },
                new PotatoKitchen.StepDef
                {
                    Name = "기름 두르고 중약불에 넣기", Time = 30, Stove = true, Demo = PotatoKitchen.Demo.Tap,
                    Make = k => new VsPanGame(k, s),
                    Desc = "팬에 식용유 1작은술을 두르고 불을 중약불(4칸 중 2칸)로 맞춘 뒤 소시지를 넣어요.",
                    Hint = "기름 1 → 불 2칸 → 넣기 1", Clue = "2 · 식용유를 두르고 중약불에서"
                },
                new PotatoKitchen.StepDef
                {
                    Name = "굴리며 3~4분 굽기", Time = 40, Stove = true, Demo = PotatoKitchen.Demo.Tap,
                    Make = k => new VsGrillGame(k, s),
                    Desc = "젓가락으로 3~6번 굴려 가며 고르게 굽고, 칼집이 문어 다리처럼 벌어지는 3~4분에 눌러요.",
                    Hint = "굴리기 3~6 → 3~4분에 누르기", Clue = "2 · 굴리며 3~4분 / 3 · 칼집이 문어 다리처럼 벌어지면"
                },
                new PotatoKitchen.StepDef
                {
                    Name = "접시에 담고 양배추 · 케첩", Time = 30, Demo = PotatoKitchen.Demo.Tap,
                    Make = k => new VsPlateGame(k, s),
                    Desc = "소시지를 접시에 옮겨 담고, 원하면 잘게 썬 양배추 40g과 케첩 1큰술을 곁들여요.",
                    Hint = "담기 1 → 양배추 0~1 → 케첩 0~1", Clue = "3 · 접시에 담고, 양배추와 케첩을 곁들인다(선택)"
                }
            };
            course.Measure = s.Summary();
            return course;
        }

        /// <summary>
        /// One cocktail sausage lying left to right, its cut end on the left: plain, slit by <paramref name="cuts"/>, or
        /// opened (<paramref name="open"/>) into legs fanning out with the pale meat showing along them. The red casing
        /// darkens with <paramref name="sear"/>; if it was not rolled (<paramref name="even"/> low) the underside burns.
        /// </summary>
        public static void One(PixelCanvas a, float cx, float cy, float k, int cuts, float open, float sear, float even, int seed)
        {
            float L = 34 * k, r = 6.5f * k, x0 = cx - L / 2, x1 = cx + L / 2, legLen = L * .4f, root = x0 + legLen;
            bool legs = cuts > 0 && open > .08f;
            a.Ellipse(cx + 2, cy + r * .8f, L * .5f, r * .4f, Rgba(0, 0, 0, .25f));
            if (legs)
            {
                int n = Mathf.Min(8, cuts * 2);
                // Outline pass then fill pass, legs fanning out from the root.
                for (int pass = 0; pass < 2; pass++)
                for (int i = 0; i < n; i++)
                {
                    float f = n > 1 ? i / (n - 1f) - .5f : 0;
                    float baseAng = Mathf.PI + f * open * 1.3f;
                    for (float t = 0; t <= legLen * (1 + .1f * open); t += .5f)
                    {
                        float ang = baseAng + f * open * .5f * (t / legLen);
                        float x = root + Mathf.Cos(ang) * t, y = cy + Mathf.Sin(ang) * t * .8f;
                        float rr = r * (.5f - .22f * t / legLen) * (n > 4 ? .85f : 1);
                        if (pass == 0)
                            a.Ellipse(x, y, rr + 1, rr + 1, KitchenArt.Out);
                        else
                        {
                            a.Ellipse(x, y, rr, rr, Casing(sear * 1.15f, even, 0));
                            a.Ellipse(x - .5f, y - rr * .35f, rr * .45f, rr * .4f, Mix(Casing(sear, even, 0), Hex("#ffd8d0"), .35f));
                            a.FillRect(Mathf.Round(x), Mathf.Round(y + rr * .3f), 1, 1, Mix(MeatC, Casing(sear, even, 0), .3f * sear));
                        }
                    }
                }
            }

            Capsule(a, legs ? root - r * .2f : x0 + r, x1 - r, cy, r, sear, even, seed);
            if (cuts > 0 && !legs)
                for (int j = 0; j < Mathf.Min(4, cuts); j++)
                {
                    float v = ((j + 1f) / (Mathf.Min(4, cuts) + 1) * 2 - 1) * r * .7f;
                    for (float x = x0 + 1; x < root; x++)
                    {
                        a.Blend(Mathf.RoundToInt(x), Mathf.RoundToInt(cy + v), KitchenArt.Out, .85f);
                        a.Blend(Mathf.RoundToInt(x), Mathf.RoundToInt(cy + v + 1), MeatC, .8f);
                    }
                }
        }

        private static Color32 Casing(float sear, float even, float under)
        {
            float s = sear * (1 + under * (1 - even) * 1.6f) * (1 - (1 - even) * .5f * (1 - under));
            return s <= 1 ? Mix(RedC, SearC, Mathf.Clamp01(s) * .7f) : Mix(Mix(RedC, SearC, .7f), BurntC, Mathf.Clamp01((s - 1) / .7f));
        }

        private static void Capsule(PixelCanvas a, float xa, float xb, float cy, float r, float sear, float even, int seed)
        {
            for (int y = Mathf.FloorToInt(cy - r - 1); y <= cy + r + 1; y++)
            for (int x = Mathf.FloorToInt(xa - r - 1); x <= xb + r + 1; x++)
            {
                float px = Mathf.Clamp(x + .5f, xa, xb), d = Mathf.Sqrt(Sq(x + .5f - px) + Sq(y + .5f - cy));
                if (d > r + 1)
                    continue;
                if (d > r)
                {
                    a.Blend(x, y, KitchenArt.Out);
                    continue;
                }

                float v = (y + .5f - cy) / r;
                float under = Mathf.Clamp01(v * 1.4f);
                float patch = Vn(x / 2.2f + seed * 5, y / 1.6f) > .55f ? 1.25f : .85f;
                Color32 c = Casing(sear * patch, even, under);
                float light = .9f - v * .22f + (Mathf.Abs(v + .45f) < .14f ? .16f : 0);
                // A few wrinkles in the casing once it is well browned.
                if (sear > .9f && Mathf.Abs(Mathf.Sin(x * .9f + seed)) < .1f && Mathf.Abs(v) < .6f)
                    light -= .12f;
                a.Blend(x, y, DongpoArt.Shade(c, light, x, y));
            }
        }

        /// <summary>A dollop of ketchup: a glossy red mound with a curl on top.</summary>
        public static void Dollop(PixelCanvas a, float cx, float cy, float k = 1)
        {
            a.Ellipse(cx + 1, cy + 2, 9 * k, 4 * k, Rgba(0, 0, 0, .2f));
            a.Ellipse(cx, cy, 9 * k + 1, 5 * k + 1, KitchenArt.Out);
            a.Ellipse(cx, cy, 9 * k, 5 * k, Hex("#c8281a"));
            a.Ellipse(cx - 1, cy - 1.5f * k, 5 * k, 2.6f * k, Hex("#dc3a24"));
            a.FillRect(Mathf.Round(cx - 4 * k), Mathf.Round(cy - 3 * k), 3, 1, Hex("#ff9a80"));
        }

        /// <summary>Where sausage <c>i</c> of six sits in a pan or on a plate (two rows of three).</summary>
        public static Vector2 Spot(int i, float cx, float cy, float k) =>
            new Vector2(cx - 44 * k + (i % 3) * 40 * k + (i / 3) * 8 * k, cy - 9 * k + (i / 3) * 17 * k);
    }

    internal abstract class VsGame : PhaseGame
    {
        protected readonly VsState S;
        protected static readonly Vector2 PanC = GrArt.PanC, ClockAt = GrArt.ClockAt;
        private static PixelSprite board;

        protected VsGame(KitchenContext k, VsState s) : base(k) => S = s;
        protected override void Commit() => S.Changed?.Invoke();
        protected static PixelSprite Board => board ??= KitchenArt.CuttingBoard(284, 82);

        public static void Before(VsState s, int step)
        {
            if (step > 1 && s.Cuts <= 0)
                s.Cuts = 12;
            if (step > 2 && s.In <= 0)
                s.Oil = s.In = 1;
            if (step > 2 && s.Fire <= 0)
                s.Fire = 2;
            if (step > 3 && s.GrillMin <= 0)
            {
                s.Rolls = 4;
                s.GrillMin = 3.5f;
            }
        }

        /// <summary>All six, at the cut / browned state reached so far.</summary>
        protected void Six(PixelCanvas a, float cx, float cy, float k, float wobble = 0)
        {
            for (int i = 0; i < 6; i++)
            {
                Vector2 p = Sausage.Spot(i, cx, cy, k);
                Sausage.One(a, p.x, p.y + Mathf.Sin(wobble * Mathf.PI + i) * wobble * 2, k, S.CutsOf(i), S.Open, S.Brown, S.Even, i * 3 + Mathf.FloorToInt(S.Rolls) * 7);
            }
        }

        public static void Served(PixelCanvas a, VsState s, float cx, float cy)
        {
            EggplantArt.Plate(a, cx, cy, 64, 24);
            if (s.Cabbage > 0)
                FrArt.Cabbage(a, cx + 30, cy - 6, 22, 9, 54, 4);
            if (s.Plated > 0)
                for (int i = 0; i < 6; i++)
                {
                    Vector2 p = Sausage.Spot(i, cx - 10, cy, 1.05f);
                    Sausage.One(a, p.x, p.y, 1.05f, s.CutsOf(i), s.Open, s.Brown, s.Even, i * 3 + Mathf.FloorToInt(s.Rolls) * 7);
                }

            if (s.Ketchup > 0)
                Sausage.Dollop(a, cx + 40, cy + 12);
        }
    }

    // ====================================================================== 1. 칼집
    internal sealed class VsCutGame : VsGame
    {
        private const float Y = 118, K = 1.25f;

        public VsCutGame(KitchenContext k, VsState s) : base(k, s)
        {
            S.Reset();
            Add(new Phase
            {
                Key = "cut", Label = "끝에 칼집 내기", Max = 22, Lo = 12, Hi = 18, Zone = "12번(십자) ~ 18번(6갈래)", Sound = Sfx.Tap, Act = .22f,
                Set = v => S.Cuts = v,
                Text = v => $"{v:0}번 · " + (v < 12 ? $"{Mathf.FloorToInt(v / 2)}개 끝" : v < 18 ? "십자 칼집" : v <= 18 ? "6갈래 칼집" : "너무 갈라 부서져요"),
                Note = v => v < 12 ? "칼집이 없는 소시지가 남았어요" : "칼집을 너무 많이 내 다리가 끊어졌어요"
            });
        }

        protected override string Hint => "칼집 12번(십자) ~ 18번(6갈래)";
        protected override string GoodNote() => S.Cuts > 12 ? "6개 모두 끝에 6갈래 칼집을 냈어요" : "6개 모두 끝에 십자 칼집을 냈어요";
        public override void Skip() => S.Cuts = 12;

        private static float X(int i) => 58 + (i % 3) * 98 + (i / 3) * 0;
        private static float Yi(int i) => Y - 14 + (i / 3) * 30;

        public override void Art(PixelCanvas a)
        {
            a.Blit(Board, 18, 78);
            for (int i = 0; i < 6; i++)
                Sausage.One(a, X(i), Yi(i), K, S.CutsOf(i), 0, 0, 1, i * 3);
        }

        public override void ArtTop(PixelCanvas a)
        {
            if (Done || Is("cut") && S.Cuts >= 22)
                return;
            int n = Mathf.FloorToInt(S.Cuts);
            int i = n < 12 ? n / 2 : (n - 12) % 6;
            float lift = Acting ? Mathf.Sin(T * Mathf.PI) * 8 : 10;
            float x0 = X(i) - 17 * K;
            Knife(a, x0 + 8, Yi(i) - 2 - lift);
        }
    }

    // ====================================================================== 2. 기름 · 불 · 넣기
    internal sealed class VsPanGame : VsGame
    {
        private static readonly Vector2 BottleAt = new Vector2(288, 104), PlateAt = new Vector2(258, 150);

        public VsPanGame(KitchenContext k, VsState s) : base(k, s)
        {
            Before(S, 2);
            S.Oil = S.Fire = S.In = 0;
            Add(new Phase
            {
                Key = "oil", Label = "식용유 1작은술", Max = 3, Lo = 1, Hi = 1, Zone = "1작은술", Sound = Sfx.Pour, Act = .55f,
                Set = v => S.Oil = v, Text = v => v >= 1 ? $"{v:0}작은술" : "아직", Note = v => v < 1 ? "기름 없이 껍질이 팬에 붙었어요" : "기름이 많아 튀기듯 됐어요"
            });
            Add(GrArt.Fire(v => S.Fire = v, 2, "불이 약해 칼집이 안 벌어져요", "불이 세서 겉만 금방 타요"));
            Add(new Phase
            {
                Key = "in", Label = "소시지 넣기", Max = 3, Lo = 1, Hi = 1, Zone = "6개 한 번에", Sound = Sfx.Sizzle, Act = .6f,
                Set = v => S.In = v, Text = v => v >= 1 ? "넣었어요" : "아직", Note = v => v < 1 ? "넣지 않았어요" : "넣었다 뺐다 해 기름이 튀었어요"
            });
        }

        protected override string Hint => "기름 1 → 불 2칸 → 넣기 1";
        protected override string GoodNote() => $"기름 1작은술을 두르고 {GrArt.FireOf(S.Fire)}에 소시지 6개를 넣었어요";

        public override void Skip()
        {
            S.Oil = S.In = 1;
            S.Fire = 2;
        }

        public override void Art(PixelCanvas a)
        {
            GrArt.Stove(a, S.Fire, K.Time);
            GrArt.Oil(a, S.Oil > 0 ? .55f + .2f * Mathf.Min(2, S.Oil) : 0, S.Fire > 0 ? .4f : 0, K.Time);
            if (S.In >= 1)
            {
                Six(a, PanC.x, PanC.y, .8f);
                GrArt.Spits(a, PanC.x, PanC.y - 4, 80, .6f, K.Time, 3);
            }

            EggplantArt.Plate(a, PlateAt.x, PlateAt.y, 40, 15);
            if (S.In < 1 && !(Is("in") && Acting))
                Six(a, PlateAt.x + 4, PlateAt.y, .6f);
            if (!(Is("oil") && Acting))
                a.Blit(YukjeonArt.Bottle(4), BottleAt.x - 6, BottleAt.y - 20);
        }

        public override void ArtTop(PixelCanvas a)
        {
            if (Is("oil") && Acting)
            {
                float t = T, k = Mathf.Min(1, t * 1.6f);
                float x = Mathf.Lerp(BottleAt.x - 16, PanC.x + 10, k), y = Mathf.Lerp(BottleAt.y - 8, PanC.y - 8, k) - Mathf.Sin(k * Mathf.PI) * 18;
                DongpoArt.Spoon(a, x, y, Hex("#f0c040"), t > .65f ? 1 : 0);
                a.Blit(YukjeonArt.Bottle(4), BottleAt.x - 6, BottleAt.y - 20);
            }

            if (Is("in") && Acting)
            {
                float t = T, x = Mathf.Lerp(PlateAt.x + 4, PanC.x, t), y = Mathf.Lerp(PlateAt.y, PanC.y, t) - Mathf.Sin(t * Mathf.PI) * 22;
                float k = Mathf.Lerp(.6f, .8f, t);
                for (int i = 0; i < 6; i++)
                {
                    Vector2 p = Sausage.Spot(i, x, y, k);
                    Sausage.One(a, p.x, p.y, k, S.CutsOf(i), 0, 0, 1, i * 3);
                }

                a.Blit(HandDown, Mathf.Round(x - 8), Mathf.Round(y - 28));
            }

            if (Done || Acting)
                return;
            if (Is("oil") && S.Oil < 1)
                Arrow(a, BottleAt.x, BottleAt.y - 26);
            else if (Is("fire") && S.Fire < 2)
                Arrow(a, GrArt.KnobAt.x, GrArt.KnobAt.y - 14);
            else if (Is("in") && S.In < 1)
                Arrow(a, PlateAt.x, PlateAt.y - 18);
        }
    }

    // ====================================================================== 3. 굴리며 굽기
    internal sealed class VsGrillGame : VsGame
    {
        public VsGrillGame(KitchenContext k, VsState s) : base(k, s)
        {
            Before(S, 3);
            S.Rolls = S.GrillMin = 0;
            Add(new Phase
            {
                Key = "roll", Label = "젓가락으로 굴리기", Max = 9, Lo = 3, Hi = 6, Zone = "3~6번", Sound = Sfx.Sizzle, Act = .4f,
                Set = v => S.Rolls = v, Text = v => $"{v:0}번 · " + (v < 3 ? "한쪽만 닿아요" : v <= 6 ? "고르게 돌아가요" : "너무 굴려 칼집이 부서져요"),
                Note = v => v < 3 ? "덜 굴려 한쪽만 탔어요" : "너무 굴려 벌어지던 다리가 부서졌어요"
            });
            Add(new Phase
            {
                Key = "grill", Label = "굽기", Kind = PhaseKind.Timed, Max = 6, Lo = 3, Hi = 4, Rate = .4f, Zone = "3~4분", Sound = Sfx.Tick,
                Weight = 2, Shout = "문어 다리!", Set = v => S.GrillMin = v,
                Text = v => RmState.Mmss(v) + " · " + (v < 1.5f ? "아직 빨개요" : v < 3 ? "칼집이 벌어지기 시작해요" : v <= 4 ? "문어 다리처럼 벌어졌어요" : "껍질이 쭈글쭈글 타요"),
                Note = v => v < 3 ? "덜 구워 칼집이 다 안 벌어졌어요" : "너무 구워 껍질이 쭈글쭈글 탔어요"
            });
        }

        protected override string Hint => "굴리기 3~6 → 3~4분에 누르기";
        protected override string GoodNote() => $"{S.Rolls:0}번 굴려 {RmState.Mmss(S.GrillMin)} 구워 다리가 벌어졌어요";

        public override void Skip()
        {
            S.Rolls = 4;
            S.GrillMin = 3.5f;
        }

        public override void Art(PixelCanvas a)
        {
            GrArt.Stove(a, S.Fire, K.Time);
            GrArt.Oil(a, .75f, .6f, K.Time);
            float wob = Is("roll") && Acting ? Mathf.Sin(T * Mathf.PI) : 0;
            // During the rolls the pan is already cooking: show a little colour coming.
            float shown = S.GrillMin;
            if (!Reached("grill"))
                S.GrillMin = S.Rolls * .25f;
            Six(a, PanC.x, PanC.y, .8f, wob);
            S.GrillMin = shown;
            GrArt.Spits(a, PanC.x, PanC.y - 4, 90, .5f + S.Brown * .4f, K.Time, 5);
            if (Reached("grill"))
                TacoGame.Clock(a, ClockAt.x, ClockAt.y, S.GrillMin);
        }

        public override void ArtTop(PixelCanvas a)
        {
            if (Is("roll") && !Done)
            {
                float sw = Acting ? Mathf.Sin(T * Mathf.PI * 2) * 6 : 0;
                int i = Mathf.FloorToInt(S.Rolls) % 6;
                Vector2 p = Sausage.Spot(i, PanC.x, PanC.y, .8f);
                RamenArt.Chopsticks(a, p.x + 30 + sw, p.y - 34, p.x + 4 + sw, p.y - 2);
            }
        }
    }

    // ====================================================================== 4. 담기
    internal sealed class VsPlateGame : VsGame
    {
        private static readonly Vector2 PlateAt = new Vector2(226, 138), CabbageAt = new Vector2(292, 60), BottleAt = new Vector2(300, 158), OffHeat = new Vector2(76, 104);

        public VsPlateGame(KitchenContext k, VsState s) : base(k, s)
        {
            Before(S, 4);
            S.Plated = S.Cabbage = S.Ketchup = 0;
            Add(new Phase
            {
                Key = "plate", Label = "접시에 옮겨 담기", Max = 3, Lo = 1, Hi = 1, Zone = "1번", Sound = Sfx.Plop, Act = .7f,
                Set = v => S.Plated = v, Text = v => v >= 1 ? "담았어요" : "아직", Note = v => v < 1 ? "팬에 그대로 두었어요" : "여러 번 옮기다 다리가 떨어졌어요"
            });
            Add(new Phase
            {
                Key = "cabbage", Label = "잘게 썬 양배추 (선택)", Max = 3, Lo = 0, Hi = 1, Zone = "0~1번", Sound = Sfx.Plop, Act = .5f,
                Set = v => S.Cabbage = v, Text = v => v >= 1 ? "40g 곁들였어요" : "없이", Note = v => "양배추를 너무 많이 담아 소시지가 가려요"
            });
            Add(new Phase
            {
                Key = "ketchup", Label = "케첩 1큰술 (선택)", Max = 3, Lo = 0, Hi = 1, Zone = "0~1번", Sound = Sfx.Pour, Act = .5f,
                Set = v => S.Ketchup = v, Text = v => v >= 1 ? "곁들였어요" : "없이", Note = v => "케첩을 너무 많이 짜 접시가 흥건해요"
            });
        }

        protected override string Hint => "담기 1 → 양배추 0~1 → 케첩 0~1";
        protected override string GoodNote() => "문어 다리처럼 벌어진 소시지를 담았어요" + (S.Cabbage >= 1 || S.Ketchup >= 1 ? " · 곁들임" : "");
        public override void Skip() => S.Plated = 1;

        public override void Art(PixelCanvas a)
        {
            // The pan pulled off the heat to the left, the plate ready on the right.
            EggplantArt.Pan(a, OffHeat.x, OffHeat.y, 58, 23);
            EggplantArt.Oil(a, OffHeat.x, OffHeat.y, 58, 23, .6f, 0, K.Time);
            if (S.Plated < 1 && !(Is("plate") && Acting))
                Six(a, OffHeat.x, OffHeat.y, .74f);
            EggplantArt.Plate(a, PlateAt.x, PlateAt.y, 64, 25);
            if (S.Cabbage > 0)
                FrArt.Cabbage(a, PlateAt.x + 34, PlateAt.y - 12, 20, 7, 48, 4);
            if (S.Plated >= 1)
                Six(a, PlateAt.x - 6, PlateAt.y + 2, .8f);
            if (S.Ketchup > 0)
                Sausage.Dollop(a, PlateAt.x + 44, PlateAt.y + 14);
            SteelBowl(a, CabbageAt.x, CabbageAt.y, 22, 8, 9, c =>
            {
                if (S.Cabbage <= 0 && !(Is("cabbage") && Acting))
                    FrArt.Cabbage(c, CabbageAt.x, CabbageAt.y - 2, 15, 4, 30, 5);
            });
            if (!(Is("ketchup") && Acting))
                a.Blit(OrServeGame.Squeeze(true), BottleAt.x - 6, BottleAt.y - 26);
        }

        public override void ArtTop(PixelCanvas a)
        {
            if (Is("plate") && Acting)
            {
                float t = T, x = Mathf.Lerp(OffHeat.x, PlateAt.x - 6, t), y = Mathf.Lerp(OffHeat.y, PlateAt.y + 2, t) - Mathf.Sin(t * Mathf.PI) * 24;
                Six(a, x, y, Mathf.Lerp(.74f, .8f, t));
                RamenArt.Chopsticks(a, x + 40, y - 36, x + 12, y - 4);
            }

            if (Is("cabbage") && Acting)
            {
                float t = T, x = Mathf.Lerp(CabbageAt.x, PlateAt.x + 34, t), y = Mathf.Lerp(CabbageAt.y, PlateAt.y - 12, t) - Mathf.Sin(t * Mathf.PI) * 18;
                FrArt.Cabbage(a, x, y, 12, 4, 24, 5);
                a.Blit(HandDown, Mathf.Round(x - 8), Mathf.Round(y - 24));
            }

            if (Is("ketchup") && Acting)
            {
                Vector2 to = new Vector2(PlateAt.x + 44, PlateAt.y + 14);
                float r = -2.6f * Mathf.Sin(Mathf.Min(1, T * 1.5f) * Mathf.PI * .5f);
                a.BlitRotated(OrServeGame.Squeeze(true), to.x + 4, to.y - 22, r, -6, -24);
                if (T > .35f)
                    for (float y = to.y - 14; y < to.y; y++)
                        a.FillRect(Mathf.Round(to.x + 1), y, 2, 1, Hex("#c8281a"));
            }

            if (Done || Acting)
                return;
            if (Is("plate") && S.Plated < 1)
                Arrow(a, OffHeat.x, OffHeat.y - 26);
        }
    }
}
