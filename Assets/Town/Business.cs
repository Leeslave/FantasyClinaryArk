using System;
using System.Collections.Generic;
using UnityEngine;

namespace FantasyClinaryArk
{
    /// <summary>
    /// Business days after opening: today's outlook (weather, weekday, town news, expected guests), batch cooking,
    /// the automatic sales run and the ledger. Ordinary guests are only data; nobody is served by hand.
    /// A day moves Preparation → Cooked → Sold → next day, each step applied once and kept in PlayerPrefs.
    /// Guests and the outlook come from a per-save seed and the day number, so reloading a day changes nothing.
    /// Edit the tables below to tune prices, tastes, guests, weather and news.
    /// </summary>
    internal static class Business
    {
        public enum Phase { Preparation = 0, Cooked = 1, Sold = 2 }

        public enum Weather { Clear, Cloudy, Rain, Snow }

        public enum Taste { Cheap, Pancake, Light, Noodle, Soup, Warm, Value, Meat, Hearty }

        private const string DayKey = "Business.Day";
        private const string PhaseKey = "Business.Phase";
        private const string SaltKey = "Business.Salt";
        private const string SeenKey = "Business.OutlookSeen";
        private const string MadePrefix = "Business.Made.";
        private const string CostPrefix = "Business.Cost.";
        private const string ReportKey = "Business.Report";
        private const string LastReportKey = "Business.LastReport";

        // A guest only orders a dish that scores at least this; a sold-out first choice is swapped only for a dish
        // that scores at least SwapScore.
        private const float PickScore = 0.25f;
        private const float SwapScore = 0.35f;
        private const float Jitter = 0.35f;
        private const float BaseGuests = 32;

        // Word of mouth: every guest who eats spreads a little of it, every guest turned away by a sold-out dish
        // takes some back. Each FamePerGuest of it brings one more guest a day, up to MaxExtraGuests: a small
        // shop that slowly fills up, about +3 guests by day 10, +14 by day 30 and the most near day 55.
        private const string FameKey = "Business.Fame";
        private const float FamePerGuest = 70, SoldOutFame = 0.5f;
        public const int MaxExtraGuests = 32;

        internal readonly struct Use
        {
            public readonly string Id;
            public readonly int Amount;

            public Use(string id, int amount)
            {
                Id = id;
                Amount = amount;
            }
        }

        internal sealed class Menu
        {
            public readonly string Key;
            public readonly string Name;
            public readonly int Price;
            public readonly Use[] Uses;
            /// <summary>The cookware a serving takes up, as indexes into Stations.</summary>
            public readonly int[] Stations;
            public readonly Taste[] Tastes;

            /// <summary>The dish picture: Resources/Business/Menus/{key without "Recipes."}.png.</summary>
            public string Art => "Business/Menus/" + Key.Substring(Key.IndexOf('.') + 1);

            public Menu(string key, string name, int price, Use[] uses, int[] stations, params Taste[] tastes)
            {
                Key = key;
                Name = name;
                Price = price;
                Uses = uses;
                Stations = stations;
                Tastes = tastes;
            }

            public bool Takes(int station) => Array.IndexOf(Stations, station) >= 0;
        }

        // ------------------------------------------------------------------ cookware

        /// <summary>
        /// A cooking station: the basic tool the shop starts with, and the upgrade bought at the cookware stall.
        /// Each station cooks only so many servings a day; the upgrade cooks more and saves one ingredient.
        /// </summary>
        internal sealed class Station
        {
            public readonly string BasicName;
            /// <summary>The Pantry item id of the upgrade.</summary>
            public readonly string UpgradeId;
            public readonly int BasicLimit;
            public readonly int UpgradeLimit;
            public readonly string Unit;
            /// <summary>With the upgrade, this ingredient is used at SaveScale per serving.</summary>
            public readonly string SaveId;
            public readonly float SaveScale;
            public readonly string SaveText;

            public Station(string basicName, string upgradeId, int basicLimit, int upgradeLimit, string unit,
                string saveId, float saveScale, string saveText)
            {
                BasicName = basicName;
                UpgradeId = upgradeId;
                BasicLimit = basicLimit;
                UpgradeLimit = upgradeLimit;
                Unit = unit;
                SaveId = saveId;
                SaveScale = saveScale;
                SaveText = saveText;
            }
        }

        private const int Pan = 0, Pot = 1, Fryer = 2, SousVide = 3;

        // A station without a basic tool (BasicName null) cooks nothing until its tool is bought.
        public static readonly Station[] Stations =
        {
            new("기본 후라이팬", "pan", 16, 28, "회분", "oil", 0.5f, "식용유 절반"),
            new("기본 냄비", "pot", 20, 40, "그릇", "tsuyu", 0.75f, "쯔유 25% 절약"),
            new(null, "fryer", 0, 24, "회분", null, 1, null),
            new(null, "sousvide", 0, 12, "인분", null, 1, null)
        };

        public static bool Upgraded(Station station) => Pantry.Count(Pantry.Find(station.UpgradeId)) > 0;

        /// <summary>Whether the shop has any tool for the station at all.</summary>
        public static bool HasTool(Station station) => station.BasicName != null || Upgraded(station);

        public static string ToolName(Station station)
        {
            if (station != Stations[Pan])
                return Upgraded(station) || station.BasicName == null ? Pantry.Find(station.UpgradeId).Name : station.BasicName;
            int pans = PanCount();
            return PanName() + (pans > 1 ? $" {pans}개" : "");
        }

        /// <summary>Servings a station can cook in one day with the tools the shop has.</summary>
        public static int Limit(Station station) =>
            station == Stations[Pan] ? PerPan() * PanCount() : Upgraded(station) ? station.UpgradeLimit : station.BasicLimit;

