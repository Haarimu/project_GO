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
            Debug.LogWarning("CharacterStorageManager: Content Transform�� ������� �ʾҽ��ϴ�.");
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

        Debug.Log("ToggleStorage ȣ���");
        Debug.Log("storagePanel: " + storagePanel);

        if (storagePanel != null)
        {
            bool isActive = storagePanel.activeSelf;
            Debug.Log("���� Ȱ��ȭ ����: " + isActive);
            storagePanel.SetActive(!isActive);
            if (!isActive) UpdateUI(); // ���� �� UI ������Ʈ
        }

        else
        {
            Debug.Log("storagePanel�� null!");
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

        Debug.Log("���� ��: " + SceneManager.GetActiveScene().name);

        GameObject canvasObj = GameObject.Find("Canvas");
        Debug.Log("Canvas ã��: " + canvasObj);
        if (canvasObj != null)
        {
            //GetComponentsInChildren(true)�� ��Ȱ��ȭ�� ������Ʈ���� ��� Ž��
            Transform[] allTransforms = canvasObj.GetComponentsInChildren<Transform>(true);

            foreach (Transform t in allTransforms)
            {
                if (t.name == "CharacterStorage")
                {
                    storagePanel = t.gameObject;
                    Debug.Log("storagePanel ã��: " + storagePanel.activeSelf);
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
                Debug.Log("storagePanel ��Ȱ��ȭ �Ϸ�: " + storagePanel.activeSelf);
            }

        }
    }
    
    //뽑기 시스템 확인용입니다!
    [ContextMenuItem("리셋하기", "ResetStorage")]
    [SerializeField] private string reset = "우클릭하여 리셋";

    void ResetStorage()
    {
        ownedCharacters.Clear();
        Debug.Log("보유 캐릭터 초기화 완료!");
    }
        
}