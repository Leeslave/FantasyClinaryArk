using UnityEngine;
using static FantasyClinaryArk.Px;

namespace FantasyClinaryArk
{
    /// <summary>
    /// One A12 미역국 (하츠 레시피). The source gives 건미역 10g, 소고기 국거리 120g, 참기름 1큰술, 국간장 1.5큰술, 다진마늘
    /// 0.5큰술, 물 1L, 소금, and the order: soak the wakame 10 minutes in cold water, wash and squeeze it, beef in sesame oil,
    /// wakame in once the outside of the beef is done and fried 2~3 minutes, 국간장 and fried once more, 1L of water on high
    /// heat, 중약불 and garlic once it boils for 20 minutes or more, salt to taste; the longer it simmers the better.
    /// Decided here: 불리기 9~12분, 씻기 3~4번, 짜기 2~3번, 겉면 익히기 1분 30초~2분 30초, 국간장 1.5큰술 = 반 큰술 3번,
    /// '한 번 더 볶기' = 3~5번 뒤적이기, 물 1L ± 30ml, 끓인 시간 20~40분, 소금은 맛을 보고 꼬집씩.
    /// </summary>
    internal sealed class MyState
    {
        public float Soak = 1, SoakMin = 10, Washes = 3, Squeezes = 2, Oil = 1, Beef = 1, Sear = 2, Wakame = 1, FryMin = 2.5f, Ganjang = 3, Toss = 4;
        public float Water = 1000, Fire = 4, Heat = 1.1f, Low = 2, Garlic = 1, Simmer = 25, Tasted = 1, Salt = 2;
        public System.Action Changed;

        /// <summary>How far the wakame has opened out (0 dry → 1 fully soaked).</summary>
        public float Open => Soak > 0 ? Mathf.Clamp01(SoakMin / 10f) : 0;
        /// <summary>How long it has been cooked in the pot (0 fresh green → 1 deep green, soft).</summary>
        public float WakameCook => Wakame > 0 ? Mathf.Clamp01(FryMin / 3f * .4f + Simmer / 30f * .6f) : 0;

        public float BaseSalt => Ganjang * .24f * 1000 / Mathf.Max(400, Water);
        public float Saltiness => BaseSalt + Salt * .07f;

        public static string TasteOf(float s) => s < .6f ? "밍밍해요" : s < .86f ? "조금 싱거워요" : s <= .98f ? "시원하고 딱 좋아요" : s < 1.12f ? "조금 짜요" : "짜요";

        public void Reset()
        {
            Soak = SoakMin = Washes = Squeezes = Oil = Beef = Sear = Wakame = FryMin = Ganjang = Toss = 0;
            Water = Fire = Heat = Low = Garlic = Simmer = Tasted = Salt = 0;
            Changed?.Invoke();
        }

        /// <summary>The result card's one line: the few amounts that make this dish. It has to fit the card (the sim measures it).</summary>
        public string Summary() =>
            $"미역 볶기 {RmState.Mmss(FryMin)} · {Simmer:0}분 끓임 · {TasteOf(Saltiness)}";
    }

    internal static class Miyeokguk
    {
        public static PotatoKitchen.CustomCourse Course(Recipe recipe)
        {
            var s = new MyState();
            var course = new PotatoKitchen.CustomCourse
            {
                Dish = "미역국",
                Stage = recipe.Id,
                FinishLabel = "완성된 미역국 보기",
                GoodLine = "참기름에 볶은 소고기와 미역이 푹 우러나 국물이 뽀얗고 깊어. 생일 아니어도 한 그릇 더!",
                BadLine = "음… 국물이 맹맹하거나 미역이 질겨. 볶고, 푹 끓이고, 마지막에 간!",
            };
            s.Changed = () => course.Measure = s.Summary();
            course.Reset = s.Reset;
            course.DrawResult = (art, k) =>
            {
                MyGame.Served(art, s, 96, 88, k.Time);
                k.Parts.Draw(art);
            };
            course.Steps = new[]
            {
                new PotatoKitchen.StepDef
                {
                    Name = "미역 찬물에 10분 불려 씻고 짜기", Time = 55, Demo = PotatoKitchen.Demo.Tap,
                    Make = k => new MySoakGame(k, s),
                    Desc = "건미역 10g에 찬물을 부어 10분(9~12분) 불리고 눌러요. 바락바락 3~4번 주물러 씻고, 2~3번 꽉 짜 물기를 빼요. 씻고 짜는 횟수는 원문에 없어 정했어요.",
                    Hint = "찬물 1 → 10분에 누르기 → 씻기 3~4 → 짜기 2~3", Clue = "원문 1 · 미역을 찬물에 10분 불려 씻고 짠다"
                },
                new PotatoKitchen.StepDef
                {
                    Name = "참기름에 소고기 볶기", Time = 45, Stove = true, Demo = PotatoKitchen.Demo.Tap,
                    Make = k => new MyBeefGame(k, s),
                    Desc = "냄비에 참기름 1큰술을 두르고 소고기 120g을 넣어 볶아요. 겉면이 회갈색으로 익으면(1분 30초~2분 30초) 눌러요.",
                    Hint = "참기름 1 → 소고기 1 → 겉면이 익으면 누르기", Clue = "원문 2 · 참기름에 소고기를 볶는다"
                },
                new PotatoKitchen.StepDef
                {
                    Name = "미역 넣고 2~3분 볶기", Time = 40, Stove = true, Demo = PotatoKitchen.Demo.Tap,
                    Make = k => new MyFryGame(k, s),
                    Desc = "짠 미역을 넣고 2~3분 볶아 눌러요. 미역이 진한 초록으로 바뀌고 참기름 향이 배어요.",
                    Hint = "미역 1 → 2~3분에 누르기", Clue = "원문 3 · 겉면이 익으면 미역을 넣고 2~3분 볶는다"
                },
                new PotatoKitchen.StepDef
                {
                    Name = "국간장 넣고 한 번 더 볶기", Time = 40, Stove = true, Demo = PotatoKitchen.Demo.Tap,
                    Make = k => new MySauceGame(k, s),
                    Desc = "국간장 1.5큰술(반 큰술씩 3번)을 두르고 3~5번 뒤적여 한 번 더 볶아요. 뒤적이는 횟수는 원문에 없어 정했어요.",
                    Hint = "국간장 3 → 3~5번 볶기", Clue = "원문 4 · 국간장을 넣고 한 번 더 볶는다"
                },
                new PotatoKitchen.StepDef
                {
                    Name = "물 1L 붓고 센불", Time = 40, Stove = true, Demo = PotatoKitchen.Demo.Hold,
                    Make = k => new MyWaterGame(k, s),
                    Desc = "누르고 있는 동안 물을 부어요. 1L(970~1030ml)에서 떼면 센불이 켜져요.",
                    Hint = "누르고 붓기 → 1L에서 떼기", Clue = "원문 5 · 물 1L를 붓고 센불"
                },
                new PotatoKitchen.StepDef
                {
                    Name = "끓으면 중약불 · 마늘, 20분 이상", Time = 55, Stove = true, Demo = PotatoKitchen.Demo.Tap,
                    Make = k => new MySimmerGame(k, s),
                    Desc = "보글보글 끓기 시작하면 눌러요. 불을 두 칸 줄여 중약불로 하고 다진마늘 0.5큰술을 넣어요. 20분 이상 푹 끓여 눌러요. 오래 끓일수록 좋다고 했지만 국물이 너무 졸지 않게 40분 안에 끄기로 정했어요.",
                    Hint = "끓으면 누르기 → 불 2칸 줄이기 → 마늘 1 → 20~40분에 누르기", Clue = "원문 6 · 8 · 끓으면 중약불 + 마늘, 20분 이상 · 오래 끓일수록 좋다"
                },
                new PotatoKitchen.StepDef
                {
                    Name = "간 보고 소금으로 맞추기", Time = 40, Stove = true, Demo = PotatoKitchen.Demo.Tap,
                    Make = k => new MySaltGame(k, s),
                    Desc = "국물을 한 숟가락 떠 맛을 보고, 싱거운 만큼 소금을 한 꼬집씩 넣어 맞춰요.",
                    Hint = "맛보기 1 → 소금 꼬집씩", Clue = "원문 7 · 소금으로 간을 맞춘다"
                }
            };
            course.Measure = s.Summary();
            return course;
        }
    }

