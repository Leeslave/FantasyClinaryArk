using System.Collections.Generic;
using UnityEngine;
using static FantasyClinaryArk.Px;

namespace FantasyClinaryArk
{
    /// <summary>
    /// One C17 달걀 샌드위치 (심야식당 17화). The source gives the amounts (식빵 2장, 달걀 2개, 마요네즈 1.5큰술, 우유
    /// 1작은술, 소금 2꼬집, 후추 약간, 버터 5g), eggs from cold water and about 10 minutes after it boils, cooled in cold
    /// water and peeled, crushed with a fork, the bread buttered very thin, the filling piled thick, pressed lightly and
    /// cut in half. Decided here: 끓기 시작하면 눌러 10분 세기(9.5~11분), 찬물에 5분쯤, 껍질은 달걀마다 톡 · 벗기기 3번,
    /// 으깨기 5~8번, 마요 1.5큰술 = 반 큰술 3번, 후추 '약간' = 2~3번, 섞기 4~6번, '두툼하게' = 3숟가락, '가볍게' = 1~2번
    /// 누르기. 설탕(선택)은 넣지 않아요.
    /// </summary>
    internal sealed class EsState
    {
        public int Eggs = 2, Peeled = 8, MashTaps = 6, Mayo = 3, Milk = 1, Salt = 2, Pepper = 2, Stirs = 5, Scoops = 3, Presses = 1, Cuts = 1;
        public float Heat = 1.1f, BoilMin = 10, Cool = 1, Butter = 1;
        public bool Covered = true;
        public System.Action Changed;

        public float Mash => MashTaps / 6.5f;
        public float Mixed => Mathf.Clamp01(Stirs / 5f);

        /// <summary>The yolk: deep orange and wet under-boiled, bright yellow at 10 minutes, pale and chalky over.</summary>
        public Color32 Yolk
        {
            get
            {
                if (BoilMin < 9.5f)
                    return Mix(Hex("#f2a020"), MashArt.YolkC, Mathf.Clamp01((BoilMin - 6) / 3.5f));
                return BoilMin > 11 ? Mix(MashArt.YolkC, Hex("#e8dc9a"), Mathf.Clamp01((BoilMin - 11) / 3)) : MashArt.YolkC;
            }
        }

        public Color32 Filling => Mix(Yolk, MashArt.MayoC, Mathf.Clamp01(Mayo / 3f) * Mixed * .3f + Mathf.Clamp01(Milk) * Mixed * .05f);

        public void Reset()
        {
            Eggs = Peeled = MashTaps = Mayo = Milk = Salt = Pepper = Stirs = Scoops = Presses = Cuts = 0;
            Heat = BoilMin = Cool = Butter = 0;
            Covered = false;
            Changed?.Invoke();
        }

        /// <summary>The result card's one line: the few amounts that make this dish. It has to fit the card (the sim measures it).</summary>
        public string Summary() =>
            $"끓고 {BoilMin:0.#}분 · 으깨기 {MashTaps}번 · 마요 {Mayo * .5f:0.#}큰술 · {Scoops}숟가락";
    }

    internal static class EggSandwich
    {
        public static PotatoKitchen.CustomCourse Course(Recipe recipe)
        {
            var s = new EsState();
            var course = new PotatoKitchen.CustomCourse
            {
                Dish = "달걀 샌드위치",
                Stage = recipe.Id,
                FinishLabel = "완성된 달걀 샌드위치 보기",
                GoodLine = "촉촉한 노른자에 흰자가 톡톡 씹히고, 도톰한 단면이 노랗게. 버터 향이 은은해서 한 입 더!",
                BadLine = "음… 노른자가 퍽퍽하거나 속이 흘러나와. 끓고 10분, 으깨는 건 적당히, 누르는 건 가볍게!",
            };
            s.Changed = () => course.Measure = s.Summary();
            course.Reset = s.Reset;
            course.DrawResult = (art, k) =>
            {
                EsGame.Served(art, s, 160, 106);
                k.Parts.Draw(art);
            };
            course.Steps = new[]
            {
                new PotatoKitchen.StepDef
                {
                    Name = "찬물부터 삶아 끓은 뒤 10분", Time = 50, Stove = true, Demo = PotatoKitchen.Demo.Tap,
                    Make = k => new EsBoilGame(k, s),
                    Desc = "찬물에 달걀 2개를 넣고 불을 켜요. 물이 보글보글 끓기 시작하면 눌러서 시간을 재고, 끓은 뒤 10분(9.5~11분)이 되면 눌러서 불을 꺼요.",
                    Hint = "달걀 2 → 끓기 시작하면 누르기 → 10분에 끄기", Clue = "원문 1 · 달걀을 찬물부터 삶아 물이 끓은 뒤 약 10분 더 익힌"
                },
                new PotatoKitchen.StepDef
                {
                    Name = "찬물에 식혀 껍질 벗기기", Time = 50, Demo = PotatoKitchen.Demo.Tap,
                    Make = k => new EsPeelGame(k, s),
                    Desc = "삶은 달걀을 찬물에 옮겨 식혀요. 손으로 만질 만큼 식으면(5분쯤) 눌러요. 달걀마다 한 번 톡 깨고 세 번 벗겨요. 식히는 시간은 원문에 없어 정했어요.",
                    Hint = "옮기기 → 식으면 누르기 → 달걀마다 4번", Clue = "원문 1 · 찬물에 식혀 껍질을 벗긴다"
                },
                new PotatoKitchen.StepDef
                {
                    Name = "포크로 흰자 · 노른자 으깨기", Time = 40, Demo = PotatoKitchen.Demo.Tap,
                    Make = k => new EsMashGame(k, s),
                    Desc = "볼에 달걀을 넣고 포크로 꾹꾹 눌러 으깨요. 노른자는 부서지고 흰자는 작은 조각으로 남을 때(5~8번) 멈춰요. 횟수는 원문에 없어 정했어요.",
                    Hint = "5~8번 으깨기", Clue = "원문 2 · 포크로 흰자와 노른자를 으깨"
                },
                new PotatoKitchen.StepDef
                {
                    Name = "마요 · 우유 · 소금 · 후추 섞기", Time = 55, Demo = PotatoKitchen.Demo.Tap,
                    Make = k => new EsSeasonGame(k, s),
                    Desc = "마요네즈 1.5큰술(반 큰술씩 3번), 우유 1작은술, 소금 2꼬집, 후추 2~3번을 넣고 4~6번 섞어요. 설탕은 선택이라 넣지 않았어요.",
                    Hint = "마요 3 → 우유 1 → 소금 2 → 후추 2~3 → 4~6번 섞기", Clue = "원문 2 · 마요네즈, 우유, 소금, 후추를 섞는다"
                },
                new PotatoKitchen.StepDef
                {
                    Name = "식빵 안쪽에 버터 아주 얇게", Time = 40, Demo = PotatoKitchen.Demo.Hold,
                    Make = k => new EsButterGame(k, s),
                    Desc = "버터 5g을 누르고 있는 동안 나이프로 두 장에 펴 발라요. 덩어리 없이 얇게 다 퍼지면 떼요. 너무 오래 문지르면 빵이 뜯겨요.",
                    Hint = "누르고 펴 바르기 → 얇게 다 퍼지면 떼기", Clue = "원문 3 · 식빵 안쪽에 버터를 아주 얇게 펴 바르고"
                },
                new PotatoKitchen.StepDef
                {
                    Name = "달걀 샐러드 두툼하게 올려 덮기", Time = 40, Demo = PotatoKitchen.Demo.Tap,
                    Make = k => new EsFillGame(k, s),
                    Desc = "달걀 샐러드를 한 숟가락씩 세 번 올려 두툼하게 펴요. 그다음 눌러서 나머지 식빵을 버터 바른 면이 아래로 가게 덮어요. '두툼하게'의 양은 원문에 없어 3숟가락으로 정했어요.",
                    Hint = "3숟가락 → 덮기", Clue = "원문 3~4 · 달걀 샐러드를 두툼하게 올린다 · 나머지 식빵으로 덮고"
                },
                new PotatoKitchen.StepDef
                {
                    Name = "가볍게 눌러 반으로 자르기", Time = 35, Demo = PotatoKitchen.Demo.Tap,
                    Make = k => new EsCutGame(k, s),
                    Desc = "손바닥으로 가볍게 1~2번 눌러 빵과 속을 붙여요. 세게 누르면 속이 밀려 나와요. 그다음 한 번에 반으로 잘라 노란 단면을 보여요.",
                    Hint = "1~2번 누르기 → 자르기 1번", Clue = "원문 4 · 가볍게 눌러 반으로 자른다 · 촬영 포인트 · 도톰한 노란 달걀 단면"
                }
            };
            course.Measure = s.Summary();
            return course;
        }
    }

