using System;
using System.Collections.Generic;
using System.Reflection;
using UnityEngine;

namespace FantasyClinaryArk
{
    /// <summary>Scenario PNG art on the existing pixel canvas. Does not own any cooking state.</summary>
    internal static class ScenarioCookingSprites
    {
        private static readonly Dictionary<string, PixelSprite> Cache = new Dictionary<string, PixelSprite>();
        internal static PixelSprite Get(string key)
        {
            if (Cache.TryGetValue(key, out var s)) return s;
            var t = Resources.Load<Texture2D>("ScenarioStages/" + key);
            if (t == null) throw new InvalidOperationException("Missing Scenario cooking art: " + key);
            var pixels = t.GetPixels32();
            s = new PixelSprite(t.width, t.height);
            for (int y = 0; y < s.H; y++) Array.Copy(pixels, (s.H - y - 1) * s.W, s.Px, y * s.W, s.W);
            Cache[key] = s;
            return s;
        }

        internal static PixelSprite Crop(string key, int x, int y, int w, int h)
        {
            string id = key + $":{x},{y},{w},{h}";
            if (Cache.TryGetValue(id, out var result)) return result;
            var s = Get(key); result = new PixelSprite(w, h);
            for (int j = 0; j < h; j++) Array.Copy(s.Px, (y + j) * s.W + x, result.Px, j * w, w);
            Cache[id] = result;
            return result;
        }

        internal static PixelSprite Trim(string key)
        {
            string id = key + ":trim";
            if (Cache.TryGetValue(id, out var result)) return result;
            var s = Get(key); int x0 = s.W, y0 = s.H, x1 = 0, y1 = 0;
            for (int y = 0; y < s.H; y++) for (int x = 0; x < s.W; x++)
                if (s.Px[y * s.W + x].a > 0) { x0 = Math.Min(x0, x); y0 = Math.Min(y0, y); x1 = Math.Max(x1, x); y1 = Math.Max(y1, y); }
            result = Crop(key, x0, y0, x1 - x0 + 1, y1 - y0 + 1); Cache[id] = result; return result;
        }

        internal static Color32 Sample(PixelSprite s, float u, float v)
        {
            int x = Mathf.Clamp(Mathf.FloorToInt(u * s.W), 0, s.W - 1), y = Mathf.Clamp(Mathf.FloorToInt(v * s.H), 0, s.H - 1);
            return s.Px[y * s.W + x];
        }

        // Keep the player's actual silhouette, peeled patches, spread mask, and per-pixel browning.
        // The PNG supplies texture only; it can never fill a missing part or repair a failed action.
        internal static PixelSprite Texture(PixelSprite mask, PixelSprite texture, float strength = 1, byte[] peeled = null, PixelSprite bare = null)
        {
            var result = new PixelSprite(mask.W, mask.H);
            for (int y = 0; y < mask.H; y++) for (int x = 0; x < mask.W; x++)
            {
                int i = y * mask.W + x; var original = mask.Px[i];
                if (original.a == 0) continue;
                var source = peeled != null && peeled[i] != 0 && bare != null ? bare : texture;
                var c = Sample(source, (x + .5f) / mask.W, (y + .5f) / mask.H);
                if (c.a == 0 || original.r + original.g + original.b < 125) { result.Px[i] = original; continue; }
                result.Px[i] = Color32.Lerp(original, c, strength); result.Px[i].a = original.a;
            }
            return result;
        }

        internal static void Draw(PixelCanvas a, string key, float cx, float cy, int scale = 1)
        {
            var s = Trim(key); a.BlitScaled(s, Mathf.Round(cx - s.W * scale / 2f), Mathf.Round(cy - s.H * scale / 2f), s.W * scale, s.H * scale);
        }