    // ====================================================================== art
    /// <summary>
    /// A12 미역국: tiny black-green curls of dried wakame opening into translucent green fronds in cold water, a squeezed
    /// dark clump, beef bits going from red to grey-brown in sesame oil, the fronds turning deep green, a clear amber
    /// broth with gold beads of oil, served in a brass bowl.
    /// </summary>
    internal static class MyArt
    {
        private static readonly Color32 Out = KitchenArt.Out;
        public static readonly Color32 DryC = Hex("#1e2618"), SoakC = Hex("#4a8a34"), CookC = Hex("#2c5222"), BrothC = Hex("#c8a468"),
            WaterC = Hex("#cfe0e4"), OilC = Hex("#d8a434");

        private static Color32 Shade(Color32 c, float l, int x, int y) => DongpoArt.Shade(c, l, x, y);
        private static float C01(float v) => Mathf.Clamp01(v);

        public static Color32 WakameColor(float open, float cook) =>
            open <= 0 ? DryC : Mix(Mix(DryC, SoakC, C01(open)), CookC, C01(cook));

        /// <summary>The broth: plain water, clouding pale amber from the beef, darker with 국간장, deeper the longer it simmers.</summary>
        public static Color32 BrothColor(MyState s)
        {
            Color32 c = Mix(WaterC, BrothC, .35f * C01(s.Beef) + .4f * C01(s.Ganjang / 3) * Mathf.Lerp(.5f, 1, C01(1000 / Mathf.Max(400, s.Water) - .5f)));
            return Mix(c, Hex("#a8783a"), C01(s.Simmer / 35f) * .3f);
        }

        /// <summary>
        /// One wakame frond: a ribbon along <paramref name="ang"/> (flattened for the view) with frilled edges, a pale
        /// midrib and darker rims; dry ones are just tiny dark curls.
        /// </summary>
        public static void Frond(PixelCanvas a, float x, float y, float len, float ang, float w, Color32 col, float alpha, int seed)
        {
            float ca = Mathf.Cos(ang), sa = Mathf.Sin(ang);
            for (float t = 0; t < len; t += .5f)
            {
                float taper = Mathf.Min(1, Mathf.Min(t + 1, len - t + 1) / 2.5f);
                float half = w * (.6f + .4f * Mathf.Sin(t * 1.4f + seed)) * taper;
                float bend = Mathf.Sin(t * .35f + seed) * 1.5f;
                for (float s = -half; s <= half; s += .5f)
                {
                    int px = Mathf.RoundToInt(x + ca * t - sa * (s + bend)), py = Mathf.RoundToInt(y + (sa * t + ca * (s + bend)) * .6f);
                    float edge = half - Mathf.Abs(s);
                    float light = edge < .7f ? .42f : Mathf.Abs(s) < .5f ? .82f : .62f + (Vn(px / 2f + seed, py / 2f) - .5f) * .18f;
                    a.Blend(px, py, Shade(col, light, px, py), alpha);
                }
            }
        }

        /// <summary>A loose pile of wakame in the bowl or pot: <paramref name="open"/> 0 dry flakes, 1 full fronds.</summary>
        public static void Pile(PixelCanvas a, float cx, float cy, float rx, float ry, float open, float cook, int n, int seed, float alpha = 1)
        {
            Color32 col = WakameColor(open, cook);
            float o = C01(open);
            for (int i = 0; i < n; i++)
            {
                float ang = Hash(i, 21 + seed) * Mathf.PI * 2, d = Mathf.Sqrt(Hash(23 + seed, i));
                float x = cx + Mathf.Cos(ang) * d * rx * (.35f + .65f * o), y = cy + Mathf.Sin(ang) * d * ry * (.35f + .65f * o);
                if (!ScenarioThirdArt.Wakame(a, x, y, 3 + o * 10, Hash(i, 25 + seed) * Mathf.PI * 2, .9f + o * 2.4f, open, cook, alpha * (o > 0 && cook <= 0 ? .9f : 1)))
                    Frond(a, x, y, 3 + o * 10, Hash(i, 25 + seed) * Mathf.PI * 2, .9f + o * 2.4f, col, alpha * (o > 0 && cook <= 0 ? .9f : 1), i + seed);
            }
        }

