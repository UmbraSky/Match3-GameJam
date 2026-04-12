using UnityEngine;
using UnityEngine.UI;

public class EmotionBalanceUI : MonoBehaviour
{
    public EmotionType type;
    public Slider slider;

    private void Update()
    {
        if (EmotionBalanceManager.Instance == null) return;

        float value = EmotionBalanceManager.Instance.GetBalance(type);

        slider.value = value;

        HandleDangerVisuals(value);
    }

    private void HandleDangerVisuals(float value)
    {
        var fill = slider.fillRect.GetComponent<Image>();

        if (value < 0.2f || value > 0.8f)
        {
            fill.transform.localScale = Vector3.one * (1.1f + Mathf.Sin(Time.time * 6f) * 0.05f);
        }
        else
        {
            fill.transform.localScale = Vector3.one;        
        }
    }
}