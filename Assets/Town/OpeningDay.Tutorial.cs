using System.Text.RegularExpressions;
using UnityEngine;
using UnityEngine.UI;

namespace FantasyClinaryArk
{
    /// <summary>
    /// The opening tutorial, from the day before opening to the first day's cooking:
    /// the shop's two buttons, the errand to buy potatoes at the produce stall, the way home,
    /// finishing the eve, then the first day's outlook and business prep.
    /// The guide reads the game's state every few frames. Like a spotlight, it darkens the screen except the thing
    /// to press, marks it with gold corner brackets and a bobbing arrow, and puts Harts's line in a callout beside it,
    /// with the key words in gold. It can be skipped at any time.
    /// </summary>
    public sealed partial class OpeningDay
    {
        private const string TutorialKey = "Tutorial.Opening";
        private const int TutorialOff = 0, ExplainOpen = 1, ExplainMap = 2, Errands = 3, TutorialDone = 4;
        private const float GuidePollSeconds = 0.15f;

        // Sizes in art pixels.
        private const float CalloutWidth = 660, CalloutHeight = 188;
        private const float HolePad = 10, ArrowGap = 70, ScreenMargin = 16;
        private const float BracketLength = 30, BracketThickness = 6;

        private static readonly Color FrameColor = new Color32(255, 214, 96, 255);
        private static readonly Color DimColor = new Color32(10, 6, 16, 190);
        private static readonly Color CalloutFace = new Color32(40, 24, 18, 248);
        private const string KeywordColor = "#FFD45E";

        // Where the callout sits when the step has no spotlight, in art pixels (x0, y0, x1, y1).
        private static readonly float[] StreetBox = { 340, 12, 1400, 140 };
        private static readonly float[] WindowBox = { 828, 100, 1540, 230 };
        private static readonly float[] PanelBox = { 260, 4, 1412, 64 };
        private static readonly float[] FallbackBox = { 506, 737, 1166, 925 };

        private RectTransform guide;
        private readonly Image[] guideDim = new Image[4];
        private RectTransform guideBox;
        private CanvasGroup guideBoxGroup;
        private Text guideName;
        private Text guideText;
        private Button guideNext;
        private Button guideSkip;
        private RectTransform guideFrame;
        private RectTransform guideArrow;
        private Button guideProxy;
        private GuideStep guideStep;
        private string guideShown;
        private float guidePoll;
        private float guideShownAt;
        private Vector2 guideArrowDirection;
        private Vector2 guideArrowHome;

        private static int TutorialStep
        {
            get => PlayerPrefs.GetInt(TutorialKey, TutorialOff);
            set
            {
                PlayerPrefs.SetInt(TutorialKey, value);
                PlayerPrefs.Save();
            }
        }

        /// <summary>One moment of the tutorial: what Harts says, what is lit and what can be pressed.</summary>
        private sealed class GuideStep
        {
            public string Text;
            /// <summary>What the spotlight shows (their combined area); none means a plain callout.</summary>
            public RectTransform[] Targets;
            /// <summary>The button the lit area presses. Without one, clicks in the lit area reach the game itself.</summary>
            public Button Press;
            /// <summary>Clicks outside the lit area are stopped.</summary>
            public bool Block;
            /// <summary>Darkens everything but the lit area.</summary>
            public bool Dim;
            /// <summary>Shows "다음" to move on (the explanation steps); the lit area itself is not pressed.</summary>
            public bool Next;
            /// <summary>A fixed place for the callout; otherwise it sits beside the lit area.</summary>
            public float[] Box;
            public bool Speaker = true;

            public bool HasTarget => Targets != null && Targets.Length > 0;
        }

        // ------------------------------------------------------------------ what to show

