using UnityEngine;
using static FantasyClinaryArk.Px;

namespace FantasyClinaryArk
{
    /// <summary>
    /// One C14 봉지라면 (심야식당 14화). The source gives 봉지라면 1개, 물 500~550mL, 달걀 · 대파 10g · 김 1장 (선택), water
    /// boiled first, soup and noodles in for the time on the packet, the egg in the last 1~2 minutes, scallion and gim on
    /// top in a small bowl. Decided here: 물은 봉지 표기 550ml(520~560ml), 끓기 시작하면 넣기, 권장 시간 = 4분 30초,
    /// 달걀은 면 넣고 2분 30초~3분 30초(1~2분 남았을 때), 불은 4분 15초~4분 45초에 끄기, 대파 10g = 한 줌.
    /// </summary>
    internal sealed class RmState
    {
        public float Water = 550, Fire = 1, Heat = 1.1f, Soup = 1, Block = 1, Cook = 4.5f, EggAt = 3, Egg = 1, Moved = 1, Pa = 1, Gim = 1;
        public System.Action Changed;

        /// <summary>How far the block has come apart (0 dry, 1 loose strands).</summary>
        public float Loose => Block > 0 ? Mathf.Clamp01(Cook / 2.2f) : 0;

        /// <summary>How set the egg is: 1 = white set, yolk soft; past 1.6 the yolk is hard.</summary>
        public float EggSet => Egg > 0 ? Mathf.Max(0, (Cook - EggAt) / 1.5f) : 0;

        public void Reset()
        {
            Water = Fire = Heat = Soup = Block = Cook = EggAt = Egg = Moved = Pa = Gim = 0;
            Changed?.Invoke();
        }

        public static string Mmss(float minutes)
        {
            int s = Mathf.FloorToInt(Mathf.Max(0, minutes) * 12) * 5;
            return $"{s / 60}분 {s % 60:00}초";
        }

        /// <summary>The result card's one line: the few amounts that make this dish. It has to fit the card (the sim measures it).</summary>
        public string Summary() =>
            $"물 {Water:0}ml · 면 {Mmss(Cook)} · 달걀 {(Egg > 0 ? Mmss(Cook - EggAt) : "없음")} · 김 {Gim:0}장";
    }

    internal static class Ramen
    {
        public static PotatoKitchen.CustomCourse Course(Recipe recipe)
        {
            var s = new RmState();
            var course = new PotatoKitchen.CustomCourse
            {
                Dish = "봉지라면",
                Stage = recipe.Id,
                FinishLabel = "완성된 봉지라면 보기",
                GoodLine = "꼬들한 면에 말랑한 노른자, 대파 향까지. 김 한 장 국물에 적셔서 후루룩!",
                BadLine = "음… 면이 퍼졌거나 국물이 짜. 물은 표기대로, 불은 시계 보고 끄자!",
            };
            s.Changed = () => course.Measure = s.Summary();
            course.Reset = s.Reset;
            course.DrawResult = (art, k) =>
            {
                RmGame.Served(art, s, 160, 120, k.Time, true);
                k.Parts.Draw(art);
            };
            course.Steps = new[]
            {
                new PotatoKitchen.StepDef
                {
                    Name = "냄비에 물 550ml 붓고 센불", Time = 35, Stove = true, Demo = PotatoKitchen.Demo.Hold,
                    Make = k => new RmWaterGame(k, s),
                    Desc = "누르고 있는 동안 계량컵으로 냄비에 물을 부어요. 봉지 표기대로 550ml(520~560ml)에서 떼면 센불이 켜져요. 원문은 500~550mL라서 봉지 표기에 맞춰 550ml로 정했어요.",
                    Hint = "누르고 붓기 → 550ml에서 떼기", Clue = "원문 1 · 물 500~550mL를 끓인다"
                },
                new PotatoKitchen.StepDef
                {
                    Name = "끓으면 수프 · 면 넣고 권장 시간", Time = 45, Stove = true, Demo = PotatoKitchen.Demo.Tap,
                    Make = k => new RmBoilGame(k, s),
                    Desc = "물이 보글보글 끓기 시작하면 눌러요. 수프 1봉, 면 1개를 차례로 넣고 끓여요. 봉지 권장 시간은 4분 30초로 정했고, 1~2분 남았을 때(2분 30초~3분 30초) 눌러 달걀 넣을 때를 잡아요.",
                    Hint = "끓으면 누르기 → 수프 1 → 면 1 → 1~2분 남기고 누르기", Clue = "원문 1~2 · 물이 끓으면 수프와 면을 넣고 봉지 권장 시간만큼"
                },
                new PotatoKitchen.StepDef
                {
                    Name = "1~2분 남기고 달걀, 불 끄기", Time = 35, Stove = true, Demo = PotatoKitchen.Demo.Tap,
                    Make = k => new RmEggGame(k, s),
                    Desc = "달걀 1개를 깨 넣고 젓지 않고 그대로 익혀요. 면을 넣은 지 4분 30초(4분 15초~4분 45초)가 되면 눌러 불을 꺼요.",
                    Hint = "달걀 1 → 4분 30초에 불 끄기", Clue = "원문 3 · 달걀은 마지막 1~2분에 넣는다"
                },
                new PotatoKitchen.StepDef
                {
                    Name = "작은 그릇에 담고 대파 · 김", Time = 35, Demo = PotatoKitchen.Demo.Tap,
                    Make = k => new RmServeGame(k, s),
                    Desc = "라면을 작은 그릇에 옮겨 담아요. 송송 썬 대파 10g(한 줌)을 뿌리고 김 1장을 걸쳐 올려요.",
                    Hint = "담기 → 대파 1 → 김 1", Clue = "원문 4 · 대파와 김을 올려 작은 그릇에 · 촬영 포인트 · 면발 들어 올리기"
                }
            };
            course.Measure = s.Summary();
            return course;
        }
    }

