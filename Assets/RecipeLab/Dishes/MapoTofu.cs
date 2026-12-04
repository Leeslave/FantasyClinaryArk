using System.Collections.Generic;
using UnityEngine;
using static FantasyClinaryArk.Px;

namespace FantasyClinaryArk
{
    /// <summary>
    /// One A11 마파두부 as it is being made. The source gives 고추기름 2큰술, 생강 1큰술, 마늘 3알, 두반장 1.5큰술, 치킨스톡
    /// 0.5국자, 중약불, and the order. Decided here: 식용유 '넉넉하게' = 4큰술, 대파 '취향껏' = 한 줌, 다진 돼지고기 150g은
    /// 원문 순서에 자리가 없어 향채와 함께 볶기, 볶기는 고기가 하얗게 익고 향이 날 때까지, 두부 1모는 깍둑 썰어 둔 것,
    /// 전분물(선택) 2큰술, 참기름 · 후추는 각각 한 바퀴, 담기는 국자 3번.
    /// </summary>
    internal sealed class MpState
    {
        public MpLook L = Full();
        public System.Action Changed;

        public static MpLook Full() => new MpLook
        {
            Oil = 4, ChiliOil = 2, Pa = 1, Ginger = 1, Garlic = 3, Pork = 1, Fry = .72f, Doban = 1.5f, Stock = .5f, Tofu = 1, Soak = 1, Starch = 2,
            Thick = .9f, Sesame = 1, Pepper = 1
        };

        public void Reset()
        {
            L = new MpLook();
            Changed?.Invoke();
        }

        /// <summary>The result card's one line: the few amounts that make this dish. It has to fit the card (the sim measures it).</summary>
        public string Summary() =>
            $"돼지고기 {L.Pork * 150:0}g · 두반장 {L.Doban:0.#}큰술 · 전분물 {L.Starch:0}큰술";
    }

    internal static class MapoTofu
    {
        public static PotatoKitchen.CustomCourse Course(Recipe recipe)
        {
            var s = new MpState();
            var course = new PotatoKitchen.CustomCourse
            {
                Dish = "마파두부",
                Stage = recipe.Id,
                FinishLabel = "완성된 마파두부 보기",
                GoodLine = "얼얼하고 짭짤한 게 딱이야! 두부에 간이 쏙 배었고 소스가 꾸덕하게 붙어. 밥 한 공기 더!",
                BadLine = "음… 두부가 싱겁거나 부서졌어. 두반장과 육수는 짜다 싶게, 팬은 살살 돌려!",
            };
            s.Changed = () => course.Measure = s.Summary();
            course.Reset = s.Reset;
            course.DrawResult = (art, k) =>
            {
                MpGame.Served(art, s.L, 92, 82, 64, 27, 12, 1, k.Time);
                k.Parts.Draw(art);
            };
            course.Steps = new[]
            {
                new PotatoKitchen.StepDef
                {
                    Name = "식용유 넉넉하게 두르기", Time = 40, Stove = true, Demo = PotatoKitchen.Demo.Hold,
                    Make = k => new MpOilGame(k, s),
                    Desc = "후라이팬에 식용유를 넉넉하게 둘러요. 누르고 있는 동안 부어지고, 4큰술에서 떼요. '넉넉하게'는 원문에 양이 없어 4큰술로 정했어요.",
                    Hint = "누르고 있다가 4큰술에서 떼기", Clue = "원문 1 · 후라이팬에 식용유를 넉넉하게 두릅니다"
                },
                new PotatoKitchen.StepDef
                {
                    Name = "고추기름 2큰술 더하기", Time = 30, Stove = true, Demo = PotatoKitchen.Demo.Tap,
                    Make = k => new MpChiliGame(k, s),
                    Desc = "고추기름 2큰술을 숟가락으로 떠서 더해요. 기름이 붉게 물들어요.",
                    Hint = "1번에 1큰술 · 2큰술", Clue = "원문 2 · 고추기름이 있다면 2큰술 정도를 추가로 넣어줍니다"
                },
                new PotatoKitchen.StepDef
                {
                    Name = "대파 · 생강 · 마늘 · 고기 볶기", Time = 60, Stove = true, Demo = PotatoKitchen.Demo.Tap,
                    Make = k => new MpAromaGame(k, s),
                    Desc = "대파 한 줌, 생강 1큰술, 마늘 3알을 넣고 다진 돼지고기 150g도 함께 넣어 볶아요. 고기가 하얗게 익고 향이 올라오면 눌러요. 대파 양은 원문에 '취향껏'이라 한 줌으로, 돼지고기는 원문 순서에 없어 여기서 함께 볶는 것으로 정했어요.",
                    Hint = "대파 1줌 → 생강 1큰술 → 마늘 3알 → 돼지고기 → 익고 향이 나면 누르기", Clue = "원문 3 · 대파, 생강, 마늘을 넣고 볶아줍니다"
                },
                new PotatoKitchen.StepDef
                {
                    Name = "두반장 1.5큰술 · 스톡 0.5국자", Time = 40, Stove = true, Demo = PotatoKitchen.Demo.Tap,
                    Make = k => new MpDobanGame(k, s),
                    Desc = "두반장 1.5큰술을 넣어 기름에 볶고, 제품 지침대로 희석한 닭육수 50ml를 부어요. 농축액을 반 국자 넣지 않아요. 두부와 섞은 뒤 간을 봐요.",
                    Hint = "1번에 0.5큰술 · 두반장 3번 → 희석 육수 50ml 1번", Clue = "원문 4 · 두반장 1.5큰술, 치킨스톡 0.5국자 · 이게 맞나 싶을 정도로 짜야 함"
                },
                new PotatoKitchen.StepDef
                {
                    Name = "두부 넣고 중약불에 팬 돌리기", Time = 40, Stove = true, Demo = PotatoKitchen.Demo.Hold,
                    Make = k => new MpTofuGame(k, s),
                    Desc = "불을 중약불로 줄이고 깍둑 썬 두부 1모를 넣어요. 누르고 있는 동안 팬을 살살 돌려 간이 배게 하고, 두부가 붉게 물들면 떼요. 너무 오래 돌리면 두부가 부서져요.",
                    Hint = "누르고 있기(두부 넣고 팬 돌리기) → 간이 배면 떼기", Clue = "원문 5 · 두부를 넣고 살살 후라이팬을 돌려가며 간이 배이게 · 중약불"
                },
                new PotatoKitchen.StepDef
                {
                    Name = "전분물로 꾸덕하게", Time = 50, Stove = true, Demo = PotatoKitchen.Demo.Tap,
                    Make = k => new MpStarchGame(k, s),
                    Desc = "선택 전분물은 전분 1큰술과 찬물 1큰술을 섞어요. 다시 저어 조금씩 넣고, 소스가 꾸덕해지면 눌러요. 너무 오래 두면 떡져요.",
                    Hint = "전분물 2큰술 → 꾸덕해지면 누르기", Clue = "원문 6 · (선택) 전분물을 넣어서 꾸덕하게 만들어 줍니다"
                },
                new PotatoKitchen.StepDef
                {
                    Name = "참기름 · 후추 한 바퀴", Time = 40, Stove = true, Demo = PotatoKitchen.Demo.Hold,
                    Make = k => new MpFinishGame(k, s),
                    Desc = "참기름을 누르고 있는 동안 팬 둘레로 한 바퀴 두르고 떼요. 이어서 후추도 누르고 있는 동안 한 바퀴 갈아 뿌려요.",
                    Hint = "참기름 한 바퀴에서 떼기 → 후추 한 바퀴에서 떼기", Clue = "원문 7 · 기호에 맞게 참기름, 후추를 한 바퀴 둘러주고"
                },
                new PotatoKitchen.StepDef
                {
                    Name = "접시에 담기", Time = 40, Demo = PotatoKitchen.Demo.Tap,
                    Make = k => new MpPlateGame(k, s),
                    Desc = "우묵한 접시에 국자로 담아요. 한 접시는 국자 3번으로 정했어요.",
                    Hint = "국자 3번", Clue = "원문 8 · 플레이팅하면 끝!"
                }
            };
            course.Measure = s.Summary();
            return course;
        }
    }

