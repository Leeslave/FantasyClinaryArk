using System;
using UnityEngine;
using static FantasyClinaryArk.Px;

namespace FantasyClinaryArk
{
    /// <summary>
    /// One A23 집코바 (하츠 레시피). The source gives 닭정육 500g (닭다리살), 대파, 떡 and a sauce of 고운 고춧가루 1큰술,
    /// 청양 고춧가루 1큰술, 흑설탕 4큰술, 진간장 2큰술, 다진마늘 2큰술, 물엿 4큰술, 생강가루 1작은술, 다시다 2작은술, 미원
    /// 2작은술, 후추 1작은술, 굴소스 2작은술, 미림 2큰술, 물 2큰술, mixed and rested in the fridge; then plenty of oil with
    /// the 파 to make 파기름, the thighs skin side down, fried rather than grilled; cut into bites once cooked, the sauce
    /// poured over with the 떡. Decided here: 큰술 · 작은술은 숟가락 한 번씩, 섞기 5~10번, '넉넉하게' = 기름 60~90ml,
    /// 대파 1대 = 4토막, 파기름 1~2분, 닭다리살 500g = 3장, 껍질 쪽 6~8분, 뒤집어 3~4분, 한입 크기 = 장당 3번 칼질(8~10번),
    /// 떡 = 떡볶이 떡 2줌(약 150g), 버무리기 5~8번, 졸이기 2~3분.
    /// </summary>
    internal sealed class KbState
    {
        public float Powder = 1, Cheong = 1, Sugar = 4, Ginger = 1, Dashida = 2, Msg = 2, Pepper = 1;
        public float Soy = 2, Garlic = 2, Syrup = 4, Oyster = 2, Mirin = 2, Water = 2, Mixed = 6, Rested = 1;
        public float Oil = 75, Pa = 4, PaMin = 1.5f;
        public float Chicken = 3, SkinMin = 7, Flipped = 3, BackMin = 3.5f;
        public float Cuts = 9;
        public float Tteok = 2, Poured = 1, Toss = 6, GlazeMin = 2.5f;
        public Action Changed;

        private static float C01(float v) => Mathf.Clamp01(v);

        public float Spoons => Powder + Cheong + Sugar + Soy + Garlic + Syrup + Mirin + Water + (Ginger + Dashida + Msg + Pepper + Oyster) / 3f;
        public float Liquid => Soy + Syrup + Mirin + Water + Oyster / 3f;
        public float MixDone => C01(Mixed / 5f);

        /// <summary>How brown the 파 has fried in the oil (1 at the 1~2 minutes, past 1.6 burnt).</summary>
        public float PaFry => C01(PaMin / 1.5f) + C01((PaMin - 2.2f) / 1.5f) * .6f;

        /// <summary>How crisp and golden the skin is: 1 at 6~8 minutes, beyond that it scorches.</summary>
        public float Crisp => C01(SkinMin / 7f) + C01((SkinMin - 8.5f) / 3f) * .6f;

        /// <summary>How far the meat is cooked through (1 = done).</summary>
        public float Done => C01((SkinMin * .55f + BackMin) / (7 * .55f + 3.5f));

        public float Glaze => Poured > 0 ? C01(Toss / 5f) * .5f + C01(GlazeMin / 2.2f) * .5f : 0;

        public void Reset()
        {
            Powder = Cheong = Sugar = Ginger = Dashida = Msg = Pepper = 0;
            Soy = Garlic = Syrup = Oyster = Mirin = Water = Mixed = Rested = 0;
            Oil = Pa = PaMin = Chicken = SkinMin = Flipped = BackMin = Cuts = Tteok = Poured = Toss = GlazeMin = 0;
            Changed?.Invoke();
        }

        /// <summary>The result card's one line: the few amounts that make this dish. It has to fit the card (the sim measures it).</summary>
        public string Summary() =>
            $"파기름 {RmState.Mmss(PaMin)} · 껍질 {RmState.Mmss(SkinMin)} · 졸임 {RmState.Mmss(GlazeMin)}";
    }

    internal static class Jipkoba
    {
        public static PotatoKitchen.CustomCourse Course(Recipe recipe)
        {
            var s = new KbState();
            var course = new PotatoKitchen.CustomCourse
            {
                Dish = "집코바",
                Stage = recipe.Id,
                FinishLabel = "완성된 집코바 보기",
                GoodLine = "껍질은 바삭, 속은 촉촉! 달큰 매콤한 양념이 떡까지 착 배었어. 파 향이 확 올라와!",
                BadLine = "음… 껍질이 눅눅하거나 양념이 겉돌아. 껍질부터 튀기듯 굽고, 소스는 윤기 나게 졸여!",
            };
            s.Changed = () => course.Measure = s.Summary();
            course.Reset = s.Reset;
            course.DrawResult = (art, k) =>
            {
                KbGame.Served(art, s, 160, 112, k.Time);
                k.Parts.Draw(art);
            };
            course.Steps = new[]
            {
                new PotatoKitchen.StepDef
                {
                    Name = "가루 양념 담기", Time = 70, Demo = PotatoKitchen.Demo.Tap,
                    Make = k => new KbPowderGame(k, s),
                    Desc = "볼에 고운 고춧가루 1큰술, 청양 고춧가루 1큰술, 흑설탕 4큰술을 담아요. 생강가루 1작은술, 다시다 2작은술, 미원 2작은술, 후추 1작은술도 넣어요.",
                    Hint = "고춧가루 1 · 청양 1 · 흑설탕 4 → 생강 1 · 다시다 2 · 미원 2 · 후추 1", Clue = "원문 1 · 소스 재료를 전부 섞는다"
                },
                new PotatoKitchen.StepDef
                {
                    Name = "장 · 물엿 넣고 섞어 재우기", Time = 75, Demo = PotatoKitchen.Demo.Tap,
                    Make = k => new KbLiquidGame(k, s),
                    Desc = "진간장 2큰술, 다진마늘 2큰술, 물엿 4큰술, 굴소스 2작은술, 미림 2큰술, 물 2큰술을 넣어요. 흑설탕이 녹게 5~10번 섞으면 랩을 씌워 냉장고에서 숙성시켜요.",
                    Hint = "간장 2 · 마늘 2 · 물엿 4 · 굴소스 2 · 미림 2 · 물 2 → 5~10번 섞기", Clue = "원문 1 · 섞어 냉장고에 재워둔다, 숙성시키면 맛있다"
                },
                new PotatoKitchen.StepDef
                {
                    Name = "팬에 기름 넉넉히 두르기", Time = 30, Stove = true, Demo = PotatoKitchen.Demo.Hold,
                    Make = k => new KbOilGame(k, s),
                    Desc = "누르고 있는 동안 팬에 기름을 부어요. 바닥이 넉넉히 잠기는 60~90ml에서 떼면 불이 켜져요.",
                    Hint = "누르고 붓기 → 60~90ml에서 떼기", Clue = "원문 2 · 후라이팬에 넉넉하게 기름을 두르고"
                },
                new PotatoKitchen.StepDef
                {
                    Name = "파 넣어 파기름 내기", Time = 40, Stove = true, Demo = PotatoKitchen.Demo.Tap,
                    Make = k => new KbPaOilGame(k, s),
                    Desc = "4토막 낸 대파 1대를 기름에 넣어요. 파가 노릇해지며 향이 올라오면(1~2분) 눌러요.",
                    Hint = "파 4 → 1~2분에 누르기", Clue = "원문 2 · 파를 넣어 파 기름, 파를 먼저 구우면 향이 좋다"
                },
                new PotatoKitchen.StepDef
                {
                    Name = "껍질부터 튀기듯 굽기", Time = 55, Stove = true, Demo = PotatoKitchen.Demo.Tap,
                    Make = k => new KbFryGame(k, s),
                    Desc = "닭다리살 3장(500g)을 껍질이 아래로 가게 넣어요. 껍질이 노릇하고 바삭해질 때까지(6~8분) 튀기듯 굽다가 눌러요. 3장을 뒤집어 속까지 익게 3~4분 더 굽고 눌러요.",
                    Hint = "닭 3 → 6~8분에 누르기 → 뒤집기 3 → 3~4분에 누르기", Clue = "원문 2 · 껍질이 아래로, 튀기듯이 굽는다"
                },
                new PotatoKitchen.StepDef
                {
                    Name = "한입 크기로 자르기", Time = 40, Demo = PotatoKitchen.Demo.Tap,
                    Make = k => new KbCutGame(k, s),
                    Desc = "익은 닭을 도마에 옮겨 껍질이 위로 오게 놓고, 한 장에 3번씩 칼질해 한입 크기(4조각)로 잘라요. 모두 8~10번이에요.",
                    Hint = "장당 3번씩, 모두 8~10번", Clue = "원문 3 · 어느 정도 익었다면 한입 크기로 자른다"
                },
                new PotatoKitchen.StepDef
                {
                    Name = "소스 붓고 떡 넣어 졸이기", Time = 55, Stove = true, Demo = PotatoKitchen.Demo.Tap,
                    Make = k => new KbGlazeGame(k, s),
                    Desc = "자른 닭을 팬에 다시 넣고 떡볶이 떡 2줌을 넣어요. 재워 둔 소스를 한 번에 붓고 5~8번 뒤적여 버무려요. 소스가 졸아 윤기 나게 달라붙으면(2~3분) 눌러요.",
                    Hint = "떡 2 → 소스 1 → 5~8번 버무리기 → 2~3분에 누르기", Clue = "원문 3 · 소스를 붓고, 떡을 함께 넣으면 간이 딱 맞다"
                }
            };
            course.Measure = s.Summary();
            return course;
        }
    }

