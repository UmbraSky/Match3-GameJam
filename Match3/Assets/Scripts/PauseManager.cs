using DG.Tweening;
using UnityEngine;
using UnityEngine.SceneManagement;

public class PauseManager : MonoBehaviour
{
    public GameObject pauseMenu;
    private CanvasGroup canvasGroup;
    public GameObject optionsPanel;

    private bool isPaused = false;
    private Tween fadeTween;

    private void Awake()
    {
        canvasGroup = pauseMenu.GetComponent<CanvasGroup>();

        pauseMenu.SetActive(false);
        canvasGroup.alpha = 0f; // 🔥 ensure correct start
    }

    private void Update()
    {
        if (Input.GetKeyDown(KeyCode.Escape))
        {
            TogglePause();
        }
    }

    public void TogglePause()
    {
        isPaused = !isPaused;

        if (isPaused)
        {
            pauseMenu.SetActive(true);
            canvasGroup.alpha = 0f;
            canvasGroup.DOFade(1f, 0.2f).SetUpdate(true);

            Time.timeScale = 0f;
        }
        else
        {
            canvasGroup.DOFade(0f, 0.2f)
                .SetUpdate(true)
                .OnComplete(() =>
                {
                    pauseMenu.SetActive(false);
                });

            Time.timeScale = 1f;
        }
    }
    public void OpenOptions()
    {
        pauseMenu.SetActive(false);
        optionsPanel.SetActive(true);
    }

    public void CloseOptions()
    {
        optionsPanel.SetActive(false);
        pauseMenu.SetActive(true);
    }

    public void LoadMainMenu()
    {
        Time.timeScale = 1f;
        HighScoreManager.Instance.AddScore(NameInput.PlayerName, ScoreCounter.Instance.Score);
        SceneManager.LoadScene("MainMenu");
    }
}