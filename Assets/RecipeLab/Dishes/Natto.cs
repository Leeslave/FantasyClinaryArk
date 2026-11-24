using System;
using UnityEngine;
using static FantasyClinaryArk.Px;

namespace FantasyClinaryArk
{
    /// <summary>
    /// C06 06화 · 낫토밥 (심야식당 재현 레시피). Source: 낫토 1팩(40~50g)을 그릇에 담고 젓가락으로 30~50회 저어 끈기를 낸다; 간장
    /// 1작은술 또는 동봉 소스, 겨자(선택)를 넣고 10회가량 더; 따뜻한 밥 1공기(200g)에 낫토와 송송 썬 쪽파 1큰술을 올리고 김가루(선택).
    /// 포인트: 실처럼 늘어나는 점성을 숨기지 않는다. Decided here (원문에 없어 정한 값): 더 젓기 10회가량 = 8~12번, 동봉 소스 1봉,
    /// 겨자 0~1봉, 쪽파 1큰술 = 8~12번 썰기, 주걱 한 번 = 약 60g이라 3~4번, 김가루 0~1번.
    /// </summary>
    internal sealed class NtState
    {
        public float Open = 1, Stir = 40, Soy = 1, Mustard = 0, Stir2 = 10, Cut = 10, Rice = 3.5f, Topped = 1, NegiOn = 1, Nori = 0;
        public Action Changed;

        /// <summary>How stringy it has become: 1 = 40번 저은 끈기.</summary>
        public float Thread => Mathf.Clamp01(Stir / 40f) + Stir2 * .015f;

        public void Reset()
        {
            Open = Stir = Soy = Mustard = Stir2 = Cut = Rice = Topped = NegiOn = Nori = 0;
            Changed?.Invoke();
        }

        public string Summary() => $"{Stir:0}번 + {Stir2:0}번 젓기 · 쪽파 {Cut:0}번 썰기 · 밥 {Rice * RbArt.ScoopG:0}g" + (Nori >= 1 ? " · 김가루" : "");
    }

    internal static class Natto
    {
        public static readonly Color32 BeanC = Hex("#a8743a"), BeanSoyC = Hex("#6e4420"), StringC = Hex("#f4f0e4");

        public static PotatoKitchen.CustomCourse Course(Recipe recipe)
        {
            var s = new NtState();
            var course = new PotatoKitchen.CustomCourse
            {
                Dish = "낫토밥",
                Stage = recipe.Id,
                FinishLabel = "완성된 낫토밥 보기",
                GoodLine = "젓가락을 들면 실이 주욱~ 늘어나! 끈적하고 고소한 낫토에 쪽파 향… 아침밥으로 딱이야.",
                BadLine = "음… 덜 저어 실이 안 생기거나 너무 저어 콩이 으깨졌어. 30~50번 젓고, 간장 넣고 10번 더!",
            };
            s.Changed = () => course.Measure = s.Summary();
            course.Reset = s.Reset;
            course.DrawResult = (art, k) =>
            {
                NtGame.Served(art, s, 150, 100, 1.2f, k.Time);
                k.Parts.Draw(art);
            };
            course.Steps = new[]
            {
                new PotatoKitchen.StepDef
                {
                    Name = "낫토를 30~50번 젓기", Time = 30, Demo = PotatoKitchen.Demo.Hold,
                    Make = k => new NtStirGame(k, s),
                    Desc = "낫토를 작은 그릇에 쏟아요. 누르고 있으면 젓가락으로 저어요. 실이 하얗게 늘어나는 30~50번에서 손을 떼요.",
                    Hint = "누르고 있다가 30~50번에서 떼기", Clue = "1 · 젓가락으로 30~50회 저어 끈기를 낸다"
                },
                new PotatoKitchen.StepDef
                {
                    Name = "간장 · 겨자 넣고 10번 더", Time = 35, Demo = PotatoKitchen.Demo.Tap,
                    Make = k => new NtSauceGame(k, s),
                    Desc = "동봉 소스 1봉을 짜 넣고, 겨자는 원하면 1봉. 그리고 8~12번(10번가량) 더 저어요.",
                    Hint = "소스 1 → 겨자 0~1 → 더 젓기 8~12", Clue = "2 · 간장이나 동봉 소스, 겨자를 넣고 10회가량 더"
                },
                new PotatoKitchen.StepDef
                {
                    Name = "쪽파 송송 썰기", Time = 35, Demo = PotatoKitchen.Demo.Tap,
                    Make = k => new NtNegiGame(k, s),
                    Desc = "쪽파를 끝에서부터 8~12번 송송 썰어 1큰술을 만들어요.",
                    Hint = "썰기 8~12", Clue = "3 · 송송 썬 쪽파 1큰술"
                },
                new PotatoKitchen.StepDef
                {
                    Name = "밥에 낫토 · 쪽파 올리기", Time = 40, Demo = PotatoKitchen.Demo.Tap,
                    Make = k => new NtServeGame(k, s),
                    Desc = "따뜻한 밥을 주걱으로 3~4번(약 200g) 담고, 낫토를 올린 뒤 쪽파를 얹어요. 김가루는 원하면.",
                    Hint = "밥 3~4 → 낫토 1 → 쪽파 1 → 김가루 0~1", Clue = "3 · 뜨거운 밥에 낫토와 쪽파, 김가루"
                }
            };
            course.Measure = s.Summary();
            return course;
        }

