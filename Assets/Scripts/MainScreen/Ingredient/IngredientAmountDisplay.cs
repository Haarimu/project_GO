using UnityEngine;
using TMPro;

public class IngredientAmountDisplay : MonoBehaviour
{
    [SerializeField] IngredientGenerator ingredientGenerator;
    TextMeshPro text;

    void Start()
    {
        text = GetComponent<TextMeshPro>();

        // 아이템 스프라이트에 텍스트가 가려지지 않도록 설정
        MeshRenderer mr = GetComponent<MeshRenderer>();
        mr.sortingLayerName = "Default";  
        mr.sortingOrder = 2;         
    }

    void Update()
    {
        int amount = ingredientGenerator.currentAmount;

        // 생성된 아이템이 0개이면 아이콘 자체가 안 보이므로 숫자도 숨김
        text.enabled = amount > 0;
        text.text = amount.ToString();
    }
}