using System.Linq;
using UnityEngine;

public class BotAI : MonoBehaviour
{
    [Header("References")]
    [SerializeField] private DetectionArea detectionArea;
    [SerializeField] private Transform movePoint;
    [SerializeField] private Animator anim;
    
    [Header("Movement")]
    [SerializeField] private float moveSpeed = 3f;
    [SerializeField] private float rotateSpeed = 5f;
    [SerializeField] private float attackRange = 1.5f;

    private StateMachine stateMachine;
    
    public ICharacterIdentity CurrentTarget { get; private set; }
    public Transform MovePoint => movePoint;
    public float MoveSpeed => moveSpeed;
    public float RotateSpeed => rotateSpeed;
    public float AttackRange => attackRange;
    public DetectionArea DetectionArea => detectionArea;
    public StateMachine StateMachine => stateMachine;
    public Animator Anim => anim;

    private void Start()
    {
        InitializeStateMachine();
        
        if (detectionArea != null)
            detectionArea.OnTargetsChanged += OnTargetsChanged;
    }

    private void InitializeStateMachine()
    {
        stateMachine = new StateMachine();
        
        stateMachine.RegisterState(new BotIdleState(this));
        stateMachine.RegisterState(new BotChaseState(this));
        stateMachine.RegisterState(new BotAttackState(this));
        
        stateMachine.ChangeState<BotIdleState>();
    }
    
    private void Update()
    {
        stateMachine?.Update();
    }

    private void OnTargetsChanged()
    {
        CurrentTarget = FindNearestTarget();
        
        if (CurrentTarget != null && !CurrentTarget.IsKnocked)
        {
            stateMachine.ChangeState<BotChaseState>();
        }
        else if (!stateMachine.IsInState<BotIdleState>())
        {
            stateMachine.ChangeState<BotIdleState>();
        }
    }

    public ICharacterIdentity FindNearestTarget()
    {
        if (detectionArea == null || detectionArea.Targets.Count == 0)
            return null;

        return detectionArea.Targets
            .Where(t => t != null && !t.IsKnocked)
            .OrderBy(t => Vector3.Distance(transform.position, t.GetTransform().position))
            .FirstOrDefault();
    }

    public void MoveTowards(Vector3 targetPos)
    {
        Vector3 direction = (targetPos - transform.position).normalized;
        direction.y = 0;

        if (direction != Vector3.zero)
        {
            Quaternion targetRotation = Quaternion.LookRotation(direction);
            transform.rotation = Quaternion.Slerp(transform.rotation, targetRotation, rotateSpeed * Time.deltaTime);
        }

        Vector3 newPosition = Vector3.MoveTowards(
            movePoint != null ? movePoint.position : transform.position,
            targetPos,
            moveSpeed * Time.deltaTime
        );

        if (movePoint != null)
            movePoint.position = newPosition;
        else
            transform.position = newPosition;

        if (anim != null)
            anim.SetFloat("Speed", moveSpeed);
    }

    public void LookAt(Vector3 targetPos)
    {
        Vector3 direction = (targetPos - transform.position).normalized;
        direction.y = 0;

        if (direction != Vector3.zero)
        {
            Quaternion targetRotation = Quaternion.LookRotation(direction);
            transform.rotation = Quaternion.Slerp(transform.rotation, targetRotation, rotateSpeed * Time.deltaTime);
        }
    }

    private void OnDestroy()
    {
        if (detectionArea != null)
            detectionArea.OnTargetsChanged -= OnTargetsChanged;
    }

    private void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.red;
        Gizmos.DrawWireSphere(transform.position, attackRange);
    }
}