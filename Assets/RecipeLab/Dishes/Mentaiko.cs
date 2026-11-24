using System;
using UnityEngine;
using static FantasyClinaryArk.Px;

namespace FantasyClinaryArk
{
    /// <summary>
    /// C08 08화 · 명란젓 구이 (심야식당 재현 레시피). Source: 명란젓 1~2줄(70g)의 겉 물기를 키친타월로 살짝; 기름을 아주 얇게 바른 팬에
    /// 약불로 6~8분 돌려가며 속까지, 두꺼우면 뚜껑; 노릇한 명란을 한입 크기로 썰어 따뜻한 밥 1공기와 담고 레몬즙 약간(선택).
    /// Decided here (원문에 없어 정한 값): 2줄, 물기 2~3번 톡톡, 기름 묻힌 키친타월로 1번 닦아 바르기, 약불 = 4칸 중 1칸, 돌리기 3~5번,
    /// 뚜껑 0~1번, 한입 크기 = 줄마다 2~3번(모두 4~6번) 썰기, 레몬 0~1번.
    /// </summary>
    internal sealed class MtState
    {
        public float Pat = 2, Oil = 1, Fire = 1, In = 2, Turns = 4, Lid = 0, CookMin = 7, Cut = 5, Rice = 1, Plated = 1, Lemon = 1;
        public Action Changed;

        /// <summary>The golden outside: 1 = 7 minutes on 약불; a stronger flame browns it faster than the inside cooks.</summary>
        public float Sear => CookMin / 7f * GrArt.HeatOf(Fire) / .7f;

        /// <summary>How far the inside is cooked: 1 = cooked through (6분 30초 on 약불, a little sooner with the lid on).</summary>
        public float Done => CookMin / 6.5f * (Lid >= 1 ? 1.12f : 1) * Mathf.Min(1.2f, GrArt.HeatOf(Fire) / .7f);

        public float Even => Mathf.Clamp01(Turns / 3f);

        public void Reset()
        {
            Pat = Oil = Fire = In = Turns = Lid = CookMin = Cut = Rice = Plated = Lemon = 0;
            Changed?.Invoke();
        }

        public string Summary() => $"{GrArt.FireOf(Fire)} · {Turns:0}번 돌려 {RmState.Mmss(CookMin)}" + (Lid >= 1 ? " · 뚜껑" : "");
    }

    internal static class Mentaiko
    {
        public static readonly Color32 RawC = Hex("#e2646c"), VeinC = Hex("#b83a48"), CookedC = Hex("#eeb49a"), SearC = Hex("#c06a30"), GrainC = Hex("#f6c8b8");

        public static PotatoKitchen.CustomCourse Course(Recipe recipe)
        {
            var s = new MtState();
            var course = new PotatoKitchen.CustomCourse
            {
                Dish = "명란젓 구이",
                Stage = recipe.Id,
                FinishLabel = "완성된 명란젓 구이 보기",
                GoodLine = "겉은 노릇하고 속은 톡톡 터지는 알갱이! 따뜻한 밥 한 숟갈에 한 점… 이거면 밥 두 공기야.",
                BadLine = "음… 속이 덜 익어 빨갛거나 겉이 탔어. 약불에서 돌려 가며 6~8분 천천히 구워 봐!",
            };
            s.Changed = () => course.Measure = s.Summary();
            course.Reset = s.Reset;
            course.DrawResult = (art, k) =>
            {
                MtGame.Served(art, s, 150, 104);
                k.Parts.Draw(art);
            };
            course.Steps = new[]
            {
                new PotatoKitchen.StepDef
                {
                    Name = "물기 닦고 팬에 기름 얇게", Time = 35, Stove = true, Demo = PotatoKitchen.Demo.Tap,
                    Make = k => new MtPrepGame(k, s),
                    Desc = "명란젓 2줄의 겉 물기를 키친타월로 2~3번 살짝 톡톡 닦고, 기름 묻힌 키친타월로 팬을 1번 얇게 닦은 뒤 약불(4칸 중 1칸)을 켜요.",
                    Hint = "물기 2~3 → 기름 1 → 약불 1칸", Clue = "1 · 겉 물기를 살짝 / 2 · 기름을 아주 얇게 바른 팬에 약불"
                },
                new PotatoKitchen.StepDef
                {
                    Name = "약불에 6~8분 돌려가며 굽기", Time = 45, Stove = true, Demo = PotatoKitchen.Demo.Tap,
                    Make = k => new MtCookGame(k, s),
                    Desc = "명란 2줄을 올리고 3~5번 돌려 가며 익혀요. 두꺼우면 뚜껑을 덮어도 돼요(선택). 속까지 익는 6~8분에 눌러요.",
                    Hint = "올리기 2 → 돌리기 3~5 → 뚜껑 0~1 → 6~8분에 누르기", Clue = "2 · 6~8분 돌려가며 속까지, 두꺼우면 뚜껑"
                },
                new PotatoKitchen.StepDef
                {
                    Name = "한입 크기로 썰어 밥과 담기", Time = 40, Demo = PotatoKitchen.Demo.Tap,
                    Make = k => new MtServeGame(k, s),
                    Desc = "노릇한 명란을 줄마다 2~3번(모두 4~6번) 썰어 한입 크기로 만들고, 따뜻한 밥 1공기와 함께 담아요. 원하면 레몬즙을 약간.",
                    Hint = "썰기 4~6 → 밥 1 → 담기 1 → 레몬 0~1", Clue = "3 · 한입 크기로 썰어 밥과 함께, 레몬즙은 원하면"
                }
            };
            course.Measure = s.Summary();
            return course;
        }

