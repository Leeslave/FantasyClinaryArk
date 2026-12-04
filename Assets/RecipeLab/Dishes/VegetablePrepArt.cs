using UnityEngine;
using static FantasyClinaryArk.Px;

namespace FantasyClinaryArk
{
    /// <summary>Whole vegetables, removed skin/root, knife lines and the actual prepared pieces, with no generic food dots.</summary>
    internal static class VegetablePrepArt
    {
        private static PixelSprite board;
        private static readonly Color32 Line = Hex("#8fc9b1"), Skin = Hex("#a15a2c"), Pale = Hex("#eee5ba");

        internal static void Scene(PixelCanvas a, VegetablePrepState state, string action, float animation, float time, bool result)
        {
            PrepVegetable v = state.Vegetable;
            if(action == "weigh") {
                TteokgukArt.Scale(a,112,112,v.V("weigh")*60,c=> { if(v.V("weigh")>0) VegetableSprites.Draw(c,"OnionHalf",112,99); });
                return;
            }
            bool wash = action == "wash";
            if (wash)
            {
                BnArt.Sink(a, 112, 112, 156, 64);
                BnArt.Faucet(a, 106, 96, 134, animation >= 0, time);
                if (v.Onion) VegetableSprites.Draw(a, "OnionPeeled", 112, 115, .85f);
                else if (v.Chili) ScenarioCookingSprites.Draw(a, "A03/03_chili_whole", 112, 115);
                else if (v.Zucchini) ScenarioCookingSprites.Draw(a, "A03/01_zucchini_whole", 112, 115);
                else Stalk(a, v, 66, 154, 113, 0);
                if (animation >= 0)
                    for (int i = 0; i < 8; i++)
                    {
                        float drop = (time * 28 + i * 11) % 39;
                        a.FillRect(83 + i * 7, 105 + drop * .55f, 1, 2, Hex("#aedbe2"));
                    }
                return;
            }

            if (v.Chili) { GangCutArt.ChiliScene(a, state, action, animation); return; }
            if (v.DetailedDice || v.Zucchini)
            {
                DetailedPrepArt.Scene(a, state, action, animation);
                return;
            }

            a.Blit(board ??= KitchenArt.CuttingBoard(198, 78), 13, 64);
            // Two separated, dark-blue bowls keep pale onion layers and the hollow scallion rings legible.
            FinalArt.Plate(a, 165, 128, 24, 13);
            int cut = Mathf.RoundToInt(v.V("cut"));
            int cross = Mathf.RoundToInt(v.V("cross"));
            if (animation >= 0 && animation < .5f)
            {
                if (action == "cut") cut = Mathf.Max(0, cut - 1);
                if (action == "cross") cross = Mathf.Max(0, cross - 1);
            }
            bool collected = v.V("collect") >= 1;
            bool flying = action == "collect" && animation >= 0;
            if (v.Onion) Onion(a, v, cut, cross, action, collected, flying);
            else
            {
                bool lengths = v.Cut == PrepCut.Lengths || v.Cut == PrepCut.Thirds;
                float used = v.Cut == PrepCut.Whole ? 0 : cut >= v.Cuts ? 1 : Mathf.Clamp01((float)cut / (lengths ? v.Cuts + 1 : v.Cuts));
                if (!collected) Stalk(a, v, 47, 133 - used * 86, 106, 0);
                if (!flying) Prepared(a, v, collected ? 164 : 80, collected ? 126 : 131, cut, 0, collected);
            }
            Waste(a, v);

            // Earlier ingredients remain in their own dish when the next vegetable is being prepared.
            for (int i = 0; i < state.Current; i++)
            {
                PrepVegetable previous = state.Items[i];
                FinalArt.Plate(a, 42 + i * 42, 145, 19, 9);
                Prepared(a, previous, 42 + i * 42, 143, Mathf.RoundToInt(previous.V("cut")), Mathf.RoundToInt(previous.V("cross")), true, .7f);
                if (previous.Onion && previous.V("halve") >= 1)
                {
                    FinalArt.Plate(a, 166, 83, 14, 8);
                    VegetableSprites.Draw(a, "OnionFace", 166, 82, .7f);
                }
            }
            if (result && !state.Ready)
            {
                // This is the real unfinished prep, not the original course's default completed dish.
                a.FillRect(17, 150, 167, 2, Hex("#c97962"));
            }
        }

