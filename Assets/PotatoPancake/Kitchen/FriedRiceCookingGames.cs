using System.Collections.Generic;
using UnityEngine;
using static FantasyClinaryArk.Px;

namespace FantasyClinaryArk
{
    /// <summary>Real-kitchen amounts for one plate of 계란볶음밥, updated by each step. Defaults are the ideal values.</summary>
    internal sealed class RiceBatch
    {
        public float Scallion = 1;      // share of the half 대파 chopped (0-1)
        public float Oil = 20;          // ml of oil for the 파기름
        public float ScallionFry = 1;   // how far the 대파 fried, 1 = golden and fragrant
        public int Eggs = 2;
        public float EggSet = .5f;      // how set the egg was when the rice went in, .5 = soft
        public float Soy = 15;          // ml of 간장 poured on the side of the pan
    }

    /// <summary>How the pan looks at a moment of the 볶음밥 stage.</summary>
    internal struct PanLook
    {
        public float Oil;           // 0-1 sheen
        public float Scallion;      // 0-1 of the chopped 대파 in the pan
        public float Fry;           // 대파 colour, 1 = golden
        public int Eggs;            // eggs cracked in
        public float EggSet;        // 0 runny … 1 set
        public float Rice;          // 0-1 rice in the pan
        public float Mix;           // 0 rice on the egg … 1 tossed through
        public float Shift;         // 0 centred … 1 pushed to the left side
        public float Puddle;        // 0-1 간장 sizzling on the empty side
        public float Soy;           // 0-1 간장 tossed through the rice
    }

    /// <summary>
    /// Props for the 계란볶음밥 stage, painted like the other kitchens: ramps lit from the top left, a little noise
    /// for grain and the shared dark outline. The pan is the stove's own; the rice, egg and 대파 are drawn into it.
    /// </summary>
    internal static class FriedRiceArt
    {
        public static readonly Color32[] Rice = Ramp("#a99d82", "#cdc2a6", "#e6dcc4", "#f4eedd", "#fffcf2");
        public static readonly Color32[] Yolk = Ramp("#9a5a0c", "#c47f16", "#e2a52a", "#f3c64c", "#fde287");
        public static readonly Color32[] White = Ramp("#c9bfa9", "#e4dccb", "#f3eee2", "#fffdf7");
        public static readonly Color32[] Soy = Ramp("#170a05", "#2f170a", "#4f2913", "#71411f");
        private static readonly Color32[] Golden = Ramp("#5c3a12", "#8a5a1c", "#b88a34", "#d9b25a");
        private static readonly Vector2 Pc = Stove.Center;
        private const int Bits = 30;

        private static PixelSprite egg, cracked, riceBowl, emptyBowl;
        public static PixelSprite Egg => egg ??= EggSprite(false);
        public static PixelSprite CrackedShell => cracked ??= EggSprite(true);
        public static PixelSprite RiceBowl => riceBowl ??= BowlSprite(true);
        public static PixelSprite EmptyBowl => emptyBowl ??= BowlSprite(false);

        // ------------------------------------------------------------------ the pan

        public static void Pan(PixelCanvas a, float time, PanLook look)
        {
            Stove.Draw(a, time);
            if (look.Oil > 0)
            {
                float so = Mathf.Sqrt(Mathf.Min(1, look.Oil));
                a.Ellipse(Pc.x, Pc.y, 60 * so, 40 * so, Rgba(214, 170, 60, .2f));
                Color32 shine = Rgba(255, 240, 180, .45f);
                a.FillRect(Mathf.Round(Pc.x - 38 * so), Mathf.Round(Pc.y - 25 * so), Mathf.Round(14 * so) + 1, 1, shine);
            }

            if (look.Puddle > 0)
            {
                float sp = Mathf.Sqrt(Mathf.Min(1, look.Puddle));
                float px = Pc.x + 34, py = Pc.y + 6;
                a.Ellipse(px, py, 14 * sp + 1, 8 * sp + 1, Soy[1]);
                a.Ellipse(px - 2, py - 1, 10 * sp, 5 * sp, Soy[2]);
                int frame = Mathf.FloorToInt(time * 10);
                for (int i = 0; i < 6; i++)
                    if (Hash(i, frame) > .5f)
                        a.FillRect(Mathf.Round(px + (Hash(i, 3) - .5f) * 20 * sp), Mathf.Round(py + (Hash(i, 9) - .5f) * 10 * sp), 1, 1,
                            Soy[3]);
            }

            if (look.Rice <= 0)
            {
                // Before the rice: the 대파 and the egg lie loose in the oil.
                ScallionBits(a, look, Pc.x, Pc.y, 52, 32);
                Eggs(a, look);
                return;
            }

            // The rice: a heap on the egg, spreading out as it is tossed, pushed aside for the 간장.
            float mix = look.Mix, cx = Pc.x - 24 * look.Shift, cy = Pc.y + 2;
            float rx = Lerp(26, 46, mix) * Mathf.Sqrt(look.Rice) * (1 - .2f * look.Shift);
            float ry = Lerp(17, 28, mix) * Mathf.Sqrt(look.Rice);
            if (mix < .25f)
                Eggs(a, look);
            Mound(a, cx, cy, rx, ry, look.Eggs > 0 ? mix : 0, look.Soy, look.Scallion * Mathf.Max(mix, .3f), look.Fry);
            if (mix < .25f)
                ScallionBits(a, look, Pc.x, Pc.y, 54, 34, cx, cy, rx, ry);
        }

