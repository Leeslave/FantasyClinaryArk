using System.Collections.Generic;
using UnityEngine;

namespace FantasyClinaryArk
{
    /// <summary>
    /// Gold, the ingredient inventory, the market's shops and what the first day of business needs.
    /// Everything is kept in PlayerPrefs, so the shop, the town map and every stall share one state.
    /// Edit the tables below to change prices, stock, merchant lines or opening amounts.
    /// </summary>
    internal static class Pantry
    {
        public const int StartingGold = 100;
        private const string GoldKey = "Wallet.Gold";
        private const string CountPrefix = "Inventory.";

        internal sealed class Item
        {
            public readonly string Id;
            public readonly string Name;
            public readonly int Price;
            /// <summary>How many the first day of business needs (0 = not needed).</summary>
            public readonly int Need;
            /// <summary>A cookware upgrade: bought once and kept, never used up.</summary>
            public readonly bool Tool;
            /// <summary>A recipe for sale: the menu key it puts on the research list. Bought once.</summary>
            public readonly string Recipe;
            /// <summary>A tool that comes with a recipe: the menu key it puts on the research list.</summary>
            public readonly string Gives;
            /// <summary>How many of a tool the shop can hold (화구, extra pans); other tools are bought once.</summary>
            public readonly int Max;
            /// <summary>For a tool bought several times: each one already bought adds this much to the price.</summary>
            public readonly int Step;
            /// <summary>The icon in Resources/Market/Icons, when it is not the item's own id.</summary>
            public readonly string Icon;

            public bool Once => Tool || Recipe != null;

            public Item(string id, string name, int price, int need = 0, bool tool = false, string recipe = null,
                string gives = null, int max = 1, int step = 0, string icon = null)
            {
                Max = max;
                Step = step;
                Icon = icon;
                Id = id;
                Name = name;
                Price = price;
                Need = need;
                Tool = tool;
                Recipe = recipe;
                Gives = gives;
            }
        }

        /// <summary>
        /// An item a shop only shows once Harts has spent this much there in total. A tool bought several times
        /// (화구) can have one per purchase: Nth says which purchase it opens.
        /// </summary>
        internal sealed class Unlock
        {
            public readonly string ShopId;
            public readonly string ItemId;
            public readonly int Spend;
            /// <summary>What the merchant says when it shows up.</summary>
            public readonly string Line;
            /// <summary>Which purchase of the item this opens: 1 = the item shows up at all.</summary>
            public readonly int Nth;

            public Unlock(string shopId, string itemId, int spend, string line, int nth = 1)
            {
                ShopId = shopId;
                ItemId = itemId;
                Spend = spend;
                Line = line;
                Nth = nth;
            }
        }

        internal sealed class Shop
        {
            public readonly string Id;
            public readonly string Name;
            public readonly string[] ItemIds;
            public readonly string Greeting;
            public readonly string[] Chats;

            public Shop(string id, string name, string[] itemIds, string greeting, params string[] chats)
            {
                Id = id;
                Name = name;
                ItemIds = itemIds;
                Greeting = greeting;
                Chats = chats;
            }
        }

        internal sealed class Dish
        {
            public readonly string Name;
            public readonly string RecipeKey;
            public readonly string[] ItemIds;

            public Dish(string name, string recipeKey, params string[] itemIds)
            {
                Name = name;
                RecipeKey = recipeKey;
                ItemIds = itemIds;
            }
        }

