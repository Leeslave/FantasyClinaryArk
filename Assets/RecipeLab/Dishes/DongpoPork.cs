using System;
using System.Collections.Generic;
using UnityEngine;
using static FantasyClinaryArk.Px;

namespace FantasyClinaryArk
{
    /// <summary>
    /// One pot of A07 동파육 as it is being made. Every step starts from what the last one left: the size of the
    /// blocks cut, how long they blanched and how clean they were washed, how golden the skin got, what went into
    /// the pot and how much, when the heat was turned down, how often the blocks were turned, how far the sauce
    /// was reduced. Defaults are the recipe's own values, so a skipped step leaves the dish as the recipe intends.
    /// </summary>
    internal sealed class DongpoState
    {
        public float[] Widths = { 5, 5, 5, 5 }; // cm (통삼겹살 600g을 큼직하게 → 5cm 네 덩이)
        public float Blanch = 1;                 // 0 raw … 1 blanched through
        public float BlanchMin = 5;              // 원문: 끓는 물에 5분
        public bool HotStart = true;             // the water was boiling when the meat went in
        public float Impure;                     // 불순물 still inside (under-blanched) → foam in the braise
        public float Scum;                       // 불순물 left on the outside after washing
        public float SkinSear = .95f, SideSear = .9f;
        public float FatLeft = .45f;             // share of the rendered fat left in the pan
        public int MeatIn = 4;
        public bool Scallion = true, Anise = true;
        public float Ginger = 20;                // g (원문 20g)
        public float Soy = 75, DarkSoy = 15, Sugar = 3, Mirin = 45, Water = 500; // ml, 설탕은 큰술
        public bool LowHeat = true;
        public float BoilOver;
        public float Minutes = 66;               // 원문: 1시간 이상
        public int Flips = 2;
        public float BraiseSkin = .95f, BraiseMeat = 1;
        public bool SkinUp = true;
        public float Thick = .9f, Gloss = 1, Char;
        public int Plated = 4;
        public float PlateSauce = 3;             // 숟갈
        public int EggHalves = 2;
        public Action Changed;

        public float Liquid => Soy + DarkSoy + Mirin + Water - BoilOver;

        public PorkLook Look => new PorkLook
        {
            Blanch = Blanch, Scum = Scum, SkinSear = SkinSear, SideSear = SideSear, BraiseSkin = BraiseSkin, BraiseMeat = BraiseMeat,
            Gloss = Gloss, Char = Char
        };

        public Color32 Sauce => DongpoArt.SauceColor(Soy, DarkSoy, Thick);

        public void Reset()
        {
            Widths = new float[] { 5, 5, 5, 5 };
            Blanch = 0;
            BlanchMin = 0;
            HotStart = true;
            Impure = 0;
            Scum = 0;
            SkinSear = 0;
            SideSear = 0;
            FatLeft = 1;
            MeatIn = 0;
            Scallion = Anise = false;
            Ginger = 0;
            Soy = DarkSoy = Sugar = Mirin = Water = 0;
            LowHeat = true;
            BoilOver = 0;
            Minutes = 0;
            Flips = 0;
            BraiseSkin = BraiseMeat = 0;
            SkinUp = true;
            Thick = 0;
            Gloss = 0;
            Char = 0;
            Plated = 0;
            PlateSauce = 0;
            EggHalves = 0;
            Changed?.Invoke();
        }

        public static string Spoons(float ml) => $"{ml / 15f:0.#}큰술";

        /// <summary>The result card's one line: the few amounts that make this dish. It has to fit the card (the sim measures it).</summary>
        public string Summary() =>
            $"데침 {BlanchMin:0.#}분 · 물 {Water:0}ml · 졸임 {Minutes:0}분 · 뒤집기 {Flips}번";
    }

    /// <summary>
    /// A07 동파육 played the way the recipe is cooked: 큼직하게 썰기 → 끓는 물에 5분 데치기 → 찬물에 씻기 →
    /// 껍질과 겉면 굽고 기름 빼기 → 냄비에 고기·대파·생강·팔각 → 진간장·노추·설탕·맛술·물 → 끓으면 약불, 뚜껑 덮고
    /// 1시간 이상 졸이며 중간에 뒤집기 → 뚜껑 열고 걸쭉하게 졸이기 → 담고 삶은계란 곁들이기.
    /// </summary>
    internal static class DongpoPork
    {
        public static PotatoKitchen.CustomCourse Course(Recipe recipe)
        {
            var s = new DongpoState();
            var course = new PotatoKitchen.CustomCourse
            {
                Dish = "동파육",
                Stage = recipe.Id,
                FinishLabel = "완성된 동파육 보기",
                GoodLine = "젓가락만 대도 갈라지겠다. 소스까지 윤기가 제대로야.",
                BadLine = "음… 한 시간을 졸였는데 어딘가 아쉬워. 다음엔 불 조절을 더 신경 써 보자.",
            };
            s.Changed = () => course.Measure = s.Summary();
            course.Reset = s.Reset;
            course.DrawResult = (art, k) =>
            {
                DongpoGame.ResultPlate(art, s, k.Time);
                k.Parts.Draw(art);
            };
            course.Steps = new[]
            {
                new PotatoKitchen.StepDef
                {
                    Name = "통삼겹살 큼직하게 썰기", Time = 22, Demo = PotatoKitchen.Demo.Tap,
                    Make = k => new SliceBellyGame(k, s),
                    Desc = "통삼겹살 600g을 큼직하게 썰어요. 칼이 지나가다 5cm쯤 왔을 때 눌러 썰어 네 덩이로 나눠요. (원문엔 크기가 없어 5cm 네 덩이로 정했어요)",
                    Hint = "칼이 5cm에 오면 썰기 × 3번", Clue = "원문 1번 · 통삼겹살을 큼직하게 썰어"
                },
                new PotatoKitchen.StepDef
                {
                    Name = "끓는 물에 5분 데치기", Time = 30, Stove = true, Demo = PotatoKitchen.Demo.Tap,
                    Make = k => new BlanchGame(k, s),
                    Desc = "물이 팔팔 끓으면 고기를 넣어요. 거품(불순물)이 떠오르며 데쳐지면 5분에 맞춰 건져요. 게임에서는 1분이 약 1초예요.",
                    Hint = "팔팔 끓으면 고기 → 5분에 건지기", Clue = "원문 1번 · 끓는 물에 5분 정도 데친 뒤"
                },
                new PotatoKitchen.StepDef
                {
                    Name = "데친 고기 씻기", Time = 20, Demo = PotatoKitchen.Demo.Scrub,
                    Make = k => new RinseGame(k, s),
                    Desc = "데친 고기에 붙은 회색 불순물을 찬물에서 문질러 씻어요. 남은 불순물은 소스를 탁하게 해요.",
                    Hint = "고기를 문질러 불순물 씻기", Clue = "원문 1번 · 데친 뒤 씻어줍니다"
                },
                new PotatoKitchen.StepDef
                {
                    Name = "껍질·겉면 굽고 기름 빼기", Time = 34, Stove = true, Demo = PotatoKitchen.Demo.Tap,
                    Make = k => new SearBellyGame(k, s),
                    Desc = "껍질이 바닥에 닿게 구워 노릇해지면 뒤집어 겉면을 굽고, 녹아 나온 기름을 팬을 기울여 일부만 따라 내요.",
                    Hint = "껍질 노릇 → 뒤집기 → 겉면 노릇 → 기름 일부 따르기", Clue = "원문 2번 · 껍질과 겉면을 노릇하게, 기름 일부 빼기"
                },
                new PotatoKitchen.StepDef
                {
                    Name = "냄비에 고기·대파·생강·팔각", Time = 28, Stove = true, Demo = PotatoKitchen.Demo.Right,
                    Make = k => new PotItemsGame(k, s),
                    Desc = "구운 고기 네 덩이와 대파 1대를 냄비에 넣고, 생강을 저며 20g 넣어요. 팔각은 선택이에요. 넣고 싶으면 눌러요.",
                    Hint = "고기 → 대파 → 생강 20g → (팔각)", Clue = "원문 3~4번 · 고기, 대파, 생강 20g, 팔각 1개(선택)"
                },
                new PotatoKitchen.StepDef
                {
                    Name = "간장·노추·설탕·맛술·물", Time = 38, Stove = true, Demo = PotatoKitchen.Demo.Tap,
                    Make = k => new SeasonPotGame(k, s),
                    Desc = "진간장 5큰술, 노추 1큰술, 설탕 3큰술, 맛술 3큰술을 한 숟갈씩 넣고 물 500ml를 부어요.",
                    Hint = "한 번 누를 때 1큰술 · 물은 100ml", Clue = "원문 3번 · 진간장 5, 노추 1, 설탕 3, 맛술 3큰술, 물 500ml"
                },
                new PotatoKitchen.StepDef
                {
                    Name = "약불로 1시간 졸이며 뒤집기", Time = 42, Stove = true, Demo = PotatoKitchen.Demo.Tap,
                    Make = k => new BraiseGame(k, s),
                    Desc = "끓기 시작하면 약불로 줄이고 뚜껑을 덮어요. 잠긴 쪽 색이 배면 뒤집기를 두 번, 1시간이 넘으면 마무리해요. 게임에서는 6분이 1초예요.",
                    Hint = "끓으면 약불 → 색이 배면 뒤집기 × 2 → 1시간 넘으면 누르기", Clue = "원문 5~6번 · 약불, 뚜껑, 1시간 이상, 중간중간 뒤집기"
                },
                new PotatoKitchen.StepDef
                {
                    Name = "뚜껑 열고 걸쭉하게 졸이기", Time = 32, Stove = true, Demo = PotatoKitchen.Demo.Tap,
                    Make = k => new ReduceGame(k, s),
                    Desc = "뚜껑을 열고 소스를 고기 위에 끼얹으며 졸여요. 소스가 숟가락에 코팅될 만큼 걸쭉해지면 불을 꺼요. 너무 졸이면 설탕이 눌어요.",
                    Hint = "소스 끼얹기 → 걸쭉해지면 불 끄기", Clue = "원문 7번 · 뚜껑 열고 소스가 걸쭉해질 때까지"
                },
                new PotatoKitchen.StepDef
                {
                    Name = "담고 삶은계란 곁들이기", Time = 26, Demo = PotatoKitchen.Demo.Right,
                    Make = k => new PlateDongpoGame(k, s),
                    Desc = "고기를 껍질이 위로 오게 접시에 옮기고 남은 소스를 2~3숟갈 끼얹어요. 삶은계란은 선택이에요. 곁들이려면 눌러요.",
                    Hint = "고기 옮기기 → 소스 → (삶은계란)", Clue = "원문 8번 · 삶은계란을 곁들이면 남은 소스와 잘 어울림"
                }
            };
            course.Measure = s.Summary();
            return course;
        }
    }

    // ====================================================================== shared
    internal abstract class DongpoGame : RiceGame
    {
        protected readonly DongpoState S;
        protected static readonly Vector2 PotC = DongpoArt.Pot;
        protected const float PotPpcm = 4.4f;

