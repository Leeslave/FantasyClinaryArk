using System;
using UnityEngine;
using static FantasyClinaryArk.Px;

namespace FantasyClinaryArk
{
    /// <summary>
    /// One A26 카나페 (하츠 레시피, 2024 연말파티의 참치 카나페). The source gives 바게트, 참치캔, 마요네즈, 양파, 후추, 소금
    /// 약간, 슬라이스 치즈 또는 크림치즈, 파슬리(선택), and the order: the baguette cut into bites and toasted lightly crisp
    /// in the air fryer or oven, the tuna drained well, the onion chopped fine and mixed with the tuna and mayonnaise, a
    /// very little salt and pepper to taste, cheese then a bite of 참치마요 on each toast, parsley over. Decided here:
    /// 한입 크기 = 1.5cm 두께로 7~9번 썰어 7~9조각, 에어프라이어 180도(100도에서 20도씩 4번) 3~4분, 기름 빼기 = 뚜껑으로
    /// 눌러 85~105%, 양파 1/4개를 8~12번 다지기, 참치 1캔, 마요네즈 2~3큰술, 섞기 5~8번, 소금 '아주 약간' = 1꼬집,
    /// 후추 '취향껏' = 2~4번, 치즈는 슬라이스 치즈(4등분)를 조각마다 하나, 참치마요는 조각마다 한 숟갈, 파슬리 2~3꼬집.
    /// </summary>
    internal sealed class CnState
    {
        public float Cuts = 8, Temp = 4, ToastMin = 3.5f, Drain = 95;
        public float Chop = 10, Onion = 1, Tuna = 1, Mayo = 2, Mix = 6;
        public float Salt = 1, Pepper = 3, Cheese = 8, Topping = 8, Parsley = 2, Plate = 1;
        public Action Changed;

        private static float C01(float v) => Mathf.Clamp01(v);

        /// <summary>How many bite-size slices came off the loaf (one per cut).</summary>
        public int Pieces => Mathf.Clamp(Mathf.RoundToInt(Cuts), 0, 12);

        /// <summary>The crumb's browning for <see cref="ToastCookieArt.Toast"/>: 1 at the 3~4 minutes at 180도.</summary>
        public float Brown => ToastMin * (.55f + Temp * .1f) / 3.3f;

        /// <summary>How creamy the 참치마요 is (1 at the 5~8 strokes); past 1.4 it has turned to paste.</summary>
        public float Mixed => C01(Mix / 5f) + C01((Mix - 9) / 4f) * .5f;

        public void Reset()
        {
            Cuts = Temp = ToastMin = Drain = Chop = Onion = Tuna = Mayo = Mix = 0;
            Salt = Pepper = Cheese = Topping = Parsley = Plate = 0;
            Changed?.Invoke();
        }

        public static string BrownOf(float b) =>
            b <= 0 ? "아직" : b < .5f ? "하얗고 말랑해요" : b < .85f ? "겉이 마르기 시작해요" : b <= 1.2f ? "가볍게 바삭해요" : b <= 1.5f ? "진하게 구워졌어요" : "타요";

        /// <summary>The result card's one line: the few amounts that make this dish. It has to fit the card (the sim measures it).</summary>
        public string Summary() => $"{Pieces}조각 · 토스트 {RmState.Mmss(ToastMin)} · 기름 {Drain:0}% · 마요 {Mayo:0}큰술";
    }

    internal static class Canape
    {
        public static PotatoKitchen.CustomCourse Course(Recipe recipe)
        {
            var s = new CnState();
            var course = new PotatoKitchen.CustomCourse
            {
                Dish = "카나페",
                Stage = recipe.Id,
                FinishLabel = "완성된 카나페 보기",
                GoodLine = "바삭한 바게트에 고소한 참치마요! 양파가 아삭하게 씹혀서 몇 개든 들어가겠어.",
                BadLine = "음… 빵이 눅눅하거나 참치에 기름이 흥건해. 기름은 꾹 눌러 빼고 빵은 3~4분 바삭하게!",
            };
            s.Changed = () => course.Measure = s.Summary();
            course.Reset = s.Reset;
            course.DrawResult = (art, k) =>
            {
                CnGame.Served(art, s, 160, 112, k.Time);
                k.Parts.Draw(art);
            };
            course.Steps = new[]
            {
                new PotatoKitchen.StepDef
                {
                    Name = "바게트 한입 크기로 썰기", Time = 40, Demo = PotatoKitchen.Demo.Tap,
                    Make = k => new CnCutGame(k, s),
                    Desc = "바게트를 1.5cm 두께로 썰어요. 한 번 썰 때마다 한 조각씩, 7~9조각을 만들어요.",
                    Hint = "7~9번 썰기", Clue = "원문 1 · 바게트를 한입 크기로 썬다"
                },
                new PotatoKitchen.StepDef
                {
                    Name = "에어프라이어로 가볍게 토스팅", Time = 45, Demo = PotatoKitchen.Demo.Tap,
                    Make = k => new CnToastGame(k, s),
                    Desc = "온도를 100도에서 20도씩 4번 올려 180도에 맞추면 돌아가요. 겉이 가볍게 바삭해지는 3~4분에 눌러 꺼내요.",
                    Hint = "온도 4번(180도) → 3~4분에 누르기", Clue = "원문 1 · 에어프라이어나 오븐에서 가볍게 바삭해질 정도로"
                },
                new PotatoKitchen.StepDef
                {
                    Name = "참치캔 기름 꾹 빼기", Time = 30, Demo = PotatoKitchen.Demo.Hold,
                    Make = k => new CnDrainGame(k, s),
                    Desc = "누르고 있는 동안 뚜껑으로 참치를 꾹 눌러 기름을 빼요. 기름이 거의 다 빠지는 85~105%에서 떼요. 너무 누르면 참치가 으깨져요.",
                    Hint = "누르고 짜기 → 85~105%에서 떼기", Clue = "원문 2 · 참치캔의 기름을 충분히 빼준다"
                },
                new PotatoKitchen.StepDef
                {
                    Name = "양파 다져 참치 · 마요와 섞기", Time = 55, Demo = PotatoKitchen.Demo.Tap,
                    Make = k => new CnMixGame(k, s),
                    Desc = "양파 1/4개를 8~12번 잘게 다져 볼에 넣어요. 참치 1캔, 마요네즈 2~3큰술을 넣고 5~8번 섞어 참치마요를 만들어요.",
                    Hint = "다지기 8~12 → 양파 1 → 참치 1 → 마요 2~3 → 섞기 5~8", Clue = "원문 3 · 양파를 잘게 다져 참치, 마요네즈와 섞는다"
                },
                new PotatoKitchen.StepDef
                {
                    Name = "소금 아주 약간 · 후추", Time = 30, Demo = PotatoKitchen.Demo.Tap,
                    Make = k => new CnSeasonGame(k, s),
                    Desc = "소금은 아주 약간(1꼬집), 후추는 취향껏 2~4번 갈아 넣고 한 번 더 섞어요.",
                    Hint = "소금 1 → 후추 2~4", Clue = "원문 4 · 소금은 아주 약간, 후추는 취향껏"
                },
                new PotatoKitchen.StepDef
                {
                    Name = "치즈 올리고 참치마요 얹기", Time = 50, Demo = PotatoKitchen.Demo.Tap,
                    Make = k => new CnTopGame(k, s),
                    Desc = "구운 바게트마다 4등분한 슬라이스 치즈를 한 조각씩 올리고, 참치마요를 한 숟갈씩 한입 크기로 얹어요.",
                    Hint = "조각마다 치즈 → 조각마다 참치마요", Clue = "원문 5 · 구운 바게트 위에 치즈, 참치마요를 한입 크기로"
                },
                new PotatoKitchen.StepDef
                {
                    Name = "파슬리 살짝 뿌려 담기", Time = 30, Demo = PotatoKitchen.Demo.Tap,
                    Make = k => new CnFinishGame(k, s),
                    Desc = "파슬리를 2~3꼬집 살짝 뿌리고 나무 도마에 옮겨 담아요.",
                    Hint = "파슬리 2~3 → 담기", Clue = "원문 6 · 파슬리를 살짝 뿌려 마무리"
                }
            };
            course.Measure = s.Summary();
            return course;
        }
    }

