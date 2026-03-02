using UnityEngine;
using UnityEngine.AI;
using System.Collections;
using System;
using System.Collections.Generic;
using NHT;
using Unity.AI.Navigation;

public enum OffMeshLinkMoveMethod
{
    Teleport,
    NormalSpeed,
    Parabola,
    Curve,
    Ladder,
    JumpFast,
    RightCurveJump,
    LeftCurveJump,
    BackCurveJump,
    HighJump
}

[RequireComponent(typeof(NavMeshAgent))]
public class AgentLinkMover : MonoBehaviour
{
    [field: SerializeField]
    public OffMeshLinkMoveMethod DefaultMoveMethod { get; private set; } = OffMeshLinkMoveMethod.Parabola;

    [field: SerializeField] public AnimationCurve Curve { get; private set; } = new();

    [field: SerializeField, Range(0, 5)]
    public float ParabolaHeight { get; private set; } = 8f;
    
    [field: SerializeField, Range(0, 10)]
    public float RightCurveDistance { get; private set; } = 3f;

    [field: SerializeField, Range(0, 5)]
    public float RightCurveHeight { get; private set; } = 2f;

    [field: SerializeField, Range(0.1f, 3f)]
    public float RightCurveSpeedMultiplier { get; private set; } = 1f;

    [field: SerializeField, Range(0, 10)]
    public float LeftCurveDistance { get; private set; } = 3f;

    [field: SerializeField, Range(0, 5)]
    public float LeftCurveHeight { get; private set; } = 2f;

    [field: SerializeField, Range(0.1f, 3f)]
    public float LeftCurveSpeedMultiplier { get; private set; } = 1f;

    [field: SerializeField, Range(0, 10)]
    public float BackCurveDistance { get; private set; } = 2f;

    [field: SerializeField, Range(0, 5)]
    public float BackCurveHeight { get; private set; } = 3f;

    [field: SerializeField, Range(0.1f, 3f)]
    public float BackCurveSpeedMultiplier { get; private set; } = 1f;
    
    [field: SerializeField, Range(1, 10)]
    public float JumpHeight { get; private set; } = 5f;

    [SerializeField] private List<LinkTraversalConfiguration> NavMeshLinkTraversalTypes = new();

    public delegate void LinkEvent(OffMeshLinkMoveMethod moveMethod);
    public event LinkEvent OnLinkStart;
    public event LinkEvent OnLinkEnd;
    
    private NavMeshAgent Agent;
    private NHTCharacterAnimationManager animationManager;
    private Coroutine CheckLinkCoroutine;

    void Awake()
    {
        Agent = GetComponent<NavMeshAgent>();
        animationManager = GetComponentInChildren<NHTCharacterAnimationManager>();
    }

    void OnEnable()
    {
        if (CheckLinkCoroutine != null) StopCoroutine(CheckLinkCoroutine);
        CheckLinkCoroutine = StartCoroutine(CheckForLink());
    }

    private void OnDisable()
    {
        if (CheckLinkCoroutine != null) StopCoroutine(CheckLinkCoroutine);
        animationManager.ChangeLadderState(false);
        animationManager.UpdateLadderSpeed(1);
        animationManager.OnFalling();
    }

