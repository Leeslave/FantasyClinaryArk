using UnityEngine;
using static FantasyClinaryArk.Px;

namespace FantasyClinaryArk
{
    /// <summary>
    /// The kitchen's electric oven seen from the front, shared by every recipe that bakes (피자, 풀드포크, 푸딩):
    /// a control strip with a temperature dial and a light, and a big glass door through which the two racks,
    /// the glowing top and bottom elements and whatever is baking can be seen. Callers draw the food between
    /// <see cref="Back"/> and <see cref="Front"/>, at <see cref="RackY"/>.
    /// </summary>
    internal static class OvenArt
    {
        public const float X0 = 34, Y0 = 16, W = 216, H = 158;
        public const float WinX0 = 52, WinY0 = 58, WinX1 = 232, WinY1 = 160;
        public static float Cx => (WinX0 + WinX1) / 2;
        public static readonly Vector2 Dial = new Vector2(214, 36);
        public static float RackY(bool upper) => upper ? 96 : 136;

        private static readonly Color32[] Body = Ramp("#2a2a30", "#3a3a42", "#4c4c56", "#62626e", "#7c7c88", "#9a9aa6");
        private static readonly Color32[] Cavity = Ramp("#0f0d0e", "#1b1717", "#272020", "#352b28");
        private static PixelSprite shell;

        /// <summary>
        /// The oven shell (cached) and its inside: back wall, the elements glowing with <paramref name="heat"/> 0-1,
        /// the light, and the two racks.
        /// </summary>
        public static void Back(PixelCanvas a, float heat, bool light, float time)
        {
            shell ??= Make((int)W, (int)H, (x, y) =>
            {
                float X = x + X0, Y = y + Y0;
                bool win = X >= WinX0 && X < WinX1 && Y >= WinY0 && Y < WinY1;
                if (win)
                    return None;
                float u = x / W, v = y / H;
                // Control strip.
                if (Y < 50)
                {
                    float l = .7f - u * .25f - (Y - Y0) / 34f * .15f;
                    if (Y == Y0 + 1)
                        l += .2f;
                    return Sh(Body, l, x, y);
                }

                // Door frame with a handle bar across the top.
                if (Y >= 50 && Y < 56)
                    return Y < 52 ? Sh(KitchenArt.Steel, .9f - u * .4f, x, y) : Sh(KitchenArt.Steel, .55f - u * .3f, x, y);
                float frame = .58f - u * .26f - v * .1f;
                if (X == WinX0 - 1 || Y == WinY0 - 1)
                    frame -= .25f;
                if (X == WinX1 || Y == WinY1)
                    frame += .15f;
                return Sh(Body, frame, x, y);
            }, KitchenArt.Out);

            // Inside.
            for (int y = (int)WinY0; y < WinY1; y++)
            for (int x = (int)WinX0; x < WinX1; x++)
            {
                float u = (x - WinX0) / (WinX1 - WinX0), v = (y - WinY0) / (WinY1 - WinY0);
                float l = .35f + (light ? .3f : 0) - Mathf.Abs(u - .5f) * .4f - Mathf.Abs(v - .45f) * .3f;
                Color32 c = Sh(Cavity, l, x, y);
                // Warm light from the lamp and the elements.
                c = Mix(c, Hex("#ffb060"), Mathf.Clamp01(heat * .18f * (1 - Mathf.Abs(u - .5f))));
                a.Blend(x, y, c);
            }

            // Elements top and bottom: zig-zag wires, dull grey cold, orange-red hot.
            for (int e = 0; e < 2; e++)
            {
                float ey = e == 0 ? WinY0 + 5 : WinY1 - 6;
                for (int x = (int)WinX0 + 8; x < WinX1 - 8; x++)
                {
                    int dy = ((x / 6) & 1) == 0 ? (x % 6) / 2 : 2 - (x % 6) / 2;
                    float flick = .85f + .15f * Mathf.Sin(time * 3 + x * .3f);
                    Color32 hot = Mix(Hex("#ff6a2a"), Hex("#ffd27a"), (dy == 0 ? .5f : 0) * heat);
                    Color32 c = Mix(Hex("#5a5560"), hot, Mathf.Clamp01(heat * flick));
                    a.FillRect(x, ey + dy, 1, 1, c);
                    if (heat > .3f)
                        a.FillRect(x, ey + dy + 1, 1, 1, Hex("#ff8a3a"), heat * .25f);
                }
            }

            // Racks: thin chrome bars.
            for (int r = 0; r < 2; r++)
            {
                float ry = RackY(r == 0) + 4;
                a.FillRect(WinX0 + 2, ry, WinX1 - WinX0 - 4, 1, Hex("#8a8c96"));
                a.FillRect(WinX0 + 2, ry + 1, WinX1 - WinX0 - 4, 1, Hex("#3a3a42"));
                for (int x = (int)WinX0 + 6; x < WinX1 - 4; x += 10)
                    a.FillRect(x, ry - 3, 1, 4, Hex("#6a6c76"), .6f);
            }

            if (light)
                a.Ellipse(WinX1 - 14, WinY0 + 8, 3, 2, Hex("#fff0b0"));
        }

