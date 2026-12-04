using System.Collections.Generic;
using UnityEngine;
using static FantasyClinaryArk.Px;

namespace FantasyClinaryArk
{
    /// <summary>
    /// One A22 족발 as it is being made. The source gives the amounts (미박사태 1kg, 쌍화탕 150ml, 물 500ml, 진간장 70ml,
    /// 흑설탕 2.5큰술, 물엿 2큰술, 맛술 110ml, 굴소스 1큰술, 노추 3큰술, 마늘 한 줌, 데칠 때 소금 1작은술), the order and the
    /// times (추가 돌면 35분, 뚜껑 열고 5~10분). Decided here: '자작하게 잠길 정도' = 물 1.25L, 데치기 = 끓어오른 뒤 5분,
    /// '물을 조금' = 100ml씩, '어느 정도 잠기면' = 고기의 70~80%, '조금 식힌 다음' = 15분쯤(손으로 만질 수 있을 때), 썰기 = 8~10조각.
    /// </summary>
    internal sealed class JbState
    {
        public JbLook L = Full();
        public float BlanchMin = 5, CookMin = 35, ReduceMin = 7, Cover = .73f;
        public int Slices = 9;
        public float Crumble;
        public System.Action Changed;

        public static JbLook Full() => new JbLook
        {
            Meat = 1, Blanch = 1, Water = 0, Salt = 1, Sauces = 8, Extra = 300, Nochu = 3, Braise = 1, Glaze = 1, Cool = 1
        };

        public void Reset()
        {
            L = new JbLook();
            BlanchMin = CookMin = ReduceMin = Cover = Crumble = 0;
            Slices = 0;
            Changed?.Invoke();
        }

        /// <summary>The result card's one line: the few amounts that make this dish. It has to fit the card (the sim measures it).</summary>
        public string Summary() =>
            $"데치기 {BlanchMin:0}분 · 압력 {CookMin:0}분 · 졸이기 {ReduceMin:0}분 · {Slices}조각";
    }

    internal static class Jokbal
    {
        public static PotatoKitchen.CustomCourse Course(Recipe recipe)
        {
            var s = new JbState();
            var course = new PotatoKitchen.CustomCourse
            {
                Dish = "족발",
                Stage = recipe.Id,
                FinishLabel = "완성된 족발 보기",
                GoodLine = "껍질은 쫀득하고 윤기가 흐르고, 살은 결대로 촉촉해. 식혀서 썬 덕에 한 점도 안 부서졌네!",
                BadLine = "음… 색이 옅거나 너무 졸았어. 노추는 고기 넣은 뒤에, 썰기 전엔 조금 식히기!",
            };
            s.Changed = () => course.Measure = s.Summary();
            course.Reset = s.Reset;
            course.DrawResult = (art, k) =>
            {
                JbGame.Served(art, s, 160, 100, 1, k.Time);
                k.Parts.Draw(art);
            };
            course.Steps = new[]
            {
                new PotatoKitchen.StepDef
                {
                    Name = "미박사태 소금물에 데치기", Time = 60, Stove = true, Demo = PotatoKitchen.Demo.Tap,
                    Make = k => new JbBlanchGame(k, s),
                    Desc = "냄비에 미박사태 1kg을 넣고 물을 자작하게 잠길 만큼(1.25L, 한 번에 250ml) 부어요. 소금 1작은술을 넣고 끓여요. 끓어오른 뒤 5분쯤 데치면 건져요. 물 양과 데치는 시간은 원문에 없어 정했어요.",
                    Hint = "고기 → 물 5번(1.25L) → 소금 1작은술 → 끓고 5분에 누르기", Clue = "원문 1 · 미박 사태를 소금물에 한 번 데칩니다 (자작하게 잠길 정도, 소금 1ts)"
                },
                new PotatoKitchen.StepDef
                {
                    Name = "소스 전부 압력솥에 (노추 빼고)", Time = 50, Demo = PotatoKitchen.Demo.Tap,
                    Make = k => new JbSauceGame(k, s),
                    Desc = "미리 계량해 둔 소스를 한 번 누를 때마다 하나씩 압력솥에 부어요: 쌍화탕 1병, 물 500ml, 진간장 70ml, 흑설탕 2.5큰술, 물엿 2큰술, 맛술 110ml, 굴소스 1큰술, 마늘 한 줌. 노추는 4단계에서 넣으니 여덟 가지에서 멈춰요.",
                    Hint = "8번 누르기 (노추는 아직)", Clue = "원문 2 · 데친 이후 소스를 전부 압력솥에 넣습니다 (노추 제외)"
                },
                new PotatoKitchen.StepDef
                {
                    Name = "미박사태 넣고 물 조금 더", Time = 45, Demo = PotatoKitchen.Demo.Tap,
                    Make = k => new JbMeatInGame(k, s),
                    Desc = "데친 고기를 압력솥에 넣어요. 소스에 고기가 다 잠기지 않으니 물을 한 번에 100ml씩 조금 넣어 고기의 70~80%가 잠기게 해요. 100ml와 70~80%는 원문에 없어 정했어요.",
                    Hint = "고기 넣기 → 물 100ml씩 → 70~80% 잠기면 멈추기", Clue = "원문 3 · 미박사태를 넣습니다. 고기가 너무 잠겨있지 않다면 물을 조금 넣으세요"
                },
                new PotatoKitchen.StepDef
                {
                    Name = "노추 3큰술 넣기", Time = 35, Demo = PotatoKitchen.Demo.Tap,
                    Make = k => new JbNochuGame(k, s),
                    Desc = "고기가 어느 정도 잠겼으니 노추 3큰술을 넣어요. 국물이 검붉게 변해 족발 색이 나요.",
                    Hint = "노추 3큰술", Clue = "원문 4 · 고기가 어느정도 잠기면 노추를 넣습니다"
                },
                new PotatoKitchen.StepDef
                {
                    Name = "뚜껑 닫고 센불, 추가 돌면 35분", Time = 60, Stove = true, Demo = PotatoKitchen.Demo.Tap,
                    Make = k => new JbPressureGame(k, s),
                    Desc = "압력솥 뚜껑을 닫아 손잡이를 맞추고 센불로 끓여요. 추가 돌면 눌러 압력을 유지하는 불로 낮추고 35분을 재요. 불 조절은 기기 설명서를 따라요. 이후, 35분이 되면 눌러서 불을 꺼요.",
                    Hint = "뚜껑 → 추가 돌면 누르기 → 35분에 누르기", Clue = "원문 5 · 압력솥을 닫고 센불로 끓이다가 추가 돌아가기 시작하면 약 35분간 끓입니다"
                },
                new PotatoKitchen.StepDef
                {
                    Name = "뚜껑 열어 5~10분 졸이기", Time = 60, Stove = true, Demo = PotatoKitchen.Demo.Tap,
                    Make = k => new JbReduceGame(k, s),
                    Desc = "사용하는 압력솥 설명서에 맞춰 압력을 빼요. 임의로 추를 들지 않아요. 압력 핀이 내려가면 뚜껑을 열고 5~10분 더 졸여요. 국물이 줄며 고기에 윤기가 돌면 눌러서 불을 꺼요. 압력 빼는 순서는 쓰는 압력솥 설명서를 따라요.",
                    Hint = "압력 빼기 → 핀이 내려가면 열기 → 5~10분에 누르기", Clue = "원문 6 · 35분이 지나면 압력을 뺀 뒤 뚜껑을 열고 5~10분 동안 더 졸여줍니다"
                },
                new PotatoKitchen.StepDef
                {
                    Name = "조금 식힌 다음 칼로 썰기", Time = 60, Demo = PotatoKitchen.Demo.Tap,
                    Make = k => new JbSliceGame(k, s),
                    Desc = "꺼내자마자 썰면 족발이 부서져요. 김이 잦아들고 손으로 만질 수 있을 만큼(15분쯤) 식으면 눌러서 썰기 시작해요. 한 번 누를 때마다 한 조각씩, 8~10조각으로 썰어요. 식히는 시간과 조각 수는 원문에 없어 정했어요.",
                    Hint = "식으면 누르기 → 8~10번 썰기", Clue = "원문 7 · 꺼내자 마자 자르면 부서지니, 조금 식힌 다음 칼로 썰어서 드시면 됩니다"
                }
            };
            course.Measure = s.Summary();
            return course;
        }
    }

