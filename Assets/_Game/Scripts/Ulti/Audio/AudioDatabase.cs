// ===== AUDIO ENUMS =====

using System.Collections.Generic;
using UnityEngine;

public enum AudioType
{
    BGM,
    SFX,
    Voice,
    UI
}

public enum AudioPriority
{
    Low = 0,
    Normal = 128,
    High = 256
}

// ===== SCRIPTABLE OBJECT FOR AUDIO CLIPS =====
[System.Serializable]
public class AudioClipData
{
    public string id;
    public AudioClip clip;
    [Range(0f, 1f)] public float volume = 1f;
    [Range(0.1f, 3f)] public float pitch = 1f;
    [Range(0f, 3f)] public float pitchVariation = 0f;
    public bool loop = false;
    public bool is3D = false;
    [Range(0f, 500f)] public float maxDistance = 50f;
    public AudioPriority priority = AudioPriority.Normal;
    public AudioType audioType = AudioType.SFX;
    
    // Random variations
    public AudioClip[] variations;
    
    public AudioClip GetRandomClip()
    {
        if (variations != null && variations.Length > 0)
        {
            var allClips = new List<AudioClip> { clip };
            allClips.AddRange(variations);
            return allClips[UnityEngine.Random.Range(0, allClips.Count)];
        }
        return clip;
    }
    
    public float GetRandomPitch()
    {
        return pitchVariation > 0 ? pitch + UnityEngine.Random.Range(-pitchVariation, pitchVariation) : pitch;
    }
}

[CreateAssetMenu(fileName = "AudioDatabase", menuName = "Audio/Audio Database")]
public class AudioDatabase : ScriptableObject
{
    [SerializeField] private List<AudioClipData> audioClips = new List<AudioClipData>();
    private Dictionary<string, AudioClipData> clipMap;
    
    private void OnEnable()
    {
        BuildClipMap();
    }
    
    private void BuildClipMap()
    {
        clipMap = new Dictionary<string, AudioClipData>();
        foreach (var clipData in audioClips)
        {
            if (!string.IsNullOrEmpty(clipData.id))
                clipMap[clipData.id] = clipData;
        }
    }
    
    public AudioClipData GetClipData(string id)
    {
        if (clipMap == null) BuildClipMap();
        return clipMap.TryGetValue(id, out var clipData) ? clipData : null;
    }
    
    public List<AudioClipData> GetClipsByType(AudioType type)
    {
        return audioClips.FindAll(c => c.audioType == type);
    }
}