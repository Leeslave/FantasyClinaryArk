using System.Collections.Generic;
using UnityEngine;
using static FantasyClinaryArk.Px;

namespace FantasyClinaryArk
{
    /// <summary>
    /// One B06 연어 오차즈케 as it is being made. The source gives the broth (물 500ml을 끓여 불을 끄고 녹차 티백 2개,
    /// 가쓰오부시 한 움큼, 다시마 한 장, 30분 우리고, 건더기를 빼고 살짝 끓이며 혼다시 약간), the salmon (짜게 간해
    /// 올리브오일에 4면 바짝), 쪽파 파란 부분만, 파김치, and the plating (밥, 쪽파 많이, 연어, 육수를 겉으로). It gives
    /// no weights, so the rest is decided: 혼다시 약간 = 1꼬집, 짜게 = 면마다 2꼬집, 올리브오일 1큰술, 쪽파 2~4mm,
    /// 밥 반 공기(입가심), 쪽파 많이 = 3~5꼬집, 육수 150ml.
    /// </summary>
    internal sealed class OchaState
    {
        public float Water = 500, Boil = 1.1f, Steep = 32, Simmer = .8f;
        public float TeaSteep = 1.5f;
        public bool TeaRemoved = true;
        public int Tea = 2, Bonito = 1, Kombu = 1, Dashi = 1, Oil = 1;
        public float[] Salt = { 1, 1, 1, 1 }, Sear = { 1, 1, 1, 1 };
        public List<float> Scallion = new List<float>();
        public int Rice = 2, Rings = 4;
        public bool Salmon = true, Side = true;
        public float Broth = 150;
        public System.Action Changed;

        public float SearAvg => (Sear[0] + Sear[1] + Sear[2] + Sear[3]) / 4;
        public float SteepLook => Mathf.Clamp01(Steep / 30f);

        public void Reset()
        {
            Water = Boil = Steep = Simmer = 0;
            TeaSteep = 0;
            TeaRemoved = false;
            Tea = Bonito = Kombu = Dashi = Oil = 0;
            Salt = new float[4];
            Sear = new float[4];
            Scallion = new List<float>();
            Rice = Rings = 0;
            Salmon = Side = false;
            Broth = 0;
            Changed?.Invoke();
        }

        /// <summary>The result card's one line: the few amounts that make this dish. It has to fit the card (the sim measures it).</summary>
        public string Summary() =>
            $"우리기 {Steep:0}분 · 연어 4면 굽기 · 밥 {Rice / 4f:0.##}공기 · 육수 {Broth:0}ml";
    }

    internal static class Ochazuke
    {
        public static PotatoKitchen.CustomCourse Course(Recipe recipe)
        {
            var s = new OchaState();
            for (int i = 0; i < 20; i++)
                s.Scallion.Add(.3f);
            var course = new PotatoKitchen.CustomCourse
            {
                Dish = "연어 오차즈케",
                Stage = recipe.Id,
                FinishLabel = "완성된 연어 오차즈케 보기",
                GoodLine = "녹차 향 육수에 짭짤하게 구운 연어. 입가심으로 딱이야, 파김치 한 줄기 올려서!",
                BadLine = "음… 육수가 싱겁거나 연어가 덜 구워졌네. 다음엔 시간을 지켜 보자.",
            };
            s.Changed = () => course.Measure = s.Summary();
            course.Reset = s.Reset;
            course.DrawResult = (art, k) =>
            {
                OchaGame.Served(art, s, 92, 86, 54, 22, 32, k.Time, s.Broth / 150f);
                if (s.Side)
                    OchazukeArt.Pakimchi(art, 158, 128);
                k.Parts.Draw(art);
            };
            course.Steps = new[]
            {
                new PotatoKitchen.StepDef
                {
                    Name = "티백 · 가쓰오 · 다시마 우리기", Time = 60, Stove = true, Demo = PotatoKitchen.Demo.Tap,
                    Make = k => new BrothStartGame(k, s),
                    Desc = "물 500ml를 끓여요. 끓으면 불을 끄고 녹차 티백 2개, 가쓰오부시 한 움큼, 다시마 한 장을 넣어요. 물은 한 번에 100ml씩 부어요.",
                    Hint = "물 5번 → 끓으면 불 끄기 → 티백 2 → 가쓰오부시 1줌 → 다시마 1장", Clue = "원문 육수 1~3 · 물 500ml를 끓이고, 불을 끄고 티백 2개, 가쓰오부시 한움큼, 다시마 한장"
                },
                new PotatoKitchen.StepDef
                {
                    Name = "티백 먼저 건지고 나머지 우리기", Time = 65, Stove = true, Demo = PotatoKitchen.Demo.Tap,
                    Make = k => new SteepGame(k, s),
                    Desc = "티백은 먼저 1~2분 우려 건지고 나머지만 총 30분 우려요. 1~2분은 원문에 없어 정한 예시로 실제 제품 안내가 우선이에요. 나머지 건더기를 빼고 살짝 끓일 때 무지 가루육수를 한 꼬집 넣어요.",
                    Hint = "티백 1~2분 → 먼저 건지기 → 총 30분 → 나머지 건지기", Clue = "원문 육수 4~5 · 30분간 우리고, 건더기를 다 빼고 살짝 끓이면서 혼다시 약간"
                },
                new PotatoKitchen.StepDef
                {
                    Name = "연어 무게에 맞춰 소금 계량", Time = 40, Demo = PotatoKitchen.Demo.Tap,
                    Make = k => new SaltSalmonGame(k, s),
                    Desc = "연어 100g에 미리 계량한 소금 0.8g을 네 면에 나눠 뿌려요. 한 번에 0.2g씩, 면마다 한 번이에요. 무게와 양은 원문에 없어 정한 보완값이에요.",
                    Hint = "소금 0.2g × 네 면 · 합계 0.8g", Clue = "원문 연어 1 + 보완 · 연어 무게에 맞춰 소금 계량"
                },
                new PotatoKitchen.StepDef
                {
                    Name = "올리브오일에 4면 바짝 굽기", Time = 60, Stove = true, Demo = PotatoKitchen.Demo.Tap,
                    Make = k => new SearSalmonGame(k, s),
                    Desc = "팬에 올리브오일을 두르고 연어 4면을 전부 바짝 구워요. 오일 양은 원문에 없어 1큰술로 정했어요. 겉이 짙은 갈색이 되면 다음 면으로 돌려요.",
                    Hint = "오일 1큰술 → 바짝 구워지면 돌리기 × 4", Clue = "원문 연어 2 · 팬에 올리브오일을 두르고 4면을 전부 바짝 구워준다"
                },
                new PotatoKitchen.StepDef
                {
                    Name = "쪽파 파란 부분만 썰기", Time = 50, Demo = PotatoKitchen.Demo.Tap,
                    Make = k => new ScallionGame(k, s),
                    Desc = "쪽파는 파란 부분만 써요. 흰 부분 앞까지 송송 썰어요. 굵기는 원문에 없어 2~4mm로 정했어요.",
                    Hint = "칼이 2~4mm에 올 때 자르기 · 흰 부분은 남기기", Clue = "원문 그 외 · 쪽파(파란 부분만)"
                },
                new PotatoKitchen.StepDef
                {
                    Name = "밥 담고 쪽파 많이 · 연어 올리기", Time = 40, Demo = PotatoKitchen.Demo.Tap,
                    Make = k => new BowlRiceGame(k, s),
                    Desc = "그릇에 밥을 넣고, 쪽파를 많이 넣고, 연어를 올려요. 입가심이라 밥은 반 공기(2주걱), 쪽파 '많이'는 3~5꼬집으로 정했어요.",
                    Hint = "밥 2주걱 → 쪽파 3~5꼬집 → 연어", Clue = "원문 플레이팅 1~3 · 밥을 넣고, 쪽파를 많이 넣고, 연어를 올린다"
                },
                new PotatoKitchen.StepDef
                {
                    Name = "육수를 겉으로 두르기 · 파김치", Time = 40, Demo = PotatoKitchen.Demo.Hold,
                    Make = k => new PourBrothGame(k, s),
                    Desc = "육수를 연어에 직접 붓지 말고 겉으로 둘러요. 누르고 있는 동안 국자가 그릇 가장자리를 돌며 부어요. 양은 원문에 없어 150ml로 정했어요. 마지막으로 파김치를 곁들여요.",
                    Hint = "누르고 있다가 150ml에서 떼기 → 파김치", Clue = "원문 플레이팅 4 · 겉으로 육수를 두른다 · 그 외 파김치"
                }
            };
            course.Measure = s.Summary();
            return course;
        }
    }

