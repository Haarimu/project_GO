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
    [SerializeField] TMP_Text warningText;          // 입력 길이 제한 주의 문구

    [Header("이름 제한 설정")]
    [SerializeField] int maxNameLength = 8;         // 최대 글자 수
    [SerializeField] float warningDuration = 2f;    // warningText 완전히 보이는 유지 시간(초)
    [SerializeField] float fadeDuration = 0.3f;     // 페이드 인/아웃 시간(초)

    Coroutine warningRoutine;

    // 세이브 파일 경로 (SaveManager와 동일)
    string SavePath => Application.persistentDataPath + "/saveFile.json";

    // Start is called before the first frame update
    void Start()
    {
        // 활성 상태로 저장돼 있어도 시작 시 숨김
        if (nameInputPanel != null)
            nameInputPanel.SetActive(false);

        if (warningText != null)
            warningText.gameObject.SetActive(false);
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

    // 입력 필드의 On Value Changed 에 연결 (실시간 글자 수 체크)
    public void OnNicknameChanged(string value)
    {
        // 최대 글자 수 초과 시 입력 내용을 지우고 주의 문구 표시
        if (value.Length > maxNameLength)
        {
            if (nicknameInput != null)
                nicknameInput.text = "";   // 다시 OnNicknameChanged("")가 호출되지만 길이 0이라 무시됨

            ShowWarning($"최대 {maxNameLength}글자까지 입력 가능합니다.");
        }
    }

    // 이름 입력 확인 버튼 OnClick에 연결
    public void OnConfirmName()
    {
        string nickname = nicknameInput != null ? nicknameInput.text.Trim() : "";

        if (string.IsNullOrEmpty(nickname))
        {
            ShowWarning("이름을 입력해주세요.");
            return;
        }

        // 확인 시점 안전장치 (실시간 체크를 못 거친 경우 대비)
        if (nickname.Length > maxNameLength)
        {
            if (nicknameInput != null)
                nicknameInput.text = "";
            ShowWarning($"최대 {maxNameLength}글자까지 입력 가능합니다.");
            return;
        }

        // 입력한 이름을 MainScreen으로 전달 (SaveManager.Load 최초 생성 분기에서 적용)
        PlayerPrefs.SetString("PendingNickname", nickname);
        PlayerPrefs.Save();

        LoadingManager.Instance.LoadScene("MainScreen");
    }

    // 주의 문구를 표시했다가 warningDuration 초 후 숨김
    void ShowWarning(string message)
    {
        if (warningText == null)
        {
            Debug.Log(message);
            return;
        }

        if (warningRoutine != null)
            StopCoroutine(warningRoutine);

        warningRoutine = StartCoroutine(WarningRoutine(message));
    }

    IEnumerator WarningRoutine(string message)
    {
        warningText.text = message;
        warningText.alpha = 0f;
        warningText.gameObject.SetActive(true);

        // 페이드 인
        yield return StartCoroutine(FadeText(0f, 1f, fadeDuration));

        // 유지
        yield return new WaitForSecondsRealtime(warningDuration);

        // 페이드 아웃
        yield return StartCoroutine(FadeText(1f, 0f, fadeDuration));

        warningText.gameObject.SetActive(false);
        warningRoutine = null;
    }

    IEnumerator FadeText(float from, float to, float duration)
    {
        if (duration <= 0f)
        {
            warningText.alpha = to;
            yield break;
        }

        float timer = 0f;
        while (timer < duration)
        {
            timer += Time.unscaledDeltaTime;
            warningText.alpha = Mathf.Lerp(from, to, timer / duration);
            yield return null;
        }

        warningText.alpha = to;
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
