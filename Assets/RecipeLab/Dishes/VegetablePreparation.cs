using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

namespace FantasyClinaryArk
{
    internal enum PrepCut { Dice, Strips, Chunks, Rings, Bias, Thirds, Lengths, Whole }

    internal sealed class PrepVegetable
    {
        internal readonly string Name, Amount;
        internal readonly PrepCut Cut;
        internal readonly bool Dry;
        internal readonly bool DetailedDice;
        internal readonly Dictionary<string, float> Values = new Dictionary<string, float>();
        internal PrepVegetable(string name, string amount, PrepCut cut, bool dry = false, bool detailedDice = false) { Name = name; Amount = amount; Cut = cut; Dry = dry; DetailedDice = detailedDice; }
        internal bool Onion => Name == "양파";
        internal bool NeedsWeighing => Onion && Amount == "60g";
        internal bool Chili => Name == "청양고추";
        internal bool Zucchini => Name == "애호박";
        internal float V(string key) => Values.TryGetValue(key, out float value) ? value : 0;
        internal void Set(string key, float value) => Values[key] = value;
        internal int Cuts => DetailedDice ? 8 : Cut == PrepCut.Thirds ? 2 : Cut == PrepCut.Lengths ? 3 : Cut == PrepCut.Rings ? 8 : 6;
        internal int CrossCuts => DetailedDice ? 8 : Cut == PrepCut.Dice ? 4 : 2;
        internal int HalveCuts => Amount.Contains("1/4") ? 2 : 1;
        internal bool Ready => Chili ? V("wash") >= 1 && V("trim") >= 1 && V("dry") >= 1 && V("cut") == 8 && V("collect") >= 1 : Zucchini
            ? V("wash") >= 1 && V("trim") >= 2 && V("portion") >= 1 && V("halve") >= 1 && V("place") >= 1 && V("slabs") == 3 && V("strips") == 12 && V("rotate") >= 1 && V("cross") == 6 && V("nextHalf") >= 1 && V("slabs2") == 3 && V("strips2") == 12 && V("rotate2") >= 1 && V("cross2") == 6 && V("collect") >= 1
            : V("trim") >= 1 && V("peel") >= 1 && V("wash") >= 1 && V("collect") >= 1 &&
            (!Onion || V("halve") >= HalveCuts && V("rootend") >= 1) && (Cut == PrepCut.Whole || V("cut") == Cuts) &&
            (Cut != PrepCut.Dice && Cut != PrepCut.Chunks || V("rotate") >= 1 && V("cross") == CrossCuts) && (!Dry || V("dry") >= 1) && (!DetailedDice || V("place") >= 1 && V("grip") >= 1) && (!NeedsWeighing || V("weigh") >= 1);
        internal string Shape => Chili ? "약 3mm 고리" : Zucchini ? "약 5mm 작은 네모" : Cut switch
        {
            PrepCut.Dice => "약 3mm 작은 네모", PrepCut.Strips => "약 3mm 얇은 반달", PrepCut.Chunks => "약 1.5cm 네모",
            PrepCut.Rings => "약 2mm 얇은 고리", PrepCut.Bias => "약 2cm 어슷한 조각", PrepCut.Thirds => "긴 세 토막", PrepCut.Lengths => "긴 네 토막", _ => "큰 덩어리"
        };
    }

    internal sealed class VegetablePrepState
    {
        internal readonly PrepVegetable[] Items;
        internal Action Changed;
        internal int Current;
        internal VegetablePrepState(PrepVegetable[] items) => Items = items;
        internal bool Ready => Items.All(v => v.Ready);
        internal PrepVegetable Vegetable => Items[Mathf.Clamp(Current, 0, Items.Length - 1)];
        internal string Summary => "손질 " + string.Join(" · ", Items.Select(v => v.Name + (v.Ready ? " 준비됨" : " 미완성")));
        internal void Reset() { Current = 0; foreach (var v in Items) v.Values.Clear(); Changed?.Invoke(); }
    }

    /// <summary>
    /// User-requested beginner preparation, before recipes which previously supplied ready-cut aromatics.
    /// Original recipe order, quantities and existing chopping games are preserved. Unprepared vegetables
    /// cannot silently turn into the original course's ready-cut ingredients after a timeout.
    /// </summary>
    internal static class VegetablePreparation
    {
        private static PrepVegetable Onion(string amount, PrepCut cut, bool dry = false) => new PrepVegetable("양파", amount, cut, dry);
        private static PrepVegetable Pa(string amount, PrepCut cut = PrepCut.Rings, string name = "대파") => new PrepVegetable(name, amount, cut);

