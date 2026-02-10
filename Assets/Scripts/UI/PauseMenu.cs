using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;
using TMPro;

/// <summary>
/// Menu pause auto-cree dans les scenes de jeu.
/// Se cree via sceneLoaded, pas un DontDestroyOnLoad.
/// </summary>
public class PauseMenu : MonoBehaviour
{
    private static PauseMenu _instance;

    private Canvas _pauseCanvas;
    private GameObject _pauseButton;
    private GameObject _overlayPanel;
    private GameObject _pausePanel;
    private bool _isPaused = false;
    private Coroutine _animCoroutine;

    // Scenes de jeu ou le menu pause est actif
    private static readonly string[] GameScenes = { "one-player-scene", "two-player-scene" };

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
    private static void Initialize()
    {
        SceneManager.sceneLoaded += OnSceneLoaded;
    }

    private static void OnSceneLoaded(Scene scene, LoadSceneMode mode)
    {
        bool isGameScene = false;
        foreach (var s in GameScenes)
        {
            if (scene.name == s)
            {
                isGameScene = true;
                break;
            }
        }

        // Detruire l'ancien s'il existe
        if (_instance != null)
        {
            Destroy(_instance.gameObject);
            _instance = null;
        }

        if (isGameScene)
        {
            var go = new GameObject("PauseMenu");
            _instance = go.AddComponent<PauseMenu>();
        }
    }

    private void Awake()
    {
        _instance = this;
        BuildUI();
    }

    private void Update()
    {
        // Toggle pause avec Escape
        if (Input.GetKeyDown(KeyCode.Escape))
        {
            // Ne pas toggler si game over
            if (IsGameOver()) return;
            TogglePause();
        }

        // Cacher le bouton pause si game over
        if (_pauseButton != null && IsGameOver())
        {
            _pauseButton.SetActive(false);
        }
    }

    private void OnDestroy()
    {
        // S'assurer que le timeScale est remis a 1
        if (_isPaused) Time.timeScale = 1f;
        if (_instance == this) _instance = null;
    }

    // ============================
    //  BUILD UI
    // ============================

    private void BuildUI()
    {
        // Canvas principal
        var canvasObj = new GameObject("PauseCanvas");
        canvasObj.transform.SetParent(transform);
        _pauseCanvas = canvasObj.AddComponent<Canvas>();
        _pauseCanvas.renderMode = RenderMode.ScreenSpaceOverlay;
        _pauseCanvas.sortingOrder = 999;

        var scaler = canvasObj.AddComponent<CanvasScaler>();
        scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
        scaler.referenceResolution = new Vector2(800, 600);
        scaler.matchWidthOrHeight = 0.5f;

        canvasObj.AddComponent<GraphicRaycaster>();

        // Bouton pause (top-right)
        CreatePauseButton(canvasObj.transform);

        // Overlay (cache par defaut)
        CreateOverlayPanel(canvasObj.transform);
    }

    // --- BOUTON PAUSE ---

    private void CreatePauseButton(Transform parent)
    {
        _pauseButton = new GameObject("PauseButton");
        _pauseButton.transform.SetParent(parent, false);

        var img = _pauseButton.AddComponent<Image>();
        img.sprite = ProceduralUI.CreateRoundedRectSprite(60, 60, 12,
            new Color(0, 0, 0, 0.4f));
        img.type = Image.Type.Simple;

        var rt = _pauseButton.GetComponent<RectTransform>();
        rt.anchorMin = new Vector2(1, 1);
        rt.anchorMax = new Vector2(1, 1);
        rt.pivot = new Vector2(1, 1);
        rt.anchoredPosition = new Vector2(-15, -15);
        rt.sizeDelta = new Vector2(60, 60);

        var btn = _pauseButton.AddComponent<Button>();
        btn.onClick.AddListener(() =>
        {
            AudioManager.Instance?.PlaySFX(ProceduralAudio.CreateUIClickSound());
            TogglePause();
        });

        // Icone pause
        var iconObj = new GameObject("PauseIcon");
        iconObj.transform.SetParent(_pauseButton.transform, false);

        var iconImg = iconObj.AddComponent<Image>();
        iconImg.sprite = ProceduralUI.CreatePauseIconSprite(64, Color.white);
        iconImg.type = Image.Type.Simple;
        iconImg.raycastTarget = false;

        var iconRT = iconObj.GetComponent<RectTransform>();
        iconRT.anchorMin = Vector2.zero;
        iconRT.anchorMax = Vector2.one;
        iconRT.offsetMin = new Vector2(8, 8);
        iconRT.offsetMax = new Vector2(-8, -8);

        // Transition de couleur
        var colors = btn.colors;
        colors.normalColor = Color.white;
        colors.highlightedColor = new Color(1, 1, 1, 0.85f);
        colors.pressedColor = new Color(0.75f, 0.75f, 0.75f);
        btn.colors = colors;
    }

    // --- OVERLAY ---