        // ------------------------------------------------------------------ burners and pans

        /// <summary>The shop starts with two burners (the pan's and the pot's) and can hold up to five.</summary>
        public const int StartBurners = 2, MaxBurners = 5;
        /// <summary>A big pan cooks this many more servings a day than the same pan in the usual size.</summary>
        public const int BigPanBonus = 8;

        /// <summary>Servings all the frying pans cook in one day.</summary>
        public static int PanLimit() => Limit(Stations[Pan]);

        public static int Burners() => StartBurners + Pantry.Count(Pantry.Find("burner"));

        /// <summary>Frying pans in the shop: the first one, plus the extras bought for new burners.</summary>
        public static int PanCount() => 1 + Pantry.Count(Pantry.Find("spare_pan"));

        /// <summary>Burners with nothing on them: one is the pot's, and every pan takes one.</summary>
        public static int FreeBurners() => Burners() - 1 - PanCount();

        public static bool BigPans() => Pantry.Count(Pantry.Find("big_pan")) > 0;

        /// <summary>What one pan cooks in a day: coated pans more, big pans a few more again.</summary>
        public static int PerPan()
        {
            Station pan = Stations[Pan];
            return (Upgraded(pan) ? pan.UpgradeLimit : pan.BasicLimit) + (BigPans() ? BigPanBonus : 0);
        }

        /// <summary>The kind of pan the shop uses (the upgrades swap every pan in the shop).</summary>
        public static string PanName()
        {
            bool coated = Upgraded(Stations[Pan]);
            return BigPans() ? coated ? "큰 코팅 후라이팬" : "큰 후라이팬" : coated ? "코팅 후라이팬" : "기본 후라이팬";
        }

        /// <summary>What the cookware stall says about a tool while it is picked, or null.</summary>
        public static string ToolPitch(Pantry.Item item)
        {
            Station pan = Stations[Pan];
            int pans = PanCount(), free = FreeBurners(), burners = Burners();
            string now = $"(지금 화구 {burners}/{MaxBurners}개 · 후라이팬 {pans}개 · 하루 {Limit(pan)}회분)";
            switch (item.Id)
            {
                case "pan":
                    return Upgraded(pan) ? "코팅 후라이팬은 벌써 쓰고 있잖아. 기름 절약 잘 되지?"
                        : $"코팅 팬이면 기름은 절반, 팬 하나가 하루 {pan.UpgradeLimit - pan.BasicLimit}회분 더 부쳐. 가게 팬 전부 바꿔 줄게. {now}";
                case "big_pan":
                    return BigPans() ? "큰 후라이팬은 벌써 쓰고 있잖아."
                        : $"큰 팬이면 한 번에 더 많이 올라가. 팬 하나당 하루 {BigPanBonus}회분 더! 가게 팬 전부 바꿔 줄게. {now}";
                case "burner":
                    Pantry.Unlock wait = Pantry.Locked(item);
                    if (burners >= MaxBurners)
                        return $"화구는 {MaxBurners}개가 끝이야. 이제 자리가 꽉 찼어. {now}";
                    if (wait != null)
                        return $"다음 화구는 여기서 {wait.Spend} G어치 산 단골한테 놓아 줄게. 지금까지 {Pantry.Spent(Pantry.ShopOf(item))} G. " +
                               $"가게가 크는 만큼 하나씩 늘려 가자고. {now}";
                    return $"화구를 하나 더 놓아 줄게. 빈 화구가 생기면 후라이팬을 하나 더 올릴 수 있어. {now}";
                case "spare_pan":
                    return free > 0
                        ? $"빈 화구에 {PanName()}{Josa(PanName(), "을", "를")} 하나 더 올리면 하루 {PerPan()}회분 더 만들 수 있어. {now}"
                        : $"빈 화구가 없어. 「화구 추가」부터 해야 팬을 더 올릴 수 있어. {now}";
                default:
                    return null;
            }
        }

        /// <summary>Servings of a plan that go through a station.</summary>
        public static int Load(int[] plan, int station)
        {
            int load = 0;
            for (int m = 0; m < Menus.Length; m++)
                if (Menus[m].Takes(station))
                    load += plan[m];
            return load;
        }

        /// <summary>How much of an ingredient a serving of a menu really takes, after the upgrades' savings.</summary>
        private static float Scale(Menu menu, string itemId)
        {
            float scale = 1;
            for (int s = 0; s < Stations.Length; s++)
                if (Stations[s].SaveId == itemId && menu.Takes(s) && Upgraded(Stations[s]))
                    scale *= Stations[s].SaveScale;
            return scale;
        }

        /// <summary>Uses of an ingredient one serving of a menu takes, after the upgrades' savings (0.5 = half a use).</summary>
        public static float PerServing(Menu menu, Use use) => use.Amount * Scale(menu, use.Id);

        /// <summary>Uses of an ingredient for a batch of a menu, rounded up.</summary>
        private static int UsesFor(Menu menu, Use use, int servings) =>
            servings <= 0 ? 0 : Mathf.CeilToInt(use.Amount * servings * Scale(menu, use.Id) - 0.001f);

