using UnityEngine;
using UnityEngine.InputSystem;
public class FirstPersonLook : MonoBehaviour
{
    [Header("Mouse Settings")]
    public float mouseSensitivity = 0.12f;
    public float minPitch = -75f;
    public float maxPitch = 75f;
    private float pitch;
    private float yaw;
    void Start()
    {
        Vector3 startingAngles = transform.localEulerAngles;
        yaw = startingAngles.y;
        pitch = startingAngles.x;
        if (pitch > 180f)
            pitch -= 360f;
        Cursor.lockState = CursorLockMode.Locked;
        Cursor.visible = false;
    }
    void Update()
    {
        if (Mouse.current == null)
            return;
        if (Cursor.lockState == CursorLockMode.Locked)
        {
            Vector2 mouse = Mouse.current.delta.ReadValue();
            yaw += mouse.x * mouseSensitivity;
            pitch -= mouse.y * mouseSensitivity;
            pitch = Mathf.Clamp(pitch, minPitch, maxPitch);
            transform.localRotation =
                Quaternion.Euler(pitch, yaw, 0f);
        }
        if (Keyboard.current != null &&
            Keyboard.current.escapeKey.wasPressedThisFrame)
        {
            Cursor.lockState = CursorLockMode.None;
            Cursor.visible = true;
        }
        if (Mouse.current.leftButton.wasPressedThisFrame)
        {
            Cursor.lockState = CursorLockMode.Locked;
            Cursor.visible = false;
        }
    }
}