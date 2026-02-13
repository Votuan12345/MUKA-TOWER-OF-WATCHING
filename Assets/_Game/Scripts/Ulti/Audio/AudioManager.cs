// ===== MAIN AUDIO MANAGER =====

using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Audio;

public class AudioManager : Singleton<AudioManager>
{
    [Header("Database")]
    [SerializeField] private AudioDatabase audioDatabase;
    
    [Header("Audio Mixer")]
    [SerializeField] private AudioMixer audioMixer;
    [SerializeField] private AudioMixerGroup bgmMixerGroup;
    [SerializeField] private AudioMixerGroup sfxMixerGroup;
    [SerializeField] private AudioMixerGroup voiceMixerGroup;
    [SerializeField] private AudioMixerGroup uiMixerGroup;
    
    [Header("Pool Settings")]
    [SerializeField] private int initialPoolSize = 15;
    [SerializeField] private int maxPoolSize = 50;
    
    [Header("Volume Settings")]
    [Range(0f, 1f)] public float masterVolume = 1f;
    [Range(0f, 1f)] public float bgmVolume = 1f;
    [Range(0f, 1f)] public float sfxVolume = 1f;
    [Range(0f, 1f)] public float voiceVolume = 1f;
    [Range(0f, 1f)] public float uiVolume = 1f;
    
    [Header("Mixer Parameters")]
    [SerializeField] private string masterVolumeParam = "MasterVolume";
    [SerializeField] private string bgmVolumeParam = "BGMVolume";
    [SerializeField] private string sfxVolumeParam = "SFXVolume";
    [SerializeField] private string voiceVolumeParam = "VoiceVolume";
    [SerializeField] private string uiVolumeParam = "UIVolume";
    
    // Pooling
    private Queue<PooledAudioSource> audioSourcePool;
    private List<PooledAudioSource> activeAudioSources;
    
    // BGM Management
    private PooledAudioSource currentBGM;
    private string currentBGMId;
    
    // Performance
    private float lastCleanupTime;
    private const float CLEANUP_INTERVAL = 2f;
    
    // Duplicate prevention
    private Dictionary<string, float> lastPlayedTimes;
    private Dictionary<string, PooledAudioSource> playingLoops;
    
    protected void Awake()
    {
        Initialize();
    }
    
    void Start()
    {
        ApplyAllVolumes();
        LoadVolumeSettings();
    }
    
    void Update()
    {
        if (Time.time - lastCleanupTime >= CLEANUP_INTERVAL)
        {
            CleanupFinishedSources();
            lastCleanupTime = Time.time;
        }
    }
    
    private void Initialize()
    {
        audioSourcePool = new Queue<PooledAudioSource>();
        activeAudioSources = new List<PooledAudioSource>();
        lastPlayedTimes = new Dictionary<string, float>();
        playingLoops = new Dictionary<string, PooledAudioSource>();
        
        // Pre-populate pool
        for (int i = 0; i < initialPoolSize; i++)
        {
            CreatePooledAudioSource();
        }
        
        lastCleanupTime = Time.time;
    }
    
    // ===== EASY TO USE PUBLIC METHODS =====
    
    /// <summary>
    /// Play any audio by ID with optional position and callback
    /// </summary>
    public PooledAudioSource Play(string audioId, Vector3 position = default, Action onFinished = null)
    {
        var clipData = audioDatabase?.GetClipData(audioId);
        if (clipData == null)
        {
            Debug.LogWarning($"Audio clip '{audioId}' not found!");
            return null;
        }
        
        return PlayClip(clipData, position, onFinished);
    }
    
