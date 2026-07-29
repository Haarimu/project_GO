using UnityEngine;
using UnityEngine.UI;

public class CharacterSlot : MonoBehaviour
{
    public bool isSelected = false;
    public GameObject selectedImage;
    public SlotManager slotManager;

    void Start()
    {
        Animator anim = GetComponentInChildren<Animator>();
        if (anim != null) anim.enabled = false;
    }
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