        protected DongpoGame(KitchenContext k, DongpoState s) : base(k) => S = s;

        protected void Commit() => S.Changed?.Invoke();

        protected void Grade(int score, string note)
        {
            if (Done)
                return;
            Commit();
            Finish(score, note, score >= 90 ? Sfx.Perfect : Sfx.Ok);
        }

        protected static int Band(float value, float low, float high, float wideLow, float wideHigh, int mid = 75, int far = 45) =>
            value >= low && value <= high ? 100 : value >= wideLow && value <= wideHigh ? mid : far;

        protected static Gauge Zone(string label, float value, float max, float low, float high, string valueText, string zone)
        {
            Gauge g = Gauge.Meter(label, value / max, valueText);
            g.Segmented = false;
            g.ZoneMin = low / max;
            g.ZoneMax = high / max;
            g.ZoneLabel = zone;
            g.ZoneColor = Hex("#79b28c", .35f);
            return g;
        }

        protected static Gauge Plain(string label, float fill, string text)
        {
            Gauge g = Gauge.Meter(label, fill, text);
            g.Segmented = false;
            return g;
        }

        /// <summary>The stock pot and everything in it, back to front.</summary>
        protected void PotContents(PixelCanvas a, float ml, Color32 liquid, float thick, float boil, int pieces, float pieceSink,
            bool scallion, float ginger, bool anise, float foam = 0, int skipPiece = -1, float lift = 0, float flip = 0)
        {
            a.Blit(UdonArt.PotSprite, PotC.x - 80, PotC.y - 46);
            float top = ml > 5 ? DongpoArt.LiquidTop(ml) : PotC.y + 8;
            if (ml > 5)
                DongpoArt.Liquid(a, ml, liquid, thick, boil, K.Time);
            float braise = Mathf.Clamp01((S.BraiseSkin + S.BraiseMeat) / 2);
            // 대파 and 생강 lie under and between the blocks.
            if (scallion)
                for (int i = 0; i < 3; i++)
                    a.Blit(UdonArt.Piece(24, braise * .6f, .2f + i * .3f), PotC.x - 36 + i * 22, top - 2 + (i % 2) * 10 - 6);
            int slices = Mathf.RoundToInt(ginger / 5);
            for (int i = 0; i < slices; i++)
                DongpoArt.GingerSlice(a, PotC.x - 30 + Hash(i, 3) * 60, top - 12 + Hash(i, 5) * 26, braise * .8f);

            for (int i = 0; i < pieces && i < S.Widths.Length; i++)
            {
                if (i == skipPiece)
                    continue;
                Vector2 spot = DongpoArt.PotSpots[i];
                DongpoArt.Size(S.Widths[i], PotPpcm, out float w, out float d, out float h);
                float x = PotC.x + spot.x, y = top + spot.y - h * .5f - lift * (flip > 0 ? 1 : 0);
                bool skinUp = flip > 0 && flip < .5f ? !S.SkinUp : S.SkinUp;
                DongpoArt.Block(a, x, y, w, d * (flip > 0 ? Mathf.Abs(1 - 2 * Mathf.Clamp01(flip)) + .2f : 1), h, S.Look, skinUp, i * 13 + 3,
                    lift > 0 || ml <= 5 ? 0 : h * pieceSink, liquid);
            }

            if (anise)
                a.Blit(DongpoArt.Anise, PotC.x + 4, top - 2);
            if (foam > 0)
                DongpoArt.Foam(a, Mathf.Max(ml, 200), foam, K.Time);
        }

        // ------------------------------------------------------------------ result plate

        public static void ResultPlate(PixelCanvas a, DongpoState s, float time)
        {
            const float cx = 112, cy = 98;
            PixelSprite dish = DongpoArt.Dish(true);
            a.Ellipse(cx + 4, cy + 30, 82, 14, Rgba(0, 0, 0, .3f));
            a.Blit(dish, cx - dish.W / 2f, cy - dish.H * .45f);
            Color32 sauce = s.Sauce;
            float pool = Mathf.Clamp01(s.PlateSauce / 3f);
            if (pool > 0)
                DongpoArt.Pool(a, cx, cy + 4, 46 + 18 * pool, 14 + 6 * pool, sauce, s.Gloss);
            Vector2[] spots = { new Vector2(-24, -11), new Vector2(16, -12), new Vector2(-30, 9), new Vector2(8, 9) };
            int n = Mathf.Max(s.Plated, 0);
            for (int i = 0; i < n && i < s.Widths.Length; i++)
            {
                DongpoArt.Size(s.Widths[i], 6.4f, out float w, out float d, out float h);
                DongpoArt.Block(a, cx + spots[i].x, cy + spots[i].y - h * .45f, w, d, h, s.Look, true, i * 13 + 3);
            }

            for (int i = 0; i < s.EggHalves; i++)
                DongpoArt.EggHalf(a, cx + 52 - i * 12, cy + 10 + i * 3, 1.25f, Mathf.Clamp01(s.Minutes / 60f) * .8f, i);
            // A drizzle of glaze over the tops.
            if (pool > 0)
                for (int i = 0; i < n && i < 4; i++)
                {
                    float x = cx + spots[i].x - 4 + Hash(i, 5) * 8, y = cy + spots[i].y - 10;
                    a.FillRect(Mathf.Round(x), Mathf.Round(y), 3, 1, Mix(sauce, Color.white, .25f), .8f);
                }

            for (int i = 0; i < 3; i++)
            {
                float drift = (time * 4 + i * 5) % 6;
                for (int j = 0; j < 20; j++)
                {
                    float rise = j + drift;
                    float sx = cx - 18 + i * 18 + Mathf.Sin(rise * .28f - time * 1.6f + i * 2.1f) * (1 + rise * .1f);
                    float alpha = .18f * Mathf.Clamp01(j / 3f) * (1 - rise / 26f);
                    a.Blend(Mathf.RoundToInt(sx), Mathf.RoundToInt(cy - 30 - rise), new Color32(255, 250, 240, 255), alpha);
                }
            }
        }
    }

    // ====================================================================== 1. 통삼겹살 큼직하게 썰기
    internal sealed class SliceBellyGame : DongpoGame
    {
        private const float Length = 20, Ppcm = 7, X0 = 90, Top = 84, Speed = 2.6f, Low = 4.4f, High = 5.6f;
        private static PixelSprite board;
        private readonly List<float> cuts = new List<float>();
        private float knife = .5f, chopAnim, part;

        public SliceBellyGame(KitchenContext k, DongpoState s) : base(k, s) { }

        private float LastCut => cuts.Count == 0 ? 0 : cuts[cuts.Count - 1];
        private float Width => knife - LastCut;

        public override void Update(float dt, bool active)
        {
            chopAnim = Mathf.Max(0, chopAnim - dt);
            part = Mathf.Min(1, part + dt * 4);
            if (!active || Done)
                return;
            knife += dt * Speed;
            if (knife > Length - 1)
                knife = LastCut + .6f;
        }

        public override void Down(Vector2 p)
        {
            if (Done)
                return;
            if (p.x > X0 && p.x < X0 + Length * Ppcm && p.y > Top - 26 && p.y < Top + 40)
                Cut((p.x - X0) / Ppcm);
        }

        public override void Submit()
        {
            if (!Done)
                Cut(knife);
        }

        private void Cut(float at)
        {
            if (at - LastCut < 1.5f || Length - at < 1.5f)
                return;
            cuts.Add(at);
            knife = at + .6f;
            chopAnim = .18f;
            part = 0;
            K.Play(Sfx.Stamp);
            K.Shake = .12f;
            for (int i = 0; i < 6; i++)
                K.Parts.Emit(X0 + at * Ppcm, Top + 4, (R - .5f) * 30, -20 - R * 20, Hex("#f2e4d8"), .4f, 120, 1, Top + 26, true);
            if (cuts.Count == 3)
                End();
        }

        private float[] Pieces()
        {
            var w = new List<float>();
            float from = 0;
            foreach (float c in cuts)
            {
                w.Add(c - from);
                from = c;
            }

            if (cuts.Count == 3)
                w.Add(Length - from);
            return w.ToArray();
        }

        private void End()
        {
            float[] w = Pieces();
            S.Widths = w;
            int score = 0;
            foreach (float x in w)
                score += Band(x, Low - .2f, High + .2f, 3.4f, 6.8f, 72, 40);
            score /= w.Length;
            float min = Mathf.Min(w), max = Mathf.Max(w);
            string note = score >= 90 ? "고르게 큼직한 네 덩이예요. 오래 졸여도 부서지지 않아요"
                : min < 3.4f ? "너무 작은 덩이가 있어요. 오래 졸이면 부서져요"
                : max > 6.8f ? "너무 큰 덩이가 있어요. 속까지 맛이 안 배요"
                : "크기가 조금 들쭉날쭉해요";
            Grade(score, note);
        }

        public override (int, string) Timeout()
        {
            // Whatever is left is cut into even pieces for the next step.
            var w = new List<float>(Pieces());
            float left = Length - LastCut;
            int rest = 4 - w.Count;
            for (int i = 0; i < rest; i++)
                w.Add(left / rest);
            S.Widths = w.ToArray();
            Commit();
            return (cuts.Count * 15, "칼이 5cm쯤 왔을 때 눌러 세 번 썰어요");
        }

        public override void Skip() => S.Widths = new float[] { 5, 5, 5, 5 };

        public override string Measure()
        {
            float[] w = Pieces();
            return w.Length == 0 ? "통삼겹살 600g · 20cm" : $"통삼겹살 600g · {string.Join(" / ", Array.ConvertAll(w, x => x.ToString("0.0")))}cm";
        }

        public override void Gauges(List<Gauge> list)
        {
            if (cuts.Count < 3)
                list.Add(Zone($"{cuts.Count + 1}번째 덩이 폭", Width, 9, Low, High, $"{Width:0.0}cm", "5cm"));
        }

        public override Callout? Shout =>
            Done || cuts.Count >= 3 ? (Callout?)null
            : Width >= Low && Width <= High ? new Callout("지금 썰기!", "#a8dcb0")
            : (Callout?)null;

        public override void Art(PixelCanvas a)
        {
            board ??= KitchenArt.CuttingBoard(236, 104);
            a.Blit(board, 42, 44);
            // The slab, split where it has been cut; each new piece eases away from the rest.
            DongpoArt.Size(1, Ppcm, out _, out float d, out float h);
            float from = 0;
            var ends = new List<float>(cuts) { Length };
            for (int i = 0; i < ends.Count; i++)
            {
                float to = ends[i];
                float shift = i < ends.Count - 1 ? -((ends.Count - 2 - i) + part) * 3 : 0;
                float w = (to - from) * Ppcm - (i < ends.Count - 1 ? 1 : 0);
                DongpoArt.Block(a, X0 + (from + to) / 2 * Ppcm + shift, Top, w, d, h, default, true, i * 13 + 3);
                from = to;
            }
        }