        /// <summary>The half-width of a roe sac at <paramref name="u"/> (-1 to 1 along it): plump in the middle, tapering to both ends.</summary>
        private static float Half(float u) => Mathf.Pow(Mathf.Max(0, 1 - u * u), .55f);

        /// <summary>
        /// One sac of 명란 lying along <paramref name="ang"/>, gently curved: raw it is glossy deep pink with fine red veins and
        /// grain speckles; cooking turns the skin pale salmon, and where it touched the pan it goes golden (unevenly if it was
        /// not turned). <paramref name="cuts"/> slice lines show the cooked (pale) or raw (red) inside.
        /// </summary>
        public static void Roe(PixelCanvas a, float cx, float cy, float len, float w, float cook, float sear, float even, int seed, float ang = 0, int cuts = 0, float done = 0)
        {
            float ca = Mathf.Cos(ang), sa = Mathf.Sin(ang), curve = .35f;
            int ext = Mathf.CeilToInt(len + 2);
            for (int y = Mathf.FloorToInt(cy - ext); y <= cy + ext; y++)
            for (int x = Mathf.FloorToInt(cx - ext); x <= cx + ext; x++)
            {
                float dx = x + .5f - cx, dy = y + .5f - cy;
                float u = (dx * ca + dy * sa) / len, vy = -dx * sa + dy * ca;
                if (Mathf.Abs(u) > 1.02f)
                    continue;
                float mid = (1 - u * u) * w * curve, hw = w * Half(u);
                float v = (vy + mid) / Mathf.Max(.5f, hw);
                if (Mathf.Abs(v) > 1 + 1.2f / Mathf.Max(1, hw))
                    continue;
                if (Mathf.Abs(v) > 1 || hw < 1)
                {
                    a.Blend(x, y, KitchenArt.Out);
                    continue;
                }

                Color32 c = Mix(RawC, CookedC, Mathf.Clamp01(cook));
                if (cook < .7f && Mathf.Abs(Mathf.Sin(u * 11 + v * 2 + seed)) < .08f)
                    c = Mix(c, VeinC, .6f * (1 - cook));
                if (Hash(x * 3 + seed, y * 7) < .18f)
                    c = Mix(c, GrainC, .35f);
                // Golden where it lay on the pan: the underside, or everywhere if turned enough.
                float touch = v > .1f ? 1 : even;
                bool patch = Vn(x / 2.5f + seed, y / 2f) > .5f;
                float s = sear * touch;
                if (s > .2f)
                    c = Mix(c, s <= 1.1f ? SearC : Mix(SearC, Hex("#4a2414"), Mathf.Clamp01(s - 1.1f)), Mathf.Clamp01(s * (patch ? .85f : .3f)));
                float light = .9f - v * .16f + (Mathf.Abs(v + .5f) < .14f && Mathf.Abs(u) < .7f ? .14f * (1 - cook * .6f) : 0);
                a.Blend(x, y, DongpoArt.Shade(c, light, x, y));
            }

            for (int j = 0; j < cuts; j++)
            {
                float u = -1 + 2f * (j + 1) / (Mathf.Max(3, cuts) + 1);
                float mid = (1 - u * u) * w * curve, hw = w * Half(u) * .88f;
                for (float t = -hw; t <= hw; t += .5f)
                {
                    float px = cx + ca * u * len - sa * (t - mid), py = cy + sa * u * len + ca * (t - mid);
                    a.Blend(Mathf.RoundToInt(px), Mathf.RoundToInt(py), KitchenArt.Out, .9f);
                    float core = 1 - Mathf.Abs(t) / Mathf.Max(1, hw);
                    a.Blend(Mathf.RoundToInt(px + ca), Mathf.RoundToInt(py + sa), Inside(done, core, Mathf.RoundToInt(px), Mathf.RoundToInt(py)));
                }
            }
        }

