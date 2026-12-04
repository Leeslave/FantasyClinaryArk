using System;
using System.Collections.Generic;
using UnityEngine;
using static FantasyClinaryArk.Px;

namespace FantasyClinaryArk
{
    /// <summary>
    /// One A15 비빔국수 (하츠 레시피). The source gives 소면 3인분, 오이, 삶은계란 and a sauce of 고춧가루 3스푼, 고추장 3스푼,
    /// 설탕 5스푼, 식초 2스푼, 진간장 2스푼, 우스터소스 0.5스푼, 다진마늘 1스푼, 사이다 2스푼, 김치국물 3스푼, 후추 톡톡,
    /// 참기름 2스푼, and only says to mix everything but the 소면 · 오이 · 계란 into a sauce; it stops there. The rest follows
    /// the usual way (marked 보완 in the recipe text): boil the 소면 for the time on the packet, rinse in cold water and
    /// drain, julienne the cucumber and halve the eggs, toss the noodles in the sauce and top them.
    /// Decided here: 스푼 = 밥숟가락 한 번, 후추 '톡톡' = 1~2번, 우스터 0.5스푼 = 반 스푼 한 번, 섞기 5번 이상, 끓는 물 2L,
    /// 소면 3인분 = 3묶음, 붙지 않게 2~4번 젓기, 포장 시간 3분(2분 45초~3분 15초), 찬물 헹구기 20~45초, 물기 털기 2~3번,
    /// 오이 1개 8~12번 칼질, 삶은 달걀 3개, 양념장은 3번에 나눠 전부, 버무리기 6~10번.
    /// </summary>
    internal sealed class BnState
    {
        public float Gochu = 3, Powder = 3, Sugar = 5, Garlic = 1, Pepper = 1;
        public float Vinegar = 2, Soy = 2, Worce = 1, Cider = 2, KimchiJ = 3, Sesame = 2, Mixed = 6;
        public float Noodle = 3, Loosen = 3, BoilMin = 3;
        public float Dumped = 1, Rinse = 30, Shake = 2;
        public float Cuke = 10, Eggs = 3;
        public float Sauce = 3, Toss = 8, CukeOn = 1, EggOn = 1;
        public Action Changed;

        /// <summary>Spoonfuls of liquid in the sauce bowl (우스터 counts half).</summary>
        public float Liquid => Vinegar + Soy + Worce * .5f + Cider + KimchiJ + Sesame;

        public float MixDone => Mathf.Clamp01(Mixed / 5f);

        /// <summary>How far the 소면 has cooked: 1 at the packet's 3 minutes.</summary>
        public float Soft => Mathf.Clamp01(BoilMin / 3f);

        /// <summary>How evenly the noodles have taken the sauce.</summary>
        public float Coat => Noodle > 0 ? Mathf.Clamp01(Toss / 6f) * Mathf.Clamp01(Sauce / 3f) : 0;

        public void Reset()
        {
            Gochu = Powder = Sugar = Garlic = Pepper = 0;
            Vinegar = Soy = Worce = Cider = KimchiJ = Sesame = Mixed = 0;
            Noodle = Loosen = BoilMin = Dumped = Rinse = Shake = Cuke = Eggs = Sauce = Toss = CukeOn = EggOn = 0;
            Changed?.Invoke();
        }

        /// <summary>The result card's one line: the few amounts that make this dish. It has to fit the card (the sim measures it).</summary>
        public string Summary() =>
            $"소면 {RmState.Mmss(BoilMin)} · 헹굼 {Rinse:0}초 · 양념장 {Sauce:0}/3 · 버무림 {Toss:0}번";
    }

    internal static class Bibimguksu
    {
        public static PotatoKitchen.CustomCourse Course(Recipe recipe)
        {
            var s = new BnState();
            var course = new PotatoKitchen.CustomCourse
            {
                Dish = "비빔국수",
                Stage = recipe.Id,
                FinishLabel = "완성된 비빔국수 보기",
                GoodLine = "새콤달콤한 양념이 탱탱한 소면에 고루 뱄어. 오이가 아삭하고 시원해!",
                BadLine = "음… 면이 퍼졌거나 양념이 덜 뱄어. 3분 삶아 찬물에 박박, 골고루 버무려!",
            };
            s.Changed = () => course.Measure = s.Summary();
            course.Reset = s.Reset;
            course.DrawResult = (art, k) =>
            {
                BnGame.Served(art, s, 88, 86, k.Time);
                k.Parts.Draw(art);
            };
            course.Steps = new[]
            {
                new PotatoKitchen.StepDef
                {
                    Name = "고추장 · 가루 양념 담기", Time = 55, Demo = PotatoKitchen.Demo.Tap,
                    Make = k => new BnPasteGame(k, s),
                    Desc = "볼에 고추장 3스푼, 고춧가루 3스푼, 설탕 5스푼, 다진마늘 1스푼을 담고 후추를 1~2번 톡톡 뿌려요.",
                    Hint = "고추장 3 → 고춧가루 3 → 설탕 5 → 마늘 1 → 후추 1~2", Clue = "원문 1 · 소면 · 오이 · 계란을 뺀 양념 재료"
                },
                new PotatoKitchen.StepDef
                {
                    Name = "액체 양념 넣고 섞기", Time = 70, Demo = PotatoKitchen.Demo.Tap,
                    Make = k => new BnLiquidGame(k, s),
                    Desc = "식초 2스푼, 진간장 2스푼, 우스터소스 반 스푼, 사이다 2스푼, 김치국물 3스푼, 참기름 2스푼을 넣고 설탕이 녹게 5번 이상 섞어요.",
                    Hint = "식초 2 · 간장 2 · 우스터 반 · 사이다 2 · 김치국물 3 · 참기름 2 → 섞기", Clue = "원문 1 · 모든 소스를 섞어 양념장"
                },
                new PotatoKitchen.StepDef
                {
                    Name = "소면 3분 삶기", Time = 45, Stove = true, Demo = PotatoKitchen.Demo.Tap,
                    Make = k => new BnBoilGame(k, s),
                    Desc = "센불에 물 2L가 팔팔 끓어요. 소면 3묶음(3인분)을 펼쳐 넣고 붙지 않게 2~4번 저어요. 포장에 적힌 3분(2분 45초~3분 15초)에 눌러요.",
                    Hint = "소면 3 → 2~4번 젓기 → 3분에 누르기", Clue = "보완 2 · 포장에 표시된 시간만큼 삶기"
                },
                new PotatoKitchen.StepDef
                {
                    Name = "찬물에 헹궈 물기 빼기", Time = 45, Demo = PotatoKitchen.Demo.Tap,
                    Make = k => new BnRinseGame(k, s),
                    Desc = "삶은 면을 체에 쏟아요. 찬물을 틀고 박박 비벼 전분기를 빼다가 면이 차갑고 뽀득해지면(20~45초) 눌러요. 체를 2~3번 탈탈 털어 물기를 빼요.",
                    Hint = "20~45초 헹구고 누르기 → 2~3번 털기", Clue = "보완 2 · 찬물에 헹군 뒤 물기를 뺍니다"
                },
                new PotatoKitchen.StepDef
                {
                    Name = "오이 채 · 달걀 반 자르기", Time = 50, Demo = PotatoKitchen.Demo.Tap,
                    Make = k => new BnGarnishGame(k, s),
                    Desc = "오이 1개를 8~12번 칼질해 가늘게 채 썰어요. 삶은 달걀 3개는 하나씩 반으로 갈라요.",
                    Hint = "오이 8~12번 → 달걀 3개", Clue = "보완 3 · 오이 채, 삶은 달걀 반"
                },
                new PotatoKitchen.StepDef
                {
                    Name = "양념장에 버무려 올리기", Time = 50, Demo = PotatoKitchen.Demo.Tap,
                    Make = k => new BnTossGame(k, s),
                    Desc = "양푼에 담은 면에 양념장을 3번에 나눠 모두 넣어요. 6~10번 골고루 버무린 뒤 오이채와 달걀을 올려요.",
                    Hint = "양념장 3 → 6~10번 버무리기 → 오이 1 → 달걀 1", Clue = "보완 4 · 버무리고 오이와 달걀을 올립니다"
                }
            };
            course.Measure = s.Summary();
            return course;
        }
    }

    // ====================================================================== art
    /// <summary>
    /// A15 비빔국수: fine straight 소면 that goes from a cream bundle in a paper band to limp white strands, a sauce bowl
    /// where red paste, chili powder, sugar and garlic sit in piles until the liquids go in and stirring turns them into
    /// one glossy red, a steel sink and colander for the cold rinse, cucumber cut into thin green-edged strips, boiled
    /// eggs halved to show the yolk, and the noodles tossed red in a stainless 양푼.
    /// </summary>
    internal static class BnArt
    {
        private static readonly Color32 Out = KitchenArt.Out;
        public static readonly Color32 DryC = Hex("#efe0b4"), NoodleC = Hex("#f6f1e2"), PasteC = Hex("#a8241a"), PowderC = Hex("#d2401e"),
            SugarC = Hex("#f8f6f0"), GarlicC = Hex("#f0e6c4"), PepperC = Hex("#3a3028"), VinegarC = Hex("#efe9cc"), SoyC = Hex("#3a2010"),
            WorceC = Hex("#2a140a"), CiderC = Hex("#e4f2ea"), KimchiC = Hex("#d0402a"), SesameC = Hex("#c8862a"), WaterC = Hex("#cfe0e6"),
            CukeSkin = Hex("#3e7a2a"), CukeFlesh = Hex("#d2e8a4"), YolkC = Hex("#f4c23a"), WhiteC = Hex("#fbf8ee");

