using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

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
        if (storagePanel != null)
            storagePanel.SetActive(false);
    }

    public void OpenStorage()
    {
        if (storagePanel != null)
        {
            storagePanel.SetActive(true);
            UpdateUI();
        }
        else
        {
            Debug.LogWarning("CharacterStorageManager: storagePanel이 null이라 열 수 없습니다.");
        }
    }

    public void ToggleStorage()
    {
        if (storagePanel != null)
        {
            bool isActive = storagePanel.activeSelf;
            storagePanel.SetActive(!isActive);
            if (!isActive) UpdateUI(); // 열릴 때 UI 업데이트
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
        
        yield return new WaitForEndOfFrame();

        GameObject canvasObj = GameObject.Find("Canvas");
        if (canvasObj != null)
        {
            // 1. GetComponentsInChildren(true)로 비활성화된 오브젝트까지 모두 탐색
            Transform[] allTransforms = canvasObj.GetComponentsInChildren<Transform>(true);

            foreach (Transform t in allTransforms)
            {
                if (t.name == "CharacterStorage")
                {
                    storagePanel = t.gameObject;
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
            }

        }
    }
}