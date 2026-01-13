using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class IngredientGenerator : MonoBehaviour
{
    [SerializeField] CharacterData characterData;
    
    int currentAmount = 0;

    // Start is called before the first frame update
    void Start()
    {
        StartCoroutine(IncreaseAmount());
    }

    IEnumerator IncreaseAmount()
    {
        while (true)
        {
            yield return new WaitForSeconds(characterData.defaultInterval);

            if (currentAmount < characterData.defaultMaxAccount)
            {
                currentAmount++;
                Debug.Log(characterData.characterName + "의 " + characterData.ingredientName + " 증가! 현재 " + currentAmount + "개");
            }
        }
    }

    // Update is called once per frame
    void Update()
    {
        
    }
}
