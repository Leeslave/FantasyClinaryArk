using UnityEngine;
using static FantasyClinaryArk.Px;

namespace FantasyClinaryArk
{
    /// <summary>
    /// One B05 유자샤베트 (하츠 레시피). The source gives 유자청 2큰술 into the blender, 레몬즙 5ml, 차가운 물 50ml, a whole
    /// 편의점 큰 얼음컵, blitzed, frozen a little in the freezer, then scooped. Decided here (the source has no ice weight or
    /// freezing time): 레몬즙 5ml = 레몬 반 개를 한 번 꾹 짜기(1작은술), 물 50ml = 50ml 계량컵 한 번, 큰 얼음컵 = 4번 털어 다
    /// 넣기, 갈기 = 8~12초, 용기에 부어 냉동실에서 40~60분, 숟가락으로 겉을 3~5번 긁어 풀고 2~3스쿱 담기.
    /// </summary>
    internal sealed class YzState
    {
        public float Yuja = 2, Lemon = 1, Water = 1, Ice = 4, BlendSec = 10;
        public float Pour = 1, Freezer = 1, FreezeMin = 50, Scrape = 4, Scoops = 3;
        public System.Action Changed;

        private static float C01(float v) => Mathf.Clamp01(v);

        /// <summary>0 whole ice … 1 fine and fluffy (8~12 seconds) … past 1.4 blitzed to a thin melted juice.</summary>
        public float Fine => C01(BlendSec / 9f) + C01((BlendSec - 13) / 6f) * .6f;

        /// <summary>How frozen it is: 0 loose slush … 1 set and spoonable (40~60 minutes) … past 1.5 rock hard.</summary>
        public float Set => C01(FreezeMin / 45f) + C01((FreezeMin - 65) / 40f) * .8f;

        /// <summary>How much of the frozen top has been scraped up into flakes (1 at the 3~5 strokes).</summary>
        public float Fluffy => C01(Scrape / 3.5f);

        public void Reset()
        {
            Yuja = Lemon = Water = Ice = BlendSec = Pour = Freezer = FreezeMin = Scrape = Scoops = 0;
            Changed?.Invoke();
        }

        public static string FineOf(float sec) =>
            sec <= 0 ? "아직" : sec < 3 ? "얼음이 통째로 돌아요" : sec < 6 ? "굵은 얼음이 남았어요" : sec < 8 ? "조금 더 갈아요" : sec <= 12 ? "곱고 보송한 얼음이에요" : sec <= 15 ? "녹기 시작해요" : "주스처럼 녹았어요";

        public static string SetOf(float min) =>
            min <= 0 ? "아직" : min < 20 ? "아직 슬러시예요" : min < 40 ? "가장자리만 얼었어요" : min <= 60 ? "사각하게 얼었어요" : min <= 80 ? "단단해지고 있어요" : "돌처럼 꽁꽁 얼었어요";

        /// <summary>The result card's one line: the few amounts that make this dish. It has to fit the card (the sim measures it).</summary>
        public string Summary() => $"유자청 {Yuja:0}큰술 · 갈기 {BlendSec:0}초 · 얼리기 {FreezeMin:0}분 · {Scoops:0}스쿱";
    }

    internal static class YuzuSherbet
    {
        public static PotatoKitchen.CustomCourse Course(Recipe recipe)
        {
            var s = new YzState();
            var course = new PotatoKitchen.CustomCourse
            {
                Dish = "유자샤베트",
                Stage = recipe.Id,
                FinishLabel = "완성된 유자샤베트 보기",
                GoodLine = "사각사각 녹는 얼음에 유자 향이 확 퍼져. 레몬이 살짝 새콤하게 받쳐 줘!",
                BadLine = "음… 얼음이 덜 갈렸거나 너무 녹았어. 곱게 8~12초 갈고 40~60분만 얼려!",
            };
            s.Changed = () => course.Measure = s.Summary();
            course.Reset = s.Reset;
            course.DrawResult = (art, k) =>
            {
                YzGame.Served(art, s, 160, 112, k.Time);
                k.Parts.Draw(art);
            };
            course.Steps = new[]
            {
                new PotatoKitchen.StepDef
                {
                    Name = "블렌더에 유자청 · 레몬 · 물", Time = 40, Demo = PotatoKitchen.Demo.Tap,
                    Make = k => new YzBaseGame(k, s),
                    Desc = "블렌더에 유자청 2큰술을 떠 넣고, 레몬을 짠 뒤 레몬즙만 5ml(1작은술)를 계량하고 차가운 물 50ml를 부어요.",
                    Hint = "유자청 2 → 레몬 1 → 물 1", Clue = "원문 1~3 · 유자청 2큰술, 레몬즙 5ml, 차가운 물 50ml"
                },
                new PotatoKitchen.StepDef
                {
                    Name = "큰 얼음컵 다 넣기", Time = 30, Demo = PotatoKitchen.Demo.Tap,
                    Make = k => new YzIceGame(k, s),
                    Desc = "원문에 없어 정한 얼음 150g을 컵에 계량해 4번에 나눠 넣어요. 컵의 크기로 얼음 양을 정하지 않아요.",
                    Hint = "얼음 4번 털어 다 넣기", Clue = "원문 4 · 편의점 큰 얼음컵을 다 넣고"
                },
                new PotatoKitchen.StepDef
                {
                    Name = "곱게 갈기", Time = 30, Demo = PotatoKitchen.Demo.Hold,
                    Make = k => new YzBlendGame(k, s),
                    Desc = "누르고 있는 동안 블렌더가 돌아요. 얼음이 곱고 보송해지는 8~12초에 떼요. 너무 오래 갈면 녹아서 주스가 돼요.",
                    Hint = "누르고 갈기 → 8~12초에 떼기", Clue = "원문 4 · 믹서기에 갈아준다"
                },
                new PotatoKitchen.StepDef
                {
                    Name = "용기에 부어 조금 얼리기", Time = 40, Demo = PotatoKitchen.Demo.Tap,
                    Make = k => new YzFreezeGame(k, s),
                    Desc = "간 얼음을 용기에 붓고 냉동실에 넣어요. 40~60분은 확인 시작 시간이에요. 숟가락으로 떠질 때 꺼내고, 퍼지면 더 얼리며 단단하면 포크로 긁어요.",
                    Hint = "냉동실 1 → 40~60분에 누르기", Clue = "원문 5 · 냉동실에 조금 얼린다"
                },
                new PotatoKitchen.StepDef
                {
                    Name = "긁어 풀고 퍼 담기", Time = 35, Demo = PotatoKitchen.Demo.Tap,
                    Make = k => new YzScoopGame(k, s),
                    Desc = "숟가락으로 겉을 3~5번 긁어 사각하게 풀고, 스쿱으로 2~3번 떠서 유리 잔에 담아요.",
                    Hint = "긁기 3~5 → 스쿱 2~3", Clue = "원문 6 · 퍼서 먹으면 끝"
                }
            };
            course.Measure = s.Summary();
            return course;
        }
    }

