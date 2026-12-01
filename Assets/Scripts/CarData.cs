using NUnit.Framework;
using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;

public class CarData : MonoBehaviour
{
    public float maxDistance;
    public float springRate;
    public float damping;
    public float breakForce;
    public float steeringAngle;
    public float tireSideGrip;
    public float diffRatio;

    public InputActionReference input;
    public DisplayData display;

    public List<float> GearRatios;
    private Dictionary<float, float> TorqueCurve;
    public int currGear = 1;
    public int driveWheelCount = 2;
    public Vector2 WheelBase;
    public float distFromCGFront;
    public float distFromCGBack;
    private void Start()
    {
        TorqueCurve = new Dictionary<float, float>();

        TorqueCurve[1000] = 395;
        TorqueCurve[1500] = 420;
        TorqueCurve[2000] = 435;
        TorqueCurve[2500] = 445;
        TorqueCurve[3000] = 455;
        TorqueCurve[3500] = 465;
        TorqueCurve[4000] = 475;
        TorqueCurve[4500] = 475;
        TorqueCurve[5000] = 470;
        TorqueCurve[5500] = 440;
        TorqueCurve[6000] = 390;

        WheelBase = new Vector2(MathF.Abs(transform.Find("FLRaycast").transform.localPosition.z - transform.Find("FRRaycast").transform.localPosition.z),
                                MathF.Abs(transform.Find("FLRaycast").transform.localPosition.x - transform.Find("BLRaycast").transform.localPosition.x));
        distFromCGFront = GetVel(GetComponent<Rigidbody>().centerOfMass - (transform.Find("FLRaycast").transform.position + transform.Find("FRRaycast").transform.position) / 2);
        distFromCGBack = GetVel(GetComponent<Rigidbody>().centerOfMass - (transform.Find("BLRaycast").transform.position + transform.Find("BRRaycast").transform.position) / 2);
    }

    private void FixedUpdate()
    {
        display.DisplaySpeed(GetComponent<Rigidbody>().linearVelocity);
    }

    public float getTorque(int RPM)
    {
        int temp = RPM / 500;
        int temp2 = RPM % 500;
        float percent1 = temp2 / 500.0f;
        float percent2 = 1.0f - percent1;

        float lowerTorque = TorqueCurve[temp * 500];
        if (temp2 == 0)
        {
            return lowerTorque;

        }
        float upperTorque = TorqueCurve[(temp + 1) * 500];

        return (float)lowerTorque * percent1 + (float)upperTorque * percent2;
    }

    public float GetGearRatio()
    {
        return GearRatios[currGear];
    }

    float GetVel(Vector3 vec)
    {
        return Mathf.Sqrt(vec.x * vec.x + vec.y * vec.y + vec.z * vec.z);
    }
}