        // Per serving. Bulk items (salt, oil, tsuyu …) last several servings per bought unit: see Pantry.Servings.
        public static readonly Menu[] Menus =
        {
            new(PotatoPancakeStage.RecipeKey, "감자전", 14,
                new[] { new Use("potato", 1), new Use("salt", 1), new Use("oil", 1) },
                new[] { Pan },
                Taste.Cheap, Taste.Pancake, Taste.Light),
            new(PotatoPancakeStage.UdonRecipeKey, "기본 우동", 16,
                new[] { new Use("scallion", 1), new Use("tsuyu", 1), new Use("pepper", 1), new Use("noodle", 1) },
                new[] { Pot },
                Taste.Noodle, Taste.Soup, Taste.Warm, Taste.Value),
            // The beef is seared apart in the pan, so this one takes both.
            new(PotatoPancakeStage.BeefRecipeKey, "소고기 우동", 28,
                new[]
                {
                    new Use("scallion", 1), new Use("tsuyu", 1), new Use("pepper", 1), new Use("noodle", 1),
                    new Use("beef", 1)
                },
                new[] { Pot, Pan },
                Taste.Noodle, Taste.Soup, Taste.Warm, Taste.Meat, Taste.Hearty),

            // Recipes bought at the market (shop regulars). New menus go at the end: saved days count by index.
            new(CroquetteKey, "감자 크로켓", 18,
                new[] { new Use("potato", 1), new Use("mince", 1), new Use("flour", 1), new Use("oil", 1) },
                new[] { Fryer },
                Taste.Light, Taste.Value, Taste.Hearty),
            new(ClamUdonKey, "바지락 우동", 20,
                new[] { new Use("clam", 1), new Use("noodle", 1), new Use("tsuyu", 1), new Use("scallion", 1) },
                new[] { Pot },
                Taste.Noodle, Taste.Soup, Taste.Warm, Taste.Light),
            new(FriedChickenKey, "치킨 튀김", 22,
                new[] { new Use("chicken", 1), new Use("flour", 1), new Use("oil", 1), new Use("salt", 1) },
                new[] { Fryer },
                Taste.Meat, Taste.Hearty, Taste.Value),
            // Cooked slowly in the sous-vide, then seared in the pan.
            new(SousVideBeefKey, "수비드 소고기", 34,
                new[] { new Use("beef", 2), new Use("salt", 1), new Use("pepper", 1) },
                new[] { SousVide, Pan },
                Taste.Meat, Taste.Hearty),
            // The story dish of 개업 3일차: 파기름, two eggs, a bowl of rice and 간장 on the side of the pan.
            new(FriedRiceKey, "계란볶음밥", 20,
                new[] { new Use("rice", 1), new Use("egg", 2), new Use("scallion", 1), new Use("soy", 1), new Use("oil", 1) },
                new[] { Pan },
                Taste.Value, Taste.Hearty, Taste.Cheap)
        };

        public const string CroquetteKey = "Recipes.PotatoCroquette";
        public const string ClamUdonKey = "Recipes.ClamUdon";
        public const string FriedChickenKey = "Recipes.FriedChicken";
        public const string SousVideBeefKey = "Recipes.SousVideBeef";
        /// <summary>계란볶음밥: cooked for 던 after the third day's closing, then sold from the next day.</summary>
        public const string FriedRiceKey = "Recipes.EggFriedRice";

        // ------------------------------------------------------------------ research

        private const string WaitingPrefix = "Research.Waiting.";

        // What the bought recipe page says, shown on the research list.
        private static readonly Dictionary<string, string> RecipeNotes = new Dictionary<string, string>
        {
            [CroquetteKey] = "삶은 감자에 볶은 다진 고기를 섞고, 밀가루 옷을 입혀 노릇하게 튀긴다.",
            [ClamUdonKey] = "해감한 바지락을 국물에 넣고, 입이 벌어지면 바로 우동면을 넣는다.",
            [FriedRiceKey] = "대파로 파기름을 내고 달걀과 밥을 볶은 뒤, 팬 한쪽에 간장을 둘러 눌린 향을 입힌다.",
            [FriedChickenKey] = "소금으로 밑간한 닭에 밀가루를 두 번 묻혀, 두 번 튀기면 바삭하다.",
            [SousVideBeefKey] = "소고기를 물속에서 낮은 온도로 오래 익힌 뒤, 팬에 겉만 빠르게 굽는다."
        };

        public static string RecipeNote(Menu menu) => RecipeNotes.TryGetValue(menu.Key, out string note) ? note : "";

        public static Menu FindMenuByKey(string key)
        {
            foreach (Menu menu in Menus)
                if (menu.Key == key)
                    return menu;
            return null;
        }

        /// <summary>Puts a newly found recipe on the research list, with where it came from.</summary>
        public static void AddToResearch(string key, string source)
        {
            if (IsKnown(key))
                return;
            PlayerPrefs.SetString(WaitingPrefix + key, source);
        }

        public static bool IsWaiting(Menu menu) => PlayerPrefs.HasKey(WaitingPrefix + menu.Key);

        public static string WaitingSource(Menu menu) => PlayerPrefs.GetString(WaitingPrefix + menu.Key, "");

        /// <summary>Bought or remembered: waiting for research, or already a menu.</summary>
        public static bool IsKnown(string key) =>
            PlayerPrefs.HasKey(WaitingPrefix + key) || PlayerPrefs.GetInt(key, 0) == 1;

        public static List<Menu> Waiting()
        {
            var list = new List<Menu>();
            foreach (Menu menu in Menus)
                if (IsWaiting(menu))
                    list.Add(menu);
            return list;
        }

