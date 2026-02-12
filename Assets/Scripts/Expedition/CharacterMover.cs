using UnityEngine;
using UnityEngine.UI;
using System.Collections;

public class UICharacterMover : MonoBehaviour
{
    public float moveSpeed = 10f;
    private LayoutElement layoutElement;

    void Awake()
    {
        layoutElement = GetComponent<LayoutElement>();
    }

    public void GoToTarget(Transform targetTransform)
    {
        // 1. 레이아웃 정렬에서 제외 (옆에 있던 애들이 스윽 밀려납니다)
        if (layoutElement != null) layoutElement.ignoreLayout = true;

        // 2. 부드러운 이동 시작
        StopAllCoroutines();
        StartCoroutine(MoveRoutine(targetTransform.position));
    }

    IEnumerator MoveRoutine(Vector3 destination)
    {
        // 도착할 때까지 부드럽게 이동
        while (Vector3.Distance(transform.position, destination) > 0.1f)
        {
            transform.position = Vector3.Lerp(transform.position, destination, Time.deltaTime * moveSpeed);
            yield return null;
        }
        transform.position = destination;
    }
}