        private GuideStep DecideGuide()
        {
            int step = TutorialStep;
            if (step == TutorialOff || step == TutorialDone)
                return null;

            bool marketOn = market.gameObject.activeSelf;
            bool townOn = town.gameObject.activeSelf;
            bool prepOn = prep.gameObject.activeSelf;
            bool shopOn = shop.gameObject.activeSelf && !prepOn && !desk.IsShowing && !marketOn;

            if (step == ExplainOpen || step == ExplainMap)
            {
                if (!shopOn || Business.IsOpen)
                    return null;
                if (step == ExplainOpen)
                {
                    GuideStep open = Spot("여기가 우리 가게야. 「가게 오픈」에서는 *팔 메뉴*와 *필요한 재료*를 확인하고, " +
                                          "준비가 다 되면 하루를 마칠 수 있어.", RectOf(prepButton));
                    open.Next = true;
                    return open;
                }

                GuideStep map = Spot("「지도로 돌아가기」를 누르면 도심 지도로 나가. *시장*, *길드*, *선착장*을 둘러볼 수 있지.",
                    RectOf(townButton));
                map.Next = true;
                return map;
            }

            // The day before opening: buy the potatoes, come home and finish the day.
            if (!Business.IsOpen)
            {
                Pantry.Item potato = Pantry.Find("potato");
                int left = Mathf.Max(0, potato.Need - Pantry.Count(potato));
                if (left > 0)
                {
                    if (marketOn)
                    {
                        Pantry.Shop open = market.ShopInView;
                        if (open == null)
                            return Banner(StreetBox,
                                "감자는 「농작물 가게」에서 팔아. *A/D*나 *방향키*(또는 길을 클릭)로 걸어가서, 가게 앞에서 *E*를 눌러 봐.");
                        if (open.Id != "produce")
                            return Banner(WindowBox, $"여긴 {open.Name}이야. 감자는 「농작물 가게」에서 팔아. 창을 닫고 옆 가게로 가 보자.");

                        if (!market.IsPicked("potato"))
                        {
                            RectTransform row = market.RowOf("potato");
                            if (row == null)
                                return Banner(WindowBox, "목록에서 「감자」를 골라 봐.");
                            GuideStep pick = Spot("「감자」를 눌러서 골라 봐.", row);
                            pick.Press = null;
                            return pick;
                        }

                        GuideStep buy = Spot($"*-* / *+*로 수량을 맞추고 「구매하기」! 감자 *{left}개*만 더 사면 돼.",
                            market.BuyControls);
                        buy.Press = null;
                        return buy;
                    }

                    if (townOn)
                        return Press("시장은 지도 한가운데에 있어. 「시장」을 눌러 들어가자.",
                            marketPlace.Plaque, marketPlace.Button);
                    if (prepOn)
                        return Press($"감자가 아직 *{left}개* 모자라. 「닫기」를 누르고 시장에 다녀오자.",
                            RectOf(prepClose), prepClose);
                    if (shopOn)
                        return Press("첫 영업 재료는 *감자만 빼고* 다 준비해 뒀어. 우동면, 쯔유, 대파, 소고기까지! " +
                                     $"*감자 {left}개*는 시장에서 직접 사 오자. 「지도로 돌아가기」를 눌러.",
                            RectOf(townButton), townButton);
                    return null;
                }

                if (marketOn)
                    return Banner(market.ShopInView != null ? WindowBox : StreetBox,
                        market.ShopInView != null
                            ? "감자를 다 샀어! 창을 닫고, 거리 *왼쪽 끝의 아치*로 나가서 가게로 돌아가자."
                            : "감자를 다 샀어! 거리 *왼쪽 끝의 아치*로 나가서 가게로 돌아가자.");
                if (townOn)
                    return Press("장보기 끝! 「우리 가게」로 돌아가자.", homePlace.Plaque, homePlace.Button);
                if (prepOn)
                    return Press("재료가 다 준비됐어. 「하루 마치기」를 누르면 드디어 *개업 첫날*이야!",
                        RectOf(eveFinish), eveFinish);
                if (shopOn)
                    return Press("「가게 오픈」을 눌러 첫 영업 준비가 다 됐는지 확인하자.", RectOf(prepButton), prepButton);
                return null;
            }

            // The first business day, until the food is cooked.
            if (Business.Day == 1 && Business.Current == Business.Phase.Preparation)
            {
                if (desk.ShowingOutlook)
                    return Mark(PanelBox,
                        "아침마다 *영업 전망*이 나와. 날씨와 소식을 보고 무엇을 얼마나 만들지 정하는 거야. 다 봤으면 「확인」.",
                        desk.OutlookOk);
                if (desk.ShowingPrep)
                {
                    string suggestion = SuggestionText();
                    if (desk.ShowingPrepMenu)
                    {
                        if (desk.Planned > 0)
                            return Mark(PanelBox, $"추천: *{suggestion}*. 다른 메뉴는 「다음 메뉴」, " +
                                                  "다 정했으면 「목록으로」 돌아가 「조리 확정」!", desk.PrepBack);
                        // Lit: the amount controls, and 「목록으로」 in case this dish can't be made.
                        GuideStep amount = Spot("왼쪽엔 음식 정보, 오른쪽엔 *1인분 재료*와 지금 *만들 수 있는 양*이 나와. " +
                                                $"*+ 버튼*이나 「최대로」로 수량을 정해. 오늘은 *{suggestion}* 정도면 딱 맞아.",
                            desk.PrepStepper, desk.PrepBack);
                        amount.Press = null;
                        return amount;
                    }

                    if (desk.Planned == 0)
                    {
                        GuideStep menus = Spot("*음식을 누르면* 그 메뉴의 재료와 만들 수 있는 양이 나와. 비 오는 날엔 국물과 전이 잘 나가! " +
                                               $"오늘은 *{suggestion}* 정도면 딱 맞을 거야.", desk.PrepMenus);
                        menus.Press = null;
                        return menus;
                    }

                    return Mark(PanelBox, $"추천: *{suggestion}*. 다 정했으면 「조리 확정」!", desk.PrepConfirm);
                }

                if (shopOn)
                    return Press("개업 첫날이야! 「가게 오픈」을 눌러 오늘 팔 요리를 *미리 만들어* 두자. 손님이 오면 알아서 팔려.",
                        RectOf(prepButton), prepButton);
                if (townOn)
                    return Press("가게로 돌아가 영업을 준비하자.", homePlace.Plaque, homePlace.Button);
                return null;
            }

            // Cooked (or later): the tutorial is over.
            TutorialStep = TutorialDone;
            ShowNotice("튜토리얼 끝! 「가게 오픈」을 누르면 영업이 시작돼요.");
            return null;
        }

