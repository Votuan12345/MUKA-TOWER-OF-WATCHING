using System;
using System.Collections;
using System.Collections.Generic;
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
            CustomManagerAds.Ins?.OpenInter();
            
        });
        noThanksButton.onClick.AddListener(() =>
        {
            Debug.Log("Nothanks, Show Ads");
            CloseDirectly();
            GameManager.Ins.SetCharacterRevive(false);
            CharacterDeathCamera.Ins.OnCharacterDeath();
            CustomManagerAds.Ins?.OpenInter();
        });
        rewardButton.onClick.AddListener(() =>
        {
            CustomManagerAds.Ins?.OpenReward(() =>
            {
                GameManager.Ins.SetCharacterRevive(true);
                CloseDirectly();
            });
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