using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem;
using UnityEngine.UI;

namespace FantasyClinaryArk
{
    /// <summary>
    /// Plays a still-image cutscene. Each page fades in from black, shows its lines one at a
    /// time in a dialogue box, and fades back to black before the next page.
    /// The script is Resources/Cutscenes/{name}.txt and its images live in Resources/Cutscenes/{name}/.
    /// See Intro.txt for the script format.
    /// </summary>
    public sealed class CutscenePlayer : MonoBehaviour
    {
        private const string ResourceRoot = "Cutscenes/";
        private const int MaxSpeakerLength = 12;
        // Top of the dialogue box, as a fraction of the frame height.
        private const float DialogueTop = 0.285f;
        // Images more than 4% wider than the frame are letterboxed instead of cropped.
        private const float WideImageRatio = 1.04f;

        private static readonly Color FrameColor = new Color32(199, 153, 87, 255);
        private static readonly Color PanelColor = new Color32(33, 22, 17, 235);
        private static readonly Color BodyColor = new Color32(255, 238, 210, 255);
        private static readonly Color SpeakerColor = new Color32(255, 214, 140, 255);
        private static readonly Color DirectionColor = new Color32(214, 196, 170, 255);

        public readonly struct Line
        {
            public readonly string Speaker;
            public readonly string Text;
            public readonly bool IsDirection;

            public Line(string speaker, string text, bool isDirection = false)
            {
                Speaker = speaker;
                Text = text;
                IsDirection = isDirection;
            }
        }

        public sealed class Page
        {
            public readonly string Image;
            public readonly List<Line> Lines = new List<Line>();

            public Page(string image)
            {
                Image = image;
            }
        }

        [SerializeField] private RawImage image;
        [SerializeField] private Font bodyFont;
        [SerializeField] private Font speakerFont;

        [Header("Transitions")]
        [SerializeField, Min(0f)] private float fadeOutSeconds = 0.6f;
        [SerializeField, Min(0f)] private float fadeInSeconds = 0.9f;
        [SerializeField, Min(0f)] private float dialogueDelaySeconds = 0.2f;
        [SerializeField, Min(0f)] private float dialogueFadeSeconds = 0.2f;
        [Tooltip("How long a page without any lines stays on screen before moving on.")]
        [SerializeField, Min(0f)] private float silentPageSeconds = 2.5f;
        [Tooltip("How long a title card such as \"오픈 3일 전\" stays on screen.")]
        [SerializeField, Min(0f)] private float titleCardSeconds = 2.2f;

        [Header("Dialogue")]
        [SerializeField, Min(1f)] private float charactersPerSecond = 30f;
        [SerializeField, Min(8)] private int bodyFontSize = 27;
        [SerializeField, Min(8)] private int speakerFontSize = 24;
        [SerializeField, Min(8)] private int titleFontSize = 72;

        private Button advanceArea;
        private CanvasGroup dialogueGroup;
        private GameObject speakerPlate;
        private Text speakerText;
        private Text bodyText;
        private Text nextIndicator;
        private CanvasGroup titleGroup;
        private Text titleText;
        private Text subtitleText;
        private Coroutine playback;
        private Texture2D shownTexture;
        private Vector2 frameMin, frameMax;
        private bool frameKnown;
        private Action onFinished;
        private bool advanceRequested;

        public bool IsPlaying => playback != null;

        /// <summary>Plays Resources/Cutscenes/{cutscene}.txt and calls <paramref name="finished"/> at the end or on skip.</summary>
        public void Play(string cutscene, Action finished)
        {
            StopPlayback();
            BuildDialogueBox();
            onFinished = finished;

            List<Page> pages;
            var script = Resources.Load<TextAsset>(ResourceRoot + cutscene);
            if (script == null)
            {
                Debug.LogWarning($"Cutscene script Resources/{ResourceRoot}{cutscene}.txt was not found.", this);
                pages = new List<Page>();
            }
            else
            {
                pages = Parse(script.text);
                Resources.UnloadAsset(script);
            }

            playback = StartCoroutine(Run(cutscene, pages));
        }

        /// <summary>Shows a centered title card on black, such as a day counter, then calls <paramref name="finished"/>.</summary>
        public void PlayTitleCard(string title, string subtitle, Action finished)
        {
            StopPlayback();
            BuildDialogueBox();
            onFinished = finished;
            titleText.text = title;
            subtitleText.text = subtitle ?? string.Empty;
            subtitleText.transform.parent.gameObject.SetActive(!string.IsNullOrEmpty(subtitle));
            playback = StartCoroutine(RunTitleCard());
        }

