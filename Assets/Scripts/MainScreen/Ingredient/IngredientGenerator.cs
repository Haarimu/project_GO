using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using System;
using UnityEditor.U2D.Animation;
using System.Collections.Specialized;

public class IngredientGenerator : MonoBehaviour
{
    [SerializeField] CharacterData characterData;
    [SerializeField] IngredientStorage ingredientStorage;
    public int currentAmount = 0; // 생성됐으나 아직 획득하지 않은 아이템 개수
    string lastTimeData, currentAmountData, levelData; // 각 아이템의 마지막 생성 시간, currentAmount, 캐릭터 레벨을 저장하는 PlayerPrefs 데이터의 이름

    float effectiveCooltime; // 태그 일치 시 defaultCooltime * 0.9, 아니면 defaultCooltime

    // 캐릭터 레벨(1~10)에 따른 아이템 생성 한도
    static readonly int[] maxAccountByLevel = { 5, 6, 7, 8, 9, 10, 11, 12, 13, 15 };
    public int currentLevel = 1; // 현재 캐릭터 레벨(1~10)

    // 이 캐릭터가 생성하는 재료의 한글 이름(외부 표시용). characterData가 private이라 프로퍼티로 노출한다.
    public string IngredientName => characterData != null ? characterData.ingredientName : "";

    void Start()
    {
        lastTimeData = "lastTimeData" + characterData.ID;
        currentAmountData = "currentAmount" + characterData.ID;
        levelData = "level" + characterData.ID;
        currentAmount = PlayerPrefs.GetInt(currentAmountData);
        currentLevel = PlayerPrefs.GetInt(levelData, 1); // 저장된 레벨이 없으면 기본 1레벨
        ingredientStorage = GameObject.Find("IngredientStorage").GetComponent<IngredientStorage>();
        RecalculateEffectiveCooltime();
        CheckTimeAndUpdate();
    }

    // 현재 레벨에 해당하는 아이템 생성 한도 반환
    // 레벨업은 다른 인스턴스(임시 버튼이 참조하는 오브젝트)에서 일어날 수 있으므로,
    // 캐싱된 필드 대신 PlayerPrefs(캐릭터 ID 기준)에서 항상 최신 레벨을 읽는다.
    public int GetCurrentMaxAccount()
    {
        currentLevel = PlayerPrefs.GetInt(levelData, 1);
        int index = Mathf.Clamp(currentLevel, 1, maxAccountByLevel.Length) - 1;
        return maxAccountByLevel[index];
    }

    // 임시 레벨업 버튼에서 호출. 최고 레벨(10) 미만일 때 레벨 1 증가 후 저장
    public void LevelUp()
    {
        currentLevel = PlayerPrefs.GetInt(levelData, 1); // 최신 레벨을 먼저 읽어와 어긋남 방지

        if (currentLevel >= maxAccountByLevel.Length)
        {
            Debug.Log(characterData.characterName + " 이(가) 이미 최고 레벨(" + maxAccountByLevel.Length + ")입니다.");
            return;
        }

        currentLevel++;
        PlayerPrefs.SetInt(levelData, currentLevel);
        Debug.Log(characterData.characterName + " 레벨업! 현재 Lv." + currentLevel + ", 아이템 생성 한도 " + GetCurrentMaxAccount() + "개");
    }

    // 배치된 칸(Zone)의 태그와 캐릭터 태그가 일치하면 재료 생성 쿨타임 10% 단축
    void RecalculateEffectiveCooltime()
    {
        FridgeZoneTag zone = transform.parent != null ? transform.parent.GetComponent<FridgeZoneTag>() : null;
        bool matched = zone != null
                       && zone.zoneTag != FridgeTagType.None
                       && zone.zoneTag == characterData.characterTag;
        effectiveCooltime = matched ? characterData.defaultCooltime * 0.9f
                                    : characterData.defaultCooltime;
    }


