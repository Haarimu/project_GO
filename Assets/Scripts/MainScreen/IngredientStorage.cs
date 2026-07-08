using System;
using System.Collections;
using System.Collections.Generic;
using System.Xml.Linq;
using UnityEngine;
using static UnityEditor.Progress;

[System.Serializable]
public class IngredientNameAndAccount
{
    public string name;
    public int amount;

    public IngredientNameAndAccount(string name, int amount)  // 생성자
    {
        this.name = name;
        this.amount = amount;
    }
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

        string[] allIngredients = {"물", "우유" , "당근", "사이다", "마요네즈", "버터", "콜라", "고추장", "된장", "머스타드"
                    , "계란", "간장", "케찹", "배추", "양파", "감자", "깻잎", "콩", "브로콜리", "파프리카"
                    , "토마토", "버섯", "청경채", "샤인머스캣", "파", "고사리", "콩나물", "오이", "포도", "김"
                    , "바나나", "김치", "빵가루", "밥", "오징어", "얼음", "치즈", "딸기잼", "새우", "면"
                    , "종합베리", "고기완자", "생선", "돼지고기", "설탕", "견과류", "나초", "랍스터", "초콜릿", "쿠키"};
        
        for (int i = 0; i < allIngredients.Length; i++)  // 위 allIngredients 배열의 요소들을 IngredientList 리스트의 name으로 넣어줌
        {
            IngredientNameAndAccount e = new IngredientNameAndAccount(allIngredients[i], 0);
            IngredientList.Add(e);
        }
    } 

    public void SaveIngredientAmount(string argName, int argAmount)  // argName(재료 이름)의 개수를 argAmount만큼 증가시킴
    {
        IngredientNameAndAccount element = IngredientList.Find(x =>  x.name == argName);

        if (element == null)  // argName이 allIngredients에 없다면 새로 만들어주기
        {
            element = new IngredientNameAndAccount(argName, argAmount);
            IngredientList.Add(element);
        }

        element.amount += argAmount;

        //Debug.Log($"{argName} 누적: {element.amount}");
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