    // ====================================================================== shared
    internal abstract class OchaGame : LabGame
    {
        protected readonly OchaState S;
        protected static readonly Vector2 Pot = new Vector2(150, 100);
        protected const float PotRx = 46, PotRy = 20, PotDepth = 30;
        private static PixelSprite board;

        protected OchaGame(KitchenContext k, OchaState s) : base(k) => S = s;

        protected override void Commit() => S.Changed?.Invoke();

        protected static void Board(PixelCanvas a)
        {
            board ??= KitchenArt.CuttingBoard(236, 104);
            a.Blit(board, 34, 44);
        }

        /// <summary>The pot and what is in it: the liquid, then whatever is steeping.</summary>
        protected void PotWith(PixelCanvas a, float level, Color32 col, float boil, int tea, int bonito, int kombu, float soak, bool fire, float lift = 0)
        {
            PuddingArt.Burner(a, Pot.x, Pot.y + 12, PotRx - 8, PotRy - 4, fire, K.Time);
            PuddingArt.Saucepan(a, Pot.x, Pot.y, PotRx, PotRy, PotDepth, col, level, boil, K.Time);
            float ly = Pot.y + 1 + (1 - Mathf.Clamp01(level)) * PotDepth * .45f;
            float up = lift * 60;
            if (kombu > 0)
                OchazukeArt.Kombu(a, Pot.x + 4, ly + 2 - (lift > 0 ? up * .6f : 0), 40, 12, soak);
            for (int i = 0; i < tea; i++)
                OchazukeArt.TeaBag(a, Pot.x - 22 + i * 18, ly - 2 + i * 4 - up, i, soak);
            if (bonito > 0)
                OchazukeArt.Bonito(a, Pot.x - 4, ly - (lift > 0 ? up * .8f : 0), 24 * (1 - soak * .2f), 9, 40 * bonito, soak, 3);
            if (level > 0)
                JokbalTacoArt.Steam(a, Pot.x - 10, Pot.y - 18, 50, boil > 0 ? 1 : soak > 0 ? .5f * (1 - soak) : 0, K.Time);
        }

        /// <summary>The served bowl: rice, the scallion heap, the salmon, the broth to <paramref name="broth"/>.</summary>
        public static void Served(PixelCanvas a, OchaState s, float cx, float cy, float rx, float ry, float depth, float time, float broth, int rice = -1,
            int rings = -1, bool salmon = true)
        {
            int r = rice < 0 ? s.Rice : rice;
            int n = rings < 0 ? s.Rings : rings;
            float k = rx / 64;
            OchazukeArt.Bowl(a, cx, cy, rx, ry, depth, r / 2f, broth * .9f, OchazukeArt.BrothColor(s.SteepLook, s.Dashi), time, c =>
            {
                if (r <= 0)
                    return;
                OchazukeArt.RingPile(c, cx - 12 * k, cy - 3 * k, 15 * k, 7 * k, n * 26, 1);
                if (salmon)
                    OchazukeArt.Salmon(c, cx + 10 * k, cy - 6 * k, 32 * k, 11 * k, 10 * k, s.SearAvg, s.SearAvg * .95f, 0, 2);
                // A few rings scattered over the salmon too.
                OchazukeArt.RingPile(c, cx + 10 * k, cy - 11 * k, 11 * k, 3 * k, n * 3, 7);
            });
        }
    }

    // ====================================================================== 1. 물 · 티백 · 가쓰오부시 · 다시마
    internal sealed class BrothStartGame : OchaGame
    {
        private enum Phase { Water, Boil, Tea, Bonito, Kombu }
        private static readonly Vector2 JugAt = new Vector2(40, 150), TeaAt = new Vector2(270, 66), BonitoAt = new Vector2(276, 138), KombuAt = new Vector2(44, 80);
        private Phase phase;
        private int cups, tea, bonito, kombu;
        private float heat, act, wait;

        public BrothStartGame(KitchenContext k, OchaState s) : base(k, s)
        {
            S.Water = S.Boil = 0;
            S.Tea = S.Bonito = S.Kombu = 0;
        }

        private int Count => phase switch { Phase.Water => cups, Phase.Tea => tea, Phase.Bonito => bonito, _ => kombu };
        private float Lo => phase switch { Phase.Water => 4.9f, Phase.Tea => 1.9f, _ => .9f };

        public override void Update(float dt, bool active)
        {
            idle += dt;
            act = Mathf.Max(0, act - dt);
            wait = Mathf.Max(0, wait - dt);
            if (Done || !active || wait > 0)
                return;
            if (phase == Phase.Boil)
            {
                heat = Mathf.Min(1.6f, heat + dt * .09f);
                S.Boil = heat;
                if (heat >= 1.6f)
                    Submit();
                Commit();
                return;
            }

            if (Settled(Count, Lo))
            {
                if (phase == Phase.Kombu)
                    End();
                else
                {
                    phase++;
                    wait = .45f;
                }
            }
        }

