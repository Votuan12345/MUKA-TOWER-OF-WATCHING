using UnityEngine;

public class InstantVanishAction : MonoBehaviour, ISwitchAction
{
    [SerializeField] private VanishingPlatform[] targetPlatforms;

    public void Execute()
    {
        foreach (var platform in targetPlatforms)
        {
            if (platform != null)
            {
                platform.SetVanishing();
                Debug.Log($"Instant vanish triggered for {platform.name}");
            }
        }
    }

    public void OnSwitchActivated(Switch sender)
    {
        Debug.Log("InstantVanish action activated!");
    }
}