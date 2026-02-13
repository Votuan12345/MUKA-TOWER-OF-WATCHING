using UnityEngine;

[CreateAssetMenu(fileName = "ItemReward", menuName = "Game/Rewards/Item")]
public class ItemRewardSO : RewardSO
{
    public ItemData itemData;
    public override void Grant()
    {
        ItemManager.Ins?.AddItem(itemData);
        
    }
}