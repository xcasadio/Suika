using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;
using TMPro;

public class GameOverScene : MonoBehaviour
{
    [Header("Scene Names")]
    [SerializeField] private string _titleSceneName = "title-scene";

    [Header("UI References")]
    [SerializeField] private TMP_Text _finalScoreText;
    [SerializeField] private TMP_Text _bestScoreText;
    [SerializeField] private TMP_Text _newBestText;

    // References trouvees par SetupUI
    private Canvas _canvas;
    private TMP_Text _gameOverTitle;
    private Button _retryButton;
    private Button _titleButton;

    private void Start()
    {
        Time.timeScale = 1f;
        SetupUI();
        StartCoroutine(PlayEntranceAnimations());
    }

    // ============================
    //  SETUP UI
    // ============================

    private void SetupUI()
    {
        _canvas = GetComponentInParent<Canvas>();
        if (_canvas == null) return;

        // Trouver les elements existants
        Transform gameOverT = _canvas.transform.Find("GameOverText");
        Transform retryT = _canvas.transform.Find("RetryButton");
        Transform titleT = _canvas.transform.Find("TitleButton");

        if (gameOverT != null) _gameOverTitle = gameOverT.GetComponent<TMP_Text>();
        if (retryT != null) _retryButton = retryT.GetComponent<Button>();
        if (titleT != null) _titleButton = titleT.GetComponent<Button>();

        // 1. Fond degrade (violet → lavande)
        CreateBackground();

        // 2. Style du titre "GAME OVER"
        StyleGameOverTitle();

        // 3. Style des scores
        StyleScoreTexts();

        // 4. Style des boutons
        StyleButton(_retryButton, ProceduralUI.WatermelonGreen, "Rejouer", 280, 65);
        StyleButton(_titleButton, ProceduralUI.ButtonBlue, "Menu", 220, 55);

        // 5. Layout
        LayoutUI();

        // 6. Remplir les scores
        FillScores();
    }

    private void CreateBackground()
    {
        var bgObj = new GameObject("Background");
        bgObj.transform.SetParent(_canvas.transform, false);
        bgObj.transform.SetAsFirstSibling();

        var img = bgObj.AddComponent<Image>();
        // Violet doux → lavande
        Color topColor = new Color(0.45f, 0.30f, 0.65f);
        Color botColor = new Color(0.75f, 0.65f, 0.90f);
        img.sprite = ProceduralUI.CreateGradientSprite(8, 128, topColor, botColor);
        img.type = Image.Type.Simple;

        var rt = bgObj.GetComponent<RectTransform>();
        rt.anchorMin = Vector2.zero;
        rt.anchorMax = Vector2.one;
        rt.offsetMin = Vector2.zero;
        rt.offsetMax = Vector2.zero;
    }

    private void StyleGameOverTitle()
    {
        if (_gameOverTitle == null) return;

        _gameOverTitle.fontSize = 72;
        _gameOverTitle.fontStyle = FontStyles.Bold;
        _gameOverTitle.color = Color.white;
        _gameOverTitle.enableWordWrapping = false;

        // Outline sombre
        _gameOverTitle.outlineWidth = 0.2f;
        _gameOverTitle.outlineColor = new Color32(80, 50, 120, 200);

        // Commencer invisible pour l'animation
        _gameOverTitle.transform.localScale = Vector3.zero;
    }

    private void StyleScoreTexts()
    {
        if (_finalScoreText != null)
        {
            _finalScoreText.fontSize = 64;
            _finalScoreText.fontStyle = FontStyles.Bold;
            _finalScoreText.color = Color.white;
        }

        if (_bestScoreText != null)
        {
            _bestScoreText.fontSize = 32;
            _bestScoreText.color = new Color(1, 1, 1, 0.7f);
        }

        if (_newBestText != null)
        {
            _newBestText.fontSize = 36;
            _newBestText.fontStyle = FontStyles.Bold;
            _newBestText.color = new Color(1f, 0.85f, 0.2f);
        }
    }

    private void StyleButton(Button btn, Color bgColor, string label, int width, int height)
    {
        if (btn == null) return;

        var img = btn.GetComponent<Image>();
        if (img != null)
        {
            img.sprite = ProceduralUI.CreateRoundedRectSprite(width, height, 14, bgColor);
            img.type = Image.Type.Simple;
            img.color = Color.white;
        }

        var rt = btn.GetComponent<RectTransform>();
        rt.sizeDelta = new Vector2(width, height);

        var tmpText = btn.GetComponentInChildren<TMP_Text>();
        if (tmpText != null)
        {
            tmpText.text = label;
            tmpText.fontSize = height * 0.4f;
            tmpText.fontStyle = FontStyles.Bold;
            tmpText.color = Color.white;
            tmpText.alignment = TextAlignmentOptions.Center;
        }

        var colors = btn.colors;
        colors.normalColor = Color.white;
        colors.highlightedColor = new Color(1, 1, 1, 0.9f);
        colors.pressedColor = new Color(0.85f, 0.85f, 0.85f);
        btn.colors = colors;

        btn.onClick.AddListener(() =>
        {
            AudioManager.Instance?.PlaySFX(ProceduralAudio.CreateUIClickSound());
        });
    }