        /// <summary>A handful of wakame squeezed into a dark, wet clump; <paramref name="squeeze"/> makes it tighter.</summary>
        public static void Clump(PixelCanvas a, float cx, float cy, float r, Color32 col)
        {
            if (ScenarioThirdArt.Clump(a, cx, cy, r)) return;
            for (int y = Mathf.FloorToInt(cy - r - 1); y <= cy + r * .8f + 1; y++)
            for (int x = Mathf.FloorToInt(cx - r - 1); x <= cx + r + 1; x++)
            {
                float dx = (x + .5f - cx) / r, dy = (y + .5f - cy) / (r * .8f);
                float e = dx * dx + dy * dy, edge = 1 + (Hash(x * 3, y * 5) - .5f) * .3f;
                if (e > edge)
                {
                    if (e < edge + .4f)
                        a.Blend(x, y, Out, .7f);
                    continue;
                }

                // Folds of frond: curving bands of light and shade.
                float fold = Mathf.Sin(x * .9f + Mathf.Sin(y * .7f) * 2.5f + y * .3f);
                float light = .6f - dy * .14f - dx * .06f + fold * .12f;
                if (Hash(x, y * 7) < .04f)
                    light += .25f;
                a.Blend(x, y, Shade(col, light, x, y));
            }
        }

        /// <summary>A plate of beef 국거리: thin red slices with streaks of fat.</summary>
        public static void BeefPlate(PixelCanvas a, float cx, float cy, bool gone)
        {
            EggplantArt.Plate(a, cx, cy, 24, 10);
            if (gone)
                return;
            for (int i = 0; i < 14; i++)
                TteokgukArt.BeefBit(a, cx - 12 + (i % 5) * 5 + (i / 5) % 2 * 2, cy - 6 + (i / 5) * 3, 0, i);
        }

        /// <summary>The broth surface, see-through at first, beads of sesame oil catching the light.</summary>
        public static void Broth(PixelCanvas a, float cx, float ly, float lr, float lry, Color32 col, float alpha, float oil, float boil, float time)
        {
            for (int y = Mathf.FloorToInt(ly - lry); y <= ly + lry; y++)
            for (int x = Mathf.FloorToInt(cx - lr); x <= cx + lr; x++)
            {
                float e = Sq((x + .5f - cx) / lr) + Sq((y + .5f - ly) / lry);
                if (e > 1)
                    continue;
                float light = .64f - (x - cx) / lr * .06f + (y - ly) / lry * .06f + (e > .84f ? -.1f : 0);
                Color32 c = col;
                if (y < ly && Mathf.Abs(e - .6f) < .05f && x < cx)
                    c = Mix(c, Hex("#fff8e0"), .45f);
                a.Blend(x, y, Shade(c, light, x, y), alpha);
            }

            // Beads of oil: little gold rings.
            if (oil > 0)
                for (int i = 0; i < 16 * oil; i++)
                {
                    float ang = Hash(i, 33) * Mathf.PI * 2 + time * .05f, d = Mathf.Sqrt(Hash(35, i)) * .8f;
                    int x = Mathf.RoundToInt(cx + Mathf.Cos(ang) * d * lr), y = Mathf.RoundToInt(ly + Mathf.Sin(ang) * d * lry);
                    float r = 1 + Hash(i, 37) * 1.5f;
                    a.Ellipse(x, y, r, r * .7f, Mix(OilC, col, .3f));
                    a.Blend(x, y, Hex("#fff0b0"));
                }

            for (int i = 0; i < 18 * boil; i++)
            {
                float clock = time * 1.3f + i * .29f, ph = clock % 1;
                int cyc = Mathf.FloorToInt(clock);
                float bx = cx + (Hash(i, cyc) - .5f) * lr * 1.6f, by = ly + (Hash(cyc, i + 5) - .5f) * lry * 1.6f;
                if (Sq((bx - cx) / lr) + Sq((by - ly) / lry) > .8f)
                    continue;
                float r = .8f + ph * 1.6f;
                a.Ellipse(bx, by, r + .8f, (r + .8f) * .7f, Shade(col, .38f, (int)bx, (int)by));
                a.Ellipse(bx, by, r, r * .7f, Shade(col, .82f, (int)bx, (int)by));
            }
        }
    }

    // ====================================================================== games
    internal abstract class MyGame : PhaseGame
    {
        protected readonly MyState S;
        protected static readonly Vector2 PotC = new Vector2(146, 96), ClockAt = new Vector2(36, 82), KnobAt = new Vector2(30, 156);
        protected const float Rx = 50, Ry = 19, Depth = 30;
        protected static readonly string[] FireName = { "꺼짐", "약불", "중약불", "중불", "센불" };

        protected MyGame(KitchenContext k, MyState s) : base(k) => S = s;

        protected override void Commit() => S.Changed?.Invoke();

        protected static void Before(MyState s, int step)
        {
            if (step > 1 && s.Soak <= 0)
            {
                s.Soak = 1;
                s.SoakMin = 10;
                s.Washes = 3;
                s.Squeezes = 2;
            }

            if (step > 2 && s.Beef <= 0)
            {
                s.Oil = s.Beef = 1;
                s.Sear = 2;
            }

            if (step > 3 && s.Wakame <= 0)
            {
                s.Wakame = 1;
                s.FryMin = 2.5f;
            }

            if (step > 4 && s.Ganjang <= 0)
            {
                s.Ganjang = 3;
                s.Toss = 4;
            }

            if (step > 5 && s.Water <= 0)
            {
                s.Water = 1000;
                s.Fire = 4;
            }

            if (step > 6 && s.Simmer <= 0)
            {
                s.Heat = 1.1f;
                s.Low = 2;
                s.Fire = 2;
                s.Garlic = 1;
                s.Simmer = 25;
            }
        }

        private static float Level(float water) => water > 0 ? Mathf.Clamp(water / 1000f, .2f, 1.25f) * .8f : 0;
        protected static float SurfaceY(float water) => water > 0 ? PotC.y + 1 + (1 - Level(water)) * Depth * .45f : PotC.y + 5;