        public override void ArtTop(PixelCanvas a)
        {
            if (Done || cuts.Count >= 3)
                return;
            // A chef's knife riding along the slab, blade down at the cut line.
            float x = Mathf.Round(X0 + knife * Ppcm - 7), drop = chopAnim > 0 ? 12 : 0;
            float y0 = Top - 30 + drop;
            // Blade: wide at the heel, tapering to the edge at the cut line.
            a.FillRect(x - 1, y0 - 1, 10, 32, KitchenArt.Out);
            for (int y = 0; y < 30; y++)
            {
                int bw = y < 24 ? 8 : 8 - (y - 24);
                a.FillRect(x, y0 + y, bw, 1, Sh(KitchenArt.Steel, .82f - y * .01f, 0, y));
                a.FillRect(x, y0 + y, 1, 1, KitchenArt.Steel[5]);
                a.FillRect(x + bw - 1, y0 + y, 1, 1, KitchenArt.Steel[1]);
            }
            a.FillRect(x + 1, y0 + 2, 5, 1, KitchenArt.Steel[5]);
            // Handle with two rivets.
            a.FillRect(x - 1, y0 - 18, 10, 18, KitchenArt.Out);
            a.FillRect(x, y0 - 17, 8, 16, Sh(KitchenArt.Wood, .42f, 0, 0));
            a.FillRect(x, y0 - 17, 2, 16, Sh(KitchenArt.Wood, .7f, 0, 0));
            a.FillRect(x + 3, y0 - 13, 2, 2, KitchenArt.Steel[4]);
            a.FillRect(x + 3, y0 - 6, 2, 2, KitchenArt.Steel[4]);
        }
    }

    // ====================================================================== 2. 끓는 물에 5분 데치기
    internal sealed class BlanchGame : DongpoGame
    {
        private enum Phase { Heat, Boil, Lift }
        private const float Ml = 600, TempLow = 98, TempHigh = 108;
        private Phase phase = Phase.Heat;
        private float temp = 74, minutes, foam, anim, sound;
        private int startScore = 100;
        private static readonly Vector2 Tray = new Vector2(278, 138);

        public BlanchGame(KitchenContext k, DongpoState s) : base(k, s)
        {
            S.Blanch = 0;
            S.Scum = 0;
        }

        public override void Update(float dt, bool active)
        {
            sound -= dt;
            anim = Mathf.Max(0, anim - dt);
            float boil = Mathf.Clamp01((temp - 88) / 12);
            UdonArt.Steam(K, dt, boil * .8f);
            if (!active)
                return;
            switch (phase)
            {
                case Phase.Heat:
                    temp = Mathf.Min(TempHigh + 2, temp + dt * 7.5f);
                    break;
                case Phase.Boil:
                    temp = Mathf.Min(103, temp + dt * 6);
                    if (temp > 96)
                    {
                        minutes += dt / 1.1f;
                        foam = Mathf.Min(1, foam + dt / 5f);
                    }
                    S.Blanch = Mathf.Clamp01(minutes / 5f);
                    break;
                case Phase.Lift:
                    if (anim <= 0)
                        End();
                    break;
            }

            if (sound <= 0 && temp > 95)
            {
                K.Play(Sfx.Stir);
                sound = .9f;
            }
        }

        public override void Down(Vector2 p)
        {
            if (Near(p, PotC.x, PotC.y, 72, 50) || Near(p, Tray.x, Tray.y, 34, 24))
                Submit();
        }

        public override void Submit()
        {
            if (Done || anim > 0)
                return;
            if (phase == Phase.Heat)
            {
                S.HotStart = temp >= 96;
                startScore = Band(temp, TempLow, TempHigh + 2, 92, TempHigh + 2, 70, 45);
                phase = Phase.Boil;
                anim = .4f;
                temp -= 8;
                K.Play(Sfx.Plop);
                for (int i = 0; i < 16; i++)
                    K.Parts.Emit(PotC.x + (R - .5f) * 60, PotC.y - 4, (R - .5f) * 50, -40 - R * 40, Rgba(220, 240, 245, .8f), .5f, 220);
            }
            else if (phase == Phase.Boil)
            {
                phase = Phase.Lift;
                anim = .55f;
                K.Play(Sfx.Tap);
            }
        }

        private void End()
        {
            S.BlanchMin = minutes;
            S.Blanch = Mathf.Clamp01(minutes / 5f);
            S.Impure = Mathf.Clamp01((4.5f - minutes) / 3f);
            S.Scum = Mathf.Lerp(.45f, 1, Mathf.Clamp01(minutes / 5f));
            int timeScore = Band(minutes, 4.5f, 5.5f, 3.5f, 6.8f, 72, 40);
            int score = (startScore * 2 + timeScore * 3) / 5;
            string note = startScore < 100 ? "물이 끓기 전에 넣었어요. 팔팔 끓을 때 넣어야 누린내가 빠져요"
                : timeScore == 100 ? "5분 데쳐 불순물이 쏙 빠졌어요"
                : minutes < 4.5f ? "덜 데쳐서 불순물이 고기 안에 남았어요"
                : "너무 오래 데쳐 고기 맛이 빠졌어요";
            Grade(score, note);
        }

        public override (int, string) Timeout()
        {
            S.BlanchMin = minutes;
            S.Blanch = Mathf.Clamp01(minutes / 5f);
            S.Impure = phase == Phase.Heat ? 1 : Mathf.Clamp01((4.5f - minutes) / 3f);
            S.Scum = phase == Phase.Heat ? .3f : .9f;
            Commit();
            return (phase == Phase.Heat ? 0 : 35, "팔팔 끓으면 고기를 넣고, 5분에 건져요");
        }

        public override void Skip()
        {
            S.BlanchMin = 5;
            S.Blanch = 1;
            S.Impure = 0;
            S.Scum = 1;
        }

        public override string Measure() =>
            phase == Phase.Heat ? $"물 {temp:0}℃" : $"데침 {minutes:0.0}분 · {(S.HotStart ? "끓는 물에 넣음" : "끓기 전에 넣음")}";

        public override void Gauges(List<Gauge> list)
        {
            if (phase == Phase.Heat)
                list.Add(Zone("물 온도", temp, 112, TempLow, TempHigh + 2, temp >= TempLow ? "팔팔 끓어요" : temp >= 90 ? "보글보글" : $"{temp:0}℃", "팔팔 끓을 때"));
            else
                list.Add(Zone("데치는 시간", minutes, 8, 4.5f, 5.5f, $"{minutes:0.0}분", "5분"));
        }

        public override Callout? Shout =>
            Done ? (Callout?)null
            : phase == Phase.Heat ? temp >= TempLow ? new Callout("팔팔 끓어요!", "#a8dcb0") : (Callout?)null
            : phase == Phase.Boil && minutes >= 4.5f && minutes <= 5.5f ? new Callout("5분!", "#a8dcb0")
            : phase == Phase.Boil && minutes > 5.5f ? new Callout("너무 오래 데쳐요!", "#ff9a7a")
            : (Callout?)null;

        public override void Art(PixelCanvas a)
        {
            DongpoArt.Flames(a, K.Time, 1);
            float boil = Mathf.Clamp01((temp - 88) / 12);
            PorkLook look = S.Look;
            look.Scum = foam * .6f;
            int inPot = phase == Phase.Heat ? 0 : 4;
            if (phase == Phase.Lift)
                inPot = anim > .3f ? 4 : 0;
            Color32 water = DongpoArt.SauceColor(0, 0, 0);
            water = Mix(water, Hex("#a8a294"), foam * .25f);
            a.Blit(UdonArt.PotSprite, PotC.x - 80, PotC.y - 46);
            DongpoArt.Liquid(a, Ml, water, 0, boil, K.Time);
            float top = DongpoArt.LiquidTop(Ml);
            float drop = phase == Phase.Boil ? Mathf.Clamp01(anim / .4f) : 0;
            for (int i = 0; i < inPot; i++)
            {
                DongpoArt.Size(S.Widths[i], PotPpcm, out float w, out float d, out float h);
                Vector2 spot = DongpoArt.PotSpots[i];
                float bob = Mathf.Round(Mathf.Sin(K.Time * 5 + i * 1.7f) * boil);
                DongpoArt.Block(a, PotC.x + spot.x, top + spot.y - h * .5f - drop * 30 + bob, w, d, h, look, true, i * 13 + 3, drop > 0 ? 0 : h * .6f, water);
            }

            DongpoArt.Foam(a, Ml, foam, K.Time);
            // Raw pieces waiting on the right, or the blanched ones lifted out onto the tray.
            PixelSprite plate = UdonArt.SmallPlate;
            a.Blit(plate, Tray.x - plate.W / 2f, Tray.y - plate.H / 2f);
            bool onTray = phase == Phase.Heat || phase == Phase.Lift && anim <= .3f;
            if (onTray)
                for (int i = 0; i < 4; i++)
                {
                    DongpoArt.Size(S.Widths[i], 3.2f, out float w, out float d, out float h);
                    DongpoArt.Block(a, Tray.x - 16 + (i % 2) * 22 + (i / 2) * 4, Tray.y - 8 + (i / 2) * 10, w, d, h, phase == Phase.Heat ? default : look, true,
                        i * 13 + 3);
                }
        }

        public override void ArtTop(PixelCanvas a)
        {
            if (Done)
                return;
            if (phase == Phase.Heat && temp >= TempLow * .95f)
                a.Blit(KitchenArt.ArrowDown, Tray.x - 3, Tray.y - 44 + Bob(6, 2));
            else if (phase == Phase.Boil && minutes >= 4.3f)
                a.Blit(KitchenArt.ArrowDown, PotC.x - 3, PotC.y - 70 + Bob(6, 2));
        }
    }

    // ====================================================================== 3. 데친 고기 씻기
    internal sealed class RinseGame : DongpoGame
    {
        private const float Ppcm = 6.6f, Cx = 160, Cy = 100;
        private static readonly Vector2[] Spots = { new Vector2(-42, -12), new Vector2(30, -14), new Vector2(-30, 16), new Vector2(42, 14) };
        private readonly float[] scum = new float[4];
        private readonly float start;
        private float clouds, rub, sound;
        private Vector2 last, hand = new Vector2(-99, -99);
        private bool scrubbing;
        private int current;

        public RinseGame(KitchenContext k, DongpoState s) : base(k, s)
        {
            start = Mathf.Max(.3f, S.Scum);
            for (int i = 0; i < 4; i++)
                scum[i] = start * (.85f + Hash(i, 3) * .3f);
        }

        private float Cleaned
        {
            get
            {
                float left = 0, total = 0;
                for (int i = 0; i < 4; i++)
                {
                    left += scum[i] <= .02f ? 0 : scum[i];
                    total += start * (.85f + Hash(i, 3) * .3f);
                }

                return 1 - left / total;
            }
        }

        public override void Update(float dt, bool active)
        {
            rub = Mathf.Max(0, rub - dt);
            sound -= dt;
            if (!active || Done)
                return;
            float avg = 0;
            foreach (float x in scum)
                avg += x;
            S.Scum = avg / 4;
            if (Cleaned >= .999f)
                End();
        }