    private void IncreaseAmount() // 쿨타임마다 아이템을 1개씩 증가
    {
        DateTime lastTime, nowTime;

        if (!PlayerPrefs.HasKey(lastTimeData)) // 마지막 생성 시간 데이터가 없는 경우, 데이터 만들어주기
        {
            string time = DateTime.Now.ToString();
            PlayerPrefs.SetString(lastTimeData, time);
        }
        else // 마지막 생성 시간 데이터가 존재하는 경우, 데이터와 현재 시간 비교하여 쿨타임 처리
        {
            lastTime = DateTime.Parse(PlayerPrefs.GetString(lastTimeData));
            nowTime = DateTime.Now;
            double seconds = (nowTime - lastTime).TotalSeconds;

            if (seconds >= effectiveCooltime && currentAmount < GetCurrentMaxAccount())
            {
                currentAmount++;
                SaveCurrentAmount(currentAmount);
                SavsLastIncreaseTime();
                Debug.Log(characterData.characterName + "의 " + characterData.ingredientName + " 증가! 현재 " + currentAmount + "개");
            }
        }

    }


    private void SavsLastIncreaseTime() // 게임 플레이 중 마지막으로 재료를 생성한 시간을 저장
    {
        string time = DateTime.Now.ToString(); // 메서드 호출 시간을 time에 저장
        PlayerPrefs.SetString(lastTimeData, time); // "lastTimeData" + characterData.ID 이름으로 time을 저장
        Debug.Log(characterData.ingredientName + " 마지막 생성 시간 갱신: " + time);
    }


    private void SaveCurrentAmount(int argAmount) // 게임을 종료하고 재시작했을 때 currentAmount 값을 유지하기위함
    {
        PlayerPrefs.SetInt(currentAmountData, argAmount);
    }


    private void CheckTimeAndUpdate() // [게임 시작, 메인 스크린씬으로 전환 시 호출] 마지막으로 재료를 생성한 시간과 현재 시간의 차이만큼 오프라인 상태동안 생성되었을 아이템 개수 계산
    {
        if (!PlayerPrefs.HasKey(lastTimeData)) // 마지막 생성 시간 데이터가 없을 시 동작X
        {
            return;
        }

        DateTime lastTime = DateTime.Parse(PlayerPrefs.GetString(lastTimeData));
        DateTime nowTime = DateTime.Now;
        double seconds = (nowTime - lastTime).TotalSeconds; // 마지막으로 재료를 생성한 시간과 현재 시간의 차이 
        int updateAmount = (int)(seconds / effectiveCooltime); // 오프라인 상태동안 생성된 아이템 개수

        if (updateAmount + currentAmount > GetCurrentMaxAccount()) // 생성된 아이템 수가 최대 저장 개수이상이라면 초과하지 않도록
        {
            currentAmount = GetCurrentMaxAccount();
        }
        else
        {
            currentAmount += updateAmount;
        }

        SaveCurrentAmount(currentAmount);
        DateTime newLastTime = lastTime.AddSeconds(updateAmount * effectiveCooltime);
        PlayerPrefs.SetString(lastTimeData, newLastTime.ToString());

        Debug.Log(lastTimeData + "->" + "마지막 생성 시간: " + lastTime + ", 현재 시각: " + nowTime + ", 그동안 생성된 " + characterData.ingredientName + ": " + updateAmount + ", 현재 생성 수량: " + currentAmount);
    }


    public void SaveAndInitAmount() // 획득한 재료 저장하고 현재 생성 개수 0으로 초기화
    {
        Debug.Log(characterData.ingredientName + " " + currentAmount + "개 획득!");

        if (currentAmount == GetCurrentMaxAccount())
        {
            SavsLastIncreaseTime();
        }

        // 데이터 저장소에 currentAmount값 옮기기
        ingredientStorage.SaveIngredientAmount(characterData.ingredientName, currentAmount);
        currentAmount = 0;
        SaveCurrentAmount(currentAmount);
    }

    // 다음 아이템 생성까지 남은 시간(초) 반환
    public double GetRemainingSeconds()
    {
        // 이미 최대치면 더 안 생성되므로 카운트다운 없음
        if (currentAmount >= GetCurrentMaxAccount())
            return -1;

        // 아이템이 생성된 적이 없으면 쿨타임 반환
        if (!PlayerPrefs.HasKey(lastTimeData))
            return effectiveCooltime;

        DateTime lastTime = DateTime.Parse(PlayerPrefs.GetString(lastTimeData));
        double elapsed = (DateTime.Now - lastTime).TotalSeconds;  // 마지막 아이템 생성 후 경과 시간
        double remaining = effectiveCooltime - elapsed;  // 다음 아이템 생성까지 남은 시간
        return remaining < 0 ? 0 : remaining;
    }


    void Update()
    {
        IncreaseAmount();
    }
}
