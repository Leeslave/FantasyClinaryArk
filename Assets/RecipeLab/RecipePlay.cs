using System.Collections.Generic;
using UnityEngine;
using static FantasyClinaryArk.Px;

namespace FantasyClinaryArk
{
    /// <summary>What an ingredient looks like on the counter: a lump, a bottle, a jar of powder, greens …</summary>
    internal enum FoodForm { Solid, Leaf, Liquid, Powder, Noodle, Grain, Egg }

    /// <summary>One ingredient of the recipe as the minigames draw it.</summary>
    internal sealed class Food
    {
        public readonly string Name;   // short name: "가지", "감자전분"
        public readonly string Label;  // the document's line: "가지 2개"
        public readonly FoodForm Form;
        public readonly Color32 Color;
        public readonly Color32[] Ramp;
        public readonly bool Seasoning;

        public Food(string name, string label)
        {
            Name = name;
            Label = label;
            (Form, Color, Seasoning) = FoodLook.Of(name + " " + label);
            Ramp = RecipeArt.RampOf(Color);
        }
    }

    /// <summary>Keyword → look table for the recipe document's ingredients. Unknown ones are a warm neutral lump.</summary>
    internal static class FoodLook
    {
        private static readonly (string[] Keys, FoodForm Form, string Hex, bool Seasoning)[] Table =
        {
            (new[] { "식용유", "올리브유", "올리브오일", "기름", "참기름", "고추기름", "향미유" }, FoodForm.Liquid, "#e2b347", true),
            (new[] { "간장", "쯔유", "노추", "굴소스", "액젓", "피쉬소스", "우스터", "돈가스소스", "데리야끼" }, FoodForm.Liquid, "#4f2913", true),
            (new[] { "식초", "맛술", "미림", "사이다", "물엿", "올리고당", "매실청", "유자청", "레몬즙", "라임즙" }, FoodForm.Liquid, "#d9b45a", true),
            (new[] { "우유", "생크림", "연유" }, FoodForm.Liquid, "#f4efe2", false),
            (new[] { "육수", "스톡", "다시", "물", "쌍화탕", "주스" }, FoodForm.Liquid, "#86b2b6", false),
            (new[] { "케첩", "토마토", "볼로네제", "바비큐" }, FoodForm.Liquid, "#c0392b", false),
            (new[] { "고춧가루", "고추가루", "고추장", "두반장", "페페론치노", "파프리카 파우더" }, FoodForm.Powder, "#b8322a", true),
            (new[] { "된장", "카레", "짜장", "춘장" }, FoodForm.Powder, "#7a4a22", true),
            (new[] { "소금", "설탕", "흑설탕", "미원", "다시다", "조미료", "전분", "밀가루", "부침가루", "가루", "빵가루", "후추", "깨", "시나몬", "이스트", "강력분", "코코아" }, FoodForm.Powder, "#efe6d2", true),
            (new[] { "마요", "머스터드", "크림치즈", "마스카포네", "버터" }, FoodForm.Solid, "#f3e3a2", false),
            (new[] { "치즈", "그라나", "파르메산", "모짜렐라" }, FoodForm.Solid, "#f2cf63", false),
            (new[] { "계란", "달걀", "노른자" }, FoodForm.Egg, "#f3c64c", false),
            (new[] { "밥", "쌀" }, FoodForm.Grain, "#f4eedd", false),
            (new[] { "면", "우동", "라면", "국수", "파스타", "스파게티", "짜왕", "사리" }, FoodForm.Noodle, "#f1e0b4", false),
            (new[] { "떡" }, FoodForm.Solid, "#f6f0e2", false),
            (new[] { "당근", "파프리카" }, FoodForm.Solid, "#e07a2e", false),
            (new[] { "대파", "쪽파", "파김치", "부추", "참나물", "오이", "브로콜리", "샐러드", "루꼴라", "깻잎", "시소", "차이브", "피망", "청양", "고추", "궁채", "양배추", "적채", "파슬리", "애호박", "호박", "파" }, FoodForm.Leaf, "#5c9e68", false),
            (new[] { "김치" }, FoodForm.Solid, "#d0532e", false),
            (new[] { "가지" }, FoodForm.Solid, "#6b3a7a", false),
            (new[] { "감자" }, FoodForm.Solid, "#d8b862", false),
            (new[] { "양파" }, FoodForm.Solid, "#eadfc4", false),
            (new[] { "마늘", "생강" }, FoodForm.Solid, "#efe2c4", false),
            (new[] { "두부", "어묵", "유부" }, FoodForm.Solid, "#f2ead6", false),
            (new[] { "버섯" }, FoodForm.Solid, "#b08c64", false),
            (new[] { "미역", "김", "다시마", "가쓰오", "가스오" }, FoodForm.Leaf, "#2f4a2e", false),
            (new[] { "스팸", "소시지", "비엔나", "베이컨", "살시치아", "페퍼로니", "참치" }, FoodForm.Solid, "#cf6a5c", false),
            (new[] { "닭" }, FoodForm.Solid, "#e8b49a", false),
            (new[] { "연어", "새우" }, FoodForm.Solid, "#f08a5d", false),
            (new[] { "명란", "꽃게", "대게", "게살", "게다리" }, FoodForm.Solid, "#e07a74", false),
            (new[] { "전갱이", "꽁치", "생선", "굴", "앤초비" }, FoodForm.Solid, "#b8c4cc", false),
            (new[] { "소고기", "돼지", "삼겹", "목심", "등심", "안심", "앞다리", "사태", "족발", "우삼겹", "차돌", "홍두깨", "고기", "힘줄", "육회", "국거리" }, FoodForm.Solid, "#b5454d", false),
            (new[] { "식빵", "바게트", "빵", "토르티야", "레이디", "반죽", "버거 번" }, FoodForm.Solid, "#d6a46c", false),
            (new[] { "수박" }, FoodForm.Solid, "#e8524a", false),
            (new[] { "멜론" }, FoodForm.Solid, "#b8d88a", false),
            (new[] { "유자", "레몬", "라임", "사과" }, FoodForm.Solid, "#f2d24a", false),
            (new[] { "올리브" }, FoodForm.Solid, "#5a6b2a", false),
            (new[] { "얼음" }, FoodForm.Solid, "#dcefec", false),
            (new[] { "낫토", "콩" }, FoodForm.Solid, "#a87a3a", false)
        };