        public override void Down(Vector2 p) => Submit();

        public override void Submit()
        {
            if (Done || wait > 0)
                return;
            idle = 0;
            act = .4f;
            switch (phase)
            {
                case Phase.Water:
                    if (cups >= 8)
                        return;
                    cups++;
                    K.Play(Sfx.Pour);
                    break;
                case Phase.Boil:
                    K.Play(Sfx.Tick);
                    phase = Phase.Tea;
                    wait = .45f;
                    break;
                case Phase.Tea:
                    tea++;
                    K.Play(Sfx.Plop);
                    break;
                case Phase.Bonito:
                    bonito++;
                    K.Play(Sfx.Salt);
                    break;
                default:
                    kombu++;
                    K.Play(Sfx.Plop);
                    break;
            }

            S.Water = cups * 100;
            S.Tea = tea;
            S.Bonito = bonito;
            S.Kombu = kombu;
            Commit();
        }

        private void End()
        {
            int w = Band(cups, 4.9f, 5.1f, 3.9f, 6.1f, 70, 40), b = Band(heat, 1, 1.25f, .85f, 1.5f, 65, 35);
            int t = Band(tea, 1.9f, 2.1f, .9f, 3.1f, 70, 40), g = Band(bonito, .9f, 1.1f, .9f, 2.1f, 70, 40), d = Band(kombu, .9f, 1.1f, .9f, 2.1f, 70, 40);
            int score = (w + b * 2 + t + g + d) / 6;
            string note = score >= 90 ? "물 500ml가 끓자 불을 끄고 티백 2개, 가쓰오부시, 다시마를 넣었어요"
                : w < 100 ? "물이 500ml가 아니에요" : b < 100 ? heat < 1 ? "끓기 전에 불을 껐어요" : "너무 오래 끓여 물이 졸았어요"
                : t < 100 ? "티백은 2개예요" : g < 100 ? "가쓰오부시는 한 움큼이에요" : "다시마는 한 장이에요";
            Grade(score, note);
        }

        public override (int, string) Timeout()
        {
            Commit();
            return ((int)phase * 15, "물 500ml가 끓으면 불을 끄고 재료를 넣어요");
        }

        public override void Skip()
        {
            S.Water = 500;
            S.Boil = 1.1f;
            S.Tea = 2;
            S.Bonito = S.Kombu = 1;
        }

        public override string Measure() => $"물 {cups * 100}ml · 티백 {tea} · 가쓰오부시 {bonito}줌 · 다시마 {kombu}장";

        public override void Gauges(List<Gauge> list)
        {
            switch (phase)
            {
                case Phase.Water:
                    list.Add(Zone("물", cups * 100, 800, 490, 510, $"{cups * 100}ml", "500ml"));
                    break;
                case Phase.Boil:
                    list.Add(Zone("끓으면 불 끄기", heat, 1.6f, 1, 1.25f, heat >= 1.25f ? "졸아요" : heat >= 1 ? "끓어요!" : heat > .7f ? "기포가 올라와요" : "데우는 중", "끓을 때"));
                    break;
                case Phase.Tea:
                    list.Add(Zone("녹차 티백", tea, 4, 1.9f, 2.1f, $"{tea}개", "2개"));
                    break;
                case Phase.Bonito:
                    list.Add(Zone("가쓰오부시", bonito, 3, .9f, 1.1f, $"{bonito}줌", "한 움큼"));
                    break;
                default:
                    list.Add(Zone("다시마", kombu, 3, .9f, 1.1f, $"{kombu}장", "한 장"));
                    break;
            }
        }

        public override Callout? Shout => phase == Phase.Boil && heat >= 1 && heat <= 1.25f ? new Callout("불 끄기!", "#a8dcb0") : (Callout?)null;

        public override void Art(PixelCanvas a)
        {
            float level = Mathf.Min(1, cups / 5f) * .85f;
            float boil = phase == Phase.Boil ? Mathf.Clamp01((heat - .7f) * 3) : phase > Phase.Boil ? .15f : 0;
            PotWith(a, level, OchazukeArt.Water, boil, tea, bonito, kombu, 0, phase <= Phase.Boil && cups > 0);
            a.Blit(PuddingArt.Jug(1 - Mathf.Min(1, cups / 5f) * .8f, OchazukeArt.Water), JugAt.x - 17, JugAt.y - 34);
            for (int i = tea; i < 2; i++)
                OchazukeArt.TeaBag(a, TeaAt.x - 10 + i * 14, TeaAt.y + i * 6, i, 0);
            if (bonito == 0)
                SteelBowl(a, BonitoAt.x, BonitoAt.y, 26, 11, 9, c => OchazukeArt.Bonito(c, BonitoAt.x, BonitoAt.y, 18, 6, 50, 0, 5));
            else
                SteelBowl(a, BonitoAt.x, BonitoAt.y, 26, 11, 9);
            if (kombu == 0)
                OchazukeArt.Kombu(a, KombuAt.x, KombuAt.y, 40, 14, 0);
        }

        public override void ArtTop(PixelCanvas a)
        {
            if (Done || wait > 0)
                return;
            float t = act > 0 ? 1 - act / .4f : 0;
            if (act > 0 && phase == Phase.Water)
            {
                a.BlitRotated(PuddingArt.Jug(.6f, OchazukeArt.Water), Pot.x + 6, Pot.y - 44, -.9f, -2, -2);
                Stream(a, Pot.x + 2, Pot.y - 40, Pot.y - 4, OchazukeArt.Water);
                return;
            }

            if (phase == Phase.Boil)
                return;
            Vector2 at = phase == Phase.Water ? JugAt - new Vector2(0, 38) : phase == Phase.Tea ? TeaAt - new Vector2(0, 14) : phase == Phase.Bonito ? BonitoAt - new Vector2(0, 16) :
                KombuAt - new Vector2(0, 12);
            if (act <= 0)
                Arrow(a, at.x, at.y);
            else if (phase == Phase.Bonito)
                a.Blit(HandDown, Pot.x - 10, Pot.y - 50 + t * 8);
        }

        private void Stream(PixelCanvas a, float x, float y0, float y1, Color32 c)
        {
            for (float y = y0; y < y1; y++)
            {
                a.FillRect(Mathf.Round(x) - 1, y, 4, 1, KitchenArt.Out, .35f);
                a.FillRect(Mathf.Round(x), y, 2, 1, c);
            }
        }
    }