        /// <summary>
        /// Whether a waiting recipe can be researched now: before the day's cooking, with its cookware and one
        /// serving of each ingredient.
        /// </summary>
        public static bool CanResearch(Menu menu, out string reason)
        {
            if (!IsWaiting(menu))
            {
                reason = "연구할 레시피가 아니에요.";
                return false;
            }

            if (!IsOpen || Current != Phase.Preparation)
            {
                reason = "연구는 영업 준비 전에 할 수 있어요. 내일 아침에 해 봐요.";
                return false;
            }

            foreach (int s in menu.Stations)
                if (!HasTool(Stations[s]))
                {
                    string tool = ToolName(Stations[s]);
                    reason = $"{tool}{Josa(tool, "이", "가")} 있어야 연구할 수 있어요. 시장의 요리 용품 가게를 둘러봐요.";
                    return false;
                }

            foreach (Use use in menu.Uses)
            {
                Pantry.Item item = Pantry.Find(use.Id);
                if (Pantry.UsesLeft(item) < use.Amount)
                {
                    reason = $"연구하려면 {item.Name}{Josa(item.Name, "이", "가")} 필요해요.";
                    return false;
                }
            }

            reason = null;
            return true;
        }

        /// <summary>Cooks one trial serving: the ingredients go, and the recipe becomes a menu.</summary>
        public static bool Research(Menu menu, out string reason)
        {
            if (!CanResearch(menu, out reason))
                return false;

            foreach (Use use in menu.Uses)
                Pantry.Consume(Pantry.Find(use.Id), use.Amount);
            PlayerPrefs.DeleteKey(WaitingPrefix + menu.Key);
            PlayerPrefs.SetInt(menu.Key, 1);
            PlayerPrefs.Save();
            return true;
        }

        public static Menu FindMenu(string name)
        {
            foreach (Menu menu in Menus)
                if (menu.Name == name)
                    return menu;
            return null;
        }

        private static readonly string[] TasteNames =
            { "저렴함", "부침", "간편식", "면", "국물", "따뜻함", "가성비", "육류", "든든함" };

        public static string TasteName(Taste taste) => TasteNames[(int)taste];

        // ------------------------------------------------------------------ guests

        internal sealed class Guest
        {
            public readonly string Name;
            public readonly float Weight;
            public readonly int BudgetMin;
            public readonly int BudgetMax;
            /// <summary>How much this guest likes each taste, in Taste order.</summary>
            public readonly float[] Likes;

            public Guest(string name, float weight, int budgetMin, int budgetMax, params float[] likes)
            {
                Name = name;
                Weight = weight;
                BudgetMin = budgetMin;
                BudgetMax = budgetMax;
                Likes = likes;
            }
        }

        //                                               Cheap Pancake Light Noodle Soup Warm Value Meat Hearty
        public static readonly Guest[] Guests =
        {
            new("시민", 0.5f, 14, 32, 0.4f, 0.5f, 0.3f, 0.4f, 0.6f, 0.4f, 0.6f, 0.3f, 0.2f),
            new("학생·견습생", 0.25f, 10, 20, 1.0f, 0.6f, 0.6f, 0.4f, 0.2f, 0.2f, 0.8f, 0.2f, 0.1f),
            new("용병·모험가", 0.25f, 18, 40, -0.2f, 0.2f, -0.2f, 0.4f, 0.4f, 0.3f, 0.1f, 1.2f, 1.0f)
        };

        // ------------------------------------------------------------------ weather and news

        private static readonly string[] WeatherNames = { "맑음", "흐림", "비", "눈" };

        private static readonly string[] WeatherLines =
        {
            "날이 맑아 가볍게 먹을거리를 찾는 손님이 많을 것 같다.",
            "하늘이 흐리다. 손님 발길은 평소와 비슷할 것 같다.",
            "비가 내려 따뜻한 국물 요리와 전을 찾는 손님이 늘 것 같다.",
            "눈이 내려 길이 미끄럽다. 손님은 줄겠지만 뜨끈한 국물을 많이 찾을 것 같다."
        };

        private static readonly float[] WeatherGuests = { 1.05f, 1f, 0.9f, 0.85f };

        // Taste bonuses per weather, in Taste order. A dish gets its best matching bonus.
        private static readonly float[][] WeatherTastes =
        {
            new[] { 0.1f, 0f, 0.2f, 0f, 0f, 0f, 0f, 0f, 0f },
            new float[9],
            new[] { 0f, 0.5f, 0f, 0f, 0.4f, 0.3f, 0f, 0f, 0f },
            new[] { 0f, 0f, 0f, 0f, 0.4f, 0.5f, 0f, 0f, 0.1f }
        };

        private static readonly string[] Weekdays = { "월요일", "화요일", "수요일", "목요일", "금요일", "토요일", "일요일" };
        private static readonly float[] WeekdayGuests = { 1f, 1f, 1f, 1.05f, 1.15f, 1.3f, 1.2f };

        internal sealed class News
        {
            public string Text;
            /// <summary>News that cannot run on the same day share a group.</summary>
            public string Group;
            public int Guest = -1;
            public float GuestScale = 1;
            public float Visitors = 1;
            public string PriceItem;
            public float PriceScale = 1;
            public int Taste = -1;
            public float TasteBonus;
        }

        public static readonly News[] AllNews =
        {
            new() { Text = "용병 육성단의 훈련이 일찍 끝난다.", Group = "mercenary", Guest = 2, GuestScale = 2.2f },
            new() { Text = "시장의 소고기가 평소보다 싸다.", Group = "beef", PriceItem = "beef", PriceScale = 0.75f },
            new() { Text = "견습생 시험이 끝나 견습생들이 거리로 나온다.", Group = "student", Guest = 1, GuestScale = 2.2f },
            new() { Text = "항구에 상선이 들어와 거리가 붐빈다.", Group = "crowd", Visitors = 1.2f },
            new() { Text = "감자가 풍년이라 값이 내렸다.", Group = "potato", PriceItem = "potato", PriceScale = 0.75f },
            new() { Text = "소고기를 싣고 오는 배가 늦어 값이 올랐다.", Group = "beef", PriceItem = "beef", PriceScale = 1.4f },
            new()
            {
                Text = "광장에 작은 장이 서서 간단한 먹거리가 잘 팔린다.", Group = "crowd", Visitors = 1.1f,
                Taste = (int)Business.Taste.Light, TasteBonus = 0.3f
            },
            new() { Text = "대파 값이 올랐다.", Group = "scallion", PriceItem = "scallion", PriceScale = 1.6f }
        };

