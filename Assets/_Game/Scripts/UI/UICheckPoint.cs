using DG.Tweening;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class UICheckPoint : UICanvas
{
    // [SerializeField] private Button continueBtn;
    [SerializeField] private RectTransform content;
    [SerializeField] private TMP_Text text;
    [SerializeField] private float timeShowAds = 3;
    
    private Tween counterTween;
    private float currentTime;

    private void Awake()
    {
        // continueBtn.onClick.AddListener(() =>
        // {
        //     OnContinueClicked();
        // });
    }

    public override void Open()
    {
        base.Open();
        //Time.timeScale = 0;
        transform.SetAsLastSibling();
        
        PopupAnimationUtility.ShowWithMultipleEffects(
            content, 
            new []
            {
                (PopupAnimationType.ScaleFrom08, PopupAnimConfig.Default), 
                (PopupAnimationType.Fade, PopupAnimConfig.Default)
            }
        );
        
        AudioManager.Ins.Play("CheckPoint");

        currentTime = timeShowAds;
        
        counterTween?.Kill();
        counterTween = DOVirtual.Float(timeShowAds, 0, timeShowAds, (value) =>
        {
            currentTime = value;
            text.text = Mathf.CeilToInt(value).ToString();
        })
        .SetUpdate(true) 
        .OnComplete(() =>
        {
            ShowAdsAndClose();
        });
    }

    private void OnContinueClicked()
    {
        counterTween?.Kill();
        
        ShowAdsAndClose();
    }

    private void ShowAdsAndClose()
    {
        CustomManagerAds.Ins.OpenInter("Checkpoint");
        CloseDirectly();
    }

    public override void CloseDirectly()
    {
        counterTween?.Kill();
        counterTween = null;
        base.CloseDirectly();
        Time.timeScale = 1;
    }

    private void OnDestroy()
    {
        counterTween?.Kill();
    }
}