        /// <summary>
        /// A heap of rice grains: two-pixel grains lit from the top left, coated yellow by the egg as it mixes in,
        /// browned by the 간장, with egg curds and 대파 flecks through it.
        /// </summary>
        public static void Mound(PixelCanvas a, float cx, float cy, float rx, float ry, float egg, float soy, float scallion,
            float fry = 1)
        {
            if (rx < 1 || ry < 1)
                return;
            a.Ellipse(cx + 2, cy + ry * .5f, rx, ry * .55f, Rgba(30, 16, 8, .25f));
            for (int y = Mathf.FloorToInt(cy - ry); y <= Mathf.CeilToInt(cy + ry); y++)
            for (int x = Mathf.FloorToInt(cx - rx); x <= Mathf.CeilToInt(cx + rx); x++)
            {
                float u = (x + .5f - cx) / rx, v = (y + .5f - cy) / ry;
                // A domed heap: rounder on top, the edge a little ragged.
                float e = u * u + v * v * (v < 0 ? 1.15f : .95f);
                float ragged = (Hash(x, y * 3) - .5f) * .18f;
                if (e > 1 + ragged)
                    continue;
                int gx = x >> 1;
                float grain = Hash(gx + y * 7, y);
                float light = .78f - v * .22f - u * .14f - e * .2f + (grain - .5f) * .3f;
                if (((x + y * 3) & 3) == 0)
                    light -= .12f;
                Color32 c = Sh(Rice, light, x, y);
                c = Mix(c, Sh(Yolk, light + .1f, x, y), .42f * egg);
                c = Mix(c, Sh(Soy, light + .35f, x, y), .34f * soy);

                float fleck = Hash(x / 3 + 11, y / 2 + 5);
                if (egg > .2f && fleck > .9f)
                    c = Sh(fleck > .95f ? White : Yolk, light + .15f, x, y);
                else if (scallion > 0 && Hash(x / 2 + 41, y / 2 + 17) > 1 - .06f * scallion)
                    c = ScallionColor(Hash(x / 2, y / 2 + 1) > .5f, fry, light);
                a.Blend(x, y, c);
            }
        }

        private static void ScallionBits(PixelCanvas a, PanLook look, float cx, float cy, float rx, float ry,
            float hx = 0, float hy = 0, float hrx = 0, float hry = 0)
        {
            int count = Mathf.RoundToInt(Bits * Mathf.Clamp01(look.Scallion));
            for (int i = 0; i < count; i++)
            {
                float angle = Hash(i, 7) * Mathf.PI * 2, r = Mathf.Sqrt(Hash(i, 11)) * .92f;
                float x = Mathf.Round(cx + Mathf.Cos(angle) * rx * r), y = Mathf.Round(cy + Mathf.Sin(angle) * ry * r);
                // Bits under the rice heap are hidden.
                if (hrx > 0 && Sq((x - hx) / hrx) + Sq((y - hy) / hry) < 1)
                    continue;
                ScallionRing(a, x, y, Hash(i, 3) > .45f, look.Fry);
            }
        }

        /// <summary>A small 송송 ring of 대파: a pale rim around a darker core, green or white by where it was cut.</summary>
        public static void ScallionRing(PixelCanvas a, float x, float y, bool green, float fry)
        {
            a.FillRect(x, y, 3, 2, ScallionColor(green, fry, .55f));
            a.FillRect(x + 1, y, 1, 1, ScallionColor(green, fry, .85f));
            a.FillRect(x, y + 1, 1, 1, ScallionColor(green, fry, .3f));
        }

        private static Color32 ScallionColor(bool green, float fry, float light)
        {
            Color32 raw = green ? Sh(UdonArt.Leaf, light, 0, 0) : Sh(UdonArt.Pale, light + .1f, 0, 0);
            // Fried, 대파 turns golden; past that it browns, ending at the darkest golden brown however long it fries
            // (an unclamped mix past 1 wraps the bytes into neon colours).
            float f = Mathf.Clamp01(fry);
            Color32 gold = Sh(Golden, light + .2f - Mathf.Max(0, fry - 1.1f) * 1.2f, 0, 0);
            return Mix(raw, gold, Mathf.Clamp01(f * .55f + Mathf.Max(0, fry - 1) * .8f));
        }

        private static void Eggs(PixelCanvas a, PanLook look)
        {
            for (int i = 0; i < look.Eggs; i++)
            {
                float ex = Pc.x - 14 + i * 26, ey = Pc.y + (i == 0 ? 3 : -5);
                float set = Mathf.Clamp01(look.EggSet);
                // The white goes from clear to opaque with a frilly golden edge; the yolk stays round.
                a.Ellipse(ex, ey, 15 + set * 2, 9 + set, Rgba(250, 244, 226, .35f + .6f * set));
                if (set > .6f)
                    for (int k = 0; k < 10; k++)
                    {
                        float t = k / 10f * Mathf.PI * 2;
                        a.FillRect(Mathf.Round(ex + Mathf.Cos(t) * (16 + set)), Mathf.Round(ey + Mathf.Sin(t) * (9.5f + set)), 1, 1,
                            Golden[3], (set - .6f) * 2);
                    }

                a.Ellipse(ex + 1, ey, 5, 3.5f, Yolk[2]);
                a.Ellipse(ex, ey - 1, 3, 2, Yolk[4]);
                a.FillRect(ex - 2, ey - 2, 1, 1, Rgba(255, 255, 240, .9f));
            }
        }