    /// <summary>
    /// Play BGM with crossfade
    /// </summary>
    public void PlayBGM(string bgmId, bool crossfade = true, float fadeTime = 1f)
    {
        if (currentBGMId == bgmId && currentBGM != null && currentBGM.IsPlaying)
            return;
    
        var clipData = audioDatabase?.GetClipData(bgmId);
        if (clipData == null)
        {
            Debug.LogWarning($"BGM '{bgmId}' not found!");
            return;
        }
    
        // DỪNG HẲN BGM CŨ TRƯỚC
        if (currentBGM != null)
        {
            currentBGM.Stop(false); // LUÔN DỪNG NGAY, KHÔNG FADE
            ReturnToPool(currentBGM); // Return về pool ngay lập tức
            currentBGM = null;
            currentBGMId = string.Empty;
            AudioEvents.BGMStopped();
        }
    
        // SAU ĐÓ MỚI PHÁT BGM MỚI
        currentBGM = GetPooledAudioSource();
        if (currentBGM != null)
        {
            currentBGM.Play(clipData, Vector3.zero, bgmMixerGroup, () => {
                currentBGM = null;
                currentBGMId = string.Empty;
                AudioEvents.BGMStopped();
            });
        
            activeAudioSources.Add(currentBGM);
            currentBGMId = bgmId;
        
            if (crossfade)
            {
                currentBGM.SetVolume(0f, 0f);
                currentBGM.SetVolume(clipData.volume, fadeTime);
            }
        
            AudioEvents.BGMStarted(bgmId);
        }
    }
    
    /// <summary>
    /// Play SFX with duplicate prevention
    /// </summary>
    public PooledAudioSource PlaySFX(string sfxId, Vector3 position = default, float minInterval = 0.1f)
    {
        // Prevent spam
        if (minInterval > 0 && lastPlayedTimes.ContainsKey(sfxId))
        {
            if (Time.time - lastPlayedTimes[sfxId] < minInterval)
                return null;
        }
        
        var source = Play(sfxId, position);
        if (source != null)
        {
            lastPlayedTimes[sfxId] = Time.time;
            AudioEvents.SFXPlayed(sfxId, position);
        }
        
        return source;
    }
    
    /// <summary>
    /// Play looping sound (only one instance per ID)
    /// </summary>
    public PooledAudioSource PlayLoop(string loopId, Vector3 position = default)
    {
        // Stop existing loop
        if (playingLoops.ContainsKey(loopId))
        {
            StopLoop(loopId);
        }
        
        var source = Play(loopId, position, () => {
            playingLoops.Remove(loopId);
        });
        
        if (source != null)
        {
            playingLoops[loopId] = source;
        }
        
        return source;
    }
    
    /// <summary>
    /// Stop specific loop
    /// </summary>
    public void StopLoop(string loopId, bool fade = true)
    {
        if (playingLoops.TryGetValue(loopId, out var source))
        {
            source.Stop(fade);
            playingLoops.Remove(loopId);
        }
    }
    
    /// <summary>
    /// Play UI sound (always 2D, no duplicate prevention)
    /// </summary>
    public PooledAudioSource PlayUI(string uiId)
    {
        return Play(uiId);
    }
    
    // ===== VOLUME CONTROLS =====
    public void SetMasterVolume(float volume)
    {
        masterVolume = Mathf.Clamp01(volume);
        SetMixerVolume(masterVolumeParam, masterVolume);
        SaveVolumeSettings();
        AudioEvents.VolumeChanged(masterVolume);
    }
    
    public void SetBGMVolume(float volume)
    {
        bgmVolume = Mathf.Clamp01(volume);
        SetMixerVolume(bgmVolumeParam, bgmVolume);
        SaveVolumeSettings();
    }
    
    public void SetSFXVolume(float volume)
    {
        sfxVolume = Mathf.Clamp01(volume);
        SetMixerVolume(sfxVolumeParam, sfxVolume);
        SaveVolumeSettings();
    }
    
    // ===== UTILITY METHODS =====
    public void StopBGM(bool fade = true) => currentBGM?.Stop(fade);
    public void PauseBGM() => currentBGM?.Pause();
    public void ResumeBGM() => currentBGM?.Resume();
    
    public void StopAllSFX()
    {
        for (int i = activeAudioSources.Count - 1; i >= 0; i--)
        {
            var source = activeAudioSources[i];
            if (source != currentBGM)
            {
                source.Stop();
            }
        }
    }
    
    public void StopAll()
    {
        foreach (var source in activeAudioSources)
        {
            source.Stop();
        }
        activeAudioSources.Clear();
        currentBGM = null;
        currentBGMId = string.Empty;
    }
    
    public bool IsBGMPlaying() => currentBGM != null && currentBGM.IsPlaying;
    public string GetCurrentBGM() => currentBGMId;
    public int GetActiveSourceCount() => activeAudioSources.Count;
    
