using UnityEngine;
using TMPro;
using System;

public class CountdownDisplay : MonoBehaviour
{
    [SerializeField] IngredientGenerator ingredientGenerator;
    TextMeshPro text;

    void Start()
    {
        text = GetComponent<TextMeshPro>();

        // 캐릭터 스프라이트에 텍스트가 가려지지 않도록 설정
        MeshRenderer mr = GetComponent<MeshRenderer>();
        mr.sortingLayerName = "Default";  
        mr.sortingOrder = 2;             // 캐릭터 레이어 값과 같거나 높은 값으로 지정
    }

    void Update()
    {
        double remaining = ingredientGenerator.GetRemainingSeconds();

        if (remaining < 0) // 저장 한도 꽉 찼을 때는 카운트다운 텍스트 숨김
        {
            text.enabled = false;
            return;
        }

        text.enabled = true;
        TimeSpan t = TimeSpan.FromSeconds(remaining);
        text.text = string.Format("{0:D2}:{1:D2}:{2:D2}",
                                   t.Hours, t.Minutes, t.Seconds);
    }
}