        private int Under(Vector2 p)
        {
            for (int i = 0; i < 4; i++)
                if (Near(p, Cx + Spots[i].x, Cy + Spots[i].y - 4, 20, 14))
                    return i;
            return -1;
        }

        public override void Down(Vector2 p)
        {
            scrubbing = true;
            last = p;
        }

        public override void Move(Vector2 p)
        {
            if (!scrubbing || Done)
                return;
            hand = p;
            int i = Under(p);
            float d = (p - last).magnitude;
            last = p;
            if (i >= 0)
                Scrub(i, d / 70f);
        }

        public override void Up(Vector2 p) => scrubbing = false;

        public override void Submit()
        {
            if (Done)
                return;
            // Keyboard: rub whichever block is still dirtiest.
            current = 0;
            for (int i = 1; i < 4; i++)
                if (scum[i] > scum[current])
                    current = i;
            hand = new Vector2(Cx + Spots[current].x, Cy + Spots[current].y - 6);
            Scrub(current, .36f);
        }

        private void Scrub(int i, float amount)
        {
            if (scum[i] <= 0)
                return;
            float took = Mathf.Min(scum[i], amount);
            scum[i] -= took;
            if (scum[i] < .02f)
                scum[i] = 0;
            clouds = Mathf.Min(1, clouds + took * .25f);
            rub = .25f;
            if (sound <= 0)
            {
                K.Play(Sfx.Grate);
                sound = .2f;
            }

            for (int k = 0; k < 3; k++)
                K.Parts.Emit(Cx + Spots[i].x + (R - .5f) * 20, Cy + Spots[i].y - 4, (R - .5f) * 20, -10 - R * 10, Hex("#a8a294"), .6f, -4, 1, float.NaN,
                    false, true);
        }

        private void End()
        {
            S.Scum = 0;
            Grade(100, "불순물을 깨끗이 씻어 냈어요. 소스가 맑게 나올 거예요");
        }

        public override (int, string) Timeout()
        {
            float c = Cleaned;
            Commit();
            return (Mathf.RoundToInt(30 + 50 * c), "고기 네 덩이의 회색 불순물을 모두 문질러 씻어요");
        }

        public override void Skip() => S.Scum = 0;

        public override string Measure() => $"불순물 {Mathf.RoundToInt(Cleaned * 100)}% 씻음";

        public override void Gauges(List<Gauge> list) => list.Add(Zone("불순물 씻기", Cleaned, 1.2f, 1, 1.2f, $"{Mathf.RoundToInt(Cleaned * 100)}%", "깨끗이"));

        public override void Art(PixelCanvas a)
        {
            // A wide steel basin of cold water: rim, the inside wall at the back, the water.
            a.Ellipse(Cx + 4, Cy + 40, 104, 20, Rgba(0, 0, 0, .3f));
            Color32 water = Mix(UdonArt.WaterR[3], Hex("#a29e92"), clouds * .5f);
            for (int y = (int)(Cy - 52); y <= Cy + 56; y++)
            for (int x = (int)(Cx - 106); x <= Cx + 106; x++)
            {
                float nx = (x + .5f - Cx) / 104, ny = (y + .5f - Cy) / 50, e = nx * nx + ny * ny;
                // The body of the bowl below the rim at the front.
                float body = Sq(nx / .9f) + Sq((y + .5f - Cy - 8) / 50);
                if (e > 1)
                {
                    if (body <= 1 && ny > 0)
                        a.Blend(x, y, Sh(KitchenArt.Steel, .55f - nx * .3f - (ny - .3f) * .3f, x, y));
                    else if (body <= 1.06f && ny > 0)
                        a.Blend(x, y, KitchenArt.Out);
                    continue;
                }

                if (e > .985f)
                {
                    a.Blend(x, y, KitchenArt.Out);
                    continue;
                }

                if (e > .86f)
                {
                    a.Blend(x, y, Sh(KitchenArt.Steel, .9f - nx * .3f - ny * .2f, x, y));
                    continue;
                }

                // Water surface sits a little below the rim; above it the wall shows.
                float wy = (y + .5f - Cy - 6) / 42, we = Sq(nx / .9f) + wy * wy;
                if (we > 1)
                {
                    a.Blend(x, y, Sh(KitchenArt.Steel, .42f + ny * .3f - nx * .1f, x, y));
                    continue;
                }

                float l = .52f - nx * .1f + wy * .08f + (Vn(x / 7f + K.Time * .3f, y / 3f) - .5f) * .14f;
                if (we > .6f && we < .7f && nx < -.2f && wy < 0)
                    l += .22f;
                a.Blend(x, y, DongpoArt.Shade(water, l, x, y));
            }

            PorkLook look = S.Look;
            for (int i = 0; i < 4; i++)
            {
                look.Scum = scum[i];
                DongpoArt.Size(S.Widths[i], Ppcm, out float w, out float d, out float h);
                float jig = rub > 0 && i == current ? Mathf.Round(Mathf.Sin(K.Time * 50) * 1) : 0;
                DongpoArt.Block(a, Cx + Spots[i].x + jig, Cy + Spots[i].y - h * .45f, w, d, h, look, true, i * 13 + 3, h * .42f, water);
            }
        }

        public override void ArtTop(PixelCanvas a)
        {
            if (hand.x > 0 && (rub > 0 || scrubbing))
            {
                // A kitchen sponge: yellow foam with a green scouring top, rocking as it scrubs.
                float wob = rub > 0 ? Mathf.Round(Mathf.Sin(K.Time * 40) * 2) : 0;
                float sx = Mathf.Round(hand.x - 9 + wob), sy = Mathf.Round(hand.y - 12);
                a.FillRect(sx - 1, sy - 1, 20, 13, KitchenArt.Out);
                a.FillRect(sx, sy, 18, 4, Hex("#3f7f55"));
                a.FillRect(sx, sy, 18, 1, Hex("#5c9e68"));
                a.FillRect(sx, sy + 4, 18, 7, Hex("#e8c24a"));
                a.FillRect(sx, sy + 4, 18, 1, Hex("#f6dc7a"));
                a.FillRect(sx + 15, sy + 4, 3, 7, Hex("#c99a2a"));
                for (int i = 0; i < 6; i++)
                    a.FillRect(sx + 2 + Hash(i, 3) * 13, sy + 6 + Hash(i, 5) * 4, 1, 1, Hex("#c99a2a"));
                // Suds.
                for (int i = 0; i < 5; i++)
                    a.Ellipse(sx + 2 + Hash(i, 9) * 16, sy + 12 + Hash(i, 11) * 3, 1.5f, 1.2f, Rgba(255, 255, 255, .8f));
            }
        }
    }

    // ====================================================================== 4. 껍질·겉면 굽고 기름 빼기
    internal sealed class SearBellyGame : DongpoGame
    {
        private enum Phase { Skin, Side, Drain }
        private static readonly Vector2[] Spots = { new Vector2(-26, -12), new Vector2(18, -14), new Vector2(-18, 10), new Vector2(26, 8) };
        private static readonly Vector2 Cup = new Vector2(40, 134);
        private const float Ppcm = 4.8f;
        private Phase phase = Phase.Skin;
        private float skin, side, fat, drained, idle, flipAnim, tilt, sound;
        private int skinScore = 100, sideScore = 100;

        public SearBellyGame(KitchenContext k, DongpoState s) : base(k, s)
        {
            S.SkinSear = 0;
            S.SideSear = 0;
        }

        public override void Update(float dt, bool active)
        {
            sound -= dt;
            flipAnim = Mathf.Max(0, flipAnim - dt);
            tilt = Mathf.Max(0, tilt - dt * 2.5f);
            if (!active || Done)
                return;
            switch (phase)
            {
                case Phase.Skin:
                    skin += dt / 5f;
                    fat = Mathf.Min(1, fat + dt * .09f);
                    break;
                case Phase.Side:
                    side += dt / 4.2f;
                    fat = Mathf.Min(1, fat + dt * .05f);
                    break;
                case Phase.Drain:
                    idle += dt;
                    if (drained >= .4f && tilt <= 0)
                        End();
                    break;
            }

            S.SkinSear = skin;
            S.SideSear = side;
            float over = phase == Phase.Skin ? skin : phase == Phase.Side ? side : 0;
            Smoke(dt, .4f + Mathf.Max(0, over - 1) * 3, over > 1.15f);
            if (phase != Phase.Drain)
            {
                if (sound <= 0)
                {
                    K.Play(Sfx.Sizzle);
                    sound = 1;
                }

                // Hot fat spits.
                if (R < dt * 8)
                    K.Parts.Emit(Pc.x + (R - .5f) * 90, Pc.y - 4, (R - .5f) * 60, -30 - R * 40, Hex("#ffe9a8"), .35f, 220);
            }
        }

        public override void Down(Vector2 p)
        {
            if (InPan(p) || Near(p, Cup.x, Cup.y, 30, 24))
                Submit();
        }

        public override void Submit()
        {
            if (Done || flipAnim > 0)
                return;
            switch (phase)
            {
                case Phase.Skin:
                    skinScore = Band(skin, .75f, 1.05f, .5f, 1.3f, 70, 40);
                    phase = Phase.Side;
                    flipAnim = .4f;
                    K.Play(Sfx.Flip);
                    break;
                case Phase.Side:
                    sideScore = Band(side, .7f, 1.05f, .45f, 1.3f, 70, 40);
                    phase = Phase.Drain;
                    K.Play(Sfx.Tick);
                    break;
                case Phase.Drain:
                    if (drained >= 1)
                        return;
                    drained = Mathf.Min(1, drained + .15f);
                    idle = 0;
                    tilt = 1;
                    K.Play(Sfx.Pour);
                    for (int i = 0; i < 10; i++)
                        K.Parts.Emit(Pc.x - 76 + R * 4, Pc.y - 10, -20 - R * 20, -10 + R * 10, Hex(R < .5f ? "#ecc95a" : "#d4a632"), .5f, 260, 1, Cup.y - 6, true);
                    break;
            }
        }

        private void End()
        {
            S.FatLeft = 1 - drained;
            int drainScore = Band(drained, .4f, .7f, .25f, .9f, 72, 45);
            int score = (skinScore * 4 + sideScore * 3 + drainScore * 3) / 10;
            string note = skinScore < 100 ? skin < .75f ? "껍질이 덜 구워졌어요. 노릇해질 때까지 기다려요" : "껍질이 너무 탔어요"
                : sideScore < 100 ? side < .7f ? "겉면이 덜 구워졌어요" : "겉면이 너무 탔어요"
                : drainScore < 100 ? drained < .4f ? "기름이 너무 많이 남았어요. 소스가 느끼해져요" : "기름을 너무 많이 따라 냈어요. 조금은 남겨요"
                : "껍질은 노릇, 기름은 알맞게 뺐어요";
            Grade(score, note);
        }

