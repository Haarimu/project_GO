using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.EventSystems;

public class CloseZone : MonoBehaviour
{
    GameObject Back;
    GameObject[] Zones;

    //GameObject rootObject = this.transform.root.gameObject;

    void OnMouseUp()
    {
        if (!EventSystem.current.IsPointerOverGameObject())
        {
            //Debug.Log("´Ý±â");

            foreach (var renderer in Back.GetComponentsInChildren<Renderer>())
            {
                renderer.enabled = true;
            }
            foreach (var collider in Back.GetComponentsInChildren<Collider2D>())
            {
                collider.enabled = true;
            }

            foreach (var zone in Zones)
            {

                foreach (var renderer in zone.GetComponentsInChildren<Renderer>())
                {
                    renderer.enabled = false;
                }

                foreach (var collider in zone.GetComponentsInChildren<Collider2D>())
                {
                    collider.enabled = false;
                }
            }

        }

    }

    // Start is called before the first frame update
    void Start()
    {
        Back = this.transform.root.gameObject;
        Zones = this.transform.root.gameObject.GetComponent<InitialSetting>().Zones;
    }

    // Update is called once per frame
    void Update()
    {
        
    }
}
