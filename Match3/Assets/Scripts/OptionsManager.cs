using UnityEngine;
using UnityEngine.UI;

public class OptionsManager : MonoBehaviour
{
    public Toggle fullscreenToggle;
    public Slider musicSlider;
    public Slider sfxSlider;

    private void Start()
    {
        fullscreenToggle.isOn = Screen.fullScreen;

        musicSlider.value = PlayerPrefs.GetFloat(SaveKeys.MUSIC_VOLUME, 1f);
        sfxSlider.value = PlayerPrefs.GetFloat(SaveKeys.SFX_VOLUME, 1f);
        Debug.Log(fullscreenToggle);
        Debug.Log(musicSlider);
        Debug.Log(sfxSlider);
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
        if (AudioManager.Instance != null){
            AudioManager.Instance.SetMusicVolume(volume);
            PlayerPrefs.SetFloat(SaveKeys.MUSIC_VOLUME, volume);
        }
    }
    public void SetSFXVolume(float volume)
    {
        if (AudioManager.Instance != null){
            AudioManager.Instance.SetSFXVolume(volume);
            PlayerPrefs.SetFloat(SaveKeys.SFX_VOLUME, volume);
        }
    }
}