    // ====================================================================== art
    /// <summary>
    /// C14 봉지라면: a dented yellow 양은냄비 with ear handles, clear water turning red-orange with the soup and specks of
    /// chili oil, the wavy block coming apart, an egg setting on top, a cream ramen bowl, scallion rings and a sheet of gim.
    /// </summary>
    internal static class RamenArt
    {
        private static readonly Color32 Out = KitchenArt.Out;
        public static readonly Color32 GoldC = Hex("#e0a830"), WaterC = Hex("#cfe0e4"), BrothC = Hex("#c8562c"), ChiliOil = Hex("#e8401a"),
            GimC = Hex("#1e2a1c"), CreamC = Hex("#f4ead6"), BandC = Hex("#b83224"), YolkC = Hex("#f59a18"), WoodC = Hex("#d8b078");

        private static Color32 Shade(Color32 c, float l, int x, int y) => DongpoArt.Shade(c, l, x, y);
        private static float C01(float v) => Mathf.Clamp01(v);

        /// <summary>Clear water, red-orange once the soup is in, a little cloudy from the noodles' starch.</summary>
        public static Color32 BrothColor(float soup, float cook)
        {
            Color32 c = Mix(WaterC, BrothC, C01(soup) * .9f);
            return Mix(c, Hex("#e8b48a"), C01(cook / 5) * .12f);
        }

        public static Color32 NoodleIn(Color32 broth, float loose) => Mix(AlioArt.NoodleC, broth, .28f * C01(loose));

        /// <summary>
        /// A yellow aluminium 양은냄비 seen from the front and above: gold rim, a rolled bead under it, dented sides, a
        /// small folded ear handle each side.
        /// </summary>
        public static void Naembi(PixelCanvas a, float cx, float cy, float rx, float ry, float depth)
        {
            for (int sd = -1; sd <= 1; sd += 2)
            {
                float hx = cx + sd * (rx + 3);
                a.FillRect(hx - 6, cy + 1, 12, 7, Out);
                a.FillRect(hx - 5, cy + 2, 10, 5, Shade(GoldC, .66f, 0, 0));
                a.FillRect(hx - 5, cy + 2, 10, 1, Shade(GoldC, .95f, 0, 0));
                a.FillRect(hx - 2 + sd, cy + 3, 4, 3, Out);
            }

            for (int y = Mathf.FloorToInt(cy - ry - 1); y <= cy + ry + depth + 1; y++)
            for (int x = Mathf.FloorToInt(cx - rx - 1); x <= cx + rx + 1; x++)
            {
                float nx = (x + .5f - cx) / rx, e = nx * nx + Sq((y + .5f - cy) / ry);
                bool body = e <= 1 || y >= cy && Mathf.Abs(nx) <= 1 && (y + .5f <= cy + depth || nx * nx + Sq((y + .5f - cy - depth) / ry) <= 1);
                if (!body)
                {
                    float ox = (x + .5f - cx) / (rx + 1.2f);
                    bool near = ox * ox + Sq((y + .5f - cy) / (ry + 1.2f)) <= 1 ||
                                y >= cy && Mathf.Abs(ox) <= 1 && (y + .5f <= cy + depth || ox * ox + Sq((y + .5f - cy - depth) / (ry + 1.2f)) <= 1);
                    if (near)
                        a.Blend(x, y, Out);
                    continue;
                }

                float ei = Sq((x + .5f - cx) / (rx - 3)) + Sq((y + .5f - cy - 1) / (ry - 2.5f));
                float light;
                if (ei <= 1)
                    light = .36f + (y - cy) / ry * .2f - nx * .08f;
                else if (e <= 1)
                    light = .96f - nx * .2f;
                else
                {
                    light = .66f - nx * .32f + (Mathf.Abs(nx + .55f) < .07f ? .24f : 0) - (y - cy) / (ry + depth) * .12f;
                    // The rolled bead under the rim and the dents a 양은냄비 always has.
                    if (Mathf.Abs(y - (cy + ry * .4f + 3)) < .6f)
                        light -= .2f;
                    int gx = x / 5, gy = y / 5;
                    if (Hash(gx, gy * 7 + 3) < .32f)
                    {
                        int fx = x - gx * 5, fy = y - gy * 5;
                        if (fx == 1 && fy == 1 || fx == 2 && fy == 1)
                            light += .13f;
                        else if (fx == 3 && fy == 3 || fx == 2 && fy == 3)
                            light -= .13f;
                    }
                }

                a.Blend(x, y, Shade(GoldC, light, x, y));
            }
        }

        /// <summary>The surface of the water or broth: lit at the back, specks of chili oil, rolling bubbles while it boils.</summary>
        public static void Liquid(PixelCanvas a, float cx, float ly, float lr, float lry, Color32 col, float boil, float time, float oil)
        {
            for (int y = Mathf.FloorToInt(ly - lry); y <= ly + lry; y++)
            for (int x = Mathf.FloorToInt(cx - lr); x <= cx + lr; x++)
            {
                float e = Sq((x + .5f - cx) / lr) + Sq((y + .5f - ly) / lry);
                if (e > 1)
                    continue;
                float light = .6f - (x - cx) / lr * .08f + (y - ly) / lry * .08f + (e > .82f ? -.12f : 0);
                if (Sq((x - cx + lr * .35f) / (lr * .22f)) + Sq((y - ly + lry * .45f) / (lry * .16f)) < 1)
                    light += .18f;
                Color32 c = col;
                // Chili oil gathers in little round slicks.
                if (oil > 0 && Vn(x / 2.2f + 40, y / 1.6f + time * .3f) > 1 - oil * .2f)
                {
                    c = Mix(col, ChiliOil, .6f);
                    light += .12f;
                }

                a.Blend(x, y, Shade(c, light, x, y));
            }

            for (int i = 0; i < 22 * boil; i++)
            {
                float clock = time * 1.5f + i * .29f, ph = clock % 1;
                int cyc = Mathf.FloorToInt(clock);
                float bx = cx + (Hash(i, cyc) - .5f) * lr * 1.6f, by = ly + (Hash(cyc, i + 5) - .5f) * lry * 1.6f;
                if (Sq((bx - cx) / lr) + Sq((by - ly) / lry) > .8f)
                    continue;
                float r = .8f + ph * 1.8f;
                a.Ellipse(bx, by, r + .8f, (r + .8f) * .7f, Shade(col, .35f, (int)bx, (int)by));
                a.Ellipse(bx, by, r, r * .7f, Shade(col, .8f, (int)bx, (int)by));
                a.FillRect(Mathf.Round(bx - r * .4f), Mathf.Round(by - r * .4f), 1, 1, Hex("#fff8ec"));
            }
        }

