using System;
using UnityEngine;
using static FantasyClinaryArk.Px;

namespace FantasyClinaryArk
{
    /// <summary>
    /// C21 22화 · 바삭한 베이컨 (심야식당 재현 레시피). Source: 베이컨 4장을 찬 팬에 겹치지 않게 펼치고; 중약불에서 6~9분 기름을 천천히
    /// 빼며 중간에 뒤집어 진한 갈색으로 바삭하게; 키친타월 2장 위에 올려 기름을 빼고; 원하면 달걀이나 식빵과 함께.
    /// Decided here (원문에 없어 정한 값): 중약불 = 4칸 중 2칸, 한 면 3~4분 30초씩(모두 6~9분), 뒤집기는 집게로 한 장씩 4번,
    /// 키친타월 2장 = 2번, 옮기기 한 장씩 4번, 곁들임은 식빵 0~1장 · 달걀프라이 0~1개.
    /// </summary>
    internal sealed class BcState
    {
        public float Laid = 4, Fire = 2, Side1 = 3.75f, Flip = 4, Side2 = 3.75f, Towel = 2, Moved = 4, Plated = 1, Toast = 1, Egg = 1;
        public Action Changed;

        /// <summary>How crisp each face is: 1 = deep brown and crisp (3분 45초 on 중약불).</summary>
        public float CrispA => Side1 / 3.75f * GrArt.HeatOf(Fire);
        public float CrispB => Side2 / 3.75f * GrArt.HeatOf(Fire);

        /// <summary>How much fat has rendered out (1 = after 7분 30초 on 중약불).</summary>
        public float Render => Mathf.Clamp01((Side1 + Side2) / 7.5f * GrArt.HeatOf(Fire));

        public void Reset()
        {
            Laid = Fire = Side1 = Flip = Side2 = Towel = Moved = Plated = Toast = Egg = 0;
            Changed?.Invoke();
        }

        public string Summary() => $"{GrArt.FireOf(Fire)} · {RmState.Mmss(Side1)} + {RmState.Mmss(Side2)}";
    }

    internal static class Bacon
    {
        public static readonly Color32 LeanC = Hex("#d0525a"), FatC = Hex("#f4dcd4"), LeanCookC = Hex("#8a3418"), FatCookC = Hex("#e2a85a"), CrispC = Hex("#5a2410"),
            FatCrispC = Hex("#c07a34");

        public static PotatoKitchen.CustomCourse Course(Recipe recipe)
        {
            var s = new BcState();
            var course = new PotatoKitchen.CustomCourse
            {
                Dish = "바삭한 베이컨",
                Stage = recipe.Id,
                FinishLabel = "완성된 바삭한 베이컨 보기",
                GoodLine = "부서질 듯 바삭한데 기름기는 쏙 빠졌어! 한 장 집으면 멈출 수가 없어… 최고의 아침이야.",
                BadLine = "음… 흐물흐물하거나 까맣게 탔어. 찬 팬에서 중약불로 천천히, 중간에 뒤집어서 6~9분이야!",
            };
            s.Changed = () => course.Measure = s.Summary();
            course.Reset = s.Reset;
            course.DrawResult = (art, k) =>
            {
                BcGame.Served(art, s, 150, 108);
                k.Parts.Draw(art);
            };
            course.Steps = new[]
            {
                new PotatoKitchen.StepDef
                {
                    Name = "찬 팬에 겹치지 않게 펼치기", Time = 35, Stove = true, Demo = PotatoKitchen.Demo.Tap,
                    Make = k => new BcLayGame(k, s),
                    Desc = "불을 켜기 전, 찬 팬에 베이컨 4장을 겹치지 않게 한 장씩 펼쳐요. 그다음 중약불(4칸 중 2칸)을 켜요.",
                    Hint = "펼치기 4장 → 중약불 2칸", Clue = "1 · 찬 팬에 겹치지 않게 펼친다"
                },
                new PotatoKitchen.StepDef
                {
                    Name = "기름 빼며 굽고 중간에 뒤집기", Time = 50, Stove = true, Demo = PotatoKitchen.Demo.Tap,
                    Make = k => new BcFryGame(k, s),
                    Desc = "기름이 천천히 녹아 나오게 한 면을 3~4분 30초 굽고, 집게로 4장을 한 장씩 뒤집어 다른 면도 3~4분 30초. 진한 갈색으로 바삭해지면 눌러요.",
                    Hint = "첫 면 3~4.5분 → 뒤집기 4 → 둘째 면 3~4.5분", Clue = "2 · 중약불 6~9분, 중간에 뒤집어 진한 갈색으로 바삭하게"
                },
                new PotatoKitchen.StepDef
                {
                    Name = "키친타월에 기름 빼기", Time = 35, Demo = PotatoKitchen.Demo.Tap,
                    Make = k => new BcDrainGame(k, s),
                    Desc = "접시에 키친타월 2장을 깔고, 베이컨 4장을 한 장씩 옮겨 기름을 빼요.",
                    Hint = "타월 2장 → 옮기기 4", Clue = "3 · 키친타월 2장 위에서 기름을 뺀다"
                },
                new PotatoKitchen.StepDef
                {
                    Name = "달걀 · 식빵과 담기", Time = 35, Demo = PotatoKitchen.Demo.Tap,
                    Make = k => new BcServeGame(k, s),
                    Desc = "베이컨을 접시에 담아요. 원하면 구운 식빵 1장, 달걀프라이 1개를 곁들여요.",
                    Hint = "담기 1 → 식빵 0~1 → 달걀 0~1", Clue = "4 · 원하면 달걀이나 식빵과 함께"
                }
            };
            course.Measure = s.Summary();
            return course;
        }

