using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[System.Serializable]
public class GameData 
{
    public List<IngredientNameAndAccount> IngredientList;  // 재료 저장소
    public int[] bgStyleData;  // 배경 색상
    public int[] fridgeData;   // 냉장고 레벨,  
    public List<CharNameAndPos> charNameAndPosList;  // 냉장고 안 캐릭터 위치
    public PlayerData playerData;     // 플레이어 닉네임, 레벨, 코인
    public List<int> ownedSkinIds;    // 보유한 스킨 ID 목록
    public int appliedSkinId = -1;    // 적용된 스킨 ID (-1 = 미적용/기본)
    public List<int> ownedBgColorIndices;  // 구매한 배경색 인덱스 목록
}
