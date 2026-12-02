
using UnityEngine;

public class PlayerPaddle : MonoBehaviour
{
    public float moveSpeed = 7f;

    public float upperLimit = 4f;
    public float lowerLimit = -4f;

    private float movement;

    void Update()
    {
        movement = Input.GetAxisRaw("Vertical");
    }

    void FixedUpdate()
    {
        float newY = transform.position.y +
            movement * moveSpeed * Time.fixedDeltaTime;

        newY = Mathf.Clamp(newY, lowerLimit, upperLimit);

        transform.position = new Vector3(
            transform.position.x,
            newY,
            transform.position.z
        );
    }
}
