using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Serialization;

[CreateAssetMenu(fileName = "RebirthLevel", menuName = "Game/RebirthLevel")]
public class SORebirthLevelData : ScriptableObject
{
    [Header("Rebirth Info")] 
    public int rebirthLevel;
    public float timeCoolDown = 0f;
    public Sprite iconReward;
    public string infoReward;
    [FormerlySerializedAs("RebirthUnlockeds")] [Header("Other")]
    public List<RebirthItemRequired> rebirthItemRequireds;
    public int requiredWin;
    [System.Serializable]
    public class RebirthItemRequired
    {
        public ItemData itemData;
        public int quantity;
    }
}