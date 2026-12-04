using System.Collections.Generic;
using System.Text.RegularExpressions;

// The 레시피 연구소 editor tool (scene builder, parse report) reads the recipe types.
[assembly: System.Runtime.CompilerServices.InternalsVisibleTo("Assembly-CSharp-Editor")]

namespace FantasyClinaryArk
{
    /// <summary>
    /// Reads the 상현하우스 recipe document (HartsRecipes.txt, the Notion export written for Claude) into recipes.
    /// The document is kept as it was exported so it can be replaced by a newer export without code changes.
    /// </summary>
    internal static class RecipeBook
    {
        public static readonly string[] Categories = { "상현하우스 기본 레시피", "상마카세 코스", "심야식당 재현 레시피" };
        public static readonly string[] ShortCategories = { "기본", "상마카세", "심야식당" };

        private static readonly Regex RecipeHeading = new Regex(@"^### ([ABC]\d{2}) (.+)$");
        private static readonly Regex Numbered = new Regex(@"^(\s*)(\d+)\.\s+(.*)$");
        private static readonly Regex Bulleted = new Regex(@"^(\s*)[-*]\s+(.*)$");
        private static readonly Regex WholeLink = new Regex(@"^\[([^\]]+)\]\(([^)]+)\)$");
        private static readonly Regex InlineLink = new Regex(@"\[([^\]]+)\]\(([^)]+)\)");
        private static readonly Regex BracketHeading = new Regex(@"^\[([^\]]+)\]$");
        private static readonly Regex BoldHeading = new Regex(@"^\*\*([^*]+)\*\*$");
        private static readonly Regex UsageRow = new Regex(@"^\|\s*([^|]+?)\s*\|.*\[([ABC]\d{2})");

        public static List<Recipe> Parse(string text)
        {
            List<Recipe> originals = ParseDocument(text);
            // Only the complete archived export opts into the sourced working edition.
            // Small parser fixtures and unrelated documents must remain independent.
            if (originals.Count != 64 || !text.StartsWith("# 상현하우스 요리 레시피 모음"))
                return originals;
            var revised = UnityEngine.Resources.Load<UnityEngine.TextAsset>("HartsRecipesRevised");
            if (revised == null)
                return originals;
            List<Recipe> recipes = ParseDocument(revised.text);
            if (recipes.Count != originals.Count)
                throw new System.FormatException("보완 레시피와 보존 원문의 개수가 다릅니다.");
            for (int i = 0; i < recipes.Count; i++)
            {
                if (recipes[i].Id != originals[i].Id || recipes[i].Name != originals[i].Name ||
                    recipes[i].Category != originals[i].Category)
                    throw new System.FormatException("보완 레시피의 ID·이름·분류가 원문과 다릅니다.");
                recipes[i].Original = originals[i];
            }
            return recipes;
        }