        // Icons live in Resources/Market/Icons/{Id}.png (or {Icon}.png).
        // The basic frying pan and basic pot come with the shop, on two of its burners; the cookware stall sells the
        // upgrades. Pan upgrades (코팅, 큰) swap every pan in the shop. More burners (up to Business.MaxBurners) make
        // room for more pans, and each pan adds a pan's worth of servings a day.
        // 하츠의 식당 is a small shop that grows a little at a time, not one chasing a jackpot: a day's takings leave
        // about 200-250 G, so each upgrade is a few days' saving and a new burner waits for the shop to grow.
        public static readonly Item[] Items =
        {
            new("pan", "코팅 후라이팬", 600, tool: true),
            new("big_pan", "큰 후라이팬", 700, tool: true, icon: "pan"),
            new("burner", "화구 추가", 400, tool: true, max: Business.MaxBurners - Business.StartBurners, step: 200),
            new("spare_pan", "후라이팬 추가", 120, tool: true, max: Business.MaxBurners - Business.StartBurners,
                icon: "pan"),
            new("pot", "큰 곰솥", 800, tool: true),
            new("board", "도마", 18, tool: true),
            new("ladle", "국자", 12, tool: true),
            new("fryer", "튀김기", 900, tool: true),
            new("sousvide", "수비드 기계", 1500, tool: true, gives: Business.SousVideBeefKey),

            new("recipe_croquette", "감자 크로켓 레시피", 100, recipe: Business.CroquetteKey),
            new("recipe_clam", "바지락 우동 레시피", 80, recipe: Business.ClamUdonKey),
            new("recipe_chicken", "치킨 튀김 레시피", 120, recipe: Business.FriedChickenKey),

            new("potato", "감자", 8, need: 8),
            new("onion", "양파", 6),
            new("scallion", "대파", 5, need: 1),
            new("carrot", "당근", 7),
            new("egg", "달걀", 3),

            new("soy", "간장", 12),
            new("tsuyu", "쯔유", 9, need: 1),
            new("salt", "소금", 4, need: 1),
            new("pepper", "후추", 6, need: 1),
            new("flour", "밀가루", 8),
            new("oil", "식용유", 10, need: 1),
            new("noodle", "우동면", 4, need: 2),
            new("rice", "쌀", 16),

            new("mackerel", "고등어", 18),
            new("shrimp", "새우", 16),
            new("clam", "바지락", 12),
            new("kelp", "다시마", 9),

            new("beef", "소고기", 24, need: 1),
            new("pork", "돼지고기", 18),
            new("chicken", "닭고기", 15),
            new("mince", "다진 고기", 14)
        };

        // Left to right along the market street. Window art: Resources/Market/Windows/{Id}.png.
        public static readonly Shop[] Shops =
        {
            new("cookware", "요리 용품", new[] { "pan", "big_pan", "burner", "spare_pan", "pot", "fryer", "sousvide", "board", "ladle" },
                "기본 팬이랑 냄비는 있다며? 장사가 붙으면 그때 바꿔도 늦지 않아.",
                "코팅 팬은 기름을 조금만 둘러도 전이 안 들러붙어. 부침개 장사엔 이만한 게 없지.",
                "큰 곰솥 하나면 국물을 한 번에 넉넉히 끓여 둘 수 있어. 손님 많은 날엔 든든할걸.",
                "좋은 도구는 비싸도 오래 가. 한 번 사면 평생 쓰는 거야.",
                "화구는 단골이 되면 하나씩 더 놓아 줄게. 가게가 크는 만큼 천천히 늘려 가자고.",
                "화구가 늘면 그만큼 후라이팬을 더 올릴 수 있지. 다섯 개면 그 가게엔 꽉 찰 거야."),
            new("produce", "농작물 가게", new[] { "potato", "onion", "scallion", "carrot", "egg", "recipe_croquette" },
                "어서 와, 하츠!",
                "내일 문 연다며? 감자전 할 거면 이쪽 감자로 가져가. 부쳐 놓으면 겉이 바삭해.",
                "대파는 흰 부분이 굵은 걸 골라. 구우면 단맛이 올라와.",
                "장사 잘되면 우리 감자 덕이라고 소문 좀 내 줘!"),
            new("general", "잡화점", new[] { "soy", "tsuyu", "salt", "pepper", "flour", "oil", "noodle", "rice" },
                "이 간장, 향이 참 좋아.",
                "우동 국물엔 쯔유가 제일 편하지. 물에 타기만 하면 되거든.",
                "후추는 넉넉히 가져가. 우동엔 아끼면 안 돼.",
                "면은 오늘 아침에 뽑은 거야. 쫄깃쫄깃해."),
            new("seafood", "해산물 가게", new[] { "mackerel", "shrimp", "clam", "kelp", "recipe_clam" },
                "오늘 아침에 들어왔어!",
                "다시마 한 장이면 국물 맛이 확 달라져.",
                "바지락은 소금물에 담가 두면 해감이 돼.",
                "식당 열면 생선 요리도 해 봐. 좋은 놈으로 챙겨 줄게."),
            new("butcher", "정육점", new[] { "beef", "pork", "chicken", "mince", "recipe_chicken" },
                "우동에 넣을 고기니?",
                "우동 고명이면 얇게 썰어 줄게. 국물에 넣지 말고 따로 구워서 올려.",
                "개업 축하해! 단골 되면 좋은 부위 챙겨 줄게.",
                "고기는 결 반대로 썰어야 부드러워.")
        };