        private static RectTransform RectOf(Component component) => (RectTransform)component.transform;

        /// <summary>Darkens all but the targets, and only they can be clicked.</summary>
        private static GuideStep Spot(string text, params RectTransform[] targets) =>
            new GuideStep { Text = text, Targets = targets, Block = true, Dim = true };

        /// <summary>A spotlight whose lit area presses the given button.</summary>
        private static GuideStep Press(string text, RectTransform target, Button press)
        {
            GuideStep step = Spot(text, target);
            step.Press = press;
            return step;
        }

        /// <summary>No darkening or blocking: a callout in a fixed place, with brackets and an arrow on the target.</summary>
        private static GuideStep Mark(float[] box, string text, RectTransform target) =>
            new GuideStep { Text = text, Targets = new[] { target }, Box = box, Speaker = false };

        private static GuideStep Banner(float[] box, string text) =>
            new GuideStep { Text = text, Box = box, Speaker = false };

        /// <summary>The first day's suggested plan in words: "감자전 8인분 · 기본 우동 10인분".</summary>
        private static string SuggestionText()
        {
            int[] plan = Business.Suggested();
            var parts = new System.Collections.Generic.List<string>();
            for (int m = 0; m < plan.Length; m++)
                if (plan[m] > 0)
                    parts.Add($"{Business.Menus[m].Name} {plan[m]}인분");
            return parts.Count > 0 ? string.Join(" · ", parts) : "감자전 몇 개";
        }

