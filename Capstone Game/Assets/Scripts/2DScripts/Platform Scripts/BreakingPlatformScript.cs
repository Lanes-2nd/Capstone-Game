using UnityEngine;

public class BreakingPlatformScript : MonoBehaviour
{
    public float breakTime = 2f;

    private bool isBreaking = false;
    private Collider2D platformCollider;
    private SpriteRenderer spriteRenderer;

    void Start()
    {
        platformCollider = GetComponent<Collider2D>();
        spriteRenderer = GetComponent<SpriteRenderer>();
    }

    private void OnCollisionEnter2D(Collision2D collision)
    {
        if (collision.gameObject.CompareTag("Player") && !isBreaking)
        {
            isBreaking = true;

            Invoke(nameof(BreakPlatform), breakTime);
        }
    }

    void BreakPlatform()
    {
        platformCollider.enabled = false;
        spriteRenderer.enabled = false;
    }
}