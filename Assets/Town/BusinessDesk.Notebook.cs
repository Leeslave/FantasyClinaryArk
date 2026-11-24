using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

namespace FantasyClinaryArk
{
    /// <summary>
    /// Harts's business notebook: the outlook and the ledger drawn as an open, ring-bound notebook.
    /// A leather cover with stitching, two ruled pages with a margin line, rings down the spine, index tabs on the
    /// right edge (전망 / 준비 / 정산) and a ribbon bookmark. Section names sit on strips of masking tape, figures sit on
    /// small cards, and the day's comment is a sticky note. Everything is placed in the 1672 × 941 art space.
    /// </summary>
    public sealed partial class BusinessDesk
    {
        private const int OutlookTab = 0, PrepTab = 1, LedgerTab = 2;

        // The spread, in art pixels.
        private const float CoverLeft = 214, CoverTop = 60, CoverRight = 1458, CoverBottom = 892;
        private const float LeftPage = 246, Spine = 836, RightPage = 1426, PageTop = 84, PageBottom = 868;
        // Writing area of each page (right of the margin line).
        private const float LeftX0 = 300, LeftX1 = 800, RightX0 = 896, RightX1 = 1398;
        private const float RibbonX = 254;

        private static readonly Color Leather = new Color32(92, 48, 34, 255);
        private static readonly Color LeatherDark = new Color32(48, 24, 18, 255);
        private static readonly Color Stitch = new Color32(206, 160, 104, 200);
        private static readonly Color Paper = new Color32(251, 243, 224, 255);
        private static readonly Color PaperEdge = new Color32(226, 210, 180, 255);
        private static readonly Color PaperEdgeDeep = new Color32(196, 176, 146, 255);
        private static readonly Color RuledLine = new Color32(150, 170, 196, 40);
        private static readonly Color MarginLine = new Color32(214, 110, 96, 120);
        private static readonly Color CardFace = new Color32(255, 250, 238, 255);
        private static readonly Color CardLine = new Color32(214, 190, 150, 255);
        private static readonly Color Band = new Color32(240, 228, 202, 255);
        private static readonly Color Tape = new Color32(238, 214, 146, 235);
        private static readonly Color Memo = new Color32(255, 236, 150, 255);
        private static readonly Color Ribbon = new Color32(168, 50, 44, 255);
        private static readonly Color Ring = new Color32(186, 170, 150, 255);
        private static readonly Color RingShine = new Color32(236, 226, 206, 255);
        private static readonly Color RingShadow = new Color32(70, 58, 50, 255);
        private static readonly Color PipOff = new Color32(226, 212, 186, 255);
        // Labels on the pages: darker than InkSoft so they read on the paper.
        private static readonly Color PageLabel = new Color32(80, 55, 38, 255);
        private static readonly Color Amber = new Color32(176, 112, 40, 255);

        private static readonly string[] TabNames = { "전망", "준비", "정산" };
        private static readonly Color[] TabColors =
            { new Color32(222, 160, 64, 255), new Color32(196, 112, 70, 255), new Color32(112, 146, 78, 255) };

        // ------------------------------------------------------------------ the notebook itself

