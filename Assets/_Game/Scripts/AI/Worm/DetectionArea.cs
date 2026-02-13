using System;
using System.Collections.Generic;
using UnityEngine;

[RequireComponent(typeof(BoxCollider))]
public class DetectionArea : MonoBehaviour
{
    [SerializeField] private LayerMask targetLayer;
    
    [SerializeField] private BoxCollider boxCollider;
    private List<ICharacterIdentity> targets = new List<ICharacterIdentity>();

    public event Action OnTargetsChanged;
    public IReadOnlyList<ICharacterIdentity> Targets => targets;

    private void Awake()
    {
        // boxCollider = GetComponent<BoxCollider>();
        // boxCollider.isTrigger = true;
    }

    private void OnTriggerEnter(Collider other)
    {
        if (!IsInTargetLayer(other.gameObject)) return;

        ICharacterIdentity character = other.GetComponent<ICharacterIdentity>();
        if (character != null && !targets.Contains(character))
        {
            targets.Add(character);
            OnTargetsChanged?.Invoke();
        }
    }

    private void OnTriggerExit(Collider other)
    {
        if (!IsInTargetLayer(other.gameObject)) return;

        ICharacterIdentity character = other.GetComponent<ICharacterIdentity>();
        if (character != null && targets.Contains(character))
        {
            targets.Remove(character);
            OnTargetsChanged?.Invoke();
        }
    }
    public void RemoveTarget(ICharacterIdentity character)
    {
        if (character != null && targets.Contains(character))
        {
            targets.Remove(character);
            OnTargetsChanged?.Invoke();
        }
    }
    public Vector3 GetRandomPointInArea()
    {
        Vector3 center = transform.position + boxCollider.center;
        Vector3 size = boxCollider.size;

        float randomX = UnityEngine.Random.Range(-size.x / 2, size.x / 2);
        float randomZ = UnityEngine.Random.Range(-size.z / 2, size.z / 2);

        Vector3 localPoint = new Vector3(randomX, 0, randomZ);
        return transform.TransformPoint(boxCollider.center + localPoint);
    }

    private bool IsInTargetLayer(GameObject obj)
    {
        return ((1 << obj.layer) & targetLayer) != 0;
    }

    private void OnDrawGizmos()
    {
        BoxCollider col = GetComponent<BoxCollider>();
        if (col == null) return;

        Gizmos.color = new Color(0, 1, 0, 0.3f);
        Gizmos.matrix = transform.localToWorldMatrix;
        Gizmos.DrawCube(col.center, col.size);
        
        Gizmos.color = Color.green;
        Gizmos.DrawWireCube(col.center, col.size);
    }
}