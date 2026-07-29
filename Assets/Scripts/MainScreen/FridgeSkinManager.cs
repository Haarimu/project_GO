using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class FridgeSkinManager : MonoBehaviour
{
    public static FridgeSkinManager instance;

    [SerializeField] List<FridgeSkinData> skins = new List<FridgeSkinData>(); // 전체 스킨 목록 (인스펙터 등록)

    List<int> ownedSkinIds = new List<int>();   // 보유한 스킨 ID
    int appliedSkinId = -1;                     // 적용된 스킨 ID (-1 = 미적용)

    const int SKIN_FRIDGE_LEVEL = 12;           // 스킨이 보이는 냉장고 레벨
    GameObject currentOverlay;                  // 현재 냉장고에 붙어있는 스킨 오브젝트 (오버레이)

    private void Awake()
    {
        if (instance == null)
        {
            instance = this;
            DontDestroyOnLoad(gameObject);
        }
        else
        {
            Destroy(gameObject);
        }
    }

    // ===== 조회 =====

    public List<FridgeSkinData> GetAllSkins()
    {
        return skins;
    }

    public FridgeSkinData GetSkinById(int id)
    {
        return skins.Find(s => s.ID == id);
    }

    public bool IsOwned(int id)
    {
        return ownedSkinIds.Contains(id);
    }

    public int GetAppliedSkinId()
    {
        return appliedSkinId;
    }

    public bool IsMaxLevelFridge()
    {
        if (FridgeManager.instance == null) return false;
        return FridgeManager.instance.GetFridgeLevel() == SKIN_FRIDGE_LEVEL;
    }

    // ===== 보유 / 적용 (코인 차감·저장은 호출하는 쪽에서 처리) =====

    // 구매 = 보유 목록에 추가
    public void AddOwnedSkin(int id)
    {
        if (!ownedSkinIds.Contains(id))
        {
            ownedSkinIds.Add(id);
        }
    }

    // 스킨 확정 적용 (편집 화면에서 [적용하기]/적용 [예])
    public void SetAppliedSkin(int id)
    {
        appliedSkinId = id;
        ApplySkinToFridge();
    }

    // ===== 미리보기 (저장/보유와 무관하게 화면에만 임시로) =====

    public void PreviewSkin(int id)
    {
        AttachOverlay(id);
    }

    // 미리보기 취소 → 확정된 스킨으로 복귀 (편집 화면 X로 나갈 때)
    public void CancelPreview()
    {
        ApplySkinToFridge();
    }

    // ===== 냉장고에 스킨 부착 =====

    // 확정 상태(appliedSkinId) 기준으로 다시 그림.
    // FridgeManager가 냉장고를 (재)생성할 때마다 호출됨
    public void ApplySkinToFridge()
    {
        AttachOverlay(appliedSkinId);
    }

    void AttachOverlay(int skinId)
    {
        RemoveOverlay();

        // 12레벨 냉장고가 아니면 스킨 안 보임
        if (FridgeManager.instance == null) return;
        if (FridgeManager.instance.GetFridgeLevel() != SKIN_FRIDGE_LEVEL) return;

        if (skinId == -1) return;  // 미적용

        FridgeSkinData skin = GetSkinById(skinId);
        if (skin == null || skin.overlaySprite == null) return;

        GameObject fridge = GameObject.FindWithTag("fridge");
        if (fridge == null) return;

        // 스킨 스프라이트를 냉장고의 자식으로 덧붙임 (오버레이를 12레벨 냉장고에 맞게 제작했다는 전제)
        currentOverlay = new GameObject("SkinOverlay");
        currentOverlay.transform.SetParent(fridge.transform, false);
        currentOverlay.transform.localPosition = Vector3.zero;
        currentOverlay.transform.localRotation = Quaternion.identity;
        currentOverlay.transform.localScale = Vector3.one * 4f;

        SpriteRenderer sr = currentOverlay.AddComponent<SpriteRenderer>();
        sr.sprite = skin.overlaySprite;

        // 냉장고보다 위에 보이도록 정렬 순서 +1 (필요하면 값 조정)
        SpriteRenderer fridgeSr = fridge.GetComponent<SpriteRenderer>();
        if (fridgeSr != null)
        {
            sr.sortingLayerID = fridgeSr.sortingLayerID;
            sr.sortingOrder = fridgeSr.sortingOrder + 1;
        }
    }

    void RemoveOverlay()
    {
        if (currentOverlay != null)
        {
            Destroy(currentOverlay);
            currentOverlay = null;
        }
    }

    // ===== 저장 / 로드 (SaveManager가 호출) =====

    public List<int> SaveOwnedSkinIds()
    {
        return ownedSkinIds;
    }

    public int SaveAppliedSkinId()
    {
        return appliedSkinId;
    }

    public void LoadData(List<int> loadedOwned, int loadedApplied)
    {
        ownedSkinIds = loadedOwned ?? new List<int>();  // 구버전 세이브엔 없을 수 있으니 null이면 빈 목록
        appliedSkinId = loadedApplied;
        // 실제 오버레이 부착은 FridgeManager.fridgeInstantiate() 안에서 호출됨
    }
}