using TMPro;
using UnityEngine;
using UnityEngine.Localization;
using UnityEngine.Localization.Settings;
using UnityEngine.UI;

namespace Fatcat.Slothy.Bakery.Shell
{
    public sealed class BakeryMacQuitButton : MonoBehaviour
    {
        // Owner 2026-12-05: the quit button exists on desktop (macOS, Windows, Linux) and Android, never on WebGL
        // (a browser tab cannot quit) nor iOS (Apple's guidelines say an app must not close itself; it would read
        // as a crash in review). The class keeps its old name so the generated prefab reference stays valid.
        private void Awake()
        {
#if (UNITY_STANDALONE || UNITY_ANDROID) && !UNITY_EDITOR
            GetComponent<Button>().onClick.AddListener(() => Application.Quit());
#else
            gameObject.SetActive(false);
#endif
        }

#if UNITY_ANDROID && !UNITY_EDITOR
        // The games draw under the camera cutout (androidRenderOutsideSafeArea): keep the top-left button clear of it.
        private void Start()
        {
            var rt = (RectTransform)transform;
            var canvas = GetComponentInParent<Canvas>();
            float scale = canvas != null && canvas.rootCanvas.scaleFactor > 0f ? canvas.rootCanvas.scaleFactor : 1f;
            Rect safe = Screen.safeArea;
            rt.anchoredPosition += new Vector2(safe.xMin / scale, -(Screen.height - safe.yMax) / scale);
        }
#endif

        private void OnEnable()
        {
            LocalizationSettings.SelectedLocaleChanged += UpdateLabel;
            UpdateLabel(LocalizationSettings.SelectedLocale);
        }
        private void OnDisable() => LocalizationSettings.SelectedLocaleChanged -= UpdateLabel;
        private void UpdateLabel(Locale locale)
        {
            var label = GetComponentInChildren<TextMeshProUGUI>();
            if (label == null) return;
            var code = locale != null ? locale.Identifier.Code.ToLowerInvariant() : "en";
            if (code.StartsWith("es")) label.text = "Salir del juego";
            else if (code.StartsWith("fr")) label.text = "Quitter le jeu";
            else if (code.StartsWith("it")) label.text = "Esci dal gioco";
            else if (code.StartsWith("de")) label.text = "Spiel beenden";
            else if (code.StartsWith("pt")) label.text = "Sair do jogo";
            else label.text = "Quit game";
        }
    }
}
