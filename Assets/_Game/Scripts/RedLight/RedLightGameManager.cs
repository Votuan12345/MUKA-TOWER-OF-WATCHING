using System.Collections;
using System.Collections.Generic;
using DG.Tweening;
using NHT;
using Sirenix.OdinInspector;
using UnityEngine;
using UnityEngine.UIElements;

public class RedLightGameManager : MonoBehaviour
{
    [Header("Game Settings")]
    public float preparationTime = 5f;
    public float gameTime = 60f;
    public int minLightChanges = 5;
    public int maxLightChanges = 12;
    public float greenTime = 6f;
    public float redTime = 2f;
    
    [Header("Game State")]
    public bool isGameActive = false;
    public bool isPreparationPhase = true;
    public bool isGreenLight = false;
    public bool isRedLight = false;
    public bool isGameOver = false;
    
    [Header("Camera")]
    public NHTCharacterCamera CharacterCamera;
    
    [Header("Events")]
    public System.Action OnGameStart;
    public System.Action OnPreparationStart;
    public System.Action OnPreparationEnd;
    public System.Action OnGreenLight;
    public System.Action OnRedLight;
    public System.Action OnGameWin;
    public System.Action OnGameLose;
    public System.Action<float> OnPreparationTimeUpdate;
    public System.Action<float> OnGameTimeUpdate;
    public System.Action<float, float> OnLightTimeUpdate;
    public NHTCharacterController NhtCharacterController;
    public SquidGameDoor SquidGameDoor;
    public Transform point;
    private RedLightTimeManager timeManager;
    private Coroutine lightControlCoroutine;
    private float currentLightDuration = 0f; 
    private float currentLightTimeLeft = 0f;
    private bool isCountingLightTime = false;  
    private bool playerReachedGoal = false;
    
    [SerializeField] private List<BotBehaviorTreeRunner> botBehaviorTreeRunners = new List<BotBehaviorTreeRunner>();
    private void Awake()
    {
        timeManager = GetComponent<RedLightTimeManager>();
        if (timeManager == null)
            timeManager = gameObject.AddComponent<RedLightTimeManager>();
      
    }

    public void OpenGame()
    {
        foreach (var bot in botBehaviorTreeRunners)
        {
            bot.gameObject.SetActive(true);
        }
    }
    public void CloseGame()
    {
        if(!SquidGameDoor.IsOpen) return;
        foreach (var bot in botBehaviorTreeRunners)
        {
            bot.gameObject.SetActive(false);
        }
        SquidGameDoor.CloseDoor();
    }
    public void ResetBotBehaviorTreeRunners()
    {
        foreach (var bot in botBehaviorTreeRunners)
        {
            bot.ResetBehaviorTree();
        }
    }
    [Button]
    public void OnStartGame()
    {
        InitializeGame();
        NhtCharacterController.TransitionToState(CharacterState.Default);
        UIManager.Ins.GetUI<UIGamePlay>().SetRedGreenFalse();
        UIManager.Ins.GetUI<UIGamePlay>().timeText.gameObject.SetActive(true);
        NhtCharacterController.SetCharacterPosition(point.transform.position, true);
        
        // fix bug 1
        CharacterCamera.SetCameraStartGame();
    }
    private void Update()
    {
        if (isGameActive && !isGameOver && !isPreparationPhase && isCountingLightTime)
        {
            currentLightTimeLeft -= Time.deltaTime;
            if (currentLightTimeLeft < 0f) currentLightTimeLeft = 0f;

            OnLightTimeUpdate?.Invoke(currentLightTimeLeft, currentLightDuration);

            if (currentLightTimeLeft <= 0f)
            {
                isCountingLightTime = false;
            }
        }
    }
    public void InitializeGame()
    {
        isGameActive = false;
        isPreparationPhase = true;
        isGreenLight = false;
        isRedLight = false;
        isGameOver = false;
        playerReachedGoal = false;
        
        // Show Tut
        GameManager.Ins.ShowTutLuckyBox();
        
        StartPreparationPhase();
        GameManager.Ins.GameState = GameState.SquidGame;
    }
    
    public void StartPreparationPhase()
    {
        isPreparationPhase = true;
        OnPreparationStart?.Invoke();
        
        timeManager.StartCountdown(preparationTime, 
            (timeLeft) => OnPreparationTimeUpdate?.Invoke(timeLeft),
            () => EndPreparationPhase());
    }
    
