using System;
using UnityEngine;

public class DollNeckLookAt : MonoBehaviour
{
    [Header("References")]
    public Transform player;
    public Transform neckBone;
    [Header("Look Settings")]
    public float lookSpeed = 5f;
    public float maxAngle = 60f;
    
    public Vector3 rotationOffset;
    
    private Quaternion neckOriginalRotation;
    private Transform neckParent;
    
    
    private void Start()
    {
        if (player == null)
        {
            GameObject playerObj = GameObject.FindGameObjectWithTag("Player");
            if (playerObj != null)
                player = playerObj.transform;
        }
        
        CacheNeckData();
    }
    
    private void CacheNeckData()
    {
        if (neckBone != null)
        {
            neckOriginalRotation = neckBone.localRotation;
            neckParent = neckBone.parent;
        }
    }
    
    private void LateUpdate()
    {
        if (neckBone == null || player == null || neckParent == null) 
            return;
        
        Vector3 lookDir = player.position - neckBone.position;
        if (lookDir.sqrMagnitude < 0.0001f) 
            return;
        
        Quaternion targetRotation = Quaternion.LookRotation(lookDir);
        Quaternion localTargetRotation = Quaternion.Inverse(neckParent.rotation) * targetRotation;
        localTargetRotation *= Quaternion.Euler(rotationOffset);
        
        float angle = Quaternion.Angle(neckOriginalRotation, localTargetRotation);
        
        if (angle <= maxAngle)
        {
            neckBone.localRotation = Quaternion.Slerp(
                neckBone.localRotation,
                localTargetRotation,
                lookSpeed * Time.deltaTime
            );
        }
    }
}