        // ------------------------------------------------------------------ props

        private static PixelSprite EggSprite(bool shell) => Make(18, 22, (x, y) =>
        {
            float u = (x + .5f - 9) / 7.5f, v = (y + .5f - 12) / 9.5f;
            // An egg is narrower at the top.
            float w = v < 0 ? 1 + v * .18f : 1;
            float e = Sq(u / w) + v * v;
            if (e > 1)
                return None;
            if (shell)
            {
                // The empty half shell, cracked along a zigzag line.
                float crack = -.15f + (((x / 2) & 1) == 0 ? .12f : -.06f);
                if (v < crack)
                    return None;
                if (v < crack + .14f)
                    return Sh(KitchenArt.Ceram, .95f, x, y);
            }

            float light = .82f - u * .25f - v * .3f - e * .25f;
            if (u > -.6f && u < -.25f && v > -.6f && v < -.2f)
                light += .18f;
            return Sh(KitchenArt.Ceram, light + (Hash(x, y) - .5f) * .06f, x, y);
        }, KitchenArt.Out);

        private static PixelSprite BowlSprite(bool full) => Make(46, 32, (x, y) =>
        {
            float X = x + .5f - 23, Y = y + .5f;
            // The rice mound above the rim.
            if (full && Y < 15)
            {
                float u = X / 17, v = (Y - 15) / 11;
                if (u * u + v * v <= 1)
                {
                    float light = .85f - v * .1f - u * .25f + (Hash(x >> 1, y) - .5f) * .3f;
                    return Sh(Rice, light, x, y);
                }
            }

            // The bowl: a rim ellipse, then the body narrowing to a foot.
            float rim = Sq(X / 21) + Sq((Y - 15) / 4.5f);
            if (rim <= 1)
                return full ? Sh(Rice, .75f - (Y - 15) * .05f, x, y) : Sh(KitchenArt.Ceram, .4f, x, y);
            if (Y > 15 && Y < 29)
            {
                float t = (Y - 15) / 14, half = Lerp(21, 12, t * t);
                if (Mathf.Abs(X) <= half)
                {
                    float light = .7f - X / half * .3f - t * .2f;
                    bool band = Mathf.Abs(Y - 19.5f) < 1;
                    return band ? Sh(KitchenArt.Blue, light, x, y) : Sh(KitchenArt.Ceram, light, x, y);
                }
            }

            return Y >= 29 && Y < 31 && Mathf.Abs(X) <= 9 ? Sh(KitchenArt.Ceram, .45f, x, y) : None;
        }, KitchenArt.Out);

        /// <summary>The finished plate for the result screen.</summary>
        public static void Plate(PixelCanvas a, float x, float y, RiceBatch rice)
        {
            a.Ellipse(x, y + 12, 90, 56, Rgba(0, 0, 0, .35f));
            a.Blit(KitchenArt.Plate, x - 95, y - 60);
            float soy = Mathf.Clamp01(rice.Soy / 15f);
            Mound(a, x, y - 4, 50, 30, 1, soy * .9f, Mathf.Clamp01(rice.Scallion), rice.ScallionFry);
            // A few fresh 대파 rings on top.
            for (int i = 0; i < 6; i++)
                ScallionRing(a, Mathf.Round(x - 26 + Hash(i, 21) * 52), Mathf.Round(y - 26 + Hash(i, 23) * 26), i % 2 == 0, .2f);
        }
    }

    internal abstract class RiceGame : CookingGame
    {
        protected static readonly Vector2 Pc = Stove.Center;
        protected RiceGame(KitchenContext kitchen) : base(kitchen) { }

        protected void Finish(int score, string note, Sfx sound = Sfx.Ok)
        {
            Done = true;
            Score = score;
            Note = note;
            K.Play(sound);
        }

        protected static bool Near(Vector2 point, float x, float y, float rx, float ry) =>
            Sq((point.x - x) / rx) + Sq((point.y - y) / ry) <= 1;

        protected static bool InPan(Vector2 p) => Near(p, Pc.x, Pc.y, 70, 48);

        protected static Gauge Measuring(string name, float value, float capacity, float low, float high, string zone, string unit = "ml")
        {
            Gauge gauge = Gauge.Meter(name, value / capacity, $"{value:0}{unit}");
            gauge.Segmented = false;
            gauge.ZoneMin = low / capacity;
            gauge.ZoneMax = high / capacity;
            gauge.ZoneColor = Hex("#79b28c", .35f);
            gauge.ZoneLabel = zone;
            return gauge;
        }

