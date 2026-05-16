using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class FridgeManager : MonoBehaviour
{
    public GameObject fridge_2;
    public GameObject fridge_3;
    public GameObject fridge_4;
    public GameObject fridge_5;
    public GameObject fridge_6;
    public GameObject fridge_7;
    public GameObject fridge_8;
    public GameObject fridge_9;
    public GameObject fridge_10;
    public GameObject fridge_11;
    public GameObject fridge_12;
    GameObject[] fridges;

    int level = 1;

    // Start is called before the first frame update
    void Start()
    {
        fridges = new GameObject[] {fridge_2, fridge_3, fridge_4, fridge_5, fridge_6, fridge_7, fridge_8, fridge_9, fridge_10, fridge_11, fridge_12};
                         // 인덱스 {       0,        1,        2,        3,        4,        5,        6,        7,         8,         9,        10}
    }

    public void FridgeLevelUp()
    {
        if (level == fridges.Length + 1)
        {
            Debug.Log("최고 레벨에 도달하여 레벨 업이 불가합니다.");
            return;
        }
        else
        {
            level++;
        }

        Destroy(GameObject.FindWithTag("fridge"));  // 원래 냉장고 삭제

        if (fridges[level-2] != null)
        {
            Vector3 vector;

            if (level >= 9)
            {
                vector = new Vector3(0, 0, 0);
            } 
            else if (level >= 6)
            {
                vector = new Vector3(-0.5f, 0.2f, 0);
            } 
            else if (level >= 4)
            {
                vector = new Vector3(-0.5f, 0.3f, 0);
            }
            else
            {
                vector = new Vector3(-0.5f, 1, 0);
            }

            Instantiate(fridges[level-2], vector, Quaternion.identity);
            Debug.Log("현재 레벨: " + level);
        }
    }

    // Update is called once per frame
    void Update()
    {
        
    }
}
