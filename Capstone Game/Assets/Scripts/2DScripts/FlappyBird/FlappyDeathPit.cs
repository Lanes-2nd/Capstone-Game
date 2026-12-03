
using UnityEngine;

public class FlappyDeathPit : MonoBehaviour
{
    public FlappyLogicManager logic;

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.CompareTag("Player"))
        {
            Debug.Log("Bird hit the death pit!");

            if (logic != null)
            {
                logic.gameOver();
            }
            else
            {
                Debug.LogError("FlappyLogicManager is not assigned!");
            }
        }
    }
}
