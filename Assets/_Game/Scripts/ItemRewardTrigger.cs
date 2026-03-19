using System;
using Firebase.Analytics;
using NHT;
using TMPro;
using UnityEngine;

public class ItemRewardTrigger : MonoBehaviour
{
    [SerializeField] private RewardSO rewardSO;
    [SerializeField] private TMP_Text countText;
    [SerializeField] private int requiredCount = 1;
    [SerializeField] private bool isFree = false;
    
    private int currentCount = 0;
    private string SaveKey => $"AD_{rewardSO.rewardName}";

    private void Awake()
    {
        LoadProgress();
        UpdateCountText();
    }

    private void OnTriggerEnter(Collider other)
    {
        if (!other.TryGetComponent(out NHTCharacterController controller))
            return;

        if (isFree)
        {
            GrantReward();
            gameObject.SetActive(false);
        }
        else
        {
            FirebaseAnalytics.LogEvent("BTN_REWARD_TOOL_MAP");
            
            ManagerAds.ins.ShowRewarded((x) =>
            {
                GrantReward();
            }, "Tool");
        }
    }

    private void GrantReward()
    {
        currentCount++;
        
        if (currentCount >= requiredCount)
        {
            rewardSO.Grant();
            AudioManager.Ins.Play("EndReward");
            currentCount = 0;
        }
        
        SaveProgress();
        UpdateCountText();
    }

    private void LoadProgress()
    {
        currentCount = ES3.Load(SaveKey, 0);
    }

    private void SaveProgress()
    {
        ES3.Save(SaveKey, currentCount);
    }

    private void UpdateCountText()
    {
        if(countText != null)
            countText.text = $"{currentCount} / {requiredCount}";
    }
}