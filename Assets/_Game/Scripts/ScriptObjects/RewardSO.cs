using UnityEngine;

public abstract class RewardSO : ScriptableObject
{
    public string rewardName;
    public Sprite icon;
    public abstract void Grant();
}