        /// <summary>
        /// One rasher lying left to right: lean red-pink and white fat in streaks along it. Cooking turns the lean brick
        /// brown and the fat golden and see-through, then crisp dark brown; past that it chars. Rendering shortens it and
        /// makes it ripple (<paramref name="wave"/>).
        /// </summary>
        public static void Strip(PixelCanvas a, float cx, float cy, float len, float w, float crisp, float wave, int seed, float ang = 0)
        {
            float ca = Mathf.Cos(ang), sa = Mathf.Sin(ang);
            int ext = Mathf.CeilToInt(len / 2 + w + wave + 2);
            float Off(float u) => Mathf.Sin(u * 9.4f + seed * 1.7f) * wave + Mathf.Sin(u * 4.1f + seed) * wave * .4f;
            bool In(int px, int py, out float u, out float v)
            {
                float dx = px + .5f - cx, dy = py + .5f - cy;
                float along = dx * ca + dy * sa, across = -dx * sa + dy * ca;
                u = along / (len / 2);
                // Ragged, slightly tapered ends.
                float end = 1 - Hash(Mathf.RoundToInt(across) + seed * 7, seed) * .05f;
                v = (across - Off(u)) / (w / 2 * (1 - Mathf.Abs(u) * .08f));
                return Mathf.Abs(u) <= end && Mathf.Abs(v) <= 1;
            }

            for (int y = Mathf.FloorToInt(cy - ext); y <= cy + ext; y++)
            for (int x = Mathf.FloorToInt(cx - ext); x <= cx + ext; x++)
            {
                if (!In(x, y, out float u, out float v))
                {
                    if (In(x - 1, y, out _, out _) || In(x + 1, y, out _, out _) || In(x, y - 1, out _, out _) || In(x, y + 1, out _, out _))
                        a.Blend(x, y, KitchenArt.Out);
                    continue;
                }

                // Streaks: fat along one edge and a ribbon through the middle, wobbling along the rasher.
                float sv = v + Mathf.Sin(u * 6 + seed) * .12f;
                bool fat = sv < -.55f || Mathf.Abs(sv - .2f) < .16f || Vn(x / 3f + seed * 5, y / 1.5f) > .78f;
                Color32 raw = fat ? FatC : LeanC, mid = fat ? FatCookC : LeanCookC, done = fat ? FatCrispC : CrispC;
                Color32 c = crisp < .6f ? Mix(raw, mid, crisp / .6f) : crisp < 1 ? Mix(mid, done, (crisp - .6f) / .4f) : Mix(done, Hex("#24140c"), Mathf.Clamp01((crisp - 1.2f) * 1.5f));
                // Crisp bubbles on the fat, darker edges.
                if (crisp > .6f && Hash(x * 5 + seed, y * 3) < .14f)
                    c = Mix(c, fat ? Hex("#f2c070") : Hex("#3a1608"), .5f);
                if (Mathf.Abs(v) > .8f && crisp > .4f)
                    c = Mix(c, Hex("#3a1608"), .3f);
                // Raw rashers are glossy; cooked ones catch the light on each ripple.
                float ripple = wave > .3f ? Mathf.Cos(u * 9.4f + seed * 1.7f) * .08f : 0;
                a.Blend(x, y, DongpoArt.Shade(c, .9f - v * .1f + ripple, x, y));
            }
        }
    }

