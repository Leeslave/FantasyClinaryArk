using System.Collections.Generic;
using UnityEngine;
using static FantasyClinaryArk.Px;

namespace FantasyClinaryArk
{
    /// <summary>The shared minigames a recipe step can become.</summary>
    internal enum StepKind { Gather, Chop, Stir, Pour, Sear, Fry, Simmer, Wait, Season, Plate }

    /// <summary>One minigame of a recipe course: which game, on what, and the document's own words for it.</summary>
    internal sealed class StepPlan
    {
        public StepKind Kind;
        public string Name, Text, Verb;        public Food Food;           // the main ingredient the step works on
        public Food Liquid;         // what is poured (Pour)
        public float Amount;        // target amount for Pour / Season (0 = 적당량)
        public string Unit = "";
        public Wait Wait;
        public bool Flip, Stove, Cold;
        public int Number;          // first step number in the document's flow
        /// <summary>The document steps folded into this minigame, each with the kind it had on its own (for the audit).</summary>
        public List<(int Number, StepKind Kind, string Text)> Sources = new List<(int, StepKind, string)>();
    }

    internal abstract class RecipeGame : CookingGame
    {
        protected readonly RecipePlay Play;
        protected readonly StepPlan Plan;
        private float started = -1;

        protected RecipeGame(KitchenContext k, RecipePlay play, StepPlan plan) : base(k)
        {
            Play = play;
            Plan = plan;
        }

        protected Food[] Foods => Plan.Food != null ? new[] { Plan.Food } : Play.Main.ToArray();
        protected float Elapsed => started < 0 ? 0 : K.Time - started;

        protected void Track(bool active)
        {
            if (active && started < 0)
                started = K.Time;
        }

        protected void Finish(int score, string note, Sfx sound = Sfx.Ok)
        {
            if (Done)
                return;
            Done = true;
            Score = Mathf.Clamp(score, 0, 100);
            Note = note;
            K.Play(sound);
        }

        /// <summary>The word with 을/를 after it (실제 30분 이상을, 10분 정도를).</summary>
        protected static string WithObject(string word) => word + (ChopGame.HasBatchim(word) ? "을" : "를");

        protected static bool Near(Vector2 p, float x, float y, float rx, float ry) => Sq((p.x - x) / rx) + Sq((p.y - y) / ry) <= 1;

        protected static Gauge Zone(string label, float fill, string value, float low, float high, string zone)
        {
            Gauge gauge = Gauge.Meter(label, fill, value);
            gauge.Segmented = false;
            gauge.ZoneMin = low;
            gauge.ZoneMax = high;
            gauge.ZoneColor = Hex("#79b28c", .35f);
            gauge.ZoneLabel = zone;
            return gauge;
        }

        protected void Steam(float x, float y, float spread, float amount, bool cold = false)
        {
            if (R < amount)
                K.Parts.Emit(x + (R - .5f) * spread, y, (R - .5f) * 6, cold ? 10 + R * 6 : -14 - R * 8,
                    cold ? Rgba(200, 228, 255, .7f) : Rgba(235, 230, 220, .35f), 1.1f, cold ? 4 : -5, cold ? 1 : 2, float.NaN, false, true);
        }

        protected void ArrowAt(PixelCanvas a, float x, float y) => a.Blit(KitchenArt.ArrowDown, x - 3, y + Bob(6, 2));
    }

    // ====================================================================== 재료 준비
    internal sealed class GatherGame : RecipeGame
    {
        private const int Shown = 8;
        private readonly List<Food> foods;
        private readonly float[] flight;
        private int gathered;
        private float shout;
        public GatherGame(KitchenContext k, RecipePlay play, StepPlan plan) : base(k, play, plan)
        {
            foods = play.Ingredients.Count > 0 ? play.Ingredients.GetRange(0, Mathf.Min(Shown, play.Ingredients.Count))
                : new List<Food>(play.Main);
            flight = new float[foods.Count];
        }

        private static Vector2 Shelf(int i) => new Vector2(30 + i % 4 * 46, 36 + i / 4 * 42);
        private static Vector2 Tray(int i) => new Vector2(36 + i * 22, 128);

        public override void Update(float dt, bool active)
        {
            Track(active);
            shout = Mathf.Max(0, shout - dt);
            for (int i = 0; i < gathered; i++)
                flight[i] = Mathf.Min(1, flight[i] + dt * 3.5f);
        }

        public override void Down(Vector2 p)
        {
            for (int i = gathered; i < foods.Count; i++)
                if (Near(p, Shelf(i).x + 13, Shelf(i).y + 14, 20, 20))
                {
                    Take(i);
                    return;
                }
        }

        public override void Submit()
        {
            if (gathered < foods.Count)
                Take(gathered);
        }

        private void Take(int index)
        {
            if (Done)
                return;
            // Taking a later one first swaps it into the next slot so the tray fills left to right.
            (foods[gathered], foods[index]) = (foods[index], foods[gathered]);
            gathered++;
            shout = 1.2f;
            K.Play(Sfx.Plop);
            if (gathered == foods.Count)
                Finish(TimeScore(Elapsed, foods.Count * .9f, foods.Count * 2.4f), "재료를 모두 꺼냈어요.");
        }

        public override (int, string) Timeout() => (gathered * 80 / Mathf.Max(1, foods.Count), "선반의 재료를 눌러 쟁반에 모아요");
        public override void Skip() => gathered = foods.Count;
        public override string Measure() => $"재료 {Play.Ingredients.Count}가지 준비";

        public override void Gauges(List<Gauge> list) =>
            list.Add(Gauge.Meter("재료 준비", gathered / (float)Mathf.Max(1, foods.Count), $"{gathered} / {foods.Count}"));

        public override Callout? Shout => shout > 0 && gathered > 0 ? new Callout(Short(foods[gathered - 1].Label), "#FFEBC7", 30) : (Callout?)null;