    // ====================================================================== 2. 30분 · 건더기 · 혼다시
    internal sealed class SteepGame : OchaGame
    {
        private enum Phase { Tea, LiftTea, Steep, Strain, Heat, Dashi }
        private static readonly Vector2 DashiAt = new Vector2(276, 138), ClockAt = new Vector2(44, 80), BinAt = new Vector2(276, 72);
        private Phase phase;
        private int removed, pinches;
        private float minutes, heat, act, wait, lift;

        public SteepGame(KitchenContext k, OchaState s) : base(k, s)
        {
            S.Steep = S.Simmer = 0;
            S.TeaSteep = 0;
            S.TeaRemoved = false;
            S.Dashi = 0;
        }

        public override void Update(float dt, bool active)
        {
            idle += dt;
            act = Mathf.Max(0, act - dt);
            wait = Mathf.Max(0, wait - dt);
            if (lift > 0)
            {
                lift = Mathf.Min(1, lift + dt * 2.5f);
                if (lift >= 1)
                {
                    lift = 0;
                    removed++;
                    if (phase == Phase.LiftTea)
                    {
                        S.TeaRemoved = true;
                        phase = Phase.Steep;
                        wait = .4f;
                    }
                    else if (removed >= 3)
                    {
                        phase = Phase.Heat;
                        wait = .5f;
                    }

                    Commit();
                }
            }

            if (Done || !active || wait > 0)
                return;
            switch (phase)
            {
                case Phase.Tea:
                    minutes = Mathf.Min(5, minutes + dt * .25f);
                    S.TeaSteep = minutes;
                    if (minutes >= 5) Submit();
                    Commit();
                    break;
                case Phase.Steep:
                    minutes = Mathf.Min(50, minutes + dt * 2);
                    S.Steep = minutes;
                    if (minutes >= 50)
                        Submit();
                    Commit();
                    break;
                case Phase.Heat:
                    heat = Mathf.Min(1.4f, heat + dt * .12f);
                    S.Simmer = heat;
                    if (heat >= 1.4f)
                        Submit();
                    break;
                case Phase.Dashi:
                    if (Settled(pinches, .9f))
                        End();
                    break;
            }
        }

        public override void Down(Vector2 p) => Submit();

        public override void Submit()
        {
            if (Done || wait > 0 || lift > 0)
                return;
            idle = 0;
            act = .4f;
            switch (phase)
            {
                case Phase.Tea:
                    phase = Phase.LiftTea;
                    wait = .4f;
                    K.Play(Sfx.Tick);
                    break;
                case Phase.LiftTea:
                    lift = .01f;
                    K.Play(Sfx.Drip);
                    break;
                case Phase.Steep:
                    phase = Phase.Strain;
                    wait = .4f;
                    K.Play(Sfx.Tick);
                    break;
                case Phase.Strain:
                    lift = .01f;
                    K.Play(Sfx.Drip);
                    break;
                case Phase.Heat:
                    phase = Phase.Dashi;
                    wait = .3f;
                    K.Play(Sfx.Tick);
                    break;
                default:
                    pinches++;
                    S.Dashi = pinches;
                    K.Play(Sfx.Salt);
                    break;
            }

            Commit();
        }

        private void End()
        {
            int st = Band(minutes, 30, 36, 24, 45, 70, 40), h = Band(heat, .7f, .95f, .5f, 1.15f, 65, 35), d = Band(pinches, .9f, 1.1f, .9f, 2.1f, 70, 40);
            int teaScore = Band(S.TeaSteep, 1, 2, .5f, 4, 70, 40);
            int score = (st * 2 + h + d + teaScore) / 5;
            string note = score >= 90 ? $"{minutes:0}분 우려 건더기를 빼고, 살짝 끓을 때 혼다시를 약간 넣었어요"
                : st < 100 ? minutes < 30 ? "덜 우려 육수가 싱거워요" : "너무 오래 우려 녹차가 써요"
                : h < 100 ? heat < .7f ? "아직 데워지지 않았어요" : "팔팔 끓여 녹차 향이 날아갔어요" : "혼다시는 약간만";
            Grade(score, note);
        }

        public override (int, string) Timeout()
        {
            Commit();
            return ((int)phase * 15, "30분 우리고 건더기를 빼고, 살짝 끓을 때 혼다시");
        }

        public override void Skip()
        {
            S.Steep = 32;
            S.TeaSteep = 1.5f;
            S.TeaRemoved = true;
            S.Simmer = .8f;
            S.Dashi = 1;
        }

        public override string Measure() => $"{minutes:0}분 · 혼다시 {pinches}꼬집";

        public override void Gauges(List<Gauge> list)
        {
            switch (phase)
            {
                case Phase.Tea:
                    list.Add(Zone("녹차 먼저 우림", minutes, 5, 1, 2, $"{minutes:0.0}분", "1~2분 예시"));
                    break;
                case Phase.LiftTea:
                    list.Add(Plain("녹차 티백 먼저 건지기", lift, "티백 2개"));
                    break;
                case Phase.Steep:
                    list.Add(Zone("30분간 우리기", minutes, 50, 30, 36, $"{minutes:0}분", "30분"));
                    break;
                case Phase.Strain:
                    list.Add(Plain("건더기 빼기", (removed + lift) / 3f, removed == 0 ? "티백" : removed == 1 ? "다시마" : "가쓰오부시"));
                    break;
                case Phase.Heat:
                    list.Add(Zone("살짝 끓이기", heat, 1.4f, .7f, .95f, heat > 1 ? "팔팔 끓어요" : heat >= .7f ? "살짝 끓어요" : "데우는 중", "살짝"));
                    break;
                default:
                    list.Add(Zone("혼다시 약간", pinches, 3, .9f, 1.1f, $"{pinches}꼬집", "약간"));
                    break;
            }
        }

        public override Callout? Shout =>
            phase == Phase.Steep && minutes >= 30 && minutes <= 36 ? new Callout("건더기 빼기!", "#a8dcb0")
            : phase == Phase.Heat && heat >= .7f && heat <= .95f ? new Callout("혼다시!", "#a8dcb0") : (Callout?)null;

