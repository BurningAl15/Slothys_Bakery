using UnityEditor;
using UnityEditor.Localization;
using UnityEngine;

namespace FatCat.Slothy.Tools
{
    /// <summary>
    /// Marks every string table to preload (2026-12-05). WebGL has no synchronous Addressables loading, so text read
    /// with the synchronous Localization API (SelectedLocale, GetLocalizedString, GetTable) must already be loaded:
    /// with preloading, LocalizationSettings.InitializationOperation (and each locale change) completes only after the
    /// tables are in memory, and the splash waits for it. Idempotent.
    /// Batch: -executeMethod FatCat.Slothy.Tools.LocalizationPreloadSetup.RunCi
    /// </summary>
    public static class LocalizationPreloadSetup
    {
        [MenuItem("FatCat/Localization/Preload all string tables")]
        public static void Run()
        {
            int changed = 0, total = 0;
            foreach (var collection in LocalizationEditorSettings.GetStringTableCollections())
                foreach (var table in collection.StringTables)
                {
                    total++;
                    if (LocalizationEditorSettings.GetPreloadTableFlag(table)) continue;
                    LocalizationEditorSettings.SetPreloadTableFlag(table, true);
                    EditorUtility.SetDirty(table);
                    changed++;
                }
            AssetDatabase.SaveAssets();
            Debug.Log($"[LocalizationPreloadSetup] string tables set to preload: {changed} (of {total})");
        }

        public static void RunCi()
        {
            try { Run(); EditorApplication.Exit(0); }
            catch (System.Exception e) { Debug.LogException(e); EditorApplication.Exit(1); }
        }
    }
}
