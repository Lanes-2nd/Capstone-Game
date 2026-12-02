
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
        Debug.Log("Something entered the scoring trigger: " + collision.name);

        if (collision.CompareTag("Player") && !scored)
        {
            Debug.Log("PLAYER SCORED!");

            logic.addScore(1);
            scored = true;
        }
    }
}