    // ====================================================================== art
    /// <summary>
    /// A26 카나페: a long baguette with its slashed golden crust and the round slices coming off it (cream crumb full of
    /// holes inside a brown ring of crust), browning in the air fryer; an opened tin of tuna in oil with its lid pressed
    /// down and oil running out; a quarter onion chopped fine; flaked tuna, onion and mayonnaise folding into a pale
    /// pink-beige 참치마요; squares of slice cheese and spoonfuls of it on each toast with green flecks of parsley.
    /// </summary>
    internal static class CnArt
    {
        private static readonly Color32 Out = KitchenArt.Out;
        public static readonly Color32 CrustC = Hex("#c07a32"), TunaC = Hex("#d8a088"), TunaDark = Hex("#a86a52"), OilC = Hex("#e8c860"),
            MayoC = Hex("#f8f2dc"), TunaMayoC = Hex("#e8c4aa"), ParsleyC = Hex("#3a8a2e"), OnionC = Hex("#f4eedc"), CanC = Hex("#c8ccd2");

        private static Color32 Shade(Color32 c, float l, int x, int y) => DongpoArt.Shade(c, l, x, y);
        private static float C01(float v) => Mathf.Clamp01(v);

        /// <summary>The loaf lying on the board, its left end cut back by <paramref name="cut"/> slices of 1.5cm (6px).</summary>
        public static void Loaf(PixelCanvas a, float x1, float cy, float cut)
        {
            float x0 = 34 + cut * 6;
            if (x0 >= x1 - 6)
                return;
            const float r = 9;
            a.Ellipse((x0 + x1) / 2 + 3, cy + r + 2, (x1 - x0) / 2, 3, Rgba(0, 0, 0, .25f));
            for (int y = Mathf.FloorToInt(cy - r - 1); y <= cy + r + 1; y++)
            for (int x = Mathf.FloorToInt(x0 - 1); x <= x1 + 1; x++)
            {
                float v = (y + .5f - cy) / r;
                // Rounded right end; the left is the cut face if anything has been cut off.
                float endR = x > x1 - r ? Sq((x + .5f - (x1 - r)) / r) + Sq(v) : Sq(v);
                bool inside = endR <= 1 && x >= x0;
                if (!inside)
                {
                    if (endR <= 1.25f && x >= x0 - 1)
                        a.Blend(x, y, Out);
                    continue;
                }

                Color32 c;
                if (cut > 0 && x < x0 + 2)
                    c = Hash(x, y * 3) < .25f ? Hex("#d8c8a0") : Hex("#f4e6c4");
                else
                {
                    // Diagonal slashes across the top of the crust.
                    float slash = Mathf.Repeat(x - y * .8f, 22);
                    c = v < -.1f && slash > 15 && slash < 18 ? Hex("#ecc884") : CrustC;
                    c = Mix(c, Hex("#8a4a1c"), C01(v * .5f + .2f) * .4f);
                }

                a.Blend(x, y, Shade(c, .9f - v * .25f, x, y));
            }
        }

        /// <summary>
        /// A round slice of baguette from above: a ring of crust round a cream crumb full of holes; <paramref name="brown"/>
        /// toasts it golden.
        /// </summary>
        public static void Slice(PixelCanvas a, float cx, float cy, float brown, int seed, float k = 1)
        {
            float rx = 8 * k, ry = 5.6f * k;
            Color32 crumb = ToastCookieArt.Toast(brown * .9f), crust = Mix(CrustC, Hex("#6a3410"), C01(brown - .8f) * .7f);
            a.Ellipse(cx + 1, cy + 2, rx, ry * .6f, Rgba(0, 0, 0, .25f));
            for (int y = Mathf.FloorToInt(cy - ry - 1); y <= cy + ry + 2; y++)
            for (int x = Mathf.FloorToInt(cx - rx - 1); x <= cx + rx + 1; x++)
            {
                float u = (x + .5f - cx) / rx, v = (y + .5f - cy) / ry;
                float e = u * u + v * v;
                // The slice's thickness shows as a band of crust below the face.
                float eb = u * u + Sq((y + .5f - cy - 1.5f * k) / ry);
                if (e > 1)
                {
                    if (eb <= 1)
                        a.Blend(x, y, Shade(crust, .5f, x, y));
                    else if (e <= 1.25f || eb <= 1.2f)
                        a.Blend(x, y, Out);
                    continue;
                }

                Color32 c = e > .62f ? crust : crumb;
                if (e <= .62f && Hash(x * 3 + seed, y * 5) < .16f)
                    c = Mix(crumb, Hex("#8a6a40"), .35f + C01(brown) * .2f);
                a.Blend(x, y, Shade(c, .86f - v * .1f - u * .05f, x, y));
            }
        }

        /// <summary>A heap of finely chopped onion, the pieces little cream squares.</summary>
        public static void OnionBits(PixelCanvas a, float cx, float cy, int n, int seed, Color32? coat = null)
        {
            for (int i = 0; i < n; i++)
            {
                float ang = Hash(i, 3 + seed) * 6.28f, d = Mathf.Sqrt(Hash(seed + 5, i));
                int x = Mathf.RoundToInt(cx + Mathf.Cos(ang) * d * 9), y = Mathf.RoundToInt(cy + Mathf.Sin(ang) * d * 4 - (1 - d) * 2);
                Color32 c = coat.HasValue ? Mix(OnionC, coat.Value, .4f) : OnionC;
                a.FillRect(x - 1, y - 1, 4, 3, Out, .5f);
                a.FillRect(x, y, 2, 2, Shade(c, .9f, x, y));
                a.FillRect(x, y + 1, 2, 1, Shade(c, .62f, x, y));
            }
        }

