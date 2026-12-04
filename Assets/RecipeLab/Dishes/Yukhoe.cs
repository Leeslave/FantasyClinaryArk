using System.Collections.Generic;
using UnityEngine;
using static FantasyClinaryArk.Px;

namespace FantasyClinaryArk
{
    /// <summary>
    /// One B02 육회 as it is being made. The source gives the order (궁채 잘게 다져 섞기, 차이브 곱게, 소스를 담고 모양,
    /// 큐어링한 노른자를 갈아 올리기, 차이브 약간, 김부각과 함께) but no weights, no sauce recipe and no curing method,
    /// so the amounts are decided: 육회 150g, 궁채 2~4mm, 차이브 1~2mm, 소스 1.5큰술, 2~3번 눌러 모양, 노른자 1개,
    /// 차이브 1~2꼬집, 김부각 2~3장. The yolk is cured beforehand.
    /// </summary>
    internal sealed class YukhoeState
    {
        public List<float> Gung = new List<float>(), Chive = new List<float>();
        public float Mix = 1, Sauce = 1f;
        public int Scoops = 4, Presses = 2, Grates = 6, Hits = 6, Pinches = 2, Bugak = 2;
        public List<float> Misses = new List<float>();
        public System.Action Changed;

        /// <summary>How the round looks: 0 loose, 1 neat and firm, above that squashed.</summary>
        public float Press => Presses <= 2 ? Presses / 2f : Presses <= 3 ? 1 : 1 + (Presses - 3) * .3f;

        public void Reset()
        {
            Gung = new List<float>();
            Chive = new List<float>();
            Mix = Sauce = 0;
            Scoops = Presses = Grates = Hits = Pinches = Bugak = 0;
            Misses = new List<float>();
            Changed?.Invoke();
        }

        /// <summary>The result card's one line: the few amounts that make this dish. It has to fit the card (the sim measures it).</summary>
        public string Summary() =>
            $"궁채 {Gung.Count}조각 · 소스 {Sauce:0.#}큰술 · 노른자 {Hits}/{Grates}번";
    }

    internal static class Yukhoe
    {
        public static PotatoKitchen.CustomCourse Course(Recipe recipe)
        {
            var s = new YukhoeState();
            for (int i = 0; i < 16; i++)
                s.Gung.Add(.3f);
            for (int i = 0; i < 22; i++)
                s.Chive.Add(.14f);
            var course = new PotatoKitchen.CustomCourse
            {
                Dish = "육회",
                Stage = recipe.Id,
                FinishLabel = "완성된 육회 보기",
                GoodLine = "궁채가 아삭, 노른자가 고소해. 김부각에 올려서 한입에 먹어 봐!",
                BadLine = "음… 모양이 흐트러졌거나 노른자가 접시에 흩어졌네. 다음엔 천천히 해 보자.",
            };
            s.Changed = () => course.Measure = s.Summary();
            course.Reset = s.Reset;
            course.DrawResult = (art, k) =>
            {
                YukhoeGame.Plated(art, s, 94, 98, 80, 40, k.Time);
                k.Parts.Draw(art);
            };
            course.Steps = new[]
            {
                new PotatoKitchen.StepDef
                {
                    Name = "궁채 잘게 다져 섞기", Time = 60, Demo = PotatoKitchen.Demo.Tap,
                    Make = k => new GungGame(k, s),
                    Desc = "가락시장에서 사 온 육회거리를 써요. 궁채를 잘게 다져 고기에 섞어요. 원문에 양이 없어 육회 150g, 궁채는 2~4mm로 정했어요. 섞는 건 고루 퍼질 만큼만, 너무 오래 주무르면 고기가 질척해져요.",
                    Hint = "칼이 2~4mm에 올 때 자르기 → 고기에 섞기 3~4번", Clue = "원문 1~2 · 육회거리를 사 오고, 궁채를 잘게 다져서 섞는다"
                },
                new PotatoKitchen.StepDef
                {
                    Name = "차이브 곱게 썰기", Time = 50, Demo = PotatoKitchen.Demo.Tap,
                    Make = k => new ChiveGame(k, s),
                    Desc = "차이브를 곱게 송송 썰어요. 원문에 굵기가 없어 1~2mm로 정했어요. 일부는 위에 올릴 거예요.",
                    Hint = "칼이 1~2mm에 올 때 자르기", Clue = "원문 3 · 차이브도 곱게 썬다"
                },
                new PotatoKitchen.StepDef
                {
                    Name = "소스를 담고 모양 내기", Time = 50, Demo = PotatoKitchen.Demo.Tap,
                    Make = k => new ShapeYukhoeGame(k, s),
                    Desc = "접시에 소스를 담고, 그 위에 링을 놓고 육회를 채워 모양을 내요. 원문에 없어 정한 소스는 간장 1작은술·설탕 ½작은술·참기름 1작은술·마늘 ¼작은술이에요. 보완본에서 준비한 소스를 약 1큰술 써요. 2~3번 꾹꾹 눌러야 흐트러지지 않고, 너무 누르면 뭉개져요.",
                    Hint = "소스 2숟갈(약1큰술) → 육회 4숟갈 → 2~3번 누르기", Clue = "원문 4 · 소스를 담고 모양을 내준다"
                },
                new PotatoKitchen.StepDef
                {
                    Name = "큐어링한 노른자 갈아 올리기", Time = 40, Demo = PotatoKitchen.Demo.Tap,
                    Make = k => new YolkGame(k, s),
                    Desc = "미리 큐어링해 둔 노른자 1개를 강판에 갈아 육회 위에 눈처럼 올려요(살균 달걀을 쓰는 절임·건조 준비법은 요리책의 보완본을 따라요). 강판이 육회 위를 지날 때 갈아야 접시에 흩어지지 않아요. 노른자 1개로 6번 갈아요.",
                    Hint = "강판이 육회 위에 올 때 갈기 × 6", Clue = "원문 5 · 큐어링 해준 노른자를 갈아서 올린다"
                },
                new PotatoKitchen.StepDef
                {
                    Name = "차이브 약간 · 김부각 곁들이기", Time = 36, Demo = PotatoKitchen.Demo.Tap,
                    Make = k => new FinishYukhoeGame(k, s),
                    Desc = "썰어 둔 차이브를 약간 올리고 김부각을 곁들여요. 원문의 '약간'은 1~2꼬집, 김부각은 2~3장으로 정했어요.",
                    Hint = "차이브 1~2꼬집 → 김부각 2~3장", Clue = "원문 6~7 · 차이브를 약간 올리고, 김부각이랑 같이 먹는다"
                }
            };
            course.Measure = s.Summary();
            return course;
        }
    }

