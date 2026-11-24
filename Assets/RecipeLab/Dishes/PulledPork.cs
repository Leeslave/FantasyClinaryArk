using System;
using System.Collections.Generic;
using UnityEngine;
using static FantasyClinaryArk.Px;

namespace FantasyClinaryArk
{
    /// <summary>
    /// One A28 풀드포크 burger as it is being made. The source names its ingredients but gives no amounts, so the
    /// ones the game asks for are stated as decided (apple juice 100ml, oven 140~150도 about 4~5시간, barbecue sauce
    /// 6큰술). Every step starts from what the last one left; defaults are the intended values.
    /// </summary>
    internal sealed class PulledState
    {
        public float Dry = 1;            // surface water wiped off, 0-1
        public int Spices = 6;           // 소금, 후추, 파프리카, 마늘가루, 양파가루, 흑설탕
        public float Rub = 1;            // rub coverage
        public float Hours = 6;          // in the fridge
        public float Juice = 100;        // ml 사과주스
        public int Crimps = 4;           // foil corners pressed down
        public float Temp = 145;
        public float RoastH = 4.5f, Tender = 1;
        public float RestMin = 10, Shred = 1;
        public float Sauce = 6, Moist = .95f, Mixed = 1;
        public float Toast = .6f;
        public int Built = 4;
        public Action Changed;

        public float Bark => Mathf.Clamp(Tender * (Crimps >= 3 ? .85f : 1.05f), 0, 1.4f);

        public RoastLook Look => new RoastLook
        {
            Wet = 1 - Dry, Rub = Rub * Mathf.Clamp01(Spices / 6f + .2f), Marinate = Mathf.Clamp01(Hours / 6f), Bark = Bark, Sauce = Mixed * Moist
        };

        public void Reset()
        {
            Dry = 0;
            Spices = 0;
            Rub = 0;
            Hours = 0;
            Juice = 0;
            Crimps = 0;
            Temp = 100;
            RoastH = 0;
            Tender = 0;
            RestMin = 0;
            Shred = 0;
            Sauce = 0;
            Moist = 0;
            Mixed = 0;
            Toast = 0;
            Built = 0;
            Changed?.Invoke();
        }

        /// <summary>The result card's one line: the few amounts that make this dish. It has to fit the card (the sim measures it).</summary>
        public string Summary() =>
            $"재움 {Hours:0}시간 · 오븐 {Temp:0}도 {RoastH:0.#}시간 · 바비큐 소스 {Sauce:0}큰술";
    }

    /// <summary>
    /// A28 풀드포크 played the way the recipe is made: 물기 닦고 럽 묻히기 → 랩 씌워 냉장고에서 재우기 → 오븐 용기에
    /// 사과주스, 호일 덮기 → 140~150도에서 포크로 찢어질 때까지 → 식혀서 포크 두 개로 찢기 → 바비큐 소스와 육즙 섞기 →
    /// 번 굽고 풀드포크와 치즈 올리기. 원문 8번(대량 준비 팁)은 조리 단계가 아니라 게임에 넣지 않았어요.
    /// </summary>
    internal static class PulledPork
    {
        public static PotatoKitchen.CustomCourse Course(Recipe recipe)
        {
            var s = new PulledState();
            var course = new PotatoKitchen.CustomCourse
            {
                Dish = "풀드포크 버거",
                Stage = recipe.Id,
                FinishLabel = "완성된 풀드포크 버거 보기",
                GoodLine = "포크만 대도 결대로 풀어져. 소스가 촉촉하게 배었어.",
                BadLine = "음… 오래 구웠는데 고기가 좀 아쉬워. 다음엔 오븐 시간을 더 지켜 보자.",
            };
            s.Changed = () => course.Measure = s.Summary();
            course.Reset = s.Reset;
            course.DrawResult = (art, k) =>
            {
                PulledGame.ResultPlate(art, s, k.Time);
                k.Parts.Draw(art);
            };
            course.Steps = new[]
            {
                new PotatoKitchen.StepDef
                {
                    Name = "물기 닦고 럽 골고루 묻히기", Time = 34, Demo = PotatoKitchen.Demo.Tap,
                    Make = k => new RubGame(k, s),
                    Desc = "목심 겉면의 물기를 키친타월로 닦고, 소금·후추·파프리카·마늘가루·양파가루·흑설탕을 차례로 뿌린 뒤 손으로 골고루 문질러요. 원문에 분량이 없어 한 번씩 뿌리게 했어요.",
                    Hint = "물기 닦기 → 양념 6가지 → 골고루 문지르기", Clue = "원문 1번 · 물기를 닦고 소금, 후추, 파프리카, 마늘가루, 양파가루, 흑설탕"
                },
                new PotatoKitchen.StepDef
                {
                    Name = "랩 씌워 냉장고에서 재우기", Time = 26, Demo = PotatoKitchen.Demo.Tap,
                    Make = k => new FridgeGame(k, s),
                    Desc = "랩을 씌워 냉장고에 넣고 몇 시간 이상 재워요. 럽이 고기 물기를 머금고 진해져요. 게임에서는 1초가 1시간이에요.",
                    Hint = "랩 씌우기 → 4시간 넘게 재우고 꺼내기", Clue = "원문 2번 · 랩을 씌워 냉장고에서 몇 시간 이상"
                },
                new PotatoKitchen.StepDef
                {
                    Name = "용기에 사과주스 · 호일 덮기", Time = 28, Demo = PotatoKitchen.Demo.Tap,
                    Make = k => new DishFoilGame(k, s),
                    Desc = "고기를 오븐 용기에 넣고 바닥에 사과주스를 조금 부어요. 원문에 양이 없어 100ml로 정했어요. 호일을 덮고 네 귀퉁이를 꼭 여며요.",
                    Hint = "고기 넣기 → 사과주스 100ml → 호일 덮고 네 귀퉁이 여미기", Clue = "원문 3번 · 바닥에 사과주스를 조금, 뚜껑이나 호일로 덮기"
                },
                new PotatoKitchen.StepDef
                {
                    Name = "140~150도 오븐에서 천천히", Time = 34, Demo = PotatoKitchen.Demo.Tap,
                    Make = k => new SlowRoastGame(k, s),
                    Desc = "오븐을 140~150도로 맞추고 용기를 넣어요. 포크로 쉽게 찢어질 만큼 부드러워지면 꺼내요. 오븐 창을 누르면 중간에 상태를 볼 수 있어요. 게임에서는 1초가 30분이에요.",
                    Hint = "140~150도 → 넣기 → 부드러워지면 꺼내기", Clue = "원문 4번 · 140~150도, 포크로 쉽게 찢어질 정도까지 천천히"
                },
                new PotatoKitchen.StepDef
                {
                    Name = "식혀서 포크 두 개로 찢기", Time = 34, Demo = PotatoKitchen.Demo.Tap,
                    Make = k => new ShredGame(k, s),
                    Desc = "꺼낸 고기를 잠시 식혀요. 김이 잦아들면 포크 두 개로 결을 따라 잘게 찢어요. 게임에서는 1초가 2분이에요.",
                    Hint = "10분쯤 식히기 → 포크로 찢기", Clue = "원문 5번 · 잠시 식힌 뒤 포크 두 개로 결을 따라"
                },
                new PotatoKitchen.StepDef
                {
                    Name = "바비큐 소스와 육즙 섞기", Time = 34, Demo = PotatoKitchen.Demo.Tap,
                    Make = k => new SauceMixGame(k, s),
                    Desc = "찢은 고기에 바비큐 소스를 넣고(원문에 양이 없어 6큰술로 정했어요), 용기 바닥의 육즙을 떠 넣어 촉촉하게 섞어요.",
                    Hint = "소스 6큰술 → 육즙으로 촉촉하게 → 섞기", Clue = "원문 6번 · 바비큐 소스와 고기에서 나온 육즙을 섞어 촉촉하게"
                },
                new PotatoKitchen.StepDef
                {
                    Name = "번 굽고 풀드포크 · 치즈 올리기", Time = 32, Stove = true, Demo = PotatoKitchen.Demo.Tap,
                    Make = k => new BunGame(k, s),
                    Desc = "번을 팬에 가볍게 구워요. 노릇해지기 시작하면 꺼내 아래 번, 풀드포크, 슬라이스 치즈, 위 번 순서로 쌓아요.",
                    Hint = "가볍게 굽기 → 번 · 고기 · 치즈 · 번", Clue = "원문 7번 · 버거 번을 가볍게 구운 뒤 풀드포크와 슬라이스 치즈"
                }
            };
            course.Measure = s.Summary();
            return course;
        }
    }