    internal abstract class BcGame : PhaseGame
    {
        protected readonly BcState S;
        protected static readonly Vector2 PanC = GrArt.PanC, ClockAt = GrArt.ClockAt;

        protected BcGame(KitchenContext k, BcState s) : base(k) => S = s;
        protected override void Commit() => S.Changed?.Invoke();

        public static void Before(BcState s, int step)
        {
            if (step > 1 && s.Fire <= 0)
            {
                s.Laid = 4;
                s.Fire = 2;
            }

            if (step > 2 && s.Side2 <= 0)
            {
                s.Side1 = s.Side2 = 3.75f;
                s.Flip = 4;
            }

            if (step > 3 && s.Moved <= 0)
            {
                s.Towel = 2;
                s.Moved = 4;
            }
        }

        /// <summary>Where rasher <c>i</c> lies in the pan.</summary>
        protected static Vector2 InPan(int i) => new Vector2(PanC.x - 4 + (i % 2) * 6, PanC.y - 15 + i * 10);

        protected float Len(float render) => 92 * (1 - render * .22f);
        protected static float Wave(float render) => render * 2.2f;

        /// <summary>The colour of rasher <paramref name="i"/>'s upturned face: the one that has been on the pan, once it is flipped.</summary>
        protected float Face(int i)
        {
            bool flipped = i < Mathf.FloorToInt(S.Flip);
            float down = S.CrispA, up = S.CrispB;
            // The face turned up only browns a little from the heat coming through.
            return flipped ? down + up * .25f : down * .3f + up;
        }

        public static void Served(PixelCanvas a, BcState s, float cx, float cy)
        {
            EggplantArt.Plate(a, cx, cy + 8, 80, 32);
            if (s.Toast >= 1)
            {
                EsArt.BreadTop(a, cx - 70, cy - 20, 50, 44, 0, 3);
                a.FillRect(cx - 66, cy - 8, 42, 24, ToastCookieArt.Toast(.8f), .45f);
            }

            if (s.Plated >= 1)
                for (int i = 0; i < 4; i++)
                    Bacon.Strip(a, cx + 6 + i * 3, cy - 12 + i * 9, 84 * (1 - s.Render * .22f), 9, (s.CrispA + s.CrispB) / 2, s.Render * 2.2f, i * 3 + 1, -.12f + i * .05f);
            if (s.Egg >= 1)
                SpamMayoArt.FriedEgg(a, cx + 50, cy + 16, 22, 11, .9f, 4);
        }
    }

    // ====================================================================== 1. 찬 팬에 펼치기 · 중약불
    internal sealed class BcLayGame : BcGame
    {
        private static readonly Vector2 PackAt = new Vector2(266, 92);

        public BcLayGame(KitchenContext k, BcState s) : base(k, s)
        {
            S.Reset();
            Add(new Phase
            {
                Key = "lay", Label = "찬 팬에 한 장씩 펼치기", Max = 6, Lo = 4, Hi = 4, Zone = "4장, 겹치지 않게", Sound = Sfx.Plop, Act = .5f,
                Set = v => S.Laid = v, Text = v => $"{Mathf.Min(4, v):0} / 4장" + (v > 4 ? " · 겹쳤어요" : ""),
                Note = v => v < 4 ? "베이컨을 다 펼치지 않았어요" : "더 올려 겹친 곳이 덜 익고 눅눅해요"
            });
            Add(GrArt.Fire(v => S.Fire = v, 2, "불을 켜지 않았어요", "불이 세서 기름이 빠지기 전에 겉만 타요"));
        }

