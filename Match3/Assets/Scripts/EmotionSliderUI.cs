using UnityEngine;
using UnityEngine.UI;

public class EmotionSliderUI : MonoBehaviour
{
    public EmotionType type;
    public Slider slider;

    private float current;

    private void Update()
    {
        float target = EmotionManager.Instance.GetProgress(type);

        current = Mathf.Lerp(current, target, Time.deltaTime * 10f);
        slider.value = current;

        HandlePulse();
    }

    private void HandlePulse()
    {
        if (current >= 0.9f)
        {
            float pulse = 1f + Mathf.Sin(Time.time * 12f) * 0.05f;
            transform.localScale = Vector3.one * pulse;
        }
        else
        {
            transform.localScale = Vector3.one;
        }
    }
}