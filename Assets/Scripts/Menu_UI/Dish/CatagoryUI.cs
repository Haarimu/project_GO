using UnityEngine;
using TMPro; // TextMeshPro를 사용할 경우

public class CategoryUI : MonoBehaviour
{
    [SerializeField] private TextMeshProUGUI categoryNameText;
    [SerializeField] private TextMeshProUGUI progressText;
    [SerializeField] private Transform gridContainer; // 이 아래로 아이템 슬롯들이 생성됨

    public Transform GridContainer => gridContainer;

    public void SetupCategory(string name, int unlockedCount, int totalCount)
    {
        categoryNameText.text = name;
        progressText.text = $"달성률 표시, ({unlockedCount}/{totalCount}) 보상 보기";
    }
}