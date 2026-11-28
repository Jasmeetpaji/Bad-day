using UnityEngine;
using UnityEngine.InputSystem;
[RequireComponent(typeof(Rigidbody))]
public class CarController : MonoBehaviour
{
    [Header("Engine")]
    public float acceleration = 12f;
    public float maxSpeed = 25f;
    [Header("Braking")]
    public float brakeForce = 20f;
    [Header("Steering")]
    public float steeringSpeed = 75f;
    [Header("Handling")]
    public float lateralGrip = 5f;
    public float normalDrag = 0.5f;
    public float handbrakeDrag = 3f;
    private Rigidbody rb;
    private float throttle;
    private float steering;
    private bool braking;
    private bool handbrake;
    void Awake()
    {
        rb = GetComponent<Rigidbody>();
        rb.mass = 1200f;
        rb.useGravity = true;
        rb.constraints = RigidbodyConstraints.FreezeRotationX |
                         RigidbodyConstraints.FreezeRotationZ;
        rb.interpolation = RigidbodyInterpolation.Interpolate;
        rb.collisionDetectionMode = CollisionDetectionMode.Continuous;
        rb.linearDamping = normalDrag;
        rb.angularDamping = 2f;
    }
    void Update()
    {
        if (Keyboard.current == null)
            return;
        throttle = Keyboard.current.wKey.isPressed ? 1f : 0f;
        braking = Keyboard.current.sKey.isPressed;
        handbrake = Keyboard.current.spaceKey.isPressed;
        steering = 0f;
        if (Keyboard.current.aKey.isPressed)
            steering = -1f;
        if (Keyboard.current.dKey.isPressed)
            steering = 1f;
    }
    void FixedUpdate()
    {
        Drive();
        Brake();
        Steer();
        ApplyGrip();
        rb.linearDamping = handbrake ?
            handbrakeDrag : normalDrag;
    }
    void Drive()
    {
        Vector3 forward = Vector3.ProjectOnPlane(
            transform.forward,
            Vector3.up
        ).normalized;
        float forwardSpeed = Vector3.Dot(
            rb.linearVelocity,
            forward
        );
        if (throttle > 0f && forwardSpeed < maxSpeed)
        {
            rb.AddForce(
                forward * acceleration,
                ForceMode.Acceleration
            );
        }
    }
    void Brake()
    {
        Vector3 forward = Vector3.ProjectOnPlane(
            transform.forward,
            Vector3.up
        ).normalized;
        float forwardSpeed = Vector3.Dot(
            rb.linearVelocity,
            forward
        );
        if (braking && forwardSpeed > 0.1f)
        {
            rb.AddForce(
                -forward * brakeForce,
                ForceMode.Acceleration
            );
        }
    }
    void Steer()
    {
        float speed = rb.linearVelocity.magnitude;
        if (speed < 0.5f)
            return;
        float speedFactor = Mathf.Clamp01(speed / 5f);
        float turn = steering * steeringSpeed *
                     speedFactor * Time.fixedDeltaTime;
        rb.MoveRotation(
            rb.rotation * Quaternion.Euler(0f, turn, 0f)
        );
    }
    void ApplyGrip()
    {
        Vector3 velocity = rb.linearVelocity;
        Vector3 horizontalVelocity = new Vector3(
            velocity.x, 0f, velocity.z
        );
        Vector3 forward = Vector3.ProjectOnPlane(
            transform.forward,
            Vector3.up
        ).normalized;
        Vector3 sideways = Vector3.Cross(Vector3.up, forward);
        float sidewaysSpeed = Vector3.Dot(
            horizontalVelocity,
            sideways
        );
        Vector3 gripForce = -sideways * sidewaysSpeed * lateralGrip;
        rb.AddForce(gripForce, ForceMode.Acceleration);
    }
}