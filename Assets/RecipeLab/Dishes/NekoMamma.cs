using System;
using UnityEngine;
using static FantasyClinaryArk.Px;

namespace FantasyClinaryArk
{
    /// <summary>
    /// C03 03화 · 고양이 맘마 (심야식당 재현 레시피). Source: 갓 지은 따뜻한 밥 1공기(약 200g)를 작은 그릇에; 가쓰오부시 4~5g을 한 움큼
    /// 소복하게; 간장 1~2작은술을 가장자리부터 조금씩 뿌리고 바로; 쪽파는 취향. 포인트: 밥 김에 가쓰오부시가 살짝 흔들리는 모습.
    /// Decided here (원문에 없어 정한 값): 주걱 한 번 = 약 60g이라 3~4번, 위를 둥글게 1~2번, 한 줌 = 약 1.5g이라 3줌,
    /// 간장 한 번 = ½작은술이라 2~4번, 쪽파 0~1번.
    /// </summary>
    internal sealed class NkState
    {
        public float Rice = 3.5f, Shape = 1, Flakes = 3, Watch = 1, Soy = 3, Negi = 0;
        public Action Changed;

        public void Reset()
        {
            Rice = Shape = Flakes = Watch = Soy = Negi = 0;
            Changed?.Invoke();
        }

        public string Summary() => $"밥 {Rice * RbArt.ScoopG:0}g · 가쓰오부시 {Flakes * 1.5f:0.#}g · 간장 {Soy * .5f:0.#}작은술" + (Negi >= 1 ? " · 쪽파" : "");
    }

    internal static class NekoMamma
    {
        public static readonly Color32 FlakeC = Hex("#e6b09a"), FlakeLight = Hex("#f8dccb"), SoakC = Hex("#8a4a28");

        public static PotatoKitchen.CustomCourse Course(Recipe recipe)
        {
            var s = new NkState();
            var course = new PotatoKitchen.CustomCourse
            {
                Dish = "고양이 맘마",
                Stage = recipe.Id,
                FinishLabel = "완성된 고양이 맘마 보기",
                GoodLine = "김에 가쓰오부시가 살랑살랑 춤을 춰! 간장 밴 밥 한 입… 이름은 고양이 밥인데 사람이 더 좋아하겠어.",
                BadLine = "음… 가쓰오부시가 적거나 간장이 흥건해. 따뜻한 밥에 한 움큼 소복하게, 간장은 가장자리부터 조금씩!",
            };
            s.Changed = () => course.Measure = s.Summary();
            course.Reset = s.Reset;
            course.DrawResult = (art, k) =>
            {
                NkGame.Bowl(art, s, 150, 100, 1.25f, k.Time);
                k.Parts.Draw(art);
            };
            course.Steps = new[]
            {
                new PotatoKitchen.StepDef
                {
                    Name = "따뜻한 밥을 작은 그릇에", Time = 35, Demo = PotatoKitchen.Demo.Tap,
                    Make = k => new NkRiceGame(k, s),
                    Desc = "갓 지은 밥을 주걱으로 3~4번(약 200g) 떠서 작은 그릇에 담고, 주걱으로 위를 1~2번 둥글게 다듬어요.",
                    Hint = "밥 3~4번 → 둥글게 1~2번", Clue = "1 · 갓 지은 따뜻한 밥을 작은 그릇에"
                },
                new PotatoKitchen.StepDef
                {
                    Name = "가쓰오부시 한 움큼 소복하게", Time = 35, Demo = PotatoKitchen.Demo.Tap,
                    Make = k => new NkFlakeGame(k, s),
                    Desc = "봉지에서 가쓰오부시를 3줌(약 4~5g) 집어 밥 위에 소복하게 올려요. 밥 김에 가쓰오부시가 살랑거려요.",
                    Hint = "가쓰오부시 3줌", Clue = "2 · 가쓰오부시를 한 움큼 소복하게"
                },
                new PotatoKitchen.StepDef
                {
                    Name = "간장을 가장자리부터 조금씩", Time = 35, Demo = PotatoKitchen.Demo.Tap,
                    Make = k => new NkSoyGame(k, s),
                    Desc = "간장을 가장자리부터 한 바퀴 돌며 ½작은술씩 2~4번(1~2작은술) 뿌려요. 쪽파는 원하면 올려요.",
                    Hint = "간장 2~4번 → 쪽파 0~1", Clue = "3 · 간장을 가장자리부터 조금씩, 쪽파는 취향"
                }
            };
            course.Measure = s.Summary();
            return course;
        }

