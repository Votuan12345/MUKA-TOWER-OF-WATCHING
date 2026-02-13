using System.Collections.Generic;
using UnityEngine;

public class RebirthManager : Singleton<RebirthManager>
{
    [SerializeField] private List<SORebirthLevelData> rebirthLevelDatas;
    [SerializeField] private LuckyBlockData luckyBlockData;

    private void Awake()
    {
        UpdateLuckyBlockCooldown();
    }

    public SORebirthLevelData GetCurrentRebirthData()
    {
        int currentLevel = DataManager.Ins.GetCurrentRebirth();
        return currentLevel < rebirthLevelDatas.Count ? rebirthLevelDatas[currentLevel] : null;
    }

    public SORebirthLevelData GetNextRebirthLevel()
    {
        int nextLevel = DataManager.Ins.GetCurrentRebirth() + 1;
        return nextLevel < rebirthLevelDatas.Count ? rebirthLevelDatas[nextLevel] : null;
    }

    public bool CheckRebirthConditions()
    {
        var nextRebirth = GetNextRebirthLevel();
        if (nextRebirth == null) return false;

        if (DataManager.Ins.GetCurrentVictory() < nextRebirth.requiredWin)
            return false;

        var ownedItems = ItemManager.Ins.GetOwnedItems();
        foreach (var required in nextRebirth.rebirthItemRequireds)
        {
            if (!ownedItems.Contains(required.itemData))
                return false;
        }

        return true;
    }

    public void PerformRebirth()
    {
        ItemManager.Ins.RemoveAllExceptFirst();
        DataManager.Ins.SetCurrentRebirth(DataManager.Ins.GetCurrentRebirth() + 1);
        DataManager.Ins.DecreasePlayerHealth(DataManager.Ins.GetCurrentHealth());
        DataManager.Ins.DecreasePlayerVictory(DataManager.Ins.GetCurrentVictory());
        UpdateLuckyBlockCooldown();
    }

    private void UpdateLuckyBlockCooldown()
    {
        var currentData = GetCurrentRebirthData();
        if (currentData != null)
        {
            luckyBlockData.timeCoolDown = currentData.timeCoolDown;
        }
    }
}