        private static string Short(string label) => label.Length > 18 ? label.Substring(0, 17) + "…" : label;

        public override void Art(PixelCanvas a)
        {
            // Two shelf planks and a wooden tray.
            for (int r = 0; r < 2; r++)
            {
                a.FillRect(18, 64 + r * 42, 186, 4, KitchenArt.Out);
                a.FillRect(19, 64 + r * 42, 184, 3, KitchenArt.Wood[3]);
            }

            a.FillRect(24, 140, 186, 22, KitchenArt.Out);
            a.FillRect(25, 141, 184, 20, KitchenArt.Board[2]);
            a.FillRect(25, 141, 184, 2, KitchenArt.Board[4]);
            for (int i = gathered; i < foods.Count; i++)
                RecipeArt.Icon(a, Shelf(i).x, Shelf(i).y, foods[i], i);
            for (int i = 0; i < gathered; i++)
            {
                Vector2 from = Shelf(i), to = Tray(i);
                float t = flight[i], arc = Mathf.Sin(t * Mathf.PI) * 18;
                RecipeArt.Icon(a, Mathf.Round(Lerp(from.x, to.x, t)), Mathf.Round(Lerp(from.y, to.y, t) - arc), foods[i], i);
            }
        }

        public override void ArtTop(PixelCanvas a)
        {
            if (!Done && gathered < foods.Count)
                ArrowAt(a, Shelf(gathered).x + 13, Shelf(gathered).y - 12);
        }
    }

    // ====================================================================== 썰기 · 다지기 · 손질
    internal sealed class ChopGame : RecipeGame
    {
        private const int Length = 96;
        private const float X0 = 70, Y0 = 96;
        private enum Cut { Even, Chunky, Rounds, Fine }

        private readonly Cut style;
        private readonly int Target;
        private PixelSprite board;
        private int cuts;
        private float chop;

        public ChopGame(KitchenContext k, RecipePlay play, StepPlan plan) : base(k, play, plan)
        {
            // The recipe's own words decide how big the pieces are and how many cuts it takes.
            string t = plan.Text;
            style = FoodLook.Has(t, "원형", "동그랗", "동글", "둥글", "통썰", "링 모양") ? Cut.Rounds
                : FoodLook.Has(t, "큼직", "도톰", "두툼", "한입", "큼지막", "굵게", "크게") ? Cut.Chunky
                : FoodLook.Has(t, "다지", "다져", "잘게", "채 썰", "채썰", "채 썬", "곱게") ? Cut.Fine
                : Cut.Even;
            Target = style == Cut.Fine ? 14 : style == Cut.Even ? 10 : 6;
        }

        private float CutX => X0 + Length - cuts * (66f / Target);

        public override void Update(float dt, bool active)
        {
            Track(active);
            chop = Mathf.Max(0, chop - dt);
        }

        public override void Down(Vector2 p)
        {
            if (p.x > 40 && p.x < 250 && p.y > 40 && p.y < 160)
                Submit();
        }

        public override void Submit()
        {
            if (Done)
                return;
            chop = .12f;
            cuts++;
            K.Play(Sfx.Peel);
            Color32[] ramp = Foods[0].Ramp;
            for (int i = 0; i < 4; i++)
                K.Parts.Emit(CutX + (R - .5f) * 4, Y0 - 4, 10 + R * 40, -30 - R * 20, ramp[3 + (i & 1)], .5f, 220, 1, Y0 + 8 + R * 4, true);
            if (cuts == Target)
            {
                string how = style switch { Cut.Rounds => "도톰한 원형으로 ", Cut.Chunky => "큼직하게 ", Cut.Fine => "잘게 ", _ => "고르게 " };
                string done = Plan.Verb switch { "썰기" => "썰었어요.", "다지기" => "다졌어요.", "찢기" => "찢었어요.", _ => "손질했어요." };
                Finish(TimeScore(Elapsed, 5, 12), $"{Foods[0].Name}{Josa(Foods[0].Name)} {how}{done}");
            }
        }

        private static string Josa(string word) => HasBatchim(word) ? "을" : "를";

        internal static bool HasBatchim(string word)
        {
            if (string.IsNullOrEmpty(word))
                return false;
            char c = word[word.Length - 1];
            return c >= 0xAC00 && c <= 0xD7A3 && (c - 0xAC00) % 28 != 0;
        }

        public override (int, string) Timeout() => (cuts * 80 / Target, "도마를 톡톡 눌러 썰어 보세요");
        public override void Gauges(List<Gauge> list) => list.Add(Gauge.Meter(Plan.Verb ?? "썰기", cuts / (float)Target, $"{cuts} / {Target}"));
        public override string Measure() => $"{Foods[0].Name} · {cuts}번 {Plan.Verb ?? "썰기"}";