        public void Skip()
        {
            if (playback == null)
                return;

            StopPlayback();
            Finish();
        }

        /// <summary>Parses the cutscene script format documented in Resources/Cutscenes/Intro.txt.</summary>
        public static List<Page> Parse(string source)
        {
            var pages = new List<Page>();
            Page page = null;
            string[] rows = source.TrimStart('﻿').Split('\n');
            for (int row = 0; row < rows.Length; row++)
            {
                string line = rows[row].Trim();
                if (line.Length == 0 || line.StartsWith("//", StringComparison.Ordinal))
                    continue;

                if (line[0] == '[' && line[line.Length - 1] == ']')
                {
                    page = new Page(line.Substring(1, line.Length - 2).Trim());
                    pages.Add(page);
                    continue;
                }

                if (page == null)
                {
                    Debug.LogWarning($"Cutscene line {row + 1} is outside a [page] block and was ignored: {line}");
                    continue;
                }

                page.Lines.Add(ParseLine(line));
            }

            return pages;
        }

        private static Line ParseLine(string line)
        {
            string speaker = null;
            if (line.Length >= 2 && line[0] == '*' && line[line.Length - 1] == '*')
                return new Line(null, line.Substring(1, line.Length - 2).Trim().Replace("\\n", "\n"), true);

            if (line[0] == '>')
            {
                line = line.Substring(1).Trim();
            }
            else
            {
                int colon = line.IndexOfAny(new[] { ':', '：' });
                if (colon > 0 && colon <= MaxSpeakerLength)
                {
                    speaker = line.Substring(0, colon).Trim();
                    line = line.Substring(colon + 1).Trim();
                }
            }

            return new Line(speaker, line.Replace("\\n", "\n"));
        }

        private void Update()
        {
            if (playback == null)
                return;

            if (Keyboard.current?.escapeKey.wasPressedThisFrame == true
                || Gamepad.current?.startButton.wasPressedThisFrame == true)
            {
                Skip();
                return;
            }

            // Enter, gamepad South, clicks and taps reach the advance area through the EventSystem.
            if (Keyboard.current?.spaceKey.wasPressedThisFrame == true)
                advanceRequested = true;

            EventSystem events = EventSystem.current;
            if (events != null && events.currentSelectedGameObject != advanceArea.gameObject)
                events.SetSelectedGameObject(advanceArea.gameObject);
        }

        private IEnumerator Run(string cutscene, List<Page> pages)
        {
            image.texture = null;
            image.enabled = true;
            SetImageAlpha(0f);
            dialogueGroup.alpha = 0f;
            advanceArea.gameObject.SetActive(true);
            EventSystem.current?.SetSelectedGameObject(advanceArea.gameObject);

            for (int i = 0; i < pages.Count; i++)
            {
                Page page = pages[i];
                if (i > 0)
                    yield return FadeOut();

                ShowTexture(LoadTexture(cutscene, page.Image));
                bodyText.text = string.Empty;
                nextIndicator.enabled = false;
                yield return Fade(fadeInSeconds, k => SetImageAlpha(k));

                if (page.Lines.Count == 0)
                {
                    yield return WaitForAdvance(silentPageSeconds, false);
                    continue;
                }

                yield return WaitUnscaled(dialogueDelaySeconds);
                for (int l = 0; l < page.Lines.Count; l++)
                {
                    Line line = page.Lines[l];
                    SetSpeaker(line.Speaker);
                    bodyText.fontStyle = line.IsDirection ? FontStyle.Italic : FontStyle.Normal;
                    bodyText.color = line.IsDirection ? DirectionColor : BodyColor;
                    if (dialogueGroup.alpha < 1f)
                    {
                        float from = dialogueGroup.alpha;
                        yield return Fade(dialogueFadeSeconds, k => dialogueGroup.alpha = Mathf.Lerp(from, 1f, k));
                    }

                    yield return Type(line.Text);
                    yield return WaitForAdvance(float.PositiveInfinity, true);
                }
            }

            yield return FadeOut();
            playback = null;
            Finish();
        }

