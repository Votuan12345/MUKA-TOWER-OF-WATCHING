using System.Collections.Generic;
using DG.Tweening;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class UIRebirth : UICanvas
{
    [SerializeField] private Button rebirthBtn;
    [SerializeField] private Button closeBtn;
    [SerializeField] private RectTransform content;
    
    [Header("Reward")]
    [SerializeField] private Image rewardIcon;
    [SerializeField] private TMP_Text rewardText;
    
    [Header("Win Requirement")]
    [SerializeField] private Image fillRequirement;
    [SerializeField] private TMP_Text fillText;
    
    [Header("Item Requirements")]
    [SerializeField] private RectTransform requirementContent;
    [SerializeField] private ItemRebirth itemRebirthPrefab;
    
    private List<ItemRebirth> currentRequirements = new List<ItemRebirth>();
    private Sequence openSequence;

    private void Awake()
    {
        closeBtn.onClick.AddListener(CloseDirectly);
        rebirthBtn.onClick.AddListener(OnRebirthClicked);
    }

    public override void Open()
    {
        base.Open();
        
        var nextRebirth = RebirthManager.Ins.GetNextRebirthLevel();
        if (nextRebirth == null)
        {
            rewardText.text = "All Rebirth Levels are required";
            return;
        }

        SetupRewardDisplay(nextRebirth);
        SetupWinRequirement(nextRebirth);
        SetupItemRequirements(nextRebirth);
        UpdateRebirthButton();
        PlayOpenAnimation();
    }

    private void SetupRewardDisplay(SORebirthLevelData rebirthData)
    {
        rewardIcon.sprite = rebirthData.iconReward;
        rewardText.text = rebirthData.infoReward;
    }

    private void SetupWinRequirement(SORebirthLevelData rebirthData)
    {
        int currentWin = DataManager.Ins.GetCurrentVictory();
        int requiredWin = rebirthData.requiredWin;
        float targetFill = Mathf.Clamp01((float)currentWin / requiredWin);

        fillRequirement.fillAmount = 0f;
        fillRequirement.DOFillAmount(targetFill, 0.5f).SetEase(Ease.OutQuad);
        fillText.text = $"Wins: {currentWin}/{requiredWin}";
    }

    private void SetupItemRequirements(SORebirthLevelData rebirthData)
    {
        ClearRequirements();

        foreach (var required in rebirthData.rebirthItemRequireds)
        {
            var item = Instantiate(itemRebirthPrefab, requirementContent);
            item.Setup(required);
            currentRequirements.Add(item);
        }
    }

    private void ClearRequirements()
    {
        foreach (var item in currentRequirements)
        {
            if (item != null) Destroy(item.gameObject);
        }
        currentRequirements.Clear();
    }

    private void UpdateRebirthButton()
    {
        rebirthBtn.interactable = RebirthManager.Ins.CheckRebirthConditions();
    }

    private void PlayOpenAnimation()
    {
        PopupAnimationUtility.ShowWithMultipleEffects(content, new []{(PopupAnimationType.ScaleFrom08, PopupAnimConfig.Default), new (PopupAnimationType.Fade, PopupAnimConfig.Default)});

    }

    private void OnRebirthClicked()
    {
        if (!RebirthManager.Ins.CheckRebirthConditions()) return;

        RebirthManager.Ins.PerformRebirth();
        AudioManager.Ins.Play("EndReward");
        CloseDirectly();
    }

    public override void CloseDirectly()
    {
        openSequence?.Kill();
        base.CloseDirectly();
    }
    
}