using System;
using UnityEngine;
using static FantasyClinaryArk.Px;

namespace FantasyClinaryArk
{
    /// <summary>A03 close-up teaching: actual workpiece rotation, anchored cuts, and uncompressed remainders.</summary>
    internal static class DetailedPrepArt
    {
        private static PixelSprite board;
        private static readonly Color32 Mark = Hex("#8fc9b1"), Groove = Hex("#aaa17a");
        private const float Cx = 113, Cy = 105;

        private static int Visible(PrepVegetable v, string field, string action, float t)
        {
            int n = Mathf.RoundToInt(v.V(field));
            return action == field && t >= 0 && t < .5f ? Mathf.Max(0, n - 1) : n;
        }
        private static float Angle(PrepVegetable v, string action, float t) =>
            action.StartsWith("rotate", StringComparison.Ordinal) && t >= 0 ? Mathf.SmoothStep(0, Mathf.PI / 2, t) : v.V(v.Zucchini && v.V("nextHalf") >= 1 ? "rotate2" : "rotate") >= 1 ? Mathf.PI / 2 : 0;
        internal static float OnionCutY(PrepVegetable v, int index) => 85 + (index + 1) * 38f / (v.Cuts + 1);
        internal static float CrossY(PrepVegetable v, int completed) => 139 - (completed + 1) * 64f / (v.Zucchini ? 6 : v.CrossCuts);

        internal static void Scene(PixelCanvas a, VegetablePrepState state, string action, float t)
        {
            var v = state.Vegetable;
            a.Blit(board ??= KitchenArt.CuttingBoard(198, 96), 13, 58);
            FinalArt.Plate(a, 179, 130, 21, 12);
            if (v.DetailedDice) Onion(a, v, action, t); else Zucchini(a, v, action, t);
            for (int i = 0; i < state.Current; i++)
            {
                var previous = state.Items[i];
                FinalArt.Plate(a, 35 + i * 45, 149, 19, 9);
                VegetablePrepArt.Prepared(a, previous, 35 + i * 45, 147, Mathf.RoundToInt(previous.V("cut")), Mathf.RoundToInt(previous.V("cross")), true, .65f);
            }
        }

        private static PixelSprite Enlarge(PixelSprite s, int scale)
        {
            var r = new PixelSprite(s.W * scale, s.H * scale);
            for (int y = 0; y < r.H; y++) for (int x = 0; x < r.W; x++) r.Px[y * r.W + x] = s.Px[y / scale * s.W + x / scale];
            return r;
        }

        private static void Rotated(PixelCanvas a, PixelSprite s, float cx, float cy, float angle, float bottom = 999)
        {
            float co = Mathf.Cos(angle), si = Mathf.Sin(angle);
            int rx = Mathf.CeilToInt((Mathf.Abs(co) * s.W + Mathf.Abs(si) * s.H) / 2), ry = Mathf.CeilToInt((Mathf.Abs(si) * s.W + Mathf.Abs(co) * s.H) / 2);
            for (int y = -ry; y <= ry; y++) for (int x = -rx; x <= rx; x++)
            {
                if (cy + y > bottom) continue;
                int sx = Mathf.FloorToInt(co * x + si * y + s.W / 2f), sy = Mathf.FloorToInt(-si * x + co * y + s.H / 2f);
                if ((uint)sx < s.W && (uint)sy < s.H) a.Blend(Mathf.RoundToInt(cx + x), Mathf.RoundToInt(cy + y), s.Px[sy * s.W + sx]);
            }
        }

