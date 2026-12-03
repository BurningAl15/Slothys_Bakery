using System.Linq;
using Fatcat.Slothy.Bakery.Shell;
using FatCat.Localization.UI;
using FatCat.SettingsUI;
using INART.SlothyBakery.Base;
using INART.SlothyBakery.SceneTransition;
using NUnit.Framework;
using TMPro;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.UI;

namespace Fatcat.Slothy.Bakery.Tests
{
    public class BakeryP0EditTests
    {
        [TearDown]
        public void TearDown()
        {
            EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);
        }

        [Test]
        public void Mg2_AuthoredSignsMatchExactCrossProducts()
        {
            EditorSceneManager.OpenScene("Assets/INART GAMES/Scenes/3. Minigame2.unity", OpenSceneMode.Single);
            var mg = Object.FindAnyObjectByType<Minigame2>(FindObjectsInactive.Include);
            Assert.IsNotNull(mg);
            var rounds = new SerializedObject(mg).FindProperty("rounds");
            string[] expectedLeft = { "1/5", "1/2", "1/3", "1/6", "2/4", "5/5" };
            string[] expectedRight = { "1/3", "1/4", "1/2", "1/3", "4/8", "3/3" };
            Assert.AreEqual(6, rounds.arraySize);
            for (int i = 0; i < rounds.arraySize; i++)
            {
                var round = rounds.GetArrayElementAtIndex(i);
                var left = round.FindPropertyRelative("fractionValue_Left").stringValue;
                var right = round.FindPropertyRelative("fractionValue_Right").stringValue;
                Assert.AreEqual(expectedLeft[i], left, $"left round {i}");
                Assert.AreEqual(expectedRight[i], right, $"right round {i}");
                var l = left.Split('/'); var r = right.Split('/');
                int comparison = (int.Parse(l[0]) * int.Parse(r[1])).CompareTo(int.Parse(r[0]) * int.Parse(l[1]));
                // ValueManager: Less=0, Equals=1, Greater=2. SignUtils.Sign is reversed:
                // Greater=0, Equals=1, Less=2; do not cast it to the authored value.
                int expected = comparison < 0 ? 0 : comparison == 0 ? 1 : 2;
                Assert.AreEqual(expected, round.FindPropertyRelative("correctAnswer").intValue, $"{left} vs {right}");
            }
        }

        // Accepted modes per authored target (0.5, 0.4, 0.75, 0.333333333333333), comma-separated:
        // E = equal (mode 0), G = greater (mode 1), L = less (mode 2). "X" = the parser rejects the input.
        [TestCase("", "X")]
        [TestCase("1/", "X")]
        [TestCase("1/0", "X")]
        [TestCase("0/1", "L,L,L,L")]
        [TestCase("0/5", "L,L,L,L")]
        [TestCase("1/1", "G,G,G,G")]
        [TestCase("2/1", "G,G,G,G")]
        [TestCase("1/2", "E,G,L,G")]
        [TestCase("2/4", "E,G,L,G")]
        // 33/99 = 1/3 is a little above the authored 0.333333333333333, so today it is both "equal" (1e-4 tolerance)
        // and "greater". No authored round asks "greater than 1/3", so players cannot hit this; recorded as is.
        [TestCase("33/99", "L,L,L,EG")]
        [TestCase("49/99", "L,G,L,G")]
        public void Mg3_CharacterizesParserAndActualComparison(string input, string accepted)
        {
            var type = typeof(Minigame3_B);
            var parser = type.GetMethod("TryParseFraction", System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Static,
                null, new[] { typeof(string), typeof(double).MakeByRefType() }, null);
            var compare = type.GetMethod("MatchesQuestion", System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Static);
            Assert.IsNotNull(parser); Assert.IsNotNull(compare);
            object[] args = { input, 0d };
            bool parsed = (bool)parser.Invoke(null, args);
            Assert.AreEqual(accepted != "X", parsed, input);
            if (!parsed) return;
            double[] targets = { 0.5d, 0.4d, 0.75d, 0.333333333333333d };
            string[] perTarget = accepted.Split(',');
            Assert.AreEqual(targets.Length, perTarget.Length);
            for (int t = 0; t < targets.Length; t++)
                for (int mode = 0; mode < 3; mode++)
                {
                    char code = mode == 0 ? 'E' : mode == 1 ? 'G' : 'L';
                    Assert.AreEqual(perTarget[t].IndexOf(code) >= 0,
                        (bool)compare.Invoke(null, new object[] { (double)args[1], mode, targets[t] }),
                        $"{input}, target {targets[t]}, mode {mode}");
                }
            // The raw comparison: 1/1 passes all four 'greater' cases and 0/1 all 'less' cases. Option no longer
            // reaches it with a 0 part: see Mg3_OnlyFractionsGreaterThanZeroCount.
        }

