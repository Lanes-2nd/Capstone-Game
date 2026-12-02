
using UnityEngine;

public class EnemyProjectileOne : MonoBehaviour
{
    public float projectileSpeed = 5f;
    public float destroyTime = 5f;

    private Vector2 direction;

    void Start()
    {
        Destroy(gameObject, destroyTime);
    }

    public void SetDirection(Vector2 newDirection)
    {
        direction = newDirection;
    }

    void Update()
    {
        transform.position += (Vector3)(direction * projectileSpeed * Time.deltaTime);
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.CompareTag("Player") || collision.CompareTag("whatIsGround"))
        {
            Destroy(gameObject);
        }
    }
}
