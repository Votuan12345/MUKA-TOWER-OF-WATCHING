using UnityEngine;

[CreateAssetMenu(fileName = "GemReward", menuName = "Game/Rewards/Gem")]
public class GemRewardSO : RewardSO
{
    public int amount;
    
    public override void Grant()
    {
        // DataManager.Ins.AddGems(amount);
        Debug.Log($"Granted {amount} gems!");
    }
}