        // Regular-customer rewards: total gold spent at a shop before the item shows up there.
        // Most cookware is bought only once, so its steps follow the tools. 화구 come one at a time as the shop grows:
        // the third after the first upgrade (600 G), the fourth after about two more, the fifth near the end.
        // The seafood stall sells its recipe from the start, since no opening dish uses seafood.
        public static readonly Unlock[] Unlocks =
        {
            new("cookware", "burner", 600,
                "장사가 자리를 잡아 가네. 화구 하나 더 놓을 자리, 이제 봐 줄 수 있어.", 1),
            new("cookware", "fryer", 1200, "단골이니까 보여 주는 건데, 튀김기가 새로 들어왔어! 기름 온도를 알아서 맞춰 줘."),
            new("cookware", "burner", 1800,
                "장사가 꾸준하네. 네 번째 화구도 놓아 줄게. 무리는 하지 말고.", 2),
            new("cookware", "sousvide", 2800,
                "이건 아무한테나 안 보여 줘. 수비드 기계라고, 고기를 물속에서 천천히 익히는 물건이야. 쓰는 법도 같이 줄게."),
            new("cookware", "burner", 3500,
                "이제 이 동네에선 제법 알아주는 식당이네. 마지막 다섯 번째 화구야. 이 이상은 가게에 자리가 없어.", 3),
            new("produce", "recipe_croquette", 250, "감자를 그렇게 많이 사 가더니! 감자 크로켓 만드는 법 적어 둔 게 있는데, 볼래?"),
            new("butcher", "recipe_chicken", 300, "단골 기념이다. 우리 집 치킨 튀김 비법, 하츠한테만 팔게."),
            new("seafood", "recipe_clam", 0, "")
        };

        private const string SpentPrefix = "Shop.Spent.";

        // The ingredients listed on each registered recipe page.
        public static readonly Dish[] Dishes =
        {
            new(PotatoPancakeStage.Dish, PotatoPancakeStage.RecipeKey, "potato", "salt", "oil"),
            new(PotatoPancakeStage.UdonDish, PotatoPancakeStage.UdonRecipeKey, "scallion", "tsuyu", "pepper", "noodle"),
            new(PotatoPancakeStage.BeefDish, PotatoPancakeStage.BeefRecipeKey, "scallion", "tsuyu", "pepper", "noodle", "beef")
        };

        private const string OpenPrefix = "Inventory.Open.";
        private const string AveragePrefix = "Inventory.Cost.";

        // How many servings one bought unit lasts (a bottle of oil, a pack of beef). Anything not listed = 1.
        private static readonly Dictionary<string, int> Servings = new Dictionary<string, int>
        {
            { "salt", 30 }, { "oil", 15 }, { "scallion", 4 }, { "tsuyu", 6 }, { "pepper", 20 }, { "beef", 4 },
            { "chicken", 2 }, { "mince", 4 }, { "flour", 10 }, { "clam", 3 }, { "rice", 8 }, { "soy", 20 }
        };

        public static int Gold => PlayerPrefs.GetInt(GoldKey, StartingGold);

        public static int Count(Item item) => PlayerPrefs.GetInt(CountPrefix + item.Id, 0);

        /// <summary>Today's price: from the first business day on, town news moves some prices.</summary>
        public static int PriceOf(Item item) => Business.IsOpen ? Business.PriceToday(item) : BasePrice(item);

        /// <summary>The list price: a tool bought several times costs more with each one already in the shop.</summary>
        public static int BasePrice(Item item) => item.Price + item.Step * Count(item);

        public static string IconPath(Item item) => "Market/Icons/" + (item.Icon ?? item.Id);

        public static int UsesPer(Item item) => Servings.TryGetValue(item.Id, out int uses) ? uses : 1;

        /// <summary>Servings left: whole units plus what is left in the one already opened.</summary>
        public static int UsesLeft(Item item) =>
            Count(item) * UsesPer(item) + PlayerPrefs.GetInt(OpenPrefix + item.Id, 0);

        /// <summary>"3개" for things used whole, "45회분" for things that last several servings.</summary>
        public static string Amount(Item item, int uses) => UsesPer(item) == 1 ? $"{uses}개" : $"{uses}회분";

        /// <summary>Average price paid per unit (today's price when nothing was bought yet).</summary>
        public static float AverageCost(Item item) => PlayerPrefs.GetFloat(AveragePrefix + item.Id, PriceOf(item));