        /// <summary>One bean: a small glossy brown oval with a light top and a dark rim; soy darkens it.</summary>
        public static void Bean(PixelCanvas a, float x, float y, float soy, float gloss, int seed)
        {
            int px = Mathf.RoundToInt(x), py = Mathf.RoundToInt(y);
            Color32 c = Mix(Mix(BeanC, Hex("#c08a48"), Hash(seed, 2) * .5f), BeanSoyC, Mathf.Clamp01(soy) * .7f);
            a.FillRect(px - 1, py + 2, 4, 1, KitchenArt.Out, .45f);
            a.FillRect(px - 2, py, 1, 2, KitchenArt.Out, .6f);
            a.FillRect(px + 2, py, 1, 2, KitchenArt.Out, .6f);
            a.FillRect(px - 1, py - 1, 3, 1, KitchenArt.Out, .5f);
            a.Blend(px - 1, py, DongpoArt.Shade(c, .85f, px - 1, py));
            a.Blend(px, py, DongpoArt.Shade(c, .9f, px, py));
            a.Blend(px + 1, py, DongpoArt.Shade(c, .7f, px + 1, py));
            a.Blend(px - 1, py + 1, DongpoArt.Shade(c, .6f, px - 1, py + 1));
            a.Blend(px, py + 1, DongpoArt.Shade(c, .55f, px, py + 1));
            a.Blend(px + 1, py + 1, DongpoArt.Shade(c, .45f, px + 1, py + 1));
            a.Blend(px - 1, py, Hex("#fff4e0"), .25f + gloss * .45f);
        }

        /// <summary>
        /// A heap of <paramref name="n"/> beans turned by <paramref name="spin"/> (stirring), with white strings between
        /// them as <paramref name="thread"/> grows and a white froth past that. <paramref name="mustard"/> leaves a yellow
        /// dab that stirring works in (<paramref name="mixed"/>).
        /// </summary>
        public static void Heap(PixelCanvas a, float cx, float cy, float rx, float ry, int n, float spin, float thread, float soy, float mustard, float mixed, int seed = 0)
        {
            var pts = new Vector2[n];
            for (int i = 0; i < n; i++)
            {
                float ang = Hash(i, 21 + seed) * Mathf.PI * 2 + spin * (.6f + Hash(i, 3) * .8f), d = Mathf.Sqrt(Hash(23 + seed, i));
                pts[i] = new Vector2(cx + Mathf.Cos(ang) * d * rx, cy + Mathf.Sin(ang) * d * ry - (1 - d) * ry * .9f);
            }

            float th = Mathf.Clamp01(thread);
            // Strings under and between the beans.
            int m = Mathf.RoundToInt(th * n * .9f);
            for (int k = 0; k < m; k++)
            {
                Vector2 p = pts[(int)(Hash(k, 5 + seed) * n) % n], q = pts[(int)(Hash(7 + seed, k) * n) % n];
                float len = Vector2.Distance(p, q);
                if (len < 3 || len > rx * 1.1f)
                    continue;
                for (float t = 0; t <= 1; t += 1f / len)
                {
                    float sag = -Mathf.Sin(t * Mathf.PI) * len * .25f;
                    a.Blend(Mathf.RoundToInt(Mathf.Lerp(p.x, q.x, t)), Mathf.RoundToInt(Mathf.Lerp(p.y, q.y, t) + sag), StringC, .35f + th * .3f);
                }
            }

            Array.Sort(pts, (p, q) => p.y.CompareTo(q.y));
            for (int i = 0; i < n; i++)
                Bean(a, pts[i].x, pts[i].y, soy, th, i + seed);
            // The froth that comes with a good stir.
            float froth = Mathf.Clamp01((thread - .55f) * 1.6f);
            for (int i = 0; i < n * froth * .6f; i++)
            {
                Vector2 p = pts[(int)(Hash(i, 31 + seed) * n) % n];
                a.Ellipse(p.x + 1, p.y - 1, 1.6f, 1.1f, Rgba(250, 248, 238, .55f));
            }

            if (mustard > 0)
            {
                float dab = Mathf.Clamp01(mustard) * (1 - Mathf.Clamp01(mixed / 6f));
                if (dab > 0)
                {
                    a.Ellipse(cx + 2, cy - ry * .8f, 3.2f, 2, Rgba(40, 28, 10, .6f * dab));
                    a.Ellipse(cx + 2, cy - ry * .8f - .5f, 2.6f, 1.5f, Rgba(232, 196, 40, dab));
                }
            }
        }

