using UnityEngine;
using UnityEngine.InputSystem;
public class CameraSwitcher : MonoBehaviour
{
    [Header("Cameras")]
    public Camera firstPersonCamera;
    public Camera thirdPersonCamera;
    public Camera frontCamera;
    [Header("Current Camera")]
    public int currentCamera = 0;
    void Start()
    {
        SwitchCamera(currentCamera);
    }
    void Update()
    {
        if (Keyboard.current == null)
            return;
        if (Keyboard.current.digit1Key.wasPressedThisFrame)
            SwitchCamera(0);
        if (Keyboard.current.digit2Key.wasPressedThisFrame)
            SwitchCamera(1);
        if (Keyboard.current.digit3Key.wasPressedThisFrame)
            SwitchCamera(2);
    }
    public void SwitchCamera(int cameraIndex)
    {
        currentCamera = cameraIndex;
        firstPersonCamera.gameObject.SetActive(cameraIndex == 0);
        thirdPersonCamera.gameObject.SetActive(cameraIndex == 1);
        frontCamera.gameObject.SetActive(cameraIndex == 2);
    }
}