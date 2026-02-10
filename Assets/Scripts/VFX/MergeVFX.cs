using UnityEngine;

/// <summary>
/// Effet de particules pour la fusion de fruits (cree par code, pas de prefab)
/// </summary>
public static class MergeVFX
{
    public static void PlayMergeBurst(Vector3 position, Color color, float size)
    {
        GameObject vfxObj = new GameObject("MergeVFX");
        vfxObj.transform.position = position;

        ParticleSystem ps = vfxObj.AddComponent<ParticleSystem>();

        var main = ps.main;
        main.startLifetime = 0.4f;
        main.startSpeed = size * 3f;
        main.startSize = size * 0.15f;
        main.startColor = color;
        main.maxParticles = 12;
        main.loop = false;
        main.duration = 0.1f;
        main.playOnAwake = false;
        main.gravityModifier = 0.5f;
        main.simulationSpace = ParticleSystemSimulationSpace.World;

        var emission = ps.emission;
        emission.rateOverTime = 0;
        emission.SetBursts(new ParticleSystem.Burst[]
        {
            new ParticleSystem.Burst(0f, 12)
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

        var renderer = ps.GetComponent<ParticleSystemRenderer>();
        renderer.renderMode = ParticleSystemRenderMode.Billboard;
        renderer.material = new Material(Shader.Find("Sprites/Default"));
        renderer.material.color = color;

        ps.Play();

        Object.Destroy(vfxObj, main.startLifetime.constant + 0.1f);
    }
}
