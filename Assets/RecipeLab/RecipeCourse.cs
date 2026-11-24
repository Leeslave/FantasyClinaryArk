using System.Collections.Generic;
using System.Globalization;
using System.Text;
using System.Text.RegularExpressions;
using UnityEngine;

namespace FantasyClinaryArk
{
    /// <summary>
    /// Turns a recipe from the document into a kitchen course: 재료 준비 → the cooking steps as shared minigames
    /// → 플레이팅, at most seven steps (the kitchen's step bar and result list hold seven).
    /// Each step's card shows the document's own words; long waits keep their real time on screen.
    /// </summary>
    internal static class RecipeCourse
    {
        public const int MaxSteps = 7;

        private static readonly Regex AmountPattern =
            new Regex(@"(\d+(?:\.\d+)?)\s*(?:~\s*(\d+(?:\.\d+)?)\s*)?(ml|mL|L|큰술|스푼|작은술|컵|국자|꼬집|T|ts)\b?");
        private static readonly string[] Liquids =
        {
            "물", "육수", "멸치육수", "간장", "진간장", "국간장", "쯔유", "혼쯔유", "소스", "식초", "맛술", "미림", "식용유", "기름", "올리브유", "올리브오일",
            "다시", "우유", "생크림", "국물", "액젓", "사이다", "치킨스톡", "스톡", "쌍화탕", "면수", "전분물", "피클물", "케첩", "물엿", "올리고당"
        };
        private static readonly string[] Stop = { "약간", "적당량", "적당히", "조금", "취향껏", "톡톡", "또는", "한", "반", "소량", "넉넉히", "많이" };
        private static readonly string[] SeasoningWords = { "소금", "후추", "설탕", "고춧가루", "깨", "파슬리", "치즈", "가루", "미원", "다시다", "코코아", "시나몬" };

        // How much each kind should survive when the course has to be shortened (higher = kept).
        private static int Weight(StepKind kind) => kind switch
        {
            StepKind.Gather => 99, StepKind.Plate => 9, StepKind.Sear => 7, StepKind.Fry => 7, StepKind.Simmer => 6, StepKind.Wait => 5,
            StepKind.Chop => 4, StepKind.Pour => 3, StepKind.Stir => 3, _ => 2
        };

        /// <summary>
        /// Recipes the main game already has a hand-made kitchen course for: the lab plays that course as it is
        /// instead of building one from the text.
        /// </summary>
        public static KitchenCourse? StoryCourse(Recipe recipe) => recipe.Id switch
        {
            "A02" => KitchenCourse.Potato,
            "A04" => KitchenCourse.Udon,
            _ => null
        };

        public static PotatoKitchen.CustomCourse Build(Recipe recipe)
        {
            var play = new RecipePlay(recipe);
            List<StepPlan> plans = Plans(recipe, play);
            var steps = new PotatoKitchen.StepDef[plans.Count];
            for (int i = 0; i < plans.Count; i++)
                steps[i] = Def(plans[i], play);

            RecipeFlow f = recipe.Flow;
            string dish = DishName(recipe);
            return new PotatoKitchen.CustomCourse
            {
                Dish = dish,
                Stage = recipe.Id,
                Steps = steps,
                FinishLabel = $"완성된 {Shorten(dish, 8)} 보기",
                Measure = $"재료 {play.Ingredients.Count}가지 · 미니게임 {plans.Count}개" +
                          (f.Waits > 0 ? $" · 시간 넘김 {f.Waits}회" : ""),
                GoodLine = $"{dish}, 레시피대로 잘 나왔어. 식기 전에 가져가자.",
                BadLine = "음… 다음엔 단계마다 조금 더 신경 써 봐야겠어.",
                Reset = () => play.Plated = 0,
                DrawResult = (art, k) =>
                {
                    RecipeArt.Dish(art, 112, 96, 1.7f, play, 12);
                    k.Parts.Draw(art);
                }
            };
        }

