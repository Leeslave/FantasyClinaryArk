using System;
using UnityEngine;
using static FantasyClinaryArk.Px;

namespace FantasyClinaryArk
{
    /// <summary>
    /// What the 심야식당 pan grills (C01 비엔나 소시지, C08 명란젓 구이, C21 베이컨) share: the frying pan on its burner, the
    /// four-step flame knob (약불 · 중약불 · 중불 · 센불) and the oil or rendered fat in the pan.
    /// </summary>
    internal static class GrArt
    {
        // The selected grill courses use the same wooden work surface as the other lab kitchens.
        public static void Counter(PixelCanvas a)
        {
            for (int y = 84; y < 180; y++)
            for (int x = 0; x < 320; x++)
                a.Blend(x, y, y % 27 == 3 ? Hex("#663c29") :
                    DongpoArt.Shade(Hex("#b8865a"), .76f + (Hash(x / 7, y / 3) - .5f) * .13f, x, y));
        }

        public static readonly Vector2 PanC = new Vector2(124, 106), KnobAt = new Vector2(30, 156), ClockAt = new Vector2(36, 80);
        public const float PanRx = 64, PanRy = 25;

        public static string FireOf(float v) => v <= 0 ? "꺼짐" : v < 2 ? "약불" : v < 3 ? "중약불" : v < 4 ? "중불" : "센불";

        /// <summary>How fast the pan browns at each flame step (중약불 = 1).</summary>
        public static float HeatOf(float fire) => fire <= 0 ? 0 : fire < 2 ? .7f : fire < 3 ? 1 : fire < 4 ? 1.3f : 1.7f;

        /// <summary>The flame phase: each tap turns the knob one step.</summary>
        public static Phase Fire(Action<float> set, int want, string under, string over) => new Phase
        {
            Key = "fire", Label = "불 조절 (한 칸씩)", Max = 4, Lo = want, Hi = want, Zone = FireOf(want), Sound = Sfx.Tick, Act = .3f,
            Set = set, Text = v => FireOf(v), Note = v => v < want ? under : over
        };

        /// <summary>The pan on its burner, the knob beside it.</summary>
        public static void Stove(PixelCanvas a, float fire, float time, float cx = -1, float cy = -1)
        {
            if (cx < 0)
            {
                cx = PanC.x;
                cy = PanC.y;
            }

            PuddingArt.Burner(a, cx, cy + 10, PanRx - 14, PanRy - 7, fire > 0, time);
            EggplantArt.Pan(a, cx, cy, PanRx, PanRy);
            KimchiJeonArt.Knob(a, KnobAt.x, KnobAt.y, Mathf.RoundToInt(Mathf.Clamp(fire, 0, 4)));
        }

        /// <summary>A thin film of oil (or rendered fat, <paramref name="fat"/>) in the pan; it shimmers once hot.</summary>
        public static void Oil(PixelCanvas a, float level, float heat, float time, float cx = -1, float cy = -1) =>
            EggplantArt.Oil(a, cx < 0 ? PanC.x : cx, cy < 0 ? PanC.y : cy, PanRx, PanRy, level, heat, time);

        /// <summary>Little spits of fat jumping off something sizzling.</summary>
        public static void Spits(PixelCanvas a, float cx, float cy, float w, float amount, float time, int seed)
        {
            for (int i = 0; i < 8 * amount; i++)
            {
                float t = Mathf.Repeat(time * 1.3f + Hash(i, seed), 1);
                float x = cx + (Hash(seed, i) - .5f) * w, y = cy - Mathf.Sin(t * Mathf.PI) * (6 + Hash(i * 3, seed) * 8);
                a.FillRect(Mathf.Round(x), Mathf.Round(y), 1, 1, Hex("#fff0c0"), 1 - t * .5f);
            }
        }

        /// <summary>A plain white rectangular dish with rounded corners and a blue line round the rim (for fish and bacon).</summary>
        public static void LongPlate(PixelCanvas a, float cx, float cy, float w, float h)
        {
            float x0 = Mathf.Round(cx - w / 2), y0 = Mathf.Round(cy - h / 2);
            a.FillRect(x0 + 4, y0 + h + 1, w, 4, Rgba(0, 0, 0, .3f));
            for (int y = (int)y0 - 1; y <= y0 + h + 2; y++)
            for (int x = (int)x0 - 1; x <= x0 + w; x++)
            {
                float dx = Mathf.Max(0, Mathf.Max(x0 + 6 - x, x - (x0 + w - 7))), dy = Mathf.Max(0, Mathf.Max(y0 + 6 - y, y - (y0 + h - 7)));
                float d = Mathf.Sqrt(dx * dx + dy * dy);
                if (d > 7)
                    continue;
                if (d > 6 || y > y0 + h)
                {
                    a.Blend(x, y, KitchenArt.Out);
                    continue;
                }

                bool rim = d > 4.2f || x < x0 + 2 || x > x0 + w - 3 || y < y0 + 2 || y > y0 + h - 3;
                bool line = !rim && (d > 3.2f || Mathf.Abs(x - (x0 + 3)) < .5f || Mathf.Abs(x - (x0 + w - 4)) < .5f || Mathf.Abs(y - (y0 + 3)) < .5f || Mathf.Abs(y - (y0 + h - 4)) < .5f);
                Color32 c = line ? Hex("#4a6a9a") : Sh(KitchenArt.Ceram, rim ? .98f : .86f - (y - y0) / h * .08f, x, y);
                a.Blend(x, y, c);
            }
        }
    }
}
