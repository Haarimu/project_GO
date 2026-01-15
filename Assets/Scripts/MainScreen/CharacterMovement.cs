using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.TestTools;

public class CharacterMovement : MonoBehaviour
{
    IngredientGenerator ingredientGenerator;
    public GameObject IngredientIcon;

    public float moveSpeed = 0.5f;   
    public float moveRange = 1.5f;   
    private Vector3 startPosition;
    public int direction = 1;

    // Start is called before the first frame update
    void Start()
    {
        ingredientGenerator = GetComponent<IngredientGenerator>();
        startPosition = transform.position;
    }

    // Update is called once per frame
    void Update()
    {
        // 좌우 이동
        transform.Translate(Vector3.right * direction * moveSpeed * Time.deltaTime);

        // 시작 지점에서 moveRange 거리만큼 이동하면 방향 전환
        if (Mathf.Abs(transform.position.x - startPosition.x) >= moveRange)
        {
            direction *= -1; // 방향 반전
        }

        // 재료가 생성되면 자리에서 멈추고 재료 아이콘 띄우기
        if (ingredientGenerator.currentAmount > 0)
        {
            moveSpeed = 0;

            if (gameObject.GetComponent<Renderer>().enabled)
            {

                IngredientIcon.GetComponent<Renderer>().enabled = true;
                IngredientIcon.GetComponent<Collider2D>().enabled = true;
            }
            
        }
        
        if (ingredientGenerator.currentAmount == 0)
        {
            moveSpeed = 0.5f;
            IngredientIcon.GetComponent<Renderer>().enabled = false;
            IngredientIcon.GetComponent<Collider2D>().enabled = false;
        }
    }
}
