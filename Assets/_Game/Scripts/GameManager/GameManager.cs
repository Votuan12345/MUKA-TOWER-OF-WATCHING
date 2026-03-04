using System.Collections;
using System.Collections.Generic;
using NHT;
using Sirenix.OdinInspector;
using UnityEngine;

public enum GameState
{
    SquidGame,
    Parkour
}

public class GameManager : Singleton<GameManager>
{
    [SerializeField] private NHTCharacterController characterController;
    [SerializeField] private Vector3 defaultPosition;
    [SerializeField] private CheckPointManager checkPointManager;
    [SerializeField] private RedLightGameManager redLightGameManager;
    [SerializeField] private CinemachinePathController previewCamera;
    public NHTCharacterController CharacterController => characterController;
    public GameState GameState = GameState.SquidGame;
    [SerializeField] private List<GameObject> botGameObjects = new List<GameObject>();
    void Start()
    {
        Application.targetFrameRate = 60;
        AudioManager.Ins.SetBGMVolume(DataManager.Ins.GetMusicState() ? 1 : 0);
        AudioManager.Ins.SetSFXVolume(DataManager.Ins.GetSoundState() ? 1 : 0);
        CustomManagerAds.Ins.OpenBanner();
        CustomManagerAds.Ins.UpdateMRecPosition();
        if (!DataManager.Ins.GetPlayerSquidGame())
        {
            previewCamera.StartMovement().Forget();
        }
        else
        {
            previewCamera.gameObject.SetActive(false);
            OnStartParkourGame();
            CheckPointManager.Ins.LoadSaveCheckPoint();

        }
    }

    void OnStartGame()
    {
        UIManager.Ins.OpenUI<UIGamePlay>();
        AudioManager.Ins.PlayBGM("Background");
    }

    public void OnStartSquidGame()
    {
        UIManager.Ins.OpenUI<UIGamePlay>();
        // AudioManager.Ins.PlayBGM("Background");
        redLightGameManager.OnStartGame();
        GameState = GameState.SquidGame;
    }

    public void OnStartParkourGame()
    {
        UIManager.Ins.OpenUI<UIGamePlay>();
        AudioManager.Ins.PlayBGM("Background");
        foreach (var bot in botGameObjects)
        {
            bot.SetActive(true);
        }
        GameState = GameState.Parkour;
        ParkourGameManager.Ins.StartParkourGame();
    }

    [Button]
    public void SetRebirthLevel(int level)
    {
        DataManager.Ins.SetCurrentRebirth(level);
    }

    [Button]
    public void LogCurrentRebirthLevel()
    {
        Debug.Log("CurrentRebirth __" + DataManager.Ins.GetCurrentRebirth());
    }

    public void SetCharecterInvincible(float duration)
    {
        characterController.BuffInvincible(duration);
    }
    
    public void SetCharacterJetPack(float duration)
    {
        characterController.GrantJetpack(duration);
    }

    public void SetCharacterRevive(bool revive)
    {
        if (characterController != null && revive)
        {
            characterController.ReviveAtHighestPosition(revive);
        }
        characterController.ResetLastStableHighestPosition();
        if (!revive)
        {
            // if (checkPointManager != null)
            // {
            //     checkPointManager.ResetToCheckpointBelowCharacter();
            // }
            if (checkPointManager != null)
            {
                checkPointManager.SetCharacterCurrentCheckPoint();
            }
        }

       
    }
    public void SetCharacterDefaultPosition()
    {
        if (characterController != null)
        {
            characterController.SetCharacterPosition(defaultPosition, true);
        }
    }
}