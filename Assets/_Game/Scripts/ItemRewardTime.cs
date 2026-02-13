using System;
using NHT;
using TMPro;
using UnityEngine;
using System.Collections;

public class ItemRewardTime : MonoBehaviour
{
    [SerializeField] private RewardSO rewardSO;
    [SerializeField] private TMP_Text timerText;
    [SerializeField] private GameObject rewardVisual;
    [SerializeField] private float cooldownTime = 300;
    
    private float remainingTime = 0f;
    private bool isRewardReady = false;
    private string SaveKey => $"RewardTimer_{rewardSO.rewardName}";

    private void Awake()
    {
        LoadProgress();
        
        if (rewardVisual != null)
            rewardVisual.SetActive(isRewardReady);
        WorldCameraFollowManager.Ins.Register(timerText.transform.parent);
    }

    private void Start()
    {
        StartCoroutine(CountdownCoroutine());
    }

    private void OnTriggerEnter(Collider other)
    {
        if (!other.TryGetComponent(out NHTCharacterController controller))
            return;

        if (isRewardReady)
        {
            GrantReward();
        }
    }

    private void GrantReward()
    {
        rewardSO.Grant();
        AudioManager.Ins.Play("EndReward");
        remainingTime = cooldownTime;
        isRewardReady = false;
        
        if (rewardVisual != null)
            rewardVisual.SetActive(false);
        
        SaveProgress();
    }

    private IEnumerator CountdownCoroutine()
    {
        while (true)
        {
            if (!isRewardReady && remainingTime > 0)
            {
                remainingTime -= Time.deltaTime;
                
                if (remainingTime <= 0)
                {
                    remainingTime = 0;
                    isRewardReady = true;
                    
                    if (rewardVisual != null)
                        rewardVisual.SetActive(true);
                    
                    SaveProgress();
                }
                
                UpdateTimerText();
            }
            else if (isRewardReady)
            {
                UpdateTimerText();
            }
            
            yield return null;
        }
    }

    private void LoadProgress()
    {
        remainingTime = DataManager.Ins.GetTimeRemaining(cooldownTime, SaveKey);
        isRewardReady = remainingTime <= 0;
    }

    private void SaveProgress()
    {
        DataManager.Ins.SetTimeRemaining(remainingTime, SaveKey);
    }

    private void UpdateTimerText()
    {
        if (timerText == null) return;

        if (isRewardReady)
        {
            timerText.text = "READY!";
        }
        else
        {
            int hours = Mathf.FloorToInt(remainingTime / 3600);
            int minutes = Mathf.FloorToInt((remainingTime % 3600) / 60);
            int seconds = Mathf.FloorToInt(remainingTime % 60);
            
            // timerText.text = $"{hours:00}:{minutes:00}:{seconds:00}";
            timerText.text = $"{minutes:00}:{seconds:00}";

        }
    }

    private void OnDisable()
    {
        SaveProgress();
    }

    private void OnApplicationPause(bool pauseStatus)
    {
        if (pauseStatus)
        {
            SaveProgress();
        }
    }
}