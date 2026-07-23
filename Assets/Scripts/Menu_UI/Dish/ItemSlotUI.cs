using UnityEngine;
using UnityEngine.UI;

public class ItemSlotUI : MonoBehaviour
{
    [SerializeField] private Image iconImage;
    private Button button;
    private dishData itemData;

    private void Awake()
    {
        button = GetComponent<Button>();
        button.onClick.AddListener(OnSlotClicked);
    }

    // 생성 직후 매니저에 의해 호출되어 데이터를 주입받음
    public void Setup(dishData data)
    {
        itemData = data;
        iconImage.sprite = data.item.icon;

        // 잠금 해제 여부에 따른 시각적 처리
        if (data.isMade)
        {
            iconImage.color = Color.white;
        }
        else
        {
            // 미획득 상태면 어둡거나 회색조로 변경
            iconImage.color = new Color(0.3f, 0.3f, 0.3f, 1f);
        }
    }
    private void OnSlotClicked()
    {
        // 클릭 시 매니저에게 자신이 가진 데이터를 전달하여 좌측 패널을 갱신하게 함
        //CollectionUIManager.Instance.SelectGridItem(itemData);
    }
}