        /// <summary>Wisps of steam and smoke off the pan; grey when something is burning.</summary>
        protected void Smoke(float dt, float amount, bool burning)
        {
            if (R < dt * 10 * amount)
                K.Parts.Emit(Pc.x + (R - .5f) * 60, Pc.y - 6, (R - .5f) * 6, -14 - R * 8,
                    burning ? Rgba(60, 50, 50, .5f) : Rgba(235, 230, 220, .35f), 1.1f, -5, 2, float.NaN, false, true);
        }
    }

    // ====================================================================== 1. chop the 대파 fine
    internal sealed class ChopScallionGame : RiceGame
    {
        private const int Target = 12, StalkLength = 92;
        private const float StalkX = 96, StalkY = 92;
        private PixelSprite board;
        private int cuts;
        private float chop, started = -1;
        private int Length => StalkLength - cuts * 7;
        private float CutX => StalkX + Length - 2;
        public ChopScallionGame(KitchenContext k) : base(k) { }

        public override void Update(float dt, bool active)
        {
            chop = Mathf.Max(0, chop - dt);
            if (active && started < 0)
                started = K.Time;
        }

        public override void Down(Vector2 p)
        {
            if (p.x > 60 && p.x < 260 && p.y > 40 && p.y < 150)
                Submit();
        }

        public override void Submit()
        {
            if (Done)
                return;
            chop = .12f;
            K.Play(Sfx.Peel);
            for (int i = 0; i < 4; i++)
                K.Parts.Emit(CutX + (R - .5f) * 4, StalkY - 2, 10 + R * 40, -30 - R * 20,
                    R < .5f ? UdonArt.Pale[3] : UdonArt.Leaf[4], .5f, 220, 1, StalkY + 6 + R * 4, true);
            cuts++;
            K.Rice.Scallion = cuts / (float)Target;
            if (cuts == Target)
            {
                float seconds = K.Time - Mathf.Max(0, started);
                Finish(TimeScore(seconds, 6, 13), "대파를 송송 썰었어요. 파기름 낼 준비 끝!");
            }
        }

        public override (int, string) Timeout()
        {
            K.Rice.Scallion = cuts / (float)Target;
            return (cuts * 80 / Target, "도마를 톡톡 눌러 대파를 잘게 썰어 보세요");
        }

        public override void Skip() => K.Rice.Scallion = 1;
        public override void Gauges(List<Gauge> list) => list.Add(Gauge.Meter("송송 썰기", cuts / (float)Target, $"{cuts} / {Target}"));
        public override string Measure() => $"대파 1/2대 · {cuts}번 송송";

        public override void Art(PixelCanvas a)
        {
            board ??= KitchenArt.CuttingBoard(176, 90);
            a.Blit(board, 72, 48);
            if (Length > 6)
                a.Blit(UdonArt.Piece(Length, 0, .35f), StalkX - 2, StalkY - 6.5f);
            // The chopped rings pile up to the right of the knife.
            int bits = cuts * 4;
            for (int i = 0; i < bits; i++)
            {
                float x = Mathf.Round(StalkX + StalkLength - 6 + Hash(i, 5) * (16 + cuts * 2.4f));
                float y = Mathf.Round(StalkY - 6 + Hash(i, 13) * 14);
                FriedRiceArt.ScallionRing(a, x, y, Hash(i, 3) > .4f, 0);
            }
        }

        public override void ArtTop(PixelCanvas a)
        {
            if (Done)
                return;
            float drop = chop > 0 ? 8 : -6 + Bob(9, 2);
            a.Blit(UdonArt.Knife, CutX - 2, StalkY + drop - 41);
            if (cuts == 0 && chop <= 0)
                a.Blit(KitchenArt.ArrowDown, CutX - 3, StalkY - 62 + Bob(6, 2));
        }
    }

    // ====================================================================== 2. 파기름
    internal sealed class ScallionOilGame : RiceGame
    {
        private const float Low = .78f, High = 1.18f, MaxOil = 40;
        private bool frying, pouring;
        private float oil, tilt, heat, sound, keyPour;
        private bool Flowing => (pouring || keyPour > 0) && tilt > .85f;
        public ScallionOilGame(KitchenContext k) : base(k) { }

        private void Mouth(out float x, out float y, out float bx, out float by, out float r)
        {
            float e = tilt;
            bx = Lerp(40, 106, e);
            by = Lerp(76, 42, e);
            r = Lerp(0, 2.1f, e);
            x = bx + Mathf.Sin(r) * 20;
            y = by - Mathf.Cos(r) * 20;
        }

        public override void Update(float dt, bool active)
        {
            sound -= dt;
            keyPour = Mathf.Max(0, keyPour - dt);
            tilt = Clamp(tilt + (pouring || keyPour > 0 ? dt * 3.5f : -dt * 3), 0, 1);
            if (!active)
                return;
            if (!frying && Flowing)
            {
                if (pouring)
                    oil = Mathf.Min(MaxOil, oil + dt * 16);
                Mouth(out float mx, out float my, out _, out _, out _);
                if (R < .9f)
                    K.Parts.Emit(mx + (R - .5f), my, 0, 30, Hex(R < .5f ? "#ecc95a" : "#d4a632"), .8f, 240, 1, Pc.y - 4 + R * 8, true);
                if (sound <= 0)
                {
                    K.Play(Sfx.Pour);
                    sound = .12f;
                }
            }

            if (!frying)
                return;
            heat += dt / 4.2f;
            Smoke(dt, Mathf.Min(1.4f, heat), heat > High);
            if (sound <= 0)
            {
                K.Play(Sfx.Sizzle);
                sound = 1.1f;
            }
        }