        /// <summary>
        /// The dry noodle block: a rounded cake of tightly packed crinkled strands (bright crests, dark troughs in rows),
        /// a darker side face below.
        /// </summary>
        public static void DryBlock(PixelCanvas a, float cx, float cy, float w, float h, float alpha = 1)
        {
            if (alpha <= 0)
                return;
            int x0 = Mathf.RoundToInt(cx - w / 2), y0 = Mathf.RoundToInt(cy - h / 2), iw = Mathf.RoundToInt(w), ih = Mathf.RoundToInt(h), side = 3;
            bool In(int i, int j) => i >= 0 && j >= 0 && i < iw && j < ih + side && !((i < 2 || i >= iw - 2) && (j < 2 || j >= ih + side - 2) && (i == 0 || i == iw - 1 || j == 0 || j == ih + side - 1));
            for (int j = -1; j <= ih + side; j++)
            for (int i = -1; i <= iw; i++)
            {
                int x = x0 + i, y = y0 + j;
                if (!In(i, j))
                {
                    if (In(i - 1, j) || In(i + 1, j) || In(i, j - 1) || In(i, j + 1))
                        a.Blend(x, y, Out, alpha);
                    continue;
                }

                Color32 c;
                if (j >= ih)
                    // The side of the cake: strand ends in a darker band.
                    c = Shade(AlioArt.DryC, (i + j) % 3 == 0 ? .42f : .55f, x, y);
                else
                {
                    float wv = Mathf.Sin(i * 1.15f + 2f * Mathf.Sin(j * .9f) + j * .4f);
                    float light = .62f - (float)j / ih * .1f;
                    c = wv > .4f ? Shade(Mix(AlioArt.DryC, Hex("#fff4cc"), .4f), light + .2f, x, y)
                        : wv > -.35f ? Shade(AlioArt.DryC, light + .08f, x, y) : Shade(Mix(AlioArt.DryC, Hex("#8a5a1a"), .45f), light, x, y);
                }

                a.Blend(x, y, c, alpha);
            }
        }

        /// <summary>The noodle block in the pot: the dry cake softening into a heap of curly strands tinted by the broth.</summary>
        public static void PotNoodles(PixelCanvas a, float cx, float cy, float loose, float cook, Color32 broth, float shake, float scale = 1)
        {
            float l = C01(loose);
            float swell = 1 + C01((cook - 4.6f) / 2) * .16f;
            if (l > .25f)
                AlioArt.Noodles(a, cx, cy + 1, 30 * (.8f + .3f * l) * swell * scale, 15 * (.85f + .25f * l) * swell * scale,
                    Mix(NoodleIn(broth, l), Hex("#f8ecc8"), C01((cook - 4.8f) / 2) * .3f), 18, shake, 5);
            if (l < .62f)
                DryBlock(a, cx, cy - 2, 34 * (1 + l * .1f), 16 * (1 - l * .3f), C01(1 - (l - .25f) / .37f));
        }

        /// <summary>
        /// An egg cracked into the broth: the white loose and see-through at first, setting opaque round an orange yolk;
        /// cooked too long a pale film closes over the yolk.
        /// </summary>
        public static void PotEgg(PixelCanvas a, float cx, float cy, float set, Color32 broth, int seed, float scale = 1)
        {
            float s = C01(set);
            float rx = 10 * scale, ry = 5.5f * scale;
            for (int y = Mathf.FloorToInt(cy - ry - 2); y <= cy + ry + 2; y++)
            for (int x = Mathf.FloorToInt(cx - rx - 3); x <= cx + rx + 3; x++)
            {
                float u = (x + .5f - cx) / rx, v = (y + .5f - cy) / ry;
                float edge = 1 + (Vn(x / 3f + seed * 5, y / 2f) - .5f) * (.7f - s * .4f);
                float e = u * u + v * v;
                if (e > edge)
                    continue;
                Color32 c = Mix(broth, MashArt.WhiteC, .25f + s * .7f);
                float alpha = .55f + s * .45f;
                if (e > edge * .8f && s > .4f)
                    c = Mix(c, broth, .35f);
                a.Blend(x, y, Shade(c, .8f - v * .14f - u * .05f, x, y), alpha);
            }

            float yx = cx - 1.5f * scale, yy = cy - 1 * scale, yr = 3.6f * scale;
            Color32 yolk = Mix(YolkC, Hex("#f6dcc0"), C01((set - 1.2f) / .8f) * .65f);
            a.Ellipse(yx, yy + .5f, yr + 1, yr * .76f + 1, Rgba(120, 60, 10, .45f));
            a.Ellipse(yx, yy, yr, yr * .76f, yolk);
            a.Ellipse(yx - yr * .3f, yy - yr * .25f, yr * .35f, yr * .25f, Mix(yolk, Hex("#fff4d0"), .55f));
        }

