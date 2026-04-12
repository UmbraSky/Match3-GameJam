using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;
using DG.Tweening;

public class ButtonHoverEffect : MonoBehaviour, IPointerEnterHandler, IPointerExitHandler
{
    public float scaleUp = 1.1f;
    public float duration = 0.15f;

    private Vector3 originalScale;
    private Outline outline;

    private Tween currentTween;

    private void Awake()
    {
        originalScale = transform.localScale;
        outline = GetComponent<Outline>();

        if (outline != null)
            outline.enabled = false;
    }

    private void OnEnable()
    {
        transform.localScale = originalScale;

        if (outline != null)
            outline.enabled = false;
    }

    public void OnPointerEnter(PointerEventData eventData)
    {
        currentTween?.Kill();

        currentTween = transform
            .DOScale(originalScale * scaleUp, duration)
            .SetEase(Ease.OutQuad);

        if (outline != null)
            outline.enabled = true;
    }

    public void OnPointerExit(PointerEventData eventData)
    {
        currentTween?.Kill();

        currentTween = transform
            .DOScale(originalScale, duration)
            .SetEase(Ease.OutQuad);

        if (outline != null)
            outline.enabled = false;
    }
}