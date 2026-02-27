using System.Collections.Generic;
using System.Linq;
using UnityEngine;

public class ToggleVanishAction : MonoBehaviour, ISwitchAction
{
    [SerializeField] private List<VanishingPlatform> targetPlatforms;

    public void Execute()
    {
        bool isDisappearing = targetPlatforms.Any(x => x.IsDisappearing);
        
        foreach (var platform in targetPlatforms)
        {
            if (platform != null)
            {
                if (isDisappearing) platform.SetVisible();
                else platform.SetVanishing();
                //Debug.Log($"Instant vanish triggered for {platform.name}");
            }
        }
    }

    public void OnSwitchActivated(Switch sender)
    {
        //Debug.Log("InstantVanish action activated!");
    }
}