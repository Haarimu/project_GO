using System;
using UnityEngine;
using UnityEngine.UI;
using TMPro;

// 재사용 확인 팝업 (예/아니오). 씬 로컬 싱글톤
public class ConfirmPopup : MonoBehaviour
{
    public static ConfirmPopup instance;

    [SerializeField] GameObject root;        // 팝업 전체 (켜고 끔)
    [SerializeField] TMP_Text messageText;   // 안내 문구
    [SerializeField] Button yesButton;       // 예
    [SerializeField] Button noButton;        // 아니오

    Action onYes;
    Action onNo;

    void Awake()
    {
        instance = this;

        if (yesButton != null) yesButton.onClick.AddListener(OnYes);
        if (noButton != null) noButton.onClick.AddListener(OnNo);

        if (root != null) root.SetActive(false);
    }

    // 호출 예: ConfirmPopup.instance.Show("구매할까요?", onYes: () => {...});
    public void Show(string message, Action onYes, Action onNo = null)
    {
        this.onYes = onYes;
        this.onNo = onNo;

        if (messageText != null) messageText.text = message;
        if (root != null) root.SetActive(true);
    }

    void OnYes()
    {
        if (root != null) root.SetActive(false);
        Action cb = onYes;
        onYes = null; onNo = null;
        cb?.Invoke();
    }

    void OnNo()
    {
        if (root != null) root.SetActive(false);
        Action cb = onNo;
        onYes = null; onNo = null;
        cb?.Invoke();
    }
}