using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.UIElements;


public class DishUI : MonoBehaviour
{

    [SerializeField] GameObject dishUi;

    List<CategoryData> catagories = new List<CategoryData>();
    [SerializeField] GameObject catagoryUi;

    public dishData dummy;

    List<dishData> dishes = new List<dishData>();
    int catagoryIndex = 0;

    [SerializeField] GameObject popup_ui;

    private void OnEnable()
    {
        category_list_renewal();
    }

    private void OnDisable()
    {
        //item_list_clear();
    }


    public void hasChange()
    {
        category_list_renewal();
    }


    //item 버튼에 정보 업데이트 하는 역할.
    void category_adapter(GameObject item, int index)
    {
        if (index >= catagories.Count)
            return;
        //Debug.Log("item_adapter" + index);
        item.GetComponent<OneCategory>().setData(catagories[index]);
    }

    public void category_list_renewal()
    {
        //기존 UI clear
        GameObject temp;

        int old_list_count = dishUi.transform.childCount;

        for (int i = 0; i < old_list_count; i++)
        {
            temp = dishUi.transform.GetChild(i).gameObject;
            Destroy(temp);
        }

        //아이템 목록 새로 불러오기

        catagoryIndex = 0;
        if (catagories != null)
        {
            catagories.Clear();
        }

        load_category_list();

        //UI 새로 생성
        while (catagoryIndex < catagories.Count)
        {
            GameObject catagoryClone = Instantiate(catagoryUi,dishUi.transform);
            catagoryClone.GetComponent<OneCategory>().setData(catagories[catagoryIndex]);            
            catagoryIndex++;
        }

        LayoutRebuilder.ForceRebuildLayoutImmediate(this.GetComponent<RectTransform>());
    }

    void load_category_list()
    {

        CategoryData[] categoryDatas = Resources.LoadAll<CategoryData>("CategoryData");
        foreach (CategoryData category in categoryDatas)
        {
            catagories.Add(category);
        }
        //Debug.Log(gotItems.Count);
    }
}
