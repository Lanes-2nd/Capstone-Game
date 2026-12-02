
using UnityEngine;
using UnityEngine.InputSystem;

public class PlatformPlayerMovement : MonoBehaviour
{
    public float moveSpeed = 5f;
    public float sprintSpeed = 8f;
    public float jumpForce = 10f;

    public float rotationSpeed = 300f;

    private Rigidbody2D rb;
    private bool isGrounded;

    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
    }

    void Update()
    {
        float move = 0f;

        if (Keyboard.current.aKey.isPressed || Keyboard.current.leftArrowKey.isPressed)
        {
            move = -1f;
        }

        if (Keyboard.current.dKey.isPressed || Keyboard.current.rightArrowKey.isPressed)
        {
            move = 1f;
        }

        // Sprint while holding Shift
        float currentSpeed = moveSpeed;

        if (Keyboard.current.leftShiftKey.isPressed || Keyboard.current.rightShiftKey.isPressed)
        {
            currentSpeed = sprintSpeed;
        }

        rb.linearVelocity = new Vector2(move * currentSpeed, rb.linearVelocity.y);

        // Rotate player while moving
        if (move != 0)
        {
            float rotation = -move * rotationSpeed * Time.deltaTime;
            transform.Rotate(0f, 0f, rotation);
        }

        // Jump
        if (Keyboard.current.spaceKey.wasPressedThisFrame && isGrounded)
        {
            rb.linearVelocity = new Vector2(rb.linearVelocity.x, jumpForce);
        }
    }

    private void OnCollisionEnter2D(Collision2D collision)
    {
        if (collision.gameObject.CompareTag("whatIsGround"))
        {
            isGrounded = true;
        }
    }

    private void OnCollisionExit2D(Collision2D collision)
    {
        if (collision.gameObject.CompareTag("whatIsGround"))
        {
            isGrounded = false;
        }
    }
}