        internal sealed class Outlook
        {
            public int Day;
            public string Weekday;
            public Weather Weather;
            public News[] News;
            public int Low;
            public int High;
            public int Visitors;

            public string WeatherName => WeatherNames[(int)Weather];
            public string WeatherLine => WeatherLines[(int)Weather];
            public string WeatherArt => "Business/Weather/" + Weather;
        }

        // ------------------------------------------------------------------ state

        public static int Day => PlayerPrefs.GetInt(DayKey, 0);

        /// <summary>True from the first business day on (the day after "오픈 1일 전").</summary>
        public static bool IsOpen => Day > 0;

        public static Phase Current => (Phase)PlayerPrefs.GetInt(PhaseKey, 0);

        public static bool OutlookSeen => PlayerPrefs.GetInt(SeenKey, 0) == Day;

        public static void MarkOutlookSeen()
        {
            PlayerPrefs.SetInt(SeenKey, Day);
            PlayerPrefs.Save();
        }

        public static bool IsUnlocked(Menu menu) => PlayerPrefs.GetInt(menu.Key, 0) == 1;

        public static int Made(int menu) => PlayerPrefs.GetInt(MadePrefix + menu, 0);

        public static string DayTitle(int day) => day <= 1 ? "개업 첫날" : $"영업 {day}일차";

        /// <summary>Moves from the day before opening to the first business day.</summary>
        public static void StartFirstDay()
        {
            if (IsOpen)
                return;
            if (!PlayerPrefs.HasKey(SaltKey))
                PlayerPrefs.SetInt(SaltKey, UnityEngine.Random.Range(1, int.MaxValue));
            PlayerPrefs.SetInt(DayKey, 1);
            PlayerPrefs.SetInt(PhaseKey, (int)Phase.Preparation);
            PlayerPrefs.Save();
        }

        public static void ResetAll()
        {
            for (int i = 0; i < Menus.Length; i++)
            {
                PlayerPrefs.DeleteKey(MadePrefix + i);
                PlayerPrefs.DeleteKey(CostPrefix + i);
                PlayerPrefs.DeleteKey(WaitingPrefix + Menus[i].Key);
            }

            foreach (string key in new[] { DayKey, PhaseKey, SaltKey, SeenKey, ReportKey, LastReportKey, PendingStoryKey, FameKey,
                         StoryDonePrefix + DunStory })
                PlayerPrefs.DeleteKey(key);
            PlayerPrefs.Save();
        }

        // ------------------------------------------------------------------ outlook

        public static Outlook Today => OutlookFor(Day);

        /// <summary>The shop's word of mouth so far; it only grows when a day closes, so a day's outlook holds.</summary>
        public static float Fame => PlayerPrefs.GetFloat(FameKey, 0);

        /// <summary>Guests a day the shop's name brings on top of the town's usual ones.</summary>
        public static int ExtraGuests() => Mathf.Min(MaxExtraGuests, Mathf.FloorToInt(Fame / FamePerGuest));

        /// <summary>How the word of mouth stands, for the outlook: "가게 소문 +5명", or null before any.</summary>
        public static string FameText()
        {
            int extra = ExtraGuests();
            if (extra <= 0)
                return null;
            return extra >= MaxExtraGuests ? $"가게 소문 +{extra}명 (최대)" : $"가게 소문 +{extra}명";
        }

        public static Outlook OutlookFor(int day)
        {
            System.Random rng = Rng(day, 1);
            var outlook = new Outlook { Day = day, Weekday = Weekdays[(Mathf.Max(day, 1) - 1) % 7] };

            if (day <= 1)
            {
                // The first day is the one from the plan: rain, the mercenaries are free early and beef is cheap.
                outlook.Weather = Weather.Rain;
                outlook.News = new[] { AllNews[0], AllNews[1] };
                rng.NextDouble();
            }
            else
            {
                double w = rng.NextDouble();
                outlook.Weather = w < 0.35 ? Weather.Clear : w < 0.65 ? Weather.Cloudy : w < 0.9 ? Weather.Rain
                    : Weather.Snow;
                outlook.News = PickNews(rng);
            }

            float expected = (BaseGuests + ExtraGuests()) * WeekdayGuests[(Mathf.Max(day, 1) - 1) % 7] *
                             WeatherGuests[(int)outlook.Weather];
            foreach (News news in outlook.News)
                expected *= news.Visitors;
            outlook.Low = Mathf.RoundToInt(expected * 0.85f);
            outlook.High = Mathf.RoundToInt(expected * 1.15f);
            outlook.Visitors = rng.Next(outlook.Low, outlook.High + 1);
            return outlook;
        }

        private static News[] PickNews(System.Random rng)
        {
            var picked = new List<News>();
            var pool = new List<News>(AllNews);
            while (picked.Count < 2 && pool.Count > 0)
            {
                News news = pool[rng.Next(pool.Count)];
                pool.RemoveAll(n => n.Group == news.Group);
                picked.Add(news);
            }

            return picked.ToArray();
        }

