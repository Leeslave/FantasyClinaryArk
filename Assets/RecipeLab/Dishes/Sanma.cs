using System;
using UnityEngine;
using static FantasyClinaryArk.Px;

namespace FantasyClinaryArk
{
    /// <summary>
    /// C18 18화 · 꽁치 소금구이 (심야식당 재현 레시피). Source: 손질한 꽁치 1마리(180g)를 씻어 물기를 닦고; 양면에 굵은 소금 2g을 뿌려
    /// 10분 둔 뒤 나온 물기를 닦고; 예열한 그릴이나 에어프라이어 190~200℃에서 12~18분 굽고; 무 70g을 갈아 살짝 짜서 레몬과 곁들인다
    /// (간장은 선택). Decided here (원문에 없어 정한 값): 헹구기 1~2번, 물기 2~3번 톡톡, 에어프라이어 바스켓에 맞게 반으로 자르기,
    /// 소금은 한 면에 한 번씩(1g씩), 10분 = 9~11분, 닦기 2~3번, 온도는 150℃에서 한 번에 10℃씩, 예열 3~5분, 무 갈기 5~8번,
    /// 짜기 1번, 간장 0~1번.
    /// </summary>
    internal sealed class SmState
    {
        public float Rinse = 1, Dry = 2, Halved = 1, Salt1 = 1, Flip = 1, Salt2 = 1, RestMin = 10, Wipe = 2, Temp = 4, PreMin = 4, Loaded = 1, GrillMin = 15,
            Grate = 6, Squeeze = 1, Plated = 1, Radish = 1, Lemon = 1, Soy = 0;
        public Action Changed;

        public int TempC => 150 + 10 * Mathf.RoundToInt(Temp);

        /// <summary>How browned the skin is: 1 = golden and blistered (15분 at 195℃ in a preheated fryer).</summary>
        public float Brown => GrillMin / 15f * (TempC / 195f) * (PreMin >= 3 ? 1 : .88f);

        public float SaltOn => Mathf.Min(2, Salt1) + Mathf.Min(2, Salt2);

        /// <summary>The beads of water the salt pulls out, until they are wiped off.</summary>
        public float Beads => Mathf.Clamp01(RestMin / 10f) * (1 - Mathf.Clamp01(Wipe / 2f));

        public void Reset()
        {
            Rinse = Dry = Halved = Salt1 = Flip = Salt2 = RestMin = Wipe = Temp = PreMin = Loaded = GrillMin = Grate = Squeeze = Plated = Radish = Lemon = Soy = 0;
            Changed?.Invoke();
        }

        public string Summary() => $"소금 {RmState.Mmss(RestMin)} · {TempC}℃ 예열 {PreMin:0.#}분 · {RmState.Mmss(GrillMin)} 굽기";
    }

    internal static class Sanma
    {
        public static readonly Color32 BackC = Hex("#26364e"), SideC = Hex("#6a88a8"), BellyC = Hex("#e2e6ee"), RoastC = Hex("#d89a48"), RoastBackC = Hex("#6a3a1a"),
            CharC = Hex("#2a1a10"), FleshC = Hex("#f2d6cc"), CookedFleshC = Hex("#f0e2c8");

        public static PotatoKitchen.CustomCourse Course(Recipe recipe)
        {
            var s = new SmState();
            var course = new PotatoKitchen.CustomCourse
            {
                Dish = "꽁치 소금구이",
                Stage = recipe.Id,
                FinishLabel = "완성된 꽁치 소금구이 보기",
                GoodLine = "껍질은 바삭하게 부풀고 속살은 촉촉해! 간 무 한 젓가락에 레몬 꾹… 가을 맛이 나.",
                BadLine = "음… 비리거나 덜 익었어, 아니면 바싹 말라 버렸어. 소금 뒤 물기를 닦고 예열한 190~200℃에서 12~18분이야!",
            };
            s.Changed = () => course.Measure = s.Summary();
            course.Reset = s.Reset;
            course.DrawResult = (art, k) =>
            {
                SmGame.Served(art, s, 150, 112);
                k.Parts.Draw(art);
            };
            course.Steps = new[]
            {
                new PotatoKitchen.StepDef
                {
                    Name = "씻어 물기 닦고 반으로", Time = 35, Demo = PotatoKitchen.Demo.Tap,
                    Make = k => new SmWashGame(k, s),
                    Desc = "손질한 꽁치를 흐르는 물에 1~2번 헹구고, 키친타월로 2~3번 물기를 닦은 뒤, 에어프라이어에 들어가게 반으로 1번 잘라요.",
                    Hint = "헹구기 1~2 → 물기 2~3 → 반 자르기 1", Clue = "1 · 씻고 물기를 닦는다"
                },
                new PotatoKitchen.StepDef
                {
                    Name = "양면 소금, 10분 두고 물기 닦기", Time = 45, Demo = PotatoKitchen.Demo.Tap,
                    Make = k => new SmSaltGame(k, s),
                    Desc = "굵은 소금을 한 면에 1번 뿌리고, 뒤집어 다른 면에도 1번 뿌려요. 10분(9~11분) 두면 물기가 맺혀요. 그 물기를 키친타월로 2~3번 닦아요.",
                    Hint = "소금 1 → 뒤집기 1 → 소금 1 → 10분 → 닦기 2~3", Clue = "2 · 양면에 소금, 10분 뒤 나온 물기를 닦는다"
                },
                new PotatoKitchen.StepDef
                {
                    Name = "에어프라이어 190~200℃ 예열", Time = 35, Demo = PotatoKitchen.Demo.Tap,
                    Make = k => new SmPreheatGame(k, s),
                    Desc = "다이얼을 한 번에 10℃씩 올려 190~200℃로 맞추고, 3~5분 예열해요.",
                    Hint = "190~200℃ → 예열 3~5분에 누르기", Clue = "3 · 예열한 그릴이나 에어프라이어 190~200℃"
                },
                new PotatoKitchen.StepDef
                {
                    Name = "12~18분 굽기", Time = 45, Demo = PotatoKitchen.Demo.Tap,
                    Make = k => new SmGrillGame(k, s),
                    Desc = "꽁치 두 토막을 바스켓에 넣고, 껍질이 노릇하게 부풀어 속까지 익는 12~18분에 꺼내요.",
                    Hint = "넣기 1 → 12~18분에 누르기", Clue = "3 · 12~18분 굽는다"
                },
                new PotatoKitchen.StepDef
                {
                    Name = "무 갈아 레몬과 곁들이기", Time = 50, Demo = PotatoKitchen.Demo.Tap,
                    Make = k => new SmServeGame(k, s),
                    Desc = "무 70g을 강판에 5~8번 갈아 살짝 1번 짜요. 꽁치를 담고 간 무와 레몬을 곁들여요. 간장은 원하면 무 위에 한 방울.",
                    Hint = "갈기 5~8 → 짜기 1 → 꽁치 1 → 무 1 → 레몬 1 → 간장 0~1", Clue = "4 · 무를 갈아 살짝 짜서 레몬과 함께"
                }
            };
            course.Measure = s.Summary();
            return course;
        }

