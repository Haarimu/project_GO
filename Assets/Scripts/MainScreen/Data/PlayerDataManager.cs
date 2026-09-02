using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;
using TMPro;

[System.Serializable]
public class PlayerData
{
    public string nickname;
    public int level;
    public int coin;

    public PlayerData(string nickname, int level, int coin)  // 생성자
    {
        this.nickname = nickname;
        this.level = level;
        this.coin = coin;
    }
}

public class PlayerDataManager : MonoBehaviour
{
    public static PlayerDataManager instance;

    // 플레이어 정보 (닉네임, 레벨, 코인). 나중에 항목이 늘어나면 PlayerData에 필드만 추가하면 됨
    [SerializeField] PlayerData playerData = new PlayerData("Player", 1, 0);

    // 메인 화면 상단 UI (인스펙터에서 직접 연결하거나, 아래 OnSceneLoaded가 이름으로 찾아옴)
    [SerializeField] TMP_Text nicknameText;
    [SerializeField] TMP_Text levelText;
    [SerializeField] TMP_Text coinText;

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
            // 씬 이동하면 UI 참조가 끊겨서 다시 찾아옴 (다른 매니저들과 동일한 패턴)
            // ↓ 실제 오브젝트 이름은 MainScreen 씬 구성에 맞게 바꿔야 함
            GameObject nicknameObj = GameObject.Find("NicknameText");
            GameObject levelObj = GameObject.Find("LevelText");
            GameObject coinObj = GameObject.Find("CoinText");

            if (nicknameObj != null) nicknameText = nicknameObj.GetComponent<TMP_Text>();
            if (levelObj != null) levelText = levelObj.GetComponent<TMP_Text>();
            if (coinObj != null) coinText = coinObj.GetComponent<TMP_Text>();

            UpdateUI();
        }
    }

    // ===== 코인 =====

    public int GetCoin()
    {
        return playerData.coin;
    }

    // 코인이 충분하면 차감 후 true, 부족하면 false (GachaManager의 UseTicket과 동일한 형태)
    public bool SpendCoin(int amount)
    {
        if (playerData.coin < amount)
        {
            Debug.Log("코인 부족!");
            return false;
        }

        playerData.coin -= amount;
        UpdateUI();
        // 구매 같은 중요한 거래 직후에는 호출하는 쪽에서 SaveManager.Instance.Save()를 불러 즉시 저장 권장
        return true;
    }

    public void AddCoin(int amount)
    {
        playerData.coin += amount;
        UpdateUI();
    }

    // ===== 닉네임 / 레벨 =====

    public string GetNickname()
    {
        return playerData.nickname;
    }

    public void SetNickname(string nickname)
    {
        playerData.nickname = nickname;
        UpdateUI();
    }

    public int GetLevel()
    {
        return playerData.level;
    }

    public void SetLevel(int level)
    {
        playerData.level = level;
        UpdateUI();
    }

    // ===== UI =====

    void UpdateUI()
    {
        if (nicknameText != null) nicknameText.text = playerData.nickname;
        if (levelText != null) levelText.text = "Lv." + playerData.level;
        if (coinText != null) coinText.text = playerData.coin.ToString();
    }

    // ===== 저장 / 로드 (SaveManager가 호출) =====

    public PlayerData SaveData()
    {
        return playerData;
    }

    public void LoadData(PlayerData loadData)
    {
        if (loadData != null)  // 구버전 세이브 파일엔 playerData가 없을 수 있으므로 null이면 기본값 유지
        {
            playerData = loadData;
        }

        UpdateUI();
    }

    void Start()
    {

    }

    void Update()
    {

    }
}