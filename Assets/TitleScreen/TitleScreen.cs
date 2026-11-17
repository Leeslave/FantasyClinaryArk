using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace FantasyClinaryArk
{
    public sealed class TitleScreen : MonoBehaviour
    {
        private const string LastActionKey = "Title.LastAction";
        private const string VolumeKey = "Settings.MasterVolume";
        private const string IntroCutscene = "Intro";
        private const string FirstVisitCutscene = "AmyVisit";
        private const string RestaurantName = "하츠의 식당";
        // Amy visits three days before the restaurant opens.
        private const string FirstDay = "오픈 3일 전";

        [System.Serializable]
        private sealed class ActionLoop
        {
            public Texture2D atlas;
            public Vector2Int grid;
            public int frameCount;
            public float framesPerSecond;

            public Rect GetFrame(int frame)
            {
                float width = 1f / grid.x;
                float height = 1f / grid.y;
                // Sample inside each tile so bilinear filtering cannot pull in a neighboring frame.
                float insetX = 0.5f / atlas.width;
                float insetY = 0.5f / atlas.height;
                return new Rect(frame % grid.x * width + insetX,
                    1f - (frame / grid.x + 1) * height + insetY,
                    width - 2f * insetX, height - 2f * insetY);
            }
        }

        [SerializeField] private RectTransform safeArea;
        [SerializeField] private RawImage cook;
        [SerializeField] private ActionLoop[] actions;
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

        private static int sessionAction = -1;
        private Rect appliedSafeArea;
        private Vector2Int appliedScreenSize;
        private ActionLoop currentAction;
        private int frameIndex;
        private float loopTime;

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        private static void ResetSession()
        {
            sessionAction = -1;
        }

        private void Awake()
        {
            if (sessionAction < 0)
            {
                int lastAction = PlayerPrefs.GetInt(LastActionKey, -1);
                if (lastAction >= 0 && lastAction < actions.Length && actions.Length > 1)
                {
                    sessionAction = Random.Range(0, actions.Length - 1);
                    if (sessionAction >= lastAction)
                        sessionAction++;
                }
                else
                {
                    sessionAction = Random.Range(0, actions.Length);
                }

                PlayerPrefs.SetInt(LastActionKey, sessionAction);
                PlayerPrefs.Save();
            }

            currentAction = actions[sessionAction];
            cook.texture = currentAction.atlas;
            cook.uvRect = currentAction.GetFrame(0);
            quit.SetActive(!Application.isMobilePlatform);
            RefreshContinue();

            float savedVolume = Mathf.Clamp01(PlayerPrefs.GetFloat(VolumeKey, 1f));
            volume.SetValueWithoutNotify(savedVolume);
            AudioListener.volume = savedVolume;
            volume.onValueChanged.AddListener(SetVolume);
            potatoPancake.UseCutscenes(PlayStageCutscene, PlayStageDayCard);
            potatoPancake.UseOpeningDay(BeginOpeningEve);
            openingDay.UseDayCard(PlayStageDayCard);
        }

        private void Start()
        {
            ApplySafeArea();
            Focus(newGame);
        }

        private void Update()
        {
            ApplySafeArea();

            if (titlePanel.activeSelf)
                AdvanceCookAnimation();
        }

        private void AdvanceCookAnimation()
        {
            float loopDuration = currentAction.frameCount / currentAction.framesPerSecond;
            loopTime = (loopTime + Time.unscaledDeltaTime) % loopDuration;
            int nextFrame = Mathf.Min((int)(loopTime * currentAction.framesPerSecond), currentAction.frameCount - 1);
            if (nextFrame == frameIndex)
                return;

            frameIndex = nextFrame;
            cook.uvRect = currentAction.GetFrame(frameIndex);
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
