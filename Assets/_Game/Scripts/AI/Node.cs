using UnityEngine;

public class Node : MonoBehaviour
{
    [SerializeField] private bool isSavePoint = false;
    [SerializeField] private Target target;
    
    public bool IsSavePoint => isSavePoint;
    public Target Target { get => target; set => target = value; }

    private void OnDrawGizmos()
    {
        // Draw node sphere
        Gizmos.color = isSavePoint ? Color.green : Color.yellow;
        Gizmos.DrawSphere(transform.position, 0.3f);
        
        // Draw wire sphere
        Gizmos.color = isSavePoint ? Color.green : Color.white;
        Gizmos.DrawWireSphere(transform.position, 0.5f);
        
        // Draw line to target
        if (target != null)
        {
            Gizmos.color = Color.cyan;
            Gizmos.DrawLine(transform.position, target.transform.position);
        }
    }

    private void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.red;
        Gizmos.DrawWireSphere(transform.position, 1f);
    }
}