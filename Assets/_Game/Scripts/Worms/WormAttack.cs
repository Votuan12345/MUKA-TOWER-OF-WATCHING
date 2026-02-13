using UnityEngine;

public class WormAttack : MonoBehaviour
{
    [SerializeField] private float attackRange = 2f;
    [SerializeField] private float attackForce = 12f;
    [SerializeField] private float attackCooldown = 1.5f;
    [SerializeField] private float retreatDuration = 1f;
    
    private ICharacterIdentity target;
    private float lastAttackTime;
    private bool isRetreating;
    
    public void SetTarget(Transform playerTransform)
    {
        target = playerTransform.GetComponent<ICharacterIdentity>();
    }
    
    public bool IsInAttackRange(Vector3 targetPos, Vector3 myPos)
    {
        return (targetPos - myPos).sqrMagnitude < attackRange * attackRange;
    }
    
    public void TryAttack()
    {
        if (isRetreating || Time.time < lastAttackTime + attackCooldown) return;
        if (target == null || target.IsKnocked) return;
        
        target.TakeDamage(transform.position, attackForce);
        lastAttackTime = Time.time;
        
        StartRetreat();
    }
    
    private void StartRetreat()
    {
        isRetreating = true;
        Invoke(nameof(EndRetreat), retreatDuration);
    }
    
    private void EndRetreat()
    {
        isRetreating = false;
    }
}