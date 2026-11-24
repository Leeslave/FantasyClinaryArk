using System;
using UnityEngine;
using static FantasyClinaryArk.Px;

namespace FantasyClinaryArk
{
    /// <summary>
    /// What the dedicated recipe courses (피자, 풀드포크, 티라미수, 푸딩) share: zone gauges the autoplay pilot can
    /// read, the "stopped pressing" rule that ends a counted phase, grading, and a few props drawn the same way
    /// everywhere (a steel bowl, a chef's knife, a hand, flour dust on the counter).
    /// </summary>
    internal abstract class LabGame : RiceGame
    {
        protected float idle = 9;
        private static PixelSprite handDown;

        protected LabGame(KitchenContext k) : base(k) { }

        /// <summary>Tells the course the state changed (refreshes the measure line).</summary>
        protected abstract void Commit();

        protected void Grade(int score, string note)
        {
            if (Done)
                return;
            Commit();
            score = Mathf.Clamp(score, 0, 100);
            Finish(score, note, score >= 90 ? Sfx.Perfect : Sfx.Ok);
        }

        /// <summary>A counted phase is over once its amount reaches the zone and the player has stopped pressing.</summary>
        protected bool Settled(float value, float low) => value >= low - 1e-3f && idle > 1.1f;

        protected static int Band(float value, float low, float high, float wideLow, float wideHigh, int mid = 75, int far = 45) =>
            value >= low - 1e-3f && value <= high + 1e-3f ? 100 : value >= wideLow && value <= wideHigh ? mid : far;

        protected static Gauge Zone(string label, float value, float max, float low, float high, string valueText, string zone)
        {
            Gauge g = Gauge.Meter(label, Mathf.Clamp01(value / max), valueText);
            g.Segmented = false;
            g.ZoneMin = low / max;
            g.ZoneMax = high / max;
            g.ZoneLabel = zone;
            g.ZoneColor = Hex("#79b28c", .35f);
            return g;
        }

        protected static Gauge Plain(string label, float fill, string text)
        {
            Gauge g = Gauge.Meter(label, Mathf.Clamp01(fill), text);
            g.Segmented = false;
            return g;
        }

        protected void Arrow(PixelCanvas a, float x, float y) => a.Blit(KitchenArt.ArrowDown, Mathf.Round(x - 3), Mathf.Round(y - 9 + Bob(6, 2)));

        /// <summary>Particles thrown from one point to land on another, like a handful of topping.</summary>
        protected void Toss(Vector2 from, Vector2 to, Color32 col, int n, float spread)
        {
            const float t = .42f, g = 300;
            for (int i = 0; i < n; i++)
            {
                Vector2 land = to + new Vector2((R - .5f) * spread, (R - .5f) * spread * .6f);
                float vx = (land.x - from.x) / t, vy = (land.y - from.y - .5f * g * t * t) / t;
                K.Parts.Emit(from.x, from.y, vx, vy, col, t + .05f, g, 1, land.y, true);
            }
        }

        /// <summary>A hand seen from above pressing down, the same hand the 감자전 uses.</summary>
        protected static PixelSprite HandDown => handDown ??= FlipY(KitchenArt.Hand);