        private void Notebook(RectTransform modal, int tab)
        {
            // Index tabs stick out from under the cover's right edge; the open one is brighter and longer.
            for (int t = 0; t < TabNames.Length; t++)
            {
                bool open = t == tab;
                float y0 = 132 + t * 96, x1 = open ? 1512 : 1494;
                AddSurface(modal, "Tab", CoverRight - 12, y0, x1, y0 + 84, LeatherDark);
                AddSurface(modal, "Tab face", CoverRight - 9, y0 + 3, x1 - 3, y0 + 81,
                    open ? TabColors[t] : Color.Lerp(TabColors[t], Paper, 0.45f));
                Label(modal, TabNames[t][0] + "\n" + TabNames[t][1], CoverRight, y0, x1, y0 + 84, headingFont, 22,
                    open ? Cream : PageLabel, TextAnchor.MiddleCenter).lineSpacing = 0.9f;
            }

            // Ribbon tail hanging below the book, in the left page's margin where nothing is written.
            AddSurface(modal, "Ribbon tail", RibbonX, CoverBottom - 10, RibbonX + 18, CoverBottom + 40, Ribbon);
            AddSurface(modal, "Ribbon end", RibbonX, CoverBottom + 34, RibbonX + 18, CoverBottom + 40,
                new Color32(120, 32, 30, 255));

            // Cover, with a stitched seam all round.
            AddSurface(modal, "Cover edge", CoverLeft - 4, CoverTop - 4, CoverRight + 4, CoverBottom + 4, LeatherDark);
            AddSurface(modal, "Cover", CoverLeft, CoverTop, CoverRight, CoverBottom, Leather);
            Stitches(modal, CoverLeft + 12, CoverTop + 12, CoverRight - 12, CoverBottom - 12);

            // Two pages, each over a couple of page edges so the book has some thickness.
            Page(modal, LeftPage, Spine - 8, true);
            Page(modal, Spine + 8, RightPage, false);
            AddSurface(modal, "Gutter", Spine - 8, PageTop, Spine + 8, PageBottom, new Color32(120, 92, 70, 255));

            // Rings down the spine.
            for (float y = 116; y < PageBottom - 30; y += 70)
            {
                AddSurface(modal, "Ring shadow", Spine - 22, y + 2, Spine + 22, y + 16, RingShadow);
                AddSurface(modal, "Ring", Spine - 20, y, Spine + 20, y + 12, Ring);
                AddSurface(modal, "Ring shine", Spine - 16, y + 2, Spine + 16, y + 5, RingShine);
            }

            // The ribbon runs down the page's margin.
            AddSurface(modal, "Ribbon", RibbonX, PageTop, RibbonX + 18, PageBottom, new Color(Ribbon.r, Ribbon.g, Ribbon.b, 0.85f));
        }

        private static void Page(RectTransform modal, float x0, float x1, bool left)
        {
            // Page edges peek out on the outer side and the bottom.
            AddSurface(modal, "Page edge", left ? x0 - 8 : x0, PageTop + 6, left ? x1 : x1 + 8, PageBottom + 8, PaperEdgeDeep);
            AddSurface(modal, "Page edge", left ? x0 - 4 : x0, PageTop + 3, left ? x1 : x1 + 4, PageBottom + 4, PaperEdge);
            AddSurface(modal, "Page", x0, PageTop, x1, PageBottom, Paper);

            // Ruled lines and the margin line.
            for (float y = 152; y < PageBottom - 10; y += 44)
                AddSurface(modal, "Ruled", x0 + 14, y, x1 - 14, y + 2, RuledLine);
            float margin = (left ? LeftX0 : RightX0) - 18;
            AddSurface(modal, "Margin", margin, PageTop, margin + 2, PageBottom, MarginLine);

            // The page darkens a little towards the spine.
            var shade = new Color(0.35f, 0.22f, 0.12f, 0.05f);
            for (int i = 0; i < 3; i++)
            {
                float w = 10 + i * 8;
                if (left)
                    AddSurface(modal, "Spine shade", x1 - w, PageTop, x1, PageBottom, shade);
                else
                    AddSurface(modal, "Spine shade", x0, PageTop, x0 + w, PageBottom, shade);
            }
        }

        private static void Stitches(RectTransform modal, float x0, float y0, float x1, float y1)
        {
            const float Dash = 14, Gap = 10, T = 3;
            for (float x = x0; x + Dash <= x1; x += Dash + Gap)
            {
                AddSurface(modal, "Stitch", x, y0, x + Dash, y0 + T, Stitch);
                AddSurface(modal, "Stitch", x, y1 - T, x + Dash, y1, Stitch);
            }

            for (float y = y0 + Dash + Gap; y + Dash <= y1 - Gap; y += Dash + Gap)
            {
                AddSurface(modal, "Stitch", x0, y, x0 + T, y + Dash, Stitch);
                AddSurface(modal, "Stitch", x1 - T, y, x1, y + Dash, Stitch);
            }
        }

