using System;
using UnityEngine;
using static FantasyClinaryArk.Px;

namespace FantasyClinaryArk
{
    /// <summary>
    /// One A24 짜장면 feat. 짜왕 (하츠 레시피). The source gives 짜왕 1봉, 양파 1/2개, 대파, 돼지고기 100g, 양배추 한 줌,
    /// 식용유 1큰술, 물 400ml, 계란후라이 (선택), and the order: cut the vegetables and pork bite-size, brown the pork first
    /// in the oil, 대파 · 양파 · 양배추 on a high flame for 불맛, 400ml of water and, once it boils, the noodles and the
    /// 건더기스프, pour off the water leaving a little once the noodles come loose, the 짜장스프 and 향미유 fried quickly on
    /// a high flame to coat the noodles, onto a plate with a fried egg. Decided here: 양파 1.5cm 네모 = 6~8번 칼질, 대파 1/2대
    /// = 3~5번, 양배추 한 줌 = 4~6번, 돼지고기 깍둑 = 5~7번, 돼지고기 노릇하게 2~3분, '충분히 볶아' = 센불 웍질 8~12번, 물
    /// 380~420ml, 끓어오르기 1분 30초~2분, 면 풀기 3~5번, '물을 조금 남기고' = 50~100ml, 소스 입히기 5~8번, 계란후라이는
    /// 올리는 쪽으로(반숙 1분 30초~2분).
    /// </summary>
    internal sealed class JwState
    {
        public float Onion = 7, Pa = 4, Cabbage = 5, Pork = 6;
        public float Oil = 1, PorkIn = 1, PorkMin = 2.5f;
        public float Veg = 3, Wok = 10;
        public float Water = 400, BoilMin = 1.75f, Noodle = 1, Flakes = 1;
        public float Loosen = 4, Poured = 245;
        public float Soup = 1, OilPack = 1, Coat = 6;
        public float Plated = 1, Egg = 1, EggMin = 1.75f, EggOn = 1;
        public Action Changed;

        private static float C01(float v) => Mathf.Clamp01(v);

        /// <summary>The water left in the pan after the noodles drank some and it boiled; less whatever was poured off.</summary>
        public float Left => Mathf.Max(0, Water - 80 - BoilMin * 12 - Poured);

        public float PorkBrown => C01(PorkMin / 2.5f) + C01((PorkMin - 3.2f) / 2) * .6f;
        public float VegFry => Veg > 0 ? C01(Wok / 10f) : 0;
        public float Loose => Noodle > 0 ? C01(Loosen / 4f) : 0;
        public float Coated => Soup > 0 ? C01(Coat / 5f) : 0;

        public static string LeftOf(float ml) => ml > 100 ? "물이 흥건해요" : ml >= 50 ? "자작하게 남았어요" : ml > 20 ? "물이 거의 없어요" : "바짝 말랐어요";

        public void Reset()
        {
            Onion = Pa = Cabbage = Pork = Oil = PorkIn = PorkMin = Veg = Wok = Water = BoilMin = Noodle = Flakes = 0;
            Loosen = Poured = Soup = OilPack = Coat = Plated = Egg = EggMin = EggOn = 0;
            Changed?.Invoke();
        }

        /// <summary>The result card's one line: the few amounts that make this dish. It has to fit the card (the sim measures it).</summary>
        public string Summary() =>
            $"고기 {RmState.Mmss(PorkMin)} · 웍질 {Wok:0}번 · 남긴 물 {Left:0}ml · 계란 {(EggOn > 0 ? "반숙" : "없음")}";
    }

    internal static class Jjajang
    {
        public static PotatoKitchen.CustomCourse Course(Recipe recipe)
        {
            var s = new JwState();
            var course = new PotatoKitchen.CustomCourse
            {
                Dish = "짜장면",
                Stage = recipe.Id,
                FinishLabel = "완성된 짜장면 보기",
                GoodLine = "불맛 나는 채소에 윤기 흐르는 짜장이 면에 착! 반숙 노른자 터뜨려 비비면 끝이야!",
                BadLine = "음… 짜장이 묽거나 뻑뻑해. 물은 자작하게 남기고, 센불에서 빠르게 볶아!",
            };
            s.Changed = () => course.Measure = s.Summary();
            course.Reset = s.Reset;
            course.DrawResult = (art, k) =>
            {
                JwGame.Served(art, s, 160, 112, k.Time);
                k.Parts.Draw(art);
            };
            course.Steps = new[]
            {
                new PotatoKitchen.StepDef
                {
                    Name = "양파 · 대파 · 양배추 · 고기 썰기", Time = 60, Demo = PotatoKitchen.Demo.Tap,
                    Make = k => new JwCutGame(k, s),
                    Desc = "먹기 좋은 크기로 썰어요. 양파 1/2개는 1.5cm 네모로 6~8번, 대파는 3~5번, 양배추 한 줌은 4~6번, 돼지고기 100g은 깍둑 5~7번 칼질해요.",
                    Hint = "양파 6~8 → 대파 3~5 → 양배추 4~6 → 고기 5~7", Clue = "원문 1 · 양파, 대파, 양배추와 돼지고기를 먹기 좋은 크기로"
                },
                new PotatoKitchen.StepDef
                {
                    Name = "돼지고기 먼저 노릇하게", Time = 40, Stove = true, Demo = PotatoKitchen.Demo.Tap,
                    Make = k => new JwPorkGame(k, s),
                    Desc = "팬에 식용유 1큰술을 두르고 돼지고기를 넣어요. 겉이 노릇해질 때까지(2~3분) 볶다가 눌러요.",
                    Hint = "기름 1 → 고기 1 → 2~3분에 누르기", Clue = "원문 2 · 돼지고기를 먼저 노릇하게"
                },
                new PotatoKitchen.StepDef
                {
                    Name = "채소 넣고 센불로 불맛", Time = 45, Stove = true, Demo = PotatoKitchen.Demo.Tap,
                    Make = k => new JwWokGame(k, s),
                    Desc = "대파, 양파, 양배추를 차례로 넣어요. 센불에서 팬을 8~12번 휘둘러 볶아 불맛을 내요. 양파가 투명해지고 가장자리가 그을려요.",
                    Hint = "대파 → 양파 → 양배추 → 8~12번 볶기", Clue = "원문 3 · 센불에서 충분히 볶아 불맛"
                },
                new PotatoKitchen.StepDef
                {
                    Name = "물 400ml 붓기", Time = 30, Stove = true, Demo = PotatoKitchen.Demo.Hold,
                    Make = k => new JwWaterGame(k, s),
                    Desc = "볶은 채소 위로, 누르고 있는 동안 계량컵으로 물을 부어요. 400ml(380~420ml)에서 떼요.",
                    Hint = "누르고 붓기 → 400ml에서 떼기", Clue = "원문 4 · 물 400ml를 붓고"
                },
                new PotatoKitchen.StepDef
                {
                    Name = "끓으면 면 · 건더기, 면 풀기", Time = 50, Stove = true, Demo = PotatoKitchen.Demo.Tap,
                    Make = k => new JwBoilGame(k, s),
                    Desc = "팔팔 끓어오르면(1분 30초~2분) 눌러요. 짜왕 면과 건더기스프를 넣고, 젓가락으로 3~5번 저어 면을 풀어요.",
                    Hint = "끓으면 누르기 → 면 1 → 건더기 1 → 3~5번 풀기", Clue = "원문 4~5 · 끓으면 면과 건더기스프, 면이 풀리면"
                },
                new PotatoKitchen.StepDef
                {
                    Name = "물 조금 남기고 따라내기", Time = 30, Stove = true, Demo = PotatoKitchen.Demo.Hold,
                    Make = k => new JwPourGame(k, s),
                    Desc = "누르고 있는 동안 팬을 기울여 물을 따라내요. 3~6큰술(50~100ml)만 남았을 때 떼요.",
                    Hint = "누르고 따라내기 → 50~100ml 남기고 떼기", Clue = "원문 5 · 물을 조금 남기고 따라낸다"
                },
                new PotatoKitchen.StepDef
                {
                    Name = "스프 · 향미유 넣고 센불에", Time = 40, Stove = true, Demo = PotatoKitchen.Demo.Tap,
                    Make = k => new JwSauceGame(k, s),
                    Desc = "짜장스프와 향미유를 넣어요. 센불에서 5~8번 빠르게 뒤적여 짜장이 면에 고루 윤기 나게 묻으면 끝이에요.",
                    Hint = "짜장스프 1 → 향미유 1 → 5~8번 볶기", Clue = "원문 6 · 짜장스프와 향미유를 넣고 센불에서 빠르게"
                },
                new PotatoKitchen.StepDef
                {
                    Name = "담고 계란후라이 올리기", Time = 45, Stove = true, Demo = PotatoKitchen.Demo.Tap,
                    Make = k => new JwPlateGame(k, s),
                    Desc = "짜장면을 접시에 담아요. 작은 팬에 달걀 1개를 깨 반숙(1분 30초~2분)으로 부치고 눌러, 면 위에 올려요.",
                    Hint = "담기 → 달걀 1 → 반숙에 누르기 → 올리기 1", Clue = "원문 7 · 접시에 담고 계란후라이 (선택)"
                }
            };
            course.Measure = s.Summary();
            return course;
        }
    }

