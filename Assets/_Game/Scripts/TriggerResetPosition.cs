using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class TriggerResetPosition : MonoBehaviour
{
    [SerializeField] Vector3 resetPosition;
    [SerializeField] private CharacterDeathCamera characterDeathCamera;
    // private void OnTriggerEnter(Collider other)
    // {
        // if (other.TryGetComponent(out ICharacterIdentity identity))
        // {
        //     identity.SetCharacterPosition(resetPosition,true);
        // }
     
    // }
    private void OnTriggerEnter(Collider other)
    {
        ICharacterIdentity identity = other.GetComponentInParent<ICharacterIdentity>();
        if (identity != null)
        {
            identity.SetCharacterPosition(resetPosition, true);
        }

        if (other.CompareTag("Player"))
        {
            // if (!characterDeathCamera.isPlaying)
            // {
            //     characterDeathCamera.OnCharacterDeath();
            // }
            if (!UIManager.Ins.IsOpened<UIRevive>())
            {
                // DOVirtual.DelayedCall(0.5f, () =>
                // {
                UIManager.Ins.OpenUI<UIRevive>();
                // });
            }
        }
    }

    private void OnValidate()
    {
        if (characterDeathCamera == null)
            characterDeathCamera = FindObjectOfType<CharacterDeathCamera>();
    }
}
 