        // ------------------------------------------------------------------ page pieces (all in art pixels)

        private static T Tilt<T>(T part, float degrees) where T : Component
        {
            part.transform.localEulerAngles = new Vector3(0, 0, degrees);
            return part;
        }

        /// <summary>
        /// Page writing in the body font, bold so it holds up at small screen sizes. Boxes are given about 1.5 lines
        /// of height per line of text: the font's lines are tall, and a box that is too short makes best fit shrink it.
        /// </summary>
        private Text Write(RectTransform parent, string text, float x0, float y0, float x1, float y1, int size, Color color,
            TextAnchor align = TextAnchor.MiddleLeft)
        {
            Text label = Label(parent, text, x0, y0, x1, y1, bodyFont, size, color, align);
            label.fontStyle = FontStyle.Bold;
            return label;
        }

        /// <summary>Bold label for the notebook's buttons, to match the bold page writing.</summary>
        private static void Embolden(Button button)
        {
            Text label = button.GetComponentInChildren<Text>(true);
            if (label != null)
                label.fontStyle = FontStyle.Bold;
        }

        /// <summary>A section name on a strip of masking tape, slightly askew.</summary>
        private void TapeLabel(RectTransform parent, string text, float x, float y, float width, float tilt = -1.5f)
        {
            Tilt(AddSurface(parent, "Tape", x, y, x + width, y + 46, Tape), tilt);
            Tilt(Label(parent, text, x + 14, y, x + width - 8, y + 46, headingFont, 27, Ink), tilt);
        }

        /// <summary>The page heading: a small line with a figure on the right, the big title, and a double rule.</summary>
        private void PageHeading(RectTransform parent, string kicker, string title, string side, float x0, float x1)
        {
            Write(parent, kicker, x0, 94, x1 - 200, 134, 22, PageLabel);
            if (side != null)
                Label(parent, side, x1 - 260, 94, x1, 134, headingFont, 28, Ink, TextAnchor.MiddleRight);
            Label(parent, title, x0, 132, x1, 198, headingFont, 50, Ink);
            AddSurface(parent, "Rule", x0, 204, x1, 207, Ink);
            AddSurface(parent, "Rule", x0, 211, x1, 212, Ink);
        }

        /// <summary>A card: a thin border and a face. What goes on it is placed over it in the same art space.</summary>
        private static void Card(RectTransform parent, float x0, float y0, float x1, float y1, Color face)
        {
            AddSurface(parent, "Card", x0, y0, x1, y1, CardLine);
            AddSurface(parent, "Card face", x0 + 2, y0 + 2, x1 - 2, y1 - 2, face);
        }

        /// <summary>A dotted leader between a label and its figure, like an account book.</summary>
        private static void Leader(RectTransform parent, float x0, float x1, float y)
        {
            for (float x = x0; x + 4 <= x1; x += 12)
                AddSurface(parent, "Dot", x, y, x + 4, y + 4, CardLine);
        }

        private static int DemandLevel(string word) =>
            word == "매우 높음" ? 4 : word == "높음" ? 3 : word == "보통" ? 2 : 1;

        // ------------------------------------------------------------------ outlook

