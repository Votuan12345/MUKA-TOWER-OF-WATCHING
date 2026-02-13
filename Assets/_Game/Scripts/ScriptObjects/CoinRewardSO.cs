using UnityEngine;

[CreateAssetMenu(fileName = "CoinReward", menuName = "Game/Rewards/Coin")]
public class CoinRewardSO : RewardSO
{
    public int amount;
    
    public override void Grant()
    {
        // DataManager.Ins.AddCoins(amount);
        Debug.Log($"Granted {amount} coins!");
    }
}