        internal static PrepVegetable[] Plan(string id) => id switch
        {
            "A03" => new[] { new PrepVegetable("양파", "1/2개", PrepCut.Dice, detailedDice: true), new PrepVegetable("애호박", "1/3개", PrepCut.Dice), Pa("한 줌"), new PrepVegetable("청양고추", "1개", PrepCut.Rings) },
            "A06" => new[] { Pa("한 줌") },
            "A07" => new[] { Pa("1대", PrepCut.Thirds) },
            "A08" => new[] { Onion("1/2개", PrepCut.Strips), Pa("볶기용 반 대 + 마무리용 한 줌") },
            "A09" => new[] { Onion("1/2개", PrepCut.Chunks), Pa("한 줌") },
            "A10" => new[] { Pa("한 줌") },
            "A11" => new[] { Pa("한 줌") },
            "A13" => new[] { Onion("1/2개", PrepCut.Whole), Pa("1대", PrepCut.Whole) },
            "A14" => new[] { new PrepVegetable("양파", "60g", PrepCut.Dice, detailedDice: true) },
            "A16" => new[] { Pa("한 줌", PrepCut.Rings, "쪽파") },
            "A20" => new[] { Pa("1대", PrepCut.Bias) },
            "A23" => new[] { Pa("1대", PrepCut.Lengths) },
            "A25" => new[] { Onion("1/4개", PrepCut.Strips), Pa("한 줌") },
            "A27" => new[] { Onion("소스용 한 줌", PrepCut.Chunks) },
            "A29" => new[] { Onion("토핑용 2~3줌", PrepCut.Dice, true) },
            "C10" => new[] { Onion("1/4개", PrepCut.Strips) },
            "C27" => new[] { Onion("1/2개", PrepCut.Chunks) },
            _ => null
        };

        internal static bool HasPreparation(string id) => Plan(id) != null;
        internal static bool IsPreparation(PotatoKitchen.StepDef step) => step != null && step.Name.StartsWith("재료 손질 · ", StringComparison.Ordinal);

        internal static PotatoKitchen.CustomCourse Include(Recipe recipe, PotatoKitchen.CustomCourse course)
        {
            if (course == null) return null;
            ExplainExistingCuts(recipe.Id, course);
            PrepVegetable[] items = Plan(recipe.Id);
            if (items == null) return course;
            var state = new VegetablePrepState(items);
            Action reset = course.Reset;
            Action<PixelCanvas, KitchenContext> result = course.DrawResult;
            string badLine = course.BadLine;
            state.Changed = () =>
            {
                course.BadLine = state.Ready ? badLine : "손질한 재료가 아직 준비되지 않았어. 껍질과 뿌리부터 확인하고 다시 만들어 보자.";
                if (!state.Ready) course.Measure = state.Summary;
            };
            course.Reset = () => { reset?.Invoke(); state.Reset(); };
            course.DrawResult = (a, k) =>
            {
                if (state.Ready) result?.Invoke(a, k);
                else VegetablePrepArt.Scene(a, state, "", -1, k.Time, true);
            };
            var steps = new List<PotatoKitchen.StepDef> { CreateStep(state) };
            foreach (var original in course.Steps)
            {
                var source = original;
                PotatoKitchen.StepDef step = null;
                step = new PotatoKitchen.StepDef
                {
                    Name = source.Name, Desc = source.Desc, Hint = source.Hint, Clue = source.Clue,
                    Time = source.Time, Stove = source.Stove, Demo = source.Demo,
                    Make = k =>
                    {
                        step.Name = source.Name;
                        step.Desc = state.Ready ? source.Desc : "앞에서 재료 손질을 끝내지 못해 이 조리를 시작하지 못했어요. 결과에서 다시 만들기를 골라 손질부터 해 봐요. " + state.Summary;
                        step.Hint = state.Ready ? source.Hint : "이번 연습을 마치고 손질부터 다시 해 봐요";
                        step.Demo = state.Ready ? source.Demo : PotatoKitchen.Demo.Tap;
                        step.Stove = state.Ready && source.Stove;
                        return state.Ready ? source.Make(k) : new UnpreparedVegetablesGame(k, state);
                    }
                };
                steps.Add(step);
            }
            course.Steps = steps.ToArray();
            return course;
        }

