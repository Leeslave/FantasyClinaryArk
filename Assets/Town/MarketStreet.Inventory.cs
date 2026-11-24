using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UI;

namespace FantasyClinaryArk
{
    /// <summary>
    /// The market's "보유 목록": what Harts has in the pantry and the kitchen, and what each menu takes.
    /// Three tabs: 재료 (every ingredient, how much is left, where it is sold), 조리도구 (each station's tool, its
    /// daily limit and upgrade) and 레시피 (each menu's ingredients per serving and how many servings the pantry
    /// allows). Items the open shop sells can be bought right from the list.
    /// It opens from a tag by the purse on the street and from a tag by the close button in a shop window.
    /// </summary>
    public sealed partial class MarketStreet
    {
        private const int IngredientsTab = 0, ToolsTab = 1, RecipesTab = 2;
        private static readonly string[] InventoryTabs = { "재료", "조리도구", "레시피" };
        private static readonly Color RowBand = new Color32(236, 222, 192, 255);
        private static readonly Color Missing = new Color32(176, 56, 40, 255);
        private const string MissingHex = "#B03828";

        // The sheet and its parts, in art pixels.
        private const float SheetLeft = 140, SheetTop = 70, SheetRight = 1532, SheetBottom = 890;
        private const float ListLeft = 180, ListRight = 1492, ListTop = 236, ListBottom = 800;

        private RectTransform inventory;
        private RectTransform inventoryContent;
        private Text inventoryGold;
        private Text inventoryHint;
        private Text inventoryMessage;
        private Button inventoryClose;
        private readonly Button[] inventoryTabButtons = new Button[3];
        private int inventoryTab;

        private bool InventoryOpen => inventory != null && inventory.gameObject.activeSelf;

        // ------------------------------------------------------------------ build

        private void BuildInventory(RectTransform root)
        {
            // The tags that open it: by the purse on the street, by the close button in a shop window.
            WoodTag(street, "List", 1176, 28, 1404, 84, "보유 목록", 28).onClick.AddListener(() => ShowInventory(IngredientsTab));
            WoodTag(window, "List", 1330, 32, 1548, 88, "보유 목록", 28).onClick.AddListener(() => ShowInventory(IngredientsTab));

            inventory = Place(root, "Inventory", 0, 0, ViewWidth, ViewHeight);
            Fill(inventory, new Color(0.06f, 0.03f, 0.02f, 0.6f)).raycastTarget = true;
            RectTransform sheet = Place(inventory, "Sheet", SheetLeft, SheetTop, SheetRight, SheetBottom);
            Fill(sheet, WoodDark);
            Image edge = Inset(sheet, 4, WoodEdge);
            Inset(edge.rectTransform, 6, Parchment);

            AddText(inventory, "보유 목록", 184, 90, 700, 152, headingFont, 46, Ink);
            inventoryGold = AddText(inventory, "", 1100, 92, 1490, 150, headingFont, 34, Ink, TextAnchor.MiddleRight);
            for (int t = 0; t < InventoryTabs.Length; t++)
            {
                int tab = t;
                float x0 = ListLeft + t * 196;
                inventoryTabButtons[t] = WoodTag(inventory, "Tab", x0, 162, x0 + 184, 216, InventoryTabs[t], 28);
                inventoryTabButtons[t].onClick.AddListener(() => ShowInventory(tab));
            }

            inventoryHint = AddText(inventory, "", 780, 162, ListRight, 216, bodyFont, 23, InkSoft, TextAnchor.MiddleRight);
            Fill(Place(inventory, "Rule", ListLeft, 224, ListRight, 227), WoodEdge);
            inventoryContent = Place(inventory, "Content", 0, 0, ViewWidth, ViewHeight);
            inventoryMessage = AddText(inventory, "", ListLeft, 812, 1270, 862, bodyFont, 25, Ink);
            inventoryClose = WoodTag(inventory, "Close", 1300, 810, ListRight, 864, "닫기", 28);
            inventoryClose.onClick.AddListener(HideInventory);
            inventory.gameObject.SetActive(false);
        }

