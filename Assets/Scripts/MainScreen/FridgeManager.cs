using System;
using System.Collections;
using System.Collections.Generic;
using System.Numerics;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;
using Quaternion = UnityEngine.Quaternion;
using Vector3 = UnityEngine.Vector3;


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

    [SerializeField] Dictionary<string, string> charNameAndPos = new Dictionary<string, string>(); // {캐릭터 이름, 냉장고 위치}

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

        foreach (string name in allCharacters)  // 위 allCharacters 배열의 요소들을 charNameAndPos에 넣어줌
        {
            charNameAndPos.Add(name, null);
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
            Button button = GameObject.Find("LevelUpTestButton").GetComponent<Button>();
            button.onClick.RemoveAllListeners();
            button.onClick.AddListener(levelUp);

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

        keepCharPos();
    }

    public void findCharPosition()
    {
        foreach (string name in new List<string>(charNameAndPos.Keys))
        {
            GameObject charPrefab = GameObject.Find(name); // !! 프리팹 Instantiate로 생성 시, 오브젝트 이름 뒤에 (Clone) 붙는 경우 추후에 처리하기 !!

            if (charPrefab == null)
            {
                Debug.Log($"{name} 프리팹 찾기 실패");
                charNameAndPos[name] = null;
                continue;
            }

            if (charPrefab.transform.parent == null)
            {
                Debug.Log($"{name}의 부모 오브젝트 없음");
                charNameAndPos[name] = null;
                continue;
            }

            string pos = charPrefab.transform.parent.tag;
            charNameAndPos[name] = pos;
        }
    }

    public void keepCharPos()
    {
        foreach (string name in new List<string>(charNameAndPos.Keys))
        {
            if (charNameAndPos[name] == null)
            {
                Debug.Log($"{name}은 이전에 배치되지 않았음");
                continue;
            }

            Debug.Log($"{name} : {charNameAndPos[name]}");

            GameObject charPrefab = Resources.Load<GameObject>($"CharacterData/{name}/{name}");
            GameObject zone = GameObject.FindWithTag(charNameAndPos[name]);
            Debug.Log(zone.name);

            GameObject newCharPrefab = Instantiate(charPrefab);
            newCharPrefab.transform.SetParent(zone.transform, false);
            newCharPrefab.transform.localPosition = new Vector3(0, -0.1f, 0);
            newCharPrefab.transform.localRotation = Quaternion.identity;
            newCharPrefab.transform.localScale = new Vector3(0.2f, 0.2f, 1);

            Debug.Log(newCharPrefab.name);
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
                vector = new Vector3(-0.5f, 0.2f, 0);
            }
            else if (level >= 4)
            {
                vector = new Vector3(-0.5f, 0.3f, 0);
            }
            else
            {
                vector = new Vector3(-0.5f, 1, 0);
            }

            Instantiate(fridges[level - 1], vector, Quaternion.identity);
        }

        Debug.Log("냉장고 불러오기 완료");
    }

    public int[] SaveData()
    {
        return fridgeData;
    }

    public void LoadData(int[] loadData)
    {
        fridgeData = loadData;
        fridgeInstantiate();
    }

    // Update is called once per frame
    void Update()
    {
        
    }
}
