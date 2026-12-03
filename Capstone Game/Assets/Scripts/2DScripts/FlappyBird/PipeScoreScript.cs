
using UnityEngine;

public class PipeScoreScript : MonoBehaviour
{
    public FlappyLogicManager logic;

    private bool scored = false;

    private void OnEnable()
    {
        scored = false;

        if (logic == null)
        {
            GameObject logicObject =
                GameObject.FindGameObjectWithTag("Logic");

            if (logicObject != null)
                logic = logicObject.GetComponent<FlappyLogicManager>();
        }
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (!collision.CompareTag("Player") || scored)
            return;

        if (logic == null)
        {
            Debug.LogError("Pipe trigger could not find FlappyLogicManager!");
            return;
        }

        logic.addScore(1);
        scored = true;
    }
}
