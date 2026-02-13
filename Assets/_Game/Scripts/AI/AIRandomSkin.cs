using System;
using System.Collections;
using System.Collections.Generic;
using Sirenix.OdinInspector;
using UnityEngine;
using Random = UnityEngine.Random;

public class AIRandomSkin : MonoBehaviour
{
    [SerializeField] private GameObject[] npcSkins;
    [SerializeField] List<SkinnedMeshRenderer>  skinnedMeshRenderers;
    [SerializeField] private SkinnedMeshRenderer rootBone;

    [Button]
    void SetRootBone()
    {
        foreach (var skinnedMeshRenderer in skinnedMeshRenderers)
        {
            skinnedMeshRenderer.rootBone = rootBone.rootBone;
            skinnedMeshRenderer.bones = rootBone.bones;
        }
    }
    private void Awake()
    {
        SetRandomSkin();
    }

    public void SetRandomSkin()
    {
        foreach (var npc in npcSkins)
        {
            npc.SetActive(false);
        }
        npcSkins[Random.Range(0, npcSkins.Length)].SetActive(true);
    }
}