        private static PotatoKitchen.StepDef CreateStep(VegetablePrepState state)
        {
            string names = string.Join("·", state.Items.Select(v => v.Name));
            string shapes = string.Join(" / ", state.Items.Select(v => v.Name + " " + v.Amount + " → " + v.Shape));
            return new PotatoKitchen.StepDef
            {
                Name = "재료 손질 · " + (state.Items.Length > 3 ? "채소 " + state.Items.Length + "종" : names), Time = state.Items.Length * 65, Demo = PotatoKitchen.Demo.Tap,
                Desc = state.Items.Length == 1 && state.Items[0].DetailedDice ? shapes + ". 양파를 반 갈라 평평한 면을 아래로 놓고, 쓸 부분은 저울로60g을 덜어요. 뿌리 앞5mm를 남겨 길이 방향으로 칼집을 넣고, 칼을 내려놓고90° 돌려 직각으로 다져요. 양파·마늘 준비는 합쳐 실제 약5분. 원문에 없어 정한 값: 양파 약3mm·대표 칼질 횟수·뿌리 앞5mm. 노션 분량은 테스트용 권장량이에요." : state.Items.Any(v => v.DetailedDice) ? shapes + ". 양파: 길이 방향 칼집 → 90° 돌리기 → 직각으로 썰기. 애호박: 반 가르기 → 판 → 막대 → 네모. 손끝은 오므려요. 원문에 없어 정한 값: 양파 3mm·뿌리 앞 5mm, 애호박 5mm, 고추 3mm·대표 8번. 고추는 씻고 꼭지를 떼어 물기를 닦은 뒤 송송 썰어 담아요. 대표 조작 횟수. 실제 칼질은 어른과 함께해요." : shapes + ". 껍질·뿌리를 정리하고 씻어요. 양파는 평평한 면을 아래로, 잡는 손끝은 오므려요. " + (state.Items.Any(v => v.DetailedDice) ? "양파는 뿌리를 왼쪽에 두고 끝 5mm를 남겨 세로 칼집을 넣어요. 칼을 내려놓고 양파를 90° 돌려 뿌리가 위로 오게 한 뒤, 아래쪽 끝부터 가로로 썰어요. 애호박은 껍질째 씻고 양 끝을 잘라 1/3개만 써요. 세로로 반 가른 뒤 넓은 면을 아래로 두고 판 → 가는 막대 → 작은 네모 순서로 썰어요. " : "") + "표시선마다 한 번씩 눌러요. 마지막 클릭 후 자동으로 다음 동작이에요. 원문에 없어 정한 값: 손질 크기·게임 조작 횟수" + (state.Items.Any(v => v.DetailedDice) ? "·양파 뿌리 앞 5mm 남기기·애호박 5mm 판/막대/조각" : "") + ". 칼질은 대표 동작만 해요. 실제 칼질은 어른과 함께해요.",
                Hint = "표시선마다 클릭 → 완료 후 자동으로 다음 동작",
                Clue = "사용자 요청으로 보완한 손질 · 원문 재료를 미리 썬 채 주지 않고 직접 준비해요",
                Make = k => new VegetablePrepGame(k, state)
            };
        }

        private static void ExplainExistingCuts(string id, PotatoKitchen.CustomCourse course)
        {
            string guide = id switch
            {
                "A05" or "C06" => "송송 썰기는 파를 가로로 얇게 잘라 작은 고리를 만드는 거예요. 파를 잡는 손끝은 오므리고 칼 뒤에 둬요.",
                "A17" or "B04" or "C09" or "C10" or "C23" => "양파 채썰기는 껍질을 벗긴 양파를 반으로 갈라 평평한 면을 바닥에 놓고, 끝에서부터 얇은 반달로 자르는 거예요.",
                "A24" or "C02" or "C24" => "양파는 껍질을 벗겨 씻고 반으로 갈라 평평한 면을 아래로 놓아요. 길게 자른 뒤 방향을 바꿔 네모로 잘라요. 잡는 손끝은 오므려요.",
                "A26" or "C11" => "양파 다지기는 껍질을 벗겨 반으로 가르고, 평평한 면을 아래로 놓아 길게 자른 뒤 방향을 바꿔 잘게 자르는 거예요.",
                "C20" => "양파 링은 양파를 반으로 가르지 않아요. 껍질을 벗긴 뒤 옆으로 눕혀 동그랗게 썰고, 겹겹의 고리를 하나씩 떼어요.",
                "C03" or "C14" => "파를 선택하면 뿌리와 겉잎을 정리하고 씻은 뒤, 가로로 얇게 썰어 작은 고리로 준비해요. 넣지 않아도 되는 선택 재료예요.",
                _ => null
            };
            if (guide == null) return;
            foreach (var step in course.Steps)
                if ((step.Desc ?? "").Contains("양파") || (step.Desc ?? "").Contains("대파") || (step.Desc ?? "").Contains("쪽파"))
                {
                    step.Desc += " " + guide;
                    // Teach it where it is used; do not repeat the same paragraph throughout the course.
                    break;
                }
        }
    }

