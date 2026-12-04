using System;
using UnityEngine;
using static FantasyClinaryArk.Px;

namespace FantasyClinaryArk
{
    /// <summary>
    /// C09 09화 · 시험 전날 — 카츠돈 (심야식당 재현 레시피). Source: 돼지 등심 150g을 두드려 펴 소금 · 후추; 밀가루 2큰술 → 달걀 1개 →
    /// 빵가루 45g; 170~175℃에서 4~6분 튀겨 2분 휴지; 다시 100ml · 간장 1큰술 · 미림 1큰술 · 설탕 1작은술에 양파 1/4개를 넣어 3분 끓이고;
    /// 돈가스를 썰어 올려 달걀 1개를 둘러 붓고 뚜껑을 덮어 익힌 뒤; 밥 200g 위에 미끄러지듯 얹는다.
    /// Decided here (원문에 없어 정한 값): 두드리기 4~6번, 소금 1꼬집, 후추 1~2번, 누르기 2~4번, 중불, 휴지 1분 45초~2분 15초, 양파 4~6번
    /// 썰기, 다시 50ml 계량컵 2번, 3분 = 2분 45초~3분 15초, 돈가스 5~6번 썰기, 달걀 3~5번 풀기, 뚜껑 덮고 1분~1분 30초.
    /// </summary>
    internal sealed class KdState
    {
        public float Pound = 5, Salt = 1, Pepper = 1;
        public readonly FrBatch B = new FrBatch();
        public float In = 1, FryMin = 5, Lifted = 1, RestMin = 2;
        public float Slice = 5, Dashi = 2, Soy = 1, Mirin = 1, Sugar = 1, OnionIn = 1, SimmerMin = 3;
        public float Cut = 5, Placed = 1, Beat = 4, Pour = 1, Lid = 1, EggMin = 1.25f;
        public float Rice = 1, Slid = 1;
        public Action Changed;

        public KdState() => B.Fill(1);

        /// <summary>The crust: 노릇 at 5 minutes in 172℃ oil, faster when hotter.</summary>
        public float Brown => FryMin / 5f * Mathf.Clamp(B.Temp / 172f, .6f, 1.3f);

        public bool Cooked => FryMin >= 4;

        /// <summary>How set the egg is: 1 = just set but still soft (about 1분 15초 under the lid).</summary>
        public float Set => EggMin / 1.25f;

        public void Reset()
        {
            Pound = Salt = Pepper = In = FryMin = Lifted = RestMin = 0;
            Slice = Dashi = Soy = Mirin = Sugar = OnionIn = SimmerMin = 0;
            Cut = Placed = Beat = Pour = Lid = EggMin = Rice = Slid = 0;
            B.Reset();
            Changed?.Invoke();
        }

        public string Summary() => $"튀김 {RmState.Mmss(FryMin)} · 끓이기 {RmState.Mmss(SimmerMin)} · 달걀 {RmState.Mmss(EggMin)}";
    }

    internal static class Katsudon
    {
        public static readonly Color32 RawC = Hex("#eaa094"), MeatDone = Hex("#f2e2cc"), MeatRaw = Hex("#e4a69a"), DashiC = Hex("#dcb060"),
            YolkC = Hex("#f6b820"), WhiteC = Hex("#f6efd6");

        public static void Piece(PixelCanvas a, float x, float y, int stage, float brown, int i, float k) =>
            FrArt.Coated(a, x, y, 27 * k, 16 * k, 0, RawC, stage, brown, 7, -.05f);

        public static Color32 Broth(KdState s) => Mix(DashiC, Hex("#8a4416"), Mathf.Clamp01(s.Soy * .55f + s.Mirin * .1f));

        public static PotatoKitchen.CustomCourse Course(Recipe recipe)
        {
            var s = new KdState();
            var course = new PotatoKitchen.CustomCourse
            {
                Dish = "카츠돈",
                Stage = recipe.Id,
                FinishLabel = "완성된 카츠돈 보기",
                GoodLine = "바삭하던 튀김옷이 달큰한 국물을 머금고, 달걀이 몽글몽글! 이거 먹으면 내일 시험 붙겠다!",
                BadLine = "음… 고기가 덜 익었거나 달걀이 너무 익었어. 고기 중심 익힘과 달걀이 충분히 익었는지 확인해 보자!",
            };
            s.Changed = () => course.Measure = s.Summary();
            course.Reset = s.Reset;
            course.DrawResult = (art, k) =>
            {
                KdGame.Served(art, s, 150, 96, k.Time);
                k.Parts.Draw(art);
            };
            course.Steps = new[]
            {
                new PotatoKitchen.StepDef
                {
                    Name = "등심 두드려 펴고 밑간", Time = 40, Demo = PotatoKitchen.Demo.Tap,
                    Make = k => new KdPrepGame(k, s),
                    Desc = "돼지 등심 150g을 고기 망치로 4~6번 두드려 고르게 펴고, 소금 1꼬집과 후추 1~2번을 뿌려요.",
                    Hint = "두드리기 4~6 → 소금 1 → 후추 1~2", Clue = "1 · 등심을 두드려 펴고 소금 · 후추"
                },
                new PotatoKitchen.StepDef
                {
                    Name = "밀가루 · 달걀 · 빵가루 입히기", Time = 35, Demo = PotatoKitchen.Demo.Tap,
                    Make = k => new FrBreadGame(k, s.B, 1, "등심 1장", "장", Piece, () => KdGame.Before(s, 2), () => s.Changed?.Invoke()),
                    Desc = "밀가루 2큰술 → 풀어 둔 달걀 → 빵가루 45g 순서로 묻히고, 2~4번 꾹 눌러 붙여요.",
                    Hint = "밀가루 1 → 달걀 1 → 빵가루 1 → 누르기 2~4", Clue = "2 · 밀가루 → 달걀 → 빵가루"
                },
                new PotatoKitchen.StepDef
                {
                    Name = "기름 170~175℃로 데우기", Time = 35, Stove = true, Demo = PotatoKitchen.Demo.Tap,
                    Make = k => new FrHeatGame(k, s.B, () => KdGame.Before(s, 3), () => s.Changed?.Invoke(), a =>
                    {
                        FrArt.Tray(a, 268, 150, 64, 30, 2, 0);
                        Piece(a, 268, 148, 3, 0, 0, .9f);
                    }),
                    Desc = "중불을 켜고, 기름 온도계 바늘이 초록 칸(170~175℃)에 들어올 때 눌러요.",
                    Hint = "중불 → 170~175℃에 누르기", Clue = "3 · 170~175℃ 기름에"
                },
                new PotatoKitchen.StepDef
                {
                    Name = "4~6분 튀기고 2분 쉬게 두기", Time = 50, Stove = true, Demo = PotatoKitchen.Demo.Tap,
                    Make = k => new KdFryGame(k, s),
                    Desc = "보완 기준 두께 1cm의 등심을 넣어요. 4~6분은 참고 시간이며 중심까지 충분히 익힌 뒤 건져 2분 쉬어요. 휴지가 덜 익은 고기를 해결해 주지는 않아요.",
                    Hint = "넣기 1 → 4~6분에 누르기 → 건지기 → 2분에 누르기", Clue = "3 · 4~6분 튀긴 뒤 2분 휴지"
                },
                new PotatoKitchen.StepDef
                {
                    Name = "다시 · 양념 · 양파 3분 끓이기", Time = 60, Stove = true, Demo = PotatoKitchen.Demo.Tap,
                    Make = k => new KdSauceGame(k, s),
                    Desc = "양파 1/4개를 4~6번 썰고, 작은 팬에 다시 100ml · 간장 1큰술 · 미림 1큰술 · 설탕 1작은술을 넣어 양파와 함께 3분 끓여요.",
                    Hint = "양파 4~6 → 다시 2 → 간장 1 → 미림 1 → 설탕 1 → 양파 넣기 → 3분", Clue = "4 · 다시 · 간장 · 미림 · 설탕에 양파를 넣어 3분"
                },
                new PotatoKitchen.StepDef
                {
                    Name = "돈가스 얹고 달걀 둘러 익히기", Time = 55, Stove = true, Demo = PotatoKitchen.Demo.Tap,
                    Make = k => new KdEggGame(k, s),
                    Desc = "돈가스를 5~6번 썰어 국물에 얹고, 달걀 1개를 3~5번 가볍게 풀어 둘러 부어요. 뚜껑을 덮고 1분~1분 30초, 달걀이 몽글할 때 불을 꺼요.",
                    Hint = "썰기 5~6 → 얹기 1 → 풀기 3~5 → 붓기 1 → 뚜껑 1 → 1~1분 30초", Clue = "5 · 돈가스를 썰어 올리고 달걀을 둘러 뚜껑을 덮는다"
                },
                new PotatoKitchen.StepDef
                {
                    Name = "밥 위에 국물째 얹기", Time = 30, Demo = PotatoKitchen.Demo.Tap,
                    Make = k => new KdServeGame(k, s),
                    Desc = "덮밥 그릇에 밥 200g을 담고, 팬을 기울여 돈가스와 달걀을 국물째 미끄러지듯 얹어요.",
                    Hint = "밥 1 → 미끄러뜨리기 1", Clue = "6 · 밥 위에 미끄러지듯 얹는다"
                }
            };
            course.Measure = s.Summary();
            return course;
        }
    }