        public override (int, string) Timeout()
        {
            S.FatLeft = 1 - drained;
            Commit();
            return (phase == Phase.Drain ? 60 : phase == Phase.Side ? 40 : 15, "껍질 노릇 → 뒤집어 겉면 → 기름 일부 따르기");
        }

        public override void Skip()
        {
            S.SkinSear = .95f;
            S.SideSear = .9f;
            S.FatLeft = .45f;
        }

        public override string Measure() =>
            $"껍질 {(skin > 1.05f ? "진하게" : skin >= .75f ? "노릇" : "덜 구움")} · 겉면 {(side > 1.05f ? "진하게" : side >= .7f ? "노릇" : "덜 구움")} · 기름 {Mathf.RoundToInt(drained * 100)}% 뺌";

        public override void Gauges(List<Gauge> list)
        {
            switch (phase)
            {
                case Phase.Skin:
                    list.Add(Zone("껍질 굽기", skin, 1.6f, .75f, 1.05f, skin > 1.05f ? "타요" : skin >= .75f ? "노릇!" : "굽는 중", "노릇한 껍질"));
                    break;
                case Phase.Side:
                    list.Add(Zone("겉면 굽기", side, 1.6f, .7f, 1.05f, side > 1.05f ? "타요" : side >= .7f ? "노릇!" : "굽는 중", "노릇한 겉면"));
                    break;
                default:
                    list.Add(Zone("기름 빼기", drained, 1, .4f, .7f, $"{Mathf.RoundToInt(drained * 100)}%", "일부만"));
                    break;
            }
        }

        public override Callout? Shout =>
            Done ? (Callout?)null
            : phase == Phase.Skin ? skin > 1.05f ? new Callout("껍질이 타요!", "#ff9a7a") : skin >= .75f ? new Callout("뒤집을 때!", "#a8dcb0") : (Callout?)null
            : phase == Phase.Side ? side > 1.05f ? new Callout("타기 직전!", "#ff9a7a") : side >= .7f ? new Callout("노릇노릇!", "#a8dcb0") : (Callout?)null
            : drained >= .4f && drained <= .7f ? new Callout("이만큼만!", "#a8dcb0")
            : (Callout?)null;

        public override void Art(PixelCanvas a)
        {
            Stove.Draw(a, K.Time);
            float pool = fat * (1 - drained);
            if (pool > 0)
            {
                a.Ellipse(Pc.x - tilt * 4, Pc.y + 2, 30 + 30 * pool, 18 + 18 * pool, Rgba(206, 140, 44, .5f + .2f * pool));
                for (int i = 0; i < 14; i++)
                {
                    float gx = Pc.x - 50 + Hash(i, 91) * 100, gy = Pc.y - 26 + Hash(i, 93) * 50;
                    if (Sq((gx - Pc.x) / (30 + 30 * pool)) + Sq((gy - Pc.y) / (18 + 18 * pool)) < 1)
                        a.FillRect(Mathf.Round(gx), Mathf.Round(gy), 2 + Mathf.Round(Hash(i, 95) * 3), 1, Rgba(255, 230, 150, .5f));
                }
            }
            bool skinUp = phase != Phase.Skin && flipAnim <= .2f;
            PorkLook look = S.Look;
            look.BraiseSkin = look.BraiseMeat = 0;
            look.Gloss = pool * .4f;
            for (int i = 0; i < 4; i++)
            {
                DongpoArt.Size(S.Widths[i], Ppcm, out float w, out float d, out float h);
                float hop = flipAnim > 0 ? Mathf.Sin(flipAnim / .4f * Mathf.PI) * 10 : 0;
                float squash = flipAnim > 0 ? Mathf.Abs(Mathf.Cos(flipAnim / .4f * Mathf.PI)) * .8f + .2f : 1;
                DongpoArt.Block(a, Pc.x + Spots[i].x - tilt * 3, Pc.y + Spots[i].y - h * .5f - hop, w, d * squash, h, look, skinUp, i * 13 + 3);
            }

            // The small bowl the fat is poured into.
            a.Blit(FriedRiceArt.EmptyBowl, Cup.x - 23, Cup.y - 20);
            if (drained > 0)
                a.Ellipse(Cup.x, Cup.y - 8, 14 * Mathf.Sqrt(drained), 3.5f * Mathf.Sqrt(drained), Hex("#e2b44c"));
        }

        public override void ArtTop(PixelCanvas a)
        {
            if (Done)
                return;
            if (phase == Phase.Drain && drained < .4f)
                a.Blit(KitchenArt.ArrowDown, Cup.x - 3, Cup.y - 44 + Bob(6, 2));
            else if (phase == Phase.Skin && skin >= .65f || phase == Phase.Side && side >= .6f)
                a.Blit(KitchenArt.ArrowDown, Pc.x - 3, Pc.y - 64 + Bob(6, 2));
        }
    }

    // ====================================================================== 5. 냄비에 고기·대파·생강·팔각
    internal sealed class PotItemsGame : DongpoGame, IFlowConfirm
    {
        private enum Phase { Meat, Scallion, Ginger, Anise }
        // Keep the source food, arrow and its drag target below the right-hand gauge.
        private static readonly Vector2 MeatAt = new Vector2(269, 101), ScallionAt = new Vector2(270, 134), GingerAt = new Vector2(232, 144),
            AniseAt = new Vector2(301, 141);
        private Phase phase = Phase.Meat;
        private int meat;
        private float ginger, idle, window = 2.8f, fly, endIn = -1;
        private bool scallion, anise, holding;
        private Vector2 flyFrom, flyTo;

        public PotItemsGame(KitchenContext k, DongpoState s) : base(k, s)
        {
            S.MeatIn = 0;
            S.Scallion = false;
            S.Ginger = 0;
            S.Anise = false;
        }

        public override void Update(float dt, bool active)
        {
            fly = Mathf.Max(0, fly - dt);
            if (!active || Done)
                return;
            idle += dt;
            if (phase == Phase.Ginger && ginger >= 20 && fly <= 0)
            {
                phase = Phase.Anise;
                idle = 0;
            }

            if (phase == Phase.Anise && !anise)
            {
                // Optional ingredient waits for an explicit choice, not inactivity.
            }

            if (endIn >= 0)
            {
                endIn -= dt;
                if (endIn < 0)
                    End();
            }
        }

        public bool CanConfirm => !Done && phase == Phase.Anise && endIn < 0;
        public string ConfirmLabel => "선택 재료 없이 다음";
        public void ConfirmFlow() { if(CanConfirm) End(); }

        public override void Down(Vector2 p)
        {
            if (Done)
                return;
            holding = phase == Phase.Meat && Near(p, MeatAt.x, MeatAt.y, 30, 22) || phase == Phase.Scallion && Near(p, ScallionAt.x, ScallionAt.y, 30, 16)
                || phase == Phase.Ginger && Near(p, GingerAt.x, GingerAt.y, 18, 14) || phase == Phase.Anise && Near(p, AniseAt.x, AniseAt.y, 14, 14);
            if (holding && (phase == Phase.Ginger || phase == Phase.Anise))
            {
                holding = false;
                Submit();
            }
        }

        public override void Up(Vector2 p)
        {
            if (holding && Near(p, PotC.x, PotC.y, 72, 48))
                Submit();
            holding = false;
        }

        public override void Submit()
        {
            if (Done || endIn >= 0)
                return;
            idle = 0;
            switch (phase)
            {
                case Phase.Meat:
                    Fly(MeatAt, PotC + DongpoArt.PotSpots[meat]);
                    meat++;
                    S.MeatIn = meat;
                    K.Play(Sfx.Plop);
                    if (meat >= 4)
                        phase = Phase.Scallion;
                    break;
                case Phase.Scallion:
                    Fly(ScallionAt, PotC);
                    scallion = true;
                    S.Scallion = true;
                    K.Play(Sfx.Plop);
                    phase = Phase.Ginger;
                    break;
                case Phase.Ginger:
                    if (ginger >= 40)
                        return;
                    ginger += 5;
                    S.Ginger = ginger;
                    Fly(GingerAt, PotC + new Vector2((R - .5f) * 40, (R - .5f) * 20));
                    K.Play(Sfx.Tap);
                    break;
                case Phase.Anise:
                    anise = true;
                    S.Anise = true;
                    Fly(AniseAt, PotC + new Vector2(6, 2));
                    K.Play(Sfx.Tap);
                    endIn = .7f;
                    break;
            }

            Commit();
        }

        private void Fly(Vector2 from, Vector2 to)
        {
            flyFrom = from;
            flyTo = to;
            fly = .35f;
        }

        private void End()
        {
            int gingerScore = Band(ginger, 15, 25, 10, 30, 72, 45);
            int score = meat < 4 || !scallion ? 40 : gingerScore;
            string note = meat < 4 ? "고기를 다 넣지 않았어요" : !scallion ? "대파가 빠졌어요"
                : gingerScore < 100 ? ginger < 15 ? "생강이 모자라요. 20g이면 잡내가 잡혀요" : "생강이 너무 많아요. 매운맛이 올라와요"
                : anise ? "팔각까지 넣어 향이 깊어질 거예요" : "고기와 향채를 다 넣었어요";
            Grade(score, note);
        }

        public override (int, string) Timeout()
        {
            S.MeatIn = meat;
            Commit();
            return (meat < 4 ? 20 : !scallion ? 40 : 55, "고기 → 대파 → 생강 20g 순서로 넣어요");
        }

        public override void Skip()
        {
            S.MeatIn = 4;
            S.Scallion = true;
            S.Ginger = 20;
            S.Anise = true;
        }

        public override string Measure() => $"고기 {meat}/4 · 대파 {(scallion ? "1대" : "-")} · 생강 {ginger:0}g · 팔각 {(anise ? "1개" : "없음")}";

        public override void Gauges(List<Gauge> list)
        {
            switch (phase)
            {
                case Phase.Ginger:
                    list.Add(Zone("생강", ginger, 40, 20, 25, $"{ginger:0}g", "20g"));
                    break;
                case Phase.Anise:
                    list.Add(Plain("팔각 (선택)", Mathf.Clamp01(window / 2.8f), anise ? "넣었어요" : "넣으려면 누르기"));
                    break;
                default:
                    list.Add(Plain("재료 넣기", (meat + (scallion ? 1 : 0)) / 5f, $"고기 {meat}/4 · 대파 {(scallion ? 1 : 0)}/1"));
                    break;
            }
        }

        public override Callout? Shout =>
            Done ? (Callout?)null
            : phase == Phase.Anise && !anise ? new Callout("팔각은 선택!", "#f2dfa0", 32)
            : phase == Phase.Ginger && ginger >= 15 && ginger <= 25 ? new Callout("20g!", "#a8dcb0")
            : (Callout?)null;

