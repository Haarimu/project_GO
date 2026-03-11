using UnityEngine;

[CreateAssetMenu(fileName = "CharacterData", menuName = "Gacha/Character")]
public class CharacterData : ScriptableObject
{
    [Header("기본 정보")]
    public string characterName;   // 캐릭터 이름
    public int rarity;             // 등급 (3,4,5)

    [Header("UI")]
    public Sprite icon;            // 아이콘 이미지

    [Header("설명")]
    [TextArea]
    public string description;     // 캐릭터 설명
}