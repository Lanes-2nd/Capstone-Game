
using UnityEngine;

public class PlatformDeathPit : MonoBehaviour
{
    public PlatformLevelManager levelManager;

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.CompareTag("Player"))
        {
            levelManager.RestartLevel();
        }
    }
}
