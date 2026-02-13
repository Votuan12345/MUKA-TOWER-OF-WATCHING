using MoreMountains.NiceVibrations;
using NHT;
using UnityEngine;

public abstract class ItemController : MonoBehaviour
{
    protected NHTCharacterAnimationManager animator;
    protected ItemData itemData;
    protected bool isActive;
    
    
    public virtual void Initialize(ItemData data, NHTCharacterAnimationManager anim)
    {
        itemData = data;
        animator = anim;
    }
    
    public virtual void Activate()
    {
        isActive = true;
        gameObject.SetActive(true);
        
    }
    
    public virtual void Deactivate()
    {
        isActive = false;
        gameObject.SetActive(false);
    }

    public virtual void Use()
    {
    }
    
    public ItemType GetItemType() => itemData?.type ?? ItemType.Tool;
}