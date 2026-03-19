using UnityEngine;

[CreateAssetMenu(fileName = "NewCharacterSkin", menuName = "Character/Skin")]
public class SOCharacterSkin : ScriptableObject
{
    public Sprite skinIcon;
    public CharacterSkinType skinType;
    [Header("Mở khóa")]
    public bool isUnlockedByDefault = false;
}

public enum CharacterSkinType
{
    MaleBase,
    ManPlayer01,
    ManPlayer02,
    ManPlayer03,
    FemaleBase,
    FemalePlayer01,
    FemalePlayer02,
    ManPlayer04,
    TungTungTungSahur,
    DinDun,
    BalerinaCapuchina,
    Worm,
    FemalePlayer03
}