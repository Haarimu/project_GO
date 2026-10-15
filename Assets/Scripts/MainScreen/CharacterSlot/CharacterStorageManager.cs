using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;
using System.Linq;

public class CharacterStorageManager : MonoBehaviour
{
    public static CharacterStorageManager Instance;

    public List<CharacterData> ownedCharacters = new List<CharacterData>();
    public GameObject slotPrefab;

    [Header("UI References (Auto Connected)")]
    public Transform content;
    public GameObject storagePanel;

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

    private void OnEnable()
    {
        SceneManager.sceneLoaded += OnSceneLoaded;
    }

    private void OnDisable()
    {
        SceneManager.sceneLoaded -= OnSceneLoaded;
    }

    public void AddCharacter(CharacterData character)
    {
        if (character != null && !ownedCharacters.Contains(character))
        {
            ownedCharacters.Add(character);
        }
    }

    void UpdateUI()
    {
        if (content == null)
        {
            Debug.LogWarning("CharacterStorageManager: Content Transform이 연결되지 않았습니다.");
            return;
        }

        foreach (Transform child in content)
        {
            Destroy(child.gameObject);
        }

        foreach (var character in ownedCharacters)
        {
            if (character == null || slotPrefab == null) continue;

            GameObject slot = Instantiate(slotPrefab, content);
            Image slotIcon = slot.GetComponentInChildren<Image>();
            if (slotIcon != null)
            {
                slotIcon.sprite = character.characterIcon;
            }
        }
    }

    void Start()
    {
        StartCoroutine(FindUIAfterLoad()); ;
    }

    public void OpenStorage()
    {
        if (storagePanel != null)
        {
            storagePanel.SetActive(true);
            UpdateUI();
        }
   
    }

    public void ToggleStorage()
    {

        Debug.Log("ToggleStorage 호출됨");
        Debug.Log("storagePanel: " + storagePanel);

        if (storagePanel != null)
        {
            bool isActive = storagePanel.activeSelf;
            Debug.Log("현재 활성화 상태: " + isActive);
            storagePanel.SetActive(!isActive);
            if (!isActive) UpdateUI(); // 열릴 때 UI 업데이트
        }

        else
        {
            Debug.Log("storagePanel이 null!");
        }
    }

    public void CloseStorage()
    {
        if (storagePanel != null)
            storagePanel.SetActive(false);
    }

    private void OnSceneLoaded(Scene scene, LoadSceneMode mode)
    {
        if (scene.name == "MainScreen")
        {
            StartCoroutine(FindUIAfterLoad());
        }
    }

    IEnumerator FindUIAfterLoad()
    {

        yield return new WaitForSeconds(0.1f);

        Debug.Log("현재 씬: " + SceneManager.GetActiveScene().name);

        GameObject canvasObj = GameObject.Find("Canvas");
        Debug.Log("Canvas 찾음: " + canvasObj);
        if (canvasObj != null)
        {
            //GetComponentsInChildren(true)로 비활성화된 오브젝트까지 모두 탐색
            Transform[] allTransforms = canvasObj.GetComponentsInChildren<Transform>(true);

            foreach (Transform t in allTransforms)
            {
                if (t.name == "CharacterStorage")
                {
                    storagePanel = t.gameObject;
                    Debug.Log("storagePanel 찾음: " + storagePanel.activeSelf);
                }
                else if (t.name == "CharacterSlotContent")
                {
                    content = t;
                }
            }

            if (storagePanel != null)
            {
                Transform closeBtnTransform = storagePanel.transform.Find("Close");
                if (closeBtnTransform != null)
                {
                    Button closeBtn = closeBtnTransform.GetComponent<Button>();
                    if (closeBtn != null)
                    {
                        closeBtn.onClick.RemoveAllListeners();
                        closeBtn.onClick.AddListener(CloseStorage);
                    }
                }

                storagePanel.SetActive(false);
                Debug.Log("storagePanel 비활성화 완료: " + storagePanel.activeSelf);
            }

        }
    }
}