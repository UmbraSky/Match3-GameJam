using DG.Tweening;
using UnityEngine;


public class bobcharacter : MonoBehaviour
{
    private RectTransform parentRect;

    void Start()
    {
        UnityEngine.UI.Image parentImage = GetComponentInParent<UnityEngine.UI.Image>();
        if (parentImage != null)
        {
            parentRect = parentImage.rectTransform;
            StartFloatingTween();
        }
    }

    void StartFloatingTween()
    {
        parentRect.DOLocalMoveY(parentRect.localPosition.y + 9f, 1f)
        .SetEase(Ease.InOutSine)
        .SetLoops(-1, LoopType.Yoyo);
    }
}
