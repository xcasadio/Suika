using UnityEngine;

/// <summary>
/// Gestionnaire audio global. Se cree automatiquement, persiste entre les scenes.
/// </summary>
public class AudioManager : MonoBehaviour
{
    public static AudioManager Instance { get; private set; }

    [Header("Volume")]
    [SerializeField] private float _musicVolume = 0.25f;
    [SerializeField] private float _sfxVolume = 0.7f;

    private AudioSource _musicSource;
    private AudioSource _sfxSource;

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.BeforeSceneLoad)]
    private static void CreateInstance()
    {
        if (Instance != null) return;
        var go = new GameObject("AudioManager");
        go.AddComponent<AudioManager>();
    }

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }
        Instance = this;
        DontDestroyOnLoad(gameObject);

        _musicSource = gameObject.AddComponent<AudioSource>();
        _musicSource.loop = true;
        _musicSource.volume = _musicVolume;
        _musicSource.playOnAwake = false;

        _sfxSource = gameObject.AddComponent<AudioSource>();
        _sfxSource.loop = false;
        _sfxSource.volume = _sfxVolume;
        _sfxSource.playOnAwake = false;
    }

    private void Start()
    {
        PlayMusic(ProceduralAudio.CreateBackgroundLoop());
    }

    public void PlaySFX(AudioClip clip, float volumeScale = 1f)
    {
        if (clip != null && _sfxSource != null)
            _sfxSource.PlayOneShot(clip, volumeScale);
    }

    public void PlayMusic(AudioClip clip)
    {
        if (_musicSource == null) return;
        if (_musicSource.clip == clip && _musicSource.isPlaying) return;
        _musicSource.clip = clip;
        _musicSource.Play();
    }

    public void StopMusic()
    {
        if (_musicSource != null) _musicSource.Stop();
    }

    public void SetMusicVolume(float vol)
    {
        _musicVolume = vol;
        if (_musicSource != null) _musicSource.volume = vol;
    }

    public void SetSFXVolume(float vol)
    {
        _sfxVolume = vol;
        if (_sfxSource != null) _sfxSource.volume = vol;
    }
}