    // ====================================================================== shared
    internal abstract class PulledGame : LabGame
    {
        protected readonly PulledState S;
        protected static readonly Vector2 Dish = new Vector2(150, 96);
        protected const float DishW = 150, DishD = 54;
        private static PixelSprite appleJuice;

        protected PulledGame(KitchenContext k, PulledState s) : base(k) => S = s;

        protected override void Commit() => S.Changed?.Invoke();

        /// <summary>A plain clear bottle of apple juice (no brand): amber juice, green cap.</summary>
        protected static PixelSprite AppleJuice => appleJuice ??= Make(18, 46, (x, y) =>
        {
            float X = Mathf.Abs(x + .5f - 9);
            float hw = y < 6 ? 3 : y < 13 ? 3 + (y - 6) * .7f : 8;
            if (X > hw)
                return None;
            float u = x / 18f;
            if (y < 6)
                return Sh(Ramp("#2a5a2a", "#3f8a3a", "#6ab860"), .85f - u * .6f, x, y);
            if (y < 13)
                return Sh(Ramp("#a8b8bc", "#d4e2e6", "#f2fafc"), .8f - u * .5f, x, y);
            if (y > 22 && y < 34)
                return Sh(Ramp("#b84a3a", "#e06a50", "#f6a080"), .85f - u * .6f, x, y);
            Color32 c = Sh(Ramp("#9a5a14", "#c8862a", "#e8aa48", "#f8cc78"), .8f - u * .6f, x, y);
            if (x == 4)
                c = Mix(c, Color.white, .4f);
            return c;
        }, KitchenArt.Out);

        /// <summary>The shoulder size used on the counter and in the dish.</summary>
        protected static void ShoulderAt(PixelCanvas a, float cx, float cy, RoastLook l, float shrink = 0, float scale = 1) =>
            PulledPorkArt.Shoulder(a, cx, cy, 104 * scale, 24 * scale, l, 5, shrink);

        // ------------------------------------------------------------------ result

        public static void ResultPlate(PixelCanvas a, PulledState s, float time)
        {
            const float cx = 102, by = 130;
            PixelSprite dish = DongpoArt.Dish(true);
            a.Ellipse(cx + 4, by + 12, 82, 14, Rgba(0, 0, 0, .3f));
            a.Blit(dish, cx - dish.W / 2f, by - dish.H * .62f);
            // A little extra pulled pork on the side, the way it was served at the party.
            PulledPorkArt.Pulled(a, cx + 58, by - 6, 18, 7, .8f, s.Moist, s.Bark, 23, s.Mixed);
            PulledPorkArt.Burger(a, cx - 8, by, 98, s.Built >= 2 ? 1 : 0, s.Moist * s.Mixed, s.Bark, s.Built >= 3 ? 1 : 0, s.Toast, s.Built >= 4, 7);
            for (int i = 0; i < 3; i++)
            {
                float drift = (time * 4 + i * 5) % 6;
                for (int j = 0; j < 18; j++)
                {
                    float rise = j + drift;
                    float sx = cx - 26 + i * 18 + Mathf.Sin(rise * .28f - time * 1.6f + i * 2.1f) * (1 + rise * .1f);
                    float alpha = .15f * Mathf.Clamp01(j / 3f) * (1 - rise / 24f);
                    a.Blend(Mathf.RoundToInt(sx), Mathf.RoundToInt(by - 70 - rise), new Color32(255, 250, 240, 255), alpha);
                }
            }
        }
    }

    // ====================================================================== 1. 물기 닦고 럽
    internal sealed class RubGame : PulledGame
    {
        private enum Phase { Dry, Spice, Rub }
        private static readonly string[] Names = { "소금", "후추", "파프리카", "마늘가루", "양파가루", "흑설탕" };
        private static readonly Color32[] Powder =
            { Hex("#f4f4f8"), Hex("#2a2420"), Hex("#c4401e"), Hex("#e8d6aa"), Hex("#f0e2bc"), Hex("#7a4a22") };
        private static readonly Color32[] Lids = { Hex("#3a6ab0"), Hex("#2a2a30"), Hex("#b02a1a"), Hex("#d8a030"), Hex("#8a5ab0"), Hex("#6a3a1a") };
        private static readonly Vector2 Meat = new Vector2(140, 84);
        private static PixelSprite board;
        private Phase phase;
        private int dabs, spices, rubs;
        private float act, wait;

        public RubGame(KitchenContext k, PulledState s) : base(k, s)
        {
            S.Dry = 0;
            S.Spices = 0;
            S.Rub = 0;
        }