        /// <summary>Today's market price: news can make an item cheaper or dearer.</summary>
        public static int PriceToday(Pantry.Item item)
        {
            float scale = 1;
            foreach (News news in Today.News)
                if (news.PriceItem == item.Id)
                    scale *= news.PriceScale;
            return Mathf.Max(1, Mathf.RoundToInt(Pantry.BasePrice(item) * scale));
        }

        /// <summary>How strongly each menu is wanted today, as a word for the outlook and the prep screen.</summary>
        public static string[] Demand(int day)
        {
            Outlook outlook = OutlookFor(day);
            var wanted = new int[Menus.Length];
            foreach (Choice choice in Choices(outlook))
                if (choice.Score[choice.Order[0]] >= PickScore)
                    wanted[choice.Order[0]]++;

            var words = new string[Menus.Length];
            for (int i = 0; i < Menus.Length; i++)
            {
                float share = outlook.Visitors > 0 ? wanted[i] / (float)outlook.Visitors : 0;
                words[i] = share >= 0.45f ? "매우 높음" : share >= 0.3f ? "높음" : share >= 0.15f ? "보통" : "낮음";
            }

            return words;
        }

        /// <summary>
        /// A sensible plan for today, for the first day's tutorial: about as many servings of each menu as guests
        /// will pick it first, trimmed to what the pantry and the cookware allow (one serving to each menu in turn).
        /// </summary>
        public static int[] Suggested()
        {
            var wanted = new int[Menus.Length];
            foreach (Choice choice in Choices(Today))
                if (choice.Score[choice.Order[0]] >= PickScore)
                    wanted[choice.Order[0]]++;

            var plan = new int[Menus.Length];
            for (bool added = true; added;)
            {
                added = false;
                for (int m = 0; m < Menus.Length; m++)
                {
                    if (plan[m] >= wanted[m] || !IsUnlocked(Menus[m]))
                        continue;
                    plan[m]++;
                    if (CanMake(plan))
                        added = true;
                    else
                        plan[m]--;
                }
            }

            return plan;
        }

        // ------------------------------------------------------------------ cooking

        /// <summary>Ingredient uses a plan needs, by item id, in market order.</summary>
        public static List<KeyValuePair<Pantry.Item, int>> Needs(int[] plan)
        {
            var uses = new Dictionary<string, int>();
            for (int m = 0; m < Menus.Length; m++)
                foreach (Use use in Menus[m].Uses)
                {
                    uses.TryGetValue(use.Id, out int sum);
                    uses[use.Id] = sum + UsesFor(Menus[m], use, plan[m]);
                }

            var list = new List<KeyValuePair<Pantry.Item, int>>();
            foreach (Pantry.Item item in Pantry.Items)
                if (uses.TryGetValue(item.Id, out int need))
                    list.Add(new KeyValuePair<Pantry.Item, int>(item, need));
            return list;
        }

        /// <summary>Whether the pantry and the day's cookware both allow the plan.</summary>
        public static bool CanMake(int[] plan) => HasIngredients(plan) && FitsCookware(plan);

        public static bool HasIngredients(int[] plan)
        {
            foreach (KeyValuePair<Pantry.Item, int> need in Needs(plan))
                if (need.Value > Pantry.UsesLeft(need.Key))
                    return false;
            return true;
        }

        public static bool FitsCookware(int[] plan)
        {
            for (int s = 0; s < Stations.Length; s++)
                if (Load(plan, s) > Limit(Stations[s]))
                    return false;
            return true;
        }

        /// <summary>Ingredient cost of one serving at the pantry's average purchase price.</summary>
        public static float ServingCost(Menu menu)
        {
            float cost = 0;
            foreach (Use use in menu.Uses)
            {
                Pantry.Item item = Pantry.Find(use.Id);
                cost += use.Amount * Scale(menu, use.Id) * Pantry.AverageCost(item) / Pantry.UsesPer(item);
            }

            return cost;
        }

        /// <summary>Cooks the whole plan at once: ingredients go, finished dishes come, and the plan locks.</summary>
        public static bool Cook(int[] plan, out string reason)
        {
            if (!IsOpen || Current != Phase.Preparation)
            {
                reason = "오늘은 이미 조리를 마쳤어요.";
                return false;
            }

            for (int m = 0; m < Menus.Length; m++)
                if (plan[m] < 0 || (plan[m] > 0 && !IsUnlocked(Menus[m])))
                {
                    reason = "만들 수 없는 메뉴가 있어요.";
                    return false;
                }

            for (int s = 0; s < Stations.Length; s++)
                if (Load(plan, s) > Limit(Stations[s]))
                {
                    string tool = ToolName(Stations[s]);
                    reason = $"{tool}{Josa(tool, "으로", "로")}는 하루 {Limit(Stations[s])}{Stations[s].Unit}까지만 만들 수 있어요.";
                    return false;
                }

            if (!HasIngredients(plan))
            {
                reason = "재료가 모자라요.";
                return false;
            }

            for (int m = 0; m < Menus.Length; m++)
            {
                float cost = 0;
                foreach (Use use in Menus[m].Uses)
                    cost += Pantry.Consume(Pantry.Find(use.Id), UsesFor(Menus[m], use, plan[m]));
                PlayerPrefs.SetInt(MadePrefix + m, plan[m]);
                PlayerPrefs.SetFloat(CostPrefix + m, cost);
            }

            PlayerPrefs.SetInt(PhaseKey, (int)Phase.Cooked);
            PlayerPrefs.Save();
            reason = null;
            return true;
        }

        // ------------------------------------------------------------------ sales

        [Serializable]
        internal sealed class Line
        {
            public string name;
            public int price;
            public int made;
            public int sold;
            public int wanted;
            public int missed;
            public int swapped;
            public int revenue;
            public int cost;
        }

