using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using System.Linq;

public class CollectionUIManager : MonoBehaviour
{
    public static CollectionUIManager Instance { get; private set; }

    [Header("Data Source")]
//    [SerializeField] private FoodDatabase foodDatabase; // 전체 요리 SO 데이터베이스

    [Header("UI Parent References")]
    [SerializeField] private Transform contentParent; // ScrollView -> Viewport -> Content
//    [SerializeField] private DetailPanelUI detailPanel; // 좌측 상세 정보 패널 스크립트

    [Header("Prefabs")]
    [SerializeField] private GameObject categoryPrefab; // 카테고리 구역 프리팹
    [SerializeField] private GameObject itemSlotPrefab; // 요리 아이콘 슬롯 프리팹

    /*
    private void Awake()
    {
        if (Instance == null) Instance = this;
        else Destroy(gameObject);
    }

    private void Start()
    {
        InitCollectionUI();
    }
    
    public void InitCollectionUI()
    {
        // 1. 기존에 생성되어 있던 UI 요소가 있다면 깨끗하게 제거 (초기화)
        foreach (Transform child in contentParent)
        {
            Destroy(child.gameObject);
        }

        
        // 2. 전체 데이터를 카테고리(Enum 혹은 고유 string)별로 그룹화 (LINQ 사용)
        var categorizedData = foodDatabase.allFoods.GroupBy(x => x.category);

        foreach (var group in categorizedData)
        {
            // 3. 카테고리 그룹 프리팹 동적 생성
            GameObject catGo = Instantiate(categoryPrefab, contentParent);
            CategoryUI categoryUI = catGo.GetComponent<CategoryUI>();

            // 달성률 계산을 위한 리스트화
            List<FoodItemData> itemsInGroup = group.ToList();
            int unlockedCount = itemsInGroup.Count(x => x.isUnlocked);
            int totalCount = itemsInGroup.Count;

            // 카테고리 UI 텍스트 갱신 (예: 메인디쉬, 4/10)
            string categoryName = GetCategoryNameKorean(group.Key);
            categoryUI.SetupCategory(categoryName, unlockedCount, totalCount);

            // 4. 해당 카테고리 내부에 속한 아이템 슬롯들을 Grid Layout Group 아래에 동적 생성
            foreach (var itemData in itemsInGroup)
            {
                // 중요: 카테고리 프리팹 내부에 지정된 gridContainer를 부모로 설정
                GameObject slotGo = Instantiate(itemSlotPrefab, categoryUI.GridContainer);
                ItemSlotUI slotUI = slotGo.GetComponent<ItemSlotUI>();

                // 생성 직후 데이터를 전달하여 껍데기가 아닌 진짜 데이터 바인딩
                slotUI.Setup(itemData);
            }
        }
        // 5. 중첩 레이아웃(Vertical + Grid) 크기 뒤틀림 방지를 위한 강제 갱신
        StartCoroutine(RebuildLayoutCoroutine());
    }

    // 아이템 슬롯이 클릭되었을 때 실행되는 함수
    public void SelectGridItem(FoodItemData data)
    {
        if (detailPanel != null)
        {
            detailPanel.UpdateDetail(data); // 좌측 상세 패널 UI 업데이트
        }
    }

    // 카테고리 Enum 값을 이쁜 한국어 텍스트로 치환
    private string GetCategoryNameKorean(FoodCategory category)
    {
        return category switch
        {
            FoodCategory.MainDish => "메인디쉬",
            FoodCategory.Dessert => "디저트",
            FoodCategory.KoreanSet => "한식세트",
            _ => category.ToString()
        };
    }

    // UI 크기 정렬 버그를 방지하는 갱신 코루틴
    private IEnumerator RebuildLayoutCoroutine()
    {
        yield return null; // 한 프레임 대기하여 인스턴티에이트가 완전히 끝난 후 정렬
        LayoutRebuilder.ForceRebuildLayoutImmediate(contentParent.GetComponent<RectTransform>());
    }
        */
}
        