        /// <summary>The fish's half-height at <paramref name="u"/> (0 = snout, 1 = tail tip), in units of its full half-height.</summary>
        private static float Body(float u)
        {
            if (u < .1f)
                return Mathf.Lerp(.12f, .82f, Mathf.Sqrt(u / .1f));
            if (u < .42f)
                return Mathf.Lerp(.82f, 1, (u - .1f) / .32f);
            if (u < .9f)
                return Mathf.Lerp(1, .2f, Mathf.Pow((u - .42f) / .48f, .8f));
            return 0;
        }

        private static bool InFish(float u, float v)
        {
            if (u < 0 || u > 1)
                return false;
            if (u < .9f)
                return Mathf.Abs(v) <= Body(u);
            // The forked tail: two lobes that spread apart with a notch between them.
            float s = (u - .9f) / .1f;
            return Mathf.Abs(v) <= .2f + s * .85f && Mathf.Abs(v) >= s * .62f - .12f;
        }

        /// <summary>
        /// 꽁치 lying on its side, head left (or right when <paramref name="mirror"/>): a dark blue back, a silver belly, the
        /// round eye and the yellow tip of the lower jaw. <paramref name="part"/> 0 = whole, 1 = head half, 2 = tail half (the cut
        /// face shows pale flesh). Grilling turns it golden brown with charred blisters, the thin tail and jaw darkest;
        /// <paramref name="salt"/> scatters coarse grains, <paramref name="wet"/> a sheen and <paramref name="beads"/> drawn-out drops.
        /// </summary>
        public static void Fish(PixelCanvas a, float cx, float cy, float len, float h, int part, float grill, float salt, float wet, float beads, int seed, bool mirror = false)
        {
            float u0 = part == 2 ? .5f : 0, u1 = part == 1 ? .5f : 1, span = (u1 - u0) * len;
            float x0 = cx - span / 2;
            a.Ellipse(cx + 2, cy + h * .9f, span * .5f, h * .3f, Rgba(0, 0, 0, .22f));
            float U(float px) => u0 + (mirror ? x0 + span - px : px - x0) / len;
            bool At(int px, int py) => InFish(U(px + .5f), (py + .5f - cy) / h) && U(px + .5f) >= u0 - .001f && U(px + .5f) <= u1 + .001f;
            float g = Mathf.Max(0, grill);
            for (int y = Mathf.FloorToInt(cy - h * 1.3f) - 1; y <= cy + h * 1.3f + 1; y++)
            for (int x = Mathf.FloorToInt(x0) - 1; x <= x0 + span + 1; x++)
            {
                if (!At(x, y))
                {
                    if (At(x - 1, y) || At(x + 1, y) || At(x, y - 1) || At(x, y + 1))
                        a.Blend(x, y, KitchenArt.Out);
                    continue;
                }

                float u = U(x + .5f), v = (y + .5f - cy) / h, b = u < .9f ? Body(u) : 1, n = v / Mathf.Max(.2f, b);
                Color32 c = n < -.35f ? BackC : n < .05f ? Mix(BackC, SideC, (n + .35f) / .4f) : Mix(BellyC, Hex("#c4c8d2"), Mathf.Clamp01((n - .5f) * 2));
                if (Mathf.Abs(n + .02f) < .07f && u > .15f && u < .88f)
                    c = Mix(c, BackC, .45f);
                if (u > .9f)
                    c = Mix(BackC, SideC, .3f);
                // Gill line and the yellow jaw tip.
                bool cut = part != 0 && Mathf.Abs(u - .5f) < 2.6f / len;
                if (u > .095f && u < .11f && Mathf.Abs(n) < .7f)
                    c = Mix(c, KitchenArt.Out, .5f);
                if (u < .03f && n > -.2f)
                    c = Hex("#e8c040");

                // Grilled: golden belly, brown back, blisters and charred thin parts.
                if (g > 0)
                {
                    Color32 roast = n < -.4f ? RoastBackC : n < .05f ? Mix(RoastBackC, Hex("#b8742e"), (n + .4f) / .45f) : Mix(RoastC, Hex("#ecc078"), Mathf.Clamp01(n));
                    c = Mix(c, roast, Mathf.Clamp01(g * 1.1f));
                    float blister = Vn(x / 2.6f + seed, y / 2f);
                    if (g > .5f && blister > .76f)
                        c = Mix(c, CharC, Mathf.Clamp01((g - .5f) * 1.4f) * .75f);
                    else if (g > .5f && blister < .2f && n > -.3f)
                        c = Mix(c, Hex("#f6dca0"), .55f);
                    if (u > .88f || u < .04f)
                        c = Mix(c, CharC, Mathf.Clamp01(g * .8f));
                    if (g > 1.25f)
                        c = Mix(c, CharC, Mathf.Clamp01((g - 1.25f) * 1.4f));
                }

                if (cut)
                    c = Mix(g > 0 ? CookedFleshC : FleshC, Hex("#8a6458"), Mathf.Abs(n) < .18f ? .6f : 0);
                // The eye.
                float ex = (u - .065f) * len / h, ey = n + .18f;
                float er = ex * ex + ey * ey * Sq(b * 1.1f);
                if (er < .08f)
                    c = er < .035f ? (g > .3f ? Hex("#e8e2d2") : Hex("#121418")) : Hex("#d8dce2");
                if (salt > 0 && Hash(x * 7 + seed, y * 13) < salt * (g > 0 ? .035f : .07f))
                    c = Hex("#ffffff");
                float light = .92f - n * .1f + (n < -.5f && n > -.75f ? .12f : 0);
                Color32 o = DongpoArt.Shade(c, light, x, y);
                if (wet > 0 && n < .2f && Hash(x * 3 + seed, y * 5 + 1) < wet * .16f)
                    o = Mix(o, Hex("#e8f4ff"), .7f);
                a.Blend(x, y, o);
                if (beads > 0 && Hash(x + seed * 11, y * 17) < beads * .05f && n < .6f)
                {
                    a.Blend(x, y, Hex("#f2fbff"), .9f);
                    a.Blend(x, y + 1, Hex("#9ab8d0"), .6f);
                }
            }
        }

