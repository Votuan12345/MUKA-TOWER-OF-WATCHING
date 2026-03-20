using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public interface ICharacterIdentity
{
    void TakeDamage(Vector3 attackerPosition, float force);
    Transform GetTransform();
    void SetCharacterPosition(Vector3 position, bool instant);
    bool IsInvincible { get; set; }
    bool IsKnocked { get; }
    bool CanAttack { get; set; }
    void ShowBloodFX();
}
