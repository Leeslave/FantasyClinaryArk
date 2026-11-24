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
    /// The day before opening: the shop before business, the town map, the market and the opening checklist.
    /// The painted backgrounds come from Resources/Town; every label, plaque state and click area is UI on top,
    /// laid out in the art's own pixel space so it follows the 16:9 composition at any resolution.
    /// </summary>
    public sealed partial class OpeningDay : MonoBehaviour
    {
        public const string Day = "오픈 1일 전";
        private const string ReachedKey = "Story.OpeningEve";
        private const float ArtWidth = 1672, ArtHeight = 941;
        // Canvas units per art pixel (the composition is 1280 units wide).
        private const float Scale = 1280f / ArtWidth;
        // The painted backgrounds are 1920 × 1080; positions measured on them convert with Map().
        private const float MapScale = ArtWidth / 1920f;

        private static readonly Color Ink = new Color32(59, 38, 26, 255);
        private static readonly Color InkSoft = new Color32(112, 82, 60, 255);
        private static readonly Color Cream = new Color32(255, 240, 212, 255);
        private static readonly Color Gold = new Color32(240, 190, 80, 255);
        private static readonly Color WoodDark = new Color32(52, 32, 20, 255);
        private static readonly Color WoodEdge = new Color32(150, 98, 54, 255);
        private static readonly Color Parchment = new Color32(243, 230, 202, 255);
        private static readonly Color ParchmentLine = new Color32(196, 160, 116, 255);
        private static readonly Color Green = new Color32(86, 110, 52, 255);
        private static readonly Color GreenEdge = new Color32(214, 176, 82, 255);

        [SerializeField] private Font headingFont;
        [SerializeField] private Font bodyFont;

        private RectTransform shop;
        private RectTransform town;
        private MarketStreet market;
        private RectTransform prep;
        private Text task;
        private Button prepButton;
        private Button townButton;
        private MapPlace marketPlace;
        private MapPlace homePlace;
        private Button prepClose;
        private Text notice;
        private CanvasGroup noticeGroup;
        private Coroutine noticeRoutine;
        private RectTransform prepRows;
        private Action exitToTitle;
        private BusinessDesk desk;
        private Button outlookButton;
        private Button notebookButton;
        private Button toTitle;
        private RawImage shopArt;
        private Texture2D eveArt;
        private Texture2D businessArt;
        private Button eveFinish;
        private Action<string, Action> dayCard;
        private Action<string, Action> story;
        private string storyNotice;
        private readonly List<Texture2D> textures = new List<Texture2D>();

        public static bool IsReached => PlayerPrefs.GetInt(ReachedKey, 0) == 1;

        /// <summary>A new game forgets the opening, the business days, the gold and the pantry.</summary>
        public static void ResetProgress()
        {
            PlayerPrefs.DeleteKey(ReachedKey);
            PlayerPrefs.DeleteKey(TutorialKey);
            Business.ResetAll();
            Pantry.ResetAll();
        }

        /// <summary>Lets the shop show a full-screen day card between days (title, on finished).</summary>
        public void UseDayCard(Action<string, Action> showDayCard)
        {
            dayCard = showDayCard;
        }

        /// <summary>Lets the shop play a story event (story id, on finished), drawn by the title screen.</summary>
        public void UseStory(Action<string, Action> playStory)
        {
            story = playStory;
        }

        /// <summary>Opens the shop before business on the day before opening.</summary>
        public void Open(Action returnToTitle)
        {
            exitToTitle = returnToTitle;
            if (!IsReached)
            {
                // First arrival: the shop already has the first day's ingredients but the potatoes, and the
                // tutorial walks Harts to the market for them.
                Pantry.StockFirstDay();
                TutorialStep = ExplainOpen;
            }

            PlayerPrefs.SetInt(ReachedKey, 1);
            PlayerPrefs.Save();
            if (shop == null)
                Build();

            gameObject.SetActive(true);
            // A story cut short (quit mid-way) plays again before the shop.
            if (Business.IsOpen && Business.PendingStory.Length > 0 && story != null)
            {
                PlayStory(Business.PendingStory, ShowShop);
                return;
            }

            ShowShop();
        }

        private void PlayStory(string id, Action finished)
        {
            if (story == null)
            {
                finished();
                return;
            }

            // The story is drawn by the title screen (cutscenes and the kitchen); hide the shop until it is done.
            gameObject.SetActive(false);
            story(id, () =>
            {
                gameObject.SetActive(true);
                if (id == Business.DunStory)
                    storyNotice = "계란볶음밥이 메뉴에 올랐어요! 쌀은 잡화점, 달걀은 농작물 가게에서 팔아요.";
                finished();
            });
        }

        // ------------------------------------------------------------------ screens

        private void ShowShop()
        {
            CloseModals();
            town.gameObject.SetActive(false);
            shop.gameObject.SetActive(true);
            bool open = Business.IsOpen;
            LayOutShop(open);
            RefreshTask();
            if (open)
            {
                Focus(prepButton);
                desk.ShowOutlookIfNew();
                return;
            }

            Focus(Pantry.MarketDone ? prepButton : townButton);
        }

        private void RefreshTask()
        {
            if (!Business.IsOpen)
            {
                task.text = Pantry.MarketDone ? $"{Day} · 메뉴와 재료 확인하기" : $"{Day} · 시장에서 식자재 구하기";
                return;
            }

            Business.Outlook today = Business.Today;
            string step = Business.Current switch
            {
                Business.Phase.Preparation => "재료를 사고 영업 준비하기",
                Business.Phase.Cooked => "가게 오픈으로 영업 시작하기",
                _ => "정산 확인하고 가게 문 닫기"
            };
            task.text = $"{Business.DayTitle(today.Day)} · {today.WeatherName} · {step}";
        }

        // The desk changed the day's state (cooked, sold, a new day): refresh the shop behind it.
        private void DeskChanged()
        {
            if (!shop.gameObject.activeSelf)
                return;
            RefreshTask();
            if (storyNotice != null)
            {
                ShowNotice(storyNotice);
                storyNotice = null;
            }

            if (!desk.IsShowing)
                Focus(prepButton);
            desk.ShowOutlookIfNew();
        }

        private void OpenCounter()
        {
            if (Business.IsOpen)
                desk.OpenCounter();
            else
                OpenPrep();
        }

        private void ShowTown()
        {
            CloseModals();
            shop.gameObject.SetActive(false);
            town.gameObject.SetActive(true);
            // The green plaque with the marker shows where to go next: the market, then back home.
            bool done = Business.IsOpen ? Business.Current != Business.Phase.Preparation : Pantry.MarketDone;
            marketPlace.Mark(!done);
            homePlace.Mark(done);
            Focus(done ? homePlace.Button : marketPlace.Button);
        }

        // The market is its own side-scrolling street; leaving through its arch comes back to the map.
        private void OpenMarket()
        {
            town.gameObject.SetActive(false);
            market.Open(ShowTown);
        }

        private void OpenPrep()
        {
            prep.gameObject.SetActive(true);
            RefreshPrep();
            Focus(prepClose);
        }

        private void ClosePrep()
        {
            prep.gameObject.SetActive(false);
            Focus(prepButton);
        }

        private void CloseModals()
        {
            market.gameObject.SetActive(false);
            prep.gameObject.SetActive(false);
            desk.CloseAll();
        }

        // The day before opening ends: the next morning is the first business day.
        private void FinishEve()
        {
            if (!Pantry.MarketDone)
                return;
            prep.gameObject.SetActive(false);
            Business.StartFirstDay();
            PlayDayCard(Business.DayTitle(Business.Day), ShowShop);
        }

        private void PlayDayCard(string title, Action finished)
        {
            if (dayCard == null)
            {
                finished();
                return;
            }

            // The card is drawn by the title screen's cutscene panel; hide the shop until it is done.
            gameObject.SetActive(false);
            dayCard(title, () =>
            {
                gameObject.SetActive(true);
                finished();
            });
        }

        // The guild and the dock have no content yet; these are their entry points.
        private void EnterGuild() => ShowNotice("길드 · 아직 문이 닫혀 있어요. 다음에 들러 보자.");

        private void EnterDock() => ShowNotice("선착장 · 오늘은 들어오는 배가 없어요.");

        private void Update()
        {
            UpdateGuide();
            Keyboard keyboard = Keyboard.current;
            Gamepad gamepad = Gamepad.current;
            bool back = (keyboard != null && keyboard.escapeKey.wasPressedThisFrame) ||
                        (gamepad != null && gamepad.buttonEast.wasPressedThisFrame);
            if (!back)
                return;

            // The market street handles its own keys.
            if (market.gameObject.activeSelf)
                return;
            if (desk.Back())
                return;

            if (prep.gameObject.activeSelf)
                ClosePrep();
            else if (town.gameObject.activeSelf)
                ShowShop();
        }

        private void OnDisable()
        {
            if (noticeRoutine != null)
                StopCoroutine(noticeRoutine);
            noticeRoutine = null;
            if (noticeGroup != null)
                noticeGroup.alpha = 0;
        }

        private void OnDestroy()
        {
            foreach (Texture2D texture in textures)
                if (texture != null)
                    Resources.UnloadAsset(texture);
        }

        // ------------------------------------------------------------------ market and checklist

        private void RefreshPrep()
        {
            Clear(prepRows);
            float y = 250;
            foreach (Pantry.Dish dish in Pantry.UnlockedDishes())
            {
                AddText(prepRows, dish.Name, 300, y, 820, y + 46, headingFont, 30, Ink);
                var names = new List<string>();
                foreach (string id in dish.ItemIds)
                    names.Add(Pantry.Find(id).Name);
                AddText(prepRows, "재료 · " + string.Join(", ", names), 300, y + 46, 820, y + 84, bodyFont, 21,
                    InkSoft);
                AddSurface(prepRows, "Dish rule", 300, y + 96, 820, y + 98, ParchmentLine);
                y += 112;
            }

            y = 250;
            foreach (Pantry.Item item in Pantry.ShoppingList())
            {
                bool enough = Pantry.HasEnough(item);
                AddText(prepRows, item.Name, 880, y, 1100, y + 48, headingFont, 27, Ink);
                AddText(prepRows, $"보유 {Pantry.Count(item)} / 필요 {item.Need}", 1100, y, 1280, y + 48, bodyFont, 22,
                    InkSoft, TextAnchor.MiddleRight);
                AddText(prepRows, enough ? "준비됨" : "부족", 1290, y, 1372, y + 48, bodyFont, 22,
                    enough ? Green : new Color32(168, 66, 48, 255), TextAnchor.MiddleRight);
                y += 54;
            }

            AddText(prepRows, $"보유 {Pantry.Gold} G", 1100, 110, 1372, 176, headingFont, 32, Ink, TextAnchor.MiddleRight);

            int missing = Pantry.MissingCount();
            AddText(prepRows, missing == 0 ? "첫 영업 준비 완료! 하루를 마치면 내일 가게 문을 열어요."
                    : $"시장에서 식자재 {missing}가지를 더 구해야 해요.",
                300, 742, 880, 790, bodyFont, 24, missing == 0 ? Green : InkSoft);
            eveFinish.gameObject.SetActive(missing == 0);
        }

        // ------------------------------------------------------------------ build

        private void Build()
        {
            var root = (RectTransform)transform;
            shop = BuildShop(root);
            town = BuildTown(root);
            prep = BuildPrep(root);
            market = BuildMarketStreet(root);
            desk = BuildDesk(root);
            BuildGuide(root);

            RectTransform banner = Place(root, "Notice", 486, 24, 1186, 92);
            noticeGroup = banner.gameObject.AddComponent<CanvasGroup>();
            noticeGroup.alpha = 0;
            noticeGroup.blocksRaycasts = false;
            Fill(banner, WoodEdge);
            Inset(banner, 3, WoodDark);
            notice = AddText(Stretch(banner, "Message"), "", bodyFont, Px(26), Cream, TextAnchor.MiddleCenter);
        }

        private RectTransform BuildShop(RectTransform root)
        {
            RectTransform view = Place(root, "Shop · Before Business", 0, 0, ArtWidth, ArtHeight);
            // The eve art carries the "우리 가게" plaque, the "영업 전" title and two buttons ("가게 오픈",
            // "지도로 돌아가기"); business days swap in a panel with four. LayOutShop places the buttons.
            shopArt = Background(view, "Town/ShopMorning");
            eveArt = (Texture2D)shopArt.texture;
            businessArt = Load("Business/ShopOpen");
            task = AddText(view, "", 1270 * MapScale, 834 * MapScale, 1810 * MapScale, 888 * MapScale, bodyFont, 26,
                InkSoft, TextAnchor.MiddleCenter);

            prepButton = AddArtButton(view, "Open Shop", 1236 * MapScale, 362 * MapScale, 1845 * MapScale,
                591 * MapScale);
            prepButton.onClick.AddListener(OpenCounter);

            townButton = AddArtButton(view, "Back To Map", 1238 * MapScale, 636 * MapScale, 1845 * MapScale,
                823 * MapScale);
            townButton.onClick.AddListener(ShowTown);

            toTitle = AddButton(view, "To Title", 1474, 10, 1648, 54, new Color(0.13f, 0.08f, 0.05f, 0.82f),
                "타이틀로", Cream, 22);
            toTitle.onClick.AddListener(() => exitToTitle?.Invoke());

            // Business days: "오늘의 전망" and "요리 수첩", painted on the business-day panel (Business/ShopOpen).
            outlookButton = AddArtButton(view, "Outlook", 1230 * MapScale, 239 * MapScale, 1852 * MapScale,
                403 * MapScale);
            outlookButton.onClick.AddListener(() => desk.ShowOutlook());
            notebookButton = AddArtButton(view, "Notebook", 1230 * MapScale, 426 * MapScale, 1852 * MapScale,
                591 * MapScale);
            notebookButton.onClick.AddListener(() => desk.ShowNotebook());
            LayOutShop(false);
            return view;
        }

        // The eve has its own art (two buttons); business days use the panel with all four.
        // Positions are in each art's own 1920 px.
        private void LayOutShop(bool business)
        {
            shopArt.texture = business ? businessArt : eveArt;
            outlookButton.gameObject.SetActive(business);
            notebookButton.gameObject.SetActive(business);
            if (business)
            {
                MapBox(prepButton.transform, 1230, 616, 1852, 792);
                MapBox(townButton.transform, 1230, 817, 1852, 983);
                MapBox(task.transform, 1265, 988, 1815, 1036);
                Explicit(toTitle, up: null, down: outlookButton, left: null, right: null);
                Explicit(outlookButton, up: toTitle, down: notebookButton, left: null, right: null);
                Explicit(notebookButton, up: outlookButton, down: prepButton, left: null, right: null);
                Explicit(prepButton, up: notebookButton, down: townButton, left: null, right: null);
            }
            else
            {
                MapBox(prepButton.transform, 1236, 362, 1845, 591);
                MapBox(townButton.transform, 1238, 636, 1845, 823);
                MapBox(task.transform, 1270, 834, 1810, 888);
                Explicit(toTitle, up: null, down: prepButton, left: null, right: null);
                Explicit(prepButton, up: toTitle, down: townButton, left: null, right: null);
            }

            Explicit(townButton, up: prepButton, down: null, left: null, right: null);
        }

        private static void MapBox(Transform target, float x0, float y0, float x1, float y1)
        {
            var rect = (RectTransform)target;
            rect.anchorMin = new Vector2(x0 / 1920f, 1 - y1 / 1080f);
            rect.anchorMax = new Vector2(x1 / 1920f, 1 - y0 / 1080f);
            rect.offsetMin = Vector2.zero;
            rect.offsetMax = Vector2.zero;
        }

        private BusinessDesk BuildDesk(RectTransform root)
        {
            RectTransform rect = Place(root, "Business Desk", 0, 0, ArtWidth, ArtHeight);
            var businessDesk = rect.gameObject.AddComponent<BusinessDesk>();
            businessDesk.Setup(headingFont, bodyFont, DeskChanged, PlayDayCard);
            businessDesk.UseStory(PlayStory);
            return businessDesk;
        }

        private RectTransform BuildTown(RectTransform root)
        {
            RectTransform view = Place(root, "Town Map", 0, 0, ArtWidth, ArtHeight);
            // The map art carries its own plaques ("도심", 선착장, 길드, 시장, 우리 가게); positions are in its 1920 px.
            Background(view, "Town/TownMap");

            Button dock = AddPlace(view, "선착장", "Dock", new[] { 100f, 260, 660, 500 }, new[] { 359f, 472, 596, 557 })
                .Button;
            Button guild = AddPlace(view, "길드", "Guild", new[] { 1240f, 20, 1720, 340 },
                new[] { 1327f, 350, 1557, 432 }).Button;
            homePlace = AddPlace(view, "우리 가게", "Home", new[] { 1380f, 580, 1860, 940 },
                new[] { 1410f, 943, 1694, 1034 }, "Town/HomeGold", new[] { 1410f, 907, 1694, 1034 });
            // The market stalls reach under the shop's roof, so the market sits on top.
            marketPlace = AddPlace(view, "시장", "Market", new[] { 760f, 400, 1600, 660 },
                new[] { 1040f, 659, 1291, 744 }, "Town/MarketGold", new[] { 1040f, 623, 1291, 744 });
            Button market = marketPlace.Button;
            Button home = homePlace.Button;

            dock.onClick.AddListener(EnterDock);
            guild.onClick.AddListener(EnterGuild);
            market.onClick.AddListener(OpenMarket);
            home.onClick.AddListener(ShowShop);

            Explicit(dock, up: null, down: home, left: null, right: market);
            Explicit(guild, up: null, down: market, left: dock, right: null);
            Explicit(market, up: guild, down: home, left: dock, right: guild);
            Explicit(home, up: market, down: null, left: dock, right: null);
            return view;
        }

        private MarketStreet BuildMarketStreet(RectTransform root)
        {
            RectTransform rect = Place(root, "Market Street", 0, 0, ArtWidth, ArtHeight);
            var street = rect.gameObject.AddComponent<MarketStreet>();
            street.Setup(headingFont, bodyFont);
            rect.gameObject.SetActive(false);
            return street;
        }

        private RectTransform BuildPrep(RectTransform root)
        {
            RectTransform modal = Place(root, "Opening Prep", 0, 0, ArtWidth, ArtHeight);
            Fill(modal, new Color(0.06f, 0.03f, 0.02f, 0.6f)).raycastTarget = true;
            Panel(modal, 250, 80, 1422, 870);
            AddText(modal, "가게 오픈 준비", 300, 110, 900, 176, headingFont, 48, Ink);
            AddText(modal, "해금된 메뉴", 300, 192, 820, 236, bodyFont, 25, InkSoft);
            AddText(modal, "첫 영업 식자재", 880, 192, 1372, 236, bodyFont, 25, InkSoft);
            AddSurface(modal, "Title rule", 300, 240, 1372, 242, ParchmentLine);
            AddSurface(modal, "Column rule", 848, 250, 850, 720, ParchmentLine);
            prepRows = Place(modal, "Rows", 0, 0, ArtWidth, ArtHeight);
            prepClose = AddButton(modal, "Close", 1180, 792, 1372, 846, Green, "닫기", Cream, 26);
            prepClose.onClick.AddListener(ClosePrep);
            eveFinish = AddButton(modal, "Finish Day", 900, 792, 1160, 846, Green, "하루 마치기", Cream, 26);
            eveFinish.onClick.AddListener(FinishEve);
            Explicit(eveFinish, up: null, down: null, left: null, right: prepClose);
            Explicit(prepClose, up: null, down: null, left: eveFinish, right: null);
            eveFinish.gameObject.SetActive(false);
            modal.gameObject.SetActive(false);
            return modal;
        }

        // ------------------------------------------------------------------ pieces

        /// <summary>
        /// A place on the map: the building and its painted plaque are one button. A cut-out of the plaque sits
        /// over the painting and warms up on hover and focus; a marked place swaps it for the green plaque.
        /// </summary>
        private MapPlace AddPlace(RectTransform parent, string label, string plaqueArt, float[] building,
            float[] plaque, string markedArt = null, float[] marked = null)
        {
            RectTransform place = Place(parent, label, 0, 0, ArtWidth, ArtHeight);
            Image hit = MapImage<Image>(place, "Building", building);
            hit.color = Color.clear;

            RawImage plain = MapImage<RawImage>(place, "Plaque", plaque);
            plain.texture = Load("Town/Plaques/" + plaqueArt);
            RawImage gold = null;
            if (markedArt != null)
            {
                gold = MapImage<RawImage>(place, "Marked Plaque", marked);
                gold.texture = Load(markedArt);
                gold.gameObject.SetActive(false);
            }

            Button button = place.gameObject.AddComponent<Button>();
            button.targetGraphic = plain;
            ColorBlock colors = button.colors;
            colors.normalColor = Color.white;
            colors.highlightedColor = new Color(1f, 0.84f, 0.5f);
            colors.selectedColor = new Color(1f, 0.84f, 0.5f);
            colors.pressedColor = new Color(0.85f, 0.62f, 0.32f);
            colors.fadeDuration = 0.08f;
            button.colors = colors;
            return new MapPlace(button, plain, gold);
        }

        private sealed class MapPlace
        {
            public readonly Button Button;
            /// <summary>The plaque currently shown, plain or marked: what a tutorial highlight frames.</summary>
            public RectTransform Plaque => Button.targetGraphic.rectTransform;
            private readonly RawImage plain;
            private readonly RawImage marked;

            public MapPlace(Button button, RawImage plain, RawImage marked)
            {
                Button = button;
                this.plain = plain;
                this.marked = marked;
            }

            public void Mark(bool on)
            {
                if (marked == null)
                    return;
                marked.gameObject.SetActive(on);
                plain.gameObject.SetActive(!on);
                RawImage shown = on ? marked : plain;
                shown.canvasRenderer.SetColor(Color.white);
                Button.targetGraphic = shown;
            }
        }

        /// <summary>A graphic placed by the map art's own 1920 px coordinates (x0, y0, x1, y1).</summary>
        private static T MapImage<T>(RectTransform parent, string name, float[] box) where T : Graphic
        {
            RectTransform rect = Place(parent, name, box[0] * MapScale, box[1] * MapScale, box[2] * MapScale,
                box[3] * MapScale);
            return rect.gameObject.AddComponent<T>();
        }

        /// <summary>A button painted into the background: only a soft glow is added on hover and focus.</summary>
        private Button AddArtButton(RectTransform parent, string name, float x0, float y0, float x1, float y1)
        {
            Image glow = Place(parent, name, x0, y0, x1, y1).gameObject.AddComponent<Image>();
            glow.color = Color.white;
            Button button = glow.gameObject.AddComponent<Button>();
            button.targetGraphic = glow;
            ColorBlock colors = button.colors;
            colors.normalColor = new Color(1, 1, 1, 0);
            colors.highlightedColor = new Color(1, 0.95f, 0.8f, 0.14f);
            colors.selectedColor = new Color(1, 0.95f, 0.8f, 0.14f);
            colors.pressedColor = new Color(0, 0, 0, 0.12f);
            colors.fadeDuration = 0.08f;
            button.colors = colors;
            return button;
        }

        private Button AddButton(RectTransform parent, string name, float x0, float y0, float x1, float y1,
            Color face, string label, Color labelColor, int size)
        {
            RectTransform rect = Place(parent, name, x0, y0, x1, y1);
            Image edge = rect.gameObject.AddComponent<Image>();
            edge.color = face == Green ? GreenEdge : WoodEdge;
            Image inner = Inset(rect, 2, Color.white);
            inner.raycastTarget = false;
            Button button = rect.gameObject.AddComponent<Button>();
            button.targetGraphic = inner;
            ColorBlock colors = button.colors;
            colors.normalColor = face;
            colors.highlightedColor = Color.Lerp(face, Color.white, 0.18f);
            colors.selectedColor = Color.Lerp(face, Color.white, 0.18f);
            colors.pressedColor = Color.Lerp(face, Color.black, 0.2f);
            colors.disabledColor = face;
            colors.fadeDuration = 0.08f;
            button.colors = colors;
            AddText(Stretch((RectTransform)inner.transform, "Label"), label, bodyFont, Px(size), labelColor,
                TextAnchor.MiddleCenter);
            return button;
        }

        private void Panel(RectTransform parent, float x0, float y0, float x1, float y1)
        {
            RectTransform panel = Place(parent, "Panel", x0, y0, x1, y1);
            Fill(panel, WoodDark);
            Image wood = Inset(panel, 4, WoodEdge);
            Image paper = Inset((RectTransform)wood.transform, 6, Parchment);
            Inset((RectTransform)paper.transform, 8, Parchment).gameObject.AddComponent<Outline>().effectColor =
                ParchmentLine;
        }

        private RawImage Background(RectTransform view, string resource)
        {
            RawImage art = Place(view, "Background", 0, 0, ArtWidth, ArtHeight).gameObject.AddComponent<RawImage>();
            art.texture = Load(resource);
            art.raycastTarget = true;
            return art;
        }

        private Texture2D Load(string resource)
        {
            var texture = Resources.Load<Texture2D>(resource);
            if (texture == null)
                Debug.LogWarning($"Missing Resources/{resource}.png", this);
            else
                textures.Add(texture);
            return texture;
        }

        private void ShowNotice(string message)
        {
            notice.text = message;
            if (noticeRoutine != null)
                StopCoroutine(noticeRoutine);
            noticeRoutine = StartCoroutine(FadeNotice());
        }

        private IEnumerator FadeNotice()
        {
            noticeGroup.transform.SetAsLastSibling();
            for (float t = 0; t < 2.6f; t += Time.unscaledDeltaTime)
            {
                noticeGroup.alpha = Mathf.Clamp01(Mathf.Min(t / 0.15f, (2.6f - t) / 0.4f));
                yield return null;
            }

            noticeGroup.alpha = 0;
            noticeRoutine = null;
        }

        // ------------------------------------------------------------------ layout helpers (art pixels, y down)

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

        /// <summary>A child filling its parent minus a border given in art pixels.</summary>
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

        // A text whose bounds are given in screen art pixels; inside a button, the parent's own bounds are subtracted.
        private Text AddText(RectTransform parent, string value, float x0, float y0, float x1, float y1, Font font,
            int artSize, Color color, TextAnchor alignment = TextAnchor.MiddleLeft, bool insideArtButton = false)
        {
            RectTransform rect;
            if (insideArtButton)
            {
                // Art buttons are placed in art pixels too; convert the label to the button's local anchors.
                Vector2 min = parent.anchorMin, max = parent.anchorMax;
                rect = (RectTransform)new GameObject(value, typeof(RectTransform)).transform;
                rect.SetParent(parent, false);
                float ax0 = x0 / ArtWidth, ax1 = x1 / ArtWidth, ay0 = 1 - y1 / ArtHeight, ay1 = 1 - y0 / ArtHeight;
                rect.anchorMin = new Vector2(Mathf.InverseLerp(min.x, max.x, ax0), Mathf.InverseLerp(min.y, max.y, ay0));
                rect.anchorMax = new Vector2(Mathf.InverseLerp(min.x, max.x, ax1), Mathf.InverseLerp(min.y, max.y, ay1));
                rect.offsetMin = Vector2.zero;
                rect.offsetMax = Vector2.zero;
            }
            else
            {
                rect = Place(parent, value, x0, y0, x1, y1);
            }

            return AddText(rect, value, font, Px(artSize), color, alignment);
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

        private static void Clear(RectTransform rows)
        {
            for (int i = rows.childCount - 1; i >= 0; i--)
                Destroy(rows.GetChild(i).gameObject);
        }

        private static void Explicit(Selectable item, Selectable up, Selectable down, Selectable left, Selectable right)
        {
            item.navigation = new Navigation
            {
                mode = Navigation.Mode.Explicit,
                selectOnUp = up,
                selectOnDown = down,
                selectOnLeft = left,
                selectOnRight = right
            };
        }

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
