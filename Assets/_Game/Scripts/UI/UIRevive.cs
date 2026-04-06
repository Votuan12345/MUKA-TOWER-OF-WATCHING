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
    [SerializeField] private Button nextCheckPointButton;
    [SerializeField] private RectTransform content;
    [SerializeField] private GameObject tutorial;
    
    private void Awake()
    {
        reviveButton.onClick.AddListener(() =>
        {
            DataManager.Ins.DecreasePlayerHealth(1);
            CloseDirectly();
            GameManager.Ins.SetCharacterRevive(true);
            CustomManagerAds.Ins?.OpenInter("ReviveSpecial");

            if (DataManager.Ins != null && !DataManager.Ins.GetTutTeleport())
            {
                DataManager.Ins.SetTutTeleport();
            }
            
            if(tutorial.activeSelf) tutorial.SetActive(false);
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

        nextCheckPointButton.onClick.AddListener(() =>
            {
                FirebaseAnalytics.LogEvent("BTN_REWARD_NEXT_CHECKPOINT");
                
                ManagerAds.ins.ShowRewarded((x) =>
                {
                    GameManager.Ins.SetCharacterNextCheckPoint();
                    CloseDirectly();
                }, "NextCheckPoint");
            }
        );
    }

    public override void Open()
    {
        base.Open();
        Time.timeScale = 0;
        transform.SetAsLastSibling();
        
        GameManager.Ins.AddDeadCountInCheckPoint();

        if (GameManager.Ins.CurrentDeadCountInCheckPoint > 3)
        {
            //GameManager.Ins.ResetDeadCountInCheckPoint();
            reviveButton.gameObject.SetActive(false);
            noThanksButton.gameObject.SetActive(true);
            nextCheckPointButton.gameObject.SetActive(true);
        }
        else
        {
            bool canRevive = DataManager.Ins.GetCurrentHealth() > 0;
            nextCheckPointButton.gameObject.SetActive(false);
            reviveButton.gameObject.SetActive(canRevive);
            noThanksButton.gameObject.SetActive(!canRevive);

            if (canRevive)
            {
                if (!DataManager.Ins.GetTutTeleport())
                {
                    tutorial.SetActive(true);
                }
            }
        }
        
        PopupAnimationUtility.ShowWithMultipleEffects(content, new []{(PopupAnimationType.ScaleFrom08, PopupAnimConfig.Default), new (PopupAnimationType.Fade, PopupAnimConfig.Default)});
        AudioManager.Ins.Play("CheckPoint");
    }
    public override void CloseDirectly()
    {
        base.CloseDirectly();
        Time.timeScale = 1;
    }
}