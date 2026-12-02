
using UnityEngine;
using TMPro;

public class LifeManager : MonoBehaviour
{
    [Header("Life Settings")]
    public int startingLives = 20;

    [Header("UI")]
    public TMP_Text livesText;

    public int CurrentLives { get; private set; }

    public void Initialize(int amount)
    {
        CurrentLives = Mathf.Max(0, amount);
        UpdateUI();

        if (CurrentLives <= 0)
        {
            TowerDefenseManager manager =
                FindFirstObjectByType<TowerDefenseManager>();

            if (manager != null)
                manager.GameOver();
        }
    }

    public void LoseLife(int amount)
    {
        if (amount <= 0 || CurrentLives <= 0)
            return;

        CurrentLives -= amount;
        CurrentLives = Mathf.Max(0, CurrentLives);

        UpdateUI();

        if (CurrentLives <= 0)
        {
            TowerDefenseManager manager =
                FindFirstObjectByType<TowerDefenseManager>();

            if (manager != null)
                manager.GameOver();
        }
    }

    void UpdateUI()
    {
        if (livesText != null)
            livesText.text = "Lives: " + CurrentLives;
    }
}
