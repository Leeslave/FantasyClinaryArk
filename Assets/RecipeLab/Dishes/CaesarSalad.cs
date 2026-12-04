using System;
using UnityEngine;
using static FantasyClinaryArk.Px;

namespace FantasyClinaryArk
{
    /// <summary>
    /// One B01 시저 샐러드 (하츠 레시피). The source: 닭다리살 정육 소금 · 후추 밑간; 껍질부터 바삭하게 굽기; 닭을 빼고 팬에 눌어붙은
    /// 것을 디글레이징; 그것을 컵에 담아 살균 난황 2, 디종 머스터드 1 Tbsp, 레몬즙(레몬 반 개), 마늘 2알, 쌀식초 30g, 갈아 둔 치즈, 앤초비
    /// 15g을 넣고 갈기; 올리브오일(180g)을 조금씩 넣으며 계속 갈다 후추; 볼에 샐러드를 넣고 드레싱을 흩뿌려 손으로 버무리기; 접시에
    /// 올려 치킨, 방토, 치즈를 갈아 올리고 치즈 튀일(그라나 빠다노를 팬에 갈아 올려 노릇하게 굽고 부숨)로 마무리.
    /// Decided here (원문에 없어 정한 값): 소금 1~2꼬집, 후추 2~4번, 껍질 6~8분, 뒤집어 3~4분, 디글레이징 액체는 물 3큰술, 긁기 4~6번,
    /// 쌀식초 30g = 2큰술, 갈아 둔 치즈 = 한 줌, 앤초비 15g = 필레 3장, 갈기 3~5번, 오일 170~190g, 튀일 치즈 4~6번 갈기 · 2~3분 ·
    /// 3~5번 부수기, 드레싱 후추 2~4번, 드레싱 3큰술, 손 버무리기 6~10번, 닭 5~7번 썰기, 방토 4~6개, 치즈 2~4번 갈기, 튀일 3~4조각.
    /// </summary>
    internal sealed class CsState
    {
        public float Salt = 2, Pepper = 3;
        public float Placed = 1, SkinMin = 7, Flipped = 1, BackMin = 3.5f;
        public float Out = 1, Water = 3, Scrape = 5, Poured = 1;
        public float Yolk = 2, Mustard = 1, Lemon = 1, Garlic = 2, Vinegar = 2, CheeseIn = 1, Anchovy = 3, Blend = 4;
        public float Oil = 180;
        public float Grate = 5, TuileMin = 2.5f, Cooled = 1, Broken = 4;
        public float DressPepper = 3, Salad = 1, Dress = 3, Toss = 8;
        public float Plated = 1, Slice = 6, Chicken = 1, Tomato = 5, CheeseTop = 3, Tuile = 3;
        public Action Changed;

        private static float C01(float v) => Mathf.Clamp01(v);

        /// <summary>The skin: pale raw, deep gold and crackling at 6~8 minutes skin-down, scorched past it.</summary>
        public float Crisp => C01(SkinMin / 7f) + C01((SkinMin - 8.5f) / 2.5f) * .6f;

        /// <summary>The flesh cooked through from the skin side and then the back.</summary>
        public float Cook => C01((SkinMin * .6f + BackMin) / 7.7f);

        /// <summary>The tuile: grated cheese melting, then lacy gold, then dark and bitter.</summary>
        public float TuileBrown => C01((TuileMin - .8f) / 1.8f) + C01((TuileMin - 3.4f) / 1f) * .6f;

        /// <summary>How much dressing is in the cup (ml), for how high it stands.</summary>
        public float Volume => (Poured > 0 ? Water * 15 : 0) + Yolk * 18 + Mustard * 15 + Lemon * 20 + Garlic * 3 + Vinegar * 15 + CheeseIn * 20 +
                               Anchovy * 5 + Oil * 1.1f;

        public void Reset()
        {
            Salt = Pepper = Placed = SkinMin = Flipped = BackMin = Out = Water = Scrape = Poured = 0;
            Yolk = Mustard = Lemon = Garlic = Vinegar = CheeseIn = Anchovy = Blend = Oil = 0;
            Grate = TuileMin = Cooled = Broken = DressPepper = Salad = Dress = Toss = 0;
            Plated = Slice = Chicken = Tomato = CheeseTop = Tuile = 0;
            Changed?.Invoke();
        }

        public static string OilOf(float g) =>
            g < 60 ? "묽은 소스예요" : g < 140 ? "조금씩 걸쭉해져요" : g < 170 ? "거의 다 됐어요" : g <= 190 ? "마요처럼 크리미해요" : g <= 220 ? "기름져요" : "분리돼요";

        /// <summary>The result card's one line: the few amounts that make this dish. It has to fit the card (the sim measures it).</summary>
        public string Summary() => $"껍질 {RmState.Mmss(SkinMin)} · 오일 {Oil:0}g · 튀일 {RmState.Mmss(TuileMin)}";
    }

    internal static class CaesarSalad
    {
        public static PotatoKitchen.CustomCourse Course(Recipe recipe)
        {
            var s = new CsState();
            var course = new PotatoKitchen.CustomCourse
            {
                Dish = "시저 샐러드",
                Stage = recipe.Id,
                FinishLabel = "완성된 시저 샐러드 보기",
                GoodLine = "닭 껍질이 바삭바삭하고, 닭 육즙을 넣은 드레싱이 고소해! 튀일이 오도독 씹혀.",
                BadLine = "음… 드레싱이 묽거나 분리됐어. 오일은 조금씩, 갈면서 천천히 넣어 봐!",
            };
            s.Changed = () => course.Measure = s.Summary();
            course.Reset = s.Reset;
            course.DrawResult = (art, k) =>
            {
                CsGame.Served(art, s, 160, 108);
                k.Parts.Draw(art);
            };
            course.Steps = new[]
            {
                new PotatoKitchen.StepDef
                {
                    Name = "닭다리살 소금 · 후추 밑간", Time = 30, Demo = PotatoKitchen.Demo.Tap,
                    Make = k => new CsSeasonGame(k, s),
                    Desc = "닭다리살 정육 200g 한 장의 살 쪽에 소금 1~2꼬집, 후추를 2~4번 갈아 밑간해요.",
                    Hint = "소금 1~2 → 후추 2~4", Clue = "1 · 닭다리살 정육을 소금이랑 후추 간을 한다"
                },
                new PotatoKitchen.StepDef
                {
                    Name = "껍질부터 바삭하게 굽기", Time = 50, Stove = true, Demo = PotatoKitchen.Demo.Tap,
                    Make = k => new CsSkinGame(k, s),
                    Desc = "펴서 고른 두께로 만든 닭을 껍질부터 6~8분, 뒤집어 3~4분 구워요. 원문에 없어 정한 참고 시간이며 중심까지 충분히 익었는지 확인해요.",
                    Hint = "올리기 1 → 6~8분에 누르기 → 뒤집기 1 → 3~4분에 누르기", Clue = "2 · 껍질부터 구워서 바삭바삭하게"
                },
                new PotatoKitchen.StepDef
                {
                    Name = "닭 빼고 팬 디글레이징", Time = 40, Stove = true, Demo = PotatoKitchen.Demo.Tap,
                    Make = k => new CsDeglazeGame(k, s),
                    Desc = "닭을 꺼내 두고, 물 3큰술을 부어 팬에 눌어붙은 것을 4~6번 긁어 녹여요. 그 국물은 식힌 뒤 드레싱 컵에 부어요.",
                    Hint = "닭 꺼내기 1 → 물 3 → 긁기 4~6 → 컵에 붓기", Clue = "3 · 닭을 빼두고 팬에 눌러붙은 것들을 디글레이징 (액체는 물 3큰술로 정함)"
                },
                new PotatoKitchen.StepDef
                {
                    Name = "컵에 드레싱 재료 넣고 갈기", Time = 60, Demo = PotatoKitchen.Demo.Tap,
                    Make = k => new CsDressingGame(k, s),
                    Desc = "살균 난황 2, 디종 머스터드 1큰술, 레몬 반 개, 마늘 2알, 쌀식초 30g(2큰술), 보완 기준 치즈 25g, 앤초비 15g(3장)을 넣고 3~5번 갈아요.",
                    Hint = "살균 난황 2 · 머스터드 1 · 레몬 1 · 마늘 2 · 식초 2 · 치즈 1 · 앤초비 3 → 갈기 3~5", Clue = "4 · 디글레이징한 것을 컵에 담고 재료를 넣어 간다"
                },
                new PotatoKitchen.StepDef
                {
                    Name = "올리브오일 조금씩 갈기", Time = 30, Demo = PotatoKitchen.Demo.Hold,
                    Make = k => new CsOilGame(k, s),
                    Desc = "블렌더를 돌린 채 올리브오일을 가늘게 흘려 넣어요. 누르는 동안 부어지고, 170~190g에서 떼면 마요처럼 크리미해요.",
                    Hint = "누르고 붓기 → 170~190g에서 떼기", Clue = "5 · 올리브오일을 조금씩 넣어주면서 계속 간다 (재료 180g)"
                },
                new PotatoKitchen.StepDef
                {
                    Name = "치즈 튀일 굽고 부수기", Time = 45, Stove = true, Demo = PotatoKitchen.Demo.Tap,
                    Make = k => new CsTuileGame(k, s),
                    Desc = "팬에 그라나 빠다노를 4~6번 갈아 둥글게 올리고, 노릇해지는 2~3분에 눌러요. 꺼내 식혀 3~5번 부숴요.",
                    Hint = "치즈 갈기 4~6 → 2~3분에 누르기 → 꺼내기 → 부수기 3~5", Clue = "튀일 · 치즈를 갈아 올려 살짝 구워 노릇하게, 부순다"
                },
                new PotatoKitchen.StepDef
                {
                    Name = "후추 · 드레싱 손으로 버무리기", Time = 40, Demo = PotatoKitchen.Demo.Tap,
                    Make = k => new CsTossGame(k, s),
                    Desc = "드레싱에 후추를 2~4번 갈아 넣어요. 볼의 샐러드 잎에 드레싱 3큰술을 흩뿌리고 손으로 6~10번 버무려요.",
                    Hint = "후추 2~4 → 드레싱 3 → 버무리기 6~10", Clue = "5~6 · 후추를 넣고, 드레싱을 흩뿌려 손으로 잘 버무린다"
                },
                new PotatoKitchen.StepDef
                {
                    Name = "치킨 · 방토 · 튀일 올려 담기", Time = 55, Demo = PotatoKitchen.Demo.Tap,
                    Make = k => new CsPlateGame(k, s),
                    Desc = "샐러드를 접시에 담아요. 닭을 5~7번 썰어 올리고, 방울토마토 4~6개, 치즈를 2~4번 갈아 올린 뒤 튀일 3~4조각을 꽂아요.",
                    Hint = "썰기 5~7 → 치킨 1 → 방토 4~6 → 치즈 2~4 → 튀일 3~4", Clue = "7~8 · 치킨, 방토, 치즈를 갈아 올리고 치즈 튀일로 끝"
                }
            };
            course.Measure = s.Summary();
            return course;
        }
    }