        private static Color32 Shade(Color32 c, float l, int x, int y) => DongpoArt.Shade(c, l, x, y);
        private static float C01(float v) => Mathf.Clamp01(v);

        /// <summary>The sauce once it is together: deep 고추장 red, brightened by the powder and loosened by the liquids.</summary>
        public static Color32 SauceColor(BnState s)
        {
            Color32 c = Mix(PasteC, PowderC, C01(s.Powder / 3f) * .45f + C01(s.Liquid / 11.5f) * .2f);
            if (s.Soy > 2)
                c = Mix(c, SoyC, (s.Soy - 2) * .12f);
            return c;
        }

        /// <summary>The colour of one noodle strand once <paramref name="coat"/> of it has taken the sauce.</summary>
        public static Color32 NoodleColor(BnState s, float coat) => Mix(NoodleC, Mix(SauceColor(s), Hex("#e0603a"), .35f), C01(coat) * .88f);

        // ------------------------------------------------------------------ the sauce bowl

        /// <summary>
        /// What is in the sauce bowl (its inner ellipse): the piles of paste, powder, sugar and garlic, the liquids pooling
        /// round them, and stirring that melts it all into one glossy red. <paramref name="swirl"/> turns the streaks.
        /// </summary>
        public static void Sauce(PixelCanvas a, float cx, float cy, float rx, float ry, BnState s, float swirl, float time)
        {
            float mix = s.MixDone, f = C01(s.Liquid / 11.5f);
            Color32 red = SauceColor(s);
            if (s.Liquid > 0)
            {
                // The liquids: pale vinegar and cider, browned by soy, reddening as the paste melts into them.
                float soyShare = (s.Soy + s.Worce * .5f) / Mathf.Max(1, s.Liquid);
                Color32 thin = Mix(Mix(VinegarC, SoyC, soyShare * .6f), KimchiC, C01(s.KimchiJ / 3f) * .35f);
                Color32 col = Mix(thin, red, .25f + .75f * mix);
                float lrx = rx * (.5f + .45f * f), lry = ry * (.5f + .45f * f);
                for (int y = Mathf.FloorToInt(cy - lry); y <= cy + lry; y++)
                for (int x = Mathf.FloorToInt(cx - lrx); x <= cx + lrx; x++)
                {
                    float e = Sq((x + .5f - cx) / lrx) + Sq((y + .5f - cy) / lry);
                    if (e > 1)
                        continue;
                    // Half-mixed: red streaks curling through the liquid.
                    float streak = Mathf.Sin(Mathf.Atan2(y - cy, (x - cx) * .4f) * 3 + Mathf.Sqrt(e) * 6 + swirl);
                    Color32 c = mix < 1 && streak > .3f ? Mix(col, red, .6f) : col;
                    float light = .82f - e * .18f + (y < cy - lry * .4f && Mathf.Abs(x - cx + lrx * .3f) < lrx * .2f ? .12f : 0);
                    a.Blend(x, y, ScenarioThirdArt.Grain(a, Shade(c, light, x, y), "A15", "08_sauce_texture", (x - cx + lrx) / (lrx * 2), (y - cy + lry) / (lry * 2)));
                }

                // Chili flakes and garlic bits suspended in it once it is stirred together.
                for (int i = 0; i < 26 * mix; i++)
                {
                    float ang = Hash(i, 65) * 6.28f, d = Mathf.Sqrt(Hash(67, i)) * .85f;
                    int x = Mathf.RoundToInt(cx + Mathf.Cos(ang + swirl * .2f) * d * lrx), y = Mathf.RoundToInt(cy + Mathf.Sin(ang + swirl * .2f) * d * lry);
                    a.Blend(x, y, i % 4 == 0 ? Mix(GarlicC, red, .3f) : Mix(red, Hex("#5a0c08"), .45f));
                }

                // 참기름: golden beads and a sheen on top.
                for (int i = 0; i < s.Sesame * 5; i++)
                {
                    float ang = Hash(i, 61) * 6.28f + swirl * .3f, d = Mathf.Sqrt(Hash(63, i)) * .8f;
                    int x = Mathf.RoundToInt(cx + Mathf.Cos(ang) * d * lrx), y = Mathf.RoundToInt(cy + Mathf.Sin(ang) * d * lry);
                    a.Blend(x, y, Mix(SesameC, Hex("#fff0c0"), .4f), .8f);
                    if (i % 3 == 0)
                        a.Blend(x + 1, y, Hex("#fff4d8"), .7f);
                }
            }

            // The piles, sinking into the sauce as it is stirred.
            float keep = 1 - C01(mix * 1.25f);
            if (keep <= 0)
                return;
            if (s.Gochu > 0)
                for (int i = 0; i < Mathf.Min(6, s.Gochu); i++)
                    GangDoenjangArt.Dollop(a, cx - rx * .42f + (i % 3) * 6, cy - 1 + (i / 3) * 5 - (i % 2) * 2, PasteC, keep, 1.15f);
            if (s.Powder > 0)
                Heap(a, cx + rx * .1f, cy - ry * .25f, 4 + s.Powder * 2.2f, 2 + s.Powder * .8f, PowderC, Hex("#9a2010"), keep, 3);
            if (s.Sugar > 0)
                Heap(a, cx + rx * .5f, cy + ry * .2f, 3 + s.Sugar * 1.4f, 2 + s.Sugar * .45f, SugarC, Hex("#b8bcc8"), C01(keep * 1.3f), 5);
            if (s.Garlic > 0)
                Heap(a, cx - rx * .02f, cy + ry * .5f, 4 + s.Garlic * 3, 2 + s.Garlic * 1.2f, GarlicC, Hex("#c8b47a"), keep, 7);
            for (int i = 0; i < s.Pepper * 7; i++)
                a.Blend(Mathf.RoundToInt(cx + (Hash(i, 71) - .5f) * rx * 1.2f), Mathf.RoundToInt(cy + (Hash(73, i) - .5f) * ry * 1.1f), PepperC, .9f);
        }

        /// <summary>A small heap of powder or crystals: a dome of the colour, grains catching the light, a darker foot.</summary>
        public static void Heap(PixelCanvas a, float cx, float cy, float rx, float ry, Color32 c, Color32 dark, float alpha, int seed)
        {
            for (int y = Mathf.FloorToInt(cy - ry - 1); y <= cy + ry; y++)
            for (int x = Mathf.FloorToInt(cx - rx); x <= cx + rx; x++)
            {
                float e = Sq((x + .5f - cx) / rx) + Sq((y + .5f - cy) / ry);
                if (e > 1)
                    continue;
                float g = Hash(x * 3 + seed, y * 5);
                Color32 col = g < .18f ? dark : g > .85f ? Mix(c, Hex("#ffffff"), .5f) : c;
                a.Blend(x, y, Shade(col, .86f - (y - cy) / ry * .12f - e * .1f, x, y), alpha);
            }
        }

        // ------------------------------------------------------------------ 소면

        /// <summary>
        /// A dry bundle of 소면 lying on its side: fine cream sticks packed in rows, held by a plain paper band (no
        /// printing).
        /// </summary>
        public static void Bundle(PixelCanvas a, float cx, float cy, float len, int seed)
        {
            if (ScenarioThirdArt.Is(a, "A15")) { ScenarioNextArt.Piece(a, "A15/06_somen_bundle", null, 0, cx, cy, len, 10); return; }
            int x0 = Mathf.RoundToInt(cx - len / 2), x1 = Mathf.RoundToInt(cx + len / 2), y0 = Mathf.RoundToInt(cy - 3);
            a.FillRect(x0 - 1, y0 - 1, x1 - x0 + 2, 8, Out);
            for (int y = 0; y < 6; y++)
            for (int x = x0; x < x1; x++)
            {
                // Stick ends are ragged by a pixel; each row of sticks catches the light a little differently.
                if ((x == x0 || x == x1 - 1) && Hash(y + seed, x) < .4f)
                    continue;
                float light = .9f - y * .07f + (y % 2 == 0 ? .05f : -.03f) + (Hash(x / 6 + seed, y) - .5f) * .06f;
                a.Blend(x, y0 + y, Shade(DryC, light, x, y0 + y));
            }

            // The paper band round the middle.
            int bx = Mathf.RoundToInt(cx - 4);
            a.FillRect(bx - 1, y0 - 2, 10, 10, Out);
            for (int y = -1; y < 7; y++)
            for (int x = 0; x < 8; x++)
                a.Blend(bx + x, y0 + y, Shade(y == 1 || y == 4 ? Hex("#7aa0c8") : Hex("#f6f2e8"), .9f - x * .03f, bx + x, y0 + y));
        }

        /// <summary>One fine strand along <paramref name="pts"/>: a lit pixel with a faint shadow under it.</summary>
        private static void Strand(PixelCanvas a, List<Vector2> pts, Color32 col, float alpha)
        {
            Color32 dark = Scale(col, .58f);
            foreach (Vector2 p in pts)
                a.Blend(Mathf.RoundToInt(p.x), Mathf.RoundToInt(p.y) + 1, dark, alpha * .85f);
            foreach (Vector2 p in pts)
                a.Blend(Mathf.RoundToInt(p.x), Mathf.RoundToInt(p.y), ScenarioThirdArt.Grain(a, Shade(col, .95f, (int)p.x, (int)p.y), "A15", "07_noodle_texture", Mathf.Repeat(p.x, 16) / 16, Mathf.Repeat(p.y, 8) / 8), alpha);
        }