        private float Dry => dabs * .2f;
        private float Cover => rubs * .2f;
        private Vector2 JarAt(int i) => new Vector2(30 + i * 16 + (i >= 3 ? 212 : 0), 160);

        public override void Update(float dt, bool active)
        {
            idle += dt;
            act = Mathf.Max(0, act - dt);
            wait = Mathf.Max(0, wait - dt);
            if (!active || Done || wait > 0)
                return;
            if (phase == Phase.Dry && Settled(Dry, .85f))
                phase = Phase.Spice;
            else if (phase == Phase.Spice && spices >= 6)
                phase = Phase.Rub;
            else if (phase == Phase.Rub && Settled(Cover, .9f))
                End();
        }

        public override void Down(Vector2 p) => Submit();

        public override void Submit()
        {
            if (Done || wait > 0)
                return;
            idle = 0;
            act = .35f;
            switch (phase)
            {
                case Phase.Dry:
                    dabs++;
                    S.Dry = Mathf.Min(1, Dry);
                    K.Play(Sfx.Tap);
                    break;
                case Phase.Spice:
                    if (spices >= 6)
                        return;
                    Toss(JarAt(spices) + new Vector2(0, -14), Meat + new Vector2((R - .5f) * 40, -6), Powder[spices], 14, 50);
                    spices++;
                    S.Spices = spices;
                    if (spices >= 6)
                        wait = .5f;
                    K.Play(Sfx.Salt);
                    break;
                case Phase.Rub:
                    rubs++;
                    S.Rub = Mathf.Min(1, Cover);
                    K.Play(Sfx.Stir);
                    break;
            }

            Commit();
        }

        private void End()
        {
            int dry = Band(Dry, .85f, 1, .5f, 1), spice = spices >= 6 ? 100 : 45, rub = Band(Cover, .9f, 1, .6f, 1);
            int score = (dry + spice * 2 + rub * 2) / 5;
            string note = score >= 90 ? "물기를 닦고 여섯 가지 양념을 겉면에 고루 문질렀어요"
                : dry < 100 ? "물기가 남아 럽이 뭉쳤어요"
                : "럽이 고루 묻지 않았어요";
            Grade(score, note);
        }

        public override (int, string) Timeout()
        {
            S.Dry = Mathf.Min(1, Dry);
            S.Spices = spices;
            S.Rub = Mathf.Min(1, Cover);
            Commit();
            return ((int)phase * 20, "물기를 닦고, 양념을 차례로 뿌리고, 문질러요");
        }

        public override void Skip()
        {
            S.Dry = 1;
            S.Spices = 6;
            S.Rub = 1;
        }

        public override string Measure() =>
            phase == Phase.Dry ? $"물기 닦기 {Dry * 100:0}%" : phase == Phase.Spice ? $"양념 {spices}/6" : $"골고루 {Cover * 100:0}%";

        public override void Gauges(List<Gauge> list)
        {
            switch (phase)
            {
                case Phase.Dry:
                    list.Add(Zone("물기 닦기", Dry, 1, .85f, 1, $"{Dry * 100:0}%", "보송"));
                    break;
                case Phase.Spice:
                    list.Add(Plain(spices < 6 ? $"양념 뿌리기 · {Names[spices]}" : "양념 뿌리기", spices / 6f, $"{spices}/6"));
                    break;
                default:
                    list.Add(Zone("골고루 문지르기", Cover, 1, .9f, 1, $"{Cover * 100:0}%", "골고루"));
                    break;
            }
        }

        public override void Art(PixelCanvas a)
        {
            // The shoulder on a cutting board.
            board ??= KitchenArt.CuttingBoard(200, 92);
            a.Blit(board, 40, 52);
            RoastLook look = S.Look;
            look.Wet = 1 - Mathf.Min(1, Dry);
            look.Rub = phase == Phase.Rub ? Mathf.Min(1, Cover) : 0;
            ShoulderAt(a, Meat.x, Meat.y, look);
            // Beads of water on the surface until it is patted dry.
            for (int i = 0; i < 16 * look.Wet; i++)
            {
                float x = Meat.x + (Hash(i, 3) - .5f) * 90, y = Meat.y + (Hash(i, 5) - .5f) * 22;
                a.FillRect(Mathf.Round(x), Mathf.Round(y), 2, 1, Hex("#f4fbff"), .85f);
                a.FillRect(Mathf.Round(x), Mathf.Round(y) + 1, 2, 1, Hex("#9a5050"), .5f);
            }

            // Piles of rub sitting on top before it is rubbed in.
            if (phase == Phase.Spice || phase == Phase.Rub)
                for (int s = 0; s < spices; s++)
                {
                    float left = 1 - Mathf.Min(1, Cover);
                    for (int i = 0; i < 14 * left; i++)
                        a.FillRect(Mathf.Round(Meat.x - 30 + s * 12 + (Hash(i, s * 7) - .5f) * 10), Mathf.Round(Meat.y - 4 + (Hash(i, s * 9) - .5f) * 8), 1, 1,
                            Powder[s]);
                }

            for (int i = 0; i < 6; i++)
            {
                Vector2 at = JarAt(i);
                PixelSprite jar = PulledPorkArt.Jar(Powder[i], Lids[i]);
                if (i < spices && phase != Phase.Dry)
                    a.Blit(jar, at.x - 7, at.y - 10, .55f);
                else
                    a.Blit(jar, at.x - 7, at.y - 10);
            }
        }

        public override void ArtTop(PixelCanvas a)
        {
            if (Done)
                return;
            switch (phase)
            {
                case Phase.Dry:
                {
                    float press = act > 0 ? 4 : 0;
                    float x = Meat.x - 36 + (dabs % 5) * 18;
                    a.Blit(PulledPorkArt.Towel, Mathf.Round(x - 15), Mathf.Round(Meat.y - 18 + press));
                    a.BlitScaled(HandDown, x - 12, Meat.y - 34 + press, 24, 26);
                    break;
                }
                case Phase.Spice when spices < 6:
                    Arrow(a, JarAt(spices).x, JarAt(spices).y - 12);
                    break;
                case Phase.Rub:
                {
                    float ang = K.Time * (act > 0 ? 10 : 3);
                    a.BlitScaled(HandDown, Meat.x - 12 + Mathf.Cos(ang) * 30, Meat.y - 26 + Mathf.Sin(ang) * 6, 24, 26);
                    break;
                }
            }
        }
    }

