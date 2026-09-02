using UnityEngine;

public static class MileageManager
{
    private const string MILEAGE_KEY = "UserMileage";

    // 현재 마일리지 가져오기
    public static int GetMileage()
    {
        return PlayerPrefs.GetInt(MILEAGE_KEY, 0); // 기본값 0
    }

    // 마일리지 추가 (가챠 뽑을 때 사용)
    public static void AddMileage(int amount)
    {
        int current = GetMileage();
        current += amount;
        PlayerPrefs.SetInt(MILEAGE_KEY, current);
        PlayerPrefs.Save();
    }

    // 마일리지 사용 (상점에서 구매할 때 사용)
    public static bool ConsumeMileage(int price)
    {
        int current = GetMileage();
        
        // 잔액 부족 시 구매 실패
        if (current < price)
        {
            Debug.Log("마일리지가 부족합니다!");
            return false;
        }

        current -= price;
        PlayerPrefs.SetInt(MILEAGE_KEY, current);
        PlayerPrefs.Save();
        return true; // 구매 성공
    }
}