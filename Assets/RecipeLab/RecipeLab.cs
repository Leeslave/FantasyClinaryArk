using System.Collections.Generic;
using System.Text;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.Events;
using UnityEngine.InputSystem.UI;
using UnityEngine.UI;

namespace FantasyClinaryArk
{
    /// <summary>
    /// 레시피 연구소: a development-only scene (Assets/Scenes/RecipeLab.unity, not in the build list) that lists every
    /// recipe from HartsRecipes.txt. Recipes start locked; the developer opens them one by one (or all at once) and reads
    /// each as the game's 재료 소개 → 조리 → 플레이팅 → 완성 flow. Dishes that already have a kitchen course
    /// (감자전, 우동, 소고기 우동, 계란볶음밥) can be played from here.
    /// Open state is kept under its own "RecipeLab." keys, so the main game's progress is never touched.
    /// </summary>
    public sealed class RecipeLab : MonoBehaviour
    {
        private const string UnlockPrefix = "RecipeLab.Unlocked.";
        private const string SelectedKey = "RecipeLab.Selected";
        private const string TabKey = "RecipeLab.Tab";
        private const float W = 1280, H = 720;

        private static readonly string[] Tabs = { "1 재료 소개", "2 조리", "3 플레이팅", "4 완성", "원문" };
        private static readonly string[] Filters = { "전체", "개방", "잠김" };
        private static readonly string[] Results = { "최고", "좋음", "아쉬움", "실패" };

        // Recipes the kitchen can already cook, with the course to start.
        private static readonly Dictionary<string, (string Label, KitchenCourse Course)[]> Playable =
            new Dictionary<string, (string, KitchenCourse)[]>
            {
                { "A02", new[] { ("스토리 감자전", KitchenCourse.Potato) } },
                { "A04", new[] { ("스토리 우동", KitchenCourse.Udon), ("스토리 니꾸우동", KitchenCourse.BeefUdon) } },
                { "A05", new[] { ("스토리 볶음밥", KitchenCourse.FriedRice) } }
            };

        // Same palette as the story and kitchen screens.
        private static readonly Color Background = new Color32(30, 20, 22, 255);
        private static readonly Color Panel = new Color32(37, 25, 26, 249);
        private static readonly Color Border = new Color32(140, 96, 66, 255);
        private static readonly Color Choice = new Color32(82, 52, 44, 255);
        private static readonly Color ChoiceHot = new Color32(133, 83, 55, 255);
        private static readonly Color ChoiceDown = new Color32(58, 34, 29, 255);
        private static readonly Color LockedRow = new Color32(44, 31, 31, 255);
        private static readonly Color OpenRow = new Color32(64, 42, 37, 255);
        private static readonly Color Gold = new Color32(237, 181, 111, 255);
        private static readonly Color Cream = new Color32(255, 235, 199, 255);
        private static readonly Color Muted = new Color32(217, 188, 159, 255);
        private static readonly Color Dim = new Color32(150, 126, 112, 255);
        private const string GoldHex = "#EDB56F", MutedHex = "#B79C86", WaitHex = "#8FC3D9", SupplementHex = "#E59A7A";

        [SerializeField] private TextAsset recipeDocument;
        [SerializeField] private Font headingFont;
        [SerializeField] private Font bodyFont;
        [SerializeField] private Texture2D restaurant;
        [SerializeField] private Texture2D hartzPortrait;

        private List<Recipe> recipes = new List<Recipe>();
        private readonly List<(Recipe Recipe, Button Button, Image Surface, Text Label, Text State)> rows =
            new List<(Recipe, Button, Image, Text, Text)>();
        private readonly List<Button> categoryButtons = new List<Button>();
        private readonly List<Button> filterButtons = new List<Button>();
        private readonly List<Button> tabButtons = new List<Button>();

        private RectTransform frame;
        private RectTransform listContent;
        private ScrollRect listScroll;
        private Text counter, status, recipeId, recipeName, recipeMeta, content;
        private ScrollRect contentScroll;
        private RectTransform lockedCover, tabBar, contentArea, actionBar;
        private Button lockButton, sourceButton, previousButton, nextButton, unlockShownButton, lockAllButton;
        private readonly List<Button> playButtons = new List<Button>();
        private RectTransform previewBar;
        private Button successPreviewButton, failurePreviewButton;
        private RecipeLabPreview preview;
        private RectTransform kitchenRoot;
        private PotatoKitchen kitchen;

        private int category = -1; // -1 = every category
        private int filter;
        private int tab;
        private Recipe selected;
        private bool built;

        internal IReadOnlyList<Recipe> Recipes => recipes;
        internal PotatoKitchen Kitchen => kitchen;
        internal bool KitchenOpen => kitchenRoot != null && kitchenRoot.gameObject.activeSelf;

        private void Awake()
        {
            if (!built)
                Build();
            if (Application.isPlaying && RecipeLabAutoplay.Requested)
                gameObject.AddComponent<RecipeLabAutoplay>();
        }