    // ====================================================================== art
    /// <summary>
    /// B01 시저 샐러드: romaine leaves (dark green ruffled edges, a pale crisp rib) glossed with a creamy pale-yellow dressing,
    /// the thigh's skin fried deep gold and crackling, a tall blending cup where the deglazed juices, yolks and the rest are
    /// blitzed into an emulsion that thickens as the oil goes in, a lacy golden Grana Padano tuile broken into shards, red
    /// cherry tomatoes.
    /// </summary>
    internal static class CsArt
    {
        private static readonly Color32 Out = KitchenArt.Out;
        public static readonly Color32 LeafDark = Hex("#3e7a28"), LeafMid = Hex("#78b040"), LeafPale = Hex("#d0e888"), RibC = Hex("#eef4c4"),
            DressC = Hex("#f0dca0"), FondC = Hex("#7a4418"), JuiceC = Hex("#c89a5a"), YolkC = Hex("#f4a020"), MustardC = Hex("#d8a428"),
            GarlicC = Hex("#f4ecd0"), AnchovyC = Hex("#7a5a48"), OilC = Hex("#d8c040"), TomatoC = Hex("#e03a22"), TuileC = Hex("#e8b850");

        private static Color32 Shade(Color32 c, float l, int x, int y) => DongpoArt.Shade(c, l, x, y);
        private static float C01(float v) => Mathf.Clamp01(v);

        /// <summary>One romaine leaf from its base (bx, by) towards <paramref name="ang"/>: ruffled dark edges, a pale rib, dressing glossing it.</summary>
        public static void Leaf(PixelCanvas a, float bx, float by, float ang, float len, float wid, float coat, int seed)
        {
            Vector2 dir = new Vector2(Mathf.Cos(ang), Mathf.Sin(ang)), n = new Vector2(-dir.y, dir.x);
            float ext = len + wid + 2;
            for (int y = Mathf.FloorToInt(by - ext); y <= by + ext; y++)
            for (int x = Mathf.FloorToInt(bx - ext); x <= bx + ext; x++)
            {
                Vector2 d = new Vector2(x + .5f - bx, y + .5f - by);
                float u = Vector2.Dot(d, dir) / len, v = Vector2.Dot(d, n);
                if (u < -.04f || u > 1.04f)
                    continue;
                float uc = C01(u);
                float half = wid * Mathf.Pow(Mathf.Max(0, Mathf.Sin(Mathf.PI * Mathf.Lerp(.12f, 1, uc))), .55f) * (1 + (Vn(uc * 9 + seed * 3.1f, v > 0 ? 1 : 7) - .5f) * .45f);
                float av = Mathf.Abs(v);
                if (av > half + 1)
                    continue;
                if (av > half || u < 0 || u > 1)
                {
                    a.Blend(x, y, Out, .85f);
                    continue;
                }

                float f = av / Mathf.Max(.5f, half);
                Color32 c = Mix(LeafPale, LeafMid, C01(f * 2f + .25f));
                c = Mix(c, LeafDark, C01((f - .55f) * 2.2f) * (.5f + .5f * uc));
                // The rib, broad and pale at the base; veins running out from it.
                if (av < Mathf.Max(.7f, wid * .16f * (1 - uc)))
                    c = RibC;
                else if (Mathf.Abs(Mathf.Sin(u * len * .55f - f * 2.5f)) < .12f)
                    c = Mix(c, LeafPale, .5f);
                float light = .88f - v / Mathf.Max(1, half) * .08f + (Vn(x / 2.2f + seed, y / 1.8f) - .5f) * .14f;
                if (coat > 0 && Vn(x / 2.6f + seed * 5, y / 2.2f) > 1 - coat * .42f)
                {
                    c = Mix(c, DressC, .72f);
                    light += .06f;
                }

                a.Blend(x, y, Shade(c, light, x, y));
            }
        }

        /// <summary>A heap of leaves inside an ellipse, drawn back to front; <paramref name="seed"/> reshuffles them as they are tossed.</summary>
        public static void Salad(PixelCanvas a, float cx, float cy, float rx, float ry, int n, float coat, int seed, float k = 1)
        {
            for (int j = 0; j < n; j++)
            {
                float t = (j + .5f) / n;
                float y = cy + (t - .5f) * 1.8f * ry + (Hash(j, seed + 3) - .5f) * 3;
                float w = Mathf.Sqrt(Mathf.Max(.05f, 1 - Sq((y - cy) / (ry * 1.1f))));
                float x = cx + (Hash(seed + 5, j) - .5f) * 1.7f * rx * w;
                // Leaves lean outwards from the middle of the heap, the ones at the back standing up more.
                float side = (x - cx) / rx;
                float ang = -Mathf.PI / 2 + side * 1.3f + (Hash(j * 3, seed + 7) - .5f) * 1.2f;
                float len = (26 + Hash(j, seed + 11) * 14) * k, wid = (7 + Hash(seed + 13, j) * 2.5f) * k;
                Leaf(a, x - Mathf.Cos(ang) * len * .45f, y - Mathf.Sin(ang) * len * .45f + 3 * k, ang, len, wid, coat, j * 7 + seed);
            }
        }

        /// <summary>A cherry tomato: whole (shiny red, a green star of calyx) or halved cut-side up (gel, seeds).</summary>
        public static void Tomato(PixelCanvas a, float cx, float cy, float r, bool half, int seed = 0)
        {
            a.Ellipse(cx + 1, cy + r * .8f, r, r * .35f, Rgba(0, 0, 0, .25f));
            for (int y = Mathf.FloorToInt(cy - r - 1); y <= cy + r + 1; y++)
            for (int x = Mathf.FloorToInt(cx - r - 1); x <= cx + r + 1; x++)
            {
                float u = (x + .5f - cx) / r, v = (y + .5f - cy) / (half ? r * .75f : r);
                float e = u * u + v * v;
                if (e > 1.25f)
                    continue;
                if (e > 1)
                {
                    a.Blend(x, y, Out);
                    continue;
                }

                Color32 c = TomatoC;
                float light = .86f - v * .12f - u * .08f;
                if (half && e < .62f)
                {
                    // The cut face: pink-red flesh round seeded gel pockets.
                    float ang = Mathf.Atan2(v, u) + seed;
                    bool wall = e < .1f || Mathf.Abs(Mathf.Sin(ang * 1.5f)) < .25f;
                    c = wall ? Hex("#f06a50") : Hex("#f4a070");
                    if (!wall && Hash(x * 3 + seed, y * 5) < .22f)
                        c = Hex("#f4d870");
                    light = .9f;
                }
                else if (!half && u < -.15f && u > -.55f && v < -.2f && v > -.6f)
                    light += .3f;

                a.Blend(x, y, Shade(c, light, x, y));
            }

            if (half)
                return;
            // The calyx: a little green star on top.
            int sx = Mathf.RoundToInt(cx), sy = Mathf.RoundToInt(cy - r + 1);
            a.FillRect(sx - 2, sy, 5, 1, Hex("#3a7a22"));
            a.FillRect(sx, sy - 2, 1, 4, Hex("#3a7a22"));
            a.FillRect(sx - 1, sy - 1, 3, 1, Hex("#5aa032"));
        }

        /// <summary>A Grana Padano tuile: a lacy golden disc with holes, broken into <paramref name="pieces"/> shards that part slightly.</summary>
        public static void Tuile(PixelCanvas a, float cx, float cy, float rx, float ry, float brown, int pieces, int seed)
        {
            Color32 col = brown <= 1 ? Mix(Hex("#f4dc80"), TuileC, C01(brown)) : Mix(TuileC, Hex("#7a4214"), C01((brown - 1) / .6f));
            int m = Mathf.Max(1, pieces);
            for (int y = Mathf.FloorToInt(cy - ry - 1); y <= cy + ry + 1; y++)
            for (int x = Mathf.FloorToInt(cx - rx - 1); x <= cx + rx + 1; x++)
            {
                float u = (x + .5f - cx) / rx, v = (y + .5f - cy) / ry;
                float e = u * u + v * v + (Vn(x / 2.5f + seed, y / 2f) - .5f) * .35f;
                if (e > 1)
                    continue;
                if (Vn(x / 1.5f + seed * 3, y / 1.3f) < .26f)
                    continue;
                float ang = Mathf.Atan2(v, u) + Mathf.PI + (Vn(x / 3f, y / 3f + seed) - .5f) * .5f;
                float sec = ang / (Mathf.PI * 2) * m;
                int si = Mathf.FloorToInt(sec) % m;
                // A crack between shards.
                if (m > 1 && Mathf.Abs(sec - Mathf.Round(sec)) * (Mathf.PI * 2 / m) * Mathf.Sqrt(e) * rx < .9f)
                    continue;
                float mid = (si + .5f) / m * Mathf.PI * 2 - Mathf.PI;
                int ox = m > 1 ? Mathf.RoundToInt(Mathf.Cos(mid) * 2) : 0, oy = m > 1 ? Mathf.RoundToInt(Mathf.Sin(mid) * 1.2f) : 0;
                float light = .86f + (Vn(x / 1.2f, y / 1.2f + seed) - .5f) * .25f - (e > .7f ? .12f : 0);
                a.Blend(x + ox, y + oy + 1, Rgba(60, 30, 10, .35f));
                a.Blend(x + ox, y + oy, Shade(e > .75f ? Mix(col, Hex("#a8601c"), .4f) : col, light, x, y));
            }
        }

        /// <summary>One shard of tuile stuck up in the salad at <paramref name="ang"/>: jagged, lacy, golden.</summary>
        public static void Shard(PixelCanvas a, float cx, float cy, float w, float h, float ang, float brown, int seed)
        {
            Color32 col = brown <= 1 ? Mix(Hex("#f4dc80"), TuileC, C01(brown)) : Mix(TuileC, Hex("#7a4214"), C01((brown - 1) / .6f));
            float ca = Mathf.Cos(ang), sa = Mathf.Sin(ang);
            int ext = Mathf.CeilToInt(Mathf.Max(w, h) + 2);
            for (int y = Mathf.FloorToInt(cy - ext); y <= cy + ext; y++)
            for (int x = Mathf.FloorToInt(cx - ext); x <= cx + ext; x++)
            {
                float dx = x + .5f - cx, dy = y + .5f - cy;
                float u = dx * ca + dy * sa, v = -dx * sa + dy * ca;
                float e = Sq(u / w) + Sq(v / h) + (Vn(u / 2f + seed * 3, v / 2f) - .5f) * .9f + Mathf.Abs(u / w) * .25f;
                if (e > 1.15f)
                    continue;
                if (e > 1)
                {
                    a.Blend(x, y, Out, .8f);
                    continue;
                }

                if (Vn(u / 1.4f + seed, v / 1.3f) < .24f)
                {
                    a.Blend(x, y, Mix(col, Hex("#6a3a14"), .5f));
                    continue;
                }

                a.Blend(x, y, Shade(col, .9f - v / h * .1f + (Vn(x / 1.2f, y / 1.2f) - .5f) * .2f, x, y));
            }
        }

