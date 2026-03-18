using UnityEngine;

public class PlayerController : MonoBehaviour
{
    private Animator animator;
    private Vector3 direction;

    public float gravity = -9.8f;
    public float strength = 5f;

    private GameController gameController; // 👈 thêm

    public void Initialize(GameController controller)
    {
        gameController = controller;
    }

    void Awake()
    {
        animator = GetComponentInChildren<Animator>();
    }

    private void Update()
    {
        if (Input.GetKeyDown(KeyCode.Space) || Input.GetMouseButtonDown(0))
        {
            Fly();
        }

        if (Input.touchCount > 0 && Input.GetTouch(0).phase == TouchPhase.Began)
        {
            Fly();
        }

        direction.y += gravity * Time.deltaTime;
        transform.position += direction * Time.deltaTime;
    }

    private void Fly()
    {
        direction = Vector3.up * strength;
        animator.SetBool("isFlying", true);
    }

    void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.CompareTag("Obstacle"))
        {
            gameController.GameOver(); // ✅ đúng
        }
        else if (collision.CompareTag("Scoring"))
        {
            gameController.AddScore(1); // ✅ đúng
        }
    }
}