    internal abstract class KdGame : PhaseGame
    {
        protected readonly KdState S;
        protected static readonly Vector2 PotC = FrHeatGame.PotC, ClockAt = new Vector2(36, 82), KnobAt = FrHeatGame.KnobAt,
            PanC = new Vector2(96, 108);
        protected const float PanRx = 52, PanRy = 20;
        private static PixelSprite board, smallBoard;

        protected KdGame(KitchenContext k, KdState s) : base(k) => S = s;
        protected static Color32 Shade(Color32 c, float l, int x, int y) => DongpoArt.Shade(c, l, x, y);
        protected override void Commit() => S.Changed?.Invoke();
        protected static PixelSprite Board => board ??= KitchenArt.CuttingBoard(284, 82);
        protected static PixelSprite SmallBoard => smallBoard ??= KitchenArt.CuttingBoard(88, 48);

        public static void Before(KdState s, int step)
        {
            if (step > 1 && s.Pepper <= 0)
            {
                s.Pound = 5;
                s.Salt = s.Pepper = 1;
            }

            if (step > 2 && s.B.Press <= 0)
                s.B.Fill(1);
            if (step > 3 && s.B.Heat <= 0)
            {
                s.B.Fire = 1;
                s.B.Heat = 6;
            }

            if (step > 4 && s.RestMin <= 0)
            {
                s.In = s.Lifted = 1;
                s.FryMin = 5;
                s.RestMin = 2;
            }

            if (step > 5 && s.SimmerMin <= 0)
            {
                s.Slice = 5;
                s.Dashi = 2;
                s.Soy = s.Mirin = s.Sugar = s.OnionIn = 1;
                s.SimmerMin = 3;
            }

            if (step > 6 && s.EggMin <= 0)
            {
                s.Cut = 5;
                s.Placed = s.Pour = s.Lid = 1;
                s.Beat = 4;
                s.EggMin = 1.25f;
            }
        }

        // ------------------------------------------------------------------ art

        /// <summary>
        /// The fried cutlet sliced across: the crust with dark cut lines, each showing a thin pale (or pink, if underdone)
        /// edge of meat; <paramref name="soak"/> darkens the lower half where it sits in the broth.
        /// </summary>
        public static void Sliced(PixelCanvas a, KdState s, float cx, float cy, float rx, float ry, int cuts, float soak)
        {
            FrArt.Coated(a, cx, cy, rx, ry, 0, Katsudon.RawC, 3, s.Brown, 7, 0);
            Color32 meat = s.Cooked ? Katsudon.MeatDone : Katsudon.MeatRaw;
            for (int j = 0; j < cuts; j++)
            {
                float u = -1 + 2f * (j + 1) / (cuts + 1);
                int x = Mathf.RoundToInt(cx + u * rx);
                for (int y = Mathf.FloorToInt(cy - ry); y <= cy + ry; y++)
                {
                    float v = (y + .5f - cy) / ry;
                    if (Mathf.Pow(Mathf.Abs(u), 2.6f) + Mathf.Pow(Mathf.Abs(v), 2.6f) > .86f)
                        continue;
                    a.Blend(x, y, KitchenArt.Out, .9f);
                    a.Blend(x + 1, y, Shade(meat, .9f - v * .1f, x + 1, y));
                    if (v < -.62f)
                        a.Blend(x + 1, y, Hex("#fbf6ec"));                     // the fat line at the edge of the loin
                }
            }

            if (soak <= 0)
                return;
            for (int y = Mathf.FloorToInt(cy); y <= cy + ry + 1; y++)
            for (int x = Mathf.FloorToInt(cx - rx - 1); x <= cx + rx + 1; x++)
            {
                float u = (x + .5f - cx) / rx, v = (y + .5f - cy) / ry;
                if (Mathf.Pow(Mathf.Abs(u), 2.6f) + Mathf.Pow(Mathf.Abs(v), 2.6f) > .95f)
                    continue;
                if (Vn(x / 2f, y / 1.5f + 3) < .3f + v * .6f)
                    a.Blend(x, y, FrArt.SoyC, soak * .45f * v);
            }
        }

        /// <summary>
        /// Beaten egg poured round: yellow ribbons with streaks of white, glossy and see-through while raw, soft and opaque
        /// once <paramref name="set"/> reaches 1, pale and dry past 1.5. Over the cutlet (the hole) it lies thinner.
        /// </summary>
        public static void Egg(PixelCanvas a, float cx, float cy, float rx, float ry, float pour, float set, int seed, float time,
            float hx = 0, float hy = 0, float hrx = 0, float hry = 0)
        {
            if (pour <= 0)
                return;
            float st = Mathf.Clamp01(set), dry = Mathf.Clamp01((set - 1.4f) / .8f);
            for (int y = Mathf.FloorToInt(cy - ry); y <= cy + ry; y++)
            for (int x = Mathf.FloorToInt(cx - rx); x <= cx + rx; x++)
            {
                float u = (x + .5f - cx) / rx, v = (y + .5f - cy) / ry;
                if (u * u + v * v > 1)
                    continue;
                float cover = (.3f + .4f * Mathf.Clamp01(pour)) * (1 - Mathf.Max(0, u * u + v * v - .75f) * 1.6f);
                if (hrx > 0 && Sq((x + .5f - hx) / hrx) + Sq((y + .5f - hy) / hry) < 1)
                    cover *= .45f;
                float n = Vn(x / 6f + seed * 5, y / 3.6f);
                if (n > cover)
                    continue;
                bool white = Vn(x / 4.5f + seed * 3 + 17, y / 2.4f) > .64f;
                Color32 c = white ? Mix(Katsudon.WhiteC, Hex("#fffcf2"), st) : Mix(Katsudon.YolkC, Hex("#f8d060"), st * .6f + dry * .3f);
                if (cover - n < .05f)
                    c = Mix(c, Hex("#c8861a"), .35f);                          // the ribbon's edge
                float light = .86f + (Vn(x / 1.3f + time * .3f, y / 1.3f) > .72f ? .16f * (1 - st) : 0) - dry * .06f;
                float alpha = white ? Mathf.Lerp(.5f, 1, st) : Mathf.Lerp(.8f, 1, st);
                a.Blend(x, y, Shade(c, light, x, y), alpha);
            }
        }

