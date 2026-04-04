using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using System;

public class IngredientGenerator : MonoBehaviour
{
    [SerializeField] CharacterData characterData;
    [SerializeField] IngredientStorage ingredientStorage;
    public int currentAmount = 0; // 생성됐으나 아직 획득하지 않은 아이템 개수


    void Start()
    {
        currentAmount = PlayerPrefs.GetInt("currentAmount" + characterData.ID);
        ingredientStorage = GameObject.Find("IngredientStorage").GetComponent<IngredientStorage>();
        CheckTimeAndUpdate();
        //StartCoroutine(IncreaseAmount());
    }

    //IEnumerator IncreaseAmount()
    //{
    //    while (true)
    //    {
    //        yield return new WaitForSeconds(characterData.defaultCooltime);

    //        if (currentAmount < characterData.defaultMaxAccount)
    //        {
    //            currentAmount++;
    //            SaveCurrentAmount(currentAmount);
    //            SavsLastIncreaseTime();
    //            //Debug.Log(characterData.characterName + "의 " + characterData.ingredientName + " 증가! 현재 " + currentAmount + "개");
    //        }
    //    }
    //}


    private void IncreaseAmount()
    {
        DateTime lastTime, nowTime;

        if (!PlayerPrefs.HasKey("lastTimeData" + characterData.ID)) // 마지막 생성 시간 데이터가 없는 경우, 데이터 만들어주기
        {
            string time = DateTime.Now.ToString();
            PlayerPrefs.SetString("lastTimeData" + characterData.ID, time);
        }
        else // 마지막 생성 시간 데이터가 존재하는 경우, 이거랑 현재 시간이랑 비교
        {
            lastTime = DateTime.Parse(PlayerPrefs.GetString("lastTimeData" + characterData.ID));
            nowTime = DateTime.Now;
            double seconds = (nowTime - lastTime).TotalSeconds;

            if (seconds >= characterData.defaultCooltime && currentAmount < characterData.defaultMaxAccount)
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
        PlayerPrefs.SetString("lastTimeData" + characterData.ID, time); // "lastTimeData" + characterData.ID 이름으로 time을 저장
        Debug.Log(characterData.ingredientName + " 마지막 생성 시간 갱신: " + time);
    }


    private void SaveCurrentAmount(int argAmount)
    {
        PlayerPrefs.SetInt("currentAmount" + characterData.ID, argAmount);
    }


    private void CheckTimeAndUpdate() // [게임 시작, 메인 스크린씬으로 전환 시 호출] 마지막으로 재료를 생성한 시간과 현재 시간의 차이만큼 재료 생성
    {
        if (!PlayerPrefs.HasKey("lastTimeData" + characterData.ID)) // 마지막 생성 시간 데이터가 없을 시 return
        {
            return;
        }

        DateTime lastTime = DateTime.Parse(PlayerPrefs.GetString("lastTimeData" + characterData.ID));
        DateTime nowTime = DateTime.Now;
        double seconds = (nowTime - lastTime).TotalSeconds;

        int updateAmount = (int)(seconds / characterData.defaultCooltime);

        if (updateAmount + currentAmount > characterData.defaultMaxAccount)
        {
            currentAmount = characterData.defaultMaxAccount;
        }
        else
        {
            currentAmount += updateAmount;
        }

        SaveCurrentAmount(currentAmount);

        Debug.Log("lastTimeData" + characterData.ID + "->" + "마지막 생성 시간: " + lastTime + ", 현재 시각: " + nowTime + ", 그동안 생성된 " + characterData.ingredientName + ": " + updateAmount + ", 현재 생성 수량: " + currentAmount);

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
