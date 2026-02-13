using System;
using UnityEngine;

public static class AudioEvents
{
    public static event Action<string> OnBGMStarted;
    public static event Action OnBGMStopped;
    public static event Action<string, Vector3> OnSFXPlayed;
    public static event Action<float> OnVolumeChanged;
    
    public static void BGMStarted(string clipName) => OnBGMStarted?.Invoke(clipName);
    public static void BGMStopped() => OnBGMStopped?.Invoke();
    public static void SFXPlayed(string clipName, Vector3 position) => OnSFXPlayed?.Invoke(clipName, position);
    public static void VolumeChanged(float volume) => OnVolumeChanged?.Invoke(volume);
}