        public override void Art(PixelCanvas a)
        {
            float soak = Mathf.Clamp01(minutes / 30);
            Color32 col = OchazukeArt.BrothColor(soak, pinches);
            int tea = removed >= 1 ? 0 : 2, kombu = removed >= 2 ? 0 : 1, bonito = removed >= 3 ? 0 : 1;
            float boil = phase >= Phase.Heat ? Mathf.Clamp01((heat - .5f) * 2.2f) : 0;
            PuddingArt.Burner(a, Pot.x, Pot.y + 12, PotRx - 8, PotRy - 4, phase >= Phase.Heat, K.Time);
            PuddingArt.Saucepan(a, Pot.x, Pot.y, PotRx, PotRy, PotDepth, col, .8f, boil, K.Time);
            float ly = Pot.y + 1 + .2f * PotDepth * .45f;
            // Whatever is being lifted out rises up and away to the bowl at the back.
            float up = lift * 60;
            Vector2 away = new Vector2(lift * (BinAt.x - Pot.x), -up);
            if (kombu > 0)
                OchazukeArt.Kombu(a, Pot.x + 4 + (removed == 1 ? away.x : 0), ly + 2 + (removed == 1 ? away.y : 0), 40, 12, soak);
            for (int i = 0; i < tea; i++)
                OchazukeArt.TeaBag(a, Pot.x - 22 + i * 18 + (removed == 0 ? away.x : 0), ly - 2 + i * 4 + (removed == 0 ? away.y : 0), i, soak);
            if (bonito > 0)
                OchazukeArt.Bonito(a, Pot.x - 4 + (removed == 2 ? away.x : 0), ly + (removed == 2 ? away.y : 0), 22, 8, 40, soak, 3);
            SteelBowl(a, BinAt.x, BinAt.y, 26, 10, 8);
            if (phase == Phase.Steep || phase == Phase.Tea)
                TacoGame.Clock(a, ClockAt.x, ClockAt.y, minutes);
            a.Blit(OchazukeArt.Dashi, DashiAt.x - 9, DashiAt.y - 11);
            if (phase >= Phase.Heat)
                JokbalTacoArt.Steam(a, Pot.x - 10, Pot.y - 18, 50, heat, K.Time);
        }

        public override void ArtTop(PixelCanvas a)
        {
            if (Done || wait > 0)
                return;
            if ((phase == Phase.Strain || phase == Phase.LiftTea) && lift <= 0)
            {
                // A skimmer ready to lift the next thing out.
                TangsuyukArt.Skimmer(a, Pot.x - 10 + removed * 10, Pot.y - 26);
                return;
            }

            if (phase == Phase.Dashi)
            {
                if (act > 0)
                {
                    a.Blit(HandDown, Pot.x - 10, Pot.y - 50 + (1 - act / .4f) * 6);
                    for (int i = 0; i < 4; i++)
                        a.FillRect(Pot.x - 4 + i * 2, Pot.y - 26 + (1 - act / .4f) * 22 + i, 1, 1, Hex("#e8c890"));
                }
                else
                    Arrow(a, DashiAt.x, DashiAt.y - 14);
            }
        }
    }

    // ====================================================================== 3. 연어 짜게 간
    internal sealed class SaltSalmonGame : OchaGame
    {
        private static readonly Vector2 Fish = new Vector2(156, 96), SaltAt = new Vector2(276, 70);
        private static readonly string[] Faces = { "윗면", "아랫면", "앞쪽 옆면", "뒤쪽 옆면" };
        private int face, pinches;
        private float act, turn;

        public SaltSalmonGame(KitchenContext k, OchaState s) : base(k, s)
        {
            S.Salt = new float[4];
        }

        public override void Update(float dt, bool active)
        {
            idle += dt;
            act = Mathf.Max(0, act - dt);
            if (turn > 0)
            {
                turn = Mathf.Min(1, turn + dt * 2.4f);
                if (turn >= 1)
                {
                    turn = 0;
                    face++;
                    pinches = 0;
                    if (face >= 4)
                        End();
                    Commit();
                }

                return;
            }

            if (!active || Done)
                return;
            if (Settled(pinches, .9f))
            {
                turn = .01f;
                K.Play(Sfx.Flip);
            }
        }

        public override void Down(Vector2 p) => Submit();

        public override void Submit()
        {
            if (Done || turn > 0 || face >= 4)
                return;
            idle = 0;
            act = .4f;
            pinches++;
            S.Salt[face] = pinches;
            K.Play(Sfx.Salt);
            for (int i = 0; i < 14; i++)
                K.Parts.Emit(Fish.x + (R - .5f) * 50, Fish.y - 44, (R - .5f) * 10, 40, Hex("#ffffff"), .6f, 160, 1, Fish.y - 8 + (R - .5f) * 14, true);
            Commit();
        }

        private void End()
        {
            int sum = 0;
            float total = 0;
            for (int i = 0; i < 4; i++)
            {
                sum += Band(S.Salt[i], .9f, 1.1f, .9f, 2.1f, 70, 35);
                total += S.Salt[i];
            }

            int score = sum / 4;
            Grade(score, score >= 90 ? "연어 네 면에 소금을 0.2g씩, 합계 0.8g으로 간했어요" : total < 4 ? "계량한 소금이 덜 들어갔어요" : "소금이 너무 많아 쓴맛이 나요");
        }

        public override (int, string) Timeout()
        {
            Commit();
            return (face * 20, "면마다 계량한 소금 0.2g");
        }

        public override void Skip() => S.Salt = new float[] { 1, 1, 1, 1 };

        public override string Measure() => face >= 4 ? "4면 모두 소금 간" : $"{Faces[face]} 소금 {pinches * .2f:0.#}g";

        public override void Gauges(List<Gauge> list) =>
            list.Add(Zone($"{Faces[Mathf.Min(3, face)]} 계량 · {Mathf.Min(4, face + 1)}/4", pinches, 4, .9f, 1.1f, $"{pinches * .2f:0.#}g", "0.2g"));

        public override void Art(PixelCanvas a)
        {
            Board(a);
            a.Blit(JokbalTacoArt.Salt, SaltAt.x - 13, SaltAt.y - 8);
            float squash = turn > 0 ? Mathf.Abs(Mathf.Cos(turn * Mathf.PI)) : 1;
            float salted = face >= 1 ? 1 : 0;
            OchazukeArt.Salmon(a, Fish.x, Fish.y, 96, 40 * Mathf.Max(.3f, squash), 22, 0, 0, face >= 4 ? 1 : turn > .5f ? salted : pinches, face * 5 + 1);
        }

        public override void ArtTop(PixelCanvas a)
        {
            if (Done || turn > 0)
                return;
            if (act > 0)
                a.Blit(HandDown, Fish.x - 10 + (pinches % 3 - 1) * 24, Fish.y - 62 + (1 - act / .4f) * 6);
            else
                Arrow(a, SaltAt.x, SaltAt.y - 12);
        }
    }

    // ====================================================================== 4. 4면 바짝 굽기
    internal sealed class SearSalmonGame : OchaGame
    {
        private static readonly Vector2 PanC = new Vector2(146, 100), OilAt = new Vector2(276, 152);
        private int face = -1, oil;
        private float sear, act, turn, sound, wait;

