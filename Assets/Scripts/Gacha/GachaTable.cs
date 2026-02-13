using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(menuName = "Gacha/GachaTable")]
public class GachaTable : ScriptableObject
{
    public List<float> rarityRates; // 1~5성 확률
    public List<GachaItem> items;
}