        /// <summary>A flat fillet of anchovy: grey-brown with a silver line.</summary>
        public static void Anchovy(PixelCanvas a, float x, float y, float ang)
        {
            float ca = Mathf.Cos(ang), sa = Mathf.Sin(ang);
            for (float t = -7; t <= 7; t += .5f)
            for (float w = -1.8f; w <= 1.8f; w += .5f)
            {
                float hw = 1.8f * (1 - Mathf.Abs(t) / 9);
                if (Mathf.Abs(w) > hw + .5f)
                    continue;
                int px = Mathf.RoundToInt(x + ca * t - sa * w), py = Mathf.RoundToInt(y + sa * t + ca * w);
                Color32 c = Mathf.Abs(w) > hw ? Out : Mathf.Abs(w) < .5f ? Hex("#c8c4bc") : AnchovyC;
                a.Blend(px, py, c);
            }
        }

        /// <summary>A peeled clove of garlic: a cream teardrop.</summary>
        public static void Clove(PixelCanvas a, float x, float y)
        {
            a.Ellipse(x, y + 1, 3.6f, 4.6f, Out);
            a.Ellipse(x, y + 1, 2.6f, 3.6f, GarlicC);
            a.FillRect(x - 1, y - 2, 1, 4, Hex("#ffffff"));
            a.FillRect(x, y - 4, 1, 2, Out);
        }

        /// <summary>A raw yolk: a glossy orange dome.</summary>
        public static void Yolk(PixelCanvas a, float x, float y, float r = 4.5f)
        {
            a.Ellipse(x, y, r + 1, r * .8f + 1, Out);
            a.Ellipse(x, y, r, r * .8f, Hex("#f08a10"));
            a.Ellipse(x - .5f, y - .6f, r * .75f, r * .55f, YolkC);
            a.FillRect(Mathf.Round(x - r * .4f), Mathf.Round(y - r * .45f), 2, 1, Hex("#fff4c0"));
        }

        /// <summary>
        /// The tall clear blending cup on the counter (bottom centre at cx, by): what has gone in shows through the glass —
        /// the brown pan juices, yolks, mustard, garlic, cheese, anchovy — until it is blitzed into one dressing that rises,
        /// pales and thickens as the oil goes in (and goes slick and split past it).
        /// </summary>
        public static void Beaker(PixelCanvas a, float cx, float by, float w, float h, CsState s, float blend, float swirl)
        {
            int x0 = Mathf.RoundToInt(cx - w / 2), x1 = Mathf.RoundToInt(cx + w / 2), top = Mathf.RoundToInt(by - h);
            float level = C01(s.Volume / 520f) * (h - 4);
            int surf = Mathf.RoundToInt(by - 2 - level);
            float b = C01(blend);
            Color32 raw = Mix(JuiceC, Hex("#e8c890"), C01((s.Vinegar + s.Lemon) / 3f) * .4f);
            Color32 emul = Mix(Mix(JuiceC, YolkC, .45f), DressC, C01(s.Oil / 180f));
            bool split = s.Oil > 220;
            Color32 liquid = Mix(raw, emul, b);
            // Back wall of the glass.
            a.FillRect(x0, top, x1 - x0, by - top, Hex("#c8dce4"), .18f);
            for (int y = surf; y < by - 1; y++)
            for (int x = x0 + 1; x < x1 - 1; x++)
            {
                float light = .84f - (x - cx) / w * .2f;
                if (b > 0 && Mathf.Abs(Mathf.Sin((x - cx) * .4f + y * .25f + swirl)) < .1f * b)
                    light += .1f;
                if (split && y < surf + 4)
                {
                    a.Blend(x, y, Shade(OilC, .95f, x, y), .9f);
                    continue;
                }

                a.Blend(x, y, Shade(liquid, light, x, y));
            }

            if (level > 0)
                a.FillRect(x0 + 1, surf, x1 - x0 - 2, 1, Shade(Mix(liquid, Hex("#ffffff"), .3f), 1, 0, 0));
            // Unblended: what was added sits as itself in and on the liquid.
            float keep = 1 - C01(b * 1.3f);
            if (keep > 0)
            {
                float sy = Mathf.Max(top + 6, surf);
                for (int i = 0; i < s.Yolk; i++)
                    Yolk(a, cx - 6 + i * 10, sy + 2, 4.5f * keep + .5f);
                if (s.Mustard > 0)
                    a.Ellipse(cx + 2, sy + 5, 4 * keep + .5f, 2, MustardC);
                for (int i = 0; i < s.Garlic; i++)
                    Clove(a, cx - 10 + i * 18, sy + 8);
                for (int i = 0; i < s.Anchovy; i++)
                    Anchovy(a, cx - 4 + i * 4, sy + 11 + i * 2, .3f + i * .4f);
                for (int i = 0; i < s.CheeseIn * 26 * keep; i++)
                    a.FillRect(Mathf.Round(cx - w / 2 + 3 + Hash(i, 5) * (w - 6)), Mathf.Round(sy - 1 + Hash(7, i) * 4), 2, 1, Hex("#f8ecc0"));
            }

            // The pepper flecks once ground in.
            for (int i = 0; i < s.DressPepper * 6; i++)
                a.Blend(Mathf.RoundToInt(cx - w / 2 + 3 + Hash(i, 15) * (w - 6)), Mathf.RoundToInt(surf + 1 + Hash(17, i) * Mathf.Max(1, level - 2)), Hex("#2e2622"));
            // Front glass: side walls, a highlight, measure marks, the rim.
            for (int y = top; y < by; y++)
            {
                a.Blend(x0, y, Out);
                a.Blend(x1 - 1, y, Out);
                a.Blend(x0 + 2, y, Hex("#ffffff"), .45f);
                a.Blend(x0 + 3, y, Hex("#ffffff"), .2f);
            }

            for (int i = 1; i < 5; i++)
                a.FillRect(x1 - 7, Mathf.Round(by - i * h / 5), 4, 1, Hex("#ffffff"), .6f);
            a.FillRect(x0, by - 1, x1 - x0, 2, Out);
            a.FillRect(x0, top - 1, x1 - x0, 2, Mix(Out, Hex("#c8dce4"), .4f));
        }

        /// <summary>A stick blender from above the cup: a white motor body with a button, a steel shaft down to the bell in the liquid.</summary>
        public static void StickBlender(PixelCanvas a, float x, float y, float bellY, bool running, float time)
        {
            float j = running ? Mathf.Round(Mathf.Sin(time * 60)) : 0;
            x += j;
            int bx = Mathf.RoundToInt(x);
            // Shaft.
            a.FillRect(bx - 2, y + 26, 5, bellY - y - 26, Out);
            a.FillRect(bx - 1, y + 26, 3, bellY - y - 26, KitchenArt.Steel[4]);
            a.FillRect(bx - 1, y + 26, 1, bellY - y - 26, KitchenArt.Steel[2]);
            // Bell.
            a.Ellipse(x, bellY + 2, 8, 5, Out);
            a.Ellipse(x, bellY + 2, 7, 4, KitchenArt.Steel[3]);
            a.Ellipse(x, bellY + 1, 5, 2.4f, KitchenArt.Steel[5]);
            // Motor body.
            a.FillRect(bx - 6, y - 1, 13, 29, Out);
            for (int yy = 0; yy < 27; yy++)
            for (int xx = 0; xx < 11; xx++)
                a.Blend(bx - 5 + xx, Mathf.RoundToInt(y) + yy, Shade(Hex("#eceae4"), .9f - xx * .03f + (xx == 2 ? .1f : 0), xx, yy));
            a.FillRect(bx - 5, y + 22, 11, 5, Hex("#5a5a62"));
            a.FillRect(bx - 2, y + 5, 5, 6, Out);
            a.FillRect(bx - 1, y + 6, 3, 4, running ? Hex("#e04030") : Hex("#a82a20"));
        }
    }

    // ====================================================================== games
    internal abstract class CsGame : PhaseGame
    {
        protected readonly CsState S;
        protected static readonly Vector2 PanC = new Vector2(132, 104), ClockAt = new Vector2(36, 82), KnobAt = new Vector2(30, 156);
        protected const float PanRx = 62, PanRy = 24;
        private static PixelSprite board, smallBoard;

        protected CsGame(KitchenContext k, CsState s) : base(k) => S = s;

        protected override void Commit() => S.Changed?.Invoke();

        protected static Color32 Shade(Color32 c, float l, int x, int y) => DongpoArt.Shade(c, l, x, y);

        protected static PixelSprite Board => board ??= KitchenArt.CuttingBoard(284, 82);
        protected static PixelSprite SmallBoard => smallBoard ??= KitchenArt.CuttingBoard(96, 44);

        protected static PixelSprite SaltJar => PulledPorkArt.Jar(Hex("#f4f4f0"), Hex("#c8c8c8"));
        protected static PixelSprite PepperJar => PulledPorkArt.Jar(Hex("#2e2622"), Hex("#2a2a2a"));

        protected static void Before(CsState s, int step)
        {
            if (step > 1 && s.Salt <= 0)
            {
                s.Salt = 2;
                s.Pepper = 3;
            }

            if (step > 2 && s.BackMin <= 0)
            {
                s.Placed = s.Flipped = 1;
                s.SkinMin = 7;
                s.BackMin = 3.5f;
            }

            if (step > 3 && s.Poured <= 0)
            {
                s.Out = s.Poured = 1;
                s.Water = 3;
                s.Scrape = 5;
            }

            if (step > 4 && s.Blend <= 0)
            {
                s.Yolk = s.Garlic = s.Vinegar = 2;
                s.Mustard = s.Lemon = s.CheeseIn = 1;
                s.Anchovy = 3;
                s.Blend = 4;
            }

            if (step > 5 && s.Oil <= 0)
                s.Oil = 180;
            if (step > 6 && s.Broken <= 0)
            {
                s.Grate = 5;
                s.TuileMin = 2.5f;
                s.Cooled = 1;
                s.Broken = 4;
            }

            if (step > 7 && s.Toss <= 0)
            {
                s.DressPepper = 3;
                s.Salad = 1;
                s.Dress = 3;
                s.Toss = 8;
            }
        }

