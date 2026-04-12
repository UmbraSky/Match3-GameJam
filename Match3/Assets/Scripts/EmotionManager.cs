using System.Collections.Generic;
using UnityEngine;
using DG.Tweening;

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
                EmotionType.Calm => 50,
                _ => 10
            };
        }
    }

    public void AddCharge(EmotionType type, int amount = 1)
    {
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

    private async void Trigger(EmotionType type)
    {
        var randtile = Board.Instance.GetRandomTile();

        switch (type)
        {
            case EmotionType.Anger:
                EmotionFXManager.Instance.PlayFX(
                    EmotionType.Anger,
                    "ANGER! Exploded Area!",
                    Color.red
                );
                randtile = Board.Instance.GetRandomTile();
                Board.Instance.ShowExplosionPreview(randtile);
                Board.Instance.TriggerAnger(randtile);
                break;

            case EmotionType.Joy:
                            EmotionFXManager.Instance.PlayFX(
                    EmotionType.Joy,
                    "JOY! Cleared Cross!",
                    Color.yellow
                );
                randtile = Board.Instance.GetRandomTile();
                Board.Instance.ShowCrossPreview(randtile);
                Board.Instance.TriggerJoy(randtile);
                break;

            case EmotionType.Fear:
            {
                int amount = Random.Range(3, 8);
                var tiles = await Board.Instance.TriggerFearConversion(amount);
                EmotionFXManager.Instance.PlayFX(
                    EmotionType.Fear,
                    "FEAR! Anxiety Spreads!",
                    Color.black
                );
                Board.Instance.HighlightTiles(tiles);
                break;
            }

            case EmotionType.Sadness:
                EmotionFXManager.Instance.PlayFX(
                    EmotionType.Sadness,
                    "SADNESS! Drowning in Points!",
                    Color.blue
                );
                ScoreCounter.Instance.EnableMultiplierForSwaps(2f, 5);
                break;

            case EmotionType.Empathy:
                EmotionFXManager.Instance.PlayFX(
                    EmotionType.Empathy,
                    "EMPATHY! Board Cleared!",
                    Color.green
                );
                foreach (var tile in Board.Instance.Tiles)
                {
                    tile.icon.transform
                        .DOScale(1.2f, 0.2f)
                        .SetLoops(2, LoopType.Yoyo);
                }
                Board.Instance.ClearBoard();
                break;
            case EmotionType.Calm:
            {
                EmotionFXManager.Instance.PlayFX(
                    EmotionType.Calm,
                    "CALM! Balanced Emotions!",
                    Color.cyan
                );

                EmotionBalanceManager.Instance.RebalanceToNeutral();
                break;
            }
        }
    }
}