        /// <summary>Strings drawn up from the beans to the chopstick tips when they are lifted.</summary>
        public static void Lifted(PixelCanvas a, float bx, float by, float tx, float ty, float thread, int seed)
        {
            int n = Mathf.RoundToInt(3 + Mathf.Clamp01(thread) * 6);
            for (int k = 0; k < n; k++)
            {
                float sx = bx + (Hash(k, seed) - .5f) * 16;
                float len = Mathf.Max(1, Mathf.Abs(ty - by));
                for (float t = 0; t <= 1; t += 1f / len)
                {
                    float x = Mathf.Lerp(sx, tx, t) + Mathf.Sin(t * Mathf.PI) * (Hash(seed, k) - .5f) * 6;
                    a.Blend(Mathf.RoundToInt(x), Mathf.RoundToInt(Mathf.Lerp(by, ty, t)), StringC, .55f * Mathf.Clamp01(thread));
                }
            }
        }

        /// <summary>The plain white foam pack: an embossed tray, its lid hinged open at the back once opened.</summary>
        public static void Pack(PixelCanvas a, float cx, float cy, bool open, bool empty)
        {
            float x0 = Mathf.Round(cx - 20), y0 = Mathf.Round(cy - 12);
            a.Ellipse(cx + 3, cy + 15, 22, 4, Rgba(0, 0, 0, .28f));
            if (open)
            {
                // The lid standing up behind.
                a.FillRect(x0 - 1, y0 - 19, 42, 20, KitchenArt.Out);
                a.FillRect(x0, y0 - 18, 40, 18, Hex("#e4e2da"));
                for (int x = 3; x < 40; x += 5)
                    a.FillRect(x0 + x, y0 - 15, 1, 12, Hex("#d0cec4"));
            }

            a.FillRect(x0 - 1, y0 - 1, 42, 26, KitchenArt.Out);
            a.FillRect(x0, y0, 40, 24, Hex("#f4f2ec"));
            a.FillRect(x0, y0 + 20, 40, 4, Hex("#dcdad0"));
            if (!open)
            {
                for (int x = 3; x < 40; x += 5)
                    a.FillRect(x0 + x, y0 + 3, 1, 15, Hex("#e2e0d6"));
                return;
            }

            a.FillRect(x0 + 3, y0 + 3, 34, 15, Hex("#e8e6dc"));
            if (!empty)
                Heap(a, cx, cy + 1, 13, 4, 26, 0, .1f, 0, 0, 0, 9);
        }

