
using UnityEngine;

public class PipeMoveScript : MonoBehaviour
{
    public float moveSpeed = 5f;
    public float deadZone = -15f;

    private FlappyLogicManager logic;

    void Start()
    {
        GameObject logicObject =
            GameObject.FindGameObjectWithTag("Logic");

        if (logicObject != null)
            logic = logicObject.GetComponent<FlappyLogicManager>();
    }

    void Update()
    {
        if (logic != null && logic.gameIsOver)
            return;

        transform.position += Vector3.left * moveSpeed * Time.deltaTime;

        //Debug.Log("Pipe X: " + transform.position.x + " | Dead Zone: " + deadZone);

        if (transform.position.x < deadZone)
        {
            //Debug.Log("DESTROYING PIPE");
            Destroy(gameObject);
        }
    }
}
