using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.UIElements;

public class characterDetailPopup: MonoBehaviour
{
    [SerializeField] UnityEngine.UI.Image characterSprite;
    [SerializeField] TextMeshProUGUI characterName;
    [SerializeField] TextMeshProUGUI itemName;
    [SerializeField] TextMeshProUGUI itemTime;
    [SerializeField] TextMeshProUGUI description;
    [SerializeField] UnityEngine.UI.Image characterRelationshipMap;

    // Start is called before the first frame update
    void Start()
    {
        transform.SetParent(GameObject.Find("Canvas").transform, false);
        GetComponent<RectTransform>().anchoredPosition = Vector2.zero;
    }

    // Update is called once per frame
    
    public void setData(CharacterData data)
    {
        //characterSprite.sprite = data.sprite;
        characterName.text = data.name;
        itemName.text = data.ingredientName;
        //description.text = data.description;
        //characterRelationshipMap.sprite = data.characterRelationshipMap
    }

    public void closePopup()
    {
        Destroy(gameObject);
    }

}
