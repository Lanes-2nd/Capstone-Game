
using UnityEngine;
using System.Collections.Generic;

public class NameGenerator : MonoBehaviour
{
    [Header("Name Settings")]
    public int namesPerSide = 5;

    [Header("Available Names")]
    public string[] availableNames =
    {
        "Alex", "Jordan", "Taylor", "Morgan",
        "Riley", "Casey", "Jamie", "Cameron",
        "Drew", "Avery", "Parker", "Quinn",
        "Blake", "Reese", "Logan", "Skyler",
        "Charlie", "Dakota", "Elliot", "Robin",
        "Sam", "Jesse", "Harper", "Emerson",
        "Kendall", "Rowan", "Payton", "Sage",
        "Mason", "Noah", "Olivia", "Emma",
        "Liam", "Sophia", "Lucas", "Mia"
    };

    public void GenerateNames(
        out List<string> leftNames,
        out List<string> rightNames)
    {
        leftNames = new List<string>();
        rightNames = new List<string>();

        List<string> shuffledNames = new List<string>();

        if (availableNames == null)
        {
            Debug.LogError("No available names assigned!");
            return;
        }

        // Remove empty and duplicate names.
        HashSet<string> uniqueNames =
            new HashSet<string>(
                System.StringComparer.OrdinalIgnoreCase
            );

        foreach (string name in availableNames)
        {
            if (!string.IsNullOrWhiteSpace(name))
            {
                string cleanedName = name.Trim();

                if (uniqueNames.Add(cleanedName))
                    shuffledNames.Add(cleanedName);
            }
        }

        int requiredNames = namesPerSide * 2;

        if (shuffledNames.Count < requiredNames)
        {
            Debug.LogError(
                "Not enough unique names! Add more names or reduce namesPerSide."
            );
            return;
        }

        // Randomly shuffle the names.
        for (int i = 0; i < shuffledNames.Count; i++)
        {
            int randomIndex = Random.Range(i, shuffledNames.Count);

            string temporaryName = shuffledNames[i];
            shuffledNames[i] = shuffledNames[randomIndex];
            shuffledNames[randomIndex] = temporaryName;
        }

        // Divide the names between the two sides.
        for (int i = 0; i < namesPerSide; i++)
        {
            leftNames.Add(shuffledNames[i]);
            rightNames.Add(shuffledNames[i + namesPerSide]);
        }
    }
}