    // ====================================================================== art
    /// <summary>
    /// A23 집코바: a bowl of red powders, dark 흑설탕, pale ginger and glutamate crystals that the soy, syrup and oyster
    /// sauce turn into a thick glossy dark-red glaze; 대파 lengths blistering gold in a deep pool of oil; boneless thighs
    /// whose skin goes from pale and bumpy to deep gold and crackled (seen as a crisp rim while it fries face down, the pink
    /// flesh whitening in from the edges); bite pieces and 떡 glazed sticky red on a plate.
    /// </summary>
    internal static class KbArt
    {
        private static readonly Color32 Out = KitchenArt.Out;
        public static readonly Color32 PowderC = Hex("#d0401e"), CheongC = Hex("#a02418"), SugarC = Hex("#6a3a1a"), GingerC = Hex("#e0c27a"),
            DashidaC = Hex("#d8b07a"), MsgC = Hex("#f8f8f4"), PepperC = Hex("#3a3028"), SoyC = Hex("#3a2010"), GarlicC = Hex("#f0e6c4"),
            SyrupC = Hex("#f0d890"), OysterC = Hex("#3e2414"), MirinC = Hex("#f2e8c8"), WaterC = Hex("#cfe0e6"), OilC = Hex("#e8b040"),
            SkinRaw = Hex("#f2dcc0"), SkinGold = Hex("#d8963e"), SkinBurnt = Hex("#5a2a12"), FleshRaw = Hex("#e6a0a0"), FleshDone = Hex("#ecd6bc"),
            PaWhite = Hex("#f2f2de"), PaGreen = Hex("#4e9a3a");

        private static Color32 Shade(Color32 c, float l, int x, int y) => DongpoArt.Shade(c, l, x, y);
        private static float C01(float v) => Mathf.Clamp01(v);

        /// <summary>The finished sauce: chili red darkened by 흑설탕 and soy, glossy with 물엿.</summary>
        public static Color32 SauceColor(KbState s)
        {
            Color32 c = Mix(PowderC, CheongC, C01(s.Cheong) * .4f);
            c = Mix(c, SugarC, C01(s.Sugar / 4f) * .35f);
            c = Mix(c, SoyC, C01((s.Soy + s.Oyster / 3f) / 3f) * .35f);
            return c;
        }

        public static Color32 SkinColor(float crisp)
        {
            Color32 c = Mix(SkinRaw, SkinGold, C01(crisp));
            return crisp > 1 ? Mix(c, SkinBurnt, C01((crisp - 1) / .6f)) : c;
        }

        /// <summary>What is in the sauce bowl: the powders in heaps, the liquids pooling and darkening, stirred into one glaze.</summary>
        public static void Sauce(PixelCanvas a, float cx, float cy, float rx, float ry, KbState s, float swirl, float time)
        {
            float mix = s.MixDone;
            Color32 glaze = SauceColor(s);
            if (s.Liquid > 0)
            {
                float f = C01(s.Liquid / 12.7f);
                float lrx = rx * (.5f + .45f * f), lry = ry * (.5f + .45f * f);
                Color32 thin = Mix(Mix(MirinC, SoyC, C01(s.Soy / 2f) * .7f), SyrupC, C01(s.Syrup / 4f) * .25f);
                Color32 col = Mix(thin, glaze, .2f + .8f * mix);
                for (int y = Mathf.FloorToInt(cy - lry); y <= cy + lry; y++)
                for (int x = Mathf.FloorToInt(cx - lrx); x <= cx + lrx; x++)
                {
                    float e = Sq((x + .5f - cx) / lrx) + Sq((y + .5f - cy) / lry);
                    if (e > 1)
                        continue;
                    float streak = Mathf.Sin(Mathf.Atan2(y - cy, (x - cx) * .4f) * 3 + Mathf.Sqrt(e) * 6 + swirl);
                    Color32 c = mix < 1 && streak > .3f ? Mix(col, glaze, .6f) : col;
                    // 물엿 makes it shine: a broad soft highlight once mixed.
                    float light = .74f - e * .2f + (y < cy - lry * .3f && Mathf.Abs(x - cx + lrx * .25f) < lrx * .28f ? .14f + mix * .08f : 0);
                    a.Blend(x, y, Shade(c, light, x, y));
                }

                for (int i = 0; i < 30 * mix; i++)
                {
                    float ang = Hash(i, 65) * 6.28f + swirl * .2f, d = Mathf.Sqrt(Hash(67, i)) * .85f;
                    int x = Mathf.RoundToInt(cx + Mathf.Cos(ang) * d * lrx), y = Mathf.RoundToInt(cy + Mathf.Sin(ang) * d * lry);
                    a.Blend(x, y, i % 4 == 0 ? Mix(GarlicC, glaze, .3f) : Mix(glaze, Hex("#4a0c06"), .45f));
                }
            }

            float keep = 1 - C01(mix * 1.25f);
            if (keep <= 0)
                return;
            if (s.Powder > 0)
                BnArt.Heap(a, cx - rx * .45f, cy - ry * .2f, 4 + s.Powder * 3, 2 + s.Powder * 1.2f, PowderC, Hex("#8a1a0c"), keep, 3);
            if (s.Cheong > 0)
                BnArt.Heap(a, cx - rx * .12f, cy - ry * .35f, 4 + s.Cheong * 3, 2 + s.Cheong * 1.2f, CheongC, Hex("#4a0a06"), keep, 4);
            if (s.Sugar > 0)
                BnArt.Heap(a, cx + rx * .3f, cy - ry * .05f, 3 + s.Sugar * 1.8f, 2 + s.Sugar * .6f, SugarC, Hex("#3a1a08"), keep, 5);
            if (s.Ginger > 0)
                BnArt.Heap(a, cx - rx * .4f, cy + ry * .45f, 3 + s.Ginger * 1.5f, 1.6f + s.Ginger * .5f, GingerC, Hex("#b0904a"), keep, 6);
            if (s.Dashida > 0)
                BnArt.Heap(a, cx - rx * .08f, cy + ry * .5f, 3 + s.Dashida * 1.4f, 1.5f + s.Dashida * .5f, DashidaC, Hex("#a07a40"), keep, 7);
            if (s.Msg > 0)
                BnArt.Heap(a, cx + rx * .22f, cy + ry * .5f, 3 + s.Msg * 1.4f, 1.5f + s.Msg * .5f, MsgC, Hex("#b8bcc8"), keep, 8);
            if (s.Garlic > 0)
                BnArt.Heap(a, cx + rx * .52f, cy + ry * .35f, 3 + s.Garlic * 2, 2 + s.Garlic * .8f, GarlicC, Hex("#c8b47a"), keep, 9);
            for (int i = 0; i < s.Pepper * 10; i++)
                a.Blend(Mathf.RoundToInt(cx + (Hash(i, 71) - .5f) * rx * 1.2f), Mathf.RoundToInt(cy + (Hash(73, i) - .5f) * ry * 1.1f), PepperC, .9f);
            // A blob of 물엿 and oyster sauce sitting on top before it is stirred in.
            if (s.Syrup > 0)
                GangDoenjangArt.Dollop(a, cx + rx * .05f, cy + 1, Mix(SyrupC, Hex("#ffffff"), .2f), keep * .85f, 1 + s.Syrup * .15f);
            if (s.Oyster > 0)
                GangDoenjangArt.Dollop(a, cx - rx * .3f, cy + 2, OysterC, keep, .7f + s.Oyster * .1f);
        }

