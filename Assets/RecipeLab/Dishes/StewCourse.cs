using System;
using System.Collections.Generic;
using UnityEngine;
using static FantasyClinaryArk.Px;

namespace FantasyClinaryArk
{
    // Gate 14 shares input and vessels, while ingredients keep their own silhouettes.
    internal sealed class StewState
    {
        private readonly Dictionary<string, float> values = new Dictionary<string, float>();
        public readonly string Dish;
        public Action Changed;
        public StewState(string dish) => Dish = dish;
        public float this[string key] { get => values.TryGetValue(key, out float v) ? v : 0; set { values[key] = value; Changed?.Invoke(); } }
        public void Reset() { values.Clear(); Changed?.Invoke(); }
        public bool Curry => Dish == "C02" || Dish == "C27";
        public string Summary() => Dish == "C02" ? $"끓임 {this["simmer"]:0}분 · 냉장 {this["night"]:0}시간 · 재가열 {this["reheat"]:0}분" :
            Dish == "C27" ? $"카레 {this["simmer"]:0}분 · 기름 {this["oiltemp"]:0}℃ · 튀김 {this["fry"]:0}분" :
            Dish == "C05" ? $"힘줄 {this["tender"]:0}분 · 무 {this["radishboil"]:0}분 · 약불 {this["stew"]:0}분" :
            $"볶기 {this["beeffry"]:0.#}분 · 조림 {this["stew"]:0}분 · 뜸 {this["rest"]:0}분";
    }

    internal static class StewCourse
    {
        public static PotatoKitchen.CustomCourse Create(Recipe r, string dish, string good, string bad,
            Func<StewState, PotatoKitchen.StepDef[]> steps)
        {
            var s = new StewState(r.Id);
            var course = new PotatoKitchen.CustomCourse { Dish = dish, Stage = r.Id, FinishLabel = "완성된 요리 보기", GoodLine = good, BadLine = bad };
            s.Changed = () => course.Measure = s.Summary();
            course.Reset = s.Reset;
            course.DrawResult = (a, k) => StewArt.Served(a, s, k.Time);
            course.Steps = steps(s);
            course.Measure = s.Summary();
            return course;
        }

        public static PotatoKitchen.StepDef Step(StewState s, string name, string desc, string hint, string clue, string view, bool stove, params Phase[] phases) =>
            new PotatoKitchen.StepDef
            {
                Name = name, Desc = desc, Hint = hint, Clue = clue, Time = Mathf.Max(40, phases.Length * 12), Stove = stove,
                Demo = PotatoKitchen.Demo.Tap, Make = k => new StewGame(k, s, view, hint, phases)
            };

        public static Phase Count(StewState s, string key, string label, int lo = 1, int hi = 1, string unit = "번", Sfx sound = Sfx.Tap) => new Phase
        {
            Key = key, Label = label, Max = Mathf.Max(4, hi * 2 + 2), Lo = lo, Hi = hi, Zone = $"{lo}~{hi}{unit}",
            Set = v => s[key] = v, Sound = sound, Act = .32f, Text = v => $"{v:0}{unit}",
            Note = v => v < lo ? label + " 부족해요" : label + " 너무 많아요"
        };

        public static Phase Time(StewState s, string key, string label, float lo, float hi, string unit = "분", float rate = -1) => new Phase
        {
            Key = key, Label = label, Kind = PhaseKind.Timed, Max = hi * 1.8f + 1, Lo = lo, Hi = hi,
            Rate = rate > 0 ? rate : (lo + hi) / 12f, Zone = $"{lo:0.#}~{hi:0.#}{unit}", Sound = Sfx.Tick, Weight = 2,
            Set = v => s[key] = v, Text = v => $"{v:0.#}{unit} · " + (v < lo ? "아직이에요" : v <= hi ? "지금이에요" : "너무 오래예요"),
            Note = v => v < lo ? label + " 너무 짧아요" : label + " 너무 오래 했어요", Shout = "지금 멈춰요!"
        };

        public static Phase Stir(StewState s, string key, string label, int lo, int hi) => Count(s, key, label, lo, hi, "바퀴", Sfx.Stir);
    }

