using System;
using System.Collections;
using System.Collections.Generic;
using System.IO;
using System.Reflection;
using Fatcat.Slothy.Bakery.Modes;
using Fatcat.Slothy.Bakery.Shell;
using INART.SlothyBakery.Base;
using INART.SlothyBakery.Core;
using NUnit.Framework;
using TMPro;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.TestTools;
using UnityEngine.UI;
using CanvasAnimatorNs = INART.SlothyBakery.CanvasAnimator;
using Object = UnityEngine.Object;

namespace Fatcat.Slothy.Bakery.Tests
{
    /// <summary>
    /// Store listing captures (2026-11-29): the real game rendered at the exact store sizes (Play phone 1920x1080,
    /// Play tablet 2560x1600, iPhone 6.9" 2868x1320, iPad 13" 2752x2064), with the same right-answer steps the
    /// minigame tests verify. Ignored unless FATCAT_STORE_CAPTURE_DIR is set; FATCAT_CAPTURE_LOCALE = es | en.
    /// Sample name "Valentina" (never real data).
    /// </summary>
    public class BakeryStoreCaptureTests
    {
        private const string MainScreenPath = "Assets/INART GAMES/Scenes/1. Main Screen.unity";
        private const string MidStory = "{\"unlockedState\":1,\"completions\":1,\"lastPlayedUtc\":\"2026-11-24T00:00:00Z\",\"currentRoundIndex\":2,\"currentSceneName\":\"3. Minigame2\"}";
        private static readonly BindingFlags PrivateInst = BindingFlags.Instance | BindingFlags.NonPublic;
        // Mac App Store takes 16:10 (2880x1800); itch.io / the web page take 16:9 (owner 2026-12-05: macOS + WebGL).
        private static readonly (int w, int h, string tag)[] AllStoreSizes =
        {
            (1920, 1080, "play-phone"), (2560, 1600, "play-tablet"), (2868, 1320, "iphone-6.9"), (2752, 2064, "ipad-13"),
            (2880, 1800, "mac-16x10"), (1920, 1080, "web-16x9"),
        };

        /// <summary>FATCAT_STORE_SIZES = comma-separated tags (e.g. "mac-16x10,web-16x9"); empty = the mobile set.</summary>
        private static (int w, int h, string tag)[] StoreSizes
        {
            get
            {
                string only = Environment.GetEnvironmentVariable("FATCAT_STORE_SIZES");
                var wanted = string.IsNullOrEmpty(only)
                    ? new[] { "play-phone", "play-tablet", "iphone-6.9", "ipad-13" }
                    : only.Split(',');
                var list = new List<(int w, int h, string tag)>();
                foreach (var s in AllStoreSizes)
                    if (Array.IndexOf(wanted, s.tag) >= 0) list.Add(s);
                return list.ToArray();
            }
        }

        [TearDown]
        public void TearDown()
        {
            if (Application.isPlaying) return;
            CanvasAnimatorNs.CanvasAnimator.SkipForTests = false;
            BakeryTestPrefsScope.RestoreProfile();
            EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);
        }

        private static IEnumerator WaitUntilPlaying(float timeout = 25f)
        {
            float deadline = Time.realtimeSinceStartup + timeout;
            while (Time.realtimeSinceStartup < deadline && (GameStates.Instance == null || !GameStates.Instance.IsGamePlaying()))
                yield return null;
        }

        private static IEnumerator Load(string scene)
        {
            var op = SceneManager.LoadSceneAsync(scene, LoadSceneMode.Single);
            while (op != null && !op.isDone) yield return null;
        }