        /// <summary>
        /// One shaving of 가쓰오부시: a thin translucent rosy-tan curl, lighter along its top edge, darker on the underside where
        /// it rolls. <paramref name="wave"/> makes it flutter in the steam; <paramref name="soak"/> darkens and flattens it with soy.
        /// </summary>
        public static void Flake(PixelCanvas a, float x, float y, float len, float ang, float curl, float soak, int seed)
        {
            Color32 c = Mix(Mix(FlakeC, FlakeLight, Hash(seed, 3) * .7f), SoakC, Mathf.Clamp01(soak) * .8f);
            float ca = Mathf.Cos(ang), sa = Mathf.Sin(ang), cu = curl * (1 - Mathf.Clamp01(soak) * .7f);
            for (float t = 0; t <= len; t += .5f)
            {
                float u = t / len;
                float off = Mathf.Sin(u * Mathf.PI) * cu;
                float px = x + ca * t - sa * off, py = y + sa * t + ca * off;
                int ix = Mathf.RoundToInt(px), iy = Mathf.RoundToInt(py);
                // A thin shaving two pixels wide: lit face, its shaded underside, a faint shadow under that.
                a.Blend(ix, iy + 2, KitchenArt.Out, .2f);
                a.Blend(ix, iy + 1, DongpoArt.Shade(c, .62f, ix, iy + 1), .9f);
                a.Blend(ix, iy, DongpoArt.Shade(c, u < .12f || u > .88f ? .72f : .9f + (Hash(ix, iy) - .5f) * .12f, ix, iy), .95f);
            }

            a.Blend(Mathf.RoundToInt(x + ca * len), Mathf.RoundToInt(y + sa * len + 1), KitchenArt.Out, .3f);
        }

        /// <summary>
        /// A soft heap of <paramref name="n"/> shavings on the rice, highest in the middle, every one fluttering in the
        /// steam (<paramref name="steam"/>). Soy (<paramref name="soy"/>, 1 = the right amount) soaks the outer ones first.
        /// </summary>
        public static void Heap(PixelCanvas a, float cx, float cy, float rx, float ry, int n, float steam, float soy, float time, int seed = 0)
        {
            var order = new int[n];
            for (int i = 0; i < n; i++)
                order[i] = i;
            Array.Sort(order, (p, q) => Hash(seed, p).CompareTo(Hash(seed, q)));
            for (int k = 0; k < n; k++)
            {
                int i = order[k];
                float ang0 = Hash(i, 11 + seed) * Mathf.PI * 2, d = Mathf.Sqrt(Hash(13 + seed, i));
                float lift = (1 - d) * ry * 1.4f + (k / (float)n) * 3;
                float x = cx + Mathf.Cos(ang0) * d * rx, y = cy + Mathf.Sin(ang0) * d * ry - lift;
                float flutter = Mathf.Sin(time * (2.2f + Hash(i, 5)) + i) * steam;
                float ang = (Hash(i, 7) - .5f) * 2.4f + flutter * .35f;
                float curl = (1.2f + Hash(i, 2) * 1.6f) * (1 + flutter * .5f) * (Hash(i, 4) < .5f ? 1 : -1);
                float soak = soy * (.35f + d * .9f) * (Hash(i, 8) < .8f ? 1 : .5f);
                Flake(a, x - 3, y, 5 + Hash(3, i) * 4, ang, curl, soak, i + seed);
            }
        }

        /// <summary>A plain kraft-paper pouch of 가쓰오부시, rolled open at the top with the flakes showing.</summary>
        public static void Pouch(PixelCanvas a, float cx, float cy, float left, float time)
        {
            float x0 = Mathf.Round(cx - 20), y0 = Mathf.Round(cy - 24);
            a.Ellipse(cx + 3, cy + 26, 20, 4, Rgba(0, 0, 0, .3f));
            a.FillRect(x0 - 1, y0 - 1, 42, 52, KitchenArt.Out);
            for (int y = 0; y < 50; y++)
            for (int x = 0; x < 40; x++)
            {
                bool roll = y < 6;
                float light = roll ? .9f - (y % 3) * .08f : .72f - x / 40f * .2f + (x < 4 ? .12f : 0);
                Color32 c = Hex("#c8a070");
                // A clear window showing the flakes inside.
                if (!roll && x > 8 && x < 32 && y > 16 && y < 40)
                    c = Mix(FlakeC, FlakeLight, Hash(x / 2, y / 2 + 3) * .8f);
                a.Blend((int)x0 + x, (int)y0 + y, DongpoArt.Shade(c, light, (int)x0 + x, (int)y0 + y));
            }

            a.FillRect(x0 + 8, y0 + 16, 24, 1, KitchenArt.Out, .5f);
            a.FillRect(x0 + 8, y0 + 40, 24, 1, KitchenArt.Out, .5f);
            // Flakes peeking out of the open mouth.
            if (left > 0)
                Heap(a, cx, y0 + 2, 15, 2, Mathf.RoundToInt(6 + left * 6), .2f, 0, time, 7);
        }
    }