        private static void Onion(PixelCanvas a, PrepVegetable v, string action, float t)
        {
            bool halved = Visible(v, "halve", action, t) >= 1, collected = v.V("collect") >= 1;
            int cut = Visible(v, "cut", action, t), cross = Visible(v, "cross", action, t);
            if (!halved)
                VegetableSprites.Draw(a, v.V("peel") >= 1 ? "OnionPeeled" : "OnionWhole", Cx, Cy, 2);
            else
            {
                VegetableSprites.Draw(a, "OnionFace", 43, 108); // unused half never enters the diced pile
                if (!collected)
                {
                    if (v.V("place") < 1 || action == "place" && t >= 0 && t < .5f)
                    {
                        VegetableSprites.Draw(a, "OnionFace", Cx, Cy, 2);
                        VegetablePrepArt.Waste(a, v);
                        return;
                    }
                    var s = Enlarge(VegetableSprites.Get("OnionHalf"), 2);
                    // Knife grooves stay attached to this SAME onion as it turns.
                    for (int i = 0; i < cut; i++)
                    {
                        int y = Mathf.RoundToInt(OnionCutY(v, i) - Cy + s.H / 2f);
                        for (int x = 10; x < s.W - 2; x++)
                            if ((uint)y < s.H && s.Px[y * s.W + x].a > 0) s.Px[y * s.W + x] = Groove;
                    }
                    float bottom = cross > 0 ? CrossY(v, cross - 1) : 999;
                    if (v.V("rootend") < 1 || cross < v.CrossCuts) Rotated(a, s, Cx, Cy, Angle(v, action, t), bottom);
                    if (v.V("rootend") < 1)
                    {
                        if (v.V("rotate") >= 1 && action != "rotate")
                        { a.FillRect(109, 69, 7, 4, Hex("#ad9163")); FinalArt.Line(a, 112, 69, 111, 64, Hex("#876342")); }
                        else if (v.V("rotate") < 1)
                        { a.FillRect(76, 102, 4, 7, Hex("#ad9163")); FinalArt.Line(a, 76, 105, 70, 103, Hex("#876342")); }
                    }
                }
            }
            VegetablePrepArt.Waste(a, v);
            if (action == "cut" && cut < v.Cuts)
                Dashed(a, 86, OnionCutY(v, cut), 146, OnionCutY(v, cut));
            if (action == "cross" && cross < v.CrossCuts)
                Dashed(a, 88, CrossY(v, cross), 139, CrossY(v, cross));
            // Newly detached small pieces grow; the remaining half is clipped, never squeezed smaller.
            int n = cross * 9;
            float px = action == "collect" && t >= 0 ? Mathf.Lerp(169, 178, t) : collected ? 178 : 169;
            float py = action == "collect" && t >= 0 ? Mathf.Lerp(137, 126, t) : collected ? 126 : 137;
            for (int i = 0; i < n; i++)
            {
                float x = px + (i % 9 - 4) * 4, y = py - i / 9 * 2.1f;
                if (action == "cross" && t >= .5f && i >= n - 9)
                { float f = (t - .5f) * 2; x = Mathf.Lerp(90 + i % 9 * 6, x, f); y = Mathf.Lerp(CrossY(v, cross - 1) + 4, y, f) - Mathf.Sin(f * Mathf.PI) * 4; }
                VegetableSprites.Draw(a, "OnionDice", x, y);
            }
        }

        private static PixelSprite Plank(int w, int h, bool skin)
        {
            if (w == 53) return GangZucchiniArt.HalfRemainder(h);
            if (w == 28) return GangZucchiniArt.Shape("03_zucchini_half_face", w, h);
            return GangZucchiniArt.Shape(h <= 5 ? "06_zucchini_stick" : "05_zucchini_plank", w, h);
        }

