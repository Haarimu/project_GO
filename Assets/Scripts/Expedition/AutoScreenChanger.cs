using UnityEngine;
using UnityEngine.UI; // UI 텍스트 제어를 위해 필요
using TMPro;
using System.Collections;

public class AutoScreenChanger : MonoBehaviour
{
    public GameObject currentPanel;
    public GameObject nextPanel;
    public TextMeshProUGUI timerText;
    public GameObject returnPanel;
    public float delayTime = 5.0f;  // 전체 대기 시간

    public void StartScreenSequence()
    {
        StartCoroutine(ScreenSequenceRoutine());
    }

    IEnumerator ScreenSequenceRoutine()
    {
        // 1. 화면 전환
        if (currentPanel != null) currentPanel.SetActive(false);
        if (nextPanel != null) nextPanel.SetActive(true);

        // 2. 남은 시간 카운트다운
        float remainingTime = delayTime;
        while (remainingTime > 0)
        {
            if (timerText != null)
            {
                // 소수점 첫째 자리까지 표시하려면 "F1", 정수만 표시하려면 "F0"
                timerText.text = remainingTime.ToString("F1");
            }

            // 0.1초마다 텍스트 갱신
            yield return new WaitForSeconds(0.1f);
            remainingTime -= 0.1f;
        }

        // 3. 다시 원래대로 복구
        if (nextPanel != null) nextPanel.SetActive(false);
        if (returnPanel != null) returnPanel.SetActive(true);
    }
}