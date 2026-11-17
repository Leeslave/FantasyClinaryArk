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

        public enum Weather { Clear, Cloudy, Rain, Cold }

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
            public readonly Taste[] Tastes;

            public Menu(string key, string name, int price, Use[] uses, params Taste[] tastes)
            {
                Key = key;
                Name = name;
                Price = price;
                Uses = uses;
                Tastes = tastes;
            }
        }

        // Per serving. Bulk items (salt, oil, tsuyu …) last several servings per bought unit: see Pantry.Servings.
        public static readonly Menu[] Menus =
        {
            new(PotatoPancakeStage.RecipeKey, "감자전", 14,
                new[] { new Use("potato", 1), new Use("salt", 1), new Use("oil", 1) },
                Taste.Cheap, Taste.Pancake, Taste.Light),
            new(PotatoPancakeStage.UdonRecipeKey, "기본 우동", 16,
                new[] { new Use("scallion", 1), new Use("tsuyu", 1), new Use("pepper", 1), new Use("noodle", 1) },
                Taste.Noodle, Taste.Soup, Taste.Warm, Taste.Value),
            new(PotatoPancakeStage.BeefRecipeKey, "소고기 우동", 28,
                new[]
                {
                    new Use("scallion", 1), new Use("tsuyu", 1), new Use("pepper", 1), new Use("noodle", 1),
                    new Use("beef", 1)
                },
                Taste.Noodle, Taste.Soup, Taste.Warm, Taste.Meat, Taste.Hearty)
        };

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

        private static readonly string[] WeatherNames = { "맑음", "흐림", "비", "추운 날" };

        private static readonly string[] WeatherLines =
        {
            "날이 맑아 가볍게 먹을거리를 찾는 손님이 많을 것 같다.",
            "하늘이 흐리다. 손님 발길은 평소와 비슷할 것 같다.",
            "비가 내려 따뜻한 국물 요리와 전을 찾는 손님이 늘 것 같다.",
            "바람이 차가워 뜨끈한 국물을 찾는 손님이 많을 것 같다."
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
            }

            foreach (string key in new[] { DayKey, PhaseKey, SaltKey, SeenKey, ReportKey, LastReportKey })
                PlayerPrefs.DeleteKey(key);
            PlayerPrefs.Save();
        }

        // ------------------------------------------------------------------ outlook

        public static Outlook Today => OutlookFor(Day);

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
                    : Weather.Cold;
                outlook.News = PickNews(rng);
            }

            float expected = BaseGuests * WeekdayGuests[(Mathf.Max(day, 1) - 1) % 7] *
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
            return Mathf.Max(1, Mathf.RoundToInt(item.Price * scale));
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

        // ------------------------------------------------------------------ cooking

        /// <summary>Ingredient uses a plan needs, by item id, in market order.</summary>
        public static List<KeyValuePair<Pantry.Item, int>> Needs(int[] plan)
        {
            var uses = new Dictionary<string, int>();
            for (int m = 0; m < Menus.Length; m++)
                foreach (Use use in Menus[m].Uses)
                {
                    uses.TryGetValue(use.Id, out int sum);
                    uses[use.Id] = sum + use.Amount * plan[m];
                }

            var list = new List<KeyValuePair<Pantry.Item, int>>();
            foreach (Pantry.Item item in Pantry.Items)
                if (uses.TryGetValue(item.Id, out int need))
                    list.Add(new KeyValuePair<Pantry.Item, int>(item, need));
            return list;
        }

        public static bool CanMake(int[] plan)
        {
            foreach (KeyValuePair<Pantry.Item, int> need in Needs(plan))
                if (need.Value > Pantry.UsesLeft(need.Key))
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
                cost += use.Amount * Pantry.AverageCost(item) / Pantry.UsesPer(item);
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

            if (!CanMake(plan))
            {
                reason = "재료가 모자라요.";
                return false;
            }

            for (int m = 0; m < Menus.Length; m++)
            {
                float cost = 0;
                foreach (Use use in Menus[m].Uses)
                    cost += Pantry.Consume(Pantry.Find(use.Id), use.Amount * plan[m]);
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
            public string comment;
            public Line[] lines;

            public int Profit => revenue - cost;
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

            report.comment = Comment(report, outlook);
            PlayerPrefs.SetString(ReportKey, JsonUtility.ToJson(report));
            Pantry.AddGold(report.revenue);
            PlayerPrefs.SetInt(PhaseKey, (int)Phase.Sold);
            PlayerPrefs.Save();
            return report;
        }

        /// <summary>Closes the shop: leftovers are cleared, the ledger is kept as yesterday's, the next day starts.</summary>
        public static void CloseDay()
        {
            if (!IsOpen || Current != Phase.Sold)
                return;

            PlayerPrefs.SetString(LastReportKey, PlayerPrefs.GetString(ReportKey, ""));
            PlayerPrefs.DeleteKey(ReportKey);
            for (int m = 0; m < Menus.Length; m++)
            {
                PlayerPrefs.DeleteKey(MadePrefix + m);
                PlayerPrefs.DeleteKey(CostPrefix + m);
            }

            PlayerPrefs.SetInt(DayKey, Day + 1);
            PlayerPrefs.SetInt(PhaseKey, (int)Phase.Preparation);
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
                Weather.Cold => "추운 날엔 역시 국물이지. ",
                Weather.Clear => "날이 좋으니 거리에 사람이 많았어. ",
                _ => ""
            };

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