        private static readonly List<Vector2> pts = new List<Vector2>();

        /// <summary>
        /// A nest of cooked 소면: a shaded base so no gaps show the dish, then fine strands looping every way inside the
        /// ellipse, domed in the middle. <paramref name="colOf"/> gives each strand its colour (the sauce takes them one by one).
        /// </summary>
        public static void Tangle(PixelCanvas a, float cx, float cy, float rx, float ry, int n, int seed, Func<int, Color32> colOf, float dome = 0, float gloss = 0)
        {
            for (int y = Mathf.FloorToInt(cy - ry - dome); y <= cy + ry; y++)
            for (int x = Mathf.FloorToInt(cx - rx); x <= cx + rx; x++)
            {
                float u = (x + .5f - cx) / rx, v = (y + .5f - cy) / ry;
                float lift = v < 0 ? dome / ry * Mathf.Max(0, 1 - u * u) : 0;
                float e = u * u + Sq(v + lift);
                if (e > .92f)
                    continue;
                Color32 under = Scale(colOf(Mathf.FloorToInt(Hash(x / 5, y / 3 + seed) * n)), .62f);
                a.Blend(x, y, Shade(under, .62f - v * .1f, x, y));
            }

            for (int i = 0; i < n; i++)
            {
                pts.Clear();
                float ox = cx + (Hash(i, 21 + seed) - .5f) * rx * 1.1f, oy = cy + (Hash(23 + seed, i) - .5f) * ry * 1.1f;
                float r = rx * (.3f + Hash(i, 25 + seed) * .5f), a0 = Hash(i, 27 + seed) * 6.28f, sweep = 2.2f + Hash(29 + seed, i) * 2.6f;
                for (float t = 0; t < sweep; t += .6f / r)
                {
                    float x = ox + Mathf.Cos(a0 + t) * r, y = oy + Mathf.Sin(a0 + t) * r * (ry / rx);
                    float e = Sq((x - cx) / rx) + Sq((y - cy) / ry);
                    if (e < .95f)
                        pts.Add(new Vector2(x, y - dome * (1 - e)));
                }

                Strand(a, pts, colOf(i), 1);
            }

            for (int i = 0; i < 18 * gloss; i++)
            {
                float ang = Hash(i, 31 + seed) * 6.28f, d = Mathf.Sqrt(Hash(33 + seed, i)) * .8f;
                int x = Mathf.RoundToInt(cx + Mathf.Cos(ang) * d * rx), y = Mathf.RoundToInt(cy + Mathf.Sin(ang) * d * ry - dome * (1 - d * d));
                a.Blend(x, y, Hex("#fff0d8"), .85f);
            }
        }

        /// <summary>
        /// 소면 in the boiling pot: dry sticks fanned up out of the water at first, sinking and bending as they soften
        /// (<paramref name="soft"/>), then limp white strands under the surface; unstirred they stay in one clump.
        /// </summary>
        public static void InPot(PixelCanvas a, float cx, float ly, float lr, float lry, float bundles, float soft, float loosen, float time)
        {
            float s = C01(soft), spread = .35f + .65f * C01(loosen / 2f);
            int stand = Mathf.RoundToInt(bundles * 9 * (1 - C01((s - .25f) / .35f)));
            for (int i = 0; i < stand; i++)
            {
                pts.Clear();
                float ang = Mathf.Lerp(-1f, 1f, (i + Hash(i, 3) * .6f) / Mathf.Max(1, stand)) * spread;
                float len = Mathf.Lerp(54, 18, C01(s / .5f)) + Hash(i, 5) * 6;
                float bx = cx + (Hash(i, 7) - .5f) * 10, by = ly + 1;
                for (float t = 0; t < len; t += .5f)
                {
                    float lean = ang * (1 + s * 1.2f);
                    pts.Add(new Vector2(bx + Mathf.Sin(lean) * t, by - Mathf.Cos(lean) * t * .55f + s * t * t * .01f));
                }

                Strand(a, pts, DryC, 1);
            }

            // Softened strands drifting under the water, a pale clump while unstirred.
            int n = Mathf.RoundToInt(bundles * 12 * C01((s - .1f) / .4f));
            for (int i = 0; i < n; i++)
            {
                pts.Clear();
                float ox = cx + (Hash(i, 11) - .5f) * lr * 1.3f * spread, oy = ly + (Hash(13, i) - .5f) * lry * 1.2f * spread;
                float r = 5 + Hash(i, 15) * 9, a0 = Hash(i, 17) * 6.28f + Mathf.Sin(time * 2 + i) * .15f, sweep = 2 + Hash(19, i) * 2.5f;
                for (float t = 0; t < sweep; t += .08f)
                {
                    float x = ox + Mathf.Cos(a0 + t) * r, y = oy + Mathf.Sin(a0 + t) * r * .45f;
                    if (Sq((x - cx) / (lr - 2)) + Sq((y - ly) / (lry - 1)) < 1)
                        pts.Add(new Vector2(x, y));
                }

                Strand(a, pts, Mix(NoodleC, WaterC, .3f), .8f);
            }
        }

        // ------------------------------------------------------------------ garnish

        /// <summary>A pile of julienned cucumber: thin pale strips, each with a dark green skin edge.</summary>
        public static void Julienne(PixelCanvas a, float cx, float cy, int strips, int seed, float spread = 1)
        {
            for (int i = 0; i < strips; i++)
            {
                float ang = -.15f + (Hash(i, 41 + seed) - .5f) * .55f, len = (11 + Hash(43 + seed, i) * 6) * Mathf.Min(1.2f, .6f + spread * .4f);
                // Later strips land nearer the middle and higher, so the pile mounds up.
                float d = Mathf.Sqrt(Hash(i, 45 + seed)) * (1 - (float)i / Mathf.Max(1, strips) * .5f);
                float ox = cx + (Hash(i, 47 + seed) - .5f) * 22 * spread * d, oy = cy + (Hash(49 + seed, i) - .5f) * 8 * spread * d - (float)i / Mathf.Max(1, strips) * 8 * spread;
                if (ScenarioThirdArt.Is(a, "A15"))
                {
                    ScenarioNextArt.Piece(a, "A15/03_cucumber_strip", null, 0, ox, oy, len, 2, 1, ang * .5f); continue;
                }
                float cs = Mathf.Cos(ang), sn = Mathf.Sin(ang) * .5f;
                for (float t = 0; t < len; t += .6f)
                {
                    int x = Mathf.RoundToInt(ox + cs * (t - len / 2)), y = Mathf.RoundToInt(oy + sn * (t - len / 2));
                    a.Blend(x, y + 1, Mix(CukeSkin, Out, .5f), .8f);
                    a.Blend(x, y, Shade(t > len - 1.5f || i % 3 == 0 ? CukeSkin : CukeFlesh, .92f - (i % 3) * .05f, x, y));
                }
            }
        }

        /// <summary>A boiled egg cut in half, lying cut side up: firm white, a round golden yolk a little off centre.</summary>
        public static void EggHalf(PixelCanvas a, float cx, float cy, float k = 1)
        {
            if (ScenarioThirdArt.Is(a, "A15")) { ScenarioNextArt.Piece(a, "A15/05_egg_half", null, 0, cx, cy, 11 * k, 8 * k); return; }
            float rx = 5.5f * k, ry = 3.8f * k;
            a.Ellipse(cx + 1, cy + 2, rx, ry * .8f, Rgba(0, 0, 0, .25f));
            for (int y = Mathf.FloorToInt(cy - ry - 1); y <= cy + ry + 1; y++)
            for (int x = Mathf.FloorToInt(cx - rx - 1); x <= cx + rx + 1; x++)
            {
                float e = Sq((x + .5f - cx) / rx) + Sq((y + .5f - cy) / ry);
                if (e > 1.25f)
                    continue;
                if (e > 1)
                {
                    a.Blend(x, y, Out, .85f);
                    continue;
                }

                float ye = Sq((x + .5f - cx - .5f * k) / (2.6f * k)) + Sq((y + .5f - cy) / (2.2f * k));
                Color32 c = ye <= 1 ? YolkC : WhiteC;
                float light = ye <= 1 ? .9f - ye * .2f : .92f - e * .2f;
                a.Blend(x, y, Shade(c, light, x, y));
            }
        }

        /// <summary>A whole peeled boiled egg.</summary>
        public static void Egg(PixelCanvas a, float cx, float cy, int seed)
        {
            if (ScenarioThirdArt.Is(a, "A15")) ScenarioNextArt.Piece(a, "A15/04_egg_whole", null, 0, cx, cy, 12, 9);
            else MashArt.Egg(a, cx, cy, 6, 4.5f, 0, 1, seed);
        }

        // ------------------------------------------------------------------ bottles and dishes

        private static PixelSprite cider, worce;

        /// <summary>A plain green glass bottle of 사이다, bubbles rising in it (no label).</summary>
        public static PixelSprite Cider => cider ??= Make(12, 34, (x, y) =>
        {
            if (y < 3)
                return x > 3 && x < 8 ? Shade(Hex("#3a7a4a"), .7f, x, y) : None;
            if (y < 11)
                return x > 2 && x < 9 ? Shade(Hex("#8ac8a0"), .8f - x * .03f, x, y) : None;
            if (x < 1 || x > 10)
                return None;
            Color32 c = Hash(x * 3, y * 7) < .08f ? Hex("#f4fff8") : Hex("#9ad0ae");
            return Shade(c, .82f - x / 12f * .25f + (x == 2 ? .2f : 0), x, y);
        }, Out);