        private IEnumerator RunTitleCard()
        {
            image.texture = null;
            SetImageAlpha(0f);
            dialogueGroup.alpha = 0f;
            titleGroup.alpha = 0f;
            advanceArea.gameObject.SetActive(true);
            EventSystem.current?.SetSelectedGameObject(advanceArea.gameObject);

            yield return Fade(fadeInSeconds, k => titleGroup.alpha = k);
            yield return WaitForAdvance(titleCardSeconds, false);
            yield return Fade(fadeOutSeconds, k => titleGroup.alpha = 1f - k);

            playback = null;
            Finish();
        }

        private IEnumerator FadeOut()
        {
            float imageFrom = image.color.a;
            float dialogueFrom = dialogueGroup.alpha;
            yield return Fade(fadeOutSeconds, k =>
            {
                SetImageAlpha(Mathf.Lerp(imageFrom, 0f, k));
                dialogueGroup.alpha = Mathf.Lerp(dialogueFrom, 0f, k);
            });
        }

        private static IEnumerator Fade(float seconds, Action<float> apply)
        {
            for (float time = 0f; time < seconds; time += Time.unscaledDeltaTime)
            {
                apply(Mathf.SmoothStep(0f, 1f, time / seconds));
                yield return null;
            }

            apply(1f);
        }

        private static IEnumerator WaitUnscaled(float seconds)
        {
            for (float time = 0f; time < seconds; time += Time.unscaledDeltaTime)
                yield return null;
        }

        private IEnumerator Type(string text)
        {
            advanceRequested = false;
            nextIndicator.enabled = false;
            float shown = 0f;
            while (shown < text.Length && !advanceRequested)
            {
                bodyText.text = text.Substring(0, (int)shown);
                yield return null;
                shown += Time.unscaledDeltaTime * charactersPerSecond;
            }

            // A press while typing only completes the line; the next press advances.
            advanceRequested = false;
            bodyText.text = text;
        }

        private IEnumerator WaitForAdvance(float timeout, bool showIndicator)
        {
            advanceRequested = false;
            nextIndicator.enabled = showIndicator;
            for (float time = 0f; !advanceRequested && time < timeout; time += Time.unscaledDeltaTime)
            {
                if (showIndicator)
                    nextIndicator.color = new Color(FrameColor.r, FrameColor.g, FrameColor.b,
                        0.45f + 0.55f * Mathf.Abs(Mathf.Sin(time * 3.5f)));
                yield return null;
            }

            advanceRequested = false;
            nextIndicator.enabled = false;
        }

        private void SetSpeaker(string speaker)
        {
            bool hasSpeaker = !string.IsNullOrEmpty(speaker);
            speakerPlate.SetActive(hasSpeaker);
            speakerText.text = hasSpeaker ? speaker : string.Empty;
        }

        private void SetImageAlpha(float alpha)
        {
            Color color = image.color;
            color.a = alpha;
            image.color = color;
        }

        private Texture2D LoadTexture(string cutscene, string name)
        {
            var texture = Resources.Load<Texture2D>($"{ResourceRoot}{cutscene}/{name}");
            if (texture == null)
                Debug.LogWarning($"Cutscene image Resources/{ResourceRoot}{cutscene}/{name} was not found.", this);
            return texture;
        }

        private void ShowTexture(Texture2D texture)
        {
            if (shownTexture != null && shownTexture != texture)
                Resources.UnloadAsset(shownTexture);

            shownTexture = texture;
            image.texture = texture;
            FitImage(texture);
        }

        /// <summary>
        /// Near-16:9 images are cropped slightly to fill the frame. Wider images are shown whole at full
        /// width, raised so the dialogue box sits below them where there is room; the rest stays black.
        /// </summary>
        private void FitImage(Texture texture)
        {
            RectTransform rect = image.rectTransform;
            if (!frameKnown)
            {
                frameMin = rect.anchorMin;
                frameMax = rect.anchorMax;
                frameKnown = true;
            }

            rect.anchorMin = frameMin;
            rect.anchorMax = frameMax;
            image.uvRect = new Rect(0f, 0f, 1f, 1f);
            if (texture == null)
                return;

            Rect frame = rect.rect;
            float target = frame.height > 0f ? frame.width / frame.height : 16f / 9f;
            float source = (float)texture.width / texture.height;
            if (source > target * WideImageRatio)
            {
                float height = target / source;
                float bottom = Mathf.Min(DialogueTop, 1f - height);
                float span = frameMax.y - frameMin.y;
                rect.anchorMin = new Vector2(frameMin.x, frameMin.y + span * bottom);
                rect.anchorMax = new Vector2(frameMax.x, frameMin.y + span * (bottom + height));
            }
            else if (source > target)
            {
                float width = target / source;
                image.uvRect = new Rect((1f - width) * 0.5f, 0f, width, 1f);
            }
            else
            {
                float height = source / target;
                image.uvRect = new Rect(0f, (1f - height) * 0.5f, 1f, height);
            }
        }