        /// <summary>
        /// The small pan's contents: the broth (gold 다시 darkened by 간장), the onion slices soaking, bubbles while it boils,
        /// the sliced cutlet and the egg round it.
        /// </summary>
        public static void InPan(PixelCanvas a, KdState s, float cx, float cy, float rx, float ry, float time, bool katsu, float boil, int cuts = -1)
        {
            float liquid = Mathf.Clamp01(s.Dashi * .4f + (s.Soy + s.Mirin) * .1f) * (1 - Mathf.Clamp01(s.SimmerMin / 3f) * .12f);
            float k = .4f + .6f * liquid, lrx = (rx - 6) * k, lry = (ry - 5) * k, ly = cy + 1;
            Color32 broth = Katsudon.Broth(s);
            if (liquid > 0)
                for (int y = Mathf.FloorToInt(ly - lry); y <= ly + lry; y++)
                for (int x = Mathf.FloorToInt(cx - lrx); x <= cx + lrx; x++)
                {
                    float e = Sq((x + .5f - cx) / lrx) + Sq((y + .5f - ly) / lry);
                    if (e > 1)
                        continue;
                    float light = .6f - (x - cx) / lrx * .06f + (y - ly) / lry * .08f + (e > .85f ? .12f : 0);
                    if (Mathf.Abs(y + .5f - (ly - lry * .45f) - Mathf.Sin(x * .1f + time) * .8f) < .7f && Hash(x / 5, 7) < .55f)
                        light += .2f;
                    a.Blend(x, y, Shade(broth, light, x, y), .92f);
                }

            if (s.OnionIn > 0)
            {
                float fry = Mathf.Clamp01(s.SimmerMin / 3f) * .45f;
                for (int i = 0; i < 18; i++)
                {
                    float ang = Hash(i, 41) * 6.28f, r = Mathf.Sqrt(Hash(41, i)) * .78f;
                    CdArt.OnionStrip(a, cx + Mathf.Cos(ang) * lrx * r, ly + Mathf.Sin(ang) * lry * r, fry, i + 3, broth);
                }
            }

            if (boil > 0 && liquid > 0)
                GangDoenjangArt.Bubbles(a, cx, ly, lrx * .85f, lry * .85f, boil, 0, broth, time);
            if (katsu)
                Sliced(a, s, cx, cy, 25, 14, cuts < 0 ? Mathf.RoundToInt(Mathf.Min(6, s.Cut)) : cuts, .6f);
            Egg(a, cx, ly, lrx, lry, s.Pour, s.Set, 3, time, cx, cy, katsu ? 25 : 0, 14);
        }

        /// <summary>The 덮밥 그릇: rice, then (once slid on) the broth soaking in, onions, the sliced katsu and the egg.</summary>
        public static void Bowl(PixelCanvas a, KdState s, float cx, float cy, float rx, float ry, float depth, float time)
        {
            SpamMayoArt.Bowl(a, cx, cy, rx, ry, depth);
            SpamMayoArt.Rice(a, cx, cy, rx, ry, s.Rice);
            if (s.Slid > 0)
                Topping(a, s, cx, cy + 1, rx - 8, ry - 5, time);
        }

        public static void Topping(PixelCanvas a, KdState s, float cx, float cy, float rx, float ry, float time)
        {
            Color32 broth = Katsudon.Broth(s);
            for (int y = Mathf.FloorToInt(cy - ry); y <= cy + ry; y++)
            for (int x = Mathf.FloorToInt(cx - rx); x <= cx + rx; x++)
            {
                float e = Sq((x + .5f - cx) / rx) + Sq((y + .5f - cy) / ry);
                if (e < 1 && Vn(x / 2.5f + 9, y / 2f) < .7f - e * .3f)
                    a.Blend(x, y, Shade(broth, .62f + (Hash(x, y) < .2f ? .1f : 0), x, y), .7f);
            }

            float fry = Mathf.Clamp01(s.SimmerMin / 3f) * .45f;
            for (int i = 0; i < 14; i++)
            {
                float ang = Hash(i, 43) * 6.28f, r = .4f + Hash(43, i) * .5f;
                CdArt.OnionStrip(a, cx + Mathf.Cos(ang) * rx * r, cy + Mathf.Sin(ang) * ry * r, fry, i + 5, broth);
            }

            float kx = rx * .74f, ky = ry * .86f;
            Sliced(a, s, cx, cy - 1, kx, ky, Mathf.RoundToInt(Mathf.Min(6, s.Cut)), .6f);
            Egg(a, cx, cy, rx, ry, s.Pour, s.Set, 3, time, cx, cy - 1, kx, ky);
        }

        /// <summary>The finished bowl on the result screen.</summary>
        public static void Served(PixelCanvas a, KdState s, float cx, float cy, float time)
        {
            Bowl(a, s, cx, cy, 62, 22, 36, time);
            JokbalTacoArt.Steam(a, cx - 30, cy - 34, 60, .5f, time);
            RamenArt.Chopsticks(a, cx + 70, cy + 40, cx + 112, cy - 14);
        }

        /// <summary>The small 덮밥 팬 on its burner.</summary>
        protected void Pan(PixelCanvas a, float cx, float cy, bool fire)
        {
            PuddingArt.Burner(a, cx, cy + 10, PanRx - 12, PanRy - 6, fire, K.Time);
            EggplantArt.Pan(a, cx, cy, PanRx, PanRy);
        }

        /// <summary>A glass lid: a pale see-through dome with a steel rim and a knob, misted inside.</summary>
        public static void Lid(PixelCanvas a, float cx, float cy, float rx, float ry, float mist, float time)
        {
            for (int y = Mathf.FloorToInt(cy - ry - 8); y <= cy + ry + 1; y++)
            for (int x = Mathf.FloorToInt(cx - rx - 1); x <= cx + rx + 1; x++)
            {
                float u = (x + .5f - cx) / rx, v = (y + .5f - cy) / ry;
                float rim = u * u + v * v;
                float dome = u * u + Sq((y + .5f - cy + 6 * Mathf.Sqrt(Mathf.Max(0, 1 - u * u))) / ry);
                if (rim > 1.08f && (dome > 1 || y > cy))
                    continue;
                if (rim <= 1.08f && rim > .9f && y >= cy - 1)
                {
                    a.Blend(x, y, rim > 1.01f ? KitchenArt.Out : KitchenArt.Steel[4]);
                    continue;
                }

                a.Blend(x, y, Hex("#e8f0f4"), .14f + mist * .22f * Vn(x / 3f, y / 2f + time * .2f));
                if (Mathf.Abs(u + .45f) < .05f && v < .2f)
                    a.Blend(x, y, Hex("#ffffff"), .5f);
            }

            float top = cy - 6 - ry;
            a.Ellipse(cx, top + 1, 6, 3, KitchenArt.Out);
            a.Ellipse(cx, top, 5, 2.4f, KitchenArt.Steel[3]);
            a.FillRect(cx - 3, top - 1, 4, 1, KitchenArt.Steel[5]);
        }

        /// <summary>A meat mallet: a ridged steel head on a short wooden handle angled up to the right.</summary>
        public static void Mallet(PixelCanvas a, float x, float y)
        {
            for (int i = 0; i < 30; i++)
            {
                float hx = Mathf.Round(x + 2 + i * .8f), hy = Mathf.Round(y - 5 - i * .75f);
                a.FillRect(hx - 1, hy - 1, 5, 4, KitchenArt.Out);
            }

            for (int i = 0; i < 30; i++)
            {
                float hx = Mathf.Round(x + 2 + i * .8f), hy = Mathf.Round(y - 5 - i * .75f);
                a.FillRect(hx, hy, 3, 2, Sh(KitchenArt.Wood, .64f - (i % 7 == 0 ? .1f : 0), i, 0));
            }

            a.FillRect(x - 10, y - 6, 20, 11, KitchenArt.Out);
            a.FillRect(x - 9, y - 5, 18, 9, KitchenArt.Steel[3]);
            a.FillRect(x - 9, y - 5, 18, 2, KitchenArt.Steel[5]);
            for (int i = 0; i < 9; i++)
                a.FillRect(x - 9 + i * 2, y + 3, 1, 1, KitchenArt.Steel[1]);
        }