        /// <summary>「Names」 and *marked words* turn gold.</summary>
        private static string Emphasize(string text)
        {
            const string open = "<color=" + KeywordColor + ">";
            text = Regex.Replace(text, "「(.+?)」", open + "「$1」</color>");
            return Regex.Replace(text, @"\*(.+?)\*", open + "$1</color>");
        }

        // ------------------------------------------------------------------ show

        private void UpdateGuide()
        {
            if (guide == null)
                return;

            guidePoll -= Time.unscaledDeltaTime;
            if (guidePoll <= 0)
            {
                guidePoll = GuidePollSeconds;
                ApplyGuide(DecideGuide());
            }

            if (!guide.gameObject.activeSelf || guideStep == null)
                return;

            guideBoxGroup.alpha = Mathf.Clamp01((Time.unscaledTime - guideShownAt) / 0.2f);
            LayoutLit();
        }

        /// <summary>
        /// The spotlight follows its targets (they may move or scroll), the brackets breathe and the arrow bobs.
        /// While no target is showing, nothing is darkened or blocked.
        /// </summary>
        private void LayoutLit()
        {
            GuideStep step = guideStep;
            Vector2 min = default, max = default;
            bool lit = step.HasTarget && TargetBounds(step.Targets, out min, out max);
            foreach (Image dim in guideDim)
                SetActive(dim.gameObject, lit);
            SetActive(guideFrame.gameObject, lit);
            SetActive(guideArrow.gameObject, lit);
            // Over the lit area: presses the target (or nothing while explaining). Without it, clicks go through.
            SetActive(guideProxy.gameObject, lit && step.Block && (step.Press != null || step.Next));
            if (!lit)
            {
                if (step.Box == null)
                    SetBox(guideBox, FallbackBox);
                return;
            }

            min -= Vector2.one * HolePad * Scale;
            max += Vector2.one * HolePad * Scale;
            LayoutDim(min, max);
            SetLocal((RectTransform)guideProxy.transform, min, max);
            float breathe = (3 + 3 * Mathf.Sin(Time.unscaledTime * 4f)) * Scale;
            SetLocal(guideFrame, min - Vector2.one * breathe, max + Vector2.one * breathe);

            if (step.Box == null)
                SetCalloutSize();
            PlaceCallout(min, max);
            float bob = Mathf.Abs(Mathf.Sin(Time.unscaledTime * 5f)) * 10 * Scale;
            guideArrow.anchoredPosition = guideArrowHome + guideArrowDirection * bob;
        }

        private static void SetActive(GameObject item, bool on)
        {
            if (item.activeSelf != on)
                item.SetActive(on);
        }

        private void ApplyGuide(GuideStep step)
        {
            string key = null;
            if (step != null)
            {
                key = step.Text;
                if (step.HasTarget)
                    foreach (RectTransform target in step.Targets)
                        key += "|" + target.GetInstanceID();
            }

            if (key == guideShown)
                return;
            guideShown = key;
            guideStep = step;

            if (step == null)
            {
                guide.gameObject.SetActive(false);
                return;
            }

            guide.gameObject.SetActive(true);
            guide.SetAsLastSibling();
            guideShownAt = Time.unscaledTime;
            guideBoxGroup.alpha = 0;

            foreach (Image dim in guideDim)
            {
                dim.color = step.Dim ? DimColor : Color.clear;
                dim.raycastTarget = step.Block;
            }

            guideName.gameObject.SetActive(step.Speaker);
            guideNext.gameObject.SetActive(step.Next);
            guideText.text = Emphasize(step.Text);

            if (step.Box != null)
                SetBox(guideBox, step.Box);
            LayoutCallout(step);
            LayoutLit();

            if (step.Next)
                Focus(guideNext);
            else if (step.Block && step.Press != null)
                Focus(guideProxy);
        }

