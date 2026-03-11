using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class IngredientGenerator : MonoBehaviour
{
    [SerializeField] CharacterData characterData;
    [SerializeField] IngredientStorage ingredientStorage;

    public int currentAmount = 0;

    // Start is called before the first frame update
    void Start()
    {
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
                //Debug.Log(characterData.characterName + "의 " + characterData.ingredientName + " 증가! 현재 " + currentAmount + "개");
            }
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
