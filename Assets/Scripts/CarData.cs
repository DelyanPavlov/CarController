using NUnit.Framework;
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
}
