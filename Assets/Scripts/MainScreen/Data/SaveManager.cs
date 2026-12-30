using System.Collections;
using System.Collections.Generic;
using System.IO;
using JetBrains.Annotations;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UIElements;

public class SaveManager : MonoBehaviour
{
    public static SaveManager Instance;
    private string path;

    public IngredientStorage ingredientStorage;
    public BackgroundStyleManager backgroundStyleManager;
    public FridgeManager fridgeManager;
    public PlayerDataManager playerDataManager;
    public FridgeSkinManager fridgeSkinManager; 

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

        path = Application.persistentDataPath + "/saveFile.json";
    }

    void OnApplicationQuit() 
    {
        Save();
        Debug.Log("게임이 종료되어 데이터를 저장했습니다.");
    }

    private void OnApplicationPause(bool pause)
    {
        if (pause)
        {
            Save();
            Debug.Log("게임이 정지되어 데이터를 저장했습니다.");
        }
    }


    public void Save()
    {
        GameData data = new GameData();


        // ===== 예시 =====
        //data.itemCounts = inventory.GetData();
        //playerStats.Save(data);
        // ================

        data.IngredientList = ingredientStorage.SaveData();
        data.bgStyleData = backgroundStyleManager.SaveData();
        data.fridgeData = fridgeManager.SaveFridgeData();
        data.charNameAndPosList = fridgeManager.SaveCharNameAndPosData();
        data.playerData = playerDataManager.SaveData();
        data.ownedSkinIds = fridgeSkinManager.SaveOwnedSkinIds();   
        data.appliedSkinId = fridgeSkinManager.SaveAppliedSkinId();
        data.ownedBgColorIndices = backgroundStyleManager.SaveOwnedColorIndices();

        string json = JsonUtility.ToJson(data);
        File.WriteAllText(path, json);
    }

    public void Load()
    {
        if (!File.Exists(path))
        {
            Debug.Log("세이브 파일이 존재하지 않습니다.");

            // 최초 실행 시 StartScene에서 전달한 플레이어 이름 적용
            if (PlayerPrefs.HasKey("PendingNickname"))
            {
                string pendingNickname = PlayerPrefs.GetString("PendingNickname");
                if (!string.IsNullOrEmpty(pendingNickname) && playerDataManager != null)
                {
                    playerDataManager.SetNickname(pendingNickname);
                }
                PlayerPrefs.DeleteKey("PendingNickname");
                PlayerPrefs.Save();
            }

            Save();
            Debug.Log("첫 세이브 파일 생성");
            return;
        }

        string json = File.ReadAllText(path);
        GameData data = JsonUtility.FromJson<GameData>(json);

        // ===== 예시 =====
        //inventory.LoadData(data.itemCounts);
        //playerStats.Load(data);
        // ================

        ingredientStorage.LoadData(data.IngredientList);
        backgroundStyleManager.LoadData(data.bgStyleData, data.ownedBgColorIndices);
        fridgeSkinManager.LoadData(data.ownedSkinIds, data.appliedSkinId);  // 냉장고 로드보다 먼저해야함
        fridgeManager.LoadFridgeData(data.fridgeData);
        fridgeManager.LoadCharNameAndPosData(data.charNameAndPosList);
        playerDataManager.LoadData(data.playerData);    

        Debug.Log("세이브 파일 불러오기 완료");
    }

    // Start is called before the first frame update
    void Start()
    {
        Load();
    }

    // Update is called once per frame
    void Update()
    {

    }
}
