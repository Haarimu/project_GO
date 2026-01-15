using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;

public class GetIngredient : MonoBehaviour
{
    public IngredientGenerator ingredientGenerator;

    void OnMouseDown()
    {
        Debug.Log("재료 아이콘 믈릭");
        ingredientGenerator.SaveAndInitAmount();
        //gameObject.SetActive(false);
        gameObject.GetComponent<Renderer>().enabled = false;
        gameObject.GetComponent<Collider2D>().enabled = false;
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