        private static void Onion(PixelCanvas a, PrepVegetable v, int cut, int cross, string action, bool collected, bool flying)
        {
            bool peeled = v.V("peel") >= 1, halved = v.V("halve") >= 1;
            if (!collected)
            {
                if (!halved)
                    VegetableSprites.Clipped(a, peeled ? "OnionPeeled" : "OnionWhole", 73, 109, v.V("trim") >= 1 ? 123 : 127);
                else
                {
                    // Flat side down: a low dome with layer lines, shrinking as cuts leave the board.
                    float left = v.Cut == PrepCut.Whole ? 1 : 1 - Mathf.Clamp01((float)(v.Cut == PrepCut.Dice || v.Cut == PrepCut.Chunks ? cross : cut) / (v.Cut == PrepCut.Dice ? 4 : v.Cut == PrepCut.Chunks ? 2 : v.Cuts));
                    bool quarter = v.HalveCuts == 2 && v.V("halve") >= 2;
                    if (left > 0)
                    {
                        string sprite = quarter ? "OnionQuarter" : "OnionHalf";
                        int width = VegetableSprites.Get(sprite).W;
                        VegetableSprites.Clipped(a, sprite, 84, 108, 84 + width * left, v.V("rootend") >= 1 ? 4 : 0);
                        if (v.V("rotate") >= 1)
                            for (int row = 0; row < 4; row++)
                                FinalArt.Line(a, 89, 102 + row * 3, 83 + width * left, 102 + row * 3, Hex("#b1aa87"));
                    }
                    if (cut > 0 && cross == 0 && v.V("rotate") < 1 && (v.Cut == PrepCut.Dice || v.Cut == PrepCut.Chunks))
                        for (int i = 0; i < cut; i++)
                            FinalArt.Line(a, 91 + i * 3, 104, 91 + i * 3, 112, Hex("#b1aa87"));
                    if (v.V("rootend") < 1 && (left <= 0 || quarter))
                    {
                        float rootX = quarter ? 101 : 85, rootY = quarter ? 115 : 109;
                        a.FillRect(rootX, rootY, 4, 4, Hex("#ad9163"));
                        FinalArt.Line(a, rootX + 1, rootY + 2, rootX - 4, rootY + 7, Hex("#876342"));
                    }
                }
                // Retain the unused portion beside the working half, instead of pretending it was cooked too.
            }
            if (halved)
            {
                VegetableSprites.Draw(a, "OnionFace", 49, 112);
                if (v.HalveCuts == 2 && v.V("halve") >= 2) VegetableSprites.Draw(a, "OnionQuarter", 65, 128, .8f);
            }
            if (!flying) Prepared(a, v, collected ? 165 : 117, collected ? 126 : 134, cut, cross, collected);
            if (!collected && (action == "cut" || action == "cross"))
            {
                int total = action == "cut" ? v.Cuts : v.Cut == PrepCut.Dice ? 4 : 2;
                int completed = action == "cut" ? cut : cross;
                if (completed < total)
                {
                    // Show the next cut, aligned with the actual knife, instead of covering all onion layers in a grid.
                    float x = 115 - (completed + 1) * 28f / (total + 1);
                    for (int y = 98; y < 118; y += 4) a.FillRect(x, y, 1, 1, Line);
                }
            }
        }

        private static void Stalk(PixelCanvas a, PrepVegetable v, float x0, float x1, float y, float fade)
        {
            if (x1 <= x0) return;
            if (v.Name == "대파")
            {
                bool roots = v.V("trim") < 1;
                // The roots extend beyond the clean base at x133. Cut pieces leave from that base toward the leaves.
                VegetableSprites.Clipped(a, roots ? "ScallionWhole" : "ScallionTrimmed", x0, y,
                    roots ? x1 + 14 : x1);
                return;
            }
            // One white stalk with three leaves fanning from it, rather than three separate whole onions.
            float join = x0 + 38;
            for (int leaf = 0; leaf < 3; leaf++)
            {
                float endY = y - 10 + leaf * 9;
                for (int x = Mathf.RoundToInt(x0); x <= Mathf.Min(join, x1); x++)
                {
                    float u = (x - x0) / Mathf.Max(1, join - x0);
                    float yy = Mathf.Lerp(endY, y, u);
                    a.FillRect(x, yy - 2, 1, 5, KitchenArt.Out);
                    a.FillRect(x, yy - 1, 1, 3, DongpoArt.Shade(Hex("#6b9b52"), .85f - leaf * .15f, x, Mathf.RoundToInt(yy)));
                    a.FillRect(x, yy - 1, 1, 1, Hex("#9fbd72"));
                }
            }
            for (int x = Mathf.RoundToInt(join); x <= x1; x++)
            {
                a.FillRect(x, y - 5, 1, 11, KitchenArt.Out);
                for (int j = -4; j <= 4; j++)
                    a.FillRect(x, y + j, 1, 1, DongpoArt.Shade(Hex("#e2e9c5"), 1 - (j + 4) * .065f, x, Mathf.RoundToInt(y + j)));
            }
            a.Ellipse(x1, y, 2, 4, Hex("#8da87c"));
            a.Ellipse(x1, y, 1, 2, Hex("#435d40"));
            if (v.V("trim") < 1)
                for (int i = 0; i < 5; i++) FinalArt.Line(a, x1 + 2, y - 4 + i * 3, x1 + 11 + i % 2 * 3, y - 9 + i * 5, Hex("#bd9c6c"));
        }

