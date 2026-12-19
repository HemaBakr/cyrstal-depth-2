using UnityEngine;

public class AudioManager : MonoBehaviour
{
    public static AudioManager Instance;

    [Header("Volume")]
    [Range(0, 1)] public float musicVolume = 0.35f;
    [Range(0, 1)] public float sfxVolume = 1f;
    [Range(0, 1)] public float footstepVolume = 0.5f;

    [Header("Music")]
    public AudioClip backgroundMusic;
    public AudioClip bossMusic;

    [Header("Player")]
    public AudioClip footsteps;
    public AudioClip jump;
    public AudioClip doubleJump;
    public AudioClip shoot;
    public AudioClip playerHurt;
    public AudioClip playerDeath;

    [Header("Magic")]
    public AudioClip boltHit;

    [Header("Boss")]
    public AudioClip bossIntro;
    public AudioClip bossHurt;
    public AudioClip bossDeath;

    [Header("World and UI")]
    public AudioClip checkpoint;
    public AudioClip pickup;
    public AudioClip buttonClick;
    public AudioClip gameOver;
    public AudioClip win;

    private AudioSource musicSource;
    private AudioSource sfxSource;
    private AudioSource variedSource;
    private AudioSource footstepSource;

    void Awake()
    {
        Instance = this;

        musicSource = CreateSource(true);
        sfxSource = CreateSource(false);
        variedSource = CreateSource(false);
        footstepSource = CreateSource(true);
    }

    void Start()
    {
        footstepSource.clip = footsteps;
        PlayMusic(backgroundMusic);
    }

    void Update()
    {
        musicSource.volume = musicVolume;
        footstepSource.volume = footstepVolume * sfxVolume;

        if (Time.timeScale == 0 && footstepSource.isPlaying)
        {
            footstepSource.Stop();
        }
    }

    AudioSource CreateSource(bool loop)
    {
        AudioSource source = gameObject.AddComponent<AudioSource>();
        source.playOnAwake = false;
        source.loop = loop;
        return source;
    }

    void PlayMusic(AudioClip clip)
    {
        if (clip == null) return;
        if (musicSource.clip == clip && musicSource.isPlaying) return;

        musicSource.clip = clip;
        musicSource.Play();
    }

    void Play(AudioClip clip, float volume, bool varied)
    {
        if (clip == null) return;

        if (varied)
        {
            variedSource.pitch = Random.Range(0.93f, 1.07f);
            variedSource.PlayOneShot(clip, volume * sfxVolume);
        }
        else
        {
            sfxSource.PlayOneShot(clip, volume * sfxVolume);
        }
    }

    void SetFootstepsInternal(bool walking)
    {
        if (footsteps == null) return;

        bool shouldPlay = walking && Time.timeScale > 0;

        if (shouldPlay && !footstepSource.isPlaying)
        {
            footstepSource.Play();
        }
        else if (!shouldPlay && footstepSource.isPlaying)
        {
            footstepSource.Stop();
        }
    }

    public static void PlayBossMusic() { if (Instance != null) Instance.PlayMusic(Instance.bossMusic); }
    public static void StopMusic() { if (Instance != null) Instance.musicSource.Stop(); }
    public static void SetFootsteps(bool walking) { if (Instance != null) Instance.SetFootstepsInternal(walking); }

    public static void PlayJump() { if (Instance != null) Instance.Play(Instance.jump, 0.7f, false); }
    public static void PlayDoubleJump() { if (Instance != null) Instance.Play(Instance.doubleJump, 0.8f, false); }
    public static void PlayShoot() { if (Instance != null) Instance.Play(Instance.shoot, 0.6f, true); }
    public static void PlayPlayerHurt() { if (Instance != null) Instance.Play(Instance.playerHurt, 0.9f, true); }
    public static void PlayPlayerDeath() { if (Instance != null) Instance.Play(Instance.playerDeath, 1f, false); }
    public static void PlayBoltHit() { if (Instance != null) Instance.Play(Instance.boltHit, 0.8f, true); }
    public static void PlayBossIntro() { if (Instance != null) Instance.Play(Instance.bossIntro, 1f, false); }
    public static void PlayBossHurt() { if (Instance != null) Instance.Play(Instance.bossHurt, 0.8f, true); }
    public static void PlayBossDeath() { if (Instance != null) Instance.Play(Instance.bossDeath, 1f, false); }
    public static void PlayCheckpoint() { if (Instance != null) Instance.Play(Instance.checkpoint, 0.8f, false); }
    public static void PlayPickup() { if (Instance != null) Instance.Play(Instance.pickup, 0.9f, false); }
    public static void PlayButtonClick() { if (Instance != null) Instance.Play(Instance.buttonClick, 0.7f, false); }
    public static void PlayGameOver() { if (Instance != null) Instance.Play(Instance.gameOver, 1f, false); }
    public static void PlayWin() { if (Instance != null) Instance.Play(Instance.win, 1f, false); }
}