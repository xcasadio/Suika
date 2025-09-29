using UnityEngine;

public class MergeEffect : MonoBehaviour
{
    [Header("Effect Settings")]
    [SerializeField] private float lifetime = 0.5f;
    [SerializeField] private float scaleSpeed = 2f;
    [SerializeField] private AnimationCurve scaleCurve = AnimationCurve.EaseInOut(0, 0, 1, 1);
    [SerializeField] private Color effectColor = Color.yellow;

    [Header("Visual")]
    [SerializeField] private SpriteRenderer spriteRenderer;
    [SerializeField] private ParticleSystem particleSystem;

    private float elapsedTime = 0f;
    private Vector3 initialScale;

    private void Awake()
    {
        if (spriteRenderer == null)
            spriteRenderer = GetComponent<SpriteRenderer>();

        initialScale = transform.localScale;
    }

    private void Start()
    {
        // Setup sprite renderer if it exists
        if (spriteRenderer != null)
        {
            spriteRenderer.color = effectColor;
        }

        // Play particle system if it exists
        if (particleSystem != null)
        {
            var main = particleSystem.main;
            main.startColor = effectColor;
            particleSystem.Play();
        }
    }

    private void Update()
    {
        elapsedTime += Time.deltaTime;
        float progress = elapsedTime / lifetime;

        // Scale animation
        float scaleMultiplier = scaleCurve.Evaluate(progress) * scaleSpeed;
        transform.localScale = initialScale * scaleMultiplier;

        // Fade out
        if (spriteRenderer != null)
        {
            Color color = spriteRenderer.color;
            color.a = 1f - progress;
            spriteRenderer.color = color;
        }

        // Destroy when lifetime is over
        if (elapsedTime >= lifetime)
        {
            Destroy(gameObject);
        }
    }
}
