using System;
using System.IO;
using System.Linq;
using System.Reflection;
using System.Text;
using UnityEditor;
using UnityEngine;

namespace FantasyClinaryArk.EditorTools
{
    [InitializeOnLoad]
    internal static class RecipeRevisionAudit
    {
        private const string Request = "Logs/RecipeLab/recipe-revision-audit.request";
        static RecipeRevisionAudit() => EditorApplication.update += Poll;
        private static void Poll()
        {
            if (!File.Exists(Request) || EditorApplication.isCompiling || EditorApplication.isPlayingOrWillChangePlaymode) return;
            File.Delete(Request);
            Run();
        }

        public static void ValidateFromCommandLine()
        {
            Run();
            RecipeLabSceneBuilder.SimulateFromCommandLine();
            RecipePreviewAudit.Run();
            if (!File.ReadAllText("Logs/RecipeLab/RecipeRevisionAudit.txt").Contains("issues 0") ||
                !File.ReadAllLines("Logs/RecipeLab/RecipeLabPlaytest.txt")[0].Contains("failures 0") ||
                !File.ReadAllLines("Logs/RecipeLab/RecipeLabPlaytest.txt")[0].Contains("overflows 0") ||
                !File.ReadAllLines("Logs/RecipeLab/RecipePreviewAudit.txt")[0].Contains("issues 0"))
                throw new InvalidOperationException("Recipe revision validation failed; inspect Logs/RecipeLab reports.");
        }

        public static void ValidateWithScreensFromCommandLine()
        {
            ValidateFromCommandLine();
            RecipeTextLayoutAudit.Run();
            if (!File.ReadAllLines("Logs/RecipeLab/TextLayout/Report.txt")[0].Contains("overflows 0"))
                throw new InvalidOperationException("Recipe UI validation failed; inspect TextLayout/Report.txt.");
        }

        [MenuItem("하츠의 식당/출처 보완 레시피 검사", priority = 9)]
        internal static void Run()
        {
            var report = new StringBuilder();
            int issues = 0;
            void Check(bool ok, string label)
            {
                report.AppendLine((ok ? "PASS " : "FAIL ") + label);
                if (!ok) issues++;
            }
            var raw = AssetDatabase.LoadAssetAtPath<TextAsset>("Assets/RecipeLab/HartsRecipes.txt");
            var revised = Resources.Load<TextAsset>("HartsRecipesRevised");
            Check(revised != null, "working edition is packaged as a runtime TextAsset");
            if (revised == null) throw new InvalidOperationException(report.ToString());
            var originals = RecipeBook.ParseDocument(raw.text);
            var recipes = RecipeBook.Parse(raw.text);
            Check(recipes.Count == 64 && originals.Count == 64, "64 recipes retained");
            Check(recipes.Select(r => r.Id).SequenceEqual(originals.Select(r => r.Id)), "original ID order retained");
            Check(recipes.All(r => r.Original != null && r.SourceUrl == r.Original.SourceUrl), "original Notion sources retained");
            var sourcePage = typeof(RecipeLab).GetMethod("SourcePage", BindingFlags.NonPublic | BindingFlags.Static);
            int revisions = 0;
            foreach (var recipe in recipes)
            {
                bool changed = recipe.Notes.Any(n => n.StartsWith("(보완 · 2026-11-26)"));
                if (changed) revisions++;
                string currentOriginal = (string)sourcePage.Invoke(null, new object[] { recipe });
                string baselineOriginal = (string)sourcePage.Invoke(null, new object[] { recipe.Original });
                Check(currentOriginal == baselineOriginal, recipe.Id + " original tab unchanged");
                if (changed)
                    Check(recipe.Links.Any(l => l.Label.StartsWith("보완 참고")), recipe.Id + " has supplemental references");
                if (recipe.Id != "A02" && recipe.Id != "A04")
                    Check(RecipeDishes.Course(recipe) != null, recipe.Id + " dedicated course retained");
            }
            Check(revisions == 50, "50 targeted revisions, 14 unchanged recipes");
            var rice = recipes.Single(r => r.Id == "A05");
            Check(rice.Flow.Ingredients.Any(l => l.Text.Contains("15mL")), "fried rice working edition uses 15mL soy sauce");
            Check(((string)sourcePage.Invoke(null, new object[] { rice })).Contains("3~4큰술"), "fried rice original retains its original quantity");
            Check(RecipeBook.Parse("## 상현하우스 기본 레시피\n### A05 테스트\n#### 재료\n- 밥 1공기").Count == 1,
                "small documents are not replaced by the working edition");
            report.Insert(0, $"recipes {recipes.Count} · revised {revisions} · issues {issues}\n");
            Directory.CreateDirectory("Logs/RecipeLab");
            File.WriteAllText("Logs/RecipeLab/RecipeRevisionAudit.txt", report.ToString());
            Debug.Log("[RecipeRevisionAudit] " + report.ToString().Split('\n')[0]);
        }
    }
}
