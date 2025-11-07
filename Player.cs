using UnityEngine;

public class Player : MonoBehaviour
{
   

    [SerializeField] private float acceleration = 5;
    [SerializeField] private float jumpForce = 0;

    Rigidbody2D rb;

    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
    }

    void Update()
    {
        float horizontalInput = Input.GetAxis("Horizontal");
        float verticalInput = Input.GetAxis("Vertical");

        Movement(horizontalInput);
        Jump(verticalInput);

    }

    void Movement(float horizontalInput)
    {
        Vector2 velocity = rb.linearVelocity;
        velocity.x = horizontalInput * acceleration;
        rb.linearVelocity = velocity;
    }

    void Jump(float verticalInput)
    {
        rb.AddForce(new Vector2(0, jumpForce), ForceMode2D.Impulse);
    }
}