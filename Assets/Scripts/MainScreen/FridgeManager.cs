using System;
using System.Collections;
using System.Collections.Generic;
using System.Numerics;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;
using Quaternion = UnityEngine.Quaternion;
using Vector3 = UnityEngine.Vector3;

[System.Serializable]
public class CharNameAndPos
{
    public string name;
    public string pos;

    public CharNameAndPos(string name, string pos)  // 생성자
    {
        this.name = name;
        this.pos = pos;
    }
}

public class FridgeManager : MonoBehaviour
{
    public static FridgeManager instance;
    [SerializeField] Boolean isFirstCall = true;
    
    int[] fridgeData; // {레벨}

    GameObject[] fridges;
    public GameObject fridge_1;
    public GameObject fridge_2;
    public GameObject fridge_3;
    public GameObject fridge_4;
    public GameObject fridge_5;
    public GameObject fridge_6;
    public GameObject fridge_7;
    public GameObject fridge_8;
    public GameObject fridge_9;
    public GameObject fridge_10;
    public GameObject fridge_11;
    public GameObject fridge_12;

    public List<CharNameAndPos> charNameAndPosList = new List<CharNameAndPos>();

    [SerializeField] Button fridgeTapBtn;
    [SerializeField] Button skinManageBtn;
    [SerializeField] Button backgroundManageBtn;

    [SerializeField] Sprite tapOn;
    [SerializeField] Sprite tapOff;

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

        fridges = new GameObject[] { fridge_1, fridge_2, fridge_3, fridge_4, fridge_5, fridge_6, fridge_7, fridge_8, fridge_9, fridge_10, fridge_11, fridge_12 };
        // 인덱스 {       0,        1,        2,        3,        4,        5,        6,        7,         8,         9,       10,        11}

        string[] allCharacters = {"Water", "Milk", "CarrotJuice", "Cider", "Mayonnaise", "Butter", "Cola", "Gochujang", "Doenjang", "Mustard",
                                  "Egg", "Soysauce", "Ketchup", "Cabbage", "Onion", "Potato", "Perillaleaf", "Bean", "Broccoli", "Paprika",
                                  "Tomato", "Mushroom", "Pakchoi", "Shinemuscat", "Greenonion", "Bracken", "Beansprout", "Cucumber", "Grape", "Seaweed",
                                  "Banana", "KimchiFriedRice", "Bread", "Rice", "Jinmichae", "Icecream", "CheddarCheese", "StrawberryJam", "ShrimpFriedRice", "Noodle",
                                  "FrozenBerry", "Meatball", "FrozenFishCutlet", "Ham", "StarCandy", "Nuts", "Nacho", "Lobster", "Chocolate", "Cookie"};

        for (int i = 0; i < allCharacters.Length; i++)  // 위 allCharacters 배열의 요소들을 charNameAndPos에 넣어줌
        {
            CharNameAndPos e = new CharNameAndPos(allCharacters[i], null);
            charNameAndPosList.Add(e);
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

        if (sceneName == "MainScreen" && !isFirstCall)  // !isFirstCall : 맨처음 게임 시작 시에는 호출X. Load()와 겹쳐서 냉장고 2개 생성됨
        {
            // 씬 이동하면 버튼이랑 스크립트 연결이 끊겨서 작성한 코드
            Button levelUpTestBtn = GameObject.Find("LevelUpTestButton").GetComponent<Button>();
            levelUpTestBtn.onClick.RemoveAllListeners();
            levelUpTestBtn.onClick.AddListener(levelUp);

            fridgeTapBtn = GameObject.Find("FridgeTapButton").GetComponent<Button>();
            fridgeTapBtn.onClick.RemoveAllListeners();
            fridgeTapBtn.onClick.AddListener(fridgeTapButtonClick);

            GameObject canvas = GameObject.Find("Canvas");

            skinManageBtn = canvas.transform.Find("SkinManageButton").gameObject.GetComponent<Button>();
            backgroundManageBtn = canvas.transform.Find("BackgroundManageButton").gameObject.GetComponent<Button>();

            fridgeInstantiate();
        }

        isFirstCall = false;

        Debug.Log("OnSceneLoaded 실행 완료");
    }

    // Start is called before the first frame update
    void Start()
    {
        
    }

    public void levelUp()
    {
        findCharPosition();

        if (fridgeData == null)
        {
            fridgeData = new int[1];
            fridgeData[0] = 1;
        }

        int level = fridgeData[0];

        if (level == fridges.Length)
        {
            Debug.Log("최고 레벨에 도달하여 레벨 업이 불가합니다.");
            return;
        }
        else
        {
            level++;
            fridgeData[0] = level;
            Debug.Log($"현재 레벨: {level}");
        }

        fridgeInstantiate();
    }

    public void findCharPosition()
    {
        foreach (CharNameAndPos element in charNameAndPosList)
        {
            GameObject charPrefab = GameObject.Find(element.name) ?? GameObject.Find(element.name + "(Clone)");

            if (charPrefab == null)
            {
                //Debug.Log($"{name} 프리팹 찾기 실패");
                element.pos = null;
                continue;
            }

            if (charPrefab.transform.parent == null)
            {
                //Debug.Log($"{name}의 부모 오브젝트 없음");
                element.pos = null;
                continue;
            }

            string pos = charPrefab.transform.parent.tag;
            element.pos = pos;

        }
    }

