
using UnityEngine;

public class PlatformLevelManager : MonoBehaviour
{
    [System.Serializable]
    public class PlatformLevel
    {
        public GameObject levelObject;
        public Transform playerStartPoint;

        public PlatformEnemyOne[] patrolEnemies;
        public PlatformEnemyShooter[] shooterEnemies;
        public StationaryEnemyShooter[] stationaryEnemies;

        public BreakingPlatformScript[] breakingPlatforms;

        public AdvancedMovingPlatform[] movingPlatforms;
    }

    public Transform player;
    public Rigidbody2D playerRb;

    public PlatformLevel[] levels;

    private int currentLevelIndex = 0;

    // Load the level that matches the current in-game day.
    public bool LoadLevelForDay(int currentDay)
    {
        int levelIndex = currentDay - 1;

        if (levelIndex < 0 || levelIndex >= levels.Length)
        {
            Debug.LogWarning("There is no platformer level for Day " + currentDay);
            return false;
        }

        LoadLevel(levelIndex);
        return true;
    }

    public void LoadLevel(int levelIndex)
    {
        if (levelIndex < 0 || levelIndex >= levels.Length)
            return;

        currentLevelIndex = levelIndex;

        foreach (PlatformLevel level in levels)
        {
            if (level.levelObject != null)
                level.levelObject.SetActive(false);
        }

        PlatformLevel currentLevel = levels[currentLevelIndex];

        currentLevel.levelObject.SetActive(true);

        player.position = currentLevel.playerStartPoint.position;

        if (playerRb != null)
        {
            playerRb.linearVelocity = Vector2.zero;
            playerRb.angularVelocity = 0f;
        }

        ResetBreakingPlatforms(currentLevel);
        ResetMovingPlatforms(currentLevel);
    }

    public void RestartLevel()
    {
        if (levels.Length == 0 || currentLevelIndex >= levels.Length)
            return;

        PlatformLevel currentLevel = levels[currentLevelIndex];

        player.position = currentLevel.playerStartPoint.position;

        if (playerRb != null)
        {
            playerRb.linearVelocity = Vector2.zero;
            playerRb.angularVelocity = 0f;
        }

        foreach (PlatformEnemyOne enemy in currentLevel.patrolEnemies)
        {
            if (enemy != null)
                enemy.ResetEnemy();
        }

        foreach (PlatformEnemyShooter enemy in currentLevel.shooterEnemies)
        {
            if (enemy != null)
                enemy.ResetEnemy();
        }

        foreach (StationaryEnemyShooter enemy in currentLevel.stationaryEnemies)
        {
            if (enemy != null)
                enemy.ResetEnemy();
        }

        ResetBreakingPlatforms(currentLevel);
        ResetMovingPlatforms(currentLevel);

        GameObject[] projectiles =
            GameObject.FindGameObjectsWithTag("EnemyProjectile");

        foreach (GameObject projectile in projectiles)
        {
            Destroy(projectile);
        }
    }

    private void ResetBreakingPlatforms(PlatformLevel level)
    {
        foreach (BreakingPlatformScript platform in level.breakingPlatforms)
        {
            if (platform != null)
                platform.ResetPlatform();
        }
    }

    private void ResetMovingPlatforms(PlatformLevel level)
    {
        foreach (AdvancedMovingPlatform platform in level.movingPlatforms)
        {
            if (platform != null)
                platform.ResetPlatform();
        }
    }
}