        /// <summary>
        /// The tin of tuna, seen from the side and a little above: ridged silver walls, the open top showing the flakes
        /// in their oil, the lid pressed down inside by <paramref name="press"/> (0-1).
        /// </summary>
        public static void Can(PixelCanvas a, float cx, float by, float drain, float press, float tilt, float k = 1)
        {
            float rx = 18 * k, ry = 6 * k, h = 16 * k;
            float top = by - h + tilt * 4;
            // Body.
            for (int y = Mathf.FloorToInt(top); y <= by + ry; y++)
            for (int x = Mathf.FloorToInt(cx - rx - 1); x <= cx + rx + 1; x++)
            {
                float u = (x + .5f - cx) / rx;
                if (Mathf.Abs(u) > 1.06f)
                    continue;
                float bottom = by + Mathf.Sqrt(Mathf.Max(0, 1 - u * u)) * ry;
                if (y > bottom + 1)
                    continue;
                if (Mathf.Abs(u) > 1 || y > bottom)
                {
                    a.Blend(x, y, Out);
                    continue;
                }

                // A plain paper label round the middle (no brand: a blue band with a white stripe), ridged steel above
                // and below it.
                float curve = Mathf.Sqrt(Mathf.Max(0, 1 - u * u)) * ry * .5f, fy = (y - top - curve) / (by - top);
                float light = .78f - u * .35f + (Mathf.Abs(u + .55f) < .08f ? .2f : 0);
                if (fy > .2f && fy < .82f)
                {
                    Color32 label = fy > .44f && fy < .56f ? Hex("#f2efe6") : Hex("#3a64a0");
                    a.Blend(x, y, Shade(label, light + .05f, x, y));
                    continue;
                }

                bool ridge = Mathf.Repeat(y - top, 3 * k) < 1;
                a.Blend(x, y, Sh(KitchenArt.Steel, light + (ridge ? -.12f : 0), x, y));
            }

            // The open top: rim, then the tuna sunk under its oil.
            a.Ellipse(cx, top, rx + 1, ry + 1, Out);
            a.Ellipse(cx, top, rx, ry, KitchenArt.Steel[4]);
            a.Ellipse(cx, top + .5f, rx - 2, ry - 1.5f, KitchenArt.Steel[2]);
            float sink = press * 3 * k;
            for (int y = Mathf.FloorToInt(top - ry + 2); y <= top + ry - 1; y++)
            for (int x = Mathf.FloorToInt(cx - rx + 3); x <= cx + rx - 3; x++)
            {
                float e = Sq((x + .5f - cx) / (rx - 3)) + Sq((y + .5f - top - .5f) / (ry - 2));
                if (e > 1)
                    continue;
                Color32 c = Vn(x / 2f, y / 1.5f) > .55f ? TunaC : TunaDark;
                // Oil pooling on top until it is drained.
                float oil = C01(1 - drain / 100f);
                if (Hash(x * 5, y * 3) < oil * .9f)
                    c = Mix(c, OilC, .55f);
                a.Blend(x, y, Shade(c, .78f - (y - top) * .02f, x, y));
            }

            // The lid pressed into the top, a little smaller than the opening so the tuna shows round it, the oil
            // welling up through the gap while it is pressed.
            if (press > 0 || drain > 0)
            {
                float lrx = (rx - 3) * .78f, lry = (ry - 2) * .78f;
                if (press > .1f && drain < 100)
                    a.Ellipse(cx, top + sink * .5f + .5f, lrx + 2.5f, lry + 1.5f, Mix(OilC, Hex("#fff0a0"), .3f));
                a.Ellipse(cx, top + sink + 1, lrx + 1, lry + 1, Out);
                a.Ellipse(cx, top + sink + .5f, lrx, lry, Sh(KitchenArt.Steel, .9f, 0, 0));
                for (int i = -2; i <= 2; i++)
                    a.FillRect(cx - lrx * .6f, top + sink + i * lry * .3f, lrx * 1.2f, 1, KitchenArt.Steel[3], .5f);
            }
        }

        /// <summary>The 참치마요 colour as it mixes: separate flakes and white mayo first, one pale pink-beige later.</summary>
        public static Color32 TunaMayo(float mixed) => Mix(TunaC, TunaMayoC, C01(mixed));

        /// <summary>
        /// What is in the mixing bowl: chopped onion, the flaked tuna, dollops of mayo; stirring folds them into one
        /// creamy 참치마요 flecked with onion and pepper.
        /// </summary>
        public static void BowlFill(PixelCanvas a, float cx, float cy, float rx, float ry, CnState s, float stir)
        {
            float mixed = s.Mixed;
            float amt = C01(s.Tuna) * .7f + C01(s.Mayo / 2.5f) * .2f + C01(s.Onion) * .1f;
            if (amt <= 0)
                return;
            float hrx = rx * (.5f + .4f * amt), hry = ry * (.5f + .4f * amt);
            if (s.Tuna > 0)
                for (int y = Mathf.FloorToInt(cy - hry); y <= cy + hry; y++)
                for (int x = Mathf.FloorToInt(cx - hrx); x <= cx + hrx; x++)
                {
                    float e = Sq((x + .5f - cx) / hrx) + Sq((y + .5f - cy) / hry) + (Vn(x / 2.5f, y / 2f) - .5f) * .35f;
                    if (e > 1)
                        continue;
                    float flake = Vn(x / 2f + stir, y / 1.5f);
                    Color32 c = mixed < .9f && flake < .4f ? TunaDark : TunaC;
                    c = Mix(c, TunaMayoC, C01(mixed) * .85f);
                    if (mixed > .5f && Mathf.Abs(Mathf.Sin(x * .5f + y * .8f + stir * 2)) < .12f)
                        c = Mix(c, Hex("#fff8ec"), .4f);
                    a.Blend(x, y, Shade(c, .86f - (y - cy) / hry * .12f - e * .1f, x, y));
                }

            // Before mixing, the mayo sits in white dollops and the onion in a heap.
            if (mixed < .9f)
            {
                float k = 1 - mixed;
                for (int i = 0; i < Mathf.RoundToInt(s.Mayo); i++)
                    MashArt.Mayo(a, cx - 8 + i * 9, cy - 3 + (i % 2) * 4, (1.2f + i * .1f) * k + .1f);
                if (s.Onion > 0)
                    OnionBits(a, cx + 12, cy + 2, Mathf.RoundToInt(14 * k), 2);
            }

            // Mixed through: onion flecks and pepper specks all over.
            if (mixed > 0)
                for (int i = 0; i < 30 * mixed; i++)
                {
                    int x = Mathf.RoundToInt(cx + (Hash(i, 11) - .5f) * hrx * 1.6f), y = Mathf.RoundToInt(cy + (Hash(13, i) - .5f) * hry * 1.4f);
                    a.FillRect(x, y, 2, 1, Mix(OnionC, TunaMayoC, .2f), .9f);
                }

            for (int i = 0; i < s.Pepper * 6; i++)
                a.Blend(Mathf.RoundToInt(cx + (Hash(i, 21) - .5f) * hrx * 1.5f), Mathf.RoundToInt(cy + (Hash(23, i) - .5f) * hry * 1.3f), Hex("#2e2622"), .9f);
        }

