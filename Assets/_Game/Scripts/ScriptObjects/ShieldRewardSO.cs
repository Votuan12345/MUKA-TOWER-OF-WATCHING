using UnityEngine;

[CreateAssetMenu(fileName = "ShieldReward", menuName = "Game/Rewards/Shield")]
public class ShieldRewardSO : RewardSO
{
    public float duration = 10f;
    public override void Grant()
    {
        GameManager.Ins.SetCharecterInvincible(duration);
    }
}