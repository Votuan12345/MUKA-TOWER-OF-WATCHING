using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class CheckWire : MonoBehaviour
{
    [SerializeField] private AIEntity aiEntity;
    
    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Wire"))
        {
            float randomJump = UnityEngine.Random.Range(0f, 1f);
            if (randomJump > 0.3f)
            {
                aiEntity.Jump();
            }
        }
    }
}
