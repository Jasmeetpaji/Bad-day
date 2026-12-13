using UnityEngine;
using UnityEngine.InputSystem;
public class MouseView : MonoBehaviour
{
    public Transform playerBody;
    public float sensitivity = 0.1f;
    private float xRotation = 0f;
    void Start()
    {
        Cursor.lockState = CursorLockMode.Locked;
        Cursor.visible = false;
    }
    void Update()
    {
        if (Mouse.current == null || playerBody == null)
            return;
        Vector2 mouseInput = Mouse.current.delta.ReadValue();
        xRotation -= mouseInput.y * sensitivity;
        xRotation = Mathf.Clamp(xRotation, -85f, 85f);
        transform.localRotation =
            Quaternion.Euler(xRotation, 0f, 0f);
        playerBody.Rotate(
            Vector3.up * mouseInput.x * sensitivity
        );
    }
}