
using UnityEngine;
using UnityEngine.InputSystem;

public class WheelRayCaster : MonoBehaviour
{
    private bool isSliding;
    private float maxDistance;
    private float springRate;
    private float damping;
    private float carWeight;

    private Rigidbody carBody;
    private CarData carInfo;
    private Quaternion initialRotation;

    private float velLat;
    private float velLatOld;
    private float velLong;

    private float normalForce;

    public bool isFront;
    public bool isDrive;
    public Transform tire;

    [Header("Tire Settings")]
    public float lateralGripStrength = 1000f;

    private void Awake()
    {
        carBody = transform.parent.GetComponent<Rigidbody>();
        carWeight = carBody.mass;
        carInfo = transform.parent.GetComponent<CarData>();

        initialRotation = transform.localRotation;
    }

    private void FixedUpdate()
    {
        maxDistance = carInfo.maxDistance;
        springRate = carInfo.springRate;
        damping = carInfo.damping;

        Vector2 move = carInfo.input.action.ReadValue<Vector2>();

        float forwardBack = -move.y;
        float leftRight = move.x;

        Vector3 suspensionDirection = -transform.up;

        normalForce = 0f;

        RaycastHit hit;

        if (Physics.Raycast(transform.position, suspensionDirection, out hit, maxDistance))
        {
            Debug.DrawRay(transform.position, suspensionDirection * hit.distance, Color.yellow);
            float velocity = Vector3.Dot(carBody.GetPointVelocity(transform.position), transform.up);
            float compression = (maxDistance - hit.distance) * springRate;
            float totalForce = compression - damping * velocity;
            normalForce = Mathf.Max(0f, totalForce);

            carBody.AddForceAtPosition(transform.up * normalForce, transform.position, ForceMode.Force);
        }
        else
        {
            Debug.DrawRay(transform.position, suspensionDirection * maxDistance, Color.green);
            velLatOld = 0f;
            velLat = 0f;
            return;
        }

        if (isFront)
        {
            transform.localRotation = initialRotation * Quaternion.Euler(0f, carInfo.steeringAngle * leftRight, 0f);
        }

        velLatOld = velLat;
        velLat = Vector3.Dot(carBody.GetPointVelocity(transform.position), transform.right);

        if (isDrive)
        {
            carBody.AddForceAtPosition(transform.forward * (carInfo.speed * forwardBack * Time.deltaTime * 100), transform.position, ForceMode.Acceleration);
        }
        if (carBody.linearVelocity != Vector3.zero)
        {
            carBody.AddForce(transform.forward * 10 * Time.deltaTime, ForceMode.Acceleration);
        }

        float maxGripForce = lateralGripStrength * normalForce;
        float requestedGrip = -velLat * lateralGripStrength;
        float gripRatio;
        if (maxGripForce > 0f)
        {
            gripRatio = Mathf.Abs(requestedGrip) / maxGripForce;
        }
        else
        {
            gripRatio = 0f;
        }
        isSliding = gripRatio > 1f;

        float gripForce = Mathf.Clamp(requestedGrip, -maxGripForce, maxGripForce);

        carBody.AddForceAtPosition(transform.right * gripForce * 100 * Time.deltaTime, transform.position, ForceMode.Force);

        Debug.DrawRay(transform.position, transform.right * gripForce * 0.001f, isSliding ? Color.red : Color.blue);
    }
}
