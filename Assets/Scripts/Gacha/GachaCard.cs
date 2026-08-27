using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class GachaCard : MonoBehaviour
{
    [Header("UI 연결")]
    public TMP_Text nameText;
    public Image glowImage;         // 카드 배경/테두리 (성급 색상용)
    public Image characterImage;    // [★이 변수가 없어서 에러가 났습니다!] 캐릭터 아이콘 이미지

    [Header("성급별 후광 색상")]
    public Color color3Star = new Color32(75, 140, 255, 255);   // 3성
    public Color color4Star = new Color32(180, 70, 255, 255);  // 4성
    public Color color5Star = new Color32(255, 200, 50, 255);   // 5성

    // GachaManager에서 호출하는 카드리셋/세팅 함수
    public void SetupCard(CharacterData data, Sprite defaultIcon = null)
    {
        if (data == null) return;

        // 1. 텍스트 설정
        if (nameText != null)
        {
            nameText.text = $"{data.characterName}\n{data.rarity}★";
        }

        // 2. 캐릭터 이미지 세팅 (진짜 이미지 없으면 더미 이미지 사용)
        if (characterImage != null)
        {
            if (data.characterIcon != null)
            {
                characterImage.sprite = data.characterIcon; // 진짜 완성본 이미지
            }
            else if (defaultIcon != null)
            {
                characterImage.sprite = defaultIcon; // 등록 안 되어있으면 임시 더미 이미지
            }

            characterImage.gameObject.SetActive(true);
        }

        // 3. 성급별 테두리/후광 색상 설정
        if (glowImage != null)
        {
            switch (data.rarity)
            {
                case 3: glowImage.color = color3Star; break;
                case 4: glowImage.color = color4Star; break;
                case 5: glowImage.color = color5Star; break;
            }
        }
    }
}