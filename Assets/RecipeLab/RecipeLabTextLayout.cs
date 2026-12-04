using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

namespace FantasyClinaryArk
{
    /// <summary>
    /// Bounds the shared story kitchen's labels only inside RecipeLab. The story kitchen's baseline
    /// helpers create 1000-unit text rectangles; those are not the available space on the parchment.
    /// Run before canvas layout so best fit also follows changing gauges and typewritten dialogue.
    /// </summary>
    internal sealed class RecipeLabTextLayout : MonoBehaviour
    {
        private readonly List<Text> texts = new List<Text>();
        private readonly HashSet<Text> configured = new HashSet<Text>();
        private readonly List<Text> zones = new List<Text>();
        private readonly HashSet<Image> progressPanels = new HashSet<Image>();
        private readonly HashSet<RectTransform> preparationGauges = new HashSet<RectTransform>();
        private readonly VegetablePrepLabels preparationLabels = new VegetablePrepLabels();
        private readonly RecipeFlowConfirm flowConfirm = new RecipeFlowConfirm();

        private void OnEnable() => Canvas.preWillRenderCanvases += Apply;
        private void OnDisable() => Canvas.preWillRenderCanvases -= Apply;

        internal void Apply()
        {
            if (!isActiveAndEnabled) return;
            GetComponentsInChildren(true, texts);
            configured.RemoveWhere(t => t == null);
            zones.RemoveAll(t => t == null);
            progressPanels.RemoveWhere(p => p == null);
            preparationGauges.RemoveWhere(p => p == null);
            foreach (Text text in texts)
                if (configured.Add(text)) Configure(text);
            // GaugeView.Set repositions this label as the target moves. Keep its text inside the gauge.
            foreach (Text zone in zones) Bounds(zone, 16, 74, 258, ((RectTransform)zone.transform.parent).sizeDelta.y > 104 ? 48 : 26);
            preparationLabels.Apply(GetComponent<PotatoKitchen>());
            flowConfirm.Apply(GetComponent<PotatoKitchen>());
        }

        private void Configure(Text text)
        {
            RectTransform rect = text.rectTransform;
            Vector2 p = rect.anchoredPosition;
            float x = p.x, y = -p.y, w = rect.sizeDelta.x;
            int size = text.fontSize;
            string parent = rect.parent.name;

            // Button faces and their labels are siblings in PotatoKitchen.
            bool buttonLabel = false;
            foreach (Transform sibling in rect.parent)
            {
                if (!sibling.TryGetComponent<Button>(out _)) continue;
                RectTransform face = (RectTransform)sibling;
                Vector2 a = face.anchoredPosition;
                Vector2 s = face.sizeDelta;
                float cx = x + w / 2, cy = y + rect.sizeDelta.y / 2;
                if (cx < a.x || cx > a.x + s.x || cy < -a.y || cy > -a.y + s.y) continue;
                Bounds(text, a.x + 14, -a.y + 6, s.x - 28, s.y - 12);
                buttonLabel = true;
                break;
            }

            if (!buttonLabel && parent == "Gauge")
            {
                var gauge = (RectTransform)rect.parent;
                if (GetComponent<PotatoKitchen>()?.PilotGame is VegetablePrepGame && preparationGauges.Add(gauge))
                {
                    gauge.sizeDelta += new Vector2(0, 24);
                    foreach (Transform child in gauge)
                        if (child.TryGetComponent<Image>(out var panel) && panel.rectTransform.sizeDelta.x > 270 && panel.rectTransform.sizeDelta.y > 90)
                            panel.rectTransform.sizeDelta += new Vector2(0, 24);
                }
                if (y > 60)
                {
                    zones.Add(text);
                    Bounds(text, 16, 74, 258, gauge.sizeDelta.y > 104 ? 48 : 26);
                }
                else if (text.alignment == TextAnchor.MiddleRight)
                    Bounds(text, 16, 29, 258, 22);
                else Bounds(text, 16, 7, 258, 21);
            }
            else if (!buttonLabel && parent == "Play panel")
            {
                if (y > 600) { Bounds(text, 390, 650, 550, 44); }
                else Bounds(text, 330, 126, 790, 88); // Floating feedback, clear of the side gauge.
            }
            else if (!buttonLabel && parent == "Details")
            {
                if (x == 240 && y > 600) { Bounds(text, 240, 612, 592, 52); }
                else if (x == 240 && y > 550) { Bounds(text, 240, 562, 592, 42); }
                else if (x == 240) Bounds(text, 240, 532, 592, 24);
                else if (y > 390) { Bounds(text, 320, 408, 640, 48); }
                else Bounds(text, 400, 344, 480, 72);
            }
            else if (!buttonLabel && parent == "Screen")
            {
                // HUD: stage badge, dish title, step title, progress chips, timer.
                if (y < 90 && size == 19 && text.alignment == TextAnchor.MiddleCenter)
                    Bounds(text, 42, 33, 46, 38);
                else if (y < 90 && x == 110) Bounds(text, 110, y, 250, size * 2);
                else if (y < 90 && size == 18 && text.alignment == TextAnchor.MiddleCenter)
                {
                    float scale = ArrangeProgress(rect.parent);
                    float start = scale < 1 ? 416 : 432;
                    Bounds(text, start + (x + 482 - 432) * scale, y, 36 * scale, 36);
                }
                else if (y < 90 && text.alignment == TextAnchor.MiddleRight)
                    Bounds(text, 1074, 30, 48, 40);
                // Intro parchment.
                else if (x == 330 && size == 44) Bounds(text, 330, 214, 620, 56);
                else if (x == 330 && y == 280) { Bounds(text, 330, 280, 620, 110); }
                else if (x == 666 && size == 23) { Bounds(text, 666, 448, 280, 70); }
                else if (x == 666) Bounds(text, 666, y, 280, rect.sizeDelta.y);
                else if (x == 330 && size == 16) { Bounds(text, 330, 574, 380, 70); }
                else if (size == 17 && y > 150 && y < 190) Bounds(text, 338, y, 134, 34);
                // Result card: title and summary stop at its inner right edge.
                else if (x == 864 && size == 28) Bounds(text, 864, 65, 342, 48);
                else if (x == 864 && size == 20) Bounds(text, 864, 111, 342, 32);
                else if (x == 864 && size == 15) { Bounds(text, 864, 145, 342, 30); }
                else if (x == 776) RowBounds(text, 776, y, 264, rect.sizeDelta.y, ResultRowGap(rect.parent) - 4);
                else if (size == 15 && y > 180) RowBounds(text, 1068, y, 96, 30, ResultRowGap(rect.parent) - 6);
                else if (size == 17 && y > 180) RowBounds(text, 1172, y, 32, 34, ResultRowGap(rect.parent) - 4);
                else if (x == 84) { Bounds(text, 84, 638, 590, 54); }
                else if (size == 24 && y > 550) Bounds(text, 78, y, 80, 48);
                else if (size == 34 && y < 100)
                {
                    Bounds(text, 264, y, 352, 68);
                    if (GetComponent<PotatoKitchen>()?.PilotGame is UnpreparedVegetablesGame) text.text = "손질 미완성";
                }
            }

            // Unity best-fit ignores the width when horizontal overflow is enabled. Even single-line
            // fields need Wrap; their height restricts them to one line and makes the font shrink.
            text.horizontalOverflow = HorizontalWrapMode.Wrap;
            text.verticalOverflow = VerticalWrapMode.Truncate;
            text.resizeTextForBestFit = true;
            text.resizeTextMaxSize = size;
            text.resizeTextMinSize = Mathf.Min(size, 12);
        }