        protected override string Hint => "펼치기 4장 → 중약불 2칸";
        protected override string GoodNote() => $"찬 팬에 베이컨 4장을 겹치지 않게 펼치고 {GrArt.FireOf(S.Fire)}을 켰어요";

        public override void Skip()
        {
            S.Laid = 4;
            S.Fire = 2;
        }

        public override void Art(PixelCanvas a)
        {
            GrArt.Stove(a, S.Fire, K.Time);
            int n = Mathf.Min(4, Mathf.FloorToInt(S.Laid));
            for (int i = 0; i < n; i++)
            {
                Vector2 p = InPan(i);
                Bacon.Strip(a, p.x, p.y, Len(0), 9, 0, 0, i * 3 + 1);
            }

            // An extra rasher laid on top overlaps the others.
            if (S.Laid > 4)
                Bacon.Strip(a, PanC.x + 6, PanC.y, Len(0), 9, 0, 0, 13, .5f);
            // The open pack: rashers stacked on their paper.
            a.FillRect(PackAt.x - 34, PackAt.y - 22, 68, 46, KitchenArt.Out);
            a.FillRect(PackAt.x - 33, PackAt.y - 21, 66, 44, Hex("#f4f0e4"));
            a.FillRect(PackAt.x - 33, PackAt.y + 19, 66, 4, Hex("#dcd6c4"));
            a.FillRect(PackAt.x - 33, PackAt.y - 4, 66, 1, Hex("#e2dccb"));
            // Pink grease marks where the rashers lay.
            int gone = Mathf.Min(4, Mathf.FloorToInt(S.Laid));
            for (int i = 4 - gone; i < 4; i++)
            for (int x = -26; x <= 26; x += 2)
                if (Hash(x + 40, i) < .55f)
                    a.FillRect(PackAt.x + x, PackAt.y + 8 - i * 6 + (Hash(i, x + 40) < .5f ? 0 : 1), 2, 1, Hex("#f0c8c0"), .7f);
            int left = 4 - Mathf.Min(4, Mathf.FloorToInt(S.Laid)) - (Is("lay") && Acting && S.Laid < 4 ? 1 : 0);
            for (int i = 0; i < left; i++)
                Bacon.Strip(a, PackAt.x, PackAt.y + 8 - i * 6, 56, 9, 0, 0, i * 3 + 1);
        }

        public override void ArtTop(PixelCanvas a)
        {
            if (Is("lay") && Acting)
            {
                int i = Mathf.Min(4, Mathf.FloorToInt(S.Laid));
                Vector2 to = i < 4 ? InPan(i) : new Vector2(PanC.x + 6, PanC.y);
                float t = T, x = Mathf.Lerp(PackAt.x, to.x, t), y = Mathf.Lerp(PackAt.y, to.y, t) - Mathf.Sin(t * Mathf.PI) * 26;
                Bacon.Strip(a, x, y, Mathf.Lerp(56, Len(0), t), 9, 0, Mathf.Sin(t * Mathf.PI) * 2, i * 3 + 1);
                a.Blit(HandDown, Mathf.Round(x - Mathf.Lerp(20, 40, t)), Mathf.Round(y - 22));
            }

            if (Done || Acting)
                return;
            if (Is("lay") && S.Laid < 4)
                Arrow(a, PackAt.x, PackAt.y - 30);
            else if (Is("fire") && S.Fire < 2)
                Arrow(a, GrArt.KnobAt.x, GrArt.KnobAt.y - 14);
        }
    }

