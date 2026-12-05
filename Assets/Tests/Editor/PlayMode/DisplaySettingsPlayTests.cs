using System;
using System.Collections;
using System.IO;
using FatCat.Mobile;
using FatCat.SettingsUI;
using NUnit.Framework;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.TestTools;
using Object = UnityEngine.Object;

namespace Fatcat.Slothy.Bakery.Tests
{
    /// <summary>Owner 2026-12-05: Settings has a Display section (quality everywhere, resolution on phones and
    /// tablets, window mode on desktop). In the Editor every row shows; choices are saved through FatcatDisplay.
    /// With FATCAT_CAPTURE_DIR it saves the section at 16:9 and 20:9. No lambdas (EnterPlayMode).</summary>
    public class DisplaySettingsPlayTests
    {
        static IEnumerator Seconds(float s) { float u = Time.realtimeSinceStartup + s; while (Time.realtimeSinceStartup < u) yield return null; }

        static Transform FindDeep(Transform root, string name)
        {
            foreach (var t in root.GetComponentsInChildren<Transform>(true)) if (t.name == name) return t;
            return null;
        }

        [UnityTest]
        public IEnumerator SettingsShowDisplayRowsAndSaveTheChoice()
        {
            EditorSceneManager.OpenScene("Assets/INART GAMES/Scenes/1. Main Screen.unity");
            yield return new EnterPlayMode();
            LogAssert.ignoreFailingMessages = true;
            yield return Seconds(1.5f);

            var view = Object.FindAnyObjectByType<SettingsScreenView>(FindObjectsInactive.Include);
            Assert.IsNotNull(view, "the start screen has the settings view");
            view.Open();
            yield return Seconds(0.6f);

            foreach (var id in new[] { FatcatDisplay.Quality, FatcatDisplay.Resolution, FatcatDisplay.Mode })
            {
                var row = FindDeep(view.transform, "Choice_" + id);
                Assert.IsNotNull(row, "settings has the " + id + " row");
                Assert.IsTrue(row.gameObject.activeInHierarchy, id + " row shows in the Editor");
            }

            string saved = FatcatDisplay.Get(FatcatDisplay.Quality);
            view.Backend.SetChoice(FatcatDisplay.Quality, FatcatDisplay.Battery);
            Assert.AreEqual(FatcatDisplay.Battery, view.Backend.GetChoice(FatcatDisplay.Quality));
            view.Refresh();
            var scroll = view.GetComponentInChildren<UnityEngine.UI.ScrollRect>(true);
            if (scroll != null) scroll.verticalNormalizedPosition = 0f;
            yield return null;
            Capture("bakery_settings_display");
            view.Backend.SetChoice(FatcatDisplay.Quality, saved);

            yield return new ExitPlayMode();
        }

        static void Capture(string baseName)
        {
            string dir = Environment.GetEnvironmentVariable("FATCAT_CAPTURE_DIR");
            if (string.IsNullOrEmpty(dir)) return;
            Directory.CreateDirectory(dir);
            var cam = Camera.main;
            if (cam == null) return;
            var canvases = Object.FindObjectsByType<Canvas>(FindObjectsSortMode.None);
            var modes = new RenderMode[canvases.Length];
            var cams = new Camera[canvases.Length];
            for (int i = 0; i < canvases.Length; i++)
            {
                modes[i] = canvases[i].renderMode; cams[i] = canvases[i].worldCamera;
                if (canvases[i].isRootCanvas && canvases[i].renderMode == RenderMode.ScreenSpaceOverlay)
                {
                    canvases[i].renderMode = RenderMode.ScreenSpaceCamera; canvases[i].worldCamera = cam;
                    canvases[i].planeDistance = 1f + (100 - Mathf.Min(canvases[i].sortingOrder, 99)) * 0.01f;
                }
            }
            int[,] sizes = { { 1280, 720 }, { 2000, 924 } };
            string[] tags = { "16x9", "20x9" };
            for (int k = 0; k < 2; k++)
            {
                var rt = new RenderTexture(sizes[k, 0], sizes[k, 1], 24);
                cam.targetTexture = rt;
                foreach (var scaler in Object.FindObjectsByType<UnityEngine.UI.CanvasScaler>(FindObjectsSortMode.None)) { scaler.enabled = false; scaler.enabled = true; }
                Canvas.ForceUpdateCanvases();
                cam.Render();
                RenderTexture.active = rt;
                var tex = new Texture2D(sizes[k, 0], sizes[k, 1], TextureFormat.RGB24, false);
                tex.ReadPixels(new Rect(0, 0, sizes[k, 0], sizes[k, 1]), 0, 0); tex.Apply();
                RenderTexture.active = null; cam.targetTexture = null;
                Object.DestroyImmediate(rt);
                File.WriteAllBytes(Path.Combine(dir, baseName + "_" + tags[k] + ".png"), tex.EncodeToPNG());
                Object.DestroyImmediate(tex);
            }
            for (int i = 0; i < canvases.Length; i++) if (canvases[i] != null) { canvases[i].renderMode = modes[i]; canvases[i].worldCamera = cams[i]; }
        }
    }
}
