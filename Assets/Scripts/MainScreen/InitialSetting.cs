using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class InitialSetting : MonoBehaviour
{
    public GameObject[] Zones;

    // Start is called before the first frame update
    void Start()
    {
       

        foreach (var zone in Zones)
        {
          
            zone.SetActive(true);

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

    // Update is called once per frame
    void Update()
    {
        
    }
}
