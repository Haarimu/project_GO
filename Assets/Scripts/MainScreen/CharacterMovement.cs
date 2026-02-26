using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.TestTools;

public class CharacterMovement : MonoBehaviour
{
    Animator animator;
    IngredientGenerator ingredientGenerator;
    public GameObject IngredientIcon;

    public float moveSpeed = 0.5f;   
    int direction = 1;

    float minX = -1.4f;
    float maxX = 1.4f;

    // Start is called before the first frame update
    void Start()
    {
        Application.targetFrameRate = 60;
        ingredientGenerator = GetComponent<IngredientGenerator>();
        animator = GetComponent<Animator>();
    }

    // Update is called once per frame
    void Update()
    {
        if (ingredientGenerator.currentAmount == 0)
        {
            moveSpeed = 0.5f;
            float move = direction * moveSpeed * Time.deltaTime;
            transform.Translate(Vector3.left * move);
            animator.SetBool("isWalking", true);

            IngredientIcon.GetComponent<Renderer>().enabled = false;
            IngredientIcon.GetComponent<Collider2D>().enabled = false;
        }
        else
        {
            animator.SetBool("isWalking", false);
            moveSpeed = 0;

            if (gameObject.GetComponent<Renderer>().enabled)
            {

                IngredientIcon.GetComponent<Renderer>().enabled = true;
                IngredientIcon.GetComponent<Collider2D>().enabled = true;
            }
        }

        Vector3 pos = transform.position;
        pos.x = Mathf.Clamp(pos.x, minX, maxX);
        transform.position = pos;

        if (pos.x <= minX || pos.x >= maxX)
        {
            direction *= -1;

            Vector3 scale = transform.localScale;
            scale.x *= -1;
            transform.localScale = scale;
        }
    }
}