    internal sealed class StewGame : PhaseGame
    {
        private readonly StewState s;
        private readonly string view, hint;
        // Phase definitions belong to a course; copy them so repeated play never inherits old values.
        public StewGame(KitchenContext k, StewState state, string scene, string help, Phase[] phases) : base(k)
        {
            s = state; view = scene; hint = help;
            foreach (Phase p in phases)
                Add(new Phase { Key = p.Key, Label = p.Label, Kind = p.Kind, Max = p.Max, Lo = p.Lo, Hi = p.Hi,
                    Rate = p.Rate, Zone = p.Zone, Sound = p.Sound, Weight = p.Weight, Act = p.Act, Text = p.Text,
                    Set = p.Set, Note = p.Note, Shout = p.Shout });
        }
        protected override string Hint => hint;
        protected override string GoodNote() => "양과 시간을 맞췄어요. 앞 단계 상태가 그대로 이어져요.";
        protected override void OnPhase(Phase p)
        {
            // The optional bonito branch is absent when no flakes were added.
            if (s.Dish == "C05" && s["flakes"] == 0 && (p.Key == "extract" || p.Key == "strain"))
            { p.Kind = PhaseKind.Anim; p.Dur = .3f; p.Graded = false; }
        }
        protected override void Commit() => s.Changed?.Invoke();
        public override void Skip()
        {
            foreach (Phase p in Phases)
            {
                p.Value = p.Counted ? p.Lo : (p.Lo + p.Hi) / 2;
                p.Set?.Invoke(p.Value);
            }
        }
        public override void Art(PixelCanvas a) => StewArt.Scene(a, s, view, Finished ? "" : Cur.Key, K.Time, Acting ? T : -1);
        public override void ArtTop(PixelCanvas a)
        {
            if (Done || Finished) return;
            string key = Cur.Key;
            if (Cur.Kind == PhaseKind.Timed)
            {
                if(key == "oiltemp" || key == "dashitemp") FrArt.Dial(a,32,79,Cur.Value);
                else TacoGame.Clock(a, 32, 79, Cur.Value);
            }
            else if (view == "radish" && key == "eggpeel")
            {
                if(Acting) a.Blit(HandDown, 235, 85 - Mathf.Sin(T * Mathf.PI) * 7);
                else Arrow(a, 245, 90);
            }
            else if (view == "prep" || view == "radish" || view == "slice")
            {
                float x = key == "cutonion" ? 140 : key == "cutcarrot" ? 218 : key == "cutmeat" ? 267 : 63;
                if (view == "radish") x = key == "eggpeel" ? 245 : 101;
                if (view == "slice") x = 140;
                Knife(a, x, 112 - (Acting ? Mathf.Sin(T * Mathf.PI) * 12 : 13));
            }
            else if(Acting && (key=="fire" || key=="off" || key=="low"))
                a.Blit(HandDown,18,132);
            else if(Acting && StewArt.Transfer(a,s,key,T)) { }
            else if(Acting && view=="coat")
            {
                float x=key=="flour"?66:key=="eggcoat"?160:254;
                a.Blit(HandDown,x-7,82-Mathf.Sin(T*Mathf.PI)*8);
            }
            else if (Acting && (key.Contains("stir") || key == "dissolve" || key == "thicken" || key == "skim"))
            {
                float x = 126 + Mathf.Sin(T * Mathf.PI * 2) * 30, y = 107 + Mathf.Cos(T * Mathf.PI * 2) * 8;
                DongpoArt.Spoon(a, x, y, s.Curry ? StewArt.CurryColor(s) : Hex("#d5af70"), 0);
            }
            else if(Acting && key=="wash")
                a.Blit(HandDown,248,102-Mathf.Sin(T*Mathf.PI)*5);
            else if (Acting && (view == "serve" || view == "odenserve" || view == "nikuserve") && (key == "ladle" || key == "rice" || key == "plate" || key == "cutletplate"))
            {
                float x = Mathf.Lerp(253, key == "rice" ? 74 : 133, T), y = 87 - Mathf.Sin(T * Mathf.PI) * 13;
                if(key == "rice") { RbArt.Lump(a,x,y,8); a.Blit(KitchenArt.Turner,x-5,y+3); }
                else DongpoArt.Spoon(a,x,y,s.Curry ? StewArt.CurryColor(s) : Hex("#d5bd7d"),T>.6f?1:0);
                if(key=="ladle"&&T>.6f)a.FillRect(133,91,2,18,s.Curry?StewArt.CurryColor(s):Hex("#d5bd7d"));
            }
            else if (Acting && view != "cold" && view != "serve")
            {
                // A measured spoon visibly travels to the vessel, including a falling stream.
                float x = Mathf.Lerp(242, 134, T), y = 79 - Mathf.Sin(T * Mathf.PI) * 14;
                Color32 c = key.Contains("soy") ? Hex("#59301f") : key == "carrotin" ? Hex("#ed8a32") : Hex("#f1dfb0");
                DongpoArt.Spoon(a, x, y, c, T > .6f ? 1 : 0);
                if (T > .6f) a.FillRect(134, 85, 2, 18, c);
            }
            else if (!Acting) Arrow(a, view == "cold" ? 242 : 126, 78);
        }
    }
}
