using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class GachaCard : MonoBehaviour
{
    public TextMeshProUGUI nameText;
    public Image cardBgImage;
    public Image characterImage;
    public GameObject newBadgeObject; // ★ NEW 뱃지 오브젝트 연결용

    [Header("성급별 색상")]
    public Color color3Star = new Color(0.2f, 0.6f, 1.0f);
    public Color color4Star = new Color(0.7f, 0.3f, 1.0f);
    public Color color5Star = new Color(1.0f, 0.8f, 0.2f);

    // isNew 매개변수 추가
    public void SetupCard(CharacterData data, Sprite defaultIcon = null, bool isNew = false)
    {
        // 1. 이름 설정
        if (nameText != null) nameText.text = data.characterName;

        // 2. 캐릭터 이미지 설정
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

        // 3. 성급별 색상 적용
        Color targetColor = color3Star;
        switch (data.rarity)
        {
            case 3: targetColor = color3Star; break;
            case 4: targetColor = color4Star; break;
            case 5: targetColor = color5Star; break;
        }
        if (cardBgImage != null) cardBgImage.color = targetColor;

        // 4. 최초 획득(isNew) 여부에 따라 뱃지 활성화/비활성화
        if (newBadgeObject != null)
        {
            newBadgeObject.SetActive(isNew);
        }
    }
}