using System.Collections;
using UnityEngine;
using TMPro;

// 잠깐 떴다 사라지는 토스트. 씬 로컬 싱글톤
public class Toast : MonoBehaviour
{
    public static Toast instance;

    [SerializeField] GameObject root;        // 토스트 전체 (켜고 끔)
    [SerializeField] TMP_Text messageText;   // 메시지
    [SerializeField] float duration = 2f;    // 표시 시간(초)

    Coroutine routine;

    void Awake()
    {
        instance = this;
        if (root != null) root.SetActive(false);
    }

    public void Show(string message)
    {
        if (messageText != null) messageText.text = message;
        if (root != null) root.SetActive(true);

        if (routine != null) StopCoroutine(routine);
        routine = StartCoroutine(HideAfter());
    }

    IEnumerator HideAfter()
    {
        yield return new WaitForSeconds(duration);
        if (root != null) root.SetActive(false);
        routine = null;
    }
}