        /// <summary>The course's step plans, for the lab's 완성 page too.</summary>
        public static List<StepPlan> Plans(Recipe recipe, RecipePlay play = null)
        {
            play ??= new RecipePlay(recipe);
            var plans = new List<StepPlan>();
            RecipeFlow flow = recipe.Flow;
            int number = 0;
            foreach (FlowStep step in flow.Cooking)
                plans.Add(Classify(step, ++number, false, play));
            foreach (FlowStep step in flow.Plating)
                plans.Add(Classify(step, ++number, true, play));

            // Steps of the same kind in a row are one minigame.
            for (int i = plans.Count - 1; i > 0; i--)
                if (plans[i].Kind == plans[i - 1].Kind && plans[i].Kind != StepKind.Plate)
                    Merge(plans, i - 1, i - 1);

            if (plans.Count == 0 || plans[plans.Count - 1].Kind != StepKind.Plate)
                plans.Add(new StepPlan { Kind = StepKind.Plate, Text = "조리를 마친 요리를 그릇에 담아 완성합니다.", Number = number + 1 });

            // Shorten to fit the kitchen: fold the least important step into its neighbour.
            while (plans.Count > MaxSteps - 1)
            {
                int pick = -1;
                for (int i = 0; i < plans.Count - 1; i++)
                    if (pick < 0 || Weight(plans[i].Kind) < Weight(plans[pick].Kind))
                        pick = i;
                int into = pick + 1 < plans.Count - 1 ? pick + 1 : pick - 1;
                if (into < 0)
                    break;
                Merge(plans, pick, into);
            }

            plans.Insert(0, new StepPlan { Kind = StepKind.Gather, Text = "", Number = 0 });
            foreach (StepPlan plan in plans)
                Name(plan, play);
            return plans;
        }

        /// <summary>Folds step <paramref name="from"/> into its neighbour <paramref name="into"/>, keeping the document's order.</summary>
        private static void Merge(List<StepPlan> plans, int from, int into)
        {
            StepPlan a = plans[Mathf.Min(from, into)], b = plans[Mathf.Max(from, into)], keep = plans[into], gone = plans[from];
            if (from == into)
            {
                // Same kind in a row: from and from + 1.
                b = plans[from + 1];
                keep = Weight(b.Kind) >= Weight(a.Kind) ? b : a;
                gone = keep == a ? b : a;
            }

            keep.Text = a.Text + " → " + b.Text;
            var sources = new List<(int, StepKind, string)>(a.Sources);
            sources.AddRange(b.Sources);
            keep.Sources = sources;
            keep.Number = Mathf.Min(a.Number, b.Number);
            if (keep.Wait.Kind < gone.Wait.Kind)
                keep.Wait = gone.Wait;
            keep.Flip |= gone.Flip;
            keep.Cold |= gone.Cold;
            if (keep.Amount <= 0 && gone.Amount > 0 && keep.Kind == gone.Kind)
            {
                keep.Amount = gone.Amount;
                keep.Unit = gone.Unit;
            }
            plans.Remove(gone);
        }

