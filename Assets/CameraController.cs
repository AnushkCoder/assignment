using UnityEngine;
using UnityEngine.InputSystem;

public class CameraController : MonoBehaviour
{
    public float moveSpeed = 5f;
    public float rotationSpeed = 3f;

    private float yaw = 0f;
    private float pitch = 0f;

    void Start()
    {
        Cursor.lockState = CursorLockMode.Locked;
    }

    void Update()
    {
        Keyboard keyboard = Keyboard.current;
        Mouse mouse = Mouse.current;

        // Mouse look
        Vector2 mouseDelta = mouse != null ? mouse.delta.ReadValue() : Vector2.zero;
        yaw += mouseDelta.x * rotationSpeed;
        pitch -= mouseDelta.y * rotationSpeed;
        pitch = Mathf.Clamp(pitch, -80f, 80f);
        transform.eulerAngles = new Vector3(pitch, yaw, 0f);

        // Arrow keys to MOVE (not rotate)
        float h = 0f;
        float forward = 0f;
        if (keyboard != null && keyboard.leftArrowKey.isPressed) h = -1f;       // strafe left
        if (keyboard != null && keyboard.rightArrowKey.isPressed) h = 1f;       // strafe right
        if (keyboard != null && keyboard.upArrowKey.isPressed) forward = 1f;    // move forward
        if (keyboard != null && keyboard.downArrowKey.isPressed) forward = -1f; // move backward

        // M and N to also move forward/backward
        if (keyboard != null && keyboard.mKey.isPressed) forward = 1f;
        if (keyboard != null && keyboard.nKey.isPressed) forward = -1f;

        // Apply movement relative to where camera is facing
        Vector3 move = transform.right * h 
                     + transform.forward * forward;
        transform.position += move * moveSpeed * Time.deltaTime;

        // Unlock cursor with Escape
        if (keyboard != null && keyboard.escapeKey.wasPressedThisFrame)
            Cursor.lockState = CursorLockMode.None;
    }
}