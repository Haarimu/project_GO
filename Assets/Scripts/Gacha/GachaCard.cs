using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class GachaCard : MonoBehaviour
{
    [Header("UI 연결")]
    public TMP_Text nameText;
    public Image cardBgImage;
    public Image characterImage;
    public Image glowImage;
    public GameObject newBadgeObject;

    [Header("카드 배경 스프라이트")]
    public Sprite defaultCardBgSprite;    // 3, 4성용 기본 9-Sliced 스프라이트
    public Sprite cardBgSprite5Star;      // 5성용 선명한 그라데이션 스프라이트

    [Header("성급별 글로우 스프라이트")]
    public Sprite defaultGlowSprite;      // 3, 4성용 단색 블러 스프라이트 (Frame 4)
    public Sprite gradientGlowSprite5Star; // 5성용 그라데이션 블러 스프라이트 (Frame 1)

    public void SetupCard(CharacterData data, bool isNew, Sprite defaultIcon = null)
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

        // 2. 성급별 색상 정의
        Color color3Star = ColorFromHex("#177FD4");
        Color color4Star = ColorFromHex("#EB50EE");

        Color targetColor = color3Star;
        if (data.rarity == 4) targetColor = color4Star;

        // 3. 카드 본체 배경(테두리) 스프라이트 및 색상 적용
        if (cardBgImage != null)
        {
            if (data.rarity == 5)
            {
                // 5성: 준비한 5성 전용 그라데이션 스프라이트로 교체하고 원본 색 유지
                if (cardBgSprite5Star != null) cardBgImage.sprite = cardBgSprite5Star;
                cardBgImage.color = Color.white;
            }
            else
            {
                // 3성, 4성: 기본 9-Sliced 스프라이트로 복구하고 성급별 색상 적용
                if (defaultCardBgSprite != null) cardBgImage.sprite = defaultCardBgSprite;
                cardBgImage.color = targetColor;
            }
        }

        // 4. 글로우 및 NEW 뱃지 연출 처리
        if (glowImage != null)
        {
            glowImage.gameObject.SetActive(isNew);

            if (isNew)
            {
                if (data.rarity == 5)
                {
                    if (gradientGlowSprite5Star != null)
                    {
                        glowImage.sprite = gradientGlowSprite5Star;
                        glowImage.color = Color.white;
                    }
                }
                else
                {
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

    private Color ColorFromHex(string hex)
    {
        if (ColorUtility.TryParseHtmlString(hex, out Color color))
        {
            return color;
        }
        return Color.white;
    }
}