        /// <summary>The finished salad on its plate.</summary>
        public static void Served(PixelCanvas a, CsState s, float cx, float cy)
        {
            EggplantArt.Plate(a, cx, cy, 72, 27);
            CsArt.Salad(a, cx, cy - 2, 44, 14, 24, Mathf.Clamp01(s.Toss / 8f) * Mathf.Clamp01(s.Dress / 3f), 4, 1.05f);
            // The chicken slices fanned across the top, skin up.
            int n = Mathf.RoundToInt(Mathf.Max(1, s.Slice) * Mathf.Clamp01(s.Chicken));
            for (int i = 0; i < n; i++)
                KbArt.Piece(a, cx - 22 + i * 44f / Mathf.Max(1, n - 1), cy - 9 + Mathf.Abs(i - (n - 1) / 2f) * 1.5f, s.Crisp, 0, CsArt.DressC, i, 2f);
            // Cherry tomatoes, halved, round the edge.
            for (int i = 0; i < s.Tomato; i++)
            {
                float ang = Mathf.PI * (.15f + i * 1.7f / Mathf.Max(1, s.Tomato)), r = 1;
                CsArt.Tomato(a, cx + Mathf.Cos(ang) * 40 * r, cy + 4 + Mathf.Sin(ang) * 9, 4.6f, i % 2 == 0, i);
            }

            BlArt.Cheese(a, cx, cy - 6, 34, 9, s.CheeseTop * 3, 0, 0, 5);
            // The tuile shards stuck up out of the leaves.
            for (int i = 0; i < s.Tuile; i++)
                CsArt.Shard(a, cx - 18 + i * 13, cy - 20 + (i % 2) * 3, 9, 5, -1.2f + i * .7f, s.TuileBrown, i);
        }
    }

    // ====================================================================== 1. 밑간
    internal sealed class CsSeasonGame : CsGame
    {
        private static readonly Vector2 ThighAt = new Vector2(124, 118), SaltAt = new Vector2(244, 120), PepperAt = new Vector2(276, 120);

        public CsSeasonGame(KitchenContext k, CsState s) : base(k, s)
        {
            S.Reset();
            Add(new Phase
            {
                Key = "salt", Label = "소금 (꼬집)", Max = 5, Lo = 1, Hi = 2, Zone = "1~2꼬집", Sound = Sfx.Salt, Act = .4f,
                Set = v => S.Salt = v, Text = v => $"{v:0}꼬집",
                Note = v => v < 1 ? "소금을 안 쳐 닭이 싱거워요" : "소금이 많아 드레싱과 겹쳐 짜요"
            });
            Add(new Phase
            {
                Key = "pepper", Label = "후추 (번)", Max = 8, Lo = 2, Hi = 4, Zone = "2~4번", Sound = Sfx.Salt, Act = .35f,
                Set = v => S.Pepper = v, Text = v => $"{v:0}번",
                Note = v => v < 2 ? "후추가 모자라 밋밋해요" : "후추가 많아 매워요"
            });
        }

        protected override string Hint => "소금 1~2 → 후추 2~4";
        protected override string GoodNote() => $"닭다리살에 소금 {S.Salt:0}꼬집, 후추 {S.Pepper:0}번으로 밑간했어요";

        public override void Skip()
        {
            S.Salt = 2;
            S.Pepper = 3;
        }

        public override void Art(PixelCanvas a)
        {
            a.Blit(Board, 18, 78);
            KbArt.Thigh(a, ThighAt.x, ThighAt.y, 50, 24, false, 0, 0, 3);
            // Salt and pepper on the flesh.
            for (int i = 0; i < S.Salt * 22; i++)
                a.FillRect(Mathf.Round(ThighAt.x - 36 + Hash(i, 3) * 72), Mathf.Round(ThighAt.y - 15 + Hash(5, i) * 30), 1, 1, Hex("#ffffff"), .9f);
            for (int i = 0; i < S.Pepper * 14; i++)
                a.FillRect(Mathf.Round(ThighAt.x - 36 + Hash(i, 13) * 72), Mathf.Round(ThighAt.y - 15 + Hash(15, i) * 30), 1, 1, Hex("#2e2622"));
            if (!(Is("salt") && Acting))
                a.Blit(SaltJar, SaltAt.x - 7, SaltAt.y - 10);
            if (!(Is("pepper") && Acting))
                a.Blit(PepperJar, PepperAt.x - 7, PepperAt.y - 10);
        }

        public override void ArtTop(PixelCanvas a)
        {
            if (Is("salt") && Acting)
            {
                a.BlitRotated(SaltJar, ThighAt.x + 4, ThighAt.y - 44 + Mathf.Sin(T * Mathf.PI * 2) * 3, 2.6f, -7, -10);
                Dusting(a, ThighAt.x, ThighAt.y - 16, 16, 14);
            }

            if (Is("pepper") && Acting)
                a.BlitRotated(PepperJar, ThighAt.x + 4, ThighAt.y - 44 + Mathf.Sin(T * Mathf.PI * 2) * 3, 2.6f, -7, -10);
            if (Done || Acting)
                return;
            if (Is("salt") && S.Salt < 1)
                Arrow(a, SaltAt.x, SaltAt.y - 16);
            else if (Is("pepper") && S.Pepper < 2)
                Arrow(a, PepperAt.x, PepperAt.y - 16);
        }
    }

    // ====================================================================== 2. 껍질부터 굽기
    internal sealed class CsSkinGame : CsGame
    {
        private static readonly Vector2 PlateAt = new Vector2(268, 148);

        public CsSkinGame(KitchenContext k, CsState s) : base(k, s)
        {
            Before(S, 2);
            S.Placed = S.SkinMin = S.Flipped = S.BackMin = 0;
            Add(new Phase
            {
                Key = "place", Label = "껍질이 아래로 올리기", Max = 2, Lo = 1, Hi = 1, Zone = "1번", Sound = Sfx.Sizzle, Act = .6f,
                Set = v => S.Placed = v, Text = v => v >= 1 ? "올렸어요" : "아직", Note = v => "닭을 팬에 올리지 않았어요"
            });
            Add(new Phase
            {
                Key = "skin", Label = "껍질 굽기", Kind = PhaseKind.Timed, Max = 12, Lo = 6, Hi = 8, Rate = .9f, Zone = "6~8분", Sound = Sfx.Tick,
                Weight = 2, Shout = "바삭해요!", Set = v => S.SkinMin = v,
                Text = v => RmState.Mmss(v) + " · " + (v < 3 ? "껍질이 아직 하얘요" : v < 6 ? "기름이 빠지며 노릇해져요" : v <= 8 ? "껍질이 바삭바삭해요" : "껍질이 타요"),
                Note = v => v < 6 ? "덜 구워 껍질이 물컹해요" : "너무 구워 껍질이 탔어요"
            });
            Add(new Phase
            {
                Key = "flip", Label = "뒤집기", Max = 2, Lo = 1, Hi = 1, Zone = "1번", Sound = Sfx.Flip, Act = .6f,
                Set = v => S.Flipped = v, Text = v => v >= 1 ? "뒤집었어요" : "아직", Note = v => "뒤집지 않아 살이 덜 익었어요"
            });
            Add(new Phase
            {
                Key = "back", Label = "살 쪽 익히기", Kind = PhaseKind.Timed, Max = 7, Lo = 3, Hi = 4, Rate = .5f, Zone = "3~4분", Sound = Sfx.Tick,
                Weight = 2, Shout = "다 익었어요!", Set = v => S.BackMin = v,
                Text = v => RmState.Mmss(v) + " · " + (v < 2 ? "속이 분홍빛이에요" : v < 3 ? "거의 익었어요" : v <= 4 ? "속까지 촉촉하게 익었어요" : "살이 퍽퍽해져요"),
                Note = v => v < 3 ? "속이 덜 익었어요" : "너무 익혀 살이 퍽퍽해요"
            });
        }

        protected override string Hint => "올리기 1 → 6~8분에 누르기 → 뒤집기 1 → 3~4분에 누르기";
        protected override string GoodNote() => $"껍질을 {RmState.Mmss(S.SkinMin)} 바삭하게 굽고 살 쪽을 {RmState.Mmss(S.BackMin)} 익혔어요";

        public override void Skip()
        {
            S.Placed = S.Flipped = 1;
            S.SkinMin = 7;
            S.BackMin = 3.5f;
        }

        public override void Art(PixelCanvas a)
        {
            PuddingArt.Burner(a, PanC.x, PanC.y + 12, PanRx - 14, PanRy - 6, true, K.Time);
            EggplantArt.Pan(a, PanC.x, PanC.y, PanRx, PanRy);
            // The fat rendering out of the skin, pooling gold round the thigh.
            float fat = Mathf.Clamp01(S.SkinMin / 7f);
            if (fat > 0)
                a.Ellipse(PanC.x, PanC.y + 2, 30 + fat * 18, 10 + fat * 6, Rgba(226, 178, 80, .3f + fat * .35f));
            KimchiJeonArt.Knob(a, KnobAt.x, KnobAt.y, 2);
            bool flying = (Is("place") || Is("flip")) && Acting;
            if (S.Placed > 0 && !flying)
            {
                bool up = S.Flipped > 0;
                // Skin down: the flesh side whitens from the edges; skin up: gold crackling skin.
                KbArt.Thigh(a, PanC.x, PanC.y, 40, 17, up, S.Crisp, up ? S.Cook : Mathf.Clamp01(S.SkinMin / 9f) * .7f, 3);
                EggplantArt.Fizz(a, PanC.x, PanC.y + 2, 46, 15, .5f + fat * .4f, K.Time, 4);
            }

            if (Reached("skin"))
                TacoGame.Clock(a, ClockAt.x, ClockAt.y, S.SkinMin + S.BackMin);
            if (S.Placed <= 0 && !flying)
            {
                EggplantArt.Plate(a, PlateAt.x, PlateAt.y, 34, 13);
                KbArt.Thigh(a, PlateAt.x, PlateAt.y - 2, 26, 11, true, 0, 0, 3);
            }
        }

