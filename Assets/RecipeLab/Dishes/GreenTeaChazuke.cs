using System;
using UnityEngine;
using static FantasyClinaryArk.Px;

namespace FantasyClinaryArk
{
    /// <summary>
    /// C19 19화 · 오차즈케(차밥) (심야식당 재현 레시피). Source: 뜨거운 밥 1공기(180g), 따뜻한 녹차 200mL, 구운 연어 살 50g, 김가루
    /// 1큰술, 볶은 참깨 약간, 소금 아주 소량. 연어를 완전히 익혀 가시를 빼고 부수고; 밥에 연어·김가루·깨를 얹고; 녹차를 가장자리로
    /// 천천히 붓고; 간을 보고 소금을 아주 조금. Decided here (원문에 없어 정한 값): 다시가 아닌 녹차로, 연어는 기름 없이 팬에
    /// 중약불로 껍질 쪽 3~4분 · 뒤집어 2~3분, 잔가시 3개, 4~6번 부수기, 밥은 주걱 3번(약 180g), 깨 1~2번, 녹차 180~220mL.
    /// (B06 연어 오차즈케는 다시 국물·생연어 버전이라 그림과 순서를 따로 그렸다.)
    /// </summary>
    internal sealed class CzState
    {
        public float Fire = 2, In = 1, Side1 = 3.5f, Flip = 1, Side2 = 2.5f, Bones = 3, Flake = 5, Rice = 3, Salmon = 1, Nori = 1, Sesame = 1,
            Tea = 200, Taste = 1, Salt = 0;
        public Action Changed;

        /// <summary>How done the fillet is: 1 = 완전히 익음 (중약불 3.5분 + 2.5분).</summary>
        public float Cook => (Side1 + Side2) * GrArt.HeatOf(Fire) / 6f;

        public void Reset()
        {
            Fire = In = Side1 = Flip = Side2 = Bones = Flake = Rice = Salmon = Nori = Sesame = Tea = Taste = Salt = 0;
            Changed?.Invoke();
        }

        public string Summary() => $"연어 {GrArt.FireOf(Fire)} {RmState.Mmss(Side1 + Side2)} · 밥 {Rice * RbArt.ScoopG:0}g · 녹차 {Tea:0}mL";
    }

    internal static class GreenTeaChazuke
    {
        public static readonly Color32 TeaC = Hex("#cfc672"), FleshC = Hex("#f4a27a");

        public static PotatoKitchen.CustomCourse Course(Recipe recipe)
        {
            var s = new CzState();
            var course = new PotatoKitchen.CustomCourse
            {
                Dish = "오차즈케(차밥)",
                Stage = recipe.Id,
                FinishLabel = "완성된 오차즈케 보기",
                GoodLine = "후루룩… 녹차 향에 짭짤한 연어, 고소한 김가루. 속이 스르르 풀리네.",
                BadLine = "음… 연어가 덜 익었거나, 차가 너무 적거나 넘쳤어. 가장자리로 200mL쯤, 천천히!",
            };
            s.Changed = () => course.Measure = s.Summary();
            course.Reset = s.Reset;
            course.DrawResult = (art, k) =>
            {
                CzGame.Served(art, s, 150, 96, 1.2f, k.Time);
                k.Parts.Draw(art);
            };
            course.Steps = new[]
            {
                new PotatoKitchen.StepDef
                {
                    Name = "연어 앞뒤로 완전히 굽기", Time = 50, Stove = true, Demo = PotatoKitchen.Demo.Tap,
                    Make = k => new CzGrillGame(k, s),
                    Desc = "연어 50g을 기름 없는 팬에 올리고 중약불(4칸 중 2칸). 껍질 쪽 3~4분, 뒤집어 2~3분은 원문에 없어 정한 참고 시간이에요. 두께에 따라 더 익히고 중심 익힘을 확인해요.",
                    Hint = "중약불 2칸 → 올리기 1 → 3~4분 → 뒤집기 1 → 2~3분", Clue = "1 · 연어를 완전히 익힌다"
                },
                new PotatoKitchen.StepDef
                {
                    Name = "가시 빼고 살 부수기", Time = 40, Demo = PotatoKitchen.Demo.Tap,
                    Make = k => new CzFlakeGame(k, s),
                    Desc = "핀셋으로 잔가시 3개를 하나씩 뽑고, 젓가락으로 4~6번 눌러 한입 크기로 부숴요. 너무 부수면 가루가 돼요.",
                    Hint = "가시 3 → 부수기 4~6", Clue = "1 · 가시를 제거하고 살을 적당히 부순다"
                },
                new PotatoKitchen.StepDef
                {
                    Name = "밥에 연어 · 김가루 · 깨", Time = 40, Demo = PotatoKitchen.Demo.Tap,
                    Make = k => new CzTopGame(k, s),
                    Desc = "뜨거운 밥을 주걱으로 3번(약 180g) 담고, 연어를 올리고, 김가루 1큰술, 볶은 참깨는 1~2번 솔솔.",
                    Hint = "밥 3 → 연어 1 → 김가루 1 → 깨 1~2", Clue = "2 · 따뜻한 밥에 연어를 얹고 김가루와 깨를 뿌린다"
                },
                new PotatoKitchen.StepDef
                {
                    Name = "녹차를 가장자리로 천천히", Time = 30, Demo = PotatoKitchen.Demo.Hold,
                    Make = k => new CzTeaGame(k, s),
                    Desc = "누르고 있는 동안 주전자에서 따뜻한 녹차가 그릇 가장자리로 흘러요. 밥이 반쯤 잠기는 200mL 안팎(180~220mL)에서 떼요.",
                    Hint = "누르고 붓기 → 180~220mL에서 떼기", Clue = "3 · 녹차를 가장자리로 천천히 붓는다"
                },
                new PotatoKitchen.StepDef
                {
                    Name = "간 보고 소금 아주 조금", Time = 30, Demo = PotatoKitchen.Demo.Tap,
                    Make = k => new CzSaltGame(k, s),
                    Desc = "숟가락으로 한 번 떠서 간을 봐요. 싱거우면 소금을 한 꼬집만. 연어가 짭짤하니 안 넣어도 돼요.",
                    Hint = "맛보기 1 → 소금 0~1", Clue = "4 · 간을 보고 소금을 아주 조금 추가한다"
                }
            };
            course.Measure = s.Summary();
            return course;
        }