    internal abstract class NkGame : PhaseGame
    {
        protected readonly NkState S;
        protected static readonly Vector2 BowlAt = new Vector2(132, 104);
        protected const float Rx = 42, Ry = 15, Depth = 28;

        protected NkGame(KitchenContext k, NkState s) : base(k) => S = s;
        protected override void Commit() => S.Changed?.Invoke();

        public static void Before(NkState s, int step)
        {
            if (step > 1 && s.Rice <= 0)
            {
                s.Rice = 3.5f;
                s.Shape = 1;
            }

            if (step > 2 && s.Flakes <= 0)
            {
                s.Flakes = 3;
                s.Watch = 1;
            }
        }

        /// <summary>The bowl with everything on it so far; <paramref name="k"/> scales it about its centre (the result is bigger).</summary>
        public static void Bowl(PixelCanvas a, NkState s, float cx, float cy, float k, float time, float soyOverride = -1)
        {
            float fill = s.Rice / 3.5f * (s.Shape > 2 ? .85f : 1);
            float soy = soyOverride >= 0 ? soyOverride : s.Soy;
            RbArt.Chawan(a, cx, cy, Rx * k, Ry * k, Depth * k, RbArt.Glaze.Ruri, fill, 0, default, c =>
            {
                float irx = (Rx - 3) * k, iry = (Ry - 2.5f) * k;
                float top = cy + 2 - iry * (.42f + .45f * Mathf.Min(1, fill)) * (1 + .9f * Mathf.Min(1.5f, fill)) * .55f;
                // Soy soaks into the rice round the edge where it was poured.
                if (soy > 0)
                    for (int i = 0; i < 26; i++)
                    {
                        float ang = i / 26f * Mathf.PI * 2, d = .62f + Hash(i, 3) * .12f;
                        float x = cx + Mathf.Cos(ang) * irx * d * (.84f), y = cy + 2 + Mathf.Sin(ang) * iry * d * .9f;
                        if (Hash(i, 9) < Mathf.Min(1, soy / 3f))
                            c.Ellipse(x, y, 2.5f, 1.2f, Rgba(122, 64, 30, .55f * Mathf.Min(1.4f, soy / 3f)));
                    }

                if (s.Flakes > 0)
                {
                    int n = Mathf.RoundToInt(Mathf.Min(6, s.Flakes) * 9 * k);
                    NekoMamma.Heap(c, cx, top + 6 * k, irx * .55f * Mathf.Min(1.3f, .7f + s.Flakes * .1f), iry * .5f, n, 1, soy / 3f, time);
                }

                if (s.Negi >= 1)
                    OchazukeArt.RingPile(c, cx + 4 * k, top + 2 * k, 7 * k, 3 * k, Mathf.RoundToInt(9 * Mathf.Min(2, s.Negi)), 3);
                // Steam keeps rising off the hot rice.
                JokbalTacoArt.Steam(c, cx, top - 4, irx, .9f, time);
            });
        }
    }

    // ====================================================================== 1. 밥 담기
    internal sealed class NkRiceGame : NkGame
    {
        public NkRiceGame(KitchenContext k, NkState s) : base(k, s)
        {
            S.Reset();
            Add(RbArt.Scoop(v => S.Rice = v, 3, 4, "3~4번 (약 200g)"));
            Add(new Phase
            {
                Key = "shape", Label = "주걱으로 위를 둥글게", Max = 4, Lo = 1, Hi = 2, Zone = "1~2번", Sound = Sfx.Tap, Act = .45f,
                Set = v => S.Shape = v, Text = v => v < 1 ? "울퉁불퉁해요" : v <= 2 ? "봉긋해요" : "꾹꾹 눌러 납작해요",
                Note = v => v < 1 ? "밥이 울퉁불퉁해 가쓰오부시가 흘러내려요" : "꾹꾹 눌러 밥알이 뭉개졌어요"
            });
        }

