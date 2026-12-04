using System.IO;
using System.Text;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

namespace FantasyClinaryArk.EditorTools
{
    /// <summary>
    /// Makes and opens the development-only 레시피 연구소 scene. The scene is never added to the build list,
    /// so the main game (Title.unity) is unchanged.
    /// </summary>
    internal static class RecipeLabSceneBuilder
    {
        private const string ScenePath = "Assets/Scenes/RecipeLab.unity";
        private const string DocumentPath = "Assets/RecipeLab/HartsRecipes.txt";
        private const string HeadingFontPath = "Assets/TitleScreen/Fonts/NanumMyeongjo-ExtraBold.ttf";
        private const string BodyFontPath = "Assets/TitleScreen/Fonts/NotoSansKR.ttf";
        // Same kitchen backdrop and portrait the Title scene gives the story kitchen.
        private const string RestaurantGuid = "8857b0fd095528c409c2bf027698dae0";
        private const string PortraitGuid = "e3b03407f8bf0e84fb8d7bb31dbb7e2c";

        [MenuItem("하츠의 식당/레시피 연구소 열기 (개발용)", priority = 1)]
        private static void Open()
        {
            if (!File.Exists(ScenePath))
                Create();
            if (EditorSceneManager.SaveCurrentModifiedScenesIfUserWantsTo())
                EditorSceneManager.OpenScene(ScenePath);
        }

        [MenuItem("하츠의 식당/레시피 연구소 씬 다시 만들기", priority = 2)]
        private static void Recreate()
        {
            if (EditorSceneManager.SaveCurrentModifiedScenesIfUserWantsTo())
                Create();
        }

        private static void Create()
        {
            Scene scene = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);

            var cameraObject = new GameObject("Main Camera", typeof(Camera), typeof(AudioListener));
            cameraObject.tag = "MainCamera";
            Camera camera = cameraObject.GetComponent<Camera>();
            camera.orthographic = true;
            camera.clearFlags = CameraClearFlags.SolidColor;
            camera.backgroundColor = new Color32(30, 20, 22, 255);
            cameraObject.transform.position = new Vector3(0, 0, -10);

            var lab = new GameObject("Recipe Lab").AddComponent<RecipeLab>();
            var serialized = new SerializedObject(lab);
            serialized.FindProperty("recipeDocument").objectReferenceValue = AssetDatabase.LoadAssetAtPath<TextAsset>(DocumentPath);
            serialized.FindProperty("headingFont").objectReferenceValue = AssetDatabase.LoadAssetAtPath<Font>(HeadingFontPath);
            serialized.FindProperty("bodyFont").objectReferenceValue = AssetDatabase.LoadAssetAtPath<Font>(BodyFontPath);
            serialized.FindProperty("restaurant").objectReferenceValue = Load<Texture2D>(RestaurantGuid);
            serialized.FindProperty("hartzPortrait").objectReferenceValue = Load<Texture2D>(PortraitGuid);
            serialized.ApplyModifiedPropertiesWithoutUndo();

            EditorSceneManager.SaveScene(scene, ScenePath);
            Debug.Log($"[RecipeLab] {ScenePath} 생성 (빌드 목록에는 넣지 않음)");
        }

        /// <summary>Check output folder (git-ignored; Unity empties Temp/ when batch mode quits).</summary>
        private static string Output
        {
            get
            {
                string folder = Path.GetFullPath(Path.Combine(Application.dataPath, "../Logs/RecipeLab"));
                Directory.CreateDirectory(folder);
                return folder;
            }
        }

        private static T Load<T>(string guid) where T : Object =>
            AssetDatabase.LoadAssetAtPath<T>(AssetDatabase.GUIDToAssetPath(guid));

        // ------------------------------------------------------------ command line (batch mode) checks

