using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(menuName = "CharacterData")]
public class CharacterData : ScriptableObject
{
    public int ID;
    public string characterName;
    public string ingredientName;

    public float defaultCooltime;
    public int defaultMaxAccount;
}