        /// <summary>A little clear sachet of sauce (brown) or mustard (yellow), torn at one corner once used.</summary>
        public static void Sachet(PixelCanvas a, float cx, float cy, bool mustard, float left)
        {
            float w = mustard ? 12 : 16, h = mustard ? 8 : 10;
            float x0 = Mathf.Round(cx - w / 2), y0 = Mathf.Round(cy - h / 2);
            a.FillRect(x0 - 1, y0 - 1, w + 2, h + 2, KitchenArt.Out);
            a.FillRect(x0, y0, w, h, Hex("#eef2f2"));
            Color32 c = mustard ? Hex("#e8c428") : Hex("#6a3a18");
            float fill = Mathf.Clamp01(left);
            if (fill > 0)
                a.FillRect(x0 + 2, y0 + 2 + (h - 4) * (1 - fill), w - 4, (h - 4) * fill, c);
            a.FillRect(x0 + 2, y0 + 2, 2, 1, Hex("#ffffff"), .8f);
        }
    }

    internal abstract class NtGame : PhaseGame
    {
        protected readonly NtState S;
        protected static readonly Vector2 BowlAt = new Vector2(142, 110);
        protected const float Rx = 40, Ry = 14, Depth = 20;

        protected NtGame(KitchenContext k, NtState s) : base(k) => S = s;
        protected override void Commit() => S.Changed?.Invoke();

        public static void Before(NtState s, int step)
        {
            if (step > 1 && s.Stir <= 0)
            {
                s.Open = 1;
                s.Stir = 40;
            }

            if (step > 2 && s.Stir2 <= 0)
            {
                s.Soy = 1;
                s.Stir2 = 10;
            }

            if (step > 3 && s.Cut <= 0)
                s.Cut = 10;
        }

        /// <summary>The little stirring bowl with the natto in it.</summary>
        protected void Kobachi(PixelCanvas a, float spin, bool full = true)
        {
            RbArt.Chawan(a, BowlAt.x, BowlAt.y, Rx, Ry, Depth, RbArt.Glaze.White, 0, 0, default, c =>
            {
                if (full)
                    Natto.Heap(c, BowlAt.x, BowlAt.y + 3, Rx * .62f, Ry * .5f, 46, spin, S.Thread, S.Soy, S.Mustard, S.Stir2);
            });
        }

        public static void Served(PixelCanvas a, NtState s, float cx, float cy, float k, float time, bool natto = true)
        {
            float fill = s.Rice / 3.5f;
            RbArt.Chawan(a, cx, cy, 44 * k, 15 * k, 30 * k, RbArt.Glaze.Kohiki, fill, 0, default, c =>
            {
                float iry = (15 - 2.5f) * k, top = cy + 2 - iry * (.42f + .45f * Mathf.Min(1, fill)) * (1 + .9f * Mathf.Min(1.5f, fill)) * .55f;
                if (s.Topped >= 1 && natto)
                    Natto.Heap(c, cx - 3 * k, top + 6 * k, 21 * k, 7 * k, Mathf.RoundToInt(72 * k), 0, s.Thread, s.Soy, s.Mustard, s.Stir2, 4);
                if (s.NegiOn >= 1)
                    OchazukeArt.RingPile(c, cx + 8 * k, top + 2 * k, 10 * k, 3.5f * k, Mathf.RoundToInt(Mathf.Min(26, s.Cut * 2.2f) * Mathf.Min(1.5f, s.NegiOn)), 2);
                if (s.Nori >= 1)
                    for (int i = 0; i < 26 * Mathf.Min(2, s.Nori); i++)
                    {
                        float ang = Hash(i, 61) * Mathf.PI * 2, d = Mathf.Sqrt(Hash(63, i));
                        int x = Mathf.RoundToInt(cx - 10 * k + Mathf.Cos(ang) * d * 9 * k), y = Mathf.RoundToInt(top + 3 * k + Mathf.Sin(ang) * d * 3.5f * k);
                        c.FillRect(x, y, Hash(i, 3) < .5f ? 2 : 1, 1, Hash(i, 5) < .5f ? Hex("#1a2418") : Hex("#2e3a24"));
                    }
                JokbalTacoArt.Steam(c, cx, top - 6, 30 * k, .7f, time);
            });
        }
    }

    // ====================================================================== 1. 젓기
    internal sealed class NtStirGame : NtGame
    {
        private static readonly Vector2 PackAt = new Vector2(262, 112);