        /// <summary>A length of 대파 lying in the oil: a pale stalk with a green end, blistering gold then brown as it fries.</summary>
        public static void PaLength(PixelCanvas a, float cx, float cy, float ang, float fry, int seed, float k = 1)
        {
            float len = 13 * k, r = 2.2f * k;
            float ca = Mathf.Cos(ang), sa = Mathf.Sin(ang) * .6f;
            float n = Mathf.Sqrt(ca * ca + sa * sa);
            ca /= n;
            sa /= n;
            Color32 white = Mix(PaWhite, Hex("#e8b050"), C01(fry) * .8f), green = Mix(PaGreen, Hex("#7a6a1a"), C01(fry) * .6f);
            if (fry > 1)
            {
                white = Mix(white, Hex("#7a3a12"), C01(fry - 1));
                green = Mix(green, Hex("#3a2a0a"), C01(fry - 1));
            }

            for (int y = Mathf.FloorToInt(cy - len / 2 - r - 2); y <= cy + len / 2 + r + 2; y++)
            for (int x = Mathf.FloorToInt(cx - len / 2 - r - 2); x <= cx + len / 2 + r + 2; x++)
            {
                float dx = x + .5f - cx, dy = y + .5f - cy;
                float u = dx * ca + dy * sa, v = -dx * sa + dy * ca;
                float uc = Mathf.Clamp(u, -len / 2, len / 2);
                float d = Mathf.Sqrt(Sq(u - uc) + v * v);
                if (d > r + 1)
                    continue;
                if (d > r)
                {
                    a.Blend(x, y, Out, .85f);
                    continue;
                }

                Color32 c = u > len * .22f ? green : white;
                float light = .86f - v / r * .2f;
                // Blisters: golden spots that come up on the skin of the 파.
                if (fry > .3f && Hash(x * 3 + seed, y * 5) < .18f * C01(fry))
                    c = Mix(c, Hex("#c8782a"), .5f);
                if (Mathf.Abs(u - len * .22f) < .6f)
                    light -= .15f;
                a.Blend(x, y, Shade(c, light, x, y));
            }
        }

        /// <summary>
        /// One boneless thigh. Skin up it is pale and bumpy raw, deep gold and crackled once crisp. Skin down the pink flesh
        /// whitens in from the edges as it cooks (<paramref name="cook"/>), with a rim of the frying skin round it.
        /// </summary>
        public static void Thigh(PixelCanvas a, float cx, float cy, float rx, float ry, bool skinUp, float crisp, float cook, int seed, float glaze = 0, Color32? sauce = null)
        {
            Color32 skin = SkinColor(crisp);
            if (glaze > 0 && sauce.HasValue)
                skin = Mix(skin, sauce.Value, glaze * .8f);
            for (int y = Mathf.FloorToInt(cy - ry - 3); y <= cy + ry + 3; y++)
            for (int x = Mathf.FloorToInt(cx - rx - 3); x <= cx + rx + 3; x++)
            {
                float u = (x + .5f - cx) / rx, v = (y + .5f - cy) / ry;
                float e = u * u + v * v + (Vn(x / 4f + seed * 7, y / 3f) - .5f) * .55f;
                if (e > 1.18f)
                    continue;
                if (e > 1)
                {
                    a.Blend(x, y, Out, .9f);
                    continue;
                }

                Color32 c;
                float light = .84f - v * .14f;
                if (skinUp)
                {
                    c = skin;
                    float bump = Vn(x / 1.6f + seed, y / 1.3f);
                    light += (bump - .5f) * (.18f + C01(crisp) * .12f);
                    // Crackle lines on crisp skin; a darker crisp edge.
                    if (crisp > .7f && Hash(x * 5 + seed, y * 3) < .07f)
                        c = Mix(c, Hex("#7a3a14"), .6f);
                    if (e > .78f)
                        c = Mix(c, Mix(skin, SkinBurnt, .5f), C01(crisp) * .5f);
                    if (glaze > .3f && Vn(x / 2f + 5, y / 1.5f) > .76f)
                        light += .2f;
                }
                else
                {
                    // Skin showing as a crisp rim; the flesh cooks from the edge inwards.
                    if (e > .82f)
                        c = Mix(skin, Hex("#c87a30"), C01(crisp) * .3f);
                    else
                    {
                        float fromEdge = 1 - Mathf.Sqrt(e / .82f);
                        bool sinew = Mathf.Abs(Mathf.Sin(u * 5 + v * 2 + seed)) < .12f && Hash(x, y + seed) < .7f;
                        c = fromEdge < C01(cook) * 1.05f ? FleshDone : FleshRaw;
                        if (sinew)
                            c = Mix(c, Hex("#f8ece6"), .6f);
                        light += (Vn(x / 2f + seed, y / 2f) - .5f) * .14f;
                    }
                }

                a.Blend(x, y, Shade(c, light, x, y));
            }
        }

        /// <summary>A bite of thigh: a crisp golden (or glazed) skin top over a pale cut side, glossy where the sauce clings.</summary>
        public static void Piece(PixelCanvas a, float cx, float cy, float crisp, float glaze, Color32 sauce, int seed, float k = 1)
        {
            float w = (6 + Hash(seed, 3) * 2) * k, h = (3 + Hash(5, seed)) * k, side = 2.5f * k;
            Color32 skin = Mix(SkinColor(crisp), Mix(sauce, Hex("#e0502a"), .2f), glaze * .85f);
            Color32 cut = Mix(FleshDone, sauce, glaze * .55f);
            for (int y = Mathf.FloorToInt(cy - h - 2); y <= cy + side + 2; y++)
            for (int x = Mathf.FloorToInt(cx - w - 2); x <= cx + w + 2; x++)
            {
                float u = (x + .5f - cx) / w;
                float topY = cy - h * Mathf.Sqrt(Mathf.Max(0, 1 - u * u)) + (Vn(x / 2f + seed, 1) - .5f) * 1.5f;
                float botY = cy + side * Mathf.Sqrt(Mathf.Max(0, 1 - u * u));
                bool inside = Mathf.Abs(u) <= 1 && y + .5f >= topY && y + .5f <= botY;
                bool near = Mathf.Abs((x + .5f - cx) / (w + 1)) <= 1 && y + .5f >= topY - 1 && y + .5f <= botY + 1;
                if (!inside)
                {
                    if (near)
                        a.Blend(x, y, Out, .9f);
                    continue;
                }

                bool top = y + .5f < cy;
                Color32 c = top ? skin : cut;
                float light = top ? .86f - (y - topY) / Mathf.Max(1, h) * .1f + (Vn(x / 1.5f + seed, y / 1.2f) - .5f) * .2f : .7f;
                if (glaze > .4f && top && Hash(x * 3 + seed, y) < .2f)
                    light += .18f;
                a.Blend(x, y, Shade(c, light, x, y));
            }
        }

        /// <summary>A deep pool of hot oil: amber, glints catching the light, shivering more as it heats.</summary>
        public static void OilPool(PixelCanvas a, float cx, float cy, float rx, float ry, float ml, float heat, float time)
        {
            if (ml <= 0)
                return;
            float f = C01(ml / 75f);
            float prx = rx * (.4f + .58f * Mathf.Sqrt(f)), pry = ry * (.4f + .58f * Mathf.Sqrt(f));
            a.Ellipse(cx, cy, prx, pry, Rgba(214, 150, 40, .22f + .14f * f));
            for (int i = 0; i < 16 * f; i++)
            {
                float gx = cx + (Hash(i, 91) - .5f) * prx * 1.6f + Mathf.Sin(time * 3 * heat + i) * heat, gy = cy + (Hash(i, 93) - .5f) * pry * 1.4f;
                if (Sq((gx - cx) / prx) + Sq((gy - cy) / pry) < .85f)
                    a.FillRect(Mathf.Round(gx), Mathf.Round(gy), 2 + Mathf.Round(Hash(i, 95) * 4), 1, Rgba(255, 230, 160, .4f));
            }
        }

        /// <summary>A small bowl of 흑설탕: dark brown crystals heaped in white porcelain.</summary>
        public static void SugarBowl(PixelCanvas a, float cx, float cy, float left)
        {
            SpamMayoArt.Bowl(a, cx, cy, 13, 5, 7);
            if (left > 0)
                BnArt.Heap(a, cx, cy - 1, 4 + 5 * left, 2 + 2 * left, SugarC, Hex("#3a1a08"), 1, 2);
        }

        /// <summary>A cup of water (<paramref name="level"/> 0-1).</summary>
        public static void WaterCup(PixelCanvas a, float cx, float cy, float level) => a.Blit(EggplantArt.Cup(level, false), cx - 11, cy - 13);
    }

    // ====================================================================== games
    internal abstract class KbGame : PhaseGame
    {
        protected readonly KbState S;
        protected static readonly Vector2 BowlC = new Vector2(126, 104), PanC = new Vector2(132, 104), ClockAt = new Vector2(36, 82), KnobAt = new Vector2(30, 156);
        protected const float PanRx = 62, PanRy = 24;
        private static readonly Vector2[] ThighAt = { new Vector2(-30, -2), new Vector2(0, 4), new Vector2(30, -1) };