    // ====================================================================== art
    internal static class EsArt
    {
        private static readonly Color32 Out = KitchenArt.Out;
        public static readonly Color32 Crumb = Hex("#f8f0dc"), Crust = Hex("#c07a3a"), WaterC = Hex("#cfe0e4"), ButterC = Hex("#f6dc84");

        private static Color32 Shade(Color32 c, float l, int x, int y) => DongpoArt.Shade(c, l, x, y);

        /// <summary>
        /// A slice of white bread seen from above (domed top edge), crust round it. <paramref name="butter"/> is how far the
        /// butter has been spread from the middle (0-1.6): thick pale lumps until it is thin all over, torn crumb past 1.3.
        /// </summary>
        public static void BreadTop(PixelCanvas a, float x0, float y0, float w, float h, float butter, int seed, bool pat = false)
        {
            int ix = Mathf.RoundToInt(x0), iy = Mathf.RoundToInt(y0), iw = Mathf.RoundToInt(w), ih = Mathf.RoundToInt(h);
            float dome = h * .14f;
            bool Inside(int i, int j)
            {
                if (i < 0 || i >= iw || j >= ih)
                    return false;
                // The top bulges like a loaf; the lower corners are only a little rounded.
                float u = (i + .5f) / iw * 2 - 1;
                float top = dome * (1 - Mathf.Sqrt(Mathf.Max(0, 1 - u * u))) * 1.4f;
                if (j < top)
                    return false;
                return !((i == 0 || i == iw - 1) && j == ih - 1);
            }

            bool Crusty(int i, int j) => !Inside(i - 2, j) || !Inside(i + 2, j) || !Inside(i, j - 2) || !Inside(i, j + 2);
            float cx = iw / 2f, cy = ih / 2f + dome * .3f;
            for (int j = -1; j <= ih; j++)
            for (int i = -1; i <= iw; i++)
            {
                if (!Inside(i, j))
                {
                    if (Inside(i - 1, j) || Inside(i + 1, j) || Inside(i, j - 1) || Inside(i, j + 1))
                        a.Blend(ix + i, iy + j, Out);
                    continue;
                }

                int x = ix + i, y = iy + j;
                if (Crusty(i, j))
                {
                    a.Blend(x, y, Shade(Crust, .62f + (j < ih / 2 ? .1f : -.05f) + (Hash(x, y) - .5f) * .1f, x, y));
                    continue;
                }

                float n = Vn(x / 1.6f + seed, y / 1.3f);
                float light = .8f + (n - .5f) * .2f - (n < .25f ? .14f : 0);
                Color32 c = Crumb;
                float d = Mathf.Sqrt(Sq((i - cx) / (iw * .5f)) + Sq((j - cy) / (ih * .5f)));
                if (butter > 0)
                {
                    // Spread from the middle outwards; a thin film is just a faint warm sheen.
                    float reach = Mathf.Min(1.05f, butter) * 1.05f;
                    if (d < reach)
                    {
                        float thick = Mathf.Clamp01(1 - butter) * (1 - d / reach);
                        c = Mix(c, ButterC, .28f + thick * .55f);
                        if (thick > .25f && Vn(x / 2f + 7, y / 2f + seed) > .55f)
                        {
                            c = ButterC;
                            light += .06f;
                        }
                    }

                    // Rubbed too long the crumb tears into little rough holes.
                    if (butter > 1.3f && Hash(x * 3 + seed, y * 7) < (butter - 1.3f) * .5f)
                    {
                        c = Hex("#e8d6b0");
                        light -= .2f;
                    }
                }

                a.Blend(x, y, Shade(c, light, x, y));
            }

            if (pat)
            {
                // The 5g pat of butter waiting in the middle.
                a.FillRect(ix + iw / 2 - 6, iy + ih / 2 - 3, 12, 8, Out);
                a.FillRect(ix + iw / 2 - 5, iy + ih / 2 - 2, 10, 6, ButterC);
                a.FillRect(ix + iw / 2 - 5, iy + ih / 2 + 2, 10, 2, Shade(ButterC, .55f, 0, 0));
                a.FillRect(ix + iw / 2 - 4, iy + ih / 2 - 2, 4, 1, Hex("#fff6d0"));
            }
        }

        /// <summary>A mound of egg salad on the bread, seen from above.</summary>
        public static void FillingTop(PixelCanvas a, float cx, float cy, float rx, float ry, EsState s, int seed) =>
            MashArt.Mash(a, cx, cy, rx, ry, s.Filling, MashArt.WhiteC, Mathf.Max(1, s.Mash), 10, seed, MashArt.WhiteC, .5f);

        /// <summary>A round-ended butter knife, its tip at (<paramref name="x"/>, <paramref name="y"/>), the handle up to the right.</summary>
        public static void ButterKnife(PixelCanvas a, float x, float y, bool buttered)
        {
            for (int i = 0; i < 34; i++)
            {
                int px = Mathf.RoundToInt(x + i), py = Mathf.RoundToInt(y - i * .42f);
                bool blade = i < 18;
                int hh = blade ? 4 : 5;
                a.FillRect(px, py - hh / 2 - 1, 1, hh + 2, Out);
                Color32 c = blade ? Sh(KitchenArt.Steel, .8f - i * .01f, px, py) : Sh(KitchenArt.Wood, .5f + (i % 6 == 0 ? .1f : 0), px, py);
                a.FillRect(px, py - hh / 2, 1, hh, c);
                if (blade && buttered && i < 9)
                    a.FillRect(px, py, 1, 2, ButterC);
            }
        }

