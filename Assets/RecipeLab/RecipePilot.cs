using System;
using System.Collections.Generic;
using UnityEngine;

namespace FantasyClinaryArk
{
    /// <summary>
    /// Plays one kitchen minigame the way a player watching its gauges would, for the lab's headless playtest and
    /// the demo autoplay. Works for the lab's shared minigames and for the main game's 감자전 · 우동 courses.
    /// <list type="bullet">
    /// <item>Hold games are held until the bar reaches the middle of its zone.</item>
    /// <item>Games whose gauge fills by itself (익힘, 굽기) are pressed once the mark is well inside the zone.</item>
    /// <item>Games whose gauge only moves when pressed are pressed until it reaches the zone.</item>
    /// <item>Games without a zone are pressed steadily.</item>
    /// </list>
    /// </summary>
    internal sealed class RecipePilot
    {
        private const float PressGap = .45f;
        private readonly List<Gauge> gauges = new List<Gauge>();
        private readonly Action<Vector2> down, up;
        private readonly Action submit;
        private readonly Vector2 center = new Vector2(PotatoKitchen.ArtW / 2f, PotatoKitchen.ArtH / 2f);
        private bool held, tilting, timed;
        private float nextPress = .4f, lastPress = -1, lastValue = float.NaN;
        private string lastLabel;

        public RecipePilot(Action<Vector2> down, Action<Vector2> up, Action submit)
        {
            this.down = down;
            this.up = up;
            this.submit = submit;
        }

        /// <summary>Lets go of anything held (call when the step or screen changes).</summary>
        public void Release()
        {
            if (held)
                up(center);
            held = false;
        }

        public void Step(CookingGame game, PotatoKitchen.StepDef def, float t)
        {
            gauges.Clear();
            game.Gauges(gauges);

            // 윗물 따라 내기: tilt with the confirm key, straighten up before the starch starts to slide, repeat
            // until the clear water is gone.
            if (game is PourGame && gauges.Count >= 3)
            {
                float left = gauges[0].Fill, tilt = gauges[2].Marker, slide = gauges[2].ZoneMin;
                bool want = left > 0 && (tilting ? tilt < slide - .06f : tilt < slide * .45f);
                if (want != tilting)
                {
                    submit();
                    tilting = want;
                }
                return;
            }

            // 물과 쯔유 붓기 pours a set amount per key press (물 150ml, 쯔유 25ml) and finishes by itself.
            if (game is UdonBrothGame)
            {
                Press(t);
                return;
            }

            int zoneAt = gauges.FindIndex(g => g.ZoneMin >= 0);
            Gauge zone = zoneAt >= 0 ? gauges[zoneAt] : default;
            float value = zoneAt < 0 ? 0 : zone.Fill >= 0 ? zone.Fill : zone.Marker;
            if (def.Demo == PotatoKitchen.Demo.Hold)
            {
                bool want = zoneAt < 0 || value < (zone.ZoneMin + zone.ZoneMax) / 2;
                if (want != held)
                {
                    if (want)
                        down(center);
                    else
                        up(center);
                    held = want;
                }
                return;
            }

            if (zoneAt < 0)
            {
                Press(t);
                return;
            }

            // A step that moves on to a new gauge (기름 붓기 → 기름 온도) is read afresh: watch it a moment first.
            if (zone.Label != lastLabel)
            {
                if (lastLabel != null)
                {
                    timed = false;
                    lastValue = float.NaN;
                    nextPress = Mathf.Max(nextPress, t + .5f);
                }
                lastLabel = zone.Label;
            }

            // A gauge that climbs while nobody presses is a timing gauge.
            if (!float.IsNaN(lastValue) && value > lastValue + 1e-4f && t - lastPress > .35f)
                timed = true;
            lastValue = value;
            if (zone.Label != null && zone.Label.StartsWith("익힘"))
                timed = true;
            if (t < nextPress)
                return;
            bool press = timed
                ? value >= zone.ZoneMin + (zone.ZoneMax - zone.ZoneMin) * .3f && value <= zone.ZoneMax
                : value < zone.ZoneMin;
            if (press)
                Press(t);
        }

        private void Press(float t)
        {
            if (t < nextPress)
                return;
            submit();
            lastPress = t;
            nextPress = t + PressGap;
        }
    }
}