    // ====================================================================== 2. 굽기 · 뒤집기
    internal sealed class BcFryGame : BcGame
    {
        public BcFryGame(KitchenContext k, BcState s) : base(k, s)
        {
            Before(S, 2);
            S.Side1 = S.Flip = S.Side2 = 0;
            Add(new Phase
            {
                Key = "side1", Label = "첫 면 굽기", Kind = PhaseKind.Timed, Max = 8, Lo = 3, Hi = 4.5f, Rate = .5f, Zone = "3~4분 30초", Sound = Sfx.Tick,
                Shout = "뒤집을 때예요!", Set = v => S.Side1 = v,
                Text = v => RmState.Mmss(v) + " · " + (v < 1.5f ? "기름이 녹기 시작해요" : v < 3 ? "기름이 고이고 오그라들어요" : v <= 4.5f ? "밑면이 진한 갈색이에요" : "밑면이 타요"),
                Note = v => v < 3 ? "너무 일찍 뒤집어 밑면이 덜 익었어요" : "너무 늦게 뒤집어 밑면이 탔어요"
            });
            Add(new Phase
            {
                Key = "flip", Label = "집게로 한 장씩 뒤집기", Max = 6, Lo = 4, Hi = 4, Zone = "4장", Sound = Sfx.Flip, Act = .45f,
                Set = v => S.Flip = v, Text = v => $"{Mathf.Min(4, v):0} / 4장" + (v > 4 ? " · 다시 뒤집었어요" : ""),
                Note = v => v < 4 ? "다 뒤집지 않아 한 면만 익었어요" : "한 장을 다시 뒤집어 탄 면이 또 닿았어요"
            });
            Add(new Phase
            {
                Key = "side2", Label = "다른 면 굽기", Kind = PhaseKind.Timed, Max = 8, Lo = 3, Hi = 4.5f, Rate = .5f, Zone = "3~4분 30초", Sound = Sfx.Tick,
                Weight = 2, Shout = "바삭해요!", Set = v => S.Side2 = v,
                Text = v => RmState.Mmss(v) + " · " + (v < 3 ? "아직 흐물흐물해요" : v <= 4.5f ? "진한 갈색으로 바삭해요" : "까맣게 타요"),
                Note = v => v < 3 ? "덜 구워 흐물흐물해요" : "너무 구워 까맣게 타고 써요"
            });
        }

        protected override string Hint => "첫 면 3~4.5분 → 뒤집기 4 → 둘째 면 3~4.5분";
        protected override string GoodNote() => $"{GrArt.FireOf(S.Fire)}에서 {RmState.Mmss(S.Side1)} 굽고 뒤집어 {RmState.Mmss(S.Side2)} 바삭하게 구웠어요";

        public override void Skip()
        {
            S.Side1 = S.Side2 = 3.75f;
            S.Flip = 4;
        }

        public override void Art(PixelCanvas a)
        {
            GrArt.Stove(a, S.Fire, K.Time);
            float r = S.Render, heat = GrArt.HeatOf(S.Fire);
            // The rendered fat pools in the pan as it melts out.
            GrArt.Oil(a, .15f + r * .85f, Mathf.Clamp01(r * 2) * Mathf.Min(1, heat), K.Time);
            int flipping = Is("flip") && Acting ? Mathf.FloorToInt(S.Flip) : -1;
            for (int i = 0; i < 4; i++)
            {
                if (i == flipping && i < 4)
                    continue;
                Vector2 p = InPan(i);
                Bacon.Strip(a, p.x, p.y, Len(r), 9, Face(i), Wave(r), i * 3 + 1);
                GrArt.Spits(a, p.x, p.y - 3, Len(r) * .8f, Mathf.Clamp01(r * 1.5f) * .6f, K.Time, i + 2);
            }

            if (Reached("side1"))
                TacoGame.Clock(a, ClockAt.x, ClockAt.y, S.Side1 + S.Side2);
            if (r > .3f)
                JokbalTacoArt.Steam(a, PanC.x, PanC.y - 24, 70, r * .5f, K.Time);
        }

        public override void ArtTop(PixelCanvas a)
        {
            float r = S.Render;
            if (Is("flip") && !Done)
            {
                int i = Mathf.Min(3, Mathf.FloorToInt(S.Flip));
                Vector2 p = InPan(i);
                if (Acting && S.Flip < 4)
                {
                    // Lifted by one end, turned over in the air and laid back.
                    float t = T, lift = Mathf.Sin(t * Mathf.PI) * 16, squash = Mathf.Abs(Mathf.Cos(t * Mathf.PI));
                    float face = t < .5f ? S.CrispB * .3f + S.CrispA * 0 + Face(i) : S.CrispA + S.CrispB * .25f;
                    Bacon.Strip(a, p.x, p.y - lift, Len(r), 9 * Mathf.Max(.2f, squash), t < .5f ? Face(i) : face, Wave(r), i * 3 + 1);
                    BlArt.Tongs(a, p.x + Len(r) / 2 + 40, p.y - 34 - lift, p.x + Len(r) / 2 - 6, p.y - lift, 2);
                }
                else
                    BlArt.Tongs(a, p.x + Len(r) / 2 + 40, p.y - 36, p.x + Len(r) / 2 - 4, p.y - 6, 6);
            }
        }
    }

