using System;
using UnityEngine;
using static FantasyClinaryArk.Px;

namespace FantasyClinaryArk
{
    /// <summary>
    /// C07 07화 · 구운 김과 흰쌀밥 (심야식당 재현 레시피). Source: 무조미 김 2장을 먹기 좋은 직사각형으로 자르고; 마른 팬을 약불로
    /// 달궈 앞뒤로 각 5~10초만 살짝 구워 바삭하게(타지 않게); 뜨거운 밥 1공기(200g) 한 숟가락을 김에 싸서, 간장은 아주 조금(선택).
    /// Decided here (원문에 없어 정한 값): 직사각형 = 장당 세로로 3번 잘라 4조각(모두 6번), 약불 = 4칸 중 1칸, 8조각을 한 번에
    /// 팬에 올려 한 번에 뒤집기, 주걱 한 번 = 약 60g이라 3~4번, 싸기 1~2번, 간장 0~1번.
    /// </summary>
    internal sealed class NrState
    {
        public float Cut = 6, Fire = 1, In = 1, Side1 = 7, Flip = 1, Side2 = 7, Rice = 3.5f, Plated = 1, Wrap = 1, Soy = 0;
        public Action Changed;

        /// <summary>How toasted each face is: 1 = 7초 on 약불 (crisp, deep green).</summary>
        public float FaceA => Side1 / 7f * GrArt.HeatOf(Fire) / .7f;
        public float FaceB => Side2 / 7f * GrArt.HeatOf(Fire) / .7f;
        public float Toast => (FaceA + FaceB) / 2;

        public void Reset()
        {
            Cut = Fire = In = Side1 = Flip = Side2 = Rice = Plated = Wrap = Soy = 0;
            Changed?.Invoke();
        }

        public string Summary() => $"{GrArt.FireOf(Fire)} · 앞 {Side1:0}초 · 뒤 {Side2:0}초 · 밥 {Rice * RbArt.ScoopG:0}g · {Wrap:0}번 싸기";
    }

    internal static class GrilledNori
    {
        public static PotatoKitchen.CustomCourse Course(Recipe recipe)
        {
            var s = new NrState();
            var course = new PotatoKitchen.CustomCourse
            {
                Dish = "구운 김과 흰쌀밥",
                Stage = recipe.Id,
                FinishLabel = "완성된 구운 김과 흰쌀밥 보기",
                GoodLine = "바삭! 부서지는 김에 뜨끈한 흰쌀밥… 소금도 기름도 없는데 이렇게 고소하다니.",
                BadLine = "음… 김이 눅눅하거나 탔어. 마른 팬 약불에서 앞뒤 5~10초씩, 살짝만 구워야 해!",
            };
            s.Changed = () => course.Measure = s.Summary();
            course.Reset = s.Reset;
            course.DrawResult = (art, k) =>
            {
                NrGame.Served(art, s, 100, 82, k.Time, true);
                k.Parts.Draw(art);
            };
            course.Steps = new[]
            {
                new PotatoKitchen.StepDef
                {
                    Name = "김 2장을 직사각형으로 자르기", Time = 35, Demo = PotatoKitchen.Demo.Tap,
                    Make = k => new NrCutGame(k, s),
                    Desc = "김 한 장을 세로로 3번 잘라 4조각, 두 장이면 모두 6번 잘라요.",
                    Hint = "썰기 6번 (장당 3번)", Clue = "1 · 먹기 좋은 직사각형으로 자른다"
                },
                new PotatoKitchen.StepDef
                {
                    Name = "마른 팬 약불에 앞뒤 5~10초", Time = 45, Stove = true, Demo = PotatoKitchen.Demo.Tap,
                    Make = k => new NrToastGame(k, s),
                    Desc = "기름 없는 마른 팬에 약불(4칸 중 1칸)을 켜고 김 8조각을 올려요. 앞면 5~10초, 한 번에 뒤집어 뒷면 5~10초. 초록빛이 돌면 꺼내요.",
                    Hint = "약불 1칸 → 올리기 1 → 앞 5~10초 → 뒤집기 1 → 뒤 5~10초", Clue = "2 · 마른 팬 약불, 앞뒤 각 5~10초 (타지 않게)"
                },
                new PotatoKitchen.StepDef
                {
                    Name = "밥을 김에 싸서", Time = 40, Demo = PotatoKitchen.Demo.Tap,
                    Make = k => new NrWrapGame(k, s),
                    Desc = "뜨거운 밥을 주걱으로 3~4번(약 200g) 담고, 구운 김을 접시에 옮겨요. 밥 한 숟가락을 김에 1~2번 싸고, 간장은 원하면 아주 조금.",
                    Hint = "밥 3~4 → 김 옮기기 1 → 싸기 1~2 → 간장 0~1", Clue = "3 · 밥 한 숟가락을 김에 싸서, 간장은 아주 조금"
                }
            };
            course.Measure = s.Summary();
            return course;
        }