        /// <summary>
        /// A flake of cooked salmon: an irregular, slightly squashed lump of pale coral flesh, the curved white lines of
        /// its layers showing across it, sometimes with a scrap of the browned surface still along one edge.
        /// </summary>
        public static void Flake(PixelCanvas a, float cx, float cy, float r, int seed)
        {
            float rx = r * (1 + Hash(seed, 3) * .5f), ry = r * (.62f + Hash(seed, 5) * .25f), rot = (Hash(seed, 7) - .5f) * 1.2f;
            float ca = Mathf.Cos(rot), sa = Mathf.Sin(rot);
            bool crust = Hash(seed, 9) < .35f;
            for (int y = Mathf.FloorToInt(cy - rx - 2); y <= cy + rx + 2; y++)
            for (int x = Mathf.FloorToInt(cx - rx - 2); x <= cx + rx + 2; x++)
            {
                float dx = x + .5f - cx, dy = y + .5f - cy;
                float u = (dx * ca + dy * sa) / rx, v = (-dx * sa + dy * ca) / ry;
                float e = u * u + v * v, jag = (Hash(x * 3 + seed, y * 5) - .5f) * .35f;
                if (e > 1 + jag)
                {
                    if (e < 1.5f + jag)
                        a.Blend(x, y, KitchenArt.Out, .6f);
                    continue;
                }

                // The layers run as shallow arcs across the flake.
                float layer = u * 2.2f + v * v * 1.4f + seed * .3f;
                bool line = layer - Mathf.Floor(layer) < .2f;
                Color32 c = line ? Mix(FleshC, Hex("#fbe8da"), .7f) : FleshC;
                if (crust && v < -.5f)
                    c = Hex("#b8642e");
                a.Blend(x, y, DongpoArt.Shade(c, .76f - v * .12f - u * .06f + (line ? .06f : 0), x, y));
            }
        }

        /// <summary>A loose heap of salmon flakes, the far ones drawn first and the middle lifted.</summary>
        public static void Flakes(PixelCanvas a, float cx, float cy, float rx, float ry, int n, int seed = 0, float size = 3.4f)
        {
            var order = new int[n];
            for (int i = 0; i < n; i++)
                order[i] = i;
            Array.Sort(order, (p, q) => Depth(p, seed).CompareTo(Depth(q, seed)));
            foreach (int i in order)
            {
                float ang = Hash(i + seed, 1) * Mathf.PI * 2, d = Mathf.Sqrt(Hash(i + seed, 2));
                Flake(a, cx + Mathf.Cos(ang) * rx * d, cy + Mathf.Sin(ang) * ry * d - (1 - d) * ry * .8f, size * (.8f + Hash(i, seed + 4) * .45f), i * 7 + seed);
            }
        }

        private static float Depth(int i, int seed) => Mathf.Sin(Hash(i + seed, 1) * Mathf.PI * 2) * Mathf.Sqrt(Hash(i + seed, 2));

        /// <summary>김가루: a scatter of small dark-green shreds of laver.</summary>
        public static void NoriBits(PixelCanvas a, float cx, float cy, float rx, float ry, int n, int seed = 0)
        {
            for (int i = 0; i < n; i++)
            {
                float ang = Hash(i + seed, 11) * Mathf.PI * 2, d = Mathf.Sqrt(Hash(i + seed, 12));
                int x = Mathf.RoundToInt(cx + Mathf.Cos(ang) * rx * d), y = Mathf.RoundToInt(cy + Mathf.Sin(ang) * ry * d);
                Color32 c = Hash(i, seed) < .3f ? Hex("#2e4a30") : Hex("#1a2a1e");
                a.Blend(x, y, c);
                if (Hash(i, seed + 1) < .6f)
                    a.Blend(x + 1, y, c);
                if (Hash(i, seed + 2) < .3f)
                    a.Blend(x, y + 1, c);
            }
        }