        private void RefreshOutlook()
        {
            Clear(outlookRows);
            Business.Outlook today = Business.Today;
            RectTransform rows = outlookRows;

            // Left page: the day, the weather, the guests, the news.
            PageHeading(rows, "운영 수첩 · 오늘의 영업 전망", Business.DayTitle(today.Day), today.Weekday, LeftX0, LeftX1);

            Card(rows, LeftX0, 228, LeftX1, 392, CardFace);
            Picture(rows, today.WeatherArt, LeftX0 + 12, 250, LeftX0 + 92, 330);
            Label(rows, today.WeatherName, LeftX0 + 106, 236, LeftX1 - 14, 286, headingFont, 40, Ink);
            Write(rows, today.WeatherLine, LeftX0 + 106, 286, LeftX1 - 14, 388, 23, Ink, TextAnchor.UpperLeft);

            Card(rows, LeftX0, 404, LeftX1, 480, CardFace);
            // Word of mouth brings a few more guests as the shop grows: said under the label once there is any.
            string fame = Business.FameText();
            if (fame == null)
            {
                Write(rows, "예상 손님", LeftX0 + 18, 406, LeftX0 + 220, 478, 26, PageLabel);
            }
            else
            {
                Write(rows, "예상 손님", LeftX0 + 18, 408, LeftX0 + 220, 444, 26, PageLabel);
                Write(rows, fame, LeftX0 + 18, 442, LeftX1 - 150, 476, 20, Green);
            }
            Label(rows, $"{today.Low}~{today.High}명", LeftX0 + 200, 406, LeftX1 - 18, 478, headingFont, 46, Ink,
                TextAnchor.MiddleRight);

            TapeLabel(rows, "오늘의 도심 소식", LeftX0 - 6, 500, 240);
            float ny = 560;
            if (today.News.Length == 0)
                Write(rows, "특별한 소식은 없다.", LeftX0 + 6, ny, LeftX1, ny + 40, 24, PageLabel);
            foreach (Business.News news in today.News)
            {
                // Room for two lines, then a chip saying what the news means for the shop.
                AddSurface(rows, "Bullet", LeftX0 + 4, ny + 13, LeftX0 + 16, ny + 25, Ink);
                Write(rows, news.Text, LeftX0 + 28, ny, LeftX1, ny + 74, 24, Ink, TextAnchor.UpperLeft);
                string effect = NewsEffect(news, out Color tone);
                if (effect != null)
                {
                    float cx0 = LeftX0 + 28, cx1 = cx0 + 22 * effect.Length + 34;
                    Card(rows, cx0, ny + 78, cx1, ny + 116, Color.Lerp(tone, Paper, 0.82f));
                    Write(rows, effect, cx0, ny + 79, cx1, ny + 115, 21, tone, TextAnchor.MiddleCenter);
                }

                ny += 132;
            }

            // Right page: what will sell, then yesterday at a glance.
            TapeLabel(rows, "예상 메뉴 선호도", RightX0 - 6, 104, 244, 1.2f);
            Write(rows, "칸이 많을수록 인기", RightX0 + 256, 104, RightX1, 148, 21, PageLabel, TextAnchor.MiddleRight);
            string[] demand = Business.Demand(today.Day);
            const float ListTop = 166, ListBottom = 560;
            float pitch = Mathf.Min(80, (ListBottom - ListTop) / Mathf.Max(1, UnlockedCount()));
            float h = pitch - 8, y = ListTop;
            bool compact = pitch < 66;
            int shown = 0;
            for (int m = 0; m < Business.Menus.Length; m++)
            {
                if (!Business.IsUnlocked(Business.Menus[m]))
                    continue;
                Card(rows, RightX0, y, RightX1, y + h, shown % 2 == 0 ? CardFace : Band);
                Picture(rows, Business.Menus[m].Art, RightX0 + 8, y + 5, RightX0 + h - 5, y + h - 5);
                Label(rows, Business.Menus[m].Name, RightX0 + h + 4, y, RightX0 + 256, y + h, headingFont,
                    compact ? 25 : 29, Ink);
                int level = DemandLevel(demand[m]);
                Color tone = DemandColor(demand[m]);
                float mid = y + h / 2;
                for (int p = 0; p < 4; p++)
                {
                    float px = RightX0 + 262 + p * 27;
                    AddSurface(rows, "Pip", px, mid - 9, px + 22, mid + 9, p < level ? tone : PipOff);
                }

                Label(rows, demand[m], RightX0 + 374, y, RightX1 - 10, y + h, headingFont, compact ? 23 : 26, tone,
                    TextAnchor.MiddleRight);
                y += pitch;
                shown++;
            }

            // Yesterday follows right under the menu list.
            float yy = Mathf.Min(596, y + 16);
            TapeLabel(rows, "어제 기록", RightX0 - 6, yy, 160, -1);
            Business.Report last = Business.LastReport;
            if (last == null)
            {
                Write(rows, "오늘이 첫 영업! 전망을 보고 무엇을 얼마나 만들지 정해 보자.", RightX0, yy + 60, RightX1,
                    yy + 140, 24, Ink, TextAnchor.UpperLeft);
                return;
            }

            var stats = new (string, string, Color)[]
            {
                ("손님", $"{last.visitors}명", Ink), ("구매", $"{last.buyers}명", Ink),
                ("순이익", $"{last.Profit:+#,0;-#,0;0} G", last.Profit >= 0 ? Green : Red)
            };
            float cw = (RightX1 - RightX0 - 20) / 3f;
            for (int i = 0; i < stats.Length; i++)
            {
                float x0 = RightX0 + i * (cw + 10);
                Card(rows, x0, yy + 56, x0 + cw, yy + 138, CardFace);
                Write(rows, stats[i].Item1, x0 + 12, yy + 58, x0 + cw - 10, yy + 92, 21, PageLabel);
                Label(rows, stats[i].Item2, x0 + 10, yy + 88, x0 + cw - 12, yy + 136, headingFont, 32, stats[i].Item3,
                    TextAnchor.MiddleRight);
            }

            Write(rows, $"\"{last.comment}\"", RightX0, yy + 146, RightX1, Mathf.Min(yy + 256, 802), 22, PageLabel,
                TextAnchor.UpperLeft);
        }