    // ====================================================================== art
    /// <summary>
    /// B05 유자샤베트: a glass jar of 유자청 (amber syrup thick with shreds of peel), half a lemon, a cold 50ml glass, a tall
    /// clear convenience-store ice cup; a countertop blender whose jar shows the layers (syrup, juice, water, ice cubes)
    /// and then the whirling, the ice going to fine pale-yellow snow; a steel tray in the freezer frosting over; scraped
    /// flakes and round scoops in a footed glass.
    /// </summary>
    internal static class YzArt
    {
        private static readonly Color32 Out = KitchenArt.Out;
        public static readonly Color32 SyrupC = Hex("#d8891c"), PeelC = Hex("#ffd84a"), LemonC = Hex("#f4dc4a"), WaterC = Hex("#d4e8f0"),
            IceC = Hex("#e6f2f8"), SnowC = Hex("#fbf0c4"), SorbetC = Hex("#f6e08a"), GlassC = Hex("#cfe4ec");

        private static Color32 Shade(Color32 c, float l, int x, int y) => DongpoArt.Shade(c, l, x, y);
        private static float C01(float v) => Mathf.Clamp01(v);

        /// <summary>The colour of what is in the blender, once the ice is blitzed: pale yellow, deeper with more syrup.</summary>
        public static Color32 Sorbet(YzState s) => Mix(Mix(SnowC, SorbetC, C01(s.Yuja / 2f) * .8f), Hex("#fff8dc"), C01(1 - s.Yuja / 2f) * .4f);

        /// <summary>A short glass jar of 유자청 with a plain lid: amber syrup crowded with yellow shreds of peel.</summary>
        public static void YujaJar(PixelCanvas a, float cx, float by, float level, bool lid)
        {
            const int w = 30, h = 32;
            float x0 = Mathf.Round(cx - w / 2f), y0 = Mathf.Round(by - h);
            a.Ellipse(cx + 2, by + 1, w * .55f, 3, Rgba(0, 0, 0, .3f));
            a.FillRect(x0 - 1, y0 - 1, w + 2, h + 2, Out);
            float top = y0 + 3 + (1 - C01(level)) * (h - 6);
            for (int y = 0; y < h; y++)
            for (int x = 0; x < w; x++)
            {
                int px = (int)x0 + x, py = (int)y0 + y;
                bool edge = x == 0 || x == w - 1;
                Color32 c;
                if (py >= top)
                {
                    bool shred = Mathf.Abs(Mathf.Sin(x * .9f + y * .35f + Hash(x / 3, y / 2) * 3)) < .18f;
                    c = Shade(shred ? PeelC : SyrupC, .78f - (py - top) * .012f - x * .006f, px, py);
                }
                else
                    c = Mix(GlassC, Hex("#ffffff"), .2f);
                if (edge)
                    c = Mix(c, Hex("#ffffff"), .35f);
                a.Blend(px, py, c, py >= top ? 1 : .55f);
            }

            a.FillRect(x0 + 2, y0 + 3, 2, h - 6, Hex("#ffffff"), .35f);
            // The neck ring of the jar.
            a.FillRect(x0 + 1, y0, w - 2, 2, Mix(GlassC, Hex("#ffffff"), .4f), .7f);
            if (!lid)
            {
                // The lid set down beside the jar.
                a.Ellipse(x0 + w + 11, by - 2, 12, 4.5f, Out);
                a.Ellipse(x0 + w + 11, by - 3, 11, 3.5f, Hex("#d8d2c4"));
                a.Ellipse(x0 + w + 10, by - 4, 7, 1.6f, Hex("#f4f0e6"));
                return;
            }

            a.FillRect(x0 - 2, y0 - 6, w + 4, 7, Out);
            a.FillRect(x0 - 1, y0 - 5, w + 2, 5, Hex("#d8d2c4"));
            a.FillRect(x0 - 1, y0 - 5, w + 2, 1, Hex("#f4f0e6"));
        }

        /// <summary>Half a lemon lying cut face up: yellow rind, pale segments; <paramref name="squeezed"/> flattens it.</summary>
        public static void LemonHalf(PixelCanvas a, float cx, float cy, float squeezed)
        {
            float rx = 13, ry = 8.5f - squeezed * 2f;
            a.Ellipse(cx + 1, cy + 4, rx + 1, 3, Rgba(0, 0, 0, .3f));
            a.Ellipse(cx, cy + 2, rx + 1, ry + 1, Out);
            a.Ellipse(cx, cy + 2, rx, ry, Shade(LemonC, .62f, 0, 0));
            a.Ellipse(cx, cy, rx + .5f, ry * .7f + 1, Out);
            a.Ellipse(cx, cy, rx - .3f, ry * .7f, Shade(LemonC, .85f, 0, 0));
            a.Ellipse(cx, cy, rx - 1.8f, ry * .7f - 1.3f, Hex("#faf2b8"));
            for (int i = 0; i < 8; i++)
            {
                float ang = i / 8f * Mathf.PI * 2;
                for (float r = 1; r < rx - 2; r += .7f)
                    a.Blend(Mathf.RoundToInt(cx + Mathf.Cos(ang) * r), Mathf.RoundToInt(cy + Mathf.Sin(ang) * r * .62f), Hex("#f6e070"), .8f);
            }

            a.FillRect(cx, cy, 1, 1, Hex("#fffbe0"));
            if (squeezed > 0)
                for (int i = 0; i < 6; i++)
                    a.Blend(Mathf.RoundToInt(cx - 6 + Hash(i, 3) * 12), Mathf.RoundToInt(cy - 1 + Hash(5, i) * 3), Hex("#e8c838"), .6f);
        }

        /// <summary>
        /// The tall clear plastic cup of ice from the convenience store (no printing): a lid peeled off, cubes stacked
        /// inside to <paramref name="level"/> (0-1).
        /// </summary>
        public static void IceCup(PixelCanvas a, float cx, float by, float level, float tilt = 0)
        {
            const int w = 26, h = 34;
            float x0 = cx - w / 2f, y0 = by - h;
            for (int y = 0; y < h; y++)
            {
                float inset = y * 3f / h;
                for (int x = Mathf.RoundToInt(inset); x < w - inset; x++)
                {
                    float px = x0 + x + (h - y) * tilt, py = y0 + y;
                    bool edge = x <= inset + .9f || x >= w - inset - 1.5f || y == h - 1;
                    a.Blend(Mathf.RoundToInt(px), Mathf.RoundToInt(py), edge ? Mix(Out, GlassC, .35f) : Mix(GlassC, Hex("#ffffff"), .3f), edge ? .9f : .3f);
                }
            }

            // The cubes: rows of rounded squares from the bottom up.
            int rows = Mathf.RoundToInt(C01(level) * 5);
            for (int r = 0; r < rows; r++)
            for (int k = 0; k < 3; k++)
            {
                float x = x0 + 4 + k * 7 + (r % 2) * 2 + (h - (h - 5 - r * 6)) * tilt, y = by - 8 - r * 6;
                Cube(a, x + 3, y + 2, 3.2f, r * 3 + k);
            }

            a.FillRect(Mathf.Round(x0 + 3 + h * tilt), y0 + 4, 1, h - 8, Hex("#ffffff"), .5f);
            a.FillRect(Mathf.Round(x0 - 1 + h * tilt), y0 - 1, w + 2, 2, Mix(Out, GlassC, .3f));
        }