        /// <summary>볶은 참깨: tiny cream-gold seeds, two pixels long, a darker toasted end on some.</summary>
        public static void Sesame(PixelCanvas a, float cx, float cy, float rx, float ry, int n, int seed = 0)
        {
            for (int i = 0; i < n; i++)
            {
                float ang = Hash(i + seed, 21) * Mathf.PI * 2, d = Mathf.Sqrt(Hash(i + seed, 22));
                int x = Mathf.RoundToInt(cx + Mathf.Cos(ang) * rx * d), y = Mathf.RoundToInt(cy + Mathf.Sin(ang) * ry * d);
                a.Blend(x, y, Hex("#f2dca0"));
                a.Blend(x + 1, y, Hash(i, seed + 3) < .4f ? Hex("#c89a50") : Hex("#e8cc88"));
            }
        }

        /// <summary>
        /// A 급수(side-handled teapot) in reddish 도코나메 clay: round body, a flat lid with a knob, a short spout on the
        /// left and the straight handle sticking out to the right. Drawn rotated by the caller to pour.
        /// </summary>
        public static PixelSprite Kyusu => kyusu ??= Make(46, 30, (x, y) =>
        {
            float X = x + .5f - 22, Y = y + .5f - 18;
            Color32 clay = Hex("#a84c2c");
            // Body.
            if (Sq(X / 13) + Sq(Y / 10) < 1)
            {
                // The seam round the lid opening.
                if (Mathf.Abs(Y + 7) < .6f && Mathf.Abs(X) < 9)
                    return Hex("#5a2410");
                float light = .62f - X / 13 * .2f - Y / 10 * .1f + (Sq((X + 6) / 3) + Sq((Y + 4) / 2) < 1 ? .25f : 0);
                return DongpoArt.Shade(clay, light, x, y);
            }

            // Lid and knob.
            if (Y >= -11 && Y < -8 && Mathf.Abs(X) < 8)
                return DongpoArt.Shade(Hex("#94401e"), .7f - X / 16, x, y);
            if (Y >= -14 && Y < -11 && Mathf.Abs(X) < 2.5f)
                return DongpoArt.Shade(Hex("#8a3a1a"), .66f, x, y);
            // Spout, rising to the left.
            float sx = -X - 11;
            if (sx > 0 && sx < 9 && Mathf.Abs(Y + sx * .55f) < 2.6f - sx * .12f)
                return DongpoArt.Shade(clay, .58f - sx * .02f, x, y);
            // Straight handle out to the right, a little up.
            float hx = X - 12;
            if (hx > 0 && hx < 11 && Mathf.Abs(Y + 2 + hx * .25f) < 2.2f)
                return DongpoArt.Shade(Hex("#8e3e1c"), .56f, x, y);
            return None;
        }, KitchenArt.Out);

        private static PixelSprite kyusu;

        /// <summary>Where the spout's tip sits in the sprite (pixels from its top-left).</summary>
        public static readonly Vector2 SpoutTip = new Vector2(2, 13);
    }

    internal abstract class CzGame : PhaseGame
    {
        protected readonly CzState S;
        protected static readonly Vector2 PanC = GrArt.PanC, ClockAt = GrArt.ClockAt;

        protected CzGame(KitchenContext k, CzState s) : base(k) => S = s;
        protected override void Commit() => S.Changed?.Invoke();

        public static void Before(CzState s, int step)
        {
            if (step > 1 && s.Side2 <= 0)
            {
                s.Fire = 2;
                s.In = s.Flip = 1;
                s.Side1 = 3.5f;
                s.Side2 = 2.5f;
            }

            if (step > 2 && s.Flake <= 0)
            {
                s.Bones = 3;
                s.Flake = 5;
            }

            if (step > 3 && s.Rice <= 0)
            {
                s.Rice = 3;
                s.Salmon = s.Nori = s.Sesame = 1;
            }

            if (step > 4 && s.Tea <= 0)
                s.Tea = 200;
        }

        /// <summary>
        /// The 밥공기 of 오차즈케: white porcelain with an indigo band, the rice heaped inside, the salmon flakes on top
        /// with 김가루 and sesame, and the green tea lapping round it.
        /// </summary>
        public static void Served(PixelCanvas a, CzState s, float cx, float cy, float k, float time)
        {
            float fill = s.Rice / 3f, tea = Mathf.Clamp01(s.Tea / 260f);
            RbArt.Chawan(a, cx, cy, 44 * k, 15 * k, 30 * k, RbArt.Glaze.White, fill, tea, GreenTeaChazuke.TeaC, c =>
            {
                float sink = RbArt.Sink(tea), f = fill * RbArt.Settle(tea);
                float iry = (15 - 2.5f) * k * sink, top = cy + 2 + tea * 2 - iry * (.42f + .45f * Mathf.Min(1, f)) * (1 + .9f * Mathf.Min(1.5f, f)) * .55f;
                if (s.Salmon >= 1)
                    GreenTeaChazuke.Flakes(c, cx + 2 * k, top + 2 * k, 12 * k, 4.5f * k, 14, 3, 3.2f * k);
                if (s.Nori >= 1)
                    GreenTeaChazuke.NoriBits(c, cx - 4 * k, top + 2 * k, 13 * k, 5 * k, 34, 5);
                if (s.Sesame >= 1)
                    GreenTeaChazuke.Sesame(c, cx, top + 3 * k, 14 * k, 6 * k, Mathf.RoundToInt(8 + Mathf.Min(2, s.Sesame) * 6), 7);
                if (s.Salt >= 1)
                    for (int i = 0; i < 6; i++)
                        c.Blend(Mathf.RoundToInt(cx - 6 + Hash(i, 31) * 14), Mathf.RoundToInt(top + 1 + Hash(i, 32) * 6), Hex("#ffffff"));
                JokbalTacoArt.Steam(c, cx, top - 6, 34 * k, tea > 0 ? 1 : .7f, time);
            });
        }
    }