        protected override string Hint => "밥 3~4번 → 둥글게 1~2번";
        protected override string GoodNote() => $"따뜻한 밥 약 {S.Rice * RbArt.ScoopG:0}g을 작은 그릇에 봉긋하게 담았어요";

        public override void Skip()
        {
            S.Rice = 3.5f;
            S.Shape = 1;
        }

        public override void Art(PixelCanvas a)
        {
            float left = 1 - S.Rice / 6f;
            RbArt.Pot(a, RbArt.PotAt.x, RbArt.PotAt.y, left, K.Time);
            Bowl(a, S, BowlAt.x, BowlAt.y, 1, K.Time);
            if (!(Is("rice") && Acting) && !(Is("shape") && Acting))
                Mentaiko.Paddle(a, RbArt.PotAt.x + 26, RbArt.PotAt.y - 2);
        }

        public override void ArtTop(PixelCanvas a)
        {
            if (Is("rice") && Acting)
                RbArt.ScoopAnim(a, T, BowlAt);
            if (Is("shape") && Acting)
            {
                // The back of the paddle smoothing the top in a little arc.
                float x = BowlAt.x - 12 + T * 24, y = BowlAt.y - 14 + Mathf.Sin(T * Mathf.PI) * -3;
                Mentaiko.Paddle(a, x, y);
            }

            if (Done || Acting)
                return;
            if (Is("rice") && S.Rice < 1)
                Arrow(a, RbArt.PotAt.x, RbArt.PotAt.y - 22);
            else if (Is("shape") && S.Shape < 1)
                Arrow(a, BowlAt.x, BowlAt.y - 30);
        }
    }

    // ====================================================================== 2. 가쓰오부시
    internal sealed class NkFlakeGame : NkGame
    {
        private static readonly Vector2 PouchAt = new Vector2(262, 104);

        public NkFlakeGame(KitchenContext k, NkState s) : base(k, s)
        {
            Before(S, 2);
            S.Flakes = S.Watch = 0;
            Add(new Phase
            {
                Key = "flakes", Label = "가쓰오부시 한 줌씩", Max = 6, Lo = 3, Hi = 3, Zone = "3줌 (약 4~5g)", Sound = Sfx.Salt, Act = .55f,
                Set = v => S.Flakes = v, Text = v => $"{v:0}줌 · 약 {v * 1.5f:0.#}g" + (v < 3 ? " · 밥이 보여요" : v > 3 ? " · 너무 수북해요" : " · 소복해요"),
                Note = v => v < 3 ? "가쓰오부시가 적어 밥이 휑해요" : "가쓰오부시가 너무 많아 퍽퍽하고 짜요"
            });
            Add(new Phase { Key = "watch", Label = "김에 살랑이는 가쓰오부시", Kind = PhaseKind.Anim, Dur = 2.2f, Graded = false, Set = v => S.Watch = v });
        }

        protected override string Hint => "가쓰오부시 3줌";
        protected override string GoodNote() => $"가쓰오부시 약 {S.Flakes * 1.5f:0.#}g을 소복하게 올렸어요";

        public override void Skip()
        {
            S.Flakes = 3;
            S.Watch = 1;
        }

        public override void Art(PixelCanvas a)
        {
            Bowl(a, S, BowlAt.x, BowlAt.y, 1, K.Time);
            NekoMamma.Pouch(a, PouchAt.x, PouchAt.y, 1 - S.Flakes / 6f, K.Time);
        }

        public override void ArtTop(PixelCanvas a)
        {
            if (Is("flakes") && Acting)
            {
                // A pinch carried from the pouch and let go over the rice.
                float t = T, x = Mathf.Lerp(PouchAt.x, BowlAt.x + 4, t), y = Mathf.Lerp(PouchAt.y - 26, BowlAt.y - 26, t) - Mathf.Sin(t * Mathf.PI) * 18;
                if (t < .7f)
                    NekoMamma.Heap(a, x, y + 10, 6, 2, 6, .4f, 0, K.Time, 4);
                else
                    for (int i = 0; i < 6; i++)
                        NekoMamma.Flake(a, x - 6 + i * 2, y + 10 + (t - .7f) * 50 + Hash(i, 3) * 6, 5, Hash(i, 5) * 2, 1.5f, 0, i);
                a.Blit(HandDown, Mathf.Round(x - 8), Mathf.Round(y - 12));
            }

            if (Done || Acting)
                return;
            if (Is("flakes") && S.Flakes < 3)
                Arrow(a, PouchAt.x, PouchAt.y - 36);
        }
    }