        /// <summary>
        /// The cut face of half a sandwich, standing: crumb with a crust frame, a thin butter line, the thick yellow filling
        /// with bits of white, bulging a little past the bread.
        /// </summary>
        public static void CrossSection(PixelCanvas a, float cx, float by, float w, EsState s, float squash, int seed, float shade = 0)
        {
            int bread = 10;
            int fill = Mathf.RoundToInt((4 + Mathf.Min(5, s.Scoops) * 4.2f) * (1 - squash * .4f));
            int x0 = Mathf.RoundToInt(cx - w / 2), iw = Mathf.RoundToInt(w), y0 = Mathf.RoundToInt(by) - bread * 2 - fill;
            a.Ellipse(cx + 3, by + 1, w * .55f, 3, Rgba(40, 24, 10, .3f));
            // Filling (drawn first so the bulge sits behind the bread edges).
            int fy = y0 + bread;
            float bulge = 1 + squash * 4;
            for (int j = -1; j <= fill; j++)
            for (int i = Mathf.FloorToInt(-bulge - 1); i <= iw + bulge; i++)
            {
                float v = (j + .5f) / fill * 2 - 1;
                float reach = bulge * Mathf.Sqrt(Mathf.Max(0, 1 - v * v));
                bool inside = j >= 0 && j < fill && i >= -reach && i < iw + reach;
                int x = x0 + i, y = fy + j;
                if (!inside)
                {
                    if (j >= -1 && j <= fill && i >= -reach - 1 && i <= iw + reach)
                        a.Blend(x, y, Out, .8f);
                    continue;
                }

                float n = Vn(x / 1.8f + seed, y / 1.5f);
                Color32 c = s.Filling;
                float light = .8f + (n - .5f) * .3f - shade - (j == fill - 1 ? .12f : 0);
                if (Hash(x * 7, y * 3 + seed) < .012f * s.Pepper)
                    c = MashArt.PepperC;
                a.Blend(x, y, Shade(c, light, x, y));
            }

            // Small pieces of egg white set in the yolk.
            int pieces = Mathf.RoundToInt(iw * fill / 34f);
            for (int k = 0; k < pieces; k++)
            {
                float px = x0 + 2 + Hash(k, seed + 41) * (iw - 4), py = fy + 2 + Hash(seed + 43, k) * (fill - 4);
                MashArt.Chunk(a, px, py, 2.6f + Hash(k, 47) * 1.6f, Mix(MashArt.WhiteC, Hex("#d8d4c8"), shade * 2), k + seed);
            }

            void Slice(int top, bool upper)
            {
                for (int j = 0; j < bread; j++)
                for (int i = 0; i < iw; i++)
                {
                    int x = x0 + i, y = top + j;
                    bool crust = i < 2 || i >= iw - 2 || upper && j < 2 || !upper && j >= bread - 2;
                    // A thin line of butter on the inside face.
                    bool butterLine = upper ? j == bread - 1 : j == 0;
                    Color32 c = crust ? Crust : butterLine && s.Butter > 0 ? Mix(Crumb, ButterC, .7f) : Crumb;
                    float n = Vn(x / 1.4f + seed + (upper ? 9 : 0), y / 1.2f);
                    float light = crust ? .6f : .82f + (n - .5f) * .2f - (n < .22f ? .16f : 0);
                    a.Blend(x, y, Shade(c, light - shade, x, y));
                }

                a.FillRect(x0 - 1, top, 1, bread, Out);
                a.FillRect(x0 + iw, top, 1, bread, Out);
                a.FillRect(x0 - 1, upper ? top - 1 : top + bread, iw + 2, 1, Out);
            }

            Slice(y0, true);
            Slice(fy + fill, false);
        }

        /// <summary>The whole sandwich lying on the board seen from the side, pressed by <paramref name="squash"/>.</summary>
        public static void Side(PixelCanvas a, float cx, float by, float w, EsState s, float squash, float gap, float knifeAt = -1)
        {
            int bread = 10, fill = Mathf.RoundToInt((4 + Mathf.Min(5, s.Scoops) * 4.2f) * (1 - squash * .4f));
            a.Ellipse(cx + 3, by + 1, w * .55f + gap, 3, Rgba(40, 24, 10, .3f));
            for (int half = 0; half < 2; half++)
            {
                float hx0 = half == 0 ? cx - w / 2 - gap : cx + gap, hw = w / 2;
                if (knifeAt < 0 && gap <= 0)
                {
                    if (half == 1)
                        break;
                    hw = w;
                    hx0 = cx - w / 2;
                }

                int x0 = Mathf.RoundToInt(hx0), iw = Mathf.RoundToInt(hw), y0 = Mathf.RoundToInt(by) - bread * 2 - fill;
                // Bottom slice, the filling's edge peeking out, then the top slice (crust faces).
                for (int part = 0; part < 3; part++)
                {
                    int top = part == 0 ? y0 + bread + fill : part == 1 ? y0 + bread : y0, hgt = part == 1 ? fill : bread;
                    for (int j = 0; j < hgt; j++)
                    for (int i = 0; i < iw; i++)
                    {
                        int x = x0 + i, y = top + j;
                        float inset = part == 1 ? 1 + squash * -2 : 0;
                        if (part == 1 && (i < inset || i >= iw - inset))
                            continue;
                        Color32 c = part == 1 ? Mix(s.Filling, MashArt.WhiteC, Hash(x / 2, y / 2) < .2f ? .8f : 0) : Crust;
                        float light = part == 1 ? .66f : .58f + (j < 2 && part == 2 ? .14f : 0) + (Vn(x / 3f, y / 2f) - .5f) * .12f;
                        a.Blend(x, y, Shade(c, light, x, y));
                    }
                }

                a.FillRect(x0 - 1, y0 - 1, iw + 2, 1, Out);
                a.FillRect(x0 - 1, y0, 1, bread * 2 + fill, Out);
                a.FillRect(x0 + iw, y0, 1, bread * 2 + fill, Out);
                a.FillRect(x0 - 1, y0 + bread * 2 + fill, iw + 2, 1, Out);
                a.FillRect(x0, y0 + bread - 1, iw, 1, Out, .5f);
                a.FillRect(x0, y0 + bread + fill, iw, 1, Out, .5f);
                if (knifeAt < 0 && gap <= 0)
                    break;
            }
        }
    }

    // ====================================================================== shared
    internal abstract class EsGame : LabGame
    {
        protected readonly EsState S;
        private static PixelSprite board;

        protected EsGame(KitchenContext k, EsState s) : base(k) => S = s;

        protected override void Commit() => S.Changed?.Invoke();

        protected static void Board(PixelCanvas a)
        {
            board ??= KitchenArt.CuttingBoard(200, 96);
            a.Blit(board, 50, 62);
        }

        public static void Served(PixelCanvas a, EsState s, float cx, float cy)
        {
            EggplantArt.Plate(a, cx, cy, 70, 28);
            if (s.Cuts <= 0)
            {
                EsArt.Side(a, cx, cy + 8, 90, s, Mathf.Clamp01(s.Presses / 2f) * .5f, 0);
                return;
            }

            // The back half leans behind, the front half shows its cut face.
            EsArt.CrossSection(a, cx + 14, cy + 2, 52, s, Mathf.Clamp01(s.Presses / 2f) * .5f, 7, .12f);
            EsArt.CrossSection(a, cx - 12, cy + 12, 56, s, Mathf.Clamp01(s.Presses / 2f) * .5f, 3);
        }
    }

    // ====================================================================== 1. 찬물부터 삶아 끓고 10분
    internal sealed class EsBoilGame : EsGame
    {
        private enum Phase { Eggs, Heat, Boil }
        private static readonly Vector2 PotC = new Vector2(132, 94), PlateAt = new Vector2(266, 138), ClockAt = new Vector2(40, 78);
        private const float Rx = 36, Ry = 14, Depth = 22;
        private Phase phase;
        private int eggs;
        private float act, heat, minutes, fly;

        public EsBoilGame(KitchenContext k, EsState s) : base(k, s)
        {
            S.Reset();
        }

        private float SurfaceY => PotC.y + 1 + .2f * Depth * .45f;

        public override void Update(float dt, bool active)
        {
            idle += dt;
            act = Mathf.Max(0, act - dt);
            if (fly > 0)
            {
                fly = Mathf.Min(1, fly + dt * 2.4f);
                if (fly >= 1)
                {
                    fly = 0;
                    S.Eggs = eggs;
                    K.Play(Sfx.Plop);
                    Commit();
                }

                return;
            }

            if (Done || !active)
                return;
            switch (phase)
            {
                case Phase.Eggs:
                    if (Settled(eggs, 1.9f))
                        phase = Phase.Heat;
                    break;
                case Phase.Heat:
                    heat = Mathf.Min(1.5f, heat + dt * .14f);
                    S.Heat = heat;
                    Commit();
                    if (heat >= 1.5f)
                        Submit();
                    break;
                default:
                    minutes = Mathf.Min(16, minutes + dt * 1.2f);
                    S.BoilMin = minutes;
                    Commit();
                    if (minutes >= 16)
                        Submit();
                    break;
            }
        }

        public override void Down(Vector2 p) => Submit();

        public override void Submit()
        {
            if (Done || fly > 0 || act > .1f)
                return;
            idle = 0;
            switch (phase)
            {
                case Phase.Eggs:
                    if (eggs >= 3)
                        return;
                    eggs++;
                    fly = .01f;
                    act = .3f;
                    break;
                case Phase.Heat:
                    phase = Phase.Boil;
                    K.Play(Sfx.Tick);
                    break;
                default:
                    End();
                    break;
            }
        }