        public override void ArtTop(PixelCanvas a)
        {
            if (Is("place") && Acting)
            {
                float t = T, x = Mathf.Lerp(PlateAt.x, PanC.x, t), y = Mathf.Lerp(PlateAt.y - 2, PanC.y, t) - Mathf.Sin(t * Mathf.PI) * 30;
                // Turned over in the air so the skin lands down.
                KbArt.Thigh(a, x, y, Mathf.Lerp(26, 40, t), Mathf.Max(2, Mathf.Lerp(11, 17, t) * Mathf.Abs(Mathf.Cos(t * Mathf.PI))), t < .5f, 0, 0, 3);
                BlArt.Tongs(a, x + 30, y - 34, x + 8, y - 4, .3f);
            }

            if (Is("flip") && Acting)
            {
                float t = T, lift = Mathf.Sin(t * Mathf.PI) * 30;
                KbArt.Thigh(a, PanC.x, PanC.y - lift, 40, Mathf.Max(2, 17 * Mathf.Abs(Mathf.Cos(t * Mathf.PI))), t > .5f, S.Crisp, .6f, 3);
                BlArt.Tongs(a, PanC.x + 44, PanC.y - lift - 38, PanC.x + 14, PanC.y - lift - 4, .3f);
            }

            if ((Is("skin") || Is("back")) && !Done && !Acting)
                BlArt.Tongs(a, PanC.x + 74, PanC.y - 52, PanC.x + 56, PanC.y - 30, 2);
            if (Done || Acting)
                return;
            if (Is("place") && S.Placed < 1)
                Arrow(a, PlateAt.x, PlateAt.y - 20);
            else if (Is("flip") && S.Flipped < 1)
                Arrow(a, PanC.x, PanC.y - 26);
        }
    }

    // ====================================================================== 3. 디글레이징
    internal sealed class CsDeglazeGame : CsGame
    {
        private static readonly Vector2 PlateAt = new Vector2(276, 96), CupAt = new Vector2(284, 170), BowlAt = new Vector2(236, 158);

        public CsDeglazeGame(KitchenContext k, CsState s) : base(k, s)
        {
            Before(S, 3);
            S.Out = S.Water = S.Scrape = S.Poured = 0;
            Add(new Phase
            {
                Key = "out", Label = "닭 꺼내 두기", Max = 2, Lo = 1, Hi = 1, Zone = "1번", Sound = Sfx.Plop, Act = .6f,
                Set = v => S.Out = v, Text = v => v >= 1 ? "꺼냈어요" : "아직", Note = v => "닭을 빼지 않아 껍질이 눅눅해져요"
            });
            Add(new Phase
            {
                Key = "water", Label = "물 (큰술)", Max = 7, Lo = 3, Hi = 3, Zone = "3큰술", Sound = Sfx.Sizzle, Act = .45f,
                Set = v => S.Water = v, Text = v => $"{v:0}큰술",
                Note = v => v < 3 ? "물이 모자라 눌은 것이 안 녹아요" : "물이 많아 드레싱이 묽어져요"
            });
            Add(new Phase
            {
                Key = "scrape", Label = "눌어붙은 것 긁기", Max = 10, Lo = 4, Hi = 6, Zone = "4~6번", Sound = Sfx.Stir, Act = .35f,
                Set = v => S.Scrape = v, Text = v => $"{v:0}번 · " + (v < 4 ? "바닥에 아직 붙어 있어요" : v <= 6 ? "다 녹아 국물이 진해요" : "국물이 다 졸았어요"),
                Note = v => v < 4 ? "덜 긁어 감칠맛이 팬에 남았어요" : "너무 긁다 국물이 졸아 버렸어요"
            });
            Add(new Phase
            {
                Key = "pour", Label = "드레싱 컵에 붓기", Kind = PhaseKind.Anim, Dur = 1.3f, Graded = false,
                Set = v => S.Poured = v, Text = v => v < 1 ? "붓는 중" : "부었어요"
            });
        }

        protected override string Hint => "닭 꺼내기 1 → 물 3 → 긁기 4~6 → 컵에 붓기";
        protected override string GoodNote() => $"물 {S.Water:0}큰술로 팬 바닥을 {S.Scrape:0}번 긁어 녹였어요";

        public override void Skip()
        {
            S.Out = S.Poured = 1;
            S.Water = 3;
            S.Scrape = 5;
        }

        protected override void OnPhase(Phase p)
        {
            if (p.Key == "pour")
                K.Play(Sfx.Pour);
        }

        public override void Art(PixelCanvas a)
        {
            bool pouring = Reached("pour"), lifted = Is("pour") && !Done;
            PuddingArt.Burner(a, PanC.x, PanC.y + 12, PanRx - 14, PanRy - 6, !pouring, K.Time);
            // The pan is lifted off to pour, then set back empty but for a sheen of fat.
            if (!lifted)
                EggplantArt.Pan(a, PanC.x, PanC.y, PanRx, PanRy);
            KimchiJeonArt.Knob(a, KnobAt.x, KnobAt.y, pouring ? 0 : 2);
            if (!pouring)
                PanInside(a, PanC.x, PanC.y);
            else if (!lifted)
                a.Ellipse(PanC.x, PanC.y + 2, 40, 13, Rgba(200, 150, 80, .3f));
            if (S.Out <= 0 && !(Is("out") && Acting))
                KbArt.Thigh(a, PanC.x, PanC.y, 40, 17, true, S.Crisp, S.Cook, 3);
            EggplantArt.Plate(a, PlateAt.x, PlateAt.y, 34, 13);
            if (S.Out > 0)
                KbArt.Thigh(a, PlateAt.x, PlateAt.y - 2, 26, 11, true, S.Crisp, S.Cook, 3);
            // The tall dressing cup waiting, then filling.
            CsArt.Beaker(a, CupAt.x, CupAt.y, 34, 52, S, 0, 0);
            if (!(Is("water") && Acting))
                a.Blit(EggplantArt.Cup(1 - S.Water / 4f, false), BowlAt.x - 11, BowlAt.y - 13);
        }

        /// <summary>The pan floor: golden fat, brown fond stuck to it, then the water lifting it into a brown juice.</summary>
        private void PanInside(PixelCanvas a, float cx, float cy)
        {
            float fond = 1 - Mathf.Clamp01(S.Scrape / 5f);
            a.Ellipse(cx, cy + 2, 46, 15, Rgba(226, 178, 80, .55f));
            for (int i = 0; i < 46 * fond; i++)
            {
                float ang = Hash(i, 3) * 6.28f, d = Mathf.Sqrt(Hash(5, i)) * .85f;
                a.Ellipse(cx + Mathf.Cos(ang) * d * 44, cy + 2 + Mathf.Sin(ang) * d * 14, 2 + Hash(i, 7) * 2, 1.2f, CsArt.FondC);
            }

            if (S.Water > 0)
            {
                float f = Mathf.Clamp01(S.Water / 3f) * (1 - Mathf.Clamp01((S.Scrape - 6) / 4f) * .6f);
                Color32 juice = Mix(Hex("#d8b070"), CsArt.JuiceC, Mathf.Clamp01(S.Scrape / 5f));
                a.Ellipse(cx, cy + 2, 22 + 22 * f, 7 + 7 * f, Mix(juice, Hex("#ffffff"), .1f));
                a.Ellipse(cx, cy + 2, 20 + 22 * f, 6 + 7 * f, juice);
                EggplantArt.Fizz(a, cx, cy + 2, 36, 11, .7f, K.Time, 6);
                if (S.Scrape < 4)
                    JokbalTacoArt.Steam(a, cx - 20, cy - 22, 50, .8f, K.Time);
            }
        }

        public override void ArtTop(PixelCanvas a)
        {
            if (Is("out") && Acting)
            {
                float t = T, x = Mathf.Lerp(PanC.x, PlateAt.x, t), y = Mathf.Lerp(PanC.y, PlateAt.y - 2, t) - Mathf.Sin(t * Mathf.PI) * 28;
                KbArt.Thigh(a, x, y, Mathf.Lerp(40, 26, t), Mathf.Lerp(17, 11, t), true, S.Crisp, S.Cook, 3);
                BlArt.Tongs(a, x + 30, y - 34, x + 8, y - 4, .3f);
            }

            if (Is("water") && Acting)
            {
                float t = T, x = Mathf.Lerp(BowlAt.x, PanC.x + 10, t), y = Mathf.Lerp(BowlAt.y - 14, PanC.y - 18, t) - Mathf.Sin(t * Mathf.PI) * 16;
                DongpoArt.Spoon(a, x, y, Hex("#d4e8f0"), t > .6f ? (t - .6f) * 2.5f : 0);
            }

            if (Is("scrape") && !Done)
            {
                float ang = Acting ? T * Mathf.PI * 2 : K.Time;
                GangDoenjangArt.WoodSpoon(a, PanC.x + Mathf.Cos(ang) * 26, PanC.y - 2 + Mathf.Sin(ang) * 7, .3f);
            }

            if (Is("pour"))
            {
                // The pan lifted and tipped, the juice running into the cup.
                float t = Mathf.Clamp01(T), r = -.6f * Mathf.Sin(Mathf.Min(1, t * 1.6f) * Mathf.PI * .5f);
                float px = Mathf.Lerp(PanC.x, CupAt.x - 54, Mathf.Min(1, t * 2)), py = Mathf.Lerp(PanC.y, CupAt.y - 82, Mathf.Min(1, t * 2));
                EggplantArt.Pan(a, px, py + r * 8, PanRx * .8f, PanRy * .8f);
                a.Ellipse(px, py + r * 8 + 2, 24, 7, CsArt.JuiceC);
                if (t > .4f && t < .95f)
                    for (float y = py; y < CupAt.y - 20; y++)
                        a.FillRect(Mathf.Round(Mathf.Lerp(px + 36, CupAt.x - 4, (y - py) / (CupAt.y - 20 - py)) + Mathf.Sin(y * .5f + K.Time * 20) * .4f), y, 2, 1, CsArt.JuiceC);
            }

            if (Done || Acting)
                return;
            if (Is("out") && S.Out < 1)
                Arrow(a, PanC.x, PanC.y - 26);
            else if (Is("water") && S.Water < 3)
                Arrow(a, BowlAt.x, BowlAt.y - 20);
        }
    }

    // ====================================================================== 4. 드레싱 재료 · 갈기
    internal sealed class CsDressingGame : CsGame
    {
        private static readonly Vector2 CupAt = new Vector2(104, 164);
        private static readonly Vector2 YolkAt = new Vector2(186, 112), MustardAt = new Vector2(230, 112), LemonAt = new Vector2(274, 110),
            GarlicAt = new Vector2(186, 154), VinegarAt = new Vector2(220, 150), CheeseAt = new Vector2(254, 156), AnchovyAt = new Vector2(292, 156);
        private const float CupW = 50, CupH = 84;
        private float swirl;