        /// <summary>The two halves side by side, head half on the left, with a small gap.</summary>
        public static void Halves(PixelCanvas a, float cx, float cy, float len, float h, float grill, float salt, float wet, float beads, bool flipped = false, float gap = 4)
        {
            float off = len / 4 + gap / 2;
            Fish(a, cx - off, cy, len, h, flipped ? 2 : 1, grill, salt, wet, beads, 3, flipped);
            Fish(a, cx + off, cy, len, h, flipped ? 1 : 2, grill, salt, wet, beads, 7, flipped);
        }

        /// <summary>A mound of grated radish: watery and loose until squeezed, then a neat little hill; soy browns its top.</summary>
        public static void Oroshi(PixelCanvas a, float cx, float cy, float r, float squeezed, float soy)
        {
            if (squeezed < 1 && r > 2)
                a.Ellipse(cx, cy + r * .45f, r * 1.25f, r * .45f, Rgba(219, 230, 230, .55f));
            float tall = squeezed >= 1 ? .9f : .6f;
            for (int y = Mathf.FloorToInt(cy - r * tall) - 1; y <= cy + r * .4f + 1; y++)
            for (int x = Mathf.FloorToInt(cx - r) - 1; x <= cx + r + 1; x++)
            {
                float u = (x + .5f - cx) / r, v = (y + .5f - cy) / r;
                float top = -tall * (1 - u * u);
                bool inside = Mathf.Abs(u) <= 1 && v >= top && v <= .4f * Mathf.Sqrt(Mathf.Max(0, 1 - u * u));
                if (!inside)
                {
                    float uo = (x + .5f - cx) / (r + 1), vo = (y + .5f - cy) / (r + 1);
                    if (Mathf.Abs(uo) <= 1 && vo >= -tall * (1 - uo * uo) - 1f / r && vo <= .4f * Mathf.Sqrt(Mathf.Max(0, 1 - uo * uo)) + 1f / r)
                        a.Blend(x, y, Hex("#8a8a84"), .8f);
                    continue;
                }
                Color32 c = Hash(x * 5, y * 7) < .3f ? Hex("#ffffff") : Hash(x * 3, y * 11) < .25f ? Hex("#cfd2c4") : Hex("#eceee2");
                if (soy > 0 && v < top + .35f && Mathf.Abs(u) < .45f)
                    c = Mix(c, Hex("#6a3a1a"), .7f);
                a.Blend(x, y, DongpoArt.Shade(c, .95f - v * .15f, x, y));
            }
        }

        /// <summary>A chunk of daikon lying on its side: white with a pale green shoulder; <paramref name="len"/> shrinks as it is grated.</summary>
        public static void Daikon(PixelCanvas a, float x, float cy, float len, float r)
        {
            if (len < 1)
                return;
            for (int y = Mathf.FloorToInt(cy - r) - 1; y <= cy + r + 1; y++)
            for (int xx = Mathf.FloorToInt(x) - 1; xx <= x + len + 1; xx++)
            {
                float v = (y + .5f - cy) / r;
                bool inside = Mathf.Abs(v) <= 1 && xx >= x && xx <= x + len;
                if (!inside)
                {
                    if (Mathf.Abs(v) <= 1.25f && xx >= x - 1 && xx <= x + len + 1)
                        a.Blend(xx, y, KitchenArt.Out);
                    continue;
                }

                float u = (xx - x) / Mathf.Max(1, len);
                Color32 c = xx > x + len - 3 ? Hex("#f4f4ea") : Mix(Hex("#f2f2ea"), Hex("#cfe0b0"), Mathf.Clamp01((u - .7f) * 3) * .7f);
                a.Blend(xx, y, DongpoArt.Shade(c, .96f - v * .18f, xx, y));
            }
        }

        /// <summary>
        /// The 오로시가네 (flat radish grater) standing on its catch tray: a plate of raised teeth with a short handle at the top;
        /// <paramref name="pile"/> 0-1 fills the tray.
        /// </summary>
        public static void Oroshigane(PixelCanvas a, float cx, float top, float pile)
        {
            float x0 = Mathf.Round(cx - 16), y0 = Mathf.Round(top);
            a.FillRect(x0 + 10, y0 - 9, 12, 10, KitchenArt.Out);
            a.FillRect(x0 + 11, y0 - 8, 10, 9, Sh(KitchenArt.Steel, .6f, 0, 0));
            a.FillRect(x0 + 13, y0 - 6, 6, 3, KitchenArt.Out);
            a.FillRect(x0 - 1, y0 - 1, 34, 50, KitchenArt.Out);
            for (int y = 0; y < 48; y++)
            for (int x = 0; x < 32; x++)
            {
                bool tooth = (x + (y / 3 % 2) * 2) % 4 == 0 && y % 3 == 0 && x > 1 && x < 30;
                float light = tooth ? .98f : .7f - x / 32f * .18f + (y < 2 ? .15f : 0);
                a.Blend((int)x0 + x, (int)y0 + y, Sh(KitchenArt.Steel, light, x, y));
            }

            // The catch tray under it.
            float ty = y0 + 48;
            a.FillRect(x0 - 5, ty - 1, 42, 13, KitchenArt.Out);
            a.FillRect(x0 - 4, ty, 40, 11, Sh(KitchenArt.Steel, .5f, 0, 0));
            a.FillRect(x0 - 4, ty, 40, 2, Sh(KitchenArt.Steel, .82f, 0, 0));
            if (pile > 0)
                Oroshi(a, cx, ty + 6, 6 + 9 * Mathf.Clamp01(pile), 0, 0);
        }
    }

    internal abstract class SmGame : PhaseGame
    {
        protected readonly SmState S;
        protected static readonly Vector2 ClockAt = new Vector2(36, 54);

        protected SmGame(KitchenContext k, SmState s) : base(k) => S = s;
        protected override void Commit() => S.Changed?.Invoke();

        public static void Before(SmState s, int step)
        {
            if (step > 1 && s.Halved < 1)
            {
                s.Rinse = s.Halved = 1;
                s.Dry = 2;
            }

            if (step > 2 && s.RestMin <= 0)
            {
                s.Salt1 = s.Flip = s.Salt2 = 1;
                s.RestMin = 10;
                s.Wipe = 2;
            }

            if (step > 3 && s.PreMin <= 0)
            {
                s.Temp = 4;
                s.PreMin = 4;
            }

            if (step > 4 && s.GrillMin <= 0)
            {
                s.Loaded = 1;
                s.GrillMin = 15;
            }
        }