    // ====================================================================== art
    /// <summary>
    /// A24 짜장면: an onion half cut into translucent squares, 대파 rings, pale cabbage leaves cut into ruffled pieces, pork
    /// cut into cubes that brown and catch at the edges, flames licking up round the pan as it is tossed, the wavy 짜왕 block
    /// loosening in the pan water, plain unprinted packets for the 건더기 · 짜장 · 향미유, a sauce so dark brown it is nearly
    /// black and glossy, and a 반숙 fried egg on top.
    /// </summary>
    internal static class JwArt
    {
        private static readonly Color32 Out = KitchenArt.Out;
        public static readonly Color32 OnionC = Hex("#f4eedc"), CabbageC = Hex("#c8e09a"), PorkRaw = Hex("#e8a8a0"), PorkFat = Hex("#f6ece4"),
            PorkDone = Hex("#c88a4a"), WaterC = Hex("#cfe0e6"), SauceC = Hex("#3a2410"), NoodleC = Hex("#f0d898"), OilC = Hex("#e8a838"),
            FlakeC = Hex("#d89a4a"), PaWhite = Hex("#eef0d8"), PaGreen = Hex("#4e9a3a");

        private static Color32 Shade(Color32 c, float l, int x, int y) => DongpoArt.Shade(c, l, x, y);
        private static float C01(float v) => Mathf.Clamp01(v);

        public static Color32 Coat(Color32 c, float coat) => Mix(c, Mix(SauceC, Hex("#5a3818"), .3f), C01(coat) * .85f);

        /// <summary>A square of onion: a translucent cream chip with its curved layer line, going clear and gold as it fries.</summary>
        public static void OnionBit(PixelCanvas a, float x, float y, float fry, float coat, int seed, float k = 1)
        {
            int px = Mathf.RoundToInt(x), py = Mathf.RoundToInt(y), w = Mathf.RoundToInt(4 * k), h = Mathf.RoundToInt(3 * k);
            Color32 c = Coat(Mix(OnionC, Hex("#e8c070"), C01(fry) * .55f), coat);
            a.FillRect(px - 1, py - 1, w + 2, h + 2, Out, .7f);
            for (int j = 0; j < h; j++)
            for (int i = 0; i < w; i++)
                a.Blend(px + i, py + j, Shade(c, .86f - j * .08f + (j == 0 ? .08f : 0), px + i, py + j), .95f - C01(fry) * .12f);
            a.FillRect(px, py + h - 1, w, 1, Shade(c, .55f, px, py));
            if (fry > .8f && Hash(seed, 3) < .5f)
                a.Blend(px + w - 1, py, Hex("#8a4a1a"), .7f);
        }

        /// <summary>A ruffled piece of cabbage leaf with a pale rib, wilting and charring at the edges.</summary>
        public static void CabbageBit(PixelCanvas a, float x, float y, float fry, float coat, int seed, float k = 1)
        {
            float rx = 3.6f * k, ry = 2.4f * k;
            Color32 c = Coat(Mix(CabbageC, Hex("#d8d088"), C01(fry) * .4f), coat);
            for (int py = Mathf.FloorToInt(y - ry - 1); py <= y + ry + 1; py++)
            for (int px = Mathf.FloorToInt(x - rx - 1); px <= x + rx + 1; px++)
            {
                float e = Sq((px + .5f - x) / rx) + Sq((py + .5f - y) / ry) + (Vn(px / 1.5f + seed, py / 1.5f) - .5f) * .6f;
                if (e > 1.2f)
                    continue;
                if (e > 1)
                {
                    a.Blend(px, py, Out, .7f);
                    continue;
                }

                Color32 col = Mathf.Abs(px + .5f - x - (py - y) * .4f) < .7f ? Mix(c, Hex("#f4f8e0"), .5f) : c;
                if (fry > .7f && e > .7f && Hash(px + seed, py) < .3f)
                    col = Mix(col, Hex("#6a4a1a"), .5f);
                a.Blend(px, py, Shade(col, .84f - (py - y) / ry * .1f, px, py));
            }
        }

        /// <summary>A cube of pork: pink with a white fat edge raw, browned and crisp-edged once fried, glossy black-brown once sauced.</summary>
        public static void PorkCube(PixelCanvas a, float x, float y, float brown, float coat, int seed, float k = 1)
        {
            int px = Mathf.RoundToInt(x), py = Mathf.RoundToInt(y), w = Mathf.RoundToInt(5 * k), h = Mathf.RoundToInt(4 * k);
            Color32 meat = Coat(Mix(PorkRaw, PorkDone, C01(brown)), coat), fat = Coat(Mix(PorkFat, Hex("#f0c880"), C01(brown)), coat);
            if (brown > 1)
                meat = Mix(meat, Hex("#4a2410"), C01(brown - 1));
            a.FillRect(px - 1, py - 1, w + 2, h + 2, Out);
            for (int j = 0; j < h; j++)
            for (int i = 0; i < w; i++)
            {
                bool f = j == 0 && Hash(seed, 7) < .6f;
                float light = .86f - j * .1f + (i == 0 ? .06f : 0) + (Hash(px + i, py + j + seed) - .5f) * .12f;
                a.Blend(px + i, py + j, Shade(f ? fat : meat, light, px + i, py + j));
            }

            if (coat > .5f)
                a.Blend(px + 1, py, Hex("#fff0d8"), .55f);
        }

        /// <summary>A 대파 ring: a pale green circle with its hollow middle.</summary>
        public static void PaRing(PixelCanvas a, float x, float y, float fry, float coat, int seed)
        {
            Color32 c = Coat(Mix(Hash(seed, 5) < .5f ? PaGreen : PaWhite, Hex("#b8a040"), C01(fry) * .4f), coat);
            int px = Mathf.RoundToInt(x), py = Mathf.RoundToInt(y);
            a.FillRect(px - 2, py - 1, 5, 3, Out, .7f);
            a.FillRect(px - 1, py - 1, 3, 3, c);
            a.FillRect(px, py, 1, 1, Mix(c, Out, .4f));
        }

        // ------------------------------------------------------------------ whole ingredients on the board

        /// <summary>An onion half lying cut face down: a cream dome with its layer lines, the cut-off part gone from the right.</summary>
        public static void OnionHalf(PixelCanvas a, float cx, float cy, float left)
        {
            float rx = 14 * Mathf.Max(.15f, left), r = 14, ry = 10;
            float x0 = cx - 14;
            for (int y = Mathf.FloorToInt(cy - ry - 1); y <= cy + 1; y++)
            for (int x = Mathf.FloorToInt(x0 - 1); x <= x0 + rx * 2 + 1; x++)
            {
                float u = (x + .5f - cx) / r, v = (y + .5f - cy) / ry;
                bool inside = u * u + v * v <= 1 && x + .5f <= x0 + rx * 2;
                if (!inside)
                {
                    float uo = (x + .5f - cx) / (r + 1), vo = (y + .5f - cy) / (ry + 1);
                    if (uo * uo + vo * vo <= 1 && x - .5f <= x0 + rx * 2 + 1)
                        a.Blend(x, y, Out);
                    continue;
                }

                float ring = Mathf.Sqrt(u * u + v * v);
                Color32 c = Mathf.Abs(Mathf.Sin(ring * 14)) < .2f ? Hex("#e4d8b8") : OnionC;
                float light = .88f + v * .1f - u * .08f;
                // The cut edge on the right shows the layers face on.
                if (x + .5f > x0 + rx * 2 - 1.2f && left < .98f)
                    c = Mix(c, Hex("#fffaf0"), .6f);
                a.Blend(x, y, Shade(c, light, x, y));
            }

            a.FillRect(x0, cy + 1, rx * 2, 1, Out);
        }

