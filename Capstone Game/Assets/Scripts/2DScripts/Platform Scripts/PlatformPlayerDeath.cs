using UnityEngine;

public class PlatformPlayerDeath : MonoBehaviour
{
    public PlatformLevelManager levelManager;

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.CompareTag("Enemy") ||
            collision.CompareTag("EnemyProjectile"))
        {
            levelManager.RestartLevel();
        }
    }
}