    private void EndPreparationPhase()
    {
        isPreparationPhase = false;
        OnPreparationEnd?.Invoke();
        StartGame();
    }
    
    public void StartGame()
    {
        if (isGameOver) return;
        
        isGameActive = true;
        OnGameStart?.Invoke();
        
        // Bắt đầu đếm thời gian game
        timeManager.StartCountdown(gameTime,
            (timeLeft) => OnGameTimeUpdate?.Invoke(timeLeft),
            () => GameTimeUp());
        
        // Bắt đầu điều khiển đèn
        lightControlCoroutine = StartCoroutine(LightControlLoop());
    }
    
    private IEnumerator LightControlLoop()
    {
        // Lặp vô hạn cho đến khi game kết thúc
        while (isGameActive && !isGameOver)
        {
            // --- Chu kỳ ĐÈN XANH ---
            currentLightDuration = greenTime;
            currentLightTimeLeft = greenTime;
            isCountingLightTime = true;
            SetGreenLight();
            yield return new WaitForSeconds(greenTime);
            
            if (!isGameActive || isGameOver) break;
            
            // --- Chu kỳ ĐÈN ĐỎ ---
            currentLightDuration = redTime;
            currentLightTimeLeft = redTime;
            isCountingLightTime = true;
            SetRedLight();
            yield return new WaitForSeconds(redTime);
        }
    }
    
    private void SetGreenLight()
    {
        if (isGameOver) return;
        
        isGreenLight = true;
        isRedLight = false;
        OnGreenLight?.Invoke();
        //Debug.Log("GREEN LIGHT - Di chuyển được!");
    }
    
    private void SetRedLight()
    {
        if (isGameOver) return;
        
        isGreenLight = false;
        isRedLight = true;
        OnRedLight?.Invoke();
        //Debug.Log("RED LIGHT - Dừng lại!");
    }
    
    public void PlayerMovedDuringRedLight()
    {
        if (!isGameActive || isGameOver || isGreenLight) return;
        
        Debug.Log("Player moved during red light - Game Over!");
        GameOver(false);
    }
    
    public void PlayerReachedGoal()
    {
        if (!isGameActive || isGameOver) return;
        
        playerReachedGoal = true;
        Debug.Log("Player reached goal - You Win!");
        GameOver(true);
    }
    
    private void GameTimeUp()
    {
        if (isGameOver) return;
        
        if (playerReachedGoal)
        {
            GameOver(true);
        }
        else
        {
            Debug.Log("Time's up - Game Over!");
            GameOver(false);
        }
    }
    
    private void GameOver(bool won)
    {
        isGameOver = true;
        isGameActive = false;
        
        if (lightControlCoroutine != null)
        {
            StopCoroutine(lightControlCoroutine);
        }
        
        timeManager.StopCountdown();
        UIManager.Ins.GetUI<UIGamePlay>().SetRedGreenFalse();
        UIManager.Ins.GetUI<UIGamePlay>().timeText.gameObject.SetActive(false);
        if (won)
        {
            OnGameWin?.Invoke();
            
            //SquidGameDoor.OpenDoor();
            GameManager.Ins.OnStartParkourGame();
            DataManager.Ins.SetPlayerSquidGame(true);
        }
        else
        {
            OnGameLose?.Invoke();
            RestartGame();
        }
    }
    
    public void RestartGame()
    {
        if (lightControlCoroutine != null)
        {
            StopCoroutine(lightControlCoroutine);
        }
        
        timeManager.StopCountdown();
        // InitializeGame()
        OnStartGame();
        OpenGame();
        ResetBotBehaviorTreeRunners();
    }
    
    // Getter methods để UI có thể truy cập
    public float GetRemainingTime()
    {
        return timeManager.GetRemainingTime();
    }
    private int nextProfileIndex = 0;
    private int nextFinishLineIndex = 0;
    
    public int GetNextProfileIndex(int totalProfiles)
    {
        if (totalProfiles <= 0) return 0;
        int idx = nextProfileIndex;
        nextProfileIndex = (nextProfileIndex + 1) % totalProfiles;
        return idx;
    }

   
    public int GetNextFinishLineIndex(int totalFinishLines)
    {
        if (totalFinishLines <= 0) return 0;
        int idx = nextFinishLineIndex;
        nextFinishLineIndex = (nextFinishLineIndex + 1) % totalFinishLines;
        return idx;
    }
}