        private void End()
        {
            int e = Band(eggs, 2, 2, 1, 3, 60, 30), h = Band(heat, 1, 1.25f, .8f, 1.4f, 70, 40), m = Band(minutes, 9.5f, 11, 8, 12.5f, 65, 35);
            int score = (e + h + m * 2) / 4;
            string note = score >= 90 ? $"찬물부터 끓여 끓은 뒤 {minutes:0.#}분, 노른자까지 촉촉하게 익었어요"
                : h < 100 ? heat < 1 ? "끓기 전에 시간을 재기 시작해 덜 익었어요" : "끓고 한참 지나서야 시간을 재 더 익었어요"
                : m < 100 ? minutes < 9.5f ? "노른자 가운데가 덜 익어 흘러요" : "너무 삶아 노른자가 퍽퍽하고 테두리가 초록빛이에요"
                : eggs < 2 ? "달걀이 1개뿐이에요" : "달걀이 너무 많아요";
            Grade(score, note);
        }

        public override (int, string) Timeout()
        {
            S.Eggs = Mathf.Max(1, eggs);
            S.BoilMin = Mathf.Max(minutes, 6);
            Commit();
            return (phase == Phase.Boil ? 30 : 5, "달걀 2 → 끓으면 누르기 → 10분에 끄기");
        }

        public override void Skip()
        {
            S.Eggs = 2;
            S.Heat = 1.1f;
            S.BoilMin = 10;
        }

        public override string Measure() => phase == Phase.Boil ? $"끓고 {minutes:0.#}분" : phase == Phase.Heat ? $"물 {Mathf.Min(100, 15 + heat * 85):0}℃" : $"달걀 {eggs}개";

        public override void Gauges(List<Gauge> list)
        {
            switch (phase)
            {
                case Phase.Eggs:
                    list.Add(Zone("찬물에 달걀 넣기", eggs, 3, 1.9f, 2.1f, $"{eggs}개", "2개"));
                    break;
                case Phase.Heat:
                    list.Add(Zone("물 끓이기", heat, 1.5f, 1, 1.25f,
                        heat >= 1 ? "보글보글 끓어요!" : heat > .7f ? "작은 기포가 올라와요" : "데워지는 중", "끓기 시작"));
                    break;
                default:
                    list.Add(Zone("끓은 뒤 익히기", minutes, 16, 9.5f, 11,
                        $"{minutes:0.#}분 · " + (minutes > 11 ? "퍽퍽해져요" : minutes >= 9.5f ? "촉촉하게 완숙!" : minutes > 6 ? "노른자가 아직 말랑" : "흰자만 익었어요"), "10분"));
                    break;
            }
        }

        public override Callout? Shout =>
            phase == Phase.Heat && heat >= 1 && heat <= 1.25f ? new Callout("끓어요!", "#a8dcb0")
            : phase == Phase.Boil && minutes >= 9.5f && minutes <= 11 ? new Callout("불 끄기!", "#a8dcb0") : (Callout?)null;

        public override void Art(PixelCanvas a)
        {
            bool fire = phase != Phase.Eggs;
            PuddingArt.Burner(a, PotC.x, PotC.y + 10, Rx - 8, Ry - 4, fire, K.Time);
            float boil = phase == Phase.Boil ? .9f : phase == Phase.Heat ? Mathf.Clamp01((heat - .6f) / .4f) * .9f : 0;
            PuddingArt.Saucepan(a, PotC.x, PotC.y, Rx, Ry, Depth, EsArt.WaterC, .8f, boil, K.Time);
            // The eggs lie on the bottom, seen through the water; boiling rocks them.
            for (int i = 0; i < S.Eggs; i++)
            {
                float rock = boil > .5f ? Mathf.Sin(K.Time * 7 + i * 2) * .8f : 0;
                MashArt.Egg(a, PotC.x - 10 + i * 20 + rock, SurfaceY + 3, 9, 6.5f, 0, 0, i);
            }

            if (S.Eggs > 0)
                a.Ellipse(PotC.x, SurfaceY + 3, Rx - 6, 5, WithAlpha(EsArt.WaterC, .4f));
            if (boil > .3f)
                JokbalTacoArt.Steam(a, PotC.x - 14, PotC.y - 18, 40, boil, K.Time);
            EggplantArt.Plate(a, PlateAt.x, PlateAt.y, 26, 10);
            for (int i = eggs; i < 3; i++)
                if (i < 2)
                    MashArt.Egg(a, PlateAt.x - 8 + i * 16, PlateAt.y - 4, 8, 6, 0, 0, i);
            KimchiJeonArt.Knob(a, 34, 150, fire ? 2 : 0);
            if (phase == Phase.Boil)
                TacoGame.Clock(a, ClockAt.x, ClockAt.y, minutes);
        }

        public override void ArtTop(PixelCanvas a)
        {
            if (Done)
                return;
            if (fly > 0)
            {
                int i = eggs - 1;
                Vector2 from = PlateAt + new Vector2(-8 + i * 16, -4), to = new Vector2(PotC.x - 10 + i * 20, SurfaceY + 3);
                Vector2 p = Vector2.Lerp(from, to, fly) + new Vector2(0, -Mathf.Sin(fly * Mathf.PI) * 24);
                MashArt.Egg(a, p.x, p.y, 8, 6, 0, 0, i);
                return;
            }

            if (phase == Phase.Eggs && eggs < 2)
                Arrow(a, PlateAt.x, PlateAt.y - 14);
            else if (phase == Phase.Boil && minutes >= 9.5f)
                Arrow(a, 34, 136);
        }
    }

    // ====================================================================== 2. 찬물에 식혀 껍질 벗기기
    internal sealed class EsPeelGame : EsGame
    {
        private enum Phase { Move, Cool, Peel }
        private static readonly Vector2 BowlC = new Vector2(136, 106), PotAt = new Vector2(262, 92);
        private Phase phase;
        private int peel;
        private float move, cool, act, wait;

        public EsPeelGame(KitchenContext k, EsState s) : base(k, s)
        {
            S.Cool = 0;
            S.Peeled = 0;
        }

        public override void Update(float dt, bool active)
        {
            idle += dt;
            act = Mathf.Max(0, act - dt);
            wait = Mathf.Max(0, wait - dt);
            if (move > 0 && move < 1)
            {
                move = Mathf.Min(1, move + dt * 1.6f);
                if (move >= 1)
                {
                    phase = Phase.Cool;
                    K.Play(Sfx.Plop);
                    Drops(BowlC.x, BowlC.y - 4);
                }

                return;
            }

            if (Done || !active || wait > 0)
                return;
            if (phase == Phase.Cool)
            {
                cool = Mathf.Min(1.6f, cool + dt * .13f);
                S.Cool = cool;
                Commit();
                if (cool >= 1.6f)
                    Submit();
            }
            else if (phase == Phase.Peel && Settled(peel, 7.9f))
                End();
        }

        private void Drops(float x, float y)
        {
            for (int i = 0; i < 10; i++)
                K.Parts.Emit(x + (R - .5f) * 20, y, (R - .5f) * 30, -30 - R * 30, EsArt.WaterC, .6f, 300, 1, y + 4, true);
        }

        public override void Down(Vector2 p) => Submit();

        public override void Submit()
        {
            if (Done || wait > 0 || act > .1f || move > 0 && move < 1)
                return;
            idle = 0;
            switch (phase)
            {
                case Phase.Move:
                    move = .01f;
                    K.Play(Sfx.Pour);
                    return;
                case Phase.Cool:
                    phase = Phase.Peel;
                    wait = .5f;
                    K.Play(Sfx.Tick);
                    return;
                default:
                    if (peel >= 8)
                        return;
                    peel++;
                    S.Peeled = peel;
                    act = .35f;
                    K.Play(peel % 4 == 1 ? Sfx.Tap : Sfx.Peel);
                    Vector2 egg = EggAt(peel <= 4 ? 0 : 1);
                    Toss(egg + new Vector2(0, -6), egg + new Vector2(0, 18), MashArt.ShellC, 6, 40);
                    break;
            }

            Commit();
        }

