using System;
using System.Collections;
using System.Collections.Generic;
using Firebase.Analytics;
using UnityEngine;
using UnityEngine.UI;

public class UIRevive : UICanvas
{
    [SerializeField] private Button reviveButton;
    [SerializeField] private Button noThanksButton;
    [SerializeField] private Button rewardButton;
    [SerializeField] private RectTransform content;
    private void Awake()
    {
        reviveButton.onClick.AddListener(() =>
        {
            DataManager.Ins.DecreasePlayerHealth(1);
            CloseDirectly();
            GameManager.Ins.SetCharacterRevive(true);
            CustomManagerAds.Ins?.OpenInter("ReviveSpecial");
            
        });
        noThanksButton.onClick.AddListener(() =>
        {
            Debug.Log("Nothanks, Show Ads");
            CloseDirectly();
            GameManager.Ins.SetCharacterRevive(false);
            CharacterDeathCamera.Ins.OnCharacterDeath();
            CustomManagerAds.Ins?.OpenInter("NoThanks");
        });
        rewardButton.onClick.AddListener(() =>
        {
            FirebaseAnalytics.LogEvent("BTN_REWARD_REVIVE");
            
           ManagerAds.ins.ShowRewarded((x) =>
            {
                GameManager.Ins.SetCharacterRevive(true);
                CloseDirectly();
            }, "Revive");
        });

    }

    public override void Open()
    {
        base.Open();
        Time.timeScale = 0;
        transform.SetAsLastSibling();
        bool canRevive = DataManager.Ins.GetCurrentHealth() > 0;
        reviveButton.gameObject.SetActive(canRevive);
        noThanksButton.gameObject.SetActive(!canRevive);
        PopupAnimationUtility.ShowWithMultipleEffects(content, new []{(PopupAnimationType.ScaleFrom08, PopupAnimConfig.Default), new (PopupAnimationType.Fade, PopupAnimConfig.Default)});
        AudioManager.Ins.Play("CheckPoint");
    }
    public override void CloseDirectly()
    {
        base.CloseDirectly();
        Time.timeScale = 1;
    }
}