        /// <summary>-executeMethod: makes the scene and writes a parse report of every recipe next to the project.</summary>
        internal static void BuildFromCommandLine()
        {
            Create();
            var document = AssetDatabase.LoadAssetAtPath<TextAsset>(DocumentPath);
            var report = new StringBuilder();
            var recipes = RecipeBook.Parse(document.text);
            report.AppendLine($"recipes {recipes.Count}");
            foreach (Recipe r in recipes)
            {
                RecipeFlow f = r.Flow;
                report.AppendLine($"{r.Id} {r.Name} | cat {r.Category} | ingredients {f.Ingredients.Count} | cook {f.Cooking.Count} | " +
                    $"plate {f.Plating.Count}{(f.PlatingGuessed ? "*" : "")} | waits {f.Waits} | tips {f.Tips.Count} | shots {f.Direction.Count} | " +
                    $"meta {r.Meta.Count} | notes {r.Notes.Count} | usage {string.Join("/", r.Usage)} | src {(r.SourceUrl != null ? "y" : "n")}");
                foreach (FlowStep step in f.Cooking)
                    if (step.Wait.Kind != WaitKind.None)
                        report.AppendLine($"    wait {step.Wait.Tag} [{step.Wait.Real}] {step.Line.Text}");
                foreach (FlowStep step in f.Plating)
                    report.AppendLine($"    plate {step.Line.Text}");
            }
            File.WriteAllText(Path.Combine(Output, "RecipeLabReport.txt"), report.ToString(), Encoding.UTF8);
        }

        /// <summary>
        /// -executeMethod: builds every recipe's minigame course and plays each step to the end headlessly
        /// (reading the gauges the way a player would), writing Logs/RecipeLab/RecipeLabPlaytest.txt and a few step pictures.
        /// </summary>
        // Text room on the kitchen's screens (PotatoKitchen.BuildResult / BuildGraded, 1280 × 720 units): the result card's
        // amounts line ends at its dashed divider, a step name stops 24 units short of its grade chip (the gap between chip and score), rows
        // close up past the seventh, and the graded note ends at the right edge of 하츠's parchment.
        private const float AmountsWidth = 342, StepNameWidth = 264, GradedNoteWidth = 592;
        private const int ResultRows = 7;
        private static Font measureFont;

        private static int ResultCard(StringBuilder report, PotatoKitchen.CustomCourse course)
        {
            int issues = Fits(report, "amounts", course.Measure ?? "", 15, AmountsWidth);
            for (int i = 0; i < course.Steps.Length; i++)
                issues += Fits(report, "step name", $"{i + 1}. {course.Steps[i].Name}", 18, StepNameWidth);
            // Past seven rows the card closes the rows up (44 × 6 units shared out); below 30 units the grade chips crowd.
            float gap = course.Steps.Length > ResultRows ? 44f * (ResultRows - 1) / (course.Steps.Length - 1) : 44;
            // RecipeLabTextLayout bounds the text inside each row; 28 leaves room for a 17-point score and margins.
            if (gap >= 28)
                return issues;
            report.AppendLine($"    RESULT CARD {course.Steps.Length} rows, {gap:0} apart: the grade chips crowd");
            return issues + 1;
        }

        private static int Fits(StringBuilder report, string what, string text, int size, float room)
        {
            float width = TextWidth(text ?? "", size);
            if (width <= room)
                return 0;
            report.AppendLine($"    RESULT CARD {what} {width:0} > {room:0}: {text}");
            return 1;
        }

        /// <summary>Width of one bold body-font line, the way the kitchen's UI Text lays it out.</summary>
        private static float TextWidth(string text, int size)
        {
            measureFont ??= AssetDatabase.LoadAssetAtPath<Font>(BodyFontPath);
            var settings = new TextGenerationSettings
            {
                font = measureFont, fontSize = size, fontStyle = FontStyle.Bold, scaleFactor = 1, color = Color.white,
                lineSpacing = 1, richText = false, textAnchor = TextAnchor.MiddleLeft, pivot = Vector2.zero,
                horizontalOverflow = HorizontalWrapMode.Overflow, verticalOverflow = VerticalWrapMode.Overflow,
                generationExtents = new Vector2(2000, 100), updateBounds = true
            };
            return new TextGenerator().GetPreferredWidth(text, settings);
        }

