using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using TMPro;

// 메인 화면 스킨 둘러보기 UI (씬 로컬 컴포넌트, 인스펙터에서 참조 연결)
public class SkinBrowseUI : MonoBehaviour
{
    [Header("열기 / 닫기")]
    [SerializeField] Button skinManageButton;        // 이걸 누르면 둘러보기 진입
    [SerializeField] Button backgroundManageButton;  // 진입 시 같이 숨길 버튼
    [SerializeField] Button closeButton;             // 닫기(X) - 둘러보기 종료
    [SerializeField] Button fridgeTapButton;         // 둘러보기 중 클릭만 막음(표시는 유지)

    [Header("둘러보기 패널 / 버튼")]
    [SerializeField] GameObject browsePanel;     // 좌/우/가운데 버튼을 담은 부모 오브젝트
    [SerializeField] Button leftButton;          // 이전 스킨 (주황)
    [SerializeField] Button rightButton;         // 다음 스킨 (초록)
    [SerializeField] Button actionButton;        // 가운데 (빨강) - 구매/적용
    [SerializeField] TMP_Text actionButtonText;  // 가운데 버튼 라벨 ("구매" / "적용")

    int currentIndex = 0;  // FridgeSkinManager.skins 목록에서의 현재 위치

    void Start()
    {
        if (skinManageButton != null) skinManageButton.onClick.AddListener(OpenBrowse);
        if (closeButton != null) closeButton.onClick.AddListener(CloseBrowse);
        if (leftButton != null) leftButton.onClick.AddListener(Prev);
        if (rightButton != null) rightButton.onClick.AddListener(Next);
        if (actionButton != null) actionButton.onClick.AddListener(OnActionClicked);

        // 처음엔 둘러보기 UI 숨김
        if (browsePanel != null) browsePanel.SetActive(false);
        if (closeButton != null) closeButton.gameObject.SetActive(false);
    }

    // ===== 열기 / 닫기 =====

    // SkinManageButton 클릭 → 관리 버튼 2개 숨기고 둘러보기 UI + X 표시
    void OpenBrowse()
    {
        if (FridgeSkinManager.instance == null || !FridgeSkinManager.instance.IsMaxLevelFridge())
        {
            Toast.instance.Show("냉장고 업그레이드를 모두 완료해야 이용 가능한 서비스입니다.");
            return;
        }

        if (skinManageButton != null) skinManageButton.gameObject.SetActive(false);
        if (backgroundManageButton != null) backgroundManageButton.gameObject.SetActive(false);

        if (fridgeTapButton != null) fridgeTapButton.interactable = false;

        if (browsePanel != null) browsePanel.SetActive(true);
        if (closeButton != null) closeButton.gameObject.SetActive(true);

        ShowCurrent();  // 진입 시 현재 스킨 미리보기
    }

    // X 클릭 → 둘러보기 UI 숨기고 관리 버튼 2개 복구, 미리보기 취소
    void CloseBrowse()
    {
        if (browsePanel != null) browsePanel.SetActive(false);
        if (closeButton != null) closeButton.gameObject.SetActive(false);

        if (skinManageButton != null) skinManageButton.gameObject.SetActive(true);
        if (backgroundManageButton != null) backgroundManageButton.gameObject.SetActive(true);

        if (fridgeTapButton != null) fridgeTapButton.interactable = true;

        if (FridgeSkinManager.instance != null) FridgeSkinManager.instance.CancelPreview();
    }

    // ===== 좌/우 네비게이션 =====

    void Prev()
    {
        int count = SkinCount();
        if (count == 0) return;

        currentIndex = (currentIndex - 1 + count) % count;  // 순환
        ShowCurrent();
    }

    void Next()
    {
        int count = SkinCount();
        if (count == 0) return;

        currentIndex = (currentIndex + 1) % count;  // 순환
        ShowCurrent();
    }

    // 현재 인덱스의 스킨을 미리보기하고 가운데 버튼 라벨 갱신
    void ShowCurrent()
    {
        var skins = GetSkins();
        if (skins == null || skins.Count == 0) return;

        currentIndex = Mathf.Clamp(currentIndex, 0, skins.Count - 1);
        FridgeSkinData skin = skins[currentIndex];

        FridgeSkinManager.instance.PreviewSkin(skin.ID);  // 화면에만 임시 적용 (저장 X)
        UpdateActionButton(skin);
    }

    // ===== 가운데 버튼: 구매 또는 적용 =====

    void OnActionClicked()
    {
        var skins = GetSkins();
        if (skins == null || skins.Count == 0) return;

        FridgeSkinData skin = skins[currentIndex];

        if (!FridgeSkinManager.instance.IsOwned(skin.ID))
        {
            // 미보유 → 구매 확인 팝업
            ConfirmPopup.instance.Show(
                "선택하신 스킨을 구매하시겠습니까?",
                onYes: () => TryPurchase(skin)
            );
        }
        else
        {
            // 보유 → 바로 적용
            ApplySkin(skin);
        }
    }

    // 구매 시도 (코인 차감 → 보유 처리 → 적용 여부 팝업)
    void TryPurchase(FridgeSkinData skin)
    {
        if (!PlayerDataManager.instance.SpendCoin(skin.price))
        {
            Toast.instance.Show("코인이 부족합니다.");   // (원하면 팝업으로 교체 가능)
            return;
        }

        FridgeSkinManager.instance.AddOwnedSkin(skin.ID);
        SaveManager.Instance.Save();          // 구매 거래 즉시 저장
        UpdateActionButton(skin);             // 라벨 "구매" → "적용"

        ConfirmPopup.instance.Show(
            "구매하신 스킨을 적용시키겠습니까?",
            onYes: () => ApplySkin(skin)
            // [아니오] → 적용 안 하고 둘러보기 화면 그대로 유지 (미리보기는 계속 보임)
        );
    }

    // 스킨 확정 적용 + 저장 + 토스트
    void ApplySkin(FridgeSkinData skin)
    {
        FridgeSkinManager.instance.SetAppliedSkin(skin.ID);
        SaveManager.Instance.Save();
        Toast.instance.Show("스킨이 적용되었습니다.");
    }

    void UpdateActionButton(FridgeSkinData skin)
    {
        if (actionButtonText == null) return;

        bool owned = FridgeSkinManager.instance.IsOwned(skin.ID);
        actionButtonText.text = owned ? "적용" : $"구매 ({skin.price})";
    }

    // ===== 헬퍼 =====

    List<FridgeSkinData> GetSkins()
    {
        if (FridgeSkinManager.instance == null) return null;
        return FridgeSkinManager.instance.GetAllSkins();
    }

    int SkinCount()
    {
        var skins = GetSkins();
        return skins == null ? 0 : skins.Count;
    }
}