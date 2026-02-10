using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;
using TMPro;

public class TitleScreen : MonoBehaviour
{
    [Header("Scene Settings")]
    [SerializeField] private string _gameSceneName = "one-player-scene";
    [SerializeField] private string _twoPlayerSceneName = "two-player-scene";

    [Header("Optional References")]
    [SerializeField] private GameObject _titlePanel;
    [SerializeField] private GameObject _loadingPanel;

    // References trouvees/crees par SetupUI
    private Canvas _canvas;
    private RectTransform _canvasRect;
    private TMP_Text _titleText;
    private Button _playButton;
    private Button _twoPlayerButton;
    private Button _quitButton;
    private GameObject _backgroundObj;
    private GameObject _titleShadowObj;
    private readonly System.Collections.Generic.List<RectTransform> _decoCircles = new();

    private void Start()
    {
        Time.timeScale = 1f;

        if (_titlePanel != null) _titlePanel.SetActive(true);
        if (_loadingPanel != null) _loadingPanel.SetActive(false);

        SetupUI();
    }

    // ============================
    //  SETUP UI (tout par code)
    // ============================

    private void SetupUI()
    {
        // Trouver le Canvas parent
        _canvas = GetComponentInParent<Canvas>();
        if (_canvas == null) return;
        _canvasRect = _canvas.GetComponent<RectTransform>();

        // Trouver les elements existants
        Transform titlePanel = _canvas.transform.Find("TitlePanel");
        if (titlePanel == null) return;

        Transform titleTextT = titlePanel.Find("TitleText");
        Transform playBtnT = titlePanel.Find("PlayButton");
        Transform quitBtnT = titlePanel.Find("QuitButton");

        if (titleTextT != null) _titleText = titleTextT.GetComponent<TMP_Text>();
        if (playBtnT != null) _playButton = playBtnT.GetComponent<Button>();
        if (quitBtnT != null) _quitButton = quitBtnT.GetComponent<Button>();

        // 1. Fond degrade
        CreateBackground();

        // 2. Style du titre
        StyleTitle();

        // 3. Boutons stylises
        StyleButton(_playButton, ProceduralUI.WatermelonGreen, "1 Joueur", 300, 70);
        CreateTwoPlayerButton(titlePanel);
        StyleButton(_quitButton, ProceduralUI.WatermelonRed, "Quitter", 220, 55);

        // 4. Repositionner les elements
        LayoutUI(titlePanel);

        // 5. Cercles decoratifs
        CreateDecoCircles();

        // 6. Animations d'entree
        StartCoroutine(PlayEntranceAnimations(titlePanel));
    }

    // --- FOND DEGRADE ---

    private void CreateBackground()
    {
        _backgroundObj = new GameObject("Background");
        _backgroundObj.transform.SetParent(_canvas.transform, false);
        _backgroundObj.transform.SetAsFirstSibling();

        var img = _backgroundObj.AddComponent<Image>();
        img.sprite = ProceduralUI.CreateGradientSprite(8, 128, ProceduralUI.WarmOrange, ProceduralUI.WarmPeach);
        img.type = Image.Type.Simple;

        var rt = _backgroundObj.GetComponent<RectTransform>();
        rt.anchorMin = Vector2.zero;
        rt.anchorMax = Vector2.one;
        rt.offsetMin = Vector2.zero;
        rt.offsetMax = Vector2.zero;

        // Commencer transparent pour le fade-in
        img.color = new Color(1, 1, 1, 0);
    }

    // --- STYLE TITRE ---