    // ====================================================================== shared
    internal abstract class JbGame : LabGame
    {
        protected readonly JbState S;
        protected static readonly Vector2 PotC = new Vector2(134, 92), CookC = new Vector2(122, 94), KnobAt = new Vector2(34, 150), ClockAt = new Vector2(40, 80);
        protected const float Rx = 50, Ry = 20, Depth = 32;
        private static PixelSprite board;

        protected JbGame(KitchenContext k, JbState s) : base(k) => S = s;

        protected override void Commit() => S.Changed?.Invoke();

        /// <summary>How much of the meat is under the liquid (0-1), from what is in the cooker.</summary>
        protected static float CoverOf(JbLook l) => Mathf.Clamp01(.52f * Mathf.Min(1, (JokbalArt.Volume(new JbLook { Sauces = l.Sauces })) / 912f) + l.Extra * .0007f + l.Nochu * .004f);

        /// <summary>The pressure cooker with whatever is in it (and the meat, once it is in).</summary>
        protected void Cooker(PixelCanvas a, bool fire, float boil, bool meat, float level = -1)
        {
            if (fire || boil > 0)
                PuddingArt.Burner(a, CookC.x, CookC.y + 14, Rx - 8, Ry - 4, fire, K.Time);
            JbLook l = S.L;
            float lv = level >= 0 ? level : Mathf.Clamp01(JokbalArt.Volume(l) / 1300f);
            JokbalArt.Cooker(a, CookC.x, CookC.y, Rx, Ry, Depth + 6, c =>
            {
                if (l.Sauces > 0 || meat)
                    JokbalArt.Contents(c, CookC.x, CookC.y + 2, Rx - 6, Ry - 5, l, JokbalArt.SauceColor(l), lv, meat ? CoverOf(l) : 0, boil, K.Time, meat);
            });
        }

        protected static void Board(PixelCanvas a, float x, float y)
        {
            board ??= KitchenArt.CuttingBoard(150, 70);
            a.Blit(board, x, y);
        }

        protected static void Stream(PixelCanvas a, float x, float y0, float y1, Color32 c, float w = 2)
        {
            for (float y = y0; y < y1; y++)
            {
                a.FillRect(Mathf.Round(x) - 1, y, w + 2, 1, KitchenArt.Out, .35f);
                a.FillRect(Mathf.Round(x), y, w, 1, c);
            }
        }

        /// <summary>
        /// The finished plate: 족발 slices fanned in two overlapping rows over a little of the glaze
        /// Drawn from the state the steps left (colour, gloss, how many slices, whether they broke).
        /// </summary>
        public static void Served(PixelCanvas a, JbState s, float cx, float cy, float scale, float time)
        {
            JbLook l = s.L;
            EggplantArt.Plate(a, cx, cy, 92 * scale, 40 * scale);
            int n = Mathf.Clamp(s.Slices, 0, 14);
            float w = 38 * scale, h = 23 * scale;
            // The glaze pooled under the slices.
            if (l.Glaze > 0)
                TangsuyukArt.Soft(a, cx - 2 * scale, cy + 5 * scale, 56 * scale, 16 * scale, Hex("#6a2a10"), .45f + .3f * Mathf.Clamp01(l.Glaze));
            // Two rows of slices laid like fallen dominoes, each overlapping the one before it, curving slightly.
            int back = n / 2;
            for (int i = 0; i < n; i++)
            {
                bool front = i >= back;
                int k = front ? i - back : i;
                int row = front ? n - back : back;
                float step = 16 * scale;
                float x = cx - 6 * scale - (row - 1) * step / 2 + k * step + (front ? 8 * scale : 0);
                float y = cy + (front ? 10 : -10) * scale - Mathf.Sin((k + .5f) / row * Mathf.PI) * 3 * scale;
                JokbalArt.Slice(a, x, y, w, h, l, i * 7 + 3, s.Crumble);
            }

            // Glossy highlights where the glaze catches the light.
            for (int i = 0; i < n * 2 * Mathf.Clamp01(l.Glaze); i++)
            {
                float gx = cx - 50 * scale + Hash(i, 71) * 100 * scale, gy = cy - 14 * scale + Hash(73, i) * 28 * scale;
                a.Blend((int)gx, (int)gy, Hex("#ffe0b0"), .5f + .3f * Mathf.Sin(time * 2 + i));
            }
        }
    }