        /// <summary>The saucepan on the burner: beef and wakame on the bottom, then the broth over them.</summary>
        protected void Pot(PixelCanvas a, int fire, float boil, bool beef = true, bool wakame = true, float sizzle = 0)
        {
            PuddingArt.Burner(a, PotC.x, PotC.y + Depth - 10, Rx - 10, Ry - 5, fire > 0, K.Time);
            PuddingArt.Saucepan(a, PotC.x, PotC.y, Rx, Ry, Depth, Hex("#000000"), 0, 0, K.Time);
            KimchiJeonArt.Knob(a, KnobAt.x, KnobAt.y, fire);
            bool wet = S.Water > 0;
            float lv = wet ? Level(S.Water) : .3f;
            float lr = (Rx - 4) * (.6f + .4f * lv), lry = (Ry - 3.5f) * (.6f + .4f * lv), ly = SurfaceY(S.Water);
            float cook = S.Beef > 0 ? Mathf.Clamp01(S.Sear / 2f) : 0;
            if (!wet && S.Oil > 0)
                TangsuyukArt.Soft(a, PotC.x - 4, ly + 1, lr * .55f * Mathf.Min(1, S.Oil), lry * .5f * Mathf.Min(1, S.Oil), Mix(GangDoenjangArt.OilC, Hex("#7a4a1a"), Mathf.Clamp01(S.Ganjang / 3) * .5f), .55f);
            if (beef && S.Beef > 0)
                for (int i = 0; i < 20; i++)
                {
                    float ang = Hash(i, 41) * Mathf.PI * 2, d = Mathf.Sqrt(Hash(43, i)) * .55f;
                    TteokgukArt.BeefBit(a, PotC.x - 2 + Mathf.Cos(ang) * d * lr, ly + 1 + Mathf.Sin(ang) * d * lry, cook, i);
                }

            if (wakame && S.Wakame > 0)
                MyArt.Pile(a, PotC.x, ly + 1, lr * .62f, lry * .62f, 1, S.WakameCook, 14, 3);
            if (wet)
            {
                Color32 broth = MyArt.BrothColor(S);
                MyArt.Broth(a, PotC.x, ly, lr, lry, broth, .55f + Mathf.Clamp01(S.Simmer / 20) * .25f, Mathf.Min(1, S.Oil), boil, K.Time);
                // A few fronds float up through it.
                if (wakame && S.Wakame > 0)
                    MyArt.Pile(a, PotC.x + 4, ly, lr * .7f, lry * .6f, 1, S.WakameCook, 6, 11);
                if (boil > .3f)
                    JokbalTacoArt.Steam(a, PotC.x - 10, PotC.y - 22, 56, boil, K.Time);
            }
            else if (sizzle > 0)
                EggplantArt.Fizz(a, PotC.x, ly, lr * .5f, lry * .5f, sizzle, K.Time, 7);
        }

        public static void Served(PixelCanvas a, MyState s, float cx, float cy, float time)
        {
            TteokgukArt.Bowl(a, cx, cy, 64, 22, 30, c =>
            {
                float rx = 56, ry = 17;
                for (int i = 0; i < 16; i++)
                {
                    float ang = Hash(i, 41) * Mathf.PI * 2, d = Mathf.Sqrt(Hash(43, i)) * .6f;
                    TteokgukArt.BeefBit(c, cx + Mathf.Cos(ang) * d * rx, cy + 2 + Mathf.Sin(ang) * d * ry, 1, i);
                }

                MyArt.Pile(c, cx, cy + 2, rx * .66f, ry * .6f, 1, Mathf.Max(.8f, s.WakameCook), 18, 3);
                MyArt.Broth(c, cx, cy + 1, rx, ry, MyArt.BrothColor(s), .7f, Mathf.Min(1, s.Oil), 0, time);
                MyArt.Pile(c, cx + 4, cy, rx * .7f, ry * .6f, 1, Mathf.Max(.8f, s.WakameCook), 8, 11);
            });
            JokbalTacoArt.Steam(a, cx - 12, cy - 22, 64, 1, time);
        }
    }

    // ====================================================================== 1. 찬물에 불려 씻고 짜기
    internal sealed class MySoakGame : MyGame
    {
        private static readonly Vector2 BowlC = new Vector2(150, 100), JugAt = new Vector2(268, 128);

        public MySoakGame(KitchenContext k, MyState s) : base(k, s)
        {
            S.Reset();
            Add(new Phase
            {
                Key = "water", Label = "찬물 붓기", Max = 2, Lo = 1, Hi = 1, Zone = "미역이 잠기게", Sound = Sfx.Pour, Act = .7f,
                Set = v => S.Soak = v, Text = v => v <= 0 ? "아직" : "잠겼어요",
                Note = v => v < 1 ? "찬물을 붓지 않아 미역을 불리지 못했어요" : "찬물을 너무 많이 부어 넘칠 뻔했어요"
            });
            Add(new Phase
            {
                Key = "soak", Label = "불리기", Kind = PhaseKind.Timed, Max = 18, Lo = 9, Hi = 12, Rate = 1.2f, Zone = "10분", Sound = Sfx.Tick,
                Weight = 2, Shout = "10분!", Set = v => S.SoakMin = v,
                Text = v => $"{v:0}분 · " + (v > 12 ? "너무 불어 흐물흐물해요" : v >= 9 ? "부들부들 다 불었어요" : v > 4 ? "펴지는 중" : "아직 꼬불꼬불"),
                Note = v => v < 9 ? "덜 불어 미역이 질겨요" : "너무 오래 불려 미역이 흐물거려요"
            });
            Add(new Phase
            {
                Key = "wash", Label = "주물러 씻기", Max = 7, Lo = 3, Hi = 4, Zone = "3~4번", Sound = Sfx.Stir, Act = .4f,
                Set = v => S.Washes = v, Text = v => $"{v:0}번",
                OnTap = () => Toss(BowlC + new Vector2(0, -6), BowlC + new Vector2(0, -2), MyArt.WaterC, 8, 50),
                Note = v => v < 3 ? "덜 씻어 비린 맛이 남아요" : "너무 주물러 미역이 뭉개졌어요"
            });
            Add(new Phase
            {
                Key = "squeeze", Label = "물기 짜기", Max = 6, Lo = 2, Hi = 3, Zone = "2~3번", Sound = Sfx.Drip, Act = .45f,
                Set = v => S.Squeezes = v, Text = v => v <= 0 ? "아직" : v < 2 ? "물이 뚝뚝" : v <= 3 ? "꼭 짰어요" : "너무 짜 뭉개져요",
                OnTap = () =>
                {
                    for (int i = 0; i < 6; i++)
                        K.Parts.Emit(BowlC.x - 6 + R * 12, BowlC.y - 28 + R * 6, 0, 20 + R * 20, MyArt.WaterC, .5f, 300, 1, BowlC.y, true);
                },
                Note = v => v < 2 ? "물기가 남아 국물이 싱거워져요" : "너무 세게 짜 미역이 뭉개졌어요"
            });
        }

        protected override string Hint => "찬물 1 → 10분에 누르기 → 씻기 3~4 → 짜기 2~3";
        protected override string GoodNote() => $"찬물에 {S.SoakMin:0}분 불려 씻고 꼭 짰어요";

