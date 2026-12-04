using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace FantasyClinaryArk
{
    /// <summary>
    /// Demo autopilot for recordings. With "autoplay" in the web build's address (index.html?autoplay) or
    /// "-autoplay" on a player's command line, the lab opens every recipe in turn and plays its minigame course
    /// through, watching the gauges the way a player would. "&amp;from=C01" starts at a recipe and
    /// "&amp;only=A01,A02" plays just those. Each recipe is logged as "[Autoplay] start A01 가지튀김" and the end
    /// as "[Autoplay] done", so a recorder can mark chapters and stop.
    /// </summary>
    internal sealed class RecipeLabAutoplay : MonoBehaviour
    {
        private const float LabPause = 2.2f, IntroPause = 1.4f, GradedPause = 1.8f, ResultPause = 4f;

        private RecipeLab lab;
        private PotatoKitchen.StepDef lastStep;
        private string lastMode;
        private RecipePilot pilot;

        private static string Query => Application.platform == RuntimePlatform.WebGLPlayer
            ? Application.absoluteURL ?? ""
            : string.Join(" ", System.Environment.GetCommandLineArgs());

        internal static bool Requested => Query.Contains("autoplay");

        private IEnumerator Start()
        {
            lab = GetComponent<RecipeLab>();
            yield return new WaitForSecondsRealtime(1.5f);
            List<Recipe> list = Pick();
            string previewMode = Param("preview");
            bool preview = previewMode == "success" || previewMode == "failure";
            Debug.Log($"[Autoplay] begin {list.Count}");
            foreach (Recipe recipe in list)
            {
                lab.Unlock(recipe);
                lab.Select(recipe);
                lab.ScrollTo(recipe);
                lab.ShowTab(1);
                Debug.Log($"[Autoplay] start {recipe.Id} {recipe.Name}");
                yield return new WaitForSecondsRealtime(LabPause);

                if (preview) lab.PreviewRecipe(recipe, previewMode == "failure");
                else lab.CookRecipe(recipe);
                lastStep = null;
                lastMode = null;
                while (lab.KitchenOpen)
                {
                    if (preview)
                    {
                        if (lab.Kitchen.PilotMode == "Result" && lab.Kitchen.PilotTime > ResultPause)
                            lab.Kitchen.PilotServe();
                    }
                    else Drive(lab.Kitchen);
                    yield return null;
                }

                yield return new WaitForSecondsRealtime(.8f);
            }

            Debug.Log("[Autoplay] done");
        }

        private List<Recipe> Pick()
        {
            var list = new List<Recipe>(lab.Recipes);
            string from = Param("from"), only = Param("only");
            if (!string.IsNullOrEmpty(only))
                list = list.FindAll(r => System.Array.IndexOf(only.Split(','), r.Id) >= 0);
            if (!string.IsNullOrEmpty(from))
            {
                int start = list.FindIndex(r => r.Id == from);
                if (start > 0)
                    list.RemoveRange(0, start);
            }

            return list;
        }

        private static string Param(string name)
        {
            string query = Query;
            int at = query.IndexOf(name + "=", System.StringComparison.Ordinal);
            if (at < 0)
                return null;
            string value = query.Substring(at + name.Length + 1);
            int end = value.IndexOfAny(new[] { '&', ' ', '#' });
            return end >= 0 ? value.Substring(0, end) : value;
        }

        private void Drive(PotatoKitchen kitchen)
        {
            string mode = kitchen.PilotMode;
            if (mode != lastMode || kitchen.PilotStep != lastStep)
            {
                pilot?.Release();
                pilot = new RecipePilot(kitchen.PilotDown, kitchen.PilotUp, kitchen.PilotSubmit);
                lastMode = mode;
                lastStep = kitchen.PilotStep;
            }

            float t = kitchen.PilotTime;
            switch (mode)
            {
                case "Intro":
                    if (t > IntroPause)
                        kitchen.PilotStart();
                    break;
                case "Play":
                    pilot.Step(kitchen.PilotGame, kitchen.PilotStep, t);
                    break;
                case "Graded":
                    if (t > GradedPause)
                        kitchen.PilotSubmit();
                    break;
                case "Result":
                    if (t > ResultPause)
                        kitchen.PilotServe();
                    break;
            }
        }
    }
}
