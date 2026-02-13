using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class TriggerCanAttack : MonoBehaviour
{
    private void OnTriggerEnter(Collider other)
    {
        if (other.TryGetComponent(out ICharacterIdentity character))
        {
            character.CanAttack = false;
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