        public static void Served(PixelCanvas a, SmState s, float cx, float cy)
        {
            GrArt.LongPlate(a, cx, cy, 168, 52);
            if (s.Plated >= 1)
                Sanma.Halves(a, cx - 4, cy - 6, 124, 10, s.Brown, .7f, 0, 0, false, 3);
            if (s.Radish >= 1)
                Sanma.Oroshi(a, cx + 56, cy + 14, 11, s.Squeeze, s.Soy);
            if (s.Lemon >= 1)
                FrArt.Lemon(a, cx + 30, cy + 18);
        }
    }

    // ====================================================================== 1. 씻기 · 물기 · 반 자르기
    internal sealed class SmWashGame : SmGame
    {
        private static readonly Vector2 FishAt = new Vector2(160, 118), TowelAt = new Vector2(34, 150), TapAt = new Vector2(150, 56);
        private const float Len = 140, H = 12;

        public SmWashGame(KitchenContext k, SmState s) : base(k, s)
        {
            S.Reset();
            Add(new Phase
            {
                Key = "rinse", Label = "흐르는 물에 헹구기", Max = 4, Lo = 1, Hi = 2, Zone = "1~2번", Sound = Sfx.Pour, Act = .7f,
                Set = v => S.Rinse = v, Text = v => $"{v:0}번 · " + (v < 1 ? "아직" : v <= 2 ? "깨끗해요" : "살이 물러져요"),
                Note = v => v < 1 ? "씻지 않아 비린내가 남아요" : "너무 오래 헹궈 살이 물러지고 맛이 빠졌어요"
            });
            Add(new Phase
            {
                Key = "dry", Label = "키친타월로 물기 닦기", Max = 6, Lo = 2, Hi = 3, Zone = "2~3번", Sound = Sfx.Tap, Act = .35f,
                Set = v => S.Dry = v, Text = v => $"{v:0}번 · " + (v < 2 ? "물기가 남았어요" : v <= 3 ? "보송해요" : "껍질이 벗겨져요"),
                Note = v => v < 2 ? "물기가 남아 소금이 녹아 흘러요" : "세게 문질러 은빛 껍질이 벗겨졌어요"
            });
            Add(new Phase
            {
                Key = "halve", Label = "반으로 자르기", Max = 3, Lo = 1, Hi = 1, Zone = "1번", Sound = Sfx.Tap, Act = .45f,
                Set = v => S.Halved = v, Text = v => v < 1 ? "통째로" : v > 1 ? "토막이 났어요" : "두 토막", Note = v => v < 1 ? "통째로는 바스켓에 들어가지 않아요" : "너무 잘게 잘라 살이 부서져요"
            });
        }

        protected override string Hint => "헹구기 1~2 → 물기 2~3 → 반 자르기 1";
        protected override string GoodNote() => $"꽁치를 {S.Rinse:0}번 헹구고 물기를 {S.Dry:0}번 닦아 반으로 잘랐어요";

        public override void Skip()
        {
            S.Rinse = S.Halved = 1;
            S.Dry = 2;
        }

        private float Wet => S.Rinse > 0 ? 1 - Mathf.Clamp01(S.Dry / 2f) : .25f;

        public override void Art(PixelCanvas a)
        {
            a.Blit(KitchenArt.CuttingBoard(210, 62), FishAt.x - 105, FishAt.y - 30);
            if (S.Halved >= 1 || Is("halve") && Acting && T > .5f)
                Sanma.Halves(a, FishAt.x, FishAt.y, Len, H, 0, 0, Wet, 0, false, Mathf.Min(8, 4 + S.Halved * 2));
            else
                Sanma.Fish(a, FishAt.x, FishAt.y, Len, H, 0, 0, 0, Wet, 0, 3);
            // The faucet at the back of the counter, its spout arching over the board.
            Faucet(a);
            if (!(Is("dry") && Acting))
                FrArt.Towel(a, TowelAt.x, TowelAt.y, 34, 24, Mathf.Clamp01(S.Dry / 3f) * .8f);
        }

        private static void Faucet(PixelCanvas a)
        {
            float bx = TapAt.x - 22, top = TapAt.y - 18;
            // Base plate, the riser, the arch and the spout pointing down.
            a.FillRect(bx - 7, 60, 16, 6, KitchenArt.Out);
            a.FillRect(bx - 6, 61, 14, 4, Sh(KitchenArt.Steel, .6f, 0, 0));
            a.FillRect(bx - 3, top, 8, 62 - top, KitchenArt.Out);
            a.FillRect(bx - 2, top + 1, 6, 61 - top, Sh(KitchenArt.Steel, .78f, 0, 0));
            a.FillRect(bx - 2, top + 1, 1, 61 - top, Sh(KitchenArt.Steel, .98f, 0, 0));
            a.FillRect(bx - 3, top - 1, TapAt.x - bx + 8, 7, KitchenArt.Out);
            a.FillRect(bx - 2, top, TapAt.x - bx + 6, 5, Sh(KitchenArt.Steel, .82f, 0, 0));
            a.FillRect(bx - 2, top, TapAt.x - bx + 6, 1, Sh(KitchenArt.Steel, .98f, 0, 0));
            a.FillRect(TapAt.x - 1, top + 4, 7, 8, KitchenArt.Out);
            a.FillRect(TapAt.x, top + 5, 5, 6, Sh(KitchenArt.Steel, .66f, 0, 0));
            // The lever on top of the riser.
            a.FillRect(bx - 1, top - 6, 12, 4, KitchenArt.Out);
            a.FillRect(bx, top - 5, 10, 2, Sh(KitchenArt.Steel, .9f, 0, 0));
        }