        /// <summary>One ice cube: a rounded pale-blue square with a bright corner.</summary>
        public static void Cube(PixelCanvas a, float cx, float cy, float r, int seed, float melt = 0)
        {
            float rr = r * (1 - melt * .5f);
            int x0 = Mathf.RoundToInt(cx - rr), y0 = Mathf.RoundToInt(cy - rr), s = Mathf.Max(2, Mathf.RoundToInt(rr * 2));
            a.FillRect(x0 - 1, y0, s + 2, s, Mix(Out, IceC, .45f), .8f);
            a.FillRect(x0, y0 - 1, s, s + 2, Mix(Out, IceC, .45f), .8f);
            a.FillRect(x0, y0, s, s, Shade(IceC, .8f - Hash(seed, 7) * .1f, x0, y0));
            a.FillRect(x0 + 1, y0 + 1, Mathf.Max(1, s / 2), 1, Hex("#ffffff"), .9f);
            a.FillRect(x0 + s - 1, y0 + 1, 1, s - 1, Hex("#a8c8d8"), .6f);
        }

        public const float BlX = 150, BlBy = 154;

        /// <summary>
        /// The countertop blender: a heavy base with a dial and a button, a glass jar on it with a lid. <paramref name="inside"/>
        /// draws the contents (origin at the jar's floor centre, given the jar half-width per y).
        /// </summary>
        public static void Blender(PixelCanvas a, float run, float time, System.Action<PixelCanvas> inside)
        {
            float cx = BlX, by = BlBy;
            float shake = run > 0 ? Mathf.Sin(time * 70) * .6f * run : 0;
            // Base.
            a.Ellipse(cx + 4, by + 2, 34, 5, Rgba(0, 0, 0, .35f));
            a.FillRect(cx - 27, by - 26, 54, 27, Out);
            for (int y = 0; y < 25; y++)
            for (int x = 0; x < 52; x++)
            {
                float inset = y < 4 ? 4 - y : 0;
                if (x < inset || x >= 52 - inset)
                    continue;
                a.Blend((int)(cx - 26) + x, (int)(by - 25) + y, Sh(KitchenArt.Iron, .55f - x * .006f + (y < 3 ? .2f : 0), x, y));
            }

            a.Ellipse(cx - 10, by - 13, 5, 5, Out);
            a.Ellipse(cx - 10, by - 13, 4, 4, KitchenArt.Steel[3]);
            float ang = run > 0 ? time * 0 + 1.2f : -1.2f;
            a.FillRect(Mathf.Round(cx - 10 + Mathf.Cos(ang) * 2.5f), Mathf.Round(by - 13 + Mathf.Sin(ang) * 2.5f), 1, 1, Out);
            a.FillRect(cx + 4, by - 16, 12, 6, Out);
            a.FillRect(cx + 5, by - 15, 10, 4, run > 0 ? Hex("#7ae08a") : Hex("#3a5a40"));
            // Jar: wider at the top, a spout left and a handle right.
            float jx = cx + shake, jtop = by - 96, jbot = by - 28;
            for (int y = (int)jtop; y <= jbot; y++)
            {
                float hw = HalfW(y);
                for (int x = Mathf.FloorToInt(jx - hw - 1); x <= jx + hw + 1; x++)
                {
                    float d = Mathf.Abs(x + .5f - jx) - hw;
                    if (d > 1)
                        continue;
                    if (d > 0 || y == (int)jbot)
                        a.Blend(x, y, Mix(Out, GlassC, .3f), .9f);
                    else
                        a.Blend(x, y, Mix(GlassC, Hex("#ffffff"), .25f), .22f);
                }
            }

            inside?.Invoke(a);
            // Glass highlights over the contents, then the handle and lid.
            for (int y = (int)jtop + 6; y < jbot - 4; y++)
                a.Blend(Mathf.RoundToInt(jx - HalfW(y) + 3), y, Hex("#ffffff"), .45f);
            for (int y = (int)jtop + 14; y < jbot - 16; y++)
            {
                a.FillRect(Mathf.Round(jx + HalfW(y) + 1), y, 1, 1, Out);
                a.FillRect(Mathf.Round(jx + HalfW(y) + 9), y, 1, 1, Out);
            }

            a.FillRect(Mathf.Round(jx + HalfW(jtop + 14) + 1), jtop + 13, 9, 2, Out);
            a.FillRect(Mathf.Round(jx + HalfW(jbot - 16) + 1), jbot - 16, 9, 2, Out);
            for (int y = (int)jtop + 15; y < jbot - 16; y++)
                a.FillRect(Mathf.Round(jx + HalfW(y) + 2), y, 7, 1, Sh(KitchenArt.Iron, .5f, 0, y), .9f);
            a.FillRect(Mathf.Round(jx - 23), jtop - 6, 46, 7, Out);
            a.FillRect(Mathf.Round(jx - 22), jtop - 5, 44, 5, Sh(KitchenArt.Iron, .55f, 0, 0));
            a.FillRect(Mathf.Round(jx - 22), jtop - 5, 44, 1, Sh(KitchenArt.Iron, .9f, 0, 0));
            a.FillRect(Mathf.Round(jx - 5), jtop - 9, 10, 4, Out);
            a.FillRect(Mathf.Round(jx - 4), jtop - 8, 8, 3, Sh(KitchenArt.Iron, .7f, 0, 0));
        }

        private static readonly PixelSprite[] pourJar = new PixelSprite[11];

        /// <summary>
        /// The blender jar off its base, as a sprite (origin at the jar's centre) so it can be tipped: glass walls,
        /// the handle, and the snow inside to <paramref name="level"/> (0-1).
        /// </summary>
        public static PixelSprite PourJar(float level, Color32 fill)
        {
            int k = Mathf.Clamp(Mathf.RoundToInt(level * 10), 0, 10);
            return pourJar[k] ??= Make(56, 72, (x, y) =>
            {
                float hw = Mathf.Lerp(21, 15, y / 68f);
                float d = Mathf.Abs(x + .5f - 22) - hw;
                if (y >= 2 && y <= 68 && d <= 1)
                {
                    if (d > 0 || y == 68)
                        return Mix(Out, GlassC, .3f);
                    float top = 68 - k / 10f * 52;
                    if (y >= top)
                        return Hash(x * 3, y * 5) < .12f ? Hex("#ffffff") : Shade(fill, .86f - (x - 22) / hw * .08f, x, y);
                    return Mix(GlassC, Hex("#ffffff"), .2f);
                }

                // The lid band at the top and the handle on the right.
                if (y < 2 && Mathf.Abs(x - 22) <= 22)
                    return Sh(KitchenArt.Iron, .55f, x, y);
                float hx = 22 + Mathf.Lerp(21, 15, y / 68f);
                if (y > 12 && y < 52 && x > hx + 1 && x < hx + 10 && (x < hx + 3 || x > hx + 8 || y < 15 || y > 49))
                    return Sh(KitchenArt.Iron, .5f, x, y);
                return None;
            }, Out);
        }