        /// <summary>A small wooden sign button with a cream label.</summary>
        private Button WoodTag(RectTransform parent, string name, float x0, float y0, float x1, float y1, string label,
            int size)
        {
            RectTransform tag = Place(parent, name, x0, y0, x1, y1);
            Image tagEdge = Fill(tag, WoodEdge);
            tagEdge.raycastTarget = true;
            Image face = Inset(tag, 3, WoodDark);
            face.name = "Face";
            Text text = AddText(Stretch(face.rectTransform), label, headingFont, Px(size), Cream, TextAnchor.MiddleCenter);
            text.name = "Label";
            Button button = tag.gameObject.AddComponent<Button>();
            button.targetGraphic = tagEdge;
            ColorBlock colors = button.colors;
            colors.highlightedColor = new Color(1, 0.92f, 0.75f);
            colors.selectedColor = new Color(1, 0.92f, 0.75f);
            colors.pressedColor = new Color(0.8f, 0.8f, 0.8f);
            colors.disabledColor = new Color(0.7f, 0.7f, 0.7f, 0.6f);
            button.colors = colors;
            return button;
        }

        // ------------------------------------------------------------------ show

        private void ShowInventory(int tab)
        {
            inventoryTab = tab;
            inventoryMessage.text = "";
            RefreshInventory();
            inventory.gameObject.SetActive(true);
            inventory.SetAsLastSibling();
            Focus(inventoryTabButtons[tab]);
        }

        private void HideInventory()
        {
            inventory.gameObject.SetActive(false);
            if (window.gameObject.activeSelf && rowViews.Count > 0)
                Focus(rowViews[0].Button);
            else
                UnityEngine.EventSystems.EventSystem.current?.SetSelectedGameObject(null);
        }

        /// <summary>Escape / B closes the list. Returns true while the list is open, so nothing behind it moves.</summary>
        private bool UpdateInventory()
        {
            if (!InventoryOpen)
                return false;
            Keyboard keyboard = Keyboard.current;
            Gamepad gamepad = Gamepad.current;
            if ((keyboard != null && keyboard.escapeKey.wasPressedThisFrame) ||
                (gamepad != null && gamepad.buttonEast.wasPressedThisFrame))
                HideInventory();
            return true;
        }

        private void RefreshInventory()
        {
            for (int i = inventoryContent.childCount - 1; i >= 0; i--)
                Destroy(inventoryContent.GetChild(i).gameObject);

            inventoryGold.text = $"보유 {Pantry.Gold} G";
            for (int t = 0; t < inventoryTabButtons.Length; t++)
            {
                Image face = inventoryTabButtons[t].transform.Find("Face").GetComponent<Image>();
                face.color = t == inventoryTab ? Leaf : WoodDark;
            }

            Pantry.Shop here = ShopInView;
            inventoryHint.text = inventoryTab == RecipesTab
                ? "1인분에 드는 재료와 지금 재료로 만들 수 있는 양"
                : here != null
                    ? $"{here.Name} 물건은 여기서 바로 살 수 있어요"
                    : "가게에 들어가면 그 가게 물건을 여기서 살 수 있어요";

            if (inventoryTab == IngredientsTab)
                ShowIngredients(here);
            else if (inventoryTab == ToolsTab)
                ShowTools(here);
            else
                ShowRecipes();
        }

        // ------------------------------------------------------------------ 재료

        private void ShowIngredients(Pantry.Shop here)
        {
            var items = new List<Pantry.Item>();
            foreach (Pantry.Item item in Pantry.Items)
                if (!item.Tool && item.Recipe == null)
                    items.Add(item);

            HashSet<string> used = UsedIngredients();
            int perColumn = Mathf.CeilToInt(items.Count / 2f);
            float pitch = (ListBottom - ListTop) / perColumn, h = pitch - 6;
            float columnWidth = (ListRight - ListLeft - 20) / 2;
            for (int i = 0; i < items.Count; i++)
            {
                Pantry.Item item = items[i];
                float x0 = ListLeft + (i / perColumn) * (columnWidth + 20), x1 = x0 + columnWidth;
                float y0 = ListTop + (i % perColumn) * pitch, y1 = y0 + h;
                Fill(Place(inventoryContent, "Row", x0, y0, x1, y1), i % 2 == 0 ? RowFill : RowBand);
                Icon(item.Id, x0 + 6, y0 + 3, x0 + 70, y1 - 3);
                AddText(inventoryContent, item.Name, x0 + 78, y0, x0 + 210, y1, headingFont, 26, Ink);

                int left = Pantry.UsesLeft(item);
                bool needed = used.Contains(item.Id);
                string amount = left > 0 ? Pantry.Amount(item, left) : "없음";
                Color tone = left > 0 ? Ink : needed ? Missing : InkSoft;
                Bold(AddText(inventoryContent, amount, x0 + 210, y0, x0 + 350, y1, bodyFont, 24, tone,
                    TextAnchor.MiddleRight));
                BuyOrWhere(item, here, x0 + 362, y0 + 5, x1 - 6, y1 - 5);
            }
        }

