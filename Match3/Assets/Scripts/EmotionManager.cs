using System.Collections.Generic;
using UnityEngine;

public class EmotionManager : MonoBehaviour
{
    public static EmotionManager Instance;

    private Dictionary<EmotionType, int> meters = new();
    private Dictionary<EmotionType, int> thresholds = new();

    private void Awake()
    {
        Instance = this;

        foreach (EmotionType e in System.Enum.GetValues(typeof(EmotionType)))
        {
            meters[e] = 0;

            thresholds[e] = e switch
            {
                EmotionType.Anger => 8,
                EmotionType.Joy => 12,
                EmotionType.Fear => 10,
                EmotionType.Sadness => 15,
                EmotionType.Empathy => 30,
                _ => 10
            };
        }
    }

    public void AddCharge(EmotionType type, int amount = 1)
    {
        if (type == EmotionType.Calm) return;
        meters[type] += amount;

        if (meters[type] >= thresholds[type])
        {
            meters[type] = 0;
            Trigger(type);
        }
    }

    public float GetProgress(EmotionType type)
    {
        return (float)meters[type] / thresholds[type];
    }

    private void Trigger(EmotionType type)
    {
        switch (type)
        {
            case EmotionType.Anger:
                Board.Instance.TriggerAnger(Board.Instance.GetRandomTile());
                break;

            case EmotionType.Joy:
                Board.Instance.TriggerJoy(Board.Instance.GetRandomTile());
                break;

            case EmotionType.Fear:
            {
                int amount = Random.Range(3, 8);
                _ = Board.Instance.TriggerFearConversion(amount);
                break;
            }

            case EmotionType.Sadness:
                ScoreCounter.Instance.EnableMultiplierForSwaps(2f, 5);
                break;

            case EmotionType.Empathy:
                Board.Instance.ClearBoard();
                break;
        }
    }
}