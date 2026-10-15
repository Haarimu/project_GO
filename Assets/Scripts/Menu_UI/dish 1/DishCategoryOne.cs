using System.Collections;
using System.Collections.Generic;
using TMPro;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.UI;

public class DishCategoryOne : MonoBehaviour
{
    DishCategoryData thisCategory;

    [SerializeField] Image thumbnail;

    [SerializeField] TextMeshProUGUI categoryName;
    [SerializeField] Image bar;
    [SerializeField] TextMeshProUGUI barText;

    [SerializeField] List<Image> rewardIcons = new List<Image>();
    [SerializeField] List<GameObject> rewardBackground = new List<GameObject>();

    [SerializeField] GameObject panel;
    [SerializeField] GameObject complete;

    [SerializeField] GameObject move;
    [SerializeField] GameObject reward;

    [SerializeField] GameObject moveUI;

    [SerializeField] DishCategoryData dummy;

    // Start is called before the first frame update
    void Start()
    {
        setData(dummy);

        move.GetComponent<Button>().onClick.RemoveAllListeners();
        move.GetComponent <Button>().onClick.AddListener(clickMove);

        reward.GetComponent<Button>().onClick.RemoveAllListeners();
        reward.GetComponent<Button>().onClick.AddListener(clickReward);

    }

    public void setData(DishCategoryData dishCategoryData)
    {
        thisCategory = dishCategoryData;

        thumbnail.sprite = dishCategoryData.thumbnail;

        categoryName.text = dishCategoryData.categoryName;
        //퍼센테이지 부분 추후 구현

        if (dishCategoryData.isComplite == 1)
        {
            panel.SetActive(false);
            complete.SetActive(true);
        }
        else
        {
            if(dishCategoryData.collectedCount == dishCategoryData.element.Count)
            {
                move.SetActive(false);
                reward.SetActive(true);
            }
            for (int i = 0; i < 3; i++)
            {
                if (dishCategoryData.reward.Count > i)
                {
                    rewardBackground[i].SetActive(true);
                    rewardIcons[i].color = Color.white;
                    rewardIcons[i].sprite = dishCategoryData.reward[i].icon;
                }
                else
                {
                    rewardBackground[i].SetActive(false);
                }
            }
        }

    }

    public void clickMove()
    {
        //상세 아이템 창 생성 후 setData
        Instantiate(moveUI);
    }
    
    public void clickReward()
    {
        if(thisCategory.isComplite == 0 && thisCategory.element.Count == thisCategory.collectedCount)
        {
            //리워드 수령
        }
    }

}
