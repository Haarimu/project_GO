using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class FridgeManager : MonoBehaviour
{
    public static FridgeManager instance;
    Boolean isFirstCall = true;
    int[] fridgeData; // {레벨}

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
    GameObject[] fridges;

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
    }

    // Start is called before the first frame update
    void Start()
    {

    }

    public void levelUp()
    {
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
            Debug.Log("현재 레벨: " + level);
        }

        fridgeInstantiate();
    }

    public void fridgeInstantiate()
    {
        if (fridgeData == null || fridgeData.Length < 1)
        {
            fridgeData = new int[1] { 1 };
        }

        int level = fridgeData[0];

        Destroy(GameObject.FindWithTag("fridge"));  // 원래 냉장고 삭제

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
