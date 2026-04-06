using UnityEngine;

public class DailyGiftButton : MonoBehaviour
{
    [SerializeField] private GameObject vfxNotification;

    private DailyGiftManager manager;

    private void Start()
    {
        manager = DailyGiftManager.Ins;
        manager.OnDataChanged += OnDataChanged;
        manager.OnCycleReset += OnCycleReset;

        RefreshVFX();
    }

    private void OnDestroy()
    {
        if (manager == null) return;
        manager.OnDataChanged -= OnDataChanged;
        manager.OnCycleReset -= OnCycleReset;
    }

    private void OnDataChanged(DailyGiftData data)
    {
        RefreshVFX();
    }

    private void OnCycleReset()
    {
        RefreshVFX();
    }

    private void RefreshVFX()
    {
        bool hasReadyReward = false;

        var data = manager.GetGiftData();
        foreach (var item in data.items)
        {
            if (item.isUnlocked && !item.isClaimed)
            {
                hasReadyReward = true;
                break;
            }
        }

        vfxNotification.SetActive(hasReadyReward);
    }
}