        private static StepPlan Classify(FlowStep step, int number, bool plating, RecipePlay play)
        {
            string text = step.AllText;
            var plan = new StepPlan { Text = text, Number = number, Wait = step.Wait };
            plan.Flip = text.Contains("뒤집");
            plan.Cold = FoodLook.Has(text, "냉장", "냉동", "차게", "식히", "식힌", "식혀", "식힙", "굳히", "굳힌", "얼린", "얼려");

            if (FoodLook.Has(text, "튀기", "튀겨", "튀긴", "튀깁"))
                plan.Kind = StepKind.Fry;
            else if (FoodLook.Has(text, "끓", "삶", "졸이", "졸여", "졸입", "졸인", "데치", "데쳐", "데친", "우리", "중탕", "쪄", "찌기", "압력솥"))
                plan.Kind = StepKind.Simmer;
            else if (FoodLook.Has(text, "볶", "굽", "구워", "구운", "구우", "부치", "부쳐", "지져", "지지", "그을", "토스팅", "토치", "오븐", "에어프라이어"))
                plan.Kind = StepKind.Sear;
            else if (step.Wait.Kind != WaitKind.None || FoodLook.Has(text, "불리", "불린", "재워", "재우", "재웁", "숙성", "휴지", "냉장", "뜸", "굳히", "굳힌", "식힙", "식힌다", "얼린", "얼려",
                         "절이", "절여", "잠시 둡", "잠시 두", "배어 나"))
                plan.Kind = StepKind.Wait;
            else if (FoodLook.Has(text, "썰", "썹니다", "썬다", "다지", "다져", "다진 뒤", "채 썬", "자르", "잘라", "깍둑", "칼집", "손질", "껍질", "강판", "으깨", "찢", "가위"))
                plan.Kind = StepKind.Chop;
            else if (FindLiquid(text) != null && FoodLook.Has(text, "붓", "부어", "두르", "둘러", "넣", "적셔", "섞어 소스"))
                plan.Kind = StepKind.Pour;
            else if (FoodLook.Has(text, "섞", "버무", "젓", "저어", "풀어", "반죽", "치대", "묻혀", "묻힌", "묻힙", "입힌", "입혀", "비벼", "갈아", "갈아준"))
                plan.Kind = StepKind.Stir;
            else if (FoodLook.Has(text, "간을", "간하", "뿌려", "뿌리", "뿌린") || FindSeasoning(text) != null)
                plan.Kind = plating ? StepKind.Plate : StepKind.Season;
            else
                plan.Kind = plating || FoodLook.Has(text, "담", "올리", "올려", "얹", "곁들", "플레이팅") ? StepKind.Plate : StepKind.Stir;

            plan.Sources.Add((number, plan.Kind, text));
            plan.Stove = plan.Kind == StepKind.Sear || plan.Kind == StepKind.Fry || plan.Kind == StepKind.Simmer ||
                         FoodLook.Has(text, "팬", "냄비", "솥", "웍", "불");
            if (plan.Kind == StepKind.Pour)
            {
                plan.Liquid = FoodFor(FindLiquid(text), play);
                (plan.Amount, plan.Unit) = AmountOf(text, FindLiquid(text));
            }
            else if (plan.Kind == StepKind.Season)
            {
                string seasoning = FindSeasoning(text);
                if (seasoning != null)
                    plan.Food = FoodFor(seasoning, play);
                (plan.Amount, plan.Unit) = AmountOf(text, seasoning);
            }
            return plan;
        }

