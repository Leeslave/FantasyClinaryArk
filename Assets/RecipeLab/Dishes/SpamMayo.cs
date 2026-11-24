using System.Collections.Generic;
using UnityEngine;
using static FantasyClinaryArk.Px;

namespace FantasyClinaryArk
{
    /// <summary>
    /// One A17 스팸데리마요 as it is being made. The source gives 스팸 1/2캔, 밥 1공기, 계란 1개, 양파 1/4개 and the sauce
    /// (진간장 2, 설탕 1, 맛술 1, 물 2큰술), 약불에서 살짝. It does not give the bite size, how thin the onion is, how long
    /// to simmer, how runny the egg is or how much mayonnaise and 김가루, so those are decided: 1.5~2cm 깍둑, 3~5mm,
    /// 1~2분, 반숙 2~3분, 4~6줄, 한 줌.
    /// </summary>
    internal sealed class SpamState
    {
        public List<float> Long = new List<float> { 1.7f, 1.7f, 1.7f, 1.7f, 1.7f }, Wide = new List<float> { 1.7f, 1.7f, 1.6f };
        public List<float> Onion = new List<float>();
        public float Brown = .9f, OnionCook = .55f;
        public float Soy = 2, Sugar = 1, Mirin = 1, Water = 2, Simmer = 1.5f;
        public bool Low = true;
        public float Egg = 1;
        public float Rice = 1;
        public int Placed = 3;
        public float Drizzle = 1, Mayo = 5, Gim = 1;
        public System.Action Changed;

        public int Cubes => Mathf.Clamp(Long.Count * Wide.Count, 4, 20);
        public float Glaze => Mathf.Clamp01(Simmer / 1.5f);
        public float SauceLeft => Mathf.Clamp01(1 - Simmer / 4);

        public void Reset()
        {
            Long = new List<float>();
            Wide = new List<float>();
            Onion = new List<float>();
            Brown = OnionCook = 0;
            Soy = Sugar = Mirin = Water = Simmer = 0;
            Low = false;
            Egg = Rice = 0;
            Placed = 0;
            Drizzle = Mayo = Gim = 0;
            Changed?.Invoke();
        }

        /// <summary>The result card's one line: the few amounts that make this dish. It has to fit the card (the sim measures it).</summary>
        public string Summary() =>
            $"{Cubes}조각 · 약불 {Simmer:0.#}분 · 계란 {Egg * 2.5f:0.#}분 · 마요 {Mayo:0}줄";
    }

    internal static class SpamMayo
    {
        public static PotatoKitchen.CustomCourse Course(Recipe recipe)
        {
            var s = new SpamState();
            for (int i = 0; i < 10; i++)
                s.Onion.Add(.4f);
            var course = new PotatoKitchen.CustomCourse
            {
                Dish = "스팸데리마요",
                Stage = recipe.Id,
                FinishLabel = "완성된 스팸데리마요 보기",
                GoodLine = "짭짤한 스팸에 달큰한 데리야끼, 고소한 마요까지. 한 그릇 뚝딱이야!",
                BadLine = "음… 스팸이 덜 구워졌거나 소스가 졸아 버렸네. 다음엔 불을 지켜 보자.",
            };
            s.Changed = () => course.Measure = s.Summary();
            course.Reset = s.Reset;
            course.DrawResult = (art, k) =>
            {
                SpamGame.Topped(art, s, 98, 90, 70, 36, 16, 1, 1, 1, k.Time);
                k.Parts.Draw(art);
            };
            course.Steps = new[]
            {
                new PotatoKitchen.StepDef
                {
                    Name = "스팸 한입 크기 · 양파 얇게 썰기", Time = 70, Demo = PotatoKitchen.Demo.Tap,
                    Make = k => new PrepSpamGame(k, s),
                    Desc = "스팸 1/2캔을 한입 크기로, 양파 1/4개를 얇게 썰어요. 원문에 크기가 없어 스팸은 1.5~2cm 깍둑, 양파는 3~5mm로 정했어요. 칼이 알맞은 자리에 올 때 눌러요.",
                    Hint = "스팸 가로로 1.5~2cm → 돌려서 한 번 더 → 양파 3~5mm", Clue = "원문 1~2 · 스팸을 한입 크기로 썰고, 양파를 얇게 썬다"
                },
                new PotatoKitchen.StepDef
                {
                    Name = "스팸 굽고 양파 살짝 볶기", Time = 50, Stove = true, Demo = PotatoKitchen.Demo.Tap,
                    Make = k => new FrySpamGame(k, s),
                    Desc = "스팸을 팬에 노릇하게 구워요. 한 면이 노릇해지면 뒤적여요. 같은 팬에 양파를 넣고 살짝만 볶아요.",
                    Hint = "노릇하면 뒤적이기 × 3 → 양파 넣기 → 살짝 볶기", Clue = "원문 1~2 · 팬에 노릇하게 굽고, 같은 팬에서 양파를 살짝 볶는다"
                },
                new PotatoKitchen.StepDef
                {
                    Name = "소스 넣고 약불에 살짝 졸이기", Time = 50, Stove = true, Demo = PotatoKitchen.Demo.Tap,
                    Make = k => new TeriyakiGame(k, s),
                    Desc = "진간장 2큰술, 설탕 1큰술, 맛술 1큰술, 물 2큰술을 넣고 약불로 줄여 살짝 졸여요. 원문에 시간이 없어 1~2분으로 정했어요. 1초가 10초예요.",
                    Hint = "간장 2 → 설탕 1 → 맛술 1 → 물 2 → 약불 → 1~2분", Clue = "원문 3 · 진간장, 설탕, 맛술, 물을 넣고 약불에서 살짝 졸인다"
                },
                new PotatoKitchen.StepDef
                {
                    Name = "반숙 계란후라이", Time = 36, Stove = true, Demo = PotatoKitchen.Demo.Tap,
                    Make = k => new SunnyEggGame(k, s),
                    Desc = "계란 1개로 반숙 계란후라이를 해요. 흰자가 다 익고 노른자는 아직 말랑할 때 꺼내요. 원문은 스크램블도 된다고 해요. 시간은 원문에 없어 2~3분으로 정했어요. 1초가 15초예요.",
                    Hint = "계란 깨기 → 흰자가 하얘지면 → 노른자 말랑할 때 꺼내기", Clue = "원문 4 · 스크램블하거나 반숙 계란후라이로"
                },
                new PotatoKitchen.StepDef
                {
                    Name = "밥에 스팸 · 양파 · 계란 올리기", Time = 36, Demo = PotatoKitchen.Demo.Tap,
                    Make = k => new AssembleDonGame(k, s),
                    Desc = "그릇에 밥 1공기를 담고 스팸, 양파, 계란을 올려요.",
                    Hint = "밥 3주걱(1공기) → 스팸 → 양파 → 계란", Clue = "원문 5 · 그릇에 밥을 담고 스팸, 양파, 계란을 올린다"
                },
                new PotatoKitchen.StepDef
                {
                    Name = "소스 뿌리고 마요 지그재그", Time = 36, Demo = PotatoKitchen.Demo.Tap,
                    Make = k => new DressDonGame(k, s),
                    Desc = "팬에 남은 데리야끼 소스를 뿌리고 마요네즈를 지그재그로 올려요. 마요네즈 양은 원문에 없어 4~6줄로 정했어요.",
                    Hint = "소스 고루 → 마요 4~6줄", Clue = "원문 6 · 데리야끼 소스를 뿌리고 마요네즈를 지그재그로"
                },
                new PotatoKitchen.StepDef
                {
                    Name = "김가루 뿌려 마무리", Time = 24, Demo = PotatoKitchen.Demo.Tap,
                    Make = k => new GimGame(k, s),
                    Desc = "김가루를 뿌려 마무리해요. 양은 원문에 없어 한 줌으로 정했어요.",
                    Hint = "김가루 한 줌", Clue = "원문 7 · 김가루를 뿌려 마무리"
                }
            };
            course.Measure = s.Summary();
            return course;
        }
    }