        /// <summary>The jar's half-width at screen row <paramref name="y"/> (it flares from 16 at the floor to 21 at the rim).</summary>
        public static float HalfW(float y) => Mathf.Lerp(21, 15, C01((y - (BlBy - 96)) / 68f));

        public static float JarFloor => BlBy - 29;

        /// <summary>
        /// What is in the jar: the syrup pooled at the bottom, the lemon and water over it, the ice cubes piled on top; while
        /// running a whirlpool; once blended a column of fine pale-yellow snow (or thin juice if it went too long).
        /// </summary>
        public static void JarFill(PixelCanvas a, YzState s, float run, float time, float shake)
        {
            float cx = BlX + shake, floor = JarFloor;
            float liquid = s.Yuja * 4 + s.Lemon * 2 + s.Water * 9;
            float fine = s.Fine;
            if (fine <= 0)
            {
                // Layers: the amber syrup on the floor, cloudy lemon-water over it.
                for (int y = 0; y < liquid; y++)
                {
                    int py = Mathf.RoundToInt(floor - y);
                    float hw = HalfW(py) - 1;
                    bool syrup = y < s.Yuja * 4;
                    Color32 c = syrup ? SyrupC : Mix(WaterC, LemonC, C01(s.Lemon) * .25f + C01(s.Yuja) * .12f);
                    for (int x = Mathf.FloorToInt(cx - hw); x <= cx + hw; x++)
                    {
                        bool shred = syrup && Mathf.Abs(Mathf.Sin(x * .9f + y * .6f)) < .2f;
                        a.Blend(x, py, Shade(shred ? PeelC : c, .8f - (x - cx) / hw * .1f, x, py), syrup ? .95f : .7f);
                    }
                }

                // The ice heaped on top of the liquid.
                int n = Mathf.RoundToInt(s.Ice * 6);
                for (int i = 0; i < n; i++)
                {
                    int row = i / 4, k = i % 4;
                    float y = floor - 4 - row * 6.5f, hw = HalfW(y) - 5;
                    float x = cx - hw + k * (hw * 2 / 3f) + (row % 2) * 2.5f + (Hash(i, 9) - .5f) * 2;
                    Cube(a, x, y, 3.3f, i);
                }

                return;
            }

            // Blitzed: snow from the floor up, its height shrinking as it melts down to juice.
            float snowH = Mathf.Lerp(liquid + s.Ice * 6 * 1.3f, liquid + s.Ice * 6 * .9f, C01(fine)) * (fine > 1 ? 1 - (fine - 1) * .9f : 1);
            float melt = C01(fine - 1) / .6f;
            Color32 snow = Mix(Sorbet(s), Mix(SyrupC, LemonC, .5f), melt * .5f);
            for (int y = 0; y < snowH; y++)
            {
                int py = Mathf.RoundToInt(floor - y);
                float hw = HalfW(py) - 1;
                for (int x = Mathf.FloorToInt(cx - hw); x <= cx + hw; x++)
                {
                    float grain = Hash(x * 3 + (int)(time * (run > 0 ? 30 : 0)), py * 5);
                    Color32 c = snow;
                    if (grain < .12f * (1 - melt))
                        c = Hex("#ffffff");
                    else if (grain > .94f)
                        c = PeelC;
                    a.Blend(x, py, Shade(c, .86f - (x - cx) / hw * .08f - (y < 3 ? .1f : 0), x, py), .95f);
                }
            }

            // Leftover lumps of ice when it has not gone long enough.
            if (fine < 1)
                for (int i = 0; i < (1 - fine) * 14; i++)
                {
                    float y = floor - 4 - Hash(i, 3) * (snowH - 6), hw = HalfW(y) - 5;
                    Cube(a, cx - hw + Hash(5, i) * hw * 2, y, 2.6f, i, fine * .5f);
                }
        }

        /// <summary>The whirlpool while the blender runs: the contents rising up the walls in a swirl, a dip in the middle.</summary>
        public static void Vortex(PixelCanvas a, YzState s, float time, float shake)
        {
            float cx = BlX + shake, floor = JarFloor;
            for (int i = 0; i < 26; i++)
            {
                float t = time * 9 + i * .7f, y = floor - 8 - (i * 2.3f % 40);
                float hw = HalfW(y) - 3;
                float x = cx + Mathf.Sin(t) * hw;
                Color32 c = s.Fine > .4f ? Sorbet(s) : IceC;
                a.FillRect(Mathf.Round(x), Mathf.Round(y), 2, 1, Hex("#ffffff"), .7f);
                if (s.Fine < .5f && i % 3 == 0)
                    Cube(a, x, y, 2.4f, i);
                else
                    a.FillRect(Mathf.Round(x - 1), Mathf.Round(y + 1), 2, 1, c, .9f);
            }
        }

        /// <summary>
        /// A shallow steel tray from above, with the blitzed ice in it: loose slush, then frost creeping in from the walls
        /// as it sets, hard glassy ice past an hour; <paramref name="scrape"/> lifts the top into fluffy flakes.
        /// </summary>
        public static void Tray(PixelCanvas a, float cx, float cy, float w, float h, YzState s, float scrape, float scooped)
        {
            float x0 = Mathf.Round(cx - w / 2), y0 = Mathf.Round(cy - h / 2);
            a.Ellipse(cx + 4, cy + h / 2 + 3, w * .52f, 4, Rgba(0, 0, 0, .3f));
            a.FillRect(x0 - 2, y0 - 2, w + 4, h + 4, Out);
            a.FillRect(x0 - 1, y0 - 1, w + 2, h + 2, Sh(KitchenArt.Steel, .78f, 0, 0));
            a.FillRect(x0 + 2, y0 + 2, w - 4, h - 4, Out);
            if (s.Pour <= 0)
            {
                a.FillRect(x0 + 3, y0 + 3, w - 6, h - 6, Sh(KitchenArt.Steel, .45f, 0, 0));
                return;
            }

            float set = s.Set, fill = C01(s.Pour);
            Color32 slush = Sorbet(s);
            for (int y = (int)y0 + 3; y < y0 + h - 3; y++)
            for (int x = (int)x0 + 3; x < x0 + w - 3; x++)
            {
                float u = (x - x0 - 3) / (w - 6), v = (y - y0 - 3) / (h - 6);
                if (u > fill)
                {
                    a.Blend(x, y, Sh(KitchenArt.Steel, .45f, x, y));
                    continue;
                }

                float edge = Mathf.Min(Mathf.Min(u, 1 - u), Mathf.Min(v, 1 - v));
                // Frost creeps in from the walls as it freezes.
                float frost = C01(set * 1.6f - edge * 4);
                Color32 c = Mix(slush, Hex("#fff9e8"), frost * .5f);
                if (set > 1.2f)
                    c = Mix(c, Hex("#e8d47a"), C01(set - 1.2f) * .6f);
                float grain = Hash(x * 7, y * 3);
                float light = .84f - v * .1f;
                if (set < .3f)
                    light += Mathf.Sin(x * .4f + y * .2f) * .04f;
                else if (grain < .1f + frost * .15f)
                    c = Hex("#ffffff");
                if (set > 1.2f && grain > .9f)
                    c = Mix(c, Hex("#c8e0e8"), .5f);
                // Scraped: rows of curled flakes ploughed up across the surface.
                if (scrape > 0 && u < C01(scrape / 4f) * 1.05f && Mathf.Abs(Mathf.Sin(v * 22 + u * 3)) < .45f)
                {
                    c = Mix(c, Hex("#fffbe8"), .5f);
                    light += .08f;
                }

                if (scooped > 0)
                {
                    float hole = Sq((u - .28f) / .2f) + Sq((v - .5f) / .38f), rr = C01(scooped / 3f) * 1.3f;
                    if (hole < rr)
                    {
                        // Inside the dip: shaded on the upper wall, lit at the bottom, the scoop's ridges.
                        float dv = (v - .5f) / .38f;
                        c = Mix(slush, Hex("#d8b450"), .2f);
                        light += -.16f + dv * .16f + (Mathf.Abs(Mathf.Sin(u * 40)) < .2f ? .05f : 0);
                    }
                    else if (hole < rr + .25f)
                        light += .1f;
                }

                a.Blend(x, y, Shade(c, light, x, y));
            }
        }

