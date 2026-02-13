using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(fileName = "DailyGiftConfig", menuName = "Game/Daily Gift Config")]
public class DailyGiftConfig : ScriptableObject
{
    [Header("Settings")]
    public float cycleResetHours = 24f;
    
    [Header("Rewards")]
    public List<DailyRewardData> rewards;
}
