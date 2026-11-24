using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

namespace FantasyClinaryArk
{
    /// <summary>
    /// Business prep, as the 준비 page of the business notebook.
    /// The menu list shows each dish as a card (picture, demand, planned servings) with today's plan, the cookware's
    /// daily load and the totals beside it. Pressing a dish opens its own page: what one serving takes, what the
    /// pantry holds, how many servings the ingredients and the cookware allow, and the amount to cook.
    /// </summary>
    public sealed partial class BusinessDesk
    {
        private const float CardsTop = 378, CardsBottom = 856;

        /// <summary>The menu whose page is open, or -1 for the menu list.</summary>
        private int prepMenu = -1;
        private Button prepBack, prepNext;

        // For the tutorial: the menu cards, a menu page's amount controls, 「조리 확정」 and 「목록으로」.
        internal RectTransform PrepMenus { get; private set; }
        internal RectTransform PrepStepper { get; private set; }
        internal RectTransform PrepConfirm => (RectTransform)prepPrimary.transform;
        internal RectTransform PrepBack => (RectTransform)prepBack.transform;
        internal bool ShowingPrepMenu => Active(prep) && prepMenu >= 0;

        // ------------------------------------------------------------------ build and show

        private RectTransform BuildPrep(RectTransform root)
        {
            RectTransform modal = Modal(root, "Business Prep", null, PrepTab);
            prepRows = Place(modal, "Rows", 0, 0, ArtWidth, ArtHeight);
            prepMessage = Label(modal, "", RightX0, 772, RightX1, 806, bodyFont, 20, PageLabel);
            prepMessage.fontStyle = FontStyle.Bold;

            prepClose = AddButton(modal, "Close", 1012, 808, 1196, 858, Wood, "닫기", Cream, 26);
            prepClose.onClick.AddListener(() => Back());
            prepPrimary = AddButton(modal, "Primary", 1214, 808, 1398, 858, Green, "조리 확정", Cream, 26);
            prepPrimary.onClick.AddListener(PrepPrimary);
            prepBack = AddButton(modal, "Back", 1012, 808, 1196, 858, Wood, "목록으로", Cream, 26);
            prepBack.onClick.AddListener(ShowPrepList);
            prepNext = AddButton(modal, "Next", 1214, 808, 1398, 858, Green, "다음 메뉴 ›", Cream, 26);
            prepNext.onClick.AddListener(() => StepMenu(1));
            foreach (Button button in new[] { prepClose, prepPrimary, prepBack, prepNext })
                Embolden(button);

            // Empty areas over the cards and the amount controls, for the tutorial's spotlight.
            PrepMenus = Place(modal, "Menu Cards", LeftX0 - 6, CardsTop - 6, LeftX1 + 6, CardsBottom + 6);
            PrepStepper = Place(modal, "Amount", RightX0 - 6, 660, RightX1 + 6, 744);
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
            prep.gameObject.SetActive(true);
            ShowPrepList();
        }

        private void ShowPrepList()
        {
            int from = prepMenu;
            prepMenu = -1;
            prepMessage.color = PageLabel;
            RefreshPrep();
            // Back on the list, the card just left keeps the focus.
            Transform card = from >= 0 ? prepRows.Find("Menu " + from) : null;
            Focus(card != null ? card.GetComponent<Button>() : FirstCard());
        }

        private void ShowPrepMenu(int menu)
        {
            prepMenu = menu;
            RefreshPrep();
            Transform more = prepRows.Find("More");
            Focus(more != null && more.GetComponent<Button>().interactable ? more.GetComponent<Button>() : prepBack);
        }

        /// <summary>The previous or next menu's page, going round.</summary>
        private void StepMenu(int step)
        {
            List<int> menus = ShownMenus();
            int at = menus.IndexOf(prepMenu);
            ShowPrepMenu(menus[(at + step + menus.Count) % menus.Count]);
        }

        private Button FirstCard()
        {
            foreach (int m in ShownMenus())
            {
                Transform card = prepRows.Find("Menu " + m);
                if (card != null)
                    return card.GetComponent<Button>();
            }

            return prepPrimary;
        }

