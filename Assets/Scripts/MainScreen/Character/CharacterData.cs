using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(menuName = "CharacterData")]
public class CharacterData : ScriptableObject
{
    public int ID;
    public string characterName;
    public string ingredientName;
    public int rarity; //가챠시스템에 필요해 추가했습니다
    public Sprite characterIcon;//가챠 뽑기 결과 아이콘

    public float defaultCooltime;
    public int defaultMaxAccount;

    public FridgeTagType characterTag;  

    public GameObject characterPrefab;
    public GameObject iconPrefab;
}