        private static void Zucchini(PixelCanvas a, PrepVegetable v, string action, float t)
        {
            bool second = v.V("nextHalf") >= 1;
            string suffix = second ? "2" : "";
            int slabs = Visible(v, "slabs" + suffix, action, t), strips = Visible(v, "strips" + suffix, action, t), cross = Visible(v, "cross" + suffix, action, t);
            if (action.EndsWith("2", StringComparison.Ordinal)) action = action.Substring(0, action.Length - 1);
            bool portioned = v.V("portion") >= 1, collected = v.V("collect") >= 1;
            if (!portioned)
            {
                var whole = ScenarioCookingSprites.Trim("A03Fix/01_zucchini_whole");
                int trim = Visible(v, "trim", action, t);
                for (int y = 0; y < whole.H; y++) for (int x = trim >= 1 ? 4 : 0; x < whole.W - (trim >= 2 ? 2 : 0); x++)
                    a.FillRect(53 + x * 2, 77 + y * 2, 2, 2, whole.Px[y * whole.W + x]);
                if (action == "portion") Dashed(a, 128, 85, 128, 127);
                if (action == "trim") Dashed(a, v.V("trim") < 1 ? 57 : 159, 90, v.V("trim") < 1 ? 57 : 159, 123);
            }
            else
            {
                var whole = ScenarioCookingSprites.Trim("A03Fix/01_zucchini_whole");
                // Save the unused two thirds at its unchanged pixel size.
                for (int y = 0; y < whole.H; y++) for (int x = 3; x < whole.W * 2 / 3; x++) a.Blend(20 + x, 94 + y, whole.Px[y * whole.W + x]);
                if (!collected)
                {
                    if (v.V("halve") >= 1 && !second) a.Blit(Plank(28, 12, true), 57, 125);
                    if (v.V("halve") == 0)
                    {
                        var section = GangZucchiniArt.Shape("02_zucchini_section", 60, 40);
                        a.Blit(section, 83, 88);
                    }
                    else if (slabs < 3)
                    {
                        // Broad cut face lies flat; the section becomes separate 5mm planks.
                        var section = v.V("place") < 1 ? GangZucchiniArt.Shape("03_zucchini_half_face", 53, 28) : Plank(53, 26 - slabs * 5, true); a.Blit(section, 88, 90);
                        for (int i = 0; i < slabs; i++) a.Blit(Plank(48, 7, true), 90, 118 + i * 8);
                        if (action == "slabs") Dashed(a, 89, 97 + slabs * 5, 140, 97 + slabs * 5);
                    }
                    else if (strips < 12)
                    {
                        int plank = strips / 3, partial = strips % 3;
                        var working = Plank(48, 16, plank == 3);
                        for (int y = 0; y < 16 - partial * 4; y++) for (int x = 0; x < 48; x++) a.Blend(88 + x, 88 + y, working.Px[y * 48 + x]);
                        for (int i = plank + 1; i < 4; i++) a.Blit(Plank(43, 7, i == 3), 152, 87 + (i - plank - 1) * 9);
                        for (int i = 0; i < plank * 4 + partial; i++)
                        {
                            // Loose sticks have staggered ends; a flush grid reads as layered tiles.
                            var stick = Plank(48, 4, i % 4 == 0);
                            float angle = (Px.Hash(i, 19) - .5f) * .28f;
                            a.BlitRotated(stick, 112 + (Px.Hash(i, 23) - .5f) * 12,
                                110 + i * 1.8f + (Px.Hash(i, 29) - .5f) * 3, angle, -24, -2);
                        }
                        if (action == "strips") Dashed(a, 89, 99 - partial * 4, 136, 99 - partial * 4);
                    }
                    else if (cross < 6)
                    {
                        var bundle = new PixelSprite(64, 72);
                        for (int i = 0; i < 16; i++)
                        {
                            var strip = Plank(48, 4, i % 3 == 0);
                            int left = 3 + Mathf.RoundToInt(Px.Hash(i, 19) * 10), top = 3 + i * 4;
                            for (int y = 0; y < strip.H; y++) Array.Copy(strip.Px, y * strip.W, bundle.Px, (top + y) * bundle.W + left, strip.W);
                        }
                        Rotated(a, bundle, Cx, Cy, Angle(v, action, t), cross > 0 ? 137 - cross * 64f / 6 : 999);
                        if (action == "cross" && cross < 6) Dashed(a, 73, 137 - (cross + 1) * 64f / 6, 153, 137 - (cross + 1) * 64f / 6);
                    }
                }
            }
            if (second) GangZucchiniArt.Heap(a, 178, 126, GangZucchiniArt.ZucchiniPieces / 2);
            ZucchiniPieces(a, action == "collect" && t >= 0 ? Mathf.Lerp(170, 178, t) : collected ? 178 : 170,
                action == "collect" && t >= 0 ? Mathf.Lerp(140, 126, t) : collected ? 126 : 140, cross, 1, second ? GangZucchiniArt.ZucchiniPieces / 2 : 0);
            int trimmed = Mathf.RoundToInt(v.V("trim"));
            for (int i = 0; i < trimmed; i++) a.Blit(Plank(7, 4, true), 27 + i * 11, 77);
        }

        internal static void ZucchiniPieces(PixelCanvas a, float x, float y, int cross, float scale = 1, int start = 0)
        {
            GangZucchiniArt.Heap(a, x, y, Mathf.RoundToInt(cross / 12f * GangZucchiniArt.ZucchiniPieces), scale, start);
        }