        public SearSalmonGame(KitchenContext k, OchaState s) : base(k, s)
        {
            S.Sear = new float[4];
            S.Oil = 0;
        }

        private float SearDone
        {
            get
            {
                float t = 0;
                for (int i = 0; i < Mathf.Max(0, face); i++)
                    t += Mathf.Min(1.3f, S.Sear[i]);
                return face <= 0 ? 0 : t / face;
            }
        }

        public override void Update(float dt, bool active)
        {
            idle += dt;
            act = Mathf.Max(0, act - dt);
            wait = Mathf.Max(0, wait - dt);
            sound -= dt;
            if (turn > 0)
            {
                turn = Mathf.Min(1, turn + dt * 2.6f);
                if (turn >= 1)
                {
                    turn = 0;
                    face++;
                    sear = 0;
                    if (face >= 4)
                        End();
                }

                return;
            }

            if (Done || !active || wait > 0)
                return;
            if (face < 0)
            {
                if (Settled(oil, .9f))
                {
                    face = 0;
                    wait = .4f;
                }

                return;
            }

            sear = Mathf.Min(1.6f, sear + dt * .12f);
            S.Sear[face] = sear;
            if (sound <= 0)
            {
                K.Play(Sfx.Sizzle);
                sound = 1;
            }

            if (sear >= 1.6f)
                Submit();
            Commit();
        }

        public override void Down(Vector2 p) => Submit();

        public override void Submit()
        {
            if (Done || turn > 0 || wait > 0)
                return;
            idle = 0;
            act = .4f;
            if (face < 0)
            {
                oil++;
                S.Oil = oil;
                K.Play(Sfx.Drip);
            }
            else
            {
                S.Sear[face] = sear;
                turn = .01f;
                K.Play(Sfx.Flip);
            }

            Commit();
        }

        private void End()
        {
            int sum = 0;
            for (int i = 0; i < 4; i++)
                sum += Band(S.Sear[i], .85f, 1.1f, .65f, 1.35f, 65, 30);
            int o = Band(oil, .9f, 1.1f, .9f, 2.1f, 70, 40);
            int score = (sum / 4 * 4 + o) / 5;
            string note = score >= 90 ? "올리브오일에 연어 4면을 모두 바짝 구웠어요"
                : SearDone < .85f ? "덜 구워진 면이 있어요. 겉이 짙은 갈색이 될 때까지" : "탄 면이 있어요";
            Grade(score, note);
        }

        public override (int, string) Timeout()
        {
            Commit();
            return (Mathf.Max(0, face) * 20, "겉이 짙은 갈색이 되면 돌려요");
        }

        public override void Skip()
        {
            S.Oil = 1;
            S.Sear = new float[] { 1, 1, 1, 1 };
        }

        public override string Measure() => face < 0 ? $"올리브오일 {oil}큰술" : $"{Mathf.Min(4, face + 1)}/4면";

        public override void Gauges(List<Gauge> list)
        {
            if (face < 0)
                list.Add(Zone("올리브오일", oil, 3, .9f, 1.1f, $"{oil}큰술", "1큰술"));
            else
                list.Add(Zone($"바짝 굽기 · {Mathf.Min(4, face + 1)}/4면", sear, 1.6f, .85f, 1.1f, sear > 1.25f ? "타요" : sear >= .85f ? "바짝!" : "굽는 중", "바짝"));
        }

        public override Callout? Shout =>
            face >= 0 && sear >= .85f && sear <= 1.1f ? new Callout("돌리기!", "#a8dcb0") : face >= 0 && sear > 1.25f ? new Callout("타요!", "#ff9a7a") : (Callout?)null;

        public override void Art(PixelCanvas a)
        {
            PuddingArt.Burner(a, PanC.x, PanC.y + 4, 60, 32, true, K.Time);
            EggplantArt.Pan(a, PanC.x, PanC.y, 76, 44);
            if (oil > 0)
                TangsuyukArt.Soft(a, PanC.x, PanC.y + 2, 40, 20, Hex("#d8c870"), .35f);
            a.Blit(OchazukeArt.OliveOil, OilAt.x - 8, OilAt.y - 46);
            if (face < 0)
                return;
            // The face just seared turns up; the face in the pan browns at its bottom edge.
            float squash = turn > 0 ? Mathf.Abs(Mathf.Cos(turn * Mathf.PI)) : 1;
            float top = turn > .5f || face >= 4 ? Mathf.Min(1.3f, S.Sear[Mathf.Min(3, face)]) : SearDone;
            OchazukeArt.Salmon(a, PanC.x, PanC.y - 2, 70, 30 * Mathf.Max(.3f, squash), 18, top, sear * .35f + SearDone * .5f, 0, 2);
            if (turn <= 0)
                EggplantArt.Fizz(a, PanC.x, PanC.y + 12, 40, 10, 1, K.Time, 3);
        }

        public override void ArtTop(PixelCanvas a)
        {
            if (Done || wait > 0)
                return;
            if (face < 0)
            {
                if (act > 0)
                    DongpoArt.Spoon(a, PanC.x, PanC.y - 20, Hex("#d8c870"), 1 - act / .4f);
                else
                    Arrow(a, OilAt.x, OilAt.y - 50);
                return;
            }

            if (turn <= 0)
                a.Blit(KitchenArt.Turner, PanC.x + 44 + (act > 0 ? -10 : 0), PanC.y - 48);
        }
    }

    // ====================================================================== 5. 쪽파 파란 부분만
    internal sealed class ScallionGame : OchaGame
    {
        private const float L = 9, Green = 6, Ppcm = 18, X0 = 90, Cy = 98, Speed = .45f;
        private static readonly Vector2 Pile = new Vector2(66, 120);
        private readonly List<float> cuts = new List<float>();
        private float knife, act;

        public ScallionGame(KitchenContext k, OchaState s) : base(k, s)
        {
            S.Scallion = new List<float>();
        }

        private float Last => cuts.Count == 0 ? 0 : cuts[cuts.Count - 1];
        private float Piece => knife - Last;

        public override void Update(float dt, bool active)
        {
            idle += dt;
            act = Mathf.Max(0, act - dt);
            if (!active || Done)
                return;
            knife = Mathf.Min(Mathf.Min(L, Last + .8f), knife + dt * Speed);
        }

        public override void Down(Vector2 p) => Submit();

        public override void Submit()
        {
            if (Done || Piece < .1f)
                return;
            idle = 0;
            act = .25f;
            S.Scallion.Add(knife > Green + .05f ? -Piece : Piece);
            cuts.Add(knife);
            K.Play(Sfx.Stamp);
            K.Shake = .03f;
            if (Green - knife < .25f)
                End();
            Commit();
        }

