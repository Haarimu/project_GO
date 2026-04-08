using UnityEngine;
using System.Collections.Generic;
using System.Text;
using TMPro;

public class ItemGacha: MonoBehaviour
{
    [System.Serializable]
    public struct Item
    {
        public string itemName;
        public int itemID;
        [Range(0f, 100f)] public float chance;
    }

    public List<Item> itemList = new List<Item>();
    public TextMeshProUGUI resultText;

    public void PickItem(int count)
    {
        StringBuilder sb = new StringBuilder();

        for (int i = 0; i < count; i++)
        {
            string pickedName = GetRandomItemName();
            sb.AppendLine($"{i + 1}. {pickedName}");
        }

        if (resultText != null)
            resultText.text = sb.ToString();

        Debug.Log($"{count}개 아이템 뽑기 완료");
        Debug.Log(sb.ToString());
    }

    // 확률 로직 (내부 사용)
    private string GetRandomItemName()
    {
        float randomValue = Random.Range(0f, 100f);
        float cumulative = 0f;

        foreach (Item item in itemList)
        {
            cumulative += item.chance;
            if (randomValue <= cumulative) return item.itemName;
        }
        return "평범한 돌멩이"; // 확률 합이 100이 안 될 경우 대비
    }
}
