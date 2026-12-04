using UnityEngine;
using static FantasyClinaryArk.Px;

namespace FantasyClinaryArk
{
    /// <summary>
    /// One A09 된장찌개 (하츠 레시피). The source gives 된장 2큰술, 고추장 0.5큰술, 두부 1/2모, 애호박 1/3개, 양파 1/2개, 대파,
    /// 청양고추 1개, 다진마늘 0.5큰술, 물 500ml, 감자 1개(선택), and the order: paste dissolved in the water, potato 5 minutes
    /// first, 양파 · 애호박 on 중불, 두부 · 마늘 once the vegetables are fairly cooked, 대파 · 청양고추 2~3 minutes, taste and add a
    /// little 된장 if it is bland. Decided here: 물은 250ml 계량컵 2번, 고추장 0.5큰술 = 반 숟가락 1번, 풀기 4~6번, 감자는 넣고
    /// 4분 30초~6분, '어느 정도 익으면' = 3~4분 30초, 된장 '조금' = 반 큰술씩.
    /// </summary>
    internal sealed class DjState
    {
        public float Water = 500, Doen = 2, Gochu = 1, Stirs = 5, Potato = 1, PotatoMin = 5, Onion = 1, Zuc = 1, Fire = 2, VegMin = 3.5f;
        public float Tofu = 1, Garlic = 1, Pa = 1, Chili = 1, LastMin = 2.5f, Tasted = 1, Extra = 1;
        public System.Action Changed;

        public float Dissolve => Mathf.Clamp01(Stirs / 5f);

        /// <summary>How salty it tastes: .88~.98 is right. Before tasting it is a little bland on purpose (the source says to check).</summary>
        public float BaseSalt => (Doen * .34f + Gochu * .12f) * 500 / Mathf.Max(250, Water);
        public float Salt => BaseSalt + Extra * .08f;

        public float PotatoCook => Potato > 0 ? (PotatoMin + VegMin + LastMin) / 10f : 0;

        public static string TasteOf(float salt) => salt < .6f ? "맹맹해요" : salt < .88f ? "조금 싱거워요" : salt <= .98f ? "구수하고 딱 좋아요" : salt < 1.15f ? "조금 짜요" : "짜요";

        public void Reset()
        {
            Water = Doen = Gochu = Stirs = Potato = PotatoMin = Onion = Zuc = Fire = VegMin = 0;
            Tofu = Garlic = Pa = Chili = LastMin = Tasted = Extra = 0;
            Changed?.Invoke();
        }

        /// <summary>The result card's one line: the few amounts that make this dish. It has to fit the card (the sim measures it).</summary>
        public string Summary() =>
            $"된장 {Doen + Extra * .5f:0.#}큰술 · 감자 {RmState.Mmss(PotatoMin)} · {TasteOf(Salt)}";
    }

    internal static class DoenjangJjigae
    {
        public static PotatoKitchen.CustomCourse Course(Recipe recipe)
        {
            var s = new DjState();
            var course = new PotatoKitchen.CustomCourse
            {
                Dish = "된장찌개",
                Stage = recipe.Id,
                FinishLabel = "완성된 된장찌개 보기",
                GoodLine = "구수한 된장에 포슬한 감자, 보들한 두부. 청양고추가 끝에 살짝 칼칼해. 밥 한 공기 더!",
                BadLine = "음… 감자가 서걱거리거나 간이 안 맞아. 감자 먼저 5분, 마지막에 간 보기!",
            };
            s.Changed = () => course.Measure = s.Summary();
            course.Reset = s.Reset;
            course.DrawResult = (art, k) =>
            {
                DjGame.Served(art, s, 92, 92, k.Time);
                k.Parts.Draw(art);
            };
            course.Steps = new[]
            {
                new PotatoKitchen.StepDef
                {
                    Name = "물에 된장 · 고추장 풀기", Time = 55, Stove = true, Demo = PotatoKitchen.Demo.Tap,
                    Make = k => new DjPasteGame(k, s),
                    Desc = "250ml 계량컵으로 물을 두 번(500ml) 부어요. 된장 2큰술(2번), 고추장 0.5큰술(반 숟가락 1번)을 넣고 덩어리가 없게 4~6번 저어 풀어요. 불은 아직 켜지 않아요.",
                    Hint = "물 2컵 → 된장 2 → 고추장 1 → 4~6번 풀기", Clue = "원문 1 · 물에 된장과 고추장을 푼다"
                },
                new PotatoKitchen.StepDef
                {
                    Name = "감자 먼저 넣고 5분", Time = 45, Stove = true, Demo = PotatoKitchen.Demo.Tap,
                    Make = k => new DjPotatoGame(k, s),
                    Desc = "한입 크기로 썬 감자 1개를 넣고 불을 켜요. 감자가 가장 늦게 익으니 먼저 5분(4분 30초~6분) 끓이고 눌러요.",
                    Hint = "감자 1 → 5분에 누르기", Clue = "원문 2 · 감자를 먼저 넣고 5분 끓인다"
                },
                new PotatoKitchen.StepDef
                {
                    Name = "양파 · 애호박 넣고 중불", Time = 50, Stove = true, Demo = PotatoKitchen.Demo.Tap,
                    Make = k => new DjVegGame(k, s),
                    Desc = "양파 1/2개, 애호박 1/3개를 넣고 불을 두 칸 줄여 중불로 끓여요. 채소가 어느 정도 익으면(3분~4분 30초, 양파가 반투명) 눌러요. 시간은 원문에 없어 정했어요.",
                    Hint = "양파 1 → 애호박 1 → 불 2칸 줄이기 → 익으면 누르기", Clue = "원문 3 · 양파와 애호박을 넣고 중불"
                },
                new PotatoKitchen.StepDef
                {
                    Name = "두부 · 다진마늘 넣기", Time = 35, Stove = true, Demo = PotatoKitchen.Demo.Tap,
                    Make = k => new DjTofuGame(k, s),
                    Desc = "깍둑 썬 두부 1/2모를 넣고, 다진마늘 0.5큰술(반 숟가락 1번)을 넣어요.",
                    Hint = "두부 1 → 마늘 1", Clue = "원문 4 · 채소가 어느 정도 익으면 두부와 마늘"
                },
                new PotatoKitchen.StepDef
                {
                    Name = "대파 · 청양고추 넣고 2~3분", Time = 45, Stove = true, Demo = PotatoKitchen.Demo.Tap,
                    Make = k => new DjFinishGame(k, s),
                    Desc = "송송 썬 대파를 한 줌, 청양고추 1개를 넣고 2~3분 더 끓여 눌러요.",
                    Hint = "대파 1 → 청양고추 1 → 2~3분에 누르기", Clue = "원문 5 · 대파와 청양고추를 넣고 2~3분"
                },
                new PotatoKitchen.StepDef
                {
                    Name = "간 보고 싱거우면 된장 조금 더", Time = 40, Stove = true, Demo = PotatoKitchen.Demo.Tap,
                    Make = k => new DjTasteGame(k, s),
                    Desc = "국물을 한 숟가락 떠 맛을 봐요. 싱거우면 된장을 반 큰술씩 넣어 맞춰요. 이미 맞으면 넣지 않아요.",
                    Hint = "맛보기 1 → 싱거우면 된장 반 큰술씩", Clue = "원문 6 · 간을 보고 싱거우면 된장을 조금 더"
                }
            };
            course.Measure = s.Summary();
            return course;
        }
    }

