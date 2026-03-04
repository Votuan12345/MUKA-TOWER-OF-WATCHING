using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class CustomManagerAds : Singleton<CustomManagerAds>
{
    [SerializeField] private bool offAds = false;
    [SerializeField] private bool offReward = false;
    public bool CanShowAds() => !offAds;
    private bool CanShowReward() => offReward;
    private float lastTimeShowInter = 0f;
    public bool IsInterCooldownOver() => Time.time - lastTimeShowInter >= ManagerAds.ins.timeShowAds;
    private  void Awake()
    {
        var isRemove = PlayerPrefs.GetInt("isRemoveAds", 0);
        if (isRemove == 1)
        {
            offAds = true;
        }
    }
    public void SetRemoveAds()
    {
        offAds = true;
    }
    
    public void OpenBanner()
    {
        if (!ManagerAds.ins) return;
        
        if (CanShowAds() && ManagerAds.ins.isMaketing)
        {
            if(!ManagerAds.ins) return;
            ManagerAds.ins.ShowBannerGame();
            // ManagerAds.ins.;
            Debug.Log("OpenBanner");
        }
        else
        {
            Debug.Log("Ads are off. Skipping Banner.");
        }
    }

    public void HideBanner()
    {
        ManagerAds.ins.HideBannerAd(); 
    }
    public void DestroyBanner()
    {
        // ManagerAds.ins.DestroyBanner();
    }

    public void UpdateMRecPosition()
    {
        if (ManagerAds.ins)
        {
            ManagerAds.ins.ChangeMRrecPosition();
        }
    }
    public void OpenMRec()
    {
        if(!CanShowAds()) return;
        if (!ManagerAds.ins) return;
        if( !ManagerAds.ins.isMaketing) return;
        ManagerAds.ins.ShowMRecAds();
        // HideBanner();
    }

    public void CloseMRec()
    {
        if (!ManagerAds.ins) return;
        ManagerAds.ins.HideMRecAds();
        // OpenBanner();
    }

    public void OpenInter()
    {
        if(!ManagerAds.ins) return;
        if (CanShowAds() && Time.time - lastTimeShowInter < ManagerAds.ins.timeShowAds)
        {
            Debug.Log("CanNotShowInter");
            return;
        }
        Debug.Log("CanShowInter");
        if (CanShowAds())
        {
            if( !ManagerAds.ins.isMaketing) return;
            ManagerAds.ins.ShowInterstitial();
            Debug.Log("Open Inter");
            lastTimeShowInter = Time.time;
        }
        else
        {
            Debug.Log("Ads are off. Skipping Interstitial.");
        }
    }
    
    public void OpenReward(Action callback)
    {
        if (CanShowReward())
        {
            callback.Invoke();
            return;
        }

        // if (!IronSource.Agent.isRewardedVideoAvailable())
        // {
        //     UIManager.Ins.OpenUI<UINoAdsPopup>();
        //     return;
        // }
        //
        ManagerAds.ins?.ShowRewarded((x) => { callback.Invoke(); });
        Debug.Log("Open Rewarded Ad");
    }
}