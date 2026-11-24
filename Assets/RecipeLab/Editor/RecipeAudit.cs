using System.Collections.Generic;
using System.IO;
using System.Text;
using UnityEditor;
using UnityEngine;

namespace FantasyClinaryArk.EditorTools
{
    /// <summary>
    /// Writes Docs/RecipeQuality/RECIPE_AUDIT_AUTO.md: for every recipe, which document steps each kitchen minigame
    /// covers, which steps lost their own action by being folded into another minigame, and which cooking actions
    /// (반죽, 오븐, 찢기, 계란 깨기 …) have no matching minigame yet. It is a machine check to read alongside the
    /// hand-written RECIPE_AUDIT.md, not a verdict.
    /// </summary>
    internal static class RecipeAudit
    {
        private const string DocumentPath = "Assets/RecipeLab/HartsRecipes.txt";
        private const string OutputPath = "Docs/RecipeQuality/RECIPE_AUDIT_AUTO.md";

        /// <summary>A cooking action named in the text, and the minigame kinds that can actually play it (none = missing).</summary>
        private static readonly (string Label, string[] Words, StepKind[] Plays)[] Actions =
        {
            ("반죽·치대기", new[] { "반죽을 치", "치대", "반죽합", "반죽해", "반죽을 만" }, new StepKind[0]),
            ("발효·휴지", new[] { "발효", "휴지" }, new[] { StepKind.Wait }),
            ("오븐·에어프라이어", new[] { "오븐", "에어프라이어" }, new StepKind[0]),
            ("냉장·냉동·굳히기", new[] { "냉장", "냉동실", "얼려", "얼린", "굳히", "굳혀" }, new[] { StepKind.Wait }),
            ("결대로 찢기", new[] { "찢" }, new StepKind[0]),
            ("중탕", new[] { "중탕" }, new StepKind[0]),
            ("계란 깨기", new[] { "계란을 깨", "달걀을 깨", "계란 3알을 까", "알을 까", "계란을 까", "달걀을 까", "깨 넣", "깨서" }, new StepKind[0]),
            ("스크램블", new[] { "스크램블" }, new StepKind[0]),
            ("으깨기", new[] { "으깨", "으깬" }, new StepKind[0]),
            ("강판 갈기", new[] { "강판" }, new StepKind[0]),
            ("말기·싸기·접기", new[] { "말아", "돌돌", "싸서", "감싸", "접어" }, new StepKind[0]),
            ("층 쌓기·조립", new[] { "층층", "쌓아", "쌓고", "겹겹", "샌드" }, new StepKind[0]),
            ("탈형·뒤집어 꺼내기", new[] { "뒤집어 꺼", "틀에서", "탈형" }, new StepKind[0]),
            ("뒤집기", new[] { "뒤집" }, new[] { StepKind.Sear, StepKind.Fry }),
            ("튀기기", new[] { "튀기", "튀겨", "튀깁" }, new[] { StepKind.Fry }),
            ("삶기·데치기", new[] { "삶", "데치", "데쳐" }, new[] { StepKind.Simmer }),
            ("졸이기", new[] { "졸이", "졸여", "졸입" }, new[] { StepKind.Simmer }),
            ("볶기", new[] { "볶" }, new[] { StepKind.Sear }),
        };

        private static string Kind(StepKind kind) => kind switch
        {
            StepKind.Gather => "재료 모으기", StepKind.Chop => "썰기", StepKind.Stir => "섞기", StepKind.Pour => "붓기",
            StepKind.Sear => "굽기·볶기(팬 타이밍)", StepKind.Fry => "튀기기(팬 타이밍)", StepKind.Simmer => "불 조절", StepKind.Wait => "시간 넘김",
            StepKind.Season => "뿌리기", _ => "담기"
        };