        /// <summary>
        /// The colour of laver at a toast level: raw it is purple-black, toasting brings out a deep green with an olive
        /// sheen, past that it browns and the edges catch.
        /// </summary>
        public static Color32 Laver(float t, float edge)
        {
            Color32 raw = Hex("#34263c"), green = Hex("#2a4c30"), brown = Hex("#5a4426");
            Color32 c = t < 1 ? Mix(raw, green, Mathf.Clamp01(t)) : Mix(green, brown, Mathf.Clamp01((t - 1.25f) * 1.6f));
            if (t > 1.4f && edge > .7f)
                c = Mix(c, Hex("#a06a30"), Mathf.Clamp01((t - 1.4f) * 1.5f));
            return c;
        }

        /// <summary>
        /// A piece of laver <paramref name="w"/> × <paramref name="h"/>: fibrous streaks, small holes of light, a sheen that
        /// comes with toasting, and a slight curl of the corners when it is crisp.
        /// </summary>
        public static void Sheet(PixelCanvas a, float x0, float y0, float w, float h, float toast, int seed)
        {
            int ix = Mathf.RoundToInt(x0), iy = Mathf.RoundToInt(y0), iw = Mathf.Max(2, Mathf.RoundToInt(w)), ih = Mathf.Max(2, Mathf.RoundToInt(h));
            float curl = Mathf.Clamp01((toast - .8f) * 1.5f);
            a.FillRect(ix + 2, iy + ih, iw, 1, Rgba(0, 0, 0, .25f));
            a.FillRect(ix - 1, iy - 1, iw + 2, ih + 2, KitchenArt.Out);
            for (int j = 0; j < ih; j++)
            for (int i = 0; i < iw; i++)
            {
                // The corners lift a pixel when crisp.
                if (curl > .5f && (i == 0 || i == iw - 1) && (j == 0 || j == ih - 1))
                    continue;
                float edge = Mathf.Max(Mathf.Abs(i - (iw - 1) / 2f) / (iw / 2f), Mathf.Abs(j - (ih - 1) / 2f) / (ih / 2f));
                Color32 c = Laver(toast * (1 + (edge > .8f ? .15f : 0)), edge);
                // Fibres run lengthwise in faint streaks; toasting brings up an olive sheen in patches; the top edge catches the light.
                float fibre = (Hash((i + seed * 7) / 2, seed) - .5f) * .08f;
                float sheen = toast > .5f && Vn((ix + i) / 3f + seed, (iy + j) / 2f) > .6f ? .14f * Mathf.Min(1, toast) : 0;
                float rim = j == 0 ? .16f : i == 0 ? .08f : 0;
                a.Blend(ix + i, iy + j, DongpoArt.Shade(c, .66f + fibre + sheen + rim - j / (float)ih * .08f, ix + i, iy + j));
            }
        }