        public override void Skip()
        {
            S.Soak = 1;
            S.SoakMin = 10;
            S.Washes = 3;
            S.Squeezes = 2;
        }

        public override void Art(PixelCanvas a)
        {
            bool lifted = Reached("squeeze");
            float open = S.Soak > 0 ? S.Open : 0;
            SteelBowl(a, BowlC.x, BowlC.y, 54, 19, 24, c =>
            {
                float water = S.Soak > 0 && !(Is("water") && Acting && T < .6f) ? 1 : 0;
                if (!lifted)
                    MyArt.Pile(c, BowlC.x, BowlC.y + 3, 30 + open * 10, 9 + open * 3, open, 0, 26, 5);
                if (water > 0)
                {
                    // Cold water: clear, clouding a little green as it soaks, murkier while being washed.
                    Color32 w = Mix(MyArt.WaterC, Hex("#8aa870"), Mathf.Clamp01(S.SoakMin / 10f) * .3f + Mathf.Clamp01(S.Washes / 4f) * .15f);
                    MyArt.Broth(c, BowlC.x, BowlC.y + 2, 44, 13, w, .45f, 0, 0, K.Time);
                }
            });
            if (Reached("soak"))
                TacoGame.Clock(a, ClockAt.x, ClockAt.y, S.SoakMin);
            if (!(Is("water") && Acting))
                a.Blit(PuddingArt.Jug(S.Soak > 0 ? .15f : 1, MyArt.WaterC), JugAt.x - 17, JugAt.y - 20);
        }

        public override void ArtTop(PixelCanvas a)
        {
            if (Is("water") && Acting)
            {
                float t = T;
                a.BlitRotated(PuddingArt.Jug(1 - t * .85f, MyArt.WaterC), BowlC.x + 14, BowlC.y - 46, -.9f * Mathf.Min(1, t * 3), -2, -2);
                if (t > .2f && t < .9f)
                    for (float y = BowlC.y - 40; y < BowlC.y; y++)
                    {
                        float x = BowlC.x + 10 + Mathf.Sin(y * .4f + K.Time * 20) * .5f;
                        a.FillRect(Mathf.Round(x) - 1, y, 5, 1, KitchenArt.Out, .35f);
                        a.FillRect(Mathf.Round(x), y, 3, 1, Mix(MyArt.WaterC, Hex("#ffffff"), .3f));
                    }
            }

            if (Is("wash") && Acting)
            {
                // Two hands rubbing the wakame under the water.
                float t = T;
                a.Blit(HandDown, Mathf.Round(BowlC.x - 22 + Mathf.Sin(t * 12) * 4), Mathf.Round(BowlC.y - 18));
                a.Blit(HandDown, Mathf.Round(BowlC.x + 6 - Mathf.Sin(t * 12) * 4), Mathf.Round(BowlC.y - 16));
            }

            if (Reached("squeeze"))
            {
                // The wakame lifted out in a fist-sized clump, tighter with every squeeze.
                float sq = V("squeeze") + (Is("squeeze") && Acting ? Mathf.Sin(T * Mathf.PI) * .6f : 0);
                float r = 15 - Mathf.Min(5, sq) * 1.6f;
                MyArt.Clump(a, BowlC.x, BowlC.y - 26, r, MyArt.WakameColor(1, 0));
                if (!Done)
                {
                    // Both hands wrapped round it, pressing in as it is squeezed.
                    float press = Is("squeeze") && Acting ? Mathf.Sin(T * Mathf.PI) * 3 : 0;
                    a.Blit(HandDown, Mathf.Round(BowlC.x - r - 4 + press), Mathf.Round(BowlC.y - 34));
                    a.Blit(HandDown, Mathf.Round(BowlC.x + r - 6 - press), Mathf.Round(BowlC.y - 33));
                }
                if (V("squeeze") < 2 && !Done)
                    for (int i = 0; i < 3; i++)
                    {
                        float ph = (K.Time * 1.4f + i * .33f) % 1;
                        a.FillRect(Mathf.Round(BowlC.x - 6 + i * 6), Mathf.Round(BowlC.y - 26 + r * .7f + ph * 20), 1, 2, Mix(MyArt.WaterC, Hex("#ffffff"), .3f));
                    }
            }

            if (Done || Acting)
                return;
            if (Is("water") && S.Soak < 1)
                Arrow(a, JugAt.x, JugAt.y - 26);
        }
    }

    // ====================================================================== 2. 참기름에 소고기
    internal sealed class MyBeefGame : MyGame
    {
        private static readonly Vector2 OilAt = new Vector2(262, 104), PlateAt = new Vector2(268, 148);

        public MyBeefGame(KitchenContext k, MyState s) : base(k, s)
        {
            Before(S, 2);
            S.Oil = S.Beef = S.Sear = 0;
            Add(new Phase
            {
                Key = "oil", Label = "참기름 두르기", Max = 3, Lo = 1, Hi = 1, Zone = "1큰술", Sound = Sfx.Pour, Act = .6f,
                Set = v => S.Oil = v, Text = v => $"{v:0}큰술",
                Note = v => v < 1 ? "참기름 없이 볶아 고기가 눌어붙었어요" : "참기름이 많아 국물이 느끼해요"
            });
            Add(new Phase
            {
                Key = "beef", Label = "소고기 넣기", Max = 2, Lo = 1, Hi = 1, Zone = "120g", Sound = Sfx.Sizzle, Act = .5f,
                Set = v => S.Beef = v, Text = v => $"{v * 120:0}g",
                Note = v => v < 1 ? "소고기를 빠뜨렸어요" : "고기가 너무 많아요"
            });
            Add(new Phase
            {
                Key = "sear", Label = "겉면 익히기", Kind = PhaseKind.Timed, Max = 4.5f, Lo = 1.5f, Hi = 2.5f, Rate = .4f, Zone = "겉면이 회갈색", Sound = Sfx.Tick,
                Weight = 2, Shout = "겉면이 익었어요!", Set = v => S.Sear = v,
                Text = v => RmState.Mmss(v) + " · " + (v > 2.5f ? "고기가 질겨져요" : v >= 1.5f ? "겉면이 회갈색" : "아직 빨개요"),
                Note = v => v < 1.5f ? "겉면이 덜 익어 국물에 핏물이 돌아요" : "너무 볶아 고기가 질겨졌어요"
            });
        }

        protected override string Hint => "참기름 1 → 소고기 1 → 겉면이 익으면 누르기";
        protected override string GoodNote() => $"참기름에 소고기 겉면을 {RmState.Mmss(S.Sear)} 볶았어요";