    // ====================================================================== shared
    internal abstract class YukhoeGame : LabGame
    {
        protected readonly YukhoeState S;
        private static PixelSprite board;

        protected YukhoeGame(KitchenContext k, YukhoeState s) : base(k) => S = s;

        protected override void Commit() => S.Changed?.Invoke();

        protected static void Board(PixelCanvas a)
        {
            board ??= KitchenArt.CuttingBoard(236, 104);
            a.Blit(board, 34, 44);
        }

        /// <summary>
        /// The plate as far as it has got: sauce, the round (pressed <paramref name="press"/>), yolk that missed,
        /// yolk on top, chives and 김부각.
        /// </summary>
        public static void Plated(PixelCanvas a, YukhoeState s, float cx, float cy, float rx, float ry, float time, float sauce = -1, float press = -1,
            float snow = -1, int pinches = -1, int bugak = -1, float fill = 1)
        {
            float k = rx / 80;
            float px = cx - 4 * k, py = cy + 6 * k, r = 24 * k;
            YukhoeArt.Plate(a, cx, cy, rx, ry);
            YukhoeArt.SaucePool(a, px, py, (sauce < 0 ? s.Sauce : sauce) * k, time);
            if (fill <= 0)
                return;
            float pr = press < 0 ? s.Press : press;
            for (int i = 0; i < s.Misses.Count; i++)
            {
                float mx = px + (s.Misses[i] - .5f) * 160 * k;
                YukhoeArt.Crumbs(a, mx, py + (Hash(i, 5) - .5f) * 10 * k, i + 3);
            }

            YukhoeArt.Puck(a, px, py, r, pr, 4, .25f, fill);
            float top = YukhoeArt.PuckTop(py, pr, fill);
            float sn = snow < 0 ? s.Hits / 6f : snow;
            YukhoeArt.Snow(a, px, top, r, sn, 2);
            int pin = pinches < 0 ? s.Pinches : pinches;
            for (int i = 0; i < pin * 12; i++)
            {
                float ang = Hash(i, 71) * Mathf.PI * 2, d = Mathf.Sqrt(Hash(73, i)) * r * .8f;
                YukhoeArt.ChiveRing(a, px + Mathf.Cos(ang) * d, top - 1 - sn * 1.5f + Mathf.Sin(ang) * d * .42f, i);
            }

            int b = bugak < 0 ? s.Bugak : bugak;
            // The crisps lean against the round on the right, a third one in front on the left.
            if (b >= 1)
                YukhoeArt.Bugak(a, px + 44 * k, py - 6 * k, 30 * k, 15 * k, 7, 6 * k);
            if (b >= 2)
                YukhoeArt.Bugak(a, px + 50 * k, py + 10 * k, 30 * k, 14 * k, 12, -5 * k);
            if (b >= 3)
                YukhoeArt.Bugak(a, px - 46 * k, py + 12 * k, 28 * k, 14 * k, 17, 4 * k);
            if (b >= 4)
                YukhoeArt.Bugak(a, px - 50 * k, py - 6 * k, 28 * k, 13 * k, 22, -4 * k);
        }
    }