        /// <summary>A bite of rice wrapped in a strip of laver, the rice showing at both ends.</summary>
        public static void Wrapped(PixelCanvas a, float cx, float cy, float toast, int seed)
        {
            a.Ellipse(cx + 2, cy + 7, 12, 2.5f, Rgba(0, 0, 0, .3f));
            // The rice pokes out of both open ends, outlined so it reads on a white plate.
            for (int e = -1; e <= 1; e += 2)
            {
                a.Ellipse(cx + e * 9, cy - .5f, 5.5f, 4.8f, KitchenArt.Out);
                a.Ellipse(cx + e * 9, cy - .5f, 4.5f, 3.8f, Hex("#d8d2c4"));
                RbArt.Rice(a, cx + e * 9, cy + 1, 5, 3.6f, .9f);
            }

            Sheet(a, cx - 8, cy - 6, 16, 12, toast, seed);
            // The fold where the laver wraps over the top.
            a.FillRect(cx - 8, cy - 2, 16, 1, KitchenArt.Out, .4f);
        }
    }

    internal abstract class NrGame : PhaseGame
    {
        protected readonly NrState S;
        protected static readonly Vector2 PanC = GrArt.PanC, ClockAt = GrArt.ClockAt;

        protected NrGame(KitchenContext k, NrState s) : base(k) => S = s;
        protected override void Commit() => S.Changed?.Invoke();

        public static void Before(NrState s, int step)
        {
            if (step > 1 && s.Cut <= 0)
                s.Cut = 6;
            if (step > 2 && s.Side2 <= 0)
            {
                s.Fire = s.In = s.Flip = 1;
                s.Side1 = s.Side2 = 7;
            }
        }

        /// <summary>Strip <c>i</c> of eight laid in the pan, two rows of four.</summary>
        protected static Vector2 InPan(int i) => new Vector2(PanC.x - 39 + (i % 4) * 26 + (i / 4) * 4, PanC.y - 10 + (i / 4) * 14);

        /// <summary>The strips on the serving dish, fanned a little, and any rice already wrapped.</summary>
        public static void Strips(PixelCanvas a, float cx, float cy, float toast, int n)
        {
            GrArt.LongPlate(a, cx, cy, 100, 46);
            for (int i = 0; i < n; i++)
                GrilledNori.Sheet(a, cx - 40 + i * 9, cy - 17 + (i % 2), 13, 18, toast, i);
        }

        /// <summary>Where wrapped bite <c>w</c> rests: on the front half of the long plate.</summary>
        public static Vector2 BiteAt(float cx, float cy, int w, bool result = false) => PlateOf(cx, cy, result) + new Vector2(-16 + w * 30, 14);

        /// <summary>
        /// Where the long plate of strips sits: beside the bowl on the counter, in front of it on the result screen so
        /// it stays clear of the result card.
        /// </summary>
        public static Vector2 PlateOf(float cx, float cy, bool result = false) => result ? new Vector2(cx + 10, cy + 40) : new Vector2(cx + 50, cy + 12);

        public static void Served(PixelCanvas a, NrState s, float cx, float cy, float time, bool result = false)
        {
            float k = result ? 1.15f : 1;
            float fill = s.Rice / 3.5f;
            float bx = cx - (result ? 30 : 42), by = cy - (result ? 10 : 2);
            RbArt.Chawan(a, bx, by, 40 * k, 14 * k, 28 * k, RbArt.Glaze.Celadon, fill, 0, default, c =>
            {
                float iry = (14 - 2.5f) * k, top = by + 2 - iry * (.42f + .45f * Mathf.Min(1, fill)) * (1 + .9f * Mathf.Min(1.5f, fill)) * .55f;
                JokbalTacoArt.Steam(c, bx, top - 4, 30 * k, .8f, time);
            });
            if (s.Plated >= 1)
            {
                int left = Mathf.Max(0, 8 - Mathf.FloorToInt(Mathf.Min(2, s.Wrap)));
                Strips(a, PlateOf(cx, cy, result).x, PlateOf(cx, cy, result).y, s.Toast, left);
                for (int w = 0; w < Mathf.Min(2, Mathf.FloorToInt(s.Wrap)); w++)
                    GrilledNori.Wrapped(a, BiteAt(cx, cy, w, result).x, BiteAt(cx, cy, w, result).y, s.Toast, w + 3);
            }

            if (s.Soy >= 1)
            {
                float sx = cx + (result ? 58 : 96), sy = cy - (result ? 24 : 22);
                EggplantArt.Plate(a, sx, sy, 16, 6);
                a.Ellipse(sx, sy, 10, 3.5f, Rgba(74, 36, 16, 1));
            }
        }
    }