    // ====================================================================== 1. 굽기
    internal sealed class CzGrillGame : CzGame
    {
        private static readonly Vector2 PlateAt = new Vector2(262, 70);

        public CzGrillGame(KitchenContext k, CzState s) : base(k, s)
        {
            S.Reset();
            Add(GrArt.Fire(v => S.Fire = v, 2, "불이 약해 속까지 익지 않아요", "불이 세서 겉만 타고 속은 덜 익어요"));
            Add(new Phase
            {
                Key = "in", Label = "연어 팬에 올리기", Max = 3, Lo = 1, Hi = 1, Zone = "1번 (껍질 쪽부터)", Sound = Sfx.Sizzle, Act = .6f,
                Set = v => S.In = v, Text = v => v >= 1 ? "올렸어요" : "아직", Note = v => v < 1 ? "연어를 올리지 않았어요" : "올렸다 내렸다 해서 살이 부서졌어요"
            });
            Add(new Phase
            {
                Key = "side1", Label = "껍질 쪽 굽기 (분)", Kind = PhaseKind.Timed, Max = 7, Lo = 3, Hi = 4, Rate = .5f, Zone = "3~4분", Sound = Sfx.Sizzle,
                Shout = "옆면이 하얗게 익어 올라와요!", Set = v => S.Side1 = v,
                Text = v => $"{RmState.Mmss(v)} · " + (v < 3 ? "아래만 익었어요" : v <= 4 ? "옆면 반 넘게 익었어요" : "아랫면이 타요"),
                Note = v => v < 3 ? "덜 구워 뒤집을 때 살이 부서져요" : "너무 구워 아랫면이 탔어요"
            });
            Add(new Phase
            {
                Key = "flip", Label = "한 번 뒤집기", Max = 3, Lo = 1, Hi = 1, Zone = "1번", Sound = Sfx.Flip, Act = .6f,
                Set = v => S.Flip = v, Text = v => v >= 1 ? "뒤집었어요" : "아직", Note = v => v < 1 ? "뒤집지 않아 윗면이 날것이에요" : "자꾸 뒤집어 살이 부서졌어요"
            });
            Add(new Phase
            {
                Key = "side2", Label = "뒷면 굽기 (분)", Kind = PhaseKind.Timed, Max = 6, Lo = 2, Hi = 3, Rate = .5f, Zone = "2~3분", Sound = Sfx.Sizzle,
                Weight = 2, Shout = "속까지 익었어요!", Set = v => S.Side2 = v,
                Text = v => $"{RmState.Mmss(v)} · " + (S.Cook < .85f ? "속이 아직 붉어요" : S.Cook <= 1.2f ? "속까지 익었어요" : "퍽퍽해져요"),
                Note = v => v < 2 ? "속이 덜 익었어요. 오차즈케 연어는 완전히 익혀야 해요" : "너무 구워 살이 퍽퍽하고 탔어요"
            });
        }

        protected override string Hint => "중약불 2칸 → 올리기 1 → 3~4분 → 뒤집기 1 → 2~3분";
        protected override string GoodNote() => $"{GrArt.FireOf(S.Fire)}에 {RmState.Mmss(S.Side1)} + {RmState.Mmss(S.Side2)}, 속까지 익혔어요";

        public override void Skip()
        {
            S.Fire = 2;
            S.In = S.Flip = 1;
            S.Side1 = 3.5f;
            S.Side2 = 2.5f;
        }

        private float Heat => GrArt.HeatOf(S.Fire);
        private float FaceA => S.Side1 * Heat / 3.5f;
        private float FaceB => S.Side2 * Heat / 3f;

        public override void Art(PixelCanvas a)
        {
            GrArt.Stove(a, S.Fire, K.Time);
            bool flipping = Is("flip") && Acting;
            if (S.In >= 1 && !flipping)
            {
                // Before the flip the top is the raw side; the front face turns opaque from the pan up as it cooks.
                float top = S.Flip >= 1 ? FaceA : 0, front = Mathf.Min(1, S.Cook) * .55f;
                OchazukeArt.Salmon(a, PanC.x, PanC.y - 4, 46, 16, 9, top, front, 0, 3);
                // The side turns pale and opaque from the pan upward as the heat works through it.
                int fx0 = Mathf.RoundToInt(PanC.x - 23), fy = Mathf.RoundToInt(PanC.y - 4 - 12.5f) + 16, up = Mathf.RoundToInt(9 * Mathf.Clamp01(S.Cook * 1.15f));
                for (int j = 0; j < up; j++)
                    a.FillRect(fx0 + 3, fy + 8 - j, 40, 1, Rgba(248, 210, 188, .5f));
                GrArt.Spits(a, PanC.x, PanC.y + 2, 50, Mathf.Clamp01(Heat * .6f), K.Time, 3);
                JokbalTacoArt.Steam(a, PanC.x, PanC.y - 16, 30, Mathf.Clamp01(S.Cook), K.Time);
            }

            EggplantArt.Plate(a, PlateAt.x, PlateAt.y, 30, 11);
            if (S.In < 1 && !(Is("in") && Acting))
                OchazukeArt.Salmon(a, PlateAt.x, PlateAt.y - 4, 40, 14, 8, 0, 0, 0, 3);
            if (Reached("side1"))
                TacoGame.Clock(a, ClockAt.x, ClockAt.y, S.Side1 + S.Side2);
        }