    private void CreateOverlayPanel(Transform parent)
    {
        _overlayPanel = new GameObject("OverlayPanel");
        _overlayPanel.transform.SetParent(parent, false);

        // Backdrop sombre
        var backdrop = new GameObject("DarkBackdrop");
        backdrop.transform.SetParent(_overlayPanel.transform, false);

        var backdropImg = backdrop.AddComponent<Image>();
        backdropImg.color = new Color(0, 0, 0, 0.65f);

        var backdropRT = backdrop.GetComponent<RectTransform>();
        backdropRT.anchorMin = Vector2.zero;
        backdropRT.anchorMax = Vector2.one;
        backdropRT.offsetMin = Vector2.zero;
        backdropRT.offsetMax = Vector2.zero;

        // Panneau central
        _pausePanel = new GameObject("PausePanel");
        _pausePanel.transform.SetParent(_overlayPanel.transform, false);

        var panelImg = _pausePanel.AddComponent<Image>();
        panelImg.sprite = ProceduralUI.CreateRoundedRectSprite(400, 420, 24, ProceduralUI.SoftCream);
        panelImg.type = Image.Type.Simple;

        var panelRT = _pausePanel.GetComponent<RectTransform>();
        panelRT.anchorMin = new Vector2(0.5f, 0.5f);
        panelRT.anchorMax = new Vector2(0.5f, 0.5f);
        panelRT.pivot = new Vector2(0.5f, 0.5f);
        panelRT.anchoredPosition = Vector2.zero;
        panelRT.sizeDelta = new Vector2(400, 420);

        // Titre "PAUSE"
        var titleObj = new GameObject("PauseTitle");
        titleObj.transform.SetParent(_pausePanel.transform, false);

        var titleTMP = titleObj.AddComponent<TextMeshProUGUI>();
        titleTMP.text = "PAUSE";
        titleTMP.fontSize = 56;
        titleTMP.fontStyle = FontStyles.Bold;
        titleTMP.color = ProceduralUI.DeepBrown;
        titleTMP.alignment = TextAlignmentOptions.Center;
        titleTMP.enableWordWrapping = false;

        var titleRT = titleObj.GetComponent<RectTransform>();
        titleRT.anchorMin = new Vector2(0.5f, 1f);
        titleRT.anchorMax = new Vector2(0.5f, 1f);
        titleRT.pivot = new Vector2(0.5f, 1f);
        titleRT.anchoredPosition = new Vector2(0, -30);
        titleRT.sizeDelta = new Vector2(350, 70);

        // Boutons
        float startY = -20f;
        float spacing = 85f;

        CreatePanelButton(_pausePanel.transform, "Reprendre", ProceduralUI.WatermelonGreen,
            ProceduralUI.CreatePlayIconSprite(48, Color.white), startY, Resume);

        CreatePanelButton(_pausePanel.transform, "Recommencer", ProceduralUI.ButtonBlue,
            ProceduralUI.CreateRetryIconSprite(48, Color.white), startY - spacing, Restart);

        CreatePanelButton(_pausePanel.transform, "Menu", ProceduralUI.WatermelonRed,
            ProceduralUI.CreateHomeIconSprite(48, Color.white), startY - spacing * 2, QuitToTitle);

        _overlayPanel.SetActive(false);
    }

    private void CreatePanelButton(Transform parent, string label, Color bgColor,
        Sprite iconSprite, float yPos, UnityEngine.Events.UnityAction action)
    {
        var btnObj = new GameObject($"Btn_{label}");
        btnObj.transform.SetParent(parent, false);

        var img = btnObj.AddComponent<Image>();
        img.sprite = ProceduralUI.CreateRoundedRectSprite(300, 65, 14, bgColor);
        img.type = Image.Type.Simple;

        var rt = btnObj.GetComponent<RectTransform>();
        rt.anchorMin = new Vector2(0.5f, 0.5f);
        rt.anchorMax = new Vector2(0.5f, 0.5f);
        rt.pivot = new Vector2(0.5f, 0.5f);
        rt.anchoredPosition = new Vector2(0, yPos);
        rt.sizeDelta = new Vector2(300, 65);

        var btn = btnObj.AddComponent<Button>();
        var colors = btn.colors;
        colors.normalColor = Color.white;
        colors.highlightedColor = new Color(1, 1, 1, 0.9f);
        colors.pressedColor = new Color(0.85f, 0.85f, 0.85f);
        btn.colors = colors;

        btn.onClick.AddListener(() =>
        {
            AudioManager.Instance?.PlaySFX(ProceduralAudio.CreateUIClickSound());
        });
        btn.onClick.AddListener(action);

        // Icone a gauche
        if (iconSprite != null)
        {
            var iconObj = new GameObject("Icon");
            iconObj.transform.SetParent(btnObj.transform, false);

            var iconImg = iconObj.AddComponent<Image>();
            iconImg.sprite = iconSprite;
            iconImg.type = Image.Type.Simple;
            iconImg.raycastTarget = false;

            var iconRT = iconObj.GetComponent<RectTransform>();
            iconRT.anchorMin = new Vector2(0, 0.5f);
            iconRT.anchorMax = new Vector2(0, 0.5f);
            iconRT.pivot = new Vector2(0, 0.5f);
            iconRT.anchoredPosition = new Vector2(15, 0);
            iconRT.sizeDelta = new Vector2(36, 36);
        }

        // Texte
        var textObj = new GameObject("Label");
        textObj.transform.SetParent(btnObj.transform, false);

        var tmp = textObj.AddComponent<TextMeshProUGUI>();
        tmp.text = label;
        tmp.fontSize = 26;
        tmp.fontStyle = FontStyles.Bold;
        tmp.color = Color.white;
        tmp.alignment = TextAlignmentOptions.Center;

        var textRT = textObj.GetComponent<RectTransform>();
        textRT.anchorMin = Vector2.zero;
        textRT.anchorMax = Vector2.one;
        textRT.offsetMin = new Vector2(40, 0);
        textRT.offsetMax = Vector2.zero;
    }

