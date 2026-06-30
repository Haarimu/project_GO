using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(menuName = "FridgeSkinData")]
public class FridgeSkinData : ScriptableObject
{
    public int ID;                 // 보유/적용 식별용 (에셋마다 고유하게)
    public string skinName;        // 스킨 이름
    public int price;              // 가격
    public Sprite overlaySprite;   // 12레벨 냉장고에 덧붙일 스킨 스프라이트
    public Sprite previewIcon;     // 하단 미리보기 버튼용 아이콘
}