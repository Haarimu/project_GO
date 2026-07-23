using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEditor.Tilemaps;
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

    int displayCatgoryCount = 0;
    [SerializeField] GameObject popup_ui;

    List<GameObject> categoryObject = new List<GameObject>();


    //카테고리 배치 간격 설정
    float top = 30;
    float spacing = 20;

    private void OnEnable()
    {
        category_list_renewal();
    }

    private void OnDisable()
    {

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
        displayCatgoryCount = 0;

        categoryObject.Clear();

        //아이템 목록 새로 불러오기

        catagoryIndex = 0;
        if (catagories != null)
        {
            catagories.Clear();
        }

        load_category_list();

        //UI 새로 생성
        float nextTransform = top;
        while (catagoryIndex < catagories.Count)
        {
            GameObject categoryClone = Instantiate(catagoryUi, new Vector3(0, -(nextTransform + this.GetComponent<RectTransform>().sizeDelta.y / 2), 0),new Quaternion(), dishUi.transform);
            categoryObject.Add(categoryClone);
            categoryClone.GetComponent<OneCategory>().setData(catagories[catagoryIndex]);

//            categoryClone.GetComponent<RectTransform>().position = new Vector3(0, -(nextTransform + this.GetComponent<RectTransform>().sizeDelta.y / 2 ), 0);

            nextTransform = nextTransform + categoryClone.GetComponent<RectTransform>().sizeDelta.y + spacing;

            catagoryIndex++;

            
        }

        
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

    public void check_display()
    {
        displayCatgoryCount++;
        if(catagories.Count <= displayCatgoryCount)
            LayoutRebuilder.ForceRebuildLayoutImmediate(this.GetComponent<RectTransform>());
    }

    //미사용 레거시. 지워도 상관 X
    void replace_child()
    {
        float posY_control = -30;
        //category 오브젝트 목록으로 순서대로 배치...
        //중앙은 몰러... 누가 맞춰주겠지  하면 안 되고 300이고  -> anker 사용

        for (int i = 1; i < categoryObject.Count; i++)
        {
            categoryObject[0].GetComponent<RectTransform>().localPosition
                = new Vector3(0, posY_control - categoryObject[0].GetComponent<RectTransform>().sizeDelta.y / 2, 0);
            posY_control -= categoryObject[0].GetComponent<RectTransform>().sizeDelta.y + 30;
        }

        // top 20 spacing 30...
        //처음 category 위치 = top + 처음 category 크기 절반
        //category 크기의 절반 + 이전 category 위치 + 이전 category 크기 절반 + spacing

    }
}
