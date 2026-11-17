using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

// 스킨 / 배경 공용 브라우즈 패널 컨트롤러.
// 하나의 ScrollView(Scroll Rect)를 공유하고, 탭에 따라 Content만 교체한다.
//  - 스킨 탭  : SkinContent      + SkinCardUI  카드 (FridgeSkinManager)
//  - 배경 탭  : BackgroundContent + ColorCardUI 카드 (BackgroundStyleManager)
//
// 흐름:
//  - FridgeTapButton 을 누르면 패널이 열리고(기본 스킨 탭) 관리 버튼 2개가 나타난다.
//  - SkinManageButton / BackgroundManageButton 은 "탭 전환" 전용 (스스로 열지 않음).
//  - 열기 전에는 관리 버튼 2개가 비활성(화면에 안 보임).
public class BrowsePanelController : MonoBehaviour
{
    enum Tab { None, Skin, Background }

    [Header("진입 / 탭 버튼")]
    [SerializeField] Button fridgeTapButton;         // 냉장고 탭 버튼 → 패널 열기(진입점)
    [SerializeField] Button skinManageButton;        // 스킨 탭 (열린 뒤에만 노출)
    [SerializeField] Button backgroundManageButton;  // 배경 탭 (열린 뒤에만 노출)
    [SerializeField] Button closeButton;             // 닫기(X)

    [Header("공용 스크롤")]
    [SerializeField] GameObject browsePanel;         // 패널 전체 (한 개)
    [SerializeField] GameObject bluePanel;           // 배경 파란 패널 (browsePanel 과 함께 노출/숨김)
    [SerializeField] GameObject whitePanel;          // 배경 흰 패널 (browsePanel 과 함께 노출/숨김)
    [SerializeField] ScrollRect scrollRect;          // 공용 Scroll Rect

    [Header("스킨 탭")]
    [SerializeField] RectTransform skinContent;      // Viewport 아래 SkinContent
    [SerializeField] GameObject skinCardPrefab;      // SkinCardUI 프리팹
    [SerializeField] Sprite skinTabOnSprite;         // 스킨 탭 선택됨(On) 이미지
    [SerializeField] Sprite skinTabOffSprite;        // 스킨 탭 해제됨(Off) 이미지

    [Header("배경 탭")]
    [SerializeField] RectTransform backgroundContent;  // Viewport 아래 BackgroundContent
    [SerializeField] GameObject colorCardPrefab;       // ColorCardUI 프리팹
    [SerializeField] Sprite backgroundTabOnSprite;     // 배경 탭 선택됨(On) 이미지
    [SerializeField] Sprite backgroundTabOffSprite;    // 배경 탭 해제됨(Off) 이미지

    readonly List<GameObject> spawnedCards = new List<GameObject>();

    Tab currentTab = Tab.None;
    CameraController cameraController;
    TabButtonManager tabButtonManager;

    void Start()
    {
        cameraController = FindObjectOfType<CameraController>();
        tabButtonManager = FindObjectOfType<TabButtonManager>();

        if (fridgeTapButton != null) fridgeTapButton.onClick.AddListener(OpenBrowse);
        if (skinManageButton != null) skinManageButton.onClick.AddListener(ShowSkin);
        if (backgroundManageButton != null) backgroundManageButton.onClick.AddListener(ShowBackground);
        if (closeButton != null) closeButton.onClick.AddListener(CloseBrowse);

        // 시작 상태: 패널 / 닫기 / 관리 버튼 모두 숨김
        HideAll();
    }

    // ===== 진입점: 냉장고 탭 버튼 =====

    void OpenBrowse()
    {
        // (게임 규칙) 냉장고 최대 레벨(상단 개방) 전에는 이용 불가.
        //  이 제약이 필요 없으면 아래 if 블록을 삭제하면 된다.
        if (FridgeSkinManager.instance == null || !FridgeSkinManager.instance.IsMaxLevelFridge())
        {
            if (Toast.instance != null)
                Toast.instance.Show("냉장고를 업그레이드로 모두 완료해야 이용 가능한 기능입니다.");
            return;
        }

        // 관리 버튼 2개 노출
        if (skinManageButton != null) skinManageButton.gameObject.SetActive(true);
        if (backgroundManageButton != null) backgroundManageButton.gameObject.SetActive(true);

        // 패널 / 닫기 노출
        if (browsePanel != null) browsePanel.SetActive(true);
        if (bluePanel != null) bluePanel.SetActive(true);
        if (whitePanel != null) whitePanel.SetActive(true);
        if (closeButton != null) closeButton.gameObject.SetActive(true);

        // 열려있는 동안 냉장고 탭 재진입 잠금
        if (fridgeTapButton != null) fridgeTapButton.interactable = false;

        // 카메라 뷰 진입 (스킨 미리보기용)
        if (cameraController != null) cameraController.EnterSkinBrowseView();

        // 기본 탭 = 스킨
        currentTab = Tab.None;   // 강제 전환 위해 초기화
        ShowSkin();
    }

    // ===== 탭 전환 =====

    // 스킨 탭 (= SkinManageButton)
    public void ShowSkin()
    {
        if (currentTab == Tab.Skin) return;

        SwitchTab(Tab.Skin);
        BuildSkinList();
    }

