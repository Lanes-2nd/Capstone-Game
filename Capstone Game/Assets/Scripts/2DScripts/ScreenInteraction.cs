
using UnityEngine;
using UnityEngine.InputSystem;

public class ScreenInteraction : MonoBehaviour
{
    public Camera playerCamera;
    public Camera camera2D;

    public GameObject desktop;

    public float interactionDistance = 5f;

    private void Update()
    {
        // Only allow interaction while in the 3D world
        if (!playerCamera.gameObject.activeInHierarchy)
            return;

        if (Mouse.current.leftButton.wasPressedThisFrame)
        {
            Ray ray = playerCamera.ScreenPointToRay(
                Mouse.current.position.ReadValue()
            );

            if (Physics.Raycast(ray, out RaycastHit hit, interactionDistance))
            {
                if (hit.transform == transform || hit.transform.IsChildOf(transform))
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

        desktop.SetActive(true);

        Cursor.lockState = CursorLockMode.None;
        Cursor.visible = true;

        Debug.Log("Entered 2D World!");
    }
}