        /// <summary>One round scoop of sorbet: a dome of fine pale-yellow ice crystals with a ridge from the scoop.</summary>
        public static void Scoop(PixelCanvas a, float cx, float cy, float r, YzState s, int seed)
        {
            Color32 c0 = Sorbet(s);
            for (int y = Mathf.FloorToInt(cy - r - 1); y <= cy + r * .7f + 1; y++)
            for (int x = Mathf.FloorToInt(cx - r - 1); x <= cx + r + 1; x++)
            {
                float dx = (x + .5f - cx) / r, dy = (y + .5f - cy) / r;
                float e = dx * dx + dy * dy + (Vn(x / 1.5f + seed, y / 1.5f) - .5f) * .25f;
                if (dy > .7f || e > 1.18f)
                    continue;
                if (e > 1)
                {
                    a.Blend(x, y, Out, .8f);
                    continue;
                }

                Color32 c = c0;
                float grain = Hash(x * 5 + seed, y * 3);
                if (grain < .14f)
                    c = Hex("#ffffff");
                else if (grain > .95f)
                    c = PeelC;
                float light = .9f - dy * .2f - dx * .12f + (Mathf.Abs(dx + dy * .5f - .2f) < .08f ? .1f : 0);
                a.Blend(x, y, Shade(c, light, x, y));
            }

            a.FillRect(Mathf.Round(cx - r * .85f), Mathf.Round(cy + r * .7f), Mathf.Round(r * 1.7f), 1, Out, .6f);
        }

        /// <summary>A footed glass coupe (dessert glass): the bowl, a short stem, a round foot; <paramref name="inside"/> fills it.</summary>
        public static void Coupe(PixelCanvas a, float cx, float rimY, float rx, System.Action<PixelCanvas> inside)
        {
            float ry = rx * .3f, depth = rx * .55f;
            a.Ellipse(cx + 4, rimY + depth + 26, rx * .7f, 4, Rgba(0, 0, 0, .3f));
            // Stem and foot.
            a.FillRect(cx - 3, rimY + depth, 6, 20, Mix(Out, GlassC, .3f));
            a.FillRect(cx - 2, rimY + depth, 4, 20, Mix(GlassC, Hex("#ffffff"), .2f), .6f);
            a.Ellipse(cx, rimY + depth + 22, rx * .6f + 1, 4 + 1, Mix(Out, GlassC, .3f));
            a.Ellipse(cx, rimY + depth + 22, rx * .6f, 4, Mix(GlassC, Hex("#ffffff"), .3f));
            // Bowl: half ellipse below the rim.
            for (int y = Mathf.FloorToInt(rimY - ry); y <= rimY + depth + 1; y++)
            for (int x = Mathf.FloorToInt(cx - rx - 1); x <= cx + rx + 1; x++)
            {
                float u = (x + .5f - cx) / rx;
                float rim = Sq(u) + Sq((y + .5f - rimY) / ry);
                bool below = y + .5f >= rimY && Sq(u) + Sq((y + .5f - rimY) / depth) <= 1;
                bool inBowl = rim <= 1 || below;
                if (!inBowl)
                {
                    if (rim <= 1.15f || y + .5f >= rimY && Sq(u * .97f) + Sq((y - .5f - rimY) / depth) <= 1)
                        a.Blend(x, y, Mix(Out, GlassC, .3f), .85f);
                    continue;
                }

                a.Blend(x, y, Mix(GlassC, Hex("#ffffff"), .2f), rim <= 1 && y < rimY ? .25f : .4f);
            }

            inside?.Invoke(a);
            // Front glass over the contents: a faint tint and a highlight.
            for (int y = Mathf.FloorToInt(rimY + 1); y <= rimY + depth; y++)
            for (int x = Mathf.FloorToInt(cx - rx); x <= cx + rx; x++)
            {
                float u = (x + .5f - cx) / rx;
                if (Sq(u) + Sq((y + .5f - rimY) / depth) > 1)
                    continue;
                a.Blend(x, y, GlassC, .18f);
                if (Mathf.Abs(u + .62f) < .05f)
                    a.Blend(x, y, Hex("#ffffff"), .6f);
            }

            for (int x = Mathf.FloorToInt(cx - rx); x <= cx + rx; x++)
            {
                float u = (x + .5f - cx) / rx, yy = rimY + Mathf.Sqrt(Mathf.Max(0, 1 - u * u)) * ry;
                a.Blend(x, Mathf.RoundToInt(yy), Mix(Out, GlassC, .3f), .8f);
            }
        }
    }

    // ====================================================================== games
    internal abstract class YzGame : PhaseGame
    {
        protected readonly YzState S;

        protected YzGame(KitchenContext k, YzState s) : base(k) => S = s;

        protected static Color32 Shade(Color32 c, float l, int x, int y) => DongpoArt.Shade(c, l, x, y);

        protected override void Commit() => S.Changed?.Invoke();

        protected static void Before(YzState s, int step)
        {
            if (step > 1 && s.Water <= 0)
            {
                s.Yuja = 2;
                s.Lemon = s.Water = 1;
            }

            if (step > 2 && s.Ice <= 0)
                s.Ice = 4;
            if (step > 3 && s.BlendSec <= 0)
                s.BlendSec = 10;
            if (step > 4 && s.FreezeMin <= 0)
            {
                s.Pour = s.Freezer = 1;
                s.FreezeMin = 50;
            }
        }