        internal static List<Recipe> ParseDocument(string text)
        {
            var recipes = new List<Recipe>();
            var usage = new Dictionary<string, List<string>>();
            int category = -1;
            Recipe recipe = null;
            RecipeBlock block = null;
            string[] lines = text.Replace("\r\n", "\n").Split('\n');

            foreach (string raw in lines)
            {
                string line = raw.TrimEnd();
                string trimmed = line.Trim();

                // "| 에이미의 개업 전 감자전 | [A02 감자전](#a02) |": where the game already uses a recipe.
                Match row = UsageRow.Match(trimmed);
                if (recipe == null && row.Success)
                {
                    string id = row.Groups[2].Value;
                    if (!usage.TryGetValue(id, out List<string> uses))
                        usage[id] = uses = new List<string>();
                    uses.Add(row.Groups[1].Value);
                    continue;
                }

                if (trimmed.StartsWith("## ") && !trimmed.StartsWith("### "))
                {
                    category = System.Array.IndexOf(Categories, trimmed.Substring(3).Trim());
                    recipe = null;
                    block = null;
                    continue;
                }

                Match heading = RecipeHeading.Match(trimmed);
                if (heading.Success && category >= 0)
                {
                    recipe = new Recipe(heading.Groups[1].Value, heading.Groups[2].Value.Trim(), category);
                    recipes.Add(recipe);
                    block = null;
                    continue;
                }

                if (recipe == null || trimmed.Length == 0 || trimmed.StartsWith("<a id"))
                    continue;

                if (trimmed.StartsWith("#### "))
                {
                    block = new RecipeBlock(trimmed.Substring(5).Trim());
                    recipe.Blocks.Add(block);
                    continue;
                }

                if (trimmed.StartsWith("##### ") || trimmed.StartsWith("###### "))
                {
                    string sub = trimmed.TrimStart('#').Trim();
                    if (block == null)
                    {
                        block = new RecipeBlock(sub);
                        recipe.Blocks.Add(block);
                    }
                    else
                    {
                        block.Lines.Add(new RecipeLine(LineKind.Heading, 0, 0, sub));
                    }
                    continue;
                }

                Match link = WholeLink.Match(trimmed);
                if (link.Success)
                {
                    string label = link.Groups[1].Value, url = link.Groups[2].Value;
                    if (label.EndsWith("노션 원문"))
                        recipe.SourceUrl = url;
                    else if (!url.StartsWith("#"))
                        recipe.Links.Add((label, url));
                    continue;
                }

                // "> **원작**: …" and "**분량**: 1인분 · **예상 시간**: 10분" describe the dish, not a step.
                if (trimmed.StartsWith(">"))
                {
                    recipe.Meta.Add(Clean(trimmed.TrimStart('>', ' ')));
                    continue;
                }

                if (block == null)
                {
                    string note = Clean(trimmed);
                    if (trimmed.StartsWith("**분량**") || note.StartsWith("노션 DB에 기록된"))
                        recipe.Meta.Add(note);
                    else
                        recipe.Notes.Add(note);
                    continue;
                }

                Match bracket = BracketHeading.Match(trimmed);
                Match bold = BoldHeading.Match(trimmed);
                if (bracket.Success || bold.Success)
                {
                    string sub = bracket.Success ? bracket.Groups[1].Value : bold.Groups[1].Value;
                    if (!sub.StartsWith("※"))
                    {
                        block.Lines.Add(new RecipeLine(LineKind.Heading, 0, 0, Clean(sub)));
                        continue;
                    }
                }

                Match number = Numbered.Match(line);
                if (number.Success)
                {
                    block.Lines.Add(new RecipeLine(LineKind.Step, Indent(number.Groups[1].Value),
                        int.Parse(number.Groups[2].Value), Clean(number.Groups[3].Value)));
                    continue;
                }

                Match bullet = Bulleted.Match(line);
                if (bullet.Success)
                {
                    block.Lines.Add(new RecipeLine(LineKind.Bullet, Indent(bullet.Groups[1].Value), 0,
                        Clean(bullet.Groups[2].Value)));
                    continue;
                }

                block.Lines.Add(new RecipeLine(LineKind.Text, Indent(line.Substring(0, line.Length - line.TrimStart().Length)),
                    0, Clean(trimmed)));
            }

            foreach (Recipe r in recipes)
            {
                if (usage.TryGetValue(r.Id, out List<string> uses))
                    r.Usage.AddRange(uses);
                RecipeFlow.Build(r);
            }

            return recipes;
        }

        private static int Indent(string space) => space.Replace("\t", "    ").Length >= 2 ? 1 : 0;

        /// <summary>Drops markdown marks (bold, links) and escapes rich-text brackets.</summary>
        public static string Clean(string text)
        {
            text = InlineLink.Replace(text, "$1");
            text = text.Replace("**", "");
            return text.Replace("<", "‹").Replace(">", "›");
        }
    }

    internal enum LineKind { Heading, Step, Bullet, Text }

    internal sealed class RecipeLine
    {
        public readonly LineKind Kind;
        public readonly int Indent;
        public readonly int Number;
        public readonly string Text;

        public RecipeLine(LineKind kind, int indent, int number, string text)
        {
            Kind = kind;
            Indent = indent;
            Number = number;
            Text = text;
        }
    }

    internal sealed class RecipeBlock
    {
        public readonly string Title;
        public readonly List<RecipeLine> Lines = new List<RecipeLine>();

        public RecipeBlock(string title) => Title = title;
    }

    internal sealed class Recipe
    {
        public readonly string Id;
        public readonly string Name;
        public readonly int Category;
        public readonly List<string> Meta = new List<string>();
        public readonly List<string> Notes = new List<string>();
        public readonly List<RecipeBlock> Blocks = new List<RecipeBlock>();
        public readonly List<(string Label, string Url)> Links = new List<(string, string)>();
        public readonly List<string> Usage = new List<string>();
        public string SourceUrl;
        // The source tab always shows the unchanged archived export, not the working edition.
        public Recipe Original;

        // Filled by RecipeFlow: the recipe laid out as 재료 소개 → 조리 → 플레이팅 → 완성.
        public RecipeFlow Flow;

        public Recipe(string id, string name, int category)
        {
            Id = id;
            Name = name;
            Category = category;
        }

        /// <summary>True when the document marks part of this recipe as 보완 (added where the Notion page was empty).</summary>
        public bool HasSupplement
        {
            get
            {
                foreach (string note in Notes)
                    if (note.Contains("보완"))
                        return true;
                foreach (RecipeBlock block in Blocks)
                {
                    if (block.Title.Contains("보완"))
                        return true;
                    foreach (RecipeLine line in block.Lines)
                        if (line.Text.Contains("(보완)"))
                            return true;
                }
                return false;
            }
        }
    }
}