        /// <summary>Text and buttons inside the callout: buttons along the bottom, or on the right in a thin banner.</summary>
        private void LayoutCallout(GuideStep step)
        {
            float height = step.Box != null ? step.Box[3] - step.Box[1] : CalloutHeight;
            bool thin = height < 110;
            var textRect = (RectTransform)guideText.transform;
            float top = step.Speaker ? 46 : 12;
            if (thin)
            {
                textRect.offsetMin = new Vector2(22 * Scale, 6 * Scale);
                textRect.offsetMax = new Vector2(-(step.Next ? 270 : 140) * Scale, -top * Scale);
            }
            else
            {
                textRect.offsetMin = new Vector2(22 * Scale, 62 * Scale);
                textRect.offsetMax = new Vector2(-22 * Scale, -top * Scale);
            }

            int size = height < 80 ? 22 : 26;
            guideText.fontSize = Px(size);
            guideText.resizeTextMaxSize = Px(size);

            PinButton(guideSkip, thin, -12, 116);
            PinButton(guideNext, thin, -140, 124);
        }

        private static void PinButton(Button button, bool thin, float right, float width)
        {
            var rect = (RectTransform)button.transform;
            rect.anchorMin = rect.anchorMax = thin ? new Vector2(1, 0.5f) : new Vector2(1, 0);
            rect.pivot = thin ? new Vector2(1, 0.5f) : new Vector2(1, 0);
            rect.anchoredPosition = new Vector2(right * Scale, thin ? 0 : 12 * Scale);
            rect.sizeDelta = new Vector2(width * Scale, 42 * Scale);
        }

        private void SetCalloutSize()
        {
            guideBox.anchorMin = guideBox.anchorMax = new Vector2(0.5f, 0.5f);
            guideBox.pivot = new Vector2(0.5f, 0.5f);
            guideBox.sizeDelta = new Vector2(CalloutWidth, CalloutHeight) * Scale;
        }

        /// <summary>
        /// Puts the callout beside the lit area where it fits (below or above first, then the sides) and the arrow
        /// between them, pointing at the lit area. A callout with a fixed place only gets the arrow.
        /// </summary>
        private void PlaceCallout(Vector2 min, Vector2 max)
        {
            Rect area = guide.rect;
            float margin = ScreenMargin * Scale, gap = ArrowGap * Scale;
            Vector2 size = new Vector2(CalloutWidth, CalloutHeight) * Scale;
            Vector2 centre = (min + max) * 0.5f;
            bool upper = centre.y > area.center.y;

            if (guideStep.Box != null)
            {
                // Point down at the target from above, unless it sits at the very top.
                bool roomAbove = max.y + gap <= area.yMax - margin;
                AimArrow(centre, min, max, roomAbove ? Vector2.down : Vector2.up);
                return;
            }

            Vector2[] order = upper
                ? new[] { Vector2.down, Vector2.up, Vector2.right, Vector2.left }
                : new[] { Vector2.up, Vector2.down, Vector2.right, Vector2.left };
            foreach (Vector2 side in order)
            {
                Vector2 position;
                if (side == Vector2.down)
                    position = new Vector2(centre.x, min.y - gap - size.y * 0.5f);
                else if (side == Vector2.up)
                    position = new Vector2(centre.x, max.y + gap + size.y * 0.5f);
                else if (side == Vector2.right)
                    position = new Vector2(max.x + gap + size.x * 0.5f, centre.y);
                else
                    position = new Vector2(min.x - gap - size.x * 0.5f, centre.y);

                bool fits = side.y != 0
                    ? position.y - size.y * 0.5f >= area.yMin + margin && position.y + size.y * 0.5f <= area.yMax - margin
                    : position.x - size.x * 0.5f >= area.xMin + margin && position.x + size.x * 0.5f <= area.xMax - margin;
                if (!fits)
                    continue;

                position.x = Mathf.Clamp(position.x, area.xMin + margin + size.x * 0.5f, area.xMax - margin - size.x * 0.5f);
                position.y = Mathf.Clamp(position.y, area.yMin + margin + size.y * 0.5f, area.yMax - margin - size.y * 0.5f);
                guideBox.anchoredPosition = position - area.center;
                // The arrow sits in the gap and points back at the lit area.
                AimArrow(centre, min, max, -side);
                return;
            }

            // Nowhere beside it: along the bottom of the screen, with the arrow above the target.
            guideBox.anchoredPosition = new Vector2(0, area.yMin + margin + size.y * 0.5f - area.center.y);
            AimArrow(centre, min, max, Vector2.down);
        }