        public NtStirGame(KitchenContext k, NtState s) : base(k, s)
        {
            S.Reset();
            Add(new Phase { Key = "open", Label = "팩 열어 그릇에 쏟기", Kind = PhaseKind.Anim, Dur = 1.4f, Graded = false, Set = v => S.Open = v });
            Add(new Phase
            {
                Key = "stir", Label = "젓가락으로 젓기 (누르고 있기)", Kind = PhaseKind.Hold, Max = 90, Lo = 30, Hi = 50, Rate = 16, Zone = "30~50번", Sound = Sfx.Stir,
                Weight = 2, Set = v => S.Stir = v,
                Text = v => $"{v:0}번 · " + (v < 15 ? "콩이 굴러다녀요" : v < 30 ? "실이 조금 생겨요" : v <= 50 ? "하얀 실이 주욱 늘어나요" : "콩이 으깨지고 거품뿐이에요"),
                Note = v => v < 30 ? "덜 저어 끈기가 없어요" : "너무 오래 저어 콩이 으깨졌어요"
            });
        }

        protected override string Hint => "누르고 있다가 30~50번에서 떼기";
        protected override string GoodNote() => $"낫토를 {S.Stir:0}번 저어 하얀 실이 늘어나게 했어요";

        public override void Skip()
        {
            S.Open = 1;
            S.Stir = 40;
        }

        // A press held down while the pack is still being tipped out carries over: stirring starts the moment the
        // natto is in the bowl, without having to let go and press again.
        private bool pressed;

        public override void Down(Vector2 pt)
        {
            pressed = true;
            base.Down(pt);
        }

        public override void Up(Vector2 pt)
        {
            pressed = false;
            base.Up(pt);
        }

        protected override void OnPhase(Phase p)
        {
            if (p.Key == "stir" && pressed)
                Holding = true;
        }

        public override void Art(PixelCanvas a)
        {
            bool poured = S.Open >= .75f;
            Kobachi(a, S.Stir * .35f, poured);
            bool tipping = Is("open") && S.Open < .75f;
            if (!tipping)
                Natto.Pack(a, PackAt.x, PackAt.y, S.Open > .1f, poured);
            if (Reached("stir"))
            {
                Natto.Sachet(a, PackAt.x - 8, PackAt.y + 30, false, 1);
                Natto.Sachet(a, PackAt.x + 12, PackAt.y + 30, true, 1);
            }
        }

        public override void ArtTop(PixelCanvas a)
        {
            if (Is("open") && S.Open < .75f)
            {
                // The pack carried over and tipped, the beans sliding out in a clump.
                float t = Mathf.Clamp01(S.Open / .75f);
                float x = Mathf.Lerp(PackAt.x, BowlAt.x + 24, t), y = Mathf.Lerp(PackAt.y, BowlAt.y - 30, t);
                Natto.Pack(a, x, y, true, t > .8f);
                if (t > .6f)
                    Natto.Heap(a, x - 16, y + 10 + (t - .6f) * 40, 8, 3, 14, 0, .1f, 0, 0, 0, 3);
            }

            if (Is("stir") || Done)
            {
                // Chopsticks circling in the bowl while held; lifted with strings once let go.
                float ang = S.Stir * .35f;
                bool lift = !Holding && S.Stir > 0;
                float tx = BowlAt.x + Mathf.Cos(ang) * 12, ty = BowlAt.y + 2 + Mathf.Sin(ang) * 4 - (lift ? 20 : 0);
                if (lift)
                    Natto.Lifted(a, tx, BowlAt.y, tx, ty, S.Thread, 3);
                RamenArt.Chopsticks(a, tx + 30, ty - 40, tx, ty);
            }

            if (Done || Holding)
                return;
            if (Is("stir") && S.Stir <= 0)
                Arrow(a, BowlAt.x, BowlAt.y - 34);
        }
    }

    // ====================================================================== 2. 소스 · 겨자 · 더 젓기
    internal sealed class NtSauceGame : NtGame
    {
        private static readonly Vector2 SoyAt = new Vector2(250, 92), MustardAt = new Vector2(276, 120);