    private void LayoutUI()
    {
        // Titre en haut
        if (_gameOverTitle != null)
        {
            var rt = _gameOverTitle.GetComponent<RectTransform>();
            rt.anchorMin = new Vector2(0.5f, 1f);
            rt.anchorMax = new Vector2(0.5f, 1f);
            rt.pivot = new Vector2(0.5f, 1f);
            rt.anchoredPosition = new Vector2(0, -50);
            rt.sizeDelta = new Vector2(500, 90);
        }

        // Score final au centre-haut
        if (_finalScoreText != null)
        {
            var rt = _finalScoreText.GetComponent<RectTransform>();
            rt.anchorMin = new Vector2(0.5f, 0.5f);
            rt.anchorMax = new Vector2(0.5f, 0.5f);
            rt.pivot = new Vector2(0.5f, 0.5f);
            rt.anchoredPosition = new Vector2(0, 60);
            rt.sizeDelta = new Vector2(400, 80);
            _finalScoreText.alignment = TextAlignmentOptions.Center;
        }

        // Best score sous le score final
        if (_bestScoreText != null)
        {
            var rt = _bestScoreText.GetComponent<RectTransform>();
            rt.anchorMin = new Vector2(0.5f, 0.5f);
            rt.anchorMax = new Vector2(0.5f, 0.5f);
            rt.pivot = new Vector2(0.5f, 0.5f);
            rt.anchoredPosition = new Vector2(0, -5);
            rt.sizeDelta = new Vector2(400, 45);
            _bestScoreText.alignment = TextAlignmentOptions.Center;
        }

        // NEW BEST sous le best score
        if (_newBestText != null)
        {
            var rt = _newBestText.GetComponent<RectTransform>();
            rt.anchorMin = new Vector2(0.5f, 0.5f);
            rt.anchorMax = new Vector2(0.5f, 0.5f);
            rt.pivot = new Vector2(0.5f, 0.5f);
            rt.anchoredPosition = new Vector2(0, -50);
            rt.sizeDelta = new Vector2(300, 50);
            _newBestText.alignment = TextAlignmentOptions.Center;
        }

        // Boutons en bas
        if (_retryButton != null)
        {
            var rt = _retryButton.GetComponent<RectTransform>();
            rt.anchorMin = new Vector2(0.5f, 0f);
            rt.anchorMax = new Vector2(0.5f, 0f);
            rt.pivot = new Vector2(0.5f, 0f);
            rt.anchoredPosition = new Vector2(0, 130);
        }

        if (_titleButton != null)
        {
            var rt = _titleButton.GetComponent<RectTransform>();
            rt.anchorMin = new Vector2(0.5f, 0f);
            rt.anchorMax = new Vector2(0.5f, 0f);
            rt.pivot = new Vector2(0.5f, 0f);
            rt.anchoredPosition = new Vector2(0, 50);
        }

        // Cacher boutons pour animation
        HideForAnimation(_retryButton?.gameObject);
        HideForAnimation(_titleButton?.gameObject);

        // Cacher scores pour animation
        if (_finalScoreText != null)
        {
            var cg = _finalScoreText.gameObject.AddComponent<CanvasGroup>();
            cg.alpha = 0;
        }
        if (_bestScoreText != null)
        {
            var cg = _bestScoreText.gameObject.AddComponent<CanvasGroup>();
            cg.alpha = 0;
        }
        if (_newBestText != null)
        {
            _newBestText.gameObject.SetActive(false);
        }
    }

    private void HideForAnimation(GameObject obj)
    {
        if (obj == null) return;
        var cg = obj.AddComponent<CanvasGroup>();
        cg.alpha = 0;
        var rt = obj.GetComponent<RectTransform>();
        rt.anchoredPosition += new Vector2(0, -300f);
    }

    private void FillScores()
    {
        if (GameData.Instance == null) return;

        // Le score sera anime, on le met a 0 pour l'instant
        if (_finalScoreText != null)
            _finalScoreText.text = "0";

        if (_bestScoreText != null)
            _bestScoreText.text = "Meilleur : " + GameData.Instance.BestScore;
    }

    // ============================
    //  ANIMATIONS D'ENTREE
    // ============================

