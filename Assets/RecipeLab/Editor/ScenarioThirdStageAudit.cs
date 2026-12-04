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
    internal static class ScenarioThirdStageAudit
    {
        private const BindingFlags Private = BindingFlags.Instance | BindingFlags.NonPublic;
        private const string Output = "Logs/ScenarioThirdStageQA";
        private static object Read(object o, string n) => o.GetType().GetField(n, Private).GetValue(o);
        private static void Call(object o, string n, params object[] args) => o.GetType().GetMethod(n, Private).Invoke(o, args);

        public static void RunFromCommandLine()
        {
            Directory.CreateDirectory(Output);
            var report = new StringBuilder(); int issues = 0;
            var files = Directory.GetFiles("Assets/RecipeLab/Resources/ScenarioStages", "*.png", SearchOption.AllDirectories);
            foreach (string file in files) AssetDatabase.ImportAsset(file.Replace('\\', '/'), ImportAssetOptions.ForceUpdate | ImportAssetOptions.ForceSynchronousImport);
            foreach (string file in files)
            {
                var importer = (TextureImporter)AssetImporter.GetAtPath(file.Replace('\\', '/'));
                if (importer.textureShape != TextureImporterShape.Texture2D || !importer.isReadable || importer.filterMode != FilterMode.Point || importer.mipmapEnabled || importer.textureCompression != TextureImporterCompression.Uncompressed) issues++;
            }
            if (files.Length != 160) issues++;
            AssetDatabase.Refresh(ImportAssetOptions.ForceSynchronousImport);
            foreach (string file in files)
            {
                string key = file.Replace('\\', '/').Split(new[] { "/Resources/" }, StringSplitOptions.None)[1];
                key = key.Substring(0, key.Length - 4);
                if (Resources.Load<Texture2D>(key) == null) throw new InvalidOperationException("Resources load failed: " + key);
            }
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
                foreach (var recipe in lab.Recipes.Where(r => new[] { "A11", "A12", "A13", "A14", "A15" }.Contains(r.Id)))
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
                            bool mid = false; int changed = 0; float time = 0;
                            while (!game.Done && time < def.Time)
                            {
                                time += .05f; context.Time += .05f; game.Update(.05f, true); context.Parts.Update(.05f);
                                if (failure <= 0 || VegetablePreparation.IsPreparation(def)) pilot.Step(game, def, time);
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
                            if (failure == -1) Capture($"{recipe.Id}_step{i + 1:00}_before", kitchen);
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
            Debug.Log($"[ScenarioThirdStageAudit] issues {issues}");
            if (issues > 0) throw new InvalidOperationException("Scenario cooking art audit failed.");
        }
    }
}