        public override void ArtTop(PixelCanvas a)
        {
            if (Is("in") && Acting)
            {
                float t = T, x = Mathf.Lerp(PlateAt.x, PanC.x, t), y = Mathf.Lerp(PlateAt.y - 4, PanC.y - 4, t) - Mathf.Sin(t * Mathf.PI) * 22;
                OchazukeArt.Salmon(a, x, y, Mathf.Lerp(40, 46, t), Mathf.Lerp(14, 16, t), Mathf.Lerp(8, 9, t), 0, 0, 0, 3);
                Mentaiko.Paddle(a, x + 6, y + 8);
            }

            if (Is("flip") && Acting)
            {
                float t = T, lift = Mathf.Sin(t * Mathf.PI) * 16, squash = Mathf.Max(.2f, Mathf.Abs(Mathf.Cos(t * Mathf.PI)));
                OchazukeArt.Salmon(a, PanC.x, PanC.y - 4 - lift, 46, 16 * squash, 9 * squash, t < .5f ? 0 : FaceA, .4f, 0, 3);
                RamenArt.Chopsticks(a, PanC.x + 62, PanC.y - 44 - lift, PanC.x + 20, PanC.y - 8 - lift);
            }

            if (Done || Acting)
                return;
            if (Is("fire") && S.Fire < 2)
                Arrow(a, GrArt.KnobAt.x, GrArt.KnobAt.y - 14);
            else if (Is("in") && S.In < 1)
                Arrow(a, PlateAt.x, PlateAt.y - 22);
            else if (Is("flip") && S.Flip < 1)
                Arrow(a, PanC.x, PanC.y - 24);
        }
    }

    // ====================================================================== 2. 가시 · 부수기
    internal sealed class CzFlakeGame : CzGame
    {
        private static readonly Vector2 PlateAt = new Vector2(150, 106);
        private static readonly Vector2[] BoneAt = { new Vector2(-12, -3), new Vector2(0, -4), new Vector2(12, -3) };

        public CzFlakeGame(KitchenContext k, CzState s) : base(k, s)
        {
            Before(S, 2);
            S.Bones = S.Flake = 0;
            Add(new Phase
            {
                Key = "bones", Label = "핀셋으로 잔가시 뽑기", Max = 5, Lo = 3, Hi = 3, Zone = "3개", Sound = Sfx.Peel, Act = .5f,
                Set = v => S.Bones = v, Text = v => $"{Mathf.Min(3, v):0}/3개" + (v > 3 ? " · 살을 뜯었어요" : ""),
                Note = v => v < 3 ? "가시가 남아 목에 걸려요" : "가시 없는 데를 뜯어 살이 너덜너덜해요"
            });
            Add(new Phase
            {
                Key = "flake", Label = "젓가락으로 부수기", Max = 10, Lo = 4, Hi = 6, Zone = "4~6번", Sound = Sfx.Tap, Act = .3f,
                Set = v => S.Flake = v, Text = v => $"{v:0}번 · " + (v < 4 ? "덩어리가 커요" : v <= 6 ? "한입 크기예요" : "가루가 됐어요"),
                Note = v => v < 4 ? "덩어리가 커서 밥과 어울리지 않아요" : "너무 부숴 가루처럼 됐어요"
            });
        }

        protected override string Hint => "가시 3 → 부수기 4~6";
        protected override string GoodNote() => "잔가시를 다 뽑고 한입 크기로 부쉈어요";

        public override void Skip()
        {
            S.Bones = 3;
            S.Flake = 5;
        }

        public override void Art(PixelCanvas a)
        {
            EggplantArt.Plate(a, PlateAt.x, PlateAt.y, 46, 16);
            int f = Mathf.FloorToInt(S.Flake);
            if (f <= 0)
            {
                OchazukeArt.Salmon(a, PlateAt.x, PlateAt.y - 4, 46, 16, 9, 1, .55f, 0, 3);
                int pulled = Mathf.FloorToInt(S.Bones) - (Is("bones") && Acting ? 0 : 0);
                for (int i = Mathf.Min(3, pulled); i < 3; i++)
                {
                    if (Is("bones") && Acting && i == pulled)
                        continue;
                    Vector2 p = PlateAt + BoneAt[i];
                    // A pin bone's tip standing proud of the flesh.
                    a.FillRect(p.x, p.y - 8, 1, 3, Hex("#fbf6ea"));
                    a.FillRect(p.x + 1, p.y - 6, 1, 2, Hex("#e8e0d0"));
                }
            }
            else
            {
                // The fillet breaks into ever smaller pieces: a few big chunks first, crumbs past six.
                int n = Mathf.Min(30, 3 + f * 3);
                float size = f <= 6 ? 7.5f - f * .7f : Mathf.Max(1.6f, 3.3f - (f - 6) * .45f);
                GreenTeaChazuke.Flakes(a, PlateAt.x, PlateAt.y - 1, 14 + f * 1.5f, 5 + f * .4f, n, 5, size);
            }

            // The bones pulled so far, laid on the plate's rim.
            for (int i = 0; i < Mathf.Min(3, Mathf.FloorToInt(S.Bones)); i++)
                a.FillRect(PlateAt.x + 30 + i * 3, PlateAt.y + 4 - i, 1, 5, Hex("#f4eee0"));
        }

