using UnityEngine;
using UnityEngine.Serialization;

[CreateAssetMenu(fileName = "InteractItem", menuName = "Game/Item/InteractItem")]
public class InteractItemData : ItemData
{
    [FormerlySerializedAs("attackRange")] [Header("Interact Stats")]
    public float effectRange;
    public LayerMask layerMask;
    [Header("VFX/SFX")]
    public GameObject hitEffectPrefab;
    public string extendSound;
}