    // ====================================================================== shared
    internal abstract class MpGame : LabGame
    {
        protected readonly MpState S;
        protected static readonly Vector2 PanC = new Vector2(120, 90);
        protected const float Rx = 64, Ry = 28;

        protected MpGame(KitchenContext k, MpState s) : base(k) => S = s;

        protected override void Commit() => S.Changed?.Invoke();

        protected static Vector2 Mid => PanC + new Vector2(0, 1);

        /// <summary>The frying pan on the burner with everything in it.</summary>
        protected void Pan(PixelCanvas a, float sizzle, float swirl = 0, float shift = 0)
        {
            PuddingArt.Burner(a, PanC.x, PanC.y + 12, Rx - 10, Ry - 6, true, K.Time);
            EggplantArt.Pan(a, PanC.x + shift, PanC.y, Rx, Ry);
            MapoArt.Fill(a, PanC.x + shift, PanC.y + 1, Rx - 4, Ry - 3, S.L, sizzle, K.Time, swirl);
        }

        /// <summary>The dish with <paramref name="portion"/> (0-1) of the 마파두부 in it.</summary>
        public static void Served(PixelCanvas a, MpLook l, float cx, float cy, float rx, float ry, float depth, float portion, float time)
        {
            MapoArt.Dish(a, cx, cy, rx, ry, depth, c =>
            {
                if (portion > 0)
                    MapoArt.Fill(c, cx, cy + 1, rx * .9f, ry * .84f, l, 0, time, 0, Mathf.Clamp01(portion));
            });
        }

        protected static void Stream(PixelCanvas a, float x, float y0, float y1, Color32 c, float w = 2)
        {
            for (float y = y0; y < y1; y++)
            {
                a.FillRect(Mathf.Round(x) - 1, y, w + 2, 1, KitchenArt.Out, .35f);
                a.FillRect(Mathf.Round(x), y, w, 1, c);
            }
        }

        protected static void Ladle(PixelCanvas a, Vector2 p, Color32? full)
        {
            a.Ellipse(p.x, p.y, 8, 4, KitchenArt.Out);
            a.Ellipse(p.x, p.y - .5f, 7, 3, KitchenArt.Steel[3]);
            if (full.HasValue)
                a.Ellipse(p.x, p.y - .5f, 5, 2, full.Value);
            for (int k = 0; k < 24; k++)
                a.FillRect(Mathf.Round(p.x + 6 + k * .6f), Mathf.Round(p.y - 2 - k * .9f), 2, 1, k == 0 ? KitchenArt.Out : KitchenArt.Steel[4]);
        }
    }

