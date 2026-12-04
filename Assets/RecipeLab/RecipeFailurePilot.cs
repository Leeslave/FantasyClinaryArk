using System;
using System.Collections.Generic;
using UnityEngine;

namespace FantasyClinaryArk
{
    /// <summary>Deliberate bad inputs using the same visible gauges as a player. Never changes scores or dish state.</summary>
    internal sealed class RecipeFailurePilot
    {
        private readonly List<Gauge> gauges = new List<Gauge>();
        private readonly Action<Vector2> down, up;
        private readonly Action submit;
        private readonly Vector2 center = new Vector2(PotatoKitchen.ArtW / 2f, PotatoKitchen.ArtH / 2f);
        private string label;
        private float lastValue, observedAt, nextPress, lastPress = -10;
        private bool timed, held, started;
        private readonly bool omitInput;

        internal RecipeFailurePilot(Action<Vector2> down, Action<Vector2> up, Action submit, bool omitInput = false)
        {
            this.down = down;
            this.up = up;
            this.submit = submit;
            this.omitInput = omitInput;
        }

        // These authored failure scenarios miss the initial preparation, then overdo later actions.
        // The game's own timer and scoring still determine every grade.
        internal static bool MissesStep(string recipeId, int step)
        {
            bool prep = VegetablePreparation.HasPreparation(recipeId);
            int original = step - (prep ? 1 : 0);
            return prep && original is 0 or 1
                || original == 0 && recipeId is ("A09" or "A12" or "A25" or "C01" or "C03" or "C08" or "C13" or "C15" or "C21")
                || original == 1 && recipeId is ("A12" or "C17");
        }

        internal void Release()
        {
            if (held) up(center);
            held = false;
        }

        internal void Step(CookingGame game, PotatoKitchen.StepDef def, float time)
        {
            if (omitInput) return;
            gauges.Clear();
            game.Gauges(gauges);
            int at = gauges.FindIndex(g => g.ZoneMin >= 0);
            if (at < 0)
            {
                if (label != null) { Release(); label = null; started = false; }
                // One incomplete preparation action, then let the real time limit judge it.
                if (!started && time > .6f) { submit(); started = true; }
                return;
            }

            Gauge zone = gauges[at];
            float value = zone.Fill >= 0 ? zone.Fill : zone.Marker;
            if (label != zone.Label || value < lastValue - .2f)
            {
                Release();
                label = zone.Label;
                lastValue = value;
                observedAt = time;
                nextPress = time + .65f;
                lastPress = -10;
                timed = false;
                started = false;
            }
            if (value > lastValue + .0001f && time - lastPress > .35f) timed = true;
            lastValue = value;

            // Fill well past the target. If the target already reaches the maximum, underfill instead.
            float badTarget = zone.ZoneMax < .9f ? .98f : Mathf.Max(.01f, zone.ZoneMin * .2f);
            if (def.Demo == PotatoKitchen.Demo.Hold)
            {
                badTarget = Mathf.Max(.01f, zone.ZoneMin * .25f);
                if (time < observedAt + .65f) return;
                if (!started)
                {
                    down(center);
                    held = started = true;
                }
                if (held && value >= badTarget) Release();
                return;
            }

            if (time < nextPress) return;
            if (timed)
            {
                if (value < badTarget) return;
                submit();
            }
            else
            {
                if (value >= badTarget || zone.ZoneMax >= .9f && started) return;
                submit();
                started = true;
            }
            lastPress = time;
            nextPress = time + .3f;
        }
    }
}
