using System.Collections;
using System.Collections.Generic;
using MoreMountains.NiceVibrations;
using NHT;
using UnityEngine;

public class SwapBodyController : ItemController
{
      private InteractItemData interactItemData;
    private ICharacterIdentity _characterIdentity;
    private bool isOnCooldown = false;
    private Coroutine cooldownCoroutine;
    
    private float remainingCooldownTime = 0f;
    private float lastDeactivateTime = 0f;
    public override void Initialize(ItemData data, NHTCharacterAnimationManager anim)
    {
        base.Initialize(data, anim);
        interactItemData = data as InteractItemData;
        _characterIdentity = anim.GetComponent<ICharacterIdentity>();
    }

    public override void Activate()
    {
        base.Activate();
        animator.ChangeHandUpState(true);
        if (remainingCooldownTime > 0f)
        {
            float timePassed = Time.time - lastDeactivateTime;
            remainingCooldownTime -= timePassed;
            
            if (remainingCooldownTime > 0f)
            {
                if (cooldownCoroutine != null)
                {
                    StopCoroutine(cooldownCoroutine);
                }
                cooldownCoroutine = StartCoroutine(CooldownRoutine(remainingCooldownTime));
            }
            else
            {
                remainingCooldownTime = 0f;
                isOnCooldown = false;
            }
        }
    }

    public override void Deactivate()
    {
        base.Deactivate();
        animator.ChangeHandUpState(false);
        UIManager.Ins.GetUI<UIGamePlay>().SetCoolDownState(false);
        lastDeactivateTime = Time.time;
        
        if (cooldownCoroutine != null)
        {
            StopCoroutine(cooldownCoroutine);
            cooldownCoroutine = null;
        }
    }

    public override void Use()
    {
        if (isOnCooldown) return;
        
        

        ICharacterIdentity interactCharacter = GetInteractCharacter();
        if (interactCharacter == null || interactCharacter == _characterIdentity)
        {
            return;
        }
        float cooldown = itemData.timeCoolDown;
        if (cooldown > 0)
        {
            if (cooldownCoroutine != null)
            {
                StopCoroutine(cooldownCoroutine);
            }
            remainingCooldownTime = cooldown;
            cooldownCoroutine = StartCoroutine(CooldownRoutine(cooldown));
        }
        var characterTf = _characterIdentity.GetTransform().position;
        var targetTf = interactCharacter.GetTransform().position;
        _characterIdentity.SetCharacterPosition(targetTf, true);
        interactCharacter.SetCharacterPosition(characterTf, true);
        // AudioManager.Ins.PlaySFX(equipmentData.interactSound);
        // UIManager.Ins.GetUI<UIGamePlay>().ShowNotification("You Swap with " + target.CharacterName, Color.white );
        AudioManager.Ins.PlaySFX(itemData.soundId);

        MMVibrationManager.Vibrate();
    }
    private ICharacterIdentity GetInteractCharacter()
    {
        var target = FindClosestEnemy();
        return target;
    }
    private ICharacterIdentity FindClosestEnemy()
    {
        var hits = Physics.OverlapSphere(transform.position, interactItemData.effectRange , interactItemData.layerMask);
        ICharacterIdentity closest = null;
        float minDistance = Mathf.Infinity;

        foreach (var hit in hits)
        {
            var ai = hit.GetComponentInParent<ICharacterIdentity>();
            if (ai == null) continue;
            if(_characterIdentity == ai) continue;
            // Vector3 dirToTarget = (ai.transform.position - transform.position).normalized;
            // if (Vector3.Dot(transform.forward, dirToTarget) < 0f) continue;

            float distance = Vector3.Distance(transform.position, ai.GetTransform().position);
            if (distance < minDistance)
            {
                minDistance = distance;
                closest = ai;
            }
        }

        return closest;
    }
    private IEnumerator CooldownRoutine(float duration)
    {
        isOnCooldown = true;
        float elapsed = 0f;
        
        UIManager.Ins.GetUI<UIGamePlay>().SetCoolDownState(true, true , SkipCooldown);
        
        while (elapsed < duration)
        {
            elapsed += Time.deltaTime;
            remainingCooldownTime = duration - elapsed;
            float progress = elapsed / duration;
            
            UIManager.Ins.GetUI<UIGamePlay>().UpdateCooldown(remainingCooldownTime, 1-remainingCooldownTime / itemData.timeCoolDown);
            yield return null;
        }
        
        UIManager.Ins.GetUI<UIGamePlay>().SetCoolDownState(false);
        isOnCooldown = false;
        remainingCooldownTime = 0f;
        cooldownCoroutine = null;
    }
    public void SkipCooldown()
    {
        if (cooldownCoroutine != null)
        {
            StopCoroutine(cooldownCoroutine);
            cooldownCoroutine = null;
        }
        isOnCooldown = false;
        remainingCooldownTime = 0f;
        UIManager.Ins.GetUI<UIGamePlay>().SetCoolDownState(false);
        UIManager.Ins.GetUI<UIGamePlay>().UpdateCooldown(0f, 1f);
        MMVibrationManager.Haptic(HapticTypes.Success);
        AudioManager.Ins.Play("skip_cooldown_sfx");
    }
}
