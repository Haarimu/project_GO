using UnityEngine;
using TMPro;
using System;

public class CountdownDisplay : MonoBehaviour
{
    [SerializeField] IngredientGenerator ingredientGenerator;
    TextMeshPro text;

    void Start()
    {
        text = GetComponent<TextMeshPro>();
    }

    void Update()
    {
        double remaining = ingredientGenerator.GetRemainingSeconds();

        if (remaining < 0) // ÀúÀå ÇÑµµ ²Ë Ã¡À» ¶§´Â Ä«¿îÆ®´Ù¿î ÅØ½ºÆ® ¼û±è
        {
            text.enabled = false;
            return;
        }

        text.enabled = true;
        TimeSpan t = TimeSpan.FromSeconds(remaining);
        text.text = string.Format("{0:D2}:{1:D2}:{2:D2}",
                                   t.Hours, t.Minutes, t.Seconds);
    }
}