    // ====================================================================== 1. 식용유 넉넉하게
    internal sealed class MpOilGame : MpGame
    {
        private static readonly Vector2 BottleAt = new Vector2(286, 132);
        private bool holding;
        private float oil;

        public MpOilGame(KitchenContext k, MpState s) : base(k, s) => S.L = new MpLook();

        public override void Update(float dt, bool active)
        {
            if (Done || !active)
                return;
            if (holding)
            {
                idle = 0;
                oil = Mathf.Min(7, oil + dt * 1.6f);
                S.L.Oil = oil;
                if (R < dt * 4)
                    K.Play(Sfx.Pour);
                Commit();
            }
            else
                idle += dt;

            if (!holding && Settled(oil, 2))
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
            int score = Band(oil, 3.5f, 4.5f, 2.5f, 5.5f, 70, 40);
            Grade(score, score >= 90 ? $"식용유를 {oil:0.#}큰술, 넉넉하게 둘렀어요" : oil < 3.5f ? "기름이 모자라 두반장이 탈 거예요" : "기름이 너무 많아 느끼해요");
        }

        public override (int, string) Timeout()
        {
            S.L.Oil = Mathf.Max(oil, 2);
            Commit();
            return (oil > 2 ? 40 : 10, "누르고 있다가 4큰술에서 떼요");
        }

        public override void Skip() => S.L.Oil = 4;

        public override string Measure() => $"식용유 {oil:0.#}큰술";

        public override void Gauges(List<Gauge> list) => list.Add(Zone("식용유 붓기", oil, 7, 3.5f, 4.5f, $"{oil:0.#}큰술", "넉넉히 4큰술"));

        public override Callout? Shout => oil >= 3.5f && oil <= 4.5f ? new Callout("떼기!", "#a8dcb0") : (Callout?)null;

        public override void Art(PixelCanvas a)
        {
            Pan(a, oil > 0 ? .25f : 0);
            if (!holding)
                a.Blit(MapoArt.OilBottle, BottleAt.x - 8, BottleAt.y - 23);
        }

        public override void ArtTop(PixelCanvas a)
        {
            if (Done)
                return;
            if (holding)
            {
                a.BlitRotated(MapoArt.OilBottle, Mid.x + 18, Mid.y - 44, -2.1f, -2, -2);
                Stream(a, Mid.x + 4, Mid.y - 32, Mid.y - 2, MapoArt.OilC, 1);
            }
            else if (oil < 2)
                Arrow(a, BottleAt.x, BottleAt.y - 30);
        }
    }

    // ====================================================================== 2. 고추기름 2큰술
    internal sealed class MpChiliGame : MpGame
    {
        private static readonly Vector2 JarAt = new Vector2(286, 136);
        private int spoons;
        private float act;

        public MpChiliGame(KitchenContext k, MpState s) : base(k, s) => S.L.ChiliOil = 0;

        public override void Update(float dt, bool active)
        {
            idle += dt;
            act = Mathf.Max(0, act - dt);
            if (!Done && active && Settled(spoons, 1.9f))
                End();
        }

        public override void Down(Vector2 p) => Submit();

        public override void Submit()
        {
            if (Done || spoons >= 4)
                return;
            idle = 0;
            act = .4f;
            spoons++;
            S.L.ChiliOil = spoons;
            K.Play(Sfx.Drip);
            Commit();
        }

        private void End()
        {
            int score = Band(spoons, 1.9f, 2.1f, .9f, 3.1f, 65, 35);
            Grade(score, score >= 90 ? "고추기름 2큰술로 기름이 붉게 물들었어요" : spoons < 2 ? "고추기름은 2큰술이에요" : "고추기름이 많아 너무 매워요");
        }

        public override (int, string) Timeout()
        {
            Commit();
            return (spoons > 0 ? 40 : 10, "1번에 1큰술 · 2큰술");
        }

        public override void Skip() => S.L.ChiliOil = 2;

        public override string Measure() => $"고추기름 {spoons}큰술";

        public override void Gauges(List<Gauge> list) => list.Add(Zone("고추기름", spoons, 4, 1.9f, 2.1f, $"{spoons}큰술", "2큰술"));

        public override void Art(PixelCanvas a)
        {
            Pan(a, .3f);
            a.Blit(MapoArt.ChiliJar, JarAt.x - 10, JarAt.y - 13);
        }

        public override void ArtTop(PixelCanvas a)
        {
            if (Done)
                return;
            float t = act > 0 ? 1 - act / .4f : 0;
            if (act > 0)
            {
                Vector2 p = Vector2.Lerp(JarAt + new Vector2(-6, -12), Mid + new Vector2(-4, -8), t) + new Vector2(0, -Mathf.Sin(t * Mathf.PI) * 20);
                DongpoArt.Spoon(a, p.x, p.y, MapoArt.ChiliC, t > .8f ? 1 : 0);
            }
            else
                Arrow(a, JarAt.x, JarAt.y - 20);
        }
    }

    // ====================================================================== 3. 대파 · 생강 · 마늘 · 돼지고기 볶기
    internal sealed class MpAromaGame : MpGame
    {
        private enum Phase { Pa, Ginger, Garlic, Pork, Fry }
        private static readonly Vector2 PlateAt = new Vector2(282, 140), MeatAt = new Vector2(282, 72);
        private Phase phase;
        private int pa, ginger, garlic, pork;
        private float fry, act, wait, stir;

