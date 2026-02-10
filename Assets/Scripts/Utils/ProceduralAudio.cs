using UnityEngine;

/// <summary>
/// Genere des AudioClips proceduraux. Pas de fichiers audio necessaires.
/// </summary>
public static class ProceduralAudio
{
    private const int SAMPLE_RATE = 44100;

    // Cache des clips pour eviter de les recreer a chaque appel
    private static AudioClip _dropSound;
    private static AudioClip _gameOverSound;
    private static AudioClip _highscoreSound;
    private static AudioClip _backgroundLoop;
    private static AudioClip _uiClickSound;

    /// <summary>
    /// Son "pop" court pour le drop de fruit
    /// </summary>
    public static AudioClip CreateDropSound()
    {
        if (_dropSound != null) return _dropSound;

        float duration = 0.08f;
        int sampleCount = Mathf.CeilToInt(duration * SAMPLE_RATE);
        float[] samples = new float[sampleCount];

        for (int i = 0; i < sampleCount; i++)
        {
            float t = (float)i / SAMPLE_RATE;
            float env = Mathf.Exp(-40f * t);
            // Sine avec un leger glissando descendant
            float freq = Mathf.Lerp(600f, 300f, t / duration);
            samples[i] = Mathf.Sin(2f * Mathf.PI * freq * t) * env * 0.5f;
        }

        _dropSound = AudioClip.Create("DropSound", sampleCount, 1, SAMPLE_RATE, false);
        _dropSound.SetData(samples, 0);
        return _dropSound;
    }

    /// <summary>
    /// Son "ding" pour la fusion. Pitch proportionnel a la taille du fruit.
    /// </summary>
    public static AudioClip CreateMergeSound(float fruitSize)
    {
        // Pas de cache car le pitch varie
        float duration = 0.2f;
        int sampleCount = Mathf.CeilToInt(duration * SAMPLE_RATE);
        float[] samples = new float[sampleCount];

        // Plus le fruit est gros, plus le son est grave et riche
        float baseFreq = Mathf.Lerp(800f, 350f, Mathf.Clamp01(fruitSize / 2f));
        float harmonic = baseFreq * 1.5f; // Quinte

        for (int i = 0; i < sampleCount; i++)
        {
            float t = (float)i / SAMPLE_RATE;
            float env = Mathf.Exp(-12f * t);

            float s = Mathf.Sin(2f * Mathf.PI * baseFreq * t) * 0.5f
                     + Mathf.Sin(2f * Mathf.PI * harmonic * t) * 0.25f
                     + Mathf.Sin(2f * Mathf.PI * baseFreq * 2f * t) * 0.15f;

            samples[i] = s * env * 0.6f;
        }

        AudioClip clip = AudioClip.Create("MergeSound", sampleCount, 1, SAMPLE_RATE, false);
        clip.SetData(samples, 0);
        return clip;
    }

    /// <summary>
    /// Son celebratoire pour nouveau highscore (arpegio ascendant)
    /// </summary>
    public static AudioClip CreateHighscoreSound()
    {
        if (_highscoreSound != null) return _highscoreSound;

        // C5-E5-G5-C6
        float[] notes = { 523.25f, 659.25f, 783.99f, 1046.50f };
        float noteDuration = 0.12f;
        float totalDuration = noteDuration * notes.Length + 0.2f;
        int sampleCount = Mathf.CeilToInt(totalDuration * SAMPLE_RATE);
        float[] samples = new float[sampleCount];

        for (int n = 0; n < notes.Length; n++)
        {
            float noteStart = n * noteDuration;
            int startSample = Mathf.CeilToInt(noteStart * SAMPLE_RATE);

            for (int i = 0; i < Mathf.CeilToInt((noteDuration + 0.15f) * SAMPLE_RATE); i++)
            {
                int idx = startSample + i;
                if (idx >= sampleCount) break;

                float t = (float)i / SAMPLE_RATE;
                float env = Mathf.Exp(-6f * t);
                float s = Mathf.Sin(2f * Mathf.PI * notes[n] * t) * 0.4f
                        + Mathf.Sin(2f * Mathf.PI * notes[n] * 2f * t) * 0.15f;

                samples[idx] += s * env;
            }
        }

        // Clamp
        for (int i = 0; i < sampleCount; i++)
            samples[i] = Mathf.Clamp(samples[i], -1f, 1f);

        _highscoreSound = AudioClip.Create("HighscoreSound", sampleCount, 1, SAMPLE_RATE, false);
        _highscoreSound.SetData(samples, 0);
        return _highscoreSound;
    }

