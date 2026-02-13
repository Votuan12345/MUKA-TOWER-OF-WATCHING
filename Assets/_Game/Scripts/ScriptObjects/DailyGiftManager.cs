using System;
using System.Collections.Generic;
using UnityEngine;

public class DailyGiftManager : Singleton<DailyGiftManager>
{
    [SerializeField] private DailyGiftConfig config;
    
    private const string SAVE_KEY = "DailyGiftData";
    private DailyGiftSaveData saveData;
    private DateTime cycleResetTime;
    private float sessionStartTime; // Thời gian bắt đầu session hiện tại
    
    public List<DailyRewardData> rewards => config.rewards;
    
    // Events
    public event Action<DailyGiftData> OnDataChanged;
    public event Action<int> OnRewardClaimed;
    public event Action OnCycleReset;
    public event Action<float> OnOnlineTimeUpdated; // Thông báo thời gian online tăng

    #region Lifecycle

    private void Awake()
    {
        Initialize();
    }

    private void OnApplicationPause(bool pauseStatus)
    {
        if (pauseStatus)
        {
            // Game bị pause/minimize -> Lưu thời gian online
            SaveOnlineTime();
        }
        else
        {
            // Game resume -> Bắt đầu đếm lại
            sessionStartTime = Time.realtimeSinceStartup;
        }
    }

    private void OnApplicationQuit()
    {
        SaveOnlineTime();
    }

    private void Update()
    {
        // Cập nhật thời gian online mỗi frame
        UpdateOnlineTime();
    }

    #endregion

    #region Initialization

    private void Initialize()
    {
        LoadData();
        CheckCycleReset();
        sessionStartTime = Time.realtimeSinceStartup;
    }

    private void LoadData()
    {
        if (ES3.KeyExists(SAVE_KEY))
        {
            saveData = ES3.Load<DailyGiftSaveData>(SAVE_KEY);
            cycleResetTime = DateTime.Parse(saveData.cycleResetTime);
        }
        else
        {
            CreateNewCycle();
        }
    }

    private void CreateNewCycle()
    {
        cycleResetTime = DateTime.Now.AddHours(config.cycleResetHours);
        
        saveData = new DailyGiftSaveData
        {
            cycleResetTime = cycleResetTime.ToString(),
            lastSaveTime = DateTime.Now.ToString(),
            totalOnlineSeconds = 0f,
            items = new List<DailyGiftSaveData.ItemSaveData>()
        };

        for (int i = 0; i < config.rewards.Count; i++)
        {
            saveData.items.Add(new DailyGiftSaveData.ItemSaveData
            {
                index = i,
                claimed = false,
                requiredOnlineSeconds = config.rewards[i].RequiredSeconds,
                accumulatedSeconds = 0f
            });
        }
        
        SaveData();
        OnCycleReset?.Invoke();
    }

    private void CheckCycleReset()
    {
        if (DateTime.Now >= cycleResetTime)
        {
            Debug.Log("[DailyGift] Cycle expired, creating new cycle");
            CreateNewCycle();
        }
    }

    #endregion

    #region Online Time Tracking

    /// <summary>
    /// Cập nhật thời gian online mỗi frame
    /// </summary>
    private void UpdateOnlineTime()
    {
        float currentTime = Time.realtimeSinceStartup;
        float deltaTime = currentTime - sessionStartTime;
        
        // Cập nhật mỗi 1 giây
        if (deltaTime >= 1f)
        {
            AddOnlineTime(deltaTime);
            sessionStartTime = currentTime;
        }
    }

    /// <summary>
    /// Thêm thời gian online và cập nhật trạng thái unlock
    /// </summary>
    private void AddOnlineTime(float seconds)
    {
        saveData.totalOnlineSeconds += seconds;
        bool hasUnlocked = false;

        for (int i = 0; i < saveData.items.Count; i++)
        {
            var item = saveData.items[i];
            
            // Chỉ tích lũy nếu chưa claimed và chưa đủ thời gian
            if (!item.claimed && item.accumulatedSeconds < item.requiredOnlineSeconds)
            {
                float previousSeconds = item.accumulatedSeconds;
                item.accumulatedSeconds += seconds;
                
                // Giới hạn không vượt quá required
                item.accumulatedSeconds = Mathf.Min(
                    item.accumulatedSeconds, 
                    item.requiredOnlineSeconds
                );
                
                // Check nếu vừa unlock
                if (previousSeconds < item.requiredOnlineSeconds && 
                    item.accumulatedSeconds >= item.requiredOnlineSeconds)
                {
                    hasUnlocked = true;
                    Debug.Log($"[DailyGift] Reward {i} unlocked!");
                }
            }
        }

        OnOnlineTimeUpdated?.Invoke(saveData.totalOnlineSeconds);
        
        if (hasUnlocked)
        {
            OnDataChanged?.Invoke(GetGiftData());
        }
    }

