
using UnityEngine;
using TMPro;

public class MoneyManager : MonoBehaviour
{
    [Header("Money Settings")]
    public int startingMoney = 500;

    [Header("UI")]
    public TMP_Text moneyText;

    public int CurrentMoney { get; private set; }

    public void Initialize(int amount)
    {
        SetMoney(amount);
    }

    public void AddMoney(int amount)
    {
        if (amount <= 0)
            return;

        CurrentMoney += amount;
        UpdateUI();
    }

    public bool SpendMoney(int amount)
    {
        if (amount <= 0)
            return false;

        if (CurrentMoney < amount)
            return false;

        CurrentMoney -= amount;
        UpdateUI();

        return true;
    }

    void SetMoney(int amount)
    {
        CurrentMoney = Mathf.Max(0, amount);
        UpdateUI();
    }

    void UpdateUI()
    {
        if (moneyText != null)
            moneyText.text = "$" + CurrentMoney;
    }
}