    /// <summary>The knife walking along whatever lies on the board, cutting where the player presses.</summary>
    internal abstract class BoardCutGame : YukhoeGame
    {
        protected readonly List<float> cuts = new List<float>();
        protected float knife, act;

        protected BoardCutGame(KitchenContext k, YukhoeState s) : base(k, s) { }

        protected abstract float Length { get; }
        protected abstract float Speed { get; }
        protected abstract float MaxPiece { get; }
        protected abstract float MinPiece { get; }
        protected float Last => cuts.Count == 0 ? 0 : cuts[cuts.Count - 1];
        protected float Piece => knife - Last;

        protected void Advance(float dt) => knife = Mathf.Min(Mathf.Min(Length, Last + MaxPiece), knife + dt * Speed);

        /// <summary>Cuts at the knife; returns the piece, or -1 if the knife has not moved far enough.</summary>
        protected float Cut()
        {
            if (Piece < MinPiece)
                return -1;
            idle = 0;
            act = .25f;
            float piece = Piece;
            cuts.Add(knife);
            K.Play(Sfx.Stamp);
            K.Shake = .04f;
            return piece;
        }
    }

    // ====================================================================== 1. 궁채 다져 섞기
    internal sealed class GungGame : BoardCutGame
    {
        private const float L = 5, Ppcm = 22, X0 = 120, Cy = 96;
        private static readonly Vector2 BowlC = new Vector2(160, 100), Pile = new Vector2(84, 112);
        private bool mixing;
        private int folds;
        private float wait, swirl;

        public GungGame(KitchenContext k, YukhoeState s) : base(k, s)
        {
            S.Gung = new List<float>();
            S.Mix = 0;
        }

        protected override float Length => L;
        protected override float Speed => .4f;
        protected override float MaxPiece => 1;
        protected override float MinPiece => .12f;
        private float Mix => folds * .25f;

        public override void Update(float dt, bool active)
        {
            idle += dt;
            act = Mathf.Max(0, act - dt);
            wait = Mathf.Max(0, wait - dt);
            swirl = Mathf.Max(0, swirl - dt);
            if (!active || Done || wait > 0)
                return;
            if (!mixing)
                Advance(dt);
            else if (Settled(Mix, .75f))
                End();
        }

        public override void Down(Vector2 p) => Submit();

        public override void Submit()
        {
            if (Done || wait > 0)
                return;
            if (!mixing)
            {
                float piece = Cut();
                if (piece < 0)
                    return;
                S.Gung.Add(piece);
                if (Length - knife < .3f)
                {
                    mixing = true;
                    wait = .5f;
                }
            }
            else
            {
                idle = 0;
                act = .45f;
                swirl = .45f;
                folds++;
                S.Mix = Mix;
                K.Play(Sfx.Stir);
            }

            Commit();
        }

        private void End()
        {
            int cut = 0;
            foreach (float p in S.Gung)
                cut += Band(p, .2f, .4f, .12f, .6f, 70, 35);
            cut = S.Gung.Count == 0 ? 0 : cut / S.Gung.Count;
            int mix = Band(Mix, .75f, 1, .5f, 1.25f, 70, 40);
            int score = (cut * 3 + mix * 2) / 5;
            string note = score >= 90 ? $"궁채 {S.Gung.Count}조각을 잘게 다져 고기에 고루 섞었어요"
                : cut < 100 ? "궁채 크기가 들쭉날쭉해요. 2~4mm로 잘게" : Mix < .75f ? "궁채가 한쪽에 몰려 있어요" : "너무 주물러 고기가 질척해요";
            Grade(score, note);
        }

        public override (int, string) Timeout()
        {
            if (S.Gung.Count == 0)
                S.Gung.AddRange(new[] { 1f, 1f, 1f });
            Commit();
            return (mixing ? 40 : 10, "칼이 2~4mm에 올 때 자르고, 고기에 고루 섞어요");
        }