        /// <summary>The blender with its contents; <paramref name="run"/> 0-1 spins it.</summary>
        protected void Blender(PixelCanvas a, float run)
        {
            float shake = run > 0 ? Mathf.Sin(K.Time * 70) * .6f * run : 0;
            YzArt.Blender(a, run, K.Time, c =>
            {
                YzArt.JarFill(c, S, run, K.Time, shake);
                if (run > .3f)
                    YzArt.Vortex(c, S, K.Time, shake);
            });
        }

        public static void Served(PixelCanvas a, YzState s, float cx, float cy, float time)
        {
            YzArt.Coupe(a, cx, cy - 14, 40, c =>
            {
                int n = Mathf.RoundToInt(Mathf.Clamp(s.Scoops, 0, 4));
                for (int i = 0; i < n; i++)
                {
                    float x = cx + (n == 1 ? 0 : (i - (n - 1) / 2f) * 20), y = cy - 16 - (i == 1 && n == 3 ? 8 : 0);
                    YzArt.Scoop(c, x, y, 13, s, i * 7);
                }
            });
            // Cold mist curling off the ice.
            for (int i = 0; i < 6; i++)
            {
                float t = (time * .4f + i / 6f) % 1;
                a.FillRect(Mathf.Round(cx - 30 + i * 12 + Mathf.Sin(t * 6 + i) * 3), Mathf.Round(cy - 38 - t * 16), 3, 1, Hex("#ffffff"), .3f * (1 - t));
            }
        }
    }

    // ====================================================================== 1. 유자청 · 레몬 · 물
    internal sealed class YzBaseGame : YzGame
    {
        private static readonly Vector2 JarAt = new Vector2(222, 156), LemonAt = new Vector2(282, 112), WaterAt = new Vector2(290, 160);

        public YzBaseGame(KitchenContext k, YzState s) : base(k, s)
        {
            S.Reset();
            Add(new Phase
            {
                Key = "yuja", Label = "유자청 (큰술)", Max = 5, Lo = 2, Hi = 2, Zone = "2큰술", Sound = Sfx.Drip, Act = .55f,
                Set = v => S.Yuja = v, Text = v => $"{v:0}큰술",
                Note = v => v < 2 ? "유자청이 모자라 맹맹한 얼음이에요" : "유자청이 많아 너무 달고 끈적해요"
            });
            Add(new Phase
            {
                Key = "lemon", Label = "레몬즙 (작은술)", Max = 3, Lo = 1, Hi = 1, Zone = "5ml", Sound = Sfx.Drip, Act = .55f,
                Set = v => S.Lemon = v, Text = v => $"{v * 5:0}ml",
                Note = v => v < 1 ? "레몬을 빠뜨려 단맛만 나요" : "레몬즙이 많아 너무 시어요"
            });
            Add(new Phase
            {
                Key = "water", Label = "차가운 물 50ml", Max = 3, Lo = 1, Hi = 1, Zone = "50ml", Sound = Sfx.Pour, Act = .6f,
                Set = v => S.Water = v, Text = v => $"{v * 50:0}ml",
                Note = v => v < 1 ? "물이 없어 얼음이 안 갈려요" : "물이 많아 샤베트가 묽어요"
            });
        }

        protected override string Hint => "유자청 2 → 레몬 1 → 물 1";
        protected override string GoodNote() => "유자청 2큰술, 레몬즙 5ml, 찬물 50ml를 담았어요";

        public override void Skip()
        {
            S.Yuja = 2;
            S.Lemon = S.Water = 1;
        }

        public override void Art(PixelCanvas a)
        {
            Blender(a, 0);
            YzArt.YujaJar(a, JarAt.x, JarAt.y, 1 - S.Yuja * .15f, false);
            EggplantArt.Plate(a, LemonAt.x, LemonAt.y + 6, 20, 8);
            if (!(Is("lemon") && Acting))
                YzArt.LemonHalf(a, LemonAt.x, LemonAt.y, S.Lemon > 0 ? 1 : 0);
            if (!(Is("water") && Acting))
                JokbalArt.GlassCup(a, WaterAt.x, WaterAt.y, 18, 24, YzArt.WaterC, S.Water > 0 ? 0 : .9f, true);
        }

        public override void ArtTop(PixelCanvas a)
        {
            float jx = YzArt.BlX;
            if (Is("yuja") && Acting)
            {
                float t = T, k = Mathf.Min(1, t * 1.6f);
                DongpoArt.Spoon(a, Mathf.Lerp(JarAt.x, jx + 4, k), Mathf.Lerp(JarAt.y - 30, YzArt.BlBy - 104, k), YzArt.SyrupC, t > .6f ? (t - .6f) * 2.5f : 0);
                if (t > .6f)
                    for (float y = YzArt.BlBy - 100; y < YzArt.JarFloor - S.Yuja * 4; y += 1)
                        a.FillRect(jx + 1, y, 2, 1, YzArt.SyrupC, .8f * (1 - (t - .6f) * 2));
            }

            if (Is("lemon") && Acting)
            {
                // Lifted over the jar and squeezed: the half flattens, juice drips.
                float t = T, k = Mathf.Min(1, t * 2);
                float x = Mathf.Lerp(LemonAt.x, jx + 2, k), y = Mathf.Lerp(LemonAt.y, YzArt.BlBy - 112, k);
                YzArt.LemonHalf(a, x, y, t > .5f ? (t - .5f) * 2 : 0);
                if (t > .5f)
                    for (int i = 0; i < 5; i++)
                        a.FillRect(Mathf.Round(x - 2 + i), Mathf.Round(y + 8 + ((K.Time * 60 + i * 9) % 30)), 1, 2, YzArt.LemonC, .9f);
                a.Blit(HandDown, Mathf.Round(x - 10), Mathf.Round(y - 18 + (t > .5f ? 2 : 0)));
            }

            if (Is("water") && Acting)
            {
                float t = T, r = -1.7f * Mathf.Sin(Mathf.Min(1, t * 1.4f) * Mathf.PI * .5f);
                float x = jx + 26, y = YzArt.BlBy - 116;
                JokbalArt.GlassCup(a, x, y, 18, 24, YzArt.WaterC, 1 - t, true);
                if (t > .3f)
                    for (float yy = y + 4; yy < YzArt.JarFloor - 12; yy++)
                        a.FillRect(Mathf.Round(x - 10 + Mathf.Sin(yy * .5f + K.Time * 20) * .4f), yy, 2, 1, Mix(YzArt.WaterC, Hex("#ffffff"), .3f), .85f);
            }

            if (Done || Acting)
                return;
            if (Is("yuja") && S.Yuja < 2)
                Arrow(a, JarAt.x, JarAt.y - 40);
            else if (Is("lemon") && S.Lemon < 1)
                Arrow(a, LemonAt.x, LemonAt.y - 14);
            else if (Is("water") && S.Water < 1)
                Arrow(a, WaterAt.x, WaterAt.y - 30);
        }
    }