        /// <summary>A stack of cabbage leaves, ruffled and pale, cut back from the right.</summary>
        public static void CabbageStack(PixelCanvas a, float cx, float cy, float left)
        {
            float w = 30 * Mathf.Max(.15f, left), x0 = cx - 15;
            for (int layer = 0; layer < 3; layer++)
            for (int x = Mathf.RoundToInt(x0); x < x0 + w; x++)
            {
                float top = cy - 8 + layer * 3 + Mathf.Sin(x * .6f + layer * 2) * 1.2f;
                for (int y = Mathf.RoundToInt(top); y <= cy + 2; y++)
                {
                    bool edge = y == Mathf.RoundToInt(top) || x == Mathf.RoundToInt(x0);
                    Color32 c = Mathf.Abs(x - x0 - 8 - layer * 3) < 1 ? Hex("#f0f6dc") : Mix(CabbageC, Hex("#eaf2d0"), layer * .2f);
                    a.Blend(x, y, edge ? Out : Shade(c, .9f - (y - top) * .02f, x, y));
                }
            }
        }

        /// <summary>A piece of pork shoulder with a band of fat along the top, cut back from the right.</summary>
        public static void PorkSlab(PixelCanvas a, float cx, float cy, float left)
        {
            float w = 30 * Mathf.Max(.15f, left), x0 = cx - 15;
            int ix = Mathf.RoundToInt(x0), iw = Mathf.RoundToInt(w);
            a.FillRect(ix - 1, cy - 8, iw + 2, 12, Out);
            for (int j = 0; j < 10; j++)
            for (int i = 0; i < iw; i++)
            {
                bool fat = j < 3 || Mathf.Abs(j - 6 - Mathf.Sin(i * .4f)) < .6f;
                a.Blend(ix + i, Mathf.RoundToInt(cy - 7 + j), Shade(fat ? PorkFat : PorkRaw, .88f - j * .03f + (Hash(i, j) - .5f) * .08f, ix + i, j));
            }
        }

        // ------------------------------------------------------------------ packets, noodles, sauce

        /// <summary>A plain sealed sachet (no printing): crimped top and bottom, the colour of what is in it.</summary>
        public static void Packet(PixelCanvas a, float cx, float cy, int w, int h, Color32 body, Color32 band)
        {
            int x0 = Mathf.RoundToInt(cx - w / 2f), y0 = Mathf.RoundToInt(cy - h / 2f);
            a.FillRect(x0 - 1, y0 - 1, w + 2, h + 2, Out);
            for (int j = 0; j < h; j++)
            for (int i = 0; i < w; i++)
            {
                bool crimp = j < 2 || j >= h - 2;
                Color32 c = crimp ? band : body;
                float light = .86f - (float)i / w * .2f + (crimp && i % 2 == 0 ? .08f : 0) + (i == 1 ? .12f : 0);
                a.Blend(x0 + i, y0 + j, Shade(c, light, x0 + i, y0 + j));
            }
        }

        /// <summary>
        /// The 짜왕 noodles in the pan: the dry wavy block sinking into the water, coming apart into thick wavy strands as it is
        /// loosened, then coated in sauce.
        /// </summary>
        public static void Noodles(PixelCanvas a, float cx, float cy, float rx, float ry, float loose, float coat, float shake)
        {
            float l = C01(loose);
            Color32 col = Coat(Mix(NoodleC, Hex("#f4e8c4"), l * .3f), coat);
            if (l > .2f)
                AlioArt.Noodles(a, cx, cy + 1, rx * (.75f + .3f * l), ry * (.8f + .25f * l), col, 14, shake, 9);
            if (l < .6f)
                RamenArt.DryBlock(a, cx, cy - 2, 38 * (1 + l * .1f), 18 * (1 - l * .3f), C01(1 - (l - .2f) / .4f));
            if (coat > .4f)
                for (int i = 0; i < 16 * coat; i++)
                {
                    float ang = Hash(i, 41) * 6.28f, d = Mathf.Sqrt(Hash(43, i)) * .7f;
                    a.Blend(Mathf.RoundToInt(cx + Mathf.Cos(ang) * d * rx), Mathf.RoundToInt(cy - 4 + Mathf.Sin(ang) * d * ry), Hex("#fff0d8"), .7f);
                }
        }

        /// <summary>Flames licking up round the far rim of the pan as it is tossed on a high flame (불맛).</summary>
        public static void Flare(PixelCanvas a, float cx, float cy, float rx, float amount, float time)
        {
            for (int i = 0; i < 9 * amount; i++)
            {
                float x = cx - rx * .9f + Hash(i, 3) * rx * 1.8f, h = (8 + Hash(5, i) * 14) * amount * (.7f + .3f * Mathf.Sin(time * 30 + i));
                for (float t = 0; t < h; t++)
                {
                    float f = t / h, w = (1 - f) * 2.5f;
                    float wob = Mathf.Sin(time * 25 + i + t * .4f) * f * 2;
                    Color32 c = f < .3f ? Hex("#fff4b0") : f < .65f ? Hex("#f8a830") : Hex("#d8481a");
                    for (float d = -w; d <= w; d++)
                        a.Blend(Mathf.RoundToInt(x + d + wob), Mathf.RoundToInt(cy - t), c, .85f - f * .4f);
                }
            }
        }

        /// <summary>Everything in the pan: oil, pork, vegetables, then water, noodles and finally the 짜장.</summary>
        public static void PanFill(PixelCanvas a, float cx, float cy, float rx, float ry, JwState s, float time, float lift, float stir)
        {
            if (s.Oil > 0)
                TangsuyukArt.Soft(a, cx - 4, cy + 2, rx * .55f, ry * .5f, Hex("#f4c858"), .3f);
            float coat = s.Coated;
            float water = s.Water > 0 ? (s.Poured > 0 ? s.Left : Mathf.Max(0, s.Water - (s.Noodle > 0 ? 40 : 0))) : 0;
            if (water > 0)
            {
                float f = C01(water / 400f);
                Color32 col = Mix(WaterC, Hex("#c8a878"), (s.Flakes > 0 ? .35f : .1f) + s.Loose * .2f);
                if (s.Soup > 0)
                    col = Mix(col, SauceC, .5f + coat * .4f);
                float lrx = rx * (.55f + .4f * Mathf.Sqrt(f)), lry = ry * (.55f + .4f * Mathf.Sqrt(f));
                for (int y = Mathf.FloorToInt(cy - lry); y <= cy + lry; y++)
                for (int x = Mathf.FloorToInt(cx - lrx); x <= cx + lrx; x++)
                {
                    float e = Sq((x + .5f - cx) / lrx) + Sq((y + .5f - cy) / lry);
                    if (e <= 1)
                        a.Blend(x, y, Shade(col, .62f - e * .12f + (y < cy - lry * .4f ? .1f : 0), x, y), .9f);
                }
            }

            // Pork and vegetables tumbling as they are tossed (lifted by <lift>).
            float fry = s.VegFry;
            int n = 0;
            void Bits(bool back)
            {
                for (int i = 0; i < 30; i++)
                {
                    int kind = i % 4;
                    if (kind == 0 && s.PorkIn <= 0 || kind == 1 && s.Veg < 2 || kind == 2 && s.Veg < 3 || kind == 3 && s.Veg < 1)
                        continue;
                    float ang = Hash(i, 51) * 6.28f + stir * (1 + Hash(i, 53)), d = Mathf.Sqrt(Hash(55, i)) * .78f;
                    bool isBack = Mathf.Sin(ang) < 0;
                    if (isBack != back)
                        continue;
                    float x = cx + Mathf.Cos(ang) * d * rx, y = cy + Mathf.Sin(ang) * d * ry - lift * (.5f + Hash(i, 57)) ;
                    if (s.Noodle > 0 && s.Loose > .3f && Hash(i, 59) < .5f)
                        continue;
                    switch (kind)
                    {
                        case 0:
                            PorkCube(a, x, y, s.PorkBrown, coat, i);
                            break;
                        case 1:
                            OnionBit(a, x, y, fry, coat, i);
                            break;
                        case 2:
                            CabbageBit(a, x, y, fry, coat, i);
                            break;
                        default:
                            PaRing(a, x, y, fry, coat, i);
                            break;
                    }

                    n++;
                }
            }

            Bits(true);
            if (s.Noodle > 0)
                Noodles(a, cx - 2, cy - 1, rx * .62f, ry * .62f, s.Loose, coat, stir);
            Bits(false);
            // 건더기 flakes floating on the water.
            if (s.Flakes > 0 && s.Soup <= 0)
                for (int i = 0; i < 18; i++)
                {
                    float ang = Hash(i, 61) * 6.28f + time * .2f, d = Mathf.Sqrt(Hash(63, i)) * .8f;
                    a.Blend(Mathf.RoundToInt(cx + Mathf.Cos(ang) * d * rx * .8f), Mathf.RoundToInt(cy + Mathf.Sin(ang) * d * ry * .8f), i % 3 == 0 ? Hex("#5a9a3a") : FlakeC);
                }
        }
    }

