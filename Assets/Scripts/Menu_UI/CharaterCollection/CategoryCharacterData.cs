using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(fileName ="New Item")]
public class CategoryCharacterData : ScriptableObject
{
    public string catagoryName;
    public List<dishData> dishes = new List<dishData>();
    // 보상...이 뭘까요.
    public List<ItemData> rewards = new List<ItemData>();
}