    // ====================================================================== 1. 소금물에 데치기
    internal sealed class JbBlanchGame : JbGame
    {
        private enum Phase { Meat, Water, Salt, Blanch }
        private static readonly Vector2 TrayAt = new Vector2(272, 132), JugAt = new Vector2(282, 78), SaltAt = new Vector2(232, 70);
        private Phase phase;
        private int meat, pours, salt;
        private float act, wait, fly, heat, lift;

        public JbBlanchGame(KitchenContext k, JbState s) : base(k, s)
        {
            S.L = new JbLook();
            S.BlanchMin = 0;
            S.Slices = 0;
            S.Crumble = 0;
        }

        private float Ml => pours * 250;
        private float Minutes => heat < .6f ? 0 : (heat - .6f) / .4f * 5;

        public override void Update(float dt, bool active)
        {
            idle += dt;
            act = Mathf.Max(0, act - dt);
            wait = Mathf.Max(0, wait - dt);
            if (fly > 0)
            {
                fly = Mathf.Min(1, fly + dt * 2);
                if (fly >= 1)
                {
                    fly = 0;
                    S.L.Meat = 1;
                    K.Play(Sfx.Plop);
                    Commit();
                }

                return;
            }

            if (lift > 0)
            {
                lift = Mathf.Min(1, lift + dt * 1.6f);
                if (lift >= 1)
                    End();
                return;
            }

            if (Done || !active || wait > 0)
                return;
            switch (phase)
            {
                case Phase.Meat:
                    if (Settled(meat, .9f))
                        Next();
                    break;
                case Phase.Water:
                    if (Settled(Ml, 1200))
                        Next();
                    break;
                case Phase.Salt:
                    if (Settled(salt, .9f))
                        Next();
                    break;
                default:
                    heat = Mathf.Min(1.6f, heat + dt * .09f);
                    S.L.Blanch = Mathf.Clamp01((heat - .5f) / .5f);
                    S.BlanchMin = Minutes;
                    Commit();
                    if (heat >= 1.6f)
                        Submit();
                    break;
            }
        }

        private void Next()
        {
            phase++;
            wait = .45f;
        }

        public override void Down(Vector2 p) => Submit();

        public override void Submit()
        {
            if (Done || wait > 0 || fly > 0 || lift > 0)
                return;
            idle = 0;
            act = .4f;
            switch (phase)
            {
                case Phase.Meat:
                    if (meat >= 2)
                        return;
                    meat++;
                    fly = .01f;
                    break;
                case Phase.Water:
                    if (pours >= 8)
                        return;
                    pours++;
                    S.L.Water = Ml;
                    K.Play(Sfx.Pour);
                    break;
                case Phase.Salt:
                    if (salt >= 3)
                        return;
                    salt++;
                    S.L.Salt = salt;
                    K.Play(Sfx.Salt);
                    break;
                default:
                    lift = .01f;
                    K.Play(Sfx.Tick);
                    return;
            }

            Commit();
        }

        private void End()
        {
            int w = Band(Ml, 1200, 1300, 950, 1550, 70, 40), s = Band(salt, .9f, 1.1f, .9f, 2.1f, 70, 40), b = Band(heat, 1, 1.2f, .8f, 1.4f, 65, 35);
            int score = (w + s + b * 2) / 4;
            string note = score >= 90 ? $"물 {Ml / 1000:0.##}L에 소금 1작은술, 끓어오르고 {Minutes:0}분 데쳐 냈어요"
                : w < 100 ? Ml < 1200 ? "물이 모자라 고기가 다 잠기지 않았어요" : "물이 너무 많아요. 자작하게 잠길 만큼만"
                : s < 100 ? "소금은 1작은술이에요" : heat < 1 ? "덜 데쳐 잡내가 남아요" : "너무 오래 데쳐 고기 맛이 빠졌어요";
            Grade(score, note);
        }

        public override (int, string) Timeout()
        {
            S.L.Meat = 1;
            S.L.Blanch = Mathf.Max(S.L.Blanch, .5f);
            Commit();
            return ((int)phase * 15, "고기 → 물 5번 → 소금 → 끓고 5분");
        }

        public override void Skip()
        {
            S.L.Meat = 1;
            S.L.Blanch = 1;
            S.L.Salt = 1;
            S.BlanchMin = 5;
        }

        public override string Measure() => phase == Phase.Blanch ? (heat < .6f ? "데우는 중" : $"끓은 지 {Minutes:0}분") : $"물 {Ml:0}ml · 소금 {salt}작은술";

        public override void Gauges(List<Gauge> list)
        {
            switch (phase)
            {
                case Phase.Meat:
                    list.Add(Zone("미박사태 넣기", meat, 3, .9f, 1.1f, $"{meat}kg", "1kg"));
                    break;
                case Phase.Water:
                    list.Add(Zone("물 붓기", Ml, 2000, 1200, 1300, Ml >= 1200 ? $"{Ml:0}ml · 잠겼어요" : $"{Ml:0}ml", "자작하게 1.25L"));
                    break;
                case Phase.Salt:
                    list.Add(Zone("소금", salt, 3, .9f, 1.1f, $"{salt}작은술", "1작은술"));
                    break;
                default:
                    list.Add(Zone("데치기", heat, 1.6f, 1, 1.2f, heat < .6f ? (heat > .4f ? "기포가 올라와요" : "데우는 중") : $"끓은 지 {Minutes:0}분", "끓고 5분"));
                    break;
            }
        }

        public override Callout? Shout => phase == Phase.Blanch && heat >= 1 && heat <= 1.2f ? new Callout("건지기!", "#a8dcb0") : (Callout?)null;