    // ====================================================================== games
    internal abstract class JwGame : PhaseGame
    {
        protected readonly JwState S;
        protected static readonly Vector2 PanC = new Vector2(132, 104), ClockAt = new Vector2(36, 82), KnobAt = new Vector2(30, 156);
        protected const float PanRx = 62, PanRy = 24;

        protected JwGame(KitchenContext k, JwState s) : base(k) => S = s;

        protected override void Commit() => S.Changed?.Invoke();

        protected static void Before(JwState s, int step)
        {
            if (step > 1 && s.Pork <= 0)
            {
                s.Onion = 7;
                s.Pa = 4;
                s.Cabbage = 5;
                s.Pork = 6;
            }

            if (step > 2 && s.PorkMin <= 0)
            {
                s.Oil = s.PorkIn = 1;
                s.PorkMin = 2.5f;
            }

            if (step > 3 && s.Wok <= 0)
            {
                s.Veg = 3;
                s.Wok = 10;
            }

            if (step > 4 && s.Water <= 0)
                s.Water = 400;

            if (step > 5 && s.Noodle <= 0)
            {
                s.BoilMin = 1.75f;
                s.Noodle = s.Flakes = 1;
                s.Loosen = 4;
            }

            if (step > 6 && s.Poured <= 0)
                s.Poured = 245;

            if (step > 7 && s.Soup <= 0)
            {
                s.Soup = s.OilPack = 1;
                s.Coat = 6;
            }
        }

        /// <summary>The frying pan on its burner; <paramref name="shift"/> slides it as it is tossed and <paramref name="lift"/> throws the food up.</summary>
        protected void Pan(PixelCanvas a, int fire, float sizzle, float shift = 0, float lift = 0, float stir = 0)
        {
            PuddingArt.Burner(a, PanC.x, PanC.y + 12, PanRx - 14, PanRy - 6, fire > 0, K.Time);
            EggplantArt.Pan(a, PanC.x + shift, PanC.y, PanRx, PanRy);
            JwArt.PanFill(a, PanC.x + shift, PanC.y + 1, PanRx - 6, PanRy - 4, S, K.Time, lift, stir);
            if (sizzle > 0)
                EggplantArt.Fizz(a, PanC.x + shift, PanC.y + 1, (PanRx - 6) * .65f, (PanRy - 4) * .6f, sizzle, K.Time, 5);
            KimchiJeonArt.Knob(a, KnobAt.x, KnobAt.y, fire);
        }

        public static void Served(PixelCanvas a, JwState s, float cx, float cy, float time, float portion = 1, bool egg = true)
        {
            EggplantArt.Plate(a, cx, cy, 66, 25);
            if (portion <= 0)
                return;
            float p = Mathf.Clamp01(portion), coat = s.Coated;
            float wet = Mathf.Clamp01((s.Left - 40) / 80f);
            // The sauce pooled under the noodles: more, and thinner, when too much water was left.
            a.Ellipse(cx + 2, cy + 3, 42 * p + wet * 10, 14 * p + wet * 4, Mix(JwArt.SauceC, Hex("#6a4a2a"), wet * .4f));
            Color32 col = JwArt.Coat(JwArt.NoodleC, Mathf.Max(.6f, coat));
            AlioArt.Noodles(a, cx, cy - 2, 52 * p, 24 * p, col, 18, 0, 4);
            for (int i = 0; i < 26 * p; i++)
            {
                float ang = Hash(i, 71) * 6.28f, d = Mathf.Sqrt(Hash(73, i)) * .75f;
                float x = cx + Mathf.Cos(ang) * d * 36 * p, y = cy - 4 + Mathf.Sin(ang) * d * 11 * p - (1 - d) * 7 * p;
                switch (i % 4)
                {
                    case 0:
                        JwArt.PorkCube(a, x, y, s.PorkBrown, coat, i, 1.2f);
                        break;
                    case 1:
                        JwArt.OnionBit(a, x, y, s.VegFry, coat, i, 1.2f);
                        break;
                    case 2:
                        JwArt.CabbageBit(a, x, y, s.VegFry, coat, i, 1.2f);
                        break;
                    default:
                        JwArt.PaRing(a, x, y, s.VegFry, coat, i);
                        break;
                }
            }

            // Gloss from the 향미유.
            for (int i = 0; i < 20 * s.OilPack * p; i++)
            {
                float ang = Hash(i, 81) * 6.28f, d = Mathf.Sqrt(Hash(83, i)) * .8f;
                a.Blend(Mathf.RoundToInt(cx + Mathf.Cos(ang) * d * 40 * p), Mathf.RoundToInt(cy - 6 + Mathf.Sin(ang) * d * 12 * p), Hex("#fff0c8"), .7f);
            }

            if (egg && s.EggOn > 0)
                SpamMayoArt.FriedEgg(a, cx + 6, cy - 16, 17, 9, Mathf.Clamp(s.EggMin / 1.75f, 0, 1.6f), 3);
            JokbalTacoArt.Steam(a, cx - 30, cy - 36, 60, .5f, time);
        }
    }

    // ====================================================================== 1. 썰기
    internal sealed class JwCutGame : JwGame
    {
        private static readonly Vector2 BoardAt = new Vector2(20, 84);
        private static readonly float[] ItemX = { 66, 130, 194, 258 };
        private const float ItemY = 122;
        private static PixelSprite board;

        public JwCutGame(KitchenContext k, JwState s) : base(k, s)
        {
            S.Reset();
            Cut("onion", "양파 1/2개", 6, 8, v => S.Onion = v, "조각이 커요", "1.5cm 네모예요", "너무 잘아 물러요", "양파가 커서 덜 익어요", "양파를 너무 잘게 썰어 물러졌어요");
            Cut("pa", "대파", 3, 5, v => S.Pa = v, "길어요", "먹기 좋아요", "너무 잘아요", "대파가 길어 씹혀요", "대파를 너무 잘게 썰었어요");
            Cut("cabbage", "양배추 한 줌", 4, 6, v => S.Cabbage = v, "잎이 커요", "먹기 좋아요", "너무 잘아요", "양배추가 커서 면과 따로 놀아요", "양배추를 너무 잘게 썰어 숨이 죽어요");
            Cut("pork", "돼지고기 100g", 5, 7, v => S.Pork = v, "덩어리가 커요", "깍둑 크기예요", "너무 잘아요", "고기가 커서 속이 덜 익어요", "고기를 너무 잘게 썰어 퍽퍽해요");
        }

        private void Cut(string key, string label, int lo, int hi, Action<float> set, string under, string ok, string over, string noteUnder, string noteOver) =>
            Add(new Phase
            {
                Key = key, Label = $"{label} 썰기", Max = hi + 4, Lo = lo, Hi = hi, Zone = $"{lo}~{hi}번", Sound = Sfx.Tap, Act = .28f,
                Set = set, Text = v => $"{v:0}번 · " + (v < lo ? under : v <= hi ? ok : over), Note = v => v < lo ? noteUnder : noteOver
            });

        protected override string Hint => "양파 6~8 → 대파 3~5 → 양배추 4~6 → 고기 5~7";
        protected override string GoodNote() => "양파 · 대파 · 양배추 · 돼지고기를 먹기 좋게 썰었어요";

        public override void Skip()
        {
            S.Onion = 7;
            S.Pa = 4;
            S.Cabbage = 5;
            S.Pork = 6;
        }

