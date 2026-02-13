using UnityEngine;
using UnityEngine.UI;

public class UIWin : UICanvas
{
    [SerializeField] private Button homeButton;
    [SerializeField] private RectTransform content;
    private void Awake()
    {
        homeButton.onClick.AddListener(() =>
        {
            CloseDirectly();
            DataManager.Ins.ResetCheckPoint();
            // GameManager.Ins.SetCharacterDefaultPosition();
            CheckPointManager.Ins.LoadSaveCheckPoint();
            GameManager.Ins.SetCharacterRevive(false);
            DataManager.Ins.AddPlayerVictory(1);
        });
        
    }
    public override void Open()
    {
        base.Open();
        transform.SetAsLastSibling();
        PopupAnimationUtility.ShowWithMultipleEffects(content, new []{(PopupAnimationType.ScaleFrom08, PopupAnimConfig.Default), new (PopupAnimationType.Fade, PopupAnimConfig.Default)});
        AudioManager.Ins.Play("Victory");
    }
    public override void CloseDirectly()
    {
        base.CloseDirectly();
    }
}