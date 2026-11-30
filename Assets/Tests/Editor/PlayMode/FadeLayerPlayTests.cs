using System.Collections;
using NUnit.Framework;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.TestTools;

namespace Fatcat.Slothy.Bakery.Tests
{
    /// <summary>Owner 2026-11-30: the fade must cover everything — the feedback peek (streak), the pause menu and
    /// its button. Overlay canvases always draw over camera-space ones, so the fade has to be an overlay canvas
    /// with a higher order than every other overlay except the scene curtain.</summary>
    public class FadeLayerPlayTests
    {
        [UnityTest, Timeout(120000)]
        public IEnumerator Fade_IsOverlayAbovePeekAndPause()
        {
            EditorSceneManager.OpenScene("Assets/INART GAMES/Scenes/2. Minigame1.unity", OpenSceneMode.Single);
            yield return new EnterPlayMode();
            LogAssert.ignoreFailingMessages = true;
            yield return new WaitForSecondsRealtime(4f);
            try { FatCat.Feedback.FeedbackStamp.Right("probe", Vector3.zero); } catch (System.Exception e) { Debug.Log("[FadeLayer] stamp: " + e.Message); }
            yield return new WaitForSecondsRealtime(0.5f);

            // No lambdas here: EnterPlayMode tests lose closures across the domain reload.
            var all = Object.FindObjectsByType<Canvas>(FindObjectsInactive.Include, FindObjectsSortMode.None);
            Canvas fade = null;
            var report = new System.Text.StringBuilder("[FadeLayer] ");
            foreach (var c in all)
            {
                if (c == null || !c.isRootCanvas) continue;
                report.Append(c.name).Append(':').Append(c.renderMode).Append(':').Append(c.sortingOrder).Append(" | ");
                if (c.name == "BakeryFadeOverlay") fade = c;
            }
            Debug.Log(report.ToString());
            Assert.IsTrue(fade != null, "fade canvas BakeryFadeOverlay exists in a minigame");
            Assert.AreEqual(RenderMode.ScreenSpaceOverlay, fade.renderMode, "the fade is an overlay canvas");
            foreach (var c in all)
            {
                if (c == null || !c.isRootCanvas || c == fade || c.renderMode != RenderMode.ScreenSpaceOverlay) continue;
                bool curtain = false;
                foreach (var m in c.GetComponentsInChildren<MonoBehaviour>(true))
                    if (m != null && m.GetType().Name == "ScreenTransition") curtain = true;
                if (curtain) continue;
                Assert.Greater(fade.sortingOrder, c.sortingOrder, "fade (" + fade.sortingOrder + ") above " + c.name + " (" + c.sortingOrder + ")");
            }
            yield return new ExitPlayMode();
        }
    }
}