        public override void ArtTop(PixelCanvas a)
        {
            if (Is("rinse") && Acting)
            {
                // A stream of water running along the fish and splashing off it.
                float x = Mathf.Lerp(FishAt.x - 50, FishAt.x + 50, T);
                for (int y = (int)TapAt.y - 6; y < FishAt.y - 6; y++)
                {
                    float sx = TapAt.x + 2 + (x - TapAt.x - 2) * (y - TapAt.y) / (FishAt.y - TapAt.y);
                    a.FillRect(Mathf.Round(sx), y, 3, 1, Hex("#bfe4ff"), .75f);
                    a.FillRect(Mathf.Round(sx), y, 1, 1, Hex("#ffffff"), .8f);
                }

                for (int i = 0; i < 10; i++)
                {
                    float t = Mathf.Repeat(K.Time * 2 + Hash(i, 2), 1);
                    a.FillRect(Mathf.Round(x + (Hash(i, 5) - .5f) * 30 * t), Mathf.Round(FishAt.y - 8 - Mathf.Sin(t * Mathf.PI) * 8), 1, 1, Hex("#dff2ff"), 1 - t);
                }
            }

            if (Is("dry") && Acting)
            {
                float x = FishAt.x - 50 + Mathf.Repeat(S.Dry, 3) * 40, y = FishAt.y - 4 + Mathf.Sin(T * Mathf.PI) * -3;
                FrArt.Towel(a, x, y, 36, 16, .5f);
                a.Blit(HandDown, Mathf.Round(x - 8), Mathf.Round(y - 24 + Mathf.Sin(T * Mathf.PI) * 4));
            }

            if (Is("halve") && !Done)
            {
                float lift = Acting ? (T < .5f ? 1 - T * 2 : 0) * 14 : 16;
                Knife(a, FishAt.x + 4, FishAt.y - H - 2 - lift + (Acting && T >= .5f ? H : 0));
            }

            if (Done || Acting)
                return;
            if (Is("rinse") && S.Rinse < 1)
                Arrow(a, TapAt.x + 2, TapAt.y - 26);
            else if (Is("dry") && S.Dry < 1)
                Arrow(a, TowelAt.x, TowelAt.y - 18);
        }
    }

    // ====================================================================== 2. 소금 · 10분 · 물기
    internal sealed class SmSaltGame : SmGame
    {
        private static readonly Vector2 TrayAt = new Vector2(150, 108), SaltAt = new Vector2(282, 76), TowelAt = new Vector2(284, 150);
        private const float Len = 124, H = 11;

        public SmSaltGame(KitchenContext k, SmState s) : base(k, s)
        {
            Before(S, 2);
            S.Salt1 = S.Flip = S.Salt2 = S.RestMin = S.Wipe = 0;
            Add(new Phase
            {
                Key = "salt1", Label = "굵은 소금 (첫 면)", Max = 3, Lo = 1, Hi = 1, Zone = "1번 (1g)", Sound = Sfx.Salt, Act = .55f,
                Set = v => S.Salt1 = v, Text = v => v < 1 ? "아직" : v > 1 ? "짜요" : "고루 뿌렸어요", Note = v => v < 1 ? "소금을 뿌리지 않았어요" : "소금을 많이 뿌려 짜요"
            });
            Add(new Phase
            {
                Key = "flip", Label = "뒤집기", Max = 3, Lo = 1, Hi = 1, Zone = "1번", Sound = Sfx.Flip, Act = .6f,
                Set = v => S.Flip = v, Text = v => v < 1 ? "아직" : v > 1 ? "자꾸 뒤집어요" : "뒤집었어요", Note = v => v < 1 ? "뒤집지 않아 한 면만 절여졌어요" : "자꾸 뒤집어 소금이 다 떨어졌어요"
            });
            Add(new Phase
            {
                Key = "salt2", Label = "굵은 소금 (다른 면)", Max = 3, Lo = 1, Hi = 1, Zone = "1번 (1g)", Sound = Sfx.Salt, Act = .55f,
                Set = v => S.Salt2 = v, Text = v => v < 1 ? "아직" : v > 1 ? "짜요" : "양면 다 뿌렸어요", Note = v => v < 1 ? "한쪽 면에만 소금을 뿌렸어요" : "소금을 많이 뿌려 짜요"
            });
            Add(new Phase
            {
                Key = "rest", Label = "그대로 두기", Kind = PhaseKind.Timed, Max = 16, Lo = 9, Hi = 11, Rate = 1.2f, Zone = "10분", Sound = Sfx.Tick,
                Shout = "물기가 맺혔어요!", Set = v => S.RestMin = v,
                Text = v => RmState.Mmss(v) + " · " + (v < 5 ? "소금이 녹아요" : v < 9 ? "물기가 배어 나와요" : v <= 11 ? "물기가 맺혔어요" : "살이 단단해져요"),
                Note = v => v < 9 ? "덜 두어 비린 물기가 다 빠지지 않았어요" : "너무 오래 두어 짜고 살이 퍽퍽해요"
            });
            Add(new Phase
            {
                Key = "wipe", Label = "나온 물기 닦기", Max = 6, Lo = 2, Hi = 3, Zone = "2~3번", Sound = Sfx.Tap, Act = .35f,
                Set = v => S.Wipe = v, Text = v => $"{v:0}번 · " + (v < 2 ? "물기가 남았어요" : v <= 3 ? "깨끗해요" : "소금까지 닦였어요"),
                Note = v => v < 2 ? "비린 물기가 남았어요" : "너무 닦아 소금까지 다 닦였어요"
            });
        }

        protected override string Hint => "소금 1 → 뒤집기 1 → 소금 1 → 10분 → 닦기 2~3";
        protected override string GoodNote() => $"양면에 소금을 뿌려 {RmState.Mmss(S.RestMin)} 두고 나온 물기를 {S.Wipe:0}번 닦았어요";

        public override void Skip()
        {
            S.Salt1 = S.Flip = S.Salt2 = 1;
            S.RestMin = 10;
            S.Wipe = 2;
        }

        public override void Art(PixelCanvas a)
        {
            EggplantArt.Tray(a, TrayAt.x, TrayAt.y, 176, 56);
            bool flipped = S.Flip >= 1 || Is("flip") && Acting && T > .5f;
            // Salt only shows on the face turned up.
            float up = flipped ? Mathf.Min(1.5f, S.Salt2) : Mathf.Min(1.5f, S.Salt1);
            float squash = Is("flip") && Acting ? Mathf.Abs(Mathf.Cos(T * Mathf.PI)) : 1;
            float lift = Is("flip") && Acting ? Mathf.Sin(T * Mathf.PI) * 14 : 0;
            Sanma.Halves(a, TrayAt.x, TrayAt.y - 2 - lift, Len, H * Mathf.Max(.15f, squash), 0, up, 0, S.Beads * (S.RestMin > 0 ? 1 : 0), flipped, 6);
            // The salt dish.
            SpamMayoArt.Bowl(a, SaltAt.x, SaltAt.y, 18, 7, 12);
            for (int i = 0; i < 40; i++)
                a.FillRect(Mathf.Round(SaltAt.x - 12 + Hash(i, 4) * 24), Mathf.Round(SaltAt.y - 4 + Hash(9, i) * 5), 1, 1, Hash(i, 7) < .5f ? Hex("#ffffff") : Hex("#d8dce2"));
            if (Reached("rest"))
                TacoGame.Clock(a, ClockAt.x, ClockAt.y, S.RestMin);
            if (!(Is("wipe") && Acting))
                FrArt.Towel(a, TowelAt.x, TowelAt.y, 32, 22, Mathf.Clamp01(S.Wipe / 3f) * .8f);
        }

