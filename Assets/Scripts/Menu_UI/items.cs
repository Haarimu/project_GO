using Microsoft.Unity.VisualStudio.Editor;
using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class items : MonoBehaviour
{

    [SerializeField] GameObject item_ui;
    public GameObject line;
    public GameObject item_button;

    List<GameObject> lines = new List<GameObject>();
    GameObject line_buffer;
    GameObject item_buffer;


    public ItemData dummy;
    List<ItemData> itemDatas = new List<ItemData>();
    int item_index = 0;

    //bool itemHasChage = false;
    
    void Start()
    {

        line_buffer = Instantiate(line) as GameObject;
        line_buffer.transform.SetParent(item_ui.transform, false);
        lines.Add(line_buffer);
        Debug.Log(line.transform.ToString());


        foreach(Transform child in line_buffer.transform)
        {
            if(item_index < itemDatas.Count)
                item_adapter(child.gameObject, item_index++);
        }

        item_list_renewal();
    }

    //item 버튼에 정보 업데이트 하는 역할.
    void item_adapter(GameObject item, int index)
    {
        GameObject temp;
        
        temp = item.transform.GetChild(0).gameObject;
        temp.SetActive(true);
        temp.GetComponent<UnityEngine.UI.Image>().sprite = dummy.icon;

        temp = item.transform.GetChild(1).gameObject;
        temp.SetActive(true);

        temp = item.transform.GetChild(2).gameObject;
        temp.SetActive(true);
        temp.GetComponent<TextMeshProUGUI>().text = dummy.count.ToString();

        //item onclick 추가. 
    }

    public void item_list_renewal()
    {
        //기존 UI clear
        GameObject temp;

        int old_list_count = item_ui.transform.childCount;
        
        for (int i = 0; i < old_list_count; i++)
        {
            temp = item_ui.transform.GetChild(0).gameObject;
        }

        //아이템 목록 새로 불러오기
        
        
        //UI 새로 생성
    }

}