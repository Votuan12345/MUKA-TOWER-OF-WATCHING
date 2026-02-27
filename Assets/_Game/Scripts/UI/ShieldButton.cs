using System;
using System.Collections;
using System.Collections.Generic;
using DG.Tweening;
using UnityEngine;
using UnityEngine.UI;

public class ShieldButton : MonoBehaviour
{
    [SerializeField] private Button btn;
    [SerializeField] private Image fadeImg;
    [SerializeField] private float duration = 10f;
    
    private bool isShielded = false;
    
    private void Start()
    {
        btn.onClick.AddListener(OnClick);
    }

    private void OnClick()
    {
        if (isShielded) return;
        
        ManagerAds.ins.ShowRewarded((x) =>
        {
            CountDown();
        });
    }

    private void CountDown()
    {
        isShielded = true;
        btn.interactable = false;
        
        fadeImg.fillAmount = 1f;
        fadeImg.gameObject.SetActive(true);
        GameManager.Ins.SetCharecterInvincible(duration);
        
        fadeImg.DOFillAmount(0f, duration).OnComplete(() =>
        {
            btn.interactable = true;
            fadeImg.gameObject.SetActive(false);
            isShielded = false;
        });
    }
}
