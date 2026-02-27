using UnityEngine;

public class StopVanishingAction : MonoBehaviour, ISwitchAction
{
    [SerializeField] private VanishingPlatform[] targetPlatforms;

    public void Execute()
    {
        foreach (var platform in targetPlatforms)
        {
            if (platform != null)
            {
                platform.SetVisible();
                //Debug.Log($"Stopped vanishing for {platform.name}");
            }
        }
    }

    public void OnSwitchActivated(Switch sender)
    {
        //Debug.Log("StopVanishing action activated!");
    }
}