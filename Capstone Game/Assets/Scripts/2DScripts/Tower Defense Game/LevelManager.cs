
using UnityEngine;
using UnityEngine.SceneManagement;

public static class LevelManager
{
    public static LevelConfiguration SelectedLevel;

    public static string WorldSceneName = "Main3DWorld";

    public static void StartLevel(LevelConfiguration configuration)
    {
        SelectedLevel = configuration;

        SceneManager.LoadScene(configuration.sceneName);
    }

    public static void ReturnToWorld()
    {
        SceneManager.LoadScene(WorldSceneName);
    }
}
