using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Reflection;
using System.Text;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.UI;
using Object = UnityEngine.Object;

namespace FantasyClinaryArk.EditorTools
{
    internal static class InteractionFlowAudit
    {
        private const BindingFlags Private = BindingFlags.Instance | BindingFlags.NonPublic;
        private static string Output;
        public static void RunBefore() { Output="Logs/InteractionFlowQA/Before"; RunFromCommandLine(); }
        public static void RunAfter() { Output="Logs/InteractionFlowQA/After"; RunFromCommandLine(); }
        private static object Read(object o, string n) => o.GetType().GetField(n, Private).GetValue(o);
        private static void Call(object o, string n, params object[] args) => o.GetType().GetMethod(n, Private).Invoke(o, args);

        public static void RunFromCommandLine()
        {
            Directory.CreateDirectory(Output);
            VegetablePreparationAudit.Run();
            File.Copy("Logs/RecipeLab/VegetablePrep/report.txt",Output+"/preparation.txt",true);
            var report = new StringBuilder(); int issues = 0;
            bool selectedExists = PlayerPrefs.HasKey("RecipeLab.Selected"), tabExists = PlayerPrefs.HasKey("RecipeLab.Tab");
            string selected = PlayerPrefs.GetString("RecipeLab.Selected"); int tab = PlayerPrefs.GetInt("RecipeLab.Tab");
            var scene = EditorSceneManager.OpenPreviewScene("Assets/Scenes/RecipeLab.unity");
            var previous = RenderTexture.active; var target = new RenderTexture(1280, 720, 24);
            try
            {
                RecipeLab lab = null; Camera camera = null;
                foreach (var root in scene.GetRootGameObjects()) { lab ??= root.GetComponentInChildren<RecipeLab>(true); camera ??= root.GetComponentInChildren<Camera>(true); }
                lab.Build();
                if(Output.EndsWith("After",StringComparison.Ordinal))
                {
                    var prepState=new VegetablePrepState(new[] {new PrepVegetable("양파","1/2개",PrepCut.Dice,detailedDice:true), new PrepVegetable("대파","1대",PrepCut.Rings)});
                    var prepContext=new KitchenContext(); var prepGame=new VegetablePrepGame(prepContext,prepState);
                    var phases=(List<Phase>)typeof(PhaseGame).GetField("Phases",Private).GetValue(prepGame);
                    int index=0,completed=0; float elapsed=0,completedAt=-1,maxDelay=0;
                    while(!prepGame.Done && elapsed<100)
                    {
                        elapsed+=.025f; prepContext.Time+=.025f; prepGame.Update(.025f,true);
                        int now=(int)typeof(PhaseGame).GetField("Index",Private).GetValue(prepGame);
                        if(now!=index)
                        {
                            float delay=elapsed-completedAt; maxDelay=Mathf.Max(maxDelay,delay);
                            if(completedAt<0 || delay>phases[index].Act+.051f) issues++;
                            completed++; index=now; completedAt=-1;
                        }
                        if(prepGame.Done) break;
                        var phase=phases[index];
                        if(prepGame.Animation<0 && phase.Value<phase.Lo)
                        {
                            prepContext.PointerDown=true; prepGame.Down(Vector2.zero); // Intentionally no Up or idle pause.
                            if(phase.Value>=phase.Lo)
                            {
                                completedAt=elapsed;
                                if(prepGame.Shout?.Text!="완료!") issues++;
                            }
                        }
                    }
                    report.AppendLine($"onion/scallion without Up or idle: done {prepGame.Done}, ready {prepState.Ready}, score {prepGame.Score}, completed phases {completed}, max animation-only delay {maxDelay:0.000}s");
                    if(!prepGame.Done || !prepState.Ready || prepGame.Score!=100) issues++;
                    // Other cooking phases keep their original pause/timing rules.
                    var tofu=new GdTofuGame(new KitchenContext(),new GdState()); tofu.Down(Vector2.zero); tofu.Update(.7f,true);
                    if(tofu.Action!="drain") issues++;
                    var emptyState=new DongpoState(); var emptyPot=new PotItemsGame(new KitchenContext(),emptyState); emptyPot.Timeout();
                    report.AppendLine($"untouched tofu phase {tofu.Action}; empty dongpo pot after timeout {emptyState.MeatIn}");
                    if(emptyState.MeatIn!=0) issues++;
                }
                var canvas = lab.GetComponentInChildren<Canvas>(); canvas.renderMode = RenderMode.ScreenSpaceCamera; canvas.worldCamera = camera; canvas.planeDistance = 5;
                camera.scene = scene; camera.targetTexture = target;
                void Capture(string name, PotatoKitchen kitchen)
                {
                    Call(kitchen, "UpdateScreen"); Call(kitchen, "DrawArt");
                    lab.GetComponentInChildren<RecipeLabTextLayout>(true)?.Apply(); Canvas.ForceUpdateCanvases();
                    camera.Render(); RenderTexture.active = target;
                    var image = new Texture2D(1280, 720, TextureFormat.RGB24, false);
                    image.ReadPixels(new Rect(0, 0, 1280, 720), 0, 0); image.Apply();
                    File.WriteAllBytes(Output + "/" + name + ".png", image.EncodeToPNG()); Object.DestroyImmediate(image); RenderTexture.active = previous;
                }
                foreach (var recipe in lab.Recipes.Where(r => new[] { "A03", "A07" }.Contains(r.Id)))
                {
                    int[] average = new int[2];
                    var baseline = new List<int>();
                    for (int failure = -1; failure < 2; failure++)
                    {
                        lab.CookRecipe(recipe); var kitchen = lab.Kitchen;
                        var context = (KitchenContext)Read(kitchen, "k"); var art = (PixelCanvas)Read(kitchen, "art");
                        if (failure == -1) { art.SpriteFilter = null; art.BeforeUpload = null; }
                        var steps = (PotatoKitchen.StepDef[])Read(kitchen, "steps");
                        for (int i = 0; i < steps.Length; i++)
                        {
                            if (i > 0) Call(kitchen, "GoIntro", i);
                            kitchen.PilotStart();
                            var mode = typeof(PotatoKitchen).GetField("mode", Private); mode.SetValue(kitchen, Enum.Parse(mode.FieldType, "Play"));
                            ((RectTransform)Read(kitchen, "readyRect")).gameObject.SetActive(false);
                            var game = kitchen.PilotGame; var def = kitchen.PilotStep;
                            var pilot = new RecipePilot(kitchen.PilotDown, kitchen.PilotUp, kitchen.PilotSubmit);
                            if(failure==0 && game is PotItemsGame) Capture("A07_transfer_start",kitchen);
                            var entered=new HashSet<int>();
                            var completedCaptures=new HashSet<string>();
                            bool mid = false; int changed = 0; float time = 0;
                            while (!game.Done && time < def.Time)
                            {
                                time += .05f; context.Time += .05f; game.Update(.05f, true); context.Parts.Update(.05f);
                                if (failure==0 && game is PotItemsGame && Read(game,"phase").ToString()=="Meat")
                                {
                                    int meat=(int)Read(game,"meat");
                                    if(entered.Add(meat))
                                    {
                                        var source=(Vector2)game.GetType().GetField("MeatAt",BindingFlags.Static|BindingFlags.NonPublic).GetValue(null);
                                        var targetAt=DongpoArt.Pot;
                                        kitchen.PilotDown(source); game.Move(targetAt); kitchen.PilotUp(targetAt);
                                        Capture("A07_pointer_meat"+(int)Read(game,"meat"),kitchen);
                                        if((int)Read(game,"meat")!=meat+1) issues++;
                                        report.AppendLine($"pointer meat source {source}: {meat} -> {(int)Read(game,"meat")}");
                                        if(meat==0)
                                        {
                                            bool clear=!new Rect(source.x-35,source.y-38,70,58).Overlaps(new Rect(240,34,73,27));
                                            report.AppendLine($"meat source and arrow clear of gauge {clear}");
                                            if(Output.EndsWith("After",StringComparison.Ordinal) && !clear) issues++;
                                        }
                                    }
                                }
                                else if (failure <= 0 || VegetablePreparation.IsPreparation(def)) pilot.Step(game, def, time);
                                if(failure==0 && game is VegetablePrepGame prep && prep.Shout?.Text=="완료!")
                                {
                                    string label=(prep.Preparation.Vegetable.Onion ? "onion_" : "scallion_")+prep.Action+"_complete";
                                    if(completedCaptures.Add(label)) Capture(label,kitchen);
                                }
                                if (!mid && time >= 2)
                                {
                                    mid = true;
                                    if (failure == 0)
                                    {
                                        Call(kitchen, "DrawArt"); var skinned = (Color32[])art.Buf.Clone();
                                        var filter = art.SpriteFilter; var finish = art.BeforeUpload; art.SpriteFilter = null; art.BeforeUpload = null;
                                        Call(kitchen, "DrawArt");
                                        for (int p = 0; p < skinned.Length; p++) if (!skinned[p].Equals(art.Buf[p])) changed++;
                                        art.SpriteFilter = filter; art.BeforeUpload = finish;
                                        Capture($"{recipe.Id}_step{i + 1:00}_mid", kitchen);
                                    }
                                }
                            }
                            pilot.Release(); var outcome = game.Done ? (game.Score, game.Note) : game.Timeout();
                            Call(kitchen, "Finish", outcome.Item1, outcome.Item2);
                            report.AppendLine($"{recipe.Id} {(failure == -1 ? "baseline" : failure == 0 ? "normal" : "cooking-no-input (prep automatic)")} step{i+1} {def.Name}: {outcome.Item1}, changedPixels {changed}");
                            if (failure == -1) baseline.Add(outcome.Item1);
                            if (failure == 0 && outcome.Item1 != baseline[i]) issues++;
                            if (failure == 0) Capture($"{recipe.Id}_step{i + 1:00}_end", kitchen);
                            if (failure == -1) Capture($"{recipe.Id}_step{i + 1:00}_before", kitchen);
                        }
                        Call(kitchen, "GoResult");
                        if (failure >= 0) average[failure] = (int)Read(kitchen, "total");
                        ((Text)Read(kitchen, "typedText")).text = (string)Read(kitchen, "typedLine");
                        if (failure >= 0) Capture(recipe.Id + (failure == 0 ? "_result" : "_noinput_result"), kitchen);
                        Call(lab, "CloseKitchen");
                    }
                    report.AppendLine($"SUMMARY {recipe.Id}: normal {average[0]}, no-input {average[1]}");
                    if (average[0] < 90 || average[1] >= 100) issues++;
                }
            }
            catch { issues++; throw; }
            finally
            {
                if (selectedExists) PlayerPrefs.SetString("RecipeLab.Selected", selected); else PlayerPrefs.DeleteKey("RecipeLab.Selected");
                if (tabExists) PlayerPrefs.SetInt("RecipeLab.Tab", tab); else PlayerPrefs.DeleteKey("RecipeLab.Tab");
                PlayerPrefs.Save(); RenderTexture.active = previous; EditorSceneManager.ClosePreviewScene(scene); Object.DestroyImmediate(target);
                File.WriteAllText(Output + "/report.txt", $"Scenario stage audit issues {issues}\n" + report);
            }
            Debug.Log($"[InteractionFlowAudit] issues {issues}");
            if (issues > 0) throw new InvalidOperationException("Scenario cooking art audit failed.");
        }
    }
}
