using System.Collections;
using System.Collections.Generic;
using System.IO;
using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;

public class StartSceneManager : MonoBehaviour
{
    [Header("이름 입력 UI")]
    [SerializeField] GameObject nameInputPanel;     // 이름 입력 패널
    [SerializeField] TMP_InputField nicknameInput;  // 이름 입력 필드

    // 세이브 파일 경로 (SaveManager와 동일)
    string SavePath => Application.persistentDataPath + "/saveFile.json";

    // Start is called before the first frame update
    void Start()
    {
        // 활성 상태로 저장돼 있어도 시작 시 숨김
        if (nameInputPanel != null)
            nameInputPanel.SetActive(false);
    }

    // Update is called once per frame
    void Update()
    {
        if (Input.GetKeyUp(KeyCode.Escape))
        {
            #if UNITY_EDITOR
                UnityEditor.EditorApplication.isPlaying = false;
            #else
                Application.Quit();
            #endif
        }
    }

    public void StartGame()
    {
        // 기존 세이브 파일이 있으면 곧바로 메인화면으로 (기존 동작)
        if (File.Exists(SavePath))
        {
            LoadingManager.Instance.LoadScene("MainScreen");
        }
        else
        {
            // 최초 실행 시 MainScreen 씬 전환 전에 이름 입력창 표시
            if (nameInputPanel != null)
                nameInputPanel.SetActive(true);
            else
                LoadingManager.Instance.LoadScene("MainScreen"); // 패널 미연결 시 안전장치
        }
    }

    // 이름 입력 확인 버튼 OnClick에 연결
    public void OnConfirmName()
    {
        string nickname = nicknameInput != null ? nicknameInput.text.Trim() : "";

        if (string.IsNullOrEmpty(nickname))
        {
            Debug.Log("이름을 입력해주세요.");
            return;
        }

        // 입력한 이름을 MainScreen으로 전달 (SaveManager.Load 최초 생성 분기에서 적용)
        PlayerPrefs.SetString("PendingNickname", nickname);
        PlayerPrefs.Save();

        LoadingManager.Instance.LoadScene("MainScreen");
    }

    public void QuitGame()
    {
        #if UNITY_EDITOR
            UnityEditor.EditorApplication.isPlaying = false;
        #else
            Application.Quit();
        #endif
    }
}
