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
    /// The side-scrolling market street: Hartz walks along the five stalls, the camera follows him, and the
    /// nearest counter offers "E 구매하기". Every stall opens the same buy window with its own art and lines.
    /// Layout is in art pixels (1672 × 941 per screen, y down) so it follows the 16:9 composition.
    /// </summary>
    public sealed partial class MarketStreet : MonoBehaviour
    {
        private const float ViewWidth = 1672, ViewHeight = 941;
        private const float Scale = 1280f / ViewWidth;

        // The street panorama (Resources/Market/Street.png, 3072 × 1024) fills the screen height.
        // Positions below are in the panorama's own pixels and converted with Art().
        private const float PanoramaWidth = 3072, PanoramaHeight = 1024;
        private const float Zoom = ViewHeight / PanoramaHeight;
        private const float StreetWidth = PanoramaWidth * Zoom;
        // Stall centers (under the name boards) from the left: cookware, produce, general store, seafood, butcher.
        private static readonly float[] StallCenters = { 550, 1120, 1690, 2240, 2790 };
        // The exit is the stone arch with the arrow sign at the far left.
        private const float ExitCenter = 130, StallReach = 260, ExitReach = 150;
        private const float WalkMin = 70, WalkMax = 3000, StartX = 330;
        // Hartz (Resources/Market/HartzWalk.png) at the panorama's scale, feet on the stone path.
        private const float HartzWidth = 122, HartzHeight = 270, Feet = 963;
        private const float WalkSpeed = 460;

        private static readonly Color Ink = new Color32(59, 38, 26, 255);
        private static readonly Color InkSoft = new Color32(112, 82, 60, 255);
        private static readonly Color Cream = new Color32(255, 240, 212, 255);
        private static readonly Color Alert = new Color32(176, 56, 40, 255);
        private static readonly Color WoodDark = new Color32(52, 32, 20, 238);
        private static readonly Color WoodEdge = new Color32(196, 144, 82, 255);
        private static readonly Color RowFill = new Color32(244, 233, 209, 255);
        private static readonly Color PickFill = new Color32(212, 210, 138, 255);

        // Item rows are 9-sliced from the window art (Resources/Market/RowNormal|RowPicked.png).
        // Borders in pixels: left, bottom, right, top. The picked row keeps its chevron in the right border.
        // Window, row and icon art is painted at 1920 px for the 1672-art-px frame.
        private const float WindowArtScale = ViewWidth / 1920f;
        private static readonly Vector4 RowBorder = new Vector4(18, 14, 18, 14);
        private static readonly Vector4 PickedBorder = new Vector4(18, 14, 64, 14);
        private const float RowGap = 8;
        private const int VisibleRows = 4;
        private static readonly Color ScrollTrackColor = new Color32(204, 174, 132, 255);
        private static readonly Color Parchment = new Color32(246, 234, 208, 255);
        private static readonly Color Leaf = new Color32(86, 110, 52, 255);
        private static readonly Color LeafLight = new Color32(150, 170, 90, 255);

        /// <summary>Where each window's painted parts sit, in art pixels (x0, y0, x1, y1).</summary>
        private sealed class WindowLayout
        {
            public float[] Gold, Items, Quantity, Total, Bubble, Close, Minus, Plus, Buy, Chat;
        }

        // Measured from Resources/Market/Windows/{shop}.png; redo these if a window image is redrawn.
        private static readonly Dictionary<string, WindowLayout> Layouts = new Dictionary<string, WindowLayout>
        {
            ["cookware"] = new WindowLayout
            {
                Gold = new float[] { 407, 213, 648, 262 }, Items = new float[] { 130, 287, 805, 656 },
                Quantity = new float[] { 255, 702, 378, 759 }, Total = new float[] { 509, 696, 805, 765 },
                Bubble = new float[] { 955, 680, 1536, 772 }, Close = new float[] { 1567, 27, 1640, 93 },
                Minus = new float[] { 181, 702, 255, 759 }, Plus = new float[] { 378, 706, 447, 759 },
                Buy = new float[] { 235, 798, 714, 878 }, Chat = new float[] { 1038, 814, 1460, 892 }
            },
            ["produce"] = new WindowLayout
            {
                Gold = new float[] { 397, 206, 642, 255 }, Items = new float[] { 119, 281, 810, 653 },
                Quantity = new float[] { 247, 693, 373, 747 }, Total = new float[] { 506, 687, 810, 753 },
                Bubble = new float[] { 959, 667, 1549, 764 }, Close = new float[] { 1572, 28, 1642, 95 },
                Minus = new float[] { 174, 693, 247, 747 }, Plus = new float[] { 373, 698, 445, 750 },
                Buy = new float[] { 226, 790, 707, 871 }, Chat = new float[] { 1030, 807, 1473, 884 }
            },
            ["general"] = new WindowLayout
            {
                Gold = new float[] { 410, 210, 637, 260 }, Items = new float[] { 140, 284, 807, 645 },
                Quantity = new float[] { 272, 680, 384, 739 }, Total = new float[] { 517, 674, 807, 745 },
                Bubble = new float[] { 968, 668, 1538, 750 }, Close = new float[] { 1570, 27, 1641, 95 },
                Minus = new float[] { 193, 680, 272, 739 }, Plus = new float[] { 384, 680, 458, 739 },
                Buy = new float[] { 233, 775, 714, 859 }, Chat = new float[] { 1047, 796, 1450, 876 }
            },
            ["seafood"] = new WindowLayout
            {
                Gold = new float[] { 398, 205, 641, 256 }, Items = new float[] { 126, 284, 805, 657 },
                Quantity = new float[] { 255, 702, 370, 757 }, Total = new float[] { 502, 696, 805, 763 },
                Bubble = new float[] { 944, 677, 1551, 769 }, Close = new float[] { 1559, 31, 1641, 101 },
                Minus = new float[] { 182, 702, 255, 757 }, Plus = new float[] { 370, 702, 441, 758 },
                Buy = new float[] { 233, 794, 700, 874 }, Chat = new float[] { 1038, 811, 1457, 884 }
            },
            ["butcher"] = new WindowLayout
            {
                Gold = new float[] { 406, 207, 654, 255 }, Items = new float[] { 136, 280, 806, 637 },
                Quantity = new float[] { 259, 684, 384, 739 }, Total = new float[] { 508, 678, 806, 745 },
                Bubble = new float[] { 958, 663, 1533, 750 }, Close = new float[] { 1570, 28, 1642, 94 },
                Minus = new float[] { 190, 684, 259, 739 }, Plus = new float[] { 384, 682, 453, 739 },
                Buy = new float[] { 241, 775, 702, 858 }, Chat = new float[] { 1027, 794, 1452, 876 }
            }
        };

        private Font headingFont;
        private Font bodyFont;
        private Action exitToTown;

        // Street
        private RectTransform street;
        private RectTransform content;
        private RectTransform hartz;
        private RectTransform prompt;
        private Text promptLabel;
        private Text streetGold;
        private Text plaqueDay;
        private float hartzX;
        private float cameraX;
        private float walkTime;
        private float? walkTarget;
        private int nearSpot = -2;

        // Buy window
        private RectTransform window;
        private RawImage windowArt;
        private Text gold;
        private RectTransform itemsView;
        private RectTransform rows;
        private RectTransform scrollTrack;
        private RectTransform scrollThumb;
        private float rowPitch;
        private int firstRow;
        private Text quantityText;
        private Text totalText;
        private Text bubble;
        private Button minusButton;
        private Button plusButton;
        private Button buyButton;
        private Button chatButton;
        private Button closeButton;
        private Button regularButton;
        private RectTransform regularPanel;
        private RectTransform regularContent;
        private Button regularClose;
        private readonly List<Row> rowViews = new List<Row>();
        private Pantry.Shop shop;
        private Pantry.Item picked;
        private int quantity = 1;
        private int chatIndex;
        private Coroutine flash;
        private readonly Dictionary<string, Texture2D> textures = new Dictionary<string, Texture2D>();
        private readonly Dictionary<string, Sprite> sprites = new Dictionary<string, Sprite>();
        private WindowLayout layout;

        private const int Exit = -1;

        private sealed class Row
        {
            public Pantry.Item Item;
            public Image Frame;
            public Button Button;
        }

        /// <summary>A row reports keyboard focus as well as clicks, so arrows also pick items.</summary>
        private sealed class SelectRelay : MonoBehaviour, ISelectHandler
        {
            public Action Selected;
            public void OnSelect(BaseEventData eventData) => Selected?.Invoke();
        }

        /// <summary>The mouse wheel over the item list scrolls it.</summary>
        private sealed class ScrollRelay : MonoBehaviour, IScrollHandler
        {
            public Action<float> Scrolled;
            public void OnScroll(PointerEventData eventData) => Scrolled?.Invoke(eventData.scrollDelta.y);
        }

        /// <summary>Clicking the street walks Hartz to that spot.</summary>
        private sealed class WalkRelay : MonoBehaviour, IPointerClickHandler
        {
            public Action<PointerEventData> Clicked;
            public void OnPointerClick(PointerEventData eventData) => Clicked?.Invoke(eventData);
        }

        /// <summary>The shop whose buy window is open, or null on the street.</summary>
        internal Pantry.Shop ShopInView => window != null && window.gameObject.activeSelf ? shop : null;

        // For the tutorial: the item's row (null while it is scrolled out of view), the picked item and the buy controls.
        internal RectTransform RowOf(string itemId)
        {
            Row row = rowViews.Find(r => r.Item != null && r.Item.Id == itemId);
            return row != null && row.Button.gameObject.activeInHierarchy ? (RectTransform)row.Button.transform : null;
        }

        internal bool IsPicked(string itemId) => picked != null && picked.Id == itemId;
        internal RectTransform[] BuyControls => new[]
            { (RectTransform)minusButton.transform, (RectTransform)plusButton.transform, (RectTransform)buyButton.transform };

        public void Setup(Font heading, Font body)
        {
            headingFont = heading;
            bodyFont = body;
            Build();
        }

        /// <summary>Hartz enters through the left arch.</summary>
        public void Open(Action toTown)
        {
            exitToTown = toTown;
            gameObject.SetActive(true);
            window.gameObject.SetActive(false);
            hartzX = StartX;
            walkTarget = null;
            cameraX = TargetCamera();
            nearSpot = -2;
            streetGold.text = $"보유 {Pantry.Gold} G";
            plaqueDay.text = DayName();
            inventory.gameObject.SetActive(false);
            EventSystem.current?.SetSelectedGameObject(null);
            Layout();
        }

        /// <summary>The day on the market plaque: "오픈 1일 전" before the opening, then "개업 첫날", "영업 3일차" …</summary>
        private static string DayName() => Business.IsOpen ? Business.DayTitle(Business.Day) : OpeningDay.Day;

        private void OnDestroy()
        {
            foreach (Sprite sprite in sprites.Values)
                if (sprite != null)
                    Destroy(sprite);
            foreach (Texture2D texture in textures.Values)
                if (texture != null)
                    Resources.UnloadAsset(texture);
        }

        // ------------------------------------------------------------------ street

        private void Update()
        {
            if (UpdateInventory())
                return;

            if (window.gameObject.activeSelf)
            {
                UpdateWindow();
                return;
            }

            Keyboard keyboard = Keyboard.current;
            Gamepad gamepad = Gamepad.current;
            float axis = 0;
            if (keyboard != null)
            {
                if (keyboard.aKey.isPressed || keyboard.leftArrowKey.isPressed) axis -= 1;
                if (keyboard.dKey.isPressed || keyboard.rightArrowKey.isPressed) axis += 1;
            }

            if (gamepad != null)
            {
                float stick = gamepad.leftStick.x.ReadValue() + gamepad.dpad.x.ReadValue();
                if (Mathf.Abs(stick) > 0.25f)
                    axis += Mathf.Sign(stick);
            }

            axis = Mathf.Clamp(axis, -1, 1);
            float step = WalkSpeed * Time.unscaledDeltaTime;
            float moved = 0;
            if (axis != 0)
            {
                walkTarget = null;
                moved = axis * step;
            }
            else if (walkTarget.HasValue)
            {
                float gap = walkTarget.Value - hartzX;
                moved = Mathf.Clamp(gap, -step, step);
                if (Mathf.Abs(gap) <= step)
                    walkTarget = null;
            }

            hartzX = Mathf.Clamp(hartzX + moved, WalkMin, WalkMax);
            if (moved != 0)
            {
                walkTime += Time.unscaledDeltaTime;
                hartz.localScale = new Vector3(moved < 0 ? -1 : 1, 1, 1);
            }
            else
            {
                walkTime = 0;
            }

            cameraX = Mathf.Lerp(cameraX, TargetCamera(), 1 - Mathf.Exp(-10 * Time.unscaledDeltaTime));
            Layout();

            bool interact = (keyboard != null && (keyboard.eKey.wasPressedThisFrame ||
                                                  keyboard.enterKey.wasPressedThisFrame ||
                                                  keyboard.spaceKey.wasPressedThisFrame)) ||
                            (gamepad != null && gamepad.buttonSouth.wasPressedThisFrame);
            if (interact && nearSpot != -2)
                Interact(nearSpot);
        }

        private float TargetCamera() => Mathf.Clamp(Art(hartzX) - ViewWidth * 0.5f, 0, StreetWidth - ViewWidth);

        private static float Art(float panoramaPixels) => panoramaPixels * Zoom;

        private void Layout()
        {
            content.anchorMin = new Vector2(-cameraX / ViewWidth, 0);
            content.anchorMax = new Vector2((StreetWidth - cameraX) / ViewWidth, 1);

            // A light bob while walking.
            float bob = walkTime > 0 ? Mathf.Abs(Mathf.Sin(walkTime * 11f)) * 5 : 0;
            float top = Feet - HartzHeight - bob;
            SetStreetRect(hartz, Art(hartzX - HartzWidth * 0.5f), Art(top), Art(hartzX + HartzWidth * 0.5f),
                Art(top + HartzHeight));
            // The prompt floats over Hartz's head, like a speech bubble.
            SetStreetRect(prompt, Art(hartzX - 123), Art(top - 89), Art(hartzX + 123), Art(top - 25));

            // Only the nearest counter (or the exit arch) in reach shows its prompt.
            int best = -2;
            float bestDistance = float.MaxValue;
            float exitDistance = Mathf.Abs(hartzX - ExitCenter);
            if (exitDistance < ExitReach)
            {
                best = Exit;
                bestDistance = exitDistance;
            }

            for (int i = 0; i < Pantry.Shops.Length; i++)
            {
                float distance = Mathf.Abs(hartzX - StallCenters[i]);
                if (distance < StallReach && distance < bestDistance)
                {
                    best = i;
                    bestDistance = distance;
                }
            }

            if (best == nearSpot)
                return;

            nearSpot = best;
            prompt.gameObject.SetActive(best != -2);
            if (best == Exit)
                promptLabel.text = "도심으로";
            else if (best >= 0)
                promptLabel.text = "구매하기";
        }

        private void Interact(int spot)
        {
            if (spot == Exit)
            {
                gameObject.SetActive(false);
                exitToTown?.Invoke();
                return;
            }

            OpenShop(Pantry.Shops[spot]);
        }

        private void WalkTo(PointerEventData eventData)
        {
            if (window.gameObject.activeSelf)
                return;

            if (!RectTransformUtility.ScreenPointToLocalPointInRectangle(content, eventData.position,
                    eventData.pressEventCamera, out Vector2 local))
                return;

            Rect rect = content.rect;
            walkTarget = Mathf.InverseLerp(rect.xMin, rect.xMax, local.x) * PanoramaWidth;
        }

        // ------------------------------------------------------------------ buy window

        private void OpenShop(Pantry.Shop target)
        {
            shop = target;
            windowArt.texture = Load("Market/Windows/" + shop.Id);
            ApplyLayout();
            window.gameObject.SetActive(true);
            prompt.gameObject.SetActive(false);
            nearSpot = -2;
            chatIndex = 0;
            bubble.text = shop.Greeting;
            regularPanel.gameObject.SetActive(false);
            BuildRows();
            Pick(rowViews[0].Item, true);
            RefreshGold();
            Focus(rowViews[0].Button);
        }

        private void CloseShop()
        {
            window.gameObject.SetActive(false);
            streetGold.text = $"보유 {Pantry.Gold} G";
            EventSystem.current?.SetSelectedGameObject(null);
            Layout();
        }

        private void UpdateWindow()
        {
            Keyboard keyboard = Keyboard.current;
            Gamepad gamepad = Gamepad.current;
            if ((keyboard != null && keyboard.escapeKey.wasPressedThisFrame) ||
                (gamepad != null && gamepad.buttonEast.wasPressedThisFrame))
            {
                // Back closes the rewards panel first, then the shop.
                if (regularPanel.gameObject.activeSelf)
                    HideRegular();
                else
                    CloseShop();
                return;
            }

            if (regularPanel.gameObject.activeSelf)
                return;

            // Left and right change the amount while an item row has focus.
            GameObject selected = EventSystem.current != null ? EventSystem.current.currentSelectedGameObject : null;
            bool onRow = rowViews.Exists(row => row.Button.gameObject == selected);
            if (!onRow)
                return;

            int change = 0;
            if (keyboard != null)
            {
                if (keyboard.leftArrowKey.wasPressedThisFrame || keyboard.aKey.wasPressedThisFrame) change--;
                if (keyboard.rightArrowKey.wasPressedThisFrame || keyboard.dKey.wasPressedThisFrame) change++;
            }

            if (gamepad != null)
            {
                if (gamepad.dpad.left.wasPressedThisFrame) change--;
                if (gamepad.dpad.right.wasPressedThisFrame) change++;
            }

            if (change != 0)
                SetQuantity(quantity + change);
        }

        private void BuildRows()
        {
            for (int i = rows.childCount - 1; i >= 0; i--)
                Destroy(rows.GetChild(i).gameObject);
            rowViews.Clear();

            // Rows keep the painted size: four fit the window, longer lists scroll.
            // Regular-customer rewards only show once enough was spent here.
            List<Pantry.Item> onSale = Pantry.OnSale(shop);
            int count = onSale.Count;
            float left = layout.Items[0], top = layout.Items[1], right = layout.Items[2], bottom = layout.Items[3];
            rowPitch = (bottom - top + RowGap) / VisibleRows;
            float height = rowPitch - RowGap;
            firstRow = 0;
            Row previous = null;
            for (int i = 0; i < count; i++)
            {
                Pantry.Item item = onSale[i];
                float y0 = top + i * rowPitch, y1 = y0 + height;
                var row = new Row { Item = item };
                RectTransform rect = Place(rows, item.Name, left, y0, right, y1);
                row.Frame = rect.gameObject.AddComponent<Image>();
                row.Frame.pixelsPerUnitMultiplier = 1 / (Scale * WindowArtScale);
                row.Button = rect.gameObject.AddComponent<Button>();
                row.Button.transition = Selectable.Transition.None;
                rect.gameObject.AddComponent<SelectRelay>().Selected = () => Pick(item, false);
                row.Button.onClick.AddListener(() => Pick(item, false));

                Texture2D icon = Load(Pantry.IconPath(item));
                if (icon != null)
                {
                    float iw = icon.width * WindowArtScale, ih = icon.height * WindowArtScale;
                    float fit = Mathf.Min(1, Mathf.Min(130f / iw, (height - 14) / ih));
                    float w = iw * fit, h = ih * fit, cx = left + 95, cy = (y0 + y1) * 0.5f;
                    RawImage image = Place(rows, "Icon", cx - w * 0.5f, cy - h * 0.5f, cx + w * 0.5f, cy + h * 0.5f)
                        .gameObject.AddComponent<RawImage>();
                    image.texture = icon;
                    image.raycastTarget = false;
                }

                AddText(rows, item.Name, left + 176, y0, right - 240, y1, headingFont, 38, Ink);
                // A tool whose next one waits for more spending here shows what it waits for instead of a price.
                Pantry.Unlock wait = Pantry.Locked(item);
                if (wait != null)
                    AddText(rows, $"단골 {wait.Spend} G", right - 260, y0, right - 66, y1, headingFont, 28, InkSoft,
                        TextAnchor.MiddleRight);
                else
                    AddText(rows, $"{Pantry.PriceOf(item)} G", right - 240, y0, right - 66, y1, headingFont, 38, Ink,
                        TextAnchor.MiddleRight);

                if (previous != null)
                    Link(previous.Button, row.Button);
                previous = row;
                rowViews.Add(row);
            }

            Link(previous.Button, buyButton);
            if (regularButton.gameObject.activeSelf)
                Link(regularButton, rowViews[0].Button);
            Navigation buy = buyButton.navigation;
            buy.mode = Navigation.Mode.Explicit;
            buy.selectOnRight = chatButton;
            buyButton.navigation = buy;
            chatButton.navigation = new Navigation
            {
                mode = Navigation.Mode.Explicit, selectOnLeft = buyButton, selectOnUp = closeButton
            };
            closeButton.navigation = new Navigation
            {
                mode = Navigation.Mode.Explicit, selectOnDown = chatButton, selectOnLeft = rowViews[0].Button
            };
            PositionRows();
        }

        private void ScrollRows(int step)
        {
            firstRow = Mathf.Clamp(firstRow + step, 0, Mathf.Max(0, rowViews.Count - VisibleRows));
            PositionRows();
        }

        /// <summary>Slides the row list under the item area's mask and sizes the scroll thumb.</summary>
        private void PositionRows()
        {
            float[] box = layout.Items;
            float width = box[2] - box[0], height = box[3] - box[1];
            // The list is laid out in window coordinates, so it spans the whole window around the item area.
            float shift = firstRow * rowPitch / height;
            rows.anchorMin = new Vector2(-box[0] / width, (box[3] - ViewHeight) / height + shift);
            rows.anchorMax = new Vector2((ViewWidth - box[0]) / width, box[3] / height + shift);
            rows.offsetMin = Vector2.zero;
            rows.offsetMax = Vector2.zero;

            int count = rowViews.Count;
            bool scrolls = count > VisibleRows;
            scrollTrack.gameObject.SetActive(scrolls);
            if (!scrolls)
                return;

            SetRect(scrollTrack, new[] { box[2] + 6, box[1] + 8, box[2] + 13, box[3] - 8 });
            scrollThumb.anchorMin = new Vector2(0, 1 - (float)(firstRow + VisibleRows) / count);
            scrollThumb.anchorMax = new Vector2(1, 1 - (float)firstRow / count);
        }

        /// <summary>Selects an item; a newly picked item starts at a quantity of 1.</summary>
        private void Pick(Pantry.Item item, bool force)
        {
            if (item == picked && !force)
                return;

            int index = rowViews.FindIndex(row => row.Item == item);
            if (index >= 0 && index < firstRow)
                ScrollRows(index - firstRow);
            else if (index >= firstRow + VisibleRows)
                ScrollRows(index - (firstRow + VisibleRows - 1));

            picked = item;
            foreach (Row row in rowViews)
            {
                bool on = row.Item == item;
                Sprite frame = on ? RowSprite("Market/RowPicked", PickedBorder) : RowSprite("Market/RowNormal", RowBorder);
                row.Frame.sprite = frame;
                row.Frame.type = Image.Type.Sliced;
                // Without the art, fall back to flat colors.
                row.Frame.color = frame != null ? Color.white : on ? PickFill : RowFill;
            }

            SetQuantity(1);
            // At the cookware stall the merchant says what a tool does and how the kitchen stands.
            string pitch = force ? null : Business.ToolPitch(item);
            if (pitch != null)
                bubble.text = pitch;
        }

        private void SetQuantity(int value)
        {
            // Cookware and recipes are bought one at a time and only once.
            quantity = Mathf.Clamp(value, 1, picked != null && picked.Once ? 1 : 99);
            quantityText.text = quantity.ToString();
            Pantry.Unlock wait = picked != null ? Pantry.Locked(picked) : null;
            totalText.text = wait != null ? $"단골 {wait.Spend} G부터" : $"합계  {Pantry.PriceOf(picked) * quantity} G";
        }

        private void Buy()
        {
            int spentBefore = Pantry.Spent(shop);
            Pantry.Item bought = picked;
            if (Pantry.TryBuy(bought, quantity, out string reason))
            {
                if (bought.Recipe != null)
                    bubble.text = $"{bought.Name}, 여기 있어! 가게 요리 수첩에 적어 두고 연구해 봐.";
                else if (bought.Gives != null)
                    bubble.text = $"{bought.Name}, 여기 있어! 쓰는 법이랑 레시피도 같이 넣어 줄게.";
                else if (bought.Id == "burner")
                    bubble.text = $"화구 하나 더 놓았어! 이제 화구 {Business.Burners()}개, 빈 화구에 후라이팬을 올려 봐.";
                else if (bought.Id == "spare_pan")
                    bubble.text = $"후라이팬 하나 더! 이제 {Business.PanCount()}개라 하루 {Business.PanLimit()}회분까지 부칠 수 있어.";
                else if (bought.Tool)
                    bubble.text = $"{bought.Name}, 여기 있어! 아껴 써.";
                else
                    bubble.text = $"{bought.Name} {quantity}개, 여기 있어! 고마워.";
                RefreshGold();

                // Spending enough here opens a regular-customer reward: the merchant shows it right away.
                if (bought.Step > 0)
                {
                    BuildRows();
                    Pick(bought, true);
                    Row same = rowViews.Find(r => r.Item == bought);
                    Focus(same != null ? same.Button : rowViews[0].Button);
                }

                // Rewards this purchase reached: a new item on the shelf, or the next 화구.
                bool reached = false;
                foreach (Pantry.Unlock unlock in Rewards(shop))
                    if (unlock.Spend > spentBefore && unlock.Spend <= Pantry.Spent(shop))
                    {
                        reached = true;
                        if (unlock.Line.Length > 0)
                            bubble.text = unlock.Line;
                    }

                if (reached)
                {
                    BuildRows();
                    Pick(bought, true);
                    Row row = rowViews.Find(r => r.Item == bought);
                    Focus(row != null ? row.Button : rowViews[0].Button);
                }

                return;
            }

            bubble.text = reason;
            if (flash != null)
                StopCoroutine(flash);
            flash = StartCoroutine(FlashGold());
        }

        private void Chat()
        {
            // The picked item and quantity stay as they are.
            bubble.text = shop.Chats[chatIndex % shop.Chats.Length];
            chatIndex++;
        }

        private void RefreshGold() => gold.text = $"보유 {Pantry.Gold} G";

        // ------------------------------------------------------------------ regular-customer rewards

        /// <summary>The shop's rewards that need spending, cheapest first.</summary>
        private static List<Pantry.Unlock> Rewards(Pantry.Shop target)
        {
            var list = new List<Pantry.Unlock>();
            foreach (Pantry.Unlock unlock in Pantry.Unlocks)
                if (unlock.ShopId == target.Id && unlock.Spend > 0)
                    list.Add(unlock);
            list.Sort((a, b) => a.Spend.CompareTo(b.Spend));
            return list;
        }

        private void ShowRegular()
        {
            RefreshRegular();
            regularPanel.gameObject.SetActive(true);
            regularPanel.SetAsLastSibling();
            Focus(regularClose);
        }

        private void HideRegular()
        {
            regularPanel.gameObject.SetActive(false);
            Focus(regularButton.gameObject.activeSelf ? regularButton : (Selectable)buyButton);
        }

        /// <summary>
        /// Total spent here on a gauge with a marker per reward, and the rewards below it: on sale, bought, or
        /// how much more to spend.
        /// </summary>
        private void RefreshRegular()
        {
            for (int i = regularContent.childCount - 1; i >= 0; i--)
                Destroy(regularContent.GetChild(i).gameObject);

            List<Pantry.Unlock> rewards = Rewards(shop);
            int spent = Pantry.Spent(shop);
            int max = rewards.Count > 0 ? rewards[rewards.Count - 1].Spend : 1;

            AddText(regularContent, $"{shop.Name} 단골 혜택", 380, 92, 1290, 148, headingFont, 42, Ink,
                TextAnchor.MiddleCenter);

            // Total so far, then the gauge.
            AddText(regularContent, "지금까지 이 가게에서 산 금액", 400, 166, 900, 206, bodyFont, 26, InkSoft);
            AddText(regularContent, $"{spent} G", 900, 158, 1270, 214, headingFont, 44, Ink, TextAnchor.MiddleRight);

            const float BarLeft = 420, BarRight = 1250, BarTop = 276, BarBottom = 300;
            RectTransform track = Place(regularContent, "Gauge", BarLeft, BarTop, BarRight, BarBottom);
            Fill(track, WoodEdge);
            Image back = Inset(track, 3, ScrollTrackColor);
            float k = Mathf.Clamp01(spent / (float)max);
            if (k > 0)
            {
                RectTransform bar = Stretch(back.rectTransform);
                bar.anchorMax = new Vector2(k, 1);
                Fill(bar, Leaf);
            }

            // The start and a marker per reward along the gauge.
            AddText(regularContent, "0 G", BarLeft - 40, BarBottom + 8, BarLeft + 40, BarBottom + 40, bodyFont, 20,
                InkSoft, TextAnchor.MiddleCenter);
            foreach (Pantry.Unlock reward in rewards)
            {
                float x = Mathf.Lerp(BarLeft, BarRight, reward.Spend / (float)max);
                bool reached = spent >= reward.Spend;
                RectTransform mark = Place(regularContent, "Marker", x - 15, (BarTop + BarBottom) * 0.5f - 15, x + 15,
                    (BarTop + BarBottom) * 0.5f + 15);
                mark.localRotation = Quaternion.Euler(0, 0, 45);
                Fill(mark, WoodDark);
                Inset(mark, 3, reached ? LeafLight : Parchment);
                AddText(regularContent, $"{reward.Spend} G", x - 70, BarTop - 44, x + 70, BarTop - 12, headingFont, 24,
                    reached ? Leaf : InkSoft, TextAnchor.MiddleCenter);
            }

            // Rewards, one row each; a longer list (the cookware stall's 화구) packs the rows closer.
            const float RowsTop = 356, RowsBottom = 800;
            float pitch = Mathf.Min(104, (RowsBottom - RowsTop) / Mathf.Max(1, rewards.Count));
            float h = pitch - 10;
            float y = RowsTop;
            foreach (Pantry.Unlock reward in rewards)
            {
                Pantry.Item item = Pantry.Find(reward.ItemId);
                bool reached = spent >= reward.Spend;
                // A tool bought several times has a reward per purchase.
                bool tiered = item.Max > 1;
                RectTransform row = Place(regularContent, "Reward", 400, y, 1270, y + h);
                Fill(row, reached ? new Color32(226, 226, 170, 255) : RowFill);
                Texture2D icon = Load(Pantry.IconPath(item));
                float side = h - 18;
                if (icon != null)
                {
                    RawImage image = Place(regularContent, "Icon", 414, y + 9, 414 + side, y + 9 + side).gameObject
                        .AddComponent<RawImage>();
                    image.texture = icon;
                    image.raycastTarget = false;
                }
                else
                {
                    // No icon yet: a small sealed box keeps the row's rhythm.
                    RectTransform box = Place(regularContent, "Icon", 422, y + 17, 406 + side, y + 1 + side);
                    Fill(box, WoodEdge);
                    Inset(box, 3, Parchment);
                    AddText(box, "?", 0, 0, ViewWidth, ViewHeight, headingFont, 30, InkSoft,
                        TextAnchor.MiddleCenter);
                }

                string kind = item.Recipe != null ? "레시피" : item.Gives != null ? "조리도구 · 레시피 포함" : "조리도구";
                string name = tiered && item.Id == "burner"
                    ? $"{item.Name} · {Business.StartBurners + reward.Nth}번째 화구"
                    : item.Name;
                string when = tiered && reward.Nth > 1 ? "설치 가능" : "진열";
                float split = y + h * 0.54f;
                AddText(regularContent, name, 504, y + 4, 960, split, headingFont, h < 90 ? 28 : 32, Ink);
                AddText(regularContent, $"{kind} · {reward.Spend} G 달성 시 {when}", 504, split, 960, y + h - 4, bodyFont,
                    h < 90 ? 19 : 21, InkSoft);

                string state;
                Color color;
                if (tiered ? Pantry.Count(item) >= reward.Nth : Pantry.Owned(item))
                {
                    state = "구매 완료";
                    color = InkSoft;
                }
                else if (reached)
                {
                    // The list price of that purchase (each 화구 costs more than the one before).
                    int price = tiered ? item.Price + item.Step * (reward.Nth - 1) : Pantry.PriceOf(item);
                    state = $"판매 중 · {price} G";
                    color = Leaf;
                }
                else
                {
                    state = $"{reward.Spend - spent} G 남음";
                    color = Alert;
                }

                AddText(regularContent, state, 960, y + 4, 1252, y + h - 4, headingFont, 28, color, TextAnchor.MiddleRight);
                y += pitch;
            }

            AddText(regularContent, "이 가게에서 산 금액이 쌓이면, 상인이 특별한 물건을 진열대에 올려 줘요.", 400, 818, 1060, 858,
                bodyFont, 21, InkSoft);
        }

        private IEnumerator FlashGold()
        {
            for (float t = 0; t < 0.9f; t += Time.unscaledDeltaTime)
            {
                gold.color = Color.Lerp(Alert, Ink, t / 0.9f);
                yield return null;
            }

            gold.color = Ink;
            flash = null;
        }

        // ------------------------------------------------------------------ build

        private void Build()
        {
            var root = (RectTransform)transform;
            root.gameObject.AddComponent<RectMask2D>();
            BuildStreet(root);
            BuildWindow(root);
            BuildInventory(root);
        }

        private void BuildStreet(RectTransform root)
        {
            street = Place(root, "Street", 0, 0, ViewWidth, ViewHeight);
            content = (RectTransform)new GameObject("Street Content", typeof(RectTransform)).transform;
            content.SetParent(street, false);
            content.offsetMin = Vector2.zero;
            content.offsetMax = Vector2.zero;

            RawImage panorama = StreetImage("Street", "Market/Street", 0, 0, StreetWidth, ViewHeight);
            panorama.raycastTarget = true;
            panorama.gameObject.AddComponent<WalkRelay>().Clicked = WalkTo;

            hartz = StreetImage("Hartz", "Market/HartzWalk", 0, 0, 1, 1).rectTransform;

            // Prompt: a small wooden sign with an E key cap; it can be tapped too.
            prompt = Place(content, "Prompt", 0, 0, 1, 1, StreetWidth);
            Fill(prompt, WoodEdge).raycastTarget = true;
            Image face = Inset(prompt, 3, WoodDark);
            RectTransform key = (RectTransform)new GameObject("Key", typeof(RectTransform)).transform;
            key.SetParent(face.rectTransform, false);
            key.anchorMin = new Vector2(0.04f, 0.16f);
            key.anchorMax = new Vector2(0.04f, 0.84f);
            key.pivot = new Vector2(0, 0.5f);
            key.sizeDelta = new Vector2(36 * Scale, 0);
            Fill(key, Cream);
            AddText(Stretch(key), "E", headingFont, Px(30), Ink, TextAnchor.MiddleCenter);
            RectTransform label = Stretch(face.rectTransform);
            label.offsetMin = new Vector2(48 * Scale, 0);
            label.offsetMax = new Vector2(-6 * Scale, 0);
            promptLabel = AddText(label, "", headingFont, Px(30), Cream, TextAnchor.MiddleCenter);
            // A small tail pointing down at Hartz.
            var tail = (RectTransform)new GameObject("Tail", typeof(RectTransform)).transform;
            tail.SetParent(prompt, false);
            tail.SetAsFirstSibling();
            tail.anchorMin = tail.anchorMax = new Vector2(0.5f, 0);
            tail.sizeDelta = Vector2.one * 18 * Scale;
            tail.localRotation = Quaternion.Euler(0, 0, 45);
            Fill(tail, WoodEdge);
            Button tap = prompt.gameObject.AddComponent<Button>();
            tap.transition = Selectable.Transition.None;
            tap.navigation = new Navigation { mode = Navigation.Mode.None };
            tap.onClick.AddListener(() =>
            {
                if (nearSpot != -2)
                    Interact(nearSpot);
            });
            prompt.gameObject.SetActive(false);

            // The plaque at the top left is painted into the panorama (its lettering erased) and scrolls with it;
            // its two lines are written here, so the day is always today's.
            PlaqueText("시장", 58, 114, 50);
            plaqueDay = PlaqueText("", 118, 182, 50);

            // The purse stays fixed in the corner.
            RectTransform purse = Place(street, "Purse", 1420, 28, 1648, 84);
            Fill(purse, WoodEdge);
            Image purseFace = Inset(purse, 3, WoodDark);
            streetGold = AddText(Stretch(purseFace.rectTransform), "", headingFont, Px(28), Cream,
                TextAnchor.MiddleCenter);
        }

        /// <summary>A line on the market plaque, between panorama rows y0 and y1, in the plaque's cream lettering.</summary>
        private Text PlaqueText(string value, float y0, float y1, int size)
        {
            const float Left = 196, Right = 492;
            RectTransform rect = Place(content, "Plaque Text", Art(Left), Art(y0), Art(Right), Art(y1), StreetWidth);
            Text text = AddText(rect, value, headingFont, Px(size * Zoom), Cream, TextAnchor.MiddleCenter);
            var shadow = text.gameObject.AddComponent<Shadow>();
            shadow.effectColor = new Color32(36, 20, 12, 200);
            shadow.effectDistance = new Vector2(1.5f, -1.5f);
            return text;
        }

        private void BuildWindow(RectTransform root)
        {
            window = Place(root, "Buy Window", 0, 0, ViewWidth, ViewHeight);
            windowArt = window.gameObject.AddComponent<RawImage>();
            windowArt.raycastTarget = true;

            gold = AddText(window, "", 408, 204, 640, 254, headingFont, 34, Ink);
            // The item area masks the row list, which scrolls when a shop has more than four items.
            itemsView = Place(window, "Items", 0, 0, ViewWidth, ViewHeight);
            itemsView.gameObject.AddComponent<RectMask2D>();
            Fill(itemsView, Color.clear).raycastTarget = true;
            itemsView.gameObject.AddComponent<ScrollRelay>().Scrolled = delta => ScrollRows(delta > 0 ? -1 : 1);
            rows = Stretch(itemsView);
            rows.name = "Rows";
            scrollTrack = Place(window, "Scroll Bar", 0, 0, 1, 1);
            Fill(scrollTrack, ScrollTrackColor);
            scrollThumb = Stretch(scrollTrack);
            Fill(scrollThumb, InkSoft);
            quantityText = AddText(window, "1", 270, 680, 382, 736, headingFont, 38, Ink, TextAnchor.MiddleCenter);
            totalText = AddText(window, "", 528, 678, 780, 738, headingFont, 38, Ink, TextAnchor.MiddleCenter);
            bubble = AddText(window, "", 968, 674, 1540, 752, headingFont, 34, Ink, TextAnchor.MiddleCenter);
            bubble.resizeTextMinSize = Px(18);

            // Positions are placeholders; ApplyLayout moves everything onto the open shop's art.
            minusButton = AddArtButton(window, "Minus", 192, 678, 268, 738);
            minusButton.onClick.AddListener(() => SetQuantity(quantity - 1));
            plusButton = AddArtButton(window, "Plus", 383, 678, 458, 738);
            plusButton.onClick.AddListener(() => SetQuantity(quantity + 1));
            buyButton = AddArtButton(window, "Buy", 245, 765, 720, 870);
            buyButton.onClick.AddListener(Buy);
            chatButton = AddArtButton(window, "Chat", 1040, 785, 1455, 885);
            chatButton.onClick.AddListener(Chat);
            closeButton = AddArtButton(window, "Close", 1557, 15, 1652, 105);
            closeButton.onClick.AddListener(CloseShop);
            minusButton.navigation = new Navigation { mode = Navigation.Mode.None };
            plusButton.navigation = new Navigation { mode = Navigation.Mode.None };

            // A small wooden tag beside the purse opens the regular-customer rewards.
            RectTransform tag = Place(window, "Regular", 660, 210, 790, 258);
            Image tagEdge = Fill(tag, WoodEdge);
            tagEdge.raycastTarget = true;
            Image tagFace = Inset(tag, 3, WoodDark);
            AddText(Stretch(tagFace.rectTransform), "★ 단골 혜택", headingFont, Px(22), Cream, TextAnchor.MiddleCenter);
            regularButton = tag.gameObject.AddComponent<Button>();
            regularButton.targetGraphic = tagEdge;
            ColorBlock tagColors = regularButton.colors;
            tagColors.highlightedColor = new Color(1, 0.92f, 0.75f);
            tagColors.selectedColor = new Color(1, 0.92f, 0.75f);
            tagColors.pressedColor = new Color(0.8f, 0.8f, 0.8f);
            regularButton.colors = tagColors;
            regularButton.onClick.AddListener(ShowRegular);

            // The rewards panel sits over the whole window and blocks it while open.
            regularPanel = Place(window, "Regular Rewards", 0, 0, ViewWidth, ViewHeight);
            Fill(regularPanel, new Color(0.06f, 0.03f, 0.02f, 0.55f)).raycastTarget = true;
            RectTransform sheet = Place(regularPanel, "Sheet", 356, 70, 1316, 880);
            Fill(sheet, WoodDark);
            Image sheetEdge = Inset(sheet, 4, WoodEdge);
            Inset(sheetEdge.rectTransform, 6, Parchment);
            regularContent = Place(regularPanel, "Content", 0, 0, ViewWidth, ViewHeight);
            RectTransform closeTag = Place(regularPanel, "Close", 1104, 810, 1284, 866);
            Image closeEdge = Fill(closeTag, WoodEdge);
            closeEdge.raycastTarget = true;
            Image closeFace = Inset(closeTag, 3, WoodDark);
            AddText(Stretch(closeFace.rectTransform), "닫기", headingFont, Px(28), Cream, TextAnchor.MiddleCenter);
            regularClose = closeTag.gameObject.AddComponent<Button>();
            regularClose.targetGraphic = closeEdge;
            regularClose.colors = tagColors;
            regularClose.navigation = new Navigation { mode = Navigation.Mode.None };
            regularClose.onClick.AddListener(HideRegular);
            regularPanel.gameObject.SetActive(false);

            window.gameObject.SetActive(false);
        }

        private void ApplyLayout()
        {
            if (!Layouts.TryGetValue(shop.Id, out layout))
                layout = Layouts["produce"];

            SetRect(gold.rectTransform, layout.Gold);
            SetRect(itemsView, layout.Items);
            SetRect(quantityText.rectTransform, layout.Quantity);
            SetRect(totalText.rectTransform, layout.Total);
            SetRect(bubble.rectTransform, layout.Bubble);
            SetRect((RectTransform)minusButton.transform, layout.Minus);
            SetRect((RectTransform)plusButton.transform, layout.Plus);
            SetRect((RectTransform)buyButton.transform, layout.Buy);
            SetRect((RectTransform)chatButton.transform, layout.Chat);
            SetRect((RectTransform)closeButton.transform, layout.Close);

            // The rewards tag sits just right of the purse; shops without rewards don't show it.
            float[] purse = layout.Gold;
            SetRect((RectTransform)regularButton.transform,
                new[] { purse[2] + 12, purse[1] + 2, purse[2] + 142, purse[3] - 2 });
            regularButton.gameObject.SetActive(Rewards(shop).Count > 0);
        }

        // ------------------------------------------------------------------ helpers

        private static void SetRect(RectTransform rect, float[] box)
        {
            rect.anchorMin = new Vector2(box[0] / ViewWidth, 1 - box[3] / ViewHeight);
            rect.anchorMax = new Vector2(box[2] / ViewWidth, 1 - box[1] / ViewHeight);
            rect.offsetMin = Vector2.zero;
            rect.offsetMax = Vector2.zero;
        }

        private Sprite RowSprite(string resource, Vector4 border)
        {
            if (sprites.TryGetValue(resource, out Sprite cached))
                return cached;

            Texture2D texture = Load(resource);
            Sprite sprite = texture == null
                ? null
                : Sprite.Create(texture, new Rect(0, 0, texture.width, texture.height), new Vector2(0.5f, 0.5f), 100,
                    0, SpriteMeshType.FullRect, border);
            sprites[resource] = sprite;
            return sprite;
        }

        private RawImage StreetImage(string name, string resource, float x0, float y0, float x1, float y1)
        {
            RawImage image = Place(content, name, x0, y0, x1, y1, StreetWidth).gameObject.AddComponent<RawImage>();
            image.texture = Load(resource);
            image.raycastTarget = false;
            return image;
        }

        private static void SetStreetRect(RectTransform rect, float x0, float y0, float x1, float y1)
        {
            rect.anchorMin = new Vector2(x0 / StreetWidth, 1 - y1 / ViewHeight);
            rect.anchorMax = new Vector2(x1 / StreetWidth, 1 - y0 / ViewHeight);
            rect.offsetMin = Vector2.zero;
            rect.offsetMax = Vector2.zero;
        }

        private Texture2D Load(string resource)
        {
            if (textures.TryGetValue(resource, out Texture2D cached))
                return cached;

            var texture = Resources.Load<Texture2D>(resource);
            if (texture == null)
                Debug.LogWarning($"Missing Resources/{resource}.png", this);
            textures[resource] = texture;
            return texture;
        }

        private static int Px(float artPixels) => Mathf.Max(1, Mathf.RoundToInt(artPixels * Scale));

        private static RectTransform Place(RectTransform parent, string name, float x0, float y0, float x1, float y1,
            float width = ViewWidth)
        {
            var child = (RectTransform)new GameObject(name, typeof(RectTransform)).transform;
            child.SetParent(parent, false);
            child.anchorMin = new Vector2(x0 / width, 1 - y1 / ViewHeight);
            child.anchorMax = new Vector2(x1 / width, 1 - y0 / ViewHeight);
            child.offsetMin = Vector2.zero;
            child.offsetMax = Vector2.zero;
            return child;
        }

        private static RectTransform Stretch(RectTransform parent)
        {
            var child = (RectTransform)new GameObject("Fill", typeof(RectTransform)).transform;
            child.SetParent(parent, false);
            child.anchorMin = Vector2.zero;
            child.anchorMax = Vector2.one;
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
            RectTransform child = Stretch(parent);
            child.offsetMin = Vector2.one * border * Scale;
            child.offsetMax = -Vector2.one * border * Scale;
            return Fill(child, color);
        }

        private Text AddText(RectTransform parent, string value, float x0, float y0, float x1, float y1, Font font,
            int artSize, Color color, TextAnchor alignment = TextAnchor.MiddleLeft)
        {
            return AddText(Place(parent, value, x0, y0, x1, y1), value, font, Px(artSize), color, alignment);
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

        /// <summary>A button already painted in the window art: hover and focus add a soft glow.</summary>
        private static Button AddArtButton(RectTransform parent, string name, float x0, float y0, float x1, float y1)
        {
            Image glow = Place(parent, name, x0, y0, x1, y1).gameObject.AddComponent<Image>();
            glow.color = Color.white;
            Button button = glow.gameObject.AddComponent<Button>();
            button.targetGraphic = glow;
            ColorBlock colors = button.colors;
            colors.normalColor = new Color(1, 1, 1, 0);
            colors.highlightedColor = new Color(1, 0.95f, 0.8f, 0.16f);
            colors.selectedColor = new Color(1, 0.95f, 0.8f, 0.16f);
            colors.pressedColor = new Color(0, 0, 0, 0.14f);
            colors.fadeDuration = 0.08f;
            button.colors = colors;
            return button;
        }

        private static void Link(Selectable above, Selectable below)
        {
            Navigation up = above.navigation;
            up.mode = Navigation.Mode.Explicit;
            up.selectOnDown = below;
            above.navigation = up;
            Navigation down = below.navigation;
            down.mode = Navigation.Mode.Explicit;
            down.selectOnUp = above;
            below.navigation = down;
        }

        private static void Focus(Selectable item)
        {
            EventSystem eventSystem = EventSystem.current;
            if (eventSystem == null)
                return;

            if (eventSystem.currentSelectedGameObject == item.gameObject)
                eventSystem.SetSelectedGameObject(null);
            eventSystem.SetSelectedGameObject(item.gameObject);
        }
    }
}