    // ====================================================================== 1. 자르기
    internal sealed class NrCutGame : NrGame
    {
        private static readonly Vector2[] SheetAt = { new Vector2(80, 86), new Vector2(170, 86) };
        private const float W = 56, H = 62;

        public NrCutGame(KitchenContext k, NrState s) : base(k, s)
        {
            S.Reset();
            Add(new Phase
            {
                Key = "cut", Label = "세로로 자르기", Max = 10, Lo = 6, Hi = 6, Zone = "6번 (장당 3번)", Sound = Sfx.Tap, Act = .35f,
                Set = v => S.Cut = v, Text = v => $"{v:0}번 · {Pieces(v):0}조각" + (v < 6 ? " · 너무 커요" : v > 6 ? " · 너무 잘아요" : ""),
                Note = v => v < 6 ? "조각이 커서 밥을 싸기 힘들어요" : "너무 잘게 잘라 밥을 쌀 수 없어요"
            });
        }

        private static int Pieces(float v)
        {
            int c = Mathf.FloorToInt(v);
            return 2 + Mathf.Min(c, 6) + Mathf.Max(0, c - 6) * 4;
        }

        protected override string Hint => "썰기 6번 (장당 3번)";
        protected override string GoodNote() => "김 2장을 장당 4조각, 먹기 좋은 직사각형으로 잘랐어요";
        public override void Skip() => S.Cut = 6;

        public override void Art(PixelCanvas a)
        {
            a.Blit(KitchenArt.CuttingBoard(220, 80), 50, 78);
            int c = Mathf.FloorToInt(S.Cut);
            for (int s = 0; s < 2; s++)
            {
                int cuts = Mathf.Clamp(c - s * 3, 0, 3);
                bool cross = c > 6 + s;
                // The strips drift apart a pixel as each cut is made.
                float strip = W / (cuts + 1);
                for (int p = 0; p <= cuts; p++)
                {
                    float x = SheetAt[s].x + p * (strip + 3);
                    if (cross)
                    {
                        GrilledNori.Sheet(a, x, SheetAt[s].y, strip - 1, H / 2 - 1, 0, p + s * 5);
                        GrilledNori.Sheet(a, x, SheetAt[s].y + H / 2 + 1, strip - 1, H / 2 - 1, 0, p + s * 5 + 2);
                    }
                    else
                        GrilledNori.Sheet(a, x, SheetAt[s].y, strip - (p < cuts ? 1 : 0), H, 0, p + s * 5);
                }
            }
        }

        public override void ArtTop(PixelCanvas a)
        {
            if (Is("cut") && !Done)
            {
                int c = Mathf.FloorToInt(S.Cut), s = Mathf.Min(1, c / 3), j = c % 3 + 1;
                float x = SheetAt[s].x + W * j / 4f + j;
                if (c >= 6)
                    x = SheetAt[(c - 6) % 2].x + W / 2;
                float lift = Acting ? Mathf.Sin(T * Mathf.PI) * 14 : 18;
                Knife(a, x + 4, SheetAt[0].y + 10 - lift);
            }
        }
    }

    // ====================================================================== 2. 굽기
    internal sealed class NrToastGame : NrGame
    {
        private static readonly Vector2 BoardAt = new Vector2(262, 70);