        public override void Down(Vector2 p)
        {
            if (Done)
                return;
            if (!frying)
            {
                if (Near(p, 40, 64, 26, 34) || p.x < 70)
                    pouring = true;
                return;
            }

            if (InPan(p))
                Submit();
        }

        public override void Up(Vector2 p)
        {
            if (!pouring)
                return;
            pouring = false;
            if (oil >= 8)
                StartFrying();
        }

        public override void Submit()
        {
            if (Done)
                return;
            if (!frying)
            {
                keyPour = .4f;
                oil += 10;
                if (oil >= 20)
                    StartFrying();
                return;
            }

            float h = heat;
            int fryScore = h >= Low && h <= High ? 100 : h >= .5f && h < 1.45f ? 70 : 40;
            int oilScore = oil >= 15 && oil <= 30 ? 100 : oil >= 10 && oil <= 36 ? 70 : 45;
            K.Rice.Oil = oil;
            K.Rice.ScallionFry = h;
            string note = fryScore < 100 ? h < Low ? "조금 더 기다리면 파 향이 진하게 올라와요" : "대파가 살짝 탔어요. 노릇할 때 다음으로!"
                : oilScore < 100 ? "기름은 1~2큰술(15~30ml)이면 충분해요" : "파 향이 기름에 고소하게 뱄어요";
            Finish((fryScore * 3 + oilScore * 2) / 5, note, fryScore == 100 ? Sfx.Perfect : Sfx.Ok);
        }

        private void StartFrying()
        {
            frying = true;
            pouring = false;
            K.Play(Sfx.Sizzle);
            sound = 1.1f;
            for (int i = 0; i < 16; i++)
                K.Parts.Emit(Pc.x + (R - .5f) * 40, Pc.y - 40, (R - .5f) * 30, 20 + R * 20, R < .5f ? UdonArt.Leaf[4] : UdonArt.Pale[3],
                    .7f, 200, 1, Pc.y - 10 + R * 30, true);
        }

        public override (int, string) Timeout()
        {
            K.Rice.Oil = Mathf.Max(oil, 15);
            K.Rice.ScallionFry = heat;
            return (frying ? 50 : 20, "기름을 붓고, 대파가 노릇해지면 팬을 눌러요");
        }

        public override void Skip()
        {
            K.Rice.Oil = 20;
            K.Rice.ScallionFry = 1;
        }

        public override string Measure() => $"식용유 {oil:0}ml · 대파 {(heat > High ? "진하게" : heat >= Low ? "노릇하게" : "살짝")} 볶음";

        public override void Gauges(List<Gauge> list)
        {
            list.Add(Measuring("식용유", oil, MaxOil, 15, 30, "1~2큰술"));
            if (!frying)
                return;
            Gauge gauge = Gauge.Meter("파 향", heat / 1.6f, heat > High ? "타기 직전" : heat >= Low ? "고소한 향!" : "볶는 중");
            gauge.Segmented = false;
            gauge.ZoneMin = Low / 1.6f;
            gauge.ZoneMax = High / 1.6f;
            gauge.ZoneLabel = "노릇한 구간";
            gauge.ZoneColor = Hex("#79b28c", .35f);
            list.Add(gauge);
        }

        public override Callout? Shout =>
            Done ? (Callout?)null
            : !frying ? pouring && oil >= 15 && oil <= 30 ? new Callout("지금 떼요!", "#a8dcb0") : (Callout?)null
            : heat > High ? new Callout("타기 직전!", "#ff9a7a")
            : heat >= Low ? new Callout("파 향이 올라와요!", "#a8dcb0")
            : (Callout?)null;

        public override void Art(PixelCanvas a) => FriedRiceArt.Pan(a, K.Time, new PanLook
        {
            Oil = oil / 20, Scallion = frying ? K.Rice.Scallion : 0, Fry = heat
        });

        public override void ArtTop(PixelCanvas a)
        {
            Mouth(out _, out _, out float bx, out float by, out float r);
            if (!frying || tilt > 0)
                a.BlitRotated(KitchenArt.Bottle, Mathf.Round(bx), Mathf.Round(by), r, -9, -22);
            if (Done)
                return;
            if (!frying && !pouring)
                a.Blit(KitchenArt.ArrowDown, 37, 40 + Bob(6, 2));
            else if (frying && heat >= Low * .8f)
                a.Blit(KitchenArt.ArrowDown, Pc.x - 3, Pc.y - 64 + Bob(6, 2));
        }
    }

