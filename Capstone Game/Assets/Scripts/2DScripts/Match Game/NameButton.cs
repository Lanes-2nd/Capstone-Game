
using UnityEngine;
using UnityEngine.UI;
using TMPro;
using System;

public enum NameSide
{
    Left,
    Right
}

public class NameButton : MonoBehaviour
{
    [Header("Button References")]
    public Button button;
    public TMP_Text nameText;
    public Image backgroundImage;

    [Header("Highlight Settings")]
    public Color normalColor = Color.white;
    public Color selectedColor = new Color(1f, 0.5f, 0.7f);

    public string SelectedName { get; private set; }
    public NameSide Side { get; private set; }

    private Action<NameButton> selectionCallback;
    private bool isSelected;

    public void Initialize(
        string name,
        NameSide side,
        Action<NameButton> callback)
    {
        SelectedName = name;
        Side = side;
        selectionCallback = callback;

        if (nameText != null)
            nameText.text = name;

        if (button != null)
        {
            button.onClick.RemoveListener(OnButtonClicked);
            button.onClick.AddListener(OnButtonClicked);

            // Prevent button tint transitions from overriding
            // the selection highlight colors.
            button.transition = Selectable.Transition.None;
        }

        SetSelected(false);
    }

    void OnButtonClicked()
    {
        if (selectionCallback != null)
            selectionCallback.Invoke(this);
    }

    public void SetSelected(bool selected)
    {
        isSelected = selected;

        if (backgroundImage != null)
        {
            backgroundImage.color =
                isSelected ? selectedColor : normalColor;
        }
    }

    public bool IsSelected()
    {
        return isSelected;
    }
}
