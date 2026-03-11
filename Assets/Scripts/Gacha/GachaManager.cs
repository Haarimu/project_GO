using UnityEngine;
using System.Collections.Generic;

public class GachaManager : MonoBehaviour
{
    // 스택 시스템
    int fourStarStack = 0;   // 4성 보장
    int fiveStarStack = 0;   // 5성 천장

    // 마일리지
    int mileage = 0;

    // 5성 아이템 목록
    public List<string> fiveStarItems = new List<string>()
    {
        "Dragon",
        "Phoenix",
        "Unicorn"
    };

    // 이미 얻은 5성
    HashSet<string> ownedFiveStars = new HashSet<string>();

    // 5성 컷신
    public GameObject fiveStarCutscene;

    // 실제 가챠 계산 함수

    private int DoDraw()
    {
        fourStarStack++;
        fiveStarStack++;

        int rand = Random.Range(0, 100);
        int rarity;

        // 기본 확률
        if (rand < 3)
            rarity = 5;
        else if (rand < 20)
            rarity = 4;
        else
            rarity = 3;

        // 5성 천장
        if (fiveStarStack >= 90)
            rarity = 5;

        // 4성 보장
        if (fourStarStack >= 10 && rarity < 4)
            rarity = 4;

        // 스택 초기화
        if (rarity == 5)
        {
            fiveStarStack = 0;
            fourStarStack = 0;

            HandleFiveStar();
        }
        else if (rarity == 4)
        {
            fourStarStack = 0;
        }

        return rarity;
    }

    // 5성 처리

    private void HandleFiveStar()
    {
        int index = Random.Range(0, fiveStarItems.Count);
        string item = fiveStarItems[index];

        Debug.Log("⭐⭐⭐⭐⭐ 5성 아이템 획득: " + item);

        //  중복 체크
        if (ownedFiveStars.Contains(item))
        {
            mileage++;
            Debug.Log("중복 5성 → 마일리지 +1 (현재: " + mileage + ")");
        }
        else
        {
            ownedFiveStars.Add(item);
            Debug.Log("새로운 5성 획득!");
        }
    }

    // 단챠
    public void DrawOne()
    {
        int result = DoDraw();

        Debug.Log($"[{result}성] | 4★:{fourStarStack} | 5★:{fiveStarStack}");

        // 단챠 컷신
        if (result == 5 && fiveStarCutscene != null)
            fiveStarCutscene.SetActive(true);
    }



    // 10연차

    public void DrawTen()
    {
        string resultLog = "===== 10연차 결과 =====\n";

        bool hasFiveStar = false;

        for (int i = 0; i < 10; i++)
        {
            int result = DoDraw();

            if (result == 5)
                hasFiveStar = true;

            resultLog += $"{i + 1}번째: {result}성 | 4★:{fourStarStack} | 5★:{fiveStarStack}\n";
        }

        resultLog += "====================";

        Debug.Log(resultLog);

        // 10연차 컷신 (1번만)
        if (hasFiveStar && fiveStarCutscene != null)
            fiveStarCutscene.SetActive(true);
    }
}