        internal static bool Round(PixelCanvas a, float cx, float cy, float diameter, float thickness, RoundLook l)
        {
            if (a.SpriteFilter == null) return false; // Skin is scoped to RecipeLab A01~A05.
            if (l.Fry > .08f && l.Starch < .95f) return false; // Never invent a full coat after missed starch.
            string key = l.Starch > .1f ? "06_eggplant_starch" : l.Sweat > .15f ? "05_eggplant_sweating" : "04_eggplant_round";
            if (l.Fry > .08f) key = l.Fry > 1.22f ? "14_eggplant_over" : l.Fry < .65f ? "13_eggplant_under" : "12_eggplant_fried";
            var s = Trim("A01/" + key);
            if (l.Starch > 0 && l.Starch < .95f && l.Fry <= .08f)
            {
                var raw = Trim("A01/04_eggplant_round"); var blend = s.Copy();
                for (int y = 0; y < s.H; y++) for (int x = 0; x < s.W; x++)
                    if (Px.Hash(x, y) > l.Starch) blend.Px[y * s.W + x] = Sample(raw, (x + .5f) / s.W, (y + .5f) / s.H);
                s = blend;
            }
            // Existing round dimensions/positions are the real slice thickness; nearest pixel sampling only.
            int w = Mathf.Max(3, Mathf.RoundToInt(diameter)), h = Mathf.Max(3, Mathf.RoundToInt(diameter * .66f + thickness));
            a.BlitScaled(s, Mathf.Round(cx - w / 2f), Mathf.Round(cy - diameter * .33f), w, h);
            for (int i = 0; i < Mathf.RoundToInt(l.Seasoned * (1 - l.Sweat) * (1 - l.Starch) * 9); i++)
                a.FillRect(cx + (Px.Hash(i, 5) - .5f) * diameter * .7f, cy + (Px.Hash(i, 7) - .5f) * diameter * .4f, 1, 1, new Color32(255, 251, 232, 255));
            return true;
        }


    }

    /// <summary>Only RecipeLab opts in. Original CookingGame instances stay intact for RecipePilot/input.</summary>
    internal sealed class ScenarioStageSkin
    {
        private const BindingFlags Fields = BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic;
        private static readonly FieldInfo ArtField = typeof(PotatoKitchen).GetField("art", Fields);
        private static readonly Dictionary<string, FieldInfo> FieldCache = new Dictionary<string, FieldInfo>();
        private readonly PotatoKitchen kitchen;
        private readonly string recipe;
        internal string Recipe => recipe;
        private CookingGame lastGame;
        private readonly Dictionary<PixelSprite, PixelSprite> replacements = new Dictionary<PixelSprite, PixelSprite>();
        private ScenarioStageSkin(PotatoKitchen kitchen, string recipe) { this.kitchen = kitchen; this.recipe = recipe; }

        internal static void Bind(PotatoKitchen kitchen, string id)
        {
            if (!(ArtField.GetValue(kitchen) is PixelCanvas art)) return;
            art.SpriteFilter = id == "A01" || id == "A02" || id == "A03" || id == "A04" || id == "A05" || id == "A06" || id == "A07" || id == "A08" || id == "A09" || id == "A10" || id == "A11" || id == "A12" || id == "A13" || id == "A14" || id == "A15"
                ? new ScenarioStageSkin(kitchen, id).Resolve : null;
            if (art.SpriteFilter == null) art.BeforeUpload = null;
            else { var skin = (ScenarioStageSkin)art.SpriteFilter.Target; art.BeforeUpload = skin.Finish; }
        }

        private void Finish(PixelCanvas a)
        {
            if (kitchen.PilotMode != "Result" || recipe != "A02" && recipe != "A04") return;
            var scores = Read<int[]>(kitchen, "scores");
            if (scores == null || scores.Length == 0 || Array.Exists(scores, score => score != 100)) return;
            var context = Read<KitchenContext>(kitchen, "k");
            if (recipe == "A04" && (context.Udon.Beef > 0 || context.Udon.Water < 580 || context.Udon.Water > 620 || context.Udon.Sauce < 50 || context.Udon.Sauce > 100)) return;
            a.Clear(Px.None);
            ScenarioCookingSprites.Draw(a, recipe + "/16_served", 108, 91, 2);
        }

        private static T Read<T>(object o, string name) where T : class
        {
            if (o == null) return null;
            string key = o.GetType().FullName + ":" + name;
            if (!FieldCache.TryGetValue(key, out var field))
            {
                for (var t = o.GetType(); t != null && field == null; t = t.BaseType) field = t.GetField(name, Fields);
                FieldCache[key] = field;
            }
            return field?.GetValue(o) as T;
        }

        private PixelSprite Fit(PixelSprite original, string key)
        {
            var image = ScenarioCookingSprites.Trim(key);
            var result = new PixelSprite(original.W, original.H);
            int scale = Mathf.Max(1, Mathf.Min(original.W / image.W, original.H / image.H));
            // Integer enlargement; if a small tool slot is smaller, sample down on its existing logical grid.
            int w = Mathf.Min(original.W, image.W * scale), h = Mathf.Min(original.H, image.H * scale);
            int left = (original.W - w) / 2, top = (original.H - h) / 2;
            for (int y = 0; y < h; y++) for (int x = 0; x < w; x++)
                result.Px[(y + top) * result.W + x + left] = ScenarioCookingSprites.Sample(image, (x + .5f) / w, (y + .5f) / h);
            return result;
        }

