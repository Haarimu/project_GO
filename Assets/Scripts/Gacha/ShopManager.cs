using UnityEngine;
using UnityEngine.SceneManagement;
using TMPro;



public class ShopManager : MonoBehaviour
{
    public void GoToGachaScene()
    {
        SceneManager.LoadScene("Gacha");
    }
    public TMP_Text mileageText;
    void Start()
    {
        int mileage = PlayerPrefs.GetInt("Mileage", 0);
        mileageText.text = "Mileage : " + mileage;
    }
}