        protected KbGame(KitchenContext k, KbState s) : base(k) => S = s;

        protected static Color32 Shade(Color32 c, float l, int x, int y) => DongpoArt.Shade(c, l, x, y);

        protected override void Commit() => S.Changed?.Invoke();

        protected static void Before(KbState s, int step)
        {
            if (step > 1 && s.Powder <= 0)
            {
                s.Powder = s.Cheong = s.Ginger = s.Pepper = 1;
                s.Sugar = 4;
                s.Dashida = s.Msg = 2;
            }

            if (step > 2 && s.Rested <= 0)
            {
                s.Soy = s.Garlic = s.Oyster = s.Mirin = s.Water = 2;
                s.Syrup = 4;
                s.Mixed = 6;
                s.Rested = 1;
            }

            if (step > 3 && s.Oil <= 0)
                s.Oil = 75;

            if (step > 4 && s.PaMin <= 0)
            {
                s.Pa = 4;
                s.PaMin = 1.5f;
            }

            if (step > 5 && s.BackMin <= 0)
            {
                s.Chicken = s.Flipped = 3;
                s.SkinMin = 7;
                s.BackMin = 3.5f;
            }

            if (step > 6 && s.Cuts <= 0)
                s.Cuts = 9;
        }

        protected void SauceBowl(PixelCanvas a, float cx, float cy, float rx, float ry, float depth, float swirl = 0) =>
            SteelBowl(a, cx, cy, rx, ry, depth, c => KbArt.Sauce(c, cx, cy + 1, rx - 6, ry - 4, S, swirl, K.Time));

        /// <summary>The frying pan on its burner with the oil, 파, chicken (whole or in bites), 떡 and sauce.</summary>
        protected void Pan(PixelCanvas a, int fire, float sizzle, float stir = 0, bool skinUp = false, int flying = -1)
        {
            PuddingArt.Burner(a, PanC.x, PanC.y + 12, PanRx - 14, PanRy - 6, fire > 0, K.Time);
            EggplantArt.Pan(a, PanC.x, PanC.y, PanRx, PanRy);
            float cx = PanC.x, cy = PanC.y + 1, rx = PanRx - 6, ry = PanRy - 4;
            Color32 sauce = KbArt.SauceColor(S);
            bool glazing = S.Poured > 0;
            // The oil: deep for frying, mostly taken up by the time the sauce goes in.
            KbArt.OilPool(a, cx, cy, rx, ry, glazing ? S.Oil * .3f : S.Oil, fire > 0 ? 1 : 0, K.Time);
            if (glazing)
            {
                float reduce = Mathf.Clamp01(S.GlazeMin / 2.5f);
                float grx = rx * (.82f - reduce * .2f), gry = ry * (.8f - reduce * .2f);
                for (int y = Mathf.FloorToInt(cy - gry); y <= cy + gry; y++)
                for (int x = Mathf.FloorToInt(cx - grx); x <= cx + grx; x++)
                {
                    float e = Sq((x + .5f - cx) / grx) + Sq((y + .5f - cy) / gry) + (Vn(x / 3f, y / 2f) - .5f) * .3f;
                    if (e > 1)
                        continue;
                    float light = .6f - (y - cy) / gry * .12f + (Vn(x / 2f + 9, y / 1.5f + K.Time * .2f) > .74f ? .2f : 0);
                    a.Blend(x, y, Shade(Mix(sauce, Hex("#4a0c06"), reduce * .35f), light, x, y));
                }

                GangDoenjangArt.Bubbles(a, cx, cy, grx * .8f, gry * .7f, fire > 0 ? .9f : 0, .5f + reduce * .5f, sauce, K.Time);
            }

            // The 파 fried in the oil, pushed to the rim once the chicken is in.
            for (int i = 0; i < Mathf.Min(6, S.Pa); i++)
            {
                bool chicken = S.Chicken > 0 || S.Cuts > 0;
                float ang = i * 1.6f + .4f + stir * .3f, d = chicken ? .86f : .45f + Hash(i, 3) * .3f;
                KbArt.PaLength(a, cx + Mathf.Cos(ang) * rx * d, cy + Mathf.Sin(ang) * ry * d * .9f, ang + 1.4f + i, S.PaFry, i, glazing ? .9f : 1);
            }

            float crisp = S.Crisp;
            if (S.Cuts > 0)
            {
                int pieces = Mathf.RoundToInt(S.Cuts) + Mathf.RoundToInt(S.Chicken);
                for (int i = 0; i < pieces; i++)
                {
                    float ang = Hash(i, 31) * 6.28f + stir * (.5f + Hash(i, 33)), d = Mathf.Sqrt(Hash(35, i)) * .72f;
                    KbArt.Piece(a, cx + Mathf.Cos(ang) * rx * d, cy + Mathf.Sin(ang) * ry * d, crisp, S.Glaze, sauce, i, 1.15f);
                }

                for (int i = 0; i < S.Tteok * 6; i++)
                {
                    float ang = Hash(i, 41) * 6.28f + stir * (.4f + Hash(i, 43)), d = Mathf.Sqrt(Hash(45, i)) * .7f;
                    TbArt.Tteok(a, cx + Mathf.Cos(ang) * rx * d, cy + Mathf.Sin(ang) * ry * d, Hash(i, 47) * 3.1f, .4f + S.Glaze * .6f, S.Glaze, sauce, i, 11);
                }
            }
            else
                for (int i = 0; i < Mathf.Min(3, S.Chicken); i++)
                {
                    if (i == flying)
                        continue;
                    bool up = skinUp && i < S.Flipped;
                    KbArt.Thigh(a, cx + ThighAt[i].x, cy + ThighAt[i].y, 13, 7, up, crisp, S.Done, i);
                }

            if (sizzle > 0)
                EggplantArt.Fizz(a, cx, cy, rx * .7f, ry * .65f, sizzle, K.Time, 5);
            KimchiJeonArt.Knob(a, KnobAt.x, KnobAt.y, fire);
        }

        public static void Served(PixelCanvas a, KbState s, float cx, float cy, float time)
        {
            EggplantArt.Plate(a, cx, cy, 70, 26);
            Color32 sauce = KbArt.SauceColor(s);
            float glaze = s.Glaze;
            // Sauce pooled on the plate under the pile.
            a.Ellipse(cx + 2, cy + 3, 52, 16, Mix(sauce, Hex("#4a0c06"), .3f));
            a.Ellipse(cx - 8, cy, 30, 8, Mix(sauce, Hex("#e8603a"), .15f));
            int pieces = Mathf.Max(4, Mathf.RoundToInt(s.Cuts) + Mathf.RoundToInt(s.Chicken));
            int tteok = Mathf.RoundToInt(s.Tteok * 6);
            // A mounded pile: back ring first, then the middle, high on top.
            for (int layer = 0; layer < 3; layer++)
            {
                float lr = layer == 0 ? 1 : layer == 1 ? .66f : .3f, lift = layer * 6;
                int n = layer == 0 ? pieces / 2 + tteok / 2 : layer == 1 ? pieces / 3 + tteok / 3 : pieces - pieces / 2 - pieces / 3;
                for (int i = 0; i < n; i++)
                {
                    int id = layer * 40 + i;
                    float ang = Hash(id, 51) * 6.28f, d = Mathf.Sqrt(Hash(53, id)) * lr;
                    float x = cx + Mathf.Cos(ang) * d * 44, y = cy + Mathf.Sin(ang) * d * 12 - lift - 2;
                    if (Hash(id, 55) < (float)tteok / (pieces + tteok) && layer < 2)
                        TbArt.Tteok(a, x, y, Hash(id, 57) * 3.1f, 1, glaze, sauce, id, 13);
                    else
                        KbArt.Piece(a, x, y, s.Crisp, glaze, sauce, id, 1.55f);
                }
            }

            for (int i = 0; i < Mathf.Min(6, s.Pa); i++)
            {
                float ang = i * 1.9f + .7f;
                KbArt.PaLength(a, cx + Mathf.Cos(ang) * 36, cy + Mathf.Sin(ang) * 9 - 4, ang + 1.2f, s.PaFry, i, 1.1f);
            }

            JokbalTacoArt.Steam(a, cx - 30, cy - 34, 60, .6f, time);
        }
    }

    // ====================================================================== 1. 가루 양념
    internal sealed class KbPowderGame : KbGame
    {
        private static readonly Vector2 PowderAt = new Vector2(226, 106), CheongAt = new Vector2(256, 106), SugarAt = new Vector2(288, 108),
            GingerAt = new Vector2(214, 150), DashidaAt = new Vector2(240, 150), MsgAt = new Vector2(266, 150), PepperAt = new Vector2(292, 150);