    // ====================================================================== 2. 냉장고에서 재우기
    internal sealed class FridgeGame : PulledGame
    {
        private enum Phase { Wrap, Rest, Out }
        private const float TrayX = 86, TrayW = 120;
        private Phase phase;
        private float wrap, hours, take;

        public FridgeGame(KitchenContext k, PulledState s) : base(k, s) => S.Hours = 0;

        public override void Update(float dt, bool active)
        {
            if (phase == Phase.Wrap && wrap > 0 && wrap < 1)
            {
                wrap = Mathf.Min(1, wrap + dt * 2.5f);
                if (wrap >= 1)
                    phase = Phase.Rest;
            }

            if (phase == Phase.Out)
            {
                take += dt * 2;
                if (take >= 1)
                    End();
                return;
            }

            if (!active || Done || phase != Phase.Rest)
                return;
            hours += dt;
            S.Hours = hours;
            if (hours > 14)
                Submit();
            Commit();
        }

        public override void Down(Vector2 p) => Submit();

        public override void Submit()
        {
            if (Done)
                return;
            if (phase == Phase.Wrap && wrap <= 0)
            {
                wrap = .01f;
                K.Play(Sfx.Peel);
            }
            else if (phase == Phase.Rest)
            {
                phase = Phase.Out;
                K.Play(Sfx.Tap);
            }
        }

        private void End()
        {
            int score = Band(hours, 4, 12, 2, 14, 80, 60);
            string note = score >= 90 ? $"{hours:0}시간 재워 럽이 고기에 배었어요"
                : hours < 4 ? "조금 짧게 재웠어요. 가능하면 몇 시간 이상 두세요"
                : "너무 오래 두어 겉이 말랐어요";
            Grade(score, note);
        }

        public override (int, string) Timeout()
        {
            Commit();
            return (phase == Phase.Wrap ? 0 : 50, "랩을 씌우고 몇 시간 이상 재워요");
        }

        public override void Skip() => S.Hours = 6;

        public override string Measure() => $"냉장 {hours:0}시간";

        public override void Gauges(List<Gauge> list)
        {
            if (phase == Phase.Wrap)
                list.Add(Plain("랩 씌우기", wrap, wrap > 0 ? "씌우는 중" : ""));
            else
                list.Add(Zone("재우는 시간", hours, 16, 4, 12, $"{hours:0.0}시간", "몇 시간 이상"));
        }

        public override Callout? Shout => phase == Phase.Rest && hours >= 4 && hours < 5 ? new Callout("4시간!", "#a8dcb0") : (Callout?)null;

        public override void Art(PixelCanvas a)
        {
            PulledPorkArt.Fridge(a, K.Time);
            float lift = phase == Phase.Out ? take * 30 : 0, shelf = PulledPorkArt.FridgeShelf - lift;
            // Tray on the lower shelf.
            a.FillRect(TrayX - 1, shelf - 7, TrayW + 2, 8, KitchenArt.Out);
            a.FillRect(TrayX, shelf - 6, TrayW, 6, Sh(KitchenArt.Steel, .55f, 0, 0));
            a.FillRect(TrayX, shelf - 6, TrayW, 1, KitchenArt.Steel[5]);
            PulledPorkArt.Shoulder(a, TrayX + TrayW / 2, shelf - 6 - 12 - 84 * .3f * .85f, 84, 12, S.Look, 5);
            if (wrap > 0)
                PulledPorkArt.Wrap(a, TrayX - 2, shelf - 66, (TrayW + 4) * wrap, 62);
            // Frost breath at the bottom of the open fridge.
            for (int i = 0; i < 3; i++)
            {
                float t = (K.Time * .4f + i * .33f) % 1;
                a.Ellipse(80 + i * 50, 168 - t * 8, 16 + t * 10, 3, Rgba(230, 244, 250, .12f * (1 - t)));
            }
        }

        public override void ArtTop(PixelCanvas a)
        {
            if (!Done && phase == Phase.Wrap && wrap <= 0)
                Arrow(a, TrayX + TrayW / 2, PulledPorkArt.FridgeShelf - 70);
        }
    }

    // ====================================================================== 3. 오븐 용기 · 사과주스 · 호일
    internal sealed class DishFoilGame : PulledGame
    {
        private enum Phase { Place, Juice, Foil }
        private static readonly Vector2 BottleAt = new Vector2(276, 70);
        private Phase phase;
        private float place, foil, pour, wait;
        private int juice, crimps;

        public DishFoilGame(KitchenContext k, PulledState s) : base(k, s)
        {
            S.Juice = 0;
            S.Crimps = 0;
        }

        public override void Update(float dt, bool active)
        {
            idle += dt;
            pour = Mathf.Max(0, pour - dt);
            wait = Mathf.Max(0, wait - dt);
            if (place > 0 && place < 1)
            {
                place = Mathf.Min(1, place + dt * 2.5f);
                if (place >= 1)
                    phase = Phase.Juice;
            }

            if (foil > 0 && foil < 1)
                foil = Mathf.Min(1, foil + dt * 2.5f);
            if (!active || Done || wait > 0)
                return;
            if (phase == Phase.Juice && Settled(juice, 80))
                phase = Phase.Foil;
            else if (phase == Phase.Foil && crimps >= 4)
                End();
        }

        public override void Down(Vector2 p) => Submit();

        public override void Submit()
        {
            if (Done || wait > 0)
                return;
            idle = 0;
            switch (phase)
            {
                case Phase.Place when place <= 0:
                    place = .01f;
                    K.Play(Sfx.Plop);
                    break;
                case Phase.Juice:
                    juice += 50;
                    S.Juice = juice;
                    pour = .45f;
                    K.Play(Sfx.Pour);
                    break;
                case Phase.Foil:
                    if (foil <= 0)
                    {
                        foil = .01f;
                        K.Play(Sfx.Peel);
                    }
                    else if (foil >= 1 && crimps < 4)
                    {
                        crimps++;
                        S.Crimps = crimps;
                        K.Play(Sfx.Tap);
                        if (crimps >= 4)
                            wait = .4f;
                    }

                    break;
            }

            Commit();
        }

        private void End()
        {
            int j = Band(juice, 80, 150, 30, 250), f = crimps >= 4 ? 100 : 60;
            int score = (j * 3 + f * 2) / 5;
            string note = score >= 90 ? "사과주스를 바닥에 조금 붓고 호일을 꼭 여몄어요"
                : j < 100 ? (juice < 80 ? "주스가 너무 적어 바닥이 탈 수 있어요" : "주스가 많아 고기가 삶아져요")
                : "호일이 덜 여며져 김이 새요";
            Grade(score, note);
        }

