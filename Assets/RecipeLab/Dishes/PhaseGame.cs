using System.Collections.Generic;
using UnityEngine;

namespace FantasyClinaryArk
{
    internal enum PhaseKind
    {
        /// <summary>Each tap adds one. The required count completes after its action animation.</summary>
        Count,
        /// <summary>The value climbs by itself (minutes, heat); one tap stops it.</summary>
        Timed,
        /// <summary>The value climbs while held; releasing immediately confirms it.</summary>
        Hold,
        /// <summary>Plays by itself (a pour, a transfer); input is ignored.</summary>
        Anim
    }

    /// <summary>One part of a step: what it counts or times, where the target is, and what to say when it is missed.</summary>
    internal sealed class Phase
    {
        public string Key, Label, Zone = "";
        public PhaseKind Kind = PhaseKind.Count;
        /// <summary>Gauge range and target. For counts these are whole taps (the zone is widened by 0.1 either side).</summary>
        public float Max = 5, Lo = 1, Hi = 1, Start;
        /// <summary>Where the score drops from 100 to <see cref="Mid"/> and then to <see cref="Far"/>; NaN picks a default.</summary>
        public float WideLo = float.NaN, WideHi = float.NaN;
        public int Weight = 1, Mid = 65, Far = 35;
        public bool Graded = true;
        /// <summary>Timed and hold rate per second; anim length in seconds; how long a tap's animation runs.</summary>
        public float Rate = .1f, Dur = 1, Act = .35f;
        public Sfx Sound = Sfx.Tap;
        public System.Func<float, string> Text;
        /// <summary>Called whenever the value changes (writes it into the dish state).</summary>
        public System.Action<float> Set;
        /// <summary>Called after each counted tap (particles, extra sounds).</summary>
        public System.Action OnTap;
        /// <summary>What went wrong, given the value, when this phase was missed.</summary>
        public System.Func<float, string> Note;
        public string Shout;
        public float Value;

        public bool Counted => Kind == PhaseKind.Count;
        public float ZoneLo => Counted ? Mathf.Max(0, Lo - .1f) : Lo;
        public float ZoneHi => Counted ? Hi + .1f : Hi;
    }

    /// <summary>
    /// A step made of phases run one after another (count, timed, hold, anim), graded phase by phase. The gauges follow
    /// the same rules as the hand-written games so the autoplay pilot can read them: each phase has its own label, a
    /// counted phase ends once the player stops pressing, a timed phase starts climbing straight away.
    /// </summary>
    internal abstract class PhaseGame : LabGame, IFlowConfirm
    {
        protected readonly List<Phase> Phases = new List<Phase>();
        protected int Index;
        protected float Act, ActMax = .35f, Wait;
        protected bool Holding;

        protected PhaseGame(KitchenContext k) : base(k) { }

        protected abstract string Hint { get; }
        protected abstract string GoodNote();

        protected bool Finished => Index >= Phases.Count;
        protected Phase Cur => Phases[Mathf.Min(Index, Phases.Count - 1)];
        protected Phase Get(string key) => Phases.Find(p => p.Key == key);
        protected float V(string key) => Get(key)?.Value ?? 0;
        protected bool Is(string key) => !Finished && Cur.Key == key;
        protected int IndexOf(string key) => Phases.FindIndex(p => p.Key == key);
        /// <summary>That phase is over.</summary>
        protected bool Past(string key) => IndexOf(key) < Index;
        /// <summary>That phase has started (or is over).</summary>
        protected bool Reached(string key) => IndexOf(key) <= Index;
        /// <summary>How far the current tap's animation has run (0 when there is none).</summary>
        protected float T => Act > 0 && ActMax > 0 ? 1 - Act / ActMax : 0;
        protected bool Acting => Act > 0;

        protected Phase Add(Phase p)
        {
            p.Value = p.Start;
            Phases.Add(p);
            return p;
        }

        protected void SetValue(Phase p, float v)
        {
            p.Value = v;
            p.Set?.Invoke(v);
            Commit();
        }

        /// <summary>Per-frame work of the dish (particles, its own animations).</summary>
        protected virtual void Tick(float dt) { }

        /// <summary>A new phase has begun.</summary>
        protected virtual void OnPhase(Phase p) { }

        private void Next()
        {
            Index++;
            Holding = Holding && !Finished && Cur.Kind == PhaseKind.Hold;
            if (Finished)
            {
                End();
                return;
            }

            Wait = 0;
            OnPhase(Cur);
        }

        public override void Update(float dt, bool active)
        {
            idle += dt;
            Act = Mathf.Max(0, Act - dt);
            Wait = Mathf.Max(0, Wait - dt);
            Tick(dt);
            if (Done || Finished)
                return;
            Phase p = Cur;
            if (p.Kind == PhaseKind.Anim)
            {
                SetValue(p, Mathf.Min(1, p.Value + dt / p.Dur));
                if (p.Value >= 1)
                    Next();
                return;
            }

            if (!active || Wait > 0)
                return;
            switch (p.Kind)
            {
                case PhaseKind.Count:
                    if (p.Lo > 0 && p.Value >= p.Lo && Act <= 0)
                        Next();
                    break;
                case PhaseKind.Timed:
                    SetValue(p, Mathf.Min(p.Max, p.Value + dt * p.Rate));
                    if (p.Value >= p.Max)
                    {
                        K.Play(p.Sound);
                        Next();
                    }

                    break;
                case PhaseKind.Hold:
                    if (Holding)
                    {
                        idle = 0;
                        SetValue(p, Mathf.Min(p.Max, p.Value + dt * p.Rate));
                        if (p.Value >= p.Max)
                            Holding = false;
                    }
                    else if (p.Value > 0)
                        Next();

                    break;
            }
        }