        private static void Dashed(PixelCanvas a, float x0, float y0, float x1, float y1)
        {
            int length = Mathf.CeilToInt(Vector2.Distance(new Vector2(x0, y0), new Vector2(x1, y1)));
            for (int i = 0; i <= length; i += 4) a.FillRect(Mathf.Lerp(x0, x1, i / (float)Mathf.Max(1, length)), Mathf.Lerp(y0, y1, i / (float)Mathf.Max(1, length)), 2, 1, Mark);
        }

        private static void HorizontalKnife(PixelCanvas a, float x0, float x1, float y, float t)
        {
            float lift = t >= 0 ? Mathf.Abs(Mathf.Cos(t * Mathf.PI)) * 9 : 8;
            FinalArt.Line(a, x0, y - lift, x1, y - lift, KitchenArt.Out, 5);
            FinalArt.Line(a, x0 + 1, y - lift - 1, x1 - 2, y - lift - 1, Hex("#c6d4d1"), 3);
            FinalArt.Line(a, x1 - 1, y - lift - 1, x1 + 13, y - lift - 1, Hex("#65402b"), 5);
        }

        internal static void Tool(PixelCanvas a, VegetablePrepState state, string action, float t)
        {
            var v = state.Vegetable;
            string originalAction = action;
            if (action.EndsWith("2", StringComparison.Ordinal)) action = action.Substring(0, action.Length - 1);
            if (action == "rotate")
            {
                // The knife is parked. Hands stay outside the rotating workpiece.
                FinalArt.Knife(a, 198, 92);
                VegetablePrepArt.Claw(a, 74, 74); VegetablePrepArt.Claw(a, 143, 121);
                FinalArt.Line(a, 147, 78, 155, 86, Mark, 2); FinalArt.Line(a, 155, 86, 152, 96, Mark, 2);
                FinalArt.Line(a, 152, 96, 148, 90, Mark, 2);
                return;
            }
            if (action == "place" || action == "grip" || action == "nextHalf")
            {
                VegetablePrepArt.Claw(a, action == "grip" ? 103 : 72, action == "grip" ? 52 : 81);
                FinalArt.Knife(a, 198, 92); return;
            }
            if (action == "collect")
            {
                float f = t >= 0 ? t : 0, x = Mathf.Lerp(150, 177, f);
                FinalArt.Line(a, x - 13, 134, x + 6, 134, Hex("#c6d4d1"), 3); return;
            }
            if (v.DetailedDice && action == "cut")
            {
                int cut = Mathf.RoundToInt(v.V("cut")) - (t >= 0 ? 1 : 0);
                float y = OnionCutY(v, Mathf.Clamp(cut, 0, v.Cuts - 1));
                VegetablePrepArt.Claw(a, 61, 84);
                HorizontalKnife(a, 86, 147, y, t); return;
            }
            if (action == "cross")
            {
                int count = Mathf.RoundToInt(v.V(originalAction)) - (t >= 0 ? 1 : 0);
                float y = v.Zucchini ? 137 - (count + 1) * 64f / 6 : CrossY(v, Mathf.Clamp(count, 0, v.CrossCuts - 1));
                VegetablePrepArt.Claw(a, 102, 52);
                HorizontalKnife(a, v.Zucchini ? 72 : 88, v.Zucchini ? 154 : 141, y, t); return;
            }
            if (action == "rootend")
            {
                VegetablePrepArt.Claw(a, 81, 63);
                HorizontalKnife(a, 104, 123, 74, t); return;
            }
            if (v.Zucchini && (action == "slabs" || action == "strips"))
            {
                int n = Mathf.RoundToInt(v.V(originalAction)) - (t >= 0 ? 1 : 0);
                float y = action == "slabs" ? 97 + n * 5 : 99 - n % 3 * 4;
                VegetablePrepArt.Claw(a, 65, 80); HorizontalKnife(a, 89, 140, y, t); return;
            }
            if (action == "peel") { VegetablePrepArt.Claw(a, 101, 76); return; }
            float knifeX = v.Zucchini ? action == "portion" ? 128 : action == "trim" ? v.V("trim") - (t >= 0 ? 1 : 0) < 1 ? 57 : 159 : 113
                : action == "trim" ? 140 : action == "rootend" ? 113 : 113;
            float edge = t >= 0 ? 87 + Mathf.Sin(t * Mathf.PI) * 24 : 87;
            VegetablePrepArt.Claw(a, knifeX - 27, 78); FinalArt.Knife(a, knifeX, edge);
        }
    }
}
