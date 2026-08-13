using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;

[CreateAssetMenu(fileName = "New Item")]
public class DishCategoryData : ScriptableObject
{
    public Sprite thumbnail;

    public string categoryName;
    public List<ItemData> element = new List<ItemData>();

    public List<ItemData> reward = new List<ItemData>();
    public short isComplite = 0;

    public short collectedCount = 0;

}
