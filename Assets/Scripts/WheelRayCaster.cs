
using System;
using System.Collections.Generic;
using Unity.VisualScripting;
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

    private float velLat, normalForce, wheelRotationRAD;

    public bool isFront;
    public bool isDrive;
    public float rResistance;
    public float wheelSize;
    public float tractionConstant;
    public Transform tire;
    private Dictionary<float, float> slipRatio;

    [Header("Tire Settings")]
    public float lateralGripStrength = 1000f;

    private void Awake()
    {
        carBody = transform.parent.GetComponent<Rigidbody>();
        carInfo = transform.parent.GetComponent<CarData>();
        carWeight = carBody.mass;

        slipRatio = new Dictionary<float, float>();
        slipRatio[0f] = 0;
        slipRatio[0.01f] = 1100;
        slipRatio[0.02f] = 2200;
        slipRatio[0.03f] = 3300;
        slipRatio[0.04f] = 4400;
        slipRatio[0.05f] = 5500;
        slipRatio[0.06f] = 5800;
        slipRatio[0.07f] = 5800;
        slipRatio[0.08f] = 5780;
        slipRatio[0.09f] = 5750;
        slipRatio[0.10f] = 5700;
        slipRatio[0.11f] = 5650;
        slipRatio[0.12f] = 5550;
        slipRatio[0.13f] = 5450;
        slipRatio[0.14f] = 5350;
        slipRatio[0.15f] = 5250;
        slipRatio[0.16f] = 5150;
        slipRatio[0.17f] = 5100;
        slipRatio[0.18f] = 5050;
        slipRatio[0.19f] = 5000;
        slipRatio[0.20f] = 5000;

        initialRotation = transform.localRotation;
    }

    private void FixedUpdate()
    {
        tire.localScale = new Vector3(wheelSize, 0.1f, wheelSize);
        airResistance = rResistance / 30f;
        maxDistance = carInfo.maxDistance;
        springRate = carInfo.springRate;
        damping = carInfo.damping;

        Vector2 move = carInfo.input.action.ReadValue<Vector2>();

        float forwardBack = -move.y;
        float leftRight = move.x;
        speed = Mathf.Sqrt(carBody.linearVelocity.x * carBody.linearVelocity.x +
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
        calcWheelAngularVel();
        int currRPM = (int)(wheelRotationRAD * carInfo.GetGearRatio() * carInfo.diffRatio * (60 / (2 * Mathf.PI)));
        currRPM = Mathf.Clamp(currRPM, 1000, 6000);

        Vector3 tractForce = carBody.transform.forward;
        Vector3 breakForce = carBody.transform.forward * carInfo.breakForce;
        Vector3 drag = -airResistance * carBody.linearVelocity * speed;
        Vector3 RR = -rResistance * carBody.linearVelocity;
        Vector3 longForce = Vector3.zero;

        if (forwardBack < 0)
        {
            float driveTorque = (forwardBack * carInfo.getTorque(currRPM)) * carInfo.GetGearRatio() * carInfo.diffRatio;
            longForce = tractForce * driveTorque / wheelSize + drag + RR;
        }
        else if (forwardBack > 0)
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

    float calcSlipAndTract()
    {
        float slipRatio = MathF.Round((wheelRotationRAD * wheelSize - speed) / speed, 2);

        slipRatio = Mathf.Clamp(slipRatio, -0.2f, 0.2f);
        return tractionConstant * slipRatio;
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
    void calcWheelAngularVel()
    {
        wheelRotationRAD = Mathf.Abs(speed) / wheelSize;
    }
}
