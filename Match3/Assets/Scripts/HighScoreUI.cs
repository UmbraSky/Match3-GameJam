using UnityEngine;
using TMPro;

public class HighScoreUI : MonoBehaviour
{
    public GameObject panel;
    public TextMeshProUGUI[] scoreTexts;

    public void Open()
    {
        panel.SetActive(true);
        Refresh();
    }

    public void Close()
    {
        panel.SetActive(false);
    }

    private void Refresh()
    {
        if (HighScoreManager.Instance == null)
        {
            Debug.LogError("HighScoreManager missing!");
            return;
        }

        var scores = HighScoreManager.Instance.scores;

        for (int i = 0; i < scoreTexts.Length; i++)
        {
            if (i < scores.Count)
            {
                scoreTexts[i].text =
                    $"{i + 1}. {scores[i].name} - {scores[i].score}";
            }
            else
            {
                scoreTexts[i].text = $"{i + 1}. ---";
            }
        }
    }
}