        internal static void SimulateFromCommandLine()
        {
            KitchenArt.Build();
            var document = AssetDatabase.LoadAssetAtPath<TextAsset>(DocumentPath);
            var report = new StringBuilder();
            int failures = 0, steps = 0, cardIssues = 0;
            string[] pictures = { "A01", "A07", "A12", "A27", "B06", "C05", "C26" };
            // Every finished dish also goes on one 8 × 8 contact sheet for a quick look over all of them.
            var sheet = new Texture2D(PotatoKitchen.ArtW * 8, PotatoKitchen.ArtH * 8, TextureFormat.RGBA32, false);
            sheet.SetPixels32(new Color32[sheet.width * sheet.height]);
            int dishes = 0;
            foreach (Recipe recipe in RecipeBook.Parse(document.text))
            {
                // 감자전 and 우동 play the main game's hand-made course; it is played here with the confirm key too.
                KitchenCourse? story = RecipeCourse.StoryCourse(recipe);
                PotatoKitchen.CustomCourse course;
                try
                {
                    course = story != null
                        ? new PotatoKitchen.CustomCourse
                        {
                            Dish = recipe.Name, Steps = PotatoKitchen.StorySteps(story.Value), Measure = $"본편 {story.Value} 코스"
                        }
                        : RecipeDishes.Course(recipe) ?? RecipeCourse.Build(recipe);
                }
                catch (System.Exception e)
                {
                    failures++;
                    report.AppendLine($"{recipe.Id} BUILD FAILED {e}");
                    continue;
                }

                report.AppendLine($"{recipe.Id} {course.Dish} · {course.Steps.Length} steps · {course.Measure}");
                var k = new KitchenContext { Amounts = new Batch(), Udon = new UdonBatch(), Rice = new RiceBatch() };
                course.Reset?.Invoke();
                for (int s = 0; s < course.Steps.Length; s++)
                {
                    PotatoKitchen.StepDef def = course.Steps[s];
                    steps++;
                    try
                    {
                        CookingGame game = def.Make(k);
                        var art = new PixelCanvas(PotatoKitchen.ArtW, PotatoKitchen.ArtH);
                        float t = 0;
                        var pilot = new RecipePilot(game.Down, game.Up, game.Submit);
                        bool picture = System.Array.IndexOf(pictures, recipe.Id) >= 0;
                        // Hand-made courses get a filmstrip: one frame a second and the last frame of every step.
                        bool film = RecipeDishes.Steps(recipe) != null;
                        int frame = 0;
                        while (!game.Done && t < def.Time)
                        {
                            if (film && frame++ % 20 == 10)
                                Draw(game, def, k, art, $"RecipeLab_film_{recipe.Id}_{s + 1}_{frame / 20:00}.png");
                            const float dt = .05f;
                            k.Time += dt;
                            t += dt;
                            game.Update(dt, true);
                            k.Parts.Update(dt);
                            pilot.Step(game, def, t);

                            _ = game.Shout;
                            if (picture && Mathf.Abs(t - 1.5f) < .025f)
                                Draw(game, def, k, art, $"RecipeLab_play_{recipe.Id}_{s + 1}.png");
                        }

                        if (film)
                            Draw(game, def, k, art, $"RecipeLab_film_{recipe.Id}_{s + 1}_end.png");
                        (int score, string note) = game.Done ? (game.Score, game.Note) : game.Timeout();
                        if (story == null && RecipeDishes.Steps(recipe) != null)
                            cardIssues += Fits(report, "graded note", note, 19, GradedNoteWidth);
                        report.AppendLine($"    {s + 1}. {def.Name} [{def.Demo}{(def.Stove ? ", stove" : "")}] {(game.Done ? "done" : "TIMEOUT")} " +
                                          $"{t:0.0}s score {score} · {note} · {game.Measure()}");
                        if (!game.Done)
                            failures++;
                    }
                    catch (System.Exception e)
                    {
                        failures++;
                        report.AppendLine($"    {s + 1}. {def.Name} EXCEPTION {e}");
                    }
                }

                if (story == null && RecipeDishes.Steps(recipe) != null)
                    cardIssues += ResultCard(report, course);

                if (RecipeDishes.Steps(recipe) != null)
                {
                    Blind(recipe, report, "no input", 0);
                    Blind(recipe, report, "mashing (every 0.15s)", .15f);
                    Blind(recipe, report, "slow (every 1.6s)", 1.6f);
                }

                var result = new PixelCanvas(PotatoKitchen.ArtW, PotatoKitchen.ArtH);
                result.Clear(new Color32(40, 26, 26, 255));
                if (course.DrawResult == null)
                    continue;
                course.DrawResult(result, k);
                Save(result, $"RecipeLab_play_{recipe.Id}_result.png");
                if (dishes < 64)
                {
                    sheet.SetPixels32(dishes % 8 * PotatoKitchen.ArtW, (7 - dishes / 8) * PotatoKitchen.ArtH,
                        PotatoKitchen.ArtW, PotatoKitchen.ArtH, result.Texture.GetPixels32());
                    dishes++;
                }
            }

            sheet.Apply();
            File.WriteAllBytes(Path.Combine(Output, "RecipeLab_dishes.png"), sheet.EncodeToPNG());
            Object.DestroyImmediate(sheet);
            report.Insert(0, $"steps {steps} · failures {failures} · result card overflows {cardIssues}\n");
            File.WriteAllText(Path.Combine(Output, "RecipeLabPlaytest.txt"), report.ToString(), Encoding.UTF8);
        }