    // ====================================================================== 3. egg, then rice, then toss
    internal sealed class EggRiceGame : RiceGame
    {
        private enum Phase { Crack, Rice, Stir }
        private const float Turns = 4, Low = .35f, High = .72f;
        private static readonly Vector2[] EggSpots = { new Vector2(268, 82), new Vector2(286, 112) };
        private static readonly Vector2 Bowl = new Vector2(268, 128);
        private Phase phase = Phase.Crack;
        private int eggs, eggScore = 100;
        private float set, turned, lastAngle, sound, started = -1, dump;
        private bool stirring;
        public EggRiceGame(KitchenContext k) : base(k) { }

        public override void Update(float dt, bool active)
        {
            dump = Mathf.Max(0, dump - dt);
            sound -= dt;
            if (!active)
                return;
            if (started < 0)
                started = K.Time;
            if (eggs > 0)
                set = Mathf.Min(1.4f, set + dt / (phase == Phase.Stir ? 1.6f : 2.6f));
            Smoke(dt, phase == Phase.Stir ? .8f : .4f, false);
            if (sound <= 0 && eggs > 0)
            {
                K.Play(Sfx.Sizzle);
                sound = 1.2f;
            }
        }

        public override void Down(Vector2 p)
        {
            if (Done)
                return;
            switch (phase)
            {
                case Phase.Crack:
                    if (Near(p, EggSpots[eggs].x, EggSpots[eggs].y, 16, 18) || p.x > 240)
                        Submit();
                    break;
                case Phase.Rice:
                    if (Near(p, Bowl.x, Bowl.y - 6, 30, 24) || p.x > 220)
                        Submit();
                    break;
                case Phase.Stir:
                    stirring = InPan(p);
                    lastAngle = Mathf.Atan2(p.y - Pc.y, p.x - Pc.x);
                    break;
            }
        }

        public override void Move(Vector2 p)
        {
            if (phase != Phase.Stir || !stirring || Done)
                return;
            float angle = Mathf.Atan2(p.y - Pc.y, p.x - Pc.x);
            float delta = Mathf.DeltaAngle(lastAngle * Mathf.Rad2Deg, angle * Mathf.Rad2Deg) * Mathf.Deg2Rad;
            lastAngle = angle;
            // Only real circles count, not jitter on the spot.
            if ((p - Pc).magnitude < 10)
                return;
            Stir(Mathf.Abs(delta) / (Mathf.PI * 2));
        }

        public override void Up(Vector2 p) => stirring = false;

        public override void Submit()
        {
            if (Done)
                return;
            switch (phase)
            {
                case Phase.Crack:
                    eggs++;
                    K.Play(Sfx.Plop);
                    for (int i = 0; i < 6; i++)
                        K.Parts.Emit(Pc.x + (R - .5f) * 30, Pc.y - 10, (R - .5f) * 30, -20 - R * 20, Hex("#fff6dc"), .4f, 160);
                    if (eggs == EggSpots.Length)
                        phase = Phase.Rice;
                    break;
                case Phase.Rice:
                    eggScore = set >= Low && set <= High ? 100 : set < Low ? 72 : set < 1.1f ? 72 : 50;
                    K.Rice.EggSet = set;
                    phase = Phase.Stir;
                    dump = .35f;
                    K.Play(Sfx.Plop);
                    for (int i = 0; i < 18; i++)
                        K.Parts.Emit(Pc.x + (R - .5f) * 30, Pc.y - 16, (R - .5f) * 50, -30 - R * 30, FriedRiceArt.Rice[3 + (int)(R * 2)], .5f, 220, 1,
                            Pc.y + R * 10, true);
                    break;
                case Phase.Stir:
                    Stir(.5f);
                    break;
            }
        }

        private void Stir(float amount)
        {
            float before = turned;
            turned = Mathf.Min(Turns, turned + amount);
            if (Mathf.FloorToInt(turned * 4) != Mathf.FloorToInt(before * 4))
            {
                K.Play(Sfx.Stir);
                for (int i = 0; i < 4; i++)
                    K.Parts.Emit(Pc.x + (R - .5f) * 50, Pc.y - 4, (R - .5f) * 40, -26 - R * 20, FriedRiceArt.Rice[3], .4f, 220, 1, Pc.y + R * 8, true);
            }

            if (turned >= Turns)
            {
                float seconds = K.Time - Mathf.Max(0, started);
                int score = (eggScore * 2 + TimeScore(seconds, 12, 22)) / 3;
                Finish(score, eggScore == 100 ? "달걀이 밥알 하나하나에 고루 입혀졌어요"
                    : set < Low ? "달걀이 조금 더 익은 뒤에 밥을 넣으면 고슬고슬해요" : "달걀이 반쯤 익었을 때 밥을 넣어 보세요",
                    eggScore == 100 ? Sfx.Perfect : Sfx.Ok);
            }
        }

        public override (int, string) Timeout()
        {
            K.Rice.EggSet = set;
            return (phase == Phase.Stir ? 40 + Mathf.RoundToInt(turned / Turns * 30) : 20, "달걀 → 밥 → 빙글빙글 볶기 순서예요");
        }

        public override void Skip() => K.Rice.EggSet = .5f;
        public override string Measure() => $"달걀 {eggs}개 · 밥 한 공기(약 200g)";

