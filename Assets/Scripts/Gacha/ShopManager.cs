using UnityEngine;
using TMPro; // TextMeshPro 사용

public class ShopManager : MonoBehaviour
{
    [Header("UI 연결")]
    public TMP_Text mileageText; // 마일리지 표시 텍스트

    [Header("재화 설정")]
    public int currentMileage = 1000; // 보유 중인 마일리지 (기본값)

    void Start()
    {
        UpdateMileageUI(); // 게임 시작 시 UI 초기화
    }

    // 마일리지 차감 함수 (버튼에 연결할 용도)
    public void BuyItem(int price)
    {
        // 마일리지가 부족한 경우
        if (currentMileage < price)
        {
            Debug.Log("마일리지가 부족합니다!");
            return;
        }

        // 마일리지 차감 후 UI 업데이트
        currentMileage -= price;
        UpdateMileageUI();
        Debug.Log($"{price} 마일리지를 사용했습니다. 남은 마일리지: {currentMileage}");
    }

    // 마일리지 UI 갱신 함수
    void UpdateMileageUI()
    {
        if (mileageText != null)
        {
            // 천 단위 쉼표 표시 (예: 1,000 M)
            mileageText.text = $"마일리지: {currentMileage:N0} M";
        }
    }
}