        /// <summary>Places the arrow just outside the lit area, pointing along <paramref name="pointing"/> into it.</summary>
        private void AimArrow(Vector2 centre, Vector2 min, Vector2 max, Vector2 pointing)
        {
            float gap = ArrowGap * Scale * 0.5f;
            Vector2 home;
            if (pointing == Vector2.down)
                home = new Vector2(centre.x, max.y + gap);
            else if (pointing == Vector2.up)
                home = new Vector2(centre.x, min.y - gap);
            else if (pointing == Vector2.left)
                home = new Vector2(max.x + gap, centre.y);
            else
                home = new Vector2(min.x - gap, centre.y);

            guideArrowHome = home - guide.rect.center;
            // The bob moves away from the target and back.
            guideArrowDirection = -pointing;
            // The arrow is drawn pointing down; turn it to face the target.
            float angle = pointing == Vector2.down ? 0 : pointing == Vector2.up ? 180 : pointing == Vector2.right ? 90 : -90;
            guideArrow.localRotation = Quaternion.Euler(0, 0, angle);
            guideArrow.anchoredPosition = guideArrowHome;
        }

        /// <summary>The targets' combined area in the guide's own space; false when none is showing.</summary>
        private bool TargetBounds(RectTransform[] targets, out Vector2 min, out Vector2 max)
        {
            min = new Vector2(float.MaxValue, float.MaxValue);
            max = new Vector2(float.MinValue, float.MinValue);
            bool any = false;
            var corners = new Vector3[4];
            foreach (RectTransform target in targets)
            {
                if (target == null || !target.gameObject.activeInHierarchy)
                    continue;
                target.GetWorldCorners(corners);
                Vector2 a = guide.InverseTransformPoint(corners[0]);
                Vector2 b = guide.InverseTransformPoint(corners[2]);
                min = Vector2.Min(min, Vector2.Min(a, b));
                max = Vector2.Max(max, Vector2.Max(a, b));
                any = true;
            }

            return any;
        }

        /// <summary>Four dark panels around the lit area, reaching well past the screen edges.</summary>
        private void LayoutDim(Vector2 min, Vector2 max)
        {
            Rect area = guide.rect;
            float far = Mathf.Max(area.width, area.height);
            float x0 = area.xMin - far, x1 = area.xMax + far, y0 = area.yMin - far, y1 = area.yMax + far;
            SetLocal(guideDim[0].rectTransform, new Vector2(x0, max.y), new Vector2(x1, y1));
            SetLocal(guideDim[1].rectTransform, new Vector2(x0, y0), new Vector2(x1, min.y));
            SetLocal(guideDim[2].rectTransform, new Vector2(x0, min.y), new Vector2(min.x, max.y));
            SetLocal(guideDim[3].rectTransform, new Vector2(max.x, min.y), new Vector2(x1, max.y));
        }

        /// <summary>Sets a child of the guide to cover min..max in the guide's own space.</summary>
        private void SetLocal(RectTransform rect, Vector2 min, Vector2 max)
        {
            rect.anchorMin = rect.anchorMax = new Vector2(0.5f, 0.5f);
            rect.pivot = new Vector2(0.5f, 0.5f);
            rect.anchoredPosition = (min + max) * 0.5f - guide.rect.center;
            rect.sizeDelta = Vector2.Max(max - min, Vector2.zero);
        }

        private static void SetBox(RectTransform rect, float[] box)
        {
            rect.anchorMin = new Vector2(box[0] / ArtWidth, 1 - box[3] / ArtHeight);
            rect.anchorMax = new Vector2(box[2] / ArtWidth, 1 - box[1] / ArtHeight);
            rect.offsetMin = Vector2.zero;
            rect.offsetMax = Vector2.zero;
        }

        private void GuideNext()
        {
            TutorialStep = TutorialStep == ExplainOpen ? ExplainMap : Errands;
            guidePoll = 0;
        }