        private static Vector2 EggAt(int i) => new Vector2(i == 0 ? 112 : 190, 106);

        private void End()
        {
            int c = Band(cool, .9f, 1.3f, .6f, 1.5f, 60, 30), p = peel >= 8 ? 100 : 40;
            int score = (c * 2 + p) / 3;
            string note = score >= 90 ? "찬물에 충분히 식혀 껍질이 매끈하게 벗겨졌어요"
                : c < 100 ? cool < .9f ? "덜 식어 뜨겁고 흰자가 껍질에 붙어 뜯겼어요" : "너무 오래 담가 노른자까지 차가워졌어요"
                : "껍질이 남았어요";
            Grade(score, note);
        }

        public override (int, string) Timeout()
        {
            S.Cool = Mathf.Max(cool, .5f);
            Commit();
            return (phase == Phase.Peel ? 40 + peel * 5 : 10, "옮기기 → 식으면 누르기 → 달걀마다 4번");
        }

        public override void Skip()
        {
            S.Cool = 1;
            S.Peeled = 8;
        }

        public override string Measure() => phase == Phase.Peel ? $"껍질 {peel}/8" : $"찬물 {cool * 5:0.#}분";

        public override void Gauges(List<Gauge> list)
        {
            switch (phase)
            {
                case Phase.Move:
                    list.Add(Plain("찬물에 옮기기", move, move > 0 ? "옮기는 중" : "옮기기"));
                    break;
                case Phase.Cool:
                    list.Add(Zone("찬물에 식히기", cool, 1.6f, .9f, 1.3f,
                        $"{cool * 5:0.#}분 · " + (cool > 1.3f ? "차가워요" : cool >= .9f ? "만질 만해요!" : "아직 뜨거워요"), "5분쯤"));
                    break;
                default:
                    list.Add(Zone("톡 깨고 벗기기", peel, 10, 7.9f, 8.1f, $"{peel}/8", "달걀마다 4번"));
                    break;
            }
        }

        public override Callout? Shout => phase == Phase.Cool && cool >= .9f && cool <= 1.3f ? new Callout("벗기기!", "#a8dcb0") : (Callout?)null;

        public override void Art(PixelCanvas a)
        {
            if (phase == Phase.Peel)
            {
                Board(a);
                for (int i = 0; i < 2; i++)
                {
                    int n = Mathf.Clamp(peel - i * 4, 0, 4);
                    Vector2 p = EggAt(i);
                    MashArt.Egg(a, p.x, p.y, 17, 12.5f, n > 0 ? 1 : 0, n <= 1 ? 0 : (n - 1) / 3f, i * 3, 1);
                    // Broken shell beside it.
                    for (int k = 0; k < n * 3; k++)
                        MashArt.Shell(a, p.x - 20 + Hash(k, i) * 40, p.y + 15 + Hash(i + 3, k) * 8, k + i * 9);
                }

                return;
            }

            SteelBowl(a, BowlC.x, BowlC.y, 56, 19, 24, c =>
            {
                c.Ellipse(BowlC.x, BowlC.y + 2, 50, 15, Hex("#b8d4dc"));
                c.Ellipse(BowlC.x - 6, BowlC.y, 40, 10, Hex("#cfe4ea"));
                if (phase == Phase.Cool)
                    for (int i = 0; i < 2; i++)
                        MashArt.Egg(c, BowlC.x - 14 + i * 26, BowlC.y + 3, 10, 7, 0, 0, i);
                c.Ellipse(BowlC.x, BowlC.y + 6, 44, 6, Hex("#cfe4ea", .35f));
            });
            if (phase == Phase.Cool)
                JokbalTacoArt.Steam(a, BowlC.x - 24, BowlC.y - 22, 48, Mathf.Clamp01(1 - cool), K.Time);
            if (move <= 0)
            {
                PuddingArt.Saucepan(a, PotAt.x, PotAt.y, 26, 11, 16, EsArt.WaterC, .7f, 0, K.Time);
                for (int i = 0; i < 2; i++)
                    MashArt.Egg(a, PotAt.x - 7 + i * 14, PotAt.y + 3, 7, 5, 0, 0, i);
                JokbalTacoArt.Steam(a, PotAt.x - 12, PotAt.y - 16, 24, .7f, K.Time);
            }
        }

        public override void ArtTop(PixelCanvas a)
        {
            if (Done)
                return;
            if (move > 0 && move < 1)
            {
                for (int i = 0; i < 2; i++)
                {
                    Vector2 p = Vector2.Lerp(PotAt + new Vector2(-7 + i * 14, 0), BowlC + new Vector2(-14 + i * 26, 3), move) +
                                new Vector2(0, -Mathf.Sin(move * Mathf.PI) * 26);
                    MashArt.Egg(a, p.x, p.y, 9, 6.5f, 0, 0, i);
                }

                return;
            }

            if (phase == Phase.Move)
                Arrow(a, PotAt.x, PotAt.y - 20);
            else if (phase == Phase.Peel && peel < 8 && wait <= 0)
            {
                Vector2 p = EggAt(peel < 4 ? 0 : 1);
                float t = act > 0 ? 1 - act / .35f : 0;
                a.Blit(HandDown, p.x + 6, p.y - 34 + Mathf.Sin(t * Mathf.PI) * 5);
            }
        }
    }

    // ====================================================================== 3. 포크로 으깨기
    internal sealed class EsMashGame : EsGame
    {
        private static readonly Vector2 BowlC = new Vector2(150, 104);
        private int taps;
        private float act;

        public EsMashGame(KitchenContext k, EsState s) : base(k, s)
        {
            S.MashTaps = 0;
        }

        public override void Update(float dt, bool active)
        {
            idle += dt;
            act = Mathf.Max(0, act - dt);
            if (Done || !active)
                return;
            if (Settled(taps, 4.9f))
                End();
        }

        public override void Down(Vector2 p) => Submit();

        public override void Submit()
        {
            if (Done || act > .1f || taps >= 14)
                return;
            idle = 0;
            taps++;
            S.MashTaps = taps;
            act = .32f;
            K.Play(Sfx.Stamp);
            Commit();
        }

        private void End()
        {
            int score = Band(taps, 5, 8, 3, 10, 65, 35);
            Grade(score, score >= 90 ? $"{taps}번, 노른자는 부서지고 흰자는 작은 조각으로 남았어요"
                : taps < 5 ? "흰자가 큼직하게 남아 빵에서 미끄러져요" : "너무 으깨 흰자 씹는 맛이 없어요");
        }

        public override (int, string) Timeout()
        {
            Commit();
            return (taps * 10, "5~8번 으깨기");
        }

        public override void Skip() => S.MashTaps = 6;

        public override string Measure() => $"{taps}번 으깸";

        public override void Gauges(List<Gauge> list) =>
            list.Add(Zone("포크로 으깨기", taps, 14, 5, 8,
                taps > 8 ? "곱게 풀처럼" : taps >= 5 ? "흰자가 톡톡!" : taps > 0 ? "흰자가 커요" : "통째로", "흰자 작은 조각"));

        public override void Art(PixelCanvas a)
        {
            SteelBowl(a, BowlC.x, BowlC.y, 56, 19, 24, c =>
            {
                if (taps == 0)
                {
                    // Two peeled eggs, halved, yolks up.
                    for (int i = 0; i < 2; i++)
                    {
                        MashArt.Egg(c, BowlC.x - 14 + i * 28, BowlC.y + 3, 12, 8.5f, 0, 1, i);
                        c.Ellipse(BowlC.x - 14 + i * 28, BowlC.y + 2, 5.5f, 4, KitchenArt.Out);
                        c.Ellipse(BowlC.x - 14 + i * 28, BowlC.y + 2, 4.5f, 3.2f, S.Yolk);
                        c.FillRect(BowlC.x - 16 + i * 28, BowlC.y, 2, 1, Hex("#fff0a0"));
                    }
                }
                else
                    MashArt.Mash(c, BowlC.x, BowlC.y + 3, 42, 12, S.Yolk, MashArt.WhiteC, taps / 6.5f, 16, 7, MashArt.WhiteC);
            });
        }