        private void RefreshPrep()
        {
            Clear(prepRows);
            bool list = prepMenu < 0;
            prepClose.gameObject.SetActive(list);
            prepPrimary.gameObject.SetActive(list);
            prepBack.gameObject.SetActive(!list);
            prepNext.gameObject.SetActive(!list);
            prepMessage.gameObject.SetActive(list);
            if (list)
                RefreshPrepList();
            else
                RefreshPrepMenu(prepMenu);
        }

        // ------------------------------------------------------------------ the menu list

        private void RefreshPrepList()
        {
            RectTransform rows = prepRows;
            bool cooked = Business.Current == Business.Phase.Cooked;
            Business.Outlook today = Business.Today;

            // Left page: the day, then a card per dish.
            PageHeading(rows, "운영 수첩 · 영업 준비", $"{Business.DayTitle(today.Day)} 준비", $"보유 {Pantry.Gold} G",
                LeftX0, LeftX1);
            Card(rows, LeftX0, 228, LeftX1, 296, CardFace);
            Picture(rows, today.WeatherArt, LeftX0 + 12, 234, LeftX0 + 68, 290);
            Write(rows, $"{today.Weekday} · {today.WeatherName} · 예상 손님 {today.Low}~{today.High}명", LeftX0 + 80, 230,
                LeftX1 - 12, 294, 24, Ink);

            TapeLabel(rows, "오늘의 메뉴", LeftX0 - 6, 316, 170);
            Write(rows, cooked ? "조리를 마쳤어요" : "음식을 눌러 수량을 정해요", LeftX0 + 180, 316, LeftX1, 362, 21,
                PageLabel, TextAnchor.MiddleRight);

            List<int> menus = ShownMenus();
            string[] demand = Business.Demand(today.Day);
            int cols = menus.Count <= 4 ? 2 : 3, lines = Mathf.CeilToInt(menus.Count / (float)cols);
            const float Gap = 12;
            float cw = (LeftX1 - LeftX0 - Gap * (cols - 1)) / cols;
            float ch = Mathf.Min(226, (CardsBottom - CardsTop - Gap * (lines - 1)) / Mathf.Max(1, lines));
            bool small = cols > 2;
            for (int i = 0; i < menus.Count; i++)
            {
                int m = menus[i];
                Business.Menu menu = Business.Menus[m];
                float x0 = LeftX0 + i % cols * (cw + Gap), y0 = CardsTop + i / cols * (ch + Gap);
                float x1 = x0 + cw, y1 = y0 + ch, cx = (x0 + x1) / 2;
                bool planned = plan[m] > 0;
                Card(rows, x0, y0, x1, y1, planned ? new Color32(255, 246, 214, 255) : CardFace);
                if (planned)
                    Frame(rows, x0, y0, x1, y1, 4, Green);

                float pic = Mathf.Min(cw - (small ? 30 : 60), ch - (small ? 70 : 86));
                Picture(rows, menu.Art, cx - pic / 2, y0 + 10, cx + pic / 2, y0 + 10 + pic);
                Label(rows, menu.Name, x0 + 6, y0 + 10 + pic, x1 - 6, y1 - (small ? 26 : 32), headingFont, small ? 22 : 28,
                    Ink, TextAnchor.MiddleCenter);
                Color tone = DemandColor(demand[m]);
                float pw = small ? 12 : 18, pg = small ? 3 : 4, mid = y1 - (small ? 14 : 18);
                for (int p = 0; p < 4; p++)
                {
                    float px = x0 + 12 + p * (pw + pg);
                    AddSurface(rows, "Pip", px, mid - pw / 2, px + pw, mid + pw / 2,
                        p < DemandLevel(demand[m]) ? tone : PipOff);
                }

                Label(rows, demand[m], x0 + 12 + 4 * (pw + pg), mid - 16, x1 - 10, mid + 16, headingFont, small ? 18 : 22,
                    tone, TextAnchor.MiddleRight);

                // The planned (or cooked) amount on the corner, and a warning when nothing can be made.
                float bw = small ? 66 : 84, bh = small ? 30 : 38;
                AddSurface(rows, "Badge", x1 - bw - 8, y0 + 8, x1 - 8, y0 + 8 + bh,
                    planned ? Green : new Color32(214, 200, 172, 255));
                Write(rows, $"{plan[m]}인분", x1 - bw - 8, y0 + 8, x1 - 8, y0 + 8 + bh, small ? 17 : 21,
                    planned ? Cream : PageLabel, TextAnchor.MiddleCenter);
                string warning = cooked ? null : MissingTool(menu) != null ? "도구 필요" : !planned && MaxServings(m) == 0 ? "재료 부족" : null;
                if (warning != null)
                {
                    AddSurface(rows, "Warning", x0 + 8, y0 + 8, x0 + 8 + bw + 20, y0 + 8 + bh, new Color32(246, 214, 200, 255));
                    Write(rows, warning, x0 + 8, y0 + 8, x0 + 8 + bw + 20, y0 + 8 + bh, small ? 16 : 20, Red,
                        TextAnchor.MiddleCenter);
                }

                int target = m;
                HitArea(rows, "Menu " + m, x0, y0, x1, y1).onClick.AddListener(() => ShowPrepMenu(target));
            }

            // Right page: today's plan, the cookware's load, the totals.
            TapeLabel(rows, cooked ? "오늘 만든 것" : "오늘 만들 것", RightX0 - 6, 104, 180, 1.2f);
            var chosen = new List<int>();
            foreach (int m in menus)
                if (plan[m] > 0)
                    chosen.Add(m);
            float py = 162;
            if (chosen.Count == 0)
            {
                Write(rows, cooked ? "만든 음식이 없어요." : "아직 정한 메뉴가 없어요. 왼쪽에서 음식을 눌러 보세요.", RightX0 + 4, py,
                    RightX1, py + 44, 22, PageLabel);
                py += 50;
            }
            else
            {
                float pitch = Mathf.Min(64, 200f / chosen.Count), h = pitch - 6;
                foreach (int m in chosen)
                {
                    Business.Menu menu = Business.Menus[m];
                    Card(rows, RightX0, py, RightX1, py + h, CardFace);
                    Picture(rows, menu.Art, RightX0 + 8, py + 3, RightX0 + 5 + h - 3, py + h - 3);
                    Label(rows, menu.Name, RightX0 + h + 14, py, RightX0 + 280, py + h, headingFont, h < 50 ? 22 : 27, Ink);
                    Label(rows, $"{plan[m]}인분", RightX0 + 280, py, RightX0 + 380, py + h, headingFont, h < 50 ? 22 : 27,
                        Green, TextAnchor.MiddleRight);
                    Write(rows, $"{menu.Price * plan[m]} G", RightX0 + 384, py, RightX1 - 12, py + h, h < 50 ? 19 : 22,
                        PageLabel, TextAnchor.MiddleRight);
                    int target = m;
                    HitArea(rows, "Planned", RightX0, py, RightX1, py + h).onClick.AddListener(() => ShowPrepMenu(target));
                    py += pitch;
                }
            }

            float ty = Mathf.Max(py + 14, 250);
            TapeLabel(rows, "조리도구 하루 한도", RightX0 - 6, ty, 230, -1);
            ty += 58;
            for (int s = 0; s < Business.Stations.Length; s++)
            {
                Business.Station station = Business.Stations[s];
                if (!Business.HasTool(station))
                    continue;
                int load = Business.Load(plan, s), limit = Business.Limit(station);
                bool full = load >= limit;
                Write(rows, Business.ToolName(station), RightX0 + 4, ty, RightX0 + 280, ty + 32, 23, Ink);
                Label(rows, $"{load} / {limit}{station.Unit}", RightX1 - 220, ty, RightX1, ty + 32, headingFont, 25,
                    full ? Red : Ink, TextAnchor.MiddleRight);
                AddSurface(rows, "Load", RightX0 + 4, ty + 36, RightX1, ty + 50, PipOff);
                if (load > 0)
                    AddSurface(rows, "Load", RightX0 + 4, ty + 36,
                        RightX0 + 4 + (RightX1 - RightX0 - 4) * Mathf.Clamp01(load / (float)limit), ty + 50,
                        full ? Red : Green);
                ty += 60;
            }

            int total = 0, sales = 0;
            float cost = 0;
            foreach (int m in menus)
            {
                total += plan[m];
                sales += plan[m] * Business.Menus[m].Price;
                cost += plan[m] * Business.ServingCost(Business.Menus[m]);
            }

            Card(rows, RightX0, 676, RightX1, 770, CardFace);
            float third = (RightX1 - RightX0) / 3;
            var sums = new (string, string, Color)[]
            {
                ("총", $"{total}인분", Ink), ("재료 원가", $"약 {Mathf.RoundToInt(cost)} G", Ink), ("다 팔면", $"{sales} G", Green)
            };
            for (int i = 0; i < sums.Length; i++)
            {
                float x0 = RightX0 + 16 + i * third;
                Write(rows, sums[i].Item1, x0, 680, x0 + third - 20, 712, 21, PageLabel);
                Label(rows, sums[i].Item2, x0, 708, x0 + third - 20, 766, headingFont, 34, sums[i].Item3);
            }

            if (cooked)
            {
                prepMessage.text = "요리를 다 만들어 두었어요. 「영업 시작」을 누르면 손님이 와요.";
                SetLabel(prepPrimary, "영업 시작");
            }
            else
            {
                if (prepMessage.color != Red)
                    prepMessage.text = total == 0 ? "음식을 눌러 만들 수량을 정해요."
                        : AnyToolFull() ? "도구가 하루에 만들 수 있는 만큼 꽉 찼어요."
                        : "조리를 확정하면 재료가 빠지고 수량은 바꿀 수 없어요.";
                SetLabel(prepPrimary, "조리 확정");
            }
        }