    private IEnumerator CheckForLink()
    {
        Agent.autoTraverseOffMeshLink = false;
        while (true)
        {
            if (!Agent.isOnOffMeshLink)
            {
                yield return null;
                continue;
            }

            OffMeshLinkData data = Agent.currentOffMeshLinkData;
            NavMeshLink link = (NavMeshLink)Agent.navMeshOwner;
            int areaType = link.area;
            
            // NavMeshPath path = Agent.path;
            // Vector3 nextWaypoint = path.status == NavMeshPathStatus.PathComplete ? path.corners[0] : Agent.destination;
            //Fix Bug: Out index
            NavMeshPath path = Agent.path;

            Vector3 nextWaypoint;

            if (path.status == NavMeshPathStatus.PathComplete && 
                path.corners != null && 
                path.corners.Length > 0)
            {
                nextWaypoint = path.corners[0];
            }
            else
            {
                nextWaypoint = Agent.destination;
            }
            
            if (Vector3.Distance(data.endPos, nextWaypoint) < Vector3.Distance(data.startPos, nextWaypoint))
            {
                LinkTraversalConfiguration config = NavMeshLinkTraversalTypes.Find(t => t.AreaType == areaType);
                OffMeshLinkMoveMethod method = config?.MoveMethod ?? DefaultMoveMethod;
                OnLinkStart?.Invoke(method);
                
                float distance = Vector3.Distance(data.startPos, data.endPos);
                float duration = distance / Agent.speed;
                bool isGoingForward = Vector3.Distance(Agent.transform.position, data.startPos) < 
                                      Vector3.Distance(Agent.transform.position, data.endPos);

                switch (method)
                {
                    case OffMeshLinkMoveMethod.NormalSpeed:
                        yield return MoveAtNormalSpeed();
                        break;
                    case OffMeshLinkMoveMethod.Parabola:
                        yield return MoveParabola(duration);
                        break;
                    case OffMeshLinkMoveMethod.HighJump:
                        yield return HighJump(duration);
                        break;
                    case OffMeshLinkMoveMethod.Curve:
                        yield return MoveCurve(duration);
                        break;
                    case OffMeshLinkMoveMethod.Ladder:
                        yield return MoveLadder(data);
                        break;
                    case OffMeshLinkMoveMethod.JumpFast:
                        yield return MoveFastJump(duration);
                        break;
                    case OffMeshLinkMoveMethod.RightCurveJump:
                        yield return isGoingForward ? MoveRightCurveJump(duration) : MoveLeftCurveJump(duration);
                        break;
                    case OffMeshLinkMoveMethod.LeftCurveJump:
                        yield return isGoingForward ? MoveLeftCurveJump(duration) : MoveRightCurveJump(duration);
                        break;
                    case OffMeshLinkMoveMethod.BackCurveJump:
                        yield return MoveBackCurveJump(duration);
                        break;
                    case OffMeshLinkMoveMethod.Teleport:
                    default:
                        break;
                }

                OnLinkEnd?.Invoke(method);
            }

            if (Agent.enabled) Agent.CompleteOffMeshLink();
            yield return null;
        }
    }

    private IEnumerator MoveAtNormalSpeed()
    {
        Vector3 endPos = Agent.currentOffMeshLinkData.endPos + Vector3.up * Agent.baseOffset;
        while (Vector3.Distance(Agent.transform.position, endPos) > Agent.stoppingDistance)
        {
            Agent.transform.position = Vector3.MoveTowards(Agent.transform.position, endPos, Agent.speed * Time.deltaTime);
            yield return null;
        }
    }

    private IEnumerator MoveParabola(float duration)
    {
        animationManager.OnJump();
        OffMeshLinkData data = Agent.currentOffMeshLinkData;
        Vector3 startPos = Agent.transform.position;
        Vector3 endPos = data.endPos + Vector3.up * Agent.baseOffset;
        
        yield return LookAtTargetForward(endPos - startPos);
        yield return MoveWithVerticalOffset(startPos, endPos, duration, t => ParabolaHeight * (t - t * t));
        animationManager.OnFalling();
    }

    private IEnumerator HighJump(float duration)
    {
        animationManager.OnJump();
        OffMeshLinkData data = Agent.currentOffMeshLinkData;
        Vector3 startPos = Agent.transform.position;
        Vector3 endPos = data.endPos + Vector3.up * Agent.baseOffset;
        
        yield return LookAtTargetForward(endPos - startPos);
        yield return MoveWithVerticalOffset(startPos, endPos, duration, t => JumpHeight * (t - t * t));
        animationManager.OnFalling();
    }
    
    private IEnumerator MoveCurve(float duration)
    {
        OffMeshLinkData data = Agent.currentOffMeshLinkData;
        Vector3 startPos = Agent.transform.position;
        Vector3 endPos = data.endPos + Vector3.up * Agent.baseOffset;
        
        yield return LookAtTargetForward(endPos - startPos);
        yield return MoveWithVerticalOffset(startPos, endPos, duration, t => Curve.Evaluate(t));
    }

    private IEnumerator MoveFastJump(float duration)
    {
        animationManager.OnJump();
        OffMeshLinkData data = Agent.currentOffMeshLinkData;
        Vector3 startPos = Agent.transform.position;
        Vector3 endPos = data.endPos + Vector3.up * Agent.baseOffset;
        
        yield return LookAtTargetForward(endPos - startPos);
        yield return MoveWithVerticalOffset(startPos, endPos, duration / 1.5f, t => ParabolaHeight * (t - t * t));
        animationManager.OnFalling();

        Agent.transform.position = endPos;
    }