    /// <summary>
    /// Lưu thời gian online khi thoát game
    /// </summary>
    private void SaveOnlineTime()
    {
        float currentTime = Time.realtimeSinceStartup;
        float deltaTime = currentTime - sessionStartTime;
        
        if (deltaTime > 0)
        {
            AddOnlineTime(deltaTime);
            saveData.lastSaveTime = DateTime.Now.ToString();
            SaveData();
        }
    }

    #endregion

    #region Public API

    /// <summary>
    /// Get snapshot của tất cả gift data
    /// </summary>
    public DailyGiftData GetGiftData()
    {
        var items = new List<GiftItemData>();
        
        for (int i = 0; i < config.rewards.Count; i++)
        {
            items.Add(GetItemData(i));
        }
        
        return new DailyGiftData
        {
            items = items,
            cycleResetTime = cycleResetTime,
            totalOnlineSeconds = saveData.totalOnlineSeconds
        };
    }

    /// <summary>
    /// Get data của item cụ thể
    /// </summary>
    public GiftItemData GetItemData(int index)
    {
        if (index < 0 || index >= config.rewards.Count)
            return null;
            
        var itemSave = saveData.items[index];
        var rewardConfig = config.rewards[index];
        
        return new GiftItemData
        {
            index = index,
            rewardName = rewardConfig.rewardName,
            rewardIcon = rewardConfig.rewardIcon,
            requiredSeconds = itemSave.requiredOnlineSeconds,
            accumulatedSeconds = itemSave.accumulatedSeconds,
            isClaimed = itemSave.claimed,
            isUnlocked = itemSave.accumulatedSeconds >= itemSave.requiredOnlineSeconds
        };
    }

    /// <summary>
    /// Claim reward
    /// </summary>
    public bool ClaimReward(int index)
    {
        if (index < 0 || index >= config.rewards.Count)
            return false;
            
        var itemData = GetItemData(index);
        
        // Validation
        if (itemData.isClaimed)
        {
            Debug.LogWarning($"[DailyGift] Reward {index} already claimed");
            return false;
        }
        
        if (!itemData.isUnlocked)
        {
            Debug.LogWarning($"[DailyGift] Reward {index} is still locked");
            return false;
        }
        
        // Grant reward
        config.rewards[index].reward.Grant();
        
        // Update save data
        saveData.items[index].claimed = true;
        SaveData();
        
        // Notify listeners
        OnRewardClaimed?.Invoke(index);
        OnDataChanged?.Invoke(GetGiftData());
        
        return true;
    }

    /// <summary>
    /// Get thời gian còn lại đến khi reset cycle (24h)
    /// </summary>
    public float GetCycleTimeRemaining()
    {
        return (float)(cycleResetTime - DateTime.Now).TotalSeconds;
    }

    /// <summary>
    /// Get tổng thời gian online trong chu kỳ
    /// </summary>
    public float GetTotalOnlineTime()
    {
        return saveData.totalOnlineSeconds;
    }

    /// <summary>
    /// Force refresh cycle (gọi khi mở UI)
    /// </summary>
    public void RefreshCycle()
    {
        CheckCycleReset();
        OnDataChanged?.Invoke(GetGiftData());
    }

    #endregion

    #region Debug/Testing

    /// <summary>
    /// DEBUG: Thêm thời gian online giả lập (cho testing)
    /// </summary>
    [ContextMenu("Debug: Add 1 Minute Online Time")]
    private void DebugAddMinute()
    {
        AddOnlineTime(60f);
        SaveData();
        Debug.Log($"[DailyGift] Added 60s, total: {saveData.totalOnlineSeconds}s");
    }

    /// <summary>
    /// DEBUG: Reset toàn bộ dữ liệu
    /// </summary>
    [ContextMenu("Debug: Reset All Data")]
    private void DebugResetAll()
    {
        ES3.DeleteKey(SAVE_KEY);
        CreateNewCycle();
        Debug.Log("[DailyGift] All data reset!");
    }

    #endregion

    #region Save System

    private void SaveData()
    {
        ES3.Save(SAVE_KEY, saveData);
    }

    #endregion
}

[Serializable]
public class DailyGiftData
{
    public List<GiftItemData> items;
    public DateTime cycleResetTime;
    public float totalOnlineSeconds;
}

[Serializable]
public class GiftItemData
{
    public int index;
    public string rewardName;
    public Sprite rewardIcon;
    public float requiredSeconds;
    public float accumulatedSeconds;
    public bool isClaimed;
    public bool isUnlocked;
    
    /// <summary>
    /// Phần trăm progress (0-1)
    /// </summary>
    public float GetProgress()
    {
        if (requiredSeconds <= 0) return 1f;
        return Mathf.Clamp01(accumulatedSeconds / requiredSeconds);
    }
    
    /// <summary>
    /// Thời gian còn lại để unlock (giây)
    /// </summary>
    public float GetTimeRemaining()
    {
        if (isUnlocked) return 0f;
        return Mathf.Max(0f, requiredSeconds - accumulatedSeconds);
    }
}