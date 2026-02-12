using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;

public class GetIngredient : MonoBehaviour
{
    public IngredientGenerator ingredientGenerator;

    void OnMouseDown()
    {
        //Debug.Log("재료 아이콘 믈릭");
        Get();
    }

    public void Get()
    {
        gameObject.GetComponent<Renderer>().enabled = false;
        gameObject.GetComponent<Collider2D>().enabled = false;

        ingredientGenerator.SaveAndInitAmount();
    }
    // Start is called before the first frame update
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }
}