        internal static void Prepared(PixelCanvas a, PrepVegetable v, float x, float y, int cut, int cross, bool collected, float scale = 1)
        {
            if (v.Chili) { GangCutArt.ChiliHeap(a, x, y, cut, scale); return; }
            if (v.Zucchini) { DetailedPrepArt.ZucchiniPieces(a, x, y, cross + Mathf.RoundToInt(v.V("cross2")), scale); return; }
            if (v.DetailedDice)
            {
                for (int i = 0; i < cross * 9; i++)
                    VegetableSprites.Draw(a, "OnionDice", x + (i % 9 - 4) * 4 * scale, y - i / 9 * 2 * scale, scale);
                return;
            }
            if (v.Cut == PrepCut.Whole)
            {
                if (!collected) return;
                if (v.Onion) VegetableSprites.Draw(a, "OnionFace", x, y, scale);
                else if (v.Name == "대파") VegetableSprites.Draw(a, "ScallionTrimmed", x, y, .4f * scale);
                else OchazukeArt.Scallions(a, x - 19 * scale, x + 14 * scale, y, 10 * scale, 0);
                return;
            }
            int n = v.Cut == PrepCut.Dice || v.Cut == PrepCut.Chunks ? cross * (v.Cut == PrepCut.Dice ? 5 : 3) : cut;
            if ((v.Cut is PrepCut.Lengths or PrepCut.Thirds) && cut >= v.Cuts) n++;
            for (int i = 0; i < n; i++)
            {
                float xx = x + ((i % 5) - 2) * 7 * scale, yy = y + (i / 5 - 1) * 4 * scale;
                if (v.Name == "대파")
                {
                    bool green = i >= v.Cuts * .55f;
                    string sprite = v.Cut == PrepCut.Rings ? green ? "ScallionGreenRing" : "ScallionWhiteRing"
                        : v.Cut == PrepCut.Bias ? green ? "ScallionGreenBias" : "ScallionWhiteBias"
                        : green ? "ScallionGreenTube" : "ScallionWhiteTube";
                    VegetableSprites.Draw(a, sprite, xx, yy, scale);
                }
                else if (v.Onion)
                    VegetableSprites.Draw(a, v.Cut == PrepCut.Strips ? "OnionSlice" : v.Cut == PrepCut.Dice ? "OnionDice" : "OnionChunk", xx, yy, scale);
                else if (v.Cut == PrepCut.Rings) FriedRiceArt.ScallionRing(a, xx, yy, i >= v.Cuts * .55f, 0);
                else if (v.Cut == PrepCut.Lengths || v.Cut == PrepCut.Thirds)
                {
                    // A pale tube with a dark hollow end, not a round green grain.
                    a.FillRect(xx - 6, yy - 1, 12, 4, Hex("#d5e5b7"));
                    a.FillRect(xx - 6, yy + 2, 12, 1, Hex("#83a16d"));
                    a.Ellipse(xx - 6, yy + 1, 2, 2, Hex("#5c885b"));
                    a.Ellipse(xx - 6, yy + 1, 1, 1, Hex("#253e31"));
                }
                else if (v.Cut == PrepCut.Bias) TbArt.PaPiece(a, xx, yy, i >= v.Cuts * .55f, 0, Hex("#ecedcc"), i);
                else if (v.Cut == PrepCut.Strips) CdArt.OnionStrip(a, xx, yy, 0, i);
                else JwArt.OnionBit(a, xx, yy, 0, 0, i, (v.Cut == PrepCut.Dice ? .65f : 1.2f) * scale);
            }
        }

        internal static void Waste(PixelCanvas a, PrepVegetable v)
        {
            if (v.Onion && v.V("peel") >= 1)
                for (int i = 0; i < 3; i++)
                {
                    FinalArt.Line(a, 33 + i * 5, 80, 41 + i * 5, 88, Skin, 2);
                    FinalArt.Line(a, 33 + i * 5, 79, 41 + i * 5, 86, Hex("#cf9c5b"));
                }
            if (v.Onion && v.V("rootend") >= 1)
            {
                a.FillRect(53, 80, 5, 5, Hex("#baaa7b"));
                for (int i = 0; i < 3; i++) FinalArt.Line(a, 54 + i, 84, 51 + i * 4, 91, Hex("#9c7c54"));
            }
            if (!v.Onion && v.V("trim") >= 1)
            {
                a.FillRect(30, 84, 9, 4, Pale);
                for (int i = 0; i < 4; i++) FinalArt.Line(a, 30, 85 + i, 22 - i, 85 + i * 3, Hex("#bd9c6c"));
            }
            if (!v.Onion && v.V("peel") >= 1)
                FinalArt.Line(a, 45, 80, 69, 89, Hex("#486345"), 3);
        }