        protected static void Shaker(PixelCanvas a, float x, float y, bool salt) =>
            a.Blit(PulledPorkArt.Jar(salt ? Hex("#f4f4f0") : Hex("#2e2622"), salt ? Hex("#c8c8c8") : Hex("#2a2a2a")), x - 7, y - 10);

        protected static void ShakerTilted(PixelCanvas a, float x, float y, bool salt, float t) =>
            a.BlitRotated(PulledPorkArt.Jar(salt ? Hex("#f4f4f0") : Hex("#2e2622"), salt ? Hex("#c8c8c8") : Hex("#2a2a2a")), x, y + Mathf.Sin(t * Mathf.PI * 2) * 3, 2.6f, -7, -10);
    }

    // ====================================================================== 1. 두드리고 밑간
    internal sealed class KdPrepGame : KdGame
    {
        private static readonly Vector2 MeatAt = new Vector2(132, 118), MalletAt = new Vector2(60, 150), SaltAt = new Vector2(248, 150), PepperAt = new Vector2(280, 150);

        public KdPrepGame(KitchenContext k, KdState s) : base(k, s)
        {
            S.Reset();
            Add(new Phase
            {
                Key = "pound", Label = "고기 망치로 두드리기", Max = 9, Lo = 4, Hi = 6, Zone = "4~6번", Sound = Sfx.Stamp, Act = .35f,
                Set = v => S.Pound = v, Text = v => $"{v:0}번 · " + (v < 4 ? "아직 두꺼워요" : v <= 6 ? "1cm로 고르게 펴졌어요" : "얇아져 찢어지려 해요"),
                Note = v => v < 4 ? "덜 두드려 두껍고 질겨요" : "너무 두드려 고기가 찢어지고 얇아졌어요"
            });
            Add(new Phase
            {
                Key = "salt", Label = "소금 (꼬집)", Max = 4, Lo = 1, Hi = 1, Zone = "1꼬집", Sound = Sfx.Salt, Act = .4f,
                Set = v => S.Salt = v, Text = v => $"{v:0}꼬집", Note = v => v < 1 ? "간을 안 해 고기 맛이 밍밍해요" : "소금이 많아 국물까지 짜져요"
            });
            Add(new Phase
            {
                Key = "pepper", Label = "후추 (번)", Max = 5, Lo = 1, Hi = 2, Zone = "1~2번", Sound = Sfx.Salt, Act = .35f,
                Set = v => S.Pepper = v, Text = v => $"{v:0}번", Note = v => v < 1 ? "후추를 빠뜨렸어요" : "후추가 많아 맵싸해요"
            });
        }

        protected override string Hint => "두드리기 4~6 → 소금 1 → 후추 1~2";
        protected override string GoodNote() => $"등심을 {S.Pound:0}번 두드려 고르게 펴고 소금 · 후추를 뿌렸어요";

        public override void Skip()
        {
            S.Pound = 5;
            S.Salt = S.Pepper = 1;
        }

        public override void Art(PixelCanvas a)
        {
            a.Blit(Board, 18, 78);
            float p = Mathf.Min(8, S.Pound);
            float rx = 30 + p * 1.6f, ry = 19 + p * .7f;
            a.Ellipse(MeatAt.x + 3, MeatAt.y + ry * .6f + 3, rx * .9f, 4, Rgba(60, 30, 10, .25f));
            FrArt.Coated(a, MeatAt.x, MeatAt.y, rx, ry, 0, Katsudon.RawC, 0, 0, 7, -.05f);
            // Thick at first: a darker band along the front shows its height, thinning as it is pounded out.
            float side = Mathf.Max(0, 5 - p * .8f);
            for (int x = Mathf.FloorToInt(MeatAt.x - rx * .85f); x <= MeatAt.x + rx * .85f; x++)
            for (int t = 0; t < side; t++)
            {
                float u = (x + .5f - MeatAt.x) / rx;
                float y = MeatAt.y + ry * Mathf.Pow(Mathf.Max(0, 1 - Mathf.Pow(Mathf.Abs(u), 2.6f)), 1 / 2.6f) + t;
                a.Blend(x, Mathf.RoundToInt(y), t == Mathf.CeilToInt(side) - 1 ? KitchenArt.Out : Shade(Hex("#c87a70"), .8f, x, (int)y));
            }

            // The mallet's ridged dents.
            for (int j = 0; j < Mathf.FloorToInt(p) * 9; j++)
            {
                float dx = (Hash(j, 21) - .5f) * rx * 1.5f, dy = (Hash(21, j) - .5f) * ry * 1.4f;
                a.Blend(Mathf.RoundToInt(MeatAt.x + dx), Mathf.RoundToInt(MeatAt.y + dy), Hex("#c8786c"), .6f);
            }

            for (int j = 0; j < S.Salt * 12; j++)
                a.FillRect(Mathf.Round(MeatAt.x - rx * .8f + Hash(j, 3) * rx * 1.6f), Mathf.Round(MeatAt.y - ry * .7f + Hash(5, j) * ry * 1.4f), 1, 1, Hex("#ffffff"), .9f);
            for (int j = 0; j < S.Pepper * 10; j++)
                a.FillRect(Mathf.Round(MeatAt.x - rx * .8f + Hash(j, 13) * rx * 1.6f), Mathf.Round(MeatAt.y - ry * .7f + Hash(15, j) * ry * 1.4f), 1, 1, Hex("#2e2622"));
            if (!Is("pound"))
                Mallet(a, MalletAt.x, MalletAt.y);
            if (!(Is("salt") && Acting))
                Shaker(a, SaltAt.x, SaltAt.y, true);
            if (!(Is("pepper") && Acting))
                Shaker(a, PepperAt.x, PepperAt.y, false);
        }

        public override void ArtTop(PixelCanvas a)
        {
            if (Is("pound") && !Done)
            {
                int n = Mathf.FloorToInt(S.Pound);
                float x = MeatAt.x - 24 + (n % 4) * 16, y = MeatAt.y - 4 + (n % 2) * 6;
                float lift = Acting ? Mathf.Abs(Mathf.Cos(T * Mathf.PI)) * 16 : 16;
                Mallet(a, x, y - lift);
            }

            if (Is("salt") && Acting)
            {
                ShakerTilted(a, MeatAt.x + 4, 70, true, T);
                Dusting(a, MeatAt.x + 4, 100, 40, 12);
            }

            if (Is("pepper") && Acting)
                ShakerTilted(a, MeatAt.x + 4, 70, false, T);
            if (Done || Acting)
                return;
            if (Is("salt") && S.Salt < 1)
                Arrow(a, SaltAt.x, SaltAt.y - 16);
            else if (Is("pepper") && S.Pepper < 1)
                Arrow(a, PepperAt.x, PepperAt.y - 16);
        }
    }

    // ====================================================================== 4. 튀기고 휴지
    internal sealed class KdFryGame : KdGame
    {
        private static readonly Vector2 TrayAt = new Vector2(268, 150);

