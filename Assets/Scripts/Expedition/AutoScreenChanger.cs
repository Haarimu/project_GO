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

    public ItemGacha gachaScript;
    public int itemCount = 7;

    public void StartScreenSequence()
    {
        StartCoroutine(ScreenSequenceRoutine());
    }

    IEnumerator ScreenSequenceRoutine()
    {
     
        if (currentPanel != null) currentPanel.SetActive(false);
        if (nextPanel != null) nextPanel.SetActive(true);

        
        float remainingTime = delayTime;
        while (remainingTime > 0)
        {
            if (timerText != null)
            {
              
                timerText.text = remainingTime.ToString("F1");
            }

            yield return new WaitForSeconds(0.1f);
            remainingTime -= 0.1f;
        }

        if (gachaScript != null)
        {
            gachaScript.PickItem(itemCount);
        }
        if (nextPanel != null) nextPanel.SetActive(false);
        if (returnPanel != null) returnPanel.SetActive(true);
    }
}