        private void End()
        {
            int sum = 0;
            int white = 0;
            foreach (float p in S.Scallion)
            {
                if (p < 0)
                {
                    white++;
                    sum += 20;
                    continue;
                }

                sum += Band(p, .2f, .4f, .12f, .6f, 70, 35);
            }

            int score = S.Scallion.Count == 0 ? 0 : sum / S.Scallion.Count;
            Grade(score, score >= 90 ? $"쪽파 파란 부분만 {S.Scallion.Count}토막으로 송송 썰었어요" : white > 0 ? "흰 부분까지 썰었어요" : "굵기가 들쭉날쭉해요. 2~4mm로");
        }

        public override (int, string) Timeout()
        {
            if (S.Scallion.Count == 0)
                S.Scallion.AddRange(new[] { .8f, .8f, .8f });
            Commit();
            return (Mathf.Min(40, S.Scallion.Count * 3), "칼이 2~4mm에 올 때 잘라요");
        }

        public override void Skip()
        {
            S.Scallion = new List<float>();
            for (int i = 0; i < 20; i++)
                S.Scallion.Add(.3f);
        }

        public override string Measure() => $"쪽파 {S.Scallion.Count}토막";

        public override void Gauges(List<Gauge> list) =>
            list.Add(Zone($"쪽파 {cuts.Count + 1}번째", Piece * 10, 8, 2, 4, $"{Piece * 10:0.#}mm", "2~4mm"));

        public override Callout? Shout => Piece >= .2f && Piece <= .4f ? new Callout("지금 자르기!", "#a8dcb0") : (Callout?)null;

        public override void Art(PixelCanvas a)
        {
            Board(a);
            OchazukeArt.RingPile(a, Pile.x, Pile.y, 8 + S.Scallion.Count * .5f, 4 + S.Scallion.Count * .2f, S.Scallion.Count * 3);
            OchazukeArt.Scallions(a, X0, X0 + L * Ppcm, Cy, Green * Ppcm, Last * Ppcm);
        }

        public override void ArtTop(PixelCanvas a)
        {
            if (!Done)
                Knife(a, X0 + knife * Ppcm, act > 0 ? Cy + 10 : Cy - 16);
        }
    }

    // ====================================================================== 6. 밥 · 쪽파 · 연어
    internal sealed class BowlRiceGame : OchaGame
    {
        private enum Phase { Rice, Scallion, Salmon, End }
        private static readonly Vector2 BowlC = new Vector2(150, 94), PotAt = new Vector2(44, 112), DishAt = new Vector2(278, 66), FishAt = new Vector2(276, 136);
        private Phase phase;
        private int scoops, pinches;
        private float act, wait, place;

        public BowlRiceGame(KitchenContext k, OchaState s) : base(k, s)
        {
            S.Rice = S.Rings = 0;
            S.Salmon = false;
        }

        public override void Update(float dt, bool active)
        {
            idle += dt;
            act = Mathf.Max(0, act - dt);
            wait = Mathf.Max(0, wait - dt);
            if (place > 0)
            {
                place = Mathf.Min(1, place + dt * 2.4f);
                if (place >= 1)
                {
                    place = 0;
                    S.Salmon = true;
                    phase = Phase.End;
                    End();
                }

                return;
            }

            if (!active || Done || wait > 0)
                return;
            if (phase == Phase.Rice && Settled(scoops, 1.9f))
            {
                phase = Phase.Scallion;
                wait = .4f;
            }
            else if (phase == Phase.Scallion && Settled(pinches, 2.9f))
            {
                phase = Phase.Salmon;
                wait = .4f;
            }
        }

        public override void Down(Vector2 p) => Submit();

        public override void Submit()
        {
            if (Done || wait > 0 || place > 0 || phase == Phase.End)
                return;
            idle = 0;
            act = .4f;
            switch (phase)
            {
                case Phase.Rice:
                    scoops++;
                    S.Rice = scoops;
                    K.Play(Sfx.Plop);
                    break;
                case Phase.Scallion:
                    pinches++;
                    S.Rings = pinches;
                    K.Play(Sfx.Salt);
                    break;
                default:
                    place = .01f;
                    K.Play(Sfx.Plop);
                    break;
            }

            Commit();
        }

        private void End()
        {
            int r = Band(scoops, 1.9f, 2.1f, .9f, 3.1f, 70, 40), sc = Band(pinches, 2.9f, 5.1f, 1.9f, 7.1f, 70, 40);
            int score = (r + sc * 2) / 3;
            Grade(score, score >= 90 ? "밥 반 공기에 쪽파를 듬뿍 얹고 연어를 올렸어요" : r < 100 ? "밥 양이 반 공기가 아니에요" : pinches < 3 ? "쪽파는 많이 넣어요" : "쪽파가 너무 많아 연어가 가려요");
        }

        public override (int, string) Timeout()
        {
            S.Salmon = true;
            Commit();
            return ((int)phase * 20, "밥 → 쪽파 많이 → 연어");
        }

        public override void Skip()
        {
            S.Rice = 2;
            S.Rings = 4;
            S.Salmon = true;
        }

        public override string Measure() => $"밥 {scoops}주걱 · 쪽파 {pinches}꼬집";

        public override void Gauges(List<Gauge> list)
        {
            switch (phase)
            {
                case Phase.Rice:
                    list.Add(Zone("밥 반 공기", scoops, 4, 1.9f, 2.1f, $"{scoops}주걱", "반 공기"));
                    break;
                case Phase.Scallion:
                    list.Add(Zone("쪽파 많이", pinches, 7, 2.9f, 5.1f, $"{pinches}꼬집", "많이"));
                    break;
                default:
                    list.Add(Plain("연어 올리기", place, "올리기"));
                    break;
            }
        }

        public override void Art(PixelCanvas a)
        {
            PuddingArt.Saucepan(a, PotAt.x, PotAt.y, 30, 13, 18, FriedRiceArt.Rice[3], Mathf.Max(.25f, 1 - scoops * .3f), 0, K.Time);
            EggplantArt.Plate(a, DishAt.x, DishAt.y, 24, 12);
            OchazukeArt.RingPile(a, DishAt.x, DishAt.y - 1, 16, 6, Mathf.Max(6, 60 - pinches * 14));
            EggplantArt.Plate(a, FishAt.x, FishAt.y + 3, 28, 12);
            if (!S.Salmon && place <= 0)
                OchazukeArt.Salmon(a, FishAt.x, FishAt.y - 4, 36, 14, 11, S.SearAvg, S.SearAvg * .95f, 0, 2);
            Served(a, S, BowlC.x, BowlC.y, 58, 24, 34, K.Time, 0, scoops, pinches, S.Salmon);
            if (place > 0)
            {
                Vector2 p = Vector2.Lerp(FishAt, BowlC + new Vector2(12, -6), place) + new Vector2(0, -Mathf.Sin(place * Mathf.PI) * 24);
                OchazukeArt.Salmon(a, p.x, p.y, 38, 15, 11, S.SearAvg, S.SearAvg * .95f, 0, 2);
            }
        }

