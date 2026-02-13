using System.Collections;
using System.Collections.Generic;
using DG.Tweening;
using MoreMountains.NiceVibrations;
using NHT;
using UnityEngine;

public class SlapController : ItemController
{
    private WeaponData _weaponData;
    private ICharacterIdentity _characterIdentity;
    private float lastUseTime = -Mathf.Infinity;
    private bool isOnCooldown => Time.time < lastUseTime + _weaponData.timeCoolDown;
    public override void Initialize(ItemData data, NHTCharacterAnimationManager anim)
    {
        base.Initialize(data, anim);
        _weaponData = data as WeaponData;
        _characterIdentity = anim.GetComponent<ICharacterIdentity>();
    }

    public override void Activate()
    {
        base.Activate();
        // Weapon-specific: enable damage collider, etc.
    }

    public override void Deactivate()
    {
        base.Deactivate();
    }

    public override void Use()
    {
        if (isOnCooldown)
        {
            return;
        }
        lastUseTime = Time.time;

        animator.ChangeAttackState();
        Collider[] hits = Physics.OverlapSphere(_characterIdentity.GetTransform().position, _weaponData.attackRange, _weaponData.layerMask);
        ICharacterIdentity closestEnemy = null;
        float closestDistance = Mathf.Infinity;
        
        foreach (var hit in hits)
        {
            
            ICharacterIdentity ai = hit.GetComponentInParent<ICharacterIdentity>();
            
            if (ai == null) continue;
            if(ai == _characterIdentity) continue;
            Vector3 directionToTarget = (ai.GetTransform().position - _characterIdentity.GetTransform().position).normalized;
            float dot = Vector3.Dot(_characterIdentity.GetTransform().forward, directionToTarget);
        
            if (dot < 0.5f) continue;
        
            float distance = Vector3.Distance(_characterIdentity.GetTransform().position, ai.GetTransform().position);
            if (distance < closestDistance)
            {
                closestDistance = distance;
                closestEnemy = ai;
            }
        }
        
        if (closestEnemy != null)
        {
            Debug.LogWarning("ColsetEnemy_" + closestEnemy.GetTransform().gameObject.name);
            closestEnemy.TakeDamage(_characterIdentity.GetTransform().position, _weaponData.force);
            AudioManager.Ins.PlaySFX(_weaponData.soundId);
            MMVibrationManager.Vibrate();
            DOVirtual.DelayedCall(0.3f, () =>
            {
                AudioManager.Ins.Play("Pain");

            });
            return;
        
        }
        AudioManager.Ins.PlaySFX(_weaponData.extendSound);

    }
}
