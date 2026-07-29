using UnityEngine;
using UnityEngine.UI; // UI Image 컴포넌트 제어용
using System.Collections.Generic;

public class ItemGacha : MonoBehaviour
{
    [System.Serializable]
    public struct ItemChance
    {
        public ItemData itemData;
        [Range(0f, 100f)] public float chance;
    }

    public List<ItemChance> itemList = new List<ItemChance>();

    [Header("UI References")]
 
    public List<Image> itemImageSlots = new List<Image>();

    public void PickItem(int count)
    {
        itemImageSlots[0].transform.parent.gameObject.SetActive(true);

        if (count > itemImageSlots.Count)
        {
            count = itemImageSlots.Count;
        }

        foreach (var slot in itemImageSlots)
        {
            if (slot != null) slot.gameObject.SetActive(false);
        }

        for (int i = 0; i < count; i++)
        {
            ItemData pickedItem = GetRandomItem();

            if (pickedItem != null && itemImageSlots[i] != null)
            {
                // i번째 이미지 슬롯을 활성화하고, 뽑힌 아이템의 아이콘을 매핑합니다.
                Debug.Log("Icon: " + pickedItem.icon);
                itemImageSlots[i].gameObject.SetActive(true);
                itemImageSlots[i].sprite = pickedItem.icon;
                itemImageSlots[i].color = Color.white; // 투명도 복구

                Debug.Log("Picked Item: " + pickedItem.itemName);
            }
        }
    }

    private ItemData GetRandomItem()
    {
        float randomValue = Random.Range(0f, 100f);
        float cumulative = 0f;

        foreach (ItemChance item in itemList)
        {
            cumulative += item.chance;
            if (randomValue <= cumulative) return item.itemData;
        }
        return null;
    }
}