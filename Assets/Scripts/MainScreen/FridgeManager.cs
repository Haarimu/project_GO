using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class FridgeManager : MonoBehaviour
{
    public GameObject fridge_1;
    public GameObject fridge_2;
    public GameObject fridge_3;
    public GameObject fridge_4;
    GameObject[] fridges;

    int level = 0;

    // Start is called before the first frame update
    void Start()
    {
        fridges = new GameObject[] {fridge_1, fridge_2, fridge_3, fridge_4};
    }

    public void FridgeLevelUp()
    {
        Destroy(GameObject.FindWithTag("fridge"));  // 원래 냉장고 삭제

        if (level == fridges.Length - 1)
        {
            level = 0;
        }
        else
        {
            level++;
        }
        

        if (fridges[level] != null)
        {
            Instantiate(fridges[level], new Vector3(-0.5f, 0, 0), Quaternion.identity);
            Debug.Log("현재 레벨: " + (level + 1));
        }
    }

    // Update is called once per frame
    void Update()
    {
        
    }
}