        /// <summary>The door glass, frame, handle and controls over the food; <paramref name="open"/> 0 shut … 1 open.</summary>
        public static void Front(PixelCanvas a, float temp, bool on, float time, float open = 0)
        {
            // Glass: a faint tint and a diagonal reflection, gone when the door is open.
            if (open < .5f)
                for (int y = (int)WinY0; y < WinY1; y++)
                for (int x = (int)WinX0; x < WinX1; x++)
                {
                    a.Blend(x, y, Hex("#2a3438"), .22f);
                    float d = (x - WinX0) - (y - WinY0) * .8f;
                    if (d > 18 && d < 30 || d > 36 && d < 40)
                        a.Blend(x, y, Color.white, .07f);
                }

            a.Blit(shell, X0, Y0);
            if (open > 0)
            {
                // The door swung down: a dark slab across the bottom.
                float dh = 14 * open;
                a.FillRect(X0 - 4, WinY1 - 2, W + 8, dh + 4, KitchenArt.Out);
                a.FillRect(X0 - 3, WinY1 - 1, W + 6, dh + 2, Sh(Body, .45f, 0, 0));
                a.FillRect(X0 - 3, WinY1 - 1, W + 6, 1, Sh(Body, .8f, 0, 0));
            }

            // Handle.
            a.FillRect(X0 + 26, 50, W - 52, 4, KitchenArt.Out);
            a.FillRect(X0 + 27, 51, W - 54, 2, KitchenArt.Steel[4]);
            a.FillRect(X0 + 27, 51, W - 54, 1, KitchenArt.Steel[5]);
            // Function knob on the left and the temperature dial on the right; the power light between.
            Knob(a, new Vector2(64, 33), 0);
            Knob(a, Dial, Mathf.Lerp(-2.4f, 2.4f, Mathf.InverseLerp(50, 250, temp)));
            for (int i = 0; i <= 8; i++)
            {
                float ang = Mathf.Lerp(-2.4f, 2.4f, i / 8f) - Mathf.PI / 2;
                a.FillRect(Mathf.Round(Dial.x + Mathf.Cos(ang) * 14), Mathf.Round(Dial.y + Mathf.Sin(ang) * 14), 1, 1, i == 7 ? Hex("#ffb060") : Hex("#9a9aa6"));
            }

            a.Ellipse(186, 33, 2.5f, 2.5f, KitchenArt.Out);
            a.Ellipse(186, 33, 1.6f, 1.6f, on ? Mix(Hex("#ff7040"), Hex("#ffd0a0"), .5f + .5f * Mathf.Sin(time * 4)) : Hex("#4a2020"));
            // A display window with the set temperature as a bar.
            a.FillRect(96, 26, 72, 14, KitchenArt.Out);
            a.FillRect(97, 27, 70, 12, Hex("#141a14"));
            int seg = Mathf.RoundToInt(Mathf.InverseLerp(50, 250, temp) * 20);
            for (int i = 0; i < 20; i++)
                a.FillRect(99 + i * 3.3f, 30, 2, 6, i < seg ? i >= 17 ? Hex("#ff9a50") : Hex("#9fe08a") : Hex("#22301f"));
        }

        private static void Knob(PixelCanvas a, Vector2 c, float angle)
        {
            a.Ellipse(c.x, c.y + 1, 11, 11, KitchenArt.Out);
            a.Ellipse(c.x, c.y, 10, 10, Sh(KitchenArt.Steel, .55f, 0, 0));
            a.Ellipse(c.x - 1, c.y - 1, 8, 8, Sh(KitchenArt.Steel, .8f, 0, 0));
            a.Ellipse(c.x - 2, c.y - 3, 3, 2, KitchenArt.Steel[5]);
            float ang = angle - Mathf.PI / 2;
            for (int i = 2; i < 8; i++)
                a.FillRect(Mathf.Round(c.x + Mathf.Cos(ang) * i), Mathf.Round(c.y + Mathf.Sin(ang) * i), 1, 1, KitchenArt.Out);
        }

        /// <summary>Heat shimmer and a soft glow over the window while the oven is on.</summary>
        public static void Glow(PixelCanvas a, float heat, float time)
        {
            if (heat <= 0)
                return;
            for (int i = 0; i < 6; i++)
            {
                float y = WinY0 + 14 + i * 14 + Mathf.Sin(time * 2 + i) * 2;
                for (int x = (int)WinX0 + 10; x < WinX1 - 10; x += 2)
                    a.Blend(x, Mathf.RoundToInt(y + Mathf.Sin(x / 7f + time * 3) * 1.5f), Hex("#ffd8a0"), .06f * heat);
            }
        }
    }
}
