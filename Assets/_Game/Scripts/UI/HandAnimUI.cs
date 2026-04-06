using System;
using System.Collections;
using System.Collections.Generic;
using DG.Tweening;
using UnityEngine;
using UnityEngine.Serialization;

public class HandAnimUI : MonoBehaviour
{
    [SerializeField] private bool moveX = false;
    [SerializeField] private float duration;
    [FormerlySerializedAs("moveY")] [SerializeField] private float moveTarget;
    [SerializeField] private RectTransform rectTransform;
    [SerializeField] private bool isIgnoreTimeScale = false;
    
    private Tween handAnim;
    
    private void OnEnable()
    {
        handAnim?.Kill();

        if (moveX)
        {
            handAnim = rectTransform.DOAnchorPosX(moveTarget, duration)
                .SetEase(Ease.Linear)
                .SetUpdate(isIgnoreTimeScale)
                .SetLoops(-1, LoopType.Yoyo);
        }
        else
        {
            handAnim = rectTransform.DOAnchorPosY(moveTarget, duration)
                .SetEase(Ease.Linear)
                .SetUpdate(isIgnoreTimeScale)
                .SetLoops(-1, LoopType.Yoyo);
        }
    }

    private void OnDisable()
    {
        handAnim?.Kill();
    }
}