        /// <summary>A sheet of gim, leaning by <paramref name="lean"/> pixels per row: near black-green, a little shine, fine fibres.</summary>
        public static void Gim(PixelCanvas a, float x, float y, int w, int h, float lean, int seed)
        {
            int bx = Mathf.RoundToInt(x), by = Mathf.RoundToInt(y);
            for (int j = -1; j <= h; j++)
            for (int i = -1; i <= w; i++)
            {
                int px = bx + i + Mathf.FloorToInt(j * lean + .5f), py = by + j;
                bool edge = i < 0 || j < 0 || i >= w || j >= h;
                if (edge)
                {
                    a.Blend(px, py, Out, .9f);
                    continue;
                }

                float n = Vn(i / 2f + seed * 3, j / 1.4f);
                float light = .5f + (n - .5f) * .3f + (i < 2 ? .1f : 0) - j / (float)h * .08f;
                Color32 c = GimC;
                if (Hash(px * 3 + seed, py) < .05f)
                    c = Hex("#3c4c34");
                a.Blend(px, py, Shade(c, light, px, py));
            }
        }

        /// <summary>
        /// A cream ramen bowl with two thin red lines under the rim and a foot ring; <paramref name="inside"/> draws the
        /// contents before anything that sticks up.
        /// </summary>
        public static void Bowl(PixelCanvas a, float cx, float cy, float rx, float ry, float depth, System.Action<PixelCanvas> inside)
        {
            a.Ellipse(cx + 4, cy + depth + 2, rx * .7f, ry * .4f, Rgba(0, 0, 0, .34f));
            a.FillRect(cx - rx * .36f - 1, cy + depth - 3, rx * .72f + 2, 6, Out);
            for (int x = Mathf.RoundToInt(cx - rx * .36f); x < cx + rx * .36f; x++)
                a.FillRect(x, cy + depth - 2, 1, 4, Shade(Hex("#d8c8a8"), .55f - (x - cx) / rx * .3f, x, 0));
            float irx = rx - 3, iry = ry - 2.5f, belly = ry + depth;
            for (int y = Mathf.FloorToInt(cy - ry - 1); y <= cy + ry + depth + 1; y++)
            for (int x = Mathf.FloorToInt(cx - rx - 1); x <= cx + rx + 1; x++)
            {
                float nx = (x + .5f - cx) / rx;
                float er = nx * nx + Sq((y + .5f - cy) / ry);
                bool body = er <= 1 || y + .5f >= cy && nx * nx + Sq((y + .5f - cy) / belly) <= 1;
                if (!body)
                {
                    float ox = (x + .5f - cx) / (rx + 1);
                    if (ox * ox + Sq((y + .5f - cy) / (ry + 1)) <= 1 || y + .5f >= cy && ox * ox + Sq((y + .5f - cy) / (belly + 1)) <= 1)
                        a.Blend(x, y, Out);
                    continue;
                }

                float ei = Sq((x + .5f - cx) / irx) + Sq((y + .5f - cy - .5f) / iry);
                Color32 c;
                if (ei <= 1)
                    c = Shade(CreamC, .52f + (y - cy) / iry * .2f, x, y);
                else if (er <= 1)
                    c = Shade(CreamC, .94f - nx * .16f, x, y);
                else
                {
                    float down = (y - cy) / belly;
                    // Two thin red lines round the bowl just under the rim, following its curve.
                    float band = y - cy - Mathf.Sqrt(Mathf.Max(0, 1 - nx * nx)) * ry;
                    bool line = Mathf.Abs(band - 4) < .6f || Mathf.Abs(band - 7) < .6f;
                    c = line ? Shade(BandC, .62f - nx * .2f, x, y)
                        : Shade(CreamC, .78f - nx * .28f - down * .14f + (Mathf.Abs(nx + .55f) < .05f ? .2f : 0), x, y);
                }

                a.Blend(x, y, c);
            }

            inside?.Invoke(a);
        }

        /// <summary>Two plain wooden chopsticks from (x0, y0) down to their tips at (x1, y1).</summary>
        public static void Chopsticks(PixelCanvas a, float x0, float y0, float x1, float y1)
        {
            for (int k = 0; k < 2; k++)
            {
                float ox = k * 4, oy = k * 1.5f;
                float len = Vector2.Distance(new Vector2(x0, y0), new Vector2(x1, y1));
                for (float t = 0; t <= len; t += .5f)
                {
                    float f = t / len;
                    int px = Mathf.RoundToInt(Mathf.Lerp(x0 + ox, x1 + ox * .3f, f)), py = Mathf.RoundToInt(Mathf.Lerp(y0 + oy, y1 + oy * .3f, f));
                    a.FillRect(px - 1, py - 1, 3, 3, Out, .9f);
                }

                for (float t = 0; t <= len; t += .5f)
                {
                    float f = t / len;
                    int px = Mathf.RoundToInt(Mathf.Lerp(x0 + ox, x1 + ox * .3f, f)), py = Mathf.RoundToInt(Mathf.Lerp(y0 + oy, y1 + oy * .3f, f));
                    a.FillRect(px, py, 1, 1, Shade(WoodC, .8f - f * .15f, px, py));
                    a.FillRect(px + 1, py, 1, 1, Shade(WoodC, .55f - f * .1f, px, py));
                }
            }
        }

        /// <summary>A bundle of curly noodles hanging from the chopstick tips at (x, y0) down into the bowl at y1.</summary>
        public static void Lift(PixelCanvas a, float x, float y0, float y1, Color32 col, float time)
        {
            // Pinched together at the chopsticks, fanning out lower down; each strand a tight crinkle with a dark side.
            for (int i = 0; i < 8; i++)
            {
                float ph = Hash(i, 7) * 6, sway = Mathf.Sin(time * 1.2f + i) * .6f;
                for (float y = y0; y < y1; y += .5f)
                {
                    float f = (y - y0) / (y1 - y0);
                    float bx = x + (i - 3.5f) * (.9f + f * 2.1f) + sway * f;
                    float w = Mathf.Sin(y * 1.3f + ph) * 1.1f;
                    int px = Mathf.RoundToInt(bx + w), py = Mathf.RoundToInt(y);
                    a.Blend(px + 1, py, Shade(col, .38f, px + 1, py));
                    a.Blend(px, py, Shade(col, Mathf.Cos(y * 1.3f + ph) > 0 ? .95f : .68f, px, py));
                }
            }

            // Steam rising off the lifted noodles.
            JokbalTacoArt.Steam(a, x, y0 + 6, 24, 1, time);
        }
    }