        /// <summary>Uses up servings, opening new units as needed; returns their cost at the average price.</summary>
        public static float Consume(Item item, int uses)
        {
            if (uses <= 0)
                return 0;

            int per = UsesPer(item);
            int open = PlayerPrefs.GetInt(OpenPrefix + item.Id, 0);
            int count = Count(item);
            while (open < uses && count > 0)
            {
                count--;
                open += per;
            }

            int used = Mathf.Min(uses, open);
            PlayerPrefs.SetInt(CountPrefix + item.Id, count);
            PlayerPrefs.SetInt(OpenPrefix + item.Id, open - used);
            return used * AverageCost(item) / per;
        }

        public static void AddGold(int amount)
        {
            PlayerPrefs.SetInt(GoldKey, Gold + amount);
        }

        /// <summary>A new game starts with the starting gold and an empty pantry.</summary>
        public static void ResetAll()
        {
            PlayerPrefs.DeleteKey(GoldKey);
            foreach (Item item in Items)
            {
                PlayerPrefs.DeleteKey(CountPrefix + item.Id);
                PlayerPrefs.DeleteKey(OpenPrefix + item.Id);
                PlayerPrefs.DeleteKey(AveragePrefix + item.Id);
            }

            foreach (Shop shop in Shops)
                PlayerPrefs.DeleteKey(SpentPrefix + shop.Id);

            PlayerPrefs.Save();
        }

        public static Item Find(string id)
        {
            foreach (Item item in Items)
                if (item.Id == id)
                    return item;
            return null;
        }

        /// <summary>Spends gold and adds the items, or leaves both untouched and says why.</summary>
        public static bool TryBuy(Item item, int quantity, out string reason)
        {
            int price = PriceOf(item);
            int total = price * quantity;
            int gold = Gold;
            if (quantity <= 0)
            {
                reason = "몇 개 줄까?";
                return false;
            }

            if (Owned(item))
            {
                reason = item.Recipe != null ? "그 레시피는 이미 사 갔잖아."
                    : item.Id == "burner" ? $"화구는 {Business.MaxBurners}개가 끝이야. 더 놓을 자리가 없어."
                    : item.Id == "spare_pan" ? "후라이팬은 화구마다 하나씩, 이제 더 올릴 데가 없어."
                    : $"{item.Name}{Business.Josa(item.Name, "은", "는")} 이미 가게에 있잖아.";
                return false;
            }

            // A pan needs a burner of its own.
            if (item.Id == "spare_pan" && Business.FreeBurners() <= 0)
            {
                reason = "빈 화구가 없어. 「화구 추가」부터 해야 후라이팬을 더 올릴 수 있어.";
                return false;
            }

            // A tool bought several times: the next one waits until Harts is a good enough regular here.
            Unlock wait = Locked(item);
            if (wait != null)
            {
                string what = item.Id == "burner" ? "화구" : item.Name;
                reason = $"다음 {what}{Business.Josa(what, "은", "는")} 단골한테만 놓아 줘. 여기서 {wait.Spend} G어치 사면 돼. " +
                         $"({wait.Spend - Spent(ShopOf(item))} G 남음)";
                return false;
            }

            if (item.Once && quantity > 1)
            {
                reason = item.Recipe != null ? "레시피는 한 장이면 충분해." : "도구는 하나면 충분해.";
                return false;
            }

            if (total > gold)
            {
                reason = $"골드가 {total - gold} G 모자라네.";
                return false;
            }

            // Keep a moving average of what a unit cost, for the ledger's ingredient cost.
            float held = Count(item) + PlayerPrefs.GetInt(OpenPrefix + item.Id, 0) / (float)UsesPer(item);
            float average = (AverageCost(item) * held + total) / (held + quantity);
            PlayerPrefs.SetFloat(AveragePrefix + item.Id, average);
            PlayerPrefs.SetInt(GoldKey, gold - total);
            PlayerPrefs.SetInt(CountPrefix + item.Id, Count(item) + quantity);
            Shop seller = ShopOf(item);
            if (seller != null)
                PlayerPrefs.SetInt(SpentPrefix + seller.Id, Spent(seller) + total);
            if (item.Recipe != null)
                Business.AddToResearch(item.Recipe, seller != null ? seller.Name + "에서 산 레시피" : "산 레시피");
            if (item.Gives != null)
                Business.AddToResearch(item.Gives, item.Name + "에 딸려 온 레시피");
            PlayerPrefs.Save();
            reason = null;
            return true;
        }