        /// <summary>A spoonful of 참치마요 heaped on a toast: a small rough dome with onion and pepper flecks.</summary>
        public static void Mound(PixelCanvas a, float cx, float cy, float r, float mixed, float pepper, int seed)
        {
            Color32 c0 = TunaMayo(mixed);
            for (int y = Mathf.FloorToInt(cy - r); y <= cy + r * .55f + 1; y++)
            for (int x = Mathf.FloorToInt(cx - r - 1); x <= cx + r + 1; x++)
            {
                float u = (x + .5f - cx) / r, v = (y + .5f - cy) / (r * .75f);
                float e = u * u + v * v + (Vn(x / 1.4f + seed, y / 1.4f) - .5f) * .5f;
                if (v > .75f || e > 1.2f)
                    continue;
                if (e > 1)
                {
                    a.Blend(x, y, Out, .8f);
                    continue;
                }

                Color32 c = c0;
                float g = Hash(x * 3 + seed, y * 7);
                if (g < .12f)
                    c = OnionC;
                else if (g > .97f - pepper * .01f)
                    c = Hex("#2e2622");
                else if (g > .85f)
                    c = Mix(c, Hex("#fff8ec"), .45f);
                a.Blend(x, y, Shade(c, .92f - v * .18f - u * .08f, x, y));
            }
        }

        /// <summary>A short wide glass jar of mayonnaise with its plain lid set beside it, the white going down as it is used.</summary>
        public static void MayoJar(PixelCanvas a, float cx, float by, float level)
        {
            const int w = 26, h = 24;
            float x0 = Mathf.Round(cx - w / 2f), y0 = Mathf.Round(by - h);
            a.Ellipse(cx + 2, by + 1, w * .55f, 3, Rgba(0, 0, 0, .3f));
            a.FillRect(x0 - 1, y0 - 1, w + 2, h + 2, Out);
            float top = y0 + 3 + (1 - C01(level)) * (h - 6);
            for (int y = 0; y < h; y++)
            for (int x = 0; x < w; x++)
            {
                int px = (int)x0 + x, py = (int)y0 + y;
                bool full = py >= top;
                Color32 c = full ? Shade(MayoC, .86f - x * .008f - (py - top) * .006f, px, py) : Hex("#e4f0f4");
                if (x == 0 || x == w - 1)
                    c = Mix(c, Hex("#ffffff"), .3f);
                a.Blend(px, py, c, full ? 1 : .5f);
            }

            a.FillRect(x0 + 2, y0 + 3, 2, h - 6, Hex("#ffffff"), .5f);
            a.FillRect(x0 + 1, y0, w - 2, 2, Hex("#ffffff"), .5f);
            a.Ellipse(x0 - 10, by - 2, 10, 4, Out);
            a.Ellipse(x0 - 10, by - 3, 9, 3, Hex("#4a7ac0"));
            a.Ellipse(x0 - 11, by - 3.5f, 5, 1.2f, Hex("#8ab0e0"));
        }

        /// <summary>A quarter of slice cheese laid on as a diamond, its corners poking out past the topping.</summary>
        public static void CheeseQuarter(PixelCanvas a, float cx, float cy, float r)
        {
            for (int y = Mathf.FloorToInt(cy - r * .7f - 1); y <= cy + r * .7f + 1; y++)
            for (int x = Mathf.FloorToInt(cx - r - 1); x <= cx + r + 1; x++)
            {
                float d = Mathf.Abs((x + .5f - cx) / r) + Mathf.Abs((y + .5f - cy) / (r * .7f));
                if (d > 1.15f)
                    continue;
                a.Blend(x, y, d > 1 ? Out : Shade(Hex("#f4b83a"), .82f - (y - cy) / r * .15f + (d > .85f ? .08f : 0), x, y));
            }
        }

        /// <summary>Little torn green flecks of parsley.</summary>
        public static void Parsley(PixelCanvas a, float cx, float cy, int n, int seed)
        {
            for (int i = 0; i < n; i++)
            {
                int x = Mathf.RoundToInt(cx + (Hash(i, seed) - .5f) * 10), y = Mathf.RoundToInt(cy + (Hash(seed + 3, i) - .5f) * 5);
                a.FillRect(x, y, 2, 1, Shade(ParsleyC, .7f + Hash(i, 7) * .2f, x, y));
                if (Hash(i, seed + 9) < .5f)
                    a.FillRect(x, y + 1, 1, 1, Shade(ParsleyC, .5f, x, y));
            }
        }

        /// <summary>
        /// One canapé: the toast, a square of slice cheese, the mound of 참치마요, parsley; each layer only if it is on.
        /// </summary>
        public static void One(PixelCanvas a, float cx, float cy, CnState s, bool cheese, bool topping, float parsley, int seed, float k = 1)
        {
            Slice(a, cx, cy, s.Brown, seed, k);
            if (cheese)
                CheeseQuarter(a, cx, cy - 1, 6.4f * k);
            if (topping)
                Mound(a, cx, cy - 2 * k, 4.2f * k, s.Mixed, s.Pepper, seed);
            if (parsley > 0)
                Parsley(a, cx, cy - 4 * k, Mathf.RoundToInt(parsley * 2), seed);
        }
    }

    // ====================================================================== games
    internal abstract class CnGame : PhaseGame
    {
        protected readonly CnState S;
        private static PixelSprite board;

        protected CnGame(KitchenContext k, CnState s) : base(k) => S = s;

        protected override void Commit() => S.Changed?.Invoke();

        protected static Color32 Shade(Color32 c, float l, int x, int y) => DongpoArt.Shade(c, l, x, y);

        protected static void Before(CnState s, int step)
        {
            if (step > 1 && s.Cuts <= 0)
                s.Cuts = 8;
            if (step > 2 && s.ToastMin <= 0)
            {
                s.Temp = 4;
                s.ToastMin = 3.5f;
            }

            if (step > 3 && s.Drain <= 0)
                s.Drain = 95;
            if (step > 4 && s.Mix <= 0)
            {
                s.Chop = 10;
                s.Onion = s.Tuna = 1;
                s.Mayo = 2;
                s.Mix = 6;
            }

            if (step > 5 && s.Salt <= 0)
            {
                s.Salt = 1;
                s.Pepper = 3;
            }

            if (step > 6 && s.Topping <= 0)
                s.Cheese = s.Topping = s.Pieces;
        }

        private static PixelSprite serveBoard, topBoard;
        protected static PixelSprite Board => board ??= KitchenArt.CuttingBoard(270, 84);
        protected static PixelSprite ServeBoard => serveBoard ??= KitchenArt.CuttingBoard(220, 80);
        protected static PixelSprite TopBoard => topBoard ??= KitchenArt.CuttingBoard(190, 64);

