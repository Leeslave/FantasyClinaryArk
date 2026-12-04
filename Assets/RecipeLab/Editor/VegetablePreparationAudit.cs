using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using UnityEditor;
using UnityEngine;

namespace FantasyClinaryArk.EditorTools
{
    [InitializeOnLoad]
    internal static class VegetablePreparationAudit
    {
        private const string Request = "Logs/RecipeLab/vegetable-prep-audit.request";
        private const string FullSimulation = "Logs/RecipeLab/full-sim.request";
        private const string Output = "Logs/RecipeLab/VegetablePrep";
        static VegetablePreparationAudit() => EditorApplication.update += Poll;
        private static void Poll()
        {
            if (File.Exists(FullSimulation) && !EditorApplication.isCompiling && !EditorApplication.isPlayingOrWillChangePlaymode)
            {
                try { File.Delete(FullSimulation); } catch (IOException) { return; }
                RecipeLabSceneBuilder.SimulateFromCommandLine();
                return;
            }
            if (!File.Exists(Request) || EditorApplication.isCompiling || EditorApplication.isPlayingOrWillChangePlaymode) return;
            try { File.Delete(Request); } catch (IOException) { return; }
            Run();
        }

        [MenuItem("하츠의 식당/양파·파 손질 검사", priority = 8)]
        internal static void Run()
        {
            Directory.CreateDirectory(Output);
            var report = new StringBuilder();
            var recipes = RecipeBook.Parse(AssetDatabase.LoadAssetAtPath<TextAsset>("Assets/RecipeLab/HartsRecipes.txt").text);
            KitchenArt.Build();
            int count = 0, errors = 0;
            foreach (var recipe in recipes.Where(r => VegetablePreparation.HasPreparation(r.Id)))
            {
                count++;
                var course = RecipeDishes.Course(recipe);
                course.Reset?.Invoke();
                var k = new KitchenContext { Amounts = new Batch(), Rice = new RiceBatch(), Udon = new UdonBatch() };
                var def = course.Steps[0];
                CookingGame game = def.Make(k);
                var pilot = new RecipePilot(game.Down, game.Up, game.Submit);
                var gauges = new List<Gauge>();
                string last = "", value = "";
                int phase = 0;
                float t = 0, midAt = -1;
                bool mid = false;
                while (!game.Done && t < def.Time)
                {
                    t += .05f; k.Time += .05f;
                    game.Update(.05f, true);
                    pilot.Step(game, def, t);
                    gauges.Clear(); game.Gauges(gauges);
                    if (gauges.Count == 0) continue;
                    var g = gauges[0];
                    if (g.Label != last)
                    {
                        if (last != "") Save(game, recipe.Id + $"_{phase:00}_end.png");
                        phase++; last = g.Label; value = g.Value;
                        mid = false; midAt = -1;
                        Save(game, recipe.Id + $"_{phase:00}_begin.png");
                        report.AppendLine($"  {phase}. {g.Label} · {g.ZoneLabel}");
                    }
                    if (!mid && value != g.Value && midAt < 0) midAt = t + .2f;
                    if (!mid && midAt > 0 && t >= midAt)
                    {
                        mid = true;
                        Save(game, recipe.Id + $"_{phase:00}_mid.png");
                    }
                }
                pilot.Release();
                int score = game.Done ? game.Score : game.Timeout().score;
                bool usable = !(course.Steps[1].Make(k) is UnpreparedVegetablesGame);
                if (!game.Done || score != 100 || !usable) errors++;
                report.AppendLine($"{recipe.Id} normal: {(game.Done ? "done" : "timeout")} {t:0.0}s, score {score}, ready {usable}, phases {phase}");
                Save(game, recipe.Id + "_ready.png");

                course = RecipeDishes.Course(recipe); course.Reset?.Invoke();
                k = new KitchenContext { Amounts = new Batch(), Rice = new RiceBatch(), Udon = new UdonBatch() };
                def = course.Steps[0]; game = def.Make(k);
                for (t = 0; t < def.Time; t += .05f) { k.Time += .05f; game.Update(.05f, true); }
                score = game.Timeout().score;
                var blocked = course.Steps[1].Make(k);
                blocked.Update(.05f, true);
                bool stopped = blocked is UnpreparedVegetablesGame && blocked.Score == 0;
                if (score != 0 || !stopped) errors++;
                report.AppendLine($"{recipe.Id} no input: score {score}, cooking blocked {stopped}, {course.Measure}");
                Save(blocked, recipe.Id + "_unprepared.png");
                using (var art = new ArtDisposable())
                {
                    course.DrawResult(art.Canvas, k);
                    art.Canvas.Upload();
                    File.WriteAllBytes(Path.Combine(Output, recipe.Id + "_unprepared_result.png"), art.Canvas.Texture.EncodeToPNG());
                }
            }
            report.Insert(0, $"recipes {count} · preparation issues {errors}\n");
            File.WriteAllText(Path.Combine(Output, "report.txt"), report.ToString());
            Debug.Log("[VegetablePreparationAudit] " + report.ToString().Split('\n')[0]);
        }

        private static void Save(CookingGame game, string name)
        {
            using (var art = new ArtDisposable())
            {
                game.Art(art.Canvas); game.ArtTop(art.Canvas); art.Canvas.Upload();
                File.WriteAllBytes(Path.Combine(Output, name), art.Canvas.Texture.EncodeToPNG());
            }
        }

        private sealed class ArtDisposable : System.IDisposable
        {
            internal readonly PixelCanvas Canvas = new PixelCanvas(320, 180);
            internal ArtDisposable() => Canvas.Clear(new Color32(41, 27, 26, 255));
            public void Dispose() => Object.DestroyImmediate(Canvas.Texture);
        }
    }
}