    private IEnumerator PlayEntranceAnimations()
    {
        yield return new WaitForSeconds(0.2f);

        // 1. Titre "GAME OVER" drop-in avec bounce
        if (_gameOverTitle != null)
        {
            float duration = 0.6f;
            float elapsed = 0f;
            while (elapsed < duration)
            {
                elapsed += Time.deltaTime;
                float t = Mathf.Clamp01(elapsed / duration);
                float scale = AnimationHelper.BounceOut.Evaluate(t);
                _gameOverTitle.transform.localScale = Vector3.one * scale;
                yield return null;
            }
            _gameOverTitle.transform.localScale = Vector3.one;
        }

        yield return new WaitForSeconds(0.2f);

        // 2. Score count-up
        if (_finalScoreText != null && GameData.Instance != null)
        {
            var cg = _finalScoreText.GetComponent<CanvasGroup>();
            if (cg != null) cg.alpha = 1;

            int targetScore = GameData.Instance.LastScore;
            float countDuration = Mathf.Clamp(targetScore * 0.002f, 0.3f, 1.5f);
            float elapsed = 0f;

            while (elapsed < countDuration)
            {
                elapsed += Time.deltaTime;
                float t = Mathf.Clamp01(elapsed / countDuration);
                int displayScore = Mathf.RoundToInt(Mathf.Lerp(0, targetScore, t));
                _finalScoreText.text = displayScore.ToString();
                yield return null;
            }
            _finalScoreText.text = targetScore.ToString();
        }

        yield return new WaitForSeconds(0.1f);

        // 3. Fade-in du best score
        if (_bestScoreText != null)
        {
            var cg = _bestScoreText.GetComponent<CanvasGroup>();
            if (cg != null)
            {
                float elapsed = 0f;
                while (elapsed < 0.3f)
                {
                    elapsed += Time.deltaTime;
                    cg.alpha = Mathf.Clamp01(elapsed / 0.3f);
                    yield return null;
                }
                cg.alpha = 1f;
            }
        }

        // 4. NEW BEST! si applicable
        if (_newBestText != null && GameData.Instance != null)
        {
            if (GameData.Instance.LastScore >= GameData.Instance.BestScore && GameData.Instance.LastScore > 0)
            {
                _newBestText.gameObject.SetActive(true);
                // Pulse animation
                StartCoroutine(PulseNewBest());
            }
        }

        yield return new WaitForSeconds(0.15f);

        // 5. Boutons slide-up staggered
        Button[] buttons = { _retryButton, _titleButton };
        foreach (var btn in buttons)
        {
            if (btn != null)
                StartCoroutine(AnimateButtonSlideIn(btn));
            yield return new WaitForSeconds(0.1f);
        }
    }

    private IEnumerator PulseNewBest()
    {
        if (_newBestText == null) yield break;

        _newBestText.transform.localScale = Vector3.zero;
        float duration = 0.5f;
        float elapsed = 0f;

        while (elapsed < duration)
        {
            elapsed += Time.deltaTime;
            float t = Mathf.Clamp01(elapsed / duration);
            float scale = AnimationHelper.BounceOut.Evaluate(t);
            _newBestText.transform.localScale = Vector3.one * scale;
            yield return null;
        }
        _newBestText.transform.localScale = Vector3.one;

        // Pulse continue
        while (_newBestText != null)
        {
            float pulse = 1f + Mathf.Sin(Time.time * 3f) * 0.08f;
            _newBestText.transform.localScale = Vector3.one * pulse;
            yield return null;
        }
    }

    private IEnumerator AnimateButtonSlideIn(Button btn)
    {
        var rt = btn.GetComponent<RectTransform>();
        var cg = btn.GetComponent<CanvasGroup>();
        if (cg == null) yield break;

        Vector2 targetPos = rt.anchoredPosition + new Vector2(0, 300f);
        Vector2 startPos = rt.anchoredPosition;
        float duration = 0.4f;
        float elapsed = 0f;

        while (elapsed < duration)
        {
            elapsed += Time.deltaTime;
            float t = Mathf.Clamp01(elapsed / duration);
            float eased = AnimationHelper.EaseOutBack.Evaluate(t);

            rt.anchoredPosition = Vector2.LerpUnclamped(startPos, targetPos, eased);
            cg.alpha = Mathf.Clamp01(t * 3f);
            yield return null;
        }

        rt.anchoredPosition = targetPos;
        cg.alpha = 1f;
    }

    // ============================
    //  ACTIONS
    // ============================

    public void Retry()
    {
        string sceneName = _titleSceneName;
        if (GameData.Instance != null && !string.IsNullOrEmpty(GameData.Instance.LastSceneName))
        {
            sceneName = GameData.Instance.LastSceneName;
        }
        LoadScene(sceneName);
    }

    public void GoToTitle()
    {
        LoadScene(_titleSceneName);
    }

    private void LoadScene(string sceneName)
    {
        if (SceneTransition.Instance != null)
            SceneTransition.Instance.LoadScene(sceneName);
        else
            SceneManager.LoadScene(sceneName);
    }
}