        private PixelSprite Resolve(PixelSprite s)
        {
            var game = kitchen.PilotGame;
            if (lastGame != game) { lastGame = game; replacements.Clear(); }
            bool dynamic = game is PeelGame || game is GrateGame || game is SpreadGame || game is FryGame;
            if (!dynamic && replacements.TryGetValue(s, out var cached)) return cached;
            PixelSprite r = s;
            if (recipe == "A02")
            {
                if (game is PeelGame && ReferenceEquals(s, Read<PixelSprite>(game, "sprite")))
                    r = ScenarioCookingSprites.Texture(s, ScenarioCookingSprites.Crop("A02/01_potato_whole", 13, 19, 36, 26), 1,
                        Read<byte[]>(game, "peel"), ScenarioCookingSprites.Crop("A02/02_potato_peeled", 13, 19, 36, 26));
                else if (ReferenceEquals(s, KitchenArt.Grater)) r = Fit(s, "A02/04_grater");
                else if (ReferenceEquals(s, KitchenArt.Turner)) r = Fit(s, "A02/15_spatula");
                else if (game is GrateGame && ReferenceEquals(s, Read<PixelSprite>(game, "pile")))
                    r = ScenarioCookingSprites.Texture(s, ScenarioCookingSprites.Crop("A02/05_grated_potato", 13, 22, 36, 15), .8f);
                else if (game is SpreadGame && ReferenceEquals(s, Read<PixelSprite>(game, "batter")))
                    r = ScenarioCookingSprites.Texture(s, ScenarioCookingSprites.Crop("A02/09_batter", 13, 21, 36, 15), .6f);
                else if (game is FryGame && s.W == 140 && s.H == 96)
                {
                    r = ScenarioCookingSprites.Texture(s, ScenarioCookingSprites.Crop("A02/16_served", 14, 15, 28, 20), .48f);
                    // Retain each pixel's original doneness, including burning and different front/back faces.
                    for (int i = 0; i < r.Px.Length; i++)
                    {
                        var c = s.Px[i]; if (c.a == 0) continue;
                        // PNG texture contributes grain contrast; actual cooked-face colors remain authoritative.
                        float contrast = Mathf.Clamp((r.Px[i].r + r.Px[i].g + r.Px[i].b) / Mathf.Max(1f, c.r + c.g + c.b), .86f, 1.14f);
                        r.Px[i] = new Color32((byte)Mathf.Min(255, c.r * contrast), (byte)Mathf.Min(255, c.g * contrast), (byte)Mathf.Min(255, c.b * contrast), c.a);
                    }
                }
            }
            if (recipe == "A04")
            {
                if (ReferenceEquals(s, UdonArt.NoodleBlock)) r = Fit(s, "A04/05_udon_block");
                else if (ReferenceEquals(s, UdonArt.WaterBottle)) r = Fit(s, "A04/07_water_jug");
                else if (ReferenceEquals(s, UdonArt.TsuyuBottle)) r = Fit(s, "A04/08_tsuyu");
                else if (ReferenceEquals(s, UdonArt.PepperShaker)) r = Fit(s, "A04/09_pepper");
                else if (s.H == 13 && s.W >= 20 && s.W <= 40)
                    r = ScenarioCookingSprites.Texture(s, ScenarioCookingSprites.Crop("A04/03_scallion_sections", 16, 20, 12, 8), .4f);
            }
            if (recipe == "A05")
            {
                if (ReferenceEquals(s, FriedRiceArt.RiceBowl)) r = Fit(s, "A05/06_rice");
                else if (ReferenceEquals(s, KitchenArt.Bottle)) r = Fit(s, "A05/08_oil");
            }
            if (recipe == "A06")
            {
                if (ReferenceEquals(s, KimchiJeonArt.FlourBag)) r = Fit(s, "A06/05_flour_bag");
                else if (ReferenceEquals(s, KimchiJeonArt.JuiceBowl)) r = Fit(s, "A06/06_juice_bowl");
            }
            if (recipe == "A07")
            {
                if (ReferenceEquals(s, DongpoArt.GingerKnob)) r = Fit(s, "A07/07_ginger");
                else if (ReferenceEquals(s, DongpoArt.Anise)) r = Fit(s, "A07/08_anise");
            }
            if (recipe == "A10" && ReferenceEquals(s, TteokgukArt.Ganjang)) r = Fit(s, "A10/07_soy_bottle");
            if (recipe == "A12")
            {
                if (ReferenceEquals(s, GangDoenjangArt.SesameOil)) r = Fit(s, "A12/07_sesame_oil");
                else if (ReferenceEquals(s, TteokgukArt.Ganjang)) r = Fit(s, "A12/08_soy_bottle");
            }
            if (!dynamic && !ReferenceEquals(r, s))
            {
                if (replacements.Count > 128) replacements.Clear();
                replacements[s] = r;
            }
            return r;
        }
    }
}