        public MpAromaGame(KitchenContext k, MpState s) : base(k, s)
        {
            S.L.Pa = S.L.Ginger = S.L.Garlic = S.L.Pork = S.L.Fry = 0;
        }

        private float Count => phase switch { Phase.Pa => pa, Phase.Ginger => ginger, Phase.Garlic => garlic, _ => pork };
        private float Lo => phase == Phase.Garlic ? 2.9f : .9f;

        public override void Update(float dt, bool active)
        {
            idle += dt;
            act = Mathf.Max(0, act - dt);
            wait = Mathf.Max(0, wait - dt);
            if (Done || !active || wait > 0)
                return;
            if (phase == Phase.Fry)
            {
                fry = Mathf.Min(1.3f, fry + dt * .085f);
                S.L.Fry = fry;
                stir += dt * 3.5f;
                if (R < dt * 3)
                    K.Play(Sfx.Sizzle);
                if (fry >= 1.3f)
                    Submit();
                return;
            }

            if (Settled(Count, Lo))
            {
                phase++;
                wait = .45f;
            }
        }

        public override void Down(Vector2 p) => Submit();

        public override void Submit()
        {
            if (Done || wait > 0)
                return;
            idle = 0;
            act = .4f;
            Vector2 to = Mid + new Vector2(0, -2);
            switch (phase)
            {
                case Phase.Pa:
                    if (pa >= 3)
                        return;
                    pa++;
                    S.L.Pa = pa;
                    Toss(PlateAt + new Vector2(-14, -6), to, OchazukeArt.ScallionC, 12, 30);
                    break;
                case Phase.Ginger:
                    if (ginger >= 3)
                        return;
                    ginger++;
                    S.L.Ginger = ginger;
                    Toss(PlateAt + new Vector2(2, -6), to, MapoArt.GingerC, 10, 24);
                    break;
                case Phase.Garlic:
                    if (garlic >= 5)
                        return;
                    garlic++;
                    S.L.Garlic = garlic;
                    Toss(PlateAt + new Vector2(12, -6), to, MapoArt.GarlicC, 6, 20);
                    break;
                case Phase.Pork:
                    if (pork >= 2)
                        return;
                    pork++;
                    S.L.Pork = pork;
                    Toss(MeatAt + new Vector2(0, -6), to, GangDoenjangArt.MeatRaw, 16, 30);
                    break;
                default:
                    End();
                    return;
            }

            K.Play(Sfx.Sizzle);
            Commit();
        }

        private void End()
        {
            int p = Band(pa, .9f, 1.1f, .9f, 2.1f, 75, 45), g = Band(ginger, .9f, 1.1f, .9f, 2.1f, 65, 35), m = Band(garlic, 2.9f, 3.1f, 1.9f, 4.1f, 70, 40),
                k = Band(pork, .9f, 1.1f, .9f, 2.1f, 60, 30), f = Band(fry, .6f, .85f, .4f, 1.05f, 65, 35);
            int score = (p + g + m + k + f * 2) / 6;
            string note = score >= 90 ? "대파 · 생강 · 마늘에 돼지고기까지 향이 나게 볶았어요"
                : g < 100 ? "생강은 1큰술이에요" : m < 100 ? "마늘은 3알이에요" : k < 100 ? "돼지고기는 150g이에요" : fry < .6f ? "고기가 아직 분홍빛이에요" : "너무 볶아 마늘이 탔어요";
            Grade(score, note);
        }

        public override (int, string) Timeout()
        {
            Commit();
            return ((int)phase * 12, "대파 → 생강 → 마늘 3알 → 돼지고기 → 익으면 누르기");
        }

        public override void Skip()
        {
            S.L.Pa = 1;
            S.L.Ginger = 1;
            S.L.Garlic = 3;
            S.L.Pork = 1;
            S.L.Fry = .72f;
        }

        public override string Measure() => phase == Phase.Fry ? $"볶기 {fry * 100:0}%" : $"대파 {pa}줌 · 생강 {ginger}큰술 · 마늘 {garlic}알 · 고기 {pork * 150}g";

        public override void Gauges(List<Gauge> list)
        {
            switch (phase)
            {
                case Phase.Pa:
                    list.Add(Zone("대파", pa, 3, .9f, 1.1f, $"{pa}줌", "한 줌"));
                    break;
                case Phase.Ginger:
                    list.Add(Zone("생강", ginger, 3, .9f, 1.1f, $"{ginger}큰술", "1큰술"));
                    break;
                case Phase.Garlic:
                    list.Add(Zone("마늘", garlic, 5, 2.9f, 3.1f, $"{garlic}알", "3알"));
                    break;
                case Phase.Pork:
                    list.Add(Zone("다진 돼지고기", pork, 3, .9f, 1.1f, $"{pork * 150}g", "150g"));
                    break;
                default:
                    list.Add(Zone("볶기", fry, 1.3f, .6f, .85f, fry > 1.05f ? "마늘이 타요" : fry > .85f ? "바싹 볶였어요" : fry >= .6f ? "향이 나요!" : fry > .3f ? "익는 중" : "분홍빛", "익고 향이 날 때"));
                    break;
            }
        }

        public override Callout? Shout => phase == Phase.Fry && fry >= .6f && fry <= .85f ? new Callout("향이 나요!", "#a8dcb0") : (Callout?)null;