        public override void Down(Vector2 pt)
        {
            if (Done || Finished)
                return;
            if (Cur.Kind == PhaseKind.Hold)
            {
                if (Wait <= 0)
                {
                    Holding = true;
                    OnHold();
                }

                return;
            }

            Tap();
        }

        /// <summary>Holding has just started (a pour begins).</summary>
        protected virtual void OnHold() { }

        public override void Up(Vector2 pt)
        {
            Holding = false;
            if(!Done && !Finished && Cur.Kind == PhaseKind.Hold && Cur.Value > 0) Next();
        }
        public bool CanConfirm => !Done && !Finished && Cur.Lo <= 0 && (Cur.Counted || Cur.Kind == PhaseKind.Hold);
        public string ConfirmLabel => "선택 완료 · 다음";
        public void ConfirmFlow() { if(CanConfirm) { Holding=false; Next(); } }

        public override void Submit()
        {
            if (!Finished && Cur.Kind == PhaseKind.Hold)
            {
                if (Holding)
                    Up(Ptr);
                else
                    Down(Ptr);
                return;
            }

            if(CanConfirm) ConfirmFlow(); else Tap();
        }

        private void Tap()
        {
            if (Done || Finished || Wait > 0 || Act > .1f)
                return;
            Phase p = Cur;
            if (p.Kind == PhaseKind.Anim)
                return;
            idle = 0;
            if (p.Kind == PhaseKind.Timed)
            {
                K.Play(p.Sound);
                Next();
                return;
            }

            if (p.Value >= p.Max)
                return;
            Act = ActMax = p.Act;
            SetValue(p, p.Value + 1);
            K.Play(p.Sound);
            p.OnTap?.Invoke();
        }

        private int ScoreOf(Phase p, out bool missed)
        {
            float lo = p.ZoneLo, hi = p.ZoneHi, w = p.Hi - p.Lo;
            float wlo = !float.IsNaN(p.WideLo) ? p.WideLo : p.Counted ? lo - 1 : p.Lo - Mathf.Max(w * .6f, p.Max * .06f);
            float whi = !float.IsNaN(p.WideHi) ? p.WideHi : p.Counted ? hi + 1 : p.Hi + Mathf.Max(w * .6f, p.Max * .06f);
            int s = Band(p.Value, lo, hi, wlo, whi, p.Mid, p.Far);
            missed = s < 100;
            return s;
        }

        private void End()
        {
            int total = 0, weight = 0, worst = 101;
            string bad = null;
            foreach (Phase p in Phases)
            {
                if (!p.Graded)
                    continue;
                int s = ScoreOf(p, out bool missed);
                total += s * p.Weight;
                weight += p.Weight;
                if (missed && s < worst)
                {
                    worst = s;
                    bad = p.Note?.Invoke(p.Value) ?? $"{p.Label}: {p.Text?.Invoke(p.Value)}";
                }
            }

            int score = weight > 0 ? total / weight : 100;
            Grade(score, bad ?? GoodNote());
        }

        public override (int, string) Timeout()
        {
            Commit();
            Phase p = Cur;
            bool outside = p.Value < p.ZoneLo || p.Value > p.ZoneHi;
            string note = outside ? p.Note?.Invoke(p.Value) : null;
            // Keep the original timeout score; explain the unfinished action rather than repeating the whole step.
            return (Mathf.RoundToInt(40f * Index / Mathf.Max(1, Phases.Count)), note ?? $"{p.Label} 도중에 시간이 끝났어요.");
        }

        protected string TextOf(Phase p) => p.Text?.Invoke(p.Value) ?? $"{p.Value:0}";

        public override string Measure() => $"{Cur.Label} · {TextOf(Cur)}";

        public override void Gauges(List<Gauge> list)
        {
            Phase p = Cur;
            if (CanConfirm) { list.Add(Plain(p.Label, p.Max > 0 ? p.Value / p.Max : 0, TextOf(p) + " · 선택 완료로 확정")); return; }
            if (p.Kind == PhaseKind.Anim)
                list.Add(Plain(p.Label, p.Value, TextOf(p)));
            else
                list.Add(Zone(p.Label, p.Value, p.Max, p.ZoneLo, p.ZoneHi, TextOf(p), p.Zone));
        }

        public override Callout? Shout
        {
            get
            {
                if (Finished || Done)
                    return null;
                Phase p = Cur;
                if (p.Counted && p.Lo > 0 && p.Value >= p.Lo)
                    return new Callout("완료!", "#a8dcb0", 32);
                if (p.Kind == PhaseKind.Hold && p.Graded && Holding)
                {
                    if (p.Value > p.ZoneHi)
                        return new Callout("너무 오래 했어요. 떼요!", "#edaaa0", 32);
                    if (p.Value >= p.ZoneLo)
                        return new Callout(p.Shout ?? "지금 손을 떼요!", "#a8dcb0", 32);
                }
                bool live = p.Kind == PhaseKind.Timed || p.Kind == PhaseKind.Hold && Holding;
                return live && p.Shout != null && p.Value >= p.Lo && p.Value <= p.Hi ? new Callout(p.Shout, "#a8dcb0") : (Callout?)null;
            }
        }
    }
}
