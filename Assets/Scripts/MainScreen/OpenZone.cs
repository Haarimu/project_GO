using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UIElements;

public class OpenZone : MonoBehaviour
{
    public GameObject Opening;
    public GameObject Hidding;

    void OnMouseDown()
    {
        Debug.Log("클릭한 칸 열기");

        //Hidding.GetComponent<Renderer>().enabled = false;

        //if (Hidding.GetComponent<Collider2D>() != null)
        //{
        //    Hidding.GetComponent<Collider2D>().enabled = false;
        //}


        //Opening.GetComponent<Renderer>().enabled = true;

        //if (Opening.GetComponent<Collider2D>() != null)
        //{
        //    Opening.GetComponent<Collider2D>().enabled = true;
        //}


        Hidding.SetActive(false);
        Opening.SetActive(true);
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
