using System.Collections.Generic;
using System.Globalization;
using System.Text.RegularExpressions;

namespace FantasyClinaryArk
{
    /// <summary>How a long real-world wait (simmering, resting, chilling) is shown in the game.</summary>
    internal enum WaitKind { None, FastForward, SceneChange }

    internal readonly struct Wait
    {
        // A step at or over this many real minutes is fast-forwarded; at or over an hour it becomes a scene change.
        private const float FastForwardMinutes = 10, SceneChangeMinutes = 60;

        private static readonly Regex Duration =
            new Regex(@"(\d+(?:\.\d+)?)\s*(?:~\s*(\d+(?:\.\d+)?)\s*)?(시간|분|일)(\s*(?:이상|이내|정도|간))?");
        private static readonly string[] Overnight = { "하룻밤", "다음 날", "몇 시간" };
        // Verb forms only: "식힌 다시" (cooled stock) or "재워뒀던 소스" name an ingredient, not a wait.
        private static readonly string[] Resting =
        {
            "숙성", "재워두", "재워 두", "재웁", "휴지", "굳힌다", "굳혀", "식힙니다", "식힌다", "식힌 뒤", "식힌 후",
            "식힌다음", "차게 식", "우리기", "불린 뒤", "불립니다"
        };
        // "잠깐 식혀 썬다" is a breath, not a wait worth a time skip.
        private static readonly string[] Brief = { "잠깐", "잠시" };

        public readonly WaitKind Kind;
        public readonly string Real;

        private Wait(WaitKind kind, string real)
        {
            Kind = kind;
            Real = real;
        }

        public static Wait Detect(string text)
        {
            float longest = 0;
            string label = null;
            foreach (Match m in Duration.Matches(text))
            {
                // "35분이 지나면 …" points back at a wait the previous step already counted.
                string after = text.Substring(m.Index + m.Length).TrimStart();
                if (after.StartsWith("이 지나") || after.StartsWith("지나"))
                    continue;
                float low = float.Parse(m.Groups[1].Value, CultureInfo.InvariantCulture);
                float high = m.Groups[2].Success ? float.Parse(m.Groups[2].Value, CultureInfo.InvariantCulture) : low;
                string unit = m.Groups[3].Value;
                float minutes = unit == "시간" ? high * 60 : unit == "일" ? high * 1440 : high;
                if (minutes > longest)
                {
                    longest = minutes;
                    label = m.Value.Trim();
                }
            }

            foreach (string word in Overnight)
                if (text.Contains(word) && longest < SceneChangeMinutes)
                {
                    longest = SceneChangeMinutes;
                    label = word;
                }

            if (longest >= SceneChangeMinutes)
                return new Wait(WaitKind.SceneChange, label);
            if (longest >= FastForwardMinutes)
                return new Wait(WaitKind.FastForward, label);

            // Resting with no time written: still a wait, but its real length is the original recipe's to decide.
            if (longest <= 0 && !ContainsAny(text, Brief))
                foreach (string word in Resting)
                    if (text.Contains(word))
                        return new Wait(WaitKind.FastForward, "시간 기재 없음");

            return default;
        }

        internal static bool ContainsAny(string text, string[] words)
        {
            foreach (string word in words)
                if (text.Contains(word))
                    return true;
            return false;
        }

        /// <summary>"실제 1시간 이상 유지", or a note that the document gives no time.</summary>
        public string RealLabel => Real == "시간 기재 없음" ? "원문에 시간 기재 없음" : $"실제 {Real} 유지";

        public string Tag => Kind == WaitKind.SceneChange ? "장면 전환" : Kind == WaitKind.FastForward ? "빨리감기" : null;

        public string Suggestion => Kind == WaitKind.SceneChange
            ? "가게 창밖 하늘이 바뀌는 전환 컷으로 넘기고, 화면 구석에 실제 시간을 표시"
            : Kind == WaitKind.FastForward
                ? "김·기포 루프와 벽시계 바늘을 빠르게 돌려 몇 초로 압축하고, 실제 시간을 표시"
                : null;
    }

    internal sealed class FlowStep
    {
        public readonly string Group;
        public readonly RecipeLine Line;
        public readonly List<RecipeLine> Details = new List<RecipeLine>();
        public Wait Wait;

        public FlowStep(string group, RecipeLine line)
        {
            Group = group;
            Line = line;
        }

        public string AllText
        {
            get
            {
                var text = new System.Text.StringBuilder(Line.Text);
                foreach (RecipeLine detail in Details)
                    text.Append(' ').Append(detail.Text);
                return text.ToString();
            }
        }
    }