        public override void ArtTop(PixelCanvas a)
        {
            if (Done || taps >= 14)
                return;
            float t = act > 0 ? 1 - act / .32f : 0;
            float ang = taps * 2.3f + .5f;
            MashArt.Fork(a, BowlC.x + Mathf.Cos(ang) * 22, BowlC.y + 2 + Mathf.Sin(ang) * 5 - 8 + Mathf.Sin(t * Mathf.PI) * 7);
        }
    }

    // ====================================================================== 4. 마요 · 우유 · 소금 · 후추 섞기
    internal sealed class EsSeasonGame : EsGame
    {
        private enum Phase { Mayo, Milk, Salt, Pepper, Stir }
        private static readonly Vector2 BowlC = new Vector2(132, 104), MayoAt = new Vector2(262, 80), MilkAt = new Vector2(298, 80), SaltAt = new Vector2(262, 136),
            PepperAt = new Vector2(298, 130);
        private Phase phase;
        private int mayo, milk, salt, pepper, stirs;
        private float act, wait;

        public EsSeasonGame(KitchenContext k, EsState s) : base(k, s)
        {
            S.Mayo = S.Milk = S.Salt = S.Pepper = S.Stirs = 0;
        }

        private static readonly float[] Lows = { 2.9f, .9f, 1.9f, 1.9f, 3.9f };

        private int Count => phase switch { Phase.Mayo => mayo, Phase.Milk => milk, Phase.Salt => salt, Phase.Pepper => pepper, _ => stirs };

        public override void Update(float dt, bool active)
        {
            idle += dt;
            act = Mathf.Max(0, act - dt);
            wait = Mathf.Max(0, wait - dt);
            if (Done || !active || wait > 0)
                return;
            if (!Settled(Count, Lows[(int)phase]))
                return;
            if (phase == Phase.Stir)
                End();
            else
            {
                phase++;
                wait = .45f;
            }
        }

        public override void Down(Vector2 p) => Submit();

        public override void Submit()
        {
            if (Done || wait > 0 || act > .1f)
                return;
            idle = 0;
            switch (phase)
            {
                case Phase.Mayo:
                    if (mayo >= 6)
                        return;
                    S.Mayo = ++mayo;
                    act = .45f;
                    K.Play(Sfx.Plop);
                    break;
                case Phase.Milk:
                    if (milk >= 3)
                        return;
                    S.Milk = ++milk;
                    act = .45f;
                    K.Play(Sfx.Drip);
                    break;
                case Phase.Salt:
                    if (salt >= 5)
                        return;
                    S.Salt = ++salt;
                    act = .35f;
                    K.Play(Sfx.Salt);
                    Toss(new Vector2(BowlC.x + 10, BowlC.y - 30), BowlC, Hex("#ffffff"), 8, 30);
                    break;
                case Phase.Pepper:
                    if (pepper >= 6)
                        return;
                    S.Pepper = ++pepper;
                    act = .35f;
                    K.Play(Sfx.Salt);
                    Toss(new Vector2(BowlC.x + 6, BowlC.y - 34), BowlC, MashArt.PepperC, 8, 22);
                    break;
                default:
                    if (stirs >= 12)
                        return;
                    S.Stirs = ++stirs;
                    act = .4f;
                    K.Play(Sfx.Stir);
                    break;
            }

            Commit();
        }

        private void End()
        {
            int m = Band(mayo, 2.9f, 3.1f, 1.9f, 4.1f, 65, 35), mi = Band(milk, .9f, 1.1f, -.1f, 2.1f, 80, 50), sa = Band(salt, 1.9f, 2.1f, .9f, 3.1f, 70, 40),
                p = Band(pepper, 2, 3, 1, 4, 75, 45), st = Band(stirs, 4, 6, 2, 8, 70, 40);
            int score = (m * 2 + mi + sa + p + st * 2) / 7;
            string note = score >= 90 ? $"마요 1.5큰술, 우유 1작은술, 소금 2꼬집, 후추 {pepper}번을 {stirs}번 섞어 촉촉해요"
                : m < 100 ? mayo < 3 ? "마요가 적어 퍽퍽해요" : "마요가 많아 질척하고 느끼해요"
                : st < 100 ? stirs < 4 ? "덜 섞여 마요가 뭉쳐 있어요" : "너무 섞어 흰자가 다 부서졌어요"
                : sa < 100 ? salt < 2 ? "간이 약해요" : "짜요" : mi < 100 ? "우유가 많아 묽어요" : pepper < 2 ? "후추 향이 거의 안 나요" : "후추가 많아 매워요";
            Grade(score, note);
        }

        public override (int, string) Timeout()
        {
            Commit();
            return ((int)phase * 15, "마요 3 → 우유 1 → 소금 2 → 후추 2~3 → 4~6번 섞기");
        }

        public override void Skip()
        {
            S.Mayo = 3;
            S.Milk = 1;
            S.Salt = 2;
            S.Pepper = 2;
            S.Stirs = 5;
        }

        public override string Measure() => $"마요 {mayo * .5f:0.#}큰술 · 우유 {milk} · 소금 {salt} · 후추 {pepper} · {stirs}번 섞음";

        public override void Gauges(List<Gauge> list)
        {
            switch (phase)
            {
                case Phase.Mayo:
                    list.Add(Zone("마요네즈", mayo, 6, 2.9f, 3.1f, $"{mayo * .5f:0.#}큰술", "1.5큰술"));
                    break;
                case Phase.Milk:
                    list.Add(Zone("우유", milk, 3, .9f, 1.1f, $"{milk}작은술", "1작은술"));
                    break;
                case Phase.Salt:
                    list.Add(Zone("소금", salt, 5, 1.9f, 2.1f, $"{salt}꼬집", "2꼬집"));
                    break;
                case Phase.Pepper:
                    list.Add(Zone("후추 약간", pepper, 6, 2, 3, $"{pepper}번", "2~3번"));
                    break;
                default:
                    list.Add(Zone("골고루 섞기", stirs, 12, 4, 6, $"{stirs}번", "4~6번"));
                    break;
            }
        }

        public override void Art(PixelCanvas a)
        {
            float mixed = Mathf.Clamp01(stirs / 5f);
            SteelBowl(a, BowlC.x, BowlC.y, 56, 19, 24, c =>
            {
                MashArt.Mash(c, BowlC.x, BowlC.y + 3, 42, 12, S.Filling, MashArt.WhiteC, S.Mash + mixed * .2f, 16, 7, MashArt.WhiteC, mayo > 0 ? .5f : 0);
                for (int i = 0; i < mayo && mixed < .95f; i++)
                    MashArt.Mayo(c, BowlC.x - 14 + i * 6, BowlC.y - 1 + (i % 2) * 4, (1 - mixed) * .9f);
                if (milk > 0 && mixed < .6f)
                    c.Ellipse(BowlC.x + 16, BowlC.y + 3, 5, 2, Hex("#fbf8f0", .8f));
                for (int i = 0; i < pepper * 8; i++)
                {
                    Vector2 from = BowlC + new Vector2((Hash(i, 3) - .5f) * 14, (Hash(5, i) - .5f) * 6);
                    Vector2 to = BowlC + new Vector2((Hash(i, 7) - .5f) * 70, 3 + (Hash(9, i) - .5f) * 18);
                    Vector2 p = Vector2.Lerp(from, to, mixed);
                    c.FillRect(Mathf.Round(p.x), Mathf.Round(p.y), 1, 1, MashArt.PepperC);
                }
            });
            SteelBowl(a, MayoAt.x, MayoAt.y, 16, 7, 9, c =>
            {
                if (mayo < 5)
                    MashArt.Mayo(c, MayoAt.x, MayoAt.y, 1.8f - mayo * .25f);
            });
            a.Blit(EggplantArt.Cup(milk > 0 ? .15f : .5f, true), MilkAt.x - 8, MilkAt.y - 10);
            JokbalArt.SaltDish(a, SaltAt.x, SaltAt.y, salt < 4);
            if (!(phase == Phase.Pepper && act > 0))
                a.Blit(PulledPorkArt.Jar(MashArt.PepperC, Hex("#3a3a44")), PepperAt.x - 7, PepperAt.y - 10);
        }

