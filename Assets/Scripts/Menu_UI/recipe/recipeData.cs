using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[System.Serializable]
public class Ingredient
{
    public ItemData item;
    public int count;
}

[CreateAssetMenu(fileName ="New Item")]
public class recipeData : ItemData
{
    public List<Ingredient> ingredients = new List<Ingredient>();
}