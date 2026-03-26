using UnityEngine;
using UnityEngine.SceneManagement;

public class ShopManager : MonoBehaviour
{
    public void GoToGachaScene()
    {
        SceneManager.LoadScene("Gacha");
    }
}