        public override void Art(PixelCanvas a)
        {
            Pan(a, .5f + (phase == Phase.Fry ? .3f : 0));
            MapoArt.AromaPlate(a, PlateAt.x, PlateAt.y, pa == 0, ginger == 0, Mathf.Max(0, 3 - garlic));
            GangDoenjangArt.MeatPlate(a, MeatAt.x, MeatAt.y, pork > 0 ? 0 : 1);
        }

        public override void ArtTop(PixelCanvas a)
        {
            if (Done)
                return;
            if (phase == Phase.Fry)
            {
                GangDoenjangArt.WoodSpoon(a, Mid.x + Mathf.Cos(stir) * 24, Mid.y + Mathf.Sin(stir) * 8, Mathf.Cos(stir));
                return;
            }

            if (wait > 0 || act > 0)
                return;
            Vector2 at = phase == Phase.Pork ? MeatAt : PlateAt + new Vector2(phase == Phase.Pa ? -14 : phase == Phase.Ginger ? 2 : 12, 0);
            Arrow(a, at.x, at.y - 16);
        }
    }

    // ====================================================================== 4. 두반장 · 치킨스톡
    internal sealed class MpDobanGame : MpGame
    {
        private static readonly Vector2 TubAt = new Vector2(284, 64), StockAt = new Vector2(278, 138);
        private bool stockPhase;
        private int halves, ladles;
        private float act, wait, fried;

        public MpDobanGame(KitchenContext k, MpState s) : base(k, s)
        {
            S.L.Doban = S.L.Stock = 0;
        }

        public override void Update(float dt, bool active)
        {
            idle += dt;
            act = Mathf.Max(0, act - dt);
            wait = Mathf.Max(0, wait - dt);
            if (Done || !active || wait > 0)
                return;
            if (!stockPhase && Settled(halves * .5f, 1.45f))
            {
                stockPhase = true;
                wait = .45f;
            }
            else if (stockPhase && Settled(ladles * .5f, .45f))
                End();
        }

        public override void Down(Vector2 p) => Submit();

        public override void Submit()
        {
            if (Done || wait > 0)
                return;
            idle = 0;
            act = .45f;
            if (!stockPhase)
            {
                if (halves >= 6)
                    return;
                halves++;
                S.L.Doban = halves * .5f;
                K.Play(Sfx.Sizzle);
            }
            else
            {
                if (ladles >= 3)
                    return;
                ladles++;
                S.L.Stock = ladles * .5f;
                K.Play(Sfx.Pour);
                K.Shake = .05f;
            }

            Commit();
        }

        private void End()
        {
            int d = Band(halves * .5f, 1.45f, 1.55f, .95f, 2.05f, 65, 35), c = Band(ladles * .5f, .45f, .55f, .45f, 1.05f, 65, 35);
            int score = (d * 2 + c) / 3;
            Grade(score, score >= 90 ? "두반장 1.5큰술을 볶고 치킨스톡 반 국자, 짭짤하게 됐어요" : d < 100 ? halves < 3 ? "두반장이 모자라 싱거워요" : "두반장이 너무 많아요" : "치킨스톡은 반 국자예요");
        }

        public override (int, string) Timeout()
        {
            Commit();
            return (stockPhase ? 40 : 10, "두반장 3번(1.5큰술) → 치킨스톡 반 국자");
        }

        public override void Skip()
        {
            S.L.Doban = 1.5f;
            S.L.Stock = .5f;
        }

        public override string Measure() => $"두반장 {halves * .5f:0.#}큰술 · 치킨스톡 {ladles * .5f:0.#}국자";

        public override void Gauges(List<Gauge> list)
        {
            if (!stockPhase)
                list.Add(Zone("두반장", halves * .5f, 3, 1.45f, 1.55f, $"{halves * .5f:0.#}큰술", "1.5큰술"));
            else
                list.Add(Zone("치킨스톡", ladles * .5f, 1.5f, .45f, .55f, $"{ladles * .5f:0.#}국자", "반 국자"));
        }

        public override Callout? Shout => stockPhase && ladles == 1 ? new Callout("짜야 정상!", "#ffd27a") : (Callout?)null;

        public override void Art(PixelCanvas a)
        {
            Pan(a, stockPhase ? .6f : .7f);
            GangDoenjangArt.Tub(a, TubAt.x, TubAt.y, MapoArt.DobanC, 1 - halves / 8f);
            SteelBowl(a, StockAt.x, StockAt.y, 24, 9, 9, c => TangsuyukArt.Soft(c, StockAt.x, StockAt.y + 1, 19 - ladles * 2, 6 - ladles * .6f, MapoArt.StockC, .85f));
        }

        public override void ArtTop(PixelCanvas a)
        {
            if (Done || wait > 0)
                return;
            float t = act > 0 ? 1 - act / .45f : 0;
            if (!stockPhase)
            {
                if (act > 0)
                {
                    Vector2 p = Vector2.Lerp(TubAt + new Vector2(-6, -4), Mid + new Vector2(-10 + halves * 4, -8), t) + new Vector2(0, -Mathf.Sin(t * Mathf.PI) * 20);
                    DongpoArt.Spoon(a, p.x, p.y, MapoArt.DobanC, t > .8f ? 1 : 0);
                }
                else
                    Arrow(a, TubAt.x, TubAt.y - 16);
                return;
            }

            if (act > 0)
            {
                Vector2 p = Vector2.Lerp(StockAt, Mid + new Vector2(-6, -8), t) + new Vector2(0, -Mathf.Sin(t * Mathf.PI) * 24 - 6);
                Ladle(a, p, t < .85f ? MapoArt.StockC : (Color32?)null);
            }
            else
                Arrow(a, StockAt.x, StockAt.y - 16);
        }
    }