    // ====================================================================== shared
    internal abstract class SpamGame : LabGame
    {
        protected readonly SpamState S;
        protected static readonly Vector2 PanC = new Vector2(140, 100);
        protected const float PanRx = 80, PanRy = 50;

        protected SpamGame(KitchenContext k, SpamState s) : base(k) => S = s;

        protected override void Commit() => S.Changed?.Invoke();

        protected Vector2[] CubeSpots(float rx, float ry)
        {
            Vector2[] spots = EggplantArt.Spots(S.Cubes, rx, ry, 15, 11);
            for (int i = 0; i < spots.Length; i++)
                spots[i] += new Vector2((Hash(i, 17) - .5f) * 4, (Hash(19, i) - .5f) * 3);
            return spots;
        }

        /// <summary>
        /// The bowl with whatever is on it so far: rice (<paramref name="rice"/> 0-1), then spam, onion and egg as
        /// <paramref name="placed"/> reaches 1, 2, 3, the sauce, the mayonnaise and the 김가루.
        /// </summary>
        public static void Topped(PixelCanvas a, SpamState s, float cx, float cy, float rx, float ry, float depth, float rice, float sauce, float extras,
            float time, int placed = 3, float mayo = -1, float gim = -1, float drizzle = -1)
        {
            SpamMayoArt.Bowl(a, cx, cy, rx, ry, depth);
            SpamMayoArt.Rice(a, cx, cy, rx, ry, rice * Mathf.Max(.3f, s.Rice));
            if (rice <= 0)
                return;
            float k = rx / 70;
            // Onion on the back right, the spam heaped on the left, the egg in front.
            if (placed >= 2)
                for (int i = 0; i < Mathf.Max(8, s.Onion.Count); i++)
                    SpamMayoArt.Slice(a, cx + (28 + (Hash(i, 61) - .5f) * 26) * k, cy + (-6 + (Hash(63, i) - .5f) * 14) * k, 14 * k, i, s.OnionCook + .2f, s.Glaze);
            if (placed >= 1)
                SpamMayoArt.CubeHeap(a, cx - 22 * k, cy - 1 * k, 22 * k, 11 * k, Mathf.Min(s.Cubes, 16), 9 * k, s.Brown, s.Glaze, 5);
            if (placed >= 3)
                SpamMayoArt.FriedEgg(a, cx + 14 * k, cy + 13 * k, 24 * k, 14 * k, Mathf.Max(.8f, s.Egg), 3);

            float d = drizzle < 0 ? s.Drizzle : drizzle;
            if (d > 0)
                SpamMayoArt.Drizzle(a, cx - 4 * k, cy - 2 * k, rx * .6f, ry * .5f, d, 3);
            float m = mayo < 0 ? s.Mayo : mayo;
            if (m > 0)
                SpamMayoArt.Mayo(a, cx, cy + 2, rx - 8, ry - 6, m, 1);
            float g = gim < 0 ? s.Gim : gim;
            if (g > 0)
                SpamMayoArt.Gim(a, cx, cy, rx * .45f, ry * .45f, g);
        }
    }

    // ====================================================================== 1. 스팸 깍둑 · 양파 얇게
    internal sealed class PrepSpamGame : SpamGame
    {
        private enum Phase { Long, Turn, Wide, Onion }
        private const float SpamL = 9, SpamW = 5, Ppcm = 11, OnionL = 4.5f, OnionPpcm = 20;
        private static readonly Vector2 SlabC = new Vector2(150, 90), CanAt = new Vector2(262, 118);
        private static PixelSprite board;
        private Phase phase;
        private readonly List<float> cutsA = new List<float>(), cutsB = new List<float>(), cutsO = new List<float>();
        private float knife, act, wait, turn;

        public PrepSpamGame(KitchenContext k, SpamState s) : base(k, s)
        {
            S.Long = new List<float>();
            S.Wide = new List<float>();
            S.Onion = new List<float>();
        }

        private List<float> Cuts => phase == Phase.Long ? cutsA : phase == Phase.Wide ? cutsB : cutsO;
        private float Length => phase == Phase.Long ? SpamL : phase == Phase.Wide ? SpamW : OnionL;
        private float Speed => phase == Phase.Onion ? .35f : 1.4f;
        private float Last => Cuts.Count == 0 ? 0 : Cuts[Cuts.Count - 1];
        private float Piece => knife - Last;

        public override void Update(float dt, bool active)
        {
            idle += dt;
            act = Mathf.Max(0, act - dt);
            wait = Mathf.Max(0, wait - dt);
            if (phase == Phase.Turn)
            {
                turn = Mathf.Min(1, turn + dt * 2);
                if (turn >= 1)
                {
                    phase = Phase.Wide;
                    knife = 0;
                }

                return;
            }

            if (!active || Done || wait > 0)
                return;
            float max = phase == Phase.Onion ? 1 : 3;
            knife = Mathf.Min(Mathf.Min(Length, Last + max), knife + dt * Speed);
        }

        public override void Down(Vector2 p) => Submit();

        public override void Submit()
        {
            if (Done || wait > 0 || phase == Phase.Turn)
                return;
            float min = phase == Phase.Onion ? .12f : .6f;
            if (Piece < min)
                return;
            idle = 0;
            act = .25f;
            float piece = Piece;
            Cuts.Add(knife);
            K.Play(Sfx.Stamp);
            K.Shake = .06f;
            float left = Length - knife;
            switch (phase)
            {
                case Phase.Long:
                    S.Long.Add(piece);
                    if (left < 2.1f)
                    {
                        S.Long.Add(left);
                        phase = Phase.Turn;
                        turn = 0;
                    }

                    break;
                case Phase.Wide:
                    S.Wide.Add(piece);
                    if (left < 2.1f)
                    {
                        S.Wide.Add(left);
                        phase = Phase.Onion;
                        knife = 0;
                        wait = .5f;
                    }

                    break;
                default:
                    S.Onion.Add(piece);
                    if (left < .35f)
                        End();
                    break;
            }

            Commit();
        }

