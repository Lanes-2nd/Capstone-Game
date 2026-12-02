
using UnityEngine;
using UnityEngine.UI;
using TMPro;
using System.Collections.Generic;

public class LoveMatchManager : MonoBehaviour
{
    [Header("Script References")]
    public NameGenerator nameGenerator;
    public LoveMatchResult loveMatchResult;

    [Header("Name Button Settings")]
    public NameButton nameButtonPrefab;
    public Transform leftNameContainer;
    public Transform rightNameContainer;

    [Header("Match Button")]
    public Button matchButton;

    [Header("Result Display")]
    public TMP_Text resultText;

    private NameButton selectedLeftName;
    private NameButton selectedRightName;

    private List<NameButton> generatedButtons =
        new List<NameButton>();

    void Start()
    {
        if (nameGenerator == null ||
            loveMatchResult == null ||
            nameButtonPrefab == null ||
            leftNameContainer == null ||
            rightNameContainer == null ||
            matchButton == null ||
            resultText == null)
        {
            Debug.LogError(
                "LoveMatchManager is missing one or more references!"
            );
            enabled = false;
            return;
        }

        matchButton.onClick.RemoveListener(GenerateMatch);
        matchButton.onClick.AddListener(GenerateMatch);

        matchButton.interactable = false;
        resultText.text = "";

        GenerateNameButtons();
    }

    void GenerateNameButtons()
    {
        List<string> leftNames;
        List<string> rightNames;

        nameGenerator.GenerateNames(
            out leftNames,
            out rightNames
        );

        if (leftNames.Count == 0 || rightNames.Count == 0)
        {
            Debug.LogError("Could not generate the name lists!");
            return;
        }

        // Create the left column.
        foreach (string name in leftNames)
        {
            CreateNameButton(name, NameSide.Left, leftNameContainer);
        }

        // Create the right column.
        foreach (string name in rightNames)
        {
            CreateNameButton(name, NameSide.Right, rightNameContainer);
        }
    }

    void CreateNameButton(
        string name,
        NameSide side,
        Transform container)
    {
        NameButton newButton = Instantiate(
            nameButtonPrefab,
            container
        );

        newButton.Initialize(
            name,
            side,
            OnNameSelected
        );

        generatedButtons.Add(newButton);
    }

    void OnNameSelected(NameButton clickedButton)
    {
        if (clickedButton.Side == NameSide.Left)
        {
            if (selectedLeftName == clickedButton)
            {
                selectedLeftName.SetSelected(false);
                selectedLeftName = null;
            }
            else
            {
                if (selectedLeftName != null)
                    selectedLeftName.SetSelected(false);

                selectedLeftName = clickedButton;
                selectedLeftName.SetSelected(true);
            }
        }
        else
        {
            if (selectedRightName == clickedButton)
            {
                selectedRightName.SetSelected(false);
                selectedRightName = null;
            }
            else
            {
                if (selectedRightName != null)
                    selectedRightName.SetSelected(false);

                selectedRightName = clickedButton;
                selectedRightName.SetSelected(true);
            }
        }

        // A new selection requires a new match.
        resultText.text = "";
        loveMatchResult.ClearResult();

        matchButton.interactable =
            selectedLeftName != null &&
            selectedRightName != null;
    }

    void GenerateMatch()
    {
        if (selectedLeftName == null ||
            selectedRightName == null)
            return;

        int percentage = loveMatchResult.GeneratePercentage();

        resultText.text =
            selectedLeftName.SelectedName +
            " + " +
            selectedRightName.SelectedName +
            "\nLove Match: " +
            percentage +
            "%";

        Debug.Log(
            "Love Match: " +
            selectedLeftName.SelectedName +
            " + " +
            selectedRightName.SelectedName +
            " = " +
            percentage +
            "%"
        );
    }

    void OnDestroy()
    {
        if (matchButton != null)
            matchButton.onClick.RemoveListener(GenerateMatch);
    }
}
