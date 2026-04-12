using TMPro;
using UnityEngine;

public sealed class ScoreCounter : MonoBehaviour
{
    public static ScoreCounter Instance { get; private set; }

    private int _score;
    private float _multiplier = 1f;
    private int _swapCounter = 0;
    public int RemainingSwaps => _swapCounter;

    public int Score
    {
        get => _score;
        set
        {
            _score = value;
            scoreText.SetText($"Score = {_score}");
        }
    }

    [SerializeField] private TextMeshProUGUI scoreText;

    void Awake() => Instance = this;

    public void AddScore(int value)
    {
        Score += Mathf.RoundToInt(value * _multiplier);
    }

    public void EnableMultiplierForSwaps(float value, int swaps)
    {
        _multiplier = value;
        _swapCounter = swaps;
    }

    public void OnSwapPerformed()
    {
        if (_swapCounter <= 0) return;

        _swapCounter--;

        if (_swapCounter <= 0)
        {
            _swapCounter = 0;
            _multiplier = 1f;
        }
    }
}