    // ====================================================================== 3. 키친타월에 기름 빼기
    internal sealed class BcDrainGame : BcGame
    {
        private static readonly Vector2 PanAt = new Vector2(96, 100), DishAt = new Vector2(244, 116), RollAt = new Vector2(290, 74);

        public BcDrainGame(KitchenContext k, BcState s) : base(k, s)
        {
            Before(S, 3);
            S.Towel = S.Moved = 0;
            Add(new Phase
            {
                Key = "towel", Label = "키친타월 깔기", Max = 4, Lo = 2, Hi = 2, Zone = "2장", Sound = Sfx.Tap, Act = .45f,
                Set = v => S.Towel = v, Text = v => $"{v:0}장" + (v < 2 ? " · 얇아요" : v > 2 ? " · 많아요" : ""),
                Note = v => v < 2 ? "타월이 얇아 기름이 배어 나와요" : "타월을 너무 많이 깔았어요"
            });
            Add(new Phase
            {
                Key = "move", Label = "한 장씩 옮기기", Max = 6, Lo = 4, Hi = 4, Zone = "4장", Sound = Sfx.Plop, Act = .5f,
                Set = v => S.Moved = v, Text = v => $"{Mathf.Min(4, v):0} / 4장" + (v > 4 ? " · 부서졌어요" : ""),
                Note = v => v < 4 ? "팬에 남은 베이컨이 기름에 눅눅해져요" : "자꾸 집어 바삭한 베이컨이 부서졌어요"
            });
        }

        protected override string Hint => "타월 2장 → 옮기기 4";
        protected override string GoodNote() => "키친타월 2장 위에서 베이컨 기름을 뺐어요";

        public override void Skip()
        {
            S.Towel = 2;
            S.Moved = 4;
        }

        private Vector2 OnDish(int i) => new Vector2(DishAt.x + (i % 2) * 4 - 2, DishAt.y - 15 + i * 10);

        public override void Art(PixelCanvas a)
        {
            float r = S.Render, crisp = (S.CrispA + S.CrispB) / 2;
            // The pan pushed off the heat to the left, still holding the fat.
            EggplantArt.Pan(a, PanAt.x, PanAt.y, 58, 23);
            EggplantArt.Oil(a, PanAt.x, PanAt.y, 58, 23, .2f + r * .8f, 0, K.Time);
            int moved = Mathf.Min(4, Mathf.FloorToInt(S.Moved)) + (Is("move") && Acting && S.Moved < 4 ? 1 : 0);
            for (int i = moved; i < 4; i++)
                Bacon.Strip(a, PanAt.x - 4 + (i % 2) * 6, PanAt.y - 14 + i * 9, 72 * (1 - r * .22f), 8, crisp, r * 2, i * 3 + 1);
            EggplantArt.Plate(a, DishAt.x, DishAt.y + 4, 56, 30);
            int sheets = Mathf.Min(3, Mathf.FloorToInt(S.Towel));
            for (int j = 0; j < sheets; j++)
                FrArt.Towel(a, DishAt.x - 2 + j * 4, DishAt.y + j * 2 - 2, 78, 42, Mathf.Clamp01(S.Moved / 4f) * .7f * (j == sheets - 1 ? 1 : 0));
            for (int i = 0; i < Mathf.Min(4, Mathf.FloorToInt(S.Moved)); i++)
            {
                Vector2 p = OnDish(i);
                // A grease shadow spreads on the towel under each rasher.
                if (sheets > 0)
                    a.Ellipse(p.x, p.y + 3, 30, 4, Rgba(217, 158, 77, .35f));
                Bacon.Strip(a, p.x, p.y, 66 * (1 - r * .22f), 8, crisp, r * 2, i * 3 + 1);
            }

            if (!(Is("towel") && Acting))
            {
                // The paper roll on its stand.
                a.FillRect(RollAt.x - 14, RollAt.y - 9, 28, 18, KitchenArt.Out);
                a.FillRect(RollAt.x - 13, RollAt.y - 8, 26, 16, Hex("#f6f4ee"));
                a.FillRect(RollAt.x - 13, RollAt.y + 4, 26, 4, Hex("#dedad0"));
                a.FillRect(RollAt.x + 11, RollAt.y - 3, 4, 5, Hex("#c8c2b4"));
            }
        }