        /// <summary>A short dark bottle of 우스터소스 with an orange cap and a blank cream paper band.</summary>
        public static PixelSprite Worce => worce ??= Make(10, 26, (x, y) =>
        {
            if (y < 4)
                return x > 2 && x < 7 ? Shade(Hex("#d8782a"), .8f, x, y) : None;
            if (y < 9)
                return x > 2 && x < 7 ? Shade(WorceC, .7f, x, y) : None;
            if (x < 1 || x > 8)
                return None;
            Color32 c = y > 13 && y < 20 ? Hex("#efe4c8") : WorceC;
            return Shade(c, .8f - x / 10f * .25f + (x == 2 ? .2f : 0), x, y);
        }, Out);

        /// <summary>A small white dish of 김치국물 (<paramref name="level"/> 0-1) with a few bits of kimchi in it.</summary>
        public static void KimchiDish(PixelCanvas a, float cx, float cy, float level)
        {
            SpamMayoArt.Bowl(a, cx, cy, 13, 5, 7);
            if (level <= 0)
                return;
            float rx = 9 * (.6f + .4f * level), ry = 3.2f * (.6f + .4f * level);
            for (int y = Mathf.FloorToInt(cy - ry); y <= cy + ry; y++)
            for (int x = Mathf.FloorToInt(cx - rx); x <= cx + rx; x++)
                if (Sq((x + .5f - cx) / rx) + Sq((y + .5f - cy - .5f) / ry) <= 1)
                    a.Blend(x, y, Shade(KimchiC, .8f + (y < cy - 1 ? .1f : 0), x, y));
            a.FillRect(cx - 4, cy - 1, 3, 1, Hex("#f0e0b0"));
            a.FillRect(cx + 2, cy, 2, 1, Hex("#f0e0b0"));
        }

        // ------------------------------------------------------------------ sink

        /// <summary>A stainless sink seen from above: a bright rim, a deep basin with its back wall lit, the drain.</summary>
        public static void Sink(PixelCanvas a, float cx, float cy, float w, float h)
        {
            int x0 = Mathf.RoundToInt(cx - w / 2), y0 = Mathf.RoundToInt(cy - h / 2), iw = Mathf.RoundToInt(w), ih = Mathf.RoundToInt(h);
            a.FillRect(x0 - 1, y0 - 1, iw + 2, ih + 2, Out);
            for (int y = 0; y < ih; y++)
            for (int x = 0; x < iw; x++)
            {
                int px = x0 + x, py = y0 + y;
                bool rim = x < 5 || x >= iw - 5 || y < 5 || y >= ih - 4;
                float light;
                if (rim)
                    light = .82f - (y >= ih - 4 ? .1f : 0) + (y == 0 ? .1f : 0);
                else
                {
                    int ix = x - 5, iy = y - 5, iw2 = iw - 10;
                    // Rounded inner corners.
                    int cxr = Mathf.Min(ix, iw2 - 1 - ix), cyr = Mathf.Min(iy, ih - 10 - iy);
                    if (cxr < 3 && cyr < 3 && Sq(3 - cxr - .5f) + Sq(3 - cyr - .5f) > 9)
                    {
                        a.Blend(px, py, Out);
                        continue;
                    }

                    light = iy < 8 ? .62f - iy * .03f : .3f + (float)iy / ih * .12f - Mathf.Abs(ix - iw2 / 2f) / iw2 * .1f;
                    if (ix == 0 || iy == 0)
                    {
                        a.Blend(px, py, Out);
                        continue;
                    }
                }

                a.Blend(px, py, Sh(KitchenArt.Steel, light, px, py));
            }

            a.Ellipse(cx, y0 + ih - 14, 5, 2, Out);
            a.Ellipse(cx, y0 + ih - 14, 4, 1.4f, Sh(KitchenArt.Steel, .55f, 0, 0));
        }

        /// <summary>The faucet rising behind the sink with its arm over the basin; <paramref name="on"/> runs cold water to <paramref name="toY"/>.</summary>
        public static void Faucet(PixelCanvas a, float x, float baseY, float toY, bool on, float time)
        {
            // Riser.
            a.FillRect(x - 3, baseY - 34, 7, 36, Out);
            for (int y = 0; y < 34; y++)
                a.FillRect(x - 2, baseY - 33 + y, 5, 1, Sh(KitchenArt.Steel, .72f - y * .004f, 0, y));
            a.FillRect(x - 2, baseY - 33, 1, 34, KitchenArt.Steel[5]);
            // Arm reaching forward and down over the basin.
            a.FillRect(x - 3, baseY - 36, 7, 6, Out);
            a.FillRect(x - 2, baseY - 35, 5, 4, KitchenArt.Steel[4]);
            float ax = x, ay = baseY - 32;
            for (int i = 0; i < 16; i++)
            {
                a.FillRect(ax - 3, ay + i - 1, 7, 3, Out);
                a.FillRect(ax - 2, ay + i, 5, 1, Sh(KitchenArt.Steel, .8f - i * .01f, 0, i));
            }

            a.FillRect(ax - 4, ay + 15, 9, 3, Out);
            a.FillRect(ax - 3, ay + 15, 7, 2, KitchenArt.Steel[3]);
            // Lever.
            a.FillRect(x + 4, baseY - 32, 8, 3, Out);
            a.FillRect(x + 5, baseY - 31, 6, 1, KitchenArt.Steel[5]);
            if (!on)
                return;
            for (float y = ay + 18; y < toY; y++)
            {
                float wob = Mathf.Sin(y * .5f + time * 24) * .5f;
                a.FillRect(Mathf.Round(ax - 2 + wob), y, 5, 1, Out, .25f);
                a.FillRect(Mathf.Round(ax - 1 + wob), y, 3, 1, Mix(WaterC, Hex("#ffffff"), .3f), .9f);
            }
        }
    }

    // ====================================================================== games
    internal abstract class BnGame : PhaseGame
    {
        protected readonly BnState S;
        protected static readonly Vector2 BowlC = new Vector2(128, 104);
        private static PixelSprite board;

        protected BnGame(KitchenContext k, BnState s) : base(k) => S = s;

        protected static Color32 Shade(Color32 c, float l, int x, int y) => DongpoArt.Shade(c, l, x, y);

        protected override void Commit() => S.Changed?.Invoke();

        /// <summary>Fills in what the steps before <paramref name="step"/> would have put in, when they were skipped.</summary>
        protected static void Before(BnState s, int step)
        {
            if (step > 1 && s.Gochu <= 0)
            {
                s.Gochu = s.Powder = 3;
                s.Sugar = 5;
                s.Garlic = s.Pepper = 1;
            }

            if (step > 2 && s.Mixed <= 0)
            {
                s.Vinegar = s.Soy = s.Cider = s.Sesame = 2;
                s.Worce = 1;
                s.KimchiJ = 3;
                s.Mixed = 6;
            }

            if (step > 3 && s.BoilMin <= 0)
            {
                s.Noodle = s.Loosen = 3;
                s.BoilMin = 3;
            }

            if (step > 4 && s.Rinse <= 0)
            {
                s.Dumped = 1;
                s.Rinse = 30;
                s.Shake = 2;
            }

            if (step > 5 && s.Cuke <= 0)
            {
                s.Cuke = 10;
                s.Eggs = 3;
            }
        }

        /// <summary>The sauce bowl on the counter with whatever is in it.</summary>
        protected void SauceBowl(PixelCanvas a, float cx, float cy, float rx, float ry, float depth, float swirl = 0) =>
            SteelBowl(a, cx, cy, rx, ry, depth, c => BnArt.Sauce(c, cx, cy + 1, rx - 6, ry - 4, S, swirl, K.Time));

        protected static void Board(PixelCanvas a, float x, float y)
        {
            board ??= KitchenArt.CuttingBoard(176, 78);
            a.Blit(board, x, y);
        }

        /// <summary>The noodles in the 양푼: white strands taking the sauce one by one as they are tossed.</summary>
        protected static void Noodles(PixelCanvas a, BnState s, float cx, float cy, float rx, float ry, float dome, float shake = 0)
        {
            float coat = s.Coat;
            Color32 sauced = BnArt.NoodleColor(s, 1), white = BnArt.NoodleC;
            BnArt.Tangle(a, cx, cy + shake, rx, ry, 64, 3 + Mathf.RoundToInt(s.Toss), i => Hash(i, 91) < coat ? sauced : Hash(93, i) < coat * .6f ? BnArt.NoodleColor(s, .5f) : white,
                dome, coat * C01(s.Sesame / 2f));
        }

        private static float C01(float v) => Mathf.Clamp01(v);