        public override void ArtTop(PixelCanvas a)
        {
            if ((Is("salt1") || Is("salt2")) && Acting)
            {
                // A pinch sprinkled from high up along both halves.
                float x = Mathf.Lerp(TrayAt.x - 60, TrayAt.x + 60, T), y = TrayAt.y - 50;
                a.Blit(HandDown, Mathf.Round(x - 8), Mathf.Round(y - 18));
                for (int i = 0; i < 14; i++)
                {
                    float t = Mathf.Repeat(K.Time * 2.4f + Hash(i, 6), 1);
                    a.FillRect(Mathf.Round(x - 3 + Hash(i, 8) * 8 + t * (Hash(i, 2) - .5f) * 10), Mathf.Round(y + 4 + t * 40), 1, 1, Hex("#ffffff"));
                }
            }

            if (Is("wipe") && Acting)
            {
                float x = TrayAt.x - 60 + Mathf.Repeat(S.Wipe, 3) * 50, y = TrayAt.y - 4 + Mathf.Sin(T * Mathf.PI) * -3;
                FrArt.Towel(a, x, y, 34, 16, .6f);
                a.Blit(HandDown, Mathf.Round(x - 8), Mathf.Round(y - 24 + Mathf.Sin(T * Mathf.PI) * 4));
            }

            if (Done || Acting)
                return;
            if ((Is("salt1") && S.Salt1 < 1) || (Is("salt2") && S.Salt2 < 1))
                Arrow(a, SaltAt.x, SaltAt.y - 14);
            else if (Is("wipe") && S.Wipe < 1)
                Arrow(a, TowelAt.x, TowelAt.y - 18);
        }
    }

    // ====================================================================== 3. 예열
    internal sealed class SmPreheatGame : SmGame
    {
        private static readonly Vector2 TrayAt = new Vector2(268, 140);

        public SmPreheatGame(KitchenContext k, SmState s) : base(k, s)
        {
            Before(S, 3);
            S.Temp = S.PreMin = 0;
            Add(new Phase
            {
                Key = "temp", Label = "온도 올리기 (한 번에 10℃)", Max = 8, Lo = 4, Hi = 5, Zone = "190~200℃", Sound = Sfx.Tick, Act = .25f,
                Set = v => S.Temp = v, Text = v => $"{150 + 10 * v:0}℃" + (v < 4 ? " · 낮아요" : v > 5 ? " · 높아요" : ""),
                Note = v => v < 4 ? "온도가 낮아 껍질이 바삭해지지 않아요" : "온도가 높아 겉만 타요"
            });
            Add(new Phase
            {
                Key = "pre", Label = "예열", Kind = PhaseKind.Timed, Max = 8, Lo = 3, Hi = 5, Rate = .6f, Zone = "3~5분", Sound = Sfx.Tick,
                Shout = "예열 됐어요!", Set = v => S.PreMin = v,
                Text = v => RmState.Mmss(v) + " · " + (v < 3 ? "아직 데워지는 중" : v <= 5 ? "안이 뜨거워요" : "빈 채로 오래 돌렸어요"),
                Note = v => v < 3 ? "예열이 덜 돼 처음 몇 분이 쪄지듯 익어요" : "빈 채로 너무 오래 돌렸어요"
            });
        }

        protected override string Hint => "190~200℃ → 예열 3~5분에 누르기";
        protected override string GoodNote() => $"에어프라이어를 {S.TempC}℃로 {S.PreMin:0.#}분 예열했어요";

        public override void Skip()
        {
            S.Temp = 4;
            S.PreMin = 4;
        }

        public override void Art(PixelCanvas a)
        {
            bool on = S.Temp > 0;
            float heat = Reached("pre") ? Mathf.Clamp01(S.PreMin / 3f) * (.8f + Mathf.Sin(K.Time * 3) * .1f) : 0;
            ToastCookieArt.Fryer(a, S.TempC, on, heat, K.Time, (c, wx, wy) =>
            {
                // The empty basket floor seen through the glass.
                for (int x = -30; x <= 30; x += 4)
                    c.FillRect(Mathf.Round(wx + x), Mathf.Round(wy + 12), 2, 1, Mix(Hex("#3a3a42"), Hex("#ff9a4a"), heat * .6f));
            });
            if (heat > .5f)
                JokbalTacoArt.Steam(a, ToastCookieArt.FryX + 30, ToastCookieArt.FryY - 64, 16, heat * .5f, K.Time);
            EggplantArt.Tray(a, TrayAt.x, TrayAt.y, 92, 32);
            Sanma.Halves(a, TrayAt.x, TrayAt.y - 2, 76, 6.5f, 0, .9f, 0, 0, false, 3);
            if (Reached("pre"))
                TacoGame.Clock(a, ClockAt.x, ClockAt.y, S.PreMin);
        }

        public override void ArtTop(PixelCanvas a)
        {
            if (Is("temp") && Acting)
                a.Blit(HandDown, ToastCookieArt.FryX + 16, ToastCookieArt.FryY - 72);
            if (Done || Acting)
                return;
            if (Is("temp") && S.Temp < 4)
                Arrow(a, ToastCookieArt.FryX + 24, ToastCookieArt.FryY - 74);
        }
    }

    // ====================================================================== 4. 굽기
    internal sealed class SmGrillGame : SmGame
    {
        private static readonly Vector2 TrayAt = new Vector2(268, 140);

        public SmGrillGame(KitchenContext k, SmState s) : base(k, s)
        {
            Before(S, 4);
            S.Loaded = S.GrillMin = 0;
            Add(new Phase
            {
                Key = "load", Label = "바스켓에 넣기", Max = 3, Lo = 1, Hi = 1, Zone = "1번", Sound = Sfx.Plop, Act = .7f,
                Set = v => S.Loaded = v, Text = v => v < 1 ? "아직" : v > 1 ? "여닫아 식었어요" : "넣었어요",
                Note = v => v < 1 ? "꽁치를 넣지 않았어요" : "서랍을 자꾸 열어 안이 식었어요"
            });
            Add(new Phase
            {
                Key = "grill", Label = "굽기", Kind = PhaseKind.Timed, Max = 26, Lo = 12, Hi = 18, Rate = 1.6f, Zone = "12~18분", Sound = Sfx.Tick,
                Weight = 2, Shout = "노릇하게 익었어요!", Set = v => S.GrillMin = v,
                Text = v => RmState.Mmss(v) + " · " + (v < 6 ? "껍질이 하얘져요" : v < 12 ? "기름이 배어 나와요" : v <= 18 ? "노릇하게 부풀었어요" : "타고 말라요"),
                Note = v => v < 12 ? "덜 구워 속이 덜 익고 비려요" : "너무 구워 껍질이 타고 살이 말랐어요"
            });
        }

