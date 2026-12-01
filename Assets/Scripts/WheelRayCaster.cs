using System;
using System.Collections.Generic;
using UnityEngine;
public class WheelRayCaster : MonoBehaviour
{
    bool isSliding;

    float maxDistance, springRate, damping, carWeight, airResistance, speed, r, sideAnglVel;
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
    private float[] slipRatio = new float[21];

    [Header("Tire Settings")]

    public float lateralGripStrength = 1000f;



    private void Awake()
    {
        carBody = transform.parent.GetComponent<Rigidbody>();
        carInfo = transform.parent.GetComponent<CarData>();
        carWeight = carBody.mass;

        slipRatio[0] = 0;
        slipRatio[1] = 1100;
        slipRatio[2] = 2200;
        slipRatio[3] = 3300;
        slipRatio[4] = 4400;
        slipRatio[5] = 5500;
        slipRatio[6] = 5800;
        slipRatio[7] = 5800;
        slipRatio[8] = 5780;
        slipRatio[9] = 5750;
        slipRatio[10] = 5700;
        slipRatio[11] = 5650;
        slipRatio[12] = 5550;
        slipRatio[13] = 5450;
        slipRatio[14] = 5350;
        slipRatio[15] = 5250;
        slipRatio[16] = 5150;
        slipRatio[17] = 5100;
        slipRatio[18] = 5050;
        slipRatio[19] = 5000;
        slipRatio[20] = 5000;

        initialRotation = transform.localRotation;
    }

    private void FixedUpdate()
    {
        tire.localScale = new Vector3(wheelSize * 2, 0.1f, wheelSize * 2);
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

    void Updatetire(float suspenshonDist)
    {
        tire.transform.position = transform.position + transform.up * (-suspenshonDist + tire.localScale.x / 2f);
        tire.transform.up = transform.right;
    }

    void calcWheelAngularVel()
    {
        wheelRotationRAD = Mathf.Abs(speed) / wheelSize;
    }

    void calcSideGrip()
    {
        r = carInfo.WheelBase.x / MathF.Sin(Mathf.Deg2Rad * tire.rotation.eulerAngles.y);
        sideAnglVel = speed / r;

        float alpha = Mathf.Abs(Mathf.Atan2(carBody.linearVelocity.y, carBody.linearVelocity.x) - Mathf.Deg2Rad * tire.rotation.eulerAngles.y);
        float vx = GetVel(MathF.Cos(alpha) * carBody.linearVelocity);
        float vy = GetVel(MathF.Sin(alpha) * carBody.linearVelocity);
        float beta = Mathf.Atan(vy / vx);
        float slpAngle = 0;

        if (isFront)
        {
            float steeringAgnle = Mathf.Abs(transform.rotation.eulerAngles.y - tire.rotation.eulerAngles.y);
            slpAngle = Mathf.Atan((vx + sideAnglVel * carInfo.distFromCGFront) / vy) - steeringAgnle * Mathf.Sign(vy);
        }
        else
        {
            slpAngle = Mathf.Atan((vx + sideAnglVel * carInfo.distFromCGBack) / vy);
        }

        float latForce = lateralGripStrength * alpha;
    }

    float GetVel(Vector3 vec)
    {
        return Mathf.Sqrt(vec.x * vec.x + vec.y * vec.y + vec.z * vec.z);

    }

}