        private float ResultRowGap(Transform screen)
        {
            int rows = 0;
            foreach (Text label in texts)
                if (label.transform.parent == screen && Mathf.Abs(label.rectTransform.anchoredPosition.x - 776) < .1f && label.fontSize == 18) rows++;
            return rows > 7 ? 264f / (rows - 1) : 44;
        }

        private static void RowBounds(Text text, float x, float y, float width, float originalHeight, float availableHeight)
        {
            float height = Mathf.Min(originalHeight, availableHeight);
            Bounds(text, x, y + (originalHeight - height) / 2, width, height);
        }

        private float ArrangeProgress(Transform screen)
        {
            int count = 0;
            foreach (Text label in texts)
                if (label.transform.parent == screen && label.fontSize == 18 &&
                    Mathf.Abs(label.rectTransform.anchoredPosition.y + 32) < .1f && int.TryParse(label.text, out _)) count++;
            float scale = Mathf.Min(1, 400f / Mathf.Max(1, count * 54 - 10));
            if (scale >= 1) return scale;
            foreach (Transform child in screen)
            {
                if (!child.TryGetComponent<Image>(out var image) || progressPanels.Contains(image)) continue;
                RectTransform r = image.rectTransform;
                Vector2 p = r.anchoredPosition, s = r.sizeDelta;
                bool edge = Mathf.Abs(p.y + 26) < .1f && s == new Vector2(44, 46);
                bool fill = Mathf.Abs(p.y + 30) < .1f && s == new Vector2(36, 38);
                if ((!edge && !fill) || p.x < 432) continue;
                progressPanels.Add(image);
                r.anchoredPosition = new Vector2(416 + (p.x - 432) * scale, p.y);
                r.sizeDelta = new Vector2(s.x * scale, s.y);
            }
            return scale;
        }

        private static void Bounds(Text text, float x, float y, float width, float height)
        {
            text.rectTransform.anchoredPosition = new Vector2(x, -y);
            text.rectTransform.sizeDelta = new Vector2(width, height);
        }
    }
}
