using System.Collections;
using UnityEngine;

/// <summary>
/// Affiche un effet "NEW BEST!" quand le joueur bat son record.
/// Necessite un CanvasGroup sur le meme GameObject pour le fade.
/// S'abonne automatiquement a SinglePlayerGameManager.OnNewHighscore.
/// </summary>
[RequireComponent(typeof(CanvasGroup))]
public class NewHighscoreEffect : MonoBehaviour
{
    [Header("Animation Settings")]
    [SerializeField] private float _entranceDuration = 0.4f;
    [SerializeField] private float _holdDuration = 2f;
    [SerializeField] private float _exitDuration = 0.5f;

    private CanvasGroup _canvasGroup;
    private bool _bound = false;

    private void Awake()
    {
        _canvasGroup = GetComponent<CanvasGroup>();
    }

    private void Start()
    {
        gameObject.SetActive(false);

        if (SinglePlayerGameManager.Instance != null)
        {
            SinglePlayerGameManager.Instance.OnNewHighscore.AddListener(ShowEffect);
            _bound = true;
        }
    }

    private void OnDestroy()
    {
        if (_bound && SinglePlayerGameManager.Instance != null)
        {
            SinglePlayerGameManager.Instance.OnNewHighscore.RemoveListener(ShowEffect);
        }
    }

    private void ShowEffect()
    {
        gameObject.SetActive(true);
        StartCoroutine(PlayEffect());
    }

    private IEnumerator PlayEffect()
    {
        // Entree : scale bounce + fade in
        transform.localScale = Vector3.zero;
        _canvasGroup.alpha = 0f;
        float elapsed = 0f;

        while (elapsed < _entranceDuration)
        {
            elapsed += Time.deltaTime;
            float t = Mathf.Clamp01(elapsed / _entranceDuration);
            float scale = AnimationHelper.BounceOut.Evaluate(t);
            transform.localScale = Vector3.one * scale;
            _canvasGroup.alpha = Mathf.Clamp01(t * 2f); // Fade in plus rapide que le scale
            yield return null;
        }

        transform.localScale = Vector3.one;
        _canvasGroup.alpha = 1f;

        // Hold
        yield return new WaitForSeconds(_holdDuration);

        // Sortie : fade out
        elapsed = 0f;
        while (elapsed < _exitDuration)
        {
            elapsed += Time.deltaTime;
            float t = Mathf.Clamp01(elapsed / _exitDuration);
            _canvasGroup.alpha = 1f - t;
            yield return null;
        }

        _canvasGroup.alpha = 0f;
        gameObject.SetActive(false);
    }
}