        public override void Art(PixelCanvas a)
        {
            board ??= KitchenArt.CuttingBoard(190, 92);
            a.Blit(board, 50, 50);
            Food food = Foods[0];
            float length = CutX - X0;
            if (length > 4)
            {
                a.FillRect(X0 - 1, Y0 - 9, length + 2, 18, KitchenArt.Out);
                for (int y = 0; y < 16; y++)
                for (int x = 0; x < Mathf.RoundToInt(length); x++)
                {
                    float v = (y - 7.5f) / 8f;
                    a.Blend(Mathf.RoundToInt(X0 + x), Mathf.RoundToInt(Y0 - 8 + y), Sh(food.Ramp, .72f - v * .35f - Mathf.Abs(v) * .2f, x, y));
                }

                // The cut face shows the paler inside.
                a.FillRect(CutX - 1, Y0 - 8, 1, 16, food.Ramp[5]);
            }

            if (style == Cut.Rounds)
            {
                // Thick round slices laid out face up: dark skin rim, pale flesh.
                Color32 flesh = Mix(food.Ramp[5], Hex("#efe6c8"), .55f);
                for (int i = 0; i < cuts; i++)
                {
                    float x = X0 + Length + 12 + (i % 3) * 19, y = Y0 - 12 + (i / 3) * 21;
                    a.Ellipse(x, y, 9, 9, KitchenArt.Out);
                    a.Ellipse(x, y, 8, 8, food.Ramp[1]);
                    a.Ellipse(x, y, 6.6f, 6.6f, flesh);
                    a.Ellipse(x - 1.5f, y - 1.5f, 3.4f, 3.4f, Mix(flesh, Hex("#ffffff"), .3f));
                    for (int s = 0; s < 5; s++)
                        a.FillRect(Mathf.Round(x - 3 + Hash(i, s) * 6), Mathf.Round(y - 3 + Hash(s, i + 9) * 6), 1, 1, Mix(flesh, food.Ramp[2], .45f));
                }
                return;
            }

            int count = style == Cut.Chunky ? cuts : cuts * (style == Cut.Fine ? 4 : 3);
            float size = style == Cut.Chunky ? 6.5f : style == Cut.Fine ? 1.6f : 2.6f;
            for (int i = 0; i < count; i++)
            {
                float x = Mathf.Round(X0 + Length + 6 + Hash(i, 5) * (18 + cuts * 2.4f));
                float y = Mathf.Round(Y0 - 8 + Hash(i, 13) * 18);
                RecipeArt.Blob(a, x, y, size, size * .85f, food.Ramp, i);
            }
        }

        public override void ArtTop(PixelCanvas a)
        {
            if (Done)
                return;
            a.Blit(UdonArt.Knife, CutX - 3, Y0 + (chop > 0 ? 6 : -8 + Bob(9, 2)) - 41);
            if (cuts == 0 && chop <= 0)
                ArrowAt(a, CutX - 3, Y0 - 64);
        }
    }

    // ====================================================================== 섞기 · 버무리기 · 반죽
    internal sealed class StirGame : RecipeGame
    {
        private const float Turns = 4, Cx = 140, Cy = 82;
        private float turned, lastAngle, sound;
        private bool stirring;
        public StirGame(KitchenContext k, RecipePlay play, StepPlan plan) : base(k, play, plan) { }

        public override void Update(float dt, bool active)
        {
            Track(active);
            sound -= dt;
        }

        public override void Down(Vector2 p)
        {
            if (!Near(p, Cx, Cy + 6, 90, 60))
                return;
            stirring = true;
            lastAngle = Mathf.Atan2((p.y - Cy) * 2.5f, p.x - Cx);
        }

        public override void Move(Vector2 p)
        {
            if (!stirring || Done)
                return;
            float angle = Mathf.Atan2((p.y - Cy) * 2.5f, p.x - Cx);
            float delta = Mathf.DeltaAngle(lastAngle * Mathf.Rad2Deg, angle * Mathf.Rad2Deg) * Mathf.Deg2Rad;
            lastAngle = angle;
            if (Mathf.Abs(delta) > 1.2f)
                return;
            Add(Mathf.Abs(delta) / (Mathf.PI * 2));
        }

        public override void Up(Vector2 p) => stirring = false;
        public override void Submit() => Add(.25f);

        private void Add(float turns)
        {
            if (Done)
                return;
            turned += turns;
            if (sound <= 0)
            {
                K.Play(Sfx.Stir);
                sound = .35f;
            }

            if (turned >= Turns)
                Finish(TimeScore(Elapsed, 5, 12), Plan.Verb == "반죽하기" ? "반죽이 고르게 뭉쳤어요." : "골고루 섞였어요.");
        }

        public override (int, string) Timeout() => (Mathf.RoundToInt(turned / Turns * 80), "그릇 안을 빙글빙글 저어 보세요");
        public override void Gauges(List<Gauge> list) => list.Add(Gauge.Meter(Plan.Verb ?? "섞기", turned / Turns, $"{Mathf.Min(Turns, turned):0.0} / {Turns:0}바퀴"));
        public override string Measure() => $"{Plan.Verb ?? "섞기"} · {Mathf.Min(Turns, turned):0.#}바퀴";

        public override void Art(PixelCanvas a)
        {
            RecipeArt.MixingBowl(a, Cx, Cy, out float rx, out float ry);
            Food[] foods = Play.Main.Count > 1 && Plan.Food == null ? Play.Main.ToArray() : new[] { Foods[0], Play.Main[Play.Main.Count - 1] };
            float mix = Mathf.Clamp01(turned / Turns), spin = turned * Mathf.PI * 2;
            Color32 blend = Mix(foods[0].Color, foods[foods.Length - 1].Color, .5f);
            for (int y = Mathf.FloorToInt(Cy + 1 - ry); y <= Cy + 1 + ry; y++)
            for (int x = Mathf.FloorToInt(Cx - rx); x <= Cx + rx; x++)
            {
                float u = (x + .5f - Cx) / rx, v = (y + .5f - Cy - 1) / ry, e = u * u + v * v;
                if (e > 1)
                    continue;
                float angle = Mathf.Atan2(v, u) + Mathf.Sqrt(e) * 3 - spin;
                int band = Mathf.FloorToInt((angle / (Mathf.PI * 2) + 10) * 6) % foods.Length;
                Color32 c = Mix(foods[band].Color, blend, mix * .85f);
                float light = .62f - u * .12f - v * .2f + (Hash(x, y) - .5f) * .12f;
                a.Blend(x, y, Sh(RecipeArt.RampOf(c), light, x, y));
            }
        }