        private static readonly Color32 CheongLid = Hex("#2a5a2a");

        public KbPowderGame(KitchenContext k, KbState s) : base(k, s)
        {
            S.Reset();
            Spoon("powder", "고운 고춧가루 (큰술)", 1, 3, v => S.Powder = v, "큰술", KbArt.PowderC, "색이 흐리고 덜 매워요", "고춧가루가 많아 텁텁해요");
            Spoon("cheong", "청양 고춧가루 (큰술)", 1, 3, v => S.Cheong = v, "큰술", KbArt.CheongC, "칼칼한 맛이 없어요", "청양이 많아 너무 매워요");
            Spoon("sugar", "흑설탕 (큰술)", 4, 7, v => S.Sugar = v, "큰술", KbArt.SugarC, "흑설탕이 모자라 단맛과 색이 덜해요", "흑설탕이 많아 너무 달아요");
            Spoon("ginger", "생강가루 (작은술)", 1, 3, v => S.Ginger = v, "작은술", KbArt.GingerC, "생강을 빠뜨려 닭 잡내가 나요", "생강가루가 많아 써요");
            Spoon("dashida", "다시다 (작은술)", 2, 4, v => S.Dashida = v, "작은술", KbArt.DashidaC, "다시다가 모자라 감칠맛이 비어요", "다시다가 많아 짜요");
            Spoon("msg", "미원 (작은술)", 2, 4, v => S.Msg = v, "작은술", KbArt.MsgC, "미원이 모자라 맛이 밍밍해요", "미원이 많아 텁텁해요");
            Spoon("pepper", "후추 (작은술)", 1, 3, v => S.Pepper = v, "작은술", KbArt.PepperC, "후추를 빠뜨렸어요", "후추가 많아 매캐해요");
        }

        private void Spoon(string key, string label, int lo, int max, Action<float> set, string unit, Color32 col, string under, string over) =>
            Add(new Phase
            {
                Key = key, Label = label, Max = max, Lo = lo, Hi = lo, Zone = $"{lo}{unit}", Sound = Sfx.Salt, Act = .42f,
                Set = set, Text = v => $"{v:0}{unit}",
                OnTap = () => Toss(BowlC + new Vector2(4, -26), BowlC + new Vector2(4, -2), col, 10, 16),
                Note = v => v < lo ? under : over
            });

        protected override string Hint => "고춧가루 1 · 청양 1 · 흑설탕 4 → 생강 1 · 다시다 2 · 미원 2 · 후추 1";
        protected override string GoodNote() => "가루 양념 일곱 가지를 정량대로 담았어요";

        public override void Skip()
        {
            S.Powder = S.Cheong = S.Ginger = S.Pepper = 1;
            S.Sugar = 4;
            S.Dashida = S.Msg = 2;
        }

        private static readonly string[] Keys = { "powder", "cheong", "sugar", "ginger", "dashida", "msg", "pepper" };
        private static readonly Vector2[] At = { PowderAt, CheongAt, SugarAt, GingerAt, DashidaAt, MsgAt, PepperAt };
        private static readonly Color32[] Col = { KbArt.PowderC, KbArt.CheongC, KbArt.SugarC, KbArt.GingerC, KbArt.DashidaC, KbArt.MsgC, KbArt.PepperC };

        public override void Art(PixelCanvas a)
        {
            SauceBowl(a, BowlC.x, BowlC.y, 46, 16, 22);
            a.Blit(YukjeonArt.Bottle(2), PowderAt.x - 10, PowderAt.y - 14);
            a.Blit(PulledPorkArt.Jar(KbArt.CheongC, CheongLid), CheongAt.x - 7, CheongAt.y - 10);
            KbArt.SugarBowl(a, SugarAt.x, SugarAt.y, 1 - S.Sugar / 5f);
            a.Blit(PulledPorkArt.Jar(KbArt.GingerC, Hex("#8a6a2a")), GingerAt.x - 7, GingerAt.y - 10);
            a.Blit(PulledPorkArt.Jar(KbArt.DashidaC, Hex("#b83224")), DashidaAt.x - 7, DashidaAt.y - 10);
            a.Blit(PulledPorkArt.Jar(KbArt.MsgC, Hex("#2a5aa8")), MsgAt.x - 7, MsgAt.y - 10);
            a.Blit(PulledPorkArt.Jar(KbArt.PepperC, Hex("#2a2a2a")), PepperAt.x - 7, PepperAt.y - 10);
        }

        public override void ArtTop(PixelCanvas a)
        {
            for (int i = 0; i < Keys.Length; i++)
                if (Is(Keys[i]) && Acting)
                {
                    float t = T, k = Mathf.Min(1, t * 1.6f);
                    float x = Mathf.Lerp(At[i].x, BowlC.x + 4, k), y = Mathf.Lerp(At[i].y - 8, BowlC.y - 26, k) - Mathf.Sin(k * Mathf.PI) * 8;
                    DongpoArt.Spoon(a, x, y, Col[i], t > .6f ? (t - .6f) * 2.5f : 0, i == 2 || i == 5);
                }

            if (Done || Acting)
                return;
            for (int i = 0; i < Keys.Length; i++)
                if (Is(Keys[i]) && V(Keys[i]) < Get(Keys[i]).Lo)
                    Arrow(a, At[i].x, At[i].y - 16);
        }
    }

    // ====================================================================== 2. 장 · 물엿 · 섞어 재우기
    internal sealed class KbLiquidGame : KbGame
    {
        private static readonly Vector2 SoyAt = new Vector2(222, 106), OysterAt = new Vector2(246, 106), MirinAt = new Vector2(270, 106), WaterAt = new Vector2(298, 104),
            GarlicAt = new Vector2(232, 150), SyrupAt = new Vector2(272, 152);

        private float swirl;

        public KbLiquidGame(KitchenContext k, KbState s) : base(k, s)
        {
            Before(S, 2);
            S.Soy = S.Garlic = S.Syrup = S.Oyster = S.Mirin = S.Water = S.Mixed = S.Rested = 0;
            Spoon("soy", "진간장 (큰술)", 2, 4, v => S.Soy = v, "큰술", Sfx.Drip, "간이 싱겁고 색이 옅어요", "간장이 많아 짜요");
            Spoon("garlic", "다진마늘 (큰술)", 2, 4, v => S.Garlic = v, "큰술", Sfx.Plop, "마늘이 모자라 맛이 밋밋해요", "마늘이 많아 아려요");
            Spoon("syrup", "물엿 (큰술)", 4, 6, v => S.Syrup = v, "큰술", Sfx.Drip, "물엿이 모자라 윤기가 안 나요", "물엿이 많아 끈적하고 달아요");
            Spoon("oyster", "굴소스 (작은술)", 2, 4, v => S.Oyster = v, "작은술", Sfx.Drip, "굴소스를 빠뜨려 감칠맛이 비어요", "굴소스가 많아 짜요");
            Spoon("mirin", "미림 (큰술)", 2, 4, v => S.Mirin = v, "큰술", Sfx.Drip, "미림이 모자라 잡내가 남아요", "미림이 많아 시큼해요");
            Spoon("water", "물 (큰술)", 2, 4, v => S.Water = v, "큰술", Sfx.Drip, "물이 모자라 소스가 뻑뻑해 타요", "물이 많아 소스가 묽어요");
            Add(new Phase
            {
                Key = "mix", Label = "섞기", Max = 14, Lo = 5, Hi = 10, Zone = "5~10번", Sound = Sfx.Stir, Act = .45f,
                Set = v => S.Mixed = v, Text = v => $"{v:0}번 · " + (v >= 5 ? "흑설탕이 녹아 걸쭉해요" : v >= 2 ? "설탕 알갱이가 보여요" : "따로 놀아요"),
                OnTap = () => swirl += 1.3f,
                Note = v => v < 5 ? "덜 섞여 흑설탕이 씹히고 가루가 뭉쳤어요" : "너무 저어 볼 밖으로 튀었어요"
            });
            Add(new Phase
            {
                Key = "rest", Label = "냉장고에 재우기", Kind = PhaseKind.Anim, Dur = 1.6f, Graded = false,
                Set = v => S.Rested = v, Text = v => v < 1 ? "랩 씌워 냉장고로" : "숙성됐어요"
            });
        }

        private void Spoon(string key, string label, int lo, int max, Action<float> set, string unit, Sfx sfx, string under, string over) =>
            Add(new Phase
            {
                Key = key, Label = label, Max = max, Lo = lo, Hi = lo, Zone = $"{lo}{unit}", Sound = sfx, Act = .45f,
                Set = set, Text = v => $"{v:0}{unit}", Note = v => v < lo ? under : over
            });

