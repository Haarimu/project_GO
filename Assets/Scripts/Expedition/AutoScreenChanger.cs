using UnityEngine;
using UnityEngine.UI;
using TMPro;
using System.Collections;

public class AutoScreenChanger : MonoBehaviour
{
    [Header("Panels")]
    public GameObject currentPanel;     
    public GameObject nextPanel;       
    public GameObject returnPanel;      

    [Header("Reward UI")]
    public TextMeshProUGUI timerText;   
    public GameObject completionPanel;  
    public GameObject itemRewardPanel;  

    [Header("Settings")]
    public float delayTime = 5.0f;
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
        if (completionPanel != null) completionPanel.SetActive(false);
        if (itemRewardPanel != null) itemRewardPanel.SetActive(false);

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

     
        if (completionPanel != null)
        {
            completionPanel.SetActive(true);
          
            //completionPanel.transform.SetAsLastSibling();
        }

        if (nextPanel != null) nextPanel.SetActive(false);
        if (returnPanel != null) returnPanel.SetActive(true);
    }

    
    public void OnCompletionPanelClick()
    {
        if (completionPanel != null) 
            completionPanel.SetActive(false);

        if (gachaScript != null)
        {
            gachaScript.PickItem(itemCount);
        }

        if (itemRewardPanel != null)
        {
            itemRewardPanel.SetActive(true);
            //itemRewardPanel.transform.SetAsLastSibling();
        }
    }
}