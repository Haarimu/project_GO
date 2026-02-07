using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;

public class CloseZone : MonoBehaviour
{
    public GameObject Closing;
    public GameObject Back;

    void OnMouseDown()
    {
        if (!EventSystem.current.IsPointerOverGameObject())
        {
            //Debug.Log("´Ý±â");

            foreach (var renderer in Closing.GetComponentsInChildren<Renderer>())
            {
                renderer.enabled = false;
            }
            foreach (var collider in Closing.GetComponentsInChildren<Collider2D>())
            {
                collider.enabled = false;
            }


            foreach (var renderer in Back.GetComponentsInChildren<Renderer>())
            {
                renderer.enabled = true;
            }
            foreach (var collider in Back.GetComponentsInChildren<Collider2D>())
            {
                collider.enabled = true;
            }
        }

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