    internal sealed class VegetablePrepGame : PhaseGame
    {
        private readonly VegetablePrepState state;
        private readonly Dictionary<string, int> owners = new Dictionary<string, int>();
        private readonly Dictionary<string, string> directions = new Dictionary<string, string>();
        internal VegetablePrepState Preparation => state;
        internal string Action => Finished ? "" : Cur.Key.Split(':')[1];
        internal float Animation => Acting ? T : -1;
        internal VegetablePrepGame(KitchenContext k, VegetablePrepState state) : base(k)
        {
            this.state = state;
            for (int i = 0; i < state.Items.Length; i++)
            {
                var v = state.Items[i];
                if (v.Chili) {
                    AddAction(i, "wash", "청양고추 씻기", "꼭지가 붙은 채 흐르는 물에 씻어요", 1);
                    AddAction(i, "trim", "고추 꼭지 떼기", "초록 꼭지와 단단한 받침만 떼어요", 1);
                    AddAction(i, "dry", "고추 물기 닦기", "키친타월로 겉의 물기를 닦아 미끄럽지 않게 해요", 1);
                    AddAction(i, "cut", "고추 가로로 송송 썰기", "손끝을 오므려 칼 뒤에 두고, 꼭지 쪽부터 약 3mm 간격으로 썰어요. 씨는 남겨요", 8, true, .65f);
                    AddAction(i, "collect", "송송 썬 고추 담아 두기", "씨도 함께 담아요. 손을 씻고 눈을 만지지 않아요", 1);
                    continue;
                }
                if (v.Zucchini) { AddZucchini(i); continue; }
                AddAction(i, "trim", v.Onion ? "양파의 뾰족한 위쪽 자르기" : v.Name + " 뿌리 끝 자르기",
                    v.Onion ? "뿌리 쪽은 남겨야 양파가 흩어지지 않아요" : "흰 줄기 아래의 잔뿌리만 잘라요", 1);
                AddAction(i, "peel", v.Onion ? "갈색 껍질 벗기기" : "시든 겉잎 벗기기", "먹지 않는 겉부분을 벗겨 옆에 놓아요", 1);
                AddAction(i, "wash", v.Onion ? "양파 겉 씻기" : "파의 잎 사이 씻기", v.Onion ? "껍질 조각이 남지 않게 흐르는 물에 씻어요" : "잎을 벌려 사이에 낀 흙을 씻어요", 1);
                if (v.Onion) AddAction(i, "halve", v.HalveCuts == 2 ? "반 가른 양파를 다시 반으로" : "양파 세로로 반 가르기",
                    v.HalveCuts == 2 ? "한 번 더 반 갈라 1/4개를 준비해요" : "반 갈라 평평한 면을 아래로 놓아요", v.HalveCuts);
                if (v.NeedsWeighing) AddAction(i, "weigh", "양파를 저울로60g 덜기", "저울에60g만 덜어요. 양파 크기마다 달라 반 개의 무게를 그대로 믿지 않아요", 1);
                if (v.DetailedDice) AddAction(i, "place", "양파 반쪽 놓기 · 뿌리는 왼쪽", "남은 반쪽은 왼쪽에 두고, 쓸 반쪽은 평평한 면을 아래로 놓아요", 1);
                if (v.Cut != PrepCut.Whole)
                {
                    AddAction(i, "cut", v.DetailedDice ? "① 뿌리–끝과 나란히 칼집" : v.Onion ? (v.Cut == PrepCut.Strips ? "양파 얇은 반달로 썰기" : "양파 길게 나란히 자르기") : v.Name + (v.Cut == PrepCut.Thirds ? " 세 토막으로 자르기" : v.Cut == PrepCut.Lengths ? " 네 토막으로 자르기" : v.Cut == PrepCut.Bias ? " 비스듬히 어슷썰기" : " 얇은 고리로 썰기"),
                        v.DetailedDice ? "화면의 가로 방향으로 칼집을 넣어요. 뿌리 앞 5mm는 남기고, 간격은 3mm예요" : v.Cut == PrepCut.Thirds ? "두 곳을 잘라 긴 세 토막을 만들어요" : v.Cut == PrepCut.Lengths ? "세 곳을 잘라 긴 네 토막을 만들어요" : v.Cut == PrepCut.Bias ? "칼을 비스듬히 기울여 길쭉한 조각을 만들어요" : "손끝은 오므리고, 표시된 선을 따라 한 번씩 잘라요", v.Cuts, true, v.DetailedDice ? .75f : .42f);
                    if (v.Cut == PrepCut.Dice || v.Cut == PrepCut.Chunks)
                    {
                        AddAction(i, "rotate", v.DetailedDice ? "② 양파 전체를 90° 돌리기" : "양파 방향을 바꿔 놓기", v.DetailedDice ? "칼을 내려놓아요. 양파 전체를 돌려 왼쪽 뿌리가 위로 오게 해요" : "길게 자른 선을 가로로 돌려 놓아요", 1, act: v.DetailedDice ? 1f : .42f);
                        if (v.DetailedDice) AddAction(i, "grip", "돌린 뒤 다시 잡기 · 뿌리는 위쪽", "평평한 면은 계속 아래예요. 위쪽 뿌리 가까이를 잡고 손끝을 안으로 오므려요", 1);
                        AddAction(i, "cross", v.DetailedDice ? "③ 아래쪽 끝부터 가로로 잘게 썰기" : "방향 바꿔 " + v.Shape + "로 썰기", v.DetailedDice ? "칼집과 직각으로, 아래쪽 끝부터 3mm 간격으로 썰어요. 손은 칼보다 위쪽에 둬요" : "길게 자른 양파를 가로로 잘라 네모 조각을 만들어요", v.CrossCuts, true, v.DetailedDice ? .75f : .42f);
                    }
                }
                if (v.Onion) AddAction(i, "rootend", "남겨 둔 양파 뿌리 끝 버리기", "딱딱한 뿌리는 먹지 않아요. 잘라 옆에 버려요", 1);
                if (v.Dry) AddAction(i, "dry", "다진 양파의 겉물기 닦기", "키친타월로 가볍게 눌러 겉물기를 닦아요", 1);
                AddAction(i, "collect", v.Name + " 그릇에 담아 두기", v.Cut == PrepCut.Whole ? "잘게 썰지 않아요. 이 요리는 큰 덩어리로 향을 내요" : "칼날 옆면으로 모아 그릇에 옮겨요", 1);
            }
        }

