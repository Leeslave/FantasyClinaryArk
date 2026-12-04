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
    internal static class DetailedPreparationAudit
    {
        private const BindingFlags Private = BindingFlags.Instance | BindingFlags.NonPublic;
        private const string Output = "Logs/DetailedPreparationQA";
        private static object Read(object o, string n) => o.GetType().GetField(n, Private).GetValue(o);
        private static void Call(object o, string n, params object[] args) => o.GetType().GetMethod(n, Private).Invoke(o, args);

        public static void RunFromCommandLine()
        {
            Directory.CreateDirectory(Output);
            VegetablePreparationAudit.Run();
            var regression = File.ReadAllText("Logs/RecipeLab/VegetablePrep/report.txt");
            if (!regression.Split('\n')[0].Contains("issues 0")) throw new InvalidOperationException("Preparation regression failed");
            File.WriteAllText(Output + "/regression.txt", regression);
            var report = new StringBuilder();
            var scene = EditorSceneManager.OpenPreviewScene("Assets/Scenes/RecipeLab.unity");
            var previous = RenderTexture.active; var target = new RenderTexture(1280, 720, 24);
            bool hadSelected = PlayerPrefs.HasKey("RecipeLab.Selected"), hadTab = PlayerPrefs.HasKey("RecipeLab.Tab");
            string selected = PlayerPrefs.GetString("RecipeLab.Selected"); int tab = PlayerPrefs.GetInt("RecipeLab.Tab");
            try
            {
                RecipeLab lab = null; Camera camera = null;
                foreach (var root in scene.GetRootGameObjects()) { lab ??= root.GetComponentInChildren<RecipeLab>(true); camera ??= root.GetComponentInChildren<Camera>(true); }
                lab.Build();
                var canvas = lab.GetComponentInChildren<Canvas>(); canvas.renderMode = RenderMode.ScreenSpaceCamera; canvas.worldCamera = camera; canvas.planeDistance = 5;
                camera.scene = scene; camera.targetTexture = target;
                lab.CookRecipe(lab.Recipes.First(r => r.Id == "A03")); var kitchen = lab.Kitchen;
                var context = (KitchenContext)Read(kitchen, "k");
                kitchen.PilotStart();
                var mode = typeof(PotatoKitchen).GetField("mode", Private); mode.SetValue(kitchen, Enum.Parse(mode.FieldType, "Play"));
                ((RectTransform)Read(kitchen, "readyRect")).gameObject.SetActive(false);
                var game = (VegetablePrepGame)kitchen.PilotGame;
                var pilot = new RecipePilot(kitchen.PilotDown, kitchen.PilotUp, kitchen.PilotSubmit);
                var gauges = new List<Gauge>(); int phase = 0, onionFrames = 0, zucchiniFrames = 0;
                string last = ""; bool began = false, middle = false, ended = false; float phaseAt = 0, nextTurn = 0;
                void Save(string tag)
                {
                    Call(kitchen, "UpdateScreen"); Call(kitchen, "DrawArt");
                    lab.GetComponentInChildren<RecipeLabTextLayout>(true)?.Apply(); Canvas.ForceUpdateCanvases();
                    camera.Render(); RenderTexture.active = target;
                    var image = new Texture2D(1280, 720, TextureFormat.RGB24, false);
                    image.ReadPixels(new Rect(0, 0, 1280, 720), 0, 0); image.Apply();
                    File.WriteAllBytes(Output + "/" + tag + ".png", image.EncodeToPNG()); Object.DestroyImmediate(image); RenderTexture.active = previous;
                }
                float time = 0;
                var extra = new HashSet<string>();
                while (!game.Done && time < kitchen.PilotStep.Time)
                {
                    time += .05f; context.Time += .05f; game.Update(.05f, true);
                    if (game.Done) break;
                    gauges.Clear(); game.Gauges(gauges);
                    string current = game.Preparation.Current + ":" + game.Action;
                    if (current != last)
                    {
                        last = current; phase++; began = middle = ended = false; phaseAt = time; nextTurn = 0;
                        report.AppendLine($"{phase:00} {game.Preparation.Vegetable.Name} {game.Action}: {gauges[0].Label}; {gauges[0].ZoneLabel}");
                    }
                    string prefix = $"A03_{phase:00}_{game.Action}";
                    if (!began && time - phaseAt >= .15f) { Save(prefix + "_begin"); began = true; }
                    if (!middle && game.Animation >= .45f && game.Animation <= .65f) { Save(prefix + "_mid"); middle = true; }
                    var item = game.Preparation.Vegetable;
                    string extraTag = item.Onion && game.Action == "cut" && item.V("cut") == 4 ? "onion_lengthwise_half"
                        : item.Onion && game.Action == "cross" && item.V("cross") == 4 ? "onion_cross_half"
                        : item.Zucchini && game.Action == "slabs" && item.V("slabs") == 2 ? "zucchini_slabs_half"
                        : item.Zucchini && game.Action == "strips" && item.V("strips") == 7 ? "zucchini_strips_half"
                        : item.Zucchini && game.Action == "cross" && item.V("cross") == 3 ? "zucchini_dice_half" : null;
                    if (extraTag != null && game.Animation >= .55f && !extra.Contains(extraTag)) { Save(extraTag); extra.Add(extraTag); }
                    if (game.Action.StartsWith("rotate", StringComparison.Ordinal) && game.Animation >= nextTurn && game.Animation >= 0)
                    {
                        bool onion = game.Preparation.Vegetable.Onion;
                        Save((onion ? "onion_turn_" + onionFrames++ : "zucchini_turn_" + zucchiniFrames++)); nextTurn += .1f;
                    }
                    if (!ended && game.Animation < 0 && gauges.Count > 0 && gauges[0].Fill >= gauges[0].ZoneMin && time - phaseAt > 1)
                    { Save(prefix + "_end"); ended = true; }
                    pilot.Step(game, kitchen.PilotStep, time);
                }
                pilot.Release();
                bool ready = game.Preparation.Ready;
                report.AppendLine($"normal done {game.Done}; score {game.Score}; ready {ready}; phases {phase}; time {time:0.00}s; onionTurnFrames {onionFrames}; zucchiniTurnFrames {zucchiniFrames}");
                Save("A03_ready");
                if (!game.Done || game.Score != 100 || !ready || onionFrames < 5 || zucchiniFrames < 5) throw new InvalidOperationException("Detailed preparation did not finish correctly");
                // Stopping after the onion cannot silently grant prepared zucchini to the cooking stage.
                var course = RecipeDishes.Course(lab.Recipes.First(r => r.Id == "A03")); course.Reset();
                var k = new KitchenContext(); var prep = (VegetablePrepGame)course.Steps[0].Make(k);
                var pp = new RecipePilot(prep.Down, prep.Up, prep.Submit);
                for (time = 0; time < course.Steps[0].Time && prep.Preparation.Current == 0; time += .05f)
                { k.Time += .05f; prep.Update(.05f, true); pp.Step(prep, course.Steps[0], time); }
                pp.Release(); prep.Timeout();
                bool blocked = course.Steps[1].Make(k) is UnpreparedVegetablesGame;
                report.AppendLine($"onion-only cooking blocked {blocked}; zucchini ready {prep.Preparation.Items[1].Ready}");
                if (!blocked || prep.Preparation.Items[1].Ready) throw new InvalidOperationException("Uncut zucchini was accepted");
                report.Insert(0, "Detailed preparation issues 0\n");
                File.WriteAllText(Output + "/report.txt", report.ToString());
            }
            finally
            {
                if (hadSelected) PlayerPrefs.SetString("RecipeLab.Selected", selected); else PlayerPrefs.DeleteKey("RecipeLab.Selected");
                if (hadTab) PlayerPrefs.SetInt("RecipeLab.Tab", tab); else PlayerPrefs.DeleteKey("RecipeLab.Tab");
                PlayerPrefs.Save(); RenderTexture.active = previous; EditorSceneManager.ClosePreviewScene(scene); Object.DestroyImmediate(target);
            }
            Debug.Log("[DetailedPreparationAudit] completed");
        }
    }
}
