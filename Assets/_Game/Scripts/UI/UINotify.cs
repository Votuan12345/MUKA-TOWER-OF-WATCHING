using DG.Tweening;
using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class UINotify : UICanvas
{
    [SerializeField] TextMeshProUGUI notifyText;
    [SerializeField] RectTransform bgRectTf;
    [SerializeField] RectTransform textRectTf;
    [SerializeField] CanvasGroup canvasGroup;

    [SerializeField] float widthOffset = 50f;
    [SerializeField] float showTime = 1f;
    [SerializeField] float fadeTime = 0.5f;
    [SerializeField] float textMaxWidth = 1000f;
    [SerializeField] float heightOffset = 50f;

    public void AdjustWidthToFitText()
    {
        float preferredWidth = notifyText.preferredWidth;
        float calculatedHeight;

        if (preferredWidth > textMaxWidth)
        {
            // Tính số dòng cần thiết
            float lineCount = Mathf.Ceil(preferredWidth / textMaxWidth);
            calculatedHeight = notifyText.fontSize * lineCount * notifyText.lineSpacing + heightOffset;
            
            notifyText.overflowMode = TextOverflowModes.Overflow;
            textRectTf.SetSizeWithCurrentAnchors(RectTransform.Axis.Horizontal, textMaxWidth);
            preferredWidth = textMaxWidth + widthOffset + 10f;
        }
        else
        {
            calculatedHeight = notifyText.fontSize * notifyText.lineSpacing + heightOffset;
            preferredWidth += widthOffset;
            textRectTf.SetSizeWithCurrentAnchors(RectTransform.Axis.Horizontal, preferredWidth);
        }

        bgRectTf.SetSizeWithCurrentAnchors(RectTransform.Axis.Horizontal, preferredWidth);
        bgRectTf.SetSizeWithCurrentAnchors(RectTransform.Axis.Vertical, calculatedHeight);

    }

    public void Notify(string notify)
    {
        notifyText.text = notify;
        AdjustWidthToFitText();

        canvasGroup.DOKill();
        canvasGroup.DOFade(1f, fadeTime);
        canvasGroup.DOFade(0f, fadeTime).SetDelay(showTime).OnComplete(() =>
        {
            Close(0f);
        });
    }

    public override void Open()
    {
        base.Open();
        transform.SetAsLastSibling();
    }

    public void Notify(string notify, bool value)
    {
        notifyText.text = notify;
        AdjustWidthToFitText();
        canvasGroup.DOKill();
        canvasGroup.DOFade(1f, fadeTime);
    }
}