        public override void Skip()
        {
            S.Gung = new List<float>();
            for (int i = 0; i < 16; i++)
                S.Gung.Add(.3f);
            S.Mix = 1;
        }

        public override string Measure() => mixing ? $"섞기 {folds}번" : $"궁채 {S.Gung.Count}조각";

        public override void Gauges(List<Gauge> list)
        {
            if (!mixing)
                list.Add(Zone($"궁채 {cuts.Count + 1}번째", Piece * 10, 8, 2, 4, $"{Piece * 10:0.#}mm", "2~4mm"));
            else
                list.Add(Zone("고기와 섞기", Mix, 1.75f, .75f, 1, Mix > 1 ? "질척해요" : Mix >= .75f ? "고루 섞였어요" : $"{folds}번", "고루"));
        }

        public override Callout? Shout => !mixing && Piece >= .2f && Piece <= .4f ? new Callout("지금 자르기!", "#a8dcb0") : (Callout?)null;

        public override void Art(PixelCanvas a)
        {
            if (!mixing)
            {
                Board(a);
                // The beef waiting in its bowl at the back.
                SteelBowl(a, 262, 62, 38, 15, 10, c => YukhoeArt.Mound(c, 262, 63, 31, 10, 1, 0, 0));
                YukhoeArt.GungPile(a, Pile.x, Pile.y, S.Gung.Count);
                YukhoeArt.Stems(a, X0, X0 + L * Ppcm, Cy, Last * Ppcm);
                return;
            }

            float t = swirl > 0 ? 1 - swirl / .45f : 0;
            SteelBowl(a, BowlC.x, BowlC.y, 72, 32, 18, c =>
                YukhoeArt.Mound(c, BowlC.x + Mathf.Sin(t * Mathf.PI) * 2, BowlC.y + 1, 63, 25, 1, Mathf.Max(10, S.Gung.Count * 2), Mix));
        }

        public override void ArtTop(PixelCanvas a)
        {
            if (Done)
                return;
            if (!mixing)
            {
                if (wait <= 0)
                    Knife(a, X0 + knife * Ppcm, act > 0 ? Cy + 10 : Cy - 14);
                return;
            }

            // Chopsticks lifting and folding the beef over.
            float t = swirl > 0 ? 1 - swirl / .45f : 0;
            float ang = t * Mathf.PI * 2;
            YukhoeArt.Chopsticks(a, BowlC.x + Mathf.Cos(ang) * 26, BowlC.y - 4 + Mathf.Sin(ang) * 10 - (swirl > 0 ? 6 : 0), swirl > 0 ? 0 : 2);
        }
    }

    // ====================================================================== 2. 차이브 곱게
    internal sealed class ChiveGame : BoardCutGame
    {
        private const float L = 3, Ppcm = 30, X0 = 120, Cy = 96;
        private static readonly Vector2 Pile = new Vector2(96, 112);

        public ChiveGame(KitchenContext k, YukhoeState s) : base(k, s)
        {
            S.Chive = new List<float>();
        }

        protected override float Length => L;
        protected override float Speed => .2f;
        protected override float MaxPiece => .5f;
        protected override float MinPiece => .06f;

        public override void Update(float dt, bool active)
        {
            idle += dt;
            act = Mathf.Max(0, act - dt);
            if (!active || Done)
                return;
            Advance(dt);
        }

        public override void Down(Vector2 p) => Submit();

        public override void Submit()
        {
            if (Done)
                return;
            float piece = Cut();
            if (piece < 0)
                return;
            S.Chive.Add(piece);
            if (Length - knife < .15f)
                End();
            Commit();
        }

        private void End()
        {
            int sum = 0;
            foreach (float p in S.Chive)
                sum += Band(p, .1f, .2f, .08f, .3f, 70, 35);
            int score = S.Chive.Count == 0 ? 0 : sum / S.Chive.Count;
            Grade(score, score >= 90 ? $"차이브를 {S.Chive.Count}토막으로 곱게 썰었어요" : "굵게 썬 곳이 있어요. 1~2mm로 곱게");
        }

        public override (int, string) Timeout()
        {
            if (S.Chive.Count == 0)
                S.Chive.AddRange(new[] { .5f, .5f, .5f });
            Commit();
            return (Mathf.Min(40, S.Chive.Count * 2), "칼이 1~2mm에 올 때 잘라요");
        }

        public override void Skip()
        {
            S.Chive = new List<float>();
            for (int i = 0; i < 22; i++)
                S.Chive.Add(.14f);
        }

        public override string Measure() => $"차이브 {S.Chive.Count}토막";