    // ====================================================================== games
    internal abstract class RmGame : PhaseGame
    {
        protected readonly RmState S;
        protected static readonly Vector2 PotC = new Vector2(150, 100), ClockAt = new Vector2(36, 82), KnobAt = new Vector2(36, 150);
        protected const float Rx = 46, Ry = 18, Depth = 28;

        protected RmGame(KitchenContext k, RmState s) : base(k) => S = s;

        protected override void Commit() => S.Changed?.Invoke();

        private static float Lv(float water) => Mathf.Max(.3f, Mathf.Clamp01(water / 550f) * .82f);
        protected static float SurfaceY(float water) => PotC.y + 1 + (1 - Lv(water)) * Depth * .45f;

        /// <summary>The 양은냄비 on the burner: the water (or broth), the noodles, the egg.</summary>
        protected void Pot(PixelCanvas a, bool fire, float boil, float soup, bool noodles, bool egg)
        {
            PuddingArt.Burner(a, PotC.x, PotC.y + Depth - 10, Rx - 8, Ry - 4, fire, K.Time);
            RamenArt.Naembi(a, PotC.x, PotC.y, Rx, Ry, Depth);
            if (S.Water <= 0)
                return;
            float lv = Lv(S.Water);
            float lr = (Rx - 4) * (.6f + .4f * lv), lry = (Ry - 3.5f) * (.6f + .4f * lv), ly = SurfaceY(S.Water);
            Color32 col = RamenArt.BrothColor(soup, S.Block > 0 ? S.Cook : 0);
            RamenArt.Liquid(a, PotC.x, ly, lr, lry, col, boil, K.Time, soup);
            if (noodles)
                RamenArt.PotNoodles(a, PotC.x - 4, ly, S.Loose, S.Cook, col, boil * K.Time * .5f);
            if (egg)
                RamenArt.PotEgg(a, PotC.x + 15, ly - 3, S.EggSet, col, 2);
            if (boil > .3f)
                JokbalTacoArt.Steam(a, PotC.x - 10, PotC.y - 20, 50, boil, K.Time);
        }

        /// <summary>The bowl with <paramref name="portion"/> (0-1) of the ramen, and what is on top.</summary>
        public static void BowlOf(PixelCanvas a, RmState s, float cx, float cy, float rx, float ry, float depth, float portion, float time)
        {
            RamenArt.Bowl(a, cx, cy, rx, ry, depth, c =>
            {
                if (portion <= 0)
                    return;
                float p = Mathf.Clamp01(portion), irx = rx - 3, iry = ry - 2.5f;
                Color32 col = RamenArt.BrothColor(s.Soup, s.Cook);
                float f = .72f + .28f * p, by = cy + 1 + (1 - p) * 4;
                RamenArt.Liquid(c, cx, by, irx * f, iry * f, col, 0, time, s.Soup);
                // Gim leans against the back wall, its foot in the broth.
                for (int g = 0; g < Mathf.Min(2, Mathf.RoundToInt(s.Gim)); g++)
                    RamenArt.Gim(c, cx + irx * .18f + g * 9, cy - iry - 11 + g * 2, 17, 21, -.22f, g + 1);
                float scale = irx / 40f;
                RamenArt.PotNoodles(c, cx - 3 * scale, by, 1, s.Cook, col, 0, scale * (.8f + .2f * p));
                if (s.Egg > 0)
                    RamenArt.PotEgg(c, cx + irx * .32f, by - 3, s.EggSet, col, 2, scale);
                for (int i = 0; i < Mathf.RoundToInt(16 * Mathf.Min(2, s.Pa)); i++)
                {
                    float ang = Hash(i, 61) * Mathf.PI * 2, d = Mathf.Sqrt(Hash(63, i)) * .62f;
                    OchazukeArt.Ring(c, cx + Mathf.Cos(ang) * d * irx - 1, by + Mathf.Sin(ang) * d * iry - 2, i);
                }
            });
        }

        /// <summary>The finished bowl; for the result, chopsticks lift a bundle of noodles out of it.</summary>
        public static void Served(PixelCanvas a, RmState s, float cx, float cy, float time, bool lift)
        {
            BowlOf(a, s, cx, cy, 58, 21, 32, 1, time);
            if (!lift)
                return;
            Color32 col = RamenArt.NoodleIn(RamenArt.BrothColor(s.Soup, s.Cook), 1);
            RamenArt.Lift(a, cx - 14, cy - 64, cy + 2, col, time);
            RamenArt.Chopsticks(a, cx + 34, cy - 104, cx - 16, cy - 64);
        }
    }

    // ====================================================================== 1. 물 550ml · 센불
    internal sealed class RmWaterGame : RmGame
    {
        private static readonly Vector2 JugAt = new Vector2(272, 128);
        private float pour;

        public RmWaterGame(KitchenContext k, RmState s) : base(k, s)
        {
            S.Reset();
            Add(new Phase
            {
                Key = "water", Label = "물 붓기", Kind = PhaseKind.Hold, Max = 800, Lo = 520, Hi = 560, Rate = 80, Zone = "550ml", Mid = 70, Far = 40,
                Text = v => $"{v:0}ml", Set = v => S.Water = v, Shout = "떼기!",
                Note = v => v < 520 ? "물이 적어 국물이 짜고 면이 다 안 잠겨요" : "물이 많아 국물이 싱거워요"
            });
            Add(new Phase
            {
                Key = "fire", Label = "센불 켜기", Kind = PhaseKind.Anim, Dur = 1, Graded = false,
                Text = v => v < .5f ? "손잡이 돌리는 중" : "센불", Set = v => S.Fire = v
            });
        }

        protected override string Hint => "누르고 붓기 → 550ml에서 떼기";
        protected override string GoodNote() => $"물 {S.Water:0}ml, 봉지 표기대로 맞췄어요";