        private void End()
        {
            // The end pieces (자투리) are not scored; every cut piece is.
            int Score(List<float> list, float lo, float hi, float wlo, float whi)
            {
                if (list.Count < 2)
                    return 0;
                int sum = 0;
                for (int i = 0; i < list.Count - 1; i++)
                    sum += Band(list[i], lo, hi, wlo, whi, 70, 35);
                return sum / (list.Count - 1);
            }

            int a = Score(S.Long, 1.5f, 2, 1, 2.8f), b = Score(S.Wide, 1.5f, 2, 1, 2.8f);
            int o = 0;
            foreach (float p in S.Onion)
                o += Band(p, .3f, .5f, .18f, .8f, 70, 35);
            o = S.Onion.Count == 0 ? 0 : o / S.Onion.Count;
            int score = (a * 2 + b + o * 3) / 6;
            string note = score >= 90 ? $"스팸은 {S.Cubes}조각 깍둑, 양파는 얇게 {S.Onion.Count}가닥으로 썰었어요"
                : a < 100 || b < 100 ? "스팸 크기가 들쭉날쭉해요. 1.5~2cm로 썰어요" : "양파가 두꺼운 곳이 있어요. 3~5mm로 얇게";
            Grade(score, note);
        }

        public override (int, string) Timeout()
        {
            if (S.Long.Count == 0)
                S.Long.AddRange(new[] { 3f, 3f, 3f });
            if (S.Wide.Count == 0)
                S.Wide.AddRange(new[] { 2.5f, 2.5f });
            if (S.Onion.Count == 0)
                S.Onion.AddRange(new[] { 1f, 1f, 1f, 1.5f });
            Commit();
            return ((int)phase * 15, "칼이 알맞은 자리에 올 때 잘라요");
        }

        public override void Skip()
        {
            S.Long = new List<float> { 1.7f, 1.7f, 1.7f, 1.7f, 1.7f, .5f };
            S.Wide = new List<float> { 1.7f, 1.7f, 1.6f };
            S.Onion = new List<float>();
            for (int i = 0; i < 10; i++)
                S.Onion.Add(.4f);
        }

        public override string Measure() => phase == Phase.Onion ? $"양파 {S.Onion.Count}가닥" : $"스팸 {Mathf.Max(1, S.Long.Count) * Mathf.Max(1, S.Wide.Count)}조각";

        public override void Gauges(List<Gauge> list)
        {
            switch (phase)
            {
                case Phase.Long:
                    list.Add(Zone($"스팸 가로 {cutsA.Count + 1}번째", Piece, 3, 1.5f, 2, $"{Piece:0.0}cm", "1.5~2cm"));
                    break;
                case Phase.Turn:
                    list.Add(Plain("스팸 돌리기", turn, "돌리는 중"));
                    break;
                case Phase.Wide:
                    list.Add(Zone($"스팸 세로 {cutsB.Count + 1}번째", Piece, 3, 1.5f, 2, $"{Piece:0.0}cm", "1.5~2cm"));
                    break;
                default:
                    list.Add(Zone($"양파 {cutsO.Count + 1}번째", Piece * 10, 10, 3, 5, $"{Piece * 10:0}mm", "3~5mm"));
                    break;
            }
        }

        public override Callout? Shout =>
            (phase == Phase.Long || phase == Phase.Wide) && Piece >= 1.5f && Piece <= 2 || phase == Phase.Onion && Piece >= .3f && Piece <= .5f
                ? new Callout("지금 자르기!", "#a8dcb0") : (Callout?)null;

        public override void Art(PixelCanvas a)
        {
            board ??= KitchenArt.CuttingBoard(236, 104);
            a.Blit(board, 34, 44);
            a.Blit(SpamMayoArt.Can, CanAt.x - 20, CanAt.y - 15);
            if (phase == Phase.Onion)
            {
                // The cubes pushed to the back corner, the onion in front of the knife.
                Vector2[] spots = EggplantArt.Spots(S.Cubes, 28, 10, 13, 10);
                for (int i = 0; i < spots.Length; i++)
                    SpamMayoArt.Cube(a, 86 + spots[i].x, 70 + spots[i].y, 11, 0, 0, 0, i);
                const float x0 = 120;
                // What is left of the quarter, and the slices already cut falling to the left as loose crescents.
                SpamMayoArt.Quarter(a, x0, x0 + OnionL * OnionPpcm, 116, 26, Last * OnionPpcm);
                for (int i = 0; i < S.Onion.Count; i++)
                    SpamMayoArt.Slice(a, x0 - 8 - (i % 4) * 7 + Last * OnionPpcm * .5f, 104 + (i / 4) * 6 - (i % 2) * 2, 12, i, 0);
                return;
            }

            if (phase == Phase.Long)
            {
                float[] gx = cutsA.ConvertAll(c => c * Ppcm).ToArray();
                SpamMayoArt.Slab(a, SlabC.x, SlabC.y, SpamL * Ppcm, SpamW * Ppcm * .6f, 11, gx, null, 1);
                return;
            }

            // Turned a quarter: the first cuts now run across, the second set goes down through them.
            float[] gy = cutsA.ConvertAll(c => c * Ppcm * .6f).ToArray();
            float[] gx2 = cutsB.ConvertAll(c => c * Ppcm).ToArray();
            float tw = Mathf.Lerp(SpamL, SpamW, turn) * Ppcm, td = Mathf.Lerp(SpamW, SpamL, turn) * Ppcm * .6f;
            SpamMayoArt.Slab(a, SlabC.x, SlabC.y, tw, td, 11, phase == Phase.Wide ? gx2 : null, turn >= 1 ? gy : null, 1);
        }

        public override void ArtTop(PixelCanvas a)
        {
            if (Done || phase == Phase.Turn)
                return;
            if (phase == Phase.Onion)
                Knife(a, 120 + knife * OnionPpcm, act > 0 ? 118 : 86);
            else
            {
                float w = (phase == Phase.Long ? SpamL : SpamW) * Ppcm;
                float d = (phase == Phase.Long ? SpamW : SpamL) * Ppcm * .6f;
                Knife(a, SlabC.x - w / 2 + knife * Ppcm, act > 0 ? SlabC.y + d / 2 + 6 : SlabC.y - d / 2 - 6);
            }
        }
    }

    // ====================================================================== 2. 굽기 · 양파 볶기
    internal sealed class FrySpamGame : SpamGame
    {
        private enum Phase { Fry, AddOnion, Onion }
        private Phase phase;
        private readonly List<float> faces = new List<float>();
        private float face, cook, act, sound, slide;
        private int scoreFaces;

        public FrySpamGame(KitchenContext k, SpamState s) : base(k, s)
        {
            S.Brown = S.OnionCook = 0;
        }

        private float Done3 => faces.Count == 0 ? 0 : SumFaces / 3;
        private float SumFaces
        {
            get
            {
                float t = 0;
                foreach (float f in faces)
                    t += Mathf.Min(1.3f, f);
                return t;
            }
        }

        public override void Update(float dt, bool active)
        {
            idle += dt;
            act = Mathf.Max(0, act - dt);
            sound -= dt;
            if (Done)
                return;
            if (phase == Phase.Fry)
            {
                face = Mathf.Min(1.6f, face + dt * .14f);
                if (face >= 1.55f)
                    Submit();
            }
            else if (phase == Phase.AddOnion)
            {
                if (slide > 0)
                {
                    slide = Mathf.Min(1, slide + dt * 2.5f);
                    if (slide >= 1)
                        phase = Phase.Onion;
                }
            }
            else
            {
                cook = Mathf.Min(1.4f, cook + dt * .09f);
                if (cook >= 1.35f)
                    Submit();
            }

            if (sound <= 0)
            {
                K.Play(Sfx.Sizzle);
                sound = 1;
            }

            if (R < dt * 6)
                K.Parts.Emit(PanC.x + (R - .5f) * 90, PanC.y - 4, (R - .5f) * 40, -30 - R * 20, Hex("#fff3c8"), .3f, 220);
            S.Brown = Mathf.Clamp(Done3 + face * .12f, 0, 1.3f);
            S.OnionCook = cook;
            Commit();
        }

