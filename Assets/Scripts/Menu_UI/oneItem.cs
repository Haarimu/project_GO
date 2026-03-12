using System.Collections;
using System.Collections.Generic;
using TMPro;
using Unity.VisualScripting;
using UnityEditor;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.UIElements;

public class oneItem : MonoBehaviour
{
    ItemData itemdata;

    [SerializeField] UnityEngine.UI.Image icon;
    [SerializeField] TextMeshProUGUI count;
    [SerializeField] UnityEngine.UI.Image count_backgound;
    [SerializeField] UnityEngine.UI.Button button;

    [SerializeField] GameObject popup;

    private void Start()
    {
        
    }

    public void setData(ItemData data)
    {
        //Debug.Log(data.name);

        count.text = data.count.ToString();        
        icon.sprite = data.icon;
        button.onClick.RemoveAllListeners();
        button.onClick.AddListener(() => popup_show(data));
            
        if (!itemdata)
        {
            icon.color = Color.white;
            count.color = Color.white;
            count_backgound.color = new Color32(111, 132, 255, 255);
        }
        
        itemdata = data;
    }

    void setUIs()
    {
        
    }

    public void clearData()
    {
        icon.sprite = null;
        count.text = null;
        count_backgound.color = Color.clear;
    }

    void popup_show(ItemData itemData)
    {
        GameObject newPopup = Instantiate(popup);
        newPopup.GetComponent<itemExplainPopup>().setData(itemData);
    }
}