        public NtSauceGame(KitchenContext k, NtState s) : base(k, s)
        {
            Before(S, 2);
            S.Soy = S.Mustard = S.Stir2 = 0;
            Add(new Phase
            {
                Key = "soy", Label = "동봉 소스 짜 넣기", Max = 3, Lo = 1, Hi = 1, Zone = "1봉 (약 1작은술)", Sound = Sfx.Drip, Act = .6f,
                Set = v => S.Soy = v, Text = v => v < 1 ? "아직" : v > 1 ? "짜요" : "넣었어요", Note = v => v < 1 ? "소스를 넣지 않아 싱거워요" : "소스를 두 봉 넣어 짜요"
            });
            Add(new Phase
            {
                Key = "mustard", Label = "연겨자 (선택)", Max = 3, Lo = 0, Hi = 1, Zone = "0~1봉", Sound = Sfx.Drip, Act = .5f,
                Set = v => S.Mustard = v, Text = v => v >= 1 ? "넣었어요" : "없이", Note = v => "겨자가 많아 코가 매워요"
            });
            Add(new Phase
            {
                Key = "stir2", Label = "10번가량 더 젓기", Max = 20, Lo = 8, Hi = 12, Zone = "8~12번", Sound = Sfx.Stir, Act = .12f,
                Set = v => S.Stir2 = v, Text = v => $"{v:0}번" + (v < 8 ? " · 소스가 겉돌아요" : v > 12 ? " · 너무 저었어요" : " · 고루 섞였어요"),
                Note = v => v < 8 ? "덜 섞어 소스가 바닥에 고였어요" : "너무 저어 실이 끊기고 물러졌어요"
            });
        }

        protected override string Hint => "소스 1 → 겨자 0~1 → 더 젓기 8~12";
        protected override string GoodNote() => $"소스를 넣고 {S.Stir2:0}번 더 저었어요" + (S.Mustard >= 1 ? " · 겨자" : "");

        public override void Skip()
        {
            S.Soy = 1;
            S.Stir2 = 10;
        }

        public override void Art(PixelCanvas a)
        {
            Kobachi(a, (S.Stir + S.Stir2) * .35f);
            // Sauce pooled on top until it is stirred in.
            if (S.Soy >= 1 && S.Stir2 < 4)
                a.Ellipse(BowlAt.x - 4, BowlAt.y - 2, 9 * (1 - S.Stir2 / 4f), 2.5f * (1 - S.Stir2 / 4f), Rgba(90, 50, 20, .7f));
            if (S.Soy < 1 && !(Is("soy") && Acting))
                Natto.Sachet(a, SoyAt.x, SoyAt.y, false, 1);
            if (S.Mustard < 1 && !(Is("mustard") && Acting))
                Natto.Sachet(a, MustardAt.x, MustardAt.y, true, 1);
            Natto.Pack(a, 270, 156, true, true);
        }

        public override void ArtTop(PixelCanvas a)
        {
            if ((Is("soy") || Is("mustard")) && Acting)
            {
                bool m = Is("mustard");
                Vector2 from = m ? MustardAt : SoyAt;
                float t = T, x = Mathf.Lerp(from.x, BowlAt.x, Mathf.Min(1, t * 2)), y = Mathf.Lerp(from.y, BowlAt.y - 26, Mathf.Min(1, t * 2));
                Natto.Sachet(a, x, y, m, 1 - Mathf.Clamp01((t - .5f) * 2));
                a.Blit(HandDown, Mathf.Round(x - 8), Mathf.Round(y - 20));
                if (t > .5f)
                    for (float yy = y + 6; yy < BowlAt.y - 2; yy++)
                        a.FillRect(Mathf.Round(x - 2), yy, 1, 1, m ? Hex("#e8c428") : Hex("#5a3010"));
            }

            if (Is("stir2") && !Done || Done)
            {
                float ang = (S.Stir + S.Stir2) * .35f + (Acting ? T * 2 : 0);
                float tx = BowlAt.x + Mathf.Cos(ang) * 12, ty = BowlAt.y + 2 + Mathf.Sin(ang) * 4 - (Done ? 18 : 0);
                if (Done)
                    Natto.Lifted(a, tx, BowlAt.y, tx, ty, S.Thread, 5);
                RamenArt.Chopsticks(a, tx + 30, ty - 40, tx, ty);
            }

            if (Done || Acting)
                return;
            if (Is("soy") && S.Soy < 1)
                Arrow(a, SoyAt.x, SoyAt.y - 12);
            else if (Is("mustard") && S.Mustard < 1)
                Arrow(a, MustardAt.x, MustardAt.y - 12);
        }
    }

    // ====================================================================== 3. 쪽파 썰기
    internal sealed class NtNegiGame : NtGame
    {
        private const float X0 = 96, X1 = 236, Cy = 118;