        /// <summary>Where slice <paramref name="i"/> of <paramref name="n"/> sits in the grid on a tray (two rows).</summary>
        protected static Vector2 Spot(int i, int n, float cx, float cy, float gap = 22)
        {
            int perRow = Mathf.CeilToInt(n / 2f);
            int row = i / Mathf.Max(1, perRow), k = i % Mathf.Max(1, perRow);
            int inRow = row == 0 ? perRow : n - perRow;
            return new Vector2(cx + (k - (inRow - 1) / 2f) * gap + row * 4, cy - 8 + row * 16);
        }

        public static void Served(PixelCanvas a, CnState s, float cx, float cy, float time)
        {
            a.Blit(ServeBoard, cx - 110, cy - 34);
            int n = Mathf.Max(1, s.Pieces);
            for (int i = 0; i < n; i++)
            {
                Vector2 p = Spot(i, n, cx, cy + 2, 30);
                p.y += i >= Mathf.CeilToInt(n / 2f) ? 6 : 0;
                CnArt.One(a, p.x, p.y, s, i < s.Cheese, i < s.Topping, s.Parsley, i, 1.6f);
            }
        }
    }

    // ====================================================================== 1. 바게트 썰기
    internal sealed class CnCutGame : CnGame
    {
        private const float LoafEnd = 214, LoafY = 104;

        public CnCutGame(KitchenContext k, CnState s) : base(k, s)
        {
            S.Reset();
            Add(new Phase
            {
                Key = "cut", Label = "1.5cm로 썰기", Max = 14, Lo = 7, Hi = 9, Zone = "7~9조각", Sound = Sfx.Tap, Act = .3f,
                Set = v => S.Cuts = v, Text = v => $"{v:0}조각 · " + (v < 7 ? "파티엔 모자라요" : v <= 9 ? "한입 크기로 넉넉해요" : "바게트를 다 썰었어요"),
                Note = v => v < 7 ? "조각이 모자라 손님 몫이 부족해요" : "바게트를 너무 많이 썰어 남아요"
            });
        }

        protected override string Hint => "7~9번 썰기";
        protected override string GoodNote() => $"바게트를 한입 크기로 {S.Pieces}조각 썰었어요";
        public override void Skip() => S.Cuts = 8;

        public override void Art(PixelCanvas a)
        {
            a.Blit(Board, 24, 74);
            CnArt.Loaf(a, LoafEnd, LoafY, S.Cuts);
            // The slices laid out in front, two rows.
            int n = S.Pieces;
            for (int i = 0; i < n; i++)
            {
                float x = 50 + (i % 6) * 20 + (i / 6) * 8, y = 136 + (i / 6) * 9;
                CnArt.Slice(a, x, y, 0, i);
            }
        }

        public override void ArtTop(PixelCanvas a)
        {
            if (Done)
                return;
            float x = 34 + (S.Cuts + 1) * 6;
            float lift = Acting ? Mathf.Sin(T * Mathf.PI) * 10 : 14;
            Knife(a, x, LoafY - 10 - lift + (Acting && T > .5f ? 6 : 0));
        }
    }

    // ====================================================================== 2. 에어프라이어
    internal sealed class CnToastGame : CnGame
    {
        private float load;

        public CnToastGame(KitchenContext k, CnState s) : base(k, s)
        {
            Before(S, 2);
            S.Temp = S.ToastMin = 0;
            Add(new Phase
            {
                Key = "load", Label = "바스켓에 담기", Kind = PhaseKind.Anim, Dur = 1.2f, Graded = false,
                Set = v => load = v, Text = v => v < 1 ? "담는 중" : "다 담았어요"
            });
            Add(new Phase
            {
                Key = "temp", Label = "온도 올리기 (+20도)", Max = 6, Lo = 4, Hi = 4, Zone = "180도", Sound = Sfx.Tick, Act = .3f,
                Set = v => S.Temp = v, Text = v => $"{100 + v * 20:0}도",
                Note = v => v < 4 ? "온도가 낮아 빵이 마르기만 했어요" : "온도가 높아 겉만 탔어요"
            });
            Add(new Phase
            {
                Key = "toast", Label = "가볍게 토스팅", Kind = PhaseKind.Timed, Max = 7, Lo = 3, Hi = 4, Rate = .55f, Zone = "3~4분", Sound = Sfx.Tick,
                Weight = 2, Shout = "바삭해요!", Set = v => S.ToastMin = v, Text = v => RmState.Mmss(v) + " · " + CnState.BrownOf(S.Brown),
                Note = v => v < 3 ? "덜 구워 토핑을 올리면 눅눅해져요" : "너무 구워 딱딱하고 탄 맛이 나요"
            });
        }

        protected override string Hint => "온도 4번(180도) → 3~4분에 누르기";
        protected override string GoodNote() => $"180도에서 {RmState.Mmss(S.ToastMin)} 가볍게 바삭하게 구웠어요";

        public override void Skip()
        {
            S.Temp = 4;
            S.ToastMin = 3.5f;
        }

        public override void Art(PixelCanvas a)
        {
            int temp = 100 + Mathf.RoundToInt(S.Temp) * 20;
            if (!Reached("temp"))
            {
                // The basket pulled out on the counter, slices going in.
                ToastCookieArt.Fryer(a, temp, false, 0, K.Time);
                a.FillRect(0, 0, 320, 180, Hex("#000000"), .35f);
                ToastCookieArt.Basket(a, 160, 112, 120, 62, c =>
                {
                    int n = S.Pieces, shown = Mathf.RoundToInt(n * load);
                    for (int i = 0; i < shown; i++)
                    {
                        Vector2 p = Spot(i, n, 160, 114, 19);
                        CnArt.Slice(c, p.x, p.y, 0, i, 1.05f);
                    }
                });
                return;
            }

            bool on = Reached("toast");
            ToastCookieArt.Fryer(a, temp, true, on ? .8f + Mathf.Sin(K.Time * 3) * .1f : 0, K.Time, (c, wx, wy) =>
            {
                int n = S.Pieces;
                for (int i = 0; i < n; i++)
                {
                    Vector2 p = Spot(i, n, wx, wy + 4, 13);
                    CnArt.Slice(c, p.x, p.y, S.Brown, i, .75f);
                }
            });
        }

        public override void ArtTop(PixelCanvas a)
        {
            if (Done || Acting)
                return;
            if (Is("temp") && S.Temp < 4)
                Arrow(a, ToastCookieArt.FryX + 24, ToastCookieArt.FryY - 56);
        }
    }

    // ====================================================================== 3. 참치 기름 빼기
    internal sealed class CnDrainGame : CnGame
    {
        private static readonly Vector2 CanAt = new Vector2(176, 112);
        private float press;

