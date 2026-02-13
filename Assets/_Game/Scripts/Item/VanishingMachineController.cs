using System;
using System.Collections;
using System.Collections.Generic;
using DG.Tweening;
using MoreMountains.NiceVibrations;
using NHT;
using UnityEngine;

public class VanishingMachineController : ItemController
{
    [SerializeField] private List<Renderer> renderers = new List<Renderer>(); 
    private bool isOnCooldown = false;
    private Coroutine cooldownCoroutine;
    
    private float remainingCooldownTime = 0f;
    private float lastDeactivateTime = 0f;

    private void OnValidate()
    {
        if (renderers.Count == 0)
        {
            var character = FindObjectOfType<NHTCharacterController>();
            if (character != null)
            {
                var datas = character.GetComponentsInChildren<Renderer>(true);
                foreach (var data in datas)
                {
                    renderers.Add(data);
                }
            }
        }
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
        
        float cooldown = itemData.timeCoolDown;
        SetVanishingState(false);
        AudioManager.Ins.Play(itemData.soundId);
        if (cooldown > 0)
        {
            if (cooldownCoroutine != null)
            {
                StopCoroutine(cooldownCoroutine);
            }
            remainingCooldownTime = cooldown;
            cooldownCoroutine = StartCoroutine(CooldownRoutine(cooldown));
        }

        float value = 7;
        var interact = itemData as InteractItemData;
        if (interact != null)
        {
            value = interact.effectRange;
        }
        DOVirtual.DelayedCall(value, () => SetVanishingState(true));
    }

    void SetVanishingState(bool state)
    {
        foreach (var renderer in renderers)
        {
            renderer.enabled = state;
        }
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
