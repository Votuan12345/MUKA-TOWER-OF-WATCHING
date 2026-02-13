using UnityEngine;

[System.Serializable]
public class DailyRewardData
{
    [Header("Display")]
    public string rewardName;
    public Sprite rewardIcon;
    
    [Header("Unlock Requirement")]
    [Tooltip("Số phút online cần thiết để unlock reward này")]
    public float requiredOnlineMinutes = 5f;
    
    [Header("Reward Content")]
    public RewardSO reward;
    
    // Helper property
    public float RequiredSeconds => requiredOnlineMinutes * 60f;
}