        public override void ArtTop(PixelCanvas a)
        {
            float r = S.Render, crisp = (S.CrispA + S.CrispB) / 2;
            if (Is("towel") && Acting)
            {
                float t = T, x = Mathf.Lerp(RollAt.x, DishAt.x, t), y = Mathf.Lerp(RollAt.y, DishAt.y, t) - Mathf.Sin(t * Mathf.PI) * 16;
                FrArt.Towel(a, x, y, Mathf.Lerp(26, 78, t), Mathf.Lerp(16, 42, t), 0);
                a.Blit(HandDown, Mathf.Round(x - 8), Mathf.Round(y - 24));
            }

            if (Is("move") && Acting && S.Moved < 4)
            {
                int i = Mathf.FloorToInt(S.Moved);
                Vector2 to = OnDish(i);
                float t = T, x0 = PanAt.x - 4 + (i % 2) * 6, y0 = PanAt.y - 14 + i * 9;
                float x = Mathf.Lerp(x0, to.x, t), y = Mathf.Lerp(y0, to.y, t) - Mathf.Sin(t * Mathf.PI) * 28;
                // Fat drips off the rasher on the way.
                for (int d = 0; d < 2; d++)
                    a.FillRect(Mathf.Round(x - 10 + d * 20), Mathf.Round(y + 6 + Mathf.Repeat(K.Time * 40 + d * 6, 10)), 1, 2, Hex("#f0c060"));
                Bacon.Strip(a, x, y, Mathf.Lerp(72, 66, t) * (1 - r * .22f), 8, crisp, r * 2, i * 3 + 1);
                BlArt.Tongs(a, x + 46, y - 30, x + 26, y - 1, 2);
            }

            if (Done || Acting)
                return;
            if (Is("towel") && S.Towel < 2)
                Arrow(a, RollAt.x, RollAt.y - 16);
            else if (Is("move") && S.Moved < 4)
                Arrow(a, PanAt.x, PanAt.y - 34);
        }
    }

    // ====================================================================== 4. 담기
    internal sealed class BcServeGame : BcGame
    {
        private static readonly Vector2 PlateAt = new Vector2(160, 118), DishAt = new Vector2(46, 100), BreadAt = new Vector2(286, 96), EggAt = new Vector2(286, 152);

        public BcServeGame(KitchenContext k, BcState s) : base(k, s)
        {
            Before(S, 4);
            S.Plated = S.Toast = S.Egg = 0;
            Add(new Phase
            {
                Key = "place", Label = "베이컨 담기", Max = 3, Lo = 1, Hi = 1, Zone = "1번", Sound = Sfx.Plop, Act = .6f,
                Set = v => S.Plated = v, Text = v => v >= 1 ? "담았어요" : "아직", Note = v => v < 1 ? "베이컨을 담지 않았어요" : "자꾸 옮기다 부서졌어요"
            });
            Add(new Phase
            {
                Key = "toast", Label = "구운 식빵 (선택)", Max = 3, Lo = 0, Hi = 1, Zone = "0~1장", Sound = Sfx.Plop, Act = .55f,
                Set = v => S.Toast = v, Text = v => v >= 1 ? "곁들였어요" : "없이", Note = v => "식빵을 너무 많이 올렸어요"
            });
            Add(new Phase
            {
                Key = "egg", Label = "달걀프라이 (선택)", Max = 3, Lo = 0, Hi = 1, Zone = "0~1개", Sound = Sfx.Plop, Act = .55f,
                Set = v => S.Egg = v, Text = v => v >= 1 ? "곁들였어요" : "없이", Note = v => "달걀을 너무 많이 올렸어요"
            });
        }