        protected override string Hint => "넣기 1 → 12~18분에 누르기";
        protected override string GoodNote() => $"{S.TempC}℃에서 {RmState.Mmss(S.GrillMin)} 노릇하게 구웠어요";

        public override void Skip()
        {
            S.Loaded = 1;
            S.GrillMin = 15;
        }

        public override void Art(PixelCanvas a)
        {
            bool grilling = Reached("grill");
            float heat = grilling ? .85f + Mathf.Sin(K.Time * 3) * .1f : .6f;
            ToastCookieArt.Fryer(a, S.TempC, true, heat, K.Time, (c, wx, wy) =>
            {
                for (int x = -30; x <= 30; x += 4)
                    c.FillRect(Mathf.Round(wx + x), Mathf.Round(wy + 12), 2, 1, Mix(Hex("#3a3a42"), Hex("#ff9a4a"), .5f));
                if (S.Loaded >= 1)
                {
                    Sanma.Halves(c, wx, wy + 4, 62, 5.5f, S.Brown, .6f, 0, 0, false, 3);
                    if (grilling)
                        GrArt.Spits(c, wx, wy - 2, 56, Mathf.Clamp01(S.GrillMin / 8f), K.Time, 5);
                }
            });
            if (grilling)
                JokbalTacoArt.Steam(a, ToastCookieArt.FryX + 30, ToastCookieArt.FryY - 64, 18, Mathf.Clamp01(S.GrillMin / 10f) * .7f, K.Time);
            EggplantArt.Tray(a, TrayAt.x, TrayAt.y, 92, 32);
            if (S.Loaded < 1 && !(Is("load") && Acting))
                Sanma.Halves(a, TrayAt.x, TrayAt.y - 2, 76, 6.5f, 0, .9f, 0, 0, false, 3);
            if (grilling)
                TacoGame.Clock(a, ClockAt.x, ClockAt.y, S.GrillMin);
        }

        public override void ArtTop(PixelCanvas a)
        {
            if (Is("load") && Acting)
            {
                // Carried across and slid into the drawer window.
                float t = T, x = Mathf.Lerp(TrayAt.x, ToastCookieArt.FryX, t), y = Mathf.Lerp(TrayAt.y - 2, ToastCookieArt.FryY + 22, t) - Mathf.Sin(t * Mathf.PI) * 30;
                Sanma.Halves(a, x, y, Mathf.Lerp(76, 62, t), Mathf.Lerp(6.5f, 5.5f, t), 0, .9f, 0, 0, false, 3);
                RamenArt.Chopsticks(a, x + 30, y - 30, x + 8, y - 3);
            }

            if (Done || Acting)
                return;
            if (Is("load") && S.Loaded < 1)
                Arrow(a, TrayAt.x, TrayAt.y - 16);
        }
    }

    // ====================================================================== 5. 무 · 담기
    internal sealed class SmServeGame : SmGame
    {
        private static readonly Vector2 PlateAt = new Vector2(132, 136), BasketAt = new Vector2(60, 84), GraterAt = new Vector2(262, 48), LemonAt = new Vector2(300, 156),
            SoyAt = new Vector2(216, 64);

        public SmServeGame(KitchenContext k, SmState s) : base(k, s)
        {
            Before(S, 5);
            S.Grate = S.Squeeze = S.Plated = S.Radish = S.Lemon = S.Soy = 0;
            Add(new Phase
            {
                Key = "grate", Label = "무 갈기", Max = 12, Lo = 5, Hi = 8, Zone = "5~8번 (70g)", Sound = Sfx.Grate, Act = .3f,
                Set = v => S.Grate = v, Text = v => $"{v:0}번 · {Mathf.Min(100, v * 10):0}g" + (v < 5 ? " · 모자라요" : v > 8 ? " · 많아요" : ""),
                Note = v => v < 5 ? "간 무가 모자라요" : "무를 너무 많이 갈았어요"
            });
            Add(new Phase
            {
                Key = "squeeze", Label = "살짝 짜기", Max = 3, Lo = 1, Hi = 1, Zone = "1번", Sound = Sfx.Drip, Act = .6f,
                Set = v => S.Squeeze = v, Text = v => v < 1 ? "물이 흥건해요" : v > 1 ? "바싹 짰어요" : "촉촉하게 짰어요",
                Note = v => v < 1 ? "짜지 않아 무즙이 접시에 흘러요" : "너무 짜서 무가 퍽퍽해요"
            });
            Add(new Phase
            {
                Key = "place", Label = "꽁치 담기", Max = 3, Lo = 1, Hi = 1, Zone = "1번", Sound = Sfx.Plop, Act = .65f,
                Set = v => S.Plated = v, Text = v => v >= 1 ? "담았어요" : "아직", Note = v => v < 1 ? "꽁치를 담지 않았어요" : "자꾸 옮기다 살이 부서졌어요"
            });
            Add(new Phase
            {
                Key = "radish", Label = "간 무 곁들이기", Max = 3, Lo = 1, Hi = 1, Zone = "1번", Sound = Sfx.Plop, Act = .55f,
                Set = v => S.Radish = v, Text = v => v >= 1 ? "곁들였어요" : "아직", Note = v => v < 1 ? "간 무를 곁들이지 않았어요" : "무를 여기저기 흩어 놓았어요"
            });
            Add(new Phase
            {
                Key = "lemon", Label = "레몬 곁들이기", Max = 3, Lo = 1, Hi = 1, Zone = "1조각", Sound = Sfx.Plop, Act = .5f,
                Set = v => S.Lemon = v, Text = v => v >= 1 ? "곁들였어요" : "아직", Note = v => v < 1 ? "레몬을 곁들이지 않았어요" : "레몬을 너무 많이 올렸어요"
            });
            Add(new Phase
            {
                Key = "soy", Label = "무에 간장 (선택)", Max = 3, Lo = 0, Hi = 1, Zone = "0~1방울", Sound = Sfx.Drip, Act = .5f,
                Set = v => S.Soy = v, Text = v => v >= 1 ? "한 방울" : "없이", Note = v => "간장을 많이 부어 짜요"
            });
        }

