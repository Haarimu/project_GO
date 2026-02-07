using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class menu_ui_director : MonoBehaviour
{

    [SerializeField]GameObject[] Ui_mesage;



    public void Ui_clear()
    {
        foreach (GameObject ui in Ui_mesage)
        {
            ui.SetActive(false);
        }
    }

    public void Ui_tap(int Ui_id)
    {
        Ui_clear();
        Ui_mesage[Ui_id].SetActive(true);
    }

    public void Ui_close(int Ui_id)
    {
        Ui_mesage[Ui_id].SetActive(false);
    }

}