        public override void Down(Vector2 p) => Submit();

        public override void Submit()
        {
            if (Done)
                return;
            idle = 0;
            act = .4f;
            switch (phase)
            {
                case Phase.Fry:
                    faces.Add(face);
                    scoreFaces += Band(face, .75f, 1, .55f, 1.25f, 65, 30);
                    face = 0;
                    K.Play(Sfx.Flip);
                    K.Shake = .05f;
                    if (faces.Count >= 3)
                        phase = Phase.AddOnion;
                    break;
                case Phase.AddOnion:
                    if (slide > 0)
                        return;
                    slide = .01f;
                    K.Play(Sfx.Sizzle);
                    break;
                default:
                    End();
                    break;
            }

            Commit();
        }

        private void End()
        {
            int f = scoreFaces / 3, o = Band(cook, .4f, .7f, .2f, 1.1f, 70, 35);
            int score = (f * 3 + o * 2) / 5;
            string note = score >= 90 ? "스팸은 노릇하게, 양파는 아삭하게 살짝 볶았어요"
                : f < 100 ? Done3 < .75f ? "스팸이 덜 구워졌어요. 노릇해질 때 뒤적여요" : "스팸이 탔어요"
                : cook < .4f ? "양파가 너무 생생해요" : "양파를 너무 오래 볶아 흐물해요";
            Grade(score, note);
        }

        public override (int, string) Timeout()
        {
            S.Brown = Mathf.Max(S.Brown, .4f);
            Commit();
            return ((int)phase * 20, "노릇하면 뒤적이고 양파는 살짝만 볶아요");
        }

        public override void Skip()
        {
            S.Brown = .9f;
            S.OnionCook = .55f;
        }

        public override string Measure() => phase == Phase.Fry ? $"스팸 {faces.Count}/3면" : $"양파 {(cook < .4f ? "생생" : cook <= .7f ? "살짝" : "흐물")}";

        public override void Gauges(List<Gauge> list)
        {
            switch (phase)
            {
                case Phase.Fry:
                    list.Add(Zone($"스팸 노릇하게 · {faces.Count + 1}/3면", face, 1.6f, .75f, 1, face > 1 ? "타요" : face >= .75f ? "노릇!" : "굽는 중", "노릇"));
                    break;
                case Phase.AddOnion:
                    list.Add(Plain("양파 넣기", slide, "같은 팬에"));
                    break;
                default:
                    list.Add(Zone("양파 살짝 볶기", cook, 1.4f, .4f, .7f, cook > .7f ? "흐물해요" : cook >= .4f ? "살짝!" : "생생해요", "살짝"));
                    break;
            }
        }

        public override Callout? Shout =>
            phase == Phase.Fry && face >= .75f && face <= 1 ? new Callout("뒤적이기!", "#a8dcb0")
            : phase == Phase.Onion && cook >= .4f && cook <= .7f ? new Callout("불 끄기!", "#a8dcb0")
            : phase == Phase.Fry && face > 1.15f ? new Callout("타요!", "#ff9a7a") : (Callout?)null;

        public override void Art(PixelCanvas a)
        {
            PuddingArt.Burner(a, PanC.x, PanC.y + 4, PanRx - 10, PanRy - 8, true, K.Time);
            EggplantArt.Pan(a, PanC.x, PanC.y, PanRx, PanRy);
            bool onion = phase != Phase.Fry;
            Vector2[] spots = CubeSpots(onion ? 30 : 44, onion ? 20 : 22);
            float shift = onion ? -26 : 0;
            float jump = act > 0 && phase == Phase.Fry ? Mathf.Sin(act / .4f * Mathf.PI) * 6 : 0;
            for (int i = 0; i < spots.Length; i++)
            {
                Vector2 p = PanC + spots[i] + new Vector2(shift, -jump * (i % 2 == 0 ? 1 : .6f));
                SpamMayoArt.Cube(a, p.x, p.y, 12, Done3 + face * .15f, Done3 * .9f + face * .4f, 0, i);
                if (phase == Phase.Fry)
                    EggplantArt.Fizz(a, p.x, p.y + 3, 6, 4, .5f, K.Time, i);
            }

            if (onion)
            {
                float t = phase == Phase.AddOnion ? slide : 1;
                for (int i = 0; i < S.Onion.Count + 4; i++)
                {
                    Vector2 home = PanC + new Vector2(34 + (Hash(i, 41) - .5f) * 44, (Hash(43, i) - .5f) * 40);
                    Vector2 from = new Vector2(300, 60);
                    Vector2 p = Vector2.Lerp(from, home, t) + new Vector2(0, -Mathf.Sin(t * Mathf.PI) * 20);
                    if (phase == Phase.Onion)
                        p += new Vector2(Mathf.Sin(K.Time * 3 + i) * (act > 0 ? 3 : .5f), 0);
                    SpamMayoArt.Slice(a, p.x, p.y, 13, i, cook);
                }
            }
        }

        public override void ArtTop(PixelCanvas a)
        {
            if (Done)
                return;
            if (phase == Phase.Fry || phase == Phase.Onion)
                a.Blit(KitchenArt.Turner, PanC.x + 50 + (act > 0 ? -10 : 0), PanC.y - 44);
            else if (slide <= 0)
                Arrow(a, PanC.x + 34, PanC.y - 30);
        }
    }

    // ====================================================================== 3. 데리야끼 소스
    internal sealed class TeriyakiGame : SpamGame
    {
        private enum Phase { Soy, Sugar, Mirin, Water, Knob, Simmer }
        private static readonly Vector2 SoyAt = new Vector2(266, 172), SugarAt = new Vector2(36, 72), MirinAt = new Vector2(294, 172), CupAt = new Vector2(30, 150),
            KnobAt = new Vector2(30, 104);
        private Phase phase;
        private int soy, sugar, mirin, water, turns;
        private float act, wait, minutes, sound;

        public TeriyakiGame(KitchenContext k, SpamState s) : base(k, s)
        {
            S.Soy = S.Sugar = S.Mirin = S.Water = S.Simmer = 0;
            S.Low = false;
        }

        private int Count => phase switch { Phase.Soy => soy, Phase.Sugar => sugar, Phase.Mirin => mirin, Phase.Water => water, Phase.Knob => turns, _ => 0 };
        private int Target => phase == Phase.Soy || phase == Phase.Water || phase == Phase.Knob ? 2 : 1;
        private int Level => 3 - turns;

