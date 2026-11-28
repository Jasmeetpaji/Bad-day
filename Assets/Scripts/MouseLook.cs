using UnityEngine;
using UnityEngine.InputSystem;
public class FirstPersonLook : MonoBehaviour
{
    [Header("Mouse Settings")]
    public float mouseSensitivity = 0.12f;
    public float smoothSpeed = 15f;
    [Header("Camera Limits")]
    public float minPitch = -75f;
    public float maxPitch = 75f;
    [Header("Player Reference")]
    public Transform playerBody;
    private float pitch;
    private float yaw;
    private float targetPitch;
    private float targetYaw;
    private bool cursorLocked = true;
    void Start()
    {
        if (playerBody == null)
        {
            playerBody = transform.parent;
        }
        Cursor.lockState = CursorLockMode.Locked;
        Cursor.visible = false;
        yaw = playerBody.eulerAngles.y;
        targetYaw = yaw;
    }
    void Update()
    {
        HandleCursor();
        if (!cursorLocked || Mouse.current == null)
            return;
        Vector2 mouseDelta = Mouse.current.delta.ReadValue();
        targetYaw += mouseDelta.x * mouseSensitivity;
        targetPitch -= mouseDelta.y * mouseSensitivity;
        targetPitch = Mathf.Clamp(
            targetPitch,
            minPitch,
            maxPitch
        );
    }
    void LateUpdate()
    {
        if (playerBody == null || !cursorLocked)
            return;
        float smoothYaw = Mathf.LerpAngle(
            playerBody.eulerAngles.y,
            targetYaw,
            smoothSpeed * Time.deltaTime
        );
        playerBody.rotation = Quaternion.Euler(
            0f,
            smoothYaw,
            0f
        );
        pitch = Mathf.Lerp(
            pitch,
            targetPitch,
            smoothSpeed * Time.deltaTime
        );
        transform.localRotation = Quaternion.Euler(
            pitch,
            0f,
            0f
        );
    }
    void HandleCursor()
    {
        if (Keyboard.current != null &&
            Keyboard.current.escapeKey.wasPressedThisFrame)
        {
            cursorLocked = false;
            Cursor.lockState = CursorLockMode.None;
            Cursor.visible = true;
        }
        if (Mouse.current != null &&
            Mouse.current.leftButton.wasPressedThisFrame &&
            !cursorLocked)
        {
            cursorLocked = true;
            Cursor.lockState = CursorLockMode.Locked;
            Cursor.visible = false;
        }
    }
}