        public CsDressingGame(KitchenContext k, CsState s) : base(k, s)
        {
            Before(S, 4);
            S.Yolk = S.Mustard = S.Lemon = S.Garlic = S.Vinegar = S.CheeseIn = S.Anchovy = S.Blend = 0;
            One("yolk", "노른자", 2, v => S.Yolk = v, "2개", "노른자가 모자라 유화가 안 돼요", "노른자가 많아 비려요");
            One("mustard", "디종 머스터드 (큰술)", 1, v => S.Mustard = v, "1큰술", "머스터드를 빼 드레싱이 잘 안 엉겨요", "머스터드가 많아 시큼해요");
            One("lemon", "레몬 반 개 짜기", 1, v => S.Lemon = v, "1번", "레몬즙을 안 넣어 텁텁해요", "레몬을 더 짜 너무 셔요");
            One("garlic", "마늘 (알)", 2, v => S.Garlic = v, "2알", "마늘이 모자라 밋밋해요", "마늘이 많아 아려요");
            One("vinegar", "쌀식초 30g (큰술)", 2, v => S.Vinegar = v, "2큰술", "식초가 모자라 느끼해요", "식초가 많아 시어요");
            One("cheese", "간 치즈 (줌)", 1, v => S.CheeseIn = v, "한 줌", "치즈를 빼 고소함이 없어요", "치즈가 많아 뻑뻑해요");
            One("anchovy", "앤초비 15g (장)", 3, v => S.Anchovy = v, "3장", "앤초비가 모자라 감칠맛이 없어요", "앤초비가 많아 비리고 짜요");
            Add(new Phase
            {
                Key = "blend", Label = "갈기", Max = 8, Lo = 3, Hi = 5, Zone = "3~5번", Sound = Sfx.Grate, Act = .45f,
                Set = v => S.Blend = v, Text = v => $"{v:0}번 · " + (v < 3 ? "덩어리가 보여요" : v <= 5 ? "곱게 갈렸어요" : "너무 갈아 미지근해요"),
                Note = v => v < 3 ? "덜 갈아 마늘과 앤초비가 씹혀요" : "너무 오래 갈아 노른자가 데워졌어요"
            });
        }

        private void One(string key, string label, int n, Action<float> set, string zone, string under, string over) =>
            Add(new Phase
            {
                Key = key, Label = label, Max = n + 2, Lo = n, Hi = n, Zone = zone, Sound = Sfx.Plop, Act = .45f,
                Set = set, Text = v => $"{v:0} / {n}", Note = v => v < n ? under : over
            });

        protected override string Hint => "살균 난황 2 · 머스터드 1 · 레몬 1 · 마늘 2 · 식초 2 · 치즈 1 · 앤초비 3 → 갈기 3~5";
        protected override string GoodNote() => $"재료를 다 넣고 {S.Blend:0}번 곱게 갈았어요";

        public override void Skip()
        {
            S.Yolk = S.Garlic = S.Vinegar = 2;
            S.Mustard = S.Lemon = S.CheeseIn = 1;
            S.Anchovy = 3;
            S.Blend = 4;
        }

        protected override void Tick(float dt)
        {
            if (Is("blend") && Acting)
                swirl += dt * 14;
        }

        private float Left(string key, float used, float n) => n - used - (Is(key) && Acting ? 1 : 0);

        public override void Art(PixelCanvas a)
        {
            float blend = S.Blend / 3f + (Is("blend") && Acting ? T / 3f : 0);
            CsArt.Beaker(a, CupAt.x, CupAt.y, CupW, CupH, S, blend, swirl);
            // The ingredients set out on the counter.
            EggplantArt.Plate(a, YolkAt.x, YolkAt.y + 2, 18, 7);
            for (int i = 0; i < Left("yolk", S.Yolk, 2); i++)
                CsArt.Yolk(a, YolkAt.x - 5 + i * 10, YolkAt.y);
            a.Blit(PulledPorkArt.Jar(CsArt.MustardC, Hex("#c8c8c8")), MustardAt.x - 7, MustardAt.y - 10);
            if (Left("lemon", S.Lemon, 1) > 0)
                YzArt.LemonHalf(a, LemonAt.x, LemonAt.y, 0);
            for (int i = 0; i < Left("garlic", S.Garlic, 2); i++)
                CsArt.Clove(a, GarlicAt.x - 4 + i * 8, GarlicAt.y);
            if (!(Is("vinegar") && Acting))
                a.Blit(YukjeonArt.Bottle(0), VinegarAt.x - 6, VinegarAt.y - 20);
            EggplantArt.Plate(a, CheeseAt.x, CheeseAt.y + 2, 15, 6);
            if (Left("cheese", S.CheeseIn, 1) > 0)
                BlArt.Cheese(a, CheeseAt.x, CheeseAt.y - 1, 9, 3, 6, 0, 0, 2);
            EggplantArt.Plate(a, AnchovyAt.x, AnchovyAt.y + 2, 16, 6);
            for (int i = 0; i < Left("anchovy", S.Anchovy, 3); i++)
                CsArt.Anchovy(a, AnchovyAt.x - 4 + i * 4, AnchovyAt.y - 1 + i, .4f);
        }

        public override void ArtTop(PixelCanvas a)
        {
            Vector2 into = new Vector2(CupAt.x, CupAt.y - CupH - 6);
            if (Acting)
            {
                float t = T;
                Vector2 P(Vector2 from) => new Vector2(Mathf.Lerp(from.x, into.x, t), Mathf.Lerp(from.y, into.y, t) - Mathf.Sin(t * Mathf.PI) * 24);
                if (Is("yolk"))
                {
                    Vector2 p = P(YolkAt);
                    CsArt.Yolk(a, p.x, p.y);
                }
                else if (Is("mustard"))
                {
                    Vector2 p = P(MustardAt);
                    DongpoArt.Spoon(a, p.x, p.y, CsArt.MustardC, t > .7f ? (t - .7f) * 3 : 0);
                }
                else if (Is("lemon"))
                {
                    // Squeezed over the cup, juice dripping in.
                    YzArt.LemonHalf(a, into.x, into.y - 6, Mathf.Sin(t * Mathf.PI));
                    a.Blit(HandDown, Mathf.Round(into.x - 8), Mathf.Round(into.y - 28 + Mathf.Sin(t * Mathf.PI) * 3));
                    for (int i = 0; i < 4; i++)
                        a.FillRect(Mathf.Round(into.x - 3 + i * 2), Mathf.Round(into.y + 2 + Mathf.Repeat(t * 40 + i * 7, 26)), 1, 2, Hex("#f4ec90"));
                }
                else if (Is("garlic"))
                {
                    Vector2 p = P(GarlicAt);
                    CsArt.Clove(a, p.x, p.y);
                }
                else if (Is("vinegar"))
                {
                    float r = -2f * Mathf.Sin(Mathf.Min(1, t * 1.4f) * Mathf.PI * .5f);
                    a.BlitRotated(YukjeonArt.Bottle(0), into.x + 18, into.y - 14, r, -6, -17);
                    if (t > .35f)
                        for (float y = into.y - 6; y < into.y + 16; y++)
                            a.FillRect(Mathf.Round(into.x + 2), y, 1, 1, Hex("#f0ecd0"));
                }
                else if (Is("cheese"))
                {
                    Vector2 p = P(CheeseAt);
                    BlArt.Cheese(a, p.x, p.y, 6, 2, 4, 0, 0, 2);
                }
                else if (Is("anchovy"))
                {
                    Vector2 p = P(AnchovyAt);
                    CsArt.Anchovy(a, p.x, p.y, .4f + t * 2);
                }
            }

            // The stick blender standing in the cup once everything is in.
            if (Is("blend") || (Done && S.Blend > 0))
                CsArt.StickBlender(a, CupAt.x + 4, CupAt.y - CupH - 34, CupAt.y - 12, Is("blend") && Acting, K.Time);
            if (Done || Acting)
                return;
            Vector2? at = Is("yolk") ? YolkAt : Is("mustard") ? MustardAt : Is("lemon") ? LemonAt : Is("garlic") ? GarlicAt :
                Is("vinegar") ? VinegarAt - new Vector2(0, 12) : Is("cheese") ? CheeseAt : Is("anchovy") ? AnchovyAt : (Vector2?)null;
            if (at.HasValue)
                Arrow(a, at.Value.x, at.Value.y - 14);
        }
    }

    // ====================================================================== 5. 올리브오일
    internal sealed class CsOilGame : CsGame
    {
        private static readonly Vector2 CupAt = new Vector2(132, 166), BottleAt = new Vector2(262, 150);
        private const float CupW = 50, CupH = 84;
        private float pour, swirl;

        public CsOilGame(KitchenContext k, CsState s) : base(k, s)
        {
            Before(S, 5);
            S.Oil = 0;
            Add(new Phase
            {
                Key = "oil", Label = "올리브오일 (g)", Kind = PhaseKind.Hold, Max = 260, Lo = 170, Hi = 190, Rate = 40, Zone = "170~190g",
                Sound = Sfx.Pour, Shout = "떼기!", Set = v => S.Oil = v, Text = v => $"{v:0}g · " + CsState.OilOf(v),
                Note = v => v < 170 ? "오일이 모자라 드레싱이 묽어요" : "오일을 너무 넣어 드레싱이 분리됐어요"
            });
        }

        protected override string Hint => "누르고 붓기 → 170~190g에서 떼기";
        protected override string GoodNote() => $"오일 {S.Oil:0}g을 조금씩 넣어 크리미하게 갈았어요";
        public override void Skip() => S.Oil = 180;

        protected override void Tick(float dt)
        {
            pour = Holding ? Mathf.Min(1, pour + dt * 5) : Mathf.Max(0, pour - dt * 4);
            if (Holding)
                swirl += dt * 14;
        }

        public override void Art(PixelCanvas a)
        {
            CsArt.Beaker(a, CupAt.x, CupAt.y, CupW, CupH, S, 1, swirl);
            if (pour <= .05f)
                a.BlitRotated(KitchenArt.Bottle, BottleAt.x, BottleAt.y, 0, -9, -22);
        }

        public override void ArtTop(PixelCanvas a)
        {
            CsArt.StickBlender(a, CupAt.x - 6, CupAt.y - CupH - 34, CupAt.y - 12, Holding || pour > 0, K.Time);
            if (pour > .05f)
            {
                // The bottle tipped over the cup, a thin stream of oil running in beside the blender.
                float r = -1.9f * pour;
                Vector2 spout = new Vector2(CupAt.x + 12, CupAt.y - CupH - 20);
                a.BlitRotated(KitchenArt.Bottle, Mathf.Round(spout.x - Mathf.Sin(r) * 20 + 4), Mathf.Round(spout.y + Mathf.Cos(r) * 20 - 20), r, -9, -22);
                if (pour > .6f)
                    for (float y = spout.y + 2; y < CupAt.y - 10 - Mathf.Clamp01(S.Volume / 520f) * (CupH - 4); y++)
                        a.FillRect(Mathf.Round(spout.x + Mathf.Sin(y * .5f + K.Time * 20) * .3f), y, 1, 1, CsArt.OilC);
            }

            if (Done || Holding || S.Oil > 0)
                return;
            Arrow(a, BottleAt.x, BottleAt.y - 30);
        }
    }

    // ====================================================================== 6. 치즈 튀일
    internal sealed class CsTuileGame : CsGame
    {
        private static readonly Vector2 Pan = new Vector2(124, 108), WedgeAt = new Vector2(284, 90), CoolAt = new Vector2(262, 152);
        private const float Rx = 52, Ry = 20;