        public override void Art(PixelCanvas a)
        {
            float boil = phase == Phase.Blanch ? Mathf.Clamp01((heat - .45f) * 3) : 0;
            PuddingArt.Burner(a, PotC.x, PotC.y + 12, Rx - 8, Ry - 4, phase == Phase.Blanch, K.Time);
            PuddingArt.Saucepan(a, PotC.x, PotC.y, Rx, Ry, Depth, Hex("#000000"), 0, 0, K.Time);
            float level = Mathf.Clamp01(Ml / 1250f);
            bool inPot = S.L.Meat > 0 && lift <= 0;
            Color32 water = Mix(JokbalArt.WaterC, Hex("#d8cfc0"), S.L.Blanch * .5f);
            if (inPot || Ml > 0)
                JokbalArt.Contents(a, PotC.x, PotC.y + 2, Rx - 6, Ry - 5, S.L, water, Ml > 0 ? .4f + .6f * level : 0, Mathf.Min(1, level) * .95f, boil, K.Time,
                    inPot, phase == Phase.Blanch ? Mathf.Clamp01((heat - .6f) * 2.5f) : 0);
            if (boil > .3f)
                JokbalTacoArt.Steam(a, PotC.x - 10, PotC.y - 20, 50, boil, K.Time);
            EggplantArt.Plate(a, TrayAt.x, TrayAt.y, 36, 15);
            if (S.L.Meat <= 0 && fly <= 0 || lift >= 1 || Done)
                JokbalArt.Shank(a, TrayAt.x, TrayAt.y - 7, 58, 26, S.L, 3);
            a.Blit(PuddingArt.Jug(1 - Mathf.Min(1, Ml / 2000f), JokbalArt.WaterC), JugAt.x - 17, JugAt.y - 20);
            JokbalArt.SaltDish(a, SaltAt.x, SaltAt.y, salt == 0);
            KimchiJeonArt.Knob(a, KnobAt.x, KnobAt.y, phase == Phase.Blanch ? 4 : 0);
        }

        public override void ArtTop(PixelCanvas a)
        {
            if (Done)
                return;
            if (fly > 0)
            {
                Vector2 p = Vector2.Lerp(TrayAt + new Vector2(0, -6), PotC + new Vector2(2, -4), fly) + new Vector2(0, -Mathf.Sin(fly * Mathf.PI) * 30);
                JokbalArt.Shank(a, p.x, p.y, 58 + fly * 10, 26 + fly * 2, S.L, 3);
                return;
            }

            if (lift > 0)
            {
                Vector2 p = Vector2.Lerp(PotC + new Vector2(2, -4), TrayAt + new Vector2(0, -6), lift) + new Vector2(0, -Mathf.Sin(lift * Mathf.PI) * 34);
                JokbalArt.Shank(a, p.x, p.y, 68 - lift * 10, 28 - lift * 2, S.L, 3);
                for (int i = 0; i < 3; i++)
                    a.FillRect(p.x - 10 + i * 9, p.y + 12 + (K.Time * 40 + i * 7) % 10, 1, 2, JokbalArt.WaterC, .8f);
                return;
            }

            if (wait > 0)
                return;
            float t = act > 0 ? 1 - act / .4f : 0;
            switch (phase)
            {
                case Phase.Meat:
                    Arrow(a, TrayAt.x, TrayAt.y - 22);
                    break;
                case Phase.Water:
                    if (act > 0)
                    {
                        a.BlitRotated(PuddingArt.Jug(.6f, JokbalArt.WaterC), PotC.x + 12, PotC.y - 44, -.9f, -2, -2);
                        Stream(a, PotC.x + 8, PotC.y - 38, PotC.y, JokbalArt.WaterC, 3);
                    }
                    else
                        Arrow(a, JugAt.x, JugAt.y - 26);
                    break;
                case Phase.Salt:
                    if (act > 0)
                    {
                        Vector2 p = Vector2.Lerp(SaltAt, PotC + new Vector2(-10, -14), t) + new Vector2(0, -Mathf.Sin(t * Mathf.PI) * 16);
                        DongpoArt.Spoon(a, p.x, p.y, Hex("#f4f2ee"), t > .8f ? 1 : 0, true);
                    }
                    else
                        Arrow(a, SaltAt.x, SaltAt.y - 12);
                    break;
            }
        }
    }

    // ====================================================================== 2. 소스 전부 (노추 빼고)
    internal sealed class JbSauceGame : JbGame
    {
        private static readonly Vector2[] Spots =
        {
            new Vector2(226, 74), new Vector2(256, 72), new Vector2(288, 74),
            new Vector2(226, 106), new Vector2(256, 106), new Vector2(288, 104),
            new Vector2(226, 138), new Vector2(256, 138), new Vector2(294, 146)
        };
        private int added;
        private float pour, wait;

        public JbSauceGame(KitchenContext k, JbState s) : base(k, s)
        {
            S.L.Sauces = 0;
            S.L.Extra = S.L.Nochu = 0;
        }

        public override void Update(float dt, bool active)
        {
            idle += dt;
            wait = Mathf.Max(0, wait - dt);
            if (pour > 0)
            {
                pour = Mathf.Min(1, pour + dt * 2.6f);
                if (pour >= 1)
                {
                    pour = 0;
                    S.L.Sauces = added;
                    if (added == 9)
                        S.L.Nochu = 3;
                    K.Play(added == 8 ? Sfx.Plop : Sfx.Pour);
                    Commit();
                }

                return;
            }

            if (Done || !active)
                return;
            if (Settled(added, 7.9f))
                End();
        }

        public override void Down(Vector2 p) => Submit();

        public override void Submit()
        {
            if (Done || pour > 0 || added >= 9)
                return;
            idle = 0;
            added++;
            pour = .01f;
        }

        private void End()
        {
            int score = added == 8 ? 100 : added == 9 ? 55 : added == 7 ? 60 : 35;
            string note = added == 8 ? "쌍화탕부터 마늘까지 여덟 가지를 다 넣고, 노추는 남겨 뒀어요"
                : added == 9 ? "노추까지 넣어 버렸어요. 노추는 고기를 넣은 다음이에요" : $"{JokbalArt.Names[added]}이(가) 빠졌어요";
            Grade(score, note);
        }

        public override (int, string) Timeout()
        {
            S.L.Sauces = Mathf.Max(added, 6);
            Commit();
            return (added * 8, "여덟 가지를 차례로, 노추는 빼고");
        }

        public override void Skip() => S.L.Sauces = 8;

        public override string Measure() => added < 9 ? $"{added}/8 · 다음 {JokbalArt.Names[Mathf.Min(8, added)]}" : "노추까지 들어갔어요";

        public override void Gauges(List<Gauge> list) =>
            list.Add(Zone("소스 넣기", added, 9, 7.9f, 8.1f, added >= 8 ? (added == 9 ? "노추까지!" : "8가지 다 넣음") : $"{added}/8 · 다음 {JokbalArt.Names[added]}", "8가지 (노추 빼고)"));

        public override Callout? Shout => added == 8 && pour <= 0 ? new Callout("노추는 아직!", "#a8dcb0") : (Callout?)null;