        // ------------------------------------------------------------------ one menu

        private void RefreshPrepMenu(int m)
        {
            RectTransform rows = prepRows;
            Business.Menu menu = Business.Menus[m];
            bool cooked = Business.Current == Business.Phase.Cooked;
            Business.Outlook today = Business.Today;
            string word = Business.Demand(today.Day)[m];
            List<int> menus = ShownMenus();

            // Left page: which menu, its picture, price, cost and demand.
            Write(rows, "운영 수첩 · 영업 준비", LeftX0, 94, LeftX1 - 200, 134, 22, PageLabel);
            Button prev = AddButton(rows, "Prev", LeftX1 - 196, 96, LeftX1 - 150, 134, Wood, "‹", Cream, 26);
            prev.onClick.AddListener(() => StepMenu(-1));
            Write(rows, $"메뉴 {menus.IndexOf(m) + 1} / {menus.Count}", LeftX1 - 146, 94, LeftX1 - 50, 134, 21, Ink,
                TextAnchor.MiddleCenter);
            Button next = AddButton(rows, "NextArrow", LeftX1 - 46, 96, LeftX1, 134, Wood, "›", Cream, 26);
            next.onClick.AddListener(() => StepMenu(1));
            prev.interactable = next.interactable = prepNext.interactable = menus.Count > 1;
            Label(rows, menu.Name, LeftX0, 132, LeftX1, 198, headingFont, 50, Ink);
            AddSurface(rows, "Rule", LeftX0, 204, LeftX1, 207, Ink);
            AddSurface(rows, "Rule", LeftX0, 211, LeftX1, 212, Ink);

            Card(rows, LeftX0 + 60, 230, LeftX1 - 60, 520, CardFace);
            Picture(rows, menu.Art, LeftX0 + 115, 240, LeftX1 - 115, 510);

            float cw = (LeftX1 - LeftX0 - 20) / 3;
            var stats = new (string, string, Color)[]
            {
                ("판매가", $"{menu.Price} G", Ink), ("1인분 원가", $"{Business.ServingCost(menu):0.#} G", Ink),
                ("예상 수요", word, DemandColor(word))
            };
            for (int i = 0; i < stats.Length; i++)
            {
                float x0 = LeftX0 + i * (cw + 10);
                Card(rows, x0, 540, x0 + cw, 626, CardFace);
                Write(rows, stats[i].Item1, x0 + 12, 544, x0 + cw - 10, 578, 21, PageLabel);
                Label(rows, stats[i].Item2, x0 + 10, 576, x0 + cw - 12, 622, headingFont, 30, stats[i].Item3,
                    TextAnchor.MiddleRight);
            }

            float dx = LeftX0 + 2 * (cw + 10) + 14;
            for (int p = 0; p < 4; p++)
                AddSurface(rows, "Pip", dx + p * 17, 592, dx + p * 17 + 14, 606, p < DemandLevel(word) ? DemandColor(word) : PipOff);

            var tastes = new List<string>();
            foreach (Business.Taste taste in menu.Tastes)
                tastes.Add(Business.TasteName(taste));
            Card(rows, LeftX0, 644, LeftX1, 770, Color.Lerp(Amber, Paper, 0.84f));
            Write(rows, $"특징 · {string.Join(", ", tastes)}\n{today.WeatherLine}", LeftX0 + 16, 650, LeftX1 - 14, 764, 21,
                Ink, TextAnchor.UpperLeft);

            // Right page: one serving's ingredients against the pantry.
            TapeLabel(rows, "필요한 재료 (1인분)", RightX0 - 6, 104, 246, 1.2f);
            float[] col = { RightX0, RightX0 + 200, RightX0 + 290, RightX0 + 400, RightX1 };
            string[] heads = { "재료", "1인분", "보유", "만들 양" };
            Card(rows, RightX0, 162, RightX1, 206, Band);
            for (int i = 0; i < heads.Length; i++)
                Write(rows, heads[i], col[i] + (i == 0 ? 12 : 0), 163, col[i + 1] - 10, 205, 20, PageLabel,
                    i == 0 ? TextAnchor.MiddleLeft : TextAnchor.MiddleRight);

            // What the rest of the plan already takes from the pantry.
            var others = (int[])plan.Clone();
            others[m] = 0;
            var taken = new Dictionary<string, int>();
            foreach (KeyValuePair<Pantry.Item, int> need in Business.Needs(others))
                taken[need.Key.Id] = need.Value;

            int count = menu.Uses.Length;
            var perUse = new int[count];
            int foodMax = int.MaxValue, scarce = -1;
            for (int i = 0; i < count; i++)
            {
                Business.Use use = menu.Uses[i];
                Pantry.Item item = Pantry.Find(use.Id);
                taken.TryGetValue(use.Id, out int used);
                float per = Business.PerServing(menu, use);
                int left = Mathf.Max(0, Pantry.UsesLeft(item) - used);
                perUse[i] = per > 0 ? Mathf.FloorToInt(left / per + 0.001f) : 999;
                if (perUse[i] < foodMax)
                {
                    foodMax = perUse[i];
                    scarce = i;
                }
            }

            float pitch = Mathf.Min(70, 240f / count), h = pitch - 4, y = 212;
            for (int i = 0; i < count; i++)
            {
                Business.Use use = menu.Uses[i];
                Pantry.Item item = Pantry.Find(use.Id);
                float per = Business.PerServing(menu, use);
                int have = Pantry.UsesLeft(item);
                string unit = Pantry.UsesPer(item) == 1 ? "개" : "회분";
                if (i % 2 == 1)
                    AddSurface(rows, "Row band", RightX0, y, RightX1, y + h, new Color32(240, 228, 202, 160));
                FitPicture(rows, "Market/Icons/" + item.Id, RightX0 + 8, y + 6, RightX0 + 68, y + h - 6);
                Label(rows, item.Name, RightX0 + 76, y, col[1], y + h, headingFont, h < 56 ? 23 : 26, Ink);
                Label(rows, $"{per:0.#}{unit}", col[1], y, col[2] - 10, y + h, headingFont, h < 56 ? 22 : 25, Ink,
                    TextAnchor.MiddleRight);
                Label(rows, Pantry.Amount(item, have), col[2], y, col[3] - 10, y + h, headingFont, h < 56 ? 22 : 25,
                    have < per ? Red : Ink, TextAnchor.MiddleRight);
                Label(rows, $"{perUse[i]}인분", col[3], y, col[4] - 12, y + h, headingFont, h < 56 ? 24 : 27,
                    i == scarce ? Red : Green, TextAnchor.MiddleRight);
                y += pitch;
            }

            // How many: by the ingredients, by the cookware, and both together.
            string missingTool = MissingTool(menu);
            int toolMax = int.MaxValue;
            string toolName = null;
            foreach (int s in menu.Stations)
            {
                Business.Station station = Business.Stations[s];
                int room = Business.HasTool(station) ? Business.Limit(station) - Business.Load(others, s) : 0;
                if (room < toolMax)
                {
                    toolMax = Mathf.Max(0, room);
                    toolName = Business.ToolName(station);
                }
            }

            if (toolName == null)
                toolName = "도구";
            int max = MaxServings(m);
            string why;
            if (missingTool != null)
                why = $"{missingTool}{Business.Josa(missingTool, "이", "가")} 있어야 만들 수 있어요. 시장 요리 용품 가게에서 팔아요.";
            else if (foodMax <= toolMax && scarce >= 0)
            {
                Pantry.Item item = Pantry.Find(menu.Uses[scarce].Id);
                Pantry.Shop seller = Pantry.ShopOf(item);
                why = $"{item.Name}{Business.Josa(item.Name, "이", "가")} 가장 먼저 떨어져요." +
                      (seller != null ? $" 시장 {seller.Name}에서 살 수 있어요." : "");
            }
            else
                why = $"{toolName}{Business.Josa(toolName, "으로", "로")}는 하루 이만큼까지예요. 다른 메뉴와 나눠 써요.";
            Write(rows, why, RightX0 + 4, 456, RightX1, 496, 20, missingTool != null || foodMax < toolMax ? Red : PageLabel);

            TapeLabel(rows, "만들 수 있는 양", RightX0 - 6, 504, 200, -1);
            Card(rows, RightX0, 558, RightX1, 654, CardFace);
            float third = (RightX1 - RightX0) / 3;
            var limits = new (string, string, Color)[]
            {
                ("재료로", $"{foodMax}인분", foodMax <= toolMax ? Red : Ink),
                (missingTool != null ? "도구" : $"{toolName}{Business.Josa(toolName, "으로", "로")}",
                    missingTool != null ? "없음" : $"{toolMax}인분", toolMax < foodMax || missingTool != null ? Red : Ink),
                ("오늘 최대", $"{max}인분", Green)
            };
            for (int i = 0; i < limits.Length; i++)
            {
                float x0 = RightX0 + 16 + i * third;
                TextAnchor align = i == 2 ? TextAnchor.MiddleRight : TextAnchor.MiddleLeft;
                Write(rows, limits[i].Item1, x0, 562, x0 + third - 26, 594, 20, PageLabel, align);
                Label(rows, limits[i].Item2, x0, 590, x0 + third - 26, 650, headingFont, i == 2 ? 40 : 34, limits[i].Item3,
                    align);
            }

            // The amount: − [n] +, and 최대로.
            if (cooked)
            {
                Card(rows, RightX0, 666, RightX1, 738, CardFace);
                Write(rows, $"오늘 만든 양 · {plan[m]}인분 (조리 완료)", RightX0 + 16, 666, RightX1 - 16, 738, 25, Ink);
            }
            else
            {
                Button less = AddButton(rows, "Less", RightX0, 666, RightX0 + 80, 738, Wood, "−", Cream, 40);
                less.onClick.AddListener(() => Change(m, -1));
                less.interactable = plan[m] > 0;
                Card(rows, RightX0 + 92, 666, RightX0 + 250, 738, CardFace);
                Label(rows, plan[m].ToString(), RightX0 + 92, 666, RightX0 + 250, 738, headingFont, 48, Ink,
                    TextAnchor.MiddleCenter);
                Button more = AddButton(rows, "More", RightX0 + 262, 666, RightX0 + 342, 738, Wood, "+", Cream, 40);
                more.onClick.AddListener(() => Change(m, 1));
                more.interactable = plan[m] < max;
                Button most = AddButton(rows, "Max", RightX0 + 356, 666, RightX1, 738, Amber, "최대로", Cream, 26);
                most.onClick.AddListener(() => SetPlan(m, max, "Max"));
                most.interactable = plan[m] != max;
                Embolden(most);
            }

            Write(rows,
                $"{plan[m]}인분 · 다 팔면 {plan[m] * menu.Price} G · 재료 원가 약 {Mathf.RoundToInt(plan[m] * Business.ServingCost(menu))} G",
                RightX0 + 4, 746, RightX1, 792, 22, Ink);
        }

