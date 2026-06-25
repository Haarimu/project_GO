using UnityEngine;
using UnityEngine.UI;

public class CharacterSlot : MonoBehaviour
{
    public bool isSelected = false;
    public GameObject selectedImage;
    public SlotManager slotManager;

    public void OnClick()
    {
        slotManager.OnCharacterClick(this);
    }

    public void SetSelected(bool selected)
    {
        isSelected = selected;
        selectedImage.SetActive(selected);
    }
}