using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class IngredientStorage : MonoBehaviour
{
    public static IngredientStorage Instance;

    private Dictionary<string, int> storage = new Dictionary<string, int>();

    private void Awake()
    {
        if (Instance == null)
        {
            Instance = this;
            DontDestroyOnLoad(gameObject);
        }
        else
        {
            Destroy(gameObject);
        }
    }

    public void SaveIngredient(string name, int amount)
    {
        if (!storage.ContainsKey(name))
        {
            storage[name] = 0;
        }

        storage[name] += amount;

        Debug.Log(name + " ´©Àû: " + storage[name]);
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