        /// <summary>
        /// A stainless bowl: the rim, the inside, whatever <paramref name="inside"/> draws, then the front lip over
        /// it so the contents sit in the bowl.
        /// </summary>
        protected static void SteelBowl(PixelCanvas a, float cx, float cy, float rx, float ry, float depth, Action<PixelCanvas> inside = null)
        {
            float irx = rx - 3, iry = ry - 2;
            bool Body(int x, int y)
            {
                float nx = (x + .5f - cx) / rx;
                float e = nx * nx + Sq((y + .5f - cy) / ry);
                if (e <= 1)
                    return true;
                return y + .5f >= cy && nx * nx + Sq((y + .5f - cy) / (ry + depth)) <= 1 && Mathf.Abs(nx) <= 1;
            }

            a.Ellipse(cx + 3, cy + depth + ry * .3f, rx * .8f, ry * .5f, Rgba(0, 0, 0, .25f));
            for (int y = Mathf.FloorToInt(cy - ry - 1); y <= cy + ry + depth + 1; y++)
            for (int x = Mathf.FloorToInt(cx - rx - 1); x <= cx + rx + 1; x++)
            {
                if (!Body(x, y))
                {
                    if (Body(x - 1, y) || Body(x + 1, y) || Body(x, y - 1) || Body(x, y + 1))
                        a.Blend(x, y, KitchenArt.Out);
                    continue;
                }

                float u = (x + .5f - cx) / rx, ei = Sq((x + .5f - cx) / irx) + Sq((y + .5f - cy - 1) / iry);
                float er = Sq(u) + Sq((y + .5f - cy) / ry);
                Color32 c;
                if (ei <= 1)
                    c = Sh(KitchenArt.Steel, .32f + (y - cy) / ry * .22f - u * .12f, x, y);
                else if (er <= 1)
                    c = Sh(KitchenArt.Steel, .9f - u * .3f - (y > cy ? .1f : 0), x, y);
                else
                    c = Sh(KitchenArt.Steel, .62f - u * .4f - (y - cy) / (ry + depth) * .25f + (Mathf.Abs(u + .5f) < .08f ? .25f : 0), x, y);
                a.Blend(x, y, c);
            }

            if (inside == null)
                return;
            inside(a);
            // Front lip over the contents.
            for (int y = Mathf.FloorToInt(cy); y <= cy + ry + 1; y++)
            for (int x = Mathf.FloorToInt(cx - rx); x <= cx + rx; x++)
            {
                float u = (x + .5f - cx) / rx;
                float er = Sq(u) + Sq((y + .5f - cy) / ry), ei = Sq((x + .5f - cx) / irx) + Sq((y + .5f - cy - 1) / iry);
                if (er <= 1 && ei > 1)
                    a.Blend(x, y, Sh(KitchenArt.Steel, .82f - u * .3f, x, y));
                else if (er > 1 && er < 1.12f && y > cy)
                    a.Blend(x, y, KitchenArt.Out);
            }
        }

        /// <summary>A chef's knife standing blade-down with its edge at (<paramref name="x"/>, <paramref name="y"/>).</summary>
        protected static void Knife(PixelCanvas a, float x, float y)
        {
            x = Mathf.Round(x - 7);
            float y0 = Mathf.Round(y - 30);
            a.FillRect(x - 1, y0 - 1, 10, 32, KitchenArt.Out);
            for (int i = 0; i < 30; i++)
            {
                int bw = i < 24 ? 8 : 8 - (i - 24);
                a.FillRect(x, y0 + i, bw, 1, Sh(KitchenArt.Steel, .82f - i * .01f, 0, i));
                a.FillRect(x, y0 + i, 1, 1, KitchenArt.Steel[5]);
                a.FillRect(x + bw - 1, y0 + i, 1, 1, KitchenArt.Steel[1]);
            }

            a.FillRect(x - 1, y0 - 18, 10, 18, KitchenArt.Out);
            a.FillRect(x, y0 - 17, 8, 16, Sh(KitchenArt.Wood, .42f, 0, 0));
            a.FillRect(x, y0 - 17, 2, 16, Sh(KitchenArt.Wood, .7f, 0, 0));
            a.FillRect(x + 3, y0 - 13, 2, 2, KitchenArt.Steel[4]);
            a.FillRect(x + 3, y0 - 6, 2, 2, KitchenArt.Steel[4]);
        }

        /// <summary>Flour dusted over the counter where the dough is worked.</summary>
        protected static void Dusting(PixelCanvas a, float cx, float cy, float rx, float ry)
        {
            for (int y = Mathf.Max(66, Mathf.FloorToInt(cy - ry)); y <= cy + ry; y++)
            for (int x = Mathf.FloorToInt(cx - rx); x <= cx + rx; x++)
            {
                float e = Sq((x + .5f - cx) / rx) + Sq((y + .5f - cy) / ry);
                if (e > 1)
                    continue;
                float n = Vn(x / 3f + 3, y / 2f);
                if (n > .5f + e * .4f)
                    a.Blend(x, y, Hex("#f6f1e6"), .16f + .14f * (1 - e));
                if (Hash(x * 3, y * 7) < .09f * (1 - e * e))
                    a.Blend(x, y, Hex("#fffdf6"), .55f);
            }
        }
    }
}