    /// <summary>
    /// Son triste/descendant pour game over
    /// </summary>
    public static AudioClip CreateGameOverSound()
    {
        if (_gameOverSound != null) return _gameOverSound;

        // G4-Eb4-C4
        float[] notes = { 392f, 311.13f, 261.63f };
        float noteDuration = 0.2f;
        float totalDuration = noteDuration * notes.Length + 0.3f;
        int sampleCount = Mathf.CeilToInt(totalDuration * SAMPLE_RATE);
        float[] samples = new float[sampleCount];

        for (int n = 0; n < notes.Length; n++)
        {
            float noteStart = n * noteDuration;
            int startSample = Mathf.CeilToInt(noteStart * SAMPLE_RATE);

            for (int i = 0; i < Mathf.CeilToInt((noteDuration + 0.2f) * SAMPLE_RATE); i++)
            {
                int idx = startSample + i;
                if (idx >= sampleCount) break;

                float t = (float)i / SAMPLE_RATE;
                float env = Mathf.Exp(-4f * t);
                // Onde triangle pour un son plus doux
                float phase = (notes[n] * t) % 1f;
                float tri = 2f * Mathf.Abs(2f * phase - 1f) - 1f;

                samples[idx] += tri * env * 0.35f;
            }
        }

        for (int i = 0; i < sampleCount; i++)
            samples[i] = Mathf.Clamp(samples[i], -1f, 1f);

        _gameOverSound = AudioClip.Create("GameOverSound", sampleCount, 1, SAMPLE_RATE, false);
        _gameOverSound.SetData(samples, 0);
        return _gameOverSound;
    }

    /// <summary>
    /// Boucle musicale minimaliste de fond (progression d'accords douce)
    /// </summary>
    public static AudioClip CreateBackgroundLoop()
    {
        if (_backgroundLoop != null) return _backgroundLoop;

        float bpm = 90f;
        float beatDuration = 60f / bpm;
        int beatsPerBar = 4;
        int bars = 4;
        float totalDuration = bars * beatsPerBar * beatDuration;
        int sampleCount = Mathf.CeilToInt(totalDuration * SAMPLE_RATE);
        float[] samples = new float[sampleCount];

        // Progression : C-Am-F-G (classique et douce)
        float[][] chords = new float[][]
        {
            new float[] { 261.63f, 329.63f, 392.00f }, // C major
            new float[] { 220.00f, 261.63f, 329.63f }, // A minor
            new float[] { 174.61f, 220.00f, 261.63f }, // F major
            new float[] { 196.00f, 246.94f, 293.66f }, // G major
        };

        for (int bar = 0; bar < bars; bar++)
        {
            float barStart = bar * beatsPerBar * beatDuration;
            float barEnd = (bar + 1) * beatsPerBar * beatDuration;
            float[] chord = chords[bar];

            int startIdx = Mathf.CeilToInt(barStart * SAMPLE_RATE);
            int endIdx = Mathf.Min(Mathf.CeilToInt(barEnd * SAMPLE_RATE), sampleCount);

            for (int i = startIdx; i < endIdx; i++)
            {
                float t = (float)i / SAMPLE_RATE;
                float localT = (t - barStart) / (barEnd - barStart);

                // Envelope douce par mesure : fade in + fade out
                float env = Mathf.Sin(localT * Mathf.PI) * 0.12f;

                float s = 0f;
                for (int c = 0; c < chord.Length; c++)
                {
                    // Onde sinusoidale pure (douce)
                    s += Mathf.Sin(2f * Mathf.PI * chord[c] * t);
                    // Sous-octave pour la profondeur
                    s += Mathf.Sin(2f * Mathf.PI * chord[c] * 0.5f * t) * 0.3f;
                }

                samples[i] += s * env / chord.Length;
            }
        }

        // Soft clamp
        for (int i = 0; i < sampleCount; i++)
            samples[i] = Mathf.Clamp(samples[i], -0.8f, 0.8f);

        _backgroundLoop = AudioClip.Create("BackgroundLoop", sampleCount, 1, SAMPLE_RATE, false);
        _backgroundLoop.SetData(samples, 0);
        return _backgroundLoop;
    }

    /// <summary>
    /// Son court "pop" pour clic UI
    /// </summary>
    public static AudioClip CreateUIClickSound()
    {
        if (_uiClickSound != null) return _uiClickSound;

        float duration = 0.05f;
        int sampleCount = Mathf.CeilToInt(duration * SAMPLE_RATE);
        float[] samples = new float[sampleCount];

        for (int i = 0; i < sampleCount; i++)
        {
            float t = (float)i / SAMPLE_RATE;
            float env = Mathf.Exp(-60f * t);
            samples[i] = Mathf.Sin(2f * Mathf.PI * 1200f * t) * env * 0.3f;
        }

        _uiClickSound = AudioClip.Create("UIClick", sampleCount, 1, SAMPLE_RATE, false);
        _uiClickSound.SetData(samples, 0);
        return _uiClickSound;
    }
}
