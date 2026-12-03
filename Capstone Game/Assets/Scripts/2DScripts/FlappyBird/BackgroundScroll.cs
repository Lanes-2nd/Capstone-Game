
using UnityEngine;

public class BackgroundScroll : MonoBehaviour
{
    public float scrollSpeed = 2f;
    public float backgroundWidth = 20f;

    private Vector3 startingPosition;
    private FlappyLogicManager logic;

    void Start()
    {
        startingPosition = transform.position;

        GameObject logicObject =
            GameObject.FindGameObjectWithTag("Logic");

        if (logicObject != null)
            logic = logicObject.GetComponent<FlappyLogicManager>();
    }

    void Update()
    {
        if (logic != null && logic.gameIsOver)
            return;

        transform.position +=
            Vector3.left * scrollSpeed * Time.deltaTime;

        if (transform.position.x <= startingPosition.x - backgroundWidth)
        {
            transform.position +=
                Vector3.right * backgroundWidth * 2f;
        }
    }

    public void ResetBackground()
    {
        transform.position = startingPosition;
    }
}