    // ====================================================================== 2. 얼음컵
    internal sealed class YzIceGame : YzGame
    {
        private static readonly Vector2 CupAt = new Vector2(262, 154);

        public YzIceGame(KitchenContext k, YzState s) : base(k, s)
        {
            Before(S, 2);
            S.Ice = 0;
            Add(new Phase
            {
                Key = "ice", Label = "얼음 털어 넣기", Max = 4, Lo = 4, Hi = 4, Zone = "컵이 빌 때까지", Sound = Sfx.Plop, Act = .5f,
                Set = v => S.Ice = v, Text = v => v >= 4 ? "다 넣었어요" : $"{v:0}번 · 컵에 {4 - v:0}번 남았어요",
                Note = v => "얼음을 다 넣지 않아 샤베트가 묽어요"
            });
        }

        protected override string Hint => "얼음 4번 털어 다 넣기";
        protected override string GoodNote() => "큰 얼음컵을 다 넣었어요";
        public override void Skip() => S.Ice = 4;

        public override void Art(PixelCanvas a)
        {
            Blender(a, 0);
            if (!(Is("ice") && Acting))
                YzArt.IceCup(a, CupAt.x, CupAt.y, 1 - S.Ice / 4f);
        }

        public override void ArtTop(PixelCanvas a)
        {
            if (Is("ice") && Acting)
            {
                // Tipped over the jar, cubes tumbling out.
                float t = T, k = Mathf.Min(1, t * 2.2f);
                float x = Mathf.Lerp(CupAt.x, YzArt.BlX + 34, k), y = Mathf.Lerp(CupAt.y, YzArt.BlBy - 96, k);
                YzArt.IceCup(a, x, y, 1 - (S.Ice - 1 + t) / 4f, -.5f * k);
                if (t > .4f)
                    for (int i = 0; i < 4; i++)
                    {
                        float f = (t - .4f) / .6f + i * .15f;
                        YzArt.Cube(a, x - 30 - i * 3, y - 10 + f * 50, 3.2f, i);
                    }
            }

            if (Done || Acting)
                return;
            if (Is("ice") && S.Ice < 4)
                Arrow(a, CupAt.x, CupAt.y - 44);
        }
    }

    // ====================================================================== 3. 갈기
    internal sealed class YzBlendGame : YzGame
    {
        private float run;

        public YzBlendGame(KitchenContext k, YzState s) : base(k, s)
        {
            Before(S, 3);
            S.BlendSec = 0;
            Add(new Phase
            {
                Key = "blend", Label = "블렌더 갈기 (초)", Kind = PhaseKind.Hold, Max = 20, Lo = 8, Hi = 12, Rate = 2, Zone = "8~12초", Mid = 70, Far = 35,
                Sound = Sfx.Grate, Shout = "떼기!", Set = v => S.BlendSec = v, Text = v => $"{v:0}초 · " + YzState.FineOf(v),
                Note = v => v < 8 ? "덜 갈아 얼음 덩어리가 씹혀요" : "너무 오래 갈아 얼음이 녹아 주스가 됐어요"
            });
        }

        protected override string Hint => "누르고 갈기 → 8~12초에 떼기";
        protected override string GoodNote() => $"{S.BlendSec:0}초 곱게 갈았어요";
        public override void Skip() => S.BlendSec = 10;

        protected override void Tick(float dt)
        {
            run = Holding ? Mathf.Min(1, run + dt * 5) : Mathf.Max(0, run - dt * 3);
            if (Holding && R < dt * 3)
                K.Play(Sfx.Grate);
        }

        public override void Art(PixelCanvas a) => Blender(a, run);

        public override void ArtTop(PixelCanvas a)
        {
            if (run > 0)
                for (int i = 0; i < 3; i++)
                    a.FillRect(Mathf.Round(YzArt.BlX - 34 - i * 4), Mathf.Round(YzArt.BlBy - 60 + i * 8 + Mathf.Sin(K.Time * 40 + i) * 2), 3, 1, Hex("#ffffff"), .5f * run);
            if (Done || Holding || S.BlendSec > 0)
                return;
            Arrow(a, YzArt.BlX + 10, YzArt.BlBy - 34);
        }
    }

    // ====================================================================== 4. 부어 얼리기
    internal sealed class YzFreezeGame : YzGame
    {
        private static readonly Vector2 TrayAt = new Vector2(150, 118);
        private static readonly Vector2 ClockAt = new Vector2(42, 84);

        public YzFreezeGame(KitchenContext k, YzState s) : base(k, s)
        {
            Before(S, 4);
            S.Pour = S.Freezer = S.FreezeMin = 0;
            Add(new Phase
            {
                Key = "pour", Label = "용기에 붓기", Kind = PhaseKind.Anim, Dur = 1.6f, Graded = false,
                Set = v => S.Pour = v, Text = v => v < 1 ? "붓는 중" : "다 부었어요"
            });
            Add(new Phase
            {
                Key = "freezer", Label = "냉동실에 넣기", Max = 2, Lo = 1, Hi = 1, Zone = "1번", Sound = Sfx.Stamp, Act = .6f,
                Set = v => S.Freezer = v, Text = v => v >= 1 ? "넣었어요" : "아직", Note = v => "냉동실에 넣지 않았어요"
            });
            Add(new Phase
            {
                Key = "freeze", Label = "조금 얼리기", Kind = PhaseKind.Timed, Max = 120, Lo = 40, Hi = 60, Rate = 9, Zone = "40~60분", Sound = Sfx.Tick,
                Weight = 2, Shout = "사각해요!", Set = v => S.FreezeMin = v, Text = v => $"{v:0}분 · " + YzState.SetOf(v),
                Note = v => v < 40 ? "덜 얼려 금세 녹아 물이 돼요" : "너무 얼려 돌처럼 딱딱해 안 퍼져요"
            });
        }

        protected override string Hint => "냉동실 1 → 40~60분에 누르기";
        protected override string GoodNote() => $"냉동실에서 {S.FreezeMin:0}분 사각하게 얼렸어요";

        public override void Skip()
        {
            S.Pour = S.Freezer = 1;
            S.FreezeMin = 50;
        }