        private void Finish()
        {
            ResetView();
            Action finished = onFinished;
            onFinished = null;
            finished?.Invoke();
        }

        private void StopPlayback()
        {
            if (playback != null)
            {
                StopCoroutine(playback);
                playback = null;
            }
        }

        private void ResetView()
        {
            image.texture = null;
            if (shownTexture != null)
            {
                Resources.UnloadAsset(shownTexture);
                shownTexture = null;
            }

            if (dialogueGroup != null)
            {
                dialogueGroup.alpha = 0f;
                titleGroup.alpha = 0f;
                advanceArea.gameObject.SetActive(false);
            }
        }

        private void OnDisable()
        {
            // The panel was hidden mid-cutscene without a skip; drop the playback quietly.
            if (playback == null)
                return;

            StopPlayback();
            onFinished = null;
            ResetView();
        }

        private void BuildDialogueBox()
        {
            if (dialogueGroup != null)
                return;

            Font fallback = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
            Font body = bodyFont != null ? bodyFont : fallback;
            Font speaker = speakerFont != null ? speakerFont : body;
            Transform parent = image.transform.parent;
            int index = image.transform.GetSiblingIndex() + 1;

            // Full-frame button so a click, tap, Enter or gamepad South advances the dialogue.
            RectTransform area = CreateRect("Advance Area", parent);
            area.SetSiblingIndex(index);
            Stretch(area, 0f);
            area.gameObject.AddComponent<Image>().color = Color.clear;
            advanceArea = area.gameObject.AddComponent<Button>();
            advanceArea.transition = Selectable.Transition.None;
            advanceArea.navigation = new Navigation { mode = Navigation.Mode.None };
            advanceArea.onClick.AddListener(() => advanceRequested = true);

            RectTransform box = CreateRect("Dialogue Box", parent);
            box.SetSiblingIndex(index + 1);
            box.anchorMin = new Vector2(0.07f, 0.035f);
            box.anchorMax = new Vector2(0.93f, DialogueTop);
            box.offsetMin = box.offsetMax = Vector2.zero;
            dialogueGroup = box.gameObject.AddComponent<CanvasGroup>();
            dialogueGroup.alpha = 0f;
            dialogueGroup.interactable = false;
            dialogueGroup.blocksRaycasts = false;
            AddImage(box, FrameColor);

            RectTransform panel = CreateRect("Panel", box);
            Stretch(panel, 3f);
            AddImage(panel, PanelColor);

            RectTransform plate = CreateRect("Speaker", box);
            plate.anchorMin = plate.anchorMax = new Vector2(0f, 1f);
            plate.pivot = new Vector2(0f, 0.5f);
            plate.anchoredPosition = new Vector2(34f, 0f);
            AddImage(plate, PanelColor);
            var outline = plate.gameObject.AddComponent<Outline>();
            outline.effectColor = FrameColor;
            outline.effectDistance = new Vector2(2f, -2f);
            var plateLayout = plate.gameObject.AddComponent<HorizontalLayoutGroup>();
            plateLayout.padding = new RectOffset(22, 22, 5, 7);
            plateLayout.childControlWidth = plateLayout.childControlHeight = true;
            plateLayout.childForceExpandWidth = plateLayout.childForceExpandHeight = false;
            var plateFitter = plate.gameObject.AddComponent<ContentSizeFitter>();
            plateFitter.horizontalFit = plateFitter.verticalFit = ContentSizeFitter.FitMode.PreferredSize;
            speakerText = CreateText("Name", plate, speaker, speakerFontSize, SpeakerColor, TextAnchor.MiddleCenter);
            speakerText.horizontalOverflow = HorizontalWrapMode.Overflow;
            speakerPlate = plate.gameObject;

            RectTransform bodyRect = CreateRect("Body", box);
            bodyRect.anchorMin = Vector2.zero;
            bodyRect.anchorMax = Vector2.one;
            bodyRect.offsetMin = new Vector2(42f, 22f);
            bodyRect.offsetMax = new Vector2(-54f, -30f);
            bodyText = CreateText("Text", bodyRect, body, bodyFontSize, BodyColor, TextAnchor.UpperLeft);
            Stretch((RectTransform)bodyText.transform, 0f);
            bodyText.lineSpacing = 1.15f;
            bodyText.horizontalOverflow = HorizontalWrapMode.Wrap;
            bodyText.verticalOverflow = VerticalWrapMode.Overflow;

            RectTransform next = CreateRect("Next", box);
            next.anchorMin = next.anchorMax = next.pivot = new Vector2(1f, 0f);
            next.anchoredPosition = new Vector2(-20f, 12f);
            next.sizeDelta = new Vector2(28f, 28f);
            nextIndicator = CreateText("Arrow", next, body, 20, FrameColor, TextAnchor.MiddleCenter);
            Stretch((RectTransform)nextIndicator.transform, 0f);
            nextIndicator.text = "▼";
            nextIndicator.enabled = false;

            BuildTitleCard(parent, index + 2, speaker, body);
            advanceArea.gameObject.SetActive(false);
        }

