using UnityEngine;
using System.Collections.Generic;
using System.Collections;
using System.Linq;

public class EmotionBalanceManager : MonoBehaviour
{
    public static EmotionBalanceManager Instance;
    public static bool IsGameOver { get; private set; }
    private Dictionary<EmotionType, float> balances = new();

    [SerializeField] private float minBalance = 0.1f;
    [SerializeField] private float maxBalance = 0.9f;
    [SerializeField] private NameInputUI nameInputUI;
    private bool hasSubmittedName = false;

    private void Awake()
    {
        Instance = this;

        foreach (EmotionType e in System.Enum.GetValues(typeof(EmotionType)))
        {
            if (e == EmotionType.Calm) continue;

            balances[e] = 0.5f;
        }
        foreach (var key in balances.Keys.ToList())
        {
            if (key == EmotionType.Calm) continue;
        }
    }

    private void Start()
    {
        EmotionBalanceManager.ResetGameState();
    }

    // private void Update()
    // {
    //     if (Input.GetKeyDown(KeyCode.A))
    //         ForceLoseHigh(EmotionType.Anger);

    //     if (Input.GetKeyDown(KeyCode.S))
    //         ForceLoseHigh(EmotionType.Joy);

    //     if (Input.GetKeyDown(KeyCode.D))
    //         ForceLoseHigh(EmotionType.Fear);

    //     if (Input.GetKeyDown(KeyCode.F))
    //         ForceLoseHigh(EmotionType.Sadness);

    //     if (Input.GetKeyDown(KeyCode.G))
    //         ForceLoseHigh(EmotionType.Empathy);

    //     if (Input.GetKeyDown(KeyCode.Q))
    //         ForceLoseLow(EmotionType.Anger);

    //     if (Input.GetKeyDown(KeyCode.W))
    //         ForceLoseLow(EmotionType.Joy);

    //     if (Input.GetKeyDown(KeyCode.E))
    //         ForceLoseLow(EmotionType.Fear);

    //     if (Input.GetKeyDown(KeyCode.R))
    //         ForceLoseLow(EmotionType.Sadness);

    //     if (Input.GetKeyDown(KeyCode.T))
    //         ForceLoseLow(EmotionType.Empathy);
    // }

    public float GetBalance(EmotionType type) => balances[type];
    
    public void ApplyBalanceChange(EmotionType mainType, int amount)
    {
        foreach (var key in balances.Keys.ToList())
        {
            if (key == mainType)
            {
                balances[key] += amount * 0.03f;
            }
            else
            {
                balances[key] -= amount * 0.01f;
            }

            balances[key] = Mathf.Clamp01(balances[key]);

            CheckLoseCondition(key);
        }
    }

    private void CheckLoseCondition(EmotionType type)
    {
        if (IsGameOver) return;

        float value = balances[type];

        if (value <= minBalance)
        {
            TriggerGameOver(type, false);
        }
        else if (value >= maxBalance)
        {
            TriggerGameOver(type, true);
        }
    }

    private void TriggerGameOver(EmotionType type, bool tooHigh)
    {
        if (IsGameOver) return;

        IsGameOver = true;
        StartCoroutine(GameOverRoutine(type, tooHigh));
    }

    private IEnumerator GameOverRoutine(EmotionType type, bool tooHigh)
    {
        if (nameInputUI == null)
        {
            Debug.LogError("NameInputUI is not assigned!");
            yield break;
        }

        Time.timeScale = 0f;

        string message = GetFailureText(type, tooHigh);
        Color color = GetEmotionColor(type);

        EmotionFXManager.Instance.PlayFX(type, message, color);

        yield return new WaitForSecondsRealtime(3f);

        if (!IsGameOver) yield break;

        nameInputUI.Open(OnNameEntered);
    }

    private void OnNameEntered(string playerName)
    {
        if (hasSubmittedName) return;
        hasSubmittedName = true;

        Time.timeScale = 1f;

        int finalScore = ScoreCounter.Instance.Score;

        HighScoreManager.Instance.AddScore(playerName, finalScore);

        ResetGameState();

        UnityEngine.SceneManagement.SceneManager.LoadScene("MainMenu");
    }

    private void ForceLoseHigh(EmotionType type)
    {
        balances[type] = 1f;
        TriggerGameOver(type, true);
    }

    private void ForceLoseLow(EmotionType type)
    {
        balances[type] = 0f;
        TriggerGameOver(type, false);
    }

    private string GetFailureText(EmotionType type, bool tooHigh)
    {
        if (tooHigh)
        {
            return type switch
            {
                EmotionType.Anger => "RAGE! Too Much Anger!",
                EmotionType.Joy => "MANIA! Too Much Joy!",
                EmotionType.Fear => "PARANOIA! Too Much Fear!",
                EmotionType.Sadness => "DESPAIR! Too Much Sadness!",
                EmotionType.Empathy => "OVERWHELM! Too Much Empathy!",
                _ => "OVERLOAD!"
            };
        }
        else
        {
            return type switch
            {
                EmotionType.Anger => "NUMB! Too Little Anger!",
                EmotionType.Joy => "EMPTY! Too Little Joy!",
                EmotionType.Fear => "RECKLESS! Too Little Fear!",
                EmotionType.Sadness => "HOLLOW! Too Little Sadness!",
                EmotionType.Empathy => "COLD! Too Little Empathy!",
                _ => "DEPLETED!"
            };
        }
    }

    private Color GetEmotionColor(EmotionType type)
    {
        return type switch
        {
            EmotionType.Anger => Color.red,
            EmotionType.Joy => Color.yellow,
            EmotionType.Fear => Color.black,
            EmotionType.Sadness => Color.blue,
            EmotionType.Empathy => Color.green,
            _ => Color.white
        };
    }
    public static void ResetGameState()
    {
        IsGameOver = false;

        if (Instance != null)
        {
            foreach (var key in Instance.balances.Keys.ToList())
            {
                Instance.balances[key] = 0.5f;
            }
        }
    }
    public void RebalanceToNeutral()
    {
        if (IsGameOver) return;
        StartCoroutine(RebalanceRoutine());
    }
    private IEnumerator RebalanceRoutine()
    {
        float duration = 1.0f;
        float elapsed = 0f;

        Dictionary<EmotionType, float> startValues = new();

        foreach (var key in balances.Keys.ToList())
        {
            startValues[key] = balances[key];
        }

        while (elapsed < duration)
        {
            float t = elapsed / duration;

            foreach (var key in balances.Keys.ToList())
            {
                balances[key] = Mathf.Lerp(startValues[key], 0.5f, t);
            }

            elapsed += Time.unscaledDeltaTime;
            yield return null;
        }

        foreach (var key in balances.Keys.ToList())
        {
            balances[key] = 0.5f;
        }
    }
}