        public KdFryGame(KitchenContext k, KdState s) : base(k, s)
        {
            Before(S, 4);
            S.In = S.FryMin = S.Lifted = S.RestMin = 0;
            Add(new Phase
            {
                Key = "in", Label = "살며시 넣기", Max = 3, Lo = 1, Hi = 1, Zone = "1장", Sound = Sfx.Sizzle, Act = .5f,
                Set = v => S.In = v, Text = v => $"{v:0} / 1장", Note = v => v < 1 ? "넣지 않았어요" : "건졌다 다시 넣어 튀김옷이 벗겨졌어요"
            });
            Add(new Phase
            {
                Key = "fry", Label = "튀기기", Kind = PhaseKind.Timed, Max = 9, Lo = 4, Hi = 6, Rate = .6f, Zone = "4~6분", Sound = Sfx.Tick,
                Weight = 2, Shout = "노릇해요!", Set = v => S.FryMin = v,
                Text = v => RmState.Mmss(v) + " · " + (v < 2 ? "하얀 빵가루예요" : v < 4 ? "색이 나기 시작해요" : v <= 6 ? "노릇노릇해요" : "갈색으로 타요"),
                Note = v => v < 4 ? "덜 튀겨 두꺼운 등심 속이 덜 익었어요" : "너무 오래 튀겨 튀김옷이 탔어요"
            });
            Add(new Phase
            {
                Key = "lift", Label = "망에 건지기", Kind = PhaseKind.Anim, Dur = 1.2f, Graded = false,
                Set = v => S.Lifted = v, Text = v => v < 1 ? "건지는 중" : "건졌어요"
            });
            Add(new Phase
            {
                Key = "rest", Label = "망 위에서 쉬기", Kind = PhaseKind.Timed, Max = 4, Lo = 1.75f, Hi = 2.25f, Rate = .3f, Zone = "2분", Sound = Sfx.Tick,
                Shout = "2분!", Set = v => S.RestMin = v,
                Text = v => RmState.Mmss(v) + " · " + (v < 1.75f ? "남은 열로 속이 익는 중" : v <= 2.25f ? "육즙이 자리 잡았어요" : "식어서 눅눅해져요"),
                Note = v => v < 1.75f ? "바로 썰어 육즙이 다 흘러요" : "너무 오래 두어 식고 눅눅해졌어요"
            });
        }

        protected override string Hint => "넣기 1 → 4~6분에 누르기 → 건지기 → 2분에 누르기";
        protected override string GoodNote() => $"{S.B.Temp:0}℃에서 {RmState.Mmss(S.FryMin)} 튀기고 {RmState.Mmss(S.RestMin)} 쉬게 뒀어요";

        public override void Skip()
        {
            S.In = S.Lifted = 1;
            S.FryMin = 5;
            S.RestMin = 2;
        }

        private float ShownTemp => S.B.Temp - 16 * Mathf.Min(1, S.In) + Mathf.Min(16 * Mathf.Min(1, S.In), S.FryMin * 8);

        public override void Art(PixelCanvas a)
        {
            bool lifting = Reached("lift");
            FrArt.Pot(a, PotC.x, PotC.y, FrHeatGame.Rx, FrHeatGame.Ry, FrHeatGame.Depth, ShownTemp, !Reached("rest"), K.Time, (c, ly, lr, lry) =>
            {
                if (lifting || S.In < 1)
                    return;
                c.Ellipse(PotC.x + 2, ly + 2, 28, 9, Rgba(110, 50, 0, .35f));
                Katsudon.Piece(c, PotC.x, ly - 1, 3, S.Brown, 0, .95f);
                EggplantArt.Fizz(c, PotC.x, ly - 1, 30, 12, 1.2f - Mathf.Clamp01(S.FryMin / 6f) * .5f, K.Time, 2);
            });
            KimchiJeonArt.Knob(a, KnobAt.x, KnobAt.y, Reached("rest") ? 0 : 2);
            if (Reached("fry"))
                TacoGame.Clock(a, ClockAt.x, ClockAt.y, Reached("rest") ? S.RestMin : S.FryMin);
            if (!lifting)
            {
                FrArt.Tray(a, TrayAt.x, TrayAt.y, 64, 30, 2, 0);
                if (S.In < 1 && !(Is("in") && Acting))
                    Katsudon.Piece(a, TrayAt.x, TrayAt.y - 2, 3, 0, 0, .9f);
            }
            else
            {
                ToastCookieArt.Rack(a, TrayAt.x, TrayAt.y, 70, 26);
                if (S.Lifted >= 1 || !Is("lift"))
                {
                    Katsudon.Piece(a, TrayAt.x, TrayAt.y - 4, 3, S.Brown, 0, .9f);
                    if (Reached("rest"))
                        JokbalTacoArt.Steam(a, TrayAt.x - 16, TrayAt.y - 26, 32, Mathf.Clamp01(1 - S.RestMin / 4f) + .2f, K.Time);
                }
            }
        }

        public override void ArtTop(PixelCanvas a)
        {
            if (Is("in") && Acting)
            {
                float t = T, x = Mathf.Lerp(TrayAt.x, PotC.x, t), y = Mathf.Lerp(TrayAt.y - 2, PotC.y - 2, t) - Mathf.Sin(t * Mathf.PI) * 24;
                Katsudon.Piece(a, x, y, 3, 0, 0, .92f);
                RamenArt.Chopsticks(a, x + 32, y - 30, x + 8, y - 2);
            }

            if (Is("lift") && !Done)
            {
                float t = Mathf.Clamp01(V("lift"));
                float x = Mathf.Lerp(PotC.x, TrayAt.x, t), y = Mathf.Lerp(PotC.y - 2, TrayAt.y - 4, t) - Mathf.Sin(t * Mathf.PI) * 26;
                Katsudon.Piece(a, x, y, 3, S.Brown, 0, .92f);
                for (int d = 0; d < 4; d++)
                    a.FillRect(Mathf.Round(x - 12 + d * 8), Mathf.Round(y + 12 + Mathf.Repeat(K.Time * 30 + d * 5, 10)), 1, 2, FrArt.OilC);
            }

            if (Done || Acting)
                return;
            if (Is("in") && S.In < 1)
                Arrow(a, TrayAt.x, TrayAt.y - 22);
        }
    }

    // ====================================================================== 5. 국물과 양파
    internal sealed class KdSauceGame : KdGame
    {
        private static readonly Vector2 BoardAt = new Vector2(222, 70), OnionAt = new Vector2(250, 100), SlicesAt = new Vector2(286, 98),
            JugAt = new Vector2(176, 152), SoyAt = new Vector2(214, 152), MirinAt = new Vector2(238, 152), SugarAt = new Vector2(276, 158);