        /// <summary>Scrolls the recipe list so the given recipe's row is in view.</summary>
        internal void ScrollTo(Recipe recipe)
        {
            int index = 0, count = 0;
            foreach (Recipe r in recipes)
                if (Visible(r))
                {
                    if (r == recipe)
                        index = count;
                    count++;
                }

            Canvas.ForceUpdateCanvases();
            listScroll.verticalNormalizedPosition = count > 1 ? 1 - (float)index / (count - 1) : 1;
        }

        /// <summary>Builds the whole screen. Called on Awake; the editor's capture tool calls it outside Play.</summary>
        internal void Build()
        {
            built = true;
            if (headingFont == null)
                headingFont = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
            if (bodyFont == null)
                bodyFont = headingFont;

            recipes = recipeDocument != null ? RecipeBook.Parse(recipeDocument.text) : new List<Recipe>();
            EnsureEventSystem();
            BuildCanvas();
            BuildTopBar();
            BuildList();
            BuildDetail();

            tab = Mathf.Clamp(PlayerPrefs.GetInt(TabKey, 0), 0, Tabs.Length - 1);
            RefreshList();
            string last = PlayerPrefs.GetString(SelectedKey, "");
            Select(recipes.Find(r => r.Id == last) ?? (recipes.Count > 0 ? recipes[0] : null));
            SetStatus(recipeDocument == null ? "레시피 문서(HartsRecipes.txt)가 연결되지 않았습니다." :
                $"레시피 {recipes.Count}개를 불러왔습니다. 개방 상태는 메인 게임 저장과 따로 기록됩니다.");
        }

        // ================================================================ state

        private static bool IsUnlocked(Recipe recipe) => PlayerPrefs.GetInt(UnlockPrefix + recipe.Id, 0) == 1;

        private void SetUnlocked(Recipe recipe, bool open, bool save = true)
        {
            if (open)
                PlayerPrefs.SetInt(UnlockPrefix + recipe.Id, 1);
            else
                PlayerPrefs.DeleteKey(UnlockPrefix + recipe.Id);
            if (save)
                PlayerPrefs.Save();
        }

        private bool Visible(Recipe recipe)
        {
            if (category >= 0 && recipe.Category != category)
                return false;
            bool open = IsUnlocked(recipe);
            return filter == 0 || (filter == 1 && open) || (filter == 2 && !open);
        }

        internal void Select(Recipe recipe)
        {
            selected = recipe;
            if (recipe != null)
            {
                PlayerPrefs.SetString(SelectedKey, recipe.Id);
                PlayerPrefs.Save();
            }
            RefreshRows();
            RefreshDetail();
        }

        internal void Unlock(Recipe recipe)
        {
            SetUnlocked(recipe, true);
            SetStatus($"{recipe.Id} {recipe.Name} 레시피를 개방했습니다.");
            RefreshList();
            RefreshDetail();
        }

        internal void ShowTab(int index)
        {
            tab = Mathf.Clamp(index, 0, Tabs.Length - 1);
            PlayerPrefs.SetInt(TabKey, tab);
            PlayerPrefs.Save();
            RefreshDetail();
        }

        private void SetStatus(string message) => status.text = message;

        // ================================================================ list

        private void RefreshList()
        {
            foreach (var row in rows)
            {
                row.Button.gameObject.SetActive(false);
                if (Application.isPlaying)
                    Destroy(row.Button.gameObject);
                else
                    DestroyImmediate(row.Button.gameObject);
            }
            rows.Clear();

            int open = 0;
            foreach (Recipe recipe in recipes)
            {
                if (IsUnlocked(recipe))
                    open++;
                if (Visible(recipe))
                    rows.Add(MakeRow(recipe));
            }

            counter.text = $"개방 {open} / {recipes.Count}";
            for (int i = 0; i < categoryButtons.Count; i++)
                Highlight(categoryButtons[i], i - 1 == category);
            for (int i = 0; i < filterButtons.Count; i++)
                Highlight(filterButtons[i], i == filter);
            RefreshRows();
        }

        private (Recipe, Button, Image, Text, Text) MakeRow(Recipe recipe)
        {
            var rect = (RectTransform)new GameObject(recipe.Id, typeof(RectTransform)).transform;
            rect.SetParent(listContent, false);
            rect.gameObject.AddComponent<LayoutElement>().preferredHeight = 40;
            Image surface = rect.gameObject.AddComponent<Image>();
            Button button = rect.gameObject.AddComponent<Button>();
            button.targetGraphic = surface;
            button.navigation = new Navigation { mode = Navigation.Mode.None };
            button.onClick.AddListener(() => Select(recipe));

            Text label = Label(Stretch(rect, 14, 0, -96, 0), "", bodyFont, 18, Cream, TextAnchor.MiddleLeft);
            Text state = Label(Stretch(rect, 0, 0, -12, 0, true), "", bodyFont, 15, Muted, TextAnchor.MiddleRight);
            state.rectTransform.anchorMin = new Vector2(1, 0);
            state.rectTransform.offsetMin = new Vector2(-86, 0);
            return (recipe, button, surface, label, state);
        }

