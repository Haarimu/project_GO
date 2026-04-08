using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.UIElements;

public class RecipeDetailPopup : MonoBehaviour
{
    [SerializeField] UnityEngine.UI.Image icon;
    [SerializeField] TextMeshProUGUI itemName;
    [SerializeField] TextMeshProUGUI description;
    [SerializeField] Transform ingredients;
    [SerializeField] private GameObject needed;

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

        foreach (Ingredient i in recipeData.ingredients) 
        {
            string temp = i.item.itemName + " ";
            temp += i.item.count + " / ";
            temp += i.count.ToString();

            TextMeshProUGUI newIngredients = Instantiate(needed, ingredients).GetComponent<TextMeshProUGUI>();
            newIngredients .text = temp;
            if(i.item.count < i.count)
            {
                newIngredients.color = Color.red;
            }
            else
            {
                newIngredients.color = Color.green;
            }
        }
    }

    public void closePopup()
    {
        Destroy(gameObject);
    }

}