        /// <summary>Picks the step's name ("가지 썰기"), main ingredient and the word for what is done.</summary>
        private static void Name(StepPlan plan, RecipePlay play)
        {
            string t = plan.Text;
            plan.Food ??= plan.Kind == StepKind.Season || plan.Kind == StepKind.Pour ? null : MainFood(t, play);
            string food = plan.Food != null ? plan.Food.Name + " " : "";
            switch (plan.Kind)
            {
                case StepKind.Gather:
                    plan.Verb = "재료 준비";
                    plan.Name = "재료 꺼내기";
                    break;
                case StepKind.Chop:
                    plan.Verb = FoodLook.Has(t, "다지", "다져") ? "다지기" : FoodLook.Has(t, "껍질", "손질", "칼집") ? "손질하기"
                        : FoodLook.Has(t, "으깨") ? "으깨기" : FoodLook.Has(t, "찢") ? "찢기" : FoodLook.Has(t, "강판", "갈아") ? "갈기" : "썰기";
                    plan.Name = food + plan.Verb;
                    break;
                case StepKind.Stir:
                    plan.Verb = FoodLook.Has(t, "반죽", "치대") ? "반죽하기" : FoodLook.Has(t, "버무", "비벼") ? "버무리기"
                        : FoodLook.Has(t, "묻혀", "묻힌", "묻힙", "입힌", "입혀") ? "옷 입히기" : FoodLook.Has(t, "소스", "양념", "드레싱") ? "양념 만들기" : "섞기";
                    plan.Name = plan.Verb == "양념 만들기" ? plan.Verb : food + plan.Verb;
                    break;
                case StepKind.Pour:
                    plan.Verb = FoodLook.Has(t, "두르", "둘러") ? "두르기" : "붓기";
                    plan.Name = $"{plan.Liquid?.Name ?? "재료"} {plan.Verb}";
                    break;
                case StepKind.Sear:
                    plan.Verb = FoodLook.Has(t, "볶") ? "볶기" : FoodLook.Has(t, "부치", "부쳐", "지져", "지지") ? "부치기"
                        : FoodLook.Has(t, "토스팅") ? "토스팅" : FoodLook.Has(t, "토치") ? "토치로 굽기" : "굽기";
                    plan.Name = food + plan.Verb;
                    break;
                case StepKind.Fry:
                    plan.Verb = "튀기기";
                    plan.Name = food + plan.Verb;
                    break;
                case StepKind.Simmer:
                    plan.Verb = FoodLook.Has(t, "졸이", "졸여", "졸입", "졸인") ? "졸이기" : FoodLook.Has(t, "삶") ? "삶기"
                        : FoodLook.Has(t, "데치", "데쳐", "데친") ? "데치기" : FoodLook.Has(t, "우리") ? "우리기"
                        : FoodLook.Has(t, "압력솥") ? "압력솥에 익히기" : FoodLook.Has(t, "중탕") ? "중탕하기" : "끓이기";
                    plan.Name = food + plan.Verb;
                    break;
                case StepKind.Wait:
                    plan.Verb = FoodLook.Has(t, "불리", "불린") ? "불리기" : FoodLook.Has(t, "재워", "재우", "재웁") ? "재우기"
                        : FoodLook.Has(t, "숙성", "절인", "절이") ? "숙성하기" : FoodLook.Has(t, "휴지") ? "휴지하기"
                        : FoodLook.Has(t, "뜸") ? "뜸 들이기" : FoodLook.Has(t, "굳히", "굳힌") ? "굳히기"
                        : FoodLook.Has(t, "냉장", "차게") ? "차게 두기" : FoodLook.Has(t, "식히", "식힌", "식힙") ? "식히기" : "기다리기";
                    plan.Name = food + plan.Verb;
                    break;
                case StepKind.Season:
                    plan.Verb = "뿌리기";
                    plan.Name = plan.Food != null ? $"{plan.Food.Name} 뿌리기" : "간 맞추기";
                    break;
                default:
                    plan.Verb = "담기";
                    plan.Name = FoodLook.Has(t, "플레이팅", "조립") ? "플레이팅" : FoodLook.Has(t, "올리", "올려", "얹", "토핑") ? "올려 담기" : "그릇에 담기";
                    break;
            }

            plan.Name = Shorten(plan.Name.Trim(), 14);
        }