        public override void ArtTop(PixelCanvas a)
        {
            Vector2 p = K.ShowTool ? Ptr : new Vector2(Cx + Mathf.Cos(K.Time * 3) * 30, Cy + Mathf.Sin(K.Time * 3) * 8);
            a.Blit(KitchenArt.Spoon, Mathf.Round(p.x - 6), Mathf.Round(p.y - 26));
        }
    }

    // ====================================================================== 붓기 · 두르기
    internal sealed class LiquidPourGame : RecipeGame
    {
        private readonly float target, capacity, low, high;
        private float amount, tilt, sound;
        private bool pouring, keyPour;
        public LiquidPourGame(KitchenContext k, RecipePlay play, StepPlan plan) : base(k, play, plan)
        {
            target = plan.Amount > 0 ? plan.Amount : 1;
            capacity = target * 1.6f;
            low = target * .85f;
            high = target * 1.15f;
        }

        private bool Flowing => (pouring || keyPour) && tilt > .85f;
        private float Cx => Plan.Stove ? Stove.Center.x : 140;
        private float Cy => Plan.Stove ? Stove.Center.y : 84;

        public override void Update(float dt, bool active)
        {
            Track(active);
            sound -= dt;
            tilt = Clamp(tilt + (pouring || keyPour ? dt * 3.5f : -dt * 3), 0, 1);
            if (!active || !Flowing || Done)
                return;
            amount = Mathf.Min(capacity, amount + capacity / 3.4f * dt);
            Mouth(out float mx, out float my, out _, out _, out _);
            Color32[] ramp = Plan.Liquid?.Ramp ?? Play.Main[0].Ramp;
            K.Parts.Emit(mx + (R - .5f), my, 0, 30, ramp[3 + (R < .5f ? 1 : 0)], .8f, 240, 1, Cy - 2 + R * 8, true);
            if (sound <= 0)
            {
                K.Play(Sfx.Pour);
                sound = .12f;
            }

            if (amount >= capacity)
                Stop();
        }

        private void Mouth(out float x, out float y, out float bx, out float by, out float r)
        {
            bx = Lerp(40, Cx - 40, tilt);
            by = Lerp(80, Cy - 58, tilt);
            r = Lerp(0, 2.1f, tilt);
            x = bx + Mathf.Sin(r) * 20;
            y = by - Mathf.Cos(r) * 20;
        }

        public override void Down(Vector2 p)
        {
            if (!Done)
                pouring = true;
        }

        public override void Up(Vector2 p)
        {
            if (pouring && amount > 0)
                Stop();
            pouring = false;
        }

        public override void Submit()
        {
            if (Done)
                return;
            if (!keyPour)
                keyPour = true;
            else
                Stop();
        }

        private void Stop()
        {
            pouring = keyPour = false;
            bool exact = amount >= low && amount <= high;
            bool close = amount >= target * .65f && amount <= target * 1.35f;
            Finish(exact ? 100 : close ? 72 : 40,
                exact ? "딱 맞게 부었어요." : amount < target ? "조금 모자라요. 조금 더 부어도 돼요." : "조금 많이 부었어요.",
                exact ? Sfx.Perfect : Sfx.Ok);
        }

        public override (int, string) Timeout() => (amount > 0 ? 50 : 20, "누르고 있으면 붓고, 초록 구간에서 손을 떼요");
        public override void Skip() => amount = target;

        private string Format(float v) => Plan.Amount <= 0 ? $"{v / target * 100:0}%" : Plan.Unit == "ml" || Plan.Unit == "g" ? $"{v:0}{Plan.Unit}" : $"{v:0.#}{Plan.Unit}";

        public override string Measure() => $"{Plan.Liquid?.Name ?? "재료"} {Format(amount)}" + (Plan.Amount > 0 ? $" (목표 {Format(target)})" : "");

        public override void Gauges(List<Gauge> list) => list.Add(Zone(Plan.Liquid?.Name ?? "붓기", amount / capacity, Format(amount),
            low / capacity, high / capacity, Plan.Amount > 0 ? $"목표 {Format(target)}" : "적당량"));

        public override Callout? Shout => !Done && Flowing && amount >= low && amount <= high ? new Callout("지금 떼요!", "#a8dcb0") : (Callout?)null;

        public override void Art(PixelCanvas a)
        {
            Color32[] ramp = Plan.Liquid?.Ramp ?? Play.Main[0].Ramp;
            float level = Mathf.Sqrt(Mathf.Clamp01(amount / target));
            if (Plan.Stove)
            {
                Stove.Draw(a, K.Time);
                if (level > 0)
                    RecipeArt.Blob(a, Cx, Cy, 58 * level, 38 * level, ramp, 3, false);
                RecipeArt.Pieces(a, Cx, Cy, 44, 26, 7, Play.Main.ToArray(), 21, .4f, 4);
                return;
            }

            RecipeArt.MixingBowl(a, Cx, Cy, out float rx, out float ry);
            if (level > 0)
                RecipeArt.Blob(a, Cx, Cy + 1, rx * level, ry * level, ramp, 3, false);
        }

        public override void ArtTop(PixelCanvas a)
        {
            Mouth(out _, out _, out float bx, out float by, out float r);
            PixelSprite bottle = Plan.Liquid != null && Plan.Liquid.Color.r < 120 ? UdonArt.TsuyuBottle
                : Plan.Liquid != null && Plan.Liquid.Color.r > 200 && Plan.Liquid.Color.b < 120 ? KitchenArt.Bottle : UdonArt.WaterBottle;
            a.BlitRotated(bottle, Mathf.Round(bx), Mathf.Round(by), r, -bottle.W / 2f, -bottle.H / 2f);
            if (!Done && !pouring && !keyPour)
                ArrowAt(a, 37, 40);
        }
    }