        public override (int, string) Timeout()
        {
            Commit();
            return ((int)phase * 25, "고기를 넣고, 사과주스를 조금, 호일로 덮어 여며요");
        }

        public override void Skip()
        {
            S.Juice = 100;
            S.Crimps = 4;
        }

        public override string Measure() => $"사과주스 {juice}ml · 호일 {crimps}/4";

        public override void Gauges(List<Gauge> list)
        {
            switch (phase)
            {
                case Phase.Place:
                    list.Add(Plain("고기 넣기", place, ""));
                    break;
                case Phase.Juice:
                    list.Add(Zone("사과주스", juice, 300, 80, 150, $"{juice}ml", "조금"));
                    break;
                default:
                    list.Add(Zone("호일 덮고 여미기", crimps, 4, 3.6f, 4, $"{crimps}/4", "네 귀퉁이"));
                    break;
            }
        }

        public override void Art(PixelCanvas a)
        {
            PulledPorkArt.DishBack(a, Dish.x, Dish.y, DishW, DishD, juice, K.Time);
            if (place > 0)
                ShoulderAt(a, Dish.x, Dish.y - 14 - (1 - place) * 40, S.Look, 0, .82f);
            PulledPorkArt.DishFront(a, Dish.x, Dish.y, DishW, DishD);
            if (foil > 0)
                PulledPorkArt.Foil(a, Dish.x, Dish.y, DishW, DishD, foil, crimps, 30);
            a.Blit(AppleJuice, BottleAt.x - 9, BottleAt.y - 23);
            if (place <= 0)
                ShoulderAt(a, 52, 150, S.Look, 0, .6f);
        }

        public override void ArtTop(PixelCanvas a)
        {
            if (Done)
                return;
            if (phase == Phase.Place && place <= 0)
                Arrow(a, 52, 138);
            else if (phase == Phase.Juice)
            {
                if (pour > 0)
                {
                    a.BlitRotated(AppleJuice, 228, 54, -2.1f, -9, -23);
                    for (int y = 64; y < Dish.y + 14; y++)
                        a.FillRect(212 - (y - 64) * .3f, y, 2, 1, PulledPorkArt.Juice, .8f);
                }
                else
                    Arrow(a, BottleAt.x, BottleAt.y - 28);
            }
            else if (phase == Phase.Foil && foil >= 1 && crimps < 4)
            {
                float x = crimps % 2 == 0 ? Dish.x - DishW / 2 : Dish.x + DishW / 2, y = crimps < 2 ? Dish.y - DishD / 2 : Dish.y + DishD / 2;
                a.BlitScaled(HandDown, x - 12, y - 26, 24, 26);
            }
        }
    }

    // ====================================================================== 4. 140~150도 오븐
    internal sealed class SlowRoastGame : PulledGame
    {
        private enum Phase { Dial, Load, Roast, Out }
        private Phase phase;
        private int temp = 100;
        private float slide, hours, door, peek, steam;

        public SlowRoastGame(KitchenContext k, PulledState s) : base(k, s)
        {
            S.Temp = temp;
            S.RoastH = 0;
            S.Tender = 0;
        }

        private float Rate => temp / 145f * (S.Crimps >= 3 ? 1 : .88f) * (S.Juice > 30 ? 1 : .9f) / 4.5f;

        public override void Update(float dt, bool active)
        {
            idle += dt;
            peek = Mathf.Max(0, peek - dt);
            if (phase == Phase.Load && slide > 0)
            {
                slide = Mathf.Min(1, slide + dt * 1.6f);
                if (slide >= 1)
                    phase = Phase.Roast;
                return;
            }

            if (phase == Phase.Out)
            {
                door = Mathf.Min(1, door + dt * 2);
                if (door >= 1)
                    End();
                return;
            }

            if (!active || Done)
                return;
            if (phase == Phase.Dial && Settled(temp, 140))
                phase = Phase.Load;
            else if (phase == Phase.Roast)
            {
                // A peek costs a little heat.
                hours += dt * .5f * (peek > 0 ? .6f : 1);
                S.RoastH = hours;
                S.Tender = hours * Rate;
                steam -= dt;
                if (steam <= 0)
                {
                    steam = .3f;
                    K.Parts.Emit(OvenArt.Cx + (R - .5f) * 90, OvenArt.RackY(false) - 18, (R - .5f) * 6, -10 - R * 8, Rgba(235, 230, 220, .25f), 1.2f, -5, 2,
                        float.NaN, false, true);
                }

                if (S.Tender > 1.45f)
                    Submit();
                Commit();
            }
        }

        public override void Down(Vector2 p)
        {
            if (Done)
                return;
            if (phase == Phase.Dial && Near(p, OvenArt.Dial.x, OvenArt.Dial.y, 18, 18))
            {
                Turn(p.x < OvenArt.Dial.x ? -10 : 10);
                return;
            }

            // Looking through the window lifts the foil corner for a moment: 중간에 상태 확인.
            if (phase == Phase.Roast && p.x > OvenArt.WinX0 && p.x < OvenArt.WinX1 && p.y > OvenArt.WinY0 && p.y < OvenArt.WinY1)
            {
                peek = 1.2f;
                K.Play(Sfx.Tap);
                return;
            }

            Submit();
        }

        public override void Submit()
        {
            if (Done)
                return;
            switch (phase)
            {
                case Phase.Dial:
                    Turn(10);
                    break;
                case Phase.Load when slide <= 0:
                    slide = .01f;
                    K.Play(Sfx.Tap);
                    break;
                case Phase.Roast:
                    phase = Phase.Out;
                    K.Play(Sfx.Tap);
                    break;
            }
        }

        private void Turn(int by)
        {
            idle = 0;
            temp = Mathf.Clamp(temp + by, 100, 250);
            S.Temp = temp;
            K.Play(Sfx.Tick);
            Commit();
        }

        private void End()
        {
            S.RoastH = hours;
            int t = Band(temp, 140, 150, 120, 170), tender = Band(S.Tender, .85f, 1.05f, .65f, 1.25f);
            int score = (t * 2 + tender * 3) / 5;
            string note = score >= 90 ? $"{temp}도에서 {hours:0.#}시간, 포크로 쉽게 찢어질 만큼 부드러워요"
                : tender < 100 ? (S.Tender < .85f ? "덜 익어 포크로 잘 안 찢어져요" : "너무 오래 익혀 고기가 퍽퍽해요")
                : temp < 140 ? "온도가 낮아 오래 걸려요" : "온도가 높아 겉이 말라요";
            Grade(score, note);
        }

