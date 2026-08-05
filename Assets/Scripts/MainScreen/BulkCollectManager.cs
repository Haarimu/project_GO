using System.Collections;
using System.Collections.Generic;
using System.Text;
using UnityEngine;
using UnityEngine.UI;

// 씬에 배치된 모든 캐릭터의 생성된 아이템을 한 번에 수령하는 매니저.
// 개별 수령과 동일한 코드 경로(GetIngredient.Get())를 재사용해서
// 데이터 저장과 아이콘 시각 처리가 기존 동작과 100% 일치하도록 한다.
public class BulkCollectManager : MonoBehaviour
{
    [Tooltip("일괄 수령 버튼(선택). 지정하면 Start에서 자동으로 onClick에 CollectAll을 연결한다.")]
    [SerializeField] Button collectAllButton;

    void Start()
    {
        // 버튼이 지정돼 있으면 자동 배선. Inspector onClick으로 직접 연결해도 동작한다.
        if (collectAllButton != null)
        {
            collectAllButton.onClick.RemoveListener(CollectAll);
            collectAllButton.onClick.AddListener(CollectAll);
        }
    }

    // 일괄 수령 버튼에서 호출. 씬의 모든 캐릭터 중 생성된 아이템이 있는 캐릭터만 수령한다.
    public void CollectAll()
    {
        GetIngredient[] icons = FindObjectsOfType<GetIngredient>();

        // 수령한 재료의 이름과 개수를 토스트에 함께 보여주기 위해 미리 모은다.
        StringBuilder message = new StringBuilder();
        int collectedChars = 0;

        foreach (GetIngredient icon in icons)
        {
            IngredientGenerator gen = icon.ingredientGenerator;

            // 참조가 없거나(비정상), 아직 생성된 아이템이 없는 캐릭터는 건너뛴다.
            if (gen == null || gen.currentAmount <= 0)
            {
                continue;
            }

            // Get()이 currentAmount를 0으로 초기화하므로, 초기화 전에 이름/개수를 먼저 확보한다.
            string ingredientName = gen.IngredientName;
            int amount = gen.currentAmount;

            icon.Get();  // 개별 수령 로직 재사용: 아이콘 숨김 + SaveAndInitAmount()
            collectedChars++;

            message.Append('\n').Append(ingredientName).Append(" x").Append(amount);
        }

        // 피드백. Toast가 씬에 없을 수도 있으니 방어적으로 호출한다.
        if (Toast.instance != null)
        {
            Toast.instance.Show(collectedChars > 0
                ? "일괄 수령을 완료했습니다." + message.ToString()
                : "수령할 재료가 없습니다.");
        }

        Debug.Log("일괄 수령 완료: " + collectedChars + "명");
    }
}