    private void StyleTitle()
    {
        if (_titleText == null) return;

        // Style du texte principal
        _titleText.fontSize = 120;
        _titleText.fontStyle = FontStyles.Bold;
        _titleText.color = Color.white;
        _titleText.enableWordWrapping = false;

        // Outline rouge
        _titleText.outlineWidth = 0.25f;
        _titleText.outlineColor = new Color32(220, 60, 60, 255);

        // Ombre (clone TMP decale)
        _titleShadowObj = new GameObject("TitleShadow");
        _titleShadowObj.transform.SetParent(_titleText.transform.parent, false);
        _titleShadowObj.transform.SetSiblingIndex(_titleText.transform.GetSiblingIndex());

        var shadowTMP = _titleShadowObj.AddComponent<TextMeshProUGUI>();
        shadowTMP.text = _titleText.text;
        shadowTMP.fontSize = _titleText.fontSize;
        shadowTMP.fontStyle = FontStyles.Bold;
        shadowTMP.color = new Color(0.4f, 0.25f, 0.15f, 0.5f);
        shadowTMP.alignment = _titleText.alignment;
        shadowTMP.enableWordWrapping = false;
        shadowTMP.font = _titleText.font;

        // Copier le RectTransform du titre
        var titleRT = _titleText.GetComponent<RectTransform>();
        var shadowRT = _titleShadowObj.GetComponent<RectTransform>();
        shadowRT.anchorMin = titleRT.anchorMin;
        shadowRT.anchorMax = titleRT.anchorMax;
        shadowRT.anchoredPosition = titleRT.anchoredPosition + new Vector2(3f, -3f);
        shadowRT.sizeDelta = titleRT.sizeDelta;
        shadowRT.pivot = titleRT.pivot;

        // Commencer invisible pour l'animation
        _titleText.transform.localScale = Vector3.zero;
        _titleShadowObj.transform.localScale = Vector3.zero;
    }

    // --- STYLE BOUTONS ---

    private void StyleButton(Button btn, Color bgColor, string label, int width, int height)
    {
        if (btn == null) return;

        // Image de fond arrondie
        var img = btn.GetComponent<Image>();
        if (img != null)
        {
            img.sprite = ProceduralUI.CreateRoundedRectSprite(width, height, 16, bgColor);
            img.type = Image.Type.Simple;
            img.color = Color.white;
        }

        // Taille du bouton
        var rt = btn.GetComponent<RectTransform>();
        rt.sizeDelta = new Vector2(width, height);

        // Texte du bouton
        var tmpText = btn.GetComponentInChildren<TMP_Text>();
        if (tmpText != null)
        {
            tmpText.text = label;
            tmpText.fontSize = height * 0.4f;
            tmpText.fontStyle = FontStyles.Bold;
            tmpText.color = Color.white;
            tmpText.alignment = TextAlignmentOptions.Center;
        }

        // Transition de couleur
        var colors = btn.colors;
        colors.normalColor = Color.white;
        colors.highlightedColor = new Color(1, 1, 1, 0.9f);
        colors.pressedColor = new Color(0.85f, 0.85f, 0.85f);
        btn.colors = colors;

        // SFX au clic
        btn.onClick.AddListener(() =>
        {
            AudioManager.Instance?.PlaySFX(ProceduralAudio.CreateUIClickSound());
        });
    }

    private void CreateTwoPlayerButton(Transform titlePanel)
    {
        // Creer le bouton 2 joueurs par code
        var btnObj = new GameObject("TwoPlayerButton");
        btnObj.transform.SetParent(titlePanel, false);

        var img = btnObj.AddComponent<Image>();
        img.sprite = ProceduralUI.CreateRoundedRectSprite(300, 70, 16, ProceduralUI.ButtonBlue);
        img.type = Image.Type.Simple;

        var rt = btnObj.GetComponent<RectTransform>();
        rt.sizeDelta = new Vector2(300, 70);

        var btn = btnObj.AddComponent<Button>();
        _twoPlayerButton = btn;

        // Texte
        var textObj = new GameObject("Text (TMP)");
        textObj.transform.SetParent(btnObj.transform, false);

        var tmp = textObj.AddComponent<TextMeshProUGUI>();
        tmp.text = "2 Joueurs";
        tmp.fontSize = 28;
        tmp.fontStyle = FontStyles.Bold;
        tmp.color = Color.white;
        tmp.alignment = TextAlignmentOptions.Center;

        var textRT = textObj.GetComponent<RectTransform>();
        textRT.anchorMin = Vector2.zero;
        textRT.anchorMax = Vector2.one;
        textRT.offsetMin = Vector2.zero;
        textRT.offsetMax = Vector2.zero;

        // Transition de couleur
        var colors = btn.colors;
        colors.normalColor = Color.white;
        colors.highlightedColor = new Color(1, 1, 1, 0.9f);
        colors.pressedColor = new Color(0.85f, 0.85f, 0.85f);
        btn.colors = colors;

        // Actions
        btn.onClick.AddListener(() =>
        {
            AudioManager.Instance?.PlaySFX(ProceduralAudio.CreateUIClickSound());
            PlayTwoPlayerGame();
        });
    }

    // --- LAYOUT ---

