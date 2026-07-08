using UnityEngine;

// 냉장고 칸(Zone) 오브젝트에 부착. 이 칸의 카테고리 태그를 보관한다.
public class FridgeZoneTag : MonoBehaviour
{
    public FridgeTagType zoneTag = FridgeTagType.None;
}