        private void RefreshRows()
        {
            foreach (var (recipe, button, surface, label, state) in rows)
            {
                bool open = IsUnlocked(recipe);
                bool chosen = recipe == selected;
                Color baseColor = open ? OpenRow : LockedRow;
                ColorBlock colors = button.colors;
                colors.normalColor = chosen ? ChoiceHot : baseColor;
                colors.highlightedColor = chosen ? ChoiceHot : Color.Lerp(baseColor, ChoiceHot, .55f);
                colors.selectedColor = colors.normalColor;
                colors.pressedColor = ChoiceDown;
                button.colors = colors;
                surface.color = Color.white;

                // A locked row still names the dish, so the developer knows what is being opened.
                label.text = $"{recipe.Id}   {recipe.Name}";
                label.color = open ? Cream : Dim;
                string extra = Playable.ContainsKey(recipe.Id) ? "스토리 · " : "";
                state.text = extra + (open ? "개방" : "잠김");
                state.color = open ? Gold : Dim;
            }
        }

        // ================================================================ detail

        private void RefreshDetail()
        {
            for (int i = 0; i < tabButtons.Count; i++)
                Highlight(tabButtons[i], i == tab);

            if (selected == null)
            {
                recipeId.text = "";
                recipeName.text = "레시피가 없습니다";
                recipeMeta.text = "";
                lockedCover.gameObject.SetActive(false);
                content.text = "";
                return;
            }

            Recipe r = selected;
            bool open = IsUnlocked(r);
            recipeId.text = $"{r.Id} · {RecipeBook.Categories[r.Category]}" + (r.HasSupplement ? " · 보완 포함" : "");
            recipeName.text = r.Name;
            // The header keeps the short facts (분량, 시간); 원작 and 분류 are on the 완성 page.
            var meta = r.Meta.FindAll(m => !m.StartsWith("원작") && !m.StartsWith("분류"));
            if (r.Usage.Count > 0)
                meta.Insert(0, "게임 사용 · " + string.Join(", ", r.Usage));
            recipeMeta.text = string.Join("   |   ", meta);

            lockedCover.gameObject.SetActive(!open);
            tabBar.gameObject.SetActive(open);
            contentArea.gameObject.SetActive(open);
            previousButton.gameObject.SetActive(open);
            nextButton.gameObject.SetActive(open);
            SetButton(lockButton, open ? "다시 잠그기" : "레시피 개방", () =>
            {
                if (IsUnlocked(r))
                {
                    SetUnlocked(r, false);
                    SetStatus($"{r.Id} {r.Name} 레시피를 다시 잠갔습니다.");
                    RefreshList();
                    RefreshDetail();
                }
                else
                {
                    Unlock(r);
                }
            });

            SetButton(sourceButton, "노션 원문", () => Application.OpenURL(r.SourceUrl));
            sourceButton.gameObject.SetActive(open && !string.IsNullOrEmpty(r.SourceUrl));

            for (int i = 0; i < playButtons.Count; i++)
                playButtons[i].gameObject.SetActive(false);
            previewBar.gameObject.SetActive(open);
            if (open)
            {
                SetButton(successPreviewButton, "성공 자동 재생", () => PreviewRecipe(r, false));
                SetButton(failurePreviewButton, "실패 자동 재생", () => PreviewRecipe(r, true));
                // Every recipe plays as its shared-minigame course; the story dishes also keep their own kitchen.
                SetButton(playButtons[0], "미니게임 플레이", () => CookRecipe(r));
                if (Playable.TryGetValue(r.Id, out var courses))
                    for (int i = 0; i < courses.Length && i + 1 < playButtons.Count; i++)
                    {
                        var (label, course) = courses[i];
                        SetButton(playButtons[i + 1], label, () => Cook(r, label, course));
                    }
            }

            if (!open)
                return;

            SetButton(previousButton, "◀", () => ShowTab((tab + Tabs.Length - 1) % Tabs.Length));
            SetButton(nextButton, "▶", () => ShowTab((tab + 1) % Tabs.Length));
            content.text = tab switch
            {
                0 => IngredientsPage(r),
                1 => StepsPage(r, r.Flow.Cooking, false),
                2 => StepsPage(r, r.Flow.Plating, true),
                3 => FinishPage(r),
                _ => SourcePage(r)
            };
            contentScroll.verticalNormalizedPosition = 1;
        }