        public override void Art(PixelCanvas a)
        {
            if (!Reached("freeze") || S.Freezer <= 0)
            {
                // On the counter: the jar tipped over the tray, then the tray lifted into the freezer.
                YzArt.Tray(a, TrayAt.x, TrayAt.y + 14, 112, 52, S, 0, 0);
                if (S.Pour < 1)
                {
                    float t = S.Pour, r = -1.9f * Mathf.Min(1, t * 2);
                    float jx = TrayAt.x + 70, jy = TrayAt.y - 50;
                    // The blender jar held over the tray and tipped, the snow sliding out of the spout.
                    a.BlitRotated(YzArt.PourJar(1 - t, YzArt.Sorbet(S)), jx, jy, r, -22, -36);
                    if (t > .25f)
                        for (float y = jy; y < TrayAt.y + 8; y++)
                            a.FillRect(Mathf.Round(jx - 30 + Mathf.Sin(y * .3f) * 1.5f), y, 6, 1, YzArt.Sorbet(S), .9f);
                }

                return;
            }

            // The freezer from the front, door swung open to the left: the white cabinet and its grey gasket, a frosty
            // blue-white inside with a shadow under the top, the tray on the wire shelf.
            float frost = Mathf.Clamp01(S.FreezeMin / 80f);
            a.FillRect(78, 34, 170, 136, KitchenArt.Out);
            a.FillRect(79, 35, 168, 134, Hex("#eef0ee"));
            a.FillRect(79, 35, 168, 3, Hex("#ffffff"));
            a.FillRect(89, 45, 150, 116, KitchenArt.Out);
            a.FillRect(90, 46, 148, 114, Hex("#6a7078"));
            for (int y = 49; y < 157; y++)
            for (int x = 93; x < 235; x++)
            {
                float u = (x - 93) / 142f, v = (y - 49) / 108f;
                Color32 c = Mix(Hex("#dceaf0"), Hex("#9ab8c8"), Mathf.Abs(u - .5f) * .7f + v * .2f);
                c = Mix(c, Hex("#6a8494"), Mathf.Clamp01(1 - v * 5) * .45f);
                if (Hash(x * 3, y * 7) < .03f + frost * .05f * (1 - v))
                    c = Hex("#ffffff");
                a.Blend(x, y, Shade(c, .86f, x, y));
            }

            // Frost growing along the top and the side walls.
            for (int x = 93; x < 235; x++)
                a.FillRect(x, 49, 1, Mathf.Round(1 + frost * 5 * Hash(x, 1)), Hex("#ffffff"), .85f);
            for (int y = 49; y < 157; y++)
            {
                a.FillRect(93, y, Mathf.Round(1 + frost * 3 * Hash(1, y)), 1, Hex("#ffffff"), .7f);
                a.FillRect(Mathf.Round(234 - frost * 3 * Hash(2, y)), y, 4, 1, Hex("#ffffff"), .7f);
            }

            // The wire shelf, then the tray on it.
            for (int x = 95; x < 233; x += 5)
                a.FillRect(x, 140, 1, 9, KitchenArt.Steel[3]);
            a.FillRect(93, 140, 142, 1, KitchenArt.Steel[4]);
            a.FillRect(93, 148, 142, 1, KitchenArt.Steel[2]);
            YzArt.Tray(a, 164, 118, 112, 42, S, 0, 0);
            // The open door on the left, seen edge-on with its handle and a shelf of the door rack.
            a.FillRect(46, 30, 34, 144, KitchenArt.Out);
            for (int y = 31; y < 173; y++)
            for (int x = 47; x < 79; x++)
                a.Blend(x, y, Shade(Hex("#f2f4f2"), .9f - (x - 47) * .006f, x, y));
            a.FillRect(73, 31, 6, 142, Hex("#9aa0a4"));
            a.FillRect(52, 96, 4, 26, KitchenArt.Out);
            a.FillRect(53, 97, 2, 24, KitchenArt.Steel[3]);
            TacoGame.Clock(a, 276, 70, S.FreezeMin);
        }

        private static Color32 Out() => KitchenArt.Out;

        public override void ArtTop(PixelCanvas a)
        {
            if (Is("freezer") && Acting)
            {
                float t = T;
                a.FillRect(0, 0, 320, 180, Hex("#9ac0d8"), .25f * Mathf.Sin(t * Mathf.PI));
            }

            if (Done || Acting)
                return;
            if (Is("freezer") && S.Freezer < 1)
                Arrow(a, TrayAt.x, TrayAt.y - 20);
        }
    }

    // ====================================================================== 5. 긁어 풀고 퍼 담기
    internal sealed class YzScoopGame : YzGame
    {
        private static readonly Vector2 TrayAt = new Vector2(96, 128), GlassAt = new Vector2(232, 112);

        public YzScoopGame(KitchenContext k, YzState s) : base(k, s)
        {
            Before(S, 5);
            S.Scrape = S.Scoops = 0;
            Add(new Phase
            {
                Key = "scrape", Label = "숟가락으로 긁기", Max = 9, Lo = 3, Hi = 5, Zone = "3~5번", Sound = Sfx.Grate, Act = .4f,
                Set = v => S.Scrape = v, Text = v => $"{v:0}번 · " + (v < 3 ? "아직 굳어 있어요" : v <= 5 ? "사각사각 풀렸어요" : "너무 긁어 녹아요"),
                Note = v => v < 3 ? "덜 긁어 덩어리째 떠져요" : "너무 긁어 녹아서 질척해요"
            });
            Add(new Phase
            {
                Key = "scoop", Label = "스쿱으로 담기", Max = 5, Lo = 2, Hi = 3, Zone = "2~3스쿱", Sound = Sfx.Plop, Act = .55f,
                Set = v => S.Scoops = v, Text = v => $"{v:0}스쿱",
                Note = v => v < 2 ? "한 스쿱이라 잔이 허전해요" : "너무 많이 담아 넘쳐요"
            });
        }

        protected override string Hint => "긁기 3~5 → 스쿱 2~3";
        protected override string GoodNote() => $"사각하게 긁어 풀고 {S.Scoops:0}스쿱 담았어요";

        public override void Skip()
        {
            S.Scrape = 4;
            S.Scoops = 3;
        }

        public override void Art(PixelCanvas a)
        {
            YzArt.Tray(a, TrayAt.x, TrayAt.y, 120, 54, S, S.Scrape + (Is("scrape") && Acting ? T : 0), S.Scoops);
            Served(a, S, GlassAt.x, GlassAt.y, K.Time);
        }

        public override void ArtTop(PixelCanvas a)
        {
            if (Is("scrape") && Acting)
            {
                float t = T, x = TrayAt.x - 50 + (S.Scrape - 1 + t) / 5f * 100, y = TrayAt.y - 8 + Mathf.Sin(t * Mathf.PI) * 6;
                DongpoArt.Spoon(a, x, y - 10, YzArt.Sorbet(S), 0);
            }

            if (Is("scoop") && Acting)
            {
                float t = T, x = Mathf.Lerp(TrayAt.x - 20, GlassAt.x, t), y = Mathf.Lerp(TrayAt.y - 6, GlassAt.y - 40, t) - Mathf.Sin(t * Mathf.PI) * 24;
                // The scoop with a ball of sorbet in its bowl.
                a.FillRect(Mathf.Round(x + 6), Mathf.Round(y - 2), 22, 3, KitchenArt.Out);
                a.FillRect(Mathf.Round(x + 7), Mathf.Round(y - 1), 20, 1, KitchenArt.Steel[4]);
                YzArt.Scoop(a, x, y, 9, S, 3);
            }

            if (Done || Acting)
                return;
            if (Is("scrape") && S.Scrape < 3)
                Arrow(a, TrayAt.x, TrayAt.y - 34);
            else if (Is("scoop") && S.Scoops < 2)
                Arrow(a, GlassAt.x, GlassAt.y - 48);
        }
    }
}