        public override void Art(PixelCanvas a)
        {
            Cooker(a, false, 0, false);
            for (int i = 0; i < 9; i++)
            {
                bool gone = i < added && !(i == added - 1 && pour > 0);
                if (i == added - 1 && pour > 0)
                    continue;
                JokbalArt.Prep(a, Spots[i].x, Spots[i].y, i, !gone);
            }

            // 노추 waits apart, on a little tray of its own for step 4.
            a.FillRect(Spots[8].x - 15, Spots[8].y + 7, 30, 2, KitchenArt.Out, .5f);
        }

        public override void ArtTop(PixelCanvas a)
        {
            if (Done)
                return;
            if (pour > 0)
            {
                int i = added - 1;
                Vector2 from = Spots[i], to = CookC + new Vector2(14, -34);
                float t = Mathf.Min(1, pour * 1.6f);
                Vector2 p = Vector2.Lerp(from, to, t) + new Vector2(0, -Mathf.Sin(t * Mathf.PI) * 14);
                JokbalArt.Prep(a, p.x, p.y, i, pour < .7f);
                if (pour > .5f)
                {
                    Color32 col = i == 7 ? JokbalArt.GarlicC : i == 1 ? JokbalArt.WaterC : JokbalArt.SauceColor(new JbLook { Sauces = i + 1 });
                    if (i == 7)
                        for (int k = 0; k < 4; k++)
                            JokbalArt.Clove(a, p.x - 4 + k * 3, p.y + 6 + (pour - .5f) * 50 + k * 3, 0, k);
                    else
                        Stream(a, p.x - 6, p.y + 4, CookC.y + 2, col, i == 1 ? 3 : 2);
                }

                return;
            }

            if (added < 8)
                Arrow(a, Spots[added].x, Spots[added].y - 22);
        }
    }

    // ====================================================================== 3. 고기 넣고 물 조금
    internal sealed class JbMeatInGame : JbGame
    {
        private static readonly Vector2 TrayAt = new Vector2(268, 136), JugAt = new Vector2(276, 78);
        private bool waterPhase;
        private int meat, cups;
        private float act, wait, fly;

        public JbMeatInGame(KitchenContext k, JbState s) : base(k, s)
        {
            S.L.Extra = 0;
            S.Cover = 0;
        }

        public override void Update(float dt, bool active)
        {
            idle += dt;
            act = Mathf.Max(0, act - dt);
            wait = Mathf.Max(0, wait - dt);
            if (fly > 0)
            {
                fly = Mathf.Min(1, fly + dt * 2);
                if (fly >= 1)
                {
                    fly = 0;
                    K.Play(Sfx.Plop);
                    S.Cover = CoverOf(S.L);
                    Commit();
                }

                return;
            }

            if (Done || !active || wait > 0)
                return;
            if (!waterPhase && Settled(meat, .9f))
            {
                waterPhase = true;
                wait = .45f;
            }
            else if (waterPhase && Settled(CoverOf(S.L) * 100, 70))
                End();
        }

        public override void Down(Vector2 p) => Submit();

        public override void Submit()
        {
            if (Done || wait > 0 || fly > 0)
                return;
            idle = 0;
            act = .4f;
            if (!waterPhase)
            {
                if (meat >= 1)
                    return;
                meat++;
                fly = .01f;
                return;
            }

            if (cups >= 8)
                return;
            cups++;
            S.L.Extra = cups * 100;
            S.Cover = CoverOf(S.L);
            K.Play(Sfx.Pour);
            Commit();
        }

        private void End()
        {
            float c = CoverOf(S.L) * 100;
            int score = Band(c, 70, 80, 62, 90, 70, 40);
            Grade(score, score >= 90 ? $"물 {cups * 100}ml를 더 넣어 고기가 {c:0}% 잠겼어요" : c < 70 ? "고기가 많이 드러나 윗면이 덜 익어요" : "물이 많아 국물이 싱거워져요");
        }

        public override (int, string) Timeout()
        {
            S.Cover = CoverOf(S.L);
            Commit();
            return (waterPhase ? 45 : 10, "고기 넣기 → 70~80% 잠길 때까지 물");
        }

        public override void Skip()
        {
            S.L.Extra = 300;
            S.Cover = CoverOf(S.L);
        }

        public override string Measure() => waterPhase ? $"물 {cups * 100}ml · 잠김 {CoverOf(S.L) * 100:0}%" : "고기 넣기";

        public override void Gauges(List<Gauge> list)
        {
            if (!waterPhase)
                list.Add(Zone("미박사태 넣기", meat, 2, .9f, 1.1f, meat > 0 ? "넣었어요" : "도마 위", "1덩이"));
            else
            {
                float c = CoverOf(S.L) * 100;
                list.Add(Zone("고기가 잠긴 정도", c, 100, 70, 80, $"{c:0}% · 물 {cups * 100}ml", "70~80%"));
            }
        }

        public override void Art(PixelCanvas a)
        {
            bool inPot = meat > 0 && fly <= 0;
            Cooker(a, false, 0, inPot);
            EggplantArt.Plate(a, TrayAt.x, TrayAt.y, 36, 15);
            if (meat == 0)
                JokbalArt.Shank(a, TrayAt.x, TrayAt.y - 7, 58, 26, S.L, 3);
            a.Blit(PuddingArt.Jug(1 - Mathf.Min(1, cups / 8f), JokbalArt.WaterC), JugAt.x - 17, JugAt.y - 20);
            JokbalArt.Prep(a, 294, 146, 8, true);
        }

        public override void ArtTop(PixelCanvas a)
        {
            if (Done)
                return;
            if (fly > 0)
            {
                Vector2 p = Vector2.Lerp(TrayAt + new Vector2(0, -6), CookC + new Vector2(4, -2), fly) + new Vector2(0, -Mathf.Sin(fly * Mathf.PI) * 32);
                JokbalArt.Shank(a, p.x, p.y, 58 + fly * 10, 26 + fly * 2, S.L, 3);
                return;
            }

            if (wait > 0)
                return;
            if (!waterPhase)
                Arrow(a, TrayAt.x, TrayAt.y - 22);
            else if (act > 0)
            {
                a.BlitRotated(PuddingArt.Jug(.5f, JokbalArt.WaterC), CookC.x + 22, CookC.y - 44, -.9f, -2, -2);
                Stream(a, CookC.x + 18, CookC.y - 38, CookC.y, JokbalArt.WaterC, 2);
            }
            else
                Arrow(a, JugAt.x, JugAt.y - 26);
        }
    }