        /// <summary>The cut face: pale pinkish beige grains where cooked, deep red where still raw (the core goes last).</summary>
        private static Color32 Inside(float done, float core, int x, int y)
        {
            float cooked = Mathf.Clamp01((done - core * .6f) * 2.2f);
            Color32 c = Mix(Hex("#c8303e"), Hex("#f2a88e"), cooked);
            float g = Hash(x * 5, y * 3);
            return g < .28f ? Mix(c, Hex("#fff0e0"), .35f) : g > .85f ? Mix(c, Hex("#b8505a"), .3f) : c;
        }

        /// <summary>A white rice paddle stuck in the rice, its handle leaning up to the right.</summary>
        public static void Paddle(PixelCanvas a, float x, float y)
        {
            for (int t = 0; t < 22; t++)
            {
                float px = x + t * .55f, py = y - t;
                float w = t < 9 ? 4.5f - Mathf.Abs(t - 4.5f) * .25f : 1.6f;
                a.FillRect(Mathf.Round(px - w - 1), Mathf.Round(py), Mathf.Round(w * 2 + 2), 1, KitchenArt.Out);
            }

            for (int t = 0; t < 21; t++)
            {
                float px = x + t * .55f, py = y - t;
                float w = t < 9 ? 4.5f - Mathf.Abs(t - 4.5f) * .25f : 1.6f;
                a.FillRect(Mathf.Round(px - w), Mathf.Round(py), Mathf.Round(w * 2), 1, Hex("#f4f2ec"));
                a.FillRect(Mathf.Round(px - w), Mathf.Round(py), 1, 1, Hex("#d8d4cc"));
            }
        }

        /// <summary>A bite-sized piece standing cut face up: the golden rim round a disc of grains.</summary>
        public static void Bite(PixelCanvas a, float cx, float cy, float r, float sear, float done, int seed)
        {
            a.Ellipse(cx + 1, cy + r * .7f + 1, r, r * .35f, Rgba(0, 0, 0, .25f));
            // The side of the piece (its skin) under the face.
            for (int y = 0; y < 3; y++)
                a.Ellipse(cx, cy + 2 - y * .7f, r + .5f, r * .7f + .5f, y == 0 ? KitchenArt.Out : Mix(CookedC, SearC, Mathf.Clamp01(sear * .7f)));
            for (int y = Mathf.FloorToInt(cy - r); y <= cy + r; y++)
            for (int x = Mathf.FloorToInt(cx - r - 1); x <= cx + r + 1; x++)
            {
                float u = (x + .5f - cx) / r, v = (y + .5f - cy) / (r * .7f);
                float e = u * u + v * v;
                if (e > 1.15f)
                    continue;
                if (e > 1)
                {
                    a.Blend(x, y, KitchenArt.Out);
                    continue;
                }

                Color32 c = e > .62f ? Mix(CookedC, SearC, Mathf.Clamp01(sear * .9f)) : Inside(done, 1 - Mathf.Sqrt(e / .62f), x + seed, y);
                a.Blend(x, y, DongpoArt.Shade(c, .9f - v * .08f, x, y));
            }
        }
    }

    internal abstract class MtGame : PhaseGame
    {
        protected readonly MtState S;
        protected static readonly Vector2 PanC = GrArt.PanC, ClockAt = GrArt.ClockAt;
        private static PixelSprite smallBoard;

        protected MtGame(KitchenContext k, MtState s) : base(k) => S = s;
        protected override void Commit() => S.Changed?.Invoke();
        protected static PixelSprite SmallBoard => smallBoard ??= KitchenArt.CuttingBoard(96, 50);

        public static void Before(MtState s, int step)
        {
            if (step > 1 && s.Fire <= 0)
            {
                s.Pat = 2;
                s.Oil = s.Fire = 1;
            }

            if (step > 2 && s.CookMin <= 0)
            {
                s.In = 2;
                s.Turns = 4;
                s.CookMin = 7;
            }
        }

