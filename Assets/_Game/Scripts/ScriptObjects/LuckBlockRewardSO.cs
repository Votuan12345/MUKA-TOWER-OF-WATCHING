using UnityEngine;

[CreateAssetMenu(fileName = "LuckyBlockReward", menuName = "Game/Rewards/LuckyBlockReward")]
public class LuckBlockRewardSO : RewardSO
{
    public LuckyBlockData itemData;
    public int index;
    public override void Grant()
    {
        UIManager.Ins.GetUI<UIGamePlay>().PlayRandomReward(itemData.luckyBlocks[index].rewards);
        UIManager.Ins.CloseUI<UIDailyGift>();
    }
}