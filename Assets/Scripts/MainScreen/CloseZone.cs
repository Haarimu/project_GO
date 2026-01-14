using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class CloseZone : MonoBehaviour
{
    public GameObject Closing;
    public GameObject Back;

    void OnMouseDown()
    {
        Debug.Log("닫고 이전으로 돌아가기");

        //Back.GetComponent<Renderer>().enabled = true;
        //Back.GetComponent<Collider2D>().enabled = true;

        //Closing.GetComponent<Renderer>().enabled = false;
        //Closing.GetComponent<Collider2D>().enabled = false;


        Back.SetActive(true);
        Closing.SetActive(false);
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
