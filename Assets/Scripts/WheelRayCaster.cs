
using UnityEngine;
using UnityEngine.InputSystem;
using static UnityEngine.InputSystem.XR.TrackedPoseDriver;

public class WheelRayCaster : MonoBehaviour
{
    bool isSliding;
    float maxDistance, springRate, damping, carWeight;
    float airResistance;
    float speed;

    private Rigidbody carBody;
    private CarData carInfo;
    private Quaternion initialRotation;

    private float velLat;

    private float normalForce;

    public bool isFront;
    public bool isDrive;
    public float rResistance;
    public Transform tire;

    [Header("Tire Settings")]
    public float lateralGripStrength = 1000f;

    private void Awake()
    {
        carBody = transform.parent.GetComponent<Rigidbody>();
        carInfo = transform.parent.GetComponent<CarData>();
        carWeight = carBody.mass;

        initialRotation = transform.localRotation;
    }

    private void FixedUpdate()
    {
        airResistance = rResistance / 30f;
        maxDistance = carInfo.maxDistance;
        springRate = carInfo.springRate;
        damping = carInfo.damping;

        Vector2 move = carInfo.input.action.ReadValue<Vector2>();

        float forwardBack = -move.y;
        float leftRight = move.x;
        float speed = Mathf.Abs(carBody.linearVelocity.x * carBody.linearVelocity.x +
                                carBody.linearVelocity.y * carBody.linearVelocity.y +
                                carBody.linearVelocity.z * carBody.linearVelocity.z);

        Vector3 suspensionDirection = -transform.up;

        normalForce = 0f;

        RaycastHit hit;

        if (Physics.Raycast(transform.position, suspensionDirection, out hit, maxDistance))
        {
            Debug.DrawRay(transform.position, suspensionDirection * hit.distance, Color.yellow);
            Updatetire(hit.distance);

            float velocity = GetPointVel(transform, -suspensionDirection);
            float compression = (maxDistance - hit.distance) * springRate;
            float totalForce = compression - damping * velocity;
            normalForce = Mathf.Max(0f, totalForce);

            carBody.AddForceAtPosition(transform.up * normalForce, transform.position, ForceMode.Force);
        }
        else
        {
            Updatetire(maxDistance);
            Debug.DrawRay(transform.position, suspensionDirection * maxDistance, Color.green);
            velLat = 0f;
            return;
        }

        if (isFront)
        {
            StereWheel(leftRight);
        }

        if (isDrive)
        {
            DriveWheel(forwardBack);
        }

        float gripForce = CalcSideGripForce();

        //carBody.AddForceAtPosition(transform.right * gripForce * 100, transform.position, ForceMode.Force);


        Debug.DrawRay(transform.position, transform.right * gripForce * 0.01f, isSliding ? Color.red : Color.blue);
    }

    void DriveWheel(float forwardBack)
    {
        Vector3 tractForce = carBody.transform.forward * carInfo.engineForce;
        Vector3 breakForce = carBody.transform.forward * carInfo.breakForce;
        Vector3 drag = airResistance * carBody.linearVelocity * speed;
        Vector3 RR = -rResistance * carBody.linearVelocity;
        Vector3 longForce = Vector3.zero;

        if (forwardBack > 0)
        {
           longForce = tractForce * forwardBack + drag + RR;
        }
        else if (forwardBack < 0)
        {
            longForce = breakForce * forwardBack + drag + RR;

        }

        Vector3 a = longForce / carWeight;

        carBody.AddForceAtPosition(a, transform.position, ForceMode.Acceleration);
    }

    void StereWheel(float leftRight)
    {
        transform.localRotation = initialRotation * Quaternion.Euler(0f, carInfo.steeringAngle * leftRight, 0f);
    }

    float GetPointVel(Transform trans, Vector3 axis)
    {
        return Vector3.Dot(carBody.GetPointVelocity(trans.position), axis);
    }

    float CalcSideGripForce()
    {
        velLat = GetPointVel(transform, transform.right);

        float maxGripForce = lateralGripStrength * normalForce;
        float requestedGrip = -velLat * lateralGripStrength;
        if (Mathf.Abs(requestedGrip) > requestedGrip)
        {
            maxGripForce = 10;
            isSliding = true;
        }

        return Mathf.Clamp(requestedGrip, -maxGripForce, maxGripForce);
    }

    void Updatetire(float suspenshonDist)
    {
        tire.transform.position = transform.position + transform.up * (-suspenshonDist + transform.localScale.x / 2f);
        tire.transform.up = transform.right;
    }
}