        public override void ArtTop(PixelCanvas a)
        {
            if (Done || wait > 0)
                return;
            float dur = phase == Phase.Salt || phase == Phase.Pepper ? .35f : phase == Phase.Stir ? .4f : .45f, t = act > 0 ? 1 - act / dur : 0;
            switch (phase)
            {
                case Phase.Mayo:
                case Phase.Milk:
                    Vector2 from = phase == Phase.Mayo ? MayoAt : MilkAt;
                    if (act > 0)
                    {
                        Vector2 p = Vector2.Lerp(from, BowlC + new Vector2(-4, -14), t) + new Vector2(0, -Mathf.Sin(t * Mathf.PI) * 16);
                        DongpoArt.Spoon(a, p.x, p.y, phase == Phase.Mayo ? MashArt.MayoC : PuddingArt.MilkC, t > .8f ? 1 : 0);
                    }
                    else
                        Arrow(a, from.x, from.y - 14);

                    break;
                case Phase.Salt:
                    if (act > 0)
                        a.Blit(HandDown, BowlC.x + 4, BowlC.y - 44 + t * 4);
                    else
                        Arrow(a, SaltAt.x, SaltAt.y - 12);
                    break;
                case Phase.Pepper:
                    if (act > 0)
                        a.BlitRotated(PulledPorkArt.Jar(MashArt.PepperC, Hex("#3a3a44")), BowlC.x + 6, BowlC.y - 44 + Mathf.Sin(t * Mathf.PI * 2) * 4, 2.6f, 7, 10);
                    else
                        Arrow(a, PepperAt.x, PepperAt.y - 16);
                    break;
                default:
                    if (stirs >= 12)
                        return;
                    float ang = stirs * 2.1f + t * Mathf.PI * 2;
                    GangDoenjangArt.WoodSpoon(a, BowlC.x + Mathf.Cos(ang) * 20, BowlC.y + Mathf.Sin(ang) * 5, Mathf.Cos(ang));
                    break;
            }
        }
    }

    // ====================================================================== 5. 버터 아주 얇게 (Hold)
    internal sealed class EsButterGame : EsGame
    {
        public static readonly Vector2 SliceA = new Vector2(64, 72), SliceB = new Vector2(160, 72);
        public const float W = 76, H = 72;
        private bool holding;
        private float butter;

        public EsButterGame(KitchenContext k, EsState s) : base(k, s)
        {
            S.Butter = 0;
        }

        public override void Update(float dt, bool active)
        {
            if (Done || !active)
                return;
            if (holding)
            {
                idle = 0;
                butter = Mathf.Min(1.6f, butter + dt * .15f);
                S.Butter = butter;
                if (R < dt * 5)
                    K.Play(Sfx.Grate);
                Commit();
            }
            else
                idle += dt;

            if (!holding && butter > .3f && idle > 1.1f)
                End();
        }

        public override void Down(Vector2 p)
        {
            if (!Done)
                holding = true;
        }

        public override void Up(Vector2 p) => holding = false;

        public override void Submit()
        {
            if (holding)
                Up(Ptr);
            else
                Down(Ptr);
        }

        private void End()
        {
            int score = Band(butter, .9f, 1.1f, .7f, 1.3f, 65, 35);
            Grade(score, score >= 90 ? "버터 5g을 두 장 끝까지 아주 얇게 폈어요"
                : butter < .9f ? "버터가 덩어리로 남아 한쪽만 느끼해요" : "너무 오래 문질러 빵 표면이 뜯겼어요");
        }

        public override (int, string) Timeout()
        {
            S.Butter = Mathf.Max(butter, .5f);
            Commit();
            return (butter > .5f ? 40 : 10, "누르고 펴 바르기 → 얇게 다 퍼지면 떼기");
        }

        public override void Skip() => S.Butter = 1;

        public override string Measure() => $"버터 {Mathf.Min(1, butter) * 100:0}% 폄";

        public override void Gauges(List<Gauge> list) =>
            list.Add(Zone("버터 얇게 펴 바르기", butter, 1.6f, .9f, 1.1f,
                butter > 1.1f ? "빵이 뜯겨요" : butter >= .9f ? "얇게 다 폈어요!" : butter > .4f ? "덩어리가 남았어요" : "가운데만", "아주 얇게"));

        public override Callout? Shout => holding && butter >= .9f && butter <= 1.1f ? new Callout("떼기!", "#a8dcb0") : (Callout?)null;

        public override void Art(PixelCanvas a)
        {
            Board(a);
            EsArt.BreadTop(a, SliceA.x, SliceA.y, W, H, butter, 1, butter <= 0);
            EsArt.BreadTop(a, SliceB.x, SliceB.y, W, H, butter, 5, butter <= 0);
        }

        public override void ArtTop(PixelCanvas a)
        {
            if (Done)
                return;
            if (holding)
            {
                // Long strokes, back and forth across one slice then the other.
                float t = K.Time * 1.6f;
                bool second = Mathf.FloorToInt(t) % 2 == 1;
                Vector2 o = second ? SliceB : SliceA;
                float sweep = Mathf.Sin(K.Time * 9) * .5f + .5f;
                EsArt.ButterKnife(a, o.x + 10 + sweep * (W - 30), o.y + 20 + (t % 1) * (H - 30), butter < .9f);
            }
            else if (butter <= 0)
                Arrow(a, SliceA.x + W / 2, SliceA.y + H / 2 - 8);
        }
    }

    // ====================================================================== 6. 두툼하게 올려 덮기
    internal sealed class EsFillGame : EsGame
    {
        private static readonly Vector2 SliceA = EsButterGame.SliceA, SliceB = EsButterGame.SliceB, BowlC = new Vector2(274, 140);
        private const float W = EsButterGame.W, H = EsButterGame.H;
        private bool coverPhase;
        private int scoops;
        private float act, wait, cover;

        public EsFillGame(KitchenContext k, EsState s) : base(k, s)
        {
            S.Scoops = 0;
            S.Covered = false;
        }

        public override void Update(float dt, bool active)
        {
            idle += dt;
            act = Mathf.Max(0, act - dt);
            wait = Mathf.Max(0, wait - dt);
            if (cover > 0)
            {
                cover = Mathf.Min(1, cover + dt * 1.4f);
                if (cover >= 1 && !S.Covered)
                {
                    S.Covered = true;
                    K.Play(Sfx.Flip);
                    Commit();
                }

                if (cover >= 1 && idle > .6f)
                    End();
                return;
            }

            if (Done || !active || wait > 0)
                return;
            if (!coverPhase && Settled(scoops, 2.9f))
            {
                coverPhase = true;
                wait = .4f;
            }
        }

        public override void Down(Vector2 p) => Submit();

        public override void Submit()
        {
            if (Done || wait > 0 || act > .1f || cover > 0)
                return;
            idle = 0;
            if (coverPhase)
            {
                cover = .01f;
                return;
            }

            if (scoops >= 5)
                return;
            S.Scoops = ++scoops;
            act = .45f;
            K.Play(Sfx.Plop);
            Commit();
        }