        public CsTuileGame(KitchenContext k, CsState s) : base(k, s)
        {
            Before(S, 6);
            S.Grate = S.TuileMin = S.Cooled = S.Broken = 0;
            Add(new Phase
            {
                Key = "grate", Label = "치즈 갈아 올리기", Max = 9, Lo = 4, Hi = 6, Zone = "4~6번", Sound = Sfx.Grate, Act = .35f,
                Set = v => S.Grate = v, Text = v => $"{v:0}번 · " + (v < 4 ? "구멍이 숭숭 나요" : v <= 6 ? "얇고 고르게 덮였어요" : "두꺼워 쫀득해져요"),
                Note = v => v < 4 ? "치즈가 얇아 튀일이 바스러져요" : "치즈를 두껍게 올려 바삭하지 않아요"
            });
            Add(new Phase
            {
                Key = "bake", Label = "노릇하게 굽기", Kind = PhaseKind.Timed, Max = 5, Lo = 2, Hi = 3, Rate = .35f, Zone = "2~3분", Sound = Sfx.Tick,
                Weight = 2, Shout = "노릇해요!", Set = v => S.TuileMin = v,
                Text = v => RmState.Mmss(v) + " · " + (v < .8f ? "치즈가 녹아요" : v < 2 ? "보글보글 엉겨요" : v <= 3 ? "레이스처럼 노릇해요" : "갈색으로 써져요"),
                Note = v => v < 2 ? "덜 구워 튀일이 눅눅해요" : "너무 구워 튀일이 쓰게 탔어요"
            });
            Add(new Phase
            {
                Key = "cool", Label = "꺼내 식히기", Kind = PhaseKind.Anim, Dur = 1.2f, Graded = false,
                Set = v => S.Cooled = v, Text = v => v < 1 ? "꺼내는 중" : "식혔어요"
            });
            Add(new Phase
            {
                Key = "break", Label = "부수기", Max = 8, Lo = 3, Hi = 5, Zone = "3~5번", Sound = Sfx.Tap, Act = .35f,
                Set = v => S.Broken = v, Text = v => $"{v:0}번 · " + (v < 3 ? "조각이 커요" : v <= 5 ? "꽂기 좋은 크기예요" : "가루가 됐어요"),
                Note = v => v < 3 ? "조각이 커서 올리기 어려워요" : "너무 부숴 가루가 됐어요"
            });
        }

        protected override string Hint => "치즈 갈기 4~6 → 2~3분에 누르기 → 꺼내기 → 부수기 3~5";
        protected override string GoodNote() => $"치즈를 {RmState.Mmss(S.TuileMin)} 노릇하게 구워 {S.Broken:0}번 부쉈어요";

        public override void Skip()
        {
            S.Grate = 5;
            S.TuileMin = 2.5f;
            S.Cooled = 1;
            S.Broken = 4;
        }

        private float DiscR => 14 + Mathf.Min(S.Grate, 6) * 3.2f;

        public override void Art(PixelCanvas a)
        {
            bool cooling = Reached("cool");
            PuddingArt.Burner(a, Pan.x, Pan.y + 10, Rx - 12, Ry - 5, !cooling, K.Time);
            EggplantArt.Pan(a, Pan.x, Pan.y, Rx, Ry);
            KimchiJeonArt.Knob(a, KnobAt.x, KnobAt.y, cooling ? 0 : 2);
            a.Blit(SmallBoard, CoolAt.x - 48, CoolAt.y - 22);
            float r = DiscR;
            if (!cooling)
            {
                if (S.TuileMin < .8f)
                    BlArt.Cheese(a, Pan.x, Pan.y + 1, r, r * .36f, (S.Grate + (Is("grate") && Acting ? T : 0)) * 3, S.TuileMin / .8f * .9f, 0, 3);
                else
                    CsArt.Tuile(a, Pan.x, Pan.y + 1, r, r * .36f, S.TuileBrown, 1, 3);
                if (S.TuileMin > 0)
                    EggplantArt.Fizz(a, Pan.x, Pan.y + 1, r * .8f, r * .3f, .5f, K.Time, 2);
            }

            if (Reached("bake"))
                TacoGame.Clock(a, ClockAt.x, ClockAt.y, S.TuileMin);
            if (S.Cooled > 0 && !Is("cool"))
                CsArt.Tuile(a, CoolAt.x, CoolAt.y, 30, 12, S.TuileBrown, Mathf.RoundToInt(S.Broken) + 1, 3);
            BlArt.Wedge(a, WedgeAt.x, WedgeAt.y, 1 - S.Grate * .08f);
            if (!Is("grate"))
                BlArt.Rasp(a, 236, 122, .15f);
        }

        public override void ArtTop(PixelCanvas a)
        {
            if (Is("grate") && !Done)
            {
                float sw = Acting ? Mathf.Sin(T * Mathf.PI * 2) * 10 : 0;
                BlArt.Rasp(a, Pan.x - 30 + sw, Pan.y - 30, .5f);
                if (Acting)
                    for (int i = 0; i < 8; i++)
                        a.FillRect(Mathf.Round(Pan.x - 14 + sw + Hash(i, 3) * 20), Mathf.Round(Pan.y - 22 + Mathf.Repeat(T * 30 + i * 4, 20)), 2, 1, Hex("#f8ecc0"));
            }

            if (Is("cool"))
            {
                float t = Mathf.Clamp01(T), x = Mathf.Lerp(Pan.x, CoolAt.x, t), y = Mathf.Lerp(Pan.y + 1, CoolAt.y, t) - Mathf.Sin(t * Mathf.PI) * 26;
                float r = Mathf.Lerp(DiscR, 30, t);
                CsArt.Tuile(a, x, y, r, r * .38f, S.TuileBrown, 1, 3);
                a.Blit(KitchenArt.Turner, Mathf.Round(x - 6), Mathf.Round(y - 24));
            }

            if (Is("break") && !Done)
                a.Blit(HandDown, Mathf.Round(CoolAt.x - 10), Mathf.Round(CoolAt.y - 30 + (Acting ? Mathf.Sin(T * Mathf.PI) * 6 : 0)));
            if (Done || Acting)
                return;
            if (Is("grate") && S.Grate < 4)
                Arrow(a, Pan.x, Pan.y - 30);
        }
    }

    // ====================================================================== 7. 후추 · 드레싱 · 버무리기
    internal sealed class CsTossGame : CsGame
    {
        private static readonly Vector2 BowlAt = new Vector2(132, 124), CupAt = new Vector2(276, 168), PepperAt = new Vector2(238, 160);

        public CsTossGame(KitchenContext k, CsState s) : base(k, s)
        {
            Before(S, 7);
            S.DressPepper = S.Dress = S.Toss = 0;
            S.Salad = 1;
            Add(new Phase
            {
                Key = "pepper", Label = "드레싱에 후추 (번)", Max = 8, Lo = 2, Hi = 4, Zone = "2~4번", Sound = Sfx.Salt, Act = .35f,
                Set = v => S.DressPepper = v, Text = v => $"{v:0}번",
                Note = v => v < 2 ? "후추를 덜 넣어 드레싱이 밋밋해요" : "후추가 많아 매워요"
            });
            Add(new Phase
            {
                Key = "dress", Label = "드레싱 흩뿌리기 (큰술)", Max = 6, Lo = 3, Hi = 3, Zone = "3큰술", Sound = Sfx.Pour, Act = .45f,
                Set = v => S.Dress = v, Text = v => $"{v:0}큰술 · " + (v < 3 ? "잎이 말라 보여요" : v <= 3 ? "잎마다 묻어요" : "바닥에 고여요"),
                Note = v => v < 3 ? "드레싱이 모자라 맛이 심심해요" : "드레싱이 많아 잎이 숨이 죽어요"
            });
            Add(new Phase
            {
                Key = "toss", Label = "손으로 버무리기", Max = 14, Lo = 6, Hi = 10, Zone = "6~10번", Sound = Sfx.Stir, Act = .35f,
                Set = v => S.Toss = v, Text = v => $"{v:0}번 · " + (v < 6 ? "한쪽에만 묻었어요" : v <= 10 ? "잎마다 고루 묻었어요" : "잎이 멍들었어요"),
                Note = v => v < 6 ? "덜 버무려 드레싱이 뭉쳐 있어요" : "너무 주물러 잎이 숨이 죽었어요"
            });
        }

        protected override string Hint => "후추 2~4 → 드레싱 3 → 버무리기 6~10";
        protected override string GoodNote() => $"드레싱 {S.Dress:0}큰술을 뿌려 손으로 {S.Toss:0}번 버무렸어요";

        public override void Skip()
        {
            S.DressPepper = 3;
            S.Dress = 3;
            S.Toss = 8;
        }

        public override void Art(PixelCanvas a)
        {
            float coat = Mathf.Clamp01(S.Dress / 3f) * (.35f + .65f * Mathf.Clamp01(S.Toss / 8f));
            int seed = Mathf.RoundToInt(S.Toss) + (Is("toss") && Acting && T > .5f ? 1 : 0);
            SteelBowl(a, BowlAt.x, BowlAt.y, 78, 26, 26, c =>
            {
                CsArt.Salad(c, BowlAt.x, BowlAt.y - 2, 56, 16, 30, coat, seed);
                // Dressing dropped on top, not yet tossed through: creamy dabs.
                for (int i = 0; i < S.Dress * 5 * (1 - Mathf.Clamp01(S.Toss / 4f)); i++)
                    c.Ellipse(BowlAt.x - 36 + Hash(i, 3) * 72, BowlAt.y - 16 + Hash(5, i) * 16, 3, 1.6f, CsArt.DressC);
            });
            CsArt.Beaker(a, CupAt.x, CupAt.y, 30, 50, S, 1, 0);
            if (!(Is("pepper") && Acting))
                a.Blit(PepperJar, PepperAt.x - 7, PepperAt.y - 10);
        }