        public static void Served(PixelCanvas a, BnState s, float cx, float cy, float time)
        {
            SteelBowl(a, cx, cy + 4, 82, 28, 26, c =>
            {
                Noodles(c, s, cx, cy + 4, 60, 18, 14);
                // The sauce left on top where it was not tossed in.
                for (int i = 0; i < s.Sauce * (1 - C01(s.Toss / 6f)) * 3; i++)
                    GangDoenjangArt.Dollop(c, cx - 30 + Hash(i, 3) * 60, cy - 8 + Hash(5, i) * 10, BnArt.SauceColor(s), 1, 1.1f);
                if (s.EggOn > 0)
                    EggRing(c, cx, cy - 6, Mathf.Min(6, Mathf.RoundToInt(s.Eggs * 2)), 30, 9, 1.45f, true);
                if (s.CukeOn > 0)
                    BnArt.Julienne(c, cx + 1, cy - 6, 20 + Mathf.RoundToInt(s.Cuke * 3.5f), 1, 1.05f);
                if (s.EggOn > 0)
                    EggRing(c, cx, cy - 6, Mathf.Min(6, Mathf.RoundToInt(s.Eggs * 2)), 30, 9, 1.45f, false);
            });
        }

        /// <summary>Egg halves in a ring round the cucumber; the far ones are drawn first (<paramref name="back"/>), the near ones over the pile.</summary>
        protected static void EggRing(PixelCanvas a, float cx, float cy, int n, float rx, float ry, float k, bool back)
        {
            for (int i = 0; i < n; i++)
            {
                float ang = Mathf.PI * 2 * i / n + .3f, y = cy + Mathf.Sin(ang) * ry;
                if (Mathf.Sin(ang) < 0 == back)
                    BnArt.EggHalf(a, cx + Mathf.Cos(ang) * rx, y, k);
            }
        }
    }

    // ====================================================================== 1. 장 · 가루 양념
    internal sealed class BnPasteGame : BnGame
    {
        private static readonly Vector2 GochuAt = new Vector2(232, 146), PowderAt = new Vector2(274, 148), SugarAt = new Vector2(236, 106),
            GarlicAt = new Vector2(272, 106), PepperAt = new Vector2(302, 108);

        public BnPasteGame(KitchenContext k, BnState s) : base(k, s)
        {
            S.Reset();
            Add(new Phase
            {
                Key = "gochu", Label = "고추장 (스푼)", Max = 6, Lo = 3, Hi = 3, Zone = "3스푼", Sound = Sfx.Plop, Act = .55f,
                Set = v => S.Gochu = v, Text = v => $"{v:0}스푼",
                Note = v => v < 3 ? "고추장이 모자라 양념이 묽고 싱거워요" : "고추장이 많아 텁텁하고 짜요"
            });
            Add(new Phase
            {
                Key = "powder", Label = "고춧가루 (스푼)", Max = 6, Lo = 3, Hi = 3, Zone = "3스푼", Sound = Sfx.Salt, Act = .45f,
                Set = v => S.Powder = v, Text = v => $"{v:0}스푼",
                OnTap = () => Toss(BowlC + new Vector2(8, -26), BowlC + new Vector2(4, -2), BnArt.PowderC, 16, 14),
                Note = v => v < 3 ? "고춧가루가 모자라 색이 흐려요" : "고춧가루가 많아 맵고 텁텁해요"
            });
            Add(new Phase
            {
                Key = "sugar", Label = "설탕 (스푼)", Max = 8, Lo = 5, Hi = 5, Zone = "5스푼", Sound = Sfx.Salt, Act = .4f,
                Set = v => S.Sugar = v, Text = v => $"{v:0}스푼",
                OnTap = () => Toss(BowlC + new Vector2(16, -26), BowlC + new Vector2(16, 2), BnArt.SugarC, 12, 10),
                Note = v => v < 5 ? "설탕이 모자라 맵고 시기만 해요" : "설탕이 많아 너무 달아요"
            });
            Add(new Phase
            {
                Key = "garlic", Label = "다진마늘 (스푼)", Max = 3, Lo = 1, Hi = 1, Zone = "1스푼", Sound = Sfx.Plop, Act = .5f,
                Set = v => S.Garlic = v, Text = v => $"{v:0}스푼",
                Note = v => v < 1 ? "마늘을 빠뜨려 맛이 밋밋해요" : "마늘이 많아 아려요"
            });
            Add(new Phase
            {
                Key = "pepper", Label = "후추 톡톡", Max = 5, Lo = 1, Hi = 2, Zone = "1~2번", Sound = Sfx.Salt, Act = .35f,
                Set = v => S.Pepper = v, Text = v => $"{v:0}번",
                OnTap = () => Toss(BowlC + new Vector2(0, -30), BowlC + new Vector2(0, 0), BnArt.PepperC, 8, 26),
                Note = v => v < 1 ? "후추를 빠뜨렸어요" : "후추가 많아 매캐해요"
            });
        }

        protected override string Hint => "고추장 3 → 고춧가루 3 → 설탕 5 → 마늘 1 → 후추 1~2";
        protected override string GoodNote() => "고추장 · 고춧가루 · 설탕 · 마늘을 정량대로 담았어요";

        public override void Skip()
        {
            S.Gochu = S.Powder = 3;
            S.Sugar = 5;
            S.Garlic = S.Pepper = 1;
        }

        public override void Art(PixelCanvas a)
        {
            SauceBowl(a, BowlC.x, BowlC.y, 46, 16, 22);
            GangDoenjangArt.Tub(a, GochuAt.x, GochuAt.y, GangDoenjangArt.Gochu, 1 - S.Gochu * .12f);
            a.Blit(YukjeonArt.Bottle(2), PowderAt.x - 10, PowderAt.y - 14);
            ToastCookieArt.SugarDish(a, SugarAt.x, SugarAt.y, 3 - Mathf.Min(3, S.Sugar * .6f));
            a.Blit(YukjeonArt.Bottle(5), GarlicAt.x - 10, GarlicAt.y - 14);
            if (!(Is("pepper") && Acting))
                a.Blit(PulledPorkArt.Jar(BnArt.PepperC, Hex("#2a2a2a")), PepperAt.x - 7, PepperAt.y - 10);
        }

        public override void ArtTop(PixelCanvas a)
        {
            if (Is("gochu") && Acting)
            {
                float t = T, x = Mathf.Lerp(GochuAt.x, BowlC.x - 16, t), y = Mathf.Lerp(GochuAt.y - 4, BowlC.y - 2, t) - Mathf.Sin(t * Mathf.PI) * 26;
                GangDoenjangArt.WoodSpoon(a, x, y);
                GangDoenjangArt.Dollop(a, x, y - 1, BnArt.PasteC, 1, .7f);
            }

            if ((Is("powder") || Is("sugar") || Is("garlic")) && Acting)
            {
                Vector2 from = Is("powder") ? PowderAt : Is("sugar") ? SugarAt : GarlicAt;
                Color32 col = Is("powder") ? BnArt.PowderC : Is("sugar") ? BnArt.SugarC : BnArt.GarlicC;
                float t = T, k = Mathf.Min(1, t * 1.6f);
                float x = Mathf.Lerp(from.x, BowlC.x + (Is("sugar") ? 16 : 4), k), y = Mathf.Lerp(from.y - 6, BowlC.y - 26, k);
                DongpoArt.Spoon(a, x, y, col, t > .6f ? (t - .6f) * 2.5f : 0, Is("sugar"));
            }

            if (Is("pepper") && Acting)
            {
                float t = T;
                a.BlitRotated(PulledPorkArt.Jar(BnArt.PepperC, Hex("#2a2a2a")), BowlC.x + 2, BowlC.y - 40 + Mathf.Sin(t * Mathf.PI * 2) * 3, 2.6f, -7, -10);
            }

            if (Done || Acting)
                return;
            if (Is("gochu") && S.Gochu < 3)
                Arrow(a, GochuAt.x, GochuAt.y - 14);
            else if (Is("powder") && S.Powder < 3)
                Arrow(a, PowderAt.x, PowderAt.y - 18);
            else if (Is("sugar") && S.Sugar < 5)
                Arrow(a, SugarAt.x, SugarAt.y - 12);
            else if (Is("garlic") && S.Garlic < 1)
                Arrow(a, GarlicAt.x, GarlicAt.y - 18);
            else if (Is("pepper") && S.Pepper < 1)
                Arrow(a, PepperAt.x, PepperAt.y - 14);
        }
    }

    // ====================================================================== 2. 액체 양념 · 섞기
    internal sealed class BnLiquidGame : BnGame
    {
        private static readonly Vector2 VinegarAt = new Vector2(220, 104), SoyAt = new Vector2(244, 104), WorceAt = new Vector2(266, 106),
            CiderAt = new Vector2(290, 104), KimchiAt = new Vector2(232, 150), SesameAt = new Vector2(274, 150);

        private float swirl;

        public BnLiquidGame(KitchenContext k, BnState s) : base(k, s)
        {
            Before(S, 2);
            S.Vinegar = S.Soy = S.Worce = S.Cider = S.KimchiJ = S.Sesame = S.Mixed = 0;
            Liquid("vinegar", "식초", 2, 4, v => S.Vinegar = v, "새콤한 맛이 안 나요", "식초가 많아 시큼해요");
            Liquid("soy", "진간장", 2, 4, v => S.Soy = v, "간이 싱거워요", "간장이 많아 짜고 색이 탁해요");
            Add(new Phase
            {
                Key = "worce", Label = "우스터소스 (반 스푼)", Max = 3, Lo = 1, Hi = 1, Zone = "반 스푼", Sound = Sfx.Drip, Act = .45f,
                Set = v => S.Worce = v, Text = v => $"{v * .5f:0.#}스푼",
                Note = v => v < 1 ? "우스터를 빠뜨려 감칠맛이 비어요" : "우스터가 많아 향이 튀어요"
            });
            Liquid("cider", "사이다", 2, 4, v => S.Cider = v, "사이다가 모자라 양념이 뻑뻑해요", "사이다가 많아 묽고 달아요");
            Liquid("kimchi", "김치국물", 3, 5, v => S.KimchiJ = v, "김치국물이 모자라 감칠맛이 덜해요", "김치국물이 많아 짜고 묽어요");
            Liquid("sesame", "참기름", 2, 4, v => S.Sesame = v, "참기름이 모자라 고소함이 없어요", "참기름이 많아 느끼해요");
            Add(new Phase
            {
                Key = "mix", Label = "섞기", Max = 12, Lo = 5, Hi = 12, Zone = "5번 이상", Sound = Sfx.Stir, Act = .45f,
                Set = v => S.Mixed = v, Text = v => $"{v:0}번 · " + (v >= 5 ? "윤기 나게 섞였어요" : v >= 2 ? "설탕 알갱이가 보여요" : "따로 놀아요"),
                OnTap = () => swirl += 1.3f,
                Note = v => "덜 섞여 설탕이 씹히고 고추장이 뭉쳐 있어요"
            });
        }

