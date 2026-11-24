using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace FantasyClinaryArk
{
    /// <summary>
    /// The business-day panels over the shop: today's outlook, business prep (batch cooking), the sales run,
    /// the ledger and the recipe notebook. Parchment panels with the art from Resources/Business: weather
    /// icons, dish pictures, the shop at work (sales run) and in the evening (ledger).
    /// Everything is laid out in the 1672 × 941 art space, like OpeningDay.
    /// The outlook and the ledger are pages of Harts's business notebook (BusinessDesk.Notebook.cs).
    /// </summary>
    public sealed partial class BusinessDesk : MonoBehaviour
    {
        private const float ArtWidth = 1672, ArtHeight = 941;
        private const float Scale = 1280f / ArtWidth;
        private const float RunSeconds = 3.2f;
        private const float BarLeft = 440, BarRight = 1232;

        private static readonly Color Ink = new Color32(59, 38, 26, 255);
        private static readonly Color InkSoft = new Color32(112, 82, 60, 255);
        private static readonly Color Cream = new Color32(255, 240, 212, 255);
        private static readonly Color WoodDark = new Color32(52, 32, 20, 255);
        private static readonly Color WoodEdge = new Color32(150, 98, 54, 255);
        private static readonly Color Wood = new Color32(110, 70, 40, 255);
        private static readonly Color Parchment = new Color32(243, 230, 202, 255);
        private static readonly Color ParchmentLine = new Color32(196, 160, 116, 255);
        private static readonly Color Green = new Color32(86, 110, 52, 255);
        private static readonly Color GreenEdge = new Color32(214, 176, 82, 255);
        private static readonly Color Red = new Color32(168, 66, 48, 255);
        private static readonly Color Muted = new Color32(150, 128, 104, 255);

        private Font headingFont;
        private Font bodyFont;
        private Action changed;
        private Action<string, Action> dayCard;
        private Action<string, Action> playStory;

        private RectTransform outlook, prep, run, ledger, notebook;
        private RectTransform outlookRows, prepRows, ledgerRows, notebookRows;
        private Button outlookOk, prepPrimary, prepClose, ledgerPrimary, ledgerClose, notebookClose;
        private Button doneTab, waitingTab;
        private Text prepMessage, runTitle, runGuests, runSold, notebookMessage;
        private RectTransform runBar, runBarBack;
        private Text runHint;
        private Button runBack, runOpen;
        /// <summary>The run screen before the doors open: nothing is sold yet and prep is one press away.</summary>
        private bool runReady;
        private bool showWaiting;
        private Coroutine running;
        private readonly int[] plan = new int[Business.Menus.Length];
        private readonly Dictionary<string, Texture2D> art = new Dictionary<string, Texture2D>();

        public bool IsShowing => Active(outlook) || Active(prep) || Active(run) || Active(ledger) || Active(notebook);
        public bool ShowingOutlook => Active(outlook);
        public bool ShowingPrep => Active(prep);
        // For the tutorial: the outlook's 「확인」 and how many servings are planned (the prep parts are in
        // BusinessDesk.Prep.cs).
        internal RectTransform OutlookOk => (RectTransform)outlookOk.transform;
        internal int Planned
        {
            get
            {
                int total = 0;
                foreach (int count in plan)
                    total += count;
                return total;
            }
        }

        /// <param name="onChanged">Called when the day's state changes, so the shop and map can refresh.</param>
        /// <param name="showDayCard">Shows a full-screen day card (title, on finished).</param>
        public void Setup(Font heading, Font body, Action onChanged, Action<string, Action> showDayCard)
        {
            headingFont = heading;
            bodyFont = body;
            changed = onChanged;
            dayCard = showDayCard;
            var root = (RectTransform)transform;
            outlook = BuildOutlook(root);
            prep = BuildPrep(root);
            ledger = BuildLedger(root);
            notebook = BuildNotebook(root);
            run = BuildRun(root);
        }

        /// <summary>Lets the desk play a story after a day's closing (story id, on finished).</summary>
        public void UseStory(Action<string, Action> story) => playStory = story;

        // ------------------------------------------------------------------ entry points

        /// <summary>The painted "가게 오픈" button: prep before cooking, then opening, then the ledger.</summary>
        public void OpenCounter()
        {
            if (Business.Current == Business.Phase.Sold)
                ShowLedger();
            else
                ShowPrep();
        }

        public void ShowOutlookIfNew()
        {
            if (Business.IsOpen && !Business.OutlookSeen)
                ShowOutlook();
        }

        public void ShowOutlook()
        {
            CloseAll();
            Business.MarkOutlookSeen();
            RefreshOutlook();
            outlook.gameObject.SetActive(true);
            Focus(outlookOk);
        }

        public void ShowNotebook()
        {
            CloseAll();
            // Open on the research list while something waits there.
            showWaiting = Business.Waiting().Count > 0;
            notebookMessage.text = "";
            RefreshNotebook();
            notebook.gameObject.SetActive(true);
            Focus(notebookClose);
        }

        public void CloseAll()
        {
            if (running != null)
                return;
            foreach (RectTransform panel in new[] { outlook, prep, run, ledger, notebook })
                if (panel != null)
                    panel.gameObject.SetActive(false);
        }

        /// <summary>Escape / B: closes the open panel, or skips the sales run. False when nothing was open.</summary>
        public bool Back()
        {
            if (Active(run))
            {
                if (runReady)
                    BackToPrep();
                else
                    FinishRun();
                return true;
            }

            if (!IsShowing)
                return false;
            // In prep, back from one menu's page goes to the menu list first.
            if (Active(prep) && prepMenu >= 0)
            {
                ShowPrepList();
                return true;
            }

            CloseAll();
            changed?.Invoke();
            return true;
        }

        // ------------------------------------------------------------------ STEP 01 outlook

        private RectTransform BuildOutlook(RectTransform root)
        {
            RectTransform modal = Modal(root, "Outlook", null, OutlookTab);
            outlookRows = Place(modal, "Rows", 0, 0, ArtWidth, ArtHeight);
            outlookOk = AddButton(modal, "Ok", 1214, 808, 1398, 858, Green, "확인", Cream, 26);
            outlookOk.onClick.AddListener(() => Back());
            Embolden(outlookOk);
            return modal;
        }

        private static Color DemandColor(string word) =>
            word == "매우 높음" ? Red : word == "높음" ? new Color32(176, 112, 40, 255) : word == "보통" ? InkSoft : Muted;

        // ------------------------------------------------------------------ STEP 04 sales run

        private RectTransform BuildRun(RectTransform root)
        {
            RectTransform modal = Place(root, "Sales Run", 0, 0, ArtWidth, ArtHeight);
            // The whole screen is the shop at work and skips the run when pressed.
            Picture(modal, "Business/ShopAtWork", 0, 0, ArtWidth, ArtHeight).raycastTarget = true;
            Button skip = modal.gameObject.AddComponent<Button>();
            skip.transition = Selectable.Transition.None;
            skip.onClick.AddListener(() =>
            {
                if (!runReady)
                    FinishRun();
            });
            // A low strip, so the guests and Harts stay in view.
            Panel(modal, 400, 800, 1272, 936);
            runTitle = Label(modal, "", 440, 814, 700, 860, headingFont, 34, Ink);
            runGuests = Label(modal, "", 700, 814, 1232, 860, headingFont, 28, Ink, TextAnchor.MiddleRight);
            runSold = Label(modal, "", 440, 860, 960, 892, bodyFont, 22, InkSoft);
            runHint = Label(modal, "누르면 건너뛰기", 960, 860, 1232, 892, bodyFont, 20, Muted, TextAnchor.MiddleRight);
            runBarBack = (RectTransform)AddSurface(modal, "Bar back", BarLeft, 900, BarRight, 914, ParchmentLine).transform;
            runBar = (RectTransform)AddSurface(modal, "Bar", BarLeft, 900, BarLeft, 914, Green).transform;

            // Before the doors open: back to prep, or open for the day.
            runBack = AddButton(modal, "Back To Prep", 832, 822, 1022, 880, Wood, "준비로 돌아가기", Cream, 24);
            runBack.onClick.AddListener(BackToPrep);
            runOpen = AddButton(modal, "Open Doors", 1036, 822, 1232, 880, Green, "영업 개시", Cream, 26);
            runOpen.onClick.AddListener(OpenDoors);
            Embolden(runBack);
            Embolden(runOpen);
            modal.gameObject.SetActive(false);
            return modal;
        }

        /// <summary>
        /// 「영업 시작」 first shows the shop ready to open, with nothing sold yet: a mistaken press can still go back
        /// to prep. 「영업 개시」 then opens the doors.
        /// </summary>
        private void StartRun()
        {
            CloseAll();
            runReady = true;
            int made = 0;
            for (int m = 0; m < Business.Menus.Length; m++)
                made += Business.Made(m);
            Business.Outlook today = Business.Today;
            runTitle.text = "개점 준비 완료";
            runSold.text = $"오늘 만든 음식 {made}인분\n예상 손님 {today.Low}~{today.High}명";
            SetRunReady(true);
            run.gameObject.SetActive(true);
            run.SetAsLastSibling();
            Focus(runOpen);
        }

        private void SetRunReady(bool ready)
        {
            runReady = ready;
            runBack.gameObject.SetActive(ready);
            runOpen.gameObject.SetActive(ready);
            runGuests.gameObject.SetActive(!ready);
            runHint.gameObject.SetActive(!ready);
            runBarBack.gameObject.SetActive(!ready);
            runBar.gameObject.SetActive(!ready);
            // Ready, the line stops short of the two buttons and takes two rows (the bar is hidden below it);
            // running, it is one row beside 「누르면 건너뛰기」.
            if (ready)
                SetArtRect((RectTransform)runSold.transform, 440, 858, 816, 928);
            else
                SetArtRect((RectTransform)runSold.transform, 440, 860, 960, 892);
        }

        /// <summary>Moves a rect to an area of the art, given in art pixels from the top left.</summary>
        private static void SetArtRect(RectTransform rect, float x0, float y0, float x1, float y1)
        {
            rect.anchorMin = new Vector2(x0 / ArtWidth, 1 - y1 / ArtHeight);
            rect.anchorMax = new Vector2(x1 / ArtWidth, 1 - y0 / ArtHeight);
            rect.offsetMin = rect.offsetMax = Vector2.zero;
        }

        private void BackToPrep()
        {
            if (!runReady)
                return;
            runReady = false;
            run.gameObject.SetActive(false);
            ShowPrep();
        }

        private void OpenDoors()
        {
            if (!runReady)
                return;
            // The sale is settled first; the run only plays it back, so skipping or quitting changes nothing.
            Business.Report report = Business.Sell();
            changed?.Invoke();
            SetRunReady(false);
            SetBar(0);
            Focus(run.GetComponent<Button>());
            running = StartCoroutine(Run(report));
        }

        private IEnumerator Run(Business.Report report)
        {
            runTitle.text = "영업 중…";
            int served = report.Sold;
            for (float t = 0; t < RunSeconds; t += Time.unscaledDeltaTime)
            {
                float k = Mathf.Clamp01(t / RunSeconds);
                runGuests.text = $"손님 {Mathf.RoundToInt(report.visitors * k)} / {report.visitors}명";
                runSold.text = $"판매 {Mathf.RoundToInt(served * k)}그릇 · 매출 {Mathf.RoundToInt(report.revenue * k)} G";
                SetBar(k);
                yield return null;
            }

            running = null;
            FinishRun();
        }

        private void SetBar(float k)
        {
            float x1 = BarLeft + (BarRight - BarLeft) * k;
            runBar.anchorMax = new Vector2(x1 / ArtWidth, runBar.anchorMax.y);
        }

        private void FinishRun()
        {
            if (running != null)
                StopCoroutine(running);
            running = null;
            run.gameObject.SetActive(false);
            ShowLedger();
        }

        // ------------------------------------------------------------------ STEP 05 ledger, STEP 06 closing

        private RectTransform BuildLedger(RectTransform root)
        {
            RectTransform modal = Modal(root, "Ledger", "Business/ShopEvening", LedgerTab);
            ledgerRows = Place(modal, "Rows", 0, 0, ArtWidth, ArtHeight);
            ledgerClose = AddButton(modal, "Close", 1012, 808, 1196, 858, Wood, "닫기", Cream, 26);
            ledgerClose.onClick.AddListener(() => Back());
            ledgerPrimary = AddButton(modal, "Close Day", 1214, 808, 1398, 858, Green, "가게 문 닫기", Cream, 26);
            ledgerPrimary.onClick.AddListener(CloseDay);
            Embolden(ledgerClose);
            Embolden(ledgerPrimary);
            return modal;
        }

        private void ShowLedger()
        {
            CloseAll();
            Business.Report report = Business.TodayReport;
            if (report == null)
                return;
            RefreshLedger(report);
            ledger.gameObject.SetActive(true);
            Focus(ledgerPrimary);
        }

        private void CloseDay()
        {
            Business.CloseDay();
            for (int m = 0; m < plan.Length; m++)
                plan[m] = 0;
            CloseAll();
            string title = Business.DayTitle(Business.Day);
            Action card = () =>
            {
                if (dayCard != null)
                    dayCard(title, () => changed?.Invoke());
                else
                    changed?.Invoke();
            };

            // Some closings have a story (개업 3일차: 던's visit); it plays before the next day's card.
            string story = Business.PendingStory;
            if (story.Length > 0 && playStory != null)
                playStory(story, card);
            else
                card();
        }

        // ------------------------------------------------------------------ recipe notebook

        private RectTransform BuildNotebook(RectTransform root)
        {
            RectTransform modal = Modal(root, "Recipe Notebook");
            Label(modal, "요리 수첩", 300, 92, 900, 152, headingFont, 44, Ink);
            doneTab = AddButton(modal, "Done Tab", 300, 168, 500, 214, Green, "연구 완료", Cream, 23);
            doneTab.onClick.AddListener(() => SetTab(false));
            waitingTab = AddButton(modal, "Waiting Tab", 512, 168, 712, 214, Wood, "연구 대기", Cream, 23);
            waitingTab.onClick.AddListener(() => SetTab(true));
            Rule(modal, 300, 226, 1372);
            notebookRows = Place(modal, "Rows", 0, 0, ArtWidth, ArtHeight);
            notebookMessage = Label(modal, "", 300, 792, 1160, 846, bodyFont, 22, InkSoft);
            notebookClose = AddButton(modal, "Close", 1180, 792, 1372, 846, Wood, "닫기", Cream, 26);
            notebookClose.onClick.AddListener(() => Back());
            return modal;
        }

        private void SetTab(bool waiting)
        {
            showWaiting = waiting;
            notebookMessage.text = "";
            RefreshNotebook();
        }

        private void RefreshNotebook()
        {
            Clear(notebookRows);
            Tint(doneTab, showWaiting ? Wood : Green);
            Tint(waitingTab, showWaiting ? Green : Wood);
            int waiting = Business.Waiting().Count;
            SetLabel(waitingTab, waiting > 0 ? $"연구 대기 {waiting}" : "연구 대기");
            if (showWaiting)
                RefreshWaiting();
            else
                RefreshLearned();
        }

        private void RefreshLearned()
        {
            const float Top = 244, Bottom = 780;
            float pitch = Mathf.Min(142, (Bottom - Top) / Mathf.Max(1, UnlockedCount()));
            bool compact = pitch < 120;
            float y = Top;
            foreach (Business.Menu menu in Business.Menus)
            {
                if (!Business.IsUnlocked(menu))
                    continue;
                float pic = compact ? pitch - 12 : 110;
                Picture(notebookRows, menu.Art, 300, y + 4, 300 + pic, y + 4 + pic);
                float x = 300 + pic + 14;
                float nameBottom = y + (compact ? 36 : 46);
                Label(notebookRows, menu.Name, x, y, 760, nameBottom, headingFont, compact ? 26 : 32, Ink);
                Label(notebookRows, $"판매가 {menu.Price} G · 오늘 원가 약 {Business.ServingCost(menu):0.#} G", 760, y, 1372,
                    nameBottom, bodyFont, compact ? 21 : 24, Ink, TextAnchor.MiddleRight);

                string uses = "1인분 재료 · " + UsesText(menu);
                var tastes = new List<string>();
                foreach (Business.Taste taste in menu.Tastes)
                    tastes.Add(Business.TasteName(taste));
                string feature = "특징 · " + string.Join(", ", tastes);
                if (compact)
                {
                    Label(notebookRows, uses + "   " + feature, x, y + 36, 1372, y + pitch - 10, bodyFont, 19, InkSoft);
                }
                else
                {
                    Label(notebookRows, uses, x, y + 48, 1372, y + 82, bodyFont, 21, InkSoft);
                    Label(notebookRows, feature, x, y + 82, 1372, y + 116, bodyFont, 21, InkSoft);
                }

                Rule(notebookRows, 300, y + pitch - 6, 1372);
                y += pitch;
            }
        }

        private void RefreshWaiting()
        {
            List<Business.Menu> waiting = Business.Waiting();
            if (waiting.Count == 0)
            {
                Label(notebookRows, "아직 새로 발견한 레시피가 없어요.", 300, 250, 1372, 300, headingFont, 30, Ink);
                Label(notebookRows,
                    "시장에서 레시피를 사거나, 길드에서 이야기를 듣거나, 가게를 찾아온 모험가 덕분에 기억이 떠오르면 여기에 올라와요. " +
                    "시장 가게마다 단골이 되면 특별한 물건이나 레시피를 보여 주기도 해요.",
                    300, 304, 1372, 400, bodyFont, 23, InkSoft, TextAnchor.UpperLeft);
                Focus(notebookClose);
                return;
            }

            const float Top = 244, Bottom = 780;
            float pitch = Mathf.Min(176, (Bottom - Top) / waiting.Count);
            float y = Top;
            Button first = null;
            foreach (Business.Menu menu in waiting)
            {
                Picture(notebookRows, menu.Art, 300, y + 4, 404, y + 108);
                Label(notebookRows, menu.Name, 418, y, 900, y + 40, headingFont, 30, Ink);
                Label(notebookRows, Business.WaitingSource(menu), 900, y, 1372, y + 40, bodyFont, 20, InkSoft,
                    TextAnchor.MiddleRight);
                Label(notebookRows, Business.RecipeNote(menu), 418, y + 40, 1372, y + 72, bodyFont, 21, Ink);

                bool ready = Business.CanResearch(menu, out string why);
                string needs = "연구 재료 · " + UsesText(menu) + "  ·  도구 · " + ToolsText(menu);
                Label(notebookRows, ready ? needs : why, 418, y + 76, 1160, y + 112, bodyFont, 20, ready ? InkSoft : Red);
                Business.Menu target = menu;
                Button research = AddButton(notebookRows, "Research", 1180, y + 70, 1372, y + 116,
                    ready ? Green : Wood, "연구하기", Cream, 23);
                research.interactable = ready;
                research.onClick.AddListener(() => Research(target));
                if (ready && first == null)
                    first = research;
                Rule(notebookRows, 300, y + pitch - 8, 1372);
                y += pitch;
            }

            Focus(first != null ? first : notebookClose);
        }

        /// <summary>
        /// Researches a bought recipe: one trial serving is cooked and the dish becomes a menu.
        /// A cooking minigame for bought recipes can hook in here later; for now it completes at the base score.
        /// </summary>
        private void Research(Business.Menu menu)
        {
            if (!Business.Research(menu, out string reason))
            {
                notebookMessage.text = reason;
                notebookMessage.color = Red;
                return;
            }

            notebookMessage.text = $"{menu.Name} 연구 완료! 이제 영업 준비에서 판매 메뉴로 고를 수 있어요.";
            notebookMessage.color = Green;
            RefreshNotebook();
            changed?.Invoke();
        }

        /// <summary>"감자 1개, 다진 고기, 소고기 2회분": whole items with a count, bulk items by name.</summary>
        private static string UsesText(Business.Menu menu)
        {
            var uses = new List<string>();
            foreach (Business.Use use in menu.Uses)
            {
                Pantry.Item item = Pantry.Find(use.Id);
                if (Pantry.UsesPer(item) == 1)
                    uses.Add($"{item.Name} {use.Amount}개");
                else if (use.Amount > 1)
                    uses.Add($"{item.Name} {use.Amount}회분");
                else
                    uses.Add(item.Name);
            }

            return string.Join(", ", uses);
        }

        private static string ToolsText(Business.Menu menu)
        {
            var tools = new List<string>();
            foreach (int s in menu.Stations)
                tools.Add(Business.ToolName(Business.Stations[s]));
            return string.Join(", ", tools);
        }

        // ------------------------------------------------------------------ pieces

        /// <param name="tab">A notebook tab (OutlookTab, LedgerTab) draws the panel as the open notebook.</param>
        private RectTransform Modal(RectTransform root, string name, string backdrop = null, int tab = -1)
        {
            RectTransform modal = Place(root, name, 0, 0, ArtWidth, ArtHeight);
            if (backdrop == null)
            {
                Fill(modal, new Color(0.06f, 0.03f, 0.02f, 0.6f)).raycastTarget = true;
            }
            else
            {
                Picture(modal, backdrop, 0, 0, ArtWidth, ArtHeight).raycastTarget = true;
                AddSurface(modal, "Shade", 0, 0, ArtWidth, ArtHeight, new Color(0.06f, 0.03f, 0.02f, 0.35f));
            }

            if (tab >= 0)
                Notebook(modal, tab);
            else
                Panel(modal, 250, 64, 1422, 876);
            modal.gameObject.SetActive(false);
            return modal;
        }

        private static void Panel(RectTransform parent, float x0, float y0, float x1, float y1)
        {
            RectTransform panel = Place(parent, "Panel", x0, y0, x1, y1);
            Fill(panel, WoodDark);
            Image wood = Inset(panel, 4, WoodEdge);
            Image paper = Inset((RectTransform)wood.transform, 6, Parchment);
            Inset((RectTransform)paper.transform, 8, Parchment).gameObject.AddComponent<Outline>().effectColor =
                ParchmentLine;
        }

        /// <summary>A picture from Resources (path without ".png"), stretched to the box.</summary>
        private RawImage Picture(RectTransform parent, string resource, float x0, float y0, float x1, float y1)
        {
            if (!art.TryGetValue(resource, out Texture2D texture))
            {
                texture = Resources.Load<Texture2D>(resource);
                if (texture == null)
                    Debug.LogWarning($"Missing Resources/{resource}.png", this);
                art[resource] = texture;
            }

            RawImage image = Place(parent, "Picture", x0, y0, x1, y1).gameObject.AddComponent<RawImage>();
            image.texture = texture;
            image.raycastTarget = false;
            if (texture == null)
                image.color = Color.clear;
            return image;
        }

        private static void Rule(RectTransform parent, float x0, float y, float x1)
        {
            AddSurface(parent, "Rule", x0, y, x1, y + 2, ParchmentLine);
        }

        private Button AddButton(RectTransform parent, string name, float x0, float y0, float x1, float y1, Color face,
            string label, Color labelColor, int size)
        {
            RectTransform rect = Place(parent, name, x0, y0, x1, y1);
            Image edge = rect.gameObject.AddComponent<Image>();
            edge.color = face == Green ? GreenEdge : WoodEdge;
            Image inner = Inset(rect, 2, Color.white);
            inner.raycastTarget = false;
            Button button = rect.gameObject.AddComponent<Button>();
            button.targetGraphic = inner;
            Tint(button, face);
            AddText(Stretch((RectTransform)inner.transform, "Label"), label, bodyFont, Px(size), labelColor,
                TextAnchor.MiddleCenter);
            return button;
        }

        private static void Tint(Button button, Color face)
        {
            ColorBlock colors = button.colors;
            colors.normalColor = face;
            colors.highlightedColor = Color.Lerp(face, Color.white, 0.18f);
            colors.selectedColor = Color.Lerp(face, Color.white, 0.18f);
            colors.pressedColor = Color.Lerp(face, Color.black, 0.2f);
            colors.disabledColor = Color.Lerp(face, Parchment, 0.6f);
            colors.fadeDuration = 0.08f;
            button.colors = colors;
        }

        private static void SetLabel(Button button, string value)
        {
            Text label = button.GetComponentInChildren<Text>(true);
            if (label != null)
                label.text = value;
        }

        private Text Label(RectTransform parent, string value, float x0, float y0, float x1, float y1, Font font,
            int artSize, Color color, TextAnchor alignment = TextAnchor.MiddleLeft)
        {
            return AddText(Place(parent, "Text", x0, y0, x1, y1), value, font, Px(artSize), color, alignment);
        }

        private static Text AddText(RectTransform rect, string value, Font font, int size, Color color,
            TextAnchor alignment)
        {
            Text label = rect.gameObject.AddComponent<Text>();
            label.font = font;
            label.fontSize = size;
            label.resizeTextForBestFit = true;
            label.resizeTextMinSize = 1;
            label.resizeTextMaxSize = size;
            label.color = color;
            label.alignment = alignment;
            label.supportRichText = false;
            label.raycastTarget = false;
            label.text = value;
            return label;
        }

        private static int Px(float artPixels) => Mathf.RoundToInt(artPixels * Scale);

        private static RectTransform Place(RectTransform parent, string name, float x0, float y0, float x1, float y1)
        {
            var child = (RectTransform)new GameObject(name, typeof(RectTransform)).transform;
            child.SetParent(parent, false);
            child.anchorMin = new Vector2(x0 / ArtWidth, 1 - y1 / ArtHeight);
            child.anchorMax = new Vector2(x1 / ArtWidth, 1 - y0 / ArtHeight);
            child.offsetMin = Vector2.zero;
            child.offsetMax = Vector2.zero;
            return child;
        }

        private static Image Fill(RectTransform rect, Color color)
        {
            Image image = rect.gameObject.AddComponent<Image>();
            image.color = color;
            image.raycastTarget = false;
            return image;
        }

        private static Image Inset(RectTransform parent, float border, Color color)
        {
            RectTransform child = Stretch(parent, "Inset");
            child.offsetMin = Vector2.one * border * Scale;
            child.offsetMax = -Vector2.one * border * Scale;
            return Fill(child, color);
        }

        private static RectTransform Stretch(RectTransform parent, string name)
        {
            var child = (RectTransform)new GameObject(name, typeof(RectTransform)).transform;
            child.SetParent(parent, false);
            child.anchorMin = Vector2.zero;
            child.anchorMax = Vector2.one;
            child.offsetMin = Vector2.zero;
            child.offsetMax = Vector2.zero;
            return child;
        }

        private static Image AddSurface(RectTransform parent, string name, float x0, float y0, float x1, float y1,
            Color color)
        {
            return Fill(Place(parent, name, x0, y0, x1, y1), color);
        }

        private static void Clear(RectTransform rows)
        {
            for (int i = rows.childCount - 1; i >= 0; i--)
            {
                // Detach first: Destroy waits for the end of the frame and the rows are rebuilt right away.
                GameObject child = rows.GetChild(i).gameObject;
                child.transform.SetParent(null, false);
                Destroy(child);
            }
        }

        private static bool Active(RectTransform panel) => panel != null && panel.gameObject.activeSelf;

        private static void Focus(Selectable item)
        {
            EventSystem eventSystem = EventSystem.current;
            if (eventSystem == null || item == null)
                return;
            if (eventSystem.currentSelectedGameObject == item.gameObject)
                eventSystem.SetSelectedGameObject(null);
            eventSystem.SetSelectedGameObject(item.gameObject);
        }
    }
}