        protected override string Hint => "간장 2 · 마늘 2 · 물엿 4 · 굴소스 2 · 미림 2 · 물 2 → 5~10번 섞기";
        protected override string GoodNote() => $"장과 물엿을 넣고 {S.Mixed:0}번 섞어 재워 뒀어요";

        public override void Skip()
        {
            S.Soy = S.Garlic = S.Oyster = S.Mirin = S.Water = 2;
            S.Syrup = 4;
            S.Mixed = 6;
            S.Rested = 1;
        }

        protected override void OnPhase(Phase p)
        {
            if (p.Key == "rest")
                K.Play(Sfx.Tap);
        }

        private static readonly string[] Keys = { "soy", "oyster", "mirin", "water", "garlic", "syrup" };
        private static readonly Vector2[] At = { SoyAt, OysterAt, MirinAt, WaterAt, GarlicAt, SyrupAt };
        private static readonly Color32[] Col = { KbArt.SoyC, KbArt.OysterC, KbArt.MirinC, KbArt.WaterC, KbArt.GarlicC, KbArt.SyrupC };

        public override void Art(PixelCanvas a)
        {
            SauceBowl(a, BowlC.x, BowlC.y, 46, 16, 22, swirl + (Is("mix") && Acting ? T * 1.3f : 0));
            if (Reached("rest"))
            {
                // Plastic wrap pulled over the bowl, then a chill frosting it.
                float t = Mathf.Clamp01(S.Rested * 1.6f);
                for (int x = -48; x <= 48; x++)
                {
                    float sag = Mathf.Sqrt(Mathf.Max(0, 1 - Sq(x / 48f))) * 3;
                    if (x + 48 > 96 * t)
                        break;
                    a.Blend(Mathf.RoundToInt(BowlC.x + x), Mathf.RoundToInt(BowlC.y - 16 + sag), Hex("#f4fbff"), .7f);
                    a.Blend(Mathf.RoundToInt(BowlC.x + x), Mathf.RoundToInt(BowlC.y + 16 - sag), Hex("#f4fbff"), .4f);
                }

                a.Ellipse(BowlC.x, BowlC.y, 46 * t, 16 * t, Rgba(230, 244, 255, .2f));
                float frost = Mathf.Clamp01((S.Rested - .5f) * 2);
                for (int i = 0; i < 24 * frost; i++)
                    a.Blend(Mathf.RoundToInt(BowlC.x + (Hash(i, 3) - .5f) * 84), Mathf.RoundToInt(BowlC.y + (Hash(5, i) - .5f) * 28), Hex("#ffffff"), .8f);
            }

            a.Blit(YukjeonArt.Bottle(7), SoyAt.x - 6, SoyAt.y - 26);
            a.Blit(YukjeonArt.Bottle(6), OysterAt.x - 6, OysterAt.y - 26);
            a.Blit(YukjeonArt.Bottle(0), MirinAt.x - 6, MirinAt.y - 26);
            KbArt.WaterCup(a, WaterAt.x, WaterAt.y, 1 - S.Water / 3f);
            a.Blit(YukjeonArt.Bottle(5), GarlicAt.x - 10, GarlicAt.y - 14);
            a.Blit(YukjeonArt.Bottle(4), SyrupAt.x - 6, SyrupAt.y - 26);
        }

        public override void ArtTop(PixelCanvas a)
        {
            for (int i = 0; i < Keys.Length; i++)
                if (Is(Keys[i]) && Acting)
                {
                    float t = T, k = Mathf.Min(1, t * 1.6f);
                    float x = Mathf.Lerp(At[i].x, BowlC.x + 4, k), y = Mathf.Lerp(At[i].y - (i == 4 ? 6 : 30), BowlC.y - 26, k) - Mathf.Sin(k * Mathf.PI) * 10;
                    DongpoArt.Spoon(a, x, y, Col[i], t > .6f ? (t - .6f) * 2.5f : 0);
                    // 물엿 falls in a slow sticky thread.
                    if (i == 5 && t > .65f)
                        for (float yy = y + 2; yy < BowlC.y - 2; yy++)
                            a.Blend(Mathf.RoundToInt(x + 1 + Mathf.Sin(yy * .3f) * .5f), Mathf.RoundToInt(yy), KbArt.SyrupC, .85f);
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
            for (int i = 0; i < Keys.Length; i++)
                if (Is(Keys[i]) && V(Keys[i]) < Get(Keys[i]).Lo)
                    Arrow(a, At[i].x, At[i].y - (i == 4 ? 18 : 32));
        }
    }

    // ====================================================================== 3. 기름
    internal sealed class KbOilGame : KbGame
    {
        private static readonly Vector2 BottleAt = new Vector2(276, 98);
        private float pour, fire;

        public KbOilGame(KitchenContext k, KbState s) : base(k, s)
        {
            Before(S, 3);
            S.Oil = S.Pa = S.PaMin = 0;
            Add(new Phase
            {
                Key = "oil", Label = "기름 붓기", Kind = PhaseKind.Hold, Max = 150, Lo = 60, Hi = 90, Rate = 30, Zone = "60~90ml", Mid = 70, Far = 40,
                Sound = Sfx.Pour, Shout = "떼기!", Set = v => S.Oil = v,
                Text = v => $"{v:0}ml · " + (v < 60 ? "바닥만 겨우 덮여요" : v <= 90 ? "넉넉히 잠겨요" : "튀김처럼 기름이 많아요"),
                Note = v => v < 60 ? "기름이 적어 튀기듯 구워지지 않아요" : "기름이 너무 많아 느끼하고 위험해요"
            });
            Add(new Phase
            {
                Key = "fire", Label = "불 켜기", Kind = PhaseKind.Anim, Dur = 1, Graded = false,
                Text = v => v < .5f ? "손잡이 돌리는 중" : "센불", Set = v => fire = v
            });
        }

        protected override string Hint => "누르고 붓기 → 60~90ml에서 떼기";
        protected override string GoodNote() => $"기름을 {S.Oil:0}ml 넉넉히 둘렀어요";

        public override void Skip() => S.Oil = 75;

        protected override void Tick(float dt)
        {
            pour = Holding && Is("oil") ? Mathf.Min(1, pour + dt * 6) : Mathf.Max(0, pour - dt * 6);
            if (Holding && R < dt * 4)
                K.Play(Sfx.Pour);
        }

        public override void Art(PixelCanvas a)
        {
            Pan(a, fire >= .5f ? 3 : 0, 0);
            if (pour <= 0)
                a.BlitRotated(KitchenArt.Bottle, BottleAt.x, BottleAt.y, 0, -9, -22);
        }

        public override void ArtTop(PixelCanvas a)
        {
            if (pour <= 0)
                return;
            // Tipped over the pan, a thick golden stream of oil.
            float r = -1.9f * pour;
            Vector2 spout = new Vector2(PanC.x + 24, PanC.y - 34);
            a.BlitRotated(KitchenArt.Bottle, Mathf.Round(spout.x - Mathf.Sin(r) * 20), Mathf.Round(spout.y + Mathf.Cos(r) * 20), r, -9, -22);
            if (Holding)
                for (float y = spout.y + 2; y < PanC.y; y++)
                    a.FillRect(Mathf.Round(spout.x - 1 + Mathf.Sin(y * .4f + K.Time * 20) * .4f), y, 2, 1, KbArt.OilC, .85f);
        }
    }

    // ====================================================================== 4. 파기름
    internal sealed class KbPaOilGame : KbGame
    {
        private static readonly Vector2 PaPlateAt = new Vector2(262, 148);

        public KbPaOilGame(KitchenContext k, KbState s) : base(k, s)
        {
            Before(S, 4);
            S.Pa = S.PaMin = 0;
            Add(new Phase
            {
                Key = "pa", Label = "대파 넣기 (토막)", Max = 6, Lo = 4, Hi = 4, Zone = "4토막", Sound = Sfx.Sizzle, Act = .4f,
                Set = v => S.Pa = v, Text = v => $"{v:0}토막",
                Note = v => v < 4 ? "파가 모자라 파 향이 약해요" : "파가 많아 팬이 비좁아요"
            });
            Add(new Phase
            {
                Key = "fry", Label = "파기름 내기", Kind = PhaseKind.Timed, Max = 3.5f, Lo = 1, Hi = 2, Rate = .3f, Zone = "1~2분", Sound = Sfx.Tick,
                Weight = 2, Shout = "파 향이 올라와요!", Set = v => S.PaMin = v,
                Text = v => RmState.Mmss(v) + " · " + (v < 1 ? "파가 하얘요" : v <= 2 ? "노릇하고 향이 나요" : "파가 타요"),
                Note = v => v < 1 ? "덜 볶아 파 향이 기름에 안 뱄어요" : "파가 타서 기름이 써요"
            });
        }

