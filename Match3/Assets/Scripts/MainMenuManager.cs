using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class MainMenuManager : MonoBehaviour
{
    public GameObject optionsPanel;
    public Button highScoreButton;
    public Button closeHighScoreButton;

    public HighScoreUI highScoreUI;

    public void OpenHighScores() 
    {
        highScoreUI.Open();
    }
    void Start()
    {
        highScoreButton.onClick.RemoveAllListeners();
        highScoreButton.onClick.AddListener(() => highScoreUI.Open());
        closeHighScoreButton.onClick.RemoveAllListeners();
        closeHighScoreButton.onClick.AddListener(() => highScoreUI.Close());
    }

    public void StartGame()
    {
        SceneManager.LoadScene("GameScene");
    }

    public void OpenOptions()
    {
        optionsPanel.SetActive(true);
    }

    public void CloseOptions()
    {
        optionsPanel.SetActive(false);
    }

    public void QuitGame()
    {
        Application.Quit();

#if UNITY_EDITOR
        UnityEditor.EditorApplication.isPlaying = false;
#endif
    }
}