        // ------------------------------------------------------------------ plan

        private void Change(int menu, int delta)
        {
            if (delta > 0 && !CanAdd(menu))
                return;
            SetPlan(menu, Mathf.Max(0, plan[menu] + delta), delta > 0 ? "More" : "Less");
        }

        /// <summary>Sets a menu's servings and rebuilds the page, keeping the focus on the same control.</summary>
        private void SetPlan(int menu, int servings, string control)
        {
            if (Business.Current != Business.Phase.Preparation)
                return;
            plan[menu] = servings;
            prepMessage.color = PageLabel;
            RefreshPrep();
            Transform same = prepRows.Find(control);
            Button button = same != null ? same.GetComponent<Button>() : null;
            Focus(button != null && button.interactable ? button : prepBack);
        }

        private bool CanAdd(int menu)
        {
            var test = (int[])plan.Clone();
            test[menu]++;
            return Business.CanMake(test);
        }

        /// <summary>The most servings of a menu the pantry and the cookware allow, next to the rest of the plan.</summary>
        private int MaxServings(int menu)
        {
            if (MissingTool(Business.Menus[menu]) != null)
                return 0;
            var test = (int[])plan.Clone();
            int n = 0;
            for (; n < 500; n++)
            {
                test[menu] = n + 1;
                if (!Business.CanMake(test))
                    break;
            }

            return n;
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

            prepMessage.color = PageLabel;
            RefreshPrep();
            changed?.Invoke();
            Focus(prepPrimary);
        }