        protected override string Hint => "파 4 → 1~2분에 누르기";
        protected override string GoodNote() => $"파를 {RmState.Mmss(S.PaMin)} 볶아 파기름을 냈어요";

        public override void Skip()
        {
            S.Pa = 4;
            S.PaMin = 1.5f;
        }

        public override void Art(PixelCanvas a)
        {
            float sizzle = S.Pa > 0 ? .4f + Mathf.Clamp01(S.PaMin) * .4f : 0;
            Pan(a, 3, sizzle);
            if (Reached("fry"))
                TacoGame.Clock(a, ClockAt.x, ClockAt.y, S.PaMin);
            EggplantArt.Plate(a, PaPlateAt.x, PaPlateAt.y, 26, 10);
            for (int i = Mathf.RoundToInt(S.Pa); i < 4; i++)
                KbArt.PaLength(a, PaPlateAt.x - 8 + (i % 2) * 16, PaPlateAt.y - 2 + (i / 2) * 4, .15f, 0, i);
        }

        public override void ArtTop(PixelCanvas a)
        {
            if (Is("pa") && Acting)
            {
                float t = T, x = Mathf.Lerp(PaPlateAt.x, PanC.x, t), y = Mathf.Lerp(PaPlateAt.y - 4, PanC.y - 4, t) - Mathf.Sin(t * Mathf.PI) * 26;
                KbArt.PaLength(a, x, y, .2f, 0, 7);
            }

            if (Done || Acting)
                return;
            if (Is("pa") && S.Pa < 4)
                Arrow(a, PaPlateAt.x, PaPlateAt.y - 14);
        }
    }

    // ====================================================================== 5. 껍질부터 튀기듯
    internal sealed class KbFryGame : KbGame
    {
        private static readonly Vector2 PlateAt = new Vector2(264, 146);

        public KbFryGame(KitchenContext k, KbState s) : base(k, s)
        {
            Before(S, 5);
            S.Chicken = S.SkinMin = S.Flipped = S.BackMin = 0;
            Add(new Phase
            {
                Key = "chicken", Label = "닭다리살 넣기 (장)", Max = 4, Lo = 3, Hi = 3, Zone = "3장 · 500g", Sound = Sfx.Sizzle, Act = .55f,
                Set = v => S.Chicken = v, Text = v => $"{v:0}장",
                Note = v => v < 3 ? "닭이 모자라 소스가 남아요" : "닭을 너무 많이 넣어 팬이 식어 눅눅해요"
            });
            Add(new Phase
            {
                Key = "skin", Label = "껍질 쪽 굽기", Kind = PhaseKind.Timed, Max = 11, Lo = 6, Hi = 8, Rate = .8f, Zone = "6~8분", Sound = Sfx.Tick,
                Weight = 2, Shout = "껍질이 바삭!", Set = v => S.SkinMin = v,
                Text = v => RmState.Mmss(v) + " · " + (v < 3 ? "껍질이 하얗고 물러요" : v < 6 ? "가장자리가 노릇해져요" : v <= 8 ? "껍질이 노릇바삭해요" : "껍질이 타요"),
                Note = v => v < 6 ? "껍질을 덜 구워 눅눅하고 기름이 덜 빠졌어요" : "껍질을 너무 구워 탔어요"
            });
            Add(new Phase
            {
                Key = "flip", Label = "뒤집기", Max = 4, Lo = 3, Hi = 3, Zone = "3장", Sound = Sfx.Flip, Act = .5f,
                Set = v => S.Flipped = v, Text = v => $"{v:0}/3장",
                Note = v => v < 3 ? "덜 뒤집어 한쪽이 덜 익었어요" : "다시 뒤집어 껍질이 눅눅해졌어요"
            });
            Add(new Phase
            {
                Key = "back", Label = "살 쪽 익히기", Kind = PhaseKind.Timed, Max = 7, Lo = 3, Hi = 4, Rate = .5f, Zone = "3~4분", Sound = Sfx.Tick,
                Weight = 2, Shout = "속까지 익었어요!", Set = v => S.BackMin = v,
                Text = v => RmState.Mmss(v) + " · " + (v < 3 ? "가운데가 분홍빛이에요" : v <= 4 ? "속까지 하얗게 익었어요" : "살이 퍽퍽해져요"),
                Note = v => v < 3 ? "속이 덜 익어 분홍빛이 남았어요" : "너무 익혀 살이 퍽퍽해요"
            });
        }

        protected override string Hint => "닭 3 → 6~8분에 누르기 → 뒤집기 3 → 3~4분에 누르기";
        protected override string GoodNote() => $"껍질 {RmState.Mmss(S.SkinMin)}, 살 {RmState.Mmss(S.BackMin)} 튀기듯 구웠어요";

        public override void Skip()
        {
            S.Chicken = S.Flipped = 3;
            S.SkinMin = 7;
            S.BackMin = 3.5f;
        }

        public override void Art(PixelCanvas a)
        {
            int flying = Is("chicken") && Acting ? Mathf.RoundToInt(S.Chicken) - 1 : -1;
            float sizzle = S.Chicken > 0 ? .9f : .3f;
            Pan(a, 3, sizzle, 0, S.Flipped > 0, flying);
            if (S.Chicken > 0)
                JokbalTacoArt.Steam(a, PanC.x - 10, PanC.y - 18, 56, .5f, K.Time);
            if (Reached("skin"))
                TacoGame.Clock(a, ClockAt.x, ClockAt.y, Is("back") || Past("back") ? S.BackMin : S.SkinMin);
            EggplantArt.Plate(a, PlateAt.x, PlateAt.y, 34, 12);
            for (int i = Mathf.RoundToInt(S.Chicken); i < 3; i++)
                KbArt.Thigh(a, PlateAt.x - 14 + i * 14, PlateAt.y - 2 + (i % 2) * 2, 11, 6, true, 0, 0, i);
        }

        public override void ArtTop(PixelCanvas a)
        {
            if (Is("chicken") && Acting)
            {
                int i = Mathf.Clamp(Mathf.RoundToInt(S.Chicken) - 1, 0, 2);
                float t = T, x = Mathf.Lerp(PlateAt.x, PanC.x - 30 + i * 30, t), y = Mathf.Lerp(PlateAt.y - 4, PanC.y, t) - Mathf.Sin(t * Mathf.PI) * 28;
                KbArt.Thigh(a, x, y, 13, 7, t < .5f, 0, 0, i);
            }

            if (Is("flip") && Acting)
            {
                // The turner lifts a thigh, golden skin coming up.
                int i = Mathf.Clamp(Mathf.RoundToInt(S.Flipped) - 1, 0, 2);
                float t = T, x = PanC.x - 30 + i * 30, lift = Mathf.Sin(t * Mathf.PI) * 18;
                KbArt.Thigh(a, x, PanC.y - lift, 13, 7 * Mathf.Abs(Mathf.Cos(t * Mathf.PI)) + 1, t > .5f, S.Crisp, S.Done, i);
                a.Blit(KitchenArt.Turner, Mathf.Round(x - 6), Mathf.Round(PanC.y - lift - 22));
            }
            else if (Is("flip") && !Done)
                a.Blit(KitchenArt.Turner, Mathf.Round(PanC.x + 50), Mathf.Round(PanC.y - 44));

            if (Done || Acting)
                return;
            if (Is("chicken") && S.Chicken < 3)
                Arrow(a, PlateAt.x, PlateAt.y - 16);
            else if (Is("flip") && S.Flipped < 3)
                Arrow(a, PanC.x - 30 + S.Flipped * 30, PanC.y - 16);
        }
    }

    // ====================================================================== 6. 한입 크기
    internal sealed class KbCutGame : KbGame
    {
        private static readonly Vector2 BoardAt = new Vector2(40, 82);
        private static readonly float[] ThighX = { 92, 160, 228 };
        private const float ThighY = 120;
        private static PixelSprite board;

        public KbCutGame(KitchenContext k, KbState s) : base(k, s)
        {
            Before(S, 6);
            S.Cuts = 0;
            Add(new Phase
            {
                Key = "cut", Label = "한입 크기로 썰기", Max = 14, Lo = 8, Hi = 10, Zone = "8~10번", Sound = Sfx.Tap, Act = .3f,
                Set = v => S.Cuts = v, Text = v => $"{v:0}번 · " + (v < 8 ? "조각이 커요" : v <= 10 ? "한입 크기예요" : "너무 잘아 육즙이 빠져요"),
                Note = v => v < 8 ? "덜 잘라 조각이 커서 양념이 덜 배요" : "너무 잘게 잘라 퍽퍽해요"
            });
        }