    // ====================================================================== 3. 간장 · 쪽파
    internal sealed class NkSoyGame : NkGame
    {
        private static readonly Vector2 SoyAt = new Vector2(250, 108), NegiAt = new Vector2(276, 150);

        public NkSoyGame(KitchenContext k, NkState s) : base(k, s)
        {
            Before(S, 3);
            S.Soy = S.Negi = 0;
            Add(new Phase
            {
                Key = "soy", Label = "간장 가장자리부터", Max = 7, Lo = 2, Hi = 4, Zone = "2~4번 (1~2작은술)", Sound = Sfx.Drip, Act = .55f,
                Set = v => S.Soy = v, Text = v => $"{v * .5f:0.#}작은술" + (v < 2 ? " · 싱거워요" : v > 4 ? " · 흥건해요" : " · 촉촉하게 뱄어요"),
                Note = v => v < 2 ? "간장이 적어 밥이 싱거워요" : "간장이 많아 바닥에 고이고 짜요"
            });
            Add(new Phase
            {
                Key = "negi", Label = "다진 쪽파 (선택)", Max = 3, Lo = 0, Hi = 1, Zone = "0~1번", Sound = Sfx.Salt, Act = .5f,
                Set = v => S.Negi = v, Text = v => v >= 1 ? "올렸어요" : "없이", Note = v => "쪽파가 너무 많아 가쓰오부시가 가려요"
            });
        }

        protected override string Hint => "간장 2~4번 → 쪽파 0~1";
        protected override string GoodNote() => $"간장 {S.Soy * .5f:0.#}작은술을 가장자리부터 둘렀어요" + (S.Negi >= 1 ? " · 쪽파" : "");

        public override void Skip() => S.Soy = 3;

        public override void Art(PixelCanvas a)
        {
            Bowl(a, S, BowlAt.x, BowlAt.y, 1, K.Time);
            if (!(Is("soy") && Acting))
                a.Blit(YukjeonArt.Bottle(6), SoyAt.x - 6, SoyAt.y - 20);
            EggplantArt.Plate(a, NegiAt.x, NegiAt.y + 2, 20, 8);
            if (S.Negi < 1 && !(Is("negi") && Acting))
                OchazukeArt.RingPile(a, NegiAt.x, NegiAt.y, 9, 3, 16, 5);
        }

        public override void ArtTop(PixelCanvas a)
        {
            if (Is("soy") && Acting)
            {
                // Round the rim a quarter turn at a time, a thin stream falling on the edge.
                float ang = Mathf.PI * (.15f + (Mathf.Repeat(S.Soy, 4) + T) * .5f);
                float tx = BowlAt.x + Mathf.Cos(ang) * (Rx - 12), ty = BowlAt.y + 2 + Mathf.Sin(ang) * (Ry - 5);
                float tilt = -2.2f * Mathf.Sin(Mathf.Min(1, T * 1.6f) * Mathf.PI * .5f);
                a.BlitRotated(YukjeonArt.Bottle(6), tx + 6, ty - 24, tilt, -6, -20);
                if (T > .3f && T < .9f)
                    for (float y = ty - 14; y < ty; y++)
                        a.FillRect(Mathf.Round(tx), y, 1, 1, Hex("#4a2410"));
            }

            if (Is("negi") && Acting)
            {
                float t = T, x = Mathf.Lerp(NegiAt.x, BowlAt.x + 4, t), y = Mathf.Lerp(NegiAt.y - 4, BowlAt.y - 24, t) - Mathf.Sin(t * Mathf.PI) * 18;
                OchazukeArt.RingPile(a, x, y, 5, 2, 8, 6);
                a.Blit(HandDown, Mathf.Round(x - 8), Mathf.Round(y - 20));
            }

            if (Done || Acting)
                return;
            if (Is("soy") && S.Soy < 2)
                Arrow(a, SoyAt.x, SoyAt.y - 26);
            else if (Is("negi") && S.Negi < 1)
                Arrow(a, NegiAt.x, NegiAt.y - 14);
        }
    }
}
