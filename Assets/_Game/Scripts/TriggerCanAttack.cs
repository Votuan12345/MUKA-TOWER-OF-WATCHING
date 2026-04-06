using System;
using System.Collections;
using System.Collections.Generic;
using Firebase.Analytics;
using UnityEngine;

public class TriggerCanAttack : MonoBehaviour
{
    private void OnTriggerEnter(Collider other)
    {
        if (other.TryGetComponent(out ICharacterIdentity character))
        {
            character.CanAttack = false;
        }

        if (other.CompareTag("Player"))
        {
            FirebaseAnalytics.LogEvent("BEFORE_CHECKPOINT_0");
        }
    }

    private void OnTriggerExit(Collider other)
    {
        if (other.TryGetComponent(out ICharacterIdentity character))
        {
            character.CanAttack = true;
        }
    }
}