        private static PotatoKitchen.StepDef Def(StepPlan plan, RecipePlay play)
        {
            var def = new PotatoKitchen.StepDef { Name = plan.Name, Stove = plan.Stove };
            switch (plan.Kind)
            {
                case StepKind.Gather:
                    def.Time = 20 + Mathf.Min(8, play.Ingredients.Count) * 2;
                    def.Demo = PotatoKitchen.Demo.Tap;
                    def.Hint = "선반의 재료를 눌러 쟁반에 모으기";
                    def.Desc = "재료 · " + Shorten(string.Join(", ", play.Ingredients.ConvertAll(f => f.Label)), 150);
                    def.Make = k => new GatherGame(k, play, plan);
                    def.Stove = false;
                    break;
                case StepKind.Chop:
                    def.Time = 15;
                    def.Demo = PotatoKitchen.Demo.Tap;
                    def.Hint = "도마를 톡톡 눌러 썰기";
                    def.Make = k => new ChopGame(k, play, plan);
                    def.Stove = false;
                    break;
                case StepKind.Stir:
                    def.Time = 16;
                    def.Demo = PotatoKitchen.Demo.Circle;
                    def.Hint = "그릇 안에서 빙글빙글 젓기";
                    def.Make = k => new StirGame(k, play, plan);
                    def.Stove = false;
                    break;
                case StepKind.Pour:
                    def.Time = 16;
                    def.Demo = PotatoKitchen.Demo.Hold;
                    def.Hint = "꾹 눌러 붓다가 초록 구간에서 떼기";
                    def.Make = k => new LiquidPourGame(k, play, plan);
                    break;
                case StepKind.Sear:
                case StepKind.Fry:
                    def.Time = plan.Flip ? 24 : 18;
                    def.Demo = plan.Flip ? PotatoKitchen.Demo.Up : PotatoKitchen.Demo.Tap;
                    def.Hint = plan.Flip ? "노릇할 때 팬 눌러 뒤집기 → 한 번 더" : "노릇할 때 팬 누르기";
                    bool deep = plan.Kind == StepKind.Fry;
                    def.Make = k => new SearGame(k, play, plan, deep);
                    def.Stove = true;
                    break;
                case StepKind.Simmer:
                    def.Time = 22;
                    def.Demo = PotatoKitchen.Demo.Hold;
                    def.Hint = "누르면 불이 세지고 떼면 약해져요 · 초록 구간 지키기";
                    def.Make = k => new SimmerGame(k, play, plan);
                    def.Stove = true;
                    break;
                case StepKind.Wait:
                    def.Time = 14;
                    def.Demo = PotatoKitchen.Demo.Hold;
                    def.Hint = "꾹 누르고 있으면 시간이 빨리 흘러요";
                    def.Make = k => new WaitGame(k, play, plan);
                    def.Stove = false;
                    break;
                case StepKind.Season:
                    def.Time = 12;
                    def.Demo = PotatoKitchen.Demo.Tap;
                    def.Hint = "통을 톡톡 눌러 알맞게 뿌리기";
                    def.Make = k => new SeasonGame(k, play, plan);
                    break;
                default:
                    def.Time = 18;
                    def.Demo = PotatoKitchen.Demo.Right;
                    def.Hint = "음식을 끌어 그릇의 점선 위에 놓기";
                    def.Make = k => new PlateGame(k, play, plan);
                    def.Stove = false;
                    break;
            }

            if (plan.Kind != StepKind.Gather)
                def.Desc = Shorten(plan.Text, 150);
            def.Clue = plan.Wait.Kind != WaitKind.None
                ? $"시간 연출 · {plan.Wait.RealLabel} → 게임에서는 {plan.Wait.Tag}"
                : plan.Kind == StepKind.Gather ? $"레시피 {play.Recipe.Id} · 재료 {play.Ingredients.Count}가지"
                : plan.Number > 0 ? $"원문 {plan.Number}번 단계" + (plan.Text.Contains("(보완)") ? " · 보완 단계" : "") : "원문에 없는 마무리 단계 (보완)";
            return def;
        }

        // ------------------------------------------------------------------ words

        /// <summary>"가지 2개" → "가지", "소고기 육전용 홍두깨살 - 차돌박이도 가능" → "소고기".</summary>
        public static string ShortName(string label)
        {
            string text = label;
            int cut = text.IndexOfAny(new[] { '(', '-', '–', ':', ',', '/' });
            if (cut > 0)
                text = text.Substring(0, cut);
            var name = new StringBuilder();
            string[] tokens = text.Trim().Split(new[] { ' ' }, System.StringSplitOptions.RemoveEmptyEntries);
            for (int i = 0; i < tokens.Length; i++)
            {
                string token = tokens[i];
                if (char.IsDigit(token[0]) || System.Array.IndexOf(Stop, token) >= 0)
                    break;
                // Words that only describe the ingredient ("잘 익은 김치", "큰 양파", "해동한 대게") are skipped
                // when the ingredient itself follows.
                if (i + 1 < tokens.Length && !char.IsDigit(tokens[i + 1][0]) && IsModifier(token))
                    continue;
                name.Append(token);
                break;
            }

            // Strip a number glued to the word ("감자3개") and an object particle left from a sentence ("족발을").
            string result = Regex.Replace(name.ToString(), @"\d.*$", "");
            result = result.Trim('.', '·', '‹', '›', '*', '‘', '’', '\'', '"');
            if (result.Length >= 2 && (result.EndsWith("을") || result.EndsWith("를")))
                result = result.Substring(0, result.Length - 1);
            else if (result.Length >= 4 && result.EndsWith("이랑"))
                result = result.Substring(0, result.Length - 2);
            return result;
        }