        public override void Art(PixelCanvas a)
        {
            PotContents(a, 0, default, 0, 0, meat, 0, scallion, ginger, anise);
            // Waiting on the counter: the seared blocks, 대파 1대 cut in three, a knob of 생강 and one 팔각.
            if (meat < 4)
            {
                a.Blit(UdonArt.SmallPlate, MeatAt.x - UdonArt.SmallPlate.W / 2f, MeatAt.y - UdonArt.SmallPlate.H / 2f + 4);
                for (int i = meat; i < 4; i++)
                {
                    DongpoArt.Size(S.Widths[i], 3, out float w, out float d, out float h);
                    DongpoArt.Block(a, MeatAt.x - 9 + (i % 2) * 17, MeatAt.y - 4 + (i / 2) * 8, w, d, h, S.Look, true, i * 13 + 3);
                }
            }

            if (!scallion)
                for (int i = 0; i < 3; i++)
                    a.Blit(UdonArt.Piece(22, 0, .2f + i * .3f), ScallionAt.x - 13, ScallionAt.y - 8 + i * 6);
            a.Blit(DongpoArt.GingerKnob, GingerAt.x - 13, GingerAt.y - 9);
            if (!anise)
                a.Blit(DongpoArt.Anise, AniseAt.x - 7, AniseAt.y - 6);

            if (fly > 0)
            {
                float t = 1 - fly / .35f;
                Vector2 p = Vector2.Lerp(flyFrom, flyTo, t) - new Vector2(0, Mathf.Sin(t * Mathf.PI) * 18);
                a.Ellipse(p.x, p.y, 5, 3, Hex(phase == Phase.Ginger ? "#f0dc9a" : "#c98f5a"));
            }
        }

        public override void ArtTop(PixelCanvas a)
        {
            if (Done)
                return;
            Vector2 at = phase == Phase.Meat ? MeatAt : phase == Phase.Scallion ? ScallionAt : phase == Phase.Ginger ? GingerAt : AniseAt;
            if (phase != Phase.Anise || !anise)
                a.Blit(KitchenArt.ArrowDown, at.x - 3, at.y - 34 + Bob(6, 2));
        }
    }

    // ====================================================================== 6. 진간장·노추·설탕·맛술·물
    internal sealed class SeasonPotGame : DongpoGame
    {
        private struct Item
        {
            public string Name, Unit;
            public float Per, Low, High, Max, Target;
        }

        private static readonly Item[] Items =
        {
            new Item { Name = "진간장", Unit = "큰술", Per = 1, Low = 4.5f, High = 5.5f, Max = 9, Target = 5 },
            new Item { Name = "노추", Unit = "큰술", Per = 1, Low = .8f, High = 1.2f, Max = 3, Target = 1 },
            new Item { Name = "설탕", Unit = "큰술", Per = 1, Low = 2.5f, High = 3.5f, Max = 6, Target = 3 },
            new Item { Name = "맛술", Unit = "큰술", Per = 1, Low = 2.5f, High = 3.5f, Max = 6, Target = 3 },
            new Item { Name = "물", Unit = "ml", Per = 100, Low = 450, High = 550, Max = 900, Target = 500 },
        };

        private static readonly Vector2 Shelf = new Vector2(276, 70);
        private readonly float[] amounts = new float[Items.Length];
        private readonly int[] scores = new int[Items.Length];
        private int at;
        private float idle, tip, pourHold;
        private bool holding;

        public SeasonPotGame(KitchenContext k, DongpoState s) : base(k, s)
        {
            S.Soy = S.DarkSoy = S.Sugar = S.Mirin = S.Water = 0;
        }

        private Item Cur => Items[Mathf.Min(at, Items.Length - 1)];

        public override void Update(float dt, bool active)
        {
            tip = Mathf.Max(0, tip - dt * 3);
            if (!active || Done || at >= Items.Length)
                return;
            idle += dt;
            if (holding && at == 4)
            {
                // Holding the jug pours water steadily.
                pourHold += dt;
                Add(dt * 160);
            }

            if (amounts[at] >= Cur.Low - .01f && !holding)
                Next();
        }

        private void Add(float amount)
        {
            if (at >= Items.Length)
                return;
            amounts[at] = Mathf.Min(Cur.Max, amounts[at] + amount);
            Sync();
            tip = 1;
            idle = 0;
            Color32 col = at == 0 ? FriedRiceArt.Soy[2] : at == 1 ? Hex("#140806") : at == 2 ? Hex("#f4f0ea") : at == 3 ? Hex("#d9bb6a") : UdonArt.WaterR[4];
            for (int i = 0; i < (at == 4 ? 2 : 5); i++)
                K.Parts.Emit(PotC.x + 26 + (R - .5f) * 3, PotC.y - 26, (R - .5f) * 6, 30, col, .4f, 200, 1, DongpoArt.LiquidTop(S.Liquid) - 2, true);
        }

        private void Sync()
        {
            S.Soy = amounts[0] * 15;
            S.DarkSoy = amounts[1] * 15;
            S.Sugar = amounts[2];
            S.Mirin = amounts[3] * 15;
            S.Water = amounts[4];
            Commit();
        }

        private void Next()
        {
            scores[at] = Band(amounts[at], Cur.Low, Cur.High, Cur.Low - Cur.Per * (at == 4 ? 1.5f : 1), Cur.High + Cur.Per * (at == 4 ? 1.5f : 1), 70, 40);
            at++;
            idle = 0;
            K.Play(Sfx.Tick);
            if (at >= Items.Length)
                End();
        }

        public override void Down(Vector2 p)
        {
            if (Done || at >= Items.Length)
                return;
            if (at == 4)
                holding = true;
            else
                Submit();
        }

        public override void Up(Vector2 p) => holding = false;

        public override void Submit()
        {
            if (Done || at >= Items.Length)
                return;
            Add(Cur.Per);
            K.Play(at == 2 ? Sfx.Salt : Sfx.Pour);
        }

        private void End()
        {
            int score = (scores[0] * 3 + scores[1] * 2 + scores[2] * 2 + scores[3] * 2 + scores[4] * 3) / 12;
            string[] tips =
            {
                "진간장은 5큰술이에요", "노추는 1큰술이면 색이 충분해요", "설탕은 3큰술이에요", "맛술은 3큰술이에요", "물은 500ml예요"
            };
            string note = "양념 비율이 원문 그대로예요";
            for (int i = 0; i < scores.Length; i++)
                if (scores[i] < 100)
                {
                    note = tips[i];
                    break;
                }

            Grade(score, note);
        }

        public override (int, string) Timeout()
        {
            // Fill in what was never added, so the pot can still braise.
            for (int i = at; i < Items.Length; i++)
                if (amounts[i] <= 0)
                    amounts[i] = Items[i].Target * .6f;
            Sync();
            return (15 + at * 10, "한 번 누를 때 1큰술(물은 100ml), 원문 양에 맞춰요");
        }

        public override void Skip()
        {
            S.Soy = 75;
            S.DarkSoy = 15;
            S.Sugar = 3;
            S.Mirin = 45;
            S.Water = 500;
        }

        public override string Measure() =>
            $"진간장 {amounts[0]:0.#} · 노추 {amounts[1]:0.#} · 설탕 {amounts[2]:0.#} · 맛술 {amounts[3]:0.#}큰술 · 물 {amounts[4]:0}ml";

        public override void Gauges(List<Gauge> list)
        {
            if (at >= Items.Length)
                return;
            string text = at == 4 ? $"{amounts[at]:0}ml" : $"{amounts[at]:0.#}큰술";
            list.Add(Zone(Cur.Name, amounts[at], Cur.Max, Cur.Low, Cur.High, text, at == 4 ? "500ml" : $"{Cur.Target:0}큰술"));
        }

        public override Callout? Shout =>
            Done || at >= Items.Length ? (Callout?)null
            : amounts[at] > Cur.High ? new Callout("너무 많아요!", "#ff9a7a")
            : amounts[at] >= Cur.Low ? new Callout($"{Cur.Name} 딱 좋아요!", "#a8dcb0", 32)
            : (Callout?)null;

        public override void Art(PixelCanvas a)
        {
            PotContents(a, S.Liquid, DongpoArt.SauceColor(S.Soy, S.DarkSoy, 0), 0, 0, 4, Mathf.Clamp01(S.Liquid / 650f) * .7f, S.Scallion, S.Ginger, S.Anise);
            // The bottles and the sugar bowl lined up on the right; the one in use is lifted over the pot.
            PixelSprite[] bottles = { EggFriedRiceArt.SoyBottle, DongpoArt.DarkSoy, null, DongpoArt.Mirin, UdonArt.WaterBottle };
            for (int i = 0; i < Items.Length; i++)
            {
                if (i == at && i != 2)
                    continue;
                float x = 246 + (i % 3) * 26, y = i < 3 ? 66 : 128;
                if (i == 2)
                    a.Blit(DongpoArt.SugarBowl, x - 23, y - 8);
                else if (bottles[i] != null)
                    a.Blit(bottles[i], x - bottles[i].W / 2f, y - bottles[i].H + 20, i < at ? .55f : 1);
            }
        }

        public override void ArtTop(PixelCanvas a)
        {
            if (Done || at >= Items.Length)
                return;
            Vector2 spoon = new Vector2(PotC.x + 22, PotC.y - 30 + Bob(3, 1));
            if (at == 4)
            {
                // The water bottle tipped over the pot.
                PixelSprite b = UdonArt.WaterBottle;
                a.BlitRotated(b, PotC.x + 44, PotC.y - 44, holding || tip > 0 ? -1.9f : -1.2f, -b.W / 2f, -b.H / 2f);
                if (holding || tip > 0)
                    a.FillRect(PotC.x + 26, PotC.y - 30, 2, DongpoArt.LiquidTop(S.Liquid) - (PotC.y - 30), UdonArt.WaterR[4], .8f);
                return;
            }

            PixelSprite bottle = at == 0 ? EggFriedRiceArt.SoyBottle : at == 1 ? DongpoArt.DarkSoy : at == 3 ? DongpoArt.Mirin : null;
            if (bottle != null)
                a.BlitRotated(bottle, spoon.x + 26, spoon.y - 22, tip > .3f ? -1.4f : -.5f, -bottle.W / 2f, -bottle.H / 2f);
            Color32 fill = at == 0 ? FriedRiceArt.Soy[2] : at == 1 ? Hex("#140806") : Hex("#d9bb6a");
            DongpoArt.Spoon(a, spoon.x, spoon.y, fill, tip, at == 2);
        }
    }

    // ====================================================================== 7. 끓으면 약불 · 뚜껑 · 1시간 · 뒤집기
    internal sealed class BraiseGame : DongpoGame
    {
        private enum Phase { Boil, Simmer }
        private const float MinPerSec = 6, FlipLow = .7f, FlipHigh = 1f, Sub = .025f, Top = .006f;
        private Phase phase = Phase.Boil;
        private float boil = .3f, minutes, gained, flipAnim, lidAnim, sound, overflow;
        private int boilScore = 100, early;
        private readonly List<float> flipGains = new List<float>();

        public BraiseGame(KitchenContext k, DongpoState s) : base(k, s)
        {
            S.Minutes = 0;
            S.Flips = 0;
            S.BraiseSkin = 0;
            S.BraiseMeat = 0;
            S.BoilOver = 0;
            S.LowHeat = false;
            S.SkinUp = true;
        }