        private void AddZucchini(int i)
        {
            AddAction(i, "wash", "애호박 껍질째 씻기", "껍질도 먹어요. 흐르는 물에 문질러 씻어요", 1);
            AddAction(i, "trim", "애호박 꼭지와 반대쪽 끝 자르기", "왼쪽 꼭지와 오른쪽 끝을 각각 얇게 잘라 버려요", 2);
            AddAction(i, "portion", "애호박 1/3개만 덜기", "전체 길이의 1/3을 잘라 써요. 남은 2/3은 왼쪽에 따로 둬요", 1);
            AddAction(i, "halve", "덜어 낸 토막을 세로로 반 가르기", "긴 방향으로 반 갈라 넓고 평평한 면을 만들어요", 1);
            AddAction(i, "place", "애호박 평평한 면을 아래로 놓기", "굴러가지 않도록 넓은 면을 도마에 붙여요. 껍질은 남겨요", 1);
            AddAction(i, "slabs", "애호박 ① 세로로 5mm 판 만들기", "평평한 면을 아래로 둔 채, 긴 방향으로 5mm 두께의 판을 썰어요", 3, true, .75f);
            AddAction(i, "strips", "애호박 ② 판을 한 장씩 막대로 썰기", "판 4장을 한 장씩 납작하게 놓고, 긴 방향으로 5mm 폭의 막대를 만들어요", 12, true, .75f);
            AddAction(i, "rotate", "애호박 막대 방향을 90° 바꾸기", "칼을 내려놓고 막대의 긴 방향이 위아래를 향하게 돌려요", 1, act: 1f);
            AddAction(i, "cross", "애호박 ③ 막대를 가로로 썰기", "아래쪽 끝부터 5mm 간격으로 잘라 작은 네모를 만들어요", 6, true, .75f);
            AddAction(i, "nextHalf", "다진 절반 담고 남은 반쪽 꺼내기", "처음에 반 가른 두 조각 중 나머지도 썰어요. 손질한 절반은 그릇에 먼저 담아요", 1);
            AddAction(i, "slabs2", "나머지 반쪽 ① 5mm 판 만들기", "같은 1/3개에서 나온 나머지 반쪽이에요. 평평한 면을 아래로 두고 썰어요", 3, true, .75f);
            AddAction(i, "strips2", "나머지 반쪽 ② 판을 막대로 썰기", "나머지 판 4장도 한 장씩 놓고 5mm 폭의 막대로 썰어요", 12, true, .75f);
            AddAction(i, "rotate2", "나머지 막대도 90° 돌리기", "칼을 내려놓고 막대의 긴 방향이 위아래를 향하게 돌려요", 1, act: 1f);
            AddAction(i, "cross2", "나머지 막대 ③ 작은 네모로 썰기", "끝부터 5mm 간격으로 잘라요. 이렇게 해야 덜어 놓은 1/3개를 모두 준비해요", 6, true, .75f);
            AddAction(i, "collect", "썬 애호박 그릇에 담아 두기", "손질한 1/3개 분량을 모아 그릇에 옮겨요. 양파와 따로 두어요", 1);
        }