        private static List<int> ShownMenus()
        {
            var menus = new List<int>();
            for (int m = 0; m < Business.Menus.Length; m++)
                if (Business.IsUnlocked(Business.Menus[m]))
                    menus.Add(m);
            return menus;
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

        private static int UnlockedCount() => ShownMenus().Count;

        /// <summary>The name of a tool the menu needs and the shop lacks, or null.</summary>
        private static string MissingTool(Business.Menu menu)
        {
            foreach (int s in menu.Stations)
                if (!Business.HasTool(Business.Stations[s]))
                    return Business.ToolName(Business.Stations[s]);
            return null;
        }

        // ------------------------------------------------------------------ pieces

        /// <summary>A border of the given thickness drawn inside a box.</summary>
        private static void Frame(RectTransform parent, float x0, float y0, float x1, float y1, float t, Color color)
        {
            AddSurface(parent, "Frame", x0, y0, x1, y0 + t, color);
            AddSurface(parent, "Frame", x0, y1 - t, x1, y1, color);
            AddSurface(parent, "Frame", x0, y0, x0 + t, y1, color);
            AddSurface(parent, "Frame", x1 - t, y0, x1, y1, color);
        }

        /// <summary>A clear button over a drawn card: hover and focus give it a soft glow.</summary>
        private static Button HitArea(RectTransform parent, string name, float x0, float y0, float x1, float y1)
        {
            Image glow = AddSurface(parent, name, x0, y0, x1, y1, Color.white);
            glow.raycastTarget = true;
            Button button = glow.gameObject.AddComponent<Button>();
            button.targetGraphic = glow;
            ColorBlock colors = button.colors;
            colors.normalColor = new Color(1, 1, 1, 0);
            colors.highlightedColor = new Color(1, 0.93f, 0.7f, 0.28f);
            colors.selectedColor = new Color(1, 0.93f, 0.7f, 0.28f);
            colors.pressedColor = new Color(0, 0, 0, 0.12f);
            colors.fadeDuration = 0.08f;
            button.colors = colors;
            return button;
        }

        /// <summary>A picture kept in proportion inside a box (the market icons differ in shape).</summary>
        private void FitPicture(RectTransform parent, string resource, float x0, float y0, float x1, float y1)
        {
            if (!art.TryGetValue(resource, out Texture2D texture))
            {
                texture = Resources.Load<Texture2D>(resource);
                art[resource] = texture;
            }

            if (texture == null)
                return;
            float fit = Mathf.Min((x1 - x0) / texture.width, (y1 - y0) / texture.height);
            float w = texture.width * fit, h = texture.height * fit, cx = (x0 + x1) / 2, cy = (y0 + y1) / 2;
            Picture(parent, resource, cx - w / 2, cy - h / 2, cx + w / 2, cy + h / 2);
        }
    }
}