    // ====================================================================== 볶기 · 굽기 · 튀기기
    internal sealed class SearGame : RecipeGame
    {
        private const float Low = .78f, High = 1.12f, Burn = 1.45f, Seconds = 3.6f;
        private readonly bool deep;
        private float done, firstSide = -1, flipAnim, sound;
        private bool flipped;
        public SearGame(KitchenContext k, RecipePlay play, StepPlan plan, bool deep) : base(k, play, plan) => this.deep = deep;
        private static Vector2 C => Stove.Center;

        public override void Update(float dt, bool active)
        {
            Track(active);
            sound -= dt;
            flipAnim = Mathf.Max(0, flipAnim - dt * 3);
            if (!active || Done)
                return;
            done += dt / Seconds;
            if (deep)
            {
                if (R < dt * 30)
                    K.Parts.Emit(C.x + (R - .5f) * 90, C.y + (R - .5f) * 40, 0, -6, Rgba(255, 240, 190, .8f), .3f, 0, 1, float.NaN, false, true);
            }
            else
                Steam(C.x, C.y - 8, 70, dt * 10 * Mathf.Min(1.4f, done), done > High);

            if (sound <= 0)
            {
                K.Play(Sfx.Sizzle);
                sound = 1.1f;
            }

            if (done > 2.2f)
                Finish(25, "너무 오래 익혀서 타 버렸어요.", Sfx.Bad);
        }

        public override void Down(Vector2 p)
        {
            if (Near(p, C.x, C.y, 90, 60))
                Submit();
        }

        public override void Submit()
        {
            if (Done)
                return;
            int side = done >= Low && done <= High ? 100 : done >= .5f && done < Burn ? 70 : 35;
            if (Plan.Flip && !flipped)
            {
                flipped = true;
                firstSide = side;
                flipAnim = 1;
                done = 0;
                K.Play(Sfx.Flip);
                return;
            }

            int score = firstSide >= 0 ? Mathf.RoundToInt((firstSide + side) / 2f) : side;
            string note = side == 100 ? deep ? "노릇하게 튀겨 건졌어요." : "노릇하게 잘 익었어요."
                : done < Low ? "조금 덜 익었어요. 조금만 더 기다려요." : "살짝 탔어요. 노릇할 때 눌러요!";
            Finish(score, note, side == 100 ? Sfx.Perfect : Sfx.Ok);
        }

        public override (int, string) Timeout() => (40, "노릇해지면 팬을 눌러요");
        public override string Measure() => $"{Plan.Verb} · " + (done > High ? "진하게" : done >= Low ? "노릇하게" : "살짝") + (Plan.Flip ? " · 앞뒤로" : "");

        public override void Gauges(List<Gauge> list)
        {
            list.Add(Zone(Plan.Flip ? flipped ? "익힘 · 뒷면" : "익힘 · 앞면" : "익힘", done / 1.6f,
                done > Burn ? "타기 직전" : done >= Low ? "노릇노릇!" : "익는 중", Low / 1.6f, High / 1.6f, "노릇한 구간"));
            if (Plan.Wait.Kind != WaitKind.None)
                list.Add(Gauge.Meter("실제 시간", done / High, Plan.Wait.RealLabel));
        }

        public override Callout? Shout => Done ? (Callout?)null
            : done > Burn ? new Callout("타기 직전!", "#ff9a7a")
            : done >= Low ? new Callout(Plan.Flip && !flipped ? "지금 뒤집어요!" : "지금!", "#a8dcb0")
            : (Callout?)null;

        public override void Art(PixelCanvas a)
        {
            Food[] foods = Foods;
            if (deep)
            {
                Stove.Flames(a, K.Time);
                a.Blit(UdonArt.PotSprite, UdonArt.PotX - 80, UdonArt.PotY - 46);
                RecipeArt.Blob(a, UdonArt.PotX, UdonArt.PotY + 1, 56, 33, RecipeArt.RampOf(Hex("#d9a63a")), 9, false);
            }
            else
                Stove.Draw(a, K.Time);

            float lift = flipAnim > 0 ? Mathf.Sin(flipAnim * Mathf.PI) * 24 : 0;
            float shown = flipAnim > .5f ? firstSide / 100f : done;
            int count = deep ? 5 : 7;
            for (int i = 0; i < count; i++)
            {
                float angle = Hash(i, 31) * Mathf.PI * 2, r = Mathf.Sqrt(Hash(31, i + 3)) * .8f;
                float x = Mathf.Round(C.x + Mathf.Cos(angle) * 46 * r), y = Mathf.Round(C.y + Mathf.Sin(angle) * 26 * r - lift);
                if (deep)
                    y += Bob(4, 1, i);
                Food food = foods[i % foods.Length];
                RecipeArt.Blob(a, x, y, deep ? 9 : 7, deep ? 6 : 5, RecipeArt.RampOf(RecipeArt.Cooked(food.Color, shown)), i);
            }
        }

        public override void ArtTop(PixelCanvas a)
        {
            if (!deep && K.ShowTool)
                a.Blit(KitchenArt.Turner, Mathf.Round(Ptr.x - 8), Mathf.Round(Ptr.y - 28));
            if (!Done && done >= Low * .85f)
                ArrowAt(a, C.x, C.y - 64);
        }
    }

    // ====================================================================== 끓이기 · 삶기 · 졸이기
    internal sealed class SimmerGame : RecipeGame
    {
        private const float Low = .42f, High = .78f, Over = .92f, Seconds = 5;
        private float flame = .3f, boil, progress, overTime, sound;
        private bool holding, keyHeat;
        public SimmerGame(KitchenContext k, RecipePlay play, StepPlan plan) : base(k, play, plan) { }

