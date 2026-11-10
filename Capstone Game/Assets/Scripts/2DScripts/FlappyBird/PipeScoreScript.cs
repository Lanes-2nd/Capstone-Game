
using UnityEngine;

public class PipeScoreScript : MonoBehaviour
{
    public FlappyLogicManager logic;
    private bool scored = false;

    void Start()
    {
        if (logic == null)
        {
            logic = GameObject.FindGameObjectWithTag("Logic")
                .GetComponent<FlappyLogicManager>();
        }
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.CompareTag("Bird") && !scored)
        {
            logic.addScore(1);
            scored = true;
        }
    }
}