        [UnityTest, Timeout(900000)]
        public IEnumerator StoreCapture_ShellAndMinigames()
        {
            if (string.IsNullOrEmpty(Environment.GetEnvironmentVariable("FATCAT_STORE_CAPTURE_DIR"))) Assert.Ignore("FATCAT_STORE_CAPTURE_DIR not set");
            string locale = (Environment.GetEnvironmentVariable("FATCAT_CAPTURE_LOCALE") ?? "es").ToLowerInvariant();

            BakeryTestPrefsScope.BeginIsolatedProfile();
            PlayerPrefs.SetString("slothys_bakery_progress", MidStory);
            PlayerPrefs.SetInt(BakeryLanguageGate.ChosenKey, 1);
            PlayerPrefs.SetString("selected-locale", locale);
            PlayerPrefs.SetString("slothys_bakery_player_name", "Valentina");
            PlayerPrefs.Save();

            EditorSceneManager.OpenScene(MainScreenPath, OpenSceneMode.Single);
            yield return new EnterPlayMode();
            LogAssert.ignoreFailingMessages = true;
            yield return new WaitForSecondsRealtime(2.5f);
            string dir = Environment.GetEnvironmentVariable("FATCAT_STORE_CAPTURE_DIR");
            string tag = (Environment.GetEnvironmentVariable("FATCAT_CAPTURE_LOCALE") ?? "es").ToLowerInvariant();

            // Desktop/web listings show what a Mac or web player sees (owner 2026-12-05: no Google Play games there).
            string sizesForStore = Environment.GetEnvironmentVariable("FATCAT_STORE_SIZES") ?? "";
            if (sizesForStore.Contains("mac-") || sizesForStore.Contains("web-"))
            {
                FatCat.CrossPromo.CrossPromo.Override = FatCat.CrossPromo.StorePlatform.Mac;
                foreach (var shelf in Object.FindObjectsByType<Fatcat.Slothy.Bakery.Shell.BakeryFriendsShelf>(FindObjectsInactive.Exclude, FindObjectsSortMode.None))
                { shelf.gameObject.SetActive(false); shelf.gameObject.SetActive(true); }
                yield return new WaitForSecondsRealtime(1.2f);
            }
            Capture(dir, $"{tag}_home");
            var modes = Object.FindAnyObjectByType<BakeryModesView>(FindObjectsInactive.Include);
            Assert.IsNotNull(modes);
            modes.OpenModes();
            yield return new WaitForSecondsRealtime(0.8f);
            Capture(dir, $"{tag}_modes");
            modes.CloseModes();
            yield return new WaitForSecondsRealtime(0.4f);
            modes.OpenAchievements();
            yield return new WaitForSecondsRealtime(0.8f);
            Capture(dir, $"{tag}_achievements");
            modes.CloseAchievements();
            yield return new WaitForSecondsRealtime(0.4f);

            // A player who finished the story sees the diploma; record that, as the final scene does.
            BakeryStats.AtLeast("story.finished", 1);
            modes.RefreshStatuses();
            modes.OpenProgress();
            yield return new WaitForSecondsRealtime(0.8f);
            Capture(dir, $"{tag}_progress");
            modes.CloseProgress();
            yield return new WaitForSecondsRealtime(0.4f);
            BakeryDiploma.Open();
            yield return new WaitForSecondsRealtime(1.8f);
            Capture(dir, $"{tag}_diploma");
            BakeryDiploma.Close();
            yield return new WaitForSecondsRealtime(0.4f);

            // MG1 — compare two fractions step by step (common denominator, then the sign).
            // The intro is skipped as in the minigame tests (its dialogue box is not localized in 1.0.20; see report).
            CanvasAnimatorNs.CanvasAnimator.SkipForTests = true;
            yield return Load("2. Minigame1");
            yield return WaitUntilPlaying();
            yield return Mg1(dir, tag);

            // MG2 — compare fractions of bread on two plates by choosing the sign.
            yield return Load("3. Minigame2");
            yield return WaitUntilPlaying();
            yield return Mg2(dir, tag);

            // MG3 — write an equivalent fraction with the on-screen keypad.
            yield return Load("4. Minigame3");
            yield return WaitUntilPlaying();
            yield return Mg3(dir, tag);

            // The final scene renders empty off screen (as in Pizza); it is left out of the store set.

            FatCat.CrossPromo.CrossPromo.Override = null;
            yield return new ExitPlayMode();
            BakeryTestPrefsScope.RestoreProfile();
        }