        /// <summary>
        /// Plays a hand-made course again without looking at the screen: nobody touching anything
        /// (<paramref name="every"/> 0), or pressing the confirm key at a fixed beat whatever happens. Neither
        /// should pass; the report shows what each step scores.
        /// </summary>
        private static void Blind(Recipe recipe, StringBuilder report, string label, float every)
        {
            PotatoKitchen.CustomCourse course = RecipeDishes.Course(recipe);
            var k = new KitchenContext { Amounts = new Batch(), Udon = new UdonBatch(), Rice = new RiceBatch() };
            course.Reset?.Invoke();
            var line = new StringBuilder($"    {label}:");
            int total = 0;
            foreach (PotatoKitchen.StepDef def in course.Steps)
            {
                CookingGame game = def.Make(k);
                float t = 0, next = every;
                while (!game.Done && t < def.Time)
                {
                    k.Time += .05f;
                    t += .05f;
                    game.Update(.05f, true);
                    k.Parts.Update(.05f);
                    if (every > 0 && t >= next)
                    {
                        game.Submit();
                        next += every;
                    }
                }

                (int score, _) = game.Done ? (game.Score, game.Note) : game.Timeout();
                total += score;
                line.Append($" {def.Name} {(game.Done ? "done" : "TIMEOUT")} {score} ·");
            }

            report.AppendLine(line.ToString().TrimEnd('·', ' ') + $" → 평균 {total / course.Steps.Length}");
            report.AppendLine($"    {label} result: {course.Measure}");
        }

        private static void Draw(CookingGame game, PotatoKitchen.StepDef def, KitchenContext k, PixelCanvas art, string file)
        {
            System.Array.Copy((def.Stove ? KitchenArt.StoveBg : KitchenArt.CounterBg).Px, art.Buf, art.Buf.Length);
            game.Art(art);
            k.Parts.Draw(art);
            game.ArtTop(art);
            Save(art, file);
        }

        private static void Save(PixelCanvas art, string file)
        {
            art.Upload();
            File.WriteAllBytes(Path.Combine(Output, file), art.Texture.EncodeToPNG());
        }

        /// <summary>
        /// -executeMethod (with -buildTarget WebGL): builds only the lab scene for the web into Builds/RecipeLabWeb.
        /// The project's own build list and player settings are left as they are.
        /// </summary>
        [MenuItem("하츠의 식당/레시피 연구소 웹 빌드", priority = 7)]
        internal static void BuildWebFromCommandLine()
        {
            if (!File.Exists(ScenePath))
                Create();
            // The build switches the editor to WebGL; switch back afterwards so the project opens as it was.
            BuildTarget previous = EditorUserBuildSettings.activeBuildTarget;
            BuildTargetGroup previousGroup = BuildPipeline.GetBuildTargetGroup(previous);
            Debug.Log($"[RecipeLab] editor platform before the web build: {previous}");
            var options = new BuildPlayerOptions
            {
                scenes = new[] { ScenePath },
                locationPathName = "Builds/RecipeLabWeb",
                target = BuildTarget.WebGL,
                options = BuildOptions.None
            };
            UnityEditor.Build.Reporting.BuildReport report = BuildPipeline.BuildPlayer(options);
            Debug.Log($"[RecipeLab] web build {report.summary.result} · {report.summary.totalSize / 1048576f:0.0} MB · {report.summary.totalTime}");
            if (EditorUserBuildSettings.activeBuildTarget != previous)
                EditorUserBuildSettings.SwitchActiveBuildTarget(previousGroup, previous);
            if (report.summary.result != UnityEditor.Build.Reporting.BuildResult.Succeeded && Application.isBatchMode)
                EditorApplication.Exit(1);
        }