        public override void Update(float dt, bool active)
        {
            idle += dt;
            act = Mathf.Max(0, act - dt);
            wait = Mathf.Max(0, wait - dt);
            sound -= dt;
            if (phase == Phase.Simmer && !Done)
            {
                minutes = Mathf.Min(4, minutes + dt * Mathf.Lerp(1 / 6f, 1 / 3f, Mathf.Clamp01((Level - 1) / 2f)));
                S.Simmer = minutes;
                if (sound <= 0)
                {
                    K.Play(Sfx.Drip);
                    sound = 1.2f;
                }

                if (minutes >= 4)
                    End();
                Commit();
            }

            if (!active || Done || wait > 0 || phase == Phase.Simmer)
                return;
            if (Settled(Count, Target - .1f))
            {
                phase++;
                wait = .3f;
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
                case Phase.Soy:
                    soy++;
                    K.Play(Sfx.Drip);
                    break;
                case Phase.Sugar:
                    sugar++;
                    K.Play(Sfx.Salt);
                    break;
                case Phase.Mirin:
                    mirin++;
                    K.Play(Sfx.Drip);
                    break;
                case Phase.Water:
                    water++;
                    K.Play(Sfx.Pour);
                    break;
                case Phase.Knob:
                    if (turns >= 3)
                        return;
                    turns++;
                    K.Play(Sfx.Tick);
                    break;
                default:
                    K.Play(Sfx.Tick);
                    End();
                    break;
            }

            S.Soy = soy;
            S.Sugar = sugar;
            S.Mirin = mirin;
            S.Water = water;
            S.Low = Level <= 1;
            Commit();
        }

        private void End()
        {
            int Amt(int v, int t) => Band(v, t - .1f, t + .1f, t * .5f, t * 2 + .1f, 70, 40);
            int amounts = (Amt(soy, 2) + Amt(sugar, 1) + Amt(mirin, 1) + Amt(water, 2)) / 4;
            int low = Level == 1 ? 100 : Level == 0 ? 40 : 55;
            int t = Band(minutes, 1, 2, .5f, 3, 70, 30);
            int score = (amounts * 3 + low + t * 2) / 6;
            string note = score >= 90 ? $"약불에서 {minutes:0.#}분, 스팸에 데리야끼가 윤기 나게 입혀졌어요"
                : amounts < 100 ? soy != 2 ? "간장이 2큰술이 아니에요" : sugar != 1 ? "설탕이 1큰술이 아니에요" : mirin != 1 ? "맛술이 1큰술이 아니에요" : "물이 2큰술이 아니에요"
                : low < 100 ? Level == 0 ? "불을 꺼 버렸어요. 약불이에요" : "불이 세요. 약불로 줄여요"
                : minutes < 1 ? "덜 졸여 소스가 묽어요" : "너무 졸여 짜고 끈적해요";
            Grade(score, note);
        }

        public override (int, string) Timeout()
        {
            Commit();
            return ((int)phase * 12, "소스를 넣고 약불에서 살짝 졸여요");
        }

        public override void Skip()
        {
            S.Soy = 2;
            S.Sugar = S.Mirin = 1;
            S.Water = 2;
            S.Low = true;
            S.Simmer = 1.5f;
        }

        public override string Measure() => $"간장 {soy} · 설탕 {sugar} · 맛술 {mirin} · 물 {water}큰술 · {minutes:0.#}분";

        public override void Gauges(List<Gauge> list)
        {
            switch (phase)
            {
                case Phase.Soy:
                    list.Add(Zone("진간장", soy, 4, 1.9f, 2.1f, $"{soy}큰술", "2큰술"));
                    break;
                case Phase.Sugar:
                    list.Add(Zone("설탕", sugar, 3, .9f, 1.1f, $"{sugar}큰술", "1큰술"));
                    break;
                case Phase.Mirin:
                    list.Add(Zone("맛술", mirin, 3, .9f, 1.1f, $"{mirin}큰술", "1큰술"));
                    break;
                case Phase.Water:
                    list.Add(Zone("물", water, 4, 1.9f, 2.1f, $"{water}큰술", "2큰술"));
                    break;
                case Phase.Knob:
                    list.Add(Zone("약불로 줄이기", turns, 3, 1.9f, 2.1f, Level == 3 ? "중강불" : Level == 2 ? "중불" : Level == 1 ? "약불" : "꺼짐", "약불"));
                    break;
                default:
                    list.Add(Zone("살짝 졸이기", minutes, 4, 1, 2, $"{minutes:0.#}분", "1~2분"));
                    break;
            }
        }

        public override Callout? Shout => phase == Phase.Simmer && minutes >= 1 && minutes <= 2 ? new Callout("윤기 나요!", "#a8dcb0") : (Callout?)null;

        public override void Art(PixelCanvas a)
        {
            PuddingArt.Burner(a, PanC.x, PanC.y + 4, (PanRx - 10) * (.4f + Level * .2f), (PanRy - 8) * (.4f + Level * .2f), Level > 0, K.Time);
            EggplantArt.Pan(a, PanC.x, PanC.y, PanRx, PanRy);
            float liquid = soy + sugar * .5f + mirin + water;
            float left = liquid / 6 * (1 - Mathf.Clamp01(minutes / 4) * .85f);
            if (left > 0)
            {
                // The sauce spreads under the spam and onion, darkening and turning glossy as it reduces.
                float rx = 30 + 36 * Mathf.Sqrt(Mathf.Clamp01(left)), ry = 18 + 20 * Mathf.Sqrt(Mathf.Clamp01(left));
                for (int y = Mathf.FloorToInt(PanC.y - ry); y <= PanC.y + ry; y++)
                for (int x = Mathf.FloorToInt(PanC.x - rx); x <= PanC.x + rx; x++)
                {
                    float e = Sq((x + .5f - PanC.x) / rx) + Sq((y + .5f - PanC.y) / ry);
                    if (e > 1 - (Vn(x / 5f, y / 4f) - .5f) * .3f)
                        continue;
                    Color32 c = Mix(Hex("#8a4a1c"), SpamMayoArt.Teri, Mathf.Clamp01(minutes / 2.5f));
                    a.Blend(x, y, c, .7f);
                    if (Mathf.Abs(Vn(x / 6f + K.Time * .3f, y / 2f) - .5f) < .03f)
                        a.Blend(x, y, Hex("#e0b080"), .6f);
                }

                // Small bubbles while it simmers.
                if (phase == Phase.Simmer)
                    for (int i = 0; i < 10; i++)
                    {
                        float ph = (K.Time * 1.3f + i * .37f) % 1;
                        float bx = PanC.x + (Hash(i, Mathf.FloorToInt(K.Time * 1.3f + i * .37f)) - .5f) * rx * 1.4f, by = PanC.y + (Hash(i + 9, 3) - .5f) * ry * 1.2f;
                        a.Ellipse(bx, by, .8f + ph * 1.4f, .6f + ph, Hex("#b07a4a"));
                    }
            }

            Vector2[] spots = CubeSpots(30, 20);
            float glaze = Mathf.Clamp01(minutes / 1.5f);
            for (int i = 0; i < spots.Length; i++)
            {
                Vector2 p = PanC + spots[i] + new Vector2(-26, 0);
                SpamMayoArt.Cube(a, p.x, p.y, 12, S.Brown, S.Brown * .9f, glaze, i);
            }

            for (int i = 0; i < S.Onion.Count + 4; i++)
                SpamMayoArt.Slice(a, PanC.x + 34 + (Hash(i, 41) - .5f) * 44, PanC.y + (Hash(43, i) - .5f) * 40, 13, i, S.OnionCook + minutes * .1f, glaze);

            KimchiJeonArt.Knob(a, KnobAt.x, KnobAt.y, Level);
            a.Blit(EggFriedRiceArt.SoyBottle, SoyAt.x - 11, SoyAt.y - 54);
            a.Blit(PuddingArt.SugarBowl, SugarAt.x - 15, SugarAt.y - 9);
            a.Blit(DongpoArt.Mirin, Mathf.Round(MirinAt.x - DongpoArt.Mirin.W / 2f), MirinAt.y - DongpoArt.Mirin.H);
            a.Blit(EggplantArt.Cup(1 - water * .3f, false), CupAt.x - 11, CupAt.y - 13);
        }

