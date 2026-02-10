using UnityEngine;

/// <summary>
/// Courbes d'animation reutilisables pour le polish visuel
/// </summary>
public static class AnimationHelper
{
    // Overshoot a ~1.2x puis retour a 1.0 (merge pop, spawn pop)
    public static readonly AnimationCurve BounceOut = new AnimationCurve(
        new Keyframe(0f, 0f),
        new Keyframe(0.5f, 1.2f),
        new Keyframe(0.75f, 0.95f),
        new Keyframe(1f, 1f)
    );

    // Overshoot leger, plus smooth (spawn au dropper)
    public static readonly AnimationCurve EaseOutBack = new AnimationCurve(
        new Keyframe(0f, 0f),
        new Keyframe(0.6f, 1.1f),
        new Keyframe(1f, 1f)
    );

    // Acceleration vers la cible (shrink de merge)
    public static readonly AnimationCurve EaseInQuad = new AnimationCurve(
        new Keyframe(0f, 0f, 0f, 0f),
        new Keyframe(1f, 1f, 2f, 0f)
    );

    // Pulse 1.0 -> 1.3 -> 1.0 (texte score)
    public static readonly AnimationCurve PulseScale = new AnimationCurve(
        new Keyframe(0f, 1f),
        new Keyframe(0.3f, 1.3f),
        new Keyframe(1f, 1f)
    );

    // Fade out : 1.0 -> 0.0
    public static readonly AnimationCurve FadeOut = new AnimationCurve(
        new Keyframe(0f, 1f),
        new Keyframe(1f, 0f)
    );

    // Float up avec deceleration (popup flottant)
    public static readonly AnimationCurve FloatUp = new AnimationCurve(
        new Keyframe(0f, 0f, 2f, 2f),
        new Keyframe(1f, 1f, 0f, 0f)
    );

    // Deceleration douce pour slide-in UI
    public static readonly AnimationCurve EaseOutCubic = new AnimationCurve(
        new Keyframe(0f, 0f, 3f, 3f),
        new Keyframe(1f, 1f, 0f, 0f)
    );
}
