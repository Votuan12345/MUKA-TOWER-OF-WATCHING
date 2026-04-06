using System;
using System.Collections;
using System.Collections.Generic;
using DG.Tweening;
using Firebase.Analytics;
using MoreMountains.NiceVibrations;
using Sirenix.OdinInspector;
using TMPro;
using UnityEngine;
using UnityEngine.UI;
using UnityProgressBar;

public class UIGamePlay : UICanvas
{
    [SerializeField] private ButtonHandler jumpBtn;
    [SerializeField] private ButtonHandler attackBtn;
    [SerializeField] private LookPad lookPad;
    [SerializeField] private FloatingOnScreenStick joyStick;
    [SerializeField] private TapOnlyActivator activeBtn;
    [SerializeField] private UIHoldingInteract uiInteract;
    [SerializeField] private Button dailyGiftsBtn;
    [SerializeField] private Button settingsBtn;
    [SerializeField] private Button shopBtn;
    [SerializeField] private Button rebirthBtn;
    [SerializeField] private ButtonHandler jetpackBtn;
    [SerializeField] private GameObject handAnim;
    [SerializeField] private GameObject handAnimRandom;
    
    [Header("Item Random Serialize")] [SerializeField]
    private Transform itemRandom;

    [SerializeField] private Image iconRandom;
    [SerializeField] private GameObject choosingLight;

    [Header("Random Animation Settings")] [SerializeField]
    private float spinDuration = 0.3f;

    [SerializeField] private float spinDistance = 200f;
    [SerializeField] private int spinCount = 5;

    [Header("Switch Icon")] [SerializeField]
    private Image switchIcon;

    [SerializeField] private Button skipButton;
    [SerializeField] private Button switchButton;
    [SerializeField] private UIItemPanel itemPanel;
    private Action switchAction;

    [Header("Cooldown Process Bar")] [SerializeField]
    private GameObject cooldownBar;
    
    [SerializeField] private ProgressBar progressBar;
    [SerializeField] private TMP_Text cooldownText;
    [Header("RedLight")] [SerializeField] private GameObject redLight;
    [SerializeField] private Image redLightFill;
    [SerializeField] private GameObject greenLight;
    [SerializeField] private Image greenLightFill;
    
    public TextMeshProUGUI timeText;
    private Action skipTimeItem;
    public ButtonHandler JumpBtn => jumpBtn;
    public ButtonHandler AttackBtn => attackBtn;
    public LookPad LookPad => lookPad;
    public FloatingOnScreenStick JoyStick => joyStick;
    public UIHoldingInteract UIInteract => uiInteract;
    public TapOnlyActivator ActiveBtn => activeBtn;
    public ButtonHandler JetPackButton => jetpackBtn;
    public GameObject HandAnimUI => handAnim;
    public GameObject HandAnimRandom => handAnimRandom;
    
    private void Awake()
    {
        dailyGiftsBtn.onClick.AddListener(() => { UIManager.Ins.OpenUI<UIDailyGift>(); });
        settingsBtn.onClick.AddListener(() => { UIManager.Ins.OpenUI<UISetting>(); });
        shopBtn.onClick.AddListener(() => { UIManager.Ins.OpenUI<UIShopCharacter>(); });
        rebirthBtn.onClick.AddListener(() => { UIManager.Ins.OpenUI<UIRebirth>(); });
        switchButton.onClick.AddListener(SwitchLuckyBlock);
        skipButton.onClick.AddListener(SkipWaitingTime);
    }

    public void PlayRandomReward(List<RewardSO> rewards, RewardSO defaultSO = null)
    {
        if (rewards == null || rewards.Count == 0) return;
        StartCoroutine(RandomRewardSequence(rewards, defaultSO));
    }