        public override void ArtTop(PixelCanvas a)
        {
            if (Done || phase == Phase.Simmer)
                return;
            float t = 1 - act / .4f;
            if (act > 0 && phase != Phase.Knob)
            {
                Color32 c = phase switch { Phase.Soy => Hex("#3a1c0c"), Phase.Sugar => Hex("#fbf6ec"), Phase.Mirin => Hex("#d8b45a"), _ => Hex("#cfe6ee") };
                DongpoArt.Spoon(a, PanC.x, PanC.y - 24, c, t, phase == Phase.Sugar);
                return;
            }

            Vector2 at = phase switch
            {
                Phase.Soy => SoyAt - new Vector2(0, 54), Phase.Sugar => SugarAt - new Vector2(0, 10), Phase.Mirin => MirinAt - new Vector2(0, DongpoArt.Mirin.H),
                Phase.Water => CupAt - new Vector2(0, 14), _ => KnobAt - new Vector2(0, 10)
            };
            Arrow(a, at.x, at.y - 6);
        }
    }

    // ====================================================================== 4. 반숙 계란후라이
    internal sealed class SunnyEggGame : SpamGame
    {
        private enum Phase { Crack, Fry, Lift }
        private static readonly Vector2 Pan2 = new Vector2(130, 100), EggAt = new Vector2(288, 120), PlateAt = new Vector2(282, 150);
        private Phase phase;
        private float minutes, act, lift, sound;

        public SunnyEggGame(KitchenContext k, SpamState s) : base(k, s)
        {
            S.Egg = 0;
        }

        private float Cook => minutes / 2.5f;

        public override void Update(float dt, bool active)
        {
            idle += dt;
            act = Mathf.Max(0, act - dt);
            sound -= dt;
            if (Done)
                return;
            if (phase == Phase.Fry)
            {
                minutes = Mathf.Min(5, minutes + dt * .25f);
                if (sound <= 0)
                {
                    K.Play(Sfx.Sizzle);
                    sound = 1.1f;
                }

                if (minutes >= 4.8f)
                    Submit();
            }
            else if (phase == Phase.Lift)
            {
                lift = Mathf.Min(1, lift + dt * 1.6f);
                if (lift >= 1)
                    End();
            }

            S.Egg = Cook;
            Commit();
        }

        public override void Down(Vector2 p) => Submit();

        public override void Submit()
        {
            if (Done)
                return;
            idle = 0;
            act = .4f;
            if (phase == Phase.Crack)
            {
                phase = Phase.Fry;
                K.Play(Sfx.Drip);
            }
            else if (phase == Phase.Fry)
            {
                phase = Phase.Lift;
                lift = 0;
                K.Play(Sfx.Flip);
            }

            Commit();
        }

        private void End()
        {
            int score = Band(minutes, 2, 3, 1.2f, 4, 65, 30);
            string note = score >= 90 ? "흰자는 다 익고 노른자는 말랑한 반숙이에요"
                : minutes < 2 ? "흰자가 덜 익어 투명한 곳이 있어요" : "노른자까지 익어 버렸어요";
            Grade(score, note);
        }

        public override (int, string) Timeout()
        {
            S.Egg = Mathf.Max(S.Egg, .6f);
            Commit();
            return (phase == Phase.Lift ? 50 : 0, "흰자가 익고 노른자가 말랑할 때 꺼내요");
        }

        public override void Skip() => S.Egg = 1;

        public override string Measure() => $"계란 {minutes:0.#}분";

        public override void Gauges(List<Gauge> list)
        {
            switch (phase)
            {
                case Phase.Crack:
                    list.Add(Plain("계란 1개 깨기", 0, "깨기"));
                    break;
                case Phase.Fry:
                    list.Add(Zone("반숙", minutes, 5, 2, 3, $"{minutes:0.#}분", "2~3분"));
                    break;
                default:
                    list.Add(Plain("꺼내기", lift, "꺼내는 중"));
                    break;
            }
        }

        public override Callout? Shout => phase == Phase.Fry && minutes >= 2 && minutes <= 3 ? new Callout("꺼내기!", "#a8dcb0") : (Callout?)null;

        public override void Art(PixelCanvas a)
        {
            PuddingArt.Burner(a, Pan2.x, Pan2.y + 4, 52, 30, phase != Phase.Lift, K.Time);
            EggplantArt.Pan(a, Pan2.x, Pan2.y, 62, 40);
            EggplantArt.Plate(a, PlateAt.x, PlateAt.y, 30, 18);
            if (phase == Phase.Crack)
            {
                a.Blit(FriedRiceArt.Egg, EggAt.x - FriedRiceArt.Egg.W / 2, EggAt.y - FriedRiceArt.Egg.H / 2);
                return;
            }

            float spread = phase == Phase.Fry ? Mathf.Clamp01(minutes * 3) : 1;
            Vector2 p = phase == Phase.Lift ? Vector2.Lerp(Pan2, PlateAt + new Vector2(0, -3), lift) + new Vector2(0, -Mathf.Sin(lift * Mathf.PI) * 24) : Pan2;
            float s = phase == Phase.Lift ? Mathf.Lerp(1, .7f, lift) : 1;
            SpamMayoArt.FriedEgg(a, p.x, p.y, Mathf.Lerp(14, 26, spread) * s, Mathf.Lerp(9, 16, spread) * s, Cook, 3);
            if (phase == Phase.Fry)
                EggplantArt.Fizz(a, p.x, p.y, 26, 16, 1.2f, K.Time, 5);
        }

        public override void ArtTop(PixelCanvas a)
        {
            if (Done)
                return;
            if (phase == Phase.Crack)
            {
                if (act <= 0)
                    Arrow(a, EggAt.x, EggAt.y - 16);
            }
            else if (phase == Phase.Fry)
            {
                if (act > 0)
                    a.Blit(FriedRiceArt.CrackedShell, Pan2.x - 8, Pan2.y - 40 + (1 - act / .4f) * 6);
                a.Blit(KitchenArt.Turner, Pan2.x + 36, Pan2.y - 40);
            }
        }
    }

    // ====================================================================== 5. 밥 담고 올리기
    internal sealed class AssembleDonGame : SpamGame
    {
        private enum Phase { Rice, Spam, Onion, Egg, End }
        private static readonly Vector2 BowlC = new Vector2(150, 92), PotAt = new Vector2(42, 110), Side = new Vector2(276, 104);
        private const float Rx = 72, Ry = 38, Depth = 20;
        private Phase phase;
        private int scoops;
        private float act, wait, place;

