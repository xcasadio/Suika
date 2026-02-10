using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

/// <summary>
/// Transition de scene avec fondu noir. Se cree automatiquement, persiste entre les scenes.
/// </summary>
public class SceneTransition : MonoBehaviour
{
    public static SceneTransition Instance { get; private set; }

    private CanvasGroup _overlay;
    private float _fadeDuration = 0.3f;
    private bool _isTransitioning = false;

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.BeforeSceneLoad)]
    private static void CreateInstance()
    {
        if (Instance != null) return;
        var go = new GameObject("SceneTransition");
        go.AddComponent<SceneTransition>();
    }

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }
        Instance = this;
        DontDestroyOnLoad(gameObject);
        CreateOverlay();
    }

    private void CreateOverlay()
    {
        var canvasObj = new GameObject("TransitionCanvas");
        canvasObj.transform.SetParent(transform);

        var canvas = canvasObj.AddComponent<Canvas>();
        canvas.renderMode = RenderMode.ScreenSpaceOverlay;
        canvas.sortingOrder = 9999;

        canvasObj.AddComponent<GraphicRaycaster>();

        _overlay = canvasObj.AddComponent<CanvasGroup>();
        _overlay.alpha = 0f;
        _overlay.blocksRaycasts = false;

        var imageObj = new GameObject("BlackOverlay");
        imageObj.transform.SetParent(canvasObj.transform, false);

        var image = imageObj.AddComponent<Image>();
        image.color = Color.black;

        var rect = imageObj.GetComponent<RectTransform>();
        rect.anchorMin = Vector2.zero;
        rect.anchorMax = Vector2.one;
        rect.offsetMin = Vector2.zero;
        rect.offsetMax = Vector2.zero;
    }

    /// <summary>
    /// Charge une scene avec un fondu noir
    /// </summary>
    public void LoadScene(string sceneName)
    {
        if (_isTransitioning) return;
        StartCoroutine(TransitionCoroutine(sceneName));
    }

    /// <summary>
    /// Charge une scene apres un delai, avec fondu noir
    /// </summary>
    public void LoadSceneDelayed(string sceneName, float delay)
    {
        if (_isTransitioning) return;
        StartCoroutine(DelayedTransitionCoroutine(sceneName, delay));
    }

    private IEnumerator DelayedTransitionCoroutine(string sceneName, float delay)
    {
        yield return new WaitForSecondsRealtime(delay);
        yield return TransitionCoroutine(sceneName);
    }

    private IEnumerator TransitionCoroutine(string sceneName)
    {
        _isTransitioning = true;
        _overlay.blocksRaycasts = true;

        // Fade to black
        yield return FadeOverlay(0f, 1f, _fadeDuration);

        // Load scene
        SceneManager.LoadScene(sceneName);
        yield return null;

        // Fade from black
        yield return FadeOverlay(1f, 0f, _fadeDuration);

        _overlay.blocksRaycasts = false;
        _isTransitioning = false;
    }

    private IEnumerator FadeOverlay(float from, float to, float duration)
    {
        float elapsed = 0f;
        while (elapsed < duration)
        {
            elapsed += Time.unscaledDeltaTime;
            _overlay.alpha = Mathf.Lerp(from, to, Mathf.Clamp01(elapsed / duration));
            yield return null;
        }
        _overlay.alpha = to;
    }
}
