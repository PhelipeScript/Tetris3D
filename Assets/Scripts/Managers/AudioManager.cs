using System;
using UnityEngine;

[Serializable]
public class Sound
{
    public string name;
    public AudioClip clip;
    [Range(0f, 1f)] public float volume = 1f;
    [Range(0.1f, 0.3f)] public float pitch = 1f;
    public bool loop = false;

    [HideInInspector] public AudioSource source;
}

public class AudioManager : MonoBehaviour
{
    [Header("Music")]
    [SerializeField] private Sound music;

    [Header("Sound Effects")]
    [SerializeField] private Sound[] soundEffects;

    [Header("Settings")]
    [Range(0f, 1f)]
    [SerializeField] private float masterVolume = 1f;
    [Range(0f, 1f)]
    [SerializeField] private float musicVolume = 1f;
    [Range(0f, 1f)]
    [SerializeField] private float sfxVolume = 1f;

    private static AudioManager instance;

    public static AudioManager Instance
    {
        get
        {
            if (instance == null)
                instance = FindFirstObjectByType<AudioManager>();
            return instance;
        }
    }

    private void Awake()
    {
        if (instance != null && instance != this)
        {
            Destroy(gameObject);
            return;
        }

        instance = this;
        DontDestroyOnLoad(gameObject);

        InitializeAudio();
    }

    private void Start()
    {
        PlayMusic();
    }

    /// <summary>
    /// Inicializa todos os AudioSources
    /// </summary>
    private void InitializeAudio()
    {
        if (music != null && music.clip != null)
        {
            music.source = gameObject.AddComponent<AudioSource>();
            music.source.clip = music.clip;
            music.source.volume = music.volume * musicVolume * masterVolume;
            music.source.pitch = music.pitch;
            music.source.loop = true;
            music.source.playOnAwake = false;
            music.source.priority = 0; // Maior prioridade
        }

        // Aguarda um momento antes de criar os SFX
        //System.Threading.Thread.Sleep(10);

        foreach (Sound s in soundEffects)
        {
            if (s != null && s.clip != null)
            {
                s.source = gameObject.AddComponent<AudioSource>();
                s.source.clip = s.clip;
                s.source.volume = s.volume * sfxVolume * masterVolume;
                s.source.pitch = s.pitch;
                s.source.loop = s.loop;
                s.source.playOnAwake = false;
                s.source.priority = 128; // Prioridade média
            }
        }
    }

    /// <summary>
    /// Toca música de fundo
    /// </summary>
    public void PlayMusic()
    {
        if (music.source != null && !music.source.isPlaying)
            music.source.Play();
    }

    /// <summary>
    /// Para música
    /// </summary>
    public void StopMusic()
    {
        if (music.source != null)
            music.source.Stop();
    }

    /// <summary>
    /// Pausa/Despausa música
    /// </summary>
    public void ToggleMusicPause(bool pause)
    {
        if (music.source != null)
            if (pause)
                music.source.Pause();
            else
                music.source.UnPause();
    }

    /// <summary>
    /// Toca um efeito sonoro pelo nome
    /// </summary>
    public void PlaySFX(string soundName)
    {
        Sound s = System.Array.Find(soundEffects, sound => sound.name == soundName);

        if (s == null)
        {
            Debug.LogWarning($"Som '{soundName}' não encontrado!");
            return;
        }

        if (s.source != null)
            s.source.PlayOneShot(s.source.clip);
    }

    /// <summary>
    /// Define volume geral
    /// </summary>
    public void SetMasterVolume(float volume)
    {
        masterVolume = Mathf.Clamp01(volume);
        UpdateAllVolumes();
    }

    /// <summary>
    /// Define volume da música
    /// </summary>
    public void SetMusicVolume(float volume)
    {
        musicVolume = Mathf.Clamp01(volume);
        if (music.source != null)
            music.source.volume = music.volume * musicVolume * masterVolume;
    }

    /// <summary>
    /// Define volume dos efeitos
    /// </summary>
    public void SetSFXVolume(float volume)
    {
        sfxVolume = Mathf.Clamp01(volume);
        UpdateSFXVolumes();
    }

    private void UpdateAllVolumes()
    {
        if (music.source != null)
            music.source.volume = music.volume * musicVolume * masterVolume;
        UpdateSFXVolumes();
    }

    private void UpdateSFXVolumes()
    {
        foreach (Sound s in soundEffects)
            if (s.source != null)
                s.source.volume = s.volume * sfxVolume * masterVolume;
    }
}