        private static readonly string[] Keys = { "onion", "pa", "cabbage", "pork" };

        private float Left(int i) => 1 - V(Keys[i]) / Get(Keys[i]).Hi;

        public override void Art(PixelCanvas a)
        {
            board ??= KitchenArt.CuttingBoard(284, 78);
            a.Blit(board, BoardAt.x, BoardAt.y);
            for (int i = 0; i < 4; i++)
            {
                float left = Mathf.Clamp01(Left(i)), x = ItemX[i];
                int cut = Mathf.RoundToInt(V(Keys[i]));
                // The whole piece on the left, what has been cut heaped to the right of it.
                if (left > .02f)
                    switch (i)
                    {
                        case 0:
                            JwArt.OnionHalf(a, x - 6, ItemY, left);
                            break;
                        case 1:
                            KbArt.PaLength(a, x - 8 + (1 - left) * 4, ItemY - 4, 0, 0, 3, 1.5f * Mathf.Max(.25f, left));
                            break;
                        case 2:
                            JwArt.CabbageStack(a, x - 8, ItemY, left);
                            break;
                        default:
                            JwArt.PorkSlab(a, x - 8, ItemY, left);
                            break;
                    }

                // The cut pieces heaped beside it, drawn back to front so the heap overlaps the right way.
                int n = cut * (i == 3 ? 2 : 3);
                for (int p = 0; p < n; p++)
                {
                    float f = n <= 1 ? .5f : p / (n - 1f);
                    float px = x + 6 + Hash(p, i * 7) * 22, py = ItemY - 8 + f * 14 + (Hash(i * 3, p) - .5f) * 3;
                    switch (i)
                    {
                        case 0:
                            JwArt.OnionBit(a, px, py, 0, 0, p, 1.7f);
                            break;
                        case 1:
                            BigRing(a, px, py, p);
                            break;
                        case 2:
                            JwArt.CabbageBit(a, px, py, 0, 0, p, 1.7f);
                            break;
                        default:
                            JwArt.PorkCube(a, px, py, 0, 0, p, 1.5f);
                            break;
                    }
                }
            }
        }

        /// <summary>A 대파 ring on the board, big enough to read: green or white skin round its pale hollow.</summary>
        private static void BigRing(PixelCanvas a, float x, float y, int seed)
        {
            Color32 c = Hash(seed, 5) < .55f ? JwArt.PaGreen : JwArt.PaWhite;
            a.Ellipse(x, y + .5f, 4, 3, KitchenArt.Out);
            a.Ellipse(x, y, 3.2f, 2.3f, c);
            a.Ellipse(x - .4f, y - .5f, 1.6f, 1, Mix(c, Hex("#ffffff"), .35f));
            a.Ellipse(x + .3f, y + .2f, 1.3f, .9f, Mix(c, Hex("#f4f8e0"), .7f));
        }

        public override void ArtTop(PixelCanvas a)
        {
            if (Done)
                return;
            int i = Mathf.Max(0, Array.FindIndex(Keys, Is));
            float left = Mathf.Clamp01(Left(i));
            float x = ItemX[i] - 22 + left * 28;
            float lift = Acting ? Mathf.Sin(T * Mathf.PI) * 10 : 12;
            Knife(a, x, ItemY - 18 - lift);
        }
    }

    // ====================================================================== 2. 돼지고기
    internal sealed class JwPorkGame : JwGame
    {
        private static readonly Vector2 BottleAt = new Vector2(276, 98), BoardAt = new Vector2(262, 148);

        public JwPorkGame(KitchenContext k, JwState s) : base(k, s)
        {
            Before(S, 2);
            S.Oil = S.PorkIn = S.PorkMin = 0;
            Add(new Phase
            {
                Key = "oil", Label = "식용유 (큰술)", Max = 3, Lo = 1, Hi = 1, Zone = "1큰술", Sound = Sfx.Pour, Act = .5f,
                Set = v => S.Oil = v, Text = v => $"{v:0}큰술",
                Note = v => v < 1 ? "기름 없이 볶아 고기가 눌어붙었어요" : "기름이 많아 느끼해요"
            });
            Add(new Phase
            {
                Key = "pork", Label = "돼지고기 넣기", Max = 2, Lo = 1, Hi = 1, Zone = "100g", Sound = Sfx.Sizzle, Act = .55f,
                Set = v => S.PorkIn = v, Text = v => $"{v * 100:0}g",
                Note = v => v < 1 ? "고기를 넣지 않았어요" : "고기는 100g이면 돼요"
            });
            Add(new Phase
            {
                Key = "brown", Label = "노릇하게 볶기", Kind = PhaseKind.Timed, Max = 5, Lo = 2, Hi = 3, Rate = .4f, Zone = "2~3분", Sound = Sfx.Tick,
                Weight = 2, Shout = "노릇해요!", Set = v => S.PorkMin = v,
                Text = v => RmState.Mmss(v) + " · " + (v < 1 ? "아직 분홍빛이에요" : v < 2 ? "겉이 하얘졌어요" : v <= 3 ? "노릇노릇해요" : "딱딱하게 타요"),
                Note = v => v < 2 ? "덜 볶아 고기 비린내가 나요" : "너무 볶아 고기가 딱딱해요"
            });
        }

        protected override string Hint => "기름 1 → 고기 1 → 2~3분에 누르기";
        protected override string GoodNote() => $"돼지고기를 {RmState.Mmss(S.PorkMin)} 노릇하게 볶았어요";

        public override void Skip()
        {
            S.Oil = S.PorkIn = 1;
            S.PorkMin = 2.5f;
        }

        public override void Art(PixelCanvas a)
        {
            Pan(a, 3, S.PorkIn > 0 ? .8f : S.Oil > 0 ? .3f : 0, 0, 0, S.PorkMin * .6f);
            if (Reached("brown"))
                TacoGame.Clock(a, ClockAt.x, ClockAt.y, S.PorkMin);
            if (!(Is("oil") && Acting))
                a.BlitRotated(KitchenArt.Bottle, BottleAt.x, BottleAt.y, 0, -9, -22);
            EggplantArt.Plate(a, BoardAt.x, BoardAt.y, 26, 10);
            if (S.PorkIn <= 0 && !(Is("pork") && Acting))
                for (int i = 0; i < 9; i++)
                    JwArt.PorkCube(a, BoardAt.x - 12 + (i % 5) * 6, BoardAt.y - 4 + (i / 5) * 4, 0, 0, i);
        }

        public override void ArtTop(PixelCanvas a)
        {
            if (Is("oil") && Acting)
            {
                float r = -1.9f * Mathf.Sin(T * Mathf.PI);
                Vector2 spout = new Vector2(PanC.x + 20, PanC.y - 32);
                a.BlitRotated(KitchenArt.Bottle, Mathf.Round(spout.x - Mathf.Sin(r) * 20), Mathf.Round(spout.y + Mathf.Cos(r) * 20), r, -9, -22);
            }

            if (Is("pork") && Acting)
            {
                float t = T, x = Mathf.Lerp(BoardAt.x, PanC.x, t), y = Mathf.Lerp(BoardAt.y - 4, PanC.y - 2, t) - Mathf.Sin(t * Mathf.PI) * 26;
                for (int i = 0; i < 9; i++)
                    JwArt.PorkCube(a, x - 12 + (i % 5) * 6, y + (i / 5) * 4, 0, 0, i);
            }

            if (Done || Acting)
                return;
            if (Is("oil") && S.Oil < 1)
                Arrow(a, BottleAt.x, BottleAt.y - 30);
            else if (Is("pork") && S.PorkIn < 1)
                Arrow(a, BoardAt.x, BoardAt.y - 14);
        }
    }

    // ====================================================================== 3. 채소 · 불맛
    internal sealed class JwWokGame : JwGame
    {
        private static readonly Vector2 PaAt = new Vector2(240, 150), OnionAt = new Vector2(276, 150), CabbageAt = new Vector2(262, 110);