        public override void ArtTop(PixelCanvas a)
        {
            if (Is("pepper") && Acting)
                a.BlitRotated(PepperJar, CupAt.x + 2, CupAt.y - 76 + Mathf.Sin(T * Mathf.PI * 2) * 3, 2.6f, -7, -10);
            if (Is("dress") && Acting)
            {
                float t = T, x = Mathf.Lerp(CupAt.x, BowlAt.x - 20 + S.Dress * 14, t), y = Mathf.Lerp(CupAt.y - 56, BowlAt.y - 36, t) - Mathf.Sin(t * Mathf.PI) * 16;
                DongpoArt.Spoon(a, x, y, CsArt.DressC, t > .6f ? (t - .6f) * 2.5f : 0);
            }

            if (Is("toss") && !Done)
            {
                float sw = Acting ? Mathf.Sin(T * Mathf.PI * 2) * 12 : 0, dip = Acting ? Mathf.Sin(T * Mathf.PI) * 8 : 0;
                a.Blit(HandDown, Mathf.Round(BowlAt.x - 34 + sw), Mathf.Round(BowlAt.y - 46 + dip));
                a.Blit(HandDown, Mathf.Round(BowlAt.x + 14 - sw), Mathf.Round(BowlAt.y - 44 + dip));
            }

            if (Done || Acting)
                return;
            if (Is("pepper") && S.DressPepper < 2)
                Arrow(a, PepperAt.x, PepperAt.y - 16);
            else if (Is("dress") && S.Dress < 3)
                Arrow(a, CupAt.x, CupAt.y - 58);
        }
    }

    // ====================================================================== 8. 담기
    internal sealed class CsPlateGame : CsGame
    {
        private static readonly Vector2 PlateAt = new Vector2(122, 118), BoardAt = new Vector2(266, 100), TomatoAt = new Vector2(236, 158),
            WedgeAt = new Vector2(292, 154);

        public CsPlateGame(KitchenContext k, CsState s) : base(k, s)
        {
            Before(S, 8);
            S.Plated = S.Slice = S.Chicken = S.Tomato = S.CheeseTop = S.Tuile = 0;
            Add(new Phase
            {
                Key = "plate", Label = "샐러드 접시에 담기", Kind = PhaseKind.Anim, Dur = 1.1f, Graded = false,
                Set = v => S.Plated = v, Text = v => v < 1 ? "담는 중" : "담았어요"
            });
            Add(new Phase
            {
                Key = "slice", Label = "닭 썰기", Max = 10, Lo = 5, Hi = 7, Zone = "5~7번", Sound = Sfx.Tap, Act = .28f,
                Set = v => S.Slice = v, Text = v => $"{v:0}번 · " + (v < 5 ? "조각이 커요" : v <= 7 ? "한입 크기예요" : "잘아서 부서져요"),
                Note = v => v < 5 ? "닭이 커서 한입에 안 들어가요" : "너무 잘게 썰어 껍질이 떨어졌어요"
            });
            Add(new Phase
            {
                Key = "chicken", Label = "치킨 올리기", Max = 2, Lo = 1, Hi = 1, Zone = "1번", Sound = Sfx.Plop, Act = .55f,
                Set = v => S.Chicken = v, Text = v => v >= 1 ? "올렸어요" : "아직", Note = v => "치킨을 올리지 않았어요"
            });
            Add(new Phase
            {
                Key = "tomato", Label = "방울토마토 (개)", Max = 9, Lo = 4, Hi = 6, Zone = "4~6개", Sound = Sfx.Plop, Act = .3f,
                Set = v => S.Tomato = v, Text = v => $"{v:0}개",
                Note = v => v < 4 ? "방토가 모자라 색이 심심해요" : "방토가 많아 샐러드를 덮었어요"
            });
            Add(new Phase
            {
                Key = "cheese", Label = "치즈 갈아 올리기", Max = 7, Lo = 2, Hi = 4, Zone = "2~4번", Sound = Sfx.Grate, Act = .3f,
                Set = v => S.CheeseTop = v, Text = v => $"{v:0}번",
                Note = v => v < 2 ? "치즈가 모자라 고소함이 덜해요" : "치즈가 많아 짜요"
            });
            Add(new Phase
            {
                Key = "tuile", Label = "튀일 꽂기 (조각)", Max = 6, Lo = 3, Hi = 4, Zone = "3~4조각", Sound = Sfx.Tap, Act = .35f,
                Set = v => S.Tuile = v, Text = v => $"{v:0}조각",
                Note = v => v < 3 ? "튀일이 모자라 바삭함이 없어요" : "튀일이 많아 샐러드가 안 보여요"
            });
        }

        protected override string Hint => "썰기 5~7 → 치킨 1 → 방토 4~6 → 치즈 2~4 → 튀일 3~4";
        protected override string GoodNote() => $"치킨과 방토 {S.Tomato:0}개, 치즈와 튀일 {S.Tuile:0}조각을 올렸어요";

        public override void Skip()
        {
            S.Plated = S.Chicken = 1;
            S.Slice = 6;
            S.Tomato = 5;
            S.CheeseTop = 3;
            S.Tuile = 3;
        }

        public override void Art(PixelCanvas a)
        {
            EggplantArt.Plate(a, PlateAt.x, PlateAt.y, 72, 27);
            if (S.Plated > 0 || Is("plate"))
            {
                float t = Is("plate") ? Mathf.Clamp01(T) : 1;
                CsArt.Salad(a, PlateAt.x, PlateAt.y - 2 - (1 - t) * 30, 44 * (.6f + .4f * t), 14, Mathf.RoundToInt(24 * Mathf.Max(.3f, t)), 1, 4, 1.05f);
            }

            if (S.Chicken > 0)
            {
                int n = Mathf.RoundToInt(Mathf.Max(1, S.Slice));
                for (int i = 0; i < n; i++)
                    KbArt.Piece(a, PlateAt.x - 22 + i * 44f / Mathf.Max(1, n - 1), PlateAt.y - 9 + Mathf.Abs(i - (n - 1) / 2f) * 1.5f, S.Crisp, 0, CsArt.DressC, i, 2f);
            }

            for (int i = 0; i < S.Tomato; i++)
            {
                float ang = Mathf.PI * (.15f + i * 1.7f / Mathf.Max(4, S.Tomato));
                CsArt.Tomato(a, PlateAt.x + Mathf.Cos(ang) * 40, PlateAt.y + 4 + Mathf.Sin(ang) * 9, 4.6f, i % 2 == 0, i);
            }

            BlArt.Cheese(a, PlateAt.x, PlateAt.y - 6, 34, 9, S.CheeseTop * 3, 0, 0, 5);
            for (int i = 0; i < S.Tuile; i++)
                CsArt.Shard(a, PlateAt.x - 18 + i * 13, PlateAt.y - 20 + (i % 2) * 3, 9, 5, -1.2f + i * .7f, S.TuileBrown, i);
            // The board: the thigh being sliced, the tuile shards beside it.
            a.Blit(SmallBoard, BoardAt.x - 48, BoardAt.y - 22);
            if (S.Chicken <= 0 && !(Is("chicken") && Acting))
            {
                int cut = Mathf.RoundToInt(S.Slice);
                float left = 1 - Mathf.Clamp01(cut / 7f);
                if (left > .05f)
                    KbArt.Thigh(a, BoardAt.x - 14 + (1 - left) * 12, BoardAt.y - 2, 22 * left + 4, 10, true, S.Crisp, 1, 3);
                for (int i = 0; i < cut; i++)
                    KbArt.Piece(a, BoardAt.x + 8 - i * 3.2f, BoardAt.y + 6, S.Crisp, 0, CsArt.DressC, i, 1.2f);
            }

            for (int i = 0; i < 4 - S.Tuile - (Is("tuile") && Acting ? 1 : 0); i++)
                CsArt.Shard(a, BoardAt.x + 28 - (i % 2) * 6, BoardAt.y - 8 + i * 5, 8, 4, .3f, S.TuileBrown, i);
            EggplantArt.Plate(a, TomatoAt.x, TomatoAt.y + 2, 20, 8);
            for (int i = 0; i < 6 - S.Tomato - (Is("tomato") && Acting ? 1 : 0); i++)
                CsArt.Tomato(a, TomatoAt.x - 10 + (i % 3) * 9, TomatoAt.y - 1 + (i / 3) * 4, 4.2f, false, i);
            BlArt.Wedge(a, WedgeAt.x, WedgeAt.y, 1 - S.CheeseTop * .08f);
        }

        public override void ArtTop(PixelCanvas a)
        {
            if (Is("slice") && !Done)
            {
                float lift = Acting ? Mathf.Sin(T * Mathf.PI) * 9 : 12;
                Knife(a, BoardAt.x - 14 + Mathf.Clamp01(S.Slice / 7f) * 12 + 14, BoardAt.y - 16 - lift);
            }

            if (Is("chicken") && Acting)
            {
                float t = T, x = Mathf.Lerp(BoardAt.x, PlateAt.x, t), y = Mathf.Lerp(BoardAt.y, PlateAt.y - 9, t) - Mathf.Sin(t * Mathf.PI) * 22;
                for (int i = 0; i < 4; i++)
                    KbArt.Piece(a, x - 8 + i * 5, y, S.Crisp, 0, CsArt.DressC, i, 1.4f);
                BlArt.Tongs(a, x + 26, y - 30, x + 4, y - 2, .4f);
            }

            if (Is("tomato") && Acting)
            {
                float t = T, ang = Mathf.PI * (.15f + S.Tomato * 1.7f / Mathf.Max(4, S.Tomato + 1));
                float x = Mathf.Lerp(TomatoAt.x, PlateAt.x + Mathf.Cos(ang) * 40, t), y = Mathf.Lerp(TomatoAt.y, PlateAt.y + 4 + Mathf.Sin(ang) * 9, t) - Mathf.Sin(t * Mathf.PI) * 18;
                CsArt.Tomato(a, x, y, 4.4f, false, 0);
            }

            if (Is("cheese") && !Done)
            {
                float sw = Acting ? Mathf.Sin(T * Mathf.PI * 2) * 10 : 0;
                BlArt.Rasp(a, PlateAt.x - 16 + sw, PlateAt.y - 46, .4f);
                if (Acting)
                    for (int i = 0; i < 6; i++)
                        a.FillRect(Mathf.Round(PlateAt.x - 6 + sw + Hash(i, 3) * 18), Mathf.Round(PlateAt.y - 36 + Mathf.Repeat(T * 30 + i * 4, 24)), 2, 1, Hex("#f8ecc0"));
            }

            if (Is("tuile") && Acting)
            {
                float t = T, x = Mathf.Lerp(BoardAt.x + 26, PlateAt.x - 18 + S.Tuile * 13, t), y = Mathf.Lerp(BoardAt.y - 6, PlateAt.y - 20, t) - Mathf.Sin(t * Mathf.PI) * 20;
                CsArt.Shard(a, x, y, 9, 5, Mathf.Lerp(.3f, -1.2f + S.Tuile * .7f, t), S.TuileBrown, Mathf.RoundToInt(S.Tuile));
            }

            if (Done || Acting)
                return;
            if (Is("chicken") && S.Chicken < 1)
                Arrow(a, BoardAt.x, BoardAt.y - 16);
            else if (Is("tomato") && S.Tomato < 4)
                Arrow(a, TomatoAt.x, TomatoAt.y - 14);
            else if (Is("tuile") && S.Tuile < 3)
                Arrow(a, BoardAt.x + 26, BoardAt.y - 18);
        }
    }
}