        public NrToastGame(KitchenContext k, NrState s) : base(k, s)
        {
            Before(S, 2);
            S.Fire = S.In = S.Side1 = S.Flip = S.Side2 = 0;
            Add(GrArt.Fire(v => S.Fire = v, 1, "불을 켜지 않았어요", "불이 세서 김이 순식간에 타요"));
            Add(new Phase
            {
                Key = "in", Label = "마른 팬에 올리기", Max = 3, Lo = 1, Hi = 1, Zone = "1번 (8조각)", Sound = Sfx.Plop, Act = .6f,
                Set = v => S.In = v, Text = v => v >= 1 ? "8조각" : "아직", Note = v => v < 1 ? "김을 올리지 않았어요" : "올렸다 내렸다 해서 김이 구겨졌어요"
            });
            Add(new Phase
            {
                Key = "side1", Label = "앞면 굽기 (초)", Kind = PhaseKind.Timed, Max = 18, Lo = 5, Hi = 10, Rate = 1.6f, Zone = "5~10초", Sound = Sfx.Tick,
                Shout = "초록빛이 돌아요!", Set = v => S.Side1 = v,
                Text = v => $"{v:0}초 · " + (v < 5 ? "아직 검보라색" : v <= 10 ? "초록빛이 돌아요" : "타는 냄새가 나요"),
                Note = v => v < 5 ? "덜 구워 앞면이 눅눅해요" : "너무 구워 앞면이 갈색으로 탔어요"
            });
            Add(new Phase
            {
                Key = "flip", Label = "한 번에 뒤집기", Max = 3, Lo = 1, Hi = 1, Zone = "1번", Sound = Sfx.Flip, Act = .5f,
                Set = v => S.Flip = v, Text = v => v >= 1 ? "뒤집었어요" : "아직", Note = v => v < 1 ? "뒤집지 않아 한 면만 구워졌어요" : "자꾸 뒤집어 앞면이 또 구워졌어요"
            });
            Add(new Phase
            {
                Key = "side2", Label = "뒷면 굽기 (초)", Kind = PhaseKind.Timed, Max = 18, Lo = 5, Hi = 10, Rate = 1.6f, Zone = "5~10초", Sound = Sfx.Tick,
                Weight = 2, Shout = "바삭해요!", Set = v => S.Side2 = v,
                Text = v => $"{v:0}초 · " + (v < 5 ? "아직 눅눅해요" : v <= 10 ? "바삭해요" : "타요"),
                Note = v => v < 5 ? "덜 구워 뒷면이 눅눅해요" : "너무 구워 김이 갈색으로 타고 써요"
            });
        }

        protected override string Hint => "약불 1칸 → 올리기 1 → 앞 5~10초 → 뒤집기 1 → 뒤 5~10초";
        protected override string GoodNote() => $"마른 팬 {GrArt.FireOf(S.Fire)}에 앞 {S.Side1:0}초, 뒤 {S.Side2:0}초 바삭하게 구웠어요";

        public override void Skip()
        {
            S.Fire = S.In = S.Flip = 1;
            S.Side1 = S.Side2 = 7;
        }

        /// <summary>The face showing on top: before the flip it is the one not touching the pan (warmed a little through).</summary>
        private float Up => S.Flip >= 1 ? S.FaceA + S.FaceB * .15f : S.FaceA * .2f;

        public override void Art(PixelCanvas a)
        {
            GrArt.Stove(a, S.Fire, K.Time);
            bool flipping = Is("flip") && Acting;
            if (S.In >= 1 && !flipping)
                for (int i = 0; i < 8; i++)
                {
                    Vector2 p = InPan(i);
                    GrilledNori.Sheet(a, p.x - 11, p.y - 4, 22, 9, Up, i);
                }

            a.Blit(KitchenArt.CuttingBoard(80, 40), BoardAt.x - 40, BoardAt.y - 20);
            if (S.In < 1 && !(Is("in") && Acting))
                for (int i = 0; i < 8; i++)
                    GrilledNori.Sheet(a, BoardAt.x - 34 + (i % 4) * 17, BoardAt.y - 14 + (i / 4) * 14, 14, 12, 0, i);
            if (Reached("side1"))
                TacoGame.Clock(a, ClockAt.x, ClockAt.y, (S.Side1 + S.Side2) / 60f * 10);
        }

