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
