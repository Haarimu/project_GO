using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

// 배경색 변경 UI (스킨 변경 UI와 동일한 스크롤 그리드 형식)
public class BackgroundBrowseUI : MonoBehaviour
{
    [Header("열기 / 닫기")]
    [SerializeField] Button backgroundManageButton;  // 이걸 누르면 배경색 목록 열림
    [SerializeField] Button skinManageButton;         // 열 때 같이 숨길 다른 관리 버튼
    [SerializeField] Button closeButton;              // 닫기(X)
    [SerializeField] Button fridgeTapButton;          // 냉장고 탭 버튼 (열려있는 동안 잠금)

    [Header("목록 (스크롤 그리드)")]
    [SerializeField] GameObject browsePanel;   // 배경색 패널 전체 (한 개짜리)
    [SerializeField] Transform cardParent;     // ScrollView의 Content
    [SerializeField] GameObject cardPrefab;    // ColorCardUI 프리팹

    List<GameObject> spawnedCards = new List<GameObject>();

    void Start()
    {
        if (backgroundManageButton != null) backgroundManageButton.onClick.AddListener(OpenBrowse);
        if (closeButton != null) closeButton.onClick.AddListener(CloseBrowse);

        if (browsePanel != null) browsePanel.SetActive(false);
        if (closeButton != null) closeButton.gameObject.SetActive(false);
    }

    // ===== 열기 / 닫기 =====

    void OpenBrowse()
    {
        if (BackgroundStyleManager.instance == null) return;

        if (skinManageButton != null) skinManageButton.gameObject.SetActive(false);
        if (backgroundManageButton != null) backgroundManageButton.gameObject.SetActive(false);
        if (fridgeTapButton != null) fridgeTapButton.interactable = false;

        if (browsePanel != null) browsePanel.SetActive(true);
        if (closeButton != null) closeButton.gameObject.SetActive(true);

        BuildList();
    }

    void CloseBrowse()
    {
        if (browsePanel != null) browsePanel.SetActive(false);
        if (closeButton != null) closeButton.gameObject.SetActive(false);

        if (skinManageButton != null) skinManageButton.gameObject.SetActive(true);
        if (backgroundManageButton != null) backgroundManageButton.gameObject.SetActive(true);
        if (fridgeTapButton != null) fridgeTapButton.interactable = true;

        // 닫을 때 미리보기 중이었다면 확정된 색으로 복원
        if (BackgroundStyleManager.instance != null) BackgroundStyleManager.instance.CancelPreview();
    }

    // ===== 목록 생성 =====

    void BuildList()
    {
        foreach (GameObject card in spawnedCards) Destroy(card);
        spawnedCards.Clear();

        int count = BackgroundStyleManager.instance.GetColorCount();
        for (int i = 0; i < count; i++)
        {
            GameObject obj = Instantiate(cardPrefab, cardParent);
            ColorCardUI card = obj.GetComponent<ColorCardUI>();
            if (card != null) card.Setup(i, this);
            spawnedCards.Add(obj);
        }
    }

    // ===== 카드 콜백 =====

    // 카드 클릭 시 미리보기
    public void OnCardSelected(int index)
    {
        BackgroundStyleManager.instance.PreviewColor(index);
    }

    // 가격/적용 버튼 → 구매 또는 적용
    public void OnCardAction(int index, ColorCardUI card)
    {
        if (!BackgroundStyleManager.instance.IsOwned(index))
        {
            ConfirmPopup.instance.Show(
                "선택하신 색상을 구매하시겠습니까?",
                onYes: () => TryPurchase(index, card)
            );
        }
        else
        {
            ApplyColor(index);
        }
    }

    void TryPurchase(int index, ColorCardUI card)
    {
        int price = BackgroundStyleManager.instance.GetPrice(index);

        if (!PlayerDataManager.instance.SpendCoin(price))
        {
            Toast.instance.Show("코인이 부족합니다.");
            return;
        }

        BackgroundStyleManager.instance.AddOwnedColor(index);
        SaveManager.Instance.Save();      // 구매 기록 저장
        card.Refresh();                    // 가격/버튼 "적용"으로 변경

        ConfirmPopup.instance.Show(
            "구매하신 색상을 적용하시겠습니까?",
            onYes: () => ApplyColor(index)
            // [아니오] 면 구매만 하고 적용 안 함
        );
    }

    void ApplyColor(int index)
    {
        BackgroundStyleManager.instance.SetAppliedColor(index);
        SaveManager.Instance.Save();
        Toast.instance.Show("배경색이 적용되었습니다.");
    }
}