        private void End()
        {
            int score = Band(scoops, 2.9f, 3.1f, 1.9f, 4.1f, 65, 35);
            Grade(score, score >= 90 ? "달걀 샐러드 3숟가락을 두툼하게 올리고 덮었어요"
                : scoops < 3 ? "속이 얇아 단면이 납작해요" : "너무 많이 올려 자를 때 흘러나와요");
        }

        public override (int, string) Timeout()
        {
            S.Covered = true;
            Commit();
            return (scoops * 20, "3숟가락 → 덮기");
        }

        public override void Skip()
        {
            S.Scoops = 3;
            S.Covered = true;
        }

        public override string Measure() => coverPhase ? "식빵 덮기" : $"{scoops}숟가락";

        public override void Gauges(List<Gauge> list)
        {
            if (!coverPhase)
                list.Add(Zone("두툼하게 올리기", scoops, 5, 2.9f, 3.1f, $"{scoops}숟가락", "3숟가락"));
            else
                list.Add(Plain("나머지 식빵 덮기", cover, cover > 0 ? "덮는 중" : "덮기"));
        }

        public override void Art(PixelCanvas a)
        {
            Board(a);
            EsArt.BreadTop(a, SliceA.x, SliceA.y, W, H, 1, 1);
            float shown = scoops - (act > .15f ? 1 : 0);
            if (shown > 0)
                EsArt.FillingTop(a, SliceA.x + W / 2, SliceA.y + H / 2 + 4, 14 + shown * 7, 11 + shown * 5.5f, S, 5);
            if (cover <= 0)
                EsArt.BreadTop(a, SliceB.x, SliceB.y, W, H, 1, 5);
            else if (cover >= 1)
            {
                // The top slice on, the filling just showing at the edges.
                EsArt.BreadTop(a, SliceA.x, SliceA.y, W, H, 0, 9);
                for (int i = 0; i < 10; i++)
                    MashArt.Chunk(a, SliceA.x + 6 + i * (W - 12) / 9f, SliceA.y + H - 1 + Hash(i, 3) * 2, 3, S.Filling, i);
            }
            SteelBowl(a, BowlC.x, BowlC.y, 26, 9, 12,
                c => MashArt.Mash(c, BowlC.x, BowlC.y + 1, 19, 5, S.Filling, MashArt.WhiteC, S.Mash, 6, 7, MashArt.WhiteC));
        }

        public override void ArtTop(PixelCanvas a)
        {
            if (Done)
                return;
            if (cover > 0)
            {
                // Flipped over like a page, butter side down, onto the filling.
                float t = Mathf.SmoothStep(0, 1, cover);
                float x = Mathf.Lerp(SliceB.x, SliceA.x, t), w = W * Mathf.Abs(Mathf.Cos(t * Mathf.PI));
                if (w > 2)
                {
                    bool back = t > .5f;
                    float lift = Mathf.Sin(t * Mathf.PI) * 14;
                    EsArt.BreadTop(a, x + (W - w) / 2, SliceA.y - lift, w, H, back ? 0 : 1, back ? 9 : 5);
                }

                return;
            }

            if (wait > 0)
                return;
            if (act > 0)
            {
                float t = 1 - act / .45f;
                Vector2 p = Vector2.Lerp(BowlC + new Vector2(0, -6), new Vector2(SliceA.x + W / 2, SliceA.y + H / 2 - 4), t) + new Vector2(0, -Mathf.Sin(t * Mathf.PI) * 24);
                DongpoArt.Spoon(a, p.x, p.y, S.Filling, t > .85f ? 1 : 0);
            }
            else if (coverPhase)
                Arrow(a, SliceB.x + W / 2, SliceB.y + 10);
            else if (scoops < 3)
                Arrow(a, BowlC.x, BowlC.y - 14);
        }
    }

    // ====================================================================== 7. 가볍게 눌러 반으로 자르기
    internal sealed class EsCutGame : EsGame
    {
        private static readonly Vector2 At = new Vector2(150, 132);
        private const float SW = 110;
        private bool cutPhase;
        private int presses, cuts;
        private float act, wait, open;

        public EsCutGame(KitchenContext k, EsState s) : base(k, s)
        {
            S.Presses = S.Cuts = 0;
        }

        private float Squash => Mathf.Clamp01(presses / 2f) * .5f + Mathf.Max(0, presses - 2) * .25f;

        public override void Update(float dt, bool active)
        {
            idle += dt;
            act = Mathf.Max(0, act - dt);
            wait = Mathf.Max(0, wait - dt);
            if (cuts > 0)
            {
                open = Mathf.Min(1, open + dt * 1.2f);
                if (open >= 1 && idle > 1)
                    End();
                return;
            }

            if (Done || !active || wait > 0)
                return;
            if (!cutPhase && Settled(presses, .9f))
            {
                cutPhase = true;
                wait = .45f;
            }
        }

        public override void Down(Vector2 p) => Submit();

        public override void Submit()
        {
            if (Done || wait > 0 || act > .1f || cuts > 0)
                return;
            idle = 0;
            if (!cutPhase)
            {
                if (presses >= 5)
                    return;
                S.Presses = ++presses;
                act = .45f;
                K.Play(Sfx.Tap);
            }
            else
            {
                S.Cuts = cuts = 1;
                act = .4f;
                K.Play(Sfx.Stamp);
            }

            Commit();
        }

        private void End()
        {
            int score = Band(presses, 1, 2, 0, 3, 60, 30);
            Grade(score, score >= 90 ? "가볍게 눌러 빵과 속이 붙고, 반으로 잘라 도톰한 노란 단면이 나왔어요"
                : presses < 1 ? "누르지 않아 자를 때 빵이 밀려요" : "세게 눌러 속이 옆으로 밀려 나왔어요");
        }

        public override (int, string) Timeout()
        {
            S.Cuts = 1;
            Commit();
            return (cutPhase ? 40 : 10, "1~2번 누르기 → 자르기");
        }

        public override void Skip()
        {
            S.Presses = 1;
            S.Cuts = 1;
        }

        public override string Measure() => cutPhase ? (cuts > 0 ? "반으로 잘랐어요" : "자르기") : $"{presses}번 누름";

        public override void Gauges(List<Gauge> list)
        {
            if (!cutPhase)
                list.Add(Zone("가볍게 누르기", presses, 5, .9f, 2.1f, $"{presses}번", "1~2번"));
            else
                list.Add(Zone("반으로 자르기", cuts, 2, .9f, 1.1f, cuts > 0 ? "잘랐어요" : "한 번에", "1번"));
        }

        public override void Art(PixelCanvas a)
        {
            Board(a);
            float press = act > 0 && !cutPhase ? Mathf.Sin((1 - act / .45f) * Mathf.PI) * .25f : 0;
            float sq = Mathf.Min(1, Squash + press);
            if (cuts == 0 || open < .45f)
                EsArt.Side(a, At.x, At.y, SW, S, sq, cuts > 0 ? open * 12 : 0, cuts > 0 ? 0 : -1);
            else
            {
                // The halves turned to show the cut face.
                float t = Mathf.Clamp01((open - .45f) / .55f);
                EsArt.CrossSection(a, At.x + 16 + t * 4, At.y - 8, 52, S, sq, 7, .12f);
                EsArt.CrossSection(a, At.x - 14 - t * 4, At.y, 56, S, sq, 3);
            }
        }

        public override void ArtTop(PixelCanvas a)
        {
            if (Done || wait > 0)
                return;
            int fill = Mathf.RoundToInt((4 + Mathf.Min(5, S.Scoops) * 4.2f) * (1 - Squash * .4f));
            float top = At.y - 20 - fill;
            if (!cutPhase)
            {
                float t = act > 0 ? 1 - act / .45f : 0;
                a.Blit(HandDown, At.x - HandDown.W / 2f, top - HandDown.H + 2 + Mathf.Sin(t * Mathf.PI) * 4);
            }
            else if (cuts == 0)
                Knife(a, At.x, top - 2);
            else if (act > 0)
                Knife(a, At.x, top + (1 - act / .4f) * (At.y - top));
        }
    }
}
