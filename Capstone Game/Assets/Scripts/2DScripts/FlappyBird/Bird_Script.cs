
using System.Collections;
using UnityEngine;

public class Bird_Script : MonoBehaviour
{
    [Header("Bird Components")]
    public Rigidbody2D myRigidbody;
    public Animator birdAnimator;
    public FlappyLogicManager logic;

    [Header("Movement")]
    public float flapStrength = 10f;
    public float normalGravity = 2f;

    [Header("Introduction")]
    public float introductionTime = 5f;
    public float restartIntroductionTime = 3f;
    public float flapAnimationInterval = 0.4f;

    public bool birdIsAlive = true;

    private bool canControlBird = false;
    private Vector3 startingPosition;
    private Quaternion startingRotation;
    private Coroutine introductionCoroutine;

    private void Awake()
    {
        startingPosition = transform.position;
        startingRotation = transform.rotation;
    }

    private void OnEnable()
    {
        if (myRigidbody == null)
            myRigidbody = GetComponent<Rigidbody2D>();

        if (logic == null)
        {
            GameObject logicObject = GameObject.FindGameObjectWithTag("Logic");

            if (logicObject != null)
                logic = logicObject.GetComponent<FlappyLogicManager>();
        }

        ResetBird(introductionTime);
    }

    private void OnDisable()
    {
        if (introductionCoroutine != null)
            StopCoroutine(introductionCoroutine);
    }

    public void ResetBird(float delay)
    {
        if (introductionCoroutine != null)
            StopCoroutine(introductionCoroutine);

        transform.position = startingPosition;
        transform.rotation = startingRotation;

        myRigidbody.linearVelocity = Vector2.zero;
        myRigidbody.angularVelocity = 0f;
        myRigidbody.gravityScale = 0f;

        birdIsAlive = true;
        canControlBird = false;

        introductionCoroutine = StartCoroutine(BirdIntroduction(delay));
    }

    IEnumerator BirdIntroduction(float delay)
    {
        float timer = 0f;

        while (timer < delay)
        {
            if (birdAnimator != null)
                birdAnimator.SetTrigger("Flap");

            yield return new WaitForSeconds(flapAnimationInterval);
            timer += flapAnimationInterval;
        }

        myRigidbody.linearVelocity = Vector2.zero;
        myRigidbody.gravityScale = normalGravity;

        canControlBird = true;
        introductionCoroutine = null;
    }

    void Update()
    {
        if (Input.GetKeyDown(KeyCode.Space) &&
            birdIsAlive && canControlBird)
        {
            myRigidbody.linearVelocity = Vector2.up * flapStrength;

            if (birdAnimator != null)
                birdAnimator.SetTrigger("Flap");
        }
    }

    private void OnCollisionEnter2D(Collision2D collision)
    {
        if (!birdIsAlive)
            return;

        birdIsAlive = false;
        canControlBird = false;

        if (logic != null)
            logic.gameOver();
    }

    public void StopBird()
    {
        birdIsAlive = false;
        canControlBird = false;

        myRigidbody.linearVelocity = Vector2.zero;
        myRigidbody.angularVelocity = 0f;
        myRigidbody.gravityScale = 0f;
    }
}
