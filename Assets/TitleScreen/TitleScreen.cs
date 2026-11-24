using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace FantasyClinaryArk
{
    // Runs in the editor too, so the scene shows the title art without pressing Play (only the art is applied there).
    [ExecuteAlways]
    public sealed class TitleScreen : MonoBehaviour
    {
        private const string VolumeKey = "Settings.MasterVolume";
        private const string IntroCutscene = "Intro";
        private const string FirstVisitCutscene = "AmyVisit";
        private const string DunVisitCutscene = "DunVisit";
        private const string DunTastingCutscene = "DunTasting";
        private const string RestaurantName = "하츠의 식당";
        // Amy visits three days before the restaurant opens.
        private const string FirstDay = "오픈 3일 전";

        // The title art is one still picture (1672 x 941) with the logo and menu labels laid over it.
        private const float ArtWidth = 1672, ArtHeight = 941;
        private const string ArtFolder = "Title/";
        // Logo pieces: texture, left, top (art pixels, from the top left); each is drawn at its own size.
        private static readonly (string Name, float X, float Y)[] Logo =
        {
            ("Title", 70, 131), ("Divider", 123, 238), ("Subtitle", 91, 279)
        };
        // Centre of each menu label in the art.
        private static readonly Vector2 NewGameLabel = new Vector2(297, 417), ContinueLabel = new Vector2(298, 485.5f),
            SettingsLabel = new Vector2(298.5f, 554), QuitLabel = new Vector2(300, 624.5f);
        // A menu button is 332 x 73 art pixels; its label area starts 11.7% in, after the selection arrow.
        private const float ButtonWidth = 332, ButtonHeight = 73, LabelStart = 0.117f, LabelBottom = 0.026f;
        private static readonly Color DisabledLabel = new Color(0.64f, 0.58f, 0.6f, 1);
        // The background is toned down a little so it is not too glaring; the logo and menu labels stay bright.
        private static readonly Color BackgroundTint = new Color(0.84f, 0.82f, 0.84f, 1);

        [SerializeField] private RectTransform safeArea;
        [SerializeField] private RawImage cook;
        [SerializeField] private GameObject titlePanel;
        [SerializeField] private GameObject settingsPanel;
        [SerializeField] private GameObject introPanel;
        [SerializeField] private CutscenePlayer introCutscene;
        [SerializeField] private PotatoPancakeStage potatoPancake;
        [SerializeField] private OpeningDay openingDay;
        [SerializeField] private Button newGame;
        [SerializeField] private Button continueGame;
        [SerializeField] private Button settings;
        [SerializeField] private Button closeSettings;
        [SerializeField] private GameObject quit;
        [SerializeField] private Slider volume;

        private Rect appliedSafeArea;
        private Vector2Int appliedScreenSize;
        private RawImage continueLabel;

        private void Awake()
        {
            ApplyTitleArt();
            if (!Application.isPlaying)
            {
                RefreshContinue();
                return;
            }

            quit.SetActive(!Application.isMobilePlatform);
            RefreshContinue();

            float savedVolume = Mathf.Clamp01(PlayerPrefs.GetFloat(VolumeKey, 1f));
            volume.SetValueWithoutNotify(savedVolume);
            AudioListener.volume = savedVolume;
            volume.onValueChanged.AddListener(SetVolume);
            potatoPancake.UseCutscenes(PlayStageCutscene, PlayStageDayCard);
            potatoPancake.UseOpeningDay(BeginOpeningEve);
            openingDay.UseDayCard(PlayStageDayCard);
            openingDay.UseStory(PlayStory);
        }

        private void Start()
        {
            if (!Application.isPlaying)
                return;
            ApplySafeArea();
            Focus(newGame);
        }

        private void Update()
        {
            if (Application.isPlaying)
                ApplySafeArea();
        }

        /// <summary>
        /// The still title picture: Harts pouring tea in the shop, the logo top left and the drawn menu labels.
        /// The old moving cook, its counter overlay and the text logo are hidden.
        /// It can run again on the same scene (editor, then Play): pieces made before are reused, not doubled.
        /// </summary>
        private void ApplyTitleArt()
        {
            if (titlePanel == null || cook == null)
                return;
            Transform panel = titlePanel.transform;
            cook.gameObject.SetActive(false);
            // The old text logo object is still named after the working title.
            foreach (string old in new[] { "Counter Foreground", "Divider", "용사 식당" })
            {
                Transform part = panel.Find(old);
                if (part != null)
                    part.gameObject.SetActive(false);
            }

            var background = Resources.Load<Texture2D>(ArtFolder + "Background");
            Transform backdrop = panel.Find("Restaurant");
            if (background != null && backdrop != null && backdrop.TryGetComponent(out RawImage picture))
            {
                picture.texture = background;
                picture.color = BackgroundTint;
            }

            foreach ((string name, float x, float y) in Logo)
            {
                var texture = Resources.Load<Texture2D>(ArtFolder + name);
                if (texture == null)
                    continue;
                // "Logo …" so the new divider is not mistaken for the old "Divider" above.
                RectTransform rect = Child(panel, "Logo " + name);
                // Above the backdrop, below the menu buttons.
                rect.SetSiblingIndex(backdrop != null ? backdrop.GetSiblingIndex() + 1 : 0);
                SetArtRect(rect, x, y, x + texture.width, y + texture.height);
                AddPicture(rect, texture);
            }

            PlaceMenuButton(newGame, NewGameLabel, "NewGame");
            continueLabel = PlaceMenuButton(continueGame, ContinueLabel, "Continue");
            PlaceMenuButton(settings, SettingsLabel, "Settings");
            if (quit.TryGetComponent(out Button quitButton))
                PlaceMenuButton(quitButton, QuitLabel, "Quit");
        }

        /// <summary>Moves a menu button so its label sits on the art's label spot, and draws the label picture.</summary>
        private static RawImage PlaceMenuButton(Button button, Vector2 labelCentre, string texture)
        {
            var label = Resources.Load<Texture2D>(ArtFolder + texture);
            if (label == null)
                return null;

            float labelWidth = ButtonWidth * (1 - LabelStart), labelHeight = ButtonHeight * (1 - LabelBottom);
            float left = labelCentre.x - ButtonWidth * LabelStart - labelWidth / 2;
            float top = labelCentre.y - labelHeight / 2;
            SetArtRect((RectTransform)button.transform, left, top, left + ButtonWidth, top + ButtonHeight);

            Text text = button.GetComponentInChildren<Text>(true);
            if (text == null)
                return null;
            text.enabled = false;

            RectTransform rect = Child(text.transform, "Label Art");
            rect.anchorMin = new Vector2(0.5f - label.width / labelWidth / 2, 0.5f - label.height / labelHeight / 2);
            rect.anchorMax = new Vector2(0.5f + label.width / labelWidth / 2, 0.5f + label.height / labelHeight / 2);
            rect.offsetMin = rect.offsetMax = Vector2.zero;
            return AddPicture(rect, label);
        }

        /// <summary>The named child of a parent, made if it is not there yet.</summary>
        private static RectTransform Child(Transform parent, string name)
        {
            Transform found = parent.Find(name);
            if (found != null)
                return (RectTransform)found;
            var rect = (RectTransform)new GameObject(name, typeof(RectTransform)).transform;
            rect.gameObject.layer = parent.gameObject.layer;
            rect.SetParent(parent, false);
            return rect;
        }

        private static RawImage AddPicture(RectTransform rect, Texture texture)
        {
            if (!rect.TryGetComponent(out RawImage image))
                image = rect.gameObject.AddComponent<RawImage>();
            image.texture = texture;
            image.raycastTarget = false;
            return image;
        }

        /// <summary>Anchors a rect to an area of the art, given in art pixels from the top left.</summary>
        private static void SetArtRect(RectTransform rect, float x0, float y0, float x1, float y1)
        {
            rect.anchorMin = new Vector2(x0 / ArtWidth, 1 - y1 / ArtHeight);
            rect.anchorMax = new Vector2(x1 / ArtWidth, 1 - y0 / ArtHeight);
            rect.offsetMin = rect.offsetMax = Vector2.zero;
        }

        private void ApplySafeArea()
        {
            var size = new Vector2Int(Screen.width, Screen.height);
            Rect area = Screen.safeArea;
            if (area == appliedSafeArea && size == appliedScreenSize)
                return;

            appliedSafeArea = area;
            appliedScreenSize = size;
            safeArea.anchorMin = new Vector2(area.xMin / size.x, area.yMin / size.y);
            safeArea.anchorMax = new Vector2(area.xMax / size.x, area.yMax / size.y);
        }

        public void StartNewGame()
        {
            // A new game starts poor and before the opening again; learned recipes stay as they were.
            OpeningDay.ResetProgress();
            titlePanel.SetActive(false);
            introPanel.SetActive(true);
            introCutscene.Play(IntroCutscene, ShowFirstDay);
        }

        private void ShowFirstDay()
        {
            introCutscene.PlayTitleCard(FirstDay, RestaurantName, PlayFirstVisit);
        }

        private void PlayFirstVisit()
        {
            introCutscene.Play(FirstVisitCutscene, FinishIntro);
        }

        // Stage story beats reuse the full-screen cutscene panel, drawn above the stage.
        private void PlayStageCutscene(string cutscene, System.Action finished)
        {
            introPanel.transform.SetAsLastSibling();
            introPanel.SetActive(true);
            introCutscene.Play(cutscene, () =>
            {
                introPanel.SetActive(false);
                finished?.Invoke();
            });
        }

        // A day card shown between stages, such as "오픈 2일 전" before Wilter's visit.
        private void PlayStageDayCard(string day, System.Action finished)
        {
            introPanel.transform.SetAsLastSibling();
            introPanel.SetActive(true);
            introCutscene.PlayTitleCard(day, RestaurantName, () =>
            {
                introPanel.SetActive(false);
                finished?.Invoke();
            });
        }

        // 개업 3일차 마감: 던's visit, the 계란볶음밥 in the kitchen, then his tasting.
        private void PlayStory(string story, System.Action finished)
        {
            if (story != Business.DunStory)
            {
                Business.FinishStory(story);
                finished?.Invoke();
                return;
            }

            PlayStageCutscene(DunVisitCutscene, () => potatoPancake.CookForStory(KitchenCourse.FriedRice, tier =>
                PlayStageCutscene(DunTastingCutscene, () =>
                {
                    potatoPancake.gameObject.SetActive(false);
                    Business.FinishStory(story);
                    finished?.Invoke();
                }), ReturnToTitle));
        }

        // After the third recipe: a day card, then the shop on the day before opening.
        private void BeginOpeningEve()
        {
            potatoPancake.gameObject.SetActive(false);
            PlayStageDayCard(OpeningDay.Day, () => openingDay.Open(ReturnToTitle));
        }

        public void OpenSettings()
        {
            titlePanel.SetActive(false);
            settingsPanel.SetActive(true);
            Focus(closeSettings);
        }

        public void CloseSettings()
        {
            PlayerPrefs.Save();
            settingsPanel.SetActive(false);
            titlePanel.SetActive(true);
            Focus(settings);
        }

        public void SkipIntro()
        {
            introCutscene.Skip();
        }

        public void ReturnToTitle()
        {
            potatoPancake.gameObject.SetActive(false);
            openingDay.gameObject.SetActive(false);
            RefreshContinue();
            titlePanel.SetActive(true);
            Focus(newGame);
        }

        public void ContinueGame()
        {
            if (!potatoPancake.IsRecipeUnlocked)
                return;

            titlePanel.SetActive(false);
            if (OpeningDay.IsReached)
            {
                openingDay.Open(ReturnToTitle);
                return;
            }

            potatoPancake.OpenRecipe(ReturnToTitle);
        }

        private void RefreshContinue()
        {
            bool unlocked = potatoPancake.IsRecipeUnlocked;
            continueGame.interactable = unlocked;
            if (continueLabel != null)
                continueLabel.color = unlocked ? Color.white : DisabledLabel;
            else
                continueGame.GetComponentInChildren<Text>(true).color = unlocked
                    ? new Color32(255, 232, 192, 255)
                    : new Color32(163, 138, 120, 255);

            Navigation newGameNavigation = newGame.navigation;
            newGameNavigation.selectOnDown = unlocked ? continueGame : settings;
            newGame.navigation = newGameNavigation;

            Navigation settingsNavigation = settings.navigation;
            settingsNavigation.selectOnUp = unlocked ? continueGame : newGame;
            settings.navigation = settingsNavigation;
        }

        public void Quit()
        {
            Application.Quit();
        }

        private void SetVolume(float value)
        {
            AudioListener.volume = value;
            PlayerPrefs.SetFloat(VolumeKey, value);
        }

        private void FinishIntro()
        {
            if (!introPanel.activeSelf)
                return;

            introPanel.SetActive(false);
            // The visit cutscene already has Amy ask for the pancake, so the stage opens on the memory.
            potatoPancake.Begin(ReturnToTitle, visitShown: true);
        }

        private static void Focus(Selectable item)
        {
            EventSystem.current.SetSelectedGameObject(item.gameObject);
        }
    }
}
