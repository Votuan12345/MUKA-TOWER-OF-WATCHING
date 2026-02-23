using UnityEngine;

public class DollMovement : MonoBehaviour
{
    [Header("References")]
    public DollPath path;
    public Transform player;

    [Header("Movement Settings")]
    public float moveSpeed = 2f;
    public float rotationSpeed = 5f;
    public float checkInterval = 0.3f;
    public float heightOffset = 1f; // Khoảng cách cao hơn player

    private int currentWaypointIndex;
    private int targetWaypointIndex;
    private float checkTimer;
    private bool lookAtPlayer;
    private Vector3 targetPosition;
    private bool isMoving;

    private void Start()
    {
        InitializePlayer();
        InitializePosition();
    }

    private void LateUpdate()
    {
        if (!IsValid()) return;

        UpdateHeight();
        UpdateMovement();
        UpdatePlayerTracking();
        UpdateRotation();
    }

    private void InitializePlayer()
    {
        if (player == null)
            player = GameObject.FindGameObjectWithTag("Player")?.transform;
    }

    private void InitializePosition()
    {
        if (path == null || path.waypoints.Count == 0) return;

        currentWaypointIndex = path.GetNearestWaypointIndex(transform.position);
        targetWaypointIndex = currentWaypointIndex;

        Vector3 startPos = path.GetWaypoint(currentWaypointIndex);
        startPos.y = GetTargetHeight();
        transform.position = startPos;
        targetPosition = startPos;

        LookAtPlayer();
    }

    private bool IsValid()
    {
        return path != null && path.waypoints.Count >= 2 && player != null;
    }

    private float GetTargetHeight()
    {
        return player.position.y + heightOffset;
    }

    private void UpdateHeight()
    {
        Vector3 pos = transform.position;
        pos.y = GetTargetHeight();
        transform.position = pos;
    }

    private void UpdateMovement()
    {
        if (!isMoving) return;

        // Di chuyển trên mặt phẳng XZ
        Vector3 currentXZ = new Vector3(transform.position.x, 0, transform.position.z);
        Vector3 targetXZ = new Vector3(targetPosition.x, 0, targetPosition.z);
        Vector3 newPosXZ = Vector3.MoveTowards(currentXZ, targetXZ, moveSpeed * Time.deltaTime);

        transform.position = new Vector3(newPosXZ.x, GetTargetHeight(), newPosXZ.z);

        // Kiểm tra đã đến đích chưa
        if (Vector3.Distance(currentXZ, targetXZ) < 0.01f)
        {
            OnReachedWaypoint();
        }
    }

    private void OnReachedWaypoint()
    {
        transform.position = new Vector3(targetPosition.x, GetTargetHeight(), targetPosition.z);
        isMoving = false;

        if (currentWaypointIndex == targetWaypointIndex)
            LookAtPlayer();
    }

    
    private void UpdatePlayerTracking()
    {
        if (isMoving) return;

        checkTimer += Time.deltaTime;
        if (checkTimer < checkInterval) return;

        checkTimer = 0f;
        int newTargetIndex = path.GetNearestWaypointIndex(player.position);

        if (newTargetIndex != targetWaypointIndex)
        {
            targetWaypointIndex = newTargetIndex;
            MoveToNextWaypoint();
        }
    }

    private void UpdateRotation()
    {
        if (!lookAtPlayer) return;

        Vector3 lookDir = player.position - transform.position;
        lookDir.y = 0;

        if (lookDir.sqrMagnitude > 0.001f)
        {
            Quaternion targetRotation = Quaternion.LookRotation(lookDir);
            transform.rotation = Quaternion.Slerp(transform.rotation, targetRotation, rotationSpeed * Time.deltaTime);
        }
    }

    private void MoveToNextWaypoint()
    {
        if (currentWaypointIndex == targetWaypointIndex)
        {
            LookAtPlayer();
            return;
        }

        // Tính hướng di chuyển ngắn nhất (circular path)
        int pathCount = path.waypoints.Count;
        int forwardDist = (targetWaypointIndex - currentWaypointIndex + pathCount) % pathCount;
        int backwardDist = (currentWaypointIndex - targetWaypointIndex + pathCount) % pathCount;

        currentWaypointIndex = forwardDist <= backwardDist
            ? (currentWaypointIndex + 1) % pathCount
            : (currentWaypointIndex - 1 + pathCount) % pathCount;

        targetPosition = path.GetWaypoint(currentWaypointIndex);
        targetPosition.y = GetTargetHeight();
        
        isMoving = true;
        lookAtPlayer = false;
    }

    private void LookAtPlayer()
    {
        lookAtPlayer = true;
    }

    // Debug visualization
    private void OnDrawGizmos()
    {
        if (!Application.isPlaying || !IsValid()) return;

        // Current position
        Gizmos.color = Color.green;
        Gizmos.DrawWireSphere(transform.position, 0.3f);

        // Target position
        if (isMoving)
        {
            Gizmos.color = Color.yellow;
            Gizmos.DrawWireSphere(targetPosition, 0.3f);
            Gizmos.DrawLine(transform.position, targetPosition);
        }

        // Look direction
        if (lookAtPlayer)
        {
            Gizmos.color = Color.red;
            Gizmos.DrawRay(transform.position, transform.forward * 2f);
        }
    }
}