        /// <summary>The ingredients the menus (learned or waiting for research) take.</summary>
        private static HashSet<string> UsedIngredients()
        {
            var used = new HashSet<string>();
            foreach (Business.Menu menu in Business.Menus)
                if (Business.IsUnlocked(menu) || Business.IsWaiting(menu))
                    foreach (Business.Use use in menu.Uses)
                        used.Add(use.Id);
            return used;
        }

        /// <summary>A buy button with today's price when the open shop sells the item, otherwise where it is sold.</summary>
        private void BuyOrWhere(Pantry.Item item, Pantry.Shop here, float x0, float y0, float x1, float y1)
        {
            Pantry.Shop seller = Pantry.ShopOf(item);
            if (Pantry.Owned(item))
            {
                Bold(AddText(inventoryContent, "보유 중", x0, y0, x1, y1, bodyFont, 22, Leaf, TextAnchor.MiddleRight));
                return;
            }

            if (seller == null)
                return;
            if (!Pantry.OnSale(seller, item))
            {
                Pantry.Unlock unlock = Pantry.UnlockOf(item);
                AddText(inventoryContent, $"{seller.Name} 단골 {unlock.Spend} G", x0, y0, x1, y1, bodyFont, 21, InkSoft,
                    TextAnchor.MiddleRight);
                return;
            }

            // On the shelf, but the next one waits for more spending there (화구).
            Pantry.Unlock wait = Pantry.Locked(item);
            if (wait != null)
            {
                AddText(inventoryContent, $"다음은 {seller.Name} 단골 {wait.Spend} G", x0, y0, x1, y1, bodyFont, 21, InkSoft,
                    TextAnchor.MiddleRight);
                return;
            }

            if (here != seller)
            {
                AddText(inventoryContent, $"{seller.Name} · {Pantry.PriceOf(item)} G", x0, y0, x1, y1, bodyFont, 21,
                    InkSoft, TextAnchor.MiddleRight);
                return;
            }

            float mid = x1 - 120;
            // Things that last several servings say how many one unit gives.
            int per = Pantry.UsesPer(item);
            AddText(inventoryContent, per > 1 ? $"{Pantry.PriceOf(item)} G · {per}회분" : $"{Pantry.PriceOf(item)} G", x0, y0,
                mid - 10, y1, headingFont, 24, Ink, TextAnchor.MiddleRight);
            Button buy = WoodTag(inventoryContent, "Buy", mid, y0, x1, y1, item.Once ? "사기" : "1개 사기", 22);
            buy.transform.Find("Face").GetComponent<Image>().color = Leaf;
            buy.interactable = Pantry.Gold >= Pantry.PriceOf(item);
            buy.onClick.AddListener(() => BuyFromList(item));
        }

        private void BuyFromList(Pantry.Item item)
        {
            if (!Pantry.TryBuy(item, 1, out string reason))
            {
                inventoryMessage.text = reason;
                inventoryMessage.color = Missing;
                return;
            }

            inventoryMessage.color = Leaf;
            inventoryMessage.text = item.Once
                ? $"{item.Name} 샀어요!"
                : $"{item.Name} 1개 샀어요. 이제 {Pantry.Amount(item, Pantry.UsesLeft(item))} 있어요.";
            streetGold.text = $"보유 {Pantry.Gold} G";
            if (window.gameObject.activeSelf)
            {
                // The shop window behind: the purse, and the rows in case a regular-customer reward showed up.
                RefreshGold();
                Pantry.Item keep = picked;
                BuildRows();
                Row row = rowViews.Find(r => r.Item == keep);
                Pick(row != null ? keep : rowViews[0].Item, true);
            }

            RefreshInventory();
            // The pressed button was rebuilt; keep keyboard focus on the list.
            Focus(inventoryTabButtons[inventoryTab]);
        }

        // ------------------------------------------------------------------ 조리도구