        public override (int, string) Timeout()
        {
            Commit();
            return (phase >= Phase.Roast ? 40 : 10, "140~150도에 넣고, 부드러워지면 꺼내요");
        }

        public override void Skip()
        {
            S.Temp = 145;
            S.RoastH = 4.5f;
            S.Tender = 1;
        }

        public override string Measure() => $"오븐 {temp}도 · {hours:0.0}시간 · 부드러움 {S.Tender * 100:0}%";

        public override void Gauges(List<Gauge> list)
        {
            switch (phase)
            {
                case Phase.Dial:
                    list.Add(Zone("오븐 온도", temp, 200, 140, 150, $"{temp}도", "140~150도"));
                    break;
                case Phase.Load:
                    list.Add(Plain("오븐에 넣기", slide, $"{temp}도"));
                    break;
                default:
                    list.Add(Zone("포크 테스트 · 부드러움", S.Tender, 1.5f, .85f, 1.05f, $"{hours:0.0}시간", "쉽게 찢어짐"));
                    break;
            }
        }

        public override Callout? Shout =>
            phase == Phase.Roast && S.Tender >= .85f && S.Tender <= 1.05f ? new Callout("꺼내기!", "#a8dcb0") : (Callout?)null;

        public override void Art(PixelCanvas a)
        {
            float heat = Mathf.Clamp01((temp - 90) / 160f);
            OvenArt.Back(a, heat, true, K.Time);
            if (phase >= Phase.Load && slide > 0 || phase > Phase.Load)
            {
                float sl = phase == Phase.Load ? 1 - slide : 0;
                float cx = OvenArt.Cx, cy = OvenArt.RackY(false) - 16 + sl * 20;
                PulledPorkArt.DishBack(a, cx, cy, 108, 20, S.Juice, K.Time);
                if (peek > 0)
                    PulledPorkArt.Shoulder(a, cx, cy - 6, 76, 14, S.Look, 5);
                PulledPorkArt.DishFront(a, cx, cy, 108, 20, 12);
                PulledPorkArt.Foil(a, cx, cy, 108, 20, peek > 0 ? .45f : 1, S.Crimps, 16);
            }

            OvenArt.Glow(a, phase == Phase.Roast ? heat : 0, K.Time);
            float open = phase == Phase.Load && slide > 0 ? (slide < .75f ? 1 : (1 - slide) / .25f) : phase == Phase.Out ? door : peek > 0 ? .4f : 0;
            OvenArt.Front(a, temp, temp > 100, K.Time, open);
        }

        public override void ArtTop(PixelCanvas a)
        {
            if (!Done && phase == Phase.Dial)
                Arrow(a, OvenArt.Dial.x, OvenArt.Dial.y - 14);
        }
    }

    // ====================================================================== 5. 식혀서 포크 두 개로 찢기
    internal sealed class ShredGame : PulledGame
    {
        private enum Phase { Rest, Shred }
        private Phase phase;
        private float minutes, pull, wait, puff;
        private int pulls;

        public ShredGame(KitchenContext k, PulledState s) : base(k, s)
        {
            S.RestMin = 0;
            S.Shred = 0;
        }

        private float Shred => pulls * .1f;
        private float Hot => Mathf.Clamp01(1 - minutes / 18f);

        public override void Update(float dt, bool active)
        {
            idle += dt;
            pull = Mathf.Max(0, pull - dt);
            wait = Mathf.Max(0, wait - dt);
            puff -= dt;
            if (puff <= 0)
            {
                puff = .12f + (1 - Hot) * .5f;
                if (Hot > .1f)
                    K.Parts.Emit(Dish.x - 20 + (R - .5f) * 60, Dish.y - 20, (R - .5f) * 8, -14 - R * 10, Rgba(240, 236, 228, .35f * Hot), 1.2f, -5, 2,
                        float.NaN, false, true);
            }

            if (!active || Done || wait > 0)
                return;
            if (phase == Phase.Rest)
            {
                minutes += dt * 2;
                S.RestMin = minutes;
                if (minutes > 40)
                    Submit();
            }
            else if (Shred >= .999f || Settled(Shred, .9f))
                End();
        }

        public override void Down(Vector2 p) => Submit();

        public override void Submit()
        {
            if (Done || wait > 0)
                return;
            idle = 0;
            if (phase == Phase.Rest)
            {
                phase = Phase.Shred;
                wait = .5f;
                K.Play(Sfx.Tap);
            }
            else if (pulls < 10)
            {
                pulls++;
                S.Shred = Shred;
                pull = .3f;
                K.Play(Sfx.Peel);
                for (int i = 0; i < 4; i++)
                    K.Parts.Emit(Dish.x + 4, Dish.y - 8, 20 + R * 30, -20 - R * 20, Hex("#c99068"), .4f, 200, 1, Dish.y + 4, true);
            }

            Commit();
        }

        private void End()
        {
            int rest = Band(minutes, 8, 15, 4, 25), shred = Band(Shred, .9f, 1, .6f, 1);
            int score = (rest * 2 + shred * 3) / 5;
            string note = score >= 90 ? "잠시 식혀 육즙을 가두고 결대로 잘게 찢었어요"
                : rest < 100 ? (minutes < 8 ? "너무 뜨거울 때 찢어 육즙이 날아갔어요" : "너무 식혀 결이 잘 안 풀려요")
                : "덜 찢어 큰 덩어리가 남았어요";
            Grade(score, note);
        }

        public override (int, string) Timeout()
        {
            Commit();
            return (phase == Phase.Rest ? 0 : pulls * 5, "10분쯤 식히고 포크로 찢어요");
        }

        public override void Skip()
        {
            S.RestMin = 10;
            S.Shred = 1;
        }

        public override string Measure() => $"식힘 {minutes:0}분 · 찢기 {Shred * 100:0}%";

        public override void Gauges(List<Gauge> list)
        {
            if (phase == Phase.Rest)
                list.Add(Zone("식히는 시간", minutes, 30, 8, 15, $"{minutes:0}분", "잠시 · 10분쯤"));
            else
                list.Add(Zone("포크로 찢기", Shred, 1, .9f, 1, $"{Shred * 100:0}%", "잘게"));
        }

        public override void Art(PixelCanvas a)
        {
            PulledPorkArt.DishBack(a, Dish.x, Dish.y, DishW, DishD, S.Juice * .7f + 30, K.Time);
            float sh = Mathf.Min(1, Shred);
            if (sh < 1)
                ShoulderAt(a, Dish.x - 14, Dish.y - 14, S.Look, sh * .95f, .82f);
            if (sh > 0)
                PulledPorkArt.Pulled(a, Dish.x + 30 - sh * 26, Dish.y + 2, 18 + sh * 40, 6 + sh * 10, sh, 0, S.Bark, 11);
            PulledPorkArt.DishFront(a, Dish.x, Dish.y, DishW, DishD);
        }

