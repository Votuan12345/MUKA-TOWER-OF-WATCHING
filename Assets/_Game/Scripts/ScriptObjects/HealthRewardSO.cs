using UnityEngine;

[CreateAssetMenu(fileName = "HealthReward", menuName = "Game/Rewards/Health")]
public class HealthRewardSO : RewardSO
{
    public int health = 1;
    public override void Grant()
    {
        DataManager.Ins.AddPlayerHealth(health);
    }
}