        [MenuItem("하츠의 식당/레시피 감사표 만들기 (개발용)", priority = 3)]
        internal static void AuditFromCommandLine()
        {
            var document = AssetDatabase.LoadAssetAtPath<TextAsset>(DocumentPath);
            var summary = new StringBuilder();
            var detail = new StringBuilder();
            int recipes = 0, lostTotal = 0, missingTotal = 0;
            summary.AppendLine("| ID | 요리 | 원문 단계 | 미니게임 | 다른 게임에 흡수된 원문 단계 | 맞는 조작이 없는 행동 | 코스 출처 |");
            summary.AppendLine("|---|---|---:|---:|---:|---|---|");

            foreach (Recipe recipe in RecipeBook.Parse(document.text))
            {
                recipes++;
                KitchenCourse? story = RecipeCourse.StoryCourse(recipe);
                PotatoKitchen.StepDef[] crafted = RecipeDishes.Steps(recipe);
                int sourceSteps = recipe.Flow.Cooking.Count + recipe.Flow.Plating.Count;
                detail.AppendLine($"## {recipe.Id} {recipe.Name}");
                detail.AppendLine();

                if (story != null || crafted != null)
                {
                    PotatoKitchen.StepDef[] defs = crafted ?? PotatoKitchen.StorySteps(story.Value);
                    string origin = crafted != null ? "전용 코스 (RecipeDishes)" : $"본편 주방 ({story.Value})";
                    summary.AppendLine($"| {recipe.Id} | {recipe.Name} | {sourceSteps} | {defs.Length} | – | – | {origin} |");
                    detail.AppendLine($"{origin} · 미니게임 {defs.Length}개. 전용 게임과 전용 아트를 쓰므로 자동 분류 검사 대상이 아닙니다.");
                    detail.AppendLine();
                    detail.AppendLine("| # | 미니게임 | 원문 대응 (Clue) |");
                    detail.AppendLine("|---|---|---|");
                    for (int i = 0; i < defs.Length; i++)
                        detail.AppendLine($"| {i + 1} | {defs[i].Name} | {Cell(defs[i].Clue)} |");
                    detail.AppendLine();
                    continue;
                }

                List<StepPlan> plans = RecipeCourse.Plans(recipe);
                int lost = 0;
                var missing = new SortedSet<string>();
                detail.AppendLine("| # | 미니게임 (조작) | 원문 | 원문 문장 | 자동 판정 |");
                detail.AppendLine("|---|---|---|---|---|");
                for (int i = 0; i < plans.Count; i++)
                {
                    StepPlan plan = plans[i];
                    if (plan.Sources.Count == 0)
                    {
                        detail.AppendLine($"| {i + 1} | {Cell(plan.Name)} ({Kind(plan.Kind)}) | – | {(plan.Kind == StepKind.Gather ? "재료 목록" : "원문에 없는 보완 단계")} | |");
                        continue;
                    }

                    foreach ((int number, StepKind own, string text) in plan.Sources)
                    {
                        var flags = new List<string>();
                        if (own != plan.Kind)
                        {
                            lost++;
                            flags.Add($"**흡수**: 원래 '{Kind(own)}' 단계");
                        }

                        foreach ((string label, string[] words, StepKind[] plays) in Actions)
                        {
                            if (!FoodLook.Has(text, words))
                                continue;
                            if (System.Array.IndexOf(plays, plan.Kind) >= 0)
                                continue;
                            flags.Add(plays.Length == 0 ? $"**조작 없음**: {label}" : $"**불일치**: {label} → {Kind(plan.Kind)}");
                            missing.Add(label);
                        }

                        detail.AppendLine($"| {i + 1} | {Cell(plan.Name)} ({Kind(plan.Kind)}) | {number}번 | {Cell(Clip(text, 110))} | {string.Join("<br>", flags)} |");
                    }
                }

                detail.AppendLine();
                detail.AppendLine("완성 화면: 공통 `RecipeArt.Dish` (재료 색 원형 혼합) — 요리 고유 표현 아님.");
                detail.AppendLine();
                lostTotal += lost;
                missingTotal += missing.Count;
                summary.AppendLine($"| {recipe.Id} | {recipe.Name} | {sourceSteps} | {plans.Count} | {lost} | {string.Join(", ", missing)} | 자동 분류 (공통 게임) |");
            }

            var output = new StringBuilder();
            output.AppendLine("# 레시피 자동 감사표 (기계 검사)");
            output.AppendLine();
            output.AppendLine($"`RecipeAudit.AuditFromCommandLine`이 `{DocumentPath}`와 현재 코스 생성 코드로 만든 표입니다. 다시 만들면 덮어씁니다. 사람이 판단한 내용은 `RECIPE_AUDIT.md`에 있습니다.");
            output.AppendLine();
            output.AppendLine($"- 레시피 {recipes}개 · 다른 게임에 흡수된 원문 단계 {lostTotal}개 · 맞는 조작이 없는 행동 종류(레시피별 합) {missingTotal}개");
            output.AppendLine("- **흡수**: 원문 단계 하나를 따로 분류하면 다른 조작이었는데, 7단계 제한이나 같은 종류 합치기로 옆 미니게임에 묻혀 그 행동을 플레이하지 않음.");
            output.AppendLine("- **조작 없음**: 원문에 있는 행동을 하는 미니게임이 아직 없음. **불일치**: 그 행동을 하는 게임은 있지만 다른 게임으로 배정됨.");
            output.AppendLine();
            output.Append(summary);
            output.AppendLine();
            output.Append(detail);

            Directory.CreateDirectory(Path.GetDirectoryName(OutputPath));
            File.WriteAllText(OutputPath, output.ToString(), new UTF8Encoding(false));
            Debug.Log($"[RecipeLab] audit written · {recipes} recipes · {lostTotal} folded steps · {missingTotal} missing actions");
        }

        private static string Clip(string text, int max) => text.Length <= max ? text : text.Substring(0, max - 1) + "…";
        private static string Cell(string text) => (text ?? "").Replace("|", "\\|").Replace("\n", " ");
    }
}
