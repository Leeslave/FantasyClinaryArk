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
    /// </summary>
    public sealed class BusinessDesk : MonoBehaviour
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

        private RectTransform outlook, prep, run, ledger, notebook;
        private RectTransform outlookRows, prepRows, ledgerRows, notebookRows;
        private Button outlookOk, prepPrimary, prepClose, ledgerPrimary, ledgerClose, notebookClose;
        private Button doneTab, waitingTab;
        private Text prepTitle, prepMessage, runTitle, runGuests, runSold, notebookMessage;
        private RectTransform runBar;
        private bool showWaiting;
        private Coroutine running;
        private readonly int[] plan = new int[Business.Menus.Length];
        private readonly Dictionary<string, Texture2D> art = new Dictionary<string, Texture2D>();

        public bool IsShowing => Active(outlook) || Active(prep) || Active(run) || Active(ledger) || Active(notebook);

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
                FinishRun();
                return true;
            }

            if (!IsShowing)
                return false;
            CloseAll();
            changed?.Invoke();
            return true;
        }

        // ------------------------------------------------------------------ STEP 01 outlook

        private RectTransform BuildOutlook(RectTransform root)
        {
            RectTransform modal = Modal(root, "Outlook");
            outlookRows = Place(modal, "Rows", 0, 0, ArtWidth, ArtHeight);
            outlookOk = AddButton(modal, "Ok", 1180, 792, 1372, 846, Green, "확인", Cream, 26);
            outlookOk.onClick.AddListener(() => Back());
            return modal;
        }

        private void RefreshOutlook()
        {
            Clear(outlookRows);
            Business.Outlook today = Business.Today;
            Label(outlookRows, $"{Business.DayTitle(today.Day)} · 오늘의 영업 전망", 300, 100, 1372, 160, headingFont, 42, Ink);
            Rule(outlookRows, 300, 172, 1372);

            float y = 192;
            Row(outlookRows, "요일", today.Weekday, y);
            Row(outlookRows, "날씨", "", y + 56);
            Picture(outlookRows, today.WeatherArt, 480, y + 52, 536, y + 108);
            Label(outlookRows, today.WeatherName, 546, y + 56, 860, y + 104, headingFont, 32, Ink);
            Row(outlookRows, "예상 방문객", $"{today.Low}~{today.High}명", y + 112);

            Label(outlookRows, "예상 메뉴 선호도", 900, y, 1372, y + 44, bodyFont, 24, InkSoft);
            string[] demand = Business.Demand(today.Day);
            float my = y + 50;
            // Up to three menus in one column; more go in two narrower columns.
            bool twoColumns = UnlockedCount() > 3;
            int shown = 0;
            for (int m = 0; m < Business.Menus.Length; m++)
            {
                if (!Business.IsUnlocked(Business.Menus[m]))
                    continue;
                if (twoColumns)
                {
                    float x0 = shown % 2 == 0 ? 900 : 1144, ry = my + shown / 2 * 34;
                    Picture(outlookRows, Business.Menus[m].Art, x0, ry + 2, x0 + 28, ry + 30);
                    Label(outlookRows, Business.Menus[m].Name, x0 + 32, ry, x0 + 150, ry + 32, headingFont, 20, Ink);
                    Label(outlookRows, demand[m], x0 + 150, ry, x0 + 228, ry + 32, headingFont, 19,
                        DemandColor(demand[m]), TextAnchor.MiddleRight);
                }
                else
                {
                    Picture(outlookRows, Business.Menus[m].Art, 900, my, 944, my + 44);
                    Label(outlookRows, Business.Menus[m].Name, 952, my, 1160, my + 44, headingFont, 28, Ink);
                    Label(outlookRows, demand[m], 1160, my, 1372, my + 44, headingFont, 28, DemandColor(demand[m]),
                        TextAnchor.MiddleRight);
                    my += 48;
                }

                shown++;
            }

            Rule(outlookRows, 300, 386, 1372);
            Label(outlookRows, "오늘의 도심 소식", 300, 400, 1372, 440, bodyFont, 24, InkSoft);
            var lines = new List<string> { today.WeatherLine };
            foreach (Business.News news in today.News)
                lines.Add(news.Text);
            float ny = 446;
            foreach (string line in lines)
            {
                Label(outlookRows, "·  " + line, 316, ny, 1372, ny + 42, bodyFont, 25, Ink);
                ny += 46;
            }

            Business.Report last = Business.LastReport;
            if (last != null)
            {
                Label(outlookRows,
                    $"어제 기록 · 손님 {last.visitors}명 중 {last.buyers}명 구매, 순이익 {last.Profit} G — \"{last.comment}\"",
                    300, 700, 1372, 760, bodyFont, 21, InkSoft);
            }
        }

        private void Row(RectTransform parent, string label, string value, float y)
        {
            Label(parent, label, 300, y, 480, y + 48, bodyFont, 24, InkSoft);
            Label(parent, value, 480, y, 860, y + 48, headingFont, 32, Ink);
        }

        private static Color DemandColor(string word) =>
            word == "매우 높음" ? Red : word == "높음" ? new Color32(176, 112, 40, 255) : word == "보통" ? InkSoft : Muted;

        // ------------------------------------------------------------------ STEP 03 prep

        private RectTransform BuildPrep(RectTransform root)
        {
            RectTransform modal = Modal(root, "Business Prep");
            prepTitle = Label(modal, "", 300, 92, 1060, 152, headingFont, 42, Ink);
            prepRows = Place(modal, "Rows", 0, 0, ArtWidth, ArtHeight);
            prepMessage = Label(modal, "", 300, 744, 1372, 784, bodyFont, 22, InkSoft);
            prepClose = AddButton(modal, "Close", 960, 792, 1150, 846, Wood, "닫기", Cream, 26);
            prepClose.onClick.AddListener(() => Back());
            prepPrimary = AddButton(modal, "Primary", 1180, 792, 1372, 846, Green, "조리 확정", Cream, 26);
            prepPrimary.onClick.AddListener(PrepPrimary);
            return modal;
        }

        private void ShowPrep()
        {
            CloseAll();
            bool cooked = Business.Current == Business.Phase.Cooked;
            for (int m = 0; m < plan.Length; m++)
                if (cooked)
                    plan[m] = Business.Made(m);
                else if (!Business.IsUnlocked(Business.Menus[m]))
                    plan[m] = 0;
            // The pantry may have changed since the plan was made (a trip to the market); start over if it no
            // longer fits.
            if (!cooked && !Business.CanMake(plan))
                Array.Clear(plan, 0, plan.Length);
            RefreshPrep();
            prep.gameObject.SetActive(true);
            Focus(prepPrimary);
        }

        private void RefreshPrep()
        {
            Clear(prepRows);
            bool cooked = Business.Current == Business.Phase.Cooked;
            Business.Outlook today = Business.Today;
            prepTitle.text = cooked ? "영업 준비 · 조리 완료" : "영업 준비 · 판매 메뉴와 수량";
            Label(prepRows, $"보유 {Pantry.Gold} G", 1100, 92, 1372, 152, headingFont, 32, Ink, TextAnchor.MiddleRight);
            Label(prepRows, $"{Business.DayTitle(today.Day)} · {today.Weekday} · {today.WeatherName} · 예상 방문객 {today.Low}~{today.High}명",
                300, 152, 1372, 186, bodyFont, 22, InkSoft);
            Rule(prepRows, 300, 192, 1372);

            // Menu table (left). Rows shrink when many menus are unlocked, so the cookware strip stays in view.
            float y = 202;
            Head(prepRows, "메뉴", 300, 470, y);
            Head(prepRows, "판매가", 470, 560, y, TextAnchor.MiddleRight);
            Head(prepRows, "원가", 560, 640, y, TextAnchor.MiddleRight);
            Head(prepRows, "예상 수요", 650, 770, y, TextAnchor.MiddleCenter);
            Head(prepRows, cooked ? "만든 수량" : "수량", 780, 930, y, TextAnchor.MiddleCenter);

            string[] demand = Business.Demand(today.Day);
            y += 44;
            const float ListBottom = 616;
            float pitch = Mathf.Min(64, (ListBottom - y) / Mathf.Max(1, UnlockedCount()));
            float h = pitch - 8;
            int nameSize = pitch < 60 ? 23 : 26, valueSize = pitch < 60 ? 22 : 24;
            int total = 0, sales = 0;
            float cost = 0;
            for (int m = 0; m < Business.Menus.Length; m++)
            {
                Business.Menu menu = Business.Menus[m];
                if (!Business.IsUnlocked(menu))
                    continue;
                float serving = Business.ServingCost(menu);
                Picture(prepRows, menu.Art, 300, y + 2, 300 + h - 4, y + h - 2);
                Label(prepRows, menu.Name, 358, y, 470, y + h, headingFont, nameSize, Ink);
                Label(prepRows, $"{menu.Price} G", 470, y, 560, y + h, bodyFont, valueSize, Ink, TextAnchor.MiddleRight);
                Label(prepRows, $"{serving:0.#} G", 560, y, 640, y + h, bodyFont, valueSize, InkSoft,
                    TextAnchor.MiddleRight);
                Label(prepRows, demand[m], 650, y, 770, y + h, headingFont, valueSize, DemandColor(demand[m]),
                    TextAnchor.MiddleCenter);

                string missing = MissingTool(menu);
                if (cooked)
                {
                    Label(prepRows, $"{plan[m]}인분", 780, y, 930, y + h, headingFont, 28, Ink, TextAnchor.MiddleCenter);
                }
                else if (missing != null)
                {
                    Label(prepRows, missing + " 필요", 780, y, 930, y + h, bodyFont, 19, Red, TextAnchor.MiddleCenter);
                }
                else
                {
                    int index = m;
                    float by = y + h * 0.5f;
                    AddButton(prepRows, "Less", 780, by - 20, 822, by + 20, Wood, "−", Cream, 26).onClick
                        .AddListener(() => Change(index, -1));
                    Label(prepRows, plan[m].ToString(), 826, y, 884, y + h, headingFont, 30, Ink, TextAnchor.MiddleCenter);
                    Button more = AddButton(prepRows, "More", 888, by - 20, 930, by + 20, Wood, "+", Cream, 26);
                    more.onClick.AddListener(() => Change(index, 1));
                    more.interactable = CanAdd(m);
                }

                total += plan[m];
                sales += plan[m] * menu.Price;
                cost += plan[m] * serving;
                y += pitch;
            }

            // Ingredient summary (right)
            AddSurface(prepRows, "Column rule", 952, 202, 954, ListBottom, ParchmentLine);
            float iy = 202;
            Head(prepRows, cooked ? "남은 재료" : "재료  필요 / 보유", 976, 1372, iy);
            iy += 44;
            var planned = new Dictionary<Pantry.Item, int>();
            if (!cooked)
                foreach (KeyValuePair<Pantry.Item, int> pair in Business.Needs(plan))
                    planned[pair.Key] = pair.Value;
            List<KeyValuePair<Pantry.Item, int>> all = Business.Needs(Everything());
            float ipitch = Mathf.Min(40, (ListBottom - iy) / Mathf.Max(1, all.Count));
            int isize = ipitch < 36 ? 20 : 23;
            foreach (KeyValuePair<Pantry.Item, int> pair in all)
            {
                Pantry.Item item = pair.Key;
                planned.TryGetValue(item, out int need);
                int have = Pantry.UsesLeft(item);
                bool shortage = need > have;
                Label(prepRows, item.Name, 976, iy, 1110, iy + ipitch, headingFont, isize, Ink);
                string amount = cooked ? Pantry.Amount(item, have) : $"{need} / {Pantry.Amount(item, have)}";
                Label(prepRows, amount, 1110, iy, 1300, iy + ipitch, bodyFont, isize - 2, shortage ? Red : InkSoft,
                    TextAnchor.MiddleRight);
                if (!cooked)
                    Label(prepRows, shortage ? "부족" : need > 0 ? "충분" : "", 1300, iy, 1372, iy + ipitch, bodyFont,
                        isize - 3, shortage ? Red : Green, TextAnchor.MiddleRight);
                iy += ipitch;
            }

            // Cookware strip: how much of each tool's daily limit the plan takes up, two to a row.
            Rule(prepRows, 300, ListBottom + 4, 1372);
            int cell = 0;
            for (int s = 0; s < Business.Stations.Length; s++)
            {
                Business.Station station = Business.Stations[s];
                if (!Business.HasTool(station))
                    continue;
                int load = Business.Load(plan, s), limit = Business.Limit(station);
                float x0 = cell % 2 == 0 ? 300 : 842, cy = ListBottom + 10 + cell / 2 * 38;
                Label(prepRows, Business.ToolName(station), x0, cy, x0 + 200, cy + 36, headingFont, 22, Ink);
                Label(prepRows, $"{load} / {limit}{station.Unit}", x0 + 200, cy, x0 + 350, cy + 36, bodyFont, 21,
                    load >= limit ? Red : InkSoft, TextAnchor.MiddleRight);
                Label(prepRows, Business.Upgraded(station) && station.SaveText != null ? station.SaveText : "",
                    x0 + 364, cy, x0 + 530, cy + 36, bodyFont, 18, Green);
                cell++;
            }

            Rule(prepRows, 300, 704, 1372);
            Label(prepRows, $"총 {total}인분 · 재료 원가 약 {Mathf.RoundToInt(cost)} G · 다 팔면 {sales} G",
                300, 708, 1372, 744, headingFont, 26, Ink);

            if (cooked)
            {
                prepMessage.text = "요리를 다 만들어 두었어요. 영업을 시작하면 손님 방문과 판매가 자동으로 진행돼요.";
                SetLabel(prepPrimary, "영업 시작");
            }
            else
            {
                prepMessage.text = total == 0
                    ? "+ 버튼으로 만들 수량을 정해요. 재료가 모자라면 시장에 다녀오세요."
                    : AnyToolFull()
                        ? "도구가 하루에 만들 수 있는 만큼 꽉 찼어요. 시장에서 더 좋은 도구를 사면 더 만들 수 있어요."
                        : "조리를 확정하면 재료가 빠지고 수량은 바꿀 수 없어요.";
                SetLabel(prepPrimary, "조리 확정");
            }
        }

        private void Head(RectTransform parent, string value, float x0, float x1, float y,
            TextAnchor align = TextAnchor.MiddleLeft)
        {
            Label(parent, value, x0, y, x1, y + 36, bodyFont, 21, InkSoft, align);
        }

        private int[] Everything()
        {
            var all = new int[plan.Length];
            for (int m = 0; m < all.Length; m++)
                all[m] = Business.IsUnlocked(Business.Menus[m]) ? 1 : 0;
            return all;
        }

        private bool AnyToolFull()
        {
            for (int s = 0; s < Business.Stations.Length; s++)
            {
                Business.Station station = Business.Stations[s];
                int load = Business.Load(plan, s);
                if (Business.HasTool(station) && load > 0 && load >= Business.Limit(station))
                    return true;
            }

            return false;
        }

        private static int UnlockedCount()
        {
            int count = 0;
            foreach (Business.Menu menu in Business.Menus)
                if (Business.IsUnlocked(menu))
                    count++;
            return count;
        }

        /// <summary>The name of a tool the menu needs and the shop lacks, or null.</summary>
        private static string MissingTool(Business.Menu menu)
        {
            foreach (int s in menu.Stations)
                if (!Business.HasTool(Business.Stations[s]))
                    return Business.ToolName(Business.Stations[s]);
            return null;
        }

        /// <summary>Whether the pantry and the cookware allow one more serving of a menu on top of the rest of the plan.</summary>
        private bool CanAdd(int menu)
        {
            var test = (int[])plan.Clone();
            test[menu]++;
            return Business.CanMake(test);
        }

        private void Change(int menu, int delta)
        {
            if (Business.Current != Business.Phase.Preparation)
                return;
            int next = Mathf.Max(0, plan[menu] + delta);
            if (delta > 0 && !CanAdd(menu))
                return;
            plan[menu] = next;
            GameObject selected = EventSystem.current != null ? EventSystem.current.currentSelectedGameObject : null;
            string keep = selected != null ? selected.name : null;
            RefreshPrep();
            // Keep the focus on the same kind of button of the same row after the rows are rebuilt.
            if (keep != null)
                FocusRowButton(menu, keep);
        }

        private void FocusRowButton(int menu, string name)
        {
            int row = -1;
            for (int i = 0; i < prepRows.childCount; i++)
            {
                Transform child = prepRows.GetChild(i);
                if (child.name != name)
                    continue;
                row++;
                if (RowIndex(row) == menu)
                {
                    Button button = child.GetComponent<Button>();
                    Focus(button != null && button.interactable ? button : prepPrimary);
                    return;
                }
            }
        }

        // Rows only exist for unlocked menus; map the n-th row back to its menu index.
        private static int RowIndex(int row)
        {
            for (int m = 0, seen = -1; m < Business.Menus.Length; m++)
                if (Business.IsUnlocked(Business.Menus[m]) && ++seen == row)
                    return m;
            return -1;
        }

        private void PrepPrimary()
        {
            if (Business.Current == Business.Phase.Cooked)
            {
                StartRun();
                return;
            }

            if (!Business.Cook(plan, out string reason))
            {
                prepMessage.text = reason;
                prepMessage.color = Red;
                return;
            }

            prepMessage.color = InkSoft;
            RefreshPrep();
            changed?.Invoke();
            Focus(prepPrimary);
        }

        // ------------------------------------------------------------------ STEP 04 sales run

        private RectTransform BuildRun(RectTransform root)
        {
            RectTransform modal = Place(root, "Sales Run", 0, 0, ArtWidth, ArtHeight);
            // The whole screen is the shop at work and skips the run when pressed.
            Picture(modal, "Business/ShopAtWork", 0, 0, ArtWidth, ArtHeight).raycastTarget = true;
            Button skip = modal.gameObject.AddComponent<Button>();
            skip.transition = Selectable.Transition.None;
            skip.onClick.AddListener(FinishRun);
            // A low strip, so the guests and Harts stay in view.
            Panel(modal, 400, 800, 1272, 936);
            runTitle = Label(modal, "", 440, 814, 700, 860, headingFont, 34, Ink);
            runGuests = Label(modal, "", 700, 814, 1232, 860, headingFont, 28, Ink, TextAnchor.MiddleRight);
            runSold = Label(modal, "", 440, 860, 960, 892, bodyFont, 22, InkSoft);
            Label(modal, "누르면 건너뛰기", 960, 860, 1232, 892, bodyFont, 20, Muted, TextAnchor.MiddleRight);
            AddSurface(modal, "Bar back", BarLeft, 900, BarRight, 914, ParchmentLine);
            runBar = (RectTransform)AddSurface(modal, "Bar", BarLeft, 900, BarLeft, 914, Green).transform;
            modal.gameObject.SetActive(false);
            return modal;
        }

        private void StartRun()
        {
            // The sale is settled first; the run only plays it back, so skipping or quitting changes nothing.
            Business.Report report = Business.Sell();
            changed?.Invoke();
            CloseAll();
            run.gameObject.SetActive(true);
            run.SetAsLastSibling();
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
            RectTransform modal = Modal(root, "Ledger", "Business/ShopEvening");
            ledgerRows = Place(modal, "Rows", 0, 0, ArtWidth, ArtHeight);
            ledgerClose = AddButton(modal, "Close", 900, 792, 1110, 846, Wood, "닫기", Cream, 26);
            ledgerClose.onClick.AddListener(() => Back());
            ledgerPrimary = AddButton(modal, "Close Day", 1130, 792, 1372, 846, Green, "가게 문 닫기", Cream, 26);
            ledgerPrimary.onClick.AddListener(CloseDay);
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

        private void RefreshLedger(Business.Report report)
        {
            Clear(ledgerRows);
            Label(ledgerRows, $"{Business.DayTitle(report.day)} 정산", 300, 92, 1000, 152, headingFont, 42, Ink);
            Label(ledgerRows, $"보유 {Pantry.Gold} G", 1100, 92, 1372, 152, headingFont, 32, Ink, TextAnchor.MiddleRight);
            Rule(ledgerRows, 300, 164, 1372);

            int left = report.leftSoldOut + report.leftNoMatch;
            float rate = report.Made > 0 ? report.Sold * 100f / report.Made : 0;
            var summary = new (string, string, Color)[]
            {
                ("방문객", $"{report.visitors}명", Ink),
                ("구매 손님", $"{report.buyers}명", Ink),
                ("그냥 간 손님", $"{left}명", left > 0 ? Red : Ink),
                ("", $"품절 {report.leftSoldOut}명 · 맞는 메뉴 없음 {report.leftNoMatch}명", InkSoft),
                ("매출", $"{report.revenue} G", Ink),
                ("재료비", $"{report.cost} G", Ink),
                ("순이익", $"{report.Profit} G", report.Profit >= 0 ? Green : Red),
                ("판매율", report.Made > 0 ? $"{rate:0.#}%" : "만든 음식 없음", Ink)
            };
            float y = 180;
            foreach ((string label, string value, Color color) in summary)
            {
                bool note = label.Length == 0;
                Label(ledgerRows, label, 300, y, 470, y + 40, bodyFont, 23, InkSoft);
                Label(ledgerRows, value, 470, y, 780, y + 40, note ? bodyFont : headingFont, note ? 20 : 28,
                    color);
                y += note ? 38 : 44;
            }

            AddSurface(ledgerRows, "Column rule", 800, 180, 802, 540, ParchmentLine);
            float ty = 180;
            Head(ledgerRows, "메뉴", 824, 1010, ty);
            Head(ledgerRows, "생산", 1010, 1080, ty, TextAnchor.MiddleRight);
            Head(ledgerRows, "판매", 1080, 1150, ty, TextAnchor.MiddleRight);
            Head(ledgerRows, "남음", 1150, 1220, ty, TextAnchor.MiddleRight);
            Head(ledgerRows, "없어서 못 산 손님", 1220, 1372, ty, TextAnchor.MiddleRight);
            ty += 44;
            int lineCount = 0;
            foreach (Business.Line line in report.lines)
                if (line.made > 0 || line.wanted > 0)
                    lineCount++;
            float lp = Mathf.Min(48, (530 - ty) / Mathf.Max(1, lineCount));
            foreach (Business.Line line in report.lines)
            {
                if (line.made == 0 && line.wanted == 0)
                    continue;
                int rest = line.made - line.sold;
                Business.Menu menu = Business.FindMenu(line.name);
                if (menu != null)
                    Picture(ledgerRows, menu.Art, 824, ty + 2, 864, ty + 42);
                Label(ledgerRows, line.name, 870, ty, 1010, ty + 44, headingFont, 24, Ink);
                Label(ledgerRows, line.made.ToString(), 1010, ty, 1080, ty + 44, bodyFont, 24, Ink, TextAnchor.MiddleRight);
                Label(ledgerRows, line.sold.ToString(), 1080, ty, 1150, ty + 44, bodyFont, 24, Ink, TextAnchor.MiddleRight);
                Label(ledgerRows, rest.ToString(), 1150, ty, 1220, ty + 44, bodyFont, 24, rest > 0 ? Red : Ink,
                    TextAnchor.MiddleRight);
                Label(ledgerRows, line.missed.ToString(), 1220, ty, 1372, ty + 44, bodyFont, 24,
                    line.missed > 0 ? Red : Ink, TextAnchor.MiddleRight);
                ty += lp;
            }

            Label(ledgerRows, "남은 음식은 오늘 영업이 끝나면 정리해요.", 824, ty + 6, 1372, ty + 40, bodyFont, 19, Muted);

            Rule(ledgerRows, 300, 572, 1372);
            Label(ledgerRows, "하츠의 장부", 300, 584, 1372, 624, bodyFont, 23, InkSoft);
            Label(ledgerRows, $"\"{report.comment}\"", 300, 626, 1372, 740, headingFont, 28, Ink, TextAnchor.UpperLeft);
        }

        private void CloseDay()
        {
            Business.CloseDay();
            for (int m = 0; m < plan.Length; m++)
                plan[m] = 0;
            CloseAll();
            string title = Business.DayTitle(Business.Day);
            if (dayCard != null)
                dayCard(title, () => changed?.Invoke());
            else
                changed?.Invoke();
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

        private RectTransform Modal(RectTransform root, string name, string backdrop = null)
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