        public override void ArtTop(PixelCanvas a)
        {
            if (Is("bones") && !Done)
            {
                int i = Mathf.Min(2, Mathf.FloorToInt(S.Bones));
                Vector2 p = PlateAt + BoneAt[i];
                float lift = Acting ? Mathf.Sin(T * Mathf.PI) * 12 : 6;
                BlArt.Tongs(a, p.x + 22, p.y - 34 - lift, p.x + 1, p.y - 7 - lift, Acting ? 0 : 2);
                if (Acting)
                    a.FillRect(p.x + 1, p.y - 8 - lift, 1, 5, Hex("#fbf6ea"));
            }

            if (Is("flake") && !Done)
            {
                float press = Acting ? Mathf.Sin(T * Mathf.PI) : 0;
                float x = PlateAt.x - 14 + (Mathf.FloorToInt(S.Flake) % 4) * 9;
                RamenArt.Chopsticks(a, x + 30, PlateAt.y - 46 + press * 8, x, PlateAt.y - 10 + press * 4);
            }
        }
    }

    // ====================================================================== 3. 얹기
    internal sealed class CzTopGame : CzGame
    {
        private static readonly Vector2 BowlAt = new Vector2(128, 104), FlakeAt = new Vector2(272, 150), NoriAt = new Vector2(46, 112), SesameAt = new Vector2(46, 152);
        private static readonly Vector2 PotAt = new Vector2(RbArt.PotAt.x, RbArt.PotAt.y - 20);

        public CzTopGame(KitchenContext k, CzState s) : base(k, s)
        {
            Before(S, 3);
            S.Rice = S.Salmon = S.Nori = S.Sesame = 0;
            Add(RbArt.Scoop(v => S.Rice = v, 3, 3, "3번 (약 180g)"));
            Add(new Phase
            {
                Key = "salmon", Label = "연어 얹기", Max = 3, Lo = 1, Hi = 1, Zone = "1번 (50g)", Sound = Sfx.Plop, Act = .6f,
                Set = v => S.Salmon = v, Text = v => v >= 1 ? "얹었어요" : "아직", Note = v => v < 1 ? "연어를 얹지 않았어요" : "연어를 뒤적여 밥이 뭉개졌어요"
            });
            Add(new Phase
            {
                Key = "nori", Label = "김가루 1큰술", Max = 4, Lo = 1, Hi = 1, Zone = "1번", Sound = Sfx.Salt, Act = .5f,
                Set = v => S.Nori = v, Text = v => $"{v:0}큰술", Note = v => v < 1 ? "김가루를 뿌리지 않았어요" : "김가루가 많아 차가 탁해져요"
            });
            Add(new Phase
            {
                Key = "sesame", Label = "볶은 참깨 약간", Max = 5, Lo = 1, Hi = 2, Zone = "1~2번", Sound = Sfx.Salt, Act = .4f,
                Set = v => S.Sesame = v, Text = v => $"{v:0}번" + (v > 2 ? " · 깨가 너무 많아요" : ""), Note = v => v < 1 ? "깨를 뿌리지 않았어요" : "깨가 너무 많아 차 맛을 가려요"
            });
        }

        protected override string Hint => "밥 3 → 연어 1 → 김가루 1 → 깨 1~2";
        protected override string GoodNote() => "밥에 연어를 얹고 김가루와 깨를 뿌렸어요";

        public override void Skip()
        {
            S.Rice = 3;
            S.Salmon = S.Nori = S.Sesame = 1;
        }

        public override void Art(PixelCanvas a)
        {
            RbArt.Pot(a, PotAt.x, PotAt.y, 1 - S.Rice / 6f, K.Time);
            Served(a, S, BowlAt.x, BowlAt.y, 1, K.Time);
            EggplantArt.Plate(a, FlakeAt.x, FlakeAt.y, 26, 9);
            if (S.Salmon < 1 && !(Is("salmon") && Acting))
                GreenTeaChazuke.Flakes(a, FlakeAt.x, FlakeAt.y - 2, 15, 4.5f, 14, 3);
            EggplantArt.Plate(a, NoriAt.x, NoriAt.y, 18, 7);
            GreenTeaChazuke.NoriBits(a, NoriAt.x, NoriAt.y - 1, 11, 3.5f, S.Nori >= 1 ? 22 : 60, 9);
            EggplantArt.Plate(a, SesameAt.x, SesameAt.y, 18, 7);
            GreenTeaChazuke.Sesame(a, SesameAt.x, SesameAt.y - 1, 11, 3.5f, Mathf.RoundToInt(40 - Mathf.Min(3, S.Sesame) * 6), 4);
        }

