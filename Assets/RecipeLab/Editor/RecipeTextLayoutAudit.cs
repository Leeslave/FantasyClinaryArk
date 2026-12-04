using System;
using System.Collections.Generic;
using System.IO;
using System.Reflection;
using System.Text;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.UI;
using Object = UnityEngine.Object;

namespace FantasyClinaryArk.EditorTools
{
    /// <summary>Checks real uGUI text for every recipe, in an isolated preview scene.</summary>
    [InitializeOnLoad]
    internal static class RecipeTextLayoutAudit
    {
        private const BindingFlags Private = BindingFlags.Instance | BindingFlags.NonPublic;
        private const string Request = "Logs/RecipeLab/text-layout-audit.request";
        private const string Output = "Logs/RecipeLab/TextLayout";
        static RecipeTextLayoutAudit() => EditorApplication.update += Poll;

        private static void Poll()
        {
            if (!File.Exists(Request) || EditorApplication.isCompiling || EditorApplication.isPlayingOrWillChangePlaymode) return;
            try { File.Delete(Request); }
            catch (IOException) { return; } // A request may still be being written by the caller.
            Run();
        }

        private static object Call(PotatoKitchen kitchen, string name, params object[] args) =>
            typeof(PotatoKitchen).GetMethod(name, Private).Invoke(kitchen, args);