        private static readonly string[] Modifiers = { "잘", "큰", "작은", "중간", "생", "냉동", "국내산", "어제의", "남은", "준비한", "자숙" };

        private static bool IsModifier(string token) =>
            System.Array.IndexOf(Modifiers, token) >= 0 ||
            (token.Length >= 2 && (token.EndsWith("은") || token.EndsWith("한") || token.EndsWith("된") || token.EndsWith("간")));

        private static Food MainFood(string text, RecipePlay play)
        {
            Food best = null;
            int at = int.MaxValue;
            foreach (Food food in play.Ingredients)
            {
                if (food.Name.Length < 2 && food.Name != "떡" && food.Name != "밥")
                    continue;
                if (food.Seasoning || food.Form == FoodForm.Liquid)
                    continue;
                int index = text.IndexOf(food.Name, System.StringComparison.Ordinal);
                // Steps often drop the last syllable of the listed name ("명란젓" → "명란을 썰어").
                // Only when a particle follows, so "우동 면을" is not read as 우동면 being grilled in a merged step.
                if (index < 0 && food.Name.Length >= 3)
                {
                    string stem = food.Name.Substring(0, food.Name.Length - 1);
                    int s = text.IndexOf(stem, System.StringComparison.Ordinal);
                    if (s >= 0 && "을를이가은는과와도의".IndexOf(Next(text, s + stem.Length)) >= 0)
                        index = s;
                }
                if (index >= 0 && index < at)
                {
                    best = food;
                    at = index;
                }
            }
            return best;
        }

        private static string FindLiquid(string text)
        {
            string best = null;
            int at = int.MaxValue;
            foreach (string word in Liquids)
            {
                int index = text.IndexOf(word, System.StringComparison.Ordinal);
                // "물" inside 물기/불순물/국물 is not water being poured.
                if (word == "물" && index >= 0 && (Next(text, index + 1) == '기' || (index > 0 && "순국면엿피전".IndexOf(text[index - 1]) >= 0)))
                    index = -1;
                if (index >= 0 && (index < at || (index == at && word.Length > best.Length)))
                {
                    best = word;
                    at = index;
                }
            }
            return best;
        }

        private static char Next(string text, int index) => index < text.Length ? text[index] : ' ';

        private static string FindSeasoning(string text)
        {
            foreach (string word in SeasoningWords)
                if (text.Contains(word))
                    return word;
            return null;
        }

        private static Food FoodFor(string word, RecipePlay play)
        {
            if (word == null)
                return null;
            foreach (Food food in play.Ingredients)
                if (food.Name.Contains(word) || word.Contains(food.Name) && food.Name.Length >= 2)
                    return food;
            return new Food(word, word);
        }

        /// <summary>The amount written next to <paramref name="word"/> in the step ("물 600ml" → 600, "ml").</summary>
        private static (float, string) AmountOf(string text, string word)
        {
            int from = word != null ? Mathf.Max(0, text.IndexOf(word, System.StringComparison.Ordinal)) : 0;
            Match m = AmountPattern.Match(text, from);
            if (!m.Success || m.Index - from > 24)
                return (0, "");
            float low = float.Parse(m.Groups[1].Value, CultureInfo.InvariantCulture);
            float high = m.Groups[2].Success ? float.Parse(m.Groups[2].Value, CultureInfo.InvariantCulture) : low;
            string unit = m.Groups[3].Value;
            unit = unit == "mL" ? "ml" : unit == "T" || unit == "스푼" ? "큰술" : unit == "ts" ? "작은술" : unit;
            float value = (low + high) / 2;
            if (unit == "L")
            {
                value *= 1000;
                unit = "ml";
            }
            return (value, unit);
        }

        private static string DishName(Recipe recipe)
        {
            // "01화 · 빨간 비엔나 소시지" → "빨간 비엔나 소시지"
            string name = recipe.Name;
            int dot = name.IndexOf(" · ", System.StringComparison.Ordinal);
            return dot >= 0 && recipe.Category == 2 ? name.Substring(dot + 3) : name;
        }

        private static string Shorten(string text, int max) => text.Length <= max ? text : text.Substring(0, max - 1) + "…";
    }
}
