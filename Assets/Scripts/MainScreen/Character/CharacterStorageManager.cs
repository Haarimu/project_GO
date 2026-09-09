using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.UI; // 필수: Image 컴포넌트를 사용하기 위해 추가

public class CharacterStorageManager : MonoBehaviour
{
    public List<CharacterData> ownedCharacters = new List<CharacterData>(); // 보유 캐릭터
    public GameObject slotPrefab; // 캐릭터 슬롯 프리팹
    public Transform content; // ScrollView Content

    [Header("UI Panel")]
    public GameObject storagePanel; // 스크롤 뷰가 들어있는 보관함 전체 창 패널

    void Start()
    {
        // 게임 시작 시 보관함 패널은 꺼둠
        if (storagePanel != null)
        {
            storagePanel.SetActive(false);
        }
    }

    // 1. 가챠에서 캐릭터 뽑았을 때 호출
    public void AddCharacter(CharacterData character)
    {
        // 중복 체크 (중복이 아니면 리스트 끝에 추가되어 뽑은 순서 유지!)
        if (!ownedCharacters.Contains(character))
        {
            ownedCharacters.Add(character);
        }
    }

    // 2. 메인 화면 장소를 터치했을 때 호출할 함수 (보관함 열기)
    public void OpenStorage()
    {
        if (storagePanel != null)
        {
            storagePanel.SetActive(true); // 보관함 창 켜기
            UpdateUI();                   // 켜지면서 슬롯 최신화
        }
    }

    // 3. 보관함 [X] 버튼 누를 때 호출할 함수 (보관함 닫기)
    public void CloseStorage()
    {
        if (storagePanel != null)
        {
            storagePanel.SetActive(false); // 보관함 창 끄기
        }
    }

    // UI 갱신 (슬롯 생성)
    void UpdateUI()
    {
        // 기존 슬롯 삭제
        for (int i = content.childCount - 1; i >= 0; i--)
        {
            DestroyImmediate(content.GetChild(i).gameObject);
        }

        // 새로 생성 (ownedCharacters에 저장된 '뽑은 순서대로' 생성됨)
        foreach (var character in ownedCharacters)
        {
            GameObject slot = Instantiate(slotPrefab, content);

            Image slotIcon = slot.GetComponentInChildren<Image>();
            if (slotIcon != null && character != null)
            {
                //slotIcon.sprite = character.icon;
            }
        }
    }
}