        public JwWokGame(KitchenContext k, JwState s) : base(k, s)
        {
            Before(S, 3);
            S.Veg = S.Wok = 0;
            Add(new Phase
            {
                Key = "veg", Label = "채소 넣기", Max = 3, Lo = 3, Hi = 3, Zone = "대파 · 양파 · 양배추", Sound = Sfx.Sizzle, Act = .5f,
                Set = v => S.Veg = v, Text = v => v < 1 ? "아직" : v < 2 ? "대파" : v < 3 ? "대파 · 양파" : "대파 · 양파 · 양배추",
                Note = v => "채소를 다 넣지 않았어요"
            });
            Add(new Phase
            {
                Key = "wok", Label = "센불에 볶기", Max = 16, Lo = 8, Hi = 12, Zone = "8~12번", Sound = Sfx.Flip, Act = .35f,
                Set = v => S.Wok = v, Text = v => $"{v:0}번 · " + (v < 4 ? "채소가 생생해요" : v < 8 ? "숨이 죽기 시작해요" : v <= 12 ? "양파가 투명, 불맛이 나요" : "채소가 타요"),
                Note = v => v < 8 ? "덜 볶아 불맛이 안 나고 양파가 매워요" : "너무 볶아 채소가 탔어요"
            });
        }

        protected override string Hint => "대파 → 양파 → 양배추 → 8~12번 볶기";
        protected override string GoodNote() => $"센불에서 {S.Wok:0}번 볶아 불맛을 냈어요";

        public override void Skip()
        {
            S.Veg = 3;
            S.Wok = 10;
        }

        public override void Art(PixelCanvas a)
        {
            bool tossing = Is("wok") && Acting;
            float shift = tossing ? Mathf.Sin(T * Mathf.PI) * -8 : 0, lift = tossing ? Mathf.Sin(T * Mathf.PI) * 14 : 0;
            Pan(a, 4, .8f, shift, lift, S.Wok * .9f + (tossing ? T : 0));
            if (tossing)
                JwArt.Flare(a, PanC.x + shift, PanC.y - 6, PanRx - 10, Mathf.Sin(T * Mathf.PI), K.Time);
            JokbalTacoArt.Steam(a, PanC.x - 10, PanC.y - 18, 56, .5f + S.VegFry * .4f, K.Time);
            EggplantArt.Plate(a, PaAt.x, PaAt.y, 18, 8);
            EggplantArt.Plate(a, OnionAt.x, OnionAt.y, 18, 8);
            EggplantArt.Plate(a, CabbageAt.x, CabbageAt.y, 24, 9);
            for (int i = 0; i < 10; i++)
            {
                if (S.Veg < 1)
                    JwArt.PaRing(a, PaAt.x - 8 + (i % 5) * 4, PaAt.y - 2 + (i / 5) * 3, 0, 0, i);
                if (S.Veg < 2)
                    JwArt.OnionBit(a, OnionAt.x - 10 + (i % 5) * 4, OnionAt.y - 3 + (i / 5) * 3, 0, 0, i);
                if (S.Veg < 3)
                    JwArt.CabbageBit(a, CabbageAt.x - 12 + (i % 5) * 6, CabbageAt.y - 3 + (i / 5) * 4, 0, 0, i);
            }
        }

        public override void ArtTop(PixelCanvas a)
        {
            if (Is("veg") && Acting)
            {
                int i = Mathf.Clamp(Mathf.RoundToInt(S.Veg) - 1, 0, 2);
                Vector2 from = i == 0 ? PaAt : i == 1 ? OnionAt : CabbageAt;
                float t = T, x = Mathf.Lerp(from.x, PanC.x, t), y = Mathf.Lerp(from.y - 4, PanC.y - 2, t) - Mathf.Sin(t * Mathf.PI) * 26;
                for (int j = 0; j < 6; j++)
                    if (i == 0)
                        JwArt.PaRing(a, x - 8 + j * 3, y + (j % 2) * 2, 0, 0, j);
                    else if (i == 1)
                        JwArt.OnionBit(a, x - 8 + j * 3, y + (j % 2) * 2, 0, 0, j);
                    else
                        JwArt.CabbageBit(a, x - 10 + j * 4, y + (j % 2) * 2, 0, 0, j);
            }

            if (Done || Acting)
                return;
            if (Is("veg"))
            {
                Vector2 at = S.Veg < 1 ? PaAt : S.Veg < 2 ? OnionAt : CabbageAt;
                Arrow(a, at.x, at.y - 14);
            }
        }
    }

    // ====================================================================== 4. 물 400ml
    internal sealed class JwWaterGame : JwGame
    {
        private static readonly Vector2 JugAt = new Vector2(276, 100);
        private float pour;

        public JwWaterGame(KitchenContext k, JwState s) : base(k, s)
        {
            Before(S, 4);
            S.Water = S.BoilMin = S.Noodle = S.Flakes = S.Loosen = 0;
            Add(new Phase
            {
                Key = "water", Label = "물 붓기", Kind = PhaseKind.Hold, Max = 600, Lo = 380, Hi = 420, Rate = 80, Zone = "400ml", Mid = 70, Far = 40,
                Sound = Sfx.Pour, Shout = "떼기!", Set = v => S.Water = v, Text = v => $"{v:0}ml",
                Note = v => v < 380 ? "물이 적어 면이 덜 익고 짜요" : "물이 많아 나중에 많이 따라내야 해요"
            });
        }

        protected override string Hint => "누르고 붓기 → 400ml에서 떼기";
        protected override string GoodNote() => $"물 {S.Water:0}ml를 부었어요";

        public override void Skip() => S.Water = 400;

        protected override void Tick(float dt)
        {
            pour = Holding && Is("water") ? Mathf.Min(1, pour + dt * 6) : Mathf.Max(0, pour - dt * 6);
            if (Holding && R < dt * 4)
                K.Play(Sfx.Pour);
        }

        public override void Art(PixelCanvas a)
        {
            Pan(a, 4, S.Water > 0 ? .3f : .7f);
            if (pour <= 0)
                a.Blit(EggplantArt.Cup(Done ? 0 : 1, false), JugAt.x - 11, JugAt.y - 13);
        }

        public override void ArtTop(PixelCanvas a)
        {
            if (pour <= 0)
                return;
            // The measuring cup tipped over the pan.
            float r = -1.6f * pour;
            a.BlitRotated(EggplantArt.Cup(1, false), PanC.x + 28, PanC.y - 34, r, -11, -13);
            if (Holding)
                for (float y = PanC.y - 30; y < PanC.y; y++)
                    a.FillRect(Mathf.Round(PanC.x + 16 + Mathf.Sin(y * .5f + K.Time * 20) * .5f), y, 3, 1, Mix(JwArt.WaterC, Hex("#ffffff"), .3f), .9f);
        }
    }

    // ====================================================================== 5. 끓으면 면 · 건더기 · 풀기
    internal sealed class JwBoilGame : JwGame
    {
        private static readonly Vector2 NoodleAt = new Vector2(256, 150), FlakeAt = new Vector2(296, 150);

        public JwBoilGame(KitchenContext k, JwState s) : base(k, s)
        {
            Before(S, 5);
            S.BoilMin = S.Noodle = S.Flakes = S.Loosen = 0;
            Add(new Phase
            {
                Key = "boil", Label = "끓어오를 때까지", Kind = PhaseKind.Timed, Max = 3.5f, Lo = 1.5f, Hi = 2, Rate = .25f, Zone = "팔팔", Sound = Sfx.Tick,
                Weight = 2, Shout = "팔팔 끓어요!", Set = v => S.BoilMin = v,
                Text = v => RmState.Mmss(v) + " · " + (v < .8f ? "잠잠해요" : v < 1.5f ? "작은 기포가 올라와요" : v <= 2 ? "팔팔 끓어요" : "물이 졸아들어요"),
                Note = v => v < 1.5f ? "끓기 전에 면을 넣어 면이 불었어요" : "너무 끓여 물이 졸았어요"
            });
            Add(new Phase
            {
                Key = "noodle", Label = "짜왕 면", Max = 2, Lo = 1, Hi = 1, Zone = "1개", Sound = Sfx.Plop, Act = .55f,
                Set = v => S.Noodle = v, Text = v => $"{v:0}개", Note = v => v < 1 ? "면을 넣지 않았어요" : "면은 1개예요"
            });
            Add(new Phase
            {
                Key = "flakes", Label = "건더기스프", Max = 2, Lo = 1, Hi = 1, Zone = "1봉", Sound = Sfx.Salt, Act = .45f,
                Set = v => S.Flakes = v, Text = v => $"{v:0}봉",
                OnTap = () => Toss(PanC + new Vector2(0, -26), PanC + new Vector2(0, 0), JwArt.FlakeC, 12, 30),
                Note = v => v < 1 ? "건더기스프를 빠뜨렸어요" : "건더기스프는 1봉이에요"
            });
            Add(new Phase
            {
                Key = "loosen", Label = "면 풀기", Max = 8, Lo = 3, Hi = 5, Zone = "3~5번", Sound = Sfx.Stir, Act = .45f,
                Set = v => S.Loosen = v, Text = v => $"{v:0}번 · " + (v < 3 ? "면이 덩어리져요" : v <= 5 ? "다 풀렸어요" : "면이 끊어져요"),
                Note = v => v < 3 ? "면이 덜 풀려 덩어리졌어요" : "너무 휘저어 면이 끊겼어요"
            });
        }