    public void keepCharPos()
    {
        foreach (CharNameAndPos element in charNameAndPosList)
        {
            if (element.pos == null || element.pos == "")
            {
                //Debug.Log($"{element.name}은 이전에 배치되지 않았음");
                continue;
            }

            GameObject charPrefab = Resources.Load<GameObject>($"CharacterData/{element.name}/{element.name}");
            GameObject iconPrefab = Resources.Load<GameObject>($"CharacterData/{element.name}/{"Icon_" + element.name}");

            // 냉장고 레벨별 캐릭터 배치 예외 상황 처리
            GameObject zone = GameObject.FindWithTag(element.pos); 

            if (fridgeData[0] == 10)
            {
                if (element.pos == "zone 4")
                {
                    zone = GameObject.FindWithTag("zone 2");
                } 
                else if (element.pos == "zone 9")
                {
                    zone = GameObject.FindWithTag("zone 6");
                }
            } 
            else if (fridgeData[0] == 11)
            {
                if (element.pos == "zone 2")
                {
                    zone = GameObject.FindWithTag("zone 1");
                }
                else if (element.pos == "zone 13" || element.pos == "zone 14")
                {
                    zone = GameObject.FindWithTag("zone 11");
                }
            } 

            GameObject newCharPrefab = Instantiate(charPrefab);
            newCharPrefab.transform.SetParent(zone.transform, false);
            newCharPrefab.transform.localPosition = new Vector3(0, -0.1f, 0);
            newCharPrefab.transform.localRotation = Quaternion.identity;
            newCharPrefab.transform.localScale = new Vector3(0.2f, 0.2f, 1);

            GameObject newIconPrefab = Instantiate(iconPrefab);
            string colliderName = "Collider " + zone.tag.Split(' ')[1];
            GameObject collider = GameObject.Find(colliderName);
            foreach (Transform slot in collider.transform)
            {
                if (slot.childCount == 0)
                {
                    newIconPrefab.transform.SetParent(slot, false);
                    newIconPrefab.transform.localPosition = new Vector3(0, 0, 0);
                    newIconPrefab.transform.localRotation = Quaternion.identity;
                    newIconPrefab.transform.localScale = new Vector3(0.7f, 0.7f, 1);
                    break;
                }  
            }
        }
    }

    public void fridgeInstantiate()
    {
        if (fridgeData == null || fridgeData.Length < 1)
        {
            fridgeData = new int[1] { 1 };
        }

        int level = fridgeData[0];

        GameObject existFridge = GameObject.FindWithTag("fridge");  // 원래 냉장고 삭제
        if (existFridge != null)
        {
            existFridge.SetActive(false);
            Destroy(existFridge);  
        }
        
        if (fridges[level - 1] != null)
        {
            Vector3 vector;

            if (level >= 9)
            {
                vector = new Vector3(0, 0, 0);
            }
            else if (level >= 6)
            {
                vector = new Vector3(-0.5f, 0.4f, 0);
            }
            else if (level >= 4)
            {
                vector = new Vector3(-0.5f, 0.5f, 0);
            }
            else
            {
                vector = new Vector3(-0.5f, 1.5f, 0);
            }

            Instantiate(fridges[level - 1], vector, Quaternion.identity);
        }

        keepCharPos();

        Debug.Log("냉장고 불러오기 완료");
    }

    public void fridgeTapButtonClick()
    {
        Debug.Log("탭 버튼");
        
        if (!skinManageBtn.gameObject.activeSelf && !backgroundManageBtn.gameObject.activeSelf)
        {
            skinManageBtn.gameObject.SetActive(true);
            backgroundManageBtn.gameObject.SetActive(true);

            //RectTransform rect = fridgeTapBtn.GetComponent<RectTransform>();
            //rect.sizeDelta = new Vector3(rect.sizeDelta.x, 320);
            //fridgeTapBtn.image.sprite = tapOn;
        }
        else
        {
            skinManageBtn.gameObject.SetActive(false);
            backgroundManageBtn.gameObject.SetActive(false);

            //RectTransform rect = fridgeTapBtn.GetComponent<RectTransform>();
            //rect.sizeDelta = new Vector3(rect.sizeDelta.x, 254);
            //fridgeTapBtn.image.sprite = tapOff;
        }
    }

    public int[] SaveFridgeData()
    {
        return fridgeData;
    }

    public List<CharNameAndPos> SaveCharNameAndPosData()
    {
        findCharPosition();
        return charNameAndPosList;
    }

    public void LoadFridgeData(int[] loadData)
    {
        fridgeData = loadData;
        fridgeInstantiate();
    }

    public void LoadCharNameAndPosData(List<CharNameAndPos> loadData)
    {
        charNameAndPosList = loadData;
        fridgeInstantiate();
    }

    // Update is called once per frame
    void Update()
    {
        
    }
}
