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
        Screen.fullScreen = isFullscreen;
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