        private bool FlipsDone => S.Flips >= 2 || minutes >= 62;

        public override void Update(float dt, bool active)
        {
            sound -= dt;
            flipAnim = Mathf.Max(0, flipAnim - dt);
            lidAnim = Mathf.Max(0, lidAnim - dt);
            UdonArt.Steam(K, dt, phase == Phase.Boil ? boil * .7f : .25f);
            if (!active || Done)
                return;
            if (phase == Phase.Boil)
            {
                boil += dt / 3.4f;
                if (boil > 1.2f)
                {
                    // Left on high, it foams up over the rim.
                    overflow += dt * 40;
                    S.BoilOver = overflow;
                    if (R < dt * 20)
                        K.Parts.Emit(PotC.x + (R - .5f) * 120, PotC.y - 30, (R - .5f) * 20, 10, Hex("#b08a5a"), .6f, 120, 1, PotC.y + 30, true);
                }

                if (sound <= 0 && boil > .9f)
                {
                    K.Play(Sfx.Stir);
                    sound = .8f;
                }
                return;
            }

            if (phase != Phase.Simmer)
                return;
            float m = dt * MinPerSec;
            minutes += m;
            S.Minutes = minutes;
            // The side under the liquid takes the colour; the side out of it only a little.
            if (S.SkinUp)
            {
                S.BraiseMeat = Mathf.Min(1.3f, S.BraiseMeat + m * Sub);
                S.BraiseSkin = Mathf.Min(1.3f, S.BraiseSkin + m * Top);
            }
            else
            {
                S.BraiseSkin = Mathf.Min(1.3f, S.BraiseSkin + m * Sub);
                S.BraiseMeat = Mathf.Min(1.3f, S.BraiseMeat + m * Top);
            }

            gained += m * (Sub - Top);
            // A little liquid steams away even under the lid.
            S.Water = Mathf.Max(80, S.Water - m * .9f);
            if (minutes > 110)
                End();
        }

        private float FlipValue => gained / .6f;

        public override void Down(Vector2 p)
        {
            if (Near(p, PotC.x, PotC.y, 76, 54))
                Submit();
        }

        public override void Submit()
        {
            if (Done || flipAnim > 0 || lidAnim > 0)
                return;
            if (phase == Phase.Boil)
            {
                boilScore = Band(boil, .95f, 1.18f, .75f, 1.4f, 70, 40);
                S.LowHeat = true;
                phase = Phase.Simmer;
                lidAnim = .5f;
                K.Play(Sfx.Tap);
                return;
            }

            if (!FlipsDone)
            {
                flipGains.Add(FlipValue);
                S.Flips++;
                S.SkinUp = !S.SkinUp;
                gained = 0;
                flipAnim = .6f;
                K.Play(Sfx.Flip);
                Commit();
                return;
            }

            if (minutes < 55)
            {
                early++;
                K.Play(Sfx.Bad);
                return;
            }

            End();
        }

        private void End()
        {
            int flipScore = 100;
            foreach (float g in flipGains)
                flipScore = Mathf.Min(flipScore, Band(g, FlipLow - .1f, FlipHigh + .25f, .35f, 1.7f, 75, 50));
            if (S.Flips < 2)
                flipScore = S.Flips == 1 ? 60 : 35;
            int timeScore = Band(minutes, 60, 85, 50, 100, 72, 40);
            float even = Mathf.Abs(S.BraiseSkin - S.BraiseMeat);
            int score = (boilScore * 2 + flipScore * 3 + timeScore * 3) / 8 - early * 8 - (overflow > 30 ? 10 : 0);
            score = Mathf.Clamp(score, 0, 100);
            string note = boilScore < 100 ? boil < .95f ? "아직 끓기 전에 불을 줄였어요" : "끓어 넘친 뒤에 불을 줄였어요. 소스가 줄었어요"
                : flipScore < 100 ? S.Flips < 2 ? "중간에 두 번은 뒤집어야 색이 고르게 배요" : "뒤집는 때가 너무 이르거나 늦었어요"
                : timeScore < 100 ? minutes < 60 ? "1시간은 졸여야 부드러워져요" : "너무 오래 졸여 소스가 많이 줄었어요"
                : even > .4f ? "한쪽만 색이 진해요" : "1시간 동안 약불로 뭉근하게, 색도 고르게 뱄어요";
            Grade(score, note);
        }

        public override (int, string) Timeout()
        {
            if (phase == Phase.Boil)
            {
                S.Minutes = 30;
                S.BraiseSkin = S.BraiseMeat = .4f;
            }

            Commit();
            return (phase == Phase.Boil ? 10 : 40 + Mathf.Min(30, (int)minutes / 3), "끓으면 약불로 줄이고, 색이 배면 뒤집고, 1시간이 넘으면 눌러요");
        }

        public override void Skip()
        {
            S.Minutes = 66;
            S.Flips = 2;
            S.BraiseSkin = .95f;
            S.BraiseMeat = 1;
            S.LowHeat = true;
            S.SkinUp = true;
        }

        public override string Measure() =>
            phase == Phase.Boil ? "강불로 끓이는 중" : $"약불 {minutes:0}분 · 뒤집기 {S.Flips}번 · 껍질 색 {S.BraiseSkin:0.0} / 살 색 {S.BraiseMeat:0.0}";

        public override void Gauges(List<Gauge> list)
        {
            if (phase == Phase.Boil)
                list.Add(Zone("끓기", boil, 1.6f, .95f, 1.18f, boil > 1.18f ? "넘쳐요!" : boil >= .95f ? "끓기 시작!" : "데우는 중", "끓으면 약불"));
            else if (!FlipsDone)
                list.Add(Zone($"뒤집기 {S.Flips + 1}/2 · 잠긴 쪽 색", FlipValue, 1.6f, FlipLow, FlipHigh,
                    FlipValue >= FlipLow ? "색이 뱄어요" : "배는 중", "뒤집을 때"));
            else
                list.Add(Zone("졸인 시간", minutes, 110, 60, 85, $"{minutes:0}분", "1시간 이상"));
        }

        public override Callout? Shout =>
            Done ? (Callout?)null
            : phase == Phase.Boil ? boil > 1.18f ? new Callout("넘쳐요!", "#ff9a7a") : boil >= .95f ? new Callout("끓어요! 약불로", "#a8dcb0", 32) : (Callout?)null
            : !FlipsDone ? FlipValue >= FlipLow ? new Callout("뒤집을 때!", "#a8dcb0") : (Callout?)null
            : minutes >= 60 && minutes <= 85 ? new Callout("1시간 넘었어요!", "#a8dcb0", 32)
            : (Callout?)null;

        public override void Art(PixelCanvas a)
        {
            DongpoArt.Flames(a, K.Time, phase == Phase.Boil ? 1 : .35f);
            float boilLook = phase == Phase.Boil ? Mathf.Clamp01((boil - .6f) / .5f) : .35f;
            float lift = flipAnim > 0 ? Mathf.Sin(flipAnim / .6f * Mathf.PI) * 8 : 0;
            float flip = flipAnim > 0 ? 1 - flipAnim / .6f : 0;
            PotContents(a, S.Liquid, DongpoArt.SauceColor(S.Soy, S.DarkSoy, minutes / 300f), minutes / 300f, boilLook, 4, .55f, S.Scallion, S.Ginger, S.Anise,
                S.Impure * .5f + S.Scum * .4f, -1, lift, flip);
            if (overflow > 0)
                for (int i = 0; i < Mathf.Min(14, overflow / 4); i++)
                    a.Ellipse(PotC.x - 60 + Hash(i, 3) * 120, PotC.y - 24 + Hash(i, 5) * 8, 3, 2, Hex("#c8a878"));
        }

        public override void ArtTop(PixelCanvas a)
        {
            bool lidOn = phase == Phase.Simmer;
            if (lidOn)
            {
                float drop = lidAnim > 0 ? lidAnim / .5f * 30 : 0;
                float raised = flipAnim > 0 ? Mathf.Sin(flipAnim / .6f * Mathf.PI) * 26 : 0;
                float rattle = Mathf.Round(Mathf.Sin(K.Time * 30) * .5f);
                DongpoArt.Lid(a, drop + raised + rattle * 0, raised > 0 ? .6f : 0, .4f + Mathf.Min(.6f, minutes / 60), K.Time);
            }

            if (Done)
                return;
            if (phase == Phase.Boil && boil >= .85f || phase == Phase.Simmer && (!FlipsDone && FlipValue >= .6f || FlipsDone && minutes >= 58))
                a.Blit(KitchenArt.ArrowDown, PotC.x - 3, PotC.y - 76 + Bob(6, 2));
        }
    }

    // ====================================================================== 8. 뚜껑 열고 걸쭉하게 졸이기
    internal sealed class ReduceGame : DongpoGame
    {
        private enum Phase { Baste, Finish }
        private const float Low = .8f, High = 1.02f;
        private Phase phase = Phase.Baste;
        private float thick, idle, spoonAnim, startMl, sound;
        private int bastes, target;

        public ReduceGame(KitchenContext k, DongpoState s) : base(k, s)
        {
            thick = .3f;
            S.Thick = thick;
            S.Gloss = 0;
            S.Char = 0;
            startMl = Mathf.Max(200, S.Liquid);
        }

        private float Ml => Mathf.Max(70, startMl * (1 - .78f * Mathf.Clamp01(thick / 1.1f)));

        public override void Update(float dt, bool active)
        {
            spoonAnim = Mathf.Max(0, spoonAnim - dt);
            sound -= dt;
            if (!active || Done)
                return;
            thick += dt / 8.5f;
            S.Thick = thick;
            if (thick > 1.15f)
                S.Char = Mathf.Min(1, (thick - 1.15f) * 2);
            Smoke(dt, .3f + Mathf.Max(0, thick - 1.1f) * 4, thick > 1.15f);
            if (sound <= 0)
            {
                K.Play(Sfx.Sizzle);
                sound = 1.4f;
            }

            if (phase == Phase.Baste)
            {
                idle += dt;
                if (bastes >= 5)
                    phase = Phase.Finish;
            }

            if (thick > 1.45f)
                End();
        }

        public override void Down(Vector2 p)
        {
            if (Near(p, PotC.x, PotC.y, 72, 50))
                Submit();
        }

        public override void Submit()
        {
            if (Done)
                return;
            if (phase == Phase.Baste)
            {
                if (spoonAnim > 0)
                    return;
                bastes++;
                target = (target + 1) % 4;
                idle = 0;
                spoonAnim = .35f;
                S.Gloss = Mathf.Min(1, S.Gloss + .2f);
                K.Play(Sfx.Drip);
                Commit();
                return;
            }

            End();
        }

