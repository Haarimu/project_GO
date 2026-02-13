using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class items : MonoBehaviour
{
    
}

public class item
{
    public string name;
    public string description;
    public Sprite image;
    public int number;


    void add(int number)
    {
        this.number += number;
    }

    void reduce(int number)
    {
        this.number -= number;
    }

    bool is_empty()
    {
        return this.number == 0;
    }
}