        public override void Gauges(List<Gauge> list) =>
            list.Add(Zone($"차이브 {cuts.Count + 1}번째", Piece * 10, 5, 1, 2, $"{Piece * 10:0.#}mm", "1~2mm"));

        public override Callout? Shout => Piece >= .1f && Piece <= .2f ? new Callout("지금 자르기!", "#a8dcb0") : (Callout?)null;

        public override void Art(PixelCanvas a)
        {
            Board(a);
            YukhoeArt.ChivePile(a, Pile.x, Pile.y, S.Chive.Count);
            YukhoeArt.Chives(a, X0, X0 + L * Ppcm + 10, Cy, Last * Ppcm);
        }

        public override void ArtTop(PixelCanvas a)
        {
            if (!Done)
                Knife(a, X0 + knife * Ppcm, act > 0 ? Cy + 6 : Cy - 14);
        }
    }

    // ====================================================================== 3. 소스를 담고 모양 내기
    internal sealed class ShapeYukhoeGame : YukhoeGame
    {
        private enum Phase { Sauce, Fill, Press, Lift }
        private static readonly Vector2 PlateC = new Vector2(150, 100), DishAt = new Vector2(40, 80), BowlAt = new Vector2(274, 92);
        private const float Rx = 84, Ry = 42;
        private Phase phase;
        private int spoons, scoops, presses;
        private float act, wait, lift;

        public ShapeYukhoeGame(KitchenContext k, YukhoeState s) : base(k, s)
        {
            S.Sauce = 0;
            S.Scoops = S.Presses = 0;
        }

        private float Sauce => spoons * .5f;
        private Vector2 Puck => PlateC + new Vector2(-4, 6);

        public override void Update(float dt, bool active)
        {
            idle += dt;
            act = Mathf.Max(0, act - dt);
            wait = Mathf.Max(0, wait - dt);
            if (Done)
                return;
            if (phase == Phase.Lift)
            {
                lift = Mathf.Min(1, lift + dt * 1.4f);
                if (lift >= 1)
                    End();
                return;
            }

            if (!active || wait > 0)
                return;
            if (phase == Phase.Sauce && Settled(Sauce, .9f))
            {
                phase = Phase.Fill;
                wait = .4f;
            }
            else if (phase == Phase.Press && Settled(presses, 1.9f))
            {
                phase = Phase.Lift;
                K.Play(Sfx.Tap);
            }
        }

        public override void Down(Vector2 p) => Submit();

        public override void Submit()
        {
            if (Done || wait > 0 || phase == Phase.Lift)
                return;
            idle = 0;
            act = .4f;
            switch (phase)
            {
                case Phase.Sauce:
                    spoons++;
                    S.Sauce = Sauce;
                    K.Play(Sfx.Drip);
                    break;
                case Phase.Fill:
                    scoops++;
                    S.Scoops = scoops;
                    K.Play(Sfx.Plop);
                    if (scoops >= 4)
                    {
                        phase = Phase.Press;
                        wait = .5f;
                    }

                    break;
                default:
                    presses++;
                    S.Presses = presses;
                    K.Play(Sfx.Tap);
                    K.Shake = .04f;
                    break;
            }

            Commit();
        }

        private void End()
        {
            int sauce = Band(Sauce, .9f, 1.1f, .5f, 2f, 70, 40), press = Band(presses, 1.9f, 3.1f, .9f, 4.1f, 65, 30);
            int score = (sauce + press * 2) / 3;
            string note = score >= 90 ? $"소스 {Sauce:0.#}큰술 위에 {presses}번 눌러 동그랗게 모양을 냈어요"
                : sauce < 100 ? Sauce < .9f ? "소스가 모자라요" : "소스가 너무 많아 육회가 잠겨요"
                : presses < 2 ? "덜 눌러 모양이 흐트러져요" : "너무 눌러 고기가 뭉개졌어요";
            Grade(score, note);
        }

        public override (int, string) Timeout()
        {
            S.Scoops = 4;
            S.Presses = Mathf.Max(1, presses);
            Commit();
            return ((int)phase * 20, "소스를 담고 링에 채워 2~3번 눌러요");
        }

        public override void Skip()
        {
            S.Sauce = 1f;
            S.Scoops = 4;
            S.Presses = 2;
        }

        public override string Measure() => $"소스 {Sauce:0.#}큰술 · 육회 {scoops}/4숟갈 · {presses}번 누름";

