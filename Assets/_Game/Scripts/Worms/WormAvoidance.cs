using UnityEngine;

public class WormAvoidance : MonoBehaviour
{
    [SerializeField] private LayerMask obstacleLayer;
    [SerializeField] private float rayDistance = 4f;
    [SerializeField] private int rayCount = 5;
    [SerializeField] private float raySpread = 30f;
    [SerializeField] private float avoidanceStrength = 1.5f;
    
    private RaycastHit[] hitBuffer = new RaycastHit[1];
    
    public Vector3 GetAvoidanceDirection(Vector3 origin, Vector3 forward)
    {
        Vector3 avoidDir = Vector3.zero;
        
        for (int i = 0; i < rayCount; i++)
        {
            Vector3 dir = GetRayDirection(forward, i);
            
            int hits = Physics.RaycastNonAlloc(origin, dir, hitBuffer, rayDistance, obstacleLayer);
            
            if (hits > 0)
            {
                float weight = 1f - (hitBuffer[0].distance / rayDistance);
                avoidDir += (origin - hitBuffer[0].point).normalized * weight;
            }
        }
        
        return avoidDir.normalized * avoidanceStrength;
    }
    
    private Vector3 GetRayDirection(Vector3 forward, int index)
    {
        float angle = -raySpread + (raySpread * 2f / (rayCount - 1)) * index;
        return Quaternion.AngleAxis(angle, Vector3.up) * forward;
    }
    
    private void OnDrawGizmosSelected()
    {
        if (!Application.isPlaying) return;
        
        Gizmos.color = Color.cyan;
        for (int i = 0; i < rayCount; i++)
        {
            Vector3 dir = GetRayDirection(transform.forward, i);
            Gizmos.DrawRay(transform.position, dir * rayDistance);
        }
    }
}