        public AssembleDonGame(KitchenContext k, SpamState s) : base(k, s)
        {
            S.Rice = 0;
            S.Placed = 0;
        }

        private float Rice => scoops / 3f;

        public override void Update(float dt, bool active)
        {
            idle += dt;
            act = Mathf.Max(0, act - dt);
            wait = Mathf.Max(0, wait - dt);
            if (place > 0)
            {
                place = Mathf.Min(1, place + dt * 2.5f);
                if (place >= 1)
                {
                    place = 0;
                    S.Placed++;
                    phase++;
                    if (phase == Phase.End)
                        End();
                    Commit();
                }

                return;
            }

            if (!active || Done || wait > 0)
                return;
            if (phase == Phase.Rice && Settled(Rice, .95f))
            {
                phase = Phase.Spam;
                wait = .3f;
            }
        }

        public override void Down(Vector2 p) => Submit();

        public override void Submit()
        {
            if (Done || wait > 0 || place > 0 || phase == Phase.End)
                return;
            idle = 0;
            act = .4f;
            if (phase == Phase.Rice)
            {
                scoops++;
                S.Rice = Rice;
                K.Play(Sfx.Plop);
            }
            else
            {
                place = .01f;
                K.Play(Sfx.Plop);
            }

            Commit();
        }

        private void End()
        {
            int score = Band(Rice, .95f, 1.05f, .6f, 1.7f, 65, 35);
            Grade(score, score >= 90 ? "밥 1공기 위에 스팸, 양파, 계란을 올렸어요" : Rice < 1 ? "밥이 1공기보다 적어요" : "밥이 1공기보다 많아요");
        }

        public override (int, string) Timeout()
        {
            S.Rice = Mathf.Max(S.Rice, .5f);
            S.Placed = 3;
            Commit();
            return ((int)phase * 20, "밥을 담고 재료를 올려요");
        }

        public override void Skip()
        {
            S.Rice = 1;
            S.Placed = 3;
        }

        public override string Measure() => $"밥 {Rice:0.##}공기 · 올린 재료 {S.Placed}/3";

        public override void Gauges(List<Gauge> list)
        {
            if (phase == Phase.Rice)
                list.Add(Zone("밥", Rice, 2, .95f, 1.05f, $"{scoops}주걱", "1공기"));
            else
            {
                string[] names = { "", "스팸 올리기", "양파 올리기", "계란 올리기", "완성" };
                list.Add(Plain(names[Mathf.Min(4, (int)phase)], (S.Placed + place) / 3f, $"{S.Placed}/3"));
            }
        }

        public override void Art(PixelCanvas a)
        {
            // The rice pot on the left, the cooked toppings on a plate to the right.
            PuddingArt.Saucepan(a, PotAt.x, PotAt.y, 30, 13, 18, FriedRiceArt.Rice[3], Mathf.Max(.25f, 1 - Rice * .6f), 0, K.Time);
            EggplantArt.Plate(a, Side.x, Side.y + 16, 34, 26);
            if (phase <= Phase.Spam)
                for (int i = 0; i < 9; i++)
                    SpamMayoArt.Cube(a, Side.x - 14 + (i % 3) * 10, Side.y - 4 + (i / 3) * 7, 9, S.Brown, S.Brown * .9f, S.Glaze, i);
            if (phase <= Phase.Onion)
                for (int i = 0; i < 6; i++)
                    SpamMayoArt.Slice(a, Side.x + 16 + (i % 2) * 4, Side.y + 2 + (i / 2) * 6, 10, i, S.OnionCook + .2f, S.Glaze);
            if (phase <= Phase.Egg)
                SpamMayoArt.FriedEgg(a, Side.x, Side.y + 28, 16, 10, Mathf.Max(.8f, S.Egg), 3);

            int shown = S.Placed;
            Topped(a, S, BowlC.x, BowlC.y, Rx, Ry, Depth, Mathf.Clamp01(Rice) > 0 ? 1 : 0, 0, 0, K.Time, shown, 0, 0, 0);
            if (place > 0)
            {
                // The topping in flight from the plate to the bowl.
                Vector2 from = phase == Phase.Spam ? Side + new Vector2(-4, 2) : phase == Phase.Onion ? Side + new Vector2(18, 6) : Side + new Vector2(0, 28);
                Vector2 to = phase == Phase.Spam ? BowlC + new Vector2(-24, -10) : phase == Phase.Onion ? BowlC + new Vector2(26, -10) : BowlC + new Vector2(6, 12);
                Vector2 p = Vector2.Lerp(from, to, place) + new Vector2(0, -Mathf.Sin(place * Mathf.PI) * 24);
                if (phase == Phase.Spam)
                    for (int i = 0; i < 4; i++)
                        SpamMayoArt.Cube(a, p.x + (i % 2) * 10 - 5, p.y + (i / 2) * 7, 10, S.Brown, S.Brown * .9f, S.Glaze, i);
                else if (phase == Phase.Onion)
                    for (int i = 0; i < 4; i++)
                        SpamMayoArt.Slice(a, p.x + (i % 2) * 5, p.y + i * 2, 11, i, S.OnionCook + .2f, S.Glaze);
                else
                    SpamMayoArt.FriedEgg(a, p.x, p.y, 18, 11, Mathf.Max(.8f, S.Egg), 3);
            }
        }

        public override void ArtTop(PixelCanvas a)
        {
            if (Done)
                return;
            if (phase == Phase.Rice)
            {
                // A rice paddle carrying a scoop over to the bowl.
                float t = act > 0 ? 1 - act / .4f : 0;
                Vector2 p = Vector2.Lerp(PotAt + new Vector2(0, -16), BowlC + new Vector2(0, -14), t) + new Vector2(0, -Mathf.Sin(t * Mathf.PI) * 18);
                a.FillRect(p.x - 1, p.y - 22, 3, 18, KitchenArt.Out);
                a.FillRect(p.x, p.y - 21, 1, 16, Hex("#e8dcc0"));
                a.Ellipse(p.x, p.y, 7, 5, KitchenArt.Out);
                a.Ellipse(p.x, p.y, 6, 4, Hex("#f0e8d4"));
                if (act > 0)
                    a.Ellipse(p.x, p.y - 2, 5, 3, FriedRiceArt.Rice[4]);
            }
            else if (place <= 0 && phase != Phase.End)
            {
                Vector2 at = phase == Phase.Spam ? Side + new Vector2(-4, -10) : phase == Phase.Onion ? Side + new Vector2(18, -6) : Side + new Vector2(0, 16);
                Arrow(a, at.x, at.y - 6);
            }
        }
    }

    // ====================================================================== 6. 소스 · 마요
    internal sealed class DressDonGame : SpamGame
    {
        private enum Phase { Sauce, Mayo }
        private static readonly Vector2 BowlC = new Vector2(150, 92), PanAt = new Vector2(44, 128), BottleAt = new Vector2(284, 150);
        private const float Rx = 72, Ry = 38, Depth = 20;
        private Phase phase;
        private int spoons, lines;
        private float act, wait, draw;

        public DressDonGame(KitchenContext k, SpamState s) : base(k, s)
        {
            S.Drizzle = S.Mayo = 0;
        }