    // ====================================================================== art
    /// <summary>
    /// A09 된장찌개 in a 뚝배기: water clouding brown as the paste is worked in, potato chunks going from raw white to
    /// soft yellow, onion squares turning translucent, half-moons of 애호박 with green skin, white tofu cubes, garlic,
    /// scallion and green chili rings, and the broth bubbling.
    /// </summary>
    internal static class DjArt
    {
        private static readonly Color32 Out = KitchenArt.Out;
        public static readonly Color32 PotatoRaw = Hex("#f2ead0"), PotatoDone = Hex("#f2d47a"), StewC = Hex("#a8662a"), WaterC = Hex("#c8d4d4");

        private static Color32 Shade(Color32 c, float l, int x, int y) => DongpoArt.Shade(c, l, x, y);
        private static float C01(float v) => Mathf.Clamp01(v);

        public static Color32 StewColor(DjState s, float mix = 1)
        {
            float paste = C01((s.Doen + s.Extra * .5f) / 2) * Mathf.Lerp(.35f, 1, s.Dissolve * mix);
            Color32 c = Mix(WaterC, StewC, paste * .9f);
            return Mix(c, GangDoenjangArt.Gochu, C01(s.Gochu) * .2f);
        }

        private static Vector2 Spot(float cx, float cy, float rx, float ry, int n, float spread)
        {
            float ang = Hash(n, 13) * Mathf.PI * 2, d = Mathf.Sqrt(Hash(17, n)) * spread;
            return new Vector2(Mathf.Round(cx + Mathf.Cos(ang) * d * rx), Mathf.Round(cy + Mathf.Sin(ang) * d * ry));
        }

        /// <summary>A half-moon slice of 애호박 lying flat: pale green flesh, a ring of seeds, the dark green skin round the curve.</summary>
        public static void HalfMoon(PixelCanvas a, float cx, float cy, float r, float cook, Color32 stew, int seed)
        {
            if (ScenarioNextArt.Zucchini(a, cx, cy, r, cook, stew, seed)) return;
            float ang = Hash(seed, 3) * Mathf.PI * 2;
            float ca = Mathf.Cos(ang), sa = Mathf.Sin(ang);
            Color32 flesh = Mix(Mix(GangDoenjangArt.ZucC, Hex("#c8d070"), C01(cook) * .45f), stew, .12f + C01(cook) * .1f);
            for (int y = Mathf.FloorToInt(cy - r - 1); y <= cy + r + 1; y++)
            for (int x = Mathf.FloorToInt(cx - r - 1); x <= cx + r + 1; x++)
            {
                float dx = x + .5f - cx, dy = (y + .5f - cy) / .7f;
                float u = dx * ca + dy * sa, v = -dx * sa + dy * ca;
                float d = Mathf.Sqrt(u * u + v * v);
                bool inside = d <= r && v >= 0;
                if (!inside)
                {
                    if (d <= r + 1 && v >= -1)
                        a.Blend(x, y, Out, .55f);
                    continue;
                }

                Color32 c = d > r - 1.2f ? GangDoenjangArt.ZucSkin : flesh;
                float light = .78f - (y - cy) / r * .1f;
                if (Mathf.Abs(d - r * .45f) < .6f && Hash(x * 3 + seed, y) < .5f)
                    c = Mix(flesh, Hex("#f4f0d0"), .6f);
                a.Blend(x, y, Shade(c, light, x, y));
            }
        }

        /// <summary>A square of onion: pale layers, turning see-through and golden-brown as it cooks in the stew.</summary>
        public static void OnionBit(PixelCanvas a, float x, float y, float cook, Color32 stew, int seed)
        {
            if (ScenarioNextArt.Onion(a, x, y, cook, stew, seed)) return;
            int px = Mathf.RoundToInt(x), py = Mathf.RoundToInt(y);
            int w = 4 + (Hash(seed, 1) < .5f ? 1 : 0), h = 3;
            Color32 c = Mix(GangDoenjangArt.OnionC, stew, .1f + C01(cook) * .4f);
            a.FillRect(px - 1, py - 1, w + 2, h + 2, Out, .4f);
            for (int j = 0; j < h; j++)
            for (int i = 0; i < w; i++)
                a.Blend(px + i, py + j, Shade(c, j == 0 ? .9f : .72f, px + i, py + j), .95f - C01(cook) * .2f);
            a.Blend(px + 1, py + 1, Shade(c, .55f, px, py));
        }

        /// <summary>A soft white tofu cube in the stew, a brown tinge round its foot.</summary>
        public static void TofuCube(PixelCanvas a, float x, float y, Color32 stew, int seed)
        {
            if (ScenarioNextArt.Tofu(a, x, y, stew, seed)) return;
            int px = Mathf.RoundToInt(x), py = Mathf.RoundToInt(y);
            const int w = 7, top = 3, front = 4;
            a.FillRect(px - 1, py - 1, w + 2, top + front + 2, Out, .55f);
            for (int j = 0; j < top + front; j++)
            for (int i = 0; i < w; i++)
            {
                bool topFace = j < top;
                float light = topFace ? .97f - j * .02f : i == w - 1 ? .62f : .8f - (j - top) * .05f;
                Color32 c = GangDoenjangArt.TofuC;
                if (!topFace && j >= top + front - 2)
                    c = Mix(c, stew, .45f);
                a.Blend(px + i, py + j, Shade(c, light, px + i, py + j));
            }

            a.Blend(px + 1, py, Hex("#ffffff"), .7f);
        }