        private void Liquid(string key, string name, int lo, int max, Action<float> set, string under, string over) =>
            Add(new Phase
            {
                Key = key, Label = $"{name} (스푼)", Max = max, Lo = lo, Hi = lo, Zone = $"{lo}스푼", Sound = Sfx.Drip, Act = .45f,
                Set = set, Text = v => $"{v:0}스푼", Note = v => v < lo ? under : over
            });

        protected override string Hint => "식초 2 → 간장 2 → 우스터 반 → 사이다 2 → 김치국물 3 → 참기름 2 → 5번 이상 섞기";
        protected override string GoodNote() => $"액체 양념을 정량대로 넣고 {S.Mixed:0}번 섞어 양념장을 만들었어요";

        public override void Skip()
        {
            S.Vinegar = S.Soy = S.Cider = S.Sesame = 2;
            S.Worce = 1;
            S.KimchiJ = 3;
            S.Mixed = 6;
        }

        public override void Art(PixelCanvas a)
        {
            SauceBowl(a, BowlC.x, BowlC.y, 46, 16, 22, swirl + (Is("mix") && Acting ? T * 1.3f : 0));
            a.Blit(YukjeonArt.Bottle(0), VinegarAt.x - 6, VinegarAt.y - 26);
            a.Blit(YukjeonArt.Bottle(7), SoyAt.x - 6, SoyAt.y - 26);
            a.Blit(BnArt.Worce, WorceAt.x - 5, WorceAt.y - 20);
            a.Blit(BnArt.Cider, CiderAt.x - 6, CiderAt.y - 26);
            BnArt.KimchiDish(a, KimchiAt.x, KimchiAt.y, 1 - S.KimchiJ * .2f);
            a.Blit(YukjeonArt.Bottle(1), SesameAt.x - 6, SesameAt.y - 26);
        }

        public override void ArtTop(PixelCanvas a)
        {
            string[] keys = { "vinegar", "soy", "worce", "cider", "kimchi", "sesame" };
            Vector2[] at = { VinegarAt, SoyAt, WorceAt, CiderAt, KimchiAt, SesameAt };
            Color32[] col = { BnArt.VinegarC, BnArt.SoyC, BnArt.WorceC, BnArt.CiderC, BnArt.KimchiC, BnArt.SesameC };
            for (int i = 0; i < keys.Length; i++)
                if (Is(keys[i]) && Acting)
                {
                    float t = T, k = Mathf.Min(1, t * 1.6f);
                    float x = Mathf.Lerp(at[i].x, BowlC.x + 4, k), y = Mathf.Lerp(at[i].y - (i == 4 ? 4 : 30), BowlC.y - 26, k) - Mathf.Sin(k * Mathf.PI) * 10;
                    DongpoArt.Spoon(a, x, y, col[i], t > .6f ? (t - .6f) * 2.5f : 0);
                    if (t > .7f)
                        for (float yy = BowlC.y - 24; yy < BowlC.y; yy++)
                            a.Blend(Mathf.RoundToInt(BowlC.x + 2), Mathf.RoundToInt(yy), col[i], .8f);
                }

            if (Is("mix") && Acting)
            {
                float ang = (swirl + T * 1.3f) * 2.4f;
                GangDoenjangArt.WoodSpoon(a, BowlC.x + Mathf.Cos(ang) * 22, BowlC.y + Mathf.Sin(ang) * 6, .3f);
            }
            else if (Is("mix") && !Done)
                GangDoenjangArt.WoodSpoon(a, BowlC.x + 22, BowlC.y - 2, .3f);

            if (Done || Acting)
                return;
            for (int i = 0; i < keys.Length; i++)
                if (Is(keys[i]) && V(keys[i]) < Get(keys[i]).Lo)
                    Arrow(a, at[i].x, at[i].y - (i == 4 ? 12 : i == 2 ? 24 : 30));
        }
    }

    // ====================================================================== 3. 소면 삶기
    internal sealed class BnBoilGame : BnGame
    {
        private static readonly Vector2 PotC = new Vector2(146, 98), ClockAt = new Vector2(36, 82), KnobAt = new Vector2(36, 150), PlateAt = new Vector2(266, 140);
        private const float Rx = 58, Ry = 20, Depth = 34;

        public BnBoilGame(KitchenContext k, BnState s) : base(k, s)
        {
            Before(S, 3);
            S.Noodle = S.Loosen = S.BoilMin = 0;
            Add(new Phase
            {
                Key = "noodle", Label = "소면 넣기 (묶음)", Max = 5, Lo = 3, Hi = 3, Zone = "3인분", Sound = Sfx.Plop, Act = .6f,
                Set = v => S.Noodle = v, Text = v => $"{v:0}묶음",
                OnTap = () => Toss(PotC + new Vector2(0, -6), PotC + new Vector2(0, 4), BnArt.WaterC, 10, 40),
                Note = v => v < 3 ? "소면이 모자라 양념이 남아요" : "소면이 많아 양념이 모자라요"
            });
            Add(new Phase
            {
                Key = "loosen", Label = "젓가락으로 풀기", Max = 8, Lo = 2, Hi = 4, Zone = "2~4번", Sound = Sfx.Stir, Act = .45f,
                Set = v => S.Loosen = v, Text = v => $"{v:0}번 · " + (v < 2 ? "면끼리 붙어 있어요" : v <= 4 ? "한 가닥씩 풀렸어요" : "너무 저어 면이 끊겨요"),
                Note = v => v < 2 ? "덜 풀어 면이 덩어리로 붙었어요" : "너무 휘저어 면이 끊어졌어요"
            });
            Add(new Phase
            {
                Key = "boil", Label = "삶기", Kind = PhaseKind.Timed, Max = 5, Lo = 2.75f, Hi = 3.25f, Rate = .3f, Zone = "3분", Sound = Sfx.Tick,
                Weight = 2, Shout = "딱 3분!", Set = v => S.BoilMin = v,
                Text = v => RmState.Mmss(v) + " · " + (v > 3.25f ? "퍼지기 시작해요" : v >= 2.75f ? "심 없이 탱탱해요" : v > 1.5f ? "가운데 심이 하얘요" : "아직 뻣뻣해요"),
                Note = v => v < 2.75f ? "덜 삶아 가운데 심이 씹혀요" : "너무 삶아 면이 퍼졌어요"
            });
        }

        protected override string Hint => "소면 3 → 2~4번 젓기 → 3분에 누르기";
        protected override string GoodNote() => $"소면 3묶음을 풀어 {RmState.Mmss(S.BoilMin)} 삶았어요";

        public override void Skip()
        {
            S.Noodle = S.Loosen = 3;
            S.BoilMin = 3;
        }

        public override void Art(PixelCanvas a)
        {
            float boil = 1;
            PuddingArt.Burner(a, PotC.x, PotC.y + Depth - 10, Rx - 8, Ry - 4, true, K.Time);
            SuArt.Pot(a, PotC.x, PotC.y, Rx, Ry, Depth, c =>
            {
                float lrx = Rx - 6, lry = Ry - 5, ly = PotC.y + 2;
                // Boiling water going cloudy with starch the longer the noodles cook.
                Color32 water = Mix(Hex("#8aa8b8"), Hex("#c8ccc4"), C01(S.BoilMin / 3f) * .5f * C01(S.Noodle));
                for (int y = Mathf.FloorToInt(ly - lry); y <= ly + lry; y++)
                for (int x = Mathf.FloorToInt(PotC.x - lrx); x <= PotC.x + lrx; x++)
                {
                    float e = Sq((x + .5f - PotC.x) / lrx) + Sq((y + .5f - ly) / lry);
                    if (e <= 1)
                        c.Blend(x, y, Shade(water, .62f - e * .12f + (y < ly - lry * .4f ? .1f : 0), x, y), .9f);
                }

                float soft = Mathf.Max(S.Soft, S.Loosen * .12f + (S.Noodle > 0 ? .05f : 0));
                BnArt.InPot(c, PotC.x, ly, lrx, lry, S.Noodle - (Is("noodle") && Acting ? Mathf.Max(0, 1 - T * 1.5f) : 0), soft, S.Loosen, K.Time);
                GangDoenjangArt.Bubbles(c, PotC.x, ly, lrx, lry, boil, 0, water, K.Time);
                // Starch foam rising round the rim as it nears the time.
                float foam = C01((S.BoilMin - 1.8f) / 1.2f) * C01(S.Noodle);
                for (int i = 0; i < 22 * foam; i++)
                {
                    float ang = Hash(i, 81) * 6.28f, d = .84f + Hash(83, i) * .16f;
                    float x = PotC.x + Mathf.Cos(ang) * lrx * d, y = ly + Mathf.Sin(ang) * lry * d + Mathf.Sin(K.Time * 5 + i) * .5f;
                    c.Ellipse(x, y, 1.6f + Hash(i, 85), 1.1f, Hex("#fbfaf4"));
                }
            });
            JokbalTacoArt.Steam(a, PotC.x - 10, PotC.y - 24, 60, boil, K.Time);
            KimchiJeonArt.Knob(a, KnobAt.x, KnobAt.y, 4);
            if (Reached("boil"))
                TacoGame.Clock(a, ClockAt.x, ClockAt.y, S.BoilMin);
            EggplantArt.Plate(a, PlateAt.x, PlateAt.y, 30, 11);
            int left = 3 - Mathf.Clamp(Mathf.RoundToInt(S.Noodle), 0, 3);
            for (int i = 0; i < left; i++)
                BnArt.Bundle(a, PlateAt.x - 2 + (i % 2) * 4, PlateAt.y + 2 - i * 5, 44, i);
        }

