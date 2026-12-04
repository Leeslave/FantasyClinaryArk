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
    internal static class HouseBologneseAudit
    {
        private const BindingFlags Private = BindingFlags.Instance | BindingFlags.NonPublic;
        private const string Output = "Logs/HouseBologneseQA";
        private static object Read(object o, string n) => o.GetType().GetField(n, Private).GetValue(o);
        private static void Call(object o, string n, params object[] args) => o.GetType().GetMethod(n, Private).Invoke(o, args);

        private sealed class Probe : PhaseGame
        {
            internal Probe(PhaseKind kind,float lo,float hi,float max) : base(new KitchenContext())
            { Add(new Phase {Key="probe",Label="직접 입력 검사",Kind=kind,Lo=lo,Hi=hi,Max=max,Rate=1,Act=.1f}); }
            protected override string Hint => "입력 완료 즉시 진행";
            protected override string GoodNote() => "완료";
            protected override void Commit() { }
            public override void Skip() { }
            public override void Art(PixelCanvas a) { }
            public override void ArtTop(PixelCanvas a) { }
        }

        public static void RunFromCommandLine()
        {
            Directory.CreateDirectory(Output);
            var report = new StringBuilder(); int issues = 0;
            var counted=new Probe(PhaseKind.Count,2,2,3);
            counted.Down(Vector2.zero); counted.Update(.11f,true);
            if(counted.Done) issues++;
            counted.Down(Vector2.zero); bool complete=counted.Shout?.Text=="완료!"; counted.Update(.11f,true);
            if(!complete || !counted.Done || counted.Score!=100) issues++;
            var hold=new Probe(PhaseKind.Hold,1,2,3); hold.Down(Vector2.zero); hold.Update(1.4f,true); hold.Up(Vector2.zero);
            if(!hold.Done || hold.Score!=100) issues++;
            var early=new Probe(PhaseKind.Hold,1,2,3); early.Down(Vector2.zero); early.Update(.2f,true); early.Up(Vector2.zero);
            if(!early.Done || early.Score>=100) issues++;
            var optional=new Probe(PhaseKind.Count,0,1,2); optional.Update(5,true);
            if(optional.Done || !optional.CanConfirm) issues++;
            optional.ConfirmFlow(); if(!optional.Done || optional.Score!=100) issues++;
            var timed=new Probe(PhaseKind.Timed,1,2,3); timed.Update(.5f,true); if(timed.Done) issues++;
            timed.Update(.8f,true); timed.Submit(); if(!timed.Done || timed.Score!=100) issues++;
            report.AppendLine($"direct input probes: count/no-Up {counted.Score}, hold immediate release {hold.Score}, early release {early.Score}, explicit optional skip {optional.Score}, timed cooking {timed.Score}; issues {issues}");
            DetailedPreparationAudit.RunFromCommandLine();
            File.Copy("Logs/DetailedPreparationQA/report.txt",Output+"/preparation.txt",true);
            bool selectedExists = PlayerPrefs.HasKey("RecipeLab.Selected"), tabExists = PlayerPrefs.HasKey("RecipeLab.Tab");
            string selected = PlayerPrefs.GetString("RecipeLab.Selected"); int tab = PlayerPrefs.GetInt("RecipeLab.Tab");
            var scene = EditorSceneManager.OpenPreviewScene("Assets/Scenes/RecipeLab.unity");
            var previous = RenderTexture.active; var target = new RenderTexture(1280, 720, 24);
            try
            {
                RecipeLab lab = null; Camera camera = null;
                foreach (var root in scene.GetRootGameObjects()) { lab ??= root.GetComponentInChildren<RecipeLab>(true); camera ??= root.GetComponentInChildren<Camera>(true); }
                lab.Build();
                var canvas = lab.GetComponentInChildren<Canvas>(); canvas.renderMode = RenderMode.ScreenSpaceCamera; canvas.worldCamera = camera; canvas.planeDistance = 5;
                camera.scene = scene; camera.targetTexture = target;
                void Capture(string name, PotatoKitchen kitchen)
                {
                    Call(kitchen, "UpdateScreen"); Call(kitchen, "DrawArt");
                    if(kitchen.PilotMode=="Result") ((Text)Read(kitchen,"typedText")).text=(string)Read(kitchen,"typedLine");
                    lab.GetComponentInChildren<RecipeLabTextLayout>(true)?.Apply(); Canvas.ForceUpdateCanvases();
                    camera.Render(); RenderTexture.active = target;
                    var image = new Texture2D(1280, 720, TextureFormat.RGB24, false);
                    image.ReadPixels(new Rect(0, 0, 1280, 720), 0, 0); image.Apply();
                    File.WriteAllBytes(Output + "/" + name + ".png", image.EncodeToPNG()); Object.DestroyImmediate(image); RenderTexture.active = previous;
                }
                var missing=new HouseBologneseState();
                var ingredientGame=new HouseBologneseGame(new KitchenContext(),missing,3);
                ingredientGame.Down(Vector2.zero); ingredientGame.Update(.6f,true);
                report.AppendLine($"missing garlic prep: garlic in pot {missing.Garlic}");
                if(missing.Garlic!=0) issues++;
                var fast=new HouseBologneseState(); var fastSimmer=new HouseBologneseGame(new KitchenContext(),fast,5);
                for(int frame=0;frame<240;frame++) { fastSimmer.Update(.05f,true); if(frame%3==0) fastSimmer.Submit(); }
                report.AppendLine($"rapid simmer actual accumulated minutes {fast.SimmerMin:0.00}; no synthetic 120-minute grant");
                if(fast.SimmerMin>=120) issues++;
                foreach (var recipe in lab.Recipes.Where(r => new[] { "A14" }.Contains(r.Id)))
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
                            var choices=new HashSet<string>();
                            var foodCaptures=new HashSet<string>();
                            bool mid = false; int changed = 0; float time = 0;
                            while (!game.Done && time < def.Time)
                            {
                                time += .05f; context.Time += .05f; game.Update(.05f, true); context.Parts.Update(.05f);
                                if(failure==0 && game is HouseBologneseGame house)
                                {
                                    string phase=house.Action;
                                    if(foodCaptures.Add(phase+"_start")) Capture($"A14_step{i+1:00}_{phase}_start",kitchen);
                                    if(house.Animation>=.45f && house.Animation<=.65f && foodCaptures.Add(phase+"_mid")) Capture($"A14_step{i+1:00}_{phase}_mid",kitchen);
                                    if(house.Shout?.Text=="완료!" && foodCaptures.Add(phase+"_complete")) Capture($"A14_step{i+1:00}_{phase}_complete",kitchen);
                                }
                                if(failure==0 && game is IFlowConfirm choice && choice.CanConfirm)
                                {
                                    string key=(game is HouseBologneseGame optionalHouse ? optionalHouse.Action+":" : "")+game.Measure();
                                    if(choices.Add(key))
                                    {
                                        lab.GetComponentInChildren<RecipeLabTextLayout>(true)?.Apply();
                                        var button=kitchen.GetComponentsInChildren<Button>(true).FirstOrDefault(x=>x.name=="Recipe explicit completion" && x.gameObject.activeInHierarchy);
                                        if(button==null) { issues++; throw new InvalidOperationException("Explicit completion button missing"); }
                                        Capture($"{recipe.Id}_step{i+1:00}_choice",kitchen);
                                        button.onClick.Invoke();
                                        report.AppendLine($"explicit UI confirmation {recipe.Id} step{i+1}: {key}");
                                    }
                                }
                                else if (failure <= 0 || VegetablePreparation.IsPreparation(def)) pilot.Step(game, def, time);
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
                            if(failure==0 && game is HouseBologneseGame finalHouse)
                            {
                                var v=finalHouse.State;
                                report.AppendLine($"STATE stage{finalHouse.Stage}: garlicPrep={v.GarlicChop}, oil={v.Oil}, beef={v.Beef}, brown={v.BrownMin:0.00}, wine={v.Wine}, wineMin={v.WineMin:0.00}, onion={v.Onion}, garlic={v.Garlic}, tomato={v.Tomato}, crush={v.Crush}, salt={v.Salt}, simmer={v.SimmerMin:0.00}, addedWater={v.AddedWater}, pasta={v.Pasta}, reserve={v.Reserve}, pastaPan={v.PastaPan}, pastaWater={v.PastaWater+v.ExtraWater}, plated={v.Plated}");
                                if(finalHouse.Stage==8 && (v.Beef!=150 || v.Tomato!=200 || v.Onion!=60 || v.Garlic!=10 || v.Salt!=2 || v.PastaPan!=100 || v.PastaWater+v.ExtraWater<30 || v.PastaWater+v.ExtraWater>50 || v.SimmerMin<120 || v.SimmerMin>132 || v.Plated!=1)) issues++;
                            }

                            if (failure == -1) Capture($"{recipe.Id}_step{i + 1:00}_before", kitchen);
                        }
                        Call(kitchen, "GoResult");
                        if (failure >= 0) average[failure] = (int)Read(kitchen, "total");
                        ((Text)Read(kitchen, "typedText")).text = (string)Read(kitchen, "typedLine");
                        if (failure >= 0) Capture(recipe.Id + (failure == 0 ? "_result" : "_noinput_result"), kitchen);
                        Call(lab, "CloseKitchen");
                    }
                    report.AppendLine($"SUMMARY {recipe.Id}: normal {average[0]}, no-input {average[1]}");
                    if (average[0] < 100 || average[1] >= 100) issues++;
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
            Debug.Log($"[HouseBologneseAudit] issues {issues}");
            if (issues > 0) throw new InvalidOperationException("Scenario cooking art audit failed.");
        }
    }
}