        private static string IngredientsPage(Recipe r)
        {
            var text = new StringBuilder();
            Title(text, "재료 소개");
            if (r.Flow.Ingredients.Count == 0)
                Note(text, "원문에 재료 목록이 따로 없습니다. 재료는 조리 단계 안에 적혀 있습니다.");
            foreach (RecipeLine line in r.Flow.Ingredients)
                AppendLine(text, line, false);

            if (r.Notes.Count > 0)
            {
                text.Append('\n');
                Title(text, "기록 메모");
                foreach (string note in r.Notes)
                    Note(text, note);
            }
            return text.ToString();
        }

        private static string StepsPage(Recipe r, List<FlowStep> steps, bool plating)
        {
            var text = new StringBuilder();
            int waits = 0;
            foreach (FlowStep step in steps)
                if (step.Wait.Kind != WaitKind.None)
                    waits++;
            Title(text, plating ? $"플레이팅 {steps.Count}단계" : $"조리 {steps.Count}단계" + (waits > 0 ? $" · 시간 넘김 연출 {waits}회" : ""));

            if (plating && steps.Count == 0)
                Note(text, "원문에 별도의 플레이팅 단계가 없습니다. 조리를 마친 요리를 그릇에 담아 완성합니다.");
            else if (plating && r.Flow.PlatingGuessed)
                Note(text, "원문에 플레이팅 구분이 없어, 조리 마지막의 담기·올리기 단계를 여기로 옮겼습니다.");

            string group = null;
            int number = 0;
            foreach (FlowStep step in steps)
            {
                if (step.Group != group)
                {
                    group = step.Group;
                    if (group != null && group != "플레이팅")
                        text.Append($"\n<color={GoldHex}><b>【{group}】</b></color>\n");
                }

                number++;
                text.Append($"<b>{number}.</b> {Mark(step.Line.Text)}\n");
                foreach (RecipeLine detail in step.Details)
                    text.Append($"      – {Mark(detail.Text)}\n");
                if (step.Wait.Kind != WaitKind.None)
                    text.Append($"      <color={WaitHex}>▶ {step.Wait.Tag} · {step.Wait.RealLabel} —{step.Wait.Suggestion}</color>\n");
            }

            if (!plating && waits > 0)
            {
                text.Append('\n');
                Note(text, "▶ 표시는 게임 연출 제안입니다. 실제 조리 시간은 원래 레시피 그대로 두고, 화면에서는 연출로 압축합니다.");
            }
            return text.ToString();
        }

        private static string FinishPage(Recipe r)
        {
            var text = new StringBuilder();
            Title(text, "완성");
            text.Append($"<size=28><b>{r.Name}</b></size>\n");
            foreach (string meta in r.Meta)
                Note(text, meta);
            if (r.Usage.Count > 0)
                text.Append($"<color={GoldHex}>게임 사용</color> · {string.Join(", ", r.Usage)}\n");

            RecipeFlow f = r.Flow;
            text.Append($"\n<color={MutedHex}>흐름 · 재료 {CountItems(f.Ingredients)}종 → 조리 {f.Cooking.Count}단계 → 플레이팅 {f.Plating.Count}단계 → 완성" +
                (f.Waits > 0 ? $" (시간 넘김 {f.Waits}회)" : "") + "</color>\n");

            if (f.Tips.Count > 0)
            {
                text.Append('\n');
                Title(text, "맛 포인트");
                foreach (string tip in f.Tips)
                    text.Append($"• {Mark(tip)}\n");
            }

            if (f.Direction.Count > 0)
            {
                text.Append('\n');
                Title(text, "연출 포인트 (원문: 영상 촬영 포인트)");
                foreach (string shot in f.Direction)
                    text.Append($"• {shot}\n");
            }

            text.Append('\n');
            Title(text, "미니게임 구성 (주방에서 플레이)");
            KitchenCourse? story = RecipeCourse.StoryCourse(r);
            if (story != null)
            {
                PotatoKitchen.StepDef[] defs = PotatoKitchen.StorySteps(story.Value);
                for (int i = 0; i < defs.Length; i++)
                    text.Append($"<b>{i + 1}.</b> {defs[i].Name}  <color={MutedHex}>· 본편 주방 그대로</color>\n");
                return Links(text, r);
            }

            PotatoKitchen.StepDef[] crafted = RecipeDishes.Steps(r);
            if (crafted != null)
            {
                for (int i = 0; i < crafted.Length; i++)
                    text.Append($"<b>{i + 1}.</b> {crafted[i].Name}  <color={MutedHex}>· 전용 조리 · {crafted[i].Clue}</color>\n");
                return Links(text, r);
            }

            List<StepPlan> plans = RecipeCourse.Plans(r);
            for (int i = 0; i < plans.Count; i++)
                text.Append($"<b>{i + 1}.</b> {plans[i].Name}  <color={MutedHex}>· {KindLabel(plans[i].Kind)}" +
                            (plans[i].Wait.Kind != WaitKind.None ? $" · {plans[i].Wait.Tag} ({plans[i].Wait.RealLabel})" : "") +
                            (plans[i].Number > 0 ? $" · 원문 {plans[i].Number}번~" : "") + "</color>\n");
            return Links(text, r);
        }

