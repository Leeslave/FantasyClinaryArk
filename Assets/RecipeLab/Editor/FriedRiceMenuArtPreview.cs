using System;
using System.Collections.Generic;
using System.IO;
using System.Reflection;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;
using Object = UnityEngine.Object;

namespace FantasyClinaryArk.EditorTools
{
    /// <summary>Renders the actual business UI without changing a saved scene or player progress.</summary>
    [InitializeOnLoad]
    internal static class FriedRiceMenuArtPreview
    {
        private const string Request = "Logs/FriedRiceMenuArtPreview.request";
        private const string Output = "ArtTest/InGame";
        private const string Asset = "Assets/Resources/Business/Menus/EggFriedRice.png";
        private const BindingFlags Private = BindingFlags.NonPublic | BindingFlags.Instance;

        static FriedRiceMenuArtPreview() => EditorApplication.update += Poll;

        private static void Poll()
        {
            if (!File.Exists(Request) || EditorApplication.isCompiling || EditorApplication.isPlayingOrWillChangePlaymode) return;
            try { File.Delete(Request); }
            catch (IOException) { return; }
            try { Capture(); }
            catch (Exception error)
            {
                Directory.CreateDirectory(Output);
                File.WriteAllText(Output + "/capture-error.txt", error.ToString());
                Debug.LogException(error);
            }
        }

        [MenuItem("하츠의 식당/계란볶음밥 메뉴 이미지 확인", priority = 6)]
        public static void Capture()
        {
            Directory.CreateDirectory(Output);
            var importer = (TextureImporter)AssetImporter.GetAtPath(Asset);
            importer.textureType = TextureImporterType.Default;
            importer.filterMode = FilterMode.Point;
            importer.mipmapEnabled = false;
            importer.alphaIsTransparency = true;
            importer.npotScale = TextureImporterNPOTScale.None;
            importer.textureCompression = TextureImporterCompression.Uncompressed;
            importer.SaveAndReimport();
            var texture = Resources.Load<Texture2D>("Business/Menus/EggFriedRice");
            if (texture == null || texture.width != 384 || texture.height != 384 || texture.filterMode != FilterMode.Point)
                throw new InvalidOperationException("The menu texture did not import at its original size with point filtering.");

            var prefs = new Dictionary<string, int?>();
            void Set(string key, int value)
            {
                prefs[key] = PlayerPrefs.HasKey(key) ? PlayerPrefs.GetInt(key) : (int?)null;
                PlayerPrefs.SetInt(key, value);
            }
            var scene = EditorSceneManager.NewPreviewScene();
            var previous = RenderTexture.active;
            var target = new RenderTexture(1280, 720, 24);
            try
            {
                Set("Business.Day", 4);
                Set("Business.Phase", 0);
                for (int i = 0; i < Business.Menus.Length; i++)
                    Set(Business.Menus[i].Key, i < 3 || Business.Menus[i].Key == Business.FriedRiceKey ? 1 : 0);

                var cameraObject = new GameObject("Menu art preview camera", typeof(Camera));
                SceneManager.MoveGameObjectToScene(cameraObject, scene);
                var camera = cameraObject.GetComponent<Camera>();
                camera.transform.position = new Vector3(0, 0, -10);
                camera.orthographic = true;
                camera.orthographicSize = 360;
                camera.clearFlags = CameraClearFlags.SolidColor;
                camera.backgroundColor = new Color32(32, 22, 22, 255);
                camera.targetTexture = target;
                camera.scene = scene;

                var canvasObject = new GameObject("Actual business UI", typeof(RectTransform), typeof(Canvas));
                SceneManager.MoveGameObjectToScene(canvasObject, scene);
                var canvas = canvasObject.GetComponent<Canvas>();
                canvas.renderMode = RenderMode.ScreenSpaceCamera;
                canvas.worldCamera = camera;
                canvas.planeDistance = 5;
                RectTransform Stretch(string name)
                {
                    var rect = (RectTransform)new GameObject(name, typeof(RectTransform)).transform;
                    rect.SetParent(canvas.transform, false);
                    rect.anchorMin = Vector2.zero;
                    rect.anchorMax = Vector2.one;
                    rect.offsetMin = rect.offsetMax = Vector2.zero;
                    return rect;
                }
                var backdrop = Stretch("Shop background").gameObject.AddComponent<RawImage>();
                backdrop.texture = Resources.Load<Texture2D>("Business/ShopOpen");
                var desk = Stretch("Business Desk").gameObject.AddComponent<BusinessDesk>();
                desk.Setup(AssetDatabase.LoadAssetAtPath<Font>("Assets/TitleScreen/Fonts/NanumMyeongjo-ExtraBold.ttf"),
                    AssetDatabase.LoadAssetAtPath<Font>("Assets/TitleScreen/Fonts/NotoSansKR.ttf"), () => { }, (_, done) => done?.Invoke());
                desk.OpenCounter();

                void Save(string name)
                {
                    Canvas.ForceUpdateCanvases();
                    bool found = false;
                    foreach (var picture in desk.GetComponentsInChildren<RawImage>())
                        found |= picture.texture == texture;
                    if (!found) throw new InvalidOperationException("The visible game UI did not use the new fried rice texture.");
                    camera.Render();
                    RenderTexture.active = target;
                    var image = new Texture2D(1280, 720, TextureFormat.RGB24, false);
                    image.ReadPixels(new Rect(0, 0, 1280, 720), 0, 0);
                    image.Apply();
                    File.WriteAllBytes(Output + "/" + name + ".png", image.EncodeToPNG());
                    Object.DestroyImmediate(image);
                    RenderTexture.active = previous;
                }
                Save("EggFriedRice_MenuList");
                // The runtime intentionally defers row destruction; clear them immediately in this editor preview.
                var rows = (RectTransform)typeof(BusinessDesk).GetField("prepRows", Private).GetValue(desk);
                for (int i = rows.childCount - 1; i >= 0; i--) Object.DestroyImmediate(rows.GetChild(i).gameObject);
                int menu = Array.FindIndex(Business.Menus, m => m.Key == Business.FriedRiceKey);
                typeof(BusinessDesk).GetMethod("ShowPrepMenu", Private).Invoke(desk, new object[] { menu });
                Save("EggFriedRice_MenuDetail");
                File.WriteAllText(Output + "/verification.txt", "Actual BusinessDesk uGUI, isolated editor preview scene, 1280x720.\nResource: Business/Menus/EggFriedRice\nImported: 384x384, Point, no mipmaps, uncompressed.\nNew texture verified on visible RawImage in list and detail.\nPlayerPrefs restored; no scene or build settings saved.\n");
            }
            finally
            {
                foreach (var pair in prefs)
                    if (pair.Value.HasValue) PlayerPrefs.SetInt(pair.Key, pair.Value.Value);
                    else PlayerPrefs.DeleteKey(pair.Key);
                RenderTexture.active = previous;
                EditorSceneManager.ClosePreviewScene(scene);
                Object.DestroyImmediate(target);
            }
        }
    }
}