        public override void ArtTop(PixelCanvas a)
        {
            if (Is("in") && Acting)
            {
                float t = T;
                for (int i = 0; i < 8; i++)
                {
                    Vector2 p = InPan(i), from = new Vector2(BoardAt.x - 27 + (i % 4) * 17, BoardAt.y - 8 + (i / 4) * 14);
                    float x = Mathf.Lerp(from.x, p.x, t), y = Mathf.Lerp(from.y, p.y, t) - Mathf.Sin(t * Mathf.PI) * 20;
                    GrilledNori.Sheet(a, x - Mathf.Lerp(7, 11, t), y - 4, Mathf.Lerp(14, 22, t), Mathf.Lerp(12, 9, t), 0, i);
                }
            }

            if (Is("flip") && Acting)
            {
                float t = T, lift = Mathf.Sin(t * Mathf.PI) * 12, squash = Mathf.Max(.15f, Mathf.Abs(Mathf.Cos(t * Mathf.PI)));
                float face = t < .5f ? S.FaceA * .2f : S.FaceA;
                for (int i = 0; i < 8; i++)
                {
                    Vector2 p = InPan(i);
                    GrilledNori.Sheet(a, p.x - 11, p.y - 4 * squash - lift, 22, 9 * squash, face, i);
                }

                RamenArt.Chopsticks(a, PanC.x + 70, PanC.y - 40 - lift, PanC.x + 30, PanC.y - 6 - lift);
            }

            if (Done || Acting)
                return;
            if (Is("in") && S.In < 1)
                Arrow(a, BoardAt.x, BoardAt.y - 26);
            else if (Is("fire") && S.Fire < 1)
                Arrow(a, GrArt.KnobAt.x, GrArt.KnobAt.y - 14);
        }
    }

    // ====================================================================== 3. 밥 · 싸기
    internal sealed class NrWrapGame : NrGame
    {
        private static readonly Vector2 Center = new Vector2(150, 104), SoyAt = new Vector2(292, 160);

        public NrWrapGame(KitchenContext k, NrState s) : base(k, s)
        {
            Before(S, 3);
            S.Rice = S.Plated = S.Wrap = S.Soy = 0;
            Add(RbArt.Scoop(v => S.Rice = v, 3, 4, "3~4번 (약 200g)"));
            Add(new Phase
            {
                Key = "plate", Label = "구운 김 접시에 옮기기", Max = 3, Lo = 1, Hi = 1, Zone = "1번", Sound = Sfx.Plop, Act = .6f,
                Set = v => S.Plated = v, Text = v => v >= 1 ? "옮겼어요" : "아직", Note = v => v < 1 ? "김을 옮기지 않았어요" : "자꾸 옮기다 김이 부서졌어요"
            });
            Add(new Phase
            {
                Key = "wrap", Label = "밥 한 숟가락 김에 싸기", Max = 4, Lo = 1, Hi = 2, Zone = "1~2번", Sound = Sfx.Tap, Act = .8f,
                Set = v => S.Wrap = v, Text = v => $"{v:0}번" + (v < 1 ? "" : v <= 2 ? " · 바삭하게 쌌어요" : " · 김이 모자라요"),
                Note = v => v < 1 ? "밥을 김에 싸지 않았어요" : "한꺼번에 너무 많이 싸 김이 눅눅해졌어요"
            });
            Add(new Phase
            {
                Key = "soy", Label = "간장 아주 조금 (선택)", Max = 3, Lo = 0, Hi = 1, Zone = "0~1번", Sound = Sfx.Drip, Act = .5f,
                Set = v => S.Soy = v, Text = v => v >= 1 ? "아주 조금" : "없이", Note = v => "간장을 많이 찍어 김이 눅눅하고 짜요"
            });
        }

        protected override string Hint => "밥 3~4 → 김 옮기기 1 → 싸기 1~2 → 간장 0~1";
        protected override string GoodNote() => S.Toast >= .7f && S.Toast <= 1.4f ? "바삭한 김에 뜨거운 밥을 싸서 먹었어요" : "쌌지만 김 굽기가 아쉬워요";

        public override void Skip()
        {
            S.Rice = 3.5f;
            S.Plated = S.Wrap = 1;
        }

        private Vector2 BowlAt => new Vector2(Center.x - 42, Center.y - 2);
        private Vector2 PanOff => new Vector2(270, 62);