        public CnDrainGame(KitchenContext k, CnState s) : base(k, s)
        {
            Before(S, 3);
            S.Drain = 0;
            Add(new Phase
            {
                Key = "drain", Label = "기름 빼기 (%)", Kind = PhaseKind.Hold, Max = 130, Lo = 85, Hi = 105, Rate = 26, Zone = "85~105%", Mid = 70, Far = 35,
                Sound = Sfx.Drip, Shout = "떼기!", Set = v => S.Drain = v,
                Text = v => $"{Mathf.Min(100, v):0}% · " + (v < 50 ? "기름이 흥건해요" : v < 85 ? "아직 기름이 고여요" : v <= 105 ? "기름이 쏙 빠졌어요" : "참치가 으깨져 퍽퍽해요"),
                Note = v => v < 85 ? "기름이 덜 빠져 참치마요가 질척해요" : "너무 눌러 참치가 으깨지고 퍽퍽해요"
            });
        }

        protected override string Hint => "누르고 짜기 → 85~105%에서 떼기";
        protected override string GoodNote() => $"참치 기름을 {Mathf.Min(100, S.Drain):0}% 쏙 뺐어요";
        public override void Skip() => S.Drain = 95;

        protected override void Tick(float dt)
        {
            press = Holding ? Mathf.Min(1, press + dt * 6) : Mathf.Max(0, press - dt * 4);
            if (Holding && R < dt * 5)
                K.Play(Sfx.Drip);
        }

        public override void Art(PixelCanvas a)
        {
            // A small bowl catching the oil below the tipped tin.
            SteelBowl(a, 96, 150, 34, 11, 9, c =>
            {
                float oil = Mathf.Clamp01(S.Drain / 100f);
                if (oil > 0)
                    c.Ellipse(96, 151, 25 * (.4f + .6f * oil), 7 * (.4f + .6f * oil), Mix(CnArt.OilC, Hex("#b8902a"), .2f));
            });
            CnArt.Can(a, CanAt.x, CanAt.y, S.Drain, press, 0, 1.9f);
            // Oil spilling over the near-left lip and running down into the bowl while pressed.
            if (press > .2f && S.Drain < 100)
            {
                float sx = CanAt.x - 30, sy = CanAt.y - 28;
                for (float y = sy; y < 146; y++)
                {
                    float f = (y - sy) / (146 - sy);
                    a.FillRect(Mathf.Round(sx - Mathf.Sqrt(f) * 40 + Mathf.Sin(y * .5f + K.Time * 20) * .4f), y, 2, 1, CnArt.OilC, .9f);
                }
            }

            // Pressed flakes squeezing out round the lid once it goes too far.
            if (S.Drain > 105)
                for (int i = 0; i < (S.Drain - 105) / 2; i++)
                    a.FillRect(Mathf.Round(CanAt.x - 22 + Hash(i, 3) * 44), Mathf.Round(CanAt.y - 32 + Hash(5, i) * 6), 2, 2, CnArt.TunaDark);
        }

        public override void ArtTop(PixelCanvas a)
        {
            // Two thumbs pressing on the lid.
            float y = CanAt.y - 48 + press * 6;
            a.Blit(HandDown, Mathf.Round(CanAt.x - 22), Mathf.Round(y));
            a.Blit(HandDown, Mathf.Round(CanAt.x + 2), Mathf.Round(y + 1));
            if (Done || Holding || S.Drain > 0)
                return;
            Arrow(a, CanAt.x, CanAt.y - 54);
        }
    }

    // ====================================================================== 4. 양파 · 참치 · 마요 섞기
    internal sealed class CnMixGame : CnGame
    {
        private static readonly Vector2 BoardAt = new Vector2(14, 92), OnionAt = new Vector2(70, 124), BowlAt = new Vector2(196, 118);
        private static readonly Vector2 CanAt = new Vector2(286, 98), MayoAt = new Vector2(292, 150);
        private static PixelSprite small;

        public CnMixGame(KitchenContext k, CnState s) : base(k, s)
        {
            Before(S, 4);
            S.Chop = S.Onion = S.Tuna = S.Mayo = S.Mix = 0;
            Add(new Phase
            {
                Key = "chop", Label = "양파 1/4개 다지기", Max = 16, Lo = 8, Hi = 12, Zone = "8~12번", Sound = Sfx.Tap, Act = .25f,
                Set = v => S.Chop = v, Text = v => $"{v:0}번 · " + (v < 8 ? "아직 굵어요" : v <= 12 ? "잘게 다져졌어요" : "물러져 즙이 나요"),
                Note = v => v < 8 ? "양파가 굵어 아삭함보다 매운맛이 커요" : "너무 다져 양파즙이 나와 질척해요"
            });
            One("onion", "다진 양파 넣기", v => S.Onion = v, "1번", Sfx.Plop, "양파를 넣지 않았어요");
            One("tuna", "참치 1캔", v => S.Tuna = v, "1캔", Sfx.Plop, "참치를 넣지 않았어요");
            Add(new Phase
            {
                Key = "mayo", Label = "마요네즈 (큰술)", Max = 6, Lo = 2, Hi = 3, Zone = "2~3큰술", Sound = Sfx.Drip, Act = .5f,
                Set = v => S.Mayo = v, Text = v => $"{v:0}큰술",
                Note = v => v < 2 ? "마요가 모자라 퍽퍽해요" : "마요가 많아 느끼하고 흘러내려요"
            });
            Add(new Phase
            {
                Key = "mix", Label = "섞기", Max = 14, Lo = 5, Hi = 8, Zone = "5~8번", Sound = Sfx.Stir, Act = .38f,
                Set = v => S.Mix = v, Text = v => $"{v:0}번 · " + (v < 5 ? "따로 놀아요" : v <= 8 ? "고루 섞였어요" : "참치가 으깨져 죽 같아요"),
                Note = v => v < 5 ? "덜 섞어 마요가 뭉쳐 있어요" : "너무 섞어 참치 결이 없어졌어요"
            });
        }

        private void One(string key, string label, Action<float> set, string zone, Sfx sound, string under) =>
            Add(new Phase
            {
                Key = key, Label = label, Max = 2, Lo = 1, Hi = 1, Zone = zone, Sound = sound, Act = .5f,
                Set = set, Text = v => v >= 1 ? "넣었어요" : "아직", Note = v => v < 1 ? under : "두 번 넣었어요"
            });

        protected override string Hint => "다지기 8~12 → 양파 1 → 참치 1 → 마요 2~3 → 섞기 5~8";
        protected override string GoodNote() => $"양파를 {S.Chop:0}번 다져 참치, 마요 {S.Mayo:0}큰술과 {S.Mix:0}번 섞었어요";

        public override void Skip()
        {
            S.Chop = 10;
            S.Onion = S.Tuna = 1;
            S.Mayo = 2;
            S.Mix = 6;
        }