        /// <summary>
        /// The stew inside the 뚝배기's mouth (<paramref name="rx"/>, <paramref name="ry"/> the inner rim). <paramref name="stir"/>
        /// (0-1) is how far the paste has been worked in this moment (so lumps show before it is stirred).
        /// </summary>
        public static void Stew(PixelCanvas a, float cx, float cy, float rx, float ry, DjState s, float boil, float time, float mix = 1, float portion = 1)
        {
            if (s.Water <= 0)
                return;
            Color32 stew = StewColor(s, mix);
            float level = C01(s.Water / 500f) * portion;
            float lrx = rx * (.82f + .18f * level), lry = ry * (.82f + .18f * level), ly = cy + (1 - level) * 3;
            // The broth: see-through grey water at first, cloudy brown once the 된장 is worked in.
            for (int y = Mathf.FloorToInt(ly - lry); y <= ly + lry; y++)
            for (int x = Mathf.FloorToInt(cx - lrx); x <= cx + lrx; x++)
            {
                float e = Sq((x + .5f - cx) / lrx) + Sq((y + .5f - ly) / lry);
                if (e > 1)
                    continue;
                float n = Vn(x / 4f + time * .25f, y / 2.5f);
                Color32 c = Shade(Mix(stew, Hex("#5a3416"), (n - .5f) * .3f * s.Dissolve), .62f - (y - ly) / lry * .06f - (e > .85f ? .08f : 0), x, y);
                if (y < ly && Mathf.Abs(e - .55f) < .05f && x < cx)
                    c = Mix(c, Hex("#fff0d0"), .3f);
                a.Blend(x, y, c);
            }

            // Lumps of paste not worked in yet: 된장 brown, one red 고추장.
            int lumps = Mathf.RoundToInt((1 - s.Dissolve * mix) * 2.5f * C01(s.Doen / 2));
            for (int i = 0; i < lumps; i++)
                GangDoenjangArt.Dollop(a, cx + (Hash(i, 61) - .5f) * lrx * 1.1f, ly + (Hash(63, i) - .5f) * lry * .8f, GangDoenjangArt.Paste, 1, 1.2f);
            if (s.Gochu > 0 && s.Dissolve * mix < .8f)
                GangDoenjangArt.Dollop(a, cx + lrx * .3f, ly + 2, GangDoenjangArt.Gochu, 1 - s.Dissolve * mix, .9f);

            float vegCook = C01(s.VegMin / 3.5f);
            int n2 = 0;
            // Solids, back to front so nearer pieces overlap.
            var pieces = new System.Collections.Generic.List<(Vector2 p, int kind, int seed)>();
            if (s.Potato > 0)
                for (int i = 0; i < 9; i++, n2++)
                    pieces.Add((Spot(cx, ly, lrx, lry, n2, .78f), 0, i));
            if (s.Onion > 0)
                for (int i = 0; i < 10; i++, n2++)
                    pieces.Add((Spot(cx, ly, lrx, lry, n2, .8f), 1, i));
            if (s.Zuc > 0)
                for (int i = 0; i < 9; i++, n2++)
                    pieces.Add((Spot(cx, ly, lrx, lry, n2, .8f), 2, i));
            if (s.Tofu > 0)
                for (int i = 0; i < 8; i++, n2++)
                    pieces.Add((Spot(cx, ly, lrx, lry, n2, .72f), 3, i));
            pieces.Sort((p, q) => p.p.y.CompareTo(q.p.y));
            foreach (var (p, kind, seed) in pieces)
                switch (kind)
                {
                    case 0:
                        if (!ScenarioNextArt.Potato(a, p.x, p.y, s.PotatoCook, stew)) MashArt.Chunk(a, p.x, p.y, 7, Mix(Mix(PotatoRaw, PotatoDone, C01(s.PotatoCook)), stew, .12f + C01(s.PotatoCook) * .15f), seed + 3);
                        break;
                    case 1:
                        OnionBit(a, p.x, p.y, vegCook, stew, seed);
                        break;
                    case 2:
                        HalfMoon(a, p.x, p.y, 4, vegCook, stew, seed);
                        break;
                    default:
                        TofuCube(a, p.x - 3, p.y - 3, stew, seed);
                        break;
                }

            if (s.Garlic > 0)
                for (int i = 0; i < 16; i++)
                {
                    Vector2 p = Spot(cx, ly, lrx, lry, 400 + i, .7f);
                    a.Blend((int)p.x, (int)p.y, Mix(GangDoenjangArt.GarlicC, stew, .2f));
                }

            if (s.Pa > 0)
                for (int i = 0; i < Mathf.RoundToInt(18 * Mathf.Min(2, s.Pa)); i++)
                {
                    Vector2 p = Spot(cx, ly, lrx, lry, 200 + i, .82f);
                    OchazukeArt.Ring(a, p.x - 1, p.y - 1, i);
                }

            if (s.Chili > 0)
                for (int i = 0; i < Mathf.RoundToInt(7 * Mathf.Min(3, s.Chili)); i++)
                {
                    Vector2 p = Spot(cx, ly, lrx, lry, 260 + i, .75f);
                    GangDoenjangArt.ChiliRing(a, p.x - 1, p.y - 1);
                }

            if (boil > 0)
                GangDoenjangArt.Bubbles(a, cx, ly, lrx, lry, boil, 0, stew, time);
        }