        private static IEnumerator Mg1(string dir, string tag)
        {
            yield return new WaitForSecondsRealtime(0.4f);
            var mg = Object.FindAnyObjectByType<Minigame1_B>();
            if (mg == null) yield break;
            var logic = (Minigame1_Logic)typeof(Minigame1_B).GetField("_logic", PrivateInst).GetValue(mg);
            var rounds = (IList)typeof(Minigame1_B).GetField("compareFractions", PrivateInst).GetValue(mg);
            // Wait for the round to be set up (InitializeDenominator), then for the plates to settle.
            var fractionField = typeof(Minigame1_Logic).GetField("fraction", PrivateInst | BindingFlags.Public);
            float roundDeadline = Time.realtimeSinceStartup + 25f;
            while (Time.realtimeSinceStartup < roundDeadline && (fractionField == null || fractionField.GetValue(logic) == null))
                yield return null;
            Assert.IsNotNull(fractionField?.GetValue(logic), "MG1 round was not initialised.");
            yield return new WaitForSecondsRealtime(2.5f); // plates on the table
            Capture(dir, $"{tag}_mg1_compare");
            int d1 = (int)typeof(Minigame1_Logic).GetField("denominator1", PrivateInst).GetValue(logic);
            int d2 = (int)typeof(Minigame1_Logic).GetField("denominator2", PrivateInst).GetValue(logic);
            var expectedSign = (int)(Sign)rounds[0].GetType().GetField("_value").GetValue(rounds[0]);
            if (d1 == d2)
            {
                logic.CheckDenominators();
            }
            else
            {
                logic.TurnOn_IfDenominatorsEquals_InputFieldMenu();
                var input = (TMP_InputField)typeof(Minigame1_Logic).GetField("inputField", PrivateInst).GetValue(logic);
                int mult = 1;
                while ((d1 * mult) % d2 != 0 && mult <= 20) mult++;
                yield return new WaitForSecondsRealtime(0.8f);
                input.text = $"{mult}/{mult}";
                yield return new WaitForSecondsRealtime(0.3f);
                Capture(dir, $"{tag}_mg1_multiply");
                input.text = $"{mult}/{mult}"; // the game takes the multiplier as n/n
                logic.CheckInputValue();
            }
            yield return new WaitForSecondsRealtime(1.2f);
            Capture(dir, $"{tag}_mg1_sign");
            logic.CheckSignInput(expectedSign);
            yield return new WaitForSecondsRealtime(0.9f);
            Capture(dir, $"{tag}_mg1_right");
        }

        private static IEnumerator Mg2(string dir, string tag)
        {
            var mg = Object.FindAnyObjectByType<Minigame2>();
            if (mg == null) yield break;
            var rounds = (IList)typeof(Minigame2).GetField("rounds", PrivateInst).GetValue(mg);
            var button = (Button)typeof(Minigame2).GetField("button", PrivateInst).GetValue(mg);
            float deadline = Time.realtimeSinceStartup + 12f;
            while (Time.realtimeSinceStartup < deadline && !button.interactable) yield return null;
            yield return new WaitForSecondsRealtime(0.8f);
            Capture(dir, $"{tag}_mg2_round");
            int correct = (int)rounds[0].GetType().GetField("correctAnswer").GetValue(rounds[0]);
            Sign sign = correct == 0 ? Sign.Less : correct == 1 ? Sign.Equals : Sign.Greater;
            // Drop the right sign on the tray through the game's own drop routine (as a finger drag ends).
            var mask = SignManager.Instance.collisionLayer;
            Collider2D tray = null;
            foreach (var c in Object.FindObjectsByType<Collider2D>(FindObjectsSortMode.None))
                if (((1 << c.gameObject.layer) & mask.value) != 0 && c.GetComponent<SignSelectable>() == null) { tray = c; break; }
            SignSelectable chosen = null;
            foreach (var selectable in Object.FindObjectsByType<SignSelectable>(FindObjectsSortMode.None))
                if (selectable.Sign == sign) { chosen = selectable; break; }
            if (tray != null && chosen != null)
            {
                var routine = (IEnumerator)typeof(SignSelectable).GetMethod("Checking", PrivateInst).Invoke(chosen, new object[] { tray.bounds.center });
                chosen.StartCoroutine(routine);
                yield return new WaitForSecondsRealtime(1.2f);
                Capture(dir, $"{tag}_mg2_placed");
            }
            ValueManager._instance.SetValue(sign);
            mg.CheckValue();
            yield return new WaitForSecondsRealtime(0.9f);
            Capture(dir, $"{tag}_mg2_right");
        }

