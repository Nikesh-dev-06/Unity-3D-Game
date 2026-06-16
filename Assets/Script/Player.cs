using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerMovement : MonoBehaviour
{
    public float speed = 1f;

    void Update()
    {
        float moveX = 0f;
        float moveZ = 0f;

        if (Keyboard.current.leftArrowKey.isPressed)
        {
            moveX = -1f;
        }

        if (Keyboard.current.rightArrowKey.isPressed)
        {
            moveX = 1f;
        }

        if (Keyboard.current.upArrowKey.isPressed)
        {
            moveZ = 1f;
        }

        if (Keyboard.current.downArrowKey.isPressed)
        {
            moveZ = -1f;
        }

        Vector3 movement = new Vector3(moveX, 0, moveZ);
        transform.Translate(movement * speed * Time.deltaTime);
    }
}