        private void End()
        {
            int basteScore = Band(bastes, 5, 8, 3, 11, 75, 45);
            int thickScore = Band(thick, Low, High, .65f, 1.2f, 70, 40);
            int score = (basteScore * 2 + thickScore * 3) / 5;
            string note = thickScore < 100 ? thick < Low ? "소스가 아직 묽어요. 숟가락에 코팅될 때까지 졸여요" : "너무 졸여 설탕이 눌었어요"
                : basteScore < 100 ? bastes < 5 ? "소스를 더 끼얹어야 윤기가 나요" : "끼얹기는 대여섯 번이면 충분해요"
                : "윤기 나는 걸쭉한 소스가 고기에 코팅됐어요";
            S.Thick = thick;
            Grade(score, note);
        }

        public override (int, string) Timeout()
        {
            S.Thick = thick;
            Commit();
            return (bastes >= 5 ? 50 : 30, "소스를 끼얹고, 걸쭉해지면 불을 꺼요");
        }

        public override void Skip()
        {
            S.Thick = .9f;
            S.Gloss = 1;
            S.Char = 0;
        }

        public override string Measure() => $"끼얹기 {bastes}번 · 소스 {(thick > High ? "눌음" : thick >= Low ? "걸쭉" : "묽음")}";

        public override void Gauges(List<Gauge> list)
        {
            if (phase == Phase.Baste)
                list.Add(Zone("소스 끼얹기", bastes, 12, 5, 8, $"{bastes}번", "5~8번"));
            else
                list.Add(Zone("소스 농도", thick, 1.5f, Low, High, thick > High ? "눌어요!" : thick >= Low ? "걸쭉, 윤기!" : "묽어요", "숟가락에 코팅"));
        }

        public override Callout? Shout =>
            Done ? (Callout?)null
            : thick > 1.1f ? new Callout("설탕이 눌어요!", "#ff9a7a")
            : phase == Phase.Finish && thick >= Low && thick <= High ? new Callout("불 끌 때!", "#a8dcb0")
            : (Callout?)null;

        public override void Art(PixelCanvas a)
        {
            DongpoArt.Flames(a, K.Time, .7f);
            PotContents(a, Ml, S.Sauce, Mathf.Clamp01(thick), .6f + thick * .3f, 4, Mathf.Clamp01(Ml / 650f) * .7f + .08f, S.Scallion, S.Ginger, S.Anise);
        }

        public override void ArtTop(PixelCanvas a)
        {
            // The ladle spooning glaze over one block.
            Vector2 spot = DongpoArt.PotSpots[target];
            float top = DongpoArt.LiquidTop(Ml);
            float lift = spoonAnim > 0 ? Mathf.Sin(spoonAnim / .35f * Mathf.PI) * 10 : 0;
            Vector2 at = new Vector2(PotC.x + spot.x + 6, top + spot.y - 18 - lift);
            DongpoArt.Spoon(a, at.x, at.y, S.Sauce, spoonAnim > 0 && spoonAnim < .18f ? 1 : 0);
            if (spoonAnim > 0 && spoonAnim < .18f)
                a.FillRect(at.x - 1, at.y + 2, 2, 10, S.Sauce, .85f);
            if (!Done && phase == Phase.Finish && thick >= Low * .9f)
                a.Blit(KitchenArt.ArrowDown, PotC.x - 3, PotC.y - 70 + Bob(6, 2));
        }
    }

    // ====================================================================== 9. 담고 삶은계란 곁들이기
    internal sealed class PlateDongpoGame : DongpoGame, IFlowConfirm
    {
        private enum Phase { Meat, Sauce, Egg }
        private static readonly Vector2 DishC = new Vector2(214, 106);
        private static readonly Vector2[] Spots = { new Vector2(-20, -6), new Vector2(10, -8), new Vector2(-14, 6), new Vector2(16, 4) };
        private const float Ppcm = 4f;
        private Phase phase = Phase.Meat;
        private int moved, spoons, eggs;
        private float idle, window = 2.8f, fly, endIn = -1;
        private readonly Vector2[] placed = new Vector2[4];
        private int miss;
        private bool holding;

        public PlateDongpoGame(KitchenContext k, DongpoState s) : base(k, s)
        {
            S.Plated = 0;
            S.PlateSauce = 0;
            S.EggHalves = 0;
        }

        private static Vector2 PotAt => new Vector2(70, 100);

        public override void Update(float dt, bool active)
        {
            fly = Mathf.Max(0, fly - dt);
            if (!active || Done)
                return;
            idle += dt;
            if (phase == Phase.Sauce && spoons >= 2 && fly <= 0)
            {
                phase = Phase.Egg;
                idle = 0;
            }

            if (phase == Phase.Egg && eggs == 0)
            {
                // Optional ingredient waits for an explicit choice, not inactivity.
            }

            if (endIn >= 0)
            {
                endIn -= dt;
                if (endIn < 0)
                    End();
            }
        }

        public bool CanConfirm => !Done && phase == Phase.Egg && endIn < 0;
        public string ConfirmLabel => "선택 재료 없이 다음";
        public void ConfirmFlow() { if(CanConfirm) End(); }

        public override void Down(Vector2 p)
        {
            if (Done)
                return;
            holding = phase == Phase.Meat && Near(p, PotAt.x, PotAt.y, 60, 40);
            if (!holding && phase != Phase.Meat)
                Submit();
        }

        public override void Up(Vector2 p)
        {
            if (!holding || Done)
                return;
            holding = false;
            bool onDish = Near(p, DishC.x, DishC.y, 50, 20);
            Place(onDish ? p - DishC : Spots[moved], !onDish);
        }

        public override void Submit()
        {
            if (Done || endIn >= 0)
                return;
            idle = 0;
            switch (phase)
            {
                case Phase.Meat:
                    Place(Spots[moved], false);
                    break;
                case Phase.Sauce:
                    if (spoons >= 6)
                        return;
                    spoons++;
                    S.PlateSauce = spoons;
                    K.Play(Sfx.Drip);
                    Commit();
                    break;
                case Phase.Egg:
                    eggs = 2;
                    S.EggHalves = 2;
                    K.Play(Sfx.Tap);
                    Commit();
                    endIn = .7f;
                    break;
            }
        }

        private void Place(Vector2 offset, bool missed)
        {
            if (moved >= 4)
                return;
            placed[moved] = offset;
            if (missed)
                miss++;
            moved++;
            S.Plated = moved;
            fly = .3f;
            K.Play(Sfx.Plop);
            Commit();
            if (moved >= 4)
                phase = Phase.Sauce;
        }

        private void End()
        {
            int sauceScore = Band(spoons, 2, 3, 1, 5, 75, 45);
            int score = moved < 4 ? 40 : Mathf.Max(0, sauceScore - miss * 6);
            string note = moved < 4 ? "고기를 다 옮기지 못했어요"
                : sauceScore < 100 ? spoons < 2 ? "소스를 조금 더 끼얹어요" : "소스가 너무 많아 접시가 넘쳐요"
                : eggs > 0 ? "삶은계란까지 곁들여 소스를 남김없이 먹겠어요" : "윤기 나는 동파육 완성!";
            Grade(score, note);
        }

        public override (int, string) Timeout()
        {
            S.Plated = 4;
            if (spoons == 0)
                S.PlateSauce = 1;
            Commit();
            return (moved < 4 ? 20 : 50, "고기 네 덩이를 옮기고 소스를 2~3숟갈 끼얹어요");
        }

        public override void Skip()
        {
            S.Plated = 4;
            S.PlateSauce = 3;
            S.EggHalves = 2;
        }

        public override string Measure() => $"고기 {moved}/4 · 소스 {spoons}숟갈 · 삶은계란 {(eggs > 0 ? "곁들임" : "없음")}";

        public override void Gauges(List<Gauge> list)
        {
            switch (phase)
            {
                case Phase.Meat:
                    list.Add(Plain("접시에 옮기기", moved / 4f, $"{moved}/4"));
                    break;
                case Phase.Sauce:
                    list.Add(Zone("소스 끼얹기", spoons, 6, 2, 3, $"{spoons}숟갈", "2~3숟갈"));
                    break;
                default:
                    list.Add(Plain("삶은계란 (선택)", Mathf.Clamp01(window / 2.8f), eggs > 0 ? "곁들였어요" : "곁들이려면 누르기"));
                    break;
            }
        }

        public override Callout? Shout =>
            Done ? (Callout?)null
            : phase == Phase.Egg && eggs == 0 ? new Callout("삶은계란은 선택!", "#f2dfa0", 32)
            : (Callout?)null;

        public override void Art(PixelCanvas a)
        {
            // The pot, moved to the counter, at the left edge.
            float pcx = PotAt.x - 40, top = PotAt.y + 10;
            a.Blit(UdonArt.PotSprite, pcx - 80, PotAt.y - 46);
            for (int y = (int)(top - 26); y < top + 26; y++)
            for (int x = 0; x < pcx + 54; x++)
            {
                float nx = (x + .5f - pcx) / 52f, ny = (y + .5f - top) / 26f;
                if (nx * nx + ny * ny <= 1)
                    a.Blend(x, y, DongpoArt.Shade(S.Sauce, .48f - nx * .1f - ny * .14f + (nx > -.5f && nx < 0 && ny < -.4f ? .2f : 0), x, y));
            }

            for (int i = moved; i < 4; i++)
            {
                DongpoArt.Size(S.Widths[i], PotPpcm, out float w, out float d, out float h);
                DongpoArt.Block(a, pcx + 4 + (i % 2) * 24, top - 8 + (i / 2) * 12 - h * .5f, w, d, h, S.Look, true, i * 13 + 3, h * .35f, S.Sauce);
            }

            PixelSprite dish = DongpoArt.Dish(false);
            a.Ellipse(DishC.x + 3, DishC.y + 18, 52, 9, Rgba(0, 0, 0, .3f));
            a.Blit(dish, DishC.x - dish.W / 2f, DishC.y - dish.H * .45f);
            if (spoons > 0)
                DongpoArt.Pool(a, DishC.x, DishC.y + 2, 24 + 7 * Mathf.Min(spoons, 4), 8 + 2 * Mathf.Min(spoons, 4), S.Sauce, S.Gloss);
            for (int i = 0; i < moved; i++)
            {
                DongpoArt.Size(S.Widths[i], Ppcm, out float w, out float d, out float h);
                float hop = i == moved - 1 && fly > 0 ? fly / .3f * 14 : 0;
                DongpoArt.Block(a, DishC.x + placed[i].x, DishC.y + placed[i].y - h * .5f - hop, w, d, h, S.Look, true, i * 13 + 3);
            }

            for (int i = 0; i < eggs; i++)
                DongpoArt.EggHalf(a, DishC.x + 34 - i * 9, DishC.y + 8 + i * 2, .85f, .6f, i);
        }

        public override void ArtTop(PixelCanvas a)
        {
            if (Done)
                return;
            if (phase == Phase.Meat)
                a.Blit(KitchenArt.ArrowRight, DishC.x - 70, DishC.y - 40 + Bob(6, 2));
            else if (phase == Phase.Sauce || phase == Phase.Egg && eggs == 0)
                a.Blit(KitchenArt.ArrowDown, DishC.x - 3, DishC.y - 44 + Bob(6, 2));
        }
    }
}