        protected override string Hint => "장당 3번씩, 모두 8~10번";
        protected override string GoodNote() => $"{S.Cuts:0}번 칼질해 한입 크기로 잘랐어요";

        public override void Skip() => S.Cuts = 9;

        private static int CutsOn(float cuts, int i) => Mathf.Clamp(Mathf.RoundToInt(cuts) - i * 3, 0, i == 2 ? 5 : 3);

        public override void Art(PixelCanvas a)
        {
            board ??= KitchenArt.CuttingBoard(240, 80);
            a.Blit(board, BoardAt.x, BoardAt.y);
            for (int i = 0; i < 3; i++)
            {
                int n = CutsOn(S.Cuts, i);
                if (n >= 3)
                {
                    // Cut through: the bites pulled a little apart, cut faces showing.
                    for (int p = 0; p <= n; p++)
                        KbArt.Piece(a, ThighX[i] - 21 + p * (42f / n) + (p % 2) * 1, ThighY + (p % 2) * 3, S.Crisp, 0, KbArt.SauceColor(S), i * 7 + p, 1.4f);
                    continue;
                }

                KbArt.Thigh(a, ThighX[i], ThighY, 26, 12, true, S.Crisp, 1, i);
                for (int c = 1; c <= n; c++)
                {
                    float x = ThighX[i] - 26 + c * 13;
                    for (int y = -11; y <= 11; y++)
                    {
                        a.Blend(Mathf.RoundToInt(x), Mathf.RoundToInt(ThighY + y), KitchenArt.Out, .8f);
                        a.Blend(Mathf.RoundToInt(x + 1), Mathf.RoundToInt(ThighY + y), KbArt.FleshDone, .9f);
                    }
                }
            }
        }

        public override void ArtTop(PixelCanvas a)
        {
            if (Done)
                return;
            int c = Mathf.RoundToInt(S.Cuts);
            int i = Mathf.Min(2, c / 3);
            int n = c - i * 3;
            float x = ThighX[i] - 26 + Mathf.Min(4, n + 1) * 13;
            float lift = Acting ? Mathf.Sin(T * Mathf.PI) * 10 : 12;
            Knife(a, x - 4, ThighY - 16 - lift);
        }
    }

    // ====================================================================== 7. 소스 · 떡 · 졸이기
    internal sealed class KbGlazeGame : KbGame
    {
        private static readonly Vector2 TteokAt = new Vector2(262, 150), SauceAt = new Vector2(276, 96);
        private float stir;

        public KbGlazeGame(KitchenContext k, KbState s) : base(k, s)
        {
            Before(S, 7);
            S.Tteok = S.Poured = S.Toss = S.GlazeMin = 0;
            Add(new Phase
            {
                Key = "tteok", Label = "떡 넣기 (줌)", Max = 4, Lo = 2, Hi = 2, Zone = "2줌", Sound = Sfx.Plop, Act = .5f,
                Set = v => S.Tteok = v, Text = v => $"{v:0}줌",
                Note = v => v < 2 ? "떡이 모자라 소스가 남아요" : "떡이 많아 양념이 모자라요"
            });
            Add(new Phase
            {
                Key = "pour", Label = "소스 붓기", Max = 2, Lo = 1, Hi = 1, Zone = "한 번에 전부", Sound = Sfx.Pour, Act = .8f,
                Set = v => S.Poured = v, Text = v => v <= 0 ? "아직" : "부었어요",
                Note = v => v < 1 ? "소스를 붓지 않았어요" : "소스는 한 볼이면 돼요"
            });
            Add(new Phase
            {
                Key = "toss", Label = "버무리기", Max = 12, Lo = 5, Hi = 8, Zone = "5~8번", Sound = Sfx.Stir, Act = .4f,
                Set = v => S.Toss = v, Text = v => $"{v:0}번 · " + (v < 5 ? "흰 떡이 보여요" : v <= 8 ? "골고루 묻었어요" : "껍질이 벗겨져요"),
                OnTap = () => stir += 1,
                Note = v => v < 5 ? "덜 버무려 양념이 고루 안 묻었어요" : "너무 뒤적여 껍질이 벗겨졌어요"
            });
            Add(new Phase
            {
                Key = "glaze", Label = "졸이기", Kind = PhaseKind.Timed, Max = 5, Lo = 2, Hi = 3, Rate = .3f, Zone = "2~3분", Sound = Sfx.Tick,
                Weight = 2, Shout = "윤기 나요!", Set = v => S.GlazeMin = v,
                Text = v => RmState.Mmss(v) + " · " + (v < 1 ? "소스가 흥건해요" : v < 2 ? "걸쭉해지고 있어요" : v <= 3 ? "윤기 나게 달라붙어요" : "바닥이 타요"),
                Note = v => v < 2 ? "덜 졸여 소스가 겉돌고 떡이 딱딱해요" : "너무 졸여 물엿이 타고 바닥에 눌었어요"
            });
        }

        protected override string Hint => "떡 2 → 소스 1 → 5~8번 버무리기 → 2~3분에 누르기";
        protected override string GoodNote() => $"소스를 붓고 {S.Toss:0}번 버무려 {RmState.Mmss(S.GlazeMin)} 윤기 나게 졸였어요";

        public override void Skip()
        {
            S.Tteok = 2;
            S.Poured = 1;
            S.Toss = 6;
            S.GlazeMin = 2.5f;
        }

        protected override void Tick(float dt)
        {
            if (Is("glaze"))
                stir += dt * .8f;
        }

        public override void Art(PixelCanvas a)
        {
            Pan(a, 3, S.Poured > 0 ? .3f : .7f, stir + (Is("toss") && Acting ? T : 0));
            JokbalTacoArt.Steam(a, PanC.x - 10, PanC.y - 18, 56, S.Poured > 0 ? .8f : .4f, K.Time);
            if (Reached("glaze"))
                TacoGame.Clock(a, ClockAt.x, ClockAt.y, S.GlazeMin);
            EggplantArt.Plate(a, TteokAt.x, TteokAt.y, 26, 10);
            for (int i = Mathf.RoundToInt(S.Tteok) * 6; i < 12; i++)
                TbArt.Tteok(a, TteokAt.x - 14 + (i % 4) * 9, TteokAt.y - 3 + (i / 4) * 3, .1f, .4f, 0, KbArt.SauceColor(S), i, 11);
            if (!(Is("pour") && Acting) && S.Poured <= 0)
                SteelBowl(a, SauceAt.x, SauceAt.y, 24, 9, 12, c => KbArt.Sauce(c, SauceAt.x, SauceAt.y + 1, 18, 5, S, 0, K.Time));
        }

        public override void ArtTop(PixelCanvas a)
        {
            if (Is("tteok") && Acting)
            {
                float t = T, x = Mathf.Lerp(TteokAt.x, PanC.x, t), y = Mathf.Lerp(TteokAt.y - 4, PanC.y - 4, t) - Mathf.Sin(t * Mathf.PI) * 26;
                for (int i = 0; i < 5; i++)
                    TbArt.Tteok(a, x - 8 + i * 4, y + (i % 2) * 2, 1.2f, .4f, 0, KbArt.SauceColor(S), i, 11);
            }

            if (Is("pour") && Acting)
            {
                // The bowl tipped over the pan, the dark glaze sliding out.
                float t = T, x = Mathf.Lerp(SauceAt.x, PanC.x + 26, Mathf.Min(1, t * 2)), y = Mathf.Lerp(SauceAt.y, PanC.y - 34, Mathf.Min(1, t * 2));
                SteelBowl(a, x, y, 24 - t * 4, 9, 12, c => KbArt.Sauce(c, x, y + 1, 18, 5 * (1 - t), S, 0, K.Time));
                if (t > .45f)
                    for (float yy = y + 6; yy < PanC.y; yy++)
                        a.FillRect(Mathf.Round(x - 14 + Mathf.Sin(yy * .3f) * .6f), yy, 4, 1, KbArt.SauceColor(S), .9f);
            }

            if (Is("toss") && Acting)
            {
                float ang = T * Mathf.PI * 2;
                GangDoenjangArt.WoodSpoon(a, PanC.x + Mathf.Cos(ang) * 26, PanC.y - 4 + Mathf.Sin(ang) * 7, .3f);
            }

            if (Done || Acting)
                return;
            if (Is("tteok") && S.Tteok < 2)
                Arrow(a, TteokAt.x, TteokAt.y - 14);
            else if (Is("pour") && S.Poured < 1)
                Arrow(a, SauceAt.x, SauceAt.y - 16);
        }
    }
}
