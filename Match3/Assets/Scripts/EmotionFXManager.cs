using UnityEngine;
using TMPro;
using UnityEngine.UI;
using System.Collections;
using System.Collections.Generic;
using DG.Tweening;

public class EmotionFXManager : MonoBehaviour
{
    public static EmotionFXManager Instance;

    public Image overlayPanel;
    public TextMeshProUGUI overlayText;

    public Image portraitImage;
    public Sprite neutralPortrait;
    public List<EmotionPortrait> portraits;

    public TextMeshProUGUI swapCounterText;

    private Dictionary<EmotionType, Sprite> portraitLookup;

    private Queue<IEnumerator> fxQueue = new();
    private bool isPlaying = false;
    private Coroutine portraitRoutine;

    private void Awake()
    {
        overlayPanel.gameObject.SetActive(false);

        Color c = overlayPanel.color;
        c.a = 0f;
        overlayPanel.color = c;
        Instance = this;

        portraitLookup = new Dictionary<EmotionType, Sprite>();
        foreach (var p in portraits)
            portraitLookup[p.type] = p.sprite;
    }

    private void Update()
    {
        if (ScoreCounter.Instance == null) return;

        int swaps = ScoreCounter.Instance.RemainingSwaps;

        if (swaps > 0)
        {
            swapCounterText.gameObject.SetActive(true);
            swapCounterText.text = $"x2 Multiplier ({swaps})";
        }
        else
        {
            swapCounterText.gameObject.SetActive(false);
        }
    }

    public void PlayFX(EmotionType type, string text, Color color)
    {
        fxQueue.Enqueue(FXRoutine(type, text, color));

        if (!isPlaying)
            StartCoroutine(ProcessQueue());
    }

    private IEnumerator FXRoutine(EmotionType type, string text, Color color)
    {
        overlayPanel.gameObject.SetActive(true);
        overlayText.gameObject.SetActive(true);

        Color panelColor = color;
        panelColor.a = 0f;
        overlayPanel.color = panelColor;

        overlayText.text = text;

        if (portraitRoutine != null)
            StopCoroutine(portraitRoutine);

        if (portraitLookup.ContainsKey(type))
        {
            portraitImage.sprite = portraitLookup[type];
            portraitRoutine = StartCoroutine(ResetPortraitDelayed(5f));
        }

        yield return overlayPanel
            .DOFade(0.6f, 0.3f)
            .SetUpdate(true)
            .WaitForCompletion();

        overlayText.transform.localScale = Vector3.one;
        overlayText.transform
            .DOScale(1.2f, 0.2f)
            .SetLoops(2, LoopType.Yoyo);

        yield return new WaitForSeconds(1.5f);

        yield return overlayPanel
            .DOFade(0f, 0.3f)
            .SetUpdate(true)
            .WaitForCompletion();

        overlayPanel.gameObject.SetActive(false);
        overlayText.gameObject.SetActive(false);
    }
    private IEnumerator ProcessQueue()
    {
        isPlaying = true;

        while (fxQueue.Count > 0)
        {
            yield return StartCoroutine(fxQueue.Dequeue());
        }

        isPlaying = false;
    }
    private IEnumerator ResetPortraitDelayed(float delay)
    {
        yield return new WaitForSeconds(delay);
        portraitImage.sprite = neutralPortrait;
    }
}

[System.Serializable]
public class EmotionPortrait
{
    public EmotionType type;
    public Sprite sprite;
}