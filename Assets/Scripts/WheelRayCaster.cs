
using UnityEngine;
using UnityEngine.InputSystem;

public class WheelRayCaster : MonoBehaviour
{
    private float maxDistance;
    private float springRate;
    private float damping;
    private Rigidbody carBody;
    private CarData carInfo;
    private Quaternion initialRotation;


    public bool isFront;
    public Transform tire;

    private void Awake()
    {
        carBody = transform.parent.GetComponent<Rigidbody>();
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

        RaycastHit hit;

        if (Physics.Raycast(transform.position, suspensionDirection, out hit, maxDistance))
        {
            Debug.DrawRay(transform.position, suspensionDirection * hit.distance, Color.yellow);

            float velocity = Vector3.Dot(carBody.GetPointVelocity(transform.position), transform.up);
            float compression = (maxDistance - hit.distance) * springRate;

            float totalForce = compression + -damping * velocity;

            carBody.AddForceAtPosition(transform.up * totalForce, transform.position, ForceMode.Force);
        }
        else
        {
            Debug.DrawRay(transform.position, suspensionDirection * maxDistance, Color.green);
        }

        if (isFront)
        {
            transform.localRotation = initialRotation * Quaternion.Euler(0f, carInfo.steeringAngle * leftRight, 0f);
        }
        float velLat = Vector3.Dot(carBody.GetPointVelocity(transform.position), transform.right);
        float velLong = Vector3.Dot(carBody.GetPointVelocity(transform.position), transform.forward);
        float gripForce = -velLat * carInfo.tireGrip;

        carBody.AddForceAtPosition(transform.right * gripForce, transform.position);
        carBody.AddForceAtPosition(transform.forward * (carInfo.speed * forwardBack), transform.position, ForceMode.Acceleration);
        tire.transform.localPosition = transform.localPosition + transform.up * hit.distance;
        tire.transform.localRotation = transform.localRotation;
    }
}