        /// <summary>-executeMethod: renders the lab screen (selected recipe, opened, a given tab) to Logs/RecipeLab/RecipeLab_*.png.</summary>
        internal static void CaptureFromCommandLine()
        {
            EditorSceneManager.OpenScene(ScenePath);
            var lab = Object.FindAnyObjectByType<RecipeLab>();
            lab.Build();
            Canvas canvas = lab.GetComponentInChildren<Canvas>();
            Camera camera = Camera.main;
            canvas.renderMode = RenderMode.ScreenSpaceCamera;
            canvas.worldCamera = camera;
            canvas.planeDistance = 5;

            var target = new RenderTexture(1280, 720, 24);
            camera.targetTexture = target;
            (string Id, int Tab, bool Open)[] shots = { ("A01", 0, false), ("A04", 1, true), ("A07", 1, true), ("C02", 3, true), ("B08", 2, true) };
            foreach (var (id, tab, open) in shots)
            {
                Recipe recipe = null;
                foreach (Recipe r in lab.Recipes)
                    if (r.Id == id)
                        recipe = r;
                if (open)
                    lab.Unlock(recipe);
                else
                    PlayerPrefs.DeleteKey("RecipeLab.Unlocked." + id);
                lab.Select(recipe);
                lab.ShowTab(tab);
                Canvas.ForceUpdateCanvases();
                foreach (var fitter in lab.GetComponentsInChildren<ContentSizeFitter>())
                    UnityEngine.UI.LayoutRebuilder.ForceRebuildLayoutImmediate((RectTransform)fitter.transform);
                Canvas.ForceUpdateCanvases();
                camera.Render();

                RenderTexture.active = target;
                var picture = new Texture2D(1280, 720, TextureFormat.RGB24, false);
                picture.ReadPixels(new Rect(0, 0, 1280, 720), 0, 0);
                picture.Apply();
                RenderTexture.active = null;
                File.WriteAllBytes(Path.Combine(Output, $"RecipeLab_{id}_{tab}.png"), picture.EncodeToPNG());
                Object.DestroyImmediate(picture);
            }

            // Smoke test of the real kitchen: open a recipe's shared-minigame course from the lab and render its
            // intro card, the first minigame mid-play and the result screen.
            const System.Reflection.BindingFlags Private = System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Instance;
            foreach (string id in new[] { "A01", "A02", "A04", "C26" })
            {
                Recipe recipe = null;
                foreach (Recipe r in lab.Recipes)
                    if (r.Id == id)
                        recipe = r;
                typeof(RecipeLab).GetMethod("CookRecipe", Private).Invoke(lab, new object[] { recipe });
                var kitchen = lab.GetComponentInChildren<PotatoKitchen>(true);
                System.Reflection.MethodInfo update = typeof(PotatoKitchen).GetMethod("Update", Private);
                System.Reflection.FieldInfo mode = typeof(PotatoKitchen).GetField("mode", Private);
                void Shot(string name)
                {
                    for (int i = 0; i < 30; i++)
                        update.Invoke(kitchen, null);
                    Canvas.ForceUpdateCanvases();
                    camera.Render();
                    RenderTexture.active = target;
                    var picture = new Texture2D(1280, 720, TextureFormat.RGB24, false);
                    picture.ReadPixels(new Rect(0, 0, 1280, 720), 0, 0);
                    picture.Apply();
                    RenderTexture.active = null;
                    File.WriteAllBytes(Path.Combine(Output, $"RecipeLab_kitchen_{id}_{name}.png"), picture.EncodeToPNG());
                    Object.DestroyImmediate(picture);
                }

                Shot("intro");
                typeof(PotatoKitchen).GetMethod("StartPlay", Private).Invoke(kitchen, null);
                mode.SetValue(kitchen, System.Enum.Parse(mode.FieldType, "Play"));
                Shot("play");
                typeof(PotatoKitchen).GetMethod("GoResult", Private).Invoke(kitchen, null);
                Shot("result");
                typeof(RecipeLab).GetMethod("CloseKitchen", Private).Invoke(lab, null);
            }

            // Leave the developer's open state as it was before the capture.
            foreach (var (id, _, _) in shots)
                PlayerPrefs.DeleteKey("RecipeLab.Unlocked." + id);
            PlayerPrefs.DeleteKey("RecipeLab.Selected");
            PlayerPrefs.DeleteKey("RecipeLab.Tab");
            PlayerPrefs.Save();
            camera.targetTexture = null;
        }
    }
}
