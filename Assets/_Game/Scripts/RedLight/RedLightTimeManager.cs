using System.Collections;
using UnityEngine;

public class RedLightTimeManager : MonoBehaviour
{
    private float currentTime;
    private bool isCountingDown = false;
    private Coroutine countdownCoroutine;
    
    public System.Action<float> OnTimeUpdate;
    public System.Action OnTimeUp;
    
    public void StartCountdown(float duration, System.Action<float> onTimeUpdate = null, System.Action onTimeUp = null)
    {
        StopCountdown();
        
        currentTime = duration;
        isCountingDown = true;
        OnTimeUpdate = onTimeUpdate;
        OnTimeUp = onTimeUp;
        
        countdownCoroutine = StartCoroutine(CountdownRoutine());
    }
    
    public void StopCountdown()
    {
        isCountingDown = false;
        
        if (countdownCoroutine != null)
        {
            StopCoroutine(countdownCoroutine);
            countdownCoroutine = null;
        }
        
        OnTimeUpdate = null;
        OnTimeUp = null;
    }
    
    public void PauseCountdown()
    {
        isCountingDown = false;
    }
    
    public void ResumeCountdown()
    {
        if (countdownCoroutine != null && currentTime > 0)
        {
            isCountingDown = true;
        }
    }
    
    private IEnumerator CountdownRoutine()
    {
        Coroutine thisCoroutine = countdownCoroutine;

        while (currentTime > 0 && isCountingDown)
        {
            OnTimeUpdate?.Invoke(currentTime);
            
            yield return null;
            
            if (isCountingDown)
            {
                currentTime -= Time.deltaTime;
            }
        }
        
        if (isCountingDown)
        {
            currentTime = 0;
            OnTimeUpdate?.Invoke(currentTime);
            OnTimeUp?.Invoke();
        }
        if (countdownCoroutine == thisCoroutine)
        {
            isCountingDown = false;
            countdownCoroutine = null;
        }
    }
    
    public float GetRemainingTime()
    {
        return Mathf.Max(0f, currentTime);
    }
    
    public float GetRemainingTimeInSeconds()
    {
        return Mathf.Ceil(GetRemainingTime());
    }
    
    public bool IsCountingDown()
    {
        return isCountingDown;
    }
    
    public string GetFormattedTime()
    {
        float time = GetRemainingTime();
        int minutes = Mathf.FloorToInt(time / 60);
        int seconds = Mathf.FloorToInt(time % 60);
        return string.Format("{0:00}:{1:00}", minutes, seconds);
    }
    
    public string GetFormattedTimeWithMilliseconds()
    {
        float time = GetRemainingTime();
        int minutes = Mathf.FloorToInt(time / 60);
        int seconds = Mathf.FloorToInt(time % 60);
        int milliseconds = Mathf.FloorToInt((time % 1) * 100);
        return string.Format("{0:00}:{1:00}:{2:00}", minutes, seconds, milliseconds);
    }
    
    public void AddTime(float additionalTime)
    {
        if (isCountingDown)
        {
            currentTime += additionalTime;
        }
    }
    
    public void ReduceTime(float timeReduction)
    {
        if (isCountingDown)
        {
            currentTime = Mathf.Max(0, currentTime - timeReduction);
        }
    }
    
    public void SetTime(float newTime)
    {
        currentTime = newTime;
    }
    
    public bool IsTimeRunningOut(float threshold)
    {
        return GetRemainingTime() <= threshold;
    }
    
    public float GetTimePercentage(float totalTime)
    {
        return GetRemainingTime() / totalTime;
    }
}