    // ====================================================================== 4. 노추 3큰술
    internal sealed class JbNochuGame : JbGame
    {
        private static readonly Vector2 DishAt = new Vector2(270, 120);
        private int spoons;
        private float act, swirl;

        public JbNochuGame(KitchenContext k, JbState s) : base(k, s)
        {
            S.L.Nochu = 0;
        }

        public override void Update(float dt, bool active)
        {
            idle += dt;
            act = Mathf.Max(0, act - dt);
            swirl = Mathf.Max(0, swirl - dt * .5f);
            if (Done || !active)
                return;
            if (Settled(spoons, 2.9f))
                End();
        }

        public override void Down(Vector2 p) => Submit();

        public override void Submit()
        {
            if (Done || act > .1f || spoons >= 5)
                return;
            idle = 0;
            act = .45f;
            spoons++;
            S.L.Nochu = spoons;
            S.Cover = CoverOf(S.L);
            swirl = 1;
            K.Play(Sfx.Drip);
            Commit();
        }

        private void End()
        {
            int score = Band(spoons, 2.9f, 3.1f, 1.9f, 4.1f, 65, 35);
            Grade(score, score >= 90 ? "노추 3큰술로 국물이 검붉어졌어요" : spoons < 3 ? "색이 옅어 족발 빛이 덜 나요" : "노추가 많아 쓴맛이 나요");
        }

        public override (int, string) Timeout()
        {
            Commit();
            return (spoons * 25, "노추 3큰술");
        }

        public override void Skip() => S.L.Nochu = 3;

        public override string Measure() => $"노추 {spoons}큰술";

        public override void Gauges(List<Gauge> list) => list.Add(Zone("노추", spoons, 5, 2.9f, 3.1f, $"{spoons}큰술", "3큰술"));

        public override void Art(PixelCanvas a)
        {
            Cooker(a, false, 0, true);
            // The last spoonful spreads through the sauce in a dark swirl.
            if (swirl > 0)
                for (int i = 0; i < 40; i++)
                {
                    float ang = i * .35f + K.Time * 1.5f, r = 4 + i * .55f * (1.3f - swirl * .3f);
                    float x = CookC.x - 12 + Mathf.Cos(ang) * r, y = CookC.y + 4 + Mathf.Sin(ang) * r * .4f;
                    a.Blend((int)x, (int)y, JokbalArt.NochuC, .6f * swirl);
                }

            JokbalArt.Prep(a, DishAt.x, DishAt.y, 8, spoons < 3);
        }

        public override void ArtTop(PixelCanvas a)
        {
            if (Done)
                return;
            if (act > 0)
            {
                float t = 1 - act / .45f;
                Vector2 p = Vector2.Lerp(DishAt, CookC + new Vector2(-12, -14), t) + new Vector2(0, -Mathf.Sin(t * Mathf.PI) * 18);
                DongpoArt.Spoon(a, p.x, p.y, JokbalArt.NochuC, t > .8f ? 1 : 0);
            }
            else
                Arrow(a, DishAt.x, DishAt.y - 14);
        }
    }

    // ====================================================================== 5. 뚜껑 닫고 센불 → 추가 돌면 35분
    internal sealed class JbPressureGame : JbGame
    {
        private enum Phase { Lid, Heat, Cook }
        private Phase phase;
        private int lids;
        private float lid, pressure, minutes, wait;
        private float heatAtStart = -1;

        public JbPressureGame(KitchenContext k, JbState s) : base(k, s)
        {
            S.L.Braise = 0;
            S.CookMin = 0;
        }

        public override void Update(float dt, bool active)
        {
            idle += dt;
            wait = Mathf.Max(0, wait - dt);
            if (lids > 0)
                lid = Mathf.Min(1, lid + dt * 1.6f);
            if (Done || !active || wait > 0)
                return;
            switch (phase)
            {
                case Phase.Lid:
                    if (lid >= 1 && Settled(lids, .9f))
                    {
                        phase = Phase.Heat;
                        wait = .45f;
                    }
                    break;
                case Phase.Heat:
                    pressure = Mathf.Min(1.6f, pressure + dt * .1f);
                    if (pressure >= 1.6f)
                        Submit();
                    break;
                default:
                    pressure = 1.1f; // Maintain pressure at reduced heat, not full heat.
                    minutes = Mathf.Min(55, minutes + dt * 2.4f);
                    S.CookMin = minutes;
                    S.L.Braise = Mathf.Clamp01(minutes / 35f);
                    Commit();
                    if (minutes >= 55)
                        Submit();
                    break;
            }
        }

        public override void Down(Vector2 p) => Submit();

        public override void Submit()
        {
            if (Done || wait > 0)
                return;
            idle = 0;
            switch (phase)
            {
                case Phase.Lid:
                    if (lids >= 1)
                        return;
                    lids++;
                    K.Play(Sfx.Tick);
                    break;
                case Phase.Heat:
                    heatAtStart = pressure;
                    phase = Phase.Cook;
                    pressure = 1.1f;
                    K.Play(Sfx.Tick);
                    break;
                default:
                    End();
                    break;
            }
        }

        private void End()
        {
            // Started the clock before the weight turned: those minutes were not under pressure.
            float real = minutes - Mathf.Max(0, 1 - heatAtStart) / .1f * 2.4f;
            int h = Band(heatAtStart, 1, 1.2f, .8f, 1.4f, 65, 35), m = Band(minutes, 33, 37, 28, 42, 65, 35);
            int score = (h + m * 2) / 3;
            string note = score >= 90 ? $"추가 돌기 시작할 때부터 {minutes:0}분 끓였어요"
                : h < 100 ? heatAtStart < 1 ? "추가 돌기 전에 시간을 재기 시작해 덜 익었어요" : "추가 한참 돈 뒤에 재기 시작해 너무 익었어요"
                : minutes < 33 ? "덜 익어 껍질이 질겨요" : "너무 오래 끓여 살이 풀어졌어요";
            S.CookMin = Mathf.Max(0, real);
            Grade(score, note);
        }

        public override (int, string) Timeout()
        {
            S.L.Braise = Mathf.Max(S.L.Braise, .6f);
            Commit();
            return (phase == Phase.Cook ? 40 : 10, "뚜껑 → 추가 돌면 누르기 → 35분에 누르기");
        }

        public override void Skip()
        {
            S.L.Braise = 1;
            S.CookMin = 35;
        }