        // Owner 2026-12-02: only fractions greater than 0 count ("things that exist"), even when they would compare
        // right; those get their own message and are not recorded as mistakes.
        [TestCase("0/1", 2, 0.4d, Minigame3_B.AnswerCheck.NotPositive)]   // would be "less than 0.4"
        [TestCase("0/5", 2, 0.333333333333333d, Minigame3_B.AnswerCheck.NotPositive)]
        [TestCase("0/2", 0, 0.5d, Minigame3_B.AnswerCheck.NotPositive)]
        [TestCase("-1/2", 2, 0.4d, Minigame3_B.AnswerCheck.NotPositive)]
        [TestCase("1/-2", 2, 0.4d, Minigame3_B.AnswerCheck.NotPositive)]
        [TestCase("1/0", 0, 0.5d, Minigame3_B.AnswerCheck.Invalid)]
        [TestCase("", 0, 0.5d, Minigame3_B.AnswerCheck.Invalid)]
        [TestCase("1/3", 2, 0.4d, Minigame3_B.AnswerCheck.Right)]
        [TestCase("2/4", 0, 0.5d, Minigame3_B.AnswerCheck.Right)]
        [TestCase("1/1", 1, 0.75d, Minigame3_B.AnswerCheck.Right)]
        [TestCase("1/2", 2, 0.4d, Minigame3_B.AnswerCheck.Wrong)]
        public void Mg3_OnlyFractionsGreaterThanZeroCount(string input, int question, double target, Minigame3_B.AnswerCheck expected)
        {
            Assert.AreEqual(expected, Minigame3_B.Evaluate(input, question, target), $"{input} ({question}, {target})");
        }

        [Test]
        public void BuildSettings_ExcludesDevSceneAndOrdersReleaseFlow()
        {
            var devScene = EditorBuildSettings.scenes
                .FirstOrDefault(s => s.path.Contains("DEV_ModularMinigame"));
            Assert.IsNotNull(devScene, "DEV_ModularMinigame entry should remain disabled, not deleted unexpectedly.");
            Assert.IsFalse(devScene.enabled, "DEV_ModularMinigame must be disabled in EditorBuildSettings.");

            var enabledPaths = EditorBuildSettings.scenes
                .Where(s => s.enabled)
                .Select(s => s.path)
                .ToArray();

            CollectionAssert.AreEqual(
                new[]
                {
                    "Assets/FatCatStudio/Splash/FatCatSplash.unity",
                    "Assets/INART GAMES/Scenes/1. Main Screen.unity",
                    "Assets/INART GAMES/Scenes/2. Minigame1.unity",
                    "Assets/INART GAMES/Scenes/3. Minigame2.unity",
                    "Assets/INART GAMES/Scenes/4. Minigame3.unity",
                    "Assets/INART GAMES/Scenes/5. FinalCutscene.unity"
                },
                enabledPaths);
        }