        private static string Links(StringBuilder text, Recipe r)
        {
            if (r.Links.Count > 0)
            {
                text.Append('\n');
                Title(text, "참고 자료");
                foreach (var (label, _) in r.Links)
                    Note(text, label);
            }
            return text.ToString();
        }

        private static string KindLabel(StepKind kind) => kind switch
        {
            StepKind.Gather => "재료 준비 게임", StepKind.Chop => "썰기 게임", StepKind.Stir => "섞기 게임", StepKind.Pour => "붓기 게임",
            StepKind.Sear => "굽기·볶기 게임", StepKind.Fry => "튀기기 게임", StepKind.Simmer => "불 조절 게임", StepKind.Wait => "시간 넘김 게임",
            StepKind.Season => "간하기 게임", _ => "플레이팅 게임"
        };

        private static string SourcePage(Recipe r)
        {
            r = r.Original ?? r;
            var text = new StringBuilder();
            foreach (string meta in r.Meta)
                Note(text, meta);
            foreach (string note in r.Notes)
                Note(text, note);
            foreach (RecipeBlock block in r.Blocks)
            {
                text.Append('\n');
                Title(text, block.Title);
                foreach (RecipeLine line in block.Lines)
                    AppendLine(text, line, true);
            }
            if (!string.IsNullOrEmpty(r.SourceUrl))
            {
                text.Append('\n');
                Note(text, "노션 원문 · " + r.SourceUrl);
            }
            return text.ToString();
        }

        private static void AppendLine(StringBuilder text, RecipeLine line, bool numbers)
        {
            string pad = line.Indent > 0 ? "      " : "";
            switch (line.Kind)
            {
                case LineKind.Heading:
                    text.Append($"\n<color={GoldHex}><b>【{line.Text}】</b></color>\n");
                    break;
                case LineKind.Step:
                    text.Append(numbers ? $"{pad}<b>{line.Number}.</b> {Mark(line.Text)}\n" : $"{pad}• {Mark(line.Text)}\n");
                    break;
                case LineKind.Bullet:
                    text.Append(line.Indent > 0 ? $"{pad}– {Mark(line.Text)}\n" : $"• {Mark(line.Text)}\n");
                    break;
                default:
                    text.Append($"{pad}<color={MutedHex}>{Mark(line.Text)}</color>\n");
                    break;
            }
        }

        private static int CountItems(List<RecipeLine> lines)
        {
            int count = 0;
            foreach (RecipeLine line in lines)
                if (line.Indent == 0 && (line.Kind == LineKind.Bullet || line.Kind == LineKind.Step))
                    count++;
            return count;
        }

        private static void Title(StringBuilder text, string title) =>
            text.Append($"<color={GoldHex}><size=22><b>{title}</b></size></color>\n");

        private static void Note(StringBuilder text, string line) =>
            text.Append($"<color={MutedHex}>{line}</color>\n");

        // 보완 marks steps the document added where the Notion page was empty.
        private static string Mark(string line) => line.Replace("(보완)", $"<color={SupplementHex}><b>(보완)</b></color>");

        // ================================================================ kitchen

        private void Cook(Recipe recipe, string label, KitchenCourse course)
        {
            OpenKitchen();
            kitchen.Begin(tier =>
            {
                CloseKitchen();
                SetStatus($"{recipe.Id} {label} 주방 결과: {Results[Mathf.Clamp(tier, 0, Results.Length - 1)]}");
            }, () =>
            {
                CloseKitchen();
                SetStatus($"{recipe.Id} 주방에서 나왔습니다.");
            }, course);
            ScenarioStageSkin.Bind(kitchen, recipe.Id);
        }

        internal void CookRecipe(Recipe recipe)
        {
            OpenKitchen();
            KitchenCourse? story = RecipeCourse.StoryCourse(recipe);
            if (story != null)
            {
                // 감자전 and 우동 play the main game's own kitchen course.
                kitchen.Begin(tier =>
                {
                    CloseKitchen();
                    SetStatus($"{recipe.Id} {recipe.Name} (본편 주방) 결과: {Results[Mathf.Clamp(tier, 0, Results.Length - 1)]}");
                }, () =>
                {
                    CloseKitchen();
                    SetStatus($"{recipe.Id} 주방에서 나왔습니다.");
                }, story.Value);
                ScenarioStageSkin.Bind(kitchen, recipe.Id);
                return;
            }

            // Recipes with a hand-made course (A05 계란볶음밥 …) play it; the rest are built from the text.
            PotatoKitchen.CustomCourse course = RecipeDishes.Course(recipe) ?? RecipeCourse.Build(recipe);
            kitchen.Begin(tier =>
            {
                CloseKitchen();
                SetStatus($"{recipe.Id} {course.Dish} 미니게임 결과: {Results[Mathf.Clamp(tier, 0, Results.Length - 1)]}");
            }, () =>
            {
                CloseKitchen();
                SetStatus($"{recipe.Id} 주방에서 나왔습니다.");
            }, course);
            ScenarioStageSkin.Bind(kitchen, recipe.Id);
        }

