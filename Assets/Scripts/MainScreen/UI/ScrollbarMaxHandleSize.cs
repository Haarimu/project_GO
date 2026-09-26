using UnityEngine;
using UnityEngine.UI;

// ScrollRect가 자동으로 정하는 스크롤바 핸들 길이(size)에 상한을 정함
[DefaultExecutionOrder(100)]
[RequireComponent(typeof(Scrollbar))]
public class ScrollbarMaxHandleSize : MonoBehaviour
{
    [Range(0.05f, 1f)]
    [SerializeField] float maxSize = 0.25f;  // 핸들 최대 길이 비율 (0~1). 작을수록 짧음

    Scrollbar scrollbar;

    void Awake()
    {
        scrollbar = GetComponent<Scrollbar>();
    }

    void LateUpdate()
    {
        if (scrollbar == null) return;

        if (scrollbar.size > maxSize)
        {
            scrollbar.size = maxSize;
        }
    }
}