        protected override void Tick(float dt)
        {
            pour = Holding ? Mathf.Min(1, pour + dt * 6) : Mathf.Max(0, pour - dt * 6);
            if (Holding && R < dt * 4)
                K.Play(Sfx.Pour);
        }

        protected override void OnPhase(Phase p) => K.Play(Sfx.Tick);

        public override void Skip()
        {
            S.Water = 550;
            S.Fire = 1;
        }

        public override void Art(PixelCanvas a)
        {
            Pot(a, S.Fire > .5f, 0, 0, false, false);
            KimchiJeonArt.Knob(a, KnobAt.x, KnobAt.y, Mathf.RoundToInt(S.Fire * 4));
            if (pour <= 0)
                a.Blit(PuddingArt.Jug(1 - Mathf.Min(1, S.Water / 1000f), RamenArt.WaterC), JugAt.x - 17, JugAt.y - 20);
        }

        public override void ArtTop(PixelCanvas a)
        {
            if (Done)
                return;
            if (pour > 0)
            {
                a.BlitRotated(PuddingArt.Jug(1 - Mathf.Min(1, S.Water / 1000f), RamenArt.WaterC), PotC.x + 12, PotC.y - 46, -.9f * pour, -2, -2);
                if (Holding)
                    for (float y = PotC.y - 40; y < SurfaceY(S.Water); y++)
                    {
                        float x = PotC.x + 8 + Mathf.Sin(y * .4f + K.Time * 20) * .5f;
                        a.FillRect(Mathf.Round(x) - 1, y, 5, 1, KitchenArt.Out, .35f);
                        a.FillRect(Mathf.Round(x), y, 3, 1, Mix(RamenArt.WaterC, Hex("#ffffff"), .3f));
                    }
            }
            else if (Is("water") && S.Water < 520)
                Arrow(a, JugAt.x, JugAt.y - 26);
        }
    }

    // ====================================================================== 2. 끓으면 수프 · 면 · 권장 시간
    internal sealed class RmBoilGame : RmGame
    {
        private static readonly Vector2 PacketAt = new Vector2(250, 140), SachetAt = new Vector2(288, 118);
        private float soupMix;

        public RmBoilGame(KitchenContext k, RmState s) : base(k, s)
        {
            S.Heat = S.Soup = S.Block = S.Cook = S.EggAt = 0;
            if (S.Water <= 0)
                S.Water = 550;
            Add(new Phase
            {
                Key = "heat", Label = "물 끓이기", Kind = PhaseKind.Timed, Max = 1.5f, Lo = 1, Hi = 1.25f, Rate = .14f, Zone = "끓기 시작", Sound = Sfx.Tick,
                Set = v => S.Heat = v, Shout = "끓어요!",
                Text = v => v >= 1 ? "보글보글 끓어요!" : v > .7f ? "작은 기포가 올라와요" : $"데워지는 중 {Mathf.Min(100, 15 + v * 85):0}℃",
                Note = v => v < 1 ? "물이 끓기 전에 넣어 면이 퍼져요" : "한참 끓여 물이 졸아 짜졌어요"
            });
            Add(new Phase
            {
                Key = "soup", Label = "수프 넣기", Max = 2, Lo = 1, Hi = 1, Zone = "1봉", Sound = Sfx.Salt, Act = .5f,
                Set = v => S.Soup = v, Text = v => v <= 0 ? "아직" : $"{v:0}봉",
                OnTap = () => Toss(new Vector2(PotC.x + 16, PotC.y - 34), new Vector2(PotC.x, SurfaceY(S.Water)), AlioArt.PowderC, 26, 22),
                Note = v => v < 1 ? "수프를 안 넣었어요" : "수프를 두 봉 넣어 너무 짜요"
            });
            Add(new Phase
            {
                Key = "block", Label = "면 넣기", Max = 2, Lo = 1, Hi = 1, Zone = "1개", Sound = Sfx.Plop, Act = .45f,
                Set = v => S.Block = v, Text = v => v <= 0 ? "아직" : $"{v:0}개",
                Note = v => v < 1 ? "면을 안 넣었어요" : "면을 두 개 넣어 국물이 모자라요"
            });
            Add(new Phase
            {
                Key = "cook", Label = "면 익히기", Kind = PhaseKind.Timed, Max = 6, Lo = 2.5f, Hi = 3.5f, Rate = .5f, Zone = "1~2분 남기고", Sound = Sfx.Tick,
                Weight = 2, Shout = "달걀 넣을 때!",
                Set = v =>
                {
                    S.Cook = v;
                    S.EggAt = v;
                },
                Text = v => RmState.Mmss(v) + " · " + (v > 3.5f ? "거의 다 익었어요" : v >= 2.5f ? "1~2분 남았어요" : v > 1.2f ? "면이 풀리는 중" : "면이 단단해요"),
                Note = v => v < 2.5f ? "달걀을 너무 일찍 넣어 노른자까지 단단해져요" : "1분도 안 남기고 넣어 흰자가 덜 익어요"
            });
        }

        protected override string Hint => "끓으면 누르기 → 수프 1 → 면 1 → 1~2분 남기고 누르기";
        protected override string GoodNote() => $"끓는 물에 수프와 면, {RmState.Mmss(S.Cook)}에 달걀 넣을 준비";

        protected override void Tick(float dt)
        {
            if (S.Soup > 0)
                soupMix = Mathf.Min(1, soupMix + dt * .5f);
        }

        public override void Skip()
        {
            S.Water = Mathf.Max(S.Water, 550);
            S.Heat = 1.1f;
            S.Soup = S.Block = 1;
            S.Cook = S.EggAt = 3;
        }

        private float Boil => Past("heat") ? .9f : Mathf.Clamp01((S.Heat - .6f) / .4f) * .9f;

