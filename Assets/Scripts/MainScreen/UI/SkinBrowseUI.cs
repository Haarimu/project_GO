using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

// 메인 화면 스킨 목록 UI (교환상점 스타일 스크롤 그리드)
public class SkinBrowseUI : MonoBehaviour
{
    [Header("열기 / 닫기")]
    [SerializeField] Button skinManageButton;        // 이걸 누르면 목록 진입
    [SerializeField] Button backgroundManageButton;  // 진입 시 같이 숨길 버튼
    [SerializeField] Button closeButton;             // 닫기(X)
    [SerializeField] Button fridgeTapButton;         // 진입 중 클릭만 막을 버튼

    [Header("스킨 목록 (스크롤 그리드)")]
    [SerializeField] GameObject browsePanel;   // 스킨 패널 전체 (켜고 끔)
    [SerializeField] Transform cardParent;     // ScrollView의 Content
    [SerializeField] GameObject cardPrefab;    // SkinCardUI 프리팹

    List<GameObject> spawnedCards = new List<GameObject>();

    CameraController cameraController;

    void Start()
    {
        cameraController = FindObjectOfType<CameraController>();

        if (skinManageButton != null) skinManageButton.onClick.AddListener(OpenBrowse);
        if (closeButton != null) closeButton.onClick.AddListener(CloseBrowse);

        if (browsePanel != null) browsePanel.SetActive(false);
        if (closeButton != null) closeButton.gameObject.SetActive(false);
    }

    // ===== 열기 / 닫기 =====

    void OpenBrowse()
    {
        // 12레벨(최종 레벨)이 아니면 이용 불가 안내 후 종료
        if (FridgeSkinManager.instance == null || !FridgeSkinManager.instance.IsMaxLevelFridge())
        {
            Toast.instance.Show("냉장고 업그레이드를 모두 완료해야 이용 가능한 서비스입니다.");
            return;
        }

        if (skinManageButton != null) skinManageButton.gameObject.SetActive(false);
        if (backgroundManageButton != null) backgroundManageButton.gameObject.SetActive(false);
        if (fridgeTapButton != null) fridgeTapButton.interactable = false;

        if (browsePanel != null) browsePanel.SetActive(true);
        if (cameraController != null) cameraController.EnterSkinBrowseView();
        if (closeButton != null) closeButton.gameObject.SetActive(true);

        BuildList();
    }

    void CloseBrowse()
    {
        if (browsePanel != null) browsePanel.SetActive(false);
        if (cameraController != null) cameraController.ExitSkinBrowseView();
        if (closeButton != null) closeButton.gameObject.SetActive(false);

        if (skinManageButton != null) skinManageButton.gameObject.SetActive(true);
        if (backgroundManageButton != null) backgroundManageButton.gameObject.SetActive(true);
        if (fridgeTapButton != null) fridgeTapButton.interactable = true;

        // 적용 안 한 미리보기는 버리고 확정 스킨으로 복귀
        if (FridgeSkinManager.instance != null) FridgeSkinManager.instance.CancelPreview();
    }

    // ===== 목록 생성 =====

    void BuildList()
    {
        // 기존 카드 정리
        foreach (GameObject card in spawnedCards) Destroy(card);
        spawnedCards.Clear();

        var skins = FridgeSkinManager.instance.GetAllSkins();
        if (skins == null) return;

        foreach (FridgeSkinData skin in skins)
        {
            GameObject obj = Instantiate(cardPrefab, cardParent);
            SkinCardUI card = obj.GetComponent<SkinCardUI>();
            if (card != null) card.Setup(skin, this);
            spawnedCards.Add(obj);
        }
    }

    // ===== 카드 콜백 =====

    // 카드 탭 → 미리보기
    public void OnCardSelected(FridgeSkinData skin)
    {
        FridgeSkinManager.instance.PreviewSkin(skin.ID);
    }

    // 가격/적용 버튼 → 구매 또는 적용
    public void OnCardAction(FridgeSkinData skin, SkinCardUI card)
    {
        if (!FridgeSkinManager.instance.IsOwned(skin.ID))
        {
            ConfirmPopup.instance.Show(
                "선택하신 스킨을 구매하시겠습니까?",
                onYes: () => TryPurchase(skin, card)
            );
        }
        else
        {
            ApplySkin(skin);
        }
    }

    void TryPurchase(FridgeSkinData skin, SkinCardUI card)
    {
        if (!PlayerDataManager.instance.SpendCoin(skin.price))
        {
            Toast.instance.Show("코인이 부족합니다.");
            return;
        }

        FridgeSkinManager.instance.AddOwnedSkin(skin.ID);
        SaveManager.Instance.Save();      // 구매 즉시 저장
        card.Refresh();                    // 배지/버튼 "적용"으로 갱신

        ConfirmPopup.instance.Show(
            "구매하신 스킨을 적용시키겠습니까?",
            onYes: () => ApplySkin(skin)
            // [아니오] → 적용 안 하고 목록 유지
        );
    }

    void ApplySkin(FridgeSkinData skin)
    {
        FridgeSkinManager.instance.SetAppliedSkin(skin.ID);
        SaveManager.Instance.Save();
        Toast.instance.Show("스킨이 적용되었습니다.");
    }
}