        private void ShowTools(Pantry.Shop here)
        {
            var rowsToShow = new List<(string icon, string name, string detail, Pantry.Item item)>();

            // The pans: how many sit on the burners, the burners themselves, and the two pan upgrades.
            Business.Station panStation = Business.Stations[0];
            int pans = Business.PanCount(), burners = Business.Burners(), free = Business.FreeBurners();
            rowsToShow.Add(("pan", $"{Business.PanName()} {pans}개",
                $"하루 {Business.PanLimit()}회분 (팬 하나 {Business.PerPan()}회분)" +
                (free > 0 ? $" · 빈 화구 {free}개" : burners < Business.MaxBurners ? " · 더 놓으려면 화구 추가" : ""),
                Pantry.Find("spare_pan")));
            rowsToShow.Add(("burner", $"화구 {burners} / {Business.MaxBurners}개",
                $"냄비 1 · 후라이팬 {pans}" + (free > 0 ? $" · 빈 화구 {free}" : ""), Pantry.Find("burner")));
            Pantry.Item coated = Pantry.Find("pan");
            rowsToShow.Add(("pan", coated.Name, Business.Upgraded(panStation)
                ? "쓰는 중 · 식용유 절반"
                : $"팬 하나당 하루 +{panStation.UpgradeLimit - panStation.BasicLimit}회분 · 식용유 절반", coated));
            Pantry.Item big = Pantry.Find("big_pan");
            rowsToShow.Add(("pan", big.Name, Business.BigPans()
                ? $"쓰는 중 · 팬 하나당 +{Business.BigPanBonus}회분"
                : $"팬 하나당 하루 +{Business.BigPanBonus}회분", big));

            for (int s = 1; s < Business.Stations.Length; s++)
            {
                Business.Station station = Business.Stations[s];
                Pantry.Item upgrade = Pantry.Find(station.UpgradeId);
                if (Business.Upgraded(station))
                {
                    string save = station.SaveText != null ? $" · {station.SaveText}" : "";
                    rowsToShow.Add((upgrade.Id, upgrade.Name, $"하루 {station.UpgradeLimit}{station.Unit}까지{save}", upgrade));
                }
                else if (station.BasicName != null)
                {
                    string better = $"→ {upgrade.Name}: 하루 {station.UpgradeLimit}{station.Unit}" +
                                    (station.SaveText != null ? $", {station.SaveText}" : "");
                    rowsToShow.Add((upgrade.Id, station.BasicName,
                        $"하루 {station.BasicLimit}{station.Unit}까지   {better}", upgrade));
                }
                else
                {
                    rowsToShow.Add((upgrade.Id, upgrade.Name, $"없음 · 사면 하루 {station.UpgradeLimit}{station.Unit}까지",
                        upgrade));
                }
            }

            foreach (string id in new[] { "board", "ladle" })
            {
                Pantry.Item item = Pantry.Find(id);
                rowsToShow.Add((id, item.Name, Pantry.Owned(item) ? "가게에 있음" : "없음", item));
            }

            float pitch = Mathf.Min(92, (ListBottom - ListTop) / rowsToShow.Count), h = pitch - 8;
            for (int i = 0; i < rowsToShow.Count; i++)
            {
                (string icon, string name, string detail, Pantry.Item item) = rowsToShow[i];
                float y0 = ListTop + i * pitch, y1 = y0 + h;
                Fill(Place(inventoryContent, "Row", ListLeft, y0, ListRight, y1), i % 2 == 0 ? RowFill : RowBand);
                Icon(icon, ListLeft + 8, y0 + 4, ListLeft + 92, y1 - 4);
                // Many rows: a little smaller type, so names and details stay whole.
                bool tight = h < 70;
                AddText(inventoryContent, name, ListLeft + 104, y0 + 2, ListLeft + 640, y0 + h * 0.52f, headingFont,
                    tight ? 25 : 28, Ink);
                Bold(AddText(inventoryContent, detail, ListLeft + 104, y0 + h * 0.5f, ListRight - 380, y1 - 1, bodyFont,
                    tight ? 19 : 22, InkSoft));
                BuyOrWhere(item, here, ListRight - 370, y0 + 10, ListRight - 10, y1 - 10);
            }
        }

        // ------------------------------------------------------------------ 레시피