        public override void Art(PixelCanvas a)
        {
            bool flying = Is("block") && Acting;
            Pot(a, true, Boil, S.Soup * soupMix, S.Block > 0 && !flying, false);
            KimchiJeonArt.Knob(a, KnobAt.x, KnobAt.y, 4);
            if (Reached("cook"))
                TacoGame.Clock(a, ClockAt.x, ClockAt.y, S.Cook);
            // The opened packet with the block waiting on it, the soup sachet beside it.
            if (S.Block <= 0 || flying)
                a.Blit(AlioArt.Packet, PacketAt.x - 22, PacketAt.y - 8);
            if (S.Block <= 0)
                RamenArt.DryBlock(a, PacketAt.x, PacketAt.y - 8, 34, 16);
            if (S.Soup <= 0)
                AlioArt.Sachet(a, SachetAt.x, SachetAt.y, 1);
        }

        public override void ArtTop(PixelCanvas a)
        {
            if (Is("soup") && Acting)
            {
                // The sachet tipped over the pot, emptying.
                float f = Mathf.Min(1, T * 3);
                AlioArt.Sachet(a, Mathf.Lerp(SachetAt.x, PotC.x + 18, f), Mathf.Lerp(SachetAt.y, PotC.y - 46, f), 1 - T);
            }

            if (Is("block") && Acting)
            {
                float t = T, x = Mathf.Lerp(PacketAt.x, PotC.x - 4, t), y = Mathf.Lerp(PacketAt.y - 6, SurfaceY(S.Water), t) - Mathf.Sin(t * Mathf.PI) * 30;
                RamenArt.DryBlock(a, x, y, 34, 16);
            }

            if (Done || Acting)
                return;
            if (Is("soup") && S.Soup < 1)
                Arrow(a, SachetAt.x, SachetAt.y - 14);
            else if (Is("block") && S.Block < 1)
                Arrow(a, PacketAt.x, PacketAt.y - 20);
        }
    }

    // ====================================================================== 3. 마지막 1~2분 달걀 · 불 끄기
    internal sealed class RmEggGame : RmGame
    {
        private static readonly Vector2 DishAt = new Vector2(272, 140);

        public RmEggGame(KitchenContext k, RmState s) : base(k, s)
        {
            if (S.Block <= 0)
            {
                S.Water = Mathf.Max(S.Water, 550);
                S.Soup = S.Block = 1;
                S.Cook = S.EggAt = 3;
            }

            S.Egg = 0;
            Add(new Phase
            {
                Key = "egg", Label = "달걀 깨 넣기", Max = 2, Lo = 1, Hi = 1, Zone = "1개", Sound = Sfx.Plop, Act = .6f,
                Set = v =>
                {
                    S.Egg = v;
                    S.EggAt = S.Cook;
                },
                Text = v => v <= 0 ? "아직" : $"{v:0}개",
                Note = v => v < 1 ? "달걀을 넣지 않았어요" : "달걀을 두 개 넣어 국물이 탁해요"
            });
            Add(new Phase
            {
                Key = "cook", Label = "마저 익히고 불 끄기", Kind = PhaseKind.Timed, Start = S.Cook, Max = 6.5f, Lo = 4.25f, Hi = 4.75f, Rate = .5f,
                Zone = "4분 30초", Sound = Sfx.Tick, Weight = 2, Shout = "불 끄기!",
                Set = v => S.Cook = v,
                Text = v => RmState.Mmss(v) + " · " + (v > 4.75f ? "면이 퍼져요" : v >= 4.25f ? "딱 좋아요!" : "아직 꼬들꼬들"),
                Note = v => v < 4.25f ? "면 가운데가 덜 익고 흰자도 투명해요" : "면이 퍼지고 노른자까지 단단해졌어요"
            });
        }

        protected override string Hint => "달걀 1 → 4분 30초에 불 끄기";
        protected override string GoodNote() => $"면 {RmState.Mmss(S.Cook)}, 달걀은 {RmState.Mmss(S.Cook - S.EggAt)} 익어 노른자가 말랑해요";

        public override void Skip()
        {
            S.Egg = 1;
            S.EggAt = Mathf.Min(S.EggAt, 3);
            S.Cook = 4.5f;
        }

        public override void Art(PixelCanvas a)
        {
            bool cracking = Is("egg") && Acting;
            bool on = !Finished;
            Pot(a, on, on ? .9f : .2f, S.Soup, true, S.Egg > 0 && !cracking);
            KimchiJeonArt.Knob(a, KnobAt.x, KnobAt.y, on ? 4 : 0);
            TacoGame.Clock(a, ClockAt.x, ClockAt.y, S.Cook);
            EggplantArt.Plate(a, DishAt.x, DishAt.y, 22, 9);
            if (S.Egg <= 0)
                MashArt.Egg(a, DishAt.x, DishAt.y - 4, 8, 6, 0, 0, 3);
        }

        public override void ArtTop(PixelCanvas a)
        {
            if (Is("egg") && Acting)
            {
                // Carried over the pot, tapped on the rim, the white and yolk slipping in.
                float t = T;
                float m = Mathf.Min(1, t / .45f);
                float x = Mathf.Lerp(DishAt.x, PotC.x + 16, m), y = Mathf.Lerp(DishAt.y - 4, PotC.y - 32, m) - Mathf.Sin(m * Mathf.PI) * 16;
                MashArt.Egg(a, x, y, 8, 6, t > .45f ? 1 : 0, 0, 3);
                if (t > .45f)
                {
                    float f = (t - .45f) / .55f, dy = Mathf.Lerp(y + 6, SurfaceY(S.Water) - 3, f);
                    a.Ellipse(x - 1, dy, 4, 3 + f * 2, Rgba(250, 248, 236, .6f));
                    a.Ellipse(x - 1, dy, 2.6f, 2.2f, RamenArt.YolkC);
                }
            }
            else if (!Done && Is("egg") && S.Egg < 1)
                Arrow(a, DishAt.x, DishAt.y - 16);
        }
    }

    // ====================================================================== 4. 작은 그릇 · 대파 · 김
    internal sealed class RmServeGame : RmGame
    {
        private static readonly Vector2 SmallPot = new Vector2(62, 104), BowlAt = new Vector2(180, 112), PaAt = new Vector2(276, 150), GimAt = new Vector2(278, 92);

