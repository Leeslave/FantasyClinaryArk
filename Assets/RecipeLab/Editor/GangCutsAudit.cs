using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Reflection;
using System.Text;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.UI;
using Object = UnityEngine.Object;

namespace FantasyClinaryArk.EditorTools
{
    internal static class GangCutsAudit
    {
        private const BindingFlags Private = BindingFlags.Instance | BindingFlags.NonPublic;
        private static string Output;
        public static void RunBefore() { Output = "Logs/GangCutsQA/Before"; RunFromCommandLine(); }
        public static void RunAfter() { Output = "Logs/GangCutsQA/After"; RunFromCommandLine(); }
        private static object Read(object o, string n) => o.GetType().GetField(n, Private).GetValue(o);
        private static void Call(object o, string n, params object[] args) => o.GetType().GetMethod(n, Private).Invoke(o, args);

        public static void RunFromCommandLine()
        {
            Directory.CreateDirectory(Output);
            DetailedPreparationAudit.RunFromCommandLine();
            Directory.CreateDirectory(Output + "/Preparation");
            foreach (var file in Directory.GetFiles("Logs/DetailedPreparationQA")) File.Copy(file, Output + "/Preparation/" + Path.GetFileName(file), true);
            var report = new StringBuilder(); int issues = 0;
            var files = Directory.GetFiles("Assets/RecipeLab/Resources/ScenarioStages", "*.png", SearchOption.AllDirectories);
            foreach (string file in files)
            {
                var importer = (TextureImporter)AssetImporter.GetAtPath(file.Replace('\\', '/'));
                if (!importer.isReadable || importer.filterMode != FilterMode.Point || importer.mipmapEnabled || importer.textureCompression != TextureImporterCompression.Uncompressed) issues++;
            }
            if (files.Length < 80) issues++;
            report.AppendLine($"imported PNGs {files.Length}; importer issues {issues}");
            bool selectedExists = PlayerPrefs.HasKey("RecipeLab.Selected"), tabExists = PlayerPrefs.HasKey("RecipeLab.Tab");
            string selected = PlayerPrefs.GetString("RecipeLab.Selected"); int tab = PlayerPrefs.GetInt("RecipeLab.Tab");
            var scene = EditorSceneManager.OpenPreviewScene("Assets/Scenes/RecipeLab.unity");
            var previous = RenderTexture.active; var target = new RenderTexture(1280, 720, 24);
            try
            {
                RecipeLab lab = null; Camera camera = null;
                foreach (var root in scene.GetRootGameObjects()) { lab ??= root.GetComponentInChildren<RecipeLab>(true); camera ??= root.GetComponentInChildren<Camera>(true); }
                lab.Build();
                var canvas = lab.GetComponentInChildren<Canvas>(); canvas.renderMode = RenderMode.ScreenSpaceCamera; canvas.worldCamera = camera; canvas.planeDistance = 5;
                camera.scene = scene; camera.targetTexture = target;
                void Capture(string name, PotatoKitchen kitchen)
                {
                    Call(kitchen, "UpdateScreen"); Call(kitchen, "DrawArt");
                    lab.GetComponentInChildren<RecipeLabTextLayout>(true)?.Apply(); Canvas.ForceUpdateCanvases();
                    camera.Render(); RenderTexture.active = target;
                    var image = new Texture2D(1280, 720, TextureFormat.RGB24, false);
                    image.ReadPixels(new Rect(0, 0, 1280, 720), 0, 0); image.Apply();
                    File.WriteAllBytes(Output + "/" + name + ".png", image.EncodeToPNG()); Object.DestroyImmediate(image); RenderTexture.active = previous;
                }
                // Cook-only changes must not change the vessel body or invent extra solids.
                if (Output.EndsWith("After", StringComparison.Ordinal))
                {
                    lab.CookRecipe(lab.Recipes.First(r => r.Id == "A03"));
                    var owner = (PixelCanvas)Read(lab.Kitchen, "art");
                    var first = new PixelCanvas(320, 180); var second = new PixelCanvas(320, 180);
                    first.SpriteFilter = second.SpriteFilter = owner.SpriteFilter;
                    var look = new StewLook { Oil = 1, Meat = 1, Onion = 1, Zucchini = 1, MeatCook = .668f, VegCook = 4f / 6 };
                    GdGame.Pot(first, look, 150, 88, 50, 20, 30, 0, 10);
                    look.MeatCook = .728f; look.VegCook = 5f / 6;
                    GdGame.Pot(second, look, 150, 88, 50, 20, 30, 0, 10);
                    int bodyChanges = 0;
                    for (int y = 110; y < 145; y++) for (int x = 85; x < 215; x++)
                        if (!first.Buf[y * 320 + x].Equals(second.Buf[y * 320 + x])) bodyChanges++;
                    report.AppendLine($"cook4-to5 vessel body changed pixels {bodyChanges}; fixed zucchini pieces {GangZucchiniArt.ZucchiniPieces}; fixed onion pieces {GangZucchiniArt.OnionPieces}");
                    if (bodyChanges != 0) issues++;
                    Call(lab, "CloseKitchen");
                }
                // Uncut chili must block cooking; unfinished tofu must never materialize in the pot.
                var checkRecipe = lab.Recipes.First(r=>r.Id=="A03");
                var checkCourse = RecipeDishes.Course(checkRecipe); checkCourse.Reset();
                var checkContext = new KitchenContext(); var checkPrep=(VegetablePrepGame)checkCourse.Steps[0].Make(checkContext);
                checkPrep.Skip(); checkPrep.Preparation.Items[3].Set("cut",4);
                bool chiliBlocked=checkCourse.Steps[1].Make(checkContext) is UnpreparedVegetablesGame;
                var cutState=new GdState(); var cutGame=new GdTofuGame(checkContext,cutState); cutGame.Timeout();
                bool noPhantomTofu=cutState.L.Tofu==0;
                report.AppendLine($"unfinished chili blocks cooking {chiliBlocked}; unfinished tofu absent {noPhantomTofu}");
                if(!chiliBlocked || !noPhantomTofu) issues++;
                foreach(float interval in new[] { 0f, .15f, 1.6f })
                {
                    var inputContext=new KitchenContext(); var inputState=new GdState();
                    var inputGame=new GdTofuGame(inputContext,inputState); float elapsed=0,nextTap=0;
                    while(!inputGame.Done && elapsed<60)
                    {
                        elapsed+=.05f; inputContext.Time+=.05f; inputGame.Update(.05f,true);
                        if(interval>0 && elapsed>=nextTap) { inputGame.Down(Vector2.zero); inputGame.Up(Vector2.zero); nextTap+=interval; }
                    }
                    var inputScore=inputGame.Done ? inputGame.Score : inputGame.Timeout().Item1;
                    report.AppendLine($"tofu input interval {interval:0.00}s: score {inputScore}, tofuAdded {inputState.L.Tofu}, action {inputGame.Action}");
                    if(inputScore>=100) issues++;
                }
                foreach (var recipe in lab.Recipes.Where(r => new[] { "A03" }.Contains(r.Id)))
                {
                    int[] average = new int[2];
                    var baseline = new List<int>();
                    for (int failure = -1; failure < 2; failure++)
                    {
                        lab.CookRecipe(recipe); var kitchen = lab.Kitchen;
                        var context = (KitchenContext)Read(kitchen, "k"); var art = (PixelCanvas)Read(kitchen, "art");
                        if (failure == -1) { art.SpriteFilter = null; art.BeforeUpload = null; }
                        var steps = (PotatoKitchen.StepDef[])Read(kitchen, "steps");
                        for (int i = 0; i < steps.Length; i++)
                        {
                            if (i > 0) Call(kitchen, "GoIntro", i);
                            kitchen.PilotStart();
                            var mode = typeof(PotatoKitchen).GetField("mode", Private); mode.SetValue(kitchen, Enum.Parse(mode.FieldType, "Play"));
                            ((RectTransform)Read(kitchen, "readyRect")).gameObject.SetActive(false);
                            var game = kitchen.PilotGame; var def = kitchen.PilotStep;
                            var pilot = new RecipePilot(kitchen.PilotDown, kitchen.PilotUp, kitchen.PilotSubmit);
                            var seen = new HashSet<string>();
                            bool mid = false; int changed = 0; float time = 0;
                            while (!game.Done && time < def.Time)
                            {
                                time += .05f; context.Time += .05f; game.Update(.05f, true); context.Parts.Update(.05f);
                                if (failure <= 0 || VegetablePreparation.IsPreparation(def)) pilot.Step(game, def, time);
                                if (failure == 0 && game is GdVegGame && (float)Read(game, "fly") <= 0 && (float)Read(game, "act") <= 0)
                                {
                                    int count = (int)Read(game, "stirs"), added = (int)Read(game, "added");
                                    string tag = $"veg_added{added}_stir{count}";
                                    if (seen.Add(tag))
                                    {
                                        Capture(tag, kitchen);
                                        var state = (GdState)typeof(GdGame).GetField("S", BindingFlags.Instance | BindingFlags.NonPublic).GetValue(game);
                                        report.AppendLine($"{tag}: onion={state.L.Onion}, zucchini={state.L.Zucchini}, meatCook={state.L.MeatCook:0.000}, vegCook={state.L.VegCook:0.000}, water={state.L.Water}");
                                    }
                                }
                                if (failure == 0 && game is GdTofuGame tofu)
                                {
                                    string tag = "tofu_" + tofu.Action + "_" + (tofu.Animation >= .5f ? "mid" : tofu.Animation < 0 ? "end" : "begin");
                                    if (seen.Add(tag)) Capture(tag, kitchen);
                                    if (tofu.Action == "slide" && tofu.Value("slide") >= .45f && seen.Add("tofu_transfer_mid")) Capture("tofu_transfer_mid",kitchen);
                                    if (tofu.Action == "cross" && tofu.Value("cross") == 2 && tofu.Animation < 0 && seen.Add("tofu_cross_half")) Capture("tofu_cross_half",kitchen);
                                }
                                if (!mid && time >= 2)
                                {
                                    mid = true;
                                    if (failure == 0)
                                    {
                                        Call(kitchen, "DrawArt"); var skinned = (Color32[])art.Buf.Clone();
                                        var filter = art.SpriteFilter; var finish = art.BeforeUpload; art.SpriteFilter = null; art.BeforeUpload = null;
                                        Call(kitchen, "DrawArt");
                                        for (int p = 0; p < skinned.Length; p++) if (!skinned[p].Equals(art.Buf[p])) changed++;
                                        art.SpriteFilter = filter; art.BeforeUpload = finish;
                                        Capture($"{recipe.Id}_step{i + 1:00}_mid", kitchen);
                                    }
                                }
                            }
                            pilot.Release(); var outcome = game.Done ? (game.Score, game.Note) : game.Timeout();
                            Call(kitchen, "Finish", outcome.Item1, outcome.Item2);
                            report.AppendLine($"{recipe.Id} {(failure == -1 ? "baseline" : failure == 0 ? "normal" : "cooking-no-input (prep automatic)")} step{i+1} {def.Name}: {outcome.Item1}, changedPixels {changed}");
                            if (failure == -1) baseline.Add(outcome.Item1);
                            if (failure == 0 && outcome.Item1 != baseline[i]) issues++;
                            if (failure == 0) Capture($"{recipe.Id}_step{i + 1:00}_end", kitchen);
                        }
                        Call(kitchen, "GoResult");
                        if (failure >= 0) average[failure] = (int)Read(kitchen, "total");
                        ((Text)Read(kitchen, "typedText")).text = (string)Read(kitchen, "typedLine");
                        if (failure >= 0) Capture(recipe.Id + (failure == 0 ? "_result" : "_noinput_result"), kitchen);
                        Call(lab, "CloseKitchen");
                    }
                    report.AppendLine($"SUMMARY {recipe.Id}: normal {average[0]}, no-input {average[1]}");
                    if (average[0] < 90 || average[1] >= 100) issues++;
                }
            }
            catch { issues++; throw; }
            finally
            {
                if (selectedExists) PlayerPrefs.SetString("RecipeLab.Selected", selected); else PlayerPrefs.DeleteKey("RecipeLab.Selected");
                if (tabExists) PlayerPrefs.SetInt("RecipeLab.Tab", tab); else PlayerPrefs.DeleteKey("RecipeLab.Tab");
                PlayerPrefs.Save(); RenderTexture.active = previous; EditorSceneManager.ClosePreviewScene(scene); Object.DestroyImmediate(target);
                File.WriteAllText(Output + "/report.txt", $"Scenario stage audit issues {issues}\n" + report);
            }
            Debug.Log($"[GangCutsAudit] issues {issues}");
            if (issues > 0) throw new InvalidOperationException("Scenario cooking art audit failed.");
        }
    }
}
