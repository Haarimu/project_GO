using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UIElements;
using UnityEngine.XR;

public class OpenZone : MonoBehaviour
{
    public GameObject Opening;
    GameObject Hidding;
   
    Vector2 startPos;  // 터치 시작 위치
    float dragThreshold = 5f;  // 클릭으로 판정하지 않을 드래그 범위

    void OnMouseDown()
    {
        startPos = Input.mousePosition;
    }

    void OnMouseUp()
    {
        float distance = Vector2.Distance(startPos, Input.mousePosition);

        if (distance < dragThreshold)  // 드래그한 거리가 dragThreshold보다 작다면 클릭으로 판정
        {
            if (!EventSystem.current.IsPointerOverGameObject())
            {
                //Debug.Log("열기");

                foreach (var renderer in Hidding.GetComponentsInChildren<Renderer>())
                {
                    renderer.enabled = false;
                }
                foreach (var collider in Hidding.GetComponentsInChildren<Collider2D>())
                {
                    collider.enabled = false;
                }


                foreach (var renderer in Opening.GetComponentsInChildren<Renderer>())
                {
                    renderer.enabled = true;
                }
                foreach (var collider in Opening.GetComponentsInChildren<Collider2D>())
                {
                    collider.enabled = true;
                }
            }
        }
    }

    // Start is called before the first frame update
    void Start()
    {
        Hidding = this.transform.root.gameObject;
    }

    // Update is called once per frame
    void Update()
    {
        
    }
}
