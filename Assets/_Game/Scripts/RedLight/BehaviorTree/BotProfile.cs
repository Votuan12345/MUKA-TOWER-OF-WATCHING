using UnityEngine;

[CreateAssetMenu(fileName = "BotProfile", menuName = "RedLight/BehaviorTree/Bot Profile", order = 0)]
public class BotProfile : ScriptableObject
{
    [Header("Random Speed (min → max)")]
    [Tooltip("Tốc độ tối thiểu")]
    public float minSpeed = 2.5f;

    [Tooltip("Tốc độ tối đa")]
    public float maxSpeed = 3.5f;

    [Header("Reaction / Intelligence")]
    [Tooltip("Thời gian trễ (giây) để bot phản ứng khi đèn đổi xanh/đỏ")]
    public float reactionDelay = 0.5f;

    [Range(0f, 1f)]
    [Tooltip("Xác suất bot sẽ dừng hẳn khi đèn đỏ (0 = không bao giờ dừng, 1 = luôn dừng)")]
    public float stopProbabilityOnRed = 0.8f;

    [Header("Wander Settings")]
    [Tooltip("Bán kính (units) bot sẽ đi lang thang khi chưa chạy hoặc đã đến đích")]
    public float wanderRadius = 2f;

    [Tooltip("Thời gian (giây) bot sẽ chờ trước khi chọn điểm wander mới")]
    public float wanderDelay = 1f;
}