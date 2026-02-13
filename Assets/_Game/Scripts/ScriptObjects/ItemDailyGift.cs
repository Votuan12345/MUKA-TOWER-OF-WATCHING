using System;
using DG.Tweening;
using Gilzoide.UpdateManager;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class ItemDailyGift : MonoBehaviour, IUpdatable
{
    [Header("UI References")]
    [SerializeField] private TMP_Text nameText;
    [SerializeField] private Image iconImage;
    [SerializeField] private TMP_Text timeText;
    [SerializeField] private Button claimButton;
    [SerializeField] private GameObject claimedObject;
    [SerializeField] private GameObject lockedObject;
    
    [Header("Progress Bar (Optional)")]
    [SerializeField] private Image progressBarFill;
    [SerializeField] private TMP_Text progressText;

    private GiftItemData currentData;
    private Action<int> onClaimRequested;
    private bool isRegistered;
    private DailyGiftManager manager;

    #region Lifecycle

    private void Awake()
    {
        manager = DailyGiftManager.Ins;
    }

    private void Start()
    {
        claimButton.onClick.AddListener(OnClaimClicked);
    }

    private void OnEnable()
    {
        if (!isRegistered)
        {
            UpdateManager.Instance.Register(this);
            isRegistered = true;
        }
    }

    private void OnDisable()
    {
        if (isRegistered)
        {
            UpdateManager.Instance.Unregister(this);
            isRegistered = false;
        }
    }

    #endregion

    #region Setup

    /// <summary>
    /// Cập nhật item với data mới
    /// </summary>
    public void Refresh(GiftItemData data, Action<int> onClaimCallback)
    {
        currentData = data;
        onClaimRequested = onClaimCallback;

        nameText.text = data.rewardName;
        // iconImage.sprite = data.rewardIcon;
        Vector2 targetSize = iconImage.rectTransform.sizeDelta;
        iconImage.sprite = data.rewardIcon;
        iconImage.SetNativeSize();

        Vector2 nativeSize = iconImage.rectTransform.sizeDelta;
        float scale = Mathf.Min(targetSize.x / nativeSize.x, targetSize.y / nativeSize.y);

        iconImage.rectTransform.sizeDelta = nativeSize * scale;
        UpdateUI();
        UpdateProgress();
    }

    #endregion

    #region Update Loop

    /// <summary>
    /// Update mỗi frame - tự động cập nhật countdown và progress
    /// </summary>
    public void ManagedUpdate()
    {
        if (currentData == null || manager == null) return;
        
        // Chỉ update khi chưa claimed và chưa unlocked
        if (!currentData.isClaimed && !currentData.isUnlocked)
        {
            // Lấy data mới nhất từ manager
            var latestData = manager.GetItemData(currentData.index);
            if (latestData != null)
            {
                currentData = latestData;
                UpdateCountdownDisplay();
                UpdateProgress();
                
                // Kiểm tra nếu vừa unlock
                if (currentData.isUnlocked)
                {
                    UpdateUI();
                }
            }
        }
    }

    /// <summary>
    /// Cập nhật hiển thị countdown
    /// </summary>
    private void UpdateCountdownDisplay()
    {
        if (timeText == null || currentData == null) return;
        
        float remaining = currentData.GetTimeRemaining();
        timeText.text = FormatTime(remaining);
    }

    /// <summary>
    /// Format thời gian còn lại
    /// </summary>
    private string FormatTime(float totalSeconds)
    {
        TimeSpan time = TimeSpan.FromSeconds(totalSeconds);
        
        if (time.TotalHours >= 1)
            return $"{time.Hours:00}:{time.Minutes:00}:{time.Seconds:00}";
        else
            return $"{time.Minutes:00}:{time.Seconds:00}";
    }

    #endregion

    #region UI Updates

    /// <summary>
    /// Cập nhật trạng thái UI (claimed/locked/unlocked)
    /// </summary>
    private void UpdateUI()
    {
        if (currentData == null) return;
        
        claimedObject.SetActive(currentData.isClaimed);
        lockedObject.SetActive(!currentData.isUnlocked && !currentData.isClaimed);
        claimButton.gameObject.SetActive(currentData.isUnlocked && !currentData.isClaimed);
        
        claimButton.interactable = currentData.isUnlocked && !currentData.isClaimed;
        
        // Update time text visibility
        if (!currentData.isClaimed && !currentData.isUnlocked)
        {
            timeText.gameObject.SetActive(true);
            UpdateCountdownDisplay();
        }
        else
        {
            timeText.gameObject.SetActive(false);
        }
    }

    /// <summary>
    /// Cập nhật progress bar (nếu có)
    /// </summary>
    private void UpdateProgress()
    {
        if (progressBarFill == null || currentData == null) return;
        
        float progress = currentData.GetProgress();
        progressBarFill.fillAmount = progress;
        
        if (progressText != null)
        {
            if (currentData.isClaimed)
            {
                progressText.text = "CLAIMED";
            }
            else if (currentData.isUnlocked)
            {
                progressText.text = "READY!";
            }
            else
            {
                progressText.text = $"{Mathf.RoundToInt(progress * 100)}%";
            }
        }
    }

    #endregion

    #region User Interaction

    private void OnClaimClicked()
    {
        if (currentData == null || currentData.isClaimed || !currentData.isUnlocked) 
            return;
        
        onClaimRequested?.Invoke(currentData.index);
        AudioManager.Ins.Play("BuyItem");
    }

    /// <summary>
    /// Animation khi claim thành công
    /// </summary>
    public void PlayClaimAnimation()
    {
        transform.DOPunchScale(Vector3.one * 0.2f, 0.3f, 5, 0.5f);
        
        if (progressBarFill != null)
        {
            progressBarFill.transform.DOPunchScale(Vector3.one * 0.15f, 0.25f);
        }
    }

    #endregion
}