        /// <summary>A potato cut into chunks on a plate (<paramref name="gone"/> leaves the plate bare).</summary>
        public static void PotatoPlate(PixelCanvas a, float cx, float cy, bool gone)
        {
            EggplantArt.Plate(a, cx, cy, 24, 10);
            if (gone)
                return;
            for (int i = 0; i < 9; i++)
                if (!ScenarioNextArt.Potato(a, cx - 10 + (i % 4) * 6 + (i / 4) * 2, cy - 4 + (i / 4) * 3 - (i % 2), 0, PotatoRaw)) MashArt.Chunk(a, cx - 10 + (i % 4) * 6 + (i / 4) * 2, cy - 4 + (i / 4) * 3 - (i % 2), 7, PotatoRaw, i + 3);
        }

        public static void OnionPlate(PixelCanvas a, float cx, float cy, bool gone)
        {
            EggplantArt.Plate(a, cx, cy, 22, 9);
            if (!gone)
                for (int i = 0; i < 12; i++)
                    OnionBit(a, cx - 11 + (i % 4) * 5 + (i / 4) % 2 * 2, cy - 5 + (i / 4) * 3, 0, GangDoenjangArt.OnionC, i);
        }

        public static void ZucPlate(PixelCanvas a, float cx, float cy, bool gone)
        {
            EggplantArt.Plate(a, cx, cy, 22, 9);
            if (!gone)
                for (int i = 0; i < 9; i++)
                    HalfMoon(a, cx - 10 + (i % 3) * 9 + (i / 3) % 2 * 3, cy - 4 + (i / 3) * 3, 4, 0, GangDoenjangArt.ZucC, i);
        }

        public static void TofuPlate(PixelCanvas a, float cx, float cy, bool gone)
        {
            EggplantArt.Plate(a, cx, cy, 24, 10);
            if (!gone)
                for (int i = 0; i < 8; i++)
                    TofuCube(a, cx - 15 + (i % 4) * 8, cy - 8 + (i / 4) * 5, GangDoenjangArt.TofuC, i);
        }

        /// <summary>A steel soup spoon, its bowl at (x, y) holding a little of the broth, the handle off to the upper right.</summary>
        public static void Spoon(PixelCanvas a, float x, float y, Color32 broth, bool full)
        {
            for (int i = 0; i < 26; i++)
            {
                float hx = x + 5 + i * .9f, hy = y - 2 - i * .6f;
                a.FillRect(Mathf.Round(hx) - 1, Mathf.Round(hy) - 1, 3, 3, Out);
            }

            for (int i = 0; i < 26; i++)
            {
                float hx = x + 5 + i * .9f, hy = y - 2 - i * .6f;
                a.FillRect(Mathf.Round(hx), Mathf.Round(hy), 1, 1, Sh(KitchenArt.Steel, .85f, 0, 0));
            }

            a.Ellipse(x, y, 7, 4.5f, Out);
            a.Ellipse(x, y, 6, 3.5f, Sh(KitchenArt.Steel, .8f, 0, 0));
            if (full)
                a.Ellipse(x, y + .5f, 4.5f, 2.5f, Shade(broth, .66f, 0, 0));
            a.FillRect(Mathf.Round(x - 4), Mathf.Round(y - 2), 2, 1, Hex("#ffffff"));
        }
    }

    // ====================================================================== games
    internal abstract class DjGame : PhaseGame
    {
        protected readonly DjState S;
        protected static readonly Vector2 PotC = new Vector2(144, 98), ClockAt = new Vector2(36, 82), KnobAt = new Vector2(30, 156);
        protected const float Rx = 52, Ry = 19, Depth = 30;

        protected DjGame(KitchenContext k, DjState s) : base(k) => S = s;

        protected override void Commit() => S.Changed?.Invoke();

        protected static float SurfaceY => PotC.y + 2;

        /// <summary>Fills in what the steps before <paramref name="step"/> would have put in, when they were skipped.</summary>
        protected static void Before(DjState s, int step)
        {
            if (step > 1 && s.Water <= 0)
            {
                s.Water = 500;
                s.Doen = 2;
                s.Gochu = 1;
                s.Stirs = 5;
            }

            if (step > 2 && s.Potato <= 0)
            {
                s.Potato = 1;
                s.PotatoMin = 5;
            }

            if (step > 3 && s.Onion <= 0)
            {
                s.Onion = s.Zuc = 1;
                s.Fire = 2;
                s.VegMin = 3.5f;
            }

            if (step > 4 && s.Tofu <= 0)
                s.Tofu = s.Garlic = 1;
            if (step > 5 && s.Pa <= 0)
            {
                s.Pa = s.Chili = 1;
                s.LastMin = 2.5f;
            }
        }

        /// <summary>The 뚝배기 on the burner with the stew in it.</summary>
        protected void Pot(PixelCanvas a, int fire, float boil, float mix = 1)
        {
            PuddingArt.Burner(a, PotC.x, PotC.y + Depth - 8, Rx - 10, Ry - 5, fire > 0, K.Time);
            GangDoenjangArt.Ttukbaegi(a, PotC.x, PotC.y, Rx, Ry, Depth, c => DjArt.Stew(c, PotC.x, PotC.y + 1, Rx - 7, Ry - 5, S, boil, K.Time, mix));
            if (boil > .3f)
                JokbalTacoArt.Steam(a, PotC.x - 10, PotC.y - 22, 56, boil, K.Time);
            KimchiJeonArt.Knob(a, KnobAt.x, KnobAt.y, fire);
        }

        public static void Served(PixelCanvas a, DjState s, float cx, float cy, float time)
        {
            // On a wooden trivet, still bubbling.
            a.FillRect(cx - 62, cy + 30, 124, 8, KitchenArt.Out);
            a.FillRect(cx - 61, cy + 31, 122, 6, Hex("#8a5a34"));
            a.FillRect(cx - 61, cy + 31, 122, 1, Hex("#b07a4a"));
            GangDoenjangArt.Ttukbaegi(a, cx, cy, 60, 22, 30, c => DjArt.Stew(c, cx, cy + 1, 52, 17, s, .5f, time));
            JokbalTacoArt.Steam(a, cx - 12, cy - 26, 64, 1, time);
        }
    }

    // ====================================================================== 1. 물에 된장 · 고추장 풀기
    internal sealed class DjPasteGame : DjGame
    {
        private static readonly Vector2 JugAt = new Vector2(52, 112), DoenAt = new Vector2(256, 130), GochuAt = new Vector2(296, 104);

