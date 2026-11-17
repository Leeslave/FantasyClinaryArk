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

            public Item(string id, string name, int price, int need = 0)
            {
                Id = id;
                Name = name;
                Price = price;
                Need = need;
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
        public static readonly Item[] Items =
        {
            new("pan", "프라이팬", 35),
            new("pot", "냄비", 42),
            new("board", "도마", 18),
            new("ladle", "국자", 12),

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
            new("cookware", "요리 용품", new[] { "pan", "pot", "board", "ladle" },
                "팬은 써 보고 골라.",
                "손잡이를 쥐어 봐. 손에 착 붙는 게 네 팬이야.",
                "냄비는 바닥이 두꺼워야 국물이 눌어붙지 않아.",
                "새 가게엔 새 국자 하나쯤은 있어야지!"),
            new("produce", "농작물 가게", new[] { "potato", "onion", "scallion", "carrot" },
                "어서 와, 하츠!",
                "내일 문 연다며? 감자전 할 거면 이쪽 감자로 가져가. 부쳐 놓으면 겉이 바삭해.",
                "대파는 흰 부분이 굵은 걸 골라. 구우면 단맛이 올라와.",
                "장사 잘되면 우리 감자 덕이라고 소문 좀 내 줘!"),
            new("general", "잡화점", new[] { "soy", "tsuyu", "salt", "pepper", "flour", "oil", "noodle" },
                "이 간장, 향이 참 좋아.",
                "우동 국물엔 쯔유가 제일 편하지. 물에 타기만 하면 되거든.",
                "후추는 넉넉히 가져가. 우동엔 아끼면 안 돼.",
                "면은 오늘 아침에 뽑은 거야. 쫄깃쫄깃해."),
            new("seafood", "해산물 가게", new[] { "mackerel", "shrimp", "clam", "kelp" },
                "오늘 아침에 들어왔어!",
                "다시마 한 장이면 국물 맛이 확 달라져.",
                "바지락은 소금물에 담가 두면 해감이 돼.",
                "식당 열면 생선 요리도 해 봐. 좋은 놈으로 챙겨 줄게."),
            new("butcher", "정육점", new[] { "beef", "pork", "chicken", "mince" },
                "우동에 넣을 고기니?",
                "우동 고명이면 얇게 썰어 줄게. 국물에 넣지 말고 따로 구워서 올려.",
                "개업 축하해! 단골 되면 좋은 부위 챙겨 줄게.",
                "고기는 결 반대로 썰어야 부드러워.")
        };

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
            { "salt", 30 }, { "oil", 15 }, { "scallion", 4 }, { "tsuyu", 6 }, { "pepper", 20 }, { "beef", 4 }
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
            PlayerPrefs.Save();
            reason = null;
            return true;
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