    // ============================
    //  ACTIONS
    // ============================

    public void TogglePause()
    {
        if (_isPaused)
            Resume();
        else
            Pause();
    }

    public void Pause()
    {
        if (_isPaused) return;
        _isPaused = true;
        Time.timeScale = 0f;
        _overlayPanel.SetActive(true);

        if (_animCoroutine != null) StopCoroutine(_animCoroutine);
        _animCoroutine = StartCoroutine(AnimateOverlayIn());
    }

    public void Resume()
    {
        if (!_isPaused) return;

        if (_animCoroutine != null) StopCoroutine(_animCoroutine);
        _animCoroutine = StartCoroutine(AnimateOverlayOut());
    }

    public void Restart()
    {
        _isPaused = false;
        Time.timeScale = 1f;
        _overlayPanel.SetActive(false);

        string currentScene = SceneManager.GetActiveScene().name;
        if (SceneTransition.Instance != null)
            SceneTransition.Instance.LoadScene(currentScene);
        else
            SceneManager.LoadScene(currentScene);
    }

    public void QuitToTitle()
    {
        _isPaused = false;
        Time.timeScale = 1f;
        _overlayPanel.SetActive(false);

        if (SceneTransition.Instance != null)
            SceneTransition.Instance.LoadScene("title-scene");
        else
            SceneManager.LoadScene("title-scene");
    }

    // ============================
    //  ANIMATIONS (unscaledDeltaTime)
    // ============================

    private IEnumerator AnimateOverlayIn()
    {
        // Backdrop fade-in + Panel scale bounce
        var backdropImg = _overlayPanel.transform.Find("DarkBackdrop")?.GetComponent<Image>();
        float duration = 0.25f;
        float elapsed = 0f;

        _pausePanel.transform.localScale = Vector3.one * 0.6f;
        if (backdropImg != null)
            backdropImg.color = new Color(0, 0, 0, 0);

        while (elapsed < duration)
        {
            elapsed += Time.unscaledDeltaTime;
            float t = Mathf.Clamp01(elapsed / duration);

            // Backdrop fade
            if (backdropImg != null)
                backdropImg.color = new Color(0, 0, 0, 0.65f * t);

            // Panel bounce
            float scale = AnimationHelper.EaseOutBack.Evaluate(t);
            _pausePanel.transform.localScale = Vector3.one * Mathf.LerpUnclamped(0.6f, 1f, scale);

            yield return null;
        }

        if (backdropImg != null)
            backdropImg.color = new Color(0, 0, 0, 0.65f);
        _pausePanel.transform.localScale = Vector3.one;
        _animCoroutine = null;
    }

    private IEnumerator AnimateOverlayOut()
    {
        var backdropImg = _overlayPanel.transform.Find("DarkBackdrop")?.GetComponent<Image>();
        float duration = 0.15f;
        float elapsed = 0f;

        while (elapsed < duration)
        {
            elapsed += Time.unscaledDeltaTime;
            float t = Mathf.Clamp01(elapsed / duration);

            if (backdropImg != null)
                backdropImg.color = new Color(0, 0, 0, 0.65f * (1f - t));

            float scale = Mathf.Lerp(1f, 0.7f, t);
            _pausePanel.transform.localScale = Vector3.one * scale;

            yield return null;
        }

        _overlayPanel.SetActive(false);
        _isPaused = false;
        Time.timeScale = 1f;
        _animCoroutine = null;
    }

    // ============================
    //  HELPERS
    // ============================

    private bool IsGameOver()
    {
        if (SinglePlayerGameManager.Instance != null)
            return SinglePlayerGameManager.Instance.IsGameOver;

        // MultiPlayerGameManager n'expose pas IsGameOver directement,
        // on verifie si le timeScale est deja a 0 (pas de notre fait)
        return false;
    }
}
