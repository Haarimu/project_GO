using UnityEngine;


public class GachaManager : MonoBehaviour
{
    int fourStarStack = 0;   // 4성 보장용
    int fiveStarStack = 0;   // 5성 천장용
    
    private int DoDraw()
    {
        fourStarStack++;
        fiveStarStack++;

        int rand = Random.Range(0, 100);
        int rarity;

        if (rand < 3)
            rarity = 5;
        else if (rand < 20)
            rarity = 4;
        else
            rarity = 3;

        if (fiveStarStack >= 90)
            rarity = 5;

        if (fourStarStack >= 10 && rarity < 4)
            rarity = 4;

        if (rarity == 5)
        {
            fiveStarStack = 0;
            fourStarStack = 0;
        }
        else if (rarity == 4)
        {
            fourStarStack = 0;
        }

        return rarity;
    }

    // ⭐ 단챠
    public void DrawOne()
    {
        int result = DoDraw();

        Debug.Log($"[{result}성] | 4★:{fourStarStack} | 5★:{fiveStarStack}");
    }


    // ⭐ 10연차
    public void DrawTen()
    {
        string resultLog = "===== 10연차 결과 =====\n";

        for (int i = 0; i < 10; i++)
        {
            int result = DoDraw();

            resultLog += $"{i + 1}번째: {result}성 " +
                        $"| 4★:{fourStarStack} | 5★:{fiveStarStack}\n";
        }

        resultLog += "====================";

        Debug.Log(resultLog);
    }


}