        private void SkipGuide()
        {
            TutorialStep = TutorialDone;
            guidePoll = 0;
            ApplyGuide(null);
            Focus(Business.IsOpen || Pantry.MarketDone ? prepButton : townButton);
        }

        private void PressTarget()
        {
            Button press = guideStep?.Press;
            if (press != null && press.isActiveAndEnabled && press.interactable)
                press.onClick.Invoke();
            guidePoll = 0;
        }

        // ------------------------------------------------------------------ build

        private void BuildGuide(RectTransform root)
        {
            guide = Place(root, "Tutorial", 0, 0, ArtWidth, ArtHeight);

            for (int i = 0; i < guideDim.Length; i++)
                guideDim[i] = Fill(Stretch(guide, "Dim"), DimColor);

            // Gold corner brackets with a faint line between them.
            guideFrame = Place(guide, "Frame", 0, 0, 1, 1);
            var frameGroup = guideFrame.gameObject.AddComponent<CanvasGroup>();
            frameGroup.blocksRaycasts = false;
            Color faint = new Color(FrameColor.r, FrameColor.g, FrameColor.b, 0.45f);
            Edge(guideFrame, new Vector2(0, 1), new Vector2(1, 1), new Vector2(0, 2), faint);
            Edge(guideFrame, new Vector2(0, 0), new Vector2(1, 0), new Vector2(0, 2), faint);
            Edge(guideFrame, new Vector2(0, 0), new Vector2(0, 1), new Vector2(2, 0), faint);
            Edge(guideFrame, new Vector2(1, 0), new Vector2(1, 1), new Vector2(2, 0), faint);
            for (int corner = 0; corner < 4; corner++)
                Bracket(guideFrame, new Vector2(corner % 2, corner / 2));

            guideArrow = BuildArrow(guide);

            // Over the lit area: passes the click on to the target while the rest is blocked.
            RectTransform proxy = Place(guide, "Press", 0, 0, 1, 1);
            Image hit = Fill(proxy, new Color(1, 1, 1, 0));
            hit.raycastTarget = true;
            guideProxy = proxy.gameObject.AddComponent<Button>();
            guideProxy.targetGraphic = hit;
            guideProxy.transition = Selectable.Transition.None;
            guideProxy.navigation = new Navigation { mode = Navigation.Mode.None };
            guideProxy.onClick.AddListener(PressTarget);

            // The callout: a gold-edged dark card with Harts's name, the line and the buttons.
            guideBox = Place(guide, "Callout", 0, 0, 1, 1);
            guideBoxGroup = guideBox.gameObject.AddComponent<CanvasGroup>();
            Image back = Fill(guideBox, FrameColor);
            back.raycastTarget = true;
            Image face = Inset(guideBox, 3, CalloutFace);
            var faceRect = (RectTransform)face.transform;

            RectTransform nameRect = Stretch(faceRect, "Name");
            nameRect.anchorMin = new Vector2(0, 1);
            nameRect.anchorMax = new Vector2(0, 1);
            nameRect.pivot = new Vector2(0, 1);
            nameRect.anchoredPosition = new Vector2(22 * Scale, -8 * Scale);
            nameRect.sizeDelta = new Vector2(200 * Scale, 34 * Scale);
            guideName = AddText(nameRect, "하츠", headingFont, Px(26), Gold, TextAnchor.MiddleLeft);

            guideText = AddText(Stretch(faceRect, "Line"), "", bodyFont, Px(26), Cream, TextAnchor.MiddleLeft);
            guideText.horizontalOverflow = HorizontalWrapMode.Wrap;
            guideText.supportRichText = true;
            guideText.lineSpacing = 1.1f;

            guideNext = GuideButton(faceRect, "Next", "다음 ▶", Green);
            guideNext.onClick.AddListener(GuideNext);
            guideSkip = GuideButton(faceRect, "Skip", "건너뛰기", WoodEdge);
            guideSkip.onClick.AddListener(SkipGuide);

            guide.gameObject.SetActive(false);
        }