    // 배경 탭 (= BackgroundManageButton)
    public void ShowBackground()
    {
        if (BackgroundStyleManager.instance == null) return;
        if (currentTab == Tab.Background) return;

        SwitchTab(Tab.Background);
        BuildColorList();
    }

    // Content 교체 + ScrollRect.content 재지정 + 스크롤 맨 위로
    void SwitchTab(Tab tab)
    {
        currentTab = tab;

        bool skin = tab == Tab.Skin;

        if (skinContent != null) skinContent.gameObject.SetActive(skin);
        if (backgroundContent != null) backgroundContent.gameObject.SetActive(!skin);

        if (scrollRect != null)
        {
            scrollRect.content = skin ? skinContent : backgroundContent;
            scrollRect.verticalNormalizedPosition = 1f;  // 맨 위로 리셋
        }

        // On/Off 상태 이미지 교체 (interactable 은 건드리지 않으므로 반투명해지지 않음)
        // 재선택은 ShowSkin/ShowBackground 의 currentTab 체크로 무시된다.
        UpdateTabSprites(skin);
    }

    // 선택 상태에 맞춰 두 탭 버튼의 스프라이트를 교체
    void UpdateTabSprites(bool skinSelected)
    {
        if (skinManageButton != null && skinManageButton.image != null)
            skinManageButton.image.sprite = skinSelected ? skinTabOnSprite : skinTabOffSprite;

        if (backgroundManageButton != null && backgroundManageButton.image != null)
            backgroundManageButton.image.sprite = skinSelected ? backgroundTabOffSprite : backgroundTabOnSprite;
    }

    // ===== 닫기 =====

    void CloseBrowse()
    {
        // 카메라 뷰 복귀
        if (cameraController != null) cameraController.ExitSkinBrowseView();

        // 미리보기 중이던 값은 확정된 값으로 되돌림
        if (FridgeSkinManager.instance != null) FridgeSkinManager.instance.CancelPreview();
        if (BackgroundStyleManager.instance != null) BackgroundStyleManager.instance.CancelPreview();

        // 냉장고 탭 재진입 허용
        if (fridgeTapButton != null) fridgeTapButton.interactable = true;

        // 하단 탭 5개(Item/Recipe/Fridge/Guide/Storage)를 모두 ON 상태로 복원
        if (tabButtonManager != null) tabButtonManager.ResetTabs();

        ClearCards();
        HideAll();
    }

    // 패널 / 닫기 / 관리 버튼 전부 숨김 + 상태 초기화
    void HideAll()
    {
        if (browsePanel != null) browsePanel.SetActive(false);
        if (bluePanel != null) bluePanel.SetActive(false);
        if (whitePanel != null) whitePanel.SetActive(false);
        if (closeButton != null) closeButton.gameObject.SetActive(false);

        if (skinManageButton != null) skinManageButton.gameObject.SetActive(false);
        if (backgroundManageButton != null) backgroundManageButton.gameObject.SetActive(false);

        currentTab = Tab.None;
    }

    // ===== 목록 생성 =====

    void ClearCards()
    {
        foreach (GameObject card in spawnedCards) Destroy(card);
        spawnedCards.Clear();
    }

    void BuildSkinList()
    {
        ClearCards();

        List<FridgeSkinData> skins = FridgeSkinManager.instance.GetAllSkins();
        if (skins == null) return;

        foreach (FridgeSkinData skin in skins)
        {
            GameObject obj = Instantiate(skinCardPrefab, skinContent);
            SkinCardUI card = obj.GetComponent<SkinCardUI>();
            if (card != null) card.Setup(skin, this);
            spawnedCards.Add(obj);
        }
    }

    void BuildColorList()
    {
        ClearCards();

        int count = BackgroundStyleManager.instance.GetColorCount();
        for (int i = 0; i < count; i++)
        {
            GameObject obj = Instantiate(colorCardPrefab, backgroundContent);
            ColorCardUI card = obj.GetComponent<ColorCardUI>();
            if (card != null) card.Setup(i, this);
            spawnedCards.Add(obj);
        }
    }

    // ===== 스킨 카드 콜백 =====

    // 카드 클릭 시 미리보기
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
                onYes: () => TryPurchaseSkin(skin, card)
            );
        }
        else
        {
            ApplySkin(skin);
        }
    }

    void TryPurchaseSkin(FridgeSkinData skin, SkinCardUI card)
    {
        if (!PlayerDataManager.instance.SpendCoin(skin.price))
        {
            Toast.instance.Show("코인이 부족합니다.");
            return;
        }

        FridgeSkinManager.instance.AddOwnedSkin(skin.ID);
        SaveManager.Instance.Save();      // 구매 기록 저장
        card.Refresh();                    // 가격/버튼 "적용"으로 변경

        ConfirmPopup.instance.Show(
            "구매하신 스킨을 적용하시겠습니까?",
            onYes: () => ApplySkin(skin)
            // [아니오] 면 구매만 하고 적용 안 함
        );
    }

    void ApplySkin(FridgeSkinData skin)
    {
        FridgeSkinManager.instance.SetAppliedSkin(skin.ID);
        SaveManager.Instance.Save();
        Toast.instance.Show("스킨이 적용되었습니다.");
    }

    // ===== 배경색 카드 콜백 =====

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
                onYes: () => TryPurchaseColor(index, card)
            );
        }
        else
        {
            ApplyColor(index);
        }
    }

    void TryPurchaseColor(int index, ColorCardUI card)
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
