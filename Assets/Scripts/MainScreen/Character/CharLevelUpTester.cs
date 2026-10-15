using UnityEngine;

// [임시 테스트용] 버튼에 연결해서 지정한 캐릭터의 레벨을 올린다.
// 캐릭터는 런타임에 "(Clone)"으로 생성되므로, 인스펙터 참조 대신에
// 하이어라키에서 이름으로 실제 인스턴스를 찾아 LevelUp()을 호출한다.
public class CharLevelUpTester : MonoBehaviour
{
    [SerializeField] string targetCharacterName; // 예: "Water" (프리팹 원본 이름과 동일하게)

    // 버튼 OnClick()에 이 메서드를 연결
    public void LevelUpTarget()
    {
        // FridgeManager와 동일한 패턴: 원본 이름 또는 "(Clone)" 둘 다 탐색
        GameObject charObj = GameObject.Find(targetCharacterName)
                             ?? GameObject.Find(targetCharacterName + "(Clone)");

        if (charObj == null)
        {
            Debug.LogWarning($"[CharLevelUpTester] '{targetCharacterName}' 캐릭터를 하이어라키에서 찾지 못했습니다. (냉장고에 배치되어 있는지 확인)");
            return;
        }

        IngredientGenerator generator = charObj.GetComponent<IngredientGenerator>();

        if (generator == null)
        {
            Debug.LogWarning($"[CharLevelUpTester] '{charObj.name}'에 IngredientGenerator가 없습니다.");
            return;
        }

        generator.LevelUp();
    }
}
