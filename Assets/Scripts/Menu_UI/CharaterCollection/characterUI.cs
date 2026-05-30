using System.Collections;
using System.Collections.Generic;
using UnityEngine.UIElements;
using UnityEngine;


public class characterUI : MonoBehaviour
{
    [Header("UI Templates")]
    public VisualTreeAsset slotTemplate;

    private VisualElement root;
    private VisualElement itemGrid;
    private List<dishData> allDishs = new List<dishData>();

    // Start is called before the first frame update
    void Start()
    {
        root = GetComponent<UIDocument>().rootVisualElement;
        itemGrid = root.Q<VisualElement>("ItemGrid");

        LoadDishData();

        GenerateItemSlots();
    }

    void LoadDishData()
    {
        dishData[] loaded = Resources.LoadAll<dishData>("dishData");
        allDishs.AddRange(loaded);
    }

    void GenerateItemSlots()
    {
        foreach (dishData dish in allDishs)
        {
            TemplateContainer newSlot = slotTemplate.Instantiate();

            VisualElement icon = newSlot.Q<VisualElement>("ItemIcon");

            icon.style.backgroundImage = new StyleBackground(dish.item.icon);

            itemGrid.Add(newSlot);
        }
    }
}
