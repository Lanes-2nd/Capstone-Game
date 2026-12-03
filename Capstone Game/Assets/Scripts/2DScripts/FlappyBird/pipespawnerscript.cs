
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PipeSpawnerScript : MonoBehaviour
{
    public GameObject pipe;

    [Header("Spawning")]
    public float spawnRate = 2f;
    public float startDelay = 5f;
    public float restartDelay = 3f;

    [Header("Pipe Height")]
    public float minY = -10f;
    public float maxY = -3.8f;

    public FlappyLogicManager logic;

    private Coroutine spawnCoroutine;
    private List<GameObject> spawnedPipes = new List<GameObject>();

    private void OnEnable()
    {
        if (logic == null)
        {
            GameObject logicObject =
                GameObject.FindGameObjectWithTag("Logic");

            if (logicObject != null)
                logic = logicObject.GetComponent<FlappyLogicManager>();
        }

        StartSpawning(startDelay);
    }

    private void OnDisable()
    {
        StopSpawning();
    }

    public void RestartSpawning()
    {
        StopSpawning();

        foreach (GameObject spawnedPipe in spawnedPipes)
        {
            if (spawnedPipe != null)
                Destroy(spawnedPipe);
        }

        spawnedPipes.Clear();

        StartSpawning(restartDelay);
    }

    void StartSpawning(float delay)
    {
        StopSpawning();
        spawnCoroutine = StartCoroutine(SpawnPipes(delay));
    }

    void StopSpawning()
    {
        if (spawnCoroutine != null)
        {
            StopCoroutine(spawnCoroutine);
            spawnCoroutine = null;
        }
    }

    IEnumerator SpawnPipes(float delay)
    {
        yield return new WaitForSeconds(delay);

        while (logic != null && !logic.gameIsOver)
        {
            SpawnPipe();

            yield return new WaitForSeconds(spawnRate);
        }

        spawnCoroutine = null;
    }

    void SpawnPipe()
    {
        float randomY = Random.Range(minY, maxY);

        Vector3 spawnPosition = new Vector3(
            transform.position.x,
            randomY,
            transform.position.z
        );

        GameObject newPipe = Instantiate(
        pipe,
        spawnPosition,
        Quaternion.Euler(0f, 0f, 90f)
);

        PipeScoreScript scoreScript =
            newPipe.GetComponentInChildren<PipeScoreScript>();

        if (scoreScript != null)
        {
            scoreScript.logic = logic;
        }

        spawnedPipes.Add(newPipe);
    }
}
