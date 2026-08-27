using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class GachaCard : MonoBehaviour
{
    [Header("UI 연결")]
    public TMP_Text nameText;    // 카드 텍스트
    public Image glowImage;      // 아까 만든 후광(GlowImage)

    [Header("성급별 후광 색상")]
    public Color color3Star = new Color(0.3f, 0.7f, 1f, 0.8f); // 3성: 파란색
    public Color color4Star = new Color(0.7f, 0.3f, 1f, 0.9f); // 4성: 보라색
    public Color color5Star = new Color(1f, 0.8f, 0.2f, 1f);   // 5성: 황금색

    // 카드가 생성될 때 데이터를 전달받아 세팅하는 함수
    public void SetupCard(CharacterData data)
    {
        if (data == null) return;

        // 텍스트 설정
        if (nameText != null)
        {
            nameText.text = $"{data.characterName}\n{data.rarity}★";
        }

        // 성급별 후광 색상 변경
        if (glowImage != null)
        {
            switch (data.rarity)
            {
                case 3:
                    glowImage.color = color3Star;
                    break;
                case 4:
                    glowImage.color = color4Star;
                    break;
                case 5:
                    glowImage.color = color5Star;
                    break;
            }
        }
    }
}