        public DjPasteGame(KitchenContext k, DjState s) : base(k, s)
        {
            S.Reset();
            Add(new Phase
            {
                Key = "water", Label = "물 붓기 (250ml 컵)", Max = 4, Lo = 2, Hi = 2, Zone = "500ml", Sound = Sfx.Pour, Act = .7f,
                Set = v => S.Water = v * 250, Text = v => $"{v * 250:0}ml",
                Note = v => v < 2 ? "물이 적어 짜고 되직해요" : "물이 많아 싱거워요"
            });
            Add(new Phase
            {
                Key = "doen", Label = "된장 넣기", Max = 4, Lo = 2, Hi = 2, Zone = "2큰술", Sound = Sfx.Plop, Act = .55f,
                Set = v => S.Doen = v, Text = v => $"{v:0}큰술",
                Note = v => v < 2 ? "된장이 모자라 국물이 밍밍해요" : "된장이 많아 짜고 텁텁해요"
            });
            Add(new Phase
            {
                Key = "gochu", Label = "고추장 넣기", Max = 3, Lo = 1, Hi = 1, Zone = "0.5큰술", Sound = Sfx.Plop, Act = .55f,
                Set = v => S.Gochu = v, Text = v => $"{v * .5f:0.#}큰술",
                Note = v => v < 1 ? "고추장을 빠뜨렸어요" : "고추장이 많아 된장 맛을 덮어요"
            });
            Add(new Phase
            {
                Key = "stir", Label = "풀기", Max = 9, Lo = 4, Hi = 6, Zone = "4~6번", Sound = Sfx.Stir, Act = .4f,
                Set = v => S.Stirs = v, Text = v => v >= 4 ? $"{v:0}번 · 덩어리 없이 풀렸어요" : $"{v:0}번 · 덩어리가 남았어요",
                Note = v => v < 4 ? "된장 덩어리가 그대로 남았어요" : "너무 오래 저어 손만 아파요"
            });
        }

        protected override string Hint => "물 2컵 → 된장 2 → 고추장 1 → 4~6번 풀기";
        protected override string GoodNote() => "물 500ml에 된장 · 고추장을 덩어리 없이 풀었어요";

        public override void Skip()
        {
            S.Water = 500;
            S.Doen = 2;
            S.Gochu = 1;
            S.Stirs = 5;
        }

        public override void Art(PixelCanvas a)
        {
            Pot(a, 0, 0);
            float cups = Get("water").Value;
            if (!(Is("water") && Acting))
                a.Blit(PuddingArt.Jug(cups < 4 ? 250f / 330 : 0, DjArt.WaterC), JugAt.x - 17, JugAt.y - 20);
            GangDoenjangArt.Tub(a, DoenAt.x, DoenAt.y, GangDoenjangArt.Paste, 1 - S.Doen * .15f);
            GangDoenjangArt.Tub(a, GochuAt.x, GochuAt.y, GangDoenjangArt.Gochu, 1 - S.Gochu * .15f);
        }

        public override void ArtTop(PixelCanvas a)
        {
            if (Is("water") && Acting)
            {
                float t = T, tip = Mathf.Min(1, t * 3);
                a.BlitRotated(PuddingArt.Jug((1 - t) * 250f / 330, DjArt.WaterC), PotC.x + 12, PotC.y - 46, -.9f * tip, -2, -2);
                if (t > .25f && t < .9f)
                    for (float y = PotC.y - 40; y < SurfaceY; y++)
                    {
                        float x = PotC.x + 8 + Mathf.Sin(y * .4f + K.Time * 20) * .5f;
                        a.FillRect(Mathf.Round(x) - 1, y, 5, 1, KitchenArt.Out, .35f);
                        a.FillRect(Mathf.Round(x), y, 3, 1, Mix(DjArt.WaterC, Hex("#ffffff"), .3f));
                    }
            }

            if ((Is("doen") || Is("gochu")) && Acting)
            {
                bool doen = Is("doen");
                Vector2 from = doen ? DoenAt : GochuAt, to = new Vector2(PotC.x + (doen ? -6 : 14), SurfaceY);
                float t = T, x = Mathf.Lerp(from.x, to.x, t), y = Mathf.Lerp(from.y - 4, to.y, t) - Mathf.Sin(t * Mathf.PI) * 26;
                GangDoenjangArt.WoodSpoon(a, x, y);
                GangDoenjangArt.Dollop(a, x, y - 1, doen ? GangDoenjangArt.Paste : GangDoenjangArt.Gochu, 1, doen ? .7f : .45f);
            }

            if (Is("stir") && !Done)
            {
                float ang = K.Time * 9 * (Acting ? 1 : 0) + V("stir") * 2.1f;
                GangDoenjangArt.WoodSpoon(a, PotC.x + Mathf.Cos(ang) * 22, SurfaceY + Mathf.Sin(ang) * 7, .3f);
            }

            if (Done || Acting)
                return;
            if (Is("water") && V("water") < 2)
                Arrow(a, JugAt.x, JugAt.y - 26);
            else if (Is("doen") && V("doen") < 2)
                Arrow(a, DoenAt.x, DoenAt.y - 14);
            else if (Is("gochu") && V("gochu") < 1)
                Arrow(a, GochuAt.x, GochuAt.y - 14);
        }
    }

    // ====================================================================== 2. 감자 먼저 5분
    internal sealed class DjPotatoGame : DjGame
    {
        private static readonly Vector2 PlateAt = new Vector2(268, 140);

        public DjPotatoGame(KitchenContext k, DjState s) : base(k, s)
        {
            Before(S, 2);
            S.Potato = S.PotatoMin = 0;
            Add(new Phase
            {
                Key = "potato", Label = "감자 넣기", Max = 2, Lo = 1, Hi = 1, Zone = "1개", Sound = Sfx.Plop, Act = .5f,
                Set = v => S.Potato = v, Text = v => v <= 0 ? "아직" : $"{v:0}개",
                OnTap = () => K.Play(Sfx.Tick),
                Note = v => v < 1 ? "감자를 넣지 않았어요" : "감자가 너무 많아 국물이 텁텁해요"
            });
            Add(new Phase
            {
                Key = "boil", Label = "감자 끓이기", Kind = PhaseKind.Timed, Max = 9, Lo = 4.5f, Hi = 6, Rate = .6f, Zone = "5분", Sound = Sfx.Tick,
                Weight = 2, Shout = "5분!", Set = v => S.PotatoMin = v,
                Text = v => RmState.Mmss(v) + " · " + (v > 6 ? "감자가 부서져요" : v >= 4.5f ? "젓가락이 반쯤 들어가요" : v > 1.5f ? "보글보글 끓는 중" : "데워지는 중"),
                Note = v => v < 4.5f ? "감자가 덜 익어 서걱거려요" : "감자를 너무 오래 끓여 부서졌어요"
            });
        }

