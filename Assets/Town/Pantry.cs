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

            public bool Once => Tool || Recipe != null;

            public Item(string id, string name, int price, int need = 0, bool tool = false, string recipe = null,
                string gives = null)
            {
                Id = id;
                Name = name;
                Price = price;
                Need = need;
                Tool = tool;
                Recipe = recipe;
                Gives = gives;
            }
        }

        /// <summary>An item a shop only shows once Harts has spent this much there in total.</summary>
        internal sealed class Unlock
        {
            public readonly string ShopId;
            public readonly string ItemId;
            public readonly int Spend;
            /// <summary>What the merchant says when it shows up.</summary>
            public readonly string Line;

            public Unlock(string shopId, string itemId, int spend, string line)
            {
                ShopId = shopId;
                ItemId = itemId;
                Spend = spend;
                Line = line;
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

        // Icons live in Resources/Market/Icons/{Id}.png.
        // The basic frying pan and basic pot come with the shop; the cookware stall sells the upgrades.
        public static readonly Item[] Items =
        {
            new("pan", "코팅 후라이팬", 240, tool: true),
            new("pot", "큰 곰솥", 320, tool: true),
            new("board", "도마", 18, tool: true),
            new("ladle", "국자", 12, tool: true),
            new("fryer", "튀김기", 280, tool: true),
            new("sousvide", "수비드 기계", 450, tool: true, gives: Business.SousVideBeefKey),

            new("recipe_croquette", "감자 크로켓 레시피", 100, recipe: Business.CroquetteKey),
            new("recipe_clam", "바지락 우동 레시피", 80, recipe: Business.ClamUdonKey),
            new("recipe_chicken", "치킨 튀김 레시피", 120, recipe: Business.FriedChickenKey),

            new("potato", "감자", 8, need: 2),
            new("onion", "양파", 6),
            new("scallion", "대파", 5, need: 1),
            new("carrot", "당근", 7),

            new("soy", "간장", 12),
            new("tsuyu", "쯔유", 9, need: 1),
            new("salt", "소금", 4, need: 1),
            new("pepper", "후추", 6, need: 1),
            new("flour", "밀가루", 8),
            new("oil", "식용유", 10, need: 1),
            new("noodle", "우동면", 4, need: 2),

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
            new("cookware", "요리 용품", new[] { "pan", "pot", "fryer", "sousvide", "board", "ladle" },
                "기본 팬이랑 냄비는 있다며? 장사가 붙으면 그때 바꿔도 늦지 않아.",
                "코팅 팬은 기름을 조금만 둘러도 전이 안 들러붙어. 부침개 장사엔 이만한 게 없지.",
                "큰 곰솥 하나면 국물을 한 번에 넉넉히 끓여 둘 수 있어. 손님 많은 날엔 든든할걸.",
                "좋은 도구는 비싸도 오래 가. 한 번 사면 평생 쓰는 거야."),
            new("produce", "농작물 가게", new[] { "potato", "onion", "scallion", "carrot", "recipe_croquette" },
                "어서 와, 하츠!",
                "내일 문 연다며? 감자전 할 거면 이쪽 감자로 가져가. 부쳐 놓으면 겉이 바삭해.",
                "대파는 흰 부분이 굵은 걸 골라. 구우면 단맛이 올라와.",
                "장사 잘되면 우리 감자 덕이라고 소문 좀 내 줘!"),
            new("general", "잡화점", new[] { "soy", "tsuyu", "salt", "pepper", "flour", "oil", "noodle" },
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
        // Cookware is bought only once, so its steps follow the tools: 240 G is either upgrade, 800 G is both plus
        // the fryer. The seafood stall sells its recipe from the start, since no opening dish uses seafood.
        public static readonly Unlock[] Unlocks =
        {
            new("cookware", "fryer", 240, "단골이니까 보여 주는 건데, 튀김기가 새로 들어왔어! 기름 온도를 알아서 맞춰 줘."),
            new("cookware", "sousvide", 800,
                "이건 아무한테나 안 보여 줘. 수비드 기계라고, 고기를 물속에서 천천히 익히는 물건이야. 쓰는 법도 같이 줄게."),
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
            { "chicken", 2 }, { "mince", 4 }, { "flour", 10 }, { "clam", 3 }
        };

        public static int Gold => PlayerPrefs.GetInt(GoldKey, StartingGold);

        public static int Count(Item item) => PlayerPrefs.GetInt(CountPrefix + item.Id, 0);

        /// <summary>Today's price: from the first business day on, town news moves some prices.</summary>
        public static int PriceOf(Item item) => Business.IsOpen ? Business.PriceToday(item) : item.Price;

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
                reason = item.Recipe != null
                    ? "그 레시피는 이미 사 갔잖아."
                    : $"{item.Name}{Business.Josa(item.Name, "은", "는")} 이미 가게에 있잖아.";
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
            return item.Tool && Count(item) > 0;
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

        public static Unlock UnlockOf(Item item)
        {
            foreach (Unlock unlock in Unlocks)
                if (unlock.ItemId == item.Id)
                    return unlock;
            return null;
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