        public static bool Known(string text)
        {
            foreach (var (keys, _, _, _) in Table)
                foreach (string key in keys)
                    if (text.Contains(key))
                        return true;
            return false;
        }

        public static (FoodForm, Color32, bool) Of(string text)
        {
            foreach (var (keys, form, hex, seasoning) in Table)
                foreach (string key in keys)
                    if (text.Contains(key))
                        return (form, Hex(hex), seasoning);
            return (FoodForm.Solid, Hex("#c9a070"), false);
        }

        /// <summary>A plain, unseasoned broth: the colour <see cref="Broth"/> gives when nothing in the text tints it.</summary>
        public static readonly Color32 Plain = Hex("#d8c89c");

        /// <summary>The broth colour a soup made from this text would have.</summary>
        public static Color32 Broth(string text)
        {
            if (Has(text, "고추장", "고춧가루", "고추가루", "김치", "짬뽕", "떡볶이", "두반장"))
                return Hex("#b8402a");
            if (Has(text, "카레"))
                return Hex("#b8862b");
            if (Has(text, "된장"))
                return Hex("#8a5a2a");
            if (Has(text, "간장", "쯔유", "노추", "우동", "동파", "족발", "조림", "니쿠자가"))
                return Hex("#9a5420");
            if (Has(text, "미역"))
                return Hex("#76805a");
            if (Has(text, "녹차", "오차즈케", "차밥"))
                return Hex("#b4b46a");
            if (Has(text, "짜장", "짜왕", "춘장"))
                return Hex("#3e2a1c");
            if (Has(text, "토마토", "볼로네제", "나폴리탄", "케첩"))
                return Hex("#b2432c");
            if (Has(text, "크림", "라구"))
                return Hex("#efe4c8");
            return Plain;
        }

        public static bool Has(string text, params string[] words)
        {
            foreach (string word in words)
                if (text.Contains(word))
                    return true;
            return false;
        }
    }

    /// <summary>How a dish is served on the result screen.</summary>
    internal enum DishStyle { Plate, Bowl, Soup }

    /// <summary>What sits on a plate: a heap, golden fried pieces, a flat pancake, a nest of noodles or a dessert.</summary>
    internal enum DishLook { Pile, Fried, Pancake, Noodles, Pudding, Tiramisu, Scoop }