        public override void Art(PixelCanvas a)
        {
            small ??= KitchenArt.CuttingBoard(120, 64);
            a.Blit(small, BoardAt.x, BoardAt.y);
            float left = 1 - Mathf.Clamp01(S.Chop / 10f);
            if (S.Onion <= 0 && !(Is("onion") && Acting))
            {
                if (left > .05f)
                    JwArt.OnionHalf(a, OnionAt.x - 16, OnionAt.y, left);
                CnArt.OnionBits(a, OnionAt.x + 12, OnionAt.y + 4, Mathf.RoundToInt(S.Chop * 2.2f), 1);
            }

            SteelBowl(a, BowlAt.x, BowlAt.y, 46, 17, 20, c => CnArt.BowlFill(c, BowlAt.x, BowlAt.y + 1, 41, 14, S, S.Mix * .9f + (Is("mix") && Acting ? T : 0)));
            if (S.Tuna <= 0 && !(Is("tuna") && Acting))
                CnArt.Can(a, CanAt.x, CanAt.y + 10, 95, 0, 0);
            CnArt.MayoJar(a, MayoAt.x, MayoAt.y + 6, 1 - S.Mayo * .2f);
        }

        public override void ArtTop(PixelCanvas a)
        {
            if (Is("chop") && !Done)
            {
                float lift = Acting ? Mathf.Sin(T * Mathf.PI) * 9 : 12;
                Knife(a, OnionAt.x - 4 + (S.Chop % 4) * 5, OnionAt.y - 6 - lift);
            }

            if (Is("onion") && Acting)
            {
                float t = T, x = Mathf.Lerp(OnionAt.x + 12, BowlAt.x + 10, t), y = Mathf.Lerp(OnionAt.y, BowlAt.y - 4, t) - Mathf.Sin(t * Mathf.PI) * 24;
                CnArt.OnionBits(a, x, y, 20, 1);
            }

            if (Is("tuna") && Acting)
            {
                float t = T, x = Mathf.Lerp(CanAt.x, BowlAt.x + 6, t), y = Mathf.Lerp(CanAt.y, BowlAt.y - 30, t) - Mathf.Sin(t * Mathf.PI) * 20;
                CnArt.Can(a, x, y, 95, 0, t);
                if (t > .6f)
                    for (int i = 0; i < 6; i++)
                        a.FillRect(Mathf.Round(x - 8 + i * 3), Mathf.Round(y + 6 + (t - .6f) * 40 + i % 2 * 3), 3, 2, CnArt.TunaC);
            }

            if (Is("mayo") && Acting)
            {
                float t = T, k = Mathf.Min(1, t * 1.6f);
                DongpoArt.Spoon(a, Mathf.Lerp(MayoAt.x, BowlAt.x + 6, k), Mathf.Lerp(MayoAt.y - 30, BowlAt.y - 26, k), CnArt.MayoC, t > .6f ? (t - .6f) * 2.5f : 0);
            }

            if (Is("mix") && !Done)
            {
                float ang = Acting ? T * Mathf.PI * 2 : 0;
                GangDoenjangArt.WoodSpoon(a, BowlAt.x + Mathf.Cos(ang) * 20, BowlAt.y - 2 + Mathf.Sin(ang) * 6, .3f);
            }

            if (Done || Acting)
                return;
            if (Is("onion") && S.Onion < 1)
                Arrow(a, OnionAt.x + 12, OnionAt.y - 10);
            else if (Is("tuna") && S.Tuna < 1)
                Arrow(a, CanAt.x, CanAt.y - 14);
            else if (Is("mayo") && S.Mayo < 2)
                Arrow(a, MayoAt.x, MayoAt.y - 26);
        }
    }

    // ====================================================================== 5. 소금 · 후추
    internal sealed class CnSeasonGame : CnGame
    {
        private static readonly Vector2 BowlAt = new Vector2(150, 116), SaltAt = new Vector2(250, 150), PepperAt = new Vector2(284, 150);

        public CnSeasonGame(KitchenContext k, CnState s) : base(k, s)
        {
            Before(S, 5);
            S.Salt = S.Pepper = 0;
            Add(new Phase
            {
                Key = "salt", Label = "소금 (꼬집)", Max = 4, Lo = 1, Hi = 1, Zone = "아주 약간", Sound = Sfx.Salt, Act = .4f,
                Set = v => S.Salt = v, Text = v => $"{v:0}꼬집",
                OnTap = () => Toss(BowlAt + new Vector2(0, -30), BowlAt, Hex("#ffffff"), 6, 20),
                Note = v => v < 1 ? "소금을 빼먹어 밍밍해요" : "참치가 짠데 소금을 더 넣어 짜요"
            });
            Add(new Phase
            {
                Key = "pepper", Label = "후추 (번)", Max = 8, Lo = 2, Hi = 4, Zone = "2~4번", Sound = Sfx.Salt, Act = .35f,
                Set = v => S.Pepper = v, Text = v => $"{v:0}번",
                OnTap = () => Toss(BowlAt + new Vector2(0, -34), BowlAt, Hex("#2e2622"), 8, 26),
                Note = v => v < 2 ? "후추가 모자라 비린 맛이 나요" : "후추가 많아 매캐해요"
            });
        }

        protected override string Hint => "소금 1 → 후추 2~4";
        protected override string GoodNote() => $"소금 1꼬집, 후추 {S.Pepper:0}번으로 간을 맞췄어요";

        public override void Skip()
        {
            S.Salt = 1;
            S.Pepper = 3;
        }

        public override void Art(PixelCanvas a)
        {
            SteelBowl(a, BowlAt.x, BowlAt.y, 50, 18, 22, c => CnArt.BowlFill(c, BowlAt.x, BowlAt.y + 1, 45, 15, S, 6));
            a.Blit(PulledPorkArt.Jar(Hex("#f4f4f0"), Hex("#c8c8c8")), SaltAt.x - 7, SaltAt.y - 10);
            if (!(Is("pepper") && Acting))
                a.Blit(PulledPorkArt.Jar(Hex("#2e2622"), Hex("#2a2a2a")), PepperAt.x - 7, PepperAt.y - 10);
        }

        public override void ArtTop(PixelCanvas a)
        {
            if (Is("salt") && Acting)
                a.Blit(HandDown, Mathf.Round(BowlAt.x - 10), Mathf.Round(BowlAt.y - 46 + Mathf.Sin(T * Mathf.PI) * 3));
            if (Is("pepper") && Acting)
                a.BlitRotated(PulledPorkArt.Jar(Hex("#2e2622"), Hex("#2a2a2a")), BowlAt.x + 4, BowlAt.y - 44 + Mathf.Sin(T * Mathf.PI * 2) * 3, 2.6f, -7, -10);
            if (Done || Acting)
                return;
            if (Is("salt") && S.Salt < 1)
                Arrow(a, SaltAt.x, SaltAt.y - 16);
            else if (Is("pepper") && S.Pepper < 2)
                Arrow(a, PepperAt.x, PepperAt.y - 16);
        }
    }

    // ====================================================================== 6. 치즈 · 참치마요 얹기
    internal sealed class CnTopGame : CnGame
    {
        private static readonly Vector2 TrayAt = new Vector2(132, 116), CheeseAt = new Vector2(270, 104), BowlAt = new Vector2(272, 150);
        private readonly int n;

