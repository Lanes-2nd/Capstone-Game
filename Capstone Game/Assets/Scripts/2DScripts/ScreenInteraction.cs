using UnityEngine;
using UnityEngine.InputSystem;

public class ScreenInteraction : MonoBehaviour
{
    public Camera playerCamera;
    public Camera camera2D;

    public float interactionDistance = 5f;

    private void Update()
    {
        if (Mouse.current.leftButton.wasPressedThisFrame)
        {
            Ray ray = playerCamera.ScreenPointToRay(
                Mouse.current.position.ReadValue()
            );

            if (Physics.Raycast(ray, out RaycastHit hit, interactionDistance))
            {
                if (hit.transform == transform)
                {
                    Enter2DWorld();
                }
            }
        }
    }

    private void Enter2DWorld()
    {
        playerCamera.gameObject.SetActive(false);
        camera2D.gameObject.SetActive(true);

        Debug.Log("Entered 2D World!");
    }
}