    /// <summary>The recipe as one kitchen run sees it: ingredients, how the dish looks and what was plated.</summary>
    internal sealed class RecipePlay
    {
        public readonly Recipe Recipe;
        public readonly List<Food> Ingredients = new List<Food>();
        public readonly List<Food> Main = new List<Food>();
        public readonly DishStyle Style;
        public readonly Color32 Broth;
        public readonly DishLook Look;
        /// <summary>True when the dish has a coloured sauce or broth (not the plain default).</summary>
        public readonly bool Sauced;
        public int Plated;

        public RecipePlay(Recipe recipe)
        {
            Recipe = recipe;
            foreach (RecipeLine line in recipe.Flow.Ingredients)
            {
                if (line.Indent > 0 || (line.Kind != LineKind.Bullet && line.Kind != LineKind.Step))
                    continue;
                string name = RecipeCourse.ShortName(line.Text);
                if (name.Length > 0 && Ingredients.Find(f => f.Name == name) == null)
                    Ingredients.Add(new Food(name, line.Text));
            }

            // Recipes without an ingredient list (상마카세 notes) still get their foods from the steps.
            if (Ingredients.Count == 0)
                foreach (FlowStep step in recipe.Flow.Cooking)
                    foreach (string word in step.Line.Text.Split(' ', ',', '·'))
                    {
                        string name = RecipeCourse.ShortName(word);
                        // "끓으면", "먹으면" hold 면 but are verbs, not noodles.
                        bool verb = name.EndsWith("으면") || name.EndsWith("하면") || name.EndsWith("되면") || name.EndsWith("이면");
                        if (name.Length >= 2 && !verb && Ingredients.Count < 6 && FoodLook.Known(name) &&
                            Ingredients.Find(f => f.Name == name) == null)
                            Ingredients.Add(new Food(name, word));
                    }

            foreach (Food food in Ingredients)
                if (!food.Seasoning && food.Form != FoodForm.Liquid && Main.Count < 4)
                    Main.Add(food);
            if (Main.Count == 0)
                Main.Add(Ingredients.Count > 0 ? Ingredients[0] : new Food(recipe.Name, recipe.Name));

            string all = recipe.Name + " " + string.Join(" ", recipe.Flow.Cooking.ConvertAll(s => s.AllText));
            string name0 = recipe.Name;
            Style = FoodLook.Has(name0, "국", "찌개", "탕", "우동", "라면", "짬뽕", "오뎅", "술밥", "오차즈케", "차밥", "히야지루", "미역")
                ? DishStyle.Soup
                : FoodLook.Has(name0, "밥", "카레", "덮밥", "돈", "떡볶이", "낫토", "맘마", "솥")
                    ? DishStyle.Bowl
                    : DishStyle.Plate;
            if (Style == DishStyle.Soup && FoodLook.Has(name0, "탕수육"))
                Style = DishStyle.Plate;

            // The dish's own name decides its colour first, so a pinch of chilli in one step does not turn 오차즈케 red.
            Color32 named = FoodLook.Broth(name0);
            Broth = !Same(named, FoodLook.Plain) ? named : FoodLook.Broth(all);
            Sauced = !Same(Broth, FoodLook.Plain);

            string clean = name0.Split('(')[0].Trim();
            Look = FoodLook.Has(name0, "푸딩") ? DishLook.Pudding
                : FoodLook.Has(name0, "티라미수") ? DishLook.Tiramisu
                : FoodLook.Has(name0, "샤베트", "아이스") ? DishLook.Scoop
                : FoodLook.Has(name0, "파스타", "스파게티", "국수", "야키소바", "짜장면", "알리오올리오") ? DishLook.Noodles
                : clean.EndsWith("전") || FoodLook.Has(name0, "피자") ? DishLook.Pancake
                : FoodLook.Has(name0, "튀김", "까스", "가스", "탕수육", "어니언링", "후라이", "가라아게", "코바") ? DishLook.Fried
                : DishLook.Pile;
        }

        private static bool Same(Color32 a, Color32 b) => a.r == b.r && a.g == b.g && a.b == b.b;

        /// <summary>The colour of the noodles in this dish (a plain wheat noodle when none is listed).</summary>
        public Color32 NoodleColor
        {
            get
            {
                Food noodle = Ingredients.Find(f => f.Form == FoodForm.Noodle);
                return noodle != null ? noodle.Color : Hex("#f1e0b4");
            }
        }
    }
}