        protected override string Hint => "갈기 5~8 → 짜기 1 → 꽁치 1 → 무 1 → 레몬 1 → 간장 0~1";
        protected override string GoodNote() => S.Brown >= .7f && S.Brown <= 1.3f ? "노릇한 꽁치에 간 무와 레몬을 곁들였어요" : "담았지만 꽁치 굽기가 아쉬워요";

        public override void Skip()
        {
            S.Grate = 6;
            S.Squeeze = S.Plated = S.Radish = S.Lemon = 1;
        }

        public override void Art(PixelCanvas a)
        {
            GrArt.LongPlate(a, PlateAt.x, PlateAt.y, 168, 52);
            if (S.Plated >= 1)
                Sanma.Halves(a, PlateAt.x - 4, PlateAt.y - 6, 124, 10, S.Brown, .7f, 0, 0, false, 3);
            // Lifted out of the fryer basket onto a tray.
            EggplantArt.Tray(a, BasketAt.x, BasketAt.y, 84, 30);
            if (S.Plated < 1 && !(Is("place") && Acting))
                Sanma.Halves(a, BasketAt.x, BasketAt.y - 2, 70, 6.5f, S.Brown, .6f, 0, 0, false, 3);
            if (S.Radish >= 1)
                Sanma.Oroshi(a, PlateAt.x + 56, PlateAt.y + 14, 11, S.Squeeze, S.Soy);
            if (S.Lemon >= 1)
                FrArt.Lemon(a, PlateAt.x + 30, PlateAt.y + 18);
            // The grater with what has been grated so far; the radish shrinks as it goes.
            float pile = S.Radish >= 1 || Is("radish") && Acting ? 0 : Mathf.Clamp01(S.Grate / 6f);
            Sanma.Oroshigane(a, GraterAt.x, GraterAt.y, pile);
            if (S.Squeeze >= 1 && pile > 0)
                a.FillRect(GraterAt.x - 20, GraterAt.y + 56, 40, 2, Sh(KitchenArt.Steel, .5f, 0, 0));
            if (!(Is("grate") && Acting))
                Sanma.Daikon(a, GraterAt.x + 22, GraterAt.y + 74, Mathf.Max(0, 30 - S.Grate * 3), 7);
            if (!(Is("lemon") && Acting) && S.Lemon < 1)
                FrArt.Lemon(a, LemonAt.x, LemonAt.y);
            if (!(Is("soy") && Acting))
                a.Blit(YukjeonArt.Bottle(6), SoyAt.x - 6, SoyAt.y - 20);
        }

        public override void ArtTop(PixelCanvas a)
        {
            if (Is("grate") && Acting)
            {
                // The radish rubbed up and down the teeth, held end-on.
                float y = GraterAt.y + 8 + Mathf.PingPong(T * 2, 1) * 30;
                Sanma.Daikon(a, GraterAt.x - 14, y, Mathf.Max(4, 30 - S.Grate * 3), 7);
                a.Blit(HandDown, Mathf.Round(GraterAt.x - 4), Mathf.Round(y - 22));
                for (int i = 0; i < 4; i++)
                    a.FillRect(Mathf.Round(GraterAt.x - 10 + Hash(i, (int)(K.Time * 10)) * 20), Mathf.Round(y + 8 + i * 3), 1, 1, Hex("#ffffff"));
            }

            if (Is("squeeze") && Acting)
            {
                float x = GraterAt.x, y = GraterAt.y + 40 - Mathf.Sin(T * Mathf.PI) * 6;
                Sanma.Oroshi(a, x, y, 9 - Mathf.Sin(T * Mathf.PI) * 2, 1, 0);
                a.Blit(HandDown, Mathf.Round(x - 8), Mathf.Round(y - 22));
                for (int d = 0; d < 3; d++)
                    a.FillRect(Mathf.Round(x - 4 + d * 4), Mathf.Round(y + 6 + Mathf.Repeat(K.Time * 30 + d * 5, 12)), 1, 2, Hex("#cfe8f4"));
            }

            if (Is("place") && Acting)
            {
                float t = T, x = Mathf.Lerp(BasketAt.x, PlateAt.x - 4, t), y = Mathf.Lerp(BasketAt.y, PlateAt.y - 6, t) - Mathf.Sin(t * Mathf.PI) * 24;
                Sanma.Halves(a, x, y, Mathf.Lerp(70, 124, t), Mathf.Lerp(6.5f, 10, t), S.Brown, .65f, 0, 0, false, 3);
                RamenArt.Chopsticks(a, x + 34, y - 30, x + 10, y - 3);
            }

            if (Is("radish") && Acting)
            {
                float t = T, x = Mathf.Lerp(GraterAt.x, PlateAt.x + 56, t), y = Mathf.Lerp(GraterAt.y + 54, PlateAt.y + 14, t) - Mathf.Sin(t * Mathf.PI) * 22;
                Sanma.Oroshi(a, x, y, 11, S.Squeeze, 0);
                RamenArt.Chopsticks(a, x + 24, y - 26, x + 4, y - 4);
            }

            if (Is("lemon") && Acting)
            {
                float t = T, x = Mathf.Lerp(LemonAt.x, PlateAt.x + 30, t), y = Mathf.Lerp(LemonAt.y, PlateAt.y + 18, t) - Mathf.Sin(t * Mathf.PI) * 20;
                FrArt.Lemon(a, x, y);
                a.Blit(HandDown, Mathf.Round(x - 8), Mathf.Round(y - 22));
            }

            if (Is("soy") && Acting)
            {
                float x = PlateAt.x + 58, y = PlateAt.y - 14;
                a.Blit(YukjeonArt.Bottle(6), Mathf.Round(x - 6), Mathf.Round(y - 20 + Mathf.Sin(T * Mathf.PI) * 2));
                if (T > .4f)
                    a.FillRect(Mathf.Round(x - 4), Mathf.Round(y + 2 + (T - .4f) * 30), 1, 2, Hex("#4a2410"));
            }

            if (Done || Acting)
                return;
            if (Is("grate") && S.Grate < 1)
                Arrow(a, GraterAt.x + 36, GraterAt.y + 60);
            else if (Is("place") && S.Plated < 1)
                Arrow(a, BasketAt.x, BasketAt.y - 18);
            else if (Is("lemon") && S.Lemon < 1)
                Arrow(a, LemonAt.x, LemonAt.y - 14);
            else if (Is("soy") && S.Soy < 1)
                Arrow(a, SoyAt.x, SoyAt.y - 26);
        }
    }
}
