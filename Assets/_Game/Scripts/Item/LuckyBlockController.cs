using System.Collections;
using System.Collections.Generic;
using MoreMountains.NiceVibrations;
using NHT;
using UnityEngine;

public class LuckyBlockController : ItemController
{
    [SerializeField] private List<GameObject> luckyBlocks = new List<GameObject>();
    private int currentIndex = 0;
    private List<LuckyBlockType> currentLuckyBlocks = new List<LuckyBlockType>();
    private bool isOnCooldown = false;
    private Coroutine cooldownCoroutine;
    
    private float remainingCooldownTime = 0f;
    private float lastDeactivateTime = 0f;
    public override void Initialize(ItemData data, NHTCharacterAnimationManager anim)
    {
        base.Initialize(data, anim);
        currentLuckyBlocks.Clear();
        var item = itemData as LuckyBlockData;
        foreach (var luckyBlock in item.CheckLuckyBlock())
        {
            currentLuckyBlocks.Add(luckyBlock);
        }
        currentIndex = currentLuckyBlocks.Count - 1;
        UpdateLuckyBlockVisual();
        data.icon = currentLuckyBlocks[currentIndex].icon;
    }

    public override void Activate()
    {
        base.Activate();
        animator.ChangeHandUpState(true);
        
        var item = itemData as LuckyBlockData;
        currentLuckyBlocks.Clear();
        
        foreach (var luckyBlock in item.CheckLuckyBlock())
        {
            currentLuckyBlocks.Add(luckyBlock);
        }
        
        UpdateLuckyBlockVisual();
        
        if (currentLuckyBlocks.Count > 1)
        {
            int nextIndex = GetNextIndex();
            UIManager.Ins.GetUI<UIGamePlay>().SwitchButton(true, currentLuckyBlocks[nextIndex].icon, SwitchToNextBlock);
        }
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
        UIManager.Ins.GetUI<UIGamePlay>().SwitchButton(false);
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
        if (isOnCooldown || currentLuckyBlocks.Count == 0) return;
        
        UIManager.Ins.GetUI<UIGamePlay>().PlayRandomReward(currentLuckyBlocks[currentIndex].rewards);
        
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
    
    public void SwitchToNextBlock()
    {
        if (currentLuckyBlocks.Count <= 1) return;
        
        currentIndex++;
        if (currentIndex >= currentLuckyBlocks.Count)
        {
            currentIndex = 0; 
        }
        
        itemData.icon = currentLuckyBlocks[currentIndex].icon;
        UpdateLuckyBlockVisual();
        
        int nextIndex = GetNextIndex();
        UIManager.Ins.GetUI<UIGamePlay>().SwitchButton(true, currentLuckyBlocks[nextIndex].icon, SwitchToNextBlock);
    }
    
    private void UpdateLuckyBlockVisual()
    {
        if (currentLuckyBlocks.Count == 0) return;
        foreach (var block in luckyBlocks)
        {
            block.SetActive(block.name == currentLuckyBlocks[currentIndex].name);
        }
    }
    
    private int GetNextIndex()
    {
        if (currentLuckyBlocks.Count == 0) return 0;
        
        int nextIndex = currentIndex + 1;
        if (nextIndex >= currentLuckyBlocks.Count)
        {
            nextIndex = 0;
        }
        
        return nextIndex;
    }
    
    public LuckyBlockType GetCurrentBlock()
    {
        if (currentLuckyBlocks.Count == 0) return null;
        return currentLuckyBlocks[currentIndex];
    }
    
    public bool IsOnCooldown() => isOnCooldown;
    
    public float GetRemainingCooldown() => remainingCooldownTime;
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