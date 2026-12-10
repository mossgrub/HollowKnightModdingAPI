using GlobalEnums;
using UnityEngine;

#pragma warning disable 1591

namespace Modding
{
    public class ModVersionDraw : MonoBehaviour
    {
        [SerializeField] private Color textColor = Color.white;
        [SerializeField] private int fontSize = 30;

        private static GUIStyle style = new GUIStyle(GUIStyle.none);
        private Coroutine fadeCoroutine;
        private Font customFont;

        private bool isVisible = true;
        private float currentAlpha = 1f;

        private const float refWidth = 1920f;
        private const float refHeight = 1080f;

        public string drawString;

        public static bool IsShowing { get; private set; }

        private void Start()
        {
            style.normal.textColor = textColor;
            style.alignment = TextAnchor.UpperLeft;
            style.padding = new RectOffset(5, 5, 5, 5);
            style.fontSize = fontSize;

            GameSettings settings = GameSettings.Current;
            if (settings != null && settings.modListDisplay != 1)
            {
                isVisible = false;
                currentAlpha = 0f;
            }
        }

        private void OnDisable()
        {
            IsShowing = false;
        }

        private void Update()
        {
            IsShowing = UIManager.instance != null && currentAlpha > 0f && !string.IsNullOrEmpty(drawString) && (UIManager.instance.uiState == UIState.MAIN_MENU_HOME || UIManager.instance.uiState == UIState.PAUSED);
        }

        public void OnGUI()
        {
            if (!IsShowing)
            {
                return;
            }

            Matrix4x4 backupMatrix = GUI.matrix;

            float scaleX = Screen.width / refWidth;
            float scaleY = Screen.height / refHeight;
            float scale = Mathf.Min(scaleX, scaleY);
            GUI.matrix = Matrix4x4.TRS(Vector3.zero, Quaternion.identity, new Vector3(scale, scale, 1f));

            Color originalColor = style.normal.textColor;
            style.normal.textColor = new Color(originalColor.r, originalColor.g, originalColor.b, currentAlpha);

            float virtualWidth = Screen.width / scale;
            float virtualHeight = Screen.height / scale;
            float margin = 25f;

            GUI.Label(new Rect(margin, margin, virtualWidth - (margin * 2f), virtualHeight - (margin * 2f)), drawString, style);

            style.normal.textColor = originalColor;
            GUI.matrix = backupMatrix;
        }

        public void SetVisible(bool visible, float fadeDuration = 0.25f)
        {
            isVisible = visible;

            if (fadeCoroutine != null)
            {
                StopCoroutine(fadeCoroutine);
            }

            fadeCoroutine = StartCoroutine(FadeToTarget(fadeDuration));
        }

        private System.Collections.IEnumerator FadeToTarget(float duration)
        {
            float targetAlpha = isVisible ? 1f : 0f;
            float startAlpha = currentAlpha;
            float elapsed = 0f;

            if (duration <= 0f)
            {
                currentAlpha = targetAlpha;
                fadeCoroutine = null;
                yield break;
            }

            while (elapsed < duration)
            {
                elapsed += Time.unscaledDeltaTime;
                currentAlpha = Mathf.Lerp(startAlpha, targetAlpha, elapsed / duration);
                yield return null;
            }

            currentAlpha = targetAlpha;
            fadeCoroutine = null;
        }
    }
}
