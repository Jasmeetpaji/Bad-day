using UnityEngine;
using UnityEngine.InputSystem;
[RequireComponent(typeof(Rigidbody))]
public class PlayerMovement : MonoBehaviour
{
    [Header("Engine")]
    public float acceleration = 18f;
    public float maxSpeed = 30f;
    [Header("Steering")]
    public float steeringSpeed = 100f;
    public float steeringAtLowSpeed = 0.3f;
    [Header("Braking")]
    public float brakeForce = 30f;
    public float normalDrag = 0.5f;
    public float handbrakeDrag = 3f;
    [Header("Vehicle Handling")]
    public float lateralGrip = 5f;
    private Rigidbody rb;
    private float throttleInput;
    private float steeringInput;
    private bool brakeInput;
    private bool handbrakeInput;
    void Awake()
    {
        rb = GetComponent<Rigidbody>();
        rb.mass = 1000f;
        rb.useGravity = true;
        rb.isKinematic = false;
        rb.interpolation = RigidbodyInterpolation.Interpolate;
        rb.collisionDetectionMode = CollisionDetectionMode.Continuous;
        rb.constraints = RigidbodyConstraints.FreezeRotationX |
                         RigidbodyConstraints.FreezeRotationZ;
        rb.linearDamping = normalDrag;
        rb.angularDamping = 2f;
    }
    void Update()
    {
        if (Keyboard.current == null)
            return;
        throttleInput = Keyboard.current.wKey.isPressed ? 1f : 0f;
        brakeInput = Keyboard.current.sKey.isPressed;
        steeringInput = 0f;
        if (Keyboard.current.aKey.isPressed)
            steeringInput = -1f;
        if (Keyboard.current.dKey.isPressed)
            steeringInput = 1f;
        handbrakeInput = Keyboard.current.spaceKey.isPressed;
    }
    void FixedUpdate()
    {
        Drive();
        Steer();
        ApplyBrakes();
        ApplyLateralGrip();
        rb.linearDamping = handbrakeInput ?
            handbrakeDrag : normalDrag;
    }
    void Drive()
    {
        float forwardSpeed = Vector3.Dot(
            rb.linearVelocity,
            transform.forward
        );
        if (throttleInput > 0f && forwardSpeed < maxSpeed)
        {
            rb.AddForce(
                transform.forward * acceleration,
                ForceMode.Acceleration
            );
        }
    }
    void Steer()
    {
        float speed = rb.linearVelocity.magnitude;
        if (speed < 0.5f)
            return;
        float speedFactor = Mathf.Clamp01(speed / 6f);
        float turnAmount =
            steeringInput *
            steeringSpeed *
            Mathf.Max(steeringAtLowSpeed, speedFactor) *
            Time.fixedDeltaTime;
        rb.MoveRotation(
            rb.rotation * Quaternion.Euler(0f, turnAmount, 0f)
        );
    }
    void ApplyBrakes()
    {
        float forwardSpeed = Vector3.Dot(
            rb.linearVelocity,
            transform.forward
        );
        if (brakeInput && forwardSpeed > 0.1f)
        {
            rb.AddForce(
                -transform.forward * brakeForce,
                ForceMode.Acceleration
            );
        }
    }
    void ApplyLateralGrip()
    {
        Vector3 localVelocity =
            transform.InverseTransformDirection(rb.linearVelocity);
        localVelocity.x = Mathf.Lerp(
            localVelocity.x,
            0f,
            lateralGrip * Time.fixedDeltaTime
        );
        rb.linearVelocity =
            transform.TransformDirection(localVelocity);
    }
}