        private void ShowRecipes()
        {
            var menus = new List<Business.Menu>();
            foreach (Business.Menu menu in Business.Menus)
                if (Business.IsUnlocked(menu) || Business.IsWaiting(menu))
                    menus.Add(menu);

            if (menus.Count == 0)
            {
                Bold(AddText(inventoryContent, "아직 배운 레시피가 없어요.", ListLeft, ListTop, ListRight, ListTop + 60,
                    bodyFont, 26, InkSoft));
                return;
            }

            float pitch = Mathf.Min(116, (ListBottom - ListTop) / menus.Count), h = pitch - 8;
            bool compact = pitch < 96;
            for (int i = 0; i < menus.Count; i++)
            {
                Business.Menu menu = menus[i];
                bool learned = Business.IsUnlocked(menu);
                float y0 = ListTop + i * pitch, y1 = y0 + h;
                Fill(Place(inventoryContent, "Row", ListLeft, y0, ListRight, y1), i % 2 == 0 ? RowFill : RowBand);
                RawImage art = Place(inventoryContent, "Dish", ListLeft + 6, y0 + 4, ListLeft + 6 + h - 8, y1 - 4).gameObject
                    .AddComponent<RawImage>();
                art.texture = Load(menu.Art);
                art.raycastTarget = false;
                if (art.texture == null)
                    art.color = Color.clear;

                float x = ListLeft + h + 8, split = y0 + h * 0.42f;
                AddText(inventoryContent, menu.Name, x, y0 + 2, x + 300, split, headingFont, compact ? 26 : 30, Ink);
                AddText(inventoryContent, learned ? $"판매가 {menu.Price} G" : "연구 대기 · 요리 수첩에서 연구", x + 300, y0 + 2,
                    ListRight - 250, split, bodyFont, 21, learned ? InkSoft : Missing);

                // "감자 1개 · 소금 1회분 · 식용유 1회분", with what is not in the pantry in red.
                var parts = new List<string>();
                int servings = int.MaxValue;
                foreach (Business.Use use in menu.Uses)
                {
                    Pantry.Item item = Pantry.Find(use.Id);
                    int left = Pantry.UsesLeft(item);
                    servings = Mathf.Min(servings, left / use.Amount);
                    string part = $"{item.Name} {Pantry.Amount(item, use.Amount)}";
                    parts.Add(left < use.Amount ? $"<color={MissingHex}>{part}</color>" : part);
                }

                Text uses = Bold(AddText(inventoryContent, "1인분 · " + string.Join(" · ", parts), x, split,
                    ListRight - 250, y1 - (compact ? 2 : h * 0.24f), bodyFont, compact ? 21 : 23, Ink));
                uses.supportRichText = true;

                var tools = new List<string>();
                string missingTool = null;
                foreach (int s in menu.Stations)
                {
                    Business.Station station = Business.Stations[s];
                    tools.Add(Business.ToolName(station));
                    if (!Business.HasTool(station))
                        missingTool = Business.ToolName(station);
                }

                if (!compact)
                    AddText(inventoryContent, "도구 · " + string.Join(", ", tools), x, y1 - h * 0.26f, ListRight - 250, y1 - 2,
                        bodyFont, 20, InkSoft);

                // How many servings the pantry allows right now.
                AddText(inventoryContent, "지금 재료로", ListRight - 240, y0 + 4, ListRight - 12, y0 + h * 0.4f, bodyFont, 20,
                    InkSoft, TextAnchor.MiddleRight);
                string can = missingTool != null ? $"{missingTool} 필요" : $"{servings}인분";
                AddText(inventoryContent, can, ListRight - 240, y0 + h * 0.38f, ListRight - 12, y1 - 4, headingFont,
                    missingTool != null ? 24 : 36, missingTool != null || servings == 0 ? Missing : Leaf,
                    TextAnchor.MiddleRight);
            }
        }

        // ------------------------------------------------------------------ pieces

        private static Text Bold(Text text)
        {
            text.fontStyle = FontStyle.Bold;
            return text;
        }

        /// <summary>An item icon fitted inside a box (icons differ in shape), or a small blank tile.</summary>
        private void Icon(string id, float x0, float y0, float x1, float y1)
        {
            Texture2D icon = Resources.Load<Texture2D>("Market/Icons/" + id);
            if (icon == null)
            {
                RectTransform box = Place(inventoryContent, "Icon", x0 + 8, y0 + 4, x1 - 8, y1 - 4);
                Fill(box, WoodEdge);
                Inset(box, 3, Parchment);
                return;
            }

            float w = x1 - x0, h = y1 - y0;
            float fit = Mathf.Min(w / icon.width, h / icon.height);
            float iw = icon.width * fit, ih = icon.height * fit, cx = (x0 + x1) / 2, cy = (y0 + y1) / 2;
            RawImage image = Place(inventoryContent, "Icon", cx - iw / 2, cy - ih / 2, cx + iw / 2, cy + ih / 2).gameObject
                .AddComponent<RawImage>();
            image.texture = icon;
            image.raycastTarget = false;
        }
    }
}