        /// <summary>Where roe <c>i</c> of two lies in the pan.</summary>
        protected static Vector2 InPan(int i) => new Vector2(PanC.x - 6 + i * 10, PanC.y - 10 + i * 19);

        protected void Two(PixelCanvas a, float cx, float cy, float k, int cuts = 0)
        {
            for (int i = 0; i < 2; i++)
                Mentaiko.Roe(a, cx + i * 6 * k, cy + i * 15 * k, 30 * k, 7.5f * k, Mathf.Clamp01(S.Done * .9f), S.Sear, S.Even, i * 5 + Mathf.FloorToInt(S.Turns) * 3, -.04f + i * .08f, cuts, S.Done);
        }

        /// <summary>Where bite <c>j</c> lies on the side dish.</summary>
        protected static Vector2 BiteAt(int j, int n, float cx, float cy, float k) =>
            new Vector2(cx + (j - (n - 1) / 2f) * 8 * k, cy + (j % 2) * 1.5f * k - 1);

        public static void Served(PixelCanvas a, MtState s, float cx, float cy)
        {
            // The rice bowl on the left, the bites on a small dish on the right with the lemon.
            SpamMayoArt.Bowl(a, cx - 52, cy - 6, 40, 14, 26);
            SpamMayoArt.Rice(a, cx - 52, cy - 6, 40, 14, s.Rice);
            EggplantArt.Plate(a, cx + 44, cy + 10, 54, 20);
            if (s.Plated > 0)
            {
                int n = Mathf.Min(8, Mathf.FloorToInt(s.Cut) + 2);
                for (int j = 0; j < n; j++)
                {
                    Vector2 p = BiteAt(j, n, cx + 44, cy + 8, 1.4f);
                    Mentaiko.Bite(a, p.x, p.y, 9, s.Sear, s.Done, j);
                }
            }

            if (s.Lemon > 0)
                FrArt.Lemon(a, cx + 84, cy + 18);
        }
    }

    // ====================================================================== 1. 물기 · 기름 · 약불
    internal sealed class MtPrepGame : MtGame
    {
        private static readonly Vector2 BoardAt = new Vector2(220, 50), RoeAt = new Vector2(266, 68), TowelAt = new Vector2(282, 148), BottleAt = new Vector2(240, 150);

        public MtPrepGame(KitchenContext k, MtState s) : base(k, s)
        {
            S.Reset();
            Add(new Phase
            {
                Key = "pat", Label = "키친타월로 톡톡", Max = 6, Lo = 2, Hi = 3, Zone = "2~3번", Sound = Sfx.Tap, Act = .35f,
                Set = v => S.Pat = v, Text = v => $"{v:0}번 · " + (v < 2 ? "물기가 남았어요" : v <= 3 ? "겉이 보송해요" : "막이 찢어지려 해요"),
                Note = v => v < 2 ? "물기가 남아 기름이 튀고 팬에 붙어요" : "세게 닦아 얇은 막이 찢어졌어요"
            });
            Add(new Phase
            {
                Key = "oil", Label = "기름 묻힌 타월로 팬 닦기", Max = 3, Lo = 1, Hi = 1, Zone = "아주 얇게 1번", Sound = Sfx.Tap, Act = .7f,
                Set = v => S.Oil = v, Text = v => v >= 1 ? (v > 1 ? "기름이 많아요" : "얇게 발랐어요") : "아직", Note = v => v < 1 ? "기름 없이 명란이 팬에 붙었어요" : "기름이 많아 튀기듯 됐어요"
            });
            Add(GrArt.Fire(v => S.Fire = v, 1, "불을 켜지 않았어요", "불이 세서 겉만 타고 속은 차가워요"));
        }

        protected override string Hint => "물기 2~3 → 기름 1 → 약불 1칸";
        protected override string GoodNote() => $"명란 겉 물기를 {S.Pat:0}번 닦고 팬에 기름을 얇게 발라 {GrArt.FireOf(S.Fire)}을 켰어요";

        public override void Skip()
        {
            S.Pat = 2;
            S.Oil = S.Fire = 1;
        }

