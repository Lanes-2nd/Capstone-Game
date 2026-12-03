
using UnityEngine;
using UnityEngine.UI;

public class ComputerManager : MonoBehaviour
{
    [System.Serializable]
    public class MinigameSettings
    {
        public string gameName;
        public GameObject gameObject;
        public Button gameButton;

        [Min(1)]
        public int unlockDay = 1;

        [HideInInspector]
        public bool completed;
    }

    [Header("Desktop")]
    public GameObject desktop;

    [Header("Minigames")]
    public MinigameSettings flappyBirdSettings;
    public MinigameSettings platformerSettings;
    public MinigameSettings towerDefenseSettings;
    public MinigameSettings snakeSettings;
    public MinigameSettings pongSettings;

    [Header("Cameras")]
    public Camera playerCamera;
    public Camera computerCamera;
    public Camera FlappyCamera;
    public Camera platformerCamera;
    public Camera pongCamera;
    public Camera snakeCamera;

    [Header("Day Settings")]
    public int currentDay = 1;

    private GameObject currentMinigame;

    public PlatformLevelManager platformLevelManager;

    private void Start()
    {
        RefreshMinigameButtons();
    }

    // OPEN MINIGAMES

    public void OpenFlappyBird()
    {
        TryOpenMinigame(flappyBirdSettings);
    }

    public void OpenPlatformer()
    {
        if (currentDay >= platformerSettings.unlockDay &&
            !platformerSettings.completed)
        {
            if (platformLevelManager == null)
            {
                Debug.LogError("PlatformLevelManager is not assigned!");
                return;
            }

            if (!platformLevelManager.LoadLevelForDay(currentDay))
                return;
        }

        TryOpenMinigame(platformerSettings);
    }

    public void TowerDefense()
    {
        TryOpenMinigame(towerDefenseSettings);
    }

    public void Snake()
    {
        TryOpenMinigame(snakeSettings);
    }

    public void OpenPong()
    {
        TryOpenMinigame(pongSettings);
    }

    private void TryOpenMinigame(MinigameSettings settings)
    {
        if (settings == null || settings.gameObject == null)
            return;

        if (currentDay < settings.unlockDay)
        {
            Debug.Log(settings.gameName + " is not unlocked yet!");
            return;
        }

        if (settings.completed)
        {
            Debug.Log(settings.gameName + " is already completed today!");
            return;
        }

        OpenMinigame(settings.gameObject);
    }

    private void OpenMinigame(GameObject game)
    {
        desktop.SetActive(false);

        flappyBirdSettings.gameObject.SetActive(false);
        platformerSettings.gameObject.SetActive(false);
        towerDefenseSettings.gameObject.SetActive(false);
        snakeSettings.gameObject.SetActive(false);
        pongSettings.gameObject.SetActive(false);

        computerCamera.gameObject.SetActive(false);
        FlappyCamera.gameObject.SetActive(false);
        platformerCamera.gameObject.SetActive(false);
        pongCamera.gameObject.SetActive(false);
        snakeCamera.gameObject.SetActive(false);

        currentMinigame = game;
        currentMinigame.SetActive(true);

        if (game == platformerSettings.gameObject)
        {
            platformerCamera.gameObject.SetActive(true);
        }
        else if (game == pongSettings.gameObject)
        {
            pongCamera.gameObject.SetActive(true);
        }
        else if (game == snakeSettings.gameObject)
        {
            snakeCamera.gameObject.SetActive(true);
        }
        else
        {
            FlappyCamera.gameObject.SetActive(true);
        }
    }

    // COMPLETE MINIGAMES

    public void CompleteFlappyBird()
    {
        CompleteMinigame(flappyBirdSettings);
    }

    public void CompletePlatformer()
    {
        CompleteMinigame(platformerSettings);
    }

    public void CompleteTowerDefense()
    {
        CompleteMinigame(towerDefenseSettings);
    }

    public void CompleteSnake()
    {
        CompleteMinigame(snakeSettings);
    }

    public void CompletePong()
    {
        CompleteMinigame(pongSettings);
    }

    private void CompleteMinigame(MinigameSettings settings)
    {
        if (settings == null)
            return;

        settings.completed = true;
        RefreshMinigameButtons();

        Debug.Log(settings.gameName + " completed for Day " + currentDay);
    }

    // DAY SYSTEM

    public void SetCurrentDay(int newDay)
    {
        if (newDay <= currentDay)
            return;

        currentDay = newDay;

        flappyBirdSettings.completed = false;
        platformerSettings.completed = false;
        towerDefenseSettings.completed = false;
        snakeSettings.completed = false;
        pongSettings.completed = false;

        RefreshMinigameButtons();

        Debug.Log("Welcome to Day " + currentDay);
    }

    // BUTTON AVAILABILITY

    private void RefreshMinigameButtons()
    {
        UpdateButton(flappyBirdSettings);
        UpdateButton(platformerSettings);
        UpdateButton(towerDefenseSettings);
        UpdateButton(snakeSettings);
        UpdateButton(pongSettings);
    }

    private void UpdateButton(MinigameSettings settings)
    {
        if (settings == null || settings.gameButton == null)
            return;

        bool unlocked = currentDay >= settings.unlockDay;
        bool available = unlocked && !settings.completed;

        settings.gameButton.interactable = available;
    }

    // TURN OFF ALL MINIGAME CAMERAS

    private void TurnOffMinigameCameras()
    {
        FlappyCamera.gameObject.SetActive(false);
        platformerCamera.gameObject.SetActive(false);
        pongCamera.gameObject.SetActive(false);
        snakeCamera.gameObject.SetActive(false);
    }

    // RETURN TO DESKTOP

    public void ReturnToDesktop()
    {
        if (currentMinigame != null)
        {
            currentMinigame.SetActive(false);
            currentMinigame = null;
        }

        TurnOffMinigameCameras();

        computerCamera.gameObject.SetActive(true);
        desktop.SetActive(true);
    }

    // EXIT COMPUTER

    public void ExitComputer()
    {
        if (currentMinigame != null)
        {
            currentMinigame.SetActive(false);
            currentMinigame = null;
        }

        desktop.SetActive(false);

        computerCamera.gameObject.SetActive(false);
        TurnOffMinigameCameras();

        playerCamera.gameObject.SetActive(true);

        Cursor.lockState = CursorLockMode.Locked;
        Cursor.visible = false;

        Debug.Log("Exited Computer!");
    }
}
