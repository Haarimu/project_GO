using UnityEngine;
using UnityEngine.UI;
using TMPro;

// 배경색 카드 하나. ColorCard 프리팹에 부착 (SkinCard 프리팹을 복제해서 만들면 됨)
public class ColorCardUI : MonoBehaviour
{
    [SerializeField] Image previewImage;    // 색상 미리보기 (스프라이트 대신 색을 칠함)
    [SerializeField] GameObject ownedBadge; // "보유중" 뱃지
    [SerializeField] GameObject lockIcon;   // 자물쇠 (미보유 시 표시)
    [SerializeField] GameObject coinIcon;   // 가격 옆 코인 (구매 전에만 표시)
    [SerializeField] Button cardButton;     // 카드 클릭 → 미리보기
    [SerializeField] Button priceButton;    // 미보유 → 구매, 보유 → 적용
    [SerializeField] TMP_Text priceText;    // 미보유 → 가격, 보유 → "적용"

    int index;
    BrowsePanelController owner;

    public void Setup(int index, BrowsePanelController owner)
    {
        this.index = index;
        this.owner = owner;

        // 스프라이트 대신 색을 직접 칠함 (previewImage 알파는 프리팹에서 1로)
        if (previewImage != null) previewImage.color = BackgroundStyleManager.instance.GetColor(index);

        if (cardButton != null)
        {
            cardButton.onClick.RemoveAllListeners();
            cardButton.onClick.AddListener(() => owner.OnCardSelected(index));
        }
        if (priceButton != null)
        {
            priceButton.onClick.RemoveAllListeners();
            priceButton.onClick.AddListener(() => owner.OnCardAction(index, this));
        }

        Refresh();
    }

    // 보유 여부에 따라 뱃지/자물쇠/가격 표시 갱신
    public void Refresh()
    {
        bool owned = BackgroundStyleManager.instance.IsOwned(index);

        if (ownedBadge != null) ownedBadge.SetActive(owned);
        if (lockIcon != null) lockIcon.SetActive(!owned);
        if (coinIcon != null) coinIcon.SetActive(!owned);
        if (priceText != null) priceText.text = owned ? "적용" : BackgroundStyleManager.instance.GetPrice(index).ToString();
    }
}
