using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Recipes : MonoBehaviour
{
    [SerializeField] GameObject recipe_ui;
    [SerializeField] GameObject line;

    List<GameObject> lines = new List<GameObject>();


    public recipeData dummy;
    
    List<recipeData> recipes = new List<recipeData>();
    int recipesIndex = 0;

    [SerializeField] GameObject popup_ui;

    //bool itemHasChage = false;


    private void OnEnable()
    {
        recipe_list_renewal();
    }

    private void OnDisable()
    {
        //item_list_clear();
    }


    public void hasChange()
    {
        recipe_list_renewal();
    }

    void create_line()
    {
        Debug.Log("create_line");
        GameObject line_buffer;

        line_buffer = Instantiate(line) as GameObject;
        line_buffer.transform.SetParent(recipe_ui.transform, false);
        lines.Add(line_buffer);

        foreach (Transform child in line_buffer.transform)
        {
            if (recipesIndex < recipes.Count)
                Debug.Log("설정 중..");
            recipe_adapter(child.gameObject, recipesIndex++);
        }
    }

    //item 버튼에 정보 업데이트 하는 역할.
    void recipe_adapter(GameObject item, int index)
    {
        if (index >= recipes.Count)
            return;
        //Debug.Log("item_adapter" + index);
        item.GetComponent<oneRecipe>().setData(recipes[index]);
    }

    public void recipe_list_renewal()
    {
        //기존 UI clear
        GameObject temp;

        int old_list_count = recipe_ui.transform.childCount;

        for (int i = 0; i < old_list_count; i++)
        {
            temp = recipe_ui.transform.GetChild(i).gameObject;
            Destroy(temp);
        }

        //아이템 목록 새로 불러오기

        recipesIndex = 0;
        if (recipes != null)
        {
            recipes.Clear();
        }

        load_recipe_list();

        //UI 새로 생성
        while (recipesIndex < recipes.Count)
        {
            create_line();
        }
    }

    void load_recipe_list()
    {

        recipeData[] recipeDatas = Resources.LoadAll<recipeData>("RecipeData");
        foreach (recipeData recipe in recipeDatas)
        {
            recipes.Add(recipe);
        }
        //Debug.Log(gotItems.Count);
    }


}