    private void LayoutUI(Transform titlePanel)
    {
        // Desactiver l'Image du TitlePanel (fond blanc par defaut)
        var panelImg = titlePanel.GetComponent<Image>();
        if (panelImg != null) panelImg.enabled = false;

        // TitlePanel en plein ecran
        var panelRT = titlePanel.GetComponent<RectTransform>();
        panelRT.anchorMin = Vector2.zero;
        panelRT.anchorMax = Vector2.one;
        panelRT.offsetMin = Vector2.zero;
        panelRT.offsetMax = Vector2.zero;

        // Titre en haut
        if (_titleText != null)
        {
            var titleRT = _titleText.GetComponent<RectTransform>();
            titleRT.anchorMin = new Vector2(0.5f, 1f);
            titleRT.anchorMax = new Vector2(0.5f, 1f);
            titleRT.pivot = new Vector2(0.5f, 1f);
            titleRT.anchoredPosition = new Vector2(0, -40);
            titleRT.sizeDelta = new Vector2(600, 150);
        }

        if (_titleShadowObj != null)
        {
            var shadowRT = _titleShadowObj.GetComponent<RectTransform>();
            var titleRT = _titleText.GetComponent<RectTransform>();
            shadowRT.anchorMin = titleRT.anchorMin;
            shadowRT.anchorMax = titleRT.anchorMax;
            shadowRT.pivot = titleRT.pivot;
            shadowRT.anchoredPosition = titleRT.anchoredPosition + new Vector2(3, -3);
            shadowRT.sizeDelta = titleRT.sizeDelta;
        }

        // Boutons centres verticalement, espaces
        float btnStartY = -30f; // un peu au-dessus du centre
        float btnSpacing = 85f;

        PositionButton(_playButton, btnStartY);
        PositionButton(_twoPlayerButton, btnStartY - btnSpacing);
        PositionButton(_quitButton, btnStartY - btnSpacing * 2.2f);

        // Commencer les boutons hors ecran (en bas) pour l'animation
        HideButtonForAnimation(_playButton, 400f);
        HideButtonForAnimation(_twoPlayerButton, 400f);
        HideButtonForAnimation(_quitButton, 400f);
    }

    private void PositionButton(Button btn, float yPos)
    {
        if (btn == null) return;
        var rt = btn.GetComponent<RectTransform>();
        rt.anchorMin = new Vector2(0.5f, 0.5f);
        rt.anchorMax = new Vector2(0.5f, 0.5f);
        rt.pivot = new Vector2(0.5f, 0.5f);
        rt.anchoredPosition = new Vector2(0, yPos);
    }

    private void HideButtonForAnimation(Button btn, float offset)
    {
        if (btn == null) return;
        var cg = btn.gameObject.AddComponent<CanvasGroup>();
        cg.alpha = 0;
        // Stocker la position cible dans le name tag
        var rt = btn.GetComponent<RectTransform>();
        rt.anchoredPosition += new Vector2(0, -offset);
    }

    // --- CERCLES DECORATIFS ---

    private void CreateDecoCircles()
    {
        // Positions normalisees (0-1) pour placer les cercles autour de l'ecran
        var positions = new (float x, float y, int size, int colorIdx)[]
        {
            (0.08f, 0.85f, 60, 0),
            (0.92f, 0.90f, 45, 1),
            (0.05f, 0.40f, 50, 2),
            (0.95f, 0.45f, 55, 3),
            (0.15f, 0.12f, 40, 4),
            (0.88f, 0.15f, 48, 5),
            (0.50f, 0.05f, 35, 6),
            (0.75f, 0.75f, 38, 7),
        };

        foreach (var pos in positions)
        {
            var circleObj = new GameObject($"DecoCircle_{pos.colorIdx}");
            circleObj.transform.SetParent(_canvas.transform, false);
            // Juste apres le background
            circleObj.transform.SetSiblingIndex(1);

            Color c = ProceduralUI.FruitColors[pos.colorIdx % ProceduralUI.FruitColors.Length];
            c.a = 0.3f;

            var img = circleObj.AddComponent<Image>();
            img.sprite = ProceduralUI.CreateCircleSprite(pos.size, c);
            img.type = Image.Type.Simple;
            img.raycastTarget = false;

            var rt = circleObj.GetComponent<RectTransform>();
            rt.anchorMin = new Vector2(pos.x, pos.y);
            rt.anchorMax = new Vector2(pos.x, pos.y);
            rt.pivot = new Vector2(0.5f, 0.5f);
            rt.sizeDelta = new Vector2(pos.size, pos.size);
            rt.anchoredPosition = Vector2.zero;

            // Commencer invisible
            img.color = new Color(1, 1, 1, 0);

            _decoCircles.Add(rt);
        }
    }

