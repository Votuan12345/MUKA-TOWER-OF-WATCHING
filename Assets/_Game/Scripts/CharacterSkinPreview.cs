using System;
using System.Collections.Generic;
using Sirenix.OdinInspector;
using UnityEngine;

public class CharacterSkinPreview : MonoBehaviour
{
    [SerializeField]
    private SerializedDictionary<CharacterSkinType, GameObject> items =
        new SerializedDictionary<CharacterSkinType, GameObject>();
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
    private void Start()
    {
        LoadSkinSave();
    }

    void LoadSkinSave()
    {
        foreach (var item in items)
        {
            item.Value.gameObject.SetActive(false);
        }
        items[DataManager.Ins.GetSkinEquipped()].gameObject.SetActive(true);
    }
    void UpdateSkin(SOCharacterSkin skin = null)
    {
        foreach (var item in items)
        {
            item.Value.gameObject.SetActive(false);
        }

        if (skin != null)
        {
            items[skin.skinType].gameObject.SetActive(true);
        }
    }
    
    private void OnEnable()
    {
        this.Subscribe<SOCharacterSkin>(UpdateSkin);
    }

    private void OnDisable()
    {
        this.Unsubscribe<SOCharacterSkin>(UpdateSkin);
    }
}