        internal void PreviewRecipe(Recipe recipe, bool fail)
        {
            if (preview == null) preview = gameObject.AddComponent<RecipeLabPreview>();
            preview.Stop();
            CookRecipe(recipe);
            preview.Begin(this, recipe, fail, bodyFont);
        }

        internal void ExitPreview()
        {
            preview?.Stop();
            CloseKitchen();
            SetStatus("자동 재생을 마치고 레시피 랩으로 돌아왔습니다.");
        }

        private void OpenKitchen()
        {
            if (kitchen == null)
            {
                kitchen = kitchenRoot.gameObject.AddComponent<PotatoKitchen>();
                kitchen.Setup(headingFont, bodyFont, restaurant, hartzPortrait);
                kitchenRoot.gameObject.AddComponent<RecipeLabTextLayout>();
            }

            kitchenRoot.gameObject.SetActive(true);
            kitchenRoot.SetAsLastSibling();
        }

        private void CloseKitchen()
        {
            preview?.Stop();
            kitchenRoot.gameObject.SetActive(false);
            EventSystem.current?.SetSelectedGameObject(null);
        }

        // ================================================================ building

        private static void EnsureEventSystem()
        {
            if (EventSystem.current != null || FindAnyObjectByType<EventSystem>() != null)
                return;
            var system = new GameObject("EventSystem", typeof(EventSystem), typeof(InputSystemUIInputModule));
            system.transform.SetParent(null, false);
        }

        private void BuildCanvas()
        {
            var canvasObject = new GameObject("Recipe Lab Canvas", typeof(RectTransform));
            canvasObject.transform.SetParent(transform, false);
            Canvas canvas = canvasObject.AddComponent<Canvas>();
            canvas.renderMode = RenderMode.ScreenSpaceOverlay;
            CanvasScaler scaler = canvasObject.AddComponent<CanvasScaler>();
            scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
            scaler.referenceResolution = new Vector2(W, H);
            scaler.screenMatchMode = CanvasScaler.ScreenMatchMode.Expand;
            canvasObject.AddComponent<GraphicRaycaster>();

            var root = (RectTransform)canvasObject.transform;
            Image backdrop = Stretch(root, 0, 0, 0, 0).gameObject.AddComponent<Image>();
            backdrop.color = Background;
            backdrop.raycastTarget = false;

            frame = (RectTransform)new GameObject("Frame", typeof(RectTransform)).transform;
            frame.SetParent(root, false);
            frame.anchorMin = frame.anchorMax = frame.pivot = new Vector2(.5f, .5f);
            frame.sizeDelta = new Vector2(W, H);

            kitchenRoot = Stretch(root, 0, 0, 0, 0);
            kitchenRoot.name = "Kitchen";
            kitchenRoot.gameObject.SetActive(false);
        }

        private void BuildTopBar()
        {
            Surface(frame, 0, 0, W, 64, Panel);
            Surface(frame, 0, 64, W, 2, Border);
            Label(Box(frame, 28, 8, 228, 48), "레시피 연구소", headingFont, 32, Cream, TextAnchor.MiddleLeft);
            Label(Box(frame, 268, 10, 460, 24), "개발용 씬 · 하츠의 식당 레시피 64종", bodyFont, 16, Gold, TextAnchor.MiddleLeft);
            status = Label(Box(frame, 268, 34, 760, 24), "", bodyFont, 15, Muted, TextAnchor.MiddleLeft);
            counter = Label(Box(frame, 1040, 12, 212, 40), "", headingFont, 24, Gold, TextAnchor.MiddleRight);
        }