        public override string Measure() => phase == Phase.Cook ? $"압력 {minutes:0}분" : phase == Phase.Heat ? "센불로 압력 올리는 중" : "뚜껑 닫기";

        public override void Gauges(List<Gauge> list)
        {
            switch (phase)
            {
                case Phase.Lid:
                    list.Add(Zone("뚜껑 닫기", lids, 2, .9f, 1.1f, lids > 0 ? "잠갔어요" : "열림", "닫고 잠그기"));
                    break;
                case Phase.Heat:
                    list.Add(Zone("압력 올리기", pressure, 1.6f, 1, 1.2f,
                        pressure >= 1.2f ? "추가 한참 돌아요" : pressure >= 1 ? "추가 돌기 시작!" : pressure > .6f ? "핀이 올라왔어요" : "데우는 중", "추가 돌기 시작"));
                    break;
                default:
                    list.Add(Zone("압력으로 끓이기", minutes, 55, 33, 37, $"{minutes:0}분", "35분"));
                    break;
            }
        }

        public override Callout? Shout =>
            phase == Phase.Heat && pressure >= 1 && pressure <= 1.2f ? new Callout("35분 재기!", "#a8dcb0")
            : phase == Phase.Cook && minutes >= 33 && minutes <= 37 ? new Callout("불 끄기!", "#a8dcb0") : (Callout?)null;

        public override void Art(PixelCanvas a)
        {
            bool fire = phase != Phase.Lid;
            Cooker(a, fire, 0, true);
            float rock = phase == Phase.Cook || phase == Phase.Heat && pressure >= 1 ? 1 : 0;
            if (lids > 0 || phase != Phase.Lid)
                JokbalArt.Lid(a, CookC.x, CookC.y, Rx, Ry, (1 - lid) * 40, 1 - Mathf.Clamp01((lid - .6f) / .4f), rock, pressure > .6f, K.Time);
            else
                JokbalArt.Lid(a, 268, 132, Rx * .55f, Ry * .55f, 0, 0, 0, false, K.Time);
            KimchiJeonArt.Knob(a, KnobAt.x, KnobAt.y, fire ? (phase == Phase.Cook ? 2 : 4) : 0);
            if (phase == Phase.Cook)
                TacoGame.Clock(a, ClockAt.x, ClockAt.y, minutes);
        }

        public override void ArtTop(PixelCanvas a)
        {
            if (Done)
                return;
            if (phase != Phase.Lid && pressure > .9f)
                JokbalArt.Jet(a, CookC.x, CookC.y - 22, Mathf.Clamp01((pressure - .9f) * 3), K.Time);
            if (phase == Phase.Lid && lids == 0)
                Arrow(a, 268, 112);
        }
    }

    // ====================================================================== 6. 압력 빼고 5~10분 졸이기
    internal sealed class JbReduceGame : JbGame
    {
        private enum Phase { Release, Open, Reduce }
        private Phase phase;
        private float pressure = 1, open, minutes, nudge;

        public JbReduceGame(KitchenContext k, JbState s) : base(k, s)
        {
            S.L.Glaze = 0;
            S.ReduceMin = 0;
        }

        public override void Update(float dt, bool active)
        {
            nudge = Mathf.Max(0, nudge - dt);
            if (phase >= Phase.Open && pressure > 0)
                pressure = Mathf.Max(0, pressure - dt * .32f);
            if (phase == Phase.Reduce)
                open = Mathf.Min(1, open + dt * 1.8f);
            if (Done || !active)
                return;
            if (phase == Phase.Reduce && open >= 1)
            {
                minutes = Mathf.Min(16, minutes + dt * .9f);
                S.ReduceMin = minutes;
                S.L.Glaze = Mathf.Clamp01(minutes / 10f);
                Commit();
                if (minutes >= 16)
                    Submit();
            }
        }

        public override void Down(Vector2 p) => Submit();

        public override void Submit()
        {
            if (Done)
                return;
            switch (phase)
            {
                case Phase.Release:
                    phase = Phase.Open;
                    K.Play(Sfx.Sizzle);
                    break;
                case Phase.Open:
                    if (pressure > 0)
                    {
                        nudge = .8f;
                        return;
                    }

                    phase = Phase.Reduce;
                    K.Play(Sfx.Tick);
                    break;
                default:
                    if (open >= 1)
                        End();
                    break;
            }
        }

        private void End()
        {
            int score = Band(minutes, 5, 10, 3.5f, 12.5f, 65, 35);
            Grade(score, score >= 90 ? $"뚜껑을 열고 {minutes:0}분 졸여 윤기가 돌아요" : minutes < 5 ? "국물이 묽어 윤기가 덜 나요" : "너무 졸아 짜고 껍질이 딱딱해졌어요");
        }

        public override (int, string) Timeout()
        {
            S.L.Glaze = Mathf.Max(S.L.Glaze, .3f);
            Commit();
            return (phase == Phase.Reduce ? 40 : 10, "압력 빼기 → 핀이 내려가면 열기 → 5~10분");
        }

        public override void Skip()
        {
            S.L.Glaze = .75f;
            S.ReduceMin = 7;
        }

        public override string Measure() => phase == Phase.Reduce ? $"졸이기 {minutes:0}분" : pressure > 0 ? "압력 빼는 중" : "뚜껑 열기";

        public override void Gauges(List<Gauge> list)
        {
            switch (phase)
            {
                case Phase.Release:
                    list.Add(Plain("압력 빼기", 0, "추 기울이기"));
                    break;
                case Phase.Open:
                    list.Add(Plain("압력 빼기", 1 - pressure, pressure > 0 ? "핀이 아직 올라가 있어요" : "핀이 내려갔어요 · 열기"));
                    break;
                default:
                    list.Add(Zone("뚜껑 열고 졸이기", minutes, 16, 5, 10, $"{minutes:0}분", "5~10분"));
                    break;
            }
        }

        public override Callout? Shout =>
            nudge > 0 ? new Callout("아직 압력이 있어요", "#f2c48a", 30)
            : phase == Phase.Reduce && minutes >= 5 && minutes <= 10 ? new Callout("불 끄기!", "#a8dcb0") : (Callout?)null;

