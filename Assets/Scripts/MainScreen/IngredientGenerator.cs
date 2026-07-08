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
    string lastTimeData, currentAmountData; // 각 아이템의 마지막 생성 시간, currentAmount를 저장하는 PlayerPrefs 데이터의 이름

    float effectiveCooltime; // 태그 일치 시 defaultCooltime * 0.9, 아니면 defaultCooltime

    void Start()
    {
        lastTimeData = "lastTimeData" + characterData.ID;
        currentAmountData = "currentAmount" + characterData.ID;
        currentAmount = PlayerPrefs.GetInt(currentAmountData);
        ingredientStorage = GameObject.Find("IngredientStorage").GetComponent<IngredientStorage>();
        RecalculateEffectiveCooltime();
        CheckTimeAndUpdate();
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

            if (seconds >= effectiveCooltime && currentAmount < characterData.defaultMaxAccount)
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

        if (updateAmount + currentAmount > characterData.defaultMaxAccount) // 생성된 아이템 수가 최대 저장 개수이상이라면 초과하지 않도록
        {
            currentAmount = characterData.defaultMaxAccount;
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

        if (currentAmount == characterData.defaultMaxAccount)
        {
            SavsLastIncreaseTime();
        }

        // 데이터 저장소에 currentAmount값 옮기기
        ingredientStorage.SaveIngredientAmount(characterData.ingredientName, currentAmount);
        currentAmount = 0;
        SaveCurrentAmount(currentAmount);
    }


    void Update()
    {
        IncreaseAmount();
    }
}
