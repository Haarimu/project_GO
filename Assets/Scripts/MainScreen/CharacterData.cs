using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(menuName = "CharacterData")]
public class CharacterData : ScriptableObject
{
    public string characterName;

    public string ingredientName;

    public float defaultInterval;
    public int defaultMaxAccount;
}