        public KdSauceGame(KitchenContext k, KdState s) : base(k, s)
        {
            Before(S, 5);
            S.Slice = S.Dashi = S.Soy = S.Mirin = S.Sugar = S.OnionIn = S.SimmerMin = 0;
            Add(new Phase
            {
                Key = "slice", Label = "양파 1/4개 썰기", Max = 9, Lo = 4, Hi = 6, Zone = "4~6번", Sound = Sfx.Tap, Act = .3f,
                Set = v => S.Slice = v, Text = v => $"{v:0}번 · " + (v < 4 ? "너무 두꺼워요" : v <= 6 ? "5mm 채가 됐어요" : "너무 얇아 흐물흐물해요"),
                Note = v => v < 4 ? "두껍게 썰어 3분에 다 익지 않아요" : "너무 얇게 썰어 국물에 다 풀어졌어요"
            });
            Add(new Phase
            {
                Key = "dashi", Label = "다시 붓기 (50ml 컵)", Max = 4, Lo = 2, Hi = 2, Zone = "100ml = 2컵", Sound = Sfx.Pour, Act = .6f,
                Set = v => S.Dashi = v, Text = v => $"{v * 50:0}ml", Note = v => v < 2 ? "국물이 적어 졸아붙어요" : "국물이 많아 싱겁고 밥이 질척해요"
            });
            One("soy", "간장 1큰술", v => S.Soy = v, Sfx.Pour, "간장을 넣지 않아 색도 맛도 없어요", "간장이 많아 짜요");
            One("mirin", "미림 1큰술", v => S.Mirin = v, Sfx.Pour, "미림을 빠뜨려 단맛과 윤기가 없어요", "미림이 많아 달아요");
            One("sugar", "설탕 1작은술", v => S.Sugar = v, Sfx.Salt, "설탕을 빠뜨려 맛이 날카로워요", "설탕이 많아 너무 달아요");
            One("onion", "양파 넣기", v => S.OnionIn = v, Sfx.Plop, "양파를 넣지 않았어요", "양파를 두 번 넣었어요");
            Add(new Phase
            {
                Key = "simmer", Label = "끓이기", Kind = PhaseKind.Timed, Max = 5, Lo = 2.75f, Hi = 3.25f, Rate = .3f, Zone = "3분", Sound = Sfx.Tick,
                Weight = 2, Shout = "3분!", Set = v => S.SimmerMin = v,
                Text = v => RmState.Mmss(v) + " · " + (v < 1.5f ? "양파가 아직 하얘요" : v < 2.75f ? "양파가 투명해져요" : v <= 3.25f ? "양파가 숨이 죽고 달큰해요" : "국물이 졸아 짜져요"),
                Note = v => v < 2.75f ? "덜 끓여 양파가 아삭하고 맛이 덜 배요" : "너무 끓여 국물이 졸고 짜졌어요"
            });
        }

        private void One(string key, string label, Action<float> set, Sfx sound, string under, string over) =>
            Add(new Phase
            {
                Key = key, Label = label, Max = 3, Lo = 1, Hi = 1, Zone = "1번", Sound = sound, Act = .55f,
                Set = set, Text = v => v >= 1 ? "넣었어요" : "아직", Note = v => v < 1 ? under : over
            });

        protected override string Hint => "양파 4~6 → 다시 2 → 간장 1 → 미림 1 → 설탕 1 → 양파 넣기 → 3분";
        protected override string GoodNote() => $"다시 100ml에 간장 · 미림 · 설탕, 양파를 넣어 {RmState.Mmss(S.SimmerMin)} 끓였어요";

        public override void Skip()
        {
            S.Slice = 5;
            S.Dashi = 2;
            S.Soy = S.Mirin = S.Sugar = S.OnionIn = 1;
            S.SimmerMin = 3;
        }

        public override void Art(PixelCanvas a)
        {
            bool fire = Reached("dashi");
            Pan(a, PanC.x, PanC.y, fire);
            InPan(a, S, PanC.x, PanC.y, PanRx, PanRy, K.Time, false, Reached("simmer") ? .5f + Mathf.Clamp01(S.SimmerMin) * .5f : S.Dashi > 0 && fire ? .25f : 0);
            if (Reached("simmer"))
            {
                JokbalTacoArt.Steam(a, PanC.x - 24, PanC.y - 30, 48, .4f + Mathf.Clamp01(S.SimmerMin / 3f) * .4f, K.Time);
                TacoGame.Clock(a, ClockAt.x, ClockAt.y, S.SimmerMin);
            }

            KimchiJeonArt.Knob(a, KnobAt.x, KnobAt.y, fire ? 2 : 0);
            a.Blit(SmallBoard, BoardAt.x, BoardAt.y);
            float left = 1 - Mathf.Min(6, S.Slice) / 6f;
            if (left > .02f)
                JwArt.OnionHalf(a, OnionAt.x, OnionAt.y, left);
            if (S.OnionIn <= 0 && !(Is("onion") && Acting))
                for (int i = 0; i < Mathf.Min(14, S.Slice * 2.4f); i++)
                    CdArt.OnionStrip(a, SlicesAt.x - 8 + Hash(i, 7) * 16, SlicesAt.y - 4 + Hash(7, i) * 10, 0, i + 3);
            if (!(Is("dashi") && Acting))
                a.Blit(PuddingArt.Jug(S.Dashi >= 2 ? 0 : .8f, Katsudon.DashiC), JugAt.x - 13, JugAt.y - 30);
            if (!(Is("soy") && Acting))
                a.Blit(YukjeonArt.Bottle(6), SoyAt.x - 6, SoyAt.y - 20);
            if (!(Is("mirin") && Acting))
                a.Blit(YukjeonArt.Bottle(4), MirinAt.x - 6, MirinAt.y - 20);
            SpamMayoArt.Bowl(a, SugarAt.x, SugarAt.y, 13, 5, 7);
            BnArt.Heap(a, SugarAt.x, SugarAt.y - 1, S.Sugar >= 1 ? 5 : 8, S.Sugar >= 1 ? 2 : 3.5f, Hex("#f8f6f0"), Hex("#c8c4bc"), 1, 2);
        }

        public override void ArtTop(PixelCanvas a)
        {
            Vector2 into = new Vector2(PanC.x + 6, PanC.y - 2);
            if (Is("slice") && !Done)
            {
                float lift = Acting ? Mathf.Sin(T * Mathf.PI) * 9 : 10;
                float x = OnionAt.x + 14 - 28 * (1 - Mathf.Min(6, S.Slice) / 6f);
                Knife(a, x + 3, OnionAt.y - 6 - lift);
            }

            if (Is("dashi") && Acting)
            {
                float r = -1.6f * Mathf.Sin(Mathf.Min(1, T * 1.5f) * Mathf.PI * .5f);
                a.BlitRotated(PuddingArt.Jug(.8f - .4f * T, Katsudon.DashiC), into.x + 30, into.y - 34, r, -13, -17);
                if (T > .3f)
                    for (float y = into.y - 24; y < into.y; y++)
                        a.FillRect(Mathf.Round(into.x + 14 + (y - into.y) * .1f), y, 2, 1, Katsudon.DashiC);
            }

            if ((Is("soy") || Is("mirin")) && Acting)
            {
                bool soy = Is("soy");
                float r = -2f * Mathf.Sin(Mathf.Min(1, T * 1.4f) * Mathf.PI * .5f);
                a.BlitRotated(YukjeonArt.Bottle(soy ? 6 : 4), into.x + 14, into.y - 30, r, -6, -17);
                if (T > .35f)
                    for (float y = into.y - 22; y < into.y; y++)
                        a.FillRect(Mathf.Round(into.x + 1), y, 1, 1, soy ? FrArt.SoyC : Hex("#e8b848"));
            }

            if (Is("sugar") && Acting)
            {
                float t = T, k = Mathf.Min(1, t * 1.6f);
                float x = Mathf.Lerp(SugarAt.x, into.x, k), y = Mathf.Lerp(SugarAt.y - 4, into.y - 10, k) - Mathf.Sin(k * Mathf.PI) * 20;
                DongpoArt.Spoon(a, x, y, Hex("#f8f6f0"), t > .65f ? 1 : 0, true);
                if (t > .65f)
                    for (int i = 0; i < 6; i++)
                        a.FillRect(Mathf.Round(x - 4 + Hash(i, 2) * 8), Mathf.Round(y + 4 + Mathf.Repeat(K.Time * 40 + i * 3, 10)), 1, 1, Hex("#ffffff"));
            }

            if (Is("onion") && Acting)
            {
                float t = T, x = Mathf.Lerp(SlicesAt.x, into.x, t), y = Mathf.Lerp(SlicesAt.y, into.y, t) - Mathf.Sin(t * Mathf.PI) * 24;
                for (int i = 0; i < 10; i++)
                    CdArt.OnionStrip(a, x - 7 + Hash(i, 7) * 14, y - 3 + Hash(7, i) * 7, 0, i + 3);
                a.Blit(HandDown, Mathf.Round(x - 8), Mathf.Round(y - 26));
            }

            if (Done || Acting)
                return;
            if (Is("dashi") && S.Dashi < 2)
                Arrow(a, JugAt.x, JugAt.y - 36);
            else if (Is("soy") && S.Soy < 1)
                Arrow(a, SoyAt.x, SoyAt.y - 26);
            else if (Is("mirin") && S.Mirin < 1)
                Arrow(a, MirinAt.x, MirinAt.y - 26);
            else if (Is("sugar") && S.Sugar < 1)
                Arrow(a, SugarAt.x, SugarAt.y - 14);
            else if (Is("onion") && S.OnionIn < 1)
                Arrow(a, SlicesAt.x, SlicesAt.y - 14);
        }
    }