        protected override string Hint => "감자 1 → 5분에 누르기";
        protected override string GoodNote() => $"감자를 먼저 {RmState.Mmss(S.PotatoMin)} 끓였어요";

        public override void Skip()
        {
            S.Potato = 1;
            S.PotatoMin = 5;
        }

        public override void Art(PixelCanvas a)
        {
            bool on = Past("potato");
            float boil = Is("boil") ? Mathf.Clamp01(S.PotatoMin / 1.5f) * .9f : Finished ? .9f : 0;
            bool falling = Is("potato") && Acting;
            float keep = S.Potato;
            if (falling)
                S.Potato = 0;
            Pot(a, on ? 4 : 0, boil);
            S.Potato = keep;
            if (Reached("boil"))
                TacoGame.Clock(a, ClockAt.x, ClockAt.y, S.PotatoMin);
            DjArt.PotatoPlate(a, PlateAt.x, PlateAt.y, S.Potato > 0);
        }

        public override void ArtTop(PixelCanvas a)
        {
            if (Is("potato") && Acting)
            {
                float t = T;
                for (int i = 0; i < 9; i++)
                {
                    float x = Mathf.Lerp(PlateAt.x - 10 + (i % 4) * 6, PotC.x - 16 + (i % 4) * 9, t), y = Mathf.Lerp(PlateAt.y - 4 + (i / 4) * 3, SurfaceY - 4 + (i / 4) * 4, t) - Mathf.Sin(t * Mathf.PI) * 26;
                    MashArt.Chunk(a, x, y, 7, DjArt.PotatoRaw, i + 3);
                }
            }
            else if (!Done && Is("potato") && S.Potato < 1)
                Arrow(a, PlateAt.x, PlateAt.y - 14);
        }
    }

    // ====================================================================== 3. 양파 · 애호박 중불
    internal sealed class DjVegGame : DjGame
    {
        private static readonly Vector2 OnionAt = new Vector2(270, 108), ZucAt = new Vector2(270, 148);
        private static readonly string[] FireName = { "센불", "중강불", "중불", "약불", "꺼짐" };

        public DjVegGame(KitchenContext k, DjState s) : base(k, s)
        {
            Before(S, 3);
            S.Onion = S.Zuc = S.VegMin = 0;
            S.Fire = 4;
            Add(new Phase
            {
                Key = "onion", Label = "양파 넣기", Max = 2, Lo = 1, Hi = 1, Zone = "1/2개", Sound = Sfx.Plop, Act = .5f,
                Set = v => S.Onion = v, Text = v => v <= 0 ? "아직" : $"{v * .5f:0.#}개",
                Note = v => v < 1 ? "양파를 빠뜨렸어요" : "양파가 많아 국물이 달아요"
            });
            Add(new Phase
            {
                Key = "zuc", Label = "애호박 넣기", Max = 2, Lo = 1, Hi = 1, Zone = "1/3개", Sound = Sfx.Plop, Act = .5f,
                Set = v => S.Zuc = v, Text = v => v <= 0 ? "아직" : v < 2 ? "1/3개" : "2/3개",
                Note = v => v < 1 ? "애호박을 빠뜨렸어요" : "애호박이 많아 국물이 묽어요"
            });
            Add(new Phase
            {
                Key = "fire", Label = "불 줄이기", Max = 4, Lo = 2, Hi = 2, Zone = "중불", Sound = Sfx.Tick, Act = .3f,
                Set = v => S.Fire = 4 - v, Text = v => FireName[Mathf.Clamp(Mathf.RoundToInt(v), 0, 4)],
                Note = v => v < 2 ? "센불 그대로라 국물이 졸고 채소가 뭉개져요" : "불이 너무 약해 끓지 않아요"
            });
            Add(new Phase
            {
                Key = "veg", Label = "채소 익히기", Kind = PhaseKind.Timed, Max = 8, Lo = 3, Hi = 4.5f, Rate = .55f, Zone = "어느 정도 익으면", Sound = Sfx.Tick,
                Weight = 2, Shout = "양파가 반투명!", Set = v => S.VegMin = v,
                Text = v => RmState.Mmss(v) + " · " + (v > 4.5f ? "애호박이 물러져요" : v >= 3 ? "양파가 반투명해요" : "아직 아삭해요"),
                Note = v => v < 3 ? "채소가 덜 익었는데 두부를 넣었어요" : "채소가 너무 익어 물러졌어요"
            });
        }

        protected override string Hint => "양파 1 → 애호박 1 → 불 2칸 줄이기 → 익으면 누르기";
        protected override string GoodNote() => $"중불에서 {RmState.Mmss(S.VegMin)}, 양파가 반투명해졌어요";

        public override void Skip()
        {
            S.Onion = S.Zuc = 1;
            S.Fire = 2;
            S.VegMin = 3.5f;
        }

        private int Level => Mathf.Clamp(Mathf.RoundToInt(S.Fire), 0, 4);

        public override void Art(PixelCanvas a)
        {
            bool onionFly = Is("onion") && Acting, zucFly = Is("zuc") && Acting;
            float o = S.Onion, z = S.Zuc;
            if (onionFly)
                S.Onion = 0;
            if (zucFly)
                S.Zuc = 0;
            Pot(a, Level, Level <= 0 ? 0 : Level >= 3 ? .9f : Level == 2 ? .6f : .3f);
            S.Onion = o;
            S.Zuc = z;
            if (Reached("veg"))
                TacoGame.Clock(a, ClockAt.x, ClockAt.y, S.VegMin);
            DjArt.OnionPlate(a, OnionAt.x, OnionAt.y, S.Onion > 0);
            DjArt.ZucPlate(a, ZucAt.x, ZucAt.y, S.Zuc > 0);
        }