        public override void Gauges(List<Gauge> list)
        {
            switch (phase)
            {
                case Phase.Sauce:
                    list.Add(Zone("소스 담기", Sauce, 3, .9f, 1.1f, $"{Sauce:0.#}큰술", "약1큰술"));
                    break;
                case Phase.Fill:
                    list.Add(Plain("링에 육회 채우기", scoops / 4f, $"{scoops}/4숟갈"));
                    break;
                case Phase.Press:
                    list.Add(Zone("꾹꾹 눌러 모양 잡기", presses, 5, 1.9f, 3.1f, presses > 3 ? "뭉개져요" : $"{presses}번", "2~3번"));
                    break;
                default:
                    list.Add(Plain("링 빼기", lift, "천천히"));
                    break;
            }
        }

        public override void Art(PixelCanvas a)
        {
            YukhoeArt.SauceDish(a, DishAt.x, DishAt.y, 1 - Sauce / 3);
            float left = 1 - scoops / 4f;
            SteelBowl(a, BowlAt.x, BowlAt.y, 36, 15, 11, c =>
            {
                if (left > 0)
                    YukhoeArt.Mound(c, BowlAt.x, BowlAt.y + 1 + (1 - left) * 3, 29 * (.5f + .5f * left), 10 * (.5f + .5f * left), 1, 14, 1);
            });

            YukhoeArt.Plate(a, PlateC.x, PlateC.y, Rx, Ry);
            YukhoeArt.SaucePool(a, Puck.x, Puck.y, Sauce * 1.05f, K.Time);
            if (phase == Phase.Sauce)
                return;
            float ringUp = phase == Phase.Lift ? lift * 34 : 0;
            if (ringUp < 30)
                YukhoeArt.Ring(a, Puck.x, Puck.y - ringUp, 26, 17, false);
            float fill = Mathf.Clamp01(scoops / 4f);
            float push = phase == Phase.Press && act > 0 ? Mathf.Sin((1 - act / .4f) * Mathf.PI) * .15f : 0;
            if (fill > 0)
                YukhoeArt.Puck(a, Puck.x, Puck.y, 24, S.Press + push, 4, .25f, fill);
            if (ringUp < 30)
                YukhoeArt.Ring(a, Puck.x, Puck.y - ringUp, 26, 17, true);
        }

        public override void ArtTop(PixelCanvas a)
        {
            if (Done || phase == Phase.Lift)
                return;
            float t = act > 0 ? 1 - act / .4f : 0;
            switch (phase)
            {
                case Phase.Sauce:
                    if (act > 0)
                        DongpoArt.Spoon(a, Puck.x - 6 + (spoons % 2) * 10, Puck.y - 18, YukhoeArt.SauceC, t);
                    else
                        Arrow(a, DishAt.x, DishAt.y - 12);
                    break;
                case Phase.Fill:
                    if (act > 0)
                    {
                        Vector2 p = Vector2.Lerp(BowlAt + new Vector2(0, -12), Puck + new Vector2(0, -30), t) + new Vector2(0, -Mathf.Sin(t * Mathf.PI) * 14);
                        DongpoArt.Spoon(a, p.x, p.y, YukhoeArt.BeefC, 0);
                    }
                    else
                        Arrow(a, BowlAt.x, BowlAt.y - 18);
                    break;
                default:
                    // A spoon back pressing the top flat.
                    float y = YukhoeArt.PuckTop(Puck.y, S.Press) - 4 - (act > 0 ? (1 - Mathf.Sin(t * Mathf.PI)) * 10 : 12);
                    a.Ellipse(Puck.x, y, 13, 4, KitchenArt.Out);
                    a.Ellipse(Puck.x, y, 12, 3, Sh(KitchenArt.Steel, .8f, 0, 0));
                    a.FillRect(Puck.x + 10, y - 22, 3, 22, KitchenArt.Out);
                    a.FillRect(Puck.x + 11, y - 21, 1, 20, KitchenArt.Steel[4]);
                    break;
            }
        }
    }

    // ====================================================================== 4. 노른자 갈아 올리기
    internal sealed class YolkGame : YukhoeGame
    {
        private static readonly Vector2 PlateC = new Vector2(150, 104);
        private const float Rx = 84, Ry = 42, Sweep0 = 70, Sweep = 160, Period = 3.6f, Lo = .3625f, Hi = .6375f;
        private int grates, hits;
        private float act, clock, ending = -1;

        public YolkGame(KitchenContext k, YukhoeState s) : base(k, s)
        {
            S.Grates = S.Hits = 0;
            S.Misses = new List<float>();
        }

        private float Pos
        {
            get
            {
                float f = clock / Period % 1;
                return f < .5f ? f * 2 : 2 - f * 2;
            }
        }