        /// <summary>A tool already in the shop, or a recipe already bought (waiting or learned).</summary>
        public static bool Owned(Item item)
        {
            if (item.Recipe != null)
                return Business.IsKnown(item.Recipe);
            return item.Tool && Count(item) >= item.Max;
        }

        // ------------------------------------------------------------------ regular customer

        /// <summary>Gold spent at a shop in total, which opens its regular-customer rewards.</summary>
        public static int Spent(Shop shop) => PlayerPrefs.GetInt(SpentPrefix + shop.Id, 0);

        public static Shop ShopOf(Item item)
        {
            foreach (Shop shop in Shops)
                if (System.Array.IndexOf(shop.ItemIds, item.Id) >= 0)
                    return shop;
            return null;
        }

        /// <summary>What puts the item on the shelf at all (its first purchase), or null when it always is.</summary>
        public static Unlock UnlockOf(Item item) => TierOf(item, 1);

        /// <summary>The reward that opens the item's nth purchase, or null.</summary>
        public static Unlock TierOf(Item item, int nth)
        {
            foreach (Unlock unlock in Unlocks)
                if (unlock.ItemId == item.Id && unlock.Nth == nth)
                    return unlock;
            return null;
        }

        /// <summary>
        /// For a tool on the shelf that is bought several times: the reward its next purchase still waits for,
        /// or null when it can be bought now.
        /// </summary>
        public static Unlock Locked(Item item)
        {
            if (Owned(item))
                return null;
            Unlock next = TierOf(item, Count(item) + 1);
            Shop shop = ShopOf(item);
            return next != null && shop != null && Spent(shop) < next.Spend ? next : null;
        }

        /// <summary>Whether a shop shows the item: always, or once enough was spent there.</summary>
        public static bool OnSale(Shop shop, Item item)
        {
            Unlock unlock = UnlockOf(item);
            return unlock == null || Spent(shop) >= unlock.Spend;
        }

        public static List<Item> OnSale(Shop shop)
        {
            var items = new List<Item>();
            foreach (string id in shop.ItemIds)
            {
                Item item = Find(id);
                if (OnSale(shop, item))
                    items.Add(item);
            }

            return items;
        }

        /// <summary>The shop's next reward still to come, or null when everything is on sale.</summary>
        public static Unlock NextUnlock(Shop shop)
        {
            Unlock next = null;
            foreach (Unlock unlock in Unlocks)
                if (unlock.ShopId == shop.Id && Spent(shop) < unlock.Spend && (next == null || unlock.Spend < next.Spend))
                    next = unlock;
            return next;
        }

        // The first day's ingredients the shop starts with: everything but the potatoes, which Harts buys at the
        // market himself (the tutorial errand). Enough for a full first day with the basic pan and pot.
        private static readonly (string id, int units)[] FirstDayStock =
        {
            ("scallion", 5), ("tsuyu", 4), ("salt", 1), ("pepper", 1), ("oil", 2), ("noodle", 20), ("beef", 3)
        };

        /// <summary>Puts the first day's ingredients (all but potatoes) in the pantry, free.</summary>
        public static void StockFirstDay()
        {
            foreach ((string id, int units) in FirstDayStock)
                PlayerPrefs.SetInt(CountPrefix + id, Count(Find(id)) + units);
            PlayerPrefs.Save();
        }

        public static bool IsUnlocked(Dish dish) => PlayerPrefs.GetInt(dish.RecipeKey, 0) == 1;

        public static List<Dish> UnlockedDishes()
        {
            var dishes = new List<Dish>();
            foreach (Dish dish in Dishes)
                if (IsUnlocked(dish))
                    dishes.Add(dish);
            return dishes;
        }

        /// <summary>Everything the unlocked menu needs for the first day, in market order.</summary>
        public static List<Item> ShoppingList()
        {
            var needed = new HashSet<string>();
            foreach (Dish dish in UnlockedDishes())
                needed.UnionWith(dish.ItemIds);

            var items = new List<Item>();
            foreach (Item item in Items)
                if (item.Need > 0 && needed.Contains(item.Id))
                    items.Add(item);
            return items;
        }

        public static bool HasEnough(Item item) => Count(item) >= item.Need;

        public static int MissingCount()
        {
            int missing = 0;
            foreach (Item item in ShoppingList())
                if (!HasEnough(item))
                    missing++;
            return missing;
        }

        public static bool MarketDone => MissingCount() == 0;
    }
}
