using System;
using System.IO;
using System.Text;
using UnityEditor;
using UnityEngine;

namespace FantasyClinaryArk.EditorTools
{
    /// <summary>Exercises both button playback input policies against all recipes, without overriding any grades.</summary>
    [InitializeOnLoad]
    internal static class RecipePreviewAudit
    {
        private const string Request = "Logs/RecipeLab/preview-audit.request";
        private const string WebRequest = "Logs/RecipeLab/preview-web-build.request";
        static RecipePreviewAudit() => EditorApplication.update += Poll;
        private static void Poll()
        {
            if (File.Exists(WebRequest) && !EditorApplication.isCompiling && !EditorApplication.isPlayingOrWillChangePlaymode)
            {
                try { File.Delete(WebRequest); } catch (IOException) { return; }
                RecipeLabSceneBuilder.BuildWebFromCommandLine();
                return;
            }
            if (!File.Exists(Request) || EditorApplication.isCompiling || EditorApplication.isPlayingOrWillChangePlaymode) return;
            try { File.Delete(Request); } catch (IOException) { return; }
            Run();
        }

        [MenuItem("하츠의 식당/성공·실패 자동 재생 검사", priority = 6)]
        internal static void Run()
        {
            var report = new StringBuilder();
            var detail = new StringBuilder();
            int recipes = 0, issues = 0;
            foreach (Recipe recipe in RecipeBook.Parse(AssetDatabase.LoadAssetAtPath<TextAsset>("Assets/RecipeLab/HartsRecipes.txt").text))
            {
                int[] averages = new int[2];
                for (int mode = 0; mode < 2; mode++)
                {
                    KitchenCourse? story = RecipeCourse.StoryCourse(recipe);
                    var course = story.HasValue
                        ? new PotatoKitchen.CustomCourse { Dish = recipe.Name, Steps = PotatoKitchen.StorySteps(story.Value) }
                        : RecipeDishes.Course(recipe) ?? RecipeCourse.Build(recipe);
                    course.Reset?.Invoke();
                    var context = new KitchenContext { Amounts = new Batch(), Udon = new UdonBatch(), Rice = new RiceBatch() };
                    int total = 0;
                    foreach (var def in course.Steps)
                    {
                        var game = def.Make(context);
                        var success = new RecipePilot(game.Down, game.Up, game.Submit);
                        var failure = new RecipeFailurePilot(game.Down, game.Up, game.Submit,
                            RecipeFailurePilot.MissesStep(recipe.Id, Array.IndexOf(course.Steps, def)));
                        float time = 0;
                        while (!game.Done && time < def.Time)
                        {
                            time += .05f;
                            context.Time += .05f;
                            game.Update(.05f, true);
                            context.Parts.Update(.05f);
                            if (mode == 0 || VegetablePreparation.IsPreparation(def)) success.Step(game, def, time); else failure.Step(game, def, time);
                            _ = game.Shout;
                        }
                        success.Release();
                        failure.Release();
                        (int score, string note) = game.Done ? (game.Score, game.Note) : game.Timeout();
                        total += score;
                        detail.AppendLine($"{recipe.Id} {(mode == 0 ? "success" : "failure")} {def.Name}: {score}, {(game.Done ? "done" : "timeout")}, {time:0.0}s, {note}");
                    }
                    averages[mode] = Mathf.RoundToInt((float)total / course.Steps.Length);
                }
                recipes++;
                bool bad = averages[0] < 90 || averages[1] >= 45;
                if (bad) issues++;
                report.AppendLine($"{recipe.Id} {recipe.Name}: success {averages[0]}, failure {averages[1]}{(bad ? " CHECK" : "")}");
            }
            report.Insert(0, $"recipes {recipes} · playback issues {issues}\n");
            Directory.CreateDirectory("Logs/RecipeLab");
            File.WriteAllText("Logs/RecipeLab/RecipePreviewAudit.txt", report + "\n" + detail);
            Debug.Log("[RecipePreviewAudit] " + report.ToString().Split('\n')[0]);
        }
    }
}
