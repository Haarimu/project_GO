using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class BackgroundStyleChange : MonoBehaviour
{
    public static BackgroundStyleChange Instance;

    [SerializeField]
    int[] bgStyleData; // {배경색상, 배경패턴, 냉장고스킨}

    SpriteRenderer background;
    Color color;
    string[] colorArray = {"#F5DAD4", "#FCF9D2", "#C6D8CA", "#E6D4ED", "#E8FED2", "#DCDCDC", "#1E1E1E", "#272B43", "#541D17"};
    int colorIndex;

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

    public void ColorChange()
    {
        if (colorIndex == colorArray.Length - 1)
        {
            colorIndex = 0;
        }
        else
        {
            colorIndex++;
        }

        ColorUtility.TryParseHtmlString(colorArray[colorIndex], out color);
        background.color = color;

        bgStyleData[0] = colorIndex;
    }

    void ApplyBackground()  // 데이터 로드 후에 배경 적용 (이렇게 안하면 데이터를 불러오기 전에 배경이 적용돼서 제대로 작동X)
    {
        if (bgStyleData == null || bgStyleData.Length < 3)
        {
            bgStyleData = new int[3] { -1, -1, -1 };
        }

        if (bgStyleData[0] != -1)
        {
            Debug.Log(bgStyleData[0]);
            ColorUtility.TryParseHtmlString(colorArray[bgStyleData[0]], out color);
            background.color = color;
        } 
    }

    public int[] SaveData()
    {
        return bgStyleData;
    }

    public void LoadData(int[] loadData)
    {
        bgStyleData = loadData;
        ApplyBackground();
    }

    // Start is called before the first frame update
    void Start()
    {
        background = GameObject.FindWithTag("background").GetComponent<SpriteRenderer>();
        colorIndex = -1;

        if (bgStyleData[0] != -1)
        {
            Debug.Log(bgStyleData[0]);
            ColorUtility.TryParseHtmlString(colorArray[bgStyleData[0]], out color);
            background.color = color;
        }

        Debug.Log("---------------");
    }

    // Update is called once per frame
    void Update()
    {
        
    }
}
