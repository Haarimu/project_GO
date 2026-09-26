using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

// 하단 탭 버튼 5개의 ON/OFF 이미지 관리
public class TabButtonManager : MonoBehaviour
{
    [System.Serializable]
    public class TabButton
    {
        public Button button;      // 탭 버튼
        public Sprite onSprite;    // ON 이미지
        public Sprite offSprite;   // OFF 이미지
    }

    [SerializeField] List<TabButton> tabs = new List<TabButton>();

    int selectedIndex = -1;  // -1 = 클릭하지 않은 탭

    void Start()
    {
        for (int i = 0; i < tabs.Count; i++)
        {
            int index = i; 
            if (tabs[i].button != null)
            {
                tabs[i].button.onClick.AddListener(() => OnTabClicked(index));
            }
        }

        RefreshImages();  // 시작 시 전부 ON
    }

    void OnTabClicked(int index)
    {
        if (selectedIndex == index)
        {
            selectedIndex = -1;   // 같은 탭 다시 누름 → 모든 탭 ON
        }
        else
        {
            selectedIndex = index; // 새 탭 선택 → 그 탭만 ON
        }

        RefreshImages();

        // TODO: 여기서 실제 화면 전환(탭별 패널 열기/닫기)도 함께 처리하면 됨
        if (index == 4)
        {
            if (CharacterStorageManager.Instance != null)
                CharacterStorageManager.Instance.ToggleStorage();
        }

    }

    void RefreshImages()
    {
        for (int i = 0; i < tabs.Count; i++)
        {
            // 메인(-1)이면 전부 ON, 아니면 선택된 것만 ON
            bool isOn = (selectedIndex == -1) || (selectedIndex == i);
            SetSprite(tabs[i], isOn);
        }
    }
    public void ResetTabs()
    {
        selectedIndex = -1;
        RefreshImages();
    }

    void SetSprite(TabButton tab, bool isOn)
    {
        if (tab.button == null) return;

        tab.button.interactable = isOn;

        Sprite sprite = isOn ? tab.onSprite : tab.offSprite;
        if (sprite == null) return;

        tab.button.image.sprite = sprite;

        // 스프라이트 원본 높이로 맞춤 (ON=320 / OFF=254), 폭은 유지
        RectTransform rt = tab.button.GetComponent<RectTransform>();
        float width = rt.sizeDelta.x;
        rt.sizeDelta = new Vector2(width, sprite.rect.height);
    }

    private void InitTabButtons()
    {

        for (int i = 0; i < tabs.Count; i++)
        {
            int index = i;
            if (tabs[i].button != null)
            {
                // 기존 인스펙터 OnClick은 그대로 두고, OnTabClicked 클릭 감지만 코드로 추가
                tabs[i].button.onClick.AddListener(() => OnTabClicked(index));
            }
        }
        RefreshImages();
    }
}