        public override void Gauges(List<Gauge> list)
        {
            if (phase == Phase.Stir)
            {
                list.Add(Gauge.Meter("볶기", turned / Turns, $"{Mathf.FloorToInt(turned)} / {Turns:0}바퀴"));
                return;
            }

            Gauge gauge = Gauge.Meter("달걀 익힘", set / 1.4f, eggs < EggSpots.Length ? $"달걀 {eggs} / {EggSpots.Length}" : "밥 넣을 때");
            gauge.Segmented = false;
            gauge.ZoneMin = Low / 1.4f;
            gauge.ZoneMax = High / 1.4f;
            gauge.ZoneLabel = "반숙";
            gauge.ZoneColor = Hex("#79b28c", .35f);
            list.Add(gauge);
        }

        public override Callout? Shout =>
            Done || phase != Phase.Rice ? (Callout?)null
            : set >= Low && set <= High ? new Callout("지금 밥을 넣어요!", "#a8dcb0")
            : set > High ? new Callout("달걀이 다 익어요!", "#ff9a7a")
            : (Callout?)null;

        public override void Art(PixelCanvas a)
        {
            float mix = Mathf.Clamp01(turned / Turns);
            FriedRiceArt.Pan(a, K.Time, new PanLook
            {
                Oil = 1, Scallion = K.Rice.Scallion, Fry = K.Rice.ScallionFry, Eggs = eggs, EggSet = set,
                Rice = phase == Phase.Stir ? 1 - dump : 0, Mix = mix
            });

            for (int i = eggs; i < EggSpots.Length; i++)
                a.Blit(FriedRiceArt.Egg, EggSpots[i].x - 9, EggSpots[i].y - 11);
            if (phase != Phase.Stir)
                a.Blit(FriedRiceArt.RiceBowl, Bowl.x - 23, Bowl.y - 20);
        }

        public override void ArtTop(PixelCanvas a)
        {
            if (Done)
                return;
            if (phase == Phase.Crack)
                a.Blit(KitchenArt.ArrowDown, EggSpots[eggs].x - 3, EggSpots[eggs].y - 32 + Bob(6, 2));
            else if (phase == Phase.Rice && set >= Low * .8f)
                a.Blit(KitchenArt.ArrowDown, Bowl.x - 3, Bowl.y - 44 + Bob(6, 2));
            else if (phase == Phase.Stir)
            {
                Vector2 tip = K.ShowTool ? Ptr
                    : Pc + new Vector2(Mathf.Cos(K.Time * 3) * 30, Mathf.Sin(K.Time * 3) * 18);
                a.Blit(KitchenArt.Turner, Mathf.Round(tip.x - 6), Mathf.Round(tip.y - 26));
            }
        }
    }

    // ====================================================================== 4. 간장 on the side of the pan
    internal sealed class SoyEdgeGame : RiceGame
    {
        private enum Phase { Push, Pour, Toss }
        private const float BottleX = 262, BottleY = 108, MaxSoy = 30, TossTime = 1.1f;
        private Phase phase = Phase.Push;
        private float shift, soy, tilt, keyPour, sound, toss, pushFrom = -1;
        private bool pouring;
        private bool Flowing => (pouring || keyPour > 0) && tilt > .8f;
        public SoyEdgeGame(KitchenContext k) : base(k) { }

        private void Mouth(out float x, out float y, out float bx, out float by, out float r)
        {
            float e = tilt * tilt * (3 - 2 * tilt);
            bx = Lerp(BottleX, BottleX - 8, e);
            by = Lerp(BottleY, BottleY - 40, e);
            r = Lerp(0, -1.9f, e);
            x = bx + Mathf.Sin(r) * 27;
            y = by - Mathf.Cos(r) * 27;
        }

        private float Puddle => phase == Phase.Toss ? soy / 15 * (1 - toss / TossTime) : soy / 15;

        public override void Update(float dt, bool active)
        {
            sound -= dt;
            keyPour = Mathf.Max(0, keyPour - dt);
            tilt = Clamp(tilt + (pouring || keyPour > 0 ? dt * 4.5f : -dt * 3.5f), 0, 1);
            if (!active)
                return;
            if (phase == Phase.Pour && shift < 1)
                shift = Mathf.Min(1, shift + dt * 4);

            if (phase == Phase.Pour && Flowing)
            {
                if (pouring)
                    soy = Mathf.Min(MaxSoy, soy + dt * 9);
                Mouth(out float mx, out float my, out _, out _, out _);
                if (R < .8f)
                    // The stream arcs left onto the empty side of the pan, where the puddle is.
                    K.Parts.Emit(mx + (R - .5f), my, -120 + (R - .5f) * 10, 30, Soy3, .6f, 240, 1, Pc.y + 4 + R * 4, true);
                if (sound <= 0)
                {
                    // 치익: the 간장 hits the hot, empty side of the pan.
                    K.Play(Sfx.Sizzle);
                    sound = .5f;
                }
            }

            if (soy > 0 && phase != Phase.Toss)
                for (int i = 0; i < 2; i++)
                    if (R < dt * 12)
                        K.Parts.Emit(Pc.x + 34 + (R - .5f) * 20, Pc.y, (R - .5f) * 6, -16 - R * 8, Rgba(235, 225, 210, .4f), 1, -5, 2,
                            float.NaN, false, true);

            if (phase != Phase.Toss)
                return;
            toss += dt;
            shift = Mathf.Max(0, 1 - toss / TossTime * 1.4f);
            if (R < dt * 30)
                K.Parts.Emit(Pc.x + (R - .5f) * 60, Pc.y - 6, (R - .5f) * 50, -40 - R * 30, FriedRiceArt.Rice[3], .5f, 260, 1, Pc.y + R * 10, true);
            if (toss >= TossTime)
                Grade();
        }

