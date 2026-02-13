using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(fileName = "LuckyBlock", menuName = "Game/Item/LuckBlock")]
public class LuckyBlockData : ItemData
{
 
    public List<LuckyBlockType> luckyBlocks;
    [Header("VFX/SFX")]
    public string extendSound;

    public List<LuckyBlockType> CheckLuckyBlock()
    {
        var cached = new List<LuckyBlockType>();
        foreach (var luckyBlock in luckyBlocks)
        {
            if (luckyBlock.unlockedByDefault || luckyBlock.unlockRebirthLevel <= DataManager.Ins.GetCurrentRebirth())
            {
                cached.Add(luckyBlock);
            }
        }
        return cached;
    }
}
[System.Serializable]
public class LuckyBlockType
{
    public string name;
    public Sprite icon;
    public string info;
    [Header("Unlock Settings")]
    public bool unlockedByDefault;
    public int unlockRebirthLevel;
    [Header("Weapon Stats")]
    public List<RewardSO> rewards = new List<RewardSO>();
}