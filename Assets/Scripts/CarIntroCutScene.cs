using UnityEngine;
using UnityEngine.UI;
using System.Collections;
public class CarIntroCutscene : MonoBehaviour
{
    [Header("Car")]
    public Rigidbody carRigidbody;
    public float drivingSpeed = 12f;
    [Header("Cutscene")]
    public float cutsceneDuration = 10f;
    public float fadeDuration = 2f;
    [Header("Wobble")]
    public float wobbleSpeed = 2f;
    public float yawAmount = 2f;
    public float rollAmount = 1.5f;
    public float pitchAmount = 0.5f;
    [Header("Black Screen")]
    public Image blackScreen;
    private bool cutsceneRunning;
    private bool previousKinematicState;
    private RigidbodyConstraints previousConstraints;
    private Vector3 drivingDirection;
    private Quaternion startingRotation;
    private CarController carController;
    void Start()
    {
        if (carRigidbody == null || blackScreen == null)
        {
            Debug.LogError("Assign the Car Rigidbody and Black Screen Image!");
            enabled = false;
            return;
        }
        carController = carRigidbody.GetComponent<CarController>();
        if (carController != null)
            carController.enabled = false;
        previousKinematicState = carRigidbody.isKinematic;
        previousConstraints = carRigidbody.constraints;
        drivingDirection = -Vector3.ProjectOnPlane(
            carRigidbody.transform.forward,
            Vector3.up
        ).normalized;
        if (drivingDirection.sqrMagnitude < 0.01f)
            drivingDirection = Vector3.back;
        startingRotation = carRigidbody.rotation;
        carRigidbody.isKinematic = true;
        carRigidbody.constraints = RigidbodyConstraints.None;
        blackScreen.gameObject.SetActive(true);
        blackScreen.raycastTarget = true;
        Color color = Color.black;
        color.a = 0f;
        blackScreen.color = color;
        cutsceneRunning = true;
        StartCoroutine(PlayCutscene());
    }
    void FixedUpdate()
    {
        if (!cutsceneRunning)
            return;
        Vector3 movement =
            drivingDirection * drivingSpeed * Time.fixedDeltaTime;
        carRigidbody.MovePosition(
            carRigidbody.position + movement
        );
        float wobble = Mathf.Sin(Time.fixedTime * wobbleSpeed);
        Quaternion wobbleRotation = Quaternion.Euler(
            Mathf.Sin(Time.fixedTime * wobbleSpeed * 0.8f) * pitchAmount,
            wobble * yawAmount,
            wobble * rollAmount
        );
        carRigidbody.MoveRotation(startingRotation * wobbleRotation);
    }
    IEnumerator PlayCutscene()
    {
        yield return new WaitForSeconds(cutsceneDuration);
        cutsceneRunning = false;
        float timer = 0f;
        while (timer < fadeDuration)
        {
            timer += Time.unscaledDeltaTime;
            float alpha = Mathf.Clamp01(timer / fadeDuration);
            blackScreen.color = new Color(0f, 0f, 0f, alpha);
            yield return null;
        }
        blackScreen.color = Color.black;
        carRigidbody.isKinematic = previousKinematicState;
        carRigidbody.constraints = previousConstraints;
        Debug.Log("Cutscene finished - black screen displayed!");
    }
}