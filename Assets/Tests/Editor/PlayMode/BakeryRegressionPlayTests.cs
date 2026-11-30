using System.Collections;
using System.Collections.Generic;
using System.Reflection;
using INART.SlothyBakery.Base;
using INART.SlothyBakery.Core;
using NUnit.Framework;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.TestTools;
using UnityEngine.UI;
using CanvasAnimatorNs = INART.SlothyBakery.CanvasAnimator;
using Object = UnityEngine.Object;

namespace Fatcat.Slothy.Bakery.Tests
{
    /// <summary>Owner reports of 2026-11-30 (device): MG2 showed empty plates after the first round, and "Back"
    /// from the final scene left an endless black screen. No lambdas: EnterPlayMode tests lose closures.</summary>
    public class BakeryRegressionPlayTests
    {
        private static readonly BindingFlags PrivateInst = BindingFlags.Instance | BindingFlags.NonPublic;

        [TearDown]
        public void TearDown()
        {
            if (Application.isPlaying) return;
            CanvasAnimatorNs.CanvasAnimator.SkipForTests = false;
            BakeryTestPrefsScope.RestoreProfile();
            EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);
        }

        [UnityTest, Timeout(120000)]
        public IEnumerator Minigame2_NextRoundComesInWithItsBread()
        {
            BakeryTestPrefsScope.BeginIsolatedProfile();
            EditorSceneManager.OpenScene("Assets/INART GAMES/Scenes/3. Minigame2.unity", OpenSceneMode.Single);
            yield return new EnterPlayMode();
            LogAssert.ignoreFailingMessages = true;
            CanvasAnimatorNs.CanvasAnimator.SkipForTests = true;
            float deadline = Time.realtimeSinceStartup + 20f;
            while (Time.realtimeSinceStartup < deadline && (GameStates.Instance == null || !GameStates.Instance.IsGamePlaying())) yield return null;

            var mg = Object.FindAnyObjectByType<Minigame2>();
            Assert.IsNotNull(mg);
            var rounds = (IList)typeof(Minigame2).GetField("rounds", PrivateInst).GetValue(mg);
            var button = (Button)typeof(Minigame2).GetField("button", PrivateInst).GetValue(mg);
            var indexField = typeof(Minigame2).GetField("index", PrivateInst);
            deadline = Time.realtimeSinceStartup + 10f;
            while (Time.realtimeSinceStartup < deadline && !button.interactable) yield return null;

            int correct = (int)rounds[0].GetType().GetField("correctAnswer").GetValue(rounds[0]);
            ValueManager._instance.SetValue(correct == 0 ? Sign.Less : correct == 1 ? Sign.Equals : Sign.Greater);
            mg.CheckValue();
            deadline = Time.realtimeSinceStartup + 20f;
            while (Time.realtimeSinceStartup < deadline && ((int)indexField.GetValue(mg) == 0 || !button.interactable)) yield return null;
            Assert.AreEqual(1, (int)indexField.GetValue(mg), "MG2 moved on to round 2");
            yield return new WaitForSecondsRealtime(0.5f);

            var control = rounds[1].GetType().GetField("_spriteControl").GetValue(rounds[1]);
            var renderers = (List<SpriteRenderer>)control.GetType().GetField("_spriteRenderers", PrivateInst).GetValue(control);
            Assert.Greater(renderers.Count, 0);
            foreach (var r in renderers)
                Assert.Greater(r.color.a, 0.1f, "round 2 bread is visible: " + r.name);

            yield return new ExitPlayMode();
            BakeryTestPrefsScope.RestoreProfile();
        }

        [UnityTest, Timeout(120000)]
        public IEnumerator FinalScene_Back_ReturnsToAVisibleTouchableMenu()
        {
            BakeryTestPrefsScope.BeginIsolatedProfile();
            EditorSceneManager.OpenScene("Assets/INART GAMES/Scenes/5. FinalCutscene.unity", OpenSceneMode.Single);
            yield return new EnterPlayMode();
            LogAssert.ignoreFailingMessages = true;
            CanvasAnimatorNs.CanvasAnimator.SkipForTests = true;

            var cutscene = Object.FindAnyObjectByType<FinalCutscene>();
            Assert.IsNotNull(cutscene);
            var back = (Button)typeof(FinalCutscene).GetField("backButton", PrivateInst).GetValue(cutscene);
            Assert.IsNotNull(back, "the final scene has a Back button");
            float deadline = Time.realtimeSinceStartup + 20f;
            while (Time.realtimeSinceStartup < deadline && !back.interactable) yield return null;
            Assert.IsTrue(back.interactable, "Back becomes available");

            back.onClick.Invoke();
            deadline = Time.realtimeSinceStartup + 20f;
            while (Time.realtimeSinceStartup < deadline && SceneManager.GetActiveScene().name != "1. Main Screen") yield return null;
            Assert.AreEqual("1. Main Screen", SceneManager.GetActiveScene().name, "Back goes to the main menu");
            yield return new WaitForSecondsRealtime(2f);

            var overlay = GameObject.Find("BakeryFadeOverlay");
            if (overlay != null)
            {
                var image = overlay.GetComponentInChildren<Image>(true);
                Assert.Less(image.color.a, 0.05f, "the fade is gone after returning to the menu");
                Assert.IsFalse(image.raycastTarget, "the fade no longer blocks touches");
            }
            yield return new ExitPlayMode();
            BakeryTestPrefsScope.RestoreProfile();
        }
    }
}
