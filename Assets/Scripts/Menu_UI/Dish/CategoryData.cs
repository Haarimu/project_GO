using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(fileName ="New Item")]
public class CategoryData : ScriptableObject
{
    public string catagoryName;
    public List<dishData> dishes = new List<dishData>();
    public List<ItemData> rewards = new List<ItemData>();
}