    // ====================================================================== 5. 두부 · 중약불에 팬 돌리기
    internal sealed class MpTofuGame : MpGame
    {
        private static readonly Vector2 BoardAt = new Vector2(278, 138), KnobAt = new Vector2(30, 150);
        private bool holding;
        private float fly, soak, swirl, knob = 3;

        public MpTofuGame(KitchenContext k, MpState s) : base(k, s)
        {
            S.L.Tofu = S.L.Soak = 0;
        }

        public override void Update(float dt, bool active)
        {
            knob = Mathf.Max(2, knob - dt * 2);
            if (fly > 0)
            {
                fly = Mathf.Min(1, fly + dt * 2.4f);
                if (fly >= 1)
                {
                    fly = 0;
                    S.L.Tofu = 1;
                    K.Play(Sfx.Plop);
                    Commit();
                }
            }

            if (Done || !active)
                return;
            if (holding && S.L.Tofu > 0)
            {
                idle = 0;
                soak = Mathf.Min(1.6f, soak + dt * .3f);
                swirl += dt * 4;
                S.L.Soak = soak;
                if (R < dt * 2)
                    K.Play(Sfx.Stir);
                Commit();
            }
            else
                idle += dt;

            if (!holding && S.L.Tofu > 0 && Settled(soak, .3f))
                End();
        }

        public override void Down(Vector2 p)
        {
            if (Done)
                return;
            holding = true;
            if (S.L.Tofu <= 0 && fly <= 0)
            {
                fly = .01f;
                K.Play(Sfx.Tick);
            }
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
            int score = Band(soak, .9f, 1.1f, .7f, 1.25f, 65, 35);
            Grade(score, score >= 90 ? "중약불에서 팬을 살살 돌려 두부에 간이 배었어요" : soak < .9f ? "두부가 아직 하얘요, 간이 덜 뱄어요" : "너무 돌려 두부가 부서졌어요");
        }

        public override (int, string) Timeout()
        {
            S.L.Tofu = 1;
            S.L.Soak = Mathf.Max(soak, .3f);
            Commit();
            return (soak > .3f ? 40 : 10, "누르고 있다가 두부가 물들면 떼요");
        }

        public override void Skip()
        {
            S.L.Tofu = 1;
            S.L.Soak = 1;
        }

        public override string Measure() => S.L.Tofu > 0 ? $"간 배임 {soak * 100:0}%" : "두부 넣기 전";

        public override void Gauges(List<Gauge> list)
        {
            if (S.L.Tofu <= 0)
                list.Add(Plain("두부 넣기", fly, fly > 0 ? "넣는 중" : "누르기"));
            else
                list.Add(Zone("팬 돌리며 간 배기", soak, 1.6f, .9f, 1.1f, soak > 1.2f ? "부서져요" : soak >= .9f ? "간이 뱄어요!" : soak > .4f ? "물드는 중" : "하얘요", "붉게 물들면"));
        }

        public override Callout? Shout => knob > 2.05f ? new Callout("중약불로!", "#ffd27a") : soak >= .9f && soak <= 1.1f ? new Callout("떼기!", "#a8dcb0") : (Callout?)null;

        public override void Art(PixelCanvas a)
        {
            float shift = holding && S.L.Tofu > 0 ? Mathf.Sin(swirl) * 3 : 0;
            Pan(a, .35f, swirl * .15f, shift);
            KimchiJeonArt.Knob(a, KnobAt.x, KnobAt.y, Mathf.RoundToInt(knob));
            EggplantArt.Plate(a, BoardAt.x, BoardAt.y, 28, 12);
            if (S.L.Tofu <= 0 && fly <= 0)
                Cubes(a, BoardAt.x, BoardAt.y - 4);
        }

        private static void Cubes(PixelCanvas a, float cx, float cy)
        {
            for (int i = 0; i < 9; i++)
                MapoArt.TofuCube(a, cx - 14 + (i % 3) * 9 + (i / 3) * 2, cy - 6 + (i / 3) * 4, 0, 0, i);
        }

        public override void ArtTop(PixelCanvas a)
        {
            if (Done)
                return;
            if (fly > 0)
            {
                Vector2 p = Vector2.Lerp(BoardAt, Mid, fly) + new Vector2(0, -Mathf.Sin(fly * Mathf.PI) * 26);
                Cubes(a, p.x, p.y - 4);
                return;
            }

            if (S.L.Tofu <= 0)
                Arrow(a, BoardAt.x, BoardAt.y - 22);
            else if (holding)
            {
                // A hand on the handle, turning the pan.
                a.Blit(HandDown, PanC.x + Rx + 26 + Mathf.Sin(swirl) * 3, PanC.y - 22);
            }
        }
    }

    // ====================================================================== 6. 전분물 · 꾸덕하게
    internal sealed class MpStarchGame : MpGame
    {
        private static readonly Vector2 CupAt = new Vector2(284, 136);
        private bool thickPhase;
        private int spoons;
        private float thick, act, wait, stir;