        public RmServeGame(KitchenContext k, RmState s) : base(k, s)
        {
            if (S.Block <= 0 || S.Cook <= 0)
            {
                S.Water = Mathf.Max(S.Water, 550);
                S.Soup = S.Block = S.Egg = 1;
                S.Cook = 4.5f;
                S.EggAt = 3;
            }

            S.Moved = S.Pa = S.Gim = 0;
            Add(new Phase
            {
                Key = "move", Label = "작은 그릇에 담기", Kind = PhaseKind.Anim, Dur = 1.8f, Graded = false,
                Set = v => S.Moved = v, Text = v => v < 1 ? "옮겨 담는 중" : "다 담았어요"
            });
            Add(new Phase
            {
                Key = "pa", Label = "대파 올리기", Max = 3, Lo = 1, Hi = 1, Zone = "10g", Sound = Sfx.Salt, Act = .45f,
                Set = v => S.Pa = v, Text = v => $"{v * 10:0}g",
                OnTap = () => Toss(PaAt + new Vector2(0, -6), BowlAt + new Vector2(-4, -2), OchazukeArt.ScallionC, 14, 40),
                Note = v => v < 1 ? "대파를 안 올렸어요" : "대파가 너무 많아 국물 맛을 덮어요"
            });
            Add(new Phase
            {
                Key = "gim", Label = "김 올리기", Max = 3, Lo = 1, Hi = 1, Zone = "1장", Sound = Sfx.Tap, Act = .45f,
                Set = v => S.Gim = v, Text = v => $"{v:0}장",
                Note = v => v < 1 ? "김을 안 올렸어요" : "김이 너무 많아 국물을 다 빨아들여요"
            });
        }

        protected override string Hint => "담기 → 대파 1 → 김 1";
        protected override string GoodNote() => "작은 그릇에 담고 대파 한 줌, 김 한 장";

        public override void Skip()
        {
            S.Moved = S.Pa = S.Gim = 1;
        }

        public override void Art(PixelCanvas a)
        {
            // The pot set down on a trivet, emptying into the bowl.
            a.FillRect(SmallPot.x - 30, SmallPot.y + 22, 60, 5, KitchenArt.Out);
            a.FillRect(SmallPot.x - 29, SmallPot.y + 23, 58, 3, Hex("#5a4636"));
            RamenArt.Naembi(a, SmallPot.x, SmallPot.y, 34, 13, 20);
            float left = 1 - S.Moved;
            if (left > .02f)
            {
                Color32 col = RamenArt.BrothColor(S.Soup, S.Cook);
                float lv = .35f + .5f * left, ly = SmallPot.y + 1 + (1 - lv) * 20 * .45f;
                RamenArt.Liquid(a, SmallPot.x, ly, 29 * (.6f + .4f * lv), 9.5f * (.6f + .4f * lv), col, 0, K.Time, S.Soup);
                if (S.Moved < .55f)
                    RamenArt.PotNoodles(a, SmallPot.x - 2, ly, 1, S.Cook, col, 0, .7f * (1 - S.Moved * 1.5f) + .1f);
            }

            BowlOf(a, S, BowlAt.x, BowlAt.y, 46, 17, 26, S.Moved, K.Time);
            EggplantArt.Plate(a, PaAt.x, PaAt.y, 24, 9);
            if (S.Pa <= 0 || Is("pa") && Acting)
                OchazukeArt.RingPile(a, PaAt.x, PaAt.y - 2, 14, 5, 34);
            EggplantArt.Plate(a, GimAt.x, GimAt.y, 24, 9);
            if (S.Gim <= 0)
                RamenArt.Gim(a, GimAt.x - 10, GimAt.y - 9, 20, 13, .4f, 1);
        }

        public override void ArtTop(PixelCanvas a)
        {
            if (Is("move"))
            {
                // Noodles lifted out with chopsticks, then the broth poured after them.
                float v = S.Moved;
                Color32 col = RamenArt.NoodleIn(RamenArt.BrothColor(S.Soup, S.Cook), 1);
                if (v < .6f)
                {
                    float f = v / .6f;
                    float x = Mathf.Lerp(SmallPot.x, BowlAt.x - 4, f), top = Mathf.Lerp(SmallPot.y - 34, BowlAt.y - 40, f) - Mathf.Sin(f * Mathf.PI) * 10;
                    RamenArt.Lift(a, x, top, top + 30, col, K.Time);
                    RamenArt.Chopsticks(a, x + 40, top - 34, x + 2, top);
                }
                else
                {
                    Color32 broth = RamenArt.BrothColor(S.Soup, S.Cook);
                    for (float y = SmallPot.y - 6; y < BowlAt.y; y++)
                    {
                        float f = (y - (SmallPot.y - 6)) / (BowlAt.y - SmallPot.y + 6);
                        float x = Mathf.Lerp(SmallPot.x + 34, BowlAt.x - 30, Mathf.Sqrt(f)) + Mathf.Sin(y * .5f + K.Time * 18) * .5f;
                        a.FillRect(Mathf.Round(x) - 1, y, 5, 1, KitchenArt.Out, .35f);
                        a.FillRect(Mathf.Round(x), y, 3, 1, broth);
                    }
                }

                return;
            }

            if (Is("gim") && Acting)
            {
                float t = T;
                RamenArt.Gim(a, Mathf.Lerp(GimAt.x - 10, BowlAt.x + 6, t), Mathf.Lerp(GimAt.y - 9, BowlAt.y - 28, t) - Mathf.Sin(t * Mathf.PI) * 14, 20, 13, .4f, 1);
            }

            if (Done || Acting)
                return;
            if (Is("pa") && S.Pa < 1)
                Arrow(a, PaAt.x, PaAt.y - 12);
            else if (Is("gim") && S.Gim < 1)
                Arrow(a, GimAt.x, GimAt.y - 16);
        }
    }
}
