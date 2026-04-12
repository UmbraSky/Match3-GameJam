using UnityEngine;
using DG.Tweening;
using UnityEngine.SceneManagement;
public class AudioManager : MonoBehaviour
{
    public static AudioManager Instance;

    public AudioSource musicSource;
    public AudioSource sfxSource;

    private void Awake()
    {
        if (Instance != null)
        {
            Destroy(gameObject);
            return;
        }

        Instance = this;
        DontDestroyOnLoad(gameObject);
        EmotionBalanceManager.ResetGameState();
    }

    private void Start()
    {
        DOTween.KillAll();
        float music = PlayerPrefs.GetFloat(SaveKeys.MUSIC_VOLUME, 1f);
        float sfx = PlayerPrefs.GetFloat(SaveKeys.SFX_VOLUME, 1f);

        SetMusicVolume(music);
        SetSFXVolume(sfx);
    }

    public void SetMusicVolume(float v)
    {
        if (musicSource == null) return;
        musicSource.volume = v;
    }

    public void SetSFXVolume(float v)
    {
        if (sfxSource == null) return;
        sfxSource.volume = v;
    }
    
    private void OnEnable()
    {
        SceneManager.sceneLoaded += OnSceneLoaded;
    }

    private void OnDisable()
    {
        SceneManager.sceneLoaded -= OnSceneLoaded;
    }

    public void PlayMusic(AudioClip clip)
    {
        if (musicSource == null || clip == null || musicSource.clip == clip) return;
        
        musicSource.clip = clip;
        musicSource.Play();
    }

    private void OnSceneLoaded(Scene scene, LoadSceneMode mode)
    {
        DOTween.KillAll();

        // Look for a "SceneMusic" component in the new scene
        SceneMusic sceneMusic = FindFirstObjectByType<SceneMusic>();
        if (sceneMusic != null)
        {
            PlayMusic(sceneMusic.musicClip);
        }
    }
}