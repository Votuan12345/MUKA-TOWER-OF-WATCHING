using UnityEngine;

[CreateAssetMenu(fileName = "BotData", menuName = "AI/BotData")]
public class SOBotData : ScriptableObject
{
    public float minSpeed;
    public float maxSpeed;
    public float health;
    public float detectionRange;
    public float attackSpeed;
    public float attackRange;
    public float recoveryTime;
    public float intelligence;
}