        public override void Update(float dt, bool active)
        {
            Track(active);
            sound -= dt;
            if (!active || Done)
            {
                boil += (flame - boil) * dt;
                return;
            }

            bool up = holding || keyHeat;
            flame = Clamp(flame + (up ? dt * .65f : -dt * .4f), 0, 1);
            boil += (flame - boil) * dt * 1.6f;
            if (boil >= Low && boil <= High)
                progress += dt / Seconds;
            if (boil > Over)
            {
                overTime += dt;
                if (R < dt * 20)
                    K.Parts.Emit(UdonArt.PotX + (R - .5f) * 110, UdonArt.PotY - 30, (R - .5f) * 30, -20, RecipeArt.RampOf(Play.Broth)[4], .6f, 120, 1,
                        UdonArt.PotY + 40, true);
            }

            Steam(UdonArt.PotX, UdonArt.PotY - 30, 80, dt * 14 * boil);
            if (sound <= 0 && boil > Low)
            {
                K.Play(Sfx.Drip);
                sound = .5f / Mathf.Max(.3f, boil);
            }

            if (progress >= 1)
            {
                int score = Mathf.RoundToInt(Clamp(100 - overTime * 22, 40, 100));
                Finish(score, overTime > .5f ? "불이 세서 넘칠 뻔했어요. 보글보글 정도가 좋아요." :
                    Plan.Wait.Kind != WaitKind.None ? $"{WithObject(Plan.Wait.RealLabel.Replace(" 유지", ""))} 몇 초로 넘겼어요." : "보글보글 알맞게 익혔어요.",
                    score >= 90 ? Sfx.Perfect : Sfx.Ok);
            }
        }

        public override void Down(Vector2 p) => holding = true;
        public override void Up(Vector2 p) => holding = false;
        /// <summary>Keyboard: confirm turns the heat up, confirm again turns it down (the same as holding and letting go).</summary>
        public override void Submit() => keyHeat = !keyHeat;
        public override (int, string) Timeout() => (Mathf.RoundToInt(30 + progress * 50), "누르면 불이 세지고, 떼면 약해져요. 초록 구간을 지켜요");
        public override string Measure() => $"{Plan.Verb} · " + (Plan.Wait.Kind != WaitKind.None ? Plan.Wait.RealLabel : "보글보글") + (overTime > .3f ? " · 넘칠 뻔" : "");

        public override void Gauges(List<Gauge> list)
        {
            list.Add(Zone("불 세기", boil, boil > Over ? "넘쳐요!" : boil >= Low ? boil > High ? "팔팔" : "보글보글" : "약불", Low, High, "알맞은 불"));
            list.Add(Gauge.Meter(Plan.Wait.Kind != WaitKind.None ? "시간 넘김" : Plan.Verb, progress,
                Plan.Wait.Kind != WaitKind.None ? Plan.Wait.RealLabel : null, Hex("#8FC3D9")));
        }

        public override Callout? Shout => Done ? (Callout?)null
            : boil > Over ? new Callout("넘쳐요! 손을 떼요", "#ff9a7a", 34)
            : boil < Low && progress > 0 ? new Callout("불이 약해요", "#FFEBC7", 30)
            : (Callout?)null;

        public override void Art(PixelCanvas a)
        {
            Stove.Flames(a, K.Time);
            a.Ellipse(Stove.Center.x, Stove.Center.y + 6, 60 + flame * 40, 40 + flame * 26, Rgba(255, 130, 40, .12f * flame));
            a.Blit(UdonArt.PotSprite, UdonArt.PotX - 80, UdonArt.PotY - 46);
            Color32 broth = Plan.Kind == StepKind.Simmer && Plan.Text.Contains("삶") ? Hex("#d4dcd0") : Play.Broth;
            float x0 = UdonArt.PotX, y0 = UdonArt.PotY + 1;
            Color32[] ramp = RecipeArt.RampOf(broth);
            for (int y = Mathf.FloorToInt(y0 - 33); y <= y0 + 33; y++)
            for (int x = Mathf.FloorToInt(x0 - 56); x <= x0 + 56; x++)
            {
                float u = (x + .5f - x0) / 56, v = (y + .5f - y0) / 33, e = u * u + v * v;
                if (e > 1)
                    continue;
                float light = .55f - u * .1f - v * .16f + (Vn(x / 6f + K.Time * (.5f + boil), y / 3f) - .5f) * .2f;
                a.Blend(x, y, Sh(ramp, light, x, y));
            }

            Food[] foods = Foods;
            for (int i = 0; i < 6; i++)
            {
                float angle = Hash(i, 41) * Mathf.PI * 2 + K.Time * boil * .6f, r = Mathf.Sqrt(Hash(41, i + 3)) * .75f;
                float x = Mathf.Round(x0 + Mathf.Cos(angle) * 46 * r), y = Mathf.Round(y0 + Mathf.Sin(angle) * 26 * r + Bob(3 + boil * 6, boil * 1.5f, i));
                Food food = foods[i % foods.Length];
                RecipeArt.Blob(a, x, y, 6, 4, RecipeArt.RampOf(Mix(food.Color, broth, progress * .3f)), i);
            }

            int bubbles = Mathf.RoundToInt(10 * boil);
            for (int i = 0; i < bubbles; i++)
            {
                float clock = K.Time * (1 + boil) + i * .37f, phase = clock % 1;
                int cycle = Mathf.FloorToInt(clock);
                float bx = Mathf.Round(x0 + (Hash(i, cycle) - .5f) * 90), by = Mathf.Round(y0 + (Hash(cycle, i + 9) - .5f) * 50);
                if (Sq((bx - x0) / 56) + Sq((by - y0) / 33) > .8f)
                    continue;
                a.FillRect(bx, by, phase < .6f ? 1 : 2, 1, ramp[5], .8f);
            }

            if (Plan.Wait.Kind != WaitKind.None)
                RecipeArt.Clock(a, 40, 56, 15, progress * Mathf.Max(60, 60 * 3), false);
        }

