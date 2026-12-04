using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Reflection;
using System.Text;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using Object = UnityEngine.Object;

namespace FantasyClinaryArk.EditorTools
{
    [InitializeOnLoad]
    internal static class VegetableSpriteScreenPreview
    {
        private const string Request = "Logs/RecipeLab/vegetable-sprite-preview.request";
        private const string Output = "ArtTest/Vegetables/Screens";
        private const BindingFlags Private = BindingFlags.Instance | BindingFlags.NonPublic;
        static VegetableSpriteScreenPreview() => EditorApplication.update += Poll;
        private static void Poll()
        {
            if (!File.Exists(Request) || EditorApplication.isCompiling || EditorApplication.isPlayingOrWillChangePlaymode) return;
            try { File.Delete(Request); } catch (IOException) { return; }
            try { Run(); }
            catch (Exception e) { File.WriteAllText("ArtTest/Vegetables/preview-error.txt", e.ToString()); Debug.LogException(e); }
        }

        [MenuItem("하츠의 식당/대파·양파 새 그림 화면 확인", priority = 9)]
        internal static void Run()
        {
            foreach (string path in Directory.GetFiles("Assets/RecipeLab/Resources/Vegetables", "*.png"))
            {
                var importer = (TextureImporter)AssetImporter.GetAtPath(path.Replace('\\', '/'));
                if (importer.isReadable && importer.filterMode == FilterMode.Point && !importer.mipmapEnabled) continue;
                importer.isReadable = true;
                importer.filterMode = FilterMode.Point;
                importer.mipmapEnabled = false;
                importer.textureCompression = TextureImporterCompression.Uncompressed;
                importer.npotScale = TextureImporterNPOTScale.None;
                importer.SaveAndReimport();
            }
            VegetablePreparationAudit.Run();
            Directory.CreateDirectory(Output);
            bool hadSelection = PlayerPrefs.HasKey("RecipeLab.Selected"), hadTab = PlayerPrefs.HasKey("RecipeLab.Tab");
            string selected = PlayerPrefs.GetString("RecipeLab.Selected", "");
            int tab = PlayerPrefs.GetInt("RecipeLab.Tab", 0);
            var scene = EditorSceneManager.OpenPreviewScene("Assets/Scenes/RecipeLab.unity");
            RenderTexture previous = RenderTexture.active;
            var target = new RenderTexture(1280, 720, 24);
            var report = new StringBuilder();
            try
            {
                RecipeLab lab = null;
                Camera camera = null;
                foreach (var root in scene.GetRootGameObjects())
                {
                    lab ??= root.GetComponentInChildren<RecipeLab>(true);
                    camera ??= root.GetComponentInChildren<Camera>(true);
                }
                lab.Build();
                var canvas = lab.GetComponentInChildren<Canvas>();
                canvas.renderMode = RenderMode.ScreenSpaceCamera;
                canvas.worldCamera = camera;
                canvas.planeDistance = 5;
                camera.targetTexture = target;
                camera.scene = scene;

                void Call(PotatoKitchen kitchen, string name, params object[] args) => typeof(PotatoKitchen).GetMethod(name, Private).Invoke(kitchen, args);
                foreach (string id in new[] { "A03", "A07", "A08", "A20", "C10", "C27" })
                {
                    lab.CookRecipe(lab.Recipes.First(r => r.Id == id));
                    var kitchen = lab.Kitchen;
                    kitchen.PilotStart();
                    var mode = typeof(PotatoKitchen).GetField("mode", Private);
                    mode.SetValue(kitchen, Enum.Parse(mode.FieldType, "Play"));
                    ((RectTransform)typeof(PotatoKitchen).GetField("readyRect", Private).GetValue(kitchen)).gameObject.SetActive(false);
                    var context = (KitchenContext)typeof(PotatoKitchen).GetField("k", Private).GetValue(kitchen);
                    var pilot = new RecipePilot(kitchen.PilotDown, kitchen.PilotUp, kitchen.PilotSubmit);
                    var gauges = new List<Gauge>();
                    string label = "";
                    float time = 0, phaseAt = 0;
                    int phase = 0, captures = 0;
                    bool saved = false, savedMid = false;
                    while (!kitchen.PilotGame.Done && time < kitchen.PilotStep.Time)
                    {
                        time += .05f; context.Time += .05f;
                        kitchen.PilotGame.Update(.05f, true);
                        pilot.Step(kitchen.PilotGame, kitchen.PilotStep, time);
                        gauges.Clear(); kitchen.PilotGame.Gauges(gauges);
                        if (gauges.Count == 0) continue;
                        if (label != gauges[0].Label) { label = gauges[0].Label; phase++; phaseAt = time; saved = savedMid = false; }
                        bool first = !saved && time - phaseAt >= .2f;
                        bool mid = !savedMid && time - phaseAt >= 1.5f && (label.Contains("썰기") || label.Contains("나란히"));
                        if (!first && !mid) continue;
                        if (first) saved = true; else savedMid = true;
                        Call(kitchen, "UpdateScreen"); Call(kitchen, "DrawArt");
                        lab.GetComponentInChildren<RecipeLabTextLayout>(true)?.Apply();
                        Canvas.ForceUpdateCanvases();
                        camera.Render(); RenderTexture.active = target;
                        var image = new Texture2D(1280, 720, TextureFormat.RGB24, false);
                        image.ReadPixels(new Rect(0, 0, 1280, 720), 0, 0); image.Apply();
                        File.WriteAllBytes(Output + $"/{id}_{phase:00}" + (first ? "" : "_mid") + ".png", image.EncodeToPNG());
                        Object.DestroyImmediate(image); RenderTexture.active = previous;
                        report.AppendLine($"{id}_{phase:00}: {label}"); captures++;
                    }
                    pilot.Release();
                    int score = kitchen.PilotGame.Done ? kitchen.PilotGame.Score : kitchen.PilotGame.Timeout().score;
                    report.AppendLine($"{id}: done {kitchen.PilotGame.Done}, score {score}, captures {captures}");
                    if (score != 100) throw new InvalidOperationException(id + " preparation did not score 100.");
                    typeof(RecipeLab).GetMethod("CloseKitchen", Private).Invoke(lab, null);
                }
            }
            finally
            {
                if (hadSelection) PlayerPrefs.SetString("RecipeLab.Selected", selected); else PlayerPrefs.DeleteKey("RecipeLab.Selected");
                if (hadTab) PlayerPrefs.SetInt("RecipeLab.Tab", tab); else PlayerPrefs.DeleteKey("RecipeLab.Tab");
                PlayerPrefs.Save();
                RenderTexture.active = previous;
                EditorSceneManager.ClosePreviewScene(scene);
                Object.DestroyImmediate(target);
                File.WriteAllText(Output + "/report.txt", report.ToString());
            }
        }
    }
}