        protected override string Hint => "끓으면 누르기 → 면 1 → 건더기 1 → 3~5번 풀기";
        protected override string GoodNote() => $"끓는 물에 면과 건더기를 넣고 {S.Loosen:0}번 저어 풀었어요";

        public override void Skip()
        {
            S.BoilMin = 1.75f;
            S.Noodle = S.Flakes = 1;
            S.Loosen = 4;
        }

        public override void Art(PixelCanvas a)
        {
            float boil = Mathf.Clamp01((S.BoilMin - .4f) / 1.1f);
            Pan(a, 4, 0);
            if (S.Water > 0)
            {
                float f = Mathf.Clamp01(S.Water / 400f);
                GangDoenjangArt.Bubbles(a, PanC.x, PanC.y + 1, (PanRx - 10) * (.55f + .4f * f), (PanRy - 6) * (.55f + .4f * f), boil, 0, JwArt.WaterC, K.Time);
                JokbalTacoArt.Steam(a, PanC.x - 10, PanC.y - 18, 56, boil, K.Time);
            }

            if (Reached("boil"))
                TacoGame.Clock(a, ClockAt.x, ClockAt.y, S.BoilMin);
            EggplantArt.Plate(a, NoodleAt.x, NoodleAt.y, 26, 10);
            if (S.Noodle <= 0 && !(Is("noodle") && Acting))
                RamenArt.DryBlock(a, NoodleAt.x, NoodleAt.y - 6, 34, 16);
            if (S.Flakes <= 0 && !(Is("flakes") && Acting))
                JwArt.Packet(a, FlakeAt.x, FlakeAt.y - 6, 14, 18, Hex("#e8e2cc"), Hex("#d0a040"));
        }

        public override void ArtTop(PixelCanvas a)
        {
            if (Is("loosen") && !Done)
            {
                float dip = Acting ? Mathf.Sin(T * Mathf.PI) : 0, sway = Acting ? Mathf.Sin(T * Mathf.PI * 2) * 12 : 0;
                RamenArt.Chopsticks(a, PanC.x + 30 + sway, PanC.y - 50, PanC.x + 4 + sway, PanC.y - 8 + dip * 6);
            }

            if (Is("noodle") && Acting)
            {
                float t = T, x = Mathf.Lerp(NoodleAt.x, PanC.x, t), y = Mathf.Lerp(NoodleAt.y - 8, PanC.y - 4, t) - Mathf.Sin(t * Mathf.PI) * 26;
                RamenArt.DryBlock(a, x, y, 34, 16);
            }

            if (Is("flakes") && Acting)
            {
                float t = T;
                JwArt.Packet(a, Mathf.Lerp(FlakeAt.x, PanC.x + 4, t), Mathf.Lerp(FlakeAt.y - 6, PanC.y - 30, t), 14, 18, Hex("#e8e2cc"), Hex("#d0a040"));
            }

            if (Done || Acting)
                return;
            if (Is("noodle") && S.Noodle < 1)
                Arrow(a, NoodleAt.x, NoodleAt.y - 20);
            else if (Is("flakes") && S.Flakes < 1)
                Arrow(a, FlakeAt.x, FlakeAt.y - 20);
            else if (Is("loosen") && S.Loosen < 3)
                Arrow(a, PanC.x + 6, PanC.y - 30);
        }
    }

    // ====================================================================== 6. 물 따라내기
    internal sealed class JwPourGame : JwGame
    {
        private static readonly Vector2 SinkAt = new Vector2(276, 132);
        private float tilt;

        public JwPourGame(KitchenContext k, JwState s) : base(k, s)
        {
            Before(S, 6);
            S.Poured = 0;
            Add(new Phase
            {
                Key = "pour", Label = "물 따라내기", Kind = PhaseKind.Hold, Max = 320, Lo = 199, Hi = 249, Rate = 45, Zone = "50~100ml 남기기", Mid = 70, Far = 40,
                Sound = Sfx.Pour, Shout = "떼기!", Set = v => S.Poured = v,
                Text = v => $"남은 물 {S.Left:0}ml · " + JwState.LeftOf(S.Left),
                Note = v => v < 199 ? "물을 덜 따라내 짜장이 묽어요" : "물을 다 따라내 짜장이 뻑뻑하고 뭉쳐요"
            });
        }

        protected override string Hint => "누르고 따라내기 → 50~100ml 남기고 떼기";
        protected override string GoodNote() => $"물을 {S.Left:0}ml 남기고 따라냈어요";

        public override void Skip() => S.Poured = 245;

        protected override void Tick(float dt) => tilt = Holding && Is("pour") ? Mathf.Min(1, tilt + dt * 5) : Mathf.Max(0, tilt - dt * 5);

        public override void Art(PixelCanvas a)
        {
            // The pan tilts toward the sink bowl as the water is poured off.
            Pan(a, 0, 0, tilt * 10, 0, S.Loosen * .8f);
            SteelBowl(a, SinkAt.x, SinkAt.y, 26, 9, 14, c =>
            {
                float f = Mathf.Clamp01(S.Poured / 260f);
                if (f > 0)
                    c.Ellipse(SinkAt.x, SinkAt.y + 1, 20 * f, 5 * f, Mix(JwArt.WaterC, Hex("#c8a878"), .4f));
            });
        }

        protected override void OnHold() => K.Play(Sfx.Pour);

        public override void ArtTop(PixelCanvas a)
        {
            if (Holding && Is("pour"))
                for (float y = PanC.y - 4; y < SinkAt.y; y++)
                {
                    float f = (y - PanC.y + 4) / (SinkAt.y - PanC.y + 4);
                    float x = Mathf.Lerp(PanC.x + PanRx, SinkAt.x - 4, Mathf.Sqrt(f)) + Mathf.Sin(y * .5f + K.Time * 18) * .5f;
                    a.FillRect(Mathf.Round(x), y, 3, 1, Mix(JwArt.WaterC, Hex("#c8a878"), .4f), .9f);
                }

        }
    }

    // ====================================================================== 7. 짜장 · 향미유
    internal sealed class JwSauceGame : JwGame
    {
        private static readonly Vector2 SoupAt = new Vector2(252, 150), OilAt = new Vector2(288, 150);

        public JwSauceGame(KitchenContext k, JwState s) : base(k, s)
        {
            Before(S, 7);
            S.Soup = S.OilPack = S.Coat = 0;
            Add(new Phase
            {
                Key = "soup", Label = "짜장스프", Max = 2, Lo = 1, Hi = 1, Zone = "1봉", Sound = Sfx.Salt, Act = .5f,
                Set = v => S.Soup = v, Text = v => $"{v:0}봉",
                OnTap = () => Toss(PanC + new Vector2(0, -26), PanC + new Vector2(0, 0), JwArt.SauceC, 14, 30),
                Note = v => v < 1 ? "짜장스프를 빠뜨렸어요" : "짜장스프는 1봉이에요"
            });
            Add(new Phase
            {
                Key = "oil", Label = "향미유", Max = 2, Lo = 1, Hi = 1, Zone = "1봉", Sound = Sfx.Drip, Act = .45f,
                Set = v => S.OilPack = v, Text = v => $"{v:0}봉",
                Note = v => v < 1 ? "향미유를 빠뜨려 고소한 향이 없어요" : "향미유는 1봉이에요"
            });
            Add(new Phase
            {
                Key = "coat", Label = "센불에 빠르게 볶기", Max = 12, Lo = 5, Hi = 8, Zone = "5~8번", Sound = Sfx.Flip, Act = .3f,
                Set = v => S.Coat = v, Text = v => $"{v:0}번 · " + (v < 5 ? "가루가 뭉쳐 있어요" : v <= 8 ? "윤기 나게 묻었어요" : "면이 눌어붙어요"),
                Note = v => v < 5 ? "덜 볶아 짜장 가루가 뭉쳤어요" : "너무 오래 볶아 바닥에 눌었어요"
            });
        }