        public override void Art(PixelCanvas a)
        {
            GrArt.Stove(a, S.Fire, K.Time);
            GrArt.Oil(a, S.Oil > 0 ? .35f + .25f * Mathf.Min(2, S.Oil) : 0, S.Fire > 0 ? .3f : 0, K.Time);
            a.Blit(SmallBoard, BoardAt.x, BoardAt.y);
            Two(a, RoeAt.x - 2, RoeAt.y, .95f);
            // Wet sheen on the raw roe until it has been patted.
            float wet = 1 - Mathf.Clamp01(S.Pat / 2f);
            for (int i = 0; i < 2 && wet > 0; i++)
            for (int j = 0; j < 5; j++)
                a.FillRect(Mathf.Round(RoeAt.x - 20 + j * 9 + i * 6), Mathf.Round(RoeAt.y - 4 + i * 14 + (j % 2)), 2, 1, Hex("#ffffff"), .8f * wet);
            if (!(Is("oil") && Acting))
                a.Blit(YukjeonArt.Bottle(4), BottleAt.x - 6, BottleAt.y - 20);
            if (!(Is("pat") && Acting) && !(Is("oil") && Acting))
                FrArt.Towel(a, TowelAt.x, TowelAt.y, 30, 22, Mathf.Clamp01(S.Pat / 3f) * .7f + (S.Oil > 0 ? .2f : 0));
        }

        public override void ArtTop(PixelCanvas a)
        {
            if (Is("pat") && Acting)
            {
                int i = Mathf.FloorToInt(S.Pat) % 2;
                float x = RoeAt.x + 4 + i * 6, y = RoeAt.y + i * 14;
                FrArt.Towel(a, x, y - 2 + Mathf.Sin(T * Mathf.PI) * -3, 34, 14, .4f);
                a.Blit(HandDown, Mathf.Round(x - 8), Mathf.Round(y - 26 + Mathf.Sin(T * Mathf.PI) * 4));
            }

            if (Is("oil") && Acting)
            {
                // The oiled towel wiped round the pan.
                float ang = T * Mathf.PI * 2.2f, x = PanC.x + Mathf.Cos(ang) * 34, y = PanC.y + Mathf.Sin(ang) * 11;
                FrArt.Towel(a, x, y, 20, 14, .6f);
                a.Blit(HandDown, Mathf.Round(x - 8), Mathf.Round(y - 24));
            }

            if (Done || Acting)
                return;
            if (Is("pat") && S.Pat < 1)
                Arrow(a, TowelAt.x, TowelAt.y - 16);
            else if (Is("oil") && S.Oil < 1)
                Arrow(a, BottleAt.x, BottleAt.y - 26);
            else if (Is("fire") && S.Fire < 1)
                Arrow(a, GrArt.KnobAt.x, GrArt.KnobAt.y - 14);
        }
    }

    // ====================================================================== 2. 굽기
    internal sealed class MtCookGame : MtGame
    {
        private static readonly Vector2 BoardAt = new Vector2(220, 50), RoeAt = new Vector2(266, 68), LidAt = new Vector2(276, 154);

        public MtCookGame(KitchenContext k, MtState s) : base(k, s)
        {
            Before(S, 2);
            S.In = S.Turns = S.Lid = S.CookMin = 0;
            Add(new Phase
            {
                Key = "in", Label = "팬에 올리기", Max = 4, Lo = 2, Hi = 2, Zone = "2줄", Sound = Sfx.Sizzle, Act = .5f,
                Set = v => S.In = v, Text = v => $"{Mathf.Min(2, v):0} / 2줄", Note = v => v < 2 ? "한 줄을 빼먹었어요" : "옮기다 막이 찢어졌어요"
            });
            Add(new Phase
            {
                Key = "turn", Label = "돌려 가며 굽기", Max = 8, Lo = 3, Hi = 5, Zone = "3~5번", Sound = Sfx.Sizzle, Act = .4f,
                Set = v => S.Turns = v, Text = v => $"{v:0}번 · " + (v < 3 ? "한쪽만 닿아요" : v <= 5 ? "고르게 돌았어요" : "너무 굴려 막이 터져요"),
                Note = v => v < 3 ? "덜 돌려 한쪽만 타고 위는 덜 익어요" : "너무 자주 굴려 막이 터지고 알이 흘렀어요"
            });
            Add(new Phase
            {
                Key = "lid", Label = "뚜껑 (두꺼우면, 선택)", Max = 3, Lo = 0, Hi = 1, Zone = "0~1번", Sound = Sfx.Tap, Act = .5f,
                Set = v => S.Lid = v, Text = v => v >= 1 ? "덮었어요" : "덮지 않고", Note = v => "뚜껑을 여닫아 김이 다 빠졌어요"
            });
            Add(new Phase
            {
                Key = "cook", Label = "속까지 익히기", Kind = PhaseKind.Timed, Max = 11, Lo = 6, Hi = 8, Rate = .7f, Zone = "6~8분", Sound = Sfx.Tick,
                Weight = 2, Shout = "속까지 익었어요!", Set = v => S.CookMin = v,
                Text = v => RmState.Mmss(v) + " · " + (v < 3 ? "겉이 하얘지기 시작해요" : v < 6 ? "속은 아직 빨개요" : v <= 8 ? "노릇하고 속까지 익었어요" : "말라서 퍽퍽해요"),
                Note = v => v < 6 ? "덜 구워 속이 날것이에요" : "너무 구워 알이 말라 퍽퍽해요"
            });
        }

