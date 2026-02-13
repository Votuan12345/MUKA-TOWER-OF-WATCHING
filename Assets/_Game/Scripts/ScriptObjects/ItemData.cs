using UnityEngine;

public abstract class ItemData : ScriptableObject
{
    public string itemId;
    public string itemName;
    public Sprite icon;
    public ItemType type;
    public string soundId;
    public float timeCoolDown;
}