        public override void Skip()
        {
            S.Oil = S.Beef = 1;
            S.Sear = 2;
        }

        protected override void Tick(float dt)
        {
            if (Is("sear") && R < dt * 3)
                K.Play(Sfx.Sizzle);
        }

        public override void Art(PixelCanvas a)
        {
            bool flying = Is("beef") && Acting;
            Pot(a, 3, 0, !flying, false, S.Beef > 0 && !flying ? .7f : S.Oil > 0 ? .25f : 0);
            if (Reached("sear"))
                TacoGame.Clock(a, ClockAt.x, ClockAt.y, S.Sear);
            if (!(Is("oil") && Acting))
                a.Blit(GangDoenjangArt.SesameOil, OilAt.x - 7, OilAt.y - 19);
            MyArt.BeefPlate(a, PlateAt.x, PlateAt.y, S.Beef > 0);
        }

        public override void ArtTop(PixelCanvas a)
        {
            if (Is("oil") && Acting)
            {
                a.BlitRotated(GangDoenjangArt.SesameOil, PotC.x + 16, PotC.y - 40, -2.1f, -2, -2);
                for (float y = PotC.y - 32; y < SurfaceY(0); y++)
                    a.FillRect(PotC.x + 4, y, 1, 1, GangDoenjangArt.OilC);
            }

            if (Is("beef") && Acting)
            {
                float t = T;
                for (int i = 0; i < 14; i++)
                {
                    float x = Mathf.Lerp(PlateAt.x - 12 + (i % 5) * 5, PotC.x - 16 + (i % 5) * 8, t), y = Mathf.Lerp(PlateAt.y - 6 + (i / 5) * 3, SurfaceY(0) - 2 + (i / 5) * 3, t) - Mathf.Sin(t * Mathf.PI) * 26;
                    TteokgukArt.BeefBit(a, x, y, 0, i);
                }
            }

            if (Done || Acting)
                return;
            if (Is("oil") && S.Oil < 1)
                Arrow(a, OilAt.x, OilAt.y - 26);
            else if (Is("beef") && S.Beef < 1)
                Arrow(a, PlateAt.x, PlateAt.y - 14);
        }
    }

    // ====================================================================== 3. 미역 2~3분 볶기
    internal sealed class MyFryGame : MyGame
    {
        private static readonly Vector2 PlateAt = new Vector2(268, 142);

        public MyFryGame(KitchenContext k, MyState s) : base(k, s)
        {
            Before(S, 3);
            S.Wakame = S.FryMin = 0;
            Add(new Phase
            {
                Key = "wakame", Label = "미역 넣기", Max = 2, Lo = 1, Hi = 1, Zone = "불린 미역 전부", Sound = Sfx.Sizzle, Act = .5f,
                Set = v => S.Wakame = v, Text = v => v <= 0 ? "아직" : "넣었어요",
                Note = v => "미역을 넣지 않았어요"
            });
            Add(new Phase
            {
                Key = "fry", Label = "미역 볶기", Kind = PhaseKind.Timed, Max = 5, Lo = 2, Hi = 3, Rate = .4f, Zone = "2~3분", Sound = Sfx.Tick,
                Weight = 2, Shout = "진한 초록!", Set = v => S.FryMin = v,
                Text = v => RmState.Mmss(v) + " · " + (v > 3 ? "미역이 눌어붙어요" : v >= 2 ? "진한 초록, 고소한 향" : "아직 연두빛"),
                Note = v => v < 2 ? "덜 볶아 국물이 덜 우러나요" : "너무 볶아 미역이 눌어붙었어요"
            });
        }

        protected override string Hint => "미역 1 → 2~3분에 누르기";
        protected override string GoodNote() => $"미역을 {RmState.Mmss(S.FryMin)} 볶아 진한 초록이 됐어요";

        public override void Skip()
        {
            S.Wakame = 1;
            S.FryMin = 2.5f;
        }

        protected override void Tick(float dt)
        {
            if (Is("fry") && R < dt * 3)
                K.Play(Sfx.Sizzle);
        }

        public override void Art(PixelCanvas a)
        {
            bool flying = Is("wakame") && Acting;
            Pot(a, 3, 0, true, !flying, .6f);
            if (Reached("fry"))
            {
                TacoGame.Clock(a, ClockAt.x, ClockAt.y, S.FryMin);
                // Stirring with a wooden spoon.
                float ang = K.Time * 3;
                GangDoenjangArt.WoodSpoon(a, PotC.x + Mathf.Cos(ang) * 20, SurfaceY(0) + Mathf.Sin(ang) * 6, .3f);
            }

            EggplantArt.Plate(a, PlateAt.x, PlateAt.y, 24, 10);
            if (S.Wakame <= 0)
                MyArt.Clump(a, PlateAt.x, PlateAt.y - 5, 10, MyArt.WakameColor(1, 0));
        }

        public override void ArtTop(PixelCanvas a)
        {
            if (Is("wakame") && Acting)
            {
                float t = T, x = Mathf.Lerp(PlateAt.x, PotC.x, t), y = Mathf.Lerp(PlateAt.y - 5, SurfaceY(0), t) - Mathf.Sin(t * Mathf.PI) * 26;
                MyArt.Clump(a, x, y, 10, MyArt.WakameColor(1, 0));
            }
            else if (!Done && Is("wakame") && S.Wakame < 1)
                Arrow(a, PlateAt.x, PlateAt.y - 18);
        }
    }

    // ====================================================================== 4. 국간장 · 한 번 더 볶기
    internal sealed class MySauceGame : MyGame
    {
        private static readonly Vector2 SauceAt = new Vector2(266, 110);

        public MySauceGame(KitchenContext k, MyState s) : base(k, s)
        {
            Before(S, 4);
            S.Ganjang = S.Toss = 0;
            Add(new Phase
            {
                Key = "ganjang", Label = "국간장 넣기", Max = 6, Lo = 3, Hi = 3, Zone = "1.5큰술", Sound = Sfx.Drip, Act = .45f,
                Set = v => S.Ganjang = v, Text = v => $"{v * .5f:0.#}큰술",
                Note = v => v < 3 ? "국간장이 모자라 국물 맛이 얕아요" : "국간장이 많아 국물이 검고 짜요"
            });
            Add(new Phase
            {
                Key = "toss", Label = "한 번 더 볶기", Max = 8, Lo = 3, Hi = 5, Zone = "3~5번", Sound = Sfx.Stir, Act = .4f,
                Set = v => S.Toss = v, Text = v => $"{v:0}번",
                Note = v => v < 3 ? "간장이 고루 배지 않았어요" : "너무 볶아 간장이 눌어 탄내가 나요"
            });
        }