        [Test]
        public void SceneRouting_ResolvesMenuContinueAndExitTargetsWithoutDev()
        {
            Assert.AreEqual(SceneUtils.FirstMinigameScene, UI_Transition_Button.ResolveSceneName("0"));
            Assert.AreEqual(SceneUtils.FirstMinigameScene, UI_Transition_Button.ResolveSceneName("1"));
            Assert.AreEqual(SceneUtils.SecondMinigameScene, UI_Transition_Button.ResolveSceneName("2"));
            Assert.AreEqual(SceneUtils.ThirdMinigameScene, UI_Transition_Button.ResolveSceneName("3"));
            Assert.AreEqual(SceneUtils.FinalScene, UI_Transition_Button.ResolveSceneName("4"));
            Assert.AreEqual(SceneUtils.FinalScene, UI_Transition_Button.ResolveSceneName("FinalCutscene"));
            Assert.AreEqual(SceneUtils.MainMenuScene, UI_Transition_Button.ResolveSceneName("StartScreen"));

            Assert.AreEqual(SceneUtils.FirstMinigameScene, SceneUtils.SceneForProgress(0));
            Assert.AreEqual(SceneUtils.SecondMinigameScene, SceneUtils.SceneForProgress(1));
            Assert.AreEqual(SceneUtils.ThirdMinigameScene, SceneUtils.SceneForProgress(2));
            Assert.AreEqual(SceneUtils.ThirdMinigameScene, SceneUtils.SceneForProgress(99));
        }

        [Test]
        public void MainScreen_HasShellPrefabControlsFontsAndSoundButtonWired()
        {
            var scene = EditorSceneManager.OpenScene("Assets/INART GAMES/Scenes/1. Main Screen.unity", OpenSceneMode.Single);
            var shellRoot = scene.GetRootGameObjects().FirstOrDefault(g =>
                g.name == "BakeryShell" || g.name == "BakeryShellCanvas"
                || g.GetComponentInChildren<SettingsScreenView>(true) != null);
            Assert.IsNotNull(shellRoot, "BakeryShell must be installed in 1. Main Screen.unity.");

            var settingsView = shellRoot.GetComponentInChildren<SettingsScreenView>(true);
            var backend = shellRoot.GetComponentInChildren<BakerySettingsBackend>(true);
            var picker = shellRoot.GetComponentInChildren<LocalePickerController>(true);
            var gate = shellRoot.GetComponent<BakeryLanguageGate>();
            var langLabel = shellRoot.GetComponentInChildren<BakeryLanguageLabel>(true);

            Assert.IsNotNull(settingsView);
            Assert.IsNotNull(backend);
            Assert.IsNotNull(picker);
            Assert.IsNotNull(gate);
            Assert.IsNotNull(langLabel);

            var soundBtn = scene.GetRootGameObjects()
                .SelectMany(g => g.GetComponentsInChildren<Button>(true))
                .FirstOrDefault(b => b.name == "SoundBtn");
            Assert.IsNotNull(soundBtn, "SoundBtn must exist in 1. Main Screen.unity.");
            Assert.GreaterOrEqual(soundBtn.onClick.GetPersistentEventCount(), 1);
            Assert.AreEqual(settingsView, soundBtn.onClick.GetPersistentTarget(0));
            Assert.AreEqual(nameof(SettingsScreenView.Open), soundBtn.onClick.GetPersistentMethodName(0));

            var vso = new SerializedObject(settingsView);
            Assert.AreEqual(2, vso.FindProperty("volumes").arraySize);
            Assert.AreEqual(2, vso.FindProperty("switches").arraySize);
            Assert.AreEqual(6, vso.FindProperty("shortcuts").arraySize);
            Assert.IsNotNull(vso.FindProperty("panel").objectReferenceValue);

            var pso = new SerializedObject(picker);
            Assert.AreEqual(6, pso.FindProperty("toggles").arraySize);
            Assert.AreEqual("ES", pso.FindProperty("languageKeys").GetArrayElementAtIndex(0).stringValue);
            Assert.AreEqual("EN", pso.FindProperty("languageKeys").GetArrayElementAtIndex(1).stringValue);

            foreach (var tmp in shellRoot.GetComponentsInChildren<TMP_Text>(true))
            {
                Assert.IsNotNull(tmp.font, $"TMP font missing on {tmp.name}");
                foreach (char ch in new[] { 'á', 'é', 'í', 'ó', 'ú', 'ñ', '¿', '×' })
                    Assert.IsTrue(tmp.font.HasCharacter(ch, true),
                        $"Shell font '{tmp.font.name}' on '{tmp.name}' is missing Spanish character '{ch}'.");
            }
        }
    }
}
