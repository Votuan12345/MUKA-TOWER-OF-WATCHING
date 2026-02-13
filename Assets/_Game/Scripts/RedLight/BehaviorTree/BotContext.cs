using NHT;
using UnityEngine;
using UnityEngine.AI;

public class BotContext
{
    public NavMeshAgent Agent;
    public BotProfile Profile;
    public NHTCharacterAnimationManager Animator;           
    public RedLightGameManager GameManager;
    public Transform FinishLine;
    public RedLightAudioManager AudioManager;
    public GameObject DeadParticle;

    public AIEntity AIEntity;
    // Một số biến nội bộ để lưu trạng thái giữa các frame:
    public float ReactionTimer = 0f;    // đếm ngược reactionDelay
    public bool IsReacting = false;     // đang chờ reactionDelay
    public bool IntendsToStop = false;  // kết quả sau khi reaction xong: dừng hay “liều” chạy khi đỏ
    public bool IsDead = false;
    public bool IsWandering = false;
    public float WanderTimer = 0f;       // Đếm delay giữa lần wander
    public Vector3 WanderTarget;   
    public bool HasFinishedRedReaction;
    public bool IsAtFinishLine = false;
    public void Reset()
    {
        ReactionTimer = 0f;
        IsReacting = false;
        IntendsToStop = false;
        IsDead = false;
        IsWandering = false;
        WanderTimer = 0f;
        WanderTarget = Vector3.zero;
        HasFinishedRedReaction = false;
        IsAtFinishLine = false;
    }

}