        public MpStarchGame(KitchenContext k, MpState s) : base(k, s)
        {
            S.L.Starch = S.L.Thick = 0;
        }

        public override void Update(float dt, bool active)
        {
            idle += dt;
            act = Mathf.Max(0, act - dt);
            wait = Mathf.Max(0, wait - dt);
            if (Done || !active || wait > 0)
                return;
            if (!thickPhase)
            {
                if (Settled(spoons, 1.9f))
                {
                    thickPhase = true;
                    wait = .45f;
                }

                return;
            }

            thick = Mathf.Min(1.4f, thick + dt * .09f * Mathf.Clamp(spoons / 2f, .4f, 1.6f));
            S.L.Thick = thick;
            stir += dt * 3;
            Commit();
            if (thick >= 1.4f)
                Submit();
        }

        public override void Down(Vector2 p) => Submit();

        public override void Submit()
        {
            if (Done || wait > 0)
                return;
            idle = 0;
            act = .4f;
            if (thickPhase)
            {
                End();
                return;
            }

            if (spoons >= 4)
                return;
            spoons++;
            S.L.Starch = spoons;
            K.Play(Sfx.Pour);
            Commit();
        }

        private void End()
        {
            int s = Band(spoons, 1.9f, 2.1f, .9f, 3.1f, 70, 40), t = Band(thick, .8f, 1, .6f, 1.2f, 65, 35);
            int score = (s + t * 2) / 3;
            Grade(score, score >= 90 ? "전분물 2큰술로 소스가 두부에 꾸덕하게 붙었어요" : s < 100 ? "전분물은 2큰술이에요" : thick < .8f ? "아직 묽어요" : "너무 졸아 떡졌어요");
        }

        public override (int, string) Timeout()
        {
            Commit();
            return (thickPhase ? 40 : 10, "전분물 2큰술 → 꾸덕해지면 누르기");
        }

        public override void Skip()
        {
            S.L.Starch = 2;
            S.L.Thick = .9f;
        }

        public override string Measure() => thickPhase ? $"농도 {thick * 100:0}%" : $"전분물 {spoons}큰술";

        public override void Gauges(List<Gauge> list)
        {
            if (!thickPhase)
                list.Add(Zone("전분물", spoons, 4, 1.9f, 2.1f, $"{spoons}큰술", "2큰술"));
            else
                list.Add(Zone("농도", thick, 1.4f, .8f, 1, thick > 1 ? "떡져요" : thick >= .8f ? "꾸덕해요!" : thick > .4f ? "걸쭉해지는 중" : "묽어요", "꾸덕할 때"));
        }

        public override Callout? Shout => thickPhase && thick >= .8f && thick <= 1 ? new Callout("꾸덕해요!", "#a8dcb0") : (Callout?)null;

        public override void Art(PixelCanvas a)
        {
            Pan(a, .45f);
            MapoArt.StarchCup(a, CupAt.x, CupAt.y, 1 - spoons / 4f);
        }

        public override void ArtTop(PixelCanvas a)
        {
            if (Done || wait > 0)
                return;
            if (thickPhase)
            {
                GangDoenjangArt.WoodSpoon(a, Mid.x + Mathf.Cos(stir) * 28, Mid.y + Mathf.Sin(stir) * 9, Mathf.Cos(stir));
                return;
            }

            float t = act > 0 ? 1 - act / .4f : 0;
            if (act > 0)
            {
                Vector2 p = Vector2.Lerp(CupAt + new Vector2(-4, -12), Mid + new Vector2(14, -8), t) + new Vector2(0, -Mathf.Sin(t * Mathf.PI) * 20);
                DongpoArt.Spoon(a, p.x, p.y, MapoArt.StarchC, t > .8f ? 1 : 0);
            }
            else
                Arrow(a, CupAt.x, CupAt.y - 20);
        }
    }

    // ====================================================================== 7. 참기름 · 후추 한 바퀴
    internal sealed class MpFinishGame : MpGame
    {
        private static readonly Vector2 OilAt = new Vector2(286, 66), MillAt = new Vector2(286, 136);
        private bool holding, pepperPhase;
        private float sesame, pepper;

        public MpFinishGame(KitchenContext k, MpState s) : base(k, s)
        {
            S.L.Sesame = S.L.Pepper = 0;
        }

        private float Turn => pepperPhase ? pepper : sesame;

        public override void Update(float dt, bool active)
        {
            if (Done || !active)
                return;
            if (holding)
            {
                idle = 0;
                if (pepperPhase)
                {
                    pepper = Mathf.Min(1.5f, pepper + dt * .45f);
                    S.L.Pepper = pepper;
                    if (R < dt * 4)
                        K.Play(Sfx.Salt);
                }
                else
                {
                    sesame = Mathf.Min(1.5f, sesame + dt * .45f);
                    S.L.Sesame = sesame;
                    if (R < dt * 3)
                        K.Play(Sfx.Drip);
                }

                Commit();
                return;
            }

            idle += dt;
            if (!pepperPhase && Settled(sesame, .3f))
                pepperPhase = true;
            else if (pepperPhase && Settled(pepper, .3f))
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
            int s = Band(sesame, .9f, 1.1f, .6f, 1.3f, 65, 35), p = Band(pepper, .9f, 1.1f, .6f, 1.3f, 70, 40);
            int score = (s + p) / 2;
            Grade(score, score >= 90 ? "참기름과 후추를 한 바퀴씩 둘렀어요" : s < 100 ? sesame < .9f ? "참기름이 반 바퀴밖에 안 돌았어요" : "참기름이 너무 많아요" : pepper < .9f ? "후추가 모자라요" : "후추가 너무 많아요");
        }

