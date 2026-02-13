using UnityEngine;

[CreateAssetMenu(fileName = "VictoryReward", menuName = "Game/Rewards/Victory")]
public class VictoryRewardSO : RewardSO
{
    public int victory = 1;
    public override void Grant()
    {
        DataManager.Ins.AddPlayerVictory(victory);
        AudioManager.Ins.Play("BuyItem");
    }
}