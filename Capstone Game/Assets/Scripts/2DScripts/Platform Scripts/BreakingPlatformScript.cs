
using UnityEngine;

public class BreakingPlatformScript : MonoBehaviour
{
    private bool isBreaking = false;

    private Collider2D platformCollider;
    private Animator animator;
    private Rigidbody2D rb;

    private Vector3 startingPosition;
    private Quaternion startingRotation;
    private Vector3 startingScale;

    private bool startingColliderState;

    private void Awake()
    {
        platformCollider = GetComponent<Collider2D>();
        animator = GetComponent<Animator>();
        rb = GetComponent<Rigidbody2D>();

        startingPosition = transform.position;
        startingRotation = transform.rotation;
        startingScale = transform.localScale;

        if (platformCollider != null)
            startingColliderState = platformCollider.enabled;

        if (animator != null)
            animator.enabled = false;

        if (rb != null)
        {
            rb.bodyType = RigidbodyType2D.Kinematic;
            rb.linearVelocity = Vector2.zero;
            rb.angularVelocity = 0f;
        }
    }

    private void OnCollisionEnter2D(Collision2D collision)
    {
        if (collision.gameObject.CompareTag("Player") && !isBreaking)
        {
            isBreaking = true;

            if (animator != null)
            {
                animator.enabled = true;
                animator.Play("BreakingPlatform", 0, 0f);
            }

            if (rb != null)
                rb.bodyType = RigidbodyType2D.Dynamic;
        }
    }

    public void BreakPlatform()
    {
        if (platformCollider != null)
            platformCollider.enabled = false;

        gameObject.SetActive(false);
    }

    public void ResetPlatform()
    {
        gameObject.SetActive(true);

        transform.position = startingPosition;
        transform.rotation = startingRotation;
        transform.localScale = startingScale;

        isBreaking = false;

        if (platformCollider != null)
            platformCollider.enabled = startingColliderState;

        if (rb != null)
        {
            rb.bodyType = RigidbodyType2D.Kinematic;
            rb.linearVelocity = Vector2.zero;
            rb.angularVelocity = 0f;
        }

        if (animator != null)
        {
            animator.enabled = true;
            animator.Rebind();
            animator.Update(0f);
            animator.enabled = false;
        }
    }
}