        public override void ArtTop(PixelCanvas a)
        {
            if (!Done && !holding && !keyHeat && boil < Low)
                ArrowAt(a, UdonArt.PotX, UdonArt.PotY - 70);
        }
    }

    // ====================================================================== 기다리기 (불리기 · 재우기 · 숙성 · 냉장 · 뜸)
    internal sealed class WaitGame : RecipeGame
    {
        private const float Seconds = 2.8f;
        private float progress;
        private bool holding;
        private bool keyRun;
        private readonly float minutes;
        public WaitGame(KitchenContext k, RecipePlay play, StepPlan plan) : base(k, play, plan)
        {
            minutes = plan.Wait.Kind == WaitKind.SceneChange ? 360 : 30;
        }

        public override void Update(float dt, bool active)
        {
            Track(active);
            if (!active || Done)
                return;
            if (holding || keyRun)
            {
                progress += dt / Seconds;
                Steam(150, Plan.Cold ? 40 : 76, 70, dt * 18, Plan.Cold);
                if (Mathf.FloorToInt(progress * 12) != Mathf.FloorToInt((progress - dt / Seconds) * 12))
                    K.Play(Sfx.Tick);
            }

            if (progress >= 1)
                Finish(TimeScore(Elapsed, Seconds + .4f, Seconds * 3), Plan.Wait.Kind != WaitKind.None
                    ? $"{WithObject(Plan.Wait.RealLabel.Replace(" 유지", ""))} 건너뛰었어요." : "충분히 기다렸어요.", Sfx.Perfect);
        }

        public override void Down(Vector2 p) => holding = true;
        public override void Up(Vector2 p) => holding = false;
        public override void Submit() => keyRun = !keyRun;
        public override (int, string) Timeout() => (Mathf.RoundToInt(40 + progress * 40), "누르고 있으면 시간이 빨리 흘러요");
        public override void Skip() => progress = 1;
        public override string Measure() => $"{Plan.Verb} · {(Plan.Wait.Kind != WaitKind.None ? Plan.Wait.RealLabel : "잠시")}";

        public override void Gauges(List<Gauge> list) =>
            list.Add(Gauge.Meter("시간 넘김", progress, Plan.Wait.Kind != WaitKind.None ? Plan.Wait.RealLabel : "잠시", Hex("#8FC3D9")));

        public override void Art(PixelCanvas a)
        {
            float cx = 150, cy = 100;
            Food[] foods = Foods;
            Color32 inside = Mix(foods[0].Color, Plan.Cold ? Hex("#cfe3f0") : Hex("#8a5a2a"), progress * .25f);
            RecipeArt.Dishware(a, cx, cy, 1.1f, DishStyle.Bowl, Play.Broth, 0);
            RecipeArt.Blob(a, cx, cy - 1, 40, 12, RecipeArt.RampOf(inside), 7, false);
            RecipeArt.Pieces(a, cx, cy - 2, 32, 8, 6, foods, 13, 0, 3.5f);
            // Cling film over the bowl.
            a.Ellipse(cx, cy - 2, 47, 15, Rgba(230, 240, 250, .18f));
            a.FillRect(cx - 30, cy - 12, 22, 1, Rgba(255, 255, 255, .5f));
            RecipeArt.Clock(a, 52, 70, 22, progress * minutes, Plan.Cold);
        }

        public override void ArtTop(PixelCanvas a)
        {
            if (!Done && !holding && !keyRun)
                ArrowAt(a, 52, 34);
        }
    }

    // ====================================================================== 간하기 · 뿌리기
    internal sealed class SeasonGame : RecipeGame
    {
        private readonly int target;
        private int taps;
        private float settle = -1;
        public SeasonGame(KitchenContext k, RecipePlay play, StepPlan plan) : base(k, play, plan)
        {
            target = plan.Amount > 0 && plan.Unit == "꼬집" ? Mathf.Clamp(Mathf.RoundToInt(plan.Amount * 2), 1, 6) : 3;
        }

        private float Cx => Plan.Stove ? Stove.Center.x : 140;
        private float Cy => Plan.Stove ? Stove.Center.y : 84;

        public override void Update(float dt, bool active)
        {
            Track(active);
            if (settle < 0 || Done)
                return;
            settle -= dt;
            if (settle <= 0)
            {
                int off = Mathf.Abs(taps - target);
                Finish(off == 0 ? 100 : off == 1 ? 75 : 45, off == 0 ? "간이 딱 좋아요." : taps < target ? "조금 싱거워요." : "조금 많이 뿌렸어요.",
                    off == 0 ? Sfx.Perfect : Sfx.Ok);
            }
        }

        public override void Down(Vector2 p) => Submit();

        public override void Submit()
        {
            if (Done)
                return;
            taps++;
            settle = 1.1f;
            K.Play(Sfx.Salt);
            Color32 c = Plan.Food?.Color ?? Hex("#f4f0e6");
            for (int i = 0; i < 10; i++)
                K.Parts.Emit(Cx - 8 + (R - .5f) * 14, Cy - 46, (R - .5f) * 16, 30 + R * 20, Mix(c, Hex("#ffffff"), R * .3f), .9f, 160, 1,
                    Cy - 6 + R * 14, true);
        }

        public override (int, string) Timeout() => (taps > 0 ? 60 : 30, "통을 톡톡 눌러 뿌려요");
        public override string Measure() => $"{Plan.Food?.Name ?? "양념"} {taps}번 톡톡 (목표 {target}번)";

        public override void Gauges(List<Gauge> list)
        {
            Gauge g = Gauge.Meter(Plan.Food?.Name ?? "간", taps / (float)(target + 2), $"{taps} / {target}번");
            g.ZoneMin = (target - .5f) / (target + 2);
            g.ZoneMax = (target + .5f) / (target + 2);
            g.ZoneColor = Hex("#79b28c", .35f);
            g.ZoneLabel = "알맞은 간";
            list.Add(g);
        }