        public NtNegiGame(KitchenContext k, NtState s) : base(k, s)
        {
            Before(S, 3);
            S.Cut = 0;
            Add(new Phase
            {
                Key = "cut", Label = "송송 썰기", Max = 18, Lo = 8, Hi = 12, Zone = "8~12번 (1큰술)", Sound = Sfx.Tap, Act = .2f,
                Set = v => S.Cut = v, Text = v => $"{v:0}번 · " + (v < 8 ? "조금 모자라요" : v <= 12 ? "1큰술" : "너무 많아요"),
                Note = v => v < 8 ? "쪽파가 1큰술이 안 돼요" : "쪽파를 너무 많이 썰어 낫토 맛이 묻혀요"
            });
        }

        protected override string Hint => "썰기 8~12";
        protected override string GoodNote() => $"쪽파를 {S.Cut:0}번 송송 썰었어요";
        public override void Skip() => S.Cut = 10;

        public override void Art(PixelCanvas a)
        {
            a.Blit(KitchenArt.CuttingBoard(220, 70), 50, 82);
            OchazukeArt.Scallions(a, X0, X1, Cy, 110, S.Cut * 3.2f);
            OchazukeArt.RingPile(a, X0 + S.Cut * 1.6f - 8, Cy + 4, 6 + S.Cut * 1.6f, 3 + S.Cut * .15f, Mathf.RoundToInt(S.Cut * 4), 4);
        }

        public override void ArtTop(PixelCanvas a)
        {
            if (Is("cut") && !Done)
            {
                float lift = Acting ? Mathf.Sin(T * Mathf.PI) * 10 : 12;
                Knife(a, X0 + S.Cut * 3.2f + 5, Cy - 10 - lift);
            }
        }
    }

    // ====================================================================== 4. 밥에 올리기
    internal sealed class NtServeGame : NtGame
    {
        private static readonly Vector2 ServeAt = new Vector2(128, 108), SmallAt = new Vector2(272, 150), NegiAt = new Vector2(46, 150), NoriAt = new Vector2(46, 108);

        public NtServeGame(KitchenContext k, NtState s) : base(k, s)
        {
            Before(S, 4);
            S.Rice = S.Topped = S.NegiOn = S.Nori = 0;
            Add(RbArt.Scoop(v => S.Rice = v, 3, 4, "3~4번 (약 200g)"));
            Add(new Phase
            {
                Key = "natto", Label = "낫토 올리기", Max = 3, Lo = 1, Hi = 1, Zone = "1번", Sound = Sfx.Plop, Act = .7f,
                Set = v => S.Topped = v, Text = v => v >= 1 ? "올렸어요" : "아직", Note = v => v < 1 ? "낫토를 올리지 않았어요" : "자꾸 옮기다 그릇이 실투성이예요"
            });
            Add(new Phase
            {
                Key = "negi", Label = "쪽파 얹기", Max = 3, Lo = 1, Hi = 1, Zone = "1큰술", Sound = Sfx.Salt, Act = .5f,
                Set = v => S.NegiOn = v, Text = v => v >= 1 ? "얹었어요" : "아직", Note = v => v < 1 ? "쪽파를 얹지 않았어요" : "쪽파를 두 번 얹어 많아요"
            });
            Add(new Phase
            {
                Key = "nori", Label = "김가루 (선택)", Max = 3, Lo = 0, Hi = 1, Zone = "0~1번", Sound = Sfx.Salt, Act = .5f,
                Set = v => S.Nori = v, Text = v => v >= 1 ? "뿌렸어요" : "없이", Note = v => "김가루가 많아 낫토가 안 보여요"
            });
        }

        protected override string Hint => "밥 3~4 → 낫토 1 → 쪽파 1 → 김가루 0~1";
        protected override string GoodNote() => "따뜻한 밥에 낫토와 쪽파를 올렸어요" + (S.Nori >= 1 ? " · 김가루" : "");

        public override void Skip()
        {
            S.Rice = 3.5f;
            S.Topped = S.NegiOn = 1;
        }