        public override void ArtTop(PixelCanvas a)
        {
            if (Done || phase != Phase.Shred)
                return;
            // Two forks: one holds the meat, the other pulls along the grain.
            float sh = Mathf.Min(1, Shred), edge = Dish.x - 14 + 52 - sh * 99;
            float apart = pull > 0 ? (1 - pull / .3f) * 14 : 0;
            a.BlitRotated(PulledPorkArt.Fork, edge - 6, Dish.y - 30, .25f, -4.5f, -22);
            a.BlitRotated(PulledPorkArt.Fork, edge + 6 + apart, Dish.y - 30, -.35f, -4.5f, -22);
        }
    }

    // ====================================================================== 6. 바비큐 소스와 육즙
    internal sealed class SauceMixGame : PulledGame
    {
        private enum Phase { Sauce, Juice, Mix }
        private static readonly Vector2 BottleAt = new Vector2(278, 66), PoolAt = new Vector2(96, 112);
        private Phase phase;
        private int sauce, ladles, strokes;
        private float act, wait;

        public SauceMixGame(KitchenContext k, PulledState s) : base(k, s)
        {
            S.Sauce = 0;
            S.Moist = 0;
            S.Mixed = 0;
        }

        private float Moist => sauce * .1f + ladles * .15f;

        public override void Update(float dt, bool active)
        {
            idle += dt;
            act = Mathf.Max(0, act - dt);
            wait = Mathf.Max(0, wait - dt);
            if (!active || Done || wait > 0)
                return;
            if (phase == Phase.Sauce && Settled(sauce, 5.5f))
                phase = Phase.Juice;
            else if (phase == Phase.Juice && Settled(Moist, .85f))
                phase = Phase.Mix;
            else if (phase == Phase.Mix && strokes >= 6)
                End();
        }

        public override void Down(Vector2 p) => Submit();

        public override void Submit()
        {
            if (Done || wait > 0)
                return;
            idle = 0;
            act = .35f;
            switch (phase)
            {
                case Phase.Sauce:
                    sauce++;
                    K.Play(Sfx.Drip);
                    break;
                case Phase.Juice:
                    ladles++;
                    K.Play(Sfx.Pour);
                    break;
                default:
                    strokes++;
                    K.Play(Sfx.Stir);
                    if (strokes >= 6)
                        wait = .4f;
                    break;
            }

            S.Sauce = sauce;
            S.Moist = Moist;
            S.Mixed = strokes / 6f;
            Commit();
        }

        private void End()
        {
            int sc = Band(sauce, 5, 7, 3, 9), moist = Band(Moist, .85f, 1.05f, .6f, 1.3f), mix = Band(strokes, 6, 99, 4, 99);
            int score = (sc * 2 + moist * 2 + mix) / 5;
            string note = score >= 90 ? "소스와 육즙이 고루 배어 촉촉해요"
                : moist < 100 ? (Moist < .85f ? "아직 퍽퍽해요. 육즙을 더 넣어요" : "국물이 많아 질척해요")
                : "소스 양이 맞지 않아요";
            Grade(score, note);
        }

        public override (int, string) Timeout()
        {
            Commit();
            return ((int)phase * 25, "소스를 넣고, 육즙으로 촉촉하게, 섞어요");
        }

        public override void Skip()
        {
            S.Sauce = 6;
            S.Moist = .95f;
            S.Mixed = 1;
        }

        public override string Measure() => $"바비큐 소스 {sauce}큰술 · 육즙 {ladles}숟갈 · 촉촉함 {Moist * 100:0}%";

        public override void Gauges(List<Gauge> list)
        {
            switch (phase)
            {
                case Phase.Sauce:
                    list.Add(Zone("바비큐 소스", sauce, 10, 5.5f, 6.5f, $"{sauce}큰술", "6큰술"));
                    break;
                case Phase.Juice:
                    list.Add(Zone("육즙 넣기 · 촉촉함", Moist, 1.5f, .85f, 1.05f, $"{Moist * 100:0}%", "촉촉"));
                    break;
                default:
                    list.Add(Zone("섞기", strokes, 6, 5.4f, 6, $"{strokes}/6", "고루"));
                    break;
            }
        }

        public override void Art(PixelCanvas a)
        {
            float pool = Mathf.Max(0, S.Juice * .7f + 30 - ladles * 25);
            PulledPorkArt.DishBack(a, Dish.x, Dish.y, DishW, DishD, pool, K.Time);
            float mixed = strokes / 6f;
            PulledPorkArt.Pulled(a, Dish.x + 4, Dish.y + 2, 58, 16, 1, Moist, S.Bark, 11, Mathf.Max(mixed, .25f));
            // Unmixed sauce sitting on top in dark glossy ribbons.
            if (sauce > 0 && mixed < 1)
                for (int i = 0; i < sauce * 3; i++)
                {
                    float x = Dish.x - 30 + Hash(i, 3) * 70, y = Dish.y - 14 + Hash(i, 5) * 14;
                    a.Ellipse(x, y, 4 * (1 - mixed) + 1, 1.5f, PulledPorkArt.Bbq);
                    a.FillRect(Mathf.Round(x - 2), Mathf.Round(y - 1), 2, 1, Hex("#c86a50"), 1 - mixed);
                }

            PulledPorkArt.DishFront(a, Dish.x, Dish.y, DishW, DishD);
            a.Blit(PulledPorkArt.BbqBottle, BottleAt.x - 9, BottleAt.y - 23);
        }

        public override void ArtTop(PixelCanvas a)
        {
            if (Done)
                return;
            switch (phase)
            {
                case Phase.Sauce:
                    if (act > 0)
                    {
                        a.BlitRotated(PulledPorkArt.BbqBottle, Dish.x + 30, Dish.y - 48, -2.4f, -9, -23);
                        for (int y = (int)Dish.y - 34; y < Dish.y - 12; y++)
                            a.FillRect(Dish.x + 16, y, 2, 1, PulledPorkArt.Bbq);
                    }
                    else
                        Arrow(a, BottleAt.x, BottleAt.y - 28);
                    break;
                case Phase.Juice:
                    // Spooning the juices from the corner of the dish over the meat.
                    DongpoArt.Spoon(a, act > 0 ? Dish.x : PoolAt.x, act > 0 ? Dish.y - 14 : PoolAt.y, PulledPorkArt.Juice, act > 0 ? 1 - act / .35f : 0);
                    break;
                default:
                {
                    float ang = K.Time * (act > 0 ? 9 : 3);
                    a.BlitRotated(PulledPorkArt.Fork, Dish.x + Mathf.Cos(ang) * 30, Dish.y - 24 + Mathf.Sin(ang) * 5, .3f, -4.5f, -22);
                    a.BlitRotated(PulledPorkArt.Fork, Dish.x - Mathf.Cos(ang) * 30, Dish.y - 24 - Mathf.Sin(ang) * 5, -.3f, -4.5f, -22);
                    break;
                }
            }
        }
    }

