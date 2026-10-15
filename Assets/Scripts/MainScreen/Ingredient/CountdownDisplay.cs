using UnityEngine;
using TMPro;
using System;

public class CountdownDisplay : MonoBehaviour
{
    public enum TimeFormat { HourMinSec, Korean }

    [SerializeField] IngredientGenerator ingredientGenerator;
    [SerializeField] CharacterData characterData;
    [SerializeField] TimeFormat format = TimeFormat.HourMinSec;
    [SerializeField] int sortingOrder = 1;

    TextMeshPro text;

    void Start()
    {
        text = GetComponent<TextMeshPro>();

        // 캐릭터 스프라이트에 텍스트가 가려지지 않도록 설정
        MeshRenderer mr = GetComponent<MeshRenderer>();
        mr.sortingLayerName = "Default";  
        mr.sortingOrder = sortingOrder;           

        if (ingredientGenerator == null && characterData != null)
        {
            GameObject character = GameObject.Find(characterData.name) ?? GameObject.Find(characterData.name + "(Clone)");

            if (character != null)
            {
                ingredientGenerator = character.GetComponent<IngredientGenerator>();
            }
        }
    }

    void Update()
    {
        if (ingredientGenerator == null)
        {  
            return;
        }    

        double remaining = ingredientGenerator.GetRemainingSeconds();

        if (remaining < 0) // 저장 한도 꽉 찼을 때는 카운트다운 텍스트 숨김
        {
            text.enabled = false;
            return;
        }

        text.enabled = true;
        TimeSpan t = TimeSpan.FromSeconds(remaining);

        text.text = (format == TimeFormat.HourMinSec)
            ? string.Format("{0:D2}:{1:D2}:{2:D2}", t.Hours, t.Minutes, t.Seconds)
            : ToKoreanFormat(t);
    }

    // 남은 시간의 크기에 따라 형식을 자동 선택
    string ToKoreanFormat(TimeSpan t)
    {
        if (t.TotalHours >= 1)
        {
            return string.Format("{0:D2}시간 {1:D2}분", (int)t.TotalHours, t.Minutes);
        }

        if (t.TotalMinutes >= 1)
        {
            return string.Format("{0:D2}분 {1:D2}초", t.Minutes, t.Seconds);
        }

        return string.Format("{0:D2}초", t.Seconds);
    }
}