        public override void ArtTop(PixelCanvas a)
        {
            if ((Is("onion") || Is("zuc")) && Acting)
            {
                bool onion = Is("onion");
                Vector2 from = onion ? OnionAt : ZucAt;
                float t = T;
                for (int i = 0; i < 9; i++)
                {
                    float x = Mathf.Lerp(from.x - 10 + (i % 3) * 8, PotC.x - 14 + (i % 3) * 12, t), y = Mathf.Lerp(from.y - 4 + (i / 3) * 3, SurfaceY - 4 + (i / 3) * 4, t) - Mathf.Sin(t * Mathf.PI) * 24;
                    if (onion)
                        DjArt.OnionBit(a, x, y, 0, GangDoenjangArt.OnionC, i);
                    else
                        DjArt.HalfMoon(a, x, y, 4, 0, GangDoenjangArt.ZucC, i);
                }
            }

            if (Done || Acting)
                return;
            if (Is("onion") && S.Onion < 1)
                Arrow(a, OnionAt.x, OnionAt.y - 14);
            else if (Is("zuc") && S.Zuc < 1)
                Arrow(a, ZucAt.x, ZucAt.y - 14);
            else if (Is("fire") && V("fire") < 2)
                Arrow(a, KnobAt.x, KnobAt.y - 18);
        }
    }

    // ====================================================================== 4. 두부 · 마늘
    internal sealed class DjTofuGame : DjGame
    {
        private static readonly Vector2 TofuAt = new Vector2(268, 146), GarlicAt = new Vector2(276, 106);

        public DjTofuGame(KitchenContext k, DjState s) : base(k, s)
        {
            Before(S, 4);
            S.Tofu = S.Garlic = 0;
            Add(new Phase
            {
                Key = "tofu", Label = "두부 넣기", Max = 2, Lo = 1, Hi = 1, Zone = "1/2모", Sound = Sfx.Plop, Act = .55f,
                Set = v => S.Tofu = v, Text = v => v <= 0 ? "아직" : $"{v * .5f:0.#}모",
                Note = v => v < 1 ? "두부를 빠뜨렸어요" : "두부가 많아 국물이 모자라요"
            });
            Add(new Phase
            {
                Key = "garlic", Label = "다진마늘 넣기", Max = 3, Lo = 1, Hi = 1, Zone = "0.5큰술", Sound = Sfx.Plop, Act = .45f,
                Set = v => S.Garlic = v, Text = v => $"{v * .5f:0.#}큰술",
                Note = v => v < 1 ? "마늘을 빠뜨려 국물 맛이 심심해요" : "마늘이 많아 된장 향을 덮어요"
            });
        }

        protected override string Hint => "두부 1 → 마늘 1";
        protected override string GoodNote() => "두부 반 모와 다진마늘 반 큰술을 넣었어요";

        public override void Skip()
        {
            S.Tofu = 1;
            S.Garlic = 1;
        }

        public override void Art(PixelCanvas a)
        {
            float t0 = S.Tofu, g0 = S.Garlic;
            if (Is("tofu") && Acting)
                S.Tofu = 0;
            if (Is("garlic") && Acting)
                S.Garlic = 0;
            Pot(a, 2, .6f);
            S.Tofu = t0;
            S.Garlic = g0;
            DjArt.TofuPlate(a, TofuAt.x, TofuAt.y, S.Tofu > 0);
            GangDoenjangArt.GarlicDish(a, GarlicAt.x, GarlicAt.y, 1 - Mathf.Min(1, S.Garlic));
        }

        public override void ArtTop(PixelCanvas a)
        {
            if (Is("tofu") && Acting)
            {
                float t = T;
                for (int i = 0; i < 8; i++)
                {
                    float x = Mathf.Lerp(TofuAt.x - 15 + (i % 4) * 8, PotC.x - 18 + (i % 4) * 11, t), y = Mathf.Lerp(TofuAt.y - 8 + (i / 4) * 5, SurfaceY - 6 + (i / 4) * 6, t) - Mathf.Sin(t * Mathf.PI) * 24;
                    DjArt.TofuCube(a, x, y, GangDoenjangArt.TofuC, i);
                }
            }

            if (Is("garlic") && Acting)
            {
                float t = T, x = Mathf.Lerp(GarlicAt.x, PotC.x + 6, t), y = Mathf.Lerp(GarlicAt.y - 4, SurfaceY, t) - Mathf.Sin(t * Mathf.PI) * 22;
                GangDoenjangArt.WoodSpoon(a, x, y);
                for (int i = 0; i < 8; i++)
                    a.Blend(Mathf.RoundToInt(x - 3 + i % 4 * 2), Mathf.RoundToInt(y - 1 + i / 4), GangDoenjangArt.GarlicC);
            }

            if (Done || Acting)
                return;
            if (Is("tofu") && S.Tofu < 1)
                Arrow(a, TofuAt.x, TofuAt.y - 16);
            else if (Is("garlic") && S.Garlic < 1)
                Arrow(a, GarlicAt.x, GarlicAt.y - 12);
        }
    }

    // ====================================================================== 5. 대파 · 청양고추 2~3분
    internal sealed class DjFinishGame : DjGame
    {
        private static readonly Vector2 DishAt = new Vector2(268, 140);

