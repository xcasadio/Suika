using System.Collections;
using UnityEngine;
using TMPro;

public class ScoreUI : MonoBehaviour
{
    [Header("Text References")]
    [SerializeField] private TMP_Text _scoreText;
    [SerializeField] private TMP_Text _bestScoreText;

    [Header("Format")]
    [SerializeField] private string _scoreFormat = "{0}";
    [SerializeField] private string _bestScoreFormat = "{0}";

    [Header("Player Settings")]
    [SerializeField] private int _playerNumber = 1;

    [Header("Animation Settings")]
    [SerializeField] private float _countDuration = 0.4f;
    [SerializeField] private float _pulseDuration = 0.3f;

    private int _displayedScore = 0;
    private Coroutine _scoreCountCoroutine;
    private Coroutine _scorePulseCoroutine;
    private Coroutine _bestScoreFlashCoroutine;
    private Color _bestScoreOriginalColor = Color.white;

    private bool _boundToSinglePlayer = false;
    private bool _boundToMultiPlayer = false;

    private void Start()
    {
        if (SinglePlayerGameManager.Instance != null)
        {
            BindToSinglePlayer();
        }
        else if (MultiPlayerGameManager.Instance != null)
        {
            BindToMultiPlayer();
        }
        else
        {
            Debug.LogWarning("[ScoreUI] Aucun GameManager trouvé!");
        }
    }

    private void BindToSinglePlayer()
    {
        _boundToSinglePlayer = true;
        SinglePlayerGameManager.Instance.OnScoreChanged.AddListener(UpdateScore);
        SinglePlayerGameManager.Instance.OnBestScoreChanged.AddListener(UpdateBestScore);
        SinglePlayerGameManager.Instance.OnNewHighscore.AddListener(OnNewHighscore);

        _displayedScore = SinglePlayerGameManager.Instance.CurrentScore;
        if (_scoreText != null)
            _scoreText.text = string.Format(_scoreFormat, _displayedScore);
        if (_bestScoreText != null)
        {
            _bestScoreText.text = string.Format(_bestScoreFormat, SinglePlayerGameManager.Instance.BestScore);
            _bestScoreOriginalColor = _bestScoreText.color;
        }
    }

    private void BindToMultiPlayer()
    {
        _boundToMultiPlayer = true;
        var mgr = MultiPlayerGameManager.Instance;

        if (_playerNumber == 1)
            mgr.OnPlayer1ScoreChanged.AddListener(UpdateScore);
        else
            mgr.OnPlayer2ScoreChanged.AddListener(UpdateScore);

        // Pas de best score en multijoueur
        if (_bestScoreText != null)
            _bestScoreText.gameObject.SetActive(false);

        _displayedScore = 0;
        if (_scoreText != null)
            _scoreText.text = string.Format(_scoreFormat, 0);
    }

    private void OnDestroy()
    {
        if (_boundToSinglePlayer && SinglePlayerGameManager.Instance != null)
        {
            SinglePlayerGameManager.Instance.OnScoreChanged.RemoveListener(UpdateScore);
            SinglePlayerGameManager.Instance.OnBestScoreChanged.RemoveListener(UpdateBestScore);
            SinglePlayerGameManager.Instance.OnNewHighscore.RemoveListener(OnNewHighscore);
        }

        if (_boundToMultiPlayer && MultiPlayerGameManager.Instance != null)
        {
            var mgr = MultiPlayerGameManager.Instance;
            if (_playerNumber == 1)
                mgr.OnPlayer1ScoreChanged.RemoveListener(UpdateScore);
            else
                mgr.OnPlayer2ScoreChanged.RemoveListener(UpdateScore);
        }
    }

    private void UpdateScore(int score)
    {
        if (_scoreText == null) return;

        if (_scoreCountCoroutine != null)
            StopCoroutine(_scoreCountCoroutine);
        if (_scorePulseCoroutine != null)
            StopCoroutine(_scorePulseCoroutine);

        _scoreCountCoroutine = StartCoroutine(CountScoreTo(score));
        _scorePulseCoroutine = StartCoroutine(PulseTextScale(_scoreText.transform));
    }

    private void UpdateBestScore(int bestScore)
    {
        if (_bestScoreText == null) return;

        _bestScoreText.text = string.Format(_bestScoreFormat, bestScore);

        if (_bestScoreFlashCoroutine != null)
            StopCoroutine(_bestScoreFlashCoroutine);
        _bestScoreFlashCoroutine = StartCoroutine(FlashBestScore());
    }

    private IEnumerator CountScoreTo(int targetScore)
    {
        float startValue = _displayedScore;
        float elapsed = 0f;

        while (elapsed < _countDuration)
        {
            elapsed += Time.deltaTime;
            float t = Mathf.Clamp01(elapsed / _countDuration);
            float easedT = 1f - (1f - t) * (1f - t);
            int currentValue = Mathf.RoundToInt(Mathf.Lerp(startValue, targetScore, easedT));
            _scoreText.text = string.Format(_scoreFormat, currentValue);
            yield return null;
        }

        _displayedScore = targetScore;
        _scoreText.text = string.Format(_scoreFormat, targetScore);
        _scoreCountCoroutine = null;
    }

    private IEnumerator PulseTextScale(Transform textTransform)
    {
        float elapsed = 0f;

        while (elapsed < _pulseDuration)
        {
            elapsed += Time.deltaTime;
            float t = Mathf.Clamp01(elapsed / _pulseDuration);
            float scale = AnimationHelper.PulseScale.Evaluate(t);
            textTransform.localScale = Vector3.one * scale;
            yield return null;
        }

        textTransform.localScale = Vector3.one;
        _scorePulseCoroutine = null;
    }

    private IEnumerator FlashBestScore()
    {
        Color goldColor = new Color(1f, 0.85f, 0f);
        float duration = 0.5f;
        float elapsed = 0f;

        _bestScoreText.color = goldColor;

        while (elapsed < duration)
        {
            elapsed += Time.deltaTime;
            float t = Mathf.Clamp01(elapsed / duration);
            _bestScoreText.color = Color.Lerp(goldColor, _bestScoreOriginalColor, t);
            yield return null;
        }

        _bestScoreText.color = _bestScoreOriginalColor;
        _bestScoreFlashCoroutine = null;
    }

    private void OnNewHighscore()
    {
        if (_bestScoreText == null) return;
        StartCoroutine(GoldGlowPulse());
    }

    private IEnumerator GoldGlowPulse()
    {
        Color goldColor = new Color(1f, 0.85f, 0f);

        for (int i = 0; i < 3; i++)
        {
            float elapsed = 0f;
            float halfDuration = 0.25f;
            while (elapsed < halfDuration)
            {
                elapsed += Time.deltaTime;
                float t = Mathf.Clamp01(elapsed / halfDuration);
                _bestScoreText.color = Color.Lerp(_bestScoreOriginalColor, goldColor, t);
                yield return null;
            }

            elapsed = 0f;
            while (elapsed < halfDuration)
            {
                elapsed += Time.deltaTime;
                float t = Mathf.Clamp01(elapsed / halfDuration);
                _bestScoreText.color = Color.Lerp(goldColor, _bestScoreOriginalColor, t);
                yield return null;
            }
        }

        _bestScoreText.color = _bestScoreOriginalColor;
    }
}
