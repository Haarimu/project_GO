using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.XR;

public class IngredientAlarm : MonoBehaviour
{
    [SerializeField] CharacterData characterData;
    [SerializeField] IngredientGenerator ingredientGenerator;
    public GameObject alarmIcon;

    // Start is called before the first frame update
    void Start()
    {
        alarmIcon.SetActive(true);
        GameObject character = GameObject.Find(characterData.name) ?? GameObject.Find(characterData.name + "(Clone)");
        ingredientGenerator = character.GetComponent<IngredientGenerator>();
    }

    // Update is called once per frame
    void Update()
    {
        if (ingredientGenerator.currentAmount > 0 && gameObject.GetComponent<Renderer>().enabled)
        {
            alarmIcon.GetComponent<Renderer>().enabled = true;
        }
        else
        {
            alarmIcon.GetComponent<Renderer>().enabled = false;
        }
    }
}
