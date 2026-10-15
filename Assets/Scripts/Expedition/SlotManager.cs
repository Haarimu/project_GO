using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class SlotManager : MonoBehaviour
{
    [Header("설정")]
    public int maxSelection = 3;
    public int baseCount = 7;

    [Header("UI")]
    public List<CharacterSlot> allCharacters;
    public List<Transform> queueSlots;  // 대기열 슬롯 위치
    public Button sendButton;

    private List<CharacterSlot> selectedCharacters = new List<CharacterSlot>();
    private List<GameObject> queueInstances = new List<GameObject>(); // 복사본 저장
    public GameObject warningText;

    void Start()
    {
        sendButton.interactable = false;
    }

    public void OnCharacterClick(CharacterSlot slot)
    {
        if (slot.isSelected)
        {
            // 선택 해제
            slot.SetSelected(false);
            int index = selectedCharacters.IndexOf(slot);
            selectedCharacters.Remove(slot);

            // 해당 복사본 삭제
            Destroy(queueInstances[index]);
            queueInstances.RemoveAt(index);

            // 남은 복사본 위치 재정렬
            for (int i = 0; i < queueInstances.Count; i++)
            {
                queueInstances[i].transform.position = queueSlots[i].position;
            }
        }
        else
        {
            if (selectedCharacters.Count >= maxSelection)
            {
                warningText.gameObject.SetActive(true);

                Debug.Log("최대 선택 인원 초과!");
                return;
            }

            slot.SetSelected(true);
            selectedCharacters.Add(slot);

            // 캐릭터 복사해서 슬롯 위치에 배치
            GameObject copy = Instantiate(slot.gameObject, queueSlots[selectedCharacters.Count - 1]);

            copy.transform.localPosition = Vector3.zero;
            copy.transform.localScale = slot.transform.localScale;

            Animator anim = copy.GetComponentInChildren<Animator>();
            if (anim != null) anim.enabled = true;

            CharacterSlot copySlot = copy.GetComponent<CharacterSlot>();
            if (copySlot != null && copySlot.selectedImage != null)
                copySlot.selectedImage.SetActive(false);

            // 복사본에서 CharacterSlot 스크립트 제거 (클릭 안 되게)
            Destroy(copy.GetComponent<CharacterSlot>());
            Destroy(copy.GetComponent<Button>());

            queueInstances.Add(copy);
        }

        sendButton.interactable = selectedCharacters.Count > 0;
    }

    public AutoScreenChanger autoScreenChanger;//캐릭터 수에 따라 아이템 개수 달라짐

    public void OnSendClick()
    {
        autoScreenChanger.itemCount = baseCount + (selectedCharacters.Count - 1);
        Debug.Log("itemCount: " + autoScreenChanger.itemCount);
        autoScreenChanger.StartScreenSequence();
    }

    public void ResetSelection()
    {
        foreach (var character in selectedCharacters)
        {
            character.SetSelected(false);
        }
        selectedCharacters.Clear();

        foreach (var instance in queueInstances)
        {
            Destroy(instance);
        }
        queueInstances.Clear();

        sendButton.interactable = false;
    }
}