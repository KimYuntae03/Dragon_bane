using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;

public class SceneFadeTransition : MonoBehaviour
{
    private const float FadeDuration = 0.35f;

    private static SceneFadeTransition instance;

    private CanvasGroup fadeGroup;
    private bool isTransitioning;

    public static bool IsTransitioning => instance != null && instance.isTransitioning;

    public static void LoadScene(string sceneName)
    {
        if (IsTransitioning)
            return;

        if (!Application.CanStreamedLevelBeLoaded(sceneName))
        {
            Debug.LogError($"SceneFadeTransition: '{sceneName}' is not in the build scenes.");
            return;
        }

        if (instance == null)
            CreateInstance();

        instance.StartCoroutine(instance.FadeAndLoad(sceneName));
    }

    private static void CreateInstance()
    {
        GameObject transitionObject = new GameObject("SceneFadeTransition");
        instance = transitionObject.AddComponent<SceneFadeTransition>();
        DontDestroyOnLoad(transitionObject);
    }

    private void Awake()
    {
        if (instance != null && instance != this)
        {
            Destroy(gameObject);
            return;
        }

        instance = this;

        GameObject canvasObject = new GameObject("FadeCanvas", typeof(RectTransform));
        canvasObject.transform.SetParent(transform, false);

        Canvas canvas = canvasObject.AddComponent<Canvas>();
        canvas.renderMode = RenderMode.ScreenSpaceOverlay;
        canvas.sortingOrder = short.MaxValue;
        canvasObject.AddComponent<UnityEngine.UI.GraphicRaycaster>();

        GameObject imageObject = new GameObject("BlackFade", typeof(RectTransform));
        imageObject.transform.SetParent(canvasObject.transform, false);

        RectTransform imageRect = imageObject.GetComponent<RectTransform>();
        imageRect.anchorMin = Vector2.zero;
        imageRect.anchorMax = Vector2.one;
        imageRect.offsetMin = Vector2.zero;
        imageRect.offsetMax = Vector2.zero;

        UnityEngine.UI.Image image = imageObject.AddComponent<UnityEngine.UI.Image>();
        image.color = Color.black;
        image.raycastTarget = true;

        fadeGroup = canvasObject.AddComponent<CanvasGroup>();
        fadeGroup.alpha = 0f;
        fadeGroup.blocksRaycasts = false;
        fadeGroup.interactable = false;
    }

    private IEnumerator FadeAndLoad(string sceneName)
    {
        isTransitioning = true;
        fadeGroup.blocksRaycasts = true;

        yield return Fade(0f, 1f);

        // Draw the fully black frame before Unity begins loading the next scene.
        yield return null;

        AsyncOperation loadOperation = SceneManager.LoadSceneAsync(sceneName);
        yield return loadOperation;

        // Let the new scene initialize behind the fade before revealing it.
        yield return null;
        yield return Fade(1f, 0f);

        fadeGroup.blocksRaycasts = false;
        isTransitioning = false;
    }

    private IEnumerator Fade(float from, float to)
    {
        float elapsed = 0f;
        fadeGroup.alpha = from;

        while (elapsed < FadeDuration)
        {
            elapsed += Time.unscaledDeltaTime;
            float progress = Mathf.Clamp01(elapsed / FadeDuration);
            fadeGroup.alpha = Mathf.Lerp(from, to, Mathf.SmoothStep(0f, 1f, progress));
            yield return null;
        }

        fadeGroup.alpha = to;
    }
}
