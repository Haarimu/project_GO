using Microsoft.Unity.VisualStudio.Editor;
using System;
using System.Collections;
using System.Collections.Generic;
using System.IO;
using TMPro;
using UnityEditor.VersionControl;
using UnityEngine;
using UnityEngine.UI;

public class items : MonoBehaviour
{

    [SerializeField] GameObject item_ui;
    public GameObject line;

    List<GameObject> lines = new List<GameObject>();


    public ItemData dummy;
    ItemData[] loadedItems;
    List<ItemData> gotItems = new List<ItemData>();
    int item_index = 0;

    [SerializeField] GameObject popup_ui;

    //bool itemHasChage = false;
    

    private void OnEnable()
    {
        item_list_renewal();
    }

    private void OnDisable()
    {
        //item_list_clear();
    }


    public void hasChange()
    {
        item_list_renewal();
    }

    void create_line()
    {
        Debug.Log("create_line");
        GameObject line_buffer;

        line_buffer = Instantiate(line) as GameObject;
        line_buffer.transform.SetParent(item_ui.transform, false);
        lines.Add(line_buffer);

        foreach (Transform child in line_buffer.transform)
        {
            if (item_index < gotItems.Count)
                Debug.Log("설정 중..");
            item_adapter(child.gameObject, item_index++);
        }
    }

    //item 버튼에 정보 업데이트 하는 역할.
    void item_adapter(GameObject item, int index)
    {
        if (index >= gotItems.Count)
            return;
        //Debug.Log("item_adapter" + index);
        item.GetComponent<oneItem>().setData(gotItems[index]);
    }

    public void item_list_renewal()
    {
        //기존 UI clear
        GameObject temp;

        int old_list_count = item_ui.transform.childCount;
        
        for (int i = 0; i < old_list_count; i++)
        {
            temp = item_ui.transform.GetChild(i).gameObject;
            Destroy(temp);
        }

        //아이템 목록 새로 불러오기

        item_index = 0;
        if(gotItems != null)
        {
            gotItems.Clear();
        }

        load_item_list();

        //UI 새로 생성
        while (item_index < gotItems.Count) {
            create_line();
        }
    }

    void load_item_list()
    {

        loadedItems = Resources.LoadAll<ItemData>("ItemData");
        foreach (ItemData item in loadedItems)
        {
            if(item.count != 0)
            {
                gotItems.Add(item);
                //Debug.Log(item.name);
            }
        }
        //Debug.Log(gotItems.Count);
    }

    
}