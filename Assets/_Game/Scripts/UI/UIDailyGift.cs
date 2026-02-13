using System;
using System.Collections.Generic;
using Gilzoide.UpdateManager;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class UIDailyGift : UICanvas, IUpdatable
{
    [Header("References")]
    [SerializeField] private ItemDailyGift itemPrefab;
    [SerializeField] private Transform itemContainer;
    [SerializeField] private TMP_Text cycleTimerText;
    // [SerializeField] private TMP_Text totalOnlineTimeText;
    [SerializeField] private Button closeBtn;
    
    [Header("Animation")]
    [SerializeField] private CanvasGroup canvasGroup;
    [SerializeField] private RectTransform content;

    private DailyGiftManager manager;
    private DailyGiftData currentData;
    private bool isRegistered;
    private List<ItemDailyGift> giftItems = new List<ItemDailyGift>();

    #region Lifecycle

    private void Awake()
    {
        manager = DailyGiftManager.Ins;
        
        if (manager == null)
        {
            Debug.LogError("[UIDailyGift] DailyGiftManager not found!");
            return;
        }
        
        InitializeItems();
        closeBtn.onClick.AddListener(CloseDirectly);
    }

    private void InitializeItems()
    {
        foreach (var reward in manager.rewards)
        {
            var item = Instantiate(itemPrefab, itemContainer);
            giftItems.Add(item);
        }
    }

    private void OnEnable()
    {
        if (manager != null)
        {
            manager.OnDataChanged += OnDataChanged;
            manager.OnRewardClaimed += OnRewardClaimed;
            manager.OnCycleReset += OnCycleReset;
            manager.OnOnlineTimeUpdated += OnOnlineTimeUpdated;
        }
        
        if (!isRegistered)
        {
            UpdateManager.Instance.Register(this);
            isRegistered = true;
        }
    }

    private void OnDisable()
    {
        if (manager != null)
        {
            manager.OnDataChanged -= OnDataChanged;
            manager.OnRewardClaimed -= OnRewardClaimed;
            manager.OnCycleReset -= OnCycleReset;
            manager.OnOnlineTimeUpdated -= OnOnlineTimeUpdated;
        }
        
        if (isRegistered)
        {
            UpdateManager.Instance.Unregister(this);
            isRegistered = false;
        }
    }

    #endregion

    #region UI Control

    public override void Open()
    {
        base.Open();
        
        if (manager == null) return;
        PopupAnimationUtility.ShowWithMultipleEffects(content, new []{(PopupAnimationType.ScaleFrom08, PopupAnimConfig.Default), new (PopupAnimationType.Fade, PopupAnimConfig.Default)});

        // Force refresh cycle trước khi mở
        manager.RefreshCycle();
        
        // Load data và refresh UI
        currentData = manager.GetGiftData();
        RefreshAllItems();
        // UpdateTotalOnlineTime();
        
        AudioManager.Ins?.PlaySFX("PopupOpen");
    }

    public override void CloseDirectly()
    {
        base.CloseDirectly();
    }

    #endregion

    #region Manager Event Handlers

    private void OnDataChanged(DailyGiftData data)
    {
        currentData = data;
        RefreshAllItems();
    }

    private void OnRewardClaimed(int index)
    {
        if (index >= 0 && index < giftItems.Count)
        {
            var itemData = manager.GetItemData(index);
            giftItems[index].Refresh(itemData, OnItemClaimRequested);
            giftItems[index].PlayClaimAnimation();
        }
        AudioManager.Ins?.PlaySFX("ClaimReward");
    }

    private void OnCycleReset()
    {
        currentData = manager.GetGiftData();
        RefreshAllItems();
        // UpdateTotalOnlineTime();
        
        Debug.Log("[UIDailyGift] Cycle reset detected!");
    }

    private void OnOnlineTimeUpdated(float totalSeconds)
    {
        // Refresh items khi thời gian online thay đổi
        RefreshAllItems();
    }

    #endregion

    #region UI Updates

    private void RefreshAllItems()
    {
        if (currentData == null || currentData.items == null) return;
        
        for (int i = 0; i < giftItems.Count && i < currentData.items.Count; i++)
        {
            giftItems[i].Refresh(currentData.items[i], OnItemClaimRequested);
        }
    }

    public void ManagedUpdate()
    {
        UpdateCycleTimer();
        // UpdateTotalOnlineTime();
    }

    /// <summary>
    /// Cập nhật timer đếm ngược 24h
    /// </summary>
    private void UpdateCycleTimer()
    {
        if (manager == null) return;
        
        float remaining = manager.GetCycleTimeRemaining();
        
        if (remaining <= 0)
        {
            cycleTimerText.text = "Resetting...";
            manager.RefreshCycle();
            return;
        }

        TimeSpan time = TimeSpan.FromSeconds(remaining);
        cycleTimerText.text = $"Reset in: {time.Hours:00}:{time.Minutes:00}:{time.Seconds:00}";
    }

    /// <summary>
    /// Hiển thị tổng thời gian online trong chu kỳ
    /// </summary>
    // private void UpdateTotalOnlineTime()
    // {
    //     if (manager == null || totalOnlineTimeText == null) return;
    //     
    //     float totalSeconds = manager.GetTotalOnlineTime();
    //     TimeSpan time = TimeSpan.FromSeconds(totalSeconds);
    //     
    //     if (time.TotalHours >= 1)
    //     {
    //         totalOnlineTimeText.text = $"Online Time: {time.Hours:00}:{time.Minutes:00}:{time.Seconds:00}";
    //     }
    //     else
    //     {
    //         totalOnlineTimeText.text = $"Online Time: {time.Minutes:00}:{time.Seconds:00}";
    //     }
    // }

    #endregion

    #region User Actions

    private void OnItemClaimRequested(int index)
    {
        if (manager == null) return;
        
        bool success = manager.ClaimReward(index);
        
        if (!success)
        {
            Debug.LogWarning($"[UIDailyGift] Failed to claim reward {index}");
            // TODO: Hiển thị popup lỗi nếu cần
        }
    }

    #endregion
}