    private IEnumerator MoveRightCurveJump(float duration)
    {
        animationManager.OnJump();
        OffMeshLinkData data = Agent.currentOffMeshLinkData;
        Vector3 startPos = Agent.transform.position;
        Vector3 endPos = data.endPos + Vector3.up * Agent.baseOffset;
        
        Vector3 forward = (endPos - startPos).normalized;
        Vector3 right = Vector3.Cross(Vector3.up, forward).normalized;
        
        float adjustedDuration = duration / RightCurveSpeedMultiplier;
        float t = 0f;
        
        while (t < 1f)
        {
            float curveProgress = t;
            float rightOffset = RightCurveDistance * Mathf.Sin(curveProgress * Mathf.PI);
            float heightOffset = RightCurveHeight * Mathf.Sin(curveProgress * Mathf.PI);
            
            Vector3 basePos = Vector3.Lerp(startPos, endPos, curveProgress);
            Vector3 finalPos = basePos + right * rightOffset + Vector3.up * heightOffset;
            
            Vector3 moveDirection = (finalPos - Agent.transform.position).normalized;
            if (moveDirection != Vector3.zero)
            {
                Quaternion targetRotation = Quaternion.LookRotation(new Vector3(moveDirection.x, 0, moveDirection.z));
                Agent.transform.rotation = Quaternion.Slerp(Agent.transform.rotation, targetRotation, Time.deltaTime * 8f);
            }
            
            Agent.transform.position = finalPos;
            t += Time.deltaTime / adjustedDuration;
            yield return null;
        }
        animationManager.OnFalling();
        Agent.transform.position = endPos;
    }

    private IEnumerator MoveLeftCurveJump(float duration)
    {
        animationManager.OnJump();
        OffMeshLinkData data = Agent.currentOffMeshLinkData;
        Vector3 startPos = Agent.transform.position;
        Vector3 endPos = data.endPos + Vector3.up * Agent.baseOffset;
        
        Vector3 forward = (endPos - startPos).normalized;
        Vector3 left = -Vector3.Cross(Vector3.up, forward).normalized;
        
        float adjustedDuration = duration / LeftCurveSpeedMultiplier;
        float t = 0f;
        
        while (t < 1f)
        {
            float curveProgress = t;
            float leftOffset = LeftCurveDistance * Mathf.Sin(curveProgress * Mathf.PI);
            float heightOffset = LeftCurveHeight * Mathf.Sin(curveProgress * Mathf.PI);
            
            Vector3 basePos = Vector3.Lerp(startPos, endPos, curveProgress);
            Vector3 finalPos = basePos + left * leftOffset + Vector3.up * heightOffset;
            
            Vector3 moveDirection = (finalPos - Agent.transform.position).normalized;
            if (moveDirection != Vector3.zero)
            {
                Quaternion targetRotation = Quaternion.LookRotation(new Vector3(moveDirection.x, 0, moveDirection.z));
                Agent.transform.rotation = Quaternion.Slerp(Agent.transform.rotation, targetRotation, Time.deltaTime * 8f);
            }
            
            Agent.transform.position = finalPos;
            t += Time.deltaTime / adjustedDuration;
            yield return null;
        }
        animationManager.OnFalling();

        Agent.transform.position = endPos;
    }

    private IEnumerator MoveBackCurveJump(float duration)
    {
        animationManager.OnJump();
        OffMeshLinkData data = Agent.currentOffMeshLinkData;
        Vector3 startPos = Agent.transform.position;
        Vector3 endPos = data.endPos + Vector3.up * Agent.baseOffset;
        
        Vector3 forward = (endPos - startPos).normalized;
        Vector3 back = -forward;
        
        yield return LookAtTargetForward(forward);
        
        float adjustedDuration = duration / BackCurveSpeedMultiplier;
        float t = 0f;
        
        while (t < 1f)
        {
            float curveProgress = t;
            float backOffset = BackCurveDistance * Mathf.Sin(curveProgress * Mathf.PI * 0.5f);
            float heightOffset = BackCurveHeight * curveProgress;
            
            Vector3 basePos = Vector3.Lerp(startPos, endPos, curveProgress);
            Vector3 finalPos = basePos + back * backOffset + Vector3.up * heightOffset;
            
            Agent.transform.position = finalPos;
            t += Time.deltaTime / adjustedDuration;
            yield return null;
        }
        animationManager.OnFalling();

        Agent.transform.position = endPos;
    }