        [MenuItem("하츠의 식당/전체 레시피 UI 글자 검사", priority = 5)]
        internal static void Run()
        {
            Directory.CreateDirectory(Output);
            var report = new StringBuilder();
            var scene = EditorSceneManager.OpenPreviewScene("Assets/Scenes/RecipeLab.unity");
            var prefs = new Dictionary<string, int?>();
            string selected = PlayerPrefs.GetString("RecipeLab.Selected", "");
            bool hadSelected = PlayerPrefs.HasKey("RecipeLab.Selected");
            int tab = PlayerPrefs.GetInt("RecipeLab.Tab", 0);
            bool hadTab = PlayerPrefs.HasKey("RecipeLab.Tab");
            RenderTexture previous = RenderTexture.active;
            var target = new RenderTexture(1280, 720, 24);
            int screens = 0, labels = 0, issues = 0, stepCount = 0;
            try
            {
                RecipeLab lab = null;
                Camera camera = null;
                foreach (GameObject root in scene.GetRootGameObjects())
                {
                    lab ??= root.GetComponentInChildren<RecipeLab>(true);
                    camera ??= root.GetComponentInChildren<Camera>(true);
                }
                lab.Build();
                Canvas canvas = lab.GetComponentInChildren<Canvas>();
                canvas.renderMode = RenderMode.ScreenSpaceCamera;
                canvas.worldCamera = camera;
                canvas.planeDistance = 5;
                camera.targetTexture = target;
                camera.scene = scene;

                void Check(string tag, bool capture = false)
                {
                    lab.GetComponentInChildren<RecipeLabTextLayout>(true)?.Apply();
                    Canvas.ForceUpdateCanvases();
                    screens++;
                    Component visibleRoot = lab.KitchenOpen ? (Component)lab.Kitchen : lab;
                    foreach (Text text in visibleRoot.GetComponentsInChildren<Text>())
                    {
                        if (string.IsNullOrEmpty(text.text) || text.GetComponent<ContentSizeFitter>() != null) continue;
                        // Offscreen list rows are intentionally clipped by their ScrollRect.
                        Vector2 room = text.rectTransform.rect.size;
                        text.Rebuild(CanvasUpdate.PreRender);
                        int size = text.resizeTextForBestFit ? text.cachedTextGenerator.fontSizeUsedForBestFit : text.fontSize;
                        var settings = text.GetGenerationSettings(room);
                        settings.resizeTextForBestFit = false;
                        settings.fontSize = size;
                        settings.verticalOverflow = VerticalWrapMode.Overflow;
                        var generator = new TextGenerator();
                        float height = generator.GetPreferredHeight(text.text, settings) / text.pixelsPerUnit;
                        float width = text.horizontalOverflow == HorizontalWrapMode.Overflow
                            ? generator.GetPreferredWidth(text.text, settings) / text.pixelsPerUnit : 0;
                        labels++;
                        if (height > room.y + 1 || width > room.x + 1)
                        {
                            issues++;
                            report.AppendLine($"OVERFLOW {tag} {text.transform.parent.name} {room} font {size} needs {width:0.0}x{height:0.0}: {text.text}");
                        }
                    }
                    if (!capture) return;
                    camera.Render();
                    RenderTexture.active = target;
                    var image = new Texture2D(1280, 720, TextureFormat.RGB24, false);
                    image.ReadPixels(new Rect(0, 0, 1280, 720), 0, 0);
                    image.Apply();
                    File.WriteAllBytes(Path.Combine(Output, tag + ".png"), image.EncodeToPNG());
                    Object.DestroyImmediate(image);
                    RenderTexture.active = previous;
                }

                foreach (Recipe recipe in lab.Recipes)
                {
                    string key = "RecipeLab.Unlocked." + recipe.Id;
                    prefs[key] = PlayerPrefs.HasKey(key) ? PlayerPrefs.GetInt(key) : (int?)null;
                    lab.Unlock(recipe);
                    lab.Select(recipe);
                    for (int t = 0; t < 5; t++)
                    {
                        lab.ShowTab(t);
                        Check(recipe.Id + "_tab" + t, recipe.Id == "A07" && t == 1
                            || (recipe.Id is "A05" or "A29" or "B02" or "B06" or "B08") && t == 0);
                    }
                    lab.CookRecipe(recipe);
                    PotatoKitchen kitchen = lab.Kitchen;
                    int count = ((PotatoKitchen.StepDef[])typeof(PotatoKitchen).GetField("steps", Private).GetValue(kitchen)).Length;
                    for (int i = 0; i < count; i++)
                    {
                        stepCount++;
                        Call(kitchen, "GoIntro", i);
                        Call(kitchen, "DrawArt");
                        bool sample = (recipe.Id == "A07" || recipe.Id == "A08" || recipe.Id == "A12" || recipe.Id == "C06" || recipe.Id == "C24") && (i == 0 || i == count - 1)
                            || recipe.Id == "C27" && i == 3
                            || recipe.Id is "A05" or "A29" or "B06" or "B08"
                            || recipe.Id == "A01" && i == 4;
                        Check($"{recipe.Id}_step{i + 1}_intro", sample);
                        kitchen.PilotStart();
                        var mode = typeof(PotatoKitchen).GetField("mode", Private);
                        mode.SetValue(kitchen, Enum.Parse(mode.FieldType, "Play"));
                        ((RectTransform)typeof(PotatoKitchen).GetField("readyRect", Private).GetValue(kitchen)).gameObject.SetActive(false);
                        var pilot = new RecipePilot(kitchen.PilotDown, kitchen.PilotUp, kitchen.PilotSubmit);
                        float time = 0;
                        int frame = 0;
                        string previousPrepAction = null;
                        var prepGauges = new List<Gauge>();
                        while (!kitchen.PilotGame.Done && time < kitchen.PilotStep.Time)
                        {
                            time += .05f;
                            ((KitchenContext)typeof(PotatoKitchen).GetField("k", Private).GetValue(kitchen)).Time += .05f;
                            kitchen.PilotGame.Update(.05f, true);
                            pilot.Step(kitchen.PilotGame, kitchen.PilotStep, time);
                            if (frame++ % 20 != 0) continue;
                            Call(kitchen, "UpdateScreen");
                            Call(kitchen, "DrawArt");
                            bool prepPicture = false;
                            if (VegetablePreparation.IsPreparation(kitchen.PilotStep) && recipe.Id is ("A03" or "A08" or "A20" or "C10" or "C27"))
                            {
                                prepGauges.Clear();
                                kitchen.PilotGame.Gauges(prepGauges);
                                string action = prepGauges.Count > 0 ? prepGauges[0].Label : "";
                                prepPicture = action != previousPrepAction;
                                previousPrepAction = action;
                            }
                            Check($"{recipe.Id}_step{i + 1}_play{frame}", sample && frame == 21 || prepPicture);
                        }
                        pilot.Release();
                        var game = kitchen.PilotGame;
                        var result = game.Done ? (game.Score, game.Note) : game.Timeout();
                        Call(kitchen, "Finish", result.Item1, result.Item2);
                        ((RectTransform)typeof(PotatoKitchen).GetField("gradedDetails", Private).GetValue(kitchen)).gameObject.SetActive(true);
                        Check($"{recipe.Id}_step{i + 1}_graded", sample);
                    }
                    Call(kitchen, "GoResult");
                    Call(kitchen, "DrawArt");
                    var typedText = (Text)typeof(PotatoKitchen).GetField("typedText", Private).GetValue(kitchen);
                    typedText.text = (string)typeof(PotatoKitchen).GetField("typedLine", Private).GetValue(kitchen);
                    Check(recipe.Id + "_result", true);
                    Array.Clear((int[])typeof(PotatoKitchen).GetField("scores", Private).GetValue(kitchen), 0, count);
                    Call(kitchen, "GoResult");
                    Call(kitchen, "DrawArt");
                    typedText = (Text)typeof(PotatoKitchen).GetField("typedText", Private).GetValue(kitchen);
                    typedText.text = (string)typeof(PotatoKitchen).GetField("typedLine", Private).GetValue(kitchen);
                    Check(recipe.Id + "_bad_result", recipe.Id == "C06");
                    // Real no-input preparation: do not substitute a finished dish or a synthetic grade.
                    if (recipe.Id is "A03" or "A07")
                    {
                        lab.CookRecipe(recipe);
                        var mode = typeof(PotatoKitchen).GetField("mode", Private);
                        for (int i = 0; i < count; i++)
                        {
                            Call(kitchen, "GoIntro", i);
                            kitchen.PilotStart();
                            mode.SetValue(kitchen, Enum.Parse(mode.FieldType, "Play"));
                            CookingGame game = kitchen.PilotGame;
                            for (float t = 0; !game.Done && t < kitchen.PilotStep.Time; t += .05f) game.Update(.05f, true);
                            var outcome = game.Done ? (game.Score, game.Note) : game.Timeout();
                            Call(kitchen, "Finish", outcome.Item1, outcome.Item2);
                        }
                        Call(kitchen, "GoResult");
                        Call(kitchen, "DrawArt");
                        typedText = (Text)typeof(PotatoKitchen).GetField("typedText", Private).GetValue(kitchen);
                        typedText.text = (string)typeof(PotatoKitchen).GetField("typedLine", Private).GetValue(kitchen);
                        Check(recipe.Id + "_unprepared_result", true);
                    }
                    typeof(RecipeLab).GetMethod("CloseKitchen", Private).Invoke(lab, null);
                    File.WriteAllText(Path.Combine(Output, "progress.txt"), $"{recipe.Id} · screens {screens} · overflows {issues}");
                }
                report.Insert(0, $"recipes {lab.Recipes.Count} · steps {stepCount} · screens {screens} · labels {labels} · overflows {issues}\n");
            }
            catch (Exception e) { report.AppendLine("FAILED " + e); Debug.LogException(e); }
            finally
            {
                foreach (var p in prefs)
                    if (p.Value.HasValue) PlayerPrefs.SetInt(p.Key, p.Value.Value); else PlayerPrefs.DeleteKey(p.Key);
                if (hadSelected) PlayerPrefs.SetString("RecipeLab.Selected", selected); else PlayerPrefs.DeleteKey("RecipeLab.Selected");
                if (hadTab) PlayerPrefs.SetInt("RecipeLab.Tab", tab); else PlayerPrefs.DeleteKey("RecipeLab.Tab");
                PlayerPrefs.Save();
                RenderTexture.active = previous;
                EditorSceneManager.ClosePreviewScene(scene);
                Object.DestroyImmediate(target);
                File.WriteAllText(Path.Combine(Output, "report.txt"), report.ToString());
                Debug.Log("[RecipeTextLayout] " + report.ToString().Split('\n')[0]);
            }
        }
    }
}
