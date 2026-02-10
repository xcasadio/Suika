using UnityEngine;

/// <summary>
/// Effet de particules pour la fusion de fruits (cree par code, pas de prefab)
/// </summary>
public static class MergeVFX
{
    public static void PlayMergeBurst(Vector3 position, Color color, float size)
    {
        PlayParticleBurst(position, color, size);
        PlayMergeRing(position, color, size);
    }

    private static void PlayParticleBurst(Vector3 position, Color color, float size)
    {
        GameObject vfxObj = new GameObject("MergeVFX");
        vfxObj.transform.position = position;

        ParticleSystem ps = vfxObj.AddComponent<ParticleSystem>();

        int particleCount = 12 + Mathf.RoundToInt(size * 6f);

        var main = ps.main;
        main.startLifetime = 0.5f;
        main.startSpeed = size * 3.5f;
        main.startSize = new ParticleSystem.MinMaxCurve(size * 0.1f, size * 0.2f);
        main.startColor = color;
        main.maxParticles = particleCount;
        main.loop = false;
        main.duration = 0.1f;
        main.playOnAwake = false;
        main.gravityModifier = 0.5f;
        main.simulationSpace = ParticleSystemSimulationSpace.World;

        var emission = ps.emission;
        emission.rateOverTime = 0;
        emission.SetBursts(new ParticleSystem.Burst[]
        {
            new ParticleSystem.Burst(0f, (short)particleCount)
        });

        var shape = ps.shape;
        shape.shapeType = ParticleSystemShapeType.Circle;
        shape.radius = size * 0.3f;

        var sizeOverLifetime = ps.sizeOverLifetime;
        sizeOverLifetime.enabled = true;
        sizeOverLifetime.size = new ParticleSystem.MinMaxCurve(1f,
            new AnimationCurve(
                new Keyframe(0f, 1f),
                new Keyframe(1f, 0f)
            ));

        var colorOverLifetime = ps.colorOverLifetime;
        colorOverLifetime.enabled = true;
        Gradient gradient = new Gradient();
        gradient.SetKeys(
            new GradientColorKey[] {
                new GradientColorKey(color, 0f),
                new GradientColorKey(Color.Lerp(color, Color.white, 0.3f), 0.3f),
                new GradientColorKey(color, 1f)
            },
            new GradientAlphaKey[] {
                new GradientAlphaKey(1f, 0f),
                new GradientAlphaKey(0.8f, 0.5f),
                new GradientAlphaKey(0f, 1f)
            }
        );
        colorOverLifetime.color = gradient;

        var renderer = ps.GetComponent<ParticleSystemRenderer>();
        renderer.renderMode = ParticleSystemRenderMode.Billboard;
        renderer.material = new Material(Shader.Find("Sprites/Default"));
        renderer.material.color = color;

        ps.Play();

        Object.Destroy(vfxObj, main.startLifetime.constant + 0.1f);
    }

    private static void PlayMergeRing(Vector3 position, Color color, float size)
    {
        GameObject ringObj = new GameObject("MergeRing");
        ringObj.transform.position = position;

        ParticleSystem ps = ringObj.AddComponent<ParticleSystem>();

        var main = ps.main;
        main.startLifetime = 0.3f;
        main.startSpeed = 0f;
        main.startSize = size * 0.5f;
        Color ringColor = color;
        ringColor.a = 0.5f;
        main.startColor = ringColor;
        main.maxParticles = 1;
        main.loop = false;
        main.duration = 0.1f;
        main.playOnAwake = false;
        main.simulationSpace = ParticleSystemSimulationSpace.World;

        var emission = ps.emission;
        emission.rateOverTime = 0;
        emission.SetBursts(new ParticleSystem.Burst[]
        {
            new ParticleSystem.Burst(0f, 1)
        });

        var shape = ps.shape;
        shape.enabled = false;

        // Ring s'agrandit
        var sizeOverLifetime = ps.sizeOverLifetime;
        sizeOverLifetime.enabled = true;
        sizeOverLifetime.size = new ParticleSystem.MinMaxCurve(1f,
            new AnimationCurve(
                new Keyframe(0f, 0.5f),
                new Keyframe(0.3f, 3f),
                new Keyframe(1f, 4f)
            ));

        // Fade out
        var colorOverLifetime = ps.colorOverLifetime;
        colorOverLifetime.enabled = true;
        Gradient gradient = new Gradient();
        gradient.SetKeys(
            new GradientColorKey[] {
                new GradientColorKey(Color.Lerp(color, Color.white, 0.5f), 0f),
                new GradientColorKey(color, 1f)
            },
            new GradientAlphaKey[] {
                new GradientAlphaKey(0.6f, 0f),
                new GradientAlphaKey(0f, 1f)
            }
        );
        colorOverLifetime.color = gradient;

        var renderer = ps.GetComponent<ParticleSystemRenderer>();
        renderer.renderMode = ParticleSystemRenderMode.Billboard;
        renderer.material = new Material(Shader.Find("Sprites/Default"));
        renderer.material.color = ringColor;

        ps.Play();

        Object.Destroy(ringObj, 0.5f);
    }
}