        protected override string Hint => "국간장 3 → 3~5번 볶기";
        protected override string GoodNote() => "국간장이 미역과 고기에 고루 배었어요";

        public override void Skip()
        {
            S.Ganjang = 3;
            S.Toss = 4;
        }

        public override void Art(PixelCanvas a)
        {
            Pot(a, 3, 0, true, true, .5f);
            if (!(Is("ganjang") && Acting))
                a.Blit(TteokgukArt.Ganjang, SauceAt.x - 7, SauceAt.y - 20);
            if (Is("toss") || Finished)
            {
                float ang = V("toss") * 2.1f + (Acting ? T * 5 : 0);
                GangDoenjangArt.WoodSpoon(a, PotC.x + Mathf.Cos(ang) * 20, SurfaceY(0) + Mathf.Sin(ang) * 6, .3f);
            }
        }

        public override void ArtTop(PixelCanvas a)
        {
            if (Is("ganjang") && Acting)
            {
                a.BlitRotated(TteokgukArt.Ganjang, PotC.x + 16, PotC.y - 40, -2.1f, -2, -2);
                for (float y = PotC.y - 32; y < SurfaceY(0); y++)
                    a.FillRect(PotC.x + 4, y, 1, 1, Hex("#5a3414"));
            }
            else if (!Done && !Acting && Is("ganjang") && V("ganjang") < 3)
                Arrow(a, SauceAt.x, SauceAt.y - 26);
        }
    }

    // ====================================================================== 5. 물 1L · 센불
    internal sealed class MyWaterGame : MyGame
    {
        private static readonly Vector2 JugAt = new Vector2(272, 128);
        private float pour;

        public MyWaterGame(KitchenContext k, MyState s) : base(k, s)
        {
            Before(S, 5);
            S.Water = 0;
            S.Fire = 0;
            Add(new Phase
            {
                Key = "water", Label = "물 붓기", Kind = PhaseKind.Hold, Max = 1400, Lo = 970, Hi = 1030, Rate = 110, Zone = "1L", Mid = 70, Far = 40,
                Text = v => $"{v:0}ml", Set = v => S.Water = v, Shout = "떼기!",
                Note = v => v < 970 ? "물이 적어 국물이 짜고 금방 졸아요" : "물이 많아 국물이 묽어요"
            });
            Add(new Phase
            {
                Key = "fire", Label = "센불 켜기", Kind = PhaseKind.Anim, Dur = 1, Graded = false,
                Text = v => v < .5f ? "손잡이 돌리는 중" : "센불", Set = v => S.Fire = Mathf.Round(v * 4)
            });
        }

        protected override string Hint => "누르고 붓기 → 1L에서 떼기";
        protected override string GoodNote() => $"물 {S.Water:0}ml를 붓고 센불";

        protected override void Tick(float dt)
        {
            pour = Holding ? Mathf.Min(1, pour + dt * 6) : Mathf.Max(0, pour - dt * 6);
            if (Holding && R < dt * 4)
                K.Play(Sfx.Pour);
        }

        protected override void OnPhase(Phase p) => K.Play(Sfx.Tick);

        public override void Skip()
        {
            S.Water = 1000;
            S.Fire = 4;
        }

        public override void Art(PixelCanvas a)
        {
            Pot(a, Mathf.RoundToInt(S.Fire), 0);
            if (pour <= 0)
                a.Blit(PuddingArt.Jug(1 - Mathf.Min(1, S.Water / 1400f), MyArt.WaterC), JugAt.x - 17, JugAt.y - 20);
        }

        public override void ArtTop(PixelCanvas a)
        {
            if (Done)
                return;
            if (pour > 0)
            {
                a.BlitRotated(PuddingArt.Jug(1 - Mathf.Min(1, S.Water / 1400f), MyArt.WaterC), PotC.x + 12, PotC.y - 46, -.9f * pour, -2, -2);
                if (Holding)
                    for (float y = PotC.y - 40; y < SurfaceY(S.Water); y++)
                    {
                        float x = PotC.x + 8 + Mathf.Sin(y * .4f + K.Time * 20) * .5f;
                        a.FillRect(Mathf.Round(x) - 1, y, 5, 1, KitchenArt.Out, .35f);
                        a.FillRect(Mathf.Round(x), y, 3, 1, Mix(MyArt.WaterC, Hex("#ffffff"), .3f));
                    }
            }
            else if (Is("water") && S.Water < 970)
                Arrow(a, JugAt.x, JugAt.y - 26);
        }
    }

    // ====================================================================== 6. 끓으면 중약불 · 마늘 · 20분 이상
    internal sealed class MySimmerGame : MyGame
    {
        private static readonly Vector2 GarlicAt = new Vector2(272, 136);

        public MySimmerGame(KitchenContext k, MyState s) : base(k, s)
        {
            Before(S, 6);
            S.Heat = S.Low = S.Garlic = S.Simmer = 0;
            S.Fire = 4;
            Add(new Phase
            {
                Key = "heat", Label = "물 끓이기", Kind = PhaseKind.Timed, Max = 1.5f, Lo = 1, Hi = 1.25f, Rate = .14f, Zone = "끓기 시작", Sound = Sfx.Tick,
                Set = v => S.Heat = v, Shout = "끓어요!",
                Text = v => v >= 1 ? "보글보글 끓어요!" : v > .7f ? "작은 기포가 올라와요" : "데워지는 중",
                Note = v => v < 1 ? "끓기 전에 불을 줄여 국물이 안 우러나요" : "센불에 오래 둬 국물이 줄었어요"
            });
            Add(new Phase
            {
                Key = "low", Label = "불 줄이기", Max = 4, Lo = 2, Hi = 2, Zone = "중약불", Sound = Sfx.Tick, Act = .3f,
                Set = v =>
                {
                    S.Low = v;
                    S.Fire = 4 - v;
                },
                Text = v => FireName[Mathf.Clamp(4 - Mathf.RoundToInt(v), 0, 4)],
                Note = v => v < 2 ? "불이 세서 국물이 졸고 탁해져요" : "불이 너무 약해 끓지 않아요"
            });
            Add(new Phase
            {
                Key = "garlic", Label = "다진마늘 넣기", Max = 3, Lo = 1, Hi = 1, Zone = "0.5큰술", Sound = Sfx.Plop, Act = .45f,
                Set = v => S.Garlic = v, Text = v => $"{v * .5f:0.#}큰술",
                Note = v => v < 1 ? "마늘을 빠뜨렸어요" : "마늘이 많아 미역 향을 덮어요"
            });
            Add(new Phase
            {
                Key = "simmer", Label = "푹 끓이기", Kind = PhaseKind.Timed, Max = 50, Lo = 20, Hi = 40, Rate = 3.2f, Zone = "20분 이상", Sound = Sfx.Tick,
                Weight = 3, Shout = "푹 우러났어요!", Set = v => S.Simmer = v,
                Text = v => $"{v:0}분 · " + (v > 40 ? "국물이 많이 졸았어요" : v >= 20 ? "뽀얗게 우러났어요" : v > 8 ? "우러나는 중" : "아직 맑아요"),
                Note = v => v < 20 ? "덜 끓여 국물이 얕아요" : "너무 오래 끓여 국물이 졸았어요"
            });
        }

