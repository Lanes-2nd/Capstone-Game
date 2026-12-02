
using UnityEngine;

public class TowerDefenseManager : MonoBehaviour
{
    [Header("Managers")]
    public EnemySpawner spawner;
    public MoneyManager moneyManager;
    public LifeManager lifeManager;

    [Header("UI Panels")]
    public GameObject victoryPanel;
    public GameObject defeatPanel;

    private int enemiesKilled = 0;
    private int enemiesAlive = 0;
    private bool gameEnded = false;

    private LevelConfiguration levelConfig;

    void Start()
    {
        gameEnded = false;
        enemiesKilled = 0;
        enemiesAlive = 0;

        levelConfig = LevelManager.SelectedLevel;

        if (levelConfig == null)
        {
            Debug.LogError("No level configuration selected!");
            return;
        }

        if (spawner == null || moneyManager == null || lifeManager == null)
        {
            Debug.LogError("TowerDefenseManager is missing a manager reference!");
            return;
        }

        if (victoryPanel != null)
            victoryPanel.SetActive(false);

        if (defeatPanel != null)
            defeatPanel.SetActive(false);

        moneyManager.Initialize(levelConfig.startingMoney);
        lifeManager.Initialize(levelConfig.startingLives);

        spawner.BeginSpawning(levelConfig);
    }

    public void RegisterEnemySpawned()
    {
        if (gameEnded)
            return;

        enemiesAlive++;
    }

    public void RegisterEnemyKilled()
    {
        if (gameEnded)
            return;

        enemiesKilled++;
        RegisterEnemyRemoved();
    }

    public void RegisterEnemyRemoved()
    {
        if (gameEnded)
            return;

        enemiesAlive = Mathf.Max(0, enemiesAlive - 1);

        CheckLevelCompletion();
    }

    void Update()
    {
        CheckLevelCompletion();
    }

    void CheckLevelCompletion()
    {
        if (gameEnded || spawner == null || !spawner.SpawningFinished)
            return;

        // Wait until every spawned enemy has either died or escaped.
        if (enemiesAlive > 0)
            return;

        // Check whether the player reached the required kill count.
        if (enemiesKilled >= levelConfig.requiredKills)
        {
            Victory();
        }
        else
        {
            Defeat();
        }
    }

    void Victory()
    {
        if (gameEnded)
            return;

        gameEnded = true;

        if (victoryPanel != null)
            victoryPanel.SetActive(true);

        Debug.Log("Level completed!");
    }

    void Defeat()
    {
        if (gameEnded)
            return;

        gameEnded = true;

        if (defeatPanel != null)
            defeatPanel.SetActive(true);

        Debug.Log("Level failed! Not enough enemies were defeated.");
    }

    public void GameOver()
    {
        if (gameEnded)
            return;

        gameEnded = true;

        if (defeatPanel != null)
            defeatPanel.SetActive(true);

        Debug.Log("Game Over! You ran out of lives.");
    }

    public void ReturnToWorld()
    {
        if (gameEnded)
            LevelManager.ReturnToWorld();
    }
}
