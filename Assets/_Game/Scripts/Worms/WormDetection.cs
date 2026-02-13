using UnityEngine;

public class WormDetection : MonoBehaviour
{
    [SerializeField] private float detectionRange = 15f;
    [SerializeField] private float safeZoneCheckRadius = 1f;
    [SerializeField] private LayerMask safeZoneLayer;
    
    private Collider[] safeZoneBuffer = new Collider[5]; // Reuse array
    
    public bool IsPlayerInRange(Vector3 playerPos)
    {
        return (playerPos - transform.position).sqrMagnitude < detectionRange * detectionRange;
    }
    
    public bool IsPlayerInSafeZone(Vector3 playerPos)
    {
        int count = Physics.OverlapSphereNonAlloc(playerPos, safeZoneCheckRadius, 
            safeZoneBuffer, safeZoneLayer);
        return count > 0;
    }
}