    private IEnumerator MoveLadder(OffMeshLinkData data)
    {
        float originalSpeed = Agent.speed;
        Agent.speed = 4;
        Agent.updatePosition = false;
        Agent.updateRotation = false;

        bool isClimbingUp = data.endPos.y > data.startPos.y;
        Vector3 ladderStart = isClimbingUp ? data.startPos : new Vector3(data.endPos.x, data.startPos.y, data.endPos.z);
        Vector3 ladderEnd = isClimbingUp ? new Vector3(ladderStart.x, data.endPos.y, ladderStart.z) : data.endPos;
        Vector3 ladderForward = isClimbingUp 
            ? new Vector3(data.endPos.x - data.startPos.x, 0, data.endPos.z - data.startPos.z).normalized
            : new Vector3(data.startPos.x - data.endPos.x, 0, data.startPos.z - data.endPos.z).normalized;

        yield return MoveToPosition(ladderStart, Agent.stoppingDistance);
        yield return LookAtTargetForward(ladderForward);

        animationManager.ChangeLadderState(true);
        animationManager.UpdateLadderSpeed(1);
        yield return null;

        yield return MoveOnLadder(ladderStart, ladderEnd);

        animationManager.ChangeLadderState(false);
        animationManager.UpdateLadderSpeed(1);

        Agent.updatePosition = true;
        Agent.updateRotation = true;
        Agent.speed = originalSpeed;
    }

    private IEnumerator MoveOnLadder(Vector3 start, Vector3 end)
    {
        float distance = (end - start).magnitude;
        float duration = distance / Agent.speed;
        float t = 0f;

        while (t < duration)
        {
            Agent.transform.position = Vector3.Lerp(start, end, t / duration);
            t += Time.deltaTime;
            yield return null;
        }

        Agent.transform.position = end;
    }

    private IEnumerator MoveWithVerticalOffset(Vector3 start, Vector3 end, float duration, Func<float, float> offsetFunc)
    {
        float t = 0f;
        while (t < 1f)
        {
            float yOffset = offsetFunc(t);
            Agent.transform.position = Vector3.Lerp(start, end, t) + yOffset * Vector3.up;
            t += Time.deltaTime / duration;
            yield return null;
        }
    }

    private IEnumerator MoveToPosition(Vector3 target, float threshold)
    {
        while (Vector3.Distance(Agent.transform.position, target) > threshold)
        {
            Agent.transform.position = Vector3.MoveTowards(Agent.transform.position, target, Agent.speed * Time.deltaTime);
            yield return null;
        }
    }

    private IEnumerator LookAtTargetForward(Vector3 forward)
    {
        Vector3 targetDir = new Vector3(forward.x, 0, forward.z);
        if (targetDir == Vector3.zero) yield break;

        Quaternion targetRot = Quaternion.LookRotation(targetDir);
        Quaternion startRot = Agent.transform.rotation;
        float t = 0f;

        while (t < 1f)
        {
            Agent.transform.rotation = Quaternion.Slerp(startRot, targetRot, t);
            t += Time.deltaTime * 4f;
            yield return null;
        }

        Vector3 finalEuler = Agent.transform.rotation.eulerAngles;
        finalEuler.y = targetRot.eulerAngles.y;
        Agent.transform.rotation = Quaternion.Euler(finalEuler);
    }

    public IEnumerator JumpCoroutine(float duration, float height)
    {
        animationManager.OnJump();

        Vector3 startPos = Agent.transform.position;
        Vector3 endPos = startPos + Vector3.up * height;
        
        yield return MoveWithVerticalOffset(startPos, endPos, duration, t => JumpHeight * (t - t * t));
        animationManager.OnFalling();
    }
    
    [Serializable]
    public class LinkTraversalConfiguration
    {
        public OffMeshLinkMoveMethod MoveMethod;
        public int AreaType;
    }
}