    private IEnumerator RandomRewardSequence(List<RewardSO> rewards, RewardSO defaultSO = null)
    {
        AudioManager.Ins.PlaySFX("StartReward");
        itemRandom.gameObject.SetActive(true);
        choosingLight.SetActive(false);
        itemRandom.localScale = Vector3.one;
        Vector3 originalPos = itemRandom.localPosition;
        Vector3 topPos = originalPos + Vector3.up * spinDistance;
        for (int i = 0; i < spinCount; i++)
        {
            RewardSO randomReward = rewards[UnityEngine.Random.Range(0, rewards.Count)];
            iconRandom.sprite = randomReward.icon;
            itemRandom.localPosition = topPos;
            itemRandom.localScale = Vector3.zero;
            Sequence seq = DOTween.Sequence();
            seq.Append(itemRandom.DOScale(1f, spinDuration * 0.3f).SetEase(Ease.OutBack));
            seq.Join(itemRandom.DOLocalMove(originalPos, spinDuration).SetEase(Ease.OutQuad));
            yield return seq.WaitForCompletion();
            yield return new WaitForSeconds(0.1f);
            if (i < spinCount - 1)
            {
                itemRandom.DOScale(0f, spinDuration * 0.3f).SetEase(Ease.InBack);
                yield return new WaitForSeconds(spinDuration * 0.3f);
            }
        }

        RewardSO finalReward = null;

        if (defaultSO != null) finalReward = defaultSO;
        else finalReward = rewards[UnityEngine.Random.Range(0, rewards.Count)];
        
        iconRandom.sprite = finalReward.icon;
        itemRandom.localPosition = originalPos;
        itemRandom.localScale = Vector3.zero;
        Sequence finalSeq = DOTween.Sequence();
        choosingLight.SetActive(true);

        finalSeq.Append(itemRandom.DOScale(1.6f, 0.4f).SetEase(Ease.OutBack));
        finalSeq.Append(itemRandom.DOScale(1.5f, 0.2f).SetEase(Ease.InOutSine));
        // finalSeq.AppendCallback(() =>
        // {
        //     choosingLight.SetActive(true);
        //     
        //     // choosingLight.transform.localScale = Vector3.zero;
        //     // choosingLight.transform.DOScale(1f, 0.3f).SetEase(Ease.OutBack);
        //     
        //     // choosingLight.transform.DORotate(new Vector3(0, 0, 360), 2f, RotateMode.FastBeyond360)
        //     //     .SetLoops(-1, LoopType.Restart)
        //     //     .SetEase(Ease.Linear);
        // });

        // finalSeq.Append(itemRandom.DOPunchScale(Vector3.one * 1.55f, 0.5f, 5, 0.5f));

        yield return finalSeq.WaitForCompletion();
        AudioManager.Ins.PlaySFX("EndReward");
        yield return new WaitForSeconds(1.2f);
        itemRandom.gameObject.SetActive(false);
        choosingLight.SetActive(false);
        OnRewardSelected(finalReward);
    }

    private void OnRewardSelected(RewardSO reward)
    {
        MMVibrationManager.ContinuousHaptic(1, 1, 0.3f);
        reward.Grant();
    }

    public void SwitchButton(bool active, Sprite icon = null, Action onSwitch = null)
    {
        switchButton.gameObject.SetActive(active);
        switchIcon.sprite = icon;
        switchAction = onSwitch;
    }

    private void SwitchLuckyBlock()
    {
        switchAction?.Invoke();
        itemPanel.DeActiveCurrentItem();
    }

    public void SetCoolDownState(bool active, bool skipTime = false, Action onSkip = null)
    {
        cooldownBar.SetActive(active);

        if (!active)
        {
            progressBar.Value = 0f;
            cooldownText.text = "";
        }

        skipTimeItem = onSkip;
        skipButton.gameObject.SetActive(skipTime);
    }

    public void UpdateCooldown(float remainingTime, float progress)
    {
        progressBar.Value = 1f - progress;
        cooldownText.text = FormatTime(remainingTime);
    }

    private string FormatTime(float timeInSeconds)
    {
        if (timeInSeconds < 60f)
        {
            return timeInSeconds.ToString("F1") + "s";
        }

        int minutes = Mathf.FloorToInt(timeInSeconds / 60f);
        int seconds = Mathf.FloorToInt(timeInSeconds % 60f);

        return $"{minutes}:{seconds:00}";
    }

    private void SkipWaitingTime()
    {
        FirebaseAnalytics.LogEvent("BTN_REWARD_SKIP_TIME");
        ManagerAds.ins.ShowRewarded((x) => { skipTimeItem?.Invoke(); }, "SkipTime");
    }

    public void SetRedGreenLight(bool isRed)
    {
        redLight.SetActive(isRed);
        greenLight.SetActive(!isRed);
        if (isRed)
        {
            redLightFill.fillAmount = 1f;
            greenLightFill.fillAmount = 0f;
        }
        else
        {
            redLightFill.fillAmount = 1f;
            greenLightFill.fillAmount = 0f;
        }
    }

    public void SetRedGreenFalse()
    {
        redLight.SetActive(false);
        greenLight.SetActive(false);
    }

    public void UpdateFillRedLight(float timeLeft, float totalTime)
    {
        if (totalTime <= 0f)
            return;

        float fill = Mathf.Clamp01(timeLeft / totalTime);

        if (redLight.gameObject.activeSelf)
        {
            redLightFill.fillAmount = fill;
        }
        else if (greenLight.gameObject.activeSelf)
        {
            greenLightFill.fillAmount = fill;
        }
    }

}