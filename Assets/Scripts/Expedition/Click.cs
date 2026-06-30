using UnityEngine;
using UnityEngine.UI;

public class Click : MonoBehaviour
{
    void Start()
    {
        GetComponent<Button>().onClick.AddListener(() =>
        {
            Debug.Log("버튼 눌림!");
        });
    }
}