    // ===== INTERNAL METHODS =====
    private PooledAudioSource PlayClip(AudioClipData clipData, Vector3 position, Action onFinished)
    {
        var mixerGroup = GetMixerGroup(clipData.audioType);
        var pooledSource = GetPooledAudioSource();
        
        if (pooledSource != null)
        {
            pooledSource.Play(clipData, position, mixerGroup, onFinished);
            activeAudioSources.Add(pooledSource);
        }
        
        return pooledSource;
    }
    
    private AudioMixerGroup GetMixerGroup(AudioType audioType)
    {
        return audioType switch
        {
            AudioType.BGM => bgmMixerGroup,
            AudioType.SFX => sfxMixerGroup,
            AudioType.Voice => voiceMixerGroup,
            AudioType.UI => uiMixerGroup,
            _ => sfxMixerGroup
        };
    }
    
    private PooledAudioSource CreatePooledAudioSource()
    {
        GameObject audioObj = new GameObject("PooledAudioSource");
        audioObj.transform.SetParent(transform);
        
        PooledAudioSource pooledSource = audioObj.AddComponent<PooledAudioSource>();
        pooledSource.Initialize();
        audioSourcePool.Enqueue(pooledSource);
        
        return pooledSource;
    }
    
    private PooledAudioSource GetPooledAudioSource()
    {
        if (audioSourcePool.Count > 0)
        {
            return audioSourcePool.Dequeue();
        }
        
        if (activeAudioSources.Count < maxPoolSize)
        {
            return CreatePooledAudioSource();
        }
        
        // Reuse oldest non-BGM, non-looping source
        PooledAudioSource oldestSource = null;
        float oldestTime = float.MaxValue;
        
        foreach (var source in activeAudioSources)
        {
            if (source != currentBGM && !source.IsLooping && source.PlayStartTime < oldestTime)
            {
                oldestTime = source.PlayStartTime;
                oldestSource = source;
            }
        }
        
        if (oldestSource != null)
        {
            ReturnToPool(oldestSource);
            return oldestSource;
        }
        
        return null;
    }
    
    private void ReturnToPool(PooledAudioSource pooledSource)
    {
        if(!activeAudioSources.Contains(pooledSource)) return;
        activeAudioSources.Remove(pooledSource);
        pooledSource.Reset();
        audioSourcePool.Enqueue(pooledSource);
    }
    
    private void CleanupFinishedSources()
    {
        for (int i = activeAudioSources.Count - 1; i >= 0; i--)
        {
            if (activeAudioSources[i].IsFinished())
            {
                ReturnToPool(activeAudioSources[i]);
            }
        }
    }
    
    private void SetMixerVolume(string paramName, float volume)
    {
        if (audioMixer != null && !string.IsNullOrEmpty(paramName))
        {
            float dB = volume > 0 ? Mathf.Log10(volume) * 20 : -80f;
            audioMixer.SetFloat(paramName, dB);
        }
    }
    
    private void ApplyAllVolumes()
    {
        SetMixerVolume(masterVolumeParam, masterVolume);
        SetMixerVolume(bgmVolumeParam, bgmVolume);
        SetMixerVolume(sfxVolumeParam, sfxVolume);
        SetMixerVolume(voiceVolumeParam, voiceVolume);
        SetMixerVolume(uiVolumeParam, uiVolume);
    }
    
    private void SaveVolumeSettings()
    {
        // PlayerPrefs.SetFloat("AudioManager_MasterVolume", masterVolume);
        // PlayerPrefs.SetFloat("AudioManager_BGMVolume", bgmVolume);
        // PlayerPrefs.SetFloat("AudioManager_SFXVolume", sfxVolume);
        // PlayerPrefs.SetFloat("AudioManager_VoiceVolume", voiceVolume);
        // PlayerPrefs.SetFloat("AudioManager_UIVolume", uiVolume);
        // PlayerPrefs.Save();
    }
    
    private void LoadVolumeSettings()
    {
        // masterVolume = PlayerPrefs.GetFloat("AudioManager_MasterVolume", 1f);
        // bgmVolume = PlayerPrefs.GetFloat("AudioManager_BGMVolume", 1f);
        // sfxVolume = PlayerPrefs.GetFloat("AudioManager_SFXVolume", 1f);
        // voiceVolume = PlayerPrefs.GetFloat("AudioManager_VoiceVolume", 1f);
        // uiVolume = PlayerPrefs.GetFloat("AudioManager_UIVolume", 1f);
        //
        // ApplyAllVolumes();
    }
}