        protected override string Hint => "담기 1 → 식빵 0~1 → 달걀 0~1";
        protected override string GoodNote()
        {
            float c = (S.CrispA + S.CrispB) / 2;
            return c >= .8f && c <= 1.25f ? "기름을 뺀 바삭한 베이컨을 담았어요" : "담았지만 베이컨 굽기가 아쉬워요";
        }

        public override void Skip() => S.Plated = 1;

        public override void Art(PixelCanvas a)
        {
            Served(a, S, PlateAt.x, PlateAt.y);
            float r = S.Render, crisp = (S.CrispA + S.CrispB) / 2;
            // The towel-lined dish the bacon drained on.
            EggplantArt.Plate(a, DishAt.x, DishAt.y + 4, 36, 20);
            FrArt.Towel(a, DishAt.x, DishAt.y, 52, 30, .7f);
            if (S.Plated < 1 && !(Is("place") && Acting))
                for (int i = 0; i < 4; i++)
                    Bacon.Strip(a, DishAt.x + (i % 2) * 3, DishAt.y - 10 + i * 7, 46 * (1 - r * .22f), 6.5f, crisp, r * 1.6f, i * 3 + 1);
            if (S.Toast < 1 && !(Is("toast") && Acting))
            {
                EsArt.BreadTop(a, BreadAt.x - 22, BreadAt.y - 20, 44, 40, 0, 3);
                a.FillRect(BreadAt.x - 18, BreadAt.y - 9, 36, 22, ToastCookieArt.Toast(.8f), .45f);
            }

            if (S.Egg < 1 && !(Is("egg") && Acting))
            {
                EggplantArt.Plate(a, EggAt.x, EggAt.y + 2, 28, 11);
                SpamMayoArt.FriedEgg(a, EggAt.x, EggAt.y, 20, 9, .9f, 4);
            }
        }

        public override void ArtTop(PixelCanvas a)
        {
            float r = S.Render, crisp = (S.CrispA + S.CrispB) / 2;
            if (Is("place") && Acting)
            {
                float t = T, x = Mathf.Lerp(DishAt.x, PlateAt.x + 4, t), y = Mathf.Lerp(DishAt.y, PlateAt.y, t) - Mathf.Sin(t * Mathf.PI) * 24;
                for (int i = 0; i < 4; i++)
                    Bacon.Strip(a, x + i * 3, y - 10 + i * Mathf.Lerp(7, 9, t), Mathf.Lerp(46, 84, t) * (1 - r * .22f), Mathf.Lerp(6.5f, 9, t), crisp, r * 2, i * 3 + 1);
                BlArt.Tongs(a, x + 60, y - 34, x + 34, y - 6, 2);
            }

            if (Is("toast") && Acting)
            {
                float t = T, x = Mathf.Lerp(BreadAt.x, PlateAt.x - 45, t), y = Mathf.Lerp(BreadAt.y, PlateAt.y + 2, t) - Mathf.Sin(t * Mathf.PI) * 22;
                EsArt.BreadTop(a, x - 24, y - 22, Mathf.Lerp(44, 50, t), Mathf.Lerp(40, 44, t), 0, 3);
                a.FillRect(x - 20, y - 10, 40, 22, ToastCookieArt.Toast(.8f), .45f);
                a.Blit(HandDown, Mathf.Round(x - 8), Mathf.Round(y - 30));
            }

            if (Is("egg") && Acting)
            {
                float t = T, x = Mathf.Lerp(EggAt.x, PlateAt.x + 50, t), y = Mathf.Lerp(EggAt.y, PlateAt.y + 14, t) - Mathf.Sin(t * Mathf.PI) * 22;
                SpamMayoArt.FriedEgg(a, x, y, Mathf.Lerp(20, 22, t), Mathf.Lerp(9, 11, t), .9f, 4);
                a.Blit(HandDown, Mathf.Round(x - 8), Mathf.Round(y - 22));
            }

            if (Done || Acting)
                return;
            if (Is("place") && S.Plated < 1)
                Arrow(a, DishAt.x, DishAt.y - 24);
            else if (Is("toast") && S.Toast < 1)
                Arrow(a, BreadAt.x, BreadAt.y - 30);
            else if (Is("egg") && S.Egg < 1)
                Arrow(a, EggAt.x, EggAt.y - 18);
        }
    }
}
