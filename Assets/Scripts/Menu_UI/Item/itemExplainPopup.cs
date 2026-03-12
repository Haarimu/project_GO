using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class itemExplainPopup : MonoBehaviour
{
    [SerializeField] Image icon;
    [SerializeField] TextMeshProUGUI itemName;
    [SerializeField] TextMeshProUGUI description;

    // Start is called before the first frame update
    void Start()
    {
        transform.SetParent(GameObject.Find("Canvas").transform, false);
        GetComponent<RectTransform>().anchoredPosition = Vector2.zero;
    }

    // Update is called once per frame
    
    public void setData(ItemData itemdata)
    {
        Debug.Log(itemdata.name);
        icon.sprite = itemdata.icon;
        itemName.text = itemdata.itemName;
        description.text = itemdata.description;    
    }

    public void closePopup()
    {
        Destroy(gameObject);
    }

}