        public override Callout? Shout => !Done && taps == target ? new Callout("딱 좋아요!", "#a8dcb0") : (Callout?)null;

        public override void Art(PixelCanvas a)
        {
            if (Plan.Stove)
            {
                Stove.Draw(a, K.Time);
                RecipeArt.Pieces(a, Cx, Cy, 46, 26, 8, Play.Main.ToArray(), 17, .5f, 5);
                return;
            }

            RecipeArt.MixingBowl(a, Cx, Cy, out float rx, out float ry);
            RecipeArt.Blob(a, Cx, Cy + 1, rx * .9f, ry * .9f, Play.Main[0].Ramp, 5, false);
            RecipeArt.Pieces(a, Cx, Cy + 1, rx * .8f, ry * .7f, 7, Play.Main.ToArray(), 19, 0, 3.5f);
        }

        public override void ArtTop(PixelCanvas a)
        {
            float shake = settle > .9f ? 3 : 0;
            a.BlitRotated(KitchenArt.Shaker, Cx - 8, Cy - 52 + shake, 2.6f, -10, -15);
            if (!Done && taps == 0)
                ArrowAt(a, Cx - 8, Cy - 84);
        }
    }

    // ====================================================================== 담기 · 올리기 · 플레이팅
    internal sealed class PlateGame : RecipeGame
    {
        private const int Spots = 3;
        private static readonly Vector2 Source = new Vector2(62, 104), Dish = new Vector2(170, 100);
        private static readonly Vector2[] Offsets = { new Vector2(-18, -2), new Vector2(14, -6), new Vector2(0, 8) };
        private bool carrying;
        private int misses;
        public PlateGame(KitchenContext k, RecipePlay play, StepPlan plan) : base(k, play, plan)
        {
            // Each plating step fills its own dish (a recipe can plate twice, e.g. 감자전 "올려 담기" then "그릇에 담기").
            Play.Plated = 0;
        }

        private int Placed { get => Play.Plated; set => Play.Plated = value; }
        private Vector2 Spot(int i) => Dish + Offsets[i % Offsets.Length];

        public override void Update(float dt, bool active) => Track(active);

        public override void Down(Vector2 p)
        {
            if (!Done && Near(p, Source.x, Source.y, 40, 30))
                carrying = true;
        }

        public override void Up(Vector2 p)
        {
            if (!carrying)
                return;
            carrying = false;
            if (Vector2.Distance(p, Spot(Placed)) <= 14)
                Place();
            else if (p.x > 110)
            {
                misses++;
                K.Play(Sfx.Bad);
            }
        }

        public override void Submit()
        {
            if (!Done)
                Place();
        }

        private void Place()
        {
            Placed++;
            K.Play(Sfx.Plop);
            if (Placed >= Spots)
                Finish(Mathf.Max(40, TimeScore(Elapsed, 4, 10) - misses * 8), misses == 0 ? "보기 좋게 담았어요." : "조금 흘렸지만 잘 담았어요.");
        }

        public override (int, string) Timeout() => (Placed * 25, "냄비의 음식을 끌어 점선 자리에 올려요");
        public override void Skip() => Placed = Spots;
        public override string Measure() => $"{Placed}번 나눠 담기";
        public override void Gauges(List<Gauge> list) => list.Add(Gauge.Meter("플레이팅", Placed / (float)Spots, $"{Placed} / {Spots}"));

        public override void Art(PixelCanvas a)
        {
            // The pan or pot on the left with what was cooked.
            if (Play.Style == DishStyle.Soup)
            {
                a.Ellipse(Source.x, Source.y + 4, 40, 26, KitchenArt.Out);
                a.Ellipse(Source.x, Source.y + 4, 39, 25, KitchenArt.Iron[3]);
                RecipeArt.Blob(a, Source.x, Source.y + 2, 33, 18, RecipeArt.RampOf(Play.Broth), 4, false);
            }
            else
            {
                a.Ellipse(Source.x, Source.y + 4, 40, 26, KitchenArt.Out);
                a.Ellipse(Source.x, Source.y + 4, 39, 25, KitchenArt.Iron[2]);
                a.Ellipse(Source.x, Source.y + 3, 33, 20, KitchenArt.Iron[4]);
            }

            RecipeArt.Pieces(a, Source.x, Source.y + 2, 26, 14, Mathf.Max(2, 9 - Placed * 3), Play.Main.ToArray(), 23,
                Play.Style == DishStyle.Plate ? .5f : 0, 4);

            if (Placed >= Spots || Done)
            {
                RecipeArt.Dish(a, Dish.x, Dish.y, 1, Play, 8);
                return;
            }

            RecipeArt.Dishware(a, Dish.x, Dish.y, 1, Play.Style, Play.Broth, Play.Style == DishStyle.Soup ? .4f + Placed * .2f : 0);
            for (int i = 0; i < Placed; i++)
            {
                Food food = Play.Main[i % Play.Main.Count];
                RecipeArt.Blob(a, Spot(i).x, Spot(i).y, 9, 6, Play.Style == DishStyle.Plate ? RecipeArt.RampOf(RecipeArt.Cooked(food.Color, .5f)) : food.Ramp, i);
            }

            RecipeArt.Target(a, Spot(Placed).x, Spot(Placed).y, 10, 7, K.Time, carrying && Vector2.Distance(Ptr, Spot(Placed)) <= 14);
        }

        public override void ArtTop(PixelCanvas a)
        {
            if (Done)
                return;
            if (carrying)
            {
                Food food = Play.Main[Placed % Play.Main.Count];
                RecipeArt.Blob(a, Ptr.x, Ptr.y, 9, 6, food.Ramp, Placed);
            }
            else
                ArrowAt(a, Source.x, Source.y - 44);
        }
    }
}