        public override void Art(PixelCanvas a)
        {
            RbArt.Pot(a, 40, 56, 1 - S.Rice / 6f, K.Time);
            Served(a, S, Center.x, Center.y, K.Time);
            // The pan, off the heat, still holding the toasted strips.
            EggplantArt.Pan(a, PanOff.x - 30, PanOff.y, 36, 13);
            if (S.Plated < 1 && !(Is("plate") && Acting))
                for (int i = 0; i < 8; i++)
                    GrilledNori.Sheet(a, PanOff.x - 58 + (i % 4) * 14, PanOff.y - 8 + (i / 4) * 8, 12, 6, S.Toast, i);
            EggplantArt.Plate(a, SoyAt.x, SoyAt.y, 16, 6);
            a.Ellipse(SoyAt.x, SoyAt.y, 10, 3.5f, Rgba(74, 36, 16, 1));
        }

        public override void ArtTop(PixelCanvas a)
        {
            if (Is("rice") && Acting)
            {
                float t = T, x = Mathf.Lerp(40, BowlAt.x, t), y = Mathf.Lerp(52, BowlAt.y - 10, t) - Mathf.Sin(t * Mathf.PI) * 22;
                Mentaiko.Paddle(a, x, y);
                if (t < .8f)
                    RbArt.Lump(a, x + 1, y - 4, 6);
            }

            if (Is("plate") && Acting)
            {
                float t = T;
                for (int i = 0; i < 8; i++)
                {
                    Vector2 from = new Vector2(PanOff.x - 52 + (i % 4) * 14, PanOff.y - 5 + (i / 4) * 8), to = new Vector2(Center.x + 16 + i * 9, Center.y + 4);
                    float x = Mathf.Lerp(from.x, to.x, t), y = Mathf.Lerp(from.y, to.y, t) - Mathf.Sin(t * Mathf.PI) * 18;
                    GrilledNori.Sheet(a, x - 6, y - 6, Mathf.Lerp(12, 13, t), Mathf.Lerp(6, 18, t), S.Toast, i);
                }
            }

            if (Is("wrap") && Acting)
            {
                // A spoonful of rice carried with chopsticks onto a strip, which folds over it.
                int w = Mathf.Min(1, Mathf.FloorToInt(S.Wrap));
                Vector2 to = BiteAt(Center.x, Center.y, w);
                float t = Mathf.Min(1, T * 1.6f), x = Mathf.Lerp(BowlAt.x, to.x, t), y = Mathf.Lerp(BowlAt.y - 14, to.y, t) - Mathf.Sin(t * Mathf.PI) * 20;
                if (T < .62f)
                {
                    RbArt.Lump(a, x, y, 4);
                    RamenArt.Chopsticks(a, x + 26, y - 30, x + 2, y - 2);
                }
                else
                {
                    float f = (T - .62f) / .38f;
                    RbArt.Lump(a, to.x, to.y, 4);
                    GrilledNori.Sheet(a, to.x - 7, to.y - 5 - (1 - f) * 8, 14, 10 * f + 1, S.Toast, 9);
                }
            }

            if (Is("soy") && Acting)
            {
                Vector2 from = BiteAt(Center.x, Center.y, 0);
                float t = T, x = Mathf.Lerp(from.x, SoyAt.x, Mathf.Sin(t * Mathf.PI)), y = Mathf.Lerp(from.y, SoyAt.y - 2, Mathf.Sin(t * Mathf.PI)) - Mathf.Sin(t * Mathf.PI) * 10;
                GrilledNori.Wrapped(a, x, y, S.Toast, 3);
                RamenArt.Chopsticks(a, x + 24, y - 28, x + 2, y - 3);
            }

            if (Done || Acting)
                return;
            if (Is("rice") && S.Rice < 1)
                Arrow(a, 40, 32);
            else if (Is("plate") && S.Plated < 1)
                Arrow(a, PanOff.x - 36, PanOff.y - 18);
            else if (Is("wrap") && S.Wrap < 1)
                Arrow(a, BowlAt.x, BowlAt.y - 30);
            else if (Is("soy") && S.Soy < 1)
                Arrow(a, SoyAt.x, SoyAt.y - 12);
        }
    }
}
