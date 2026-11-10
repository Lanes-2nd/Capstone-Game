using UnityEngine;

public class PipeSpawnerScript : MonoBehaviour
{
    public GameObject pipe;

    public float spawnRate = 2f;
    private float timer = 0f;

    public float minY = -10f;
    public float maxY = -3.8f;

    public FlappyLogicManager logic;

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

        //if (logic.gameIsOver)
        //return;


        timer += Time.deltaTime;

        if (timer >= spawnRate)
        {
            spawnPipe();
            timer = 0f;
        }
    }

    void spawnPipe()
    {
        float randomY = Random.Range(minY, maxY);

        Instantiate(
            pipe,
            new Vector3(
                transform.position.x,
                randomY,
                transform.position.z
            ),
            transform.rotation
        );
    }
}