    // ====================================================================== 7. 번 굽고 쌓기
    internal sealed class BunGame : PulledGame
    {
        private enum Phase { Toast, Flip, Build }
        private static readonly Vector2 Plate = new Vector2(272, 150);
        private Phase phase;
        private float toast, flip, wait, melt, sizzle;
        private int built;

        public BunGame(KitchenContext k, PulledState s) : base(k, s)
        {
            S.Toast = 0;
            S.Built = 0;
        }

        public override void Update(float dt, bool active)
        {
            sizzle -= dt;
            wait = Mathf.Max(0, wait - dt);
            if (built >= 3)
                melt = Mathf.Min(1, melt + dt * .8f);
            if (phase == Phase.Flip)
            {
                flip = Mathf.Min(1, flip + dt * 2);
                if (flip >= 1)
                    phase = Phase.Build;
                return;
            }

            if (!active || Done)
                return;
            if (phase == Phase.Toast)
            {
                toast += dt * .16f;
                S.Toast = toast;
                Smoke(dt, toast * .6f, toast > 1);
                if (sizzle <= 0)
                {
                    K.Play(Sfx.Sizzle);
                    sizzle = 1.1f;
                }

                if (toast > 1.4f)
                    Submit();
                Commit();
            }
            else if (phase == Phase.Build && built >= 4 && wait <= 0)
                End();
        }

        public override void Down(Vector2 p) => Submit();

        public override void Submit()
        {
            if (Done || wait > 0)
                return;
            if (phase == Phase.Toast)
            {
                phase = Phase.Flip;
                K.Play(Sfx.Flip);
            }
            else if (phase == Phase.Build && built < 4)
            {
                built++;
                S.Built = built;
                K.Play(built == 2 ? Sfx.Plop : Sfx.Tap);
                if (built >= 4)
                    wait = .6f;
                Commit();
            }
        }

        private void End()
        {
            int score = Band(toast, .45f, .75f, .25f, 1);
            string note = score >= 90 ? "번을 가볍게 구워 고기와 치즈를 올렸어요"
                : toast < .45f ? "번이 덜 구워져 소스에 눅눅해져요"
                : "번이 너무 구워져 딱딱해요";
            Grade(score, note);
        }

        public override (int, string) Timeout()
        {
            S.Built = built;
            Commit();
            return (phase == Phase.Toast ? 0 : 40 + built * 10, "가볍게 구워 꺼내고, 번 · 고기 · 치즈 · 번으로 쌓아요");
        }

        public override void Skip()
        {
            S.Toast = .6f;
            S.Built = 4;
        }

        public override string Measure() => $"번 굽기 {toast * 100:0}% · 쌓기 {built}/4";

        public override void Gauges(List<Gauge> list)
        {
            if (phase == Phase.Toast)
                list.Add(Zone("번 굽기", toast, 1.4f, .45f, .75f, $"{toast * 100:0}%", "가볍게"));
            else
                list.Add(Plain(built < 4 ? $"쌓기 · {new[] { "아래 번", "풀드포크", "슬라이스 치즈", "위 번" }[built]}" : "쌓기", built / 4f, $"{built}/4"));
        }

        public override Callout? Shout => phase == Phase.Toast && toast >= .45f && toast <= .75f ? new Callout("노릇!", "#a8dcb0") : (Callout?)null;

        public override void Art(PixelCanvas a)
        {
            Stove.Draw(a, K.Time);
            // Two bun halves in the pan; cut side down while toasting, turned up to show the colour after.
            bool faceUp = phase != Phase.Toast && flip >= .5f;
            float squash = phase == Phase.Flip ? Mathf.Abs(1 - 2 * flip) : 1;
            for (int i = 0; i < 2; i++)
            {
                if (phase == Phase.Build && (i == 0 ? built >= 1 : built >= 4))
                    continue;
                float x = Pc.x - 26 + i * 52, y = Pc.y;
                if (faceUp)
                    PulledPorkArt.BunFace(a, x, y, 24, 15 * squash, toast, i * 7);
                else
                {
                    // The crust side: a golden dome (top bun) or flat pale base, the cut edge browning in a ring.
                    a.Ellipse(x, y + 2, 25, 16 * squash, KitchenArt.Out);
                    a.Ellipse(x, y + 1, 24, 15 * squash, PulledPorkArt.Shade(i == 1 ? Hex("#c97a32") : Hex("#e2b878"), .55f, (int)x, (int)y));
                    a.Ellipse(x - 5, y - 4 * squash, 12, 6 * squash, PulledPorkArt.Shade(i == 1 ? Hex("#e09a4a") : Hex("#ecc890"), .7f, (int)x, (int)y));
                    if (toast > .3f)
                        for (int k = 0; k < 40; k++)
                        {
                            float ang = k / 40f * Mathf.PI * 2;
                            a.FillRect(Mathf.Round(x + Mathf.Cos(ang) * 24), Mathf.Round(y + 1 + Mathf.Sin(ang) * 15 * squash), 1, 1,
                                Mix(Hex("#e0b070"), Hex("#7a3a12"), Mathf.Clamp01(toast - .3f)));
                        }
                }
            }

            // The board where the burger is built.
            a.FillRect(236, 128, 80, 32, KitchenArt.Out);
            a.FillRect(237, 129, 78, 30, Sh(KitchenArt.Board, .55f, 0, 0));
            a.FillRect(237, 129, 78, 2, Sh(KitchenArt.Board, .8f, 0, 0));
            if (built > 0)
                PulledPorkArt.Burger(a, Plate.x, Plate.y - 6, 56, built >= 2 ? 1 : 0, S.Moist * S.Mixed, S.Bark, built >= 3 ? Mathf.Max(.05f, melt) : 0, toast, built >= 4, 7);
        }

        public override void ArtTop(PixelCanvas a)
        {
            if (!Done && phase == Phase.Build && built < 4)
                Arrow(a, Plate.x, Plate.y - 44 - built * 6);
        }
    }
}
