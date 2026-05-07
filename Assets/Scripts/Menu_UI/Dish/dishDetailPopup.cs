using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.UIElements;

public class dishDetailPopup : MonoBehaviour
{
    [SerializeField] UnityEngine.UI.Image icon;
    [SerializeField] TextMeshProUGUI itemName;
    [SerializeField] TextMeshProUGUI description;

    // Start is called before the first frame update
    void Start()
    {
        transform.SetParent(GameObject.Find("Canvas").transform, false);
        GetComponent<RectTransform>().anchoredPosition = Vector2.zero;
    }

    // Update is called once per frame
    
    public void setData(recipeData recipeData)
    {
        Debug.Log(recipeData.name);
        icon.sprite = recipeData.icon;
        itemName.text = recipeData.itemName;
        description.text = recipeData.description;

    }

    public void closePopup()
    {
        Destroy(gameObject);
    }

}
