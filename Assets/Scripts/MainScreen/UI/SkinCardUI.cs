using UnityEngine;
using UnityEngine.UI;
using TMPro;

// 스킨 목록의 카드 하나. 카드 프리팹에 부착
public class SkinCardUI : MonoBehaviour
{
    [SerializeField] Image previewImage;   // 스킨 미리보기 아이콘
    [SerializeField] GameObject ownedBadge; // "보유중" 배지
    [SerializeField] GameObject lockIcon;   // 자물쇠 (미보유 시 적용)
    [SerializeField] GameObject coinIcon;   // 가격 옆 코인 (보유 시에는 숨김)
    [SerializeField] Button cardButton;     // 카드 클릭 → 미리보기
    [SerializeField] Button priceButton;    // 미보유 시 구매, 보유 시 적용 기능
    [SerializeField] TMP_Text priceText;    // 미보유 시 가격 텍스트, 보유 시 "적용" 텍스트 표시

    [Header("PriceText 가로 위치 (X)")]
    [SerializeField] float priceTextOffsetX = 11.3f;  // 가격 표시(코인 이미지 있을 때)
    [SerializeField] float appliedTextOffsetX = 0f;   // "적용" 표시(코인 이미지 없을 때)

    FridgeSkinData data;
    SkinBrowseUI owner;

    public void Setup(FridgeSkinData data, SkinBrowseUI owner)
    {
        this.data = data;
        this.owner = owner;

        if (previewImage != null) previewImage.sprite = data.previewIcon;

        if (cardButton != null)
        {
            cardButton.onClick.RemoveAllListeners();
            cardButton.onClick.AddListener(() => owner.OnCardSelected(data));
        }
        if (priceButton != null)
        {
            priceButton.onClick.RemoveAllListeners();
            priceButton.onClick.AddListener(() => owner.OnCardAction(data, this));
        }

        Refresh();
    }

    // 보유 여부에 따라 배지/자물쇠/가격 표시 갱신
    public void Refresh()
    {
        bool owned = FridgeSkinManager.instance.IsOwned(data.ID);

        if (ownedBadge != null) ownedBadge.SetActive(owned);
        if (lockIcon != null) lockIcon.SetActive(!owned);
        if (coinIcon != null) coinIcon.SetActive(!owned);          // 보유 시 코인 숨김
        if (priceText != null)
        {
            priceText.text = owned ? "적용" : data.price.ToString();
            var rt = priceText.rectTransform;
            var pos = rt.anchoredPosition;
            pos.x = owned ? appliedTextOffsetX : priceTextOffsetX;
            rt.anchoredPosition = pos;
        }
    }
}