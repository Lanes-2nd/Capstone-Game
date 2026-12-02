
using UnityEngine;

public class LoveMatchResult : MonoBehaviour
{
    public static int LastGeneratedPercentage { get; private set; }

    public static bool HasGeneratedResult { get; private set; }

    public int GeneratePercentage()
    {
        LastGeneratedPercentage = Random.Range(0, 101);

        HasGeneratedResult = true;

        return LastGeneratedPercentage;
    }

    public void ClearResult()
    {
        LastGeneratedPercentage = 0;
        HasGeneratedResult = false;
    }
}