    // ====================================================================== 6. 돈가스와 달걀
    internal sealed class KdEggGame : KdGame
    {
        private static readonly Vector2 BoardAt = new Vector2(222, 70), KatsuAt = new Vector2(266, 94), EggAt = new Vector2(268, 152), LidAt = new Vector2(196, 156);

        public KdEggGame(KitchenContext k, KdState s) : base(k, s)
        {
            Before(S, 6);
            S.Cut = S.Placed = S.Beat = S.Pour = S.Lid = S.EggMin = 0;
            Add(new Phase
            {
                Key = "cut", Label = "돈가스 썰기", Max = 9, Lo = 5, Hi = 6, Zone = "5~6번", Sound = Sfx.Tap, Act = .3f,
                Set = v => S.Cut = v, Text = v => $"{v:0}번 · {v + 1:0}조각" + (v > 6 ? " · 튀김옷이 부서져요" : ""),
                Note = v => v < 5 ? "덩어리가 커서 한입에 먹기 힘들어요" : "너무 잘게 썰어 튀김옷이 다 떨어졌어요"
            });
            Add(new Phase
            {
                Key = "place", Label = "국물에 얹기", Max = 3, Lo = 1, Hi = 1, Zone = "1번", Sound = Sfx.Sizzle, Act = .6f,
                Set = v => S.Placed = v, Text = v => v >= 1 ? "얹었어요" : "아직", Note = v => v < 1 ? "돈가스를 얹지 않았어요" : "다시 들었다 놓아 튀김옷이 벗겨졌어요"
            });
            Add(new Phase
            {
                Key = "beat", Label = "달걀 가볍게 풀기", Max = 8, Lo = 3, Hi = 5, Zone = "3~5번", Sound = Sfx.Stir, Act = .3f,
                Set = v => S.Beat = v, Text = v => $"{v:0}번 · " + (v < 3 ? "노른자가 덩어리져요" : v <= 5 ? "흰자 결이 살짝 남았어요" : "너무 곱게 풀렸어요"),
                Note = v => v < 3 ? "덜 풀어 흰자와 노른자가 따로 익어요" : "너무 풀어 몽글한 결이 없어요"
            });
            Add(new Phase
            {
                Key = "pour", Label = "둘러 붓기", Max = 3, Lo = 1, Hi = 1, Zone = "1번", Sound = Sfx.Pour, Act = .9f,
                Set = v => S.Pour = v, Text = v => v >= 1 ? "둘러 부었어요" : "아직", Note = v => v < 1 ? "달걀을 붓지 않았어요" : "두 번에 나눠 부어 고르게 안 익어요"
            });
            Add(new Phase
            {
                Key = "lid", Label = "뚜껑 덮기", Max = 3, Lo = 1, Hi = 1, Zone = "1번", Sound = Sfx.Tap, Act = .45f,
                Set = v => S.Lid = v, Text = v => v >= 1 ? "덮었어요" : "아직", Note = v => v < 1 ? "뚜껑을 안 덮어 윗면이 덜 익어요" : "뚜껑을 여닫아 김이 빠졌어요"
            });
            Add(new Phase
            {
                Key = "egg", Label = "달걀 익히기", Kind = PhaseKind.Timed, Max = 3, Lo = 1, Hi = 1.5f, Rate = .25f, Zone = "1분~1분 30초", Sound = Sfx.Tick,
                Weight = 2, Shout = "몽글해요!", Set = v => S.EggMin = v,
                Text = v => RmState.Mmss(v) + " · " + (v < 1 ? "아직 흘러요" : v <= 1.5f ? "반숙으로 몽글몽글해요" : "단단하게 익었어요"),
                Note = v => v < 1 ? "달걀이 덜 익어 흘러내려요" : "너무 익혀 달걀이 퍽퍽해요"
            });
        }

        protected override string Hint => "썰기 5~6 → 얹기 1 → 풀기 3~5 → 붓기 1 → 뚜껑 1 → 1~1분 30초";
        protected override string GoodNote() => $"돈가스를 {S.Cut + 1:0}조각으로 얹고 달걀을 둘러 {RmState.Mmss(S.EggMin)} 익혔어요";

        public override void Skip()
        {
            S.Cut = 5;
            S.Placed = S.Pour = S.Lid = 1;
            S.Beat = 4;
            S.EggMin = 1.25f;
        }

        public override void Art(PixelCanvas a)
        {
            bool fire = !Past("egg");
            Pan(a, PanC.x, PanC.y, fire);
            bool katsuIn = S.Placed >= 1;
            InPan(a, S, PanC.x, PanC.y, PanRx, PanRy, K.Time, katsuIn, fire ? .35f : 0);
            if (Reached("egg"))
                TacoGame.Clock(a, ClockAt.x, ClockAt.y, S.EggMin);
            KimchiJeonArt.Knob(a, KnobAt.x, KnobAt.y, fire ? 2 : 0);
            a.Blit(SmallBoard, BoardAt.x, BoardAt.y);
            if (!katsuIn && !(Is("place") && Acting))
                Sliced(a, S, KatsuAt.x, KatsuAt.y, 25, 14, Mathf.RoundToInt(Mathf.Min(8, S.Cut)), 0);
            // The beaten egg in a small steel bowl: yolk and white apart at first, swirled together as it is beaten.
            if (!(Is("pour") && Acting))
                SteelBowl(a, EggAt.x, EggAt.y, 22, 8, 10, c => EggInBowl(c, EggAt.x, EggAt.y + 1, S.Pour >= 1 ? 0 : 1));
            if (S.Lid < 1 && !(Is("lid") && Acting))
                Lid(a, LidAt.x, LidAt.y, 22, 8, 0, K.Time);
        }

        private void EggInBowl(PixelCanvas c, float cx, float cy, float amount)
        {
            if (amount <= 0)
                return;
            float mix = Mathf.Clamp01(S.Beat / 5f);
            for (int y = Mathf.FloorToInt(cy - 5); y <= cy + 5; y++)
            for (int x = Mathf.FloorToInt(cx - 15); x <= cx + 15; x++)
            {
                float u = (x + .5f - cx) / 15, v = (y + .5f - cy) / 5;
                if (u * u + v * v > 1)
                    continue;
                bool yolk = Sq((x + .5f - cx) / 6) + Sq((y + .5f - cy) / 3.4f) < 1;
                Color32 col = yolk ? Katsudon.YolkC : Katsudon.WhiteC;
                if (mix > 0)
                {
                    float swirl = Vn(x / 2.4f + Mathf.Atan2(v, u) * 2, y / 1.6f);
                    col = swirl < mix * .85f ? Mix(Katsudon.YolkC, Hex("#f8d060"), .3f) : col;
                }

                c.Blend(x, y, Shade(col, .86f + (u < -.3f && v < -.2f ? .1f : 0), x, y), yolk || mix > 0 ? 1 : .7f);
            }
        }

