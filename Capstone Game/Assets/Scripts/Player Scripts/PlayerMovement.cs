using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerMovement : MonoBehaviour
{
    public Transform orientation;

    private float horizontalInput;
    private float verticalInput;

    private void Start()
    {
    }


    private void FixedUpdate()
    {
        Vector3 moveDirection =
            orientation.forward * verticalInput +
            orientation.right * horizontalInput;

        moveDirection.Normalize();

    }
}