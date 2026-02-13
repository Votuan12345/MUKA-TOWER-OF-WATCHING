// ============= FlyingWorm.cs (Main Controller) =============
using UnityEngine;

public class FlyingWorm : MonoBehaviour
{
    [Header("Components")]
    [SerializeField] private WormMovement movement;
    [SerializeField] private WormDetection detection;
    [SerializeField] private WormAvoidance avoidance;
    [SerializeField] private WormAttack attack;
    [SerializeField] private Animator anim;
    
    [Header("Targets")]
    [SerializeField] private Transform player;
    
    private WormState currentState = WormState.Idle;
    private Vector3 moveDirection;
    
    private void Start()
    {
        if (player != null)
            attack.SetTarget(player);
        
        movement.StartRandomWander();
    }
    
    private void Update()
    {
        UpdateState();
        ExecuteState();
    }
    
    private void UpdateState()
    {
        if (player == null) return;
        
        bool canChase = detection.IsPlayerInRange(player.position) && 
                       !detection.IsPlayerInSafeZone(player.position);
        
        currentState = canChase ? WormState.Chase : WormState.Wander;
    }
    
    private void ExecuteState()
    {
        switch (currentState)
        {
            case WormState.Chase:
                ChasePlayer();
                break;
            case WormState.Wander:
                WanderAround();
                break;
        }
        
        movement.Rotate(moveDirection);
    }
    
    private void ChasePlayer()
    {
        Vector3 toPlayer = (player.position - transform.position).normalized;
        Vector3 avoid = avoidance.GetAvoidanceDirection(transform.position, toPlayer);
        
        moveDirection = (toPlayer + avoid).normalized;
        movement.Move(moveDirection, true);
        
        anim?.SetBool("Flying", true);
        
        if (attack.IsInAttackRange(player.position, transform.position))
        {
            attack.TryAttack();
        }
    }
    
    private void WanderAround()
    {
        Vector3 toTarget = (movement.RandomTarget - transform.position).normalized;
        Vector3 avoid = avoidance.GetAvoidanceDirection(transform.position, toTarget);
        
        moveDirection = (toTarget + avoid * 0.3f).normalized;
        movement.Move(moveDirection, false);
        
        anim?.SetBool("Flying", true);
    }
}
public enum WormState { Idle, Wander, Chase }