        [Serializable]
        internal sealed class Report
        {
            public int day;
            public int visitors;
            public int buyers;
            public int leftSoldOut;
            public int leftNoMatch;
            public int revenue;
            public int cost;
            /// <summary>The day's running costs: a day's share of the rent, burner fuel, and 전기·수도.</summary>
            public int rent;
            public int fuel;
            public int utility;
            /// <summary>Running costs the purse could not cover (the landlord let it go this once).</summary>
            public int unpaid;
            public string comment;
            public Line[] lines;

            public int Upkeep => rent + fuel + utility;
            public int Profit => revenue - cost - Upkeep;
            public int Made => Sum(l => l.made);
            public int Sold => Sum(l => l.sold);

            private int Sum(Func<Line, int> pick)
            {
                int sum = 0;
                foreach (Line line in lines)
                    sum += pick(line);
                return sum;
            }
        }

        public static Report TodayReport => Load(ReportKey);

        public static Report LastReport => Load(LastReportKey);

        /// <summary>Opens the doors: every guest is resolved at once, the takings go to the wallet, once.</summary>
        public static Report Sell()
        {
            if (!IsOpen || Current != Phase.Cooked)
                return TodayReport;

            Outlook outlook = Today;
            var lines = new Line[Menus.Length];
            var left = new int[Menus.Length];
            for (int m = 0; m < Menus.Length; m++)
            {
                left[m] = Made(m);
                lines[m] = new Line
                {
                    name = Menus[m].Name, price = Menus[m].Price, made = left[m],
                    cost = Mathf.RoundToInt(PlayerPrefs.GetFloat(CostPrefix + m, 0))
                };
            }

            var report = new Report { day = Day, visitors = outlook.Visitors, lines = lines };
            foreach (Choice choice in Choices(outlook))
            {
                int first = choice.Order[0];
                if (choice.Score[first] < PickScore)
                {
                    report.leftNoMatch++;
                    continue;
                }

                lines[first].wanted++;
                int bought = -1;
                if (left[first] > 0)
                {
                    bought = first;
                }
                else
                {
                    lines[first].missed++;
                    for (int k = 1; k < choice.Order.Length; k++)
                    {
                        int other = choice.Order[k];
                        if (choice.Score[other] >= SwapScore && left[other] > 0)
                        {
                            bought = other;
                            lines[other].swapped++;
                            break;
                        }
                    }
                }

                if (bought < 0)
                {
                    report.leftSoldOut++;
                    continue;
                }

                left[bought]--;
                lines[bought].sold++;
                report.buyers++;
            }

            foreach (Line line in lines)
            {
                line.revenue = line.sold * line.price;
                report.revenue += line.revenue;
                report.cost += line.cost;
            }

            // Running costs come out of the takings; what the purse cannot cover is let go.
            report.rent = Rent();
            report.fuel = Fuel();
            report.utility = Utility(report.visitors);
            Pantry.AddGold(report.revenue);
            int paid = Mathf.Min(report.Upkeep, Pantry.Gold);
            Pantry.AddGold(-paid);
            report.unpaid = report.Upkeep - paid;

            report.comment = Comment(report, outlook);
            PlayerPrefs.SetString(ReportKey, JsonUtility.ToJson(report));
            PlayerPrefs.SetInt(PhaseKey, (int)Phase.Sold);
            PlayerPrefs.Save();
            return report;
        }

        // ------------------------------------------------------------------ running costs

        // Paid every day out of the takings, and a little more as the shop grows: the rent goes up as the shop gets
        // known, every burner burns fuel, and more guests use more 전기·수도. About 55 G a day at the start, about
        // 110 G with five burners and a full house.
        private const int BaseRent = 30, RentStep = 5, RentStepGuests = 8, FuelPerBurner = 7;
        private const float UtilityPerGuest = 0.3f;

        /// <summary>A day's share of the rent: the landlord raises it a little each time the shop gets better known.</summary>
        public static int Rent() => BaseRent + RentStep * (ExtraGuests() / RentStepGuests);

        public static int Fuel() => FuelPerBurner * Burners();

        public static int Utility(int visitors) => Mathf.RoundToInt(visitors * UtilityPerGuest);

        /// <summary>Closes the shop: leftovers are cleared, the ledger is kept as yesterday's, the next day starts.</summary>
        public static void CloseDay()
        {
            if (!IsOpen || Current != Phase.Sold)
                return;
            int closed = Day;

            // The day's guests talk about the shop: the fed ones well, the ones sent away by a sold-out dish less so.
            Report report = TodayReport;
            if (report != null)
                PlayerPrefs.SetFloat(FameKey, Mathf.Max(0, Fame + report.buyers - report.leftSoldOut * SoldOutFame));

            PlayerPrefs.SetString(LastReportKey, PlayerPrefs.GetString(ReportKey, ""));
            PlayerPrefs.DeleteKey(ReportKey);
            for (int m = 0; m < Menus.Length; m++)
            {
                PlayerPrefs.DeleteKey(MadePrefix + m);
                PlayerPrefs.DeleteKey(CostPrefix + m);
            }

            PlayerPrefs.SetInt(DayKey, Day + 1);
            PlayerPrefs.SetInt(PhaseKey, (int)Phase.Preparation);
            // A story after the closing waits until it has been played (quitting mid-story replays it).
            string story = StoryAfter(closed);
            if (story != null && PlayerPrefs.GetInt(StoryDonePrefix + story, 0) == 0)
                PlayerPrefs.SetString(PendingStoryKey, story);
            PlayerPrefs.Save();
        }