        private float GraterX => Sweep0 + Pos * Sweep;
        private float GraterY => YukhoeArt.PuckTop(PlateC.y + 6, S.Press) - 30;

        public override void Update(float dt, bool active)
        {
            idle += dt;
            act = Mathf.Max(0, act - dt);
            if (Done)
                return;
            if (ending >= 0)
            {
                ending += dt;
                if (ending > .8f)
                    End();
                return;
            }

            if (active)
                clock += dt;
        }

        public override void Down(Vector2 p) => Submit();

        public override void Submit()
        {
            if (Done || ending >= 0 || grates >= 6)
                return;
            idle = 0;
            act = .3f;
            grates++;
            bool on = Pos >= Lo && Pos <= Hi;
            if (on)
                hits++;
            else
                S.Misses.Add(Pos);
            S.Grates = grates;
            S.Hits = hits;
            K.Play(Sfx.Grate);
            float landY = on ? YukhoeArt.PuckTop(PlateC.y + 6, S.Press) : PlateC.y + 6 + (R - .5f) * 10;
            for (int i = 0; i < 26; i++)
                K.Parts.Emit(GraterX + (R - .5f) * 14, GraterY + 3, (R - .5f) * 10, 20 + R * 20, R < .5f ? YukhoeArt.SnowC : Hex("#ffd878"), .6f, 160, 1,
                    landY + (R - .5f) * 6, true);
            if (grates >= 6)
                ending = 0;
            Commit();
        }

        private void End()
        {
            int score = hits >= 6 ? 100 : hits == 5 ? 85 : hits == 4 ? 70 : hits * 15;
            Grade(score, score >= 90 ? "노른자 1개를 모두 육회 위에 소복이 갈아 올렸어요"
                : hits >= 4 ? $"{6 - hits}번은 접시에 흩어졌어요. 강판이 육회 위에 올 때 갈아요" : "노른자가 거의 접시에 떨어졌어요");
        }

        public override (int, string) Timeout()
        {
            S.Grates = 6;
            Commit();
            return (hits * 12, "강판이 육회 위를 지날 때 갈아요");
        }

        public override void Skip()
        {
            S.Grates = S.Hits = 6;
            S.Misses = new List<float>();
        }

        public override string Measure() => $"노른자 {grates}/6번 · 육회 위 {hits}번";

        public override void Gauges(List<Gauge> list) =>
            list.Add(Zone("강판을 육회 위에서", Pos, 1, Lo, Hi, $"{grates}/6번 갈았어요", "육회 위"));

        public override Callout? Shout => ending < 0 && Pos >= Lo && Pos <= Hi ? new Callout("지금 갈기!", "#a8dcb0") : (Callout?)null;

        public override void Art(PixelCanvas a) => Plated(a, S, PlateC.x + 4, PlateC.y, Rx, Ry, K.Time, -1, -1, hits / 6f, 0, 0);

        public override void ArtTop(PixelCanvas a)
        {
            if (Done || ending >= 0)
                return;
            // The yolk rubbed along the underside of the rasp, a little smaller after each pass.
            float x = GraterX, y = GraterY + (act > 0 ? 2 : 0);
            YukhoeArt.CuredYolk(a, x - 2 + (act > 0 ? (1 - act / .3f) * 8 - 4 : 0), y + 7, 1 - grates / 6f);
            YukhoeArt.Grater(a, x, y);
            // Where it will land: a faint mark under the rasp.
            a.FillRect(Mathf.Round(x - 11), PlateC.y + 22, 3, 1, Rgba(0, 0, 0, .25f));
        }
    }

    // ====================================================================== 5. 차이브 약간 · 김부각
    internal sealed class FinishYukhoeGame : YukhoeGame
    {
        private static readonly Vector2 PlateC = new Vector2(140, 102), StackAt = new Vector2(280, 126), ChiveAt = new Vector2(282, 66);
        private const float Rx = 84, Ry = 42;
        private bool bugakPhase;
        private int pinches, bugak;
        private float act, wait, fly;

        public FinishYukhoeGame(KitchenContext k, YukhoeState s) : base(k, s)
        {
            S.Pinches = S.Bugak = 0;
        }

        public override void Update(float dt, bool active)
        {
            idle += dt;
            act = Mathf.Max(0, act - dt);
            wait = Mathf.Max(0, wait - dt);
            if (fly > 0)
            {
                fly = Mathf.Min(1, fly + dt * 2.6f);
                if (fly >= 1)
                {
                    fly = 0;
                    S.Bugak = bugak;
                    Commit();
                }
            }

            if (!active || Done || wait > 0 || fly > 0)
                return;
            if (!bugakPhase && Settled(pinches, .9f))
            {
                bugakPhase = true;
                wait = .4f;
            }
            else if (bugakPhase && Settled(bugak, 1.9f))
                End();
        }

