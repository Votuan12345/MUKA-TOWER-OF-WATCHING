using UnityEngine;

[CreateAssetMenu(fileName = "Weapon", menuName = "Game/Item/Weapon")]
public class WeaponData : ItemData
{
    [Header("Weapon Stats")]
    public float attackRange;
    public float force;
    public LayerMask layerMask;
    [Header("VFX/SFX")]
    public GameObject hitEffectPrefab;
    public string extendSound;
}