        private void BuildList()
        {
            Surface(frame, 18, 78, 404, 626, Border);
            Surface(frame, 20, 80, 400, 622, Panel);

            string[] names = { "전체", RecipeBook.ShortCategories[0], RecipeBook.ShortCategories[1], RecipeBook.ShortCategories[2] };
            for (int i = 0; i < names.Length; i++)
            {
                int index = i - 1;
                Button button = MakeButton(frame, 30 + i * 96, 90, 92, 38, 17);
                SetButton(button, names[i], () =>
                {
                    category = index;
                    RefreshList();
                });
                categoryButtons.Add(button);
            }

            for (int i = 0; i < Filters.Length; i++)
            {
                int index = i;
                Button button = MakeButton(frame, 30 + i * 80, 134, 76, 32, 15);
                SetButton(button, Filters[i], () =>
                {
                    filter = index;
                    RefreshList();
                });
                filterButtons.Add(button);
            }

            RectTransform viewport = Box(frame, 30, 176, 372, 466);
            listScroll = MakeScroll(viewport, out listContent, 382);
            var layout = listContent.gameObject.AddComponent<VerticalLayoutGroup>();
            layout.spacing = 4;
            layout.childControlHeight = true;
            layout.childControlWidth = true;
            layout.childForceExpandHeight = false;
            layout.childForceExpandWidth = true;
            listContent.gameObject.AddComponent<ContentSizeFitter>().verticalFit = ContentSizeFitter.FitMode.PreferredSize;

            unlockShownButton = MakeButton(frame, 30, 650, 186, 42, 16);
            SetButton(unlockShownButton, "보이는 목록 모두 개방", () =>
            {
                int count = 0;
                foreach (Recipe recipe in recipes)
                    if (Visible(recipe) && !IsUnlocked(recipe))
                    {
                        SetUnlocked(recipe, true, false);
                        count++;
                    }
                PlayerPrefs.Save();
                SetStatus($"레시피 {count}개를 개방했습니다.");
                RefreshList();
                RefreshDetail();
            });

            lockAllButton = MakeButton(frame, 224, 650, 186, 42, 16);
            SetButton(lockAllButton, "전부 잠금(초기화)", () =>
            {
                foreach (Recipe recipe in recipes)
                    SetUnlocked(recipe, false, false);
                PlayerPrefs.Save();
                SetStatus("모든 레시피를 다시 잠갔습니다.");
                RefreshList();
                RefreshDetail();
            });
        }

        private void BuildDetail()
        {
            Surface(frame, 438, 78, 824, 626, Border);
            Surface(frame, 440, 80, 820, 622, Panel);

            recipeId = Label(Box(frame, 464, 90, 772, 26), "", bodyFont, 17, Gold, TextAnchor.MiddleLeft);
            recipeName = Label(Box(frame, 464, 116, 772, 48), "", headingFont, 36, Cream, TextAnchor.MiddleLeft);
            recipeMeta = Label(Box(frame, 464, 166, 772, 26), "", bodyFont, 15, Muted, TextAnchor.MiddleLeft);
            Surface(frame, 464, 198, 772, 2, Border);

            tabBar = Box(frame, 464, 208, 772, 40);
            for (int i = 0; i < Tabs.Length; i++)
            {
                int index = i;
                Button button = MakeButton(tabBar, i * 155, 0, 150, 40, 17);
                SetButton(button, Tabs[i], () => ShowTab(index));
                tabButtons.Add(button);
            }

            contentArea = Box(frame, 464, 256, 784, 334);
            contentScroll = MakeScroll(contentArea, out RectTransform textRect, 760);
            content = Label(textRect, "", bodyFont, 19, Cream, TextAnchor.UpperLeft);
            content.supportRichText = true;
            content.resizeTextForBestFit = false;
            content.lineSpacing = 1.12f;
            content.horizontalOverflow = HorizontalWrapMode.Wrap;
            content.verticalOverflow = VerticalWrapMode.Overflow;
            textRect.gameObject.AddComponent<ContentSizeFitter>().verticalFit = ContentSizeFitter.FitMode.PreferredSize;

            lockedCover = Box(frame, 464, 208, 772, 430);
            Surface(lockedCover, 0, 0, 772, 430, new Color32(26, 17, 18, 255));
            Label(Box(lockedCover, 0, 120, 772, 60), "잠긴 레시피", headingFont, 40, Gold, TextAnchor.MiddleCenter);
            Label(Box(lockedCover, 60, 190, 652, 64),
                "개방하면 재료 소개 → 조리 → 플레이팅 → 완성 순서로 볼 수 있습니다.\n아래의 ‘레시피 개방’을 누르세요.",
                bodyFont, 19, Muted, TextAnchor.MiddleCenter);

            actionBar = Box(frame, 464, 648, 772, 46);
            previousButton = MakeButton(actionBar, 0, 0, 52, 46, 17);
            nextButton = MakeButton(actionBar, 58, 0, 52, 46, 17);
            for (int i = 0; i < 3; i++)
                playButtons.Add(MakeButton(actionBar, 118 + i * 136, 0, 130, 46, 16));
            sourceButton = MakeButton(actionBar, 528, 0, 110, 46, 16);
            lockButton = MakeButton(actionBar, 644, 0, 128, 46, 17);

            previewBar = Box(frame, 464, 600, 772, 38);
            Label(Box(previewBar, 0, 0, 148, 38), "조작 없이 보기", bodyFont, 17, Gold, TextAnchor.MiddleLeft);
            successPreviewButton = MakeButton(previewBar, 156, 0, 208, 38, 17);
            failurePreviewButton = MakeButton(previewBar, 374, 0, 208, 38, 17);
            Label(Box(previewBar, 594, 0, 178, 38), "결과까지 자동 진행", bodyFont, 15, Muted, TextAnchor.MiddleRight);
        }

