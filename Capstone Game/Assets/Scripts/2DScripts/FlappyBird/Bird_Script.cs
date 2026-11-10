
using UnityEngine;

public class Bird_Script : MonoBehaviour
{
    public Rigidbody2D myRigidbody;
    public Animator birdAnimator;

    public float flapStrength = 10f;

    public FlappyLogicManager logic;
    public bool birdIsAlive = true;

    void Start()
    {
        if (logic == null)
        {
            logic = GameObject.FindGameObjectWithTag("Logic")
                .GetComponent<FlappyLogicManager>();
        }
    }

    void Update()
    {
        if (Input.GetKeyDown(KeyCode.Space) && birdIsAlive)
        {
            myRigidbody.linearVelocity = Vector2.up * flapStrength;

            birdAnimator.SetTrigger("Flap");
        }
    }

    private void OnCollisionEnter2D(Collision2D collision)
    {
        if (!birdIsAlive)
            return;

        birdIsAlive = false;
        logic.gameOver();
    }
}