        public override void ArtTop(PixelCanvas a)
        {
            if (Done || wait > 0 || place > 0)
                return;
            float t = act > 0 ? 1 - act / .4f : 0;
            switch (phase)
            {
                case Phase.Rice:
                {
                    Vector2 p = Vector2.Lerp(PotAt + new Vector2(0, -16), BowlC + new Vector2(0, -14), t) + new Vector2(0, -Mathf.Sin(t * Mathf.PI) * 18);
                    a.FillRect(p.x - 1, p.y - 22, 3, 18, KitchenArt.Out);
                    a.FillRect(p.x, p.y - 21, 1, 16, Hex("#e8dcc0"));
                    a.Ellipse(p.x, p.y, 7, 5, KitchenArt.Out);
                    a.Ellipse(p.x, p.y, 6, 4, Hex("#f0e8d4"));
                    if (act > 0)
                        a.Ellipse(p.x, p.y - 2, 5, 3, FriedRiceArt.Rice[4]);
                    break;
                }
                case Phase.Scallion:
                    if (act > 0)
                        a.Blit(HandDown, BowlC.x - 24 + (pinches % 3) * 8, BowlC.y - 52 + t * 6);
                    else
                        Arrow(a, DishAt.x, DishAt.y - 12);
                    break;
                default:
                    Arrow(a, FishAt.x, FishAt.y - 16);
                    break;
            }
        }
    }

    // ====================================================================== 7. 육수 두르기 · 파김치
    internal sealed class PourBrothGame : OchaGame
    {
        private static readonly Vector2 BowlC = new Vector2(146, 94), PotAt = new Vector2(276, 72), SideAt = new Vector2(276, 136), SideTo = new Vector2(240, 136);
        private bool holding, sidePhase;
        private float ml, wait, fly, angle;

        public PourBrothGame(KitchenContext k, OchaState s) : base(k, s)
        {
            S.Broth = 0;
            S.Side = false;
        }

        public override void Update(float dt, bool active)
        {
            wait = Mathf.Max(0, wait - dt);
            if (fly > 0)
            {
                fly = Mathf.Min(1, fly + dt * 2.4f);
                if (fly >= 1)
                {
                    S.Side = true;
                    End();
                }

                return;
            }

            if (Done || !active)
                return;
            if (!sidePhase && holding && wait <= 0)
            {
                idle = 0;
                ml = Mathf.Min(300, ml + dt * 40);
                angle += dt * 2.4f;
                S.Broth = ml;
                if (R < dt * 4)
                    K.Play(Sfx.Pour);
                Commit();
            }
            else
                idle += dt;

            if (!sidePhase && !holding && Settled(ml, 140))
            {
                sidePhase = true;
                wait = .4f;
            }
        }

        public override void Down(Vector2 p)
        {
            if (Done)
                return;
            if (sidePhase)
            {
                // Taken even during the short pause, so a press that lands then is not lost.
                if (fly <= 0)
                {
                    fly = .01f;
                    K.Play(Sfx.Plop);
                }

                return;
            }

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
            int score = Band(ml, 140, 170, 100, 220, 70, 40);
            Grade(score, score >= 90 ? $"육수 {ml:0}ml를 연어를 피해 가장자리로 두르고 파김치를 곁들였어요" : ml < 140 ? "육수가 모자라 밥이 말라요" : "육수가 너무 많아 연어가 잠겼어요");
        }

        public override (int, string) Timeout()
        {
            S.Side = true;
            Commit();
            return (sidePhase ? 60 : 10, "누르고 있다가 150ml에서 떼요");
        }

        public override void Skip()
        {
            S.Broth = 150;
            S.Side = true;
        }

        public override string Measure() => $"육수 {ml:0}ml";

        public override void Gauges(List<Gauge> list)
        {
            if (!sidePhase)
                list.Add(Zone("육수를 겉으로 두르기", ml, 300, 140, 170, $"{ml:0}ml", "150ml"));
            else
                list.Add(Plain("파김치 곁들이기", fly, "곁들이기"));
        }

        public override void Art(PixelCanvas a)
        {
            Served(a, S, BowlC.x, BowlC.y, 60, 25, 34, K.Time, ml / 150f);
            PuddingArt.Saucepan(a, PotAt.x, PotAt.y, 26, 12, 12, OchazukeArt.BrothColor(S.SteepLook, S.Dashi), Mathf.Max(.2f, .9f - ml / 300f), 0, K.Time);
            if (!S.Side)
            {
                Vector2 p = fly > 0 ? Vector2.Lerp(SideAt, SideTo, fly) + new Vector2(0, -Mathf.Sin(fly * Mathf.PI) * 16) : SideAt;
                OchazukeArt.Pakimchi(a, p.x, p.y);
            }
            else
                OchazukeArt.Pakimchi(a, SideTo.x, SideTo.y);
        }

        public override void ArtTop(PixelCanvas a)
        {
            if (Done)
                return;
            if (sidePhase)
            {
                if (fly <= 0 && wait <= 0)
                    Arrow(a, SideAt.x, SideAt.y - 16);
                return;
            }

            if (!holding)
            {
                Arrow(a, PotAt.x, PotAt.y - 18);
                return;
            }

            // A ladle going round the rim, pouring down the inside edge.
            float x = BowlC.x + Mathf.Cos(angle) * 52, y = BowlC.y + Mathf.Sin(angle) * 20 - 18;
            for (float yy = y + 4; yy < BowlC.y + Mathf.Sin(angle) * 20; yy++)
                a.FillRect(Mathf.Round(x) - 1, yy, 2, 1, OchazukeArt.BrothColor(S.SteepLook, S.Dashi));
            a.Ellipse(x, y, 8, 4, KitchenArt.Out);
            a.Ellipse(x, y, 7, 3, Sh(KitchenArt.Steel, .8f, 0, 0));
            for (int k = 0; k < 26; k++)
                a.FillRect(Mathf.Round(x + 6 + k * .7f), Mathf.Round(y - 2 - k * .8f), 2, 1, k == 0 ? KitchenArt.Out : KitchenArt.Steel[3]);
        }
    }
}