        public override void ArtTop(PixelCanvas a)
        {
            if (Is("rice") && Acting)
            {
                float t = T, x = Mathf.Lerp(PotAt.x, BowlAt.x, t), y = Mathf.Lerp(PotAt.y - 4, BowlAt.y - 12, t) - Mathf.Sin(t * Mathf.PI) * 24;
                Mentaiko.Paddle(a, x, y);
                if (t < .8f)
                    RbArt.Lump(a, x + 1, y - 4, 6);
            }

            if (Is("salmon") && Acting)
            {
                float t = T, x = Mathf.Lerp(FlakeAt.x, BowlAt.x, t), y = Mathf.Lerp(FlakeAt.y - 4, BowlAt.y - 14, t) - Mathf.Sin(t * Mathf.PI) * 22;
                GreenTeaChazuke.Flakes(a, x, y, 10, 3.5f, 12, 3);
                RamenArt.Chopsticks(a, x + 28, y - 30, x + 3, y - 2);
            }

            if (Is("nori") && Acting || Is("sesame") && Acting)
            {
                bool nori = Is("nori");
                Vector2 from = nori ? NoriAt : SesameAt;
                float t = T, x = Mathf.Lerp(from.x, BowlAt.x - 6, Mathf.Min(1, t * 1.7f)), y = Mathf.Lerp(from.y - 4, BowlAt.y - 28, Mathf.Min(1, t * 1.7f));
                float tip = t > .6f ? (t - .6f) / .4f : 0;
                DongpoArt.Spoon(a, x, y, nori ? Hex("#1e2e22") : Hex("#ecd498"), tip);
                if (tip > .1f)
                {
                    for (int i = 0; i < 8; i++)
                    {
                        float fy = y + 3 + Hash(i, 61) * 14 * tip;
                        a.Blend(Mathf.RoundToInt(x - 4 + Hash(i, 62) * 8), Mathf.RoundToInt(fy), nori ? Hex("#1a2a1e") : Hex("#f2dca0"));
                    }
                }
            }

            if (Done || Acting)
                return;
            if (Is("rice") && S.Rice < 1)
                Arrow(a, PotAt.x, PotAt.y - 20);
            else if (Is("salmon") && S.Salmon < 1)
                Arrow(a, FlakeAt.x, FlakeAt.y - 16);
            else if (Is("nori") && S.Nori < 1)
                Arrow(a, NoriAt.x, NoriAt.y - 14);
            else if (Is("sesame") && S.Sesame < 1)
                Arrow(a, SesameAt.x, SesameAt.y - 14);
        }
    }

    // ====================================================================== 4. 녹차 붓기
    internal sealed class CzTeaGame : CzGame
    {
        private static readonly Vector2 BowlAt = new Vector2(150, 110), PotRest = new Vector2(264, 140);
        private float pour;

        public CzTeaGame(KitchenContext k, CzState s) : base(k, s)
        {
            Before(S, 4);
            S.Tea = 0;
            Add(new Phase
            {
                Key = "tea", Label = "녹차 (mL)", Kind = PhaseKind.Hold, Max = 320, Lo = 180, Hi = 220, Rate = 40, Zone = "180~220mL",
                Sound = Sfx.Pour, Shout = "떼기!", Set = v => S.Tea = v,
                Text = v => $"{v:0}mL · " + (v < 120 ? "밥이 드러나요" : v < 180 ? "조금 더" : v <= 220 ? "밥이 반쯤 잠겼어요" : v < 260 ? "국물이 많아요" : "넘칠 것 같아요"),
                Note = v => v < 180 ? "차가 모자라 밥이 뻑뻑해요" : "차를 너무 부어 싱겁고 넘칠 듯해요"
            });
        }

        protected override string Hint => "누르고 붓기 → 180~220mL에서 떼기";
        protected override string GoodNote() => $"녹차 {S.Tea:0}mL를 가장자리로 천천히 부었어요";
        public override void Skip() => S.Tea = 200;

        protected override void Tick(float dt) => pour = Holding ? Mathf.Min(1, pour + dt * 4) : Mathf.Max(0, pour - dt * 4);

        public override void Art(PixelCanvas a)
        {
            // A folded cloth under the teapot's resting place.
            a.FillRect(PotRest.x - 24, PotRest.y + 6, 48, 10, KitchenArt.Out);
            a.FillRect(PotRest.x - 23, PotRest.y + 7, 46, 8, Hex("#d8cfc0"));
            a.FillRect(PotRest.x - 23, PotRest.y + 10, 46, 1, Hex("#b8ad9c"));
            Served(a, S, BowlAt.x, BowlAt.y, 1.15f, K.Time);
            if (pour <= .05f)
                a.Blit(GreenTeaChazuke.Kyusu, PotRest.x - 23, PotRest.y - 22);
        }