        public override void Art(PixelCanvas a)
        {
            float boil = phase == Phase.Reduce ? .7f + S.L.Glaze * .3f : 0;
            Cooker(a, true, boil, true);
            if (phase == Phase.Reduce && open > 0)
                JokbalTacoArt.Steam(a, CookC.x - 10, CookC.y - 20, 50, .6f, K.Time);
            if (open < 1)
            {
                Vector2 c = Vector2.Lerp(CookC, new Vector2(262, 132), open);
                float scale = 1 - open * .45f;
                JokbalArt.Lid(a, c.x, c.y, Rx * scale, Ry * scale, Mathf.Sin(open * Mathf.PI) * 30, open, phase == Phase.Release ? 1 : 0, pressure > 0, K.Time);
            }
            else
                JokbalArt.Lid(a, 262, 132, Rx * .55f, Ry * .55f, 0, 1, 0, false, K.Time);
            KimchiJeonArt.Knob(a, KnobAt.x, KnobAt.y, 4);
            if (phase == Phase.Reduce)
                TacoGame.Clock(a, ClockAt.x, ClockAt.y, minutes);
        }

        public override void ArtTop(PixelCanvas a)
        {
            if (Done)
                return;
            if (phase == Phase.Release)
            {
                JokbalArt.Jet(a, CookC.x, CookC.y - 22, .5f, K.Time);
                Arrow(a, CookC.x, CookC.y - 42);
            }
            else if (phase == Phase.Open && pressure > 0)
                JokbalArt.Jet(a, CookC.x + 4, CookC.y - 24, .4f + pressure, K.Time);
            else if (phase == Phase.Open)
                Arrow(a, CookC.x + Rx - 4, CookC.y - 22);
        }
    }

    // ====================================================================== 7. 식혀서 썰기
    internal sealed class JbSliceGame : JbGame
    {
        private static readonly Vector2 BoardAt = new Vector2(16, 70), PlateAt = new Vector2(248, 118);
        private const float MeatX = 76, MeatY = 104, MeatW = 104, MeatH = 44;
        private bool slicePhase;
        private int cuts;
        private float cool, act, wait;

        public JbSliceGame(KitchenContext k, JbState s) : base(k, s)
        {
            S.L.Cool = 0;
            S.Slices = 0;
            S.Crumble = 0;
        }

        public override void Update(float dt, bool active)
        {
            idle += dt;
            act = Mathf.Max(0, act - dt);
            wait = Mathf.Max(0, wait - dt);
            if (Done || !active || wait > 0)
                return;
            if (!slicePhase)
            {
                cool = Mathf.Min(1.6f, cool + dt * .1f);
                S.L.Cool = Mathf.Clamp01(cool);
                if (cool >= 1.6f)
                    Submit();
                return;
            }

            if (Settled(cuts, 8))
                End();
        }

        public override void Down(Vector2 p) => Submit();

        public override void Submit()
        {
            if (Done || wait > 0)
                return;
            idle = 0;
            if (!slicePhase)
            {
                slicePhase = true;
                // Cut while it is still too hot and the slices fall apart.
                S.Crumble = Mathf.Clamp01((.9f - cool) / .5f);
                wait = .3f;
                K.Play(Sfx.Tick);
                return;
            }

            if (act > .15f || cuts >= 14)
                return;
            act = .35f;
            cuts++;
            S.Slices = cuts;
            K.Play(Sfx.Stamp);
            Commit();
        }

        private void End()
        {
            int c = Band(cool, .9f, 1.2f, .7f, 1.45f, 60, 30), n = Band(cuts, 8, 10, 6, 12, 70, 40);
            int score = (c * 2 + n) / 3;
            string note = score >= 90 ? $"한 김 식힌 뒤 {cuts}조각으로 썰었어요. 단면이 깔끔해요"
                : c < 100 ? cool < .9f ? "뜨거울 때 썰어서 껍질과 살이 부서졌어요" : "너무 식어 껍질이 굳었어요"
                : cuts < 8 ? "조각이 너무 두꺼워요" : "너무 얇게 썰어 흐트러져요";
            Grade(score, note);
        }

        public override (int, string) Timeout()
        {
            S.Slices = Mathf.Max(cuts, 4);
            Commit();
            return (slicePhase ? 40 : 10, "식으면 누르기 → 8~10번 썰기");
        }

        public override void Skip()
        {
            S.L.Cool = 1;
            S.Slices = 9;
            S.Crumble = 0;
        }

        public override string Measure() => slicePhase ? $"{cuts}조각" : $"식히기 {cool * 15:0}분";

        public override void Gauges(List<Gauge> list)
        {
            if (!slicePhase)
                list.Add(Zone("식히기", cool, 1.6f, .9f, 1.2f, cool >= 1.2f ? "너무 식었어요" : cool >= .9f ? "만질 수 있어요!" : cool > .5f ? "아직 뜨거워요" : "김이 펄펄", "15분쯤"));
            else
                list.Add(Zone("썰기", cuts, 14, 8, 10, $"{cuts}조각", "8~10조각"));
        }

        public override Callout? Shout => !slicePhase && cool >= .9f && cool <= 1.2f ? new Callout("썰기!", "#a8dcb0") : (Callout?)null;

        /// <summary>The right end of the meat that has been sliced off so far.</summary>
        private float Left => 1 - cuts * .07f;

        public override void Art(PixelCanvas a)
        {
            Board(a, BoardAt.x, BoardAt.y);
            JokbalArt.Shank(a, MeatX, MeatY, MeatW, MeatH, S.L, 3, 0, default, Left, S.Crumble);
            // Slices fallen off the cut end, waiting to go on the plate.
            EggplantArt.Plate(a, PlateAt.x, PlateAt.y, 52, 24);
            for (int i = 0; i < cuts; i++)
            {
                float x = PlateAt.x - 30 + (i % 7) * 10, y = PlateAt.y - 6 + (i / 7) * 12;
                JokbalArt.Slice(a, x, y, 22, 14, S.L, i * 7 + 3, S.Crumble);
            }

            if (!slicePhase)
            {
                float heat = Mathf.Clamp01(1 - cool);
                JokbalTacoArt.Steam(a, MeatX - 20, MeatY - 26, 50, heat, K.Time);
            }
        }

        public override void ArtTop(PixelCanvas a)
        {
            if (Done)
                return;
            float edge = MeatX - MeatW / 2 + MeatW * Left;
            if (slicePhase)
            {
                float t = act > 0 ? 1 - act / .35f : 0;
                Knife(a, edge - 4, MeatY - 24 + Mathf.Sin(t * Mathf.PI) * 26);
            }
            else
                Arrow(a, MeatX, MeatY - 34);
        }
    }
}