        protected override string Hint => "올리기 2 → 돌리기 3~5 → 뚜껑 0~1 → 6~8분에 누르기";
        protected override string GoodNote() => $"{GrArt.FireOf(S.Fire)}에 {S.Turns:0}번 돌려 {RmState.Mmss(S.CookMin)} 속까지 구웠어요";

        public override void Skip()
        {
            S.In = 2;
            S.Turns = 4;
            S.CookMin = 7;
        }

        public override void Art(PixelCanvas a)
        {
            GrArt.Stove(a, S.Fire, K.Time);
            GrArt.Oil(a, .5f, .5f, K.Time);
            float shown = S.CookMin;
            if (!Reached("cook"))
                S.CookMin = S.Turns * .5f;
            int n = Mathf.Min(2, Mathf.FloorToInt(S.In));
            float wob = Is("turn") && Acting ? Mathf.Sin(T * Mathf.PI) * 2 : 0;
            for (int i = 0; i < n; i++)
            {
                Vector2 p = InPan(i);
                Mentaiko.Roe(a, p.x, p.y + wob, 34, 8.5f, Mathf.Clamp01(S.Done * .9f), S.Sear, S.Even, i * 5 + Mathf.FloorToInt(S.Turns) * 3, -.04f + i * .08f);
                GrArt.Spits(a, p.x, p.y - 4, 50, .3f, K.Time, i + 3);
            }

            S.CookMin = shown;
            a.Blit(SmallBoard, BoardAt.x, BoardAt.y);
            for (int i = n + (Is("in") && Acting ? 1 : 0); i < 2; i++)
                Mentaiko.Roe(a, RoeAt.x - 2 + i * 6, RoeAt.y + i * 14, 28, 7, 0, 0, 1, i * 5, -.04f + i * .08f);
            if (Reached("cook"))
                TacoGame.Clock(a, ClockAt.x, ClockAt.y, S.CookMin);
            if (S.Lid < 1 && !(Is("lid") && Acting))
                KdGame.Lid(a, LidAt.x, LidAt.y, 22, 8, 0, K.Time);
        }

        public override void ArtTop(PixelCanvas a)
        {
            if (Is("in") && Acting)
            {
                int i = Mathf.FloorToInt(S.In);
                Vector2 to = InPan(Mathf.Min(1, i));
                float t = T, x = Mathf.Lerp(RoeAt.x - 2 + i * 6, to.x, t), y = Mathf.Lerp(RoeAt.y + i * 14, to.y, t) - Mathf.Sin(t * Mathf.PI) * 22;
                Mentaiko.Roe(a, x, y, Mathf.Lerp(28, 34, t), Mathf.Lerp(7, 8.5f, t), 0, 0, 1, i * 5, 0);
                RamenArt.Chopsticks(a, x + 28, y - 30, x + 6, y - 2);
            }

            if (Is("turn") && !Done)
            {
                Vector2 p = InPan(Mathf.FloorToInt(S.Turns) % 2);
                float sw = Acting ? Mathf.Sin(T * Mathf.PI * 2) * 6 : 0;
                RamenArt.Chopsticks(a, p.x + 30 + sw, p.y - 32, p.x + 6 + sw, p.y - 2);
            }

            if (S.Lid >= 1 || Is("lid") && Acting)
            {
                float t = Is("lid") && Acting ? T : 1;
                float x = Mathf.Lerp(LidAt.x, PanC.x, t), y = Mathf.Lerp(LidAt.y, PanC.y, t) - Mathf.Sin(t * Mathf.PI) * 26;
                KdGame.Lid(a, x, y, Mathf.Lerp(22, GrArt.PanRx - 2, t), Mathf.Lerp(8, GrArt.PanRy - 1, t), Reached("cook") ? Mathf.Clamp01(S.CookMin / 5) : 0, K.Time);
            }

            if (Done || Acting)
                return;
            if (Is("in") && S.In < 2)
                Arrow(a, RoeAt.x, RoeAt.y - 16);
            else if (Is("lid") && S.Lid < 1)
                Arrow(a, LidAt.x, LidAt.y - 22);
        }
    }

