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

    // 색상별 가격 (0 = 무료/기본 보유). colorArray와 길이/순서 동일
    [SerializeField] int[] prices = { 0, 0, 0, 1000, 1500, 2000, 3000, 4000, 5000 };

    List<int> ownedColorIndices = new List<int>();  // 구매한 색상 인덱스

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

    // ===== 조회 (BackgroundBrowseUI / ColorCardUI 에서 사용) =====

    public int GetColorCount()
    {
        return colorArray.Length;
    }

    public Color GetColor(int index)
    {
        if (index < 0 || index >= colorArray.Length) return Color.white;
        ColorUtility.TryParseHtmlString(colorArray[index], out Color c);
        return c;
    }

    public int GetPrice(int index)
    {
        if (prices == null || index < 0 || index >= prices.Length) return 0;
        return prices[index];
    }

    public bool IsOwned(int index)
    {
        if (GetPrice(index) == 0) return true;          // 무료 색상은 항상 보유
        return ownedColorIndices.Contains(index);
    }

    public int GetAppliedColorIndex()
    {
        if (bgStyleData == null || bgStyleData.Length < 1) return -1;
        return bgStyleData[0];
    }

    // ===== 구매 / 적용 =====

    public void AddOwnedColor(int index)
    {
        if (!ownedColorIndices.Contains(index))
        {
            ownedColorIndices.Add(index);
        }
    }

    // 색상 확정 적용 (확인 팝업에서 [예])
    public void SetAppliedColor(int index)
    {
        if (bgStyleData == null || bgStyleData.Length < 3)
        {
            bgStyleData = new int[3] { -1, -1, -1 };
        }
        bgStyleData[0] = index;
        ApplyColorIndex(index);
    }

    // ===== 미리보기 =====

    public void PreviewColor(int index)
    {
        ApplyColorIndex(index);
    }

    // 미리보기 취소 → 확정된 색으로 복원 (패널 닫을 때)
    public void CancelPreview()
    {
        ApplyBackground();
    }

    // 내부: 인덱스 색을 실제 배경에 반영
    void ApplyColorIndex(int index)
    {
        if (background == null)
        {
            GameObject bg = GameObject.FindWithTag("background");
            if (bg != null) background = bg.GetComponent<SpriteRenderer>();
        }
        if (background == null) return;
        if (index < 0 || index >= colorArray.Length) return;

        ColorUtility.TryParseHtmlString(colorArray[index], out color);
        background.color = color;
    }

    // ===== 저장 / 로드 (SaveManager가 호출) =====

    public int[] SaveData()
    {
        return bgStyleData;
    }

    public List<int> SaveOwnedColorIndices()
    {
        return ownedColorIndices;
    }

    public void LoadData(int[] loadData, List<int> ownedColors)
    {
        bgStyleData = loadData;
        ownedColorIndices = ownedColors ?? new List<int>();  // 구버전 세이브엔 없을 수 있음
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