    /// <summary>
    /// One recipe laid out as the game's 재료 소개 → 조리 → 플레이팅 → 완성 flow, from the document's own sections.
    /// </summary>
    internal sealed class RecipeFlow
    {
        // A last step naming a dish (접시, 그릇) is plating even if it finishes cooking too ("볶은 다음 그릇에 담으면").
        private static readonly string[] Dishware = { "접시", "그릇", "플레이팅" };
        // Softer serving words count only when the step does no more cooking ("불을 올려 구우면" is still cooking).
        private static readonly string[] Serving = { "담는", "담아", "담고", "담으면", "담는다", "곁들", "뿌려", "뿌리고", "뿌린", "올리고", "올려", "올린", "얹", "데코" };
        private static readonly string[] StillCooking =
        {
            "불을", "불로", "불에", "익히", "익힌", "익을", "익힙", "가열", "볶", "끓", "구워", "굽", "튀", "졸", "기름을 빼", "기름을 뺀", "냉장", "식혀"
        };

        public readonly List<RecipeLine> Ingredients = new List<RecipeLine>();
        public readonly List<FlowStep> Cooking = new List<FlowStep>();
        public readonly List<FlowStep> Plating = new List<FlowStep>();
        public readonly List<string> Tips = new List<string>();
        public readonly List<string> Direction = new List<string>();

        /// <summary>True when 플레이팅 was taken from the last cooking steps because the recipe has no plating section.</summary>
        public bool PlatingGuessed;

        public int Waits
        {
            get
            {
                int count = 0;
                foreach (FlowStep step in Cooking)
                    if (step.Wait.Kind != WaitKind.None)
                        count++;
                foreach (FlowStep step in Plating)
                    if (step.Wait.Kind != WaitKind.None)
                        count++;
                return count;
            }
        }

        public static void Build(Recipe recipe)
        {
            var flow = new RecipeFlow();
            recipe.Flow = flow;

            foreach (RecipeBlock block in recipe.Blocks)
            {
                string title = block.Title;
                if (title == "재료" || title == "목록")
                {
                    flow.Ingredients.AddRange(block.Lines);
                    continue;
                }

                if (title.StartsWith("맛과 재현") || title == "선택사항")
                {
                    foreach (RecipeLine line in block.Lines)
                        flow.Tips.Add(line.Text);
                    continue;
                }

                if (title.StartsWith("영상 촬영"))
                {
                    foreach (RecipeLine line in block.Lines)
                        flow.Direction.Add(line.Text);
                    continue;
                }

                bool plating = IsPlating(title);
                // Sub-recipes under 만드는 방법 (소스, 육수 …) keep their name as the step group.
                string group = title.StartsWith("만드는 방법") ? null : title;
                FlowStep last = null;
                foreach (RecipeLine line in block.Lines)
                {
                    if (line.Kind == LineKind.Heading)
                    {
                        group = line.Text;
                        last = null;
                        continue;
                    }

                    if (line.Kind == LineKind.Text && IsTip(line.Text))
                    {
                        flow.Tips.Add(line.Text);
                        continue;
                    }

                    if (line.Indent > 0 && last != null)
                    {
                        last.Details.Add(line);
                        continue;
                    }

                    if (line.Kind == LineKind.Text && last != null)
                    {
                        last.Details.Add(line);
                        continue;
                    }

                    last = new FlowStep(group, line);
                    (plating || (group != null && IsPlating(group)) ? flow.Plating : flow.Cooking).Add(last);
                }
            }

            if (flow.Plating.Count == 0)
                flow.GuessPlating();

            foreach (FlowStep step in flow.Cooking)
                step.Wait = Wait.Detect(step.AllText);
            foreach (FlowStep step in flow.Plating)
                step.Wait = Wait.Detect(step.AllText);
        }

        /// <summary>Moves up to two plating-like last steps (담는다, 올린다, 뿌린다 …) out of 조리.</summary>
        private void GuessPlating()
        {
            int moved = 0;
            while (moved < 2 && Cooking.Count > 1)
            {
                FlowStep last = Cooking[Cooking.Count - 1];
                FlowStep before = Cooking[Cooking.Count - 2];
                if (last.Group != before.Group || !LooksLikePlating(last.AllText))
                    break;
                Cooking.RemoveAt(Cooking.Count - 1);
                Plating.Insert(0, last);
                moved++;
            }

            PlatingGuessed = moved > 0;
        }

        private static bool LooksLikePlating(string text) =>
            Wait.ContainsAny(text, Dishware) ||
            (Wait.ContainsAny(text, Serving) && !Wait.ContainsAny(text, StillCooking));

        private static bool IsPlating(string title) =>
            title.Contains("플레이팅") || title.Contains("조립") || title.Contains("서빙");

        private static bool IsTip(string text) =>
            text.StartsWith("TMI") || text.StartsWith("Tip") || text.StartsWith("TIP") || text.StartsWith("⇒");
    }
}