        private static readonly Color32 Soy3 = FriedRiceArt.Soy[3];

        public override void Down(Vector2 p)
        {
            if (Done)
                return;
            if (phase == Phase.Push && InPan(p))
                pushFrom = p.x;
            else if (phase == Phase.Pour && (Near(p, BottleX, BottleY, 30, 36) || p.x > 220))
                pouring = true;
        }

        public override void Move(Vector2 p)
        {
            if (phase != Phase.Push || pushFrom < 0)
                return;
            shift = Mathf.Clamp01((pushFrom - p.x) / 28);
            if (shift >= 1)
                StartPour();
        }

        public override void Up(Vector2 p)
        {
            if (phase == Phase.Push)
            {
                if (shift >= .6f)
                    StartPour();
                else
                    shift = 0;
                pushFrom = -1;
                return;
            }

            if (!pouring)
                return;
            pouring = false;
            if (soy >= 5)
                StartToss();
        }

        public override void Submit()
        {
            if (Done)
                return;
            if (phase == Phase.Push)
            {
                // Keyboard: the rice slides over on its own.
                pushFrom = -2;
                StartPour();
            }
            else if (phase == Phase.Pour)
            {
                keyPour = .4f;
                soy += 5;
                if (soy >= 15)
                    StartToss();
            }
        }

        private void StartPour()
        {
            phase = Phase.Pour;
            pushFrom = -1;
            K.Play(Sfx.Stir);
        }

        private void StartToss()
        {
            phase = Phase.Toss;
            pouring = false;
            toss = 0;
            K.Play(Sfx.Flip);
        }

        private void Grade()
        {
            K.Rice.Soy = soy;
            int score = soy >= 10 && soy <= 20 ? 100 : soy >= 6 && soy <= 26 ? 72 : 45;
            Finish(score, score == 100 ? "치익! 눌은 간장 향이 밥에 고루 뱄어요"
                : soy < 10 ? "간장이 조금 부족해요. 1큰술(15ml)쯤이 좋아요" : "간장이 많아 조금 짜요. 1큰술(15ml)쯤이 좋아요",
                score == 100 ? Sfx.Perfect : Sfx.Ok);
        }

        public override (int, string) Timeout()
        {
            K.Rice.Soy = soy;
            return (phase == Phase.Push ? 20 : 45, "밥을 왼쪽으로 밀고, 빈 자리에 간장을 둘러요");
        }

        public override void Skip() => K.Rice.Soy = 15;
        public override string Measure() => $"간장 {soy:0}ml · 팬 한쪽에 눌려 붓기";

        public override void Gauges(List<Gauge> list)
        {
            if (phase == Phase.Push)
            {
                list.Add(Gauge.Meter("밥 밀기", shift, shift >= 1 ? "자리 완성" : "왼쪽으로"));
                return;
            }

            list.Add(Measuring("간장", soy, MaxSoy, 10, 20, "1큰술 안팎"));
        }

        public override Callout? Shout =>
            Done || phase != Phase.Pour || !pouring ? (Callout?)null
            : soy >= 10 && soy <= 20 ? new Callout("지금 떼요!", "#a8dcb0")
            : soy > 20 ? new Callout("짜져요!", "#ff9a7a")
            : (Callout?)null;

        public override void Art(PixelCanvas a)
        {
            float mixed = phase == Phase.Toss ? Mathf.Clamp01(toss / TossTime) : 0;
            FriedRiceArt.Pan(a, K.Time, new PanLook
            {
                Oil = 1, Scallion = K.Rice.Scallion, Fry = K.Rice.ScallionFry, Eggs = 2, EggSet = 1, Rice = 1, Mix = 1,
                Shift = shift, Puddle = Mathf.Max(0, Puddle), Soy = mixed * Mathf.Clamp01(soy / 15)
            });
        }

        public override void ArtTop(PixelCanvas a)
        {
            if (phase == Phase.Pour || tilt > 0)
            {
                Mouth(out _, out _, out float bx, out float by, out float r);
                a.BlitRotated(UdonArt.TsuyuBottle, Mathf.Round(bx), Mathf.Round(by), r, -11, -27);
            }

            if (Done)
                return;
            if (phase == Phase.Push)
            {
                a.Blit(UdonArt.ArrowLeft, Pc.x - 10 + Bob(6, 3), Pc.y - 40);
                if (K.ShowTool)
                    a.Blit(KitchenArt.Turner, Mathf.Round(Ptr.x - 6), Mathf.Round(Ptr.y - 26));
            }
            else if (phase == Phase.Pour && !pouring && tilt <= 0)
                a.Blit(KitchenArt.ArrowDown, BottleX - 3, BottleY - 50 + Bob(6, 2));
        }
    }
}
