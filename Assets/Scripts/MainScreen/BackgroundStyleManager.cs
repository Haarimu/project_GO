using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class BackgroundStyleManager : MonoBehaviour
{
    public static BackgroundStyleManager instance;

    [SerializeField] int[] bgStyleData; // {배경색상, 배경패턴, 냉장고스킨}

    [SerializeField] SpriteRenderer background;

    [SerializeField] int colorIndex;
    Color color;
    string[] colorArray = {"#F5DAD4", "#FCF9D2", "#C6D8CA", "#E6D4ED", "#E8FED2", "#DCDCDC", "#1E1E1E", "#272B43", "#541D17"};

    [SerializeField] Button colorChangeBtn;

    private void Awake()
    {
        if (instance == null)
        {
            instance = this;
            DontDestroyOnLoad(gameObject);
        }
        else
        {
            Destroy(gameObject);
        }
    }

    private void OnEnable()
    {
        SceneManager.sceneLoaded += OnSceneLoaded;
    }

    private void OnDisable()
    {
        SceneManager.sceneLoaded -= OnSceneLoaded;
    }

    void OnSceneLoaded(Scene scene, LoadSceneMode mode)
    {
        string sceneName = SceneManager.GetActiveScene().name;

        if (sceneName == "MainScreen")
        {
            background = GameObject.FindWithTag("background").GetComponent<SpriteRenderer>();

            // 씬 이동하면 버튼이랑 스크립트 연결이 끊겨서 작성한 코드
            GameObject canvas = GameObject.Find("Canvas");

            colorChangeBtn = canvas.transform.Find("ColorChangeButton").gameObject.GetComponent<Button>();
            colorChangeBtn.onClick.RemoveAllListeners();
            colorChangeBtn.onClick.AddListener(ColorChange);

            ApplyBackground();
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
            //Debug.Log(bgStyleData[0]);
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
            //Debug.Log(bgStyleData[0]);
            ColorUtility.TryParseHtmlString(colorArray[bgStyleData[0]], out color);
            background.color = color;
        }
    }

    // Update is called once per frame
    void Update()
    {
        
    }
}