        private static void Edge(RectTransform frame, Vector2 min, Vector2 max, Vector2 size, Color color)
        {
            RectTransform edge = Stretch(frame, "Edge");
            edge.anchorMin = min;
            edge.anchorMax = max;
            edge.pivot = new Vector2(min.x == max.x ? min.x : 0.5f, min.y == max.y ? min.y : 0.5f);
            edge.sizeDelta = new Vector2(size.x * Scale, size.y * Scale);
            edge.anchoredPosition = Vector2.zero;
            Fill(edge, color);
        }

        /// <summary>An L of two gold bars in one corner of the frame (corner given as 0/1 anchors).</summary>
        private static void Bracket(RectTransform frame, Vector2 corner)
        {
            for (int bar = 0; bar < 2; bar++)
            {
                RectTransform rect = Stretch(frame, "Bracket");
                rect.anchorMin = rect.anchorMax = corner;
                rect.pivot = corner;
                rect.sizeDelta = (bar == 0
                    ? new Vector2(BracketLength, BracketThickness)
                    : new Vector2(BracketThickness, BracketLength)) * Scale;
                // Sit just outside the line so the bracket hugs the corner.
                rect.anchoredPosition = new Vector2(corner.x * 2 - 1, corner.y * 2 - 1) * 2 * Scale;
                Fill(rect, FrameColor);
            }
        }

        /// <summary>A pixel-stepped arrow pointing down, with a dark shadow, turned to face the target when shown.</summary>
        private static RectTransform BuildArrow(RectTransform parent)
        {
            RectTransform arrow = Stretch(parent, "Arrow");
            arrow.anchorMin = arrow.anchorMax = new Vector2(0.5f, 0.5f);
            arrow.pivot = new Vector2(0.5f, 0.5f);
            arrow.sizeDelta = new Vector2(48, 48) * Scale;
            var group = arrow.gameObject.AddComponent<CanvasGroup>();
            group.blocksRaycasts = false;

            const float Step = 6;
            // Shadow first, then the gold steps on top: a stem, then rows narrowing to the tip.
            for (int layer = 0; layer < 2; layer++)
            {
                Color color = layer == 0 ? new Color32(30, 16, 10, 220) : FrameColor;
                Vector2 shift = layer == 0 ? new Vector2(3, -3) : Vector2.zero;
                ArrowBar(arrow, 0, 17, 16, 14, color, shift);
                for (int row = 0; row < 5; row++)
                    ArrowBar(arrow, 0, 8 - row * Step, 44 - row * 9, Step, color, shift);
            }

            return arrow;
        }

        private static void ArrowBar(RectTransform arrow, float x, float y, float width, float height, Color color,
            Vector2 shift)
        {
            RectTransform bar = Stretch(arrow, "Step");
            bar.anchorMin = bar.anchorMax = new Vector2(0.5f, 0.5f);
            bar.pivot = new Vector2(0.5f, 0.5f);
            bar.anchoredPosition = (new Vector2(x, y) + shift) * Scale;
            bar.sizeDelta = new Vector2(width, height) * Scale;
            Fill(bar, color);
        }

        /// <summary>A small button in the callout; where it sits is set per step.</summary>
        private Button GuideButton(RectTransform box, string name, string label, Color face)
        {
            RectTransform rect = Stretch(box, name);
            Image edge = Fill(rect, face == Green ? GreenEdge : WoodEdge);
            edge.raycastTarget = true;
            Image inner = Inset(rect, 2, face);
            Button button = rect.gameObject.AddComponent<Button>();
            button.targetGraphic = inner;
            ColorBlock colors = button.colors;
            colors.highlightedColor = new Color(1.15f, 1.15f, 1.15f);
            colors.selectedColor = new Color(1.15f, 1.15f, 1.15f);
            colors.pressedColor = new Color(0.8f, 0.8f, 0.8f);
            button.colors = colors;
            AddText(Stretch(rect, "Label"), label, bodyFont, Px(20), Cream, TextAnchor.MiddleCenter);
            return button;
        }
    }
}
