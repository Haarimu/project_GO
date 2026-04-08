using System.Collections;
using System.Collections.Generic;
using TMPro;
using Unity.VisualScripting;
using UnityEditor;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.UIElements;

public class oneRecipe: MonoBehaviour
{
    recipeData itemdata;

    [SerializeField] UnityEngine.UI.Image icon;
    [SerializeField] UnityEngine.UI.Image count_background;
    [SerializeField] UnityEngine.UI.Image background;
    [SerializeField] UnityEngine.UI.Button button;

    [SerializeField] GameObject popup;

    private void Start()
    {
        
    }

    public void setData(recipeData data)
    {
        Debug.Log(data.name);
        
        icon.sprite = data.icon;
        button.onClick.RemoveAllListeners();
        button.onClick.AddListener(() => popup_show(data));
            
        if (!itemdata)
        {
            icon.color = Color.white;
            count_background.color = new Color32(111, 132, 255, 255);
        }
        if (check_makeable(data)) 
        {
            count_background.color = Color.green;
        }
        else
        {
            count_background.color = Color.white;
        }

            itemdata = data;
    }

    void setUIs()
    {
        
    }
    private bool check_makeable(recipeData recipe)
    {
        foreach(Ingredient i in recipe.ingredients)
        {
            if(i.item.count == 0)
            {
                return false;
            }
        }
        return true;
    }

    public void clearData()
    {
        icon.sprite = null;
        count_background.color = Color.clear;
    }

    void popup_show(recipeData itemData)
    {
        GameObject newPopup = Instantiate(popup);
        newPopup.GetComponent<RecipeDetailPopup>().setData(itemData);
    }
}
