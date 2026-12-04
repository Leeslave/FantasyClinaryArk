using UnityEngine;
using UnityEngine.UI;

namespace FantasyClinaryArk
{
    /// <summary>Live UI labels, kept out of PNGs and away from the knife/cut surface.</summary>
    internal sealed class VegetablePrepLabels
    {
        private GameObject root;
        private readonly Text[] labels = new Text[4];
        internal void Apply(PotatoKitchen kitchen)
        {
            var game = kitchen != null ? kitchen.PilotGame as VegetablePrepGame : null;
            var v = game?.Preparation.Vegetable;
            bool visible = v != null && (v.DetailedDice || v.Zucchini) && game.Action != "wash" && game.Action != "weigh" && kitchen.PilotMode != "Result";
            if (!visible) { if (root != null) root.SetActive(false); return; }
            if (root == null)
            {
                RawImage art = null;
                foreach (var raw in kitchen.GetComponentsInChildren<RawImage>(true))
                    if (raw.texture != null && raw.texture.name == "Kitchen art") { art = raw; break; }
                if (art == null) return;
                var existing = kitchen.GetComponentInChildren<Text>(true);
                root = new GameObject("Preparation image labels", typeof(RectTransform));
                var rt = (RectTransform)root.transform; rt.SetParent(art.transform, false);
                rt.anchorMin = Vector2.zero; rt.anchorMax = Vector2.one; rt.offsetMin = rt.offsetMax = Vector2.zero;
                for (int i = 0; i < labels.Length; i++)
                {
                    var go = new GameObject("Preparation label " + i, typeof(RectTransform), typeof(CanvasRenderer), typeof(Text), typeof(Outline));
                    var text = go.GetComponent<Text>(); var rect = (RectTransform)go.transform;
                    rect.SetParent(rt, false); rect.anchorMin = rect.anchorMax = rect.pivot = new Vector2(0, 1);
                    text.font = existing.font; text.fontSize = 17; text.fontStyle = FontStyle.Bold; text.color = new Color32(255, 239, 201, 255);
                    text.raycastTarget = false; text.horizontalOverflow = HorizontalWrapMode.Wrap; text.verticalOverflow = VerticalWrapMode.Truncate;
                    var outline = go.GetComponent<Outline>(); outline.effectColor = new Color32(42, 23, 25, 255); outline.effectDistance = new Vector2(1, -1);
                    labels[i] = text;
                }
            }
            root.SetActive(true);
            string action = game.Action;
            if (v.DetailedDice)
            {
                Set(0, v.V("halve") >= 1 ? "남은 반쪽 (보관)" : "", 18, 76, 57);
                Set(1, v.V("halve") >= 1 ? "이번에 쓸 반쪽" : "양파 " + v.Amount + " 준비", 18, 55, 78);
                Set(2, action == "rotate" ? "뿌리: 왼쪽 → 위쪽" : v.V("rotate") >= 1 ? "뿌리 ↑ · 평평한 면은 아래" : "뿌리 ← · 끝 5mm는 남겨요", 18, 64, 80);
                Set(3, action == "cut" ? "① 길이 방향 = 화면의 가로 · 뿌리 앞에서 멈추기" : action == "rotate" || action == "grip" ? "② 칼을 내려놓고 90° 돌린 뒤 다시 잡기" : action == "cross" ? "③ 첫 칼집을 가로질러 자르면 작은 네모가 돼요" : "", 63, 155, 155);
            }
            else
            {
                Set(0, v.V("portion") >= 1 ? "남은 2/3개" : "", 18, 82, 56);
                Set(1, v.V("portion") >= 1 ? "쓸 1/3개 (손질 확대)" : "껍질째 씻은 애호박", 18, 55, 80);
                Set(2, v.V("nextHalf") >= 1 ? "남은 반쪽도 같은 순서로" : action == "rotate" ? "막대를 90° 돌려요" : "판 → 막대 → 작은 네모", 18, 64, 80);
                Set(3, "실제 간격은 5mm · 게임은 대표 칼질", 66, 155, 148);
            }
        }
        private void Set(int index, string text, float x, float y, float width)
        {
            labels[index].text = text;
            var rect = labels[index].rectTransform; rect.anchoredPosition = new Vector2(x * 4, -y * 4); rect.sizeDelta = new Vector2(width * 4, 26);
        }
    }
}