        public override void Down(Vector2 p) => Submit();

        public override void Submit()
        {
            if (Done || wait > 0 || fly > 0)
                return;
            idle = 0;
            act = .4f;
            if (!bugakPhase)
            {
                pinches++;
                S.Pinches = pinches;
                K.Play(Sfx.Salt);
            }
            else
            {
                if (bugak >= 4)
                    return;
                bugak++;
                fly = .01f;
                K.Play(Sfx.Plop);
            }

            Commit();
        }

        private void End()
        {
            int c = Band(pinches, .9f, 2.1f, .5f, 3.1f, 70, 40), b = Band(bugak, 1.9f, 3.1f, .9f, 4.1f, 70, 40);
            int score = (c + b) / 2;
            string note = score >= 90 ? $"차이브를 약간 올리고 김부각 {bugak}장을 곁들였어요"
                : c < 100 ? "차이브가 너무 많아 노른자가 가려요" : bugak < 2 ? "김부각이 모자라요" : "김부각이 너무 많아요";
            Grade(score, note);
        }

        public override (int, string) Timeout()
        {
            S.Bugak = bugak;
            Commit();
            return (bugakPhase ? 50 : 10, "차이브를 약간, 김부각을 2~3장");
        }

        public override void Skip()
        {
            S.Pinches = 2;
            S.Bugak = 2;
        }

        public override string Measure() => $"차이브 {pinches}꼬집 · 김부각 {S.Bugak}장";

        public override void Gauges(List<Gauge> list)
        {
            if (!bugakPhase)
                list.Add(Zone("차이브 약간", pinches, 4, .9f, 2.1f, $"{pinches}꼬집", "약간"));
            else
                list.Add(Zone("김부각 곁들이기", bugak, 5, 1.9f, 3.1f, $"{bugak}장", "2~3장"));
        }

        public override void Art(PixelCanvas a)
        {
            Plated(a, S, PlateC.x, PlateC.y, Rx, Ry, K.Time, -1, -1, -1, pinches, S.Bugak);
            YukhoeArt.BugakStack(a, StackAt.x, StackAt.y, Mathf.Max(0, 4 - bugak));
            // The chopped chives waiting in a little dish.
            a.Ellipse(ChiveAt.x, ChiveAt.y, 15, 7, KitchenArt.Out);
            a.Ellipse(ChiveAt.x, ChiveAt.y, 14, 6, Shade(YukhoeArt.PlateC, .86f, 0, 0));
            YukhoeArt.ChivePile(a, ChiveAt.x, ChiveAt.y, Mathf.Max(2, 8 - pinches * 2));
            if (fly > 0)
            {
                Vector2 from = StackAt + new Vector2(0, -8);
                float k = Rx / 80;
                Vector2 px = PlateC + new Vector2(-4 * k, 6 * k);
                Vector2 to = bugak == 1 ? px + new Vector2(44, -6) * k : bugak == 2 ? px + new Vector2(50, 10) * k : bugak == 3 ? px + new Vector2(-46, 12) * k : px + new Vector2(-50, -6) * k;
                Vector2 p = Vector2.Lerp(from, to, fly) + new Vector2(0, -Mathf.Sin(fly * Mathf.PI) * 26);
                YukhoeArt.Bugak(a, p.x, p.y, 30, 15, 2 + bugak * 5, 0);
            }
        }

        private static Color32 Shade(Color32 c, float l, int x, int y) => YukhoeArt.Shade(c, l, x, y);

        public override void ArtTop(PixelCanvas a)
        {
            if (Done)
                return;
            if (!bugakPhase)
            {
                if (act > 0)
                {
                    a.Blit(HandDown, PlateC.x - 10, YukhoeArt.PuckTop(PlateC.y + 6, S.Press) - 44 + (1 - act / .4f) * 6);
                    if (act > .2f)
                        for (int i = 0; i < 3; i++)
                            YukhoeArt.ChiveRing(a, PlateC.x - 4 + (i - 1) * 4, YukhoeArt.PuckTop(PlateC.y + 6, S.Press) - 14 + (1 - act / .4f) * 10 + i * 2, i);
                }
                else
                    Arrow(a, ChiveAt.x, ChiveAt.y - 10);
            }
            else if (fly <= 0)
                Arrow(a, StackAt.x, StackAt.y - 22);
        }
    }
}
