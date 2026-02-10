using System.Collections;
using UnityEngine;

/// <summary>
/// Effet de tremblement de camera sur fusion de fruits.
/// Intensite proportionnelle a la taille du fruit.
/// </summary>
public class ScreenShakeRunner : MonoBehaviour { }

public static class ScreenShake
{
    private static Coroutine _shakeCoroutine;
    private static MonoBehaviour _runner;

    public static void Shake(float intensity, float duration = 0.15f)
    {
        // Seuil minimum : pas de shake pour les petits fruits
        if (intensity < 0.01f) return;

        Camera cam = Camera.main;
        if (cam == null) return;

        if (_runner == null)
        {
            _runner = cam.GetComponent<ScreenShakeRunner>();
            if (_runner == null)
                _runner = cam.gameObject.AddComponent<ScreenShakeRunner>();
        }

        if (_shakeCoroutine != null)
            _runner.StopCoroutine(_shakeCoroutine);

        _shakeCoroutine = _runner.StartCoroutine(
            ShakeCoroutine(cam.transform, intensity, duration));
    }

    private static IEnumerator ShakeCoroutine(Transform camTransform, float intensity, float duration)
    {
        Vector3 originalPos = camTransform.localPosition;
        float elapsed = 0f;

        while (elapsed < duration)
        {
            elapsed += Time.deltaTime;
            float decay = 1f - (elapsed / duration);
            float x = Random.Range(-1f, 1f) * intensity * decay;
            float y = Random.Range(-1f, 1f) * intensity * decay;
            camTransform.localPosition = originalPos + new Vector3(x, y, 0f);
            yield return null;
        }

        camTransform.localPosition = originalPos;
        _shakeCoroutine = null;
    }
}