        private ScrollRect MakeScroll(RectTransform viewport, out RectTransform scrolled, float width)
        {
            viewport.gameObject.AddComponent<RectMask2D>();
            Image hit = viewport.gameObject.AddComponent<Image>();
            hit.color = new Color(0, 0, 0, 0);

            scrolled = (RectTransform)new GameObject("Content", typeof(RectTransform)).transform;
            scrolled.SetParent(viewport, false);
            scrolled.anchorMin = new Vector2(0, 1);
            scrolled.anchorMax = new Vector2(0, 1);
            scrolled.pivot = new Vector2(0, 1);
            scrolled.anchoredPosition = Vector2.zero;
            scrolled.sizeDelta = new Vector2(width - 14, 0);

            ScrollRect scroll = viewport.gameObject.AddComponent<ScrollRect>();
            scroll.content = scrolled;
            scroll.viewport = viewport;
            scroll.horizontal = false;
            scroll.movementType = ScrollRect.MovementType.Clamped;
            scroll.scrollSensitivity = 32;

            // A thin bar on the right edge.
            RectTransform track = Stretch(viewport, 0, 0, 0, 0, true);
            track.anchorMin = new Vector2(1, 0);
            track.offsetMin = new Vector2(-8, 0);
            Image trackImage = track.gameObject.AddComponent<Image>();
            trackImage.color = new Color32(58, 40, 38, 255);
            RectTransform handle = Stretch(track, 0, 0, 0, 0);
            Image handleImage = handle.gameObject.AddComponent<Image>();
            handleImage.color = Border;
            Scrollbar bar = track.gameObject.AddComponent<Scrollbar>();
            bar.handleRect = handle;
            bar.targetGraphic = handleImage;
            bar.direction = Scrollbar.Direction.BottomToTop;
            bar.navigation = new Navigation { mode = Navigation.Mode.None };
            scroll.verticalScrollbar = bar;
            scroll.verticalScrollbarVisibility = ScrollRect.ScrollbarVisibility.AutoHide;
            return scroll;
        }

        // ================================================================ UI helpers (top-left frame coordinates)

        private static RectTransform Box(RectTransform parent, float x, float y, float w, float h)
        {
            var rect = (RectTransform)new GameObject("Box", typeof(RectTransform)).transform;
            rect.SetParent(parent, false);
            rect.anchorMin = rect.anchorMax = rect.pivot = new Vector2(0, 1);
            rect.anchoredPosition = new Vector2(x, -y);
            rect.sizeDelta = new Vector2(w, h);
            return rect;
        }

        /// <summary>Fills the parent, inset by the given margins (right and bottom are negative or zero).</summary>
        private static RectTransform Stretch(RectTransform parent, float left, float bottom, float right, float top,
            bool rightPart = false)
        {
            var rect = (RectTransform)new GameObject("Stretch", typeof(RectTransform)).transform;
            rect.SetParent(parent, false);
            rect.anchorMin = rightPart ? new Vector2(.6f, 0) : Vector2.zero;
            rect.anchorMax = Vector2.one;
            rect.offsetMin = new Vector2(left, bottom);
            rect.offsetMax = new Vector2(right, -top);
            return rect;
        }

        private static Image Surface(RectTransform parent, float x, float y, float w, float h, Color color)
        {
            Image image = Box(parent, x, y, w, h).gameObject.AddComponent<Image>();
            image.color = color;
            image.raycastTarget = false;
            return image;
        }

        private static Text Label(RectTransform rect, string value, Font font, int size, Color color, TextAnchor alignment)
        {
            Text label = rect.gameObject.AddComponent<Text>();
            label.font = font;
            label.fontSize = size;
            label.resizeTextForBestFit = true;
            label.resizeTextMinSize = Mathf.Max(8, size / 2);
            label.resizeTextMaxSize = size;
            label.color = color;
            label.alignment = alignment;
            label.supportRichText = false;
            label.raycastTarget = false;
            label.text = value;
            return label;
        }

        private Button MakeButton(RectTransform parent, float x, float y, float w, float h, int size)
        {
            RectTransform rect = Box(parent, x, y, w, h);
            Image surface = rect.gameObject.AddComponent<Image>();
            Button button = rect.gameObject.AddComponent<Button>();
            button.targetGraphic = surface;
            button.navigation = new Navigation { mode = Navigation.Mode.None };
            Highlight(button, false);
            Label(Stretch(rect, 6, 2, -6, 2), "", bodyFont, size, Cream, TextAnchor.MiddleCenter);
            return button;
        }

        private static void Highlight(Button button, bool on)
        {
            ColorBlock colors = button.colors;
            colors.normalColor = on ? ChoiceHot : Choice;
            colors.highlightedColor = ChoiceHot;
            colors.selectedColor = on ? ChoiceHot : Choice;
            colors.pressedColor = ChoiceDown;
            button.colors = colors;
        }

        private static void SetButton(Button button, string label, UnityAction action)
        {
            button.GetComponentInChildren<Text>(true).text = label;
            button.onClick.RemoveAllListeners();
            button.onClick.AddListener(action);
            button.gameObject.SetActive(true);
        }
    }
}
