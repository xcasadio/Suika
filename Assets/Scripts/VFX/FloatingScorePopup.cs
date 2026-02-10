using System.Collections;
using UnityEngine;
using TMPro;

/// <summary>
/// Popup de score flottant a la position de fusion.
/// Cree entierement par code (pas de prefab).
/// </summary>
public static class FloatingScorePopup
{
    private static Canvas _worldCanvas;
    private static MonoBehaviour _runner;

    public static void Show(Vector3 worldPosition, int score, Color color)
    {
        EnsureCanvas();
        if (_runner == null) return;

        _runner.StartCoroutine(AnimatePopup(worldPosition, score, color));
    }

    private static void EnsureCanvas()
    {
        if (_worldCanvas != null) return;

        var canvasObj = new GameObject("FloatingScoreCanvas");
        _worldCanvas = canvasObj.AddComponent<Canvas>();
        _worldCanvas.renderMode = RenderMode.WorldSpace;
        _worldCanvas.sortingOrder = 100;

        // Ajuster le scale du canvas pour le monde 2D
        canvasObj.transform.localScale = Vector3.one * 0.01f;

        _runner = canvasObj.AddComponent<FloatingScoreRunner>();
        Object.DontDestroyOnLoad(canvasObj);
    }

    private static IEnumerator AnimatePopup(Vector3 worldPosition, int score, Color color)
    {
        var textObj = new GameObject("ScorePopup");
        textObj.transform.SetParent(_worldCanvas.transform, false);
        textObj.transform.position = worldPosition;

        var tmp = textObj.AddComponent<TextMeshPro>();
        tmp.text = "+" + score;
        tmp.fontSize = 8f;
        tmp.color = color;
        tmp.alignment = TextAlignmentOptions.Center;
        tmp.sortingOrder = 101;

        float duration = 0.8f;
        float elapsed = 0f;
        Vector3 startPos = worldPosition;
        float floatDistance = 1f;

        // Pulse scale initial
        textObj.transform.localScale = Vector3.one * 100f;

        while (elapsed < duration)
        {
            elapsed += Time.deltaTime;
            float t = Mathf.Clamp01(elapsed / duration);

            // Monte
            float easedT = 1f - (1f - t) * (1f - t);
            textObj.transform.position = startPos + Vector3.up * floatDistance * easedT;

            // Scale : pulse puis retour
            float scale;
            if (t < 0.15f)
                scale = Mathf.Lerp(0.5f, 1.3f, t / 0.15f);
            else if (t < 0.3f)
                scale = Mathf.Lerp(1.3f, 1f, (t - 0.15f) / 0.15f);
            else
                scale = 1f;
            textObj.transform.localScale = Vector3.one * scale * 100f;

            // Fade out dans le dernier tiers
            if (t > 0.6f)
            {
                float fadeT = (t - 0.6f) / 0.4f;
                Color c = tmp.color;
                c.a = 1f - fadeT;
                tmp.color = c;
            }

            yield return null;
        }

        Object.Destroy(textObj);
    }
}

public class FloatingScoreRunner : MonoBehaviour { }
