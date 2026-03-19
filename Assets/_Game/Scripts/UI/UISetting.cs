using System;
using DG.Tweening;
using MoreMountains.NiceVibrations;
using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class UISetting : UICanvas
{
    [SerializeField] private RectTransform content;
    [SerializeField] private Button closeBtn;
    [SerializeField] private UIButtonToggle soundToggle;
    [SerializeField] private UIButtonToggle musicToggle;
    [SerializeField] private TextMeshProUGUI versionText;
    [SerializeField] private Slider sensitivitySlider;
    [SerializeField] private UIButtonToggle vibrationToggle;
    // [SerializeField] private TextMeshProUGUI nameText;
    // [SerializeField] private TextMeshProUGUI holderNameText;
    // [SerializeField] private TextMeshProUGUI titleText;
    // [SerializeField] private Button homeButton;
    // [SerializeField] private Button restartButton;
    public GameObject maketingObj;

    private void Awake()
    {
        soundToggle.onClick.AddListener(OnSoundToggleChanged);
        musicToggle.onClick.AddListener(OnMusicToggleChanged);
        vibrationToggle.onClick.AddListener(OnVibrateToggleChanged);
        // sensitivitySlider.onValueChanged.AddListener(OnSensitivityChanged);
        closeBtn.onClick.AddListener(ClosePopup);
        versionText.text = "Version_" + Application.version;
        // sensitivitySlider.minValue = 0.2f;
        // sensitivitySlider.maxValue = 2.0f;
        // sensitivitySlider.SetValueWithoutNotify(DataManager.Ins.GetSensitivity());

    }

    public override void Open()
    {
        base.Open();
        PopupAnimationUtility.ShowWithMultipleEffects(content, new []{(PopupAnimationType.ScaleFrom08, PopupAnimConfig.Default), new (PopupAnimationType.Fade, PopupAnimConfig.Default)});

        soundToggle.SetState(DataManager.Ins.GetSoundState());
        musicToggle.SetState(DataManager.Ins.GetMusicState());
        vibrationToggle.SetState(DataManager.Ins.GetVibrateState());
        // sensitivitySlider.SetValueWithoutNotify(DataManager.Ins.GetSensitivity());
        // nameText.text = DataManager.GetNamePlayer();
        // holderNameText.text = DataManager.GetNamePlayer();
        transform.SetAsLastSibling();
        maketingObj.SetActive(ManagerAds.ins.isMaketing);
    }
    // private void OnDisable()
    // {
    //     soundToggle.onClick.RemoveListener(OnSoundToggleChanged);
    //     musicToggle.onClick.RemoveListener(OnMusicToggleChanged);
    //     vibrationToggle.onClick.RemoveListener(OnVibrationToggleChanged);
    //
    //     closeBtn.onClick.RemoveListener(ClosePopup);
    // }
    public void OnDisable()
    {
        Time.timeScale = 1;
    }

    private void ClosePopup()
    {
        CloseDirectly();
    }
    private Tween soundToggleTween;
    private void OnSoundToggleChanged()
    {
        DataManager.Ins.SetSoundState(soundToggle.IsOn);
        soundToggleTween.Kill(true);
        soundToggleTween = DOVirtual.DelayedCall(0.3f, () =>
        {
            if (soundToggle.IsOn)
            {
                AudioManager.Ins.SetSFXVolume(1);
            }
            else
            {
                AudioManager.Ins.SetSFXVolume(0);
            }
        });

    }

    private void OnMusicToggleChanged()
    {
        DataManager.Ins.SetMusicState(musicToggle.IsOn);
        if (musicToggle.IsOn)
        {
            AudioManager.Ins.SetBGMVolume(1);
        }
        else
        {
            AudioManager.Ins.SetBGMVolume(0);
        }
    }
    private void OnVibrateToggleChanged()
    {
        DataManager.Ins.SetVibrateState(vibrationToggle.IsOn);
        MMVibrationManager.SetHapticsActive(vibrationToggle.IsOn);
        
    }
    private void OnSensitivityChanged(float value)
    {
        DataManager.Ins.SetSensitivity(value);
        // this.PostEvent(EventID.OnUpdateSetting);
    }
    public void OnEndEditName()
    {
        // DataManager.SetNamePlayer(nameText.text);
        // holderNameText.text = DataManager.GetNamePlayer();
    }
    
}