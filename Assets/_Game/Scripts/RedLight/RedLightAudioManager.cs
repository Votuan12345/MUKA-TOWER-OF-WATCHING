using System;
using DG.Tweening;
using UnityEngine;

public class RedLightAudioManager : MonoBehaviour
{
    [SerializeField] private RedLightGameManager redLightGameManager;
    private bool isEndGameCountDown;

    private void OnValidate()
    {
        if (redLightGameManager == null)
        {
            if (TryGetComponent(out RedLightGameManager redLightGameManager))
            {
                this.redLightGameManager = redLightGameManager;
            }
            else Debug.Log("RedLightManager is null");
        }
    }

    private void OnEnable()
    {
        redLightGameManager.OnPreparationStart += PlaySoundCountDown;
        redLightGameManager.OnPreparationEnd += PlayStartGame;
        redLightGameManager.OnGameTimeUpdate += OnGameTimeCountDown;
        redLightGameManager.OnPreparationTimeUpdate += OnPreparation;
        redLightGameManager.OnRedLight += PlayRedLight;
        redLightGameManager.OnGreenLight += PlayGreenLight;
    }

    private void OnDisable()
    {
        redLightGameManager.OnPreparationStart -= PlaySoundCountDown;
        redLightGameManager.OnPreparationEnd -= PlayStartGame;
        redLightGameManager.OnGameTimeUpdate -= OnGameTimeCountDown;
        redLightGameManager.OnPreparationTimeUpdate -= OnPreparation;
        redLightGameManager.OnRedLight -= PlayRedLight;
        redLightGameManager.OnGreenLight -= PlayGreenLight;
    }

    private void PlayRedLight()
    {
        AudioManager.Ins.PlaySFX("ChangeLight");
        DOVirtual.DelayedCall(0.3f, () => AudioManager.Ins.PlaySFX("RedLight"));
    }

    private void PlayGreenLight()
    {
        AudioManager.Ins.PlaySFX("ChangeLight");
        DOVirtual.DelayedCall(0.3f, () => AudioManager.Ins.PlaySFX("GreenLight"));
    }

    public void PlayShootingSound()
    {
        AudioManager.Ins.PlaySFX("Shooting");
    }
    private void PlaySoundCountDown()
    {
        isEndGameCountDown = false;
        AudioManager.Ins.PlaySFX("CountDown");
        AudioManager.Ins.PlayBGM("SquidGameBG2");
    }

    private void PlayStartGame()
    {
        AudioManager.Ins.PlaySFX("StartGame");
        AudioManager.Ins.PlayBGM("SquidGameBG");
    }

    private void OnGameTimeCountDown(float time)
    {
        if (time <= 10)
        {
            if (!isEndGameCountDown)
            {
                AudioManager.Ins.PlaySFX("EndGame");
                isEndGameCountDown = true;
            }
            // else if (DataManager.GetVibrateState())
            // {
            //     HapticFeedback.LightFeedback();
            // }
        }
    }
    private void OnPreparation(float time)
    {
            // if (DataManager.GetVibrateState())
            // {
            //     HapticFeedback.LightFeedback();
            // }
    }
}