        protected override string Hint => "끓으면 누르기 → 불 2칸 줄이기 → 마늘 1 → 20~40분에 누르기";
        protected override string GoodNote() => $"중약불에서 {S.Simmer:0}분, 국물이 뽀얗게 우러났어요";

        public override void Skip()
        {
            S.Heat = 1.1f;
            S.Low = 2;
            S.Fire = 2;
            S.Garlic = 1;
            S.Simmer = 25;
        }

        public override void Art(PixelCanvas a)
        {
            int fire = Mathf.RoundToInt(S.Fire);
            float boil = Is("heat") ? Mathf.Clamp01((S.Heat - .6f) / .4f) * .9f : fire >= 4 ? .9f : fire == 3 ? .7f : fire == 2 ? .45f : fire == 1 ? .2f : 0;
            Pot(a, fire, boil);
            if (Reached("simmer"))
                TacoGame.Clock(a, ClockAt.x, ClockAt.y, S.Simmer);
            GangDoenjangArt.GarlicDish(a, GarlicAt.x, GarlicAt.y, 1 - Mathf.Min(1, S.Garlic));
        }

        public override void ArtTop(PixelCanvas a)
        {
            if (Is("garlic") && Acting)
            {
                float t = T, x = Mathf.Lerp(GarlicAt.x, PotC.x + 6, t), y = Mathf.Lerp(GarlicAt.y - 4, SurfaceY(S.Water), t) - Mathf.Sin(t * Mathf.PI) * 22;
                GangDoenjangArt.WoodSpoon(a, x, y);
                for (int i = 0; i < 8; i++)
                    a.Blend(Mathf.RoundToInt(x - 3 + i % 4 * 2), Mathf.RoundToInt(y - 1 + i / 4), GangDoenjangArt.GarlicC);
            }

            if (Done || Acting)
                return;
            if (Is("low") && V("low") < 2)
                Arrow(a, KnobAt.x, KnobAt.y - 18);
            else if (Is("garlic") && S.Garlic < 1)
                Arrow(a, GarlicAt.x, GarlicAt.y - 12);
        }
    }

    // ====================================================================== 7. 소금 간
    internal sealed class MySaltGame : MyGame
    {
        private static readonly Vector2 SaltAt = new Vector2(268, 138);
        private readonly int need, most;

        public MySaltGame(KitchenContext k, MyState s) : base(k, s)
        {
            Before(S, 7);
            S.Tasted = S.Salt = 0;
            float b = S.BaseSalt;
            need = Mathf.Max(0, Mathf.CeilToInt((.86f - b) / .07f - .001f));
            most = Mathf.Max(need, Mathf.FloorToInt((.98f - b) / .07f + .001f));
            Add(new Phase
            {
                Key = "taste", Label = "간 보기", Max = 2, Lo = 1, Hi = 2, Zone = "한 숟가락", Sound = Sfx.Tap, Act = .9f,
                Set = v => S.Tasted = v, Text = v => v <= 0 ? "아직" : MyState.TasteOf(S.Saltiness),
                Note = v => "맛을 보지 않았어요"
            });
            Add(new Phase
            {
                Key = "salt", Label = "소금 넣기", Max = 6, Lo = need, Hi = most, Zone = need <= 0 ? "넣지 않기" : need == most ? $"{need}꼬집" : $"{need}~{most}꼬집",
                Sound = Sfx.Salt, Act = .4f, Weight = 2,
                Set = v => S.Salt = v, Text = v => $"{v:0}꼬집 · {MyState.TasteOf(S.Saltiness)}",
                OnTap = () => Toss(SaltAt + new Vector2(0, -6), new Vector2(PotC.x, SurfaceY(S.Water)), Hex("#f8f8f0"), 10, 18),
                Note = v => S.Saltiness < .86f ? "아직 싱거워요" : "소금이 많아 짜졌어요"
            });
        }

        protected override string Hint => "맛보기 1 → 소금 꼬집씩";
        protected override string GoodNote() => $"간을 보고 소금 {S.Salt:0}꼬집 · {MyState.TasteOf(S.Saltiness)}";

        public override void Skip()
        {
            S.Tasted = 1;
            S.Salt = need;
        }

        public override Callout? Shout =>
            Is("salt") && !Done ? new Callout(MyState.TasteOf(S.Saltiness), S.Saltiness >= .86f && S.Saltiness <= .98f ? "#a8dcb0" : "#f0c890") : base.Shout;

        public override void Art(PixelCanvas a)
        {
            Pot(a, 2, .45f);
            JokbalArt.SaltDish(a, SaltAt.x, SaltAt.y, true);
        }

        public override void ArtTop(PixelCanvas a)
        {
            Color32 broth = MyArt.BrothColor(S);
            if (Is("taste") && Acting)
            {
                float t = T, dip = t < .4f ? t / .4f : 1 - (t - .4f) / .6f;
                DjArt.Spoon(a, PotC.x + 20, Mathf.Lerp(PotC.y - 40, SurfaceY(S.Water), dip), broth, t > .3f);
            }
            else if (Past("taste") && !Done)
                DjArt.Spoon(a, PotC.x + 64, PotC.y - 46, broth, false);

            if (Done || Acting)
                return;
            if (Is("taste") && S.Tasted < 1)
                Arrow(a, PotC.x + 20, PotC.y - 50);
            else if (Is("salt") && S.Salt < need)
                Arrow(a, SaltAt.x, SaltAt.y - 12);
        }
    }
}
