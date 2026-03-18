using UnityEngine;

public class PlayerController : MonoBehaviour
{
    private Animator animator;

    private Vector3 direction;
    public float gravity = -9.8f;
    public float strength = 5f;

    void Awake()
    {
        animator = GetComponentInChildren<Animator>();
    }

    private void Update()
    {
        if (Input.GetKeyDown(KeyCode.Space) || Input.GetMouseButtonDown(0))
        {
            direction = Vector3.up * strength;
            animator.SetBool("isFlying", true);
        }

        if (Input.touchCount > 0)
        {
            Touch touch = Input.GetTouch(0);

            if (touch.phase == TouchPhase.Began)
            {
                direction = Vector3.up * strength;
                animator.SetBool("isFlying", true);
            }
        }

        direction.y += gravity * Time.deltaTime;
        transform.position += direction * Time.deltaTime;

    }
}