    // ====================================================================== 3. 썰어 담기
    internal sealed class MtServeGame : MtGame
    {
        private static readonly Vector2 BoardAt = new Vector2(24, 76), RoeAt = new Vector2(82, 92), BowlAt = new Vector2(196, 104), DishAt = new Vector2(150, 152),
            CookerAt = new Vector2(276, 104), LemonAt = new Vector2(276, 158);

        public MtServeGame(KitchenContext k, MtState s) : base(k, s)
        {
            Before(S, 3);
            S.Cut = S.Rice = S.Plated = S.Lemon = 0;
            Add(new Phase
            {
                Key = "cut", Label = "한입 크기로 썰기", Max = 9, Lo = 4, Hi = 6, Zone = "4~6번", Sound = Sfx.Tap, Act = .3f,
                Set = v => S.Cut = v, Text = v => $"{v:0}번 · {Mathf.Min(10, v + 2):0}조각" + (v < 4 ? " · 아직 커요" : v > 6 ? " · 부서져요" : ""),
                Note = v => v < 4 ? "조각이 커서 한입에 안 들어가요" : "너무 잘게 썰어 알이 다 부서졌어요"
            });
            Add(new Phase
            {
                Key = "rice", Label = "따뜻한 밥 1공기", Max = 3, Lo = 1, Hi = 1, Zone = "1공기", Sound = Sfx.Plop, Act = .6f,
                Set = v => S.Rice = v, Text = v => v >= 1 ? "담았어요" : "아직", Note = v => v < 1 ? "밥을 담지 않았어요" : "밥을 너무 많이 담았어요"
            });
            Add(new Phase
            {
                Key = "place", Label = "명란 담기", Max = 3, Lo = 1, Hi = 1, Zone = "1번", Sound = Sfx.Plop, Act = .6f,
                Set = v => S.Plated = v, Text = v => v >= 1 ? "담았어요" : "아직", Note = v => v < 1 ? "명란을 담지 않았어요" : "여러 번 옮기다 부서졌어요"
            });
            Add(new Phase
            {
                Key = "lemon", Label = "레몬즙 약간 (선택)", Max = 3, Lo = 0, Hi = 1, Zone = "0~1번", Sound = Sfx.Drip, Act = .55f,
                Set = v => S.Lemon = v, Text = v => v >= 1 ? "뿌렸어요" : "없이", Note = v => "레몬즙이 많아 명란 맛을 덮어요"
            });
        }

        protected override string Hint => "썰기 4~6 → 밥 1 → 담기 1 → 레몬 0~1";
        protected override string GoodNote() => S.Done >= .92f ? "속까지 익은 명란을 한입 크기로 썰어 밥과 담았어요" : "담았지만 명란 속이 덜 익었어요";

        public override void Skip()
        {
            S.Cut = 5;
            S.Rice = S.Plated = 1;
        }

        /// <summary>The first sac takes the first three cuts, the second the next; any further cut chops the pieces smaller.</summary>
        private int CutsOn(int i) => i == 0 ? Mathf.Min(3, Mathf.FloorToInt(S.Cut)) : Mathf.Clamp(Mathf.FloorToInt(S.Cut) - 3, 0, 3);

