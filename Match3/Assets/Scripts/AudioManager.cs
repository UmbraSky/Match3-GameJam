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

    private void OnSceneLoaded(Scene scene, LoadSceneMode mode)
    {
        DOTween.KillAll();
    }
}