        /// <summary>What a news item means for the shop, as a short chip: "소고기 값 ↓ 싸짐", "용병·모험가 손님 ↑".</summary>
        private static string NewsEffect(Business.News news, out Color tone)
        {
            tone = Amber;
            if (news.PriceItem != null)
            {
                bool cheaper = news.PriceScale < 1;
                tone = cheaper ? Green : Red;
                return $"{Pantry.Find(news.PriceItem).Name} 값 {(cheaper ? "↓ 싸짐" : "↑ 비쌈")}";
            }

            if (news.Guest >= 0)
                return $"{Business.Guests[news.Guest].Name} 손님 ↑";
            if (news.Taste >= 0)
                return $"{Business.TasteName((Business.Taste)news.Taste)} 메뉴 인기 ↑";
            if (news.Visitors > 1)
                return "손님 ↑";
            return null;
        }

        // ------------------------------------------------------------------ ledger

        private void RefreshLedger(Business.Report report)
        {
            Clear(ledgerRows);
            RectTransform rows = ledgerRows;

            // Left page: the money, then the guests.
            PageHeading(rows, "운영 수첩 · 하루 정산", $"{Business.DayTitle(report.day)} 정산", $"보유 {Pantry.Gold} G",
                LeftX0, LeftX1);

            bool gain = report.Profit >= 0;
            Color money = gain ? Green : Red;
            Card(rows, LeftX0, 228, LeftX1, 342, CardFace);
            // A rubber stamp: 흑자 or 적자.
            Tilt(AddSurface(rows, "Stamp", LeftX0 + 20, 250, LeftX0 + 136, 322, money), 8);
            Tilt(AddSurface(rows, "Stamp face", LeftX0 + 24, 254, LeftX0 + 132, 318, CardFace), 8);
            Tilt(Label(rows, gain ? "흑자" : "적자", LeftX0 + 24, 254, LeftX0 + 132, 318, headingFont, 32, money,
                TextAnchor.MiddleCenter), 8);
            Write(rows, "오늘 순이익", LeftX0 + 150, 232, LeftX1 - 18, 270, 23, PageLabel, TextAnchor.MiddleRight);
            Label(rows, $"{report.Profit:+#,0;-#,0;0} G", LeftX0 + 150, 266, LeftX1 - 18, 338, headingFont, 54, money,
                TextAnchor.MiddleRight);

            float rate = report.Made > 0 ? report.Sold * 100f / report.Made : 0;
            // 운영비 says what it is made of where the other lines have their dotted leader.
            var lines = new (string label, string value, string detail)[]
            {
                ("매출", $"+{report.revenue:#,0} G", null),
                ("재료비", $"-{report.cost:#,0} G", null),
                ("운영비", $"-{report.Upkeep:#,0} G", $"월세 {report.rent} · 연료 {report.fuel} · 전기·수도 {report.utility}"),
                ("판매율", report.Made > 0 ? $"{rate:0.#}% ({report.Sold}/{report.Made})" : "만든 음식 없음", null)
            };
            float y = 350;
            foreach ((string label, string value, string detail) in lines)
            {
                Write(rows, label, LeftX0 + 6, y, LeftX0 + 130, y + 42, 24, PageLabel);
                if (detail != null)
                    Write(rows, detail, LeftX0 + 104, y, LeftX1 - 160, y + 42, 18, PageLabel, TextAnchor.MiddleCenter);
                else
                    Leader(rows, LeftX0 + 126, LeftX1 - 248, y + 26);
                Label(rows, value, LeftX1 - 240, y, LeftX1 - 4, y + 42, headingFont, 28, Ink, TextAnchor.MiddleRight);
                y += 43;
            }

            TapeLabel(rows, "오늘의 손님", LeftX0 - 6, 526, 186);
            Label(rows, $"손님 {report.visitors}명 중 {report.buyers}명이 먹고 갔어요", LeftX0 + 6, 582, LeftX1, 628,
                headingFont, 28, Ink);

            // One bar split into who ate, who left because a dish ran out, and who found nothing to their taste.
            var parts = new (int, Color, string)[]
            {
                (report.buyers, Green, "먹고 감"), (report.leftSoldOut, Red, "품절"),
                (report.leftNoMatch, new Color32(150, 128, 104, 255), "메뉴 안 맞음")
            };
            float bx = LeftX0 + 6, bw = LeftX1 - LeftX0 - 6;
            AddSurface(rows, "Bar back", bx - 2, 636, bx + bw + 2, 670, CardLine);
            AddSurface(rows, "Bar empty", bx, 638, bx + bw, 668, PipOff);
            float at = bx;
            foreach ((int n, Color color, string _) in parts)
            {
                if (report.visitors <= 0 || n <= 0)
                    continue;
                float w = bw * n / report.visitors;
                AddSurface(rows, "Bar part", at, 638, at + w, 668, color);
                at += w;
            }

            float lx = LeftX0 + 6;
            foreach ((int n, Color color, string name) in parts)
            {
                AddSurface(rows, "Key", lx, 690, lx + 18, 708, color);
                Write(rows, $"{name} {n}", lx + 24, 678, lx + 164, 720, 22, Ink);
                lx += 166;
            }

            string tip = report.Made == 0 ? "다음엔 영업 준비에서 꼭 음식을 만들어 두자."
                : report.leftSoldOut > 0 ? $"품절 때문에 {report.leftSoldOut}명이 그냥 갔어요. 잘 팔린 메뉴를 더 만들어 보세요."
                : report.leftNoMatch > 0 ? $"맞는 메뉴가 없어 {report.leftNoMatch}명이 그냥 갔어요. 새 레시피를 연구해 보세요."
                : report.Sold == report.Made ? "모든 손님이 먹고 갔고 남은 음식도 없어요. 완벽한 하루!"
                : "남은 음식이 있어요. 예상 수요를 보고 수량을 조금 줄여 보세요.";
            Card(rows, LeftX0, 732, LeftX1, 846, Color.Lerp(Green, Paper, 0.84f));
            Label(rows, "TIP", LeftX0 + 14, 732, LeftX0 + 74, 846, headingFont, 26, Green);
            Write(rows, tip, LeftX0 + 78, 738, LeftX1 - 14, 840, 23, Ink);

            // Right page: each dish, then Harts's note.
            TapeLabel(rows, "메뉴별 판매", RightX0 - 6, 104, 186, 1.2f);
            float[] col = { RightX0, RightX0 + 196, RightX0 + 262, RightX0 + 328, RightX0 + 394, RightX1 };
            string[] heads = { "메뉴", "만듦", "판매", "남음", "못 산 손님" };
            Card(rows, RightX0, 164, RightX1, 210, Band);
            for (int i = 0; i < heads.Length; i++)
                Write(rows, heads[i], col[i] + (i == 0 ? 12 : 0), 165, col[i + 1] - (i == 0 ? 0 : 6), 209, 21, PageLabel,
                    i == 0 ? TextAnchor.MiddleLeft : TextAnchor.MiddleRight);

            var shownLines = new List<Business.Line>();
            foreach (Business.Line line in report.lines)
                if (line.made > 0 || line.wanted > 0)
                    shownLines.Add(line);
            const float TableTop = 216, TableBottom = 494;
            float lp = Mathf.Min(62, (TableBottom - TableTop) / Mathf.Max(1, shownLines.Count));
            float ty = TableTop;
            if (shownLines.Count == 0)
                Write(rows, "오늘은 만든 음식이 없어요.", RightX0 + 12, ty, RightX1, ty + 50, 24, PageLabel);
            for (int r = 0; r < shownLines.Count; r++)
            {
                Business.Line line = shownLines[r];
                if (r % 2 == 1)
                    AddSurface(rows, "Row band", RightX0, ty, RightX1, ty + lp, new Color32(240, 228, 202, 160));
                Business.Menu menu = Business.FindMenu(line.name);
                if (menu != null)
                    Picture(rows, menu.Art, RightX0 + 6, ty + 4, RightX0 + lp - 2, ty + lp - 4);
                Label(rows, line.name, RightX0 + lp + 4, ty, col[1], ty + lp, headingFont, lp < 52 ? 22 : 25, Ink);
                int[] values = { line.made, line.sold, line.made - line.sold, line.missed };
                for (int i = 0; i < values.Length; i++)
                {
                    bool bad = i >= 2 && values[i] > 0;
                    Label(rows, values[i] == 0 ? "–" : values[i].ToString(), col[i + 1], ty, col[i + 2] - 6, ty + lp,
                        headingFont, lp < 52 ? 26 : 30, bad ? Red : values[i] == 0 ? Muted : Ink, TextAnchor.MiddleRight);
                }

                ty += lp;
            }

            AddSurface(rows, "Rule", RightX0, ty + 4, RightX1, ty + 6, CardLine);
            Write(rows, "남은 음식은 가게 문을 닫을 때 정리해요.", RightX0 + 6, ty + 10, RightX1, ty + 48, 21, PageLabel);

            // Harts's note on a sticky note, a bit crooked, held by a strip of tape.
            const float NoteTilt = 1.2f, NoteTop = 566, NoteBottom = 790;
            float nx0 = RightX0 + 10, nx1 = RightX1 - 12;
            Tilt(AddSurface(rows, "Note shadow", nx0 + 6, NoteTop + 6, nx1 + 6, NoteBottom + 6,
                new Color(0.3f, 0.2f, 0.1f, 0.18f)), NoteTilt);
            Tilt(AddSurface(rows, "Note", nx0, NoteTop, nx1, NoteBottom, Memo), NoteTilt);
            Tilt(Label(rows, "하츠의 메모", nx0 + 22, NoteTop + 20, nx1 - 20, NoteTop + 58, headingFont, 25, PageLabel),
                NoteTilt);
            Tilt(Label(rows, report.comment, nx0 + 22, NoteTop + 64, nx1 - 22, NoteBottom - 12, headingFont, 28, Ink,
                TextAnchor.UpperLeft), NoteTilt);
            float noteMid = (nx0 + nx1) / 2;
            Tilt(AddSurface(rows, "Note tape", noteMid - 60, NoteTop - 14, noteMid + 60, NoteTop + 16, Tape), -3);
        }
    }
}