        public override void Art(PixelCanvas a)
        {
            a.Blit(KitchenArt.CuttingBoard(140, 56), BoardAt.x, BoardAt.y);
            if (S.Plated < 1 && !(Is("place") && Acting))
                for (int i = 0; i < 2; i++)
                    Mentaiko.Roe(a, RoeAt.x + i * 6, RoeAt.y + i * 18, 40, 9.5f, Mathf.Clamp01(S.Done * .9f), S.Sear, S.Even, i * 5 + 12, -.04f + i * .08f, CutsOn(i), S.Done);
            SpamMayoArt.Bowl(a, BowlAt.x, BowlAt.y, 30, 11, 20);
            SpamMayoArt.Rice(a, BowlAt.x, BowlAt.y, 30, 11, S.Rice);
            EggplantArt.Plate(a, DishAt.x, DishAt.y, 36, 13);
            if (S.Plated >= 1)
                Bites(a, DishAt.x - 2, DishAt.y, 1);
            if (S.Lemon >= 1)
                for (int i = 0; i < 4; i++)
                    a.FillRect(Mathf.Round(DishAt.x - 12 + i * 8), Mathf.Round(DishAt.y - 6 + (i % 2) * 3), 1, 1, Hex("#fff8a0"));
            // The rice pot: a covered cooker bowl with the paddle.
            SteelBowl(a, CookerAt.x, CookerAt.y, 30, 11, 16, c =>
            {
                for (int yy = -6; yy <= 4; yy++)
                for (int xx = -26; xx <= 26; xx++)
                    if (Sq(xx / 26f) + Sq(yy / 8f) < 1)
                        c.Blend(Mathf.RoundToInt(CookerAt.x + xx), Mathf.RoundToInt(CookerAt.y - 2 + yy), Sh(FriedRiceArt.Rice, .92f - (Hash((xx + 40) >> 1, yy + 9) < .25f ? .16f : 0) - yy * .02f, xx, yy));
            });
            Mentaiko.Paddle(a, CookerAt.x + 10, CookerAt.y - 8);
            if (!(Is("lemon") && Acting))
                FrArt.Lemon(a, LemonAt.x, LemonAt.y);
        }

        private void Bites(PixelCanvas a, float cx, float cy, float k)
        {
            int n = Mathf.Min(8, Mathf.FloorToInt(S.Cut) + 2);
            for (int j = 0; j < n; j++)
            {
                Vector2 p = BiteAt(j, n, cx, cy, k);
                Mentaiko.Bite(a, p.x, p.y, 6.5f * k, S.Sear, S.Done, j);
            }
        }

        public override void ArtTop(PixelCanvas a)
        {
            if (Is("cut") && !Done)
            {
                int n = Mathf.FloorToInt(S.Cut), i = n < 3 ? 0 : 1, j = Mathf.Min(2, n % 3);
                float u = -1 + 2f * (j + 1) / 4;
                float lift = Acting ? Mathf.Sin(T * Mathf.PI) * 8 : 10;
                Knife(a, RoeAt.x + i * 6 + u * 40 + 4, RoeAt.y + i * 18 - 6 - lift);
            }

            if (Is("rice") && Acting)
            {
                float t = T, x = Mathf.Lerp(CookerAt.x, BowlAt.x, t), y = Mathf.Lerp(CookerAt.y - 4, BowlAt.y - 2, t) - Mathf.Sin(t * Mathf.PI) * 24;
                for (int yy = -4; yy <= 4; yy++)
                for (int xx = -9; xx <= 9; xx++)
                    if (Sq(xx / 9f) + Sq(yy / 4f) < 1)
                        a.Blend(Mathf.RoundToInt(x + xx), Mathf.RoundToInt(y + yy), Sh(FriedRiceArt.Rice, .9f - (Hash((xx + 20) >> 1, yy + 9) < .25f ? .16f : 0) - yy * .02f, xx, yy));
                a.Blit(HandDown, Mathf.Round(x - 8), Mathf.Round(y - 24));
            }

            if (Is("place") && Acting)
            {
                float t = T, x = Mathf.Lerp(RoeAt.x + 3, DishAt.x - 2, t), y = Mathf.Lerp(RoeAt.y + 9, DishAt.y, t) - Mathf.Sin(t * Mathf.PI) * 24;
                Bites(a, x, y, 1);
                a.Blit(HandDown, Mathf.Round(x - 8), Mathf.Round(y - 26));
            }

            if (Is("lemon") && Acting)
            {
                float x = DishAt.x + 4, y = DishAt.y - 26 + Mathf.Sin(T * Mathf.PI) * 2;
                FrArt.Lemon(a, x, y);
                a.Blit(HandDown, Mathf.Round(x - 8), Mathf.Round(y - 22));
                if (T > .3f)
                    for (int d = 0; d < 3; d++)
                        a.FillRect(Mathf.Round(x - 4 + d * 4), Mathf.Round(y + 4 + Mathf.Repeat(K.Time * 30 + d * 4, 18)), 1, 2, Hex("#fff4a0"));
            }

            if (Done || Acting)
                return;
            if (Is("rice") && S.Rice < 1)
                Arrow(a, CookerAt.x, CookerAt.y - 18);
            else if (Is("place") && S.Plated < 1)
                Arrow(a, RoeAt.x, RoeAt.y - 18);
            else if (Is("lemon") && S.Lemon < 1)
                Arrow(a, LemonAt.x, LemonAt.y - 14);
        }
    }
}