    // --- ANIMATIONS D'ENTREE ---

    private IEnumerator PlayEntranceAnimations(Transform titlePanel)
    {
        // 1. Fade-in du fond (0.3s)
        if (_backgroundObj != null)
        {
            var bgImg = _backgroundObj.GetComponent<Image>();
            float elapsed = 0f;
            while (elapsed < 0.3f)
            {
                elapsed += Time.deltaTime;
                float t = Mathf.Clamp01(elapsed / 0.3f);
                bgImg.color = new Color(1, 1, 1, t);
                yield return null;
            }
            bgImg.color = Color.white;
        }

        // 2. Fade-in des cercles decoratifs (simultane)
        foreach (var circle in _decoCircles)
        {
            var img = circle.GetComponent<Image>();
            if (img != null) img.color = Color.white;
        }

        // 3. Titre bounce depuis le haut (0.5s)
        if (_titleText != null)
        {
            StartCoroutine(AnimateTitleBounce(_titleText.transform, 0.5f));
            if (_titleShadowObj != null)
                StartCoroutine(AnimateTitleBounce(_titleShadowObj.transform, 0.5f));
        }

        yield return new WaitForSeconds(0.15f);

        // 4. Boutons slide-up staggered (0.1s entre chaque)
        Button[] buttons = { _playButton, _twoPlayerButton, _quitButton };
        foreach (var btn in buttons)
        {
            if (btn != null)
                StartCoroutine(AnimateButtonSlideIn(btn));
            yield return new WaitForSeconds(0.1f);
        }
    }

    private IEnumerator AnimateTitleBounce(Transform t, float duration)
    {
        float elapsed = 0f;
        while (elapsed < duration)
        {
            elapsed += Time.deltaTime;
            float progress = Mathf.Clamp01(elapsed / duration);
            float scale = AnimationHelper.BounceOut.Evaluate(progress);
            t.localScale = Vector3.one * scale;
            yield return null;
        }
        t.localScale = Vector3.one;
    }

    private IEnumerator AnimateButtonSlideIn(Button btn)
    {
        var rt = btn.GetComponent<RectTransform>();
        var cg = btn.GetComponent<CanvasGroup>();
        if (cg == null) yield break;

        Vector2 targetPos = rt.anchoredPosition + new Vector2(0, 400f);
        Vector2 startPos = rt.anchoredPosition;
        float duration = 0.4f;
        float elapsed = 0f;

        while (elapsed < duration)
        {
            elapsed += Time.deltaTime;
            float t = Mathf.Clamp01(elapsed / duration);
            float eased = AnimationHelper.EaseOutBack.Evaluate(t);

            rt.anchoredPosition = Vector2.LerpUnclamped(startPos, targetPos, eased);
            cg.alpha = Mathf.Clamp01(t * 3f); // Fade-in rapide au debut
            yield return null;
        }

        rt.anchoredPosition = targetPos;
        cg.alpha = 1f;
    }

    // --- ANIMATION FLOTTANTE (Update) ---

    private void Update()
    {
        // Animation flottante des cercles decoratifs
        for (int i = 0; i < _decoCircles.Count; i++)
        {
            if (_decoCircles[i] == null) continue;
            float offset = Mathf.Sin(Time.time * (0.5f + i * 0.1f) + i * 1.3f) * 5f;
            var pos = _decoCircles[i].anchoredPosition;
            pos.y = offset;
            _decoCircles[i].anchoredPosition = pos;
        }
    }

    // ============================
    //  ACTIONS
    // ============================

    public void PlayGame()
    {
        LoadScene(_gameSceneName);
    }

    public void PlayTwoPlayerGame()
    {
        LoadScene(_twoPlayerSceneName);
    }

    private void LoadScene(string sceneName)
    {
        if (_loadingPanel != null) _loadingPanel.SetActive(true);
        if (_titlePanel != null) _titlePanel.SetActive(false);

        if (SceneTransition.Instance != null)
            SceneTransition.Instance.LoadScene(sceneName);
        else
            SceneManager.LoadScene(sceneName);
    }

    public void QuitGame()
    {
        AudioManager.Instance?.PlaySFX(ProceduralAudio.CreateUIClickSound());

        #if UNITY_EDITOR
        UnityEditor.EditorApplication.isPlaying = false;
        #else
        Application.Quit();
        #endif
    }
}
