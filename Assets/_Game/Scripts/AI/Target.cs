using System.Collections.Generic;
using Sirenix.OdinInspector;
using UnityEngine;

public class Target : MonoBehaviour
{
    [SerializeField] private List<Node> nodes = new List<Node>();
    [SerializeField] private bool canTarget = true;
    
    public List<Node> Nodes => nodes;
    public Node RandomNode => nodes?.Count > 0 ? nodes[Random.Range(0, nodes.Count)] : null;
    public bool CanTarget { get => canTarget; set => canTarget = value; }

    public Node GetNodeSavePoint()
    {
        foreach (Node node in nodes)
            if (node.IsSavePoint) return node;
        
        return RandomNode;
    }

    [Button]
    public void GetNodes()
    {
        nodes.Clear();
        foreach (Transform child in transform)
        {
            if (child.TryGetComponent(out Node node))
            {
                node.Target = this;
                nodes.Add(node);
            }
        }
    }

    private void OnDrawGizmos()
    {
        // Draw target cube
        Gizmos.color = canTarget ? new Color(0, 1, 1, 0.5f) : new Color(1, 0, 0, 0.5f);
        Gizmos.DrawCube(transform.position, Vector3.one * 0.8f);
        
        // Draw connections to all nodes
        Gizmos.color = new Color(0, 1, 1, 0.3f);
        foreach (Node node in nodes)
        {
            if (node != null)
                Gizmos.DrawLine(transform.position, node.transform.position);
        }
    }

    private void OnDrawGizmosSelected()
    {
        // Draw selected outline
        Gizmos.color = Color.cyan;
        Gizmos.DrawWireCube(transform.position, Vector3.one * 1.2f);
        
        // Draw range sphere
        Gizmos.color = new Color(0, 1, 1, 0.1f);
        Gizmos.DrawWireSphere(transform.position, 5f);
        
        // Highlight connections
        foreach (Node node in nodes)
        {
            if (node != null)
            {
                Gizmos.color = node.IsSavePoint ? Color.green : Color.yellow;
                Gizmos.DrawLine(transform.position, node.transform.position);
            }
        }
    }
}