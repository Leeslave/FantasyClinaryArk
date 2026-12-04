using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace FantasyClinaryArk
{
    /// <summary>Button-driven, live kitchen playback. Keeps the actual result on screen until the viewer leaves.</summary>
    internal sealed class RecipeLabPreview : MonoBehaviour
    {
        private RecipeLab lab;
        private RecipePilot success;
        private RecipeFailurePilot failure;
        private PotatoKitchen.StepDef lastStep;
        private string lastMode;
        private bool failing;
        private string recipeId;
        private PotatoKitchen.StepDef firstStep;
        private int stepIndex;
        private RectTransform overlay, bar;
        private Image inputBlocker;
        private Text caption;
        internal bool Active { get; private set; }

        internal void Begin(RecipeLab owner, Recipe recipe, bool fail, Font font)
        {
            Stop();
            lab = owner;
            failing = fail;
            recipeId = recipe.Id;
            firstStep = lab.Kitchen.PilotStep;
            stepIndex = 0;
            lastMode = null;
            lastStep = null;
            BuildControls(font);
            Active = true;
            Debug.Log($"[RecipePreview] start {recipe.Id} {(fail ? "failure" : "success")}");
        }

        internal void Stop()
        {
            success?.Release();
            failure?.Release();
            success = null;
            failure = null;
            Active = false;
            if (overlay != null)
            {
                overlay.gameObject.SetActive(false);
                if (Application.isPlaying) Destroy(overlay.gameObject); else DestroyImmediate(overlay.gameObject);
            }
            overlay = null;
        }

        private void OnDisable() => Stop();

        private void LateUpdate()
        {
            if (!Active) return;
            if (!lab.KitchenOpen) { Stop(); return; }
            PotatoKitchen kitchen = lab.Kitchen;
            string mode = kitchen.PilotMode;
            if (mode != lastMode || kitchen.PilotStep != lastStep)
            {
                if (kitchen.PilotStep == firstStep) stepIndex = 0;
                else if (kitchen.PilotStep != lastStep) stepIndex++;
                success?.Release();
                failure?.Release();
                success = new RecipePilot(kitchen.PilotDown, kitchen.PilotUp, kitchen.PilotSubmit);
                failure = new RecipeFailurePilot(kitchen.PilotDown, kitchen.PilotUp, kitchen.PilotSubmit,
                    RecipeFailurePilot.MissesStep(recipeId, stepIndex));
                lastMode = mode;
                lastStep = kitchen.PilotStep;
                bool result = mode == "Result";
                inputBlocker.raycastTarget = !result;
                bar.anchoredPosition = result ? new Vector2(10, -110) : new Vector2(400, -90);
                caption.text = (failing ? "실패" : "성공") + (result ? " 재생 완료 · 결과를 확인하세요"
                    : failing && RecipeFailurePilot.MissesStep(recipeId, stepIndex)
                        ? " 자동 재생 · 동작을 놓쳐 시간이 초과되는 예시" : " 자동 재생 · 조작 없이 보기");
                if (result) Debug.Log($"[RecipePreview] result {(failing ? "failure" : "success")}");
            }

            if (mode != "Result") EventSystem.current?.SetSelectedGameObject(null);
            float time = kitchen.PilotTime;
            switch (mode)
            {
                case "Intro":
                    if (time > 2.4f) kitchen.PilotStart();
                    break;
                case "Play":
                    if (failing && !VegetablePreparation.IsPreparation(kitchen.PilotStep)) failure.Step(kitchen.PilotGame, kitchen.PilotStep, time);
                    else success.Step(kitchen.PilotGame, kitchen.PilotStep, time);
                    break;
                case "Graded":
                    if (time > 2.5f) kitchen.PilotSubmit();
                    break;
            }
        }

        private void BuildControls(Font font)
        {
            var canvas = lab.GetComponentInChildren<Canvas>();
            overlay = Rect(canvas.transform, "Recipe preview", 0, 0, 1280, 720);
            overlay.anchorMin = overlay.anchorMax = overlay.pivot = new Vector2(.5f, .5f);
            overlay.anchoredPosition = Vector2.zero;
            inputBlocker = overlay.gameObject.AddComponent<Image>();
            inputBlocker.color = Color.clear;
            inputBlocker.raycastTarget = true;
            bar = Rect(overlay, "Playback controls", 400, 90, 730, 34);
            var background = bar.gameObject.AddComponent<Image>();
            background.color = new Color32(37, 25, 26, 245);
            caption = Label(Rect(bar, "Playback mode", 12, 0, 510, 34), font, "", 17);
            RectTransform exit = Rect(bar, "Back to lab", 536, 0, 194, 34);
            var face = exit.gameObject.AddComponent<Image>();
            face.color = new Color32(82, 52, 44, 255);
            var button = exit.gameObject.AddComponent<Button>();
            button.targetGraphic = face;
            button.navigation = new Navigation { mode = Navigation.Mode.None };
            button.onClick.AddListener(lab.ExitPreview);
            Label(Rect(exit, "Back label", 8, 0, 178, 34), font, "랩으로 돌아가기", 16).alignment = TextAnchor.MiddleCenter;
        }

        private static RectTransform Rect(Transform parent, string name, float x, float y, float width, float height)
        {
            var rect = (RectTransform)new GameObject(name, typeof(RectTransform)).transform;
            rect.SetParent(parent, false);
            rect.anchorMin = rect.anchorMax = rect.pivot = new Vector2(0, 1);
            rect.anchoredPosition = new Vector2(x, -y);
            rect.sizeDelta = new Vector2(width, height);
            return rect;
        }

        private static Text Label(RectTransform rect, Font font, string value, int size)
        {
            var text = rect.gameObject.AddComponent<Text>();
            text.font = font;
            text.fontSize = text.resizeTextMaxSize = size;
            text.resizeTextForBestFit = true;
            text.resizeTextMinSize = 12;
            text.color = new Color32(255, 235, 199, 255);
            text.alignment = TextAnchor.MiddleLeft;
            text.horizontalOverflow = HorizontalWrapMode.Wrap;
            text.verticalOverflow = VerticalWrapMode.Truncate;
            text.raycastTarget = false;
            text.text = value;
            return text;
        }
    }
}
