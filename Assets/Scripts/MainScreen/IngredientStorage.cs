using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using static UnityEditor.Progress;

[System.Serializable]
public class IngredientNameAndAccount
{
    public string name;
    public int amount;
}

public class IngredientStorage : MonoBehaviour
{
    public static IngredientStorage Instance;
    public List<IngredientNameAndAccount> IngredientList = new List<IngredientNameAndAccount>();

    private void Awake()
    {
        if (Instance == null) 
        { 
            Instance = this; 
            DontDestroyOnLoad(gameObject); 
        }
        else 
        { 
            Destroy(gameObject); 
        }
    } 

    public void SaveIngredientAmount(string argName, int argAmount)
    {
        IngredientNameAndAccount element = IngredientList.Find(x =>  x.name == argName);

        if (element == null)
        {
            element = new IngredientNameAndAccount
            {
                name = argName,
                amount = 0
            };
            IngredientList.Add(element);
        }

        element.amount += argAmount;

        Debug.Log($"{argName} ´©Àû: {element.amount}");
    }

    public List<IngredientNameAndAccount> SaveData()
    {
        return IngredientList;
    }

    public void LoadData(List<IngredientNameAndAccount> loadData)
    {
        IngredientList = loadData;
    }

    // Start is called before the first frame update
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }
}
