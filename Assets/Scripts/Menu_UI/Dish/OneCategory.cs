using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;

//전제 : 게임 도중 카테고리가 업데이트 되지 않는다.
public class OneCategory : MonoBehaviour
{
    [SerializeField] GameObject categoryItem;
    [SerializeField] TextMeshProUGUI categoryName;
    [SerializeField] TextMeshProUGUI categoryRatio;
    
    CategoryData categoryData;

    GameObject dishes; 

    List<GameObject> itemList = new List<GameObject>();
    void Start()
    {
        dishes = GameObject.Find("dishes");
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    public void setData(CategoryData data)
    {
        Debug.Log(data.name);
        categoryName.text = data.catagoryName;
        categoryData = data;
        int gotItem = 0;
        foreach(dishData dish in data.dishes)
        {
            GameObject temp = Instantiate(categoryItem);
            temp.transform.SetParent(this.transform.Find("items"));
            temp.GetComponent<oneItem>()
                .setData(dish.item);
            if (dish.isMade)
            {
                gotItem++;
            }
            itemList.Add(temp);
        }
        
        string reward = string.Format("({0}/{1})", gotItem, data.dishes.Count);
        categoryRatio.text = reward;

    }

    public void getReward()
    {
        foreach (ItemData i in categoryData.rewards)
        {
            //아이템을 얻는 작업 수행.
        }
    }
}