        protected override string Hint => "짜장스프 1 → 향미유 1 → 5~8번 볶기";
        protected override string GoodNote() => $"짜장스프와 향미유를 넣고 센불에 {S.Coat:0}번 볶았어요";

        public override void Skip()
        {
            S.Soup = S.OilPack = 1;
            S.Coat = 6;
        }

        public override void Art(PixelCanvas a)
        {
            bool tossing = Is("coat") && Acting;
            float shift = tossing ? Mathf.Sin(T * Mathf.PI) * -8 : 0, lift = tossing ? Mathf.Sin(T * Mathf.PI) * 12 : 0;
            Pan(a, 4, .6f, shift, lift, 10 + S.Coat + (tossing ? T : 0));
            if (tossing)
                JwArt.Flare(a, PanC.x + shift, PanC.y - 6, PanRx - 10, Mathf.Sin(T * Mathf.PI) * .7f, K.Time);
            JokbalTacoArt.Steam(a, PanC.x - 10, PanC.y - 18, 56, .6f, K.Time);
            if (S.Soup <= 0 && !(Is("soup") && Acting))
                JwArt.Packet(a, SoupAt.x, SoupAt.y - 6, 18, 22, Hex("#4a2a14"), Hex("#2a1a0c"));
            if (S.OilPack <= 0 && !(Is("oil") && Acting))
                JwArt.Packet(a, OilAt.x, OilAt.y - 4, 12, 14, Hex("#e8b848"), Hex("#b8862a"));
        }

        public override void ArtTop(PixelCanvas a)
        {
            if (Is("soup") && Acting)
                JwArt.Packet(a, Mathf.Lerp(SoupAt.x, PanC.x + 4, T), Mathf.Lerp(SoupAt.y - 6, PanC.y - 32, T), 18, 22, Hex("#4a2a14"), Hex("#2a1a0c"));
            if (Is("oil") && Acting)
            {
                float t = T, x = Mathf.Lerp(OilAt.x, PanC.x + 4, Mathf.Min(1, t * 1.5f)), y = Mathf.Lerp(OilAt.y - 4, PanC.y - 30, Mathf.Min(1, t * 1.5f));
                JwArt.Packet(a, x, y, 12, 14, Hex("#e8b848"), Hex("#b8862a"));
                if (t > .6f)
                    for (float yy = y + 8; yy < PanC.y - 2; yy++)
                        a.Blend(Mathf.RoundToInt(x), Mathf.RoundToInt(yy), JwArt.OilC, .85f);
            }

            if (Done || Acting)
                return;
            if (Is("soup") && S.Soup < 1)
                Arrow(a, SoupAt.x, SoupAt.y - 22);
            else if (Is("oil") && S.OilPack < 1)
                Arrow(a, OilAt.x, OilAt.y - 16);
        }
    }

    // ====================================================================== 8. 담고 계란후라이
    internal sealed class JwPlateGame : JwGame
    {
        private static readonly Vector2 PlateAt = new Vector2(118, 112), EggPan = new Vector2(262, 108), EggAt = new Vector2(268, 156);

        public JwPlateGame(KitchenContext k, JwState s) : base(k, s)
        {
            Before(S, 8);
            S.Plated = S.Egg = S.EggMin = S.EggOn = 0;
            Add(new Phase
            {
                Key = "plate", Label = "접시에 담기", Kind = PhaseKind.Anim, Dur = 1.3f, Graded = false,
                Set = v => S.Plated = v, Text = v => v < 1 ? "담는 중" : "담았어요"
            });
            Add(new Phase
            {
                Key = "egg", Label = "달걀 깨 넣기", Max = 2, Lo = 1, Hi = 1, Zone = "1개", Sound = Sfx.Sizzle, Act = .5f,
                Set = v => S.Egg = v, Text = v => $"{v:0}개", Note = v => v < 1 ? "달걀을 넣지 않았어요" : "달걀은 1개면 돼요"
            });
            Add(new Phase
            {
                Key = "fry", Label = "반숙으로 부치기", Kind = PhaseKind.Timed, Max = 3.5f, Lo = 1.5f, Hi = 2, Rate = .35f, Zone = "1분 30초~2분", Sound = Sfx.Tick,
                Weight = 2, Shout = "반숙!", Set = v => S.EggMin = v,
                Text = v => RmState.Mmss(v) + " · " + (v < 1 ? "흰자가 투명해요" : v < 1.5f ? "흰자가 거의 익었어요" : v <= 2 ? "흰자는 익고 노른자는 촉촉" : "노른자가 익어 버려요"),
                Note = v => v < 1.5f ? "흰자가 덜 익어 흐물거려요" : "노른자까지 익어 비빌 때 퍽퍽해요"
            });
            Add(new Phase
            {
                Key = "on", Label = "면 위에 올리기", Max = 2, Lo = 1, Hi = 1, Zone = "1번", Sound = Sfx.Plop, Act = .55f,
                Set = v => S.EggOn = v, Text = v => v <= 0 ? "아직" : "올렸어요", Note = v => "계란후라이를 올리지 않았어요"
            });
        }

        protected override string Hint => "담기 → 달걀 1 → 반숙에 누르기 → 올리기 1";
        protected override string GoodNote() => $"짜장면을 담고 {RmState.Mmss(S.EggMin)} 부친 반숙 계란을 올렸어요";

        public override void Skip()
        {
            S.Plated = S.Egg = S.EggOn = 1;
            S.EggMin = 1.75f;
        }

        public override void Art(PixelCanvas a)
        {
            Served(a, S, PlateAt.x, PlateAt.y, K.Time, S.Plated, !(Is("on") && Acting));
            PuddingArt.Burner(a, EggPan.x, EggPan.y + 8, 24, 9, Reached("egg") && !Past("fry"), K.Time);
            EggplantArt.Pan(a, EggPan.x, EggPan.y, 32, 13);
            TangsuyukArt.Soft(a, EggPan.x - 2, EggPan.y + 1, 18, 7, Hex("#f4c858"), .3f);
            if (S.Egg > 0 && S.EggOn <= 0 && !(Is("on") && Acting))
                SpamMayoArt.FriedEgg(a, EggPan.x - 2, EggPan.y, 15, 8, Mathf.Clamp(S.EggMin / 1.75f, 0, 1.6f), 3);
            if (S.Egg > 0 && !Past("fry") && Reached("fry"))
                EggplantArt.Fizz(a, EggPan.x - 2, EggPan.y, 12, 5, .6f, K.Time, 3);
            if (Reached("fry"))
                TacoGame.Clock(a, 300, 70, S.EggMin);
            if (S.Egg <= 0 && !(Is("egg") && Acting))
                BnArt.Egg(a, EggAt.x, EggAt.y, 1);
        }

        public override void ArtTop(PixelCanvas a)
        {
            if (Is("plate"))
            {
                float t = S.Plated;
                RamenArt.Chopsticks(a, PlateAt.x + 34, PlateAt.y - 70 + t * 20, PlateAt.x + 4, PlateAt.y - 30 + t * 18);
            }

            if (Is("egg") && Acting)
            {
                float t = T;
                BnArt.Egg(a, Mathf.Lerp(EggAt.x, EggPan.x, t), Mathf.Lerp(EggAt.y, EggPan.y - 14, t) - Mathf.Sin(t * Mathf.PI) * 14, 1);
            }

            if (Is("on") && Acting)
            {
                float t = T, x = Mathf.Lerp(EggPan.x, PlateAt.x + 6, t), y = Mathf.Lerp(EggPan.y - 2, PlateAt.y - 16, t) - Mathf.Sin(t * Mathf.PI) * 22;
                SpamMayoArt.FriedEgg(a, x, y, 15, 8, Mathf.Clamp(S.EggMin / 1.75f, 0, 1.6f), 3);
                a.Blit(KitchenArt.Turner, Mathf.Round(x - 6), Mathf.Round(y - 24));
            }

            if (Done || Acting)
                return;
            if (Is("egg") && S.Egg < 1)
                Arrow(a, EggAt.x, EggAt.y - 12);
            else if (Is("on") && S.EggOn < 1)
                Arrow(a, EggPan.x, EggPan.y - 16);
        }
    }
}