        // ------------------------------------------------------------------ story after closing

        /// <summary>개업 3일차 마감: 에이미 brings 던, who challenges Harts to a duel and gets 계란볶음밥 instead.</summary>
        public const string DunStory = "DunVisit";
        private const string PendingStoryKey = "Story.Pending", StoryDonePrefix = "Story.Done.";

        /// <summary>The story to play before the next day, or "" when there is none.</summary>
        public static string PendingStory => PlayerPrefs.GetString(PendingStoryKey, "");

        private static string StoryAfter(int closedDay) => closedDay == 3 ? DunStory : null;

        /// <summary>The story was played to the end: it is not shown again, and what it gives is given.</summary>
        public static void FinishStory(string story)
        {
            PlayerPrefs.SetInt(StoryDonePrefix + story, 1);
            PlayerPrefs.DeleteKey(PendingStoryKey);
            if (story == DunStory)
                PlayerPrefs.SetInt(FriedRiceKey, 1);
            PlayerPrefs.Save();
        }

        private static Report Load(string key)
        {
            string json = PlayerPrefs.GetString(key, "");
            return string.IsNullOrEmpty(json) ? null : JsonUtility.FromJson<Report>(json);
        }

        private static string Comment(Report report, Outlook outlook)
        {
            string weather = outlook.Weather switch
            {
                Weather.Rain => "비 오는 날엔 따뜻한 국물이랑 전이 잘 나가는군. ",
                Weather.Snow => "눈 오는 날엔 역시 뜨끈한 국물이지. ",
                Weather.Clear => "날이 좋으니 거리에 사람이 많았어. ",
                _ => ""
            };

            if (report.unpaid > 0)
                return $"운영비를 {report.unpaid} G 못 냈어. 집주인이 이번만 봐준다고 했지만, 내일은 꼭 벌어야 해.";
            if (report.Made == 0)
                return "오늘은 만들어 둔 게 없어서 손님을 다 그냥 보냈네. 내일은 꼭 준비하자.";

            Line missed = null, leftover = null;
            foreach (Line line in report.lines)
            {
                if (missed == null || line.missed > missed.missed)
                    missed = line;
                if (leftover == null || line.made - line.sold > leftover.made - leftover.sold)
                    leftover = line;
            }

            if (missed != null && missed.missed >= 3)
                return weather + $"{missed.name}{Josa(missed.name, "이", "가")} 일찍 떨어졌네. 다음엔 더 넉넉히 만들어 두자.";
            if (leftover != null && leftover.made - leftover.sold >= 3)
                return weather + $"{leftover.name}{Josa(leftover.name, "이", "가")} {leftover.made - leftover.sold}인분 남았네. " +
                       "내일은 조금 줄여도 되겠어.";
            return weather + "오늘 준비한 양이 딱 맞았어.";
        }

        public static string Josa(string word, string withFinal, string withoutFinal)
        {
            char last = word[word.Length - 1];
            bool final = last >= '가' && last <= '힣' && (last - '가') % 28 != 0;
            return final ? withFinal : withoutFinal;
        }

        // ------------------------------------------------------------------ guests of a day

        private sealed class Choice
        {
            public int[] Order;
            public float[] Score;
        }

        /// <summary>Every guest of the day with their menus ranked; the same day always gives the same guests.</summary>
        private static List<Choice> Choices(Outlook outlook)
        {
            System.Random rng = Rng(outlook.Day, 2);
            var weights = new float[Guests.Length];
            float total = 0;
            for (int g = 0; g < Guests.Length; g++)
            {
                weights[g] = Guests[g].Weight;
                foreach (News news in outlook.News)
                    if (news.Guest == g)
                        weights[g] *= news.GuestScale;
                total += weights[g];
            }

            var choices = new List<Choice>(outlook.Visitors);
            for (int v = 0; v < outlook.Visitors; v++)
            {
                double roll = rng.NextDouble() * total;
                int g = 0;
                while (g < Guests.Length - 1 && roll >= weights[g])
                {
                    roll -= weights[g];
                    g++;
                }

                Guest guest = Guests[g];
                int budget = rng.Next(guest.BudgetMin, guest.BudgetMax + 1);
                var score = new float[Menus.Length];
                for (int m = 0; m < Menus.Length; m++)
                {
                    float jitter = (float)(rng.NextDouble() * 2 - 1) * Jitter;
                    Menu menu = Menus[m];
                    score[m] = IsUnlocked(menu) && menu.Price <= budget
                        ? Appeal(guest, menu, outlook) + jitter
                        : float.NegativeInfinity;
                }

                var order = new int[Menus.Length];
                for (int m = 0; m < order.Length; m++)
                    order[m] = m;
                Array.Sort(order, (a, b) => score[b].CompareTo(score[a]));
                choices.Add(new Choice { Order = order, Score = score });
            }

            return choices;
        }

        private static float Appeal(Guest guest, Menu menu, Outlook outlook)
        {
            float like = 0, weather = 0, news = 0;
            foreach (Taste taste in menu.Tastes)
            {
                like += guest.Likes[(int)taste];
                weather = Mathf.Max(weather, WeatherTastes[(int)outlook.Weather][(int)taste]);
                foreach (News item in outlook.News)
                    if (item.Taste == (int)taste)
                        news = Mathf.Max(news, item.TasteBonus);
            }

            return like / menu.Tastes.Length + weather + news;
        }

        private static System.Random Rng(int day, int stream)
        {
            int salt = PlayerPrefs.GetInt(SaltKey, 1);
            return new System.Random(unchecked(salt * 73856093 ^ day * 19349663 ^ stream * 83492791));
        }
    }
}