        private void AddAction(int item, string action, string title, string direction, int count, bool grade = false, float act = .42f)
        {
            PrepVegetable vegetable = state.Items[item];
            string key = item + ":" + action;
            owners[key] = item;
            directions[key] = direction;
            Add(new Phase
            {
                Key = key, Label = title, Lo = count, Hi = count, Max = count,
                Zone = count + "번 → 완료 후 자동 진행", Graded = grade, Act = act,
                Sound = action == "peel" ? Sfx.Peel : action == "wash" ? Sfx.Drip : action == "collect" ? Sfx.Plop : Sfx.Tap,
                Set = value => vegetable.Set(action, value), Text = value => $"{value:0}/{count}",
                Note = value => value < count ? title + "를 끝내지 못했어요" : "표시선보다 더 잘라 모양이 너무 잘게 됐어요"
            });
        }

        protected override void OnPhase(Phase phase) => state.Current = owners[phase.Key];
        protected override void Commit() => state.Changed?.Invoke();
        protected override string Hint => Finished ? "손질한 재료로 조리해요" : directions[Cur.Key];
        protected override string GoodNote() => "손질을 마쳤어요. 준비한 재료로 조리해요";
        public override string Measure() => state.Summary;
        public override void Skip() { foreach (var p in Phases) { p.Value = p.Lo; p.Set?.Invoke(p.Value); } Commit(); }
        public override void Art(PixelCanvas a) => VegetablePrepArt.Scene(a, state, Finished ? "" : Cur.Key.Split(':')[1], Acting ? T : -1, K.Time, false);
        public override void ArtTop(PixelCanvas a)
        {
            if (Finished) return;
            VegetablePrepArt.Tool(a, state, Cur.Key.Split(':')[1], Acting ? T : -1);
        }
        public override void Gauges(List<Gauge> list)
        {
            base.Gauges(list);
            if (list.Count > 0)
            {
                Gauge g = list[0];
                g.ZoneLabel = Finished ? "준비됐어요" : directions[Cur.Key];
                if (!Finished && state.Vegetable.Zucchini && (Action == "strips" || Action == "strips2"))
                {
                    int cuts = Mathf.RoundToInt(state.Vegetable.V(Action));
                    g.Value = cuts >= 12 ? "판 4장 모두 막대로 준비됨" : $"{cuts / 3 + 1}번째 판 · 대표 칼질 {cuts % 3}/3";
                }
                list[0] = g;
            }
        }
    }

    internal sealed class UnpreparedVegetablesGame : CookingGame
    {
        private readonly VegetablePrepState state;
        internal UnpreparedVegetablesGame(KitchenContext k, VegetablePrepState state) : base(k) => this.state = state;
        public override void Update(float dt, bool active)
        {
            if (!active) return;
            Done = true; Score = 0; Note = "손질이 끝나지 않아 조리를 시작하지 못했어요";
        }
        public override (int, string) Timeout() => (0, "손질을 먼저 끝내 주세요");
        public override string Measure() => state.Summary;
        public override void Art(PixelCanvas a) => VegetablePrepArt.Scene(a, state, "", -1, K.Time, false);
        public override void ArtTop(PixelCanvas a) { }
        public override void Gauges(List<Gauge> list) => list.Add(Gauge.Meter("손질부터 확인해요", 0, state.Summary));
    }
}