        public DjFinishGame(KitchenContext k, DjState s) : base(k, s)
        {
            Before(S, 5);
            S.Pa = S.Chili = S.LastMin = 0;
            Add(new Phase
            {
                Key = "pa", Label = "대파 넣기", Max = 3, Lo = 1, Hi = 1, Zone = "한 줌", Sound = Sfx.Salt, Act = .45f,
                Set = v => S.Pa = v, Text = v => v <= 0 ? "아직" : $"{v:0}줌",
                OnTap = () => Toss(DishAt + new Vector2(-9, -4), new Vector2(PotC.x, SurfaceY), OchazukeArt.ScallionC, 16, 40),
                Note = v => v < 1 ? "대파를 빠뜨렸어요" : "대파가 너무 많아요"
            });
            Add(new Phase
            {
                Key = "chili", Label = "청양고추 넣기", Max = 3, Lo = 1, Hi = 1, Zone = "1개", Sound = Sfx.Salt, Act = .45f,
                Set = v => S.Chili = v, Text = v => v <= 0 ? "아직" : $"{v:0}개",
                OnTap = () => Toss(DishAt + new Vector2(10, -4), new Vector2(PotC.x, SurfaceY), Hex("#2e6a1e"), 9, 36),
                Note = v => v < 1 ? "청양고추를 빠뜨려 칼칼한 맛이 없어요" : "청양고추가 많아 너무 매워요"
            });
            Add(new Phase
            {
                Key = "last", Label = "마저 끓이기", Kind = PhaseKind.Timed, Max = 5, Lo = 2, Hi = 3, Rate = .4f, Zone = "2~3분", Sound = Sfx.Tick,
                Weight = 2, Shout = "2~3분!", Set = v => S.LastMin = v,
                Text = v => RmState.Mmss(v) + " · " + (v > 3 ? "대파가 누렇게 숨이 죽어요" : v >= 2 ? "향이 우러났어요" : "대파가 아직 생생해요"),
                Note = v => v < 2 ? "대파 · 고추 향이 아직 안 우러났어요" : "너무 끓여 대파가 누렇고 국물이 졸았어요"
            });
        }

        protected override string Hint => "대파 1 → 청양고추 1 → 2~3분에 누르기";
        protected override string GoodNote() => $"대파 · 청양고추를 넣고 {RmState.Mmss(S.LastMin)} 끓였어요";

        public override void Skip()
        {
            S.Pa = S.Chili = 1;
            S.LastMin = 2.5f;
        }

        public override void Art(PixelCanvas a)
        {
            Pot(a, 2, .6f);
            if (Reached("last"))
                TacoGame.Clock(a, ClockAt.x, ClockAt.y, S.LastMin);
            GangDoenjangArt.PaDish(a, DishAt.x, DishAt.y, S.Pa <= 0, S.Chili <= 0);
        }

        public override void ArtTop(PixelCanvas a)
        {
            if (Done || Acting)
                return;
            if (Is("pa") && S.Pa < 1)
                Arrow(a, DishAt.x - 9, DishAt.y - 14);
            else if (Is("chili") && S.Chili < 1)
                Arrow(a, DishAt.x + 10, DishAt.y - 14);
        }
    }

    // ====================================================================== 6. 간 보고 된장 조금 더
    internal sealed class DjTasteGame : DjGame
    {
        private static readonly Vector2 DoenAt = new Vector2(266, 136);
        private readonly int need, most;

        public DjTasteGame(KitchenContext k, DjState s) : base(k, s)
        {
            Before(S, 6);
            S.Tasted = S.Extra = 0;
            float b = S.BaseSalt;
            // The fewest half-spoons that bring it into .88~.98, and the most that still keep it there.
            need = Mathf.Max(0, Mathf.CeilToInt((.88f - b) / .08f - .001f));
            most = Mathf.Max(need, Mathf.FloorToInt((.98f - b) / .08f + .001f));
            Add(new Phase
            {
                Key = "taste", Label = "간 보기", Max = 2, Lo = 1, Hi = 2, Zone = "한 숟가락", Sound = Sfx.Tap, Act = .9f,
                Set = v => S.Tasted = v, Text = v => v <= 0 ? "아직" : DjState.TasteOf(S.Salt),
                Note = v => "맛을 보지 않았어요"
            });
            Add(new Phase
            {
                Key = "more", Label = "된장 조금 더", Max = 4, Lo = need, Hi = most, Zone = need <= 0 ? "넣지 않기" : need == most ? $"반 큰술 {need}번" : $"반 큰술 {need}~{most}번",
                Sound = Sfx.Plop, Act = .5f, Weight = 2,
                Set = v => S.Extra = v, Text = v => $"반 큰술 {v:0}번 · {DjState.TasteOf(S.Salt)}",
                Note = v => S.Salt < .88f ? "아직 싱거워요. 된장을 조금 더!" : "된장을 너무 더 넣어 짜졌어요"
            });
        }

        protected override string Hint => "맛보기 1 → 싱거우면 된장 반 큰술씩";
        protected override string GoodNote() => $"간을 보고 맞췄어요 · {DjState.TasteOf(S.Salt)}";

        public override void Skip()
        {
            S.Tasted = 1;
            S.Extra = need;
        }

        public override Callout? Shout =>
            Is("more") && !Done ? new Callout(DjState.TasteOf(S.Salt), S.Salt >= .88f && S.Salt <= .98f ? "#a8dcb0" : "#f0c890") : base.Shout;

        public override void Art(PixelCanvas a)
        {
            Pot(a, 1, .35f);
            GangDoenjangArt.Tub(a, DoenAt.x, DoenAt.y, GangDoenjangArt.Paste, .7f - S.Extra * .1f);
        }

        public override void ArtTop(PixelCanvas a)
        {
            Color32 broth = DjArt.StewColor(S);
            if (Is("taste") && Acting)
            {
                // Dip, lift and blow on it.
                float t = T, dip = t < .4f ? t / .4f : 1 - (t - .4f) / .6f;
                DjArt.Spoon(a, PotC.x + 20, Mathf.Lerp(PotC.y - 40, SurfaceY, dip), broth, t > .3f);
            }
            else if (Past("taste") && !Done)
                DjArt.Spoon(a, PotC.x + 64, PotC.y - 46, broth, false);

            if (Is("more") && Acting)
            {
                float t = T, x = Mathf.Lerp(DoenAt.x, PotC.x + 4, t), y = Mathf.Lerp(DoenAt.y - 4, SurfaceY, t) - Mathf.Sin(t * Mathf.PI) * 24;
                GangDoenjangArt.WoodSpoon(a, x, y);
                GangDoenjangArt.Dollop(a, x, y - 1, GangDoenjangArt.Paste, 1, .4f);
            }

            if (Done || Acting)
                return;
            if (Is("taste") && S.Tasted < 1)
                Arrow(a, PotC.x + 20, PotC.y - 50);
            else if (Is("more") && S.Extra < need)
                Arrow(a, DoenAt.x, DoenAt.y - 14);
        }
    }
}