        internal static void Tool(PixelCanvas a, VegetablePrepState state, string action, float t)
        {
            PrepVegetable v = state.Vegetable;
            if (action == "weigh") { if(t>=0) Claw(a,100,76); return; }
            if (action == "wash") return;
            if (v.Chili) { GangCutArt.ChiliTool(a, v, action, t); return; }
            if (v.DetailedDice || v.Zucchini) { DetailedPrepArt.Tool(a, state, action, t); return; }
            if (action == "rotate")
            {
                Claw(a, 110, 88);
                FinalArt.Line(a, 121, 95, 129, 101, Line, 2);
                FinalArt.Line(a, 129, 101, 123, 109, Line, 2);
                a.FillRect(120, 105, 3, 6, Line);
                return;
            }
            if (action == "dry")
            {
                float yy = 121 - (t >= 0 ? Mathf.Sin(t * Mathf.PI) * 3 : 0);
                a.FillRect(101, yy, 38, 17, Hex("#d3d3c6"));
                a.FillRect(102, yy, 36, 15, Hex("#f8f6e8"));
                for (int i = 0; i < 6; i++) a.FillRect(105 + i * 5, yy + 4 + i % 2 * 4, 2, 1, Hex("#d9e1dc"));
                Claw(a, 112, yy - 11);
                return;
            }
            if (action == "collect" && t >= 0)
            {
                float x = Mathf.Lerp(106, 163, t), y = 115 - Mathf.Sin(t * Mathf.PI) * 11;
                a.FillRect(x - 14, y, 24, 3, Hex("#b8c8c6"));
                a.FillRect(x - 16, y - 2, 3, 7, KitchenArt.Out);
                Prepared(a, v, x, y - 4, Mathf.RoundToInt(v.V("cut")), Mathf.RoundToInt(v.V("cross")), true, .65f);
                return;
            }
            if (action == "peel")
            {
                Claw(a, 112, 85);
                if (t >= 0) FinalArt.Line(a, 113, 102, 132 + t * 12, 94 - t * 9, v.Onion ? Skin : Hex("#648a53"), 3);
                return;
            }
            float knifeX = action == "trim" ? (v.Onion ? 124 : 136) : action == "rootend" ? (v.HalveCuts == 2 ? 103 : 87) : action == "halve" ? 102
                : v.Onion ? 115 - (v.V(action) - (t >= 0 ? 1 : 0) + 1) * 28f / ((action == "cross" ? v.Cut == PrepCut.Dice ? 4 : 2 : v.Cuts) + 1)
                : 133 - Mathf.Clamp01((v.V("cut") - (t >= 0 ? 1 : 0) + (v.Cut is PrepCut.Lengths or PrepCut.Thirds ? 1 : 0)) /
                    (v.Cut is PrepCut.Lengths or PrepCut.Thirds ? v.Cuts + 1 : v.Cuts)) * 86;
            float edge = t >= 0 ? 92 + Mathf.Sin(t * Mathf.PI) * 22 : 91;
            Claw(a, knifeX - 24, 88);
            if (v.Cut == PrepCut.Bias && action == "cut")
            {
                FinalArt.Line(a, knifeX - 13, edge - 27, knifeX + 5, edge, KitchenArt.Out, 7);
                FinalArt.Line(a, knifeX - 12, edge - 27, knifeX + 6, edge, Hex("#b9c9c7"), 5);
                FinalArt.Line(a, knifeX - 14, edge - 39, knifeX - 6, edge - 27, Hex("#6c4931"), 7);
            }
            else FinalArt.Knife(a, knifeX, edge);
            a.Blit(KitchenArt.ArrowDown, knifeX - 3, 111);
        }

        internal static void Claw(PixelCanvas a, float x, float y)
        {
            // Four curled knuckles plus a thumb behind them: fingertips stay away from the blade.
            Color32 skin = Hex("#d4a47d"), lit = Hex("#f0c29a");
            a.FillRect(x - 2, y - 7, 18, 15, KitchenArt.Out);
            a.FillRect(x - 1, y - 6, 16, 13, Hex("#7a3f36"));
            a.FillRect(x, y + 1, 15, 12, KitchenArt.Out);
            a.FillRect(x + 1, y + 2, 13, 9, skin);
            for (int i = 0; i < 4; i++)
            {
                a.FillRect(x + i * 3, y + 9 + i % 2, 4, 5, KitchenArt.Out);
                a.FillRect(x + i * 3 + 1, y + 9 + i % 2, 2, 3, lit);
            }
            a.FillRect(x - 4, y + 2, 5, 6, KitchenArt.Out);
            a.FillRect(x - 3, y + 3, 3, 4, lit);
        }
    }
}
