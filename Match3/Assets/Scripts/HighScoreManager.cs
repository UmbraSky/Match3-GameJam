using System.Collections.Generic;
using UnityEngine;
using System.Linq;

public class HighScoreManager : MonoBehaviour
{
    public static HighScoreManager Instance;

    private const string KEY = "high_scores";

    public List<HighScoreEntry> scores = new List<HighScoreEntry>();

    private void Awake()
    {
        if (Instance != null)
        {
            Destroy(gameObject);
            return;
        }

        Instance = this;
        DontDestroyOnLoad(gameObject);
        Load();
    }

    public void AddScore(string name, int score)
    {
        scores.Add(new HighScoreEntry { name = name, score = score });

        scores = scores
            .OrderByDescending(s => s.score)
            .Take(10)
            .ToList();

        Save();
    }

    public void Save()
    {
        string json = JsonUtility.ToJson(new Wrapper(scores));
        PlayerPrefs.SetString(KEY, json);
    }

    public void Load()
    {
        if (!PlayerPrefs.HasKey(KEY))
        {
            scores = new List<HighScoreEntry>();
            return;
        }

        string json = PlayerPrefs.GetString(KEY);
        var wrapper = JsonUtility.FromJson<Wrapper>(json);

        if (wrapper != null && wrapper.scores != null)
            scores = wrapper.scores;
        else
            scores = new List<HighScoreEntry>();
    }

    [System.Serializable]
    private class Wrapper
    {
        public List<HighScoreEntry> scores;

        public Wrapper(List<HighScoreEntry> s)
        {
            scores = s;
        }
    }
}