        public override void Art(PixelCanvas a)
        {
            RbArt.Pot(a, RbArt.PotAt.x, RbArt.PotAt.y - 20, 1 - S.Rice / 6f, K.Time);
            Served(a, S, ServeAt.x, ServeAt.y, 1, K.Time);
            // The stirred natto waiting in its little bowl.
            RbArt.Chawan(a, SmallAt.x, SmallAt.y, 26, 9, 12, RbArt.Glaze.White, 0, 0, default, c =>
            {
                if (S.Topped < 1 && !(Is("natto") && Acting))
                    Natto.Heap(c, SmallAt.x, SmallAt.y + 2, 15, 4, 30, 0, S.Thread, S.Soy, S.Mustard, S.Stir2, 6);
            });
            EggplantArt.Plate(a, NegiAt.x, NegiAt.y + 2, 22, 8);
            if (S.NegiOn < 1 && !(Is("negi") && Acting))
                OchazukeArt.RingPile(a, NegiAt.x, NegiAt.y, 9, 3, 18, 5);
            // 김가루 in a small dish.
            EggplantArt.Plate(a, NoriAt.x, NoriAt.y + 2, 20, 8);
            if (S.Nori < 1 && !(Is("nori") && Acting))
                for (int i = 0; i < 40; i++)
                    a.FillRect(Mathf.Round(NoriAt.x - 10 + Hash(i, 71) * 20), Mathf.Round(NoriAt.y - 2 + Hash(73, i) * 5), Hash(i, 3) < .5f ? 2 : 1, 1, Hash(i, 5) < .5f ? Hex("#1a2418") : Hex("#2e3a24"));
        }

        public override void ArtTop(PixelCanvas a)
        {
            if (Is("rice") && Acting)
            {
                float t = T, x = Mathf.Lerp(RbArt.PotAt.x, ServeAt.x, t), y = Mathf.Lerp(RbArt.PotAt.y - 24, ServeAt.y - 10, t) - Mathf.Sin(t * Mathf.PI) * 22;
                Mentaiko.Paddle(a, x, y);
                if (t < .8f)
                    RbArt.Lump(a, x + 1, y - 4, 6);
            }

            if (Is("natto") && Acting)
            {
                // Lifted with chopsticks, the strings trailing back to the little bowl.
                float t = T, x = Mathf.Lerp(SmallAt.x, ServeAt.x - 2, t), y = Mathf.Lerp(SmallAt.y - 4, ServeAt.y - 20, t) - Mathf.Sin(t * Mathf.PI) * 24;
                Natto.Lifted(a, SmallAt.x, SmallAt.y, x, y, S.Thread * (1 - t), 7);
                Natto.Heap(a, x, y + 6, 10, 3, 22, 0, S.Thread, S.Soy, S.Mustard, S.Stir2, 6);
                RamenArt.Chopsticks(a, x + 30, y - 36, x + 2, y + 2);
            }

            if (Is("negi") && Acting)
            {
                float t = T, x = Mathf.Lerp(NegiAt.x, ServeAt.x + 9, t), y = Mathf.Lerp(NegiAt.y - 4, ServeAt.y - 24, t) - Mathf.Sin(t * Mathf.PI) * 20;
                OchazukeArt.RingPile(a, x, y, 5, 2, 10, 6);
                a.Blit(HandDown, Mathf.Round(x - 8), Mathf.Round(y - 20));
            }

            if (Is("nori") && Acting)
            {
                float x = ServeAt.x - 10, y = ServeAt.y - 40;
                a.Blit(HandDown, Mathf.Round(x - 8), Mathf.Round(y - 16));
                for (int i = 0; i < 8; i++)
                    a.FillRect(Mathf.Round(x - 4 + Hash(i, 3) * 8), Mathf.Round(y + 4 + Mathf.Repeat(K.Time * 40 + i * 5, 20)), 1, 1, Hex("#1a2418"));
            }

            if (Done || Acting)
                return;
            if (Is("rice") && S.Rice < 1)
                Arrow(a, RbArt.PotAt.x, RbArt.PotAt.y - 42);
            else if (Is("natto") && S.Topped < 1)
                Arrow(a, SmallAt.x, SmallAt.y - 18);
            else if (Is("negi") && S.NegiOn < 1)
                Arrow(a, NegiAt.x, NegiAt.y - 14);
            else if (Is("nori") && S.Nori < 1)
                Arrow(a, NoriAt.x, NoriAt.y - 14);
        }
    }
}
