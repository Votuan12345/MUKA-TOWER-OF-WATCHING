// ===== IMPROVED POOLED AUDIO SOURCE =====

using System;
using System.Collections;
using UnityEngine;
using UnityEngine.Audio;

public class PooledAudioSource : MonoBehaviour
{
    [SerializeField] private AudioSource audioSource;
    public AudioSource AudioSource => audioSource;
    
    public bool IsPlaying => audioSource != null && audioSource.isPlaying;
    public bool IsLooping { get; private set; }
    public float PlayStartTime { get; private set; }
    public string CurrentClipId { get; private set; }
    
    private Coroutine fadeCoroutine;
    private Action onFinishedCallback;
    
    public void Initialize()
    {
        audioSource = GetComponent<AudioSource>();
        if (audioSource == null)
            audioSource = gameObject.AddComponent<AudioSource>();
        Reset();
    }
    
    public void Reset()
    {
        if (fadeCoroutine != null)
        {
            StopCoroutine(fadeCoroutine);
            fadeCoroutine = null;
        }
        
        IsLooping = false;
        PlayStartTime = 0f;
        CurrentClipId = string.Empty;
        onFinishedCallback = null;
        
        if (audioSource != null)
        {
            audioSource.Stop();
            audioSource.clip = null;
            audioSource.loop = false;
            audioSource.volume = 1f;
            audioSource.pitch = 1f;
            audioSource.spatialBlend = 0f;
            audioSource.maxDistance = 50f;
            audioSource.priority = 128;
            audioSource.outputAudioMixerGroup = null;
        }
    }
    
    public void Play(AudioClipData clipData, Vector3 position, AudioMixerGroup mixerGroup, Action onFinished = null)
    {
        if (audioSource == null || clipData == null) return;
        
        var clip = clipData.GetRandomClip();
        if (clip == null) return;
        
        audioSource.clip = clip;
        audioSource.volume = clipData.volume;
        audioSource.pitch = clipData.GetRandomPitch();
        audioSource.loop = clipData.loop;
        audioSource.spatialBlend = clipData.is3D ? 1f : 0f;
        audioSource.maxDistance = clipData.maxDistance;
        audioSource.priority = (int)clipData.priority;
        audioSource.outputAudioMixerGroup = mixerGroup;
        
        transform.position = position;
        audioSource.Play();
        
        IsLooping = clipData.loop;
        PlayStartTime = Time.time;
        CurrentClipId = clipData.id;
        onFinishedCallback = onFinished;
    }
    
    public void Stop(bool fade = false, float fadeTime = 0.5f)
    {
        if (fade && audioSource != null && audioSource.isPlaying)
        {
            fadeCoroutine = StartCoroutine(FadeOut(fadeTime));
        }
        else
        {
            audioSource?.Stop();
            onFinishedCallback?.Invoke();
            Reset();
        }
    }
    
    public void Pause() => audioSource?.Pause();
    public void Resume() => audioSource?.UnPause();
    
    public void SetVolume(float volume, float fadeTime = 0f)
    {
        if (audioSource == null) return;
        
        if (fadeTime > 0)
        {
            if (fadeCoroutine != null) StopCoroutine(fadeCoroutine);
            fadeCoroutine = StartCoroutine(FadeVolume(volume, fadeTime));
        }
        else
        {
            audioSource.volume = volume;
        }
    }
    
    private IEnumerator FadeOut(float fadeTime)
    {
        float startVolume = audioSource.volume;
        float elapsedTime = 0f;
        
        while (elapsedTime < fadeTime && audioSource != null)
        {
            elapsedTime += Time.deltaTime;
            audioSource.volume = Mathf.Lerp(startVolume, 0f, elapsedTime / fadeTime);
            yield return null;
        }
        
        audioSource?.Stop();
        onFinishedCallback?.Invoke();
        Reset();
    }
    
    private IEnumerator FadeVolume(float targetVolume, float fadeTime)
    {
        float startVolume = audioSource.volume;
        float elapsedTime = 0f;
        
        while (elapsedTime < fadeTime && audioSource != null)
        {
            elapsedTime += Time.deltaTime;
            audioSource.volume = Mathf.Lerp(startVolume, targetVolume, elapsedTime / fadeTime);
            yield return null;
        }
        
        if (audioSource != null)
            audioSource.volume = targetVolume;
    }
    
    public bool IsFinished()
    {
        return !IsLooping && (!audioSource.isPlaying || (Time.time - PlayStartTime) >= audioSource.clip.length);
    }
}