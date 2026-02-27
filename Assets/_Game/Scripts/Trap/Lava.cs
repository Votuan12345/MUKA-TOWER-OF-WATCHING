using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using DG.Tweening; 

public class Lava : MonoBehaviour
{
    private void OnTriggerEnter(Collider other)
    {
        if (!other.TryGetComponent(out ICharacterIdentity identity)) return;

        if (identity.IsKnocked || identity.IsInvincible) return;

        if (identity.GetTransform().CompareTag("Player"))
        {
            identity.TakeDamage(identity.GetTransform().position, 2f);
            Invoke(nameof(KillPlayer), 2f);
        }
        else
        {
            // var ai = other.GetComponent<AIEntity>();
            // if (ai != null)
            // {
            //     if (!ai.IsRecoveringFromKnockBack)
            //     {
            //         ai.TakeDamage(ai.GetTransform().position, 2f);
            //     }
            // }
        }
    }

    private void KillPlayer()
    {
        if (!UIManager.Ins.IsOpened<UIRevive>())
        {
            DOVirtual.DelayedCall(0.5f, () =>
            {
                UIManager.Ins.OpenUI<UIRevive>();
            });
        }
    }
}
