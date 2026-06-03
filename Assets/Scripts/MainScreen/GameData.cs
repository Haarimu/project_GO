using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[System.Serializable]
public class GameData 
{
    public List<IngredientNameAndAccount> IngredientList;
    public int[] bgStyleData;
    public int[] fridgeData;
    public List<CharNameAndPos> charNameAndPosList;
    // 나중에 게임 데이터 종류 추가하기!!
    // ===== 예시 =====
    //public int gold;
    //public int playerLevel;
    // ================
}
