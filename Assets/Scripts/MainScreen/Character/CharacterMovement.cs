using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.TestTools;

public class CharacterMovement : MonoBehaviour
{
    Animator animator;
    SpriteRenderer charSprite;
    IngredientGenerator ingredientGenerator;
    public GameObject IngredientIcon;

    // 이동 속도, 이동 시간, 정지 시간 범위 (인스펙터에서 케릭터마다 다르게 설정하기)
    [SerializeField] float minMoveSpeed = 0.3f;
    [SerializeField] float maxMoveSpeed = 0.7f;
    [SerializeField] float minWalkTime = 1.5f;   
    [SerializeField] float maxWalkTime = 4.0f;
    [SerializeField] float minRestTime = 0.5f;  
    [SerializeField] float maxRestTime = 2.0f;

    float moveSpeed;
    int direction = 1;
    float minX = -1.4f;
    float maxX = 1.4f;

    bool isResting = false;  // 정지 상태

    void Start()
    {
        Application.targetFrameRate = 60;
        charSprite = GetComponent<SpriteRenderer>();
        animator = GetComponent<Animator>();
        ingredientGenerator = GetComponent<IngredientGenerator>();

        // 캐릭터마다 이동 속도와 시작 방향을 랜덤으로 설정
        moveSpeed = Random.Range(minMoveSpeed, maxMoveSpeed);
        direction = (Random.value < 0.5f) ? 1 : -1;
        charSprite.flipX = (direction == -1);

        // 이동과 정지 타이밍을 제어하는 코루틴 시작
        StartCoroutine(WalkRestRoutine());
    }

    void Update()
    {
        // 재료가 생성되면 멈추고 아이콘 표시
        if (ingredientGenerator.currentAmount != 0)
        {
            animator.SetBool("isWalking", false);

            if (gameObject.GetComponent<Renderer>().enabled)
            {
                IngredientIcon.GetComponent<Renderer>().enabled = true;
                IngredientIcon.GetComponent<Collider2D>().enabled = true;
            }
            return;
        }

        IngredientIcon.GetComponent<Renderer>().enabled = false;
        IngredientIcon.GetComponent<Collider2D>().enabled = false;

        // 정지
        if (isResting)
        {
            animator.SetBool("isWalking", false);
            return;
        }

        // 걷기
        animator.SetBool("isWalking", true);
        float move = direction * moveSpeed * Time.deltaTime;
        transform.Translate(Vector3.left * move);

        // 이동 범위 경계에서 방향 전환
        Vector3 pos = transform.position;
        pos.x = Mathf.Clamp(pos.x, minX, maxX);
        transform.position = pos;

        if (pos.x <= minX || pos.x >= maxX)
        {
            direction *= -1;
            charSprite.flipX = !charSprite.flipX;
        }
    }

    // 이동과 정지를 랜덤으로 반복
    IEnumerator WalkRestRoutine()
    {
        while (true)
        {
            // 이동 구간
            isResting = false;
            yield return new WaitForSeconds(Random.Range(minWalkTime, maxWalkTime));

            // 정지 구간
            isResting = true;
            yield return new WaitForSeconds(Random.Range(minRestTime, maxRestTime));

            // 다시 이동할 때 방향을 랜덤으로 다시 설정
            if (Random.value < 0.5f)
            {
                direction *= -1;
                charSprite.flipX = !charSprite.flipX;
            }
        }
    }
}