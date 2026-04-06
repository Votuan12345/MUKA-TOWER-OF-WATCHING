using System;
using System.Collections;
using System.Collections.Generic;
using DG.Tweening;
using Firebase.Analytics;
using UnityEngine;
using UnityEngine.UI;

public class RewardButton : MonoBehaviour
{
    [SerializeField] private Button btn;
    [SerializeField] private Image fadeImg;
    [SerializeField] private float duration = 10f;
    [SerializeField] private RewardType rewardType;
    private bool isRewarded = false;

    public enum RewardType
    {
        Shield,
        Jetpack,
        Gravity
    }
    
    private void Start()
    {
        btn.onClick.AddListener(OnClick);
    }

    private void OnClick()
    {
        if (isRewarded) return;
        
        if (ManagerAds.ins == null)
        {
            CountDown();
        }
        else
        {
            FirebaseAnalytics.LogEvent("BTN_REWARD_" + rewardType.ToString());
            
            ManagerAds.ins.ShowRewarded((x) => { 
                CountDown(); 
            }, rewardType.ToString());
        }
    }

    private void CountDown()
    {
        isRewarded = true;
        btn.interactable = false;

        fadeImg.fillAmount = 1f;
        fadeImg.gameObject.SetActive(true);
        
        switch (rewardType)
        {
            case RewardType.Shield:
                GameManager.Ins.SetCharecterInvincible(duration);
                break;
            case RewardType.Jetpack:
                GameManager.Ins.SetCharacterJetPack(duration);
                break;
            case RewardType.Gravity:
                GameManager.Ins.SetCharacterGravity(duration);
                break;
        }

        fadeImg.DOFillAmount(0f, duration).OnComplete(() =>
        {
            btn.interactable = true;
            fadeImg.gameObject.SetActive(false);
            isRewarded = false;
        });
    }
}