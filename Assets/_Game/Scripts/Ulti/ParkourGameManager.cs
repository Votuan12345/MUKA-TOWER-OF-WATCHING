using System;
using System.Threading;
using Cysharp.Threading.Tasks;
using DG.Tweening;
using NHT;
using Sirenix.OdinInspector;
using UnityEngine;

public class ParkourGameManager : Singleton<ParkourGameManager>
{
    [Header("References")]
    [SerializeField] private DollNeckLookAt dollNeckLookAt;
    [SerializeField] private CheckPointManager checkPointManager;
    [SerializeField] private NHTCharacterController playerController;
    [SerializeField] private CharacterDeathCamera characterDeathCamera;
    [Header("Grace Period")]
    [SerializeField] private float redLightGracePeriod = 1f;
    [Header("Phase Settings")]
    [SerializeField] private ParkourPhase[] phases = new ParkourPhase[]
    {
        new ParkourPhase
        {
            startCheckpoint = 1,
            endCheckpoint = 10,
            greenDuration = 15f,
            minRedDuration = 2f,
            maxRedDuration = 2f
        },
        new ParkourPhase
        {
            startCheckpoint = 11,
            endCheckpoint = 20,
            greenDuration = 12f,
            minRedDuration = 2f,
            maxRedDuration = 4f
        },
        new ParkourPhase
        {
            startCheckpoint = 21,
            endCheckpoint = 25,
            greenDuration = 10f,
            minRedDuration = 3f,
            maxRedDuration = 5f
        }
    };

    public Action ChangeRedLight;
    public Action ChangeGreenLight;
    private bool isGracePeriod;
    private bool isRedLight;
    private CancellationTokenSource cts;

    private void OnDisable()
    {
        StopLightCycle();
    }
    public void CheckPlayerInput(bool isMoving)
    {
        if (isRedLight && !isGracePeriod && playerController != null && !playerController.IsKnockedOut() && isMoving)
        {
            KillPlayer();
        }
    }
    private void KillPlayer()
    {
        if (playerController != null && !playerController.IsKnockedOut() && !playerController.IsInvincible)
        {
            Vector3 knockbackDirection = playerController.transform.position;
            
            if (dollNeckLookAt != null)
            {
                knockbackDirection = dollNeckLookAt.transform.position;
            }

            AudioManager.Ins.PlaySFX("Shooting");
            playerController.TakeDamage(knockbackDirection, 10f);
            // characterDeathCamera.OnCharacterDeath();
            if (!UIManager.Ins.IsOpened<UIRevive>())
            {
                DOVirtual.DelayedCall(0.5f, () =>
                {
                    UIManager.Ins.OpenUI<UIRevive>();
                });
            }
            Debug.Log("Player caught moving during RED LIGHT!");
        }
    }
    [Button]
    public void StartParkourGame()
    {
        cts?.Cancel();
        cts?.Dispose();
        cts = new CancellationTokenSource();
        LightCycleAsync(cts.Token).Forget();
    }

    private async UniTaskVoid LightCycleAsync(CancellationToken token)
    {
        try
        {
            while (!token.IsCancellationRequested)
            {
                ParkourPhase currentPhase = GetCurrentPhase();

                // GREEN LIGHT
                await SetGreenLightAsync(currentPhase.greenDuration, token);

                // RED LIGHT
                float redDuration = UnityEngine.Random.Range(currentPhase.minRedDuration, currentPhase.maxRedDuration);
                await SetRedLightAsync(redDuration, token);
            }
        }
        catch (OperationCanceledException)
        {
            // Normal cancellation
        }
    }

    private ParkourPhase GetCurrentPhase()
    {
        int currentCheckpoint = checkPointManager.CurrentIndex + 1;

        foreach (var phase in phases)
        {
            if (currentCheckpoint >= phase.startCheckpoint && currentCheckpoint <= phase.endCheckpoint)
                return phase;
        }

        return phases[phases.Length - 1];
    }

    private async UniTask SetGreenLightAsync(float duration, CancellationToken token)
    {
        ChangeGreenLight?.Invoke();
        isRedLight = false;
        isGracePeriod = false;
        UIManager.Ins.GetUI<UIGamePlay>().SetRedGreenLight(false);
        AudioManager.Ins.PlaySFX("GreenLight");
        if (dollNeckLookAt != null)
        {
            dollNeckLookAt.rotationOffset.y = 180f;
        }

        // Update fill over time
        float elapsed = 0f;
        while (elapsed < duration && !token.IsCancellationRequested)
        {
            float timeLeft = duration - elapsed;
            UIManager.Ins.GetUI<UIGamePlay>().UpdateFillRedLight(timeLeft, duration);

            await UniTask.Yield(token);
            elapsed += Time.deltaTime;
        }
    }

    private async UniTask SetRedLightAsync(float duration, CancellationToken token)
    {
        ChangeRedLight?.Invoke();
        isRedLight = true;
        isGracePeriod = true;
        UIManager.Ins.GetUI<UIGamePlay>().SetRedGreenLight(true);
        AudioManager.Ins.PlaySFX("RedLight");

        if (dollNeckLookAt != null)
        {
            dollNeckLookAt.rotationOffset.y = 0f;
        }
        float totalElapsed = 0f;

        while (totalElapsed < redLightGracePeriod && !token.IsCancellationRequested)
        {
            float timeLeft = duration - totalElapsed;
            UIManager.Ins.GetUI<UIGamePlay>().UpdateFillRedLight(timeLeft, duration);

            await UniTask.Yield(token);
            totalElapsed += Time.deltaTime;
        }

        isGracePeriod = false;

        while (totalElapsed < duration && !token.IsCancellationRequested)
        {
            float timeLeft = duration - totalElapsed;
            UIManager.Ins.GetUI<UIGamePlay>().UpdateFillRedLight(timeLeft, duration);

            await UniTask.Yield(token);
            totalElapsed += Time.deltaTime;
        }
    }

    private void StopLightCycle()
    {
        cts?.Cancel();
        cts?.Dispose();
        cts = null;
        isGracePeriod = false;
        isRedLight = false;

        // Reset UI
        UIManager.Ins.GetUI<UIGamePlay>().SetRedGreenFalse();
    }

    public bool IsRedLight() => isRedLight;

    private void OnDestroy()
    {
        StopLightCycle();
    }
}

[System.Serializable]
public struct ParkourPhase
{
    public int startCheckpoint;
    public int endCheckpoint;
    public float greenDuration;
    public float minRedDuration;
    public float maxRedDuration;
}