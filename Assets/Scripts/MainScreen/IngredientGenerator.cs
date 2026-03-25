using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using System;

public class IngredientGenerator : MonoBehaviour
{
    [SerializeField] CharacterData characterData;
    [SerializeField] IngredientStorage ingredientStorage;
    public int currentAmount = 0;

    // Start is called before the first frame update
    void Start()
    {
        CheckTimeAndUpdate();
        StartCoroutine(IncreaseAmount());
        ingredientStorage = GameObject.Find("IngredientStorage").GetComponent<IngredientStorage>();
    }

    IEnumerator IncreaseAmount()
    {
        while (true)
        {
            yield return new WaitForSeconds(characterData.defaultCooltime);

            if (currentAmount < characterData.defaultMaxAccount)
            {
                currentAmount++;
                SavsLastIncreaseTime();
                //Debug.Log(characterData.characterName + "의 " + characterData.ingredientName + " 증가! 현재 " + currentAmount + "개");
            }
        }
    }

    // 게임 플레이 중 마지막으로 재료를 생성한 시간을 저장
    private void SavsLastIncreaseTime()
    {
        string time = DateTime.Now.ToString();
        PlayerPrefs.SetString("lastTimeData" + characterData.ID, time);
    }

    // 마지막으로 재료를 생성한 시간과 현재 시간의 차이만큼 재료 생성
    private void CheckTimeAndUpdate()
    {
        if (!PlayerPrefs.HasKey("lastTimeData" + characterData.ID))
        {
            return;
        }

        DateTime lastTime = DateTime.Parse(PlayerPrefs.GetString("lastTimeData" + characterData.ID));
        DateTime nowTime = DateTime.Now;
        double seconds = (nowTime - lastTime).TotalSeconds;

        if (seconds >= characterData.defaultCooltime)
        {
            int updateAmount = (int)(seconds / characterData.defaultCooltime);

            if (updateAmount + currentAmount > characterData.defaultMaxAccount)
            {
                currentAmount = characterData.defaultMaxAccount;
            } else
            {
                currentAmount += updateAmount;
            }

            Debug.Log("lastTimeData" + characterData.ID + "->" + "마지막 생성 시간: " + lastTime + ", 현재 시각: " + nowTime + ", 그동안 생성된 " + characterData.ingredientName + ": " + updateAmount + ", 현재 수량: " + currentAmount);
        }
    }

    // 획득한 재료 저장하고 현재 생성 개수 0으로 초기화
    public void SaveAndInitAmount()
    {
        Debug.Log(characterData.ingredientName + " " + currentAmount + "개 획득!");
        
        // 데이터 저장소에 currentAmount값 옮기기
        ingredientStorage.SaveIngredientAmount(characterData.ingredientName, currentAmount);
        currentAmount = 0;
    }

    // Update is called once per frame
    void Update()
    {
        
    }
}