        private void BuildTitleCard(Transform parent, int index, Font titleFont, Font subtitleFont)
        {
            RectTransform card = CreateRect("Title Card", parent);
            card.SetSiblingIndex(index);
            Stretch(card, 0f);
            titleGroup = card.gameObject.AddComponent<CanvasGroup>();
            titleGroup.alpha = 0f;
            titleGroup.interactable = false;
            titleGroup.blocksRaycasts = false;

            RectTransform titleRect = CreateRect("Title", card);
            titleRect.anchorMin = new Vector2(0.1f, 0.46f);
            titleRect.anchorMax = new Vector2(0.9f, 0.62f);
            titleRect.offsetMin = titleRect.offsetMax = Vector2.zero;
            titleText = CreateText("Text", titleRect, titleFont, titleFontSize, SpeakerColor, TextAnchor.MiddleCenter);
            Stretch((RectTransform)titleText.transform, 0f);
            titleText.horizontalOverflow = HorizontalWrapMode.Overflow;
            titleText.verticalOverflow = VerticalWrapMode.Overflow;

            RectTransform rule = CreateRect("Rule", card);
            rule.anchorMin = rule.anchorMax = new Vector2(0.5f, 0.445f);
            rule.sizeDelta = new Vector2(260f, 2f);
            AddImage(rule, FrameColor);

            RectTransform subtitleRect = CreateRect("Subtitle", card);
            subtitleRect.anchorMin = new Vector2(0.1f, 0.36f);
            subtitleRect.anchorMax = new Vector2(0.9f, 0.43f);
            subtitleRect.offsetMin = subtitleRect.offsetMax = Vector2.zero;
            subtitleText = CreateText("Text", subtitleRect, subtitleFont, 24, BodyColor, TextAnchor.MiddleCenter);
            Stretch((RectTransform)subtitleText.transform, 0f);
            subtitleText.horizontalOverflow = HorizontalWrapMode.Overflow;
        }

        private static RectTransform CreateRect(string name, Transform parent)
        {
            var go = new GameObject(name, typeof(RectTransform));
            go.layer = parent.gameObject.layer;
            var rect = (RectTransform)go.transform;
            rect.SetParent(parent, false);
            return rect;
        }

        private static void Stretch(RectTransform rect, float inset)
        {
            rect.anchorMin = Vector2.zero;
            rect.anchorMax = Vector2.one;
            rect.offsetMin = new Vector2(inset, inset);
            rect.offsetMax = new Vector2(-inset, -inset);
        }

        private static void AddImage(RectTransform rect, Color color)
        {
            var graphic = rect.gameObject.AddComponent<Image>();
            graphic.color = color;
            graphic.raycastTarget = false;
        }

        private static Text CreateText(string name, Transform parent, Font font, int size, Color color, TextAnchor alignment)
        {
            RectTransform rect = CreateRect(name, parent);
            var text = rect.gameObject.AddComponent<Text>();
            text.font = font;
            text.fontSize = size;
            text.color = color;
            text.alignment = alignment;
            text.supportRichText = false;
            text.raycastTarget = false;
            return text;
        }
    }
}
