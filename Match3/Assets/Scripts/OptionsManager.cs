using UnityEngine;
using UnityEngine.UI;

public class OptionsManager : MonoBehaviour
{
    public Toggle fullscreenToggle;
    public Slider musicSlider;
    public Slider sfxSlider;

    public AudioSource musicSource;
    private AudioSource sfxSource;

    private void Start()
    {
        fullscreenToggle.isOn = Screen.fullScreen;

        musicSlider.value = musicSource.volume;        
        sfxSource = UIAudioManager.Instance.sfxSource;
        sfxSlider.value = sfxSource.volume;
    }

    public void SetFullscreen(bool isFullscreen)
    {
        if (isFullscreen)
        {
            Resolution maxRes = Screen.resolutions[Screen.resolutions.Length - 1];
            Screen.SetResolution(maxRes.width, maxRes.height, true);
        }
        else
        {
            Screen.SetResolution(1280, 720, false);
        }
    }

    public void SetMusicVolume(float volume)
    {
        musicSource.volume = volume;
    }

    public void SetSFXVolume(float volume)
    {
        Debug.Log("SFX Volume: " + volume);
        sfxSource.volume = volume;
    }
}