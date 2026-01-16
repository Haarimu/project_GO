using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[System.Serializable]
public class GameData 
{
    public int gold;
    public int playerLevel;

    public List<IngredientNameAndAccount> IngredientList;
    // 나중에 게임 데이터 종류 추가
}
