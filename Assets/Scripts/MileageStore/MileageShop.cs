using UnityEngine;
using TMPro;
using UnityEngine.SceneManagement;

public class MileageShop : MonoBehaviour
{
    [Header("UI 연결")]
    public TMP_Text mileageText; // 상점 화면의 마일리지 텍스트

    private int mileage = 0;

    void Start()
    {
        // GachaManager에서 저장한 "Mileage" 키 값 그대로 읽어오기
        UpdateShopMileageUI();
    }

    // 마일리지 UI 갱신 함수
    public void UpdateShopMileageUI()
    {
        mileage = PlayerPrefs.GetInt("Mileage", 0);

        if (mileageText != null)
        {
            mileageText.text = "Mileage : " + mileage;
        }
    }

    // [버튼 연동용] 아이템 구매 함수
    // 버튼의 OnClick 이벤트 매개변수로 가격(price)을 넘겨받습니다.
    public void BuyItem(int price)
    {
        mileage = PlayerPrefs.GetInt("Mileage", 0);

        // 잔액 부족 체크
        if (mileage < price)
        {
            Debug.Log("마일리지가 부족합니다!");
            return;
        }

        // 마일리지 차감 및 저장
        mileage -= price;
        PlayerPrefs.SetInt("Mileage", mileage);
        PlayerPrefs.Save();

        Debug.Log($"구매 성공! {price} 마일리지 차감. 남은 마일리지: {mileage}");

        // TODO: 여기에 아이템 지급 처리 (예: 티켓 지급 등)
        // 예시: 티켓을 사는 상품일 경우
        // int currentTicket = PlayerPrefs.GetInt("Ticket", 100);
        // PlayerPrefs.SetInt("Ticket", currentTicket + 1);
        // PlayerPrefs.Save();

        // UI 갱신
        UpdateShopMileageUI();
    }

    // [버튼 연동용] 가챠 씬으로 돌아가기 버튼
    public void GoToGachaScene()
    {
        // 가챠 씬 이름이 다른 경우 ("GachaScene" 등) 해당 이름으로 변경하세요.
        SceneManager.LoadScene("GachaScene"); 
    }
}