        public override void ArtTop(PixelCanvas a)
        {
            if (Is("noodle") && Acting)
            {
                float t = Mathf.Min(1, T * 1.5f), x = Mathf.Lerp(PlateAt.x, PotC.x, t), y = Mathf.Lerp(PlateAt.y - 8, PotC.y - 20, t) - Mathf.Sin(t * Mathf.PI) * 24;
                if (T < .67f)
                    BnArt.Bundle(a, x, y, 44, 7);
            }

            if (Is("loosen") && !Done)
            {
                float dip = Acting ? Mathf.Sin(T * Mathf.PI) : 0, sway = Acting ? Mathf.Sin(T * Mathf.PI * 2) * 10 : 0;
                RamenArt.Chopsticks(a, PotC.x + 34 + sway, PotC.y - 54, PotC.x + 6 + sway, PotC.y - 10 + dip * 10);
            }

            if (Done || Acting)
                return;
            if (Is("noodle") && S.Noodle < 3)
                Arrow(a, PlateAt.x, PlateAt.y - 20);
            else if (Is("loosen") && S.Loosen < 2)
                Arrow(a, PotC.x + 8, PotC.y - 30);
        }

        private static float C01(float v) => Mathf.Clamp01(v);
    }

    // ====================================================================== 4. 헹구기 · 물기 빼기
    internal sealed class BnRinseGame : BnGame
    {
        private static readonly Vector2 SinkC = new Vector2(150, 118), ColC = new Vector2(150, 106);

        public BnRinseGame(KitchenContext k, BnState s) : base(k, s)
        {
            Before(S, 4);
            S.Dumped = S.Rinse = S.Shake = 0;
            Add(new Phase
            {
                Key = "dump", Label = "체에 쏟기", Kind = PhaseKind.Anim, Dur = 1.1f, Graded = false,
                Set = v => S.Dumped = v, Text = v => v < 1 ? "쏟는 중" : "쏟았어요"
            });
            Add(new Phase
            {
                Key = "rinse", Label = "찬물에 비벼 헹구기", Kind = PhaseKind.Timed, Max = 70, Lo = 20, Hi = 45, Rate = 6, Zone = "20~45초",
                Sound = Sfx.Pour, Weight = 2, Shout = "뽀득해요!", Set = v => S.Rinse = v,
                Text = v => $"{v:0}초 · " + (v < 10 ? "아직 따끈하고 미끈해요" : v < 20 ? "미지근하고 미끈거려요" : v <= 45 ? "차갑고 뽀득뽀득해요" : "물을 먹어 면이 불어요"),
                Note = v => v < 20 ? "덜 헹궈 전분기에 면이 끈적하고 미지근해요" : "너무 오래 헹궈 면이 물을 먹었어요"
            });
            Add(new Phase
            {
                Key = "shake", Label = "물기 털기", Max = 5, Lo = 2, Hi = 3, Zone = "2~3번", Sound = Sfx.Tap, Act = .4f,
                Set = v => S.Shake = v, Text = v => $"{v:0}번 · " + (v < 2 ? "물이 뚝뚝 떨어져요" : v <= 3 ? "물기가 빠졌어요" : "면이 말라붙어요"),
                OnTap = () => Toss(ColC + new Vector2(0, 22), ColC + new Vector2(0, 34), BnArt.WaterC, 8, 40),
                Note = v => v < 2 ? "물기가 남아 양념이 묽어져요" : "너무 털어 면이 마르고 끊겼어요"
            });
        }

        protected override string Hint => "20~45초 헹구고 누르기 → 2~3번 털기";
        protected override string GoodNote() => $"찬물에 {S.Rinse:0}초 비벼 헹궈 탱탱해졌어요";

        public override void Skip()
        {
            S.Dumped = 1;
            S.Rinse = 30;
            S.Shake = 2;
        }

        public override void Art(PixelCanvas a)
        {
            BnArt.Sink(a, SinkC.x, SinkC.y, 176, 84);
            // Cloudy starch water pooling in the sink until it has been rinsed clean.
            float cloud = S.Dumped >= 1 ? 1 - C01(S.Rinse / 30f) * .7f : 0;
            if (cloud > 0)
                a.Ellipse(SinkC.x, SinkC.y + 22, 50, 7, Rgba(236, 232, 220, .35f * cloud));
            float shake = Is("shake") && Acting ? -Mathf.Abs(Mathf.Sin(T * Mathf.PI * 2)) * 6 : 0;
            bool show = S.Dumped >= .55f;
            MashArt.Colander(a, ColC.x, ColC.y + shake, 42, 13, 16, c =>
            {
                if (!show)
                    return;
                Color32 col = Mix(BnArt.NoodleC, Hex("#e8e4d8"), C01(1 - S.Rinse / 20f) * .5f);
                BnArt.Tangle(c, ColC.x, ColC.y + 1 + shake, 34, 9, 34, Mathf.RoundToInt(S.Rinse / 6) + 1, i => col, 5, S.Rinse >= 20 ? .6f : 0);
            });
            bool running = Is("rinse") && !Done;
            BnArt.Faucet(a, SinkC.x - 2, SinkC.y - 38, ColC.y - 2, running, K.Time);
            // Hot noodles steam until the cold water has run over them for a while.
            if (S.Dumped > 0 && S.Rinse < 15)
                JokbalTacoArt.Steam(a, ColC.x - 10, ColC.y - 20, 50, 1 - S.Rinse / 15f, K.Time);
        }

        public override void ArtTop(PixelCanvas a)
        {
            if (Is("dump"))
            {
                // The noodles drop from the pot into the colander in a steaming rope.
                float t = S.Dumped;
                if (t < .6f)
                {
                    float y = Mathf.Lerp(ColC.y - 60, ColC.y - 4, t / .6f);
                    BnArt.Tangle(a, ColC.x + 10, y, 16, 10, 16, 2, i => BnArt.NoodleC);
                }
            }

            if (Is("rinse") && !Done)
            {
                float rub = Mathf.Sin(K.Time * 9) * 6;
                a.Blit(HandDown, ColC.x - 22 + rub, ColC.y - 18);
                for (int i = 0; i < 3; i++)
                    a.Blend(Mathf.RoundToInt(ColC.x - 10 + rub + i * 6), Mathf.RoundToInt(ColC.y - 4 + (i % 2)), Hex("#ffffff"), .8f);
            }

            if (Done || Acting)
                return;
            if (Is("shake") && S.Shake < 2)
                Arrow(a, ColC.x + 46, ColC.y - 10);
        }

        private static float C01(float v) => Mathf.Clamp01(v);
    }

    // ====================================================================== 5. 오이 · 달걀
    internal sealed class BnGarnishGame : BnGame
    {
        private static readonly Vector2 BoardAt = new Vector2(20, 88), EggPlateAt = new Vector2(266, 124);

        public BnGarnishGame(KitchenContext k, BnState s) : base(k, s)
        {
            Before(S, 5);
            S.Cuke = S.Eggs = 0;
            Add(new Phase
            {
                Key = "cuke", Label = "오이 채 썰기", Max = 16, Lo = 8, Hi = 12, Zone = "8~12번", Sound = Sfx.Tap, Act = .28f,
                Set = v => S.Cuke = v, Text = v => $"{v:0}번 · " + (v < 8 ? "채가 굵어요" : v <= 12 ? "가늘게 채 썰렸어요" : "너무 잘아 물러져요"),
                Note = v => v < 8 ? "채가 굵어 면과 따로 놀아요" : "너무 잘게 썰어 오이가 물러요"
            });
            Add(new Phase
            {
                Key = "egg", Label = "달걀 반 자르기", Max = 3, Lo = 3, Hi = 3, Zone = "3개", Sound = Sfx.Tap, Act = .45f,
                Set = v => S.Eggs = v, Text = v => $"{v:0}개 · {v * 2:0}쪽",
                Note = v => "달걀을 다 자르지 않아 모자라요"
            });
        }

        protected override string Hint => "오이 8~12번 → 달걀 3개";
        protected override string GoodNote() => $"오이를 {S.Cuke:0}번 칼질해 채 썰고 달걀 3개를 반으로 갈랐어요";

        public override void Skip()
        {
            S.Cuke = 10;
            S.Eggs = 3;
        }