        private float Drizzle => spoons * .25f;

        public override void Update(float dt, bool active)
        {
            idle += dt;
            act = Mathf.Max(0, act - dt);
            wait = Mathf.Max(0, wait - dt);
            draw = Mathf.Min(lines, draw + dt * 2.5f);
            S.Mayo = draw;
            if (!active || Done || wait > 0)
                return;
            if (phase == Phase.Sauce && Settled(Drizzle, .75f))
            {
                phase = Phase.Mayo;
                wait = .3f;
            }
            else if (phase == Phase.Mayo && draw >= lines && Settled(lines, 3.9f))
                End();
        }

        public override void Down(Vector2 p) => Submit();

        public override void Submit()
        {
            if (Done || wait > 0)
                return;
            idle = 0;
            act = .4f;
            if (phase == Phase.Sauce)
            {
                spoons++;
                S.Drizzle = Drizzle;
                K.Play(Sfx.Drip);
            }
            else
            {
                lines++;
                K.Play(Sfx.Pour);
            }

            Commit();
        }

        private void End()
        {
            int d = Band(Drizzle, .75f, 1.1f, .4f, 1.6f, 70, 40), m = Band(lines, 3.9f, 6.1f, 2, 9, 70, 35);
            int score = (d + m) / 2;
            string note = score >= 90 ? $"데리야끼 소스를 고루 뿌리고 마요를 {lines}줄 지그재그로 올렸어요"
                : d < 100 ? Drizzle < .75f ? "소스가 모자라 밥이 싱거워요" : "소스가 너무 많아 짜요"
                : lines < 4 ? "마요가 모자라요" : "마요가 너무 많아 느끼해요";
            Grade(score, note);
        }

        public override (int, string) Timeout()
        {
            S.Mayo = lines;
            Commit();
            return (phase == Phase.Mayo ? 40 : 10, "소스를 뿌리고 마요를 지그재그로");
        }

        public override void Skip()
        {
            S.Drizzle = 1;
            S.Mayo = 5;
        }

        public override string Measure() => $"소스 {Mathf.Min(1, Drizzle) * 100:0}% · 마요 {lines}줄";

        public override void Gauges(List<Gauge> list)
        {
            if (phase == Phase.Sauce)
                list.Add(Zone("데리야끼 소스 뿌리기", Drizzle, 2, .75f, 1.1f, Drizzle >= .75f ? "고루 뿌렸어요" : "뿌리는 중", "고루"));
            else
                list.Add(Zone("마요 지그재그", lines, 9, 3.9f, 6.1f, $"{lines}줄", "4~6줄"));
        }

        public override void Art(PixelCanvas a)
        {
            // The pan with the last of the sauce.
            EggplantArt.Pan(a, PanAt.x, PanAt.y, 34, 20);
            float left = Mathf.Clamp01(1 - Drizzle);
            if (left > 0)
                TangsuyukArt.Soft(a, PanAt.x, PanAt.y, 22 * left + 4, 11 * left + 2, SpamMayoArt.Teri, .85f);
            Topped(a, S, BowlC.x, BowlC.y, Rx, Ry, Depth, 1, 1, 1, K.Time, 3, draw, 0, Drizzle);
            if (phase == Phase.Sauce || act <= 0)
                a.Blit(SpamMayoArt.MayoBottle, BottleAt.x - 9, BottleAt.y - 44);
        }

        public override void ArtTop(PixelCanvas a)
        {
            if (Done)
                return;
            float t = 1 - act / .4f;
            if (phase == Phase.Sauce)
            {
                if (act > 0)
                    DongpoArt.Spoon(a, BowlC.x - 30 + (spoons % 3) * 30, BowlC.y - 20, SpamMayoArt.Teri, t);
                else
                    Arrow(a, PanAt.x, PanAt.y - 24);
            }
            else if (draw < lines)
            {
                // The bottle upside down following the line.
                float f = draw - Mathf.Floor(draw);
                int i = Mathf.FloorToInt(draw);
                float dir = i % 2 == 0 ? 1 : -1;
                float x = BowlC.x + dir * (f * 2 - 1) * (Rx - 6) * .9f, y = BowlC.y - (Ry - 4) + (i + .2f) * (Ry - 4) * 2 / 6.5f + f * (Ry - 4) * .3f;
                a.BlitRotated(SpamMayoArt.MayoBottle, Mathf.Round(x), Mathf.Round(y - 4), Mathf.PI, -9, -44);
            }
            else
                Arrow(a, BottleAt.x, BottleAt.y - 50);
        }
    }

    // ====================================================================== 7. 김가루
    internal sealed class GimGame : SpamGame
    {
        private static readonly Vector2 BowlC = new Vector2(150, 92), DishAt = new Vector2(280, 140);
        private const float Rx = 72, Ry = 38, Depth = 20;
        private int pinches;
        private float act;

        public GimGame(KitchenContext k, SpamState s) : base(k, s)
        {
            S.Gim = 0;
        }

        private float Gim => pinches * .25f;

        public override void Update(float dt, bool active)
        {
            idle += dt;
            act = Mathf.Max(0, act - dt);
            if (!active || Done)
                return;
            if (Settled(Gim, .75f))
                End();
        }

        public override void Down(Vector2 p) => Submit();

        public override void Submit()
        {
            if (Done)
                return;
            idle = 0;
            act = .4f;
            pinches++;
            S.Gim = Gim;
            K.Play(Sfx.Salt);
            for (int i = 0; i < 24; i++)
                K.Parts.Emit(BowlC.x + (R - .5f) * 50, BowlC.y - 50, (R - .5f) * 12, 30 + R * 20, SpamMayoArt.GimC, .7f, 140, 1, BowlC.y - 6 + (R - .5f) * 20, true);
            Commit();
        }

        private void End()
        {
            int score = Band(Gim, .75f, 1.25f, .4f, 2, 70, 40);
            Grade(score, score >= 90 ? "김가루를 솔솔 뿌려 마무리했어요" : Gim < .75f ? "김가루가 조금 모자라요" : "김가루가 너무 많아 다른 맛을 덮어요");
        }

        public override (int, string) Timeout()
        {
            Commit();
            return (pinches > 0 ? 50 : 0, "김가루를 한 줌 뿌려요");
        }

        public override void Skip() => S.Gim = 1;

        public override string Measure() => $"김가루 {Gim:0.##}줌";

        public override void Gauges(List<Gauge> list) => list.Add(Zone("김가루", Gim, 2, .75f, 1.25f, $"{Gim:0.##}줌", "한 줌"));

        public override void Art(PixelCanvas a)
        {
            Topped(a, S, BowlC.x, BowlC.y, Rx, Ry, Depth, 1, 1, 1, K.Time, 3, -1, Gim);
            a.Blit(SpamMayoArt.GimDish, DishAt.x - 17, DishAt.y - 9);
        }

        public override void ArtTop(PixelCanvas a)
        {
            if (Done)
                return;
            if (act > 0)
                a.Blit(HandDown, BowlC.x - 6 + (pinches % 3 - 1) * 20, BowlC.y - 60 + (1 - act / .4f) * 6);
            else
                Arrow(a, DishAt.x, DishAt.y - 16);
        }
    }
}
