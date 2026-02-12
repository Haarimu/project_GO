using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.TestTools;

public class CharacterMovement : MonoBehaviour
{
    Animator animator;
    IngredientGenerator ingredientGenerator;
    public GameObject IngredientIcon;

    private Vector3 startPosition;
    public float moveSpeed = 0.5f;   
    public float moveRange = 1.5f;   
    public int direction = 1;

    // Start is called before the first frame update
    void Start()
    {
        Application.targetFrameRate = 60;
        ingredientGenerator = GetComponent<IngredientGenerator>();
        animator = GetComponent<Animator>();
        startPosition = transform.position;
    }

    // Update is called once per frame
    void Update()
    {
        transform.Translate(Vector3.left * direction * moveSpeed * Time.deltaTime);

        // 시작 지점에서 moveRange 거리만큼 이동하면 방향 전환
        if (Mathf.Abs(transform.position.x - startPosition.x) >= moveRange)
        {
            direction *= -1;
            Vector3 scale = transform.localScale;

            scale.x *= -1;
            transform.localScale = scale;
        }

        // 재료가 생성되면 자리에서 멈추고 재료 아이콘 띄우기
        if (ingredientGenerator.currentAmount > 0)
        {
            moveSpeed = 0;
            animator.SetBool("isWalking", false);

            if (gameObject.GetComponent<Renderer>().enabled)
            {

                IngredientIcon.GetComponent<Renderer>().enabled = true;
                IngredientIcon.GetComponent<Collider2D>().enabled = true;
            }
        }
        else
        {
            moveSpeed = 0.5f;
            animator.SetBool("isWalking", true);

            IngredientIcon.GetComponent<Renderer>().enabled = false;
            IngredientIcon.GetComponent<Collider2D>().enabled = false;
        }
    }
}