        private static IEnumerator Mg3(string dir, string tag)
        {
            var mg = Object.FindAnyObjectByType<Minigame3_B>();
            if (mg == null) yield break;
            var input = (TMP_InputField)typeof(Minigame3_B).GetField("inputField", PrivateInst).GetValue(mg);
            float deadline = Time.realtimeSinceStartup + 12f;
            while (Time.realtimeSinceStartup < deadline && !input.interactable) yield return null;
            yield return new WaitForSecondsRealtime(0.8f);
            Capture(dir, $"{tag}_mg3_round");
            input.text = "2/4"; // round 0 asks for a fraction equal to 1/2; 2/4 is accepted as equivalent
            yield return new WaitForSecondsRealtime(0.3f);
            Capture(dir, $"{tag}_mg3_typed");
            mg.Option();
            yield return new WaitForSecondsRealtime(0.9f);
            Capture(dir, $"{tag}_mg3_right");
        }

        private static void Capture(string dir, string baseName)
        {
            if (string.IsNullOrEmpty(dir)) return;
            Directory.CreateDirectory(dir);
            var cam = Camera.main;
            if (cam == null) return;
            var canvases = Object.FindObjectsByType<Canvas>(FindObjectsInactive.Include, FindObjectsSortMode.None);
            var prev = new List<(Canvas c, RenderMode m, Camera cam, float plane, int layer, int order)>();
            int topLayer = 0, topOrder = 100;
            foreach (var c in canvases)
                if (c.renderMode != RenderMode.ScreenSpaceOverlay && c.sortingOrder >= topOrder) { topOrder = c.sortingOrder; topLayer = c.sortingLayerID; }
            foreach (var c in canvases)
            {
                prev.Add((c, c.renderMode, c.worldCamera, c.planeDistance, c.sortingLayerID, c.sortingOrder));
                if (c.isRootCanvas && c.renderMode == RenderMode.ScreenSpaceOverlay)
                {
                    int order = c.sortingOrder;
                    c.renderMode = RenderMode.ScreenSpaceCamera;
                    c.worldCamera = cam;
                    c.planeDistance = 1f;
                    c.sortingLayerID = topLayer;
                    c.sortingOrder = topOrder + 100 + order;
                }
            }
            try
            {
                foreach (var (w, h, sizeTag) in StoreSizes)
                {
                    var rt = new RenderTexture(w, h, 24);
                    cam.targetTexture = rt;
                    foreach (var scaler in Object.FindObjectsByType<CanvasScaler>(FindObjectsSortMode.None)) { scaler.enabled = false; scaler.enabled = true; }
                    for (int pass = 0; pass < 3; pass++)
                    {
                        Canvas.ForceUpdateCanvases();
                        foreach (var rect in Object.FindObjectsByType<RectTransform>(FindObjectsSortMode.None))
                            LayoutRebuilder.ForceRebuildLayoutImmediate(rect);
                    }
                    cam.Render();
                    RenderTexture.active = rt;
                    var tex = new Texture2D(w, h, TextureFormat.RGB24, false);
                    tex.ReadPixels(new Rect(0, 0, w, h), 0, 0);
                    tex.Apply();
                    RenderTexture.active = null;
                    cam.targetTexture = null;
                    Object.DestroyImmediate(rt);
                    File.WriteAllBytes(Path.Combine(dir, $"{baseName}_{sizeTag}.png"), tex.EncodeToPNG());
                    Object.DestroyImmediate(tex);
                }
            }
            finally
            {
                foreach (var (c, m, oldCam, plane, layer, order) in prev)
                {
                    if (c == null) continue;
                    c.renderMode = m; c.worldCamera = oldCam; c.planeDistance = plane; c.sortingLayerID = layer; c.sortingOrder = order;
                }
                foreach (var scaler in Object.FindObjectsByType<CanvasScaler>(FindObjectsSortMode.None)) { scaler.enabled = false; scaler.enabled = true; }
            }
        }
    }
}