        public override void ArtTop(PixelCanvas a)
        {
            if (Is("cut") && !Done)
            {
                int n = Mathf.Min(7, Mathf.FloorToInt(S.Cut));
                float u = -1 + 2f * (n + 1) / 7;
                float lift = Acting ? Mathf.Sin(T * Mathf.PI) * 9 : 10;
                Knife(a, KatsuAt.x + u * 25 + 4, KatsuAt.y - 6 - lift);
            }

            if (Is("place") && Acting)
            {
                float t = T, x = Mathf.Lerp(KatsuAt.x, PanC.x, t), y = Mathf.Lerp(KatsuAt.y, PanC.y, t) - Mathf.Sin(t * Mathf.PI) * 22;
                Sliced(a, S, x, y, 25, 14, Mathf.RoundToInt(Mathf.Min(8, S.Cut)), 0);
                for (int i = 0; i < 2; i++)
                    a.Blit(HandDown, Mathf.Round(x - 26 + i * 36), Mathf.Round(y - 22));
            }

            if (Is("beat") && !Done)
            {
                float sw = Acting ? Mathf.Sin(T * Mathf.PI * 2) * 7 : 0;
                RamenArt.Chopsticks(a, EggAt.x + 22 + sw, EggAt.y - 34, EggAt.x + sw * .6f, EggAt.y);
            }

            if (Is("pour") && Acting)
            {
                // The bowl tipped over the pan, travelling round it so the egg goes on in a ring.
                float ang = T * Mathf.PI * 1.6f - Mathf.PI * .2f;
                float x = PanC.x + Mathf.Cos(ang) * 30, y = PanC.y - 20 + Mathf.Sin(ang) * 8;
                SteelBowl(a, x + 6, y - 6, 18, 6, 8, c => EggInBowl(c, x + 6, y - 5, 1 - T));
                for (float yy = y + 2; yy < PanC.y + Mathf.Sin(ang) * 10; yy++)
                    a.FillRect(Mathf.Round(x - 8), yy, 2, 1, Katsudon.YolkC);
            }

            if (S.Lid >= 1 || Is("lid") && Acting)
            {
                float t = Is("lid") && Acting ? T : 1;
                float x = Mathf.Lerp(LidAt.x, PanC.x, t), y = Mathf.Lerp(LidAt.y, PanC.y, t) - Mathf.Sin(t * Mathf.PI) * 26;
                float rx = Mathf.Lerp(22, PanRx - 2, t), ry = Mathf.Lerp(8, PanRy - 1, t);
                Lid(a, x, y, rx, ry, Reached("egg") ? Mathf.Clamp01(S.EggMin / 1.2f) : 0, K.Time);
                if (Reached("egg"))
                    JokbalTacoArt.Steam(a, PanC.x - 18, PanC.y - 40, 36, .3f + Mathf.Clamp01(S.EggMin) * .3f, K.Time);
            }

            if (Done || Acting)
                return;
            if (Is("place") && S.Placed < 1)
                Arrow(a, KatsuAt.x, KatsuAt.y - 22);
            else if (Is("pour") && S.Pour < 1)
                Arrow(a, EggAt.x, EggAt.y - 18);
            else if (Is("lid") && S.Lid < 1)
                Arrow(a, LidAt.x, LidAt.y - 22);
        }
    }

    // ====================================================================== 7. 밥 위에
    internal sealed class KdServeGame : KdGame
    {
        private static readonly Vector2 BowlAt = new Vector2(76, 116), PanAt = new Vector2(196, 100), RiceAt = new Vector2(270, 156);
        private const float BRx = 46, BRy = 16, BDepth = 28;

        public KdServeGame(KitchenContext k, KdState s) : base(k, s)
        {
            Before(S, 7);
            S.Rice = S.Slid = 0;
            Add(new Phase
            {
                Key = "rice", Label = "밥 200g 담기", Max = 3, Lo = 1, Hi = 1, Zone = "1공기 남짓", Sound = Sfx.Plop, Act = .6f,
                Set = v => S.Rice = v, Text = v => v >= 1 ? "담았어요" : "아직", Note = v => v < 1 ? "밥을 담지 않았어요" : "밥을 너무 많이 담아 국물이 넘쳐요"
            });
            Add(new Phase
            {
                Key = "slide", Label = "국물째 미끄러뜨리기", Max = 3, Lo = 1, Hi = 1, Zone = "1번에", Sound = Sfx.Pour, Act = 1.1f,
                Set = v => S.Slid = v, Text = v => v >= 1 ? "얹었어요" : "아직", Note = v => v < 1 ? "팬에 그대로 남았어요" : "두 번에 나눠 옮겨 달걀이 찢어졌어요"
            });
        }

        protected override string Hint => "밥 1 → 미끄러뜨리기 1";
        protected override string GoodNote() => "밥 위에 돈가스와 달걀을 국물째 미끄러지듯 얹었어요";

        public override void Skip() => S.Rice = S.Slid = 1;

        public override void Art(PixelCanvas a)
        {
            Bowl(a, S, BowlAt.x, BowlAt.y, BRx, BRy, BDepth, K.Time);
            bool sliding = Is("slide") && Acting;
            if (!sliding)
            {
                EggplantArt.Pan(a, PanAt.x, PanAt.y, PanRx * .9f, PanRy * .9f);
                if (S.Slid < 1)
                    InPan(a, S, PanAt.x, PanAt.y, PanRx * .9f, PanRy * .9f, K.Time, true, 0);
            }

            SpamMayoArt.Bowl(a, RiceAt.x, RiceAt.y, 22, 8, 12);
            if (S.Rice < 1 && !(Is("rice") && Acting))
                SpamMayoArt.Rice(a, RiceAt.x, RiceAt.y, 22, 8, 1);
        }

        public override void ArtTop(PixelCanvas a)
        {
            if (Is("rice") && Acting)
            {
                float t = T, x = Mathf.Lerp(RiceAt.x, BowlAt.x, t), y = Mathf.Lerp(RiceAt.y - 4, BowlAt.y, t) - Mathf.Sin(t * Mathf.PI) * 30;
                for (int yy = -5; yy <= 5; yy++)
                for (int xx = -10; xx <= 10; xx++)
                    if (Sq(xx / 10f) + Sq(yy / 5f) < 1)
                        a.Blend(Mathf.RoundToInt(x + xx), Mathf.RoundToInt(y + yy), Sh(FriedRiceArt.Rice, .9f - (Hash(xx + 20 >> 1, yy + 9) < .25f ? .16f : 0) - yy * .02f, xx, yy));
            }

            if (Is("slide") && Acting)
            {
                // The pan lifted over the bowl and tipped, the topping sliding off in one piece.
                float t = T, k = Mathf.Min(1, t * 2);
                float px = Mathf.Lerp(PanAt.x, BowlAt.x + 58, k), py = Mathf.Lerp(PanAt.y, BowlAt.y - 26, k);
                EggplantArt.Pan(a, px, py, PanRx * .9f, PanRy * .9f);
                float s = Mathf.Clamp01((t - .45f) / .55f);
                if (s < 1)
                    InPan(a, S, Mathf.Lerp(px, BowlAt.x, s), Mathf.Lerp(py, BowlAt.y, s), PanRx * .9f, PanRy * .9f, K.Time, true, 0);
                if (s > 0)
                    for (int d = 0; d < 3; d++)
                        a.FillRect(Mathf.Round(px - 40 + d * 6), Mathf.Round(py + 6 + Mathf.Repeat(K.Time * 30 + d * 4, 12)), 1, 2, Katsudon.Broth(S));
            }

            if (Done || Acting)
                return;
            if (Is("rice") && S.Rice < 1)
                Arrow(a, RiceAt.x, RiceAt.y - 18);
            else if (Is("slide") && S.Slid < 1)
                Arrow(a, PanAt.x, PanAt.y - 30);
        }
    }
}
