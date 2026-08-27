using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class SceneChangeManager : MonoBehaviour
{
    // Start is called before the first frame update
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    // Gacha, MileStore, UI_test

    public void ExpeditionScene()
    {
        SceneManager.LoadScene("Expedition");
    }

    
    public void GachaScene()
    {
        SceneManager.LoadScene("Gacha");
    }

}