        public CnTopGame(KitchenContext k, CnState s) : base(k, s)
        {
            Before(S, 6);
            S.Cheese = S.Topping = 0;
            n = Mathf.Max(1, S.Pieces);
            Add(new Phase
            {
                Key = "cheese", Label = "치즈 올리기", Max = n + 3, Lo = n, Hi = n, Zone = $"{n}조각 모두", Sound = Sfx.Tap, Act = .32f,
                Set = v => S.Cheese = v, Text = v => $"{Mathf.Min(v, n):0}/{n}조각" + (v > n ? " · 두 장 겹쳤어요" : ""),
                Note = v => v < n ? "치즈를 빠뜨린 조각이 있어요" : "치즈를 두 장 겹쳐 짜고 느끼해요"
            });
            Add(new Phase
            {
                Key = "top", Label = "참치마요 얹기", Max = n + 3, Lo = n, Hi = n, Zone = $"{n}조각 모두", Sound = Sfx.Plop, Act = .35f,
                Set = v => S.Topping = v, Text = v => $"{Mathf.Min(v, n):0}/{n}조각" + (v > n ? " · 넘치게 얹었어요" : ""),
                Note = v => v < n ? "참치마요를 빠뜨린 조각이 있어요" : "참치마요를 너무 많이 얹어 흘러내려요"
            });
        }

        protected override string Hint => $"치즈 {n} → 참치마요 {n}";
        protected override string GoodNote() => $"바게트 {n}조각에 치즈와 참치마요를 얹었어요";

        public override void Skip()
        {
            S.Cheese = S.Topping = n;
        }

        public override void Art(PixelCanvas a)
        {
            a.Blit(TopBoard, TrayAt.x - 95, TrayAt.y - 26);
            for (int i = 0; i < n; i++)
            {
                Vector2 p = Spot(i, n, TrayAt.x, TrayAt.y + 6, 23);
                bool cheeseNow = Is("cheese") && Acting && i == Mathf.RoundToInt(S.Cheese) - 1;
                bool topNow = Is("top") && Acting && i == Mathf.RoundToInt(S.Topping) - 1;
                CnArt.One(a, p.x, p.y, S, i < S.Cheese && !cheeseNow, i < S.Topping && !topNow, 0, i, 1.15f);
            }

            // The stack of cheese quarters and the bowl of 참치마요 on the side.
            int left = Mathf.Max(0, n - Mathf.RoundToInt(S.Cheese));
            for (int i = 0; i < Mathf.Min(left, 6); i++)
                CnArt.CheeseQuarter(a, CheeseAt.x + (i % 2), CheeseAt.y - i * 1.5f, 9);
            SteelBowl(a, BowlAt.x, BowlAt.y, 26, 9, 10, c => CnArt.Mound(c, BowlAt.x, BowlAt.y + 1, 18 * (1 - Mathf.Min(S.Topping, n) / (n + 2f)), S.Mixed, S.Pepper, 3));
        }

        public override void ArtTop(PixelCanvas a)
        {
            if (Is("cheese") && Acting)
            {
                int i = Mathf.Min(n, Mathf.RoundToInt(S.Cheese)) - 1;
                Vector2 p = Spot(Mathf.Max(0, i), n, TrayAt.x, TrayAt.y + 6, 23);
                float t = T, x = Mathf.Lerp(CheeseAt.x, p.x, t), y = Mathf.Lerp(CheeseAt.y, p.y - 1, t) - Mathf.Sin(t * Mathf.PI) * 18;
                CnArt.CheeseQuarter(a, x, y, 7.4f);
            }

            if (Is("top") && Acting)
            {
                int i = Mathf.Min(n, Mathf.RoundToInt(S.Topping)) - 1;
                Vector2 p = Spot(Mathf.Max(0, i), n, TrayAt.x, TrayAt.y + 6, 23);
                float t = T, x = Mathf.Lerp(BowlAt.x, p.x, t), y = Mathf.Lerp(BowlAt.y - 10, p.y - 18, t) - Mathf.Sin(t * Mathf.PI) * 16;
                DongpoArt.Spoon(a, x, y, CnArt.TunaMayo(S.Mixed), t > .65f ? (t - .65f) * 2.8f : 0);
                if (t > .8f)
                    CnArt.Mound(a, p.x, p.y - 2.3f, 4.8f * (t - .8f) * 5, S.Mixed, S.Pepper, i);
            }

            if (Done || Acting)
                return;
            if (Is("cheese") && S.Cheese < n)
                Arrow(a, CheeseAt.x, CheeseAt.y - 18);
            else if (Is("top") && S.Topping < n)
                Arrow(a, BowlAt.x, BowlAt.y - 18);
        }
    }

    // ====================================================================== 7. 파슬리 · 담기
    internal sealed class CnFinishGame : CnGame
    {
        private static readonly Vector2 TrayAt = new Vector2(150, 112), JarAt = new Vector2(284, 150);

        public CnFinishGame(KitchenContext k, CnState s) : base(k, s)
        {
            Before(S, 7);
            S.Parsley = S.Plate = 0;
            Add(new Phase
            {
                Key = "parsley", Label = "파슬리 (꼬집)", Max = 6, Lo = 2, Hi = 3, Zone = "2~3꼬집", Sound = Sfx.Salt, Act = .4f,
                Set = v => S.Parsley = v, Text = v => $"{v:0}꼬집",
                OnTap = () => Toss(TrayAt + new Vector2(0, -36), TrayAt + new Vector2(0, 4), CnArt.ParsleyC, 14, 120),
                Note = v => v < 2 ? "파슬리가 거의 없어 색이 심심해요" : "파슬리를 너무 뿌려 풀 맛이 나요"
            });
            Add(new Phase
            {
                Key = "plate", Label = "도마에 담기", Kind = PhaseKind.Anim, Dur = 1.2f, Graded = false,
                Set = v => S.Plate = v, Text = v => v < 1 ? "담는 중" : "담았어요"
            });
        }

        protected override string Hint => "파슬리 2~3 → 담기";
        protected override string GoodNote() => $"파슬리를 {S.Parsley:0}꼬집 살짝 뿌려 담았어요";

        public override void Skip()
        {
            S.Parsley = 2;
            S.Plate = 1;
        }

        public override void Art(PixelCanvas a)
        {
            Served(a, S, TrayAt.x, TrayAt.y, K.Time);
            a.Blit(PulledPorkArt.Jar(CnArt.ParsleyC, Hex("#2a6a2a")), JarAt.x - 7, JarAt.y - 10);
        }

        public override void ArtTop(PixelCanvas a)
        {
            if (Is("parsley") && Acting)
                a.Blit(HandDown, Mathf.Round(TrayAt.x - 10 + (S.Parsley % 3 - 1) * 30), Mathf.Round(TrayAt.y - 50 + Mathf.Sin(T * Mathf.PI) * 3));
            if (Done || Acting)
                return;
            if (Is("parsley") && S.Parsley < 2)
                Arrow(a, JarAt.x, JarAt.y - 16);
        }
    }
}
