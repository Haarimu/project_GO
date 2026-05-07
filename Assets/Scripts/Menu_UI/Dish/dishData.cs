using JetBrains.Annotations;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;



[CreateAssetMenu(fileName = "New Item")]
public class dishData : ScriptableObject
{
    public ItemData item;
    bool isMade;
}
