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
    /// <summary>Owner 2026-12-05: Settings has a Display section for desktop players only (quality and window mode);
    /// phones, tablets and WebGL hide it. In the Editor it shows; choices are saved through FatcatDisplay.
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

            foreach (var id in new[] { FatcatDisplay.Quality, FatcatDisplay.Mode })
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


        // ---- Owner 2026-12-05 (Mac build review): each platform shows only its rows, and the Mac card is not cut.

        [TestCase(RuntimePlatform.OSXPlayer, false, true)]
        [TestCase(RuntimePlatform.WindowsPlayer, false, true)]
        [TestCase(RuntimePlatform.Android, true, true)]
        [TestCase(RuntimePlatform.IPhonePlayer, true, true)]
        [TestCase(RuntimePlatform.WebGLPlayer, false, false)]
        public void RowsFollowThePlatform(RuntimePlatform platform, bool phoneRows, bool share)
        {
            Assert.AreEqual(phoneRows, FatcatFeatures.Supports(FatcatFeatures.Vibration, platform), "vibration");
            Assert.AreEqual(phoneRows, FatcatFeatures.Supports(FatcatFeatures.Reminders, platform), "daily reminder");
            Assert.AreEqual(phoneRows, FatcatFeatures.Supports(FatcatFeatures.GameSection, platform), "game section");
            Assert.AreEqual(share, FatcatFeatures.Supports(FatcatFeatures.Share, platform), "share");
        }

        static void AssertPlatformRows(SettingsScreenView view, bool desktop)
        {
            var vib = FindDeep(view.transform, "Switch_vibration");
            var rem = FindDeep(view.transform, "Switch_reminders");
            Assert.IsNotNull(vib); Assert.IsNotNull(rem);
            Assert.AreEqual(!desktop, vib.gameObject.activeInHierarchy, "vibration row");
            Assert.AreEqual(!desktop, rem.gameObject.activeInHierarchy, "daily reminder row");
            var quality = FindDeep(view.transform, "Choice_" + FatcatDisplay.Quality);
            Assert.AreEqual(desktop, quality.gameObject.activeInHierarchy, "quality row");
            var caption = FindDeep(view.transform, "Caption_" + FatcatDisplay.Quality);
            Assert.IsNotNull(caption, "quality has its description line");
            Assert.AreEqual(desktop, caption.gameObject.activeInHierarchy, "quality description");
            if (desktop)
            {
                int shown = 0;
                foreach (Transform hint in caption) if (hint.gameObject.activeSelf) shown++;
                Assert.AreEqual(1, shown, "one quality description at a time");
                var mode = (RectTransform)FindDeep(view.transform, "Choice_" + FatcatDisplay.Mode);
                var panel = (RectTransform)typeof(SettingsScreenView).GetField("panel",
                    System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Instance).GetValue(view);
                var m = new Vector3[4]; var p = new Vector3[4];
                mode.GetWorldCorners(m); panel.GetWorldCorners(p);
                Assert.GreaterOrEqual(m[0].y, p[0].y, "the last Display row fits inside the card without scrolling");
            }
            Assert.IsNotNull(FindDeep(view.transform, "LinkCopiedToast"), "the Link copied notice exists");
        }

        [UnityTest]
        public IEnumerator SettingsOnMacHidePhoneRowsAndFit()
        {
            // Editor preview of the mac rows (FatcatFeatures.EditorPreviewKey).
            PlayerPrefs.SetString(FatcatFeatures.EditorPreviewKey, "mac");
            PlayerPrefs.Save();
            EditorSceneManager.OpenScene("Assets/INART GAMES/Scenes/1. Main Screen.unity");
            yield return new EnterPlayMode();
            LogAssert.ignoreFailingMessages = true;
            yield return Seconds(1.5f);
            var view = Object.FindAnyObjectByType<SettingsScreenView>(FindObjectsInactive.Include);
            view.Open();
            yield return Seconds(0.6f);
            Canvas.ForceUpdateCanvases();
            AssertPlatformRows(view, true);
            Capture("bakery_settings_mac");
            yield return new ExitPlayMode();
            PlayerPrefs.DeleteKey(FatcatFeatures.EditorPreviewKey);
        }

        [UnityTest]
        public IEnumerator SettingsOnPhoneHideDisplayRows()
        {
            // Editor preview of the android rows (FatcatFeatures.EditorPreviewKey).
            PlayerPrefs.SetString(FatcatFeatures.EditorPreviewKey, "android");
            PlayerPrefs.Save();
            EditorSceneManager.OpenScene("Assets/INART GAMES/Scenes/1. Main Screen.unity");
            yield return new EnterPlayMode();
            LogAssert.ignoreFailingMessages = true;
            yield return Seconds(1.5f);
            var view = Object.FindAnyObjectByType<SettingsScreenView>(FindObjectsInactive.Include);
            view.Open();
            yield return Seconds(0.6f);
            AssertPlatformRows(view, false);
            Capture("bakery_settings_phone");
            yield return new ExitPlayMode();
            PlayerPrefs.DeleteKey(FatcatFeatures.EditorPreviewKey);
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