        private float CutX => 136 - 84 * C01(S.Cuke / 12f);

        public override void Art(PixelCanvas a)
        {
            Board(a, BoardAt.x, BoardAt.y);
            float cut = C01(S.Cuke / 12f);
            if (cut < .98f)
                MashArt.Cucumber(a, 48, 136, 108, 8, cut);
            BnArt.Julienne(a, 166, 114, Mathf.RoundToInt(S.Cuke * 3.5f), 1, .7f + C01(S.Cuke / 12f) * .6f);
            EggplantArt.Plate(a, EggPlateAt.x, EggPlateAt.y, 28, 11);
            int done = Mathf.Clamp(Mathf.RoundToInt(S.Eggs), 0, 3);
            for (int i = done; i < 3; i++)
                BnArt.Egg(a, EggPlateAt.x - 12 + i * 12, EggPlateAt.y - 1 + (i % 2), i);
            for (int i = 0; i < done; i++)
            {
                BnArt.EggHalf(a, 56 + i * 36, 144, 1.3f);
                BnArt.EggHalf(a, 72 + i * 36, 146, 1.3f);
            }
        }

        public override void ArtTop(PixelCanvas a)
        {
            if (Is("cuke") && !Done)
            {
                float lift = Acting ? Mathf.Sin(T * Mathf.PI) * 8 : 10;
                Knife(a, CutX + 2, 112 - lift);
            }

            if (Is("egg") && Acting)
            {
                int i = Mathf.Clamp(Mathf.RoundToInt(S.Eggs) - 1, 0, 2);
                float t = T;
                if (t < .5f)
                    BnArt.Egg(a, Mathf.Lerp(EggPlateAt.x - 12 + i * 12, 64 + i * 36, t * 2), Mathf.Lerp(EggPlateAt.y, 144, t * 2) - Mathf.Sin(t * 2 * Mathf.PI) * 16, i);
                else
                    Knife(a, 64 + i * 36, 150 - Mathf.Sin((t - .5f) * 2 * Mathf.PI) * 6);
            }

            if (Done || Acting)
                return;
            if (Is("egg") && S.Eggs < 3)
                Arrow(a, EggPlateAt.x, EggPlateAt.y - 14);
        }

        private static float C01(float v) => Mathf.Clamp01(v);
    }

    // ====================================================================== 6. 버무리기 · 올리기
    internal sealed class BnTossGame : BnGame
    {
        private static readonly Vector2 PanC = new Vector2(126, 100), SauceAt = new Vector2(272, 96), CukeAt = new Vector2(246, 150), EggAt = new Vector2(294, 150);

        public BnTossGame(KitchenContext k, BnState s) : base(k, s)
        {
            Before(S, 6);
            S.Sauce = S.Toss = S.CukeOn = S.EggOn = 0;
            Add(new Phase
            {
                Key = "sauce", Label = "양념장 넣기", Max = 3, Lo = 3, Hi = 3, Zone = "3번에 전부", Sound = Sfx.Plop, Act = .55f,
                Set = v => S.Sauce = v, Text = v => $"{v:0}/3",
                Note = v => "양념장을 덜 넣어 싱겁고 하얘요"
            });
            Add(new Phase
            {
                Key = "toss", Label = "버무리기", Max = 14, Lo = 6, Hi = 10, Zone = "6~10번", Sound = Sfx.Stir, Act = .4f,
                Set = v => S.Toss = v, Text = v => $"{v:0}번 · " + (v < 6 ? "흰 면이 보여요" : v <= 10 ? "골고루 발갛게 뱄어요" : "너무 주물러 면이 불어요"),
                Note = v => v < 6 ? "덜 버무려 흰 면이 남았어요" : "너무 오래 주물러 면이 불었어요"
            });
            Add(new Phase
            {
                Key = "cuke", Label = "오이채 올리기", Max = 3, Lo = 1, Hi = 1, Zone = "한 줌", Sound = Sfx.Plop, Act = .5f,
                Set = v => S.CukeOn = v, Text = v => v <= 0 ? "아직" : "올렸어요",
                Note = v => v < 1 ? "오이를 빠뜨렸어요" : "오이를 너무 많이 올렸어요"
            });
            Add(new Phase
            {
                Key = "egg", Label = "달걀 올리기", Max = 2, Lo = 1, Hi = 1, Zone = "6쪽", Sound = Sfx.Plop, Act = .5f,
                Set = v => S.EggOn = v, Text = v => v <= 0 ? "아직" : "올렸어요",
                Note = v => v < 1 ? "달걀을 빠뜨렸어요" : "달걀은 한 번이면 돼요"
            });
        }

        protected override string Hint => "양념장 3 → 6~10번 버무리기 → 오이 1 → 달걀 1";
        protected override string GoodNote() => $"양념장을 다 넣고 {S.Toss:0}번 버무려 오이와 달걀을 올렸어요";

        public override void Skip()
        {
            S.Sauce = 3;
            S.Toss = 8;
            S.CukeOn = S.EggOn = 1;
        }

        public override void Art(PixelCanvas a)
        {
            float shake = Is("toss") && Acting ? Mathf.Sin(T * Mathf.PI * 2) * 1.5f : 0;
            SteelBowl(a, PanC.x, PanC.y, 76, 25, 24, c =>
            {
                Noodles(c, S, PanC.x, PanC.y + 3, 56, 16, 12, shake);
                // Spoonfuls of sauce sitting on the noodles until they are tossed in.
                float keep = 1 - Mathf.Clamp01(S.Toss / 5f);
                for (int i = 0; i < S.Sauce * 3 && keep > 0; i++)
                    GangDoenjangArt.Dollop(c, PanC.x - 16 + (i / 3) * 16 + (i % 3 - 1) * 4, PanC.y - 4 + (i % 3) * 2 + shake, BnArt.SauceColor(S), keep, 1.2f);
                if (S.EggOn > 0)
                    EggRing(c, PanC.x, PanC.y - 5, 6, 28, 8, 1.35f, true);
                if (S.CukeOn > 0)
                    BnArt.Julienne(c, PanC.x + 1, PanC.y - 5, 52, 1, 1);
                if (S.EggOn > 0)
                    EggRing(c, PanC.x, PanC.y - 5, 6, 28, 8, 1.35f, false);
            });
            SteelBowl(a, SauceAt.x, SauceAt.y, 24, 9, 12, c =>
            {
                float left = 1 - S.Sauce / 3f;
                if (left > 0)
                {
                    Color32 red = BnArt.SauceColor(S);
                    for (int y = Mathf.FloorToInt(SauceAt.y - 5 * left - 1); y <= SauceAt.y + 5; y++)
                    for (int x = Mathf.FloorToInt(SauceAt.x - 18); x <= SauceAt.x + 18; x++)
                    {
                        float e = Sq((x + .5f - SauceAt.x) / (16 * (.5f + .5f * left))) + Sq((y + .5f - SauceAt.y - 1) / (5.5f * (.5f + .5f * left)));
                        if (e <= 1)
                            c.Blend(x, y, Shade(red, .8f - e * .15f + (y < SauceAt.y - 2 ? .1f : 0), x, y));
                    }
                }
            });
            EggplantArt.Plate(a, CukeAt.x, CukeAt.y, 18, 8);
            if (S.CukeOn <= 0)
                BnArt.Julienne(a, CukeAt.x, CukeAt.y - 1, 26, 1, .8f);
            EggplantArt.Plate(a, EggAt.x, EggAt.y, 18, 8);
            if (S.EggOn <= 0)
                for (int i = 0; i < 6; i++)
                    BnArt.EggHalf(a, EggAt.x - 9 + (i % 3) * 9, EggAt.y - 2 + (i / 3) * 4, .85f);
        }

        public override void ArtTop(PixelCanvas a)
        {
            if (Is("sauce") && Acting)
            {
                float t = T, x = Mathf.Lerp(SauceAt.x, PanC.x, t), y = Mathf.Lerp(SauceAt.y - 6, PanC.y - 20, t) - Mathf.Sin(t * Mathf.PI) * 20;
                DongpoArt.Spoon(a, x, y, BnArt.SauceColor(S), t > .7f ? (t - .7f) * 3 : 0);
            }

            if (Is("toss") && Acting)
            {
                float t = T, ang = t * Mathf.PI * 2;
                a.Blit(HandDown, PanC.x - 20 + Mathf.Cos(ang) * 16, PanC.y - 22 + Mathf.Sin(ang) * 5);
            }

            if ((Is("cuke") || Is("egg")) && Acting)
            {
                bool cuke = Is("cuke");
                Vector2 from = cuke ? CukeAt : EggAt;
                float t = T, x = Mathf.Lerp(from.x, PanC.x, t), y = Mathf.Lerp(from.y - 4, PanC.y - 8, t) - Mathf.Sin(t * Mathf.PI) * 26;
                if (cuke)
                    BnArt.Julienne(a, x, y, 20, 1, .7f);
                else
                    for (int i = 0; i < 3; i++)
                        BnArt.EggHalf(a, x - 8 + i * 8, y, .85f);
            }

            if (Done || Acting)
                return;
            if (Is("sauce") && S.Sauce < 3)
                Arrow(a, SauceAt.x, SauceAt.y - 14);
            else if (Is("cuke") && S.CukeOn < 1)
                Arrow(a, CukeAt.x, CukeAt.y - 12);
            else if (Is("egg") && S.EggOn < 1)
                Arrow(a, EggAt.x, EggAt.y - 12);
        }
    }
}