        public override (int, string) Timeout()
        {
            Commit();
            return (pepperPhase ? 45 : 10, "참기름 한 바퀴 → 후추 한 바퀴");
        }

        public override void Skip()
        {
            S.L.Sesame = 1;
            S.L.Pepper = 1;
        }

        public override string Measure() => $"참기름 {sesame:0.#}바퀴 · 후추 {pepper:0.#}바퀴";

        public override void Gauges(List<Gauge> list)
        {
            if (!pepperPhase)
                list.Add(Zone("참기름 두르기", sesame, 1.5f, .9f, 1.1f, $"{sesame:0.#}바퀴", "한 바퀴"));
            else
                list.Add(Zone("후추 갈기", pepper, 1.5f, .9f, 1.1f, $"{pepper:0.#}바퀴", "한 바퀴"));
        }

        public override Callout? Shout => Turn >= .9f && Turn <= 1.1f && holding ? new Callout("한 바퀴!", "#a8dcb0") : (Callout?)null;

        public override void Art(PixelCanvas a)
        {
            Pan(a, .4f);
            if (!(holding && !pepperPhase))
                a.Blit(GangDoenjangArt.SesameOil, OilAt.x - 7, OilAt.y - 19);
            if (!(holding && pepperPhase))
                a.Blit(MapoArt.PepperMill, MillAt.x - 6, MillAt.y - 17);
        }

        public override void ArtTop(PixelCanvas a)
        {
            if (Done)
                return;
            float ang = Turn * Mathf.PI * 2 - Mathf.PI / 2;
            Vector2 at = Mid + new Vector2(Mathf.Cos(ang) * (Rx - 14), Mathf.Sin(ang) * (Ry - 9));
            if (holding)
            {
                if (pepperPhase)
                {
                    a.Blit(MapoArt.PepperMill, at.x - 6, at.y - 46);
                    for (int i = 0; i < 6; i++)
                        a.Blend((int)(at.x + (Hash(i, (int)(K.Time * 20)) - .5f) * 6), (int)(at.y - 12 + Hash((int)(K.Time * 20), i) * 10), MapoArt.PepperC);
                }
                else
                {
                    a.BlitRotated(GangDoenjangArt.SesameOil, at.x + 14, at.y - 40, -2.1f, -2, -2);
                    Stream(a, at.x, at.y - 28, at.y, Hex("#e8b840"), 1);
                }
            }
            else if (Turn < .3f)
                Arrow(a, pepperPhase ? MillAt.x : OilAt.x, (pepperPhase ? MillAt.y : OilAt.y) - 24);
        }
    }

    // ====================================================================== 8. 접시에 담기
    internal sealed class MpPlateGame : MpGame
    {
        private static readonly Vector2 PanAt = new Vector2(238, 96), DishC = new Vector2(96, 94);
        private int scoops;
        private float act;

        public MpPlateGame(KitchenContext k, MpState s) : base(k, s) { }

        public override void Update(float dt, bool active)
        {
            idle += dt;
            act = Mathf.Max(0, act - dt);
            if (!Done && active && Settled(scoops, 2.9f))
                End();
        }

        public override void Down(Vector2 p) => Submit();

        public override void Submit()
        {
            if (Done || scoops >= 5)
                return;
            idle = 0;
            act = .45f;
            scoops++;
            K.Play(Sfx.Plop);
            Commit();
        }

        private void End()
        {
            int score = Band(scoops, 2.9f, 3.1f, 1.9f, 4.1f, 70, 40);
            Grade(score, score >= 90 ? "우묵한 접시에 국자로 세 번, 소스까지 담았어요" : scoops < 3 ? "접시가 덜 찼어요" : "접시에 넘치게 담았어요");
        }

        public override (int, string) Timeout()
        {
            Commit();
            return (scoops > 0 ? 40 : 10, "국자 3번");
        }

        public override void Skip() { }

        public override string Measure() => $"국자 {scoops}번";

        public override void Gauges(List<Gauge> list) => list.Add(Zone("국자로 담기", scoops, 5, 2.9f, 3.1f, $"{scoops}국자", "3국자"));

        public override void Art(PixelCanvas a)
        {
            EggplantArt.Pan(a, PanAt.x, PanAt.y, 46, 20);
            float left = Mathf.Max(0, 1 - scoops / 3f);
            if (left > 0)
                MapoArt.Fill(a, PanAt.x, PanAt.y + 1, 42, 17, S.L, 0, K.Time, 0, Mathf.Max(.35f, left));
            Served(a, S.L, DishC.x, DishC.y, 62, 26, 12, scoops / 3f, K.Time);
        }

        public override void ArtTop(PixelCanvas a)
        {
            if (Done)
                return;
            float t = act > 0 ? 1 - act / .45f : 0;
            Vector2 p = Vector2.Lerp(PanAt, DishC, t) + new Vector2(0, -Mathf.Sin(t * Mathf.PI) * 24 - 6);
            Ladle(a, p, act > 0 && t < .9f ? MapoArt.SauceColor(S.L) : (Color32?)null);
            if (act <= 0 && scoops == 0)
                Arrow(a, PanAt.x, PanAt.y - 24);
        }
    }
}