        public override void ArtTop(PixelCanvas a)
        {
            if (pour <= .05f)
            {
                if (!Done && S.Tea <= 0)
                    Arrow(a, PotRest.x, PotRest.y - 30);
                return;
            }

            // The pot lifted over the bowl's far edge and tipped; a thin stream runs down the inside wall, not onto the rice.
            Vector2 edge = new Vector2(BowlAt.x + 40, BowlAt.y - 1);
            float r = -.75f * pour;
            Vector2 at = Vector2.Lerp(PotRest, new Vector2(edge.x + 26, edge.y - 40), pour);
            a.BlitRotated(GreenTeaChazuke.Kyusu, Mathf.Round(at.x), Mathf.Round(at.y), r, -23, -16);
            if (pour > .6f)
            {
                // The spout tip after rotating the sprite about its middle.
                Vector2 o = GreenTeaChazuke.SpoutTip - new Vector2(23, 16);
                float c = Mathf.Cos(r), s = Mathf.Sin(r);
                Vector2 tip = at + new Vector2(o.x * c - o.y * s, o.x * s + o.y * c);
                float len = edge.y - tip.y;
                for (int i = 0; i < len; i++)
                {
                    float f = i / Mathf.Max(1, len);
                    int x = Mathf.RoundToInt(Mathf.Lerp(tip.x, edge.x, f * f) + Mathf.Sin(K.Time * 20 + i * .7f) * .4f), y = Mathf.RoundToInt(tip.y + i);
                    a.Blend(x, y, DongpoArt.Shade(GreenTeaChazuke.TeaC, .78f, x, y), .9f);
                    a.Blend(x + 1, y, DongpoArt.Shade(GreenTeaChazuke.TeaC, .62f, x, y), .7f);
                }

                // Where it meets the tea, a small swirl of ripples.
                float ph = K.Time * 6 % 1;
                a.Ellipse(edge.x, edge.y + 1, 3 + ph * 4, 1 + ph * 1.2f, Rgba(255, 251, 232, .35f * (1 - ph)));
            }
        }
    }

    // ====================================================================== 5. 간 · 소금
    internal sealed class CzSaltGame : CzGame
    {
        private static readonly Vector2 BowlAt = new Vector2(140, 108), SaltAt = new Vector2(276, 146);

        public CzSaltGame(KitchenContext k, CzState s) : base(k, s)
        {
            Before(S, 5);
            S.Taste = S.Salt = 0;
            Add(new Phase
            {
                Key = "taste", Label = "한 숟가락 맛보기", Max = 3, Lo = 1, Hi = 1, Zone = "1번", Sound = Sfx.Tap, Act = .9f,
                Set = v => S.Taste = v, Text = v => v >= 1 ? "슴슴하고 고소해요" : "아직", Note = v => v < 1 ? "간을 보지 않았어요" : "자꾸 떠먹어 그릇이 비었어요"
            });
            Add(new Phase
            {
                Key = "salt", Label = "소금 한 꼬집 (선택)", Max = 4, Lo = 0, Hi = 1, Zone = "0~1번", Sound = Sfx.Salt, Act = .5f,
                Set = v => S.Salt = v, Text = v => v < 1 ? "없이" : v <= 1 ? "한 꼬집" : "짜요", Note = v => "소금을 많이 넣어 짜요"
            });
        }

        protected override string Hint => "맛보기 1 → 소금 0~1";
        protected override string GoodNote() => S.Salt >= 1 ? "간을 보고 소금을 한 꼬집 더했어요" : "간을 보니 연어 간으로 충분했어요";
        public override void Skip() => S.Taste = 1;

        public override void Art(PixelCanvas a)
        {
            Served(a, S, BowlAt.x, BowlAt.y, 1.15f, K.Time);
            EggplantArt.Plate(a, SaltAt.x, SaltAt.y, 16, 6);
            a.Ellipse(SaltAt.x, SaltAt.y - 1, 9, 3, Hex("#f4f2ee"));
            for (int i = 0; i < 10; i++)
                a.Blend(Mathf.RoundToInt(SaltAt.x - 7 + Hash(i, 71) * 14), Mathf.RoundToInt(SaltAt.y - 3 + Hash(i, 72) * 4), Hex("#ffffff"));
        }

        public override void ArtTop(PixelCanvas a)
        {
            if (Is("taste") && Acting)
            {
                // The spoon dips at the edge, lifts with tea and rice, and goes off to taste.
                float t = T, dip = t < .4f ? t / .4f : 1, up = t > .4f ? (t - .4f) / .6f : 0;
                float x = BowlAt.x - 18 + dip * 6 + up * 40, y = BowlAt.y - 26 + dip * 22 - up * 60;
                DjArt.Spoon(a, x, y, GreenTeaChazuke.TeaC, dip >= 1);
            }

            if (Is("salt") && Acting)
            {
                float t = T, x = Mathf.Lerp(SaltAt.x, BowlAt.x + 4, Mathf.Min(1, t * 1.8f)), y = Mathf.Lerp(SaltAt.y - 10, BowlAt.y - 40, Mathf.Min(1, t * 1.8f));
                a.Blit(HandDown, Mathf.Round(x - 6), Mathf.Round(y - 14));
                if (t > .55f)
                    for (int i = 0; i < 6; i++)
                        a.Blend(Mathf.RoundToInt(x - 2 + Hash(i, 81) * 5), Mathf.RoundToInt(y + 2 + ((t - .55f) * 40 + Hash(i, 82) * 10) % 24), Hex("#ffffff"));
            }

            if (Done || Acting)
                return;
            if (Is("taste") && S.Taste < 1)
                Arrow(a, BowlAt.x, BowlAt.y - 40);
            else if (Is("salt") && S.Salt < 1)
                Arrow(a, SaltAt.x, SaltAt.y - 14);
        }
    }
}
