using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class GachaCard : MonoBehaviour
{
    public TextMeshProUGUI nameText;
    public Image cardBgImage;
    public Image characterImage;
    public Image glowImage;             // 카드 뒤 글로우 Image
    public GameObject newBadgeObject;   // New 뱃지

    [Header("성급별 스프라이트 (5성 그라데이션용)")]
    public Sprite defaultGlowSprite;    // 3성, 4성용 단색 흰색 블러 스프라이트
    public Sprite gradientGlowSprite5Star; // 5성 전용 그라데이션 블러 스프라이트

    // HEX 컬러 변환 유틸리티
    private Color ColorFromHex(string hex)
    {
        if (ColorUtility.TryParseHtmlString(hex, out Color color))
            return color;
        return Color.white;
    }

    public void SetupCard(CharacterData data, Sprite defaultIcon = null)
    {
        if (data == null) return;

        // 1. 이름 및 아이콘 설정
        if (nameText != null) nameText.text = data.characterName;

        if (characterImage != null)
        {
            if (data.characterIcon != null)
            {
                characterImage.sprite = data.characterIcon;
                characterImage.gameObject.SetActive(true);
            }
            else if (defaultIcon != null)
            {
                characterImage.sprite = defaultIcon;
                characterImage.gameObject.SetActive(true);
            }
            else
            {
                characterImage.gameObject.SetActive(false);
            }
        }

        // 2. 정확한 HEX 색상 정의
        Color color3Star = ColorFromHex("#177FD4");
        Color color4Star = ColorFromHex("#EB50EE");

        // 3. 신규 여부 체크 (보관함 카운트 방식)
        bool isNew = false;
        if (CharacterStorageManager.Instance != null)
        {
            int count = 0;
            foreach (var charData in CharacterStorageManager.Instance.ownedCharacters)
            {
                if (charData == data) count++;
            }
            isNew = (count <= 1);
        }

        // 4. 성급별 테두리 및 글로우 적용
        Color targetColor = color3Star;
        if (data.rarity == 4) targetColor = color4Star;

        if (cardBgImage != null) cardBgImage.color = targetColor;

        // 5. 글로우 연출 처리
        if (glowImage != null)
        {
            glowImage.gameObject.SetActive(isNew);

            if (isNew)
            {
                if (data.rarity == 5)
                {
                    // 5성: 미리 만들어둔 그라데이션 글로우 스프라이트 적용
                    if (gradientGlowSprite5Star != null)
                    {
                        glowImage.sprite = gradientGlowSprite5Star;
                        glowImage.color = Color.white; // 원본 색상 유지
                    }
                }
                else
                {
                    // 3성, 4성: 단색 블러 스프라이트에 색상 입히기
                    if (defaultGlowSprite != null) glowImage.sprite = defaultGlowSprite;
                    glowImage.color = targetColor;
                }
            }
        }

        if (newBadgeObject != null)
        {
            newBadgeObject.SetActive(isNew);
        }
    }
}